using System.Collections.Concurrent;
using ECommons.DalamudServices;
using ECommons.EzIpcManager;
#pragma warning disable CS0169 // Field is never used
#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value
#nullable disable

namespace RotationSolver.Integrations.IPC
{
	using System.ComponentModel;

	public static class Wrath_IPCSubscriber
	{
		public enum CancellationReason
		{
			[Description("The Wrath user manually elected to revoke your lease.")]
			WrathUserManuallyCancelled,
			[Description("Your plugin was detected as having been disabled, " +
						 "not that you're likely to see this.")]
			LeaseePluginDisabled,
			[Description("The Wrath plugin is being disabled.")]
			WrathPluginDisabled,
			[Description("Your lease was released by IPC call, " +
						 "theoretically this was done by you.")]
			LeaseeReleased,
			[Description("IPC Services have been disabled remotely. " +
						 "Please see the commit history for /res/ipc_status.txt. \n " +
						 "https://github.com/PunishXIV/WrathCombo/commits/main/res/ipc_status.txt")]
			AllServicesSuspended,
		}

		public enum AutoRotationConfigOption
		{
			InCombatOnly = 0, // bool
			DPSRotationMode = 1, // enum
			HealerRotationMode = 2, // enum
			FATEPriority = 3, // bool
			QuestPriority = 4, // bool
			SingleTargetHPP = 5, // int
			AoETargetHPP = 6, // int
			SingleTargetRegenHPP = 7, // int
			ManageKardia = 8, // bool
			AutoRez = 9, // bool
			AutoRezDPSJobs = 10, // bool
			AutoCleanse = 11, // bool
			IncludeNPCs = 12, // bool
			OnlyAttackInCombat = 13, //bool
		}

		public enum DPSRotationMode
		{
			Manual = 0,
			Highest_Max = 1,
			Lowest_Max = 2,
			Highest_Current = 3,
			Lowest_Current = 4,
			Tank_Target = 5,
			Nearest = 6,
			Furthest = 7,
		}

		public enum HealerRotationMode
		{
			Manual = 0,
			Highest_Current = 1,
			Lowest_Current = 2
		}

		public enum SetResult
		{
			[Description("A default value that shouldn't ever be seen.")]
			IGNORED = -1,
			[Description("The configuration was set successfully.")]
			Okay = 0,
			[Description("The configuration will be set, it is working asynchronously.")]
			OkayWorking = 1,
			[Description("IPC services are currently disabled.")]
			IPCDisabled = 10,
			[Description("Invalid lease.")]
			InvalidLease = 11,
			[Description("Blacklisted lease.")]
			BlacklistedLease = 12,
			[Description("Configuration you are trying to set is already set.")]
			Duplicate = 13,
			[Description("Player object is not available.")]
			PlayerNotAvailable = 14,
			[Description("The configuration you are trying to set is not available.")]
			InvalidConfiguration = 15,
			[Description("The value you are trying to set is invalid.")]
			InvalidValue = 16,
		}

		private static Guid? _curLease;

		internal static bool IsEnabled => IPCSubscriber_Common.IsReady("WrathCombo");

		private static readonly EzIPCDisposalToken[] _disposalTokens = EzIPC.Init(typeof(Wrath_IPCSubscriber), "WrathCombo", SafeWrapper.IPCException);

		[EzIPC] private static readonly Func<string, string, string, Guid?> RegisterForLeaseWithCallback;
		[EzIPC] internal static readonly Func<bool> GetAutoRotationState;
		[EzIPC] private static readonly Func<Guid, bool, SetResult> SetAutoRotationState;
		[EzIPC] private static readonly Action<Guid> ReleaseControl;

		public static bool DoThing(Func<SetResult> action)
		{
			var result = action();
			var check = result.CheckResult();

			if (!check && result == SetResult.InvalidLease && _curLease.HasValue)
			{
				check = action().CheckResult();
			}

			return check;
		}

		private static bool CheckResult(this SetResult result)
		{
			switch (result)
			{
				case SetResult.Okay:
				case SetResult.OkayWorking:
				return true;
				case SetResult.InvalidLease:
				_curLease = null;
				Register();
				return false;
				case SetResult.BlacklistedLease:
				_curLease = null;
				return false;
				case SetResult.IPCDisabled:
				case SetResult.Duplicate:
				case SetResult.PlayerNotAvailable:
				case SetResult.InvalidConfiguration:
				case SetResult.InvalidValue:
				case SetResult.IGNORED:
				default:
				return false;
			}
		}

		private const long DisableIntervalMs = 1000;
		private static long _lastDisableTick = long.MinValue;

		internal static void DisableAutoRotation()
		{
			var now = Environment.TickCount64;
			if (_lastDisableTick != long.MinValue && now - _lastDisableTick < DisableIntervalMs)
			{
				return;
			}

			_lastDisableTick = now;
			if (!IsEnabled)
			{
				return;
			}

			var autoRotationEnabled = true;
			if (GetAutoRotationState != null)
			{
				try
				{
					autoRotationEnabled = GetAutoRotationState();
				}
				catch (Exception ex)
				{
					Svc.Log.Debug($"Failed to check Wrath auto rotation state: {ex.Message}");
				}
			}

			if (!autoRotationEnabled)
			{
				return;
			}

			if (Register())
			{
				DoThing(() => _curLease.HasValue ? SetAutoRotationState(_curLease.Value, false) : SetResult.InvalidLease);
			}
		}

		internal static void Release()
		{
			_lastDisableTick = long.MinValue;
			var lease = _curLease;
			if (!lease.HasValue)
			{
				return;
			}

			try
			{
				ReleaseControl?.Invoke(lease.Value);
			}
			catch (Exception ex)
			{
				Svc.Log.Debug($"Failed to release Wrath control: {ex.Message}");
			}
			finally
			{
				_curLease = null;
			}
		}

		internal static void Dispose()
		{
			Release();
			IPCSubscriber_Common.DisposeAll(_disposalTokens);
		}

		public static void LeaseCancelled(CancellationReason reason, string info)
		{
			_curLease = null;
		}

		private const long RegisterRetryIntervalMs = 5000;
		private static long _lastRegisterAttemptTick = long.MinValue;

		private static bool Register()
		{
			if (_curLease.HasValue)
			{
				return true;
			}

			var now = Environment.TickCount64;
			if (_lastRegisterAttemptTick != long.MinValue && now - _lastRegisterAttemptTick < RegisterRetryIntervalMs)
			{
				return false;
			}
			_lastRegisterAttemptTick = now;

			if (!IsEnabled)
			{
				return false;
			}

			var internalName = Svc.PluginInterface.InternalName ?? "RotationSolver";
			var displayName = Svc.PluginInterface.Manifest?.Name ?? "Rotation Solver";
			var callbackName = $"{typeof(Wrath_IPCSubscriber).FullName}.LeaseCancelled";

			_curLease = RegisterForLeaseWithCallback(internalName, displayName, callbackName);
			return _curLease.HasValue;
		}
	}

	internal class IPCSubscriber_Common
	{
		private static readonly ConcurrentDictionary<string, (bool IsLoaded, long ExpiresAtTick)> _readyCache = new(StringComparer.OrdinalIgnoreCase);
		private const long ReadyCacheMs = 1000;

		internal static bool IsReady(string pluginName)
		{
			var now = Environment.TickCount64;
			if (_readyCache.TryGetValue(pluginName, out var cached) && now < cached.ExpiresAtTick)
			{
				return cached.IsLoaded;
			}

			var ready = false;
			foreach (var plugin in Svc.PluginInterface.InstalledPlugins)
			{
				if ((plugin.InternalName.Equals(pluginName, StringComparison.OrdinalIgnoreCase)
						|| plugin.Name.Equals(pluginName, StringComparison.OrdinalIgnoreCase))
					&& plugin.IsLoaded)
				{
					ready = true;
					break;
				}
			}

			_readyCache[pluginName] = (ready, now + ReadyCacheMs);
			return ready;
		}

		internal static void DisposeAll(EzIPCDisposalToken[] _disposalTokens)
		{
			foreach (var token in _disposalTokens)
			{
				try
				{
					token.Dispose();
				}
				catch (Exception ex)
				{
					Svc.Log.Error($"Error while unregistering IPC: {ex}");
				}
			}
		}
	}
}
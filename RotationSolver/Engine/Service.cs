using Dalamud.Utility.Signatures;
using ECommons.DalamudServices;
using ECommons.EzHookManager;
using ECommons.GameFunctions;
using ECommons.Logging;
using FFXIVClientStructs.Attributes;
using FFXIVClientStructs.FFXIV.Client.Game;
using Lumina.Excel;
using RebornMaterial;
using System.Buffers;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text;

namespace RotationSolver.Engine;

internal sealed class Service : IDisposable
{
	public const string COMMAND = "/rotation";
	public const string ALTCOMMAND = "/rsr";
	public const string USERNAME = "FFXIV-CombatReborn";
	public const string REPO = "RotationSolverReborn";

	[EzHook("40 53 55 56 57 48 81 EC ?? ?? ?? ?? 0F 29 B4 24 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 0F B6 AC 24 ?? ?? ?? ?? 0F 28 F3 49 8B F8", nameof(ActorVfxCreateDetour), true)]
	private readonly EzHook<ActorVfxCreateDelegate2> actorVfxCreateHook = null!;
	private unsafe delegate IntPtr ActorVfxCreateDelegate2(char* a1, nint a2, nint a3, float a4, char a5, ushort a6, char a7);

	[Signature("F3 0F 10 05 ?? ?? ?? ?? 0F 2E C7", ScanType = ScanType.StaticAddress, Fallibility = Fallibility.Infallible)]
#pragma warning disable IDE0044 // cannot be made readonly
	private static IntPtr forceDisableMovementPtr = IntPtr.Zero;

	[Signature("48 8B C2 0F B6 15 ?? ?? ?? ?? F6 C2 01 74 ?? F6 C2 02 74 ?? 48 8B D1 41 B0 01", Fallibility = Fallibility.Fallible)]
	private static IntPtr disabledFloorSectionPtr = IntPtr.Zero;
#pragma warning restore IDE0044

	internal static unsafe bool IsFloorDisabled(Vector3 position, ulong material)
		=> disabledFloorSectionPtr != IntPtr.Zero
			&& ((delegate* unmanaged<Vector3*, ulong, int>)disabledFloorSectionPtr)(&position, material) >= 0;

	private static unsafe int GetForceDisableMovement()
		=> forceDisableMovementPtr == IntPtr.Zero ? 0 : *(int*)(forceDisableMovementPtr + 4);

	private static unsafe void IncrementForceDisableMovement()
	{
		if (forceDisableMovementPtr != IntPtr.Zero)
		{
			(*(int*)(forceDisableMovementPtr + 4))++;
		}
	}

	private static unsafe void DecrementForceDisableMovement()
	{
		if (forceDisableMovementPtr != IntPtr.Zero && *(int*)(forceDisableMovementPtr + 4) > 0)
		{
			(*(int*)(forceDisableMovementPtr + 4))--;
		}
	}

	private static bool _canMove = true;
	private bool _disposed;

	internal static bool CanMove
	{
		get => GetForceDisableMovement() == 0;
		set
		{
			var realCanMove = value || DataCenter.NoPoslock;
			if (_canMove == realCanMove)
			{
				return;
			}

			_canMove = realCanMove;

			if (!realCanMove)
			{
				IncrementForceDisableMovement();
			}
			else
			{
				DecrementForceDisableMovement();
			}
		}
	}

	private static unsafe bool IsTrackedVfxPrefix(char* a1)
	{
		if (a1 == null)
		{
			return false;
		}

		var ptr = (byte*)a1;
		var len = 0;
		while (len < 64 && ptr[len] != 0)
		{
			len++;
		}

		var span = new ReadOnlySpan<byte>(ptr, len);
		return StartsWithAsciiIgnoreCase(span, "vfx/lockon/"u8)
			|| StartsWithAsciiIgnoreCase(span, "vfx/monster/gimmick2/eff/z3o7_b1_g06c0t"u8)
			|| StartsWithAsciiIgnoreCase(span, "vfx/monster/gimmick4/eff/z5r1_b4_g09c0c"u8);
	}

	private static bool StartsWithAsciiIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> prefix)
	{
		if (span.Length < prefix.Length)
		{
			return false;
		}

		for (var i = 0; i < prefix.Length; i++)
		{
			var a = span[i];
			var b = prefix[i];
			if (a == b)
			{
				continue;
			}

			if ((uint)(a - 'A') <= 'Z' - 'A')
			{
				a = (byte)(a + 32);
			}

			if ((uint)(b - 'A') <= 'Z' - 'A')
			{
				b = (byte)(b + 32);
			}

			if (a != b)
			{
				return false;
			}
		}

		return true;
	}

	private unsafe IntPtr ActorVfxCreateDetour(char* a1, nint a2, nint a3, float a4, char a5, ushort a6, char a7)
	{
		try
		{
			if (IsTrackedVfxPrefix(a1))
			{
				var path = Dalamud.Memory.MemoryHelper.ReadString(new nint(a1), Encoding.ASCII, 256);
				if (!string.IsNullOrEmpty(path) && DataCenter.IsTrackedVfxPath(path) && Svc.Objects.CreateObjectReference(a2) is IBattleChara battleChara)
				{
					DataCenter.VfxDataQueue.Enqueue(new(battleChara.GameObjectId, path, battleChara.RemainingCastTime));
				}
			}
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to process VfxCreateDetour: {ex.Message}");
		}

		return actorVfxCreateHook!.Original(a1, a2, a3, a4, a5, a6, a7);
	}

	/// <summary>
	/// Gets the remaining countdown time.
	/// </summary>
	public static float CountDownTime => Countdown.TimeRemaining;

	/// <summary>
	/// Gets or sets the configuration.
	/// </summary>
	public static Configs Config
	{
		get => _config;
		set
		{
			_config = value;
			_config.UpdateSpacingDefault();
			_config.NormalizeWindowAppearance();

			M3.Settings = value;
		}
	}

	private static Configs _config = new();

	/// <summary>
	/// Gets the default configuration.
	/// </summary>
	public static Configs ConfigDefault { get; set; } = new Configs();

	/// <summary>
	/// Initializes a new instance of the <see cref="Service"/> class.
	/// </summary>
	public Service()
	{
		Svc.Hook.InitializeFromAttributes(this);
		EzSignatureHelper.Initialize(this);
	}

	/// <summary>
	/// Gets the adjusted action ID.
	/// </summary>
	/// <param name="id">The action ID.</param>
	/// <returns>The adjusted action ID.</returns>
	public static ActionID GetAdjustedActionId(ActionID id)
	{
		return (ActionID)GetAdjustedActionId((uint)id);
	}

	/// <summary>
	/// Gets the adjusted action ID.
	/// </summary>
	/// <param name="id">The action ID.</param>
	/// <returns>The adjusted action ID.</returns>
	public static unsafe uint GetAdjustedActionId(uint id)
	{
		var actionManager = ActionManager.Instance();
		return actionManager == null ? id : actionManager->GetAdjustedActionId(id);
	}

	private static readonly ConcurrentDictionary<Type, AddonAttribute?> AddonCache = new();

	/// <summary>
	/// Gets the addons of the specified type.
	/// </summary>
	/// <typeparam name="T">The type of the addon.</typeparam>
	/// <returns>A collection of addon pointers.</returns>
	public static IEnumerable<IntPtr> GetAddons<T>() where T : struct
	{
		var addon = AddonCache.GetOrAdd(typeof(T), t => t.GetCustomAttribute<AddonAttribute>());

		if (addon is null)
		{
			return [];
		}

		var identifierCount = 0;
		foreach (var _ in addon.AddonIdentifiers)
		{
			identifierCount++;
		}
		if (identifierCount == 0)
		{
			return [];
		}

		var pool = ArrayPool<nint>.Shared;
		var buffer = pool.Rent(identifierCount);
		var count = 0;

		try
		{
			foreach (var str in addon.AddonIdentifiers)
			{
				nint ptr = Svc.GameGui.GetAddonByName(str, 1);
				if (ptr != IntPtr.Zero)
				{
					buffer[count++] = ptr;
				}
			}

			var result = new nint[count];
			for (var i = 0; i < count; i++)
			{
				result[i] = buffer[i];
			}
			return result;
		}
		finally
		{
			pool.Return(buffer, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<nint>());
		}
	}

	/// <summary>
	/// Gets the Excel sheet of the specified type.
	/// </summary>
	/// <typeparam name="T">The type of the Excel row.</typeparam>
	/// <returns>The Excel sheet.</returns>
	public static ExcelSheet<T> GetSheet<T>() where T : struct, IExcelRow<T>
	{
		return Svc.Data.GetExcelSheet<T>()!;
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;

		actorVfxCreateHook?.Disable();

		if (!_canMove)
		{
			DecrementForceDisableMovement();
			_canMove = true;
		}
	}
}
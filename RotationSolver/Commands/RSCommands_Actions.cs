using Dalamud.Game.ClientState.Conditions;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using RotationSolver.Updaters;

namespace RotationSolver.Commands
{
	public static partial class RSCommands
	{
		private static DateTime _lastClickTime = DateTime.MinValue;
		private static TimeSpan _clickDelay = TimeSpan.Zero;
		private static bool _lastState;
		private static bool started = false;
		internal static DateTime _lastUsedTime = DateTime.MinValue;
		internal static uint _lastActionID;
		internal static bool _lastActionIsBaseAction;
		private static float _lastCountdownTime = 0;
		private static Job _previousJob = Job.ADV;
		private static readonly Random random = Random.Shared;
		private static readonly List<MiscUpdater.ActionBarSlotRef> _pulseSlots = [];

		internal static IBaseAction? CurrentAction { get; set; } = null;

		public static void IncrementState()
		{
			if (!DataCenter.State)
			{ DoStateCommandType(StateCommandType.Auto); return; }
			if (DataCenter.State && !DataCenter.IsManual && DataCenter.TargetingType == TargetingType.Big)
			{ DoStateCommandType(StateCommandType.Auto); return; }
			if (DataCenter.State && !DataCenter.IsManual)
			{ DoStateCommandType(StateCommandType.Manual); return; }
			if (DataCenter.State && DataCenter.IsManual)
			{ DoStateCommandType(StateCommandType.Off); return; }
		}

		internal static bool CanDoAnAction(bool isGCD)
		{
			var currentState = DataCenter.State;

			if (!_lastState || !currentState)
			{
				_lastState = currentState;
				return false;
			}
			_lastState = currentState;

			if (!isGCD)
			{
				if (DataCenter.DefaultGCDRemain <= 0.5f && DataCenter.DefaultGCDRemain > 0f)
				{
					return false;
				}

				if (ActionUpdater.NextAction is IBaseAction nextAction
					&& nextAction.Info.IsRealGCD
					&& nextAction is not BaseAction { Setting.IsMudra: true })
				{
					return false;
				}
			}

			if (DateTime.Now - _lastClickTime < _clickDelay)
			{
				return false;
			}

			_lastClickTime = DateTime.Now;
			_clickDelay = RandomSeconds(Service.Config.ClickingDelay.X, Service.Config.ClickingDelay.Y);

			return true;
		}

		public static void DoAction()
		{
			var nextAction = ActionUpdater.NextAction;
			if (nextAction == null)
			{
				return;
			}

			if (DataCenter.AnimationLock > 0f)
			{
				return;
			}

			if (nextAction is BaseAction baseAct)
			{
				if (baseAct.Info.IsAbility && !baseAct.Setting.IsMudra && DataCenter.DefaultGCDRemain <= 0.5f && DataCenter.DefaultGCDRemain > 0f)
				{
					return;
				}
			}

			var player = Player.Object;
			if (player != null && !DataCenter.IsPvP
				&& NoCastingStatusHelper.PlayerHasNoCastingStatus(out var minStatusTime))
			{
				var remainingCastTime = player.TotalCastTime - player.CurrentCastTime;
				if (minStatusTime > remainingCastTime && minStatusTime < NoCastingStatusHelper.ResolveWindow)
				{
					return;
				}
			}

			if (DataCenter.BMRSpecialModeType == SpecialMode.Pyretic)
			{
				PluginLog.Verbose("Player has Pyretic special mode active, skipping action use to avoid potential issues.");
				return;
			}

			if (StatusHelper.PlayerHasStatus(false, StatusID.MotionTracker))
			{
				PluginLog.Verbose("Player has Motion Tracker status, skipping action use to avoid potential issues.");
				return;
			}

			if (StatusHelper.PlayerHasStatus(false, StatusID.Transcendent))
			{
				return;
			}

			if (StatusHelper.PlayerHasStatus(false, StatusID.WaningNocturne))
			{
				return;
			}

#if DEBUG
			// if (nextAction is BaseAction debugAct)
			//     PluginLog.Debug($"Will Do {debugAct}");
#endif

			SwitchTargetForAction(nextAction);

			try
			{
				CurrentAction = nextAction as IBaseAction;

				var pulse = CapturePulseSlots(nextAction);

				if (DataCenter.CurrentRotation is CustomRotation rotation ? rotation.TryUseAction(nextAction) : nextAction.Use())
				{

					_lastActionID = nextAction.AdjustedID;
					_lastActionIsBaseAction = nextAction is IBaseAction;
					_lastUsedTime = DateTime.Now;

					try
					{
						if (DataCenter.CurrentInterceptedAction != null && DataCenter.CurrentInterceptedAction.AdjustedID == nextAction.AdjustedID)
						{
							DataCenter.CurrentInterceptedAction = null;
							DoSpecialCommandType(SpecialCommandType.EndSpecial, false);
						}
					}
					catch (Exception ex)
					{
						PluginLog.Warning($"Failed to clear CurrentInterceptedAction after execution: {ex}");
					}

					if (nextAction is BaseAction finalAct)
					{
						if (Service.Config.EnableClickingCount)
						{
							OtherConfiguration.RotationSolverRecord.ClickingCount++;
						}

						if (pulse)
						{
							PulseSimulation();
						}

						if (finalAct.Setting.EndSpecial)
						{
							ResetSpecial();
						}
					}
				}
				else if (Service.Config.InDebug)
				{
					PluginLog.Verbose($"Failed to use the action {nextAction} ({nextAction.AdjustedID})");
				}
			}
			finally
			{
				CurrentAction = null;
			}
		}

		private static TimeSpan RandomSeconds(float min, float max)
		{
			return TimeSpan.FromSeconds(Math.Min(min, max) + (random.NextDouble() * Math.Abs(max - min)));
		}

		private static bool CapturePulseSlots(IAction action)
		{
			if (!Service.Config.KeyboardNoise || started || action is not BaseAction)
			{
				return false;
			}

			try
			{
				MiscUpdater.FindActionBarSlots(action.AdjustedID, _pulseSlots);
				return _pulseSlots.Count > 0;
			}
			catch (Exception ex)
			{
				PluginLog.Warning($"Pulse Failed!: {ex.Message}");
				return false;
			}
		}

		private static void PulseSimulation()
		{
			started = true;
			PulseAction(random.Next(2, 4));
		}

		private static void PulseAction(int remainingPulses)
		{
			if (!_commandsEnabled || remainingPulses <= 0)
			{
				started = false;
				return;
			}

			try
			{
				MiscUpdater.PulseActionBarSlots(_pulseSlots);
				_ = Svc.Framework.RunOnTick(() =>
					{
						if (_commandsEnabled)
						{
							PulseAction(remainingPulses - 1);
						}
						else
						{
							started = false;
						}
					},
					RandomSeconds(Service.Config.ClickingDelay.X, Service.Config.ClickingDelay.Y));
			}
			catch (Exception ex)
			{
				started = false;
				PluginLog.Warning($"Pulse Failed!: {ex.Message}");
				BasicWarningHelper.AddSystemWarning($"Action bar failed to pulse because: {ex.Message}");
			}
		}

		internal static void ResetSpecial()
		{
			DoSpecialCommandType(SpecialCommandType.EndSpecial, false);
		}

		internal static void CancelState()
		{
			DataCenter.ResetAllRecords();
			DataCenter.IpcOverrides = null;
			if (DataCenter.State)
			{
				DoStateCommandType(StateCommandType.Off);
			}
		}

		internal static void SetTargetWithDelay(IBattleChara? candidate)
		{
			if (candidate == null)
			{
				return;
			}

			var min = Service.Config.TargetDelay.X;
			var max = Service.Config.TargetDelay.Y;
			var delay = Math.Max(0, min + (random.NextDouble() * Math.Max(0, max - min)));
			if (delay <= 0)
			{
				Svc.Targets.Target = candidate;
				return;
			}

			if (_targetDelayPending)
			{
				return;
			}

			var initialTargetId = Svc.Targets.Target?.GameObjectId ?? 0;
			var candidateId = candidate.GameObjectId;

			_targetDelayPending = true;
			_ = Svc.Framework.RunOnTick(() =>
			{
				_targetDelayPending = false;
				if (!_commandsEnabled)
				{
					return;
				}
				try
				{
					var current = Svc.Targets.Target;
					var currentId = current?.GameObjectId ?? 0;

					if (currentId == initialTargetId
						&& Svc.Objects.SearchById(candidateId) is IBattleChara { IsTargetable: true } cand)
					{
						Svc.Targets.Target = cand;
					}
				}
				catch
				{
					// Intentionally swallow; candidate may have despawned
				}
			}, TimeSpan.FromSeconds(delay));
		}

		private static bool _targetDelayPending;

		public static void UpdateTargetFromNextAction()
		{
			if (Player.Object == null)
			{
				return;
			}

			SwitchTargetForAction(ActionUpdater.NextAction);
		}

		private static void SwitchTargetForAction(IAction? action)
		{
			if (action is not BaseAction baseAct || baseAct.Target.Target is not IBattleChara target)
			{
				return;
			}

			var isEnemy = target.IsEnemy();
			if (target.GameObjectId == Player.Object?.GameObjectId || !(Service.Config.SwitchTargetFriendly2 || isEnemy))
			{
				return;
			}

			if (isEnemy)
			{
				DataCenter.HostileTarget = target;
			}

			if (!DataCenter.IsManual &&
				(Service.Config.SwitchTargetFriendly2
				|| (Svc.Targets.Target?.IsEnemy() ?? true)
				|| Svc.Targets.Target?.GetObjectKind() == Dalamud.Game.ClientState.Objects.Enums.ObjectKind.Treasure))
			{
				Svc.Targets.Target = target;
			}
		}

		internal static void UpdateRotationState()
		{
			try
			{
				var isPvPMatchStartCondition = Service.Config.AutoOnPvPMatchStart
					&& Svc.Condition[ConditionFlag.BetweenAreas]
					&& Svc.Condition[ConditionFlag.BoundByDuty]
					&& (DataCenter.Territory?.IsPvP ?? false);

				if (Svc.Condition[ConditionFlag.LoggingOut] ||
					(Service.Config.AutoOffBetweenArea && !DataCenter.IsAutoDuty && !isPvPMatchStartCondition && (Svc.Condition[ConditionFlag.BetweenAreas] || Svc.Condition[ConditionFlag.BetweenAreas51])))
				{
					if (DataCenter.State)
					{
						CancelState();
					}

					ActionUpdater.AutoCancelTime = DateTime.MinValue;
					return;
				}

				if (Player.Object == null)
				{
					return;
				}

				if (ActionUpdater.AutoCancelTime != DateTime.MinValue &&
					(!DataCenter.State || DataCenter.InCombat))
				{
					ActionUpdater.AutoCancelTime = DateTime.MinValue;
				}

				var currentJob = Player.Job;
				var jobChanged = currentJob != _previousJob;
				_previousJob = currentJob;

				if ((Service.Config.AutoOffWhenDead && DataCenter.Territory != null && !DataCenter.Territory.IsPvP && Player.Object.CurrentHp == 0) ||
					(Service.Config.AutoOffWhenDeadPvP && DataCenter.Territory != null && DataCenter.Territory.IsPvP && Player.Object.CurrentHp == 0) ||
					(Service.Config.AutoOffPvPMatchEnd && Svc.Condition[ConditionFlag.PvPDisplayActive]) ||
					(Service.Config.AutoOffCutScene && !DataCenter.IsAutoDuty && Svc.Condition[ConditionFlag.OccupiedInCutSceneEvent]) ||
					(Service.Config.AutoOffSwitchClass && jobChanged) ||
					(Service.Config.CancelStateOnCombatBeforeCountdown && Service.CountDownTime > 0.2f && DataCenter.InCombat) ||
					(ActionUpdater.AutoCancelTime != DateTime.MinValue && DateTime.Now > ActionUpdater.AutoCancelTime))
				{
					if (DataCenter.State)
					{
						CancelState();
					}

					ActionUpdater.AutoCancelTime = DateTime.MinValue;
					return;
				}

				if (isPvPMatchStartCondition && !DataCenter.State)
				{
					DoStateCommandType(StateCommandType.Auto);
					return;
				}

				if (Service.Config.AutoOnYes && !DataCenter.State)
				{
					HashSet<ulong>? targetedIds = null;

					if (Service.Config.StartOnPartyIsInCombat2 && DataCenter.PartyMembers.Count > 1)
					{
						targetedIds ??= CollectHostileTargetObjectIds();
						if (AnyInCombatOrTargeted(DataCenter.PartyMembers, targetedIds))
						{
							DoStateCommandType(StateCommandType.Auto);
							return;
						}
					}

					var inFieldOp = DataCenter.IsInBozjanFieldOp || DataCenter.IsInBozjanFieldOpCE || DataCenter.IsInOccultCrescentOp;

					if (Service.Config.StartOnAllianceIsInCombat2 && DataCenter.AllianceMembers.Count > 1 && !inFieldOp)
					{
						targetedIds ??= CollectHostileTargetObjectIds();
						if (AnyInCombatOrTargeted(DataCenter.AllianceMembers, targetedIds))
						{
							DoStateCommandType(StateCommandType.Auto);
							return;
						}
					}

					if (Service.Config.StartOnFieldOpInCombat2 && inFieldOp)
					{
						targetedIds ??= CollectHostileTargetObjectIds();

						var targets = TargetHelper.GetTargetsByRange(30f);
						for (var i = 0; i < targets.Count; i++)
						{
							var t = targets[i];
							if (t == null || (DataCenter.AllHostileTargetIds.Contains(t.GameObjectId) && !ObjectHelper.IsDummy(t)))
							{
								continue;
							}

							if (t.InCombat() || targetedIds.Contains(t.GameObjectId))
							{
								DoStateCommandType(StateCommandType.Auto);
								return;
							}
						}
					}

					if (Service.Config.StartOnAttackedBySomeone2)
					{
						IBattleChara? target = null;
						var playerId = Player.Object.GameObjectId;
						for (var i = 0; i < DataCenter.AllHostileTargets.Count; i++)
						{
							var battleChara = DataCenter.AllHostileTargets[i];

							if (battleChara == null || !battleChara.IsValid() || battleChara.Address == nint.Zero)
							{
								continue;
							}

							if (battleChara.TargetObjectId == playerId)
							{
								target = battleChara;
								break;
							}
						}

						if (target != null && !ObjectHelper.IsDummy(target))
						{
							DoStateCommandType(StateCommandType.Manual);
						}
					}
				}

				if (Service.Config.StartOnCountdown && !DataCenter.IsInDutyReplay())
				{
					if (Service.CountDownTime > 0)
					{
						_lastCountdownTime = Service.CountDownTime;
						if (!DataCenter.State)
						{
							DoStateCommandType(Service.Config.CountdownStartsManualMode
								? StateCommandType.Manual
								: StateCommandType.Auto);
						}
						return;
					}
					else if (Service.CountDownTime == 0 && _lastCountdownTime > 0.2f)
					{
						_lastCountdownTime = 0;
						CancelState();
						return;
					}
				}
			}
			catch (Exception ex)
			{
				PluginLog.Error($"Exception in UpdateRotationState: {ex.Message}");
			}
		}

		private static readonly HashSet<ulong> _targetedIds = [];

		private static HashSet<ulong> CollectHostileTargetObjectIds()
		{
			_targetedIds.Clear();
			foreach (var hostile in DataCenter.AllHostileTargets)
			{

				if (hostile == null || !hostile.IsValid() || hostile.Address == nint.Zero)
				{
					continue;
				}

				if (hostile.TargetObjectId != 0)
				{
					_ = _targetedIds.Add(hostile.TargetObjectId);
				}
			}
			return _targetedIds;
		}

		private static bool AnyInCombatOrTargeted(List<IBattleChara> members, HashSet<ulong> targetedIds)
		{
			foreach (var member in members)
			{
				if (member != null && (member.InCombat() || targetedIds.Contains(member.GameObjectId)))
				{
					return true;
				}
			}
			return false;
		}
	}
}

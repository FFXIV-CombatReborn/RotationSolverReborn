using Dalamud.Game.ClientState.Conditions;
using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using RotationSolver.Commands;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Updaters;

internal static class ActionUpdater
{
	internal static long AutoCancelTick { get; set; }

	private static readonly EzIPCDisposalToken[] _disposalTokens;

	static ActionUpdater()
	{
		_disposalTokens = EzIPC.Init(typeof(ActionUpdater), "RotationSolverReborn.ActionUpdater");
	}

	internal static void Dispose() => IPCSubscriber_Common.DisposeAll(_disposalTokens);

	[EzIPCEvent] public static Action<uint> NextGCDActionChanged = delegate { };
	[EzIPCEvent] public static Action<uint> NextActionChanged = delegate { };

	[EzIPCEvent] public static Action<byte> DesiredPositionalChanged = delegate { };

	private static IAction? _nextAction;
	internal static IAction? NextAction
	{
		get => _nextAction;
		set
		{
			if (_nextAction != value)
			{
				_nextAction = value;
				NextActionChanged?.Invoke(_nextAction?.ID ?? 0);
			}
		}
	}

	private static IBaseAction? _nextGCDAction;
	internal static IBaseAction? NextGCDAction
	{
		get => _nextGCDAction;
		set
		{
			if (_nextGCDAction != value)
			{
				_nextGCDAction = value;
				NextGCDActionChanged?.Invoke(_nextGCDAction?.AdjustedID ?? 0);
				DesiredPositional = CalculateDesiredPositional();
			}
		}
	}

	private static EnemyPositional _desiredPositional = EnemyPositional.None;

	internal static EnemyPositional DesiredPositional
	{
		get => _desiredPositional;
		private set
		{
			if (_desiredPositional != value)
			{
				_desiredPositional = value;
				DesiredPositionalChanged?.Invoke((byte)_desiredPositional);
			}
		}
	}

	private static EnemyPositional CalculateDesiredPositional()
	{
		var action = NextGCDAction;
		if (action == null)
		{
			return EnemyPositional.None;
		}

		if (action.Setting.EnemyPositional != EnemyPositional.None)
		{
			return action.Setting.EnemyPositional;
		}

		return ConfigurationHelper.ActionPositional.TryGetValue((ActionID)action.ID, out var positional)
			? positional
			: EnemyPositional.None;
	}

	internal static void ClearNextAction()
	{
		NextAction = NextGCDAction = null;
		DesiredPositional = EnemyPositional.None;
	}

	internal static void UpdateNextAction()
	{
		ActionTracer.Enabled = Service.Config.EnableActionTracer;
		ActionTracer.MirrorToPluginLog = Service.Config.TraceMirrorToPluginLog;

		var localPlayer = Player.Object;
		var customRotation = DataCenter.CurrentRotation;

		ActionTracer.BeginFrame();
		try
		{
			if (localPlayer != null && customRotation != null
				&& customRotation.TryInvoke(out var newAction, out var gcdAction))
			{
				NextAction = newAction;
				NextGCDAction = gcdAction as IBaseAction;
				return;
			}

			NextAction = NextGCDAction = null;
		}
		catch (Exception ex)
		{
			LogError("Failed to update the next action in the rotation", ex);
			NextAction = NextGCDAction = null;
		}
		finally
		{
			ActionTracer.EndFrame(NextAction);
		}
	}

	internal static void UpdateCombatInfo()
	{
		var now = Environment.TickCount64;
		UpdateCombatTime(now);
		UpdateSlots();
		UpdateMoving(now);
		UpdateLifetime(now);
	}

	private static long _startCombatTick;
	private static void UpdateCombatTime(long now)
	{
		var lastInCombat = DataCenter.InCombat;
		DataCenter.InCombat = Svc.Condition[ConditionFlag.InCombat];

		if (!lastInCombat && DataCenter.InCombat)
		{
			_startCombatTick = now;
		}
		else if (lastInCombat && !DataCenter.InCombat)
		{
			_startCombatTick = 0;

			if (DataCenter.AutoOffAfterCombatEnabled && !DataCenter.IsHenched && !DataCenter.IsAutoDuty)
			{
				AutoCancelTick = now + (long)(Service.Config.AutoOffAfterCombatTime * 1000f);
			}
		}

		DataCenter.CombatTimeRaw = _startCombatTick == 0
			? 0
			: Math.Max(0, (now - _startCombatTick) * 0.001f);
	}

	private static bool _hasBluSlots;
	private static bool _hasDutyActions;

	private static unsafe void UpdateSlots()
	{
		var actionManager = ActionManager.Instance();
		if (actionManager == null)
		{
			return;
		}

		if (DataCenter.Job == ECommons.ExcelServices.Job.BLU)
		{
			_hasBluSlots = true;
			for (var i = 0; i < DataCenter.BluSlots.Length; i++)
			{
				DataCenter.BluSlots[i] = actionManager->GetActiveBlueMageActionInSlot(i);
			}
		}
		else if (_hasBluSlots)
		{
			_hasBluSlots = false;
			Array.Clear(DataCenter.BluSlots);
		}

		if (DataCenter.IsInDuty)
		{
			_hasDutyActions = true;
			for (ushort i = 0; i < DataCenter.DutyActions.Length; i++)
			{
				DataCenter.DutyActions[i] = DutyActionManager.GetDutyActionId(i);
			}
		}
		else if (_hasDutyActions)
		{
			_hasDutyActions = false;
			Array.Clear(DataCenter.DutyActions);
		}
	}

	private static bool _lastIsMoving = false;
	private static long _startMovingTick = Environment.TickCount64;
	private static long _stopMovingTick = Environment.TickCount64 - 10000;
	private static void UpdateMoving(long now)
	{
		if (_lastIsMoving && !DataCenter.IsMoving)
		{
			_stopMovingTick = now;
		}
		else if (DataCenter.IsMoving && !_lastIsMoving)
		{
			_startMovingTick = now;
		}

		DataCenter.StopMovingRaw = DataCenter.IsMoving
			? 0
			: Math.Min(10, (now - _stopMovingTick) * 0.001f);

		DataCenter.MovingRaw = DataCenter.IsMoving
			? Math.Min(10, (now - _startMovingTick) * 0.001f)
			: 0;

		_lastIsMoving = DataCenter.IsMoving;
	}

	private static long _startDeadTick = Environment.TickCount64 - 10000;
	private static long _startAliveTick = Environment.TickCount64;
	private static bool _isDead = true;
	private static bool _changedArea;
	internal static void MarkAreaChange()
	{
		_changedArea = true;
	}

	public static void UpdateLifetime(long now)
	{
		var player = Player.Object;
		if (player == null)
		{
			DataCenter.DeadTimeRaw = 0;
			DataCenter.AliveTimeRaw = 0;
			return;
		}

		var lastDead = _isDead;
		_isDead = player.IsDead;

		if (_changedArea)
		{
			_changedArea = false;
			_startAliveTick = now;
		}
		switch (lastDead)
		{
			case true when !_isDead:
			_startAliveTick = now;
			break;
			case false when _isDead:
			_startDeadTick = now;
			break;
		}

		DataCenter.DeadTimeRaw = _isDead
			? Math.Min(10, (now - _startDeadTick) * 0.001f)
			: 0;

		DataCenter.AliveTimeRaw = _isDead
			? 0
			: Math.Min(10, (now - _startAliveTick) * 0.001f);
	}

	internal static bool CanDoAction()
	{
		if (DataCenter.IsTargetOnly)
		{
			return false;
		}

		var player = Player.Object;
		if (player == null || player.CurrentHp == 0)
		{
			return false;
		}

		var isPvPPurifyNeeded = DataCenter.IsPvP && StatusHelper.PlayerHasStatus(false, StatusHelper.PurifyPvPStatuses);
		if (!isPvPPurifyNeeded && IsPlayerOccupied())
		{
			return false;
		}

		if (PlayerHasLockActions())
		{
			return false;
		}

		if (NextAction == null)
		{
			return false;
		}

		if (player.IsCasting && (player.TotalCastTime - player.CurrentCastTime) > DataCenter.CalculatedActionAhead)
		{
			return false;
		}

		if (DataCenter.AnimationLock > 0f)
		{
			return false;
		}

		return RSCommands.CanDoAnAction(ActionHelper.CanUseGCD);
	}

	internal static bool PlayerHasLockActions()
	{
		if (DataCenter.IsPvP)
		{
			return false;
		}

		var minRemaining = 1 + DataCenter.DefaultGCDRemain;
		foreach (ref readonly var status in Player.Object.GetStatuses())
		{
			if (StatusHelper.LocksActions(status, minRemaining))
			{
				return true;
			}
		}
		return false;
	}

	private unsafe static bool IsPlayerOccupied()
	{
		if (Svc.Objects.LocalPlayer?.IsTargetable != true)
		{
			return true;
		}

		if (Svc.Condition[ConditionFlag.OccupiedInQuestEvent]
			|| Svc.Condition[ConditionFlag.OccupiedInCutSceneEvent]
			|| Svc.Condition[ConditionFlag.Occupied33]
			|| Svc.Condition[ConditionFlag.Occupied38]
			|| Svc.Condition[ConditionFlag.Jumping61]
			|| Svc.Condition[ConditionFlag.BetweenAreas]
			|| Svc.Condition[ConditionFlag.BetweenAreas51]
			|| Svc.Condition[ConditionFlag.Mounted]
			|| Svc.Condition[ConditionFlag.SufferingStatusAffliction2]
			|| (Svc.Condition[ConditionFlag.RolePlaying] && !DataCenter.IsInQuestBattle)
			|| Svc.Condition[ConditionFlag.InFlight]
			|| Svc.Condition[ConditionFlag.Diving]
			|| Svc.Condition[ConditionFlag.Swimming]
			|| Svc.Condition[ConditionFlag.Unconscious]
			|| Svc.Condition[ConditionFlag.InThisState89]
			|| Svc.Condition[ConditionFlag.MeldingMateria])
		{
			return true;
		}

		var am = ActionManager.Instance();
		if (am != null
			&& am->ActionQueued
			&& NextAction != null
			&& am->QueuedActionId != NextAction.AdjustedID)
		{
			return true;
		}

		return false;
	}

	private static void LogError(string message, Exception ex)
	{
		BasicWarningHelper.AddSystemWarning($"{message} because: {ex.Message}");
		PluginLog.Error($"{message} because: {ex.Message}");
	}
}
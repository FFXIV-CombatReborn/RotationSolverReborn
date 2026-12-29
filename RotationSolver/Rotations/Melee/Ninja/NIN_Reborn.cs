namespace RotationSolver.Rotations.Melee.Ninja;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Melee/Ninja/NIN_Reborn.cs")]

public sealed class NIN_Reborn : NinjaRotation
{
	#region Config Options
	// Configuration properties for rotation behavior.

	[RotationConfig(CombatType.PvE, Name = "Use Hide")]
	public bool UseHide { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Unhide")]
	public bool AutoUnhide { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Mudras outside of combat when enemies are near")]
	public bool CombatMudra { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use both stacks of Mudras")]
	public bool BurnMudraStacks { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Forked Raiju instead of Fleeting Raiju if you are outside of range (Dangerous)")]
	public bool ForkedUse { get; set; } = false;
	#endregion

	#region Tracking Properties
	// Properties to track RabbitMediumPvE failures and related information.
	//private int _rabbitMediumFailures = GetActionUsageCount((uint)ActionID.RabbitMediumPvE);
	private IBaseAction? _lastNinActionAim = null;
	// Holds the next ninjutsu action to perform.
	private IBaseAction? _ninActionAim = null;
	private const long MudraUpdateTimeoutMs = 1000;
	private IAction? _dispatchedStep;
	private ActionID _stageAtDispatch;
	private ActionID _dispatchedId;
	private DateTime _dispatchTime;
	private long _dispatchedAt;
	private bool _sawActiveNinjutsu;

	protected override bool WaitingForActionUpdate => _dispatchedStep != null
		&& Environment.TickCount64 - _dispatchedAt < MudraUpdateTimeoutMs
		&& AdjustId(ActionID.NinjutsuPvE) == _stageAtDispatch;

	protected override bool HoldAutomaticAbilities => WaitingForActionUpdate
		|| (_ninActionAim != null && !NoActiveNinjutsu && !RabbitMediumCurrent);

	internal override bool TryUseAction(IAction action)
	{
		if (_ninActionAim == null || (action != _ninActionAim && action is not BaseAction { Setting.IsMudra: true }))
		{
			return action.Use();
		}

		var stage = AdjustId(ActionID.NinjutsuPvE);
		if (_dispatchedStep == action && (stage != _stageAtDispatch
			|| Environment.TickCount64 - _dispatchedAt < MudraUpdateTimeoutMs
			|| DataCenter.AnyRecordedActionSince(_dispatchTime, [(ActionID)action.ID, _dispatchedId])))
		{
			return false;
		}

		var dispatchTime = DateTime.Now;
		var dispatchedId = (ActionID)action.AdjustedID;
		if (!action.Use())
		{
			return false;
		}

		_dispatchedStep = action;
		_dispatchTime = dispatchTime;
		_dispatchedId = dispatchedId;
		_stageAtDispatch = stage;
		_dispatchedAt = Environment.TickCount64;
		_sawActiveNinjutsu |= stage != ActionID.NinjutsuPvE;
		return true;
	}

	private static bool NoActiveNinjutsu => AdjustId(ActionID.NinjutsuPvE) == ActionID.NinjutsuPvE;
	private static bool RabbitMediumCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE;
	private static bool FumaShurikenCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.FumaShurikenPvE;
	private static bool KatonCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.KatonPvE;
	private static bool RaitonCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.RaitonPvE;
	private static bool HyotonCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.HyotonPvE;
	private static bool HutonCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.HutonPvE;
	private static bool DotonCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.DotonPvE;
	private static bool SuitonCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.SuitonPvE;
	private static bool GokaMekkyakuCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.GokaMekkyakuPvE;
	private static bool HyoshoRanryuCurrent => AdjustId(ActionID.NinjutsuPvE) == ActionID.HyoshoRanryuPvE;

	private IBaseAction TrickAction => KunaisBanePvE.EnoughLevel ? KunaisBanePvE : TrickAttackPvE;
	private bool SuitonWindow => ShadowWalkerNeeded && TrickAttackPvE.Cooldown.WillHaveOneCharge(10);
	private bool KassatsuWindow => InTrickAttack || !TrickAction.IsEnabled || (IsShadowWalking && TrickAttackPvE.Cooldown.WillHaveOneCharge(5));

	private bool KeepKassatsuinBurst => !StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Kassatsu) && HasKassatsu && !InTrickAttack && !IsExecutingMudra && !_sawActiveNinjutsu && TrickAction.IsEnabled;
	private bool HoldEnhancedKassatsu => !IsExecutingMudra && !_sawActiveNinjutsu
		&& TrickAction.IsEnabled
		&& !StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Kassatsu)
		&& TrickAttackPvE.Cooldown.WillHaveOneCharge(StatusHelper.PlayerStatusTime(true, StatusID.Kassatsu));

	private IBaseAction FirstTen => HasKassatsu ? TenPvE_18805 : TenPvE;
	private IBaseAction FirstChi => HasKassatsu ? ChiPvE_18806 : ChiPvE;

	private static bool CanPrepare(IBaseAction action) => action.IsEnabled && action.Info.EnoughLevelAndQuest();

	private static bool HasMudraTargets(IBaseAction action) => action.TargetInfo.FindTarget(false, true, true, default) != null;

	public override void DisplayRotationStatus()
	{
		ImGui.Text($"Last Ninjutsu Action Cleared From Queue: {_lastNinActionAim}");
		ImGui.Text($"Current Ninjutsu Action: {_ninActionAim}");
		ImGui.Text($"Ninjutsu ID: {AdjustId(ActionID.NinjutsuPvE)}");
	}
	#endregion

	#region CountDown Logic
	// Logic to determine the action to take during the countdown phase before combat starts.
	protected override IAction? CountDownAction(float remainTime)
	{
		// Clears ninjutsu setup if countdown is more than 6 seconds or if Suiton is the aim but shouldn't be.
		if (remainTime > 6)
		{
			ClearNinjutsu();
		}

		if (WaitingForActionUpdate)
		{
			return null;
		}

		// Decision-making for ninjutsu actions based on remaining time until combat starts.
		if (DoSuiton(out var act) || DoRaiton(out act) || DoFumaShuriken(out act))
		{
			return act == _ninActionAim && remainTime > CountDownAhead ? null : act;
		}

		else if (remainTime < 5)
		{
			if (_ninActionAim == null && CanPrepare(TenPvE))
			{
				if (CanPrepare(SuitonPvE) && CanPrepare(ChiPvE) && CanPrepare(JinPvE))
				{
					SetNinjutsu(SuitonPvE);
				}
				else if (CanPrepare(RaitonPvE) && CanPrepare(ChiPvE))
				{
					SetNinjutsu(RaitonPvE);
				}
				else if (CanPrepare(FumaShurikenPvE))
				{
					SetNinjutsu(FumaShurikenPvE);
				}
			}
		}
		else if (remainTime < 6)
		{
			// If within 10 seconds to start, consider using Hide or setting up Huton.
			if (_ninActionAim == null && TenPvE.Cooldown.IsCoolingDown && HidePvE.CanUse(out act))
			{
				return act;
			}
		}
		return base.CountDownAction(remainTime);
	}
	#endregion

	#region Move Logic
	// Defines logic for actions to take when moving forward during combat.
	// This attribute associates the method with the Forked Raiju PvE action, 
	// indicating it's a relevant ability when considering movement-based actions.
	[RotationDesc(ActionID.ForkedRaijuPvE)]
	protected override bool MoveForwardGCD(out IAction? act)
	{
		// Checks if Forked Raiju, a movement-friendly ability, can be used. 
		// If so, sets it as the action to perform, returning true to indicate an action has been selected.
		if (ForkedRaijuPvE.CanUse(out act))
		{
			return true;
		}

		// If Forked Raiju is not available or not the best option, 
		// falls back to the base class's logic for choosing a move-forward action.
		return base.MoveForwardGCD(out act);
	}
	#endregion

	protected override void OnFrameUpdate()
	{
		if (_ninActionAim != null)
		{
			var stage = AdjustId(ActionID.NinjutsuPvE);
			if (stage == ActionID.RabbitMediumPvE || (_sawActiveNinjutsu && stage == ActionID.NinjutsuPvE)
				|| ((_ninActionAim == GokaMekkyakuPvE || _ninActionAim == HyoshoRanryuPvE) && !HasKassatsu))
			{
				ClearNinjutsu();
			}
			else if (stage != ActionID.NinjutsuPvE)
			{
				_sawActiveNinjutsu = true;
			}
			else if (_ninActionAim == DotonPvE && HasDoton && !IsExecutingMudra && !WaitingForActionUpdate)
			{
				ClearNinjutsu();
			}
		}

		if (IsInCountdown)
		{
			return;
		}

		if (!InCombat && !CombatMudra)
		{
			ClearNinjutsu();
			return;
		}

		if (_ninActionAim == null && !NoActiveNinjutsu)
		{
			return;
		}

		if ((InCombat && HasHostilesInMaxRange) || (CombatMudra && HasHostilesInMaxRange && TenPvE.Cooldown.CurrentCharges == TenPvE.Cooldown.MaxCharges))
		{
			ChoiceNinjutsu();
		}
	}

	#region oGCD Logic
	// Determines the emergency abilities to use, overriding the base class implementation.
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (RabbitMediumPvE.CanUse(out act))
		{
			return true;
		}

		// If Ninjutsu is available or not in combat, defers to the base class's emergency ability logic.
		if (!NoNinjutsu || !InCombat)
		{
			return base.EmergencyAbility(nextGCD, out act);
		}

		// First priority is given to Kassatsu if it's available, allowing for an immediate powerful Ninjutsu.
		if (!nextGCD.IsTheSameTo(false, ActionID.TenPvE, ActionID.ChiPvE, ActionID.JinPvE) && KassatsuWindow && KassatsuPvE.CanUse(out act))
		{
			return true;
		}

		if ((!TenChiJinPvE.Cooldown.IsCoolingDown || StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.ShadowWalker)) && TrickAttackPvE.Cooldown.IsCoolingDown && MeisuiPvE.CanUse(out act))
		{
			return true;
		}

		if (TenriJindoPvE.CanUse(out act))
		{
			return true;
		}

		// If in a burst phase and not just starting combat, checks if Mug is available to generate additional Ninki.
		if (IsBurst && !CombatElapsedLess(5))
		{
			if (!DokumoriPvE.EnoughLevel)
			{
				if (MugPvE.CanUse(out act))
				{
					return true;
				}
			}
			else if (DokumoriPvE.EnoughLevel)
			{
				if (DokumoriPvE.CanUse(out act))
				{
					return true;
				}
			}
		}


		// Prioritizes using Suiton and Trick Attack for maximizing damage, especially outside the initial combat phase.
		if (!CombatElapsedLess(6))
		{
			// Attempts to use Trick Attack if it's available.
			if (!KunaisBanePvE.EnoughLevel)
			{
				if (TrickAttackPvE.CanUse(out act, skipStatusProvideCheck: IsShadowWalking))
				{
					return true;
				}
			}
			else if (KunaisBanePvE.EnoughLevel)
			{
				if (KunaisBanePvE.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: IsShadowWalking))
				{
					return true;
				}
			}

			// If Trick Attack is on cooldown but will not be ready soon, considers using Meisui to recover Ninki.
			if (TrickAttackPvE.Cooldown.IsCoolingDown && !TrickAttackPvE.Cooldown.WillHaveOneCharge(19) && TenChiJinPvE.Cooldown.IsCoolingDown && TrickAttackPvE.Cooldown.IsCoolingDown && MeisuiPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (InTrickAttack && InCombat && UseBurstMedicine(out act))
		{
			return true;
		}

		// If none of the specific conditions are met, falls back to the base class's emergency ability logic.
		return base.EmergencyAbility(nextGCD, out act);
	}

	// Defines attack abilities to use during combat, overriding the base class implementation.
	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		// If Ninjutsu is available or not in combat, it exits early, indicating no attack action to perform.
		if (!NoNinjutsu || !InCombat)
		{
			return base.AttackAbility(nextGCD, out act);
		}

		// If the player is within Trick Attack's effective window, and Ten Chi Jin hasn't recently been used,
		// then Ten Chi Jin is set as the next action to perform.
		if (InTrickAttack && (!IsShadowWalking || !MeisuiPvE.EnoughLevel) && !TenPvE.Cooldown.ElapsedAfter(30) && TenChiJinPvE.CanUse(out act))
		{
			return true;
		}

		// If more than 5 seconds have passed in combat, checks if Bunshin is available to use.
		if (!CombatElapsedLess(5) && BunshinPvE.CanUse(out act))
		{
			return true;
		}

		// Special handling if within Trick Attack's effective window:
		if (InTrickAttack || !TrickAction.IsEnabled || !CanPrepare(SuitonPvE) || !CanPrepare(JinPvE))
		{
			// If Dream Within A Dream is not yet available, checks if Assassinate can be used.
			if (DreamWithinADreamPvE.CanUse(out act))
			{
				return true;
			}
			if (!DreamWithinADreamPvE.Info.EnoughLevelAndQuest() && AssassinatePvE.CanUse(out act))
			{
				return true;
			}
		}

		// Checks for the use of Hellfrog Medium or Bhavacakra under certain conditions:
		// - Not in the Mug's effective window or within Trick Attack's window
		// - Certain cooldown conditions are met, or specific statuses are active.
		if ((!InMug || InTrickAttack)
			&& (!BunshinPvE.EnoughLevel || !BunshinPvE.Cooldown.WillHaveOneCharge(10) || HasPhantomKamaitachi || MugPvE.Cooldown.WillHaveOneCharge(2)))
		{
			if (HellfrogMediumPvE.CanUse(out act, skipAoeCheck: !BhavacakraPvE.EnoughLevel))
			{
				return true;
			}

			if (BhavacakraPvE.CanUse(out act))
			{
				return true;
			}

			if (TenriJindoPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (Ninki >= 90)
		{
			if (HellfrogMediumPvE.CanUse(out act, skipAoeCheck: !BhavacakraPvE.EnoughLevel))
			{
				return true;
			}

			if (BhavacakraPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (MergedStatus.HasFlag(AutoStatus.MoveForward) && MoveForwardAbility(nextGCD, out act))
		{
			return true;
		}
		// If none of the conditions are met, it falls back to the base class's implementation for attack ability.
		return base.AttackAbility(nextGCD, out act);
	}
	#endregion

	#region Ninjutsu Logic
	private void SetNinjutsu(IBaseAction act)
	{
		if (act == null || AdjustId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE)
		{
			return;
		}

		if (_ninActionAim != null && (WaitingForActionUpdate || _sawActiveNinjutsu || StatusHelper.PlayerHasStatus(true, StatusID.Mudra)
			|| IsLastAction(false, TenPvE, JinPvE, ChiPvE, TenPvE_18805, ChiPvE_18806, JinPvE_18807, FumaShurikenPvE_18873, FumaShurikenPvE_18874, FumaShurikenPvE_18875)))
		{
			return;
		}

		if (_ninActionAim != act)
		{
			_dispatchedStep = null;
			_ninActionAim = act;
		}
	}

	// Clears the ninjutsu action aim, effectively resetting any planned ninjutsu action.
	private void ClearNinjutsu()
	{
		if (_ninActionAim != null)
		{
			_lastNinActionAim = _ninActionAim;
			_ninActionAim = null;
			_dispatchedStep = null;
			_sawActiveNinjutsu = false;
		}
	}

	// Logic for choosing which ninjutsu action to set up next, based on various game state conditions.
	private void ChoiceNinjutsu()
	{
		// Checks for Kassatsu status to prioritize high-impact Ninjutsu due to its buff.
		if (HasKassatsu)
		{
			var hasKatonTargets = HasMudraTargets(KatonPvE);
			var canGoka = CanPrepare(GokaMekkyakuPvE) && CanPrepare(ChiPvE);
			var canHyosho = CanPrepare(HyoshoRanryuPvE) && CanPrepare(JinPvE);
			var canKaton = CanPrepare(KatonPvE) && CanPrepare(ChiPvE);
			var canRaiton = CanPrepare(RaitonPvE) && CanPrepare(ChiPvE);

			if (!IsShadowWalking && SuitonWindow && !InTrickAttack && TrickAction.IsEnabled && CanPrepare(JinPvE))
			{
				if (hasKatonTargets && CanPrepare(HutonPvE))
				{
					SetNinjutsu(HutonPvE);
					return;
				}

				if (CanPrepare(SuitonPvE))
				{
					SetNinjutsu(SuitonPvE);
					return;
				}
			}

			if (hasKatonTargets && canGoka)
			{
				SetNinjutsu(GokaMekkyakuPvE);
			}
			else if (!hasKatonTargets && canHyosho)
			{
				SetNinjutsu(HyoshoRanryuPvE);
			}
			else if (hasKatonTargets && canKaton)
			{
				SetNinjutsu(KatonPvE);
			}
			else if (canRaiton)
			{
				SetNinjutsu(RaitonPvE);
			}
			else if (canGoka)
			{
				SetNinjutsu(GokaMekkyakuPvE);
			}
			else if (canHyosho)
			{
				SetNinjutsu(HyoshoRanryuPvE);
			}
			else if (canKaton)
			{
				SetNinjutsu(KatonPvE);
			}
		}
		else if (TenPvE.CanUse(out _, usedUp: ShadowWalkerNeeded || InTrickAttack || TenPvE.Cooldown.WillHaveXChargesGCD(2, 2, 0) || BurnMudraStacks) && _ninActionAim == null)
		{
			var hasKatonTargets = HasMudraTargets(KatonPvE);
			var canUseJin = JinPvE.CanUse(out _, usedUp: true);
			var poolForTrick = ShadowWalkerNeeded && !InTrickAttack && CanPrepare(JinPvE) && TrickAction.IsEnabled
				&& !TenPvE.Cooldown.WillHaveXChargesGCD(TenPvE.Cooldown.MaxCharges, 1, 0);
			if (hasKatonTargets)
			{
				if (canUseJin && CanPrepare(DotonPvE) && !HasDoton && !IsMoving && !IsLastGCD(true, DotonPvE)
					&& (!TenChiJinPvE.EnoughLevel || !TenChiJinPvE.Cooldown.WillHaveOneCharge(6))
					&& HasMudraTargets(DotonPvE))
				{
					SetNinjutsu(DotonPvE);
				}
				else if (CanPrepare(KatonPvE) && CanPrepare(ChiPvE))
				{
					SetNinjutsu(KatonPvE);
				}
			}

			//Vulnerable
			if (SuitonWindow && !IsShadowWalking && !HasTenChiJin && canUseJin && TrickAction.IsEnabled)
			{
				if (hasKatonTargets && CanPrepare(HutonPvE))
				{
					SetNinjutsu(HutonPvE);
				}
				else if (CanPrepare(SuitonPvE))
				{
					SetNinjutsu(SuitonPvE);
				}
			}

			//Single
			if (_ninActionAim == null && !poolForTrick)
			{
				if (CanPrepare(RaitonPvE) && CanPrepare(ChiPvE) && (!HasRaijuReady || RaijuStacks < 3))
				{
					SetNinjutsu(RaitonPvE);
				}
				else if (CanPrepare(FumaShurikenPvE))
				{
					SetNinjutsu(FumaShurikenPvE);
				}
			}
		}
	}
	#endregion

	#region Ninjutsu Execution
	private bool DoRabbitMedium(out IAction? act)
	{
		act = null;
		var ninjutsunId = AdjustId(NinjutsuPvE.ID);
		if (ninjutsunId == RabbitMediumPvE.ID)
		{
			if (RabbitMediumPvE.CanUse(out act))
			{
				return true;
			}

			ClearNinjutsu();
		}
		return false;
	}

	private bool DoTenChiJin(out IAction? act)
	{
		act = null;

		if (HasTenChiJin)
		{
			var tenId = AdjustId(TenPvE.ID);
			var chiId = AdjustId(ChiPvE.ID);
			var jinId = AdjustId(JinPvE.ID);

			//First
			if (tenId == FumaShurikenPvE_18873.ID
				&& !IsLastAction(false, FumaShurikenPvE_18875, FumaShurikenPvE_18873))
			{
				//AOE
				if (!HasDoton && HasMudraTargets(DotonPvE))
				{
					if (FumaShurikenPvE_18875.CanUse(out act))
					{
						return true;
					}
				}
				//Single
				if (FumaShurikenPvE_18873.CanUse(out act))
				{
					return true;
				}
			}

			//Second
			else if (tenId == KatonPvE_18876.ID && !IsLastAction(false, KatonPvE_18876))
			{
				if (KatonPvE_18876.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
			else if (chiId == RaitonPvE_18877.ID && !IsLastAction(false, RaitonPvE_18877))
			{
				if (RaitonPvE_18877.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
			//Others
			else if (jinId == SuitonPvE_18881.ID && !IsLastAction(false, SuitonPvE_18881))
			{
				if (SuitonPvE_18881.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
				{
					return true;
				}
			}
			else if (chiId == DotonPvE_18880.ID && !IsLastAction(false, DotonPvE_18880))
			{
				if (DotonPvE_18880.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoHyoshoRanryu(out IAction? act)
	{
		act = null;

		if (HoldEnhancedKassatsu)
		{
			return false;
		}

		if (_ninActionAim == HyoshoRanryuPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (HyoshoRanryuCurrent)
			{
				if (HyoshoRanryuPvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (JinPvE_18807.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (ChiPvE_18806.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoGokaMekkyaku(out IAction? act)
	{
		act = null;

		if (HoldEnhancedKassatsu)
		{
			return false;
		}

		if (_ninActionAim == GokaMekkyakuPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (GokaMekkyakuCurrent)
			{
				if (GokaMekkyakuPvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (TenPvE_18805.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (ChiPvE_18806.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoSuiton(out IAction? act)
	{
		act = null;

		if (_ninActionAim == SuitonPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (SuitonCurrent)
			{
				if (SuitonPvE.CanUse(out act))
				{
					return true;
				}
			}
			//Third
			else if (RaitonCurrent)
			{
				if (JinPvE_18807.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (ChiPvE_18806.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (FirstTen.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoDoton(out IAction? act)
	{
		act = null;

		if (KeepKassatsuinBurst)
		{
			return false;
		}

		if (_ninActionAim == DotonPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (DotonCurrent)
			{
				if (DotonPvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
			//Third
			else if (HyotonCurrent)
			{
				if (ChiPvE_18806.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (JinPvE_18807.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (FirstTen.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoHuton(out IAction? act)
	{
		act = null;

		if (_ninActionAim == HutonPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (HutonCurrent)
			{
				if (HutonPvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
			//Third
			else if (HyotonCurrent)
			{
				if (TenPvE_18805.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (JinPvE_18807.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (FirstChi.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoHyoton(out IAction? act)
	{
		act = null;

		if (KeepKassatsuinBurst)
		{
			return false;
		}

		if (_ninActionAim == HyotonPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (HyotonCurrent)
			{
				if (HyotonPvE.CanUse(out act))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (JinPvE_18807.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (FirstChi.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoRaiton(out IAction? act)
	{
		act = null;

		if (KeepKassatsuinBurst)
		{
			return false;
		}

		if (_ninActionAim == RaitonPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (RaitonCurrent)
			{
				if (RaitonPvE.CanUse(out act))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (ChiPvE_18806.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (FirstTen.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoKaton(out IAction? act)
	{
		act = null;

		if (KeepKassatsuinBurst)
		{
			return false;
		}

		if (_ninActionAim == KatonPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (KatonCurrent)
			{
				if (KatonPvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
			//Second
			else if (FumaShurikenCurrent)
			{
				if (TenPvE_18805.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (FirstChi.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool DoFumaShuriken(out IAction? act)
	{
		act = null;

		if (KeepKassatsuinBurst)
		{
			return false;
		}

		if (_ninActionAim == FumaShurikenPvE)
		{
			//Failed
			if (RabbitMediumCurrent)
			{
				ClearNinjutsu();
				act = null;
				return false;
			}
			//Action Execution
			else if (FumaShurikenCurrent)
			{
				if (FumaShurikenPvE.CanUse(out act))
				{
					return true;
				}
			}
			//First
			else if (NoActiveNinjutsu)
			{
				if (FirstTen.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}
		return false;
	}
	#endregion

	#region GCD Logic
	protected override bool EmergencyGCD(IAction? nextGCD, out IAction? act)
	{
		if (RabbitMediumPvE.CanUse(out act))
		{
			return true;
		}

		if (DoTenChiJin(out act))
		{
			return true;
		}

		if (DoRabbitMedium(out act))
		{
			return true;
		}

		if (_ninActionAim != null)
		{
			if (DoGokaMekkyaku(out act))
			{
				return true;
			}

			if (DoHuton(out act))
			{
				return true;
			}

			if (DoDoton(out act))
			{
				return true;
			}

			if (DoKaton(out act))
			{
				return true;
			}

			if (DoHyoshoRanryu(out act))
			{
				return true;
			}

			if (DoSuiton(out act))
			{
				return true;
			}

			if (DoHyoton(out act))
			{
				return true;
			}

			if (DoRaiton(out act))
			{
				return true;
			}

			if (DoFumaShuriken(out act))
			{
				return true;
			}
		}

		return base.EmergencyGCD(nextGCD, out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		if (!IsExecutingMudra && (InTrickAttack || InMug) && NoNinjutsu && !HasRaijuReady
			&& Player != null && !StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin)
			&& PhantomKamaitachiPvE.CanUse(out act))
		{
			return true;
		}

		if (!IsExecutingMudra)
		{
			if (FleetingRaijuPvE.CanUse(out act))
			{
				return true;
			}

			if (ForkedUse && ForkedRaijuPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (IsExecutingMudra)
		{
			return base.GeneralGCD(out act);
		}

		// AOE
		if (HakkeMujinsatsuPvE.CanUse(out act))
		{
			return true;
		}

		if (DeathBlossomPvE.CanUse(out act))
		{
			return true;
		}

		//Single
		if (AeolianEdgePvE.EnoughLevel)
		{
			// If ArmorCrushPvE is not yet available, checks if AeolianEdgePvE can be used.
			if (!ArmorCrushPvE.EnoughLevel)
			{
				if (AeolianEdgePvE.CanUse(out act))
				{
					return true;
				}
			}
			else
			{
				if (Kazematoi == 0 && ArmorCrushPvE.CanUse(out act))
				{
					return true;
				}
				else if (Kazematoi > 0 && AeolianEdgePvE.CanUse(out act) && AeolianEdgePvE.Target.Target != null && CanHitPositional(EnemyPositional.Rear, AeolianEdgePvE.Target.Target))
				{
					return true;
				}
				else if (Kazematoi < 4 && ArmorCrushPvE.CanUse(out act) && ArmorCrushPvE.Target.Target != null && CanHitPositional(EnemyPositional.Flank, ArmorCrushPvE.Target.Target))
				{
					return true;
				}
				else if (Kazematoi > 0 && AeolianEdgePvE.CanUse(out act))
				{
					return true;
				}
				else if (Kazematoi < 4 && ArmorCrushPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (GustSlashPvE.CanUse(out act))
		{
			return true;
		}

		if (SpinningEdgePvE.CanUse(out act))
		{
			return true;
		}

		//Range
		if (!IsExecutingMudra)
		{
			if (ThrowingDaggerPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (StateEnabled && AutoUnhide && IsHidden)
		{
			StatusHelper.StatusOff(StatusID.Hidden);
		}

		if (!InCombat && _ninActionAim == null && UseHide
			&& TenPvE.Cooldown.IsCoolingDown && HidePvE.CanUse(out act))
		{
			return true;
		}

		return base.GeneralGCD(out act);
	}
	#endregion
}

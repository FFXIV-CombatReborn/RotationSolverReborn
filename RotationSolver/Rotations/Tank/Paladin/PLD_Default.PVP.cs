namespace RotationSolver.Rotations.Tank.Paladin;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Tank/Paladin/PLD_Default.PVP.cs")]

public sealed class PLD_DefaultPvP : PaladinRotation
{
	#region Configurations
	public enum GuardianUsage : byte
	{
		[Description("Off")]
		NoGuardianUse,

		[Description("Freely use Guardian")]
		GuardianFree,

		[Description("Only with Hallowed Ground")]
		HallowedGuardianFree,
	}

	[RotationConfig(CombatType.PvP, Name = "Guardian Usage", Segmented = true)]
	public GuardianUsage GuardianUse { get; set; } = GuardianUsage.HallowedGuardianFree;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Guardian HP Threshold", Parent = nameof(GuardianUse), ParentValue = GuardianUsage.GuardianFree)]
	public float GuardianThreshold { get; set; } = 0.7f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Hallowed Guardian HP Threshold", Parent = nameof(GuardianUse), ParentValue = GuardianUsage.HallowedGuardianFree)]
	public float HallowedGuardianThreshold { get; set; } = 0.7f;
	#endregion

	#region oGCDs
	[RotationDesc(ActionID.HolySheltronPvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (RampartPvP.CanUse(out action))
		{
			return true;
		}

		if (HolySheltronPvP.CanUse(out action))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? action)
	{
		if (HasHostilesInMaxRange)
		{
			if (GuardianUse == GuardianUsage.GuardianFree)
			{
				if (GuardianPvP.CanUse(out action, skipStatusNeed: true) && GuardianPvP.Target.Target.GetHealthRatio() <= GuardianThreshold)
				{
					return true;
				}
			}

			if (GuardianUse == GuardianUsage.HallowedGuardianFree)
			{
				if (GuardianPvP.CanUse(out action) && GuardianPvP.Target.Target.GetHealthRatio() <= HallowedGuardianThreshold)
				{
					return true;
				}
			}
		}

		return base.GeneralAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (RampagePvP.CanUse(out action))
		{
			return true;
		}

		if (FullSwingPvP.CanUse(out action))
		{
			return true;
		}

		if (ImperatorPvP.CanUse(out action))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}

	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (BladeOfFaithPvP.CanUse(out action))
		{
			return true;
		}

		if (BladeOfTruthPvP.CanUse(out action))
		{
			return true;
		}

		if (BladeOfValorPvP.CanUse(out action))
		{
			return true;
		}

		if (ConfiteorPvP.CanUse(out action))
		{
			return true;
		}

		if (ShieldSmitePvP.CanUse(out action))
		{
			return true;
		}

		if (HolySpiritPvP.CanUse(out action))
		{
			return true;
		}

		if (AtonementPvP.CanUse(out action))
		{
			return true;
		}

		if (SupplicationPvP.CanUse(out action))
		{
			return true;
		}

		if (SepulchrePvP.CanUse(out action))
		{
			return true;
		}

		if (RoyalAuthorityPvP.CanUse(out action))
		{
			return true;
		}

		if (RiotBladePvP.CanUse(out action))
		{
			return true;
		}

		if (FastBladePvP.CanUse(out action))
		{
			return true;
		}

		if (HolySpiritPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}
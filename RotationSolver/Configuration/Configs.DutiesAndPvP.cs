namespace RotationSolver.Configuration;

internal partial class Configs
{
	#region Duty Specific
	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use flat damage or death actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockflatdamagedeathimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Slow actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockslowimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Petrification actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockpetrificationimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Paralysis actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockparalysisimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Interrupt actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockinterruptimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Blind actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockblindimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Stun actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockstunimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Sleep actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blocksleepimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Bind actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockbindimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use Heavy actions on immune enemies", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockheavyimmuneBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Don't use aspected actions on enemies immune to that aspect", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockimmuneBLU = true;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Only use actions of an aspect the enemy is weak to", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blocknonweakBLU = false;

	[Node("duties.themaskedcarnivale")]
	[ConditionBool, UI("Still allow unaspected actions", Filter = DutySpecificTheMaskedCarnivale, Parent = nameof(BlocknonweakBlu))]
	private static readonly bool _allowunaspectedBLU = true;

	[Node("duties.savage")]
	[ConditionBool, UI("O12S - Packet Filter logic",
	Description = "Treat OmegaM/OmegaF as immune if you have their corresponding Packet Filter status (also applies to Normal).",
	Filter = DutySpecificSavage)]
	private static readonly bool _o12sOmegaMF = true;

	[Node("duties.savage")]
	[ConditionBool, UI("M8S - Wolf Pack/Stone Pack logic",
	Description = "Treat Wolf of Wind/Wolf of Stone as immune if you don't have the matching status.",
	Filter = DutySpecificSavage)]
	private static readonly bool _m8sWindStone = true;

	[Node("duties.savage")]
	[ConditionBool, UI("M9S - Only use cleave logic",
	Description = "Fixes targeting when a nail, the boss and a flail are close together.",
	Filter = DutySpecificSavage)]
	private static readonly bool _m9sCleaveOnly = true;

	[Node("duties.savage")]
	[ConditionBool, UI("M9S - Cell targeting logic",
	Description = "Treat Cells as immune if you don't have the matching status.",
	Filter = DutySpecificSavage)]
	private static readonly bool _m9sCellTargeting = true;

	[Node("duties.savage")]
	[ConditionBool, UI("M9S - Adds targeting logic",
	Description = "Prioritize Doornail or Flail based on role and distance to target.",
	Filter = DutySpecificSavage)]
	private static readonly bool _m9sAdsTargeting = true;

	[Node("duties.savage")]
	[ConditionBool, UI("M10S - Firesnaking/Watersnaking targeting logic",
	Description = "Prioritize Red Hot if you have the firesnaking buff, and Deep Blue if you have the watersnaking buff (also applies to Normal).",
	Filter = DutySpecificSavage)]
	private static readonly bool _m10sBroTargeting = true;

	[Node("duties.extreme")]
	[ConditionBool, UI("Limitless Blue Extreme - Whaleback logic",
	Description = "Treat Bismarck Shell/Bismarck Corona as immune if you don't have the Whaleback status.",
	Filter = DutySpecificExtreme)]
	private static readonly bool _limitlessBlueTargeting = true;

	[Node("duties.extreme")]
	[ConditionBool, UI("Cinder Drift Extreme - Pall targeting logic",
	Description = "Treat Pall of Rage/Pall of Grief as immune if you don't have the matching status.",
	Filter = DutySpecificExtreme)]
	private static readonly bool _cinderDriftPallTargeting = true;

	[Node("duties.extreme")]
	[ConditionBool, UI("The Unmaking Extreme - Shadow logic",
	Description = "Treat Shadow as immune if you don't have the corresponding status.",
	Filter = DutySpecificExtreme)]
	private static readonly bool _theUnmakingShadow = true;

	[Node("duties.ultimate")]
	[ConditionBool, UI("The Epic of Alexander (Ultimate) - Jagd Doll logic",
	Description = "Treat Jagd Doll adds as immune below 25% HP.",
	Filter = DutySpecificUltimate)]
	private static readonly bool _teaJagdDoll = true;

	[Node("duties.ultimate")]
	[ConditionBool, UI("The Epic of Alexander (Ultimate) - True Heart logic",
	Description = "Treat the True Heart add as immune.",
	Filter = DutySpecificUltimate)]
	private static readonly bool _teaTrueHeart = true;

	[Node("duties.ultimate")]
	[ConditionBool, UI("The Omega Protocol (Ultimate) - Packet Filter logic",
	Description = "Treat OmegaM/OmegaF as immune if you have their corresponding Packet Filter status.",
	Filter = DutySpecificUltimate)]
	private static readonly bool _topOmegaMF = true;

	[Node("duties.ultimate")]
	[ConditionBool, UI("Futures Rewritten (Ultimate) - Crystal of Darkness logic",
	Description = "Treat the Crystal of Darkness add as immune.",
	Filter = DutySpecificUltimate)]
	private static readonly bool _fruCrystalOfDarkness = true;

	[Node("duties.ultimate")]
	[ConditionBool, UI("Dancing Mad (Ultimate) - Hero/Villain logic",
	Description = "Treat bosses as immune if you don't have the matching status.",
	Filter = DutySpecificUltimate)]
	private static readonly bool _dmuBossImmune = true;

	[Node("duties.dungeon")]
	[ConditionBool, UI("The Ghimlyt Dark - Colossus Rubricatus logic",
	Description = "Treat Colossus Rubricatus as immune while it's casting the scripted action that leads to its death.",
	Filter = DutySpecificDungeon)]
	private static readonly bool _colossusRubricatusImmune = true;

	[Node("duties.dungeon")]
	[ConditionBool, UI("Dohn Mheg - Liar's Lyre logic",
	Description = "Treat Liar's Lyre as immune if you don't have the Unfooled status.",
	Filter = DutySpecificDungeon)]
	private static readonly bool _dohnMhegLyre = true;

	[Node("duties.dungeon")]
	[ConditionBool, UI("The Meso Terminal - Jailer logic",
	Description = "Treat Jailers in the second boss fight as immune if you don't have the corresponding buff.",
	Filter = DutySpecificDungeon)]
	private static readonly bool _jailerImmune = true;

	[Node("duties.fieldops")]
	[ConditionBool, UI("Forked Tower: Blood - Dead Stars logic",
	Description = "Treat Triton/Nereid/Phobos as immune if you don't have the matching status.",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _forkedtowerDeadStar = true;

	[Node("duties.fieldops")]
	[ConditionBool, UI("Forked Tower: Magic - First boss Hero/Villain logic",
	Description = "Treat the first boss of Forked Tower as immune if you don't have the matching status.",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _forkedtowerFirstBossVillianHero = true;

	[Node("duties.fieldops")]
	[ConditionBool, UI("North Horn CE - Tiny Mage targeting logic",
	Description = "Treat Tiny Mage CE mobs as immune if you're more than 5 yalms away and they are not the farthest along their cast.",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _northHornTinyMage = true;

	[Node("duties.fieldops")]
	[ConditionBool, UI("Occult Crescent - Track elemental weaknesses",
	Description = "Tracks enemies' elemental weaknesses so you can report them to the developers. See Debug > Occult Crescent Weaknesses.",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _elementalWeaknessTracking = false;

	[Node("duties.deepdungeon")]
	[ConditionBool, UI("Pilgrim's Traverse - Eminent Grief logic",
	Description = "Treat Eminent Grief as immune if you don't have the Light Vengeance buff, and treat Devoured Eater as immune if you don't have the Dark Vengeance buff.",
	Filter = DutySpecificDeepDungeon)]
	private static readonly bool _eminent = true;

	[Node("duties.alliance")]
	[ConditionBool, UI("The Labyrinth of the Ancients - Thanatos logic",
	Description = "Treat Thanatos as immune if you don't have the Astral Realignment buff.",
	Filter = DutySpecificAlliance)]
	private static readonly bool _thanatosImmune = true;

	[Node("duties.alliance")]
	[ConditionBool, UI("The Void Ark - Irminsul and Sawtooth logic",
	Description = "Treat Irminsul and Sawtooth as immune if you don't have the corresponding buff.",
	Filter = DutySpecificAlliance)]
	private static readonly bool _irminsulSawtoothImmune = true;

	[Node("duties.alliance")]
	[ConditionBool, UI("The Puppets' Bunker - Superior Flight Unit logic",
	Description = "Treat each Superior Flight Unit as immune if you don't have the corresponding buff.",
	Filter = DutySpecificAlliance)]
	private static readonly bool _superiorFlightUnitImmune = true;

	[Node("duties.alliance")]
	[ConditionBool, UI("The Tower at Paradigm's Breach - Hansel and Gretel logic",
	Description = "Treat Hansel or Gretel as immune while you're at an angle where its shield would rebound damage onto you.",
	Filter = DutySpecificAlliance)]
	private static readonly bool _hanselorGretelShieldedImmune = true;

	[Node("duties.alliance")]
	[ConditionBool, UI("Jeuno: The First Walk - The Ark Angels logic",
	Description = "Treat each Ark Angel as immune if you don't have the corresponding buff.",
	Filter = DutySpecificAlliance)]
	private static readonly bool _jeunoBossImmune = true;

	[Node("duties.alliance")]
	[ConditionBool, UI("Windurst: The Third Walk - Alexander Resurrected logic",
	Description = "Treat Alexander and/or Gordius Systems as immune if they have Perfect Defense.",
	Filter = DutySpecificAlliance)]
	private static readonly bool _alexanderImmune = true;

	[Node("duties.chaoticalliance")]
	[ConditionBool, UI("Cloud of Darkness - Adds phase logic",
	Description = "Treat Cloud of Darkness/Stygian as immune if you don't have the corresponding buff.",
	Filter = DutySpecificChaoticAlliance)]
	private static readonly bool _codImmune = true;

	[Node("duties.variantdungeon")]
	[ConditionBool, UI("The Sil'dihn Subterrane - Drake adds logic",
	Description = "Treat certain drakes as immune so they die in the order needed for Variant path 12.",
	Filter = DutySpecificVariantDungeon)]
	private static readonly bool _drakeImmune = true;

	[Node("duties.treasuredungeon")]
	[ConditionBool, UI("Treasure dungeons - Timed mob logic",
	Description = "Prioritize the bonus loot mobs that leave after a while, such as the Gold Whisker and Altar Matanga. When both mobs of a pair are up, the Gold Whisker type is attacked before its larger partner.",
	Filter = DutySpecificTreasureDungeon)]
	private static readonly bool _treasuredungeontimed = true;

	[Node("duties.treasuredungeon")]
	[ConditionBool, UI("Treasure dungeons - Numbered mob logic",
	Description = "Attack mobs with number plates before anything else, lowest number in range first, for the extra loot mechanic. Use Strict numbered mob order to also stop attacks on higher numbers.",
	Filter = DutySpecificTreasureDungeon)]
	private static readonly bool _treasuredungeonnumbered = true;

	[Node("duties.treasuredungeon")]
	[ConditionBool, UI("Treasure dungeons - Strict numbered mob order",
	Description = "Treat mobs with number plates as immune while one with a lower number is alive, even if it is out of range. Also applies to targets you pick yourself.",
	Filter = DutySpecificTreasureDungeon)]
	private static readonly bool _treasuredungeonnumberedStrict = true;

	[Node("duties.crucibleoftheunbroken")]
	[ConditionBool, UI("Crucible of the Unbroken - Ymir logic",
	Description = "Prioritize the Sahagin Piece until it has Paralyzing Spikes, then the Ymir Shell, then the Ymir Piece once its shell is gone. Ymir is treated as immune while it has Vulnerability Down, and the spiked Sahagin while Ymir is up.",
	Filter = DutySpecificCrucibleOfTheUnbroken)]
	private static readonly bool _crucibleYmir = true;

	[Node("duties.crucibleoftheunbroken")]
	[ConditionBool, UI("Crucible of the Unbroken - Siren logic",
	Description = "Prioritize Crawling Pieces, which bind you in place.",
	Filter = DutySpecificCrucibleOfTheUnbroken)]
	private static readonly bool _crucibleSiren = true;
	#endregion

	#region PvP
	[Node("duties.pvp")]
	[JobConfig, UI("Use Guard below this HP",
		Filter = DutySpecificPvP)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	private readonly float _healthForGuard = 0.15f;

	[Node("duties.pvp")]
	[ConditionBool, UI("Ignore time to kill in PvP", Filter = DutySpecificPvP)]
	private static readonly bool _ignorePvPTTK = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Prioritize A-tier tomeliths in Shatter", Filter = DutySpecificPvP, Order = 1)]
	private static readonly bool _prioAtomelith = false;

	[Node("duties.pvp")]
	[ConditionBool, UI("Prioritize B-tier tomeliths in Shatter", Filter = DutySpecificPvP, Order = 1)]
	private static readonly bool _prioBtomelith = false;

	[Node("duties.pvp")]
	[JobConfig, UI("Ignore invincibility in PvP", Filter = DutySpecificPvP)]
	private static readonly bool _ignorePvPInvincibility = false;

	[Node("duties.pvp")]
	[ConditionBool, UI("Turn off when you die in PvP",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _autoOffWhenDeadPvP = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Turn off when a PvP match ends",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _autoOffPvPMatchEnd = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Turn on when a PvP match starts",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _autoOnPvPMatchStart = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Use the PvP state when turning RSR on in PvP",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _pvpStateControl = false;

	[Node("duties.pvp")]
	[ConditionBool, UI("Don't use actions while Guard is up",
		 Filter = DutySpecificPvP)]
	private static readonly bool _pvpGuardControl = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Cancel casts when the target gains Guard",
		Description = "Actions that ignore Guard keep casting.",
		Filter = DutySpecificPvP)]
	private static readonly bool _pvpGuardCancel = false;

	[Node("duties.pvp")]
	[ConditionBool, UI("Use Purify on Stun",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyStun = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Use Purify on Silence",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifySilence = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Use Purify on Deep Freeze",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyDeepFreeze = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Use Purify on Miracle of Nature",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyMiracleOfNature = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Use Purify on Heavy",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyHeavy = false;

	[Node("duties.pvp")]
	[ConditionBool, UI("Use Purify on Bind",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyBind = false;

	[Node("duties.pvp")]
	[ConditionBool, UI("Hold GCDs for heals below 50% HP (Experimental)",
		Description = "Stops the GCD rotation while you're below 50% HP and have over 2000 MP, so the MP goes to heals.",
		Filter = DutySpecificPvP)]
	private static readonly bool _pvpGCDLockControl = true;

	[Node("duties.pvp")]
	[ConditionBool, UI("Sprint with no target, even near enemies",
		 Filter = DutySpecificPvP)]
	private static readonly bool _pvpAllowSprintWithoutTarget = true;

	#endregion
}

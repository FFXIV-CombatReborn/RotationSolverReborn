using static RotationSolver.Configuration.ConfigTypes;

namespace RotationSolver.Configuration;

internal partial class Configs
{
	[Node("auto.intercept")]
	[ConditionBool, UI("Check intercepted movement actions with BossModReborn (Experimental)",
	Description = "Before RSR uses an intercepted movement action, or an action that moves you, ask BossModReborn whether the destination is safe.",
	Parent = nameof(InterceptAction3), Order = 1)]
	private static readonly bool _bmrSafetyCheckIntercept = false;

	[Node("auto.intercept")]
	[ConditionBool, UI("Intercept your action presses (PvE only)",
	Description = "Actions you press are queued, and RSR uses them at the right moment in its rotation.",
	Filter = AutoIntercept)]
	private static readonly bool _interceptAction3 = true;

	[Node("auto.intercept")]
	[ConditionBool, UI("Intercept spells",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptSpell3 = true;

	[Node("auto.intercept")]
	[ConditionBool, UI("Intercept weaponskills",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptWeaponskill3 = true;

	[Node("auto.intercept")]
	[ConditionBool, UI("Intercept abilities",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptAbility3 = true;

	[Node("auto.intercept")]
	[ConditionBool, UI("Intercept actions in macros",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptMacro = false;

	[Node("auto.intercept")]
	[ConditionBool, UI("Intercept actions that are on cooldown",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptCooldown = false;

	[Node("auto.intercept")]
	[ConditionBool, UI("Also pass your press to the game",
	Description = "The game handles your press as well as RSR. This causes clipping.",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptPassing = true;

	[Node("auto.intercept")]
	[UI("How long RSR keeps trying an intercepted action",
	Parent = nameof(InterceptAction3), Order = 1)]
	[Range(1, 10, ConfigUnitType.Seconds)]
	public float InterceptActionTime { get; set; } = 5;

	[Node("auto.intercept")]
	[ConditionBool, UI("Let BossModReborn Cooldown Planner actions through (Experimental)",
		Description = "When BossModReborn is loaded, actions planned in its Cooldown Planner pass through the intercept system while their window is active.",
		Parent = nameof(InterceptAction3), Order = 1)]
	private static readonly bool _useBMRPlan = false;

	[Node("auto.intercept")]
	[UI("Cooldown Planner look-ahead", Parent = nameof(UseBmrPlan),
		Description = "How far ahead to look for upcoming Cooldown Planner actions.")]
	[Range(1, 60, ConfigUnitType.Seconds, 1f)]
	public float BMRPlanLookAheadSeconds { get; set; } = 5f;

	/// <markdown file="Auto" name="AoE usage" section="Action Usage and Control">
	/// - Full: Use all available AoE actions.
	/// - Cleave: Use only single-target AoE actions.
	/// - Off: Do not use any AoE actions.
	/// </markdown>
	[Node("auto.actionusage")]
	[UI("AoE usage",
	Description = "Full: Use all available AoE actions.\nCleave: Use only AoE actions that need just one target, such as cleaves.\nOff: Do not use any AoE actions.",
	Filter = AutoActionUsage, Section = 1)]
	public AoEType AoEType { get; set; } = AoEType.Full;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Don't apply statuses to status-capped enemies",
	Filter = AutoActionUsage, Section = 1)]
	private static readonly bool _statuscap2 = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Time DoT refreshes from DoT ticks and time to kill (Experimental)",
		Description = "On: DoTs with potency data are refreshed on the last GCD that loses no tick, and skipped when the target will die before they out-damage your filler.\nOff: DoTs are refreshed a set number of GCDs before they run out.",
		Filter = AutoActionUsage, Section = 1)]
	private static readonly bool _useDotTickTiming = false;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Don't pull new enemies with AoE", Description = "Never use an AoE action that could hit enemies that aren't already hostile targets.",
		Filter = AutoActionUsage, Section = 1)]
	private static readonly bool _noNewHostiles = false;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn off during area transitions",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffBetweenArea = true;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn off during cutscenes",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffCutScene = true;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn off when you change jobs",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffSwitchClass = true;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn off when you die",
	Description = "PvE only. The PvP setting is under Duty > PvP.",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffWhenDead = true;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn off when a duty is completed",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffWhenDutyCompleted = true;

	[Node("ui.information")]
	[ConditionBool, UI("Show the changelog after an update",
	Filter = UiInformation)]
	private static readonly bool _changelogPopup = true;

	[Node("ui.information")]
	[ConditionBool, UI("Show RSR's state in the server info bar",
	Filter = UiInformation)]
	private static readonly bool _showInfoOnDtr = true;

	[Node("ui.information")]
	[UI("Server info bar style", Parent = nameof(ShowInfoOnDtr))]
	public DTRType DTRType { get; set; } = DTRType.DTRNormal;

	[Node("ui.information")]
	[ConditionBool, UI("Show a toast when RSR's state changes",
	Filter = UiInformation)]
	private static readonly bool _showInfoOnToast = false;

	[Node("extra")]
	[ConditionBool, UI("Lock movement while casting",
	Description = "Stops your character from moving while casting, and while using the actions ticked below.",
	Filter = Extra)]
	private static readonly bool _poslockCasting = false;

	[Node("extra")]
	[UI("", Action = ActionID.PassageOfArmsPvE, Parent = nameof(PoslockCasting))]
	public bool PosPassageOfArms { get; set; } = false;

	[Node("extra")]
	[UI("", Action = ActionID.FlamethrowerPvE, Parent = nameof(PoslockCasting))]
	public bool PosFlameThrower { get; set; } = false;

	[Node("extra")]
	[UI("", Action = ActionID.ImprovisationPvE, Parent = nameof(PoslockCasting))]
	public bool PosImprovisation { get; set; } = false;

	[Node("extra")]
	[UI("Unlock movement while holding both mouse buttons", Parent = nameof(PoslockCasting))]
	public bool PosLockMouse { get; set; } = false;

	[Node("extra")]
	[ConditionBool, UI("Don't break Passage of Arms",
	Description = "While Passage of Arms is up for AoE mitigation, RSR won't use actions that would end it.",
	Filter = Extra)]
	private static readonly bool _pldlockCasting = false;

	[Node("extra")]
	[ConditionBool, UI("Don't break Collective Unconscious",
	Description = "While Collective Unconscious is up for AoE mitigation, RSR won't use actions that would end it.",
	Filter = Extra)]
	private static readonly bool _astlockCasting = false;

	[Node("extra")]
	[ConditionBool, UI("Don't break Phantom Flurry",
	Description = "While Phantom Flurry is channeling, RSR won't use actions that would end it.",
	Filter = Extra)]
	private static readonly bool _blulockCasting = true;

	[Node("auto.itemusage")]
	[JobConfig, UI("Tincture usage",
	Description = "When to use gemdraughts and tinctures. Only rotations that support automatic tincture usage follow this.",
	Filter = AutoItemUsage, Section = 0, PvPFilter = JobFilterType.NoJob)]
	private readonly TinctureUseType _TinctureType = TinctureUseType.InHighEndDuty;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use anti-knockback actions",
	Description = "Use Arm's Length and Surecast when an enemy casts an action on the Knockback list.",
	Filter = AutoActionUsage, Section = 2, Order = 1)]
	private static readonly bool _useKnockback = true;

	[Node("auto.itemusage")]
	[ConditionBool, UI("Use HP potions",
	Description = "Enable individual potions in Actions > Item.",
	Filter = AutoItemUsage, Section = 1, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _useHpPotions = false;

	[Node("auto.itemusage")]
	[UI("Use HP potions below this HP", Parent = nameof(UseHpPotions), Order = 0)]
	[Range(0, 1, ConfigUnitType.Percent, 0.002f)]
	public float UseHpPotionsPercent { get; set; } = 0.5f;

	[Node("auto.itemusage")]
	[ConditionBool, UI("Use HP potions out of combat", Parent = nameof(UseHpPotions), Order = 1)]
	private static readonly bool _useHpPotionsOutOfCombat = false;

	[Node("auto.itemusage")]
	[UI("Stop using HP potions when enemies will die within",
	Description = "In combat, stop using HP potions when the enemies' average time to kill is below this. Set to 0 to disable.",
	Parent = nameof(UseHpPotions), Order = 2)]
	[Range(0, 30, ConfigUnitType.Seconds, 0.02f)]
	public float UseHpPotionsTimeToKill { get; set; } = 0f;

	[Node("auto.itemusage")]
	[ConditionBool, UI("Only when no healer is present or alive", Parent = nameof(UseHpPotions), Order = 3)]
	private static readonly bool _useHpPotionsOnlyWhenNoHealer = false;

	[Node("auto.itemusage")]
	[ConditionBool, UI("Use MP potions",
	Description = "Enable individual potions in Actions > Item.",
	Filter = AutoItemUsage, Section = 2, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _useMpPotions = false;

	[Node("auto.itemusage")]
	[UI("Use MP potions below this MP", Parent = nameof(UseMpPotions), Order = 0)]
	[Range(0, 1, ConfigUnitType.Percent, 0.002f)]
	public float UseMpPotionsPercent { get; set; } = 0.5f;

	[Node("auto.itemusage")]
	[ConditionBool, UI("Use MP potions out of combat", Parent = nameof(UseMpPotions), Order = 1)]
	private static readonly bool _useMpPotionsOutOfCombat = false;

	[Node("auto.itemusage")]
	[ConditionBool, UI("Use Phoenix Down (Experimental)",
	Filter = AutoItemUsage, Section = 3, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _usePhoenixDown = false;

	[Node("auto.itemusage")]
	[ConditionBool, UI("Only when no one who can raise is alive",
	Parent = nameof(UsePhoenixDown))]
	private static readonly bool _usePhoenixDownHealerLogic = true;

	[Node("target")]
	[ConditionBool, UI("Use AoE on marked targets",
	Description = "AoE actions may hit targets with attack markers.",
	Parent = nameof(ChooseAttackMark))]
	private static readonly bool _canAttackMarkAOE = true;

	[Node("ui.hotbars")]
	[ConditionBool, UI("Teaching mode",
		Description = "Highlights the action RSR would use next on your hotbars.",
		Filter = UiHotbars)]
	private static readonly bool _teachingMode = false;

	[Node("ui.hotbars")]
	[ConditionBool, UI("Target what the rotation suggests in combat",
		Description = "Switches your target to the suggested action's target. Useful for tanks and healers, whose best target can differ from the one you have selected.",
		Parent = nameof(TeachingMode))]
	private static readonly bool _teachingModeAutoTarget = false;

	[Node("ui.hotbars")]
	[ConditionBool, UI("Show target hint in Next Action window",
		Description = "Shows the suggested target's name below the Next Action icon: orange if you don't have it selected, green if you do.",
		Parent = nameof(TeachingMode))]
	private static readonly bool _teachingModeShowTargetHint = false;

	[Node("ui.hotbars")]
	[ConditionBool, UI("Show button presses on hotbars",
		Description = "Plays the pressed effect on the hotbar slot when RSR uses an action.",
		Filter = UiHotbars)]
	private static readonly bool _keyboardNoise = true;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn on Auto mode when a countdown starts",
		Filter = BasicAutoSwitch, Section = 1)]
	private static readonly bool _startOnCountdown = true;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Use Manual mode instead",
			   Parent = nameof(StartOnCountdown))]
	private static readonly bool _countdownStartsManualMode = false;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn off if combat starts before the countdown ends",
		Filter = BasicAutoSwitch, Section = 1)]
	private static readonly bool _cancelStateOnCombatBeforeCountdown = false;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Let RSR turn itself on",
		Description = "Needed for the settings below. They turn RSR's autorotation on without any input from you.",
		Filter = BasicAutoSwitch, Section = 2)]
	private static readonly bool _AutoOnYes = false;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn on Manual mode when you're attacked",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnAttackedBySomeone2 = false;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn on Auto mode when your party is in combat",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnPartyIsInCombat2 = false;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn on Auto mode when your alliance is in combat",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnAllianceIsInCombat2 = false;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn on Auto mode in combat in field operations",
			   Description = "Bozja, Eureka, and Occult Crescent FATEs and critical engagements.",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnFieldOpInCombat2 = false;

	[Node("healing")]
	[ConditionBool, UI("Use healing abilities as a non-healer",
		Description = "Lets tanks and DPS heal with abilities such as Vercure and Bloodbath.",
		Filter = HealingActionCondition, Section = 4)]
	private static readonly bool _useHealWhenNotAHealer = true;

	[Node("auto.actionusage")]
	[JobConfig, UI("Interrupt enemy casts",
		Filter = AutoActionUsage, Section = 3,
		PvEFilter = JobFilterType.Interrupt,
		PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _interruptibleMoreCheck = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Provoke any enemy not on the Don't provoke list",
		Description = "Skips RSR's usual checks for whether an enemy is worth provoking.",
		Filter = AutoActionUsage, Section = 3,
		PvEFilter = JobFilterType.Tank)]
	private static readonly bool _provokeAnything = false;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Stop casting when the target dies",
		Filter = AutoActionUsage, Section = 3)]
	private static readonly bool _useStopCasting = false;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Dispel every dispellable debuff",
		Description = "Otherwise, while enemies are nearby, RSR focuses on the debuffs in the Dispellable debuffs list.",
		Filter = AutoActionUsage, Section = 4,
		PvEFilter = JobFilterType.Dispel, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _dispelAll = false;

	[Node("debug")]
	[ConditionBool, UI("Debug mode", Filter = Debug)]
	private static readonly bool _inDebug = false;

	[Node("debug")]
	[ConditionBool, UI("Enable the action tracer (only at a developer's request)", Filter = Debug)]
	private static readonly bool _enableActionTracer = false;

	[Node("debug")]
	[ConditionBool, UI("Mirror tracer output to the Dalamud log",
		Parent = nameof(EnableActionTracer))]
	private static readonly bool _traceMirrorToPluginLog = false;

	[Node("basic.commands")]
	[ConditionBool, UI("Make /rotation Manual a toggle",
		Filter = BasicCommands)]
	private static readonly bool _toggleManual = false;

	[Node("basic.commands")]
	[ConditionBool, UI("Make /rotation Auto a toggle",
		Description = "When off, using /rotation Auto again cycles to your next targeting type.",
		Filter = BasicCommands)]
	private static readonly bool _toggleAuto = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Show State window",
		Description = "A small Auto / Manual / Off switch for the autorotation state. /rotation Control shows and hides it too.",
		Filter = UiWindows)]
	private static readonly bool _showStateControlWindow = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Only show RSR windows in duties or near enemies",
		Description = "Applies to the Control, Next Action, Intercepted Action and Action Timeline windows, and to teaching mode. Enemies count as near within 25 yalms.",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _onlyShowWithHostileOrInDuty = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Show Control window",
		Filter = UiWindows)]
	private static readonly bool _showControlWindow = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Lock Control window",
		Parent = nameof(ShowControlWindow))]
	private static readonly bool _isControlWindowLock = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Show special buttons",
		Description = "The Heal, Defense, Movement and Rotation buttons on the Control window. The button at the top right of the window shows and hides them too.",
		Parent = nameof(ShowControlWindow))]
	private static readonly bool _showControlWindowSpecials = true;

	[Node("ui.windows")]
	[ConditionBool, UI("Show Next Action window", Filter = UiWindows)]
	private static readonly bool _showNextActionWindow = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Show Intercepted Action window",
		Description = "Shows the action you pressed that RSR is waiting to use.",
		Filter = UiWindows)]
	private static readonly bool _showInterceptedActionWindow = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Make info windows click-through",
		Description = "Applies to the Next Action and Intercepted Action windows.",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _isInfoWindowNoInputs = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Lock info windows in place",
		Description = "Applies to the Next Action and Intercepted Action windows.",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _isInfoWindowNoMove = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Show keybind (Experimental)",
		Description = "Show the keybind of the hotbar slot that holds the next action. Only visible hotbars are checked.",
		Parent = nameof(ShowNextActionWindow))]
	private static readonly bool _showNextActionKeybind = false;

	[Node("ui.windows")]
	[UI("Window size",
		Description = "Scales the whole Next Action window: the action icon, the GCD bar, the keybind and the target hint.",
		Parent = nameof(ShowNextActionWindow))]
	[Range(0.5f, 3f, ConfigUnitType.Percent, 0.01f)]
	public float NextActionWindowScale { get; set; } = 1f;

	[Node("ui.windows")]
	[ConditionBool, UI("Use the game's cooldown overlay",
		Description = "Draws cooldowns on the Control window's action icons the way the game's hotbars do.",
		Parent = nameof(ShowControlWindow))]
	private static readonly bool _useOriginalCooldown = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Always show cooldowns on action icons",
		Description = "Applies to the Control and Next Action windows.",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _showCooldownsAlways = false;

	[Node("ui.information")]
	[ConditionBool, UI("Show tooltips",
		Filter = UiInformation)]
	private static readonly bool _showTooltips = true;

	[Node("ui.hotbars")]
	[ConditionBool, UI("Add Enable/Disable to the action right-click menu",
		Description = "Adds an entry to the game's action context menu that enables or disables the action in RSR.",
		Filter = UiHotbars)]
	private static readonly bool _showContext = true;

	[Node("ui.information")]
	[ConditionBool, UI("Show tips at the top of the settings window",
		Description = "A different tip shows every 7 seconds.",
		Filter = UiInformation)]
	private static readonly bool _showHints = true;

	[Node("ui.hotbars")]
	[ConditionBool, UI("Tint disabled actions on hotbars",
		Description = "Actions you have disabled in RSR are tinted on the game's hotbars.",
		Filter = UiHotbars)]
	private static readonly bool _reddenDisabledHotbarActions = false;

	[Node("ui.hotbars")]
	[AllowTransparency]
	[UI("Tint color", Parent = nameof(ReddenDisabledHotbarActions))]
	public Vector4 HotbarDisabledTintColor { get; set; } = new(1f, 0f, 0f, 0.40f);

	[Node("ui.customize")]
	[UI("Language",
		Description = "The language RSR's own text is shown in. Game names such as actions and statuses follow your game client.",
		Filter = UiCustomize)]
	public PluginLanguage UiLanguage { get; set; } = PluginLanguage.Auto;

	[Node("ui.customize")]
	[UI("Accent color",
		Description = "The whole color scheme is built from this one color. Pick a preset, or the last swatch for your own color.",
		Filter = UiCustomize)]
	public Vector4 UiAccentColor { get; set; } = new(0.690f, 0.125f, 0.122f, 1f);

	[Node("ui.customize")]
	[UI("Text size",
		Description = "Scales the text, on top of Dalamud's own font size.",
		Filter = UiCustomize)]
	[Range(0.75f, 2f, ConfigUnitType.Multiplier, Step = 0.05f)]
	public float UiTextScale { get; set; } = 1f;

	[Node("ui.customize")]
	[UI("Text contrast",
		Description = "Brightens text and descriptions against the background. 0% is the standard look.",
		Filter = UiCustomize)]
	[Range(0f, 1f, ConfigUnitType.Percent, Step = 0.05f)]
	public float UiTextContrast { get; set; } = 0f;

	[Node("ui.customize")]
	[UI("Control size",
		Description = "Scales buttons, switches, fields and the other controls.",
		Filter = UiCustomize)]
	[Range(0.75f, 2f, ConfigUnitType.Multiplier, Step = 0.05f)]
	public float UiElementScale { get; set; } = 1f;

	[Node("ui.customize")]
	[UI("Spacing",
		Description = "Scales the space around and between things, without resizing them.",
		Filter = UiCustomize)]
	[Range(0.5f, 2f, ConfigUnitType.Multiplier, Step = 0.05f)]
	public float UiPaddingScale { get; set; } = 1f;

	[Node("ui.customize")]
	[UI("Animation length",
		Description = "How long animations take, such as folding a window or opening a card. 0% turns them off.",
		Filter = UiCustomize)]
	[Range(0f, 2f, ConfigUnitType.Percent, Step = 0.05f)]
	public float UiMotionScale { get; set; } = 1f;

	[Node("ui.customize")]
	[UI("Compact layout",
		Description = "Tighter padding and shorter rows, so more fits on screen.",
		Filter = UiCustomize, Order = 1)]
	public bool UiCompactLayout { get; set; } = false;

	[Node("ui.customize")]
	[ConditionBool, UI("Inline descriptions",
		Description = "Show each setting's description under its name. Turn it off to show descriptions on hover instead.",
		Filter = UiCustomize, Order = 2)]
	private static readonly bool _uiInlineDescriptions = true;

	[Node("ui.customize")]
	[UI("Icons-only sidebar",
		Description = "Turn the sidebar into a narrow strip of icons. Hover an icon to see its name.",
		Filter = UiCustomize, Order = 3)]
	public bool UiIconSidebar { get; set; } = false;

	[Node("basic.commands")]
	[ConditionBool, UI("Show a toast when a command queues an action",
		Description = "Confirms each action that a /rotation DoAction command adds to the queue.",
		Filter = BasicCommands, Section = 2)]
	private static readonly bool _showToastsAboutDoAction = false;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Stop acting while an enemy casts a Gaze/Stop action (Experimental)",
		Description = "Uses the actions on the Gaze/Stop list.",
		Filter = AutoActionUsage, Section = 3)]
	private static readonly bool _castingStop = false;

	[Node("auto.actionusage")]
	[UI("Stop this long before the cast finishes", Parent = nameof(CastingStop))]
	[Range(0, 15, ConfigUnitType.Seconds)]
	public float CastingStopTime { get; set; } = 2.5f;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Stop for the whole cast", Parent = nameof(CastingStop))]
	private static readonly bool _castingStopCalculate = false;

	[Node("healing")]
	[ConditionBool, UI("Automatic healing thresholds", Filter = HealingActionCondition)]
	private static readonly bool _autoHeal = true;

	[Node("healing")]
	[ConditionBool, UI("Stop single-target GCD heals once the target is above the threshold (Experimental)", Filter = HealingActionCondition, Description = "If another healer's healing puts the target above the healing threshold while you're casting, the cast is interrupted so you don't waste MP.")]
	private static readonly bool _stopHealingAfterThresholdExperimental2 = false;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use oGCD abilities", Filter = AutoActionUsage)]
	private static readonly bool _useAbility = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use duty actions", Filter = AutoActionUsage,
		Description = "Allow the duty rotation to use duty actions, such as Bozja Lost Actions, Occult Crescent Phantom actions and Variant actions. Manually used or intercepted duty actions are unaffected.")]
	private static readonly bool _useDutyActions = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Burst automatically",
		Description = "RSR keeps the Burst state on, so rotations use their burst abilities as soon as they're ready. Turn this off to time burst yourself with the Burst special state.",
		Filter = AutoActionUsage)]
	private static readonly bool _autoBurst = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Check movement actions with BossModReborn (Experimental)",
		Description = "Before RSR uses a movement action, or an action that moves you, on its own, ask BossModReborn whether the destination is safe.",
		Filter = AutoActionUsage)]
	private static readonly bool _bmrSafetyCheckAuto = false;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use defensive actions", Filter = AutoActionUsage, Section = 2, Description = "Turn this off if you'd rather plan defensive actions yourself, for example in raids.")]
	private static readonly bool _useDefenseAbility = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use single-target defensive actions", Parent = nameof(UseDefenseAbility))]
	private static readonly bool _useSTDefense = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use AoE defensive actions", Parent = nameof(UseDefenseAbility))]
	private static readonly bool _useAOEDefense = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use BossModReborn's timeline for proactive mitigation",
		Description = "When BossModReborn is loaded, RSR uses its timeline to use defensive actions before raidwides and tankbusters hit.",
		Parent = nameof(UseDefenseAbility), Order = 2)]
	private static readonly bool _useBMRTimeline = false;

	[Node("auto.actionusage")]
	[UI("Area mitigation lead time", Description = "How long before a raidwide to use area mitigation.", Parent = nameof(UseBmrTimeline))]
	[Range(1, 15, ConfigUnitType.Seconds, 0.5f)]
	public float BMRRaidwideMitWindow { get; set; } = 5f;

	[Node("auto.actionusage")]
	[UI("Tankbuster mitigation lead time", Description = "How long before a tankbuster to use single-target mitigation.", Parent = nameof(UseBmrTimeline),
		PvEFilter = JobFilterType.Tank)]
	[Range(1, 10, ConfigUnitType.Seconds, 0.5f)]
	public float BMRTankbusterMitWindow { get; set; } = 3f;

	[Node("auto.actionusage")]
	[UI("Anti-knockback lead time", Description = "How long before a knockback to use anti-knockback actions.", Parent = nameof(UseBmrTimeline))]
	[Range(1, 10, ConfigUnitType.Seconds, 0.5f)]
	public float BMRKnockbackWindow { get; set; } = 3f;

	[Node("auto.actionusage")]
	[UI("Use tank mitigation when this many enemies target you", Parent = nameof(UseDefenseAbility), Order = 1,
		PvEFilter = JobFilterType.Tank)]
	[Range(1, 8, ConfigUnitType.None, 0.05f)]
	public int AutoDefenseNumber { get; set; } = 2;

	[Node("auto.actionusage")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	[UI("Use tank mitigation below this HP", Parent = nameof(UseDefenseAbility),
		PvEFilter = JobFilterType.Tank)]
	private readonly float _healthForAutoDefense = 1;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use tank stance", Parent = nameof(UseAbility),
		PvEFilter = JobFilterType.Tank)]
	private static readonly bool _autoTankStance = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Provoke when there is another tank in the party", Description = "Provoke an enemy that is attacking a non-tank party member, while there is more than one tank in the party.",
		Parent = nameof(UseAbility), PvEFilter = JobFilterType.Tank)]
	private static readonly bool _autoProvokeForTank = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use True North",
		Parent = nameof(UseAbility),
		PvEFilter = JobFilterType.Melee)]
	private static readonly bool _autoUseTrueNorth = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use movement speed abilities out of combat in duties", Parent = nameof(UseAbility))]
	private static readonly bool _autoSpeedOutOfCombat = true;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Use movement speed abilities out of combat outside duties", Parent = nameof(UseAbility))]
	private static readonly bool _autoSpeedOutOfCombatNoDuty = false;

	[Node("auto.actionusage")]
	[ConditionBool, UI("Sprint when a party tank sprints (non-tanks only)", Parent = nameof(UseAbility))]
	private static readonly bool _autoSprintWithTank = false;

	[Node("healing")]
	[ConditionBool, UI("Use beneficial ground-targeted actions", Description = "Places ground-targeted heals like Asylum, Sacred Soil and Earthly Star. RSR tries these spots in order:\r\n1. The party tank, when that option is on.\r\n2. The closest saved spot in this map's Beneficial AoE locations, when you are near it. Trials and full-party raids with no saved spot use the arena center.\r\n3. The boss.\r\n4. A point between you and the party member the boss is targeting.\r\n5. Your own position.\r\nEvery spot is kept inside the action's range and your line of sight.", Filter = HealingActionCondition, Section = 5)]
	private static readonly bool _useGroundBeneficialAbility = true;

	[Node("healing")]
	[JobConfig, UI("Use them while moving", Parent = nameof(UseGroundBeneficialAbility))]
	private static readonly bool _useGroundBeneficialAbilityWhenMoving = false;

	[Node("healing")]
	[JobConfig, UI("Always place them on yourself", Description = "Skips RSR's usual placement logic.", Parent = nameof(UseGroundBeneficialAbility))]
	private static readonly bool _useGroundBeneficialAbilityOnlySelf = false;

	[Node("healing")]
	[JobConfig, UI("Place them on the party tank when there is one", Description = "Skips RSR's usual placement logic.", Parent = nameof(UseGroundBeneficialAbility))]
	private static readonly bool _useTargetTankForGroundHeal = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Show Action Timeline window",
		Description = "A scrolling record of the actions you use: GCDs on the top lane with their cast and recast, oGCDs beneath them with their animation lock.",
		Filter = UiWindows)]
	private static readonly bool _showActionTimelineWindow = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Lock timeline",
		Description = "Stops the timeline from being moved or resized. Hover over it to unlock it again.",
		Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _isActionTimelineLock = false;

	[Node("ui.windows")]
	[UI("Timeline size",
		Description = "Scales the whole timeline: the icons, the lanes and how far a second stretches.",
		Parent = nameof(ShowActionTimelineWindow))]
	[Range(0.5f, 3f, ConfigUnitType.Percent, 0.01f)]
	public float ActionTimelineWindowScale { get; set; } = 1f;

	[Node("ui.windows")]
	[ConditionBool, UI("Only show timeline in combat", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineOnlyInCombat = true;

	[Node("ui.windows")]
	[ConditionBool, UI("Only show timeline when RSR is active", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineOnlyWhenActive = true;

	[Node("ui.windows")]
	[ConditionBool, UI("Show oGCD actions in timeline", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineShowOGCD = true;

	[Node("ui.windows")]
	[ConditionBool, UI("Show auto-attacks in timeline", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineShowAutoAttack = false;

	[Node("ui.windows")]
	[ConditionBool, UI("Save timeline to JSON file after combat", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineSaveToFile = false;

	[Node("lists.castingarea")]
	[ConditionBool, UI("Record enemy AoE actions", Filter = ListCastingArea)]
	private static readonly bool _recordCastingArea = true;

	[Node("basic.autoswitch")]
	[ConditionBool, UI("Turn off after combat ends",
		Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffAfterCombat = true;

	[Node("ui.information")]
	[ConditionBool, UI("Count RSR's action clicks",
		Description = "Shows how many times RSR has clicked actions for you on the About page.",
		Filter = UiInformation)]
	private static readonly bool _enableClickingCount = true;

	[Node("ui.information")]
	[ConditionBool, UI("Hide all warnings",
		Filter = UiInformation)]
	private static readonly bool _hideWarning = false;

	[Node("healing")]
	[ConditionBool, UI("Only heal yourself as a non-healer",
		Filter = HealingActionCondition, Section = 4)]
	private static readonly bool _onlyHealSelfWhenNoHealer = false;

	[Node("healing")]
	[ConditionBool, UI("Only heal as a non-healer when no healer is alive",
	Description = "Tanks and DPS only use healing abilities when the party has no healer, or every healer is dead.",
	Filter = HealingActionCondition, Section = 4)]
	private static readonly bool _onlyHealAsNonHealIfNoHealers = false;

	[Node("basic.commands")]
	[ConditionBool, UI("Show changed settings in chat",
		Description = "Prints the setting and its new value when a /rotation Settings command changes it.",
		Filter = BasicCommands, Section = 2)]
	private static readonly bool _ShowToggledSettingInChat = false;

	[Node("lists.knockback")]
	[ConditionBool, UI("Record enemy knockback actions", Filter = ListKnockback)]
	private static readonly bool _recordKnockbackies = false;

	#region Float
	[Node("basic.autoswitch")]
	[UI("Turn off after this long out of combat",
		Parent = nameof(AutoOffAfterCombat))]
	[Range(0, 600, ConfigUnitType.Seconds)]
	public float AutoOffAfterCombatTime { get; set; } = 30;

	[Node("target")]
	[UI("Vision cone angle", Parent = nameof(OnlyAttackInVisionCone))]
	[Range(0, 90, ConfigUnitType.Degree, 0.02f)]
	public float AngleOfVisionCone { get; set; } = 45;

	[Node("auto.actionusage")]
	[UI("Melee ranged action offset",
		Description = "Melee jobs use their ranged attack only when the target is this much farther than melee range.",
		Filter = AutoActionUsage, Order = 1,
		PvEFilter = JobFilterType.Melee, PvPFilter = JobFilterType.Melee)]
	[Range(0, 5, ConfigUnitType.Yalms, 0.02f)]
	public float MeleeRangedOffset { get; set; } = 1;

	[Node("healing")]
	[UI("When the lowest party HP is below", Parent = nameof(HealWhenNothingTodo))]
	[Range(0, 1, ConfigUnitType.Percent, 0.002f)]
	public float HealWhenNothingTodoBelow { get; set; } = 0.8f;

	[Node("healing")]
	[UI("Heal tanks first below this HP",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	public float HealthTankRatio { get; set; } = 0.45f;

	[Node("healing")]
	[UI("Heal healers first below this HP",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	public float HealthHealerRatio { get; set; } = 0.4f;

	[Node("healing")]
	[UI("Heal yourself first below this HP",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	public float HealthSelfRatio { get; set; } = 0.4f;

	[Node("auto.actionusage")]
	[UI("Dispel delay range",
		Description = "RSR waits a random time in this range before dispelling.",
		Filter = AutoActionUsage, Section = 4, Order = 1,
		PvEFilter = JobFilterType.Dispel, PvPFilter = JobFilterType.NoJob)]
	[Range(0, 10, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 EsunaDelay { get; set; } = new(0f, 0f);

	#region Raise
	[Node("raise")]
	[JobConfig, UI("Raise before healing or mitigating",
		Filter = RaiseActionCondition)]
	private static readonly bool _raisePlayerFirst = false;

	[Node("raise")]
	[JobConfig, UI("Raise with Swiftcast or Dualcast", Description = "If this is off, RSR never uses Swiftcast or Dualcast to raise.",
		Filter = RaiseActionCondition)]
	private static readonly bool _raisePlayerBySwift = true;

	[Node("raise")]
	[JobConfig, UI("Hard-cast raise",
		Filter = RaiseActionCondition)]
	private readonly HardCastRaiseType _HardCastRaiseType = HardCastRaiseType.HardCastNormal;

	[Node("raise")]
	[JobConfig, UI("Who to raise",
		Filter = RaiseActionCondition)]
	private readonly RaiseType _RaiseType = RaiseType.PartyOnly;

	[Node("raise")]
	[JobConfig, UI("Raise players with Brink of Death",
		Filter = RaiseActionCondition)]
	private static readonly bool _raiseBrinkOfDeath = true;

	[Node("raise")]
	[JobConfig, UI("Raise non-healers from the bottom of the party list up",
		Description = "For the second healer in a light party.",
		Filter = RaiseActionCondition)]
	private static readonly bool _h2 = false;

	[Node("raise")]
	[JobConfig, UI("Raise Red Mages and Summoners first when no tanks or healers are dead",
		Filter = RaiseActionCondition)]
	private static readonly bool _offRaiserRaise = false;

	[Node("raise")]
	[UI("Raise delay range",
		Description = "RSR waits a random time in this range before raising.",
		Filter = RaiseActionCondition, Section = 1)]
	[Range(0, 10, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 RaiseDelay2 { get; set; } = new(3f, 3f);

	[Node("raise")]
	[Range(0, 10000, ConfigUnitType.None, 100)]
	[UI("Don't raise below this MP",
		Filter = RaiseActionCondition, Section = 1)]
	public int LessMPNoRaise { get; set; } = 2400;
	#endregion

	[Node("healing")]
	[UI("AoE heal HP spread", Description = "The largest standard deviation of party HP at which RSR still uses AoE heals instead of single-target heals. Lower values need the party's HP to be closer together. Most players can leave this alone.",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 0.5f, ConfigUnitType.Percent, 0.02f)]
	public float HealthDifference { get; set; } = 0.25f;

	[Node("healing")]
	[ConditionBool, UI("Heal party members out of combat",
		Filter = HealingActionCondition, Section = 2)]
	private static readonly bool _healOutOfCombat = false;

	[Node("healing")]
	[ConditionBool, UI("Heal solo instance NPCs (Experimental)", Description = "Only enable as needed.",
		Filter = HealingActionCondition, Section = 3, Order = 1)]
	private static readonly bool _friendlyBattleNPCHeal = false;

	[Node("healing")]
	[ConditionBool, UI("Heal and raise party NPCs",
		Filter = HealingActionCondition, Section = 3)]
	private static readonly bool _friendlyPartyNPCHealRaise3 = true;

	[Node("healing")]
	[ConditionBool, UI("Treat your chocobo as a party member",
		Filter = HealingActionCondition, Section = 3, Order = 1)]
	private static readonly bool _chocoboPartyMember = false;

	[Node("healing")]
	[ConditionBool, UI("Treat your focus target as a party member in alliance raids (Experimental)", Description = "Includes chaotic alliance raids.",
		Filter = HealingActionCondition, Section = 3, Order = 1)]
	private static readonly bool _focusTargetIsParty = false;

	[Node("healing")]
	[ConditionBool, UI("Use GCD heals when there's nothing else to do",
		Filter = HealingActionCondition, Section = 2)]
	private static readonly bool _healWhenNothingTodo = true;

	[Node("healing")]
	[ConditionBool, UI("Give tankbuster mitigation to the lower-HP tank",
		Filter = HealingActionCondition, Section = 1)]
	private static readonly bool _priolowtank = false;

	[Node("basic.commands")]
	[UI("Special state duration",
		Description = "How long a special state, such as Heal Area or Burst, lasts when a /rotation Special command turns it on.",
		Filter = BasicCommands, Section = 1)]
	[Range(1, 20, ConfigUnitType.Seconds, 1f)]
	public float SpecialDuration { get; set; } = 3;

	[Node("auto.actionusage")]
	[UI("Stop casting delay range", Parent = nameof(UseStopCasting))]
	[Range(0, 3, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 StopCastingDelay { get; set; } = new(0.5f, 1);

	[Node("healing")]
	[UI("Downtime healing delay range", Parent = nameof(HealWhenNothingTodo))]
	[Range(0, 5, ConfigUnitType.Seconds, 0.05f)]
	public Vector2 HealWhenNothingTodoDelay { get; set; } = new(0.5f, 1);

	[Node("basic.timer")]
	[UI("Countdown lead time",
		Description = "How long before the countdown ends RSR starts casting or attacking.",
		Filter = BasicTimer, Section = 1, PvPFilter = JobFilterType.NoJob)]
	[Range(0, 0.7f, ConfigUnitType.Seconds, 0.002f)]
	public float CountDownAhead { get; set; } = 0.4f;

	[Node("basic.timer")]
	[UI("Delay between clicks",
		Description = "RSR waits a random time in this range between using actions. It also spaces out the simulated hotbar presses.",
		Filter = BasicTimer, Section = 1)]
	[Range(0.00f, 0.25f, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 ClickingDelay { get; set; } = new(0.1f, 0.2f);

	[Node("basic.timer")]
	[UI("Out of combat delay range",
		Description = "How long after combat ends RSR waits before using out-of-combat actions, such as speed buffs.",
		Filter = BasicTimer, Section = 1)]
	[Range(0, 10, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 NotInCombatDelay { get; set; } = new(2, 3);

	[Node("ui.windows")]
	[UI("Next action size",
		Description = "Scales the Next action icons in the Control window, and the icon in the Intercepted Action window. At 100% the GCD icon is 40 pixels and the oGCD icon is 30 pixels.",
		Parent = nameof(ShowControlWindow), Order = 1)]
	[Range(0, 10, ConfigUnitType.Percent, 0.02f)]
	public float ControlWindowNextSizeRatio { get; set; } = 1.5f;

	[Node("ui.windows")]
	[UI("Special button size",
		Description = "Scales the Control window's special buttons (Heal AoE, Forward, Dispel and the rest): their icons, labels and padding together. At 100% the GCD icon is 40 pixels and the oGCD icon is 30 pixels.",
		Parent = nameof(ShowControlWindow), Order = 1)]
	[Range(0.5f, 3f, ConfigUnitType.Percent, 0.01f)]
	public float ControlWindowSpecialsScale { get; set; } = 1f;

	[Node("ui.windows")]
	[UI("GCD bar height", Parent = nameof(ShowNextActionWindow))]
	[Range(2, 30, ConfigUnitType.Pixels)]
	public float ControlProgressHeight { get; set; } = 8;

	[Node("healing")]
	[UI("Stop healing when enemies will die within",
		Description = "In combat, automatic healing stops when the enemies' average time to kill is below this.",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 30, ConfigUnitType.Seconds, 0.02f)]
	public float AutoHealTimeToKill { get; set; } = 8f;

	[Node("basic.timer")]
	[UI("Minimum update interval",
		Description = "The minimum time between RSR's updates. Raising it can help your framerate but can hurt rotation performance.",
		Filter = BasicTimer, Order = 1)]
	[JobConfig, Range(0, 0.3f, ConfigUnitType.Seconds, 0.002f)]
	private readonly float _minUpdatingTime = 0.00f;

	[Node("basic.timer")]
	[JobConfig, Range(0.05f, 0.4f, ConfigUnitType.Percent)]
	[UI("Action ahead", Filter = BasicTimer,
	Description = "How much of the GCD is left when RSR starts queuing the next GCD. This controls how many oGCDs RSR tries to fit in a GCD window: lower values fit more oGCDs, but can clip the GCD.")]
	private readonly float _action6head = 0.25f;

	[Node("extra")]
	[ConditionBool, UI("Remove lag-induced animation lock delay from instant casts (read the description)",
	Description = "Don't use this with XivAlexander, NoClippy, or BossModReborn's tweaks enabled. It should turn itself off when it detects them, but check first.",
	Filter = Extra, Section = 1)]
	private static readonly bool _removeAnimationLockDelay = false;

	[Node("extra")]
	[UI("Max simulated animation lock delay (ms) (read the description)",
	Description = "The longest delay, in milliseconds, that animation lock removal simulates. It can't be set to zero. At 20 ms, autorotation can triple-weave; 26 ms is the lowest value that prevents triple-weaving. FFLogs has accepted the 20 ms minimum, so it shouldn't cause problems with your logs.",
	Parent = nameof(RemoveAnimationLockDelay))]
	[Range(20, 50, ConfigUnitType.None, 1f)]
	public int AnimationLockDelayMax2 { get; set; } = 26;

	[Node("extra")]
	[UI("Delay smoothing factor", Parent = nameof(RemoveAnimationLockDelay))]
	[Range(0.3f, 0.95f, ConfigUnitType.None, 0.01f)]
	public float AnimLockDelaySmoothing { get; set; } = 0.3f;

	[Node("extra")]
	[ConditionBool, UI("Remove framerate-induced cooldown delay",
	Description = "Adjusts cooldowns and animation locks so queued actions go off right away, whatever your framerate.",
	Filter = Extra, Section = 1)]
	private static readonly bool _removeCooldownDelay = false;

	[Node("extra")]
	[UI("Max cooldown adjustment (ms)", Parent = nameof(RemoveCooldownDelay))]
	[Range(10, 150, ConfigUnitType.None, 1f)]
	public int CooldownAdjustMaxMs { get; set; } = 100;

	[Node("ui.hotbars")]
	[AllowTransparency]
	[UI("Highlight color", Parent = nameof(TeachingMode))]
	public Vector4 TeachingModeColor { get; set; } = new(0f, 1f, 0f, 1f);

	[Node("ui.windows")]
	[AllowTransparency]
	[UI("Background when locked", Parent = nameof(ShowControlWindow), Order = 1)]
	public Vector4 ControlWindowLockBg { get; set; } = new(0, 0, 0, 0.55f);

	[Node("ui.windows")]
	[AllowTransparency]
	[UI("Background when unlocked", Parent = nameof(ShowControlWindow), Order = 1)]
	public Vector4 ControlWindowUnlockBg { get; set; } = new(0, 0, 0, 0.75f);

	[Node("ui.windows")]
	[AllowTransparency]
	[UI("Info window background",
		Description = "Applies to the Next Action, Intercepted Action and Action Timeline windows.",
		Filter = UiWindows, Section = 1, Order = 1)]
	public Vector4 InfoWindowBg { get; set; } = new(0, 0, 0, 0.4f);
	#endregion

	#region Target
	[Node("target")]
	[JobConfig, UI("Engage settings", Description = "Which enemies RSR attacks.", Filter = TargetConfig, PvPFilter = JobFilterType.NoJob)]
	private readonly TargetHostileType _hostileType = TargetHostileType.AllTargetsWhenSoloInDuty;

	[Node("target")]
	[ConditionBool, UI("Target the nearest enemy when you have no target",
		Description = "In combat, when nothing is targeted and there's no valid action target nearby. Works in Manual mode too.",
		Filter = TargetConfig, Order = 1)]
	private static readonly bool _targetFreely = false;

	[Node("target")]
	[ConditionBool, UI("Delay auto-targeting",
		Filter = TargetConfig, Order = 1)]
	private static readonly bool _targetDelayEnable = false;

	[Node("target")]
	[UI("Auto-target delay range", Description = "How long RSR waits before locking onto a newly aggroed or new target. Don't set it too low, or you can pull fresh dungeon mobs off the tank.",
		Parent = nameof(TargetDelayEnable))]
	[Range(0, 3, ConfigUnitType.Seconds)]
	public Vector2 TargetDelay { get; set; } = new(0f, 0f);

	[Node("target")]
	[ConditionBool, UI("Hard target for all actions", Description = "When off, RSR only uses the game's soft targeting on allies for heals, shields and the like.",
		Filter = TargetConfig, Order = 1)]
	private static readonly bool _switchTargetFriendly2 = false;

	[Node("target")]
	[ConditionBool, UI("Prioritize targets with attack markers",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _chooseAttackMark = true;

	[Node("target")]
	[ConditionBool, UI("Never attack targets with stop markers",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _filterStopMark2 = false;

	[Node("target")]
	[ConditionBool, UI("Prioritize enemy parts",
	Description = "Such as Titan's Heart.",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _prioEnemyParts = true;

	[Node("target")]
	[ConditionBool, UI("Prioritize FATE targets",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _targetFatePriority = true;

	[Node("target")]
	[ConditionBool, UI("Only attack FATE enemies in FATEs",
	Description = "In a FATE, only its enemies are targeted. Outside a FATE, FATE enemies are ignored.",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _ignoreNonFateInFate = true;

	[Node("target")]
	[ConditionBool, UI("Focus Forlorns in FATEs",
		Description = "Ignores every other FATE target while a Forlorn is up.",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool forlornPriority = true;

	[Node("target")]
	[ConditionBool, UI("Prioritize hunt, relic and leve targets",
		Description = "Relic targeting is known to be buggy.",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _targetHuntingRelicLevePriority = true;

	[Node("target")]
	[ConditionBool, UI("Prioritize quest targets",
		Description = "Overrides the engage settings.",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _targetQuestPriority = true;

	[Node("target")]
	[ConditionBool, UI("Don't target other players' quest enemies",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool targetQuestThings3 = true;

	[Node("target")]
	[ConditionBool, UI("Prefer lower-HP targets with the Small targeting type",
		Description = "When several Small targets are present, pick the one with the lowest HP instead of the highest.",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _smallHP = false;

	[Node("target")]
	[ConditionBool, UI("Prefer lower-HP targets with the Big targeting type",
		Description = "When several Big targets are present, pick the one with the lowest HP instead of the highest.",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _bigHP = false;

	[Node("target")]
	[ConditionBool, UI("Only attack targets on screen",
		Filter = TargetConfig, Section = 2)]
	private static readonly bool _onlyAttackInView = false;

	[Node("target")]
	[ConditionBool, UI("Only attack targets in your vision cone",
		Filter = TargetConfig, Section = 2)]
	private static readonly bool _onlyAttackInVisionCone = false;

	[Node("target")]
	[ConditionBool, UI("Ignore target dummies",
		Filter = TargetConfig, Section = 2)]
	private static readonly bool _disableTargetDummys = false;

	[Node("target")]
	[ConditionBool, UI("Treat 1 HP targets as invincible",
	Description = "For the rare targets that are invincible without a status saying so.",
	Filter = TargetConfig, Section = 2)]
	private static readonly bool _filterOneHPInvincible = true;

	[Node("target")]
	[UI("Boss time to kill",
		Description = "Targets with a longer time to kill than this count as bosses.",
		Filter = TargetConfig, Section = 3)]
	[Range(10, 1800, ConfigUnitType.Seconds, 0.02f)]
	public float BossTimeToKill { get; set; } = 90;

	[Node("target")]
	[UI("Dying time to kill",
		Description = "Targets with a shorter time to kill than this count as dying.",
		Filter = TargetConfig, Section = 3)]
	[Range(0, 60, ConfigUnitType.Seconds, 0.02f)]
	public float DyingTimeToKill { get; set; } = 10;

	[Node("target")]
	[UI("Dying HP",
		Description = "Targets below this HP count as dying.",
		Filter = TargetConfig, Section = 3)]
	[Range(0, 0.1f, ConfigUnitType.Percent, 0.01f)]
	public float IsDyingConfig { get; set; } = 0.02f;

	[Node("target")]
	[ConditionBool, UI("Treat target dummies as bosses",
		Filter = TargetConfig, Section = 3)]
	private static readonly bool _dummyBoss = true;

	[Node("target")]
	[UI("Movement target angle",
		Description = "How wide the cone is that movement actions pick their target from: in front of your character, or upward from your character on screen when aiming at the screen center.",
		Filter = TargetConfig, Section = 4)]
	[Range(0, 90, ConfigUnitType.Degree, 0.02f)]
	public float MoveTargetAngle { get; set; } = 24;

	[Node("target")]
	[UI("Only use damaging gap closers within this distance",
		Description = "Gap closers that deal damage are only used on targets closer than this.",
		Filter = TargetConfig, Section = 4)]
	[Range(0, 30, ConfigUnitType.Yalms, 1f)]
	public float DistanceForMoving2 { get; set; } = 3f;

	[Node("target")]
	[ConditionBool, UI("Aim movement actions at the screen center",
	Description = "When off, movement actions aim at what your character is facing.",
	Filter = TargetConfig, Section = 4)]
	private static readonly bool _moveTowardsScreenCenter = false;

	[Node("target")]
	[ConditionBool, UI("Move as far as possible with ground-targeted movement actions",
		Filter = TargetConfig, Section = 4)]
	private static readonly bool _moveAreaActionFarthest = false;

	[Node("basic.commands")]
	[UI("/rotation Cycle behavior", Filter = BasicCommands, Order = 1)]
	public CycleType CycleType { get; set; } = CycleType.CycleNormal;
	#endregion
}

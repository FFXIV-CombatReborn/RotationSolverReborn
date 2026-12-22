namespace RotationSolver.Engine.Data
{
	internal enum UiString
	{
		[Description("The condition value you chose. Click to modify.")]
		ConfigWindow_ConditionSetDesc,

		[Description("Condition Value")]
		ConfigWindow_ConditionSet,

		[Description("Action Condition")]
		ConfigWindow_ActionSet,

		[Description("Trait Condition")]
		ConfigWindow_TraitSet,

		[Description("Target Condition")]
		ConfigWindow_TargetSet,

		[Description("Rotation Condition")]
		ConfigWindow_RotationSet,

		[Description("Named Condition")]
		ConfigWindow_NamedSet,

		[Description("Territory Condition")]
		ConfigWindow_Territoryset,

		[Description("No rotations loaded.")]
		ConfigWindow_NoRotation,

		[Description("Current duty logic.")]
		ConfigWindow_DutyRotationDesc,

		[Description("Remove")]
		ConfigWindow_List_Remove,

		[Description("Load from folder")]
		ActionSequencer_Load,

		[Description("Reads PvE combat every frame and picks the best next action.")]
		ConfigWindow_About_Punchline,

		[Description("Invalid Rotation! \nPlease update to the latest version or contact {0}!")]
		ConfigWindow_Rotation_InvalidRotation,

		[Description("Click to switch rotations")]
		ConfigWindow_Helper_SwitchRotation,

		[Description("Search Result")]
		ConfigWindow_Search_Result,

		[Description("Health thresholds")]
		ConfigWindow_HealingThresholds,

		[Description("It reads almost everything available in a combat frame: party members' statuses, enemy statuses, cooldowns, HP and MP, positions, enemy casts, combo state, combat time, your level and more.\n\nThen it highlights the best action on your hotbar, or clicks it for you.")]
		ConfigWindow_About_Description,

		[Description("RSR is built for general combat. In Savage and Ultimate content, expect to tune it by hand.\n\nUse it with care there.")]
		ConfigWindow_About_Warning,

		[Description("RSR has helped you by clicking actions {0:N0} times.")]
		ConfigWindow_About_ClickingCount,

		[Description("State Macros")]
		ConfigWindow_About_Macros,

		[Description("Action and Setting Macros")]
		ConfigWindow_About_SettingMacros,

		[Description("Compatibility")]
		ConfigWindow_About_Compatibility,

		[Description("Supporters")]
		ConfigWindow_About_Supporters,

		[Description("Links")]
		ConfigWindow_About_Links,

		[Description("System Warnings")]
		ConfigWindow_About_Warnings,

		[Description("Warning Message")]
		ConfigWindow_About_Warnings_Warning,

		[Description("Warning Time")]
		ConfigWindow_About_Warnings_Time,

		[Description("Rotation Solver chooses targets and clicks actions, so any plugin that changes either of these affects its decisions.\n\nThese plugins have caused compatibility issues before, though not in every version:")]
		ConfigWindow_About_Compatibility_Description,

		[Description("Stops RSR from carrying out what it decides to do.")]
		ConfigWindow_About_Compatibility_Mistake,

		[Description("Conflicts with RSR decision-making")]
		ConfigWindow_About_Compatibility_Mislead,

		[Description("Causes the game to crash")]
		ConfigWindow_About_Compatibility_Crash,

		[Description("Many thanks to Ko-fi sponsors.")]
		ConfigWindow_About_ThanksToSupporters,

		[Description("Open Config Folder")]
		ConfigWindow_About_OpenConfigFolder,

		[Description("Description")]
		ConfigWindow_Rotation_Description,

		[Description("Configuration")]
		ConfigWindow_Rotation_Configuration,

		[Description("Duty Configuration")]
		ConfigWindow_DutyRotation_Configuration,

		[Description("Status")]
		ConfigWindow_Rotation_Status,

		[Description("Duty Rotation Status")]
		ConfigWindow_DutyRotation_Status,

		[Description("Set when RSR uses each action on its own. Click an action's icon in the list on the left, then set its conditions below. An action's conditions override the rotation's default behavior.")]
		ConfigWindow_Actions_Description,

		[Description("Allow intercepting this action")]
		ConfigWindow_Actions_IsIntercepted,

		[Description("Don't use this action on a curated list of mobs (e.g. Jagd Dolls)")]
		ConfigWindow_Actions_IsRestrictedDOT,

		[Description("Apply the minimum HP check to this action")]
		ConfigWindow_Actions_MinHPFeature,

		[Description("Don't use this action when the target's HP is below this")]
		ConfigWindow_Actions_MinHPPercent,

		[Description("Skip the BossModReborn safety check for this movement action")]
		ConfigWindow_Actions_SkipPositionSafetyCheck,

		[Description("Time to kill needed to use this action")]
		ConfigWindow_Actions_TTK,

		[Description("Targets needed to use this action")]
		ConfigWindow_Actions_AoeCount,

		[Description("Check the statuses this action needs")]
		ConfigWindow_Actions_CheckStatus,

		[Description("Should this action check targets needed status effects")]
		ConfigWindow_Actions_CheckTargetStatus,

		[Description("GCDs left on the DoT or status when it is reapplied")]
		ConfigWindow_Actions_GcdCount,

		[Description("HP threshold for automatic healing (healing actions only)")]
		ConfigWindow_Actions_HealRatio,

		[Description("Forced Conditions have higher priority. If Forced Conditions are met, Disabled Conditions will be ignored.")]
		ConfigWindow_Actions_ConditionDescription,

		[Description("Forced Condition (Unsupported)")]
		ConfigWindow_Actions_ForcedConditionSet,

		[Description("Conditions for forced automatic use of action")]
		ConfigWindow_Actions_ForcedConditionSet_Description,

		[Description("Disabled Condition (Unsupported)")]
		ConfigWindow_Actions_DisabledConditionSet,

		[Description("Conditions that disable automatic use of an action")]
		ConfigWindow_Actions_DisabledConditionSet_Description,

		[Description("Lists that tell RSR how to react to certain statuses, actions and areas.")]
		ConfigWindow_List_Description,

		[Description("Statuses")]
		ConfigWindow_List_Statuses,

		[Description("Actions")]
		ConfigWindow_List_Actions,

		[Description("Map-specific settings")]
		ConfigWindow_List_Territories,

		[Description("Status name or ID")]
		ConfigWindow_List_StatusNameOrId,

		[Description("Invulnerability")]
		ConfigWindow_List_Invincibility,

		[Description("Priority")]
		ConfigWindow_List_Priority,

		[Description("Dispellable debuffs")]
		ConfigWindow_List_DangerousStatus,

		[Description("No-casting debuffs")]
		ConfigWindow_List_NoCastingStatus,

		[Description("Targets with any of these statuses are ignored")]
		ConfigWindow_List_InvincibilityDesc,

		[Description("Targets with any of these statuses are attacked first")]
		ConfigWindow_List_PriorityDesc,

		[Description("Dispellable debuffs list")]
		ConfigWindow_List_DangerousStatusDesc,

		[Description("Don't act while you have any of these debuffs")]
		ConfigWindow_List_NoCastingStatusDesc,

		[Description("Copy to Clipboard")]
		ConfigWindow_Actions_Copy,

		[Description("From Clipboard")]
		ActionSequencer_FromClipboard,

		[Description("Add Status")]
		ConfigWindow_List_AddStatus,

		[Description("Action name or ID")]
		ConfigWindow_List_ActionNameOrId,

		[Description("Tank Buster")]
		ConfigWindow_List_HostileCastingTank,

		[Description("AoE")]
		ConfigWindow_List_HostileCastingArea,

		[Description("Knockback")]
		ConfigWindow_List_HostileCastingKnockback,

		[Description("Gaze/Stop")]
		ConfigWindow_List_HostileCastingStop,

		[Description("Use single-target tank mitigation when the target casts any of these actions")]
		ConfigWindow_List_HostileCastingTankDesc,

		[Description("Use AoE mitigation when the target casts any of these actions")]
		ConfigWindow_List_HostileCastingAreaDesc,

		[Description("Use anti-knockback actions when the target casts any of these actions")]
		ConfigWindow_List_HostileCastingKnockbackDesc,

		[Description("Stop casting and acting while an enemy casts any of these actions")]
		ConfigWindow_List_HostileCastingStopDesc,

		[Description("Add Action")]
		ConfigWindow_List_AddAction,

		[Description("Don't target")]
		ConfigWindow_List_NoHostile,

		[Description("Don't provoke")]
		ConfigWindow_List_NoProvoke,

		[Description("Beneficial AoE locations")]
		ConfigWindow_List_BeneficialPositions,

		[Description("Enemies that will never be targeted")]
		ConfigWindow_List_NoHostileDesc,

		[Description("Name of an enemy you don't want to target")]
		ConfigWindow_List_NoHostilesName,

		[Description("Enemies that will never be provoked")]
		ConfigWindow_List_NoProvokeDesc,

		[Description("Name of an enemy you don't want to provoke")]
		ConfigWindow_List_NoProvokeName,

		[Description("Add beneficial AoE location")]
		ConfigWindow_List_AddPosition,

		[Description("Ability")]
		ActionAbility,

		[Description("Friendly")]
		ActionFriendly,

		[Description("Attack")]
		ActionAttack,

		[Description("Normal Targets")]
		NormalTargets,

		[Description("Targets with Heal-over-Time")]
		HotTargets,

		[Description("HP threshold for AoE healing oGCDs")]
		HpAoe0Gcd,

		[Description("HP threshold for AoE healing GCDs")]
		HpAoeGcd,

		[Description("HP threshold for single-target healing oGCDs")]
		HpSingle0Gcd,

		[Description("HP threshold for single-target healing GCDs")]
		HpSingleGcd,

		[Description("No Move")]
		InfoWindowNoMove,

		[Description("Move")]
		InfoWindowMove,

		[Description("Setting Search")]
		ConfigWindow_Searching,

		[Description("Timing")]
		ConfigWindow_Basic_Timer,

		[Description("Auto Switch")]
		ConfigWindow_Basic_AutoSwitch,

		[Description("Named Conditions")]
		ConfigWindow_Basic_NamedConditions,

		[Description("Commands")]
		ConfigWindow_Basic_Commands,

		[Description("The animation lock time for individual actions. For example, 0.6s.")]
		ConfigWindow_Basic_AnimationLockTime,

		[Description("The clicking duration - RSR will try to click at this moment.")]
		ConfigWindow_Basic_ClickingDuration,

		[Description("The ideal click time")]
		ConfigWindow_Basic_IdealClickingTime,

		[Description("The actual click time")]
		ConfigWindow_Basic_RealClickingTime,

		[Description("Auto turn-off conditions")]
		ConfigWindow_Basic_SwitchCancelConditionSet,

		[Description("Auto manual mode conditions")]
		ConfigWindow_Basic_SwitchManualConditionSet,

		[Description("Auto automatic mode conditions")]
		ConfigWindow_Basic_SwitchAutoConditionSet,

		[Description("Condition Name")]
		ConfigWindow_Condition_ConditionName,

		[Description("Information")]
		ConfigWindow_UI_Information,

		[Description("Customize UI")]
		ConfigWindow_UI_Customize,

		[Description("Overlay")]
		ConfigWindow_UI_Overlay,

		[Description("Windows")]
		ConfigWindow_UI_Windows,

		[Description("Hotbars")]
		ConfigWindow_UI_Hotbars,

		[Description("Change how RSR automatically uses actions")]
		ConfigWindow_Auto_Description,

		[Description("Action Usage and Control")]
		ConfigWindow_Auto_ActionUsage,

		[Description("Which actions RSR can use")]
		ConfigWindow_Auto_ActionUsage_Description,

		[Description("Item Usage and Control")]
		ConfigWindow_Auto_ItemUsage,

		[Description("Which items and potions RSR can use")]
		ConfigWindow_Auto_ItemUsage_Description,

		[Description("Action Interception")]
		ConfigWindow_Auto_Intercept,

		[Description("Let RSR take the actions you press and use them at the right moment")]
		ConfigWindow_Auto_Intercept_Description,

		[Description("Healing Usage and Control")]
		ConfigWindow_Auto_HealingCondition,

		[Description("How RSR should use healing abilities")]
		ConfigWindow_Auto_HealingCondition_Description,

		[Description("Raise Usage and Control")]
		ConfigWindow_Auto_RaiseCondition,

		[Description("When and how RSR should raise dead party members")]
		ConfigWindow_Auto_RaiseCondition_Description,

		[Description("Custom State Condition (Unsupported)")]
		ConfigWindow_Auto_StateCondition,

		[Description("Heal Area Forced Condition")]
		ConfigWindow_Auto_HealAreaConditionSet,

		[Description("Heal Single Forced Condition")]
		ConfigWindow_Auto_HealSingleConditionSet,

		[Description("Defense Area Forced Condition")]
		ConfigWindow_Auto_DefenseAreaConditionSet,

		[Description("Defense Single Forced Condition")]
		ConfigWindow_Auto_DefenseSingleConditionSet,

		[Description("Dispel/Stance/Positional Forced Condition")]
		ConfigWindow_Auto_DispelStancePositionalConditionSet,

		[Description("Raise/Shirk Forced Condition")]
		ConfigWindow_Auto_RaiseShirkConditionSet,

		[Description("Move Forward Forced Condition")]
		ConfigWindow_Auto_MoveForwardConditionSet,

		[Description("Move Back Forced Condition")]
		ConfigWindow_Auto_MoveBackConditionSet,

		[Description("Anti-Knockback Forced Condition")]
		ConfigWindow_Auto_AntiKnockbackConditionSet,

		[Description("Speed Forced Condition")]
		ConfigWindow_Auto_SpeedConditionSet,

		[Description("No Casting Condition Set")]
		ConfigWindow_Auto_NoCastingConditionSet,

		[Description("Changes how RSR uses actions")]
		ConfigWindow_Auto_ActionCondition_Description,

		[Description("Configuration")]
		ConfigWindow_Target_Config,

		[Description("Hostile")]
		ConfigWindow_List_Hostile,

		[Description("Enemy targeting logic. Adding more options cycles them when using /rotation Auto.\nUse /rotation Settings TargetingTypes add <option> to add,\n/rotation Settings TargetingTypes remove <option> to remove,\nand /rotation Settings TargetingTypes removeall to remove all options.")]
		ConfigWindow_Param_HostileDesc,

		[Description("Add targeting priority")]
		ConfigWindow_Target_AddPriority,

		[Description("Move Up")]
		ConfigWindow_Actions_MoveUp,

		[Description("Move Down")]
		ConfigWindow_Actions_MoveDown,

		[Description("Hostile target selection condition")]
		ConfigWindow_Param_HostileCondition,

		[Description("Side features. RSR's focus is the rotation, so these may be removed at any time.")]
		ConfigWindow_Extra_Description,

		[Description("Event")]
		ConfigWindow_EventItem,

		[Description("Internal")]
		ConfigWindow_Internal,

		[Description("Tweaks")]
		ConfigWindow_Extra_Tweaks,

		[Description("Add Events")]
		ConfigWindow_Events_AddEvent,

		[Description("Run a macro after an action is used.")]
		ConfigWindow_Events_Description,

		[Description("Duty Start: ")]
		ConfigWindow_Events_DutyStart,

		[Description("Duty End: ")]
		ConfigWindow_Events_DutyEnd,

		[Description("Delete Event")]
		ConfigWindow_Events_RemoveEvent,

		[Description("Click to reverse it.\nReversed: {0}")]
		ActionSequencer_NotDescription,

		[Description("Member Name")]
		ConfigWindow_Actions_MemberName,

		[Description("Rotation is null. Please log in or switch jobs!")]
		ConfigWindow_Condition_RotationNullWarning,

		[Description("Ultimate")]
		ConfigWindow_Duty_Ultimate,

		[Description("Savage")]
		ConfigWindow_Duty_Savage,

		[Description("Chaotic Alliance Raid")]
		ConfigWindow_Duty_ChaoticAlliance,

		[Description("Extreme")]
		ConfigWindow_Duty_Extreme,

		[Description("Dungeon")]
		ConfigWindow_Duty_Dungeon,

		[Description("Deep Dungeon")]
		ConfigWindow_Duty_DeepDungeon,

		[Description("Variant Dungeon")]
		ConfigWindow_Duty_VariantDungeon,

		[Description("Treasure Dungeon")]
		ConfigWindow_Duty_TreasureDungeon,

		[Description("Alliance Raid")]
		ConfigWindow_Duty_Alliance,

		[Description("Field Ops")]
		ConfigWindow_Duty_FieldOps,

		[Description("PvP")]
		ConfigWindow_Duty_PvP,

		[Description("The Masked Carnivale")]
		ConfigWindow_Duty_TheMaskedCarnivale,

		[Description("Crucible of the Unbroken")]
		ConfigWindow_Duty_CrucibleOfTheUnbroken,

		[Description("Delay its transition to true")]
		ActionSequencer_Delay_Description,

		[Description("Delay its transition")]
		ActionSequencer_Offset_Description,

		[Description("Sufficient Level")]
		ActionConditionType_EnoughLevel,

		[Description("Time Offset")]
		ActionSequencer_TimeOffset,

		[Description("Charges")]
		ActionSequencer_Charges,

		[Description("Original")]
		ActionSequencer_Original,

		[Description("Adjusted")]
		ActionSequencer_Adjusted,

		[Description("{0}'s target")]
		ActionSequencer_ActionTarget,

		[Description("From All")]
		ActionSequencer_StatusAll,

		[Description("From Self")]
		ActionSequencer_StatusSelf,

		[Description("You should not use this, as this target isn't the action's target. Try selecting it from the action instead.")]
		ConfigWindow_Condition_TargetWarning,

		[Description("Territory Name")]
		ConfigWindow_Condition_TerritoryName,

		[Description("Duty Name")]
		ConfigWindow_Condition_DutyName,

		[Description("Keep your mitigation and shield cooldowns on your own keybinds in case RSR fails at a crucial moment in {0}.")]
		HighEndWarning,

		[Description("Click to execute the command")]
		ConfigWindow_Helper_RunCommand,

		[Description("Right-click to copy the command")]
		ConfigWindow_Helper_CopyCommand,

		[Description("Macro No.")]
		ConfigWindow_Events_MacroIndex,

		[Description("Is Shared")]
		ConfigWindow_Events_ShareMacro,

		[Description("Action Name")]
		ConfigWindow_Events_ActionName,

		[Description("Modify {0} to {1}")]
		CommandsChangeSettingsValue,

		[Description("Failed to find the config in this rotation. Please check it.")]
		CommandsCannotFindConfig,

		[Description("Will use it within {0}s")]
		CommandsInsertAction,

		[Description("Cannot find the action. Please check the action name.")]
		CommandsInsertActionFailure,

		[Description("Failed to get both value and config from string. Please make sure you provide both a config option and value.")]
		CommandsMissingArgument,

		[Description("Start")]
		SpecialCommandType_Start,

		[Description("Cancel")]
		SpecialCommandType_Cancel,

		[Description("Heal Area")]
		SpecialCommandType_HealArea,

		[Description("Heal Single")]
		SpecialCommandType_HealSingle,

		[Description("Defense Area")]
		SpecialCommandType_DefenseArea,

		[Description("Defense Single")]
		SpecialCommandType_DefenseSingle,

		[Description("Tank Stance")]
		SpecialCommandType_TankStance,

		[Description("Dispel")]
		SpecialCommandType_Dispel,

		[Description("Positional")]
		SpecialCommandType_Positional,

		[Description("Shirk")]
		SpecialCommandType_Shirk,

		[Description("Raise")]
		SpecialCommandType_Raise,

		[Description("Move Forward")]
		SpecialCommandType_MoveForward,

		[Description("Move Back")]
		SpecialCommandType_MoveBack,

		[Description("Anti-Knockback")]
		SpecialCommandType_AntiKnockback,

		[Description("Burst")]
		SpecialCommandType_Burst,

		[Description("End Special")]
		SpecialCommandType_EndSpecial,

		[Description("Speed")]
		SpecialCommandType_Speed,

		[Description("Limit Break")]
		SpecialCommandType_LimitBreak,

		[Description("No Casting")]
		SpecialCommandType_NoCasting,

		[Description("Auto Target")]
		SpecialCommandType_Smart,

		[Description("Manual Target")]
		SpecialCommandType_Manual,

		[Description("Off")]
		SpecialCommandType_Off,

		[Description("Open config window")]
		Commands_Rotation,

		[Description("Turn on RSR's autorotation")]
		Commands_Start,

		[Description("Turn off RSR's autorotation")]
		Commands_Off,

		[Description("Rotation Solver Reborn Settings v")]
		ConfigWindowHeader,

		[Description("This config is job-specific")]
		JobConfigTip,

		[Description("This option is unavailable with your current job\n \nRoles or jobs needed:\n{0}")]
		NotInJob,

		[Description("Welcome to Rotation Solver Reborn!")]
		WelcomeWindow_Header,

		[Description("Here's what you missed since you were last here")]
		WelcomeWindow_WelcomeBack,

		[Description("It looks like you might be new here! Let's get you started!")]
		WelcomeWindow_Welcome,

		[Description("Recent Changes:")]
		WelcomeWindow_Changelog,

		[Description("Reset all plugin settings?")]
		ConfigWindow_Reset_Title,

		[Description("This often fixes problems caused by an older install's outdated default settings. It can't be undone.")]
		ConfigWindow_Reset_Body,

		[Description("Cancel")]
		ConfigWindow_Reset_Cancel,

		[Description("Reset everything")]
		ConfigWindow_Reset_Confirm,

		[Description("Changed from the default. Click to reset it to {0}.")]
		ConfigRow_ResetTooltip,

		[Description("Set for {0}. Click to reset it to the default ({1}).")]
		ConfigRow_ResetJobTooltip,

		[Description("Reset '{0}' to its default.")]
		ConfigRow_ResetDone,

		[Description("Undo")]
		ConfigRow_Undo,

		[Description("Set by {0} for now. Changing it here keeps your value.")]
		ConfigRow_Override,

		[Description("Reset for every job.")]
		ConfigRow_ResetAllJobs,

		[Description("Open first start tutorial")]
		ConfigWindow_About_OpenTutorial,

		[Description("What's new")]
		ConfigWindow_About_WhatsNew,

		[Description("Diagnostic info copied to clipboard")]
		ConfigWindow_DiagnosticCopied,

		[Description("Copy")]
		ConfigWindow_UsageTip_Copy,

		[Description("Duty")]
		ConfigWindow_DutyTab,

		[Description("Duty - {0}")]
		ConfigWindow_DutyTab_OccultCrescent,

		[Description("Duty - Variant")]
		ConfigWindow_DutyTab_Variant,

		[Description("Duty - Bozja")]
		ConfigWindow_DutyTab_Bozja,

		[Description("Duty - Monster Hunter")]
		ConfigWindow_DutyTab_MonsterHunter,

		[Description("Duty - Orbonne Monastery")]
		ConfigWindow_DutyTab_Orbonne,
	}

	public static class EnumExtensions
	{
		private static readonly Dictionary<Enum, string> _enumDescriptions = [];
		private static int _enumVersion = -1;

		public static string GetDescription<T>(this T value) where T : struct, Enum
		{
			return DescriptionCache<T>.Get(value);
		}

		private static class DescriptionCache<T> where T : struct, Enum
		{
			private static readonly Dictionary<T, string> _descriptions = [];
			private static int _version = -1;

			public static string Get(T value)
			{
				Loc.Refresh();
				if (_version != Loc.Version)
				{
					_descriptions.Clear();
					_version = Loc.Version;
				}

				if (!_descriptions.TryGetValue(value, out var description))
				{
					description = Describe(value);
					_descriptions[value] = description;
				}

				return description;
			}
		}

		public static string GetDescription(this Enum value)
		{
			Loc.Refresh();
			if (_enumVersion != Loc.Version)
			{
				_enumDescriptions.Clear();
				_enumVersion = Loc.Version;
			}

			if (!_enumDescriptions.TryGetValue(value, out var description))
			{
				description = Describe(value);
				_enumDescriptions[value] = description;
			}

			return description;
		}

		private static string Describe(Enum value)
		{
			var name = value.ToString();
			var field = value.GetType().GetField(name);
			var english = field?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? name;
			return field == null || field.IsDefined(typeof(NotLocalizedAttribute))
				? english
				: Loc.Get($"{Loc.TypeKey(value.GetType())}.{name}", english);
		}
	}
}
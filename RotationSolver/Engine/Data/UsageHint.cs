namespace RotationSolver.Engine.Data;

internal enum UsageHint : byte
{
	[Description("Right-click any action, setting, or toggle to view/copy its macro chat command.")]
	Hint01,

	[Description("Use /rsr as a shorter alias for /rotation.")]
	Hint02,

	[Description("Use /rotation Auto, /rotation Manual, or /rotation Off to change modes quickly.")]
	Hint03,

	[Description("Use the search box (top-left) to jump directly to settings.")]
	Hint04,

	[Description("Click the external-link icon in search results to jump to that menu.")]
	Hint05,

	[Description("Right-click a setting label to copy a ready-to-use /rotation Settings command.")]
	Hint06,

	[Description("Actions tab: click an action icon to configure, enable/disable, or set hotkeys.")]
	Hint07,

	[Description("Actions: toggle 'Show on CD Window' to include an action in the cooldown overlay.")]
	Hint08,

	[Description("Actions: enable 'Intercepted' to let RSR fire an action you queue (PvE only).")]
	Hint09,

	[Description("Appearance > Information: enable the server info bar status, toasts, the changelog popup, and these hints.")]
	Hint10,

	[Description("Appearance > Customize UI: change the accent color, text size, element size, and padding.")]
	Hint11,

	[Description("Windows > Additional Windows: enable the State, Control, Next Action, Intercepted Action, and Action Timeline windows.")]
	Hint12,

	[Description("Windows > Additional Windows: make the Next Action and Intercepted Action windows click-through or lock them in place.")]
	Hint13,

	[Description("Only show windows in duty or with enemies: Windows > Additional Windows > Only show RSR windows in duties or near enemies.")]
	Hint14,

	[Description("List tab: manage dispels, priority statuses, knockbacks, invincibility, and no-casting lists.")]
	Hint15,

	[Description("List tab: use 'Reset and Update' to restore curated lists quickly.")]
	Hint16,

	[Description("Status lists: press '+' to search by name or ID; fuzzy search is supported.")]
	Hint17,

	[Description("Status lists: right-click an icon to remove; Delete key works in the popup too.")]
	Hint18,

	[Description("Target tab: tweak target selection, vision cone, engage behavior, and dummy/boss handling.")]
	Hint19,

	[Description("Target tab: set auto-targeting delays and movement action targeting.")]
	Hint20,

	[Description("Manage TargetingTypes via chat: /rotation Settings TargetingTypes add|remove <Type>.")]
	Hint21,

	[Description("Auto > Action Usage: allow/deny oGCDs, set AoE style, interrupts, and True North.")]
	Hint22,

	[Description("Auto > Item Usage: configure tinctures, HP/MP potions, and Phoenix Down.")]
	Hint23,

	[Description("Auto > Action Interception: choose which of your own presses RSR queues for you.")]
	Hint24,

	[Description("Auto > Healing: adjust thresholds and non-healer healing behavior.")]
	Hint25,

	[Description("Healer: customize Raise/Swiftcast and prioritization in Auto > Raise.")]
	Hint26,

	[Description("Ground AoEs: Auto > Healing has options for where beneficial ground actions are placed.")]
	Hint27,

	[Description("Basic > Timing: tune Action ahead and Minimum update interval to balance performance vs weaving.")]
	Hint28,

	[Description("Basic > Commands: make /rotation Auto and Manual toggles, and set /rotation Cycle behavior.")]
	Hint29,

	[Description("Auto > Auto Switch: auto on/off for countdowns, deaths, area transitions, and more.")]
	Hint30,

	[Description("Teaching mode highlights the next action; its color is in Appearance > Hotbars.")]
	Hint31,

	[Description("Job tab: edit DNC partner, SGE Kardia tank, and AST card priorities when on those jobs.")]
	Hint32,

	[Description("About > Macros lists available chat/macro commands and helpful syntax.")]
	Hint33,

	[Description("About > Links: open config folder, GitHub, Ko-fi, and Discord.")]
	Hint34,

	[Description("Extra > Internal: back up and restore your settings.")]
	Hint35,

	[Description("Extra > Tweaks: optional tweaks like removing animation/cooldown delay.")]
	Hint36,

	[Description("Click the cube icon at the bottom-left of the sidebar to copy diagnostic info to the clipboard.")]
	Hint37,

	[Description("The Action Timeline window shows your recent actions (Windows > Additional Windows).")]
	Hint38,

	[Description("Do damage, don't die")]
	Hint39,

	[Description("Healing: the only HP that matters is the last one")]
	Hint40,

	[Description("Be kind")]
	Hint41,

	[Description("You can remove some self-buffs with “/statusoff <Name>” (e.g., Peloton) when needed.")]
	Hint42,

	[Description("RSR works best with Legacy Type movement settings.")]
	Hint43,
}

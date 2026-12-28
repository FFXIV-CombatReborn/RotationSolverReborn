namespace RotationSolver.Engine.Data;

/// <summary>
/// Special State.
/// </summary>
public enum SpecialCommandType : byte
{
	/// <summary>
	/// To end this special duration before the set time.
	/// </summary>
	[Description("End the special state before its time runs out.")]
	EndSpecial,

	/// <summary>
	/// Open a window to use AoE heal.
	/// </summary>
	[Description("Start a timed window for AoE heals.")]
	HealArea,

	/// <summary>
	/// Open a window to use single heal.
	/// </summary>
	[Description("Start a timed window for single-target heals.")]
	HealSingle,

	/// <summary>
	/// Open a window to use AoE defense.
	/// </summary>
	[Description("Start a timed window for AoE mitigation.")]
	DefenseArea,

	/// <summary>
	/// Open a window to use single defense.
	/// </summary>
	[Description("Start a timed window for single-target mitigation.")]
	DefenseSingle,

	/// <summary>
	/// Open a window to use Esuna, tank stance actions or True North.
	/// </summary>
	[Description("Start a timed window for Esuna, tank stance or True North.")]
	DispelStancePositional,

	/// <summary>
	/// Open a window to use Raise or Shirk.
	/// </summary>
	[Description("Start a timed window for Raise or Shirk.")]
	RaiseShirk,

	/// <summary>
	/// Open a window to move forward.
	/// </summary>
	[Description("Start a timed window for moving forward.")]
	MoveForward,

	/// <summary>
	/// Open a window to move back.
	/// </summary>
	[Description("Start a timed window for moving back.")]
	MoveBack,

	/// <summary>
	/// Open a window to use knockback immunity actions.
	/// </summary>
	[Description("Start a timed window for anti-knockback actions.")]
	AntiKnockback,

	/// <summary>
	/// Open a window to burst.
	/// </summary>
	[Description("Start a timed window for burst.")]
	Burst,

	/// <summary>
	/// Open a window to speed up.
	/// </summary>
	[Description("Start a timed window for speed buffs.")]
	Speed,

	/// <summary>
	/// Open a window to use limit break.
	/// </summary>
	[Description("Start a timed window for limit break."), NotLocalized]
	LimitBreak,

	/// <summary>
	/// Open a window to do not use the casting action.
	/// </summary>
	[Description("Start a timed window in which RSR doesn't cast.")]
	NoCasting,

	/// <summary>
	/// Intercepting action.
	/// </summary>
	[Description("Shown while RSR is intercepting an action."), NotLocalized]
	Intercepting,
}

/// <summary>
/// The state of the plugin.
/// </summary>
public enum StateCommandType : byte
{
	/// <summary>
	/// Stop the addon. Always remember to turn it off when it is not in use!
	/// </summary>
	[Description("Turn RSR off. Turn it off whenever you're not using it.")]
	Off,

	/// <summary>
	/// Start the addon in Auto mode. When out of combat or when combat starts, switches the target according to the set condition.
	/// </summary>
	[Description("Turn on Auto mode. Out of combat and when combat starts, RSR switches targets according to your targeting rules." +
		"\r\nYou can add a targeting type to the end of the command, for example /rotation Auto Big.")]
	Auto,

	/// <summary>
	/// Start the addon in Target-Only mode. RSR will auto-select targets per normal logic but will not perform any actions.
	/// </summary>
	[Description("Turn on Target Only mode. RSR picks targets as usual but doesn't use any actions.")]
	TargetOnly,

	/// <summary>
	/// Start the addon in Manual mode. You need to choose the target manually. This will bypass any engage settings that you have set up and will start attacking immediately once something is targeted.
	/// </summary>
	[Description("Turn on Manual mode. You choose the target yourself. RSR ignores your engage settings and attacks as soon as something is targeted.")]
	Manual,

	/// <summary>
	/// 
	/// </summary>
	[Description("This mode is managed by the AutoDuty plugin."), NotLocalized]
	AutoDuty,

	/// <summary>
	/// 
	/// </summary>
	[Description("This mode is managed by Henchman, or any other plugin that needs RSR to run the rotation without targeting."), NotLocalized]
	Henched,

	/// <summary>
	/// 
	/// </summary>
	[Description("Optional mode for PvP-specific activities."), NotLocalized]
	PvP,
}

/// <summary>
/// CN DTR strings.
/// </summary>
public static class StateCommandTypeExtensions
{
	/// <summary>
	///
	/// </summary>
	public static string CNString(this StateCommandType stateCommandType)
	{
		return stateCommandType switch
		{
			StateCommandType.Off => "关闭",
			StateCommandType.Auto => "自动目标",
			StateCommandType.Manual => "手动目标",
			_ => stateCommandType.ToString(),
		};
	}
}

/// <summary>
/// Some Other Commands.
/// </summary>
public enum OtherCommandType : byte
{
	/// <summary>
	/// Open the settings.
	/// </summary>
	[Description("Open the settings."), NotLocalized]
	Settings,

	/// <summary>
	/// Open the rotations.
	/// </summary>
	[Description("Open the rotations."), NotLocalized]
	Rotations,

	/// <summary>
	/// Open the rotations.
	/// </summary>
	[Description("Open the duty rotations."), NotLocalized]
	DutyRotations,

	/// <summary>
	/// Perform the actions.
	/// </summary>
	[Description("Use an action within the given seconds, e.g. \"Cure II-5\". End it with a macro target such as <t>, <f>, <mo> or <2>, or a targeting type such as <LowHP> or <Big>, to choose who it's used on."), NotLocalized]
	DoActions,

	/// <summary>
	/// Toggle the actions.
	/// </summary>
	[Description("Toggle the actions."), NotLocalized]
	ToggleActions,

	/// <summary>
	/// Do the next action.
	/// </summary>
	[Description("Do the next action.")]
	NextAction,

	/// <summary>
	/// Cycles between states following the /rotation Cycle behavior setting in Basic > Commands.
	/// </summary>
	[Description("Cycle between states, following the /rotation Cycle behavior setting in Basic > Commands.")]
	Cycle,

	/// <summary>
	/// Open the autorotation state window with the Auto, Manual and Off buttons.
	/// </summary>
	[Description("Open the autorotation state window with the Auto, Manual and Off buttons.")]
	Control,

	/// <summary>
	/// Open the update notes.
	/// </summary>
	[Description("Open the update notes.")]
	Changelog,
}
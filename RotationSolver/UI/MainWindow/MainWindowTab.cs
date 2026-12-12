namespace RotationSolver.UI;

[AttributeUsage(AttributeTargets.Field)]
internal class TabSkipAttribute : Attribute
{
}

internal enum MainWindowTab : byte
{
	[TabSkip] About,
	[TabSkip] Rotation,

	[Description("Information about RSR, and the macro list.")]
	Main,

	[Description("Settings for your current rotation.")]
	Job,

	[Description("Configure Duty Rotation.")]
	DutyRotation,

	[Description("Actions and their conditions for your current job.")]
	Actions,

	[Description("Lists of statuses and enemy actions that RSR reacts to.")]
	List,

	[Description("Timing and command settings.")]
	Basic,

	[Description("Accent color, sizes, hotbars and window options.")]
	Appearance,

	[Description("The extra windows RSR can show, and their options.")]
	Windows,

	[Description("How RSR uses actions, items, heals and raises, and when it turns on and off.")]
	Auto,

	[Description("Which enemies RSR targets, and in what order.")]
	Target,

	[Description("Settings for specific duties and kinds of content.")]
	Duty,

	[Description("Events, backups and tweaks.")]
	Extra,

	[Description("Debug options for developers and rotation writers (disable when not in use).")]
	Debug,

	[Description("AutoDuty settings and status.")]
	AutoDuty,
}

internal static class MainWindowTabExtensions
{
	public static FontAwesomeIcon Glyph(this MainWindowTab tab)
	{
		return tab switch
		{
			MainWindowTab.About => FontAwesomeIcon.InfoCircle,
			MainWindowTab.Main => FontAwesomeIcon.Home,
			MainWindowTab.Rotation => FontAwesomeIcon.Sync,
			MainWindowTab.Job => FontAwesomeIcon.UserShield,
			MainWindowTab.DutyRotation => FontAwesomeIcon.Dungeon,
			MainWindowTab.Actions => FontAwesomeIcon.Bolt,
			MainWindowTab.List => FontAwesomeIcon.ListUl,
			MainWindowTab.Basic => FontAwesomeIcon.SlidersH,
			MainWindowTab.Appearance => FontAwesomeIcon.Palette,
			MainWindowTab.Windows => FontAwesomeIcon.WindowRestore,
			MainWindowTab.Auto => FontAwesomeIcon.Robot,
			MainWindowTab.Target => FontAwesomeIcon.Crosshairs,
			MainWindowTab.Duty => FontAwesomeIcon.Shield,
			MainWindowTab.Extra => FontAwesomeIcon.PuzzlePiece,
			MainWindowTab.Debug => FontAwesomeIcon.Bug,
			MainWindowTab.AutoDuty => FontAwesomeIcon.Route,
			_ => FontAwesomeIcon.Circle,
		};
	}

	public static string CNString(this MainWindowTab tab)
	{
		return tab switch
		{
			MainWindowTab.About => "关于",
			MainWindowTab.Rotation => "循环",
			MainWindowTab.Main => "主窗口",
			MainWindowTab.Job => "职业",
			MainWindowTab.Duty => "任务",
			MainWindowTab.Actions => "技能",
			MainWindowTab.List => "列表",
			MainWindowTab.Basic => "基础",
			MainWindowTab.Appearance => "外观",
			MainWindowTab.Windows => "窗口",
			MainWindowTab.Auto => "自动",
			MainWindowTab.Target => "目标",
			MainWindowTab.Extra => "额外",
			MainWindowTab.Debug => "调试",
			_ => tab.ToString()
		};
	}
}

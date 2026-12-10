using Dalamud.Interface.Windowing;
using RebornMaterial;

namespace RotationSolver.UI;

public partial class MainWindow
{
	private static readonly Vector2 DefaultSize = new(960f, 640f);

	private static readonly WindowSizeConstraints DefaultSizeConstraints = new()
	{
		MinimumSize = new Vector2(360, 340),
		MaximumSize = new Vector2(5000, 5000),
	};

	private const string DiscordUrl = "https://discord.gg/r9V4RHYt6v";
	private const string KofiUrl = "https://ko-fi.com/ltscombatreborn";

	private static readonly M3WindowAction[] _windowActions =
	[
		new("##window_discord", FontAwesomeIcon.Comments, "Join the Discord"),
		new("##window_kofi", FontAwesomeIcon.MugHot, "Support the developer on Ko-fi"),
		new("##window_reset", FontAwesomeIcon.Skull, "Reset all plugin settings"),
		new("##window_lock", FontAwesomeIcon.LockOpen, "Lock the window in place"),
	];

	private static readonly M3WindowAction[] _lockedWindowActions =
	[
		.. _windowActions[..^1],
		new("##window_lock", FontAwesomeIcon.Lock, "Locked in place. Click to allow moving and resizing."),
	];

	private Vector2 _windowPos;
	private Vector2 _windowSize;

	protected override M3WindowAction[] WindowActions => Service.Config.IsMainWindowLock ? _lockedWindowActions : _windowActions;
	protected override int MinimumActions => Service.Config.IsMainWindowLock ? 1 : 0;
	protected override ImGuiWindowFlags ExtraFlags => Service.Config.IsMainWindowLock ? ImGuiWindowFlags.NoMove : ImGuiWindowFlags.None;
	protected override bool PreventResize => Service.Config.IsMainWindowLock;

	protected override void PreDrawFold()
	{
		Position = Service.Config.IsMainWindowLock ? OnScreenPosition() : null;
		PositionCondition = ImGuiCond.Always;
	}

	private Vector2? OnScreenPosition()
	{
		if (_windowSize == Vector2.Zero)
		{
			return null;
		}

		var viewport = ImGui.GetMainViewport();
		var min = viewport.WorkPos;
		var max = viewport.WorkPos + viewport.WorkSize;

		var x = MathF.Min(MathF.Max(_windowPos.X, min.X), max.X - _windowSize.X);
		var y = MathF.Max(MathF.Min(_windowPos.Y, max.Y - _windowSize.Y), min.Y);

		var pos = new Vector2(MathF.Floor(x), MathF.Floor(y));
		return pos == _windowPos ? null : pos;
	}

	protected override void OnWindowAction(int index)
	{
		// Indices follow _windowActions.
		switch (index)
		{
			case 0:
				OpenLinkSafely(DiscordUrl);
				break;

			case 1:
				OpenLinkSafely(KofiUrl);
				break;

			case 2:
				_showResetPopup = true;
				break;

			case 3:
				Service.Config.IsMainWindowLock = !Service.Config.IsMainWindowLock;
				break;
		}
	}
}

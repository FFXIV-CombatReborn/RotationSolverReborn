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

	private static readonly M3WindowAction[] _windowActions =
	[
		M3Support.DiscordAction,
		M3Support.KofiAction,
		new("##window_reset", FontAwesomeIcon.Skull, "Reset all plugin settings"),
	];

	protected override M3WindowAction[] WindowActions => _windowActions;

	protected override void OnWindowAction(int index)
	{
		switch (index)
		{
			case 0:
				OpenLinkSafely(DiscordUrl);
				break;

			case 1:
				OpenLinkSafely(M3Support.KofiUrl);
				break;

			case 2:
				_showResetPopup = true;
				break;
		}
	}
}

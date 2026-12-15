using ECommons.DalamudServices;
using RebornMaterial;

namespace RotationSolver.UI;

public partial class MainWindow
{
	private void DrawAppearance()
	{
		_UIHeader?.Draw();

		using (M3Card.Begin("appearance_window", "Window", FontAwesomeIcon.WindowMaximize, M3.Scheme.Secondary,
			subtitle: "Also available from the window options menu in the top-right bar."))
		{
			var pinned = IsPinned;
			if (M3Widgets.RowSwitch("Pin window", ref pinned,
				"Locks the window in place and keeps Escape from closing it."))
			{
				IsPinned = pinned;
			}

			var clickthrough = IsClickthrough;
			if (M3Widgets.RowSwitch("Clickthrough", ref clickthrough,
				"Lets clicks pass through the window. Use the top-right toggle to turn it back off."))
			{
				IsClickthrough = clickthrough;
			}

			var opacity = (WindowOpacity ?? 1f) * 100f;
			if (M3Widgets.RowDragFloat("Window opacity", ref opacity, 10f, 100f, "%.0f%%",
				"Fades the window and its controls. Text stays solid so it remains readable.", step: 5f))
			{
				var normalized = MathF.Round(opacity) / 100f;
				WindowOpacity = normalized >= 0.995f ? null : normalized;
			}

			var blur = (BackgroundBlur ?? 0f) * 100f;
			if (M3Widgets.RowDragFloat("Background blur", ref blur, 0f, 100f, "%.0f%%",
				"Blurs the game world behind the window.", step: 5f))
			{
				var normalized = MathF.Round(blur) / 100f;
				BackgroundBlur = normalized <= 0.005f ? null : normalized;
			}

			var hasWindowOverrides = IsPinned || IsClickthrough || IsTopMost || BgAlpha.HasValue || WindowOpacity.HasValue || BackgroundBlur.HasValue;
			if (M3Widgets.Button("##appearance_reset_window", "Reset window", M3ButtonStyle.Text, FontAwesomeIcon.Undo, enabled: hasWindowOverrides))
			{
				IsPinned = false;
				IsClickthrough = false;
				IsTopMost = false;
				BgAlpha = null;
				WindowOpacity = null;
				BackgroundBlur = null;
			}
		}
	}

	private static void DrawCustomizeUI()
	{
		if (Svc.PluginInterface.UiBuilder.ShouldUseReducedMotion)
		{
			M3Widgets.Banner("##ui_reduced_motion", "Dalamud's Reduced Motion setting is active, so animations are currently off.",
				M3Severity.Info, FontAwesomeIcon.InfoCircle);
			ImGui.Dummy(new Vector2(0f, M3.Space1));
		}

		_allSearchable.DrawItems(Configs.UiCustomize);

		var config = Service.Config;
		var defaults = Service.ConfigDefault;
		var isDefault = config.UiTextScale == defaults.UiTextScale
			&& config.UiElementScale == defaults.UiElementScale
			&& config.UiPaddingScale == defaults.UiPaddingScale
			&& config.UiMotionScale == defaults.UiMotionScale;
		if (M3Widgets.Button("##ui_reset_sizes", "Reset sizes", M3ButtonStyle.Text, FontAwesomeIcon.Undo, enabled: !isDefault))
		{
			config.UiTextScale = defaults.UiTextScale;
			config.UiElementScale = defaults.UiElementScale;
			config.UiPaddingScale = defaults.UiPaddingScale;
			config.UiMotionScale = defaults.UiMotionScale;
		}
	}

	private static void DrawWindows()
	{
		using (M3Card.Begin("windows_additional", "Additional Windows", FontAwesomeIcon.WindowRestore, M3.Scheme.Secondary,
			subtitle: "The State, Control, Next Action, Intercepted Action and Action Timeline windows."))
		{
			_allSearchable.DrawItems(Configs.UiWindows);
		}
	}

	private static readonly CollapsingHeaderGroup _UIHeader = BuildHeaderGroup(
		new Dictionary<Func<string>, Action>
		{
			{
				() => UiString.ConfigWindow_UI_Information.GetDescription(),
				() => _allSearchable.DrawItems(Configs.UiInformation)
			},
			{
				() => UiString.ConfigWindow_UI_Customize.GetDescription(),
				DrawCustomizeUI
			},
			{
				() => UiString.ConfigWindow_UI_Hotbars.GetDescription(),
				() => _allSearchable.DrawItems(Configs.UiHotbars)
			},
		},
		(UiString.ConfigWindow_UI_Information, FontAwesomeIcon.InfoCircle),
		(UiString.ConfigWindow_UI_Customize, FontAwesomeIcon.Palette),
		(UiString.ConfigWindow_UI_Hotbars, FontAwesomeIcon.Th));
}

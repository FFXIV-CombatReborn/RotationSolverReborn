using RebornMaterial;

namespace RotationSolver.UI.SearchableConfigs;

internal class AccentColorSearch(PropertyInfo property) : ColorEditSearch(property)
{
	internal static readonly M3ColorChoice[] Presets = M3Appearance.AccentPresets("Crimson", M3ColorMath.FromRgb(0xB0201F));

	protected override void DrawMain()
	{
		var value = Value;
		var count = Presets.Length + 1;
		var swatch = M3Widgets.ColorSwatchSize;
		var gap = M3Widgets.ColorChoicesWidth(2) - (swatch * 2f);
		var width = MathF.Min(M3Widgets.ColorChoicesWidth(Presets.Length, custom: true), M3SettingRow.MaxControlWidth(RowIcon));
		var perLine = Math.Max(1, (int)MathF.Floor((width + gap + 0.5f) / (swatch + gap)));
		var lines = (count + perLine - 1) / perLine;
		var controlSize = new Vector2(width, (lines * swatch) + ((lines - 1) * gap));

		var row = M3SettingRow.Begin(RowLabel, SupportingText, controlSize, labelColor: LabelColor, leadingIcon: RowIcon);

		ImGui.SetCursorScreenPos(row.ControlPosition);
		if (M3Widgets.ColorChoices(ControlId, ref value, Presets, custom: true, maxWidth: width))
		{
			Value = value;
			OnUserChanged();
		}

		RowInteractions(row);
		M3SettingRow.End(row);
	}
}

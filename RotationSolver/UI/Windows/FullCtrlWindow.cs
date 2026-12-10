using RebornMaterial;

namespace RotationSolver.UI.Windows;

internal abstract class FullCtrlWindow(string name) : M3Window(name, BaseFlags)
{
	public const ImGuiWindowFlags BaseFlags = ImGuiWindowFlags.NoScrollbar
						| ImGuiWindowFlags.NoNav
						| ImGuiWindowFlags.NoScrollWithMouse;

	protected override void PreDrawThemed()
	{
		var config = Service.Config;
		var bgColor = config.IsControlWindowLock
			? config.ControlWindowLockBg
			: config.ControlWindowUnlockBg;
		ImGui.PushStyleColor(ImGuiCol.WindowBg, bgColor);

		Flags = BaseFlags;
		if (config.IsControlWindowLock)
		{
			Flags |= ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove;
		}

		ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0);

		base.PreDrawThemed();
	}

	protected override void PostDrawThemed()
	{
		base.PostDrawThemed();
		ImGui.PopStyleColor();
		ImGui.PopStyleVar();
	}
}

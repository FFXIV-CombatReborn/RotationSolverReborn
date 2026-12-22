using ECommons.ExcelServices;

namespace RotationSolver.Configuration;

internal static class ConfigScope
{
	internal static Job? Forced { get; set; }

	public static Job Current => Forced ?? DataCenter.Job;
}

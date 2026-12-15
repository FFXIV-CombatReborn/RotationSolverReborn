using Dalamud.Interface.Windowing;

namespace RotationSolver.UI;

internal interface IWindowAppearance
{
	float? WindowOpacity { get; set; }

	float? BackgroundBlur { get; set; }
}

internal sealed class WindowAppearanceStore
{
	private readonly Dictionary<IWindow, (string Id, float? Opacity, float? Blur)> _known = [];

	public bool Sync(WindowSystem windowSystem, Dictionary<string, float> opacities, Dictionary<string, float> blurs)
	{
		var changed = false;
		var windows = windowSystem.Windows;
		for (var i = 0; i < windows.Count; i++)
		{
			var window = windows[i];
			if (window is not IWindowAppearance fold)
			{
				continue;
			}

			if (!_known.TryGetValue(window, out var known))
			{
				var id = StableId(window.WindowName);
				fold.WindowOpacity = opacities.TryGetValue(id, out var opacity) ? NormalizeOpacity(opacity) : null;
				fold.BackgroundBlur = blurs.TryGetValue(id, out var blur) ? NormalizeBlur(blur) : null;
				_known[window] = (id, fold.WindowOpacity, fold.BackgroundBlur);
				continue;
			}

			if (fold.WindowOpacity == known.Opacity && fold.BackgroundBlur == known.Blur)
			{
				continue;
			}

			_known[window] = (known.Id, fold.WindowOpacity, fold.BackgroundBlur);
			Store(opacities, known.Id, NormalizeOpacity(fold.WindowOpacity));
			Store(blurs, known.Id, NormalizeBlur(fold.BackgroundBlur));
			changed = true;
		}

		return changed;
	}

	public static Dictionary<string, float> NormalizeOpacities(Dictionary<string, float>? values)
	{
		return Normalize(values, NormalizeOpacity);
	}

	public static Dictionary<string, float> NormalizeBlurs(Dictionary<string, float>? values)
	{
		return Normalize(values, NormalizeBlur);
	}

	private static Dictionary<string, float> Normalize(Dictionary<string, float>? values, Func<float?, float?> normalize)
	{
		var result = new Dictionary<string, float>();
		if (values == null)
		{
			return result;
		}

		foreach (var (id, value) in values)
		{
			if (!string.IsNullOrEmpty(id) && normalize(value) is { } normalized)
			{
				result[id] = normalized;
			}
		}

		return result;
	}

	private static float? NormalizeOpacity(float? value)
	{
		return value is not { } opacity || float.IsNaN(opacity) || opacity >= 0.995f ? null : Math.Clamp(opacity, 0.1f, 1f);
	}

	private static float? NormalizeBlur(float? value)
	{
		return value is not { } blur || float.IsNaN(blur) || blur <= 0.005f ? null : Math.Clamp(blur, 0f, 1f);
	}

	private static void Store(Dictionary<string, float> values, string id, float? value)
	{
		if (value is { } stored)
		{
			values[id] = stored;
		}
		else
		{
			values.Remove(id);
		}
	}

	private static string StableId(string windowName)
	{
		var index = windowName.IndexOf("###", StringComparison.Ordinal);
		return index >= 0 ? windowName[(index + 3)..] : windowName;
	}
}

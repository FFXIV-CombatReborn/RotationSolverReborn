using RebornMaterial;

namespace RotationSolver.Configuration.RotationConfig;

internal class RotationConfigCombo : RotationConfigBase
{
	/// <summary>
	/// Gets the display values for the combo box.
	/// </summary>
	public string[] DisplayValues { get; }

	/// <summary>
	/// Gets the enum names for the combo box.
	/// </summary>
	public string[] EnumNames { get; }

	public bool IsSegmented { get; }

	public M3Segment[] Segments { get; }

	/// <summary>
	/// Initializes a new instance of the <see cref="RotationConfigCombo"/> class.
	/// </summary>
	/// <param name="rotation">The custom rotation instance.</param>
	/// <param name="property">The property information.</param>
	public RotationConfigCombo(ICustomRotation rotation, PropertyInfo property)
	: base(rotation, property)
	{
		(DisplayValues, EnumNames, IsSegmented, Segments) = BuildOptions(property);
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="RotationConfigCombo"/> class.
	/// </summary>
	/// <param name="rotation">The custom rotation instance.</param>
	/// <param name="property">The property information.</param>
	public RotationConfigCombo(DutyRotation rotation, PropertyInfo property)
	: base(rotation, property)
	{
		(DisplayValues, EnumNames, IsSegmented, Segments) = BuildOptions(property);
	}

	private static (string[] DisplayValues, string[] EnumNames, bool IsSegmented, M3Segment[] Segments) BuildOptions(PropertyInfo property)
	{
		if (!property.PropertyType.IsEnum)
		{
			throw new ArgumentException("Property type must be an enum", nameof(property));
		}

		List<string> names = [];
		List<string> enumNames = [];
		foreach (Enum v in Enum.GetValues(property.PropertyType))
		{
			var fieldInfo = property.PropertyType.GetField(v.ToString());
			var descriptionAttribute = fieldInfo?.GetCustomAttribute<DescriptionAttribute>();
			names.Add(descriptionAttribute?.Description ?? v.ToString());
			enumNames.Add(v.ToString());
		}

		string[] displayValues = [.. names];
		var isSegmented = property.GetCustomAttribute<RotationConfigAttribute>() is { Segmented: true }
			&& displayValues.Length is >= 2 and <= 3;
		var segments = isSegmented
			? Array.ConvertAll(displayValues, static label => new M3Segment(label))
			: [];

		return (displayValues, [.. enumNames], isSegmented, segments);
	}

	/// <summary>
	/// Returns a string that represents the current object.
	/// </summary>
	/// <returns>A string that represents the current object.</returns>
	public override string ToString()
	{
		return Value;
	}

	/// <summary>
	/// Executes a command to update the combo box configuration.
	/// </summary>
	/// <param name="set">The rotation config set.</param>
	/// <param name="str">The command string.</param>
	/// <returns><c>true</c> if the command was executed; otherwise, <c>false</c>.</returns>
	public override bool DoCommand(IRotationConfigSet set, string str)
	{
		if (!base.DoCommand(set, str))
		{
			return false;
		}

		Value = DisplayValues[ResolveIndex(DisplayValues, EnumNames, Value, str[Name.Length..].Trim())];
		return true;
	}

	internal static int ResolveIndex(string[] displayValues, string[] enumNames, string current, string arg)
	{
		var length = displayValues.Length;
		if (length == 0)
		{
			return 0;
		}

		if (int.TryParse(arg, out var num))
		{
			return ((num % length) + length) % length;
		}

		for (var i = 0; i < length; i++)
		{
			if (displayValues[i].Equals(arg, StringComparison.OrdinalIgnoreCase) ||
				enumNames[i].Equals(arg, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}

		var currentIdx = Array.IndexOf(displayValues, current);
		if (currentIdx < 0)
		{
			currentIdx = Array.IndexOf(enumNames, current);
		}

		return (Math.Max(currentIdx, 0) + 1) % length;
	}

	internal int FindIndex(string? value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return -1;
		}

		var idx = Array.IndexOf(DisplayValues, value);
		if (idx >= 0)
		{
			return idx;
		}

		return Array.IndexOf(EnumNames, value);
	}

	internal bool MatchesValue(string? value, object? targetValue)
	{
		var targetStr = targetValue?.ToString();
		if (string.Equals(value, targetStr, StringComparison.Ordinal))
		{
			return true;
		}

		var idx = FindIndex(value);
		return idx >= 0 && (string.Equals(DisplayValues[idx], targetStr, StringComparison.Ordinal)
			|| string.Equals(EnumNames[idx], targetStr, StringComparison.Ordinal));
	}
}
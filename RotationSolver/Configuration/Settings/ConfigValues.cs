using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Globalization;

namespace RotationSolver.Configuration;

internal static class ConfigValues
{
	public static readonly JsonSerializerSettings Settings = new()
	{
		ObjectCreationHandling = ObjectCreationHandling.Replace,
		Culture = CultureInfo.InvariantCulture,
		Converters = { new StringEnumConverter(), new SortedDictionaryConverter() },
	};

	public static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings);

	public static string ToJson(object? value) => JsonConvert.SerializeObject(value, Formatting.None, Settings);

	public static object? FromJson(string json, Type type) => JsonConvert.DeserializeObject(json, type, Settings);

	public static object? FromToken(JToken token, Type type) => token.Type == JTokenType.Null ? null : token.ToObject(type, Serializer);

	public static string Compact(JToken token) => token.ToString(Formatting.None);

	public static string Format(object? value) => value switch
	{
		null => "null",
		bool b => b ? "true" : "false",
		string s => s,
		Enum e => e.ToString(),
		IFormattable f when value.GetType().IsPrimitive => f.ToString(null, CultureInfo.InvariantCulture),
		_ => ToJson(value),
	};

	public static bool TryParse(ConfigSetting setting, string text, out object? value, out string error)
	{
		value = null;
		error = string.Empty;
		var type = Nullable.GetUnderlyingType(setting.ValueType) ?? setting.ValueType;
		var trimmed = text.Trim();
		try
		{
			if (setting.AllowsNull && trimmed.Equals("null", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}

			if (type == typeof(bool))
			{
				switch (trimmed.ToLowerInvariant())
				{
					case "true" or "on" or "1" or "yes":
						value = true;
						return true;
					case "false" or "off" or "0" or "no":
						value = false;
						return true;
					default:
						error = $"'{text}' is not true, false, on or off.";
						return false;
				}
			}

			if (type == typeof(string))
			{
				value = text;
				return true;
			}

			if (type.IsEnum)
			{
				if (Enum.TryParse(type, trimmed, true, out var parsed))
				{
					value = parsed;
					return true;
				}
				error = $"'{text}' is not one of: {string.Join(", ", Enum.GetNames(type))}.";
				return false;
			}

			if (type.IsPrimitive || type == typeof(decimal))
			{
				value = Convert.ChangeType(trimmed, type, CultureInfo.InvariantCulture);
				return true;
			}

			value = FromToken(JToken.Parse(trimmed), setting.ValueType);
			return true;
		}
		catch (Exception e)
		{
			error = $"'{text}' can't be read as {type.Name}: {e.Message}";
			return false;
		}
	}

	public static object? Validate(ConfigSetting setting, object? value, out bool valid)
	{
		valid = true;
		var type = Nullable.GetUnderlyingType(setting.ValueType) ?? setting.ValueType;
		if (value == null)
		{
			if (setting.AllowsNull)
			{
				return null;
			}
			if (typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string))
			{
				if (type.IsArray)
				{
					return Array.CreateInstance(type.GetElementType()!, 0);
				}
				if (type.GetConstructor(Type.EmptyTypes) != null)
				{
					return Activator.CreateInstance(type);
				}
			}
			valid = false;
			return setting.CreateDefault();
		}

		if (!type.IsInstanceOfType(value))
		{
			valid = false;
			return setting.CreateDefault();
		}

		switch (value)
		{
			case float f when !float.IsFinite(f):
			case double d when !double.IsFinite(d):
				valid = false;
				return setting.CreateDefault();
			case Enum e when !IsDefined(type, e):
				valid = false;
				return setting.CreateDefault();
			case Vector4 v when !setting.AllowTransparency:
				return v with { W = 1f };
		}

		if (setting.Range is { } range && range.MinValue <= range.MaxValue)
		{
			switch (value)
			{
				case float f:
					return (float)Round(Math.Clamp(f, range.MinValue, range.MaxValue), range.Step);
				case double d:
					return Round(Math.Clamp(d, range.MinValue, range.MaxValue), range.Step);
				case int i:
					return Math.Clamp(i, (int)MathF.Ceiling(range.MinValue), (int)MathF.Floor(range.MaxValue));
				case Vector2 v:
					return new Vector2((float)Round(Math.Clamp(v.X, range.MinValue, range.MaxValue), range.Step), (float)Round(Math.Clamp(v.Y, range.MinValue, range.MaxValue), range.Step));
				case Vector2Int v:
					return new Vector2Int(Math.Clamp(v.X, (int)MathF.Ceiling(range.MinValue), (int)MathF.Floor(range.MaxValue)), Math.Clamp(v.Y, (int)MathF.Ceiling(range.MinValue), (int)MathF.Floor(range.MaxValue)));
			}
		}
		return value;
	}

	private sealed class SortedDictionaryConverter : JsonConverter
	{
		public override bool CanRead => false;

		public override bool CanConvert(Type objectType) => typeof(IDictionary).IsAssignableFrom(objectType);

		public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
			=> throw new NotSupportedException();

		public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
		{
			if (value is not IDictionary dictionary)
			{
				writer.WriteNull();
				return;
			}

			var entries = new List<KeyValuePair<string, object?>>(dictionary.Count);
			foreach (DictionaryEntry entry in dictionary)
			{
				entries.Add(new(Convert.ToString(entry.Key, CultureInfo.InvariantCulture) ?? string.Empty, entry.Value));
			}
			entries.Sort(static (a, b) => string.CompareOrdinal(a.Key, b.Key));
			writer.WriteStartObject();
			foreach (var (key, item) in entries)
			{
				writer.WritePropertyName(key);
				serializer.Serialize(writer, item);
			}
			writer.WriteEndObject();
		}
	}

	private static double Round(double value, float step)
	{
		if (step <= 0f)
		{
			return value;
		}

		var decimals = 0;
		var scaled = (double)(decimal)step;
		while (decimals < 6 && Math.Abs(scaled - Math.Round(scaled)) > 1e-9)
		{
			scaled *= 10;
			++decimals;
		}
		return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
	}

	private static bool IsDefined(Type type, Enum value)
	{
		if (!type.IsDefined(typeof(FlagsAttribute), false))
		{
			return Enum.IsDefined(type, value);
		}

		ulong mask = 0;
		foreach (var defined in Enum.GetValues(type))
		{
			mask |= Bits(defined);
		}
		return (Bits(value) & ~mask) == 0;
	}

	private static ulong Bits(object value)
		=> Type.GetTypeCode(Enum.GetUnderlyingType(value.GetType())) is TypeCode.Byte or TypeCode.UInt16 or TypeCode.UInt32 or TypeCode.UInt64
			? Convert.ToUInt64(value, CultureInfo.InvariantCulture)
			: unchecked((ulong)Convert.ToInt64(value, CultureInfo.InvariantCulture));
}

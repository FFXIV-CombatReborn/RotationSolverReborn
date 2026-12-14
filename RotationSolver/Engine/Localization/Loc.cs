using ECommons.DalamudServices;
using ECommons.Reflection;
using RebornMaterial;
using System.Text;

namespace RotationSolver.Engine.Localization;

internal enum PluginLanguage : byte
{
	[Description("Same as Dalamud")]
	Auto,

	[Description("English"), NotLocalized]
	English,

	[Description("简体中文"), NotLocalized]
	ChineseSimplified,

	[Description("繁體中文"), NotLocalized]
	ChineseTraditional,

	[Description("日本語"), NotLocalized]
	Japanese,

	[Description("한국어"), NotLocalized]
	Korean,

	[Description("Français"), NotLocalized]
	French,

	[Description("Deutsch"), NotLocalized]
	German,
}

internal static class Loc
{
	private static readonly Lock _lock = new();
	private static PluginLanguage? _setting;
	private static string? _dalamudLanguage;
	private static IReadOnlyDictionary<string, string>? _table;
	private static bool? _chineseClient;
	private static int _fontVersion = -1;
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, string> _typeKeys = new();

	public static PluginLanguage Current { get; private set; } = PluginLanguage.English;

	public static int Version { get; private set; }

	public static bool IsChineseClient => _chineseClient ??= GetClientLanguage() is "Chinese" or "ChineseSimplified";

	public static string Get(string key, string english)
	{
		Refresh();
		return _table != null && _table.TryGetValue(key, out var text) ? text : english;
	}

	public static string Name<T>(T value) where T : struct, Enum
	{
		var name = value.ToString();
		return Get($"{TypeKey(typeof(T))}.{name}.Name", name);
	}

	public static string TypeKey(Type type)
		=> _typeKeys.GetOrAdd(type, static t => t.DeclaringType == null ? t.Name : TypeKey(t.DeclaringType) + "." + t.Name);

	public static void Refresh()
	{
		var setting = Service.Config.UiLanguage;
		var dalamudLanguage = GetDalamudLanguage();
		if (setting == _setting && dalamudLanguage == _dalamudLanguage)
		{
			return;
		}

		lock (_lock)
		{
			if (setting == _setting && dalamudLanguage == _dalamudLanguage)
			{
				return;
			}

			var language = setting == PluginLanguage.Auto ? FromDalamud(dalamudLanguage) : setting;
			_table = LocalizationTables.Get(Code(language));
			Current = language;
			_dalamudLanguage = dalamudLanguage;
			_setting = setting;
			Version++;
		}
	}

	public static void ApplyFonts()
	{
		Refresh();
		if (_fontVersion == Version)
		{
			return;
		}

		_fontVersion = Version;

		List<M3ExtraGlyphs> sets = [];
		foreach (var language in Enum.GetValues<PluginLanguage>())
		{
			if (Script(language) is { } nameScript)
			{
				sets.Add(new M3ExtraGlyphs(nameScript, language.GetDescription()));
			}
		}

		if (Script(Current) is { } script && _table != null)
		{
			var text = new StringBuilder();
			foreach (var value in _table.Values)
			{
				_ = text.Append(value);
			}

			sets.Add(new M3ExtraGlyphs(script, text.ToString()));
		}

		M3Fonts.SetExtraGlyphs(sets);
	}

	private static M3Script? Script(PluginLanguage language) => language switch
	{
		PluginLanguage.ChineseSimplified => M3Script.ChineseSimplified,
		PluginLanguage.ChineseTraditional => M3Script.ChineseTraditional,
		PluginLanguage.Japanese => M3Script.Japanese,
		PluginLanguage.Korean => M3Script.Korean,
		_ => null,
	};

	public static string Code(PluginLanguage language) => language switch
	{
		PluginLanguage.ChineseSimplified => "zh-Hans",
		PluginLanguage.ChineseTraditional => "zh-Hant",
		PluginLanguage.Japanese => "ja",
		PluginLanguage.Korean => "ko",
		PluginLanguage.French => "fr",
		PluginLanguage.German => "de",
		_ => "en",
	};

	private static PluginLanguage FromDalamud(string? code) => code?.ToLowerInvariant() switch
	{
		"zh" or "zh-cn" or "zh-hans" => PluginLanguage.ChineseSimplified,
		"tw" or "zh-tw" or "zh-hant" => PluginLanguage.ChineseTraditional,
		"ja" => PluginLanguage.Japanese,
		"ko" => PluginLanguage.Korean,
		"fr" => PluginLanguage.French,
		"de" => PluginLanguage.German,
		_ => IsChineseClient ? PluginLanguage.ChineseSimplified : PluginLanguage.English,
	};

	private static string? GetDalamudLanguage()
	{
		try
		{
			return Svc.PluginInterface?.UiLanguage;
		}
		catch
		{
			return null;
		}
	}

	private static string GetClientLanguage()
	{
		return DalamudReflector.TryGetDalamudStartInfo(out var startInfo, Svc.PluginInterface)
			? startInfo.Language.ToString()
			: Svc.ClientState.ClientLanguage.ToString();
	}
}

using ECommons.DalamudServices;

namespace RotationSolver.Engine.Data;

/// <summary>
/// Enum representing different types of compatibility issues.
/// </summary>
[Flags]
public enum CompatibleType : byte
{
	/// <summary>
	/// 
	/// </summary>
	Skill_Usage = 1 << 0,

	/// <summary>
	/// 
	/// </summary>
	Skill_Selection = 1 << 1,

	/// <summary>
	/// 
	/// </summary>
	Crash = 1 << 2,

	/// <summary>
	/// 
	/// </summary>
	Broken = 1 << 3,
}

/// <summary>
/// Struct representing an incompatible plugin.
/// </summary>
public readonly struct IncompatiblePlugin
{
	/// <summary>
	/// 
	/// </summary>
	public string Name { get; init; }

	/// <summary>
	///
	/// </summary>
	public string Icon { get; init; }

	/// <summary>
	/// 
	/// </summary>
	public string Url { get; init; }

	/// <summary>
	/// 
	/// </summary>
	public string Features { get; init; }

	/// <summary>
	/// Checks if the plugin is enabled.
	/// </summary>
	[Newtonsoft.Json.JsonIgnore]
	public readonly bool IsEnabled => PluginCompatibility.IsPluginEnabled(Name);

	/// <summary>
	/// Checks if the plugin is installed.
	/// </summary>
	[Newtonsoft.Json.JsonIgnore]
	public readonly bool IsInstalled => PluginCompatibility.IsPluginInstalled(Name);

	/// <summary>
	/// 
	/// </summary>
	public CompatibleType Type { get; init; }
}

internal static class PluginCompatibility
{
	private const long CacheTtlMs = 1000;
	private static readonly Lock _cacheLock = new();
	private static long _cacheTick = long.MinValue;
	private static readonly HashSet<string> _installedNames = new(StringComparer.OrdinalIgnoreCase);
	private static readonly HashSet<string> _enabledNames = new(StringComparer.OrdinalIgnoreCase);

	private static void EnsureCache()
	{
		var now = Environment.TickCount64;
		if (_cacheTick != long.MinValue && now - _cacheTick < CacheTtlMs)
		{
			return;
		}

		_installedNames.Clear();
		_enabledNames.Clear();
		foreach (var x in Svc.PluginInterface.InstalledPlugins)
		{
			_ = _installedNames.Add(x.Name);
			_ = _installedNames.Add(x.InternalName);
			if (x.IsLoaded)
			{
				_ = _enabledNames.Add(x.Name);
				_ = _enabledNames.Add(x.InternalName);
			}
		}
		_cacheTick = now;
	}

	internal static bool IsPluginEnabled(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}

		lock (_cacheLock)
		{
			EnsureCache();
			return _enabledNames.Contains(name);
		}
	}

	internal static bool IsPluginInstalled(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}

		lock (_cacheLock)
		{
			EnsureCache();
			return _installedNames.Contains(name);
		}
	}

	public static readonly IncompatiblePlugin[] IncompatiblePlugins =
	[
		new()
		{
			Name = "XIV Combo",
			Icon = "https://raw.githubusercontent.com/MKhayle/XIVComboExpanded/master/res/icon.png",
			Url = "https://github.com/attickdoor/XivComboPlugin",
			Features = "May conflict with autorotation and targeting",
			Type = CompatibleType.Skill_Usage | CompatibleType.Broken
		},
		new()
		{
			Name = "XIV Combo Expanded",
			Icon = "https://raw.githubusercontent.com/MKhayle/XIVComboExpanded/master/res/icon.png",
			Url = "https://github.com/daemitus/XIVComboPlugin",
			Features = "Fork of XIV Combo. May conflict with autorotation and targeting",
			Type = CompatibleType.Skill_Usage | CompatibleType.Broken
		},
		new()
		{
			Name = "XIVSlothCombo",
			Icon = "https://raw.githubusercontent.com/Nik-Potokar/XIVSlothCombo/main/res/plugin/xivslothcombo.png",
			Url = "https://github.com/Nik-Potokar/XIVSlothCombo",
			Features = "Fork of XIV Combo Expanded. May conflict with autorotation and targeting",
			Type = CompatibleType.Skill_Usage | CompatibleType.Broken
		},
		new()
		{
			Name = "Wrath Combo",
			Icon = "https://s3.puni.sh/media/plugin/60/icon-2bwhkn3zf1f.png",
			Url = "https://github.com/PunishXIV/WrathCombo",
			Features = "Fork of XIVSlothCombo. May conflict with autorotation and targeting",
			Type = CompatibleType.Skill_Usage | CompatibleType.Broken | CompatibleType.Crash
		},
		new()
		{
			Name = "BossMod Reborn",
			Icon = "https://raw.githubusercontent.com/FFXIV-CombatReborn/RebornAssets/main/IconAssets/BMR_Icon.png",
			Url = "https://github.com/FFXIV-CombatReborn/BossmodReborn",
			Features = "Combat Reborn's fork of Boss Mod. May conflict with autorotation and targeting, though mitigations exist",
			Type = CompatibleType.Skill_Usage
		},
		new()
		{
			Name = "BossMod",
			Icon = "https://raw.githubusercontent.com/awgil/ffxiv_bossmod/master/Data/icon.png",
			Url = "https://github.com/FFXIV-CombatReborn/BossmodReborn",
			Features = "Autorotation and targeting conflicts",
			Type = CompatibleType.Skill_Usage
		},
		new()
		{
			Name = "Redirect",
			Icon = "https://raw.githubusercontent.com/cairthenn/Redirect/main/Redirect/icon.png",
			Url = "https://github.com/cairthenn/Redirect",
			Features = "Skill targeting conflicts",
			Type = CompatibleType.Skill_Usage
		},
		new()
		{
			Name = "ReAction",
			Icon = "",
			Url = "https://github.com/UnknownX7/ReAction",
			Features = "May have issues with skill queueing settings",
			Type = CompatibleType.Skill_Usage
		},
		new()
		{
			Name = "ReActionEX",
			Icon = "",
			Url = "https://github.com/Taurenkey/ReActionEX",
			Features = "May have issues with skill queueing settings",
			Type = CompatibleType.Skill_Usage
		},
		new()
		{
			Name = "Olympus",
			Icon = "",
			Url = "https://github.com/RoseOfficial/Olympus",
			Features = "AI slop clone of RSR",
			Type = CompatibleType.Skill_Usage | CompatibleType.Broken | CompatibleType.Crash
		},
		new()
		{
			Name = "Auto PVP Series Grind",
			Icon = "https://raw.githubusercontent.com/XeldarAlz/FFXIV-AutoPVPSeriesGrind/master/AutoPvpSeriesGrind/Images/Icon.png",
			Url = "https://github.com/XeldarAlz/FFXIV-AutoPVPSeriesGrind",
			Features = "AI slop plugin that bot-farms PvP matches, it used to use RSR and break installs, now the author ripped off RSR code with his chatbot and is now an AI slop RSR clone; RSR blocks autorotation in PvP while this is enabled",
			Type = CompatibleType.Broken | CompatibleType.Crash
		}
	];
}

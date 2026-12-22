using Dalamud.Configuration;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.Logging;
using RebornMaterial;
using System.Collections.Concurrent;
using static RotationSolver.Configuration.ConfigTypes;

namespace RotationSolver.Configuration;

[ConfigNode("auto.actionusage")]
[ConfigNode("auto.intercept")]
[ConfigNode("auto.itemusage")]
[ConfigNode("basic.autoswitch")]
[ConfigNode("basic.commands")]
[ConfigNode("basic.timer")]
[ConfigNode("debug")]
[ConfigNode("duties.alliance")]
[ConfigNode("duties.chaoticalliance")]
[ConfigNode("duties.crucibleoftheunbroken")]
[ConfigNode("duties.deepdungeon")]
[ConfigNode("duties.dungeon")]
[ConfigNode("duties.extreme")]
[ConfigNode("duties.fieldops")]
[ConfigNode("duties.pvp")]
[ConfigNode("duties.savage")]
[ConfigNode("duties.themaskedcarnivale")]
[ConfigNode("duties.treasuredungeon")]
[ConfigNode("duties.ultimate")]
[ConfigNode("duties.variantdungeon")]
[ConfigNode("events")]
[ConfigNode("extra")]
[ConfigNode("healing")]
[ConfigNode("lists.castingarea")]
[ConfigNode("lists.knockback")]
[ConfigNode("raise")]
[ConfigNode("rotations")]
[ConfigNode("state")]
[ConfigNode("target")]
[ConfigNode("ui.customize")]
[ConfigNode("ui.hotbars")]
[ConfigNode("ui.information")]
[ConfigNode("ui.windows")]
internal partial class Configs : IPluginConfiguration, IM3Settings
{
	[JsonIgnore]
	public const string
		BasicTimer = "BasicTimer",
		BasicAutoSwitch = "BasicAutoSwitch",
		DutySpecificCrucibleOfTheUnbroken = "DutySpecificCrucibleOfTheUnbroken",
		DutySpecificTheMaskedCarnivale = "DutySpecificTheMaskedCarnivale",
		DutySpecificPvP = "DutySpecificPvP",
		DutySpecificFieldOps = "DutySpecificFieldOps",
		DutySpecificAlliance = "DutySpecificAlliance",
		DutySpecificDeepDungeon = "DutySpecificDeepDungeon",
		DutySpecificVariantDungeon = "DutySpecificVariantDungeon",
		DutySpecificTreasureDungeon = "DutySpecificTreasureDungeon",
		DutySpecificChaoticAlliance = "DutySpecificChaoticAlliance",
		DutySpecificDungeon = "DutySpecificDungeon",
		DutySpecificUltimate = "DutySpecificUltimate",
		DutySpecificExtreme = "DutySpecificExtreme",
		DutySpecificSavage = "DutySpecificSavage",
		BasicCommands = "BasicCommands",
		UiInformation = "UiInformation",
		UiCustomize = "UiCustomize",
		UiWindows = "UiWindows",
		UiHotbars = "UiHotbars",
		AutoActionUsage = "AutoActionUsage",
		AutoItemUsage = "AutoItemUsage",
		AutoIntercept = "AutoIntercept",
		HealingActionCondition = "HealingActionCondition",
		RaiseActionCondition = "RaiseActionCondition",
		TargetConfig = "TargetConfig",
		Extra = "Extra",
		ListCastingArea = "ListCastingArea",
		ListKnockback = "ListKnockback",
		Debug = "Debug";

	public const int CurrentVersion = 12;
	[NotSetting]
	public int Version { get; set; } = CurrentVersion;

	[Node("state")]
	public string LastSeenChangelog { get; set; } = "0.0.0.0";
	[Node("state")]
	public bool TutorialDone { get; set; } = false;

	[Node("ui.windows")]
	public AoEType StateWindowManualAoEType { get; set; } = AoEType.Cleave;

	[Node("ui.windows")]
	public bool ControlWindowLinkAutoFull { get; set; } = false;
	[Node("ui.windows")]
	public bool ControlWindowLinkManualCleave { get; set; } = false;

	private const float OldDefaultSpacing = 1.5f;

	[Node("state")]
	public bool SpacingDefaultUpdated { get; set; } = false;

	[Node("ui.windows")]
	public Dictionary<string, float> WindowOpacities { get; set; } = [];

	[Node("ui.windows")]
	public Dictionary<string, float> WindowBlurs { get; set; } = [];

	bool IM3Settings.UiDescriptionTooltips => !UiInlineDescriptions;

	[Node("events")]
	public List<ActionEventInfo> Events { get; private set; } = [];
	[Node("rotations")]
	public SortedSet<Job> DisabledJobs { get; private set; } = [];

	[Node("rotations")]
	public string[] RotationLibs { get; set; } = [];
	[Node("target")]
	public List<TargetingType> TargetingTypes { get; set; } = [];

	[Node("events")]
	public MacroInfo DutyStart { get; set; } = new MacroInfo();
	[Node("events")]
	public MacroInfo DutyEnd { get; set; } = new MacroInfo();

	#region Integer

	[Node("state")]
	public int ActionSequencerIndex { get; set; }

	[Node("extra")]
	[UI("Modifier key that unlocks movement", Description = "RB is for gamepad players.", Parent = nameof(PoslockCasting))]
	public ConsoleModifiers PoslockModifier { get; set; }

	[Node("target")]
	[Range(0, 10, ConfigUnitType.None)]
	public int TargetingIndex { get; set; }

	#endregion

	#region Jobs

	[Node("auto.actionusage")]
	[JobConfig, UI("Use Lucid Dreaming below this MP", Filter = AutoActionUsage)]
	[Range(0, 10000, ConfigUnitType.None)]
	private readonly int _lucidDreamingMpThreshold = 6000;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthAreaAbilityHot = 0.55f;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthAreaSpellHot = 0.55f;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthAreaAbility = 0.75f;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthAreaSpell = 0.65f;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthSingleAbilityHot = 0.65f;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthSingleSpellHot = 0.55f;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthSingleAbility = 0.7f;

	[Node("healing")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent)]
	private readonly float _healthSingleSpell = 0.65f;

	[Node("auto.actionusage")]
	[JobConfig, Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	[UI("Use invulnerability below this HP",
		Filter = AutoActionUsage, Section = 2,
		PvEFilter = JobFilterType.Tank, PvPFilter = JobFilterType.NoJob)]
	private readonly float _healthForDyingTanks = 0.15f;

	[Node("rotations")]
	[JobConfig]
	private readonly string _PvPRotationChoice = string.Empty;

	[Node("rotations")]
	[JobConfig]
	private readonly string _rotationChoice = string.Empty;
	#endregion

	[Node("rotations")]
	[JobConfig]
	private readonly ConcurrentDictionary<uint, ActionConfig> _rotationActionConfig = new();

	[Node("rotations")]
	[JobConfig]
	private readonly ConcurrentDictionary<uint, ItemConfig> _rotationItemConfig = new();

	[Node("rotations")]
	[JobChoiceConfig]
	private readonly ConcurrentDictionary<string, string> _rotationConfigurations = new();

	[Node("rotations")]
	public ConcurrentDictionary<uint, string> DutyRotationChoice { get; private set; } = new();
	[Node("rotations")]
	public ConcurrentDictionary<string, Dictionary<string, string>> DutyRotationConfigurations { get; private set; } = new();

	public void Save()
	{
		if (ConfigStore.Instance is { } store && ReferenceEquals(store.Config, this))
		{
			store.MarkChanged();
		}
	}

	internal void NormalizeWindowAppearance()
	{
		WindowOpacities = M3WindowAppearanceStore.NormalizeOpacities(WindowOpacities);
		WindowBlurs = M3WindowAppearanceStore.NormalizeBlurs(WindowBlurs);
	}

	internal void UpdateSpacingDefault()
	{
		if (SpacingDefaultUpdated)
		{
			return;
		}

		SpacingDefaultUpdated = true;
		if (UiPaddingScale == OldDefaultSpacing)
		{
			UiPaddingScale = 1f;
		}
	}

	public void Backup()
	{
		if (ConfigStore.Instance is not { } store)
		{
			return;
		}

		store.Flush();
		File.Copy(store.FilePath, Path.Combine(Path.GetDirectoryName(store.FilePath)!, "RotationSolver_Backup.json"), true);
		Svc.Toasts.ShowNormal("Configs backed up.");
	}

	public void Restore()
	{
		if (ConfigStore.Instance is not { } store)
		{
			return;
		}

		var directory = Path.GetDirectoryName(store.FilePath)!;
		var backupPath = Path.Combine(directory, "RotationSolver_Backup.json");
		if (!File.Exists(backupPath))
		{
			Svc.Toasts.ShowNormal("No backup configs file found.");
			return;
		}

		try
		{
			_ = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(backupPath));
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to read backup configs: {ex.Message}");
			Svc.Toasts.ShowNormal("Backed up configs could not be read.");
			return;
		}

		store.Flush();
		File.Copy(store.FilePath, Path.Combine(directory, "RotationSolver_SafetySave.json"), true);
		ConfigStore.Restore(backupPath);
		Svc.Toasts.ShowNormal("Configs restored. Closing to set.");
		DataCenter.HoldingRestore = true;
	}
}

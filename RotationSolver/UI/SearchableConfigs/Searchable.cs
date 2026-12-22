using ECommons.DalamudServices;
using ECommons.ExcelServices;
using Lumina.Excel.Sheets;
using RebornMaterial;
using RotationSolver.Commands;
using System.Collections.Concurrent;

namespace RotationSolver.UI.SearchableConfigs;

internal readonly struct JobFilter
{
	private static readonly ConcurrentDictionary<(JobFilterType Type, int Version), string> _typeDescriptionCache = [];
	private readonly JobFilterType? _filterType;

	public JobFilter(JobFilterType type)
	{
		_filterType = type;
		switch (type)
		{
			case JobFilterType.NoJob:
			JobRoles = [];
			break;

			case JobFilterType.NoHealer:
			JobRoles =
			[
				JobRole.Tank,
					JobRole.Melee,
					JobRole.RangedMagical,
					JobRole.RangedPhysical,
				];
			break;

			case JobFilterType.Healer:
			JobRoles =
			[
				JobRole.Healer,
				];
			break;

			case JobFilterType.Raise:
			JobRoles =
			[
				JobRole.Healer,
				];
			Jobs =
			[
				Job.RDM,
					Job.SMN,
				];
			break;

			case JobFilterType.Interrupt:
			JobRoles =
			[
				JobRole.Tank,
					JobRole.Melee,
					JobRole.RangedPhysical,
				];
			Jobs =
			[
				Job.BLU,
				];
			break;

			case JobFilterType.Dispel:
			JobRoles =
			[
				JobRole.Healer,
				];
			Jobs =
			[
				Job.BRD,
				];
			break;

			case JobFilterType.Tank:
			JobRoles =
			[
				JobRole.Tank,
				];
			break;

			case JobFilterType.Melee:
			JobRoles =
			[
				JobRole.Melee,
				];
			break;
		}
	}

	public JobRole[]? JobRoles { get; init; }

	public Job[]? Jobs { get; init; }

	public bool CanDraw
	{
		get
		{
			if (JobRoles == null && Jobs == null)
			{
				return true;
			}

			var hasRoles = JobRoles is { Length: > 0 };
			var hasJobs = Jobs is { Length: > 0 };
			if (!hasRoles && !hasJobs)
			{
				return false;
			}

			var role = DataCenter.CurrentRotation?.Role;
			return (hasRoles && (!role.HasValue || JobRoles!.Contains(role.Value)))
				|| (hasJobs && Jobs!.Contains(DataCenter.Job));
		}
	}

	public Job[] AllJobs
	{
		get
		{
			List<Job> jobs = [];

			if (JobRoles != null)
			{
				foreach (var role in JobRoles)
				{
					var roleJobs = JobRoleExtension.ToJobs(role);
					if (roleJobs == null)
					{
						continue;
					}

					foreach (var job in roleJobs)
					{
						if (!jobs.Contains(job))
						{
							jobs.Add(job);
						}
					}
				}
			}

			if (Jobs != null)
			{
				foreach (var job in Jobs)
				{
					if (!jobs.Contains(job))
					{
						jobs.Add(job);
					}
				}
			}

			return [.. jobs];
		}
	}

	public string Description
	{
		get
		{
			if (_filterType is { } filterType)
			{
				var jobs = AllJobs;
				return _typeDescriptionCache.GetOrAdd((filterType, Loc.Version), _ => BuildDescription(jobs));
			}

			return BuildDescription(AllJobs);
		}
	}

	private static string BuildDescription(Job[] allJobs)
	{
		var sheet = Svc.Data.GetExcelSheet<ClassJob>();
		var sb = new System.Text.StringBuilder();
		foreach (var job in allJobs)
		{
			if (sb.Length > 0)
			{
				_ = sb.Append('\n');
			}

			var name = sheet != null && sheet.TryGetRow((uint)job, out var row)
				? row.Name.ToString()
				: job.ToString();
			_ = sb.Append(name);
		}

		return string.Format(UiString.NotInJob.GetDescription(), sb.ToString());
	}
}

internal abstract class Searchable(PropertyInfo property) : ISearchable
{
	protected readonly PropertyInfo _property = property;
	private readonly UIAttribute? _ui = property.GetCustomAttribute<UIAttribute>();
	private readonly bool _isJob = property.GetCustomAttribute<JobConfigAttribute>() != null
		|| property.GetCustomAttribute<JobChoiceConfigAttribute>() != null;
	private string? _popupKey;
	private string? _searchingKeys;
	private int _searchingKeysVersion = -1;
	private string? _localizationKey;
	private string? _controlId;
	private string? _pvpFilterDescription;
	private string? _pveFilterDescription;
	private ConfigSetting? _setting;
	private bool _settingResolved;
	private Vector2 _accessoryPosition;
	private float _accessorySize;
	private bool _hasRow;
	private string? _resetId;
	private string? _overrideId;
	private (Job Job, int Version, string Name, string Text) _rowLabel;
	private (Job Job, int Version, string Text) _resetTooltip;
	private (string Owner, int Version, string Text) _overrideNote;
	private (string? Source, string Owner, string Text) _supporting;

	public const float DRAG_WIDTH = 150;

	protected static float Scale => M3.Scale;

	public CheckBoxSearch? Parent { get; set; }
	public JobFilter PvPFilter { get; set; }
	public JobFilter PvEFilter { get; set; }

	public virtual string SearchingKeys
	{
		get
		{
			if (_searchingKeys == null || _searchingKeysVersion != Loc.Version)
			{
				_searchingKeys = Name + " " + Description;
				_searchingKeysVersion = Loc.Version;
			}

			return _searchingKeys;
		}
	}

	public virtual string Name => _ui == null ? string.Empty : Loc.Get(LocalizationKey + ".Name", _ui.Name);
	public virtual string Description => string.IsNullOrEmpty(_ui?.Description) ? string.Empty : Loc.Get(LocalizationKey + ".Description", _ui.Description);

	private string LocalizationKey => _localizationKey ??= _property.DeclaringType == null
		? _property.Name
		: $"{Loc.TypeKey(_property.DeclaringType)}.{_property.Name}";

	public virtual string Filter => _ui?.Filter ?? string.Empty;

	public virtual string Command
	{
		get
		{
			var result = Service.COMMAND + " " + OtherCommandType.Settings.ToString() + " " + _property.Name;
			var extra = RSCommands.FormatSettingValue(_property.GetValue(Service.ConfigDefault));
			if (!string.IsNullOrEmpty(extra))
			{
				result += " " + extra;
			}

			return result;
		}
	}

	public virtual string ID => _property.Name;
	protected bool IsJob => _isJob;
	protected string PopupKey => _popupKey ??= $"Rotation Solver RightClicking##{ID}_{GetHashCode()}";
	protected string ControlId => _controlId ??= $"##Config_{ID}{GetHashCode()}";

	internal static Func<Configs, T>? CreateGetter<T>(PropertyInfo property)
	{
		var getter = property.GetMethod;
		return getter != null && typeof(Configs).IsAssignableFrom(property.DeclaringType) && property.PropertyType == typeof(T)
			? getter.CreateDelegate<Func<Configs, T>>()
			: null;
	}

	internal static Action<Configs, T>? CreateSetter<T>(PropertyInfo property)
	{
		var setter = property.SetMethod;
		return setter != null && typeof(Configs).IsAssignableFrom(property.DeclaringType) && property.PropertyType == typeof(T)
			? setter.CreateDelegate<Action<Configs, T>>()
			: null;
	}

	protected ConfigSetting? Setting
	{
		get
		{
			if (!_settingResolved)
			{
				_settingResolved = ConfigSchema.IsBuilt;
				_setting = ConfigSchema.ForProperty(_property.Name);
			}
			return _setting;
		}
	}

	private static float GutterSize => 22f * Scale;


	protected string? OverrideOwner => Setting is { } setting && ConfigStore.Instance is { } store ? store.OverrideOwner(setting) : null;

	protected Vector4? LabelColor => OverrideOwner != null ? M3.Scheme.Tertiary : null;

	protected string RowLabel
	{
		get
		{
			var name = Name;
			if (!IsJob)
			{
				return name;
			}

			var job = ConfigScope.Current;
			var cached = _rowLabel;
			if (cached.Job != job || cached.Version != Loc.Version || !ReferenceEquals(cached.Name, name))
			{
				_rowLabel = cached = (job, Loc.Version, name, $"{name} · {job}");
			}
			return cached.Text;
		}
	}

	protected string? SupportingText
	{
		get
		{
			var text = Service.Config.UiInlineDescriptions && !string.IsNullOrEmpty(Description) ? Description : null;
			if (OverrideOwner is not { } owner)
			{
				return text;
			}

			var cached = _supporting;
			if (!ReferenceEquals(cached.Source, text) || !ReferenceEquals(cached.Owner, owner))
			{
				var note = OverrideNote(owner);
				_supporting = cached = (text, owner, text == null ? note : $"{note}\n{text}");
			}
			return cached.Text;
		}
	}

	private string OverrideNote(string owner)
	{
		if (!ReferenceEquals(_overrideNote.Owner, owner) || _overrideNote.Version != Loc.Version)
		{
			_overrideNote = (owner, Loc.Version, string.Format(UiString.ConfigRow_Override.GetDescription(), owner));
		}
		return _overrideNote.Text;
	}

	protected void OnUserChanged()
	{
		if (Setting is { } setting && ConfigStore.Instance is { } store)
		{
			store.UserChanged(setting, ImGui.IsAnyItemActive());
		}
	}

	protected void RecordRow(in M3RowInfo row)
	{
		_accessoryPosition = row.AccessoryPosition;
		_accessorySize = row.AccessorySize;
		_hasRow = row.AccessorySize > 0f;
	}

	private void DrawGutter()
	{
		if (!_hasRow || Setting is not { } setting || ConfigStore.Instance is not { } store)
		{
			return;
		}

		var owner = store.OverrideOwner(setting);
		if (owner == null && !store.IsStored(setting))
		{
			return;
		}

		var end = ImGui.GetCursorScreenPos();
		var size = _accessorySize;
		ImGui.SetCursorScreenPos(_accessoryPosition);
		if (owner != null)
		{
			_ = M3Widgets.IconButton(_overrideId ??= $"##override_{ID}{GetHashCode()}", FontAwesomeIcon.Plug, OverrideNote(owner), tint: M3.Scheme.Tertiary, diameter: size);
		}
		else if (M3Widgets.IconButton(_resetId ??= $"##reset_{ID}{GetHashCode()}", FontAwesomeIcon.Undo, ResetTooltip(setting), tint: M3.Scheme.Primary, diameter: size))
		{
			var previous = setting.Get(store.Config);
			var job = ConfigScope.Current;
			store.Reset(setting);
			M3Snackbar.Show(string.Format(UiString.ConfigRow_ResetDone.GetDescription(), Name), UiString.ConfigRow_Undo.GetDescription(), () =>
			{
				if (ConfigStore.Instance is { } current && (!setting.Scoped || ConfigScope.Current == job))
				{
					_ = current.Set(setting, previous);
				}
			});
		}
		ImGui.SetCursorScreenPos(end);
	}

	private string ResetTooltip(ConfigSetting setting)
	{
		var job = setting.Scoped ? ConfigScope.Current : default;
		if (_resetTooltip.Text == null || _resetTooltip.Job != job || _resetTooltip.Version != Loc.Version)
		{
			_resetTooltip = (job, Loc.Version, setting.Scoped
				? string.Format(UiString.ConfigRow_ResetJobTooltip.GetDescription(), job, setting.DefaultText)
				: string.Format(UiString.ConfigRow_ResetTooltip.GetDescription(), setting.DefaultText));
		}
		return _resetTooltip.Text;
	}

	protected FontAwesomeIcon RowIcon => IsJob ? FontAwesomeIcon.UserCog : FontAwesomeIcon.None;

	public virtual void Draw()
	{
		var isPvp = DataCenter.IsPvP;
		var filter = isPvp ? PvPFilter : PvEFilter;

		if (!filter.CanDraw)
		{
			if (filter.AllJobs.Length == 0)
			{
				return;
			}

			DrawUnavailable(filter, isPvp);
			return;
		}

		_hasRow = false;
		M3SettingRow.ReserveNext(GutterSize);
		DrawMain();
		M3SettingRow.ReserveNext(0f);
		DrawGutter();
		PreparePopup();
	}

	protected abstract void DrawMain();

	protected virtual void PreparePopup()
	{
		if (!ImGui.IsPopupOpen(PopupKey))
		{
			return;
		}

		if (Setting is { Scoped: true } setting)
		{
			ImGuiHelper.DrawHotKeysPopup(PopupKey, Command, ("Reset to Default Value.", ResetToDefault, []),
				(UiString.ConfigRow_ResetAllJobs.GetDescription(), () => ConfigStore.Instance?.Reset(setting, true), []));
		}
		else
		{
			ImGuiHelper.PrepareGroup(PopupKey, Command, ResetToDefault);
		}
	}

	private void DrawUnavailable(JobFilter filter, bool isPvp)
	{
		var row = M3SettingRow.Begin(Name, null, Vector2.Zero,
			leadingIcon: FontAwesomeIcon.Ban, disabled: true, strikeThrough: true);

		if (row.Hovered)
		{
			var desc = isPvp
				? (_pvpFilterDescription ??= filter.Description)
				: (_pveFilterDescription ??= filter.Description);
			ImguiTooltips.ShowTooltip(desc);
		}

		M3SettingRow.End(row);
	}

	protected void RowTooltip(in M3RowInfo row, string hint)
	{
		var description = Description;
		if (!row.Hovered || string.IsNullOrEmpty(description) || SupportingText != null)
		{
			return;
		}

		ImguiTooltips.ShowTooltip(() =>
		{
			ImGui.BulletText(description);
			ImGui.Separator();
			ImGui.TextDisabled(hint);
		});
	}

	protected void RowInteractions(in M3RowInfo row)
	{
		RecordRow(row);
		RowTooltip(row, "Right-click for the matching chat command.");
		ImGuiHelper.ReactPopupAt(row.Hovered, PopupKey, false);
	}

	protected void ShowTooltip(bool showHand = true)
	{
		var description = Description;
		if (!string.IsNullOrEmpty(description))
		{
			ImguiTooltips.ShowTooltip(() =>
			{
				ImGui.BulletText(description);
				ImGui.Separator();
			});
		}

		ImGuiHelper.ReactPopup(PopupKey, showHand);
	}

	public virtual void ResetToDefault()
	{
		if (Setting is { } setting && ConfigStore.Instance is { } store)
		{
			store.Reset(setting);
			return;
		}

		var v = _property.GetValue(Service.ConfigDefault);
		if (v != null)
		{
			_property.SetValue(Service.Config, v);
		}
	}
}

internal abstract class UnitSearchable(PropertyInfo property) : Searchable(property)
{
	public ConfigUnitType Unit { get; } = property.GetCustomAttribute<RangeAttribute>()?.UnitType ?? ConfigUnitType.None;

	public float Step { get; } = property.GetCustomAttribute<RangeAttribute>()?.Step ?? 0f;

	public override string Description
	{
		get
		{
			var baseDesc = base.Description;
			return string.IsNullOrEmpty(baseDesc) ? Unit.ToString() : $"{baseDesc}\n{Unit}";
		}
	}

	protected float SliderScale => Unit == ConfigUnitType.Percent ? 100f : 1f;

	protected string SliderFormat => (Unit == ConfigUnitType.Percent ? "%.1f" : "%.2f") + Unit.ToSymbol().Replace("%", "%%");

	protected string Format(float value)
	{
		return Unit == ConfigUnitType.Percent
			? $"{(value * 100f).ToString(Step >= 0.01f ? "F0" : "F1")}{Unit.ToSymbol()}"
			: $"{value:F2}{Unit.ToSymbol()}";
	}
}

using Dalamud.Interface.ImGuiNotification;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.Logging;
using Newtonsoft.Json.Linq;

namespace RotationSolver.Configuration;

internal sealed class ConfigStore
{
	public const int FormatVersion = 1;
	public const long SaveDelayMs = 250;
	public const long MaxSaveDelayMs = 2000;
	public const string CommandOwner = "command";
	public const string LegacyIpcOwner = "RotationSolverReborn.Settings";
	private const string JobScopePrefix = "job:";

	private static readonly List<string> Problems = [];
	private static volatile int _problemCount;

	private readonly ConfigFileWriter _writer;
	private readonly bool[] _stored;
	private readonly string?[] _last;
	private readonly Dictionary<Job, string>[] _scopeLast;
	private readonly Dictionary<ConfigSetting, OverrideState> _overrides = [];
	private readonly Dictionary<ConfigNodeInfo, SortedDictionary<string, string>> _unknownValues = [];
	private readonly Dictionary<ConfigNodeInfo, SortedDictionary<string, string>> _nodeExtras = [];
	private readonly Dictionary<ConfigNodeInfo, SortedDictionary<string, SortedDictionary<string, string>>> _unknownScopes = [];
	private readonly Dictionary<ConfigNodeInfo, string> _newerNodes = [];
	private readonly SortedDictionary<string, string> _unknownNodes = new(StringComparer.Ordinal);
	private readonly HashSet<Job> _touchedJobs = [];
	private readonly List<ConfigSetting> _held = [];
	private readonly Queue<string> _pendingRaises = [];
	private string _profiles = "{}";
	private bool _readOnly;
	private volatile bool _dirty;
	private volatile bool _hasHeld;
	private bool _raising;
	private long _firstChange;
	private long _lastChange;

	private ConfigStore(string path, Configs config)
	{
		_writer = new ConfigFileWriter(path);
		Config = config;
		var count = ConfigSchema.Settings.Count;
		_stored = new bool[count];
		_last = new string?[count];
		_scopeLast = new Dictionary<Job, string>[count];
		for (var i = 0; i < count; ++i)
		{
			_scopeLast[i] = [];
		}
	}

	public static ConfigStore? Instance { get; private set; }

	public Configs Config { get; private set; }

	public string FilePath => _writer.Path;

	public static event Action<string>? Changed;

	public static void Report(string problem)
	{
		PluginLog.Warning($"[Config] {problem}");
		lock (Problems)
		{
			Problems.Add(problem);
			_problemCount = Problems.Count;
		}
	}

	public static ConfigStore Load(FileInfo file)
	{
		ConfigSchema.Build();
		if (ConfigFiles.RecoverFromDowngrade(file.FullName, static text => JObject.Parse(text).ContainsKey("Format")) is { } downgraded)
		{
			Report($"An older version of Rotation Solver Reborn replaced the settings file. The settings this version saved last were restored, and the older file was kept as {Path.GetFileName(downgraded)}.");
		}

		var store = LoadFrom(file.FullName, [file.FullName, ConfigFiles.BackupPath(file.FullName)]);
		if (store._dirty || !File.Exists(file.FullName))
		{
			store._firstChange = store._lastChange = Environment.TickCount64;
			store._dirty = true;
		}
		Instance = store;
		Service.Config = store.Config;
		return store;
	}

	public static void Restore(string source)
	{
		if (Instance is not { } current)
		{
			return;
		}

		var store = LoadFrom(current.FilePath, [source]);
		Instance = store;
		Service.Config = store.Config;
		store.MarkChanged();
		store.Flush();
		foreach (var setting in ConfigSchema.Settings)
		{
			store.Raise(setting.Path);
		}
	}

	private static ConfigStore LoadFrom(string path, string[] candidates)
	{
		foreach (var candidate in candidates)
		{
			if (!File.Exists(candidate))
			{
				continue;
			}

			string text;
			JObject root;
			try
			{
				text = File.ReadAllText(candidate);
				root = JObject.Parse(text);
			}
			catch (Exception e)
			{
				PluginLog.Error($"[Config] Could not read {candidate}:\n{e}");
				if (candidate == path)
				{
					var kept = ConfigFiles.Quarantine(candidate);
					Report($"The settings file could not be read and was kept as {Path.GetFileName(kept ?? candidate)}.");
				}
				continue;
			}

			if (candidate == ConfigFiles.BackupPath(path))
			{
				Report($"Settings were restored from {Path.GetFileName(candidate)}.");
			}

			var store = new ConfigStore(path, new Configs());
			if (root.ContainsKey("Format"))
			{
				store.LoadStandard(root, candidate);
				store._dirty |= candidate != path;
				return store;
			}

			if (store.ImportLegacy(text, candidate))
			{
				return store;
			}
		}

		if (candidates.Length > 1 && (File.Exists(path) || File.Exists(ConfigFiles.BackupPath(path))))
		{
			Report("No readable settings were found, so every setting is back to its default.");
		}

		var fresh = new ConfigStore(path, new Configs());
		fresh._dirty = true;
		return fresh;
	}

	private bool ImportLegacy(string text, string source)
	{
		Configs? legacy;
		try
		{
			legacy = JsonConvert.DeserializeObject<Configs>(text);
		}
		catch (Exception e)
		{
			PluginLog.Error($"[Config] Could not import the old settings file {source}:\n{e}");
			legacy = null;
		}

		if (legacy == null)
		{
			var kept = ConfigFiles.Quarantine(source);
			Report($"The old settings file could not be read and was kept as {Path.GetFileName(kept ?? source)}.");
			return false;
		}

		ConfigFiles.KeepPreStandardCopy(source);
		if (legacy.Version != Configs.CurrentVersion)
		{
			Report($"The old settings file is from an unsupported version ({legacy.Version}), so every setting is back to its default. It was kept as {Path.GetFileName(ConfigFiles.PreStandardPath(source))}.");
			legacy = new Configs();
		}

		Config = legacy;
		legacy.UpdateSpacingDefault();
		legacy.NormalizeWindowAppearance();
		foreach (var setting in ConfigSchema.Settings)
		{
			if (!setting.Scoped)
			{
				var value = ConfigValues.Validate(setting, setting.Get(legacy), out _);
				setting.Set(legacy, value);
				var json = ConfigValues.ToJson(value);
				_stored[setting.Index] = json != setting.DefaultJson;
				_last[setting.Index] = _stored[setting.Index] ? json : null;
				continue;
			}

			foreach (var job in new List<Job>(setting.ScopeKeys(legacy)))
			{
				if (!setting.TryGetScope(legacy, job, out var scoped))
				{
					continue;
				}

				var value = setting.Kind == ConfigSettingKind.Job ? ConfigValues.Validate(setting, scoped, out _) : scoped;
				var json = ConfigValues.ToJson(value);
				if (json == setting.DefaultJson)
				{
					setting.RemoveScope(legacy, job);
					continue;
				}

				setting.SetScope(legacy, job, value);
				_scopeLast[setting.Index][job] = json;
			}
		}

		_dirty = true;
		PluginLog.Information($"[Config] Imported the old settings file; a copy was kept as {Path.GetFileName(ConfigFiles.PreStandardPath(source))}.");
		return true;
	}

	private void LoadStandard(JObject root, string source)
	{
		var format = root["Format"]?.Type == JTokenType.Integer ? root.Value<int>("Format") : 0;
		if (format > FormatVersion)
		{
			_readOnly = true;
			Report("The settings file comes from a newer version of Rotation Solver Reborn, so settings won't be saved this session.");
		}

		foreach (var property in root.Properties())
		{
			if (property.Name is "Format" or "Nodes")
			{
				continue;
			}
			if (property.Name == "Profiles")
			{
				_profiles = ConfigValues.Compact(property.Value);
			}
			else
			{
				_unknownNodes["\u0000" + property.Name] = ConfigValues.Compact(property.Value);
			}
		}

		var keptCopy = false;
		if (root["Nodes"] is JObject nodes)
		{
			foreach (var property in nodes.Properties())
			{
				var node = ConfigSchema.FindNode(property.Name);
				if (node == null)
				{
					_unknownNodes[property.Name] = ConfigValues.Compact(property.Value);
					continue;
				}

				try
				{
					LoadNode(node, property.Value);
				}
				catch (Exception e)
				{
					PluginLog.Error($"[Config] Could not load the settings node {node.Key}:\n{e}");
					ResetNodeState(node);
					var kept = keptCopy ? null : ConfigFiles.Quarantine(source, true);
					Report(keptCopy || kept == null
						? $"The '{node.Key}' settings could not be read and are back to their defaults."
						: $"The '{node.Key}' settings could not be read and are back to their defaults. The file was kept as {Path.GetFileName(kept)}.");
					keptCopy = true;
				}
			}
		}

		Config.UpdateSpacingDefault();
		Config.NormalizeWindowAppearance();
	}

	private void LoadNode(ConfigNodeInfo node, JToken token)
	{
		if (token is not JObject obj)
		{
			throw new InvalidDataException("The node is not an object.");
		}

		var version = obj["Version"]?.Type == JTokenType.Integer ? obj.Value<int>("Version") : 1;
		var values = obj["Values"] as JObject ?? [];
		var scopes = obj["Scopes"] as JObject ?? [];
		foreach (var property in obj.Properties())
		{
			if (property.Name is not ("Version" or "Values" or "Scopes"))
			{
				Extras(node)[property.Name] = ConfigValues.Compact(property.Value);
			}
		}

		if (version > node.Version)
		{
			_newerNodes[node] = ConfigValues.Compact(obj);
			Report($"The '{node.Key}' settings come from a newer version of Rotation Solver Reborn and won't be saved this session.");
		}
		else if (version < node.Version)
		{
			var migrated = new JObject { ["Values"] = values.DeepClone(), ["Scopes"] = scopes.DeepClone() };
			for (var step = Math.Max(version, 1); step < node.Version; ++step)
			{
				migrated = node.Migrations[step - 1](migrated) ?? throw new InvalidDataException($"Migration step {step} returned nothing.");
			}
			values = migrated["Values"] as JObject ?? [];
			scopes = migrated["Scopes"] as JObject ?? [];
		}

		foreach (var property in values.Properties())
		{
			var setting = node.Find(property.Name);
			if (setting == null)
			{
				setting = node.FindFormer(property.Name);
				if (setting != null && values[setting.Key] != null)
				{
					continue;
				}
			}

			if (setting == null || setting.Scoped)
			{
				Unknown(node)[property.Name] = ConfigValues.Compact(property.Value);
				continue;
			}

			if (Read(setting, property.Value) is var (ok, value) && ok)
			{
				setting.Set(Config, value);
				_stored[setting.Index] = true;
				_last[setting.Index] = ConfigValues.ToJson(value);
			}
		}

		foreach (var scope in scopes.Properties())
		{
			if (scope.Value is not JObject scopeValues || !scope.Name.StartsWith(JobScopePrefix, StringComparison.Ordinal)
				|| !Enum.TryParse<Job>(scope.Name[JobScopePrefix.Length..], out var job))
			{
				UnknownScope(node, scope.Name)["\u0000"] = ConfigValues.Compact(scope.Value);
				continue;
			}

			foreach (var property in scopeValues.Properties())
			{
				var setting = node.Find(property.Name) ?? node.FindFormer(property.Name);
				if (setting is not { Scoped: true })
				{
					UnknownScope(node, scope.Name)[property.Name] = ConfigValues.Compact(property.Value);
					continue;
				}

				if (Read(setting, property.Value) is var (ok, value) && ok)
				{
					setting.SetScope(Config, job, value);
					_scopeLast[setting.Index][job] = ConfigValues.ToJson(value);
				}
			}
		}
	}

	private static (bool Ok, object? Value) Read(ConfigSetting setting, JToken token)
	{
		object? parsed;
		try
		{
			parsed = ConfigValues.FromToken(token, setting.ValueType);
		}
		catch (Exception e)
		{
			PluginLog.Warning($"[Config] {setting.Path} has an unreadable value and uses its default: {e.Message}");
			return (false, null);
		}

		if (setting.Kind == ConfigSettingKind.JobChoice)
		{
			return (parsed != null, parsed);
		}

		var validated = ConfigValues.Validate(setting, parsed, out var valid);
		if (!valid)
		{
			PluginLog.Warning($"[Config] {setting.Path} has an invalid value and uses its default.");
		}
		return (valid, validated);
	}

	private SortedDictionary<string, string> Unknown(ConfigNodeInfo node)
		=> _unknownValues.TryGetValue(node, out var map) ? map : _unknownValues[node] = new(StringComparer.Ordinal);

	private SortedDictionary<string, string> Extras(ConfigNodeInfo node)
		=> _nodeExtras.TryGetValue(node, out var map) ? map : _nodeExtras[node] = new(StringComparer.Ordinal);

	private SortedDictionary<string, string> UnknownScope(ConfigNodeInfo node, string scope)
	{
		if (!_unknownScopes.TryGetValue(node, out var scopes))
		{
			_unknownScopes[node] = scopes = new(StringComparer.Ordinal);
		}
		if (!scopes.TryGetValue(scope, out var values))
		{
			scopes[scope] = values = new(StringComparer.Ordinal);
		}
		return values;
	}

	private void ResetNodeState(ConfigNodeInfo node)
	{
		foreach (var setting in node.Settings)
		{
			ResetSettingState(setting, true);
		}
		_unknownValues.Remove(node);
		_nodeExtras.Remove(node);
		_unknownScopes.Remove(node);
		_newerNodes.Remove(node);
	}

	private void ResetSettingState(ConfigSetting setting, bool allScopes)
	{
		_overrides.Remove(setting);
		if (!setting.Scoped)
		{
			setting.Set(Config, setting.CreateDefault());
			_stored[setting.Index] = false;
			_last[setting.Index] = null;
			return;
		}

		setting.EndOverride(Config, null);
		if (allScopes)
		{
			foreach (var job in new List<Job>(setting.ScopeKeys(Config)))
			{
				setting.RemoveScope(Config, job);
			}
			_scopeLast[setting.Index].Clear();
		}
		else
		{
			setting.RemoveScope(Config, ConfigScope.Current);
			_scopeLast[setting.Index].Remove(ConfigScope.Current);
		}
	}

	public bool IsStored(ConfigSetting setting)
		=> setting.Scoped ? _scopeLast[setting.Index].ContainsKey(ConfigScope.Current) : _stored[setting.Index];

	public int StoredScopeCount(ConfigSetting setting) => _scopeLast[setting.Index].Count;

	public string? OverrideOwner(ConfigSetting setting)
		=> _overrides.Count > 0 && _overrides.TryGetValue(setting, out var state) && state.Entries.Count > 0 ? state.Entries[^1].Owner : null;

	public void MarkChanged()
	{
		var now = Environment.TickCount64;
		lock (_touchedJobs)
		{
			_touchedJobs.Add(ConfigScope.Current);
			if (!_dirty)
			{
				_firstChange = now;
				_dirty = true;
			}
			_lastChange = now;
		}
	}

	public void UserChanged(ConfigSetting setting, bool held)
	{
		if (held)
		{
			if (!_held.Contains(setting))
			{
				_held.Add(setting);
			}
			_hasHeld = true;
			return;
		}
		Commit(setting);
	}

	private void Commit(ConfigSetting setting)
	{
		_overrides.Remove(setting);
		var current = setting.Get(Config);
		var value = setting.Kind == ConfigSettingKind.JobChoice ? current : ConfigValues.Validate(setting, current, out _);
		if (!ReferenceEquals(value, current) && !Equals(value, current))
		{
			setting.Set(Config, value);
		}
		Remember(setting, value);
		MarkChanged();
		Raise(setting.Path);
	}

	private void Remember(ConfigSetting setting, object? value)
	{
		var json = ConfigValues.ToJson(value);
		if (setting.Scoped)
		{
			_scopeLast[setting.Index][ConfigScope.Current] = json;
		}
		else
		{
			_stored[setting.Index] = true;
			_last[setting.Index] = json;
		}
	}

	public bool Set(ConfigSetting setting, object? value)
	{
		var validated = setting.Kind == ConfigSettingKind.JobChoice ? value : ConfigValues.Validate(setting, value, out var valid) is var v && valid ? v : null;
		if (validated == null && !setting.AllowsNull)
		{
			return false;
		}

		_overrides.Remove(setting);
		setting.EndOverride(Config, setting.Get(Config));
		setting.Set(Config, validated);
		Remember(setting, validated);
		MarkChanged();
		Raise(setting.Path);
		return true;
	}

	public void Reset(ConfigSetting setting, bool allScopes = false)
	{
		ResetSettingState(setting, allScopes);
		MarkChanged();
		Raise(setting.Path);
	}

	public void ResetNode(ConfigNodeInfo node)
	{
		foreach (var setting in node.Settings)
		{
			Reset(setting, true);
		}
	}

	public void ResetAll()
	{
		foreach (var node in ConfigSchema.Nodes)
		{
			ResetNodeState(node);
		}
		Config = new Configs();
		Service.Config = Config;
		_overrides.Clear();
		MarkChanged();
		foreach (var setting in ConfigSchema.Settings)
		{
			Raise(setting.Path);
		}
	}

	public bool SetTemporary(string owner, ConfigSetting setting, object? value)
	{
		if (string.IsNullOrWhiteSpace(owner) || !setting.SupportsOverride)
		{
			return false;
		}

		var validated = ConfigValues.Validate(setting, value, out var valid);
		if (!valid)
		{
			return false;
		}

		if (_dirty)
		{
			DetectChanges(false);
		}

		if (!_overrides.TryGetValue(setting, out var state))
		{
			state = new OverrideState(setting.Scoped ? null : setting.Get(Config));
			_overrides[setting] = state;
		}

		state.Entries.RemoveAll(e => e.Owner.Equals(owner, StringComparison.OrdinalIgnoreCase));
		state.Entries.Add((owner, validated, ConfigValues.ToJson(validated)));
		setting.ApplyOverride(Config, validated);
		Raise(setting.Path);
		return true;
	}

	public int ClearTemporary(string owner)
	{
		if (_overrides.Count == 0)
		{
			return 0;
		}

		var cleared = 0;
		foreach (var (setting, state) in new List<KeyValuePair<ConfigSetting, OverrideState>>(_overrides))
		{
			var top = state.Entries[^1];
			if (state.Entries.RemoveAll(e => e.Owner.Equals(owner, StringComparison.OrdinalIgnoreCase)) == 0)
			{
				continue;
			}

			++cleared;
			if (!StillOverridden(setting, top.Json))
			{
				_overrides.Remove(setting);
				continue;
			}

			if (state.Entries.Count > 0)
			{
				setting.ApplyOverride(Config, state.Entries[^1].Value);
			}
			else
			{
				_overrides.Remove(setting);
				setting.EndOverride(Config, state.UserValue);
			}
			Raise(setting.Path);
		}
		return cleared;
	}

	private bool StillOverridden(ConfigSetting setting, string json)
		=> setting.Scoped ? setting.OverrideHeld(Config) : ConfigValues.ToJson(setting.Get(Config)) == json;

	public void Update(bool uiItemActive)
	{
		if (_problemCount > 0)
		{
			ShowProblems();
		}

		if (!_dirty && !_hasHeld || uiItemActive)
		{
			return;
		}

		if (_hasHeld)
		{
			_hasHeld = false;
			var held = _held.ToArray();
			_held.Clear();
			foreach (var setting in held)
			{
				Commit(setting);
			}
		}

		var now = Environment.TickCount64;
		if (_dirty && (now - _lastChange >= SaveDelayMs || now - _firstChange >= MaxSaveDelayMs))
		{
			Save(false);
		}
	}

	public void Flush() => Flush(true);

	private void Flush(bool notify)
	{
		Save(true, notify);
		_writer.WaitIdle(TimeSpan.FromSeconds(5));
	}

	public void Dispose()
	{
		try
		{
			Flush(false);
		}
		finally
		{
			if (Instance == this)
			{
				Instance = null;
			}
		}
	}

	private void Save(bool full, bool notify = true)
	{
		_dirty = false;
		DetectChanges(full, notify);
		if (!_readOnly)
		{
			_writer.Enqueue(Serialize());
		}
	}

	private void DetectChanges(bool allJobs, bool notify = true)
	{
		Job? current = notify ? ConfigScope.Current : null;
		Job[] jobs = [];
		lock (_touchedJobs)
		{
			if (!allJobs && current is { } active)
			{
				_touchedJobs.Add(active);
				jobs = [.. _touchedJobs];
			}
			_touchedJobs.Clear();
		}

		foreach (var setting in ConfigSchema.Settings)
		{
			if (!setting.Scoped)
			{
				var json = ConfigValues.ToJson(setting.Get(Config));
				if (_overrides.TryGetValue(setting, out var state))
				{
					if (json == state.Entries[^1].Json)
					{
						continue;
					}
					_overrides.Remove(setting);
				}

				if (json == (_last[setting.Index] ?? setting.DefaultJson))
				{
					continue;
				}

				_stored[setting.Index] = true;
				_last[setting.Index] = json;
				if (notify)
				{
					Raise(setting.Path);
				}
				continue;
			}

			if (_overrides.Count > 0 && _overrides.ContainsKey(setting) && !setting.OverrideHeld(Config))
			{
				_overrides.Remove(setting);
			}

			var last = _scopeLast[setting.Index];
			if (allJobs)
			{
				foreach (var job in new List<Job>(setting.ScopeKeys(Config)))
				{
					DetectScope(setting, last, job, current);
				}
				continue;
			}

			foreach (var job in jobs)
			{
				DetectScope(setting, last, job, current);
			}
		}
	}

	private void DetectScope(ConfigSetting setting, Dictionary<Job, string> last, Job job, Job? current)
	{
		if (!setting.TryGetScope(Config, job, out var value))
		{
			if (last.Remove(job) && job == current)
			{
				Raise(setting.Path);
			}
			return;
		}

		var json = ConfigValues.ToJson(value);
		var previous = last.GetValueOrDefault(job);
		if (json == (previous ?? setting.DefaultJson))
		{
			return;
		}

		last[job] = json;
		if (job == current)
		{
			Raise(setting.Path);
		}
	}

	private string Serialize()
	{
		var writer = new ConfigTextWriter();
		writer.BeginObject();
		writer.Property("Format", FormatVersion.ToString(System.Globalization.CultureInfo.InvariantCulture));
		writer.Name("Nodes");
		writer.BeginObject();
		var nodes = new SortedDictionary<string, Action>(StringComparer.Ordinal);
		foreach (var node in ConfigSchema.Nodes)
		{
			var n = node;
			nodes[node.Key] = () => WriteNode(writer, n);
		}
		foreach (var (key, raw) in _unknownNodes)
		{
			if (key[0] != '\u0000')
			{
				var r = raw;
				nodes[key] = () => writer.Raw(r);
			}
		}
		foreach (var (key, write) in nodes)
		{
			writer.Name(key);
			write();
		}
		writer.EndObject();
		writer.Property("Profiles", _profiles);
		foreach (var (key, raw) in _unknownNodes)
		{
			if (key[0] == '\u0000')
			{
				writer.Property(key[1..], raw);
			}
		}
		writer.EndObject();
		return writer.ToText();
	}

	private void WriteNode(ConfigTextWriter writer, ConfigNodeInfo node)
	{
		if (_newerNodes.TryGetValue(node, out var newer))
		{
			writer.Raw(newer);
			return;
		}

		writer.BeginObject();
		writer.Property("Version", node.Version.ToString(System.Globalization.CultureInfo.InvariantCulture));
		var values = new SortedDictionary<string, string>(StringComparer.Ordinal);
		var scopes = new SortedDictionary<string, SortedDictionary<string, string>>(StringComparer.Ordinal);
		foreach (var setting in node.Settings)
		{
			if (!setting.Scoped)
			{
				if (_stored[setting.Index])
				{
					values[setting.Key] = _last[setting.Index] ?? setting.DefaultJson;
				}
				continue;
			}

			foreach (var (job, json) in _scopeLast[setting.Index])
			{
				var key = JobScopePrefix + job;
				if (!scopes.TryGetValue(key, out var scope))
				{
					scopes[key] = scope = new(StringComparer.Ordinal);
				}
				scope[setting.Key] = json;
			}
		}

		if (_unknownValues.TryGetValue(node, out var unknown))
		{
			foreach (var (key, raw) in unknown)
			{
				values.TryAdd(key, raw);
			}
		}

		if (_unknownScopes.TryGetValue(node, out var unknownScopes))
		{
			foreach (var (scopeKey, entries) in unknownScopes)
			{
				if (!scopes.TryGetValue(scopeKey, out var scope))
				{
					scopes[scopeKey] = scope = new(StringComparer.Ordinal);
				}
				foreach (var (key, raw) in entries)
				{
					scope.TryAdd(key, raw);
				}
			}
		}

		writer.Name("Values");
		writer.Map(values);
		if (scopes.Count > 0)
		{
			writer.Name("Scopes");
			writer.BeginObject();
			foreach (var (scopeKey, scope) in scopes)
			{
				writer.Name(scopeKey);
				if (scope.Count == 1 && scope.TryGetValue("\u0000", out var whole))
				{
					writer.Raw(whole);
					continue;
				}
				writer.Map(scope);
			}
			writer.EndObject();
		}

		if (_nodeExtras.TryGetValue(node, out var extras))
		{
			foreach (var (key, raw) in extras)
			{
				writer.Property(key, raw);
			}
		}
		writer.EndObject();
	}

	private void Raise(string path)
	{
		_pendingRaises.Enqueue(path);
		if (_raising)
		{
			return;
		}

		_raising = true;
		try
		{
			while (_pendingRaises.TryDequeue(out var next))
			{
				try
				{
					Changed?.Invoke(next);
				}
				catch (Exception e)
				{
					PluginLog.Error($"[Config] Reacting to a change of {next} failed:\n{e}");
				}
			}
		}
		finally
		{
			_raising = false;
		}
	}

	private static void ShowProblems()
	{
		string[] problems;
		lock (Problems)
		{
			problems = [.. Problems];
			Problems.Clear();
			_problemCount = 0;
		}

		Svc.NotificationManager.AddNotification(new Notification
		{
			Title = "Rotation Solver Reborn settings",
			Content = string.Join("\n", problems),
			MinimizedText = "Some settings could not be loaded.",
			Type = NotificationType.Warning,
			InitialDuration = TimeSpan.FromSeconds(30),
		});
	}

	private sealed class OverrideState(object? userValue)
	{
		public object? UserValue { get; } = userValue;
		public List<(string Owner, object? Value, string Json)> Entries { get; } = [];
	}
}

internal sealed class ConfigTextWriter
{
	private readonly System.Text.StringBuilder _text = new(64 * 1024);
	private readonly Stack<bool> _first = new();
	private bool _afterName;

	public void BeginObject()
	{
		Separate();
		_text.Append('{');
		_first.Push(true);
	}

	public void EndObject()
	{
		var empty = _first.Pop();
		if (!empty)
		{
			NewLine();
		}
		_text.Append('}');
	}

	public void Name(string name)
	{
		Separate();
		_text.Append(JsonConvert.ToString(name)).Append(": ");
		_afterName = true;
	}

	public void Raw(string json)
	{
		Separate();
		_text.Append(json);
	}

	public void Property(string name, string json)
	{
		Name(name);
		Raw(json);
	}

	public void Map(SortedDictionary<string, string> values)
	{
		BeginObject();
		foreach (var (key, json) in values)
		{
			Property(key, json);
		}
		EndObject();
	}

	public string ToText() => _text.Append('\n').ToString();

	private void Separate()
	{
		if (_afterName)
		{
			_afterName = false;
			return;
		}
		if (_first.Count == 0)
		{
			return;
		}
		if (!_first.Peek())
		{
			_text.Append(',');
		}
		else
		{
			_first.Pop();
			_first.Push(false);
		}
		NewLine();
	}

	private void NewLine() => _text.Append('\n').Append(' ', _first.Count * 2);
}

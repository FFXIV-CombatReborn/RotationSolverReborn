using ECommons.ExcelServices;
using System.Collections.Concurrent;

namespace RotationSolver.Configuration;

internal enum ConfigSettingKind : byte
{
	Property,
	Condition,
	Job,
	JobChoice,
}

internal sealed class ConfigNodeInfo(string key, int version, string[] retired)
{
	private readonly Dictionary<string, ConfigSetting> _byKey = new(StringComparer.Ordinal);
	private readonly Dictionary<string, ConfigSetting> _byFormerKey = new(StringComparer.Ordinal);
	private readonly List<ConfigSetting> _settings = [];

	public string Key { get; } = key;
	public int Version { get; } = version;
	public HashSet<string> Retired { get; } = new(retired, StringComparer.Ordinal);
	public IReadOnlyList<ConfigSetting> Settings => _settings;
	public IReadOnlyList<Func<Newtonsoft.Json.Linq.JObject, Newtonsoft.Json.Linq.JObject>> Migrations { get; internal set; } = [];
	public bool HasScopes { get; private set; }

	public ConfigSetting? Find(string key) => _byKey.GetValueOrDefault(key);

	public ConfigSetting? FindFormer(string key) => _byFormerKey.GetValueOrDefault(key);

	internal void Add(ConfigSetting setting)
	{
		if (Retired.Contains(setting.Key))
		{
			throw new InvalidOperationException($"Config setting {setting.Path} reuses a retired key.");
		}
		if (!_byKey.TryAdd(setting.Key, setting))
		{
			throw new InvalidOperationException($"Config setting {setting.Path} is defined twice.");
		}
		foreach (var former in setting.FormerKeys)
		{
			if (Retired.Contains(former) || !_byFormerKey.TryAdd(former, setting))
			{
				throw new InvalidOperationException($"Former key {Key}.{former} of {setting.Path} is retired or used twice.");
			}
		}
		HasScopes |= setting.Scoped;
		_settings.Add(setting);
	}

	internal void Seal()
	{
		_settings.Sort(static (a, b) => string.CompareOrdinal(a.Key, b.Key));
		foreach (var former in _byFormerKey.Keys)
		{
			if (_byKey.ContainsKey(former))
			{
				throw new InvalidOperationException($"Former key {Key}.{former} is also a current key.");
			}
		}
	}
}

internal abstract class ConfigSetting
{
	private protected ConfigSetting(ConfigNodeInfo node, PropertyInfo property, ConfigSettingKind kind, Type valueType)
	{
		Node = node;
		Property = property;
		Kind = kind;
		ValueType = valueType;
		Key = property.Name;
		Path = $"{node.Key}.{Key}";
		UI = property.GetCustomAttribute<UIAttribute>();
		Range = property.GetCustomAttribute<RangeAttribute>();
		FormerKeys = property.GetCustomAttribute<FormerKeysAttribute>()?.Keys ?? [];
		AllowTransparency = property.IsDefined(typeof(AllowTransparencyAttribute));
		var underlying = Nullable.GetUnderlyingType(valueType);
		AllowsNull = underlying != null;
		var simple = underlying ?? valueType;
		SupportsOverride = kind != ConfigSettingKind.JobChoice && (simple.IsPrimitive || simple.IsEnum || simple == typeof(string) || simple == typeof(Vector2) || simple == typeof(Vector4));
	}

	public ConfigNodeInfo Node { get; }
	public PropertyInfo Property { get; }
	public ConfigSettingKind Kind { get; }
	public Type ValueType { get; }
	public string Key { get; }
	public string Path { get; }
	public UIAttribute? UI { get; }
	public RangeAttribute? Range { get; }
	public string[] FormerKeys { get; }
	public bool AllowTransparency { get; }
	public bool AllowsNull { get; }
	public bool SupportsOverride { get; }
	public bool Scoped => Kind is ConfigSettingKind.Job or ConfigSettingKind.JobChoice;
	public int Index { get; internal set; }
	public string DefaultJson { get; internal set; } = "null";

	public string Label => UI?.Name is { Length: > 0 } name ? name : Key;

	public object? CreateDefault() => ConfigValues.FromJson(DefaultJson, ValueType);

	public string DefaultText => field ??= ConfigValues.Format(CreateDefault());

	public virtual object? GetDefault(Configs defaults) => Get(defaults);

	public abstract object? Get(Configs config);

	public abstract void Set(Configs config, object? value);

	public virtual void ApplyOverride(Configs config, object? value) => Set(config, value);

	public virtual void EndOverride(Configs config, object? userValue) => Set(config, userValue);

	public virtual bool OverrideHeld(Configs config) => true;

	public virtual ICollection<Job> ScopeKeys(Configs config) => Array.Empty<Job>();

	public virtual bool TryGetScope(Configs config, Job job, out object? value)
	{
		value = null;
		return false;
	}

	public virtual void SetScope(Configs config, Job job, object? value) => throw new InvalidOperationException($"{Path} has no scopes.");

	public virtual bool RemoveScope(Configs config, Job job) => false;

	public override string ToString() => Path;

	internal static ConfigSetting Create(ConfigNodeInfo node, PropertyInfo property)
	{
		if (property.PropertyType == typeof(ConditionBoolean))
		{
			return new ConditionSetting(node, property);
		}

		Type type;
		if (property.IsDefined(typeof(JobChoiceConfigAttribute)))
		{
			type = typeof(JobChoiceSetting<>).MakeGenericType(property.PropertyType);
		}
		else if (property.IsDefined(typeof(JobConfigAttribute)))
		{
			type = typeof(JobSetting<>).MakeGenericType(property.PropertyType);
		}
		else
		{
			type = typeof(PropertySetting<>).MakeGenericType(property.PropertyType);
		}
		return (ConfigSetting)Activator.CreateInstance(type, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance, null, [node, property], null)!;
	}

	private protected static TDelegate Bind<TDelegate>(PropertyInfo owner, string name, bool setter = false) where TDelegate : Delegate
	{
		var property = owner.DeclaringType!.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
			?? throw new InvalidOperationException($"{owner.DeclaringType.Name}.{name} is missing.");
		var method = (setter ? property.SetMethod : property.GetMethod) ?? throw new InvalidOperationException($"{owner.DeclaringType.Name}.{name} can't be {(setter ? "set" : "read")}.");
		return method.CreateDelegate<TDelegate>();
	}
}

internal sealed class PropertySetting<T> : ConfigSetting
{
	private readonly Func<Configs, T> _getter;
	private readonly Action<Configs, T> _setter;

	internal PropertySetting(ConfigNodeInfo node, PropertyInfo property)
		: base(node, property, ConfigSettingKind.Property, typeof(T))
	{
		_getter = Bind<Func<Configs, T>>(property, property.Name);
		_setter = Bind<Action<Configs, T>>(property, property.Name, true);
	}

	public override object? Get(Configs config) => _getter(config);

	public override void Set(Configs config, object? value) => _setter(config, (T)value!);
}

internal sealed class ConditionSetting : ConfigSetting
{
	private readonly Func<Configs, ConditionBoolean> _getter;

	internal ConditionSetting(ConfigNodeInfo node, PropertyInfo property)
		: base(node, property, ConfigSettingKind.Condition, typeof(bool))
	{
		_getter = Bind<Func<Configs, ConditionBoolean>>(property, property.Name);
	}

	public override object? Get(Configs config) => _getter(config).Value;

	public override void Set(Configs config, object? value) => _getter(config).Value = (bool)value!;
}

internal sealed class JobSetting<T> : ConfigSetting
{
	private readonly Func<Configs, T> _getter;
	private readonly Action<Configs, T> _setter;
	private readonly Func<Configs, ConcurrentDictionary<Job, T>> _scopes;
	private readonly Func<Configs, ConfigOverrideSlot<T>> _slot;
	private readonly Func<Configs, T> _defaultGetter;

	internal JobSetting(ConfigNodeInfo node, PropertyInfo property)
		: base(node, property, ConfigSettingKind.Job, typeof(T))
	{
		_getter = Bind<Func<Configs, T>>(property, property.Name);
		_setter = Bind<Action<Configs, T>>(property, property.Name, true);
		_scopes = Bind<Func<Configs, ConcurrentDictionary<Job, T>>>(property, property.Name + "Scopes");
		_slot = Bind<Func<Configs, ConfigOverrideSlot<T>>>(property, property.Name + "Override");
		_defaultGetter = Bind<Func<Configs, T>>(property, property.Name + "Default");
	}

	public override object? GetDefault(Configs defaults) => _defaultGetter(defaults);

	public override object? Get(Configs config) => _getter(config);

	public override void Set(Configs config, object? value) => _setter(config, (T)value!);

	public override void ApplyOverride(Configs config, object? value)
	{
		var slot = _slot(config);
		slot.Value = (T)value!;
		slot.Active = true;
	}

	public override void EndOverride(Configs config, object? userValue) => _slot(config).Active = false;

	public override bool OverrideHeld(Configs config) => _slot(config).Active;

	public override ICollection<Job> ScopeKeys(Configs config) => _scopes(config).Keys;

	public override bool TryGetScope(Configs config, Job job, out object? value)
	{
		var found = _scopes(config).TryGetValue(job, out var typed);
		value = typed;
		return found;
	}

	public override void SetScope(Configs config, Job job, object? value) => _scopes(config)[job] = (T)value!;

	public override bool RemoveScope(Configs config, Job job) => _scopes(config).TryRemove(job, out _);
}

internal sealed class JobChoiceSetting<T> : ConfigSetting
{
	private readonly Func<Configs, ConcurrentDictionary<Job, ConcurrentDictionary<string, T>>> _scopes;

	internal JobChoiceSetting(ConfigNodeInfo node, PropertyInfo property)
		: base(node, property, ConfigSettingKind.JobChoice, typeof(ConcurrentDictionary<string, T>))
	{
		_scopes = Bind<Func<Configs, ConcurrentDictionary<Job, ConcurrentDictionary<string, T>>>>(property, property.Name + "Scopes");
	}

	public override object? GetDefault(Configs defaults) => new ConcurrentDictionary<string, T>();

	public override object? Get(Configs config) => _scopes(config).TryGetValue(ConfigScope.Current, out var value) ? value : new ConcurrentDictionary<string, T>();

	public override void Set(Configs config, object? value) => _scopes(config)[ConfigScope.Current] = (ConcurrentDictionary<string, T>)value!;

	public override ICollection<Job> ScopeKeys(Configs config) => _scopes(config).Keys;

	public override bool TryGetScope(Configs config, Job job, out object? value)
	{
		var found = _scopes(config).TryGetValue(job, out var typed);
		value = typed;
		return found;
	}

	public override void SetScope(Configs config, Job job, object? value) => _scopes(config)[job] = (ConcurrentDictionary<string, T>)value!;

	public override bool RemoveScope(Configs config, Job job) => _scopes(config).TryRemove(job, out _);
}

internal static class ConfigSchema
{
	private static readonly Dictionary<string, ConfigNodeInfo> NodesByKey = new(StringComparer.Ordinal);
	private static readonly Dictionary<string, ConfigSetting> ByProperty = new(StringComparer.Ordinal);
	private static readonly List<ConfigNodeInfo> NodeList = [];
	private static readonly List<ConfigSetting> SettingList = [];

	public static IReadOnlyList<ConfigNodeInfo> Nodes => NodeList;
	public static IReadOnlyList<ConfigSetting> Settings => SettingList;
	public static bool IsBuilt => NodeList.Count > 0;

	public static ConfigNodeInfo? FindNode(string key) => NodesByKey.GetValueOrDefault(key);

	public static ConfigSetting? ForProperty(string name) => ByProperty.GetValueOrDefault(name);

	public static ConfigSetting? FindPath(string? path)
	{
		if (path == null)
		{
			return null;
		}

		var dot = path.LastIndexOf('.');
		if (dot <= 0)
		{
			return null;
		}

		ConfigNodeInfo? node = null;
		foreach (var n in NodeList)
		{
			if (n.Key.Equals(path[..dot], StringComparison.OrdinalIgnoreCase))
			{
				node = n;
				break;
			}
		}
		if (node == null)
		{
			return null;
		}

		var key = path[(dot + 1)..];
		foreach (var setting in node.Settings)
		{
			if (setting.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				return setting;
			}
		}
		foreach (var setting in node.Settings)
		{
			foreach (var former in setting.FormerKeys)
			{
				if (former.Equals(key, StringComparison.OrdinalIgnoreCase))
				{
					return setting;
				}
			}
		}
		return null;
	}

	public static void Build()
	{
		if (IsBuilt)
		{
			return;
		}

		var type = typeof(Configs);
		foreach (var attribute in type.GetCustomAttributes<ConfigNodeAttribute>())
		{
			if (attribute.Key != attribute.Key.ToLowerInvariant() || attribute.Key.Contains(' ') || !NodesByKey.TryAdd(attribute.Key, new(attribute.Key, attribute.Version, attribute.Retired)))
			{
				throw new InvalidOperationException($"Config node key '{attribute.Key}' must be lowercase and unique.");
			}
			NodeList.Add(NodesByKey[attribute.Key]);
		}

		var unassigned = new List<string>();
		foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
		{
			if (property.GetIndexParameters().Length > 0 || property.IsDefined(typeof(NotSettingAttribute)))
			{
				continue;
			}

			if (property.GetCustomAttribute<NodeAttribute>() is not { } assigned)
			{
				if (property.GetMethod?.IsPublic == true && property.SetMethod != null && !property.IsDefined(typeof(JsonIgnoreAttribute)))
				{
					unassigned.Add(property.Name);
				}
				continue;
			}

			if (!NodesByKey.TryGetValue(assigned.Key, out var node))
			{
				throw new InvalidOperationException($"Config setting {property.Name} names the unknown node '{assigned.Key}'.");
			}

			var setting = ConfigSetting.Create(node, property);
			node.Add(setting);
			ByProperty.Add(property.Name, setting);
		}

		if (unassigned.Count > 0)
		{
			throw new InvalidOperationException($"Config settings without a node: {string.Join(", ", unassigned)}.");
		}

		NodeList.Sort(static (a, b) => string.CompareOrdinal(a.Key, b.Key));
		var defaults = new Configs();
		foreach (var node in NodeList)
		{
			node.Seal();
			node.Migrations = ConfigMigrations.For(node.Key);
			if (node.Migrations.Count != node.Version - 1)
			{
				throw new InvalidOperationException($"Config node {node.Key} is version {node.Version} but has {node.Migrations.Count} migration steps.");
			}
			foreach (var setting in node.Settings)
			{
				setting.Index = SettingList.Count;
				SettingList.Add(setting);
				setting.DefaultJson = ConfigValues.ToJson(setting.GetDefault(defaults));
			}
		}
	}
}

internal static class ConfigMigrations
{
	private static readonly Dictionary<string, Func<Newtonsoft.Json.Linq.JObject, Newtonsoft.Json.Linq.JObject>[]> Steps = new(StringComparer.Ordinal);

	public static IReadOnlyList<Func<Newtonsoft.Json.Linq.JObject, Newtonsoft.Json.Linq.JObject>> For(string node) => Steps.GetValueOrDefault(node) ?? [];
}

namespace RotationSolver.Configuration;

internal static class ConfigCommand
{
	public const string Usage = "cfg list [node] | get <path> | set <path> <value> [--temp] | reset <path|node> | clear-temp";

	public static List<string> Run(ConfigStore store, string arguments)
	{
		var parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var verb = parts.Length > 0 ? parts[0].ToLowerInvariant() : string.Empty;
		var rest = parts.Length > 1 ? parts[1] : string.Empty;
		return verb switch
		{
			"list" => List(store, rest),
			"get" => Get(store, rest),
			"set" => Set(store, rest),
			"reset" => Reset(store, rest),
			"clear-temp" => [$"Cleared {store.ClearTemporary(ConfigStore.CommandOwner)} temporary values."],
			_ => [$"Usage: /rotation {Usage}"],
		};
	}

	private static List<string> List(ConfigStore store, string nodeName)
	{
		if (nodeName.Length == 0)
		{
			var lines = new List<string>(ConfigSchema.Nodes.Count);
			foreach (var n in ConfigSchema.Nodes)
			{
				lines.Add($"{n.Key} ({n.Settings.Count} settings)");
			}

			return lines;
		}

		var (node, error) = ResolveNode(nodeName);
		if (node == null)
		{
			return error;
		}

		var result = new List<string>(node.Settings.Count);
		foreach (var s in node.Settings)
		{
			result.Add($"{s.Path} = {Describe(store, s)}");
		}

		return result;
	}

	private static List<string> Get(ConfigStore store, string path)
	{
		var (setting, error) = ResolveSetting(path);
		return setting == null ? error : [$"{setting.Path} = {Describe(store, setting)}"];
	}

	private static List<string> Set(ConfigStore store, string arguments)
	{
		var temporary = arguments.EndsWith(" --temp", StringComparison.OrdinalIgnoreCase);
		if (temporary)
		{
			arguments = arguments[..^" --temp".Length];
		}

		var parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (parts.Length < 2)
		{
			return [$"Usage: /rotation cfg set <path> <value> [--temp]"];
		}

		var (setting, error) = ResolveSetting(parts[0]);
		if (setting == null)
		{
			return error;
		}

		if (!ConfigValues.TryParse(setting, parts[1], out var value, out var parseError))
		{
			return [parseError];
		}

		if (temporary && !setting.SupportsOverride)
		{
			return [$"{setting.Path} can't be set temporarily."];
		}

		var ok = temporary ? store.SetTemporary(ConfigStore.CommandOwner, setting, value) : store.Set(setting, value);
		return ok ? [$"{setting.Path} = {Describe(store, setting)}"] : [$"'{parts[1]}' is not a valid value for {setting.Path}."];
	}

	private static List<string> Reset(ConfigStore store, string name)
	{
		var (node, _) = ResolveNode(name, true);
		if (node != null)
		{
			store.ResetNode(node);
			return [$"Reset every setting in {node.Key}, for every job."];
		}

		var (single, error) = ResolveSetting(name);
		if (single == null)
		{
			return error;
		}

		store.Reset(single);
		return [$"{single.Path} = {Describe(store, single)}"];
	}

	private static string Describe(ConfigStore store, ConfigSetting setting)
	{
		var value = ConfigValues.Format(setting.Get(store.Config));
		if (value.Length > 120)
		{
			value = $"{value[..117]}...";
		}

		if (store.OverrideOwner(setting) is { } owner)
		{
			return $"{value} (temporary, set by {owner})";
		}

		var scope = setting.Scoped ? $" [{ConfigScope.Current}]" : string.Empty;
		return store.IsStored(setting) ? value + scope : $"{value}{scope} (default)";
	}

	private static (ConfigNodeInfo? Node, List<string> Error) ResolveNode(string name, bool exactOnly = false)
	{
		var matches = new List<ConfigNodeInfo>();
		foreach (var node in ConfigSchema.Nodes)
		{
			if (node.Key.Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				return (node, []);
			}

			if (!exactOnly && node.Key.Contains(name, StringComparison.OrdinalIgnoreCase))
			{
				matches.Add(node);
			}
		}

		if (exactOnly)
		{
			return (null, [$"No settings node is called '{name}'."]);
		}

		return matches.Count switch
		{
			1 => (matches[0], []),
			0 => (null, [$"No settings node matches '{name}'. Nodes: {Join(ConfigSchema.Nodes, n => n.Key)}"]),
			_ => (null, [$"'{name}' matches several nodes: {Join(matches, n => n.Key)}"]),
		};
	}

	private static (ConfigSetting? Setting, List<string> Error) ResolveSetting(string path)
	{
		if (ConfigSchema.FindPath(path) is { } exact)
		{
			return (exact, []);
		}

		var candidates = ConfigSchema.Settings;
		var key = path;
		var dot = path.LastIndexOf('.');
		if (dot > 0)
		{
			var (node, error) = ResolveNode(path[..dot]);
			if (node == null)
			{
				return (null, error);
			}

			candidates = node.Settings;
			key = path[(dot + 1)..];
		}

		var exactKey = new List<ConfigSetting>();
		var partial = new List<ConfigSetting>();
		foreach (var setting in candidates)
		{
			if (setting.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				exactKey.Add(setting);
			}
			else if (setting.Key.Contains(key, StringComparison.OrdinalIgnoreCase))
			{
				partial.Add(setting);
			}
		}

		var matches = exactKey.Count > 0 ? exactKey : partial;
		return matches.Count switch
		{
			1 => (matches[0], []),
			0 => (null, [$"No setting matches '{path}'."]),
			_ => (null, [$"'{path}' matches several settings: {Join(matches.Count > 15 ? matches.GetRange(0, 15) : matches, s => s.Path)}{(matches.Count > 15 ? ", ..." : string.Empty)}"]),
		};
	}

	private static string Join<T>(IReadOnlyList<T> items, Func<T, string> text)
	{
		var parts = new string[items.Count];
		for (var i = 0; i < items.Count; ++i)
		{
			parts[i] = text(items[i]);
		}

		return string.Join(", ", parts);
	}
}

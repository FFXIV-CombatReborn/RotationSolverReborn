using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameHelpers;
using ECommons.Logging;


namespace RotationSolver.Updaters;

internal static class RotationUpdater
{
	internal record CustomRotationGroup(Job JobId, Job[] ClassJobIds, Type[] Rotations);

	internal static Dictionary<Job, Dictionary<CombatType, List<ICustomRotation>>> CustomRotationsLookup { get; private set; } = [];

	internal static CustomRotationGroup[] CustomRotations { get; set; } = [];
	internal static SortedList<uint, Type[]> DutyRotations { get; set; } = [];

	public static IAction[] CurrentRotationActions { get; private set; } = [];

	public static IAction[] CurrentDutyRotationActions { get; private set; } = [];

	private static long _actionsRefreshTick = long.MinValue;
	private const long ActionsRefreshMs = 1000;

	private static string _curDutyRotationName = string.Empty;

	private static RotationType _lookupRotationType = RotationType.Reborn;

	private sealed record FailedRotation(Job Job, CombatType CombatType, Type RotationType, Type[] GroupOrder);

	private static readonly List<FailedRotation> _failedRotations = [];
	private static long _failedRotationsRetryTick;
	private const long FailedRotationRetryMs = 5000;

	public static void LoadBuiltInRotations()
	{
		List<Assembly> assemblies = [typeof(RotationUpdater).Assembly];

		DutyRotations = LoadDutyRotationGroup(assemblies);
		CustomRotations = LoadCustomRotationGroup(assemblies);
	}

	private static SortedList<uint, Type[]> LoadDutyRotationGroup(List<Assembly> assemblies)
	{
		List<Type> rotationList = [];
		foreach (var assembly in assemblies)
		{
			foreach (var type in TryGetTypes(assembly))
			{
				if (type.IsAssignableTo(typeof(DutyRotation))
					&& !type.IsAbstract && type.GetConstructor([]) != null)
				{
					rotationList.Add(type);
				}
			}
		}

		Dictionary<uint, List<Type>> result = [];
		foreach (var type in rotationList)
		{
			var territories = type.GetCustomAttribute<DutyTerritoryAttribute>()?.TerritoryIds ?? [];

			foreach (var id in territories)
			{
				if (result.TryGetValue(id, out var list))
				{
					list.Add(type);
				}
				else
				{
					result[id] = [type];
				}
			}
		}

		SortedList<uint, Type[]> sorted = [];
		foreach (var pair in result)
		{
			sorted.Add(pair.Key, [.. pair.Value]);
		}
		return sorted;
	}

	private static CustomRotationGroup[] LoadCustomRotationGroup(List<Assembly> assemblies)
	{
		List<Type> rotationList = [];

		foreach (var assembly in assemblies)
		{
			foreach (var type in TryGetTypes(assembly))
			{
				var implementsICustomRotation = false;
				foreach (var iface in type.GetInterfaces())
				{
					if (iface == typeof(ICustomRotation))
					{
						implementsICustomRotation = true;
						break;
					}
				}

				if (implementsICustomRotation
					&& !type.IsAbstract && !type.IsInterface && type.GetConstructor(Type.EmptyTypes) != null)
				{
					rotationList.Add(type);
				}
			}
		}

		Dictionary<Job, List<Type>> rotationGroups = [];
		foreach (var rotation in rotationList)
		{
			var attr = rotation.GetCustomAttribute<JobsAttribute>(inherit: true);
			if (attr == null)
			{
				PluginLog.Information($"Rotation {rotation.FullName} has no Jobs attribute");
				continue;
			}

			var jobId = attr.Jobs[0];
			if (!rotationGroups.TryGetValue(jobId, out var value))
			{
				value = [];
				rotationGroups.Add(jobId, value);
			}

			value.Add(rotation);
		}

		List<CustomRotationGroup> result = [];
		foreach (var kvp in rotationGroups)
		{
			var jobId = kvp.Key;
			Type[] rotations = [.. kvp.Value];
			Array.Sort(rotations, static (a, b) =>
			{
				var aExtra = a.GetCustomAttribute<ExtraRotationAttribute>() != null;
				var bExtra = b.GetCustomAttribute<ExtraRotationAttribute>() != null;
				var extraCmp = aExtra.CompareTo(bExtra);
				return extraCmp != 0 ? extraCmp : string.Compare(a.Name, b.Name, StringComparison.Ordinal);
			});

			result.Add(new CustomRotationGroup(jobId, rotations[0].GetCustomAttribute<JobsAttribute>(inherit: true)!.Jobs,
				rotations));
		}

		CustomRotationsLookup = [];
		_failedRotations.Clear();
		return [.. result];
	}

	public static Type[] TryGetTypes(Assembly assembly)
	{
		try
		{
			return assembly.GetTypes();
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to load the types from {assembly.FullName}: {ex.Message}");
			return [];
		}
	}

	private static IEnumerable<IGrouping<string, IAction>>? _groupedActions;
	private static (ICustomRotation? Rotation, DutyRotation? Duty, bool IsPvP, Job Job) _groupedActionsKey;
	private static long _groupedActionsTick;
	private const long GroupedActionsRefreshMs = 1000;

	public static IEnumerable<IGrouping<string, IAction>>? AllGroupedActions
	{
		get
		{
			var key = (DataCenter.CurrentRotation, DataCenter.CurrentDutyRotation, DataCenter.IsPvP, DataCenter.Job);
			var now = Environment.TickCount64;
			if (_groupedActions == null || key != _groupedActionsKey || now - _groupedActionsTick >= GroupedActionsRefreshMs)
			{
				_groupedActions = GroupActions([
					.. key.CurrentRotation?.AllActions ?? [],
					.. key.CurrentDutyRotation?.AllActions ?? []]);
				_groupedActionsKey = key;
				_groupedActionsTick = now;
			}

			return _groupedActions;
		}
	}

	public static IEnumerable<IGrouping<string, IAction>>? GroupActions(IEnumerable<IAction> actions)
	{
		if (actions == null)
		{
			return null;
		}

		Dictionary<string, List<IAction>> groups = [];
		foreach (var a in actions)
		{
			var key = string.Empty;
			if (a is IBaseAction act)
			{
				if (act.Info.IsSpecialAction)
				{
					continue;
				}
				if (act.Setting.IsFakeAction)
				{
					continue;
				}
				else if (act.Info.IsMountAction)
				{
					continue;
				}
				else if (act.Info.IsSystemAction && act.AdjustedID != 3)
				{
					continue;
				}
				else if (!act.Info.IsOnSlot && act.ID != 14415 && act.ID != 14414)
				{
					key = string.Empty;
				}
				else if (act.Info.IsSystemAction)
				{
					key = "System Action";
				}
				else if (act.Action.IsRoleAction)
				{
					if (DataCenter.Job == Job.BST)
					{
						continue;
					}
					else
					{
						key = "Role Action";
					}
				}
				else if (act.Info.IsPvPLimitBreak && DataCenter.IsPvP)
				{
					key = "PvP Limit Break";
				}
				else if (act.Info.IsLimitBreak && !DataCenter.IsPvP)
				{
					key = "Limit Break";
				}
				else if (act.Info.IsDutyAction)
				{
					key = "Duty Action";
				}
				else
				{
					key = act.Info.IsRealGCD ? "GCD" : "oGCD";
					if (act.Setting.IsFriendly)
					{
						key += "-Friendly";
					}
					else
					{
						key += "-Attack";
					}
				}
			}
			else if (a is IBaseItem && !DataCenter.IsPvP)
			{
				key = "Item";
			}

			if (!groups.TryGetValue(key, out var list))
			{
				list = [];
				groups[key] = list;
			}
			list.Add(a);
		}

		List<string> sortedKeys = [.. groups.Keys];
		sortedKeys.Sort(StringComparer.Ordinal);

		List<IGrouping<string, IAction>> result = [];
		foreach (var key in sortedKeys)
		{
			result.Add(new SimpleGrouping<string, IAction>(key, groups[key]));
		}
		return result;
	}

	public static ICustomRotation[] GetRotations(Job playerJob, CombatType combatType)
	{
		if (Player.Object == null || CustomRotations.Length == 0)
		{
			return [];
		}

		if (!CustomRotationsLookup.TryGetValue(playerJob, out _))
		{
			InitReferenceDict(playerJob);
		}

		if (CustomRotationsLookup.TryGetValue(playerJob, out var validCustomRotations))
		{
			if (validCustomRotations.Count == 0)
			{
				PluginLog.Warning($"No valid rotations found for {playerJob}");
				return [];
			}

			if (validCustomRotations.TryGetValue(combatType, out var validCustomRotationsList))
			{
				return [.. validCustomRotationsList];
			}
		}

		return [];
	}

	private class SimpleGrouping<TKey, TElement>(TKey key, IEnumerable<TElement> elements) : IGrouping<TKey, TElement>
	{
		private readonly IEnumerable<TElement> _elements = elements;

		public TKey Key { get; } = key;
		public IEnumerator<TElement> GetEnumerator()
		{
			return _elements.GetEnumerator();
		}

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return _elements.GetEnumerator();
		}
	}

	public static void UpdateRotation()
	{
		UpdateCustomRotation();
		UpdateDutyRotation();
		RefreshActions();
	}
	private static void RefreshActions()
	{
		var now = Environment.TickCount64;
		if (_actionsRefreshTick != long.MinValue && now - _actionsRefreshTick < ActionsRefreshMs)
		{
			return;
		}

		_actionsRefreshTick = now;
		CurrentRotationActions = DataCenter.CurrentRotation?.AllActions ?? [];
		CurrentDutyRotationActions = DataCenter.CurrentDutyRotation?.AllActions ?? [];
	}

	private static uint _curDutyTerritory;

	private static void UpdateDutyRotation()
	{
		var territory = Svc.ClientState.TerritoryType;
		if (!DutyRotations.TryGetValue(territory, out var rotations))
		{
			if (DataCenter.CurrentDutyRotation != null)
			{
				DataCenter.CurrentDutyRotation.Dispose();
				DataCenter.CurrentDutyRotation = null;
				_curDutyRotationName = string.Empty;
				_curDutyTerritory = 0;
				CurrentDutyRotationActions = [];
			}
			else
			{
				_curDutyTerritory = 0;
			}
			return;
		}

		_ = Service.Config.DutyRotationChoice.TryGetValue(territory, out var value);
		var name = value ?? string.Empty;
		if (territory == _curDutyTerritory && name == _curDutyRotationName && DataCenter.CurrentDutyRotation != null)
		{
			return;
		}

		var type = GetChosenType(rotations, name);
		if (type != DataCenter.CurrentDutyRotation?.GetType())
		{
			DataCenter.CurrentDutyRotation?.Dispose();
			DataCenter.CurrentDutyRotation = GetRotation(type);
			_actionsRefreshTick = long.MinValue;
		}

		_curDutyTerritory = territory;
		_curDutyRotationName = name;

		static DutyRotation? GetRotation(Type? t)
		{
			if (t == null)
			{
				return null;
			}

			try
			{
				return (DutyRotation?)Activator.CreateInstance(t);
			}
			catch (Exception ex)
			{
				BasicWarningHelper.AddSystemWarning($"Failed to create the rotation: {t.Name}");
				PluginLog.Error($"Failed to create the rotation: {t.Name}: {ex.Message}");
				return null;
			}
		}
	}

	private static void UpdateCustomRotation()
	{
		if (Player.Object == null || CustomRotations.Length == 0)
		{
			return;
		}

		var nowJob = Player.Job;
		var curCombatType = DataCenter.IsPvP ? CombatType.PvP : CombatType.PvE;

		var playerRotationType = DataCenter.PlayerRotationType;
		var lookupReset = playerRotationType != _lookupRotationType;
		if (lookupReset)
		{
			_lookupRotationType = playerRotationType;
			CustomRotationsLookup = [];
			_failedRotations.Clear();
		}

		var recovered = RetryFailedRotations();
		if (!lookupReset && !recovered && DataCenter.CurrentRotation?.Job == nowJob && DataCenter.CurrentRotation?.GetAttributes()?.Type == curCombatType)
		{
			return;
		}

		if (!CustomRotationsLookup.TryGetValue(nowJob, out _))
		{
			InitReferenceDict(nowJob);
		}

		if (CustomRotationsLookup.TryGetValue(nowJob, out var validCustomRotations)
			&& validCustomRotations.TryGetValue(curCombatType, out var validCustomRotationsList)
			&& validCustomRotationsList.Count > 0)
		{
			var desiredRotationName = DataCenter.IsPvP ? Service.Config.PvPRotationChoice : Service.Config.RotationChoice;

			var rotation = validCustomRotationsList[0];
			foreach (var possibleRotation in validCustomRotationsList)
			{
				if (!possibleRotation.IsExtra())
				{
					rotation = possibleRotation;
					break;
				}
			}

			foreach (var possibleRotation in validCustomRotationsList)
			{
				if (MatchesRotationName(possibleRotation.GetType(), desiredRotationName))
				{
					rotation = possibleRotation;
					break;
				}
			}

			if (rotation != DataCenter.CurrentRotation)
			{
				ChangeRotation(rotation);
			}

			return;
		}

		if (DataCenter.CurrentRotation != null)
		{
			PluginLog.Verbose($"No valid {curCombatType} rotations found for {nowJob}");
		}

		DataCenter.CurrentRotation = null;
		CurrentRotationActions = [];
	}

	public static void ChangeRotation(ICustomRotation rotation)
	{
		foreach (var config in rotation.Configs.Configs)
		{
			if (config is RotationConfigBase baseConfig)
			{
				baseConfig.ApplyStoredValue();
			}
		}

		DataCenter.CurrentRotation = rotation;

		try
		{
			rotation.OnTerritoryChanged();
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed on territory changed for {rotation.GetType().Name}: {ex.Message}");
		}

		CurrentRotationActions = rotation.AllActions;
		_actionsRefreshTick = Environment.TickCount64;
	}

	private static bool RetryFailedRotations()
	{
		if (_failedRotations.Count == 0)
		{
			return false;
		}

		var now = Environment.TickCount64;
		if (now < _failedRotationsRetryTick)
		{
			return false;
		}

		_failedRotationsRetryTick = now + FailedRotationRetryMs;

		var recovered = false;
		for (var i = _failedRotations.Count - 1; i >= 0; i--)
		{
			var failed = _failedRotations[i];
			if (!CustomRotationsLookup.TryGetValue(failed.Job, out var rotationsByType)
				|| !rotationsByType.TryGetValue(failed.CombatType, out var rotations))
			{
				_failedRotations.RemoveAt(i);
				continue;
			}

			var rotation = GetRotation(failed.RotationType, reportFailure: false);
			if (rotation == null)
			{
				continue;
			}

			var order = Array.IndexOf(failed.GroupOrder, failed.RotationType);
			var index = rotations.Count;
			for (var j = 0; j < rotations.Count; j++)
			{
				if (Array.IndexOf(failed.GroupOrder, rotations[j].GetType()) > order)
				{
					index = j;
					break;
				}
			}

			rotations.Insert(index, rotation);
			_failedRotations.RemoveAt(i);
			PluginLog.Verbose($"Created the rotation {failed.RotationType.Name} after an earlier failure.");
			recovered = true;
		}

		return recovered;
	}

	internal static void UpdateRotationFrame()
	{
		if (Player.Object == null)
		{
			return;
		}

		DataCenter.CurrentRotation?.ProcessFrame();
	}

	private static ICustomRotation? GetRotation(Type t, bool reportFailure)
	{
		try
		{
			return (ICustomRotation?)Activator.CreateInstance(t);
		}
		catch (Exception ex)
		{
			if (reportFailure)
			{
				_ = BasicWarningHelper.AddSystemWarning($"Failed to create the rotation: {t.Name}");
				PluginLog.Error($"Failed to create the rotation: {t.Name}: {ex.Message}\n{ex.InnerException?.Message}");
			}

			return null;
		}
	}

	private static void InitReferenceDict(Job currentJob)
	{
		foreach (var customRotationGroup in CustomRotations)
		{
			var classMatch = false;
			var classJobs = customRotationGroup.ClassJobIds;
			for (var i = 0; i < classJobs.Length; i++)
			{
				if (classJobs[i] == currentJob)
				{
					classMatch = true;
					break;
				}
			}
			if (!classMatch)
			{
				continue;
			}

			foreach (var job in customRotationGroup.ClassJobIds)
			{
				if (!CustomRotationsLookup.TryGetValue(job, out var rotationsListByType))
				{
					rotationsListByType = new Dictionary<CombatType, List<ICustomRotation>>
				{
					{ CombatType.PvE, new List<ICustomRotation>() },
					{ CombatType.PvP, new List<ICustomRotation>() }
				};
					CustomRotationsLookup[job] = rotationsListByType;
				}

				foreach (var rotationType in customRotationGroup.Rotations)
				{
					var rotAttr = rotationType.GetCustomAttribute<RotationAttribute>();
					if (rotAttr == null)
					{
						continue;
					}

					if (rotAttr.Disabled)
					{
						continue;
					}

					if (!DataCenter.IsRotationTypeAllowed(job, rotAttr.RotationType))
					{
						continue;
					}

					CombatType? comType = rotAttr.Type;
					if (comType == null)
					{
						continue;
					}

					var possibleRotation = GetRotation(rotationType, reportFailure: true);
					if (possibleRotation == null)
					{
						_failedRotations.Add(new FailedRotation(job, (CombatType)comType, rotationType, customRotationGroup.Rotations));
						_failedRotationsRetryTick = Environment.TickCount64 + FailedRotationRetryMs;
						continue;
					}

					rotationsListByType[(CombatType)comType].Add(possibleRotation);
				}
			}
		}

		if (!CustomRotationsLookup.ContainsKey(currentJob))
		{
			CustomRotationsLookup[currentJob] = [];
		}
	}

	private static Type? GetChosenType(Type[] types, string name)
	{
		foreach (var r in types)
		{
			if (MatchesRotationName(r, name))
			{
				return r;
			}
		}

		return types.Length > 0 ? types[0] : null;
	}

	private static bool MatchesRotationName(Type type, string? name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}

		return type.FullName == name
			|| type.Name == name
			|| name.EndsWith("." + type.Name, StringComparison.Ordinal);
	}
}
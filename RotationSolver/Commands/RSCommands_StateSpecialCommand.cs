using Dalamud.Game.Config;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using RotationSolver.Integrations.IPC;
using RotationSolver.Updaters;

namespace RotationSolver.Commands
{
	public static partial class RSCommands
	{
		public static string _stateString = "Off", _specialString = string.Empty;

		internal static string EntryString
		{
			get
			{
				if (DataCenter.SpecialType == SpecialCommandType.EndSpecial)
				{
					return _stateString;
				}

				var timeLeft = DataCenter.SpecialTimeLeft;
				return timeLeft < 0 ? _stateString : $"{_stateString} - {_specialString}: {timeLeft:F2}s";
			}
		}

		private static string _lastToastMessage = string.Empty;

		private static void UpdateToast()
		{
			if (!Service.Config.ShowInfoOnToast)
			{
				return;
			}

			var currentMessage = $" {EntryString}";
			if (currentMessage == _lastToastMessage)
			{
				return;
			}

			Svc.Toasts.ShowQuest(currentMessage, new Dalamud.Game.Gui.Toast.QuestToastOptions
			{
				IconId = 101,
			});

			_lastToastMessage = currentMessage;
		}

		public static void DoStateCommandType(StateCommandType stateType, int index = -1)
		{
			DoOneCommandType(role =>
			{
				if (!DataCenter.State && DataCenter.IsPvP && !DataCenter.IsPvPStateEnabled && Service.Config.PvpStateControl && stateType != StateCommandType.Off)
				{
					stateType = AdjustStateType(StateCommandType.PvP, ref index);
				}

				if (DataCenter.State && DataCenter.IsPvP && DataCenter.IsPvPStateEnabled && Service.Config.PvpStateControl)
				{
					stateType = AdjustStateType(StateCommandType.Off, ref index);
				}

				if (DataCenter.State)
				{
					stateType = AdjustStateType(stateType, ref index);
				}
				else if (stateType != StateCommandType.Off && DataCenter.IsInDutyReplay())
				{
					stateType = StateCommandType.Off;
				}
				else if (index != -1 && stateType is StateCommandType.Auto or StateCommandType.TargetOnly)
				{
					UpdateTargetingIndex(ref index);
				}
				UpdateState(stateType, role);

				if (DataCenter.State && !DataCenter.AutoFaceTargetOnActionSetting() && DataCenter.MoveModeSetting() == 1)
				{
					Svc.GameConfig.UiControl.Set(UiControlOption.AutoFaceTargetOnAction.ToString(), 1);
				}
			}, stateType == StateCommandType.Off);
		}

		public static void SetStateCommandType(StateCommandType stateType)
		{
			DoOneCommandType(role =>
			{
				if (stateType != StateCommandType.Off)
				{
					if (DataCenter.IsInDutyReplay())
					{
						stateType = StateCommandType.Off;
					}
					else if (DataCenter.IsPvP && Service.Config.PvpStateControl)
					{
						stateType = StateCommandType.PvP;
					}
				}

				UpdateState(stateType, role);

				if (DataCenter.State && !DataCenter.AutoFaceTargetOnActionSetting() && DataCenter.MoveModeSetting() == 1)
				{
					Svc.GameConfig.UiControl.Set(UiControlOption.AutoFaceTargetOnAction.ToString(), 1);
				}
			}, stateType == StateCommandType.Off);
		}

		public static void SetTargetingIndex(int index)
		{
			var count = Service.Config.TargetingTypes.Count;
			if (count == 0)
			{
				return;
			}

			Service.Config.TargetingIndex = ((index % count) + count) % count;

			if (!DataCenter.State || DataCenter.IsManual || DataCenter.IsAutoDuty || DataCenter.IsPvPStateEnabled)
			{
				return;
			}

			SetStateCommandType(DataCenter.IsTargetOnly ? StateCommandType.TargetOnly : StateCommandType.Auto);
		}

		public static void DoAutodutyStateCommandType(StateCommandType stateType, TargetingType targetingType)
		{
			DoOneCommandType(role =>
			{
				AutodutyUpdateState(stateType, role, targetingType);
			});
		}

		private static StateCommandType AdjustStateType(StateCommandType stateType, ref int index)
		{
			if (stateType == StateCommandType.Off)
			{
				return StateCommandType.Off;
			}

			if (DataCenter.IsInDutyReplay())
			{
				return StateCommandType.Off;
			}

			if (!DataCenter.State && DataCenter.IsPvP && !DataCenter.IsPvPStateEnabled && Service.Config.PvpStateControl)
			{
				return StateCommandType.PvP;
			}

			if (DataCenter.State && DataCenter.IsPvP && DataCenter.IsPvPStateEnabled && Service.Config.PvpStateControl)
			{
				return StateCommandType.Off;
			}

			if (DataCenter.IsManual && stateType == StateCommandType.Manual && Service.Config.ToggleManual)
			{
				return StateCommandType.Off;
			}
			else if (stateType == StateCommandType.Auto)
			{
				var isAlreadyAuto = DataCenter.State && !DataCenter.IsManual && !DataCenter.IsTargetOnly && !DataCenter.IsAutoDuty && !DataCenter.IsPvPStateEnabled;
				if (!isAlreadyAuto)
				{
					if (index != -1)
					{
						UpdateTargetingIndex(ref index);
					}
				}
				else if (index == -1 && Service.Config.ToggleAuto)
				{
					return StateCommandType.Off;
				}
				else
				{
					// If no explicit index passed, we are cycling; clear any override to resume rotating the list.
					if (index == -1)
					{
						DataCenter.TargetingTypeOverride = null;
					}
					UpdateTargetingIndex(ref index);
				}
			}
			return stateType;
		}

		public static void CycleStateManualAuto()
		{
			if (!DataCenter.State && DataCenter.IsPvP && Service.Config.PvpStateControl)
			{
				DoStateCommandType(StateCommandType.PvP);
				return;
			}

			if (!DataCenter.State && (!DataCenter.IsPvP || (DataCenter.IsPvP && !Service.Config.PvpStateControl)))
			{
				DoStateCommandType(StateCommandType.Manual);
				return;
			}

			if (DataCenter.IsManual)
			{
				DoStateCommandType(StateCommandType.Auto);
				return;
			}

			DoStateCommandType(StateCommandType.Manual);
		}

		public static void CycleStateAuto()
		{
			if (!DataCenter.State && DataCenter.IsPvP && Service.Config.PvpStateControl)
			{
				DoStateCommandType(StateCommandType.PvP);
				return;
			}

			if (!DataCenter.State && (!DataCenter.IsPvP || (DataCenter.IsPvP && !Service.Config.PvpStateControl)))
			{
				DoStateCommandType(StateCommandType.Auto);
				return;
			}

			if (DataCenter.State && !DataCenter.IsManual)
			{
				DoStateCommandType(StateCommandType.Off);
				return;
			}

			DoStateCommandType(StateCommandType.Auto);
		}

		public static void CycleStateManual()
		{
			if (!DataCenter.State && DataCenter.IsPvP && Service.Config.PvpStateControl)
			{
				DoStateCommandType(StateCommandType.PvP);
				return;
			}

			if (!DataCenter.State && (!DataCenter.IsPvP || (DataCenter.IsPvP && !Service.Config.PvpStateControl)))
			{
				DoStateCommandType(StateCommandType.Manual);
				return;
			}

			if (DataCenter.IsManual)
			{
				DoStateCommandType(StateCommandType.Off);
				return;
			}

			DoStateCommandType(StateCommandType.Manual);
		}

		public static void CycleStateWithAllTargetTypes()
		{
			if (!DataCenter.State && DataCenter.IsPvP && Service.Config.PvpStateControl)
			{
				DoStateCommandType(StateCommandType.PvP);
				return;
			}

			if (!DataCenter.State && (!DataCenter.IsPvP || (DataCenter.IsPvP && !Service.Config.PvpStateControl)))
			{
				if (Service.Config.TargetingTypes.Count > 0)
				{
					Service.Config.TargetingIndex = 0;
					DoStateCommandType(StateCommandType.Auto, 0);
				}
				else
				{
					DoStateCommandType(StateCommandType.Manual);
				}
				return;
			}

			if (DataCenter.State && !DataCenter.IsManual)
			{
				var nextIndex = Service.Config.TargetingIndex + 1;

				if (nextIndex >= Service.Config.TargetingTypes.Count)
				{
					DoStateCommandType(StateCommandType.Manual);
				}
				else
				{
					Service.Config.TargetingIndex = nextIndex;
					DoStateCommandType(StateCommandType.Auto, nextIndex);
				}
				return;
			}

			if (DataCenter.State && DataCenter.IsManual)
			{
				DoStateCommandType(StateCommandType.Off);
				return;
			}
		}

		public static void CycleStateWithOneTargetTypes()
		{
			if (!DataCenter.State && DataCenter.IsPvP && Service.Config.PvpStateControl)
			{
				DoStateCommandType(StateCommandType.PvP);
				return;
			}

			if (!DataCenter.State && (!DataCenter.IsPvP || (DataCenter.IsPvP && !Service.Config.PvpStateControl)))
			{
				if (Service.Config.TargetingTypes.Count > 0)
				{
					var lastIdx = Service.Config.TargetingTypes.Count - 1;
					Service.Config.TargetingIndex = lastIdx;
					DoStateCommandType(StateCommandType.Auto, lastIdx);
				}
				else
				{
					DoStateCommandType(StateCommandType.Manual);
				}
				return;
			}

			if (DataCenter.State && !DataCenter.IsManual)
			{
				DoStateCommandType(StateCommandType.Manual);
				return;
			}

			if (DataCenter.State && DataCenter.IsManual)
			{
				DoStateCommandType(StateCommandType.Off);
				return;
			}
		}

		private static void UpdateTargetingIndex(ref int index)
		{
			var count = Service.Config.TargetingTypes.Count;
			if (count == 0)
			{
				index = 0;
				Service.Config.TargetingIndex = 0;
				return;
			}

			if (index == -1)
			{
				index = Service.Config.TargetingIndex + 1;
			}
			index = ((index % count) + count) % count;
			Service.Config.TargetingIndex = index;
		}

		public static void UpdateState(StateCommandType stateType, JobRole role, IpcStateOverrides? ipcOverrides = null)
		{
			ApplyState(stateType, role, null, ipcOverrides);
		}

		public static void AutodutyUpdateState(StateCommandType stateType, JobRole role, TargetingType targetingType, IpcStateOverrides? ipcOverrides = null)
		{
			ApplyState(stateType, role, targetingType, ipcOverrides);
		}

		private static void ApplyState(StateCommandType stateType, JobRole role, TargetingType? autodutyTargeting, IpcStateOverrides? ipcOverrides)
		{
			if (stateType != StateCommandType.Off && DataCenter.IsInDutyReplay())
			{
				stateType = StateCommandType.Off;
			}

			if (DataCenter.PvPAutomationBlocked && stateType != StateCommandType.Off)
			{
				Svc.Chat.PrintError("Rotation Solver Reborn: Autorotation is blocked in PvP while 'Auto PVP Series Grind' is enabled. It is an AI generated plugin and an AI slop RSR clone.");
				stateType = StateCommandType.Off;
			}

			DataCenter.State = stateType != StateCommandType.Off;
			DataCenter.IsManual = stateType is StateCommandType.Manual or StateCommandType.Henched;
			DataCenter.IsTargetOnly = stateType == StateCommandType.TargetOnly;
			DataCenter.IsAutoDuty = stateType == StateCommandType.AutoDuty;
			DataCenter.IsHenched = stateType == StateCommandType.Henched;
			DataCenter.IsPvPStateEnabled = stateType == StateCommandType.PvP;
			DataCenter.TargetingTypeOverride = stateType switch
			{
				StateCommandType.PvP => TargetingType.LowHP,
				StateCommandType.TargetOnly or StateCommandType.AutoDuty => autodutyTargeting,
				_ => null,
			};

			if (DataCenter.State)
			{
				ActionUpdater.AutoCancelTick = 0;
			}
			else
			{
				DataCenter.ResetAllRecords();
				Wrath_IPCSubscriber.Release();
				ActionUpdater.NextAction = ActionUpdater.NextGCDAction = null;
				Service.CanMove = true;
			}

			if (Service.Config.ShowToggledSettingInChat)
			{
				Svc.Chat.Print(stateType switch
				{
					StateCommandType.Auto => $"Auto Targeting : {DataCenter.TargetingType}",
					StateCommandType.TargetOnly => $"Auto Targeting Only : {DataCenter.TargetingType}",
					_ => $"Targeting : {stateType}",
				});
			}

			DataCenter.IpcOverrides = DataCenter.State ? ipcOverrides : null;
			_stateString = stateType == StateCommandType.AutoDuty && autodutyTargeting.HasValue
				? $"{stateType.ToStateString()} ({autodutyTargeting})"
				: stateType.ToStateString();
			UpdateToast();
		}
		public static void DoSpecialCommandType(SpecialCommandType specialType, bool sayout = true)
		{
			DoOneCommandType(role =>
			{
				_specialString = specialType.ToSpecialString();
				DataCenter.SpecialType = specialType;
				if (sayout)
				{
					UpdateToast();
				}
			}, specialType == SpecialCommandType.EndSpecial);
		}

		private static void DoOneCommandType(Action<JobRole> doingSomething, bool allowWithoutPlayer = false)
		{
			var role = Player.Object?.ClassJob.Value.GetJobRole() ?? JobRole.None;

			if (role == JobRole.None)
			{
				if (!allowWithoutPlayer)
				{
					return;
				}

				role = DataCenter.Role;
			}

			doingSomething(role);
		}
	}
}
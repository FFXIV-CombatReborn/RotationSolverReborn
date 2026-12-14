using ECommons.ExcelServices;
using ECommons.GameHelpers;
using RebornMaterial;

namespace RotationSolver.UI;

public partial class MainWindow
{
	private static readonly string[] _supporters =
	[
	"????",
	"3Some",
	"Akurosuki",
	"Alkeid",
	"Armerun",
	"catfourteen",
	"Chaos_co",
	"DeadCode",
	"Drama",
	"Endings",
	"Enyo",
	"everybodysdeath",
	"ExiledxSnake",
	"fishsticks",
	"Frozyn",
	"Gambit79",
	"Headrushed",
	"Jayhow",
	"kaen",
	"Kaspil",
	"Kuroiyaru",
	"kuromiromi",
	"Lemon",
	"LouBird",
	"Miracle Ace",
	"Mirai",
	"Miri",
	"No",
	"NoDice",
	"Plogons",
	"Preset",
	"prismagreen",
	"smf26",
	"Twoshoes",
	"Utterly Hopeless!",
	"Vaex_Darastrix",
	"wangel",
	"Xeltor",
	"KuwoBlack"
	];

	private static readonly UsageHint[] _baseUsageHints = Enum.GetValues<UsageHint>();
	private int _hintIndex = 0;
	private float _lastHintSwitch = 0f;
	private static readonly Random _hintRng = new();
	private string? _cachedTipText = null;
	private int _cachedTipIndex = -1;

	private bool CheckErrors()
	{
		if (_crashPlugins.Count != 0)
		{
			return true;
		}

		if (!Service.Config.HideWarning && DataCenter.SystemWarnings != null && DataCenter.SystemWarnings.Count > 0)
		{
			return true;
		}

		if (DataCenter.DalamudStagingEnabled)
		{
			return true;
		}

		return Player.Available && (Player.Job == Job.CRP || Player.Job == Job.BSM || Player.Job == Job.ARM || Player.Job == Job.GSM ||
		Player.Job == Job.LTW || Player.Job == Job.WVR || Player.Job == Job.ALC || Player.Job == Job.CUL ||
		Player.Job == Job.MIN || Player.Job == Job.FSH || Player.Job == Job.BTN);
	}

	private static string GetDynamicHintText(int index)
	{
		if (_supporters != null && _supporters.Length > 0 && index % 5 == 0)
		{
			var supporterIndex = _hintRng.Next(_supporters.Length);
			var supporter = _supporters[supporterIndex];
			return $"Special thanks to supporter: {supporter}!";
		}
		if (index >= 0 && index < _baseUsageHints.Length)
		{
			return _baseUsageHints[index].GetDescription();
		}

		return "Thank you for using Rotation Solver Reborn!";
	}

	private bool DrawNotices()
	{
		var drewAnything = false;
		var hasErrors = CheckErrors();

		if (hasErrors)
		{
			if (DataCenter.DalamudStagingEnabled)
			{
				_ = M3Widgets.Banner("##staging_banner",
					"You are running the staging branch of Dalamud. For best compatibility, use XIVLauncher and switch back to the release branch when one is available for your game version.",
					M3Severity.Warning, FontAwesomeIcon.Flask);
				ImGui.Dummy(new Vector2(0f, M3.Space2));
				drewAnything = true;
			}

			if (Player.Available && Player.Job is Job.CRP or Job.BSM or Job.ARM or Job.GSM
				or Job.LTW or Job.WVR or Job.ALC or Job.CUL
				or Job.MIN or Job.FSH or Job.BTN)
			{
				_ = M3Widgets.Banner("##unsupported_job_banner",
					$"You are on an unsupported class: {Player.Job}. Rotation Solver only drives combat jobs.",
					M3Severity.Error, FontAwesomeIcon.Hammer);
				ImGui.Dummy(new Vector2(0f, M3.Space2));
				drewAnything = true;
			}

			if (!Service.Config.HideWarning && DataCenter.SystemWarnings is { Count: > 0 })
			{
				List<string> warningsToRemove = [];
				var index = 0;

				foreach (var warning in DataCenter.SystemWarnings.Keys)
				{
					var id = $"##system_warning_{index++}";
					if (M3Widgets.Banner(id, warning, M3Severity.Warning, FontAwesomeIcon.ExclamationTriangle,
						out var bannerHovered, "Details",
						"Click Details to open plugin compatibility. Right-click the banner to dismiss it."))
					{
						SetActiveTab(MainWindowTab.About);
						_aboutHeaders.OpenHeaderByTitle(UiString.ConfigWindow_About_Compatibility.GetDescription());
					}

					if (bannerHovered && ImGui.IsMouseReleased(ImGuiMouseButton.Right))
					{
						warningsToRemove.Add(warning);
					}

					ImGui.Dummy(new Vector2(0f, M3.Space2));
					drewAnything = true;
				}

				foreach (var warning in warningsToRemove)
				{
					_ = DataCenter.SystemWarnings.Remove(warning);
				}
			}
		}

		if (!Service.Config.ShowHints)
		{
			return drewAnything;
		}

		var hints = _baseUsageHints;
		if (hints.Length == 0)
		{
			return drewAnything;
		}

		const float HintSwitchIntervalSeconds = 8f;
		var now = (float)ImGui.GetTime();
		if (!hasErrors)
		{
			if (now - _lastHintSwitch >= HintSwitchIntervalSeconds)
			{
				_lastHintSwitch = now;
				_hintIndex++;
				if (_hintIndex >= hints.Length)
				{
					_hintIndex = 0;
				}

				_cachedTipIndex = -1;
				_cachedTipText = null;
			}
		}
		else
		{
			_lastHintSwitch = now;
		}

		if (_cachedTipIndex != _hintIndex || string.IsNullOrEmpty(_cachedTipText))
		{
			_cachedTipText = GetDynamicHintText(_hintIndex);
			_cachedTipIndex = _hintIndex;
		}

		if (M3Widgets.Banner("##usage_tip", _cachedTipText ?? string.Empty, M3Severity.Info, FontAwesomeIcon.Lightbulb,
			UiString.ConfigWindow_UsageTip_Copy.GetDescription()))
		{
			try
			{
				ImGui.SetClipboardText(_cachedTipText ?? string.Empty);
			}
			catch
			{

			}
		}

		ImGui.Dummy(new Vector2(0f, M3.Space2));
		return true;
	}
}

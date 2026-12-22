using Dalamud.Common;
using Dalamud.Common.Game;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Utility;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using ECommons.Reflection;
using RebornMaterial;

namespace RotationSolver.UI;

public partial class MainWindow : M3ShellWindow
{
	private static float Scale => M3.Scale;

	private int _pagesSignature;

	private List<IncompatiblePlugin> _crashPlugins = [];
	private List<IncompatiblePlugin> _enabledIncompatiblePlugins = [];
	private static DiagInfo? _cachedDiagInfo;
	private bool _showResetPopup = false;
	private bool _resetPopupOpen = false;

	internal static SearchableCollection _allSearchable = new();

	internal sealed class DiagInfo(DalamudStartInfo startInfo)
	{
		public string RSRVersion { get; } = typeof(MainWindow).Assembly.GetName().Version?.ToString() ?? "?.?.?";
		public GameVersion? GameVersion { get; } = startInfo.GameVersion;
		public string Platform { get; } = startInfo.Platform.ToString();
		public ClientLanguage Language { get; } = startInfo.Language;
	}

	public MainWindow()
	: base("###rsrConfigWindow", "rsr", M3Brand.Name, "RSR - Settings", DefaultSize, DefaultSizeConstraints)
	{
		RespectCloseHotkey = true;

		AllowPinning = true;
		AllowClickthrough = true;
		RefreshPages(false);
	}

	protected override bool SupportsSearch => true;

	protected override string SearchHint => UiString.ConfigWindow_Searching.GetDescription();

	protected override string? BrandPageId => nameof(MainWindowTab.About);

	protected override float BrandHoldSeconds => (float)RsrIconHoldSeconds;

	protected override float MinimumDrawerWidth => MathF.Max(M3Widgets.PillSize(BmrIntegrationLabel, FontAwesomeIcon.Link).X / Scale, M3Navigation.DrawerBreakpoint);

	protected override void OnBrandHeld()
	{
		RotationSolverPlugin.OpenTicTacToe();
	}

	protected override void BeforeDrawShell()
	{
		RefreshPages(true);
	}

	protected override void OnSearchChanged(string text)
	{
		_searchResults = text.Length == 0 ? [] : _allSearchable.SearchItems(text);
	}

	protected override string SearchSubtitle(string text)
	{
		return string.Format("{0} matching settings", _searchResults.Length);
	}

	protected override void DrawSearchResults(string text)
	{
		DrawSearchResultCards();
	}

	protected override void DrawNavigationHeader(float width, bool expanded)
	{
		DrawRotationCard(width, expanded, Service.Config.UiIconSidebar);
	}

	private void RefreshPages(bool live)
	{
		var hasPlayer = live && Player.Object != null;
		var inDuty = hasPlayer && DataCenter.IsInDuty && DataCenter.CurrentDutyRotation != null;
		var jobLabel = hasPlayer ? JobDisplayName() : Loc.Name(MainWindowTab.Job);
		var dutyLabel = inDuty ? GetDutyRotationTabName() : Loc.Name(MainWindowTab.DutyRotation);
		var signature = HashCode.Combine(Loc.Version, jobLabel, dutyLabel);
		if (signature == _pagesSignature)
		{
			return;
		}

		_pagesSignature = signature;
		List<M3Page> pages = [];
		foreach (var tab in _navigableTabs)
		{
			var label = tab switch
			{
				MainWindowTab.Job => jobLabel,
				MainWindowTab.DutyRotation => dutyLabel,
				_ => Loc.Name(tab),
			};

			pages.Add(new M3Page(tab.ToString(), label, tab.Glyph(), string.Empty, tab.GetDescription(), PageDraw(tab),
				visible: tab == MainWindowTab.DutyRotation ? DutyRotationVisible : null,
				tool: tab == MainWindowTab.Debug,
				separatorAfter: tab is MainWindowTab.Main or MainWindowTab.DutyRotation or MainWindowTab.Debug));
		}

		pages.Add(new M3Page(nameof(MainWindowTab.About), Loc.Name(MainWindowTab.About), MainWindowTab.About.Glyph(), string.Empty,
			MainWindowTab.About.GetDescription(), PageDraw(MainWindowTab.About), inNavigation: false));
		pages.Add(new M3Page(nameof(MainWindowTab.Rotation), Loc.Name(MainWindowTab.Rotation), MainWindowTab.Rotation.Glyph(), string.Empty,
			MainWindowTab.Rotation.GetDescription(), PageDraw(MainWindowTab.Rotation), inNavigation: false));
		SetPages(pages);
	}

	private static bool DutyRotationVisible()
	{
		return Player.Object != null && DataCenter.IsInDuty && DataCenter.CurrentDutyRotation != null;
	}

	private Action PageDraw(MainWindowTab tab)
	{
		Action draw = tab switch
		{
			MainWindowTab.Main or MainWindowTab.About => DrawAbout,
			MainWindowTab.Job or MainWindowTab.Rotation => DrawRotation,
			MainWindowTab.DutyRotation => DrawDutyRotationBody,
			MainWindowTab.AutoDuty => DrawAutoduty,
			MainWindowTab.Actions => DrawActions,
			MainWindowTab.List => DrawList,
			MainWindowTab.Basic => DrawBasic,
			MainWindowTab.Appearance => DrawAppearance,
			MainWindowTab.Windows => DrawWindows,
			MainWindowTab.Auto => DrawAuto,
			MainWindowTab.Target => DrawTarget,
			MainWindowTab.Duty => DrawDutySpecific,
			MainWindowTab.Extra => DrawExtra,
			MainWindowTab.Debug => DrawDebug,
			_ => static () => ImGui.TextUnformatted("Unknown tab selected."),
		};

		return () =>
		{
			_ = DrawNotices();
			draw();
		};
	}

	public override void OnOpen()
	{
		_enabledIncompatiblePlugins = [];
		_crashPlugins = [];

		foreach (var p in PluginCompatibility.IncompatiblePlugins)
		{
			if (p.IsInstalled && p.IsEnabled)
			{
				_enabledIncompatiblePlugins.Add(p);
			}
		}

		if (DalamudReflector.TryGetDalamudStartInfo(out var startinfo, Svc.PluginInterface))
		{
			_cachedDiagInfo = new DiagInfo(startinfo);
		}
		else
		{
			PluginLog.Error("Failed to get Dalamud start info.");
		}

		base.OnOpen();
	}

	public override void OnClose()
	{
		Service.Config.Save();
		_cachedDiagInfo = null;

		M3Motion.Reset();
		M3CardHost.Reset();
		M3Snackbar.Clear();

		base.OnClose();
	}

	internal void SetActiveTab(MainWindowTab tab)
	{
		ShowPage(tab.ToString());
	}

	protected override void DrawLast()
	{
		DrawResetDialog();
	}

	private void DrawResetDialog()
	{
		const string title = "Reset RSR Plugin Settings";

		if (_showResetPopup)
		{
			ImGui.OpenPopup(title);
			_showResetPopup = false;
			_resetPopupOpen = true;
		}

		if (!_resetPopupOpen)
		{
			return;
		}

		ImGui.SetNextWindowSizeConstraints(new Vector2(380, 0) * Scale, new Vector2(520, 400) * Scale);

		using var popup = ImRaii.PopupModal(title, ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoTitleBar);
		if (!popup)
		{
			_resetPopupOpen = false;
			return;
		}

		using (ImRaii.PushFont(M3.HeadlineSmall))
		{
			ImGui.TextUnformatted(UiString.ConfigWindow_Reset_Title.GetDescription());
		}

		ImGui.Dummy(new Vector2(0f, M3.Space2));

		using (ImRaii.PushColor(ImGuiCol.Text, M3.TextColor(M3.Scheme.OnSurfaceVariant)))
		{
			ImGui.TextWrapped(UiString.ConfigWindow_Reset_Body.GetDescription());
		}

		ImGui.Dummy(new Vector2(0f, M3.Space3));

		var cancelLabel = UiString.ConfigWindow_Reset_Cancel.GetDescription();
		var resetLabel = UiString.ConfigWindow_Reset_Confirm.GetDescription();
		var resetWidth = M3Widgets.ButtonWidth(FontAwesomeIcon.TrashAlt, resetLabel);
		var cancelWidth = M3Widgets.ButtonWidth(FontAwesomeIcon.None, cancelLabel);

		ImGui.SetCursorPosX(MathF.Max(ImGui.GetCursorPosX(),
			ImGui.GetWindowWidth() - ImGui.GetStyle().WindowPadding.X - resetWidth - M3.Space2 - cancelWidth));

		if (M3Widgets.Button("##reset_cancel", cancelLabel, M3ButtonStyle.Text))
		{
			ImGui.CloseCurrentPopup();
		}

		ImGui.SameLine(0f, M3.Space2);

		if (M3Widgets.Button("##reset_confirm", resetLabel, M3ButtonStyle.Danger, FontAwesomeIcon.TrashAlt))
		{
			ConfigStore.Instance?.ResetAll();
			ImGui.CloseCurrentPopup();
		}
	}

	private static void OpenLinkSafely(string url)
	{
		try
		{
			Util.OpenLink(url);
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to open {url}: {ex.Message}");
		}
	}

	private static void DrawPageIntro(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}

		using (ImRaii.PushColor(ImGuiCol.Text, M3.TextColor(M3.Scheme.OnSurfaceVariant, 0.92f)))
		{
			ImGui.TextWrapped(text);
		}

		ImGui.Dummy(new Vector2(0f, M3.Space1));
	}

	private static CollapsingHeaderGroup BuildHeaderGroup(
		Dictionary<Func<string>, Action> headers,
		params (UiString Title, FontAwesomeIcon Icon)[] icons)
	{
		var group = new CollapsingHeaderGroup(headers);
		foreach (var (title, icon) in icons)
		{
			group.SetHeaderIcon(title.GetDescription(), icon);
		}

		return group;
	}
}

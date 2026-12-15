using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;
using RotationSolver.Commands;
using RotationSolver.Updaters;
using static RotationSolver.Configuration.ConfigTypes;

namespace RotationSolver.UI.Windows;

internal class StateControlWindow : M3Window, IWindowAppearance
{
	private const ImGuiWindowFlags BaseFlags = ImGuiWindowFlags.NoTitleBar
		| ImGuiWindowFlags.NoCollapse
		| ImGuiWindowFlags.NoScrollbar
		| ImGuiWindowFlags.NoScrollWithMouse;

	private const string Title = "Autorotation";

	private static readonly Vector2 DefaultSize = new(360f, 132f);

	private const float MaximumWidth = 900f;

	private const int ManualIndex = 1;

	private readonly record struct Segment(
		StateCommandType State,
		string Label,
		Func<M3Scheme, Vector4> Container,
		Func<M3Scheme, Vector4> OnContainer,
		Func<M3Scheme, Vector4> Accent);

	private static readonly Segment[] Segments =
	[
		new(StateCommandType.Auto, "Auto", s => s.PrimaryContainer, s => s.OnPrimaryContainer, s => s.Primary),
		new(StateCommandType.Manual, "Manual", s => s.TertiaryContainer, s => s.OnTertiaryContainer, s => s.Tertiary),
		new(StateCommandType.Off, "Off", s => s.OutlineVariant, s => s.OnSurface, s => s.OnSurfaceVariant),
	];

	private readonly record struct AoeOption(AoEType Type, string Label, string Tooltip);

	private static readonly AoeOption[] AoeOptions =
	[
		new(AoEType.Cleave, "Cleave", "In Manual, use only single-target AoE actions."),
		new(AoEType.Full, "Full", "In Manual, use all available AoE actions."),
	];

	private static readonly M3WindowAction[] Actions =
	[
		new("##state_settings", FontAwesomeIcon.Cog, "Open the settings"),
	];

	private readonly M3WindowFold _fold = new();

	private bool _shownSetting;

	private float _indicatorPos = -1f;
	private float _indicatorWidth;

	private float _aoeIndicatorPos = -1f;

	private float _tabTime;
	private float _tabShown;
	private float _band;

	private Vector2 _windowPos;
	private float _drawnBand;
	private bool _placed;

	private float _baseHeight;
	private float _minimumWidth;
	private float? _backgroundBlur;
	private bool _resetSizeAndPos;
	private bool _foldDisabledFade;

	public float? BackgroundBlur
	{
		get => _backgroundBlur;
		set => _backgroundBlur = value;
	}

	public StateControlWindow()
		: base("RSR Autorotation###rsrStateControlWindow", BaseFlags)
	{
		Size = DefaultSize;
		SizeCondition = ImGuiCond.FirstUseEver;
		RespectCloseHotkey = true;

		AllowPinning = true;
		AllowClickthrough = true;
	}

	internal bool IsMinimized => _fold.IsMinimized;

	private static M3WindowBrand Brand => M3Brand.For("RSR - Autorotation");

	private static float TabPadding => 4f * M3.Scale;

	private static float TabFillet => 8f * M3.Scale;

	private static float TabSegmentHeight => M3.FitText(28f, 4f);

	private static float TabHeight => TabSegmentHeight + (TabPadding * 2f);

	public override void PreOpenCheck()
	{
		var setting = Service.Config.ShowStateControlWindow;
		if (setting.Value != _shownSetting)
		{
			IsOpen = setting.Value;
		}
		else if (IsOpen != setting.Value)
		{
			setting.Value = IsOpen;
			Service.Config.Save();
		}

		_shownSetting = setting.Value;
		base.PreOpenCheck();
	}

	public override bool DrawConditions()
	{
		return MajorUpdater.IsValid && base.DrawConditions();
	}

	public override void OnOpen()
	{
		_indicatorPos = -1f;
		_aoeIndicatorPos = -1f;
		_tabTime = CurrentIndex() == ManualIndex ? 1f : 0f;
		_placed = false;
		base.OnOpen();
	}

	public override void OnClose()
	{
		_fold.Reset();
		UpdateFoldFade(false);
		base.OnClose();
	}

	internal void Restore()
	{
		_fold.Restore();
	}

	protected override void PreDrawThemed()
	{
		var target = CurrentIndex() == ManualIndex ? 1f : 0f;
		if (_tabTime != target)
		{
			var duration = M3Motion.Scaled(M3Motion.EmphasisedDuration);
			var step = duration <= 0f ? 1f : ImGui.GetIO().DeltaTime / duration;
			_tabTime = target > _tabTime ? MathF.Min(target, _tabTime + step) : MathF.Max(target, _tabTime - step);
		}

		_tabShown = Ease(_tabTime);
		_band = MathF.Round(TabHeight * _tabShown);

		Flags = BaseFlags
			| (IsClickthrough ? ImGuiWindowFlags.NoInputs : ImGuiWindowFlags.None)
			| (IsPinned ? ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize : ImGuiWindowFlags.None);
		if (_fold.Prepare(this, Actions.Length, Brand, ShowCloseButton, IsPinned, IsClickthrough, true))
		{
			Position = null;
			Size = DefaultSize;
			SizeCondition = ImGuiCond.FirstUseEver;
			SizeConstraints = null;
		}

		if (!_fold.IsActive)
		{
			if (_placed && _band != _drawnBand)
			{
				ImGui.SetNextWindowPos(new Vector2(_windowPos.X, _windowPos.Y - (_band - _drawnBand)), ImGuiCond.Always);
			}

			if (_baseHeight > 0f)
			{
				var height = _baseHeight + _band;
				ImGui.SetNextWindowSizeConstraints(
					new Vector2(_minimumWidth, height),
					new Vector2(MathF.Max(_minimumWidth, MaximumWidth * M3.Scale), height));
			}
		}
	}

	private void UpdateFoldFade(bool active)
	{
		if (active && !DisableFadeInFadeOut)
		{
			DisableFadeInFadeOut = true;
			_foldDisabledFade = true;
		}
		else if (!active && _foldDisabledFade)
		{
			DisableFadeInFadeOut = false;
			_foldDisabledFade = false;
		}
	}

	protected override void PostDrawThemed()
	{
		_fold.PopStyle();
		UpdateFoldFade(_fold.IsActive);
	}

	public override void Draw()
	{
		_fold.BeginDraw();
		ImGuiP.GetCurrentWindow().InheritNoInputs = IsClickthrough;

		_windowPos = ImGui.GetWindowPos();
		if (AllowBackgroundBlur && _backgroundBlur is { } blur && blur > 0f)
		{
			ImGuiHelpers.PrependBlurBehind(ImGui.GetWindowDrawList(), _windowPos, _windowPos + ImGui.GetWindowSize(),
				Math.Clamp(blur, 0f, 1f) * 3f, _fold.Rounding);
		}

		_drawnBand = _band;
		_placed = true;

		if (_fold.Amount < 1f)
		{
			using var alpha = ImRaii.PushStyle(ImGuiStyleVar.Alpha, _fold.ContentAlpha);
			DrawContent();
		}

		var pressed = _fold.DrawBar("##state_actions", Actions, default, Brand, ShowCloseButton, IsPinned, IsClickthrough, true,
			out var unpinned, out var closed, out var menuClicked, out var unclickthrough, M3.Scheme.SurfaceContainerHigh, clickthrough: IsClickthrough);
		if (unpinned)
		{
			IsPinned = false;
		}

		if (unclickthrough)
		{
			IsClickthrough = false;
		}

		if (menuClicked)
		{
			ImGui.OpenPopup("##m3_window_options");
		}

		if (pressed == 0)
		{
			RotationSolverPlugin.ShowConfigWindow();
		}

		if (closed)
		{
			IsOpen = false;
		}

		var windowOpacity = WindowOpacity;
		var optionsChanged = M3WindowFold.DrawOptionsPopup(this, "##m3_window_options", ref windowOpacity, ref _backgroundBlur);
		WindowOpacity = windowOpacity;
		if (optionsChanged)
		{
			_fold.Restore();
			_resetSizeAndPos = true;
		}

		if (_resetSizeAndPos && !_fold.IsActive)
		{
			_resetSizeAndPos = false;
			var resetSize = DefaultSize * ImGuiHelpers.GlobalScale;
			var viewport = ImGui.GetWindowViewport();
			if (viewport.IsNull)
			{
				viewport = ImGui.GetMainViewport();
			}

			var center = viewport.WorkPos + ((viewport.WorkSize - resetSize) * 0.5f);
			ImGui.SetWindowSize(resetSize, ImGuiCond.Always);
			ImGui.SetWindowPos(center, ImGuiCond.Always);
		}
	}

	private void DrawContent()
	{
		using var content = _fold.BeginContent("##state_content", IsClickthrough);
		if (!content)
		{
			return;
		}

		var padding = _fold.OpenPadding;
		var scale = M3.Scale;
		var width = ImGui.GetContentRegionAvail().X;
		var current = CurrentIndex();

		var headerWidth = DrawHeader(width, scale, current);
		var switchWidth = DrawSegmentedButton(width, scale, current);

		_minimumWidth = MathF.Max(headerWidth, switchWidth) + (padding.X * 2f);
		_baseHeight = ImGui.GetCursorPosY() - ImGui.GetStyle().ItemSpacing.Y + (padding.Y * 2f) - _band;
	}

	private static int CurrentIndex()
	{
		return !DataCenter.State ? 2 : DataCenter.IsManual ? 1 : 0;
	}

	private static int ManualAoeIndex()
	{
		return Service.Config.StateWindowManualAoEType == AoEType.Full ? 1 : 0;
	}

	private static float Ease(float t)
	{
		return t < 0.5f ? 4f * t * t * t : 1f - (MathF.Pow((-2f * t) + 2f, 3f) * 0.5f);
	}

	private static void SetState(int index, int previous)
	{
		RSCommands.SetStateCommandType(Segments[index].State);
		if (CurrentIndex() != index)
		{
			return;
		}

		if (Segments[index].State == StateCommandType.Auto)
		{
			Service.Config.AoEType = AoEType.Full;
		}
		else if (index == ManualIndex && previous != ManualIndex)
		{
			Service.Config.AoEType = AoeOptions[ManualAoeIndex()].Type;
		}
	}

	private static void SetManualAoe(int index)
	{
		var type = AoeOptions[index].Type;
		if (Service.Config.StateWindowManualAoEType != type)
		{
			Service.Config.StateWindowManualAoEType = type;
			Service.Config.Save();
		}

		if (CurrentIndex() == ManualIndex)
		{
			Service.Config.AoEType = type;
		}
	}

	private float DrawHeader(float width, float scale, int current)
	{
		var s = M3.Scheme;
		var drawList = ImGui.GetWindowDrawList();
		var origin = ImGui.GetCursorScreenPos();
		var pillSize = M3Widgets.WindowActionsSize(Actions.Length, Brand, 0f, ShowCloseButton, IsPinned, IsClickthrough, true);
		var logoSize = 32f * scale;
		var logoGap = 8f * M3.PaddingScale;
		var pillGap = 6f * M3.PaddingScale;
		var lineGap = 2f * M3.PaddingScale;
		var status = RSCommands.EntryString;

		Vector2 titleSize;
		using (ImRaii.PushFont(M3.TitleMedium))
		{
			titleSize = ImGui.CalcTextSize(Title);
		}

		var statusHeight = ImGui.GetTextLineHeight();
		var textHeight = titleSize.Y + lineGap + statusHeight;
		var height = MathF.Max(pillSize.Y, MathF.Max(logoSize, textHeight));

		var logoMin = new Vector2(origin.X, origin.Y + ((height - logoSize) * 0.5f));
		M3Brand.DrawLogo(drawList, logoMin, logoSize);

		var textX = logoMin.X + logoSize + logoGap;
		var textWidth = MathF.Max(0f, origin.X + width - pillSize.X - pillGap - textX);
		var textY = origin.Y + ((height - textHeight) * 0.5f);
		using (ImRaii.PushFont(M3.TitleMedium))
		{
			drawList.AddText(new Vector2(textX, textY), M3.TextU32(s.OnSurface), M3Navigation.Truncate(Title, textWidth));
		}

		drawList.AddText(new Vector2(textX, textY + titleSize.Y + lineGap), M3.TextU32(Segments[current].Accent(s)),
			M3Navigation.Truncate(status, textWidth));

		_fold.BarTop = (height - pillSize.Y) * 0.5f;

		ImGui.SetCursorScreenPos(origin);
		ImGui.Dummy(new Vector2(width, height));

		return logoSize + logoGap + titleSize.X + pillGap + pillSize.X;
	}

	private float DrawSegmentedButton(float width, float scale, int current)
	{
		var s = M3.Scheme;
		var height = 48f * scale;
		var pad = 4f * scale;
		var top = ImGui.GetCursorScreenPos();
		var origin = top + new Vector2(0f, _band);
		var segWidth = (width - (pad * 2f)) / Segments.Length;
		var segHeight = height - (pad * 2f);
		var radius = segHeight * 0.5f;
		var iconSize = 18f * scale;
		var gap = 8f * scale;
		var sideRoom = 8f * scale;
		var widestSegment = 0f;

		var tabPad = TabPadding;
		var tabSegHeight = TabSegmentHeight;
		var tabLabelWidth = 0f;
		foreach (var option in AoeOptions)
		{
			tabLabelWidth = MathF.Max(tabLabelWidth, ImGui.CalcTextSize(option.Label).X);
		}

		var tabSegWidth = tabLabelWidth + (28f * scale);
		var tabWidth = (tabSegWidth * AoeOptions.Length) + (tabPad * 2f);
		var manualCentre = origin.X + pad + (segWidth * (ManualIndex + 0.5f));
		var tabMin = new Vector2(manualCentre - (tabWidth * 0.5f), top.Y);
		var tabMax = new Vector2(tabMin.X + tabWidth, origin.Y);
		var tabVisible = _band >= 1.5f * scale;
		var tabInteractive = current == ManualIndex && _tabShown > 0.6f;

		var hovered = -1;
		var held = -1;
		var clicked = -1;
		for (var i = 0; i < Segments.Length; i++)
		{
			ImGui.SetCursorScreenPos(origin + new Vector2(pad + (segWidth * i), pad));
			if (ImGui.InvisibleButton($"##rsrState{Segments[i].State}", new Vector2(segWidth, segHeight)))
			{
				clicked = i;
			}

			if (ImGui.IsItemHovered())
			{
				hovered = i;
			}

			if (ImGui.IsItemActive())
			{
				held = i;
			}
		}

		var aoeHovered = -1;
		var aoeHeld = -1;
		var aoeClicked = -1;
		if (tabInteractive)
		{
			for (var i = 0; i < AoeOptions.Length; i++)
			{
				ImGui.SetCursorScreenPos(tabMin + new Vector2(tabPad + (tabSegWidth * i), tabPad));
				if (ImGui.InvisibleButton($"##rsrManualAoe{AoeOptions[i].Type}", new Vector2(tabSegWidth, tabSegHeight)))
				{
					aoeClicked = i;
				}

				if (ImGui.IsItemHovered())
				{
					aoeHovered = i;
					ImGui.SetTooltip(AoeOptions[i].Tooltip);
				}

				if (ImGui.IsItemActive())
				{
					aoeHeld = i;
				}
			}
		}

		var draw = ImGui.GetWindowDrawList();
		var trackFill = M3.U32(s.SurfaceContainerHighest);
		var trackOutline = M3.U32(s.OutlineVariant);

		draw.AddRectFilled(origin, origin + new Vector2(width, height), trackFill, height * 0.5f);
		draw.AddRect(origin, origin + new Vector2(width, height), trackOutline, height * 0.5f,
			ImDrawFlags.RoundCornersAll, scale);

		if (tabVisible)
		{
			DrawTabSurface(draw, tabMin, tabMax, tabSegHeight * 0.5f + tabPad, scale, trackFill, trackOutline);
		}

		var target = pad + (segWidth * current);
		if (_indicatorPos < 0f)
		{
			_indicatorPos = target;
			_indicatorWidth = segWidth;
		}
		else
		{
			_indicatorPos = M3Motion.Step(_indicatorPos, target, M3Motion.FastDuration);
			_indicatorWidth = M3Motion.Step(_indicatorWidth, segWidth, M3Motion.FastDuration);
		}

		var pillMin = origin + new Vector2(_indicatorPos, pad);
		draw.AddRectFilled(pillMin, pillMin + new Vector2(_indicatorWidth, segHeight),
			M3.U32(Segments[current].Container(s)), radius);

		using (ImRaii.PushFont(M3.TitleMedium))
		{
			var selectedContent = Segments[current].OnContainer(s);
			for (var i = 0; i < Segments.Length; i++)
			{
				var segMin = origin + new Vector2(pad + (segWidth * i), pad);
				var segMax = segMin + new Vector2(segWidth, segHeight);
				var centre = (segMin + segMax) * 0.5f;

				var centreLocal = pad + (segWidth * i) + (segWidth * 0.5f);
				var covered = _indicatorPos < centreLocal && _indicatorPos + _indicatorWidth > centreLocal;
				var content = covered ? selectedContent : s.OnSurfaceVariant;

				if (held == i || hovered == i)
				{
					draw.AddRectFilled(segMin, segMax,
						M3.U32(content, held == i ? M3.StatePressed : M3.StateHover), radius);
					ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
				}

				var label = Segments[i].Label;
				var labelSize = ImGui.CalcTextSize(label);
				var showIcon = i == current;
				var contentWidth = labelSize.X + (showIcon ? iconSize + gap : 0f);
				var contentLeft = centre.X - (contentWidth * 0.5f);

				widestSegment = MathF.Max(widestSegment, labelSize.X + iconSize + gap + (sideRoom * 2f));

				if (showIcon)
				{
					DrawCheck(new Vector2(contentLeft + (iconSize * 0.5f), centre.Y), iconSize, M3.U32(content), 2f * scale);
				}

				var textLeft = contentLeft + (showIcon ? iconSize + gap : 0f);
				draw.AddText(new Vector2(textLeft, centre.Y - (labelSize.Y * 0.5f)), M3.TextU32(content), label);
			}
		}

		if (tabVisible)
		{
			DrawTabChoices(draw, tabMin, tabMax, tabSegWidth, tabSegHeight, tabPad, aoeHovered, aoeHeld);
		}

		ImGui.SetCursorScreenPos(top);
		ImGui.Dummy(new Vector2(width, _band + height));

		if (clicked >= 0)
		{
			SetState(clicked, current);
		}

		if (aoeClicked >= 0)
		{
			SetManualAoe(aoeClicked);
		}

		var tabRoom = tabWidth + (((height * 0.5f) + TabFillet + scale) * 2f);
		return MathF.Max((widestSegment * Segments.Length) + (pad * 2f), tabRoom);
	}

	private static void DrawTabSurface(ImDrawListPtr draw, Vector2 min, Vector2 max, float cornerRadius, float scale, uint fill, uint outline)
	{
		var trackTop = max.Y;
		var rise = trackTop - min.Y;
		var fillet = MathF.Min(TabFillet, rise * 0.5f);
		var corner = MathF.Min(cornerRadius, rise - fillet);

		draw.AddRectFilled(min, max, fill, corner, ImDrawFlags.RoundCornersTop);
		draw.AddRectFilled(new Vector2(min.X - fillet, trackTop), new Vector2(max.X + fillet, trackTop + scale + 1.5f), fill);

		draw.PathLineTo(new Vector2(min.X, trackTop));
		draw.PathArcTo(new Vector2(min.X - fillet, trackTop - fillet), fillet, MathF.PI * 0.5f, 0f, 0);
		draw.PathFillConvex(fill);

		draw.PathLineTo(new Vector2(max.X, trackTop));
		draw.PathArcTo(new Vector2(max.X + fillet, trackTop - fillet), fillet, MathF.PI, MathF.PI * 0.5f, 0);
		draw.PathFillConvex(fill);

		var line = trackTop + 0.5f;
		var filletLine = fillet + 0.5f;
		var cornerLine = MathF.Max(0f, corner - 0.5f);
		draw.PathLineTo(new Vector2(min.X - fillet - 1f, line));
		draw.PathArcTo(new Vector2(min.X - fillet, trackTop - fillet), filletLine, MathF.PI * 0.5f, 0f, 0);
		draw.PathArcTo(new Vector2(min.X + corner, min.Y + corner), cornerLine, MathF.PI, MathF.PI * 1.5f, 0);
		draw.PathArcTo(new Vector2(max.X - corner, min.Y + corner), cornerLine, MathF.PI * 1.5f, MathF.PI * 2f, 0);
		draw.PathArcTo(new Vector2(max.X + fillet, trackTop - fillet), filletLine, MathF.PI, MathF.PI * 0.5f, 0);
		draw.PathLineTo(new Vector2(max.X + fillet + 1f, line));
		draw.PathStroke(outline, ImDrawFlags.None, scale);
	}

	private void DrawTabChoices(ImDrawListPtr draw, Vector2 tabMin, Vector2 tabMax, float segWidth, float segHeight, float pad, int hovered, int held)
	{
		var s = M3.Scheme;
		var radius = segHeight * 0.5f;
		var current = ManualAoeIndex();

		var target = pad + (segWidth * current);
		if (_aoeIndicatorPos < 0f)
		{
			_aoeIndicatorPos = target;
		}
		else
		{
			_aoeIndicatorPos = M3Motion.Step(_aoeIndicatorPos, target, M3Motion.FastDuration);
		}

		using var alpha = ImRaii.PushStyle(ImGuiStyleVar.Alpha,
			ImGui.GetStyle().Alpha * Math.Clamp((_tabShown - 0.35f) / 0.65f, 0f, 1f));
		draw.PushClipRect(tabMin, tabMax, true);

		var pillMin = tabMin + new Vector2(_aoeIndicatorPos, pad);
		draw.AddRectFilled(pillMin, pillMin + new Vector2(segWidth, segHeight), M3.U32(s.TertiaryContainer), radius);

		for (var i = 0; i < AoeOptions.Length; i++)
		{
			var segMin = tabMin + new Vector2(pad + (segWidth * i), pad);
			var segMax = segMin + new Vector2(segWidth, segHeight);
			var centreLocal = pad + (segWidth * i) + (segWidth * 0.5f);
			var covered = _aoeIndicatorPos < centreLocal && _aoeIndicatorPos + segWidth > centreLocal;
			var content = covered ? s.OnTertiaryContainer : s.OnSurfaceVariant;

			if (held == i || hovered == i)
			{
				draw.AddRectFilled(segMin, segMax, M3.U32(content, held == i ? M3.StatePressed : M3.StateHover), radius);
				ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
			}

			var label = AoeOptions[i].Label;
			var labelSize = ImGui.CalcTextSize(label);
			draw.AddText((segMin + segMax - labelSize) * 0.5f, M3.TextU32(content), label);
		}

		draw.PopClipRect();
	}

	private static void DrawCheck(Vector2 centre, float size, uint color, float thickness)
	{
		var draw = ImGui.GetWindowDrawList();
		var a = centre + (new Vector2(-0.38f, 0.02f) * size);
		var b = centre + (new Vector2(-0.12f, 0.28f) * size);
		var c = centre + (new Vector2(0.38f, -0.26f) * size);
		draw.AddLine(a, b, color, thickness);
		draw.AddLine(b, c, color, thickness);
		draw.AddCircleFilled(b, thickness * 0.5f, color);
	}
}

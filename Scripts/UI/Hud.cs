using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Phase 0 HUD overlay: player and target bars, live performance strip, benchmark panel, minimap and
/// an M-key world map. All UI is built in code with Godot Control nodes so no theme assets are required.
/// </summary>
public partial class Hud : CanvasLayer
{
    private readonly ZoneCacheMeta _meta;
    private readonly MapFileData _map;
    private readonly Texture2D _mapTexture;
    private readonly MobSimulation _simulation;
    private readonly CmdLineOptions _opts;
    private readonly bool _benchmarkMode;

    private Control _root = null!;
    private Control _worldMapOverlay = null!;
    private MinimapCanvas _minimap = null!;
    private MinimapCanvas _worldMapCanvas = null!;
    private Label _perfLabel = null!;
    private Label _infoDetails = null!;
    private Label _benchTitle = null!;
    private Label _benchStatus = null!;
    private Label _benchStats = null!;
    private Label _benchVerdict = null!;
    private ProgressBar _benchBar = null!;
    private PanelContainer _perfPanel = null!;
    private PanelContainer _benchPanel = null!;

    private double _fps;
    private int _nearCount;
    private int _farCount;
    private int _drawCalls;
    private int _primitives;
    private double _loadSeconds;
    private double _lastTextUpdate;
    private double _lastMapUpdate;
    private bool _benchmarkComplete;
    private bool _mapExpanded;

    public MinimapCanvas Minimap => _minimap;
    public MinimapCanvas WorldMapCanvas => _worldMapCanvas;
    public Control WorldMapOverlay => _worldMapOverlay;
    public bool WorldMapVisible => _worldMapOverlay.Visible;

    public Hud(ZoneCacheMeta meta, MapFileData map, Texture2D mapTexture, MobSimulation simulation,
        CmdLineOptions opts, bool benchmarkMode, double loadSeconds)
    {
        Layer = 10;
        _meta = meta;
        _map = map;
        _mapTexture = mapTexture;
        _simulation = simulation;
        _opts = opts;
        _benchmarkMode = benchmarkMode;
        _loadSeconds = loadSeconds;
        BuildUi();
        SetProcessUnhandledInput(true);
    }

    private void BuildUi()
    {
        _root = new Control { Name = "HudRoot", MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        BuildPlayerFrame();
        BuildMinimap();
        BuildPerformanceStrip();
        BuildBenchmarkPanel();
        BuildInfoPanel();
        BuildTargetFrame();
        BuildWorldMapOverlay();
    }

    private void BuildPlayerFrame()
    {
        var box = UiKit.VBox(6);
        var nameRow = UiKit.HBox(8);
        nameRow.AddChild(UiKit.Label("CAMPVANIA", 28, UiKit.Gold));
        nameRow.AddChild(UiKit.Spacer());
        var level = UiKit.Label("HUMAN  •  LV 5", 18, UiKit.Muted);
        level.VerticalAlignment = VerticalAlignment.Center;
        nameRow.AddChild(level);
        box.AddChild(nameRow);

        ProgressBar hp = UiKit.Bar(UiKit.HpRed, 24, 412, out Label hpText, "Health  100 / 100");
        box.AddChild(hp);
        ProgressBar mana = UiKit.Bar(UiKit.ManaBlue, 20, 412, out Label manaText, "Mana  100 / 100");
        box.AddChild(mana);
        ProgressBar stamina = UiKit.Bar(UiKit.StaminaGold, 18, 412, out Label staminaText, "Endurance  100 / 100");
        box.AddChild(stamina);
        _ = hpText; _ = manaText; _ = staminaText;

        var panel = UiKit.Panel(box);
        _root.AddChild(panel);
        UiKit.Place(panel, Control.LayoutPreset.TopLeft, 28, 24, 470, 194);
    }

    private void BuildMinimap()
    {
        var box = UiKit.VBox(6);
        var titleRow = UiKit.HBox(8);
        titleRow.AddChild(UiKit.Label("ZONE MAP", 22, UiKit.Gold));
        titleRow.AddChild(UiKit.Spacer());
        var zoneName = UiKit.Label(_meta.ZoneName, 18, UiKit.Muted);
        zoneName.VerticalAlignment = VerticalAlignment.Center;
        titleRow.AddChild(zoneName);
        box.AddChild(titleRow);

        _minimap = new MinimapCanvas { CustomMinimumSize = new Vector2(472, 490), SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _minimap.Configure(_mapTexture, _map, _simulation);
        box.AddChild(_minimap);

        var footer = UiKit.Label(_benchmarkMode ? "N ↑ top  •  M: world map  •  blue arrow: camera" : "N ↑ top  •  M: world map  •  blue arrow: you", 15, UiKit.Muted, false);
        footer.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(footer);

        var panel = UiKit.Panel(box);
        _root.AddChild(panel);
        UiKit.Place(panel, Control.LayoutPreset.TopRight, -528, 24, -28, 620);
    }

    private void BuildPerformanceStrip()
    {
        _perfLabel = UiKit.Label("FPS —  •  mobs —  •  draws —", 22, UiKit.Text);
        _perfLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _perfLabel.VerticalAlignment = VerticalAlignment.Center;
        _perfPanel = UiKit.Panel(_perfLabel, UiKit.PanelStyle(UiKit.PanelBg, UiKit.PanelBorder, 22, 1, 8));
        _root.AddChild(_perfPanel);
        UiKit.Place(_perfPanel, Control.LayoutPreset.CenterTop, -640, 24, 640, 82);
        _perfPanel.Visible = !_benchmarkMode;
    }

    private void BuildBenchmarkPanel()
    {
        var box = UiKit.VBox(7);
        _benchTitle = UiKit.Label($"PHASE 0 BENCHMARK  —  {_meta.ZoneName}  —  {_simulation.Count} MOBS", 25, UiKit.Gold);
        _benchTitle.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_benchTitle);

        _benchStatus = UiKit.Label("Preparing fixed benchmark camera...", 21, UiKit.Text);
        _benchStatus.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_benchStatus);

        _benchStats = UiKit.Label("Avg FPS —  •  1% low —  •  Load —  •  Draws —  •  Prims —", 23, UiKit.Text);
        _benchStats.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_benchStats);

        _benchBar = UiKit.Progress(UiKit.Gold, 14, 1440);
        _benchBar.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        _benchBar.Value = 0;
        box.AddChild(_benchBar);

        _benchVerdict = UiKit.Label("Gate: average FPS ≥ 60 and load ≤ 5 s at 3440×1440", 21, UiKit.Muted);
        _benchVerdict.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_benchVerdict);

        _benchPanel = UiKit.Panel(box, UiKit.PanelStyle(UiKit.PanelSolid, UiKit.Gold, 12, 2, 14));
        _root.AddChild(_benchPanel);
        UiKit.Place(_benchPanel, Control.LayoutPreset.CenterTop, -800, 24, 800, 226);
        _benchPanel.Visible = _benchmarkMode;
    }

    private void BuildInfoPanel()
    {
        var box = UiKit.VBox(4);
        string title = _benchmarkMode ? "CAMP CHECK  —  PHASE 0 BENCHMARK SCENE" : "CAMP CHECK  —  PHASE 1  —  PLAYER IN ZONE";
        box.AddChild(UiKit.Label(title, 22, UiKit.Gold));
        string controls = _benchmarkMode
            ? "Fixed orbit camera  •  no input read during the run  •  report is written to benchmark.json"
            : "WASD move  •  Space jump  •  Shift walk  •  Right-drag orbit  •  Wheel zoom  •  M world map";
        box.AddChild(UiKit.Label(controls, 18, UiKit.Text));
        _infoDetails = UiKit.Label("", 17, UiKit.Muted, false);
        box.AddChild(_infoDetails);
        RefreshInfoText();

        var panel = UiKit.Panel(box);
        _root.AddChild(panel);
        UiKit.Place(panel, Control.LayoutPreset.BottomLeft, 28, -154, 1030, -28);
    }

    private void BuildTargetFrame()
    {
        var box = UiKit.VBox(4);
        if (!_benchmarkMode)
        {
            // No targeting system yet in the player slice; do not show a fake target.
            box.AddChild(UiKit.Label("TARGET", 17, UiKit.Muted, false));
            box.AddChild(UiKit.Label("No target", 24, UiKit.Muted, false));
            box.AddChild(UiKit.Label("Targeting comes next", 16, UiKit.Muted, false));
            var emptyPanel = UiKit.Panel(box);
            _root.AddChild(emptyPanel);
            UiKit.Place(emptyPanel, Control.LayoutPreset.BottomRight, -486, -150, -28, -28);
            return;
        }

        var top = UiKit.HBox(8);
        top.AddChild(UiKit.Label("TARGET", 17, UiKit.Muted, false));
        top.AddChild(UiKit.Spacer());
        var lvl = UiKit.Label("LV 5", 17, UiKit.Muted, false);
        top.AddChild(lvl);
        box.AddChild(top);
        box.AddChild(UiKit.Label($"{_meta.Mob.Name}  •  Camp mob", 24, UiKit.Gold));
        ProgressBar bar = UiKit.Bar(UiKit.TargetRed, 24, 428, out Label targetText, "Health  100 / 100");
        box.AddChild(bar);
        _ = targetText;

        var panel = UiKit.Panel(box);
        _root.AddChild(panel);
        UiKit.Place(panel, Control.LayoutPreset.BottomRight, -486, -150, -28, -28);
    }

    private void BuildWorldMapOverlay()
    {
        _worldMapOverlay = new Control { Name = "WorldMapOverlay", Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(_worldMapOverlay);
        _worldMapOverlay.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var dim = new ColorRect { Color = new Color(0.01f, 0.015f, 0.022f, 0.82f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _worldMapOverlay.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        _worldMapOverlay.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var card = new PanelContainer { CustomMinimumSize = new Vector2(2160, 1140) };
        card.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.Gold, 14, 2, 22));
        center.AddChild(card);

        var box = UiKit.VBox(8);
        card.AddChild(box);
        var titleRow = UiKit.HBox(8);
        titleRow.AddChild(UiKit.Label($"WORLD MAP  —  {_meta.ZoneName}", 36, UiKit.Gold));
        titleRow.AddChild(UiKit.Spacer());
        var close = UiKit.Label("M or Esc to close", 22, UiKit.Muted);
        close.VerticalAlignment = VerticalAlignment.Center;
        titleRow.AddChild(close);
        box.AddChild(titleRow);

        _worldMapCanvas = new MinimapCanvas(expanded: true) { CustomMinimumSize = new Vector2(2112, 950), SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _worldMapCanvas.Configure(_mapTexture, _map, _simulation);
        box.AddChild(_worldMapCanvas);

        string arrowLegend = _benchmarkMode ? "Blue arrow = camera" : "Blue arrow = you";
        var legend = UiKit.Label($"{arrowLegend}   •   Gold squares = near skinned mobs   •   Orange squares = far MultiMesh mobs   •   North is up (+Z down)", 20, UiKit.Muted, false);
        legend.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(legend);
    }

    public void SetMobManager(MobManager mobManager)
    {
        Func<int, bool> nearCheck = mobManager.IsMobNear;
        _minimap.SetNearCheck(nearCheck);
        _worldMapCanvas.SetNearCheck(nearCheck);
    }

    /// <summary>Feeds the interactive player's marker to both map canvases (called every frame when playing).</summary>
    public void SetPlayer(Vector3 position, float yaw)
    {
        _minimap.SetPlayer(position, yaw);
        _worldMapCanvas.SetPlayer(position, yaw);
    }

    public void SetLoadSeconds(double seconds)
    {
        _loadSeconds = seconds;
        RefreshInfoText();
    }

    private void RefreshInfoText()
    {
        _infoDetails.Text =
            $"Zone {_meta.ZoneName} ({_meta.ZoneCode})  •  {_meta.Mob.Name} x{_simulation.Count}  •  {_meta.Stats.Cells} cells  •  cache {_loadSeconds:0.00} s  •  {FormatSettings()}";
    }

    public string FormatSettings()
    {
        return $"3440×1440  •  vsync {(_opts.Vsync ? "on" : "off")}  •  shadows {(_opts.Shadows ? "on" : "off")}  •  near≤{_opts.NearLimit}";
    }

    public void SetLive(double fps, int nearCount, int farCount, int drawCalls, int primitives,
        Vector3 cameraPosition, float cameraYaw, Vector3 cameraTarget)
    {
        _fps = fps;
        _nearCount = nearCount;
        _farCount = farCount;
        _drawCalls = drawCalls;
        _primitives = primitives;

        _minimap.SetCamera(cameraPosition, cameraYaw, cameraTarget);
        _worldMapCanvas.SetCamera(cameraPosition, cameraYaw, cameraTarget);

        double now = Time.GetTicksMsec() / 1000.0;
        if (now - _lastTextUpdate >= 0.2)
        {
            _lastTextUpdate = now;
            _perfLabel.Text = $"FPS {_fps:0}  •  mobs {_nearCount + _farCount} (near {_nearCount} / far {_farCount})  •  draws {_drawCalls}  •  prims {_primitives / 1000.0:0.0}K";
        }
        if (now - _lastMapUpdate >= 0.1)
        {
            _lastMapUpdate = now;
            _minimap.QueueRedraw();
            if (_mapExpanded) _worldMapCanvas.QueueRedraw();
        }
    }

    public void UpdateBenchmark(string phase, double progress01, double avgFps, double low1Fps,
        int nearCount, int farCount, int drawCalls, int primitives)
    {
        _benchStatus.Text = phase;
        _benchBar.Value = Math.Clamp(progress01 * 100.0, 0.0, 100.0);
        _benchStats.Text =
            $"Avg FPS {avgFps:0.0}  •  1% low {low1Fps:0.0}  •  Load {_loadSeconds:0.00} s  •  Draws {drawCalls}  •  Prims {primitives / 1000.0:0.0}K  •  mobs {nearCount + farCount} (near {nearCount} / far {farCount})";
    }

    public void ShowBenchmarkResult(BenchmarkResult result)
    {
        _benchmarkComplete = true;
        _benchStatus.Text = result.Passed ? "COMPLETE  —  Go/no-go gate passed" : "COMPLETE  —  Go/no-go gate not met";
        _benchStatus.AddThemeColorOverride("font_color", result.Passed ? UiKit.Good : UiKit.Bad);
        _benchStats.Text =
            $"Avg FPS {result.AvgFps:0.0}  •  1% low {result.Low1Fps:0.0}  •  Load {result.LoadSeconds:0.00} s  •  Draws {result.AvgDrawCalls:0}  •  Prims {result.AvgPrimitives / 1000.0:0.0}K  •  {result.Frames} frames/{result.SampleSeconds:0.00} s";
        _benchBar.Value = 100;
        _benchVerdict.Text =
            $"Gate: avg FPS ≥ 60 (got {result.AvgFps:0.0})   •   load ≤ 5 s (got {result.LoadSeconds:0.00} s)   •   window {result.WindowWidth}×{result.WindowHeight} (need ≥ 3440×1440)";
        _benchVerdict.AddThemeColorOverride("font_color", result.Passed ? UiKit.Good : UiKit.Bad);
        _benchVerdict.AddThemeFontSizeOverride("font_size", 22);
    }

    public void ToggleWorldMap()
    {
        _mapExpanded = !_mapExpanded;
        _worldMapOverlay.Visible = _mapExpanded;
        if (_mapExpanded) _worldMapCanvas.QueueRedraw();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (key.Keycode == Key.M || key.PhysicalKeycode == Key.M)
        {
            ToggleWorldMap();
            GetViewport().SetInputAsHandled();
        }
        else if ((key.Keycode == Key.Escape || key.PhysicalKeycode == Key.Escape) && _mapExpanded)
        {
            ToggleWorldMap();
            GetViewport().SetInputAsHandled();
        }
    }
}

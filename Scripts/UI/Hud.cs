using CampCheck.Game.Characters;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// In-game HUD overlay: player vitals and XP, live target frame, performance strip, benchmark panel,
/// minimap, world map, zone notice and transient messages. All UI is built in code so no theme assets
/// are required. GameplaySession feeds character/target data; benchmark mode keeps the Phase 0 layout.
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

    private PanelContainer _playerPanel = null!;
    private PanelContainer _minimapPanel = null!;
    private PanelContainer _infoPanel = null!;
    private PanelContainer _targetPanel = null!;
    private PanelContainer _toastPanel = null!;
    private Label _playerNameLabel = null!;
    private Label _playerLevelLabel = null!;
    private Label _hpText = null!;
    private Label _manaText = null!;
    private Label _endText = null!;
    private Label _xpText = null!;
    private Label _coinLabel = null!;
    private ProgressBar _hpBar = null!;
    private ProgressBar _manaBar = null!;
    private ProgressBar _endBar = null!;
    private ProgressBar _xpBar = null!;

    private Label _targetTopLabel = null!;
    private Label _targetLevelLabel = null!;
    private Label _targetNameLabel = null!;
    private Label _targetHintLabel = null!;
    private Label _targetHpText = null!;
    private ProgressBar _targetHpBar = null!;

    private Label _toastLabel = null!;
    private CharacterState? _character;
    private int _coinsCopper;

    private double _fps;
    private int _nearCount;
    private int _farCount;
    private int _drawCalls;
    private int _primitives;
    private double _loadSeconds;
    private double _lastTextUpdate;
    private double _lastMapUpdate;
    private double _toastRemaining;
    private bool _benchmarkComplete;
    private bool _mapExpanded;
    private string _zoneNotice = "";
    private string _locationText = "";
    private bool _showFps = true;

    public MinimapCanvas Minimap => _minimap;
    public MinimapCanvas WorldMapCanvas => _worldMapCanvas;
    public Control WorldMapOverlay => _worldMapOverlay;
    public bool WorldMapVisible => _worldMapOverlay.Visible;
    public PanelContainer PlayerPanel => _playerPanel;
    public PanelContainer MinimapPanel => _minimapPanel;
    public PanelContainer PerfPanel => _perfPanel;
    public PanelContainer InfoPanel => _infoPanel;
    public PanelContainer TargetPanel => _targetPanel;
    public bool IsToastVisible => _toastPanel != null && _toastPanel.Visible;
    public string ToastText => _toastLabel?.Text ?? "";
    public string PlayerNameText => _playerNameLabel?.Text ?? "";
    public string TargetNameText => _targetNameLabel?.Text ?? "";
    public string TargetHintText => _targetHintLabel?.Text ?? "";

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
        SetProcess(true);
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
        BuildToast();
        BuildWorldMapOverlay();
    }

    private void BuildPlayerFrame()
    {
        var box = UiKit.VBox(5);
        var nameRow = UiKit.HBox(8);
        _playerNameLabel = UiKit.Label(_benchmarkMode ? "CAMPVANIA" : "ADVENTURER", 28, UiKit.Gold);
        _playerNameLabel.AddThemeFontOverride("font", CourtTheme.Serif());
        nameRow.AddChild(_playerNameLabel);
        nameRow.AddChild(UiKit.Spacer());
        _playerLevelLabel = UiKit.Label(_benchmarkMode ? "HUMAN  •  LV 5" : "—", 18, UiKit.Muted);
        _playerLevelLabel.VerticalAlignment = VerticalAlignment.Center;
        nameRow.AddChild(_playerLevelLabel);
        box.AddChild(nameRow);

        _hpBar = UiKit.Bar(UiKit.HpRed, 24, 0, out Label hpText, "Health  100 / 100");
        box.AddChild(_hpBar);
        _manaBar = UiKit.Bar(UiKit.ManaBlue, 20, 0, out Label manaText, "Mana  100 / 100");
        box.AddChild(_manaBar);
        _endBar = UiKit.Bar(UiKit.StaminaGold, 18, 0, out Label staminaText, "Endurance  100 / 100");
        box.AddChild(_endBar);
        _hpText = hpText;
        _manaText = manaText;
        _endText = staminaText;

        if (!_benchmarkMode)
        {
            _xpBar = UiKit.Progress(new Color("9d6bd5"), 8, 0);
            box.AddChild(_xpBar);
            var footer = UiKit.HBox(6);
            _xpText = UiKit.Label("XP —", 14, UiKit.Muted, false);
            footer.AddChild(_xpText);
            footer.AddChild(UiKit.Spacer());
            _coinLabel = UiKit.Label("0c", 14, UiKit.Gold, false);
            footer.AddChild(_coinLabel);
            box.AddChild(footer);
        }

        _playerPanel = UiKit.Panel(box, UiKit.PanelStyle(new Color("090810e8"), CourtTheme.Brass, 4, 1, 14));
        _playerPanel.AddThemeStyleboxOverride("panel", CourtTheme.Heraldry(false));
        _root.AddChild(_playerPanel);
        UiKit.Place(_playerPanel, Control.LayoutPreset.TopLeft, 28, 24, 470, _benchmarkMode ? 194 : 244);
    }

    private void BuildMinimap()
    {
        var box = UiKit.VBox(6);
        var titleRow = UiKit.HBox(8);
        titleRow.AddChild(CourtTheme.Heading("Zone Map", 24));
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

        _minimapPanel = UiKit.Panel(box, UiKit.PanelStyle(new Color("090810e8"), CourtTheme.Brass, 4, 1, 14));
        _root.AddChild(_minimapPanel);
        var trim = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        _minimapPanel.AddChild(trim);
        var border = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        trim.AddChild(border);
        UiKit.Place(border,Control.LayoutPreset.FullRect,-14,-14,14,14);
        CourtTheme.Frame(border);
        UiKit.Place(_minimapPanel, Control.LayoutPreset.TopRight, -528, 24, -28, 620);
    }

    private void BuildPerformanceStrip()
    {
        _perfLabel = UiKit.Label("FPS —  •  mobs —  •  draws —", 22, UiKit.Text);
        _perfLabel.AddThemeFontSizeOverride("font_size", 16);
        _perfLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _perfLabel.VerticalAlignment = VerticalAlignment.Center;
        _perfPanel = UiKit.Panel(_perfLabel, UiKit.PanelStyle(new Color("080711b0"), CourtTheme.Brass, 3, 1, 6));
        _root.AddChild(_perfPanel);
        UiKit.Place(_perfPanel, Control.LayoutPreset.CenterTop, -82, 16, 82, 54);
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
        var box = UiKit.VBox(3);
        // Gameplay has no bottom-left controls or diagnostics panel. Controls live in
        // Escape > Options > Controls and the zone/diagnostic details were removed on request.
        if (_benchmarkMode)
        {
            box.AddChild(UiKit.Label("CAMP CHECK  —  PHASE 0 BENCHMARK SCENE", 22, UiKit.Gold));
            box.AddChild(UiKit.Label("Fixed orbit camera  •  no input read during the run  •  report is written to benchmark.json", 18, UiKit.Text));
        }
        _infoDetails = UiKit.Label("", 16, UiKit.Muted, false);
        box.AddChild(_infoDetails);
        RefreshInfoText();

        _infoPanel = UiKit.Panel(box);
        _root.AddChild(_infoPanel);
        UiKit.Place(_infoPanel, Control.LayoutPreset.BottomLeft, 28, _benchmarkMode ? -154 : -176, _benchmarkMode ? 1030 : 1120, -28);
        _infoPanel.Visible = _benchmarkMode;
    }

    private void BuildTargetFrame()
    {
        var box = UiKit.VBox(6);
        box.Alignment = BoxContainer.AlignmentMode.Center;
        var top = UiKit.HBox(8);
        _targetTopLabel = UiKit.Label("TARGET", 17, UiKit.Muted, false);
        top.AddChild(_targetTopLabel);
        top.AddChild(UiKit.Spacer());
        _targetLevelLabel = UiKit.Label("", 17, UiKit.Muted, false);
        top.AddChild(_targetLevelLabel);
        box.AddChild(top);

        if (_benchmarkMode)
        {
            box.AddChild(UiKit.Label($"{_meta.Mob.Name}  •  Camp mob", 24, UiKit.Gold));
            ProgressBar bar = UiKit.Bar(UiKit.TargetRed, 24, 428, out Label targetText, "Health  100 / 100");
            box.AddChild(bar);
            _ = targetText;
            _targetPanel = UiKit.Panel(box, UiKit.PanelStyle(new Color("090810e8"), CourtTheme.Brass, 4, 1, 14));
            _root.AddChild(_targetPanel);
            UiKit.Place(_targetPanel, Control.LayoutPreset.BottomRight, -486, -150, -28, -28);
            return;
        }

        _targetNameLabel = CourtTheme.Heading("No target", 24);
        box.AddChild(_targetNameLabel);
        _targetHpBar = UiKit.Bar(UiKit.TargetRed, 24, 0, out Label hpText, "Health  100 / 100");
        _targetHpBar.Visible = false;
        box.AddChild(_targetHpBar);
        _targetHpText = hpText;
        _targetHintLabel = UiKit.Label("Tab: next target  •  Click: select  •  Q / F: attack", 14, UiKit.Muted, false);
        _targetHintLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        // Control hints are not shown in the world HUD; they live in Escape > Options > Controls.
        _targetHintLabel.Visible = _benchmarkMode;
        box.AddChild(_targetHintLabel);

        _targetPanel = UiKit.Panel(box, UiKit.PanelStyle(new Color("090810e8"), CourtTheme.Brass, 4, 1, 14));
        _targetPanel.AddThemeStyleboxOverride("panel", CourtTheme.Heraldry(true));
        _root.AddChild(_targetPanel);
        UiKit.Place(_targetPanel, Control.LayoutPreset.BottomRight, -486, -176, -28, -28);
    }

    private void BuildToast()
    {
        _toastLabel = CourtTheme.Heading("", 21);
        _toastLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _toastLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _toastPanel = UiKit.Panel(_toastLabel, UiKit.PanelStyle(new Color("110d1be8"), CourtTheme.Brass, 2, 1, 10));
        _root.AddChild(_toastPanel);
        UiKit.Place(_toastPanel, Control.LayoutPreset.CenterBottom, -555, -326, 555, -232);
        _toastPanel.Visible = false;
        _toastPanel.MouseFilter = Control.MouseFilterEnum.Ignore;
    }

    private void BuildWorldMapOverlay()
    {
        _worldMapOverlay = new Control { Name = "WorldMapOverlay", Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore };
        var mapLayer = new CanvasLayer { Layer=18 };
        AddChild(mapLayer);
        mapLayer.AddChild(_worldMapOverlay);
        _worldMapOverlay.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var card = new PanelContainer { CustomMinimumSize = new Vector2(2160, 1140) };
        card.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.Gold, 14, 2, 22));
        Folio.At(_worldMapOverlay,card,0,0,2160,1140);

        var box = UiKit.VBox(8);
        card.AddChild(box);
        _ = new FloatingPanel(_worldMapOverlay,card,"map",.56f,new(.5f,.4f));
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

    /// <summary>Returns the HUD panels for the UI edit mode (K).</summary>
    public List<(string Id, string DisplayName, Control Control)> GetEditablePanels()
    {
        var list = new List<(string, string, Control)>
        {
            ("hud_player", "Player Frame", _playerPanel),
            ("hud_minimap", "Minimap", _minimapPanel),
            ("hud_info", "Help / Info Panel", _infoPanel),
            ("hud_target", "Target Frame", _targetPanel),
        };
        if (!_benchmarkMode) list.Add(("hud_perf", "Performance Strip", _perfPanel));
        if (_toastPanel != null) list.Add(("hud_toast", "Message Toast", _toastPanel));
        return list;
    }

    internal void EnableWindowHandles()
    {
        FloatingPanel.AttachHud(_playerPanel,"player",.88f);
        FloatingPanel.AttachHud(_targetPanel,"target",.88f);
        FloatingPanel.AttachHud(_minimapPanel,"minimap",.76f);
        FloatingPanel.AttachHud(_perfPanel,"fps",.87f);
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

    /// <summary>Binds the HUD player frame to the gameplay character.</summary>
    public void SetCharacter(CharacterState? character)
    {
        _character = character;
        if (character == null || _benchmarkMode) return;
        _playerNameLabel.Text = character.Name;
        _playerLevelLabel.Text = $"{character.RaceName}  •  {character.ClassName}  •  LV {character.Level}";
        RefreshVitals();
    }

    public void SetLocation(string zoneName, string city, string guildHall)
    {
        _locationText = string.IsNullOrWhiteSpace(city) ? zoneName : $"{zoneName} ({city})";
        if (!string.IsNullOrWhiteSpace(guildHall)) _locationText += $"  •  {guildHall}";
        RefreshInfoText();
    }

    public void SetZoneNotice(string notice)
    {
        _zoneNotice = notice ?? "";
        RefreshInfoText();
    }

    public void SetShowFps(bool show)
    {
        _showFps = show;
        if (!_benchmarkMode) _perfPanel.Visible = show;
    }

    public void SetUiScale(int percent)
    {
        float scale = Mathf.Clamp(percent, 75, 150) / 100f;
        _root.Scale = Vector2.One * scale;
        _root.PivotOffset = Vector2.Zero;
    }

    public void RefreshVitals(int coinsCopper = -1)
    {
        if (coinsCopper >= 0) _coinsCopper = coinsCopper;
        if (_character == null || _benchmarkMode) return;
        CharacterState c = _character;
        _hpBar.MaxValue = Math.Max(1, c.MaxHp);
        _hpBar.Value = Math.Clamp(c.Hp, 0, c.MaxHp);
        _hpText.Text = $"Health  {c.Hp} / {c.MaxHp}";
        _manaBar.MaxValue = Math.Max(1, c.MaxMana);
        _manaBar.Value = Math.Clamp(c.Mana, 0, c.MaxMana);
        _manaText.Text = $"Mana  {c.Mana} / {c.MaxMana}";
        _endBar.MaxValue = Math.Max(1, c.MaxEndurance);
        _endBar.Value = Math.Clamp(c.Endurance, 0, c.MaxEndurance);
        _endText.Text = $"Endurance  {c.Endurance} / {c.MaxEndurance}";
        if (_xpBar != null)
        {
            _xpBar.Value = Math.Clamp(c.ExperienceIntoLevel / (double)Math.Max(1, c.ExperienceSpanForLevel) * 100.0, 0, 100);
            _xpText.Text = c.Level >= CharacterState.MaxLevel
                ? "XP  MAX LEVEL"
                : $"XP  {c.ExperienceIntoLevel:N0} / {c.ExperienceSpanForLevel:N0}  ({c.Level})";
        }
        if (_coinLabel != null) _coinLabel.Text = FormatCoins(_coinsCopper);
        _playerNameLabel.Text = c.Name;
        _playerLevelLabel.Text = $"{c.RaceName}  •  {c.ClassName}  •  LV {c.Level}";
    }

    public static string FormatCoins(int copper)
    {
        copper = Math.Max(0, copper);
        int plat = copper / 1000;
        int gold = copper / 100 % 10;
        int silver = copper / 10 % 10;
        int cp = copper % 10;
        if (plat > 0) return $"{plat}p {gold}g {silver}s {cp}c";
        if (gold > 0) return $"{gold}g {silver}s {cp}c";
        if (silver > 0) return $"{silver}s {cp}c";
        return $"{cp}c";
    }

    /// <summary>Updates the target frame. Pass null to clear the target.</summary>
    public void SetTargetInfo(string? name, int level, int hp, int maxHp, bool attackable, bool isNpc)
    {
        if (_benchmarkMode || _targetNameLabel == null) return;
        if (string.IsNullOrWhiteSpace(name))
        {
            _targetTopLabel.Text = "TARGET";
            _targetLevelLabel.Text = "";
            _targetNameLabel.Text = "No target";
            _targetNameLabel.AddThemeColorOverride("font_color", UiKit.Muted);
            _targetHpBar.Visible = false;
            _targetHpText.Text = "";
            _targetHintLabel.Text = "Tab: next target  •  Click: select  •  Q / F: attack";
            _targetHintLabel.AddThemeColorOverride("font_color", UiKit.Muted);
            return;
        }
        _targetTopLabel.Text = isNpc ? "TARGET  •  NPC" : "TARGET  •  MOB";
        _targetLevelLabel.Text = $"LV {level}";
        _targetNameLabel.Text = name;
        _targetNameLabel.AddThemeColorOverride("font_color", attackable ? new Color("ffa683") : UiKit.Good);
        _targetHpBar.Visible = true;
        _targetHpBar.MaxValue = Math.Max(1, maxHp);
        _targetHpBar.Value = Math.Clamp(hp, 0, maxHp);
        _targetHpText.Text = $"Health  {Math.Max(0, hp)} / {maxHp}";
        _targetHintLabel.Text = attackable
            ? "Q / F: auto-attack  •  1-0: abilities  •  H: talk if NPC"
            : "H: talk  •  Tab: next target";
        _targetHintLabel.AddThemeColorOverride("font_color", UiKit.Text);
    }

    public void ShowMessage(string text, double seconds = 5.0)
    {
        if (_toastLabel == null || string.IsNullOrWhiteSpace(text)) return;
        _toastLabel.Text = text;
        _toastRemaining = Math.Max(1.0, seconds);
        _toastPanel.Visible = true;
    }

    private void RefreshInfoText()
    {
        string line = $"Zone {_meta.ZoneName} ({_meta.ZoneCode})";
        if (!string.IsNullOrWhiteSpace(_locationText)) line = _locationText;
        line += $"  •  {_meta.Mob.Name} x{_simulation.Count}  •  {_meta.Stats.Cells} cells  •  cache {_loadSeconds:0.00} s";
        if (!string.IsNullOrWhiteSpace(_zoneNotice)) line += $"  •  {_zoneNotice}";
        _infoDetails.Text = line;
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
            _perfLabel.Text = !_benchmarkMode ? $"FPS  {_fps:0}" : $"FPS {_fps:0}  •  mobs {_nearCount + _farCount} (near {_nearCount} / far {_farCount})  •  draws {_drawCalls}  •  prims {_primitives / 1000.0:0.0}K";
        }
        if (now - _lastMapUpdate >= 0.1)
        {
            _lastMapUpdate = now;
            _minimap.QueueRedraw();
            if (_mapExpanded) _worldMapCanvas.QueueRedraw();
        }
    }

    public override void _Process(double delta)
    {
        if (_toastRemaining > 0.0)
        {
            _toastRemaining -= delta;
            if (_toastRemaining <= 0.0 && _toastPanel != null) _toastPanel.Visible = false;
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
}

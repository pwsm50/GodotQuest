using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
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
    private PlayerFrame? _vitals;

    private PlayerFrame _target = null!, _targetOfTarget = null!;
    private ExtendedTargets _extended = null!;
    private EffectStrip _buffs = null!, _debuffs = null!;
    private SongRow _songs = null!;
    private CharacterState? _character;
    private string? _assets;
    public event Action<string>? ExtendedTargetSelected;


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
    public string PlayerNameText => _vitals?.DisplayName ?? (_benchmarkMode ? "CAMPVANIA" : "");
    public string TargetNameText => _target?.DisplayName ?? "";
    public string TargetHintText => "";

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
        BuildWorldMapOverlay();
    }

    private void BuildPlayerFrame()
    {
        if (!_benchmarkMode)
        {
            _playerPanel = _vitals = new PlayerFrame();
            _root.AddChild(_playerPanel);
            UiKit.Place(_playerPanel, Control.LayoutPreset.TopLeft, 28, 24, 484, 136);
            return;
        }
        var box = UiKit.VBox(5);
        var nameRow = UiKit.HBox(8);
        var name = UiKit.Label("CAMPVANIA", 28, UiKit.Gold);
        name.AddThemeFontOverride("font", CourtTheme.Serif());
        nameRow.AddChild(name);
        nameRow.AddChild(UiKit.Spacer());
        nameRow.AddChild(UiKit.Label("HUMAN  •  LV 5", 18, UiKit.Muted));
        box.AddChild(nameRow);
        box.AddChild(UiKit.Bar(UiKit.HpRed, 24, 0, out _, "Health  100 / 100"));
        box.AddChild(UiKit.Bar(UiKit.ManaBlue, 20, 0, out _, "Mana  100 / 100"));
        box.AddChild(UiKit.Bar(UiKit.StaminaGold, 18, 0, out _, "Endurance  100 / 100"));
        _playerPanel = UiKit.Panel(box);
        _playerPanel.AddThemeStyleboxOverride("panel", CourtTheme.Heraldry(false));
        _root.AddChild(_playerPanel);
        UiKit.Place(_playerPanel, Control.LayoutPreset.TopLeft, 28, 24, 470, 194);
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
            box.AddChild(UiKit.Label("EVERQUEST  —  PHASE 0 BENCHMARK SCENE", 22, UiKit.Gold));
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
        if (_benchmarkMode)
        {
            var box=UiKit.VBox(6);
            box.AddChild(UiKit.Label("TARGET",17,UiKit.Muted,false));
            box.AddChild(UiKit.Label($"{_meta.Mob.Name}  •  Camp mob",24,UiKit.Gold));
            box.AddChild(UiKit.Bar(UiKit.TargetRed,24,428,out _,"Health  100 / 100"));
            _targetPanel=UiKit.Panel(box,UiKit.PanelStyle(new Color("090810e8"),CourtTheme.Brass,2,1,10));
            _root.AddChild(_targetPanel);
            UiKit.Place(_targetPanel,Control.LayoutPreset.BottomRight,-486,-150,-28,-28);
            return;
        }
        _targetPanel=_target=new PlayerFrame("target");
        _targetOfTarget=new PlayerFrame("targetOfTarget");
        _root.AddChild(_target);
        _root.AddChild(_targetOfTarget);
        UiKit.Place(_target,Control.LayoutPreset.BottomRight,-484,-266,-28,-154);
        UiKit.Place(_targetOfTarget,Control.LayoutPreset.BottomRight,-484,-144,-28,-32);
        _target.ShowUnit("No target",0,0);
        _targetOfTarget.ShowUnit("No target of target",0,0);
        _extended=new ExtendedTargets();
        _extended.Selected+=id=>ExtendedTargetSelected?.Invoke(id);
        _root.AddChild(_extended);
        UiKit.Place(_extended,Control.LayoutPreset.CenterRight,-348,-24,-28,20);
        _buffs=Folio.At(_root,new EffectStrip(false),28,152,48,48);
        _buffs.Removed+=id=>_character?.RemoveEffect(id);
        _debuffs=Folio.At(_root,new EffectStrip(true),28,210,48,48);
        _songs=new SongRow();
        _root.AddChild(_songs);
        // Just above the cast bar.
        UiKit.Place(_songs,Control.LayoutPreset.CenterBottom,-SongRow.MinWidth/2,-170-SongRow.RowHeight,SongRow.MinWidth/2,-170);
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
        if (!_benchmarkMode)
        {
            list.Add(("hud_perf","Performance Strip",_perfPanel));
            list.Add(("hud_target_of_target","Target of Target",_targetOfTarget));
            list.Add(("hud_extended","Extended Targets",_extended));
            list.Add(("hud_buffs","Buffs",_buffs));
            list.Add(("hud_debuffs","Debuffs",_debuffs));
            list.Add(("hud_songs","Bard Songs",_songs));
        }
        return list;
    }

    internal void EnableWindowHandles()
    {
        FloatingPanel.AttachHud(_playerPanel,"player",.88f);
        FloatingPanel.AttachHud(_targetPanel,"target",.88f);
        FloatingPanel.AttachHud(_targetOfTarget,"targetOfTarget",.88f);
        FloatingPanel.AttachHud(_extended,"extended",.88f);
        FloatingPanel.AttachHud(_buffs,"buffs",.88f);
        FloatingPanel.AttachHud(_debuffs,"debuffs",.88f);
        FloatingPanel.AttachHud(_songs,"songs",1f);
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
    public void SetCharacter(CharacterState character, string? assets = null)
    {
        _character=character;
        _assets=assets;
        _vitals?.Bind(character,assets);
    }
    public void SetAutoAttack(bool enabled) => _vitals?.SetAutoAttack(enabled);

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

    public void RefreshVitals()
    {
        _vitals?.Refresh();
        if (_benchmarkMode || _character==null) return;
        _buffs.Sync(_character.ActiveEffects);
        _debuffs.Sync(_character.ActiveEffects);
    }

    internal SongRow Songs => _songs;
    internal void UpdateSongs(IReadOnlyList<SongStatus> songs)
    {
        if (!_benchmarkMode) _songs.Sync(songs);
    }

    public static string FormatCoins(int copper) => CampCheck.Game.Items.Currency.Format(copper);

    internal void UpdateTargets(SpawnedNpc? npc, CombatMob? mob, CombatEngine combat, ContentWorldRenderer actors, bool self, CharacterState? bot=null)
    {
        if (_benchmarkMode) return;
        _extended.Sync(combat.OwnFights(),mob);
        if (self)
            _target.ShowUnit(combat.Player.Name,combat.Player.Hp,combat.Player.MaxHp,
                effects:combat.Player.ActiveEffects,player:combat.Player,assets:_assets);
        else if(bot!=null)
            _target.ShowUnit(bot.Name,bot.Hp,bot.MaxHp,effects:bot.ActiveEffects,player:bot,assets:_assets);
        else if (npc is {IsAlive:true})
            _target.ShowUnit(npc.Name,mob?.Hp??npc.CurrentHp,mob?.MaxHp??npc.MaxHp,actors.PortraitModel(npc.Id),mob?.Effects);
        else _target.ShowUnit("No target",0,0);

        if (mob?.Holder is {} other && ExtendedTargets.Engaged(mob))
        {
            if (mob.AggroPet && other.Pet is {IsAlive:true} pet) _targetOfTarget.ShowUnit(pet.Name,pet.Hp,pet.MaxHp);
            else _targetOfTarget.ShowUnit(other.Player.Name,other.Player.Hp,other.Player.MaxHp,player:other.Player,assets:_assets);
        }
        else if (mob!=null && ExtendedTargets.Engaged(mob) && combat.Player.IsAlive)
        {
            if (mob.AggroPet && combat.Pet is {IsAlive:true} pet)
                _targetOfTarget.ShowUnit(pet.Name,pet.Hp,pet.MaxHp);
            else
                _targetOfTarget.ShowUnit(combat.Player.Name,combat.Player.Hp,combat.Player.MaxHp,player:combat.Player,assets:_assets);
        }
        else _targetOfTarget.ShowUnit("No target of target",0,0);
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

using CampCheck.Game.Characters;
using CampCheck.Game.Tracking;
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
public partial class Hud : CanvasLayer, ILook
{
    private readonly ZoneCacheMeta _meta;
    private readonly WorldSession? _session;
    private readonly IReadOnlyList<ZoneMapView.Place> _places;
    private readonly MobSimulation _simulation;
    private readonly CmdLineOptions _opts;
    private readonly bool _benchmarkMode;

    private Control _root = null!;
    private MiniMap _minimap = null!;
    private MapWindow _worldMap = null!;
    private CompassBar? _compass;
    private Vector3 _markPosition;
    private float _markYaw;
    private bool _marked;
    private ulong _lastMapText, _lastSky;
    private readonly OpenSky _openSky = new();
    internal OpenSky OpenSky => _openSky;
    private Label _perfLabel = null!;
    private Label _infoDetails = null!;
    private Label _benchTitle = null!;
    private Label _benchStatus = null!;
    private Label _benchStats = null!;
    private Label _benchVerdict = null!;
    private Gauge _benchBar = null!;
    private PanelContainer _perfPanel = null!;
    private PanelContainer _benchPanel = null!;

    private PanelContainer _playerPanel = null!;
    private PanelContainer _infoPanel = null!;
    private PanelContainer _targetPanel = null!;
    private PlayerFrame? _vitals;

    internal PetWindow Pet { get; private set; } = null!;
    internal ExperienceWindow Experience { get; private set; } = null!;
    internal CastBar Cast { get; private set; } = null!;
    internal LevelUpOverlay LevelUp { get; private set; } = null!;
    internal OmenOverlay Omen { get; private set; } = null!;
    internal OptionsButton Options { get; private set; } = null!;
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
    private bool _benchmarkComplete;
    private string _zoneNotice = "";
    private string _locationText = "";
    private bool _showFps = true;

    internal MiniMap Minimap => _minimap;
    internal MapWindow WorldMap => _worldMap;
    internal CompassBar? Compass => _compass;
    public Control WorldMapOverlay => _worldMap;
    public bool WorldMapVisible => _worldMap.Visible;
    public PanelContainer PlayerPanel => _playerPanel;
    public PanelContainer PerfPanel => _perfPanel;
    public PanelContainer InfoPanel => _infoPanel;
    public PanelContainer TargetPanel => _targetPanel;
    public string PlayerNameText => _vitals?.DisplayName ?? (_benchmarkMode ? "CAMPVANIA" : "");
    public string TargetNameText => _target?.DisplayName ?? "";
    public string TargetHintText => "";

    internal Hud(ZoneCacheMeta meta, WorldSession? session, IReadOnlyList<ZoneMapView.Place> places, MobSimulation simulation,
        CmdLineOptions opts, bool benchmarkMode, double loadSeconds)
    {
        Layer = 10;
        _meta = meta;
        _session = session;
        _places = places;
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
        if (!_benchmarkMode) BuildCompass();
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
        box.AddChild(UiKit.Bar(GaugeKind.Health, 24, 0, "Health  100 / 100"));
        box.AddChild(UiKit.Bar(GaugeKind.Mana, 20, 0, "Mana  100 / 100"));
        box.AddChild(UiKit.Bar(GaugeKind.Stamina, 18, 0, "Endurance  100 / 100"));
        _playerPanel = UiKit.Panel(box);
        _playerPanel.AddThemeStyleboxOverride("panel", CourtTheme.Heraldry(false));
        _root.AddChild(_playerPanel);
        UiKit.Place(_playerPanel, Control.LayoutPreset.TopLeft, 28, 24, 470, 194);
    }

    private void BuildMinimap()
    {
        _minimap = new MiniMap(_meta.ZoneName);
        _root.AddChild(_minimap);
        UiKit.Place(_minimap, Control.LayoutPreset.TopRight, -28 - MiniMap.Side, 20, -28, 20 + MiniMap.Side + MiniMap.Below);
    }

    private void BuildCompass()
    {
        _compass = new CompassBar();
        _root.AddChild(_compass);
        // Below the frame rate, which sits at the very top.
        UiKit.Place(_compass, Control.LayoutPreset.CenterTop, -CompassBar.Wide / 2, 62, CompassBar.Wide / 2, 62 + CompassBar.High);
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

        _benchBar = UiKit.Progress(GaugeKind.Progress, 14, 1440);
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
            box.AddChild(UiKit.Bar(GaugeKind.Health,24,428,"Health  100 / 100"));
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
        Pet=new PetWindow();
        _root.AddChild(Pet);
        UiKit.Place(Pet,Control.LayoutPreset.TopLeft,28,278,28+PetWindow.Wide,278+PetWindow.High);
        Experience=new ExperienceWindow();
        _root.AddChild(Experience);
        // Clear of three rows of hotbar.
        UiKit.Place(Experience,Control.LayoutPreset.CenterBottom,-ExperienceWindow.Wide/2,-180-ExperienceWindow.High,ExperienceWindow.Wide/2,-180);
        _songs=new SongRow();
        _root.AddChild(_songs);
        // Just above the experience bar.
        UiKit.Place(_songs,Control.LayoutPreset.CenterBottom,-SongRow.MinWidth/2,-215-SongRow.RowHeight,SongRow.MinWidth/2,-215);
        Cast=new CastBar();
        _root.AddChild(Cast);
        // Clear of the songs, and of player and target frames next to each other.
        UiKit.Place(Cast,Control.LayoutPreset.CenterBottom,-CastBar.Wide/2,-450-CastBar.High,CastBar.Wide/2,-450);
        // Behind everything else up here.
        Omen=new OmenOverlay();
        _root.AddChild(Omen);
        _root.MoveChild(Omen,0);
        LevelUp=new LevelUpOverlay();
        _root.AddChild(LevelUp);
        // Below the compass.
        UiKit.Place(LevelUp,Control.LayoutPreset.CenterTop,-LevelUpOverlay.Wide/2,130,LevelUpOverlay.Wide/2,230);
        Options=new OptionsButton();
        _root.AddChild(Options);
        UiKit.Place(Options,Control.LayoutPreset.BottomRight,-OptionsButton.Side-12,-OptionsButton.Side-12,-12,-12);
    }

    private void BuildWorldMapOverlay()
    {
        var mapLayer = new CanvasLayer { Layer=18 };
        AddChild(mapLayer);
        string city = _places.Count == 1 ? _places[0].Name : "";
        _worldMap = new MapWindow(mapLayer, _meta.ZoneName, city, ToggleWorldMap);
        _worldMap.Picked += id => TrailPicked?.Invoke(id);
        _minimap.Picked += id => TrailPicked?.Invoke(id);
        _worldMap.WaypointPicked += place => WaypointPicked?.Invoke(place);
        _worldMap.NoGround += () => NoGround?.Invoke();
        _minimap.WaypointCleared += () => WaypointPicked?.Invoke(null);
    }

    /// <summary>A creature picked on a map or in the list, or null to let go of it.</summary>
    internal event Action<string?>? TrailPicked;

    /// <summary>A place chosen on the map, or null to clear the waypoint.</summary>
    internal event Action<WaypointPlace?>? WaypointPicked;
    /// <summary>A waypoint was wanted where the zone has no ground.</summary>
    internal event Action? NoGround;

    internal void SetWaypoint(Waypoint waypoint)
    {
        _compass?.SetWaypoint(waypoint);
        _minimap.View.SetWaypoint(waypoint);
        _worldMap.View.SetWaypoint(waypoint);
    }

    /// <summary>Both maps mark the creature that is targeted.</summary>
    internal void SetTarget(Func<Game.Content.SpawnedNpc?> targeted)
    {
        _minimap.View.SetTarget(targeted);
        _worldMap.View.SetTarget(targeted);
    }

    internal void SetTombstones(Tombstones tombstones)
    {
        _minimap.View.SetTombstones(tombstones);
        _worldMap.View.SetTombstones(tombstones);
    }

    void ILook.ReadLook() => _tracker?.Turn(!MapChrome.Chosen("off"));
    private Tracker? _tracker;

    /// <summary>Both maps show what this tracker finds.</summary>
    internal void SetTracker(Tracker tracker)
    {
        _tracker = tracker;
        tracker.Turn(!MapChrome.Chosen("off"));
        tracker.Turned += on => MapChrome.Choose("off", !on);
        _compass?.SetTracker(tracker);
        _minimap.SetTracker(tracker);
        _worldMap.SetTracker(tracker);
    }

    internal void SetWho(string name, int level, string profession) => _worldMap.SetWho(name, level, profession);

    /// <summary>Returns the HUD panels for the UI edit mode (K).</summary>
    public List<(string Id, string DisplayName, Control Control)> GetEditablePanels()
    {
        var list = new List<(string, string, Control)>
        {
            ("hud_player", "Player Frame", _playerPanel),
            ("hud_minimap", "Minimap", _minimap),
            ("hud_info", "Help / Info Panel", _infoPanel),
            ("hud_target", "Target Frame", _targetPanel),
        };
        if (!_benchmarkMode)
        {
            list.Add(("hud_compass","Compass",_compass!));
            list.Add(("hud_perf","Performance Strip",_perfPanel));
            list.Add(("hud_target_of_target","Target of Target",_targetOfTarget));
            list.Add(("hud_extended","Extended Targets",_extended));
            list.Add(("hud_buffs","Buffs",_buffs));
            list.Add(("hud_debuffs","Debuffs",_debuffs));
            list.Add(("hud_songs","Bard Songs",_songs));
            list.Add(("hud_pet","Pet",Pet));
            list.Add(("hud_experience","Experience",Experience));
            list.Add(("hud_cast","Cast Bar",Cast));
            list.Add(("hud_levelup","Level Up",LevelUp));
            list.Add(("hud_options","Options Button",Options));
        }
        return list;
    }

    internal void EnableWindowHandles()
    {
        FloatingPanel.AttachHud(_playerPanel,"player",.88f,free:PlayerFrame.Free);
        FloatingPanel.AttachHud(_targetPanel,"target",.88f,free:PlayerFrame.Free);
        FloatingPanel.AttachHud(_targetOfTarget,"targetOfTarget",.88f,free:PlayerFrame.Free);
        FloatingPanel.AttachHud(_extended,"extended",.88f,free:_extended.Free);
        FloatingPanel.AttachHud(_buffs,"buffs",.88f);
        FloatingPanel.AttachHud(_debuffs,"debuffs",.88f);
        FloatingPanel.AttachHud(_songs,"songs",1f);
        FloatingPanel.AttachHud(Pet,"pet",.88f,clicked:_=>PetPicked?.Invoke());
        FloatingPanel.AttachHud(_minimap,"minimap",.8f,_minimap.Grip,_=>_minimap.PickPointed());
        Experience.EnableHandles();
        Cast.EnableHandles();
        LevelUp.EnableHandles();
        Options.EnableHandles();
        if (_compass != null) FloatingPanel.AttachHud(_compass,"compass",.8f);
        FloatingPanel.AttachHud(_perfPanel,"fps",.87f);
    }

    /// <summary>A click on the pet's window, beside its buttons.</summary>
    internal event Action? PetPicked;

    public void SetMobManager(MobManager mobManager)
    {
    }

    /// <summary>Feeds the interactive player's marker to both map canvases (called every frame when playing).</summary>
    public void SetPlayer(Vector3 position, float yaw)
    {
        _markPosition = position;
        _markYaw = yaw;
        _marked = true;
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

    private float? _uiScale;
    public void SetUiScale(int percent)
    {
        float scale = Mathf.Clamp(percent, 75, 150) / 100f;
        _root.PivotOffset = Vector2.Zero;
        bool first = _uiScale == null;
        _uiScale = scale;
        if (_root.Scale.X == scale) return;
        _root.Scale = Vector2.One * scale;
        // However large the windows are drawn, together they have the whole screen.
        _root.AnchorRight = _root.AnchorBottom = 1f / scale;
        // Windows outside of the HUD keep their size, so those that are snapped to each other have to agree again.
        if (!first) Callable.From(WindowSnap.Refit).CallDeferred();
    }

    private Gauge? _breath;

    /// <summary>What is left of the breath under water, from one to nothing. Null above it.</summary>
    internal void SetBreath(float? left)
    {
        if (_breath == null)
        {
            if (left == null) return;
            _breath = UiKit.Bar(GaugeKind.Breath, 22, 360, "Breath");
            _breath.Name = "Breath";
            _breath.MaxValue = 1;
            _root.AddChild(_breath);
            UiKit.Place(_breath, Control.LayoutPreset.CenterTop, -180, 170, 180, 192);
        }
        _breath.Visible = left != null;
        if (left is { } part) _breath.Value = part;
    }

    public void RefreshVitals()
    {
        _vitals?.Refresh();
        if (_benchmarkMode || _character==null) return;
        Experience.Sync(_character);
        _buffs.Sync(_character.ActiveEffects);
        _debuffs.Sync(_character.ActiveEffects);
    }

    internal SongRow Songs => _songs;
    internal void UpdateSongs(IReadOnlyList<SongStatus> songs)
    {
        if (!_benchmarkMode) _songs.Sync(songs);
    }

    public static string FormatCoins(int copper) => CampCheck.Game.Items.Currency.Format(copper);

    internal void UpdateTargets(SpawnedNpc? npc, CombatMob? mob, CombatEngine combat, ContentWorldRenderer actors, bool self, CharacterState? bot=null, PetState? targetPet=null)
    {
        if (_benchmarkMode) return;
        Pet.Show(combat.Pet);
        _extended.Sync(combat.OwnFights(),mob);
        // The same colors as the highlight of a target: how hard it is for this character.
        Color Con(int level) => ContentWorldRenderer.ColorOf(Game.Combat.Experience.Con(combat.Player.Level,level));
        if (self)
            _target.ShowUnit(combat.Player.Name,combat.Player.Hp,combat.Player.MaxHp,
                effects:combat.Player.ActiveEffects,player:combat.Player,assets:_assets,level:combat.Player.Level);
        else if(bot!=null)
            _target.ShowUnit(bot.Name,bot.Hp,bot.MaxHp,effects:bot.ActiveEffects,player:bot,assets:_assets,level:bot.Level,levelColor:Con(bot.Level));
        else if (npc is {IsAlive:true})
            _target.ShowUnit(npc.Name,mob?.Hp??npc.CurrentHp,mob?.MaxHp??npc.MaxHp,actors.PortraitModel(npc.Id),mob?.Effects??targetPet?.Shown.ToList(),
                level:npc.Def.Level,levelColor:Con(npc.Def.Level),nameColor:npc.IsPlayer ? null : Con(npc.Def.Level),who:npc);
        else _target.ShowUnit("No target",0,0);

        if (mob?.Holder is {} other && ExtendedTargets.Engaged(mob))
        {
            if (mob.AggroPet && other.Pet is {IsAlive:true} pet) _targetOfTarget.ShowUnit(pet.Name,pet.Hp,pet.MaxHp,who:pet);
            else _targetOfTarget.ShowUnit(other.Player.Name,other.Player.Hp,other.Player.MaxHp,player:other.Player,assets:_assets);
        }
        else if (mob!=null && ExtendedTargets.Engaged(mob) && combat.Player.IsAlive)
        {
            if (mob.AggroPet && combat.Pet is {IsAlive:true} pet)
                _targetOfTarget.ShowUnit(pet.Name,pet.Hp,pet.MaxHp,who:pet);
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

        // Without a player the maps follow the camera.
        if (!_marked) (_markPosition, _markYaw) = (cameraTarget, MathF.Atan2(cameraTarget.X - cameraPosition.X, cameraTarget.Z - cameraPosition.Z));
        UpdateMaps();

        double now = Time.GetTicksMsec() / 1000.0;
        if (now - _lastTextUpdate >= 0.2)
        {
            _lastTextUpdate = now;
            _perfLabel.Text = !_benchmarkMode ? $"FPS  {_fps:0}" : $"FPS {_fps:0}  •  mobs {_nearCount + _farCount} (near {_nearCount} / far {_farCount})  •  draws {_drawCalls}  •  prims {_primitives / 1000.0:0.0}K";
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
        _worldMap.Visible = !_worldMap.Visible;
        if (_worldMap.Visible) UpdateMaps();
    }

    /// <summary>Only what is on screen costs anything.</summary>
    private void UpdateMaps()
    {
        if (!_minimap.View.HasMap && _session?.MapTask is { IsCompletedSuccessfully: true } drawn)
        {
            _minimap.View.SetMap(drawn.Result, _places);
            _worldMap.View.SetMap(drawn.Result, _places);
        }
        if (_session?.MapTask is { IsCompletedSuccessfully: true } known)
        {
            ulong now = Time.GetTicksMsec();
            _openSky.Tick(MathF.Min(.25f, (now - _lastSky) / 1000f), known.Result, !Game.Content.ZoneMood.Of(_meta.ZoneCode).Indoors, _markPosition);
            _lastSky = now;
            _minimap.View.Roof = _worldMap.View.Roof = _openSky.Roof;
        }
        var server = _session?.Regions?.ToServer(_markPosition) ?? new Vector3(_markPosition.Z, -_markPosition.X, _markPosition.Y) / .3048f;
        if (_minimap.IsVisibleInTree())
        {
            _minimap.View.Follow(_markPosition, _markYaw);
            ulong now = Time.GetTicksMsec();
            if (now - _lastMapText >= 200) { _lastMapText = now; _minimap.Tell(MapChrome.Position(server)); }
        }
        if (_compass is { } compass && compass.IsVisibleInTree()) compass.Follow(_markPosition, _markYaw);
        if (_worldMap.IsVisibleInTree()) _worldMap.Follow(_markPosition, _markYaw, server);
    }
}

using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>Which corpses the player does not want to see. Their own always show.</summary>
public enum CorpseView { None, All, AllButGroup, Looted }

/// <summary>
/// Persistent graphics/audio/interface options. UI edits the properties, then calls Save() and Apply().
/// Apply() changes the engine settings it can reach directly and raises Changed; WorldSession/Hud listen
/// to Changed to apply Shadows, FovDegrees, ViewDistanceMeters, AnimationDistanceMeters, BrightnessPercent, ChatTextSize, UiScalePercent and ShowFps.
/// </summary>
public sealed class GameSettings
{
    public static string ConfigPath => CampCheck.Game.UserFolder.File("settings.cfg");
    private const string Section = "settings";

    public const bool DefaultFullscreen = false;
    public const bool DefaultVSync = true;
    public const int DefaultLightShadows = 4;
    public const int MaxLightShadows = 8;
    public const int DefaultRenderScalePercent = 100;
    public const float DefaultFovDegrees = 75f;
    public const float DefaultViewDistanceMeters = 1800f;
    public const int DefaultMasterVolumePercent = 100;
    public const int DefaultUiScalePercent = 100;
    public const bool DefaultShowFps = true;
    public const int DefaultMaxFps = 0;
    public sealed class MarkerStyle(int defaultWidth)
    {
        public int Thickness = defaultWidth;
        public int Glow = 40;
        public Color Tint = new("ff5738");
        public bool MatchCon;

        internal void Load(ConfigFile file, string section)
        {
            Thickness = Math.Clamp(file.GetValue(section,"width",Thickness).AsInt32(),1,12);
            Glow = Math.Clamp(file.GetValue(section,"glow",40).AsInt32(),0,100);
            Tint = file.GetValue(section,"color",Tint).AsColor();
            MatchCon = file.GetValue(section,"con",false).AsBool();
        }
        internal void Save(ConfigFile file, string section)
        {
            file.SetValue(section,"width",Thickness);
            file.SetValue(section,"glow",Glow);
            file.SetValue(section,"color",Tint);
            file.SetValue(section,"con",MatchCon);
        }
    }

    public bool OutlineTargets { get; set; }
    public int RingSize { get; set; } = 100;
    public MarkerStyle Ring { get; } = new(6);
    public MarkerStyle Outline { get; } = new(3);
    public bool RecenterOnForward { get; set; }
    private int _turnRadius = CampCheck.Player.PlayerController.DefaultTurnRadius;
    /// <summary>How wide a circle the turn keys make while running, see <see cref="CampCheck.Player.PlayerController.TurnRadiusMeters"/>.</summary>
    public int TurnRadius
    {
        get => _turnRadius;
        set => _turnRadius = Math.Clamp(value, CampCheck.Player.PlayerController.MinTurnRadius, CampCheck.Player.PlayerController.MaxTurnRadius);
    }
    /// <summary>Songs that Melody repeats are silent after their first time, until it is started again.</summary>
    public bool MelodyHeardOnce { get; set; } = true;
    /// <summary>A sound for every message that is only for the player.</summary>
    public bool TellSound { get; set; } = true;
    public CorpseView HiddenCorpses { get; set; }
    /// <summary>The questions that the player does not want to see again.</summary>
    private readonly HashSet<Question> _neverAsk = [];
    /// <summary>Questions of a newer version of the game, kept for it.</summary>
    private readonly HashSet<string> _neverAskUnknown = [];
    internal bool Asks(Question kind) => !_neverAsk.Contains(kind);
    internal void SetAsks(Question kind, bool on) { if (on) _neverAsk.Remove(kind); else _neverAsk.Add(kind); }
    /// <summary>How the pictures on bodies, gear and the world are drawn.</summary>
    public TextureLook TextureLook { get; set; } = TextureLook.Redrawn;
    /// <summary>How health, mana, experience and every other bar is drawn.</summary>
    public GaugeLook BarLook { get; set; } = Gauge.DefaultLook;
    /// <summary>How all windows look.</summary>
    public UiTheme Theme { get; set; } = FirstTheme;
    /// <summary>CAMP_CHECK_THEME runs any check in that theme.</summary>
    private static readonly UiTheme FirstTheme = WindowSetup.IsCheck && Enum.TryParse(OS.GetEnvironment("CAMP_CHECK_THEME"), out UiTheme named) ? named : UiTheme.EverQuest;
    /// <summary>Ask before an item is dropped on the ground.</summary>
    internal bool ConfirmDrop { get => Asks(Question.DropItem); set => SetAsks(Question.DropItem, value); }
    /// <summary>Words such as DOT behind the numbers over heads. Without them the color tells the kind.</summary>
    public bool CombatTextLabels { get; set; }
    /// <summary>The view the player used last.</summary>
    public bool FirstPerson { get; set; }
    private float _cameraDistance = CameraRig.FollowDistance;
    /// <summary>How far behind the character the player has moved the camera.</summary>
    public float CameraDistance
    {
        get => _cameraDistance;
        set => _cameraDistance = Math.Clamp(value, CameraRig.FollowMinDistance, CameraRig.FollowMaxDistance);
    }

    public const int MinRenderScalePercent = 50;
    public const int MaxRenderScalePercent = 200;
    public const float MinFovDegrees = 60f;
    public const float MaxFovDegrees = 110f;
    public const float MinViewDistanceMeters = 300f;
    public const float MaxViewDistanceMeters = 1800f;
    public const float MinAnimationDistanceMeters = 40f;
    public const float MaxAnimationDistanceMeters = 500f;
    public const int DefaultEnvironmentVolumePercent = 100;
    public const string EnvironmentBus = "Environment";
    public const string MusicBus = "Music";
    /// <summary>Swings, hits, cries, spells and songs.</summary>
    public const string CombatBus = "Combat";
    public const int DefaultMusicVolumePercent = 100;
    public const int DefaultCombatVolumePercent = 100;
    public const int DefaultBrightnessPercent = 100;
    public const int MinBrightnessPercent = 50;
    public const int MaxBrightnessPercent = 150;
    public const int DefaultChatTextSize = 14;
    public const int MinChatTextSize = 10;
    public const int MaxChatTextSize = 28;
    public const int MinMasterVolumePercent = 0;
    public const int MaxMasterVolumePercent = 100;
    public const int MinUiScalePercent = 75;
    public const int MaxUiScalePercent = 150;
    public const int MinMaxFps = 0;
    public const int MaxMaxFps = 240;

    private bool _fullscreen = DefaultFullscreen;
    private bool _vsync = DefaultVSync;
    private int _lightShadows = DefaultLightShadows;
    private int _renderScalePercent = DefaultRenderScalePercent;
    private float _fovDegrees = DefaultFovDegrees;
    private float _viewDistanceMeters = DefaultViewDistanceMeters;
    private float _animationDistanceMeters = GraphicsPreset.Usual.AnimationDistance;
    private int _masterVolumePercent = DefaultMasterVolumePercent;
    private int _environmentVolumePercent = DefaultEnvironmentVolumePercent;
    private int _musicVolumePercent = DefaultMusicVolumePercent;
    private int _combatVolumePercent = DefaultCombatVolumePercent;
    private int _brightnessPercent = DefaultBrightnessPercent;
    private int _chatTextSize = DefaultChatTextSize;
    private int _uiScalePercent = DefaultUiScalePercent;
    private bool _showFps = DefaultShowFps;
    private int _maxFps = DefaultMaxFps;

    /// <summary>Raised after Apply() changes engine settings so the scene/HUD can apply the rest.</summary>
    public event Action? Changed;

    private static GameSettings? _mine;
    /// <summary>
    /// The one that the game uses, from its start to its end. It is read from the file once, so that no zone, death or login can
    /// bring back an older value. Only checks make another one, to see what the file says. docs/reference/settings.md.
    /// </summary>
    internal static GameSettings Mine => _mine ??= new GameSettings();
    /// <summary>Counts whenever something changes that windows and creatures are made with.</summary>
    internal int Version { get; private set; }

    public GameSettings(bool loadSaved = true)
    {
        if (loadSaved) Load();
    }

    public bool Fullscreen
    {
        get => _fullscreen;
        set => _fullscreen = value;
    }

    public bool VSync
    {
        get => _vsync;
        set => _vsync = value;
    }

    /// <summary>The shadows of the sun and the moon.</summary>
    public SunShadows SunShadows { get; set; } = GraphicsPreset.Usual.SunShadows;
    public EdgeSmoothing EdgeSmoothing { get; set; } = GraphicsPreset.Usual.EdgeSmoothing;
    /// <summary>Bloom, sun rays and the like.</summary>
    public WorldEffects Effects { get; set; } = GraphicsPreset.Usual.Effects;

    /// <summary>How many fires, lamps and carried lights throw shadows at once, 0 for none.</summary>
    public int LightShadows
    {
        get => _lightShadows;
        set => _lightShadows = Math.Clamp(value, 0, MaxLightShadows);
    }

    public int RenderScalePercent
    {
        get => _renderScalePercent;
        set => _renderScalePercent = Math.Clamp(value, MinRenderScalePercent, MaxRenderScalePercent);
    }

    public float FovDegrees
    {
        get => _fovDegrees;
        set => _fovDegrees = Math.Clamp(value, MinFovDegrees, MaxFovDegrees);
    }

    public float ViewDistanceMeters
    {
        get => _viewDistanceMeters;
        set => _viewDistanceMeters = Math.Clamp(value, MinViewDistanceMeters, MaxViewDistanceMeters);
    }

    /// <summary>How far away creatures and other players still move their bodies. Further out they hold their pose.</summary>
    public float AnimationDistanceMeters
    {
        get => _animationDistanceMeters;
        set => _animationDistanceMeters = Math.Clamp(value, MinAnimationDistanceMeters, MaxAnimationDistanceMeters);
    }

    /// <summary>Water and other sounds of the world, on top of the master volume.</summary>
    public int EnvironmentVolumePercent
    {
        get => _environmentVolumePercent;
        set => _environmentVolumePercent = Math.Clamp(value, MinMasterVolumePercent, MaxMasterVolumePercent);
    }

    public int MusicVolumePercent
    {
        get => _musicVolumePercent;
        set => _musicVolumePercent = Math.Clamp(value, MinMasterVolumePercent, MaxMasterVolumePercent);
    }

    public int CombatVolumePercent
    {
        get => _combatVolumePercent;
        set => _combatVolumePercent = Math.Clamp(value, MinMasterVolumePercent, MaxMasterVolumePercent);
    }

    /// <summary>How light the world is drawn. Windows and texts stay as they are.</summary>
    public int BrightnessPercent
    {
        get => _brightnessPercent;
        set => _brightnessPercent = Math.Clamp(value, MinBrightnessPercent, MaxBrightnessPercent);
    }

    public int ChatTextSize
    {
        get => _chatTextSize;
        set => _chatTextSize = Math.Clamp(value, MinChatTextSize, MaxChatTextSize);
    }

    public int MasterVolumePercent
    {
        get => _masterVolumePercent;
        set => _masterVolumePercent = Math.Clamp(value, MinMasterVolumePercent, MaxMasterVolumePercent);
    }

    public int UiScalePercent
    {
        get => _uiScalePercent;
        set => _uiScalePercent = Math.Clamp(value, MinUiScalePercent, MaxUiScalePercent);
    }

    public bool ShowFps
    {
        get => _showFps;
        set => _showFps = value;
    }

    /// <summary>0 means uncapped.</summary>
    public int MaxFps
    {
        get => _maxFps;
        set => _maxFps = Math.Clamp(value, MinMaxFps, MaxMaxFps);
    }

    public void Load()
    {
        try
        {
            var config = new ConfigFile();
            if (config.Load(ConfigPath) != Error.Ok)
            {
                if (!File.Exists(ConfigPath) || config.Load(ConfigPath + SafeFile.Before) != Error.Ok) return;
                GD.PushWarning("EverQuest settings: the file is damaged, so the one before it counts.");
            }
            Fullscreen = config.GetValue(Section, "fullscreen", DefaultFullscreen).AsBool();
            VSync = config.GetValue(Section, "vsync", DefaultVSync).AsBool();
            var usual = GraphicsPreset.Usual;
            // Until December 2026 there was only a switch.
            SunShadows = !config.GetValue(Section, "shadows", true).AsBool() ? SunShadows.Off : (SunShadows)Math.Clamp(config.GetValue(Section, "sun_shadows", (int)usual.SunShadows).AsInt32(), 1, 3);
            EdgeSmoothing = (EdgeSmoothing)Math.Clamp(config.GetValue(Section, "edge_smoothing", (int)usual.EdgeSmoothing).AsInt32(), 0, 3);
            Effects = new WorldEffects
            {
                Bloom = Math.Clamp(config.GetValue(Section, "bloom", usual.Effects.Bloom).AsInt32(), 0, 100),
                SunRays = Math.Clamp(config.GetValue(Section, "sun_rays", usual.Effects.SunRays).AsInt32(), 0, 100),
                ContactShading = config.GetValue(Section, "contact_shading", usual.Effects.ContactShading).AsBool(),
                BouncedLight = config.GetValue(Section, "bounced_light", usual.Effects.BouncedLight).AsBool(),
                LitAir = config.GetValue(Section, "lit_air", usual.Effects.LitAir).AsBool(),
                WaterReflections = config.GetValue(Section, "water_reflections", usual.Effects.WaterReflections).AsBool(),
                Waves = config.GetValue(Section, "waves", usual.Effects.Waves).AsBool(),
                RichColors = config.GetValue(Section, "rich_colors", usual.Effects.RichColors).AsBool(),
                StormsLess = Math.Clamp(config.GetValue(Section, "storms_less", 0).AsInt32(), 0, 100),
                FlashesLess = Math.Clamp(config.GetValue(Section, "flashes_less", 0).AsInt32(), 0, 100),
                StormDetail = (StormDetail)Math.Clamp(config.GetValue(Section, "storm_detail", (int)usual.Effects.StormDetail).AsInt32(), 0, 2),
                StillTrees = config.GetValue(Section, "still_trees", usual.Effects.StillTrees).AsBool(),
            };
            LightShadows = config.GetValue(Section, "light_shadows", DefaultLightShadows).AsInt32();
            RenderScalePercent = config.GetValue(Section, "render_scale_percent", DefaultRenderScalePercent).AsInt32();
            FovDegrees = (float)config.GetValue(Section, "fov_degrees", DefaultFovDegrees).AsDouble();
            ViewDistanceMeters = (float)config.GetValue(Section, "view_distance_meters", DefaultViewDistanceMeters).AsDouble();
            MasterVolumePercent = config.GetValue(Section, "master_volume_percent", DefaultMasterVolumePercent).AsInt32();
            EnvironmentVolumePercent = config.GetValue(Section, "environment_volume_percent", DefaultEnvironmentVolumePercent).AsInt32();
            // Music followed the environment volume before it had its own.
            MusicVolumePercent = config.GetValue(Section, "music_volume_percent", EnvironmentVolumePercent).AsInt32();
            CombatVolumePercent = config.GetValue(Section, "combat_volume_percent", DefaultCombatVolumePercent).AsInt32();
            BrightnessPercent = config.GetValue(Section, "brightness_percent", DefaultBrightnessPercent).AsInt32();
            ChatTextSize = config.GetValue(Section, "chat_text_size", DefaultChatTextSize).AsInt32();
            UiScalePercent = config.GetValue(Section, "ui_scale_percent", DefaultUiScalePercent).AsInt32();
            ShowFps = config.GetValue(Section, "show_fps", DefaultShowFps).AsBool();
            MaxFps = config.GetValue(Section, "max_fps", DefaultMaxFps).AsInt32();
            OutlineTargets = config.GetValue(Section,"outline_targets",false).AsBool();
            RingSize = Math.Clamp(config.GetValue(Section,"ring_size",100).AsInt32(),40,250);
            Ring.Load(config,"target_ring");
            Outline.Load(config,"target_outline");
            TellSound = config.GetValue(Section, "tell_sound", true).AsBool();
            HiddenCorpses = (CorpseView)Math.Clamp(config.GetValue(Section, "hidden_corpses", 0).AsInt32(), 0, 3);
            MelodyHeardOnce = config.GetValue(Section, "melody_heard_once", true).AsBool();
            _neverAsk.Clear();
            _neverAskUnknown.Clear();
            foreach (string name in config.GetValue(Section, "never_ask", "").AsString().Split(',', StringSplitOptions.RemoveEmptyEntries))
                if (Enum.TryParse(name, out Question kind)) _neverAsk.Add(kind);
                else _neverAskUnknown.Add(name);
            // The name of the only switch there was until December 2026.
            if (!config.GetValue(Section, "confirm_drop", true).AsBool()) ConfirmDrop = false;
            TextureLook = (TextureLook)Math.Clamp(config.GetValue(Section, "texture_look", 0).AsInt32(), 0, 4);
            BarLook = (GaugeLook)Math.Clamp(config.GetValue(Section, "bar_look", (int)Gauge.DefaultLook).AsInt32(), 0, (int)GaugeLook.Plain);
            Theme = Enum.TryParse(config.GetValue(Section, "theme", "").AsString(), out UiTheme theme) && Enum.IsDefined(theme) ? theme : FirstTheme;
            CombatTextLabels = config.GetValue(Section, "combat_text_labels", false).AsBool();
            FirstPerson = config.GetValue(Section, "first_person", false).AsBool();
            CameraDistance = (float)config.GetValue(Section, "camera_distance", CameraRig.FollowDistance).AsDouble();
            TurnRadius = config.GetValue(Section, "turn_radius", CampCheck.Player.PlayerController.DefaultTurnRadius).AsInt32();
            RecenterOnForward = config.GetValue(Section, "recenter_on_forward", false).AsBool();
            // Whoever chose a preset before December 29, 2026 still has it.
            var preset = Array.Find(GraphicsPreset.All, p => p.FitsWithoutAnimations(this)) ?? usual;
            AnimationDistanceMeters = (float)config.GetValue(Section, "animation_distance_meters", preset.AnimationDistance).AsDouble();
            // Last, because it tells others, and nothing they do may keep a setting from being read.
            KeyBindings.Load(config);
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest settings: could not load saved settings: " + ex.Message);
        }
    }

    public void Save()
    {
        Version++;
        SaveView();
    }

    /// <summary>The same for the camera, which no window or creature is made with.</summary>
    internal void SaveView()
    {
        try
        {
            var config = new ConfigFile();
            config.SetValue(Section, "fullscreen", Fullscreen);
            config.SetValue(Section, "vsync", VSync);
            config.SetValue(Section, "shadows", SunShadows != SunShadows.Off);
            // What is left out here on purpose must not come back from the file. The last is a name from before.
            var left = new HashSet<string> { "light_shadows", "theme", "confirm_drop" };
            // Left out while nobody chose it, so that a better default reaches everybody.
            if (LightShadows != DefaultLightShadows) config.SetValue(Section, "light_shadows", LightShadows);
            var usual = GraphicsPreset.Usual;
            Chosen("sun_shadows", (int)SunShadows, SunShadows == usual.SunShadows || SunShadows == SunShadows.Off);
            Chosen("edge_smoothing", (int)EdgeSmoothing, EdgeSmoothing == usual.EdgeSmoothing);
            Chosen("bloom", Effects.Bloom, Effects.Bloom == usual.Effects.Bloom);
            Chosen("sun_rays", Effects.SunRays, Effects.SunRays == usual.Effects.SunRays);
            Chosen("contact_shading", Effects.ContactShading, Effects.ContactShading == usual.Effects.ContactShading);
            Chosen("bounced_light", Effects.BouncedLight, Effects.BouncedLight == usual.Effects.BouncedLight);
            Chosen("lit_air", Effects.LitAir, Effects.LitAir == usual.Effects.LitAir);
            Chosen("water_reflections", Effects.WaterReflections, Effects.WaterReflections == usual.Effects.WaterReflections);
            Chosen("waves", Effects.Waves, Effects.Waves == usual.Effects.Waves);
            Chosen("rich_colors", Effects.RichColors, Effects.RichColors == usual.Effects.RichColors);
            Chosen("storms_less", Effects.StormsLess, Effects.StormsLess == 0);
            Chosen("flashes_less", Effects.FlashesLess, Effects.FlashesLess == 0);
            Chosen("storm_detail", (int)Effects.StormDetail, Effects.StormDetail == usual.Effects.StormDetail);
            Chosen("still_trees", Effects.StillTrees, Effects.StillTrees == usual.Effects.StillTrees);
            void Chosen(string name, Variant value, bool untouched) { if (untouched) left.Add(name); else config.SetValue(Section, name, value); }
            config.SetValue(Section, "render_scale_percent", RenderScalePercent);
            config.SetValue(Section, "fov_degrees", FovDegrees);
            config.SetValue(Section, "view_distance_meters", ViewDistanceMeters);
            config.SetValue(Section, "animation_distance_meters", AnimationDistanceMeters);
            config.SetValue(Section, "master_volume_percent", MasterVolumePercent);
            config.SetValue(Section, "environment_volume_percent", EnvironmentVolumePercent);
            config.SetValue(Section, "music_volume_percent", MusicVolumePercent);
            config.SetValue(Section, "combat_volume_percent", CombatVolumePercent);
            config.SetValue(Section, "brightness_percent", BrightnessPercent);
            config.SetValue(Section, "chat_text_size", ChatTextSize);
            config.SetValue(Section, "ui_scale_percent", UiScalePercent);
            config.SetValue(Section, "show_fps", ShowFps);
            config.SetValue(Section, "max_fps", MaxFps);
            config.SetValue(Section,"outline_targets",OutlineTargets);
            config.SetValue(Section,"ring_size",RingSize);
            Ring.Save(config,"target_ring");
            Outline.Save(config,"target_outline");
            KeyBindings.Save(config);
            config.SetValue(Section, "melody_heard_once", MelodyHeardOnce);
            config.SetValue(Section, "tell_sound", TellSound);
            config.SetValue(Section, "hidden_corpses", (int)HiddenCorpses);
            config.SetValue(Section, "never_ask", string.Join(',', _neverAsk.Select(q => q.ToString()).Concat(_neverAskUnknown)));
            config.SetValue(Section, "texture_look", (int)TextureLook);
            config.SetValue(Section, "bar_look", (int)BarLook);
            if (Theme != UiTheme.EverQuest) config.SetValue(Section, "theme", Theme.ToString());
            config.SetValue(Section, "combat_text_labels", CombatTextLabels);
            config.SetValue(Section, "first_person", FirstPerson);
            config.SetValue(Section, "camera_distance", CameraDistance);
            config.SetValue(Section, "turn_radius", TurnRadius);
            config.SetValue(Section, "recenter_on_forward", RecenterOnForward);
            config.KeepUnknown(ConfigPath, (section, key) => section == Section && left.Contains(key) || KeyBindings.Knows(section, key));
            Error err = config.SaveSafely(ConfigPath);
            if (err != Error.Ok) GD.PushWarning($"EverQuest settings: could not save {ConfigPath} ({err}).");
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest settings: could not save settings: " + ex.Message);
        }
    }

    /// <summary>Applies the settings that do not need scene references, then raises Changed.</summary>
    public void Apply()
    {
        bool headless = DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase);
        try
        {
            if (!headless)
            {
                DisplayServer.WindowSetVsyncMode(VSync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
                // A window that fills a small screen stays that way, see WindowSetup.
                if (Fullscreen) DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
                else if (DisplayServer.WindowGetMode() is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen) DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest settings: window apply warning: " + ex.Message);
        }

        ApplyLook();

        try
        {
            Gauge.Look = BarLook;
            Skin.Use(Theme);
            Engine.MaxFps = MaxFps;
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest settings: frame rate apply warning: " + ex.Message);
        }

        try
        {
            foreach (string name in new[] { EnvironmentBus, MusicBus, CombatBus })
            {
                if (AudioServer.GetBusIndex(name) >= 0) continue;
                AudioServer.AddBus();
                AudioServer.SetBusName(AudioServer.BusCount - 1, name);
                AudioServer.SetBusSend(AudioServer.BusCount - 1, "Master");
            }
            SetVolume("Master", MasterVolumePercent);
            SetVolume(MusicBus, MusicVolumePercent);
            SetVolume(CombatBus, CombatVolumePercent);
            SetVolume(EnvironmentBus, EnvironmentVolumePercent);
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest settings: audio apply warning: " + ex.Message);
        }

        Changed?.Invoke();
    }

    /// <summary>How the world is drawn, in the game and behind character select.</summary>
    public void ApplyLook()
    {
        try
        {
            WorldTextures.Look = TextureLook;
            WorldEffects.Use(Effects);
            WorldEffects.MakeRoom(SunShadows);
            World.LightShadows.Most = LightShadows;
            if (Engine.GetMainLoop() is not SceneTree { Root: { } root }) return;
            float scale = RenderScalePercent / 100f;
            root.Scaling3DScale = scale;
            WorldEffects.Smooth(root, EdgeSmoothing);
            if (LightShadows > 0) World.LightShadows.MakeRoom(root);
            RenderingServer.ViewportSetScaling3DScale(root.GetViewportRid(), scale);
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest settings: render apply warning: " + ex.Message);
        }
    }

    private static void SetVolume(string name, int percent)
    {
        int bus = AudioServer.GetBusIndex(name);
        if (bus < 0) return;
        AudioServer.SetBusMute(bus, percent <= 0);
        AudioServer.SetBusVolumeDb(bus, percent <= 0 ? -80f : Mathf.LinearToDb(percent / 100f));
    }

    /// <summary>Restores the graphics/interface defaults, keeps audio volume, then applies, saves and raises Changed.</summary>
    public void ResetGraphicsDefaults()
    {
        Fullscreen = DefaultFullscreen;
        VSync = DefaultVSync;
        GraphicsPreset.Usual.ApplyTo(this);
        Effects = GraphicsPreset.Usual.Effects;
        FovDegrees = DefaultFovDegrees;
        BrightnessPercent = DefaultBrightnessPercent;
        BarLook = Gauge.DefaultLook;
        UiScalePercent = DefaultUiScalePercent;
        ChatTextSize = DefaultChatTextSize;
        ShowFps = DefaultShowFps;
        MaxFps = DefaultMaxFps;
        Apply();
        Save();
    }
}

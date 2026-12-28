using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Escape menu with Resume, Options (tabbed; Graphics first) and Exit Game, plus a Debug Tools toggle.
/// Builds all controls eagerly so headless tests can drive Open/Close, tabs, settings and debug actions.
/// Lead owns the Escape key: call Toggle() from input handling and connect ExitRequested to the scene tree.
/// </summary>
public partial class EscapeMenuUI : CanvasLayer
{
    private static readonly Color ButtonBg = new(0.09f, 0.11f, 0.15f, 0.96f);
    private static readonly Color ButtonHoverBg = new(0.16f, 0.19f, 0.25f, 0.98f);
    private static readonly Color ButtonPressedBg = new(0.24f, 0.19f, 0.09f, 0.98f);
    private static readonly Color PrimaryBg = new(0.24f, 0.19f, 0.09f, 0.96f);
    private static readonly Color PrimaryHoverBg = new(0.34f, 0.27f, 0.12f, 0.98f);
    private static readonly Color DangerBg = new(0.28f, 0.09f, 0.09f, 0.96f);
    private static readonly Color DangerHoverBg = new(0.40f, 0.13f, 0.13f, 0.98f);
    private static readonly Color DisabledBg = new(0.055f, 0.065f, 0.085f, 0.9f);
    private static readonly Color PanelInsetBg = new(0.025f, 0.032f, 0.046f, 0.92f);

    private readonly CharacterState? _character;
    private readonly GameSettings _settings;

    private Control _root = null!;
    private PanelContainer _mainPage = null!;
    private PanelContainer _optionsPage = null!;
    private Label _characterSummary = null!;
    private PanelContainer _debugPanel = null!;
    private Label _debugLevelLabel = null!;
    private Label _debugGearLabel = null!;
    private Label _debugStatusLabel = null!;
    private readonly List<Button> _debugButtons = new();


    private readonly Dictionary<string, Button> _tabButtons = new(StringComparer.OrdinalIgnoreCase);
    private VBoxContainer _graphicsTab = null!;
    private VBoxContainer _audioTab = null!;
    private VBoxContainer _gameplayTab = null!;
    private VBoxContainer _controlsTab = null!;
    private string _activeTab = "graphics";

    private CheckButton _fullscreenToggle = null!;
    private CheckButton _vsyncToggle = null!;
    private CheckButton _shadowsToggle = null!;
    private CheckButton _showFpsToggle = null!;
    private HSlider _renderScaleSlider = null!;
    private HSlider _fovSlider = null!;
    private HSlider _viewDistanceSlider = null!;
    private HSlider _lightShadowsSlider = null!;
    private HSlider _uiScaleSlider = null!;
    private HSlider _maxFpsSlider = null!;
    private HSlider _masterVolumeSlider = null!;
    private HSlider _musicVolumeSlider = null!;
    private HSlider _combatVolumeSlider = null!;
    private HSlider _environmentVolumeSlider = null!;
    private HSlider _brightnessSlider = null!;
    private HSlider _chatTextSlider = null!;
    private CheckButton _recenter = null!;
    private readonly Dictionary<Question, CheckButton> _asks = new();
    private CheckButton _combatLabels = null!;
    internal CheckButton CombatLabelsForTest => _combatLabels;
    private CheckButton _melodyOnce = null!;
    internal CheckButton MelodyOnceForTest => _melodyOnce;
    internal CheckButton AskForTest(Question kind) => _asks[kind];
    private HSlider _animationSpeedSlider = null!;
    private HSlider _turnRadiusSlider = null!;
    private Label _optionsStatus = null!;
    private Label _diagnosticsStatus = null!;

    private bool _syncing;

    /// <summary>GameplaySession sets this to build the full diagnostics + telemetry report text.</summary>
    public Func<string>? DiagnosticsReportProvider { get; set; }
    public string LastDiagnosticsReport { get; private set; } = "";
    public string DiagnosticsStatusText => _diagnosticsStatus?.Text ?? "";
    public bool DiagnosticsCopied { get; private set; }

    public GameSettings Settings => _settings;
    public bool IsOpen => Visible;
    public bool IsOptionsOpen { get; private set; }
    public event Action<bool>? DebugModeChanged;
    private Button _debugToggle = null!;
    public bool DebugEnabled { get; private set; }
    public string ActiveTab => _activeTab;
    public int DebugButtonCount => _debugButtons.Count;
    public bool DebugButtonsEnabled => _debugButtons.Count > 0 && _debugButtons.Exists(b => !b.Disabled);
    public string DebugLevelText => _debugLevelLabel.Text;
    public string DebugGearText => _debugGearLabel.Text;

    public event Action? SelectCharacterRequested;
    internal void CampToRoster() => SelectCharacterRequested?.Invoke();
    public event Action? ExitRequested;
    public event Action? ResumeRequested;
    public event Action? SettingsChanged;
    public event Action? HelpRequested;
    public event Action<int>? DebugLevelChanged;
    public event Action<GearTier>? DebugGearChanged;

    public EscapeMenuUI() : this(null, null)
    {
    }

    public EscapeMenuUI(CharacterState? character = null, GameSettings? settings = null)
    {
        Name = "EscapeMenu";
        Layer = 30;
        _character = character;
        _settings = settings ?? new GameSettings();

        BuildUi();
        Visible = false;
        SetDebugEnabled(false);
        SyncControlsFromSettings();
        SelectTab("graphics");

        if (_character != null)
        {
            _character.LevelChanged += _ => OnCharacterChanged();
            _character.Changed += OnCharacterChanged;
        }
    }

    // ----------------------------------------------------------------- public control API

    public void Open()
    {
        IsOptionsOpen = false;
        _optionsPage.Visible = false;
        _mainPage.Visible = true;
        Visible = true;
        SyncControlsFromSettings();
        RefreshDebugLabels();
        _debugToggle.Text = DebugTitle;
    }

    private string DebugTitle => DebugEnabled ? $"Debug mode  •  On   ({KeyBindings.Name(GameAction.DebugWindow)})" : "Debug mode  •  Off";

    public void Close()
    {
        StopListening();
        Visible = false;
        IsOptionsOpen = false;
        _optionsPage.Visible = false;
        _mainPage.Visible = true;
    }

    public void Toggle()
    {
        if (Visible) Close();
        else Open();
    }

    public void OpenOptions()
    {
        Visible = true;
        IsOptionsOpen = true;
        _mainPage.Visible = false;
        _optionsPage.Visible = true;
        SyncControlsFromSettings();
        SelectTab(_activeTab);
        _optionsStatus.Text = "";
    }

    public void CloseOptions()
    {
        StopListening();
        IsOptionsOpen = false;
        _optionsPage.Visible = false;
        _mainPage.Visible = true;
        RefreshDebugLabels();
    }

    public void SelectTab(string tabId)
    {
        string id = (tabId ?? "").Trim().ToLowerInvariant();
        if (id != "graphics" && id != "audio" && id != "gameplay" && id != "controls") id = "graphics";
        _activeTab = id;
        StopListening();
        _graphicsTab.Visible = id == "graphics";
        _audioTab.Visible = id == "audio";
        _gameplayTab.Visible = id == "gameplay";
        _controlsTab.Visible = id == "controls";
        foreach (KeyValuePair<string, Button> pair in _tabButtons)
            StyleTab(pair.Value, string.Equals(pair.Key, id, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Why the player may not have the debug tools, or null. On a server the host decides.</summary>
    internal Func<string?>? WhyNoDebug;
    internal event Action<string>? DebugRefused;

    public void SetDebugEnabled(bool enabled)
    {
        if (enabled && WhyNoDebug?.Invoke() is { } why)
        {
            enabled = false;
            DebugRefused?.Invoke(why);
        }
        DebugEnabled = enabled;
        _debugToggle.Text = DebugTitle;
        _debugPanel.Visible = enabled;
        foreach (Button button in _debugButtons)
            button.Disabled = !enabled;
        _debugStatusLabel.Text = enabled
            ? $"{KeyBindings.Name(GameAction.DebugWindow)} toggles the debug window."
            : "Enable Debug Tools to change level and grant gear.";
        RefreshDebugLabels();
        DebugModeChanged?.Invoke(enabled);
    }

    public void ApplyDebugLevelStep(int amount, bool increase)
    {
        if (_character == null) return;
        int step = amount >= 5 ? 5 : 1;
        _character.AdjustLevel(increase ? step : -step);
        RefreshDebugLabels();
        DebugLevelChanged?.Invoke(_character.Level);
    }

    public void ApplyDebugMaxLevel()
    {
        if (_character == null) return;
        _character.SetLevel(CharacterState.MaxLevel);
        RefreshDebugLabels();
        DebugLevelChanged?.Invoke(_character.Level);
    }

    public void ApplyDebugGearSet(GearTier tier)
    {
        if (_character == null) return;
        bool ok = _character.SetEquipmentSet(tier);
        RefreshDebugLabels();
        if (ok)
        {
            _debugStatusLabel.Text = $"Equipped the {TierLabel(tier)} set.";
            DebugGearChanged?.Invoke(tier);
        }
        else
        {
            _debugStatusLabel.Text = $"Could not equip the {TierLabel(tier)} set.";
        }
    }

    public void RefreshDebugLabels()
    {
        if (_debugLevelLabel == null) return;
        if (_character == null)
        {
            _characterSummary.Text = "No character loaded";
            _debugLevelLabel.Text = "Level -";
            _debugGearLabel.Text = "Gear: -";
            return;
        }
        _characterSummary.Text = $"{_character.Name}  -  Level {_character.Level} {_character.RaceName} {_character.ClassName}";
        _debugLevelLabel.Text = $"Level {_character.Level} / {CharacterState.MaxLevel}";
        _debugGearLabel.Text = "Gear: " + DetectGearLabel();
    }

    // ----------------------------------------------------------------- UI construction

    private void BuildUi()
    {
        _root = new Control { Name = "EscapeRoot", MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var dim = new TextureRect
        {
            Texture = new GradientTexture2D
            {
                Width = 1024, Height = 4,
                Gradient = new Gradient
                {
                    Offsets = [0f, .21f, .48f, 1f],
                    Colors = [new Color("030408ff"), new Color("05050afa"), new Color("080919a8"), new Color("0b102478")]
                }
            },
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Modulate = new Color(1,1,1,.52f),
        };
        _root.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        _mainPage = BuildMainPage();
        _root.AddChild(_mainPage);
        _ = new FloatingPanel(_root,_mainPage,"escape",.74f,new(.13f,.48f),false);
        _optionsPage = BuildOptionsPage();
        _optionsPage.Visible=false;
        _root.AddChild(_optionsPage);
        _ = new FloatingPanel(_root,_optionsPage,"options",.76f,new(.5f,.44f),false);
    }

    private PanelContainer BuildMainPage()
    {
        var box = UiKit.VBox(12);
        box.AddChild(CourtTheme.Seal());
        var title = CourtTheme.Heading("EverQuest", 53);
        title.AddThemeFontOverride("font", new FontVariation { BaseFont = CourtTheme.Serif(), SpacingGlyph = 12 });
        title.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(title);
        _characterSummary = UiKit.Label("", 19, CourtTheme.Violet, false);
        _characterSummary.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_characterSummary);
        box.AddChild(CourtTheme.Rule());

        var selection = CourtTheme.Selection();
        var plain = new StyleBoxEmpty { ContentMarginLeft = 154 };
        Button Entry(string caption, string path, Action pressed)
        {
            var button = new Button
            {
                Text = caption, Alignment = HorizontalAlignment.Left,
                FocusMode = Control.FocusModeEnum.All, CustomMinimumSize = new Vector2(640, 79),
                MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            };
            var icon = CourtTheme.Art(40,40,$"""<path d="{path}" fill="none" stroke="url(#gold)" stroke-width="3.4" stroke-linecap="round" stroke-linejoin="round"/>""");
            button.AddChild(icon);
            UiKit.Place(icon, Control.LayoutPreset.CenterLeft, 76, -20, 116, 20);
            button.AddThemeFontOverride("font", CourtTheme.Serif());
            button.AddThemeFontSizeOverride("font_size", 32);
            button.AddThemeColorOverride("font_color", CourtTheme.Ivory);
            button.AddThemeStyleboxOverride("normal", plain);
            button.AddThemeStyleboxOverride("focus", selection);
            button.AddThemeStyleboxOverride("hover", selection);
            button.AddThemeStyleboxOverride("pressed", selection);
            button.MouseEntered += () => button.GrabFocus();
            button.Pressed += pressed;
            box.AddChild(button);
            return button;
        }

        var resume = Entry("Resume Game", "M10 4L34 20L10 36ZM16 15L24 20L16 25Z", OnResume);
        _root.VisibilityChanged += () => { if (_root.IsVisibleInTree() && !IsOptionsOpen) resume.GrabFocus(); };
        Entry("Settings", "M4 11H12M20 11H36M4 29H21M29 29H36M12 6H20V16H12ZM21 24H29V34H21Z", OpenOptions);
        Entry("Controls", "M3 8H37V32H3ZM9 15H10M16 15H17M23 15H24M30 15H31M9 21H10M16 21H17M23 21H24M30 21H31M14 27H26",
            () => { OpenOptions(); SelectTab("controls"); });
        Entry("Help", "M20 4A16 16 0 1 0 20.1 4M15 16Q15 11 20 11T25 16Q25 19 20 21V24M20 28V29", () => { Close(); HelpRequested?.Invoke(); });
        Entry("Copy Diagnostics", "M11 8H5V36H32V8H26M13 5H25V12H13ZM10 24H15L18 18L22 29L25 24H28", OnDiagnosticsPressed)
            .TooltipText = "Copy performance and animation details and save a report.";
        _debugToggle = Entry("Debug mode", "M6 35L27 14Q27 2 36 4L31 10L35 14Q32 20 26 19L11 36ZM6 5L14 7L17 13L13 17L7 14ZM25 26L34 35", () => SetDebugEnabled(!DebugEnabled));
        _debugPanel = BuildDebugPanel();
        box.AddChild(_debugPanel);
        Entry("Exit to Character Select", "M18 5H6V35H18M13 20H36M27 11L36 20L27 29", () => SelectCharacterRequested?.Invoke());
        Entry("Exit to Desktop", "M20 3V20M12 9A15 15 0 1 0 28 9", OnExit);
        box.AddChild(CourtTheme.Rule());
        _diagnosticsStatus = UiKit.Label("", 16, UiKit.Muted, false);
        _diagnosticsStatus.HorizontalAlignment = HorizontalAlignment.Center;
        _diagnosticsStatus.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        box.AddChild(_diagnosticsStatus);
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(710,0) };
        panel.AddThemeStyleboxOverride("panel", new StyleBoxEmpty());
        panel.AddChild(box);
        return panel;
    }

    private PanelContainer BuildDebugPanel()
    {
        var box = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", 8);

        var top = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        top.AddChild(UiKit.Label("LEVEL AND GEAR", 18, UiKit.Muted, false));
        top.AddChild(UiKit.Spacer());
        _debugLevelLabel = UiKit.Label("Level -", 19, UiKit.Gold, false);
        top.AddChild(_debugLevelLabel);
        box.AddChild(top);

        var levelRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        levelRow.AddThemeConstantOverride("separation", 8);
        var levelCaption = UiKit.Label("Level", 18, UiKit.Text, false);
        levelCaption.CustomMinimumSize = new Vector2(78, 0);
        levelCaption.VerticalAlignment = VerticalAlignment.Center;
        levelRow.AddChild(levelCaption);
        AddDebugButton(levelRow, "-5", () => ApplyDebugLevelStep(5, false));
        AddDebugButton(levelRow, "-1", () => ApplyDebugLevelStep(1, false));
        AddDebugButton(levelRow, "+1", () => ApplyDebugLevelStep(1, true));
        AddDebugButton(levelRow, "+5", () => ApplyDebugLevelStep(5, true));
        AddDebugButton(levelRow, "Max Level", ApplyDebugMaxLevel);
        box.AddChild(levelRow);

        var gearTop = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        gearTop.AddChild(UiKit.Label("GEAR SETS", 18, UiKit.Muted, false));
        gearTop.AddChild(UiKit.Spacer());
        _debugGearLabel = UiKit.Label("Gear: -", 19, UiKit.Gold, false);
        gearTop.AddChild(_debugGearLabel);
        box.AddChild(gearTop);

        var gearRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        gearRow.AddThemeConstantOverride("separation", 8);
        AddDebugButton(gearRow, "Starter", () => ApplyDebugGearSet(GearTier.Starter));
        AddDebugButton(gearRow, "Medium", () => ApplyDebugGearSet(GearTier.Medium));
        AddDebugButton(gearRow, "Best-in-Slot", () => ApplyDebugGearSet(GearTier.BestInSlot));
        box.AddChild(gearRow);

        _debugStatusLabel = UiKit.Label("Enable Debug Tools to change level and grant gear.", 16, UiKit.Muted, false);
        _debugStatusLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        box.AddChild(_debugStatusLabel);

        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(PanelInsetBg, UiKit.PanelBorder, 8, 1, 16));
        panel.AddChild(box);
        return panel;
    }

    private void AddDebugButton(HBoxContainer row, string text, Action onPressed)
    {
        Button button = MakeButton(text, onPressed, 19, minHeight: 46, paddingH: 12);
        button.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(button);
        _debugButtons.Add(button);
    }

    private PanelContainer BuildOptionsPage()
    {
        var box = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Stop };
        box.AddThemeConstantOverride("separation", 12);

        var header = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        header.AddThemeConstantOverride("separation", 12);
        var title = CourtTheme.Heading("Settings", 44);
        header.AddChild(title);
        header.AddChild(UiKit.Spacer());
        Button back = MakeButton("Back", CloseOptions, 21, minHeight: 46, paddingH: 26);
        back.CustomMinimumSize = new Vector2(150, 46);
        header.AddChild(back);
        box.AddChild(header);

        var tabs = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        tabs.AddThemeConstantOverride("separation", 8);
        tabs.AddChild(MakeTabButton("Graphics", "graphics"));
        tabs.AddChild(MakeTabButton("Audio", "audio"));
        tabs.AddChild(MakeTabButton("Gameplay", "gameplay"));
        tabs.AddChild(MakeTabButton("Controls", "controls"));
        tabs.AddChild(UiKit.Spacer());
        box.AddChild(tabs);

        var contentPanel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        contentPanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(PanelInsetBg, UiKit.PanelBorder, 10, 1, 22));
        box.AddChild(contentPanel);

        var host = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        host.AddThemeConstantOverride("separation", 0);
        var scroll = new ScrollContainer {CustomMinimumSize=new Vector2(1220,560),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
        contentPanel.AddChild(scroll);
        scroll.AddChild(host);

        _graphicsTab = BuildGraphicsTab();
        _audioTab = BuildAudioTab();
        _gameplayTab = BuildGameplayTab();
        _controlsTab = BuildControlsTab();
        host.AddChild(_graphicsTab);
        host.AddChild(_audioTab);
        host.AddChild(_gameplayTab);
        host.AddChild(_controlsTab);
        _audioTab.Visible = false;
        _gameplayTab.Visible = false;
        _controlsTab.Visible = false;

        _optionsStatus = UiKit.Label("", 17, UiKit.Muted, false);
        box.AddChild(_optionsStatus);

        return WrapPage(box, new Vector2(1280, 0), 30);
    }

    private VBoxContainer BuildGraphicsTab()
    {
        var tab = MakeTabContent();
        tab.AddChild(SectionTitle("GRAPHICS"));

        _fullscreenToggle = MakeCheckButton("Fullscreen", "Run the game in fullscreen mode.");
        _fullscreenToggle.Toggled += on =>
        {
            if (_syncing) return;
            _settings.Fullscreen = on;
            CommitSettings();
        };
        tab.AddChild(_fullscreenToggle);

        _vsyncToggle = MakeCheckButton("V-Sync", "Synchronize frames with the display refresh rate.");
        _vsyncToggle.Toggled += on =>
        {
            if (_syncing) return;
            _settings.VSync = on;
            CommitSettings();
        };
        tab.AddChild(_vsyncToggle);

        _shadowsToggle = MakeCheckButton("Shadows", "Shadows of the sun and the moon.");
        _shadowsToggle.Toggled += on =>
        {
            if (_syncing) return;
            _settings.Shadows = on;
            CommitSettings();
        };
        tab.AddChild(_shadowsToggle);

        AddTextureRow(tab);
        AddBarRow(tab);

        _lightShadowsSlider = AddSliderRow(tab, "Light Shadows", "How many fires, lamps, torches and lightstones throw shadows at once, the nearest first. Lower is faster.",
            0, GameSettings.MaxLightShadows, 1, v => v < 1 ? "Off" : $"{v:0}", v => { _settings.LightShadows = (int)Math.Round(v); CommitSettings(); }, out _);

        _renderScaleSlider = AddSliderRow(tab, "Render Scale", "3D resolution scale. Lower is faster; higher is sharper.",
            50, 200, 5, v => $"{v:0}%", v => { _settings.RenderScalePercent = (int)Math.Round(v); CommitSettings(); }, out _);

        _fovSlider = AddSliderRow(tab, "Field of View", "Vertical camera field of view in degrees.",
            60, 110, 1, v => $"{v:0} deg", v => { _settings.FovDegrees = (float)v; CommitSettings(); }, out _);

        _viewDistanceSlider = AddSliderRow(tab, "View Distance", "Far clip distance in meters. Lower shows less of the zone.",
            300, 1800, 50, v => $"{v:0} m", v => { _settings.ViewDistanceMeters = (float)v; CommitSettings(); }, out _);

        _brightnessSlider = AddSliderRow(tab, "Brightness", "How light the world is drawn. Windows and texts stay as they are.",
            GameSettings.MinBrightnessPercent, GameSettings.MaxBrightnessPercent, 5, v => $"{v:0}%", v => { _settings.BrightnessPercent = (int)Math.Round(v); CommitSettings(); }, out _);

        _uiScaleSlider = AddSliderRow(tab, "UI Scale", "Scale of all HUD and menu panels.",
            75, 150, 5, v => $"{v:0}%", v => { _settings.UiScalePercent = (int)Math.Round(v); CommitSettings(); }, out _);

        _chatTextSlider = AddSliderRow(tab, "Chat Text Size", "Size of the text in all chat windows.",
            GameSettings.MinChatTextSize, GameSettings.MaxChatTextSize, 1, v => $"{v:0}", v => { _settings.ChatTextSize = (int)Math.Round(v); CommitSettings(); }, out _);

        _showFpsToggle = MakeCheckButton("Show FPS", "Show the live performance strip in the HUD.");
        _showFpsToggle.Toggled += on =>
        {
            if (_syncing) return;
            _settings.ShowFps = on;
            CommitSettings();
        };
        tab.AddChild(_showFpsToggle);

        _maxFpsSlider = AddSliderRow(tab, "Max FPS", "Frame rate cap. 0 means uncapped.",
            0, 240, 15, v => v <= 0 ? "Unlimited" : $"{v:0} FPS", v => { _settings.MaxFps = (int)Math.Round(v); CommitSettings(); }, out _);

        var footer = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        footer.AddThemeConstantOverride("separation", 12);
        footer.AddChild(UiKit.Spacer());
        Button reset = MakeButton("Reset Graphics Defaults", ResetGraphicsDefaults, 19, minHeight: 44, paddingH: 18);
        footer.AddChild(reset);
        tab.AddChild(footer);
        return tab;
    }

    private VBoxContainer BuildAudioTab()
    {
        var tab = MakeTabContent();
        tab.AddChild(SectionTitle("AUDIO"));
        _masterVolumeSlider = AddSliderRow(tab, "Master Volume", "Everything together. The volumes below come on top.",
            0, 100, 5, v => $"{v:0}%", v => { _settings.MasterVolumePercent = (int)Math.Round(v); CommitSettings(); }, out _);
        _musicVolumeSlider = AddSliderRow(tab, "Music Volume", "The music of each zone.",
            0, 100, 5, v => $"{v:0}%", v => { _settings.MusicVolumePercent = (int)Math.Round(v); CommitSettings(); }, out _);
        _combatVolumeSlider = AddSliderRow(tab, "Combat Volume", "Swings, hits, cries, spells and songs.",
            0, 100, 5, v => $"{v:0}%", v => { _settings.CombatVolumePercent = (int)Math.Round(v); CommitSettings(); }, out _);
        _environmentVolumeSlider = AddSliderRow(tab, "Environment Volume", "Footsteps, doors, wind, birds, water and other sounds of the world.",
            0, 100, 5, v => $"{v:0}%", v => { _settings.EnvironmentVolumePercent = (int)Math.Round(v); CommitSettings(); }, out _);
        _melodyOnce = MakeCheckButton("Hear each Melody song only once", "Melody plays each song aloud the first time and goes on silently. Stop and start it to hear the songs again.");
        _melodyOnce.Toggled += on =>
        {
            if (_syncing) return;
            _settings.MelodyHeardOnce = on;
            CommitSettings();
        };
        tab.AddChild(_melodyOnce);
        return tab;
    }

    private VBoxContainer BuildGameplayTab()
    {
        var tab = MakeTabContent();
        tab.AddChild(SectionTitle("GAMEPLAY"));
        _recenter = MakeCheckButton("Recenter camera when moving forward", "After a left drag, release the mouse and move forward to restore the previous pitch and face ahead.");
        _recenter.Toggled += on =>
        {
            if (_syncing) return;
            _settings.RecenterOnForward = on;
            CommitSettings();
        };
        tab.AddChild(_recenter);
        _combatLabels = MakeCheckButton("Labels on combat numbers", "Adds DOT, HOT or PET behind the numbers over heads. The colors stay: yellow is damage you do, blue your pet's, purple damage over time, red damage taken, green healing, turquoise healing over time.");
        _combatLabels.Toggled += on =>
        {
            if (_syncing) return;
            _settings.CombatTextLabels = on;
            CommitSettings();
        };
        tab.AddChild(_combatLabels);
        _animationSpeedSlider = AddSliderRow(tab, "Animation Speed", "Walk and run animation speed. Clips also scale with the real movement speed.",
            25, 300, 5, v => $"{v / 100.0:0.00}x",
            v => { _settings.AnimationSpeedScale = (float)Math.Round(v / 100.0, 2); CommitSettings(); }, out _);
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 12);
        var note = UiKit.Label("Adjust the pace of walk and run animations without changing movement speed.", 17, UiKit.Muted, false);
        note.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        note.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        row.AddChild(note);
        Button copy = MakeButton("Copy Value", CopyAnimationSpeedValue, 19, minHeight: 44, paddingH: 18);
        row.AddChild(copy);
        tab.AddChild(row);
        tab.AddChild(SectionTitle("QUESTIONS"));
        foreach (var (kind, option) in ConfirmPrompt.All)
        {
            var box = _asks[kind] = MakeCheckButton(option, "Off after \"Never ask again\". Turn it on to be asked again.");
            box.Toggled += on =>
            {
                if (_syncing) return;
                _settings.SetAsks(kind, on);
                CommitSettings();
            };
            tab.AddChild(box);
        }
        tab.AddChild(SectionTitle("TARGET HIGHLIGHT"));
        var mode = new OptionButton { CustomMinimumSize = new Vector2(320,46) };
        mode.AddItem("Target ring");
        mode.AddItem("Character outline");
        mode.Select(_settings.OutlineTargets ? 1 : 0);
        tab.AddChild(mode);
        var ring = MarkerControls(_settings.Ring, true);
        var outline = MarkerControls(_settings.Outline, false);
        tab.AddChild(ring);
        tab.AddChild(outline);
        mode.ItemSelected += index =>
        {
            _settings.OutlineTargets = index == 1;
            ring.Visible = !_settings.OutlineTargets;
            outline.Visible = _settings.OutlineTargets;
            CommitSettings();
        };
        return tab;
    }

    private OptionButton _textures = null!;
    private Label _texturesNote = null!;
    internal OptionButton TexturesForTest => _textures;

    // In the order of TextureLook.
    private static readonly (string Name, string Note)[] TextureNotes =
    [
        ("Redrawn", "Follows the lines of the picture and draws them anew, smooth and sharp. The default."),
        ("Crisp", "Smooth steps between the pixels, with the detail kept sharp."),
        ("Soft", "The softest look, without any hard edge."),
        ("Classic smooth", "Plain blending by the graphics card, as in EverQuest on a 3D card."),
        ("Original pixels", "Every pixel of the picture as a sharp square."),
    ];

    private void AddTextureRow(VBoxContainer tab)
    {
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 14);
        var name = UiKit.Label("Textures", 21, UiKit.Text, false);
        name.CustomMinimumSize = new Vector2(250, 0);
        row.AddChild(name);
        _textures = new OptionButton { CustomMinimumSize = new Vector2(260, 46), FocusMode = Control.FocusModeEnum.None, TooltipText = "How the pictures on characters, creatures, gear and the world are drawn." };
        foreach (var look in TextureNotes) _textures.AddItem(look.Name);
        row.AddChild(_textures);
        _texturesNote = UiKit.Label("", 17, UiKit.Muted, false);
        _texturesNote.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _texturesNote.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        row.AddChild(_texturesNote);
        tab.AddChild(row);
        _textures.ItemSelected += index =>
        {
            if (_syncing) return;
            _settings.TextureLook = (CampCheck.World.TextureLook)(int)index;
            _texturesNote.Text = TextureNotes[(int)index].Note;
            CommitSettings();
        };
    }

    private OptionButton _barLooks = null!;
    internal OptionButton BarLooksForTest => _barLooks;

    // In the order of GaugeLook.
    private static readonly string[] BarLookNames = ["Polished glass", "Gold frame", "Living liquid", "Carved stone", "Slim and slanted", "Plain"];

    private void AddBarRow(VBoxContainer tab)
    {
        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 14);
        var name = UiKit.Label("Bars", 21, UiKit.Text, false);
        name.CustomMinimumSize = new Vector2(250, 0);
        row.AddChild(name);
        _barLooks = new OptionButton { CustomMinimumSize = new Vector2(260, 46), FocusMode = Control.FocusModeEnum.None, TooltipText = "How health, mana, experience, casting and every other bar is drawn." };
        foreach (string look in BarLookNames) _barLooks.AddItem(look);
        row.AddChild(_barLooks);
        // Samples, because the menu may hide the real bars.
        foreach (var (kind, part, text) in new[] { (GaugeKind.Health, .7, "HP"), (GaugeKind.Mana, .45, "Mana") })
        {
            var sample = UiKit.Progress(kind, 20, 280);
            sample.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            sample.Value = part * 100;
            sample.Write(text, right: $"{part * 1000:0} / 1000");
            row.AddChild(sample);
        }
        tab.AddChild(row);
        _barLooks.ItemSelected += index =>
        {
            if (_syncing) return;
            _settings.BarLook = (GaugeLook)(int)index;
            CommitSettings();
        };
    }

    private VBoxContainer MarkerControls(GameSettings.MarkerStyle style, bool ring)
    {
        var box = new VBoxContainer { Visible = ring != _settings.OutlineTargets };
        box.AddThemeConstantOverride("separation",10);
        var colorRow = new HBoxContainer();
        colorRow.AddChild(UiKit.Label("Color",21,UiKit.Text,false));
        var picker = new ColorPickerButton { Color=style.Tint, EditAlpha=false,
            CustomMinimumSize=new Vector2(155,44) };
        picker.ColorChanged += color => { style.Tint=color; CommitSettings(); };
        colorRow.AddChild(picker);
        var con = MakeCheckButton("Match mob con color", "Green mobs are too easy to learn from. Light blue ones give half the experience, blue ones all of it. White is your level, yellow 1–2 above, red 3+ above. Self keeps the chosen color.");
        con.ButtonPressed = style.MatchCon;
        con.Toggled += on => { style.MatchCon=on; CommitSettings(); };
        colorRow.AddChild(con);
        box.AddChild(colorRow);
        void Slider(string name,int min,int max,int step,int initial,string suffix,Action<int> set)
        {
            bool ready=false;
            var control=AddSliderRow(box,name,name,min,max,step,v=>$"{v:0}{suffix}",v=>{
                if (!ready) return;
                set((int)v);
                CommitSettings();
            },out _);
            control.Value=initial;
            ready=true;
        }
        Slider("Thickness",1,12,1,style.Thickness,ring ? " cm" : " px",v=>style.Thickness=v);
        Slider("Glow strength",0,100,5,style.Glow,"%",v=>style.Glow=v);
        if (ring) Slider("Ring size",40,250,5,_settings.RingSize,"%",v=>_settings.RingSize=v);
        return box;
    }

    private void CopyAnimationSpeedValue()
    {
        string value = $"AnimationSpeedScale={_settings.AnimationSpeedScale:0.00}";
        try { DisplayServer.ClipboardSet(value); } catch { }
        if (_optionsStatus != null) _optionsStatus.Text = $"Copied '{value}' to clipboard. Paste it in chat.";
        GD.Print("EverQuest: " + value);
    }

    private void OnDiagnosticsPressed()
    {
        CopyDiagnostics();
    }

    /// <summary>Builds the report, saves it under user://diagnostics and copies it to the clipboard.</summary>
    public bool CopyDiagnostics()
    {
        string text;
        try { text = DiagnosticsReportProvider?.Invoke() ?? BuildFallbackDiagnostics(); }
        catch (Exception ex) { text = "Diagnostics provider failed: " + ex.Message; }
        LastDiagnosticsReport = text;
        string savedPath = "";
        try
        {
            Directory.CreateDirectory(CampCheck.Game.UserFolder.File("diagnostics"));
            string fileName = $"diagnostics-{DateTime.UtcNow:yyyyMMdd-HHmmss}.txt";
            string userRel = CampCheck.Game.UserFolder.File("diagnostics/" + fileName);
            using (Godot.FileAccess? file = Godot.FileAccess.Open(userRel, Godot.FileAccess.ModeFlags.Write))
            {
                if (file != null)
                {
                    file.StoreString(text);
                    savedPath = userRel;
                }
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest diagnostics: could not save report file: " + ex.Message);
        }
        bool copied = false;
        try { DisplayServer.ClipboardSet(text); copied = true; } catch { }
        DiagnosticsCopied = copied;
        string where = savedPath.Length > 0 ? $"saved to {savedPath}" : "file save failed";
        _diagnosticsStatus.Text = copied
            ? $"Copied {text.Length:N0} characters to the clipboard and {where}."
            : $"Could not copy to the clipboard; {where}.";
        GD.Print($"EverQuest diagnostics: {where} ({text.Length} chars), clipboard={(copied ? "yes" : "no")}");
        return copied || savedPath.Length > 0;
    }

    private string BuildFallbackDiagnostics()
    {
        return "EVERQUEST DIAGNOSTICS REPORT\n" +
               $"Generated (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}\n" +
               $"AnimationSpeedScale={_settings.AnimationSpeedScale:0.00}\n" +
               $"FPS (engine): {Engine.GetFramesPerSecond():0.0}\n";
    }

    private static VBoxContainer MakeTabContent()
    {
        var tab = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(1180, 420) };
        tab.AddThemeConstantOverride("separation", 10);
        return tab;
    }

    private static Label SectionTitle(string text)
    {
        return CourtTheme.Heading(text, 26);
    }

    private Button MakeTabButton(string text, string tabId)
    {
        Button button = MakeButton(text, () => SelectTab(tabId), 21, minHeight: 48, paddingH: 28);
        button.CustomMinimumSize = new Vector2(190, 48);
        button.AddThemeFontOverride("font", CourtTheme.Serif());
        _tabButtons[tabId] = button;
        return button;
    }

    private static void StyleTab(Button button, bool active)
    {
        Color border = active ? CourtTheme.Violet : CourtTheme.Brass;
        Color normalBg = active ? new Color("331b52") : new Color("0d0c12");
        Color hoverBg = active ? PrimaryHoverBg : ButtonHoverBg;
        button.AddThemeStyleboxOverride("normal", MakeBox(normalBg, border, 2, 8, 12, 20));
        button.AddThemeStyleboxOverride("hover", MakeBox(hoverBg, active ? UiKit.Gold : UiKit.Text, 2, 8, 12, 20));
        button.AddThemeColorOverride("font_color", active ? UiKit.Gold : UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", active ? UiKit.Gold : Colors.White);
    }

    private static PanelContainer WrapPage(Control content, Vector2 minimumSize, int padding)
    {
        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, CustomMinimumSize = minimumSize };
        panel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(new Color("090910fa"), CourtTheme.Brass, 4, 2, padding));
        panel.AddChild(content);
        return panel;
    }

    // ----------------------------------------------------------------- controls and styling

    private static StyleBoxFlat MakeBox(Color bg, Color border, int borderWidth = 1, int radius = 8, int padV = 8, int padH = 18)
    {
        var style = new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            BorderWidthLeft = borderWidth,
            BorderWidthTop = borderWidth,
            BorderWidthRight = borderWidth,
            BorderWidthBottom = borderWidth,
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
            CornerRadiusBottomLeft = radius,
            CornerRadiusBottomRight = radius,
            ContentMarginLeft = padH,
            ContentMarginRight = padH,
            ContentMarginTop = padV,
            ContentMarginBottom = padV,
            ShadowColor = new Color(0f, 0f, 0f, 0.28f),
            ShadowSize = 4,
        };
        return style;
    }

    private static Button MakeButton(string text, Action onPressed, int fontSize = 22, bool danger = false, bool primary = false,
        float minHeight = 52f, float paddingH = 18f)
    {
        Color normalBg = danger ? DangerBg : primary ? PrimaryBg : ButtonBg;
        Color hoverBg = danger ? DangerHoverBg : primary ? PrimaryHoverBg : ButtonHoverBg;
        Color border = danger ? UiKit.Bad : primary ? UiKit.Gold : UiKit.PanelBorder;

        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(0, minHeight),
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        button.AddThemeFontSizeOverride("font_size", fontSize);
        button.AddThemeColorOverride("font_color", danger ? new Color(1f, 0.86f, 0.82f) : UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeColorOverride("font_pressed_color", UiKit.Gold);
        button.AddThemeColorOverride("font_focus_color", UiKit.Text);
        button.AddThemeColorOverride("font_disabled_color", new Color(0.45f, 0.47f, 0.50f, 1f));
        button.AddThemeStyleboxOverride("normal", MakeBox(normalBg, border, 1, 8, 8, (int)paddingH));
        button.AddThemeStyleboxOverride("hover", MakeBox(hoverBg, danger ? UiKit.Bad : UiKit.Gold, 1, 8, 8, (int)paddingH));
        button.AddThemeStyleboxOverride("pressed", MakeBox(ButtonPressedBg, UiKit.Gold, 2, 8, 8, (int)paddingH));
        button.AddThemeStyleboxOverride("focus", MakeBox(hoverBg, UiKit.Gold, 1, 8, 8, (int)paddingH));
        button.AddThemeStyleboxOverride("disabled", MakeBox(DisabledBg, new Color(0.20f, 0.21f, 0.24f, 0.9f), 1, 8, 8, (int)paddingH));
        button.Pressed += onPressed;
        return button;
    }

    private static CheckButton MakeCheckButton(string text, string tooltip)
    {
        var toggle = new CheckButton
        {
            Text = text,
            TooltipText = tooltip,
            FocusMode = Control.FocusModeEnum.None,
            CustomMinimumSize = new Vector2(0, 42),
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        toggle.AddThemeFontSizeOverride("font_size", 21);
        toggle.AddThemeColorOverride("font_color", UiKit.Text);
        toggle.AddThemeColorOverride("font_hover_color", Colors.White);
        toggle.AddThemeColorOverride("font_pressed_color", UiKit.Gold);
        toggle.AddThemeColorOverride("font_hover_pressed_color", UiKit.Gold);
        toggle.AddThemeColorOverride("font_focus_color", UiKit.Text);
        return toggle;
    }

    private HSlider AddSliderRow(VBoxContainer parent, string label, string tooltip, double min, double max, double step,
        Func<double, string> format, Action<double> onChanged, out Label valueLabel)
    {
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 14);

        var name = UiKit.Label(label, 21, UiKit.Text, false);
        name.CustomMinimumSize = new Vector2(250, 0);
        name.VerticalAlignment = VerticalAlignment.Center;
        row.AddChild(name);

        var slider = new HSlider
        {
            MinValue = min,
            MaxValue = max,
            Step = step,
            Value = min,
            CustomMinimumSize = new Vector2(420, 32),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            TooltipText = tooltip,
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
        };
        row.AddChild(slider);

        Label value = UiKit.Label(format(min), 20, UiKit.Gold, false);
        value.CustomMinimumSize = new Vector2(130, 0);
        value.HorizontalAlignment = HorizontalAlignment.Right;
        value.VerticalAlignment = VerticalAlignment.Center;
        row.AddChild(value);
        valueLabel = value;

        slider.ValueChanged += v =>
        {
            value.Text = format(v);
            if (_syncing) return;
            onChanged(v);
        };

        // Initial assignments can happen before the Range enters the tree.
        slider.TreeEntered += () => value.Text = format(slider.Value);
        parent.AddChild(row);
        return slider;
    }

    // ----------------------------------------------------------------- settings bindings

    private void SyncControlsFromSettings()
    {
        if (_fullscreenToggle == null) return;
        _syncing = true;
        _fullscreenToggle.ButtonPressed = _settings.Fullscreen;
        _vsyncToggle.ButtonPressed = _settings.VSync;
        _shadowsToggle.ButtonPressed = _settings.Shadows;
        _textures.Select((int)_settings.TextureLook);
        _texturesNote.Text = TextureNotes[(int)_settings.TextureLook].Note;
        _barLooks.Select((int)_settings.BarLook);
        _showFpsToggle.ButtonPressed = _settings.ShowFps;
        _renderScaleSlider.Value = _settings.RenderScalePercent;
        _fovSlider.Value = _settings.FovDegrees;
        _lightShadowsSlider.Value = _settings.LightShadows;
        _viewDistanceSlider.Value = _settings.ViewDistanceMeters;
        _uiScaleSlider.Value = _settings.UiScalePercent;
        _maxFpsSlider.Value = _settings.MaxFps;
        _recenter.ButtonPressed = _settings.RecenterOnForward;
        foreach (var (kind, box) in _asks) box.ButtonPressed = _settings.Asks(kind);
        _combatLabels.ButtonPressed = _settings.CombatTextLabels;
        _melodyOnce.ButtonPressed = _settings.MelodyHeardOnce;
        _turnRadiusSlider.Value = _settings.TurnRadius;
        _animationSpeedSlider.Value = _settings.AnimationSpeedScale * 100.0;
        _masterVolumeSlider.Value = _settings.MasterVolumePercent;
        _musicVolumeSlider.Value = _settings.MusicVolumePercent;
        _combatVolumeSlider.Value = _settings.CombatVolumePercent;
        _brightnessSlider.Value = _settings.BrightnessPercent;
        _chatTextSlider.Value = _settings.ChatTextSize;
        _environmentVolumeSlider.Value = _settings.EnvironmentVolumePercent;
        _syncing = false;
    }

    private void CommitSettings()
    {
        if (_syncing) return;
        _settings.Save();
        _settings.Apply();
        if (_optionsStatus != null) _optionsStatus.Text = "Changes applied and saved.";
        SettingsChanged?.Invoke();
    }

    private void ResetGraphicsDefaults()
    {
        _syncing = true;
        _settings.ResetGraphicsDefaults();
        SyncControlsFromSettings();
        _optionsStatus.Text = "Graphics reset to defaults.";
        SettingsChanged?.Invoke();
    }

    // ----------------------------------------------------------------- debug helpers and events

    private void OnResume()
    {
        Close();
        ResumeRequested?.Invoke();
    }

    private void OnExit()
    {
        ExitRequested?.Invoke();
    }

    private void OnCharacterChanged()
    {
        if (IsOpen && Visible) RefreshDebugLabels();
    }

    private string DetectGearLabel()
    {
        if (_character == null) return "-";
        if (_character.EquippedItemIds.Count == 0) return "None";
        var equipped = new HashSet<string>(_character.EquippedItemIds.Values, StringComparer.OrdinalIgnoreCase);
        foreach (GearTier tier in new[] { GearTier.Starter, GearTier.Medium, GearTier.BestInSlot })
        {
            IReadOnlyList<string> ids = ItemDatabase.GetGearSet(_character.Class.ToString(), tier);
            if (ids.Count == 0) continue;
            var set = new HashSet<string>(ids, StringComparer.OrdinalIgnoreCase);
            if (equipped.SetEquals(set)) return TierLabel(tier);
        }
        return "Custom";
    }

    private static string TierLabel(GearTier tier) => tier switch
    {
        GearTier.Starter => "Starter",
        GearTier.Medium => "Medium",
        GearTier.BestInSlot => "Best-in-Slot",
        _ => tier.ToString(),
    };
}

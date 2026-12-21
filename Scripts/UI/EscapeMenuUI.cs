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
    private CheckButton _debugToggle = null!;
    private Label _debugLevelLabel = null!;
    private Label _debugGearLabel = null!;
    private Label _debugStatusLabel = null!;
    private readonly List<Button> _debugButtons = new();
    private bool _debugToggleSyncing;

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
    private HSlider _uiScaleSlider = null!;
    private HSlider _maxFpsSlider = null!;
    private HSlider _masterVolumeSlider = null!;
    private HSlider _animationSpeedSlider = null!;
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
    public bool DebugEnabled { get; private set; }
    public string ActiveTab => _activeTab;
    public int DebugButtonCount => _debugButtons.Count;
    public bool DebugButtonsEnabled => _debugButtons.Count > 0 && _debugButtons.Exists(b => !b.Disabled);
    public string DebugLevelText => _debugLevelLabel.Text;
    public string DebugGearText => _debugGearLabel.Text;

    public event Action? ExitRequested;
    public event Action? ResumeRequested;
    public event Action? SettingsChanged;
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
    }

    public void Close()
    {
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
        _optionsStatus.Text = "Changes apply immediately and save to user://settings.cfg.";
    }

    public void CloseOptions()
    {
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
        _graphicsTab.Visible = id == "graphics";
        _audioTab.Visible = id == "audio";
        _gameplayTab.Visible = id == "gameplay";
        _controlsTab.Visible = id == "controls";
        foreach (KeyValuePair<string, Button> pair in _tabButtons)
            StyleTab(pair.Value, string.Equals(pair.Key, id, StringComparison.OrdinalIgnoreCase));
    }

    public void SetDebugEnabled(bool enabled)
    {
        DebugEnabled = enabled;
        if (_debugToggle.ButtonPressed != enabled)
        {
            _debugToggleSyncing = true;
            _debugToggle.ButtonPressed = enabled;
            _debugToggleSyncing = false;
        }
        foreach (Button button in _debugButtons)
            button.Disabled = !enabled;
        _debugStatusLabel.Text = enabled
            ? "Debug tools enabled. Changes apply immediately."
            : "Enable Debug Tools to change level and grant gear.";
        RefreshDebugLabels();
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
        _root = new Control { Name = "EscapeRoot", MouseFilter = Control.MouseFilterEnum.Stop };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var dim = new ColorRect
        {
            Name = "Dim",
            Color = new Color(0.005f, 0.008f, 0.014f, 0.68f),
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        _root.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var center = new CenterContainer { Name = "Center", MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        _mainPage = BuildMainPage();
        center.AddChild(_mainPage);
        _optionsPage = BuildOptionsPage();
        _optionsPage.Visible = false;
        center.AddChild(_optionsPage);
    }

    private PanelContainer BuildMainPage()
    {
        var box = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Stop };
        box.AddThemeConstantOverride("separation", 14);

        var title = UiKit.Label("PAUSED", 42, UiKit.Gold);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(title);

        _characterSummary = UiKit.Label("", 20, UiKit.Muted, false);
        _characterSummary.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_characterSummary);

        var divider = new ColorRect { Color = new Color(0.38f, 0.33f, 0.25f, 0.55f), CustomMinimumSize = new Vector2(0, 2), MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddChild(divider);

        Button resume = MakeButton("Resume", OnResume, 26, minHeight: 62);
        resume.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        box.AddChild(resume);

        Button options = MakeButton("Options", OpenOptions, 26, minHeight: 62);
        options.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        box.AddChild(options);

        Button diagnostics = MakeButton("Copy Diagnostics + Telemetry", OnDiagnosticsPressed, 24, minHeight: 56);
        diagnostics.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        diagnostics.TooltipText = "Copies the animation speed value, performance telemetry and setup details to the clipboard and saves a text file.";
        box.AddChild(diagnostics);
        _diagnosticsStatus = UiKit.Label("Copies animation speed, FPS telemetry and setup details to the clipboard and saves a text file.", 16, UiKit.Muted, false);
        _diagnosticsStatus.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        box.AddChild(_diagnosticsStatus);

        var debugHeader = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        debugHeader.AddThemeConstantOverride("separation", 12);
        var debugLabel = UiKit.Label("Debug Tools", 22, UiKit.Gold, false);
        debugLabel.VerticalAlignment = VerticalAlignment.Center;
        debugHeader.AddChild(debugLabel);
        debugHeader.AddChild(UiKit.Spacer());
        _debugToggle = MakeCheckButton("Enabled", "Show level and gear test buttons.");
        debugHeader.AddChild(_debugToggle);
        _debugToggle.Toggled += on =>
        {
            if (_debugToggleSyncing) return;
            SetDebugEnabled(on);
        };
        box.AddChild(debugHeader);

        box.AddChild(BuildDebugPanel());

        var spacer = new Control { CustomMinimumSize = new Vector2(1, 6), MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddChild(spacer);

        Button exit = MakeButton("Exit Game", OnExit, 26, danger: true, minHeight: 62);
        exit.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        box.AddChild(exit);

        return WrapPage(box, new Vector2(880, 0), 30);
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
        var title = UiKit.Label("OPTIONS", 42, UiKit.Gold);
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
        contentPanel.AddChild(host);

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

        _optionsStatus = UiKit.Label("Changes apply immediately and save to user://settings.cfg.", 17, UiKit.Muted, false);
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

        _shadowsToggle = MakeCheckButton("Shadows", "Directional sun shadows.");
        _shadowsToggle.Toggled += on =>
        {
            if (_syncing) return;
            _settings.Shadows = on;
            CommitSettings();
        };
        tab.AddChild(_shadowsToggle);

        _renderScaleSlider = AddSliderRow(tab, "Render Scale", "3D resolution scale. Lower is faster; higher is sharper.",
            50, 200, 5, v => $"{v:0}%", v => { _settings.RenderScalePercent = (int)Math.Round(v); CommitSettings(); }, out _);

        _fovSlider = AddSliderRow(tab, "Field of View", "Vertical camera field of view in degrees.",
            60, 110, 1, v => $"{v:0} deg", v => { _settings.FovDegrees = (float)v; CommitSettings(); }, out _);

        _viewDistanceSlider = AddSliderRow(tab, "View Distance", "Far clip distance in meters. Lower shows less of the zone.",
            300, 1800, 50, v => $"{v:0} m", v => { _settings.ViewDistanceMeters = (float)v; CommitSettings(); }, out _);

        _uiScaleSlider = AddSliderRow(tab, "UI Scale", "Scale of all HUD and menu panels.",
            75, 150, 5, v => $"{v:0}%", v => { _settings.UiScalePercent = (int)Math.Round(v); CommitSettings(); }, out _);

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
        var hint = UiKit.Label("Every graphics feature gets a control here as it is added.", 17, UiKit.Muted, false);
        hint.VerticalAlignment = VerticalAlignment.Center;
        footer.AddChild(hint);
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
        _masterVolumeSlider = AddSliderRow(tab, "Master Volume", "Volume of the Master audio bus.",
            0, 100, 5, v => $"{v:0}%", v => { _settings.MasterVolumePercent = (int)Math.Round(v); CommitSettings(); }, out _);
        var note = UiKit.Label("Music and sound effect volume controls will be added to this tab later.", 18, UiKit.Muted, false);
        note.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        tab.AddChild(note);
        return tab;
    }

    private VBoxContainer BuildGameplayTab()
    {
        var tab = MakeTabContent();
        tab.AddChild(SectionTitle("GAMEPLAY"));
        _animationSpeedSlider = AddSliderRow(tab, "Animation Speed", "Walk and run animation speed. Clips also scale with the real movement speed.",
            25, 300, 5, v => $"{v / 100.0:0.00}x",
            v => { _settings.AnimationSpeedScale = (float)Math.Round(v / 100.0, 2); CommitSettings(); }, out _);
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 12);
        var note = UiKit.Label("Walk/run clips scale with real movement speed. Copy this value into the diagnostics report to send it back.", 17, UiKit.Muted, false);
        note.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        note.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        row.AddChild(note);
        Button copy = MakeButton("Copy Value", CopyAnimationSpeedValue, 19, minHeight: 44, paddingH: 18);
        row.AddChild(copy);
        tab.AddChild(row);
        return tab;
    }

    private void CopyAnimationSpeedValue()
    {
        string value = $"AnimationSpeedScale={_settings.AnimationSpeedScale:0.00}";
        try { DisplayServer.ClipboardSet(value); } catch { }
        if (_optionsStatus != null) _optionsStatus.Text = $"Copied '{value}' to clipboard. Paste it in chat.";
        GD.Print("Camp Check: " + value);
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
            DirAccess.MakeDirRecursiveAbsolute("user://diagnostics");
            string fileName = $"diagnostics-{DateTime.UtcNow:yyyyMMdd-HHmmss}.txt";
            string userRel = "user://diagnostics/" + fileName;
            using (Godot.FileAccess? file = Godot.FileAccess.Open(userRel, Godot.FileAccess.ModeFlags.Write))
            {
                if (file != null)
                {
                    file.StoreString(text);
                    savedPath = ProjectSettings.GlobalizePath(userRel);
                }
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning("Camp Check diagnostics: could not save report file: " + ex.Message);
        }
        bool copied = false;
        try { DisplayServer.ClipboardSet(text); copied = true; } catch { }
        DiagnosticsCopied = copied;
        string where = savedPath.Length > 0 ? $"saved to {savedPath}" : "file save failed";
        _diagnosticsStatus.Text = copied
            ? $"Copied {text.Length:N0} characters to the clipboard and {where}."
            : $"Could not copy to the clipboard; {where}.";
        GD.Print($"Camp Check diagnostics: {where} ({text.Length} chars), clipboard={(copied ? "yes" : "no")}");
        return copied || savedPath.Length > 0;
    }

    private string BuildFallbackDiagnostics()
    {
        return "CAMP CHECK DIAGNOSTICS REPORT\n" +
               $"Generated (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}\n" +
               $"AnimationSpeedScale={_settings.AnimationSpeedScale:0.00}\n" +
               $"FPS (engine): {Engine.GetFramesPerSecond():0.0}\n";
    }

    private VBoxContainer BuildControlsTab()
    {
        var tab = MakeTabContent();
        tab.AddChild(SectionTitle("CONTROLS"));
        var grid = new GridContainer { Columns = 2, MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 32);
        grid.AddThemeConstantOverride("v_separation", 7);
        (string Keys, string Action)[] rows =
        {
            ("W / S", "Move forward / back"),
            ("A / D", "Turn the character and camera together (character only while left mouse is held)"),
            ("Ctrl + A / D", "Strafe left / right"),
            ("Hold Left + Right mouse", "Move forward"),
            ("Right mouse drag", "Turn camera and snap character to camera forward (cursor hides, returns on release)"),
            ("Left mouse drag", "Turn only the camera (cursor hides, returns on release)"),
            ("Mouse wheel", "Zoom the camera"),
            ("Space", "Jump (moving jumps use the running jump)"),
            ("Shift", "Walk"),
            ("Tab / Click", "Select next target / select target"),
            ("F (or Q)", "Toggle auto-attack on the current target"),
            ("H", "Talk to the targeted NPC"),
            ("1-0, -, =", "Use ability slot"),
            ("E", "Character sheet"),
            ("V", "Spell book (filter by name, level range and category)"),
            ("J", "Quest journal"),
            ("M", "World map"),
            ("K", "UI edit mode"),
            ("X / Z", "Sit / crouch"),
            ("Esc", "Close window or open the Escape menu"),
        };
        foreach ((string keys, string action) in rows)
        {
            Label keyLabel = UiKit.Label(keys, 19, UiKit.Gold, false);
            keyLabel.CustomMinimumSize = new Vector2(300, 0);
            grid.AddChild(keyLabel);
            grid.AddChild(UiKit.Label(action, 19, UiKit.Text, false));
        }
        tab.AddChild(grid);
        return tab;
    }

    private static VBoxContainer MakeTabContent()
    {
        var tab = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(1180, 420) };
        tab.AddThemeConstantOverride("separation", 10);
        return tab;
    }

    private static Label SectionTitle(string text)
    {
        return UiKit.Label(text, 24, UiKit.Gold, false);
    }

    private Button MakeTabButton(string text, string tabId)
    {
        Button button = MakeButton(text, () => SelectTab(tabId), 21, minHeight: 48, paddingH: 28);
        button.CustomMinimumSize = new Vector2(190, 48);
        _tabButtons[tabId] = button;
        return button;
    }

    private static void StyleTab(Button button, bool active)
    {
        Color border = active ? UiKit.Gold : UiKit.PanelBorder;
        Color normalBg = active ? new Color(0.24f, 0.19f, 0.09f, 0.98f) : ButtonBg;
        Color hoverBg = active ? PrimaryHoverBg : ButtonHoverBg;
        button.AddThemeStyleboxOverride("normal", MakeBox(normalBg, border, 2, 8, 12, 20));
        button.AddThemeStyleboxOverride("hover", MakeBox(hoverBg, active ? UiKit.Gold : UiKit.Text, 2, 8, 12, 20));
        button.AddThemeColorOverride("font_color", active ? UiKit.Gold : UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", active ? UiKit.Gold : Colors.White);
    }

    private static PanelContainer WrapPage(Control content, Vector2 minimumSize, int padding)
    {
        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, CustomMinimumSize = minimumSize };
        panel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.PanelBorder, 14, 2, padding));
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
        _showFpsToggle.ButtonPressed = _settings.ShowFps;
        _renderScaleSlider.Value = _settings.RenderScalePercent;
        _fovSlider.Value = _settings.FovDegrees;
        _viewDistanceSlider.Value = _settings.ViewDistanceMeters;
        _uiScaleSlider.Value = _settings.UiScalePercent;
        _maxFpsSlider.Value = _settings.MaxFps;
        _animationSpeedSlider.Value = _settings.AnimationSpeedScale * 100.0;
        _masterVolumeSlider.Value = _settings.MasterVolumePercent;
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

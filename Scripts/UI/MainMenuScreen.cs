using CampCheck.Game.Characters;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Title screen and classic-EverQuest-style character creation screen.
/// Left: rotating 3D race doll. Right: name, gender, race, class, face, deity, 2 attribute points and home preview.
/// The lead adds this CanvasLayer, waits for <see cref="CharacterConfirmed"/>, then loads the starting zone.
/// </summary>
public partial class MainMenuScreen : CanvasLayer
{
    public event Action<CharacterDraft>? CharacterConfirmed;
    public event Action? QuitRequested;

    private readonly string? _assetsRoot;
    private readonly Random _nameRandom = new();
    private readonly List<RaceId> _races = Enum.GetValues<RaceId>().ToList();
    private readonly List<ClassId> _classChoices = new();
    private readonly List<DeityId> _deityChoices = new();
    private readonly Dictionary<StatId, StatRowWidgets> _statRows = new();
    private readonly Dictionary<GenderId, Button> _genderButtons = new();
    private readonly List<Button> _faceButtons = new();
    private readonly ButtonGroup _genderGroup = new();

    private CharacterDraft _draft;
    private bool _syncing;
    private bool _dollDirty = true;

    private Control _root = null!;
    private Control _titlePage = null!;
    private Control _creationPage = null!;
    private MenuCharacterDollView _doll = null!;

    private LineEdit _nameEdit = null!;
    private Button _randomNameButton = null!;
    private OptionButton _raceOption = null!;
    private OptionButton _classOption = null!;
    private OptionButton _deityOption = null!;
    private Label _raceDesc = null!;
    private Label _classDesc = null!;
    private Label _deityDesc = null!;
    private GridContainer _faceGrid = null!;
    private ButtonGroup? _faceGroup;
    private Label _pointsLeft = null!;
    private Label _errorLabel = null!;
    private Button _createButton = null!;

    private Label _dollCaption = null!;
    private Label _dollSubCaption = null!;
    private Label _homeCityLabel = null!;
    private Label _homeGuildLabel = null!;
    private Label _homeZoneLabel = null!;
    private Label _startSummary = null!;

    private sealed class StatRowWidgets
    {
        public PanelContainer Row = null!;
        public Label BaseLabel = null!;
        public Label BonusLabel = null!;
        public Label TotalLabel = null!;
        public Button Minus = null!;
        public Button Plus = null!;
    }

    public CharacterDraft CurrentDraft => _draft;
    public bool IsCreating { get; private set; }
    public MenuCharacterDollView DollView => _doll;

    public MainMenuScreen(string? assetsRoot = null)
    {
        _assetsRoot = assetsRoot;
        Layer = 60;
        Name = "MainMenu";
        _draft = CharacterCreationRules.CreateDefault();
        BuildUi();
        SanitizeDraft();
        RebuildRaceOption();
        RebuildClassChoices();
        RebuildDeityChoices();
        RebuildFaceButtons();
        RefreshAll();
        ShowTitle();
    }

    // ------------------------------------------------------------------ public flow

    public void ShowTitle()
    {
        IsCreating = false;
        if (_titlePage != null) _titlePage.Visible = true;
        if (_creationPage != null) _creationPage.Visible = false;
        Visible = true;
    }

    public void ShowCreation()
    {
        IsCreating = true;
        _titlePage.Visible = false;
        _creationPage.Visible = true;
        RefreshAll();
        _dollDirty = true;
        RefreshDoll(force: true);
    }

    public void SetDraft(CharacterDraft draft)
    {
        if (draft == null) return;
        _draft = draft.Clone();
        SanitizeDraft();
        RebuildClassChoices();
        RebuildDeityChoices();
        RebuildFaceButtons();
        RefreshAll();
    }

    /// <summary>Test/lead hook: validates the current options and raises CharacterConfirmed when valid.</summary>
    public bool ConfirmDraftForTest()
    {
        if (_nameEdit != null) _draft.Name = (_nameEdit.Text ?? "").Trim();
        bool valid = ConfirmCurrentDraft();
        return valid;
    }

    public void SelectRaceForTest(RaceId race)
    {
        if (!_races.Contains(race)) return;
        _draft.Race = race;
        SanitizeDraft();
        RebuildClassChoices();
        RebuildDeityChoices();
        RebuildFaceButtons();
        RefreshAll();
    }

    public void SelectClassForTest(ClassId cls)
    {
        if (!CharacterCreationRules.GetAvailableClasses(_draft.Race).Contains(cls)) return;
        _draft.Class = cls;
        SanitizeDraft();
        RebuildDeityChoices();
        RefreshAll();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Escape && IsCreating)
        {
            ShowTitle();
            GetViewport().SetInputAsHandled();
        }
    }

    private bool ConfirmCurrentDraft()
    {
        SanitizeDraft();
        IReadOnlyList<string> errors = CharacterCreationRules.Validate(_draft);
        RefreshErrors();
        if (errors.Count > 0) return false;
        CharacterConfirmed?.Invoke(_draft.Clone());
        return true;
    }

    // ------------------------------------------------------------------ UI construction

    private void BuildUi()
    {
        _root = new Control { Name = "MenuRoot", MouseFilter = Control.MouseFilterEnum.Stop };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var backdrop = new ColorRect
        {
            Color = new Color(0.018f, 0.025f, 0.040f, 1f),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        _root.AddChild(backdrop);
        backdrop.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var topBand = new ColorRect { Color = new Color(0.14f, 0.10f, 0.045f, 1f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(topBand);
        topBand.SetAnchorsPreset(Control.LayoutPreset.TopWide);
        topBand.OffsetBottom = 8f;

        var bottomBand = new ColorRect { Color = new Color(0.14f, 0.10f, 0.045f, 1f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(bottomBand);
        bottomBand.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        bottomBand.OffsetTop = -8f;

        BuildTitlePage();
        BuildCreationPage();
    }

    private void BuildTitlePage()
    {
        _titlePage = new Control { Name = "TitlePage", MouseFilter = Control.MouseFilterEnum.Pass };
        _root.AddChild(_titlePage);
        _titlePage.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var glow = new ColorRect { Color = new Color(0.10f, 0.07f, 0.035f, 0.32f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _titlePage.AddChild(glow);
        glow.SetAnchorsPreset(Control.LayoutPreset.Center);
        glow.OffsetLeft = -900f;
        glow.OffsetTop = -420f;
        glow.OffsetRight = 900f;
        glow.OffsetBottom = 420f;

        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        _titlePage.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var box = MakeVBox(12);
        box.CustomMinimumSize = new Vector2(1000, 0);
        box.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        center.AddChild(box);

        var overline = MenuStyles.Label("AN EVERQUEST-INSPIRED JOURNEY", 24, MenuStyles.Gold, false, true);
        overline.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(overline);

        var title = MenuStyles.Label("CAMP CHECK", 124, MenuStyles.Gold, false, true);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(title);

        var divider = MenuStyles.Divider();
        box.AddChild(divider);

        var subtitle = MenuStyles.Label("Classic Norrath, rebuilt in Godot", 34, MenuStyles.Parchment, false, true);
        subtitle.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(subtitle);

        var blurb = MenuStyles.Label(
            "Choose one of the twelve classic races and fourteen classes. Shape your attributes, swear to a deity, and begin in your home city at your class guild hall.",
            23, MenuStyles.Dim, true, false);
        blurb.HorizontalAlignment = HorizontalAlignment.Center;
        blurb.CustomMinimumSize = new Vector2(980, 0);
        box.AddChild(blurb);

        box.AddChild(new Control { CustomMinimumSize = new Vector2(1, 38) });

        var create = MakeButton("Create Character", primary: true, fontSize: 28, minHeight: 66);
        create.CustomMinimumSize = new Vector2(520, 66);
        create.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        create.Pressed += ShowCreation;
        box.AddChild(create);

        var quit = MakeButton("Quit", primary: false, fontSize: 24, minHeight: 54);
        quit.CustomMinimumSize = new Vector2(520, 54);
        quit.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        quit.Pressed += () => QuitRequested?.Invoke();
        box.AddChild(quit);

        box.AddChild(new Control { CustomMinimumSize = new Vector2(1, 26) });

        var footer = MenuStyles.Label("12 races  ·  14 classes  ·  classic deities  ·  20 attribute points", 20, MenuStyles.Dim, false, false);
        footer.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(footer);
    }

    private void BuildCreationPage()
    {
        _creationPage = new Control { Name = "CreationPage", MouseFilter = Control.MouseFilterEnum.Pass, Visible = false };
        _root.AddChild(_creationPage);
        _creationPage.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 28);
        margin.AddThemeConstantOverride("margin_top", 24);
        margin.AddThemeConstantOverride("margin_right", 28);
        margin.AddThemeConstantOverride("margin_bottom", 24);
        _creationPage.AddChild(margin);
        margin.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var columns = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        columns.AddThemeConstantOverride("separation", 20);
        margin.AddChild(columns);

        columns.AddChild(BuildDollPanel());
        columns.AddChild(BuildOptionsPanel());
    }

    private Control BuildDollPanel()
    {
        var panel = new PanelContainer
        {
            Name = "DollPanel",
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 0.39f,
        };
        panel.AddThemeStyleboxOverride("panel", MenuStyles.PanelBox(true));
        var box = MakeVBox(8);
        panel.AddChild(box);

        var header = new HBoxContainer();
        header.AddThemeConstantOverride("separation", 8);
        header.AddChild(MenuStyles.Label("CHARACTER PREVIEW", 24, MenuStyles.Gold, false, true));
        header.AddChild(UiKit.Spacer());
        var hint = MenuStyles.Label("DRAG TO ROTATE  ·  WHEEL TO ZOOM", 16, MenuStyles.Dim, false, false);
        hint.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(hint);
        box.AddChild(header);

        _doll = new MenuCharacterDollView();
        _doll.Initialize(_assetsRoot);
        _doll.CustomMinimumSize = new Vector2(480, 480);
        _doll.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        box.AddChild(_doll);

        _dollCaption = MenuStyles.Label("Unnamed Hero", 36, MenuStyles.Gold, false, true);
        _dollCaption.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_dollCaption);

        _dollSubCaption = MenuStyles.Label("", 20, MenuStyles.Parchment, false, false);
        _dollSubCaption.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_dollSubCaption);

        box.AddChild(MenuStyles.Divider());

        var homeTitle = MenuStyles.Label("YOUR STARTING HOME", 18, MenuStyles.Dim, false, false);
        homeTitle.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(homeTitle);

        _homeCityLabel = MenuStyles.Label("", 30, MenuStyles.Parchment, false, true);
        _homeCityLabel.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_homeCityLabel);

        _homeGuildLabel = MenuStyles.Label("", 22, MenuStyles.Gold, true, false);
        _homeGuildLabel.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_homeGuildLabel);

        _homeZoneLabel = MenuStyles.Label("", 18, MenuStyles.Dim, false, false);
        _homeZoneLabel.HorizontalAlignment = HorizontalAlignment.Center;
        box.AddChild(_homeZoneLabel);

        return panel;
    }

    private Control BuildOptionsPanel()
    {
        var panel = new PanelContainer
        {
            Name = "OptionsPanel",
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 0.61f,
        };
        panel.AddThemeStyleboxOverride("panel", MenuStyles.PanelBox(false));
        var outer = MakeVBox(8);
        panel.AddChild(outer);

        var header = new HBoxContainer();
        header.AddThemeConstantOverride("separation", 10);
        header.AddChild(MenuStyles.Label("CREATE CHARACTER", 36, MenuStyles.Gold, false, true));
        header.AddChild(UiKit.Spacer());
        var edition = MenuStyles.Label("CLASSIC CREATION  ·  YOUR STORY BEGINS", 17, MenuStyles.Dim, false, false);
        edition.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(edition);
        outer.AddChild(header);
        outer.AddChild(MenuStyles.Divider());

        var scroll = new ScrollContainer
        {
            Name = "OptionsScroll",
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        outer.AddChild(scroll);

        var content = MakeVBox(10);
        content.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        scroll.AddChild(content);

        BuildIdentitySection(content);
        BuildRaceClassSection(content);
        BuildDeitySection(content);
        BuildAttributesSection(content);
        BuildHomeSection(content);

        _errorLabel = MenuStyles.Label("", 20, MenuStyles.Red, true, false);
        _errorLabel.CustomMinimumSize = new Vector2(0, 26);
        outer.AddChild(_errorLabel);

        var footer = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        footer.AddThemeConstantOverride("separation", 12);
        var back = MakeButton("Back", primary: false, fontSize: 22, minHeight: 50);
        back.CustomMinimumSize = new Vector2(180, 50);
        back.Pressed += ShowTitle;
        footer.AddChild(back);
        footer.AddChild(UiKit.Spacer());
        _createButton = MakeButton("Create Character", primary: true, fontSize: 24, minHeight: 50);
        _createButton.CustomMinimumSize = new Vector2(320, 50);
        _createButton.Pressed += () => { _ = ConfirmDraftForTest(); };
        footer.AddChild(_createButton);
        outer.AddChild(footer);

        return panel;
    }

    private void BuildIdentitySection(VBoxContainer parent)
    {
        parent.AddChild(SectionTitle("NAME & APPEARANCE"));
        var nameRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        nameRow.AddThemeConstantOverride("separation", 10);
        _nameEdit = new LineEdit
        {
            PlaceholderText = "Enter a name (letters only, 2-15)",
            MaxLength = 15,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        };
        MenuStyles.StyleField(_nameEdit, 23);
        _nameEdit.TextChanged += OnNameChanged;
        _nameEdit.TextSubmitted += _ => { ConfirmDraftForTest(); };
        nameRow.AddChild(_nameEdit);

        _randomNameButton = MakeButton("Random Name", primary: false, fontSize: 20, minHeight: 46);
        _randomNameButton.CustomMinimumSize = new Vector2(190, 46);
        _randomNameButton.Pressed += OnRandomName;
        nameRow.AddChild(_randomNameButton);
        parent.AddChild(nameRow);

        var appearance = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        appearance.AddThemeConstantOverride("separation", 26);

        var genderCol = MakeVBox(4);
        genderCol.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
        genderCol.AddChild(MenuStyles.Label("GENDER", 17, MenuStyles.Dim, false, false));
        var genderRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        genderRow.AddThemeConstantOverride("separation", 8);
        foreach (GenderId gender in CharacterCreationRules.GetGenders())
        {
            GenderId captured = gender;
            var button = MakeButton(gender.ToString(), primary: false, fontSize: 20, minHeight: 42);
            button.ToggleMode = true;
            button.ButtonGroup = _genderGroup;
            button.CustomMinimumSize = new Vector2(130, 42);
            button.Pressed += () =>
            {
                if (_syncing) return;
                _draft.Gender = captured;
                RefreshAll();
            };
            _genderButtons[gender] = button;
            genderRow.AddChild(button);
        }
        genderCol.AddChild(genderRow);
        appearance.AddChild(genderCol);

        var faceCol = MakeVBox(4);
        faceCol.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        faceCol.AddChild(MenuStyles.Label("FACE", 17, MenuStyles.Dim, false, false));
        _faceGrid = new GridContainer { Columns = 10, MouseFilter = Control.MouseFilterEnum.Pass };
        _faceGrid.AddThemeConstantOverride("h_separation", 6);
        _faceGrid.AddThemeConstantOverride("v_separation", 6);
        faceCol.AddChild(_faceGrid);
        appearance.AddChild(faceCol);

        parent.AddChild(appearance);
    }

    private void BuildRaceClassSection(VBoxContainer parent)
    {
        parent.AddChild(SectionTitle("RACE & CLASS"));
        var columns = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        columns.AddThemeConstantOverride("separation", 22);

        var raceCol = MakeVBox(5);
        raceCol.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        raceCol.AddChild(MenuStyles.Label("RACE", 17, MenuStyles.Dim, false, false));
        _raceOption = new OptionButton { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true };
        MenuStyles.StyleOption(_raceOption, 22);
        _raceOption.ItemSelected += OnRaceSelected;
        raceCol.AddChild(_raceOption);
        _raceDesc = MenuStyles.Label("", 18, MenuStyles.Parchment, true, false);
        _raceDesc.CustomMinimumSize = new Vector2(0, 64);
        raceCol.AddChild(_raceDesc);
        columns.AddChild(raceCol);

        var classCol = MakeVBox(5);
        classCol.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        classCol.AddChild(MenuStyles.Label("CLASS", 17, MenuStyles.Dim, false, false));
        _classOption = new OptionButton { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true };
        MenuStyles.StyleOption(_classOption, 22);
        _classOption.ItemSelected += OnClassSelected;
        classCol.AddChild(_classOption);
        _classDesc = MenuStyles.Label("", 18, MenuStyles.Parchment, true, false);
        _classDesc.CustomMinimumSize = new Vector2(0, 64);
        classCol.AddChild(_classDesc);
        columns.AddChild(classCol);

        parent.AddChild(columns);
    }

    private void BuildDeitySection(VBoxContainer parent)
    {
        parent.AddChild(SectionTitle("RELIGION & DEITY"));
        _deityOption = new OptionButton { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true };
        MenuStyles.StyleOption(_deityOption, 22);
        _deityOption.ItemSelected += OnDeitySelected;
        parent.AddChild(_deityOption);
        _deityDesc = MenuStyles.Label("", 18, MenuStyles.Parchment, true, false);
        parent.AddChild(_deityDesc);
    }

    private void BuildAttributesSection(VBoxContainer parent)
    {
        var header = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        header.AddThemeConstantOverride("separation", 10);
        header.AddChild(SectionTitle("ATTRIBUTES"));
        header.AddChild(UiKit.Spacer());
        _pointsLeft = MenuStyles.Label("", 22, MenuStyles.Gold, false, true);
        _pointsLeft.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_pointsLeft);
        var reset = MakeButton("Reset Points", primary: false, fontSize: 18, minHeight: 38);
        reset.CustomMinimumSize = new Vector2(150, 38);
        reset.Pressed += () =>
        {
            _draft.BonusPoints.Clear();
            RefreshAll();
        };
        header.AddChild(reset);
        parent.AddChild(header);

        var help = MenuStyles.Label(
            "You have 20 attribute points to assign. Press + to add 1 point and - to remove it. Hover a row to see what the attribute does.",
            18, MenuStyles.Dim, true, false);
        parent.AddChild(help);

        var rows = MakeVBox(4);
        foreach (StatId stat in StatIds.All)
        {
            StatId captured = stat;
            var row = new PanelContainer
            {
                MouseFilter = Control.MouseFilterEnum.Stop,
                TooltipText = StatIds.DisplayName(stat),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            };
            row.AddThemeStyleboxOverride("panel", MenuStyles.RowBox());
            var line = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
            line.AddThemeConstantOverride("separation", 8);

            var code = MenuStyles.Label(StatIds.Code(stat), 21, MenuStyles.Gold, false, true);
            code.CustomMinimumSize = new Vector2(52, 0);
            line.AddChild(code);

            var name = MenuStyles.Label(StatIds.DisplayName(stat), 19, MenuStyles.Parchment, false, false);
            name.CustomMinimumSize = new Vector2(118, 0);
            line.AddChild(name);

            var baseLabel = MenuStyles.Label("0", 19, MenuStyles.Dim, false, false);
            baseLabel.HorizontalAlignment = HorizontalAlignment.Right;
            baseLabel.CustomMinimumSize = new Vector2(52, 0);
            line.AddChild(baseLabel);

            var bonusLabel = MenuStyles.Label("", 19, MenuStyles.Green, false, false);
            bonusLabel.HorizontalAlignment = HorizontalAlignment.Right;
            bonusLabel.CustomMinimumSize = new Vector2(42, 0);
            line.AddChild(bonusLabel);

            var totalLabel = MenuStyles.Label("0", 22, MenuStyles.Parchment, false, false);
            totalLabel.HorizontalAlignment = HorizontalAlignment.Right;
            totalLabel.CustomMinimumSize = new Vector2(52, 0);
            line.AddChild(totalLabel);

            var summary = MenuStyles.Label(StatIds.Summary(stat), 16, MenuStyles.Dim, false, false);
            summary.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            summary.VerticalAlignment = VerticalAlignment.Center;
            line.AddChild(summary);

            var minus = MakeButton("-", primary: false, fontSize: 22, minHeight: 36);
            minus.CustomMinimumSize = new Vector2(40, 36);
            minus.Pressed += () => AdjustBonus(captured, -1);
            line.AddChild(minus);

            var plus = MakeButton("+", primary: false, fontSize: 22, minHeight: 36);
            plus.CustomMinimumSize = new Vector2(40, 36);
            plus.Pressed += () => AdjustBonus(captured, 1);
            line.AddChild(plus);

            row.AddChild(line);
            rows.AddChild(row);
            _statRows[stat] = new StatRowWidgets
            {
                Row = row,
                BaseLabel = baseLabel,
                BonusLabel = bonusLabel,
                TotalLabel = totalLabel,
                Minus = minus,
                Plus = plus,
            };
        }
        parent.AddChild(rows);
    }

    private void BuildHomeSection(VBoxContainer parent)
    {
        parent.AddChild(SectionTitle("STARTING CITY & GUILD HALL"));
        _startSummary = MenuStyles.Label("", 19, MenuStyles.Parchment, true, false);
        parent.AddChild(_startSummary);
    }

    private static Label SectionTitle(string text)
    {
        return MenuStyles.Label(text, 24, MenuStyles.Gold, false, true);
    }

    // ------------------------------------------------------------------ C# control helpers

    private static VBoxContainer MakeVBox(int separation)
    {
        var box = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        box.AddThemeConstantOverride("separation", separation);
        return box;
    }

    private static Button MakeButton(string text, bool primary, int fontSize, int minHeight)
    {
        var button = new Button { Text = text, SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin };
        MenuStyles.StyleButton(button, primary, fontSize, minHeight);
        return button;
    }

    // ------------------------------------------------------------------ option lists

    private void RebuildRaceOption()
    {
        bool old = _syncing;
        _syncing = true;
        try
        {
            _raceOption.Clear();
            foreach (RaceId race in _races)
                _raceOption.AddItem(ClassicCharacterData.GetRace(race).Name);
            _raceOption.Selected = Math.Max(0, _races.IndexOf(_draft.Race));
        }
        finally { _syncing = old; }
    }

    private void RebuildClassChoices()
    {
        bool old = _syncing;
        _syncing = true;
        try
        {
            IReadOnlyList<ClassId> available = CharacterCreationRules.GetAvailableClasses(_draft.Race);
            _classChoices.Clear();
            _classChoices.AddRange(available);
            if (!_classChoices.Contains(_draft.Class) && _classChoices.Count > 0) _draft.Class = _classChoices[0];
            _classOption.Clear();
            foreach (ClassId cls in _classChoices)
                _classOption.AddItem(ClassicCharacterData.GetClass(cls).Name);
            _classOption.Selected = Math.Max(0, _classChoices.IndexOf(_draft.Class));
        }
        finally { _syncing = old; }
    }

    private void RebuildDeityChoices()
    {
        bool old = _syncing;
        _syncing = true;
        try
        {
            IReadOnlyList<DeityId> available = CharacterCreationRules.GetAvailableDeities(_draft.Race, _draft.Class);
            _deityChoices.Clear();
            _deityChoices.AddRange(available);
            if (!_deityChoices.Contains(_draft.Deity) && _deityChoices.Count > 0) _draft.Deity = _deityChoices[0];
            _deityOption.Clear();
            foreach (DeityId deityId in _deityChoices)
                _deityOption.AddItem(ClassicCharacterData.GetDeity(deityId).DisplayName);
            _deityOption.Selected = Math.Max(0, _deityChoices.IndexOf(_draft.Deity));
        }
        finally { _syncing = old; }
    }

    private void RebuildFaceButtons()
    {
        bool old = _syncing;
        _syncing = true;
        try
        {
            foreach (Node child in _faceGrid.GetChildren())
            {
                _faceGrid.RemoveChild(child);
                child.Free();
            }
            _faceButtons.Clear();
            _faceGroup = new ButtonGroup();
            IReadOnlyList<int> faces = CharacterCreationRules.GetFaces(_draft.Race);
            if (faces.Count > 0)
                _draft.FaceIndex = Math.Clamp(_draft.FaceIndex, 0, faces.Count - 1);
            else
                _draft.FaceIndex = 0;
            foreach (int face in faces)
            {
                int captured = face;
                var button = new Button
                {
                    Text = (face + 1).ToString(),
                    ToggleMode = true,
                    ButtonGroup = _faceGroup,
                    ButtonPressed = face == _draft.FaceIndex,
                    CustomMinimumSize = new Vector2(58, 40),
                };
                MenuStyles.StyleButton(button, primary: false, fontSize: 19, minHeight: 40);
                button.Pressed += () =>
                {
                    if (_syncing) return;
                    _draft.FaceIndex = captured;
                    RefreshAll();
                };
                _faceButtons.Add(button);
                _faceGrid.AddChild(button);
            }
        }
        finally { _syncing = old; }
    }

    // ------------------------------------------------------------------ event handlers

    private void OnNameChanged(string newText)
    {
        if (_syncing) return;
        _draft.Name = newText ?? "";
        RefreshSummary();
        RefreshErrors();
    }

    private void OnRandomName()
    {
        string name = _draft.Name;
        for (int i = 0; i < 6; i++)
        {
            string pick = CharacterCreationRules.SuggestName(_draft.Race, _draft.Gender, _nameRandom);
            if (!string.Equals(pick, _draft.Name, StringComparison.OrdinalIgnoreCase)) { name = pick; break; }
        }
        _draft.Name = name;
        bool old = _syncing;
        _syncing = true;
        try
        {
            _nameEdit.Text = name;
            _nameEdit.CaretColumn = name.Length;
        }
        finally { _syncing = old; }
        RefreshSummary();
        RefreshErrors();
    }

    private void OnRaceSelected(long index)
    {
        if (_syncing) return;
        if (index < 0 || index >= _races.Count) return;
        int oldFace = _draft.FaceIndex;
        _draft.Race = _races[(int)index];
        SanitizeDraft();
        if (_draft.FaceIndex == 0 && oldFace > 0) _draft.FaceIndex = 0;
        RebuildClassChoices();
        RebuildDeityChoices();
        RebuildFaceButtons();
        RefreshAll();
    }

    private void OnClassSelected(long index)
    {
        if (_syncing) return;
        if (index < 0 || index >= _classChoices.Count) return;
        _draft.Class = _classChoices[(int)index];
        SanitizeDraft();
        RebuildDeityChoices();
        RefreshAll();
    }

    private void OnDeitySelected(long index)
    {
        if (_syncing) return;
        if (index < 0 || index >= _deityChoices.Count) return;
        _draft.Deity = _deityChoices[(int)index];
        RefreshSummary();
        RefreshErrors();
    }

    private void AdjustBonus(StatId stat, int delta)
    {
        if (delta == 0) return;
        int current = _draft.BonusIn(stat);
        if (delta > 0)
        {
            int remaining = CharacterCreationRules.BonusAttributePoints - _draft.TotalBonusPoints;
            if (remaining <= 0 || current >= CharacterCreationRules.BonusAttributePoints) return;
            _draft.SetBonus(stat, current + 1);
        }
        else
        {
            if (current <= 0) return;
            _draft.SetBonus(stat, current - 1);
        }
        RefreshAll();
    }

    // ------------------------------------------------------------------ sync/refresh

    private void SanitizeDraft()
    {
        _draft ??= CharacterCreationRules.CreateDefault();
        if (!_races.Contains(_draft.Race)) _draft.Race = RaceId.WoodElf;
        IReadOnlyList<ClassId> classes = CharacterCreationRules.GetAvailableClasses(_draft.Race);
        if (!classes.Contains(_draft.Class) && classes.Count > 0) _draft.Class = classes[0];
        IReadOnlyList<DeityId> deities = CharacterCreationRules.GetAvailableDeities(_draft.Race, _draft.Class);
        if (!deities.Contains(_draft.Deity) && deities.Count > 0) _draft.Deity = deities[0];
        if (!Enum.IsDefined(_draft.Gender)) _draft.Gender = GenderId.Male;
        int faceCount = CharacterCreationRules.GetFaces(_draft.Race).Count;
        _draft.FaceIndex = faceCount > 0 ? Math.Clamp(_draft.FaceIndex, 0, faceCount - 1) : 0;
        _draft.Name ??= "";
        var clean = new Dictionary<StatId, int>();
        int remaining = CharacterCreationRules.BonusAttributePoints;
        foreach (StatId stat in StatIds.All)
        {
            if (!_draft.BonusPoints.TryGetValue(stat, out int value) || value <= 0) continue;
            int take = Math.Min(value, remaining);
            if (take > 0) { clean[stat] = take; remaining -= take; }
        }
        _draft.BonusPoints = clean;
    }

    private void RefreshAll()
    {
        _syncing = true;
        try
        {
            _raceOption.Selected = Math.Max(0, _races.IndexOf(_draft.Race));
            _classOption.Selected = Math.Max(0, _classChoices.IndexOf(_draft.Class));
            _deityOption.Selected = Math.Max(0, _deityChoices.IndexOf(_draft.Deity));

            string name = _draft.Name ?? "";
            if (_nameEdit.Text != name)
            {
                _nameEdit.Text = name;
                _nameEdit.CaretColumn = name.Length;
            }
            foreach (KeyValuePair<GenderId, Button> kv in _genderButtons)
                kv.Value.ButtonPressed = kv.Key == _draft.Gender;
            for (int i = 0; i < _faceButtons.Count; i++)
                _faceButtons[i].ButtonPressed = i == _draft.FaceIndex;
        }
        finally { _syncing = false; }

        RefreshStats();
        RefreshSummary();
        RefreshErrors();

        _dollDirty = true;
        if (_creationPage.Visible) RefreshDoll(force: false);
    }

    private void RefreshStats()
    {
        int totalBonus = _draft.TotalBonusPoints;
        int remaining = Math.Max(0, CharacterCreationRules.BonusAttributePoints - totalBonus);
        _pointsLeft.Text = $"Bonus points left: {remaining} / {CharacterCreationRules.BonusAttributePoints}";
        _pointsLeft.AddThemeColorOverride("font_color", remaining == 0 ? MenuStyles.Green : MenuStyles.Gold);

        RaceDef race = ClassicCharacterData.GetRace(_draft.Race);
        ClassDef cls = ClassicCharacterData.GetClass(_draft.Class);
        Dictionary<StatId, int> baseStats = CharacterCreationRules.GetBaseStats(_draft.Race, _draft.Class);
        Dictionary<StatId, int> totals = CharacterCreationRules.GetStartingStatsWithBonus(_draft);

        foreach (StatId stat in StatIds.All)
        {
            if (!_statRows.TryGetValue(stat, out StatRowWidgets? row)) continue;
            int bonus = _draft.BonusIn(stat);
            int baseValue = baseStats.TryGetValue(stat, out int b) ? b : 0;
            int total = totals.TryGetValue(stat, out int t) ? t : baseValue + bonus;
            row.BaseLabel.Text = baseValue.ToString();
            row.BonusLabel.Text = bonus > 0 ? $"+{bonus}" : "";
            row.TotalLabel.Text = total.ToString();
            row.TotalLabel.AddThemeColorOverride("font_color", bonus > 0 ? MenuStyles.Green : MenuStyles.Parchment);
            row.Minus.Disabled = bonus <= 0;
            row.Plus.Disabled = remaining <= 0 || bonus >= CharacterCreationRules.BonusAttributePoints;

            int racial = race.BaseStats.TryGetValue(stat, out int rb) ? rb : 75;
            int adj = cls.StatAdjustments.TryGetValue(stat, out int a) ? a : 0;
            row.Row.TooltipText =
                $"{StatIds.DisplayName(stat)} ({StatIds.Code(stat)})\n{StatIds.Summary(stat)}\n\n" +
                $"Racial base: {racial}\nClass adjustment: {adj:+#;-#;0}\nCreation bonus: +{bonus}\nTotal: {total}";
        }
    }

    private void RefreshSummary()
    {
        RaceDef race = ClassicCharacterData.GetRace(_draft.Race);
        ClassDef cls = ClassicCharacterData.GetClass(_draft.Class);
        DeityDef deity = ClassicCharacterData.GetDeity(_draft.Deity);
        StartLocationDef start = StartLocationResolver.Get(_draft.Race, _draft.Class);

        _raceDesc.Text = $"{race.Name} — {race.Note}  ({race.HeightFeet:0.#} ft / {race.HeightMeters:0.00} m)";
        _classDesc.Text = $"{cls.Name} ({cls.Archetype}) — {cls.Role}  Primary: {cls.PrimaryAttributes}. Classic bonus: {cls.ClassicBonusPoints} points (this game uses {CharacterCreationRules.BonusAttributePoints}).";
        _deityDesc.Text = $"{deity.DisplayName} — {deity.Alignment}. {deity.Summary}";

        string displayName = string.IsNullOrWhiteSpace(_draft.Name) ? "Unnamed Hero" : _draft.Name.Trim();
        _dollCaption.Text = displayName;
        _dollSubCaption.Text = $"{race.Name} {_draft.Gender} {cls.Name}  ·  Face {_draft.FaceIndex + 1}  ·  {deity.Name}";
        _homeCityLabel.Text = start.CityName;
        _homeGuildLabel.Text = start.GuildHallName;
        _homeZoneLabel.Text = $"{start.ZoneName} ({start.ZoneCode})  ·  {race.HeightFeet:0.#} ft / {race.HeightMeters:0.00} m";
        _startSummary.Text =
            $"You will begin in {start.CityName} in {start.ZoneName} ({start.ZoneCode}), inside the {start.GuildHallName}. " +
            $"Your guild master is the {start.GuildMasterTitle}.\n{start.Note}";
    }

    private void RefreshErrors()
    {
        IReadOnlyList<string> errors = CharacterCreationRules.Validate(_draft);
        _errorLabel.Text = errors.Count == 0
            ? "Ready. Click Create Character to enter Norrath."
            : string.Join("  ", errors);
        _errorLabel.AddThemeColorOverride("font_color", errors.Count == 0 ? MenuStyles.Green : MenuStyles.Red);
        _createButton.Disabled = errors.Count > 0;
    }

    private void RefreshDoll(bool force)
    {
        if (!force && !_creationPage.Visible)
        {
            _dollDirty = true;
            return;
        }
        _doll.ShowCharacter(_draft.Race, _draft.Class, _draft.Gender, _draft.FaceIndex);
        _dollDirty = false;
    }
}

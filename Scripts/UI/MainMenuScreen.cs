using static CampCheck.UI.Folio;
using CampCheck.Game;
using CampCheck.Game.Content;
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


    private CharacterDraft _draft;
    private bool _syncing;
    private bool _dollDirty = true;

    private Control _root = null!;
    private Control _titlePage = null!;
    private Control _creationPage = null!;
    private MenuCharacterDollView _doll = null!;

    private LineEdit _nameEdit = null!;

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
    private Label _alignment = null!;

    private sealed class StatRowWidgets
    {
        public Control Row = null!;

        public Label BonusLabel = null!;
        public Label TotalLabel = null!;
        public Button Minus = null!;
        public Button Plus = null!;
    }

    public CharacterDraft CurrentDraft => _draft;
    public bool IsCreating { get; private set; }
    public MenuCharacterDollView DollView => _doll;

    private readonly IReadOnlyList<CharacterSave> _saves;
    public CharacterSave? SelectedSave { get; private set; }

    public MainMenuScreen(string? assetsRoot = null, IReadOnlyList<CharacterSave>? saves = null)
    {
        _saves = saves ?? Array.Empty<CharacterSave>();
        _assetsRoot = assetsRoot;
        Layer = 60;
        Name = "MainMenu";
        _draft = CharacterCreationRules.CreateDefault();
        BuildUi();
        SanitizeDraft();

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
        _doll.AdjustZoom(1 / _doll.Zoom);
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
        if (_saves.Any(c => c.Draft.Name.Equals(_draft.Name, StringComparison.OrdinalIgnoreCase)))
        {
            _errorLabel.Text = "That name is already in use. Choose a different name or return to character select.";
            _errorLabel.AddThemeColorOverride("font_color", MenuStyles.Red);
            return false;
        }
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

    private static readonly string[] ClassIcons = ["sword", "cross", "shield", "bow", "Face", "leaf", "Hands", "note", "sword", "book", "moon", "star", "Finger", "eye"];
    private void BuildTitlePage()
    {
        if (_saves.Count == 0)
        {
            _titlePage = At(_root, new Control { Name = "Welcome" }, 0, 0, 900, 470);
            void CenterWelcome()
            {
                _titlePage.Scale = Vector2.One * Math.Min(1, Math.Min(_root.Size.X / 960, _root.Size.Y / 520));
                _titlePage.Position = (_root.Size - _titlePage.Size * _titlePage.Scale) / 2;
            }
            _root.Resized += CenterWelcome;
            CenterWelcome();
            At(_titlePage, CourtTheme.Seal(), 200, 0, 500, 160);
            Txt(_titlePage, "CAMP CHECK", 0, 168, 900, 92, 64, Gold, true, Center, space: 10);
            Rule(_titlePage, 155, 300, 590);
            Btn(_titlePage, "Create Character", 230, 362, 440, 82, ShowCreation, true, 30);
            return;
        }

        int selected = 0;
        var page = _titlePage = Window(_root, 1880, 1310, "CHARACTER SELECT", "Camp Check", "person",
            () => QuitRequested?.Invoke(), out var badge, out _, "Drag to rotate    •    Scroll to zoom", "Camp Check");
        badge.Text = _saves.Count == 1 ? "1 character" : $"{_saves.Count} characters";
        Box(page, 44, 202, 770, 994);
        Box(page, 105, 352, 648, 648, "10161d", "2c2822", 324);
        var doll = At(page, new CharacterDollView { CustomMinimumSize=Vector2.Zero }, 64, 220, 730, 826);
        doll.SetAutoRotate(false);
        var name = Txt(page, "", 64, 1042, 730, 68, 42, Gold, true, Center);
        var details = Txt(page, "", 64, 1114, 730, 50, 26, "c9c0af", align: Center);
        Box(page, 850, 202, 986, 858);
        Section(page, "YOUR CHARACTERS", 886, 232, 912);
        Scroll(page, 874, 296, 938, 740, out var list, 12);
        var rows = new List<Button>();
        void SelectSave(int index)
        {
            selected = index;
            var save = _saves[index];
            var actor = new CharacterState(save.Draft.Clone());
            actor.RestoreSave(save);
            doll.SetCharacter(actor, _assetsRoot);
            doll.AdjustZoom(0);
            name.Text = actor.Name;
            details.Text = $"Level {save.Level}    ·    {actor.RaceName} {actor.ClassName}";
            for (int i = 0; i < rows.Count; ++i)
                rows[i].AddThemeStyleboxOverride("normal", i == index ? Highlight() : Style("12141b", "201e1b"));
        }
        foreach (var save in _saves)
        {
            int index = rows.Count;
            var row = Row(list, 134, () => SelectSave(index));
            row.Name = $"Character{index}";
            rows.Add(row);
            var draft = save.Draft;
            var cls = ClassicCharacterData.GetClass(draft.Class);
            var race = ClassicCharacterData.GetRace(draft.Race);
            var zone = ClassicZoneContentDatabase.ZoneDisplayName(save.Zone);
            int icon = Array.IndexOf(Enum.GetValues<ClassId>(), draft.Class);
            Icon(row, ClassIcons[icon], 24, 21, 92, draft.Class == ClassId.Bard ? 4 : 1 + icon % 7);
            Txt(row, draft.Name, 142, 12, 568, 58, 34, Gold, true);
            Txt(row, $"{race.Name} {cls.Name}    ·    {zone}", 142, 72, 740, 43, 23, "b3a997");
            Box(row, 750, 24, 140, 50, "24221f", "614f32", 14);
            Txt(row, $"Level {save.Level}", 750, 24, 140, 50, 22, Gold, align: Center);
        }
        SelectSave(0);
        Btn(page, "Quit", 850, 1104, 156, 92, () => QuitRequested?.Invoke(), size: 26);
        Btn(page, "Create Character", 1026, 1104, 368, 92, ShowCreation, size: 26);
        Btn(page, "Enter World", 1414, 1104, 422, 92, () =>
        {
            SelectedSave = _saves[selected];
            CharacterConfirmed?.Invoke(SelectedSave.Draft.Clone());
        }, true, 30).Name = "EnterWorld";
    }

    private readonly Dictionary<RaceId, Button> _raceRows = new();
    private readonly Dictionary<ClassId, Button> _classRows = new();
    private Label _classCount = null!, _suggested = null!, _nameCount = null!;
    private void BuildCreationPage()
    {
        var p = _creationPage = Window(_root, 2480, 1704, "CHARACTER CREATION", "Choose a race, a class and a face, then step into Norrath",
            "star", ShowTitle, out _dollCaption, out _, "12 classic races   •   14 classes   •   17 deities      •      Faces are preset per race and gender", "Classic era rules  ·  Level 1 start");
        Box(p, 46, 192, 424, 1410);
        Box(p, 494, 192, 448, 1410);
        Txt(p, "RACE", 72, 204, 184, 60, 27, Gold, true, space: 4);
        Txt(p, "12 races · classes", 250, 204, 194, 60, 21, Muted, align: Right);
        Txt(p, "CLASS", 520, 204, 198, 60, 27, Gold, true, space: 4);
        _classCount = Txt(p, "", 760, 204, 156, 60, 21, Muted, align: Right);
        Rule(p, 48, 272, 420); Rule(p, 496, 272, 444);
        string[] races = ["person", "hammer", "star", "leaf", "crown", "moon", "Finger", "hammer", "Neck", "hammer", "note", "star"];
        int[] tones = [1, 2, 5, 6, 4, 5, 6, 2, 6, 2, 7, 3, 6, 5];
        int i = 0;
        foreach (var race in _races)
        {
            var def = ClassicCharacterData.GetRace(race);
            _raceRows[race] = Choice(64, 288 + 84 * i, 388, def.Name, def.PlayableClasses.Count.ToString(), races[i], tones[i], () => OnRaceSelected(_races.IndexOf(race)));
            i++;
        }
        i = 0;
        foreach (var cls in Enum.GetValues<ClassId>())
        {
            var def = ClassicCharacterData.GetClass(cls);
            _classRows[cls] = Choice(512, 288 + 84 * i, 412, def.Name, def.Archetype.ToUpperInvariant(), ClassIcons[i], cls.ToString() == "Bard" ? 4 : tones[i], () => OnClassSelected(_classChoices.IndexOf(cls)));
            i++;
        }
        Button Choice(int x, int y, int w, string title, string hint, string icon, int tone, Action press)
        {
            var b = Btn(p, "", x, y, w, 80, press);
            Icon(b, icon, 16, 10, 60, tone);
            Txt(b, title, 94, 0, 228, 80, title.Length > 10 ? 23 : 27, Gold, true);
            Txt(b, hint, w - 112, 0, 94, 80, 17, Muted, align: Right, bold: true, space: 1);
            return b;
        }
        Rule(p, 496, 1502, 444);
        _classDesc = Txt(p, "", 520, 1507, 396, 88, 20, Muted, wrap: true);
        Txt(p, "GENDER", 966, 193, 260, 58, 21, "d3ac5c", bold: true, space: 3);
        foreach (var gender in CharacterCreationRules.GetGenders())
        {
            var b = Btn(p, gender.ToString(), gender == GenderId.Female ? 1274 : 1390, 194, 108, 56, () => { _draft.Gender = gender; RefreshAll(); }, size: 22);
            _genderButtons[gender] = b;
        }
        Box(p, 966, 268, 528, 940, "090e13");
        _doll = At(p, new MenuCharacterDollView(), 970, 274, 520, 864);
        _doll.Initialize(_assetsRoot);
        _doll.TooltipText = "Scroll to zoom to the face   ·   Drag to rotate";
        Txt(p, "●  LEVEL 1", 997, 286, 200, 48, 20, Gold, bold: true, space: 2);
        _dollSubCaption = Txt(p, "", 970, 1140, 520, 60, 25, Gold, true, Center);
        Txt(p, "FACE", 966, 1212, 165, 52, 21, "d3ac5c", bold: true, space: 3);
        _homeZoneLabel = Txt(p, "", 1138, 1212, 356, 52, 21, Muted, align: Right);
        _faceGrid = At(p, new GridContainer { Columns = 5 }, 966, 1264, 528, 204);
        foreach (string key in new[] { "h_separation", "v_separation" }) _faceGrid.AddThemeConstantOverride(key, 12);
        Txt(p, "NAME", 966, 1474, 192, 50, 21, "d3ac5c", bold: true, space: 3);
        _nameCount = Txt(p, "", 1250, 1474, 244, 50, 21, Muted, align: Right);
        _nameEdit = At(p, new LineEdit { MaxLength = CharacterCreationRules.MaxNameLength, PlaceholderText = "Enter a name" }, 966, 1526, 528, 76);
        Field(_nameEdit, 30);
        _nameEdit.TextChanged += OnNameChanged;
        _nameEdit.TextSubmitted += _ => ConfirmCurrentDraft();
        Box(p, 1518, 192, 916, 588);
        Section(p, "Deity", 1548, 210, 854);
        _deityOption = At(p, new OptionButton { FitToLongestItem = false, ClipText = true }, 1548, 254, 856, 72);
        Field(_deityOption);
        _deityOption.ItemSelected += OnDeitySelected;
        Box(p, 1548, 342, 118, 42, "18201b", "405c44", 10);
        _alignment = Txt(p, "", 1548, 342, 118, 42, 17, Green, align: Center, bold: true, space: 1);
        _deityDesc = Txt(p, "", 1682, 328, 720, 94, 21, Muted, wrap: true);
        Rule(p, 1548, 424, 856);
        Section(p, "Starting City", 1548, 438, 856);
        Icon(p, "flag", 1548, 482, 56);
        _homeCityLabel = Txt(p, "", 1622, 476, 780, 54, 27, Gold, true);
        _homeGuildLabel = Txt(p, "", 1622, 530, 780, 38, 22, Muted);
        Rule(p, 1548, 578, 856);
        Section(p, "Racial Traits", 1548, 592, 856);
        _startSummary = Txt(p, "", 1548, 634, 856, 40, 22, "cdc4b2");
        _raceDesc = Txt(p, "", 1548, 681, 856, 86, 22, Muted, wrap: true);
        Box(p, 1518, 800, 916, 566);
        Section(p, "Attributes", 1548, 827, 538);
        _pointsLeft = Txt(p, "", 2088, 820, 316, 52, 22, Green, align: Right, bold: true);
        i = 0;
        foreach (var stat in StatIds.All)
        {
            int y = 882 + i++ * 60;
            var row = new StatRowWidgets();
            row.Row = At(p, new Control(), 1548, y, 636, 48);
            Txt(row.Row, StatIds.DisplayName(stat), 0, 0, 500, 48);
            row.TotalLabel = Txt(p, "", 2110, y, 120, 48, 26, White, align: Right, bold: true);
            row.BonusLabel = Txt(p, "", 2234, y, 46, 48, 22, Gold, align: Right);
            row.Minus = Btn(p, "−", 2292, y, 48, 48, () => AdjustBonus(stat, -1));
            row.Plus = Btn(p, "+", 2356, y, 48, 48, () => AdjustBonus(stat, 1));
            _statRows[stat] = row;
        }
        _suggested = Txt(p, "", 1548, 1296, 856, 56, 20, Muted, wrap: true);
        _errorLabel = Txt(p, "", 1520, 1370, 912, 138, 22, Muted, wrap: true);
        Btn(p, "Random Face", 1518, 1528, 246, 72, () => { _draft.FaceIndex = (_draft.FaceIndex + _nameRandom.Next(1, _faceButtons.Count)) % _faceButtons.Count; RefreshAll(); });
        Btn(p, "Random Name", 1782, 1528, 236, 72, OnRandomName);
        _createButton = Btn(p, "Create Character", 2162, 1526, 272, 76, () => ConfirmCurrentDraft(), true);
    }

    // ------------------------------------------------------------------ option lists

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
                    TooltipText = $"Face {face + 1}",
                    ToggleMode = true,
                    ButtonGroup = _faceGroup,
                    ButtonPressed = face == _draft.FaceIndex,
                    CustomMinimumSize = new Vector2(96, 96),
                };
                Mark(button, false);
                button.AddThemeStyleboxOverride("pressed", Style("292522", Gold));
                button.AddThemeStyleboxOverride("hover", Style("191b23", "a68b52"));
                int brow = face % 3 * 3;
                var art = CourtTheme.Art(80, 80, $"""
                    <path d="M18 74Q40 50 62 74" fill="none" stroke="#657187" stroke-width="4"/>
                    <path d="M34 61V49H46V61M20 36L9 19L28 28M60 36L71 19L52 28" fill="#caa57c"/>
                    <ellipse cx="40" cy="32" rx="21" ry="23" fill="#d7b38c"/>
                    <path d="M18 38Q14 4 40 7Q66 5 62 38L53 20L{28 + face * 2} {18 + face % 4 * 3}L26 21Z" fill="#704125"/>
                    <path d="M28 {27 + brow}L36 29M44 29L52 {27 + brow}M30 36H35M45 36H50M35 45Q40 {44 + face % 2 * 6} 45 45" fill="none" stroke="#382819" stroke-width="3" stroke-linecap="round"/>
                    """);
                At(button, art, 8, 8, 80, 80);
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


            _deityOption.Selected = Math.Max(0, _deityChoices.IndexOf(_draft.Deity));

            string name = _draft.Name ?? "";
            if (_nameEdit.Text != name)
            {
                _nameEdit.Text = name;
                _nameEdit.CaretColumn = name.Length;
            }
            foreach (KeyValuePair<GenderId, Button> kv in _genderButtons)
                Mark(kv.Value, kv.Key == _draft.Gender);
            foreach (var (race, b) in _raceRows) Paint(b, race == _draft.Race, ClassicCharacterData.GetRace(race).PlayableClasses.Contains(_draft.Class));
            foreach (var (cls, b) in _classRows) Paint(b, cls == _draft.Class, _classChoices.Contains(cls));
            static void Paint(Button b, bool selected, bool allowed)
            {
                b.Modulate = allowed ? Colors.White : new Color(.65f, .65f, .65f, .48f);
                b.AddThemeStyleboxOverride("normal", selected ? Highlight() : Style("ffffff03", "ffffff00"));
            }
            foreach (var (cls, b) in _classRows) b.Disabled = !_classChoices.Contains(cls);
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
        _pointsLeft.Text = remaining == 0 ? $"All {totalBonus} points spent" : $"{remaining} of {CharacterCreationRules.BonusAttributePoints} points left";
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

            row.BonusLabel.Text = bonus > 0 ? $"+{bonus}" : "";
            row.TotalLabel.Text = total.ToString();
            row.TotalLabel.AddThemeColorOverride("font_color", Colors.White);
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

        _raceDesc.Text = race.Note;
        _classDesc.Text = $"{cls.Name} · {cls.Role}";
        _classCount.Text = $"{_classChoices.Count} of {_classRows.Count}";
        _alignment.Text = deity.Alignment.ToUpperInvariant();
        _deityDesc.Text = deity.Summary;
        _dollCaption.Text = $"{_draft.Name}   •   {race.Name}   •   {cls.Name}";
        _dollSubCaption.Text = $"{race.Name}  ·  {cls.Name}";
        _homeCityLabel.Text = $"{start.CityName}, {start.ZoneName}";
        _homeGuildLabel.Text = start.GuildHallName;
        _homeZoneLabel.Text = $"Preset {_draft.FaceIndex + 1} of {_faceButtons.Count}";
        _nameCount.Text = $"{_draft.Name.Length} / {CharacterCreationRules.MaxNameLength}";
        _startSummary.Text = $"●  {race.HeightFeet:0.#} ft    •    {race.HeightMeters:0.00} m     •     XP  {race.ExperienceMultiplier:0%}";
        _suggested.Text = $"Race and class bonuses included. Suggested: {cls.PrimaryAttributes}";
    }

    private void RefreshErrors()
    {
        IReadOnlyList<string> errors = CharacterCreationRules.Validate(_draft);
        _errorLabel.Text = errors.Count == 0
            ? ""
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

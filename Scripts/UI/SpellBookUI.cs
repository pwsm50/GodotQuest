using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Classic EverQuest-style spell book (V key). Scribed spells appear on facing pages; 8 spell gems
/// hold memorized spells (click a gem to cast, right-click to clear, or select a spell and press
/// Memorize). Adds filters over the classic book: name search, level range (min..max) and effect
/// category (Buffs, Direct Damage, DoTs, HoTs, Heals, Debuffs, Crowd Control, Pets, Utility, Songs),
/// plus a type filter (Spells / Songs / Abilities).
/// </summary>
public partial class SpellBookUI : CanvasLayer
{
    public const int GemCount = 8;
    public const int SlotsPerPage = 8;
    public const int SlotsPerSpread = SlotsPerPage * 2;

    public static readonly string[] CategoryOptions =
    {
        "All Categories", "Buff", "Direct Damage", "Damage over Time (DoT)", "Heal",
        "Heal over Time (HoT)", "Debuff", "Crowd Control", "Pet", "Utility", "Song",
    };

    public static readonly string[] KindOptions = { "All Types", "Spell", "Song", "Ability" };

    private static readonly Color RowBg = new(0.065f, 0.082f, 0.11f, 0.92f);
    private static readonly Color RowSelectedBg = new(0.24f, 0.19f, 0.09f, 0.98f);
    private static readonly Color RowBorder = new(0.30f, 0.28f, 0.23f, 0.92f);
    private static readonly Color InsetBg = new(0.03f, 0.04f, 0.06f, 0.86f);

    private readonly CharacterState _character;
    private readonly CombatEngine _engine;
    private readonly List<AbilityDef> _known = new();
    private readonly List<AbilityDef> _filtered = new();
    private readonly List<string> _memorizedIds = new();
    private readonly Button[] _slotButtons = new Button[SlotsPerSpread];
    private readonly Button[] _gemButtons = new Button[GemCount];

    private Control _root = null!;
    private LineEdit _nameEdit = null!;
    private SpinBox _minLevelSpin = null!;
    private SpinBox _maxLevelSpin = null!;
    private OptionButton _categoryOption = null!;
    private OptionButton _kindOption = null!;
    private Label _countLabel = null!;
    private Label _pageLabel = null!;
    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private Label _detailName = null!;
    private Label _detailBody = null!;
    private Button _memorizeButton = null!;
    private Label _feedbackLabel = null!;

    private string _selectedId = "";
    private int _page;
    private int _minLevel = 1;
    private int _maxLevel = CharacterState.MaxLevel;
    private string _category = "";
    private string _kind = "";
    private bool _filterSync;
    private bool _gemsSeeded;
    private bool _open;

    public bool IsOpen => _open;
    public int TotalKnownCount => _known.Count;
    public int FilteredCount => _filtered.Count;
    public int MemorizedCount => _memorizedIds.Count;
    public int Page => _page;
    public int PageCount => Math.Max(1, (_filtered.Count + SlotsPerSpread - 1) / SlotsPerSpread);
    public string SelectedSpellName => AbilityDatabase.Get(_selectedId)?.Name ?? "";
    public string FeedbackText => _feedbackLabel?.Text ?? "";
    public IReadOnlyList<AbilityDef> FilteredAbilities => _filtered;
    public IReadOnlyList<string> MemorizedAbilityIds => _memorizedIds;

    public SpellBookUI(CharacterState character, CombatEngine engine)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        Name = "SpellBookUI";
        Layer = 22;
        BuildUi();
        _engine.Message += OnEngineMessage;
        _character.Changed += OnCharacterChanged;
        RefreshKnown();
        Visible = false;
        SetProcess(true);
    }

    // ------------------------------------------------------------------------------------------------ classification

    /// <summary>Effect categories used by the spell book filter for one ability.</summary>
    public static List<string> CategoriesFor(AbilityDef a)
    {
        var cats = new List<string>();
        bool hasFlag(params string[] names) =>
            a.Flags.Any(f => names.Any(n => string.Equals(f, n, StringComparison.OrdinalIgnoreCase)));
        bool crowdControl = hasFlag("stun", "mez", "root", "fear", "charm", "lull") || a.SlowPct > 0f;
        bool dot = a.HpPerTick < 0;
        bool hot = a.HpPerTick > 0;
        bool directDamage = a.DamageMax > 0f || a.DamageMin > 0f;
        bool heal = a.HealMax > 0f || a.HealMin > 0f;
        bool pet = !string.IsNullOrWhiteSpace(a.PetTemplateId);
        bool debuff = a.SlowPct > 0f || crowdControl || hasFlag("debuff", "dispel", "slow") ||
                      (a.IsDebuff && !directDamage && !dot && !heal && !hot);
        bool buff = !debuff && (a.AcModifier > 0 || a.StatModifiers.Count > 0 || a.RunSpeedPct > 0f ||
                                a.HastePct > 0f || a.ResistModifiers.Count > 0 || a.ManaPerTick > 0);
        if (a.Kind == AbilityKind.Song) cats.Add("Song");
        if (buff) cats.Add("Buff");
        if (directDamage) cats.Add("Direct Damage");
        if (dot) cats.Add("Damage over Time (DoT)");
        if (heal) cats.Add("Heal");
        if (hot) cats.Add("Heal over Time (HoT)");
        if (debuff) cats.Add("Debuff");
        if (crowdControl) cats.Add("Crowd Control");
        if (pet) cats.Add("Pet");
        bool utility = hasFlag("utility", "cure", "cure_disease", "cure_poison", "taunt", "disarm", "lull", "deaggro", "fear", "charm");
        if (utility || cats.Count == 0) cats.Add("Utility");
        return cats;
    }

    private static string KindName(AbilityDef a) => a.Kind switch
    {
        AbilityKind.Spell => "Spell",
        AbilityKind.Song => "Song",
        AbilityKind.Ability => "Ability",
        AbilityKind.Instrument => "Instrument",
        _ => a.Kind.ToString(),
    };

    // ------------------------------------------------------------------------------------------------ UI

    private static Button MakeButton(string text, Action onPressed, int fontSize = 18, float minHeight = 42f)
    {
        var button = new Button
        {
            Text = text,
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            CustomMinimumSize = new Vector2(0, minHeight),
        };
        button.AddThemeFontSizeOverride("font_size", fontSize);
        button.AddThemeColorOverride("font_color", UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeColorOverride("font_pressed_color", UiKit.Gold);
        button.AddThemeStyleboxOverride("normal", UiKit.PanelStyle(RowBg, RowBorder, 6, 1, 8));
        button.AddThemeStyleboxOverride("hover", UiKit.PanelStyle(new Color(0.11f, 0.14f, 0.19f, 0.98f), UiKit.Gold, 6, 1, 8));
        button.AddThemeStyleboxOverride("pressed", UiKit.PanelStyle(RowSelectedBg, UiKit.Gold, 6, 1, 8));
        button.Pressed += onPressed;
        return button;
    }

    private void BuildUi()
    {
        _root = new Control { Name = "SpellBookRoot", MouseFilter = Control.MouseFilterEnum.Stop, Visible = false };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var dim = new ColorRect { Color = new Color(0.008f, 0.012f, 0.02f, 0.80f), MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var frame = new PanelContainer
        {
            Name = "SpellBookPanel",
            CustomMinimumSize = new Vector2(2580, 1260),
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        frame.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.Gold, 14, 2, 22));
        center.AddChild(frame);

        var main = UiKit.VBox(10);
        frame.AddChild(main);

        // Header.
        var header = UiKit.HBox(14);
        _titleLabel = UiKit.Label("SPELL BOOK", 34, UiKit.Gold);
        _titleLabel.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_titleLabel);
        _subtitleLabel = UiKit.Label("", 20, UiKit.Muted, false);
        _subtitleLabel.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_subtitleLabel);
        header.AddChild(UiKit.Spacer());
        Button close = MakeButton("Close  [V]", Close, 20, 46);
        close.CustomMinimumSize = new Vector2(180, 46);
        header.AddChild(close);
        main.AddChild(header);

        // Filter row: name, level range, category, type, reset.
        var filters = UiKit.HBox(12);
        filters.AddChild(UiKit.Label("Name", 19, UiKit.Text, false));
        _nameEdit = new LineEdit
        {
            PlaceholderText = "Search by name...",
            ClearButtonEnabled = true,
            CustomMinimumSize = new Vector2(380, 44),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        _nameEdit.AddThemeFontSizeOverride("font_size", 19);
        _nameEdit.TextChanged += _ => { if (!_filterSync) ApplyFilters(); };
        filters.AddChild(_nameEdit);

        filters.AddChild(UiKit.Label("Levels", 19, UiKit.Text, false));
        _minLevelSpin = MakeSpinBox();
        _minLevelSpin.ValueChanged += v =>
        {
            if (_filterSync) return;
            _filterSync = true;
            _minLevel = (int)Math.Round(v);
            if (_minLevel > _maxLevel) { _maxLevel = _minLevel; _maxLevelSpin.Value = _maxLevel; }
            _filterSync = false;
            ApplyFilters();
        };
        filters.AddChild(_minLevelSpin);
        filters.AddChild(UiKit.Label("to", 19, UiKit.Muted, false));
        _maxLevelSpin = MakeSpinBox();
        _maxLevelSpin.Value = CharacterState.MaxLevel;
        _maxLevelSpin.ValueChanged += v =>
        {
            if (_filterSync) return;
            _filterSync = true;
            _maxLevel = (int)Math.Round(v);
            if (_maxLevel < _minLevel) { _minLevel = _maxLevel; _minLevelSpin.Value = _minLevel; }
            _filterSync = false;
            ApplyFilters();
        };
        filters.AddChild(_maxLevelSpin);

        filters.AddChild(UiKit.Label("Category", 19, UiKit.Text, false));
        _categoryOption = new OptionButton
        {
            CustomMinimumSize = new Vector2(310, 44),
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        _categoryOption.AddThemeFontSizeOverride("font_size", 18);
        foreach (string cat in CategoryOptions) _categoryOption.AddItem(cat);
        _categoryOption.Selected = 0;
        _categoryOption.ItemSelected += index =>
        {
            if (_filterSync) return;
            _category = index <= 0 ? "" : CategoryOptions[index];
            ApplyFilters();
        };
        filters.AddChild(_categoryOption);

        filters.AddChild(UiKit.Label("Type", 19, UiKit.Text, false));
        _kindOption = new OptionButton
        {
            CustomMinimumSize = new Vector2(180, 44),
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        _kindOption.AddThemeFontSizeOverride("font_size", 18);
        foreach (string kind in KindOptions) _kindOption.AddItem(kind);
        _kindOption.Selected = 0;
        _kindOption.ItemSelected += index =>
        {
            if (_filterSync) return;
            _kind = index <= 0 ? "" : KindOptions[index];
            ApplyFilters();
        };
        filters.AddChild(_kindOption);

        Button reset = MakeButton("Reset Filters", ResetFilters, 18, 44);
        filters.AddChild(reset);
        main.AddChild(filters);

        // Body: spell gems | book pages | spell details.
        var body = UiKit.HBox(14);
        body.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        main.AddChild(body);

        // Left: 8 spell gems (memorized spells).
        var gemsBox = UiKit.VBox(6);
        gemsBox.CustomMinimumSize = new Vector2(300, 0);
        gemsBox.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
        gemsBox.AddChild(UiKit.Label("SPELL GEMS", 22, UiKit.Gold, false));
        var gemsHint = UiKit.Label("Click a gem to cast. Right-click to clear. Select a spell and press Memorize.", 15, UiKit.Muted, false);
        gemsHint.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        gemsBox.AddChild(gemsHint);
        for (int i = 0; i < GemCount; i++)
        {
            int gemIndex = i;
            var gem = new Button
            {
                Name = $"Gem{i + 1}",
                CustomMinimumSize = new Vector2(300, 66),
                FocusMode = Control.FocusModeEnum.None,
                MouseFilter = Control.MouseFilterEnum.Stop,
                Alignment = HorizontalAlignment.Left,
                ClipText = true,
            };
            gem.AddThemeFontSizeOverride("font_size", 17);
            gem.AddThemeColorOverride("font_color", UiKit.Text);
            gem.AddThemeColorOverride("font_hover_color", UiKit.Gold);
            gem.AddThemeStyleboxOverride("normal", UiKit.PanelStyle(new Color(0.055f, 0.07f, 0.10f, 0.94f), RowBorder, 6, 1, 8));
            gem.AddThemeStyleboxOverride("hover", UiKit.PanelStyle(new Color(0.10f, 0.13f, 0.18f, 0.98f), UiKit.Gold, 6, 1, 8));
            gem.AddThemeStyleboxOverride("pressed", UiKit.PanelStyle(RowSelectedBg, UiKit.Gold, 6, 1, 8));
            gem.Pressed += () => OnGemPressed(gemIndex);
            gem.GuiInput += e =>
            {
                if (e is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Right)
                {
                    ClearGem(gemIndex);
                    gem.AcceptEvent();
                }
            };
            _gemButtons[i] = gem;
            gemsBox.AddChild(gem);
        }
        body.AddChild(gemsBox);

        // Center: two facing book pages with 8 spell rows each.
        var bookPanel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        bookPanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(new Color(0.075f, 0.062f, 0.045f, 0.94f), new Color(0.42f, 0.34f, 0.21f, 0.95f), 8, 2, 14));
        var bookBox = UiKit.VBox(8);
        bookPanel.AddChild(bookBox);
        _countLabel = UiKit.Label("", 19, UiKit.Text, false);
        bookBox.AddChild(_countLabel);
        var pagesRow = UiKit.HBox(12);
        pagesRow.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        bookBox.AddChild(pagesRow);

        for (int pageSide = 0; pageSide < 2; pageSide++)
        {
            var pageBox = UiKit.VBox(6);
            pageBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            for (int row = 0; row < SlotsPerPage; row++)
            {
                int slotIndex = pageSide * SlotsPerPage + row;
                var slot = new Button
                {
                    Name = $"SpellSlot{slotIndex + 1}",
                    CustomMinimumSize = new Vector2(0, 74),
                    FocusMode = Control.FocusModeEnum.None,
                    MouseFilter = Control.MouseFilterEnum.Stop,
                    Alignment = HorizontalAlignment.Left,
                    ClipText = true,
                    SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                };
                slot.AddThemeFontSizeOverride("font_size", 19);
                slot.AddThemeColorOverride("font_color", UiKit.Text);
                slot.AddThemeColorOverride("font_hover_color", Colors.White);
                slot.AddThemeColorOverride("font_pressed_color", UiKit.Gold);
                slot.AddThemeStyleboxOverride("normal", UiKit.PanelStyle(new Color(0.05f, 0.06f, 0.08f, 0.86f), new Color(0.22f, 0.21f, 0.18f, 0.9f), 6, 1, 8));
                slot.AddThemeStyleboxOverride("hover", UiKit.PanelStyle(new Color(0.12f, 0.11f, 0.08f, 0.98f), UiKit.Gold, 6, 1, 8));
                slot.AddThemeStyleboxOverride("pressed", UiKit.PanelStyle(RowSelectedBg, UiKit.Gold, 6, 2, 8));
                int capturedSlot = slotIndex;
                slot.Pressed += () => OnSlotPressed(capturedSlot);
                _slotButtons[slotIndex] = slot;
                pageBox.AddChild(slot);
            }
            pagesRow.AddChild(pageBox);
        }

        var nav = UiKit.HBox(10);
        nav.AddChild(UiKit.Spacer());
        Button prev = MakeButton("<< Previous Page", () => ChangePage(-1), 18, 42);
        nav.AddChild(prev);
        _pageLabel = UiKit.Label("Pages 1-2 of 2", 19, UiKit.Gold, false);
        _pageLabel.VerticalAlignment = VerticalAlignment.Center;
        _pageLabel.CustomMinimumSize = new Vector2(200, 0);
        _pageLabel.HorizontalAlignment = HorizontalAlignment.Center;
        nav.AddChild(_pageLabel);
        Button next = MakeButton("Next Page >>", () => ChangePage(1), 18, 42);
        nav.AddChild(next);
        nav.AddChild(UiKit.Spacer());
        bookBox.AddChild(nav);
        body.AddChild(bookPanel);

        // Right: selected spell details.
        var detailPanel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, CustomMinimumSize = new Vector2(600, 0) };
        detailPanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(InsetBg, UiKit.PanelBorder, 8, 1, 14));
        var detailBox = UiKit.VBox(8);
        detailPanel.AddChild(detailBox);
        detailBox.AddChild(UiKit.Label("SPELL DETAILS", 22, UiKit.Gold, false));
        _detailName = UiKit.Label("Select a spell", 26, UiKit.Text, false);
        _detailName.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        detailBox.AddChild(_detailName);
        _detailBody = UiKit.Label("", 18, UiKit.Text, false);
        _detailBody.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _detailBody.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        detailBox.AddChild(_detailBody);
        _memorizeButton = MakeButton("Memorize", OnMemorizePressed, 20, 48);
        _memorizeButton.Disabled = true;
        detailBox.AddChild(_memorizeButton);
        _feedbackLabel = UiKit.Label("", 18, UiKit.Gold, false);
        _feedbackLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        detailBox.AddChild(_feedbackLabel);
        body.AddChild(detailPanel);

        main.AddChild(UiKit.Label("Filters: name, level range and category. Pages match the classic two-page spell book; click Next/Previous to turn pages.", 16, UiKit.Muted, false));
    }

    private SpinBox MakeSpinBox()
    {
        var spin = new SpinBox
        {
            MinValue = 1,
            MaxValue = CharacterState.MaxLevel,
            Step = 1,
            Value = 1,
            CustomMinimumSize = new Vector2(90, 44),
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        spin.GetLineEdit().AddThemeFontSizeOverride("font_size", 19);
        return spin;
    }

    // ------------------------------------------------------------------------------------------------ data and filters

    private void OnCharacterChanged()
    {
        if (_open) RefreshKnown();
    }

    private void OnEngineMessage(string message)
    {
        if (_feedbackLabel != null) _feedbackLabel.Text = message ?? "";
    }

    private void RefreshKnown()
    {
        var knownIds = new HashSet<string>(_character.KnownAbilityIds, StringComparer.OrdinalIgnoreCase);
        _known.Clear();
        foreach (AbilityDef ability in AbilityDatabase.ForClass(_character.Class))
            if (knownIds.Contains(ability.Id)) _known.Add(ability);
        _known.Sort(static (a, b) =>
        {
            int level = a.Level.CompareTo(b.Level);
            if (level != 0) return level;
            int kind = a.Kind.CompareTo(b.Kind);
            if (kind != 0) return kind;
            return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        });
        // Classic eight spell gems: start with the first eight scribed spells so the book is usable at once.
        if (!_gemsSeeded)
        {
            _gemsSeeded = true;
            foreach (AbilityDef ability in _known.Take(GemCount)) _memorizedIds.Add(ability.Id);
        }
        // Drop memorized IDs that are no longer known.
        _memorizedIds.RemoveAll(id => !knownIds.Contains(id));
        if (_selectedId.Length > 0 && !knownIds.Contains(_selectedId)) _selectedId = "";
        _titleLabel.Text = $"SPELL BOOK  —  {_character.Name}";
        _subtitleLabel.Text = $"{_character.RaceName} {_character.ClassName}  •  Level {_character.Level}  •  {_known.Count} scribed";
        ApplyFilters();
        RefreshGems();
    }

    private void ApplyFilters()
    {
        string name = (_nameEdit?.Text ?? "").Trim();
        _filtered.Clear();
        foreach (AbilityDef ability in _known)
        {
            if (ability.Level < _minLevel || ability.Level > _maxLevel) continue;
            if (name.Length > 0 && ability.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) < 0 &&
                !CategoriesFor(ability).Any(c => c.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)) continue;
            if (_kind.Length > 0 && !string.Equals(KindName(ability), _kind, StringComparison.OrdinalIgnoreCase)) continue;
            if (_category.Length > 0 && !CategoriesFor(ability).Contains(_category, StringComparer.OrdinalIgnoreCase)) continue;
            _filtered.Add(ability);
        }
        _page = 0;
        RefreshBook();
    }

    private void ResetFilters()
    {
        _filterSync = true;
        _nameEdit.Text = "";
        _minLevel = 1;
        _maxLevel = CharacterState.MaxLevel;
        _minLevelSpin.Value = _minLevel;
        _maxLevelSpin.Value = _maxLevel;
        _category = "";
        _kind = "";
        _categoryOption.Selected = 0;
        _kindOption.Selected = 0;
        _filterSync = false;
        ApplyFilters();
    }

    public void SetNameFilterForTest(string text)
    {
        _filterSync = true;
        if (_nameEdit != null) _nameEdit.Text = text ?? "";
        _filterSync = false;
        ApplyFilters();
    }

    public void SetLevelRangeForTest(int minLevel, int maxLevel)
    {
        _minLevel = Math.Clamp(Math.Min(minLevel, maxLevel), 1, CharacterState.MaxLevel);
        _maxLevel = Math.Clamp(Math.Max(minLevel, maxLevel), 1, CharacterState.MaxLevel);
        _filterSync = true;
        if (_minLevelSpin != null) _minLevelSpin.Value = _minLevel;
        if (_maxLevelSpin != null) _maxLevelSpin.Value = _maxLevel;
        _filterSync = false;
        ApplyFilters();
    }

    public bool SetCategoryForTest(string category)
    {
        int index = Array.FindIndex(CategoryOptions, c => string.Equals(c, category, StringComparison.OrdinalIgnoreCase));
        if (index < 0) return false;
        _category = index == 0 ? "" : CategoryOptions[index];
        _filterSync = true;
        if (_categoryOption != null) _categoryOption.Selected = index;
        _filterSync = false;
        ApplyFilters();
        return true;
    }

    public bool SetKindForTest(string kind)
    {
        int index = Array.FindIndex(KindOptions, c => string.Equals(c, kind, StringComparison.OrdinalIgnoreCase));
        if (index < 0) return false;
        _kind = index == 0 ? "" : KindOptions[index];
        _filterSync = true;
        if (_kindOption != null) _kindOption.Selected = index;
        _filterSync = false;
        ApplyFilters();
        return true;
    }

    private void RefreshBook()
    {
        int start = _page * SlotsPerSpread;
        for (int i = 0; i < SlotsPerSpread; i++)
        {
            Button button = _slotButtons[i];
            int index = start + i;
            if (index >= _filtered.Count)
            {
                button.Text = "";
                button.TooltipText = "";
                button.Disabled = true;
                button.Modulate = new Color(1f, 1f, 1f, 0.55f);
                continue;
            }
            AbilityDef ability = _filtered[index];
            bool selected = string.Equals(ability.Id, _selectedId, StringComparison.OrdinalIgnoreCase);
            bool memorized = _memorizedIds.Contains(ability.Id, StringComparer.OrdinalIgnoreCase);
            button.Disabled = false;
            button.Modulate = selected ? new Color(1f, 0.93f, 0.68f, 1f) : Colors.White;
            button.Text = $"{(memorized ? "◆" : "  ")} Lv {ability.Level,2}   {ability.Name}   [{KindName(ability)}]";
            var cats = CategoriesFor(ability);
            button.TooltipText = $"{ability.Name}  (Lv {ability.Level} {KindName(ability)})\n{string.Join(", ", cats)}\n{ability.Description}";
        }
        _pageLabel.Text = $"Pages {_page * 2 + 1}-{_page * 2 + 2} of {PageCount * 2}";
        _countLabel.Text = _filtered.Count == _known.Count
            ? $"Scribed spells: {_known.Count}"
            : $"Showing {_filtered.Count} of {_known.Count} scribed spells";
        UpdateDetails();
    }

    private void RefreshGems()
    {
        for (int i = 0; i < GemCount; i++)
        {
            Button gem = _gemButtons[i];
            string id = i < _memorizedIds.Count ? _memorizedIds[i] : "";
            AbilityDef? ability = id.Length > 0 ? AbilityDatabase.Get(id) : null;
            gem.Text = ability != null
                ? $"Gem {i + 1}   {ability.Name}  (Lv {ability.Level})"
                : $"Gem {i + 1}   (empty)";
            gem.TooltipText = ability != null
                ? $"{ability.Name}\nLeft-click: cast   Right-click: clear gem"
                : "Select a spell and press Memorize, or right-click a filled gem to clear it.";
        }
    }

    private void UpdateDetails()
    {
        AbilityDef? ability = _selectedId.Length > 0 ? AbilityDatabase.Get(_selectedId) : null;
        if (ability == null)
        {
            _detailName.Text = "Select a spell";
            _detailBody.Text = "Pick a spell page row to read its details, memorize it, or cast it from a gem.";
            _memorizeButton.Text = "Memorize";
            _memorizeButton.Disabled = true;
            return;
        }
        bool memorized = _memorizedIds.Contains(ability.Id, StringComparer.OrdinalIgnoreCase);
        _detailName.Text = ability.Name;
        var text = new StringBuilder();
        text.AppendLine($"Level {ability.Level} {ability.ClassName} {KindName(ability)}");
        text.AppendLine("Categories: " + string.Join(", ", CategoriesFor(ability)));
        if (ability.ManaCost > 0f) text.AppendLine($"Mana: {ability.ManaCost:0}");
        text.AppendLine(ability.CastTimeSeconds > 0.001f ? $"Cast time: {ability.CastTimeSeconds:0.#}s" : "Cast time: instant");
        if (ability.RecastSeconds > 0.001f) text.AppendLine($"Recast: {ability.RecastSeconds:0.#}s");
        if (ability.DurationSeconds > 0.001f) text.AppendLine($"Duration: {ability.DurationSeconds:0}s");
        text.AppendLine($"Target: {ability.TargetType}");
        if (ability.School != MagicSchool.None) text.AppendLine($"School: {ability.School}");
        if (ability.Kind == AbilityKind.Song && ability.InstrumentType != BardInstrument.None)
            text.AppendLine($"Instrument: {ability.InstrumentType}");
        if (ability.DamageMax > 0f || ability.DamageMin > 0f) text.AppendLine($"Damage: {ability.DamageMin:0}-{ability.DamageMax:0}");
        if (ability.HealMax > 0f || ability.HealMin > 0f) text.AppendLine($"Heal: {ability.HealMin:0}-{ability.HealMax:0}");
        if (ability.HpPerTick != 0) text.AppendLine(ability.HpPerTick > 0 ? $"Health regen: +{ability.HpPerTick} per tick" : $"Damage over time: {ability.HpPerTick} per tick");
        if (ability.ManaPerTick != 0) text.AppendLine($"Mana per tick: {ability.ManaPerTick:+#;-#;0}");
        if (ability.RunSpeedPct != 0f) text.AppendLine($"Run speed: {ability.RunSpeedPct:+0;-0}%");
        if (ability.HastePct != 0f) text.AppendLine($"Haste: {ability.HastePct:0}%");
        if (ability.SlowPct != 0f) text.AppendLine($"Slow: {ability.SlowPct:0}%");
        if (ability.AcModifier != 0) text.AppendLine($"AC: {ability.AcModifier:+#;-#;0}");
        if (ability.StatModifiers.Count > 0)
            text.AppendLine("Stats: " + string.Join(", ", ability.StatModifiers.Select(pair => $"{pair.Key} {pair.Value:+#;-#;0}")));
        if (ability.ResistModifiers.Count > 0)
            text.AppendLine("Resists: " + string.Join(", ", ability.ResistModifiers.Select(pair => $"{pair.Key} {pair.Value:+#;-#;0}")));
        if (!string.IsNullOrWhiteSpace(ability.Description)) text.AppendLine().Append(ability.Description);
        _detailBody.Text = text.ToString();
        if (memorized)
        {
            _memorizeButton.Text = "Forget from Gems";
            _memorizeButton.Disabled = false;
        }
        else
        {
            _memorizeButton.Text = _memorizedIds.Count >= GemCount ? "Gems Full (right-click a gem)" : "Memorize";
            _memorizeButton.Disabled = _memorizedIds.Count >= GemCount;
        }
    }

    // ------------------------------------------------------------------------------------------------ actions

    private void OnSlotPressed(int slotIndex)
    {
        int index = _page * SlotsPerSpread + slotIndex;
        if (index < 0 || index >= _filtered.Count) return;
        _selectedId = _filtered[index].Id;
        RefreshBook();
    }

    private void ChangePage(int delta)
    {
        int count = PageCount;
        _page = ((_page + delta) % count + count) % count;
        RefreshBook();
    }

    /// <summary>Memorizes the selected spell, or removes it if it is already in a gem. Returns true when memorized.</summary>
    public bool MemorizeSelected()
    {
        if (_selectedId.Length == 0) return false;
        if (_memorizedIds.Contains(_selectedId, StringComparer.OrdinalIgnoreCase))
        {
            _memorizedIds.RemoveAll(id => string.Equals(id, _selectedId, StringComparison.OrdinalIgnoreCase));
            _feedbackLabel.Text = "Removed from spell gems.";
            RefreshGems();
            RefreshBook();
            return false;
        }
        if (_memorizedIds.Count >= GemCount) return false;
        _memorizedIds.Add(_selectedId);
        _feedbackLabel.Text = "Memorized " + (AbilityDatabase.Get(_selectedId)?.Name ?? "spell") + ".";
        RefreshGems();
        RefreshBook();
        return true;
    }

    public bool SelectSpellForTest(string abilityId)
    {
        if (AbilityDatabase.Get(abilityId) == null) return false;
        _selectedId = abilityId;
        RefreshBook();
        return true;
    }

    private void OnMemorizePressed()
    {
        MemorizeSelected();
    }

    private void OnGemPressed(int gemIndex)
    {
        if (gemIndex < 0 || gemIndex >= _memorizedIds.Count)
        {
            if (_selectedId.Length > 0 && _memorizedIds.Count < GemCount)
            {
                _memorizedIds.Add(_selectedId);
                _feedbackLabel.Text = "Memorized " + (AbilityDatabase.Get(_selectedId)?.Name ?? "spell") + ".";
                RefreshGems();
                RefreshBook();
            }
            return;
        }
        string id = _memorizedIds[gemIndex];
        AbilityDef? ability = AbilityDatabase.Get(id);
        if (ability == null) return;
        bool ok = _engine.TryUseAbility(id);
        _feedbackLabel.Text = ok ? $"Casting {ability.Name}..." : $"Could not cast {ability.Name}.";
        UpdateDetails();
    }

    private void ClearGem(int gemIndex)
    {
        if (gemIndex < 0 || gemIndex >= _memorizedIds.Count) return;
        string id = _memorizedIds[gemIndex];
        _memorizedIds.RemoveAt(gemIndex);
        _feedbackLabel.Text = "Cleared gem " + (gemIndex + 1) + (AbilityDatabase.Get(id) is { } a ? $" ({a.Name})." : ".");
        RefreshGems();
        RefreshBook();
    }

    // ------------------------------------------------------------------------------------------------ open/close

    public void Open()
    {
        if (_open) return;
        _open = true;
        _root.Visible = true;
        RefreshKnown();
        _feedbackLabel.Text = "";
    }

    public void Close()
    {
        _open = false;
        _root.Visible = false;
    }

    public void Toggle()
    {
        if (_open) Close();
        else Open();
    }
}

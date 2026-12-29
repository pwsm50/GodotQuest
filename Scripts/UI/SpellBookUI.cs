using static CampCheck.UI.Folio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;

namespace CampCheck.UI;

public partial class SpellBookUI : CanvasLayer, ILook
{

    public const int SlotsPerPage = 8;
    public const int SlotsPerSpread = SlotsPerPage * 2;

    public static readonly string[] CategoryOptions =
    {
        "All Categories", "Buff", "Direct Damage", "Damage over Time (DoT)", "Heal",
        "Heal over Time (HoT)", "Debuff", "Crowd Control", "Pet", "Utility", "Song",
    };

    public static readonly string[] KindOptions = { "All Types", "Spell", "Song", "Ability" };

    private readonly CharacterState _character;

    private readonly List<AbilityDef> _known = new(), _filtered = new();

    private readonly Button[] _types=new Button[4];
    private bool _open, _filterSync, _descending, _showAll = true;

    private Control _root = null!;
    private Label _badge = null!, _count = null!;
    private LineEdit _search = null!;
    private OptionButton _category = null!, _sort = null!;
    private SpinBox _min = null!, _max = null!;
    private Button _toggle = null!, _direction = null!;
    private VBoxContainer _list = null!;
    private ScrollContainer _scroll = null!;
    private int _type;
    private Action<string>? _picked;
    private string _prompt = "";
    private int _typeBefore;
    private readonly KeptChoices _kept;
    private bool _closeAfterPick;
    private int _page => _scroll.ScrollVertical / (124 * SlotsPerSpread);
    public bool IsOpen => _open;
    public int TotalKnownCount => _known.Count;
    public int FilteredCount => _filtered.Count;

    public int Page => _page;
    public int PageCount => Math.Max(1, (_filtered.Count + SlotsPerSpread - 1) / SlotsPerSpread);

    public IReadOnlyList<AbilityDef> FilteredAbilities => _filtered;

    public SpellBookUI(CharacterState character)
    {
        _character = character ?? throw new ArgumentNullException(nameof(character));

        Name = "SpellBookUI";
        Layer = 22;
        BuildUi();
        // While a song is picked for something, the book shows only songs.
        _kept = new KeptChoices("spells", ApplyFilters)
            .Number("type", () => _picked != null ? _typeBefore : _type, v => { if (_picked != null) _typeBefore = (int)v; else _type = (int)v; }, 0, _types.Length - 1)
            .List("category", _category).List("sort", _sort).Box("from", _min).Box("to", _max)
            .Flag("every level", () => _showAll, v => _showAll = v).Flag("descending", () => _descending, v => _descending = v);
        _kept.Read();

        _character.Changed += OnCharacterChanged;
        RefreshKnown();
        Visible = false;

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
        bool directDamage = a.DamageMax > 0f || a.DamageMin > 0f || a.IsAttack || a.IsShot;
        bool heal = a.HealMax > 0f || a.HealMin > 0f || hasFlag(CombatEngine.HealingFlag);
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

    private void BuildUi()
    {
        _root = Root(this, "SpellBookRoot");
        var p = Window(_root, 1760, 1584, "SPELL BOOK", "Songs, spells and abilities of your calling", "book", Close,
            out _badge, out _, "■   Available      ▪   Locked until level", $"Levels 1–{ClassicLeveling.LastLevel}");
        _search = At(p, new LineEdit { PlaceholderText = "Search songs and abilities…", ClearButtonEnabled = true }, 54, 192, 568, 72);
        Field(_search);
        _search.TextChanged += _ => ApplyFilters();
        string[] names = ["All", "Spells", "Songs", "Abilities"];
        int x = 646;
        for (int i = 0; i < 4; i++)
        {
            int index = i, w = new[] { 70, 102, 105, 134 }[i];
            _types[i] = Btn(p, names[i], x, 198, w, 60, () => { _type = index; ApplyFilters(); });
            x += w + 4;
        }
        _category = Options(1094, 258, CategoryOptions);
        _sort = Options(1372, 236, ["Level", "Name", "Type"]);
        OptionButton Options(int left, int width, string[] values)
        {
            var o = At(p, new Dropdown { FitToLongestItem = false, ClipText = true }, left, 192, width, 72);
            Field(o, 23);
            foreach (var value in values) o.AddItem(value);
            o.ItemSelected += _ => ApplyFilters();
            return o;
        }
        _direction = Btn(p, "↑", 1634, 192, 72, 72, () => { _descending = !_descending; ApplyFilters(); });
        Txt(p, "Levels", 54, 286, 84, 64, 23, Muted);
        Txt(p, "to", 320, 286, 50, 64, 23, Muted);
        _min = Number(144, 1); _max = Number(376, ClassicLeveling.LastLevel);
        SpinBox Number(int left, int value)
        {
            var n = At(p, new SpinBox { MinValue = 1, MaxValue = ClassicLeveling.LastLevel, Value = value, Step = 1 }, left, 286, 152, 64);
            Field(n.GetLineEdit(),22);
            n.GetLineEdit().Alignment=HorizontalAlignment.Center;
            n.ValueChanged += _ => ApplyFilters();
            return n;
        }
        _toggle = Btn(p, "", 572, 294, 74, 46, () => { _showAll = !_showAll; ApplyFilters(); });
        Txt(p, "Show out-of-level entries", 664, 284, 356, 64, 24, "cfc4b4");
        _count = Txt(p, "", 1036, 286, 474, 64, 22, Muted, align: Right);
        Btn(p, "Reset filters", 1534, 286, 172, 64, ResetFilters, size: 22);
        Rule(p, 2, 374, 1756);
        _scroll = Scroll(p, 30, 396, 1720, 1104, out _list);
        _root.Hide();
    }

    private void ResetFilters()
    {
        _filterSync = true;
        _search.Clear(); _min.Value = 1; _max.Value = ClassicLeveling.LastLevel;
        _category.Selected = _sort.Selected = _type = 0;
        _showAll = true; _descending = false;
        _filterSync = false;
        ApplyFilters();
    }

    private int _lastLevel, _learned;
    private void OnCharacterChanged()
    {
        if (_open && (_lastLevel != _character.Level || _learned != _character.KnownAbilityIds.Count)) RefreshKnown();
    }
    public override void _ExitTree()
    {

        _character.Changed -= OnCharacterChanged;
    }
    /// <summary>Draws the list again without moving it, after an icon or the usable abilities changed.</summary>
    internal void Redraw()
    {
        if (!_open) return;
        int at = _scroll.ScrollVertical;
        RefreshKnown();
        Callable.From(() => _scroll.ScrollVertical = at).CallDeferred();
    }
    public void ReadLook() => _kept.Read();
    private bool Available(AbilityDef a) => _character.CanUse(a);
    private void ApplyFilters()
    {
        if (_filterSync) return;
        HideTip();
        _direction.Text = _descending ? "↓" : "↑";
        _toggle.Text = _showAll ? "  ●" : "●  ";
        Mark(_toggle, _showAll);
        _toggle.AddThemeStyleboxOverride("normal", Style(_showAll ? "453b2b" : "15151a", _showAll ? "a98941" : Line, 22));
        for (int i = 0; i < 4; i++) Mark(_types[i], _type == i);
        int lo = (int)Math.Min(_min.Value, _max.Value), hi = (int)Math.Max(_min.Value, _max.Value);
        var all = AbilityDatabase.For(_character);
        string term = _search.Text.Trim();
        var query = all.Where(a => a.Level >= lo && a.Level <= hi && (a.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                || _character.AllAbilities && ClassLabel(a).Contains(term, StringComparison.OrdinalIgnoreCase))
            && (_showAll || a.Level <= _character.Level || _character.AllAbilities)
            && (_type == 0 || KindName(a) == KindOptions[_type] || _type == 3 && a.Kind == AbilityKind.Instrument)
            && (_category.Selected <= 0 || CategoriesFor(a).Contains(CategoryOptions[_category.Selected])));
        var sorted = _sort.Selected switch
        {
            1 => query.OrderBy(a => a.Name),
            2 => query.OrderBy(KindName).ThenBy(a => a.Name),
            _ => query.OrderBy(a => a.Level).ThenBy(a => a.Name)
        };
        _filtered.Clear();
        _filtered.AddRange(_descending ? sorted.Reverse() : sorted);
        _count.Text = $"Showing  {_filtered.Count}  of  {all.Count}   ·   {_filtered.Count(Available)} available";
        _scroll.ScrollVertical = 0;
        RefreshBook();
        _kept?.Keep();
    }
    internal void ResetFiltersForTest() => ResetFilters();
    public void SetNameFilterForTest(string text) { _search.Text = text; ApplyFilters(); }
    public void SetLevelRangeForTest(int minLevel, int maxLevel)
    {
        _filterSync = true; _min.Value = Math.Min(minLevel, maxLevel); _max.Value = Math.Max(minLevel, maxLevel);
        _filterSync = false; ApplyFilters();
    }
    public bool SetCategoryForTest(string category)
    {
        int i = Array.FindIndex(CategoryOptions, v => v.Equals(category, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return false;
        _category.Selected = i; ApplyFilters(); return true;
    }
    public bool SetKindForTest(string kind)
    {
        int i = Array.FindIndex(KindOptions, v => v.Equals(kind, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return false;
        _type = i; ApplyFilters(); return true;
    }

    /// <summary>The EverQuest icon, or a drawn symbol for skills that have none and when the icons were not extracted.</summary>
    internal static (string,int) Symbol(AbilityDef a) => GameIcons.Spell(a.Id) is {} icon ? (icon,0) : Drawn(a);
    private static (string,int) Drawn(AbilityDef a) => a.Id switch
    {
        "bard_selos_accelerando"=>("wind",6),
        "bard_jaxans_jig"=>("Feet",4),
        "bard_hymn_of_restoration"=>("cross",6),
        "bard_jonthans_warsong"=>("MainHand",2),
        "bard_kelins_lament"=>("moon",5),
        "bard_elemental_rhythms"=>("shield",1),
        "bard_anthem_de_arms"=>("flag",4),
        "bard_bruscos_bellow"=>("wave",2),
        "bard_kelins_lullaby"=>("moon",1),
        "bard_denons_discord"=>("wave",5),
        "bard_largos_binding"=>("Neck",6),
        "bard_selos_consonant_chain"=>("Neck",1),
        "bard_crissions_pixie_strike"=>("star",5),
        "bard_tuyens_flame"=>("flame",2),
        "bard_mcvaxius_crescendo"=>("wave",4),
        "bard_tuyens_frost"=>("star",1),
        "bard_selos_cessation"=>("wind",5),
        "bard_verses_of_victory"=>("crown",4),
        _ when a.HealMax>0 || a.HasFlag(CombatEngine.HealingFlag)=>("cross",6),
        _ when a.HpPerTick>0=>("leaf",6),
        _ when a.HpPerTick<0=>("flame",5),
        _ when a.IsShot=>("Range",4),
        _ when Discipline.Of(a.Id)!=null=>("crown",2),
        _ when a.DamageMax>0 || a.IsAttack=>("bolt",2),
        _ when a.AcModifier>0=>("shield",4),
        _ when a.RunSpeedPct>0=>("wind",6),
        _ when a.SlowPct>0=>("Neck",5),
        _ when a.PetTemplateId.Length>0=>("paw",7),
        _=>Instrument(a)
    };

    private static (string, int) Instrument(AbilityDef a) => a.InstrumentType switch
    {
        BardInstrument.Percussion => ("Percussion", 2),
        BardInstrument.Stringed => ("Stringed", 5),
        BardInstrument.Singing => ("Singing", 6),
        BardInstrument.Wind => ("leaf", 7),
        BardInstrument.Brass => ("note", 1),
        _ => a.Kind == AbilityKind.Spell ? ("star", 5) : a.Id.Contains("melody") ? ("note", 4) : ("MainHand", 1)
    };
    internal static string ClassLabel(AbilityDef a) => Enum.TryParse<ClassId>(a.ClassName, true, out var id) ? ClassicCharacterData.GetClass(id).Name : a.ClassName is "ALL" or "" ? "Every class" : a.ClassName;
    private static string Timing(AbilityDef a) => a.IsInstant ? "Instant" : $"{a.CastTimeSeconds:0.#} seconds";
    private void RefreshBook()
    {
        HideTip();
        Clear(_list);
        if (_filtered.Count == 0) Txt(_list, "No matching entries", 0, 0, 1000, 64, 26, Muted);
        foreach (var a in _filtered)
        {
            bool locked = !Available(a);
            var row = Row(_list,116,()=>Pick(a));
            var (icon,tone) = Symbol(a);
            if (!locked)
            {
                row.MouseDefaultCursorShape=Control.CursorShape.Drag;
                row.SetDragForwarding(Callable.From<Vector2,Variant>(_=>{
                    if(!Available(a)) return default;
                    HideTip();
                    var preview=new Control {MouseFilter=Control.MouseFilterEnum.Ignore};
                    Icon(preview,icon,-32,-32,64,tone);
                    row.SetDragPreview(preview);
                    return "spell:"+a.Id;
                }),default,default);
            }
            Icon(row, icon, 24, 18, 80, tone);
            Txt(row, a.Name, 130, 10, 1260, 56, 32, Gold, true);
            string instrument = a.InstrumentType == BardInstrument.None ? "" : $"   ·   {a.InstrumentType}";
            string availability = a.Level > _character.Level ? $"Available at level {a.Level}" : "Not learned";
            Txt(row, $"{(_character.AllAbilities ? ClassLabel(a) + "   ·   " : "")}{KindName(a)}{instrument}   ·   {(locked ? availability : Timing(a))}", 130, 62, 1220, 44, 23, Muted);
            Box(row, 1506, 34, 144, 48, "24221f", "655332", 12);
            Txt(row, locked ? $"Level {a.Level}" : $"Lv {a.Level}", 1506, 34, 144, 48, 22, a.Level == _character.Level ? Green : Gold, align: Center, bold: true);
            if (locked) row.Modulate = new Color(.72f, .72f, .72f, .56f);
            HoverCard.Attach(row, () => AbilityCards.For(_character, a));
        }
    }
    private void HideTip() => HoverCard.Hide(this);
    internal Control EntryForTest(int index) => _list.GetChild<Control>(index);
    internal Rect2 WindowForTest => _root.GetChild<Control>(0).GetGlobalRect();
    internal Rect2? TipBounds => HoverCard.BoundsForTest(this);
    private void RefreshKnown()
    {
        _search.PlaceholderText = _character.AllAbilities ? "Search by name or class…" : "Search songs and abilities…";
        _known.Clear();
        foreach (AbilityDef ability in AbilityDatabase.For(_character))
            if (_character.KnowsAbility(ability.Id)) _known.Add(ability);
        _known.Sort(static (a, b) =>
        {
            int level = a.Level.CompareTo(b.Level);
            if (level != 0) return level;
            int kind = a.Kind.CompareTo(b.Kind);
            if (kind != 0) return kind;
            return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        });
        _lastLevel = _character.Level;
        _learned = _character.KnownAbilityIds.Count;
        _badge.Text = _picked != null ? _prompt : $"{_character.Name}   •   {_character.ClassName}   •   Level {_character.Level}";
        ApplyFilters();

    }
    /// <summary>Shows the songs until the player clicks one or closes the book.</summary>
    internal void PickSong(string prompt, Action<string> picked)
    {
        if (_picked == null) { _typeBefore = _type; _closeAfterPick = !_open; }
        (_picked, _prompt, _type) = (picked, prompt, Array.IndexOf(KindOptions, "Song"));
        if (_open) RefreshKnown();
        else Open();
    }

    private void Pick(AbilityDef a)
    {
        if (_picked is not { } picked || !a.IsSong || !Available(a)) return;
        EndPick();
        if (_closeAfterPick) Close();
        else RefreshKnown();
        picked(a.Id);
    }

    private void EndPick()
    {
        if (_picked == null) return;
        _picked = null;
        _type = _typeBefore;
    }

    public void Open()
    {
        if (_open) return;
        _open = true;
        Visible = true;
        _root.Visible = true;
        RefreshKnown();

    }

    public void Close()
    {
        HideTip();
        EndPick();
        _open = false;
        _root.Visible = false;
        Visible = false;
    }

    public void Toggle()
    {
        if (_open) Close();
        else Open();
    }
}

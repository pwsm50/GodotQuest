using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using CampCheck.Shared;
using CampCheck.World;
using Godot;
using static CampCheck.UI.Folio;
using Book = CampCheck.Game.Content.Bestiary;

namespace CampCheck.UI;

/// <summary>What the window asks of the game around it.</summary>
internal sealed class BestiaryLinks
{
    public required CharacterState Who { get; init; }
    public required FactionBook Factions { get; init; }
    public required Func<string> Zone { get; init; }
    /// <summary>Where the player stands, for the map of their own zone.</summary>
    public required Func<(Vector3 Feet, float Yaw)?> Stands { get; init; }
    public required Func<(MobMeta Mob, string Assets)> Models { get; init; }
    public required Func<(string Cache, string Assets, Task<ZoneMap>? Here)> Maps { get; init; }
    public required Func<CatalogMob, IReadOnlyList<Exchange>> Trades { get; init; }
    /// <summary>Sets the waypoint there, in the zone the player is in.</summary>
    public required Action<Vector3> Guide { get; init; }
}

/// <summary>Every creature of every zone, found by name, zone and kind, with all that is known about it. docs/reference/bestiary.md</summary>
internal sealed partial class BestiaryWindow : CanvasLayer, ILook
{
    private const int Wide = 2440, High = 1500, Top = 186, Bottom = High - 40;
    private const int ListX = 40, ListWide = 590, MidX = 664, MidWide = 580, PageX = 1276, PageWide = Wide - PageX - 40;
    internal enum Page { Spawns, Loot, Abilities, People, Goods }
    private enum Order { Name, Level, Zone }

    private static readonly (Book.Sort Sort, string Name)[] Sorts =
    [
        (Book.Sort.Everything, "All kinds"), (Book.Sort.Creature, "Creatures"), (Book.Sort.Named, "Named"), (Book.Sort.Rare, "Rare"), (Book.Sort.Raid, "Raid bosses"),
        (Book.Sort.Townsfolk, "Townsfolk"), (Book.Sort.Merchant, "Merchants"), (Book.Sort.Guard, "Guards"), (Book.Sort.GuildMaster, "Guild masters"), (Book.Sort.Banker, "Bankers"), (Book.Sort.Quest, "Has a quest"),
    ];

    private readonly BestiaryLinks _game;
    private readonly Label _badge, _count, _name, _about;
    private readonly LineEdit _search;
    private readonly Button _byName, _byLoot, _guide;
    private readonly Button[] _orders, _tabs;
    private readonly Dropdown _zone, _era, _sort, _class;
    private readonly SpinBox _from, _to;
    private readonly CreatureList _list;
    private readonly CreatureView _view;
    private readonly Label _viewNote;
    private readonly Control _moves, _shown;
    private readonly VBoxContainer _facts, _body;
    private readonly ScrollContainer _bodyScroll;
    private readonly SpawnMapView _map;
    private readonly Control _mapFrame;
    private readonly List<PlaceGrid> _grids = [];
    private readonly Dictionary<Book.Sort, string> _sortNames = Sorts.ToDictionary(s => s.Sort, s => s.Name);
    private Task? _reading;
    private Action? _afterReading;
    private bool _loot, _down, _setting;
    private Order _order = Order.Name;
    /// <summary>The page on screen, and the one the player picked. They differ while a creature has no goods.</summary>
    private Page _page = Page.Spawns, _wanted = Page.Spawns;
    private BestiaryPage? _open;
    private readonly Stack<CatalogMob> _before = new();
    private readonly Button _back;
    private readonly KeptChoices _kept;
    /// <summary>The zone the player picked, "" for all. Without one the list begins where the player is.</summary>
    private string? _picked;

    // For the checks.
    internal CreatureList ListForTest => _list;
    internal ScrollContainer BodyForTest => _bodyScroll;
    internal ScrollContainer FactsForTest => _facts.GetParent<ScrollContainer>();
    internal CreatureView ViewForTest => _view;
    internal SpawnMapView MapForTest => _map;
    internal BestiaryPage? OpenForTest => _open;
    internal LineEdit SearchForTest => _search;
    internal Button TabForTest(Page page) => _tabs[(int)page];
    internal Button LootForTest => _byLoot;
    internal Button NamesForTest => _byName;
    internal Button GuideForTest => _guide;
    internal Button BackForTest => _back;
    internal IReadOnlyList<PlaceGrid> GridsForTest => _grids;
    internal bool IsBusy => _reading != null || _view.IsBusy || _drawing != null;
    internal string TextForTest => string.Join('\n', Texts(_body).Concat(Texts(_facts)).Prepend(_about.Text).Prepend(_name.Text));
    internal IEnumerable<Control> ItemRowsForTest => _body.GetChildren().OfType<Control>().Where(c => c.HasMeta("item"));
    internal void FilterForTest(string? zone = null, Book.Sort? sort = null, int? from = null, int? to = null, int? era = null, ClassId? cls = null)
    {
        if (era is { } e) { _era.Select(e + 1); FillZones(); }
        if (zone != null) ChooseZone(zone);
        if (sort is { } s) _sort.Select(Array.FindIndex(Sorts, x => x.Sort == s));
        if (cls is { } c) _class.Select((int)c + 1);
        if (from is { } f) _from.Value = f;
        if (to is { } t) _to.Value = t;
        Filter();
    }
    internal IEnumerable<string> ZonesForTest => Enumerable.Range(0, _zone.ItemCount).Where(i => !_zone.IsItemSeparator(i)).Select(i => _zone.GetItemMetadata(i).AsString());
    private static IEnumerable<string> Texts(Node of) => of.GetChildren().SelectMany(c => (c is Label l ? [l.Text] : c is Button { Text.Length: > 0 } b ? new[] { b.Text } : []).Concat(Texts(c)));

    internal BestiaryWindow(BestiaryLinks game)
    {
        _game = game;
        Layer = 24;
        var root = Root(this, "BestiaryWindow");
        var p = Window(root, Wide, High, "BESTIARY", "Every creature of every zone", "paw", Close, out _badge, out _);

        _search = At(p, new LineEdit { PlaceholderText = "Search", ClearButtonEnabled = true }, ListX, Top, ListWide, 60);
        Field(_search);
        _search.TextChanged += _ => Filter();
        _byName = Btn(p, "Names", ListX, Top + 70, 290, 46, () => Look(false), true, 21);
        _byLoot = Btn(p, "Loot and goods", ListX + 300, Top + 70, 290, 46, () => Look(true), size: 21);
        _zone = Pick(p, ListX, Top + 126, ListWide);
        _era = Pick(p, ListX, Top + 184, 290);
        _era.AddItem("All expansions");
        foreach (string era in Expansions.Names) _era.AddItem(era);
        _era.ItemSelected += _ => FillZones();
        _sort = Pick(p, ListX + 300, Top + 184, 290);
        foreach (var (_, name) in Sorts) _sort.AddItem(name);
        _class = Pick(p, ListX, Top + 242, 240);
        _class.AddItem("All classes");
        foreach (var cls in Enum.GetValues<ClassId>()) _class.AddItem(ClassicCharacterData.GetClass(cls).Name);
        _zone.ItemSelected += i => _picked = _zone.GetItemMetadata((int)i).AsString();
        foreach (var one in new[] { _zone, _era, _sort, _class }) one.ItemSelected += _ => Filter();
        Txt(p, "Level", ListX + 250, Top + 242, 56, 50, 20, Muted);
        _from = Number(p, ListX + 310, 1);
        _to = Number(p, ListX + 454, 99);
        _orders = Enum.GetValues<Order>().Select((o, i) => Btn(p, o.ToString(), ListX + i * 110, Top + 304, 102, 42, () => Arrange(o), size: 19)).ToArray();
        _count = Txt(p, "", ListX + 336, Top + 304, 254, 42, 20, Muted, align: Right);
        Box(p, ListX, Top + 356, ListWide, Bottom - Top - 356, r: 12);
        var scroll = Scroll(p, ListX + 4, Top + 362, ListWide - 18, Bottom - Top - 368, out var rows, 0);
        rows.AddChild(_list = new CreatureList(scroll));
        _list.Picked += mob => { _before.Clear(); Open(mob); };

        _shown = At(p, new Control { MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false }, 0, 0, Wide, High);
        _name = Txt(_shown, "", MidX, Top - 4, MidWide, 50, 34, Gold, true);
        _about = Txt(_shown, "", MidX, Top + 46, MidWide, 34, 21, Muted);
        Box(_shown, MidX, Top + 90, MidWide, 640, "07090e", r: 14);
        _view = At(_shown, new CreatureView(game.Models), MidX + 4, Top + 94, MidWide - 8, 632);
        _viewNote = Txt(_shown, "", MidX + 30, Top + 380, MidWide - 60, 60, 21, Muted, align: Center, wrap: true);
        _view.Ready_ += ShowMoves;
        _back = Btn(_shown, "Back", MidX + MidWide - 98, Top + 104, 84, 42, Return, size: 19);
        _moves = At(_shown, new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, MidX, Top + 740, MidWide, 44);
        Scroll(_shown, MidX, Top + 798, MidWide - BarWide, Bottom - Top - 798, out _facts, 0);

        string[] names = ["Spawns", "Loot", "Abilities", "Faction and quests", "Goods"];
        int[] wide = [170, 150, 170, 270, 150];
        int x = PageX;
        _tabs = names.Select((n, i) =>
        {
            var tab = Btn(_shown, n, x, Top, wide[i], 50, () => Turn((Page)i), size: 21);
            x += wide[i] + 10;
            return tab;
        }).ToArray();
        _mapFrame = Box(_shown, PageX, Top + 64, PageWide, 640, "07090e", r: 14);
        _mapFrame.MouseFilter = Control.MouseFilterEnum.Stop;
        _map = At(_mapFrame, new SpawnMapView(), 4, 4, PageWide - 8, 632);
        _map.Picked += spot => Choose(spot, fromMap: true);
        Btn(_mapFrame, "+", PageWide - 62, 12, 50, 50, () => _map.Zoom(1.5f), size: 26);
        Btn(_mapFrame, "−", PageWide - 62, 68, 50, 50, () => _map.Zoom(1 / 1.5f), size: 26);
        Btn(_mapFrame, "Whole zone", PageWide - 222, 12, 150, 50, () => Choose(-1), size: 20);
        _guide = Btn(_mapFrame, "Set waypoint", PageWide - 392, 12, 160, 50, Guide, size: 20);
        _bodyScroll = Scroll(_shown, PageX, Top + 64, PageWide - BarWide, Bottom - Top - 64, out _body, 6);

        const string here = "where I am";
        Hide();
        _kept = new KeptChoices("bestiary", Arranged).Flag("loot", () => _loot, v => _loot = v).List("era", _era)
            .Add("zone", () => _picked ?? here, v => _picked = v == here ? null : v, () => [here, "", _game.Zone()])
            .List("kind", _sort).List("class", _class).Box("from", _from).Box("to", _to).Option("order", () => _order, v => _order = v).Flag("down", () => _down, v => _down = v)
            .Option("page", () => _wanted, v => _wanted = v);
        MarkOrders();
        _kept.Read();
    }

    public void ReadLook() => _kept.Read();

    /// <summary>Shows the choices as they are now.</summary>
    private void Arranged()
    {
        MarkOrders();
        if (Book.IsReady && _zone.ItemCount > 0) { FillZones(); ChooseZone(_picked ?? _game.Zone()); }
        Look(_loot);
        ShowPage();
    }

    // Not before it is in the scene: one that was loaded ahead may never get there.
    public override void _EnterTree() => Expansions.Changed += EraChanged;
    public override void _ExitTree() => Expansions.Changed -= EraChanged;

    private static Dropdown Pick(Control p, int x, int y, int w) => At(p, new Dropdown(), x, y, w, 50);

    private SpinBox Number(Control p, int x, int value)
    {
        var box = At(p, new SpinBox { MinValue = 1, MaxValue = 99, Step = 1, Value = value, SelectAllOnFocus = true }, x, Top + 242, 136, 50);
        Field(box.GetLineEdit(), 20);
        box.ValueChanged += _ => Filter();
        return box;
    }

    internal void Close()
    {
        if (GetViewport()?.GuiGetFocusOwner() is { } focus && IsAncestorOf(focus)) focus.ReleaseFocus();
        Hide();
    }

    internal void Toggle() { if (Visible) Close(); else Open(); }

    /// <summary>Opens where it was left, the first time in the zone where the player is.</summary>
    internal void Open()
    {
        Show();
        WhenRead(() =>
        {
            _kept.Back();
            if (_zone.ItemCount == 0) { FillZones(); ChooseZone(_picked ?? _game.Zone()); }
            Filter();
            if (_open == null && _list.Rows.Count > 0) Open(_list.Rows[0]);
        });
    }

    /// <summary>Opens with this in the search, in all zones.</summary>
    internal void Find(string text)
    {
        Show();
        WhenRead(() =>
        {
            _kept.Meanwhile(() =>
            {
                Reset();
                _search.Text = text;
                Filter();
            });
            // The search also finds zones, but whoever is called so comes first, then the one in this zone.
            if (_list.Rows.Count > 0) Open(_list.Rows.OrderByDescending(m => Plain(m.Name) == Plain(text)).ThenByDescending(m => Plain(m.Name).Contains(Plain(text))).ThenByDescending(m => m.Zone == _game.Zone()).First());
        });
    }

    /// <summary>Opens at a creature that stands in the world. False when the book does not know it, such as a player's pet.</summary>
    internal bool Find(NpcDef def, string zone)
    {
        // No waiting here: the answer decides what the chat says. The catalog is read when the world begins.
        if (Lookup(def, zone) is not { } mob) return false;
        Show();
        WhenRead(() =>
        {
            _kept.Meanwhile(() =>
            {
                Reset();
                _picked = mob.Zone;
                ChooseZone(mob.Zone);
                Filter();
            });
            _before.Clear();
            Open(mob);
        });
        return true;
    }

    internal static CatalogMob? Lookup(NpcDef def, string zone)
    {
        var all = MobCatalog.Catalog;
        // A joined zone is not in the book, but the zones it is made of are.
        zone = JoinedContent.HomeOf(def.HomeZone ?? zone, def.NpcTypeId);
        return (def.SummonedAs is { } key ? all.ByKey(key) : null)
            ?? (def.NpcTypeId > 0 && all.ByType(zone, def.NpcTypeId) is { } known && Plain(known.Name) == Plain(def.Name) ? known : null)
            ?? all.ByKey($"{zone}/{def.Name}") ?? all.Mobs.FirstOrDefault(m => m.Zone == zone && Plain(m.Name) == Plain(def.Name));
    }

    /// <summary>The first time all data is read on another thread. Until then the window says so.</summary>
    private void WhenRead(Action then)
    {
        if (Book.IsReady && _reading == null) { then(); return; }
        _afterReading = then;
        _count.Text = "Reading…";
        _reading ??= Task.Run(Book.Read);
    }

    public override void _Process(double delta)
    {
        if (_reading is { IsCompleted: true } read)
        {
            _reading = null;
            if (read.IsFaulted) GD.PushError("EverQuest: the bestiary could not be read: " + read.Exception);
            else { _afterReading?.Invoke(); _afterReading = null; }
        }
        if (_drawing is { IsCompleted: true }) MapDrawn();
        if (!Visible || _open == null) return;
        if (_viewNote.Visible = !_view.IsBusy && _view.Failure != "") _viewNote.Text = _view.Failure;
        if (_page == Page.Spawns) FollowPlayer();
    }

    private void Reset()
    {
        _setting = true;
        _search.Text = "";
        _era.Select(0);
        _sort.Select(0);
        _class.Select(0);
        _from.Value = 1;
        _to.Value = 99;
        _setting = false;
        Look(false);
        _picked = "";
        FillZones();
        _zone.Select(0);
    }

    private void EraChanged()
    {
        // The expansions decide what drops, who comes up and how strong guards are.
        Callable.From(() =>
        {
            if (!IsInstanceValid(this) || !Book.IsReady || _zone.ItemCount == 0) return;
            FillZones();
            Filter();
            if (_open is { } open) Open(open.Mob);
        }).CallDeferred();
    }

    private void FillZones()
    {
        string before = _zone.Selected >= 0 ? _zone.GetItemMetadata(_zone.Selected).AsString() : "";
        int era = _era.Selected - 1;
        _zone.Clear();
        _zone.AddItem("All zones");
        _zone.SetItemMetadata(0, "");
        if (JoinedZones.Find(_game.Zone()) is { } joined)
        {
            _zone.AddItem(joined.Name);
            _zone.SetItemMetadata(1, joined.Code);
        }
        foreach (var group in MobCatalog.Catalog.Mobs.Select(m => m.Zone).Distinct().GroupBy(ZoneExits.Era).OrderBy(g => g.Key))
        {
            if (era >= 0 && group.Key != era) continue;
            _zone.AddSeparator(Expansions.Names[group.Key] + (Expansions.Has(group.Key) ? "" : " (closed)"));
            _zone.SetItemMetadata(_zone.ItemCount - 1, "|");
            foreach (string zone in group.OrderBy(z => ZoneExits.NameOf(z).Replace("The ", ""), StringComparer.OrdinalIgnoreCase))
            {
                _zone.AddItem(ZoneExits.NameOf(zone));
                _zone.SetItemMetadata(_zone.ItemCount - 1, zone);
            }
        }
        ChooseZone(before);
    }

    private void ChooseZone(string zone)
    {
        int at = Enumerable.Range(0, _zone.ItemCount).FirstOrDefault(i => _zone.GetItemMetadata(i).AsString() == zone);
        _zone.Select(at);
    }

    private void Look(bool loot)
    {
        _loot = loot;
        Mark(_byName, !loot);
        Mark(_byLoot, loot);
        _search.PlaceholderText = loot ? "Search for an item" : "Search";
        Filter();
    }

    private void Arrange(Order order)
    {
        _down = _order == order && !_down;
        _order = order;
        MarkOrders();
        Filter();
    }

    private void MarkOrders()
    {
        for (int i = 0; i < _orders.Length; i++)
        {
            Mark(_orders[i], i == (int)_order);
            _orders[i].Text = (Order)i + (i == (int)_order ? _down ? " ▼" : " ▲" : "");
        }
    }

    private static string Plain(string text) => text.Replace("'", "").Replace("`", "").Replace("-", " ").ToLowerInvariant();

    private void Filter()
    {
        if (_setting || !Book.IsReady || _zone.ItemCount == 0) return;
        string zone = _zone.GetItemMetadata(Math.Max(0, _zone.Selected)).AsString();
        int era = _era.Selected - 1, cls = _class.Selected - 1, from = (int)_from.Value, to = (int)_to.Value;
        var sort = Sorts[Math.Max(0, _sort.Selected)].Sort;
        string[] words = Plain(_search.Text).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool Found(CatalogMob mob)
        {
            if (words.Length == 0) return true;
            // All words have to be in the name of one item, not spread over several.
            if (_loot) return Book.Of(mob).Loot.Length > 0 && Array.TrueForAll(words, Plain(Book.Of(mob).Loot).Contains) && Book.Of(mob).Loot.Split('\n').Any(i => Array.TrueForAll(words, Plain(i).Contains));
            string text = Plain(mob.Name + " " + mob.ZoneName);
            return Array.TrueForAll(words, text.Contains);
        }
        var found = MobCatalog.Catalog.Mobs.Where(m => (zone == "" || JoinedZones.Holds(zone, m.Zone)) && (era < 0 || ZoneExits.Era(m.Zone) == era) && m.MaxLevel >= from && m.Level <= to
            && (cls < 0 || (int)Book.Of(m).Class == cls) && Book.Fits(m, sort) && Found(m));
        Func<CatalogMob, string> name = m => m.Name.StartsWith("a ", StringComparison.OrdinalIgnoreCase) ? m.Name[2..] : m.Name.StartsWith("an ", StringComparison.OrdinalIgnoreCase) ? m.Name[3..] : m.Name;
        var order = StringComparer.OrdinalIgnoreCase;
        IEnumerable<CatalogMob> sorted = _order switch
        {
            Order.Level => found.OrderBy(m => m.Level).ThenBy(m => m.MaxLevel).ThenBy(name, order),
            Order.Zone => found.OrderBy(m => m.ZoneName, order).ThenBy(name, order),
            _ => found.OrderBy(name, order).ThenBy(m => m.Level),
        };
        var rows = sorted.ToList();
        if (_down) rows.Reverse();
        _list.Fill(rows);
        _list.Reveal();
        _count.Text = rows.Count == 1 ? "1 creature" : $"{rows.Count:n0} creatures";
        _badge.Text = $"{MobCatalog.Catalog.Mobs.Count:n0} creatures";
        _kept.Keep();
    }

    private void Return() { if (_before.TryPop(out var mob)) Open(mob); }

    /// <summary>Follows a name on a page to that creature. Back leads here again.</summary>
    private void Visit(CatalogMob mob)
    {
        if (_open != null) _before.Push(_open.Mob);
        Open(mob);
    }

    internal void Open(CatalogMob mob)
    {
        _open = Book.Open(mob);
        _list.Choose(mob);
        _list.Reveal();
        _shown.Show();
        _back.Visible = _before.Count > 0;
        _name.Text = mob.Name;
        _about.Text = $"Level {(_open.Low.Level != _open.High.Level ? $"{_open.Low.Level}–{_open.High.Level}" : _open.Low.Level)}  ·  {ClassicCharacterData.GetClass(_open.Profile.Class).Name}  ·  {mob.ZoneName}";
        _tabs[(int)Page.Goods].Visible = _open.Sells.Count > 0;
        Clear(_moves);
        _view.Show(_open.Low);
        FillFacts();
        AskForMap();
        ShowPage();
    }

    private void ShowMoves()
    {
        Clear(_moves);
        if (_view.Can.Count < 2) return;
        int wide = (MidWide - (_view.Can.Count - 1) * 8) / _view.Can.Count, i = 0;
        foreach (var (state, name) in _view.Can)
            Btn(_moves, name, i++ * (wide + 8), 0, wide, 44, () => { _view.Do(state); MarkMoves(); }, size: 19);
        MarkMoves();
    }

    private void MarkMoves()
    {
        for (int i = 0; i < _view.Can.Count; i++) Mark(_moves.GetChild<Button>(i), _view.Can[i].State == _view.Doing);
    }

    internal void Turn(Page page)
    {
        _wanted = page;
        ShowPage();
        _kept.Keep();
    }

    private void ShowPage()
    {
        var page = _page = _wanted == Page.Goods && _open?.Sells.Count == 0 ? Page.Spawns : _wanted;
        for (int i = 0; i < _tabs.Length; i++) Mark(_tabs[i], i == (int)page);
        if (_open == null) return;
        Clear(_body);
        _grids.Clear();
        bool map = page == Page.Spawns && _open.Places > 0;
        _mapFrame.Visible = map;
        switch (page)
        {
            case Page.Spawns: FillSpawns(); break;
            case Page.Loot: FillLoot(); break;
            case Page.Abilities: FillAbilities(); break;
            case Page.People: FillPeople(); break;
            case Page.Goods: FillGoods(); break;
        }
        // Only now: a new size measures what is in there, and measured while empty the page could not be scrolled.
        int from = Top + 64 + (map ? 654 : 0);
        _bodyScroll.Position = new(PageX, from);
        _bodyScroll.Size = new(PageWide, Bottom - from);
        _bodyScroll.ScrollVertical = 0;
    }
}

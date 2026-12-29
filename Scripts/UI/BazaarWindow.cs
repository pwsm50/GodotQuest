using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>One row of the stall of another player.</summary>
internal sealed record StallOffer(ushort Trader, string Name, StallRow Row)
{
    internal ItemDef Item { get; } = ItemDatabase.Get(Row.Id)!;
}

/// <summary>Player traders in the Bazaar: what all of them sell, and the player's own stall. docs/reference/bazaar.md</summary>
internal sealed partial class BazaarWindow : CanvasLayer, ILook
{
    private const int RowHeight = 92, MostRows = 60;
    private static readonly (string Name, Func<ItemDef, bool> Fits)[] Kinds =
    [
        ("Everything", _ => true), ("Weapons", i => i.IsWeapon), ("Shields", i => i.Kind == ItemKind.Shield), ("Armor", i => i.Kind == ItemKind.Armor),
        ("Jewelry", i => i.Kind == ItemKind.Jewelry), ("Bags", i => i.BagSlots > 0), ("Other items", i => i.Kind == ItemKind.Other && i.BagSlots == 0),
    ];

    private readonly CharacterSheetUI _sheet;
    private readonly CharacterState _actor;
    private readonly Func<int> _purse;
    private readonly Control _root, _filters, _own;
    private readonly Label _badge, _status, _ownHint;
    private readonly Button _buyTab, _sellTab, _usable, _order, _one, _trade;
    private readonly LineEdit _search;
    private readonly OptionButton _kind;
    private readonly ScrollContainer _scroll;
    private readonly VBoxContainer _list;
    private readonly List<ItemCell> _cells = [];
    private readonly List<(LineEdit Field, string Id)> _fields = [];
    private List<StallOffer> _goods = [];
    private ushort? _only;
    private string _onlyName = "", _shown = "";
    private bool _isOpen, _cheapFirst = true, _forMe;
    private long _earned;
    private readonly KeptChoices _kept;

    /// <summary>The window wants the goods of all traders.</summary>
    internal event Action? Asked;
    internal event Action? Opened, Ended;
    internal event Action<ushort, StallRow, int>? Bought;
    /// <summary>The player wants to know which one a trader is.</summary>
    internal event Action<ushort>? Sought;

    internal bool Selling { get; private set; }
    internal bool IsOpen => _isOpen;
    internal string StatusForTest => _status.Text;
    internal Button TradeForTest => _trade;
    internal IReadOnlyList<StallOffer> OffersForTest => Matching().ToList();
    internal LineEdit SearchForTest => _search;
    internal LineEdit? PriceForTest(string id) => _list.FindChild("Price_" + id, true, false) as LineEdit;
    internal Button? BuyForTest(string id, int count) => _list.FindChild($"Buy_{id}_{count}", true, false) as Button;

    internal BazaarWindow(CharacterSheetUI sheet, CharacterState actor, Func<int> purse)
    {
        (_sheet, _actor, _purse) = (sheet, actor, purse);
        Layer = 24;
        _root = Root(this, "BazaarWindow");
        var p = Window(_root, 1420, 1100, "BAZAAR", "What players sell to each other", "star", Close, out _badge, out _);
        _buyTab = Btn(p, "Buy", 48, 180, 200, 58, () => Open(false));
        _sellTab = Btn(p, "My stall", 258, 180, 200, 58, () => Open(true));

        _filters = At(p, new Control(), 48, 252, 1324, 66);
        _search = At(_filters, new LineEdit { PlaceholderText = "Search by item or trader", ClearButtonEnabled = true }, 0, 0, 440, 62);
        Field(_search, 22);
        _search.TextChanged += _ => Display();
        _kind = At(_filters, new Dropdown { FitToLongestItem = false }, 450, 0, 210, 62);
        Field(_kind, 22);
        foreach (var (name, _) in Kinds) _kind.AddItem(name);
        _kind.ItemSelected += _ => Display();
        _usable = Btn(_filters, "I can wear it", 670, 0, 190, 62, () => { _forMe = !_forMe; Display(); }, size: 21);
        _order = Btn(_filters, "", 870, 0, 190, 62, () => { _cheapFirst = !_cheapFirst; Display(); }, size: 21);
        _one = Btn(_filters, "", 1070, 0, 254, 62, () => { _only = null; Display(); }, size: 21);

        _own = At(p, new Control(), 48, 252, 1324, 66);
        _ownHint = Txt(_own, "", 4, 0, 980, 62, 21, Muted, wrap: true);
        _trade = Btn(_own, "", 1004, 0, 320, 62, () => { if (_isOpen) Ended?.Invoke(); else { ReadPrices(); Opened?.Invoke(); } }, true);

        Box(p, 48, 332, 1324, 610);
        _scroll = Scroll(p, 62, 346, 1296, 582, out _list, 6);
        _status = Txt(p, "", 54, 952, 1310, 56, 23, Gold);
        Hide();
        _kept = new KeptChoices("bazaar", Display).List("kind", _kind).Flag("for me", () => _forMe, v => _forMe = v).Flag("cheapest first", () => _cheapFirst, v => _cheapFirst = v);
        _kept.Read();
    }

    public void ReadLook() => _kept.Read();

    internal void Close() => Hide();

    /// <param name="only">The one trader whose goods to show.</param>
    internal void Open(bool selling, ushort? only = null)
    {
        (Selling, _only, _shown) = (selling, only, "");
        _status.Text = "";
        Show();
        if (!selling) Asked?.Invoke();
        _scroll.ScrollVertical = 0;
        Display();
    }

    internal void SetOpen(bool open)
    {
        if (open) _earned = 0;
        _isOpen = open;
        _status.Text = "";
        Display();
    }

    internal void Sold(long copper)
    {
        _earned += copper;
        Display();
    }

    internal void Tell(string text) => _status.Text = text;
    internal void Refresh() { if (Visible && Selling) Display(); }

    internal void ShowGoods(List<StallOffer> goods)
    {
        _goods = goods;
        if (Visible && !Selling) Display();
    }

    public override void _Process(double delta)
    {
        if (!Visible) return;
        _badge.Text = Coins.Of(_purse());
        foreach (var cell in _cells) cell.Update(false);
    }

    private IEnumerable<StallOffer> Matching()
    {
        string text = _search.Text.Trim(), own = _actor.Class.ToString();
        var found = _goods.Where(o => (_only == null || o.Trader == _only) && Kinds[Math.Max(0, _kind.Selected)].Fits(o.Item)
            && (!_forMe || o.Item.Kind != ItemKind.Other && o.Item.AllowsClass(own))
            && (text == "" || o.Item.Name.Contains(text, StringComparison.OrdinalIgnoreCase) || o.Name.Contains(text, StringComparison.OrdinalIgnoreCase)));
        return _cheapFirst ? found.OrderBy(o => o.Row.Price).ThenBy(o => o.Item.Name) : found.OrderBy(o => o.Item.Name).ThenBy(o => o.Row.Price);
    }

    private void Display()
    {
        if (!Visible) return;
        Mark(_buyTab, !Selling);
        Mark(_sellTab, Selling);
        (_filters.Visible, _own.Visible) = (!Selling, Selling);
        Mark(_usable, _forMe);
        _order.Text = _cheapFirst ? "Cheapest first" : "By name";
        if (Selling) ShowOwn();
        else ShowOffers();
        _kept.Keep();
    }

    /// <summary>Whether the rows have to be made again. Making them takes the focus from a price and the place in the list.</summary>
    private bool Changed(string now)
    {
        if (now == _shown) return false;
        _shown = now;
        Clear(_list);
        _cells.Clear();
        _fields.Clear();
        return true;
    }

    private void ShowOffers()
    {
        if (_only is { } id && _goods.Find(o => o.Trader == id) is { } any) _onlyName = any.Name;
        _one.Visible = _only != null;
        _one.Text = $"{_onlyName}  ×";
        var found = Matching().ToList();
        if (!Changed($"buy {found.Count} " + string.Join("|", found.Take(MostRows).Select(o => $"{o.Trader} {o.Row}")))) return;
        foreach (var offer in found.Take(MostRows))
        {
            var (row, item) = (offer.Row, offer.Item);
            var line = Line(item, row.Used, row.Count);
            Txt(line, Coins.Of(row.Price), 560, 0, 250, RowHeight, 22, Gold, align: Right);
            Btn(line, offer.Name, 830, 16, 190, 60, () => Sought?.Invoke(offer.Trader), size: 20).TooltipText = "Target this trader";
            int[] counts = row.Count > 1 && item.StackLimit > 1 ? [1, Math.Min(row.Count, item.StackLimit)] : [1];
            for (int i = 0; i < counts.Length; i++)
            {
                int count = counts[i];
                var buy = Btn(line, count > 1 ? $"Buy {count}" : "Buy", 1036 + i * 118, 16, counts.Length > 1 ? 112 : 230, 60, () => Bought?.Invoke(offer.Trader, row, count), true, 21);
                buy.Name = $"Buy_{row.Id}_{count}";
                buy.TooltipText = $"{count} for {Coins.Of((int)Math.Min(int.MaxValue, (long)row.Price * count))}";
            }
        }
        if (found.Count > MostRows) Note($"{found.Count - MostRows} more. Search for a name to see them.");
        else if (found.Count == 0) Note(_goods.Count == 0 ? "No player trades here now." : "Nobody sells that.");
    }

    private void ShowOwn()
    {
        var pack = _actor.Inventory;
        var goods = pack.Goods();
        _trade.Text = _isOpen ? "Stop trading" : "Begin trading";
        _ownHint.Text = _isOpen ? $"You are a trader and have earned {Coins.Of((int)Math.Min(int.MaxValue, _earned))}. You stop when you move."
            : Coins.In("Goods lie in trader's satchels in your inventory. Give each a price for one, such as 12p 5g. Without a price it is not sold.");
        if (!Changed($"own {_isOpen} " + string.Join("|", goods.Select(g => $"{g.Item.Id} {g.Used} {g.Count}")))) return;
        foreach (var (item, used, count) in goods)
        {
            var line = Line(item, used, count);
            Txt(line, $"Merchants value it at {Coins.Of(item.ValueCopper)}", 560, 0, 400, RowHeight, 19, Muted, align: Right);
            int price = pack.Prices?.GetValueOrDefault(item.Id) ?? 0;
            var field = At(line, new LineEdit { PlaceholderText = "Price", MaxLength = 32, Editable = !_isOpen, Text = price > 0 ? Coins.Of(price) : "" }, 990, 16, 276, 60);
            Field(field, 22);
            field.Name = "Price_" + item.Id;
            _fields.Add((field, item.Id));
            field.TextSubmitted += _ => field.ReleaseFocus();
            field.FocusExited += () => SetPrice(field, item.Id);
        }
        if (goods.Count == 0) Note(pack.Satchels.Any() ? "Your trader's satchels hold nothing that you can sell. No Drop items stay with you." : "You need a Trader's Satchel. Merchants here sell them.");
    }

    private void ReadPrices()
    {
        // The others were read when the player left them.
        if (_fields.Find(f => f.Field.HasFocus()) is { Field: { } field, Id: { } id }) SetPrice(field, id);
    }

    private void SetPrice(LineEdit field, string id)
    {
        if (_isOpen) return;
        var prices = _actor.Inventory.Prices ??= [];
        if (Currency.Read(Coins.Without(field.Text)) is { } copper && copper <= StallRow.HighestPrice)
        {
            _status.Text = "";
            if (copper > 0) prices[id] = copper;
            else prices.Remove(id);
        }
        else _status.Text = Coins.In("Write a price such as 12p 5g, at most a million platinum.");
        int price = prices.GetValueOrDefault(id);
        // The same item with other charges left has a row of its own, but not a price of its own.
        foreach (var (other, itsId) in _fields) if (itsId == id) other.Text = price > 0 ? Coins.Of(price) : "";
    }

    private Control Line(ItemDef item, int used, int count)
    {
        var line = new Panel { CustomMinimumSize = new Vector2(0, RowHeight) };
        line.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00"));
        _list.AddChild(line);
        var shown = new InventoryItem { Slots = [new InventoryItem { Id = item.Id, Count = count, Used = used, Slots = new InventoryItem?[item.BagSlots] }] };
        _cells.Add(_sheet.MakeView(line, 6, 4, RowHeight - 8, () => shown, 0));
        Txt(line, item.Name, 146, 0, 410, RowHeight, 24, White, true).ClipText = true;
        return line;
    }

    private void Note(string text)
    {
        var line = new Control { CustomMinimumSize = new Vector2(0, 80) };
        _list.AddChild(line);
        Txt(line, text, 0, 0, 1270, 80, 22, Muted, align: Center);
    }
}

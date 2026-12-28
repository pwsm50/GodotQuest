using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>What a player who has fallen to this one carried, to choose one item from. Only on servers that allow it.</summary>
internal sealed partial class SpoilsWindow : CanvasLayer
{
    private const int Pitch = 128, Columns = 6, Rows = 5;
    private readonly Label _name;
    private readonly ItemCell[] _cells;
    private readonly Button[] _take;
    private InventoryItem _goods = new() { Slots = new InventoryItem?[Columns * Rows] };
    private string _corpse = "";

    /// <summary>The corpse and the item that the player has chosen.</summary>
    internal required Action<string, string> Take { get; init; }
    internal IEnumerable<string> GoodsForTest => _goods.Slots.OfType<InventoryItem>().Select(i => i.Id);
    internal Button ButtonForTest(int i) => _take[i];

    internal SpoilsWindow(CharacterSheetUI sheet)
    {
        Layer = 24;
        var root = Root(this, "SpoilsRoot");
        int wide = 48 + Columns * Pitch, high = 156 + Rows * 178;
        var p = Box(root, 0, 0, wide, high, "101219", "76603c", 22);
        _ = new FloatingPanel(root, p, "SpoilsRoot", .6f, new Vector2(.5f, .3f));
        _name = Txt(p, "", 28, 14, wide - 130, 56, 32, Gold, true);
        Txt(p, "Take one item. You have three minutes.", 28, 66, wide - 60, 40, 21, Muted);
        Btn(p, "×", wide - 88, 18, 64, 56, Close, size: 32);
        Rule(p, 24, 116, wide - 48);
        _take = new Button[Columns * Rows];
        _cells = Enumerable.Range(0, _take.Length).Select(i =>
        {
            int x = 24 + i % Columns * Pitch, y = 128 + i / Columns * 178;
            _take[i] = Btn(p, "Take", x, y + 124, 120, 42, () => { if (_goods.Slots[i] is { } item) Take(_corpse, item.Id); }, size: 20);
            return sheet.MakeView(p, x, y, 120, () => _goods, i);
        }).ToArray();
        Hide();
    }

    internal void Open(string name, string corpse, IEnumerable<InventoryItem> goods)
    {
        _name.Text = name + "'s belongings";
        _corpse = corpse;
        var all = goods.Take(_cells.Length).ToArray();
        _goods = new() { Slots = Enumerable.Range(0, _cells.Length).Select(i => all.ElementAtOrDefault(i)).ToArray() };
        for (int i = 0; i < _cells.Length; i++)
        {
            _cells[i].Update(false);
            _take[i].Visible = i < all.Length;
        }
        Show();
    }

    internal void Close() { _corpse = ""; Hide(); }

    /// <summary>The item has come, so there is nothing more to choose.</summary>
    internal void Done(string corpse) { if (_corpse == corpse) Close(); }
}

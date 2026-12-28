using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>What another player wears and holds, all of it, with the usual descriptions.</summary>
internal sealed partial class InspectWindow : CanvasLayer
{
    internal const int MostLetters = 2000;
    private const int Pitch = 128, Columns = 6;
    private static readonly EquipSlot[] Slots = Enum.GetValues<EquipSlot>();
    private readonly Label _name, _about;
    private readonly ItemCell[] _cells;
    private readonly Label[] _slotNames;
    private InventoryItem _worn = new() { Slots = new InventoryItem?[Slots.Length] };

    internal string NameForTest => _name.Text;
    internal IReadOnlyList<ItemCell> CellsForTest => _cells;
    internal IEnumerable<string> WornForTest => _worn.Slots.OfType<InventoryItem>().Select(i => i.Id);

    internal InspectWindow(CharacterSheetUI sheet)
    {
        Layer = 24;
        var root = Root(this, "InspectRoot");
        int rows = (Slots.Length + Columns - 1) / Columns, wide = 48 + Columns * Pitch, high = 156 + rows * 160;
        var p = Box(root, 0, 0, wide, high, "101219", "76603c", 22);
        _ = new FloatingPanel(root, p, "InspectRoot", .6f, new Vector2(.7f, .3f));
        _name = Txt(p, "", 28, 14, wide - 130, 56, 32, Gold, true);
        _about = Txt(p, "", 28, 66, wide - 60, 40, 21, Muted);
        Btn(p, "×", wide - 88, 18, 64, 56, Hide, size: 32);
        Rule(p, 24, 116, wide - 48);
        _slotNames = new Label[Slots.Length];
        _cells = Slots.Select((slot, i) =>
        {
            int x = 24 + i % Columns * Pitch, y = 128 + i / Columns * 160;
            _slotNames[i] = Txt(p, ItemDatabase.SlotDisplayName(slot), x, y + 122, Pitch - 4, 28, 17, Muted, align: Center);
            return sheet.MakeView(p, x, y, 120, () => _worn, i, slot);
        }).ToArray();
        Hide();
    }

    /// <summary>The ids of everything somebody wears, one for each place.</summary>
    internal static string Pack(CharacterState person) => string.Join('|', Slots.Select(s => person.EquippedItemIds.GetValueOrDefault(s, "")));

    internal void Open(string name, string about, string worn)
    {
        (_name.Text, _about.Text) = (name, about);
        string[] ids = worn.Split('|');
        _worn = new() { Slots = Slots.Select((_, i) => i < ids.Length && ItemDatabase.Get(ids[i]) != null ? new InventoryItem { Id = ids[i], Count = 1 } : null).ToArray() };
        foreach (var cell in _cells) cell.Update(false);
        Show();
    }
}

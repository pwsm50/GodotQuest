using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>What the player's pet carries. An item that is dropped on it goes to the pet.</summary>
internal sealed partial class PetInventoryWindow : CanvasLayer
{
    private const int Pitch = 128, Columns = 4, RowHigh = 158, Rows = CombatEngine.MostPetItems / Columns, Wide = 48 + Columns * Pitch, High = 134 + Rows * RowHigh + 78;
    private readonly Label _name, _about, _hint;
    private readonly ItemCell[] _cells;
    private readonly Label[] _hands;
    private readonly InventoryItem _carried = new() { Slots = new InventoryItem?[CombatEngine.MostPetItems] };
    private readonly Func<PetState?> _pet;
    private string? _shown;

    internal string NameForTest => _name.Text;
    internal string HintForTest => _hint.Text;
    internal IEnumerable<string> ItemsForTest => _cells.Select(c => c.Stack?.Id).OfType<string>();
    internal string HandForTest(int i) => _hands[i].Text;
    internal Button CellForTest(int i) => _cells[i].Button;

    /// <param name="give">Gives the player's own item with this id to the pet.</param>
    internal PetInventoryWindow(CharacterSheetUI sheet, Func<PetState?> pet, Action<string> give)
    {
        _pet = pet;
        Layer = 24;
        var root = Root(this, "PetInventoryRoot");
        var p = Box(root, 0, 0, Wide, High, "101219", "76603c", 22);
        _ = new FloatingPanel(root, p, "PetInventoryRoot", .7f, new Vector2(.97f, .3f));
        _name = Txt(p, "", 28, 14, Wide - 130, 56, 32, Gold, true);
        _name.ClipText = true;
        _about = Txt(p, "", 28, 66, Wide - 60, 40, 21, Muted);
        Btn(p, "×", Wide - 88, 18, 64, 56, Hide, size: 32);
        Rule(p, 24, 116, Wide - 48);
        _cells = new ItemCell[CombatEngine.MostPetItems];
        _hands = new Label[_cells.Length];
        for (int i = 0; i < _cells.Length; i++)
        {
            int x = 24 + i % Columns * Pitch, y = 128 + i / Columns * RowHigh;
            _hands[i] = Txt(p, "", x, y + 122, Pitch - 8, 28, 17, Muted, align: Center);
            var button = (_cells[i] = sheet.MakeView(p, x, y, 120, () => _carried, i)).Button;
            button.Pressed += () => { if (sheet.CarriedId is { } id) give(id); };
            ItemDrag.Source(button, () => null, item => give(item.Id));
        }
        Rule(p, 24, High - 72, Wide - 48);
        _hint = Txt(p, "", 28, High - 68, Wide - 56, 60, 18, Muted);
        Hide();
    }

    internal void Toggle() { if (Visible) Hide(); else Open(); }

    private void Open()
    {
        Refresh();
        Show();
    }

    public override void _Process(double delta) { if (Visible) Refresh(); }

    private void Refresh()
    {
        var pet = _pet() is { IsAlive: true } alive ? alive : null;
        string shown = pet == null ? "" : $"{pet.Name}|{pet.Level}|{pet.Creature != null}|{pet.HighestBlow(false)}|{string.Join('|', pet.Items)}";
        if (shown == _shown) return;
        _shown = shown;
        _name.Text = pet?.Name ?? "Pet inventory";
        _about.Text = pet == null ? "You do not have a pet." : $"Level {pet.Level}   ·   Hits for up to {pet.HighestBlow(false)}   ·   {pet.Items.Count} of {_cells.Length} items";
        _hint.Text = pet == null ? "" : pet.Creature != null ? "Drop an item here to give it.\nTo get it back, kill the creature after the charm ends." : "Drop an item here to give it away for good.";
        int hand = 0;
        for (int i = 0; i < _cells.Length; i++)
        {
            var item = pet != null && i < pet.Items.Count ? ItemDatabase.Get(pet.Items[i]) : null;
            _carried.Slots[i] = item == null ? null : new InventoryItem { Id = item.Id, Count = 1 };
            _hands[i].Text = item == null || !CarriedGear.Wields(item) ? "" : hand++ switch { 0 => "Main hand", 1 when CarriedGear.InHand(pet!.Items, off: true) != null => "Off hand", _ => "" };
            _cells[i].Update(false);
        }
    }
}

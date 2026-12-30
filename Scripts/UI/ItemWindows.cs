using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>An item that a description is about, for a window of its own.</summary>
/// <param name="Stack">What lies there. Null for the kind of item alone.</param>
/// <param name="Notes">Lines of the window that showed it, such as a price.</param>
internal sealed record ItemSight(CharacterState Who, ItemDef Item, InventoryItem? Stack, string?[] Notes)
{
    /// <summary>It is the player's own, so its window can use it.</summary>
    internal bool Mine { get; init; }
    /// <summary>The slot it is worn in.</summary>
    internal EquipSlot? Worn { get; init; }
    /// <summary>A right-click there does something else, and only one with Shift opens the window.</summary>
    internal bool NeedsShift { get; init; }
}

/// <summary>The open windows of single items, the one in front last. A right-click on an item in any window opens one. docs/reference/tooltips.md#item-windows</summary>
internal sealed partial class ItemWindows : Node
{
    private readonly Action<ItemUse> _use;

    internal ItemWindows(Action<ItemUse> use)
    {
        Name = "ItemWindows";
        _use = use;
    }

    internal IReadOnlyList<ItemWindow> All => [.. GetChildren().OfType<ItemWindow>().Where(w => !w.IsQueuedForDeletion())];

    /// <summary>Opens a window for the item. One that shows the same already comes to the front instead.</summary>
    internal void Open(ItemSight sight)
    {
        if (All.LastOrDefault(w => w.Shows(sight)) is { } open) { open.ToFront(); return; }
        // Each window has the place of the first number that is free, and the player's changes to it are kept.
        int number = 1;
        while (All.Any(w => w.Number == number)) number++;
        AddChild(new ItemWindow(sight, number, _use));
    }
}

/// <summary>One item with everything that its description says, what it changes compared with worn gear, and a button to use it.</summary>
internal sealed partial class ItemWindow : CanvasLayer
{
    private const int Gap = 6, RowHigh = 46, CloseSide = 28, ButtonWide = 120;
    private const double LookSeconds = .25;
    private readonly ItemSight _sight;
    private readonly Action<ItemUse> _use;
    private readonly Panel _frame;
    private readonly WindowGesture _gesture;
    private readonly Button _close, _useIt, _compare;
    private Card[] _cards = [];
    private InventoryItem? _stack;
    private bool _compares = true;
    /// <summary>The last choice counts for the windows opened after it.</summary>
    private readonly KeptChoices _kept;
    private string _shown = "";
    private double _nextLook;

    internal int Number { get; }
    internal Control FrameForTest => _frame;
    internal Button UseForTest => _useIt;
    internal Button CompareForTest => _compare;
    internal Button CloseForTest => _close;
    internal IReadOnlyList<Card> CardsForTest => _cards;

    internal ItemWindow(ItemSight sight, int number, Action<ItemUse> use)
    {
        (_sight, _stack, Number, _use) = (sight, sight.Stack, number, use);
        Layer = 24;
        var root = Root(this, "ItemWindowRoot");
        _frame = Box(root, 0, 0, 336, 200, "0b0d13fa", "8d7443", 10);
        _close = Btn(_frame, "×", 0, 7, CloseSide, CloseSide, Close, size: 20);
        _useIt = Btn(_frame, ItemCards.Verb(sight.Item), 0, 0, ButtonWide, RowHigh - 10, Use, size: 18);
        _compare = Btn(_frame, "Compare", 0, 0, ButtonWide, RowHigh - 10, () => { _compares = !_compares; _kept!.Keep(); Refresh(); }, size: 18);
        _kept = new KeptChoices("item", Refresh).Flag("compare", () => _compares, v => _compares = v);
        _kept.Read();
        Refresh();
        if (sight.Item.IsMythical) _frame.AddChild(new MythicalBorder());
        // Three beside each other with room for the comparison, in three rows, and further ones a little beside those.
        int at = number - 1, again = at / 9 % 4;
        var start = new Vector2(.28f + at % 3 * .24f + again * .03f, .08f + at / 3 % 3 * .28f + again * .04f);
        var floating = new FloatingPanel(root, _frame, $"ItemWindow{number}", 1, start, growsDown: true);
        _gesture = floating.Gesture;
    }

    /// <summary>Whether it is about the same thing: the same stack or worn piece, or for goods of others the same kind with as many charges.</summary>
    internal bool Shows(ItemSight other)
        => _sight.Item == other.Item && _sight.Mine == other.Mine
            && (_sight.Mine ? Find() is var (stack, worn, _) && (other.Worn != null ? worn == other.Worn : stack == other.Stack) : (_sight.Stack?.Used ?? 0) == (other.Stack?.Used ?? 0));

    internal void ToFront() => _gesture.Raise();

    internal void Close()
    {
        Hide();
        QueueFree();
    }

    public override void _Process(double delta)
    {
        if ((_nextLook -= delta) > 0) return;
        _nextLook = LookSeconds;
        Refresh();
    }

    /// <summary>
    /// The player's own item where it is now, since it can be moved, worn or used up while its window is open. When the
    /// very same one is gone, another of its kind takes its place.
    /// </summary>
    private (InventoryItem? Stack, EquipSlot? Worn, ItemUse? Use) Find()
    {
        if (!_sight.Mine) return (_sight.Stack, null, null);
        var (who, id) = (_sight.Who, _sight.Item.Id);
        var pack = who.Inventory;
        var bags = pack.Places.SelectMany(bag => bag.Slots.Select((stack, i) => (bag, stack, i))).Where(s => s.stack?.Id == id).ToList();
        if (_stack != null && bags.Find(s => s.stack == _stack) is { stack: not null } same) return (_stack, null, ItemUse.Carried(pack, same.bag, same.i));
        // In the bank or in a trade.
        if (_stack != null && new[] { pack.Offer, pack.Vault?.Own, pack.Vault?.Shared }.Any(place => place?.Contents().Contains(_stack) == true)) return (_stack, null, null);
        var slots = who.EquippedItemIds.Where(e => e.Value == id).Select(e => e.Key).ToList();
        if (slots.Count > 0)
        {
            var slot = _sight.Worn is { } first && slots.Contains(first) ? first : slots[0];
            return (new() { Id = id, Count = who.EquippedCount(slot), Used = who.EquippedUsed(slot) }, slot, ItemUse.Equipped(who, slot));
        }
        if (bags.Count == 0) return (null, null, null);
        _stack = bags[0].stack;
        return (_stack, null, ItemUse.Carried(pack, bags[0].bag, bags[0].i));
    }

    private void Use()
    {
        if (Find().Use is { } use) _use(use);
        _nextLook = 0;
    }

    /// <summary>Makes the cards anew when something about the item or the worn gear has changed.</summary>
    private void Refresh()
    {
        var (stack, worn, use) = Find();
        var who = _sight.Who;
        string now = string.Join('|', [$"{who.Level} {GameIcons.Version} {_compares} {worn} {use != null} {stack?.Used} {stack?.Count} {ItemCards.Looted(who, _sight.Item)}",
            .. stack?.Contents().Select(s => $"{s.Id} {s.Count}") ?? [], .. who.EquippedItemIds.OrderBy(e => e.Key).Select(e => $"{e.Key} {e.Value}")]);
        if (now == _shown) return;
        _shown = now;
        foreach (var card in _cards) { _frame.RemoveChild(card); card.QueueFree(); }
        bool rivals = worn == null && ItemCards.Replaces(who, _sight.Item);
        _cards = ItemCards.InWindow(_sight, stack, rivals && _compares, CloseSide);
        int x = 0, tall = 0;
        foreach (var card in _cards)
        {
            _frame.AddChild(card);
            _frame.MoveChild(card, 0);
            card.Position = new(x, 0);
            x += (int)card.Size.X + Gap;
            tall = Math.Max(tall, (int)card.Size.Y);
        }
        bool usable = _sight.Mine && _sight.Item.IsUsable;
        _useIt.Visible = usable;
        _useIt.Disabled = use == null;
        _useIt.TooltipText = use == null ? "Have it in your bags or wear it to use it." : "";
        _compare.Visible = rivals;
        Mark(_compare, _compares);
        int below = (int)_cards[0].Size.Y;
        _useIt.Position = new(12, below + 4);
        _compare.Position = new(usable ? 18 + ButtonWide : 12, below + 4);
        _close.Position = new(x - Gap - CloseSide - 7, 7);
        _frame.Size = new(x - Gap, Math.Max(tall, usable || rivals ? below + RowHigh : 0));
    }
}

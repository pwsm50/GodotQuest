using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>The Sell tab: everything in the player's bags, at what this merchant pays for it.</summary>
public partial class SpellVendorUI
{
    /// <summary>A stack in the player's bags. Refusal says why no merchant takes it.</summary>
    internal sealed record Ware(InventoryItem Bag, int Index, InventoryItem Stack, ItemDef Item, string? Refusal);

    private readonly List<Ware> _wares = new();
    private Button _buyTab = null!, _sellTab = null!;
    private bool _selling;

    internal IReadOnlyList<Ware> Wares => _wares;
    internal bool IsSelling => _selling;
    internal event Action? ItemSold;

    internal int Paying(ItemDef item) => MerchantStock.Paying(item.ValueCopper, Markup);

    internal void ShowTab(bool selling)
    {
        _selling = selling;
        _feedback = "";
        Refresh();
        _scroll.ScrollVertical = 0;
    }

    private void ListWares()
    {
        _wares.Clear();
        Gather(_character.Inventory.Root);
        // What can be sold comes first, otherwise in the order of the bags.
        var ordered = _wares.OrderBy(w => w.Refusal != null).ToList();
        _wares.Clear();
        _wares.AddRange(ordered);

        void Gather(InventoryItem bag)
        {
            for (int i = 0; i < bag.Slots.Length; i++)
            {
                if (bag.Slots[i] is not { } stack) continue;
                if (ItemDatabase.Get(stack.Id) is { } item)
                    _wares.Add(new(bag, i, stack, item, item.IsNoDrop ? "No Drop" : _character.Inventory.IsLocked(bag, i) ? "On sale" : Paying(item) == 0 ? "Worthless" : stack.Slots.Any(s => s != null) ? "Not empty" : null));
                Gather(stack);
            }
        }
    }

    private Control BuildWareRow(int index, Ware ware) => BuildItemRow(ware.Item, ware.Stack.Count > 1 ? $"{ware.Item.Name} x{ware.Stack.Count}" : ware.Item.Name,
        [GoodsLine(ware.Item), ware.Item.Description], Paying(ware.Item), "Sell", ware.Refusal, ware.Stack.Count, count => Sell(index, count));

    /// <summary>Sells part or all of a stack from the Sell tab's list.</summary>
    internal bool Sell(int index, int count = 1)
    {
        if (index < 0 || index >= _wares.Count) return false;
        var (bag, slot, stack, item, _) = _wares[index];
        // The bags may have changed since the list was made.
        if (bag.Slots[slot] != stack || !_character.Inventory.Holds(bag) || count < 1 || count > stack.Count)
        {
            Refresh();
            SetFeedback("That is no longer there.");
            return false;
        }
        if (_character.Inventory.IsLocked(bag, slot)) { SetFeedback($"{item.Name} is on sale at your own stall."); return false; }
        if (item.IsNoDrop || stack.Slots.Any(s => s != null))
        {
            SetFeedback(item.IsNoDrop ? $"{item.Name} is No Drop and cannot be sold." : $"Empty the {item.Name} first.");
            return false;
        }
        long value = (long)Paying(item) * count;
        if (value <= 0 || value > int.MaxValue - _engine.CoinsCopper)
        {
            SetFeedback(value <= 0 ? $"{item.Name} is worth nothing." : "You cannot carry that much coin.");
            return false;
        }
        _engine.AddCoins((int)value);
        int used = stack.Used;
        if ((stack.Count -= count) <= 0) bag.Slots[slot] = null;
        _character.Inventory.Recover();
        _feedback = $"You sold {item.Name}{(count > 1 ? $" x{count}" : "")} for {FormatCoins((int)value)}.";
        Refresh();
        Message?.Invoke(_feedback);
        Stocked?.Invoke(item.Id, count, used);
        ItemSold?.Invoke();
        return true;
    }
}

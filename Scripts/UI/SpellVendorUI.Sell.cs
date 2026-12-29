using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>The Sell tab: everything in the player's bags, at what this merchant pays for it.</summary>
public partial class SpellVendorUI
{
    /// <summary>A stack in the player's bags. Refusal says why no merchant takes it. Kept is what the player marked as not for sale.</summary>
    internal sealed record Ware(InventoryItem Bag, int Index, InventoryItem Stack, ItemDef Item, string? Refusal, bool Kept);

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
        // What can be sold comes first, then what is marked as not for sale, otherwise in the order of the bags.
        var ordered = _wares.OrderBy(w => w.Refusal != null ? 2 : w.Kept ? 1 : 0).ToList();
        _wares.Clear();
        _wares.AddRange(ordered);

        void Gather(InventoryItem bag)
        {
            for (int i = 0; i < bag.Slots.Length; i++)
            {
                if (bag.Slots[i] is not { } stack) continue;
                if (ItemDatabase.Get(stack.Id) is { } item)
                    _wares.Add(new(bag, i, stack, item, item.IsNoDrop ? "No Drop" : _character.Inventory.IsLocked(bag, i) ? "On sale" : Paying(item) == 0 ? "Worthless" : stack.Slots.Any(s => s != null) ? "Not empty" : null, _character.NotForSale.Contains(stack.Id)));
                Gather(stack);
            }
        }
    }

    private Control BuildWareRow(int index, Ware ware) => BuildItemRow(ware.Item, ware.Stack, ware.Stack.Count,
        "", Paying(ware.Item), "Sell", ware.Refusal, ware.Stack.Count, count => Sell(index, count),
        line => AddMark(line, ware), ware.Kept);

    /// <summary>The next row moves under the mouse when one is marked. The second half of a double-click must not hit it.</summary>
    private const ulong MarkPause = 200;
    private ulong _marked;

    /// <summary>The switch that keeps this kind of item from every merchant. What nobody would buy anyway has none.</summary>
    private void AddMark(HBoxContainer line, Ware ware)
    {
        var size = new Vector2(130, 38);
        if (!ware.Kept && (ware.Item.IsNoDrop || Paying(ware.Item) == 0))
        {
            line.AddChild(new Control { CustomMinimumSize = size, MouseFilter = Control.MouseFilterEnum.Ignore });
            return;
        }
        Button mark = MakeButton("Not for sale", 15);
        mark.Name = "Mark";
        mark.CustomMinimumSize = size;
        mark.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        mark.TooltipText = ware.Kept ? $"Allow selling {ware.Item.Name} again." : $"Never sell {ware.Item.Name}, to any merchant or by auto-sell.";
        Choose(mark, ware.Kept);
        mark.Pressed += () =>
        {
            ulong now = Time.GetTicksMsec();
            if (_marked > 0 && now - _marked < MarkPause) return;
            _marked = now;
            _character.SetNotForSale(ware.Item.Id, !ware.Kept);
            _feedback = "";
            Refresh();
        };
        line.AddChild(mark);
    }

    /// <summary>Sells part or all of a stack from the Sell tab's list.</summary>
    internal bool Sell(int index, int count = 1)
    {
        if (index < 0 || index >= _wares.Count) return false;
        var (bag, slot, stack, item, _, _) = _wares[index];
        // The bags may have changed since the list was made.
        if (bag.Slots[slot] != stack || !_character.Inventory.Holds(bag) || count < 1 || count > stack.Count)
        {
            Refresh();
            SetFeedback("That is no longer there.");
            return false;
        }
        if (_character.Inventory.IsLocked(bag, slot)) { SetFeedback($"{item.Name} is on sale at your own stall."); return false; }
        if (_character.NotForSale.Contains(item.Id)) { SetFeedback($"{item.Name} is marked as not for sale."); return false; }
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

using CampCheck.Game.Characters;

namespace CampCheck.Game.Items;

/// <summary>An item where it lies, so that a cast can check at its end that it is still there.</summary>
/// <param name="Left">Charges left: below zero for no limit, zero when they are spent or the item is gone.</param>
/// <param name="Spend">Takes one charge.</param>
public sealed record ItemUse(ItemDef Item, bool Worn, Func<int> Left, Action Spend)
{
    /// <summary>The item in one slot of the pack or a bag. Null when a click there does nothing.</summary>
    internal static ItemUse? Carried(Inventory pack, InventoryItem bag, int index)
    {
        if (bag.Slots.ElementAtOrDefault(index) is not { } stack || ItemDatabase.Get(stack.Id) is not { IsUsable: true } item || pack.IsLocked(bag)) return null;
        return new(item, false, () => bag.Slots[index] == stack && pack.Holds(bag) ? item.ChargesLeft(stack.Used, stack.Count) : 0, () =>
        {
            if (item.StackLimit <= 1) stack.Used++;
            else stack.Count--;
            if (stack.Count <= 0 || item.StackLimit <= 1 && item.IsGone(stack.Used)) bag.Slots[index] = null;
        });
    }

    internal static ItemUse? Equipped(CharacterState character, EquipSlot slot)
        => character.GetEquippedItem(slot) is not { IsUsable: true } item ? null
            : new(item, true, () => character.GetEquippedItem(slot) == item ? item.ChargesLeft(character.EquippedUsed(slot), character.EquippedCount(slot)) : 0,
                () => character.SpendEquipped(slot));
}

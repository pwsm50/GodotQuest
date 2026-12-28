using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Items;

/// <summary>
/// Dresses a test player in one of the three gear sets and fills the slots that the sets leave empty with the best
/// that classic creatures drop. Loot tables end in March 2000, so nothing from Kunark or later gets in.
/// </summary>
internal static class SummonGear
{
    /// <summary>Medium gear comes from creatures up to this level.</summary>
    private const int MediumLevel = 35;
    private const int RareChance = 1;
    private static readonly EquipSlot[] Open = [EquipSlot.Shoulders, EquipSlot.Back, EquipSlot.OffHand, EquipSlot.Range, EquipSlot.Ear2, EquipSlot.Wrist2, EquipSlot.Finger2];

    /// <summary>Every item that a creature drops, with the lowest level of any creature that has it.</summary>
    private static readonly Lazy<(ItemDef Item, int Level)[]> Drops = new(() =>
    {
        var lowest = new Dictionary<int, int>();
        foreach (var creature in LootTables.Creatures.Values)
            foreach (int id in creature.Extra.Prepend(creature.Table))
                if (LootTables.Tables.TryGetValue(id, out var table))
                    foreach (var entry in table.Groups.SelectMany(g => g.Entries).Where(e => e.Chance >= RareChance))
                        lowest[entry.Item] = Math.Min(lowest.GetValueOrDefault(entry.Item, int.MaxValue), creature.MinLevel);
        return lowest.Select(d => (Item: ItemDatabase.Get(DroppedItems.FindId(d.Key) ?? ""), Level: d.Value))
            .Where(d => d.Item is { Kind: not ItemKind.Other }).Select(d => (d.Item!, d.Level)).ToArray();
    });

    internal static void Dress(CharacterState state, GearTier tier)
    {
        state.SetEquipmentSet(tier);
        if (tier == GearTier.Starter) return;
        // The best sets have a plain weapon for some classes.
        if (tier == GearTier.BestInSlot && state.GetEquippedItem(EquipSlot.MainHand)?.Id.StartsWith("fine_steel") == true) Fill(state, EquipSlot.MainHand, tier);
        foreach (EquipSlot slot in Open) Fill(state, slot, tier);
    }

    private static void Fill(CharacterState state, EquipSlot slot, GearTier tier)
    {
        ItemDef? worn = state.GetEquippedItem(slot);
        var best = Drops.Value.Where(d => (tier == GearTier.BestInSlot || d.Level <= MediumLevel) && state.CannotEquip(d.Item, slot) == null
                && (slot != EquipSlot.OffHand || !d.Item.IsTwoHanded) && (slot != EquipSlot.MainHand || d.Item.WeaponDamage > 0) && d.Item.Id != state.GetEquippedItem(EquipSlot.MainHand)?.Id)
            .Select(d => (d.Item, Value: Value(state, d.Item, slot))).OrderByDescending(d => d.Value).ThenBy(d => d.Item.Id).FirstOrDefault();
        if (best.Item != null && best.Value > (worn == null ? 0f : Value(state, worn, slot))) state.Equip(best.Item.Id, slot);
    }

    /// <summary>A rough worth of an item for a class: what it lives on, then health and armor.</summary>
    private static float Value(CharacterState state, ItemDef item, EquipSlot slot)
    {
        bool melee = Fights(state.Class);
        float value = item.Ac * (melee ? 2f : 1f) + item.Stat("HP") + item.Stat("STA") * (melee ? 2f : 1f);
        if (state.ClassDef.ManaStat is { } mana) value += item.Stat("MANA") + item.Stat(mana == StatId.Wisdom ? "WIS" : "INT") * 4f;
        if (!melee) return value;
        value += item.Stat("STR") * 2f + item.Stat("DEX") + item.Stat("AGI") + item.HastePct * 4f;
        if (slot is EquipSlot.MainHand or EquipSlot.OffHand && item.IsWeapon) value += item.WeaponDamage * 200f / Math.Max(10, item.WeaponDelay);
        return value;
    }

    internal static bool Fights(ClassId cls) => cls is ClassId.Warrior or ClassId.Paladin or ClassId.ShadowKnight or ClassId.Ranger
        or ClassId.Monk or ClassId.Rogue or ClassId.Bard or ClassId.Beastlord;
}

using CampCheck.Game.Items;

namespace CampCheck.Game.Characters;

/// <summary>
/// What a character's belongings weigh and what too much of it does. All weights are in tenths of a pound, the way
/// EverQuest's item data has them. docs/reference/survival.md tells sources from estimates.
/// </summary>
public static class Load
{
    /// <summary>Nobody can put things on the ground here, so even the heaviest load leaves this part of the speed.</summary>
    private const float SlowestFactor = .2f;

    /// <summary>A stack or a bag with everything in it.</summary>
    internal static int Of(InventoryItem item)
    {
        ItemDef? def = ItemDatabase.Get(item.Id);
        int own = (def?.Weight ?? 0) * Math.Max(1, item.Count);
        return item.Slots.Length == 0 ? own : own + Inside(item) * (100 - Math.Clamp(def?.Lighter ?? 0, 0, 100)) / 100;
    }

    internal static int Inside(InventoryItem bag) => bag.Slots.OfType<InventoryItem>().Sum(Of);

    /// <summary>Ten coins weigh a pound, of whatever metal. Each purse holds as few coins as it can.</summary>
    public static int OfCoins(int copper) => copper / 1000 + copper / 100 % 10 + copper / 10 % 10 + copper % 10;

    internal static int Worn(CharacterState who) => who.EquippedItemIds.Sum(worn => (ItemDatabase.Get(worn.Value)?.Weight ?? 0) * Math.Max(1, who.EquippedCount(worn.Key)));

    internal static int Carried(CharacterState who, int copper) => Worn(who) + Packed(who) + OfCoins(copper);

    /// <summary>In the bags and on the pointer.</summary>
    internal static int Packed(CharacterState who) => Inside(who.Inventory.Root) + (who.Inventory.Hand is { } hand ? Inside(hand) : 0);

    public static float Overload(int weight, int limit) => weight <= limit ? 0f : (weight - limit) / (float)limit;
    public static float SpeedFactor(float overload) => Math.Clamp(1f - overload, SlowestFactor, 1f);
    public static int AgilityLoss(float overload, int agility) => (int)(Math.Max(0, agility) * Math.Min(.8f, overload));

    /// <summary>The armor class a monk gains below the first weight and loses above the second, both by level.</summary>
    public static int MonkArmorClass(int level, int weight)
    {
        (int light, int heavy) = level switch
        {
            < 15 => (14, 30), < 30 => (15, 32), < 45 => (16, 34), < 51 => (17, 36), < 55 => (18, 38), < 60 => (20, 40),
            < 62 => (24, 45), < 64 => (24, 47), < 65 => (24, 50), _ => (24, 53),
        };
        float pounds = weight / 10f;
        if (pounds <= heavy) return (int)((level + 5) * Math.Clamp(1f - (pounds - light) / 15f, 0f, 1f));
        return -(int)((level + 5) * Math.Min(1f, (pounds - (heavy - 10)) / 100f));
    }
}

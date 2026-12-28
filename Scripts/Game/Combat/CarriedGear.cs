using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>What the things do that somebody gave to a pet or a creature. docs/reference/pets.md</summary>
internal static class CarriedGear
{
    // Weapons add twice their damage at most. Below level 10 nobody can make use of the better ones.
    private const int WeakestLevels = 10, WeakestMost = 21;

    /// <summary>Whether this goes into the hands, the first such item into the main one and the next into the other.</summary>
    internal static bool Wields(ItemDef item) => item.IsWeapon && item.WeaponDamage > 0 && item.WeaponSkill is not ("Archery" or "Throwing");

    private static IEnumerable<ItemDef> Known(List<string> items) => items.Select(ItemDatabase.Get).OfType<ItemDef>();
    /// <summary>The weapon in a hand. One that takes both hands leaves the other empty.</summary>
    internal static ItemDef? InHand(List<string> items, bool off)
    {
        if (items.Count == 0) return null;
        var held = Known(items).Where(Wields).Take(2).ToArray();
        return !off ? held.FirstOrDefault() : held.Length == 2 && !held[0].IsTwoHanded ? held[1] : null;
    }
    internal static float Haste(List<string> items) => items.Count == 0 ? 0f : Known(items).Max(i => (float?)i.HastePct) ?? 0f;
    internal static int Sum(List<string> items, string stat) => items.Count == 0 ? 0 : Known(items).Sum(i => i.Stat(stat));

    /// <summary>The hardest blow of somebody who hits for up to <paramref name="own"/> without a weapon.</summary>
    internal static int HighestBlow(ItemDef? weapon, int level, int own)
        => weapon == null ? own : Math.Max(own, level < WeakestLevels ? Math.Min(WeakestMost, weapon.WeaponDamage * 2) : weapon.WeaponDamage * 2);
}

public sealed partial class CombatMob
{
    /// <summary>What players gave it while they held it by a charm. The world shares this list with the creature's body, which loses it in death.</summary>
    internal List<string> Gifts { get; init; } = new();
    /// <summary>The weapon that somebody gave it, unless it was knocked out of its hand.</summary>
    internal ItemDef? InHand(bool off) => Gifts.Count == 0 || Effects.Any(e => e.Id == ClassSkills.DisarmEffect) ? null : CarriedGear.InHand(Gifts, off);
}

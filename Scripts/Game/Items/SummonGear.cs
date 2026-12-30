using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

/// <summary>
/// Dresses a test player in one of the three gear sets. Up to level 50 the sets are classic, and drops fill the slots that they leave empty.
/// Above that every slot gets the best that the open expansions have for the class. docs/reference/test-players.md.
/// </summary>
internal static class SummonGear
{
    /// <summary>The last level whose gear is classic.</summary>
    internal const int ClassicLevel = 50;
    /// <summary>Medium gear comes from ordinary creatures up to this level, and above the classic levels from those this far below the wearer.</summary>
    private const int MediumLevel = 35, MediumBelow = 5;
    private static readonly EquipSlot[] Open = [EquipSlot.Shoulders, EquipSlot.Back, EquipSlot.OffHand, EquipSlot.Range, EquipSlot.Ear2, EquipSlot.Wrist2, EquipSlot.Finger2];
    // The hands first, because a weapon for both would leave no place for the other.
    private static readonly EquipSlot[] All = [EquipSlot.MainHand, EquipSlot.OffHand, .. Enum.GetValues<EquipSlot>().Where(s => s is not (EquipSlot.MainHand or EquipSlot.OffHand or EquipSlot.Ammo))];

    /// <param name="Era">The first expansion that has it.</param>
    /// <param name="Level">The lowest level of an ordinary creature that drops it, or 0 when only a raid boss, a quest, a craft or a merchant has it.</param>
    internal readonly record struct Source(ItemDef Item, int Era, int Level);

    /// <summary>Everything that can be worn and had, from ItemSources.json (CAMP_CHECK_QUESTS_ONLY=supply:gear=file writes it).</summary>
    private static readonly Lazy<Source[]> Sources = new(() =>
    {
        using var stream = typeof(SummonGear).Assembly.GetManifestResourceStream("ItemSources.json") ?? throw new InvalidOperationException("ItemSources.json is not embedded");
        return JsonSerializer.Deserialize<Dictionary<int, int[]>>(stream)!
            .Select(s => new Source(ItemDatabase.Get(DroppedItems.FindId(s.Key) ?? "")!, s.Value[0], s.Value[1])).Where(s => s.Item is { Kind: not ItemKind.Other } && !StopsWearer(s.Item)).ToArray();
    });
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<ClassId, Source[]> ForClass = [];

    /// <summary>A weapon like the Divine Hammer of Consternation, whose blows make its wearer invulnerable. Whoever is cannot fight.</summary>
    private static bool StopsWearer(ItemDef item) => item.Proc is { } proc && ItemSpells.Get(proc.SpellId)?.Has(Invulnerability) == true;
    private const int Invulnerability = 40;

    /// <summary>Where an item comes from, for the checks.</summary>
    internal static Source? SourceOf(ItemDef item) => Sources.Value.Where(s => s.Item == item).Select(s => (Source?)s).FirstOrDefault();

    /// <summary>For the raid checks: medium gear comes from ordinary creatures five levels below the wearer at every level, together with these items, which the
    /// bosses dropped who had to die on the way.</summary>
    internal static IReadOnlySet<string>? SpoilsForTest;
    /// <summary>For the raid checks: the resistances for the next boss, the most important first. Raids put on what they have of it.</summary>
    internal static string[] ResistsForTest = [];

    internal static void Dress(CharacterState state, GearTier tier)
    {
        state.SetEquipmentSet(tier);
        if (tier == GearTier.Starter) return;
        if (!ForClass.TryGetValue(state.Class, out var all)) ForClass[state.Class] = all = Sources.Value.Where(s => s.Item.AllowsClass(state.Class.ToString())).ToArray();
        bool best = tier == GearTier.BestInSlot, later = state.Level > ClassicLevel || SpoilsForTest != null;
        int era = later ? Expansions.Open : Expansions.Classic, top = later ? state.Level - MediumBelow : MediumLevel;
        var choice = all.Where(s => s.Era <= era && (best || s.Level > 0 && s.Level <= top || SpoilsForTest?.Contains(s.Item.Id) == true) && state.NotFor(s.Item) == null).Select(s => s.Item).ToArray();
        if (later)
        {
            if (state.GetEquippedItem(EquipSlot.MainHand)?.IsTwoHanded == true && choice.Any(i => Holds(state, i) && !i.IsTwoHanded)) state.Unequip(EquipSlot.MainHand);
            foreach (EquipSlot slot in All) Fill(state, slot, choice);
            return;
        }
        // The best sets have a plain weapon for some classes, one that they cannot wield, or one that came with Kunark.
        if (best && state.GetEquippedItem(EquipSlot.MainHand) is var held && (held == null || held.Id.StartsWith("fine_steel") || SourceOf(held)?.Era > era))
        {
            if (held != null && !held.Id.StartsWith("fine_steel")) state.Unequip(EquipSlot.MainHand);
            Fill(state, EquipSlot.MainHand, choice);
        }
        foreach (EquipSlot slot in Open) Fill(state, slot, choice);
    }

    /// <summary>Weapons that hurt a creature which feels nothing else. False when the open expansions have none for this character.</summary>
    internal static bool ArmAgainst(CharacterState state, CombatMob mob)
    {
        if (!ForClass.TryGetValue(state.Class, out var all)) return false;
        int era = state.Level > ClassicLevel ? Expansions.Open : Expansions.Classic;
        var bane = all.Where(s => s.Era <= era && s.Item.IsWeapon && s.Item.Bane.Amount > 0 && CombatEngine.IsBane(s.Item, mob) && state.NotFor(s.Item) == null).Select(s => s.Item)
            .OrderByDescending(i => (i.WeaponDamage + i.Bane.Amount) / (float)Math.Max(10, i.WeaponDelay)).ThenBy(i => i.Id).ToArray();
        // One for each hand, or else one for both.
        if ((bane.FirstOrDefault(i => Holds(state, i) && !i.IsTwoHanded) ?? bane.FirstOrDefault(i => i.Fits(EquipSlot.MainHand) && !i.IsTwoHanded) ?? bane.FirstOrDefault(i => i.Fits(EquipSlot.MainHand))) is not { } main) return false;
        if (main.IsTwoHanded) state.Unequip(EquipSlot.OffHand);
        if (!state.Equip(main.Id, EquipSlot.MainHand)) return false;
        if (!main.IsTwoHanded && bane.FirstOrDefault(i => !i.IsTwoHanded && state.CannotEquip(i, EquipSlot.OffHand) == null) is { } off) state.Equip(off.Id, EquipSlot.OffHand);
        return true;
    }

    /// <summary>Whether it is a weapon that this class fights with. A rogue stabs.</summary>
    private static bool Holds(CharacterState state, ItemDef item) => item.WeaponDamage > 0 && item.Fits(EquipSlot.MainHand)
        && (state.Class != ClassId.Rogue || SkillDatabase.CombatSkillForWeapon(item) == SkillDatabase.OneHandPiercing);

    private static void Fill(CharacterState state, EquipSlot slot, ItemDef[] choice)
    {
        ItemDef? worn = state.GetEquippedItem(slot);
        bool later = state.Level > ClassicLevel;
        // Only the quickest item counts.
        float quick = state.EquippedItems().Where(i => i != worn).Select(i => i.HastePct).DefaultIfEmpty().Max();
        var best = choice.Where(i => i.Fits(slot) && (slot != EquipSlot.OffHand || !i.IsTwoHanded) && (slot != EquipSlot.MainHand || Holds(state, i) && !(later && i.IsTwoHanded))
                && i.Id != state.GetEquippedItem(EquipSlot.MainHand)?.Id)
            .Select(i => (Item: i, Value: Value(state, i, slot, quick))).OrderByDescending(d => d.Value).ThenBy(d => d.Item.Id)
            .FirstOrDefault(d => state.CannotEquip(d.Item, slot) == null);
        if (best.Item != null && best.Value > (worn == null ? 0f : Value(state, worn, slot, quick))) state.Equip(best.Item.Id, slot);
    }

    /// <summary>A rough worth of an item for a class: what it lives on, then health, armor and resistance.</summary>
    /// <param name="quick">The haste of everything else that is worn.</param>
    private static float Value(CharacterState state, ItemDef item, EquipSlot slot, float quick)
    {
        float Stat(string code) => state.Scaled(item, item.Stat(code));
        bool melee = Fights(state.Class);
        float value = Stat("AC") * (melee ? 2f : 1f) + Stat("HP") + Stat("STA") * (melee ? 2f : 1f);
        if (state.ClassDef.ManaStat is { } mana) value += Stat("MANA") + Stat(mana == StatId.Wisdom ? "WIS" : "INT") * 4f;
        // The breath and spells of later bosses kill whoever resists nothing.
        if (state.Level > ClassicLevel) value += (Stat("SV_MAGIC") + Stat("SV_FIRE") + Stat("SV_COLD") + Stat("SV_POISON") + Stat("SV_DISEASE")) * .5f;
        for (int i = 0; i < ResistsForTest.Length; i++) value += Stat(ResistsForTest[i]) * (i == 0 ? 2f : .75f);
        if (!melee) return value;
        value += Stat("STR") * 2f + Stat("DEX") + Stat("AGI") + Math.Max(0f, item.HastePct - quick) * 4f;
        if (slot is EquipSlot.MainHand or EquipSlot.OffHand && item.IsWeapon) value += item.WeaponDamage * 200f / Math.Max(10, item.WeaponDelay);
        return value;
    }

    internal static bool Fights(ClassId cls) => cls is ClassId.Warrior or ClassId.Paladin or ClassId.ShadowKnight or ClassId.Ranger
        or ClassId.Monk or ClassId.Rogue or ClassId.Bard or ClassId.Beastlord;
}

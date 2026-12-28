using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Items;

/// <summary>
/// Which spells and songs a scroll holds, and how a character writes one into the spell book. docs/reference/skill-training.md.
/// </summary>
internal static class Scrolls
{
    private const string MadeId = "scroll:";
    private const int Picture = 504;

    private static readonly Lazy<(ILookup<string, AbilityDef> ByName, ILookup<int, AbilityDef> BySpell)> Written = new(() =>
    {
        var all = AbilityDatabase.All.Where(a => a.HasVendorScroll && a.Kind is AbilityKind.Spell or AbilityKind.Song).ToArray();
        return (all.ToLookup(a => MerchantStock.Plain(a.Name)), all.Where(a => a.Spell != null).ToLookup(a => a.Spell!.Id));
    });

    /// <summary>The abilities behind a scroll, one for each class that can use it. Empty for a spell that the game does not have.</summary>
    internal static IReadOnlyList<AbilityDef> Taught(ItemDef item)
    {
        if (MerchantStock.ScrollName(item.Name) is not { } name) return [];
        if (item.EqNumber != 0 && Training.SpellOn(item.EqNumber) is { } spell && Written.Value.BySpell[spell].Any()) return Written.Value.BySpell[spell].ToArray();
        return Written.Value.ByName[MerchantStock.Plain(name)].ToArray();
    }

    private static readonly Lazy<Dictionary<string, ItemDef>> ByAbility = new(() =>
    {
        var found = new Dictionary<string, ItemDef>(StringComparer.OrdinalIgnoreCase);
        // The scrolls that new characters start with cost nothing, so a sold one goes first.
        foreach (ItemDef item in ItemDatabase.All.Where(i => i.IsScroll).OrderBy(i => i.ValueCopper == 0).ThenBy(i => i.IsNoDrop))
            foreach (AbilityDef ability in Taught(item)) found.TryAdd(ability.Id, item);
        return found;
    });

    /// <summary>The scroll that teaches an ability. The few that EverQuest has no scroll for get one here.</summary>
    internal static ItemDef For(AbilityDef ability) => ByAbility.Value.TryGetValue(ability.Id, out ItemDef? item) ? item : Made(MadeId + ability.Id)!;

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, ItemDef?> MadeItems = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>A scroll that only this game has, by its id, or null for any other id.</summary>
    internal static ItemDef? Made(string id)
        => !id.StartsWith(MadeId, StringComparison.OrdinalIgnoreCase) ? null : MadeItems.GetOrAdd(id, _ =>
            AbilityDatabase.Get(id[MadeId.Length..]) is not { HasVendorScroll: true } ability ? null : new ItemDef
            {
                Id = MadeId + ability.Id, Name = (ability.IsSong ? "Song: " : "Spell: ") + ability.Name, Kind = ItemKind.Other, ItemType = "Scroll", EqIcon = Picture,
                ValueCopper = MerchantSpellCatalog.GetScrollPriceCopper(ability), StackLimit = 20, Weight = 1, IsMagic = true,
                IconGlyph = "IT", HasSourcedLook = true, WeaponSkill = "",
            });

    /// <summary>"Cleric 4, Paladin 9", or why nobody can use it.</summary>
    internal static string Readers(ItemDef item)
        => Taught(item) is { Count: > 0 } all ? string.Join(", ", all.OrderBy(a => a.Level).Select(a => $"{Content.ClassicZoneContentDatabase.ClassDisplayName(a.ClassName)} {a.Level}")) : "Not in the game yet";

    /// <summary>What this character would learn from the scroll, or null.</summary>
    internal static AbilityDef? LessonFor(CharacterState who, ItemDef item)
        => Taught(item).FirstOrDefault(a => a.ClassName == AbilityDatabase.NormalizeClass(who.Class.ToString()));

    /// <summary>Why the character cannot scribe the scroll now, or null.</summary>
    internal static string? WhyNot(CharacterState who, ItemDef item)
    {
        if (Taught(item).Count == 0) return "Nobody can read this scroll yet.";
        if (LessonFor(who, item) is not { } lesson) return $"Your class cannot use this. It is for: {Readers(item)}.";
        if (who.HasLearned(lesson.Id)) return $"You already know {lesson.Name}.";
        if (!lesson.IsOpen) return $"{lesson.Name} belongs to an expansion that is not open.";
        return who.Level < lesson.Level ? $"You need level {lesson.Level} to scribe {lesson.Name}." : null;
    }
}

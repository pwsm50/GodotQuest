using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Net;

namespace CampCheck.Game.Items;

/// <summary>
/// What a new character begins with: EverQuest's own first weapon of the class and a cloth shirt, and nothing else to wear.
/// The game gives it, and a server takes nobody new who has more. docs/reference/character-select.md.
/// </summary>
internal static class StartingGear
{
    // The three weapons that EverQuest gave to new characters. Nobody can sell or trade them.
    private const string Dagger = "dagger_9997", ShortSword = "short_sword_9998", Club = "club_9999", Shirt = "cloth_shirt";

    internal static string Weapon(ClassId cls) => cls switch
    {
        ClassId.Warrior or ClassId.Paladin or ClassId.Ranger or ClassId.ShadowKnight or ClassId.Bard => ShortSword,
        ClassId.Cleric or ClassId.Druid or ClassId.Shaman or ClassId.Monk => Club,
        _ => Dagger,
    };

    /// <summary>Takes off everything and puts on the starting gear.</summary>
    internal static void Dress(CharacterState state) => state.WearOnly([Shirt, Weapon(state.Class)]);

    /// <summary>Everything that a new character can own, and how many of each: what they wear, their first scrolls, their note and their meals.</summary>
    internal static Dictionary<string, int> Kit(CharacterDraft draft)
    {
        var kit = new Dictionary<string, int>();
        void Add(string? id, int count = 1) { if (id != null) kit[id] = kit.GetValueOrDefault(id) + count; }
        var fresh = new CharacterState(draft);
        Dress(fresh);
        foreach (string id in fresh.EquippedItemIds.Values) Add(id);
        foreach (int scroll in Training.StartingScrolls(draft.Class)) Add(DroppedItems.FindId(scroll));
        if (GameplaySession.NoteFor(draft) is { } note) Add(DroppedItems.FindId(note.Item));
        foreach (string id in GameplaySession.StartingFood) Add(id, GameplaySession.StartingMeals);
        return kit;
    }

    /// <summary>Whether a character has nothing but what a new one gets.</summary>
    internal static bool IsAll(SaveAudit.Reading save)
    {
        if (save.Coins != 0 || save.Learned != 0) return false;
        var kit = Kit(save.Save.Draft);
        return save.Things.All(t => t.Value <= kit.GetValueOrDefault(t.Key));
    }
}

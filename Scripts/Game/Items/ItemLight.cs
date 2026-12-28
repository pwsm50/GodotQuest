using CampCheck.Game.Characters;
using CampCheck.Player;

namespace CampCheck.Game.Items;

/// <summary>
/// The light of torches, lightstones and the like. The numbers of the kinds, their strengths and what counts as carried follow
/// EverQuest, as far as the EQEmu project worked it out (common/light_source.h). Only the strongest light somebody has shines.
/// </summary>
internal static class ItemLight
{
    internal enum Tone { Fire, White, Red, Blue }

    /// <param name="Strength">From 1, a candle, to 10, the Globe of Stars.</param>
    internal readonly record struct Kind(int Strength, Tone Tone);

    internal const int Most = 15;
    private static readonly Kind[] Kinds =
    [
        default,
        new(1, Tone.Fire),   // candle
        new(2, Tone.Fire),   // torch
        new(3, Tone.White),  // tiny glowing skull
        new(6, Tone.Fire),   // small lantern
        new(7, Tone.White),  // Stein of Moggok
        new(8, Tone.Fire),   // large lantern
        new(9, Tone.White),  // flameless lantern
        new(10, Tone.White), // Globe of Stars
        new(3, Tone.White),  // light globe
        new(7, Tone.White),  // lightstone
        new(9, Tone.White),  // greater lightstone
        new(4, Tone.Red),    // fire beetle eye
        new(5, Tone.Blue),   // coldlight
        new(4, Tone.Red),
        new(5, Tone.Blue),
    ];

    internal static Kind Of(int light) => light is > 0 and <= Most ? Kinds[light] : default;

    /// <summary>These also shine out of a bag slot. The others have to be worn.</summary>
    private static bool ShinesInPack(int light) => light is >= 9 and <= 13;

    /// <summary>The number of the strongest light somebody wears or carries, or 0. What lies inside a bag stays dark.</summary>
    internal static int Of(CharacterState person)
    {
        int best = 0;
        void Try(ItemDef? item, bool worn)
        {
            if (item is not { Light: > 0 } || !worn && !ShinesInPack(item.Light) || Of(item.Light).Strength <= Of(best).Strength) return;
            best = item.Light;
        }
        foreach (var slot in person.EquippedItemIds.Keys)
            // A torch in the hand has the light of its flame, see HeldFlame.
            if (slot != EquipSlot.Ammo && person.GetEquippedItem(slot) is { } item
                && !(slot is EquipSlot.MainHand or EquipSlot.OffHand && EqWeaponModels.Torch.Equals(item.WeaponVisual?.EqModelCode, StringComparison.OrdinalIgnoreCase))) Try(item, true);
        foreach (var item in person.Inventory.Root.Slots) if (item != null) Try(ItemDatabase.Get(item.Id), false);
        return best;
    }
}

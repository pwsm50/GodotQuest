using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Player;

/// <summary>What somebody else wears and holds, as far as it shows. Short enough to be sent to other players.</summary>
/// <param name="Items">The ids of the items, one for each of <see cref="Shown"/>, with a bar in between.</param>
internal sealed record WornGear(string Items, byte Face)
{
    internal const int MostLetters = 1000;

    private static readonly EquipSlot[] Shown =
        [EquipSlot.Head, EquipSlot.Chest, EquipSlot.Arms, EquipSlot.Wrist1, EquipSlot.Wrist2, EquipSlot.Hands, EquipSlot.Legs, EquipSlot.Feet, EquipSlot.MainHand, EquipSlot.OffHand];

    internal static WornGear Of(CharacterState person)
        => new(string.Join('|', Shown.Select(s => person.EquippedItemIds.GetValueOrDefault(s, ""))), (byte)person.FaceIndex);

    internal ItemDef? At(EquipSlot slot)
        => Array.IndexOf(Shown, slot) is >= 0 and var i && Items.Split('|') is var ids && i < ids.Length && ids[i] != "" ? ItemDatabase.Get(ids[i]) : null;
}

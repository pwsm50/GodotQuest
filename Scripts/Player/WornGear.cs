using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Player;

/// <summary>What somebody else wears and holds, as far as it shows. A hidden helmet is left out, so others never hear of it. Short enough to be sent to other players.</summary>
/// <param name="Items">The ids of the items, one for each of <see cref="Shown"/>, with a bar in between.</param>
internal sealed record WornGear(string Items, byte Face)
{
    internal const int MostLetters = 1000;

    private static readonly EquipSlot[] Shown =
        [EquipSlot.Head, EquipSlot.Chest, EquipSlot.Arms, EquipSlot.Wrist1, EquipSlot.Wrist2, EquipSlot.Hands, EquipSlot.Legs, EquipSlot.Feet, EquipSlot.MainHand, EquipSlot.OffHand];

    internal static WornGear Of(CharacterState person) => Of(s => person.ShownItem(s)?.Id ?? "", person.FaceIndex);

    /// <summary>What still lies on a player's corpse.</summary>
    internal static WornGear Of(PlayerCorpse corpse) => Of(s => corpse.HidesHelmet && s == EquipSlot.Head ? "" : corpse.Gear.GetValueOrDefault(s)?.Id ?? "", corpse.Face);

    private static WornGear Of(Func<EquipSlot, string> at, int face) => new(string.Join('|', Shown.Select(at)), (byte)face);

    internal ItemDef? At(EquipSlot slot)
        => Array.IndexOf(Shown, slot) is >= 0 and var i && Items.Split('|') is var ids && i < ids.Length && ids[i] != "" ? ItemDatabase.Get(ids[i]) : null;
}

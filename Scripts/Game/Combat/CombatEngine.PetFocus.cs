using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>An item that makes pets stronger. Its wearer has to have it on when the pet is called. The numbers and their order
/// are those of the TAKP server, where they belong to the item and not to a focus spell. docs/reference/pets.md</summary>
/// <param name="Classes">Whose pets it strengthens.</param>
/// <param name="Element">The only sort of elemental that it is for, or empty for every pet.</param>
/// <param name="Special">The one pet whose hardest blow gains <paramref name="SpecialMax"/> instead.</param>
internal sealed record PetFocus(int Item, ClassId[] Classes, string Element, int From, int To, int Level, int Min, int Max, int HpPercent, int Armor, int Attack,
    int NeedsLevel = 1, string Special = "", int SpecialMax = 0)
{
    private const ClassId Mage = ClassId.Magician, Necro = ClassId.Necromancer, Beast = ClassId.Beastlord;

    /// <summary>The first that fits counts. The others add nothing.</summary>
    internal static readonly IReadOnlyList<PetFocus> All =
    [
        // Symbol of Ancient Summoning gives each class other blows.
        new(20508, [Mage], "", 40, 60, 1, 4, 11, 30, 30, 25, 65),
        new(20508, [Necro], "", 40, 60, 1, 2, 8, 30, 30, 25, 65),
        new(20508, [Beast], "", 40, 60, 1, 1, 9, 30, 30, 25, 65),
        // Gloves of Dark Summoning
        new(28144, [Mage, Necro], "", 40, 60, 1, 1, 3, 15, 20, 20, 60, "SumMageMultiElement", 4),
        // Encyclopedia Necrotheurgia
        new(11571, [Necro], "", 40, 48, 1, 0, 2, 6, 5, 5, 1, "skel_pet_47_", 4),
        // The four staffs of Elemental Mastery
        new(11569, [Mage], "Water", 40, 48, 1, 0, 2, 6, 5, 5),
        new(11567, [Mage], "Earth", 40, 48, 1, 0, 2, 6, 5, 5),
        new(11566, [Mage], "Fire", 40, 48, 1, 0, 2, 6, 5, 5),
        new(11568, [Mage], "Air", 40, 48, 1, 0, 2, 6, 5, 5),
        // Broom of Trilon, Shovel of Ponz, Torch of Alna, Stein of Ulissa
        new(6360, [Mage], "Air", 4, 41, 0, 0, 0, 20, 0, 7),
        new(6361, [Mage], "Earth", 4, 41, 0, 0, 0, 0, 0, 10),
        new(6362, [Mage], "Fire", 4, 41, 0, 0, 0, 25, 0, 5),
        new(6363, [Mage], "Water", 4, 41, 0, 0, 0, 10, 0, 8),
    ];

    internal bool Fits(CharacterState who, string type, int level)
        => Classes.Contains(who.Class) && who.Level >= NeedsLevel && level >= From && level <= To && (Element == "" || type.StartsWith("Sum" + Element, StringComparison.Ordinal));

    internal int MaxFor(string type) => Special != "" && type == Special ? SpecialMax : Max;

    /// <summary>What the item card says, or null for an item that does nothing for pets.</summary>
    internal static (string What, string Detail)? About(int item)
    {
        var all = All.Where(f => f.Item == item).ToList();
        if (all.Count == 0) return null;
        PetFocus one = all[0];
        var gains = new List<string>();
        if (one.Level > 0) gains.Add($"{one.Level} level");
        if (one.HpPercent > 0) gains.Add($"{one.HpPercent}% health");
        if (one.Armor > 0) gains.Add($"{one.Armor} armor");
        gains.Add($"{one.Attack} attack");
        var (least, most) = (all.Min(f => f.Max), all.Max(f => f.Max));
        if (most > 0) gains.Add($"{(least == most ? $"{most}" : $"{least} to {most}")} damage");
        string pets = one.Element == "" ? "Pets" : $"{one.Element} pets";
        return ($"Pet focus: {pets} of level {one.From} to {one.To}", $"Adds {string.Join(", ", gains)} to a pet you summon while you wear it{(one.NeedsLevel > 1 ? $", from your level {one.NeedsLevel}" : "")}.");
    }
}

public sealed partial class CombatEngine
{
    /// <summary>The worn item that strengthens this new pet. Taking it off later changes nothing for the pet.</summary>
    private (PetFocus Focus, ItemDef Item)? FocusForPet(string type, int level)
    {
        var worn = Enum.GetValues<EquipSlot>().Select(_player.GetEquippedItem).OfType<ItemDef>().Where(i => i.EqNumber > 0).ToList();
        foreach (PetFocus focus in PetFocus.All)
            if (focus.Fits(_player, type, level) && worn.Find(i => i.EqNumber == focus.Item) is { } item) return (focus, item);
        return null;
    }

    private void Strengthen(PetState pet, string type)
    {
        if (FocusForPet(type, pet.Level) is not var (focus, item)) return;
        pet.Level += focus.Level;
        pet.MaxHp += pet.MaxHp * focus.HpPercent / 100;
        pet.Hp = pet.MaxHp;
        pet.DamageMin += focus.Min;
        pet.DamageMax += focus.MaxFor(type);
        (pet.FocusArmor, pet.FocusAttack) = (focus.Armor, focus.Attack);
        Message?.Invoke($"Your {item.Name} begins to glow.");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Items;

/// <summary>
/// Builds the class x 3 debug gear sets (Starter, Medium, BestInSlot) and the classic
/// planar class armor families used by the best-in-slot sets.
/// </summary>
internal static class GearSets
{
    internal static readonly string[] ClassNames =
    {
        "WARRIOR", "CLERIC", "PALADIN", "RANGER", "SHADOWKNIGHT", "DRUID", "MONK",
        "BARD", "ROGUE", "SHAMAN", "NECROMANCER", "WIZARD", "MAGICIAN", "ENCHANTER", "BEASTLORD",
    };

    private static readonly (string ClassName, string Prefix, string Material, string Texture, string Tint, int ChestAc, (string, int)[] Stats)[] PlanarData =
    {
        ("WARRIOR", "Indicolite", "plate", "plate05", "#2F55A8", 30, new[] { ("STR", 4), ("STA", 4), ("AGI", 2), ("DEX", 2), ("HP", 12) }),
        ("CLERIC", "Ethereal Mist", "plate", "plate06", "#D9E6F2", 24, new[] { ("WIS", 4), ("STA", 3), ("HP", 10), ("MANA", 10) }),
        ("PALADIN", "Valorium", "plate", "plate07", "#D8B45A", 28, new[] { ("STR", 3), ("STA", 3), ("WIS", 3), ("HP", 10), ("MANA", 6) }),
        ("RANGER", "Thorny Vine", "chain", "chain05", "#4F7A3A", 24, new[] { ("STR", 3), ("STA", 3), ("AGI", 3), ("DEX", 2), ("HP", 8) }),
        ("SHADOWKNIGHT", "Umbral Platemail", "plate", "plate08", "#3A3348", 28, new[] { ("STR", 3), ("STA", 3), ("INT", 3), ("HP", 10), ("MANA", 6) }),
        ("DRUID", "Vermiculated", "leather", "leather05", "#6E7F3C", 18, new[] { ("WIS", 4), ("STA", 3), ("HP", 8), ("MANA", 12) }),
        ("MONK", "Shiverback-Hide", "leather", "leather06", "#8A7F72", 18, new[] { ("STR", 4), ("STA", 3), ("AGI", 4), ("DEX", 3), ("HP", 12) }),
        ("BARD", "Imbrued", "chain", "chain06", "#7A2E38", 24, new[] { ("STR", 3), ("STA", 3), ("AGI", 3), ("DEX", 3), ("HP", 8), ("MANA", 8) }),
        ("ROGUE", "Woven Shadow", "leather", "leather07", "#3A3344", 20, new[] { ("STR", 3), ("STA", 3), ("AGI", 4), ("DEX", 4), ("HP", 10) }),
        ("SHAMAN", "Rune Etched", "chain", "chain07", "#5E7D82", 22, new[] { ("WIS", 4), ("STA", 3), ("HP", 8), ("MANA", 10) }),
        ("NECROMANCER", "Blighted", "cloth", "cloth05", "#4E3B55", 14, new[] { ("INT", 4), ("STA", 2), ("HP", 6), ("MANA", 14) }),
        ("WIZARD", "Carmine", "cloth", "cloth06", "#A8232E", 14, new[] { ("INT", 4), ("STA", 2), ("HP", 6), ("MANA", 14) }),
        ("MAGICIAN", "Apothic", "cloth", "cloth07", "#6B5A8A", 14, new[] { ("INT", 4), ("STA", 2), ("HP", 6), ("MANA", 14) }),
        ("ENCHANTER", "Insidious", "cloth", "cloth08", "#3F7A6E", 14, new[] { ("INT", 4), ("STA", 2), ("CHA", 4), ("HP", 6), ("MANA", 14) }),
        ("BEASTLORD", "Khati Sha", "leather", "leather07", "#8A6B45", 20, new[] { ("STR", 3), ("STA", 3), ("DEX", 3), ("WIS", 3), ("HP", 8), ("MANA", 8) }),
    };

    private static readonly Dictionary<EquipSlot, double> PlanarAcWeight = new()
    {
        [EquipSlot.Head] = 0.45,
        [EquipSlot.Chest] = 1.00,
        [EquipSlot.Arms] = 0.50,
        [EquipSlot.Legs] = 0.65,
        [EquipSlot.Hands] = 0.50,
        [EquipSlot.Feet] = 0.45,
        [EquipSlot.Wrist1] = 0.42,
        [EquipSlot.Waist] = 0.42,
    };

    private static readonly Dictionary<EquipSlot, double> PlanarStatWeight = new()
    {
        [EquipSlot.Head] = 1.0,
        [EquipSlot.Chest] = 3.0,
        [EquipSlot.Arms] = 1.0,
        [EquipSlot.Legs] = 2.0,
        [EquipSlot.Hands] = 1.0,
        [EquipSlot.Feet] = 1.0,
        [EquipSlot.Wrist1] = 1.0,
        [EquipSlot.Waist] = 1.0,
    };

    internal static string SetKey(string className, GearTier tier)
        => $"{ItemDatabase.NormalizeClassName(className)}|{tier}";

    internal static void AddPieces(List<ItemDef> items)
    {
        AddPlanarArmor(items);
        ClassicItems.AddPairedMirrors(items);
    }

    /// <summary>Builds the sets. Every item must be in the list, because sets also use dropped items.</summary>
    internal static Dictionary<string, IReadOnlyList<string>> Build(List<ItemDef> items)
    {
        var result = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        var byId = new Dictionary<string, ItemDef>(StringComparer.OrdinalIgnoreCase);
        foreach (ItemDef item in items)
            if (!byId.ContainsKey(item.Id)) byId[item.Id] = item;

        foreach (string className in ClassNames)
        {
            foreach (GearTier tier in Enum.GetValues<GearTier>())
            {
                IReadOnlyList<string> ids = BuildSet(className, tier);
                foreach (string id in ids)
                {
                    if (!byId.ContainsKey(id))
                        throw new InvalidOperationException($"Gear set {className}/{tier} references missing item '{id}'.");
                }
                result[SetKey(className, tier)] = ids;
            }
        }
        return result;
    }

    private static void AddPlanarArmor(List<ItemDef> items)
    {
        foreach (var data in PlanarData)
        {
            string classKey = data.ClassName.ToLowerInvariant();
            bool cloth = data.Material == "cloth";
            bool leather = data.Material == "leather";
            var names = new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = cloth ? $"{data.Prefix} Cap" : $"{data.Prefix} Helm",
                [EquipSlot.Chest] = cloth ? $"{data.Prefix} Robe" : leather ? $"{data.Prefix} Tunic" : $"{data.Prefix} Breastplate",
                [EquipSlot.Arms] = cloth || leather ? $"{data.Prefix} Sleeves" : $"{data.Prefix} Vambraces",
                [EquipSlot.Legs] = cloth ? $"{data.Prefix} Pantaloons" : leather ? $"{data.Prefix} Leggings" : $"{data.Prefix} Greaves",
                [EquipSlot.Hands] = cloth || leather ? $"{data.Prefix} Gloves" : $"{data.Prefix} Gauntlets",
                [EquipSlot.Feet] = cloth ? $"{data.Prefix} Slippers" : $"{data.Prefix} Boots",
                [EquipSlot.Wrist1] = cloth || leather ? $"{data.Prefix} Wristband" : $"{data.Prefix} Bracer",
                [EquipSlot.Waist] = cloth ? $"{data.Prefix} Sash" : leather ? $"{data.Prefix} Belt" : $"{data.Prefix} Girdle",
            };

            foreach (EquipSlot slot in ClassicItems.FamilySlots)
            {
                double acWeight = PlanarAcWeight[slot];
                int ac = Math.Max(1, (int)MathF.Round(data.ChestAc * (float)acWeight));
                double statWeight = PlanarStatWeight[slot];
                var extra = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach ((string statKey, int value) in data.Stats)
                    extra[statKey] = Math.Max(1, (int)MathF.Round(value * (float)statWeight));
                string id = $"planar_{classKey}_{ClassicItems.ArmorSlotKey[slot]}";
                ClassicItems.Armor(items, id, names[slot], slot, ac, data.Material, data.Texture, data.Tint, 46,
                    SlotGlyph(slot), 0, data.ClassName, extra, 0, 0,
                    $"{data.Prefix} {data.ClassName.ToLowerInvariant()} planar armor piece (classic Plane of Hate/Fear/Sky set).");
            }
        }
    }

    private static string SlotGlyph(EquipSlot slot) => slot switch
    {
        EquipSlot.Head => "HD",
        EquipSlot.Chest => "CH",
        EquipSlot.Arms => "AR",
        EquipSlot.Legs => "LG",
        EquipSlot.Hands => "HA",
        EquipSlot.Feet => "FT",
        EquipSlot.Wrist1 or EquipSlot.Wrist2 => "WR",
        EquipSlot.Waist => "WA",
        _ => "IT",
    };

    private static IReadOnlyList<string> BuildSet(string className, GearTier tier)
    {
        string cls = ItemDatabase.NormalizeClassName(className);
        bool caster = cls is "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER";
        bool priestCaster = cls is "CLERIC" or "DRUID" or "SHAMAN";

        var map = new Dictionary<EquipSlot, string>();

        if (tier == GearTier.Starter)
        {
            string family = caster ? "rawsilk" : "leather";
            foreach (EquipSlot slot in ClassicItems.FamilySlots)
                map[slot] = FamilyId(family, slot);
            map[EquipSlot.Wrist2] = FamilyId(family, EquipSlot.Wrist2);
            map[EquipSlot.Ear1] = "bone_earring";
            map[EquipSlot.Ear2] = "bone_earring_2";
            map[EquipSlot.Neck] = "copper_collar";
            map[EquipSlot.Face] = "linen_mask";
            map[EquipSlot.Finger1] = "copper_ring";
            map[EquipSlot.Finger2] = "copper_ring_2";
            map[EquipSlot.MainHand] = StarterWeapon(cls);
        }
        else if (tier == GearTier.Medium)
        {
            string family = MediumFamily(cls);
            foreach (EquipSlot slot in ClassicItems.FamilySlots)
                map[slot] = FamilyId(family, slot);
            map[EquipSlot.Wrist2] = FamilyId(family, EquipSlot.Wrist2);
            string ear = caster || priestCaster ? "golden_amber_earring" : "sapphire_electrum_earring";
            map[EquipSlot.Ear1] = ear;
            map[EquipSlot.Ear2] = ear + "_2";
            map[EquipSlot.Neck] = "golden_black_pearl_choker";
            map[EquipSlot.Face] = caster || cls == "DRUID" ? "turquoise_eyepatch" : "dented_brass_mask";
            map[EquipSlot.Finger1] = "jagged_band";
            map[EquipSlot.Finger2] = "jagged_band_2";
            map[EquipSlot.MainHand] = MediumWeapon(cls);
        }
        else
        {
            foreach (EquipSlot slot in ClassicItems.FamilySlots)
                map[slot] = $"planar_{cls.ToLowerInvariant()}_{ClassicItems.ArmorSlotKey[slot]}";
            map[EquipSlot.Wrist2] = $"planar_{cls.ToLowerInvariant()}_wrist_2";
            map[EquipSlot.Ear1] = "black_sapphire_electrum_earring";
            map[EquipSlot.Ear2] = "black_sapphire_electrum_earring_2";
            map[EquipSlot.Neck] = caster || priestCaster ? "glowing_bone_collar" : "amulet_of_the_sphinx_eye";
            map[EquipSlot.Face] = caster || priestCaster ? "tobrins_mystical_eyepatch" : "polished_mithril_mask";
            map[EquipSlot.Finger1] = "platinum_fire_wedding_ring";
            map[EquipSlot.Finger2] = "djarns_amethyst_ring_2";
            map[EquipSlot.MainHand] = BestInSlotWeapon(cls);
        }

        // Emit in EquipSlot enum order so index == slot value.
        EquipSlot[] order =
        {
            EquipSlot.Head, EquipSlot.Neck, EquipSlot.Ear1, EquipSlot.Ear2, EquipSlot.Face, EquipSlot.Chest,
            EquipSlot.Arms, EquipSlot.Wrist1, EquipSlot.Wrist2, EquipSlot.Hands, EquipSlot.Finger1, EquipSlot.Finger2,
            EquipSlot.Waist, EquipSlot.Legs, EquipSlot.Feet, EquipSlot.MainHand,
        };
        return order.Select(slot => map.TryGetValue(slot, out string? id)
            ? id
            : throw new InvalidOperationException($"Gear set {cls}/{tier} has no item for {slot}.")).ToList();
    }

    private static string FamilyId(string familyKey, EquipSlot slot)
    {
        if (slot == EquipSlot.Wrist2) return ClassicItems.FamilyPieceId(familyKey, EquipSlot.Wrist1) + "_2";
        return ClassicItems.FamilyPieceId(familyKey, slot);
    }

    private static string MediumFamily(string cls) => cls switch
    {
        "WARRIOR" or "CLERIC" or "PALADIN" or "SHADOWKNIGHT" => "bronze",
        "RANGER" => "scale",
        "BARD" => "chainmail",
        "MONK" or "ROGUE" or "DRUID" or "SHAMAN" => "studded",
        "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => "silk",
        _ => "studded",
    };

    private static string StarterWeapon(string cls) => cls switch
    {
        "WARRIOR" or "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "BARD" => "rusty_long_sword",
        "CLERIC" or "DRUID" or "SHAMAN" => "rusty_mace",
        "MONK" or "BEASTLORD" => "hand_wraps",
        "ROGUE" => "rusty_dagger",
        "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => "rusty_quarterstaff",
        _ => "rusty_short_sword",
    };

    private static string MediumWeapon(string cls) => cls switch
    {
        "WARRIOR" or "PALADIN" or "RANGER" or "SHADOWKNIGHT" or "BARD" => "fine_steel_long_sword",
        "CLERIC" => "fine_steel_mace",
        "DRUID" => "fine_steel_scimitar",
        "MONK" or "BEASTLORD" => "fighting_batons",
        "ROGUE" => "fine_steel_rapier",
        "SHAMAN" => "fine_steel_warhammer",
        "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => "fine_steel_great_staff",
        _ => "fine_steel_long_sword",
    };

    private static string BestInSlotWeapon(string cls) => cls switch
    {
        "WARRIOR" => "dagas",
        "CLERIC" => "theurgists_star",
        "PALADIN" => "aldryn_blade_of_the_ocean",
        "RANGER" => "lamentation",
        "SHADOWKNIGHT" => "bloodmoon",
        "DRUID" => "fine_steel_scimitar",
        "MONK" or "BEASTLORD" => "wus_fist_of_mastery",
        "BARD" => "lamentation",
        "ROGUE" => "fanged_skull_stiletto",
        "SHAMAN" => "fine_steel_warhammer",
        "NECROMANCER" or "WIZARD" or "MAGICIAN" or "ENCHANTER" => "fine_steel_great_staff",
        _ => "lamentation",
    };
}

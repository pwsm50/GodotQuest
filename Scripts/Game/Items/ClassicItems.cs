using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Items;

/// <summary>
/// Curated classic-era EverQuest (1999-2001, pre-Luclin) item facts and classic armor families.
/// Values follow public classic references (Project 1999 wiki, EQEmu/PEQ item data) where known;
/// normal armor families use slot-appropriate AC and small stat bonuses for the Godot port.
/// </summary>
internal static class ClassicItems
{
    internal static readonly Dictionary<EquipSlot, string> ArmorSlotKey = new()
    {
        [EquipSlot.Head] = "head",
        [EquipSlot.Chest] = "chest",
        [EquipSlot.Arms] = "arms",
        [EquipSlot.Legs] = "legs",
        [EquipSlot.Hands] = "hands",
        [EquipSlot.Feet] = "feet",
        [EquipSlot.Wrist1] = "wrist",
        [EquipSlot.Waist] = "waist",
    };

    internal static readonly EquipSlot[] FamilySlots = { EquipSlot.Head, EquipSlot.Chest, EquipSlot.Arms, EquipSlot.Legs, EquipSlot.Hands, EquipSlot.Feet, EquipSlot.Wrist1, EquipSlot.Waist };

    private static readonly Dictionary<EquipSlot, double> AcWeight = new()
    {
        [EquipSlot.Head] = 0.40,
        [EquipSlot.Chest] = 1.00,
        [EquipSlot.Arms] = 0.45,
        [EquipSlot.Legs] = 0.60,
        [EquipSlot.Hands] = 0.45,
        [EquipSlot.Feet] = 0.45,
        [EquipSlot.Wrist1] = 0.38,
        [EquipSlot.Waist] = 0.38,
    };

    private static readonly Dictionary<EquipSlot, double> StatWeight = new()
    {
        [EquipSlot.Head] = 1.0,
        [EquipSlot.Chest] = 2.0,
        [EquipSlot.Arms] = 1.0,
        [EquipSlot.Legs] = 2.0,
        [EquipSlot.Hands] = 1.0,
        [EquipSlot.Feet] = 1.0,
        [EquipSlot.Wrist1] = 1.0,
        [EquipSlot.Waist] = 1.0,
    };

    internal sealed class ArmorFamily
    {
        public string Key = "";
        public string Material = "cloth";
        public string Texture = "cloth01";
        public string Tint = "#B8A88A";
        public string Glyph = "A";
        public int LevelReq = 1;
        public int ValueCopper = 10;
        public string Allowed = "";
        public int ChestAc = 5;
        public Dictionary<EquipSlot, int>? AcOverride;
        public (string Key, int Value)[] PerPiece = Array.Empty<(string, int)>();
        public Dictionary<EquipSlot, string> Names = new();
        public string Description = "";
    }

    internal static void AddAll(List<ItemDef> items)
    {
        AddArmorFamilies(items);
        AddAccessories(items);
        AddWeapons(items);

        AddPairedMirrors(items);
    }

    internal static string FamilyPieceId(string familyKey, EquipSlot slot)
    {
        if (!ArmorSlotKey.TryGetValue(slot, out string? key))
            throw new ArgumentException($"{slot} is not an armor-family slot.", nameof(slot));
        return $"{familyKey}_{key}";
    }

    private static Dictionary<string, int> Stats(params (string Key, int Value)[] pairs)
    {
        var d = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach ((string key, int value) in pairs)
            if (value != 0) d[key] = d.TryGetValue(key, out int old) ? old + value : value;
        return d;
    }

    private static List<string> ClassList(string spaceSeparated)
    {
        var list = new List<string>();
        if (string.IsNullOrWhiteSpace(spaceSeparated)) return list;
        foreach (string token in spaceSeparated.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            list.Add(ItemDatabase.NormalizeClassName(token));
        return list;
    }

    private static string GlyphForSlot(EquipSlot slot) => slot switch
    {
        EquipSlot.Head => "HD",
        EquipSlot.Chest => "CH",
        EquipSlot.Arms => "AR",
        EquipSlot.Legs => "LG",
        EquipSlot.Hands => "HA",
        EquipSlot.Feet => "FT",
        EquipSlot.Wrist1 or EquipSlot.Wrist2 => "WR",
        EquipSlot.Waist => "WA",
        EquipSlot.Neck => "NK",
        EquipSlot.Face => "FA",
        EquipSlot.Ear1 or EquipSlot.Ear2 => "ER",
        EquipSlot.Finger1 or EquipSlot.Finger2 => "RG",
        EquipSlot.MainHand => "WH",
        _ => "IT",
    };

    private static ItemDef Add(List<ItemDef> items, ItemDef item)
    {
        ItemDef? existing = items.FirstOrDefault(i => i.Id.Equals(item.Id, StringComparison.OrdinalIgnoreCase));
        if (existing != null) return existing;
        items.Add(item);
        return item;
    }

    internal static ItemDef Armor(List<ItemDef> items, string id, string name, EquipSlot slot, int ac, string material,
        string texture, string tint, int levelReq, string glyph, int valueCopper, string allowedClasses = "",
        Dictionary<string, int>? extra = null, int runSpeedPct = 0, int hastePct = 0, string description = "")
    {
        var stats = Stats(("AC", ac));
        if (extra != null)
        {
            foreach (var kv in extra)
                stats[kv.Key] = stats.TryGetValue(kv.Key, out int old) ? old + kv.Value : kv.Value;
        }
        bool accessory = slot is EquipSlot.Neck or EquipSlot.Face or EquipSlot.Ear1 or EquipSlot.Ear2
            or EquipSlot.Finger1 or EquipSlot.Finger2 or EquipSlot.Wrist1 or EquipSlot.Wrist2 && material is "metal" or "gem";
        return Add(items, new ItemDef
        {
            Id = id,
            Name = name,
            Slot = slot,
            ItemType = slot == EquipSlot.Neck || slot == EquipSlot.Face || slot == EquipSlot.Ear1 || slot == EquipSlot.Ear2 ||
                        slot == EquipSlot.Finger1 || slot == EquipSlot.Finger2 || slot == EquipSlot.Wrist1 || slot == EquipSlot.Wrist2 && material is "metal" or "gem"
                ? "Jewelry" : "Armor",
            Kind = accessory ? ItemKind.Jewelry : ItemKind.Armor,
            LevelRequirement = levelReq,
            Stats = stats,
            RunSpeedPct = runSpeedPct,
            HastePct = hastePct,
            ArmorVisual = new ArmorVisualDef { TextureKey = texture, TintHex = tint, Material = material },
            IconGlyph = glyph,
            IconColorHex = tint,
            ValueCopper = valueCopper,
            Description = description,
            AllowedClasses = ClassList(allowedClasses),
            ClassicEra = true,
        });
    }

    internal static ItemDef Weapon(List<ItemDef> items, string id, string name, string skill, int damage, int delay,
        int levelReq, string allowedClasses, string modelKey, string eqModelCode, string style, float lengthMeters,
        float gripOffset, string tintHex, bool twoHanded, string glyph, int valueCopper,
        Dictionary<string, int>? extra = null, int hastePct = 0, int runSpeedPct = 0, bool ranged = false,
        string description = "", bool classicEra = true)
    {
        var stats = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (extra != null)
            foreach (var kv in extra) stats[kv.Key] = kv.Value;
        return Add(items, new ItemDef
        {
            Id = id,
            Name = name,
            Slot = ranged ? EquipSlot.Range : EquipSlot.MainHand,
            OtherSlots = ranged || twoHanded ? Array.Empty<EquipSlot>() : new[] { EquipSlot.OffHand },
            ItemType = ranged ? "Bow" : twoHanded ? "2H Weapon" : "1H Weapon",
            Kind = ItemKind.Weapon,
            LevelRequirement = levelReq,
            Stats = stats,
            RunSpeedPct = runSpeedPct,
            HastePct = hastePct,
            WeaponDamage = damage,
            // An ordinary bow. Real items bring their own reach.
            Range = ranged ? 100 : 0,
            WeaponDelay = delay,
            WeaponSkill = skill,
            WeaponVisual = new WeaponVisualDef
            {
                ModelKey = modelKey,
                EqModelCode = eqModelCode,
                LengthMeters = lengthMeters,
                GripOffset = gripOffset,
                TintHex = tintHex,
                IsTwoHanded = twoHanded,
                IsRanged = ranged,
                Style = style,
            },
            IconGlyph = glyph,
            IconColorHex = tintHex,
            ValueCopper = valueCopper,
            Description = description,
            AllowedClasses = ClassList(allowedClasses),
            ClassicEra = classicEra,
        });
    }

    private static ArmorFamily MakeFamily(string key, string material, string texture, string tint, string glyph,
        int levelReq, int chestAc, string allowed, int valueCopper, (string Key, int Value)[] perPiece,
        Dictionary<EquipSlot, string> names, string description, Dictionary<EquipSlot, int>? acOverride = null)
    {
        return new ArmorFamily
        {
            Key = key,
            Material = material,
            Texture = texture,
            Tint = tint,
            Glyph = glyph,
            LevelReq = levelReq,
            ValueCopper = valueCopper,
            Allowed = allowed,
            ChestAc = chestAc,
            AcOverride = acOverride,
            PerPiece = perPiece,
            Names = names,
            Description = description,
        };
    }

    private static void AddFamily(List<ItemDef> items, ArmorFamily f)
    {
        foreach (EquipSlot slot in FamilySlots)
        {
            if (!f.Names.TryGetValue(slot, out string? name) || string.IsNullOrWhiteSpace(name))
                name = $"{Capitalize(f.Key)} {slot}";
            int ac;
            if (f.AcOverride != null && f.AcOverride.TryGetValue(slot, out int overridden)) ac = overridden;
            else ac = Math.Max(f.Material == "cloth" ? 1 : 1, (int)MathF.Round(f.ChestAc * (float)AcWeight[slot]));
            double weight = StatWeight[slot];
            var extra = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach ((string statKey, int perPieceValue) in f.PerPiece)
                extra[statKey] = Math.Max(1, (int)MathF.Round(perPieceValue * (float)weight));
            int vendorValue = Math.Max(1, (int)(f.ValueCopper * (slot == EquipSlot.Chest ? 2.0 : 1.0)));
            Armor(items, FamilyPieceId(f.Key, slot), name, slot, ac, f.Material, f.Texture, f.Tint, f.LevelReq,
                GlyphForSlot(slot), vendorValue, f.Allowed, extra, 0, 0, f.Description);
        }
    }

    private static string Capitalize(string key)
    {
        if (string.IsNullOrEmpty(key)) return key;
        return char.ToUpperInvariant(key[0]) + key.Substring(1).Replace('_', ' ');
    }

    private static Dictionary<string, ArmorFamily> AddArmorFamilies(List<ItemDef> items)
    {
        var families = new Dictionary<string, ArmorFamily>(StringComparer.OrdinalIgnoreCase);

        void F(ArmorFamily f)
        {
            families[f.Key] = f;
            AddFamily(items, f);
        }

        F(MakeFamily("cloth", "cloth", "cloth01", "#B8A88A", "CL", 1, 5, "", 8,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Cloth Cap",
                [EquipSlot.Chest] = "Cloth Tunic",
                [EquipSlot.Arms] = "Cloth Sleeves",
                [EquipSlot.Legs] = "Cloth Pants",
                [EquipSlot.Hands] = "Cloth Gloves",
                [EquipSlot.Feet] = "Cloth Sandals",
                [EquipSlot.Wrist1] = "Cloth Wristband",
                [EquipSlot.Waist] = "Cloth Cord",
            }, "Classic cloth armor set piece (13-piece set is 24 AC)."));

        F(MakeFamily("leather", "leather", "leather01", "#7A5230", "LE", 5, 9,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID MONK BARD ROGUE SHAMAN", 15,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Leather Cap",
                [EquipSlot.Chest] = "Leather Tunic",
                [EquipSlot.Arms] = "Leather Sleeves",
                [EquipSlot.Legs] = "Leather Leggings",
                [EquipSlot.Hands] = "Leather Gloves",
                [EquipSlot.Feet] = "Leather Boots",
                [EquipSlot.Wrist1] = "Leather Wristband",
                [EquipSlot.Waist] = "Leather Belt",
            }, "Basic classic leather armor piece."));

        F(MakeFamily("rawsilk", "cloth", "silk01", "#D8D0BC", "RS", 5, 6,
            "CLERIC PALADIN SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER", 30,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Raw Silk Cap",
                [EquipSlot.Chest] = "Raw Silk Tunic",
                [EquipSlot.Arms] = "Raw Silk Sleeves",
                [EquipSlot.Legs] = "Raw Silk Pants",
                [EquipSlot.Hands] = "Raw Silk Gloves",
                [EquipSlot.Feet] = "Raw Silk Slippers",
                [EquipSlot.Wrist1] = "Raw Silk Wristband",
                [EquipSlot.Waist] = "Raw Silk Sash",
            }, "Classic raw silk armor piece for beginning casters and priests."));

        F(MakeFamily("studded", "leather", "leather02", "#6B4A2F", "ST", 12, 12,
            "RANGER DRUID MONK BARD ROGUE SHAMAN", 120,
            new[] { ("HP", 2) },
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Studded Leather Cap",
                [EquipSlot.Chest] = "Studded Leather Tunic",
                [EquipSlot.Arms] = "Studded Leather Sleeves",
                [EquipSlot.Legs] = "Studded Leather Leggings",
                [EquipSlot.Hands] = "Studded Leather Gloves",
                [EquipSlot.Feet] = "Studded Leather Boots",
                [EquipSlot.Wrist1] = "Studded Leather Wristband",
                [EquipSlot.Waist] = "Studded Leather Belt",
            }, "Reinforced leather with small classic stat bonuses."));

        F(MakeFamily("silk", "cloth", "silk02", "#B7A6D8", "SK", 15, 8,
            "CLERIC PALADIN SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER", 300,
            new[] { ("MANA", 3), ("INT", 1), ("WIS", 1) },
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Silk Cap",
                [EquipSlot.Chest] = "Silk Tunic",
                [EquipSlot.Arms] = "Silk Sleeves",
                [EquipSlot.Legs] = "Silk Pants",
                [EquipSlot.Hands] = "Silk Gloves",
                [EquipSlot.Feet] = "Silk Slippers",
                [EquipSlot.Wrist1] = "Silk Wristband",
                [EquipSlot.Waist] = "Silk Sash",
            }, "Enchanted silk armor piece with modest mana bonuses."));

        F(MakeFamily("banded", "chain", "banded01", "#8C7A5B", "BD", 12, 15,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 600,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Banded Coif",
                [EquipSlot.Chest] = "Banded Mail",
                [EquipSlot.Arms] = "Banded Sleeves",
                [EquipSlot.Legs] = "Banded Leggings",
                [EquipSlot.Hands] = "Banded Gauntlets",
                [EquipSlot.Feet] = "Banded Boots",
                [EquipSlot.Wrist1] = "Banded Bracer",
                [EquipSlot.Waist] = "Banded Belt",
            }, "Player-made classic banded armor (91 AC for the visible set).",
            new Dictionary<EquipSlot, int>
            {
                [EquipSlot.Head] = 6, [EquipSlot.Chest] = 15, [EquipSlot.Arms] = 7, [EquipSlot.Legs] = 8,
                [EquipSlot.Hands] = 7, [EquipSlot.Feet] = 6, [EquipSlot.Wrist1] = 6, [EquipSlot.Waist] = 6,
            }));

        F(MakeFamily("chainmail", "chain", "chain02", "#8E949C", "CM", 10, 14,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 450,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Chainmail Coif",
                [EquipSlot.Chest] = "Chainmail Tunic",
                [EquipSlot.Arms] = "Chainmail Sleeves",
                [EquipSlot.Legs] = "Chainmail Leggings",
                [EquipSlot.Hands] = "Chainmail Gloves",
                [EquipSlot.Feet] = "Chainmail Boots",
                [EquipSlot.Wrist1] = "Chainmail Bracers",
                [EquipSlot.Waist] = "Chainmail Belt",
            }, "Classic chainmail armor piece."));

        F(MakeFamily("ringmail", "chain", "chain03", "#9C8C6E", "RM", 8, 13,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 300,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Ringmail Coif",
                [EquipSlot.Chest] = "Ringmail Tunic",
                [EquipSlot.Arms] = "Ringmail Sleeves",
                [EquipSlot.Legs] = "Ringmail Leggings",
                [EquipSlot.Hands] = "Ringmail Gloves",
                [EquipSlot.Feet] = "Ringmail Boots",
                [EquipSlot.Wrist1] = "Ringmail Bracers",
                [EquipSlot.Waist] = "Ringmail Belt",
            }, "Classic ringmail armor piece."));

        F(MakeFamily("scale", "plate", "scale01", "#7D8E6E", "SC", 15, 16,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 750,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Scale Helm",
                [EquipSlot.Chest] = "Scale Jacket",
                [EquipSlot.Arms] = "Scale Sleeves",
                [EquipSlot.Legs] = "Scale Leggings",
                [EquipSlot.Hands] = "Scale Gloves",
                [EquipSlot.Feet] = "Scale Boots",
                [EquipSlot.Wrist1] = "Scale Bracers",
                [EquipSlot.Waist] = "Scale Belt",
            }, "Classic scale armor piece."));

        F(MakeFamily("bronze", "plate", "plate01", "#A0683A", "BZ", 18, 17,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 900,
            Array.Empty<(string, int)>(),
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Bronze Helm",
                [EquipSlot.Chest] = "Bronze Breastplate",
                [EquipSlot.Arms] = "Bronze Vambraces",
                [EquipSlot.Legs] = "Bronze Greaves",
                [EquipSlot.Hands] = "Bronze Gauntlets",
                [EquipSlot.Feet] = "Bronze Boots",
                [EquipSlot.Wrist1] = "Bronze Bracer",
                [EquipSlot.Waist] = "Bronze Belt",
            }, "Classic bronze armor (13-piece set is 102 AC).",
            new Dictionary<EquipSlot, int>
            {
                [EquipSlot.Head] = 7, [EquipSlot.Chest] = 17, [EquipSlot.Arms] = 8, [EquipSlot.Legs] = 10,
                [EquipSlot.Hands] = 7, [EquipSlot.Feet] = 8, [EquipSlot.Wrist1] = 7, [EquipSlot.Waist] = 7,
            }));

        F(MakeFamily("crafted", "plate", "plate02", "#C7C1B2", "CR", 28, 22,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 2500,
            new[] { ("HP", 5), ("STR", 1), ("STA", 1) },
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Crafted Helm",
                [EquipSlot.Chest] = "Crafted Breastplate",
                [EquipSlot.Arms] = "Crafted Vambraces",
                [EquipSlot.Legs] = "Crafted Greaves",
                [EquipSlot.Hands] = "Crafted Gauntlets",
                [EquipSlot.Feet] = "Crafted Boots",
                [EquipSlot.Wrist1] = "Crafted Bracer",
                [EquipSlot.Waist] = "Crafted Belt",
            }, "Classic crafted plate armor piece."));

        F(MakeFamily("mithril", "plate", "plate03", "#6F93A8", "MI", 35, 25,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 6000,
            new[] { ("HP", 8), ("STR", 2), ("STA", 2), ("MANA", 4) },
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Mithril Helm",
                [EquipSlot.Chest] = "Mithril Breastplate",
                [EquipSlot.Arms] = "Mithril Vambraces",
                [EquipSlot.Legs] = "Mithril Greaves",
                [EquipSlot.Hands] = "Mithril Gauntlets",
                [EquipSlot.Feet] = "Mithril Boots",
                [EquipSlot.Wrist1] = "Runed Mithril Bracer",
                [EquipSlot.Waist] = "Mithril Girdle",
            }, "Classic mithril plate armor piece."));

        F(MakeFamily("rubicite", "plate", "plate04", "#B3261E", "RU", 45, 19,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", 9000,
            new[] { ("STR", 2), ("STA", 2), ("AGI", 1), ("DEX", 1), ("HP", 5) },
            new Dictionary<EquipSlot, string>
            {
                [EquipSlot.Head] = "Rubicite Helm",
                [EquipSlot.Chest] = "Rubicite Breastplate",
                [EquipSlot.Arms] = "Rubicite Vambraces",
                [EquipSlot.Legs] = "Rubicite Greaves",
                [EquipSlot.Hands] = "Rubicite Gauntlets",
                [EquipSlot.Feet] = "Rubicite Boots",
                [EquipSlot.Wrist1] = "Rubicite Bracer",
                [EquipSlot.Waist] = "Rubicite Girdle",
            }, "Classic Rubicite armor piece from Cazic-Thule (red plate).",
            new Dictionary<EquipSlot, int>
            {
                [EquipSlot.Head] = 10, [EquipSlot.Chest] = 19, [EquipSlot.Arms] = 10, [EquipSlot.Legs] = 12,
                [EquipSlot.Hands] = 10, [EquipSlot.Feet] = 10, [EquipSlot.Wrist1] = 9, [EquipSlot.Waist] = 10,
            }));
        return families;
    }

    private static void AddAccessories(List<ItemDef> items)
    {
        // Neck items
        Armor(items, "copper_collar", "Copper Collar", EquipSlot.Neck, 1, "metal", "jewelry01", "#B87333", 1, "NK", 5,
            "", Stats(("STA", 1)), description: "Simple copper neck collar.");
        Armor(items, "golden_black_pearl_choker", "Golden Black Pearl Choker", EquipSlot.Neck, 4, "metal", "jewelry02", "#C9A23A", 20, "NK", 800,
            "", Stats(("STA", 4), ("SV_MAGIC", 2)), description: "Classic jewelry-crafted choker.");
        Armor(items, "sapphire_platinum_necklace", "Sapphire Platinum Necklace", EquipSlot.Neck, 5, "metal", "jewelry03", "#4C6FB5", 35, "NK", 4000,
            "", Stats(("STR", 5), ("HP", 10)), description: "Classic jewelry-crafted platinum necklace.");
        Armor(items, "runed_lava_pendant", "Runed Lava Pendant", EquipSlot.Neck, 5, "metal", "jewelry03", "#D2542A", 30, "NK", 3000,
            "", Stats(("STR", 5), ("SV_FIRE", 5)), description: "Solusek's Eye classic pendant.");
        Armor(items, "polished_mithril_torque", "Polished Mithril Torque", EquipSlot.Neck, 8, "metal", "jewelry04", "#8FB0C4", 45, "NK", 9000,
            "", Stats(("MANA", 20), ("WIS", 3), ("INT", 3), ("SV_MAGIC", 3)), description: "Classic mithril torque from King Tranix.");
        Armor(items, "bloodstar_pendant", "Bloodstar Pendant", EquipSlot.Neck, 5, "metal", "jewelry04", "#A33939", 45, "NK", 9000,
            "", Stats(("STR", 5), ("HP", 15), ("SV_FIRE", 3)), description: "Classic planar pendant.");
        Armor(items, "amulet_of_the_sphinx_eye", "Amulet of the Sphinx Eye", EquipSlot.Neck, 8, "metal", "jewelry05", "#D8B45A", 46, "NK", 12000,
            "", Stats(("STA", 5), ("HP", 15), ("SV_MAGIC", 5)), description: "Classic Plane of Sky melee neck piece.");
        Armor(items, "rubicite_collar", "Rubicite Collar", EquipSlot.Neck, 8, "metal", "jewelry05", "#B3261E", 45, "NK", 8000,
            "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT BARD ROGUE SHAMAN", Stats(("DEX", 5)), description: "Classic Rubicite armor set collar.");

        // Face items
        Armor(items, "linen_mask", "Linen Mask", EquipSlot.Face, 1, "cloth", "cloth01", "#C4B79A", 1, "FA", 3,
            "", Stats(), description: "Simple cloth face wrap.");
        Armor(items, "dented_brass_mask", "Dented Brass Mask", EquipSlot.Face, 3, "metal", "jewelry01", "#B08D4F", 15, "FA", 150,
            "", Stats(("DEX", 2)), description: "Old brass mask.");
        Armor(items, "grotesque_mask", "Grotesque Mask", EquipSlot.Face, 5, "metal", "jewelry02", "#9A7A46", 35, "FA", 3000,
            "WARRIOR RANGER SHADOWKNIGHT BARD ROGUE", Stats(("STR", 5), ("AGI", 2)), description: "Classic Grobb-era mask.");
        Armor(items, "platinum_ruby_veil", "Platinum Ruby Veil", EquipSlot.Face, 4, "metal", "jewelry03", "#B52B3A", 30, "FA", 3500,
            "", Stats(("HP", 10), ("SV_FIRE", 3)), description: "Classic jewelry-crafted veil.");
        Armor(items, "tobrins_mystical_eyepatch", "Tobrin's Mystical Eyepatch", EquipSlot.Face, 4, "cloth", "cloth03", "#3A2F50", 45, "FA", 10000,
            "CLERIC PALADIN RANGER SHADOWKNIGHT DRUID SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER", Stats(("MANA", 15), ("INT", 3), ("WIS", 3)), description: "Classic caster eyepatch from Lady Vox.");
        Armor(items, "polished_mithril_mask", "Polished Mithril Mask", EquipSlot.Face, 6, "metal", "jewelry04", "#8FB0C4", 45, "FA", 9000,
            "", Stats(("WIS", 5), ("HP", 10)), description: "Classic mithril mask from Magus Rokyl.");
        Armor(items, "golden_diamond_mask", "Golden Diamond Mask", EquipSlot.Face, 3, "metal", "jewelry05", "#E8D9A0", 40, "FA", 8000,
            "", Stats(("SV_MAGIC", 5), ("SV_FIRE", 5), ("SV_COLD", 5)), description: "Classic resist mask.");

        // Ear items (mirrors for Ear2 are generated automatically)
        Armor(items, "bone_earring", "Bone Earring", EquipSlot.Ear1, 1, "metal", "jewelry01", "#D9D0B8", 1, "ER", 2,
            "", Stats(), description: "Simple bone earring.");
        Armor(items, "golden_amber_earring", "Golden Amber Earring", EquipSlot.Ear1, 2, "metal", "jewelry02", "#D9A441", 15, "ER", 200,
            "", Stats(("STA", 3)), description: "Classic amber earring.");
        Armor(items, "sapphire_electrum_earring", "Sapphire Electrum Earring", EquipSlot.Ear1, 2, "metal", "jewelry02", "#5B7BC0", 20, "ER", 600,
            "", Stats(("STR", 3)), description: "Classic electrum earring with a sapphire.");
        Armor(items, "diamondine_earring", "Diamondine Earring", EquipSlot.Ear1, 3, "metal", "jewelry03", "#C9D6E2", 35, "ER", 4000,
            "", Stats(("STR", 3), ("HP", 15)), description: "Classic Mistmoore earring.");
        Armor(items, "blue_diamond_electrum_earring", "Blue Diamond Electrum Earring", EquipSlot.Ear1, 2, "metal", "jewelry04", "#4C7DE0", 40, "ER", 8000,
            "", Stats(("SV_MAGIC", 5), ("SV_FIRE", 5), ("SV_COLD", 5), ("MANA", 5)), description: "Classic resist earring.");
        Armor(items, "black_sapphire_electrum_earring", "Black Sapphire Electrum Earring", EquipSlot.Ear1, 2, "metal", "jewelry05", "#2B2F4A", 45, "ER", 10000,
            "", Stats(("HP", 35)), description: "Classic best-in-slot hit-point earring.");

        // Finger items (mirrors for Finger2 are generated automatically)
        Armor(items, "copper_ring", "Copper Ring", EquipSlot.Finger1, 1, "metal", "jewelry01", "#B87333", 1, "RG", 3,
            "", Stats(("STR", 1)), description: "Plain copper ring.");
        Armor(items, "jagged_band", "Jagged Band", EquipSlot.Finger1, 3, "metal", "jewelry02", "#9C8D74", 20, "RG", 500,
            "", Stats(("STR", 3)), description: "Classic jagged metal band.");
        Armor(items, "platinum_diamond_wedding_ring", "Platinum Diamond Wedding Ring", EquipSlot.Finger1, 3, "metal", "jewelry03", "#D7DEE8", 30, "RG", 3000,
            "", Stats(("SV_MAGIC", 5), ("SV_FIRE", 5), ("HP", 10)), description: "Classic crafted resist ring.");
        Armor(items, "fire_emerald_platinum_ring", "Fire Emerald Platinum Ring", EquipSlot.Finger1, 5, "metal", "jewelry03", "#D24E2A", 35, "RG", 5000,
            "", Stats(("STR", 5), ("SV_FIRE", 5)), description: "Classic crafted melee ring.");
        Armor(items, "platinum_fire_wedding_ring", "Platinum Fire Wedding Ring", EquipSlot.Finger1, 5, "metal", "jewelry04", "#D9B25A", 40, "RG", 8000,
            "", Stats(("HP", 40)), description: "Classic crafted hit-point ring.");
        Armor(items, "adamantite_band", "Adamantite Band", EquipSlot.Finger1, 5, "metal", "jewelry04", "#6D7480", 40, "RG", 8000,
            "", Stats(("AC", 2), ("STR", 3), ("STA", 3)), description: "Classic heavy metal ring.");
        Armor(items, "djarns_amethyst_ring", "Djarn's Amethyst Ring", EquipSlot.Finger1, 2, "metal", "jewelry05", "#7B4DA8", 45, "RG", 11000,
            "", Stats(("HP", 45), ("SV_MAGIC", 5)), description: "Classic Solusek's Eye ring.");

        // Waist accessories beyond armor families
        Armor(items, "thick_banded_belt", "Thick Banded Belt", EquipSlot.Waist, 8, "chain", "banded01", "#8C7A5B", 15, "WA", 900,
            "", Stats(("STR", 3)), description: "Classic thick banded belt.");
        Armor(items, "drakescale_belt", "Drakescale Belt", EquipSlot.Waist, 8, "leather", "scale01", "#6D8A5A", 40, "WA", 5000,
            "", Stats(("HP", 15), ("STA", 3)), description: "Classic drakescale belt.");
        Armor(items, "flowing_black_silk_sash", "Flowing Black Silk Sash", EquipSlot.Waist, 2, "cloth", "silk03", "#22222A", 40, "WA", 15000,
            "", Stats(), hastePct: 21, description: "Classic 21% haste sash.");
    }

    private static void AddWeapons(List<ItemDef> items)
    {
        // Starter / low-level classic weapons
        Weapon(items, "rusty_short_sword", "Rusty Short Sword", "1H Slash", 4, 28, 1, "WARRIOR PALADIN RANGER SHADOWKNIGHT BARD ROGUE",
            "sword_rusty_short", "rusty_short_sword", "sword", 0.72f, 0.10f, "#8A7560", false, "SS", 1);
        // PEQ item 5019: idfile 1 -> EQ weapon model IT1 (1H slash).
        Weapon(items, "rusty_long_sword", "Rusty Long Sword", "1H Slash", 5, 35, 1, "WARRIOR PALADIN RANGER SHADOWKNIGHT BARD ROGUE",
            "sword_rusty_long", "it1", "sword", 1.02f, 0.12f, "#8A7560", false, "LS", 1);
        Weapon(items, "rusty_dagger", "Rusty Dagger", "1H Piercing", 3, 25, 1, "WARRIOR RANGER SHADOWKNIGHT BARD ROGUE",
            "dagger_rusty", "rusty_dagger", "dagger", 0.40f, 0.08f, "#8A7560", false, "DG", 1);
        Weapon(items, "rusty_mace", "Rusty Mace", "1H Blunt", 5, 32, 1, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID SHAMAN BARD",
            "mace_rusty", "rusty_mace", "mace", 0.72f, 0.12f, "#8A7560", false, "MC", 1);
        Weapon(items, "rusty_quarterstaff", "Rusty Quarterstaff", "2H Blunt", 4, 30, 1, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID MONK SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER",
            "staff_rusty", "rusty_quarterstaff", "staff", 1.80f, 0.75f, "#8A7560", true, "QS", 1);
        Weapon(items, "hand_wraps", "Hand Wraps", "Hand to Hand", 3, 28, 1, "MONK",
            "fist_wraps", "hand_wraps", "fist", 0.22f, 0.02f, "#C9B894", false, "FW", 1);
        Weapon(items, "short_bow", "Short Bow", "Archery", 4, 28, 1, "WARRIOR RANGER ROGUE",
            "bow_short", "short_bow", "bow", 1.20f, 0.55f, "#8A6A43", true, "BW", 20, ranged: true);

        // Classic steel / fine steel weapons (P99/EQ data)
        Weapon(items, "short_sword", "Short Sword", "1H Slash", 4, 27, 5, "WARRIOR PALADIN RANGER SHADOWKNIGHT BARD ROGUE",
            "sword_short", "short_sword", "sword", 0.74f, 0.10f, "#B8B8B8", false, "SS", 80);
        Weapon(items, "long_sword", "Long Sword", "1H Slash", 6, 29, 8, "WARRIOR PALADIN RANGER SHADOWKNIGHT BARD ROGUE",
            "sword_long", "long_sword", "sword", 1.04f, 0.12f, "#C4C4C4", false, "LS", 1150);
        Weapon(items, "fine_steel_long_sword", "Fine Steel Long Sword", "1H Slash", 6, 28, 12, "WARRIOR PALADIN RANGER SHADOWKNIGHT BARD ROGUE",
            "sword_fine_steel_long", "fine_steel_long_sword", "sword", 1.04f, 0.12f, "#D8DCE2", false, "FL", 56000,
            description: "Classic fine steel long sword; merchant value about 56 platinum.");
        Weapon(items, "fine_steel_short_sword", "Fine Steel Short Sword", "1H Slash", 5, 25, 12, "WARRIOR PALADIN RANGER SHADOWKNIGHT BARD ROGUE",
            "sword_fine_steel_short", "fine_steel_short_sword", "sword", 0.74f, 0.10f, "#D8DCE2", false, "FS", 40000);
        Weapon(items, "fine_steel_scimitar", "Fine Steel Scimitar", "1H Slash", 5, 25, 12, "WARRIOR PALADIN RANGER SHADOWKNIGHT DRUID BARD ROGUE",
            "sword_fine_steel_scimitar", "fine_steel_scimitar", "scimitar", 0.92f, 0.12f, "#D8DCE2", false, "FC", 45000);
        Weapon(items, "fine_steel_rapier", "Fine Steel Rapier", "1H Piercing", 5, 23, 12, "WARRIOR RANGER SHADOWKNIGHT BARD ROGUE",
            "sword_fine_steel_rapier", "fine_steel_rapier", "rapier", 0.95f, 0.10f, "#D8DCE2", false, "FR", 56000,
            description: "Classic fine steel rapier (5 damage, 23 delay; P99).");
        Weapon(items, "fine_steel_dagger", "Fine Steel Dagger", "1H Piercing", 4, 21, 12, "WARRIOR RANGER SHADOWKNIGHT BARD ROGUE",
            "dagger_fine_steel", "fine_steel_dagger", "dagger", 0.42f, 0.08f, "#D8DCE2", false, "FD", 35000);
        Weapon(items, "fine_steel_warhammer", "Fine Steel Warhammer", "1H Blunt", 6, 30, 12, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID SHAMAN BARD",
            "hammer_fine_steel", "fine_steel_warhammer", "hammer", 0.78f, 0.22f, "#D8DCE2", false, "FH", 45000);
        Weapon(items, "fine_steel_morning_star", "Fine Steel Morning Star", "1H Blunt", 6, 32, 12, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID SHAMAN BARD",
            "mace_fine_steel_morning_star", "fine_steel_morning_star", "mace", 0.80f, 0.22f, "#D8DCE2", false, "FM", 45000);
        Weapon(items, "fine_steel_mace", "Fine Steel Mace", "1H Blunt", 6, 30, 12, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID SHAMAN BARD",
            "mace_fine_steel", "fine_steel_mace", "mace", 0.72f, 0.12f, "#D8DCE2", false, "FM", 45000);
        Weapon(items, "fine_steel_battle_axe", "Fine Steel Battle Axe", "1H Slash", 7, 34, 12, "WARRIOR RANGER SHADOWKNIGHT BARD ROGUE",
            "axe_fine_steel", "fine_steel_battle_axe", "axe", 0.85f, 0.30f, "#D8DCE2", false, "FA", 45000);
        Weapon(items, "fine_steel_two_handed_sword", "Fine Steel Two Handed Sword", "2H Slash", 12, 43, 12, "WARRIOR PALADIN RANGER SHADOWKNIGHT",
            "sword_fine_steel_two_handed", "fine_steel_two_handed_sword", "sword", 1.48f, 0.25f, "#D8DCE2", true, "2S", 50000,
            description: "Classic fine steel two-handed sword (12 damage, 43 delay; P99).");
        Weapon(items, "fine_steel_great_staff", "Fine Steel Great Staff", "2H Blunt", 10, 38, 12, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID MONK SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER",
            "staff_fine_steel_great", "fine_steel_great_staff", "staff", 2.05f, 0.85f, "#D8DCE2", true, "GS", 45000);
        Weapon(items, "fine_steel_spear", "Fine Steel Spear", "Piercing", 7, 32, 12, "WARRIOR RANGER SHADOWKNIGHT ROGUE",
            "spear_fine_steel", "fine_steel_spear", "spear", 1.85f, 0.55f, "#D8DCE2", true, "SP", 40000);
        Weapon(items, "fine_steel_long_bow", "Fine Steel Long Bow", "Archery", 8, 35, 20, "WARRIOR RANGER ROGUE",
            "bow_fine_steel_long", "fine_steel_long_bow", "bow", 1.45f, 0.65f, "#B8B8B8", true, "LB", 35000, ranged: true);
        Weapon(items, "fighting_batons", "Fighting Batons", "Hand to Hand", 6, 24, 15, "MONK",
            "fist_batons", "fighting_batons", "fist", 0.50f, 0.06f, "#9A7B4F", false, "FB", 2000);

        // Named classic / icon weapons for best-in-slot sets
        Weapon(items, "lamentation", "Lamentation", "1H Slash", 9, 21, 40, "WARRIOR RANGER BARD ROGUE",
            "sword_lamentation", "lamentation", "sword", 0.98f, 0.12f, "#7E8FA8", false, "LA", 50000,
            Stats(("STR", 3), ("DEX", 3)), description: "Classic fast one-handed sword prized by melee classes.");
        Weapon(items, "short_sword_of_the_ykesha", "Short Sword of the Ykesha", "1H Slash", 8, 22, 40, "WARRIOR RANGER BARD ROGUE",
            "sword_ykesha", "short_sword_of_the_ykesha", "sword", 0.80f, 0.10f, "#C9B26A", false, "YK", 90000,
            Stats(("STR", 3)), description: "Classic Kunark sword with a damaging proc.");
        Weapon(items, "dagas", "Dagas", "1H Slash", 10, 27, 46, "WARRIOR",
            "sword_dagas", "dagas", "sword", 1.05f, 0.12f, "#D9C98A", false, "DA", 80000,
            Stats(("STR", 5), ("STA", 5), ("HP", 10)), description: "Classic Plane of Sky warrior reward.");
        Weapon(items, "blood_fire", "Blood Fire", "1H Slash", 11, 28, 46, "WARRIOR",
            "sword_blood_fire", "blood_fire", "sword", 1.08f, 0.12f, "#C84A2A", false, "BF", 80000,
            Stats(("STR", 5), ("DEX", 5), ("HP", 10)), description: "Classic Plane of Fear warrior blade.");
        Weapon(items, "bloodmoon", "Bloodmoon", "1H Slash", 10, 30, 46, "SHADOWKNIGHT",
            "sword_bloodmoon", "bloodmoon", "sword", 1.12f, 0.12f, "#A52A2A", false, "BM", 80000,
            Stats(("STR", 5), ("STA", 5), ("HP", 15)), description: "Classic Plane of Hate shadow knight blade.");
        Weapon(items, "aldryn_blade_of_the_ocean", "Aldryn, Blade of the Ocean", "1H Slash", 10, 29, 46, "PALADIN",
            "sword_aldryn", "aldryn_blade_of_the_ocean", "sword", 1.05f, 0.12f, "#4E8FBF", false, "AL", 80000,
            Stats(("STR", 5), ("WIS", 5), ("MANA", 10)), description: "Classic Plane of Sky paladin reward.");
        Weapon(items, "theurgists_star", "Theurgist's Star", "1H Blunt", 6, 25, 46, "CLERIC",
            "mace_theurgists_star", "theurgists_star", "mace", 0.70f, 0.14f, "#E0D28E", false, "TS", 80000,
            Stats(("WIS", 5), ("MANA", 15)), description: "Classic Plane of Sky cleric reward.");
        Weapon(items, "fanged_skull_stiletto", "Fanged Skull Stiletto", "1H Piercing", 6, 20, 40, "ROGUE",
            "dagger_fanged_skull", "fanged_skull_stiletto", "dagger", 0.46f, 0.08f, "#D8D2C2", false, "FS", 80000,
            Stats(("STR", 3), ("DEX", 3), ("HP", 10)), description: "Classic rogue dagger.");
        Weapon(items, "wus_fist_of_mastery", "Wu's Fist of Mastery", "Hand to Hand", 11, 26, 46, "MONK",
            "fist_wu", "wus_fist_of_mastery", "fist", 0.26f, 0.02f, "#D4B25E", false, "WF", 80000,
            Stats(("STR", 5), ("DEX", 5), ("HP", 10)), description: "Classic Plane of Sky monk reward.");
        Weapon(items, "earthshaker", "Earthshaker", "2H Blunt", 15, 45, 40, "WARRIOR PALADIN SHADOWKNIGHT",
            "hammer_earthshaker", "earthshaker", "hammer", 1.45f, 0.42f, "#7A6A55", true, "ES", 90000,
            Stats(("STR", 5), ("STA", 5)), description: "Classic two-handed hammer with an area-effect proc.");
        Weapon(items, "jade_mace", "Jade Mace", "1H Blunt", 6, 20, 30, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT MONK SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER",
            "mace_jade", "jade_mace", "mace", 0.72f, 0.12f, "#4FA36A", false, "JM", 70000,
            description: "Classic fast Kunark mace usable by many classes.");
        Weapon(items, "runed_mace", "Runed Mace", "1H Blunt", 6, 30, 20, "CLERIC PALADIN RANGER SHADOWKNIGHT DRUID SHAMAN",
            "mace_runed", "runed_mace", "mace", 0.72f, 0.12f, "#A7B8D0", false, "RM", 2500,
            Stats(("WIS", 2), ("MANA", 5)), description: "Classic runed mace for priests.");
        Weapon(items, "smoldering_brand", "Smoldering Brand", "1H Blunt", 6, 24, 25, "WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID MONK SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER",
            "mace_smoldering_brand", "smoldering_brand", "mace", 0.75f, 0.12f, "#C85A2E", false, "SB", 40000,
            Stats(("SV_FIRE", 3)), description: "Classic fire-brandished mace.");
    }

    /// <summary>Adds _2 copies for Ear1/Finger1/Wrist1 items so paired slots each have an exact-slot item.</summary>
    internal static void AddPairedMirrors(List<ItemDef> items)
    {
        var mirrors = new List<ItemDef>();
        foreach (ItemDef item in items)
        {
            EquipSlot? mirror = item.Slot switch
            {
                EquipSlot.Ear1 => EquipSlot.Ear2,
                EquipSlot.Finger1 => EquipSlot.Finger2,
                EquipSlot.Wrist1 => EquipSlot.Wrist2,
                _ => null,
            };
            if (mirror == null) continue;
            string id = item.Id + "_2";
            if (items.Any(i => i.Id.Equals(id, StringComparison.OrdinalIgnoreCase))) continue;
            mirrors.Add(new ItemDef
            {
                Id = id,
                Name = item.Name,
                Slot = mirror.Value,
                ItemType = item.ItemType,
                Kind = item.Kind,
                LevelRequirement = item.LevelRequirement,
                Stats = new Dictionary<string, int>(item.Stats, StringComparer.OrdinalIgnoreCase),
                RunSpeedPct = item.RunSpeedPct,
                HastePct = item.HastePct,
                WeaponDamage = item.WeaponDamage,
                WeaponDelay = item.WeaponDelay,
                WeaponSkill = item.WeaponSkill,
                WeaponVisual = item.WeaponVisual,
                ArmorVisual = item.ArmorVisual,
                HasSourcedLook = item.HasSourcedLook,
                IconGlyph = item.IconGlyph,
                IconColorHex = item.IconColorHex,
                ValueCopper = item.ValueCopper,
                Description = item.Description,
                AllowedClasses = new List<string>(item.AllowedClasses),
                ClassicEra = item.ClassicEra,
            });
        }
        items.AddRange(mirrors);
    }
}

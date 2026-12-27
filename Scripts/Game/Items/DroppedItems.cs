using System.Globalization;
using System.Text.Json;

namespace CampCheck.Game.Items;

/// <summary>
/// Items that classic creatures drop, from Loot.items.json (written by tools/import-loot.cjs).
/// Where a hand-written item has the same name and slot, it keeps its id and look and takes the sourced numbers.
/// </summary>
internal static class DroppedItems
{
    private sealed record Row(int Eq, string Id, string Name, int Icon, int Price, int Type, int Slots = 0,
        Dictionary<string, int>? Stats = null, int Damage = 0, int Delay = 0, string? Model = null, int Material = 0,
        string? Color = null, int Stack = 1, int Bag = 0, int Book = 0, string? Classes = null, string? Races = null,
        int Haste = 0, string? Worn = null, string? Click = null, string? Proc = null, string? Flags = null);

    private static readonly Dictionary<int, string> Ids = new();

    /// <summary>The game id for an EverQuest item number used by the loot tables.</summary>
    internal static string IdOf(int eqItem)
    {
        _ = ItemDatabase.All; // Building the database fills Ids.
        return Ids[eqItem];
    }

    // EverQuest slot bits, in the order in which an item with several slots picks one.
    private static readonly (int Bit, EquipSlot Slot)[] Worn =
    {
        (17, EquipSlot.Chest), (18, EquipSlot.Legs), (2, EquipSlot.Head), (7, EquipSlot.Arms), (12, EquipSlot.Hands),
        (19, EquipSlot.Feet), (9, EquipSlot.Wrist1), (20, EquipSlot.Waist), (5, EquipSlot.Neck), (3, EquipSlot.Face),
        (1, EquipSlot.Ear1), (15, EquipSlot.Finger1),
    };

    internal static void AddAll(List<ItemDef> items)
    {
        using var stream = typeof(DroppedItems).Assembly.GetManifestResourceStream("Loot.items.json")
            ?? throw new InvalidOperationException("Loot.items.json is not embedded");
        var rows = JsonSerializer.Deserialize<List<Row>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        var byId = items.ToDictionary(i => i.Id, StringComparer.OrdinalIgnoreCase);
        var byName = items.Where(i => !i.Id.EndsWith("_2")).GroupBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        // The hand-written list uses the singular.
        byName["Bone Chips"] = byId["bone_chip"];
        // Correct() overwrites this for sourced items. Of the rest, everything with a bonus is magic in EverQuest.
        foreach (ItemDef item in items) item.IsMagic = item.Id == "jade_mace" || item.Stats.Any(s => s.Key != "AC");
        foreach (Row row in rows)
        {
            ItemDef item = Build(row);
            if (byName.TryGetValue(row.Name, out ItemDef? known) && (known.Kind == ItemKind.Other) == (item.Kind == ItemKind.Other)
                && (item.Kind == ItemKind.Other || known.Slot == item.Slot))
            {
                byName.Remove(row.Name);
                Correct(known, item);
                if (byId.TryGetValue(known.Id + "_2", out ItemDef? mirror)) Correct(mirror, item);
                Ids[row.Eq] = known.Id;
                continue;
            }
            if (byId.ContainsKey(item.Id)) item.Id += "_" + row.Eq;
            byId.Add(item.Id, item);
            items.Add(item);
            Ids[row.Eq] = item.Id;
        }
    }

    private static void Correct(ItemDef known, ItemDef source)
    {
        known.Name = source.Name;
        known.Stats = new(source.Stats, StringComparer.OrdinalIgnoreCase);
        known.WeaponDamage = source.WeaponDamage;
        known.IsMagic = source.IsMagic;
        known.WeaponDelay = source.WeaponDelay;
        known.WeaponSkill = source.WeaponSkill;
        known.HastePct = source.HastePct;
        known.RunSpeedPct = 0;
        known.AllowedClasses = source.AllowedClasses;
        known.LevelRequirement = 0;
        known.ValueCopper = source.ValueCopper;
        known.StackLimit = source.StackLimit;
        known.Description = source.Description;
    }

    private static ItemDef Build(Row row)
    {
        bool Fits(int bit) => (row.Slots >> bit & 1) != 0;
        string skill = row.Type switch
        {
            0 => "1H Slash", 1 => "2H Slash", 2 => "1H Piercing", 3 => "1H Blunt", 4 => "2H Blunt",
            5 => "Archery", 35 => "2H Piercing", 45 => "Hand to Hand", _ => "",
        };
        bool weapon = row.Damage > 0 && skill != "" && (Fits(13) || row.Type == 5);
        // The game has one hand slot, and bards hold their instrument in it.
        bool instrument = row.Type is >= 23 and <= 26 && (Fits(13) || Fits(14) || Fits(11));
        EquipSlot? slot = weapon || instrument ? EquipSlot.MainHand : null;
        foreach (var (bit, worn) in Worn)
            if (slot == null && Fits(bit)) slot = worn;
        if (slot == null && Fits(13)) slot = EquipSlot.MainHand;

        bool held = slot == EquipSlot.MainHand;
        bool jewelry = slot is EquipSlot.Neck or EquipSlot.Face or EquipSlot.Ear1 or EquipSlot.Finger1;
        string tint = row.Color == null ? "#FFFFFF" : "#" + row.Color.ToUpperInvariant();
        string style = Style(row);
        var item = new ItemDef
        {
            Id = row.Id,
            Name = row.Name,
            EqIcon = row.Icon,
            Slot = slot ?? default,
            Kind = slot == null ? ItemKind.Other : held ? ItemKind.Weapon : jewelry ? ItemKind.Jewelry : ItemKind.Armor,
            ItemType = Label(row, weapon, instrument, slot),
            Stats = new(row.Stats ?? new(), StringComparer.OrdinalIgnoreCase),
            HastePct = row.Haste,
            IsMagic = row.Flags?.Split(", ").Contains("Magic") == true,
            WeaponDamage = weapon ? row.Damage : 0,
            WeaponDelay = weapon ? row.Delay : 0,
            WeaponSkill = weapon ? skill : "",
            ValueCopper = row.Price,
            StackLimit = slot == null ? row.Stack : 1,
            BagSlots = row.Bag,
            AllowedClasses = slot == null || row.Classes == null ? new() : row.Classes.Split(' ').ToList(),
            IconGlyph = "IT",
            IconColorHex = tint,
        };
        if (held)
            item.WeaponVisual = new WeaponVisualDef
            {
                ModelKey = row.Id, EqModelCode = row.Model ?? row.Id, Style = style, TintHex = "#C4C4C4",
                IsTwoHanded = row.Type is 1 or 4 or 5 or 35, IsRanged = row.Type == 5,
                LengthMeters = style switch { "dagger" => .42f, "fist" => .22f, "mace" or "hammer" => .75f, "staff" => 1.9f, "spear" => 1.8f, "bow" => 1.3f, _ => row.Type == 1 ? 1.45f : 1f },
                GripOffset = style switch { "staff" => .8f, "spear" or "bow" => .55f, "fist" => .03f, _ => .12f },
            };
        else if (slot != null)
        {
            string material = row.Material switch { 1 => "leather", 2 => "chain", 3 or 4 => "plate", _ => jewelry ? "metal" : "cloth" };
            item.ArmorVisual = new ArmorVisualDef { Material = material, TextureKey = material switch { "metal" => "jewelry01", "plate" => "plate01", _ => material + "01" }, TintHex = tint };
        }
        item.Description = Describe(row, slot);
        return item;
    }

    private static string Style(Row row)
    {
        bool Named(string word) => row.Name.Contains(word, StringComparison.OrdinalIgnoreCase);
        return row.Type switch
        {
            0 or 1 => Named("axe") ? "axe" : Named("scimitar") ? "scimitar" : "sword",
            2 or 35 => Named("spear") || Named("harpoon") ? "spear" : Named("rapier") ? "rapier" : "dagger",
            3 => Named("hammer") ? "hammer" : "mace",
            4 => Named("hammer") ? "hammer" : "staff",
            5 => "bow",
            45 => "fist",
            _ => "held",
        };
    }

    private static string Label(Row row, bool weapon, bool instrument, EquipSlot? slot)
    {
        if (row.Bag > 0) return "Bag";
        if (row.Book > 0) return "Book";
        if (weapon) return row.Type is 1 or 4 or 5 or 35 ? "2H Weapon" : "1H Weapon";
        if (instrument) return "Instrument";
        if (slot == EquipSlot.MainHand) return "Held";
        if (slot != null) return slot is EquipSlot.Neck or EquipSlot.Face or EquipSlot.Ear1 or EquipSlot.Finger1 ? "Jewelry" : "Armor";
        if ((row.Slots >> 6 & 1) != 0) return "Shoulders";
        if ((row.Slots >> 8 & 1) != 0) return "Back";
        return row.Type switch
        {
            8 => "Shield", 7 or 19 => "Thrown", 14 => "Food", 15 or 38 => "Drink", 16 => "Light", 18 => "Bandage", 20 => "Scroll",
            21 => "Potion", 27 => "Arrow", 33 or 39 => "Key", 42 => "Poison",
            _ => (row.Slots >> 14 & 1) != 0 ? "Off hand" : "Material",
        };
    }

    private static string Describe(Row row, EquipSlot? slot)
    {
        var parts = new List<string>();
        if (row.Flags != null) parts.Add(row.Flags + ".");
        if (row.Proc != null) parts.Add($"Combat effect: {row.Proc}.");
        if (row.Click != null) parts.Add($"Effect: {row.Click}.");
        if (row.Worn != null) parts.Add($"Worn effect: {row.Worn}.");
        if (row.Races != null) parts.Add($"Races: {row.Races}.");
        if (slot == null && row.Slots != 0)
        {
            if (row.Damage > 0) parts.Add(string.Create(CultureInfo.InvariantCulture, $"{row.Damage} damage, {row.Delay} delay."));
            if (row.Stats != null) parts.Add(string.Join(", ", row.Stats.Select(s => $"{s.Key} {s.Value:+0;-0}")) + ".");
            if (row.Classes != null) parts.Add($"Classes: {CultureInfo.InvariantCulture.TextInfo.ToTitleCase(row.Classes.ToLowerInvariant())}.");
        }
        return string.Join(" ", parts);
    }
}

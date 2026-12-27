using System.Globalization;
using System.Text.Json;

namespace CampCheck.Game.Items;

/// <summary>
/// Items that classic creatures drop, from Loot.items.json (written by tools/import-loot.cjs).
/// Where a hand-written item has the same name and slot, it keeps its id and look and takes the sourced numbers.
/// </summary>
internal static class DroppedItems
{
    private sealed record Row(int Eq, string Id = "", string Name = "", int Icon = 0, int Price = 0, int Type = 0, int Slots = 0,
        Dictionary<string, int>? Stats = null, int Damage = 0, int Delay = 0, string? Model = null, int Material = 0,
        string? Color = null, int Stack = 1, int Bag = 0, int Book = 0, string? Classes = null, string? Races = null,
        int Haste = 0, int[]? Worn = null, int[]? Click = null, int[]? Proc = null, string? Flags = null);

    /// <summary>EverQuest shows a small pouch for things without a model of their own.</summary>
    internal const string NoModel = "it63";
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
        (1, EquipSlot.Ear1), (15, EquipSlot.Finger1), (6, EquipSlot.Shoulders), (8, EquipSlot.Back), (13, EquipSlot.MainHand),
        (14, EquipSlot.OffHand), (11, EquipSlot.Range), (21, EquipSlot.Ammo),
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
        ApplyLooks(items.Where(i => !i.HasSourcedLook));
    }

    /// <summary>Looks of the hand-written items that no creature or merchant has, from ItemLooks.json (tools/import-looks.cjs).</summary>
    private static void ApplyLooks(IEnumerable<ItemDef> items)
    {
        using var stream = typeof(DroppedItems).Assembly.GetManifestResourceStream("ItemLooks.json")
            ?? throw new InvalidOperationException("ItemLooks.json is not embedded");
        var looks = new Dictionary<string, Row>(JsonSerializer.Deserialize<Dictionary<string, Row>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!, StringComparer.OrdinalIgnoreCase);
        foreach (ItemDef item in items)
        {
            if (!looks.TryGetValue(item.Name, out Row? look)) continue;
            if (item.WeaponVisual != null) item.WeaponVisual.EqModelCode = look.Model ?? NoModel;
            else if (item.ArmorVisual != null)
                item.ArmorVisual = new ArmorVisualDef { TextureKey = item.ArmorVisual.TextureKey, Material = item.ArmorVisual.Material, Look = look.Material, TintHex = look.Color == null ? "#FFFFFF" : "#" + look.Color.ToUpperInvariant() };
            item.HasSourcedLook = true;
        }
    }

    private static void Correct(ItemDef known, ItemDef source)
    {
        known.Name = source.Name;
        known.OtherSlots = source.OtherSlots;
        known.WeaponVisual = source.WeaponVisual;
        known.ArmorVisual = source.ArmorVisual;
        known.HasSourcedLook = true;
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
        (known.Click, known.Proc, known.Worn) = (source.Click, source.Proc, source.Worn);
        known.Description = source.Description;
    }

    private static ItemDef Build(Row row)
    {
        bool Fits(int bit) => (row.Slots >> bit & 1) != 0;
        string skill = row.Type switch
        {
            0 => "1H Slash", 1 => "2H Slash", 2 => "1H Piercing", 3 => "1H Blunt", 4 => "2H Blunt",
            5 => "Archery", 19 => "Throwing", 35 => "2H Piercing", 45 => "Hand to Hand", _ => "",
        };
        bool Held(EquipSlot s) => s is EquipSlot.MainHand or EquipSlot.OffHand or EquipSlot.Range or EquipSlot.Ammo;
        // A container stays a container, because worn gear cannot hold items.
        List<EquipSlot> slots = Worn.Where(w => row.Bag == 0 && Fits(w.Bit)).Select(w => w.Slot).ToList();
        bool weapon = row.Damage > 0 && skill != "" && slots.Any(Held);
        bool instrument = row.Type is >= 23 and <= 26 && slots.Any(Held);
        // Something to fight or play with goes to a hand first, even when it can also be worn.
        if (weapon || instrument) slots = slots.OrderBy(s => !Held(s)).ToList();
        EquipSlot? slot = slots.Count > 0 ? slots[0] : null;

        bool held = slot is { } first && Held(first);
        bool shield = held && row.Type == 8;
        bool jewelry = slot is EquipSlot.Neck or EquipSlot.Face or EquipSlot.Ear1 or EquipSlot.Finger1;
        string tint = row.Color == null ? "#FFFFFF" : "#" + row.Color.ToUpperInvariant();
        string style = Style(row);
        var item = new ItemDef
        {
            Id = row.Id,
            Name = row.Name,
            EqIcon = row.Icon,
            Slot = slot ?? default,
            OtherSlots = slots.Skip(1).ToArray(),
            Kind = slot == null ? ItemKind.Other : shield ? ItemKind.Shield : held ? ItemKind.Weapon : jewelry ? ItemKind.Jewelry : ItemKind.Armor,
            ItemType = Label(row, weapon, instrument, slot),
            Stats = new(row.Stats ?? new(), StringComparer.OrdinalIgnoreCase),
            HastePct = row.Haste,
            IsMagic = row.Flags?.Split(", ").Contains("Magic") == true,
            WeaponDamage = weapon ? row.Damage : 0,
            WeaponDelay = weapon ? row.Delay : 0,
            WeaponSkill = weapon ? skill : "",
            ValueCopper = row.Price,
            // The source also stacks some bows and trinkets, which never made sense for gear.
            StackLimit = slot is null or EquipSlot.Ammo || row.Type == 19 ? row.Stack : 1,
            BagSlots = row.Bag,
            AllowedClasses = slot == null || row.Classes == null ? new() : row.Classes.Split(' ').ToList(),
            IconGlyph = "IT",
            IconColorHex = tint,
            HasSourcedLook = true,
            Proc = Effect(row.Proc),
            Worn = Effect(row.Worn),
            Click = row.Click is not { } c ? null : new(c[0], (ItemClickRule)c[1], c[2] / 1000f, c[3], c[4], c[5] != 0, row.Classes?.Split(' ') ?? []),
        };
        if (held)
            item.WeaponVisual = new WeaponVisualDef
            {
                ModelKey = row.Id, EqModelCode = row.Model ?? NoModel, Style = style, TintHex = "#C4C4C4",
                IsTwoHanded = row.Type is 1 or 4 or 5 or 35, IsRanged = row.Type == 5,
                LengthMeters = style switch { "dagger" => .42f, "fist" => .22f, "mace" or "hammer" => .75f, "staff" => 1.9f, "spear" => 1.8f, "bow" => 1.3f, _ => row.Type == 1 ? 1.45f : 1f },
                GripOffset = style switch { "staff" => .8f, "shield" => 0f, "spear" or "bow" => .55f, "fist" => .03f, _ => .12f },
            };
        else if (slot != null)
        {
            string material = row.Material switch { 1 or 4 => "leather", 2 => "chain", 3 => "plate", _ => jewelry ? "metal" : "cloth" };
            item.ArmorVisual = new ArmorVisualDef { Material = material, TextureKey = material switch { "metal" => "jewelry01", "plate" => "plate01", _ => material + "01" }, TintHex = tint, Look = row.Material };
        }
        item.Description = Describe(row);
        return item;
    }

    private static ItemEffect? Effect(int[]? row) => row == null ? null : new(row[0], row[1]);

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
            8 => "shield",
            19 => "thrown",
            27 => "arrow",
            45 => "fist",
            _ => "held",
        };
    }

    private static string Label(Row row, bool weapon, bool instrument, EquipSlot? slot)
    {
        if (row.Bag > 0) return "Bag";
        if (row.Book > 0) return "Book";
        if (row.Type == 5) return "Bow";
        if (row.Type == 19) return "Thrown";
        if (row.Type == 8) return "Shield";
        if (weapon) return row.Type is 1 or 4 or 35 ? "2H Weapon" : "1H Weapon";
        if (instrument) return "Instrument";
        if (slot == EquipSlot.Ammo) return row.Type == 27 ? "Arrow" : "Ammo";
        if (slot is EquipSlot.MainHand or EquipSlot.OffHand or EquipSlot.Range) return "Held";
        if (slot != null) return slot is EquipSlot.Neck or EquipSlot.Face or EquipSlot.Ear1 or EquipSlot.Finger1 ? "Jewelry" : "Armor";
        return row.Type switch
        {
            14 => "Food", 15 or 38 => "Drink", 16 => "Light", 18 => "Bandage", 20 => "Scroll",
            21 => "Potion", 27 => "Arrow", 33 or 39 => "Key", 42 => "Poison",
            _ => "Material",
        };
    }

    private static string Describe(Row row)
    {
        static string Named(int[] effect) => ItemSpells.Get(effect[0])!.Name;
        var parts = new List<string>();
        if (row.Flags != null) parts.Add(row.Flags + ".");
        if (row.Proc != null) parts.Add($"Combat effect: {Named(row.Proc)}{(row.Proc[1] > 1 ? $" at level {row.Proc[1]}" : "")}.");
        if (row.Click != null) parts.Add($"Effect: {Named(row.Click)} ({HowToUse(row.Click)}).");
        if (row.Worn != null) parts.Add($"Worn effect: {Named(row.Worn)}.");
        if (row.Races != null) parts.Add($"Races: {row.Races}.");
        return string.Join(" ", parts);
    }

    private static string HowToUse(int[] click)
    {
        string how = (ItemClickRule)click[1] switch { ItemClickRule.Worn => "must be worn, ", ItemClickRule.ByClass => "own classes only, ", _ => "" };
        return how + (click[2] == 0 ? "instant" : string.Create(CultureInfo.InvariantCulture, $"casts in {click[2] / 1000f:0.#} s"));
    }
}

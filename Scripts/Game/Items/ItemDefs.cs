using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Items;

/// <summary>Equipment slots shown on the character sheet. Saves store them by name.</summary>
public enum EquipSlot
{
    Head,
    Neck,
    Ear1,
    Ear2,
    Face,
    Chest,
    Arms,
    Wrist1,
    Wrist2,
    Hands,
    Finger1,
    Finger2,
    Waist,
    Legs,
    Feet,
    MainHand,
    Shoulders,
    Back,
    OffHand,
    Range,
    Ammo,
}

/// <summary>Debug gear-set tiers (user item 16): starter, medium level, and classic best-in-slot.</summary>
public enum GearTier
{
    Starter,
    Medium,
    BestInSlot,
}

public enum ItemKind
{
    Armor,
    Weapon,
    Shield,
    Jewelry,
    Other,
}

/// <param name="Level">The level a proc needs, or the strength of a worn effect. Zero means none given.</param>
public sealed record ItemEffect(int SpellId, int Level);

public enum ItemClickRule { Anywhere = 1, UsedUp = 3, Worn = 4, ByClass = 5 }

/// <param name="CastSeconds">Zero goes off at once.</param>
/// <param name="Charges">Zero for no limit.</param>
/// <param name="Level">Level needed, which counts only for items with a casting time that name their wearer.</param>
/// <param name="UsedUp">The item is gone after its last charge.</param>
/// <param name="Classes">Classes that may use it. Empty for all.</param>
public sealed record ItemClick(int SpellId, ItemClickRule Rule, float CastSeconds, int Charges, int Level, bool UsedUp, IReadOnlyList<string> Classes);

/// <summary>Weapon model hints matched against local extracted EQ assets, with a procedural fallback shape.</summary>
public sealed class WeaponVisualDef
{
    public string ModelKey { get; set; } = "";
    /// <summary>Stable classic-EQ-style model code hint (may be matched loosely against extracted asset names).</summary>
    public string EqModelCode { get; set; } = "";
    public float LengthMeters { get; set; } = 1.0f;
    public float GripOffset { get; set; } = 0.12f;
    public string TintHex { get; set; } = "#B8B8B8";
    public bool IsTwoHanded { get; set; }
    public bool IsRanged { get; set; }
    public string Style { get; set; } = "sword";
}

/// <summary>Armor appearance: classic EQ armor texture family plus a tint color applied by the runtime.</summary>
public sealed class ArmorVisualDef
{
    public string TextureKey { get; set; } = "cloth01";
    /// <summary>The item's color, multiplied with the texture. White leaves the texture as it is.</summary>
    public string TintHex { get; set; } = "#FFFFFF";
    public string Material { get; set; } = "cloth";
    /// <summary>EverQuest's material number: 0 cloth, 1 leather, 2 chain, 3 plate, 4 monk, 10 to 16 robes, 17 to 23 the armor of Velious.</summary>
    public int Look { get => _look ?? Material switch { "leather" => 1, "chain" => 2, "plate" or "bronze" => 3, _ => 0 }; set => _look = value; }
    /// <summary>The older material that a Velious one follows, for its helmet and for bodies without its textures. Its wearers are the leather, chain, plate and monk classes.</summary>
    public int OlderLook => Older(Look);
    public static int Older(int look) => look switch { 17 or 20 => 1, 18 or 21 => 2, 19 or 22 => 3, 23 => 4, _ => look };
    /// <summary>Cracks open over prismatic light, see prism_armor.gdshader.</summary>
    public bool Prism { get; set; }
    private int? _look;
}

public sealed class ItemDef
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public EquipSlot Slot { get; set; }
    /// <summary>Other slots that also take the item, such as the off hand for a one-handed weapon.</summary>
    public IReadOnlyList<EquipSlot> OtherSlots { get; set; } = Array.Empty<EquipSlot>();
    public string ItemType { get; set; } = "Armor";
    public ItemKind Kind { get; set; } = ItemKind.Armor;
    /// <summary>EverQuest's number of the item, or 0 for one that this game made up.</summary>
    public int EqNumber { get; set; }
    /// <summary>A creature drops it, a merchant sells it or a debug gear set has it. The rest is only in the item catalog.</summary>
    public bool InWorld { get; set; } = true;
    public int LevelRequirement { get; set; }
    /// <summary>Below this level the item gives only part of its numbers. Zero for none.</summary>
    public int RecommendedLevel { get; set; }
    public Dictionary<string, int> Stats { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public int RunSpeedPct { get; set; }
    public int HastePct { get; set; }
    public int WeaponDamage { get; set; }
    /// <summary>Magic weapons and gloves can hurt creatures that ordinary ones cannot.</summary>
    public bool IsMagic { get; set; }
    /// <summary>Merchants do not take it.</summary>
    public bool IsNoDrop { get; set; }
    /// <summary>The rarest class of items. Its description says so and has a border that sparkles.</summary>
    public bool IsMythical { get; set; }
    /// <summary>A character owns at most one, whether worn, carried or in the bank.</summary>
    public bool IsLore { get; set; }
    /// <summary>Gear of the game masters. Nobody else can wear or use it, and what is worn already gives them nothing.</summary>
    public bool IsStaffOnly { get; set; }
    /// <summary>It is gone when its owner has been away for a while.</summary>
    public bool IsNoRent { get; set; }
    public int WeaponDelay { get; set; }
    public string WeaponSkill { get; set; } = "";
    /// <summary>How far a bow, an arrow or a thrown weapon carries, in EverQuest's units.</summary>
    public int Range { get; set; }
    /// <summary>It flies from a bow. Its damage adds to the bow's.</summary>
    public bool IsArrow => ItemType == "Arrow" && WeaponDamage > 0;
    public WeaponVisualDef? WeaponVisual { get; set; }
    public ArmorVisualDef? ArmorVisual { get; set; }
    /// <summary>Whether the item's look comes from EverQuest's item data and is not a guess.</summary>
    internal bool HasSourcedLook { get; set; }
    /// <summary>EverQuest item icon number, or 0 when Icons.json decides.</summary>
    public int EqIcon { get; set; }
    public string IconGlyph { get; set; } = "?";
    public string IconColorHex { get; set; } = "#B8B8B8";
    public int ValueCopper { get; set; }
    public int StackLimit {get;set;}=1;
    public int BagSlots {get;set;}
    public ItemSize Size {get;set;}
    /// <summary>The largest thing that goes into this bag.</summary>
    public ItemSize BagFits {get;set;}
    /// <summary>The number of its light, see <see cref="ItemLight"/>, or 0 for one that does not shine.</summary>
    public int Light { get; set; }
    /// <summary>In tenths of a pound.</summary>
    public int Weight { get; set; }
    /// <summary>How much lighter a bag makes what is in it, in percent.</summary>
    public int Lighter { get; set; }
    /// <summary>Food and drink: how long one keeps a character fed, in seconds.</summary>
    public int MealSeconds { get; set; }
    public bool IsAlcohol { get; set; }
    public bool IsFood => MealSeconds > 0 && ItemType == "Food";
    public bool IsDrink => MealSeconds > 0 && ItemType == "Drink";
    public bool IsEdible => MealSeconds > 0 || IsAlcohol;
    public string Description { get; set; } = "";
    /// <summary>For an item that this game made up: when its own effect works, and what it does.</summary>
    public (string When, string What)? Special { get; set; }
    public List<string> AllowedClasses { get; set; } = new();
    /// <summary>The races that may wear it, or null for all.</summary>
    public IReadOnlySet<Characters.RaceId>? Races { get; set; }
    /// <summary>The gods whose followers may wear it, one bit each as in EverQuest. Zero for everybody.</summary>
    public int Deities { get; set; }
    /// <summary>The name of the text to read in it, see <see cref="Content.Books"/>. Empty for none.</summary>
    public string Text { get; set; } = "";
    /// <summary>What a spell that identifies says about it, when that is more than its name.</summary>
    public string Story { get; set; } = "";
    public bool ClassicEra { get; set; } = true;
    /// <summary>What a right-click on the item casts.</summary>
    public ItemClick? Click { get; set; }
    /// <summary>What the weapon sometimes casts in a fight, or what a poison puts on a weapon.</summary>
    public ItemEffect? Proc { get; set; }
    /// <summary>What the item does as long as it is worn.</summary>
    public ItemEffect? Worn { get; set; }
    /// <summary>Extra damage of one kind with every hit, which the target may resist.</summary>
    public (Combat.ResistType Type, int Amount) Element { get; set; }
    /// <summary>Extra damage against one race or one kind of body, by EverQuest's numbers.</summary>
    public (int Race, int Body, int Amount) Bane { get; set; }
    /// <summary>The spell that makes the wearer's own spells better, or 0.</summary>
    public int FocusSpell { get; set; }
    /// <summary>The kind of songs that it strengthens, by EverQuest's numbers, and what it makes of them in tenths.</summary>
    public (int Kind, int Tenths) Tune { get; set; }

    public int Ac => Stat("AC");
    public bool IsWeapon => Slot is EquipSlot.MainHand or EquipSlot.OffHand or EquipSlot.Range && WeaponDamage > 0;
    public bool IsTwoHanded => IsWeapon && WeaponVisual?.IsTwoHanded == true;

    /// <summary>Every slot that takes the item, its usual one first. Ears, wrists and fingers come in pairs.</summary>
    public IEnumerable<EquipSlot> Slots => Kind == ItemKind.Other
        ? Array.Empty<EquipSlot>()
        : OtherSlots.Prepend(Slot).SelectMany(s => new[] { s, Twin(s) }).Distinct();

    public bool Fits(EquipSlot slot) => Slots.Contains(slot);

    private static EquipSlot Twin(EquipSlot slot) => slot switch
    {
        EquipSlot.Ear1 => EquipSlot.Ear2,
        EquipSlot.Ear2 => EquipSlot.Ear1,
        EquipSlot.Wrist1 => EquipSlot.Wrist2,
        EquipSlot.Wrist2 => EquipSlot.Wrist1,
        EquipSlot.Finger1 => EquipSlot.Finger2,
        EquipSlot.Finger2 => EquipSlot.Finger1,
        _ => slot,
    };

    /// <summary>It goes on a weapon instead of being cast.</summary>
    public bool IsPoison => Kind == ItemKind.Other && ItemType == "Poison" && Proc != null;
    /// <summary>It holds a spell or a song, to be written into the spell book.</summary>
    public bool IsScroll => Kind == ItemKind.Other && MerchantStock.ScrollName(Name) != null;
    /// <summary>EverQuest's own type for keys.</summary>
    internal bool IsKeyInSource { get; set; }
    /// <summary>A book, a note or a letter.</summary>
    public bool IsReadable => Text != "" && Click == null;
    public bool IsUsable => Click != null || IsPoison || IsEdible || IsScroll || IsReadable;
    private bool IsGoneAfterOne => IsPoison || IsScroll || IsEdible && Click == null;
    /// <summary>Charges left after some were used, or below zero for no limit. Every one of a stack holds one.</summary>
    public int ChargesLeft(int used, int count = 1)
        => StackLimit > 1 ? count : IsGoneAfterOne ? Math.Max(0, 1 - used) : Click is { Charges: > 0 } click ? Math.Max(0, click.Charges - used) : -1;
    /// <summary>Whether using it up takes the item away. Wands and the like stay, but empty.</summary>
    public bool IsGone(int used) => (IsGoneAfterOne || Click?.UsedUp == true) && ChargesLeft(used) == 0;
    public int Stat(string code) => Stats.TryGetValue(code, out int value) ? value : 0;

    /// <summary>The same thing in EverQuest. Some items here have a second one for the other ear, wrist or finger.</summary>
    internal bool IsSameAs(ItemDef other) => EqNumber != 0 ? EqNumber == other.EqNumber : Id == other.Id;
    internal string AlreadyOwned => $"You already have {Name}. Nobody can own two of them.";

    /// <summary>True when the class may use this item. An empty AllowedClasses list means all classes.</summary>
    public bool AllowsClass(string className) => ItemDatabase.ClassFits(AllowedClasses, className);
}

/// <summary>EverQuest's sizes of things, by their numbers in its data.</summary>
public enum ItemSize { Tiny, Small, Medium, Large, Giant }

/// <summary>
/// All classic-era items and the 14 class x 3 tier debug gear sets. Data lives in ClassicItems.cs and
/// GearSets.cs; this type gives the rest of the game one read-only lookup surface.
/// </summary>
public static class ItemDatabase
{
    private static readonly List<ItemDef> _all;
    private static readonly Dictionary<string, ItemDef> _byId;
    private static readonly Dictionary<string, IReadOnlyList<string>> _gearSets;
    private static readonly Dictionary<string, IReadOnlyList<ItemDef>> _byClassAndLevel;

    static ItemDatabase()
    {
        var items = new List<ItemDef>();
        ClassicItems.AddAll(items);
        GearSets.AddPieces(items);
        items.Add(new(){Id="field_pouch",Name="Field Pouch",Kind=ItemKind.Other,ItemType="Bag",BagSlots=6,Size=ItemSize.Medium,BagFits=ItemSize.Medium,ValueCopper=80});
        foreach(var (id,name,price) in new[]{("hide_scrap","Hide Scrap",3),("bone_chip","Bone Chip",4),
            ("silk_thread","Silk Thread",6),("worn_token","Worn Token",5)})
            items.Add(new(){Id=id,Name=name,Kind=ItemKind.Other,ItemType="Material",StackLimit=20,ValueCopper=price});

        DroppedItems.AddAll(items);
        var sets = GearSets.Build(items);

        // Keep insertion order, drop duplicate ids if two builders reused the same classic item.
        var unique = new List<ItemDef>();
        var byId = new Dictionary<string, ItemDef>(StringComparer.OrdinalIgnoreCase);
        foreach (ItemDef item in items)
        {
            if (string.IsNullOrWhiteSpace(item.Id)) continue;
            if (byId.ContainsKey(item.Id)) continue;
            Validate(item);
            byId[item.Id] = item;
            unique.Add(item);
        }
        _all = unique;
        _byId = byId;
        _gearSets = sets;

        var index = new Dictionary<string, IReadOnlyList<ItemDef>>(StringComparer.OrdinalIgnoreCase);
        foreach (IGrouping<string, ItemDef> group in unique.GroupBy(i => i.Slot.ToString(), StringComparer.OrdinalIgnoreCase))
            index[group.Key] = group.ToList();
        _byClassAndLevel = index;
    }

    public static IReadOnlyList<ItemDef> All => _all;
    public static IReadOnlyDictionary<string, ItemDef> ById => _byId;
    public static IReadOnlyList<string> ClassNames => GearSets.ClassNames;

    public static ItemDef? Get(string id)
        => !string.IsNullOrWhiteSpace(id) && _byId.TryGetValue(id.Trim(), out ItemDef? item) ? item : Scrolls.Made(id?.Trim() ?? "");

    public static bool TryGet(string id, out ItemDef? item)
    {
        item = Get(id);
        return item != null;
    }

    /// <summary>Returns the 16 item ids for a class and debug tier. The sets leave shoulders, back, off hand, range and ammo empty.</summary>
    public static IReadOnlyList<string> GetGearSet(string className, GearTier tier)
    {
        string key = GearSets.SetKey(className, tier);
        return _gearSets.TryGetValue(key, out IReadOnlyList<string>? ids) ? ids : Array.Empty<string>();
    }

    /// <summary>All items usable by a class at or below a level (for merchants, loot, and debug browsing).</summary>
    public static IReadOnlyList<string> GetClassRestrictedItems(string className, int maxLevel)
    {
        string wanted = NormalizeClassName(className);
        var result = new List<string>();
        foreach (ItemDef item in _all)
        {
            if (item.LevelRequirement > maxLevel) continue;
            if (!item.AllowsClass(wanted)) continue;
            result.Add(item.Id);
        }
        return result;
    }

    /// <summary>An empty list allows every class.</summary>
    public static bool ClassFits(IReadOnlyList<string> allowed, string className)
    {
        if (allowed.Count == 0) return true;
        string wanted = NormalizeClassName(className);
        foreach (string name in allowed)
            if (NormalizeClassName(name) == wanted) return true;
        return false;
    }

    /// <summary>Normalizes class names: "Shadow Knight", "shadow_knight", "SHD" all map to SHADOWKNIGHT.</summary>
    public static string NormalizeClassName(string className)
    {
        if (string.IsNullOrWhiteSpace(className)) return "";
        var chars = new List<char>(className.Length);
        foreach (char raw in className)
        {
            if (char.IsLetterOrDigit(raw)) chars.Add(char.ToUpperInvariant(raw));
        }
        string key = new(chars.ToArray());
        return key switch
        {
            "WAR" => "WARRIOR",
            "CLR" => "CLERIC",
            "PAL" => "PALADIN",
            "RNG" => "RANGER",
            "SHD" or "SK" => "SHADOWKNIGHT",
            "DRU" => "DRUID",
            "MNK" => "MONK",
            "BRD" => "BARD",
            "ROG" => "ROGUE",
            "SHM" => "SHAMAN",
            "NEC" => "NECROMANCER",
            "WIZ" => "WIZARD",
            "MAG" => "MAGICIAN",
            "ENC" => "ENCHANTER",
            "BST" => "BEASTLORD",
            _ => key,
        };
    }

    private static readonly Lazy<ILookup<string, ItemDef>> ByName = new(() => _all.ToLookup(i => i.Name, StringComparer.OrdinalIgnoreCase));
    /// <summary>The same piece in the size of a race, when there is one: Small Leather Tunic for a dwarf.</summary>
    internal static ItemDef InSizeOf(ItemDef item, Characters.RaceId race)
        => item.Races?.Contains(race) != false ? item : new[] { "Small ", "Large ", "" }.SelectMany(size => ByName.Value[size + item.Name])
            .FirstOrDefault(i => i.Slot == item.Slot && i.Races?.Contains(race) != false && !i.IsNoDrop && !i.IsNoRent) ?? item;

    public static string SlotDisplayName(EquipSlot slot) => slot switch
    {
        EquipSlot.Ear1 or EquipSlot.Ear2 => "Ear",
        EquipSlot.Wrist1 or EquipSlot.Wrist2 => "Wrist",
        EquipSlot.Finger1 or EquipSlot.Finger2 => "Finger",
        EquipSlot.MainHand => "Main Hand",
        EquipSlot.OffHand => "Off Hand",
        _ => slot.ToString(),
    };

    private static void Validate(ItemDef item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
            throw new InvalidOperationException($"Item '{item.Id}' has no name.");
        if (item.Stats.Count == 0 && item.Kind != ItemKind.Other && item.Kind != ItemKind.Weapon)
            item.Stats["AC"] = 0;
        if (item.WeaponVisual != null && item.WeaponVisual.ModelKey.Length == 0)
            throw new InvalidOperationException($"Weapon '{item.Id}' has no model key.");
        if (item.Kind == ItemKind.Armor || item.Kind == ItemKind.Jewelry)
        {
            if (item.ArmorVisual == null)
                item.ArmorVisual = new ArmorVisualDef { TextureKey = "cloth01", TintHex = "#FFFFFF", Material = "cloth" };
        }
        if (item.IconColorHex.Length == 0)
            item.IconColorHex = item.ArmorVisual?.TintHex ?? item.WeaponVisual?.TintHex ?? "#B8B8B8";
    }
}

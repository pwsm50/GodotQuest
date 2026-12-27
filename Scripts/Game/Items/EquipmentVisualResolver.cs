using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Items;

/// <summary>Resolved per-slot appearance summary for the player model: armor texture, tint, and weapon model.</summary>
public sealed class EquippedLook
{
    public Dictionary<EquipSlot, ArmorVisualDef> Armor { get; } = new();
    public WeaponVisualDef? Weapon { get; set; }
    public string WeaponModelKey => Weapon?.ModelKey ?? "unarmed";
    public string BaseMaterial { get; set; } = "cloth";
    public string BaseTexture { get; set; } = "cloth01";
    public string BaseTint { get; set; } = "#B8A88A";
}

/// <summary>Pure helper that maps equipped items to weapon model keys and armor texture/tint choices.</summary>
public static class EquipmentVisualResolver
{
    public static WeaponVisualDef ResolveWeaponVisual(ItemDef? item)
    {
        if (item?.WeaponVisual != null) return item.WeaponVisual;
        // Classic unarmed fallback: a short fist/knuckle style handled by the runtime.
        return new WeaponVisualDef
        {
            ModelKey = "unarmed",
            EqModelCode = "unarmed",
            LengthMeters = 0.2f,
            GripOffset = 0.02f,
            TintHex = "#C9B894",
            Style = "fist",
        };
    }

    public static ArmorVisualDef ResolveArmorVisual(EquipSlot slot, ItemDef? item)
    {
        if (item?.ArmorVisual != null) return item.ArmorVisual;
        return slot switch
        {
            EquipSlot.Head => new ArmorVisualDef { TextureKey = "head01", TintHex = "#C9B894", Material = "skin" },
            EquipSlot.Hands => new ArmorVisualDef { TextureKey = "hands01", TintHex = "#C9B894", Material = "skin" },
            EquipSlot.Feet => new ArmorVisualDef { TextureKey = "feet01", TintHex = "#C9B894", Material = "skin" },
            _ => new ArmorVisualDef { TextureKey = "cloth01", TintHex = "#B8A88A", Material = "cloth" },
        };
    }

    public static string ResolveArmorTexture(EquipSlot slot, ItemDef? item) => ResolveArmorVisual(slot, item).TextureKey;

    public static string ResolveTint(ItemDef? item)
        => item?.ArmorVisual?.TintHex ?? item?.WeaponVisual?.TintHex ?? "#FFFFFF";

    /// <summary>
    /// Builds a whole-character look from equipped items. Chest is the base armor texture/tint; each
    /// individual slot keeps its own texture/tint so the runtime can tint body regions separately.
    /// Later additions (head/hands/feet) can override the base material when the runtime supports it.
    /// </summary>
    public static EquippedLook BuildLook(IReadOnlyDictionary<EquipSlot, string> equipped)
    {
        var look = new EquippedLook();

        ItemDef? chest = null;
        foreach (var (slot, id) in equipped)
        {
            if (ItemDatabase.Get(id) is not { } item) continue;
            if (slot is EquipSlot.OffHand or EquipSlot.Range or EquipSlot.Ammo) continue;
            if (slot == EquipSlot.MainHand)
            {
                if (item.WeaponVisual != null) look.Weapon = ResolveWeaponVisual(item);
                continue;
            }
            if (slot == EquipSlot.Waist && item.ArmorVisual?.Material is "cloth" or "leather")
            {
                // Sashes/belts can be jewelry-like cloth; keep them in the slot map but do not drive base armor.
            }
            look.Armor[slot] = ResolveArmorVisual(slot, item);
            if (slot == EquipSlot.Chest) chest = item;
        }

        if (look.Armor.TryGetValue(EquipSlot.Waist, out ArmorVisualDef? waist) && waist.TextureKey == "silk03")
        {
            // Flowing Black Silk Sash still shows on the waist; base body stays chest armor.
        }

        ArmorVisualDef baseLook = ResolveArmorVisual(EquipSlot.Chest, chest);
        look.BaseTexture = baseLook.TextureKey;
        look.BaseTint = baseLook.TintHex;
        look.BaseMaterial = baseLook.Material;
        if (look.Weapon == null) look.Weapon = ResolveWeaponVisual(null);
        return look;
    }
}

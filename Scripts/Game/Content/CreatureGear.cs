using System.Text.Json;
using CampCheck.Game.Items;

namespace CampCheck.Game.Content;

/// <summary>
/// What a kind of creature always has: the models in its hands, and armor that its body texture alone does not show, such as a
/// robe, a color or different kinds of armor on different parts. From CreatureGear.json, written by tools/build-creature-gear.cjs.
/// </summary>
internal sealed class CreatureGear
{
    private static readonly EquipSlot[] Parts = [EquipSlot.Head, EquipSlot.Chest, EquipSlot.Arms, EquipSlot.Wrist1, EquipSlot.Hands, EquipSlot.Legs, EquipSlot.Feet];

    private sealed record Row(string[]? Held = null, int[]? Worn = null, string[]? Color = null);
    private sealed record Data(Dictionary<int, Row> Creatures, Dictionary<int, string> Ground);

    private static readonly Lazy<(Dictionary<int, CreatureGear> Creatures, Dictionary<int, string> Ground)> Loaded = new(() =>
    {
        using var stream = typeof(CreatureGear).Assembly.GetManifestResourceStream("CreatureGear.json") ?? throw new InvalidOperationException("CreatureGear.json is not embedded");
        var data = JsonSerializer.Deserialize<Data>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        return (data.Creatures.ToDictionary(c => c.Key, c => new CreatureGear(c.Value)), data.Ground);
    });

    private readonly ItemDef?[]? _worn;

    /// <summary>The models in the main and off hand, "" for an empty one.</summary>
    internal string Main { get; }
    internal string Off { get; }
    /// <summary>Two creatures with the same body and the same look here can share one model. Empty without armor to put on.</summary>
    internal string Look { get; } = "";

    private CreatureGear(Row row)
    {
        (Main, Off) = row.Held is [var main, var off] ? (main, off) : ("", "");
        if (row.Worn is not { } worn) return;
        Look = string.Join('.', worn) + (row.Color == null ? "" : "/" + string.Join('.', row.Color));
        _worn = worn.Select((look, i) =>
        {
            string color = row.Color?[i] ?? "";
            // Bare parts keep the clothes of the body.
            return look == 0 && color == "" ? null : new ItemDef { Slot = Parts[i], ArmorVisual = new ArmorVisualDef { Look = look, TintHex = "#" + (color == "" ? "FFFFFF" : color) } };
        }).ToArray();
    }

    internal bool IsDressed => _worn != null;
    internal ItemDef? At(EquipSlot slot) => Array.IndexOf(Parts, slot) is >= 0 and var i ? _worn?[i] : null;

    internal static int Count => Loaded.Value.Creatures.Count;
    internal static IReadOnlyDictionary<int, CreatureGear> All => Loaded.Value.Creatures;
    internal static CreatureGear? Of(int type) => Loaded.Value.Creatures.GetValueOrDefault(type);

    /// <summary>EverQuest's number for a kind of creature. Greater Faydark has numbers of another database, so there it goes by name.</summary>
    internal static int TypeOf(string zone, NpcDef npc)
        => npc.NpcTypeId == 0 || npc.IsDisguised ? 0 : (npc.HomeZone ?? zone) == "gfaydark" ? LootTables.Find("gfaydark", npc)?.Type ?? 0 : npc.NpcTypeId;

    /// <summary>The model that an item shows when it lies on the ground.</summary>
    internal static string OnGround(int item)
        => Loaded.Value.Ground.GetValueOrDefault(item) ?? ItemDatabase.Get(DroppedItems.FindId(item) ?? "")?.WeaponVisual?.EqModelCode ?? DroppedItems.NoModel;
}

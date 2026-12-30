using System.Text.Json;
using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

internal readonly record struct LootRoll(int Copper, List<InventoryItem> Drops);

/// <summary>
/// What each classic creature carries, from Loot.tables.json (written by tools/import-loot.cjs).
/// Sources, era and the meaning of every number are in docs/reference/loot-tables.md.
/// </summary>
internal static partial class LootTables
{
    /// <summary>One creature type. Extra holds zone-wide tables that it rolls as well.</summary>
    internal sealed record Creature(int Type, string Name, int MinLevel, int MaxLevel, int Table, int[] Extra);
    /// <summary>One thing that can drop: Chance is in percent, Copies is how often it is tried.</summary>
    internal readonly record struct Entry(int Item, double Chance, int Count, int Copies);
    /// <summary>A list that is rolled Rolls times at Probability percent. The first Sure rolls always happen.</summary>
    internal readonly record struct Group(Entry[] Entries, int Rolls, double Probability, int Limit, int Min, int Sure);
    internal sealed record Table(int MinCoin, int MaxCoin, int AverageCoin, int MinLevel, Group[] Groups);

    private sealed record TableRow(int[] Coin, double[][] Groups, int MinLevel = 0);
    private sealed record Data(Dictionary<string, int[]> Zones, Dictionary<int, JsonElement[]> Npcs,
        Dictionary<int, TableRow> Tables, Dictionary<int, double[][]> Drops);

    internal static IReadOnlyDictionary<int, Creature> Creatures => Loaded.Value.Creatures;
    internal static IEnumerable<int> InZone(string zone) => Loaded.Value.Zones.GetValueOrDefault(zone, []);
    internal static IReadOnlyDictionary<int, Table> Tables => Loaded.Value.Tables;
    private static ILookup<(string, string), Creature> Names => Loaded.Value.Names;

    private static readonly Lazy<(Dictionary<int, Creature> Creatures, Dictionary<int, Table> Tables, ILookup<(string, string), Creature> Names, Dictionary<string, int[]> Zones)> Loaded = new(() =>
    {
        using var stream = typeof(LootTables).Assembly.GetManifestResourceStream("Loot.tables.json")
            ?? throw new InvalidOperationException("Loot.tables.json is not embedded");
        var data = JsonSerializer.Deserialize<Data>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        var drops = data.Drops.ToDictionary(d => d.Key, d => d.Value.Select(e => new Entry((int)e[0], e[1], (int)e[2], (int)e[3])).ToArray());
        var tables = data.Tables.ToDictionary(t => t.Key, t => new Table(t.Value.Coin[0], t.Value.Coin[1], t.Value.Coin[2], t.Value.MinLevel,
            t.Value.Groups.Select(g => new Group(drops[(int)g[0]], (int)g[1], g[2], (int)g[3], (int)g[4], (int)g[5])).ToArray()));
        foreach (var (type, own) in RaidGear.Tables)
        {
            // A boss of this game keeps his number and loses EverQuest's table.
            int table = -type;
            tables[table] = own;
            data.Npcs[type] = [data.Npcs[type][0], data.Npcs[type][1], data.Npcs[type][2], JsonSerializer.SerializeToElement(table), .. data.Npcs[type].Skip(4)];
        }
        var creatures = data.Npcs.ToDictionary(n => n.Key, n => new Creature(n.Key, n.Value[0].GetString()!, n.Value[1].GetInt32(),
            n.Value[2].GetInt32(), n.Value[3].GetInt32(), n.Value.Skip(4).Select(x => x.GetInt32()).ToArray()));
        var names = data.Zones.SelectMany(z => z.Value.Select(id => (Zone: z.Key, Npc: creatures[id])))
            .Concat(creatures.Values.Select(c => (Zone: "", Npc: c)))
            .ToLookup(x => (x.Zone, Plain(x.Npc.Name)), x => x.Npc);
        return (creatures, tables, names, data.Zones);
    });

    /// <summary>Lower case, letters and digits only, without a leading article.</summary>
    private static string Plain(string name)
    {
        name = name.Trim().ToLowerInvariant();
        foreach (string article in new[] { "a ", "an ", "the " })
            if (name.StartsWith(article)) { name = name[article.Length..]; break; }
        return string.Concat(name.Where(char.IsLetterOrDigit));
    }

    /// <summary>
    /// The creature behind a spawn. Zones built from the research carry its type number. Greater Faydark has
    /// numbers from another database, and hand-written townsfolk have none, so those go by name and level.
    /// A name that the zone's own list lacks borrows from the same name elsewhere, within three levels.
    /// </summary>
    internal static Creature? Find(string zone, NpcDef npc)
    {
        if (NumberOf(zone, npc) is { } type && Creatures.TryGetValue(type, out Creature? known)) return known;
        zone = npc.OldZone ?? JoinedContent.HomeOf(zone, npc.NpcTypeId);
        string name = Plain(npc.Name);
        int Gap(Creature c) => Math.Max(0, Math.Max(c.MinLevel - npc.Level, npc.Level - c.MaxLevel));
        Creature? Nearest(IEnumerable<Creature> named) => named.OrderBy(Gap).ThenBy(c => c.Table == 0).ThenBy(c => c.Type).FirstOrDefault();
        return Nearest(Names[(zone.ToLowerInvariant(), name)]) ?? Nearest(Names[("", name)].Where(c => Gap(c) <= 3));
    }

    /// <summary>The number of its kind in the TAKP data, which Greater Faydark's creatures do not have.</summary>
    private static int? NumberOf(string zone, NpcDef npc)
        => (npc.OldZone ?? zone) == "gfaydark" ? null : npc.OccupantType != 0 ? npc.OccupantType : npc.SourceType is > 0 and var type ? type : null;

    /// <summary>Everything a creature may drop now.</summary>
    internal static IEnumerable<int> Possible(string zone, NpcDef npc)
    {
        var creature = Find(zone, npc);
        var groups = creature == null ? [] : creature.Extra.Append(creature.Table).SelectMany(t => Tables.TryGetValue(t, out var table) ? table.Groups : []);
        return groups.Concat((NumberOf(zone, npc) ?? creature?.Type) is { } type ? QuestSupply.Drops(type) : [])
            .Where(g => g.Probability > 0).SelectMany(g => g.Entries).Where(e => e.Chance > 0).Select(e => e.Item);
    }

    internal static LootRoll Roll(string zone, NpcDef npc, Random random)
    {
        var drops = new List<InventoryItem>();
        // Nothing is known about this creature, so it carries only what its author gave it.
        if (Find(zone, npc) is not { } creature)
        {
            if (NumberOf(zone, npc) is { } type) Roll(QuestSupply.Drops(type), random, drops);
            return new(Math.Max(0, npc.CoinRewardCopper), drops);
        }
        int copper = 0;
        if (Tables.TryGetValue(creature.Table, out Table? own))
        {
            copper = Coin(own, random);
            Roll(own, random, drops);
        }
        foreach (int id in creature.Extra)
            if (Tables[id] is var extra && npc.Level >= extra.MinLevel) Roll(extra, random, drops);
        // Last, so that whoever has no later expansion open rolls the same as before.
        Roll(QuestSupply.Drops(NumberOf(zone, npc) ?? creature.Type), random, drops);
        return new(copper, drops);
    }

    /// <summary>What a creature carries, without what thieves have taken.</summary>
    internal static LootRoll Left(string zone, SpawnedNpc npc)
    {
        var gifts = npc.Gifts.Select(g => new InventoryItem { Id = g, Count = 1 });
        if (npc.LootSeed == SpawnedNpc.NoLoot) return new(0, gifts.ToList());
        var (copper, drops) = Roll(npc.Def.HomeZone ?? zone, npc.Def, new Random(npc.LootSeed));
        var (stolen, items) = npc.Stolen;
        foreach (string item in items)
            if (drops.Find(d => d.Id == item) is { } gone && --gone.Count <= 0) drops.Remove(gone);
        return new(Math.Max(0, copper - stolen), [.. drops, .. gifts]);
    }

    /// <summary>
    /// The models in a creature's main and off hand, "" for an empty one, or null when both are. A weapon or shield that it will
    /// drop comes first, so what it holds can be won. EverQuest gives some kinds a look of their own for hands that stay empty.
    /// </summary>
    internal static string[]? InHands(string zone, SpawnedNpc npc)
    {
        if (npc.IsPlayer) return null;
        zone = npc.Def.HomeZone ?? zone;
        var known = CreatureGear.Of(CreatureGear.TypeOf(zone, npc.Def));
        if (npc.Disarmed) return ["", ""];
        string main = "", off = "";
        bool shadow = Shadowman.Is(npc.Def), both = false;
        var drops = npc.LootSeed == SpawnedNpc.NoLoot ? [] : Roll(zone, npc.Def, new Random(npc.LootSeed)).Drops;
        foreach (string drop in npc.Gifts.Concat(drops.Select(d => d.Id)).OrderByDescending(d => ItemDatabase.Get(d)?.WeaponDamage > 0))
        {
            if (ItemDatabase.Get(drop) is not { WeaponVisual: { } look } item || look.EqModelCode is "" or DroppedItems.NoModel) continue;
            // Only shadowed men show odds and ends. Others keep them in their pockets.
            if (!shadow && item.WeaponDamage <= 0 && item.Kind != ItemKind.Shield) continue;
            if (main == "" && item.Slots.Contains(EquipSlot.MainHand))
            {
                main = look.EqModelCode;
                if (both = look.IsTwoHanded) break;
            }
            else if (off == "" && !look.IsTwoHanded && item.Slots.Contains(EquipSlot.OffHand)) off = look.EqModelCode;
        }
        if (known != null && !both)
        {
            if (main == "" && off != known.Main) main = known.Main;
            else if (shadow && off == "" && main != known.Main) off = known.Main;
            if (off == "" && main != known.Off) off = known.Off;
        }
        return main == "" && off == "" ? null : [main, off];
    }

    private static int Coin(Table t, Random random)
    {
        if (t.MaxCoin <= t.MinCoin) return t.MinCoin;
        if (t.AverageCoin <= 0) return random.Next(t.MinCoin, t.MaxCoin + 1);
        // Two flat halves meeting at the average, weighted so that the average holds.
        bool upper = random.NextDouble() < (double)(t.AverageCoin - t.MinCoin) / (t.MaxCoin - t.MinCoin);
        return upper ? random.Next(t.AverageCoin, t.MaxCoin + 1) : random.Next(t.MinCoin, t.AverageCoin + 1);
    }

    internal static void Roll(Table table, Random random, List<InventoryItem> drops) => Roll(table.Groups, random, drops);

    private static void Roll(IEnumerable<Group> groups, Random random, List<InventoryItem> drops)
    {
        foreach (Group group in groups)
            for (int roll = 0; roll < group.Rolls; roll++)
                if (roll < group.Sure || random.NextDouble() * 100 < group.Probability)
                    Roll(group, random, drops);
    }

    private static void Roll(Group group, Random random, List<InventoryItem> drops)
    {
        bool Hit(double chance) => random.NextDouble() * 100 < chance;
        // Without limits every entry has its own independent chance.
        if (group.Limit == 0 && group.Min == 0)
        {
            foreach (Entry e in group.Entries)
                for (int i = 0; i < e.Copies; i++)
                    if (Hit(e.Chance)) Add(drops, e);
            return;
        }
        // With limits, each pick chooses one entry by weight. The first Min picks are certain, and the rest
        // happen as often as at least one independent roll would have succeeded.
        int limit = Math.Max(group.Limit == 0 && group.Entries.Length > 100 ? 10 : group.Limit, group.Min);
        double total = 0, none = 1;
        bool certain = false;
        foreach (Entry e in group.Entries)
        {
            total += e.Chance;
            if (e.Chance >= 100) certain = true;
            else none *= 1 - e.Chance / 100;
        }
        for (int pick = 0; pick < limit; pick++)
        {
            if (pick >= group.Min && !certain && random.NextDouble() < none) continue;
            double at = random.NextDouble() * total;
            foreach (Entry e in group.Entries)
            {
                if (at >= e.Chance) { at -= e.Chance; continue; }
                Add(drops, e);
                for (int i = 1; i < e.Copies; i++)
                    if (Hit(e.Chance)) Add(drops, e);
                break;
            }
        }
    }

    private static void Add(List<InventoryItem> drops, Entry e)
    {
        string id = DroppedItems.IdOf(e.Item);
        ItemDef item = ItemDatabase.Get(id)!;
        var stack = item.StackLimit > 1 ? drops.Find(d => d.Id == id) : null;
        if (stack != null) stack.Count += e.Count;
        else drops.Add(new() { Id = id, Count = item.StackLimit > 1 ? e.Count : 1, Slots = new InventoryItem?[item.BagSlots] });
    }
}

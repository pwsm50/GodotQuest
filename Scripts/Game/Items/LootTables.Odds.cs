using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

/// <param name="Chance">Percent of all kills that give at least one.</param>
/// <param name="Count">How many lie there at once at most.</param>
internal readonly record struct DropOdds(int Item, double Chance, int Count);

// The same rules as Roll, worked out instead of rolled. docs/reference/bestiary.md
internal static partial class LootTables
{
    /// <summary>Everything a creature of these levels may drop now, the most likely first.</summary>
    internal static List<DropOdds> Odds(string zone, NpcDef npc, int minLevel, int maxLevel)
    {
        var none = new Dictionary<int, (double None, int Count)>();
        var creature = Find(zone, npc);
        if (creature != null)
        {
            if (Tables.TryGetValue(creature.Table, out var own)) Add(own.Groups, 1);
            foreach (int id in creature.Extra)
                // Only the higher ones of a kind may reach the level that a zone-wide table asks for.
                if (Tables[id] is var extra && maxLevel >= extra.MinLevel)
                    Add(extra.Groups, minLevel >= extra.MinLevel ? 1 : (maxLevel - extra.MinLevel + 1.0) / (maxLevel - minLevel + 1));
        }
        if ((NumberOf(zone, npc) ?? creature?.Type) is { } type) Add(QuestSupply.Drops(type), 1);
        return none.Select(d => new DropOdds(d.Key, (1 - d.Value.None) * 100, d.Value.Count)).Where(d => d.Chance > 0).OrderByDescending(d => d.Chance).ThenBy(d => d.Item).ToList();

        void Add(IEnumerable<Group> groups, double share)
        {
            foreach (var group in groups)
            {
                var once = Once(group);
                foreach (var (item, (chance, count)) in once)
                {
                    int sure = Math.Min(group.Sure, group.Rolls);
                    double missed = Math.Pow(1 - chance, sure) * Math.Pow(1 - chance * Math.Clamp(group.Probability, 0, 100) / 100, group.Rolls - sure);
                    var known = none.GetValueOrDefault(item, (1, 0));
                    none[item] = (known.None * (1 - share + share * missed), Math.Max(known.Count, count));
                }
            }
        }
    }

    /// <summary>The chance of each item, from 0 to 1, when a group is rolled a single time.</summary>
    private static Dictionary<int, (double Chance, int Count)> Once(Group group)
    {
        var result = new Dictionary<int, (double Chance, int Count)>();
        void Note(Entry e, double chance)
        {
            var known = result.GetValueOrDefault(e.Item);
            result[e.Item] = (1 - (1 - known.Chance) * (1 - Math.Clamp(chance, 0, 1)), Math.Max(known.Count, e.Count));
        }
        if (group.Limit == 0 && group.Min == 0)
        {
            foreach (var e in group.Entries) Note(e, 1 - Math.Pow(1 - Math.Clamp(e.Chance, 0, 100) / 100, e.Copies));
            return result;
        }
        int limit = Math.Max(group.Limit == 0 && group.Entries.Length > 100 ? 10 : group.Limit, group.Min);
        double total = group.Entries.Sum(e => e.Chance);
        if (total <= 0) return result;
        double some = group.Entries.Any(e => e.Chance >= 100) ? 1 : 1 - group.Entries.Aggregate(1.0, (none, e) => none * (1 - e.Chance / 100));
        // Two entries for one item exclude each other within a pick, so their shares add up first.
        foreach (var same in group.Entries.GroupBy(e => e.Item))
        {
            double share = same.Sum(e => e.Chance) / total;
            double missed = Math.Pow(1 - share, group.Min) * Math.Pow(1 - share * some, limit - group.Min);
            result[same.Key] = (1 - missed, same.Max(e => e.Count));
        }
        return result;
    }

    /// <summary>The coins it carries, in copper.</summary>
    internal static (int Min, int Max, int Average) Coins(string zone, NpcDef npc)
    {
        if (Find(zone, npc) is not { } creature) return (npc.CoinRewardCopper, npc.CoinRewardCopper, npc.CoinRewardCopper);
        if (!Tables.TryGetValue(creature.Table, out var t)) return default;
        return t.MaxCoin <= t.MinCoin ? (t.MinCoin, t.MinCoin, t.MinCoin) : (t.MinCoin, t.MaxCoin, t.AverageCoin > 0 ? t.AverageCoin : (t.MinCoin + t.MaxCoin) / 2);
    }
}

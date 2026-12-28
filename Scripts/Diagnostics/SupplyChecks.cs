using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Game.Tradeskills;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Looks for the quests that nobody can finish: trades for which some item has no source in the game.
/// CAMP_CHECK_QUESTS_ONLY=supply counts them, with the number of an expansion behind a colon for a world that ends there.
/// </summary>
internal static partial class SupplyChecks
{
    private sealed record Deal(string Zone, string Giver, int[] Wants, bool AnyOf, int[] Gives, bool Present);

    /// <summary>Where an item comes from, when it cannot be had now.</summary>
    private sealed record Lead(string Text);

    internal static bool Run(string mode)
    {
        int open = mode.Contains(':') ? int.Parse(mode.Split(':')[1]) : Expansions.PlanesOfPower;
        int before = Expansions.Open;
        Expansions.Set(open);
        try { return Count(open); }
        finally { Expansions.Set(before); }
    }

    private static bool Count(int open)
    {
        var zones = ZonePopulation.Codes.Append("gfaydark").Distinct().Where(z => ZoneExits.Era(z) <= open).Order().ToList();
        var sources = new ConcurrentDictionary<int, string>();
        var leads = new ConcurrentDictionary<int, ConcurrentBag<string>>();
        var deals = new ConcurrentBag<Deal>();
        void Has(int item, string where) { if (item > 0) sources.TryAdd(item, where); }
        void Could(int item, string how) => leads.GetOrAdd(item, _ => []).Add(how);

        Parallel.ForEach(zones, zone =>
        {
            var population = ZonePopulation.Load(zone) ?? ZonePopulation.LoadQuests(zone);
            string scripts = string.Join("\n", QuestScripts.In(zone).Select(QuestScripts.Read));
            var named = Number().Matches(scripts).Select(m => int.Parse(m.Value)).ToHashSet();
            var placed = population.Points.Concat(population.Triggers).SelectMany(p => p.Point!.Group.Entries).Select(e => e.Type).ToHashSet();
            // Greater Faydark has a population of its own, whose creatures are found by name.
            bool Present(int type) => zone == "gfaydark" || placed.Contains(type) || named.Contains(type);

            foreach (var kind in population.Types.Values)
            {
                bool here = Present(kind.Id);
                if (LootTables.Creatures.GetValueOrDefault(kind.Id) is { } creature)
                    foreach (int item in Drops(creature)) if (here) Has(item, $"dropped by {kind.Name} in {zone}"); else Could(item, $"dropped by {kind.Name} in {zone}, who never appears");
                if (here) foreach (var offer in MerchantStock.For(zone, new NpcDef { Id = "supply" }.As(kind, kind.Level))) Has(DroppedItems.NumberOf(offer.Item.Id) ?? 0, $"sold by {kind.Name} in {zone}");
            }
            if (zone == "gfaydark")
            {
                foreach (string name in MerchantStock.Source.Faydark.Keys)
                    foreach (var offer in MerchantStock.For(zone, new NpcDef { Id = "supply", Name = name })) Has(DroppedItems.NumberOf(offer.Item.Id) ?? 0, $"sold by {name} in {zone}");
                foreach (int type in LootTables.InZone(zone))
                    foreach (int item in Drops(LootTables.Creatures[type])) Has(item, $"dropped by {LootTables.Creatures[type].Name} in {zone}");
            }
            foreach (var thing in population.Ground) Has(thing.Item, $"on the ground in {zone}");

            var stage = new QuestChecks.Stage(zone);
            var engine = new QuestEngine(stage);
            var stand = new RehearsalWorld(stage);
            var trial = new QuestEngine(stand, rehearses: true);
            foreach (var kind in stage.Scripted!.Types.Values.ToList())
            {
                string? file = QuestScripts.Find(zone, kind.Id, kind.Name);
                if (file == null && !engine.Registers(kind.Id)) continue;
                var npc = stage.Spawn(kind.Id, 0, new EqPlace(10, 10, 3, 0))!;
                // What a script takes and gives may hang on who asks.
                var seen = new HashSet<string>();
                for (int cls = 1; cls <= 15; cls++)
                {
                    stage.Calling = cls;
                    foreach (var one in trial.Exchanges(npc, stand))
                        if (one.Wants.Length > 0 && seen.Add(one.Key + ">" + string.Join(",", one.Gives.SelectMany(g => g))))
                            deals.Add(new(zone, kind.Name, one.Wants, one.AnyOf, one.Gives.SelectMany(g => g).ToArray(), Present(kind.Id)));
                }
                npc.IsAlive = false;
            }
            foreach (string file in QuestScripts.In(zone))
                foreach (int item in GivenFreely(QuestScripts.Read(file)!)) Has(item, $"given by the script {file}");
        });
        foreach (string file in QuestScripts.In("global"))
            foreach (int item in GivenFreely(QuestScripts.Read(file)!)) Has(item, $"given by the script {file}");
        using (var notes = ZonePopulation.Open("_start", "Quests")!)
            foreach (var note in notes.RootElement.EnumerateArray()) Has(note.GetProperty("item").GetInt32(), "carried by new characters");
        var wild = Forage.Parse(Workshop.Table("Forage.json"));
        foreach (int item in Forage.Common) Has(item, "fished anywhere");
        foreach (string zone in zones)
            foreach (bool fishing in new[] { false, true })
                foreach (var row in wild.Eligible(zone, 300, fishing, open)) if (fishing || row.Weight > 0) Has(row.Item, (fishing ? "fished in " : "foraged in ") + zone);

        var workshop = Workshop.Shared.Value;
        var stations = zones.SelectMany(workshop.Stations).Select(s => s.Type).ToHashSet();
        var recipes = workshop.Open.ToList();
        var bags = workshop.BagTypes;
        var all = deals.ToList();
        for (bool more = true; more;)
        {
            more = false;
            var tools = stations.Concat(bags.Where(b => sources.ContainsKey(b.Key)).SelectMany(b => new[] { b.Key, b.Value })).ToHashSet();
            foreach (var recipe in recipes)
                if (recipe.Containers.Any(tools.Contains) && recipe.Inputs.Keys.All(sources.ContainsKey))
                    foreach (int item in recipe.Success.Keys) more |= sources.TryAdd(item, $"made: {recipe.Name}");
            foreach (var deal in all)
                if (deal.Present && Possible(deal, sources))
                    foreach (int item in deal.Gives) more |= sources.TryAdd(item, $"given by {deal.Giver} in {deal.Zone}");
        }

        foreach (var recipe in recipes)
            foreach (int item in recipe.Success.Keys)
                Could(item, $"made ({recipe.Name})" + string.Concat(recipe.Inputs.Keys.Where(i => !sources.ContainsKey(i)).Select(i => $", lacks {Workshop.Name(i)} {i}")) + (recipe.Containers.Any(c => stations.Contains(c) || bags.Any(b => (b.Key == c || b.Value == c) && sources.ContainsKey(b.Key))) ? "" : ", lacks its tool " + string.Join("/", recipe.Containers)));
        foreach (var recipe in workshop.Book.Recipes.Except(recipes))
            foreach (int item in recipe.Success.Keys) Could(item, $"made ({recipe.Name}), a recipe that is closed: enabled {recipe.Enabled}, from {recipe.From} to {recipe.To}, needs '{recipe.Required}'");
        foreach (var deal in all)
            foreach (int item in deal.Gives) Could(item, $"given by {deal.Giver} in {deal.Zone}{(deal.Present ? "" : ", who never appears")} for {string.Join("+", deal.Wants)}");

        // Several classes hear of the same trade, and some get another reward for it. It is one trade.
        var trades = all.GroupBy(d => $"{d.Zone}|{d.Giver}|{string.Join(",", d.Wants.Order())}|{d.AnyOf}").Select(g => g.First()).ToList();
        var blocked = trades.Where(d => !d.Present || !Possible(d, sources)).ToList();
        foreach (var deal in blocked.OrderBy(d => d.Zone).ThenBy(d => d.Giver))
            GD.Print($"SUPPLY blocked {deal.Zone}: {deal.Giver}{(deal.Present ? "" : " (never appears)")} wants {string.Join(" + ", deal.Wants.Distinct().Select(i => $"{Workshop.Name(i)} {i}{(sources.ContainsKey(i) ? "" : "!")}"))}");
        var missing = blocked.SelectMany(d => d.Wants.Distinct().Where(i => !sources.ContainsKey(i))).GroupBy(i => i).OrderByDescending(g => g.Count()).ToList();
        foreach (var item in missing)
            GD.Print($"SUPPLY missing {item.Key} {Workshop.Name(item.Key)}, {item.Count()} trades: {(leads.TryGetValue(item.Key, out var how) ? string.Join(" | ", how.Distinct().Take(4)) : "no source")}");
        int Era(Deal d) => ZoneExits.Era(d.Zone);
        foreach (var era in trades.GroupBy(Era).OrderBy(g => g.Key))
            GD.Print($"SUPPLY {Expansions.Names[era.Key]}: {era.Count()} trades, {blocked.Count(d => Era(d) == era.Key)} blocked");
        GD.Print($"SUPPLY with everything open up to {Expansions.Names[open]}: {trades.Count} trades in {zones.Count} zones, {blocked.Count} blocked, {missing.Count} items without a source, {sources.Count} items to be had");
        return true;
    }

    private static bool Possible(Deal deal, ConcurrentDictionary<int, string> sources)
        => deal.AnyOf ? deal.Wants.Any(sources.ContainsKey) : deal.Wants.All(sources.ContainsKey);

    private static IEnumerable<int> Drops(LootTables.Creature creature)
        => LootTables.Tables.TryGetValue(creature.Table, out var table) ? table.Groups.Where(g => g.Probability > 0).SelectMany(g => g.Entries).Where(e => e.Chance > 0).Select(e => e.Item) : [];

    /// <summary>What a script hands out or lets a creature carry without taking anything for it.</summary>
    private static IEnumerable<int> GivenFreely(string script)
    {
        var trading = Trading().Matches(script).Select(m => m.Groups[1].Value).Append("event_trade").ToHashSet();
        foreach (string part in Function().Split(script))
        {
            string name = part.Split('(')[0].Trim();
            if (trading.Contains(name)) continue;
            foreach (Match m in Gift().Matches(part)) yield return int.Parse(m.Groups[1].Value);
        }
    }

    [GeneratedRegex(@"\b\d{4,6}\b")]
    private static partial Regex Number();
    [GeneratedRegex(@"Event\.trade\s*,\s*\d+\s*,\s*(\w+)")]
    private static partial Regex Trading();
    [GeneratedRegex(@"^\s*function\s+", RegexOptions.Multiline)]
    private static partial Regex Function();
    [GeneratedRegex(@"(?:SummonCursorItem|SummonItem|AddItem|create_ground_object)\(\s*(\d{4,6})")]
    private static partial Regex Gift();
}

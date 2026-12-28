using System.Collections.Concurrent;
using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Game.Tradeskills;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Makes every trade for real, by many kinds of characters, and looks for things that appear from nowhere or are lost.
/// CAMP_CHECK_QUESTS_ONLY=trades does it with everything open, trades:0 to trades:3 with fewer expansions,
/// and trades:4=file also writes down each trade.
/// </summary>
internal static class QuestTradeChecks
{
    private sealed record Who(int Class, int Race, int Deity, int Level, int Points, int Skill = 200);

    /// <summary>One of each class, race and deity, and those whom somebody likes or hates. Who asks decides what a script offers.</summary>
    private static readonly Who[] Askers =
    [
        .. Enumerable.Range(1, 15).Select(c => new Who(c, 1, 140, 60, 2000)),
        .. new[] { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 128, 130 }.Select(r => new Who(1, r, 140, 60, 2000)),
        .. Enumerable.Range(201, 16).Select(d => new Who(1, 1, d, 60, 2000)),
        new(1, 1, 140, 1, 2000), new(1, 1, 140, 65, 2000), new(1, 1, 140, 60, 0), new(1, 1, 140, 60, -2000), new(1, 1, 140, 60, 2000, 0),
    ];

    /// <summary>
    /// The slaves of Crushbone take a copper before they look for their key. The jars of the Qeynos rats go round between the steps of
    /// one experiment, whose count this check does not reset.
    /// </summary>
    private static readonly string[] Harmless = ["crushbone: an elven slave (58054) with Shackle Key", "crushbone: Retlon Brenclog (58017) with Shackle Key", "qeynos2: Empty Tile (2019) gives", "qeynos2: Velarte Selire (2022) gives"];

    internal sealed record Row(string Zone, int Type, string Name, int[] Wants, bool AnyOf, int Pieces, int Copper, int[] Gives, int GivesCopper, int Xp, int[] Moved, int[] Bound, int[] Spells, string Said);

    internal static bool Run(string mode)
    {
        string[] parts = mode.Split('=');
        int before = Expansions.Open;
        Expansions.Set(parts[0].Contains(':') ? int.Parse(parts[0].Split(':')[1]) : Expansions.PlanesOfPower);
        try
        {
            var errors = new ConcurrentBag<string>();
            var rows = new ConcurrentBag<Row>();
            var zones = ZonePopulation.Codes.Append("gfaydark").Distinct().Where(z => ZoneExits.Era(z) <= Expansions.Open).ToList();
            shared = 0;
            Parallel.ForEach(zones, zone => TryZone(zone, rows, errors));
            if (parts.Length > 1) File.WriteAllLines(parts[1], rows.OrderBy(r => r.Zone, StringComparer.Ordinal).ThenBy(r => r.Type).Select(r => JsonSerializer.Serialize(r)));
            GD.Print($"QUESTS {rows.Count(r => r.Wants.Length + r.Copper > 0)} trades made in {zones.Count} zones, {rows.Count(r => r.Wants.Length + r.Copper == 0)} gifts for mere words, {shared} sets brought by two players");
            return QuestChecks.Report("trades", errors.Where(e => !Harmless.Any(e.StartsWith)).Order().ToList()) == 0;
        }
        finally { Expansions.Set(before); }
    }

    private static int shared;
    private const int Mint = 20000;

    /// <summary>
    /// What turns bought goods into more coins than they cost, through trades, recipes and gifts for words, over and over.
    /// The best merchant prices and the best luck count. CAMP_CHECK_QUESTS_ONLY=loops, or loops:0 to loops:3.
    /// It fails when a recipe earns twenty platinum or more each time.
    /// </summary>
    internal static bool Loops(string mode)
    {
        int before = Expansions.Open;
        Expansions.Set(mode.Split(':') is [_, var era] ? int.Parse(era) : Expansions.PlanesOfPower);
        try
        {
            var zones = ZonePopulation.Codes.Append("gfaydark").Distinct().Where(z => ZoneExits.Era(z) <= Expansions.Open).ToList();
            var rows = new ConcurrentBag<Row>();
            var errors = new ConcurrentBag<string>();
            var unfair = new ConcurrentBag<string>();
            Parallel.ForEach(zones.SelectMany(z => new[] { (z, false), (z, true) }), t => TryZone(t.z, rows, unfair, t.Item2));
            var cost = new Dictionary<int, double>();
            var how = new Dictionary<int, string>();
            bool Cheaper(int item, double price, string from)
            {
                if (cost.TryGetValue(item, out double known) && known <= price + 1e-6) return false;
                (cost[item], how[item]) = (price, from);
                return true;
            }
            const double Best = 1.05;
            foreach (string zone in zones)
            {
                var population = ZonePopulation.Load(zone) ?? ZonePopulation.LoadQuests(zone);
                foreach (var kind in population.Types.Values)
                    foreach (var offer in MerchantStock.For(zone, new NpcDef { Id = "loops" }.As(kind, kind.Level)))
                        if (DroppedItems.NumberOf(offer.Item.Id) is { } number) Cheaper(number, MerchantStock.Asking(offer.Price, Best), $"bought from {kind.Name} in {zone}");
            }
            int Sells(int item) => ItemDatabase.Get(DroppedItems.FindId(item) ?? "") is { IsNoDrop: false } def ? MerchantStock.Paying(def.ValueCopper, Best) : 0;
            var recipes = Workshop.Shared.Value.Open.ToList();
            var deals = rows.Where(r => !r.AnyOf || r.Wants.Length > 0).ToList();
            for (int round = 0, more = 1; more > 0 && round < 40; round++)
            {
                more = 0;
                foreach (var r in recipes)
                    if (r.Inputs.Keys.All(cost.ContainsKey))
                        foreach (var (item, count) in r.Success)
                            if (Cheaper(item, r.Inputs.Sum(i => cost[i.Key] * i.Value) / Math.Max(1, Workshop.Pieces(item, count)), "made: " + r.Name)) more++;
                foreach (var d in deals)
                    if (d.Wants.All(cost.ContainsKey))
                        foreach (int item in d.Gives.Distinct())
                            if (Cheaper(item, Math.Max(0, d.Wants.Sum(i => cost[i]) + d.Copper - d.GivesCopper), $"given by {d.Name} in {d.Zone}")) more++;
            }
            int found = 0;
            foreach (var d in deals.Where(d => d.Wants.All(cost.ContainsKey)).OrderBy(d => d.Zone, StringComparer.Ordinal).ThenBy(d => d.Type).DistinctBy(d => (d.Zone, d.Type, string.Join(",", d.Wants), string.Join(",", d.Gives), d.GivesCopper)))
            {
                double spent = d.Wants.Sum(i => cost[i]) + d.Copper, gained = d.GivesCopper + d.Gives.Sum(i => (double)Sells(i));
                if (gained <= spent && !(spent < 100 && d.Xp > 0)) continue;
                found++;
                GD.Print($"LOOP {d.Zone}: {d.Name} ({d.Type}) takes {spent:0} copper of {string.Join(" + ", d.Wants.Select(i => $"{QuestRecord.NameOf(i)} {i} ({how[i]})"))}{(d.Wants.Length == 0 ? "words: " + d.Said.Split(" >> ")[0] : "")}, gives {gained:0} copper ({d.GivesCopper} coins, {string.Join(" + ", d.Gives.Select(i => $"{QuestRecord.NameOf(i)} {i}"))}) and {d.Xp} experience");
            }
            foreach (var r in recipes.Where(r => r.Inputs.Keys.All(cost.ContainsKey)))
            {
                double spent = r.Inputs.Sum(i => cost[i.Key] * i.Value), gained = r.Success.Sum(i => (double)Sells(i.Key) * Workshop.Pieces(i.Key, i.Value));
                if (gained <= spent) continue;
                found++;
                if (gained - spent >= Mint) errors.Add($"recipe {r.Name} ({r.Id}) turns {spent:0} copper of bought goods into {gained:0}");
                GD.Print($"LOOP recipe {r.Name} ({r.Id}) takes {spent:0} copper of {string.Join(" + ", r.Inputs.Select(i => $"{i.Value} {QuestRecord.NameOf(i.Key)} ({how[i.Key]})"))}, sells for {gained:0}");
            }
            GD.Print($"LOOPS {found} ways to more coins or experience than they cost, {cost.Count} items to be had for coins, everything open up to {Expansions.Names[Expansions.Open]}");
            return QuestChecks.Report("loops", errors.Order().ToList()) == 0;
        }
        finally { Expansions.Set(before); }
    }

    private static void Take(QuestChecks.Stage stage, Who who)
        => (stage.Calling, stage.Kin, stage.Faith, stage.Grown, stage.Points, stage.Skill) = (who.Class, who.Race, who.Deity, who.Level, who.Points, who.Skill);

    private static void TryZone(string zone, ConcurrentBag<Row> rows, ConcurrentBag<string> errors, bool lucky = false)
    {
        var stage = new QuestChecks.Stage(zone);
        var engine = new QuestEngine(stage);
        var stand = new RehearsalWorld(stage);
        var trial = new QuestEngine(stand, rehearses: true);
        // Rewards are often picked by chance. Here the first one always wins, so that two tries can be compared.
        engine.Lua.DoString(lucky ? "math.random = function(a, b) if a == nil then return 0.999 elseif b == nil then return a else return b end end" : "math.random = function(a, b) if a == nil then return 0 elseif b == nil then return 1 else return a end end");

        void Reset()
        {
            stage.Pack.Clear(); stage.Said.Clear(); stage.Moved.Clear(); stage.Spells.Clear(); stage.Bound.Clear();
            (stage.Copper, stage.Xp, stage.Went, stage.Percent) = (0, 0, 0, 0);
            stage.Memory.Marks.Clear(); stage.Memory.Zones.Clear(); stage.Memory.Keys.Clear();
        }

        var entries = stage.Scripted!.Points.Concat(stage.Scripted.Triggers).SelectMany(p => p.Point!.Group.Entries).ToLookup(e => e.Type);
        foreach (var kind in stage.Scripted.Types.Values.ToList())
        {
            // Not here before its expansion opens.
            if (entries[kind.Id].Any() && !entries[kind.Id].Any(e => Expansions.Has(e.Opens))) continue;
            string? file = QuestScripts.Find(zone, kind.Id, kind.Name);
            if (file == null && !engine.Registers(kind.Id)) continue;
            // Most scripts treat everybody the same, and those need only one to ask.
            string script = file != null ? QuestScripts.Read(file)! : "Encounter";
            if (!script.Contains("event_say") && !script.Contains("event_trade") && file != null) continue;
            var askers = Askers.Where(a => a == Askers[0]
                || (a.Class != 1 && script.Contains("Class")) || (a.Race != 1 && script.Contains("Race")) || (a.Deity != 140 && script.Contains("Deity"))
                || (a.Level != 60 && script.Contains("Level")) || (a.Points != 2000 && script.Contains("Faction")) || (a.Skill != 200 && script.Contains("Skill"))).ToList();
            var asked = new Dictionary<string, (Who Who, Exchange Offer)>();
            var npc = stage.Spawn(kind.Id, 0, new EqPlace(10, 10, 3, 0))!;
            foreach (var who in askers)
            {
                Take(stage, who);
                foreach (var one in trial.Exchanges(npc, stand))
                    if (!asked.TryGetValue(one.Key, out var known) || !known.Offer.Rewards && one.Rewards) asked[one.Key] = (who, one);
            }
            void Dismiss() { engine.Leave(npc); foreach (var n in stage.Living.ToList()) { engine.Leave(n); n.IsAlive = false; } }

            // Every try begins with a fresh creature and a player who has done nothing yet.
            bool Try(Who who, IReadOnlyList<int> items, int copper)
            {
                Dismiss();
                Take(stage, who);
                npc = stage.Spawn(kind.Id, 0, new EqPlace(10, 10, 3, 0))!;
                engine.Fire(npc, "spawn");
                Reset();
                bool taken = engine.Trade(npc, items, copper);
                engine.Tick(.01f);
                return taken;
            }
            string List(IEnumerable<int> items) => string.Join(" + ", items.GroupBy(i => i).OrderBy(g => g.Key).Select(g => $"{(g.Count() > 1 ? g.Count() + " " : "")}{QuestRecord.NameOf(g.Key)} {g.Key}"));

            foreach (var (who, offer) in asked.Values)
            {
                string name = $"{zone}: {kind.Name} ({kind.Id})";
                int[] whole = offer.AnyOf ? Enumerable.Repeat(offer.Wants[0], offer.Pieces).ToArray() : offer.Wants;
                bool taken = Try(who, whole, offer.Copper);
                var gives = stage.Pack.ToList();
                int coin = stage.Copper;
                bool did = taken || gives.Count > 0 || stage.Xp > 0 || stage.Percent > 0 || stage.Went > 0 || stage.Spells.Count > 0 || stage.Memory.Marks.Count + stage.Memory.Zones.Count + stage.Memory.Keys.Count > 0;
                rows.Add(new(zone, kind.Id, kind.Name, whole, offer.AnyOf, offer.Pieces, offer.Copper, [.. gives], coin, stage.Xp + stage.Percent, [stage.Went], [.. stage.Bound], [.. stage.Spells], string.Join(" ", stage.Said)));
                if (!did) errors.Add($"{name} takes {List(whole)} and does nothing");
                var promised = offer.Gives.SelectMany(g => g).ToHashSet();
                foreach (int item in whole.Distinct().Where(i => gives.Contains(i) && !promised.Contains(i)))
                    errors.Add($"{name} gives {List([item])} back with the reward {List(gives)}");
                if (offer.Rewards && offer.Gives.Count > 0 && gives.Count == 0 && coin == 0) errors.Add($"{name} should give {List(promised)} for {List(whole)} and gives nothing");

                // One piece short, or a copper short: the creature keeps what the set needs, all else comes back, and nothing is given for it.
                if (whole.Length > 1)
                    foreach (int skip in whole.Distinct())
                    {
                        var part = whole.ToList();
                        part.Remove(skip);
                        Try(who, part, offer.Copper);
                        Fair(part, offer.Copper, $"{name} without {List([skip])}");
                        if (stage.Copper != offer.Copper || asked.Values.Any(o => Fits(o.Offer, part))) continue;
                        if (!offer.Pools && offer.Wants.Length > 1 && npc.Holding.Count > 0 && !asked.Values.Any(o => o.Offer.Pools)) errors.Add($"{name} wants it from one hand and keeps {List(npc.Holding)}");
                        if (npc.Holding.Count == 0) continue;
                        Interlocked.Increment(ref shared);
                        // Somebody else brings the last piece, and gets what one player gets for all of it.
                        stage.Pack.Clear(); stage.Said.Clear(); stage.Moved.Clear(); stage.Spells.Clear(); stage.Bound.Clear();
                        (stage.Copper, stage.Xp, stage.Went, stage.Percent) = (0, 0, 0, 0);
                        stage.Memory.Marks.Clear(); stage.Memory.Zones.Clear(); stage.Memory.Keys.Clear();
                        var held = npc.Holding.ToList();
                        var rest = whole.ToList();
                        foreach (int item in held) rest.Remove(item);
                        engine.Trade(npc, rest, offer.Copper);
                        if (!stage.Pack.Order().SequenceEqual(gives.Order()) || stage.Copper != coin || npc.Holding.Count > 0)
                            errors.Add($"{name}: one brings {List(held)}, another {List(rest)}: gives {List(stage.Pack)} and {stage.Copper} copper instead of {List(gives)} and {coin}, holds {List(npc.Holding)}");
                    }
                if (offer.Copper > 0 && whole.Length > 0) { Try(who, whole, offer.Copper - 1); Fair(whole, offer.Copper - 1, $"{name} with a copper too little"); }
                // Something it has no use for on top.
                if (whole.Length is > 0 and < 4)
                {
                    Try(who, [.. whole, Stranger], offer.Copper + 7);
                    if (stage.Pack.Count(i => i == Stranger) != 1) errors.Add($"{name} with {List(whole)} and something else: that came back {stage.Pack.Count(i => i == Stranger)} times");
                    if (!offer.AnyOf && offer.Copper + 7 < stage.Copper - coin) errors.Add($"{name} with {List(whole)}: {stage.Copper - coin} copper of 7 too many came back");
                    if (stage.Copper < coin) errors.Add($"{name} with {List(whole)}: gave {stage.Copper} copper instead of {coin} when something else came along");
                }
                // More than one set at a time, and one piece more than a set.
                foreach (int n in offer.AnyOf ? Enumerable.Range(1, 4) : whole.Length is 1 or 2 ? Enumerable.Range(2, 4 / whole.Length - 1).Select(i => i * whole.Length) : [])
                {
                    var many = Enumerable.Range(0, n).Select(i => whole[i % whole.Length]).ToList();
                    Try(who, many, offer.Copper);
                    int sets = 0, spare = stage.Pack.Count(i => whole.Contains(i) && !promised.Contains(i)) + npc.Holding.Count;
                    if (gives.Count > 0) sets = (stage.Pack.Count - spare + npc.Holding.Count) / gives.Count;
                    else if (coin > 0) sets = stage.Copper / coin;
                    else sets = (n - spare) / whole.Length;
                    if (promised.Overlaps(whole)) continue;
                    if (sets * whole.Length + spare > n) errors.Add($"{name} with {n} of {List(whole)}: {sets} rewards and {spare} back");
                    if (sets * whole.Length + spare < n) errors.Add($"{name} with {n} of {List(whole)}: {n - sets * whole.Length - spare} lost");
                }

                void Fair(IReadOnlyList<int> gave, int paid, string what)
                {
                    var (back, had) = (stage.Pack.Concat(npc.Holding).Order().ToList(), gave.Order().ToList());
                    // Part of one trade can be the whole of another.
                    if (asked.Values.Any(o => Fits(o.Offer, gave))) return;
                    if (!back.SequenceEqual(had)) errors.Add($"{what}: got {List(gave)}, gave back or kept {List(back)}");
                    if (stage.Copper != paid) errors.Add($"{what}: got {paid} copper, gave {stage.Copper}");
                    if (stage.Xp > 0) errors.Add($"{what}: gave {stage.Xp} experience");
                }
            }

            // Words alone. A script listens for all of them at once.
            var heard = new Dictionary<string, Who>();
            foreach (var who in askers)
            {
                Take(stage, who);
                trial.Answer(npc, "Hail, " + kind.Name, stand);
                foreach (string cue in trial.Cues) heard.TryAdd(cue, who);
                // A greeting ends the script's search, and words that nobody knows go through all of it.
                trial.Answer(npc, "xyzzy", stand);
                heard.TryAdd("Hail, " + kind.Name, who);
                foreach (string cue in trial.Cues) heard.TryAdd(cue, who);
            }
            var told = new HashSet<string>();
            foreach (string words in heard.Keys)
                foreach (var who in askers)
                {
                    Take(stage, who);
                    Dismiss();
                    npc = stage.Spawn(kind.Id, 0, new EqPlace(10, 10, 3, 0))!;
                    Reset();
                    engine.Say(npc, words);
                    if (stage.Pack.Count + stage.Copper + stage.Xp + stage.Went + stage.Bound.Count + stage.Spells.Count == 0) continue;
                    if (told.Add($"{string.Join(",", stage.Pack)}|{stage.Copper}|{stage.Went}|{string.Join(",", stage.Bound)}|{string.Join(",", stage.Spells)}"))
                        rows.Add(new(zone, kind.Id, kind.Name, [], false, 0, 0, [.. stage.Pack], stage.Copper, stage.Xp, [stage.Went], [.. stage.Bound], [.. stage.Spells], words + " >> " + string.Join(" ", stage.Said)));
                }
            Dismiss();
        }
        foreach (int type in stage.Unknown.Order()) errors.Add($"{zone}: a script calls creature {type}, whom nobody knows");
    }

    /// <summary>A cloth cap, which nobody wants.</summary>
    private const int Stranger = 1001;

    private static bool Fits(Exchange offer, IReadOnlyList<int> gave)
        => offer.AnyOf ? gave.Count(offer.Wants.Contains) >= offer.Pieces : offer.Wants.GroupBy(i => i).All(g => gave.Count(i => i == g.Key) >= g.Count());
}

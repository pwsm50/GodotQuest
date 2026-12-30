using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Game.Tradeskills;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Looks for the quests that nobody can finish: trades for which some item has no source in the game.
/// CAMP_CHECK_QUESTS_ONLY=supply counts them, with the number of an expansion behind a colon for a world that ends there.
/// CAMP_CHECK_QUESTS_ONLY=supply:gear=<file> writes ItemSources.json, the gear that test players may wear.
/// CAMP_CHECK_QUESTS_ONLY=later:<zone> opens every expansion while the zone runs, alone and on a server, and looks at who comes.
/// </summary>
internal static partial class SupplyChecks
{
    private sealed record Deal(string Zone, string Giver, int[] Wants, bool AnyOf, int[] Gives, bool Present);

    /// <summary>Where an item comes from, when it cannot be had now.</summary>
    private sealed record Lead(string Text);

    internal static bool Run(string mode)
    {
        if (mode.StartsWith("supply:gear=")) return WriteSources(mode[(mode.IndexOf('=') + 1)..]);
        int open = mode.Contains(':') ? int.Parse(mode.Split(':')[1]) : Expansions.PlanesOfPower;
        int before = Expansions.Open;
        Expansions.Set(open);
        try { return Count(open); }
        finally { Expansions.Set(before); }
    }

    /// <summary>For everything that can be worn and had: the first expansion that has it, and the lowest level of an ordinary creature that drops it
    /// with each expansion open, 0 when only a raid boss, a quest, a craft or a merchant has it.</summary>
    private static bool WriteSources(string file)
    {
        int before = Expansions.Open;
        var found = new SortedDictionary<int, int[]>();
        try
        {
            for (int open = Expansions.Classic; open <= Expansions.PlanesOfPower; open++)
            {
                Expansions.Set(open);
                var dropped = new ConcurrentDictionary<int, int>();
                var had = new HashSet<int>();
                Count(open, had, dropped);
                foreach (int item in had.Where(i => DroppedItems.FindId(i) is { } id && ItemDatabase.Get(id) is { Kind: not ItemKind.Other, IsNoRent: false }))
                {
                    if (!found.TryGetValue(item, out var row)) found[item] = row = [open, 0];
                    if (row[1] == 0) row[1] = dropped.GetValueOrDefault(item);
                }
            }
        }
        finally { Expansions.Set(before); }
        File.WriteAllText(file, "{\n" + string.Join(",\n", found.Select(f => $"\"{f.Key}\":[{f.Value[0]},{f.Value[1]}]")) + "\n}\n");
        GD.Print($"SUPPLY wrote {found.Count} items: {string.Join(", ", found.Values.GroupBy(r => r[0]).OrderBy(g => g.Key).Select(g => $"{g.Count()} {Expansions.Names[g.Key]}"))}");
        return found.Count > 0;
    }

    // ---- whether the later creatures come, CAMP_CHECK_QUESTS_ONLY=later:<zone>
    internal static void Close() => Expansions.Set(Expansions.Classic);

    internal static bool RunAlone(GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        game.Character.DebugUnkillable = true;
        world.Player!.TeleportTo(new Vector3(0, 3000, 0));
        Come(new(game, dt => { game.TickForTest(dt, 1); if (!world.Player.IsDead) world.Player.TeleportTo(new Vector3(0, 3000, 0)); }, errors), world.ZoneCode, "alone");
        return QuestChecks.Report(world.ZoneCode, errors) == 0;
    }

    internal static async Task<bool> RunServedAsync(Node host, CmdLineOptions opts, string cache, string assets, string zone)
    {
        var errors = new List<string>();
        var folder = Directory.CreateTempSubdirectory("eq-later-");
        try
        {
            Close();
            long told = 0;
            var shared = await SharedZone.OpenAsync(host, opts, cache, assets, zone, folder.FullName, (_, data, _) => told += data.Length);
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
            foreach (ushort id in new ushort[] { 1, 2 })
                shared.Join(id, new PlayerLook("Player" + (id == 1 ? "a" : "b"), (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 60), new PlayerMove(0, 0, 3000, 0, 0, 0, 100));
            Come(new(shared.Game, dt => shared.Tick(dt), errors), zone, "on a server");
            if (told == 0) errors.Add("the players were told nothing");
            shared.Drop();
        }
        finally { folder.Delete(true); }
        return QuestChecks.Report(zone, errors) == 0;
    }

    /// <summary>Opens every expansion while the zone runs, and looks at who comes and what they carry.</summary>
    private static void Come(BattleChecks.Field field, string zone, string where)
    {
        var population = ZonePopulation.Load(zone)!;
        var late = population.Points.SelectMany(p => p.Point!.Group.Entries).Where(e => e.Opens > Expansions.Classic && e.Type != 0).Select(e => e.Type).ToHashSet();
        List<SpawnedNpc> Here() => field.All([.. late]);
        var laid = population.Ground.Where(g => g.Opens > Expansions.Classic).Select(g => g.Item).ToHashSet();
        field.Pass(5);
        field.Check(late.Count + laid.Count > 0, "nobody comes later to this zone");
        foreach (var npc in Here()) field.Check(false, $"{npc.Name} is there before its expansion");
        int Lying() => field.Engine.World.Ground.Count(g => laid.Contains(g.Item));
        int always = population.Ground.Where(g => g.Opens == Expansions.Classic && laid.Contains(g.Item)).Sum(g => g.Count);
        int all = always + population.Ground.Where(g => g.Opens > Expansions.Classic).Sum(g => g.Count);
        field.Check(Lying() == always, "things of a later expansion lie on the ground");
        Expansions.Set(Expansions.PlanesOfPower);
        // Those who take turns at the same places count as one. Where others stand already, nobody new comes before a death.
        var turns = population.Points.Where(p => p.Point!.Group.Entries.All(e => late.Contains(e.Type))).Select(p => p.Point!.Group.Entries.Where(e => late.Contains(e.Type)).Select(e => e.Type).ToArray()).Where(t => t.Length > 0).ToList();
        field.Pass(30);
        field.Until(() => turns.All(t => field.All(t).Count > 0), 3600);
        foreach (var t in turns) field.Check(field.All(t).Count > 0, $"{population.Types[t[0]].Name} did not come within an hour");
        int carried = 0;
        foreach (var npc in Here())
        {
            field.Check(npc.MaxHp > 0 && npc.Def.Level > 0, $"{npc.Name} has no strength");
            if (npc.Name.StartsWith("Guard ")) field.Check(npc.Def.Kind == NpcKind.Guard && npc.Def.IsAttackable, $"{npc.Name} is no guard, see Guards.json");
            var brings = QuestSupply.Drops(field.Engine.World.TypeOf(npc)).SelectMany(g => g.Entries).Select(e => e.Item).ToHashSet();
            carried += Enumerable.Range(1, 400).Count(seed => LootTables.Roll(zone, npc.Def, new Random(seed)).Drops.Any(d => brings.Contains(DroppedItems.NumberOf(d.Id) ?? 0)));
        }
        field.Check(carried > 0 || QuestSupply.In(zone)?.GetProperty("points").GetArrayLength() is not > 0, "none of them ever drops what they came for");
        int lying = Lying(), came = Here().Count;
        field.Check(lying == all, $"{lying} of {all} things lie on the ground");
        // The host closes it all again.
        double minutes = field.Clock / 60;
        Expansions.Set(Expansions.Classic);
        field.Pass(60);
        foreach (var npc in Here()) field.Check(false, $"{npc.Name} stays after its expansion was closed");
        field.Check(Lying() == always, "things of a closed expansion still lie on the ground");
        GD.Print($"LATER {zone} {where}: {late.Count} kinds, {came} came after {minutes:0} minutes, {carried} of {came * 400} rolls held what quests want, {lying} things lay on the ground");
    }

    /// <param name="had">Takes everything that has a source.</param>
    /// <param name="dropped">Takes the lowest level of an ordinary creature that drops an item.</param>
    private static bool Count(int open, HashSet<int>? had = null, ConcurrentDictionary<int, int>? dropped = null)
    {
        var zones = ZonePopulation.Codes.Append("gfaydark").Distinct().Where(z => ZoneExits.Era(z) <= open).Order().ToList();
        var sources = new ConcurrentDictionary<int, string>();
        var leads = new ConcurrentDictionary<int, ConcurrentBag<string>>();
        var deals = new ConcurrentBag<Deal>();
        // Trades that hang on something that came before, such as a skill or an earlier step, read from the script's text.
        var written = new ConcurrentBag<Deal>();
        var absent = new ConcurrentBag<string>();
        void Has(int item, string where) { if (item > 0) sources.TryAdd(item, where); }
        void Could(int item, string how) => leads.GetOrAdd(item, _ => []).Add(how);

        Parallel.ForEach(zones, zone =>
        {
            var population = ZonePopulation.Load(zone) ?? ZonePopulation.LoadQuests(zone);
            string scripts = string.Join("\n", QuestScripts.In(zone).Select(QuestScripts.Read));
            var named = Number().Matches(scripts).Select(m => int.Parse(m.Value)).ToHashSet();
            var placed = population.Points.Concat(population.Triggers).SelectMany(p => p.Point!.Group.Entries).Where(e => Expansions.Has(e.Opens)).Select(e => e.Type).ToHashSet();
            // Those whose place belongs to a closed expansion are not here, although scripts name them.
            var closed = population.Points.Concat(population.Triggers).SelectMany(p => p.Point!.Group.Entries).Where(e => !Expansions.Has(e.Opens)).Select(e => e.Type).ToHashSet();
            // Greater Faydark has a population of its own, whose creatures are found by name.
            bool Present(int type) => placed.Contains(type) || !closed.Contains(type) && (zone == "gfaydark" || named.Contains(type));

            foreach (var kind in population.Types.Values)
            {
                bool here = Present(kind.Id);
                if (here && !kind.Raid && kind.Level > 0) foreach (int item in LootTables.Possible(zone, Kind(kind))) dropped?.AddOrUpdate(item, kind.Level, (_, low) => Math.Min(low, kind.Level));
                foreach (int item in LootTables.Possible(zone, Kind(kind))) if (here) Has(item, $"dropped by {kind.Name} in {zone}"); else Could(item, $"dropped by {kind.Name} in {zone}, who never appears");
                if (here) foreach (var offer in MerchantStock.For(zone, Kind(kind))) Has(DroppedItems.NumberOf(offer.Item.Id) ?? 0, $"sold by {kind.Name} in {zone}");
            }
            if (zone == "gfaydark")
            {
                foreach (string name in MerchantStock.Source.Faydark.Keys)
                    foreach (var offer in MerchantStock.For(zone, new NpcDef { Id = "supply", Name = name })) Has(DroppedItems.NumberOf(offer.Item.Id) ?? 0, $"sold by {name} in {zone}");
                foreach (int type in LootTables.InZone(zone))
                    if (LootTables.Creatures[type] is var other)
                        foreach (int item in LootTables.Possible(zone, new NpcDef { Id = "supply", Name = other.Name, Level = other.MinLevel }))
                        {
                            Has(item, $"dropped by {other.Name} in {zone}");
                            dropped?.AddOrUpdate(item, other.MinLevel, (_, low) => Math.Min(low, other.MinLevel));
                        }
            }
            foreach (var thing in population.Ground.Where(g => Expansions.Has(g.Opens))) Has(thing.Item, $"on the ground in {zone}");

            var stage = new QuestChecks.Stage(zone);
            var engine = new QuestEngine(stage);
            var stand = new RehearsalWorld(stage);
            var trial = new QuestEngine(stand, rehearses: true);
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var kind in stage.Scripted!.Types.Values.ToList())
            {
                string? file = QuestScripts.Find(zone, kind.Id, kind.Name);
                if (file == null && !engine.Registers(kind.Id) || closed.Contains(kind.Id) && !Present(kind.Id)) continue;
                if (file != null && Present(kind.Id)) used.Add(file);
                var npc = stage.Spawn(kind.Id, 0, new EqPlace(10, 10, 3, 0))!;
                // What a script takes and gives may hang on who asks.
                var seen = new HashSet<string>();
                for (int cls = 1; cls <= 15; cls++)
                {
                    stage.Calling = cls;
                    foreach (var one in trial.Exchanges(npc, stand))
                        if (seen.Add(one.Key + ">" + string.Join(",", one.Gives.SelectMany(g => g))))
                            deals.Add(new(zone, kind.Name, one.Wants, one.AnyOf, one.Gives.SelectMany(g => g).ToArray(), Present(kind.Id)));
                }
                npc.IsAlive = false;
            }
            foreach (string file in QuestScripts.In(zone))
            {
                string script = Comment().Replace(QuestScripts.Read(file)!, "");
                // Everything but the creatures' own scripts runs whenever the zone does.
                bool runs = used.Contains(file) || file.Contains("/encounters/") || file.EndsWith("/player");
                foreach (int item in GivenFreely(script)) if (runs) Has(item, $"given by the script {file}"); else Could(item, $"given by the script {file}, whose creature is not here");
                foreach (var (wants, gives) in Written(script)) written.Add(new(zone, file, wants, false, gives, runs));
                if (!runs && script.Contains("check_turn_in")) absent.Add(file);
            }
        });
        foreach (string file in QuestScripts.In("global"))
            foreach (int item in GivenFreely(Comment().Replace(QuestScripts.Read(file)!, ""))) Has(item, $"given by the script {file}");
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
        var conjured = Conjured().ToList();
        var brought = Brought().ToList();
        var all = deals.ToList();
        for (bool more = true; more;)
        {
            more = false;
            var tools = stations.Concat(bags.Where(b => sources.ContainsKey(b.Key)).SelectMany(b => new[] { b.Key, b.Value })).ToHashSet();
            foreach (var recipe in recipes)
                if (recipe.Containers.Any(tools.Contains) && recipe.Inputs.Keys.All(sources.ContainsKey))
                    foreach (int item in recipe.Success.Keys) more |= sources.TryAdd(item, $"made: {recipe.Name}");
            foreach (var (spell, needs, makes) in conjured)
                if (needs.All(sources.ContainsKey))
                    foreach (int item in makes) more |= sources.TryAdd(item, $"conjured: {spell}");
            foreach (var (item, makes) in brought)
                if (sources.ContainsKey(item))
                    foreach (int made in makes) more |= sources.TryAdd(made, $"brought by {Workshop.Name(item)}");
            foreach (var deal in all.Concat(written))
                if (deal.Present && Possible(deal, sources))
                    foreach (int item in deal.Gives) more |= sources.TryAdd(item, $"given by {deal.Giver} in {deal.Zone}");
        }

        if (had != null) { had.UnionWith(sources.Keys); return true; }

        foreach (var recipe in recipes)
            foreach (int item in recipe.Success.Keys)
                Could(item, $"made ({recipe.Name})" + string.Concat(recipe.Inputs.Keys.Where(i => !sources.ContainsKey(i)).Select(i => $", lacks {Workshop.Name(i)} {i}")) + (recipe.Containers.Any(c => stations.Contains(c) || bags.Any(b => (b.Key == c || b.Value == c) && sources.ContainsKey(b.Key))) ? "" : ", lacks its tool " + string.Join("/", recipe.Containers)));
        foreach (var recipe in workshop.Book.Recipes.Except(recipes))
            foreach (int item in recipe.Success.Keys) Could(item, $"made ({recipe.Name}), a recipe that is closed: enabled {recipe.Enabled}, from {recipe.From} to {recipe.To}, needs '{recipe.Required}'");
        foreach (var (spell, needs, makes) in conjured)
            foreach (int item in makes) Could(item, $"conjured ({spell}), lacks {string.Join(", ", needs.Where(i => !sources.ContainsKey(i)).Select(Workshop.Name))}");
        foreach (var deal in all.Concat(written))
            foreach (int item in deal.Gives) Could(item, $"given by {deal.Giver} in {deal.Zone}{(deal.Present ? "" : ", who never appears")} for {string.Join("+", deal.Wants)}");

        // Several classes hear of the same trade, and some get another reward for it. It is one trade.
        var trades = all.Where(d => d.Wants.Length > 0).GroupBy(d => $"{d.Zone}|{d.Giver}|{string.Join(",", d.Wants.Order())}|{d.AnyOf}").Select(g => g.First()).ToList();
        var blocked = trades.Where(d => !d.Present || !Possible(d, sources)).ToList();
        foreach (var deal in blocked.OrderBy(d => d.Zone).ThenBy(d => d.Giver))
            GD.Print($"SUPPLY blocked {deal.Zone}: {deal.Giver}{(deal.Present ? "" : " (never appears)")} wants {string.Join(" + ", deal.Wants.Distinct().Select(i => $"{Workshop.Name(i)} {i}{(sources.ContainsKey(i) ? "" : "!")}"))}");
        var missing = blocked.SelectMany(d => d.Wants.Distinct().Where(i => !sources.ContainsKey(i))).GroupBy(i => i).OrderByDescending(g => g.Count()).ToList();
        foreach (var item in missing)
            GD.Print($"SUPPLY missing {item.Key} {Workshop.Name(item.Key)}, {item.Count()} trades: {(leads.TryGetValue(item.Key, out var how) ? string.Join(" | ", how.Distinct().Take(4)) : "no source")}");
        foreach (string file in absent.Order()) GD.Print($"SUPPLY absent {file}");
        int Era(Deal d) => ZoneExits.Era(d.Zone);
        foreach (var era in trades.GroupBy(Era).OrderBy(g => g.Key))
            GD.Print($"SUPPLY {Expansions.Names[era.Key]}: {era.Count()} trades, {blocked.Count(d => Era(d) == era.Key)} blocked");
        GD.Print($"SUPPLY with everything open up to {Expansions.Names[open]}: {trades.Count} trades in {zones.Count} zones, {blocked.Count} blocked, {missing.Count} items without a source, {sources.Count} items to be had");
        return true;
    }

    private static NpcDef Kind(CreatureType kind) => new NpcDef { Id = "supply" }.As(kind, kind.Level);

    private static bool Possible(Deal deal, ConcurrentDictionary<int, string> sources)
        => deal.AnyOf && deal.Wants.Length > 0 ? deal.Wants.Any(sources.ContainsKey) : deal.Wants.All(sources.ContainsKey);

    /// <summary>What a script hands out or lets a creature carry without taking anything for it.</summary>
    private static IEnumerable<int> GivenFreely(string script)
    {
        var trading = Trading().Matches(script).Select(m => m.Groups[1].Value).Append("event_trade").ToHashSet();
        foreach (string part in Function().Split(script))
            if (!trading.Contains(part.Split('(')[0].Trim()))
                foreach (Match gift in Gift().Matches(part))
                    foreach (Match m in Number().Matches(gift.Value)) yield return int.Parse(m.Value);
    }

    /// <summary>Each trade in a script's text, with what follows it up to the next one.</summary>
    private static IEnumerable<(int[] Wants, int[] Gives)> Written(string script)
    {
        foreach (string part in script.Split("check_turn_in(").Skip(1))
        {
            int[] wants = Wanted().Matches(part.Split(')')[0]).Select(m => int.Parse(m.Groups[1].Value)).ToArray();
            int[] gives = Gift().Matches(part).SelectMany(g => Number().Matches(g.Value)).Select(m => int.Parse(m.Value)).ToArray();
            if (gives.Length > 0) yield return (wants, gives);
        }
        // The armor smiths of Velious keep theirs in lists.
        foreach (Match m in Smith().Matches(script)) yield return ([], [int.Parse(m.Groups[1].Value)]);
    }

    /// <summary>What players conjure, with what the spell uses up.</summary>
    private static IEnumerable<(string Spell, int[] Needs, int[] Makes)> Conjured()
        => from ability in AbilityDatabase.All
           where ability.IsOpen && ability.Spell != null
           let makes = ability.Spell.Effects.Where(e => e.Kind == 32).Select(e => e.Base).ToArray()
           where makes.Length > 0
           select (ability.Name, SpellReagents.Of(ability).Select(n => n.Item.EqNumber).ToArray(), makes);

    /// <summary>What items bring forth when they are used or strike.</summary>
    private static IEnumerable<(int Item, int[] Makes)> Brought()
        => from item in ItemDatabase.All
           let number = DroppedItems.NumberOf(item.Id) ?? 0
           where number > 0
           let makes = new[] { item.Click?.SpellId ?? 0, item.Proc?.SpellId ?? 0 }.Where(s => s > 0).Select(s => ItemSpells.Get(s)).Where(s => s != null)
               .SelectMany(s => s!.Effects).Where(e => e.Kind == 32).Select(e => e.Base).ToArray()
           where makes.Length > 0
           select (number, makes);

    [GeneratedRegex(@"\b\d{4,6}\b")]
    private static partial Regex Number();
    [GeneratedRegex(@"Event\.trade\s*,\s*\d+\s*,\s*(\w+)")]
    private static partial Regex Trading();
    [GeneratedRegex(@"^\s*function\s+", RegexOptions.Multiline)]
    private static partial Regex Function();
    [GeneratedRegex(@"(?:SummonCursorItem|SummonItem|AddItem|create_ground_object|QuestReward|ChooseRandom)\([^\n]*|contract = \d+")]
    private static partial Regex Gift();
    [GeneratedRegex(@"item[1-4]\s*=\s*(\d{4,6})")]
    private static partial Regex Wanted();
    [GeneratedRegex(@"quest_helper:\w+\([\w.]+,\s*(\d+)\)")]
    private static partial Regex Smith();
    [GeneratedRegex(@"--.*$", RegexOptions.Multiline)]
    private static partial Regex Comment();
}

using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;

namespace CampCheck.Game.Content;

/// <summary>One of those who can come up in a place. Mob is null when nothing does.</summary>
/// <param name="Low">Percent of all times that something comes up here, at the hour when it is least likely.</param>
/// <param name="Hours">When it can come up, or empty for always.</param>
/// <param name="Opens">The closed expansion that it waits for, or 0.</param>
internal sealed record Occupant(CatalogMob? Mob, string Name, double Low, double High, string Hours, int Opens = 0);

/// <summary>A place where a creature comes up, in EverQuest's own coordinates. Known is false for our own estimates.</summary>
internal sealed record SpawnSpot(NpcDef Def, bool Known, RoamPathDef? Route)
{
    /// <summary>As /loc shows it: Y, X, Z.</summary>
    internal string Loc => $"{Def.EqY:0}, {Def.EqX:0}, {Def.EqZ:0}";
}

/// <summary>Places that follow the same rules: who comes up, how often and when.</summary>
internal sealed class SpawnSet
{
    public List<SpawnSpot> Spots { get; } = [];
    public List<Occupant> Occupants { get; init; } = [];
    public Occupant? Self { get; init; }
    public IEnumerable<Occupant> Placeholders => Occupants.Where(o => o != Self);
    /// <summary>Seconds from its death until the place rolls again. Equal without a variance, zero when an event decides.</summary>
    public float Soonest { get; init; }
    public float Latest { get; init; }
    /// <summary>The same after somebody else has died there, when that differs.</summary>
    public float OtherSoonest { get; init; }
    public float OtherLatest { get; init; }
    /// <summary>What else decides whether it comes, one sentence each.</summary>
    public List<string> Rules { get; } = [];
    public SpawnEvent? Event { get; init; }
    /// <summary>What the host's rates make of these times now, in percent, after its own death and after that of the others.</summary>
    public Func<(int Own, int Others)> Percent { get; init; } = () => (100, 100);
    /// <summary>A script brings it here, so there is no respawn time and nobody takes its place.</summary>
    public bool Scripted { get; init; }
}

/// <summary>Everything the game knows about one creature, gathered from the data that the zones are made of.</summary>
internal sealed class BestiaryPage
{
    public CatalogMob Mob { get; init; } = null!;
    /// <summary>The creature at its lowest and at its highest level.</summary>
    public NpcDef Low { get; init; } = null!;
    public NpcDef High { get; init; } = null!;
    public MobProfile Profile { get; init; } = null!;
    public RaidRules? Raid { get; init; }
    public List<SpawnSet> Sets { get; } = [];
    /// <summary>Why it has no place at all, or empty.</summary>
    public string Unplaced { get; set; } = "";
    /// <summary>What its death or its words bring.</summary>
    public List<string> Follows { get; } = [];
    public List<DropOdds> Drops { get; init; } = [];
    public (int Min, int Max, int Average) Coins { get; init; }
    public List<Offer> Sells { get; init; } = [];
    public string? Script { get; init; }
    public bool Trains => Low.IsGuildMaster;
    public int Places => Sets.Sum(s => s.Spots.Count);
}

/// <summary>
/// The book of creatures. All of it is fixed data that every game has, so nothing is asked of a server, and it never tells
/// where a creature is at the moment. docs/reference/bestiary.md
/// </summary>
internal static class Bestiary
{
    internal enum Sort { Everything, Creature, Named, Rare, Raid, Townsfolk, Merchant, Guard, GuildMaster, Banker, Quest }

    /// <summary>What the list can be narrowed by.</summary>
    internal sealed record Traits(ClassId Class, bool IsNamed, bool IsRare, bool IsRaid, bool HasQuest, bool IsMerchant, bool IsTrainer, bool IsBanker, string Loot);

    private static readonly Lazy<Dictionary<string, Traits>> Known = new(() =>
    {
        ScriptArrivals.ReadAll();
        return MobCatalog.Catalog.Mobs.AsParallel().ToDictionary(m => m.Key, TraitsOf);
    });
    internal static bool IsReady => Known.IsValueCreated;
    /// <summary>Reads all of it, which takes a moment. Not for the main thread.</summary>
    internal static void Read() => _ = Known.Value;
    internal static Traits Of(CatalogMob mob) => Known.Value[mob.Key];

    /// <summary>EverQuest writes the names of its named creatures with a capital, and those of kinds with an article or in small letters.</summary>
    internal static bool IsNamed(CatalogMob mob)
        => mob.Kind == NpcKind.Mob && mob.Name.Length > 0 && char.IsUpper(mob.Name[0]) && !mob.Name.StartsWith("A ") && !mob.Name.StartsWith("An ");

    private static Traits TraitsOf(CatalogMob mob)
    {
        var def = DefOf(mob, mob.Level);
        int type = def.NpcTypeId;
        var sets = SetsOf(mob);
        // Rare is what most of the time isn't up anywhere in its zone. Those that only a quest or an event brings don't count.
        var chanced = sets.Where(s => s.Event == null && s.Self != null).ToList();
        double up = chanced.Sum(s => s.Spots.Count * s.Self!.High / 100);
        bool rare = mob.Kind == NpcKind.Mob && chanced.Count > 0 && up < .5;
        string loot = string.Join('\n', LootTables.Possible(mob.Zone, def).Concat(Shelves(mob, def)).Distinct().Select(DroppedItems.FindId).OfType<string>().Select(id => ItemDatabase.Get(id)?.Name).OfType<string>());
        return new(MobClassDatabase.Find(type, mob.Zone, mob.Name, mob.Level, def.GuildClass).Class, IsNamed(mob), rare,
            mob.Type?.Raid == true || RaidMobs.Find(type) != null, QuestScripts.Find(mob.Zone, MobCatalog.Catalog.ScriptType(def), mob.Name) != null || def.QuestIds.Count > 0,
            def.IsMerchant, def.IsGuildMaster, def.IsBanker, loot);
    }

    private static IEnumerable<int> Shelves(CatalogMob mob, NpcDef def) => !def.IsMerchant ? [] : MerchantStock.For(mob.Zone, def).Select(o => o.Item.EqNumber).Where(n => n > 0);

    internal static bool Fits(CatalogMob mob, Sort sort) => sort switch
    {
        Sort.Creature => mob.Kind == NpcKind.Mob, Sort.Named => Of(mob).IsNamed, Sort.Rare => Of(mob).IsRare, Sort.Raid => Of(mob).IsRaid,
        Sort.Townsfolk => mob.Kind is not (NpcKind.Mob or NpcKind.Guard), Sort.Merchant => Of(mob).IsMerchant, Sort.Guard => mob.Kind == NpcKind.Guard,
        Sort.GuildMaster => Of(mob).IsTrainer, Sort.Banker => Of(mob).IsBanker, Sort.Quest => Of(mob).HasQuest, _ => true,
    };

    /// <summary>A copy of the creature at this level, as it is in its own zone.</summary>
    internal static NpcDef DefOf(CatalogMob mob, int level)
    {
        var def = mob.Make(new Random(1), level);
        if (RaidMobs.Find(def.NpcTypeId) is not { } rules) return def;
        def.IsRaidBoss = true;
        if (rules.AggroMeters > 0) def.AggroRangeMeters = rules.AggroMeters;
        if (rules.Level > 0) def.Level = rules.Level;
        if (rules.Health > 0) def.MaxHp = rules.Health;
        return def;
    }

    internal static BestiaryPage Open(CatalogMob mob)
    {
        NpcDef low = DefOf(mob, mob.Level), high = mob.MaxLevel > mob.Level ? DefOf(mob, mob.MaxLevel) : low;
        var raid = RaidMobs.Find(low.NpcTypeId);
        var profile = MobClassDatabase.Find(low.NpcTypeId, mob.Zone, mob.Name, low.Level, low.GuildClass);
        if (GuardBook.Find(low.NpcTypeId)?.At(low.Level) is { } guard) profile = guard.Adjust(profile);
        if (raid != null) profile = RaidMobs.Adjust(profile, raid);
        var page = new BestiaryPage
        {
            Mob = mob, Low = low, High = high, Profile = profile, Raid = raid,
            Drops = LootTables.Odds(mob.Zone, low, low.Level, high.Level), Coins = LootTables.Coins(mob.Zone, low),
            Sells = low.IsMerchant ? MerchantStock.For(mob.Zone, low) : [], Script = QuestScripts.Find(mob.Zone, MobCatalog.Catalog.ScriptType(low), mob.Name),
        };
        page.Sets.AddRange(SetsOf(mob));
        Scripts(page);
        Follow(page);
        return page;
    }

    // The source has places for these only in a later version of the zone than ours. docs/reference/bestiary.md
    private static readonly HashSet<string> Later =
    [
        "cazicthule/48041", "eastkarana/15042", "fearplane/72000", "fearplane/72002", "fearplane/72004", "fearplane/72012", "fearplane/72090", "hateplane/76021", "hateplane/76026", "hateplane/76087",
        "hateplane/76215", "hateplane/76346", "hateplane/76383", "highpass/5107", "oggok/49022", "qeynos2/2052", "rivervale/19052", "rivervale/19062", "steamfont/56105",
    ];
    private static readonly HashSet<string> Boats = ["erudnext/24056", "timorous/96075"];

    /// <summary>Adds what the zone's scripts do with it, and otherwise says why it has no place.</summary>
    private static void Scripts(BestiaryPage page)
    {
        var mob = page.Mob;
        // Greater Faydark numbers its own creatures in another way than the scripts.
        if (mob.Type is { } type && !Later.Contains(mob.Key) && !Boats.Contains(mob.Key) && ScriptArrivals.Of(mob.Zone, type.Id) is { } arrival && (arrival.Certain || page.Sets.Count == 0))
        {
            var self = new Occupant(mob, mob.Name, 100, 100, "");
            var set = new SpawnSet { Scripted = true, Self = self, Occupants = [self] };
            foreach (var (x, y, z) in arrival.Spots)
            {
                var def = mob.Make(new Random(1), mob.Level);
                (def.EqX, def.EqY, def.EqZ, def.HasEqCoords) = (x, y, z, true);
                set.Spots.Add(new(def, true, null));
            }
            set.Rules.AddRange(arrival.Causes.Count > 0 ? arrival.Causes : ["Part of an event in the zone."]);
            page.Sets.Add(set);
        }
        if (page.Sets.Count > 0) return;
        page.Unplaced = Later.Contains(mob.Key) ? "It has places only in a later version of this zone than the one in the game."
            : Boats.Contains(mob.Key) ? "A boat. It has a route instead of a place."
            : mob is { Zone: "airplane", Type.Id: < 1000 } ? "A pet that a spell summons."
            : "Neither a place nor a script brings it. The source only has its data.";
    }

    /// <summary>All places of a zone, for the background of a map.</summary>
    internal static IEnumerable<NpcDef> Everyone(string zone)
        => MobCatalog.Catalog.Zone(zone)?.Npcs.Where(n => n.HasEqCoords && n.Point?.Event is null or { HasPlaces: true }) ?? [];

    private static CatalogMob? Named(string zone, int type, string name) => MobCatalog.Catalog.ByType(zone, type) ?? MobCatalog.Catalog.ByKey($"{zone}/{name}");

    private static List<SpawnSet> SetsOf(CatalogMob mob)
    {
        var sets = new List<SpawnSet>();
        if (MobCatalog.Catalog.Zone(mob.Zone) is not var (data, npcs)) return sets;
        var alike = new Dictionary<object, SpawnSet>();
        void Put(object key, Func<SpawnSet> make, NpcDef npc, string? route = null)
        {
            if (!alike.TryGetValue(key, out var set)) sets.Add(alike[key] = set = make());
            // What appears beside a corpse has no place of its own.
            if (npc.Point?.Event is { HasPlaces: false }) return;
            string? path = route ?? npc.RoamPathId;
            set.Spots.Add(new(npc, npc.HasEqCoords, path == null ? null : data.Routes.Find(r => r.Id == path) ?? ClassicZoneContentDatabase.GetZone(mob.Zone)?.FindRoamPath(path)));
        }
        int type = mob.Type?.Id ?? 0;
        foreach (var npc in npcs)
        {
            if (npc.Point is { } point)
            {
                if (type == 0 || !point.Group.Entries.Any(e => e.Type == type)) continue;
                Put((point.Group, point.RespawnSeconds, point.VarianceSeconds, point.Condition, point.ConditionMin, point.InWater, point.Event), () => SetOf(mob, data, point), npc);
            }
            else if (type != 0) continue;
            else if (npc.Choices is { } choices)
            {
                if (choices.FirstOrDefault(c => c.Weight > 0 && c.Name == mob.Name && (mob.ChoiceType == 0 || c.Type == mob.ChoiceType)) is not { } own) continue;
                Put(string.Join('|', choices.Where(c => c.Weight > 0).Select(c => $"{c.Type}:{c.Weight}")) + npc.RespawnSeconds, () => SetOf(mob, npc, own), npc, own.VariantRoute);
            }
            else if (npc.Name == mob.Name && (npc.SourceType ?? 0) == mob.ChoiceType)
            {
                var self = new Occupant(mob, mob.Name, 100, 100, "");
                Put(npc.RespawnSeconds, () => new() { Self = self, Occupants = [self], Soonest = npc.RespawnSeconds, Latest = npc.RespawnSeconds, Percent = () => (RespawnPace.PercentOf(npc), RespawnPace.PercentOf(npc)) }, npc);
            }
        }
        return sets.OrderByDescending(s => s.Event == null).ThenByDescending(s => s.Self?.High ?? 0).ThenByDescending(s => s.Spots.Count).ToList();
    }

    /// <summary>Greater Faydark keeps its own list, without hours or variances.</summary>
    private static SpawnSet SetOf(CatalogMob mob, NpcDef npc, SpawnChoice own)
    {
        const int epic = 54237;
        var some = npc.Choices!.Where(c => c.Weight > 0).ToList();
        // One of them comes only for a quest, and has no part in the usual roll.
        double total = some.Where(c => c.Type != epic).Sum(c => c.Weight);
        var occupants = some.GroupBy(c => (c.Type, c.Name)).Select(g =>
        {
            double share = g.Key.Type == epic ? 0 : g.Sum(c => c.Weight) / total * 100;
            return new Occupant(Named(mob.Zone, g.Key.Type, g.Key.Name), g.Key.Name, share, share, "");
        }).OrderByDescending(o => o.High).ToList();
        var set = new SpawnSet
        {
            Occupants = occupants, Self = occupants.Find(o => o.Mob == mob) ?? occupants.Find(o => o.Name == own.Name), Soonest = npc.RespawnSeconds, Latest = npc.RespawnSeconds, Percent = () => (RespawnPace.PercentOf(npc), RespawnPace.PercentOf(npc)),
        };
        if (own.Type == epic) set.Rules.Add("Comes up only for those on the quest that asks for it.");
        return set;
    }

    private static SpawnSet SetOf(CatalogMob mob, ZonePopulation data, SpawnPoint point)
    {
        var group = point.Group;
        int type = mob.Type!.Id;
        var hours = Enumerable.Range(0, 24).ToArray();
        bool AtHour(SpawnEntry e, int hour) => e.From < 0 || (e.From <= e.To ? hour >= e.From && hour <= e.To : hour >= e.From || hour <= e.To);
        var total = hours.Select(h => group.Entries.Where(e => e.IsOpen(h)).Sum(e => (double)e.Weight)).ToArray();
        var occupants = group.Entries.GroupBy(e => e.Type).Select(g =>
        {
            var here = hours.Where(h => g.Any(e => AtHour(e, h))).ToArray();
            var shares = here.Where(h => total[h] > 0).Select(h => g.Where(e => e.IsOpen(h)).Sum(e => e.Weight) / total[h] * 100).Where(s => s > 0).DefaultIfEmpty(0).ToArray();
            int opens = g.Min(e => e.Opens);
            return new Occupant(g.Key == 0 ? null : MobCatalog.Catalog.ByType(mob.Zone, g.Key), g.Key == 0 ? "" : data.Types[g.Key].Name, shares.Min(), shares.Max(),
                here.Length == 24 ? "" : Span(here), Expansions.Has(opens) ? 0 : opens);
        }).ToList();
        var self = occupants[group.Entries.Select(e => e.Type).Distinct().ToList().IndexOf(type)];
        float half = point.VarianceSeconds / 2, soon = MathF.Max(1, point.RespawnSeconds - half), late = MathF.Max(1, point.RespawnSeconds + half);
        float own = GuardBook.Find(type)?.RespawnSeconds is > 0 and var guard ? guard : mob.Type.RespawnSeconds;
        var made = point.Event;
        var set = new SpawnSet
        {
            Percent = () => (RespawnPace.Percent(data.PaceOf(point, type)), RespawnPace.Percent(data.PaceOf(point, group.Entries.Select(e => e.Type).FirstOrDefault(t => t != 0 && t != type)))),
            Event = made, Self = self, Occupants = occupants.OrderByDescending(o => o.High).ToList(),
            Soonest = made != null ? made.Cycle : own > 0 ? own : soon, Latest = made != null ? made.Cycle : own > 0 ? own : late,
            OtherSoonest = made == null && own > 0 && occupants.Count > 1 ? soon : 0, OtherLatest = made == null && own > 0 && occupants.Count > 1 ? late : 0,
        };
        if (made != null) set.Rules.AddRange(CauseOf(data, made, type));
        if (self.Hours != "") set.Rules.Add($"Comes up only {self.Hours}.");
        if (self.Opens > 0) set.Rules.Add($"Waits for {Expansions.Names[self.Opens]}.");
        if (group.Limit > 0) set.Rules.Add(group.Limit == 1 ? "Only one of these places is taken at a time." : $"At most {group.Limit} of these places are taken at a time.");
        if (mob.Type.Limit > 0) set.Rules.Add(mob.Type.Limit == 1 ? "Only one of it is up in the zone at a time." : $"At most {mob.Type.Limit} of it are up in the zone at a time.");
        if (point.Condition != 0 && data.Conditions.TryGetValue(point.Condition, out var rule)) set.Rules.Add(When(rule, point.ConditionMin));
        if (point.InWater) set.Rules.Add("Comes up in the water.");
        if (group.DespawnSeconds > 0) set.Rules.Add($"Leaves again after {Time(group.DespawnSeconds)} if nobody fights it.");
        return set;
    }

    private static string When(SpawnCondition rule, int least)
    {
        if (rule.IsScripted) return rule.Clears ? "Only until an event in the zone drives it away." : "Only while an event in the zone allows it.";
        var hours = Enumerable.Range(0, 24).Where(h => rule.ValueAt(h * 60 + 30) >= least).ToArray();
        // A rule that takes longer than a day has no hours to name.
        return rule.Events.Any(e => e.Period != 1440) || hours.Length is 0 or 24 ? "Comes and goes with the calendar of Norrath." : $"Up only {Span(hours)}.";
    }

    /// <summary>Hours of a day in words, such as "from 8 PM to 5 AM". The last hour counts to its end.</summary>
    internal static string Span(int[] hours)
    {
        static string Clock(int hour) => (hour % 24) switch { 0 => "midnight", 12 => "noon", < 12 and var h => $"{h} AM", var h => $"{h - 12} PM" };
        var starts = hours.Where(h => !hours.Contains((h + 23) % 24)).ToArray();
        return string.Join(" and ", starts.Select(from =>
        {
            int to = from;
            while (hours.Contains((to + 1) % 24) && (to + 1) % 24 != from) to = (to + 1) % 24;
            return $"from {Clock(from)} to {Clock(to + 1)}";
        }));
    }

    internal static string Time(float seconds)
    {
        int all = (int)MathF.Round(seconds), days = all / 86400, hours = all % 86400 / 3600, minutes = all % 3600 / 60, rest = all % 60;
        var parts = new List<string>();
        if (days > 0) parts.Add(days == 1 ? "1 day" : $"{days} days");
        if (hours > 0) parts.Add($"{hours} h");
        if (minutes > 0 && days == 0) parts.Add($"{minutes} min");
        if (rest > 0 && days + hours == 0) parts.Add($"{rest} s");
        return parts.Count == 0 ? "at once" : string.Join(' ', parts);
    }

    private static string Percent(double chance) => chance >= 10 ? $"{chance:0}%" : chance >= 1 ? $"{chance:0.#}%" : $"{chance:0.##}%";
    internal static string Percent(double low, double high) => Percent(low) is var a && Percent(high) is var b && a != b ? $"{a} to {b}" : b;

    private static string List(ZonePopulation data, IEnumerable<int> types)
    {
        var names = types.Where(data.Types.ContainsKey).Select(t => data.Types[t].Name).Distinct().ToList();
        return names.Count > 6 ? string.Join(", ", names.Take(5)) + $" or one of {names.Count - 5} others" : names.Count > 1 ? string.Join(", ", names.SkipLast(1)) + " or " + names[^1] : names.FirstOrDefault() ?? "something";
    }

    private static IEnumerable<string> CauseOf(ZonePopulation data, SpawnEvent e, int type)
    {
        string late = e.DelayMax <= 0 ? "" : e.DelayMin == e.DelayMax ? $", {Time(e.DelayMax)} later" : $", {Time(e.DelayMin)} to {Time(e.DelayMax)} later";
        double share = e.Spawn.Length > 1 ? e.Chance * e.Spawn.Count(t => t == type) / e.Spawn.Length : e.Chance;
        string chance = share < 100 ? $" in {Percent(share)} of cases" : "", where = e.HasPlaces ? "" : ", where that one died";
        string many = e.CountMax > 1 ? e.CountMin == e.CountMax ? $" {e.CountMax} come." : $" {e.CountMin} to {e.CountMax} come." : "";
        if (e.On.Length > 0) yield return $"Comes{chance} when {(e.Last ? "the last " : "")}{List(data, e.On)} dies{late}{where}.{many}";
        if (e.Say != 0) yield return $"Comes when {List(data, [e.Say])} hears the right words.";
        if (e.Cycle > 0)
        {
            var with = e.Sets.Where(s => s.Types.Contains(type)).ToList();
            double part = with.Sum(s => s.Weight * s.Types.Count(t => t == type) / s.Types.Length) / Math.Max(.0001, e.Sets.Sum(s => s.Weight)) * 100;
            string of = with.Count == 0 ? "" : with.Min(s => s.Count) is var a && with.Max(s => s.Count) is var b && a == b ? $" of {a}" : $" of {a} to {b}";
            yield return $"Comes in a set{of}, {Percent(part)} of the time. The next set comes {Time(e.Cycle)} after the last of the old one has died.";
        }
        if (e.Attacks) yield return "Attacks as soon as it comes.";
        if (e.Lock > 0) yield return $"Cannot be called again for {Time(e.Lock)}.";
        if (e is { On.Length: 0, Say: 0, Cycle: 0 }) yield return "Comes only when a quest calls it.";
    }

    private static void Follow(BestiaryPage page)
    {
        if (page.Mob.Type is not { } type || MobCatalog.Catalog.Zone(page.Mob.Zone) is not var (data, _)) return;
        foreach (var e in data.Events)
        {
            if (e.On.Contains(type.Id))
            {
                if (e.While.Length > 0) page.Follows.Add($"It is back within a second while {List(data, e.While)} lives and is not fighting.");
                else if (e.Spawn.Length > 0) page.Follows.Add($"Its death brings {List(data, e.Spawn)}{(e.Chance < 100 ? $" in {Percent(e.Chance)} of cases" : "")}{(e.Last ? ", once it was the last" : "")}{(e.DelayMax > 0 ? $", after {Time(e.DelayMin)}{(e.DelayMax > e.DelayMin ? $" to {Time(e.DelayMax)}" : "")}" : "")}.");
            }
            if (e.Say == type.Id && e.Spawn.Length > 0) page.Follows.Add($"The right words bring {List(data, e.Spawn)}.");
        }
        if (data.Repop is var (caller, _) && caller == type.Id) page.Follows.Add("When it comes up, the rest of its people come up with it.");
    }
}

using System.Text.Json;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Content;

/// <summary>One creature of a researched population. The id is its TAKP npc_types id.</summary>
internal sealed class CreatureType
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Model { get; init; } = "hum";
    public NpcKind Kind { get; init; }
    public int Level { get; init; }
    public int MaxLevel { get; init; }
    public float Size { get; init; }
    public int Hp { get; init; }
    public int DamageMin { get; init; }
    public int DamageMax { get; init; }
    public float AttackDelay { get; init; }
    /// <summary>Walking pace in metres a second.</summary>
    public float Pace { get; init; }
    public float AggroMeters { get; init; }
    public int Texture { get; init; }
    /// <summary>EverQuest's helmtexture: which head the model wears.</summary>
    public int Head { get; init; }
    public int Faction { get; init; }
    /// <summary>A timer of its own that replaces the point's when it dies, in seconds. Zero for none.</summary>
    public float RespawnSeconds { get; init; }
    /// <summary>The most that may be up in the zone at once. Zero means no limit.</summary>
    public int Limit { get; init; }
    public bool Raid { get; init; }
    public bool Swims { get; init; }
    public bool Flies { get; init; }
    /// <summary>A trigger or controller of the quest scripts. It has no body and cannot be met.</summary>
    public bool Unseen { get; init; }
}

/// <summary>Weight is relative to the other entries that are open at that hour. Type 0 shows nothing.</summary>
internal sealed record SpawnEntry(int Type, float Weight, int From, int To)
{
    /// <summary>Both ends of the window count, and it may run past midnight.</summary>
    public bool IsOpen(int hour) => From < 0 || (From <= To ? hour >= From && hour <= To : hour >= From || hour <= To);
}

internal sealed class SpawnGroup
{
    public int Id { get; init; }
    public SpawnEntry[] Entries { get; init; } = [];
    /// <summary>The most members up at once over all points of the group. Zero means every point stands alone.</summary>
    public int Limit { get; init; }
    /// <summary>Lowest and highest server X, then lowest and highest server Y.</summary>
    public float[]? Box { get; init; }
    public float PauseMin { get; init; }
    public float PauseMax { get; init; }
    public bool StartsAnywhere { get; init; }
    public float DespawnSeconds { get; init; }
}

/// <summary>
/// A scripted arrival: a death brings something else, or a set of creatures comes back together some time
/// after the last of them died. Its spawns wait on their own points, so saves and fights need nothing special.
/// </summary>
internal sealed class SpawnEvent
{
    /// <summary>The creature types whose death sets it off. Empty for a returning set.</summary>
    public int[] On { get; init; } = [];
    /// <summary>The creature type that brings it by hearing the right words, or 0. The words are in CreatureTalk.</summary>
    public int Say { get; init; }
    public int[] Spawn { get; init; } = [];
    public float Chance { get; init; } = 100;
    public int CountMin { get; init; } = 1;
    public int CountMax { get; init; } = 1;
    public bool Unique { get; init; }
    public bool Attacks { get; init; }
    /// <summary>Seconds until a returning set comes back. Zero for arrivals on a death.</summary>
    public float Cycle { get; init; }
    /// <summary>Only the death of the last one living counts.</summary>
    public bool Last { get; init; }
    /// <summary>While one of these lives and is not fighting, the dead creature itself is back within a second.</summary>
    public int[] While { get; init; } = [];
    /// <summary>Seconds between the death and the arrival, and how long another death cannot start it again.</summary>
    public float DelayMin { get; init; }
    public float DelayMax { get; init; }
    public float Lock { get; init; }
    public (float Weight, int Count, int[] Types)[] Sets { get; init; } = [];
    /// <summary>Whether its places are fixed. Otherwise the arrivals appear where the creature died.</summary>
    public bool HasPlaces { get; init; }
    public List<NpcDef> Points { get; } = new();
}

/// <summary>An item on the ground: how many lie there, the server X and Y range they lie in, and how long one takes to come back.</summary>
internal sealed record GroundSpawn(int Item, int Count, float X1, float X2, float Y1, float Y2, float Z, float RespawnSeconds);

internal enum WanderKind { Circular, NearestTen, Random, Patrol, OneWayRespawn, NearestFive, OneWayVanish, Center, RandomCenter, RandomPath }
internal enum PauseKind { RandomHalf, Full, Random }

internal sealed class SpawnPoint
{
    public int Id { get; init; }
    public SpawnGroup Group { get; init; } = null!;
    public float RespawnSeconds { get; init; }
    /// <summary>Full width: half of it falls before the listed time and half after.</summary>
    public float VarianceSeconds { get; init; }
    public bool InWater { get; init; }
    public SpawnEvent? Event { get; init; }
    public int Condition { get; init; }
    public int ConditionMin { get; init; }
    public ZonePopulation Zone { get; init; } = null!;
    /// <summary>The roaming box in offsets from the zone focus, set when the zone is placed.</summary>
    public (float X1, float X2, float Z1, float Z2)? Box { get; set; }
}

internal sealed record ClockEvent(int Minute, int Period, int Value);
internal sealed record SpawnCondition(int Id, string Name, int Boot, int Change, ClockEvent[] Events)
{
    /// <summary>The value set by whichever event struck last.</summary>
    public int ValueAt(long minutes)
    {
        long latest = long.MaxValue;
        int value = Boot;
        foreach (var e in Events)
        {
            int period = Math.Max(1, e.Period);
            long since = ((minutes - e.Minute) % period + period) % period;
            if (since < latest) { latest = since; value = e.Value; }
        }
        return value;
    }
}

/// <summary>Norrath's clock: a day takes 72 minutes. It follows the computer's clock, so it needs no saving.</summary>
internal static class GameClock
{
    internal const float SecondsPerHour = 180f;
    internal static long? Fixed { get; set; }
    public static long Minutes => Fixed ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 3;
    public static int HourOf(long minutes) => (int)(minutes / 60 % 24);
    public static string Describe() => $"{HourOf(Minutes):00}:{Minutes % 60:00}";
}

/// <summary>How the factions of a zone's creatures regard one character, from the later TAKP faction tables.</summary>
internal static class FactionTable
{
    private sealed record Group(int Primary, bool Social, int[] Foes);
    private sealed record Faction(string Name, int Base, Dictionary<string, int> Mods);

    private static readonly Dictionary<int, Group> Groups = new();
    private static readonly Dictionary<int, Faction> Factions = new();

    static FactionTable()
    {
        using var doc = ZonePopulation.Open("_factions")!;
        foreach (var g in doc.RootElement.GetProperty("groups").EnumerateObject())
            Groups[int.Parse(g.Name)] = new(g.Value.GetProperty("p").GetInt32(), g.Value.TryGetProperty("social", out _),
                g.Value.TryGetProperty("foes", out var foes) ? foes.EnumerateArray().Select(f => f.GetInt32()).ToArray() : []);
        foreach (var f in doc.RootElement.GetProperty("factions").EnumerateObject())
            Factions[int.Parse(f.Name)] = new(f.Value.GetProperty("n").GetString()!, f.Value.GetProperty("b").GetInt32(),
                f.Value.TryGetProperty("mods", out var mods) ? mods.EnumerateObject().ToDictionary(m => m.Name, m => m.Value.GetInt32()) : new());
    }

    /// <summary>The faction whose members stand by this creature, or null for loners.</summary>
    public static string? Clan(int group) => Groups.TryGetValue(group, out var g) && g.Social && g.Primary > 0 ? "faction " + g.Primary : null;
    public static int Primary(int group) => Groups.TryGetValue(group, out var g) ? g.Primary : 0;
    public static bool Fights(int group, int other) => Primary(other) is > 0 and var foe && Groups.TryGetValue(group, out var g) && Array.IndexOf(g.Foes, foe) >= 0;

    private static int DeityNumber(DeityId deity) => deity switch
    {
        DeityId.Bertoxxulous => 201, DeityId.BrellSerilis => 202, DeityId.CazicThule => 203, DeityId.ErollisiMarr => 204,
        DeityId.Bristlebane => 205, DeityId.Innoruuk => 206, DeityId.Karana => 207, DeityId.MithanielMarr => 208,
        DeityId.Prexus => 209, DeityId.Quellious => 210, DeityId.RallosZek => 211, DeityId.RodcetNife => 212,
        DeityId.SolusekRo => 213, DeityId.TheTribunal => 214, DeityId.Tunare => 215, DeityId.Veeshan => 216, _ => 140,
    };

    public static int Standing(int group, RaceId race, ClassId cls, DeityId deity) => Standing(group, (int)race + 1, cls, deity);

    /// <param name="race">EverQuest's race number. Factions have no opinion of races that nobody can play.</param>
    public static int Standing(int group, int race, ClassId cls, DeityId deity)
    {
        if (!Factions.TryGetValue(Primary(group), out var f)) return 0;
        // The game's race and class lists run in EverQuest's own order.
        return f.Base + f.Mods.GetValueOrDefault("r" + race) + f.Mods.GetValueOrDefault("c" + ((int)cls + 1))
            + f.Mods.GetValueOrDefault("d" + DeityNumber(deity));
    }

    /// <summary>Chance that a creature attacks this character on sight. "Threatening" ones only sometimes do.</summary>
    public static float Hostility(int standing) => standing < -750 ? 1f : standing < -500 ? .15f : 0f;
}

/// <summary>
/// Every researched spawn of one zone, read from Populations/&lt;zone&gt;.json. tools/build-populations.cjs writes
/// those files. Weights and timers come from a later emulator database, not from launch.
/// </summary>
internal sealed class ZonePopulation
{
    /// <summary>EverQuest speed 1.25, a creature's run, is an unbuffed player's running speed.</summary>
    private const float MetersPerSpeed = CharacterState.BaseRunSpeedMetersPerSecond / 1.25f;
    private const float MetersPerUnit = .3048f;
    /// <summary>Server positions sit about this far above the floor.</summary>
    internal const float StandingUnits = 3.1f;
    internal const int Revision = 2;

    public string ZoneCode { get; private init; } = "";
    public Dictionary<int, CreatureType> Types { get; } = new();
    public Dictionary<int, SpawnCondition> Conditions { get; } = new();
    public List<NpcDef> Points { get; } = new();
    public List<SpawnEvent> Events { get; } = new();
    /// <summary>A creature whose arrival refills every point under a clock rule: its type and the rule's number.</summary>
    public (int Type, int Condition) Repop { get; private set; }
    public List<RoamPathDef> Routes { get; } = new();
    /// <summary>Unseen creatures that only run a quest script.</summary>
    public List<NpcDef> Triggers { get; } = new();
    /// <summary>Things that lie on the ground until someone picks them up.</summary>
    public List<GroundSpawn> Ground { get; } = new();

    internal static JsonDocument? Open(string name, string from = "Populations")
    {
        using var stream = typeof(ZonePopulation).Assembly.GetManifestResourceStream($"{from}.{name}.json");
        return stream == null ? null : JsonDocument.Parse(stream);
    }

    internal static bool Exists(string zone) => typeof(ZonePopulation).Assembly.GetManifestResourceInfo($"Populations.{zone}.json") != null;

    public static ZonePopulation? Load(string zone)
    {
        using var doc = Open(zone);
        if (doc == null || doc.RootElement.GetProperty("points").GetArrayLength() == 0) return null;
        var result = new ZonePopulation { ZoneCode = zone };
        result.Read(doc.RootElement);
        return result.AddQuests();
    }

    /// <summary>What the zone's quest scripts bring, for a zone whose own spawns are not researched or are kept elsewhere.</summary>
    public static ZonePopulation LoadQuests(string zone) => new ZonePopulation { ZoneCode = zone }.AddQuests();

    private ZonePopulation AddQuests()
    {
        using var doc = Open(ZoneCode, "Quests");
        if (doc != null) Read(doc.RootElement);
        return this;
    }

    private void Read(JsonElement root)
    {
        string zone = ZoneCode;
        ZonePopulation result = this;
        static float F(JsonElement e, string name, float missing = 0) => e.TryGetProperty(name, out var v) ? v.GetSingle() : missing;
        static int I(JsonElement e, string name, int missing = 0) => e.TryGetProperty(name, out var v) ? v.GetInt32() : missing;

        foreach (var p in root.GetProperty("types").EnumerateObject())
        {
            var t = p.Value;
            var hit = t.GetProperty("d");
            int level = I(t, "lv", 1), id = int.Parse(p.Name);
            result.Types[id] = new CreatureType
            {
                Id = id, Name = t.GetProperty("n").GetString()!, Model = t.GetProperty("m").GetString()!,
                Kind = Enum.Parse<NpcKind>(t.GetProperty("k").GetString()!), Level = level, MaxLevel = I(t, "lx", level),
                Size = F(t, "sz", 6), Hp = Math.Max(1, I(t, "hp", 10)), DamageMin = hit[0].GetInt32(), DamageMax = hit[1].GetInt32(),
                AttackDelay = hit[2].GetInt32() * .1f, Pace = F(t, "w") * MetersPerSpeed, AggroMeters = F(t, "r") * MetersPerUnit,
                Texture = I(t, "t"), Head = I(t, "h"), Faction = I(t, "f"), Limit = I(t, "lim"), RespawnSeconds = F(t, "rt"),
                Raid = t.TryGetProperty("raid", out _), Swims = t.TryGetProperty("swim", out _), Flies = t.TryGetProperty("fly", out _),
                Unseen = t.TryGetProperty("unseen", out _),
            };
        }

        var groups = new Dictionary<string, SpawnGroup>();
        foreach (var p in root.GetProperty("groups").EnumerateObject())
        {
            var g = p.Value;
            float[]? box = g.TryGetProperty("box", out var b) ? b.EnumerateArray().Select(v => v.GetSingle()).ToArray() : null;
            groups[p.Name] = new SpawnGroup
            {
                Id = int.Parse(p.Name.TrimStart('q')), Limit = I(g, "limit"), StartsAnywhere = g.TryGetProperty("anyStart", out _), DespawnSeconds = F(g, "despawn"),
                Box = box?[..4], PauseMin = box?[4] ?? 0, PauseMax = box?[5] ?? 0,
                Entries = g.GetProperty("e").EnumerateArray().Select(e => new SpawnEntry(e[0].GetInt32(), e[1].GetSingle(),
                    e.GetArrayLength() > 2 ? e[2].GetInt32() % 24 : -1, e.GetArrayLength() > 3 ? e[3].GetInt32() % 24 : -1)).ToArray(),
            };
        }

        foreach (var p in root.GetProperty("grids").EnumerateObject())
        {
            var route = new RoamPathDef { Id = $"{zone}_grid_{p.Name}", Wander = (WanderKind)I(p.Value, "t"), Pause = (PauseKind)I(p.Value, "p") };
            foreach (var w in p.Value.GetProperty("w").EnumerateArray())
                route.Points.Add(new PathPointDef
                {
                    EqWaypoint = w.EnumerateArray().Take(5).Select(v => v.GetSingle()).ToArray(),
                    WaitSeconds = w[4].GetSingle(), IsCenter = w.GetArrayLength() > 5,
                });
            result.Routes.Add(route);
        }

        if (root.TryGetProperty("conditions", out var conditions))
            foreach (var c in conditions.EnumerateArray())
                result.Conditions[I(c, "id")] = new(I(c, "id"), c.GetProperty("name").GetString()!, I(c, "boot"), I(c, "change"),
                    c.GetProperty("events").EnumerateArray().Select(e => new ClockEvent(e[0].GetInt32() * 60 + e[1].GetInt32(), e[2].GetInt32(), e[3].GetInt32())).ToArray());

        foreach (var p in root.GetProperty("points").EnumerateArray())
        {
            var at = p.GetProperty("at");
            bool wet = p.TryGetProperty("wet", out _);
            int id = I(p, "id"), grid = I(p, "grid");
            JsonElement? when = p.TryGetProperty("c", out var c) ? c : null;
            var point = new SpawnPoint
            {
                Id = id, Zone = result, Group = groups[p.GetProperty("g").GetString()!], RespawnSeconds = MathF.Max(1, F(p, "s")), VarianceSeconds = F(p, "v"),
                InWater = wet, Condition = when?[0].GetInt32() ?? 0, ConditionMin = when?[1].GetInt32() ?? 0,
            };
            var def = new NpcDef
            {
                Id = $"{zone}_spawn_{id}", SourcePoint = id, Point = point, HasEqCoords = true,
                EqX = at[0].GetSingle(), EqY = at[1].GetSingle(), EqZ = !wet && p.TryGetProperty("floor", out var floor) ? floor.GetSingle() + StandingUnits : at[2].GetSingle(),
                SpawnYaw = at[3].GetSingle() * MathF.Tau / 512 - MathF.PI / 2, RoamPathId = grid > 0 ? $"{zone}_grid_{grid}" : null,
                RespawnSeconds = MathF.Max(1, F(p, "s")),
            };
            // A look for the point until its first roll.
            int first = point.Group.Entries.Select(e => e.Type).FirstOrDefault(t => t != 0);
            if (first != 0) (result.Types[first].Unseen ? result.Triggers : result.Points).Add(def.As(result.Types[first], result.Types[first].Level));
        }
        if (root.TryGetProperty("ground", out var ground))
            foreach (var g in ground.EnumerateArray())
            {
                var box = g.GetProperty("box");
                result.Ground.Add(new GroundSpawn(I(g, "i"), Math.Max(1, I(g, "n")), box[0].GetSingle(), box[1].GetSingle(), box[2].GetSingle(), box[3].GetSingle(), F(g, "z"), MathF.Max(1, F(g, "s"))));
            }
        if (root.TryGetProperty("events", out var events))
            foreach (var e in events.EnumerateArray()) result.AddEvent(e);
        if (root.TryGetProperty("repop", out var repop)) result.Repop = (repop[0].GetInt32(), repop[1].GetInt32());
    }

    private void AddEvent(JsonElement e)
    {
        static int[] Ints(JsonElement from, string name) => from.TryGetProperty(name, out var v) ? v.EnumerateArray().Select(i => i.GetInt32()).ToArray() : [];
        float[][] places = e.TryGetProperty("at", out var at) ? at.EnumerateArray().Select(p => p.EnumerateArray().Select(v => v.GetSingle()).ToArray()).ToArray() : [];
        int[] n = Ints(e, "n"), delay = Ints(e, "delay");
        float Number(string name) => e.TryGetProperty(name, out var v) ? v.GetSingle() : 0f;
        var made = new SpawnEvent
        {
            On = Ints(e, "on"), Say = (int)Number("say"), Spawn = Ints(e, "spawn"), Chance = e.TryGetProperty("pct", out var pct) ? pct.GetSingle() : 100,
            CountMin = n.Length > 0 ? n[0] : 1, CountMax = n.Length > 1 ? n[1] : 1, Unique = e.TryGetProperty("unique", out _), Attacks = e.TryGetProperty("aggro", out _),
            Cycle = e.TryGetProperty("cycle", out var cycle) ? cycle.GetSingle() : 0, HasPlaces = places.Length > 0,
            Last = Number("last") > 0, While = Ints(e, "while"), Lock = Number("lock"),
            DelayMin = delay.Length > 1 ? delay[0] : 0, DelayMax = delay.Length > 1 ? delay[1] : 0,
            Sets = e.TryGetProperty("sets", out var sets) ? sets.EnumerateArray().Select(s => (s[0].GetSingle(), s[1].GetInt32(), Ints(e, s[2].GetString()!))).ToArray() : [],
        };
        int number = Events.Count + 1;
        string? route = e.TryGetProperty("grid", out var grid) ? $"{ZoneCode}_grid_{grid.GetInt32()}" : null;
        int[] types = made.Cycle > 0 ? made.Sets.SelectMany(s => s.Types).Distinct().ToArray() : made.Spawn;
        if (types.Length == 0) { Events.Add(made); return; }
        var group = new SpawnGroup { Id = -number, DespawnSeconds = Number("despawn"), Entries = types.Select(t => new SpawnEntry(t, 1, -1, -1)).ToArray() };
        // Fixed places get one point each. Arrivals at a corpse get enough for a few corpses at a time.
        int slots = places.Length > 0 ? places.Length : made.Unique ? 1 : Math.Max(6, made.CountMax * 3);
        for (int i = 0; i < slots; i++)
        {
            float[] p = places.Length > 0 ? places[i] : [0, 0, 0, 0];
            var def = new NpcDef
            {
                Id = $"{ZoneCode}_event_{number}_{i + 1}", HasEqCoords = true, EqX = p[0], EqY = p[1], EqZ = p[2],
                SpawnYaw = p[3] * MathF.Tau / 512 - MathF.PI / 2, RoamPathId = route,
                Point = new SpawnPoint { Id = -(number * 100 + i), Zone = this, Group = group, Event = made, RespawnSeconds = Math.Max(1, made.Cycle) },
            };
            def = def.As(Types[types[0]], Types[types[0]].Level);
            made.Points.Add(def);
            Points.Add(def);
        }
        Events.Add(made);
    }

    /// <summary>
    /// Joins a zone's researched spawns with its quests and services. Made-up placeholders give way to the
    /// researched creatures, and quest givers and guild masters stand where their namesakes do.
    /// </summary>
    public static ZoneContentDef Merge(string zone, string zoneName, ZoneContentDef? authored)
    {
        if (zone == "gfaydark" || Load(zone) is not { } population)
        {
            var own = authored ?? new ZoneContentDef { ZoneCode = zone, ZoneName = zoneName, CoverageNote = "No researched population exists for this zone yet." };
            if (own.Scripted == null)
            {
                own.Scripted = LoadQuests(zone);
                own.RoamPaths.AddRange(own.Scripted.Routes);
                own.Npcs.AddRange(own.Scripted.Points);
            }
            return own;
        }
        var result = new ZoneContentDef
        {
            ZoneCode = zone, ZoneName = authored?.ZoneName ?? zoneName, LevelRange = authored?.LevelRange ?? "",
            CoverageNote = "Researched spawns. Weights and timers are a later-source reconstruction.",
        };
        result.Scripted = population;
        result.RoamPaths.AddRange(population.Routes);
        result.Dialogs.AddRange(CreatureTalk.Lines.Where(line => population.Types.ContainsKey(line.Speaker)));
        if (authored != null)
        {
            result.Dialogs.AddRange(authored.Dialogs);
            result.Quests.AddRange(authored.Quests);
            result.ZoneLines.AddRange(authored.ZoneLines);
            result.GuildHalls.AddRange(authored.GuildHalls);
            foreach (var npc in authored.Npcs) population.Adopt(npc, result, authored);
        }
        result.Npcs.AddRange(population.Points);
        return result;
    }

    private void Adopt(NpcDef npc, ZoneContentDef result, ZoneContentDef authored)
    {
        bool wanted = authored.Quests.Any(q => q.GiverNpcId == npc.Id || q.Steps.Any(s => s.TargetId == npc.Id));
        if (npc.Kind == NpcKind.Mob)
        {
            if (!wanted) return;
            // The quest keeps its target id, and every researched creature of that sort counts for it.
            string sort = Sort(npc.Name);
            var matches = Types.Values.Where(t => t.Kind == NpcKind.Mob && Sort(t.Name) == sort).ToList();
            if (matches.Count == 0) matches = Types.Values.Where(t => t.Kind == NpcKind.Mob && Sort(t.Name).Split(' ')[^1] == sort.Split(' ')[^1]).ToList();
            foreach (var t in matches) Credits.TryAdd(t.Id, npc.Id);
            if (matches.Any(t => Credits[t.Id] == npc.Id)) return;
        }
        else
        {
            int spot = npc.HasEqCoords ? Points.FindIndex(p => p.Point!.Event == null && MathF.Abs(p.EqX - npc.EqX) + MathF.Abs(p.EqY - npc.EqY) < 2 && MathF.Abs(p.EqZ - npc.EqZ) < 8) : -1;
            if (spot < 0) spot = Points.FindIndex(p => p.Point!.Event == null && p.Point!.Group.Entries.Any(e => e.Type != 0 && Types[e.Type].Name.Equals(npc.Name, StringComparison.OrdinalIgnoreCase)));
            if (spot >= 0)
            {
                result.Npcs.Add(npc.TakePlaceOf(Points[spot]));
                Points.RemoveAt(spot);
                return;
            }
            if (!wanted && !npc.HasEqCoords) return;
        }
        if (npc.RoamPathId != null && authored.FindRoamPath(npc.RoamPathId) is { } path && !result.RoamPaths.Contains(path)) result.RoamPaths.Add(path);
        result.Npcs.Add(npc);
        Unmatched.Add(npc.Name);
    }

    /// <summary>Researched creature types that count toward a quest target, by type id.</summary>
    public Dictionary<int, string> Credits { get; } = new();
    /// <summary>Authored characters no researched spawn matches. They keep their old spot.</summary>
    public List<string> Unmatched { get; } = new();

    private static string Sort(string name)
    {
        name = name.ToLowerInvariant();
        foreach (string article in new[] { "a ", "an ", "the " }) if (name.StartsWith(article)) return name[article.Length..];
        return name;
    }
}

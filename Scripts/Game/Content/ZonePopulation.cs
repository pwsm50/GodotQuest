using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Shared;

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
/// <param name="Opens">The expansion that brings it to a zone that is older.</param>
internal sealed record SpawnEntry(int Type, float Weight, int From, int To, int Opens = 0)
{
    /// <summary>Both ends of the window count, and it may run past midnight.</summary>
    public bool IsOpen(int hour) => Expansions.Has(Opens) && (From < 0 || (From <= To ? hour >= From && hour <= To : hour >= From || hour <= To));
}

internal sealed class SpawnGroup
{
    public int Id { get; init; }
    public SpawnEntry[] Entries { get; set; } = [];
    /// <summary>The most members up at once over all points of the group. Zero means every point stands alone.</summary>
    public int Limit { get; init; }
    /// <summary>Lowest and highest server X, then lowest and highest server Y.</summary>
    public float[]? Box { get; init; }
    public float PauseMin { get; init; }
    public float PauseMax { get; init; }
    public bool StartsAnywhere { get; init; }
    public float DespawnSeconds { get; init; }

    /// <summary>The same group for places that only a later expansion adds.</summary>
    public SpawnGroup From(int expansion) => new()
    {
        Id = Id, Limit = Limit, Box = Box, PauseMin = PauseMin, PauseMax = PauseMax, StartsAnywhere = StartsAnywhere, DespawnSeconds = DespawnSeconds,
        Entries = Entries.Select(e => e with { Opens = Math.Max(e.Opens, expansion) }).ToArray(),
    };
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

/// <summary>An item on the ground: how many lie there, the server X and Y range they lie in, how long one takes to come back, and the expansion that brings it.</summary>
internal sealed record GroundSpawn(int Item, int Count, float X1, float X2, float Y1, float Y2, float Z, float RespawnSeconds, int Opens = 0);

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
    /// <summary>No clock moves it. It keeps what a quest script says.</summary>
    public bool IsScripted => Events.Length == 0;
    /// <summary>When it goes off, its creatures leave and stay away until the whole zone starts over.</summary>
    public bool Clears => IsScripted && Change == 1;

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
    private readonly Dictionary<string, SpawnGroup> _groups = new();
    /// <summary>A creature whose arrival refills every point under a clock rule: its type and the rule's number.</summary>
    public (int Type, int Condition) Repop { get; private set; }
    public List<RoamPathDef> Routes { get; } = new();
    /// <summary>Unseen creatures that only run a quest script.</summary>
    public List<NpcDef> Triggers { get; } = new();
    /// <summary>Things that lie on the ground until someone picks them up.</summary>
    public List<GroundSpawn> Ground { get; } = new();

    internal static JsonDocument? Open(string name, string from = "Populations")
    {
        if (JoinedZones.Find(name) is { } joined) return JoinedContent.Open(joined, from);
        using var stream = typeof(ZonePopulation).Assembly.GetManifestResourceStream($"{from}.{name}.json");
        return stream == null ? null : JsonDocument.Parse(stream);
    }

    /// <summary>Every zone with researched spawns or with quest creatures.</summary>
    internal static IEnumerable<string> Codes => Files.Select(JoinedZones.Now).Distinct();
    /// <summary>The same by their files. A joined zone has none, and those of its parts are here instead.</summary>
    internal static IEnumerable<string> Files => typeof(ZonePopulation).Assembly.GetManifestResourceNames()
        .Where(n => n.StartsWith("Populations.") || n.StartsWith("Quests.") && n.EndsWith(".json"))
        .Select(n => n.Split('.')[1]).Where(n => n[0] != '_').Distinct();

    internal static bool Exists(string zone) => typeof(ZonePopulation).Assembly.GetManifestResourceInfo($"Populations.{JoinedZones.Like(zone)}.json") != null;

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
        if (QuestSupply.In(ZoneCode) is { } later) Read(later);
        return this;
    }

    private static SpawnEntry[] Entries(JsonElement rows) => rows.EnumerateArray().Select(e =>
    {
        int Hour(int at) => e.GetArrayLength() > at ? e[at].GetInt32() % 24 : -1;
        return new SpawnEntry(e[0].GetInt32(), e[1].GetSingle(), Hour(2), Hour(3), e.GetArrayLength() > 4 ? e[4].GetInt32() : 0);
    }).ToArray();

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
            var tuned = RaidTuning.Find(id)?.Ours;
            result.Types[id] = new CreatureType
            {
                Id = id, Name = t.GetProperty("n").GetString()!, Model = t.GetProperty("m").GetString()!,
                Kind = GuardBook.Find(id)?.IsGuard == true ? NpcKind.Guard : Enum.Parse<NpcKind>(t.GetProperty("k").GetString()!), Level = level, MaxLevel = I(t, "lx", level),
                Size = F(t, "sz", 6), Hp = tuned?.Hp ?? Math.Max(1, I(t, "hp", 10)), DamageMin = tuned?.Min ?? hit[0].GetInt32(), DamageMax = tuned?.Max ?? hit[1].GetInt32(),
                AttackDelay = hit[2].GetInt32() * .1f, Pace = F(t, "w") * MetersPerSpeed, AggroMeters = F(t, "r") * MetersPerUnit,
                Texture = I(t, "t"), Head = I(t, "h"), Faction = I(t, "f"), Limit = I(t, "lim"), RespawnSeconds = F(t, "rt"),
                Raid = t.TryGetProperty("raid", out _), Swims = t.TryGetProperty("swim", out _), Flies = t.TryGetProperty("fly", out _),
                Unseen = t.TryGetProperty("unseen", out _),
            };
        }

        var groups = _groups;
        foreach (var p in root.GetProperty("groups").EnumerateObject())
        {
            var g = p.Value;
            float[]? box = g.TryGetProperty("box", out var b) ? b.EnumerateArray().Select(v => v.GetSingle()).ToArray() : null;
            groups[p.Name] = new SpawnGroup
            {
                Id = int.Parse(p.Name.TrimStart('q', 's')), Limit = I(g, "limit"), StartsAnywhere = g.TryGetProperty("anyStart", out _), DespawnSeconds = F(g, "despawn"),
                Box = box?[..4], PauseMin = box?[4] ?? 0, PauseMax = box?[5] ?? 0,
                Entries = Entries(g.GetProperty("e")),
            };
        }
        // Newcomers who take turns with those who stand there already.
        if (root.TryGetProperty("joins", out var joins))
            foreach (var p in joins.EnumerateObject()) groups[p.Name].Entries = [.. groups[p.Name].Entries, .. Entries(p.Value)];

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

        var later = new Dictionary<(string, int), SpawnGroup>();
        SpawnGroup GroupOf(string name, int opens)
        {
            if (opens == 0) return groups[name];
            return later.TryGetValue((name, opens), out var made) ? made : later[(name, opens)] = groups[name].From(opens);
        }
        foreach (var p in root.GetProperty("points").EnumerateArray())
        {
            var at = p.GetProperty("at");
            bool wet = p.TryGetProperty("wet", out _);
            int id = I(p, "id"), grid = I(p, "grid");
            JsonElement? when = p.TryGetProperty("c", out var c) ? c : null;
            var point = new SpawnPoint
            {
                Id = id, Zone = result, Group = GroupOf(p.GetProperty("g").GetString()!, I(p, "x")), RespawnSeconds = MathF.Max(1, F(p, "s")), VarianceSeconds = F(p, "v"),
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
            def.OldZone = JoinedContent.OwnListOf(zone, first);
            if (first != 0) (result.Types[first].Unseen ? result.Triggers : result.Points).Add(def.As(result.Types[first], result.Types[first].Level));
        }
        if (root.TryGetProperty("ground", out var ground))
            foreach (var g in ground.EnumerateArray())
            {
                var box = g.GetProperty("box");
                result.Ground.Add(new GroundSpawn(I(g, "i"), Math.Max(1, I(g, "n")), box[0].GetSingle(), box[1].GetSingle(), box[2].GetSingle(), box[3].GetSingle(), F(g, "z"), MathF.Max(1, F(g, "s")), I(g, "x")));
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
                OldZone = JoinedContent.OwnListOf(ZoneCode, types[0]),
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
            // The creature catalog reads the same record from another thread.
            lock (own)
            {
                if (own.Scripted == null)
                {
                    own.Scripted = LoadQuests(zone);
                    own.RoamPaths.AddRange(own.Scripted.Routes);
                    own.Npcs.AddRange(own.Scripted.Points);
                }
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
            result.GuildHalls.AddRange(authored.GuildHalls);
            foreach (var npc in authored.Npcs) population.Adopt(npc, result, authored);
        }
        result.Npcs.AddRange(population.Points);
        if (JoinedZones.Find(zone)?.Part("gfaydark") is { } faydark) AddFaydark(result, faydark);
        return result;
    }

    /// <summary>Greater Faydark has a list of its own instead of a file, so a joined zone takes its people from there.</summary>
    private static void AddFaydark(ZoneContentDef result, ZonePart part)
    {
        if (part is not { ShiftX: 0, ShiftY: 0, ShiftZ: 0 }) throw new NotSupportedException("Greater Faydark can only be the first part of a joined zone.");
        var own = ClassicZoneContentDatabase.GetZone(part.Code)!;
        lock (own)
        {
            // Those that its quests bring are in the joined data already.
            var known = own.Scripted?.Points.ToHashSet() ?? [];
            foreach (var npc in own.Npcs.Where(n => !known.Contains(n)))
            {
                var copy = npc.Copy();
                copy.OldZone = part.Code;
                if (npc.Id.EndsWith(OrcRunner) && RunnersRoute(result) is { } run) { result.RoamPaths.Add(run); copy.RoamPathId = run.Id; }
                result.Npcs.Add(copy);
            }
            result.RoamPaths.AddRange(own.RoamPaths.Where(p => own.Scripted?.Routes.Contains(p) != true));
            result.Dialogs.AddRange(own.Dialogs);
            result.Quests.AddRange(own.Quests);
            result.GuildHalls.AddRange(own.GuildHalls);
        }
    }

    internal const string OrcRunner = "orc_runner";

    /// <summary>
    /// Greater Faydark's orc runner waits in the pass to Butcherblock, where the zone used to end. In a joined zone he runs on to where
    /// Butcherblock's own runner starts, and with that one's stops through the land to the North, and back again.
    /// </summary>
    private static RoamPathDef? RunnersRoute(ZoneContentDef zone)
    {
        if (JoinedZones.Find(zone.ZoneCode) is not { } joined || joined.Part("butcher") is not { } butcher
            || zone.RoamPaths.Find(r => r.Id == $"{zone.ZoneCode}_grid_{joined.Number(butcher, 4)}") is not { Points.Count: > 15 } on) return null;
        float[][] pass = [[2420, -1550, -9], [2459, -1554, -6], [2502, -1558, -2.5f], [2545, -1563, -.7f], [2588, -1569, -.4f], [2625, -1580, 2.5f], [2643, -1618, 1], [2676, -1637, .4f], [2694, -1603, .2f],
            [2685, -1561, .2f], [2691, -1518, 0], [2708, -1483, 0], [2742, -1456, 0], [2776, -1429, -2], [2810, -1402, -1], [2840, -1372, 2], [2871, -1341, 3], [2901, -1311, 7]];
        var run = new RoamPathDef { Id = zone.ZoneCode + "_orc_runner", SpeedMetersPerSecond = 2.6f, LoopMode = RoamLoopMode.PingPong };
        foreach (var at in pass.Select(p => (float[])[.. p, -1, 0]).Concat(on.Points.Take(15).Select(p => p.EqWaypoint!)))
            run.Points.Add(new PathPointDef { EqWaypoint = at, OffsetX = -at[1] * .3048f, OffsetZ = at[0] * .3048f, FloorHint = at[2] * .3048f });
        return run;
    }

    /// <summary>Everyone in a zone, without changing the zone's own record.</summary>
    internal static (ZonePopulation Data, List<NpcDef> Npcs) Census(string zone)
    {
        var authored = ClassicZoneContentDatabase.GetZone(zone);
        if (authored != null && (zone == "gfaydark" || !HasPoints(zone)))
            lock (authored)
            {
                if (authored.Scripted is { } merged) return (merged, authored.Npcs.ToList());
                var quests = LoadQuests(zone);
                return (quests, authored.Npcs.Concat(quests.Points).ToList());
            }
        var content = Merge(zone, "", authored);
        return (content.Scripted!, content.Npcs);
    }

    private static bool HasPoints(string zone)
    {
        using var doc = Open(zone);
        return doc != null && doc.RootElement.GetProperty("points").GetArrayLength() > 0;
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

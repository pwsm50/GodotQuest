using CampCheck.Shared;
namespace CampCheck.Game.Content;

/// <summary>One creature of one zone, which debug mode can bring up anywhere.</summary>
internal sealed class CatalogMob
{
    /// <summary>The zone and the creature's number there, or its name when it has none. Saves keep this.</summary>
    public string Key { get; init; } = "";
    public string Zone { get; init; } = "";
    public string ZoneName => ZoneExits.NameOf(Zone);
    public string Name { get; init; } = "";
    public NpcKind Kind { get; init; }
    public int Level { get => Guard?.Level ?? field; init; }
    public int MaxLevel { get => Guard?.MaxLevel ?? field; init; }
    /// <summary>The zone's own record, for hand-written characters and for researched ones with a service or a quest.</summary>
    public NpcDef? Character { get; init; }
    public CreatureType? Type { get; init; }
    public string? Credit { get; init; }
    /// <summary>It only ever arrives as an attacker, so it attacks whatever its faction thinks.</summary>
    public bool Ambushes { get; init; }
    internal int ChoiceType { get; init; }
    /// <summary>The gate guards grow stronger once Kunark is open, so their numbers are looked up each time.</summary>
    private GuardVersion? Guard => GuardBook.Find(Type?.Id ?? (ChoiceType > 0 ? ChoiceType : Character?.NpcTypeId ?? 0))?.Now;

    public string Levels => MaxLevel > Level ? $"{Level}–{MaxLevel}" : Level.ToString();

    /// <summary>A copy that belongs to no spawn point, at a level this creature can have.</summary>
    public NpcDef Make(Random rng, int level = 0)
    {
        var def = Character?.SelectOccupant(rng, ChoiceType, true).Copy() ?? new NpcDef();
        string? credit = Credit ?? def.KillCreditId ?? Character?.Id;
        def.Detach();
        if (Type != null) def = def.As(Type, level > 0 ? level : rng.Next(Level, MaxLevel + 1));
        def.KillCreditId = credit;
        def.SummonedAs = Key;
        def.Ambushes = Ambushes;
        def.RespawnSeconds = float.PositiveInfinity;
        return def;
    }
}

/// <summary>
/// Every creature the game has data for, found by name. It is built from the same data as the zones, so a
/// summoned creature has its own level, health, faction, class, loot and scripted follow-ups.
/// </summary>
internal sealed class MobCatalog : NameSearch<CatalogMob>
{
    internal const int MaxCount = 20;
    private static readonly Lazy<MobCatalog> All = new(Build);
    internal static MobCatalog Catalog => All.Value;
    /// <summary>The zone the player is in. Its creatures come first in a search, and a shared name means the local one.</summary>
    internal static string Here { get; set; } = "";
    /// <summary>Reads the data ahead of time, off the main thread.</summary>
    internal static void Warm() => Task.Run(() => All.Value);

    private readonly Dictionary<string, ZonePopulation> _zones;
    private readonly Dictionary<string, CatalogMob> _byKey;
    private readonly Dictionary<string, List<NpcDef>> _people;
    // Asked from several threads at once.
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> _scriptTypes = new();
    internal IReadOnlyCollection<CatalogMob> Mobs => _byKey.Values;

    private MobCatalog(List<CatalogMob> mobs, Dictionary<string, ZonePopulation> zones, Dictionary<string, List<NpcDef>> people) : base(Sources(mobs), MaxCount, m => $"{m.ZoneName} · {m.Levels}")
    {
        _zones = zones;
        _people = people;
        _byKey = mobs.ToDictionary(m => m.Key);
        Prefer = m => JoinedZones.Holds(Here, m.Zone);
    }

    internal CatalogMob? ByKey(string key) => _byKey.GetValueOrDefault(key);
    internal CatalogMob? ByType(string zone, int type) => ByKey($"{JoinedContent.HomeOf(zone, type)}/{type}");
    /// <summary>The number quest scripts know a creature by. Greater Faydark's own spawns carry other numbers and go by name.</summary>
    internal int ScriptType(NpcDef def)
    {
        if (def.Creature != null || def.HomeZone is not { } home || !_zones.TryGetValue(home, out var zone)) return def.NpcTypeId;
        if (_scriptTypes.TryGetValue(def.SummonedAs!, out int known)) return known;
        return _scriptTypes[def.SummonedAs!] = zone.Types.Values.Where(t => t.Name.Equals(def.Name, StringComparison.OrdinalIgnoreCase)).OrderBy(t => Quests.QuestScripts.Find(home, t.Id, t.Name) == null).FirstOrDefault()?.Id ?? 0;
    }
    /// <summary>The data of a zone, and everyone with a place there.</summary>
    internal (ZonePopulation Data, IReadOnlyList<NpcDef> Npcs)? Zone(string zone) => _zones.TryGetValue(zone, out var z) ? (z, _people[zone]) : null;
    internal IReadOnlyList<SpawnEvent> Events(string zone) => _zones.TryGetValue(zone, out var z) ? z.Events : [];

    private static IEnumerable<Source> Sources(List<CatalogMob> mobs)
    {
        static string Place(CatalogMob m) => $"{m.Name} ({m.ZoneName}, {m.Levels})";
        var names = mobs.CountBy(m => Fold(m.Name)).ToDictionary();
        var places = mobs.CountBy(m => Fold(Place(m))).ToDictionary();
        return mobs.Select(m => new Source(m, m.Key, m.Name, names[Fold(m.Name)] == 1 ? m.Name
            : places[Fold(Place(m))] == 1 ? Place(m) : $"{Place(m)} [{m.Key[(m.Key.IndexOf('/') + 1)..]}]", m.ZoneName));
    }

    private static MobCatalog Build()
    {
        var mobs = new Dictionary<string, CatalogMob>();
        var zones = new Dictionary<string, ZonePopulation>();
        var people = new Dictionary<string, List<NpcDef>>();
        foreach (string code in ZonePopulation.Codes.Union(ClassicZoneContentDatabase.Zones.Keys).Order())
        {
            var (population, npcs) = ZonePopulation.Census(code);
            zones[code] = population;
            people[code] = npcs;
            var spawns = population.Points.Concat(npcs).Select(n => n.Point).OfType<SpawnPoint>().Distinct();
            var standing = spawns.Where(p => p.Event is not { Attacks: true }).SelectMany(p => p.Group.Entries).Select(e => e.Type).ToHashSet();
            var ambushers = population.Events.Where(e => e.Attacks).SelectMany(e => e.Spawn).Where(t => !standing.Contains(t)).ToHashSet();
            var hosts = npcs.Where(n => n.KeepsRole).ToLookup(n => Fold(n.Name));
            // Greater Faydark's own spawns have other numbers than its quest creatures, and the names decide which is which.
            var own = npcs.Where(n => n.Point == null || n.KeepsRole).ToList();
            var ownNames = code == "gfaydark" ? own.SelectMany(n => n.Choices?.Select(c => c.Name) ?? [n.Name]).ToHashSet(StringComparer.OrdinalIgnoreCase) : [];
            // The hand-written people have an apostrophe where the source has a grave accent.
            var names = new HashSet<string>();
            foreach (var type in population.Types.Values)
            {
                if (type.Unseen || ownNames.Contains(type.Name)) continue;
                names.Add(Fold(type.Name));
                string key = $"{code}/{type.Id}";
                mobs[key] = new CatalogMob
                {
                    Key = key, Zone = code, Name = hosts[Fold(type.Name)].FirstOrDefault()?.Name ?? type.Name, Kind = type.Kind, Level = type.Level, MaxLevel = Math.Max(type.Level, type.MaxLevel), Type = type,
                    Character = hosts[Fold(type.Name)].FirstOrDefault(), Credit = population.Credits.GetValueOrDefault(type.Id), Ambushes = ambushers.Contains(type.Id),
                };
            }
            foreach (var npc in own)
                foreach (var choice in npc.Choices?.Where(c => c.Weight > 0) ?? [null!])
                {
                    string name = choice?.Name ?? npc.Name;
                    if (names.Contains(Fold(name))) continue;
                    int type = choice?.Type ?? npc.SourceType ?? 0, level = choice?.Level ?? npc.Level;
                    string key = $"{code}/{(type > 0 && npc.Point == null ? type.ToString() : name)}";
                    // A quest creature may already hold the same number.
                    if (mobs.TryGetValue(key, out var taken) && taken.Type != null) key = $"{code}/{name}";
                    mobs.TryAdd(key, new CatalogMob { Key = key, Zone = code, Name = name, Kind = npc.Kind, Level = level, MaxLevel = level, Character = npc, ChoiceType = type });
                }
        }
        return new(mobs.Values.ToList(), zones, people);
    }
}

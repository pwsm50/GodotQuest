namespace CampCheck.Game.Content;

/// <summary>One creature of one zone, which debug mode can bring up anywhere.</summary>
internal sealed class CatalogMob
{
    /// <summary>The zone and the creature's number there, or its name when it has none. Saves keep this.</summary>
    public string Key { get; init; } = "";
    public string Zone { get; init; } = "";
    public string ZoneName => ClassicZoneContentDatabase.ZoneDisplayName(Zone);
    public string Name { get; init; } = "";
    public NpcKind Kind { get; init; }
    public int Level { get; init; }
    public int MaxLevel { get; init; }
    /// <summary>The zone's own record, for hand-written characters and for researched ones with a service or a quest.</summary>
    public NpcDef? Character { get; init; }
    public CreatureType? Type { get; init; }
    public string? Credit { get; init; }
    /// <summary>It only ever arrives as an attacker, so it attacks whatever its faction thinks.</summary>
    public bool Ambushes { get; init; }
    internal int ChoiceType { get; init; }

    public string Levels => MaxLevel > Level ? $"{Level}–{MaxLevel}" : Level.ToString();

    /// <summary>A copy that belongs to no spawn point, at a level this creature can have.</summary>
    public NpcDef Make(Random rng, int level = 0)
    {
        var def = Character?.SelectOccupant(rng, ChoiceType, true).Copy() ?? new NpcDef();
        string? credit = Credit ?? def.KillCreditId ?? Character?.Id;
        def.Detach();
        if (Type != null) def = def.As(Type, level > 0 ? level : rng.Next(Type.Level, Math.Max(Type.Level, Type.MaxLevel) + 1));
        def.KillCreditId = credit;
        def.SummonedAs = Key;
        def.Ambushes = Ambushes;
        def.RespawnSeconds = float.PositiveInfinity;
        return def;
    }
}

/// <summary>
/// Every creature that lives in a classic zone, found by name. It is built from the same data as the zones, so a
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
    internal IReadOnlyCollection<CatalogMob> Mobs => _byKey.Values;

    private MobCatalog(List<CatalogMob> mobs, Dictionary<string, ZonePopulation> zones) : base(Sources(mobs), MaxCount, m => $"{m.ZoneName} · {m.Levels}")
    {
        _zones = zones;
        _byKey = mobs.ToDictionary(m => m.Key);
        Prefer = m => m.Zone == Here;
    }

    internal CatalogMob? ByKey(string key) => _byKey.GetValueOrDefault(key);
    internal CatalogMob? ByType(string zone, int type) => ByKey($"{zone}/{type}");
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
        foreach (string code in ZonePopulation.Codes.Union(ClassicZoneContentDatabase.Zones.Keys).Order())
        {
            if (ZonePopulation.Merge(code, "", ClassicZoneContentDatabase.GetZone(code)) is not { } content) continue;
            var population = content.Npcs.FirstOrDefault(n => n.Point != null)?.Point!.Zone;
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (population != null)
            {
                zones[code] = population;
                var spawns = population.Points.Concat(content.Npcs.Where(n => n.Point != null)).Select(n => n.Point!).Distinct().ToList();
                var standing = spawns.Where(p => p.Event is not { Attacks: true }).SelectMany(p => p.Group.Entries).Select(e => e.Type).ToHashSet();
                foreach (var type in population.Types.Values)
                {
                    names.Add(type.Name);
                    string key = $"{code}/{type.Id}";
                    mobs[key] = new CatalogMob
                    {
                        Key = key, Zone = code, Name = type.Name, Kind = type.Kind, Level = type.Level, MaxLevel = Math.Max(type.Level, type.MaxLevel), Type = type,
                        Character = content.Npcs.FirstOrDefault(n => n.KeepsRole && n.Name.Equals(type.Name, StringComparison.OrdinalIgnoreCase)),
                        Credit = population.Credits.GetValueOrDefault(type.Id), Ambushes = !standing.Contains(type.Id),
                    };
                }
            }
            foreach (var npc in content.Npcs)
            {
                if (npc.Point != null && !npc.KeepsRole || names.Contains(npc.Name)) continue;
                foreach (var choice in npc.Choices?.Where(c => c.Weight > 0) ?? [null!])
                {
                    string name = choice?.Name ?? npc.Name;
                    int type = choice?.Type ?? npc.SourceType ?? 0, level = choice?.Level ?? npc.Level;
                    string key = $"{code}/{(type > 0 && npc.Point == null ? type.ToString() : name)}";
                    mobs.TryAdd(key, new CatalogMob { Key = key, Zone = code, Name = name, Kind = npc.Kind, Level = level, MaxLevel = level, Character = npc, ChoiceType = type });
                }
            }
        }
        return new(mobs.Values.ToList(), zones);
    }
}

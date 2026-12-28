using System.Text.Json;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Content;

/// <summary>One set of a guard's numbers. The hit points are those of the lowest level.</summary>
/// <param name="Resist">What it resists every kind of magic with, where the creature data describes the other version.</param>
internal sealed record GuardVersion(int Level, int MaxLevel, int Hp, int DamageMin, int DamageMax, float AttackDelay, int? Resist)
{
    internal bool Fits(int level) => level >= Level && level <= MaxLevel;
    internal int Roll(Random rng) => rng.Next(Level, MaxLevel + 1);

    /// <summary>
    /// The creature data describes the later guard, whom magic and plain weapons cannot touch.
    /// This one still had the resistances of its fellows.
    /// </summary>
    internal MobProfile Adjust(MobProfile profile) => Resist is not { } resist ? profile : profile with
    {
        Level = Level,
        Resists = new[] { ResistType.Magic, ResistType.Fire, ResistType.Cold, ResistType.Poison, ResistType.Disease }.ToDictionary(r => r, _ => resist),
        Specials = profile.Specials.Where(s => s.Key is not (MobSpecial.MagicImmune or MobSpecial.MagicWeaponOnly)).ToDictionary(s => s.Key, s => s.Value),
    };
}

/// <summary>
/// What the spawn data does not know about the city guards: who else is one, and what they were like before a patch of
/// May 2000 made those at the gates far stronger. Guards.json comes from tools/build-guards.cjs, and
/// docs/reference/guards.md describes the rules.
/// </summary>
internal sealed class GuardBook
{
    private static readonly Lazy<Dictionary<int, GuardBook>> Book = new(Load);

    /// <summary>The spawn data calls it an ordinary townsperson.</summary>
    internal bool IsGuard { get; private init; }
    private GuardVersion? Before { get; init; }
    private GuardVersion? After { get; init; }
    /// <summary>The expansion that brought the later version.</summary>
    private int Since { get; init; }
    /// <summary>How long it took to come back while only the classic game was open, or 0 for no difference.</summary>
    private float ClassicRespawnSeconds { get; init; }

    internal static GuardBook? Find(int type) => Book.Value.GetValueOrDefault(type);
    internal static IEnumerable<KeyValuePair<int, GuardBook>> All => Book.Value;

    internal bool HasTwoVersions => After != null;
    /// <summary>The numbers in force with the expansions that are open, or null for those of the spawn data.</summary>
    internal GuardVersion? Now => After != null && Expansions.Has(Since) ? After : Before;
    /// <summary>The versions never share a level, so the level tells which one a creature is.</summary>
    internal GuardVersion? At(int level) => After != null && level >= After.Level ? After : Before;
    internal float RespawnSeconds => Expansions.Open == Expansions.Classic ? ClassicRespawnSeconds : 0f;

    /// <summary>The level a guard from a save has today. A save can be older than these numbers or than the last expansion.</summary>
    internal static int Restore(int type, int level) => Find(type)?.Now is { } now && !now.Fits(level) ? now.Level : level;

    private static Dictionary<int, GuardBook> Load()
    {
        using var stream = typeof(GuardBook).Assembly.GetManifestResourceStream("Guards.json")!;
        using var doc = JsonDocument.Parse(stream);
        static int Number(JsonElement e, string name, int missing = 0) => e.TryGetProperty(name, out var v) ? v.GetInt32() : missing;
        static GuardVersion? Version(JsonElement e, string name)
        {
            if (!e.TryGetProperty(name, out var v)) return null;
            int level = Number(v, "lv");
            var hit = v.GetProperty("d");
            return new(level, Number(v, "lx", level), Number(v, "hp"), hit[0].GetInt32(), hit[1].GetInt32(), hit[2].GetInt32() * .1f, v.TryGetProperty("mr", out var mr) ? mr.GetInt32() : null);
        }
        return doc.RootElement.GetProperty("guards").EnumerateObject().ToDictionary(p => int.Parse(p.Name), p => new GuardBook
        {
            IsGuard = Number(p.Value, "guard") > 0, Before = Version(p.Value, "before"), After = Version(p.Value, "after"),
            Since = Number(p.Value, "since"), ClassicRespawnSeconds = Number(p.Value, "minutes") * 60f,
        });
    }
}

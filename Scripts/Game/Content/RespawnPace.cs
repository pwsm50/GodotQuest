using CampCheck.Game.Combat;

namespace CampCheck.Game.Content;

/// <summary>
/// How fast the dead come back, as the host has set it: one rate for ordinary creatures and one for named ones, in percent of the time that
/// EverQuest gives them. It counts at once, also for those who are waiting already, because their timers just run faster or slower.
/// Raid bosses keep their own times. docs/reference/respawn-times.md
/// </summary>
internal static class RespawnPace
{
    /// <summary>How much faster than usual a timer runs.</summary>
    internal static float Of(NpcDef def)
    {
        var rates = RecoveryRates.Current;
        return rates.Respawn == 100 && rates.RespawnNamed == 100 ? 1f : 100f / PercentOf(def);
    }

    /// <summary>What a respawn takes, in percent of its usual time.</summary>
    /// <param name="def">Who has died there.</param>
    internal static int PercentOf(NpcDef def) => def.Point is { } point ? Percent(point.Zone.PaceOf(point, def.OccupantType)) : Percent(IsNamed(def) ? RespawnKind.Named : RespawnKind.Normal);

    internal static int Percent(RespawnKind kind) => kind switch { RespawnKind.Raid => 100, RespawnKind.Named => RecoveryRates.Current.RespawnNamed, _ => RecoveryRates.Current.Respawn };

    internal static bool IsProper(string name) => name.Length > 0 && char.IsUpper(name[0]) && !name.StartsWith("A ") && !name.StartsWith("An ");

    // Greater Faydark keeps its own list, where every place stands alone.
    private static bool IsNamed(NpcDef def) => def.Kind == NpcKind.Mob && (def.Choices is { } all ? all.Any(c => c.Weight > 0 && IsProper(c.Name)) : IsProper(def.Name));
}

internal enum RespawnKind : byte { Normal, Named, Raid }

internal sealed partial class ZonePopulation
{
    /// <summary>A named creature that has more places than this wanders in for any creature of the zone, and those stay ordinary.</summary>
    private const int MostPlacesOfACamp = 5;
    /// <summary>EverQuest writes some whole kinds with a capital, such as the Burynai excavators. Of a named creature there is one, rarely two.</summary>
    private const double MostOfAName = 2;

    private HashSet<string>? _kinds;
    private readonly Dictionary<SpawnGroup, RespawnKind?> _paces = new();

    /// <summary>
    /// Which rate a place follows. Where a named creature has its camp, the placeholders follow the rate of the named, since they decide how
    /// soon it comes. Where it is one of many who wander, only its own death does.
    /// </summary>
    /// <param name="type">Who has died there.</param>
    internal RespawnKind PaceOf(SpawnPoint point, int type)
    {
        if (!_paces.TryGetValue(point.Group, out var pace))
        {
            var all = point.Group.Entries.Select(e => e.Type).Concat(point.Event?.Spawn ?? []).Concat(point.Event?.Sets.SelectMany(s => s.Types) ?? []).Where(t => t != 0).Distinct().ToList();
            if (all.Any(IsRaid)) pace = RespawnKind.Raid;
            else if (!all.Any(IsNamed)) pace = RespawnKind.Normal;
            else if (point.Event != null || Points.Count(p => p.Point!.Group.Id == point.Group.Id && p.Point.Event == null) <= MostPlacesOfACamp) pace = RespawnKind.Named;
            _paces[point.Group] = pace;
        }
        return pace ?? (IsNamed(type) ? RespawnKind.Named : RespawnKind.Normal);
    }

    private bool IsRaid(int type) => RaidMobs.Find(type) != null || Types.TryGetValue(type, out var known) && known.Raid;

    private bool IsNamed(int type)
        => Types.TryGetValue(type, out var known) && known.Kind == NpcKind.Mob && RespawnPace.IsProper(known.Name) && !(_kinds ??= Kinds()).Contains(known.Name);

    /// <summary>Names of which more are up at once than there can be of somebody.</summary>
    private HashSet<string> Kinds()
    {
        var up = new Dictionary<string, double>();
        foreach (var places in Points.Where(p => p.Point!.Event == null).GroupBy(p => p.Point!.Group))
        {
            var group = places.Key;
            double total = group.Entries.Sum(e => (double)e.Weight), taken = group.Limit > 0 ? Math.Min(group.Limit, places.Count()) : places.Count();
            if (total <= 0) continue;
            foreach (var e in group.Entries)
                if (e.Type != 0 && Types.TryGetValue(e.Type, out var type) && RespawnPace.IsProper(type.Name))
                {
                    double here = taken * e.Weight / total;
                    up[type.Name] = up.GetValueOrDefault(type.Name) + (type.Limit > 0 ? Math.Min(type.Limit, here) : here);
                }
        }
        return up.Where(n => n.Value > MostOfAName).Select(n => n.Key).ToHashSet();
    }
}

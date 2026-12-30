using CampCheck.Game.Combat;

namespace CampCheck.Game.Content;

/// <summary>The raid bosses of every zone, for the guild to say which of them earn points. docs/reference/dkp.md</summary>
internal static class BossBook
{
    private static readonly Lazy<Dictionary<string, List<string>>> Book = new(() => MobCatalog.Catalog.Mobs.Where(IsBoss)
        .GroupBy(m => m.Zone).ToDictionary(z => z.Key, z => z.OrderBy(m => m.Level).ThenBy(m => m.Name).Select(m => m.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList()));
    private static Task? _reading;

    private static bool IsBoss(CatalogMob mob) => mob.Type is { } type ? type.Raid || RaidMobs.Find(type.Id) != null : RaidMobs.Find(mob.ChoiceType) != null;

    /// <summary>False while it is still being read, which takes a moment the first time.</summary>
    internal static bool IsReady
    {
        get
        {
            if (Book.IsValueCreated) return true;
            _reading ??= Task.Run(() => _ = Book.Value);
            return false;
        }
    }

    internal static IReadOnlyList<string> In(string zone) => Book.Value.GetValueOrDefault(zone) ?? [];
    /// <summary>The zones with bosses that players can get to now, from the oldest expansion on.</summary>
    internal static List<string> Zones => Book.Value.Keys.Where(z => Expansions.Has(ZoneExits.Era(z))).OrderBy(ZoneExits.Era).ThenBy(ZoneExits.NameOf).ToList();
}

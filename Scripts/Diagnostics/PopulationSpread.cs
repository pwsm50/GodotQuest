using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// How a zone's creatures are spread over it while they walk for twenty minutes. CAMP_CHECK_SPREAD=1 with
/// CAMP_CHECK_POPULATION=zone,zone runs it. CAMP_CHECK_SPREAD=&lt;folder&gt; also writes where everyone was, for maps.
/// </summary>
internal static class PopulationSpread
{
    private const float Units = .3048f, Together = 60f;
    private const int Minutes = 20;

    internal static int Run(GameplaySession game, WorldSession world)
    {
        var content = game.Content;
        if (content.Population is not { } data) { GD.Print($"SPREAD {world.ZoneCode} has no population"); return 1; }
        var all = content.Populated;
        content.Viewer = new(0, -9999, 1e6f);
        int errors = 0;
        // Creatures that share a route without an order must not all stand at the same stop.
        var shared = all.Where(n => n.IsAlive && n.Route is { Wander: WanderKind.Random or WanderKind.NearestTen or WanderKind.NearestFive, Points.Count: > 5 })
            .GroupBy(n => n.Route!).Where(g => g.Count() >= 12).ToList();
        var places = new List<string>();
        // How many of a route's own stops lie together sets what is normal for it.
        var normal = shared.ToDictionary(g => g.Key.Id, g => (float)g.Key.Points.Max(a => g.Key.Points.Count(b =>
            MathF.Abs(a.OffsetX - b.OffsetX) < Together && MathF.Abs(a.OffsetZ - b.OffsetZ) < Together)) / g.Key.Points.Count);
        var sum = shared.ToDictionary(g => g.Key.Id, _ => 0f);
        for (int minute = 0; minute <= Minutes; minute++)
        {
            foreach (var n in all.Where(n => n.IsAlive))
                places.Add(System.FormattableString.Invariant($"{minute},{n.Def.SourcePoint},{n.Name},{n.WorldZ / Units:0},{-n.WorldX / Units:0},{n.WorldY / Units:0}"));
            foreach (var group in shared)
            {
                var up = group.Where(n => n.IsAlive).ToList();
                if (up.Count < 12) continue;
                int most = up.Max(a => up.Count(b => System.Numerics.Vector3.Distance(a.WorldPosition, b.WorldPosition) < Together));
                sum[group.Key.Id] += (float)most / up.Count / (Minutes + 1);
            }
            for (int i = 0; i < 120; i++) content.Tick(.5f);
        }
        foreach (var (route, share) in sum)
            if (share > normal[route] + .25f) { errors++; GD.Print($"SPREAD {world.ZoneCode} ISSUE on average {share:P0} of those on {route} stood together, {normal[route]:P0} of its stops do"); }
        if (OS.GetEnvironment("CAMP_CHECK_SPREAD") is { Length: > 1 } folder)
            File.WriteAllLines(Path.Combine(folder, world.ZoneCode + ".csv"), places);
        GD.Print($"SPREAD {world.ZoneCode}: {data.Points.Count} spawn points, {all.Count(n => n.IsAlive)} alive, {all.Count(n => n.Lost)} without a place, "
            + $"{shared.Count} shared routes, on average at most {sum.Values.DefaultIfEmpty().Max():P0} of one together");
        return errors;
    }
}

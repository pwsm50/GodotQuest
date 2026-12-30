using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// How much daylight reaches a spot. CAMP_CHECK_FEEL_ONLY=daylight with --zone, CAMP_CHECK_ONLINE_ONLY=daylight on a server.
/// CAMP_CHECK_DAYLIGHT=scout lists the largest dark places of the zone. It puts a tunnel, a canopy, a house and a cellar high
/// over the zone, so any zone will do.
/// </summary>
internal static class DaylightChecks
{
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        if (world.Sky.DayForTest is not { } day) { check(world.Sky.Mood.Indoors, "a zone that lies indoors as a whole needs none"); return; }
        for (double waited = 0; !day.Ready && waited < 20; waited += .1) await Wait(.1);
        check(day.Ready, $"known {(day.GridForTest is { } first ? $"in {first.Milliseconds:F0} ms, {first.Covered:N0} covered cells" : "never")}");
        if (!day.Ready) return;
        var (stains, spots) = day.StainsForTest();
        check(spots > 0 && stains <= spots / 1000, $"far away {stains} of {spots:N0} spots of open ground are taken for covered");
        if (OS.GetEnvironment("CAMP_CHECK_DAYLIGHT") == "scout") { Scout(world); return; }

        if (DisplayServer.GetName() != "headless")
        {
            await Wait(.2);
            var left = world.Sky.InsideLightForTest;
            check(world.Sky.InsideForTest && left.Y is > .02f and < .95f, $"inside {left.Y:P0} of the light of the sky is left at this hour");
            var view = game.GetViewport().GetViewportRid();
            RenderingServer.ViewportSetMeasureRenderTime(view, true);
            var costs = new[] { new List<double>(), new List<double>() };
            for (int turn = 0; turn < 4; turn++)
            {
                ZoneSky.InsideOffForTest = turn % 2 == 0;
                for (int i = 0; i < 8; i++)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    if (i >= 3) costs[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(view));
                }
            }
            RenderingServer.ViewportSetMeasureRenderTime(view, false);
            double Typical(List<double> all) => all.Order().ElementAt(all.Count / 2);
            GD.Print($"DAYLIGHT a picture takes {Typical(costs[0]):F2} ms without and {Typical(costs[1]):F2} ms with the light inside");
        }

        // Somebody else's eye 90 m away: the picture has to hold the new grid, without being another picture.
        var kept = day.PictureForTest;
        int past = day.Moves;
        if (game.GetViewport().GetCamera3D() is { } eye)
        {
            var other = new Camera3D { Position = eye.GlobalPosition + new Vector3(90, 0, 40), Far = 20f };
            game.AddChild(other);
            other.MakeCurrent();
            for (double waited = 0; day.Moves == past && waited < 20; waited += .1) await Wait(.1);
            await Wait(.2);
            bool same = day.Moves > past && day.PictureForTest == kept;
            if (same && DisplayServer.GetName() != "headless")
            {
                var shown = kept!.GetData();
                var meant = day.GridForTest!.Slices();
                for (int i = 0; i < meant.Count; i++) same &= shown[i].GetData().AsSpan().SequenceEqual(meant[i].GetData());
            }
            check(same, $"after {day.Moves - past} move(s) of the grid the same picture holds the new one");
            eye.MakeCurrent();
            other.QueueFree();
        }

        // Far above everything, so that only these shapes count.
        var walls = world.Zone.Walls;
        var ground = walls.Ground;
        var middle = new Vector3(Mathf.Round(ground.GetCenter().X) + .3f, 3000.4f, Mathf.Round(ground.GetCenter().Y) + .2f);
        var shapes = new List<Vector3>();
        void Sheet(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => shapes.AddRange([a, b, c, a, c, d, c, b, a, d, c, a]);
        void Flat(Vector3 at, float wide, float deep, bool up)
        {
            Vector3 b = at + new Vector3(wide, 0, 0), c = at + new Vector3(wide, 0, deep), d = at + new Vector3(0, 0, deep);
            if (up) Sheet(at, d, c, b); else Sheet(at, b, c, d);
        }
        void Wall(Vector3 from, Vector3 to, float high) => Sheet(from, to, to + Vector3.Up * high, from + Vector3.Up * high);
        Flat(middle + new Vector3(-90, 0, -90), 180, 180, true);
        // A tunnel 60 m long, 8 m wide and 5 m high, open at one end.
        var tunnel = middle + new Vector3(-70, 0, -60);
        Flat(tunnel + Vector3.Up * 5, 60, 8, false);
        Wall(tunnel, tunnel + new Vector3(60, 0, 0), 5);
        Wall(tunnel + new Vector3(0, 0, 8), tunnel + new Vector3(60, 0, 8), 5);
        Wall(tunnel + new Vector3(60, 0, 0), tunnel + new Vector3(60, 0, 8), 5);
        // A canopy of 10 by 10 m.
        var canopy = middle + new Vector3(-50, 0, 0);
        Flat(canopy + Vector3.Up * 4, 10, 10, false);
        // A house with a door of 1.4 by 2.5 m, and one without.
        var house = middle + new Vector3(10, 0, 0);
        var cellar = middle + new Vector3(40, 0, 0);
        foreach (var at in new[] { house, cellar })
        {
            Flat(at + Vector3.Up * 4, 9, 9, false);
            Wall(at, at + new Vector3(0, 0, 9), 4);
            Wall(at + new Vector3(9, 0, 0), at + new Vector3(9, 0, 9), 4);
            Wall(at + new Vector3(0, 0, 9), at + new Vector3(9, 0, 9), 4);
            if (at == cellar) { Wall(at, at + new Vector3(9, 0, 0), 4); continue; }
            Wall(at, at + new Vector3(4, 0, 0), 4);
            Wall(at + new Vector3(5.4f, 0, 0), at + new Vector3(9, 0, 0), 4);
            Wall(at + new Vector3(4, 2.5f, 0), at + new Vector3(5.4f, 2.5f, 0), 1.5f);
        }
        walls.AddForTest([.. shapes]);
        Vector3 From(Vector3 eye) => new(Mathf.Round(eye.X / 16f) * 16f - 96f, Mathf.Round(eye.Y / 8f) * 8f - 32f, Mathf.Round(eye.Z / 16f) * 16f - 96f);
        var grid = new DaylightGrid(walls, From(middle));
        float At(Vector3 place) => grid.At(place).Light;
        float open = At(middle + new Vector3(0, 1.5f, 40)), shade = At(canopy + new Vector3(5, 1.5f, 5)), room = At(house + new Vector3(5, 1.5f, 6)), dark = At(cellar + new Vector3(5, 1.5f, 5));
        check(open > .99f && At(middle + new Vector3(0, .05f, 40)) > .97f, $"open ground is light ({open:F2}), also right at the ground ({At(middle + new Vector3(0, .05f, 40)):F2})");
        check(shade > .8f, $"below a canopy with open sides it stays light ({shade:F2})");
        check(room < .35f, $"a house with an open door is dark inside ({room:F2})");
        check(dark < .01f, $"a cellar without a door is black ({dark:F2})");
        var way = Enumerable.Range(-6, 60).Select(x => At(tunnel + new Vector3(x + .5f, 1.5f, 4))).ToArray();
        check(way[0] > .97f && way[36] < .05f, $"a tunnel: {string.Join(" ", way.Where((_, i) => i % 6 == 0).Select(v => $"{v:F2}"))}");
        check(way.Zip(way.Skip(1)).All(p => p.Second <= p.First + .02f && p.First - p.Second < .17f), $"it darkens step by step, by at most {way.Zip(way.Skip(1)).Max(p => p.First - p.Second):F2} a meter");
        var moved = new DaylightGrid(walls, From(middle + new Vector3(16, 8, -16)));
        float most = 0f;
        var dice = new Random(4);
        for (int i = 0; i < 4000; i++)
        {
            var spot = middle + new Vector3(dice.NextSingle() * 100 - 50, 1f + dice.NextSingle() * 9, dice.NextSingle() * 100 - 50);
            most = Mathf.Max(most, Mathf.Abs(grid.At(spot).Light - moved.At(spot).Light));
        }
        check(most < .06f, $"nothing jumps when the grid moves on ({most:F3})");

        int moves = day.Moves;
        float before = Daylight.At(world.Player!.GlobalPosition + Vector3.Up * 200f);
        check(before > .99f, $"high in the air it is day ({before:F2})");
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 1000; i++) Daylight.At(world.Player.GlobalPosition);
        check(watch.Elapsed.TotalMilliseconds < 20, $"asking costs {watch.Elapsed.TotalMilliseconds:F2} microseconds");
        check(day.Moves == moves, "the grid holds still while nobody moves");
    }

    /// <summary>Floors under a ceiling to which little daylight comes, by squares of 20 m.</summary>
    private static void Scout(WorldSession world)
    {
        var ground = world.Zone.Walls.Ground;
        var space = world.Zone.GetWorld3D().DirectSpaceState;
        var found = new Dictionary<(int X, int Z), List<(Vector3 At, float Light)>>();
        for (float x = ground.Position.X; x < ground.End.X; x += 180)
            for (float z = ground.Position.Y; z < ground.End.Y; z += 180)
            {
                var grids = new Dictionary<int, DaylightGrid>();
                for (float px = x + 2; px < x + 180; px += 4)
                    for (float pz = z + 2; pz < z + 180; pz += 4)
                    {
                        float from = 400f;
                        for (int layer = 0; layer < 6; layer++)
                        {
                            if (space.IntersectRay(PhysicsRayQueryParameters3D.Create(new Vector3(px, from, pz), new Vector3(px, -400, pz), 1)) is not { Count: > 0 } hit) break;
                            var at = (Vector3)hit["position"];
                            if (from < 400f && ((Vector3)hit["normal"]).Y > .7f && from - at.Y is > 2.5f and < 25f)
                            {
                                int story = Mathf.FloorToInt(at.Y / 40f);
                                if (!grids.TryGetValue(story, out var grid)) grids[story] = grid = new DaylightGrid(world.Zone.Walls, new Vector3(Mathf.Floor(x) - 6, story * 40f - 10, Mathf.Floor(z) - 6));
                                var (light, air) = grid.At(at + Vector3.Up * 1.5f);
                                if (air > .5f && light < .5f)
                                {
                                    var key = (Mathf.FloorToInt(px / 20f), Mathf.FloorToInt(pz / 20f));
                                    if (!found.TryGetValue(key, out var list)) found[key] = list = [];
                                    list.Add((at, light));
                                }
                            }
                            from = at.Y - .3f;
                        }
                    }
            }
        foreach (var (key, list) in found.OrderByDescending(f => f.Value.Count).Take(70)) GD.Print($"DAYLIGHT dark {list.Count} at {list[list.Count / 2].At}, light {list.Average(l => l.Light):F2}");
    }
}

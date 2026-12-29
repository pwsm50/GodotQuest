using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Getting out of the water: small and large races swim against edges and slopes all over the loaded zone, with nothing but the
/// key for forward. CAMP_CHECK_FEEL_ONLY=climbout with --zone; --fixed-fps 60 makes it quick.
/// </summary>
internal static class ClimbOutChecks
{
    /// <summary>The same in East Freeport on a server, with a second player who watches. CAMP_CHECK_ONLINE_ONLY=climbout.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<bool, string> check, Func<Func<bool>, string, double, Task> until)
    {
        await app.TravelAsync(app.World!, "freporte", null);
        var game = app.World!.Gameplay!;
        var player = app.World.Player!;
        await until(() => game.IsShared && game.HasCreatures, "the zone from the server", 120);
        check(await friend.EnterAsync(character, "freporte", look, game.MoveNow()) == null, "the friend comes to East Freeport");
        // The stand-in model has no swimming animation, so what counts is where they are.
        var heard = new List<Vector3>();
        friend.Moved += (_, move) => heard.Add(new(move.X, move.Y, move.Z));
        check(await Run(game, app.World, 3), "the player gets out of the water everywhere");
        int below = heard.Count(p => app.World.Water!.Contains(p + Vector3.Up * .5f)), above = heard.Count - below;
        check(below > 5 && above > 5, $"the friend sees them in the water ({below} times) and out of it ({above} times)");
        check(app.Online is { } && player.FallRescueCount == 0, "and the server lets them");
    }

    private readonly record struct Shore(Vector3 From, Vector3 Way, float Height, bool Slope);

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, int each = 12)
    {
        var player = world.Player!;
        if (world.Water is not { } water) { GD.Print($"CLIMBOUT ok   {world.ZoneCode} has no water"); return true; }
        game.Character.DebugUnkillable = true;
        int failures = 0;
        var shores = await Shores(world, water);
        // By height over the water: what everybody must get onto, and what is too high.
        var kinds = new (string Name, Func<Shore, bool> Is, bool Must)[]
        {
            ("slopes", s => s.Slope, true),
            ("edges just under the water", s => !s.Slope && s.Height is >= -.5f and < -.1f, true),
            ("edges level with the water", s => !s.Slope && s.Height is >= -.1f and < .15f, true),
            ("edges up to 0.5 m over it", s => !s.Slope && s.Height is >= .15f and < .5f, true),
            ("edges of 0.5 to 1 m", s => !s.Slope && s.Height is >= .5f and < .95f, true),
            ("edges of 1 to 3 m, which are too high,", s => !s.Slope && s.Height is >= .95f and < 3f, false),
        };
        foreach (var race in new[] { RaceId.Gnome, RaceId.Human, RaceId.Ogre })
        {
            player.SetRaceSize(ClassicHeights.GetHeightFeet(race));
            foreach (var (name, fits, must) in kinds)
            {
                var some = shores.Where(fits).Take(each).ToList();
                if (some.Count == 0) { if (race == RaceId.Gnome) GD.Print($"CLIMBOUT {world.ZoneCode} has no {name}"); continue; }
                int up = 0;
                string stuck = "";
                foreach (var s in some)
                {
                    if (await Out(s)) up++;
                    else stuck += $" ({s.From.X:F1}, {s.From.Z:F1} toward {s.Way.X:F2}, {s.Way.Z:F2}, {s.Height:F2} m)";
                }
                bool good = !must || up == some.Count;
                if (!good) failures++;
                GD.Print($"CLIMBOUT {(good ? "ok  " : "FAIL")} {world.ZoneCode}, {race}: out at {up} of {some.Count} {name}{(must ? stuck : "")}");
            }
        }
        player.SetTestInput(Vector2.Zero);
        GD.Print($"CLIMBOUT finished {world.ZoneCode}: {failures} failures, {shores.Count} shores");
        return failures == 0;

        async Task<bool> Out(Shore s)
        {
            var start = s.From;
            for (int i = 0; i < 40; i++, start -= s.Way * .25f)
            {
                using var ray = PhysicsRayQueryParameters3D.Create(start, start + Vector3.Down * (player.VisualHeightMeters + .3f), PlayerController.Solids);
                if (world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(ray).Count == 0) break;
            }
            player.TeleportTo(start - s.Way * .4f + Vector3.Down * player.VisualHeightMeters * .85f);
            // Up to the surface with the key for that, and then let go of it.
            player.SetTestInput(Vector2.Zero, true);
            for (int i = 0; i < 30; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
            player.SetTestInput(Vector2.Zero);
            for (int i = 0; i < 270; i++)
            {
                float yaw = world.CameraRig.Yaw;
                player.SetTestInput(new(s.Way.Dot(new(MathF.Cos(yaw), 0f, -MathF.Sin(yaw))), s.Way.Dot(new(-MathF.Sin(yaw), 0f, -MathF.Cos(yaw)))));
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
                if (!player.IsSwimming && player.IsGrounded && player.GlobalPosition.Y > s.From.Y + MathF.Min(s.Height, 0f) - player.VisualHeightMeters * .45f) return true;
            }
            if (s.Height < .95f)
                GD.Print($"CLIMBOUT note stuck at {s.From}: {player.GlobalPosition - s.From} from the start, swimming {player.IsSwimming}, on a floor {player.IsOnFloor()}, against {string.Join(' ', Enumerable.Range(0, player.GetSlideCollisionCount()).Select(k => player.GetSlideCollision(k)).Select(c => $"{c.GetNormal()} at {c.GetPosition() - s.From}"))}");
            return false;
        }
    }

    /// <summary>Places at the surface of deep water, a little way off from something solid.</summary>
    private static async Task<List<Shore>> Shores(WorldSession world, ZoneRegions water)
    {
        var found = new List<Shore>();
        var rng = new Random(11);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var b = world.Meta.Bounds;
        var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
        bool Ray(Vector3 from, Vector3 to, out Vector3 at, out Vector3 normal)
        {
            using var ray = PhysicsRayQueryParameters3D.Create(from, to, PlayerController.Solids);
            var hit = space.IntersectRay(ray);
            (at, normal) = hit.Count == 0 ? (default, default) : (hit["position"].AsVector3(), hit["normal"].AsVector3());
            return hit.Count > 0;
        }
        for (int i = 0; i < 1500000 && found.Count < 600; i++)
        {
            // A game that stands still for ten seconds loses its server.
            if (watch.ElapsedMilliseconds > 50)
            {
                await world.WorldRoot.ToSignal(world.WorldRoot.GetTree(), SceneTree.SignalName.PhysicsFrame);
                watch.Restart();
            }
            var p = new Vector3(Mathf.Lerp(b.MinX, b.MaxX, rng.NextSingle()), Mathf.Lerp(b.MinY, b.MaxY, rng.NextSingle()), Mathf.Lerp(b.MinZ, b.MaxZ, rng.NextSingle()));
            if (!water.Contains(p)) continue;
            float top = p.Y;
            while (top < p.Y + 60f && water.Contains(p with { Y = top + .5f })) top += .5f;
            while (water.Contains(p with { Y = top + .02f })) top += .02f;
            var from = p with { Y = top };
            // Deep and open enough for an ogre.
            if (Ray(from + Vector3.Up * 3f, from + Vector3.Down * 3.2f, out _, out _)) continue;
            foreach (float turn in new[] { rng.NextSingle() * MathF.Tau, rng.NextSingle() * MathF.Tau })
            {
                var way = new Vector3(MathF.Cos(turn), 0f, MathF.Sin(turn));
                if (Ray(from, from - way * 1.2f, out _, out _) || Ray(from, from + way * 1.5f, out _, out _)) continue;
                if (!Ray(from + Vector3.Down * .6f, from + Vector3.Down * .6f + way * 9f, out var wall, out var normal)) continue;
                var level = normal with { Y = 0f };
                bool slope = MathF.Abs(normal.Y) > .75f;
                if (level.Length() < .1f || way.Dot(-level.Normalized()) < .8f) continue;
                way = -level.Normalized();
                // What is up there, two steps in, and room for an ogre above it.
                if (!Ray(wall with { Y = top + 3.4f } + way * .8f, wall with { Y = top - 1f } + way * .8f, out var tread, out var up) || up.Y < .75f || tread.Y > top + 3f) continue;
                if (Ray(tread + Vector3.Up * .2f, tread + Vector3.Up * 4f, out _, out _) || Ray(tread + Vector3.Up * 1.5f, tread + Vector3.Up * 1.5f + way * 2f, out _, out _)) continue;
                if (Ray(from + Vector3.Up * .8f, wall with { Y = top + .8f } + way * .5f, out _, out _) && tread.Y < top + .7f) continue;
                if (slope && tread.Y < top - .6f) continue;
                // No posts or walls beside the way.
                var side = way.Cross(Vector3.Up) * .8f;
                if (new[] { -1f, -.5f, .5f, 1f }.Any(x => Ray(from + side * x + Vector3.Up * 1.2f, tread + side * x + way * .8f + Vector3.Up * 1.2f, out _, out _))) continue;
                if (found.Any(f => f.From.DistanceTo(from) < 2f)) continue;
                var start = wall with { Y = top } - way * 1.8f;
                if (Ray(start + Vector3.Up * 3f, start + Vector3.Down * (slope ? 1.2f : 2.4f), out _, out _)) continue;
                found.Add(new(start, way, tread.Y - top, slope));
            }
        }
        return found;
    }
}

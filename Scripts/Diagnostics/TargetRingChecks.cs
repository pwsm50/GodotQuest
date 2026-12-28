using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The ring around the target on a made-up landscape: a steep hill, a mound, steps, a wall, a trunk, a bridge and a hole.
/// CAMP_CHECK_FEEL_ONLY=ring with --zone, with a display also pictures. CAMP_CHECK_ONLINE_ONLY=ring follows the creatures of a server.
/// </summary>
internal static class TargetRingChecks
{
    /// <summary>The ring stays on the ground below creatures that walk about.</summary>
    internal static async Task<bool> Walking(GameplaySession game, WorldSession world, float seconds = 6f)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"RING {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var ring = game.Actors.Ring;
        game.Actors.ConfigureMarker(new GameSettings(false) { OutlineTargets = false }, game.Character);
        var player = world.Player!.GlobalPosition;
        int looked = 0, off = 0, without = 0;
        float moved = 0f;
        foreach (var npc in game.Content.Npcs.Where(n => n.IsAlive).OrderBy(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceSquaredTo(player)).Take(6).ToArray())
        {
            game.Actors.SetTarget(npc);
            Vector3 last = new(npc.WorldX, npc.WorldY, npc.WorldZ);
            for (double left = seconds / 6f; left > 0; left -= game.GetProcessDeltaTime())
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (!npc.IsAlive || !ring.Visible) break;
                Vector3 feet = new(npc.WorldX, npc.WorldY, npc.WorldZ);
                moved += feet.DistanceTo(last);
                last = feet;
                looked++;
                if (new Vector2(ring.Center.X - feet.X, ring.Center.Z - feet.Z).Length() > .3f) off++;
                if (!ring.OnGround && float.IsFinite(world.ClosestSlope(feet.X, feet.Z, feet.Y, .5f))) without++;
            }
        }
        Check(looked > 20 && off == 0, $"the ring stays with its target ({off} of {looked} frames beside it, {moved:0.0} m walked)");
        Check(looked > 20 && without == 0, $"it lies on the ground wherever there is some ({without} of {looked} frames without)");
        GD.Print($"RING ground collected {ring.Gathered} times, at most {ring.SlowestMs:0.00} ms");
        game.Actors.SetTarget(null);
        return ok;
    }

    /// <summary>The zone's own ground around its creatures: whether the ring finds it, and pictures of the steepest places.</summary>
    private static async Task Around(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, double, Task>? capture)
    {
        const float Radius = 1.5f;
        var random = new Random(5);
        var ring = game.Actors.Ring;
        var npcs = game.Content.Npcs.Where(n => n.IsAlive).ToArray();
        if (npcs.Length == 0) return;
        game.Actors.ConfigureMarker(new GameSettings(false) { OutlineTargets = false, RingSize = 150 }, game.Character);
        game.Actors.SetTarget(npcs[0]);
        int looked = 0, level = 0, off = 0, sunk = 0, before = ring.Gathered;
        double spent = ring.TotalMs;
        var steep = new List<(float Rise, Vector3 At)>();
        for (int i = 0; i < 1500; i++)
        {
            var npc = npcs[random.Next(npcs.Length)];
            float x = npc.WorldX + random.NextSingle() * 24f - 12f, z = npc.WorldZ + random.NextSingle() * 24f - 12f;
            float y = world.ClosestSlope(x, z, npc.WorldY, 4f);
            if (!float.IsFinite(y) || world.Water?.Contains(new Vector3(x, y + .1f, z)) == true) continue;
            var at = new Vector3(x, y, z);
            ring.Follow(at);
            looked++;
            float higher = ring.Center.Y - y;
            string kind = !ring.OnGround ? "level" : higher < -.3f ? "lower" : higher > .3f ? "sunk" : "";
            if (kind != "")
            {
                if (kind == "level") level++; else if (kind == "lower") off++; else sunk++;
                if (level + off + sunk <= 30) GD.Print($"RING place {kind}: {at}, ring {higher:0.00} m from the solid ground, near {npc.Def.Name}");
                continue;
            }
            var around = Enumerable.Range(0, 8).Select(k => world.ClosestSlope(x + MathF.Cos(k * Mathf.Pi / 4) * Radius, z + MathF.Sin(k * Mathf.Pi / 4) * Radius, y, 3f)).ToArray();
            if (around.All(float.IsFinite) && around.Min() > y - .4f) steep.Add((around.Max() - y, at));
        }
        check(looked > 0 && level + off <= looked / 20, $"the zone's own ground: {looked} places, level at {level}, below the solid ground at {off}, on visible ground above it at {sunk}");
        GD.Print($"RING ground collected {ring.Gathered - before} times, {(ring.TotalMs - spent) / Math.Max(1, ring.Gathered - before):0.00} ms each, at most {ring.SlowestMs:0.00} ms, up to {ring.MostTriangles} triangles");
        await Pace(game, ring, npcs);
        if (capture == null) { game.Actors.SetTarget(null); return; }
        var eye = new Camera3D { Fov = 50 };
        world.WorldRoot.AddChild(eye);
        var body = npcs[0];
        var home = new Vector3(body.WorldX, body.WorldY, body.WorldZ);
        var shown = new List<Vector3>();
        foreach (var (rise, at) in steep.OrderByDescending(s => s.Rise))
        {
            if (shown.Any(s => s.DistanceTo(at) < 15f)) continue;
            shown.Add(at);
            // From the side where the ground is lowest.
            var away = Enumerable.Range(0, 16).Select(k => new Vector3(MathF.Cos(k * Mathf.Pi / 8), 0f, MathF.Sin(k * Mathf.Pi / 8))).MinBy(w => world.ClosestSlope(at.X + w.X * 3f, at.Z + w.Z * 3f, at.Y, 5f) is var h && float.IsFinite(h) ? h : 99f);
            eye.Current = true;
            eye.LookAtFromPosition(at + away * 5f + Vector3.Up * 5f, at + Vector3.Up * .5f, Vector3.Up);
            for (int i = 0; i < 20; i++)
            {
                (body.WorldX, body.WorldY, body.WorldZ) = (at.X, at.Y, at.Z);
                game.Actors.SetTarget(body);
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
            GD.Print($"RING picture {shown.Count}: ground rises {rise:0.0} m within {Radius} m");
            await capture($"ring-{world.ZoneCode}-{shown.Count}", 0);
            if (shown.Count == 4) break;
        }
        (body.WorldX, body.WorldY, body.WorldZ) = (home.X, home.Y, home.Z);
        eye.QueueFree();
        game.Actors.SetTarget(null);
    }

    /// <summary>What an update costs in play: one a frame at most, each at another creature.</summary>
    private static async Task Pace(GameplaySession game, TargetRing ring, SpawnedNpc[] npcs)
    {
        void Say(string when)
        {
            var times = ring.Times!;
            if (times.Count == 0) return;
            double All((double Search, double Prepare, double Upload, int Cleanups) t) => t.Search + t.Prepare + t.Upload;
            var sorted = times.OrderBy(All).ToArray();
            GD.Print($"RING cost {when}: {times.Count} updates, middle {All(sorted[sorted.Length / 2]):0.000} ms, 99 of 100 below {All(sorted[sorted.Length * 99 / 100]):0.000} ms, {sorted.Count(t => All(t) > 1)} over 1 ms, {times.Sum(t => t.Cleanups)} memory cleanups");
            foreach (var t in sorted.Reverse().Take(5)) GD.Print($"RING slow {when}: search {t.Search:0.000}, prepare {t.Prepare:0.000}, upload {t.Upload:0.000} ms, {t.Cleanups} cleanups, number {times.IndexOf(t)}");
        }
        for (int round = 0; round < 2; round++)
        {
            ring.Times = [];
            for (int i = 0; i < 300; i++)
            {
                var npc = npcs[i * 7 % npcs.Length];
                ring.Follow(new Vector3(npc.WorldX + i % 5 * 2f, npc.WorldY, npc.WorldZ));
                if (round == 1) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
            Say(round == 0 ? "at once" : "one a frame");
        }
        ring.Times = null;
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = await Walking(game, world);
        void Check(bool good, string text) { GD.Print($"RING {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        await Around(game, world, Check, capture);
        var origin = player.GlobalPosition + Vector3.Up * 80f;
        var corners = new List<Vector3>();
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => corners.AddRange([a, b, c, a, c, d]);
        void Box(Vector3 low, Vector3 high)
        {
            Vector3 P(int x, int y, int z) => new(x == 0 ? low.X : high.X, y == 0 ? low.Y : high.Y, z == 0 ? low.Z : high.Z);
            Quad(P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), P(1, 1, 0));
            Quad(P(0, 0, 0), P(1, 0, 0), P(1, 0, 1), P(0, 0, 1));
            Quad(P(0, 0, 1), P(1, 0, 1), P(1, 1, 1), P(0, 1, 1));
            Quad(P(1, 0, 0), P(0, 0, 0), P(0, 1, 0), P(1, 1, 0));
            Quad(P(1, 0, 1), P(1, 0, 0), P(1, 1, 0), P(1, 1, 1));
            Quad(P(0, 0, 0), P(0, 0, 1), P(0, 1, 1), P(0, 1, 0));
        }
        // A hill as steep as the one in Paul's picture on the left, bumps, a mound. The hole is at x 30.
        static float Height(float x, float z) => MathF.Max(0f, -x - 3f) * 2.2f + (x is > 6f and < 14f ? .8f * MathF.Max(0f, 1f - new Vector2(x - 10f, z).Length() / 1.6f) : 0f) + (x < 4f ? .15f * MathF.Sin(x * 2.1f) * MathF.Cos(z * 1.7f) : 0f);
        for (float x = -10f; x < 28f; x += 1f)
            for (float z = -8f; z < 8f; z += 1f)
            {
                Vector3 P(float px, float pz) => new(px, Height(px, pz), pz);
                Quad(P(x, z), P(x, z + 1f), P(x + 1f, z + 1f), P(x + 1f, z));
            }
        for (int i = 0; i < 6; i++) Box(new(15f + i * .5f, 0f, -2f), new(15.5f + i * .5f, .25f * (i + 1), 2f));
        Box(new(21f, 0f, -4f), new(21.4f, 4f, 4f));
        Box(new(24.6f, 0f, -.3f), new(25.2f, 5f, .3f));
        Box(new(28f, -.3f, -.8f), new(36f, 0f, .8f));
        var placed = corners.Select(c => c + origin).ToArray();
        world.Zone.Walls.AddForTest(placed);
        world.AddFloorForTest(placed);
        var solid = new StaticBody3D { CollisionLayer = 1, CollisionMask = 3 };
        var shape = new ConcavePolygonShape3D { BackfaceCollision = true };
        shape.SetFaces(placed);
        solid.AddChild(new CollisionShape3D { Shape = shape });
        world.WorldRoot.AddChild(solid);
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = placed;
        arrays[(int)Mesh.ArrayType.Normal] = placed.Select((_, i) => { int t = i - i % 3; return (placed[t + 1] - placed[t]).Cross(placed[t + 2] - placed[t]).Normalized(); }).ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        world.WorldRoot.AddChild(new MeshInstance3D { Mesh = mesh, MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(.16f, .28f, .16f), CullMode = BaseMaterial3D.CullModeEnum.Disabled } });

        var settings = new GameSettings(false) { OutlineTargets = false };
        settings.Ring.Tint = new Color(1f, .3f, .1f);
        game.Actors.ConfigureMarker(settings, game.Character);
        game.Actors.ShowNames = false;
        var ring = game.Actors.Ring;
        var npc = game.SpawnForTest(new NpcDef
        {
            Id = "debug_ring", Name = "a ring test", Kind = NpcKind.Mob, ModelCode = "hum", Level = 1, HeightFeet = 6, MaxHp = 100, AttackDelaySeconds = 2,
            RespawnSeconds = float.PositiveInfinity, OffsetX = origin.X - game.Content.OriginX, OffsetZ = origin.Z - game.Content.OriginZ, GroundHintY = origin.Y,
        });
        player.TeleportTo(origin + new Vector3(26.5f, .1f, 6f));
        if (capture != null) foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        var eye = new Camera3D { Fov = 50 };
        world.WorldRoot.AddChild(eye);

        async Task Look(string name, Vector3 feet, int size, bool ground, float height)
        {
            settings.RingSize = size;
            game.Actors.InvalidateMarker();
            // The creature is held in place, whatever its own mind and gravity want.
            var at = origin + feet;
            for (int i = 0; i < 4; i++)
            {
                (npc.WorldX, npc.WorldY, npc.WorldZ) = (at.X, at.Y, at.Z);
                game.Actors.SetTarget(npc);
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
            (npc.WorldX, npc.WorldY, npc.WorldZ) = (at.X, at.Y, at.Z);
            game.Actors.SetTarget(npc);
            Check(ring.Visible && ring.OnGround == ground && MathF.Abs(ring.Center.Y - origin.Y - height) < .08f, $"{name}: {(ring.OnGround ? "on the ground" : "level")} at {ring.Center.Y - origin.Y:0.00} m, expected {height:0.00}");
            if (capture == null) return;
            foreach (var (from, view) in new[] { (new Vector3(1.5f, 6f, 5f), "side"), (new Vector3(.01f, 8.5f, .5f), "top") })
            {
                eye.Current = true;
                eye.LookAtFromPosition(at + from, at + Vector3.Up * .3f, Vector3.Up);
                for (int i = 0; i < 3; i++)
                {
                    (npc.WorldX, npc.WorldY, npc.WorldZ) = (at.X, at.Y, at.Z);
                    game.Actors.SetTarget(npc);
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                }
                await capture($"ring-{name}-{view}", 0);
            }
        }
        await Look("hillfoot", new(-2.4f, Height(-2.4f, 0f), 0f), 250, true, Height(-2.4f, 0f));
        await Look("hillside", new(-6f, Height(-6f, 0f), 0f), 200, true, Height(-6f, 0f));
        await Look("mound", new(8.9f, Height(8.9f, 0f), 0f), 250, true, Height(8.9f, 0f));
        await Look("steps", new(16.2f, .75f, 0f), 200, true, .75f);
        await Look("wall", new(20f, 0f, 0f), 220, true, 0f);
        await Look("trunk", new(24f, 0f, .6f), 200, true, 0f);
        await Look("bridge", new(32f, 0f, 0f), 200, true, 0f);
        await Look("jump", new(20f, 1.4f, 0f), 200, true, 0f);
        await Look("nothing-below", new(40f, 0f, 0f), 200, false, .07f);
        await Look("high-up", new(3f, 9f, 0f), 200, false, 9.07f);
        // Up the hill, 7 cm at a time.
        float worst = 0f;
        for (float x = 2f; x > -9f; x -= .07f)
        {
            ring.Follow(origin + new Vector3(x, Height(x, 0f), 0f));
            worst = Math.Max(worst, ring.OnGround ? MathF.Abs(ring.Center.Y - origin.Y - Height(x, 0f)) : 99f);
        }
        Check(worst < .2f, $"it follows a target up the hill, at most {worst:0.00} m off");
        // A lift that hangs over the ground carries the ring.
        var lift = new AnimatableBody3D { CollisionLayer = ZoneDoors.SolidLayer, CollisionMask = 0 };
        lift.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new(3f, .2f, 3f) } });
        world.WorldRoot.AddChild(lift);
        lift.GlobalPosition = origin + new Vector3(3f, 1.9f, 0f);
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
        await Look("lift", new(3f, 2f, 0f), 200, false, 2.07f);
        game.Actors.SetTarget(null, player);
        await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        Check(ring.Visible && ring.OnGround, "it also lies on the ground around a player");
        game.Actors.SetTarget(null);
        Check(!ring.Visible, "it goes with the target");
        return ok;
    }
}

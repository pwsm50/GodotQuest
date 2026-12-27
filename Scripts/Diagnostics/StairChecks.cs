using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Runs up and down real stairs and ramps, found in the zone's own collision, and compares the ground covered with
/// the run speed. A mob then chases the player along the longest climbs. CAMP_CHECK_STAIRS lists the zones.
/// </summary>
internal static class StairChecks
{
    private const float Sample = .1f;
    private const float Tolerance = .05f;

    private sealed record Climb(string Kind, Vector3[] Path, float Degrees, float Riser)
    {
        public float Length => (Path.Length - 1) * Sample;
    }

    internal static async Task<bool> Run(Node host, WorldSession world)
    {
        var tree = host.GetTree();
        var player = world.Player!;
        var game = world.Gameplay!;
        game.Character.DebugUnkillable = true;
        await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        var climbs = Find(world);
        var steps = climbs.Where(c => c.Kind == "steps").ToList();
        var ramps = climbs.Where(c => c.Kind == "ramp").ToList();
        GD.Print($"STAIRS {world.ZoneCode}: {steps.Count} flights of steps and {ramps.Count} ramps to run");
        int slow = 0, lost = 0, falls = 0;

        async Task Settle(Vector3 at)
        {
            player.SetTestInput(Vector2.Zero);
            player.TeleportTo(at + Vector3.Up * .05f);
            for (int i = 0; i < 15; i++) await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        }
        void Drive(Vector3 from, Vector3 to)
        {
            world.CameraRig.AddYaw(-world.CameraRig.Yaw);
            var way = new Vector2(to.X - from.X, -(to.Z - from.Z)).Normalized();
            player.SetTestInput(way);
        }
        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

        foreach (var climb in steps.Concat(ramps))
        {
            var ratios = new float[2];
            foreach (int way in new[] { 0, 1 })
            {
                var path = way == 0 ? climb.Path : climb.Path.Reverse().ToArray();
                await Settle(path[0]);
                Drive(path[0], path[^1]);
                float goal = climb.Length - .3f;
                int ticks = 0, limit = (int)(goal / player.MoveSpeedMetersPerSecond * Engine.PhysicsTicksPerSecond * 2);
                var start = player.GlobalPosition;
                while (Flat(start, player.GlobalPosition) < goal && ticks < limit)
                {
                    await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
                    ticks++;
                    if (player.CurrentState == AvatarAnimState.Fall) falls++;
                }
                float expectedY = path[^4].Y;
                ratios[way] = Flat(start, player.GlobalPosition) * Engine.PhysicsTicksPerSecond / ticks / player.MoveSpeedMetersPerSecond;
                // Down a tall step the player is briefly in the air, so allow for one step.
                if (MathF.Abs(player.GlobalPosition.Y - expectedY) > 1.3f) ratios[way] = -1f;
            }
            bool ok = ratios.All(r => MathF.Abs(r - 1f) <= Tolerance);
            if (!ok) slow++;
            var foot = climb.Path[0];
            GD.Print($"STAIRS {(ok ? "ok  " : "FAIL")} {world.ZoneCode} {climb.Kind} {climb.Degrees:F0} deg, riser {climb.Riser:F2}, {climb.Length:F1} m at {foot.X:F1} {foot.Y:F1} {foot.Z:F1}: up {ratios[0]:F3} down {ratios[1]:F3}");
            if (!ok) GD.Print($"STAIRS      heights every {Sample} m toward {climb.Path[^1].X:F1} {climb.Path[^1].Z:F1}: {string.Join(' ', climb.Path.Select(p => (p.Y - foot.Y).ToString("F2")))}; stopped at {player.GlobalPosition}");
        }

        foreach (var climb in steps.OrderByDescending(c => c.Length).Take(2).Concat(ramps.OrderByDescending(c => c.Length).Take(1)).Where(c => c.Length >= 7f))
        foreach (int way in new[] { 0, 1 })
        {
            var path = way == 0 ? climb.Path : climb.Path.Reverse().ToArray();
            await Settle(path[40]);
            var npc = CombatFeelChecks.Spawn(game, path[0], "orc");
            var mob = game.Combat.Mobs.Single(m => m.DefId == npc.Id);
            mob.Aggroed = true;
            Drive(path[0], path[^1]);
            Vector3 Mob() => new(npc.WorldX, npc.WorldY, npc.WorldZ);
            float goal = climb.Length - 4.3f, ran = 0f;
            var start = player.GlobalPosition;
            for (int i = 0; i < 600 && ran < goal; i++)
            {
                await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
                ran = Flat(start, player.GlobalPosition);
            }
            float gap = Flat(Mob(), player.GlobalPosition);
            // It starts 4 m behind, out of reach, and then loses 4% of the distance.
            float reach = Game.Combat.CombatEngine.MeleeRange(mob);
            player.SetTestInput(Vector2.Zero);
            for (int i = 0; i < 90; i++) await host.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
            float after = Mob().DistanceTo(player.GlobalPosition);
            bool ok = ran >= goal && gap < 4f + ran * .06f + .3f && after <= reach + .1f;
            if (!ok) lost++;
            GD.Print($"STAIRS {(ok ? "ok  " : "FAIL")} {world.ZoneCode} chase {(way == 0 ? "up" : "down")} {climb.Kind} {ran:F1} m: gap {gap:F2} m, reach {reach:F2}, {after:F2} m after stopping");
            if (!ok) GD.Print($"STAIRS      from {path[0]} to {path[^1]}, mob at {Mob()}, player at {player.GlobalPosition}, on trail {game.IsBusy(npc.Id)}");
            player.TeleportTo(player.GlobalPosition + Vector3.Up * 300f);
            mob.Aggroed = false;
            npc.IsAlive = false;
        }
        GD.Print($"STAIRS {world.ZoneCode}: {slow} of {climbs.Count} climbs off speed, {lost} chases lost, {falls} ticks with the falling animation");
        return slow == 0 && lost == 0 && falls == 0;
    }

    /// <summary>Straight climbs with room to run, from even samples of the zone's floors.</summary>
    private static List<Climb> Find(WorldSession world)
    {
        var faces = world.CollisionShape!.GetFaces();
        var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
        var body = new PhysicsShapeQueryParameters3D { Shape = new SphereShape3D { Radius = .42f }, CollisionMask = 1 | ZoneDoors.SolidLayer };
        var found = new List<Climb>();
        int count = faces.Length / 3, stride = Math.Max(1, count / 60000);
        for (int t = 0; t < count; t += stride)
        {
            Vector3 a = faces[t * 3], b = faces[t * 3 + 1], c = faces[t * 3 + 2];
            var normal = (b - a).Cross(c - a);
            if (normal.LengthSquared() < 1e-6f || MathF.Abs(normal.Normalized().Y) < .5f) continue;
            var middle = (a + b + c) / 3f;
            // Try along the edges as well, since a flight of steps is square to them.
            var edge = new[] { b - a, c - b, a - c }.Select(e => e with { Y = 0f }).OrderByDescending(e => e.LengthSquared()).ToArray();
            foreach (var along in edge.Take(2))
            {
                if (along.LengthSquared() < .01f) continue;
                var forward = along.Normalized();
                foreach (var way in new[] { forward, -forward, new Vector3(-forward.Z, 0, forward.X), new Vector3(forward.Z, 0, -forward.X) })
                    if (Trace(world, space, body, middle, way) is { } climb) found.Add(climb);
            }
        }
        var kept = new List<Climb>();
        foreach (string kind in new[] { "steps", "ramp" })
        {
            var picked = new List<Climb>();
            foreach (var climb in found.Where(c => c.Kind == kind).OrderByDescending(c => c.Length))
            {
                if (picked.Count == (kind == "steps" ? 10 : 4)) break;
                if (picked.All(p => p.Path[0].DistanceTo(climb.Path[0]) > 6f && p.Path[^1].DistanceTo(climb.Path[^1]) > 6f)) picked.Add(climb);
            }
            kept.AddRange(picked);
        }
        return kept;
    }

    private static Climb? Trace(WorldSession world, PhysicsDirectSpaceState3D space, PhysicsShapeQueryParameters3D body, Vector3 from, Vector3 way)
    {
        var path = new List<Vector3> { from };
        float biggest = 0f, lastRise = 0f;
        int rises = 0, level = 0;
        bool stepped = true;
        while (path.Count < 200)
        {
            var next = from + way * (path.Count * Sample);
            float y = world.ClosestFloor(next.X, next.Z, path[^1].Y, .95f, float.NaN);
            if (float.IsNaN(y)) break;
            float rise = y - path[^1].Y;
            if (rise < -.02f) break;
            if (rise > .03f) { stepped &= rise >= .08f && (rises == 0 || path.Count - lastRise > 1); rises++; lastRise = path.Count; } else level++;
            if (path.Count - lastRise > 12) break;
            biggest = MathF.Max(biggest, rise);
            // Swimming has a pace of its own.
            if (world.Water?.Contains(new Vector3(next.X, y + .1f, next.Z)) == true) return null;
            path.Add(next with { Y = y });
        }
        float length = (path.Count - 1) * Sample, height = path[^1].Y - from.Y;
        if (length < 3f || height < 1.2f) return null;
        float degrees = Mathf.RadToDeg(MathF.Atan2(height, length));
        if (degrees < 15f) return null;
        // A ramp climbs the same amount everywhere. Steps are level between a few sharp rises.
        float even = height / (path.Count - 1);
        string kind;
        if (stepped && level > path.Count * .4f && rises >= 4 && biggest > even * 2f) kind = "steps";
        else if (degrees < 64f && biggest < even * 1.3f && level == 0) kind = "ramp";
        else return null;
        for (int i = 0; i < path.Count; i += 2)
        {
            body.Transform = new Transform3D(Basis.Identity, path[i] + Vector3.Up * 1.5f);
            if (space.IntersectShape(body, 1).Count > 0) return null;
            // Hollow floors have ramps inside them as well, too low to stand in.
            if (space.IntersectRay(PhysicsRayQueryParameters3D.Create(path[i] + Vector3.Up * .2f, path[i] + Vector3.Up * 1.9f, body.CollisionMask)).Count > 0) return null;
        }
        return new Climb(kind, path.ToArray(), degrees, biggest);
    }
}

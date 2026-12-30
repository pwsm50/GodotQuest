using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Whether trees are solid that EverQuest's files leave open. CAMP_CHECK_TRUNKS=zone,zone looks at converted zones the way a
/// server does. CAMP_CHECK_FEEL_ONLY=trunks and CAMP_CHECK_ONLINE_ONLY=trunks run a player into some of them.
/// docs/reference/solid-trees.md
/// </summary>
internal static class TrunkChecks
{
    internal static async Task<bool> RunAll(Node host, CmdLineOptions opts, string cache, string assets, string zones)
    {
        bool ok = true;
        string[] hard = ["treepine103", "swamptree101", "date101", "jntree103", "ictreepine200", "tiki2", "post", "povfence500"], open = ["cmplant104b", "jngrass101", "ffplant301", "chair2", "torch1", "orcflag3", "leanto3", "signpost2"];
        if (!hard.All(n => ZoneTrunks.IsHard(n, out _)) || open.Any(n => ZoneTrunks.IsHard(n, out _))) { GD.Print("TRUNKS ISSUE names"); ok = false; }
        foreach (string zone in zones.Split(','))
        {
            var folder = Directory.CreateTempSubdirectory("eq-trunks-");
            var space = new SubViewport { OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, Size = new Vector2I(2, 2) };
            try
            {
                var meta = ZoneCacheReader.LoadMeta(cache, zone);
                // A server has only what server-files.cmd gave it.
                if (ZoneTrees.SourceOf(meta) != null) File.Delete(Path.Combine(ZoneCacheReader.ZoneDir(cache, zone), ZoneTrunks.FileName));
                var clock = System.Diagnostics.Stopwatch.StartNew();
                float[] first = ZoneCacheReader.LoadCollision(ZoneCacheReader.ZoneDir(cache, zone), meta);
                double search = clock.Elapsed.TotalMilliseconds;
                clock.Restart();
                float[] again = ZoneCacheReader.LoadCollision(ZoneCacheReader.ZoneDir(cache, zone), meta);
                double read = clock.Elapsed.TotalMilliseconds;
                var world = await WorldSession.BuildShellAsync(cache, assets, zone);
                var game = await EngineWork.Run(() => GameplaySession.Serve(host, world, opts, folder.FullName));
                host.AddChild(space);
                space.AddChild(world.WorldRoot);
                game.SetProcess(false);
                world.WorldRoot.AddChild(game);
                game.Wake();
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                var (blocked, tried, hanging) = Rays(world);
                var inside = game.Content.Npcs.Where(n => n.IsAlive && world.IsInTrunk(new Vector3(n.WorldX, n.WorldY, n.WorldZ))).ToList();
                // Where people meet to cast: how often 30 m of open ground are out of sight now.
                // Under a trunk that hangs is no trap.
                bool good = first.AsSpan().SequenceEqual(again) && blocked >= tried * .97f && !inside.Any(n => n.Def.RoamPathId == null && world.TrunkAt(new Vector3(n.WorldX, n.WorldY, n.WorldZ)) is { } trunk && trunk.Low < n.WorldY + .5f);
                ok &= good;
                GD.Print($"TRUNKS {zone} {(good ? "ok" : "ISSUE")}: {world.Trunks.Length} things solid ({world.Trunks.Count(t => t.Radius > 0)} trees), {meta.Collision.Triangles:N0} + {first.Length / 9 - meta.Collision.Triangles:N0} triangles, {blocked} of {tried} stop a ray, {hanging} hang above the head, found in {search:0} ms, read in {read:0} ms; {game.Content.Npcs.Count} creatures, {inside.Count} in a trunk ({string.Join(", ", inside.Take(4).Select(n => n.Def.Name + (n.Def.RoamPathId != null ? " on its route" : "")))}); 30 m in sight {Sight(world):P0}");
                if (OS.GetEnvironment("CAMP_CHECK_TRUNKS_LIST") == "1")
                    foreach (var n in inside)
                    {
                        Vector3 at = new(n.WorldX, n.WorldY, n.WorldZ), up = Vector3.Up;
                        var trunk = world.TrunkAt(at)!.Value;
                        var free = Enumerable.Range(0, 16).Select(i => { var to = new Vector3(MathF.Cos(i * MathF.Tau / 16), 0, MathF.Sin(i * MathF.Tau / 16)); return Hits(world, at + up, at + up + to * (trunk.Radius * 2 + 2)) ? 'x' : '-'; });
                        GD.Print($"TRUNKS      {n.Def.Name} at {at}, in water {n.Swimming}, {trunk}, away {new Vector2(at.X, at.Z).DistanceTo(trunk.Middle):0.0}, ways out {new string([.. free])}, put {world.OutOfTrunk(at)}, floor {world.ClosestFloor(at.X, at.Z, at.Y, 3f, float.NaN)}");
                    }
            }
            catch (Exception e) { GD.Print($"TRUNKS {zone} ISSUE {e}"); ok = false; }
            finally { space.QueueFree(); folder.Delete(true); }
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        return ok;
    }

    private static bool Hits(WorldSession world, Vector3 from, Vector3 to)
    {
        using var query = PhysicsRayQueryParameters3D.Create(from, to, 1);
        return world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query).Count > 0;
    }

    /// <summary>The ground beside a trunk. Its roots may end far below, and look like a floor there.</summary>
    private static float Beside(WorldSession world, ZoneTrunks.Trunk t)
    {
        float floor = float.NaN;
        for (int way = 0; way < 4 && float.IsNaN(floor); way++)
            floor = world.OpenGround(t.Middle.X + (way < 2 ? way * 2 - 1 : 0) * (t.Radius + 1f), t.Middle.Y + (way < 2 ? 0 : way * 2 - 5) * (t.Radius + 1f));
        return floor;
    }

    private static (int Blocked, int Tried, int Hanging) Rays(WorldSession world)
    {
        int blocked = 0, tried = 0, hanging = 0;
        var trees = world.Trunks.Where(t => t.Radius > 0).ToArray();
        for (int k = 0; k < trees.Length; k += Math.Max(1, trees.Length / 300))
        {
            var t = trees[k];
            float floor = Beside(world, t);
            if (float.IsNaN(floor) || floor > t.High - 2f) continue;
            Vector3 middle = new(t.Middle.X, floor + 1.4f, t.Middle.Y), side = new(t.Radius + 1f, 0, 0);
            bool At(float up) => Hits(world, middle - side + Vector3.Up * up, middle + side + Vector3.Up * up);
            if (At(0)) { tried++; blocked++; }
            // Some trunks of the Swamp of No Hope begin above the ground in EverQuest's files.
            else if (t.Low > floor + 1.4f) hanging++;
            else
            {
                tried++;
                if (OS.GetEnvironment("CAMP_CHECK_TRUNKS_LIST") == "1") GD.Print($"TRUNKS      a ray misses: {t}, floor {floor:0.0}, from above {Hits(world, new Vector3(t.Middle.X, t.High + 1f, t.Middle.Y), new Vector3(t.Middle.X, floor + .2f, t.Middle.Y))}, wide {Hits(world, middle - side * 3f, middle + side * 3f)}, across {Hits(world, middle - new Vector3(0, 0, t.Radius + 1f), middle + new Vector3(0, 0, t.Radius + 1f))}");
            }
        }
        return (blocked, tried, hanging);
    }

    /// <summary>How many pairs of places on open ground, 30 m apart, see each other.</summary>
    private static float Sight(WorldSession world)
    {
        var dice = new Random(5);
        int seen = 0, all = 0;
        var box = world.Meta.Bounds;
        for (int i = 0; i < 4000 && all < 500; i++)
        {
            float x = float.Lerp(box.MinX, box.MaxX, dice.NextSingle()), z = float.Lerp(box.MinZ, box.MaxZ, dice.NextSingle()), angle = dice.NextSingle() * MathF.Tau;
            float x2 = x + MathF.Cos(angle) * 30f, z2 = z + MathF.Sin(angle) * 30f, y = world.OpenGround(x, z), y2 = world.OpenGround(x2, z2);
            if (float.IsNaN(y) || float.IsNaN(y2) || MathF.Abs(y - y2) > 3f) continue;
            all++;
            if (!Hits(world, new Vector3(x, y + 1.5f, z), new Vector3(x2, y2 + 1.1f, z2))) seen++;
        }
        return all == 0 ? float.NaN : seen / (float)all;
    }

    internal static async Task<bool> Walk(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"TRUNKS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var player = world.Player!;
        var trees = world.Trunks.Where(t => t.Radius > .2f).ToArray();
        if (trees.Length == 0) { Check(false, "no open trunks in this zone"); return ok; }
        int stopped = 0, tried = 0;
        for (int k = 0; k < trees.Length && tried < 8; k += Math.Max(1, trees.Length / 40))
        {
            var t = trees[k];
            float floor = Beside(world, t);
            Vector3 from = new(t.Middle.X - t.Radius - 3f, 0, t.Middle.Y);
            from.Y = world.ClosestFloor(from.X, from.Z, floor, 2f, float.NaN);
            if (float.IsNaN(floor) || float.IsNaN(from.Y) || t.Low > floor + .5f || world.IsInTrunk(from)) continue;
            // Only where nothing else stands in the way.
            float far = world.ClosestFloor(t.Middle.X + t.Radius + 3f, t.Middle.Y, floor, 2f, float.NaN);
            if (float.IsNaN(far)) continue;
            tried++;
            player.TeleportTo(from + Vector3.Up * .1f);
            player.SetFacingYaw(Mathf.Pi / 2f);
            world.CameraRig.AddYaw(Mathf.Pi / 2f - Mathf.Pi - world.CameraRig.Yaw);
            await Wait(.3);
            var start = player.GlobalPosition;
            player.Autorun = true;
            float closest = float.MaxValue;
            for (double left = 1.6; left > 0; left -= game.GetProcessDeltaTime())
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                closest = Math.Min(closest, new Vector2(player.GlobalPosition.X, player.GlobalPosition.Z).DistanceTo(t.Middle));
            }
            player.Autorun = false;
            // Who meets a trunk beside its middle may slide around it.
            float went = new Vector2(player.GlobalPosition.X - start.X, player.GlobalPosition.Z - start.Z).Length();
            GD.Print($"TRUNKS      {t.Radius * 2:0.0} m wide: ran {went:0.0} m from {start}, no closer than {closest:0.0} m to its middle");
            if (went > .8f && closest > t.Radius * .6f && closest < t.Radius + 2f) stopped++;
            if (tried <= 4 && capture != null) await capture($"trunk-{world.ZoneCode}-{tried}", .3);
        }
        Check(tried > 0 && stopped == tried, $"{stopped} of {tried} trunks stop the player");

        // Somebody who logged out inside a tree while it was open.
        int free = 0, put = 0;
        for (int k = 0; k < trees.Length; k += Math.Max(1, trees.Length / 2000))
        {
            float floor = Beside(world, trees[k]);
            Vector3 place = new(trees[k].Middle.X, floor, trees[k].Middle.Y);
            if (float.IsNaN(floor) || !world.IsInTrunk(place)) continue;
            put++;
            if (!world.IsInTrunk(world.OutOfTrunk(place))) free++;
            else GD.Print($"TRUNKS      no way out of {trees[k]}, floor {floor:0.0}, open ground 13 m around: {string.Join(' ', Enumerable.Range(0, 8).Select(i => world.OpenGround(place.X + MathF.Cos(i * MathF.Tau / 8f) * (trees[k].Radius + 13f), place.Z + MathF.Sin(i * MathF.Tau / 8f) * (trees[k].Radius + 13f)).ToString("0.0")))}");
        }
        Check(put > 0 && free == put, $"{free} of {put} places inside a trunk lead out of it");

        var inside = game.Content.Npcs.Where(n => n.IsAlive && n.Def.RoamPathId == null && world.IsInTrunk(new Vector3(n.WorldX, n.WorldY, n.WorldZ))).ToList();
        // The roots of the swamp's trees stand apart, and creatures wander between them. That is fine as long as they get out again.
        int stuck = 0;
        foreach (var n in inside)
        {
            Vector3 at = new(n.WorldX, n.WorldY, n.WorldZ), beside = world.OutOfTrunk(at);
            // Back to where it came from is as good as the closest open ground.
            Vector3 home = new(n.WorldX - n.OffsetX + n.HomeX, n.HomeY, n.WorldZ - n.OffsetZ + n.HomeZ);
            string why = "";
            bool leaves = false;
            foreach (var goal in new[] { beside, home })
            {
                if (leaves || world.IsInTrunk(goal)) continue;
                var way = world.Paths?.Chase(at, goal, n.Swimming);
                for (int i = 0; i < 100 && way is { IsKnown: false }; i++) await Wait(.1);
                leaves = way is { IsKnown: true, Arrives: true };
                if (!leaves) why += $", to {goal}: {way?.Why ?? "no ways here"}";
            }
            if (!leaves) stuck++;
            GD.Print($"TRUNKS      {n.Def.Name} is between roots at {at}, {new Vector2(at.X, at.Z).DistanceTo(new Vector2(beside.X, beside.Z)):0.0} m from the open: {(leaves ? "finds its way out" : "stuck, in water " + n.Swimming)}{why}");
        }
        Check(stuck == 0, $"{game.Content.Npcs.Count} creatures, {inside.Count} of those without a route between roots, {stuck} stuck");
        return ok;
    }
}

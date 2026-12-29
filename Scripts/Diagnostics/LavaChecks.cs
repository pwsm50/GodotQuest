using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Lava in whichever zone is loaded: swimming, burning, the view, and the creatures in it. CAMP_CHECK_FEEL_ONLY=lava.</summary>
internal static class LavaChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"LAVA {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        string zone = world.ZoneCode;
        int most = CombatEngine.LavaDamageMost(zone);

        // What players measured: 21 at 88 fire resistance and 10 at 125, and in Veeshan's Peak 184 at 50 and 154 at 140.
        Check(CombatEngine.LavaDamage(50, 88) == 21 && CombatEngine.LavaDamage(50, 125) == 10 && CombatEngine.LavaDamage(200, 50) == 184
            && CombatEngine.LavaDamage(200, 140) == 154, "damage matches what players measured");

        var liquid = world.Regions;
        bool wall = world.Water == null || zone == "freportn"; // a wall of fire and no lava
        var spots = Spots(world, world.Regions is { } r ? r.Burns : null);
        Check(liquid != null && spots.Count > 0, $"{zone}: {spots.Count} places in lava");
        if (spots.Count == 0) return false;
        bool carries = liquid!.Carries(spots[0].Bed + Vector3.Up * .5f); // the ring of fire in the Plane of Fear
        foreach (var ring in world.Fire.Rings) GD.Print($"LAVA fire ring {ring}");
        foreach (var level in spots.GroupBy(s => MathF.Round(s.Top)).OrderByDescending(g => g.Count()).Take(8))
            GD.Print($"LAVA surface near {level.Key} m, {level.Count()} places, deepest {level.Max(s => s.Top - s.Bed.Y):F1} m, at {level.First().Bed}");
        GD.Print("LAVA materials: " + string.Join(' ', world.Meta.Materials.Select(m => m.Name).Where(n => n.Contains("lav", StringComparison.OrdinalIgnoreCase) || n.Contains("mag", StringComparison.OrdinalIgnoreCase))));

        // Creatures that live here go about their business unharmed.
        var natives = game.Content.Npcs.Where(n => n.IsAlive && liquid!.Burns(At(n) + Vector3.Up * .3f)).ToArray();
        var health = game.Content.Npcs.Where(n => n.IsAlive).ToDictionary(n => n, n => n.CurrentHp);
        var bathed = new HashSet<SpawnedNpc>(natives);
        world.Player!.TeleportTo(world.PlayerSpawn);
        // How long each stays in the lava at a time. In the Plane of Fear patrols walk through the ring, and must come out again.
        var stay = new Dictionary<SpawnedNpc, int>();
        var longest = new Dictionary<SpawnedNpc, int>();
        for (int i = 0; i < (carries && world.Water == null ? 12000 : 1200); i++)
        {
            game.Content.Tick(.1f);
            foreach (var n in game.Content.Npcs)
            {
                if (!n.IsAlive || !liquid.Burns(At(n) + Vector3.Up * .3f)) { stay.Remove(n); continue; }
                bathed.Add(n);
                stay[n] = stay.GetValueOrDefault(n) + 1;
                longest[n] = Math.Max(longest.GetValueOrDefault(n), stay[n]);
            }
        }
        Check(bathed.All(n => n.IsAlive && (!health.TryGetValue(n, out int hp) || n.CurrentHp >= hp)),
            $"{natives.Length} creatures start in lava and {bathed.Count} go through it, all unharmed: {string.Join(", ", bathed.GroupBy(n => n.Def.Name).Select(g => $"{g.Key} x{g.Count()}"))}");

        if (carries && world.Water == null)
        {
            foreach (var (n, ticks) in longest) GD.Print($"LAVA {n.Def.Name} {(n.Route != null ? "patrols" : "stands")}, {ticks / 10f:F0} s in the fire at the longest, now at {At(n)}, {At(n).Y - world.ClosestFloor(n.WorldX, n.WorldZ, n.WorldY, 60, float.NaN):F2} m over the ground");
            Check(longest.Where(l => !natives.Contains(l.Key)).All(l => l.Value < 1200), $"within 20 minutes nobody gets stuck in the fire");
        }

        var player = world.Player!;
        var me = game.Character;
        me.SetLevel(50);
        me.Heal(100000);
        // Room to swim and to place a camera, so not one of the narrow lava falls.
        bool Open(Vector3 bed, float top) => Enumerable.Range(0, 8).All(a => liquid!.Burns(new Vector3(bed.X, top - .6f, bed.Z) + Vector3.Forward.Rotated(Vector3.Up, a * Mathf.Pi / 4) * 5f));
        var deep = spots.OrderByDescending(s => Open(s.Bed, s.Top)).ThenByDescending(s => MathF.Min(s.Top - s.Bed.Y, 12f)).First();
        float depth = deep.Top - deep.Bed.Y;
        var hits = new List<(double At, int Damage)>();
        game.Combat.CombatText += (mob, kind, value) => { if (mob == null && kind == "Damage" && player.IsBurning) hits.Add((Time.GetTicksMsec() / 1000.0, -value)); };
        Clear(deep.Bed);
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, wall ? deep.Bed.Y : deep.Top - 2.2f), deep.Bed.Z));
        await Wait(5);
        int expect = CombatEngine.LavaDamage(most, 25 + me.GetResist("SV_FIRE"));
        Check(player.IsBurning && (wall && !carries ? !player.IsSwimming : depth < 1.6f || player.IsSwimming), $"stands or swims in lava {depth:F1} m deep, swimming {player.IsSwimming}");
        Check(hits.Count == 3 && hits.All(h => h.Damage == expect), $"5 s in lava: {string.Join(' ', hits.Select(h => h.Damage))}, expected {expect} three times");
        if (player.IsSwimming)
        {
            player.SetTestInput(new Vector2(0, 1));
            await Wait(.3);
            var from = player.GlobalPosition;
            await Wait(1);
            float speed = from.DistanceTo(player.GlobalPosition);
            GD.Print($"LAVA swims {speed:F1} m/s of {me.RunSpeedMetersPerSecond:F1}");
            player.SetTestInput(Vector2.Zero);
        }

        // A creature in the lava reaches a player in the lava.
        me.Heal(100000);
        me.DebugUnkillable = true;
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, wall ? deep.Bed.Y : deep.Top - 1.4f), deep.Bed.Z));
        var near = spots.Where(s => Mathf.Abs(s.Top - deep.Top) < .5f && Flat(s.Bed, deep.Bed) is > 5 and < 25).OrderBy(s => Flat(s.Bed, deep.Bed)).FirstOrDefault();
        if (near != default && (!wall || carries))
        {
            var hunter = CombatFeelChecks.Spawn(game, near.Bed + Vector3.Up * .1f, "ele", 60, hp: 5000);
            game.Combat.Mobs.Single(m => m.DefId == hunter.Id).Aggroed = true;
            float gap = At(hunter).DistanceTo(player.GlobalPosition), closest = gap;
            for (int i = 0; i < 200; i++) { game.TickForTest(.1f, 2); closest = MathF.Min(closest, At(hunter).DistanceTo(player.GlobalPosition)); }
            Check(closest < 5 && hunter.IsAlive && hunter.CurrentHp >= 5000, $"a creature {gap:F0} m off in the lava came within {closest:F1} m, from {near.Bed} to {At(hunter)} after {player.GlobalPosition}, and is unharmed, at {hunter.CurrentHp}");
            game.Content.NotifyNpcKilled(hunter.Id);
        }

        if (wall && carries)
        {
            // Fire is no liquid: there is air in it, and its upper end is far above the ground.
            Check(!player.IsUnderWater, "nobody drowns in fire");
            player.TeleportTo(deep.Bed + Vector3.Up * .1f);
            await Wait(.5);
            float low = player.GlobalPosition.Y;
            player.SetTestInput(Vector2.Zero, true);
            await Wait(3);
            player.SetTestInput(Vector2.Zero);
            float high = player.GlobalPosition.Y;
            await Wait(1);
            Check(player.IsSwimming && high > low + 4 && MathF.Abs(player.GlobalPosition.Y - high) < .5f, $"swims {high - low:F1} m up in 3 s and stays there, now {player.GlobalPosition.Y - high:F2} m off");
            // Whoever hangs up there is no safer than on the ground.
            var climber = CombatFeelChecks.Spawn(game, near.Bed + Vector3.Up * .1f, "ele", 60, hp: 5000);
            game.Combat.Mobs.Single(m => m.DefId == climber.Id).Aggroed = true;
            float closest = 999;
            for (int i = 0; i < 300; i++) { game.TickForTest(.1f, 2); closest = MathF.Min(closest, At(climber).DistanceTo(player.GlobalPosition)); }
            Check(closest < 5 && climber.Swimming, $"a creature swims up to within {closest:F1} m, at {At(climber)}");
            // When the player is gone it comes down again.
            player.TeleportTo(world.PlayerSpawn);
            game.Combat.Mobs.Single(m => m.DefId == climber.Id).Aggroed = false;
            for (int i = 0; i < 600; i++) game.TickForTest(.1f, 2);
            float floor = world.ClosestFloor(climber.WorldX, climber.WorldZ, climber.WorldY, 60, float.NaN);
            Check(climber.IsAlive && climber.CurrentHp >= 5000 && Flat(At(climber), near.Bed) < 3 && MathF.Abs(climber.WorldY - floor) < .6f, $"and goes home unharmed, {Flat(At(climber), near.Bed):F1} m from its place, {climber.WorldY - floor:F2} m over the ground");
            game.Content.NotifyNpcKilled(climber.Id);
            me.Heal(100000);
            // Swimming out of the side of the ring ends in a fall.
            player.TeleportTo(deep.Bed + Vector3.Up * 3f);
            player.SetTestInput(new Vector2(0, 1));
            bool swam = false, left = false;
            for (int i = 0; i < 80 && !left; i++) { await Wait(.1); swam |= player.IsSwimming; left = swam && !player.IsSwimming && !player.IsBurning && player.IsGrounded; }
            player.SetTestInput(Vector2.Zero);
            Check(left, "swims out of the fire and walks again");
            player.TeleportTo(new Vector3(deep.Bed.X, deep.Bed.Y + .1f, deep.Bed.Z));
        }

        var view = world.WorldRoot.GetNodeOrNull<UnderwaterView>("UnderwaterView");
        if (!DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase))
        {
            game.ActionBar.Hide();
            game.Chat.Hide();
            world.Hud.Hide();
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            player.SetTestInput(Vector2.Zero, true);
            await Wait(3);
            player.SetTestInput(Vector2.Zero);
            await capture($"lava-{zone}-swim", .3);
            var camera = new Camera3D { Fov = 68, Far = 1800 };
            game.AddChild(camera);
            camera.MakeCurrent();
            var body = player.GlobalPosition;
            camera.GlobalPosition = new Vector3(body.X + 3.5f, deep.Top + 2.2f, body.Z + 3.5f);
            camera.LookAt(new Vector3(body.X, deep.Top, body.Z));
            await capture($"lava-{zone}-surface", .3);
            camera.GlobalPosition = new Vector3(body.X + 1.2f, MathF.Max(deep.Bed.Y + .2f, deep.Top - 1f), body.Z + 1.2f);
            camera.LookAt(body + Vector3.Up * .9f);
            await capture($"lava-{zone}-below", .3);
            // As in play, at the usual and the farthest distance of the game camera, against the nearest wall.
            float under = MathF.Max(deep.Bed.Y + .3f, deep.Top - 6f);
            player.TeleportTo(new Vector3(deep.Bed.X, under, deep.Bed.Z));
            var chest = new Vector3(deep.Bed.X, under + 1f, deep.Bed.Z);
            float Room(Vector3 way) => game.GetViewport().World3D.DirectSpaceState.IntersectRay(PhysicsRayQueryParameters3D.Create(chest, chest + way * 40f, 1, [player.GetRid()])) is { Count: > 0 } hit ? chest.DistanceTo((Vector3)hit["position"]) : 40f;
            var ways = Enumerable.Range(0, 24).Select(i => Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Tau / 24f)).ToArray();
            var ahead = ways.OrderBy(w => MathF.Abs(Room(w) - 5f) + (Room(-w) < 21f ? 30f - Room(-w) : 0f)).First();
            GD.Print($"LAVA pictures {deep.Top - under:F1} m under, a wall {Room(ahead):F1} m behind the character, {Room(-ahead):F1} m of room for the camera");
            foreach (float far in new[] { CameraRig.FollowDistance, CameraRig.FollowMaxDistance })
            {
                camera.GlobalPosition = chest - ahead * MathF.Min(far, Room(-ahead) - .4f) + Vector3.Up * (far * .1f);
                camera.LookAt(chest);
                await capture($"lava-{zone}-play{far:F0}", .3);
            }
            Check((view is { Submerged: true, InLava: true }) != wall, wall ? "the view stays clear in fire" : "the view is under lava");
            player.TeleportTo(new Vector3(deep.Bed.X, deep.Top + 2.5f, deep.Bed.Z));
            camera.GlobalPosition = new Vector3(deep.Bed.X + 4, deep.Top + 1.8f, deep.Bed.Z + 4);
            camera.LookAt(new Vector3(deep.Bed.X, deep.Top + .4f, deep.Bed.Z));
            await capture($"lava-{zone}-splash", .75);
            Check(view?.InLava != true, "the view clears above it");
            player.TeleportTo(world.PlayerSpawn);
            var middle = new Vector3(deep.Bed.X, deep.Top, deep.Bed.Z);
            camera.GlobalPosition = middle + new Vector3(0, 7, 0);
            camera.LookAt(middle + new Vector3(18, 0, 14));
            await capture($"lava-{zone}-wide", .6);
            var lava = LavaSurface.Of(world.Zone);
            GD.Print($"LAVA {lava.Count} molten materials: {string.Join(' ', lava.Select(m => m.ResourceName))}");
            if (lava.Count > 0)
            {
                // What the molten surface costs, against a flat color in its place.
                var rid = game.GetViewport().GetViewportRid();
                RenderingServer.ViewportSetMeasureRenderTime(rid, true);
                var flat = new Shader { Code = "shader_type spatial; void fragment() { ALBEDO = vec3(0.5, 0.1, 0.0); }" };
                var shaders = lava.Select(m => m.Shader).ToArray();
                var times = new[] { new List<double>(), new List<double>() };
                for (int turn = 0; turn < 8; turn++)
                {
                    for (int i = 0; i < lava.Count; i++) lava[i].Shader = turn % 2 == 0 ? shaders[i] : flat;
                    for (int i = 0; i < 40; i++)
                    {
                        await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                        if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                    }
                }
                for (int i = 0; i < lava.Count; i++) lava[i].Shader = shaders[i];
                foreach (var list in times) list.Sort();
                GD.Print($"LAVA frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with molten lava, {times[1][times[1].Count / 2]:F2} ms with a flat color, at {game.GetViewport().GetVisibleRect().Size}");
                var fall = Fall(world.Zone);
                if (fall is { } spot)
                {
                    camera.GlobalPosition = spot.At - spot.Out * 9 + Vector3.Up * 3;
                    camera.LookAt(spot.At);
                    await capture($"lava-{zone}-fall", .4);
                }
            }
        }

        // Out of the lava nothing burns, and in it a weak character dies.
        me.DebugUnkillable = false;
        player.TeleportTo(world.PlayerSpawn);
        await Wait(.5);
        hits.Clear();
        await Wait(2.5);
        Check(hits.Count == 0 && !player.IsBurning, "nothing burns on dry land");
        me.SetLevel(1);
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, wall ? deep.Bed.Y : deep.Top - 1.6f), deep.Bed.Z));
        bool died = false;
        for (int i = 0; i < 40 && !died; i++) { await Wait(.2); died = !me.IsAlive; }
        Check(died, "a new character burns to death");
        // Those whose home is another zone wake up there, and this zone is gone by then.
        var tree = game.GetTree();
        await tree.ToSignal(tree.CreateTimer(5), SceneTreeTimer.SignalName.Timeout);
        bool home = !GodotObject.IsInstanceValid(player) || !player.IsInsideTree();
        Check(home || me.IsAlive && !player.IsBurning, home ? "and wakes up at home in another zone" : "and comes back outside the lava");
        GD.Print($"LAVA finished {zone}: {(ok ? "ok" : "problems")}");
        return ok;

        // Nobody from the zone joins in, so every hit is the lava's.
        void Clear(Vector3 around)
        {
            foreach (var n in game.Content.Npcs.Where(n => n.IsAlive && Flat(At(n), around) < 90).ToArray()) game.Content.NotifyNpcKilled(n.Id);
        }
    }

    /// <summary>The slime of Guk, Runnyeye and Cazic-Thule: swimming as in water, no burns, a thicker view. CAMP_CHECK_FEEL_ONLY=slime.</summary>
    internal static async Task<bool> RunSlime(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"SLIME {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var spots = Spots(world, world.Water is { } w ? w.IsSlime : null);
        Check(spots.Count > 0, $"{world.ZoneCode}: {spots.Count} places in slime");
        if (spots.Count == 0) return false;
        foreach (var level in spots.GroupBy(s => MathF.Round(s.Top)).OrderByDescending(g => g.Count()).Take(6))
            GD.Print($"SLIME surface near {level.Key} m, {level.Count()} places, deepest {level.Max(s => s.Top - s.Bed.Y):F1} m, at {level.First().Bed}");
        var player = world.Player!;
        player.TeleportTo(world.PlayerSpawn);
        var visits = new Dictionary<string, int>();
        for (int i = 0; i < 1200; i++)
        {
            game.Content.Tick(.1f);
            foreach (var n in game.Content.Npcs) if (n.IsAlive && world.Water!.IsSlime(At(n) + Vector3.Up * .3f)) visits[n.Id] = visits.GetValueOrDefault(n.Id) + 1;
        }
        GD.Print($"SLIME {visits.Count} creatures in it within two minutes: " + string.Join(", ", visits.OrderBy(v => v.Key).Select(v => $"{game.Content.FindNpc(v.Key)!.Def.Name} {v.Value}")));
        var deep = spots.MaxBy(s => MathF.Min(s.Top - s.Bed.Y, 12f));
        float depth = deep.Top - deep.Bed.Y;
        foreach (var n in game.Content.Npcs.Where(n => n.IsAlive && Flat(At(n), deep.Bed) < 90).ToArray()) game.Content.NotifyNpcKilled(n.Id);
        game.Character.SetLevel(50);
        game.Character.Heal(100000);
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, deep.Top - 1.6f), deep.Bed.Z));
        int hp = game.Character.Hp;
        await Wait(4);
        Check(depth < 1.6f || player.IsSwimming, $"swims in slime {depth:F1} m deep: {player.IsSwimming}");
        Check(!player.IsBurning && game.Character.Hp >= hp, "slime does no damage");
        if (!DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            world.Hud.Hide();
            var camera = new Camera3D { Fov = 68, Far = 1800 };
            game.AddChild(camera);
            camera.MakeCurrent();
            var body = player.GlobalPosition;
            camera.GlobalPosition = new Vector3(body.X + 1.5f, deep.Top + 1.5f, body.Z + 1.5f);
            camera.LookAt(new Vector3(body.X, deep.Top, body.Z));
            await capture($"slime-{world.ZoneCode}-surface", .3);
            // Pillars and edges cut into the pools, so look from a side that has slime.
            var eye = new Vector3(body.X, MathF.Max(deep.Bed.Y + .2f, deep.Top - .3f), body.Z);
            camera.GlobalPosition = Enumerable.Range(0, 24).Select(a => eye + Vector3.Forward.Rotated(Vector3.Up, a * Mathf.Pi / 12) * 1.1f)
                .FirstOrDefault(world.Water!.IsSlime, eye);
            camera.LookAt(body + Vector3.Up * .9f);
            await capture($"slime-{world.ZoneCode}-below", .3);
            Check(world.WorldRoot.GetNode<UnderwaterView>("UnderwaterView").InSlime, "the view is in slime");
        }
        player.TeleportTo(world.PlayerSpawn);
        await Wait(1.5);
        Check(!player.IsSwimming, "walks again on land");
        GD.Print($"SLIME finished {world.ZoneCode}: {(ok ? "ok" : "problems")}");
        return ok;
    }

    /// <summary>A place on a lava fall and the way it faces.</summary>
    private static (Vector3 At, Vector3 Out)? Fall(Node zone)
    {
        foreach (var node in NearMobTemplate.FindAll<MeshInstance3D>(zone))
            for (int i = 0; i < node.Mesh.GetSurfaceCount(); i++)
            {
                if (LavaSurface.Classify(node.Mesh.SurfaceGetMaterial(i)?.ResourceName ?? "") != LavaSurface.Kind.Fall) continue;
                var data = node.Mesh.SurfaceGetArrays(i);
                var places = data[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var ways = data[(int)Mesh.ArrayType.Normal].AsVector3Array();
                for (int v = 0; v < Math.Min(places.Length, ways.Length); v++)
                    if (MathF.Abs(ways[v].Y) < .3f) return (node.GlobalTransform * places[v], (node.GlobalBasis * ways[v]).Normalized());
            }
        return null;
    }

    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    /// <summary>Places on a solid bed with the liquid over it, and the height of the surface.</summary>
    internal static List<(Vector3 Bed, float Top)> Spots(WorldSession world, Func<Vector3, bool>? inside)
    {
        var found = new List<(Vector3, float)>();
        if (inside == null) return found;
        var b = world.Meta.Bounds;
        var rng = new Random(5);
        for (int i = 0; i < 400000 && found.Count < 1500; i++)
        {
            var p = new Vector3(Mathf.Lerp(b.MinX, b.MaxX, rng.NextSingle()), Mathf.Lerp(b.MinY, b.MaxY, rng.NextSingle()), Mathf.Lerp(b.MinZ, b.MaxZ, rng.NextSingle()));
            if (!inside(p)) continue;
            float top = p.Y;
            while (top < p.Y + 80 && inside(new(p.X, top + .1f, p.Z))) top += .1f;
            float bed = world.SampleFloorNear(p.X, p.Z, top, 80, .1f, float.NaN);
            if (float.IsNaN(bed) || top - bed < .3f || !inside(new(p.X, bed + .1f, p.Z))) continue;
            found.Add((new(p.X, bed, p.Z), top));
        }
        return found;
    }
}

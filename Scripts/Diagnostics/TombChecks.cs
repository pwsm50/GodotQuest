using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The shrine in the Eastern Wastes, and the shell, the crystals and the dragon in the Sleeper's Tomb. CAMP_CHECK_FEEL_ONLY=tomb with either zone. docs/reference/sleepers-tomb.md.</summary>
internal static class TombChecks
{
    private static bool _ok;
    private static void Check(bool good, string text) { GD.Print($"TOMB {(good ? "ok  " : "FAIL")} {text}"); _ok &= good; }

    /// <param name="kill">On a server, where the creatures are not this game's to kill, how another player kills one.</param>
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture, Action<SpawnedNpc>? kill = null)
    {
        _ok = true;
        bool blind = DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase);
        if (world.ZoneCode == TombMagic.Wastes) await Shrine(game, world, blind ? null : capture);
        else if (world.ZoneCode == TombMagic.Tomb) await Tomb(game, world, blind ? null : capture, kill);
        else
        {
            Check(world.Zone.GetNodeOrNull("WardCrystals") == null && world.WorldRoot.GetNodeOrNull("WardWatch") == null, $"none of it in {world.ZoneCode}");
            Check(Enumerable.Range(0, 701).Select(i => TombMagic.Breath(i / 100.0)).ToList() is var all && all.Min() is >= 0 and < .01f && all.Max() is <= 1 and > .99f, "the breath swells and sinks");
        }
        return _ok;
    }

    private static async Task Shrine(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        var door = game.Doors?.All.FirstOrDefault(d => d.Def.Model.StartsWith("SHRINEGLOBE"));
        Check(door != null, "the shrine stands in the Eastern Wastes");
        if (door == null) return;
        var node = door.Body.GetNodeOrNull<ShrineOrbNode>("ShrineOrb");
        Check(node != null, "it has the new look");
        if (node == null) return;
        GD.Print($"TOMB orb of {node.Radius:0.0} m radius, {node.Middle.Y - door.Model.Bounds.Position.Y:0.0} m over its foot, {node.Ribs} ribs");
        foreach (var part in node.GetChildren().OfType<MeshInstance3D>().Where(p => p.Name.ToString().StartsWith("Stone") || p.Name.ToString().StartsWith("Bands")))
            GD.Print($"TOMB {part.Name}: {part.Mesh.GetFaces().Length / 3} triangles in {part.GetAabb()}");
        Check(node.GetChildren().Any(c => c.Name.ToString().StartsWith("Stone")), "its stone stands");
        Check(node.Ribs is >= 3 and <= 12, "its ribs were found, for the runes and the climbing power");
        Check(node.HasNode("Orb") && node.HasNode("Halo") && node.HasNode("Glow") && node.HasNode("Mist") && node.HasNode("Motes") && node.HasNode("Wisp0_0"), "orb, halo, light, mist, motes and wisps");
        Check(door.Def.Usable && door.Def.Kind == DoorKind.Teleporter && (door.Body.CollisionLayer & ZoneDoors.PickLayer) != 0, "it can still be clicked");
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
        Vector3 at = door.Body.GlobalTransform * node.Middle;
        var hit = game.Doors!.Pick(at + new Vector3(30, 8, 0), at);
        Check(hit?.Door == door && MathF.Abs(hit.Value.At.DistanceTo(at) - node.Radius) < node.Radius * .15f, "a click on the orb meets it where one sees it");
        if (capture == null) return;
        var camera = Begin(game, world);
        var foot = at with { Y = (door.Body.GlobalTransform * door.Model.Bounds).Position.Y };
        Vector3 Eye(float turn, float far, float up)
        {
            var spot = foot + new Vector3(MathF.Sin(turn), 0, MathF.Cos(turn)) * far;
            return Floor(world, spot, 60) + Vector3.Up * up;
        }
        world.Player!.TeleportTo(Floor(world, foot + new Vector3(7, 0, 15), 40) + Vector3.Up * .1f);
        float r = node.Radius;
        await Views(camera, capture, "shrine",
            ("front", Eye(.3f, r * 8.5f, 2.2f), foot.Lerp(at, .62f)), ("near", Eye(.1f, r * 4.6f, 1.8f), foot.Lerp(at, .7f)), ("orb", at + new Vector3(r * 2.2f, -r * .2f, r * 3f), at),
            ("side", Eye(-1.9f, r * 8f, 3f), foot.Lerp(at, .6f)), ("far", Eye(-.6f, 130, 12f), at));
        await Clip(game, camera, "front", Eye(.3f, r * 7.4f, 2.2f), foot.Lerp(at, .62f));
        await Cost(game, camera, node, "shrine", Eye(.1f, r * 4.6f, 1.8f), foot.Lerp(at, .7f));
    }

    private static async Task Tomb(GameplaySession game, WorldSession world, Func<string, double, Task>? capture, Action<SpawnedNpc>? kill)
    {
        var crystals = world.Zone.GetNodeOrNull<WardCrystalsNode>("WardCrystals");
        var dome = game.Doors?.All.Select(d => d.Body.GetNodeOrNull<WardDomeNode>("WardDome")).FirstOrDefault(d => d != null);
        var watch = world.WorldRoot.GetNodeOrNull("WardWatch") as WardWatch;
        Check(crystals is { Stones.Count: 5 } && crystals.Stones.Select(s => s.Warder).Order().SequenceEqual([-1, 0, 1, 2, 3]), $"five crystals, one for each warder and one for the Sleeper ({crystals?.Stones.Count})");
        Check(dome != null, "the shell stands over the Sleeper");
        Check(watch != null, "they follow the creatures");
        if (crystals == null || dome == null || watch == null) return;
        int left = NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Where(n => n.Mesh != null)
            .SelectMany(n => Enumerable.Range(0, n.Mesh.GetSurfaceCount()).Select(i => n.Mesh.SurfaceGetMaterial(i)?.ResourceName ?? "")).Count(n => n.EndsWith("_slgemtop1"));
        Check(left == 0, "nothing of the painted crystals is drawn");
        Vector3 Spot(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        SpawnedNpc? Of(int type) => game.Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.NpcTypeId == type);
        foreach (var stone in crystals.Stones.Where(s => s.Warder >= 0))
        {
            var (type, name, _, _, _) = WardCrystals.Warders[stone.Warder];
            var dragon = Of(type);
            Vector3 tip = stone.Tip;
            float aside = dragon == null ? 999 : new Vector2(tip.X - dragon.WorldX, tip.Z - dragon.WorldZ).Length();
            GD.Print($"TOMB crystal of {name}: {stone.Box.Size}, tip {(dragon == null ? "?" : $"{tip.Y - dragon.WorldY:0} m over the dragon, {aside:0} m beside it")}");
            Check(aside < 14, $"it hangs over {name}");
        }
        var sleeper = Of(TombMagic.Sleeper);
        Check(sleeper != null && SleeperLook.IsAsleep(sleeper.Def), "the Sleeper sleeps");
        if (sleeper == null) return;
        GD.Print($"TOMB shell of {dome.Reach} m around {dome.GlobalPosition}, the Sleeper lies at {Spot(sleeper)}");
        Check((dome.GlobalPosition - Spot(sleeper) with { Y = dome.GlobalPosition.Y }).Length() < dome.Reach.X * .35f, "he lies in the middle of it");
        await Until(game, () => game.Actors.BodyOf(sleeper.Id) != null, 8);
        Material[] Skins() => game.Actors.BodyOf(sleeper.Id) is { } body
            ? NearMobTemplate.FindAll<MeshInstance3D>(body).Where(m => m.Mesh != null).SelectMany(m => Enumerable.Range(0, m.Mesh.GetSurfaceCount()).Select(m.GetActiveMaterial)).ToArray() : [];
        await Until(game, () => Skins().Length >= 15, 12);
        var skins = Skins();
        Check(skins.Length >= 15 && skins.All(m => m is ShaderMaterial { ResourceName: "ward_scales" }), $"every part of him has scales without holes ({skins.Length})");
        Check(skins.OfType<ShaderMaterial>().Select(m => m.GetMeta("body_image", "").AsString()).All(f => f.EndsWith(".png") && !f.EndsWith("_ta.png")), "made from the whole pictures");
        watch.Look();
        Check(watch.Sleeps && watch.Living.All(l => l) && dome.Stands && dome.Broken == 0, "all wards stand");

        Camera3D? camera = capture == null ? null : Begin(game, world);
        if (camera != null)
        {
            var floor = dome.GlobalPosition;
            float r = dome.Reach.X;
            world.Player!.TeleportTo(Floor(world, floor + new Vector3(r * .35f, 0, r * 1.18f), 6) + Vector3.Up * .1f);
            var first = crystals.Stones.First(s => s.Warder == (int.TryParse(OS.GetEnvironment("CAMP_CHECK_TOMB_WARDER"), out int w) ? w : 1));
            var dragon = Of(WardCrystals.Warders[first.Warder].Type)!;
            var middle = crystals.Stones.First(s => s.Warder < 0);
            var home = Spot(sleeper);
            // Toward the middle of the hall, where nothing stands in between.
            var inward = (floor - Spot(dragon)) with { Y = 0 };
            inward = inward.Normalized();
            var side = inward.Rotated(Vector3.Up, .9f);
            (string, Vector3, Vector3)[] views =
            [
                ("dome", floor + new Vector3(r * .55f, r * .62f, r * 1.75f), floor + Vector3.Up * r * .30f), ("low", floor + new Vector3(-r * .8f, 3, r * 1.45f), floor + Vector3.Up * r * .35f),
                ("sleeper", home + new Vector3(8, 13, 17), home), ("scales", home + new Vector3(-7, 5, 9), home + Vector3.Up), ("wing", home + new Vector3(10, 6, -12), home + Vector3.Up),
                ("crystal", first.Tip + side * 24 + Vector3.Up * 2, first.Box.GetCenter() + Vector3.Up * 1), ("warder", Spot(dragon) + side * 42 + Vector3.Up * 9, Spot(dragon) + Vector3.Up * 19),
                ("middle", middle.Tip + new Vector3(34, -8, 44), middle.Box.GetCenter()), ("hall", floor + new Vector3(-30, 12, 52), floor + Vector3.Up * 24),
            ];
            await Views(camera, capture!, "tomb", views);
            foreach (var (name, eye, look) in views) await Clip(game, camera, name, eye, look);
            await Cost(game, camera, dome, "shell", views[0].Item2, views[0].Item3);
            await Cost(game, camera, crystals, "crystals", views[6].Item2, views[6].Item3);
        }
        if (kill != null)
        {
            var fallen = Of(WardCrystals.Warders[1].Type)!;
            var its = crystals.Stones.First(s => s.Warder == 1);
            kill(fallen);
            await Until(game, () => its.Power == 0 && !its.Lamp.Visible, 40);
            Check(!watch.Living[1] && its.Power == 0 && !its.Lamp.Visible, $"another player kills a warder, and its crystal goes dark here too ({(watch.Living[1] ? "alive" : "dead")}, {its.Power:0.00}, {its.Lamp.Visible})");
            Check(crystals.Stones.Where(s => s.Warder is >= 0 and not 1).All(s => s.Power == 1) && dome is { Stands: true, Power: < .9f and > .8f }, $"the others shine on, and the shell is weaker ({dome.Power:0.00})");
            return;
        }
        if (OS.GetEnvironment("CAMP_CHECK_TOMB_ASLEEP") == "1") return;

        // A warder dies. In the first moments after arriving nothing fades.
        await Seconds(game, 2.2);
        var warder = Of(WardCrystals.Warders[1].Type)!;
        Gone(warder);
        var dark = crystals.Stones.First(s => s.Warder == 1);
        watch.Look();
        await Seconds(game, .2);
        Check(!watch.Living[1] && dark.Power is < 1 and > .5f, $"the crystal of a dead warder does not go out at once ({dark.Power:0.00})");
        if (OS.GetEnvironment("CAMP_CHECK_TOMB_CLIP") == "death") await Clip(game, camera!, "death", dark.Tip + new Vector3(16, 2, 20), dark.Box.GetCenter(), true);
        await Until(game, () => dark.Power == 0, 8);
        Check(dark.Power == 0 && !dark.Lamp.Visible && crystals.Stones.Where(s => s.Warder is >= 0 and not 1).All(s => s.Power == 1), "it is dark now, and the others are not");
        Check(dome.Power is < .9f and > .8f, $"the shell is weaker ({dome.Power:0.00})");
        if (camera != null) await Views(camera, capture!, "tomb", ("dark", dark.Tip + new Vector3(16, 2, 20), dark.Box.GetCenter()));
        warder.IsAlive = true;
        await Until(game, () => dark.Power == 1, 8);
        Check(dark.Power == 1, "it shines again when the warder is back");

        // The Sleeper wakes: his script takes him away and puts Kerafyrm in his place.
        Gone(sleeper);
        await Seconds(game, 1.2);
        Check(!dome.Stands && dome.Broken is > 0 and < 1, "the shell breaks when he wakes");
        if (camera != null && OS.GetEnvironment("CAMP_CHECK_TOMB_CLIP") == "wake")
        {
            sleeper.IsAlive = true; watch.Look(); await Seconds(game, 3.5); Gone(sleeper);
            await Clip(game, camera, "wake", dome.GlobalPosition + new Vector3(dome.Reach.X * .55f, dome.Reach.X * .62f, dome.Reach.X * 1.75f), dome.GlobalPosition + Vector3.Up * dome.Reach.X * .3f, true);
        }
        if (camera != null) await Views(camera, capture!, "tomb", ("breaking", dome.GlobalPosition + new Vector3(dome.Reach.X * .55f, dome.Reach.X * .62f, dome.Reach.X * 1.75f), dome.GlobalPosition + Vector3.Up * dome.Reach.X * .3f));
        await Until(game, () => dome.Broken >= 1, 8);
        Check(dome.Broken >= 1 && !dome.Visible && (dome.GetParent() as CollisionObject3D)!.CollisionLayer == 0, "it is gone, and nobody runs into it");
        sleeper.IsAlive = true;
        await Until(game, () => dome.Stands && dome.Power > .95f, 6);
        Check(dome is { Stands: true, Broken: 0 } && dome.Visible && (dome.GetParent() as CollisionObject3D)!.CollisionLayer != 0, "it is back with him");
        foreach (bool asleep in new[] { true, false })
            Check(SleeperLook.IsAsleep(new NpcDef { Name = asleep ? "The Sleeper" : "Kerafyrm", ModelCode = "pri" }) == asleep, asleep ? "The Sleeper sleeps" : "Kerafyrm is awake");
    }

    /// <summary>A long wait, or the zone would bring it back in the next moment.</summary>
    private static void Gone(SpawnedNpc npc) => (npc.IsAlive, npc.RespawnTimer) = (false, 9999f);

    private static Camera3D Begin(GameplaySession game, WorldSession world)
    {
        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        if (OS.GetEnvironment("CAMP_CHECK_HOUR") is { Length: > 0 } hour) GameClock.SkipTo(double.Parse(hour, System.Globalization.CultureInfo.InvariantCulture));
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        var camera = new Camera3D { Fov = 62, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        return camera;
    }

    private static Vector3 Floor(WorldSession world, Vector3 at, float over)
        => world.Player!.GetWorld3D().DirectSpaceState.IntersectRay(PhysicsRayQueryParameters3D.Create(at + Vector3.Up * over, at + Vector3.Down * 60, 1)) is { Count: > 0 } hit ? hit["position"].AsVector3() : at;

    private static async Task Views(Camera3D camera, Func<string, double, Task> capture, string what, params (string Name, Vector3 Eye, Vector3 Look)[] views)
    {
        string only = OS.GetEnvironment("CAMP_CHECK_VIEWS");
        foreach (var (name, eye, look) in views)
        {
            if (only.Length > 0 && !only.Split(',').Contains(name)) continue;
            camera.GlobalPosition = eye;
            camera.LookAt(look);
            await capture($"{what}-{name}{OS.GetEnvironment("CAMP_CHECK_HOUR")}", .8);
        }
    }

    /// <summary>Frames of one view, CAMP_CHECK_TOMB_CLIP, as many as CAMP_CHECK_TOMB_FRAMES. Run with --fixed-fps 12.</summary>
    private static async Task Clip(GameplaySession game, Camera3D camera, string name, Vector3 eye, Vector3 look, bool now = false)
    {
        if (OS.GetEnvironment("CAMP_CHECK_TOMB_CLIP") != name) return;
        int frames = int.TryParse(OS.GetEnvironment("CAMP_CHECK_TOMB_FRAMES"), out int many) ? many : 84;
        string folder = ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/clip-{name}");
        System.IO.Directory.CreateDirectory(folder);
        camera.GlobalPosition = eye;
        camera.LookAt(look);
        if (!now) await Seconds(game, 1);
        for (int i = 0; i < frames; i++)
        {
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = game.GetViewport().GetTexture().GetImage();
            image.SaveJpg(System.IO.Path.Combine(folder, $"{i:D3}.jpg"), .93f);
        }
    }

    private static async Task Cost(GameplaySession game, Camera3D camera, Node3D node, string what, Vector3 eye, Vector3 look)
    {
        if (OS.GetEnvironment("CAMP_CHECK_NO_TIMING") == "1") return;
        camera.GlobalPosition = eye;
        camera.LookAt(look);
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        node.SetProcess(false);
        for (int turn = 0; turn < 8; turn++)
        {
            node.Visible = turn % 2 == 0;
            for (int i = 0; i < 40; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        node.Show();
        node.SetProcess(true);
        foreach (var list in times) list.Sort();
        GD.Print($"TOMB frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with the {what}, {times[1][times[1].Count / 2]:F2} ms without, at {game.GetViewport().GetVisibleRect().Size}");
    }

    private static async Task Seconds(GameplaySession game, double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    private static async Task Until(GameplaySession game, Func<bool> done, double seconds)
    {
        for (double t = 0; t < seconds && !done(); t += .1) await Seconds(game, .1);
    }
}

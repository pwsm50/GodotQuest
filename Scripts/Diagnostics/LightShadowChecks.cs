using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The shadows of fires, lamps and carried lights. CAMP_CHECK_FEEL_ONLY=shadows. With a display it takes pictures at the busiest
/// fire and measures there what each part of the fires costs, and what 2, 4 and 8 shadows add.
/// </summary>
internal static class LightShadowChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"SHADOWS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var player = world.Player!;
        var root = world.WorldRoot.GetNode<Node3D>("Fire");
        var shadows = root.GetNode<LightShadows>("Shadows");
        var lights = root.GetNodeOrNull<FireLights>("Light");
        var slots = game.Character.Inventory.Root.Slots;
        var before = slots.ToArray();
        int most = LightShadows.Most;
        CarriedLight? Own() => player.GetNodeOrNull<CarriedLight>("CarriedLight");
        uint Layers() => NearMobTemplate.FindAll<MeshInstance3D>(player.ModelRoot).First().Layers;
        var (good, text) = Walls();
        Check(good, text);
        GameClock.SkipTo(0);
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        try
        {
            var stone = ItemDatabase.All.First(i => i.EqNumber == 10400);
            slots[0] = new() { Id = stone.Id };
            LightShadows.Most = 1;
            await Wait(2.5);
            Check(Own() is { ShadowEnabled: true, ShadowOpacity: 1f }, $"a lightstone throws shadows ({Own()?.ShadowOpacity})");
            Check(shadows.Shown == 1, $"one light has a shadow when the setting is 1 ({shadows.Shown})");
            Check((Layers() & 1) == 0 && Layers() != 0, "its bearer does not stand in their own shadow");
            Check((Own()!.ShadowCasterMask & LightShadows.ZoneLayer) == 0 && (Own()!.ShadowCasterMask & LightShadows.WallLayer) != 0 && shadows.Pieces > 0, $"it looks at {shadows.Pieces} pieces of the zone and not at the zone's blocks");
            // Another player's lightstone, or whoever's.
            if (game.Content.Npcs.Where(n => n.IsAlive).MinBy(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(player.GlobalPosition)) is { } other)
            {
                Array.Clear(slots);
                player.TeleportTo(new Vector3(other.WorldX + 2f, other.WorldY + .1f, other.WorldZ));
                other.Light = 10;
                game.Actors.Dress(other);
                await Wait(2.5);
                var theirs = game.Actors.BodyOf(other.Id)?.GetNodeOrNull<CarriedLight>("CarriedLight") ?? NearMobTemplate.FindAll<CarriedLight>(game.Actors).FirstOrDefault();
                Check(theirs is { ShadowEnabled: true }, "and so does somebody else's");
                other.Light = 0;
                game.Actors.Dress(other);
                await Wait(.3);
                Check(!NearMobTemplate.FindAll<CarriedLight>(game.Actors).Any(), "which goes when they put it away");
                slots[0] = new() { Id = stone.Id };
                await Wait(1.5);
            }
            LightShadows.Most = 0;
            await Wait(1.2);
            Check(shadows.Shown == 0 && (Layers() & 1) != 0, "none when it is off");
            LightShadows.Most = 8;
            await Wait(2);
            Check(shadows.Shown is > 0 and <= 8, $"{shadows.Shown} of at most 8");
            GameClock.SkipTo(13);
            for (int i = 0; i < 20 && (FireLights.Strength > .35f || shadows.Shown > 0); i++) await Wait(.5);
            Check(FireLights.Strength > .4f || shadows.Shown == 0, $"in daylight there are none (fires at {FireLights.Strength:0.00})");
            GameClock.SkipTo(0);
            Check((world.Sun.ShadowCasterMask & LightShadows.WallLayer) == 0, "the sun and the moon draw the zone only once");
            if (capture == null) return ok;

            var flames = world.Fire.Flames.Count > 0 ? world.Fire.Flames : world.Fire.Lamps;
            if (flames.Count > 0 && lights != null)
            {
                // Where most fires and creatures are.
                var living = game.Content.Npcs.Where(n => n.IsAlive).Select(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ)).ToArray();
                var spot = flames.MaxBy(f => flames.Count(g => g.Base.DistanceTo(f.Base) < 25) + 3 * living.Count(n => n.DistanceTo(f.Base) < 20));
                float floor = world.Map.SampleHeight(spot.Base.X, spot.Base.Z, spot.Base.Y);
                player.TeleportTo(new Vector3(spot.Base.X + 1.8f, floor + .1f, spot.Base.Z + 1.2f));
                GD.Print($"SHADOWS at {spot.Base}, floor {floor:0.0}: {flames.Count(g => g.Base.DistanceTo(spot.Base) < 25)} fires and {living.Count(n => n.DistanceTo(spot.Base) < 20)} creatures near");
            }
            foreach (int count in new[] { 0, 8 })
            {
                LightShadows.Most = count;
                await Wait(3);
                await capture($"shadows-{world.ZoneCode}-stone-{count}", .2);
            }
            Array.Clear(slots);
            foreach (int count in new[] { 0, 8 })
            {
                LightShadows.Most = count;
                await Wait(3);
                await capture($"shadows-{world.ZoneCode}-fires-{count}", .2);
            }
            if (lights != null && OS.GetEnvironment("CAMP_CHECK_NO_TIMING") != "1") await Measure(game, world, root, lights, shadows, Wait);
            return ok;
        }
        finally
        {
            LightShadows.Most = most;
            before.CopyTo(slots, 0);
        }
    }

    /// <summary>A wall with a lamp before it, one behind its face, and a lamp's own bowl.</summary>
    private static (bool, string) Walls()
    {
        // Seen from +Z, in the order of corners that the zone files have, and a small bowl 0.2 m around the first lamp.
        static MeshSurfaceData Part(params float[] points) => new() { MaterialId = 0, Positions = points, Normals = new float[points.Length], Uvs = new float[points.Length / 3 * 2], Indices = Enumerable.Range(0, points.Length / 3).ToArray() };
        var wall = Part(-5, -5, 0, -5, 5, 0, 5, 5, 0, -5, -5, 0, 5, 5, 0, 5, -5, 0);
        var bowl = Part(-.2f, -.2f, .1f, .2f, -.2f, .1f, 0, -.2f, .4f);
        var walls = new ZoneWalls([[wall, bowl]], _ => true);
        int whole = walls.Mesh(0)!.SurfaceGetArrayIndexLen(0);
        var before = new Vector3(0, 0, .2f);
        walls.LeaveOut([new FireVolumes.Flame(before, 0, new Vector3(.1f, .2f, .1f), Colors.White)]);
        int left = walls.Mesh(0)!.SurfaceGetArrayIndexLen(0);
        return (whole == 9 && left == 6 && !walls.Holds(before) && walls.Holds(new Vector3(0, 0, -.1f)) && !walls.Holds(new Vector3(0, 0, -2f)), $"a lamp's own bowl is left out ({whole} corners, then {left}), and a lamp behind the face of a wall gets no shadow");
    }

    private static async Task Measure(GameplaySession game, WorldSession world, Node3D root, FireLights lights, LightShadows shadows, Func<double, Task> wait)
    {
        var view = game.GetViewport();
        var rid = view.GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var sync = DisplayServer.WindowGetVsyncMode();
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        view.Scaling3DScale = 2; // the check window is a quarter of 3440x1440
        var heat = root.GetNode<Node3D>("Heat");
        var burning = root.GetChildren().OfType<MultiMeshInstance3D>().ToArray();
        void Set(bool flames, bool air, bool light, int most)
        {
            foreach (var b in burning) b.Visible = flames;
            (heat.Visible, lights.Visible, LightShadows.Most) = (air, light, most);
        }
        (string Name, Action Do)[] ways =
        [
            ("nothing", () => Set(false, false, false, 0)),
            ("flames", () => Set(true, false, false, 0)),
            ("flames and shimmer", () => Set(true, true, false, 0)),
            ("lights too", () => Set(true, true, true, 0)),
            ("2 shadows", () => Set(true, true, true, 2)),
            ("4 shadows", () => Set(true, true, true, 4)),
            ("8 shadows", () => Set(true, true, true, 8)),
        ];
        var found = ways.Select(_ => new List<(double Frame, double Gpu, double Cpu, double Logic, int Shown)>()).ToArray();
        for (int turn = 0; turn < 7; turn++)
            for (int w = 0; w < ways.Length; w++)
            {
                ways[w].Do();
                await wait(1.3);
                var frames = new List<double>(); var gpu = new List<double>(); var cpu = new List<double>(); var logic = new List<double>();
                for (int i = 0; i < 60; i++)
                {
                    ulong start = Time.GetTicksUsec();
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    frames.Add((Time.GetTicksUsec() - start) * .001);
                    gpu.Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                    cpu.Add(RenderingServer.ViewportGetMeasuredRenderTimeCpu(rid) + RenderingServer.GetFrameSetupTimeCpu());
                    logic.Add(Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000);
                }
                found[w].Add((Middle(frames), Middle(gpu), Middle(cpu), Middle(logic), shadows.Shown));
            }
        for (int w = 0; w < ways.Length; w++)
            GD.Print($"SHADOWS cost {world.ZoneCode} {ways[w].Name}: frame {Middle(found[w].Select(f => f.Frame)):0.00} ms, graphics card {Middle(found[w].Select(f => f.Gpu)):0.00}, drawing on the processor {Middle(found[w].Select(f => f.Cpu)):0.00}, game {Middle(found[w].Select(f => f.Logic)):0.00}, {found[w][^1].Shown} shadows");
        Set(true, true, true, LightShadows.Most);
        view.Scaling3DScale = 1;
        DisplayServer.WindowSetVsyncMode(sync);
    }

    private static double Middle(IEnumerable<double> values)
    {
        var sorted = values.Order().ToArray();
        return sorted[sorted.Length / 2];
    }
}

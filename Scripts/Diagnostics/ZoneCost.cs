using CampCheck.Game;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// What a frame in a zone is spent on: CAMP_CHECK_FEEL_ONLY=zonecost with --zone, a display, --disable-vsync and CAMP_CHECK_OFFSCREEN=full.
/// At the places of CAMP_CHECK_WALLS_LOC or CAMP_CHECK_WALLS_AT, or else where many creatures are, it looks four ways, once as in play
/// and once without each of the larger things. CAMP_CHECK_BLOCK_METERS cuts the zone into other blocks.
/// </summary>
internal static partial class ZoneCost
{
    private sealed partial class Phase : Node
    {
        internal string Name_ = "";
        public override void _Process(double delta) => Pace.Lap(Name_);
        public override void _PhysicsProcess(double delta) => Pace.Lap(Name_ + ", physics step");
    }

    internal static async Task Measure(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Wait(double ms) { ulong begun = Time.GetTicksMsec(); do await Frame(); while (Time.GetTicksMsec() - begun < ms); }
        var (player, root) = (world.Player!, game.GetTree().Root);
        (player.InputEnabled, game.Character.DebugUnkillable) = (false, true);
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        var rid = root.GetViewportRid();
        // Each question waits for the thread that draws, so frame times count only with CAMP_CHECK_QUIET=1.
        bool quiet = OS.GetEnvironment("CAMP_CHECK_QUIET") == "1";
        RenderingServer.ViewportSetMeasureRenderTime(rid, !quiet);
        WallCulling.On = false;
        var env = world.Sky.AirForTest;
        bool sun = world.Sun.ShadowEnabled;
        // CAMP_CHECK_COST_WATER=4000: so many pieces of water below the zone, as large zones with a coast have them.
        if (int.TryParse(OS.GetEnvironment("CAMP_CHECK_COST_WATER"), out int waters))
        {
            var look = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/water.gdshader") };
            var sheet = new QuadMesh { Size = Vector2.One * 60f, Material = look };
            for (int i = 0; i < waters; i++) world.Zone!.AddChild(new MeshInstance3D { Mesh = sheet, Position = new Vector3(i % 64 * 64f - 2000f, -400f, i / 64 * 64f - 2000f) });
        }
        var ways = new List<(string Name, Action Off, Action Back)>
        {
            ("as in play", () => { }, () => { }),
            ("without sun shadows", () => world.Sun.ShadowEnabled = false, () => world.Sun.ShadowEnabled = sun),
            ("without the zone", () => world.Zone!.Visible = false, () => world.Zone!.Visible = true),
            ("without creatures", () => game.Actors!.Visible = false, () => game.Actors!.Visible = true),
            ("without creatures and their work", () => (game.Actors!.Visible, game.Actors.ProcessMode) = (false, Node.ProcessModeEnum.Disabled), () => (game.Actors!.Visible, game.Actors.ProcessMode) = (true, Node.ProcessModeEnum.Inherit)),
            ("at half the resolution", () => root.Scaling3DScale = .5f, () => root.Scaling3DScale = 1f),
        };
        await Wait(1500);
        // CAMP_CHECK_COST_PARTS=1: without each part of the world and of the interface instead.
        if (OS.GetEnvironment("CAMP_CHECK_COST_PARTS") != "")
        {
            ways.RemoveRange(1, ways.Count - 1);
            foreach (var part in world.WorldRoot.GetChildren().OfType<Node3D>().Where(n => n.Visible && n is not CameraRig))
                ways.Add(($"without {part.Name}", () => part.Visible = false, () => part.Visible = true));
            foreach (var parent in new[] { (Node)root, game, game.GetParent() }.Distinct())
                foreach (var part in parent.GetChildren().OfType<CanvasLayer>().Where(n => n.Visible && n.GetType().Name != "LoadingScreen"))
                    ways.Add(($"without {part.GetType().Name} {part.Name}", () => part.Visible = false, () => part.Visible = true));
            var layers = root.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>().Where(n => n.Visible && n.GetType().Name != "LoadingScreen").ToArray();
            ways.Add(("without the whole interface", () => { foreach (var l in layers) l.Visible = false; }, () => { foreach (var l in layers) if (GodotObject.IsInstanceValid(l)) l.Visible = true; }));
            ways.Add(("without effects of the air", () => (env.GlowEnabled, env.SsaoEnabled, env.VolumetricFogEnabled) = (false, false, false), () => game.Settings.Apply()));
            foreach (var view in root.FindChildren("*", "SubViewport", true, false).OfType<SubViewport>()) GD.Print($"COST picture {view.GetPath()} {view.Size} {view.RenderTargetUpdateMode}");
            GD.Print($"COST lights {string.Join(", ", world.WorldRoot.FindChildren("*", "Light3D", true, false).OfType<Light3D>().GroupBy(l => $"{l.GetType().Name} {(l.IsVisibleInTree() ? "on" : "off")}{(l.ShadowEnabled ? " with shadow" : "")}").Select(g => $"{g.Count()} {g.Key}"))}");
            GD.Print($"COST pieces {string.Join(", ", world.WorldRoot.FindChildren("*", "VisualInstance3D", true, false).OfType<VisualInstance3D>().GroupBy(l => $"{l.GetType().Name} {(l.IsVisibleInTree() ? "on" : "off")}").Select(g => $"{g.Count()} {g.Key}"))}");
        }
        GD.Print($"COST {world.ZoneCode}: preset {GraphicsPreset.Of(game.Settings)?.Name}, {root.Size}, scale {root.Scaling3DScale}, blocks of {ZoneRenderer.BlockMeters} m, {world.Zone!.BlockCount} blocks, {world.Zone.DrawCount} surfaces, {world.Zone.Triangles} triangles, {game.Content.Npcs.Count(n => n.IsAlive)} creatures, sun shadows {sun} to {world.Sun.DirectionalShadowMaxDistance} m, {root.GetTree().GetNodeCount()} nodes");
        // What the zone's surfaces are, and how many would do.
        foreach (var kind in world.Zone.GetChildren().OfType<MeshInstance3D>().GroupBy(b => b.Name.ToString().EndsWith("solid")))
        {
            var looks = kind.SelectMany(b => Enumerable.Range(0, b.Mesh.GetSurfaceCount()).Select(i => (Block: b.Name.ToString(), Look: b.Mesh.SurfaceGetMaterial(i), Points: b.Mesh is ArrayMesh m ? m.SurfaceGetArrayIndexLen(i) / 3 : 0))).ToArray();
            string Kind(Material m) => m switch
            {
                StandardMaterial3D p => $"plain {p.Transparency} {p.CullMode} {(p.TextureRepeat ? "repeats" : "ends")} {p.ShadingMode} {(p.AlbedoColor == Colors.White ? "" : "tinted ")}{(p.NormalTexture != null ? "normals " : "")}{(p.EmissionEnabled ? "glows " : "")}{(p.NextPass != null ? "next " : "")}{p.AlbedoTexture?.GetWidth()}x{p.AlbedoTexture?.GetHeight()}",
                ShaderMaterial q => $"{q.Shader?.ResourcePath.GetFile()} {(q.Shader?.GetShaderUniformList().Select(u => q.GetShaderParameter(u.AsGodotDictionary()["name"].AsString()).Obj as Texture2D).FirstOrDefault(t => t != null) is { } t ? $"{t.GetWidth()}x{t.GetHeight()}" : "")}",
                _ => "nothing",
            };
            GD.Print($"COST pieces {(kind.Key ? "solid" : "clear")}: {kind.Count()} blocks, {looks.Length} surfaces, {looks.Select(l => l.Look).Distinct().Count()} materials, {looks.Sum(l => l.Points)} triangles");
            foreach (var g in looks.GroupBy(l => Kind(l.Look)).OrderByDescending(g => g.Count()).Take(25))
                GD.Print($"COST pieces   {g.Count(),5} surfaces, {g.Select(l => l.Look).Distinct().Count(),4} materials, {g.Select(l => l.Block).Distinct().Count(),4} blocks, {g.Sum(l => l.Points),8} triangles: {g.Key}");
        }
        // Children of the root, the app, the world and the session, in the order in which they are processed.
        foreach (var (node, name) in new[] { (root as Node, "root"), (world.WorldRoot, "world"), (game, "session") })
            foreach (var child in node.GetChildren()) child.AddChild(new Phase { Name_ = $"{name}: {child.Name}" });
        var late = new Phase { Name_ = "nodes: last", ProcessPriority = 100000, ProcessPhysicsPriority = 100000 };
        var early = new Phase { Name_ = "before the nodes", ProcessPriority = -100000, ProcessPhysicsPriority = -100000 };
        game.AddChild(late);
        game.AddChild(early);
        void Before() => Pace.Lap("deferred work before drawing");
        void After() => Pace.Lap("drawing");
        RenderingServer.Singleton.FramePreDraw += Before;
        RenderingServer.Singleton.FramePostDraw += After;

        var spots = WallGain.Named(world);
        if (spots.Count == 0)
        {
            // Where many creatures are, far from each other.
            var living = game.Content.Npcs.Where(n => n is { IsAlive: true, Unseen: false }).Select(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ)).ToArray();
            foreach (var at in living.OrderByDescending(p => living.Count(o => o.DistanceTo(p) < 80f)))
            {
                if (spots.All(s => s.DistanceTo(at) > 400f)) spots.Add(at);
                if (spots.Count == 3) break;
            }
        }
        var all = ways.Select(_ => new List<double[]>()).ToArray();
        var work = new Dictionary<string, (double Sum, double Most, long Bytes)>();
        int counted = 0;
        var passes = new int[3];
        double held = 0;
        foreach (var spot in spots)
        {
            float floor = world.ClosestFloor(spot.X, spot.Z, spot.Y, 1e5f, spot.Y);
            player.TeleportTo(new Vector3(spot.X, floor + .05f, spot.Z));
            await Wait(2500);
            for (int turn = 0; turn < 4; turn++)
            {
                world.CameraRig.AddYaw(Mathf.Tau / 4);
                var seen = ways.Select(_ => new List<double[]>()).ToArray();
                for (int round = 0; round < (ways.Count > 6 ? 1 : 3); round++)
                    for (int w = 0; w < ways.Count; w++)
                    {
                        ways[w].Off();
                        await Wait(250);
                        if (w == 0) Pace.Count(work);
                        double heldBefore = GC.GetTotalPauseDuration().TotalMilliseconds;
                        int[] passesBefore = [GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2)];
                        for (int i = 0; i < 40; i++)
                        {
                            world.CameraRig.AddYaw(i % 2 == 0 ? .002f : -.002f);
                            ulong start = Time.GetTicksUsec();
                            await Frame();
                            seen[w].Add([(Time.GetTicksUsec() - start) * .001, Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000,
                                quiet ? 0 : RenderingServer.ViewportGetMeasuredRenderTimeCpu(rid) + RenderingServer.GetFrameSetupTimeCpu(), quiet ? 0 : RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid),
                                Seen(RenderingServer.ViewportRenderInfoType.Visible, RenderingServer.ViewportRenderInfo.DrawCallsInFrame), Seen(RenderingServer.ViewportRenderInfoType.Visible, RenderingServer.ViewportRenderInfo.PrimitivesInFrame),
                                Seen(RenderingServer.ViewportRenderInfoType.Shadow, RenderingServer.ViewportRenderInfo.DrawCallsInFrame), Seen(RenderingServer.ViewportRenderInfoType.Shadow, RenderingServer.ViewportRenderInfo.PrimitivesInFrame)]);
                            if (w == 0) counted++;
                        }
                        Pace.Count(null);
                        if (w == 0)
                        {
                            held += GC.GetTotalPauseDuration().TotalMilliseconds - heldBefore;
                            for (int g = 0; g < 3; g++) passes[g] += GC.CollectionCount(g) - passesBefore[g];
                        }
                        ways[w].Back();
                    }
                for (int w = 0; w < ways.Count; w++) all[w].Add(Enumerable.Range(0, 8).Select(k => seen[w].Select(t => t[k]).Order().ElementAt(seen[w].Count / 2)).ToArray());
                int busy = game.Content.Npcs.Count(n => game.Actors!.BodyOf(n.Id) != null && game.Actors.IsRigBusy(n.Id) == true);
                GD.Print($"COST {busy} skeletons at work; view {turn} of {spot}: frame {all[0][^1][0]:0.00}, processor drawing {all[0][^1][2]:0.00}, graphics card {all[0][^1][3]:0.00} ms");
            }
        }
        RenderingServer.Singleton.FramePreDraw -= Before;
        RenderingServer.Singleton.FramePostDraw -= After;
        for (int w = 0; w < ways.Count; w++)
        {
            double Of(int k) => all[w].Average(t => t[k]);
            GD.Print($"COST {ways[w].Name,-46} frame {Of(0):0.00}, worst view {all[w].Max(t => t[0]):0.00}, game {Of(1):0.00}, processor drawing {Of(2):0.00}, graphics card {Of(3):0.00} ms; {Of(4):0} draw calls, {Of(5) / 1000:0}k triangles; shadows {Of(6):0} draw calls, {Of(7) / 1000:0}k triangles");
        }
        foreach (var (name, (sum, most, bytes)) in work.OrderByDescending(p => p.Value.Sum).Take(32)) GD.Print($"COST work {sum / counted,7:0.000} ms a frame, at most {most,7:0.00}, {bytes / 1024.0 / counted,7:0.0} KB: {name}");
        foreach (var (name, (_, _, bytes)) in work.OrderByDescending(p => p.Value.Bytes).Take(12)) GD.Print($"COST memory {bytes / 1024.0 / counted,7:0.0} KB a frame: {name}");
        GD.Print($"COST memory: {passes[0]} small, {passes[1]} middle and {passes[2]} full clean-ups in {counted} frames as in play held everything up for {held:0.0} ms, {work.Values.Sum(w => w.Bytes) / 1024.0 / counted:0} KB a frame");
        check(all[0].Count > 0, "measured");

        double Seen(RenderingServer.ViewportRenderInfoType type, RenderingServer.ViewportRenderInfo what) => quiet ? 0 : RenderingServer.ViewportGetRenderInfo(rid, type, what);
    }
}

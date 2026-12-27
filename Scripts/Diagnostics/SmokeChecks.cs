using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Volumetric steam and smoke in whichever zone is loaded: nothing painted left, pictures, and what it costs. CAMP_CHECK_FEEL_ONLY=smoke.</summary>
internal static class SmokeChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string,double,Task> capture)
    {
        bool ok = true, painted = SmokeVolumes.KeepPainted;
        void Check(bool good, string text) { GD.Print($"SMOKE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        string zone = world.ZoneCode, look = painted ? "painted" : "new";
        var puffs = world.Smoke.Puffs;
        int left = NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Sum(node => Enumerable.Range(0, node.Mesh.GetSurfaceCount())
            .Count(i => SmokeVolumes.IsSmoke(node.Mesh.SurfaceGetMaterial(i)?.ResourceName ?? "", zone)));
        int materials = world.Meta.Materials.Count(m => SmokeVolumes.IsSmoke(m.Name, zone));
        Check(painted || left == 0, $"{zone}: no painted smoke drawn, {world.Smoke.CardTriangles} triangles replaced");
        Check(materials == 0 || puffs.Count > 0, $"{materials} smoke materials became {string.Join(", ", puffs.GroupBy(p => p.Shape).Select(g => $"{g.Count()} {g.Key}"))}");
        Check(puffs.All(p => p.Shape == SmokeVolumes.Shape.Bank || p.Size is { X: < 30, Y: > .2f and < 160, Z: < 30 }), "every plume has a sensible size");
        var kinds = puffs.GroupBy(p => (p.Shape, p.Size.Snapped(.2f))).OrderByDescending(k => k.Key.Shape).ThenByDescending(k => k.First().Size.Y).ToList();
        foreach (var kind in kinds) GD.Print($"SMOKE {kind.Key.Shape} {kind.Key.Item2} x{kind.Count()} first {kind.First().Base}");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase) || puffs.Count == 0) return ok;

        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        var camera = new Camera3D { Fov = 60, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        await game.ToSignal(game.GetTree().CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout); // the noise builds on a thread
        var view = game.GetViewport();
        var rid = view.GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        // With the painted smoke kept, both kinds are timed in turns, so that other programs weigh on them equally.
        var volumes = world.WorldRoot.GetNode<Node3D>("Smoke");
        var cards = new List<(Mesh Mesh, int Surface, Material Paint)>();
        var gone = new ShaderMaterial { Shader = new Shader { Code = "shader_type spatial; void vertex() { POSITION = vec4(2.0, 2.0, 2.0, 1.0); }" } };
        if (painted)
        {
            volumes = world.Smoke.Build(world.WorldRoot.GetChildren().OfType<WorldEnvironment>().First().Environment, true);
            world.WorldRoot.AddChild(volumes);
            volumes.Hide();
            foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Select(n => n.Mesh).Distinct())
                for (int i = 0; i < mesh.GetSurfaceCount(); i++)
                    if (mesh.SurfaceGetMaterial(i) is { } m && SmokeVolumes.IsSmoke(m.ResourceName, zone)) cards.Add((mesh, i, m));
        }
        void Show(bool cardsToo, bool smoke)
        {
            volumes.Visible = smoke;
            foreach (var (mesh, i, paint) in cards) mesh.SurfaceSetMaterial(i, cardsToo ? paint : gone);
        }
        async Task<double> Gpu()
        {
            var times = new List<double>();
            for (int i = 0; i < 22; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 6) times.Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
            times.Sort();
            return times[times.Count / 2];
        }
        async Task Shot(string name, Vector3 at, Vector3 target)
        {
            camera.GlobalPosition = at;
            camera.LookAt(target);
            await capture($"smoke-{zone}-{name}-{look}", .3);
            if (!painted || OS.GetEnvironment("CAMP_CHECK_NO_TIMING") == "1") return;
            view.Scaling3DScale = 2; // the check window is a quarter of 3440x1440
            var turns = new List<(double None, double Cards, double Smoke)>();
            for (int turn = 0; turn < 9; turn++)
            {
                Show(false, false);
                double none = await Gpu();
                Show(true, false);
                double old = await Gpu();
                Show(false, true);
                turns.Add((none, old, await Gpu()));
            }
            Show(true, false);
            double Middle(Func<(double None, double Cards, double Smoke), double> f) => turns.Select(f).Order().ElementAt(turns.Count / 2);
            GD.Print($"SMOKE gpu {zone} {name}: whole picture {Middle(t => t.None):F2} ms, painted smoke adds {Middle(t => t.Cards - t.None):F2}, volumetric adds {Middle(t => t.Smoke - t.None):F2}");
            view.Scaling3DScale = 1;
        }
        // The side with the most open ground, looking in.
        Vector3 Clear(Vector3 target, float distance, float lift)
        {
            var space = view.World3D.DirectSpaceState;
            return Enumerable.Range(0, 24).Select(i => target + Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Pi / 12) * distance + Vector3.Up * lift)
                .MaxBy(p =>
                {
                    var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(p, target, 1));
                    return hit.Count == 0 ? 1000 : 1000 - ((Vector3)hit["position"]).DistanceTo(target);
                });
        }
        foreach (var (kind, i) in kinds.DistinctBy(k => (k.Key.Shape, k.Key.Item2.Snapped(2))).Take(3).Select((k, i) => (k, i)))
        {
            var p = kind.MaxBy(a => puffs.Count(b => a.Base.DistanceTo(b.Base) < 60));
            if (p.Shape == SmokeVolumes.Shape.Bank)
            {
                await Shot($"kind{i}-within", p.Middle + Vector3.Up * 1.7f, p.Middle + new Vector3(8, 0, 3));
                await Shot($"kind{i}-across", Clear(p.Middle, 7, 1.7f), p.Middle);
                continue;
            }
            var mid = p.Base + Vector3.Up * p.Size.Y * .5f;
            float wide = MathF.Max(p.Size.Y, MathF.Min(MathF.Max(p.Size.X, p.Size.Z), 20)) + .6f;
            await Shot($"kind{i}-near", Clear(mid, wide * .9f, -p.Size.Y * .2f), mid);
            await Shot($"kind{i}-far", Clear(mid, wide * 3f, p.Size.Y * .3f), mid);
            if (i == 0) await Shot("inside", mid + new Vector3(.1f, -p.Size.Y * .2f, .1f), mid + new Vector3(10, 0, 4));
        }
        camera.QueueFree();
        return ok;
    }
}

using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Volumetric fire in whichever zone is loaded: nothing painted left, pictures, and what it costs. CAMP_CHECK_FEEL_ONLY=fire.</summary>
internal static class FireChecks
{
    /// <summary>The flames of the later zones, from a file such as the extractor writes.</summary>
    private static (bool Good, string Text) FromFile()
    {
        string root = Path.Combine(Path.GetTempPath(), "campcheck-emitters-" + Guid.NewGuid().ToString("N")), folder = Path.Combine(root, "quarm", "lampzone", "Zone");
        Directory.CreateDirectory(folder);
        try
        {
            string One(string at, string picture, string tint) => $$"""{"on":"torch","at":[{{at}}],"pictures":["{{picture}}"],"size":2,"movement":3,"particles":30,"radius":0.5,"angle":10,"life":1000,"speed":2,"direction":[0,0,1],"rate":20,"scale":0.5,"tint":[{{tint}}]}""";
            File.WriteAllText(Path.Combine(folder, "lampzone_emitters.json"), "[" + string.Join(",", One("1,2,3", "flame1", "255,200,90,255"), One("1,2.01,3", "fire2", "255,255,255,255"), One("5,2,3", "geng10", "0,5,3,0"), One("9,2,3", "geng00", "0,5,3,0").Replace("\"torch\"", "\"poklamp500\""), One("7,2,3", "csmoke", "0,5,3,0"), One("7,2,3", "gene01", "0,5,3,0"), One("11,2,3", "genpop01", "0,5,3,0"), One("13,2,3", "geng00", "0,5,3,0").Replace("\"torch\"", "\"katslamp302\""), One("15,2,3", "genpop00", "0,5,3,0").Replace("\"torch\"", "\"srtbrazr501\"")) + "]");
            var fire = new FireVolumes();
            fire.ReadEmitters(root, "lampzone", 3.048f);
            fire.Solve();
            var flames = fire.Flames;
            bool good = flames.Count == 6 && MathF.Abs(flames[5].Base.Y - (2 - .86f) * 3.048f) < .01f && flames[5].Size.X > 2 && flames[3].Hue.G > .9f && flames[4].Size.Y > .3f && flames[0].Base.DistanceTo(new Vector3(1, 2, 3) * 3.048f) < .1f && flames[2].Hue.R > .9f && flames[2].Size.Y <= .3f && flames[0].Hue.R > .9f && flames[1].Hue.B > .9f && flames[1].Hue.R < .2f
                && MathF.Abs(flames[0].Size.Y - 1.524f) < .001f && fire.OtherParticles.Count == 2;
            return (good, $"particles of lamps became {flames.Count} flames, {string.Join(" and ", flames.Select(f => $"{f.Size} {f.Hue.ToHtml(false)}"))}, and smoke none");
        }
        finally { Directory.Delete(root, true); }
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string,double,Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"FIRE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        string zone = world.ZoneCode;
        var fire = world.Fire;
        int left = NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Sum(node => Enumerable.Range(0, node.Mesh.GetSurfaceCount())
            .Count(i => FireVolumes.Classify(node.Mesh.SurfaceGetMaterial(i)?.ResourceName ?? "", zone) == FireVolumes.Kind.Card));
        int painted = world.Meta.Materials.Count(m => FireVolumes.Classify(m.Name, zone) is FireVolumes.Kind.Card or FireVolumes.Kind.Hearth);
        foreach (var kind in fire.Lamps.GroupBy(l => (l.Size.Snapped(.1f), l.Hue.ToHtml(false)))) GD.Print($"FIRE lamp {kind.Key} x{kind.Count()} first {kind.First().Base}");
        if (fire.Lit.Count > 0) GD.Print($"FIRE lit: {string.Join(", ", fire.Lit.Select(l => $"{l.Key} x{l.Value}"))}");
        foreach (var (pictures, count) in fire.OtherParticles) GD.Print($"FIRE no fire: {pictures} x{count}");
        var (good, text) = FromFile();
        Check(good, text);
        Check(left == 0, $"{zone}: no fire cards drawn, {fire.CardTriangles} triangles replaced");
        Check(painted == 0 || fire.Flames.Count + fire.Rings.Count > 0, $"{painted} fire materials became {fire.Flames.Count} flames and {fire.Rings.Count} rings");
        Check(fire.Flames.All(f => f.Size.Y is > .02f and < 30 && f.Size.X < 30), "every flame has a sensible size");
        // Light falls on the drawn side of every surface.
        double all = 0, right = 0;
        foreach (var node in NearMobTemplate.FindAll<MeshInstance3D>(world.Zone))
            for (int s = 0; s < node.Mesh.GetSurfaceCount(); s++)
            {
                // Leaves take their light from above, whichever way they face.
                if (node.Mesh.SurfaceGetMaterial(s) is StandardMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.AlphaScissor }) continue;
                var arrays = node.Mesh.SurfaceGetArrays(s);
                var (points, normals, order) = (arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array(), arrays[(int)Mesh.ArrayType.Normal].AsVector3Array(), arrays[(int)Mesh.ArrayType.Index].AsInt32Array());
                for (int i = 0; i + 2 < order.Length; i += 3)
                {
                    var face = (points[order[i + 2]] - points[order[i]]).Cross(points[order[i + 1]] - points[order[i]]);
                    float area = face.Length();
                    if (area < 1e-4f || normals.Length != points.Length) continue;
                    all += area;
                    if (face.Dot(normals[order[i]] + normals[order[i + 1]] + normals[order[i + 2]]) > 1.5f * area) right += area;
                }
            }
        Check(right > .97 * all, $"{100 * right / Math.Max(1, all):0.0}% of the zone's surface has its light from the right side");
        foreach (var kind in fire.Flames.GroupBy(f => f.Size.Snapped(.1f)))
            GD.Print($"FIRE size {kind.Key} x{kind.Count()} first {kind.First().Base}");
        foreach (var r in fire.Rings) GD.Print($"FIRE ring {r}");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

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
        var root = world.WorldRoot.GetNode<Node3D>("Fire");
        var heat = root.GetNode<Node3D>("Heat");
        var light = root.GetNode<FireLights>("Light");
        GD.Print($"FIRE {light.Count} lights for {fire.Flames.Count} flames and {fire.Lamps.Count} lamps");
        Check(fire.Flames.Count + fire.Lamps.Count == 0 || light.Count > 0, "the fires light their surroundings");
        if (OS.GetEnvironment("CAMP_CHECK_HOUR") is { Length: > 0 } hour) Game.Content.GameClock.SkipTo(double.Parse(hour, System.Globalization.CultureInfo.InvariantCulture));
        if (OS.GetEnvironment("CAMP_CHECK_NO_HEAT") == "1") heat.Hide();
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
        async Task Shot(string name, Vector3 at, Vector3 look)
        {
            camera.GlobalPosition = at;
            camera.LookAt(look);
            await capture($"fire-{zone}-{name}", .3);
            if (OS.GetEnvironment("CAMP_CHECK_NO_TIMING") == "1") return;
            view.Scaling3DScale = 2; // the check window is a quarter of 3440x1440
            // Timed in turns, so that other programs weigh on all three equally.
            var turns = new List<(double None, double Fire, double Heat, double Light)>();
            for (int turn = 0; turn < 9; turn++)
            {
                root.Hide();
                double none = await Gpu();
                root.Show();
                heat.Hide();
                light.Hide();
                double flames = await Gpu();
                heat.Show();
                double shimmer = await Gpu();
                light.Show();
                turns.Add((none, flames, shimmer, await Gpu()));
            }
            view.Scaling3DScale = 1;
            double Middle(Func<(double None, double Fire, double Heat, double Light), double> f) => turns.Select(f).Order().ElementAt(turns.Count / 2);
            GD.Print($"FIRE gpu {zone} {name}: whole picture {Middle(t => t.None):F2} ms, fire adds {Middle(t => t.Fire - t.None):F2}, shimmer adds {Middle(t => t.Heat - t.Fire):F2}, {light.GetChildren().OfType<OmniLight3D>().Count(l => l.Visible)} lights near add {Middle(t => t.Light - t.Heat):F2}");
        }
        // Stand where the ground is open and look at the fire from there.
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
        async Task Around(string name, FireVolumes.Flame f)
        {
            var mid = f.Base + Vector3.Up * f.Size.Y * .5f;
            float near = MathF.Max(1.6f, f.Size.Y * 2.6f);
            await Shot(name + "-near", Clear(mid, near, f.Size.Y * .2f), mid);
            await Shot(name + "-far", Clear(mid, near * 4, f.Size.Y), mid);
        }
        var flames = fire.Flames;
        int Company(FireVolumes.Flame f) => flames.Count(g => g.Base.DistanceTo(f.Base) < 45);
        if (zone == "butcher") {
            // Dock torches stand over water.
            bool OverWater(FireVolumes.Flame f) => Enumerable.Range(1, 12).Any(i => world.Water!.Contains(f.Base + Vector3.Down * i));
            var dock = flames.Where(f => f.Size.X < .4f && OverWater(f)).ToList();
            GD.Print($"FIRE {dock.Count} torches over water: {string.Join(" ", dock.Select(f => f.Base.Round()))}");
            await Around("dock", dock.MaxBy(f => dock.Count(g => g.Base.DistanceTo(f.Base) < 60)));
        }
        else if (zone == "gfaydark") {
            foreach (var f in flames.Where(f => f.Size.Y > 1.05f)) GD.Print($"FIRE big {f}");
            await Around("tunnel", flames.MaxBy(f => f.Size.Y));
        }
        else if (world.Meta.Materials.Any(m => FireVolumes.Classify(m.Name, zone) == FireVolumes.Kind.Hearth))
        {
            var f = flames[0];
            var mid = f.Base + Vector3.Up * f.Size.Y * .5f;
            await Shot("hearth", mid + new Vector3(MathF.Sin(f.Yaw), .15f, MathF.Cos(f.Yaw)) * f.Size.Y * 1.6f, mid);
        } // hearths are found while the cells load, before the cards are grouped
        else foreach (var kind in flames.GroupBy(f => (f.Hue, f.Size.Snapped(.2f))).OrderByDescending(k => k.First().Size.Y).GroupBy(k => k.Key.Hue).SelectMany(h => h.Select((k, i) => (k, i))).OrderBy(x => x.i).Select(x => x.k).Take(3).Select((k, i) => (k, i)))
            await Around("kind" + kind.i, kind.k.First());
        foreach (var kind in fire.Lamps.GroupBy(l => l.Hue).Take(2).Select((k, i) => (k, i))) await Around("lamp" + kind.i, kind.k.First());
        foreach (var ring in fire.Rings)
        {
            float Ground(Vector3 p) => world.Map.SampleHeight(p.X, p.Z, ring.Base.Y);
            Vector3 Spot(float radius, float angle, float lift)
            {
                var p = ring.Base + Vector3.Forward.Rotated(Vector3.Up, angle) * radius;
                return new Vector3(p.X, Ground(p) + lift, p.Z);
            }
            await Shot("ring-outside", Spot(ring.Outer + 70, 1.2f, 6), Spot(ring.Outer, 1.2f, 16));
            await Shot("ring-close", Spot(ring.Outer + 14, 1.2f, 2), Spot(ring.Outer, 1.35f, 12));
            await Shot("ring-within", Spot((ring.Inner + ring.Outer) * .5f, 1.2f, 2), Spot(ring.Outer, 1.5f, 6));
            await Shot("ring-inside", Spot(ring.Inner * .5f, 1.2f, 6), Spot(ring.Inner, 1.2f, 14));
            await Shot("ring-above", ring.Base + Vector3.Forward.Rotated(Vector3.Up, 1.2f) * (ring.Outer + 170) + Vector3.Up * 130, ring.Base);
        }
        camera.QueueFree();
        return ok;
    }
}

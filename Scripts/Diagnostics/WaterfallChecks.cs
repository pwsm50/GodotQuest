using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Waterfalls: one sheet in each place, foam where they land. CAMP_CHECK_FEEL_ONLY=falls, which also takes pictures in Chardok, and
/// with CAMP_CHECK_FALLS_CLIP=60 and --fixed-fps 15 that many frames for a clip.</summary>
internal static class WaterfallChecks
{
    internal static void Rules(Action<bool, string> check)
    {
        // A sheet 4 m wide, cut along one or the other diagonal.
        static MeshSurfaceData Sheet(int material, float low, float high, bool turned, float z = 0) => new()
        {
            MaterialId = material, Indices = turned ? [1, 0, 3, 1, 3, 2] : [0, 1, 2, 0, 2, 3],
            Positions = [0, low, z, 4, low, z, 4, high, z, 0, high, z], Normals = new float[12], Uvs = new float[8],
        };
        static (List<(Waterfalls.Edge Edge, float Drop)> Lands, List<MeshSurfaceData> Left) Shape(params MeshSurfaceData[] sheets)
        {
            var cells = sheets.Select(s => new List<MeshSurfaceData> { s }).ToArray();
            return (Waterfalls.Shape(cells, id => id < 2), [.. cells.SelectMany(c => c)]);
        }

        var pair = Shape(Sheet(0, 0, 10, false), Sheet(1, 0, 10, true));
        check(pair.Left.Sum(s => s.TriangleCount) == 2, "a waterfall of two sheets in one place is drawn once");
        check(pair.Lands.Count == 1 && Mathf.IsEqualApprox(pair.Lands[0].Drop, 10f) && pair.Lands[0].Edge.From.Y == 0f, "it lands at its lower edge, 10 m below the crest");
        var s = pair.Left[0];
        check(s.VertexCount == 6 && Enumerable.Range(0, 6).All(v => Mathf.IsEqualApprox(s.Uvs[v * 2], 10f - s.Positions[v * 3 + 1]) && Mathf.IsEqualApprox(s.Uvs[v * 2 + 1], s.Positions[v * 3 + 1])), "each corner knows how far it has fallen and how far it still falls");
        var tall = Shape(Sheet(0, 0, 5, false), Sheet(0, 5, 10, false));
        check(tall.Lands.Count == 1 && Mathf.IsEqualApprox(tall.Lands[0].Drop, 10f), "a waterfall in pieces lands once");
        check(Shape(Sheet(0, 0, 10, false), Sheet(0, 0, 10, false, 3)).Left.Sum(p => p.TriangleCount) == 4, "one behind another stays");
        check(Shape(Sheet(0, 0, 1, false)).Lands.Count == 0, "a low step has no spray");
        var other = Shape(Sheet(5, 0, 10, false), Sheet(5, 0, 10, true));
        check(other.Lands.Count == 0 && other.Left.Sum(p => p.TriangleCount) == 4, "what is no waterfall stays as it is");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"FALLS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        Rules(Check);
        var surfaces = world.Zone.GetChildren().OfType<MeshInstance3D>().SelectMany(b => Enumerable.Range(0, b.Mesh.GetSurfaceCount()).Select(i => (b.Mesh, Surface: i, Look: b.Mesh.SurfaceGetMaterial(i)))).ToList();
        int falling = surfaces.Where(s => WaterSurface.IsFall(s.Look)).Sum(s => ((ArrayMesh)s.Mesh).SurfaceGetArrayIndexLen(s.Surface) / 3), sprays = surfaces.Count(s => s.Look == WaterSurface.Spray);
        GD.Print($"FALLS {world.ZoneCode}: {falling} triangles of falling water, spray in {sprays} places");
        foreach (var (mesh, surface, look) in surfaces.Where(s => s.Look == WaterSurface.Spray))
        {
            var box = mesh.GetAabb();
            GD.Print($"FALLS spray at {box.GetCenter():F0}, {box.Size:F0} m, {((ArrayMesh)mesh).SurfaceGetArrayIndexLen(surface) / 3} triangles");
        }
        bool chardok = world.ZoneCode == "chardok";
        if (!chardok && sprays == 0) return ok;
        if (chardok) Check(falling > 0 && sprays > 0, "the waterfalls of Chardok have spray where they land");
        if (chardok) Check(world.Zone.GetChildren().OfType<MeshInstance3D>().Any(b => Enumerable.Range(0, b.Mesh.GetSurfaceCount()).Any(i => WaterSurface.IsPool(b.Mesh.SurfaceGetMaterial(i)))), "and fall into water");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;
        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        var camera = new Camera3D { Fov = 65, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        const float foot = .3048f;
        string[] wanted = OS.GetEnvironment("CAMP_CHECK_VIEWS").Split(',', StringSplitOptions.RemoveEmptyEntries);
        _ = int.TryParse(OS.GetEnvironment("CAMP_CHECK_FALLS_CLIP"), out int frames);
        var views = new List<(string Name, Vector3 From, Vector3 To)>
        {
            ("lower", new Vector3(120, -298, -36), new Vector3(200, -290, 30)), ("along", new Vector3(222, -303, 5), new Vector3(140, -295, 15)),
            ("near", new Vector3(170, -304, 0), new Vector3(190, -300, 30)), ("behind", new Vector3(190, -300, 80), new Vector3(180, -290, 40)), ("upper", new Vector3(352, -112, 245), new Vector3(322, -100, 205)),
        };
        if (!chardok)
        {
            // From both sides of the first landings.
            views.Clear();
            foreach (var (mesh, surface, _) in surfaces.Where(s => s.Look == WaterSurface.Spray).Take(2))
            {
                Vector3 at = mesh.GetAabb().GetCenter() / foot, way = mesh.SurfaceGetArrays(surface)[(int)Mesh.ArrayType.Normal].AsVector3Array()[0];
                foreach (int side in new[] { 1, -1 }) views.Add(($"{world.ZoneCode}-{views.Count}", at + way * side * 28 + Vector3.Up * 9, at + Vector3.Up * 10));
            }
        }
        foreach (var (name, from, to) in views)
        {
            if (wanted.Length > 0 && !wanted.Contains(name)) continue;
            camera.GlobalPosition = from * foot;
            camera.LookAt(to * foot);
            await capture("falls-" + name, .8);
            for (int i = 0; i < frames; i++)
            {
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = game.GetViewport().GetTexture().GetImage();
                image.SavePng(ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/clip-{name}-{i:000}.png"));
            }
        }
        return ok;
    }
}

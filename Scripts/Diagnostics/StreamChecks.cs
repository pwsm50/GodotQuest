using System.Globalization;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Streams: water that runs downhill. CAMP_CHECK_FEEL_ONLY=streams with --zone, by default Firiona Vie. With a display it takes
/// pictures by day and by night, from below, from above and across, or CAMP_CHECK_STREAMS_AT=name:hour,eye x,y,z,toward x,y,z;... instead, CAMP_CHECK_VIEWS=below-day picks some,
/// and with CAMP_CHECK_STREAMS_CLIP=60 and --fixed-fps 15 that many frames of each for a clip.</summary>
internal static class StreamChecks
{
    internal static void Rules(Action<bool, string> check)
    {
        // A strip of water along x, 4 m wide, through the given heights every 10 m. Looking up, or down for its lower side.
        static MeshSurfaceData Strip(int material, float[] heights, bool up = true, float wide = 4f, float lift = 0f)
        {
            var positions = heights.SelectMany((h, i) => new[] { i * 10f, h + lift, 0f, i * 10f, h + lift, wide }).ToArray();
            int[] one = up ? [0, 1, 2, 1, 3, 2] : [0, 2, 1, 1, 2, 3];
            return new MeshSurfaceData { MaterialId = material, Positions = positions, Normals = new float[positions.Length], Uvs = new float[positions.Length / 3 * 2], Indices = [.. Enumerable.Range(0, heights.Length - 1).SelectMany(i => one.Select(v => v + i * 2))] };
        }
        static (List<MeshSurfaceData> Still, List<MeshSurfaceData> Runs, int Lands) Shape(params MeshSurfaceData[] parts)
        {
            var cells = parts.Select(p => new List<MeshSurfaceData> { p }).ToArray();
            var lands = Streams.Shape(cells, id => id < 5, id => id + 10).Lands;
            var all = cells.SelectMany(c => c).ToList();
            return (all.Where(s => s.MaterialId < 10).ToList(), all.Where(s => s.MaterialId >= 10).ToList(), lands.Count);
        }
        static int Count(List<MeshSurfaceData> parts) => parts.Sum(p => p.TriangleCount);

        var hill = Shape(Strip(0, [9, 6, 6, 3, 0]));
        check(Count(hill.Runs) == 8 && hill.Still.Count == 0, "a stream runs, also where it crosses level ground");
        check(hill.Runs.All(r => Enumerable.Range(0, r.VertexCount).All(v => r.Uvs[v * 2] > .4f && MathF.Abs(r.Uvs[v * 2 + 1]) < r.Uvs[v * 2] * .3f)), "all of it runs downhill");
        check(hill.Runs.All(r => Enumerable.Range(0, r.VertexCount).All(v => r.Normals[v * 3 + 1] > .5f)), "and looks up");
        check(Count(Shape(Strip(0, [5, 5, 5, 5])).Runs) == 0, "still water stays as it is");
        check(Count(Shape(Strip(0, [5.2f, 5.1f, 5, 5])).Runs) == 0, "and so does water that hardly slopes");
        var both = Shape(Strip(0, [9, 6, 3, 0]), Strip(1, [9, 6, 3, 0], up: false, lift: -.05f));
        check(Count(both.Runs) == 6 && both.Still.Count == 0, "the lower side of a stream is not drawn on top of it");
        check(Count(Shape(Strip(0, [9, 6, 3, 0], up: false)).Runs) == 6, "a stream that only has a lower side runs too");
        var lake = Shape(Strip(0, [9, 6, 3, 0, .. new float[19]], wide: 60f));
        check(Count(lake.Runs) == 6 && Count(lake.Still) == 38, "the lake at its end lies still");
        var ridge = Shape(Strip(0, [0, 4, 8, 4, 0]));
        check(ridge.Runs.All(r => Enumerable.Range(0, r.VertexCount).All(v => MathF.Abs(r.Positions[v * 3] - 20f) < 1f || r.Uvs[v * 2] * (r.Positions[v * 3] - 20f) > 0f)), "water runs down both sides of a hill");
        check(Shape(Strip(0, [30, 30, 5, 5])).Lands > 0 && hill.Lands == 0, "it splashes where it falls steeply, and only there");
        check(Count(Shape(Strip(7, [9, 6, 3, 0])).Runs) == 0, "what is no water stays as it is");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"STREAMS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        Rules(Check);
        var corners = new List<(Vector3 At, Vector3 Up, Vector3 Flow)>();
        int spray = 0;
        foreach (var mesh in world.Zone.GetChildren().OfType<MeshInstance3D>().Select(b => b.Mesh))
            for (int i = 0; i < mesh.GetSurfaceCount(); i++)
            {
                if (mesh.SurfaceGetMaterial(i) == WaterSurface.Spray) spray++;
                if (!WaterSurface.IsStream(mesh.SurfaceGetMaterial(i))) continue;
                using var arrays = mesh.SurfaceGetArrays(i);
                var (at, up, flow) = (arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array(), arrays[(int)Mesh.ArrayType.Normal].AsVector3Array(), arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array());
                for (int v = 0; v < at.Length; v++) corners.Add((at[v], up[v], new Vector3(flow[v].X, 0f, flow[v].Y)));
            }
        Check(corners.Count > 0, $"{corners.Count / 3} triangles of running water in {world.ZoneCode}, spray in {spray} places");
        if (corners.Count == 0) return ok;
        // Where the water slopes, it must not climb.
        var slopes = corners.Where(c => c.Up.Y < .995f).ToList();
        int wrong = slopes.Count(c => new Vector3(c.Up.X, 0f, c.Up.Z).Normalized().Dot(c.Flow.Normalized()) < -.2f);
        Check(slopes.Count > 0 && wrong < slopes.Count * .1f, $"it runs down its slopes, apart from bumps ({wrong} of {slopes.Count} corners climb)");
        Check(corners.All(c => c.Up.Y >= 0f && c.Flow.Length() is > .01f and < 6f), "at up to 6 m/s");
        if (world.Water is { } volumes)
        {
            var some = corners.Where((_, i) => i % 3 == 0).ToList();
            GD.Print($"STREAMS {some.Count(c => volumes.Contains(c.At + Vector3.Down * .2f)) * 100 / some.Count}% of it has a volume of water under it");
        }
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;

        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        if (!world.Sky.Mood.Indoors) Weather.Force(world.ZoneCode, Falling.Dry, 1);
        var camera = new Camera3D { Fov = 65, Far = 1500 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var views = new List<(string Name, double Hour, Vector3 From, Vector3 To)>();
        foreach (string view in OS.GetEnvironment("CAMP_CHECK_STREAMS_AT").Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            float[] n = view[(view.IndexOf(':') + 1)..].Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            views.Add((view[..view.IndexOf(':')], n[0], new(n[1], n[2], n[3]), new(n[4], n[5], n[6])));
        }
        if (views.Count == 0)
        {
            var steep = corners.Where(c => c.Up.Y > .7f).MinBy(c => c.Up.Y);
            var (at, way) = (steep.At, steep.Flow.Normalized());
            var side = way.Cross(Vector3.Up);
            foreach (var (time, hour) in new[] { ("day", 12.0), ("night", 0.0) })
            {
                views.Add(($"below-{time}", hour, at + way * 16f + Vector3.Up * 3f, at));
                views.Add(($"above-{time}", hour, at - way * 14f + Vector3.Up * 8f, at + way * 6f));
                views.Add(($"across-{time}", hour, at + side * 12f + Vector3.Up * 7f, at));
            }
        }
        _ = int.TryParse(OS.GetEnvironment("CAMP_CHECK_STREAMS_CLIP"), out int frames);
        string[] wanted = OS.GetEnvironment("CAMP_CHECK_VIEWS").Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (var (name, hour, from, to) in views)
        {
            if (wanted.Length > 0 && !wanted.Contains(name)) continue;
            GameClock.SkipTo(world.Sky.Mood.Hour ?? hour);
            camera.GlobalPosition = from;
            camera.LookAt(to);
            await capture($"streams-{world.ZoneCode}-{name}", 1);
            GD.Print($"STREAMS picture {name}: hour {hour}, from {from:F0} to {to:F0}");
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

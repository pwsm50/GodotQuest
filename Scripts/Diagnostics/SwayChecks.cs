using System.Runtime.InteropServices;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The wind and the trees in it. CAMP_CHECK_FEEL_ONLY=sway with --zone. With a display it compares the still picture with that
/// of the plain materials and takes others of calm air and storm. CAMP_CHECK_SWAY_CLIP=60 saves that many frames for a clip, 15 for
/// each second, CAMP_CHECK_SWAY_TIMING=1 measures the cost, and CAMP_CHECK_SWAY_STAND=x,y,z looks from there. docs/reference/wind.md
/// </summary>
internal static class SwayChecks
{
    /// <summary>CAMP_CHECK_ONLINE_ONLY=wind: two players of one server see the same gusts, each by the clock that the server told them.</summary>
    internal static void Online(WorldSession world, OnlineClient friend, Action<bool, string> Check)
    {
        var (mine, other) = (new List<(double, float)>(), new List<(double, float)>());
        double own = GameClock.Ahead;
        foreach (var (ahead, seen) in new[] { (own, mine), (friend.ClockAhead, other) })
        {
            GameClock.Ahead = ahead;
            for (int day = 0; day < 1000; day++) seen.Add((0, Wind.At(world.ZoneCode, GameClock.Exact + day * 97)));
            seen.Add((Wind.Clock, Wind.At(world.ZoneCode)));
        }
        GameClock.Ahead = own;
        double apart = Math.Abs(mine[^1].Item1 - other[^1].Item1);
        Check(Math.Min(apart, Wind.Round - apart) < .3, $"both players' gusts are {Math.Min(apart, Wind.Round - apart):F3} s apart");
        Check(mine.Zip(other).All(p => MathF.Abs(p.First.Item2 - p.Second.Item2) < .02f) && mine.Select(m => m.Item2).Distinct().Count() > 1, $"both have the same wind now and later, from {mine.Min(m => m.Item2):F2} to {mine.Max(m => m.Item2):F2}");
        int moving = world.Zone.GetChildren().OfType<MeshInstance3D>().Count(b => b.Mesh is ArrayMesh m && Enumerable.Range(0, m.GetSurfaceCount()).Any(i => SwayingTrees.Is(m.SurfaceGetMaterial(i))));
        Check(moving > 0, $"{moving} parts of the zone sway on a server");
    }

    /// <summary>Leaves that EverQuest gave a back of their own keep one sheet, and all others stay.</summary>
    private static void Twins(Action<bool, string> Check)
    {
        Vector3[] square = [new(0, 0, 0), new(2, .3f, 0), new(2, .3f, 2), new(0, 0, 2)];
        CampCheck.Shared.MeshSurfaceData Sheet(Vector3 at, bool turned, int first, float picture = 0f, float size = 1f)
        {
            // Another diagonal, too: EverQuest does not cut the two alike.
            int[] order = first == 0 ? [0, 1, 2, 0, 2, 3] : [1, 2, 3, 1, 3, 0];
            if (turned) Array.Reverse(order);
            return new()
            {
                MaterialId = 1, Indices = order, Sway = new float[8], Normals = new float[12],
                Positions = [.. square.SelectMany(p => new[] { p.X * size + at.X, p.Y * size + at.Y, p.Z * size + at.Z })],
                Uvs = [picture, 0, picture + 1, 0, picture + 1, 1, picture, 1],
            };
        }
        int Left(params CampCheck.Shared.MeshSurfaceData[] sheets)
        {
            var cells = sheets.Select(s => new List<CampCheck.Shared.MeshSurfaceData> { s }).ToArray();
            TwinLeaves.Drop(cells, id => id == 1);
            return cells.Sum(c => c.Sum(s => s.TriangleCount));
        }
        Vector3 gap = new(0, -.1f, 0), far = new(0, -.6f, 0);
        Check(Left(Sheet(default, false, 0), Sheet(default, true, 0)) == 2 && Left(Sheet(default, false, 0), Sheet(gap, true, 1)) == 2 && Left(Sheet(gap, false, 0), Sheet(default, true, 1)) == 2,
            "of two leaves back to back one is left, also when they are cut differently and lie apart");
        // A ridge of two slopes, each with its back underneath. Only halfway between front and back do the two meet.
        var slopes = new List<CampCheck.Shared.MeshSurfaceData>();
        foreach (float side in new[] { -1f, 1f })
            foreach (float layer in new[] { .1f, -.1f })
            {
                Vector3 way = new Vector3(side * .6f, .8f, 0) * layer, down = new Vector3(side * .8f, -.6f, 0) * 3;
                Vector3[] four = [way, way + Vector3.Back * 2, way + down + Vector3.Back * 2, way + down];
                int[] order = [0, 1, 2, 0, 2, 3];
                if (layer > 0 != ((four[1] - four[0]).Cross(four[2] - four[0]).Y > 0)) Array.Reverse(order);
                slopes.Add(new() { MaterialId = 1, Indices = order, Sway = new float[8], Normals = new float[12], Uvs = [0, 0, 1, 0, 1, 1, 0, 1], Positions = [.. four.SelectMany(p => new[] { p.X, p.Y, p.Z })] });
            }
        List<CampCheck.Shared.MeshSurfaceData>[] ridge = [slopes];
        TwinLeaves.Drop(ridge, _ => true);
        var edge = ridge[0].Select(s => MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan()).ToArray().MinBy(p => p.LengthSquared())).ToArray();
        Check(edge.Length == 2 && edge.All(p => p.Length() < .002f), $"the sheets that stay lie in the middle and still meet ({string.Join(" and ", edge)})");
        // The four wings of a pine. At the trunk the front of each touches the back of the next.
        var wings = new List<CampCheck.Shared.MeshSurfaceData>();
        for (int wing = 0; wing < 4; wing++)
            foreach (int side in new[] { -1, 1 })
            {
                var turn = new Basis(Vector3.Up, wing * MathF.PI / 2);
                Vector3[] four = [new(.12f, 5, side * .12f), new(3, 5, side * .12f), new(3, 0, side * .12f), new(.12f, 0, side * .12f)];
                int[] order = side > 0 ? [0, 1, 2, 0, 2, 3] : [2, 1, 0, 3, 2, 0];
                // As in the files: what stands in one place has the same numbers.
                wings.Add(new() { MaterialId = 1, Indices = order, Sway = new float[8], Normals = new float[12], Uvs = [0, 0, 1, 0, 1, 1, 0, 1], Positions = [.. four.Select(p => (turn * p).Snapped(.001f)).SelectMany(p => new[] { p.X, p.Y, p.Z })] });
            }
        List<CampCheck.Shared.MeshSurfaceData>[] pine = [wings];
        TwinLeaves.Drop(pine, _ => true);
        var inner = pine[0].SelectMany(s => MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan()).ToArray().Where(p => new Vector2(p.X, p.Z).Length() < 1)).ToArray();
        Check(pine[0].Count == 4 && inner.Length == 8 && inner.All(p => new Vector2(p.X, p.Z).Length() < .002f), $"the wings of a pine meet at its trunk ({pine[0].Count} left, {inner.Max(p => new Vector2(p.X, p.Z).Length()):0.000} m from it)");
        Check(Left(Sheet(default, false, 0)) == 2 && Left(Sheet(default, true, 0)) == 2 && Left(Sheet(default, false, 0), Sheet(gap, false, 0)) == 4 && Left(Sheet(default, false, 0), Sheet(far, true, 0)) == 4
            && Left(Sheet(default, false, 0), Sheet(gap, true, 0, .4f)) == 4 && Left(Sheet(default, false, 0, 0, .5f), Sheet(gap, true, 0)) == 4,
            "single leaves stay, and so do those that face the same way, lie farther apart, show something else or stick out");
        // A forest, with front and back mixed in the same surfaces, as many threads look at it at once.
        var forest = new List<CampCheck.Shared.MeshSurfaceData>[8];
        for (int c = 0; c < forest.Length; c++)
        {
            var sheets = Enumerable.Range(0, 2000).SelectMany(i => new[] { Sheet(new(i % 50 * 3, c, i / 50 * 3), i % 2 == 0, i % 2), Sheet(new(i % 50 * 3, c - .1f, i / 50 * 3), i % 2 == 1, 0) }).ToList();
            forest[c] = [new() { MaterialId = 1, Positions = [.. sheets.SelectMany(s => s.Positions)], Normals = [.. sheets.SelectMany(s => s.Normals)], Uvs = [.. sheets.SelectMany(s => s.Uvs)], Sway = [.. sheets.SelectMany(s => s.Sway)],
                Indices = [.. sheets.SelectMany((s, n) => s.Indices.Select(i => i + n * 4))] }];
        }
        int all = TwinLeaves.Drop(forest, id => id == 1);
        Check(all == 32000 && forest.Sum(c => c[0].TriangleCount) == 32000 && forest.All(c => c[0].VertexCount == c[0].Indices.Distinct().Count() && c[0].Uvs.Length == c[0].VertexCount * 2 && c[0].Sway.Length == c[0].VertexCount * 2), $"of 32,000 leaves with a back, {all} backs go");
        // As many as The Cabilis Reach has, in trees with 80 sheets each, a few of them pines with sheets 60 m long.
        var dice = new Random(5);
        var great = Enumerable.Range(0, 200).Select(_ => new List<CampCheck.Shared.MeshSurfaceData>()).ToArray();
        for (int tree = 0; tree < 6000; tree++)
        {
            Vector3 foot = new(dice.NextSingle() * 3000, 0, dice.NextSingle() * 5000);
            float big = tree % 20 == 0 ? 30f : 1f + dice.NextSingle() * 2f;
            var sheets = Enumerable.Range(0, 80).SelectMany(_ =>
            {
                var at = foot + new Vector3(dice.NextSingle() * 6, 4 + dice.NextSingle() * 10, dice.NextSingle() * 6);
                return new[] { Sheet(at, false, 0, 0, big), Sheet(at + new Vector3(0, -.05f, 0), true, 1, 0, big) };
            }).ToList();
            great[tree % 200].Add(new() { MaterialId = 1 + tree % 12, Positions = [.. sheets.SelectMany(s => s.Positions)], Normals = [.. sheets.SelectMany(s => s.Normals)], Uvs = [.. sheets.SelectMany(s => s.Uvs)],
                Sway = [.. sheets.SelectMany(s => s.Sway)], Indices = [.. sheets.SelectMany((s, n) => s.Indices.Select(i => i + n * 4))] });
        }
        long before = GC.GetTotalAllocatedBytes();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        all = TwinLeaves.Drop(great, _ => true);
        Check(all >= 959000 && clock.Elapsed.TotalSeconds < 10, $"of 1,920,000 leaves, {all} backs go in {clock.ElapsedMilliseconds} ms, {(GC.GetTotalAllocatedBytes() - before) >> 20} MB asked for");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"SWAY {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

        Check(Wind.Of(default) == Wind.Calm && Wind.Of(new(Falling.Rain, 3, 1f)) == 1f && Wind.Of(new(Falling.Rain, 3, .5f)) is > .5f and < .7f, "a storm blows harder than a dry day, and comes slowly");
        Check(ZoneMood.Zones.All(z => Wind.Way(z) is var (x, y) && MathF.Abs(x * x + y * y - 1f) < .001f), "every zone has a direction");
        Check(Wind.At("befallen") == 0f, "no wind in a dungeon");
        string[] trees = ["nekpine1", "jntree103", "islandpalm", "date102", "trunk9", "ppine400", "dstree311", "rcedar1", "jngrass101"], others = ["streetlamp", "kstump", "ftrunk", "palfungus302", "jnlog104", "palstlgts301", "gfoutpost01", "erplant3", "fpotplant301"];
        Check(trees.All(ZoneTrees.IsTree) && !others.Any(ZoneTrees.IsTree), "trees are known by their names: " + string.Join(", ", trees.Where(t => !ZoneTrees.IsTree(t)).Concat(others.Where(ZoneTrees.IsTree))));

        Twins(Check);
        string folder = ZoneCacheReader.ZoneDir(world.CacheRoot, world.ZoneCode);
        var forest = ZoneTrees.Read(folder, world.Meta);
        if (forest == null || forest.Trees.Length == 0) { Check(world.ZoneCode == "testzone", "no trees here"); return ok; }
        Check(File.Exists(Path.Combine(folder, "trees.bin")) && ZoneTrees.Read(folder, world.Meta) is { } again && again.Trees.SequenceEqual(forest.Trees), "what was found is kept");

        int moving = 0, still = 0, low = 0;
        float farthest = 0;
        var blocks = world.Zone.GetChildren().OfType<MeshInstance3D>().Where(b => b.Mesh is ArrayMesh).ToArray();
        // Where the corners of the zone are that move, to look up each tree in.
        var gives = new Dictionary<(int, int, int), float>();
        static (int, int, int) Key(Vector3 p) => (Mathf.RoundToInt(p.X * 10), Mathf.RoundToInt(p.Y * 10), Mathf.RoundToInt(p.Z * 10));
        foreach (var mesh in blocks.Select(b => (ArrayMesh)b.Mesh))
            for (int i = 0; i < mesh.GetSurfaceCount(); i++)
            {
                if (!SwayingTrees.Is(mesh.SurfaceGetMaterial(i))) continue;
                using var arrays = mesh.SurfaceGetArrays(i);
                var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var give = MemoryMarshal.Cast<byte, Half>(arrays[(int)Mesh.ArrayType.Custom0].AsByteArray()).ToArray();
                for (int v = 0; v < points.Length; v++)
                {
                    float far = (float)give[v * 2] + (float)give[v * 2 + 1];
                    if (far > 0) moving++; else still++;
                    farthest = Math.Max(farthest, far);
                    gives[Key(points[v])] = Math.Max(far, gives.GetValueOrDefault(Key(points[v])));
                }
            }
        Check(moving > 0 && farthest < 3f, $"{moving:N0} corners move, {still:N0} beside them stay, the farthest by {farthest:F2} m in a storm");
        int whole = 0, partly = 0, none = 0;
        var torn = new List<string>();
        foreach (var tree in forest.Trees)
        {
            int there = 0, moves = 0;
            var model = forest.Models[tree.Model];
            float top = model.Top * tree.Placed.Basis.Column1.Length();
            foreach (var corner in model.Corners)
            {
                var p = tree.Placed * corner;
                if (p.Y - tree.Placed.Origin.Y < top * .3f || !gives.TryGetValue(Key(p), out float far)) continue;
                there++;
                if (far > 0) moves++;
                if (p.Y - tree.Placed.Origin.Y < 2f && top > 8f && far > .1f) low++;
            }
            if (there == 0 || moves == 0) none++; else if (moves == there) whole++; else { partly++; if (torn.Count < 5) torn.Add($"{model.Name} at {tree.Placed.Origin} {moves}/{there}"); }
        }
        Check(partly <= forest.Trees.Length / 200, $"{whole:N0} trees move as a whole, {partly} in part, {none} not at all {string.Join("; ", torn)}");
        Check(low == 0, "a tall tree does not move where people touch it");
        GD.Print("SWAY models: " + string.Join(", ", forest.Trees.GroupBy(t => t.Model).OrderByDescending(g => g.Count()).Take(12).Select(g => $"{forest.Models[g.Key].Name} x{g.Count()} {forest.Models[g.Key].Top * g.First().Placed.Basis.Column1.Length():F0} m")));
        if (capture == null) return ok;

        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        Weather.Force(world.ZoneCode, Falling.Dry, 1);
        GameClock.SkipTo(11);
        var camera = new Camera3D { Fov = 68, Far = 1400 };
        game.AddChild(camera);
        camera.MakeCurrent();
        // Beside a tree of the most common tall kind, near the player.
        var here = world.Player.GlobalPosition;
        var tall = forest.Trees.Where(t => forest.Models[t.Model].Top * t.Placed.Basis.Column1.Length() > 8f).ToArray();
        if (tall.Length == 0) tall = forest.Trees;
        var shown = tall.MinBy(t => MathF.Abs(t.Placed.Origin.DistanceTo(here) - 25f));
        float high = forest.Models[shown.Model].Top * shown.Placed.Basis.Column1.Length();
        var foot = shown.Placed.Origin;
        var away = ((here - foot) with { Y = 0 }).Normalized();
        camera.GlobalPosition = foot + away * high * 1.1f + Vector3.Up * Math.Max(1.8f, high * .3f);
        camera.LookAt(foot + Vector3.Up * high * .5f);
        if (OS.GetEnvironment("CAMP_CHECK_SWAY_STAND") is { Length: > 0 } stand)
        {
            float[] at = stand.Split(',').Select(n => float.Parse(n, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            camera.GlobalPosition = new Vector3(at[0], at[1], at[2]);
            camera.LookAt(at.Length > 5 ? new Vector3(at[3], at[4], at[5]) : foot + Vector3.Up * high * .5f);
        }
        GD.Print($"SWAY looks from {camera.GlobalPosition} at {forest.Models[shown.Model].Name}, {high:F0} m");

        async Task<Image> Picture()
        {
            for (int i = 0; i < 3; i++) await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            return game.GetViewport().GetTexture().GetImage();
        }
        static float Differs(Image a, Image b)
        {
            byte[] one = a.GetData(), two = b.GetData();
            long sum = 0;
            for (int i = 0; i < one.Length; i++) sum += Math.Abs(one[i] - two[i]);
            return sum / (float)one.Length;
        }
        System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath("res://BenchmarkResults/visual"));
        if (OS.GetEnvironment("CAMP_CHECK_SWAY_CLIP") == "")
        {
            SwayingTrees.ForTest = (0f, 100);
            await Wait(1);
            // The plain material turns the light around on the back of a leaf, so it only looks alike where EverQuest's own backs were kept.
            bool twice = OS.GetEnvironment("CAMP_CHECK_LEAVES") == "twice";
            bool Compared(Material? m) => twice || (SwayingTrees.PlainForTest(m) as BaseMaterial3D)?.Transparency == BaseMaterial3D.TransparencyEnum.Disabled;
            // Clouds and creatures move on, so each picture is compared with the one just before it, after the same work.
            async Task<Image> With(bool plain)
            {
                foreach (var block in blocks)
                    for (int i = 0; i < block.Mesh.GetSurfaceCount(); i++) block.SetSurfaceOverrideMaterial(i, plain && Compared(block.Mesh.SurfaceGetMaterial(i)) ? SwayingTrees.PlainForTest(block.Mesh.SurfaceGetMaterial(i)) : null);
                return await Picture();
            }
            (await With(true)).Dispose();
            using var first = await With(false);
            using var calm = await With(false);
            using var before = await With(true);
            using var after = await With(false);
            float usual = Differs(first, calm), look = (Differs(calm, before) + Differs(before, after)) / 2;
            Check(look <= usual * 1.5f + .1f, $"without wind the trees look as they did ({look:F3}, two pictures of the same differ by {usual:F3})");
            before.SavePng(ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/sway-plain.png"));
            await capture("sway-still", .1);
            SwayingTrees.ForTest = (Wind.Calm, 100);
            using var breeze = await Picture();
            await capture("sway-calm", .1);
            SwayingTrees.ForTest = (1f, 100);
            using var storm = await Picture();
            await capture("sway-storm", .1);
            float light = Differs(calm, breeze), heavy = Differs(calm, storm);
            Check(light > usual + .05f && heavy > light, $"a breeze changes the picture by {light:F2}, a storm by {heavy:F2}");
            var effects = WorldEffects.Now;
            WorldEffects.Use(effects with { StillTrees = true });
            await Wait(.5);
            using var off = await Picture();
            SwayingTrees.ForTest = (0f, 100);
            using var windless = await Picture();
            WorldEffects.Use(effects);
            Check(Differs(off, windless) <= usual * 1.5f + .1f, "the setting stops them");
        }
        else if (int.TryParse(OS.GetEnvironment("CAMP_CHECK_SWAY_CLIP"), out int frames))
        {
            float strength = float.TryParse(OS.GetEnvironment("CAMP_CHECK_SWAY_WIND"), System.Globalization.CultureInfo.InvariantCulture, out float s) ? s : Wind.Calm;
            string clip = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip");
            System.IO.Directory.CreateDirectory(clip);
            for (int i = 0; i < frames; i++)
            {
                SwayingTrees.ForTest = (strength, 100 + i / 15.0);
                using var image = await Picture();
                image.SaveJpg(Path.Combine(clip, $"{i:D3}.jpg"), .9f);
            }
        }
        SwayingTrees.ForTest = null;
        if (OS.GetEnvironment("CAMP_CHECK_SWAY_TIMING") != "1") return ok;

        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var times = new[] { new List<double>(), new List<double>() };
        for (int turn = 0; turn < 8; turn++)
        {
            foreach (var block in blocks)
                for (int i = 0; i < block.Mesh.GetSurfaceCount(); i++) block.SetSurfaceOverrideMaterial(i, turn % 2 == 0 ? null : SwayingTrees.PlainForTest(block.Mesh.SurfaceGetMaterial(i)));
            for (int i = 0; i < 60; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 20) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
        }
        foreach (var list in times) list.Sort();
        GD.Print($"SWAY frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms swaying, {times[1][times[1].Count / 2]:F2} ms with plain materials, at {game.GetViewport().GetVisibleRect().Size}");
        return ok;
    }
}

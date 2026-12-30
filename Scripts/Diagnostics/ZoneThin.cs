using System.Diagnostics;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>What Godot's own simpler versions of a zone's blocks would save, by the error in meters that they allow: CAMP_CHECK_FEEL_ONLY=thin.</summary>
internal static class ZoneThin
{
    internal static void Measure(WorldSession world, Action<bool, string> check)
    {
        float[] errors = [.05f, .1f, .25f, .5f, 1f, 2f];
        var left = new Dictionary<string, long[]>();
        var clock = Stopwatch.StartNew();
        var parts = world.Zone!.GetChildren().OfType<MeshInstance3D>().Where(b => b.Name.ToString().EndsWith("solid") && b.Mesh is ArrayMesh).SelectMany(b => Enumerable.Range(0, b.Mesh.GetSurfaceCount()).Select(i =>
        {
            var arrays = b.Mesh.SurfaceGetArrays(i);
            var look = b.Mesh.SurfaceGetMaterial(i);
            string kind = SwayingTrees.Is(look) ? (look is ShaderMaterial { Shader.ResourcePath: var path } ? path.GetFile() : "tree") : look is BaseMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.Disabled } ? "solid" : "other";
            return (Kind: kind, Points: arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array(), Normals: arrays[(int)Mesh.ArrayType.Normal], Uvs: arrays[(int)Mesh.ArrayType.TexUV], Corners: arrays[(int)Mesh.ArrayType.Index].AsInt32Array());
        })).ToArray();
        GD.Print($"THIN {world.ZoneCode}: {parts.Length} surfaces read in {clock.Elapsed.TotalSeconds:0.0} s");
        clock.Restart();
        var results = new (string Kind, long[] Left, int Groups, float Size)[parts.Length];
        Parallel.For(0, parts.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, System.Environment.ProcessorCount / 2) }, p =>
        {
            var part = parts[p];
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            (arrays[(int)Mesh.ArrayType.Vertex], arrays[(int)Mesh.ArrayType.Normal], arrays[(int)Mesh.ArrayType.TexUV], arrays[(int)Mesh.ArrayType.Index]) = (part.Points, part.Normals, part.Uvs, part.Corners);
            using var thin = new ImporterMesh();
            thin.AddSurface(Mesh.PrimitiveType.Triangles, arrays);
            thin.GenerateLods(60f, 25f, []);
            var lods = Enumerable.Range(0, thin.GetSurfaceLodCount(0)).Select(l => (Error: thin.GetSurfaceLodSize(0, l), Triangles: thin.GetSurfaceLodIndices(0, l).Length / 3)).ToArray();
            var after = errors.Select(e => (long)lods.Where(l => l.Error <= e).Select(l => l.Triangles).Append(part.Corners.Length / 3).Min()).Prepend(part.Corners.Length / 3).ToArray();
            // How many loose pieces it has.
            var root = Enumerable.Range(0, part.Points.Length).ToArray();
            int Find(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; }
            var same = new Dictionary<Vector3, int>();
            for (int i = 0; i < root.Length; i++) if (!same.TryAdd(part.Points[i], i)) root[Find(i)] = Find(same[part.Points[i]]);
            for (int i = 0; i + 2 < part.Corners.Length; i += 3) { root[Find(part.Corners[i])] = Find(part.Corners[i + 1]); root[Find(part.Corners[i + 1])] = Find(part.Corners[i + 2]); }
            var boxes = new Dictionary<int, Aabb>();
            foreach (int i in part.Corners.Distinct()) { int at = Find(i); boxes[at] = boxes.TryGetValue(at, out var box) ? box.Expand(part.Points[i]) : new Aabb(part.Points[i], Vector3.Zero); }
            results[p] = (part.Kind, after, boxes.Count, boxes.Values.Sum(b => b.Size.Length()));
        });
        GD.Print($"THIN made in {clock.Elapsed.TotalSeconds:0.0} s on {Math.Max(1, System.Environment.ProcessorCount / 2)} threads");
        foreach (var kind in results.GroupBy(r => r.Kind).Append(results.GroupBy(_ => "all").First()))
        {
            int groups = kind.Sum(k => k.Groups);
            GD.Print($"THIN {kind.Key,-24} {kind.Sum(k => k.Left[0]),9} triangles in {groups} loose pieces of {kind.Sum(k => k.Size) / Math.Max(1, groups):0.0} m; left with an error of " + string.Join(", ", errors.Select((e, i) => $"{e:0.##} m {kind.Sum(k => k.Left[i + 1])}")));
        }
        check(parts.Length > 0, "measured");
    }
}

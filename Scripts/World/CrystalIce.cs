using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Turns painted crystals, icicles and blocks of ice into dense ice. Unlike the clear blocks of <see cref="IceBlocks"/> nothing shows through
/// them, so they stay solid scenery: thousands of them are drawn at once, they throw shadows, and hot air, water and glass in front
/// of them still show them. The shader looks into the ice. For that every corner knows how thick the crystal is there, and how far
/// it is from the edges of its triangle. docs/reference/crystal-ice.md
/// </summary>
internal static partial class CrystalIce
{
    // Crystals and statues of velium, the columns between Iceclad and the Eastern Wastes, icicles, and the blocks in Dreadlands.
    // Everfrost's boulders are painted like its snow and stay snow.
    [GeneratedRegex(@"^(d|t\d+)_(veliumshine01|iced3|veliumicicle|veliumicycle|efsnow)$")]
    private static partial Regex Names();

    /// <summary>Walls painted as blue ice: the caves in Dreadlands. They have no edges to show.</summary>
    [GeneratedRegex(@"^(d|t\d+)_iced$")]
    private static partial Regex WallNames();

    /// <summary>Numbers for each corner: the way to each edge of its triangle, and how thick the crystal is below it.</summary>
    internal const int Each = 4;
    internal const Mesh.ArrayFormat Format = (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgbaHalf << (int)Mesh.ArrayFormat.FormatCustom0Shift);

    /// <summary>An edge where the crystal goes on flat, or where it ends in a wall, is none to see.</summary>
    private const float NoEdge = 50f;
    private const float Thickest = 12f;
    /// <summary>What hangs together over more than this is ground, a wall or a lake, so its picture stays.</summary>
    private const float Widest = 80f;

    private static readonly ConditionalWeakTable<StandardMaterial3D, ShaderMaterial> Made = new();
    private static readonly ConditionalWeakTable<StandardMaterial3D, object> Wide = new();
    /// <summary>Frozen lakes: where the snow around them lies, and which part of the zone that picture covers.</summary>
    private static readonly ConditionalWeakTable<StandardMaterial3D, Shore> Lakes = new();
    private sealed record Shore(Texture2D Snow, Vector4 Field);

    internal static bool IsCrystal(string? material) => material != null && Names().IsMatch(material.Trim().ToLowerInvariant());

    internal static bool IsWall(string? material) => material != null && WallNames().IsMatch(material.Trim().ToLowerInvariant());

    /// <summary>How coarse the clouds, cracks and rime are. A block as large as a house has the same ice as a crystal, seen from nearer.</summary>
    private static float Size(string material, float widest) => material.ToLowerInvariant() switch
    {
        var m when m.EndsWith("efsnow", StringComparison.Ordinal) => 3.5f,
        var m when m.EndsWith("_iced", StringComparison.Ordinal) => 3f,
        var m when m.EndsWith("iced3", StringComparison.Ordinal) => 2f,
        // In the Western Wastes crystals stand as large as hills.
        _ => widest > 25f ? 2.5f : 1f,
    };

    internal static bool Is(Material? material) => material is ShaderMaterial { Shader: { } shader } && shader.ResourcePath.EndsWith("/crystal_ice.gdshader", StringComparison.Ordinal);

    internal static ShaderMaterial Material(StandardMaterial3D painted) => Made.GetValue(painted, from =>
    {
        var made = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/crystal_ice.gdshader") };
        made.SetShaderParameter("inside_tex", IceNoise.Inside);
        made.SetShaderParameter("skin_tex", IceNoise.Skin);
        made.ResourceName = from.ResourceName;
        made.SetShaderParameter("size", Size(from.ResourceName, Wide.TryGetValue(from, out var wide) ? (float)wide : 0f));
        if (!Lakes.TryGetValue(from, out var shore)) return made;
        made.SetShaderParameter("lake", true);
        made.SetShaderParameter("shore_tex", shore.Snow);
        made.SetShaderParameter("shore_field", shore.Field);
        return made;
    });

    internal static bool IsLake(Material? material) => material is ShaderMaterial ice && Is(ice) && ice.GetShaderParameter("lake").AsBool();

    internal static StandardMaterial3D? PaintedForTest(ShaderMaterial ice) => Made.FirstOrDefault(m => m.Value == ice).Key;

    internal static byte[] Pack(float[] ice)
    {
        var half = new Half[ice.Length];
        for (int i = 0; i < half.Length; i++) half[i] = (Half)ice[i];
        return MemoryMarshal.AsBytes(half.AsSpan()).ToArray();
    }

    private readonly record struct Side(Vector3 A, Vector3 B, Vector3 C, Vector3 Out, int Cell, int Surface, int First)
    {
        internal Vector3 this[int corner] => corner switch { 0 => A, 1 => B, _ => C };
    }

    /// <summary>Measures every crystal of a zone. Their surfaces get corners of their own for each triangle, and lie flat.</summary>
    /// <returns>How many crystals there are.</returns>
    internal static int Measure(List<MeshSurfaceData>[] cells, List<Material> materials)
    {
        FreezeWalls(cells, materials);
        var mine = materials.Select(m => m is StandardMaterial3D && IsCrystal(m.ResourceName)).ToArray();
        for (int m = 0; m < mine.Length; m++)
        {
            if (!mine[m]) continue;
            float widest = WidestPiece(cells, m);
            mine[m] = widest is > 0f and <= Widest;
            Wide.AddOrUpdate((StandardMaterial3D)materials[m], widest);
        }
        if (!mine.Contains(true)) return 0;
        var sides = new List<Side>();
        for (int c = 0; c < cells.Length; c++)
            for (int n = 0; n < cells[c].Count; n++)
            {
                var s = cells[c][n];
                if (s.MaterialId < 0 || s.MaterialId >= mine.Length || !mine[s.MaterialId]) continue;
                int count = s.Indices.Length / 3 * 3;
                cells[c][n] = s = new MeshSurfaceData
                {
                    MaterialId = s.MaterialId, Indices = Enumerable.Range(0, count).ToArray(), Ice = new float[count * Each], Normals = new float[count * 3],
                    Positions = Corners(s.Positions, s.Indices, count, 3), Uvs = Corners(s.Uvs, s.Indices, count, 2),
                };
                for (int i = 0; i < count; i += 3)
                {
                    var (a, b, d) = (FireVolumes.At(s, i), FireVolumes.At(s, i + 1), FireVolumes.At(s, i + 2));
                    var way = (b - a).Cross(d - a);
                    way = way.LengthSquared() > 1e-12f ? way.Normalized() : Vector3.Up;
                    for (int k = 0; k < 3; k++) (s.Normals[(i + k) * 3], s.Normals[(i + k) * 3 + 1], s.Normals[(i + k) * 3 + 2]) = (way.X, way.Y, way.Z);
                    sides.Add(new Side(a, b, d, way, c, n, i));
                }
            }

        var crystals = Pieces(sides, s => [s.A, s.B, s.C]);
        Parallel.ForEach(crystals, crystal =>
        {
            var edges = new Dictionary<(Vector3I, Vector3I), List<Vector3>>();
            foreach (var side in crystal)
                for (int k = 0; k < 3; k++)
                {
                    var key = Edge(side[(k + 1) % 3], side[(k + 2) % 3]);
                    if (!edges.TryGetValue(key, out var outs)) edges[key] = outs = [];
                    outs.Add(side.Out);
                }
            foreach (var side in crystal)
            {
                float[] into = cells[side.Cell][side.Surface].Ice;
                var middle = (side.A + side.B + side.C) / 3f;
                float area = (side.B - side.A).Cross(side.C - side.A).Length();
                for (int k = 0; k < 3; k++)
                {
                    int at = (side.First + k) * Each;
                    // Within a triangle the way to an edge grows evenly, from nothing at its two corners to the height at the third.
                    for (int e = 0; e < 3; e++)
                    {
                        Vector3 from = side[(e + 1) % 3], to = side[(e + 2) % 3];
                        // A sheet painted on both sides lies on itself.
                        bool sharp = edges[Edge(from, to)].Any(o => o.Dot(side.Out) is < .97f and > -.99f);
                        into[at + e] = !sharp ? NoEdge : e == k ? area / MathF.Max(from.DistanceTo(to), 1e-4f) : 0f;
                    }
                    into[at + 3] = Thickness(crystal, side[k].Lerp(middle, .2f), -side.Out);
                }
            }
        });
        return crystals.Length;
    }

    /// <summary>Triangles that share a corner are one crystal.</summary>
    private static T[][] Pieces<T>(List<T> triangles, Func<T, Vector3[]> corners)
    {
        var parent = Enumerable.Range(0, triangles.Count).ToArray();
        int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        var known = new Dictionary<Vector3I, int>();
        for (int i = 0; i < triangles.Count; i++)
            foreach (var corner in corners(triangles[i]))
                if (!known.TryAdd(Spot(corner), i)) parent[Root(i)] = Root(known[Spot(corner)]);
        return Enumerable.Range(0, triangles.Count).GroupBy(Root).Select(g => g.Select(i => triangles[i]).ToArray()).ToArray();
    }

    /// <summary>Walls keep their corners and their round light. Pieces that lie flat are frozen lakes and get a material of their own.</summary>
    private static void FreezeWalls(List<MeshSurfaceData>[] cells, List<Material> materials)
    {
        for (int m = 0, count = materials.Count; m < count; m++)
        {
            if (materials[m] is not StandardMaterial3D || !IsWall(materials[m].ResourceName)) continue;
            var all = new List<(MeshSurfaceData Surface, int First, Vector3[] At)>();
            foreach (var s in cells.SelectMany(c => c).Where(s => s.MaterialId == m))
                for (int i = 0; i + 2 < s.Indices.Length; i += 3) all.Add((s, i, [FireVolumes.At(s, s.Indices[i]), FireVolumes.At(s, s.Indices[i + 1]), FireVolumes.At(s, s.Indices[i + 2])]));
            var lakes = new Dictionary<MeshSurfaceData, HashSet<int>>();
            if (materials[m].ResourceName.EndsWith("_iced", StringComparison.OrdinalIgnoreCase))
                foreach (var piece in Pieces(all, t => t.At))
                {
                    float area = 0, flat = 0;
                    foreach (var (_, _, at) in piece)
                    {
                        var way = (at[1] - at[0]).Cross(at[2] - at[0]);
                        area += way.Length();
                        if (MathF.Abs(way.Y) > .8f * way.Length()) flat += way.Length();
                    }
                    if (flat < area * .6f) continue;
                    foreach (var (surface, first, _) in piece)
                    {
                        if (!lakes.TryGetValue(surface, out var some)) lakes[surface] = some = [];
                        some.Add(first);
                    }
                }
            // Surfaces of one material are joined later, so the lakes need one of their own.
            if (lakes.Count > 0)
            {
                var own = (StandardMaterial3D)materials[m].Duplicate();
                if (ShoreOf(cells, materials, lakes) is { } shore) Lakes.AddOrUpdate(own, shore);
                materials.Add(own);
            }
            static float[] Deep(MeshSurfaceData s) => [.. Enumerable.Range(0, s.VertexCount * Each).Select(i => i % Each == 3 ? Thickest : NoEdge)];
            foreach (var surfaces in cells)
                for (int n = surfaces.Count - 1; n >= 0; n--)
                {
                    var s = surfaces[n];
                    if (s.MaterialId != m) continue;
                    var lake = lakes.GetValueOrDefault(s) ?? [];
                    int[] Some(bool flat) => [.. Enumerable.Range(0, s.Indices.Length / 3).Where(t => lake.Contains(t * 3) == flat).SelectMany(t => s.Indices[(t * 3)..(t * 3 + 3)])];
                    if (lake.Count > 0) surfaces.Add(new MeshSurfaceData { MaterialId = materials.Count - 1, Indices = Some(true), Positions = s.Positions, Normals = s.Normals, Uvs = s.Uvs, Ice = Deep(s) });
                    var ice = Some(false);
                    if (ice.Length == 0) { surfaces.RemoveAt(n); continue; }
                    surfaces[n] = new MeshSurfaceData
                    {
                        MaterialId = m, Indices = ice, Positions = s.Positions, Normals = s.Normals, Uvs = s.Uvs,
                        Ice = Deep(s),
                    };
                }
        }
    }

    /// <summary>A map of the ground that rises out of the ice, soft at its rim, so that snow can drift onto a lake from there.</summary>
    private static Shore? ShoreOf(List<MeshSurfaceData>[] cells, List<Material> materials, Dictionary<MeshSurfaceData, HashSet<int>> lakes)
    {
        Rect2? found = null;
        foreach (var (s, firsts) in lakes)
            foreach (int first in firsts)
                for (int k = 0; k < 3; k++)
                {
                    var at = FireVolumes.At(s, s.Indices[first + k]);
                    var spot = new Vector2(at.X, at.Z);
                    found = found?.Expand(spot) ?? new Rect2(spot, Vector2.Zero);
                }
        if (found is not { } field || field.Size.X <= 0f || field.Size.Y <= 0f) return null;
        float cell = MathF.Max(1.2f, MathF.Max(field.Size.X, field.Size.Y) / 1024f);
        int wide = Math.Max(1, Mathf.CeilToInt(field.Size.X / cell)), deep = Math.Max(1, Mathf.CeilToInt(field.Size.Y / cell));
        field.Size = new Vector2(wide, deep) * cell;
        float[] ice = new float[wide * deep], ground = new float[wide * deep];
        Array.Fill(ice, float.MinValue);
        Array.Fill(ground, float.MinValue);
        void Lay(float[] tops, MeshSurfaceData s, int first)
        {
            Vector3 a = FireVolumes.At(s, s.Indices[first]), b = FireVolumes.At(s, s.Indices[first + 1]), c = FireVolumes.At(s, s.Indices[first + 2]);
            Vector2 Spot(Vector3 p) => new((p.X - field.Position.X) / cell, (p.Z - field.Position.Y) / cell);
            Vector2 p = Spot(a), q = Spot(b), r = Spot(c);
            float area = (q - p).Cross(r - p);
            if (MathF.Abs(area) < 1e-6f) return;
            for (int z = Math.Max(0, (int)MathF.Min(p.Y, MathF.Min(q.Y, r.Y))); z <= Math.Min(deep - 1, (int)MathF.Max(p.Y, MathF.Max(q.Y, r.Y))); z++)
                for (int x = Math.Max(0, (int)MathF.Min(p.X, MathF.Min(q.X, r.X))); x <= Math.Min(wide - 1, (int)MathF.Max(p.X, MathF.Max(q.X, r.X))); x++)
                {
                    var at = new Vector2(x + .5f, z + .5f);
                    float u = (q - at).Cross(r - at) / area, v = (r - at).Cross(p - at) / area, w = 1f - u - v;
                    if (u < 0f || v < 0f || w < 0f) continue;
                    ref float top = ref tops[z * wide + x];
                    top = MathF.Max(top, u * a.Y + v * b.Y + w * c.Y);
                }
        }
        foreach (var (s, firsts) in lakes)
            foreach (int first in firsts) Lay(ice, s, first);
        foreach (var s in cells.SelectMany(c => c))
        {
            if (s.MaterialId < 0 || s.MaterialId >= materials.Count || materials[s.MaterialId] is not StandardMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.Disabled }) continue;
            for (int i = 0; i + 2 < s.Indices.Length; i += 3) Lay(ground, s, i);
        }
        var snow = new float[wide * deep];
        for (int i = 0; i < snow.Length; i++) snow[i] = ground[i] > ice[i] ? 1f : 0f;
        // Twice the middle of five in both directions: half at the rim, nothing some 5 m out on the ice.
        for (int pass = 0; pass < 4; pass++)
        {
            var next = new float[snow.Length];
            int step = pass % 2 == 0 ? 1 : wide;
            for (int z = 0; z < deep; z++)
                for (int x = 0; x < wide; x++)
                {
                    int here = z * wide + x, along = pass % 2 == 0 ? x : z, last = (pass % 2 == 0 ? wide : deep) - 1;
                    for (int k = -2; k <= 2; k++) next[here] += snow[here + (Math.Clamp(along + k, 0, last) - along) * step] / 5f;
                }
            snow = next;
        }
        var picture = Image.CreateFromData(wide, deep, false, Image.Format.R8, [.. snow.Select(v => (byte)Math.Clamp(v * 255f + .5f, 0f, 255f))]);
        return new Shore(EngineWork.Texture(picture), new Vector4(field.Position.X, field.Position.Y, field.Size.X, field.Size.Y));
    }

    private static float WidestPiece(List<MeshSurfaceData>[] cells, int material)
    {
        var all = new List<Vector3[]>();
        foreach (var s in cells.SelectMany(c => c).Where(s => s.MaterialId == material))
            for (int i = 0; i + 2 < s.Indices.Length; i += 3) all.Add([FireVolumes.At(s, s.Indices[i]), FireVolumes.At(s, s.Indices[i + 1]), FireVolumes.At(s, s.Indices[i + 2])]);
        return Pieces(all, t => t).Select(p => p.SelectMany(t => t).Aggregate(new Aabb(p[0][0], Vector3.Zero), (box, at) => box.Expand(at)).Size).Select(size => MathF.Max(size.X, size.Z)).DefaultIfEmpty(0f).Max();
    }

    /// <summary>How far it is through the crystal. Some are open where they stand in a wall, so there it is a guess from their size.</summary>
    private static float Thickness(Side[] crystal, Vector3 from, Vector3 way)
    {
        float nearest = Thickest;
        foreach (var side in crystal)
        {
            float slant = side.Out.Dot(way);
            if (slant < .02f) continue;
            float t = side.Out.Dot(side.A - from) / slant;
            if (t < .005f || t >= nearest) continue;
            var p = from + way * t;
            if ((side.B - side.A).Cross(p - side.A).Dot(side.Out) >= 0 && (side.C - side.B).Cross(p - side.B).Dot(side.Out) >= 0 && (side.A - side.C).Cross(p - side.C).Dot(side.Out) >= 0) nearest = t;
        }
        return nearest;
    }

    private static Vector3I Spot(Vector3 at) => (Vector3I)(at * 50f).Round();

    private static (Vector3I, Vector3I) Edge(Vector3 a, Vector3 b)
    {
        var (p, q) = (Spot(a), Spot(b));
        return p < q ? (p, q) : (q, p);
    }

    private static float[] Corners(float[] all, int[] indices, int count, int each)
    {
        var some = new float[count * each];
        for (int i = 0; i < count; i++) Array.Copy(all, indices[i] * each, some, i * each, each);
        return some;
    }
}

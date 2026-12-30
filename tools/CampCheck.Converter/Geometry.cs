using System.Numerics;
using CampCheck.Shared;

namespace CampCheck.Converter;

internal struct Vertex
{
    public Vector3 P;
    public Vector3 N;
    public Vector2 UV;

    public Vertex(Vector3 p, Vector3 n, Vector2 uv) { P = p; N = n; UV = uv; }
}

internal sealed class SourceMaterial
{
    public string Name { get; set; } = "";
    public string? TextureFullPath { get; set; }
    public byte[]? EmbeddedImageBytes { get; set; }
    public string AlphaMode { get; set; } = "OPAQUE";
    public bool DoubleSided { get; set; }
    public float[] BaseColorFactor { get; set; } = { 1f, 1f, 1f, 1f };
}

internal sealed class RawPrimitive
{
    public int MaterialIndex { get; set; } = -1;
    /// <summary>The node of the zone it belongs to, the name of its model, and where that stands.</summary>
    public int Node { get; set; } = -1;
    public string? Model { get; set; }
    public Vector3 Place { get; set; }
    public float[] Positions { get; set; } = Array.Empty<float>();
    public float[] Normals { get; set; } = Array.Empty<float>();
    public float[] Uvs { get; set; } = Array.Empty<float>();
    public int[] Indices { get; set; } = Array.Empty<int>();
}

internal sealed class GltfBounds
{
    public bool HasGeometry { get; set; }
    public float MinX { get; set; } = float.MaxValue;
    public float MinY { get; set; } = float.MaxValue;
    public float MinZ { get; set; } = float.MaxValue;
    public float MaxX { get; set; } = float.MinValue;
    public float MaxY { get; set; } = float.MinValue;
    public float MaxZ { get; set; } = float.MinValue;
}

internal sealed class GltfContent
{
    public List<RawPrimitive> Primitives { get; } = new();
    /// <summary>Objects that were placed too often. They are left out of the zone.</summary>
    public List<RawPrimitive> Doubled { get; } = new();
    public int DoubledObjects { get; set; }
    /// <summary>Where the objects stand that are left out, in the units of the glTF.</summary>
    public List<(string Model, Vector3 Place)> LeftOut { get; } = new();
    public List<SourceMaterial> Materials { get; } = new();
    public GltfBounds Bounds { get; } = new();
    public List<string> Warnings { get; } = new();
}

/// <summary>Growable triangle surface keyed by material. Vertex attributes are stored as XYZ / XYZ / UV floats.</summary>
internal sealed class SurfaceBuilder
{
    public int MaterialId { get; }
    public List<float> Positions { get; } = new();
    public List<float> Normals { get; } = new();
    public List<float> Uvs { get; } = new();
    public List<int> Indices { get; } = new();

    public SurfaceBuilder(int materialId) { MaterialId = materialId; }

    public int VertexCount => Positions.Count / 3;
    public int TriangleCount => Indices.Count / 3;

    public void AddTriangle(in Vertex a, in Vertex b, in Vertex c)
    {
        int first = VertexCount;
        AddVertex(a);
        AddVertex(b);
        AddVertex(c);
        Indices.Add(first);
        Indices.Add(first + 1);
        Indices.Add(first + 2);
    }

    private void AddVertex(in Vertex v)
    {
        Positions.Add(v.P.X);
        Positions.Add(v.P.Y);
        Positions.Add(v.P.Z);
        Normals.Add(v.N.X);
        Normals.Add(v.N.Y);
        Normals.Add(v.N.Z);
        Uvs.Add(v.UV.X);
        Uvs.Add(v.UV.Y);
    }

    public MeshSurfaceData ToData()
    {
        return new MeshSurfaceData
        {
            MaterialId = MaterialId,
            Positions = Positions.ToArray(),
            Normals = Normals.ToArray(),
            Uvs = Uvs.ToArray(),
            Indices = Indices.ToArray(),
        };
    }
}

internal static class GeometryUtil
{
    /// <summary>Clips a triangle to an axis-aligned XZ rectangle, interpolating all vertex attributes.</summary>
    public static void AddClippedTriangle(SurfaceBuilder target, Vertex a, Vertex b, Vertex c,
        float minX, float maxX, float minZ, float maxZ)
    {
        List<Vertex> poly = new(4) { a, b, c };
        poly = ClipPlane(poly, 0, minX, true);
        if (poly.Count < 3) return;
        poly = ClipPlane(poly, 0, maxX, false);
        if (poly.Count < 3) return;
        poly = ClipPlane(poly, 2, minZ, true);
        if (poly.Count < 3) return;
        poly = ClipPlane(poly, 2, maxZ, false);
        if (poly.Count < 3) return;
        for (int i = 1; i + 1 < poly.Count; i++)
            target.AddTriangle(poly[0], poly[i], poly[i + 1]);
    }

    private static List<Vertex> ClipPlane(List<Vertex> input, int axis, float bound, bool keepGreater)
    {
        var output = new List<Vertex>(input.Count + 1);
        if (input.Count == 0) return output;
        Vertex prev = input[^1];
        float prevD = Distance(prev, axis, bound, keepGreater);
        bool prevInside = prevD >= 0f;
        for (int i = 0; i < input.Count; i++)
        {
            Vertex cur = input[i];
            float curD = Distance(cur, axis, bound, keepGreater);
            bool curInside = curD >= 0f;
            if (curInside != prevInside)
            {
                float denom = prevD - curD;
                float t = MathF.Abs(denom) > 1e-12f ? prevD / denom : 0f;
                t = Math.Clamp(t, 0f, 1f);
                output.Add(Lerp(prev, cur, t));
            }
            if (curInside) output.Add(cur);
            prev = cur;
            prevD = curD;
            prevInside = curInside;
        }
        return output;
    }

    private static float Distance(in Vertex v, int axis, float bound, bool keepGreater)
    {
        float value = axis == 0 ? v.P.X : v.P.Z;
        return keepGreater ? value - bound : bound - value;
    }

    public static Vertex Lerp(in Vertex a, in Vertex b, float t)
    {
        Vector3 p = Vector3.Lerp(a.P, b.P, t);
        Vector3 n = Vector3.Lerp(a.N, b.N, t);
        if (n.LengthSquared() > 1e-12f) n = Vector3.Normalize(n);
        else n = Vector3.UnitY;
        Vector2 uv = Vector2.Lerp(a.UV, b.UV, t);
        return new Vertex(p, n, uv);
    }

    /// <summary>Vertex clustering decimation. Fast and deterministic; good enough for distant zone/mob tiers.</summary>
    public static MeshSurfaceData ClusterDecimate(MeshSurfaceData src, float cellSize)
        => ClusterDecimate(src, cellSize, 0f, 0f, 0f, 0f, lockBorder: false, preservedVertices: null);

    /// <summary>
    /// Vertex clustering decimation for one zone cell. Every vertex on the cell border and every
    /// vertex on an open mesh edge stays at its exact source position, normal and UV. Neighboring
    /// cells clip the same source triangles, so all cells and LOD tiers keep the same border vertices
    /// and meet without cracks. Open mesh edges (zone rim, outside wall) keep their outline too.
    /// </summary>
    public static MeshSurfaceData ClusterDecimateInCell(MeshSurfaceData src, float cellSize,
        float minX, float maxX, float minZ, float maxZ,
        HashSet<(long X, long Y, long Z)>? preservedVertices = null)
        => ClusterDecimate(src, cellSize, minX, maxX, minZ, maxZ, lockBorder: true, preservedVertices);

    /// <summary>Quantized vertex position used to match one mesh point across triangles and LOD tiers.</summary>
    internal static (long X, long Y, long Z) PositionKey(in Vector3 p)
        => ((long)MathF.Round(p.X * 1000f), (long)MathF.Round(p.Y * 1000f), (long)MathF.Round(p.Z * 1000f));

    /// <summary>
    /// Finds vertices on open mesh edges (edges used by only one triangle) across a cell's surfaces.
    /// These are the zone rim and open wall edges, such as the outside wall. Decimation keeps them
    /// pinned so every LOD tier has the same outline as tier 0 and cannot open holes along the edge.
    /// </summary>
    public static HashSet<(long X, long Y, long Z)> OpenBoundaryVertices(IReadOnlyList<MeshSurfaceData> surfaces)
    {
        var edges = new Dictionary<((long X, long Y, long Z) A, (long X, long Y, long Z) B), int>();
        foreach (MeshSurfaceData s in surfaces)
        {
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                int ia = s.Indices[i], ib = s.Indices[i + 1], ic = s.Indices[i + 2];
                if (ia < 0 || ib < 0 || ic < 0 || ia >= s.VertexCount || ib >= s.VertexCount || ic >= s.VertexCount) continue;
                var pa = new Vector3(s.Positions[ia * 3], s.Positions[ia * 3 + 1], s.Positions[ia * 3 + 2]);
                var pb = new Vector3(s.Positions[ib * 3], s.Positions[ib * 3 + 1], s.Positions[ib * 3 + 2]);
                var pc = new Vector3(s.Positions[ic * 3], s.Positions[ic * 3 + 1], s.Positions[ic * 3 + 2]);
                if (Vector3.Cross(pb - pa, pc - pa).LengthSquared() < 1e-14f) continue;
                var ka = PositionKey(pa);
                var kb = PositionKey(pb);
                var kc = PositionKey(pc);
                AddEdge(edges, ka, kb);
                AddEdge(edges, kb, kc);
                AddEdge(edges, kc, ka);
            }
        }
        var result = new HashSet<(long X, long Y, long Z)>();
        foreach (var pair in edges)
        {
            if (pair.Value != 1) continue;
            result.Add(pair.Key.A);
            result.Add(pair.Key.B);
        }
        return result;
    }

    private static void AddEdge(Dictionary<((long X, long Y, long Z) A, (long X, long Y, long Z) B), int> edges,
        (long X, long Y, long Z) a, (long X, long Y, long Z) b)
    {
        if (a == b) return;
        var key = Less(a, b) ? (a, b) : (b, a);
        edges.TryGetValue(key, out int count);
        edges[key] = count + 1;
    }

    private static bool Less((long X, long Y, long Z) a, (long X, long Y, long Z) b)
        => a.X != b.X ? a.X < b.X : a.Y != b.Y ? a.Y < b.Y : a.Z < b.Z;

    private static MeshSurfaceData ClusterDecimate(MeshSurfaceData src, float cellSize,
        float minX, float maxX, float minZ, float maxZ, bool lockBorder,
        HashSet<(long X, long Y, long Z)>? preservedVertices)
    {
        if (cellSize <= 1e-6f || src.VertexCount == 0 || src.Indices.Length < 3)
            return new MeshSurfaceData { MaterialId = src.MaterialId };

        const float BorderEpsilon = 0.01f;
        const float MaxClusterUvSpread = 0.2f;

        int vc = src.VertexCount;
        var map = new Dictionary<(int, int, int), int>(vc);
        int[] remap = new int[vc];
        var posSums = new List<Vector3>(vc);
        var normalSums = new List<Vector3>(vc);
        var uvSums = new List<Vector2>(vc);
        var uvMin = new List<Vector2>(vc);
        var uvMax = new List<Vector2>(vc);
        var firstUv = new List<Vector2>(vc);
        var counts = new List<int>(vc);
        var pinned = new List<bool>(vc);

        for (int v = 0; v < vc; v++)
        {
            float px = src.Positions[v * 3];
            float py = src.Positions[v * 3 + 1];
            float pz = src.Positions[v * 3 + 2];
            var p = new Vector3(px, py, pz);
            var n = new Vector3(src.Normals[v * 3], src.Normals[v * 3 + 1], src.Normals[v * 3 + 2]);
            var uv = new Vector2(src.Uvs[v * 2], src.Uvs[v * 2 + 1]);

            bool keepExact = lockBorder &&
                (MathF.Abs(px - minX) <= BorderEpsilon || MathF.Abs(px - maxX) <= BorderEpsilon ||
                 MathF.Abs(pz - minZ) <= BorderEpsilon || MathF.Abs(pz - maxZ) <= BorderEpsilon);
            if (!keepExact && preservedVertices != null && preservedVertices.Contains(PositionKey(p)))
                keepExact = true;
            if (keepExact)
            {
                // Keep each border or open-edge vertex as its own vertex so every LOD tier retains
                // the full border polyline that the neighboring cell (or open zone rim) retains.
                int borderIndex = posSums.Count;
                posSums.Add(p);
                normalSums.Add(n);
                uvSums.Add(uv);
                uvMin.Add(uv);
                uvMax.Add(uv);
                firstUv.Add(uv);
                counts.Add(1);
                pinned.Add(true);
                remap[v] = borderIndex;
                continue;
            }

            var key = ((int)MathF.Floor(px / cellSize), (int)MathF.Floor(py / cellSize), (int)MathF.Floor(pz / cellSize));
            if (!map.TryGetValue(key, out int ni))
            {
                ni = posSums.Count;
                map[key] = ni;
                posSums.Add(Vector3.Zero);
                normalSums.Add(Vector3.Zero);
                uvSums.Add(Vector2.Zero);
                uvMin.Add(uv);
                uvMax.Add(uv);
                firstUv.Add(uv);
                counts.Add(0);
                pinned.Add(false);
            }
            posSums[ni] += p;
            normalSums[ni] += n;
            uvSums[ni] += uv;
            uvMin[ni] = Vector2.Min(uvMin[ni], uv);
            uvMax[ni] = Vector2.Max(uvMax[ni], uv);
            counts[ni]++;
            remap[v] = ni;
        }

        int clusterCount = posSums.Count;
        var outP = new List<float>(clusterCount * 3);
        var outN = new List<float>(clusterCount * 3);
        var outUv = new List<float>(clusterCount * 2);
        for (int i = 0; i < clusterCount; i++)
        {
            Vector3 p = pinned[i] ? posSums[i] : posSums[i] / counts[i];
            Vector3 n = normalSums[i];
            if (n.LengthSquared() > 1e-12f) n = Vector3.Normalize(n);
            else n = Vector3.UnitY;
            // Average UVs inside a cluster when they stay in one atlas region, so the texture follows
            // the collapsed vertex. On UV seams keep the first UV to avoid sampling unrelated cells.
            Vector2 spread = uvMax[i] - uvMin[i];
            Vector2 uv = MathF.Abs(spread.X) <= MaxClusterUvSpread && MathF.Abs(spread.Y) <= MaxClusterUvSpread
                ? uvSums[i] / counts[i]
                : firstUv[i];
            outP.Add(p.X);
            outP.Add(p.Y);
            outP.Add(p.Z);
            outN.Add(n.X);
            outN.Add(n.Y);
            outN.Add(n.Z);
            outUv.Add(uv.X);
            outUv.Add(uv.Y);
        }

        var outIndices = new List<int>(src.Indices.Length);
        var seen = new HashSet<(int, int, int)>();
        for (int i = 0; i + 2 < src.Indices.Length; i += 3)
        {
            int a = remap[src.Indices[i]];
            int b = remap[src.Indices[i + 1]];
            int c = remap[src.Indices[i + 2]];
            if (a == b || b == c || a == c) continue;
            // Drop triangles that collapsed to a line.
            Vector3 pa = new(outP[a * 3], outP[a * 3 + 1], outP[a * 3 + 2]);
            Vector3 pb = new(outP[b * 3], outP[b * 3 + 1], outP[b * 3 + 2]);
            Vector3 pc = new(outP[c * 3], outP[c * 3 + 1], outP[c * 3 + 2]);
            if (Vector3.Cross(pb - pa, pc - pa).LengthSquared() < 1e-14f) continue;
            // Remove duplicate triangles created by collapsing adjacent triangles into the same cluster.
            var sorted = new[] { a, b, c };
            Array.Sort(sorted);
            if (!seen.Add((sorted[0], sorted[1], sorted[2]))) continue;
            outIndices.Add(a);
            outIndices.Add(b);
            outIndices.Add(c);
        }

        return new MeshSurfaceData
        {
            MaterialId = src.MaterialId,
            Positions = outP.ToArray(),
            Normals = outN.ToArray(),
            Uvs = outUv.ToArray(),
            Indices = outIndices.ToArray(),
        };
    }

    public static void ComputeFaceNormal(in Vector3 a, in Vector3 b, in Vector3 c, out Vector3 normal)
    {
        Vector3 n = Vector3.Cross(b - a, c - a);
        normal = n.LengthSquared() > 1e-20f ? Vector3.Normalize(n) : Vector3.UnitY;
    }
}

using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Swaps painted windows for glass to look through.</summary>
internal static partial class GlassPanes
{
    // EverQuest meant these for see-through, by half or a quarter. Lamps with tau_glass are see-through already.
    [GeneratedRegex(@"^t\d+_(glass|jglass_0(1|(?<etched>2)))$")]
    private static partial Regex Names();

    private static readonly HashSet<string> Zones = ["potorment", "katta", "poknowledge", "mischiefplane", "thurgadina", "cshome", "sirens", "pojustice", "potactics"];

    private static Shader? _shader;
    private static Texture2D? _clouds;

    internal static void PrepareNoise()
    {
        _clouds ??= new NoiseTexture2D
        {
            Width = 256, Height = 256, Seamless = true, SeamlessBlendSkirt = .3f, GenerateMipmaps = true,
            Noise = new FastNoiseLite { Seed = 19, Frequency = .012f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 2 },
        };
    }

    internal static bool IsGlass(string material, string zone) => Zones.Contains(zone) && Names().IsMatch(material.Trim().ToLowerInvariant());

    internal static bool IsGlass(Material? material) => material is ShaderMaterial own && own.Shader == _shader && _shader != null;

    internal static ShaderMaterial? TryCreate(MaterialMeta meta, Texture2D? painted, string zone)
    {
        if (!IsGlass(meta.Name, zone)) return null;
        PrepareNoise();
        var material = new ShaderMaterial { ResourceName = meta.Name, Shader = _shader ??= GD.Load<Shader>("res://Shaders/glass.gdshader") };
        material.SetShaderParameter("clouds", _clouds);
        // The emblem in the floors of the Plane of Justice.
        if (painted != null && Names().Match(meta.Name.Trim().ToLowerInvariant()).Groups["etched"].Success)
        {
            material.SetShaderParameter("etching", painted);
            material.SetShaderParameter("etched", 1f);
        }
        return material;
    }

    /// <summary>The side of a tile. Smaller ones sort better against what floats near the glass, but make more draw calls.</summary>
    private const float TileMeters = 5f;
    /// <summary>Katta Castellum has 4 hectares of glass. There the tiles grow, so that drawing them does not hold up the processor.</summary>
    private const int MostTiles = 500;

    private readonly record struct Corner(Vector3 At, Vector2 Uv);

    /// <summary>
    /// The windows of one glass material, cut into tiles that are drawn by themselves. See-through things are sorted by one
    /// distance for each mesh, so a window of 20 m drawn in one piece would lie over flames and water in front of it, or miss those behind.
    /// </summary>
    internal static List<MeshSurfaceData> Tiles(MeshSurfaceData glass)
    {
        Corner At(int i)
        {
            int v = glass.Indices[i];
            return new(new(glass.Positions[v * 3], glass.Positions[v * 3 + 1], glass.Positions[v * 3 + 2]), new(glass.Uvs[v * 2], glass.Uvs[v * 2 + 1]));
        }
        var faces = new List<(Corner A, Corner B, Corner C, Vector3 Out)>();
        for (int i = 0; i + 2 < glass.Indices.Length; i += 3)
        {
            var (a, b, c) = (At(i), At(i + 1), At(i + 2));
            var way = (b.At - a.At).Cross(c.At - a.At);
            if (way.LengthSquared() > 1e-10f) faces.Add((a, b, c, way.Normalized()));
        }
        // Most windows are two sheets. One without the other would not show from behind.
        var alone = new bool[faces.Count];
        Parallel.For(0, faces.Count, i =>
        {
            var middle = (faces[i].A.At + faces[i].B.At + faces[i].C.At) / 3f;
            alone[i] = !faces.Any(f => f.Out.Dot(faces[i].Out) < -.9f && Behind(f.A.At, f.B.At, f.C.At, middle, f.Out));
        });
        for (int i = 0, count = faces.Count; i < count; i++)
            if (alone[i]) faces.Add((faces[i].A, faces[i].C, faces[i].B, -faces[i].Out));

        var tiles = Split(faces, TileMeters);
        for (float side = TileMeters * 1.6f; tiles.Count > MostTiles && side < 60f; side *= 1.6f) tiles = Split(faces, side);
        return tiles.Select(tile => new MeshSurfaceData
        {
            MaterialId = glass.MaterialId, Indices = Enumerable.Range(0, tile.Count).ToArray(),
            Positions = tile.SelectMany(p => new[] { p.Corner.At.X, p.Corner.At.Y, p.Corner.At.Z }).ToArray(),
            Normals = tile.SelectMany(p => new[] { p.Out.X, p.Out.Y, p.Out.Z }).ToArray(),
            Uvs = tile.SelectMany(p => new[] { p.Corner.Uv.X, p.Corner.Uv.Y }).ToArray(),
        }).ToList();
    }

    private static List<List<(Corner Corner, Vector3 Out)>> Split(List<(Corner A, Corner B, Corner C, Vector3 Out)> faces, float side)
    {
        var tiles = new Dictionary<(int Axis, bool Front, int Depth, int U, int V), List<(Corner Corner, Vector3 Out)>>();
        foreach (var (a, b, c, face) in faces)
        {
            int axis = (int)face.Abs().MaxAxisIndex(), u = (axis + 1) % 3, v = (axis + 2) % 3;
            var (low, high) = (a.At.Min(b.At).Min(c.At), a.At.Max(b.At).Max(c.At));
            int depth = Mathf.FloorToInt((low[axis] + high[axis]) * .5f / side);
            for (int x = Mathf.FloorToInt(low[u] / side); x * side < high[u]; x++)
                for (int y = Mathf.FloorToInt(low[v] / side); y * side < high[v]; y++)
                {
                    List<Corner> piece = [a, b, c];
                    piece = Cut(Cut(piece, u, x * side, 1), u, (x + 1) * side, -1);
                    piece = Cut(Cut(piece, v, y * side, 1), v, (y + 1) * side, -1);
                    if (piece.Count < 3) continue;
                    var key = (axis, face[axis] > 0, depth, x, y);
                    if (!tiles.TryGetValue(key, out var corners)) tiles[key] = corners = new();
                    for (int k = 1; k + 1 < piece.Count; k++) corners.AddRange([(piece[0], face), (piece[k], face), (piece[k + 1], face)]);
                }
        }
        return [.. tiles.Values];
    }

    /// <summary>True when a point lies over a triangle, no more than a meter from it.</summary>
    private static bool Behind(Vector3 a, Vector3 b, Vector3 c, Vector3 point, Vector3 way)
    {
        float off = (point - a).Dot(way);
        if (MathF.Abs(off) > 1f) return false;
        var p = point - way * off;
        const float edge = -.0005f;
        return (b - a).Cross(p - a).Dot(way) >= edge && (c - b).Cross(p - b).Dot(way) >= edge && (a - c).Cross(p - c).Dot(way) >= edge;
    }

    /// <summary>What is left of a flat shape on one side of a line.</summary>
    private static List<Corner> Cut(List<Corner> shape, int axis, float line, int side)
    {
        var left = new List<Corner>();
        for (int i = 0; i < shape.Count; i++)
        {
            var (p, q) = (shape[i], shape[(i + 1) % shape.Count]);
            float a = (p.At[axis] - line) * side, b = (q.At[axis] - line) * side;
            if (a >= 0) left.Add(p);
            if (a > 0 && b < 0 || a < 0 && b > 0) left.Add(new(p.At.Lerp(q.At, a / (a - b)), p.Uv.Lerp(q.Uv, a / (a - b))));
        }
        return left;
    }
}

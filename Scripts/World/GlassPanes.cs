using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Swaps painted windows for glass to look through.</summary>
internal static partial class GlassPanes
{
    // Only the windows of Torment. Katta Castellum and the Plane of Knowledge use the same painting.
    [GeneratedRegex(@"^t\d+_glass$")]
    private static partial Regex Names();

    private static Shader? _shader;
    private static Texture2D? _clouds;

    internal static bool IsGlass(string material, string zone) => zone == "potorment" && Names().IsMatch(material.Trim().ToLowerInvariant());

    internal static bool IsGlass(Material? material) => material is ShaderMaterial own && own.Shader == _shader && _shader != null;

    internal static ShaderMaterial? TryCreate(MaterialMeta meta, string zone)
    {
        if (!IsGlass(meta.Name, zone)) return null;
        _clouds ??= new NoiseTexture2D
        {
            Width = 256, Height = 256, Seamless = true, SeamlessBlendSkirt = .3f, GenerateMipmaps = true,
            Noise = new FastNoiseLite { Seed = 19, Frequency = .012f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 2 },
        };
        var material = new ShaderMaterial { ResourceName = meta.Name, Shader = _shader ??= GD.Load<Shader>("res://Shaders/glass.gdshader") };
        material.SetShaderParameter("clouds", _clouds);
        return material;
    }

    /// <summary>The side of a tile. Smaller ones sort better against what floats near the glass, but make more draw calls.</summary>
    private const float TileMeters = 5f;

    /// <summary>
    /// The windows of one glass material, cut into tiles that are drawn by themselves. See-through things are sorted by one
    /// distance for each mesh, so a window of 20 m drawn in one piece would lie over flames and water in front of it, or miss those behind.
    /// </summary>
    internal static List<MeshSurfaceData> Tiles(MeshSurfaceData glass)
    {
        var tiles = new Dictionary<(int Axis, bool Front, int Depth, int U, int V), List<Vector3>>();
        Vector3 At(int i) => new(glass.Positions[glass.Indices[i] * 3], glass.Positions[glass.Indices[i] * 3 + 1], glass.Positions[glass.Indices[i] * 3 + 2]);
        for (int i = 0; i + 2 < glass.Indices.Length; i += 3)
        {
            var (a, b, c) = (At(i), At(i + 1), At(i + 2));
            var face = (b - a).Cross(c - a);
            if (face.LengthSquared() < 1e-10f) continue;
            int axis = (int)face.Abs().MaxAxisIndex(), u = (axis + 1) % 3, v = (axis + 2) % 3;
            var (low, high) = (a.Min(b).Min(c), a.Max(b).Max(c));
            for (int x = Mathf.FloorToInt(low[u] / TileMeters); x * TileMeters < high[u]; x++)
                for (int y = Mathf.FloorToInt(low[v] / TileMeters); y * TileMeters < high[v]; y++)
                {
                    List<Vector3> piece = [a, b, c];
                    piece = Cut(Cut(piece, u, x * TileMeters, 1), u, (x + 1) * TileMeters, -1);
                    piece = Cut(Cut(piece, v, y * TileMeters, 1), v, (y + 1) * TileMeters, -1);
                    if (piece.Count < 3) continue;
                    var key = (axis, face[axis] > 0, Mathf.RoundToInt(a[axis] * 10), x, y);
                    if (!tiles.TryGetValue(key, out var corners)) tiles[key] = corners = new();
                    for (int k = 1; k + 1 < piece.Count; k++) corners.AddRange([piece[0], piece[k], piece[k + 1]]);
                }
        }
        return tiles.Select(tile =>
        {
            var way = Vector3.Zero;
            way[tile.Key.Axis] = tile.Key.Front ? 1 : -1;
            return new MeshSurfaceData
            {
                MaterialId = glass.MaterialId, Indices = Enumerable.Range(0, tile.Value.Count).ToArray(),
                Positions = tile.Value.SelectMany(p => new[] { p.X, p.Y, p.Z }).ToArray(),
                Normals = tile.Value.SelectMany(_ => new[] { way.X, way.Y, way.Z }).ToArray(), Uvs = new float[tile.Value.Count * 2],
            };
        }).ToList();
    }

    /// <summary>What is left of a flat shape on one side of a line.</summary>
    private static List<Vector3> Cut(List<Vector3> shape, int axis, float line, int side)
    {
        var left = new List<Vector3>();
        for (int i = 0; i < shape.Count; i++)
        {
            var (p, q) = (shape[i], shape[(i + 1) % shape.Count]);
            float a = (p[axis] - line) * side, b = (q[axis] - line) * side;
            if (a >= 0) left.Add(p);
            if (a > 0 && b < 0 || a < 0 && b > 0) left.Add(p.Lerp(q, a / (a - b)));
        }
        return left;
    }
}

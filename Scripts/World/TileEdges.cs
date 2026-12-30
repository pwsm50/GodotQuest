using System.Runtime.CompilerServices;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// EverQuest lays some ground out of single pictures, such as grass that turns into sand. The graphics card repeats every picture
/// and blends over its edge, so a hair of the opposite edge shows where such a picture ends: a line of sand across the grass.
/// Surfaces that show such a picture once therefore end at its edge. docs/reference/texture-looks.md
/// </summary>
internal static class TileEdges
{
    /// <summary>A corner may be this far over the edge of its picture, about one pixel.</summary>
    private const float Over = .006f;
    /// <summary>How far inside its picture a corner is moved where the picture ends but goes on the other way, such as a shore.</summary>
    private const float Inside = 1f / 128;
    private sealed record Edges(bool X, bool Y);
    private static readonly ConditionalWeakTable<Texture2D, Edges> Ends = new();

    /// <summary>Remembers a picture whose edges do not go on at the opposite side.</summary>
    internal static void Note(Texture2D texture, Image image)
    {
        if (image.GetFormat() != Image.Format.Rgba8 || image.GetWidth() < 8 || image.GetHeight() < 8) return;
        var (x, y) = TextureScaler.Repeats(image.GetData(), image.GetWidth(), image.GetHeight(), strict: true);
        if (!x || !y) Ends.AddOrUpdate(texture, new Edges(!x, !y));
    }

    private static Edges? EndsOf(Material material)
        => material is StandardMaterial3D { Transparency: BaseMaterial3D.TransparencyEnum.Disabled, AlbedoTexture: { } texture } && Ends.TryGetValue(texture, out var ends) ? ends : null;

    /// <summary>
    /// Takes the triangles that show one such picture once out of a surface and gives them a material that does not repeat. Where the
    /// picture ends one way only and a triangle shows it several times the other way, its corners move a hair inside the picture.
    /// </summary>
    /// <param name="materials">The zone's materials. A copy for each picture that ends is added behind them.</param>
    /// <param name="copies">Where the copy of a material is.</param>
    internal static IEnumerable<MeshSurfaceData> Split(MeshSurfaceData s, List<Material> materials, Dictionary<int, int> copies)
    {
        if (s.Ice.Length > 0 || s.MaterialId < 0 || s.MaterialId >= materials.Count || s.Uvs.Length != s.VertexCount * 2 || EndsOf(materials[s.MaterialId]) is not { } ends) return [s];
        var once = new List<Triangle>();
        var along = new List<Triangle>();
        var rest = new List<Triangle>();
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            var (u, v) = (Tile(s, i, 0), Tile(s, i, 1));
            if (u != null && v != null) once.Add(new Triangle(i, u, v));
            else if (ends.X && u != null) along.Add(new Triangle(i, u, null));
            else if (ends.Y && v != null) along.Add(new Triangle(i, null, v));
            else rest.Add(new Triangle(i, null, null));
        }
        if (once.Count + along.Count == 0) return [s];
        var parts = new List<MeshSurfaceData>();
        if (once.Count > 0)
        {
            if (!copies.TryGetValue(s.MaterialId, out int id))
            {
                var copy = (StandardMaterial3D)materials[s.MaterialId].Duplicate();
                copy.TextureRepeat = false;
                copies[s.MaterialId] = id = materials.Count;
                materials.Add(copy);
            }
            parts.Add(Take(s, once, id, 0));
        }
        if (along.Count > 0) parts.Add(Take(s, along, s.MaterialId, Inside));
        if (rest.Count > 0) parts.Add(Take(s, rest, s.MaterialId, 0));
        return parts;
    }

    /// <param name="U">Which repeat of the picture it shows, or null when it shows several.</param>
    private readonly record struct Triangle(int First, float? U, float? V);

    private static MeshSurfaceData Take(MeshSurfaceData s, List<Triangle> triangles, int material, float inside)
    {
        int count = triangles.Count * 3;
        var (positions, normals, uvs, sway) = (new float[count * 3], new float[count * 3], new float[count * 2], new float[s.Sway.Length > 0 ? count * 2 : 0]);
        var indices = new int[count];
        for (int n = 0; n < count; n++)
        {
            var triangle = triangles[n / 3];
            int from = s.Indices[triangle.First + n % 3];
            indices[n] = n;
            Array.Copy(s.Positions, from * 3, positions, n * 3, 3);
            Array.Copy(s.Normals, from * 3, normals, n * 3, 3);
            if (sway.Length > 0) Array.Copy(s.Sway, from * 2, sway, n * 2, 2);
            uvs[n * 2] = Within(s.Uvs[from * 2], triangle.U);
            uvs[n * 2 + 1] = Within(s.Uvs[from * 2 + 1], triangle.V);
        }
        return new MeshSurfaceData { MaterialId = material, Positions = positions, Normals = normals, Uvs = uvs, Sway = sway, Indices = indices };

        float Within(float at, float? tile) => tile is { } t ? Math.Clamp(at - t, inside, 1 - inside) : at;
    }

    /// <summary>Which repeat of the picture a triangle shows, or null when it shows more than one.</summary>
    private static float? Tile(MeshSurfaceData s, int first, int axis)
    {
        float a = s.Uvs[s.Indices[first] * 2 + axis], b = s.Uvs[s.Indices[first + 1] * 2 + axis], c = s.Uvs[s.Indices[first + 2] * 2 + axis];
        float tile = MathF.Floor((MathF.Min(a, MathF.Min(b, c)) + MathF.Max(a, MathF.Max(b, c))) / 2);
        return MathF.Min(a, MathF.Min(b, c)) >= tile - Over && MathF.Max(a, MathF.Max(b, c)) <= tile + 1 + Over ? tile : null;
    }
}

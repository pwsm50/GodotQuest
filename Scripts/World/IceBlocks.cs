using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Turns the painted boxes around those who froze to death into solid ice to look into. The shader follows the view through the
/// chunk, so each one carries its own sides along. What stands inside is drawn before and seen through the ice, bent and clouded.
/// </summary>
internal static partial class IceBlocks
{
    // Two barbarians and a goblin in Permafrost, and the king's crown and armor in Icewell Keep.
    [GeneratedRegex(@"^t\d+_(permafrost_obj_goblinice|thurgicecube01)$")]
    private static partial Regex Ice();
    // A second box around the first, with a painted shine. Real ice has its own.
    [GeneratedRegex(@"^ta_permafrost_obj_cubeglass$")]
    private static partial Regex Shine();

    /// <summary>As many sides as the shader takes for one block.</summary>
    internal const int MostSides = 48;

    private static Shader? _shader;

    internal static bool IsIce(Material? material) => material is ShaderMaterial own && _shader != null && own.Shader == _shader;

    internal static ShaderMaterial? TryCreate(MaterialMeta meta, Texture2D? painted)
    {
        string name = meta.Name.Trim().ToLowerInvariant();
        bool shine = Shine().IsMatch(name);
        if (!shine && !Ice().IsMatch(name)) return null;
        var material = FireVolumes.Material("ice");
        material.ResourceName = meta.Name;
        _shader = material.Shader;
        if (painted != null) material.SetShaderParameter("painting", painted);
        // The one in Icewell Keep is painted as grey ice in a rim of snow.
        if (name.Contains("thurg")) material.SetShaderParameter("frosted_rim", 1f);
        return material;
    }

    private sealed record Side(Vector3 A, Vector3 B, Vector3 C, Vector2 Ua, Vector2 Ub, Vector2 Uc, Vector3 Out);

    /// <summary>The blocks of one ice material, each with a material that knows its sides. The painted shine has none.</summary>
    internal static List<(MeshSurfaceData Mesh, ShaderMaterial Material)> Blocks(MeshSurfaceData ice, ShaderMaterial material)
    {
        var result = new List<(MeshSurfaceData, ShaderMaterial)>();
        if (Shine().IsMatch(material.ResourceName.Trim().ToLowerInvariant())) return result;
        Vector3 At(int i) => FireVolumes.At(ice, ice.Indices[i]);
        Vector2 Uv(int i) => new(ice.Uvs[ice.Indices[i] * 2], ice.Uvs[ice.Indices[i] * 2 + 1]);

        // Triangles that share a corner are one chunk.
        int count = ice.Indices.Length / 3;
        var parent = Enumerable.Range(0, count).ToArray();
        int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        var corners = new Dictionary<Vector3I, int>();
        for (int i = 0; i < count * 3; i++)
            if (!corners.TryAdd((Vector3I)(At(i) * 50).Round(), i / 3)) parent[Root(i / 3)] = Root(corners[(Vector3I)(At(i) * 50).Round()]);
        var chunks = Enumerable.Range(0, count).GroupBy(Root).Select(group =>
        {
            var points = group.SelectMany(t => new[] { At(t * 3), At(t * 3 + 1), At(t * 3 + 2) }).ToList();
            var middle = points.Aggregate((a, b) => a + b) / points.Count;
            var box = points.Aggregate(new Aabb(points[0], Vector3.Zero), (b, p) => b.Expand(p));
            var sides = new List<Side>();
            foreach (int t in group)
            {
                var (a, b, c) = (At(t * 3), At(t * 3 + 1), At(t * 3 + 2));
                var way = (b - a).Cross(c - a);
                if (way.LengthSquared() < 1e-8f) continue;
                // A box can be painted on the inside as well. Every side of ours looks out, once.
                var side = way.Dot((a + b + c) / 3 - middle) >= 0
                    ? new Side(a, b, c, Uv(t * 3), Uv(t * 3 + 1), Uv(t * 3 + 2), way.Normalized())
                    : new Side(a, c, b, Uv(t * 3), Uv(t * 3 + 2), Uv(t * 3 + 1), -way.Normalized());
                var center = (a + b + c) / 3;
                if (!sides.Any(s => s.Out.Dot(side.Out) > .99f && ((s.A + s.B + s.C) / 3).DistanceTo(center) < .02f)) sides.Add(side);
            }
            return (Box: box, Sides: sides);
        }).Where(c => c.Sides.Count >= 4).ToList();

        // Chunks that run into each other are one block.
        while (chunks.Count > 0)
        {
            var block = new List<(Aabb Box, List<Side> Sides)> { chunks[0] };
            chunks.RemoveAt(0);
            for (int i = 0; i < block.Count; i++)
            {
                block.AddRange(chunks.Where(c => c.Box.Intersects(block[i].Box)));
                chunks.RemoveAll(c => c.Box.Intersects(block[i].Box));
            }
            var planes = new List<Vector4>();
            var ends = new List<int>();
            var dents = new List<float>();
            foreach (var chunk in block)
            {
                var own = new List<Vector4>();
                foreach (var side in chunk.Sides)
                    if (!own.Any(p => new Vector3(p.X, p.Y, p.Z).Dot(side.Out) > .999f && MathF.Abs(side.A.Dot(side.Out) - p.W) < .02f))
                        own.Add(new(side.Out.X, side.Out.Y, side.Out.Z, side.A.Dot(side.Out)));
                // Some are dented a little, but the shader takes every chunk for bulging. So its sides move out until all corners are within.
                var points = chunk.Sides.SelectMany(s => new[] { s.A, s.B, s.C }).ToList();
                float dent = 0;
                for (int i = 0; i < own.Count; i++)
                {
                    float far = points.Max(p => p.Dot(new Vector3(own[i].X, own[i].Y, own[i].Z)));
                    dent = MathF.Max(dent, far - own[i].W);
                    own[i] = own[i] with { W = far };
                }
                dents.Add(dent);
                planes.AddRange(own);
                ends.Add(planes.Count);
            }
            if (planes.Count > MostSides || ends.Count > 4)
            {
                GD.Print($"EverQuest: an ice block with {planes.Count} sides in {ends.Count} chunks is more than its shader takes");
                continue;
            }
            var mine = (ShaderMaterial)material.Duplicate();
            mine.SetShaderParameter("planes", planes.Concat(Enumerable.Repeat(Vector4.Zero, MostSides - planes.Count)).ToArray());
            mine.SetShaderParameter("ends", ends.Concat(Enumerable.Repeat(planes.Count, 4 - ends.Count)).ToArray());
            mine.SetShaderParameter("chunks", ends.Count);
            mine.SetShaderParameter("dents", dents.Concat(Enumerable.Repeat(0f, 4 - dents.Count)).ToArray());
            var all = block.SelectMany(c => c.Sides).ToList();
            result.Add((new MeshSurfaceData
            {
                MaterialId = ice.MaterialId, Indices = Enumerable.Range(0, all.Count * 3).ToArray(),
                Positions = all.SelectMany(s => new[] { s.A, s.B, s.C }).SelectMany(p => new[] { p.X, p.Y, p.Z }).ToArray(),
                Normals = all.SelectMany(s => Enumerable.Repeat(s.Out, 3)).SelectMany(p => new[] { p.X, p.Y, p.Z }).ToArray(),
                Uvs = all.SelectMany(s => new[] { s.Ua, s.Ub, s.Uc }).SelectMany(p => new[] { p.X, p.Y }).ToArray(),
            }, mine));
        }
        return result;
    }
}

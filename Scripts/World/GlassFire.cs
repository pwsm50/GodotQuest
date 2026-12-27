using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Swaps the painted blue columns of the Planes of Earth, Innovation and Time for tinted glass that burns.</summary>
internal static partial class GlassFire
{
    private static readonly HashSet<string> Zones = ["poearthb", "poinnovation", "potimea"];
    [GeneratedRegex(@"^(ta|tau|t\d+)_poimana01$")]
    private static partial Regex Names();

    private static Shader? _shader;

    internal static bool IsFire(string material, string zone) => Zones.Contains(zone) && Names().IsMatch(material.Trim().ToLowerInvariant());

    internal static bool IsFire(Material? material) => material is ShaderMaterial own && _shader != null && own.Shader == _shader;

    internal static ShaderMaterial? TryCreate(MaterialMeta meta, string zone)
    {
        if (!IsFire(meta.Name, zone)) return null;
        var material = FireVolumes.Material("glass_fire");
        material.ResourceName = meta.Name;
        _shader = material.Shader;
        return material;
    }

    /// <summary>
    /// The upright strips of the walls, each on its own, so that the near and the far side sort around whoever stands inside.
    /// Their texture coordinates become how far up the painting a point is, from 0 to 1, and whether the painting stands (1) or hangs (-1).
    /// </summary>
    internal static List<MeshSurfaceData> Strips(MeshSurfaceData wall)
    {
        Vector3 At(int i) => new(wall.Positions[wall.Indices[i] * 3], wall.Positions[wall.Indices[i] * 3 + 1], wall.Positions[wall.Indices[i] * 3 + 2]);
        var strips = new List<List<(int First, Vector3 Face)>>();
        for (int i = 0; i + 2 < wall.Indices.Length; i += 3)
        {
            var face = (At(i + 1) - At(i)).Cross(At(i + 2) - At(i)).Normalized();
            // Columns stand in rows and on top of each other, so facing the same way is not enough: a strip's triangles share a corner.
            var own = strips.Find(s => s[0].Face.Dot(face) > .99f && s.Any(t => Enumerable.Range(0, 9).Any(k => At(t.First + k / 3).DistanceSquaredTo(At(i + k % 3)) < .0004f)));
            if (own == null) strips.Add(own = new());
            own.Add((i, face));
        }
        return strips.Select(strip =>
            {
                int[] corners = strip.SelectMany(t => Enumerable.Range(t.First, 3)).Select(i => wall.Indices[i]).ToArray();
                float Up(int v) => -wall.Uvs[v * 2 + 1];
                float top = MathF.Max(.01f, corners.Max(Up));
                float stands = wall.Positions[corners.MaxBy(Up) * 3 + 1] >= wall.Positions[corners.MinBy(Up) * 3 + 1] ? 1 : -1;
                return new MeshSurfaceData
                {
                    MaterialId = wall.MaterialId, Indices = Enumerable.Range(0, corners.Length).ToArray(),
                    Positions = corners.SelectMany(v => wall.Positions[(v * 3)..(v * 3 + 3)]).ToArray(),
                    Normals = strip.SelectMany(t => Enumerable.Repeat(new[] { t.Face.X, t.Face.Y, t.Face.Z }, 3).SelectMany(n => n)).ToArray(),
                    Uvs = corners.SelectMany(v => new[] { stands, Up(v) / top }).ToArray(),
                };
            }).ToList();
    }
}

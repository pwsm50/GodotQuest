using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Swaps the painted blue column of the Plane of Earth for tinted glass that burns.</summary>
internal static partial class GlassFire
{
    // Only the Plane of Earth. The Plane of Innovation and the Plane of Time have the same painting.
    [GeneratedRegex(@"^(ta|tau|t\d+)_poimana01$")]
    private static partial Regex Names();

    private static Shader? _shader;

    internal static bool IsFire(string material, string zone) => zone == "poearthb" && Names().IsMatch(material.Trim().ToLowerInvariant());

    internal static bool IsFire(Material? material) => material is ShaderMaterial own && _shader != null && own.Shader == _shader;

    internal static ShaderMaterial? TryCreate(MaterialMeta meta, string zone)
    {
        if (!IsFire(meta.Name, zone)) return null;
        var material = FireVolumes.Material("glass_fire");
        material.ResourceName = meta.Name;
        _shader = material.Shader;
        return material;
    }

    /// <summary>The upright strips of the wall, each on its own, so that the near and the far side sort around whoever stands inside.</summary>
    internal static List<MeshSurfaceData> Strips(MeshSurfaceData wall)
    {
        Vector3 At(int i) => new(wall.Positions[wall.Indices[i] * 3], wall.Positions[wall.Indices[i] * 3 + 1], wall.Positions[wall.Indices[i] * 3 + 2]);
        var strips = new List<List<(int First, Vector3 Face)>>();
        for (int i = 0; i + 2 < wall.Indices.Length; i += 3)
        {
            var face = (At(i + 1) - At(i)).Cross(At(i + 2) - At(i)).Normalized();
            var own = strips.Find(s => s[0].Face.Dot(face) > .99f && MathF.Abs((At(s[0].First) - At(i)).Dot(face)) < .3f);
            if (own == null) strips.Add(own = new());
            own.Add((i, face));
        }
        return strips.Select(strip =>
            {
                int[] corners = strip.SelectMany(t => Enumerable.Range(t.First, 3)).Select(i => wall.Indices[i]).ToArray();
                return new MeshSurfaceData
                {
                    MaterialId = wall.MaterialId, Indices = Enumerable.Range(0, corners.Length).ToArray(),
                    Positions = corners.SelectMany(v => wall.Positions[(v * 3)..(v * 3 + 3)]).ToArray(),
                    Normals = strip.SelectMany(t => Enumerable.Repeat(new[] { t.Face.X, t.Face.Y, t.Face.Z }, 3).SelectMany(n => n)).ToArray(),
                    Uvs = corners.SelectMany(v => wall.Uvs[(v * 2)..(v * 2 + 2)]).ToArray(),
                };
            }).ToList();
    }
}

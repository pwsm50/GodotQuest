using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Takes the painted steam and smoke out of a zone and puts volumetric smoke where it stood. It also bends
/// the view behind it like hot air. The painted cards give each plume its place and size.
/// </summary>
internal sealed partial class SmokeVolumes
{
    // smke1 is the steam and smoke of every era, smoky1 the columns in the Tower of Frozen Shadow.
    // fog1 in the City of Mist is not here: it is a ramp up to the castle, not mist.
    [GeneratedRegex(@"^(smke1|smoky1)$")]
    private static partial Regex Card();

    /// <summary>A plume rises and spreads from its base, a column fills its height evenly, and a bank is a box of drifting mist.</summary>
    internal enum Shape { Plume, Column, Bank }

    /// <summary>Middle is a point on the painted smoke itself, which can be a room or two away from the middle of a wide bank.</summary>
    internal readonly record struct Puff(Vector3 Base, float Yaw, Vector3 Size, Shape Shape, Vector3 Middle);

    private readonly record struct Card3(FireVolumes.Tri Tri, float Top, float Bottom);

    /// <summary>Leaves the painted smoke in place, to compare with it.</summary>
    internal static bool KeepPainted => OS.GetEnvironment("CAMP_CHECK_PAINTED_SMOKE") == "1";

    private readonly HashSet<int> _materials = new();
    private readonly List<Card3> _cards = new();

    internal List<Puff> Puffs { get; } = new();
    internal int CardTriangles => _cards.Count;

    internal static bool IsSmoke(string material, string zone) => Card().IsMatch(FireVolumes.Clean(material, zone));

    internal void Register(MaterialMeta meta, string zone)
    {
        if (IsSmoke(meta.Name, zone)) _materials.Add(meta.Id);
    }

    /// <summary>True when the surface is painted smoke and must not be drawn. Called once per cell surface, off the main thread.</summary>
    internal bool Take(MeshSurfaceData s, int tier)
    {
        if (!_materials.Contains(s.MaterialId)) return false;
        if (tier == 0)
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                int a = s.Indices[i], b = s.Indices[i + 1], c = s.Indices[i + 2];
                float va = s.Uvs[a * 2 + 1], vb = s.Uvs[b * 2 + 1], vc = s.Uvs[c * 2 + 1];
                var tri = new FireVolumes.Tri(FireVolumes.At(s, a), FireVolumes.At(s, b), FireVolumes.At(s, c), s.MaterialId);
                _cards.Add(new Card3(tri, MathF.Min(va, MathF.Min(vb, vc)), MathF.Max(va, MathF.Max(vb, vc))));
            }
        return !KeepPainted;
    }

    /// <summary>Join the cards into plumes. Call once, after every cell has been taken.</summary>
    internal void Solve()
    {
        // Triangles that share a corner are one sheet.
        var parent = Enumerable.Range(0, _cards.Count).ToArray();
        int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        var corners = new Dictionary<Vector3I, int>();
        for (int i = 0; i < _cards.Count; i++)
            foreach (var p in new[] { _cards[i].Tri.A, _cards[i].Tri.B, _cards[i].Tri.C })
                if (!corners.TryAdd((Vector3I)(p * 50).Round(), i)) parent[Root(i)] = Root(corners[(Vector3I)(p * 50).Round()]);

        // Sheets crossing at the same middle are one plume. Neighbouring plumes overlap, so touching is not enough.
        var plumes = new List<(Aabb Box, List<Vector3> Points, float Tiles)>();
        foreach (var sheet in Enumerable.Range(0, _cards.Count).GroupBy(Root))
        {
            var points = sheet.SelectMany(i => new[] { _cards[i].Tri.A, _cards[i].Tri.B, _cards[i].Tri.C }).ToList();
            var low = points.Aggregate((a, b) => a.Min(b));
            var box = new Aabb(low, points.Aggregate((a, b) => a.Max(b)) - low);
            float tiles = sheet.Max(i => _cards[i].Bottom) - sheet.Min(i => _cards[i].Top);
            int same = plumes.FindIndex(p =>
            {
                var apart = p.Box.GetCenter() - box.GetCenter();
                float wide = MathF.Max(MathF.Max(p.Box.Size.X, p.Box.Size.Z), MathF.Max(box.Size.X, box.Size.Z));
                return new Vector2(apart.X, apart.Z).Length() < wide * .2f && MathF.Abs(apart.Y) < MathF.Max(p.Box.Size.Y, box.Size.Y) * .5f;
            });
            if (same < 0) { plumes.Add((box, points, tiles)); continue; }
            plumes[same].Points.AddRange(points);
            plumes[same] = (plumes[same].Box.Merge(box), plumes[same].Points, MathF.Max(tiles, plumes[same].Tiles));
        }
        foreach (var (box, points, tiles) in plumes)
        {
            var fit = FireVolumes.Fit(points.ToArray(), box.Position, box.Size, Colors.White);
            // A plume shows the picture once from bottom to top. Where the picture runs on across walls or floors, the smoke fills them evenly.
            var shape = tiles <= 1.3f ? Shape.Plume : box.Size.Y > MathF.Max(box.Size.X, box.Size.Z) * 1.5f ? Shape.Column : Shape.Bank;
            var middle = Enumerable.Range(0, points.Count / 3).Select(i => (points[i * 3] + points[i * 3 + 1] + points[i * 3 + 2]) / 3).MinBy(p => p.DistanceSquaredTo(box.GetCenter()));
            Puffs.Add(new Puff(fit.Base, fit.Yaw, fit.Size, shape, middle));
        }
    }

    // Drawn before water, fire and smoke, which the screen texture it bends does not hold.
    private static ShaderMaterial HotAir()
    {
        var material = FireVolumes.Material("heat", 0);
        material.RenderPriority = -10;
        return material;
    }

    internal Node3D Build(Godot.Environment air, bool always = false)
    {
        var root = new Node3D { Name = "Smoke" };
        if (KeepPainted && !always) return root;
        foreach (var kind in Puffs.GroupBy(p => p.Shape))
        {
            var material = FireVolumes.Material(kind.Key == Shape.Bank ? "mist" : "smoke", air.FogDensity);
            if (kind.Key == Shape.Column) material.SetShaderParameter("even", 1f);
            var haze = air.FogLightColor.SrgbToLinear() * air.FogLightEnergy;
            material.SetShaderParameter("fog_color", new Vector3(haze.R, haze.G, haze.B));
            var mesh = FireVolumes.UnitBox(material);
            var heat = kind.Key == Shape.Plume ? FireVolumes.UnitBox(HotAir()) : null;
            // One node each, so that near plumes draw over far ones and those out of view cost nothing.
            foreach (var p in kind)
            {
                var place = new Transform3D(new Basis(Vector3.Up, p.Yaw) * Basis.FromScale(p.Size), p.Base);
                root.AddChild(new MeshInstance3D { Mesh = mesh, Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
                if (heat != null) root.AddChild(new MeshInstance3D { Mesh = heat, Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            }
        }
        return root;
    }
}

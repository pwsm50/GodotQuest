using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The portal in the Feerrott that leads to the Plane of Fear. Takes its painted red haze and its eye out of the zone and puts
/// pouring blood in their place, which runs over the sill onto the ground. Only a picture: the zone line behind it is untouched,
/// and each player's game draws its own. docs/reference/fear-portal.md.
/// </summary>
internal sealed partial class FearPortal
{
    private const string Zone = "feerrott";
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_(?:(?<blood>r1)|(?<eye>porteye))$")]
    private static partial Regex Names();

    /// <summary>How far from the portal the ground is bloody, in meters.</summary>
    internal const float Reach = 11f;

    private int _blood = -1, _eye = -1;
    private Texture2D? _paint;
    private readonly List<(Vector3 A, Vector3 B, Vector3 C)> _curtain = new();
    private readonly List<(Vector3 At, Vector2 Uv)> _lid = new();

    internal int Triangles => _curtain.Count;

    internal void Register(MaterialMeta meta, Texture2D? painted, string zone)
    {
        if (zone != Zone) return;
        var name = Names().Match(meta.Name.Trim().ToLowerInvariant());
        if (name.Groups["blood"].Success) _blood = meta.Id;
        // Without its picture the eye stays as the zone has it.
        else if (name.Groups["eye"].Success && painted != null) (_eye, _paint) = (meta.Id, painted);
    }

    /// <summary>True when the surface belongs to the portal and must not be drawn with the zone. Called once per cell surface, off the main thread.</summary>
    internal bool Take(MeshSurfaceData s)
    {
        if (s.MaterialId < 0 || s.MaterialId != _blood && s.MaterialId != _eye) return false;
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            if (s.MaterialId == _blood) _curtain.Add((FireVolumes.At(s, s.Indices[i]), FireVolumes.At(s, s.Indices[i + 1]), FireVolumes.At(s, s.Indices[i + 2])));
            else for (int k = 0; k < 3; k++) { int v = s.Indices[i + k]; _lid.Add((FireVolumes.At(s, v), new Vector2(s.Uvs[v * 2], s.Uvs[v * 2 + 1]))); }
        }
        return true;
    }

    /// <summary>Puts the portal into the zone it was taken from. Does nothing in every other zone.</summary>
    internal void Hang(ZoneRenderer zone)
    {
        if (Build(zone.Walls) is not { } portal) return;
        zone.AddChild(portal);
        zone.FearPortal = portal;
    }

    private PortalNode? Build(ZoneWalls walls)
    {
        if (_curtain.Count == 0) return null;
        Vector3 low = _curtain[0].A, high = low;
        foreach (var (a, b, c) in _curtain) (low, high) = (low.Min(a).Min(b).Min(c), high.Max(a).Max(b).Max(c));
        var size = high - low;
        var aside = size.X > size.Z ? Vector3.Right : Vector3.Back;
        float half = Mathf.Max(size.X, size.Z) * .5f;
        var foot = ((low + high) * .5f) with { Y = low.Y };

        var blood = FireVolumes.Material("blood_portal");
        blood.SetShaderParameter("tall", size.Y);
        var materials = new List<ShaderMaterial> { blood };
        var node = new PortalNode(materials, foot + Vector3.Up * size.Y * .5f) { Name = "FearPortal" };

        // Texture coordinates in meters: across, seen from the front of each side, and down from the top.
        var curtain = _curtain.SelectMany(t => new[] { t.A, t.B, t.C }).ToArray();
        node.AddChild(Mesh("Blood", curtain, (p, way) => new Vector2((p - foot).Dot(Vector3.Up.Cross(way)), high.Y - p.Y), blood));

        if (_lid.Count > 0)
        {
            var eye = FireVolumes.Material("blood_eye");
            eye.SetShaderParameter("paint", _paint!);
            materials.Add(eye);
            int next = 0;
            node.AddChild(Mesh("Eye", _lid.Select(l => l.At).ToArray(), (_, _) => _lid[next++].Uv, eye));
        }

        var around = new Aabb(low, size);
        around = around.Merge(new Aabb(foot - Vector3.One * .1f, Vector3.One * .2f)).Grow(Reach + 3);
        // Only what lies below: nothing runs up the pillars.
        around.Size = around.Size with { Y = foot.Y + 1.6f - around.Position.Y };
        var ground = new List<Vector3>();
        walls.Near(around, ground);
        if (ground.Count > 0)
        {
            var spill = FireVolumes.Material("blood_spill");
            spill.SetShaderParameter("center", foot);
            spill.SetShaderParameter("aside", aside);
            spill.SetShaderParameter("half_width", half);
            spill.SetShaderParameter("reach", Reach);
            spill.RenderPriority = -1; // below target rings and shadows on the ground
            materials.Add(spill);
            node.AddChild(Mesh("Spill", ground.ToArray(), (_, _) => Vector2.Zero, spill));
        }
        Vector3 ahead = aside.Cross(Vector3.Up);
        node.SetSteps(ground, foot, aside, ahead, half);

        // One light on each side, so that the stones of the frame are lit wherever one stands.
        foreach (int side in new[] { -1, 1 })
            node.Shine(new OmniLight3D
            {
                Position = foot + Vector3.Up * size.Y * .3f + ahead * side * 4.5f, LightColor = new Color(1f, .07f, .04f), OmniRange = 22f, OmniAttenuation = .9f, LightSpecular = .7f,
                DistanceFadeEnabled = true, DistanceFadeBegin = 90f, DistanceFadeLength = 30f, ShadowEnabled = false,
            });
        return node;
    }

    /// <summary>Triangles in the winding of the bake, which is the reverse of Godot's.</summary>
    private static MeshInstance3D Mesh(string name, Vector3[] corners, Func<Vector3, Vector3, Vector2> uv, Material material)
    {
        var normals = new Vector3[corners.Length];
        var uvs = new Vector2[corners.Length];
        var tangents = new float[corners.Length * 4];
        var indices = new int[corners.Length];
        for (int i = 0; i + 2 < corners.Length; i += 3)
        {
            var way = (corners[i + 1] - corners[i]).Cross(corners[i + 2] - corners[i]).Normalized();
            var side = Vector3.Up.Cross(way);
            side = side.LengthSquared() < .001f ? Vector3.Right : side.Normalized();
            for (int k = 0; k < 3; k++)
            {
                normals[i + k] = way;
                uvs[i + k] = uv(corners[i + k], way);
                (tangents[(i + k) * 4], tangents[(i + k) * 4 + 1], tangents[(i + k) * 4 + 2], tangents[(i + k) * 4 + 3]) = (side.X, side.Y, side.Z, 1f);
            }
            (indices[i], indices[i + 1], indices[i + 2]) = (i, i + 2, i + 1);
        }
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Godot.Mesh.ArrayType.Max);
        arrays[(int)Godot.Mesh.ArrayType.Vertex] = corners;
        arrays[(int)Godot.Mesh.ArrayType.Normal] = normals;
        arrays[(int)Godot.Mesh.ArrayType.Tangent] = tangents;
        arrays[(int)Godot.Mesh.ArrayType.TexUV] = uvs;
        arrays[(int)Godot.Mesh.ArrayType.Index] = indices;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles, arrays);
        mesh.SurfaceSetMaterial(0, material);
        return new MeshInstance3D { Name = name, Mesh = mesh, Layers = LightShadows.ZoneLayer, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
    }

    /// <summary>Two beats close together, then a long wait.</summary>
    internal static float Heart(double seconds)
    {
        float t = (float)(seconds % 2.2);
        float Beat(float at, float strength) => t < at ? 0f : strength * Mathf.Min(1f, (t - at) / .07f) * Mathf.Exp(-(t - at) * 5.5f);
        return Mathf.Clamp(Beat(.1f, 1.5f) + Beat(.46f, 1f), 0f, 1f);
    }
}

/// <summary>Beats the heart of the portal while somebody is near enough to see it.</summary>
internal sealed partial class PortalNode(List<ShaderMaterial> materials, Vector3 middle) : Node3D
{
    private const float Seen = 400f;
    /// <summary>How far the way up to the sill reaches out. Shorter, and it would be too steep to run up at full speed.</summary>
    private const float RampMeters = 1f;
    private readonly List<OmniLight3D> _lights = new();
    private double _time;
    private Vector3 _foot, _aside, _ahead;
    private float _half, _sill;

    internal void Shine(OmniLight3D light)
    {
        _lights.Add(light);
        AddChild(light);
    }

    /// <summary>
    /// The portal stands on a sill 1.2 to 1.4 m high, more than anybody steps over. Unseen ramps before and behind it let every race
    /// run in without a jump. They are only a meter long, so that nobody seems to walk on air.
    /// </summary>
    internal void SetSteps(List<Vector3> ground, Vector3 foot, Vector3 aside, Vector3 ahead, float half)
    {
        // The level places within the width of the portal: the top of the sill just above its foot, and the platform below.
        Vector3 Local(Vector3 p) => new((p - foot).Dot(ahead), p.Y - foot.Y, (p - foot).Dot(aside));
        var level = new List<Vector3[]>();
        for (int i = 0; i + 2 < ground.Count; i += 3)
        {
            if ((ground[i + 1] - ground[i]).Cross(ground[i + 2] - ground[i]).Normalized().Y < .98f) continue;
            Vector3[] t = [Local(ground[i]), Local(ground[i + 1]), Local(ground[i + 2])];
            if (t.Min(p => MathF.Abs(p.X)) < 5f && t.Min(p => MathF.Abs(p.Z)) < half) level.Add(t);
        }
        var sill = level.Where(t => t.All(p => p.Y is > 0f and < 1f)).SelectMany(t => t).ToList();
        var below = level.Where(t => t.All(p => p.Y is < 0f and > -2f)).SelectMany(t => t).ToList();
        if (sill.Count == 0 || below.Count == 0) return;
        float floor = below.Max(p => p.Y), left = sill.Min(p => p.Z), right = sill.Max(p => p.Z);
        var body = new StaticBody3D { Name = "Ramps", CollisionLayer = 1, CollisionMask = 3 };
        foreach (int side in new[] { -1, 1 })
        {
            float edge = side * sill.Max(p => p.X * side);
            float High(float z) => sill.Where(p => MathF.Abs(p.Z - z) < .1f).Max(p => p.Y);
            Vector3 World(float x, float y, float z) => foot + ahead * x + Vector3.Up * y + aside * z;
            var corners = new List<Vector3>();
            foreach (float z in new[] { left, right })
                corners.AddRange([World(edge, High(z), z), World(edge, floor - .05f, z), World(edge + side * RampMeters, floor - .05f, z)]);
            body.AddChild(new CollisionShape3D { Shape = new ConvexPolygonShape3D { Points = corners.ToArray(), Margin = 0f } });
        }
        AddChild(body);
        (_foot, _aside, _ahead, _half) = (foot, aside, ahead, half);
        _sill = sill.Max(p => MathF.Abs(p.X));
    }

    /// <summary>
    /// The place in the blood that somebody on the sill runs at, or null. The pillars bulge at the height of an ogre's shoulders and stop
    /// the largest races two meters before the zone line, so beside the pillars being on the sill is enough.
    /// </summary>
    internal Vector3? Reached(Vector3 feet, Vector3 facing)
    {
        if (_sill <= 0f) return null;
        var from = feet - _foot;
        float x = from.Dot(_ahead), z = from.Dot(_aside);
        if (from.Y is < .3f or > 2f || MathF.Abs(x) > _sill + .5f || MathF.Abs(z) > _half || MathF.Abs(z) < _half * .5f || facing.Dot(_ahead) * x >= 0f) return null;
        return feet - _ahead * x;
    }

    public override void _Process(double delta)
    {
        _time += delta;
        if (GetViewport()?.GetCamera3D() is not { } camera || ToLocal(camera.GlobalPosition).DistanceSquaredTo(middle) > Seen * Seen) return;
        float beat = FearPortal.Heart(_time);
        foreach (var material in materials) material.SetShaderParameter("beat", beat);
        foreach (var light in _lights) light.LightEnergy = (.5f + 1.1f * beat) * FireLights.Strength;
    }
}

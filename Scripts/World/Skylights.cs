using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Light that falls in through the skylights of the Hole. EverQuest hung a blue painted funnel below each. This takes the funnels
/// out and puts a bright opening in their place, a beam down to the floor with dust in it, and real light on the rock around it and on
/// what lies below. Only a picture, and each player's game draws its own. docs/reference/skylights.md.
/// </summary>
internal sealed partial class Skylights
{
    // Paineel has the same funnels, but nobody can see them: they were left behind outside of the city.
    private const string Zone = "hole";
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_paglow1$")]
    private static partial Regex Name();

    /// <summary>A side of the map of what a beam meets.</summary>
    private const int Map = 48;
    /// <summary>How much wider a beam gets on each side with every meter it falls.</summary>
    internal const float Spread = .05f;
    private const float Deepest = 90f;

    /// <param name="Half">Half a side of the opening, which is square.</param>
    /// <param name="Deep">How far below it the lowest thing lies that the light reaches.</param>
    /// <param name="Floor">How far below its middle the floor lies.</param>
    internal readonly record struct Opening(Vector3 At, float Half, float Deep, float Floor);

    private int _id = -1;
    private readonly List<FireVolumes.Tri> _funnels = new();

    internal void Register(MaterialMeta meta, string zone)
    {
        if (zone == Zone && Name().IsMatch(meta.Name.Trim().ToLowerInvariant())) _id = meta.Id;
    }

    /// <summary>True when the surface belongs to a funnel and must not be drawn. Called once per cell surface, off the main thread.</summary>
    internal bool Take(MeshSurfaceData s)
    {
        if (_id < 0 || s.MaterialId != _id) return false;
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            _funnels.Add(new(FireVolumes.At(s, s.Indices[i]), FireVolumes.At(s, s.Indices[i + 1]), FireVolumes.At(s, s.Indices[i + 2]), _id));
        return true;
    }

    /// <summary>The upper, narrow end of each funnel: its middle and half its side.</summary>
    internal static List<(Vector3 At, float Half)> Ends(List<FireVolumes.Tri> funnels)
    {
        var ends = new List<(Vector3, float)>();
        foreach (var group in FireVolumes.Touching(funnels))
        {
            var points = group.SelectMany(i => new[] { funnels[i].A, funnels[i].B, funnels[i].C }).ToArray();
            float top = points.Max(p => p.Y);
            // A piece of the zone, as behind character select, may hold only a part of one.
            var end = points.Where(p => p.Y > top - .05f).ToArray();
            Vector3 low = end.Aggregate((a, b) => a.Min(b)), high = end.Aggregate((a, b) => a.Max(b)), size = high - low;
            if (MathF.Min(size.X, size.Z) < 1f || MathF.Max(size.X, size.Z) > MathF.Min(size.X, size.Z) * 1.3f) continue;
            ends.Add(((low + high) * .5f, (size.X + size.Z) * .25f));
        }
        return ends;
    }

    /// <summary>Puts the light into the zone the funnels were taken from. Does nothing in every other zone.</summary>
    internal void Hang(ZoneRenderer zone)
    {
        if (_funnels.Count == 0) return;
        foreach (var (at, half) in Ends(_funnels))
        {
            var (map, deep, floor) = Fall(zone.Walls, at, half);
            zone.AddChild(new Skylight(new Opening(at, half, deep, floor), map));
        }
    }

    /// <summary>
    /// How far the light falls before it meets something, over the whole beam, so that nothing below a ledge is lit. The map goes
    /// by the place within the beam, which widens on its way down.
    /// </summary>
    private static (Image Map, float Deep, float Floor) Fall(ZoneWalls walls, Vector3 at, float half)
    {
        float wide = half + Spread * Deepest;
        var corners = new List<Vector3>();
        walls.Near(new Aabb(at + new Vector3(-wide, -Deepest, -wide), new Vector3(wide * 2, Deepest - .3f, wide * 2)), corners);
        var depth = new float[Map * Map];
        Parallel.For(0, Map * Map, i =>
        {
            float u = ((i % Map + .5f) / Map * 2f - 1f) * half, v = ((i / Map + .5f) / Map * 2f - 1f) * half;
            var from = new Vector3(u, 0f, v);
            var way = new Vector3(u / half * Spread, -1f, v / half * Spread);
            float first = Deepest;
            for (int c = 0; c + 2 < corners.Count; c += 3)
                if (Meets(from, way, corners[c] - at, corners[c + 1] - at, corners[c + 2] - at) is { } far && far > .3f && far < first) first = far;
            depth[i] = first;
        });
        var bytes = new byte[Map * Map * sizeof(float)];
        Buffer.BlockCopy(depth, 0, bytes, 0, bytes.Length);
        // Holes between two triangles would stretch the beam through the floor.
        var sorted = depth.Order().ToArray();
        float deep = sorted[(int)(sorted.Length * .97f)];
        var middle = Enumerable.Range(0, Map * Map).Where(i => Math.Abs(i % Map - Map / 2) < 4 && Math.Abs(i / Map - Map / 2) < 4).Select(i => depth[i]).Order().ToArray();
        return (Image.CreateFromData(Map, Map, false, Image.Format.Rf, bytes), deep, middle[middle.Length / 2]);
    }

    private static float? Meets(Vector3 from, Vector3 way, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 e1 = b - a, e2 = c - a, p = way.Cross(e2);
        float det = e1.Dot(p);
        if (MathF.Abs(det) < 1e-9f) return null;
        var t = from - a;
        float u = t.Dot(p) / det;
        if (u is < -1e-4f or > 1.0001f) return null;
        var q = t.Cross(e1);
        float v = way.Dot(q) / det;
        return v < -1e-4f || u + v > 1.0001f ? null : e2.Dot(q) / det;
    }
}

/// <summary>One skylight. Its light goes out where nobody could see it.</summary>
internal sealed partial class Skylight : Node3D
{
    private const float SeenMeters = 260f, LitMeters = 110f, Fade = 30f;
    private const int Motes = 700;
    private static readonly Color Sky = new(.70f, .85f, 1f);

    internal Skylights.Opening Opening { get; }
    private readonly SpotLight3D _fall;
    private readonly OmniLight3D _near;
    private readonly float _phase, _strong;

    internal Skylight(Skylights.Opening opening, Image map)
    {
        Opening = opening;
        var (at, half, deep, floor) = opening;
        Name = $"Skylight{at.X:0}_{at.Z:0}";
        Position = at;
        _phase = at.X * .7f + at.Z * 1.3f;
        var falls = ImageTexture.CreateFromImage(map);
        ShaderMaterial Look(string file)
        {
            var look = FireVolumes.Material(file);
            look.SetShaderParameter("falls", falls);
            look.SetShaderParameter("wide", half);
            look.SetShaderParameter("deep", deep);
            look.SetShaderParameter("spread", Skylights.Spread);
            look.SetShaderParameter("phase", _phase);
            return look;
        }

        float reach = half + Skylights.Spread * deep;
        var pane = Look("skylight");
        AddChild(new MeshInstance3D { Name = "Pane", Mesh = new PlaneMesh { Size = Vector2.One * half * 1.96f, Orientation = PlaneMesh.OrientationEnum.Y, Material = pane }, Position = Vector3.Down * .02f, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        AddChild(new MeshInstance3D
        {
            Name = "Beam", Mesh = new BoxMesh { Size = new Vector3(reach * 2f, deep, reach * 2f), Material = Look("skylight_beam") }, Position = Vector3.Down * deep * .5f,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        AddChild(new MeshInstance3D
        {
            Name = "Dust", Mesh = Specks(Look("skylight_dust"), (int)at.X), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            CustomAabb = new Aabb(new Vector3(-reach, -deep, -reach), new Vector3(reach * 2f, deep, reach * 2f)),
        });

        // It ends a little below the floor, because it has no shadow and rooms may lie under it.
        float far = floor * 1.25f, angle = Mathf.RadToDeg(MathF.Atan((half + Skylights.Spread * floor) * 1.35f / floor));
        AddChild(_fall = new SpotLight3D
        {
            Name = "Fall", Position = Vector3.Down * .3f, RotationDegrees = new Vector3(-90f, 0f, 0f), LightColor = Sky, SpotRange = far, SpotAttenuation = .25f,
            SpotAngle = Mathf.Clamp(angle, 8f, 60f), SpotAngleAttenuation = .8f, LightSpecular = .3f, ShadowEnabled = false,
            DistanceFadeEnabled = true, DistanceFadeBegin = LitMeters, DistanceFadeLength = Fade,
        });
        AddChild(_near = new OmniLight3D
        {
            Name = "Near", Position = Vector3.Down * half * 1.1f, LightColor = new Color(.6f, .78f, 1f), OmniRange = half * 5f, OmniAttenuation = .9f, LightSpecular = .15f, ShadowEnabled = false,
            DistanceFadeEnabled = true, DistanceFadeBegin = LitMeters, DistanceFadeLength = Fade,
        });
        // As bright on a floor far below as on a near one.
        _strong = 1.7f / (Mathf.Pow(1f - Mathf.Pow(floor / far, 4f), 2f) * Mathf.Pow(floor, -.25f));
        Glow();
    }

    /// <summary>Clouds pass over it. The same as passing() in skylight.gdshaderinc.</summary>
    internal static float Passing(double seconds, float phase) => (float)(.92 + .08 * Math.Sin(seconds * .21 + phase) * Math.Sin(seconds * .083 + phase * 1.7));

    private void Glow()
    {
        float bright = Passing(Time.GetTicksMsec() * .001 % 3600, _phase);
        _fall.LightEnergy = _strong * bright;
        _near.LightEnergy = 1.6f * bright;
    }

    public override void _Process(double delta)
    {
        if (GetViewport()?.GetCamera3D() is not { } camera) return;
        // The nearest point of the beam counts, not the opening high above.
        var eye = ToLocal(camera.GlobalPosition);
        float away = eye.DistanceTo(new Vector3(0f, Mathf.Clamp(eye.Y, -Opening.Deep, 0f), 0f));
        Visible = away < SeenMeters;
        if (Visible) Glow();
    }

    /// <summary>Quads that the shader spreads through the beam and lets drift.</summary>
    private static ArrayMesh Specks(Material material, int seed)
    {
        var dice = new Random(seed);
        var (points, uvs, own, indices) = (new Vector3[Motes * 4], new Vector2[Motes * 4], new float[Motes * 16], new int[Motes * 6]);
        for (int i = 0; i < Motes; i++)
        {
            float[] mine = [(float)dice.NextDouble(), (float)dice.NextDouble(), (float)dice.NextDouble(), (float)dice.NextDouble()];
            for (int k = 0; k < 4; k++)
            {
                uvs[i * 4 + k] = new Vector2(k & 1, k >> 1);
                mine.CopyTo(own, (i * 4 + k) * 4);
            }
            int[] quad = [0, 1, 2, 1, 3, 2];
            for (int k = 0; k < 6; k++) indices[i * 6 + k] = i * 4 + quad[k];
        }
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points;
        arrays[(int)Mesh.ArrayType.TexUV] = uvs;
        arrays[(int)Mesh.ArrayType.Custom0] = own;
        arrays[(int)Mesh.ArrayType.Index] = indices;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, null, null, (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgbaFloat << (int)Mesh.ArrayFormat.FormatCustom0Shift));
        mesh.SurfaceSetMaterial(0, material);
        return mesh;
    }
}

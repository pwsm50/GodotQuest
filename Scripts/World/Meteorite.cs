using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The meteorite in its crater in the Burning Woods. Takes the painted dome out of the zone and puts a smoldering rock in its place:
/// dark crust over glowing cracks, scorched ground, light on the crater, smoke, embers and hot air. Only a picture: the rock is as
/// solid as before, hurts nobody, and each player's game draws its own. docs/reference/meteorite.md.
/// </summary>
internal sealed partial class Meteorite
{
    private const string Zone = "burningwood";
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_met1$")]
    private static partial Regex Name();

    /// <summary>How far from the rock the ground is scorched, in meters.</summary>
    internal const float Scorch = 15f;
    private const int Around = 128, Up = 40, Embers = 420;
    /// <summary>How far the rock goes on below the edge of the painted dome, so that no gap shows over uneven ground.</summary>
    private const float Buried = 5f;

    private int _id = -1;
    private Texture2D? _painted;
    private readonly List<(Vector3 A, Vector3 B, Vector3 C)> _dome = new();

    internal void Register(MaterialMeta meta, Texture2D? painted, string zone)
    {
        // Without its picture the rock stays as the zone has it.
        if (JoinedZones.Holds(zone, Zone) && painted != null && Name().IsMatch(JoinedZones.Bare(meta.Name.Trim().ToLowerInvariant(), zone))) (_id, _painted) = (meta.Id, painted);
    }

    /// <summary>True when the surface belongs to the rock and must not be drawn with the zone. Called once per cell surface, off the main thread.</summary>
    internal bool Take(MeshSurfaceData s)
    {
        if (_id < 0 || s.MaterialId != _id) return false;
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            _dome.Add((FireVolumes.At(s, s.Indices[i]), FireVolumes.At(s, s.Indices[i + 1]), FireVolumes.At(s, s.Indices[i + 2])));
        return true;
    }

    /// <summary>Puts the rock into the zone it was taken from. Does nothing in every other zone.</summary>
    internal void Hang(ZoneRenderer zone)
    {
        if (_dome.Count == 0) return;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        Vector3 low = _dome[0].A, high = low;
        foreach (var (a, b, c) in _dome) (low, high) = (low.Min(a).Min(b).Min(c), high.Max(a).Max(b).Max(c));
        var size = high - low;
        var foot = ((low + high) * .5f) with { Y = low.Y };
        float wide = MathF.Max(size.X, size.Z) * .5f;
        var node = new MeteoriteNode(size.Y) { Name = "Meteorite", Position = foot };

        var (points, normals) = Shape(foot);
        var rock = Molten("meteorite", foot, wide);
        rock.SetShaderParameter("painted", _painted!);
        rock.SetShaderParameter("tall", size.Y);
        node.AddChild(new MeshInstance3D { Name = "Rock", Mesh = Grid(points, normals, rock), Layers = LightShadows.ZoneLayer });

        var around = new Aabb(foot - new Vector3(wide + Scorch, 14f, wide + Scorch), new Vector3(2 * (wide + Scorch), 48f, 2 * (wide + Scorch)));
        var ground = new List<Vector3>();
        zone.Walls.Near(around, ground);
        if (ground.Count > 0)
        {
            var scorch = Molten("meteorite_scorch", foot, wide);
            scorch.SetShaderParameter("reach", Scorch);
            scorch.SetShaderParameter("tall", size.Y);
            scorch.RenderPriority = -1; // below target rings and shadows on the ground
            node.AddChild(new MeshInstance3D { Name = "Scorch", Mesh = Ground(ground, foot, scorch), Layers = LightShadows.ZoneLayer, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        }

        // From above the rock, or the ground, which climbs away from it on all sides, would lie in its own shadow.
        node.Shine(new OmniLight3D
        {
            Name = "Glow", Position = Vector3.Up * size.Y * 1.5f, LightColor = new Color(1f, .33f, .08f), OmniRange = wide * 3.8f, OmniAttenuation = .9f, LightSpecular = .3f,
            DistanceFadeEnabled = true, DistanceFadeBegin = 260f, DistanceFadeLength = 60f, ShadowEnabled = false,
        });

        // One great plume over the top and small ones out of the sides.
        var smoke = FireVolumes.Material("smoke");
        smoke.SetShaderParameter("lit_color", new Vector3(.27f, .245f, .23f));
        smoke.SetShaderParameter("shade_color", new Vector3(.06f, .054f, .052f));
        smoke.SetShaderParameter("under_glow", new Vector3(.55f, .115f, .02f));
        var plume = FireVolumes.UnitBox(smoke);
        node.Smoke(plume, Vector3.Up * size.Y * .55f, new Vector3(wide * .75f, size.Y * 2.9f, wide * .75f));
        for (int i = 0; i < 6; i++)
        {
            var at = points[(int)(Up * (.32f + .13f * (i % 3))), (int)((i + .3f * (i % 2)) * Around / 6f) % Around];
            float big = 3.4f + 1.3f * (i * 7 % 4);
            node.Smoke(plume, at + Vector3.Down * .8f, new Vector3(big, big * 3.6f, big));
        }

        node.Near(new MeshInstance3D
        {
            Name = "Heat", Mesh = FireVolumes.UnitBox(FireVolumes.HotAir()), Position = Vector3.Up * size.Y * .3f, Scale = new Vector3(wide * 1.05f, size.Y * 1.9f, wide * 1.05f),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        node.Near(new MeshInstance3D
        {
            Name = "Embers", Mesh = Specks(points, new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/meteorite_embers.gdshader") }),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, CustomAabb = new Aabb(new Vector3(-wide - 12, -4, -wide - 12), new Vector3(2 * wide + 24, size.Y + 34, 2 * wide + 24)),
        });
        zone.AddChild(node);
        node.BuiltMs = clock.Elapsed.TotalMilliseconds;
    }

    private static ShaderMaterial Molten(string shader, Vector3 foot, float wide)
    {
        var material = new ShaderMaterial { ResourceName = shader, Shader = GD.Load<Shader>($"res://Shaders/{shader}.gdshader") };
        material.SetShaderParameter("plates", LavaSurface.Plates);
        material.SetShaderParameter("clouds", LavaSurface.Clouds);
        material.SetShaderParameter("foot", foot);
        material.SetShaderParameter("wide", wide);
        return material;
    }

    /// <summary>
    /// EverQuest's dome has 80 flat faces, cut into the cells of the zone. This feels its way over it from the middle, rounds the
    /// edges and adds lumps, all within about half a meter of what one stands on. Rows go from the buried edge to the top.
    /// </summary>
    private (Vector3[,] Points, Vector3[,] Normals) Shape(Vector3 foot)
    {
        var from = foot + Vector3.Up * .5f;
        var reach = new float[Up + 1, Around];
        Vector3 Way(int row, int turn)
        {
            float a = turn * MathF.Tau / Around, h = MathF.Max(0, row - 3) * MathF.PI * .5f / (Up - 3);
            return new Vector3(MathF.Cos(a) * MathF.Cos(h), MathF.Sin(h), MathF.Sin(a) * MathF.Cos(h));
        }
        for (int row = 3; row <= Up; row++)
            for (int turn = 0; turn < Around; turn++)
            {
                var way = Way(row, turn);
                foreach (var (a, b, c) in _dome)
                    reach[row, turn] = MathF.Max(reach[row, turn], Hit(from, way, a, b, c));
            }
        // A piece of the zone, as behind character select, may hold only a part of the dome, and a ray can slip between two faces.
        float usual = reach.Cast<float>().Max();
        var lumps = new FastNoiseLite { Seed = 19, Frequency = .11f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 3 };
        var points = new Vector3[Up + 1, Around];
        for (int row = 3; row <= Up; row++)
            for (int turn = 0; turn < Around; turn++)
            {
                float sum = 0, weight = 0;
                for (int dr = -2; dr <= 2; dr++)
                    for (int dt = -3; dt <= 3; dt++)
                    {
                        float r = reach[Math.Clamp(row + dr, 3, Up), (turn + dt + Around) % Around], w = 1f / (1 + dr * dr + dt * dt);
                        if (r <= 0) continue;
                        (sum, weight) = (sum + r * w, weight + w);
                    }
                var way = Way(row, turn);
                float far = weight > 0 ? sum / weight : usual;
                var at = from + way * far;
                points[row, turn] = at - foot + way * (lumps.GetNoise3Dv(at) * .8f - .05f);
            }
        for (int row = 0; row < 3; row++)
            for (int turn = 0; turn < Around; turn++)
                points[row, turn] = points[3, turn] * new Vector3(1 - .02f * (3 - row), 1, 1 - .02f * (3 - row)) + Vector3.Down * Buried * (3 - row) / 3f;

        var normals = new Vector3[Up + 1, Around];
        for (int row = 0; row <= Up; row++)
            for (int turn = 0; turn < Around; turn++)
            {
                var aside = points[row, (turn + 1) % Around] - points[row, (turn + Around - 1) % Around];
                var up = points[Math.Min(row + 1, Up), turn] - points[Math.Max(row - 1, 0), turn];
                var way = up.Cross(aside);
                normals[row, turn] = row == Up || way.LengthSquared() < 1e-8f ? Vector3.Up : way.Normalized();
            }
        return (points, normals);
    }

    /// <summary>How far along the way the triangle lies, or 0. Asked half a million times, too often to call into the engine.</summary>
    private static float Hit(Vector3 from, Vector3 way, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, p = way.Cross(ac);
        float det = ab.Dot(p);
        if (MathF.Abs(det) < 1e-7f) return 0;
        var to = from - a;
        float u = to.Dot(p) / det;
        if (u is < -.0001f or > 1.0001f) return 0;
        var q = to.Cross(ab);
        float v = way.Dot(q) / det;
        return v < -.0001f || u + v > 1.0001f ? 0 : MathF.Max(0, ac.Dot(q) / det);
    }

    private static ArrayMesh Grid(Vector3[,] points, Vector3[,] normals, Material material)
    {
        var corners = new Vector3[(Up + 1) * Around];
        var ways = new Vector3[corners.Length];
        var indices = new List<int>();
        for (int row = 0; row <= Up; row++)
            for (int turn = 0; turn < Around; turn++)
            {
                (corners[row * Around + turn], ways[row * Around + turn]) = (points[row, turn], normals[row, turn]);
                if (row == Up) continue;
                int a = row * Around + turn, b = row * Around + (turn + 1) % Around, c = a + Around, d = b + Around;
                indices.AddRange([a, b, c, b, d, c]);
            }
        return Made(corners, ways, indices.ToArray(), material);
    }

    /// <summary>Triangles in the winding of the bake, which is the reverse of Godot's.</summary>
    private static ArrayMesh Ground(List<Vector3> corners, Vector3 foot, Material material)
    {
        var points = corners.Select(p => p - foot).ToArray();
        var normals = new Vector3[points.Length];
        var indices = new int[points.Length];
        for (int i = 0; i + 2 < points.Length; i += 3)
        {
            normals[i] = normals[i + 1] = normals[i + 2] = (points[i + 1] - points[i]).Cross(points[i + 2] - points[i]).Normalized();
            (indices[i], indices[i + 1], indices[i + 2]) = (i, i + 2, i + 1);
        }
        return Made(points, normals, indices, material);
    }

    private static ArrayMesh Made(Vector3[] points, Vector3[] normals, int[] indices, Material material)
    {
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Index] = indices;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        mesh.SurfaceSetMaterial(0, material);
        return mesh;
    }

    /// <summary>Quads that start on the rock. The shader moves them, so nothing has to be sent each frame.</summary>
    private static ArrayMesh Specks(Vector3[,] rock, Material material)
    {
        var dice = new Random(8);
        var points = new Vector3[Embers * 4];
        var uvs = new Vector2[Embers * 4];
        var own = new float[Embers * 16];
        var indices = new int[Embers * 6];
        for (int i = 0; i < Embers; i++)
        {
            var from = rock[4 + (int)((Up - 6) * MathF.Pow((float)dice.NextDouble(), 1.4f)), dice.Next(Around)];
            float[] mine = [(float)dice.NextDouble(), (float)dice.NextDouble(), (float)dice.NextDouble(), (float)dice.NextDouble()];
            for (int k = 0; k < 4; k++)
            {
                points[i * 4 + k] = from;
                uvs[i * 4 + k] = new Vector2(k & 1, k >> 1);
                mine.CopyTo(own, (i * 4 + k) * 4);
            }
            int[] quad = [0, 1, 2, 1, 3, 2];
            for (int k = 0; k < 6; k++) indices[i * 6 + k] = i * 4 + quad[k];
        }
        var arrays = new Godot.Collections.Array();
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

    /// <summary>The slow swell of the glow, 0 to 1. The same as swell() in meteorite.gdshaderinc without its place.</summary>
    internal static float Swell(double seconds) => (float)(.5 + .32 * Math.Sin(seconds * .55) + .18 * Math.Sin(seconds * 1.27 + 1.3));
}

/// <summary>Lets the light of the rock swell with its glow, and switches off what is too far away to be seen.</summary>
internal sealed partial class MeteoriteNode(float tall) : Node3D
{
    /// <summary>How near the camera has to be for smoke, and for embers and hot air. The haze of the zone hides them beyond.</summary>
    private const float SmokeMeters = 420f, NearMeters = 170f;
    internal double BuiltMs { get; set; }
    private readonly List<MeshInstance3D> _smoke = new(), _near = new();
    private OmniLight3D? _light;
    private double _time;

    internal void Shine(OmniLight3D light) => AddChild(_light = light);

    internal void Smoke(ArrayMesh mesh, Vector3 at, Vector3 size)
    {
        var plume = new MeshInstance3D { Name = $"Smoke{_smoke.Count}", Mesh = mesh, Position = at, Scale = size, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        _smoke.Add(plume);
        AddChild(plume);
    }

    internal void Near(MeshInstance3D part)
    {
        _near.Add(part);
        AddChild(part);
    }

    public override void _Process(double delta)
    {
        _time += delta;
        if (GetViewport()?.GetCamera3D() is not { } camera) return;
        float away = ToLocal(camera.GlobalPosition).DistanceTo(Vector3.Up * tall * .5f);
        foreach (var part in _smoke) part.Visible = away < SmokeMeters;
        foreach (var part in _near) part.Visible = away < NearMeters;
        // By day the zone is bright already, but this is no torch: it still shows then.
        if (_light != null) _light.LightEnergy = (15f + 9f * Meteorite.Swell(_time)) * MathF.Max(FireLights.Strength, .45f);
    }
}

using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The old dragon magic of the Sleeper's Tomb: the orb over the shrine in the Eastern Wastes, the shell over the Sleeper, the crystals over
/// his warders and the Sleeper himself. All of it is only a picture that each player's game draws. What it shows, which warders live and
/// whether he sleeps, follows from the creatures that the server sends anyway, so it is the same for everybody. docs/reference/sleepers-tomb.md.
/// </summary>
internal static class TombMagic
{
    internal const string Tomb = "sleeper", Wastes = "eastwastes";
    internal const int Sleeper = 128094;

    /// <summary>The breath that all of it shares, 0 to 1: seven seconds, in a little faster than out.</summary>
    internal static float Breath(double seconds)
    {
        double x = seconds / 7.0 % 1.0;
        x = x < .42 ? x / .42 * .5 : .5 + (x - .42) / .58 * .5;
        return (float)(.5 - .5 * Math.Cos(x * Math.Tau));
    }

    private static double _now;
    private static ulong _frame;

    /// <summary>The game's own seconds, the same for all who ask in one frame, so everything breathes together, also in a film at a fixed rate.</summary>
    internal static double Now(double delta)
    {
        if (_frame != Engine.GetProcessFrames()) (_frame, _now) = (Engine.GetProcessFrames(), _now + delta);
        return _now;
    }

    internal static ShaderMaterial Look(string shader, int priority = 0)
    {
        var look = FireVolumes.Material(shader);
        look.ResourceName = shader;
        look.RenderPriority = priority;
        return look;
    }

    internal static Vector3 Of(Color c) => new(c.R, c.G, c.B);

    internal static MeshInstance3D Part(string name, Mesh mesh, float sight = 0f) => new()
    {
        Name = name, Mesh = mesh, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Layers = LightShadows.ZoneLayer, VisibilityRangeEnd = sight,
    };

    internal static OmniLight3D Lamp(string name, Color color, float range, float seen) => new()
    {
        Name = name, LightColor = color, OmniRange = range, OmniAttenuation = .8f, LightSpecular = .4f, ShadowEnabled = false,
        DistanceFadeEnabled = true, DistanceFadeBegin = seen, DistanceFadeLength = seen * .25f,
    };

    internal static ArrayMesh Made(Vector3[] points, Vector3[] normals, Vector2[]? uvs, float[]? own, int[] indices, Material look, float[]? second = null)
    {
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        if (uvs != null) arrays[(int)Mesh.ArrayType.TexUV] = uvs;
        long format = 0;
        if (own != null)
        {
            arrays[(int)Mesh.ArrayType.Custom0] = own;
            format = (long)Mesh.ArrayCustomFormat.RgbaFloat << (int)Mesh.ArrayFormat.FormatCustom0Shift;
        }
        arrays[(int)Mesh.ArrayType.Index] = indices;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, null, null, (Mesh.ArrayFormat)format);
        mesh.SurfaceSetMaterial(0, look);
        return mesh;
    }

    /// <summary>Quads for ward_motes.gdshader, which moves them on the graphics card.</summary>
    internal static MeshInstance3D Motes(string name, int count, float wide, float tall, float sight, ShaderMaterial look)
    {
        var dice = new Random(count);
        var points = new Vector3[count * 4];
        var uvs = new Vector2[count * 4];
        var own = new float[count * 16];
        var indices = new int[count * 6];
        for (int i = 0; i < count; i++)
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
        look.SetShaderParameter("tall", tall);
        look.SetShaderParameter("sight", sight);
        var part = Part(name, Made(points, [.. points.Select(_ => Vector3.Up)], uvs, own, indices, look), sight + wide);
        part.CustomAabb = new Aabb(new Vector3(-wide - 1, MathF.Min(0, tall) - 1, -wide - 1), new Vector3(2 * wide + 2, MathF.Abs(tall) + 2, 2 * wide + 2));
        return part;
    }

    /// <summary>A ribbon along the points for ward_wisp.gdshader, which turns it to the eye.</summary>
    internal static MeshInstance3D Ribbon(string name, IReadOnlyList<Vector3> path, float seed, float wide, float sight, ShaderMaterial look)
    {
        var points = new Vector3[path.Count * 2];
        var ways = new Vector3[points.Length];
        var uvs = new Vector2[points.Length];
        var own = new float[points.Length * 4];
        var indices = new List<int>();
        var box = new Aabb(path[0], Vector3.Zero);
        for (int i = 0; i < path.Count; i++)
        {
            var way = (path[Math.Min(i + 1, path.Count - 1)] - path[Math.Max(i - 1, 0)]).Normalized();
            box = box.Expand(path[i]);
            for (int k = 0; k < 2; k++)
            {
                int at = i * 2 + k;
                (points[at], ways[at], uvs[at], own[at * 4]) = (path[i], way, new Vector2(k, i / (path.Count - 1f)), seed);
            }
            if (i > 0) indices.AddRange([i * 2 - 2, i * 2 - 1, i * 2, i * 2 - 1, i * 2 + 1, i * 2]);
        }
        var part = Part(name, Made(points, ways, uvs, own, [.. indices], look), sight);
        part.CustomAabb = box.Grow(wide + 2f);
        return part;
    }
}

/// <summary>Tells the crystals and the shell in the tomb which warders live and whether the Sleeper sleeps. Looks twice a second.</summary>
/// <param name="known">False while a server has not told yet which creatures live.</param>
internal sealed partial class WardWatch(ContentRuntime creatures, WardCrystalsNode? crystals, WardDomeNode? dome, Func<bool> known) : Node
{
    /// <summary>Which of the four warders live, in the order of <see cref="WardCrystals.Warders"/>.</summary>
    internal bool[] Living { get; } = [true, true, true, true];
    internal bool Sleeps { get; private set; } = true;
    /// <summary>How long after the creatures have come nothing fades, in seconds: whoever arrives finds the tomb as it is.</summary>
    private const double Settles = 2;
    private double _wait, _here;

    public override void _Process(double delta)
    {
        if (!known()) { _here = 0; return; }
        _here += delta;
        if ((_wait -= delta) > 0) return;
        _wait = .5;
        Look();
    }

    internal void Look()
    {
        Array.Clear(Living);
        Sleeps = false;
        foreach (var npc in creatures.Npcs)
        {
            if (!npc.IsAlive) continue;
            int type = npc.Def.NpcTypeId;
            if (type == TombMagic.Sleeper) Sleeps |= SleeperLook.IsAsleep(npc.Def);
            else if (Array.FindIndex(WardCrystals.Warders, w => w.Type == type) is >= 0 and var which) Living[which] = true;
        }
        crystals?.Show(Living, Sleeps, _here < Settles);
        dome?.Show(Living.Count(l => l), Sleeps, _here < Settles);
    }
}

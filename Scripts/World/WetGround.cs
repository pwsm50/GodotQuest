using Godot;

namespace CampCheck.World;

/// <summary>
/// Puddles and running water on the ground of a zone. It is a second, thin skin over what looks up to the sky, made when it
/// first rains and hidden while everything is dry.
/// </summary>
internal sealed partial class WetGround : Node3D
{
    private readonly Vector3[][] _ground;
    private readonly Vector3[] _pools;
    private readonly ShaderMaterial _look = new() { Shader = GD.Load<Shader>("res://Shaders/wet_ground.gdshader"), RenderPriority = -10 };
    private Task<(ArrayMesh[] Meshes, ImageTexture Cover)>? _work;
    private readonly MeshInstance3D _sample;
    private readonly bool _clear;
    private bool _built;

    internal bool Built => _built;

    internal WetGround(ZoneRenderer zone, (float R, float G, float B)? color)
    {
        (Name, _ground, _pools) = ("WetGround", zone.Ground, zone.Pools);
        // A speck that is never seen. It makes the graphics driver prepare the shader while the zone loads, which would
        // otherwise hold the first rain up for a third of a second.
        AddChild(_sample = Piece(Skin([Vector3.Zero, new(.001f, 0, 0), new(0, 0, .001f)])));
        _sample.ExtraCullMargin = 16384f;
        _clear = color == null;
        if (color is not { } own) return;
        _look.SetShaderParameter("water_color", new Color(own.R * .5f, own.G, own.B));
        _look.SetShaderParameter("thickness", .5f);
    }

    private MeshInstance3D Piece(ArrayMesh mesh) => new() { Mesh = mesh, MaterialOverride = _look, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };

    /// <param name="wet">How much rain lies on the ground, from 0 to 1.</param>
    /// <param name="rain">How hard it rains, from 0 to 1.</param>
    internal void Show(RoofMap? cover, Texture2D noise, SkyLook sky, float wet, float rain)
    {
        if (_built) Visible = wet > .01f;
        if (wet <= 0f || cover == null) return;
        if (!_built)
        {
            _work ??= EngineWork.Run(() => (_ground.AsParallel().Select(Skin).ToArray(), cover.With(_pools)));
            if (!_work.IsCompletedSuccessfully) return;
            var (meshes, texture) = _work.Result;
            foreach (var mesh in meshes) AddChild(Piece(mesh));
            _sample.QueueFree();
            _look.SetShaderParameter("cover_tex", texture);
            _look.SetShaderParameter("cover_from", cover.From);
            _look.SetShaderParameter("cover_size", cover.Size);
            _look.SetShaderParameter("noise_tex", noise);
            (_built, _work, Visible) = (true, null, wet > .01f);
        }
        _look.SetShaderParameter("wet", wet);
        _look.SetShaderParameter("rain", rain);
        Vector3 low = Linear(sky.Horizon), high = Linear(sky.Top);
        _look.SetShaderParameter("sky_low", low);
        _look.SetShaderParameter("sky_high", high);
        _look.SetShaderParameter("sun_dir", -sky.Shine.Normalized());
        // Behind the clouds of any rain there is no sun to glint.
        _look.SetShaderParameter("sun_light", _clear ? Linear(sky.ShineColor) * sky.ShineEnergy * Mathf.Max(0f, 1f - 3f * rain) : Vector3.Zero);
        // The same light that Godot gives level ground: from the air, from the sky, and from the sun or moon.
        _look.SetShaderParameter("light", Linear(sky.Ambient).Lerp((low + high) * .5f, sky.AmbientSky) * sky.AmbientEnergy + Linear(sky.ShineColor) * sky.ShineEnergy * Mathf.Max(0f, -sky.Shine.Y));

        static Vector3 Linear(Color color) => color.SrgbToLinear() is var c ? new(c.R, c.G, c.B) : default;
    }

    /// <summary>One normal for each point, the mean of the triangles around it, so that a flat place turns into a slope without an edge.</summary>
    private static ArrayMesh Skin(Vector3[] corners)
    {
        var known = new Dictionary<Vector3, int>();
        var (points, normals) = (new List<Vector3>(), new List<Vector3>());
        var order = new int[corners.Length];
        for (int i = 0; i < corners.Length; i += 3)
        {
            var way = (corners[i + 2] - corners[i]).Cross(corners[i + 1] - corners[i]);
            for (int k = i; k < i + 3; k++)
            {
                if (!known.TryGetValue(corners[k], out int at))
                {
                    known[corners[k]] = at = points.Count;
                    points.Add(corners[k]);
                    normals.Add(Vector3.Zero);
                }
                normals[at] += way;
                order[k] = at;
            }
        }
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = normals.Select(n => n.Normalized()).ToArray();
        arrays[(int)Mesh.ArrayType.Index] = order;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}

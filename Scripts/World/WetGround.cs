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
    private bool _built;

    internal bool Built => _built;

    internal WetGround(ZoneRenderer zone, (float R, float G, float B)? color)
    {
        (Name, _ground, _pools, Visible) = ("WetGround", zone.Ground, zone.Pools, false);
        if (color is not { } own) return;
        _look.SetShaderParameter("water_color", new Color(own.R * .5f, own.G, own.B));
        _look.SetShaderParameter("thickness", .5f);
    }

    /// <param name="wet">How much rain lies on the ground, from 0 to 1.</param>
    /// <param name="rain">How hard it rains, from 0 to 1.</param>
    internal void Show(RoofMap? cover, Texture2D noise, float wet, float rain)
    {
        Visible = wet > .01f && _built;
        if (wet <= 0f || cover == null) return;
        if (!_built)
        {
            _work ??= EngineWork.Run(() => (_ground.AsParallel().Select(Skin).ToArray(), cover.With(_pools)));
            if (!_work.IsCompletedSuccessfully) return;
            var (meshes, texture) = _work.Result;
            foreach (var mesh in meshes) AddChild(new MeshInstance3D { Mesh = mesh, MaterialOverride = _look, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            _look.SetShaderParameter("cover_tex", texture);
            _look.SetShaderParameter("cover_from", cover.From);
            _look.SetShaderParameter("cover_size", cover.Size);
            _look.SetShaderParameter("noise_tex", noise);
            (_built, _work, Visible) = (true, null, wet > .01f);
        }
        _look.SetShaderParameter("wet", wet);
        _look.SetShaderParameter("rain", rain);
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
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = normals.Select(n => n.Normalized()).ToArray();
        arrays[(int)Mesh.ArrayType.Index] = order;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}

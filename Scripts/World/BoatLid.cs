using Godot;

namespace CampCheck.World;

/// <summary>
/// Keeps the sea out of a small boat. Its floor lies a hand's breadth or less from the surface, which runs on through the hull. An
/// invisible sheet across the inside marks the picture (the stencil), and water.gdshader draws nothing there.
/// </summary>
internal static class BoatLid
{
    private static ShaderMaterial? _look;

    /// <param name="hull">Triangles of the hull, in metres around the boat's own middle.</param>
    /// <param name="height">A little over the waterline, and below the lowest part of the rim.</param>
    /// <returns>Null when the hull does not reach that height.</returns>
    internal static MeshInstance3D? Over(IReadOnlyList<Vector3> hull, float height)
    {
        var cut = new List<Vector2>();
        for (int i = 0; i + 2 < hull.Count; i += 3)
            for (int k = 0; k < 3; k++)
            {
                Vector3 a = hull[i + k], b = hull[i + (k + 1) % 3];
                if (a.Y > height == b.Y > height) continue;
                Vector3 at = a.Lerp(b, (height - a.Y) / (b.Y - a.Y));
                cut.Add(new Vector2(at.X, at.Z));
            }
        if (cut.Count < 3) return null;
        // The boats are rounded outward everywhere, so this is the outline of the hull. It lies within the planks and is not seen past them.
        Vector2[] rim = Geometry2D.ConvexHull(cut.ToArray());
        if (rim.Length < 4) return null;
        var points = rim.Take(rim.Length - 1).Select(p => new Vector3(p.X, height, p.Y)).ToArray();
        var data = new Godot.Collections.Array();
        data.Resize((int)Mesh.ArrayType.Max);
        data[(int)Mesh.ArrayType.Vertex] = points;
        data[(int)Mesh.ArrayType.Index] = Enumerable.Range(1, points.Length - 2).SelectMany(i => new[] { 0, i, i + 1 }).ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, data);
        // Before the water: the sheet of waves has priority -1 and flat water 0.
        _look ??= new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/boat_lid.gdshader"), RenderPriority = -2 };
        return new MeshInstance3D { Name = "Lid", Mesh = mesh, MaterialOverride = _look, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
    }
}

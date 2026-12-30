using Godot;

namespace CampCheck.World;

/// <summary>
/// The triangles of a model's mesh and the bones that move them, kept in ordinary memory. Asking Godot for them again
/// makes it wait for the graphics card, 10 ms and more for every mesh, so nothing may do that while the game is running.
/// </summary>
internal sealed class BodyShape
{
    internal readonly record struct Surface(Vector3[] Points, int[] Corners, int[] Bones, float[] Weights);

    internal readonly List<Surface> Surfaces = new();
    private Transform3D[] _pose = [];
    private Vector3[] _moved = [];

    /// <summary>Reads the mesh back from the graphics card. Slow, so do it while loading.</summary>
    internal static BodyShape Read(Mesh mesh)
    {
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        var shape = new BodyShape();
        for (int i = 0; i < mesh.GetSurfaceCount(); i++)
        {
            if (mesh is ArrayMesh made && made.SurfaceGetPrimitiveType(i) != Mesh.PrimitiveType.Triangles) continue;
            using var arrays = mesh.SurfaceGetArrays(i);
            Variant points = arrays[(int)Mesh.ArrayType.Vertex], corners = arrays[(int)Mesh.ArrayType.Index];
            Variant bones = arrays[(int)Mesh.ArrayType.Bones], weights = arrays[(int)Mesh.ArrayType.Weights];
            bool moves = bones.VariantType != Variant.Type.Nil && weights.VariantType != Variant.Type.Nil;
            var at = points.AsVector3Array();
            shape.Surfaces.Add(new(at, corners.VariantType == Variant.Type.Nil ? Enumerable.Range(0, at.Length).ToArray() : corners.AsInt32Array(),
                moves ? bones.AsInt32Array() : [], moves ? weights.AsFloat32Array() : []));
        }
        Interlocked.Increment(ref _read);
        Interlocked.Add(ref _ticks, System.Diagnostics.Stopwatch.GetTimestamp() - start);
        return shape;
    }
    private static long _read, _ticks;
    /// <summary>How many meshes were read back so far, and how long that took in all threads together.</summary>
    internal static (long Meshes, double Seconds) ReadSoFar => (_read, _ticks / (double)System.Diagnostics.Stopwatch.Frequency);

    /// <summary>Where the surface's points are drawn right now, in the part's own space. The next call reuses the array.</summary>
    internal ReadOnlySpan<Vector3> Posed(MeshInstance3D part, in Surface surface)
    {
        var points = surface.Points;
        if (part.Skin == null || surface.Bones.Length == 0 || surface.Weights.Length != surface.Bones.Length
            || part.GetSkinReference()?.GetSkeleton() is not { IsValid: true } skeleton) return points;
        // These are the bones as drawn, with swings and instruments. Skeleton3D only gives them without.
        int count = RenderingServer.SkeletonGetBoneCount(skeleton);
        if (_pose.Length < count) _pose = new Transform3D[count];
        for (int i = 0; i < count; i++) _pose[i] = RenderingServer.SkeletonBoneGetTransform(skeleton, i);
        if (_moved.Length < points.Length) _moved = new Vector3[points.Length];
        int stride = surface.Bones.Length / points.Length;
        for (int i = 0; i < points.Length; i++)
        {
            var point = Vector3.Zero;
            for (int k = i * stride; k < (i + 1) * stride; k++)
            {
                float weight = surface.Weights[k];
                if (weight > 0 && surface.Bones[k] < count) point += _pose[surface.Bones[k]] * points[i] * weight;
            }
            _moved[i] = point;
        }
        return _moved.AsSpan(0, points.Length);
    }
}

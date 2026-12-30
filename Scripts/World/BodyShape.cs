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
    private static Transform3D[] _pose = [];
    private static (Rid Skeleton, ulong Frame) _posed;
    private Vector3[] _moved = [];

    // A sword is the same mesh in every hand. The entry goes when nobody uses the shape any more.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<ulong, WeakReference<BodyShape>> Known = new();

    /// <summary>The shape of a mesh, read only when nothing in the game has it yet.</summary>
    internal static BodyShape Of(Mesh mesh)
    {
        ulong id = mesh.GetInstanceId();
        if (Known.TryGetValue(id, out var known) && known.TryGetTarget(out var there)) return there;
        var shape = Read(mesh);
        Keep(id, shape);
        return shape;
    }

    private static void Keep(ulong id, BodyShape shape)
    {
        Known[id] = new(shape);
        if (Known.Count % 500 == 0) foreach (var (old, held) in Known) if (!held.TryGetTarget(out _)) Known.TryRemove(old, out _);
    }

    private const int FileKind = 0x31485342;

    /// <summary>Takes the shapes of a model's meshes from a file, or reads them and writes it.</summary>
    internal static BodyShape[] Stored(string path, IReadOnlyList<Mesh> meshes, bool anew)
    {
        var shapes = anew ? null : Load(path, meshes);
        if (shapes == null)
        {
            shapes = meshes.Select(Read).ToArray();
            Save(path, shapes);
        }
        for (int i = 0; i < shapes.Length; i++) Keep(meshes[i].GetInstanceId(), shapes[i]);
        return shapes;
    }

    private static BodyShape[]? Load(string path, IReadOnlyList<Mesh> meshes)
    {
        if (!File.Exists(path)) return null;
        try
        {
            using var file = new BinaryReader(new System.IO.Compression.DeflateStream(new BufferedStream(File.OpenRead(path), 1 << 16), System.IO.Compression.CompressionMode.Decompress));
            if (file.ReadInt32() != FileKind || file.ReadInt32() != meshes.Count) return null;
            var shapes = new BodyShape[meshes.Count];
            for (int m = 0; m < shapes.Length; m++)
            {
                shapes[m] = new();
                int count = file.ReadInt32(), triangles = Triangles(meshes[m]).Count();
                if (count != triangles) return null;
                for (int i = 0; i < count; i++) shapes[m].Surfaces.Add(new(Take<Vector3>(), Take<int>(), Take<int>(), Take<float>()));
            }
            return shapes;

            T[] Take<T>() where T : unmanaged
            {
                var all = new T[file.ReadInt32()];
                file.BaseStream.ReadExactly(System.Runtime.InteropServices.MemoryMarshal.AsBytes(all.AsSpan()));
                return all;
            }
        }
        catch (Exception problem) when (problem is IOException or UnauthorizedAccessException or InvalidDataException or OverflowException or OutOfMemoryException) { return null; }
    }

    private static void Save(string path, BodyShape[] shapes)
    {
        // Another game or thread may write the same one at this moment.
        string part = $"{path}.{System.Environment.ProcessId}_{System.Environment.CurrentManagedThreadId}.part";
        try
        {
            using (var file = new BinaryWriter(new System.IO.Compression.DeflateStream(File.Create(part), System.IO.Compression.CompressionLevel.Fastest)))
            {
                file.Write(FileKind);
                file.Write(shapes.Length);
                foreach (var shape in shapes)
                {
                    file.Write(shape.Surfaces.Count);
                    foreach (var (points, corners, bones, weights) in shape.Surfaces) { Put(points); Put(corners); Put(bones); Put(weights); }
                }

                void Put<T>(T[] all) where T : unmanaged
                {
                    file.Write(all.Length);
                    file.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(all.AsSpan()));
                }
            }
            File.Move(part, path, true);
        }
        catch (Exception problem) when (problem is IOException or UnauthorizedAccessException) { try { File.Delete(part); } catch (IOException) { } }
    }

    private static IEnumerable<int> Triangles(Mesh mesh)
        => Enumerable.Range(0, mesh.GetSurfaceCount()).Where(i => mesh is not ArrayMesh made || made.SurfaceGetPrimitiveType(i) == Mesh.PrimitiveType.Triangles);

    /// <summary>Reads the mesh back from the graphics card. Slow, so do it while loading.</summary>
    internal static BodyShape Read(Mesh mesh) => Pace.Share("read back", () => ReadBack(mesh));

    private static BodyShape ReadBack(Mesh mesh)
    {
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        var shape = new BodyShape();
        foreach (int i in Triangles(mesh))
        {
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
        // Each question waits for the thread that draws, so once for all surfaces and parts of a body.
        var now = (skeleton, Engine.GetProcessFrames());
        if (_posed != now)
        {
            _pose = new Transform3D[RenderingServer.SkeletonGetBoneCount(skeleton)];
            for (int i = 0; i < _pose.Length; i++) _pose[i] = RenderingServer.SkeletonBoneGetTransform(skeleton, i);
            _posed = now;
        }
        int count = _pose.Length;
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

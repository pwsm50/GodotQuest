using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Makes the trunks solid that EverQuest's files leave out of a zone's walls: most trees since Kunark, and a few posts, totems,
/// fences and crates. They are found in the extracted zone file and kept beside the prepared zone, so that a server without
/// that file has them too. docs/reference/solid-trees.md
/// </summary>
internal static partial class ZoneTrunks
{
    internal const string FileName = "trunks.bin";
    // Goes up when other things become solid. Raise Wire.Protocol with it: game and server need the same walls.
    private const int Version = 2;

    /// <summary>A trunk thinner than this is a bush. In meters, at chest height.</summary>
    private const float Thin = .25f;
    /// <summary>What begins higher than this above the foot stays open. Nobody gets there, and it would double the walls of a jungle.</summary>
    private const float Reach = 15f;
    /// <summary>Corners and middles closer than this are the same, in meters.</summary>
    private const float Same = .05f;

    /// <summary>Where something solid stands, for finding a way out of it.</summary>
    /// <param name="Radius">Half its width at chest height. 0 for a fence or a post, which nobody can be in.</param>
    /// <param name="Low">Its lowest corner.</param>
    /// <param name="High">Its highest.</param>
    internal readonly record struct Trunk(Vector2 Middle, float Radius, float Low, float High);

    [GeneratedRegex(@"plant|plnt|grass|fern|reed|clawplt|clmpplt")] private static partial Regex Bush();
    [GeneratedRegex(@"^tiki\d*$|^post\d*$|lightpole|^electmonu|fence|gstone\d|crate\d|barrel\d")] private static partial Regex OtherThing();
    [GeneratedRegex(@"\.\d+$")] private static partial Regex Number();

    /// <summary>Whether a model is solid where EverQuest forgot it: the parts of it that have no holes in their pictures.</summary>
    internal static bool IsHard(string model, out bool tree)
    {
        string name = model.ToLowerInvariant();
        tree = ZoneTrees.IsTree(name) && !Bush().IsMatch(name);
        return tree || OtherThing().IsMatch(name);
    }

    /// <summary>The ground and walls of a zone together with its trunks.</summary>
    internal static float[] With(string folder, ZoneCacheMeta meta, float[] ground) => Of(folder, meta, ground) is { Count: > 0 } things ? [.. ground, .. things.SelectMany(t => t.Faces)] : ground;

    /// <summary>Looks for the trunks of a prepared zone and keeps them there, for a server that gets a copy.</summary>
    internal static void Prepare(string folder, ZoneCacheMeta meta) => Of(folder, meta, ZoneBinary.ReadCollision(File.ReadAllBytes(Path.Combine(folder, meta.Collision.File))));

    /// <summary>Where the trunks of a zone stand, to get somebody out of one. Empty until its walls have been read once.</summary>
    internal static Trunk[] In(string folder, ZoneCacheMeta meta)
    {
        try
        {
            using var from = new BinaryReader(File.OpenRead(Path.Combine(folder, FileName)));
            if (from.ReadInt32() != Version) return [];
            from.ReadInt64();
            if (from.ReadInt32() != meta.Collision.Triangles * 9) return [];
            var trunks = new Trunk[from.ReadInt32()];
            from.BaseStream.ReadExactly(MemoryMarshal.AsBytes(trunks.AsSpan()));
            return trunks;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OverflowException or ArgumentException) { return []; }
    }

    private static readonly System.Threading.Lock Looking = new();

    /// <summary>The triangles of each trunk, in meters.</summary>
    private static List<(Trunk Where, float[] Faces)> Of(string folder, ZoneCacheMeta meta, float[] ground)
    {
        // Two parts of the game may ask for the same zone at once.
        lock (Looking)
        {
            try
            {
                string? source = ZoneTrees.SourceOf(meta);
                string kept = Path.Combine(folder, FileName);
                long stamp = source == null ? 0 : new FileInfo(source).Length;
                if (Load(kept, stamp, ground.Length) is { } known) return known;
                if (source == null)
                {
                    GD.PushWarning($"EverQuest: {meta.ZoneCode} has no {FileName}, so its trees may not be solid. Run server-files.cmd again and copy the folder to the server.");
                    return [];
                }
                var found = Search(source, meta.UnitScale, ground, meta.LeftOut);
                Keep(kept, stamp, ground.Length, found);
                return found;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException or KeyNotFoundException or InvalidOperationException or ArgumentException)
            {
                GD.PushWarning($"EverQuest: the trees of {meta.ZoneCode} are not solid: {ex.Message}");
                return [];
            }
        }
    }

    private static List<(Trunk Where, float[] Faces)> Search(string file, float unitScale, float[] ground, List<LeftOutMeta> leftOut)
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(file));
        var root = doc.RootElement;
        var meshes = root.GetProperty("meshes").EnumerateArray().ToArray();
        static Vector3I Spot(Vector3 p) => new(Mathf.RoundToInt(p.X * 50f), Mathf.RoundToInt(p.Y * 50f), Mathf.RoundToInt(p.Z * 50f));
        var gone = leftOut.Select(o => (o.Model.ToLowerInvariant(), Spot(new Vector3(o.X, o.Y, o.Z) * unitScale))).ToHashSet();
        var placed = new Dictionary<string, (int Mesh, bool Tree, List<Transform3D> At)>(StringComparer.OrdinalIgnoreCase);
        foreach (var node in root.GetProperty("nodes").EnumerateArray())
        {
            if (!node.TryGetProperty("mesh", out var index)) continue;
            string name = (meshes[index.GetInt32()].TryGetProperty("name", out var called) ? called.GetString() : null) ?? (node.TryGetProperty("name", out called) ? called.GetString() : null) ?? "";
            name = Number().Replace(name, "");
            if (!IsHard(name, out bool tree)) continue;
            var place = ZoneTrees.Place(node, unitScale);
            if (gone.Contains((name.ToLowerInvariant(), Spot(place.Origin)))) continue;
            if (!placed.TryGetValue(name, out var all)) placed[name] = all = (index.GetInt32(), tree, []);
            all.At.Add(place);
        }
        if (placed.Count == 0) return [];

        // The middle of every triangle that is solid already.
        var solid = new HashSet<(int, int, int)>(ground.Length / 9);
        var faces = MemoryMarshal.Cast<float, Vector3>(ground.AsSpan());
        for (int i = 0; i + 2 < faces.Length; i += 3) solid.Add(Key((faces[i] + faces[i + 1] + faces[i + 2]) / 3f));

        var accessors = root.GetProperty("accessors").EnumerateArray().ToArray();
        var views = root.GetProperty("bufferViews").EnumerateArray().ToArray();
        var materials = root.TryGetProperty("materials", out var list) ? list.EnumerateArray().ToArray() : [];
        // A joined zone keeps its corners in the files of the zones it is made of.
        var known = new Dictionary<int, byte[]>();
        byte[] Data(JsonElement accessor)
        {
            int buffer = views[accessor.GetProperty("bufferView").GetInt32()].TryGetProperty("buffer", out var which) ? which.GetInt32() : 0;
            return known.TryGetValue(buffer, out var bytes) ? bytes
                : known[buffer] = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(file)!, Uri.UnescapeDataString(root.GetProperty("buffers")[buffer].GetProperty("uri").GetString()!)));
        }
        var found = new List<(Trunk, float[])>();
        foreach (var (mesh, tree, at) in placed.Values)
        {
            var shape = new List<Vector3>();
            foreach (var part in meshes[mesh].GetProperty("primitives").EnumerateArray())
            {
                // Leaves, and roots that are only a picture, have holes.
                if (part.TryGetProperty("material", out var material) && materials[material.GetInt32()].TryGetProperty("alphaMode", out var mode) && mode.GetString() != "OPAQUE") continue;
                var places = accessors[part.GetProperty("attributes").GetProperty("POSITION").GetInt32()];
                var points = Points(places, views, Data(places));
                if (part.TryGetProperty("indices", out var corners)) shape.AddRange(Numbers(accessors[corners.GetInt32()], views, Data(accessors[corners.GetInt32()])).Select(c => points[c]));
                else shape.AddRange(points);
            }
            if (shape.Count < 3 || IsSolid(shape, at, solid)) continue;
            foreach (var place in at)
            {
                var corners = shape.Select(p => place * p).ToArray();
                var where = Stand(corners, place.Origin.Y);
                if (tree && where.Radius * 2f < Thin) continue;
                var kept = new List<float>(corners.Length * 3);
                for (int i = 0; i + 2 < corners.Length; i += 3)
                {
                    var (a, b, c) = (corners[i], corners[i + 1], corners[i + 2]);
                    if (Math.Min(a.Y, Math.Min(b.Y, c.Y)) > place.Origin.Y + Reach) continue;
                    kept.AddRange([a.X, a.Y, a.Z, b.X, b.Y, b.Z, c.X, c.Y, c.Z]);
                }
                if (kept.Count > 0) found.Add((tree ? where : where with { Radius = 0f }, [.. kept]));
            }
        }
        return found;
    }

    /// <summary>
    /// Whether EverQuest made this model solid, at least in part. Then it says itself what is open. A few places are enough to
    /// tell, and one alone is not, because an object that was there twice is solid only once.
    /// </summary>
    private static bool IsSolid(List<Vector3> shape, List<Transform3D> at, HashSet<(int, int, int)> solid)
    {
        int seen = 0, all = 0;
        for (int k = 0, step = Math.Max(1, at.Count / 8); k < at.Count; k += step)
            for (int i = 0; i + 2 < shape.Count; i += 3, all++)
                if (Knows(solid, at[k] * ((shape[i] + shape[i + 1] + shape[i + 2]) / 3f))) seen++;
        return seen * 20 > all;
    }

    /// <summary>Where a trunk is and how wide, a meter above its foot, or a little above its lower end where it hangs higher.</summary>
    private static Trunk Stand(Vector3[] corners, float foot)
    {
        float bottom = corners.Min(c => c.Y), height = Math.Max(foot + 1f, bottom + .3f);
        Vector2 least = new(float.MaxValue, float.MaxValue), most = new(float.MinValue, float.MinValue);
        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 a = corners[i], b = corners[i % 3 == 2 ? i - 2 : i + 1];
            if ((a.Y - height) * (b.Y - height) >= 0f) continue;
            var p = a.Lerp(b, (height - a.Y) / (b.Y - a.Y));
            (least, most) = (least.Min(new Vector2(p.X, p.Z)), most.Max(new Vector2(p.X, p.Z)));
        }
        return most.X < least.X ? default : new Trunk((least + most) / 2f, Math.Max(most.X - least.X, most.Y - least.Y) / 2f, bottom, corners.Max(c => c.Y));
    }

    private static (int, int, int) Key(Vector3 p) => (Mathf.FloorToInt(p.X / Same), Mathf.FloorToInt(p.Y / Same), Mathf.FloorToInt(p.Z / Same));

    // Rounding may put the same middle into the box beside it.
    private static bool Knows(HashSet<(int, int, int)> solid, Vector3 p)
    {
        const float off = Same * .2f;
        var (low, high) = (Key(p - Vector3.One * off), Key(p + Vector3.One * off));
        for (int x = low.Item1; x <= high.Item1; x++)
            for (int y = low.Item2; y <= high.Item2; y++)
                for (int z = low.Item3; z <= high.Item3; z++)
                    if (solid.Contains((x, y, z))) return true;
        return false;
    }

    private static (int Start, int Step, int Count) Span(JsonElement accessor, JsonElement[] views, int size)
    {
        static int Whole(JsonElement of, string name, int otherwise) => of.TryGetProperty(name, out var value) ? value.GetInt32() : otherwise;
        var view = views[accessor.GetProperty("bufferView").GetInt32()];
        return (Whole(view, "byteOffset", 0) + Whole(accessor, "byteOffset", 0), Whole(view, "byteStride", size), accessor.GetProperty("count").GetInt32());
    }

    private static Vector3[] Points(JsonElement accessor, JsonElement[] views, byte[] data)
    {
        if (accessor.GetProperty("componentType").GetInt32() != 5126) throw new InvalidDataException("corners that are no floats");
        var (start, step, count) = Span(accessor, views, 12);
        return Enumerable.Range(0, count).Select(i => MemoryMarshal.Read<Vector3>(data.AsSpan(start + i * step, 12))).ToArray();
    }

    private static int[] Numbers(JsonElement accessor, JsonElement[] views, byte[] data)
    {
        int size = accessor.GetProperty("componentType").GetInt32() switch { 5121 => 1, 5123 => 2, 5125 => 4, var other => throw new InvalidDataException($"corner numbers of type {other}") };
        var (start, step, count) = Span(accessor, views, size);
        return Enumerable.Range(0, count).Select(i => size == 1 ? data[start + i * step] : size == 2 ? BitConverter.ToUInt16(data, start + i * step) : BitConverter.ToInt32(data, start + i * step)).ToArray();
    }

    private static void Keep(string file, long stamp, int ground, List<(Trunk Where, float[] Faces)> found)
    {
        try
        {
            // Two programs may do this at once, and nobody may read half a file.
            string draft = $"{file}.{System.Environment.ProcessId}.{System.Environment.CurrentManagedThreadId}.tmp";
            using (var to = new BinaryWriter(File.Create(draft)))
            {
                to.Write(Version);
                to.Write(stamp);
                to.Write(ground);
                to.Write(found.Count);
                to.Write(MemoryMarshal.AsBytes(found.Select(f => f.Where).ToArray().AsSpan()));
                foreach (var (_, thing) in found)
                {
                    to.Write(thing.Length);
                    to.Write(MemoryMarshal.AsBytes(thing.AsSpan()));
                }
            }
            File.Move(draft, file, true);
        }
        // Then they are looked up again next time.
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: {Path.GetFileName(file)} was not kept: {ex.Message}"); }
    }

    private static List<(Trunk Where, float[] Faces)>? Load(string file, long stamp, int ground)
    {
        if (!File.Exists(file)) return null;
        try
        {
            using var from = new BinaryReader(new MemoryStream(File.ReadAllBytes(file)));
            // Without the extracted file, as on a server, what was found before still holds.
            if (from.ReadInt32() != Version || from.ReadInt64() is var made && stamp != 0 && made != stamp || from.ReadInt32() != ground) return null;
            var where = new Trunk[from.ReadInt32()];
            from.BaseStream.ReadExactly(MemoryMarshal.AsBytes(where.AsSpan()));
            var found = new List<(Trunk, float[])>(where.Length);
            foreach (var trunk in where)
            {
                int length = from.ReadInt32();
                if (length <= 0 || length % 9 != 0) return null;
                var faces = new float[length];
                from.BaseStream.ReadExactly(MemoryMarshal.AsBytes(faces.AsSpan()));
                found.Add((trunk, faces));
            }
            return found;
        }
        catch (Exception ex) when (ex is IOException or OverflowException or ArgumentException) { return null; }
    }
}

using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Finds the trees of a zone and says how far each of their corners gives way to the wind. EverQuest places trees as objects,
/// but the prepared zone has them joined with everything else, so they are looked up in the extracted zone file. What was found
/// is kept beside the prepared zone. docs/reference/wind.md
/// </summary>
internal static partial class ZoneTrees
{
    // Goes up when the file is written differently, or other models count as trees.
    private const int Version = 3;
    /// <summary>Corners closer than this are the same one, in meters.</summary>
    private const float Same = .04f;

    /// <summary>One kind of tree: its corners in its own space.</summary>
    internal sealed record Model(string Name, Vector3[] Corners, float Top, float Reach);
    /// <param name="Placed">From the model's own space to the world, in meters.</param>
    internal readonly record struct Tree(int Model, Transform3D Placed);
    internal sealed record Forest(Model[] Models, Tree[] Trees);

    /// <summary>What <see cref="Weigh"/> did, for the log and the checks.</summary>
    internal readonly record struct Result(int Trees, int Swaying, int Carrying, int Corners);

    [GeneratedRegex(@"(?<!s)tree|^(ds|poes|pos)tree|^(pow)?treb\d|pine(?!app)|cedar|palm(?!s)|redwood|^oak\d|^date\d|^trunk\d|fern|(?<!f?pot)plant|plnt|^(jn|dr)grass|clawplt|clmpplt|reed\d")]
    private static partial Regex TreeName();
    // Cut ones, houses in trees, lamps shaped like a tree, and the potted plants of Erudin's halls.
    [GeneratedRegex(@"stump|log\d|house|hut|light|lamp|lantern|^erplant")]
    private static partial Regex OtherName();

    internal static bool IsTree(string model) => model.ToLowerInvariant() is var name && TreeName().IsMatch(name) && !OtherName().IsMatch(name);

    /// <summary>
    /// Marks what sways in the surfaces of a zone's cells. A corner far up a tree bends farther than one near the ground, and
    /// only leaves flutter. Trees that carry something to walk on stay still.
    /// </summary>
    internal static Result Weigh(List<MeshSurfaceData>[] cells, Forest? forest, bool[] cutout)
    {
        if (forest == null || forest.Trees.Length == 0) return default;
        var trees = forest.Trees;
        // Every corner of every tree that stands within these cells.
        var corners = new Dictionary<(int, int, int), int>();
        for (int t = 0; t < trees.Length; t++)
            foreach (var corner in forest.Models[trees[t].Model].Corners) corners.TryAdd(Key(trees[t].Placed * corner), t);

        var parts = cells.SelectMany(c => c).GroupBy(s => s.MaterialId).Select(g => g.ToArray()).ToArray();
        var owners = new ConcurrentDictionary<MeshSurfaceData, int[]>();
        Parallel.ForEach(parts, surfaces => Own(surfaces, corners, owners));

        // What lies across the axis of a tree, well over its foot, is a floor that it carries.
        var carries = new bool[trees.Length];
        var axes = new Dictionary<(int, int), List<int>>();
        for (int t = 0; t < trees.Length; t++)
        {
            var key = Cell(trees[t].Placed.Origin);
            if (!axes.TryGetValue(key, out var list)) axes[key] = list = [];
            list.Add(t);
        }
        Parallel.ForEach(parts.Where(p => !(p[0].MaterialId >= 0 && p[0].MaterialId < cutout.Length && cutout[p[0].MaterialId])).SelectMany(p => p), s =>
        {
            var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
            owners.TryGetValue(s, out var mine);
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                if (mine != null && mine[s.Indices[i]] >= 0) continue;
                Vector3 a = points[s.Indices[i]], b = points[s.Indices[i + 1]], c = points[s.Indices[i + 2]];
                var way = (b - a).Cross(c - a);
                if (MathF.Abs(way.Y) < .7f * way.Length()) continue;
                var (x0, z0) = Cell(a.Min(b).Min(c));
                var (x1, z1) = Cell(a.Max(b).Max(c));
                for (int z = z0; z <= z1; z++)
                    for (int x = x0; x <= x1; x++)
                        if (axes.TryGetValue((x, z), out var near))
                            foreach (int t in near)
                            {
                                if (carries[t]) continue;
                                var foot = trees[t].Placed.Origin;
                                if (!Over(foot, a, b, c)) continue;
                                float high = Height(foot, a, b, c) - foot.Y, top = Top(forest, t);
                                if (high > Math.Max(2f, top * .06f) && high < top) carries[t] = true;
                            }
            }
        });

        int marked = 0;
        var moved = new bool[trees.Length];
        Parallel.ForEach(owners, pair =>
        {
            var (s, owner) = pair;
            bool leaves = s.MaterialId >= 0 && s.MaterialId < cutout.Length && cutout[s.MaterialId];
            var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
            float[]? sway = null;
            int count = 0;
            for (int v = 0; v < owner.Length; v++)
            {
                int t = owner[v];
                if (t < 0 || carries[t]) continue;
                sway ??= new float[owner.Length * 2];
                var foot = trees[t].Placed.Origin;
                float top = Top(forest, t), up = Math.Clamp((points[v].Y - foot.Y) / top, 0f, 1.1f);
                sway[v * 2] = Bend(top) * up * up;
                if (leaves)
                {
                    float reach = Math.Max(.1f, forest.Models[trees[t].Model].Reach * trees[t].Placed.Basis.Column0.Length());
                    float outward = Math.Min(1f, new Vector2(points[v].X - foot.X, points[v].Z - foot.Z).Length() / reach);
                    sway[v * 2 + 1] = Flutter(top) * Math.Min(1f, up * 4f) * (.25f + .75f * outward);
                }
                moved[t] = true;
                count++;
            }
            if (sway == null) return;
            s.Sway = sway;
            Interlocked.Add(ref marked, count);
        });
        return new Result(trees.Length, moved.Count(m => m), carries.Count(c => c), marked);
    }

    /// <summary>How far the top of a tree of this height goes in a storm, in meters. Grass gives way more than a trunk.</summary>
    internal static float Bend(float height) => Math.Min(1.8f, height * Mathf.Lerp(.1f, .028f, Mathf.SmoothStep(1f, 12f, height)));
    /// <summary>How far the ends of its branches go on top of that.</summary>
    internal static float Flutter(float height) => Math.Min(.5f, .02f + height * .012f);

    private static float Top(Forest forest, int tree) => Math.Max(.1f, forest.Models[forest.Trees[tree].Model].Top * forest.Trees[tree].Placed.Basis.Column1.Length());

    /// <summary>
    /// Which tree each corner belongs to, or -1. The cells cut large leaves apart, so corners that the zone file does not know
    /// take the tree of those they hang together with.
    /// </summary>
    private static void Own(MeshSurfaceData[] surfaces, Dictionary<(int, int, int), int> corners, ConcurrentDictionary<MeshSurfaceData, int[]> owners)
    {
        int total = surfaces.Sum(s => s.VertexCount), at = 0;
        var known = new int[total];
        bool any = false;
        foreach (var s in surfaces)
            foreach (var p in MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan())) any |= (known[at++] = Find(corners, p)) >= 0;
        if (!any) return;

        var root = new int[total];
        for (int i = 0; i < total; i++) root[i] = i;
        int Root(int i)
        {
            while (root[i] != i) i = root[i] = root[root[i]];
            return i;
        }
        void Tie(int a, int b) { (a, b) = (Root(a), Root(b)); if (a != b) root[b] = a; }
        var spots = new Dictionary<(int, int, int), int>(total);
        int first = 0;
        foreach (var s in surfaces)
        {
            var points = MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
            for (int v = 0; v < points.Length; v++)
            {
                // Corners of two trees may meet. Those are not the same.
                int spot = Find(spots, points[v]);
                if (spot < 0) spots.TryAdd(Key(points[v]), first + v);
                else if (known[spot] < 0 || known[first + v] < 0 || known[spot] == known[first + v]) Tie(spot, first + v);
            }
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                Tie(first + s.Indices[i], first + s.Indices[i + 1]);
                Tie(first + s.Indices[i], first + s.Indices[i + 2]);
            }
            first += points.Length;
        }
        var tree = new Dictionary<int, int>();
        for (int i = 0; i < total; i++) if (known[i] >= 0) tree.TryAdd(Root(i), known[i]);
        at = 0;
        foreach (var s in surfaces)
        {
            var owner = new int[s.VertexCount];
            bool mine = false;
            for (int v = 0; v < owner.Length; v++, at++) mine |= (owner[v] = known[at] >= 0 ? known[at] : tree.GetValueOrDefault(Root(at), -1)) >= 0;
            if (mine) owners[s] = owner;
        }
    }

    private static (int, int, int) Key(Vector3 p) => (Mathf.FloorToInt(p.X / Same), Mathf.FloorToInt(p.Y / Same), Mathf.FloorToInt(p.Z / Same));
    private static (int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.X / 16f), Mathf.FloorToInt(p.Z / 16f));

    // Rounding may put the same corner into the box beside it.
    private static int Find(Dictionary<(int, int, int), int> from, Vector3 p)
    {
        if (from.TryGetValue(Key(p), out int found)) return found;
        const float off = Same * .25f;
        var (low, high) = (Key(p - Vector3.One * off), Key(p + Vector3.One * off));
        if (low == high) return -1;
        for (int x = low.Item1; x <= high.Item1; x++)
            for (int y = low.Item2; y <= high.Item2; y++)
                for (int z = low.Item3; z <= high.Item3; z++)
                    if (from.TryGetValue((x, y, z), out found)) return found;
        return -1;
    }

    private static bool Over(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        static float Side(Vector3 p, Vector3 a, Vector3 b) => (p.X - b.X) * (a.Z - b.Z) - (a.X - b.X) * (p.Z - b.Z);
        float one = Side(p, a, b), two = Side(p, b, c), three = Side(p, c, a);
        return !((one < 0 || two < 0 || three < 0) && (one > 0 || two > 0 || three > 0));
    }

    private static float Height(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        var way = (b - a).Cross(c - a);
        return a.Y - ((p.X - a.X) * way.X + (p.Z - a.Z) * way.Z) / way.Y;
    }

    /// <summary>The trees of a zone, or null where the extracted zone file is not at hand. Then nothing sways.</summary>
    /// <param name="folder">Where the prepared zone lies.</param>
    internal static Forest? Read(string folder, ZoneCacheMeta meta)
    {
        try
        {
            string? source = SourceOf(meta);
            string kept = Path.Combine(folder, "trees.bin");
            long stamp = source == null ? 0 : new FileInfo(source).Length;
            if (Load(kept, stamp, meta.UnitScale) is { } known) return known;
            if (source == null) return null;
            var found = Search(source, meta.UnitScale);
            Keep(kept, stamp, meta.UnitScale, found);
            return found;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException or KeyNotFoundException or InvalidOperationException or ArgumentException)
        {
            GD.PushWarning($"EverQuest: the trees of {meta.ZoneCode} stand still: {ex.Message}");
            return null;
        }
    }

    /// <summary>The zone file lies beside the folder of its pictures.</summary>
    internal static string? SourceOf(ZoneCacheMeta meta)
    {
        foreach (var material in meta.Materials)
        {
            if (Path.GetDirectoryName(Path.GetDirectoryName(material.OriginalTexturePath ?? "")) is not { Length: > 0 } folder) continue;
            string code = EqAssetsIndex.CleanKey(meta.ZoneCode);
            // A joined zone uses the pictures of its parts and lies beside their folders: <assets>/world/<part>/Zone and <assets>/joined/<zone>/Zone.
            string file = JoinedZones.Find(code) != null ? Path.GetFullPath(Path.Combine(folder, "..", "..", "..", JoinedZones.Folder, code, "Zone", code + ".gltf")) : Path.Combine(folder, code + ".gltf");
            if (File.Exists(file)) return file;
        }
        return null;
    }

    private static Forest Search(string file, float unitScale)
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(file));
        var root = doc.RootElement;
        var (meshes, nodes) = (root.GetProperty("meshes").EnumerateArray().ToArray(), root.GetProperty("nodes"));
        JsonElement[]? accessors = null, views = null;
        var data = new Dictionary<int, byte[]>();
        var models = new List<Model>();
        var numbers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var trees = new List<Tree>();
        foreach (var node in nodes.EnumerateArray())
        {
            if (!node.TryGetProperty("mesh", out var index)) continue;
            var mesh = meshes[index.GetInt32()];
            string name = (mesh.TryGetProperty("name", out var called) ? called.GetString() : null) ?? (node.TryGetProperty("name", out called) ? called.GetString() : null) ?? "";
            name = Number().Replace(name, "");
            if (!IsTree(name)) continue;
            if (!numbers.TryGetValue(name, out int number))
            {
                if (accessors == null)
                {
                    accessors = root.GetProperty("accessors").EnumerateArray().ToArray();
                    views = root.GetProperty("bufferViews").EnumerateArray().ToArray();
                }
                var corners = new HashSet<Vector3>();
                foreach (var part in mesh.GetProperty("primitives").EnumerateArray()) Corners(accessors[part.GetProperty("attributes").GetProperty("POSITION").GetInt32()], views!, Bytes, corners);
                numbers[name] = number = models.Count;
                models.Add(new Model(name, [.. corners], corners.Count == 0 ? 0 : corners.Max(c => c.Y), corners.Count == 0 ? 0 : corners.Max(c => new Vector2(c.X, c.Z).Length())));
            }
            if (models[number].Top > 0) trees.Add(new Tree(number, Place(node, unitScale)));
        }
        return new Forest([.. models], [.. trees]);

        byte[] Bytes(int buffer) => data.TryGetValue(buffer, out var known) ? known
            : data[buffer] = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(file)!, Uri.UnescapeDataString(root.GetProperty("buffers")[buffer].GetProperty("uri").GetString()!)));
    }

    [GeneratedRegex(@"\.\d+$")] private static partial Regex Number();

    private static void Corners(JsonElement accessor, JsonElement[] views, Func<int, byte[]> bytes, HashSet<Vector3> to)
    {
        if (accessor.GetProperty("componentType").GetInt32() != 5126) throw new InvalidDataException("corners that are no floats");
        var view = views[accessor.GetProperty("bufferView").GetInt32()];
        int Whole(JsonElement of, string name, int otherwise) => of.TryGetProperty(name, out var value) ? value.GetInt32() : otherwise;
        int start = Whole(view, "byteOffset", 0) + Whole(accessor, "byteOffset", 0), step = Whole(view, "byteStride", 12);
        byte[] data = bytes(Whole(view, "buffer", 0));
        for (int i = 0, count = accessor.GetProperty("count").GetInt32(); i < count; i++) to.Add(MemoryMarshal.Read<Vector3>(data.AsSpan(start + i * step, 12)));
    }

    internal static Transform3D Place(JsonElement node, float unitScale)
    {
        float[] Numbers(string name, float[] otherwise) => node.TryGetProperty(name, out var value) ? value.EnumerateArray().Select(v => v.GetSingle()).ToArray() : otherwise;
        Transform3D placed;
        if (Numbers("matrix", []) is { Length: 16 } m)
            placed = new(new Vector3(m[0], m[1], m[2]), new Vector3(m[4], m[5], m[6]), new Vector3(m[8], m[9], m[10]), new Vector3(m[12], m[13], m[14]));
        else
        {
            float[] t = Numbers("translation", [0, 0, 0]), r = Numbers("rotation", [0, 0, 0, 1]), s = Numbers("scale", [1, 1, 1]);
            placed = new(new Basis(new Quaternion(r[0], r[1], r[2], r[3]).Normalized()).ScaledLocal(new Vector3(s[0], s[1], s[2])), new Vector3(t[0], t[1], t[2]));
        }
        return new Transform3D(new Basis(placed.Basis.Column0 * unitScale, placed.Basis.Column1 * unitScale, placed.Basis.Column2 * unitScale), placed.Origin * unitScale);
    }

    private static void Keep(string file, long stamp, float unitScale, Forest forest)
    {
        try
        {
            // Two programs may do this at once, and nobody may read half a file.
            string draft = $"{file}.{System.Environment.ProcessId}.{System.Environment.CurrentManagedThreadId}.tmp";
            using (var to = new BinaryWriter(File.Create(draft)))
            {
                to.Write(Version);
                to.Write(stamp);
                to.Write(unitScale);
                to.Write(forest.Models.Length);
                foreach (var model in forest.Models)
                {
                    to.Write(model.Name);
                    to.Write(model.Top);
                    to.Write(model.Reach);
                    to.Write(model.Corners.Length);
                    to.Write(MemoryMarshal.AsBytes(model.Corners.AsSpan()));
                }
                to.Write(forest.Trees.Length);
                to.Write(MemoryMarshal.AsBytes(forest.Trees.AsSpan()));
            }
            File.Move(draft, file, true);
        }
        // Then they are looked up again next time.
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: {Path.GetFileName(file)} was not kept: {ex.Message}"); }
    }

    private static Forest? Load(string file, long stamp, float unitScale)
    {
        if (!File.Exists(file)) return null;
        try
        {
            using var from = new BinaryReader(new MemoryStream(File.ReadAllBytes(file)));
            // Without the extracted file, what was found before still holds.
            if (from.ReadInt32() != Version || from.ReadInt64() is var made && stamp != 0 && made != stamp || from.ReadSingle() != unitScale) return null;
            var models = new Model[from.ReadInt32()];
            for (int i = 0; i < models.Length; i++)
            {
                var (name, top, reach) = (from.ReadString(), from.ReadSingle(), from.ReadSingle());
                var corners = new Vector3[from.ReadInt32()];
                from.BaseStream.ReadExactly(MemoryMarshal.AsBytes(corners.AsSpan()));
                models[i] = new Model(name, corners, top, reach);
            }
            var trees = new Tree[from.ReadInt32()];
            from.BaseStream.ReadExactly(MemoryMarshal.AsBytes(trees.AsSpan()));
            return trees.All(t => t.Model >= 0 && t.Model < models.Length) ? new Forest(models, trees) : null;
        }
        catch (Exception ex) when (ex is IOException or OverflowException or ArgumentException) { return null; }
    }
}

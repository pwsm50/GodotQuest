using System.Globalization;
using System.Numerics;

namespace CampCheck.Converter;

/// <summary>
/// Objects that an earlier extractor placed too often. It took every model whose name began with the wanted one, so each
/// "orcflag" also got an "orcflag2" in the same spot, and the two flickered through each other. docs/reference/eq-extractor.md
/// </summary>
internal static class DoubledObjects
{
    /// <summary>EverQuest's own list of what stands where, in the units of the zone's glTF.</summary>
    public sealed record Placed(string Name, Vector3 Position);

    // The list and the glTF round the same place differently.
    private const float SamePlace = .02f;
    private const float SameCorner = .002f, Cell = .05f;

    public static List<Placed> ReadList(string gltfPath)
    {
        string folder = Path.GetDirectoryName(Path.GetFullPath(gltfPath)) ?? ".", file = Path.Combine(folder, "object_instances.txt");
        if (!File.Exists(file)) file = Path.Combine(folder, Path.GetFileNameWithoutExtension(gltfPath), "Zone", "object_instances.txt");
        var placed = new List<Placed>();
        if (!File.Exists(file)) return placed;
        foreach (string line in File.ReadLines(file))
        {
            if (line.StartsWith('#')) continue;
            string[] p = line.Split(',');
            if (p.Length > 3 && Read(p[1], out float x) && Read(p[2], out float y) && Read(p[3], out float z))
                placed.Add(new Placed(p[0].Trim(), new Vector3(-x, y, z) * .1f));
        }
        return placed;

        static bool Read(string text, out float value) => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    /// <summary>
    /// Which of the zone's objects are extras. One only counts as an extra if the list does not have it there, but has an object
    /// there whose name is the start of its own, and that object stands there too.
    /// </summary>
    public static HashSet<int> Extras(List<Placed> list, List<(int Node, string Name, Vector3 Position)> objects)
    {
        var extras = new HashSet<int>();
        if (list.Count == 0) return extras;
        var listed = new Near<Placed>(list, p => p.Position, 1f);
        var standing = new Near<(int Node, string Name, Vector3 Position)>(objects, o => o.Position, 1f);
        foreach (var one in objects)
        {
            var here = listed.At(one.Position).Where(p => Vector3.Distance(p.Position, one.Position) <= SamePlace).ToList();
            if (here.Any(p => Same(p.Name, one.Name))) continue;
            if (here.Any(p => p.Name.Length > 0 && one.Name.StartsWith(p.Name, StringComparison.OrdinalIgnoreCase)
                    && standing.At(one.Position).Any(o => Same(o.Name, p.Name) && Vector3.Distance(o.Position, one.Position) <= SamePlace)))
                extras.Add(one.Node);
        }
        return extras;
    }

    /// <summary>"orcflag2.03" is the fourth "orcflag2".</summary>
    public static string ModelName(string name)
    {
        int dot = name.LastIndexOf('.');
        return dot > 0 && dot < name.Length - 1 && name.AsSpan(dot + 1).IndexOfAnyExceptInRange('0', '9') < 0 ? name[..dot] : name;
    }

    /// <summary>Takes the extras out of the walls as well. Every triangle of an extra removes one at most, so what really stands there stays solid.</summary>
    public static float[] TakeOut(float[] walls, List<RawPrimitive> extras, float unitScale, out int removed)
    {
        removed = 0;
        var gone = new List<Vector3[]>();
        foreach (var part in extras)
            for (int t = 0; t + 2 < part.Indices.Length; t += 3)
                gone.Add([Corner(part.Positions, part.Indices[t] * 3), Corner(part.Positions, part.Indices[t + 1] * 3), Corner(part.Positions, part.Indices[t + 2] * 3)]);
        if (gone.Count == 0) return walls;

        var used = new bool[gone.Count];
        var near = new Near<int>(Enumerable.Range(0, gone.Count).ToList(), i => Middle(gone[i]), Cell);
        var kept = new List<float>(walls.Length);
        for (int t = 0; t + 8 < walls.Length; t += 9)
        {
            Vector3[] wall = [Corner(walls, t) / unitScale, Corner(walls, t + 3) / unitScale, Corner(walls, t + 6) / unitScale];
            int match = -1;
            foreach (int i in near.At(Middle(wall)))
                if (!used[i] && SameTriangle(wall, gone[i])) { match = i; break; }
            if (match >= 0) { used[match] = true; removed++; }
            else kept.AddRange(walls.AsSpan(t, 9));
        }
        return kept.ToArray();
    }

    private static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
    private static Vector3 Corner(float[] from, int at) => new(from[at], from[at + 1], from[at + 2]);
    private static Vector3 Middle(Vector3[] t) => (t[0] + t[1] + t[2]) / 3f;
    private static bool SameTriangle(Vector3[] a, Vector3[] b)
        => a.All(p => b.Any(q => Vector3.Distance(p, q) <= SameCorner)) && b.All(p => a.Any(q => Vector3.Distance(p, q) <= SameCorner));

    /// <summary>Finds what lies close to a place without looking at everything.</summary>
    private sealed class Near<T>
    {
        private readonly Dictionary<(int, int, int), List<T>> _cells = new();
        private readonly float _size;

        // .NET 10 replaces a long loop while it runs, and with this one it then reads wrong memory: 36,000 objects, as in a joined zone of
        // Kunark, ended the converter every time. Compiled as a whole from the start it is right.
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
        public Near(List<T> all, Func<T, Vector3> where, float size)
        {
            _size = size;
            foreach (T one in all)
            {
                var key = Key(where(one));
                if (!_cells.TryGetValue(key, out var list)) _cells[key] = list = new();
                list.Add(one);
            }
        }

        private (int X, int Y, int Z) Key(Vector3 p) => ((int)MathF.Floor(p.X / _size), (int)MathF.Floor(p.Y / _size), (int)MathF.Floor(p.Z / _size));

        public IEnumerable<T> At(Vector3 p)
        {
            var (x, y, z) = Key(p);
            for (int i = x - 1; i <= x + 1; i++)
                for (int j = y - 1; j <= y + 1; j++)
                    for (int k = z - 1; k <= z + 1; k++)
                        if (_cells.TryGetValue((i, j, k), out var list))
                            foreach (T one in list) yield return one;
        }
    }
}

using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Finds the water of a zone that runs downhill, while its ground is joined, and gives it a look of its own. Water that lies still is
/// drawn as a level surface, and on a slope that goes wrong: whatever is higher than the eye counts as seen from below. Each corner
/// learns which way the water runs there and how fast, also where a stream crosses level ground. docs/reference/water.md
/// </summary>
internal static class Streams
{
    private const float Level = .9998f, Upright = .3f, Fall = .6f;
    /// <summary>A stream drops at least this far, in meters, and slopes over at least so many square meters.</summary>
    private const float LeastDrop = 1f, LeastSlope = 20f;
    /// <summary>Level water between slopes runs too, unless it is wider than this. Then it is a pond or a lake.</summary>
    private const float Widest = 32f;
    /// <summary>Sheets for the lower side of the water lie this close under it.</summary>
    private const float Under = .35f;
    /// <summary>The two sides are cut differently, so slivers of the lower one can stick out beside the upper one.</summary>
    private const float Beside = .5f;
    /// <summary>How much of its speed water loses on level ground, in meters a second for each meter.</summary>
    private const float Calming = .22f;
    private const float Bucket = 16f, Pit = .6f;

    private sealed class Piece(TwoSides.Sheet sheet, bool turned)
    {
        internal readonly TwoSides.Sheet Sheet = sheet;
        internal readonly Vector3 A = sheet.A, B = turned ? sheet.C : sheet.B, C = turned ? sheet.B : sheet.C, Way = turned ? -sheet.Way : sheet.Way;
        internal readonly float Area = (sheet.B - sheet.A).Cross(sheet.C - sheet.A).Length() / 2f;
        internal readonly int[] At = new int[3];
        internal bool IsLevel => Way.Y >= Level;
        internal Vector3 Middle => (A + B + C) / 3f;
        /// <summary>The upper side that this one is the lower side of.</summary>
        internal Piece? Over;
    }

    /// <param name="cells">All surfaces of the zone. Those of streams are replaced.</param>
    /// <param name="pools">Which materials are water that lies still.</param>
    /// <param name="running">The number of the running look of a material.</param>
    /// <returns>Where streams fall steeply and land, and how far they fall, and how many triangles run.</returns>
    internal static (List<(Waterfalls.Edge Edge, float Drop)> Lands, int Running) Shape(List<MeshSurfaceData>[] cells, Predicate<int> pools, Func<int, int> running)
    {
        var sheets = cells.SelectMany(c => c).Where(s => pools(s.MaterialId)).SelectMany(TwoSides.Sheets).ToList();
        static bool Slopes(Vector3 way) => MathF.Abs(way.Y) is > Upright and < Level;
        if (sheets.Where(s => Slopes(s.Way)).Sum(s => (s.B - s.A).Cross(s.C - s.A).Length() / 2f) < LeastSlope) return ([], 0);

        var pieces = Upper(sheets);
        var points = new List<Vector3>();
        var numbers = new Dictionary<Vector3I, int>();
        var tops = pieces.Where(p => p.Over == null).ToList();
        foreach (var p in tops) (p.At[0], p.At[1], p.At[2]) = (Number(p.A), Number(p.B), Number(p.C));
        var edges = new Dictionary<(int, int), List<Piece>>();
        foreach (var p in tops)
            foreach (var edge in Edges(p))
                if (edges.TryGetValue(edge, out var there)) there.Add(p); else edges[edge] = [p];

        var runs = new HashSet<Piece>();
        foreach (var water in Groups(tops, edges, _ => true))
        {
            if (water.Where(p => Slopes(p.Way)).Sum(p => p.Area) < LeastSlope) continue;
            if (water.Max(p => MathF.Max(p.A.Y, MathF.Max(p.B.Y, p.C.Y))) - water.Min(p => MathF.Min(p.A.Y, MathF.Min(p.B.Y, p.C.Y))) < LeastDrop) continue;
            runs.UnionWith(water.Where(p => !p.IsLevel));
            foreach (var level in Groups([.. water.Where(p => p.IsLevel)], edges, p => p.IsLevel))
            {
                var own = level.ToHashSet();
                float around = level.SelectMany(p => Edges(p)).Where(e => edges[e].Count(own.Contains) == 1).Sum(e => points[e.Item1].DistanceTo(points[e.Item2]));
                if (2f * level.Sum(p => p.Area) / MathF.Max(around, .01f) <= Widest) runs.UnionWith(level);
            }
        }
        if (runs.Count == 0) return ([], 0);

        var (flows, normals) = (new Vector3[points.Count], new Vector3[points.Count]);
        foreach (var stream in Groups([.. runs], edges, runs.Contains)) Run(stream, points, flows);
        foreach (var p in runs) foreach (int v in p.At) normals[v] += p.Way * p.Area;
        // The bumps of its triangles would show in what it mirrors.
        var beside = edges.Where(e => e.Value.Any(runs.Contains)).Select(e => e.Key).ToList();
        for (int turn = 0; turn < 3; turn++)
        {
            var sums = new Dictionary<int, Vector3>();
            foreach (var (a, b) in beside)
            {
                sums[a] = sums.GetValueOrDefault(a) + normals[b].Normalized();
                sums[b] = sums.GetValueOrDefault(b) + normals[a].Normalized();
            }
            foreach (var (v, sum) in sums) normals[v] = normals[v].Normalized() * 2f + sum;
        }
        // Where it meets water that lies still it comes to rest.
        foreach (var p in tops.Where(p => !runs.Contains(p))) foreach (int v in p.At) { flows[v] *= .3f; normals[v] = Vector3.Up; }

        var gone = pieces.Where(p => runs.Contains(p.Over ?? p)).ToLookup(p => p.Sheet.Surface);
        foreach (var surfaces in cells)
            for (int s = surfaces.Count - 1; s >= 0; s--)
            {
                var whole = surfaces[s];
                if (!gone.Contains(whole)) continue;
                var first = gone[whole].Select(p => p.Sheet.First).ToHashSet();
                var rest = Enumerable.Range(0, whole.Indices.Length / 3).Where(t => !first.Contains(t * 3)).Select(t => t * 3).ToList();
                surfaces.RemoveAt(s);
                if (rest.Count > 0) surfaces.Add(TwoSides.Take(whole, rest, whole.MaterialId));
                var own = gone[whole].Where(p => p.Over == null).ToList();
                if (own.Count == 0) continue;
                var corners = own.SelectMany(p => p.At).ToList();
                surfaces.Add(new MeshSurfaceData
                {
                    MaterialId = running(whole.MaterialId), Indices = [.. Enumerable.Range(0, corners.Count)],
                    Positions = [.. own.SelectMany(p => new[] { p.A, p.B, p.C }).SelectMany(p => new[] { p.X, p.Y, p.Z })],
                    Normals = [.. corners.Select(v => normals[v].Normalized()).SelectMany(n => new[] { n.X, n.Y, n.Z })],
                    Uvs = [.. corners.SelectMany(v => new[] { flows[v].X, flows[v].Z })],
                });
            }
        return (Lands(runs, edges, points), runs.Count);

        int Number(Vector3 at)
        {
            var key = (Vector3I)(at * 50f).Round();
            if (!numbers.TryGetValue(key, out int number)) { numbers[key] = number = points.Count; points.Add(at); }
            return number;
        }
    }

    private static IEnumerable<(int, int)> Edges(Piece p)
    {
        for (int i = 0; i < 3; i++)
        {
            int a = p.At[i], b = p.At[(i + 1) % 3];
            if (a != b) yield return (Math.Min(a, b), Math.Max(a, b));
        }
    }

    /// <summary>All sheets looking up. Many streams have a second one for their lower side, which only knows what it belongs to.</summary>
    private static List<Piece> Upper(List<TwoSides.Sheet> sheets)
    {
        var up = sheets.Where(s => s.Way.Y >= 0f).Select(s => new Piece(s, false)).ToList();
        var (spots, wide) = (new Dictionary<(int, int), List<Piece>>(), new List<Piece>());
        foreach (var p in up)
        {
            var (low, high) = (p.A.Min(p.B).Min(p.C) / Bucket, p.A.Max(p.B).Max(p.C) / Bucket);
            int x = Mathf.FloorToInt(low.X), z = Mathf.FloorToInt(low.Z), toX = Mathf.FloorToInt(high.X), toZ = Mathf.FloorToInt(high.Z);
            if ((toX - x + 1L) * (toZ - z + 1L) > 256) { wide.Add(p); continue; }
            for (int i = x; i <= toX; i++)
                for (int k = z; k <= toZ; k++)
                    if (spots.TryGetValue((i, k), out var there)) there.Add(p); else spots[(i, k)] = [p];
        }
        var result = new List<Piece>(up);
        foreach (var s in sheets.Where(s => s.Way.Y < 0f))
        {
            var at = (s.A + s.B + s.C) / 3f;
            var near = spots.GetValueOrDefault((Mathf.FloorToInt(at.X / Bucket), Mathf.FloorToInt(at.Z / Bucket))) ?? [];
            result.Add(new Piece(s, true) { Over = near.Concat(wide).FirstOrDefault(p => Above(p, at, .02f)) ?? near.FirstOrDefault(p => Above(p, at, Beside)) });
        }
        return result;

        static bool Above(Piece p, Vector3 at, float slack)
        {
            if (p.Way.Y < .02f) return MathF.Abs((at - p.A).Dot(p.Way)) < .05f && Inside(p, at, slack);
            float height = p.A.Y - ((at.X - p.A.X) * p.Way.X + (at.Z - p.A.Z) * p.Way.Z) / p.Way.Y;
            // Measured straight out of the sheet, as two steep ones are far apart in height.
            return MathF.Abs(height - at.Y) * p.Way.Y < Under && Inside(p, at with { Y = height }, slack);
        }

        static bool Inside(Piece p, Vector3 at, float slack)
        {
            return Side(p.A, p.B) && Side(p.B, p.C) && Side(p.C, p.A);
            bool Side(Vector3 from, Vector3 to) => (to - from).Cross(at - from).Dot(p.Way) >= -slack * (to - from).Length();
        }
    }

    /// <summary>Pieces that hang together by their edges.</summary>
    private static List<List<Piece>> Groups(List<Piece> pieces, Dictionary<(int, int), List<Piece>> edges, Predicate<Piece> counts)
    {
        var result = new List<List<Piece>>();
        var seen = new HashSet<Piece>();
        foreach (var start in pieces)
        {
            if (!seen.Add(start)) continue;
            var group = new List<Piece> { start };
            for (int i = 0; i < group.Count; i++)
                foreach (var next in Edges(group[i]).SelectMany(e => edges[e]))
                    if (counts(next) && seen.Add(next)) group.Add(next);
            result.Add(group);
        }
        return result;
    }

    /// <summary>
    /// Which way a stream runs. Its slopes alone don't tell, because much of it is level and its corners go up and down by a few
    /// centimeters. So the way leads to the lowest place along the stream, and climbing on it counts as a long detour.
    /// </summary>
    private static void Run(List<Piece> stream, List<Vector3> points, Vector3[] flows)
    {
        var own = stream.SelectMany(p => p.At).Distinct().ToList();
        var next = own.ToDictionary(v => v, _ => new HashSet<int>());
        foreach (var (a, b) in stream.SelectMany(Edges)) { next[a].Add(b); next[b].Add(a); }
        float lowest = own.Min(v => points[v].Y);
        var mouths = own.Where(v => points[v].Y <= lowest + .1f).ToList();
        var way = new Dictionary<int, float>();
        // A place from where the water would have to climb is a mouth of its own, as where a stream runs down both sides of a hill.
        for (int turn = 0; turn < 24; turn++)
        {
            way.Clear();
            var spill = mouths.ToDictionary(v => v, v => points[v].Y);
            var open = new PriorityQueue<(int At, float Spill), float>();
            foreach (int v in mouths) open.Enqueue((v, points[v].Y), 0f);
            while (open.TryDequeue(out var at, out float far))
            {
                if (!way.TryAdd(at.At, far)) continue;
                spill[at.At] = at.Spill;
                foreach (int v in next[at.At])
                    if (!way.ContainsKey(v))
                        open.Enqueue((v, MathF.Max(at.Spill, points[v].Y)), far + points[v].DistanceTo(points[at.At]) + 30f * MathF.Max(0f, points[at.At].Y - points[v].Y));
            }
            // Parts that only touch at a corner have edges of their own, so every place is reached.
            int deepest = own.Where(way.ContainsKey).MaxBy(v => spill[v] - points[v].Y);
            if (spill[deepest] - points[deepest].Y < Pit) break;
            mouths.Add(deepest);
        }

        var (down, steep, weight) = (own.ToDictionary(v => v, _ => Vector3.Zero), own.ToDictionary(v => v, _ => 0f), own.ToDictionary(v => v, _ => 0f));
        foreach (var p in stream)
        {
            float a = way.GetValueOrDefault(p.At[0]), b = way.GetValueOrDefault(p.At[1]), c = way.GetValueOrDefault(p.At[2]);
            var slope = -(p.Way.Cross(p.C - p.B) * a + p.Way.Cross(p.A - p.C) * b + p.Way.Cross(p.B - p.A) * c) with { Y = 0f };
            // On a real slope the water simply runs down it.
            var fall = new Vector3(p.Way.X, 0f, p.Way.Z);
            float tilt = fall.Length() / MathF.Max(p.Way.Y, .05f);
            var to = (slope.Normalized() + fall.Normalized() * Mathf.SmoothStep(.1f, .5f, tilt) * 3f) * p.Area;
            foreach (int v in p.At) { down[v] += to; steep[v] += tilt * p.Area; weight[v] += p.Area; }
        }
        foreach (int v in own) (down[v], steep[v]) = (down[v].Normalized(), steep[v] / MathF.Max(weight[v], 1e-6f));
        for (int turn = 0; turn < 6; turn++)
        {
            down = own.ToDictionary(v => v, v => next[v].Aggregate(down[v] * 2f, (sum, n) => sum + down[n]).Normalized());
            if (turn < 2) steep = own.ToDictionary(v => v, v => (steep[v] * 2f + next[v].Sum(n => steep[n])) / (2f + next[v].Count));
        }
        // Water that came down a slope stays fast and white for a while after it.
        var speed = own.ToDictionary(v => v, v => Math.Clamp(.55f + 3.2f * MathF.Sqrt(steep[v]), .55f, 5f));
        foreach (int v in own.OrderByDescending(v => way.GetValueOrDefault(v)))
            foreach (int n in next[v])
                if (way.GetValueOrDefault(n) < way.GetValueOrDefault(v)) speed[n] = MathF.Max(speed[n], speed[v] - Calming * points[v].DistanceTo(points[n]));
        for (int turn = 0; turn < 3; turn++) speed = own.ToDictionary(v => v, v => (speed[v] * 2f + next[v].Sum(n => speed[n])) / (2f + next[v].Count));
        foreach (int v in own) flows[v] = (down[v].LengthSquared() > .1f ? down[v] : Vector3.Right) * speed[v];
    }

    /// <summary>The lower edges of steep places, for foam and spray.</summary>
    private static List<(Waterfalls.Edge Edge, float Drop)> Lands(HashSet<Piece> runs, Dictionary<(int, int), List<Piece>> edges, List<Vector3> points)
    {
        var result = new List<(Waterfalls.Edge, float)>();
        foreach (var fall in Groups([.. runs.Where(p => p.Way.Y < Fall)], edges, p => runs.Contains(p) && p.Way.Y < Fall))
        {
            float top = fall.Max(p => MathF.Max(p.A.Y, MathF.Max(p.B.Y, p.C.Y)));
            foreach (var p in fall)
                foreach (var edge in Edges(p))
                {
                    var (from, to) = (points[edge.Item1], points[edge.Item2]);
                    if (MathF.Abs(from.Y - to.Y) > .4f * from.DistanceTo(to) || p.Middle.Y < (from.Y + to.Y) / 2f) continue;
                    if (!edges[edge].Any(o => o != p && o.Way.Y >= Fall)) continue;
                    float drop = top - (from.Y + to.Y) / 2f;
                    if (drop >= Waterfalls.LeastDrop) result.Add((new Waterfalls.Edge(from, to, new Vector3(p.Way.X, 0f, p.Way.Z).Normalized()), drop));
                }
        }
        return result;
    }
}

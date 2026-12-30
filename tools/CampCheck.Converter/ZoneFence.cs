using System.Numerics;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>
/// EverQuest shuts each zone in with walls that nobody sees, higher than any mountain. In a joined zone they would stand in the
/// middle of the land, a little past each old zone line. This says which pieces of them go: those with land that belongs to players
/// on both sides. What goes around the joined zone as a whole stays. In units of the zone file, seen from above. docs/reference/joined-zones.md
/// </summary>
internal sealed class ZoneFence
{
    /// <summary>One cell of the map, how far to each side of a wall is looked, and how high a wall has to be.</summary>
    private const float Cell = .6f, Beside = .95f, High = 60f, Piece = 10f, Step = .4f;

    private readonly float _left, _top;
    private readonly int _wide, _deep;
    private readonly bool[] _inside;
    private readonly bool[][] _fences;

    /// <summary>Whether a solid triangle of a part can be seen.</summary>
    public Func<int, Vector3, Vector3, Vector3, bool> Seen { get; }

    /// <param name="walls">All solid triangles of each part, where they lie in the joined zone, three corners each.</param>
    public ZoneFence(IReadOnlyList<Vector3[]> walls, Func<int, Vector3, Vector3, Vector3, bool> isSeen, Action<string> log, Land? opening = null)
    {
        Seen = isSeen;
        var upright = walls.Select(w => Enumerable.Range(0, w.Length / 3).Where(t => IsWall(w[t * 3], w[t * 3 + 1], w[t * 3 + 2])).ToArray()).ToArray();
        var all = upright.SelectMany((u, p) => u.SelectMany(t => (Vector3[])[walls[p][t * 3], walls[p][t * 3 + 1], walls[p][t * 3 + 2]])).ToArray();
        (_left, _top) = (all.Min(v => v.X) - 5, all.Min(v => v.Z) - 5);
        (_wide, _deep) = ((int)((all.Max(v => v.X) + 5 - _left) / Cell) + 1, (int)((all.Max(v => v.Z) + 5 - _top) / Cell) + 1);
        _inside = new bool[_wide * _deep];
        _fences = new bool[walls.Count][];
        for (int p = 0; p < walls.Count; p++)
        {
            var closed = new bool[_inside.Length];
            var (low, high) = (new float[_inside.Length], new float[_inside.Length]);
            Array.Fill(low, float.MaxValue);
            Array.Fill(high, float.MinValue);
            foreach (int t in upright[p])
            {
                Vector3 a = walls[p][t * 3], b = walls[p][t * 3 + 1], c = walls[p][t * 3 + 2];
                bool seen = isSeen(p, a, b, c);
                var (from, to) = Foot(a, b, c);
                float bottom = MathF.Min(a.Y, MathF.Min(b.Y, c.Y)), top = MathF.Max(a.Y, MathF.Max(b.Y, c.Y));
                int steps = (int)(Vector2.Distance(from, to) / (Cell * .4f)) + 1;
                for (int i = 0; i <= steps; i++)
                {
                    int at = At(Vector2.Lerp(from, to, (float)i / steps));
                    closed[at] = true;
                    if (!seen) (low[at], high[at]) = (MathF.Min(low[at], bottom), MathF.Max(high[at], top));
                }
            }
            var fence = _fences[p] = new bool[_inside.Length];
            for (int i = 0; i < fence.Length; i++) fence[i] = high[i] - low[i] > High;
            var land = Land(closed);
            // The fence of the Dreadlands has a hole of 30 m, so all of it would lie outside.
            int joined = 0;
            if (land.Count < Around(fence) / 5)
            {
                foreach (var (from, to) in Holes(p, walls[p], upright[p], fence))
                {
                    joined++;
                    for (float i = 0, n = Vector2.Distance(from, to) / (Cell * .4f) + 1; i <= n; i++) closed[At(Vector2.Lerp(from, to, i / n))] = true;
                }
                land = Land(closed);
            }
            foreach (int i in land) _inside[i] = true;
            log($"  fence of part {p + 1}: {fence.Count(f => f):N0} cells, {land.Count * Cell * Cell * 9.290304e-6f:0.0} km2 inside" + (joined > 0 ? $", {joined} holes closed" : ""));
            if (land.Count < Around(fence) / 5) throw new InvalidDataException("The fence of a part is open, so its land cannot be told from the rest.");
        }
        // Nothing stands in the way of the opening either, where a mountain between two parts was cut down.
        if (opening is { } open)
            for (int i = 0; i < _inside.Length; i++) if (open.Has((i / _wide * Cell + _top) * 10f, (i % _wide * Cell + _left) * -10f)) _inside[i] = true;
        if (Environment.GetEnvironmentVariable("FENCE_MAP") is { Length: > 0 } file)
        {
            using var to = File.Create(file);
            to.Write(System.Text.Encoding.ASCII.GetBytes($"P5 {_wide} {_deep} 255\n"));
            to.Write(_inside.Select((v, i) => (byte)(_fences.Any(f => f[i]) ? 255 : v ? 90 : 0)).ToArray());
            log($"  map from {_left} {_top}");
        }
    }

    /// <summary>How many cells the rectangle around a fence has.</summary>
    private int Around(bool[] fence)
    {
        var (left, right, top, bottom) = (_wide, 0, _deep, 0);
        for (int i = 0; i < fence.Length; i++)
            if (fence[i]) (left, right, top, bottom) = (Math.Min(left, i % _wide), Math.Max(right, i % _wide), Math.Min(top, i / _wide), Math.Max(bottom, i / _wide));
        return Math.Max(0, right - left) * Math.Max(0, bottom - top);
    }

    /// <summary>The largest piece of land that cannot be reached from outside. Fences also stand around single mountains.</summary>
    private List<int> Land(bool[] closed)
    {
        var known = (bool[])closed.Clone();
        Fill(0);
        List<int> best = [];
        for (int i = 0; i < known.Length; i++) if (!known[i] && Fill(i) is var found && found.Count > best.Count) best = found;
        return best;

        List<int> Fill(int start)
        {
            var found = new List<int> { start };
            known[start] = true;
            for (int n = 0; n < found.Count; n++)
            {
                int here = found[n], x = here % _wide, y = here / _wide;
                if (x > 0) Go(here - 1);
                if (x + 1 < _wide) Go(here + 1);
                if (y > 0) Go(here - _wide);
                if (y + 1 < _deep) Go(here + _wide);
            }
            return found;
            void Go(int to) { if (!known[to]) { known[to] = true; found.Add(to); } }
        }
    }

    /// <summary>Loose ends of a fence, each with the nearest other one.</summary>
    private List<(Vector2, Vector2)> Holes(int part, Vector3[] walls, int[] upright, bool[] fence)
    {
        const float reach = 25f;
        var feet = upright.Where(t => !Seen(part, walls[t * 3], walls[t * 3 + 1], walls[t * 3 + 2])).Select(t => Foot(walls[t * 3], walls[t * 3 + 1], walls[t * 3 + 2])).Where(f => fence[At((f.Item1 + f.Item2) / 2)]).Distinct().ToArray();
        static float Off(Vector2 p, (Vector2 A, Vector2 B) f) => Vector2.Distance(p, Vector2.Lerp(f.A, f.B, Math.Clamp(Vector2.Dot(p - f.A, f.B - f.A) / MathF.Max(1e-6f, Vector2.DistanceSquared(f.A, f.B)), 0, 1)));
        var ends = feet.SelectMany(f => (((Vector2, Vector2) Of, Vector2 End)[])[(f, f.Item1), (f, f.Item2)])
            .Where(e => !feet.Any(f => Off(e.End, f) < .2f && (Off(f.Item1, e.Of) > .5f || Off(f.Item2, e.Of) > .5f))).Select(e => e.End).ToList();
        var holes = new List<(Vector2, Vector2)>();
        foreach (var end in ends)
        {
            var other = ends.Where(e => Vector2.Distance(e, end) > .5f).DefaultIfEmpty(new(1e6f)).MinBy(e => Vector2.DistanceSquared(e, end));
            if (Vector2.Distance(end, other) < reach) holes.Add((end, other));
        }
        return holes;
    }

    private int At(Vector2 v) => Math.Clamp((int)((v.Y - _top) / Cell), 0, _deep - 1) * _wide + Math.Clamp((int)((v.X - _left) / Cell), 0, _wide - 1);

    private static bool IsWall(Vector3 a, Vector3 b, Vector3 c)
    {
        var way = Vector3.Cross(b - a, c - a);
        return MathF.Max(a.Y, MathF.Max(b.Y, c.Y)) - MathF.Min(a.Y, MathF.Min(b.Y, c.Y)) >= Piece && MathF.Abs(way.Y) < .03f * way.Length()
            && MathF.Max(MathF.Abs(a.X), MathF.Max(MathF.Abs(a.Y), MathF.Abs(a.Z))) < 3000f;
    }

    /// <summary>The line that an upright triangle is, seen from above.</summary>
    private static (Vector2, Vector2) Foot(Vector3 a, Vector3 b, Vector3 c)
    {
        Vector2 p = new(a.X, a.Z), q = new(b.X, b.Z), r = new(c.X, c.Z);
        float pq = Vector2.DistanceSquared(p, q), qr = Vector2.DistanceSquared(q, r), rp = Vector2.DistanceSquared(r, p);
        return pq >= qr && pq >= rp ? (p, q) : qr >= rp ? (q, r) : (r, p);
    }

    /// <summary>
    /// Null when the triangle is no piece of a fence. Otherwise the stretches of it that stay, from 0 to 1 between two places seen
    /// from above.
    /// </summary>
    public (Vector2 From, Vector2 To, List<(float From, float To)> Stay)? Rest(int part, Vector3 a, Vector3 b, Vector3 c)
    {
        if (!IsWall(a, b, c)) return null;
        var (from, to) = Foot(a, b, c);
        float length = Vector2.Distance(from, to);
        if (length < .01f || !_fences[part][At((from + to) / 2)] && !_fences[part][At(from)] && !_fences[part][At(to)]) return null;
        var along = (to - from) / length;
        var side = new Vector2(-along.Y, along.X) * Beside;
        int steps = Math.Max(1, (int)MathF.Ceiling(length / Step));
        var stay = new List<(float, float)>();
        for (int i = 0; i < steps; i++)
        {
            var at = Vector2.Lerp(from, to, (i + .5f) / steps);
            if (_inside[At(at + side)] && _inside[At(at - side)]) continue;
            if (stay.Count > 0 && stay[^1].Item2 >= (float)i / steps - 1e-5f) stay[^1] = (stay[^1].Item1, (i + 1f) / steps);
            else stay.Add(((float)i / steps, (i + 1f) / steps));
        }
        return (from, to, stay);
    }
}

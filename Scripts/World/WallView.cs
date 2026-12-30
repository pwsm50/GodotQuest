using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Godot;
using Vector3 = Godot.Vector3;

namespace CampCheck.World;

/// <summary>
/// What walls cover on the screen and how far away the covering is at most, worked out on the processor. The picture is cut
/// into tiles of 8 x 8 points. A tile counts as covered only once every one of its points is, and then as far away as the
/// farthest part of what covers it. So it may say "in view" about something hidden, but never the other way round.
/// </summary>
internal sealed class WallView
{
    private const int Side = 8;
    /// <summary>Of a point. Walls that share an edge may be split differently there, which would leave holes in the cover.</summary>
    private const float Seam = .08f;
    private const float Most = 1e6f;

    // All depths are one over the distance, so nearer is more, and 0 is endlessly far.
    private float[] _covered = [], _part = [];
    private ulong[] _points = [];
    private int _rows, _wide, _high, _across, _down;
    private float _zoom, _near;
    private Vector3 _x, _y, _z, _eye;

    internal (int Wide, int High) Size => (_wide, _high);

    /// <summary>How much of the picture is covered at all.</summary>
    internal float Share => _covered.Count(c => c > 0f) / (float)Math.Max(1, _covered.Length);

    /// <summary>Begins an empty view.</summary>
    internal void Begin(Transform3D camera, float fov, float near, int wide, int high)
    {
        _zoom = high * .5f / MathF.Tan(Mathf.DegToRad(fov) * .5f);
        // Whole tiles. What that adds at the sides is more to cover, never less.
        (wide, high) = ((wide + Side - 1) / Side * Side, (high + Side - 1) / Side * Side);
        (_wide, _high) = (wide, high);
        (_across, _down) = (wide / Side, high / Side);
        int tiles = _across * _down;
        if (_covered.Length != tiles || Bands.Length == 0 || _rows != _down) (_rows, Bands) = (_down, Enumerable.Range(0, BandCount).Select(i => new Band(this, _down * i / BandCount, _down * (i + 1) / BandCount)).ToArray());
        if (_covered.Length != tiles) (_covered, _part, _points) = (new float[tiles], new float[tiles], new ulong[tiles]);
        else
        {
            Array.Clear(_covered);
            Array.Clear(_points);
        }
        _near = near;
        var basis = camera.Basis.Orthonormalized();
        (_x, _y, _z, _eye) = (basis.X, basis.Y, basis.Z, camera.Origin);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Vector3 See(Vector3 p)
    {
        p -= _eye;
        return new(p.Dot(_x), p.Dot(_y), -p.Dot(_z));
    }

    /// <summary>Some rows of tiles, so that several processor cores can share the work.</summary>
    internal sealed class Band(WallView view, int from, int to)
    {
        private readonly Vector3[] _corners = new Vector3[8], _flat = new Vector3[8];
        private readonly (float Top, float Bottom, double Lean, double At)[] _sides = new (float, float, double, double)[8];
        internal int Looked, Leaves;
        /// <summary>Which leaf of the order is next, and how many this view hasn't been through yet.</summary>
        internal int Next, Left;
        internal bool Done;
        /// <summary>How much of the picture has been covered, or covered by something nearer, since somebody set it to 0.</summary>
        internal int Gain;
        /// <summary>The leaves that covered something lately, with how much of the picture each triangle covered, and for how many views each has not.</summary>
        internal readonly List<(int Leaf, float Weight, int Idle)> Useful = new();
        internal bool[] IsUseful = [];
        /// <summary>The useful ones have been drawn in this view.</summary>
        internal bool Begun;

        /// <summary>Whether these rows show nothing of a box.</summary>
        internal bool Skips(Aabb box) => view.Extent(box, out var on) && (on.Bottom <= from * Side || on.Top >= to * Side || on.Right <= 0f || on.Left >= view._wide || view.Behind(on.Left, on.Right, on.Top, on.Bottom, on.Near, from, to));

        /// <summary>A wall. Its corners go round as Godot has them, clockwise from the front.</summary>
        internal void Add(Vector3 a, Vector3 b, Vector3 c, bool bothSides)
        {
            if (!bothSides && (a - c).Cross(a - b).Dot(view._eye - a) <= 0f) return;
            (a, b, c) = (view.See(a), view.See(b), view.See(c));
            // All of it above, below or beside these rows, told without dividing.
            float up = view._high * .5f - from * Side, down = view._high * .5f - to * Side, wide = view._wide * .5f, zoom = view._zoom;
            if (a.Y * zoom >= a.Z * up && b.Y * zoom >= b.Z * up && c.Y * zoom >= c.Z * up || a.Y * zoom <= a.Z * down && b.Y * zoom <= b.Z * down && c.Y * zoom <= c.Z * down
                || a.X * zoom >= a.Z * wide && b.X * zoom >= b.Z * wide && c.X * zoom >= c.Z * wide || a.X * zoom <= a.Z * -wide && b.X * zoom <= b.Z * -wide && c.X * zoom <= c.Z * -wide) return;
            int n = 0;
            if (a.Z >= view._near && b.Z >= view._near && c.Z >= view._near) (_corners[0], _corners[1], _corners[2], n) = (a, b, c, 3);
            else if (a.Z < view._near && b.Z < view._near && c.Z < view._near) return;
            else
            {
                // The camera does not draw what is closer than this.
                n = Cut(a, b, n);
                n = Cut(b, c, n);
                n = Cut(c, a, n);
            }
            if (n >= 3) Fill(n);
        }

        private int Cut(Vector3 p, Vector3 q, int n)
        {
            bool here = p.Z >= view._near, there = q.Z >= view._near;
            if (here) _corners[n++] = p;
            if (here != there) _corners[n++] = here ? p.Lerp(q, (p.Z - view._near) / (p.Z - q.Z)) : q.Lerp(p, (q.Z - view._near) / (q.Z - p.Z));
            return n;
        }

        private void Fill(int n)
        {
            float low = float.MaxValue, high = float.MinValue, left = float.MaxValue, right = float.MinValue, deep = float.MaxValue, near = 0f;
            for (int i = 0; i < n; i++)
            {
                var p = _corners[i];
                float one = 1f / p.Z;
                var on = _flat[i] = new(view._wide * .5f + p.X * one * view._zoom, view._high * .5f - p.Y * one * view._zoom, one);
                (left, right, low, high, deep) = (MathF.Min(left, on.X), MathF.Max(right, on.X), MathF.Min(low, on.Y), MathF.Max(high, on.Y), MathF.Min(deep, on.Z));
                near = MathF.Max(near, on.Z);
            }
            if (right <= 0f || left >= view._wide || high <= 0f || low >= view._high) return;
            // Too thin to hold a point.
            if (high - low < .02f || right - left < .02f) return;
            if (high <= from * Side || low >= to * Side || view.Behind(left, right, low, high, near, from, to)) return;
            // The sides that cross a row, and how far they lean from one row to the next.
            int sides = 0;
            for (int i = 0, last = n - 1; i < n; last = i++)
            {
                var (p, q) = (_flat[last], _flat[i]);
                if (p.Y == q.Y) continue;
                double lean = (q.X - (double)p.X) / (q.Y - (double)p.Y);
                _sides[sides++] = (MathF.Min(p.Y, q.Y), MathF.Max(p.Y, q.Y), lean, p.X - lean * p.Y);
            }
            // One over the distance changes evenly over the screen.
            var (p0, p1, p2) = (_flat[0], _flat[1], _flat[2]);
            double area = (double)(p1.X - p0.X) * (p2.Y - p0.Y) - (double)(p2.X - p0.X) * (p1.Y - p0.Y);
            if (n == 4)
            {
                // Of the two halves the larger one tells the plane better.
                var p3 = _flat[3];
                double other = (double)(p2.X - p0.X) * (p3.Y - p0.Y) - (double)(p3.X - p0.X) * (p2.Y - p0.Y);
                if (Math.Abs(other) > Math.Abs(area)) (p1, p2, area) = (p2, p3, other);
            }
            float alongX = 0f, alongY = 0f;
            if (Math.Abs(area) > 1e-3)
            {
                alongX = (float)(((p1.Z - p0.Z) * (double)(p2.Y - p0.Y) - (p2.Z - p0.Z) * (double)(p1.Y - p0.Y)) / area);
                alongY = (float)(((p2.Z - p0.Z) * (double)(p1.X - p0.X) - (p1.Z - p0.Z) * (double)(p2.X - p0.X)) / area);
            }
            // The corner of a tile where the wall is farthest.
            float start = Math.Abs(area) <= 1e-3 ? deep : p0.Z - p0.X * alongX - p0.Y * alongY + (alongX < 0f ? alongX * Side : 0f) + (alongY < 0f ? alongY * Side : 0f);

            int top = Math.Max(from * Side, (int)MathF.Ceiling(MathF.Max(low, -1f) - .5f)), bottom = Math.Min(to * Side - 1, (int)MathF.Ceiling(MathF.Min(high, view._high + 1f) - .5f) - 1);
            if (top > bottom) return;
            var eight = Vector256.Create(.5, 1.5, 2.5, 3.5);
            for (int row = top / Side; row <= bottom / Side; row++)
            {
                // Where the wall begins and ends in each of the eight rows of points, all of them at once.
                int first = row * Side;
                Vector256<double> upper = eight + Vector256.Create((double)first), lower = upper + Vector256.Create(4.0);
                Vector256<double> begin0 = Vector256.Create((double)Most), begin1 = begin0, end0 = -begin0, end1 = end0;
                for (int i = 0; i < sides; i++)
                {
                    ref var side = ref _sides[i];
                    Vector256<double> over = Vector256.Create((double)side.Top), under = Vector256.Create((double)side.Bottom), lean = Vector256.Create(side.Lean), from0 = Vector256.Create(side.At);
                    Vector256<double> in0 = Vector256.GreaterThanOrEqual(upper, over) & Vector256.LessThan(upper, under), in1 = Vector256.GreaterThanOrEqual(lower, over) & Vector256.LessThan(lower, under);
                    Vector256<double> x0 = from0 + upper * lean, x1 = from0 + lower * lean;
                    (begin0, begin1) = (Vector256.ConditionalSelect(in0, Vector256.Min(begin0, x0), begin0), Vector256.ConditionalSelect(in1, Vector256.Min(begin1, x1), begin1));
                    (end0, end1) = (Vector256.ConditionalSelect(in0, Vector256.Max(end0, x0), end0), Vector256.ConditionalSelect(in1, Vector256.Max(end1, x1), end1));
                }
                var a = Whole(Vector256.Ceiling(Vector256.Max(begin0, Vector256.Create(-1.0)) - Vector256.Create(.5 + Seam)), Vector256.Ceiling(Vector256.Max(begin1, Vector256.Create(-1.0)) - Vector256.Create(.5 + Seam)));
                var b = Whole(Vector256.Floor(end0 + Vector256.Create(.5 + Seam)), Vector256.Floor(end1 + Vector256.Create(.5 + Seam)));
                var some = Vector128.GreaterThan(b, a);
                if (some == Vector128<short>.Zero) continue;
                int least = Lowest(Vector128.ConditionalSelect(some, a, Vector128.Create(short.MaxValue)));
                (a, b) = (a & some, b & some);
                int most = -Lowest(-b), allFrom = -Lowest(-a), allTo = Lowest(b);
                float line = start + first * alongY;
                int base0 = row * view._across, t = least / Side, last = (most - 1) / Side, whole = Math.Min(last + 1, (allFrom + Side - 1) / Side), edge = Math.Max(whole, allTo / Side);
                for (; t < whole; t++) Points(t);
                for (; t + Vector256<float>.Count <= edge; t += Vector256<float>.Count)
                {
                    // As far away as in the loop below.
                    ref float covered = ref view._covered[base0 + t];
                    var far = Vector256.Max(Vector256.Create(deep), Vector256.Create(line) + (Vector256.Create((float)t) + Vector256.Create(0f, 1f, 2f, 3f, 4f, 5f, 6f, 7f)) * Vector256.Create(Side * alongX));
                    var now = Vector256.LoadUnsafe(ref covered);
                    uint nearer = Vector256.GreaterThan(far, now).ExtractMostSignificantBits();
                    if (nearer == 0) continue;
                    Vector256.Max(far, now).StoreUnsafe(ref covered);
                    Gain += BitOperations.PopCount(nearer);
                }
                for (; t < edge; t++) if (Far(t) is var one && one > view._covered[base0 + t]) { view._covered[base0 + t] = one; Gain++; }
                for (; t <= last; t++) Points(t);

                float Far(int at) => MathF.Max(deep, line + at * (Side * alongX));

                void Points(int at)
                {
                    float far = Far(at);
                    int tile = base0 + at;
                    if (far <= view._covered[tile]) return;
                    var west = Vector128.Create((short)(at * Side));
                    // Of each row the points up to the end, without those before the beginning.
                    ulong points = (UpTo(b - west) & ~UpTo(a - west)).AsUInt64().ToScalar();
                    if (points == 0) return;
                    ulong known = view._points[tile];
                    // What is farther than the cover adds nothing.
                    if (view._part[tile] <= view._covered[tile]) known = 0;
                    if ((points & ~known) != 0) Gain++;
                    if (known != 0) (far, points) = (MathF.Min(view._part[tile], far), points | known);
                    if (points == ulong.MaxValue) (view._covered[tile], view._points[tile]) = (far, 0);
                    else (view._part[tile], view._points[tile]) = (far, points);
                }
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            Vector128<short> Whole(Vector256<double> upper, Vector256<double> lower)
            {
                Vector256<double> none = Vector256<double>.Zero, all = Vector256.Create((double)view._wide);
                var both = Vector256.Narrow(Vector256.Min(Vector256.Max(upper, none), all), Vector256.Min(Vector256.Max(lower, none), all));
                var whole = Vector256.ConvertToInt32(both);
                return Vector128.Narrow(whole.GetLower(), whole.GetUpper());
            }
        }

        private static readonly Vector128<byte> FirstPoints = Vector128.Create(0, 1, 3, 7, 15, 31, 63, 127, 255, 0, 0, 0, 0, 0, 0, 0);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<byte> UpTo(Vector128<short> end)
        {
            end = Vector128.Min(Vector128.Max(end, Vector128<short>.Zero), Vector128.Create((short)Side));
            return Vector128.Shuffle(FirstPoints, Vector128.Narrow(end.AsUInt16(), end.AsUInt16()));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int Lowest(Vector128<short> all)
        {
            all = Vector128.Min(all, Vector128.Shuffle(all, Vector128.Create(4, 5, 6, 7, 0, 1, 2, 3)));
            all = Vector128.Min(all, Vector128.Shuffle(all, Vector128.Create(2, 3, 0, 1, 6, 7, 4, 5)));
            return Math.Min(all[0], all[1]);
        }
    }

    /// <summary>The bands of the view that has begun.</summary>
    internal Band[] Bands { get; private set; } = [];
    private const int BandCount = 6;

    /// <summary>
    /// Whether the picture shows nothing of a box: walls cover all of it, or it is beside the picture. The camera's own test
    /// takes many a large box for one in view that only comes near a corner of it.
    /// </summary>
    internal bool Hides(Aabb box)
    {
        // One more point all around, because edges are smoothed over that.
        if (Extent(box, out var on))
        {
            if (on.Right < -1f || on.Bottom < -1f || on.Left > _wide + 1f || on.Top > _high + 1f) return true;
            if (Behind(on.Left - 1f, on.Right + 1f, on.Top - 1f, on.Bottom + 1f, on.Near, 0, _down)) return true;
            // All of it is in the picture, so there is nothing to cut off.
            if (on.Left >= 0f && on.Top >= 0f && on.Right <= _wide && on.Bottom <= _high) return false;
        }
        return !Within(box, out on) || Behind(on.Left - 1f, on.Right + 1f, on.Top - 1f, on.Bottom + 1f, on.Near, 0, _down);
    }

    private static readonly int[] Faces = [0, 1, 3, 2, 4, 5, 7, 6, 0, 1, 5, 4, 2, 3, 7, 6, 0, 2, 6, 4, 1, 3, 7, 5];

    /// <summary>The same for the part of a box that is in view. False when none of it is.</summary>
    private bool Within(Aabb box, out (float Left, float Right, float Top, float Bottom, float Near) on)
    {
        on = (float.MaxValue, float.MinValue, float.MaxValue, float.MinValue, 0f);
        // Two points more than the picture on each side.
        float wide = (_wide * .5f + 2f) / _zoom, high = (_high * .5f + 2f) / _zoom;
        Span<Vector3> corners = stackalloc Vector3[8], face = stackalloc Vector3[12], next = stackalloc Vector3[12];
        Vector3 low = See(box.Position), x = Along(box.Size.X, 0), y = Along(box.Size.Y, 1), z = Along(box.Size.Z, 2);
        for (int i = 0; i < 8; i++) corners[i] = low + ((i & 1) != 0 ? x : default) + ((i & 2) != 0 ? y : default) + ((i & 4) != 0 ? z : default);
        for (int f = 0; f < Faces.Length; f += 4)
        {
            int n = 4;
            for (int i = 0; i < 4; i++) face[i] = corners[Faces[f + i]];
            for (int side = 0; side < 5 && n > 0; side++)
            {
                int m = 0;
                for (int i = 0, last = n - 1; i < n; last = i++)
                {
                    Vector3 p = face[last], q = face[i];
                    float a = Inside(p, side), b = Inside(q, side);
                    if (a >= 0f != b >= 0f) next[m++] = p.Lerp(q, a / (a - b));
                    if (b >= 0f) next[m++] = q;
                }
                next[..m].CopyTo(face);
                n = m;
            }
            for (int i = 0; i < n; i++)
            {
                float one = 1f / MathF.Max(face[i].Z, _near), h = _wide * .5f + face[i].X * one * _zoom, v = _high * .5f - face[i].Y * one * _zoom;
                on = (MathF.Min(on.Left, h), MathF.Max(on.Right, h), MathF.Min(on.Top, v), MathF.Max(on.Bottom, v), MathF.Max(on.Near, one));
            }
        }
        // The camera is in it, and what is in view of its faces is not where it begins.
        var eye = _eye - _z * _near;
        if (box.Grow(_near * 4f + .1f).HasPoint(eye)) on = (0f, _wide, 0f, _high, 1f / _near);
        return on.Near > 0f;

        float Inside(Vector3 p, int side) => side switch
        {
            0 => p.Z - _near,
            1 => p.Z * wide + p.X,
            2 => p.Z * wide - p.X,
            3 => p.Z * high + p.Y,
            _ => p.Z * high - p.Y,
        };
    }

    /// <summary>For the checks: why a box is not hidden.</summary>
    internal string WhyForTest(Aabb box)
    {
        if (!Within(box, out var on)) return "beside";
        if (on.Near >= .99f / _near) return "around the camera";
        int a = (int)MathF.Max(0f, on.Left) / Side, b = (int)Math.Clamp(on.Right, 0f, _wide - 1) / Side, c = (int)MathF.Max(0f, on.Top) / Side, d = (int)Math.Clamp(on.Bottom, 0f, _high - 1) / Side;
        int open = 0, nearer = 0, all = 0;
        for (int row = c; row <= d; row++) for (int t = a; t <= b; t++) { all++; float v = _covered[row * _across + t]; if (v == 0f) open++; else if (v < on.Near) nearer++; }
        return $"{open} tiles open and {nearer} farther than its {1f / on.Near:0.0} m, of {all}";
    }

    /// <summary>What a box takes up in the picture, and how near its nearest part is. False when it reaches behind the camera.</summary>
    private bool Extent(Aabb box, out (float Left, float Right, float Top, float Bottom, float Near) on)
    {
        on = (float.MaxValue, float.MinValue, float.MaxValue, float.MinValue, 0f);
        Vector3 low = See(box.Position), x = Along(box.Size.X, 0), y = Along(box.Size.Y, 1), z = Along(box.Size.Z, 2);
        for (int i = 0; i < 8; i++)
        {
            var p = low;
            if ((i & 1) != 0) p += x;
            if ((i & 2) != 0) p += y;
            if ((i & 4) != 0) p += z;
            if (p.Z < _near) return false;
            float one = 1f / p.Z, h = _wide * .5f + p.X * one * _zoom, v = _high * .5f - p.Y * one * _zoom;
            on = (MathF.Min(on.Left, h), MathF.Max(on.Right, h), MathF.Min(on.Top, v), MathF.Max(on.Bottom, v), MathF.Max(on.Near, one));
        }
        return true;
    }

    /// <summary>Whether every tile that this touches is covered by something nearer.</summary>
    private bool Behind(float left, float right, float top, float bottom, float near, int from, int to)
    {
        int a = (int)MathF.Max(0f, left) / Side, b = (int)Math.Clamp(right, 0f, _wide - 1) / Side;
        int c = Math.Max(from, (int)MathF.Max(0f, top) / Side), d = Math.Min(to - 1, (int)Math.Clamp(bottom, 0f, _high - 1) / Side);
        if (a > b || c > d) return false;
        var least = new Vector<float>(near);
        for (int row = c; row <= d; row++)
        {
            var tiles = _covered.AsSpan(row * _across + a, b - a + 1);
            int t = 0;
            for (; t + Vector<float>.Count <= tiles.Length; t += Vector<float>.Count)
                if (System.Numerics.Vector.LessThanAny(new Vector<float>(tiles[t..]), least)) return false;
            for (; t < tiles.Length; t++) if (tiles[t] < near) return false;
        }
        return true;
    }

    private Vector3 Along(float length, int axis) => new Vector3(_x[axis], _y[axis], -_z[axis]) * length;
}

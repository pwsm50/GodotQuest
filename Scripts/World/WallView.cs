using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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
        private readonly int[] _left = new int[Side], _right = new int[Side];
        internal int Looked, Leaves, Next;
        internal bool Done;

        /// <summary>Whether these rows show nothing of a box.</summary>
        internal bool Skips(Aabb box) => view.Extent(box, out var on) && (on.Bottom <= from * Side || on.Top >= to * Side || on.Right <= 0f || on.Left >= view._wide || view.Behind(on.Left, on.Right, on.Top, on.Bottom, on.Near, from, to));

        /// <summary>A wall. Its corners go round as Godot has them, clockwise from the front.</summary>
        internal void Add(Vector3 a, Vector3 b, Vector3 c, bool bothSides)
        {
            if (!bothSides && (a - c).Cross(a - b).Dot(view._eye - a) <= 0f) return;
            (a, b, c) = (view.See(a), view.See(b), view.See(c));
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
            for (int row = top / Side; row <= bottom / Side; row++)
            {
                int first = row * Side, least = int.MaxValue, most = -1, allFrom = 0, allTo = view._wide;
                for (int r = 0; r < Side; r++)
                {
                    int y = first + r;
                    float begin = Most, end = -Most, at = y + .5f;
                    if (y >= top && y <= bottom)
                        for (int i = 0; i < sides; i++)
                        {
                            ref var side = ref _sides[i];
                            if (at < side.Top || at >= side.Bottom) continue;
                            float x = (float)(side.At + at * side.Lean);
                            begin = MathF.Min(begin, x);
                            end = MathF.Max(end, x);
                        }
                    int a = begin >= view._wide ? view._wide : Math.Max(0, (int)MathF.Ceiling(MathF.Max(begin, -1f) - .5f - Seam));
                    int b = end <= 0f ? 0 : Math.Min(view._wide, (int)MathF.Floor(MathF.Min(end, view._wide + 1f) - .5f + Seam) + 1);
                    if (b <= a) (a, b) = (0, 0);
                    else (least, most) = (Math.Min(least, a), Math.Max(most, b));
                    (_left[r], _right[r]) = (a, b);
                    (allFrom, allTo) = (Math.Max(allFrom, a), Math.Min(allTo, b));
                }
                if (most < 0) continue;
                float line = start + first * alongY;
                for (int t = least / Side, until = (most - 1) / Side; t <= until; t++)
                {
                    float far = MathF.Max(deep, line + t * Side * alongX);
                    int tile = row * view._across + t;
                    if (far <= view._covered[tile]) continue;
                    int west = t * Side, east = west + Side;
                    if (allFrom <= west && allTo >= east) { Cover(tile, far); continue; }
                    ulong points = 0;
                    for (int r = 0; r < Side; r++)
                    {
                        int a = Math.Max(0, _left[r] - west), b = Math.Min(Side, _right[r] - west);
                        if (b > a) points |= (ulong)((1 << b) - (1 << a)) << r * Side;
                    }
                    if (points == 0) continue;
                    if (points == ulong.MaxValue) { Cover(tile, far); continue; }
                    (view._part[tile], view._points[tile]) = view._points[tile] == 0 ? (far, points) : (MathF.Min(view._part[tile], far), view._points[tile] | points);
                    if (view._points[tile] == ulong.MaxValue) Cover(tile, view._part[tile]);
                }
            }
        }

        private void Cover(int tile, float far)
        {
            if (far > view._covered[tile]) view._covered[tile] = far;
            // What is farther than this adds nothing.
            if (view._points[tile] == ulong.MaxValue || view._part[tile] <= view._covered[tile]) view._points[tile] = 0;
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

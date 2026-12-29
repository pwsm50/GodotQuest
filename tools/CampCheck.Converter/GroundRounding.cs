using System.Numerics;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>
/// Rounds the sharp edges of open ground in the outdoor zones (OutdoorZones). Where a surface is seen and where it is solid is
/// changed in one go, so the two cannot part. docs/reference/ground-rounding.md.
/// The new height is one function of the place on the map, h + w (S - h). h is the old ground, S the same ground blurred, and
/// w falls to nothing near everything that has to stay: walls, buildings, trees, shores, steep rock, caves and open edges.
/// Triangles are split along shared edges only, always for all triangles at that edge, so no gap can open.
/// </summary>
internal sealed class GroundRounding
{
    internal sealed record Settings
    {
        /// <summary>The width of the blur. A ridge is round over about twice this to each side.</summary>
        public float Blur { get; init; } = 3f;
        /// <summary>How far from fixed things the ground gets back to its old height.</summary>
        public float Taper { get; init; } = 6f;
        /// <summary>The largest change of height.</summary>
        public float Most { get; init; } = 2.5f;
        /// <summary>How far the triangles may be off the round shape.</summary>
        public float Error { get; init; } = .25f;
        /// <summary>Folds that would change by less stay as they are. There are many, and nobody sees them.</summary>
        public float Least { get; init; } = .2f;
        /// <summary>Only takes ground away, so that nothing ends up below it.</summary>
        public bool LowerOnly { get; init; }
        /// <summary>Changes no shape, only the way the light falls.</summary>
        public bool LightOnly { get; init; }
    }

    private const float GroundSlope = .3f, LandMeters = 200f, Weld = 100f, ShortestEdge = 2.5f;
    /// <summary>After about six rounds only needles are left, rows of corners that are almost in one line. Cutting them goes on forever.</summary>
    private const int MostRounds = 10;

    private struct Corner { public int Point; public Vector3 Normal; public Vector2 Uv; }
    private struct Tri
    {
        public Corner A, B, C;
        public int Source;
        /// <summary>Fits the round shape already.</summary>
        public bool Fits;
    }

    private readonly Settings _set;
    private readonly Action<string> _log;
    private readonly List<Vector3> _points = [];
    private readonly Dictionary<(int, int, int), int> _byPlace = [];
    private List<Tri> _tris = [];
    private float _minX, _minZ, _cell = .75f;
    private int _wide, _deep;
    private float[] _height = [], _smooth = [], _weight = [];

    public float LargestDrop { get; private set; }
    public float LargestRise { get; private set; }

    private GroundRounding(Settings set, Action<string> log) => (_set, _log) = (set, log);

    /// <param name="unitScale">The primitives are in the units of the glTF, the collision is in meters already.</param>
    public static float[] Apply(GltfContent content, float[] collision, float unitScale, Settings set, Action<string> log)
        => new GroundRounding(set, log).Run(content, collision, unitScale);

    private float[] Run(GltfContent content, float[] collision, float scale)
    {
        // Source: the number of the primitive, or -1 for collision.
        for (int p = 0; p < content.Primitives.Count; p++)
        {
            var prim = content.Primitives[p];
            bool normals = prim.Normals.Length == prim.Positions.Length, uvs = prim.Uvs.Length / 2 == prim.Positions.Length / 3;
            Corner At(int i) => new()
            {
                Point = PointAt(new Vector3(prim.Positions[i * 3], prim.Positions[i * 3 + 1], prim.Positions[i * 3 + 2]) * scale),
                Normal = normals ? new Vector3(prim.Normals[i * 3], prim.Normals[i * 3 + 1], prim.Normals[i * 3 + 2]) : Vector3.Zero,
                Uv = uvs ? new Vector2(prim.Uvs[i * 2], prim.Uvs[i * 2 + 1]) : Vector2.Zero,
            };
            for (int t = 0; t + 2 < prim.Indices.Length; t += 3)
                _tris.Add(new Tri { A = At(prim.Indices[t]), B = At(prim.Indices[t + 1]), C = At(prim.Indices[t + 2]), Source = p });
        }
        for (int t = 0; t + 8 < collision.Length; t += 9)
        {
            Corner At(int k) => new() { Point = PointAt(new Vector3(collision[t + k], collision[t + k + 1], collision[t + k + 2])) };
            _tris.Add(new Tri { A = At(0), B = At(3), C = At(6), Source = -1 });
        }
        int drawnBefore = _tris.Count(t => t.Source >= 0), solidBefore = _tris.Count - drawnBefore;

        bool Opaque(int source) => source < 0 || content.Primitives[source].MaterialIndex is var m
            && (m < 0 || m >= content.Materials.Count || content.Materials[m] is { AlphaMode: "OPAQUE" } mat && mat.BaseColorFactor[3] >= .99f);
        var water = Water(content.Primitives.Count, Opaque);
        // What is solid but not seen: EverQuest shuts its zones in a box, whose lid touches the land in some of them.
        static (int, int, int) Corners(in Tri t) { int a = t.A.Point, b = t.B.Point, c = t.C.Point, low = Math.Min(a, Math.Min(b, c)), high = Math.Max(a, Math.Max(b, c)); return (low, a + b + c - low - high, high); }
        var seen = _tris.Where(t => t.Source >= 0).Select(t => Corners(t)).ToHashSet();
        var land = Land(t => Opaque(t.Source) && (t.Source < 0 ? seen.Contains(Corners(t)) : !water[t.Source]));

        // Triangles that are not land stay exactly as they are.
        var others = new List<Tri>();
        var work = new List<Tri>();
        for (int i = 0; i < _tris.Count; i++) (land[i] ? work : others).Add(_tris[i]);
        int openDrawn = OpenEdges(work, true).Count, openSolid = OpenEdges(work, false).Count, mended = 0, rounds = 0;
        if (!_set.LightOnly)
        {
            mended = MendJoints(work);
            _tris = [.. work, .. others];
            Measure(i => i < work.Count && MathF.Abs(Way(_tris[i]).Y) > GroundSlope, i => _tris[i].Source is >= 0 and var p && water[p] && MathF.Abs(Way(_tris[i]).Y) > .99f, [.. OpenEdges(work, true), .. OpenEdges(work, false)]);
            var known = new HashSet<(int, int)>();
            for (; rounds < MostRounds; rounds++)
            {
                var split = Marks(work, known);
                if (split.Count == 0) break;
                work = Split(work, split);
            }
        }
        int openDrawnAfter = OpenEdges(work, true).Count, openSolidAfter = OpenEdges(work, false).Count;

        // Which way the stored normals are turned, see ZoneNormals in the game.
        float straight = 0, turned = 0;
        foreach (var t in work)
            if (t.Source >= 0)
            {
                var way = Way(t);
                straight += MathF.Max(0, Vector3.Dot(way, t.A.Normal));
                turned += MathF.Max(0, Vector3.Dot(way, Turn(t.A.Normal)));
            }
        bool turn = turned > straight;

        // Only corners of ground may move. Where ground meets something else the weight is nothing already; this makes sure.
        var isGround = new bool[_points.Count];
        var isFixed = new bool[_points.Count];
        foreach (var t in work)
        {
            bool g = MathF.Abs(Way(t).Y) > GroundSlope;
            foreach (int p in (int[])[t.A.Point, t.B.Point, t.C.Point]) (g ? isGround : isFixed)[p] = true;
        }
        foreach (var t in others) foreach (int p in (int[])[t.A.Point, t.B.Point, t.C.Point]) isFixed[p] = true;
        var moved = _points.ToArray();
        int held = 0, count = 0;
        double sum = 0;
        for (int p = 0; p < moved.Length; p++)
        {
            if (!isGround[p] || _set.LightOnly) continue;
            float change = Change(_points[p]);
            if (change == 0) continue;
            if (isFixed[p]) { if (MathF.Abs(change) > .01f) held++; continue; }
            moved[p].Y += change;
            count++;
            sum += MathF.Abs(change);
        }

        foreach (var (a, b) in OpenEdges(work, true).Concat(OpenEdges(work, false))) isFixed[a] = isFixed[b] = true;
        int flattened = _set.LightOnly ? 0 : KeepThinOnesFlat(work, moved, p => isGround[p] && !isFixed[p]);
        for (int p = 0; p < moved.Length; p++) (LargestDrop, LargestRise) = (MathF.Max(LargestDrop, _points[p].Y - moved[p].Y), MathF.Max(LargestRise, moved[p].Y - _points[p].Y));

        var flat = new Vector3[moved.Length];
        foreach (var t in work)
        {
            if (t.Source < 0) continue;
            var way = Vector3.Cross(moved[t.B.Point] - moved[t.A.Point], moved[t.C.Point] - moved[t.A.Point]);
            if (way.Y <= GroundSlope * way.Length()) continue;
            flat[t.A.Point] += way; flat[t.B.Point] += way; flat[t.C.Point] += way;
        }
        Vector3 Light(in Corner c, bool ground)
        {
            if (!ground || flat[c.Point] == Vector3.Zero) return c.Normal;
            float w = _set.LightOnly ? 1f : Weight(_points[c.Point]);
            if (w <= 0) return c.Normal;
            var own = Vector3.Normalize(flat[c.Point]);
            var old = turn ? Turn(c.Normal) : c.Normal;
            var mixed = Vector3.Normalize(Vector3.Lerp(old == Vector3.Zero ? own : old, own, w));
            return turn ? Turn(mixed) : mixed;
        }

        // Back into the primitives and the collision.
        var drawn = new List<Tri>[content.Primitives.Count];
        for (int p = 0; p < drawn.Length; p++) drawn[p] = [];
        var solid = new List<float>();
        int drawnAfter = 0, folded = 0;
        foreach (var (list, isLand) in new[] { (work, true), (others, false) })
            foreach (var t in list)
            {
                if (t.Source >= 0) { drawn[t.Source].Add(t); drawnAfter++; }
                else foreach (int p in (int[])[t.A.Point, t.B.Point, t.C.Point]) { solid.Add(moved[p].X); solid.Add(moved[p].Y); solid.Add(moved[p].Z); }
                if (isLand && Way(t).Y * Vector3.Cross(moved[t.B.Point] - moved[t.A.Point], moved[t.C.Point] - moved[t.A.Point]).Y < 0) folded++;
            }
        for (int p = 0; p < drawn.Length; p++)
        {
            if (drawn[p].Count == 0) continue;
            var prim = content.Primitives[p];
            var (positions, normals, uvs) = (new List<float>(), new List<float>(), new List<float>());
            bool hasNormals = prim.Normals.Length == prim.Positions.Length, hasUvs = prim.Uvs.Length / 2 == prim.Positions.Length / 3;
            foreach (var t in drawn[p])
            {
                bool ground = Way(t).Y > GroundSlope;
                foreach (var c in (Corner[])[t.A, t.B, t.C])
                {
                    var at = moved[c.Point] / scale;
                    var n = isGround[c.Point] ? Light(c, ground) : c.Normal;
                    positions.Add(at.X); positions.Add(at.Y); positions.Add(at.Z);
                    if (hasNormals) { normals.Add(n.X); normals.Add(n.Y); normals.Add(n.Z); }
                    if (hasUvs) { uvs.Add(c.Uv.X); uvs.Add(c.Uv.Y); }
                }
            }
            (prim.Positions, prim.Normals, prim.Uvs, prim.Indices) = (positions.ToArray(), normals.ToArray(), uvs.ToArray(), Enumerable.Range(0, positions.Count / 3).ToArray());
        }
        // Ground that became nearly a wall.
        int slivers = work.Count(t => MathF.Abs(Way(t).Y) > .6f && Vector3.Normalize(Vector3.Cross(moved[t.B.Point] - moved[t.A.Point], moved[t.C.Point] - moved[t.A.Point])) is var now && MathF.Abs(now.Y) < .45f);
        int loose = OpenEdges(work, true).Concat(OpenEdges(work, false)).Count(e => moved[e.Item1] != _points[e.Item1] || moved[e.Item2] != _points[e.Item2]);
        _log($"  rounded ground ({(_set.LightOnly ? "light only" : $"blur {_set.Blur:0.#} m, at most {_set.Most:0.#} m{(_set.LowerOnly ? ", down only" : "")}")}):");
        _log($"    drawn {drawnBefore:N0} -> {drawnAfter:N0} triangles, solid {solidBefore:N0} -> {solid.Count / 9:N0}, {rounds} rounds, {mended} loose joints closed");
        _log($"    height: down at most {LargestDrop:0.00} m, up at most {LargestRise:0.00} m, {count:N0} corners moved by {(count > 0 ? sum / count : 0):0.00} m on average");
        _log($"    open edges: drawn {openDrawn:N0} -> {openDrawnAfter:N0}, solid {openSolid:N0} -> {openSolidAfter:N0}; loose edges moved {loose}, folded triangles {folded}, corners held back {held}, corners kept level with thin triangles {flattened:N0}, steep slivers {slivers}");
        return solid.ToArray();
    }

    private static Vector3 Turn(Vector3 n) => new(-n.X, -n.Z, -n.Y);

    /// <summary>Which way a triangle faces, with length 1.</summary>
    private Vector3 Way(in Tri t)
    {
        var n = Vector3.Cross(_points[t.B.Point] - _points[t.A.Point], _points[t.C.Point] - _points[t.A.Point]);
        float length = n.Length();
        return length > 1e-9f ? n / length : Vector3.Zero;
    }

    /// <summary>One number for each place. The drawn and the solid ground come from two files that round a little differently.</summary>
    private int PointAt(Vector3 at)
    {
        int x = (int)MathF.Round(at.X * Weld), y = (int)MathF.Round(at.Y * Weld), z = (int)MathF.Round(at.Z * Weld);
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
                for (int dz = -1; dz <= 1; dz++)
                    if (_byPlace.TryGetValue((x + dx, y + dy, z + dz), out int known) && Vector3.DistanceSquared(_points[known], at) < 1e-4f * .25f) return known;
        _byPlace.TryAdd((x, y, z), _points.Count);
        _points.Add(at);
        return _points.Count - 1;
    }

    /// <summary>
    /// The opaque triangles that hang together over a wide area.
    /// </summary>
    private bool[] Land(Func<Tri, bool> opaque)
    {
        var root = new int[_points.Count];
        for (int i = 0; i < root.Length; i++) root[i] = i;
        int Find(int p) { while (root[p] != p) p = root[p] = root[root[p]]; return p; }
        var use = new bool[_tris.Count];
        for (int i = 0; i < use.Length; i++)
        {
            if (!(use[i] = opaque(_tris[i]))) continue;
            root[Find(_tris[i].A.Point)] = Find(_tris[i].B.Point);
            root[Find(_tris[i].B.Point)] = Find(_tris[i].C.Point);
        }
        var box = new Dictionary<int, (Vector3 Low, Vector3 High)>();
        var drawn = new HashSet<int>();
        for (int i = 0; i < use.Length; i++)
        {
            if (!use[i]) continue;
            var t = _tris[i];
            int r = Find(t.A.Point);
            if (t.Source >= 0) drawn.Add(r);
            var b = box.GetValueOrDefault(r, (new Vector3(float.MaxValue), new Vector3(float.MinValue)));
            foreach (int p in (int[])[t.A.Point, t.B.Point, t.C.Point]) b = (Vector3.Min(b.Item1, _points[p]), Vector3.Max(b.Item2, _points[p]));
            box[r] = b;
        }
        for (int i = 0; i < use.Length; i++)
            if (use[i]) { int r = Find(_tris[i].A.Point); var b = box[r]; use[i] = drawn.Contains(r) && MathF.Max(b.High.X - b.Low.X, b.High.Z - b.Low.Z) >= LandMeters; }
        return use;
    }

    /// <summary>What is seen but not solid, as water. It stays flat, and so does what lies under it.</summary>
    private bool[] Water(int primitives, Func<int, bool> opaque)
    {
        bool collided = _tris.Any(t => t.Source < 0);
        var solid = new bool[_points.Count];
        foreach (var t in _tris) if (t.Source < 0) solid[t.A.Point] = solid[t.B.Point] = solid[t.C.Point] = true;
        var (count, on) = (new int[primitives], new int[primitives]);
        foreach (var t in _tris)
            if (t.Source >= 0) foreach (int p in (int[])[t.A.Point, t.B.Point, t.C.Point]) { count[t.Source]++; if (solid[p]) on[t.Source]++; }
        return [.. Enumerable.Range(0, primitives).Select(p => collided && opaque(p) && on[p] < count[p] * .5f)];
    }

    private void Measure(Func<int, bool> ground, Func<int, bool> water, List<(int, int)> open)
    {
        float maxX = float.MinValue, maxZ = float.MinValue;
        (_minX, _minZ) = (float.MaxValue, float.MaxValue);
        for (int i = 0; i < _tris.Count; i++)
        {
            if (!ground(i)) continue;
            foreach (int p in (int[])[_tris[i].A.Point, _tris[i].B.Point, _tris[i].C.Point])
            {
                var at = _points[p];
                (_minX, _minZ, maxX, maxZ) = (MathF.Min(_minX, at.X), MathF.Min(_minZ, at.Z), MathF.Max(maxX, at.X), MathF.Max(maxZ, at.Z));
            }
        }
        if (maxX < _minX) { _wide = _deep = 0; return; }
        // The largest zones get a coarser grid.
        _cell = MathF.Max(_cell, MathF.Sqrt((maxX - _minX) * (maxZ - _minZ) / 50_000_000f));
        (_wide, _deep) = ((int)((maxX - _minX) / _cell) + 2, (int)((maxZ - _minZ) / _cell) + 2);
        var (height, sea) = (new float[_wide * _deep], new float[_wide * _deep]);
        var stay = new bool[_wide * _deep];
        Array.Fill(height, float.NaN);
        Array.Fill(sea, float.MinValue);
        Each(ground, (at, y) => { if (!(height[at] >= y)) height[at] = y; });
        Each(water, (at, y) => sea[at] = MathF.Max(sea[at], y));
        // Two grounds above each other: a cave, a tunnel, a floor or a bridge. An island may stand on the bottom of the sea.
        Each(ground, (at, y) => stay[at] |= height[at] - y > .15f && !(y < sea[at] && height[at] > sea[at] + 1f));
        for (int i = 0; i < stay.Length; i++) stay[i] |= height[i] < sea[i] + 1f;

        void Each(Func<int, bool> which, Action<int, float> put)
        {
            for (int i = 0; i < _tris.Count; i++)
            {
                if (!which(i)) continue;
                Vector3 a = _points[_tris[i].A.Point], b = _points[_tris[i].B.Point], c = _points[_tris[i].C.Point];
                float area = (b.X - a.X) * (c.Z - a.Z) - (c.X - a.X) * (b.Z - a.Z);
                if (MathF.Abs(area) < 1e-7f) continue;
                int toZ = Math.Min(_deep - 1, Row(MathF.Max(a.Z, MathF.Max(b.Z, c.Z))) + 1), toX = Math.Min(_wide - 1, Column(MathF.Max(a.X, MathF.Max(b.X, c.X))) + 1);
                for (int z = Math.Max(0, Row(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)))); z <= toZ; z++)
                    for (int x = Math.Max(0, Column(MathF.Min(a.X, MathF.Min(b.X, c.X)))); x <= toX; x++)
                    {
                        float px = _minX + x * _cell - a.X, pz = _minZ + z * _cell - a.Z;
                        float v = (px * (c.Z - a.Z) - (c.X - a.X) * pz) / area, w = ((b.X - a.X) * pz - px * (b.Z - a.Z)) / area;
                        if (v < -1e-4f || w < -1e-4f || v + w > 1.0001f) continue;
                        put(z * _wide + x, a.Y + v * (b.Y - a.Y) + w * (c.Y - a.Y));
                    }
            }
        }
        for (int i = 0; i < height.Length; i++) if (float.IsNaN(height[i])) stay[i] = true;

        // Everything else that comes near the ground holds it where it is.
        float low = float.MaxValue, high = float.MinValue;
        foreach (float h in height) if (!float.IsNaN(h)) (low, high) = (MathF.Min(low, h), MathF.Max(high, h));
        Parallel.For(0, _tris.Count, i =>
        {
            if (ground(i) || water(i)) return;
            Vector3 a = _points[_tris[i].A.Point], b = _points[_tris[i].B.Point], c = _points[_tris[i].C.Point];
            // Most of all the unseen box around the zone, whose sides are huge.
            if (MathF.Min(a.Y, MathF.Min(b.Y, c.Y)) > high + 1f || MathF.Max(a.Y, MathF.Max(b.Y, c.Y)) < low - 1f) return;
            float longest = MathF.Max(Vector3.Distance(a, b), MathF.Max(Vector3.Distance(b, c), Vector3.Distance(c, a)));
            int steps = Math.Clamp((int)MathF.Ceiling(longest / _cell), 1, 3000);
            for (int s = 0; s <= steps; s++)
                for (int r = 0; r <= steps - s; r++)
                {
                    var at = a + (b - a) * ((float)s / steps) + (c - a) * ((float)r / steps);
                    int x = Column(at.X + _cell / 2), z = Row(at.Z + _cell / 2);
                    if (x < 0 || z < 0 || x >= _wide || z >= _deep) continue;
                    float h = height[z * _wide + x];
                    if (at.Y > h - 1f && at.Y < h + 1f) stay[z * _wide + x] = true;
                }
        });

        // A loose edge has nothing beside it that would move along.
        foreach (var (from, to) in open)
        {
            Vector3 a = _points[from], b = _points[to];
            int steps = Math.Clamp((int)MathF.Ceiling(Vector3.Distance(a, b) / _cell * 2), 1, 5000);
            for (int s = 0; s <= steps; s++)
            {
                var at = Vector3.Lerp(a, b, (float)s / steps);
                int x = Column(at.X + _cell / 2), z = Row(at.Z + _cell / 2);
                if (x >= 0 && z >= 0 && x < _wide && z < _deep) stay[z * _wide + x] = true;
            }
        }

        float[] far = Distances(stay);
        _height = height;
        _weight = new float[far.Length];
        for (int i = 0; i < far.Length; i++)
        {
            float w = Math.Clamp((far[i] - 2.2f * _cell) / _set.Taper, 0f, 1f);
            _weight[i] = w * w * (3 - 2 * w);
        }
        _smooth = Blurred(height);
    }

    private int Column(float x) => (int)MathF.Floor((x - _minX) / _cell);
    private int Row(float z) => (int)MathF.Floor((z - _minZ) / _cell);

    /// <summary>Meters to the nearest marked cell, exact enough for a taper (two sweeps).</summary>
    private float[] Distances(bool[] stay)
    {
        var d = new float[stay.Length];
        for (int i = 0; i < d.Length; i++) d[i] = stay[i] || i % _wide == 0 || i % _wide == _wide - 1 || i < _wide || i >= d.Length - _wide ? 0 : 1e6f;
        float side = _cell, corner = _cell * 1.41421f;
        for (int z = 1; z < _deep; z++)
            for (int x = 1; x < _wide - 1; x++)
            {
                int i = z * _wide + x;
                d[i] = MathF.Min(d[i], MathF.Min(MathF.Min(d[i - 1], d[i - _wide]) + side, MathF.Min(d[i - _wide - 1], d[i - _wide + 1]) + corner));
            }
        for (int z = _deep - 2; z >= 0; z--)
            for (int x = _wide - 2; x > 0; x--)
            {
                int i = z * _wide + x;
                d[i] = MathF.Min(d[i], MathF.Min(MathF.Min(d[i + 1], d[i + _wide]) + side, MathF.Min(d[i + _wide - 1], d[i + _wide + 1]) + corner));
            }
        return d;
    }

    private float[] Blurred(float[] height)
    {
        int reach = Math.Max(1, (int)MathF.Ceiling(_set.Blur * 2.5f / _cell));
        var bell = new float[reach + 1];
        for (int k = 0; k <= reach; k++) bell[k] = MathF.Exp(-.5f * k * k * _cell * _cell / (_set.Blur * _set.Blur));
        var values = new float[height.Length];
        var parts = new float[height.Length];
        for (int i = 0; i < height.Length; i++) if (!float.IsNaN(height[i])) (values[i], parts[i]) = (height[i], 1f);
        foreach (int step in (int[])[1, _wide])
        {
            var (nextValues, nextParts) = (new float[height.Length], new float[height.Length]);
            Parallel.For(0, _deep, z =>
            {
                for (int x = 0; x < _wide; x++)
                {
                    int i = z * _wide + x, place = step == 1 ? x : z, end = step == 1 ? _wide : _deep;
                    float v = 0, p = 0;
                    for (int k = -reach; k <= reach; k++)
                    {
                        if (place + k < 0 || place + k >= end) continue;
                        float b = bell[Math.Abs(k)];
                        v += b * values[i + k * step];
                        p += b * parts[i + k * step];
                    }
                    (nextValues[i], nextParts[i]) = (v, p);
                }
            });
            (values, parts) = (nextValues, nextParts);
        }
        for (int i = 0; i < values.Length; i++) values[i] = parts[i] > 1e-6f ? values[i] / parts[i] : 0f;
        return values;
    }

    private float Between(float[] grid, float x, float z)
    {
        float gx = Math.Clamp((x - _minX) / _cell, 0, _wide - 1.001f), gz = Math.Clamp((z - _minZ) / _cell, 0, _deep - 1.001f);
        int ix = (int)gx, iz = (int)gz, i = iz * _wide + ix;
        (gx, gz) = (gx - ix, gz - iz);
        return (grid[i] * (1 - gx) + grid[i + 1] * gx) * (1 - gz) + (grid[i + _wide] * (1 - gx) + grid[i + _wide + 1] * gx) * gz;
    }

    private float Weight(Vector3 at) => _weight.Length == 0 ? 0 : Between(_weight, at.X, at.Z);

    /// <summary>How much the old ground at a place goes up or down.</summary>
    private float Change(Vector3 at)
    {
        float w = Weight(at);
        if (w <= 0) return 0;
        // The upper of two grounds is measured. Anything that is not on it stays.
        if (MathF.Abs(Between(_height, at.X, at.Z) - at.Y) > 1.5f) return 0;
        float change = Between(_smooth, at.X, at.Z) - at.Y;
        if (_set.LowerOnly && change > 0) return 0;
        change = MathF.CopySign(MathF.Max(0f, MathF.Abs(change) - _set.Least), change);
        // Eases into the limit instead of cutting off a flat top.
        return w * _set.Most * MathF.Tanh(change / _set.Most);
    }

    private static (int, int) Edge(int a, int b) => a < b ? (a, b) : (b, a);

    /// <summary>Edges that belong to one triangle only: the rim of the land, and every place where one can look or fall through.</summary>
    private static List<(int, int)> OpenEdges(List<Tri> tris, bool drawn)
    {
        var count = new Dictionary<(int, int), int>();
        foreach (var t in tris)
        {
            if (t.Source >= 0 != drawn || t.A.Point == t.B.Point || t.B.Point == t.C.Point || t.C.Point == t.A.Point) continue;
            foreach (var e in ((int, int)[])[Edge(t.A.Point, t.B.Point), Edge(t.B.Point, t.C.Point), Edge(t.C.Point, t.A.Point)])
                count[e] = count.GetValueOrDefault(e) + 1;
        }
        return count.Where(c => c.Value == 1).Select(c => c.Key).ToList();
    }

    /// <summary>
    /// A corner of one triangle in the middle of its neighbour's edge. Unmoved it does no harm, but the edge would stay straight
    /// while the corner moves. The edge gets a corner there too.
    /// </summary>
    private int MendJoints(List<Tri> tris)
    {
        const float bucket = 4f;
        var near = new Dictionary<(int, int), List<int>>();
        foreach (int p in tris.SelectMany(t => (int[])[t.A.Point, t.B.Point, t.C.Point]).Distinct())
        {
            var key = ((int)MathF.Floor(_points[p].X / bucket), (int)MathF.Floor(_points[p].Z / bucket));
            if (!near.TryGetValue(key, out var list)) near[key] = list = [];
            list.Add(p);
        }
        int mended = 0;
        var seen = new HashSet<(int, int)>();
        for (int round = 0; round < 24; round++)
        {
            // An edge without a corner on it stays that way, because no new corners come up here.
            var edges = new List<(int, int)>();
            foreach (var t in tris) foreach (var e in Edges(t)) if (e.Item1 != e.Item2 && seen.Add(e)) edges.Add(e);
            var found = new int[edges.Count];
            Parallel.For(0, found.Length, i => found[i] = On(edges[i]));
            var split = new Dictionary<(int, int), int>();
            for (int i = 0; i < found.Length; i++) if (found[i] >= 0) { split[edges[i]] = found[i]; seen.Remove(edges[i]); }
            if (split.Count == 0) break;
            mended += split.Count;
            var next = Split(tris, split);
            tris.Clear();
            tris.AddRange(next);
        }
        return mended;

        // The corner nearest to the middle of an edge, or -1.
        int On((int, int) e)
        {
            Vector3 a = _points[e.Item1], b = _points[e.Item2], way = b - a;
            float length = way.Length();
            if (length < .1f) return -1;
            int best = -1;
            float middle = 1f;
            int steps = (int)(length / bucket * 2) + 1;
            var visited = new HashSet<(int, int)>();
            for (int s = 0; s <= steps; s++)
            {
                var at = a + way * ((float)s / steps);
                for (int ox = -1; ox <= 1; ox += 2)
                    for (int oz = -1; oz <= 1; oz += 2)
                    {
                        var key = ((int)MathF.Floor((at.X + ox * .05f) / bucket), (int)MathF.Floor((at.Z + oz * .05f) / bucket));
                        if (!visited.Add(key) || !near.TryGetValue(key, out var list)) continue;
                        foreach (int p in list)
                        {
                            if (p == e.Item1 || p == e.Item2) continue;
                            float along = Vector3.Dot(_points[p] - a, way) / (length * length);
                            if (along * length < .02f || (1 - along) * length < .02f || Vector3.DistanceSquared(a + way * along, _points[p]) > .015f * .015f) continue;
                            if (MathF.Abs(along - .5f) < middle) (best, middle) = (p, MathF.Abs(along - .5f));
                        }
                    }
            }
            return best;
        }
    }

    /// <summary>
    /// EverQuest's ground has triangles that are nearly a line, for example where one side of an edge has more corners than the other.
    /// When their corners move differently, such a triangle stands up as a dark ridge. So the three share the difference until it is
    /// small beside the triangle's height. Each step moves them as little as it can.
    /// </summary>
    /// <returns>The corners that moved by more than two centimeters for this.</returns>
    private int KeepThinOnesFlat(List<Tri> tris, Vector3[] moved, Func<int, bool> free)
    {
        const float thin = 1.5f, slope = .3f;
        var rows = new List<(int C, int A, int B, float At, float May, float Share)>();
        var once = new HashSet<(int, int, int)>();
        foreach (var t in tris)
        {
            int a = t.A.Point, b = t.B.Point, c = t.C.Point;
            for (int turn = 0; turn < 2 && !(Far(a, b) >= Far(b, c) && Far(a, b) >= Far(c, a)); turn++) (a, b, c) = (b, c, a);
            if (MathF.Abs(Way(t).Y) <= GroundSlope) continue;
            Vector3 way = _points[b] - _points[a], to = _points[c] - _points[a];
            float at = Math.Clamp(Vector3.Dot(to, way) / MathF.Max(1e-9f, way.LengthSquared()), 0, 1), height = Vector3.Distance(to, way * at);
            if (height > thin) continue;
            float share = (free(c) ? 1 : 0) + (free(a) ? (1 - at) * (1 - at) : 0) + (free(b) ? at * at : 0);
            var (low, high) = Edge(a, b);
            if (share > .01f && once.Add((c, low, high))) rows.Add((c, a, b, at, height * slope, share));
        }
        var up = new float[moved.Length];
        for (int i = 0; i < up.Length; i++) up[i] = moved[i].Y - _points[i].Y;
        for (int round = 0; round < 300; round++)
        {
            float most = 0;
            foreach (var r in rows)
            {
                float off = up[r.C] - up[r.A] * (1 - r.At) - up[r.B] * r.At, over = MathF.Abs(off) - r.May;
                if (over <= .002f) continue;
                most = MathF.Max(most, over);
                float step = MathF.CopySign(over, off) / r.Share;
                if (free(r.C)) up[r.C] -= step;
                if (free(r.A)) up[r.A] += step * (1 - r.At);
                if (free(r.B)) up[r.B] += step * r.At;
            }
            if (most < .005f) break;
        }
        int count = 0;
        foreach (int p in rows.SelectMany(r => (int[])[r.A, r.B, r.C]).Distinct())
        {
            float y = _points[p].Y + up[p];
            if (MathF.Abs(y - moved[p].Y) > .02f) count++;
            if (free(p)) moved[p].Y = y;
        }
        return count;

        float Far(int p, int q) => Vector3.DistanceSquared(_points[p], _points[q]);
    }

    /// <summary>The edges that are too straight for the round shape, each with its new corner.</summary>
    /// <param name="known">The edges that were looked at in earlier rounds. They are cut and gone, or they fit.</param>
    private Dictionary<(int, int), int> Marks(List<Tri> tris, HashSet<(int, int)> known)
    {
        var split = new Dictionary<(int, int), int>();
        // Always a new corner. Taking one that happens to lie close by could leave a sliver open.
        void Mark((int, int) e) { if (split.TryAdd(e, _points.Count)) _points.Add((_points[e.Item1] + _points[e.Item2]) / 2); }
        var open = new List<int>();
        var edges = new List<(int, int)>();
        for (int i = 0; i < tris.Count; i++)
        {
            var t = tris[i];
            if (t.Fits) continue;
            if (MathF.Abs(Way(t).Y) <= GroundSlope) { t.Fits = true; tris[i] = t; continue; }
            open.Add(i);
            foreach (var e in Edges(t)) if (known.Add(e) && Long(e) > ShortestEdge * ShortestEdge) edges.Add(e);
        }
        var bent = new bool[edges.Count];
        Parallel.For(0, bent.Length, i => bent[i] = Bent(_points[edges[i].Item1], _points[edges[i].Item2]));
        for (int i = 0; i < bent.Length; i++) if (bent[i]) Mark(edges[i]);

        // All edges fit, but the middle may not.
        var middle = new bool[open.Count];
        Parallel.For(0, middle.Length, i =>
        {
            var t = tris[open[i]];
            if (Edges(t).Any(split.ContainsKey) || Long(Longest(t)) <= ShortestEdge * ShortestEdge) return;
            Vector3 a = _points[t.A.Point], b = _points[t.B.Point], c = _points[t.C.Point];
            float da = Change(a), db = Change(b), dc = Change(c);
            foreach (var (u, v) in ((float, float)[])[(1 / 3f, 1 / 3f), (.6f, .2f), (.2f, .6f), (.2f, .2f)])
                middle[i] |= MathF.Abs(Change(a * (1 - u - v) + b * u + c * v) - (da * (1 - u - v) + db * u + dc * v)) > _set.Error * 1.5f;
        });
        for (int i = 0; i < middle.Length; i++) if (middle[i]) Mark(Longest(tris[open[i]]));
        foreach (int i in open)
            if (tris[i] is var t && !Edges(t).Any(split.ContainsKey)) { t.Fits = true; tris[i] = t; }
        return split;

        float Long((int, int) e) => Vector3.DistanceSquared(_points[e.Item1], _points[e.Item2]);
        (int, int) Longest(in Tri t) { var e = Edges(t); var most = e[0]; foreach (var other in e) if (Long(other) > Long(most)) most = other; return most; }
    }

    private static (int, int)[] Edges(in Tri t) => [Edge(t.A.Point, t.B.Point), Edge(t.B.Point, t.C.Point), Edge(t.C.Point, t.A.Point)];

    private bool Bent(Vector3 a, Vector3 b)
    {
        float from = Change(a), to = Change(b);
        int steps = Math.Clamp((int)(Vector3.Distance(a, b) / _cell), 2, 400);
        for (int s = 1; s < steps; s++)
        {
            float at = (float)s / steps;
            if (MathF.Abs(Change(Vector3.Lerp(a, b, at)) - (from + (to - from) * at)) > _set.Error) return true;
        }
        return false;
    }

    private List<Tri> Split(List<Tri> tris, Dictionary<(int, int), int> split)
    {
        var result = new List<Tri>(tris.Count * 2);
        foreach (var t in tris)
        {
            int ab = split.GetValueOrDefault(Edge(t.A.Point, t.B.Point), -1), bc = split.GetValueOrDefault(Edge(t.B.Point, t.C.Point), -1), ca = split.GetValueOrDefault(Edge(t.C.Point, t.A.Point), -1);
            // Start with the corner after an edge that is cut, so that three cases are left.
            var (a, b, c) = (t.A, t.B, t.C);
            for (int turn = 0; turn < 2 && !(ab >= 0 && (ca < 0 || bc >= 0)); turn++) (a, b, c, ab, bc, ca) = (b, c, a, bc, ca, ab);
            if (ab < 0) { result.Add(t); continue; }
            var m = Middle(a, b, ab);
            if (bc >= 0 && ca >= 0)
            {
                var n = Middle(b, c, bc);
                var o = Middle(c, a, ca);
                Add(a, m, o); Add(m, b, n); Add(o, n, c); Add(m, n, o);
            }
            else if (bc >= 0)
            {
                var n = Middle(b, c, bc);
                Add(m, b, n);
                if (Vector3.DistanceSquared(_points[a.Point], _points[n.Point]) < Vector3.DistanceSquared(_points[m.Point], _points[c.Point])) { Add(a, m, n); Add(a, n, c); }
                else { Add(a, m, c); Add(m, n, c); }
            }
            else { Add(a, m, c); Add(m, b, c); }

            void Add(Corner p, Corner q, Corner r)
            {
                if (p.Point != q.Point && q.Point != r.Point && r.Point != p.Point) result.Add(new Tri { A = p, B = q, C = r, Source = t.Source });
            }
        }
        return result;
    }

    private Corner Middle(in Corner a, in Corner b, int point)
    {
        Vector3 from = _points[a.Point], way = _points[b.Point] - from;
        float at = Math.Clamp(Vector3.Dot(_points[point] - from, way) / MathF.Max(1e-9f, way.LengthSquared()), 0, 1);
        var n = Vector3.Lerp(a.Normal, b.Normal, at);
        return new Corner { Point = point, Uv = Vector2.Lerp(a.Uv, b.Uv, at), Normal = n.LengthSquared() > 1e-12f ? Vector3.Normalize(n) : a.Normal };
    }
}

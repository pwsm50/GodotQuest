using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>
/// Makes the files of a joined zone (JoinedZones) out of those of its parts, in the same form, so that the converter and the game
/// read it like any other. The ground is cut at the seam, objects go with the zone that owns the place they stand on, and the
/// zone lines between the parts are gone. Pictures and the shapes of objects stay in the parts' own files. docs/reference/joined-zones.md
/// </summary>
internal sealed partial class ZoneJoiner
{
    /// <summary>In units of the zone file, ten of EverQuest's. Corners this close to the seam move onto it, so that no slivers are left.</summary>
    private const float OnSeam = .02f;
    /// <summary>How far the same corner may be off in the other zone.</summary>
    private const float SameCorner = .05f;
    /// <summary>The list of solid triangles is rounded to four digits.</summary>
    private const float SameTriangle = .004f;

    private struct Corner { public Vector3 At, Normal; public Vector2 Uv; }
    private sealed class Surface { public int Material; public List<Corner> Corners = []; }

    private readonly JoinedZone _zone;
    private readonly EqZoneRef _target;
    private readonly string _folder;
    private readonly Action<string> _log;

    private ZoneJoiner(JoinedZone zone, EqZoneRef target, Action<string> log)
        => (_zone, _target, _folder, _log, _spots) = (zone, target, Path.GetDirectoryName(target.FileFull)!, log, [.. zone.Seams.Select(_ => new List<Spot>())]);

    public static void Build(JoinedZone zone, EqZoneRef target, Action<string> log)
    {
        foreach (var part in target.Parts)
            if (!part.IsHere || part.CollisionFull == null || !File.Exists(part.CollisionFull) || part.RegionsFull == null || !File.Exists(part.RegionsFull))
                throw new FileNotFoundException($"{zone.Name} is made of {part.Name}, whose files are not complete: {part.FileFull}");
        Directory.CreateDirectory(Path.GetDirectoryName(target.FileFull)!);
        new ZoneJoiner(zone, target, log).Run();
    }

    private void Run()
    {
        var models = _target.Parts.Select(p => new Model(p.FileFull)).ToArray();
        var grounds = new List<Surface>[models.Length];
        FindRidges(models);
        for (int p = 0; p < models.Length; p++) grounds[p] = Ground(models[p], p);
        var seams = new List<Vector3>[_zone.Seams.Count];
        if (_zone.Blend == 0) for (int s = 0; s < seams.Length; s++) seams[s] = Sew(s, grounds);
        else Blend(models, grounds);
        WriteModel(models, grounds);
        WriteWalls(models, seams);
        WriteRegions();
        WriteObjects();
        WriteEmitters();
        _log($"  joined {string.Join(" and ", _target.Parts.Select(p => p.Name))}");
    }

    // ------------------------------------------------------------------------------------------------ places

    // A zone file has -Y of the server as x and X of the server as z, each a tenth.
    private static Vector3 Shift(ZonePart part) => new(-.1f * part.ShiftY, .1f * part.ShiftZ, .1f * part.ShiftX);
    private static float Along(bool x, Vector3 at) => x ? at.Z * 10f : at.X * -10f;
    private float SeamAt(int s) => _zone.Seams[s].At * .1f;
    private bool Owns(int part, Vector3 at) => _zone.At(Along(true, at), Along(false, at)) == _zone.Parts[part];
    private bool IsOnLand(int part, Vector3 at) => Array.Exists(_zone.Parts[part].Lands, l => l.Has(Along(true, at), Along(false, at)));

    /// <summary>One side of a rectangle of land.</summary>
    private readonly record struct Side(bool X, bool From, float At)
    {
        /// <summary>How far a place is inside, counted from this side.</summary>
        public float Inside(Vector3 at) => From ? Along(X, at) * .1f - At * .1f : At * .1f - Along(X, at) * .1f;
        public Vector3 Onto(Vector3 at) => X ? at with { Z = At * .1f } : at with { X = -(At * .1f) };
    }
    private static Side[] SidesOf(Land land) => [.. new Side[] { new(true, true, land.MinX), new(true, false, land.MaxX), new(false, true, land.MinY), new(false, false, land.MaxY) }.Where(s => float.IsFinite(s.At))];

    /// <summary>What of a triangle lies on a part's own land, as triangles.</summary>
    private void Cut(int part, Corner a, Corner b, Corner c, List<Corner> into)
    {
        int start = into.Count;
        foreach (var land in _zone.Parts[part].Lands) Cut(land, a, b, c, into);
        // What only crosses from one piece of a part's land to the next stays whole. More corners would round it differently.
        if (into.Count <= start + 3 || _zone.Parts[part].Lands.Length == 1) return;
        float left = 0;
        for (int i = start; i < into.Count; i += 3) left += Size(into[i], into[i + 1], into[i + 2]);
        if (left < Size(a, b, c) * .9999f) return;
        into.RemoveRange(start, into.Count - start);
        into.AddRange([a, b, c]);

        static float Size(Corner a, Corner b, Corner c) => Vector3.Cross(b.At - a.At, c.At - a.At).Length();
    }

    private static void Cut(Land land, Corner a, Corner b, Corner c, List<Corner> into)
    {
        var body = new List<Corner> { a, b, c };
        foreach (var side in SidesOf(land))
        {
            for (int i = 0; i < body.Count; i++)
                if (side.Inside(body[i].At) is var off && off != 0 && MathF.Abs(off) <= OnSeam) body[i] = body[i] with { At = side.Onto(body[i].At) };
            var kept = new List<Corner>();
            bool any = false;
            for (int i = 0; i < body.Count; i++)
            {
                Corner p = body[i], q = body[(i + 1) % body.Count];
                float here = side.Inside(p.At), there = side.Inside(q.At);
                if (MathF.Abs(here) < .001f) here = 0;
                if (MathF.Abs(there) < .001f) there = 0;
                any |= here > 0;
                if (here >= 0) kept.Add(p);
                if (here > 0 && there < 0 || here < 0 && there > 0)
                {
                    // Always from the same end, so that both sides of an edge get the same corner.
                    var (x, y, u, v) = here > there ? (p, q, here, there) : (q, p, there, here);
                    float t = u / (u - v);
                    var normal = Vector3.Lerp(x.Normal, y.Normal, t);
                    kept.Add(new Corner { At = side.Onto(Vector3.Lerp(x.At, y.At, t)), Normal = normal.LengthSquared() > 1e-9f ? Vector3.Normalize(normal) : x.Normal, Uv = Vector2.Lerp(x.Uv, y.Uv, t) });
                }
            }
            if (!any || kept.Count < 3) return;
            body = kept;
        }
        for (int i = 1; i + 1 < body.Count; i++)
            if (body[0].At != body[i].At && body[i].At != body[i + 1].At && body[0].At != body[i + 1].At) into.AddRange([body[0], body[i], body[i + 1]]);
    }

    // ------------------------------------------------------------------------------------------------ the ground

    /// <summary>The ground of a part as far as it is its own, where it lies in the joined zone.</summary>
    private List<Surface> Ground(Model model, int part)
    {
        var shift = Shift(_zone.Parts[part]);
        var found = new Dictionary<int, Surface>();
        foreach (var raw in model.Read(model.Nodes.Where(model.IsGround)))
        {
            if (!found.TryGetValue(raw.MaterialIndex, out var surface)) found[raw.MaterialIndex] = surface = new Surface { Material = raw.MaterialIndex };
            Corner At(int i) => new()
            {
                At = new Vector3(raw.Positions[i * 3], raw.Positions[i * 3 + 1], raw.Positions[i * 3 + 2]) + shift,
                Normal = raw.Normals.Length > 0 ? new Vector3(raw.Normals[i * 3], raw.Normals[i * 3 + 1], raw.Normals[i * 3 + 2]) : Vector3.UnitY,
                Uv = raw.Uvs.Length > 0 ? new Vector2(raw.Uvs[i * 2], raw.Uvs[i * 2 + 1]) : Vector2.Zero,
            };
            for (int t = 0; t + 2 < raw.Indices.Length; t += 3) surface.Corners.AddRange([At(raw.Indices[t]), At(raw.Indices[t + 1]), At(raw.Indices[t + 2])]);
        }
        CutDown(part, [.. found.Values]);
        foreach (var surface in found.Values)
        {
            var own = new List<Corner>(surface.Corners.Count);
            for (int t = 0; t < surface.Corners.Count; t += 3) Cut(part, surface.Corners[t], surface.Corners[t + 1], surface.Corners[t + 2], own);
            surface.Corners = own;
        }
        if (found.Count == 0) throw new InvalidDataException($"{_target.Parts[part].Name} has no ground.");
        return found.Values.ToList();
    }

    /// <summary>
    /// Both sides of a seam have the same shape but not the same corners, because EverQuest cut the ground of each zone into its
    /// own pieces. Afterwards every corner of one side is a corner of the other too, so no crack can open. Returns the corners.
    /// </summary>
    private List<Vector3> Sew(int s, List<Surface>[] grounds)
    {
        var seam = _zone.Seams[s];
        var both = (List<Surface>[])[grounds[seam.First], grounds[seam.Second]];
        var sides = (Vector3[][])[Corners(both[0]), Corners(both[1])];
        if (sides.Any(x => x.Length < 2)) throw new InvalidDataException("The parts of the joined zone do not touch.");
        var all = sides[0].ToList();
        foreach (var at in sides[1]) if (all.All(v => Vector3.Distance(v, at) > SameCorner)) all.Add(at);
        float apart = 0;
        foreach (int side in (int[])[0, 1])
        {
            var edges = Edges(both[side]);
            foreach (var at in sides[1 - side]) apart = MathF.Max(apart, edges.Min(e => Distance(at, e.A, e.B)));
        }
        foreach (var surface in both[0].Concat(both[1])) surface.Corners = Stitch(s, surface.Corners, all);
        _log($"  seam at {SeamAt(s) * 10:0.#}: {all.Count} corners, the two grounds are at most {apart * 304.8f:0.0} cm apart there");
        if (apart > 1f) throw new InvalidDataException("The parts of the joined zone have different ground at the seam.");
        return all;

        Vector3[] Corners(List<Surface> ground) => ground.SelectMany(g => g.Corners).Select(c => c.At).Where(v => IsOn(s, v)).Distinct().ToArray();
        List<(Vector3 A, Vector3 B)> Edges(List<Surface> ground)
        {
            var found = new List<(Vector3, Vector3)>();
            foreach (var c in ground.Select(g => g.Corners))
                for (int i = 0; i < c.Count; i += 3)
                    for (int k = 0; k < 3; k++)
                        if (IsOn(s, c[i + k].At) && IsOn(s, c[i + (k + 1) % 3].At)) found.Add((c[i + k].At, c[i + (k + 1) % 3].At));
            return found;
        }
    }

    private bool IsOn(int seam, Vector3 at) => _zone.Seams[seam] is var s && MathF.Abs((s.AlongX ? at.Z : -at.X) - SeamAt(seam)) < .0005f
        && Along(!s.AlongX, at) is var beside && beside > s.From - .1f && beside < s.To + .1f;

    private static float Distance(Vector3 p, Vector3 a, Vector3 b)
        => Vector3.Distance(p, Vector3.Lerp(a, b, Math.Clamp(Vector3.Dot(p - a, b - a) / MathF.Max(1e-9f, Vector3.DistanceSquared(a, b)), 0, 1)));

    /// <summary>Gives triangles at a seam all corners that lie on their edge there.</summary>
    private List<Corner> Stitch(int s, List<Corner> corners, List<Vector3> seam)
    {
        var made = new List<Corner>(corners.Count);
        for (int t = 0; t < corners.Count; t += 3)
        {
            Corner[] c = [Snap(corners[t]), Snap(corners[t + 1]), Snap(corners[t + 2])];
            int k = Array.FindIndex((int[])[0, 1, 2], i => IsOn(s, c[i].At) && IsOn(s, c[(i + 1) % 3].At));
            if (k < 0) { made.AddRange(c); continue; }
            Corner a = c[k], b = c[(k + 1) % 3], tip = c[(k + 2) % 3];
            float long2 = Vector3.DistanceSquared(a.At, b.At);
            if (long2 < 1e-9f) continue;
            var between = seam.Where(v => v != a.At && v != b.At && Distance(v, a.At, b.At) <= SameCorner).Select(v => (V: v, T: Vector3.Dot(v - a.At, b.At - a.At) / long2)).Where(v => v.T is > 0 and < 1).OrderBy(v => v.T);
            Corner last = a;
            foreach (var (v, at) in between)
            {
                var next = new Corner { At = v, Normal = Vector3.Lerp(a.Normal, b.Normal, at), Uv = Vector2.Lerp(a.Uv, b.Uv, at) };
                if (next.Normal.LengthSquared() > 1e-9f) next.Normal = Vector3.Normalize(next.Normal);
                made.AddRange([last, next, tip]);
                last = next;
            }
            made.AddRange([last, b, tip]);
        }
        return made;

        Corner Snap(Corner c) => IsOn(s, c.At) && seam.MinBy(v => Vector3.DistanceSquared(v, c.At)) is var twin && Vector3.Distance(twin, c.At) <= SameCorner ? c with { At = twin } : c;
    }

    // ------------------------------------------------------------------------------------------------ ground that differs

    /// <summary>A spot on the border of two parts with every layer of ground that both have there, such as a dune and the rock above it.</summary>
    private sealed class Spot
    {
        public required Vector3 At;
        /// <summary>The height in the first and in the second part.</summary>
        public required List<(float First, float Second)> Layers;
    }
    private readonly List<Spot>[] _spots;
    /// <summary>Further apart than this, two layers are not the same ground.</summary>
    private const float SameLayer = 1.5f;
    private static bool IsWater(string material) => System.Text.RegularExpressions.Regex.IsMatch(material, @"(^|_)w\d+$|water|agua", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    /// <summary>
    /// For parts whose common strip was not built quite alike. Both sides of a border get each other's corners there and meet halfway
    /// between their heights. What lies behind follows less and less, up to JoinedZone.Blend away.
    /// </summary>
    private void Blend(Model[] models, List<Surface>[] grounds)
    {
        for (int s = 0; s < _zone.Seams.Count; s++)
        {
            var seam = _zone.Seams[s];
            var sides = (List<(Vector3 A, Vector3 B)>[])[EdgesOn(s, grounds[seam.First]), EdgesOn(s, grounds[seam.Second])];
            // Where three parts share a line, two of them may have nothing but the edge of the world there.
            if (sides.Any(x => x.Count == 0)) continue;
            float T(Vector3 at) => seam.AlongX ? at.X : at.Z;
            var all = sides.SelectMany(x => x).SelectMany(e => (float[])[T(e.A), T(e.B)]).Order().ToList();
            var places = new List<float>();
            foreach (float t in all) if (places.Count == 0 || t - places[^1] > .002f) places.Add(t);
            // Between far corners the difference is a straight line, and so are the spots that say so.
            for (int i = places.Count - 1; i > 0; i--)
                for (int n = (int)((places[i] - places[i - 1]) / 1.5f), k = n; k > 0; k--) places.Insert(i, places[i - 1] + (places[i] - places[i - 1]) * k / (n + 1));
            float most = 0;
            int alone = 0;
            _spots[s] = places.Select(t =>
            {
                List<float> Heights(List<(Vector3 A, Vector3 B)> edges)
                {
                    var found = new List<float>();
                    foreach (var (a, b) in edges)
                    {
                        float x = T(a), y = T(b);
                        if (t < MathF.Min(x, y) - .002f || t > MathF.Max(x, y) + .002f) continue;
                        // An upright edge is a wall and no ground.
                        if (MathF.Abs(x - y) < .002f) continue;
                        float h = a.Y + (b.Y - a.Y) * Math.Clamp((t - x) / (y - x), 0, 1);
                        if (!found.Exists(f => MathF.Abs(f - h) < .002f)) found.Add(h);
                    }
                    return found;
                }
                var (first, second) = (Heights(sides[0]), Heights(sides[1]));
                var layers = first.Where(_ => second.Count > 0).Select(a => (A: a, B: second.MinBy(b => MathF.Abs(a - b)))).Where(l => MathF.Abs(l.A - l.B) < SameLayer && first.MinBy(a => MathF.Abs(a - l.B)) == l.A).ToList();
                if (layers.Count == 0) alone++; else most = MathF.Max(most, layers.Max(l => MathF.Abs(l.A - l.B)));
                return new Spot { At = seam.AlongX ? new(t, 0, SeamAt(s)) : new(-SeamAt(s), 0, t), Layers = layers };
            }).ToList();
            _log($"  seam at {(seam.AlongX ? "X" : "Y")} {seam.At:0.#}: {_spots[s].Count} spots, {alone} with ground of one side only, the two grounds are at most {most * 304.8f:0} cm apart");
        }
        for (int p = 0; p < grounds.Length; p++)
        {
            if (!_zone.Seams.Where((s, i) => _spots[i].Count > 0).Any(s => s.First == p || s.Second == p)) throw new InvalidDataException($"{_target.Parts[p].Name} touches no other part.");
            var names = Items(models[p].Root, "materials").Select(m => (string?)m["name"] ?? "").ToList();
            // A sea is level in both and stays so.
            foreach (var surface in grounds[p]) surface.Corners = Meet(p, surface.Corners, IsWater(names[surface.Material]));
        }
        if (_zone.Cliffs) for (int s = 0; s < _zone.Seams.Count; s++) if (_spots[s].Count > 0) Cliff(s, grounds);
    }

    /// <summary>The solid side of the cliffs. It goes on above them, so that nobody walks over the edge into the other zone.</summary>
    private readonly List<Vector3> _cliffs = [];

    /// <summary>
    /// Closes a border where the ground of one side ends high above the other. The rock leans a little and is uneven, and it has the
    /// look of the higher side's own steep ground.
    /// </summary>
    private void Cliff(int s, List<Surface>[] grounds)
    {
        const int rows = 6;
        const float barrier = 15f;
        var seam = _zone.Seams[s];
        int[] parts = [seam.First, seam.Second];
        var edges = parts.Select(p => EdgesOn(s, grounds[p])).ToArray();
        // Which way the first part lies from here.
        float side = _zone.Parts[seam.First].Lands.Any(l => (seam.AlongX ? l.MinX : l.MinY) == seam.At) ? 1 : -1;
        var toFirst = seam.AlongX ? new Vector3(0, 0, side) : new Vector3(-side, 0, 0);
        var rock = parts.Select(p => Steepest(grounds[p])).ToArray();
        float T(Vector3 at) => seam.AlongX ? at.X : at.Z;
        (float First, float Second)? last = null;
        float before = 0, highest = 0;
        int made = 0;
        foreach (float t in _spots[s].Select(o => T(o.At)))
        {
            var (a, b) = (Heights(edges[0], t), Heights(edges[1], t));
            (float First, float Second)? here = a.Count == 0 || b.Count == 0 ? null : a.SelectMany(x => b.Select(y => (x, y))).MinBy(l => MathF.Abs(l.x - l.y));
            if (last is { } l && here is { } h && t - before < 6f && MathF.Max(MathF.Abs(l.First - l.Second), MathF.Abs(h.First - h.Second)) > .05f)
            {
                // The higher one of the two at the end where they are further apart.
                var far = MathF.Abs(l.First - l.Second) > MathF.Abs(h.First - h.Second) ? l : h;
                int up = far.First > far.Second ? 0 : 1;
                var (surface, scale) = rock[up];
                var faces = up == 0 ? -toFirst : toFirst;
                Vector3 At(float along, (float First, float Second) of, int row)
                {
                    float high = MathF.Max(of.First, of.Second), low = MathF.Min(of.First, of.Second), down = (float)row / rows, tall = high - low;
                    float lean = row == 0 ? 0 : MathF.Min(1f, tall / 3f) * (down * 1.2f + .8f * Rough(along, row));
                    // Down into the ground at its foot.
                    return (seam.AlongX ? new Vector3(along, 0, SeamAt(s)) : new Vector3(-SeamAt(s), 0, along)) + new Vector3(0, high - tall * down - (row == rows ? MathF.Min(.3f, tall) : 0), 0) + (of.First > of.Second == (up == 0) ? faces : -faces) * lean;
                }
                for (int row = 0; row < rows; row++)
                {
                    Vector3 p = At(before, l, row), q = At(t, h, row), r = At(t, h, row + 1), o = At(before, l, row + 1);
                    Add(p, q, r);
                    Add(p, r, o);
                }
                Vector3 left = At(before, l, 0), right = At(t, h, 0), above = new(0, barrier, 0);
                _cliffs.AddRange([left, right, right + above, left, right + above, left + above]);
                (made, highest) = (made + 1, MathF.Max(highest, MathF.Abs(far.First - far.Second)));

                void Add(Vector3 x, Vector3 y, Vector3 z)
                {
                    var normal = Vector3.Cross(y - x, z - x);
                    if (normal.LengthSquared() < 1e-8f) return;
                    if (Vector3.Dot(normal, faces) < 0) (y, z, normal) = (z, y, -normal);
                    normal = Vector3.Normalize(normal);
                    foreach (var v in (Vector3[])[x, y, z]) surface.Corners.Add(new Corner { At = v, Normal = normal, Uv = new Vector2(T(v), -v.Y) * scale });
                    _cliffs.AddRange([x, y, z]);
                }
            }
            (last, before) = (here, t);
        }
        if (made > 0) _log($"  closed {made} gaps at {(seam.AlongX ? "X" : "Y")} {seam.At:0.#} with rock, up to {highest * 3.048f:0} m high");

        static float Rough(float along, int row) => (float)(.5 + .5 * Math.Sin(along * 1.7 + row * 2.3) * Math.Cos(along * .61 - row * 1.1));
        List<float> Heights(List<(Vector3 A, Vector3 B)> of, float t)
        {
            var found = new List<float>();
            foreach (var (a, b) in of)
            {
                float x = T(a), y = T(b);
                if (t < MathF.Min(x, y) - .002f || t > MathF.Max(x, y) + .002f || MathF.Abs(x - y) < .002f) continue;
                found.Add(a.Y + (b.Y - a.Y) * Math.Clamp((t - x) / (y - x), 0, 1));
            }
            return found;
        }
        // The surface with the most steep ground, and how often its picture repeats.
        static (Surface Of, float Scale) Steepest(List<Surface> ground)
        {
            (Surface, float) best = default;
            float most = -1;
            foreach (var g in ground)
            {
                float steep = 0, area = 0, picture = 0;
                for (int i = 0; i + 2 < g.Corners.Count; i += 3)
                {
                    var (a, b, c) = (g.Corners[i], g.Corners[i + 1], g.Corners[i + 2]);
                    var n = Vector3.Cross(b.At - a.At, c.At - a.At);
                    float size = n.Length();
                    if (size < 1e-6f || MathF.Abs(n.Y) > size * .75f || MathF.Abs(n.Y) < size * .1f) continue;
                    (steep, area) = (steep + size, area + size);
                    Vector2 u = b.Uv - a.Uv, v = c.Uv - a.Uv;
                    picture += MathF.Abs(u.X * v.Y - u.Y * v.X);
                }
                if (steep > most && picture > 0) (best, most) = ((g, MathF.Sqrt(picture / area)), steep);
            }
            return best;
        }
    }

    private List<(Vector3 A, Vector3 B)> EdgesOn(int s, List<Surface> ground)
    {
        var found = new List<(Vector3, Vector3)>();
        foreach (var c in ground.Select(g => g.Corners))
            for (int i = 0; i < c.Count; i += 3)
                for (int k = 0; k < 3; k++)
                    if (IsOn(s, c[i + k].At) && IsOn(s, c[i + (k + 1) % 3].At)) found.Add((c[i + k].At, c[i + (k + 1) % 3].At));
        return found;
    }

    /// <summary>Triangles of a part with every corner that the other side of a border has, all at their new height.</summary>
    private List<Corner> Meet(int part, List<Corner> corners, bool level = false)
    {
        for (int s = 0; s < _zone.Seams.Count; s++)
        {
            var seam = _zone.Seams[s];
            if (seam.First != part && seam.Second != part || !corners.Exists(v => IsOn(s, v.At))) continue;
            float T(Vector3 at) => seam.AlongX ? at.X : at.Z;
            var made = new List<Corner>(corners.Count);
            for (int t = 0; t < corners.Count; t += 3)
            {
                int k = 0;
                while (k < 3 && !(IsOn(s, corners[t + k].At) && IsOn(s, corners[t + (k + 1) % 3].At))) k++;
                if (k == 3) { made.AddRange([corners[t], corners[t + 1], corners[t + 2]]); continue; }
                Corner a = corners[t + k], b = corners[t + (k + 1) % 3], tip = corners[t + (k + 2) % 3], last = a;
                float x = T(a.At), y = T(b.At);
                var between = _spots[s].Select(o => T(o.At)).Where(o => o > MathF.Min(x, y) + .002f && o < MathF.Max(x, y) - .002f);
                foreach (float at in x < y ? between : between.Reverse())
                {
                    float share = (at - x) / (y - x);
                    var normal = Vector3.Lerp(a.Normal, b.Normal, share);
                    var next = new Corner { At = Vector3.Lerp(a.At, b.At, share), Normal = normal.LengthSquared() > 1e-9f ? Vector3.Normalize(normal) : a.Normal, Uv = Vector2.Lerp(a.Uv, b.Uv, share) };
                    made.AddRange([last, next, tip]);
                    last = next;
                }
                made.AddRange([last, b, tip]);
            }
            corners = made;
        }
        if (level) return corners;
        for (int i = 0; i < corners.Count; i++) if (Lift(part, corners[i].At) is var up && up != 0) corners[i] = corners[i] with { At = corners[i].At + new Vector3(0, up, 0) };
        return corners;
    }

    /// <summary>How much higher a place of a part lies than in its own zone, so that the ground meets that of the other side.</summary>
    private float Lift(int part, Vector3 at)
    {
        if (_zone.Blend == 0) return 0;
        float reach = _zone.Blend * .1f, nearest = float.MaxValue;
        double sum = 0, weights = 0;
        for (int s = 0; s < _zone.Seams.Count; s++)
        {
            var seam = _zone.Seams[s];
            bool first = seam.First == part;
            if (!first && seam.Second != part || MathF.Abs(Along(seam.AlongX, at) * .1f - SeamAt(s)) >= reach) continue;
            foreach (var spot in _spots[s])
            {
                if (spot.Layers.Count == 0) continue;
                float dx = at.X - spot.At.X, dz = at.Z - spot.At.Z, far = dx * dx + dz * dz;
                if (far >= reach * reach) continue;
                float Own((float First, float Second) l) => first ? l.First : l.Second;
                var layer = spot.Layers[0];
                foreach (var l in spot.Layers) if (MathF.Abs(Own(l) - at.Y) < MathF.Abs(Own(layer) - at.Y)) layer = l;
                float half = (layer.Second - layer.First) * (first ? .5f : -.5f);
                if (far < 1e-5f) return half;
                nearest = MathF.Min(nearest, far);
                double weight = 1.0 / ((double)far * far);
                (sum, weights) = (sum + half * weight, weights + weight);
            }
        }
        if (weights == 0) return 0;
        float left = 1 - MathF.Sqrt(nearest) / reach;
        return (float)(sum / weights) * left * left * (3 - 2 * left);
    }

    // ------------------------------------------------------------------------------------------------ the model

    private void WriteModel(Model[] models, List<Surface>[] grounds)
    {
        JsonArray buffers = [], views = [], accessors = [], images = [], textures = [], materials = [], meshes = [], nodes = [], inScene = [];
        var materialOf = new List<int>[models.Length];
        var pictures = new Dictionary<string, int>();
        var looks = new Dictionary<string, int>();

        for (int p = 0; p < models.Length; p++)
        {
            var root = models[p].Root;
            string source = Path.GetDirectoryName(_target.Parts[p].FileFull)!;
            string Moved(string uri) => string.Join('/', Path.GetRelativePath(_folder, Path.Combine(source, Uri.UnescapeDataString(uri))).Replace('\\', '/').Split('/').Select(Uri.EscapeDataString));
            int buffer = buffers.Count, view = views.Count, accessor = accessors.Count;
            foreach (var b in Items(root, "buffers")) buffers.Add(Copy(b, c => c["uri"] = Moved((string)c["uri"]!)));
            foreach (var v in Items(root, "bufferViews")) views.Add(Copy(v, c => c["buffer"] = (int)c["buffer"]! + buffer));
            foreach (var a in Items(root, "accessors")) accessors.Add(Copy(a, c => { if (c["bufferView"] is { } of) c["bufferView"] = (int)of + view; }));

            // Both zones use mostly the same pictures. One of each is enough, and what looks the same is drawn in one go.
            var picture = Items(root, "images").Select(i =>
            {
                string file = Path.Combine(source, Uri.UnescapeDataString((string)i["uri"]!));
                string key = Path.GetFileName(file) + (File.Exists(file) ? Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))) : "");
                if (!pictures.TryGetValue(key, out int number))
                {
                    pictures[key] = number = images.Count;
                    images.Add(Copy(i, c => c["uri"] = Moved((string)c["uri"]!)));
                    textures.Add(new JsonObject { ["source"] = number });
                }
                return number;
            }).ToList();
            var texture = Items(root, "textures").Select(t => picture[(int)t["source"]!]).ToList();
            materialOf[p] = Items(root, "materials").Select(m =>
            {
                var mine = Copy(m, c => { if (c["pbrMetallicRoughness"]?["baseColorTexture"] is JsonObject t) t["index"] = texture[(int)t["index"]!]; });
                string key = mine.ToJsonString();
                if (!looks.TryGetValue(key, out int number)) { looks[key] = number = materials.Count; materials.Add(mine); }
                return number;
            }).ToList();

            var shift = Shift(_zone.Parts[p]);
            int kept = 0, left = 0;
            foreach (int n in models[p].Nodes)
            {
                if (models[p].IsGround(n)) continue;
                var place = models[p].PlaceOf(n) + shift;
                if (!Owns(p, place)) { left++; continue; }
                kept++;
                var node = Copy(models[p].NodeAt(n), c => Move(c, shift with { Y = shift.Y + LiftOf(p, place) }));
                int meshIndex = (int)node["mesh"]!;
                node["mesh"] = meshes.Count;
                inScene.Add(nodes.Count);
                nodes.Add(node);
                meshes.Add(Copy(Items(root, "meshes")[meshIndex], c =>
                {
                    c.Remove("weights");
                    foreach (var part in c["primitives"]!.AsArray().Select(x => x!.AsObject()))
                    {
                        // The shapes that some objects change into are not shown, and nothing else here knows of them.
                        part.Remove("targets");
                        var of = part["attributes"]!.AsObject();
                        foreach (string name in of.Select(x => x.Key).ToList()) of[name] = (int)of[name]! + accessor;
                        if (part["indices"] is { } i) part["indices"] = (int)i + accessor;
                        if (part["material"] is { } m) part["material"] = materialOf[p][(int)m];
                    }
                }));
            }
            _log($"  {_target.Parts[p].Name}: {kept:N0} objects, and {left:N0} beyond the seam left out");
        }

        // The ground, in a file of its own.
        var data = new List<float>();
        var parts = new JsonArray();
        foreach (var group in grounds.SelectMany((g, p) => g.Select(s => (Material: materialOf[p][s.Material], s.Corners))).GroupBy(s => s.Material))
        {
            var corners = group.SelectMany(g => g.Corners).ToList();
            if (corners.Count == 0) continue;
            int start = data.Count * 4;
            foreach (var c in corners) data.AddRange([c.At.X, c.At.Y, c.At.Z, c.Normal.X, c.Normal.Y, c.Normal.Z, c.Uv.X, c.Uv.Y]);
            int view = views.Count;
            views.Add(new JsonObject { ["buffer"] = buffers.Count, ["byteOffset"] = start, ["byteLength"] = corners.Count * 32, ["byteStride"] = 32 });
            int At(int offset, string type) { accessors.Add(new JsonObject { ["bufferView"] = view, ["byteOffset"] = offset, ["componentType"] = 5126, ["count"] = corners.Count, ["type"] = type }); return accessors.Count - 1; }
            parts.Add(new JsonObject { ["attributes"] = new JsonObject { ["POSITION"] = At(0, "VEC3"), ["NORMAL"] = At(12, "VEC3"), ["TEXCOORD_0"] = At(24, "VEC2") }, ["material"] = group.Key });
        }
        string bin = _zone.Code + ".bin";
        File.WriteAllBytes(Path.Combine(_folder, bin), MemoryMarshal.AsBytes(CollectionsMarshal.AsSpan(data)).ToArray());
        buffers.Add(new JsonObject { ["uri"] = bin, ["byteLength"] = data.Count * 4 });
        inScene.Add(nodes.Count);
        nodes.Add(new JsonObject { ["mesh"] = meshes.Count });
        meshes.Add(new JsonObject { ["name"] = _zone.Code, ["primitives"] = parts });

        var all = new JsonObject
        {
            ["asset"] = new JsonObject { ["version"] = "2.0", ["generator"] = "CampCheck.Converter" }, ["scene"] = 0, ["scenes"] = new JsonArray(new JsonObject { ["nodes"] = inScene }),
            ["buffers"] = buffers, ["bufferViews"] = views, ["accessors"] = accessors, ["images"] = images, ["textures"] = textures, ["materials"] = materials, ["meshes"] = meshes, ["nodes"] = nodes,
        };
        File.WriteAllText(_target.FileFull, all.ToJsonString());
    }

    private static List<JsonObject> Items(JsonObject root, string name) => root[name] is JsonArray all ? all.Select(x => x!.AsObject()).ToList() : [];

    private static JsonObject Copy(JsonObject from, Action<JsonObject> change)
    {
        var copy = from.DeepClone().AsObject();
        change(copy);
        return copy;
    }

    private static void Move(JsonObject node, Vector3 by)
    {
        var (values, start) = node["matrix"] is JsonArray m ? (m, 12) : (node["translation"] as JsonArray ?? [0f, 0f, 0f], 0);
        for (int i = 0; i < 3; i++) if (by[i] != 0) values[start + i] = values[start + i]!.GetValue<float>() + by[i];
        if (start == 0) node["translation"] = values.DeepClone();
    }

    // ------------------------------------------------------------------------------------------------ what is solid

    /// <summary>
    /// The list of solid triangles does not say which belong to objects. Those of objects that reach across the seam are looked up,
    /// so that they stay whole or go whole. All others are cut like the ground.
    /// </summary>
    private void WriteWalls(Model[] models, List<Vector3>[] seams)
    {
        using var to = new StreamWriter(_target.CollisionFull!, false, new UTF8Encoding(false)) { NewLine = "\n" };
        to.WriteLine($"# Collision for {_zone.Code}, joined from {string.Join(" and ", _zone.Parts.Select(p => p.Code))}");
        var fence = Fence(models);
        for (int p = 0; p < models.Length; p++)
        {
            var shift = Shift(_zone.Parts[p]);
            var across = new Dictionary<(int, int, int), List<(Vector3 A, Vector3 B, Vector3 C, bool Mine, float Lift)>>();
            foreach (int n in models[p].Nodes)
            {
                if (models[p].IsGround(n)) continue;
                var body = models[p].Read([n]).ToList();
                var corners = body.SelectMany(b => Enumerable.Range(0, b.Positions.Length / 3).Select(i => At(b.Positions, i * 3) + shift));
                bool mine = Owns(p, models[p].PlaceOf(n) + shift);
                float lift = mine ? LiftOf(p, models[p].PlaceOf(n) + shift) : 0;
                if (lift == 0 && !IsAtOpening(p, models[p].PlaceOf(n) + shift) && corners.All(c => IsOnLand(p, c) == mine)) continue;
                foreach (var b in body)
                    for (int t = 0; t + 2 < b.Indices.Length; t += 3)
                    {
                        Vector3 a = At(b.Positions, b.Indices[t] * 3) + shift, c = At(b.Positions, b.Indices[t + 1] * 3) + shift, d = At(b.Positions, b.Indices[t + 2] * 3) + shift;
                        var key = Box((a + c + d) / 3);
                        if (!across.TryGetValue(key, out var list)) across[key] = list = [];
                        list.Add((a, c, d, mine, lift));
                    }
            }

            float[] walls = ObjReader.Load(_target.Parts[p].CollisionFull!, 1f, out int before);
            var cut = new List<Corner>();
            int whole = 0, written = 0, gone = 0;
            for (int t = 0; t + 8 < walls.Length; t += 9)
            {
                Vector3 a = At(walls, t) + shift, b = At(walls, t + 3) + shift, c = At(walls, t + 6) + shift;
                if (Known((a + b + c) / 3, a, b, c) is { } known)
                {
                    whole++;
                    var up = new Vector3(0, known.Lift, 0);
                    if (known.Mine) Write(a + up, b + up, c + up);
                    continue;
                }
                if (fence.Rest(p, a, b, c) is { } rest && !fence.Seen(p, a, b, c))
                {
                    // It goes around both lands, wherever the border runs, so it is not cut there.
                    if (rest.Stay is [(0, 1)]) { Write(a, b, c); continue; }
                    gone++;
                    foreach (var (start, end) in rest.Stay) Slice(a, b, c, rest.From, rest.To, start, end);
                    continue;
                }
                cut.Clear();
                if (_zone.Opening == null || !IsUncutGround(p, (a + b + c) / 3)) Cut(p, new Corner { At = a }, new Corner { At = b }, new Corner { At = c }, cut);
                else
                {
                    var fine = Refine(p, [new Corner { At = a }, new Corner { At = b }, new Corner { At = c }]);
                    for (int i = 0; i < fine.Count; i++) if (Top(p, fine[i].At) is { } top && fine[i].At.Y > top) fine[i] = fine[i] with { At = fine[i].At with { Y = top } };
                    for (int i = 0; i < fine.Count; i += 3) Cut(p, fine[i], fine[i + 1], fine[i + 2], cut);
                }
                var sewn = cut;
                if (_zone.Blend > 0) sewn = Meet(p, sewn);
                else for (int s = 0; s < seams.Length; s++) if (_zone.Seams[s] is var seam && (seam.First == p || seam.Second == p) && sewn.Exists(v => IsOn(s, v.At))) sewn = Stitch(s, sewn, seams[s]);
                for (int i = 0; i < sewn.Count; i += 3) Write(sewn[i].At, sewn[i + 1].At, sewn[i + 2].At);
            }
            _log($"  {_target.Parts[p].Name}: {written:N0} of {before:N0} solid triangles, {whole:N0} belong to objects on the seam, {gone:N0} of the old zone's fence are gone or shorter");

            // The stretch of an upright triangle between two shares of the way along it.
            void Slice(Vector3 a, Vector3 b, Vector3 c, Vector2 start, Vector2 end, float from, float to)
            {
                var way = end - start;
                float Along(Vector3 v) => Vector2.Dot(new Vector2(v.X, v.Z) - start, way) / way.LengthSquared();
                List<Vector3> body = [a, b, c];
                foreach (var (at, sign) in ((float, float)[])[(from, 1f), (to, -1f)])
                {
                    var kept = new List<Vector3>();
                    for (int i = 0; i < body.Count; i++)
                    {
                        Vector3 v = body[i], w = body[(i + 1) % body.Count];
                        float here = (Along(v) - at) * sign, there = (Along(w) - at) * sign;
                        if (here >= -1e-5f) kept.Add(v);
                        if (here > 1e-5f && there < -1e-5f || here < -1e-5f && there > 1e-5f) kept.Add(Vector3.Lerp(v, w, here / (here - there)));
                    }
                    body = kept;
                    if (body.Count < 3) return;
                }
                for (int i = 1; i + 1 < body.Count; i++) if (Vector3.Cross(body[i] - body[0], body[i + 1] - body[0]).LengthSquared() > 1e-8f) Write(body[0], body[i], body[i + 1]);
            }

            void Write(Vector3 a, Vector3 b, Vector3 c)
            {
                written++;
                foreach (var v in (Vector3[])[a, b, c]) to.WriteLine(string.Create(CultureInfo.InvariantCulture, $"v {v.X:R} {v.Y:R} {v.Z:R}"));
                to.WriteLine("f -3 -2 -1");
            }

            if (p == models.Length - 1) for (int i = 0; i < _cliffs.Count; i += 3) Write(_cliffs[i], _cliffs[i + 1], _cliffs[i + 2]);

            (bool Mine, float Lift)? Known(Vector3 middle, Vector3 a, Vector3 b, Vector3 c)
            {
                var (x, y, z) = Box(middle);
                for (int i = x - 1; i <= x + 1; i++)
                    for (int j = y - 1; j <= y + 1; j++)
                        for (int k = z - 1; k <= z + 1; k++)
                            if (across.TryGetValue((i, j, k), out var list))
                                foreach (var o in list)
                                    if (Has(o, a) && Has(o, b) && Has(o, c)) return (o.Mine, o.Lift);
                return null;
            }
        }

        static bool Has((Vector3 A, Vector3 B, Vector3 C, bool, float) o, Vector3 v) => Vector3.Distance(o.A, v) <= SameTriangle || Vector3.Distance(o.B, v) <= SameTriangle || Vector3.Distance(o.C, v) <= SameTriangle;
        static (int, int, int) Box(Vector3 v) => ((int)MathF.Floor(v.X * 10), (int)MathF.Floor(v.Y * 10), (int)MathF.Floor(v.Z * 10));
        static Vector3 At(float[] from, int i) => new(from[i], from[i + 1], from[i + 2]);
    }

    /// <summary>The unseen walls around the old zones. What is solid and has no counterpart among what is drawn is unseen.</summary>
    private ZoneFence Fence(Model[] models)
    {
        var walls = new Vector3[models.Length][];
        var seen = new HashSet<(int, int, int)>[models.Length];
        for (int p = 0; p < models.Length; p++)
        {
            var shift = Shift(_zone.Parts[p]);
            float[] raw = ObjReader.Load(_target.Parts[p].CollisionFull!, 1f, out _);
            walls[p] = MemoryMarshal.Cast<float, Vector3>(raw.AsSpan(0, raw.Length / 9 * 9)).ToArray();
            for (int i = 0; i < walls[p].Length; i++) walls[p][i] += shift;
            var drawn = seen[p] = [];
            foreach (var body in models[p].Read(models[p].Nodes))
            {
                var at = MemoryMarshal.Cast<float, Vector3>(body.Positions.AsSpan());
                for (int t = 0; t + 2 < body.Indices.Length; t += 3)
                {
                    Vector3 a = at[body.Indices[t]], b = at[body.Indices[t + 1]], c = at[body.Indices[t + 2]];
                    if (MathF.Max(a.Y, MathF.Max(b.Y, c.Y)) - MathF.Min(a.Y, MathF.Min(b.Y, c.Y)) > 5f) drawn.Add(Spot((a + b + c) / 3 + shift));
                }
            }
        }
        return new ZoneFence(walls, (p, a, b, c) =>
        {
            var (x, y, z) = Spot((a + b + c) / 3);
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                    for (int k = -1; k <= 1; k++) if (seen[p].Contains((x + i, y + j, z + k))) return true;
            return false;
        }, _log, _zone.Opening);

        static (int, int, int) Spot(Vector3 v) => ((int)MathF.Round(v.X * 50), (int)MathF.Round(v.Y * 50), (int)MathF.Round(v.Z * 50));
    }

    // ------------------------------------------------------------------------------------------------ waters and zone lines

    /// <summary>One tree out of all: its first planes are the seams, and behind them hang the trees of the parts.</summary>
    private void WriteRegions()
    {
        var trees = _target.Parts.Select(p => JsonNode.Parse(File.ReadAllBytes(p.RegionsFull!))!.AsObject()).ToArray();
        string turn = trees[0]["toScene"]!.ToJsonString();
        if (trees.Any(t => t["toScene"]!.ToJsonString() != turn)) throw new InvalidDataException("The parts of the joined zone are turned differently.");
        var nodes = new JsonArray();
        var planes = Planes();
        foreach (var _ in planes) nodes.Add(null);
        var roots = new int[trees.Length];
        int inner = 0;
        for (int p = 0; p < trees.Length; p++)
        {
            var part = _zone.Parts[p];
            int start = roots[p] = nodes.Count;
            foreach (var node in Items(trees[p], "nodes"))
            {
                var copy = node.DeepClone().AsObject();
                if (copy["n"] is JsonArray n)
                {
                    // The file has Y of the server before X.
                    copy["d"] = copy["d"]!.GetValue<double>() - n[0]!.GetValue<double>() * part.ShiftY - n[1]!.GetValue<double>() * part.ShiftX - (part.ShiftZ == 0 ? 0 : n[2]!.GetValue<double>() * part.ShiftZ);
                    foreach (string side in (string[])["front", "back"]) if ((int)copy[side]! >= 0) copy[side] = (int)copy[side]! + start;
                }
                else if (copy["zoneline"] is JsonObject line)
                {
                    if (line["zone"] is JsonValue to && _zone.Part(to.GetValue<string>()) != null)
                    {
                        // Nothing is left of the way from one part to the other.
                        inner++;
                        copy.Remove("zoneline");
                        copy["types"] = new JsonArray(copy["types"]!.AsArray().Select(t => t!.GetValue<string>()).Where(t => t != "zoneline").Select(t => (JsonNode?)t).ToArray());
                    }
                    else
                    {
                        if (line["index"] is JsonValue number) line["index"] = _zone.Number(part, number.GetValue<int>());
                        // Some lines keep a coordinate of whoever crosses, and that one still has to be the part's own.
                        (line["shiftX"], line["shiftY"]) = (-part.ShiftX, -part.ShiftY);
                        if (part.ShiftZ != 0) line["shiftZ"] = -part.ShiftZ;
                    }
                }
                nodes.Add(copy);
            }
        }
        for (int i = 0; i < planes.Count; i++)
        {
            // In front is where the coordinate is larger. Below zero stands for a part, counted from its end.
            int Of(int next) => next >= 0 ? next : roots[~next];
            nodes[i] = new JsonObject
            {
                ["n"] = planes[i].AlongX ? new JsonArray(0, 1, 0) : new JsonArray(1, 0, 0), ["d"] = -(planes[i].At * .1f) * 10.0,
                ["front"] = Of(planes[i].Above), ["back"] = Of(planes[i].Below),
            };
        }
        trees[0]["zone"] = _zone.Code;
        trees[0]["nodes"] = nodes;
        File.WriteAllText(_target.RegionsFull!, trees[0].ToJsonString());
        _log($"  took out {inner} volumes of the zone lines between them");
    }

    /// <summary>Cuts that divide the zone into its parts, one after the other.</summary>
    private List<(bool AlongX, float At, int Above, int Below)> Planes()
    {
        var made = new List<(bool, float, int, int)>();
        Divide(new Land());
        return made;

        int Divide(Land box)
        {
            var here = _zone.Parts.SelectMany((p, i) => p.Lands.Where(l => l.MinX < box.MaxX && l.MaxX > box.MinX && l.MinY < box.MaxY && l.MaxY > box.MinY).Select(l => (Part: i, Land: l))).ToList();
            var first = here[0].Land;
            if (first.MinX <= box.MinX && first.MaxX >= box.MaxX && first.MinY <= box.MinY && first.MaxY >= box.MaxY || here.All(h => h.Part == here[0].Part)) return ~here[0].Part;
            var side = here.SelectMany(h => SidesOf(h.Land)).First(s => s.X ? s.At > box.MinX && s.At < box.MaxX : s.At > box.MinY && s.At < box.MaxY);
            int mine = made.Count;
            made.Add(default);
            int above = Divide(side.X ? box with { MinX = side.At } : box with { MinY = side.At }), below = Divide(side.X ? box with { MaxX = side.At } : box with { MaxY = side.At });
            made[mine] = (side.X, side.At, above, below);
            return mine;
        }
    }

    private void WriteObjects()
    {
        var lines = new List<string>();
        for (int p = 0; p < _target.Parts.Length; p++)
        {
            string file = Path.Combine(Path.GetDirectoryName(_target.Parts[p].FileFull)!, "object_instances.txt");
            if (!File.Exists(file)) continue;
            var part = _zone.Parts[p];
            foreach (string line in File.ReadLines(file))
            {
                string[] f = line.Split(',');
                if (line.StartsWith('#') || f.Length < 4) { if (p == 0 && line.StartsWith('#')) lines.Add(line); continue; }
                float x = float.Parse(f[1], CultureInfo.InvariantCulture) + part.ShiftY, z = float.Parse(f[3], CultureInfo.InvariantCulture) + part.ShiftX;
                var place = new Vector3(-x, float.Parse(f[2], CultureInfo.InvariantCulture) + part.ShiftZ, z) * .1f;
                if (!Owns(p, place)) continue;
                if (LiftOf(p, place) is var lift && (lift != 0 || part.ShiftZ != 0)) f[2] = ((place.Y + lift) * 10).ToString("R", CultureInfo.InvariantCulture);
                (f[1], f[3]) = (x.ToString("R", CultureInfo.InvariantCulture), z.ToString("R", CultureInfo.InvariantCulture));
                lines.Add(string.Join(',', f));
            }
        }
        File.WriteAllLines(Path.Combine(_folder, "object_instances.txt"), lines);
    }

    private void WriteEmitters()
    {
        var all = new JsonArray();
        for (int p = 0; p < _target.Parts.Length; p++)
        {
            string file = Path.Combine(Path.GetDirectoryName(_target.Parts[p].FileFull)!, _target.Parts[p].Code + "_emitters.json");
            if (!File.Exists(file)) continue;
            foreach (var emitter in JsonNode.Parse(File.ReadAllBytes(file))!.AsArray().Select(e => e!.DeepClone().AsObject()))
            {
                var at = emitter["at"]!.AsArray();
                var place = new Vector3(at[0]!.GetValue<float>(), at[1]!.GetValue<float>(), at[2]!.GetValue<float>()) + Shift(_zone.Parts[p]);
                if (!Owns(p, place)) continue;
                emitter["at"] = new JsonArray(place.X, place.Y + LiftOf(p, place), place.Z);
                all.Add(emitter);
            }
        }
        string to = Path.Combine(_folder, _zone.Code + "_emitters.json");
        if (all.Count > 0) File.WriteAllText(to, all.ToJsonString());
        else File.Delete(to);
    }

    // ------------------------------------------------------------------------------------------------ reading a part

    /// <summary>A zone file. Everything in it hangs on its scene directly, and the ground has the name of the zone.</summary>
    private sealed class Model
    {
        private readonly string _file, _code;
        private readonly List<JsonObject> _nodes, _meshes;
        private readonly GltfReader.Parts _parts;
        public JsonObject Root { get; }
        public IReadOnlyList<int> Nodes { get; }

        public Model(string file)
        {
            (_file, _code) = (file, Path.GetFileNameWithoutExtension(file));
            Root = JsonNode.Parse(File.ReadAllBytes(file))!.AsObject();
            (_nodes, _meshes) = (Items(Root, "nodes"), Items(Root, "meshes"));
            if (_nodes.Any(n => n["children"] != null)) throw new InvalidDataException($"{file} has objects that hang on others, which joining does not know.");
            Nodes = Enumerable.Range(0, _nodes.Count).Where(n => _nodes[n]["mesh"] != null).ToList();
            _parts = GltfReader.Open(file);
        }

        public JsonObject NodeAt(int n) => _nodes[n];
        public bool IsGround(int n) => DoubledObjects.ModelName((string?)_meshes[(int)_nodes[n]["mesh"]!]["name"] ?? "").Equals(_code, StringComparison.OrdinalIgnoreCase);
        public Vector3 PlaceOf(int n) => _parts.PlaceOf(n);
        public IEnumerable<RawPrimitive> Read(IEnumerable<int> nodes) => nodes.SelectMany(_parts.Read);
    }
}

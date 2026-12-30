using System.Numerics;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>
/// Where both parts have a mountain along their border, and players shall walk across all the same (JoinedZone.Opening). Both grounds
/// are cut down to one shared level along the border and rise again behind it, so there is no wall and no gap. Beside the opening
/// the ground follows the ridge of the later part, so the mountain of the first runs down to it.
/// </summary>
internal sealed partial class ZoneJoiner
{
    /// <summary>In units of the zone file: how far the cut reaches, how long an edge may be there, how steep the mountains rise beside it.</summary>
    private const float CutReach = 34f, CutEdge = 2.4f, CutSteep = 1.15f, CutGentle = .03f;

    /// <summary>The untouched ground of a part around the opening, for what stands on it.</summary>
    private readonly Dictionary<int, List<(Vector3 A, Vector3 B, Vector3 C)>> _uncut = [];
    /// <summary>For each border at the opening the top of the later part's ground every two units.</summary>
    private Dictionary<int, SortedList<int, float>> _ridges = [];

    private bool IsAtOpening(int s) => _zone.Opening is { } o && _zone.Seams[s] is var seam
        && (seam.AlongX ? seam.At >= o.MinX && seam.At <= o.MaxX && seam.From < o.MaxY && seam.To > o.MinY : seam.At >= o.MinY && seam.At <= o.MaxY && seam.From < o.MaxX && seam.To > o.MinX);

    /// <summary>How high the ground of a part may be at a place, or null where nothing is cut.</summary>
    private float? Top(int part, Vector3 at)
    {
        if (_zone.Opening is not { } open) return null;
        float x = at.Z, y = -at.X, best = float.MaxValue;
        (int S, float X, float Y) border = default;
        for (int s = 0; s < _zone.Seams.Count; s++)
        {
            if (!IsAtOpening(s) || _zone.Seams[s] is var seam && seam.First != part && seam.Second != part) continue;
            float along = Math.Clamp(seam.AlongX ? y : x, seam.From * .1f, seam.To * .1f);
            var (bx, by) = seam.AlongX ? (SeamAt(s), along) : (along, SeamAt(s));
            float away = MathF.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by));
            if (away < best) (best, border) = (away, (s, bx, by));
        }
        if (best > CutReach) return null;
        float outX = MathF.Max(0, MathF.Max(open.MinX * .1f - border.X, border.X - open.MaxX * .1f)), outY = MathF.Max(0, MathF.Max(open.MinY * .1f - border.Y, border.Y - open.MaxY * .1f));
        float level = _zone.OpeningHeight * .1f + CutSteep * MathF.Sqrt(outX * outX + outY * outY);
        if (Ridge(border.S, _zone.Seams[border.S].AlongX ? border.Y : border.X) is { } ridge) level = MathF.Min(level, ridge);
        // The later part has little but its ridge here, which goes altogether. The first has whole mountains.
        bool later = _zone.Seams[border.S].Second == part;
        float gentle = later ? 13f : 4.5f;
        return level + CutGentle * best + CutSteep * MathF.Max(0, best - gentle);
    }

    private float? Ridge(int s, float along)
    {
        if (!_ridges.TryGetValue(s, out var tops)) return null;
        float at = along * .5f;
        int before = (int)MathF.Floor(at);
        bool a = tops.TryGetValue(before, out float low), b = tops.TryGetValue(before + 1, out float high);
        return a && b ? low + (high - low) * (at - before) : a ? low : b ? high : null;
    }

    /// <summary>Reads the ridges before any ground is cut.</summary>
    private void FindRidges(Model[] models)
    {
        for (int s = 0; s < _zone.Seams.Count; s++)
        {
            if (!IsAtOpening(s)) continue;
            var seam = _zone.Seams[s];
            var tops = _ridges[s] = [];
            // Outside of the loop: what it takes of the stack only comes back at the end of the method.
            Span<Vector3> on = stackalloc Vector3[3];
            foreach (var (a, b, c) in Triangles(models[seam.Second], seam.Second))
            {
                // A little inside, because the ground of a zone may end right here.
                float line = SeamAt(s) + (_zone.Parts[seam.Second].Lands.Any(l => (seam.AlongX ? l.MaxX : l.MaxY) == seam.At) ? -.05f : .05f);
                float Off(Vector3 v) => (seam.AlongX ? v.Z : -v.X) - line;
                float T(Vector3 v) => (seam.AlongX ? -v.X : v.Z) * .5f;
                int n = 0;
                foreach (var (p, q) in ((Vector3, Vector3)[])[(a, b), (b, c), (c, a)])
                    if (Off(p) is var u && Off(q) is var v && u > 0 != v > 0) on[n++] = Vector3.Lerp(p, q, u / (u - v));
                if (n != 2 || MathF.Abs(on[0].Y) > 200) continue;
                var (from, to) = T(on[0]) < T(on[1]) ? (on[0], on[1]) : (on[1], on[0]);
                if (T(to) - T(from) < 1e-4f) continue;
                for (int i = (int)MathF.Ceiling(T(from)); i <= T(to); i++)
                {
                    float h = from.Y + (to.Y - from.Y) * (i - T(from)) / (T(to) - T(from));
                    if (!tops.TryGetValue(i, out float known) || h > known) tops[i] = h;
                }
            }
        }
        for (int p = 0; p < models.Length && _zone.Opening != null; p++)
            _uncut[p] = Triangles(models[p], p).Where(t => IsNear(p, t.A) || IsNear(p, t.B) || IsNear(p, t.C) || IsNear(p, (t.A + t.B + t.C) / 3)).ToList();

        bool IsNear(int p, Vector3 v) => Top(p, v) != null;
    }

    private IEnumerable<(Vector3 A, Vector3 B, Vector3 C)> Triangles(Model model, int part)
    {
        var shift = Shift(_zone.Parts[part]);
        foreach (var raw in model.Read(model.Nodes.Where(model.IsGround)))
        {
            Vector3 At(int i) => new Vector3(raw.Positions[i * 3], raw.Positions[i * 3 + 1], raw.Positions[i * 3 + 2]) + shift;
            for (int t = 0; t + 2 < raw.Indices.Length; t += 3) yield return (At(raw.Indices[t]), At(raw.Indices[t + 1]), At(raw.Indices[t + 2]));
        }
    }

    /// <summary>How far an object goes down with the ground it stands on.</summary>
    private float Sink(int part, Vector3 place)
    {
        return Top(part, place) is { } top && UncutAt(part, place) is { } ground ? MathF.Min(0, top - ground) : 0;
    }

    /// <summary>Whether a solid triangle is ground around the opening. High above some zones lies an unseen ceiling.</summary>
    private bool IsUncutGround(int part, Vector3 middle) => UncutAt(part, middle) is { } ground && MathF.Abs(ground - middle.Y) < .3f;

    /// <summary>The height of the untouched ground at a place, of several layers the nearest one.</summary>
    private float? UncutAt(int part, Vector3 place)
    {
        float? ground = null;
        foreach (var (a, b, c) in _uncut[part])
        {
            if (place.X < MathF.Min(a.X, MathF.Min(b.X, c.X)) || place.X > MathF.Max(a.X, MathF.Max(b.X, c.X))) continue;
            float d = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z);
            if (MathF.Abs(d) < 1e-6f) continue;
            float u = ((b.Z - c.Z) * (place.X - c.X) + (c.X - b.X) * (place.Z - c.Z)) / d, v = ((c.Z - a.Z) * (place.X - c.X) + (a.X - c.X) * (place.Z - c.Z)) / d;
            if (u < 0 || v < 0 || u + v > 1) continue;
            float h = u * a.Y + v * b.Y + (1 - u - v) * c.Y;
            if (ground == null || MathF.Abs(h - place.Y) < MathF.Abs(ground.Value - place.Y)) ground = h;
        }
        return ground;
    }

    /// <summary>The way up or down of whatever stands on the ground.</summary>
    private float LiftOf(int part, Vector3 place) => Sink(part, place) is var down && Lift(part, place with { Y = place.Y + down }) is var up ? down + up : 0;

    /// <summary>Whether something of a part stands where its ground was cut, so that it has to move as a whole.</summary>
    private bool IsAtOpening(int part, Vector3 place) => Top(part, place) != null;

    /// <summary>
    /// Cuts the ground of a part down. Long edges are halved until the new shape shows. Whether one is halved depends on its two ends
    /// alone, so that triangles beside each other always agree and no crack opens.
    /// </summary>
    private void CutDown(int part, List<Surface> ground)
    {
        if (_zone.Opening == null) return;
        var ways = new Dictionary<(int, int, int), Vector3>();
        var changed = new HashSet<(int, int, int)>();
        foreach (var surface in ground)
        {
            var corners = Refine(part, surface.Corners);
            for (int i = 0; i < corners.Count; i++)
                if (Top(part, corners[i].At) is { } top && corners[i].At.Y > top) { corners[i] = corners[i] with { At = corners[i].At with { Y = top } }; changed.Add(Key(corners[i].At)); }
            surface.Corners = corners;
        }
        if (changed.Count == 0) return;
        float straight = 0, turned = 0;
        foreach (var c in ground.Select(g => g.Corners))
            for (int i = 0; i < c.Count; i += 3)
            {
                var way = Vector3.Cross(c[i + 1].At - c[i].At, c[i + 2].At - c[i].At);
                straight += MathF.Max(0, Vector3.Dot(way, c[i].Normal));
                turned += MathF.Max(0, Vector3.Dot(way, Turn(c[i].Normal)));
                for (int k = 0; k < 3; k++) if (Key(c[i + k].At) is var key && changed.Contains(key)) ways[key] = ways.GetValueOrDefault(key) + way;
            }
        foreach (var c in ground.Select(g => g.Corners))
            for (int i = 0; i < c.Count; i++)
                if (ways.TryGetValue(Key(c[i].At), out var way) && way.LengthSquared() > 1e-9f) c[i] = c[i] with { Normal = turned > straight ? Turn(Vector3.Normalize(way)) : Vector3.Normalize(way) };
        _log($"  {_target.Parts[part].Name}: cut {changed.Count:N0} corners down for the opening");

        static (int, int, int) Key(Vector3 v) => ((int)MathF.Round(v.X * 100), (int)MathF.Round(v.Y * 100), (int)MathF.Round(v.Z * 100));
        // As in GroundRounding.
        static Vector3 Turn(Vector3 n) => new(-n.X, -n.Z, -n.Y);
    }

    private List<Corner> Refine(int part, List<Corner> corners)
    {
        for (int round = 0; round < 7; round++)
        {
            var made = new List<Corner>(corners.Count);
            bool any = false;
            for (int t = 0; t < corners.Count; t += 3)
            {
                Corner a = corners[t], b = corners[t + 1], c = corners[t + 2];
                int long0 = IsLong(part, a.At, b.At) ? 1 : 0, long1 = IsLong(part, b.At, c.At) ? 2 : 0, long2 = IsLong(part, c.At, a.At) ? 4 : 0, which = long0 | long1 | long2;
                if (which == 0) { made.AddRange([a, b, c]); continue; }
                any = true;
                // Turned so that the halved edges come first.
                while (which is not (1 or 3 or 7)) { (a, b, c) = (b, c, a); which = which >> 1 | (which & 1) << 2; }
                Corner ab = Middle(a, b);
                if (which == 1) { made.AddRange([a, ab, c, ab, b, c]); continue; }
                Corner bc = Middle(b, c);
                if (which == 3) { made.AddRange([a, ab, bc, ab, b, bc, a, bc, c]); continue; }
                Corner ca = Middle(c, a);
                made.AddRange([a, ab, ca, ab, b, bc, ca, bc, c, ab, bc, ca]);
            }
            corners = made;
            if (!any) break;
        }
        return corners;

        static Corner Middle(Corner a, Corner b) => new() { At = (a.At + b.At) * .5f, Normal = (a.Normal + b.Normal) is var n && n.LengthSquared() > 1e-9f ? Vector3.Normalize(n) : a.Normal, Uv = (a.Uv + b.Uv) * .5f };
    }

    private bool IsLong(int part, Vector3 a, Vector3 b)
    {
        if (new Vector2(a.X - b.X, a.Z - b.Z).Length() <= CutEdge) return false;
        // Edges of far mountains are as long as the zone.
        int steps = Math.Clamp((int)(Vector3.Distance(a, b) / 4f), 4, 64);
        for (int i = 0; i <= steps; i++)
        {
            // From both ends alike.
            Vector3 p = i * 2 <= steps ? Vector3.Lerp(a, b, (float)i / steps) : Vector3.Lerp(b, a, (float)(steps - i) / steps);
            if (Top(part, p) is { } top && p.Y > top - 1f) return true;
        }
        return false;
    }
}

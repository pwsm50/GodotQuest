using CampCheck.Shared;
using CampCheck.World;

namespace CampCheck.Diagnostics;

/// <summary>
/// Neighboring cells of a zone must meet without gaps. Compares the edges that lie on a shared border, not single points:
/// a tree or a torch that ends on a border, or almost reaches it, belongs to one cell and is no gap.
/// </summary>
internal static class ZoneSeamChecks
{
    private const float OnBorder = .002f, Gap = .02f, Step = .5f;
    private readonly record struct Edge(int Material, float A0, float Y0, float A1, float Y1);

    /// <returns>Shared borders, edges on them, and edges with an opening beside them.</returns>
    internal static (int Borders, int Edges, int Open) Run(WorldSession session, ZoneCacheMeta meta)
    {
        byte[][] bytes = ZoneCacheReader.ReadCellFiles(ZoneCacheReader.ZoneDir(session.CacheRoot, session.ZoneCode), meta);
        var cells = meta.Cells.Select((c, i) => (c.X, c.Z, Data: ZoneBinary.ReadCell(bytes[i]))).ToDictionary(c => (c.X, c.Z), c => c.Data);
        int borders = 0, edges = 0, open = 0;
        foreach (var ((x, z), cell) in cells)
            foreach (bool alongZ in new[] { true, false })
            {
                if (!cells.TryGetValue(alongZ ? (x + 1, z) : (x, z + 1), out CellFileData? neighbor)) continue;
                borders++;
                float border = ((alongZ ? x : z) + 1) * meta.CellSize;
                void Compare(List<Edge> a, List<Edge> b) { edges += a.Count; open += Openings(a, b); }
                var here = OnEdge(cell, 0, border, alongZ);
                var there = OnEdge(neighbor, 0, border, alongZ);
                // An upright edge has no width that could show a gap, and may be the natural end of an object.
                Compare(here.Where(HasWidth).ToList(), there);
                Compare(there.Where(HasWidth).ToList(), here);
                // Coarser tiers keep the border of the finest one, so any two tiers meet.
                foreach (var (data, finest) in new[] { (cell, here), (neighbor, there) })
                    foreach (int tier in data.Lods.Select(l => l.Tier).Where(t => t > 0))
                    {
                        var coarse = OnEdge(data, tier, border, alongZ);
                        Compare(finest, coarse);
                        Compare(coarse, finest);
                    }
            }
        return (borders, edges, open);
    }

    /// <summary>The comparison finds a drop of 5 cm and a missing piece, and accepts an edge cut in two.</summary>
    internal static bool Rules()
    {
        Edge whole = new(1, 0, 0, 10, 2);
        return Openings([whole], [new(1, 0, 0, 5, 1), new(1, 5, 1, 10, 2)]) == 0
            && Openings([whole], [new(1, 0, -.05f, 10, 1.95f)]) == 1
            && Openings([whole], [new(1, 0, 0, 7, 1.4f)]) == 1
            && Openings([whole], [new(2, 0, 0, 10, 2)]) == 1;
    }

    private static bool HasWidth(Edge e) => MathF.Abs(e.A0 - e.A1) > Gap;

    private static List<Edge> OnEdge(CellFileData cell, int tier, float border, bool alongZ)
    {
        var result = new List<Edge>();
        int across = alongZ ? 0 : 2, along = 2 - across;
        Span<int> on = stackalloc int[3];
        foreach (var lod in cell.Lods.Where(l => l.Tier == tier))
            foreach (var s in lod.Surfaces)
                for (int t = 0; t + 2 < s.Indices.Length; t += 3)
                {
                    int count = 0;
                    for (int k = 0; k < 3; k++)
                        if (MathF.Abs(s.Positions[s.Indices[t + k] * 3 + across] - border) <= OnBorder) on[count++] = s.Indices[t + k] * 3;
                    if (count != 2) continue;
                    var e = new Edge(s.MaterialId, s.Positions[on[0] + along], s.Positions[on[0] + 1], s.Positions[on[1] + along], s.Positions[on[1] + 1]);
                    if (MathF.Abs(e.A0 - e.A1) + MathF.Abs(e.Y0 - e.Y1) > .01f) result.Add(e);
                }
        return result;
    }

    private static int Openings(List<Edge> edges, List<Edge> others)
    {
        var near = new Dictionary<(int Material, int Meter), List<Edge>>();
        foreach (Edge o in others)
            for (int m = (int)MathF.Floor(MathF.Min(o.A0, o.A1) - Gap); m <= (int)MathF.Floor(MathF.Max(o.A0, o.A1) + Gap); m++)
            {
                if (!near.TryGetValue((o.Material, m), out var list)) near[(o.Material, m)] = list = new();
                list.Add(o);
            }
        int open = 0;
        foreach (Edge e in edges)
        {
            float length = MathF.Sqrt((e.A1 - e.A0) * (e.A1 - e.A0) + (e.Y1 - e.Y0) * (e.Y1 - e.Y0)), missing = 0;
            int samples = Math.Clamp((int)MathF.Ceiling(length / Step), 2, 64);
            for (int i = 0; i < samples; i++)
            {
                float f = (i + .5f) / samples, a = e.A0 + (e.A1 - e.A0) * f, y = e.Y0 + (e.Y1 - e.Y0) * f;
                if (!near.TryGetValue((e.Material, (int)MathF.Floor(a)), out var list) || !list.Any(o => Distance(o, a, y) < Gap)) missing += length / samples;
            }
            if (missing > Gap) open++;
        }
        return open;
    }

    private static float Distance(Edge o, float a, float y)
    {
        float da = o.A1 - o.A0, dy = o.Y1 - o.Y0;
        float t = Math.Clamp(((a - o.A0) * da + (y - o.Y0) * dy) / MathF.Max(da * da + dy * dy, 1e-12f), 0, 1);
        return MathF.Sqrt(MathF.Pow(a - o.A0 - t * da, 2) + MathF.Pow(y - o.Y0 - t * dy, 2));
    }
}

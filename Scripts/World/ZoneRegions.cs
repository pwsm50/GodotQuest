using System.Text.Json;
using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Answers "is this point in water, slime or lava?" and "is it in a zone line?" from the zone's own region tree, the same volumes classic
/// EQ used. The extractor writes the tree to &lt;zone&gt;_regions.json: planes in raw EQ space, leaves tagged with types.
/// Pools that EverQuest painted without a volume come from WaterGaps.json, which tools/build-water-gaps.cjs writes.
/// </summary>
internal sealed class ZoneRegions
{
    /// <summary>A zone line volume. It names its destination itself, or has a number that ZoneLines.json knows.</summary>
    internal sealed record Line(int Number, ZoneExit? Exit);

    private readonly record struct Region(Vector3 Normal, float D, int Front, int Back, bool Leaf, bool Wet, bool Burns, bool Slime, Line? Line);
    // EverQuest also marks the ring of fire in the Plane of Fear and a thin glowing pane in North Freeport as lava.
    // They burn, but they are no liquid: nothing splashes, nobody drowns, and the view stays clear.
    private static readonly HashSet<string> OnlyFire = new(StringComparer.OrdinalIgnoreCase) { "fearplane", "freportn" };
    /// <summary>The zone whose fire is thick enough to swim in, as in EverQuest.</summary>
    private const string SwimmingFire = "fearplane";
    private readonly bool _fireCarries;
    /// <summary>A pool that EverQuest painted but left without a volume, in the units of the extracted zone.</summary>
    private readonly record struct Gap(float MinX, float MinZ, float MaxX, float MaxZ, float Floor, float Top, Region Liquid);
    private static readonly Lazy<Dictionary<string, JsonElement[][]>> AllGaps = new(() =>
    {
        using var stream = typeof(ZoneRegions).Assembly.GetManifestResourceStream("WaterGaps.json") ?? throw new InvalidOperationException("WaterGaps.json is not embedded");
        return JsonSerializer.Deserialize<Dictionary<string, JsonElement[][]>>(stream)!;
    });
    // The liquids whose surface is the painted sludge (SludgeSurface.cs). The volumes themselves say water, or lava in the Crypt
    // of Decay. The Plane of Time also has clean water, so there only the two pools of its disease wing count, in metres.
    private static readonly Dictionary<string, Aabb[]> Filthy = new(StringComparer.OrdinalIgnoreCase)
    {
        ["podisease"] = [], ["codecay"] = [],
        ["potimeb"] = [new(new(50, -20, -120), new(70, 22, 70)), new(new(-118, 95, -120), new(68, 12, 70))],
    };
    private Aabb[]? _filthy;
    private readonly Gap[] _gaps;
    private readonly float _unitScale;
    private readonly Region[] _nodes;
    private readonly Transform3D _toEq;
    private readonly bool _hasLines;

    private ZoneRegions(Region[] nodes, Transform3D toEq, Gap[] gaps, float unitScale, bool fireCarries)
    {
        _fireCarries = fireCarries;
        _gaps = gaps;
        _unitScale = unitScale;
        _nodes = nodes;
        _toEq = toEq;
        _hasLines = nodes.Any(n => n.Line != null);
    }

    /// <summary>Whether there is any liquid to swim in: water, slime or lava.</summary>
    internal bool HasWater { get; private init; }

    // As they are called in the file.
    private sealed record RegionFile(float[]? toScene, Node[]? nodes);
    private readonly record struct Node(float[]? n, float? d, int? front, int? back, string[]? types, JsonElement? zoneline);

    /// <summary>Null when the zone has no region file, or neither water, lava nor zone lines.</summary>
    internal static ZoneRegions? TryLoad(string assetsRoot, string zoneCode, float unitScale)
    {
        string code = EqAssetsIndex.CleanKey(zoneCode);
        if (EqAssetsIndex.RegionsFile(assetsRoot, code) is not { } path) return null;
        try
        {
            // Not as one JsonDocument: its working memory, up to 16 MB for a zone, would stay with the program.
            var file = JsonSerializer.Deserialize<RegionFile>(File.ReadAllBytes(path));
            if (file is not { toScene: { Length: >= 15 } m, nodes: { } listed }) throw new FormatException("no regions in it");
            var exits = ZoneExits.Of(code);
            var nodes = Array.ConvertAll(listed, n =>
            {
                if (n.types is { } types)
                {
                    bool lava = types.Contains("lava"), slime = types.Contains("waterblocklos");
                    return new Region(default, 0, -1, -1, true, lava && !OnlyFire.Contains(code) || slime || types.Any(t => t is "water" or "freezingwater"), lava, slime,
                        n.zoneline is { ValueKind: JsonValueKind.Object } line ? Read(line, exits) : null);
                }
                if (n is not { n: { Length: >= 3 } p, d: { } d, front: { } front, back: { } back }) throw new FormatException("a region without its plane");
                return new Region(new Vector3(p[0], p[1], p[2]), d, front, back, false, false, false, false, null);
            });
            var gaps = GapsOf(code);
            bool water = gaps.Length > 0 || nodes.Any(n => n.Wet);
            if (!water && !nodes.Any(n => n.Line != null || n.Burns)) return null;
            var toWorld = new Transform3D(new Vector3(m[0], m[1], m[2]), new Vector3(m[4], m[5], m[6]),
                new Vector3(m[8], m[9], m[10]), new Vector3(m[12], m[13], m[14])).Scaled(Vector3.One * unitScale);
            return new ZoneRegions(nodes, toWorld.AffineInverse(), gaps, unitScale, code.Equals(SwimmingFire, StringComparison.OrdinalIgnoreCase)) { HasWater = water, _filthy = Filthy.GetValueOrDefault(code) };
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or IOException or FormatException)
        {
            GD.PushWarning($"EverQuest: no water volumes or zone lines for {code}: {ex.Message}");
            return null;
        }
    }

    private static Gap[] GapsOf(string code) => JoinedZones.Find(code) is { } joined ? [.. joined.Parts.SelectMany(p => GapsOf(p.Code).Select(g => g with
    {
        MinX = g.MinX - p.ShiftY * .1f, MaxX = g.MaxX - p.ShiftY * .1f, MinZ = g.MinZ + p.ShiftX * .1f, MaxZ = g.MaxZ + p.ShiftX * .1f, Floor = g.Floor + p.ShiftZ * .1f, Top = g.Top + p.ShiftZ * .1f,
    }))] : !AllGaps.Value.TryGetValue(code, out var rows) ? [] : rows.Select(r =>
    {
        string kind = r.Length > 6 ? r[6].GetString()! : "";
        return new Gap(r[0].GetSingle(), r[1].GetSingle(), r[2].GetSingle(), r[3].GetSingle(), r[4].GetSingle(), r[5].GetSingle(),
            new Region(default, 0, -1, -1, true, true, kind == "lava", kind == "slime", null));
    }).ToArray();

    private static Line Read(JsonElement line, IReadOnlyDictionary<int, ZoneExit> exits)
    {
        if (line.GetProperty("type").GetString() == "reference")
        {
            int number = line.GetProperty("index").GetInt32();
            return new Line(number, exits.GetValueOrDefault(number));
        }
        // Destinations stored in the client have x and y the other way round from the server, 999999 to keep a coordinate and 999
        // to keep the heading.
        float? Read(string name, float keep) => line.GetProperty(name) is { ValueKind: JsonValueKind.Number } v && v.GetSingle() < keep ? v.GetSingle() : null;
        string to = line.GetProperty("zone").GetString() ?? "";
        return new Line(-1, ZoneExits.Knows(to) ? ZoneExits.Now(new ZoneExit(to, Read("y", 900000), Read("x", 900000), Read("z", 900000), Read("heading", 512),
            line.TryGetProperty("shiftX", out var x) ? x.GetSingle() : 0f, line.TryGetProperty("shiftY", out var y) ? y.GetSingle() : 0f, line.TryGetProperty("shiftZ", out var z) ? z.GetSingle() : 0f)) : null);
    }

    /// <summary>Whether a point is in water, slime or lava.</summary>
    internal bool Contains(Vector3 world) => LiquidAt(world).Wet;
    internal bool IsLava(Vector3 world) => LiquidAt(world) is { Wet: true, Burns: true };
    /// <summary>EverQuest's water that blocks the line of sight: the slime of Guk, Runnyeye and Cazic-Thule.</summary>
    internal bool IsSlime(Vector3 world) => LiquidAt(world).Slime;
    /// <summary>Whether there is sludge anywhere, and whether a point is in it. It is also water or lava, and acts like that.</summary>
    internal bool HasSludge => HasWater && _filthy != null;
    internal bool IsSludge(Vector3 world) => _filthy != null && (_filthy.Length == 0 || _filthy.Any(b => b.HasPoint(world))) && LiquidAt(world).Wet;
    /// <summary>Whether one swims at a point: in any liquid, and in the ring of fire in the Plane of Fear.</summary>
    internal bool Carries(Vector3 world) => LiquidAt(world) is var at && (at.Wet || at.Burns && _fireCarries);
    /// <summary>The same, but only where it burns. One is slower there than in water.</summary>
    internal bool CarriesAndBurns(Vector3 world) => LiquidAt(world) is { Burns: true } at && (at.Wet || _fireCarries);
    /// <summary>Whether a point is in lava or in a wall of fire.</summary>
    internal bool Burns(Vector3 world) => LiquidAt(world).Burns;
    internal Line? LineAt(Vector3 world) => LeafAt(world).Line;

    /// <summary>The closest zone line that leads somewhere, and about how far away it is. Around the corners of its volume it counts as a little closer than it is.</summary>
    /// <param name="wanted">Lines that count.</param>
    internal (ZoneExit Exit, float Meters)? LineNear(Vector3 world, float reach, Func<ZoneExit, bool> wanted)
    {
        if (!_hasLines || _nodes.Length == 0) return null;
        Vector3 p = _toEq * world;
        // From the units of the planes to metres.
        float scale = 1f / (_toEq.Basis * Vector3.Right).Length();
        (ZoneExit, float)? best = null;
        float nearest = reach;
        var open = new Stack<(int Node, float Meters, int Depth)>();
        open.Push((0, 0f, 0));
        while (open.TryPop(out var next))
        {
            if (next.Meters >= nearest || next.Node < 0 || next.Node >= _nodes.Length || next.Depth > 500) continue;
            ref readonly Region n = ref _nodes[next.Node];
            if (n.Leaf)
            {
                if (n.Line?.Exit is { } exit && wanted(exit)) (best, nearest) = ((exit, next.Meters), next.Meters);
                continue;
            }
            float side = (n.Normal.Dot(p) + n.D) * scale / MathF.Max(n.Normal.Length(), 1e-6f);
            // The side the point is on comes off the stack first, so that the reach shrinks early.
            open.Push((side > 0f ? n.Back : n.Front, MathF.Max(next.Meters, MathF.Abs(side)), next.Depth + 1));
            open.Push((side > 0f ? n.Front : n.Back, next.Meters, next.Depth + 1));
        }
        return best;
    }

    /// <summary>Every volume of a zone line inside a box. The tree cuts one line into many pieces.</summary>
    internal List<(ZoneExit Exit, Aabb Around)> LineVolumes(Aabb within)
    {
        var found = new List<(ZoneExit, Aabb)>();
        var leads = new bool[_nodes.Length];
        var ways = new Stack<(int Node, bool Done)>([(0, false)]);
        while (ways.TryPop(out var way))
        {
            if (way.Node < 0 || way.Node >= _nodes.Length) continue;
            ref readonly Region n = ref _nodes[way.Node];
            if (n.Leaf) leads[way.Node] = n.Line?.Exit != null;
            else if (way.Done) leads[way.Node] = Leads(n.Front) || Leads(n.Back);
            else { ways.Push((way.Node, true)); ways.Push((n.Front, false)); ways.Push((n.Back, false)); }
        }
        Vector3 a = within.Position, b = within.End;
        Vector3 P(int i) => new((i & 1) == 0 ? a.X : b.X, (i & 2) == 0 ? a.Y : b.Y, (i & 4) == 0 ? a.Z : b.Z);
        int[][] sides = [[0, 1, 3, 2], [4, 5, 7, 6], [0, 1, 5, 4], [2, 3, 7, 6], [0, 2, 6, 4], [1, 3, 7, 5]];
        var open = new Stack<(int Node, List<Vector3[]> Body)>([(0, sides.Select(s => s.Select(P).ToArray()).ToList())]);
        while (open.TryPop(out var at))
        {
            if (!Leads(at.Node)) continue;
            ref readonly Region n = ref _nodes[at.Node];
            if (n.Leaf)
            {
                var around = new Aabb(at.Body[0][0], Vector3.Zero);
                foreach (var side in at.Body) foreach (var corner in side) around = around.Expand(corner);
                found.Add((n.Line!.Exit!, around));
                continue;
            }
            // The plane in the world: the transform only turns, mirrors and scales.
            var normal = new Vector3(n.Normal.Dot(_toEq.Basis.X), n.Normal.Dot(_toEq.Basis.Y), n.Normal.Dot(_toEq.Basis.Z));
            float size = normal.Length(), d = (n.Normal.Dot(_toEq.Origin) + n.D) / size;
            if (Cut(at.Body, normal / size, d) is { } front) open.Push((n.Front, front));
            if (Cut(at.Body, -normal / size, -d) is { } back) open.Push((n.Back, back));
        }
        return found;

        bool Leads(int node) => node >= 0 && node < leads.Length && leads[node];
    }

    /// <summary>What of a convex body lies in front of a plane, or null when that is nothing.</summary>
    private static List<Vector3[]>? Cut(List<Vector3[]> body, Vector3 normal, float d)
    {
        const float thin = .001f;
        var kept = new List<Vector3[]>();
        var edge = new List<Vector3>();
        bool inFront = false;
        foreach (var side in body)
        {
            var part = new List<Vector3>();
            for (int i = 0; i < side.Length; i++)
            {
                Vector3 p = side[i], q = side[(i + 1) % side.Length];
                float from = normal.Dot(p) + d, to = normal.Dot(q) + d;
                if (from > thin) inFront = true;
                if (from >= 0) part.Add(p);
                if (from >= 0 != to >= 0) { var cross = p.Lerp(q, from / (from - to)); part.Add(cross); edge.Add(cross); }
            }
            if (part.Count > 2) kept.Add([.. part]);
        }
        if (!inFront || kept.Count == 0) return null;
        if (edge.Count > 2)
        {
            // The cut itself becomes a side.
            var middle = edge.Aggregate(Vector3.Zero, (sum, p) => sum + p) / edge.Count;
            var across = normal.Cross(MathF.Abs(normal.Y) < .9f ? Vector3.Up : Vector3.Right).Normalized();
            var up = normal.Cross(across);
            kept.Add([.. edge.OrderBy(p => MathF.Atan2((p - middle).Dot(up), (p - middle).Dot(across)))]);
        }
        return kept;
    }

    /// <summary>Server coordinates of a point in the world.</summary>
    internal Vector3 ToServer(Vector3 world)
    {
        Vector3 p = _toEq * world;
        return new Vector3(p.Y, p.X, p.Z);
    }

    /// <summary>EverQuest's own volume, or else a pool it left without one.</summary>
    private Region LiquidAt(Vector3 world)
    {
        Region own = LeafAt(world);
        if (own.Wet || own.Burns || _gaps.Length == 0) return own;
        Vector3 p = world / _unitScale;
        foreach (ref readonly Gap g in _gaps.AsSpan())
            if (p.Y < g.Top && p.Y > g.Floor && p.X >= g.MinX && p.X < g.MaxX && p.Z >= g.MinZ && p.Z < g.MaxZ) return g.Liquid;
        return own;
    }

    private Region LeafAt(Vector3 world)
    {
        Vector3 p = _toEq * world;
        int i = 0;
        // The tree is acyclic, so the bound only matters for a damaged file.
        for (int depth = 0; i >= 0 && i < _nodes.Length && depth < _nodes.Length; depth++)
        {
            ref readonly Region n = ref _nodes[i];
            if (n.Leaf) return n;
            i = n.Normal.Dot(p) + n.D > 0f ? n.Front : n.Back;
        }
        return default;
    }
}

using System.Text.Json;
using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Answers "is this point in water, slime or lava?" and "is it in a zone line?" from the zone's own region tree, the same volumes classic
/// EQ used. The extractor writes the tree to &lt;zone&gt;_regions.json: planes in raw EQ space, leaves tagged with types.
/// </summary>
internal sealed class ZoneRegions
{
    /// <summary>A zone line volume. It names its destination itself, or has a number that ZoneLines.json knows.</summary>
    internal sealed record Line(int Number, ZoneExit? Exit);

    private readonly record struct Region(Vector3 Normal, float D, int Front, int Back, bool Leaf, bool Wet, bool Burns, bool Slime, Line? Line);
    // EverQuest also marks the ring of fire in the Plane of Fear and a thin glowing pane in North Freeport as lava.
    // They burn, but there is nothing to swim in.
    private static readonly HashSet<string> OnlyFire = new(StringComparer.OrdinalIgnoreCase) { "fearplane", "freportn" };
    private readonly Region[] _nodes;
    private readonly Transform3D _toEq;

    private ZoneRegions(Region[] nodes, Transform3D toEq)
    {
        _nodes = nodes;
        _toEq = toEq;
    }

    /// <summary>Whether there is any liquid to swim in: water, slime or lava.</summary>
    internal bool HasWater { get; private init; }

    /// <summary>Null when the zone has no region file, or neither water, lava nor zone lines.</summary>
    internal static ZoneRegions? TryLoad(string assetsRoot, string zoneCode, float unitScale)
    {
        string code = EqAssetsIndex.CleanKey(zoneCode);
        string path = Path.Combine(assetsRoot ?? "", "world", code, "Zone", code + "_regions.json");
        if (!File.Exists(path)) return null;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
            float[] m = doc.RootElement.GetProperty("toScene").EnumerateArray().Select(v => v.GetSingle()).ToArray();
            var exits = ZoneExits.Of(code);
            var nodes = doc.RootElement.GetProperty("nodes").EnumerateArray().Select(n =>
            {
                if (n.TryGetProperty("types", out var types))
                {
                    bool lava = types.EnumerateArray().Any(t => t.GetString() == "lava"), slime = types.EnumerateArray().Any(t => t.GetString() == "waterblocklos");
                    return new Region(default, 0, -1, -1, true, lava && !OnlyFire.Contains(code) || slime || types.EnumerateArray().Any(t => t.GetString() == "water"), lava, slime,
                        n.TryGetProperty("zoneline", out var line) && line.ValueKind == JsonValueKind.Object ? Read(line, exits) : null);
                }
                var p = n.GetProperty("n");
                return new Region(new Vector3(p[0].GetSingle(), p[1].GetSingle(), p[2].GetSingle()), n.GetProperty("d").GetSingle(),
                    n.GetProperty("front").GetInt32(), n.GetProperty("back").GetInt32(), false, false, false, false, null);
            }).ToArray();
            bool water = nodes.Any(n => n.Wet);
            if (!water && !nodes.Any(n => n.Line != null || n.Burns)) return null;
            var toWorld = new Transform3D(new Vector3(m[0], m[1], m[2]), new Vector3(m[4], m[5], m[6]),
                new Vector3(m[8], m[9], m[10]), new Vector3(m[12], m[13], m[14])).Scaled(Vector3.One * unitScale);
            return new ZoneRegions(nodes, toWorld.AffineInverse()) { HasWater = water };
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or IOException or FormatException)
        {
            GD.PushWarning($"EverQuest: no water volumes or zone lines for {code}: {ex.Message}");
            return null;
        }
    }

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
        return new Line(-1, ZoneExits.Knows(to) ? new ZoneExit(to, Read("y", 900000), Read("x", 900000), Read("z", 900000), Read("heading", 512)) : null);
    }

    /// <summary>Whether a point is in water, slime or lava.</summary>
    internal bool Contains(Vector3 world) => LeafAt(world).Wet;
    internal bool IsLava(Vector3 world) => LeafAt(world) is { Wet: true, Burns: true };
    /// <summary>EverQuest's water that blocks the line of sight: the slime of Guk, Runnyeye and Cazic-Thule.</summary>
    internal bool IsSlime(Vector3 world) => LeafAt(world).Slime;
    /// <summary>Whether a point is in lava or in a wall of fire.</summary>
    internal bool Burns(Vector3 world) => LeafAt(world).Burns;
    internal Line? LineAt(Vector3 world) => LeafAt(world).Line;

    /// <summary>Server coordinates of a point in the world.</summary>
    internal Vector3 ToServer(Vector3 world)
    {
        Vector3 p = _toEq * world;
        return new Vector3(p.Y, p.X, p.Z);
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

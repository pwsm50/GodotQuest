using System.Text.Json;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Answers "is this point under water?" from the zone's own region tree, the same volumes classic EQ used.
/// The extractor writes the tree to &lt;zone&gt;_regions.json: planes in raw EQ space, leaves tagged with types.
/// </summary>
internal sealed class WaterRegions
{
    private readonly record struct Region(Vector3 Normal, float D, int Front, int Back, bool Leaf, bool Water);
    private readonly Region[] _nodes;
    private readonly Transform3D _toEq;

    private WaterRegions(Region[] nodes, Transform3D toEq)
    {
        _nodes = nodes;
        _toEq = toEq;
    }

    /// <summary>Null when the zone has no region file or no water.</summary>
    internal static WaterRegions? TryLoad(string assetsRoot, string zoneCode, float unitScale)
    {
        string code = EqAssetsIndex.CleanKey(zoneCode);
        string path = Path.Combine(assetsRoot ?? "", "world", code, "Zone", code + "_regions.json");
        if (!File.Exists(path)) return null;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
            float[] m = doc.RootElement.GetProperty("toScene").EnumerateArray().Select(v => v.GetSingle()).ToArray();
            var nodes = doc.RootElement.GetProperty("nodes").EnumerateArray().Select(n =>
            {
                if (n.TryGetProperty("types", out var types))
                    return new Region(default, 0, -1, -1, true, types.EnumerateArray().Any(t => t.GetString() == "water"));
                var p = n.GetProperty("n");
                return new Region(new Vector3(p[0].GetSingle(), p[1].GetSingle(), p[2].GetSingle()), n.GetProperty("d").GetSingle(),
                    n.GetProperty("front").GetInt32(), n.GetProperty("back").GetInt32(), false, false);
            }).ToArray();
            if (!nodes.Any(n => n.Water)) return null;
            var toWorld = new Transform3D(new Vector3(m[0], m[1], m[2]), new Vector3(m[4], m[5], m[6]),
                new Vector3(m[8], m[9], m[10]), new Vector3(m[12], m[13], m[14])).Scaled(Vector3.One * unitScale);
            return new WaterRegions(nodes, toWorld.AffineInverse());
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or IOException or FormatException)
        {
            GD.PushWarning($"Camp Check: no water volumes for {code}: {ex.Message}");
            return null;
        }
    }

    internal bool Contains(Vector3 world)
    {
        Vector3 p = _toEq * world;
        int i = 0;
        // The tree is acyclic, so the bound only matters for a damaged file.
        for (int depth = 0; i >= 0 && i < _nodes.Length && depth < _nodes.Length; depth++)
        {
            ref readonly Region n = ref _nodes[i];
            if (n.Leaf) return n.Water;
            i = n.Normal.Dot(p) + n.D > 0f ? n.Front : n.Back;
        }
        return false;
    }
}

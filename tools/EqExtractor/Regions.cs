using System.Collections;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using LanternExtractor;
using LanternExtractor.EQ.Archive;
using LanternExtractor.EQ.Wld;
using LanternExtractor.EQ.Wld.DataTypes;
using LanternExtractor.EQ.Wld.Fragments;
using LanternExtractor.Infrastructure.Logger;

// Writes a zone's BSP region tree (which parts of space are water, lava, freezing water, ...)
// with every split plane already moved into the render glTF's scene space.
static class Regions
{
    public static (int nodes, Dictionary<string, int> counts) Build(string eqDir, string zone, string gltfPath, string outPath, ILogger log, Settings s)
    {
        var arc = ArchiveFactory.GetArchive(Path.Combine(eqDir, zone + ".s3d"), log);
        if (arc == null || !arc.Initialize()) throw new Exception("zone archive did not open");
        var wld = new WldFileZone(arc.GetFile(zone + ".wld"), zone, WldType.Zone, log, s, null);
        wld.Initialize(Path.GetTempPath(), false);

        // BspTree is internal to Lantern: find it through the fragment type table.
        var dictMember = typeof(WldFile).GetField("FragmentTypeDictionary", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
        var dict = (IDictionary)(dictMember?.GetValue(wld) ?? typeof(WldFile).GetProperty("FragmentTypeDictionary", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).GetValue(wld));
        object tree = null;
        foreach (DictionaryEntry e in dict)
            if (((Type)e.Key).Name == "BspTree" && e.Value is IList l && l.Count > 0) tree = l[0];
        if (tree == null) throw new Exception("no BSP tree");
        var nodes = (List<BspNode>)tree.GetType().GetProperty("Nodes").GetValue(tree);

        // Region (1-based id) -> types, from the region-type fragments.
        var regionCount = wld.GetFragmentsOfType<BspRegion>().Count;
        var types = new Dictionary<int, SortedSet<string>>();
        var zonelines = new Dictionary<int, BspRegionType>();
        foreach (var rt in wld.GetFragmentsOfType<BspRegionType>())
        {
            var names = (rt.RegionTypes ?? new List<RegionType>()).Where(t => t != RegionType.Normal).Select(Name).ToList();
            if (names.Count == 0) continue;
            foreach (var idx in rt.BspRegionIndices ?? new List<int>())
            {
                var id = idx + 1;
                if (!types.TryGetValue(id, out var set)) types[id] = set = new SortedSet<string>();
                foreach (var n in names) set.Add(n);
                if (rt.Zoneline != null && names.Contains("zoneline")) zonelines.TryAdd(id, rt);
            }
        }

        // Scene <- glTF local (x, y, z) <- WLD (x, z, y): read the zone node's matrix from the glTF.
        var mat = Matrix4x4.Identity;
        using (var doc = JsonDocument.Parse(File.ReadAllBytes(gltfPath)))
        {
            var root = doc.RootElement;
            var meshNames = root.GetProperty("meshes").EnumerateArray().Select(m => m.TryGetProperty("name", out var n) ? n.GetString() : "").ToList();
            foreach (var node in root.GetProperty("nodes").EnumerateArray())
                if (node.TryGetProperty("mesh", out var mi) && meshNames[mi.GetInt32()] == zone && node.TryGetProperty("matrix", out var ma))
                {
                    var a = ma.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                    mat = new Matrix4x4(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10], a[11], a[12], a[13], a[14], a[15]);
                    break;
                }
        }
        // toScene: raw WLD (x, y, z) -> glTF local (x, z, y) -> zone node matrix. Sampled into a column-major 4x4.
        Vector3 Scene(Vector3 p) => Vector3.Transform(new Vector3(p.X, p.Z, p.Y), mat);
        var o = Scene(Vector3.Zero);
        var cx = Scene(Vector3.UnitX) - o; var cy = Scene(Vector3.UnitY) - o; var cz = Scene(Vector3.UnitZ) - o;
        var toScene = new float[] { cx.X, cx.Y, cx.Z, 0, cy.X, cy.Y, cy.Z, 0, cz.X, cz.Y, cz.Z, 0, o.X, o.Y, o.Z, 1 };

        var ci = CultureInfo.InvariantCulture;
        string F(float v) => v.ToString("0.######", ci);
        var counts = new Dictionary<string, int>();
        var sb = new StringBuilder();
        sb.Append("{\"format\":\"campcheck-eq-regions-1\",\"zone\":\"").Append(zone).Append("\",\n");
        sb.Append("\"toScene\":[").Append(string.Join(",", toScene.Select(F))).Append("],\n");
        sb.Append("\"frontRule\":\"n.p+d>0\",\n");
        sb.Append("\"note\":\"p is a raw EQ WLD point (scene point mapped through the inverse of toScene). Root is nodes[0]. Test n.p+d > 0: go to front, otherwise back. -1 = no child (outside every region). A node with types is a leaf; [] = plain space.\",\n");
        sb.Append("\"nodes\":[\n");
        for (int i = 0; i < nodes.Count; i++)
        {
            var n = nodes[i];
            if (n.RegionId > 0)
            {
                var t = types.TryGetValue(n.RegionId, out var set) ? set.ToList() : new List<string>();
                foreach (var v in t) counts[v] = counts.GetValueOrDefault(v) + 1;
                sb.Append("{\"types\":[").Append(string.Join(",", t.Select(v => "\"" + v + "\""))).Append("],");
                if (zonelines.TryGetValue(n.RegionId, out var zrt))
                {
                    var zl = zrt.Zoneline;
                    bool abs = zl.Type == ZonelineType.Absolute;
                    if (abs) ZoneStats.Direct++; else ZoneStats.IndexOnly++;
                    var zid = abs ? zl.ZoneIndex : -1;
                    var zname = abs && ZoneIds.Short.TryGetValue(zid, out var zs) ? "\"" + zs + "\"" : "null";
                    sb.Append("\"zoneline\":{\"type\":\"").Append(abs ? "absolute" : "reference").Append("\",\"zoneId\":").Append(abs ? zid.ToString(ci) : "null")
                      .Append(",\"zone\":").Append(zname)
                      .Append(",\"x\":").Append(abs ? F(zl.Position.x) : "null").Append(",\"y\":").Append(abs ? F(zl.Position.y) : "null").Append(",\"z\":").Append(abs ? F(zl.Position.z) : "null")
                      .Append(",\"heading\":").Append(abs ? zl.Heading.ToString(ci) : "null")
                      .Append(",\"index\":").Append(abs ? "null" : zl.Index.ToString(ci))
                      .Append(",\"raw\":").Append(JsonSerializer.Serialize(zrt.RegionString ?? zrt.Name ?? "")).Append('}');
                }
                else sb.Length--; // drop trailing comma
                sb.Append('}');
            }
            else
            {
                sb.Append("{\"n\":[").Append(F(n.NormalX)).Append(',').Append(F(n.NormalY)).Append(',').Append(F(n.NormalZ))
                  .Append("],\"d\":").Append(F(n.SplitDistance)).Append(",\"front\":").Append(n.LeftNode).Append(",\"back\":").Append(n.RightNode).Append('}');
            }
            sb.Append(i + 1 < nodes.Count ? ",\n" : "\n");
        }
        sb.Append("]}\n");
        File.WriteAllText(outPath, sb.ToString());
        return (nodes.Count, counts);
    }

    // Point lookup, the same walk the mod does; returns the leaf's types or null when outside.
    static readonly Dictionary<string, JsonDocument> cache = new();
    public static List<string> Lookup(string regionsJson, Vector3 scene)
    {
        if (!cache.TryGetValue(regionsJson, out var doc)) cache[regionsJson] = doc = JsonDocument.Parse(File.ReadAllBytes(regionsJson));
        var r = doc.RootElement;
        var t = r.GetProperty("toScene").EnumerateArray().Select(x => x.GetSingle()).ToArray();
        var m = new Matrix4x4(t[0], t[1], t[2], t[3], t[4], t[5], t[6], t[7], t[8], t[9], t[10], t[11], t[12], t[13], t[14], t[15]);
        Matrix4x4.Invert(m, out var inv);
        var p = Vector3.Transform(scene, inv);
        var nodes = r.GetProperty("nodes");
        int i = 0;
        while (i >= 0)
        {
            var n = nodes[i];
            if (n.TryGetProperty("types", out var ty)) return ty.EnumerateArray().Select(x => x.GetString()).ToList();
            var nv = n.GetProperty("n").EnumerateArray().Select(x => x.GetSingle()).ToArray();
            var dist = nv[0] * p.X + nv[1] * p.Y + nv[2] * p.Z + n.GetProperty("d").GetSingle();
            i = dist > 0 ? n.GetProperty("front").GetInt32() : n.GetProperty("back").GetInt32();
        }
        return null;
    }
    public static class ZoneStats { public static int Direct, IndexOnly; }

    static string Name(RegionType t) => t switch
    {
        RegionType.Water => "water",
        RegionType.Lava => "lava",
        RegionType.FreezingWater => "freezingwater",
        RegionType.WaterBlockLos => "waterblocklos",
        RegionType.Zoneline => "zoneline",
        RegionType.Pvp => "pvp",
        RegionType.Slippery => "slippery",
        _ => "unknown",
    };
}






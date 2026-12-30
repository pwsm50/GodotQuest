using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using LanternExtractor;
using LanternExtractor.EQ.Archive;
using LanternExtractor.EQ.Wld;
using LanternExtractor.EQ.Wld.Fragments;
using LanternExtractor.EQ.Wld.Helpers;
using LanternExtractor.Infrastructure.Logger;

// Builds a merged collision mesh (zone + placed objects, solid polygons only) in the
// render glTF's scene space: the same node matrices the zone glTF uses are applied.
static class Collision
{
    static string Key(string n) => n.ToLowerInvariant().Replace("_dmspritedef", "").Replace("_actordef", "");

    internal static WldFileZone Load(string archivePath, string wldName, WldType type, ILogger log, Settings s)
    {
        if (!File.Exists(archivePath)) return null;
        var arc = ArchiveFactory.GetArchive(archivePath, log);
        if (arc == null || !arc.Initialize()) return null;
        var f = arc.GetFile(wldName);
        if (f == null) return null;
        var wld = new WldFileZone(f, Path.GetFileNameWithoutExtension(wldName), type, log, s, null);
        wld.Initialize(Path.GetTempPath(), false);
        return wld;
    }

    // glTF mesh-local position from a WLD vertex (Lantern swaps Y/Z and adds the mesh center).
    static Vector3 Local(Mesh m, int i)
    {
        var v = m.Vertices[i] + m.Center;
        return new Vector3(v.x, v.z, v.y);
    }

    public static (int tris, float[] min, float[] max) Build(string eqDir, string zone, string gltfPath, string objOut, ILogger log, Settings s, bool verbose)
    {
        var zoneMeshes = Load(Path.Combine(eqDir, zone + ".s3d"), zone + ".wld", WldType.Zone, log, s)?.GetFragmentsOfType<Mesh>() ?? new();
        var objMeshes = new Dictionary<string, Mesh>();
        // Objects whose meshes hang on a whole skeleton, such as lamps, by the name they have in the glTF: the solid corners in the
        // resting pose. Those with a mesh on a single bone, mostly trees and grass that sway, stay as they always were: with
        // them the Wakening Land would have nine times the walls, grass among them.
        var jointed = new Dictionary<string, List<Vector3>>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in new[] { "_obj", "_2_obj" })
        {
            if (Load(Path.Combine(eqDir, zone + part + ".s3d"), zone + part + ".wld", WldType.Objects, log, s) is not { } wld) continue;
            foreach (var m in wld.GetFragmentsOfType<Mesh>())
                if (part == "_obj") objMeshes[Key(m.Name)] = m;
                else objMeshes.TryAdd(Key(m.Name), m);
            foreach (var skeleton in wld.GetFragmentsOfType<SkeletonHierarchy>())
            {
                if (skeleton.Meshes is not { Count: > 0 }) continue;
                var corners = new List<Vector3>();
                MeshExportHelper.InPose(skeleton, (m, _) =>
                {
                    foreach (var p in m.Indices.Where(p => p.IsSolid)) corners.AddRange(new[] { Local(m, p.Vertex1), Local(m, p.Vertex2), Local(m, p.Vertex3) });
                });
                jointed.TryAdd(FragmentNameCleaner.CleanName(skeleton), corners);
            }
        }

        using var doc = JsonDocument.Parse(File.ReadAllBytes(gltfPath));
        var root = doc.RootElement;
        var meshNames = root.GetProperty("meshes").EnumerateArray().Select(m => m.TryGetProperty("name", out var n) ? n.GetString() : "").ToList();

        var sb = new StringBuilder();
        sb.Append("# Collision for ").Append(zone).Append(": solid polygons of the zone and its placed objects, in the zone glTF's scene space\n");
        int vbase = 1, tris = 0;
        var min = new[] { float.MaxValue, float.MaxValue, float.MaxValue };
        var max = new[] { float.MinValue, float.MinValue, float.MinValue };
        int missing = 0;
        var checkedNames = new HashSet<string>();
        var ci = CultureInfo.InvariantCulture;

        void Emit(IEnumerable<Mesh> meshes, Matrix4x4 mat)
        {
            foreach (var m in meshes)
                Corners(m.Indices.Where(p => p.IsSolid).SelectMany(p => new[] { Local(m, p.Vertex1), Local(m, p.Vertex2), Local(m, p.Vertex3) }), mat);
        }

        void Corners(IEnumerable<Vector3> all, Matrix4x4 mat)
        {
            foreach (var corners in all.Chunk(3))
            {
                foreach (var corner in corners)
                {
                    var w = Vector3.Transform(corner, mat);
                    sb.Append("v ").Append(w.X.ToString("0.####", ci)).Append(' ').Append(w.Y.ToString("0.####", ci)).Append(' ').Append(w.Z.ToString("0.####", ci)).Append('\n');
                    min[0] = Math.Min(min[0], w.X); min[1] = Math.Min(min[1], w.Y); min[2] = Math.Min(min[2], w.Z);
                    max[0] = Math.Max(max[0], w.X); max[1] = Math.Max(max[1], w.Y); max[2] = Math.Max(max[2], w.Z);
                }
                sb.Append("f ").Append(vbase).Append(' ').Append(vbase + 1).Append(' ').Append(vbase + 2).Append('\n');
                vbase += 3; tris++;
            }
        }

        foreach (var node in root.GetProperty("nodes").EnumerateArray())
        {
            if (!node.TryGetProperty("mesh", out var mi)) continue;
            var mat = Matrix4x4.Identity;
            if (node.TryGetProperty("matrix", out var ma))
            {
                var a = ma.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                // glTF is column-major; System.Numerics uses row vectors, so element order matches directly.
                mat = new Matrix4x4(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10], a[11], a[12], a[13], a[14], a[15]);
            }
            var name = meshNames[mi.GetInt32()] ?? "";
            if (name == zone) { Emit(zoneMeshes, mat); continue; }
            var baseName = name.Contains('.') ? name[..name.LastIndexOf('.')] : name;
            // A mesh often has the name of the skeleton it hangs on, and lies elsewhere without it.
            if (jointed.TryGetValue(baseName, out var solid)) { Corners(solid, mat); continue; }
            if (objMeshes.TryGetValue(Key(baseName), out var om))
            {
                if (verbose && checkedNames.Add(baseName))
                {
                    float gx0 = float.MaxValue, gx1 = float.MinValue, gy0 = float.MaxValue, gy1 = float.MinValue; foreach (var pr in root.GetProperty("meshes")[mi.GetInt32()].GetProperty("primitives").EnumerateArray()) { var acc = root.GetProperty("accessors")[pr.GetProperty("attributes").GetProperty("POSITION").GetInt32()]; gx0 = Math.Min(gx0, acc.GetProperty("min")[0].GetSingle()); gx1 = Math.Max(gx1, acc.GetProperty("max")[0].GetSingle()); gy0 = Math.Min(gy0, acc.GetProperty("min")[1].GetSingle()); gy1 = Math.Max(gy1, acc.GetProperty("max")[1].GetSingle()); }
                    float lx = float.MaxValue, hx = float.MinValue, ly = float.MaxValue, hy = float.MinValue;
                    for (int i = 0; i < om.Vertices.Count; i++) { var l = Local(om, i); lx = Math.Min(lx, l.X); hx = Math.Max(hx, l.X); ly = Math.Min(ly, l.Y); hy = Math.Max(hy, l.Y); }
                    
                    if (Math.Abs(gy0 - ly) > 0.5 || Math.Abs(gy1 - hy) > 0.5 || Math.Abs(gx0 - lx) > 0.5 || Math.Abs(gx1 - hx) > 0.5)
                        Console.WriteLine($"   mismatch {baseName}: mine x {lx}..{hx} y {ly}..{hy}  gltf x {gx0}..{gx1} y {gy0}..{gy1}");
                }
                Emit(new[] { om }, mat);
            }
            else missing++;
        }
        File.WriteAllText(objOut, sb.ToString());
        if (verbose) Console.WriteLine($"  collision {zone}: {tris} tris, {missing} object nodes without a static mesh");
        return (tris, min, max);
    }
}



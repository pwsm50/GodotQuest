using System.Text.Json;
using GlmSharp;
using LanternExtractor;
using LanternExtractor.EQ.Wld;
using LanternExtractor.EQ.Wld.Fragments;
using LanternExtractor.EQ.Wld.Helpers;
using LanternExtractor.Infrastructure.Logger;

// Compares placed objects on bones, such as trees, with the zone files extracted before: whether each part stands where its bone
// has it. It only reads. "--what poses", docs/reference/eq-extractor.md
static class Poses
{
    public static int Run(string eq, string world, HashSet<string> only, TextWriter to, ILogger log, Settings s)
    {
        int wrong = 0;
        var lines = new string[Names.Zones.Length][];
        Parallel.For(0, Names.Zones.Length, new ParallelOptions { MaxDegreeOfParallelism = 3 }, i =>
        {
            string zone = Names.Zones[i].shortName;
            if (only != null && !only.Contains(zone)) return;
            var found = new List<string>();
            try { found = Zone(eq, world, zone, log, s); }
            catch (Exception e) { found.Add($"{zone}\tERROR\t{e.GetType().Name} {e.Message}"); }
            lines[i] = found.ToArray();
        });
        foreach (string line in lines.Where(l => l != null).SelectMany(l => l)) { to.WriteLine(line); if (line.Contains("\tWRONG")) wrong++; }
        to.WriteLine($"{wrong} models stand wrong");
        return wrong;
    }

    private static List<string> Zone(string eq, string world, string zone, ILogger log, Settings s)
    {
        var lines = new List<string>();
        var extracted = Lowest(Path.Combine(world, zone, "Zone", zone + ".gltf"));
        if (extracted.Count == 0) return lines;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string part in new[] { "_obj", "_2_obj" })
        {
            if (Collision.Load(Path.Combine(eq, zone + part + ".s3d"), zone + part + ".wld", WldType.Objects, log, s) is not { } wld) continue;
            foreach (var skeleton in wld.GetFragmentsOfType<SkeletonHierarchy>())
            {
                string name = FragmentNameCleaner.CleanName(skeleton);
                if (!seen.Add(name) || !extracted.TryGetValue(name, out var file)) continue;
                (float low, float high) raw = (float.MaxValue, float.MinValue), now = raw, right = raw;
                void Take(ref (float low, float high) range, float z) => range = (Math.Min(range.low, z), Math.Max(range.high, z));
                var parts = new List<string>();
                MeshExportHelper.InPose(skeleton, (mesh, bone) => { foreach (var v in mesh.Vertices) Take(ref now, v.z + mesh.Center.z); });
                for (int b = 0; b < skeleton.Skeleton.Count; b++)
                {
                    if (skeleton.Skeleton[b].MeshReference?.Mesh is not { } mesh) continue;
                    var at = Chain(skeleton, b);
                    foreach (var v in mesh.Vertices) { Take(ref raw, v.z + mesh.Center.z); Take(ref right, (at * new vec4(v + mesh.Center, 1f)).z); }
                    var bone = skeleton.Skeleton[b];
                    var frames = bone.Track?.TrackDefFragment?.Frames;
                    parts.Add($"bone {b} '{bone.Name}' as '{bone.CleanedName}' known {skeleton.Animations["pos"].TracksCleaned.ContainsKey(bone.CleanedName)} frames {frames?.Count} moved {frames?[0].Translation} size {frames?[0].Scale} center {mesh.Center}");
                }
                foreach (var mesh in skeleton.Meshes) foreach (var piece in mesh.MobPieces)
                {
                    var at = Chain(skeleton, piece.Key);
                    for (int v = piece.Value.Start; v < Math.Min(piece.Value.Start + piece.Value.Count, mesh.Vertices.Count); v++) { Take(ref raw, mesh.Vertices[v].z + mesh.Center.z); Take(ref right, (at * new vec4(mesh.Vertices[v] + mesh.Center, 1f)).z); }
                }
                if (right.low > right.high) continue;
                bool Same((float low, float high) a, (float low, float high) b) => Math.Abs(a.low - b.low) < .3f && Math.Abs(a.high - b.high) < .3f;
                string Say((float low, float high) r) => FormattableString.Invariant($"{r.low:0.0}..{r.high:0.0}");
                bool tool = Same(now, right), old = Same((file.low, file.high), right);
                if (tool && old && !name.Contains("tree", StringComparison.OrdinalIgnoreCase)) continue;
                lines.Add($"{zone}\t{(tool && old ? "ok" : "WRONG")}\t{name}\tplaced {file.placed}\tbones {skeleton.Skeleton.Count}\tright {Say(right)}\ttool {Say(now)}\tfile {Say((file.low, file.high))}\tno bone {Say(raw)}\t{string.Join(" | ", parts.Take(2))}");
            }
        }
        return lines;
    }

    // From the bones themselves, without looking anything up by name.
    private static mat4 Chain(SkeletonHierarchy skeleton, int bone)
    {
        var all = mat4.Identity;
        for (var b = skeleton.Skeleton[bone]; b != null; b = b.Parent)
        {
            if (b.Track?.TrackDefFragment?.Frames is not { Count: > 0 } frames) continue;
            all = mat4.Translate(frames[0].Translation) * new mat4(frames[0].Rotation) * mat4.Scale(frames[0].Scale, frames[0].Scale, frames[0].Scale) * all;
        }
        return all;
    }

    private static Dictionary<string, (int placed, float low, float high)> Lowest(string gltf)
    {
        var found = new Dictionary<string, (int, float, float)>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(gltf)) return found;
        using var doc = JsonDocument.Parse(File.ReadAllBytes(gltf));
        var root = doc.RootElement;
        byte[] data = File.ReadAllBytes(Path.ChangeExtension(gltf, ".bin"));
        var (accessors, views, meshes) = (root.GetProperty("accessors"), root.GetProperty("bufferViews"), root.GetProperty("meshes"));
        static int Whole(JsonElement e, string name, int otherwise) => e.TryGetProperty(name, out var v) ? v.GetInt32() : otherwise;
        foreach (var node in root.GetProperty("nodes").EnumerateArray())
        {
            if (!node.TryGetProperty("mesh", out var at)) continue;
            var mesh = meshes[at.GetInt32()];
            string name = System.Text.RegularExpressions.Regex.Replace(mesh.TryGetProperty("name", out var n) ? n.GetString() : "", @"\.\d+$", "");
            if (found.TryGetValue(name, out var before)) { found[name] = (before.Item1 + 1, before.Item2, before.Item3); continue; }
            float low = float.MaxValue, high = float.MinValue;
            foreach (var part in mesh.GetProperty("primitives").EnumerateArray())
            {
                var points = accessors[part.GetProperty("attributes").GetProperty("POSITION").GetInt32()];
                var view = views[points.GetProperty("bufferView").GetInt32()];
                int start = Whole(view, "byteOffset", 0) + Whole(points, "byteOffset", 0), step = Whole(view, "byteStride", 12);
                var corners = accessors[part.GetProperty("indices").GetInt32()];
                var list = views[corners.GetProperty("bufferView").GetInt32()];
                int from = Whole(list, "byteOffset", 0) + Whole(corners, "byteOffset", 0), size = corners.GetProperty("componentType").GetInt32() == 5125 ? 4 : 2;
                for (int i = 0; i < corners.GetProperty("count").GetInt32(); i++)
                {
                    int c = size == 4 ? BitConverter.ToInt32(data, from + i * 4) : BitConverter.ToUInt16(data, from + i * 2);
                    float y = BitConverter.ToSingle(data, start + c * step + 4);
                    (low, high) = (Math.Min(low, y), Math.Max(high, y));
                }
            }
            found[name] = (1, low, high);
        }
        return found;
    }
}

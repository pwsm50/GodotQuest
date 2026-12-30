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
internal sealed class ZoneJoiner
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
        => (_zone, _target, _folder, _log) = (zone, target, Path.GetDirectoryName(target.FileFull)!, log);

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
        for (int p = 0; p < models.Length; p++) grounds[p] = Ground(models[p], p);
        var seams = new List<Vector3>[models.Length - 1];
        for (int s = 0; s < seams.Length; s++) seams[s] = Sew(s, grounds);
        WriteModel(models, grounds);
        WriteWalls(models, seams);
        WriteRegions();
        WriteObjects();
        WriteEmitters();
        _log($"  joined {string.Join(" and ", _target.Parts.Select(p => p.Name))}");
    }

    // ------------------------------------------------------------------------------------------------ places

    // A zone file has -Y of the server as x and X of the server as z, each a tenth.
    private static Vector3 Shift(ZonePart part) => new(-.1f * part.ShiftY, 0, .1f * part.ShiftX);
    private float Along(Vector3 at) => _zone.AlongX ? at.Z * 10f : at.X * -10f;
    private float SeamAt(int s) => (float.IsFinite(_zone.Parts[s].From) && _zone.Parts[s].From == _zone.Parts[s + 1].To ? _zone.Parts[s].From : _zone.Parts[s].To) * .1f;
    private bool Owns(int part, Vector3 at) => Along(at) is var along && along >= _zone.Parts[part].From && along < _zone.Parts[part].To;
    /// <summary>How far a place is inside a part's land, counted from one of its two ends.</summary>
    private float Inside(int part, bool from, Vector3 at) => from ? Along(at) * .1f - _zone.Parts[part].From * .1f : _zone.Parts[part].To * .1f - Along(at) * .1f;

    /// <summary>What of a triangle lies on a part's own land, as triangles.</summary>
    private void Cut(int part, Corner a, Corner b, Corner c, List<Corner> into)
    {
        var body = new List<Corner> { a, b, c };
        foreach (bool from in (bool[])[true, false])
        {
            if (!float.IsFinite(from ? _zone.Parts[part].From : _zone.Parts[part].To)) continue;
            for (int i = 0; i < body.Count; i++)
                if (Inside(part, from, body[i].At) is var off && off != 0 && MathF.Abs(off) <= OnSeam) body[i] = body[i] with { At = Onto(part, from, body[i].At) };
            var kept = new List<Corner>();
            bool any = false;
            for (int i = 0; i < body.Count; i++)
            {
                Corner p = body[i], q = body[(i + 1) % body.Count];
                float here = Inside(part, from, p.At), there = Inside(part, from, q.At);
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
                    kept.Add(new Corner { At = Onto(part, from, Vector3.Lerp(x.At, y.At, t)), Normal = normal.LengthSquared() > 1e-9f ? Vector3.Normalize(normal) : x.Normal, Uv = Vector2.Lerp(x.Uv, y.Uv, t) });
                }
            }
            if (!any || kept.Count < 3) return;
            body = kept;
        }
        for (int i = 1; i + 1 < body.Count; i++)
            if (body[0].At != body[i].At && body[i].At != body[i + 1].At && body[0].At != body[i + 1].At) into.AddRange([body[0], body[i], body[i + 1]]);
    }

    private Vector3 Onto(int part, bool from, Vector3 at)
    {
        float edge = (from ? _zone.Parts[part].From : _zone.Parts[part].To) * .1f;
        return _zone.AlongX ? at with { Z = edge } : at with { X = -edge };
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
            for (int t = 0; t + 2 < raw.Indices.Length; t += 3) Cut(part, At(raw.Indices[t]), At(raw.Indices[t + 1]), At(raw.Indices[t + 2]), surface.Corners);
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
        var sides = (Vector3[][])[Corners(grounds[s]), Corners(grounds[s + 1])];
        if (sides.Any(x => x.Length < 2)) throw new InvalidDataException("The parts of the joined zone do not touch.");
        var all = sides[0].ToList();
        foreach (var at in sides[1]) if (all.All(v => Vector3.Distance(v, at) > SameCorner)) all.Add(at);
        float apart = 0;
        foreach (int side in (int[])[0, 1])
        {
            var edges = Edges(grounds[s + side]);
            foreach (var at in sides[1 - side]) apart = MathF.Max(apart, edges.Min(e => Distance(at, e.A, e.B)));
        }
        foreach (var surface in grounds[s].Concat(grounds[s + 1])) surface.Corners = Stitch(s, surface.Corners, all);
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

    private bool IsOn(int seam, Vector3 at) => MathF.Abs((_zone.AlongX ? at.Z : -at.X) - SeamAt(seam)) < .0005f;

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
                if (!Owns(p, models[p].PlaceOf(n) + shift)) { left++; continue; }
                kept++;
                var node = Copy(models[p].NodeAt(n), c => Move(c, shift));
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
        for (int p = 0; p < models.Length; p++)
        {
            var shift = Shift(_zone.Parts[p]);
            var across = new Dictionary<(int, int, int), List<(Vector3 A, Vector3 B, Vector3 C, bool Mine)>>();
            foreach (int n in models[p].Nodes)
            {
                if (models[p].IsGround(n)) continue;
                var body = models[p].Read([n]).ToList();
                var corners = body.SelectMany(b => Enumerable.Range(0, b.Positions.Length / 3).Select(i => At(b.Positions, i * 3) + shift));
                bool mine = Owns(p, models[p].PlaceOf(n) + shift);
                if (corners.All(c => Owns(p, c) == mine)) continue;
                foreach (var b in body)
                    for (int t = 0; t + 2 < b.Indices.Length; t += 3)
                    {
                        Vector3 a = At(b.Positions, b.Indices[t] * 3) + shift, c = At(b.Positions, b.Indices[t + 1] * 3) + shift, d = At(b.Positions, b.Indices[t + 2] * 3) + shift;
                        var key = Box((a + c + d) / 3);
                        if (!across.TryGetValue(key, out var list)) across[key] = list = [];
                        list.Add((a, c, d, mine));
                    }
            }

            float[] walls = ObjReader.Load(_target.Parts[p].CollisionFull!, 1f, out int before);
            var cut = new List<Corner>();
            int whole = 0, written = 0;
            for (int t = 0; t + 8 < walls.Length; t += 9)
            {
                Vector3 a = At(walls, t) + shift, b = At(walls, t + 3) + shift, c = At(walls, t + 6) + shift;
                if (Known((a + b + c) / 3, a, b, c) is { } mine)
                {
                    whole++;
                    if (mine) Write(a, b, c);
                    continue;
                }
                cut.Clear();
                Cut(p, new Corner { At = a }, new Corner { At = b }, new Corner { At = c }, cut);
                var sewn = cut;
                for (int s = Math.Max(0, p - 1); s <= p && s < seams.Length; s++) if (sewn.Exists(v => IsOn(s, v.At))) sewn = Stitch(s, sewn, seams[s]);
                for (int i = 0; i < sewn.Count; i += 3) Write(sewn[i].At, sewn[i + 1].At, sewn[i + 2].At);
            }
            _log($"  {_target.Parts[p].Name}: {written:N0} of {before:N0} solid triangles, {whole:N0} belong to objects on the seam");

            void Write(Vector3 a, Vector3 b, Vector3 c)
            {
                written++;
                foreach (var v in (Vector3[])[a, b, c]) to.WriteLine(string.Create(CultureInfo.InvariantCulture, $"v {v.X:R} {v.Y:R} {v.Z:R}"));
                to.WriteLine("f -3 -2 -1");
            }

            bool? Known(Vector3 middle, Vector3 a, Vector3 b, Vector3 c)
            {
                var (x, y, z) = Box(middle);
                for (int i = x - 1; i <= x + 1; i++)
                    for (int j = y - 1; j <= y + 1; j++)
                        for (int k = z - 1; k <= z + 1; k++)
                            if (across.TryGetValue((i, j, k), out var list))
                                foreach (var o in list)
                                    if (Has(o, a) && Has(o, b) && Has(o, c)) return o.Mine;
                return null;
            }
        }

        static bool Has((Vector3 A, Vector3 B, Vector3 C, bool) o, Vector3 v) => Vector3.Distance(o.A, v) <= SameTriangle || Vector3.Distance(o.B, v) <= SameTriangle || Vector3.Distance(o.C, v) <= SameTriangle;
        static (int, int, int) Box(Vector3 v) => ((int)MathF.Floor(v.X * 10), (int)MathF.Floor(v.Y * 10), (int)MathF.Floor(v.Z * 10));
        static Vector3 At(float[] from, int i) => new(from[i], from[i + 1], from[i + 2]);
    }

    // ------------------------------------------------------------------------------------------------ waters and zone lines

    /// <summary>One tree out of all: its first planes are the seams, and behind them hang the trees of the parts.</summary>
    private void WriteRegions()
    {
        var trees = _target.Parts.Select(p => JsonNode.Parse(File.ReadAllBytes(p.RegionsFull!))!.AsObject()).ToArray();
        string turn = trees[0]["toScene"]!.ToJsonString();
        if (trees.Any(t => t["toScene"]!.ToJsonString() != turn)) throw new InvalidDataException("The parts of the joined zone are turned differently.");
        var nodes = new JsonArray();
        for (int s = 0; s + 1 < trees.Length; s++) nodes.Add(null);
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
                    copy["d"] = copy["d"]!.GetValue<double>() - n[0]!.GetValue<double>() * part.ShiftY - n[1]!.GetValue<double>() * part.ShiftX;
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
                    }
                }
                nodes.Add(copy);
            }
        }
        for (int s = 0; s + 1 < trees.Length; s++)
        {
            // In front is where the coordinate is larger.
            bool firstAbove = _zone.Parts[s].From == _zone.Parts[s + 1].To;
            int rest = s + 2 < trees.Length ? s + 1 : roots[s + 1];
            nodes[s] = new JsonObject
            {
                ["n"] = _zone.AlongX ? new JsonArray(0, 1, 0) : new JsonArray(1, 0, 0), ["d"] = -SeamAt(s) * 10.0,
                ["front"] = firstAbove ? roots[s] : rest, ["back"] = firstAbove ? rest : roots[s],
            };
        }
        trees[0]["zone"] = _zone.Code;
        trees[0]["nodes"] = nodes;
        File.WriteAllText(_target.RegionsFull!, trees[0].ToJsonString());
        _log($"  took out {inner} volumes of the zone lines between them");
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
                if (!Owns(p, new Vector3(-x, 0, z) * .1f)) continue;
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
                emitter["at"] = new JsonArray(place.X, place.Y, place.Z);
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

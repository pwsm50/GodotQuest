using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using LanternExtractor;
using LanternExtractor.EQ;
using LanternExtractor.Infrastructure.Logger;

// Extracts zones, creature models, held items and armor textures from an EverQuest installation. docs/reference/eq-extractor.md
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
string Option(string name, string fallback = null) { int i = Array.IndexOf(args, "--" + name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : fallback; }
if (Option("eq") is not { } eq || !File.Exists(Path.Combine(eq, "global_chr.s3d")))
{
    Console.WriteLine("Usage: EqExtractor --eq <EverQuest folder> [--into <name>] [--what zones|mobs|items|held|all|index|poses] [--only a,b] [--part 1/4] [--resume] [--assets <folder>]");
    return 1;
}
eq = Path.GetFullPath(eq).TrimEnd('\\', '/') + Path.DirectorySeparatorChar; // Lantern concatenates folder + name
var assets = Path.GetFullPath(Option("assets", Path.Combine(CampCheck.Shared.EqPlace.Home, CampCheck.Shared.EqPlace.Assets)));
var what = Option("what", "all");
var into = Option("into", what == "held" ? "held" : "world");
var only = Option("only")?.Split(',').ToHashSet(StringComparer.OrdinalIgnoreCase);
var part = Option("part", "1/1").Split('/').Select(int.Parse).ToArray();
var world = Path.Combine(assets, into);
var root = world + Path.DirectorySeparatorChar;
if (what == "poses")
{
    var quiet = new Settings("", new EmptyLogger());
    typeof(Settings).GetProperty("EverQuestDirectory").SetValue(quiet, eq);
    return Poses.Run(eq, world, only, Console.Out, new EmptyLogger(), quiet) > 0 ? 2 : 0;
}
Directory.CreateDirectory(world);

var manifestPath = Path.Combine(assets, "manifest.json");
var manifest = File.Exists(manifestPath) ? JsonNode.Parse(File.ReadAllText(manifestPath)).AsObject() : new JsonObject();
JsonObject Section(string name) => manifest[name] as JsonObject ?? new JsonObject();
// What another installation already gave stays as it is. Only what came from this folder is written again.
bool Foreign(JsonNode entry) => entry?["file"]?.GetValue<string>() is { } f && !f.StartsWith(into + "/", StringComparison.OrdinalIgnoreCase);
var takenZones = Section("zones").Where(z => Foreign(z.Value)).Select(z => z.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
var takenMobs = Section("mobs").Where(m => Foreign(m.Value)).Select(m => m.Value["code"]?.GetValue<string>() ?? m.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
takenMobs.UnionWith(Section("races").Select(r => r.Key));
var takenItems = (manifest["equipment"] as JsonArray ?? new()).Where(Foreign).Select(e => e["name"].GetValue<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);

var failed = new List<string>();
if (what != "index")
{
    string tag = part[1] > 1 ? "-" + part[0] : "";
    var log = new TextFileLogger(Path.Combine(world, $"extract-log-{what}{tag}.txt"));
    log.SetVerbosity(LogVerbosity.Warning);
    var s = new Settings("", log);
    void Set(string n, object v) => typeof(Settings).GetProperty(n).SetValue(s, v);
    Set("EverQuestDirectory", eq); Set("ModelExportFormat", ModelExportFormat.GlTF); Set("ExportZoneWithObjects", true);
    Set("ExportGltfVertexColors", true); Set("ExportGltfInGlbFormat", false); Set("ExportCharactersToSingleFolder", false);
    Set("LoggerVerbosity", 2); Set("ExportAllAnimationFrames", true);

    // Lantern looks for ClientData/animationsources.txt in the working directory.
    var work = Path.Combine(world, "_work" + tag);
    Directory.CreateDirectory(Path.Combine(work, "ClientData"));
    var sources = new List<string>();
    if (what is "mobs" or "all") sources = Scan.AnimationSources(Scan.Run(eq, new EmptyLogger(), s, TextWriter.Null));
    File.WriteAllText(Path.Combine(work, "ClientData", "animationsources.txt"), "# model,animation source (generated)\nzzz,zzz\n" + string.Join("\n", sources.Concat(Scan.Races)) + "\n");
    Directory.SetCurrentDirectory(work);

    bool Mine(string name, int index) => only != null ? only.Contains(name) && index % part[1] == part[0] - 1 : index % part[1] == part[0] - 1;
    // The first setup of a player's game shows how far this is, and may be closed halfway. With --resume it goes on where it stopped.
    bool resume = args.Contains("--resume");
    var jobs = new List<(string label, Action action)>();
    void Job(string label, Action action) => jobs.Add((label, action));
    void Try(string label, Action action)
    {
        var done = Path.Combine(world, "_done", label);
        if (resume && File.Exists(done)) { Console.WriteLine($"done {label}  before"); return; }
        var clock = Stopwatch.StartNew();
        try
        {
            action();
            if (resume) { Directory.CreateDirectory(Path.GetDirectoryName(done)); File.WriteAllText(done, ""); }
            Console.WriteLine($"done {label}  {clock.Elapsed.TotalSeconds:0.0}s");
        }
        catch (Exception e) { failed.Add($"{label}: {e.Message}"); Console.WriteLine($"{label} FAILED: {e}"); }
    }

    if (what is "zones" or "all")
        foreach (var ((_, zone, _), i) in Names.Zones.Where(z => !takenZones.Contains(z.shortName) && File.Exists(Path.Combine(eq, z.shortName + ".s3d"))).Select((z, i) => (z, i)))
        {
            if (!Mine(zone, i)) continue;
            Job("zone " + zone, () =>
            {
                var archive = Path.Combine(eq, zone + ".s3d");
                var folder = Path.Combine(world, zone, "Zone");
                var gltf = Path.Combine(folder, zone + ".gltf");
                foreach (var old in new[] { gltf, Path.Combine(folder, CampCheck.Shared.RestoredZones.Mark) }) if (File.Exists(old)) File.Delete(old);
                // Waving banners and the like stay still: the game does not play them, they made the Plane of Air 1 GB, and some break the glTF writer.
                ZoneSafe.SkipMorphs = true;
                try { ArchiveExtractor.Extract(archive, root, log, s); }
                finally { ZoneSafe.SkipMorphs = false; }
                if (!File.Exists(gltf)) throw new Exception("no zone glTF written");
                Collision.Build(eq, zone, gltf, Path.Combine(folder, zone + "_collision.obj"), log, s, false);
                Regions.Build(eq, zone, gltf, Path.Combine(folder, zone + "_regions.json"), log, s);
                CampCheck.Shared.RestoredZones.SetMark(gltf);
            });
        }

    // Classic models only: the Luclin ones (globalhum_chr and the like) are left out on purpose.
    var luclin = new Regex(@"^global[a-z]+_chr\d?$", RegexOptions.IgnoreCase);
    if (what is "mobs" or "all")
    {
        // Archives that share an output folder (kael_chr and kael_chr2) go together.
        foreach (var (group, i) in Directory.GetFiles(eq, "*_chr*.s3d").Where(f => !luclin.IsMatch(Path.GetFileNameWithoutExtension(f))).OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
            .GroupBy(f => ShortnameHelper.GetCorrectZoneShortname(Path.GetFileName(f).ToLowerInvariant().Split('_')[0])).Select((g, i) => (g, i)))
        {
            if (!Mine(group.Key, i)) continue;
            Job("mobs " + group.Key, () =>
            {
                LanternExtractor.EQ.Wld.Exporters.ActorGltfExporter.SkipModels = takenMobs;
                var wrong = new List<Exception>();
                foreach (var path in group)
                    try { ArchiveExtractor.Extract(path, root, log, s); }
                    catch (Exception e) { wrong.Add(new Exception(Path.GetFileName(path) + ": " + e.Message, e)); }
                KeepOwnTextures(Path.Combine(world, group.Key, "Characters"));
                if (wrong.Count > 0) throw new AggregateException(wrong);
            });
        }
    }

    // An archive's textures are all written first. Those of creatures that were skipped go again.
    void KeepOwnTextures(string folder)
    {
        if (!Directory.Exists(folder)) return;
        var models = Directory.GetFiles(folder, "*.gltf");
        if (models.Length == 0) { Directory.Delete(folder, true); return; }
        var codes = models.Select(m => Path.GetFileNameWithoutExtension(m).ToLowerInvariant()[..Math.Min(3, Path.GetFileNameWithoutExtension(m).Length)]).ToHashSet();
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var model in models)
        {
            using var d = JsonDocument.Parse(File.ReadAllBytes(model));
            if (d.RootElement.TryGetProperty("images", out var images))
                foreach (var image in images.EnumerateArray()) if (image.TryGetProperty("uri", out var uri)) used.Add(Path.GetFileName(Uri.UnescapeDataString(uri.GetString())));
        }
        foreach (var png in Directory.GetFiles(folder, "*.png", SearchOption.AllDirectories))
            if (Path.GetFileName(png) is var n && !used.Contains(n) && !codes.Any(c => n.StartsWith(c, StringComparison.OrdinalIgnoreCase))) File.Delete(png);
    }

    // Only the held items, for the "held" folder that the game prefers. The manifest already lists them.
    if (what is "items" or "held" or "all")
        foreach (var (path, i) in Directory.GetFiles(eq, "*.s3d").Where(f => Regex.IsMatch(Path.GetFileName(f), what == "held" ? @"^gequip\d*\.s3d$" : @"^(gequip\d*|global\d+_amr\d*)\.s3d$", RegexOptions.IgnoreCase)).OrderBy(f => f).Select((f, i) => (f, i)))
        {
            var name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if (!Mine(name, i)) continue;
            Job("items " + name, () =>
            {
                // Saving a texture fails now and then while something else, such as a virus scanner, has the file open.
                try { ArchiveExtractor.Extract(path, root, log, s); }
                catch (System.Runtime.InteropServices.ExternalException) { Thread.Sleep(1000); ArchiveExtractor.Extract(path, root, log, s); }
            });
        }

    Console.WriteLine($"plan {jobs.Count}");
    foreach (var (label, action) in jobs) Try(label, action);
    Directory.SetCurrentDirectory(assets);
    Directory.Delete(work, true);
}
foreach (var f in failed) Console.WriteLine("  " + f);
// Several parts can run side by side; one last run with --what index then writes the manifest.
if (part[1] > 1 || what == "held") return failed.Count > 0 ? 2 : 0;

// ---- manifest
string Rel(string p) => Path.GetRelativePath(assets, p).Replace('\\', '/');
static List<string> Anims(string gltf)
{
    using var d = JsonDocument.Parse(File.ReadAllBytes(gltf));
    return d.RootElement.TryGetProperty("animations", out var an) ? an.EnumerateArray().Select(x => x.TryGetProperty("name", out var n) ? n.GetString() : "").Where(n => n != "").Distinct().ToList() : new();
}
static JsonArray List(IEnumerable<string> items) => new(items.Select(x => (JsonNode)x).ToArray());

var zones = Section("zones").DeepClone().AsObject();
foreach (var key in zones.Where(z => !Foreign(z.Value)).Select(z => z.Key).ToList()) zones.Remove(key);
foreach (var (era, zone, name) in Names.Zones.Where(z => !takenZones.Contains(z.shortName)))
{
    var stem = Path.Combine(world, zone, "Zone", zone);
    if (!File.Exists(stem + ".gltf")) continue;
    zones[zone] = new JsonObject
    {
        ["name"] = name, ["era"] = era, ["file"] = Rel(stem + ".gltf"),
        ["collision"] = File.Exists(stem + "_collision.obj") ? Rel(stem + "_collision.obj") : null,
        ["regions"] = File.Exists(stem + "_regions.json") ? Rel(stem + "_regions.json") : null,
        ["source"] = eq.TrimEnd('\\', '/'),
    };
}

var mobs = Section("mobs").DeepClone().AsObject();
foreach (var key in mobs.Where(m => !Foreign(m.Value)).Select(m => m.Key).ToList()) mobs.Remove(key);
var variantName = new Regex(@"^(.+)_(\d\d)$");
// The same creature lies in the archives of many zones. The copy with the most animations is kept.
var best = Directory.GetDirectories(world).Select(d => Path.Combine(d, "Characters")).Where(Directory.Exists)
    .SelectMany(d => Directory.GetFiles(d, "*.gltf")).Where(f => !variantName.IsMatch(Path.GetFileNameWithoutExtension(f)))
    .Select(f => (file: f, code: Path.GetFileNameWithoutExtension(f).ToLowerInvariant())).Where(m => !takenMobs.Contains(m.code))
    .Select(m => (m.file, m.code, anims: Anims(m.file))).GroupBy(m => m.code).OrderBy(g => g.Key, StringComparer.Ordinal)
    .Select(g => g.OrderByDescending(m => m.anims.Count).ThenBy(m => m.file, StringComparer.Ordinal).First());
foreach (var (file, code, anims) in best)
    mobs[code] = new JsonObject
    {
        ["name"] = Names.Mob(code), ["code"] = code, ["archive"] = Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(file))), ["file"] = Rel(file),
        ["animations"] = List(anims),
        ["variants"] = List(Directory.GetFiles(Path.GetDirectoryName(file), code + "_*.gltf").Where(v => variantName.Match(Path.GetFileNameWithoutExtension(v)) is { Success: true } m && m.Groups[1].Value.Equals(code, StringComparison.OrdinalIgnoreCase)).OrderBy(v => v).Select(Rel)),
        ["source"] = eq.TrimEnd('\\', '/'),
    };

var items = new JsonArray((manifest["equipment"] as JsonArray ?? new()).Where(Foreign).Select(e => e.DeepClone()).ToArray());
if (Directory.Exists(Path.Combine(world, "gequip")))
    foreach (var file in Directory.GetFiles(Path.Combine(world, "gequip"), "*.gltf", SearchOption.AllDirectories).OrderBy(f => f))
        if (Path.GetFileNameWithoutExtension(file).ToLowerInvariant() is var code && !takenItems.Contains(code))
            items.Add(new JsonObject { ["name"] = code, ["file"] = Rel(file), ["archive"] = "gequip", ["animations"] = List(Anims(file)), ["source"] = eq.TrimEnd('\\', '/') });

int oldZones = Section("zones").Count, oldMobs = Section("mobs").Count, oldItems = (manifest["equipment"] as JsonArray)?.Count ?? 0;
// The main installation. The icons, sounds and music come from it.
if (into == "world" && manifest["source"] == null) manifest["source"] = eq.TrimEnd('\\', '/');
manifest["zones"] = zones; manifest["mobs"] = mobs; manifest["equipment"] = items;
var json = new JsonSerializerOptions { WriteIndented = true };
if (File.Exists(manifestPath) && !File.Exists(manifestPath + $".before-{into}.bak")) File.Copy(manifestPath, manifestPath + $".before-{into}.bak");
// The game may be reading the manifest right now, so it is replaced in one step.
File.WriteAllText(manifestPath + ".new", manifest.ToJsonString(json));
File.Move(manifestPath + ".new", manifestPath, true);
if (Directory.Exists(Path.Combine(world, "_done"))) Directory.Delete(Path.Combine(world, "_done"), true);
Console.WriteLine($"manifest: zones {oldZones} -> {zones.Count}, creatures {oldMobs} -> {mobs.Count}, held items {oldItems} -> {items.Count}");
return failed.Count > 0 ? 2 : 0;

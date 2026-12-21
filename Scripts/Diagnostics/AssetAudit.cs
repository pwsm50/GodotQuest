using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CampCheck.Shared;

namespace CampCheck.Diagnostics;

/// <summary>
/// Runtime audit of the local EverQuest asset folder (%APPDATA%\CampCheck\eq-assets). It reads only from
/// disk, never copies EQ files into the repository, and writes a plain-text report to
/// &lt;cacheRoot&gt;/asset-audit.txt with counts and every glTF/texture/buffer URI that could not be resolved.
/// </summary>
public static class AssetAudit
{
    /// <summary>Classic playable race model codes: 14 races x male/female.</summary>
    public static readonly string[] PlayableRaceCodes =
    {
        "hum", "huf", "bam", "baf", "erm", "erf", "elm", "elf", "him", "hif", "dam", "daf",
        "ham", "haf", "dwm", "dwf", "trm", "trf", "ogm", "ogf", "hom", "hof", "gnm", "gnf",
        "ikm", "ikf", "kem", "kef",
    };

    public static readonly string[] SpellFiles =
    {
        "spellsnew.eff", "spellsnew.edd", "spells_us.txt", "spells.eff", "spdat.eff",
    };

    private static readonly Regex FacePattern = new(@"^([a-z]{3})he00(\d)(\d)(.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public sealed class Result
    {
        public int ExitCode { get; init; }
        public string ReportPath { get; init; } = "";
        public string Summary { get; init; } = "";
    }

    private sealed class Counters
    {
        public int GltfChecked, GltfMissing, UrisChecked, UrisMissing, TexturesVerified;
        public readonly List<string> Missing = new();
        public readonly HashSet<string> MissingSeen = new(StringComparer.OrdinalIgnoreCase);
        public void AddMissing(string line)
        {
            if (MissingSeen.Add(line)) Missing.Add(line);
        }
    }

    public static Result Run(string? assetsOverride, string? cacheOverride, Action<string> log)
    {
        string assetsRoot = EqAssetsIndex.ResolveAssetsRoot(assetsOverride);
        string cacheRoot = EqAssetsIndex.ResolveCacheRoot(cacheOverride);
        string reportPath = Path.Combine(cacheRoot, "asset-audit.txt");
        var report = new StringBuilder();
        var counts = new Counters();

        report.AppendLine("Camp Check - EverQuest asset audit");
        report.AppendLine($"Time (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine($"Assets root: {assetsRoot}");
        report.AppendLine($"Cache root:  {cacheRoot}");
        report.AppendLine("Assets are read at runtime from the local EQ folder; nothing is copied into the repo.");
        report.AppendLine();

        if (!Directory.Exists(assetsRoot))
        {
            report.AppendLine("RESULT: asset folder does NOT exist. Set CAMPCHECK_EQ_ASSETS or pass --assets <dir>.");
            return Finish(report, reportPath, log, 2);
        }
        string manifestPath = Path.Combine(assetsRoot, "manifest.json");
        if (!File.Exists(manifestPath))
        {
            report.AppendLine("RESULT: manifest.json NOT found in the asset folder.");
            return Finish(report, reportPath, log, 2);
        }
        string worldManifest = Path.Combine(assetsRoot, "world", "world-manifest.json");
        report.AppendLine($"manifest.json: found");
        report.AppendLine($"world/world-manifest.json: {(File.Exists(worldManifest) ? "found" : "missing")}");
        report.AppendLine($"inventory.txt: {(File.Exists(Path.Combine(assetsRoot, "inventory.txt")) ? "found" : "missing")}, extract-log.txt: {(File.Exists(Path.Combine(assetsRoot, "extract-log.txt")) ? "found" : "missing")}");
        report.AppendLine();

        EqAssetsIndex index;
        try
        {
            index = EqAssetsIndex.Load(assetsRoot);
        }
        catch (Exception ex)
        {
            report.AppendLine($"RESULT: manifest.json could not be parsed: {ex.Message}");
            return Finish(report, reportPath, log, 2);
        }

        // ---------- Counts ----------
        var raceFiles = index.Races.Values.Select(r => r.FileFull).Where(f => !string.IsNullOrWhiteSpace(f)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var mobFiles = index.Mobs.Values.Where(m => m.SourceKind == "mob").Select(m => (m.Code, m.FileFull, m.Textures)).Where(t => !string.IsNullOrWhiteSpace(t.FileFull)).GroupBy(t => t.FileFull, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();
        var equipFiles = index.Equipment.Values.Where(e => !string.IsNullOrWhiteSpace(e.FileFull)).GroupBy(e => e.FileFull, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();

        report.AppendLine("== COUNTS ==");
        report.AppendLine($"races:     manifest race entries={index.Races.Count}, distinct glTF files={raceFiles.Count} (expected 28 playable models = 14 races x male/female)");
        report.AppendLine($"mobs:      manifest mob entries={mobFiles.Count}, distinct glTF files={mobFiles.Count} (expected about 492 NPC models)");
        report.AppendLine($"zones:     manifest zone entries={index.Zones.Count}, with collision={(index.Zones.Values.Count(z => !string.IsNullOrWhiteSpace(z.CollisionFull)))}");
        report.AppendLine($"equipment: manifest equipment entries={equipFiles.Count} (weapons, shields, held items)");
        int spellFound = 0;
        foreach (string sf in SpellFiles)
            if (File.Exists(Path.Combine(assetsRoot, "spells", sf))) spellFound++;
        string spellTexDir = Path.Combine(assetsRoot, "spells", "textures");
        int looseSpellTextures = Directory.Exists(spellTexDir) ? Directory.GetFiles(spellTexDir, "*.png", SearchOption.TopDirectoryOnly).Length : 0;
        report.AppendLine($"spells:    spell data files found {spellFound}/{SpellFiles.Length}, loose spell textures (spells/textures/*.png)={looseSpellTextures}");
        report.AppendLine();

        // ---------- Playable races (male/female glTF, textures, faces) ----------
        report.AppendLine("== PLAYABLE RACES ==");
        int raceOk = 0;
        foreach (string code in PlayableRaceCodes)
        {
            if (!index.Races.TryGetValue(code, out EqMobRef? raceRef) || string.IsNullOrWhiteSpace(raceRef.FileFull))
            {
                report.AppendLine($"  {code}: MISSING from manifest.races");
                counts.AddMissing($"race model '{code}': not listed in manifest.races");
                continue;
            }
            string modelDir = Path.GetDirectoryName(raceRef.FileFull) ?? assetsRoot;
            var textureIndex = EqAssetPaths.BuildTextureIndex(assetsRoot, modelDir, raceRef.Textures);
            int missingBefore = counts.UrisMissing;
            AuditGltf(raceRef.FileFull, "race " + code, assetsRoot, modelDir, textureIndex, counts, report);
            int missingTextures = AuditManifestTextures(raceRef.Textures, "race " + code, assetsRoot, modelDir, counts);
            int faces = CountFaces(code, textureIndex);
            bool ok = File.Exists(raceRef.FileFull) && counts.UrisMissing == missingBefore;
            if (ok) raceOk++;
            report.AppendLine($"  {code}: gltf={(File.Exists(raceRef.FileFull) ? "found" : "MISSING")}, manifest textures={raceRef.Textures.Count} (unresolved {missingTextures}), resolved texture names={textureIndex.Count}, faces found={faces}/10");
        }
        report.AppendLine();

        // ---------- All other race glTF files ----------
        report.AppendLine("== RACE MODELS (all manifest.races glTF) ==");
        AuditGroup(raceFiles, index.Races.Values.GroupBy(r => r.FileFull).ToDictionary(g => g.Key, g => g.First().Textures, StringComparer.OrdinalIgnoreCase), "race", assetsRoot, counts, report);

        // ---------- Mobs ----------
        report.AppendLine("== MOBS ==");
        AuditGroup(mobFiles.Select(m => m.FileFull).ToList(), mobFiles.ToDictionary(m => m.FileFull, m => m.Textures, StringComparer.OrdinalIgnoreCase), "mob", assetsRoot, counts, report);

        // ---------- Equipment ----------
        report.AppendLine("== EQUIPMENT ==");
        AuditGroup(equipFiles.Select(e => e.FileFull).ToList(), equipFiles.ToDictionary(e => e.FileFull, e => new List<string>(), StringComparer.OrdinalIgnoreCase), "equipment", assetsRoot, counts, report);
        report.AppendLine();

        // ---------- Zones ----------
        report.AppendLine("== ZONES ==");
        foreach (EqZoneRef zone in index.Zones.Values.OrderBy(z => z.Code, StringComparer.OrdinalIgnoreCase))
        {
            string code = EqAssetsIndex.CleanKey(zone.Code);
            bool gltf = !string.IsNullOrWhiteSpace(zone.FileFull) && File.Exists(zone.FileFull);
            bool col = !string.IsNullOrWhiteSpace(zone.CollisionFull) && File.Exists(zone.CollisionFull);
            bool reg = !string.IsNullOrWhiteSpace(zone.RegionsFull) && File.Exists(zone.RegionsFull);
            report.AppendLine($"  {code}: gltf={(gltf ? "found" : "MISSING")}, collision={(col ? "found" : "missing")}, regions={(reg ? "found" : "missing")}");
            if (!gltf)
            {
                counts.GltfMissing++;
                counts.AddMissing($"zone '{code}': glTF file not found ({zone.FileFull})");
                continue;
            }
            counts.GltfChecked++;
            string modelDir = Path.GetDirectoryName(zone.FileFull) ?? assetsRoot;
            var textureIndex = EqAssetPaths.BuildTextureIndex(assetsRoot, modelDir, null);
            AuditGltf(zone.FileFull, "zone " + code, assetsRoot, modelDir, textureIndex, counts, report);
        }
        report.AppendLine();

        // ---------- Spell files and spell textures ----------
        report.AppendLine("== SPELLS ==");
        foreach (string sf in SpellFiles)
        {
            bool found = File.Exists(Path.Combine(assetsRoot, "spells", sf));
            report.AppendLine($"  spells/{sf}: {(found ? "found" : "MISSING")}");
            if (!found) counts.AddMissing($"spell file 'spells/{sf}': not found");
        }
        report.AppendLine($"  spells/textures/*.png: {looseSpellTextures} files");
        int manifestSpellTextures = 0, manifestSpellMissing = 0;
        try
        {
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
            if (doc.RootElement.TryGetProperty("spellTextures", out JsonElement st))
            {
                List<string> names = EqAssetPaths.ParseTextureList(doc.RootElement, "spellTextures");
                foreach (string name in names)
                {
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    manifestSpellTextures++;
                    string? resolved = EqAssetPaths.ResolveManifestTexture(assetsRoot, null, name);
                    if (resolved == null)
                    {
                        manifestSpellMissing++;
                        counts.AddMissing($"spell texture '{name}': not resolved under lantern/");
                        if (manifestSpellMissing <= 40) report.AppendLine($"    unresolved spellTexture: {name}");
                    }
                }
            }
        }
        catch
        {
            // manifest already loaded above; ignore spellTextures parse issues
        }
        report.AppendLine($"  manifest spellTextures: {manifestSpellTextures} listed, {manifestSpellMissing} unresolved");
        report.AppendLine();

        // ---------- Summary ----------
        report.AppendLine("== SUMMARY ==");
        report.AppendLine($"playable race models complete: {raceOk}/{PlayableRaceCodes.Length}");
        report.AppendLine($"glTF files checked: {counts.GltfChecked}, missing glTF files: {counts.GltfMissing}");
        report.AppendLine($"glTF/buffer/texture URIs checked: {counts.UrisChecked}, unresolved: {counts.UrisMissing} (unique missing entries: {counts.Missing.Count})");
        report.AppendLine($"spell data files: {spellFound}/{SpellFiles.Length}");
        report.AppendLine();
        report.AppendLine($"== UNRESOLVED glTF / TEXTURE URIs ({counts.Missing.Count}) ==");
        if (counts.Missing.Count == 0) report.AppendLine("  (none)");
        foreach (string line in counts.Missing) report.AppendLine("  " + line);

        string summary =
            $"asset audit: races {raceOk}/{PlayableRaceCodes.Length} complete, mobs={mobFiles.Count}, zones={index.Zones.Count}, equipment={equipFiles.Count}, " +
            $"spell files={spellFound}/{SpellFiles.Length}, glTF checked={counts.GltfChecked} (missing {counts.GltfMissing}), " +
            $"URIs checked={counts.UrisChecked}, unresolved={counts.UrisMissing} ({counts.Missing.Count} unique)";
        return Finish(report, reportPath, log, 0, summary);
    }

    private static Result Finish(StringBuilder report, string reportPath, Action<string> log, int exitCode, string? summary = null)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
            File.WriteAllText(reportPath, report.ToString());
        }
        catch (Exception ex)
        {
            log($"asset audit: could not write {reportPath}: {ex.Message}");
            return new Result { ExitCode = 2, ReportPath = reportPath, Summary = summary ?? "asset audit failed to write report" };
        }
        log(string.IsNullOrEmpty(summary) ? report.ToString().TrimEnd() : summary);
        log($"asset audit report: {reportPath}");
        return new Result { ExitCode = exitCode, ReportPath = reportPath, Summary = summary ?? "" };
    }

    private static void AuditGroup(List<string> files, Dictionary<string, List<string>> texturesByFile, string kind, string assetsRoot, Counters counts, StringBuilder report)
    {
        int found = 0, missing = 0;
        foreach (string file in files)
        {
            if (!File.Exists(file))
            {
                missing++;
                counts.GltfMissing++;
                counts.AddMissing($"{kind} glTF not found: {file}");
                continue;
            }
            found++;
            counts.GltfChecked++;
            string modelDir = Path.GetDirectoryName(file) ?? assetsRoot;
            texturesByFile.TryGetValue(file, out List<string>? textures);
            var textureIndex = EqAssetPaths.BuildTextureIndex(assetsRoot, modelDir, textures);
            int urisBefore = counts.UrisMissing;
            AuditGltf(file, $"{kind} {Path.GetFileName(file)}", assetsRoot, modelDir, textureIndex, counts, report);
            AuditManifestTextures(textures, $"{kind} {Path.GetFileName(file)}", assetsRoot, modelDir, counts);
        }
        report.AppendLine($"{kind} glTF files: {found + missing} listed, {found} found, {missing} missing, {counts.UrisMissing} unresolved URIs so far");
    }

    private static int AuditManifestTextures(List<string>? textures, string label, string assetsRoot, string modelDir, Counters counts)
    {
        if (textures == null || textures.Count == 0) return 0;
        int unresolved = 0;
        foreach (string name in textures)
        {
            if (string.IsNullOrWhiteSpace(name)) continue;
            counts.UrisChecked++;
            if (EqAssetPaths.ResolveManifestTexture(assetsRoot, modelDir, name) != null) counts.TexturesVerified++;
            else
            {
                unresolved++;
                counts.UrisMissing++;
                counts.AddMissing($"{label}: manifest texture '{name}' not resolved");
            }
        }
        return unresolved;
    }

    private static void AuditGltf(string gltfPath, string label, string assetsRoot, string modelDir,
        IReadOnlyDictionary<string, string> textureIndex, Counters counts, StringBuilder report)
    {
        try
        {
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(gltfPath));
            JsonElement root = doc.RootElement;
            if (root.TryGetProperty("buffers", out JsonElement buffers) && buffers.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement b in buffers.EnumerateArray())
                {
                    if (!b.TryGetProperty("uri", out JsonElement u) || u.ValueKind != JsonValueKind.String) continue;
                    string uri = u.GetString() ?? "";
                    if (uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase) || uri.Length == 0) continue;
                    counts.UrisChecked++;
                    if (EqAssetPaths.ResolveBuffer(modelDir, uri) != null) continue;
                    counts.UrisMissing++;
                    counts.AddMissing($"{label}: buffer URI '{uri}' not found ({Path.GetFileName(gltfPath)})");
                }
            }
            if (root.TryGetProperty("images", out JsonElement images) && images.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement im in images.EnumerateArray())
                {
                    if (!im.TryGetProperty("uri", out JsonElement u) || u.ValueKind != JsonValueKind.String) continue;
                    string uri = u.GetString() ?? "";
                    if (uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase) || uri.Length == 0) continue;
                    counts.UrisChecked++;
                    if (EqAssetPaths.ResolveTexture(modelDir, uri, textureIndex) != null)
                    {
                        counts.TexturesVerified++;
                        continue;
                    }
                    counts.UrisMissing++;
                    counts.AddMissing($"{label}: texture URI '{uri}' not resolved ({Path.GetFileName(gltfPath)})");
                }
            }
        }
        catch (Exception ex)
        {
            counts.UrisMissing++;
            counts.AddMissing($"{label}: glTF could not be parsed ({Path.GetFileName(gltfPath)}): {ex.Message}");
        }
    }

    private static int CountFaces(string raceCode, IReadOnlyDictionary<string, string> textureIndex)
    {
        int faces = 0;
        for (int face = 0; face < 10; face++)
        {
            bool found = false;
            foreach (string key in textureIndex.Keys)
            {
                Match m = FacePattern.Match(key);
                if (!m.Success) continue;
                if (!string.Equals(m.Groups[1].Value, raceCode, StringComparison.OrdinalIgnoreCase)) continue;
                if (m.Groups[2].Value != face.ToString()) continue;
                found = true;
                break;
            }
            if (found) faces++;
        }
        return faces;
    }
}

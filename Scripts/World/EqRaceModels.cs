using System.Text.Json;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Resolved playable-race model for one gender code (elm, elf, hum, huf, gnm, gnf, ...).</summary>
public sealed class EqRaceModelInfo
{
    public string Code { get; init; } = "";
    public string ModelPath { get; init; } = "";
    public string Source { get; init; } = "";
    public List<string> Textures { get; init; } = new();
}

/// <summary>
/// Finds the EQ extractor glTF for a 3-letter race code (gender-specific). Looks in manifest.races first
/// (exact code, then entry key with archive suffix, then a model file whose base name matches the code),
/// then falls back to the known archive folders (lantern/&lt;archive&gt;/Characters, world/&lt;archive&gt;/Characters).
/// </summary>
public static class EqRaceModels
{
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, EqAssetsIndex?> IndexByRoot = new(StringComparer.OrdinalIgnoreCase);
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string?> PathCache = new(StringComparer.OrdinalIgnoreCase);

    public static EqRaceModelInfo? Resolve(string assetsRoot, string code, Action<string>? log = null)
    {
        code = (code ?? "").Trim().ToLowerInvariant();
        if (code.Length == 0 || string.IsNullOrWhiteSpace(assetsRoot) || !Directory.Exists(assetsRoot)) return null;
        assetsRoot = Path.GetFullPath(assetsRoot);
        string cacheKey = assetsRoot + "|" + code;
        if (PathCache.TryGetValue(cacheKey, out string? cachedPath))
        {
            if (cachedPath == null) return null;
            if (File.Exists(cachedPath)) return new EqRaceModelInfo { Code = code, ModelPath = cachedPath, Source = "cache" };
        }

        EqRaceModelInfo? found = FromIndex(assetsRoot, code) ?? FromManifest(assetsRoot, code) ?? FromFolders(assetsRoot, code);
        PathCache[cacheKey] = found?.ModelPath;
        if (found == null)
        {
            string extra = assetsRoot.Length > 0 ? " Checked manifest.races and lantern/*/Characters, world/*/Characters." : "";
            log?.Invoke($"race model '{code}' not found in local EQ assets ({assetsRoot}).{extra}");
            return null;
        }
        // Make sure the manifest texture list is attached for the loader/audit even when resolved from folders.
        return found;
    }

    private static EqAssetsIndex? LoadIndex(string assetsRoot)
    {
        if (IndexByRoot.TryGetValue(assetsRoot, out EqAssetsIndex? cached)) return cached;
        EqAssetsIndex? index = null;
        try { index = EqAssetsIndex.Load(assetsRoot); }
        catch (Exception ex) { GD.PushWarning($"EverQuest assets: manifest read failed ({ex.Message})."); }
        IndexByRoot[assetsRoot] = index;
        return index;
    }

    private static EqRaceModelInfo? FromIndex(string assetsRoot, string code)
    {
        EqAssetsIndex? index = LoadIndex(assetsRoot);
        if (index == null) return null;
        if (index.Races.TryGetValue(code, out EqMobRef? race) && File.Exists(race.FileFull))
            return new EqRaceModelInfo { Code = code, ModelPath = race.FileFull, Source = "manifest.races", Textures = race.Textures };
        return null;
    }

    private static EqRaceModelInfo? FromManifest(string assetsRoot, string code)
    {
        string manifestPath = Path.Combine(assetsRoot, "manifest.json");
        if (!File.Exists(manifestPath)) return null;
        try
        {
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("races", out JsonElement races) || races.ValueKind != JsonValueKind.Object)
                return null;

            JsonElement entry = default;
            List<string> models = new();
            bool matched = false;
            foreach (JsonProperty prop in races.EnumerateObject())
            {
                if (prop.Value.ValueKind != JsonValueKind.Object) continue;
                string key = EqAssetsIndex.CleanKey(prop.Name);
                string baseKey = key.Contains('.') ? key[..key.IndexOf('.')] : key;
                var entryModels = new List<string>();
                if (prop.Value.TryGetProperty("models", out JsonElement arr) && arr.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement m in arr.EnumerateArray())
                    {
                        string? file = m.ValueKind == JsonValueKind.String ? m.GetString() : (m.ValueKind == JsonValueKind.Object && m.TryGetProperty("file", out JsonElement f) && f.ValueKind == JsonValueKind.String ? f.GetString() : null);
                        if (!string.IsNullOrWhiteSpace(file)) entryModels.Add(file);
                    }
                }
                bool keyMatches = key == code || baseKey == code;
                bool fileMatches = entryModels.Exists(f => BaseName(f) == code);
                if (keyMatches || fileMatches)
                {
                    matched = true;
                    entry = prop.Value;
                    models = entryModels;
                    if (fileMatches)
                    {
                        string? exact = entryModels.Find(f => BaseName(f) == code);
                        if (exact != null) { models.Remove(exact); models.Insert(0, exact); }
                    }
                    break;
                }
            }
            if (!matched || models.Count == 0) return null;
            foreach (string file in models)
            {
                string full = Path.IsPathRooted(file) ? file : Path.GetFullPath(Path.Combine(assetsRoot, file.Replace('\\', '/').Replace('/', Path.DirectorySeparatorChar)));
                if (!File.Exists(full)) continue;
                return new EqRaceModelInfo
                {
                    Code = code,
                    ModelPath = full,
                    Source = "manifest.json",
                    Textures = EqAssetPaths.ParseTextureList(entry),
                };
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning($"EverQuest assets: manifest race lookup failed ({ex.Message}).");
        }
        return null;
    }

    private static string BaseName(string file)
        => Path.GetFileNameWithoutExtension(file.Replace('\\', '/')).ToLowerInvariant();

    private static EqRaceModelInfo? FromFolders(string assetsRoot, string code)
    {
        var roots = new List<string> { assetsRoot };
        foreach (string group in new[] { "lantern", "world" })
        {
            string groupDir = Path.Combine(assetsRoot, group);
            if (!Directory.Exists(groupDir)) continue;
            try
            {
                foreach (string dir in Directory.EnumerateDirectories(groupDir)) roots.Add(dir);
            }
            catch
            {
                // ignore unreadable folder
            }
        }
        foreach (string root in roots)
        {
            foreach (string relative in new[] { Path.Combine("Characters", code + ".gltf"), code + ".gltf" })
            {
                string candidate = Path.Combine(root, relative);
                if (!File.Exists(candidate)) continue;
                string? found = EqAssetPaths.FindCaseInsensitive(Path.GetDirectoryName(candidate) ?? root, Path.GetFileName(candidate));
                if (found != null)
                    return new EqRaceModelInfo { Code = code, ModelPath = found, Source = "archive folder" };
            }
            string characters = Path.Combine(root, "Characters");
            if (Directory.Exists(characters))
            {
                string? found = EqAssetPaths.FindCaseInsensitive(characters, code + ".gltf");
                if (found != null)
                    return new EqRaceModelInfo { Code = code, ModelPath = found, Source = "archive folder" };
            }
        }
        return null;
    }

    /// <summary>Returns the model codes for every classic playable race (male and female) used by the audit.</summary>
    public static IEnumerable<(string Race, string Male, string Female)> PlayableRaceCodes()
    {
        yield return ("Human", "hum", "huf");
        yield return ("Barbarian", "bam", "baf");
        yield return ("Erudite", "erm", "erf");
        yield return ("Wood Elf", "elm", "elf");
        yield return ("High Elf", "him", "hif");
        yield return ("Dark Elf", "dam", "daf");
        yield return ("Half Elf", "ham", "haf");
        yield return ("Dwarf", "dwm", "dwf");
        yield return ("Troll", "trm", "trf");
        yield return ("Ogre", "ogm", "ogf");
        yield return ("Halfling", "hom", "hof");
        yield return ("Gnome", "gnm", "gnf");
        yield return ("Iksar", "ikm", "ikf");
        yield return ("Vah Shir", "kem", "kef");
    }
}

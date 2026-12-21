using System.Text.Json;

namespace CampCheck.Shared;

public sealed class EqZoneRef
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Era { get; set; } = "classic";
    public string FileFull { get; set; } = "";
    public string? CollisionFull { get; set; }
    public string? RegionsFull { get; set; }
}

public sealed class EqMobRef
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string FileFull { get; set; } = "";
    public string SourceKind { get; set; } = "mob";
}

public sealed class EqRaceModel
{
    public string FileFull { get; set; } = "";
    public string Archive { get; set; } = "";
}

/// <summary>Reads the local EQ asset index written by the Camp Check extractor. No EQ data is stored in git.</summary>
public sealed class EqAssetsIndex
{
    public string Root { get; private set; } = "";
    public SortedDictionary<string, EqZoneRef> Zones { get; } = new(StringComparer.OrdinalIgnoreCase);
    public SortedDictionary<string, EqMobRef> Mobs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EqMobRef> Races { get; } = new(StringComparer.OrdinalIgnoreCase);

    public static string ResolveAssetsRoot(string? overridePath = null)
    {
        if (!string.IsNullOrWhiteSpace(overridePath)) return Path.GetFullPath(overridePath);
        string? env = Environment.GetEnvironmentVariable("CAMPCHECK_EQ_ASSETS");
        if (!string.IsNullOrWhiteSpace(env)) return Path.GetFullPath(env);
        if (OperatingSystem.IsWindows())
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "CampCheck", "eq-assets");
        }
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".campcheck", "eq-assets");
    }

    public static string ResolveCacheRoot(string? overridePath = null)
    {
        if (!string.IsNullOrWhiteSpace(overridePath)) return Path.GetFullPath(overridePath);
        string? env = Environment.GetEnvironmentVariable("CAMPCHECK_GODOT_CACHE");
        if (!string.IsNullOrWhiteSpace(env)) return Path.GetFullPath(env);
        if (OperatingSystem.IsWindows())
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "CampCheck", "godot-cache");
        }
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".campcheck", "godot-cache");
    }

    public static EqAssetsIndex Load(string assetsRoot)
    {
        assetsRoot = Path.GetFullPath(assetsRoot);
        string manifestPath = Path.Combine(assetsRoot, "manifest.json");
        if (!File.Exists(manifestPath))
            throw new FileNotFoundException($"EQ asset manifest not found: {manifestPath}");

        var index = new EqAssetsIndex { Root = assetsRoot };
        using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
        JsonElement root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"Manifest is not a JSON object: {manifestPath}");

        JsonElement? world = null;
        bool hasZones = root.TryGetProperty("zones", out _);
        bool hasMobs = root.TryGetProperty("mobs", out _);
        if ((!hasZones || !hasMobs))
        {
            string worldPath = Path.Combine(assetsRoot, "world", "world-manifest.json");
            if (File.Exists(worldPath))
            {
                using var worldDoc = JsonDocument.Parse(File.ReadAllText(worldPath));
                if (worldDoc.RootElement.ValueKind == JsonValueKind.Object)
                    world = worldDoc.RootElement.Clone();
            }
        }

        if (root.TryGetProperty("races", out var races) && races.ValueKind == JsonValueKind.Object)
        {
            foreach (var race in races.EnumerateObject())
            {
                string code = CleanKey(race.Name);
                if (race.Value.ValueKind != JsonValueKind.Object) continue;
                string name = GetString(race.Value, "name") ?? code;
                string modelFile = "";
                if (race.Value.TryGetProperty("models", out var models) && models.ValueKind == JsonValueKind.Array)
                {
                    foreach (var model in models.EnumerateArray())
                    {
                        string? file = GetString(model, "file");
                        if (string.IsNullOrWhiteSpace(file)) continue;
                        string baseName = Path.GetFileNameWithoutExtension(file.Replace('\\', '/')).ToLowerInvariant();
                        if (baseName == code || baseName.EndsWith("_" + code, StringComparison.Ordinal))
                        {
                            modelFile = file;
                            break;
                        }
                        if (modelFile.Length == 0) modelFile = file;
                    }
                }
                if (modelFile.Length == 0) continue;
                index.Races[code] = new EqMobRef
                {
                    Code = code,
                    Name = name,
                    FileFull = ResolveRelative(assetsRoot, modelFile),
                    SourceKind = "race",
                };
            }
        }

        if (!hasZones && world.HasValue) hasZones = world.Value.TryGetProperty("zones", out _);
        if (!hasMobs && world.HasValue) hasMobs = world.Value.TryGetProperty("mobs", out _);

        JsonElement zonesElement = default;
        if (hasZones && !root.TryGetProperty("zones", out zonesElement) && world.HasValue)
            zonesElement = world.Value.GetProperty("zones");
        if (hasZones && zonesElement.ValueKind == JsonValueKind.Object)
        {
            foreach (var zone in zonesElement.EnumerateObject())
            {
                if (zone.Value.ValueKind != JsonValueKind.Object) continue;
                string code = CleanKey(zone.Name);
                string? file = GetString(zone.Value, "file");
                if (string.IsNullOrWhiteSpace(file)) continue;
                string? collision = GetString(zone.Value, "collision");
                string? regions = GetString(zone.Value, "regions");
                string fileFull = ResolveRelative(assetsRoot, file);
                if (regions == null)
                {
                    string guess = Path.Combine(Path.GetDirectoryName(fileFull) ?? assetsRoot, code + "_regions.json");
                    if (File.Exists(guess)) regions = guess;
                }
                index.Zones[code] = new EqZoneRef
                {
                    Code = code,
                    Name = GetString(zone.Value, "name") ?? code,
                    Era = GetString(zone.Value, "era") ?? "classic",
                    FileFull = fileFull,
                    CollisionFull = string.IsNullOrWhiteSpace(collision) ? null : ResolveRelative(assetsRoot, collision),
                    RegionsFull = string.IsNullOrWhiteSpace(regions) ? null : ResolveRelative(assetsRoot, regions),
                };
            }
        }

        JsonElement mobsElement = default;
        if (hasMobs && !root.TryGetProperty("mobs", out mobsElement) && world.HasValue)
            mobsElement = world.Value.GetProperty("mobs");
        if (hasMobs && mobsElement.ValueKind == JsonValueKind.Object)
        {
            foreach (var mob in mobsElement.EnumerateObject())
            {
                if (mob.Value.ValueKind != JsonValueKind.Object) continue;
                string code = CleanKey(mob.Name);
                string? file = GetString(mob.Value, "file");
                if (string.IsNullOrWhiteSpace(file)) continue;
                index.Mobs[code] = new EqMobRef
                {
                    Code = code,
                    Name = GetString(mob.Value, "name") ?? code,
                    FileFull = ResolveRelative(assetsRoot, file),
                    SourceKind = "mob",
                };
            }
        }

        return index;
    }

    public static string CleanKey(string key)
    {
        key = key.Trim().ToLowerInvariant().Replace('@', '.');
        Span<char> buffer = stackalloc char[key.Length];
        for (int i = 0; i < key.Length; i++)
        {
            char c = key[i];
            buffer[i] = (c is >= 'a' and <= 'z') || (c is >= '0' and <= '9') || c == '.' || c == '_' || c == '-' ? c : '_';
        }
        return new string(buffer);
    }

    private static string? GetString(JsonElement obj, string name)
    {
        return obj.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }

    private static string ResolveRelative(string root, string relative)
    {
        string normalized = relative.Replace('\\', '/');
        if (Path.IsPathRooted(normalized)) return Path.GetFullPath(normalized);
        return Path.GetFullPath(Path.Combine(root, normalized.Replace('/', Path.DirectorySeparatorChar)));
    }
}

/// <summary>Finds which converted zone the runtime should open and keeps paths in one place.</summary>
public static class CacheLayout
{
    public static string ZoneDirectory(string cacheRoot, string zoneCode)
        => Path.Combine(cacheRoot, zoneCode);

    public static string ZoneMetaPath(string cacheRoot, string zoneCode)
        => Path.Combine(cacheRoot, zoneCode, CacheFormat.ZoneMetaFileName);

    public static string? ResolveZoneCode(string cacheRoot, string? requested)
    {
        if (!string.IsNullOrWhiteSpace(requested)) return EqAssetsIndex.CleanKey(requested);
        string lastPath = Path.Combine(cacheRoot, CacheFormat.LastZoneFileName);
        if (File.Exists(lastPath))
        {
            string code = EqAssetsIndex.CleanKey(File.ReadAllText(lastPath).Trim());
            if (code.Length > 0 && File.Exists(ZoneMetaPath(cacheRoot, code))) return code;
        }
        if (!Directory.Exists(cacheRoot)) return null;
        var found = Directory.GetFiles(cacheRoot, CacheFormat.ZoneMetaFileName, SearchOption.AllDirectories)
            .Select(Path.GetDirectoryName)
            .Where(d => d != null)
            .Select(d => Path.GetFileName(d!))
            .OrderBy(d => d, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return found.Count == 1 ? found[0] : null;
    }

    public static List<string> ListConvertedZones(string cacheRoot)
    {
        if (!Directory.Exists(cacheRoot)) return new List<string>();
        return Directory.GetFiles(cacheRoot, CacheFormat.ZoneMetaFileName, SearchOption.AllDirectories)
            .Select(p => Path.GetFileName(Path.GetDirectoryName(p)!))
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}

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
    /// <summary>The zones that a joined zone is made of. Its own files are made from theirs when it is converted.</summary>
    public EqZoneRef[] Parts { get; set; } = [];
    /// <summary>Whether everything is there that converting it takes.</summary>
    public bool IsHere => Parts.Length > 0 ? Parts.All(p => p.IsHere) : File.Exists(FileFull);
}

public sealed class EqMobRef
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string FileFull { get; set; } = "";
    public string SourceKind { get; set; } = "mob";
    /// <summary>Optional texture names from the manifest entry ("textures" list for races).</summary>
    public List<string> Textures { get; set; } = new();
    /// <summary>Optional animation clip names from the manifest entry.</summary>
    public List<string> Animations { get; set; } = new();
}

/// <summary>One held-item / weapon model from manifest.equipment (for example it1, it10649).</summary>
public sealed class EqEquipmentRef
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string FileFull { get; set; } = "";
    public string Archive { get; set; } = "";
    public List<string> Animations { get; set; } = new();
}

public sealed class EqRaceModel
{
    public string FileFull { get; set; } = "";
    public string Archive { get; set; } = "";
}

/// <summary>Reads the local EQ asset index written by tools/EqExtractor. No EQ data is stored in git.</summary>
public sealed class EqAssetsIndex
{
    public string Root { get; private set; } = "";
    public SortedDictionary<string, EqZoneRef> Zones { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Zones that are only files here, because they have become parts of a joined one.</summary>
    public Dictionary<string, EqZoneRef> Ingredients { get; } = new(StringComparer.OrdinalIgnoreCase);
    public SortedDictionary<string, EqMobRef> Mobs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EqMobRef> Races { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>manifest.equipment: weapon/shield/held item glTF models keyed by clean code (it1, it3, ...).</summary>
    public Dictionary<string, EqEquipmentRef> Equipment { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Where run.ps1 puts the held items that EqExtractor writes.</summary>
    public const string HeldItemsFolder = "held";

    public static string ResolveAssetsRoot(string? overridePath = null)
    {
        if (!string.IsNullOrWhiteSpace(overridePath)) return Path.GetFullPath(overridePath);
        string? env = Environment.GetEnvironmentVariable("CAMPCHECK_EQ_ASSETS");
        if (!string.IsNullOrWhiteSpace(env)) return Path.GetFullPath(env);
        return _assets ?? DefaultAssetsRoot;
    }

    private static string? _assets, _cache;
    /// <summary>The folder that the player picked, which may hold the prepared files, EverQuest installations, or both.</summary>
    public static string? ChosenFolder { get; private set; }

    /// <summary>The game's own choice, see AssetFolder. The other programs are told with --assets and --cache.</summary>
    public static void Choose(string? folder, string? assets, string? cache) => (ChosenFolder, _assets, _cache) = (folder, assets, cache);

    public static string DefaultAssetsRoot => Path.Combine(EqPlace.Home, EqPlace.Assets);

    public static string DefaultCacheRoot => Path.Combine(EqPlace.Home, EqPlace.Cache);

    public static string ResolveCacheRoot(string? overridePath = null)
    {
        if (!string.IsNullOrWhiteSpace(overridePath)) return Path.GetFullPath(overridePath);
        string? env = Environment.GetEnvironmentVariable("CAMPCHECK_GODOT_CACHE");
        if (!string.IsNullOrWhiteSpace(env)) return Path.GetFullPath(env);
        return _cache ?? DefaultCacheRoot;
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
                string baseCode = code.Contains('.') ? code[..code.IndexOf('.')] : code;
                if (race.Value.ValueKind != JsonValueKind.Object) continue;
                string name = GetString(race.Value, "name") ?? code;
                string modelFile = "";
                string modelCode = "";
                if (race.Value.TryGetProperty("models", out var models) && models.ValueKind == JsonValueKind.Array)
                {
                    foreach (var model in models.EnumerateArray())
                    {
                        string? file = model.ValueKind == JsonValueKind.String ? model.GetString() : GetString(model, "file");
                        if (string.IsNullOrWhiteSpace(file)) continue;
                        string baseName = Path.GetFileNameWithoutExtension(file.Replace('\\', '/')).ToLowerInvariant();
                        if (baseName == code || baseName == baseCode || baseName.EndsWith("_" + baseCode, StringComparison.Ordinal))
                        {
                            modelFile = file;
                            modelCode = baseName;
                            break;
                        }
                        if (modelFile.Length == 0) { modelFile = file; modelCode = baseName; }
                    }
                }
                if (modelFile.Length == 0) continue;
                var raceRef = new EqMobRef
                {
                    Code = baseCode,
                    Name = name,
                    FileFull = ResolveRelative(assetsRoot, modelFile),
                    SourceKind = "race",
                    Textures = EqAssetPaths.ParseTextureList(race.Value),
                    Animations = EqAssetPaths.ParseTextureList(race.Value, "animations"),
                };
                index.Races[code] = raceRef;
                if (!index.Races.ContainsKey(baseCode)) index.Races[baseCode] = raceRef;
                if (modelCode.Length > 0 && !index.Races.ContainsKey(modelCode)) index.Races[modelCode] = raceRef;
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

        foreach (var joined in JoinedZones.All)
        {
            if (!joined.Parts.All(p => index.Zones.ContainsKey(p.Code))) continue;
            string In(string ending) => Path.Combine(assetsRoot, JoinedZones.Folder, joined.Code, "Zone", joined.Code + ending);
            var parts = joined.Parts.Select(p => index.Zones[p.Code]).ToArray();
            index.Zones[joined.Code] = new EqZoneRef
            {
                Code = joined.Code, Name = joined.Name, Era = parts[0].Era, FileFull = In(".gltf"), CollisionFull = In("_collision.obj"), RegionsFull = In("_regions.json"), Parts = parts,
            };
        }
        foreach (string old in JoinedZones.All.Where(z => !z.Trial).SelectMany(z => z.Parts).Select(p => p.Code))
            if (index.Zones.Remove(old, out var gone)) index.Ingredients[old] = gone;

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
                var mobRef = new EqMobRef
                {
                    Code = code,
                    Name = GetString(mob.Value, "name") ?? code,
                    FileFull = ResolveRelative(assetsRoot, file),
                    SourceKind = "mob",
                    Textures = EqAssetPaths.ParseTextureList(mob.Value),
                    Animations = EqAssetPaths.ParseTextureList(mob.Value, "animations"),
                };
                index.Mobs[code] = mobRef;
                string mobBase = code.Contains('.') ? code[..code.IndexOf('.')] : code;
                if (!index.Mobs.ContainsKey(mobBase)) index.Mobs[mobBase] = mobRef;
            }
        }

        ParseEquipment(index, root, world, assetsRoot);
        return index;
    }

    private static void ParseEquipment(EqAssetsIndex index, JsonElement root, JsonElement? world, string assetsRoot)
    {
        JsonElement equipment;
        if (!root.TryGetProperty("equipment", out equipment) && world.HasValue && world.Value.ValueKind == JsonValueKind.Object)
        {
            if (!world.Value.TryGetProperty("equipment", out equipment)) return;
        }
        void Add(string code, string? name, string? file, string? archive, JsonElement entry)
        {
            if (string.IsNullOrWhiteSpace(file)) return;
            string clean = CleanKey(string.IsNullOrWhiteSpace(code) ? Path.GetFileNameWithoutExtension(file.Replace('\\', '/')) : code);
            string baseCode = clean.Contains('.') ? clean[..clean.IndexOf('.')] : clean;
            string full = ResolveRelative(assetsRoot, file);
            // Items extracted again after the first ones came out far too large and off the hand.
            string again = Path.Combine(assetsRoot, HeldItemsFolder, "gequip", Path.GetFileName(full));
            if (File.Exists(again)) full = again;
            var r = new EqEquipmentRef
            {
                Code = baseCode,
                Name = name ?? baseCode,
                FileFull = full,
                Archive = archive ?? "",
                Animations = EqAssetPaths.ParseTextureList(entry, "animations"),
            };
            index.Equipment[clean] = r;
            if (!index.Equipment.ContainsKey(baseCode)) index.Equipment[baseCode] = r;
            string fileBase = CleanKey(Path.GetFileNameWithoutExtension(file.Replace('\\', '/')));
            if (fileBase.Length > 0 && !index.Equipment.ContainsKey(fileBase)) index.Equipment[fileBase] = r;
        }

        if (equipment.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty prop in equipment.EnumerateObject())
            {
                if (prop.Value.ValueKind == JsonValueKind.String)
                {
                    Add(prop.Name, prop.Name, prop.Value.GetString(), null, default);
                }
                else if (prop.Value.ValueKind == JsonValueKind.Object)
                {
                    Add(prop.Name, GetString(prop.Value, "name") ?? prop.Name, GetString(prop.Value, "file"), GetString(prop.Value, "archive"), prop.Value);
                }
            }
        }
        else if (equipment.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in equipment.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object) continue;
                Add(GetString(item, "name") ?? GetString(item, "code") ?? "", GetString(item, "name"), GetString(item, "file"), GetString(item, "archive"), item);
            }
        }
    }

    /// <summary>A zone's region file, whichever installation the zone came from (world, quarm). Null when it has none.</summary>
    public static string? RegionsFile(string? assetsRoot, string code) => ZoneFile(assetsRoot, code, "_regions.json");

    /// <summary>Where the objects of a zone give off flames and other particles. Null when none do.</summary>
    public static string? EmittersFile(string? assetsRoot, string code) => ZoneFile(assetsRoot, code, "_emitters.json");

    /// <summary>EverQuest's list of what stands where in a zone. Null when there is none.</summary>
    public static string? ObjectsFile(string? assetsRoot, string code) => ZoneFile(assetsRoot, code, "object_instances.txt", named: false);

    private static string? ZoneFile(string? assetsRoot, string code, string ending, bool named = true)
    {
        if (string.IsNullOrWhiteSpace(assetsRoot) || !Directory.Exists(assetsRoot)) return null;
        string In(string folder) => Path.Combine(folder, code, "Zone", named ? code + ending : ending);
        string main = In(Path.Combine(assetsRoot, "world"));
        return File.Exists(main) ? main : Directory.EnumerateDirectories(assetsRoot).Select(In).FirstOrDefault(File.Exists);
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

    /// <summary>True when zone.json exists and was written by the current converter format, with the ground as it is now.</summary>
    public static bool IsCacheCurrent(string cacheRoot, string zoneCode)
    {
        string path = ZoneMetaPath(cacheRoot, zoneCode);
        if (!File.Exists(path)) return false;
        try
        {
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
            return doc.RootElement.TryGetProperty("formatVersion", out JsonElement version)
                && version.ValueKind == JsonValueKind.Number
                && version.GetInt32() == CacheFormat.Version
                && (doc.RootElement.TryGetProperty("groundVersion", out JsonElement ground) ? ground.GetInt32() : 0) == OutdoorZones.GroundVersionOf(zoneCode)
                && (doc.RootElement.TryGetProperty("objectsVersion", out JsonElement objects) ? objects.GetInt32() : 0) == RestoredZones.VersionOf(zoneCode);
        }
        catch
        {
            return false;
        }
    }

    public static string? ResolveZoneCode(string cacheRoot, string? requested)
    {
        if (!string.IsNullOrWhiteSpace(requested)) return JoinedZones.Now(EqAssetsIndex.CleanKey(requested));
        string lastPath = Path.Combine(cacheRoot, CacheFormat.LastZoneFileName);
        if (File.Exists(lastPath))
        {
            string code = JoinedZones.Now(EqAssetsIndex.CleanKey(File.ReadAllText(lastPath).Trim()));
            if (code.Length > 0 && IsCacheCurrent(cacheRoot, code)) return code;
        }
        if (!Directory.Exists(cacheRoot)) return null;
        var found = Directory.GetFiles(cacheRoot, CacheFormat.ZoneMetaFileName, SearchOption.AllDirectories)
            .Select(Path.GetDirectoryName)
            .Where(d => d != null)
            .Select(d => Path.GetFileName(d!))
            .Where(code => IsCacheCurrent(cacheRoot, code))
            .OrderBy(d => d, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return found.Count == 1 ? found[0] : null;
    }

    public static List<string> ListConvertedZones(string cacheRoot)
    {
        if (!Directory.Exists(cacheRoot)) return new List<string>();
        return Directory.GetFiles(cacheRoot, CacheFormat.ZoneMetaFileName, SearchOption.AllDirectories)
            .Select(p => Path.GetFileName(Path.GetDirectoryName(p)!))
            .Where(code => JoinedZones.Around(code) == null && IsCacheCurrent(cacheRoot, code))
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}

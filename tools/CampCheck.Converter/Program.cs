using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using CampCheck.Shared;

namespace CampCheck.Converter;

internal sealed class ConvertOptions
{
    public string? Zone { get; set; }
    public string? Mob { get; set; }
    public string? Assets { get; set; }
    public string? Cache { get; set; }
    public float CellSize { get; set; } = 64f;
    public float? Scale { get; set; }
    public int MaxTexture { get; set; } = 1024;
    /// <summary>Null: rounded in the outdoor zones and nowhere else.</summary>
    public GroundRounding.Settings? Rounding { get; set; }
    public bool NoRounding { get; set; }
    public bool List { get; set; }
    /// <summary>Only names the trees that hang in the air, in all zones.</summary>
    public bool Hanging { get; set; }
    public bool Icons { get; set; }
    public bool LoadingArt { get; set; }
    public bool ClassArt { get; set; }
    public bool SpellArt { get; set; }
    public bool FurArmor { get; set; }
    public string? EqFolder { get; set; }
    public bool Help { get; set; }
    public bool Verbose { get; set; }
}

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            ConvertOptions opts = ParseArgs(args);
            if (opts.Help) { PrintHelp(); return 0; }
            return Run(opts);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("ERROR: " + ex.Message);
            if (args.Contains("--verbose", StringComparer.OrdinalIgnoreCase)) Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static int Run(ConvertOptions opts)
    {
        string assetsRoot = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        string cacheRoot = EqAssetsIndex.ResolveCacheRoot(opts.Cache);
        Console.WriteLine("EverQuest Godot cache converter (Phase 0)");
        Console.WriteLine($"  assets: {assetsRoot}");
        Console.WriteLine($"  cache:  {cacheRoot}");

        if (opts.Icons) return IconExtractor.Run(opts.EqFolder, assetsRoot);
        if (opts.ClassArt) return IconExtractor.RunClassArt(opts.EqFolder, assetsRoot);
        if (opts.FurArmor) return IconExtractor.RunFurArmor(opts.EqFolder, assetsRoot);
        if (opts.SpellArt) return IconExtractor.RunSpellArt(opts.EqFolder, assetsRoot);
        if (opts.LoadingArt) return IconExtractor.RunLoadingArt(opts.EqFolder, assetsRoot);

        EqAssetsIndex index;
        try
        {
            index = EqAssetsIndex.Load(assetsRoot);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("ERROR: " + ex.Message);
            Console.Error.WriteLine("Point the converter at your local EQ asset folder with --assets <dir> or CAMPCHECK_EQ_ASSETS.");
            Console.Error.WriteLine("This folder is written by tools/EqExtractor. No EQ assets ship in this repo.");
            return 1;
        }

        if (opts.List)
        {
            PrintList(index);
            return 0;
        }
        if (index.Zones.Count == 0)
        {
            Console.Error.WriteLine("ERROR: manifest.json has no zones.");
            Console.Error.WriteLine($"Looked in {assetsRoot} (and world/world-manifest.json).");
            Console.Error.WriteLine("Run your EQ zone/world extractor first so manifest.json has a 'zones' entry with a glTF file.");
            return 1;
        }

        if (opts.Hanging)
        {
            float scale = ResolveUnitScale(index, opts.Scale, opts.Verbose);
            foreach (var one in index.Zones.Values.Where(z => OutdoorZones.ClearsHangingTrees(z.Code) && File.Exists(z.FileFull)).OrderBy(z => z.Code, StringComparer.Ordinal))
            {
                var found = HangingTrees.TakeOut(GltfReader.Read(one.FileFull, DoubledObjects.ReadList(one.FileFull)), scale);
                Console.WriteLine($"HANGING {one.Code} {found.Count}{(RestoredZones.IsOld(one.Code, one.FileFull) ? " (old files)" : "")}: {string.Join(", ", found.Take(12).Select(h => h.Model + " " + h.Place))}");
            }
            return 0;
        }

        EqZoneRef zone = SelectZone(index, opts.Zone);
        EqMobRef mob = SelectMob(index, opts.Mob);
        float unitScale = ResolveUnitScale(index, opts.Scale, opts.Verbose);
        string zoneCode = EqAssetsIndex.CleanKey(zone.Code);
        string zoneDir = CacheLayout.ZoneDirectory(cacheRoot, zoneCode);

        Console.WriteLine($"  zone: {zoneCode} ({zone.Name}, {zone.Era})");
        Console.WriteLine($"  mob:  {mob.Code} ({mob.Name})  [override with --mob <code>]");
        Console.WriteLine($"  unit scale: {unitScale:0.0000} m per scene unit (0.3048 m per EQ foot; extractor scene unit = 10 EQ units)");

        // The cache is disposable. Rebuild the zone folder from scratch so stale cells never survive a re-bake.
        if (Directory.Exists(zoneDir)) Directory.Delete(zoneDir, true);
        Directory.CreateDirectory(zoneDir);
        Directory.CreateDirectory(cacheRoot);

        var stopwatch = Stopwatch.StartNew();
        var textures = new TextureBaker(zoneDir, opts.MaxTexture);
        var zoneMaterials = new MaterialRegistry(textures);
        var mobMaterials = new MaterialRegistry(textures);

        void Log(string message) => Console.WriteLine(message);

        if (JoinedZones.Find(zoneCode) is { } joined) ZoneJoiner.Build(joined, zone, Log);
        var mobBake = MobBaker.Bake(mob, zoneDir, assetsRoot, unitScale, mobMaterials, Log);
        var rounding = opts.NoRounding ? null : opts.Rounding ?? (OutdoorZones.HasRoundedGround(zoneCode) ? new GroundRounding.Settings() : null);
        ZoneBakeResult zoneBake = ZoneBaker.Bake(zone, zoneCode, zoneDir, unitScale, opts.CellSize, opts.MaxTexture, zoneMaterials, Log, rounding);

        ZoneCacheMeta meta = zoneBake.Meta;
        // A trial with other settings counts as well, so that the game can show it.
        meta.GroundVersion = rounding != null || zone.Parts.Length > 0 ? OutdoorZones.GroundVersionOf(zoneCode) : 0;
        meta.ObjectsVersion = RestoredZones.VersionOf(zoneCode);
        meta.Mob = mobBake.meta;
        meta.Mob.Materials = mobMaterials.Materials;
        meta.SourceStamp = BuildSourceStamp(zone, mob, assetsRoot);
        meta.Stats.TexturesDecoded = textures.DecodedCount;
        meta.Stats.TexturesReused = textures.ReusedCount;
        meta.Stats.TexturesFallback = textures.FallbackCount;
        meta.Stats.BakeMs = stopwatch.ElapsedMilliseconds;

        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
        File.WriteAllText(CacheLayout.ZoneMetaPath(cacheRoot, zoneCode), JsonSerializer.Serialize(meta, jsonOptions));
        File.WriteAllText(Path.Combine(cacheRoot, CacheFormat.LastZoneFileName), zoneCode + "\n");

        foreach (string warning in textures.Warnings) Console.WriteLine("  texture warning: " + warning);
        foreach (string warning in zoneBake.Warnings) Console.WriteLine("  zone warning: " + warning);

        long dirBytes = 0;
        foreach (string file in Directory.EnumerateFiles(zoneDir, "*", SearchOption.AllDirectories))
            dirBytes += new FileInfo(file).Length;

        Console.WriteLine();
        Console.WriteLine($"Baked '{zoneCode}' in {stopwatch.Elapsed.TotalSeconds:0.00} s  ({dirBytes / (1024.0 * 1024.0):0.0} MB cache)");
        Console.WriteLine($"  textures: {textures.DecodedCount} decoded, {textures.FallbackCount} fallback");
        Console.WriteLine($"  materials: {meta.Materials.Count} zone + {meta.Mob.Materials.Count} mob; zone bounds " +
            $"{meta.Bounds.MaxX - meta.Bounds.MinX:0} x {meta.Bounds.MaxZ - meta.Bounds.MinZ:0} m; mob height {meta.Mob.HeightMeters:0.00} m");
        Console.WriteLine($"  cache metadata: {CacheLayout.ZoneMetaPath(cacheRoot, zoneCode)}");
        Console.WriteLine($"  mob heights: raw {meta.Mob.MinYSourceUnits:0.00}..{meta.Mob.MaxYSourceUnits:0.00} -> {meta.Mob.HeightMeters:0.00} m");
        Console.WriteLine();
        Console.WriteLine("Next: run the Godot project (Scenes/Main.tscn) or the benchmark (Scenes/Benchmark.tscn).");
        Console.WriteLine("Runtime-only benchmark settings or zone selection can be passed after '--' on the Godot command line.");
        return 0;
    }

    private static EqZoneRef SelectZone(EqAssetsIndex index, string? requested)
    {
        if (!string.IsNullOrWhiteSpace(requested) && !requested.Equals("auto", StringComparison.OrdinalIgnoreCase) &&
            !requested.Equals("ask", StringComparison.OrdinalIgnoreCase))
        {
            string code = EqAssetsIndex.CleanKey(requested);
            if (index.Zones.TryGetValue(code, out EqZoneRef? found) || index.Ingredients.TryGetValue(code, out found)) return found;
            throw new InvalidOperationException($"Zone '{requested}' is not in manifest.json. Available: {string.Join(", ", index.Zones.Keys)}");
        }

        if (index.Zones.Count == 1) return index.Zones.Values.First();
        if (string.Equals(requested, "auto", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("  --zone auto selected the first sorted zone; use --zone <code> to pick another.");
            return index.Zones.Values.First();
        }

        if (Console.IsInputRedirected)
            throw new InvalidOperationException($"manifest.json lists {index.Zones.Count} zones. Pass --zone <code>. Available: {string.Join(", ", index.Zones.Keys)}");

        Console.WriteLine();
        Console.WriteLine("Zones in your local EQ assets:");
        var zones = index.Zones.Values.ToList();
        for (int i = 0; i < zones.Count; i++)
            Console.WriteLine($"  {i + 1,3}. {zones[i].Code,-16} {zones[i].Name}");
        while (true)
        {
            Console.Write($"Select a zone [1-{zones.Count}] (default 1): ");
            string? line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) return zones[0];
            if (int.TryParse(line.Trim(), out int choice) && choice >= 1 && choice <= zones.Count) return zones[choice - 1];
            EqZoneRef? byCode = zones.FirstOrDefault(z => z.Code.Equals(line.Trim(), StringComparison.OrdinalIgnoreCase));
            if (byCode != null) return byCode;
            Console.WriteLine("Not a valid choice.");
        }
    }

    private static EqMobRef SelectMob(EqAssetsIndex index, string? requested)
    {
        if (!string.IsNullOrWhiteSpace(requested) && !requested.Equals("auto", StringComparison.OrdinalIgnoreCase))
        {
            string code = EqAssetsIndex.CleanKey(requested);
            if (index.Races.TryGetValue(code, out EqMobRef? race)) return race;
            if (index.Mobs.TryGetValue(code, out EqMobRef? mob)) return mob;
            var sample = index.Mobs.Keys.Take(16).ToList();
            string raceList = string.Join(", ", index.Races.Keys.Take(8));
            throw new InvalidOperationException($"Mob '{requested}' is not in manifest.json. Available mobs (first {sample.Count}): {string.Join(", ", sample)}; races: {raceList}");
        }

        if (index.Races.TryGetValue("hum", out EqMobRef? human)) return human;
        if (index.Mobs.TryGetValue("hum", out EqMobRef? humanMob)) return humanMob;
        if (index.Mobs.Count > 0) return index.Mobs.Values.First();
        if (index.Races.Count > 0) return index.Races.Values.First();
        throw new InvalidOperationException("manifest.json has no mob or race models. Run the EQ extractor so 'mobs' or 'races.hum' exists.");
    }

    private static float ResolveUnitScale(EqAssetsIndex index, float? overrideScale, bool verbose)
    {
        if (overrideScale.HasValue)
        {
            if (overrideScale.Value <= 0f || float.IsNaN(overrideScale.Value)) throw new ArgumentException("--scale must be positive.");
            return overrideScale.Value;
        }
        // Canonical EQ zone scale. Do NOT derive this from the human model bounds: character glTFs are read
        // with skinning (mesh/raw EQ units) while zone glTFs are in extractor scene units (1 scene unit = 10 EQ
        // feet). Deriving the zone scale from the human mesh made the zone 10x too small when the two differed.
        if (verbose) Console.WriteLine($"  zone scale rule: {EqRaceHeights.ZoneMetersPerSceneUnit:0.0000} m per scene unit = 0.3048 m/EQ foot x 10 EQ units/scene unit");
        _ = index;
        return EqRaceHeights.ZoneMetersPerSceneUnit;
    }

    private static string BuildSourceStamp(EqZoneRef zone, EqMobRef mob, string assetsRoot)
    {
        string manifest = Path.Combine(assetsRoot, "manifest.json");
        string world = Path.Combine(assetsRoot, "world", "world-manifest.json");
        var parts = new List<string>();
        foreach (string path in new[] { zone.FileFull, zone.CollisionFull ?? "", mob.FileFull, manifest, world })
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) { parts.Add("-"); continue; }
            var fi = new FileInfo(path);
            parts.Add($"{fi.Length}:{fi.LastWriteTimeUtc.Ticks}");
        }
        return string.Join("|", parts);
    }

    private static void PrintList(EqAssetsIndex index)
    {
        Console.WriteLine();
        Console.WriteLine($"Zones ({index.Zones.Count}):");
        foreach (var z in index.Zones.Values) Console.WriteLine($"  {z.Code,-16} {z.Name}  [{z.Era}]  {Path.GetFileName(z.FileFull)}");
        Console.WriteLine($"Mobs ({index.Mobs.Count}):");
        foreach (var m in index.Mobs.Values.Take(40)) Console.WriteLine($"  {m.Code,-16} {m.Name}");
        if (index.Mobs.Count > 40) Console.WriteLine($"  ... and {index.Mobs.Count - 40} more");
        Console.WriteLine($"Races ({index.Races.Count}): {string.Join(", ", index.Races.Keys)}");
    }

    private static ConvertOptions ParseArgs(string[] args)
    {
        var opts = new ConvertOptions();
        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            if (arg is "-h" or "--help" or "/?") { opts.Help = true; continue; }
            if (arg == "--list") { opts.List = true; continue; }
            if (arg == "--hanging") { opts.Hanging = true; continue; }
            if (arg == "--icons") { opts.Icons = true; continue; }
            if (arg == "--loading-art") { opts.LoadingArt = true; continue; }
            if (arg == "--spell-art") { opts.SpellArt = true; continue; }
            if (arg == "--fur-armor") { opts.FurArmor = true; continue; }
            if (arg == "--class-art") { opts.ClassArt = true; continue; }
            if (arg == "--verbose") { opts.Verbose = true; continue; }
            if (!arg.StartsWith("--")) throw new ArgumentException($"Unexpected argument '{arg}'. Use --help.");
            string key = arg[2..];
            string? value = null;
            int eq = key.IndexOf('=');
            if (eq >= 0) { value = key[(eq + 1)..]; key = key[..eq]; }
            else if (i + 1 < args.Length && !args[i + 1].StartsWith("--")) value = args[++i];

            switch (key.ToLowerInvariant())
            {
                case "zone": opts.Zone = value; break;
                case "mob": opts.Mob = value; break;
                case "eq": opts.EqFolder = Require(key, value); break;
                case "assets": opts.Assets = Require(key, value); break;
                case "cache": opts.Cache = Require(key, value); break;
                case "cell-size": opts.CellSize = ParsePositiveFloat(key, value); break;
                case "scale": opts.Scale = ParsePositiveFloat(key, value); break;
                case "round-ground": if (value == "off") opts.NoRounding = true; else opts.Rounding = ParseRounding(value); break;
                case "max-texture": opts.MaxTexture = (int)ParsePositiveFloat(key, value); break;
                default: throw new ArgumentException($"Unknown option '--{key}'. Use --help.");
            }
        }
        return opts;
    }

    /// <summary>"light", or the width of the blur in meters, with ",down" to only take ground away.</summary>
    private static GroundRounding.Settings ParseRounding(string? value)
    {
        var set = new GroundRounding.Settings();
        foreach (string part in (value ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            set = part == "light" ? set with { LightOnly = true } : part == "down" ? set with { LowerOnly = true } : set with { Blur = ParsePositiveFloat("round-ground", part) };
        return set;
    }

    private static string Require(string key, string? value)
        => string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"--{key} needs a value.") : value;

    private static float ParsePositiveFloat(string key, string? value)
    {
        if (!float.TryParse(Require(key, value), NumberStyles.Float, CultureInfo.InvariantCulture, out float result) || result <= 0f)
            throw new ArgumentException($"--{key} must be a positive number.");
        return result;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("""
EverQuest Godot cache converter (Phase 0)

Usage:
  dotnet run --project tools/CampCheck.Converter -c Release -- [options]

Options:
  --zone <code|auto>     Zone key from manifest.json. If omitted, prompts when several zones exist.
  --mob <code|auto>      Mob/race model key. Default auto: 'hum' race, else first mob.
  --assets <dir>         EQ asset folder (default: CAMPCHECK_EQ_ASSETS, else eq-files/eq-assets in the project, or %APPDATA%\CampCheck\eq-assets).
  --cache <dir>          Local cache folder (default: CAMPCHECK_GODOT_CACHE, else godot-cache beside the default eq-assets).
  --cell-size <m>        Zone cell size in meters (default 64).
  --scale <m/unit>       Override meters per transformed glTF scene unit. Default: 3.048 (0.3048 m/EQ foot,
                         extractor scene unit = 10 EQ units). Character/NPC heights use the EQ race height table.
  --max-texture <px>     Downscale textures above this size (default 1024).
  --round-ground <m|off> Outdoor zones get round edges in the open ground, 3 m wide. For trials: another width, "3,down" never raises
                         the ground, "light" only changes the light, "off" leaves it alone (the game then converts the zone again).
  --icons                Copy the spell and item icon sheets from the EverQuest install to <assets>\icons, then stop.
  --loading-art          Copy the loading screen painting from the EverQuest install to <assets>\screens, then stop.
  --class-art            Copy the moving class pictures from the EverQuest install to <assets>\classes, then stop.
  --fur-armor            Copy the armor of the Vah Shir from the EverQuest install next to their other pictures, then stop.
  --spell-art            Copy the spell effects and their pictures from the EverQuest install to <assets>\spells, then stop.
  --eq <dir>             EverQuest install for the options above (default: the one the asset extractor used). Only read.
  --list                 List zones, mobs and races in the local assets.
  --verbose              Show extra diagnostics on errors.
  -h, --help             Show this help.

Examples:
  dotnet run --project tools/CampCheck.Converter -c Release -- --list
  dotnet run --project tools/CampCheck.Converter -c Release -- --zone eastcommons --mob orc
  dotnet run --project tools/CampCheck.Converter -c Release -- --zone auto --mob auto

The cache is disposable and local. No EverQuest assets are stored in git.
""");
    }
}

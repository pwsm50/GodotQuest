using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// Gathers what a server needs to know about the zones: their ground, walls, water and size. No pictures or models. The folder
/// is made on a computer that has the converted zones and copied to the server's by hand, never through GitHub.
/// </summary>
internal static class ServerFiles
{
    internal static int Gather(CmdLineOptions opts)
    {
        string cache = EqAssetsIndex.ResolveCacheRoot(opts.Cache), assets = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        string target = Path.Combine(Path.GetFullPath(opts.ServerFiles!), GameServer.WorldFolder);
        try
        {
            string cooked = Path.Combine(target, "cache");
            var ready = CacheLayout.ListConvertedZones(cache).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var all = File.Exists(Path.Combine(assets, "manifest.json")) ? EqAssetsIndex.Load(assets).Zones.Values.ToList() : [];
            foreach (string zone in ready) Keep(cache, zone, cooked);
            // The game prepares a zone on its first visit. A server needs those that nobody has visited too.
            var missing = all.Where(z => !ready.Contains(z.Code) && !Kept(cooked, z)).ToList();
            var problems = new System.Collections.Concurrent.ConcurrentBag<string>();
            if (missing.Count > 0)
            {
                GD.Print($"Preparing {missing.Count} zones that this computer has not visited yet. This takes some minutes, only the first time.");
                int done = 0;
                Task.Run(() => Parallel.ForEachAsync(missing, new ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(System.Environment.ProcessorCount / 2, 1, 4) }, async (zone, _) =>
                {
                    // Not into the game's own folder: with its pictures and models all zones together would take many gigabytes there.
                    var draft = Directory.CreateTempSubdirectory("eq-server-zone-");
                    try
                    {
                        if (await CampCheckApp.ConvertZoneAsync(assets, draft.FullName, zone) is { } problem) problems.Add($"{zone.Name} ({zone.Code}): {problem.Trim()}");
                        else Keep(draft.FullName, zone.Code, cooked);
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException) { problems.Add($"{zone.Name} ({zone.Code}): {ex.Message}"); }
                    finally { draft.Delete(true); }
                    GD.Print($"  {Interlocked.Increment(ref done)} of {missing.Count}: {zone.Name}");
                })).GetAwaiter().GetResult();
            }
            var zones = CacheLayout.ListConvertedZones(cooked);
            if (zones.Count == 0) { GD.PrintErr($"There are no zones in {cache} or {assets}. Start the game once first."); return 1; }
            // The trunks that EverQuest left open, also for zones that an earlier version gathered.
            Parallel.ForEach(zones, new ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(System.Environment.ProcessorCount / 2, 1, 4) }, zone =>
            {
                try { ZoneTrunks.Prepare(ZoneCacheReader.ZoneDir(cooked, zone), ZoneCacheReader.LoadMeta(cooked, zone, assets)); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException) { problems.Add($"the trees of {zone}: {ex.Message}"); }
            });
            var dry = new List<string>();
            foreach (string zone in zones)
            {
                string regions = Path.Combine("world", zone, "Zone", zone + "_regions.json");
                // Zones of the later eras come from another installation and lie in a folder of its own.
                if (EqAssetsIndex.RegionsFile(assets, zone) is { } source) Copy(source, Path.Combine(target, "assets", regions));
                else dry.Add(zone);
            }
            long bytes = new DirectoryInfo(target).EnumerateFiles("*", SearchOption.AllDirectories).Sum(x => x.Length);
            GD.Print($"{zones.Count} zones, {bytes / 1048576.0:0} MB, are in\n  {target}");
            if (dry.Count > 0) GD.Print($"No regions file, so creatures only stand near their real places: {string.Join(", ", dry)}");
            foreach (string problem in problems) GD.PrintErr("Not prepared: " + problem);
            if (!Path.GetFullPath(opts.ServerFiles!).Equals(Path.GetFullPath(CampCheck.Game.UserFolder.File("server")), StringComparison.OrdinalIgnoreCase))
                GD.Print($"Copy that folder to the server's computer, into\n  %APPDATA%\\Godot\\app_userdata\\Camp Check\\server\nso that it is called {GameServer.WorldFolder} there. Then restart the server.");
            return 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            GD.PrintErr("The server's files could not be gathered. " + ex.Message);
            return 1;
        }
    }

    /// <summary>Copies what a server needs of a converted zone.</summary>
    private static void Keep(string cache, string zone, string into)
    {
        var meta = ZoneCacheReader.LoadMeta(cache, zone);
        string from = ZoneCacheReader.ZoneDir(cache, zone), to = Path.Combine(into, zone);
        foreach (string file in new[] { meta.Map.File, meta.Collision.File, CacheFormat.ZoneMetaFileName }) Copy(Path.Combine(from, file), Path.Combine(to, file));
    }

    /// <summary>An earlier run has it, and it was not extracted again since.</summary>
    private static bool Kept(string cache, EqZoneRef zone)
        => CacheLayout.IsCacheCurrent(cache, zone.Code) && File.GetLastWriteTimeUtc(CacheLayout.ZoneMetaPath(cache, zone.Code)) >= File.GetLastWriteTimeUtc(zone.FileFull);

    private static void Copy(string from, string to)
    {
        // A copy keeps the time of its original.
        if (new FileInfo(to) is { Exists: true } there && new FileInfo(from) is var here && there.Length == here.Length && there.LastWriteTimeUtc == here.LastWriteTimeUtc) return;
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        File.Copy(from, to, overwrite: true);
    }
}

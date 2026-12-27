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
            var zones = CacheLayout.ListConvertedZones(cache);
            if (zones.Count == 0) { GD.PrintErr($"There are no converted zones in {cache}. Start the game once first."); return 1; }
            long bytes = 0;
            int dry = 0;
            foreach (string zone in zones)
            {
                var meta = ZoneCacheReader.LoadMeta(cache, zone);
                string from = ZoneCacheReader.ZoneDir(cache, zone), to = Path.Combine(target, "cache", zone);
                foreach (string file in new[] { meta.Map.File, meta.Collision.File, CacheFormat.ZoneMetaFileName }) bytes += Copy(Path.Combine(from, file), Path.Combine(to, file));
                string regions = Path.Combine("world", zone, "Zone", zone + "_regions.json");
                if (File.Exists(Path.Combine(assets, regions))) bytes += Copy(Path.Combine(assets, regions), Path.Combine(target, "assets", regions));
                else dry++;
            }
            GD.Print($"{zones.Count} zones, {bytes / 1048576.0:0} MB, are in\n  {target}");
            if (dry > 0) GD.Print($"{dry} of them have no regions file, so their creatures only stand near their real places.");
            GD.Print($"Copy that folder to the server's computer, into\n  %APPDATA%\\Godot\\app_userdata\\Camp Check\\server\nso that it is called {GameServer.WorldFolder} there. Then restart the server.");
            return 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            GD.PrintErr("The server's files could not be gathered. " + ex.Message);
            return 1;
        }
    }

    private static long Copy(string from, string to)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        File.Copy(from, to, overwrite: true);
        return new FileInfo(to).Length;
    }
}

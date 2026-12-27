using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

public sealed partial class WorldSession
{
    /// <summary>Whether a server can run this zone. It needs four small files of the converted zone, see docs/reference/online.md.</summary>
    internal static bool CanServe(string cacheRoot, string zoneCode)
        => zoneCode == EqAssetsIndex.CleanKey(zoneCode) && !zoneCode.Contains("..") && CacheLayout.IsCacheCurrent(cacheRoot, zoneCode);

    /// <summary>The ground and walls of a zone in a space of their own, with nothing to look at. The root is not in the scene yet.</summary>
    internal static async Task<WorldSession> BuildShellAsync(string cacheRoot, string assetsRoot, string zoneCode)
    {
        var (meta, map, ground, regions) = await EngineWork.Run(() =>
        {
            var read = ZoneCacheReader.LoadMeta(cacheRoot, zoneCode);
            string folder = ZoneCacheReader.ZoneDir(cacheRoot, zoneCode);
            return (read, ZoneCacheReader.LoadMap(folder, read), ZoneCacheReader.LoadCollision(folder, read), ZoneRegions.TryLoad(assetsRoot, zoneCode, read.UnitScale));
        });
        var session = new WorldSession { Meta = meta, Map = map, ZoneCode = zoneCode, CacheRoot = cacheRoot, AssetsRoot = assetsRoot };
        session.Regions = regions;
        session.WorldRoot = new Node3D { Name = "World" };
        session.BuildCollision(ground);
        session.PlayerSpawn = new Vector3(meta.Focus.X, meta.Focus.Y, meta.Focus.Z);
        return session;
    }
}

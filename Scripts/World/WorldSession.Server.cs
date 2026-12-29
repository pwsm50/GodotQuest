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
    /// <param name="place">A zone, or a private copy of one.</param>
    internal static async Task<WorldSession> BuildShellAsync(string cacheRoot, string assetsRoot, string place)
    {
        string zoneCode = Game.Content.ZoneCopy.CodeOf(place);
        // Other zones go on meanwhile, so the main thread gets the ground in small pieces.
        var (meta, map, faces, grid, solid, regions) = await EngineWork.Run(() => Pace.Gently(() =>
        {
            var read = ZoneCacheReader.LoadMeta(cacheRoot, zoneCode);
            string folder = ZoneCacheReader.ZoneDir(cacheRoot, zoneCode);
            var points = Points(ZoneCacheReader.LoadCollision(folder, read));
            (StaticBody3D? Body, ConcavePolygonShape3D? Shape) made = points.Length > 0 ? SolidParts(points) : default;
            return (read, ZoneCacheReader.LoadMap(folder, read), points, IndexFloor(points), made, ZoneRegions.TryLoad(assetsRoot, zoneCode, read.UnitScale));
        }));
        var session = new WorldSession { Meta = meta, Map = map, ZoneCode = zoneCode, Copy = Game.Content.ZoneCopy.Is(place) ? place : null, CacheRoot = cacheRoot, AssetsRoot = assetsRoot };
        session.Regions = regions;
        session.WorldRoot = new Node3D { Name = "World" };
        session.LowestCollisionY = meta.Bounds.MinY;
        if (solid.Body != null)
        {
            session.LowestCollisionY = faces.Min(p => p.Y);
            session.SetFloor(faces, grid);
            session.CollisionShape = solid.Shape!;
            session.WorldRoot.AddChild(solid.Body);
        }
        session.PlayerSpawn = new Vector3(meta.Focus.X, meta.Focus.Y, meta.Focus.Z);
        return session;
    }
}

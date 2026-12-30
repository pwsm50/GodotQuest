using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

public sealed partial class WorldSession
{
    /// <summary>Whether a server can run this zone. It needs four small files of the converted zone, see docs/reference/online.md.</summary>
    internal static bool CanServe(string cacheRoot, string zoneCode)
        => zoneCode == EqAssetsIndex.CleanKey(zoneCode) && !zoneCode.Contains("..") && CacheLayout.IsCacheCurrent(cacheRoot, zoneCode);

    /// <summary>All of a zone that never changes. The open zone and its private copies share one, as long as any of them is awake.</summary>
    private sealed record ServedGround(ZoneCacheMeta Meta, MapFileData Map, ZoneTriangles Faces, FloorGrid Grid, ZoneRegions? Regions, float Lowest, byte[] Print)
    {
        internal ZonePaths? Paths;
        internal Task<Kind[]>? Land;
        internal RouteBook? Routes;
    }

    private static readonly Dictionary<string, WeakReference<ServedGround>> Grounds = new();
    private ServedGround? _served;

    /// <summary>The ways of the patrols, on a server.</summary>
    internal RouteBook? Routes => _served?.Routes;

    /// <summary>
    /// The ground and walls of a zone, with nothing to look at. The root is not in the scene yet. The physics engine gets nothing of
    /// it: its shapes take twice the memory of everything else here, and a server only asks what stands in a line (<see cref="Solid"/>).
    /// </summary>
    /// <param name="place">A zone, or a private copy of one.</param>
    /// <param name="routes">The folder where the server keeps the ways of patrols. Null for none.</param>
    internal static async Task<WorldSession> BuildShellAsync(string cacheRoot, string assetsRoot, string place, string? routes = null)
    {
        string zoneCode = Game.Content.ZoneCopy.CodeOf(place);
        // Other zones go on meanwhile.
        return await EngineWork.Run(() => Pace.Gently(() =>
        {
            string folder = ZoneCacheReader.ZoneDir(cacheRoot, zoneCode), key = $"{folder}|{File.GetLastWriteTimeUtc(Path.Combine(folder, CacheFormat.ZoneMetaFileName)).Ticks}|{assetsRoot}|{routes}";
            ServedGround? ground = null;
            lock (Grounds) if (Grounds.TryGetValue(key, out var kept)) kept.TryGetTarget(out ground);
            bool known = ground != null;
            Vector3[] faces = [];
            if (ground == null) (ground, faces) = ReadGround(cacheRoot, assetsRoot, zoneCode, folder);
            var session = new WorldSession { Meta = ground.Meta, Map = ground.Map, ZoneCode = zoneCode, Copy = Game.Content.ZoneCopy.Is(place) ? place : null, CacheRoot = cacheRoot, AssetsRoot = assetsRoot };
            session._served = ground;
            session.Regions = ground.Regions;
            session.WorldRoot = new Node3D { Name = "World" };
            session.LowestCollisionY = ground.Lowest;
            if (ground.Faces.Length > 0)
            {
                if (known) (session._collisionFaces, session._floorGrid, session.CollisionFaceCount, session.Paths, session._land) = (ground.Faces, ground.Grid, ground.Faces.Length / 3, ground.Paths, ground.Land);
                else
                {
                    session.SetFloor(faces, ground.Grid, ground.Faces);
                    (ground.Paths, ground.Land) = (session.Paths, session._land);
                    if (routes != null) ground.Routes = new RouteBook(ground.Print, Path.Combine(folder, RouteBook.FileName), Path.Combine(routes, zoneCode + ".bin"));
                }
            }
            if (!known)
                lock (Grounds)
                {
                    foreach (string gone in Grounds.Where(g => !g.Value.TryGetTarget(out _)).Select(g => g.Key).ToList()) Grounds.Remove(gone);
                    Grounds[key] = new(ground);
                }
            var focus = ground.Meta.Focus;
            session.PlayerSpawn = new Vector3(focus.X, focus.Y, focus.Z);
            return session;
        }));
    }

    private static (ServedGround, Vector3[] Faces) ReadGround(string cacheRoot, string assetsRoot, string zoneCode, string folder)
    {
        var meta = ZoneCacheReader.LoadMeta(cacheRoot, zoneCode);
        var faces = Points(ZoneCacheReader.LoadCollision(folder, meta));
        var map = ZoneCacheReader.LoadMap(folder, meta);
        map.Shrink();
        return (new(meta, map, ZoneTriangles.Shared(faces), IndexFloor(faces), ZoneRegions.TryLoad(assetsRoot, zoneCode, meta.UnitScale),
            faces.Length > 0 ? faces.Min(p => p.Y) : meta.Bounds.MinY, RouteBook.PrintOf(faces, LaddersOf(zoneCode), EqAssetsIndex.RegionsFile(assetsRoot, EqAssetsIndex.CleanKey(zoneCode)))), faces);
    }

    /// <summary>Whether this is a zone on a server, whose ground the physics engine does not know.</summary>
    internal bool IsShell => _served != null;

    /// <summary>For the checks: the ground as the physics engine would have it.</summary>
    internal StaticBody3D BodyForTest() => SolidParts(_collisionFaces!.All()).Item1;
    internal ZoneTriangles FacesForTest => _collisionFaces!;
    internal byte[] PrintForTest => _served!.Print;

    /// <summary>Whether ground or a wall lies between two places. Both sides of a triangle count, as they do for the physics engine.</summary>
    internal bool Solid(Vector3 from, Vector3 to)
    {
        if (_collisionFaces is not { } faces) return false;
        const float side = 12f;
        Vector3 way = to - from;
        int x = Cell(from.X), z = Cell(from.Z), stepX = way.X > 0f ? 1 : -1, stepZ = way.Z > 0f ? 1 : -1, left = Math.Abs(Cell(to.X) - x) + Math.Abs(Cell(to.Z) - z);
        // How far along the line, from 0 to 1, it comes to the next square in each direction, and how long a square is.
        float nextX = way.X == 0f ? float.MaxValue : ((stepX > 0 ? x + 1 : x) * side - from.X) / way.X, nextZ = way.Z == 0f ? float.MaxValue : ((stepZ > 0 ? z + 1 : z) * side - from.Z) / way.Z;
        float alongX = side / MathF.Abs(way.X), alongZ = side / MathF.Abs(way.Z);
        while (true)
        {
            if (_floorGrid.TryGetValue((x, z), out var here))
                foreach (int i in here)
                {
                    Vector3 a = faces[i], ab = faces[i + 1] - a, ac = faces[i + 2] - a, p = way.Cross(ac);
                    float whole = ab.Dot(p);
                    if (whole == 0f) continue;
                    var s = from - a;
                    float u = s.Dot(p) / whole;
                    if (!(u >= 0f && u <= 1f)) continue;
                    var q = s.Cross(ab);
                    float v = way.Dot(q) / whole;
                    if (!(v >= 0f && u + v <= 1f)) continue;
                    // Whoever stands exactly in a wall sees out of it, as with the physics engine.
                    if (ac.Dot(q) / whole is > 1e-5f and <= 1f) return true;
                }
            if (left-- <= 0) return false;
            if (nextX < nextZ) { x += stepX; nextX += alongX; }
            else { z += stepZ; nextZ += alongZ; }
        }
    }
}

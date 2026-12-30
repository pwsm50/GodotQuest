using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The zone at the other end of a wormhole. It starts as a set, like the ones of the create character screen, around the spot
// where the player will land, and becomes the whole zone while the player still stands in the old one.
public sealed partial class WorldSession
{
    /// <summary>What decides where somebody lands. The set and the whole zone share it.</summary>
    private sealed record Ground(MapFileData Map, Vector3[] Faces, Dictionary<(int, int), List<int>> Grid, ZoneRegions? Regions);

    private Ground? _ground;

    /// <summary>
    /// Builds the surroundings of a landing spot, with the character there in their own gear. For another thread than the main
    /// one. The result is outside of the scene.
    /// </summary>
    /// <param name="place">Where they land. Without it they come home, or to the middle of the zone.</param>
    internal static WorldSession MakeArrival(Node host, CmdLineOptions opts, string code, CharacterDraft draft, SpellDestination? place, bool toHome, CharacterSave? wearing)
    {
        string? copy = ZoneCopy.Is(code) ? code : null;
        code = ZoneCopy.CodeOf(code);
        string cacheRoot = EqAssetsIndex.ResolveCacheRoot(opts.Cache), assetsRoot = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        var meta = ZoneCacheReader.LoadMeta(cacheRoot, code);
        string dir = ZoneCacheReader.ZoneDir(cacheRoot, code);
        MapFileData map = null!;
        ZoneRegions? regions = null;
        Vector3[] faces = null!;
        Dictionary<(int, int), List<int>> grid = null!;
        var cells = Array.Empty<List<MeshSurfaceData>>();
        NearMobTemplate? body = null, near = null;
        Parallel.Invoke(
            () => map = ZoneCacheReader.LoadMap(dir, meta),
            () => regions = ZoneRegions.TryLoad(assetsRoot, code, meta.UnitScale),
            () => { faces = Points(ZoneCacheReader.LoadCollision(dir, meta)); grid = IndexFloor(faces); },
            () => { var bytes = ZoneCacheReader.ReadCellFiles(dir, meta); cells = new List<MeshSurfaceData>[bytes.Length]; for (int i = 0; i < bytes.Length; i++) cells[i] = ZoneCacheReader.Surfaces(bytes[i]); },
            () => near = NearMobTemplate.Load(meta.Mob, assetsRoot, _ => { }),
            () => body = TryLoadRaceTemplate(draft, assetsRoot, _ => { }) ?? NearMobTemplate.Load(meta.Mob, assetsRoot, _ => { }));
        var ground = new Ground(map, faces, grid, regions);
        var start = StartLocationResolver.Get(draft);
        // Only knows the ground, which is enough to find the spot.
        var finder = new WorldSession { Meta = meta, Map = map, ZoneCode = code, AssetsRoot = assetsRoot, StartLocation = start, Draft = draft, Regions = regions };
        finder.SetFloor(faces, grid);
        bool atHome = EqAssetsIndex.CleanKey(start.ZoneCode) == code;
        var middle = new Vector3(meta.Focus.X, map.SampleHeight(meta.Focus.X, meta.Focus.Z, meta.Focus.Y) + .6f, meta.Focus.Z);
        var (at, yaw) = (place != null ? finder.Landing(place) : null)
            ?? (toHome ? atHome ? finder.Home(start) : (finder.GuildHall(draft.Class), YawOf(start)) : (middle, YawOf(start)));
        var session = MakeSet(host, opts, new Source(meta, dir, cells, faces), new Dictionary<string, Texture2D>(StringComparer.Ordinal), at, start, cacheRoot, assetsRoot, ground);
        session.Copy = copy;
        // The creatures can load from here on, beside the rest of the zone.
        session.NearTemplate = near!;
        (session.Draft, session._playerTemplate, session._sharedBody) = (draft, body!, false);
        (session.PlayerSpawn, session.HomeSpawn) = (at, atHome ? finder.Home(start).Place : null);
        var player = session.Player = new PlayerController(meta, session.LowestCollisionY, body!, session.CameraRig, at, yaw) { InputEnabled = false, Water = session.Water, Regions = regions };
        player.SetRaceSize(ClassicCharacterData.GetRace(draft.Race).HeightFeet);
        var wearer = new CharacterState(draft);
        if (wearing != null) wearer.RestoreSave(wearing);
        else Game.Items.StartingGear.Dress(wearer);
        session.Equipment = new PlayerEquipmentVisuals(player, assetsRoot);
        session.Equipment.Refresh(wearer);
        session.WorldRoot.AddChild(player);
        session.CameraRig.Follow(player, yaw);
        return session;
    }

    private static float YawOf(StartLocationDef start) => GameplaySession.YawOf(start.EqHeading);

    /// <summary>The floor and the facing for a place in server coordinates, or null when the zone has no map for it.</summary>
    internal (Vector3 At, float Yaw)? Landing(SpellDestination place)
    {
        if (Places is not { } places) return null;
        Vector3 at = places.ToWorld(place.X, place.Y, place.Z);
        return Map.Contains(at.X, at.Z) ? (OutOfTrunk(Footing(at, place.AnyHeight)), GameplaySession.YawOf(place.Heading)) : null;
    }

    /// <summary>
    /// The floor at or beside a landing spot. Spots in the water stay in the water, and one with the ground far below is a drop,
    /// as into the Hole.
    /// </summary>
    private Vector3 Footing(Vector3 at, bool anyHeight)
    {
        if (!anyHeight && Regions?.Contains(at + Vector3.Up * .3f) == true) return at;
        float Floor(float x, float z, float reach) => ClosestFloor(x, z, at.Y, reach, float.NaN);
        // Down first: the closest floor can be the top of the tunnel that the traveller belongs in, as in Kaladima.
        float floor = anyHeight ? float.NaN : HighestFloor(at.X, at.Z, at.Y, 6f, 1.5f);
        if (float.IsNaN(floor)) floor = Floor(at.X, at.Z, anyHeight ? 1e5f : 6f);
        if (!float.IsNaN(floor)) return new Vector3(at.X, floor + .05f, at.Z);
        if (!float.IsNaN(Floor(at.X, at.Z, 1e5f))) return at;
        for (float far = 1f; far <= 30f; far += 1f)
            for (int i = 0; i < 16; i++)
            {
                float x = at.X + far * MathF.Cos(i * MathF.Tau / 16f), z = at.Z + far * MathF.Sin(i * MathF.Tau / 16f);
                if (Floor(x, z, anyHeight ? 1e5f : 6f) is var beside && !float.IsNaN(beside)) return new Vector3(x, beside + .05f, z);
            }
        return at;
    }

    /// <summary>Takes a zone apart that the player has left. It is gone from sight and touch at once, and from memory a little at a time.</summary>
    /// <param name="later">The next zone comes in the same frame, so only what is needed for that happens now.</param>
    internal async Task LeaveBehindAsync(bool later = false)
    {
        Gameplay?.GoOffline();
        StopWarming();
        var root = WorldRoot;
        var scenery = _scenery.Append(Player).OfType<Node>().Where(GodotObject.IsInstanceValid).ToList();
        var detached = new List<Node>();
        root.Visible = false;
        foreach (var node in scenery)
        {
            if (node.GetParent() != root) continue;
            if (node == Player) { root.RemoveChild(node); node.QueueFree(); Player = null; continue; }
            // The sky, the lights and the ground must not meet those of the next zone.
            root.RemoveChild(node);
            _scenery.Remove(node);
            if (later) detached.Add(node);
            else node.QueueFree();
        }
        await Empty(false, later);
        if (later) await ClearAwayAsync(detached);
        Pace.Step("free the old zone", root.Free);
    }
}

using System.Diagnostics;
using System.Globalization;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>How the game appears in a zone that is already on screen.</summary>
/// <param name="Creature">Called for each creature that enters the scene, before anyone sees it.</param>
/// <param name="Added">Called after each part, before a frame is drawn.</param>
/// <param name="Begin">The last parts, once the session is complete.</param>
/// <param name="Save">The character who will be restored, or null for a new one.</param>
/// <param name="Entered">Nothing enters the scene before this. Until then the player is still in another zone.</param>
/// <param name="AtOnce">Everything goes into the scene in a single long frame, while the screen still shows the picture before.</param>
internal sealed record Arrival(Action<Node3D> Creature, Action Added, Func<IEnumerable<string>> Begin, Game.CharacterSave? Save, Task? Entered = null, bool AtOnce = false);

/// <summary>
/// Builds and owns the runtime world: baked zone meshes, collision, sky/sun, camera, mobs, HUD and map.
/// BuildAsync is the only place that touches disk or creates GPU resources during load.
/// </summary>
public sealed partial class WorldSession
{
    public const float FarClipMeters = 1800f;
    private const float TickStep = 1f / 30f;

    public ZoneCacheMeta Meta { get; private set; } = null!;
    public MapFileData Map { get; private set; } = null!;
    public ZoneRenderer Zone { get; private set; } = null!;
    public CameraRig CameraRig { get; private set; } = null!;
    public MobManager Mobs { get; private set; } = null!;
    public PlayerController? Player { get; private set; }
    public Hud Hud { get; private set; } = null!;
    public MobSimulation Simulation { get; private set; } = null!;
    public Node3D WorldRoot { get; private set; } = null!;
    internal ZoneSky Sky { get; private set; } = null!;
    public DirectionalLight3D Sun => Sky.Sun;
    /// <summary>Water, lava and zone line volumes. Water is the same tree, or null in a zone with nothing to swim in.</summary>
    internal ZoneRegions? Regions { get; private set; }
    /// <summary>The drawn map of the zone, floor by floor.</summary>
    internal Task<ZoneMap>? MapTask { get; private set; }
    internal ZoneRegions? Water => Regions is { HasWater: true } ? Regions : null;
    internal FireVolumes Fire { get; private set; } = null!;
    internal SmokeVolumes Smoke { get; private set; } = null!;
    internal RainbowVolumes Rainbows { get; private set; } = null!;
    public ConcavePolygonShape3D? CollisionShape { get; private set; }
    public int CollisionFaceCount { get; private set; }
    internal float LowestCollisionY { get; private set; }
    public int TextureCount { get; private set; }
    public int TextureFallbackCount { get; private set; }
    public string ZoneCode { get; private set; } = "";
    /// <summary>The name of the private copy that this is, or null in the open world.</summary>
    internal string? Copy { get; private set; }
    /// <summary>What tells this place from all others. For anything about the zone itself use <see cref="ZoneCode"/>.</summary>
    internal string Place => Copy ?? ZoneCode;
    /// <summary>The entrance that led into this private copy.</summary>
    internal Game.Content.RaidGate? Gate => Copy == null ? null : Game.Content.ZoneCopy.GateOf(Copy);
    public string CacheRoot { get; private set; } = "";
    public string AssetsRoot { get; private set; } = "";
    public double LoadSeconds { get; private set; }
    public double LoadWorkSeconds { get; private set; }
    public double CacheReadMs { get; private set; }
    public double MeshBuildMs { get; private set; }
    public double NearMobLoadMs { get; private set; }
    public bool NearMobFromSceneCache { get; private set; }
    public NearMobTemplate NearTemplate { get; private set; } = null!;
    public GameplaySession? Gameplay { get; private set; }
    public CharacterDraft? Draft { get; private set; }
    public StartLocationDef? StartLocation { get; private set; }
    public Vector3 PlayerSpawn { get; private set; }
    public bool StartZoneFallback { get; private set; }
    /// <summary>A starting zone the self-test treats as not converted, whatever is on this computer.</summary>
    internal static string? MissingForTest;
    public string ZoneNotice { get; private set; } = "";

    public BenchmarkRunner? Benchmark { get; set; }
    /// <summary>Where the character once started, when that is in this zone.</summary>
    public Vector3? HomeSpawn { get; private set; }

    private Vector3[]? _collisionFaces;
    private Dictionary<(int X, int Z), List<int>> _floorGrid = new();
    private static int Cell(float p) => Mathf.FloorToInt(p / 12f);
    public long FloorSamples { get; private set; }
    public long FloorCandidates { get; private set; }

    /// <summary>How creatures get around in this zone. Null in a zone without solid ground.</summary>
    internal ZonePaths? Paths { get; private set; }

    private void SetFloor(Vector3[] faces, Dictionary<(int X, int Z), List<int>> grid)
    {
        (_collisionFaces, _floorGrid, CollisionFaceCount) = (faces, grid, faces.Length / 3);
        Paths = new ZonePaths(faces, grid, () => Water)
        {
            Ladders = [.. from ladder in Ladder.In(ZoneCode) where ladder.Off != null select new ZonePaths.Climb(ladder.Foot, ladder.Top, ladder.Off.Value, ladder.Toward, ladder.IsRamp)],
        };
        Sky?.Under(faces, Map, Zone);
        RollSea(faces);
        FindLand(faces);
    }

    /// <summary>The waves. Null on a server, which draws nothing.</summary>
    internal Sea? Sea { get; private set; }

    /// <summary>Whether a place is under the water that one sees, with its waves. For pictures and sounds, never for rules.</summary>
    internal bool LooksUnderWater(Vector3 at) => Water?.Contains(Sea?.Calm(at) ?? at) == true;

    private void RollSea(Vector3[] faces)
    {
        if (Sea != null || Zone == null || Zone.Waters.Count == 0) return;
        WaterSurface.Stir(Zone.Waters.Select(w => w.Look), Water, Meta.Bounds, ZoneCode);
        WorldRoot.AddChild(Sea = new Sea(Zone, faces, ZoneCode));
    }

    /// <summary>For checks: more ground than the zone has.</summary>
    internal void AddFloorForTest(Vector3[] more)
    {
        Vector3[] all = [.. _collisionFaces, .. more];
        SetFloor(all, IndexFloor(all));
    }

    private static Dictionary<(int X, int Z), List<int>> IndexFloor(Vector3[] faces, Rect2? only = null)
    {
        // Large triangles reach far beyond a small set.
        var (fromX, toX) = only is { } x0 ? (Cell(x0.Position.X), Cell(x0.End.X)) : (int.MinValue, int.MaxValue);
        var (fromZ, toZ) = only is { } z0 ? (Cell(z0.Position.Y), Cell(z0.End.Y)) : (int.MinValue, int.MaxValue);
        var grid = new Dictionary<(int X, int Z), List<int>>();
        // Match the query's edge allowance so points on cell boundaries see both triangles.
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            var a = faces[i]; var b = faces[i+1]; var c = faces[i+2];
            var min = a.Min(b).Min(c);
            var max = a.Max(b).Max(c);
            for (int x = Math.Max(fromX, Cell(min.X - .02f)), lastX = Math.Min(toX, Cell(max.X + .02f)); x <= lastX; x++)
            for (int z = Math.Max(fromZ, Cell(min.Z - .02f)), lastZ = Math.Min(toZ, Cell(max.Z + .02f)); z <= lastZ; z++)
            {
                if (!grid.TryGetValue((x,z), out var bucket))
                    grid[(x,z)] = bucket = new List<int>();
                bucket.Add(i);
            }
        }
        return grid;
    }
    private double _tickAccum;
    private bool _warnedNoAnimation;

    private static async Task NextFrame(Node host)
    {
        await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    private static async Task WaitPostDraw(Node host)
    {
        await host.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
    }

    private static async Task WaitTimeout(Node host, double seconds)
    {
        await host.ToSignal(host.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
    }

    public static async Task<WorldSession> BuildAsync(CampCheckApp host, CmdLineOptions opts, bool benchmarkMode, LoadingScreen? loading,
        CharacterDraft? draft = null, string? zoneOverride = null, Vector2? spawnOffsetOverride = null)
    {
        var session = await BuildSceneAsync(host, opts, benchmarkMode, loading, draft, zoneOverride, spawnOffsetOverride);
        await session.PopulateAsync(host, opts, benchmarkMode, loading);
        return session;
    }

    /// <summary>
    /// The zone with its sky, water and collision, and the player's body standing in it. Nothing lives here until
    /// <see cref="PopulateAsync"/>. Character select shows this much and reads no world save.
    /// </summary>
    /// <param name="beforeShown">Awaited when all is loaded, just before the zone enters the scene.</param>
    internal static async Task<WorldSession> BuildSceneAsync(CampCheckApp host, CmdLineOptions opts, bool benchmarkMode, LoadingScreen? loading,
        CharacterDraft? draft = null, string? zoneOverride = null, Vector2? spawnOffsetOverride = null, Func<Task>? beforeShown = null)
    {
        double engineTimeAtEntry = Time.GetTicksMsec() / 1000.0;
        var total = Stopwatch.StartNew();
        string cacheRoot = EqAssetsIndex.ResolveCacheRoot(opts.Cache);
        string assetsRoot = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        CampCheck.UI.GameIcons.UseAssets(assetsRoot);
        loading?.SetStatus("Resolving converted zone...", 0.05, $"Cache: {cacheRoot}");
        await NextFrame(host);

        StartLocationDef? start = draft != null ? StartLocationResolver.Get(draft) : null;
        bool startFallback = false;
        string zoneNotice = "";
        string? zoneCode;
        if (!string.IsNullOrWhiteSpace(zoneOverride))
        {
            string wantOverride = EqAssetsIndex.CleanKey(Game.Content.ZoneCopy.CodeOf(zoneOverride));
            if (CacheLayout.IsCacheCurrent(cacheRoot, wantOverride))
            {
                zoneCode = wantOverride;
            }
            else
            {
                zoneCode = CacheLayout.ResolveZoneCode(cacheRoot, opts.Zone);
                zoneNotice = $"Zone {wantOverride} is not converted; using {zoneCode}.";
            }
        }
        else if (draft != null && start != null)
        {
            string want = EqAssetsIndex.CleanKey(start.ZoneCode);
            if (want != MissingForTest && CacheLayout.IsCacheCurrent(cacheRoot, want))
            {
                zoneCode = want;
            }
            else
            {
                zoneCode = CacheLayout.ResolveZoneCode(cacheRoot, opts.Zone);
                startFallback = true;
                zoneNotice = $"Start zone {start.ZoneName} ({want}) is not converted; spawned in {zoneCode} instead.";
            }
        }
        else
        {
            zoneCode = CacheLayout.ResolveZoneCode(cacheRoot, opts.Zone);
        }
        if (zoneCode == null)
        {
            List<string> zones = CacheLayout.ListConvertedZones(cacheRoot);
            string message = zones.Count > 1
                ? $"Several zones are converted ({string.Join(", ", zones)}). Pass --zone <code>."
                : "No converted zone found in the cache. Run tools/CampCheck.Converter first (see README.md).";
            throw new InvalidOperationException(message);
        }
        ZoneCacheMeta meta = ZoneCacheReader.LoadMeta(cacheRoot, zoneCode);
        string zoneDir = ZoneCacheReader.ZoneDir(cacheRoot, zoneCode);
        loading?.SetStatus($"Reading cache for {meta.ZoneName}...", 0.16, $"{meta.Cells.Count} cells, {meta.Stats.SourceTriangles:N0} source triangles");
        await NextFrame(host);

        var cacheRead = Stopwatch.StartNew();
        Task<byte[][]> cellTask = EngineWork.Run(() => ZoneCacheReader.ReadCellFiles(zoneDir, meta));
        Task<MapFileData> mapTask = EngineWork.Run(() => ZoneCacheReader.LoadMap(zoneDir, meta));
        Task<float[]> collisionTask = EngineWork.Run(() => ZoneCacheReader.LoadCollision(zoneDir, meta));
        Task<byte[]> mobFarTask = EngineWork.Run(() => ZoneCacheReader.LoadMobFarBytes(zoneDir, meta.Mob));
        Task<ImageLoadResult> imagesTask = EngineWork.Run(() => TextureFactory.LoadImages(TextureFactory.BuildJobs(meta, zoneDir)));

        // glTF/near-scene loading uses Godot APIs, so it runs on the main thread while the worker reads run.
        var nearWatch = Stopwatch.StartNew();
        NearMobTemplate template = NearMobTemplate.Load(meta.Mob, assetsRoot, msg => GD.Print("EverQuest: " + msg));
        NearMobTemplate playerTemplate = template;
        if (!benchmarkMode && draft != null)
        {
            NearMobTemplate? raceTemplate = TryLoadRaceTemplate(draft, assetsRoot, msg => GD.Print("EverQuest: " + msg));
            if (raceTemplate != null) playerTemplate = raceTemplate;
        }
        double nearMobMs = nearWatch.Elapsed.TotalMilliseconds;

        await Task.WhenAll(cellTask, mapTask, collisionTask, mobFarTask, imagesTask);
        byte[][] cellBytes = await cellTask;
        MapFileData map = await mapTask;
        float[] collisionFloats = await collisionTask;
        byte[] mobFarBytes = await mobFarTask;
        ImageLoadResult imageResult = await imagesTask;
        double cacheReadMs = cacheRead.Elapsed.TotalMilliseconds;

        if (imageResult.Failed > 0)
            GD.PushWarning($"EverQuest: {imageResult.Failed} texture(s) missing or unreadable; using fallback colors. {string.Join(" | ", imageResult.Errors.Take(4))}");

        loading?.SetStatus("Uploading textures and materials...", 0.5, $"{imageResult.Images.Count} textures, {meta.Materials.Count} zone materials");
        await NextFrame(host);

        Dictionary<string, Texture2D> textures = TextureFactory.CreateTextures(imageResult);
        var fire = new FireVolumes();
        var smoke = new SmokeVolumes();
        var rainbows = new RainbowVolumes();
        var portal = new FearPortal();
        var meteorite = new Meteorite();
        var skylights = new Skylights();
        var orb = new CrystalOrb(meta, zoneCode);
        var wards = new WardCrystals(meta, zoneCode);
        var zoneMaterials = MakeMaterials(meta, meta.Materials, textures, fire, smoke, rainbows, portal, meteorite, skylights, zoneCode);
        var farMaterials = MakeFarMaterials(meta, textures);

        loading?.SetStatus("Building zone meshes and far-mob LOD...", 0.66, $"{meta.Cells.Count} cells, {meta.Mob.Materials.Count} mob material(s)");
        await NextFrame(host);

        var meshWatch = Stopwatch.StartNew();
        int undersides = 0;
        ZoneWalls walls = null!;
        Task<List<ZoneBlock>> meshTask = EngineWork.Run(() =>
        {
            var cells = ZoneCacheReader.BuildBlocks(cellBytes, zoneDir, meta, zoneMaterials, out undersides, out walls, s => fire.Take(s) || smoke.Take(s) || rainbows.Take(s) || portal.Take(s) || meteorite.Take(s) || skylights.Take(s) || orb.Take(s) || wards.Take(s));
            fire.ReadEmitters(assetsRoot, zoneCode, meta.UnitScale);
            fire.Solve();
            smoke.Solve();
            rainbows.Solve();
            return cells;
        });
        Task<ArrayMesh?> farMeshTask = EngineWork.Run(() => ZoneCacheReader.BuildMobFarMesh(mobFarBytes, farMaterials));
        List<ZoneBlock> blocks = await meshTask;
        ArrayMesh? farMesh = await farMeshTask;
        double meshBuildMs = meshWatch.Elapsed.TotalMilliseconds;
        if (farMesh == null) throw new InvalidDataException("Baked far-mob buffer produced no mesh surfaces.");

        loading?.SetStatus("Creating collision, map and animated mobs...", 0.84, $"{map.Width}×{map.Height} map, {collisionFloats.Length / 9:N0} collision triangles");
        await NextFrame(host);

        var session = new WorldSession
        {
            Meta = meta,
            Map = map,
            ZoneCode = zoneCode,
            Copy = zoneOverride != null && Game.Content.ZoneCopy.Is(zoneOverride) && Game.Content.ZoneCopy.CodeOf(zoneOverride) == zoneCode ? zoneOverride : null,
            CacheRoot = cacheRoot,
            AssetsRoot = assetsRoot,
            CacheReadMs = cacheReadMs,
            MeshBuildMs = meshBuildMs,
            NearMobLoadMs = nearMobMs,
            NearMobFromSceneCache = template.LoadedFromSceneCache,
            TextureCount = imageResult.Images.Count,
            TextureFallbackCount = imageResult.Failed,
            NearTemplate = template,
            Draft = draft,
            StartLocation = start,
            StartZoneFallback = startFallback,
            ZoneNotice = zoneNotice,
        };

        session.WorldRoot = new Node3D { Name = "World" };
        session.WorldRoot.TreeExiting += () => { if (!session._parked) session.FreePlayerTemplate(); };
        session._host = host;
        if (beforeShown != null) await beforeShown();
        host.AddChild(session.WorldRoot);

        session.Sky = EnvironmentBuilder.Build(session.WorldRoot, zoneCode, opts.Shadows, benchmarkMode);
        session.Regions = ZoneRegions.TryLoad(assetsRoot, zoneCode, meta.UnitScale);
        if (session.Water != null) session.WorldRoot.AddChild(new UnderwaterView(session.Water, session.Sky, zoneCode, () => session.Sea));

        session.Zone = new ZoneRenderer { Name = "Zone" };
        session.WorldRoot.AddChild(session.Zone);
        session.Zone.Build(blocks, undersides, walls);
        portal.Hang(session.Zone);
        meteorite.Hang(session.Zone);
        skylights.Hang(session.Zone);
        orb.Hang(session.Zone);
        wards.Hang(session.Zone);
        SkyDraft.Hang(session.Zone, session.ZoneCode, assetsRoot, meta.UnitScale);
        PortalCircles.Hang(session.Zone, session.ZoneCode, assetsRoot, meta.UnitScale);

        session.Fire = fire;
        session.WorldRoot.AddChild(fire.Build(walls));
        session.Smoke = smoke;
        session.WorldRoot.AddChild(smoke.Build());
        session.Rainbows = rainbows;
        session.WorldRoot.AddChild(rainbows.Build());

        session.BuildCollision(collisionFloats);
        session.DrawMap(cellBytes);

        Vector3 focus = new(meta.Focus.X, meta.Focus.Y, meta.Focus.Z);
        session.CameraRig = new CameraRig(map, focus, benchmarkMode);
        session.WorldRoot.AddChild(session.CameraRig);

        session._playerTemplate = playerTemplate;
        if (!benchmarkMode) session.PlacePlayer(spawnOffsetOverride);
        session._farMesh = farMesh;
        session._startedAt = engineTimeAtEntry;
        session._loadClock = total;
        session._scenery = session.WorldRoot.GetChildren().Where(n => n != session.Player).ToHashSet();
        return session;
    }

    /// <summary>The materials by their id. Fire, smoke and rainbows learn which ones are theirs.</summary>
    private static Material[] MakeMaterials(ZoneCacheMeta meta, List<MaterialMeta> used, Dictionary<string, Texture2D> textures, FireVolumes fire, SmokeVolumes smoke, RainbowVolumes rainbows, FearPortal portal, Meteorite meteorite, Skylights skylights, string zoneCode)
    {
        int maxMaterialId = -1;
        foreach (MaterialMeta m in meta.Materials) maxMaterialId = Math.Max(maxMaterialId, m.Id);
        var zoneMaterials = new Material[Math.Max(maxMaterialId + 1, meta.Materials.Count)];
        foreach (MaterialMeta m in used)
        {
            textures.TryGetValue(TextureFactory.KeyFor(m), out Texture2D? tex);
            tex = fire.Register(m, tex, zoneCode);
            smoke.Register(m, zoneCode);
            rainbows.Register(m, tex, zoneCode);
            portal.Register(m, tex, zoneCode);
            meteorite.Register(m, tex, zoneCode);
            if (PoolBeds.IsPainted(m.Name, zoneCode)) tex = PoolBeds.Plain(tex);
            skylights.Register(m, zoneCode);
            zoneMaterials[m.Id] = WaterSurface.TryCreate(m, tex, zoneCode) ?? LavaSurface.TryCreate(m) ?? SludgeSurface.TryCreate(m, zoneCode) ?? GlassPanes.TryCreate(m, tex, zoneCode) ?? IceBlocks.TryCreate(m, tex) ?? GlassFire.TryCreate(m, zoneCode) ?? MovingFrames.TryCreate(m) ?? (Material)TextureFactory.CreateMaterial(m, tex);
            if (WaterSurface.IsPool(zoneMaterials[m.Id]) && PoolBeds.IsSolid(m.Name))
            {
                var stone = PoolBeds.StoneOf(used, m, zoneCode);
                zoneMaterials[m.Id].SetMeta(PoolBeds.BedMark, TextureFactory.CreateMaterial(stone, PoolBeds.Plain(textures.GetValueOrDefault(TextureFactory.KeyFor(stone)))));
            }
        }
        return zoneMaterials;
    }

    private static Material[] MakeFarMaterials(ZoneCacheMeta meta, Dictionary<string, Texture2D> textures)
    {
        ImageTexture white = TextureFactory.CreateWhiteTexture();
        var farMaterials = new Material[meta.Mob.Materials.Count];
        for (int i = 0; i < meta.Mob.Materials.Count; i++)
        {
            MaterialMeta m = meta.Mob.Materials[i];
            textures.TryGetValue(TextureFactory.KeyFor(m), out Texture2D? tex);
            farMaterials[i] = TextureFactory.CreateFarMobMaterial(m, tex, white);
        }
        return farMaterials;
    }

    /// <summary>
    /// A third-person player at the class guild hall, or at the offset an arrival asks for.
    /// Benchmark mode stays camera-only and deterministic.
    /// </summary>
    private void PlacePlayer(Vector2? spawnOffsetOverride)
    {
        var (meta, map, template, draft, start) = (Meta, Map, NearTemplate, Draft, StartLocation);
        Vector3 focus = new(meta.Focus.X, meta.Focus.Y, meta.Focus.Z);
        float spawnY = map.SampleHeight(focus.X, focus.Z, focus.Y) + 0.6f;
        var spawn = new Vector3(focus.X, spawnY, focus.Z);
        float facingYaw = CameraRig.Yaw + MathF.PI;
        // Resolved on arrivals from elsewhere too, since Gate leads here.
        bool atHome = start != null && EqAssetsIndex.CleanKey(start.ZoneCode) == ZoneCode;
        if (draft != null && (atHome || !spawnOffsetOverride.HasValue))
        {
            (spawn, facingYaw) = atHome ? Home(start!) : (GuildHall(draft.Class), start != null ? GameplaySession.YawOf(start.EqHeading) : facingYaw);
            if (atHome) HomeSpawn = spawn;
        }
        if (spawnOffsetOverride.HasValue)
        {
            float sx = focus.X + spawnOffsetOverride.Value.X;
            float sz = focus.Z + spawnOffsetOverride.Value.Y;
            if (!map.Contains(sx, sz)) { sx = focus.X; sz = focus.Z; }
            spawn = new Vector3(sx, map.SampleHeight(sx, sz, focus.Y) + 0.6f, sz);
            if (start != null) facingYaw = GameplaySession.YawOf(start.EqHeading);
        }
        PlayerSpawn = spawn;
        Player = new PlayerController(meta, LowestCollisionY, draft != null ? _playerTemplate : template, CameraRig, spawn, facingYaw);
        if (draft != null)
        {
            RaceDef raceDef = ClassicCharacterData.GetRace(draft.Race);
            Player.SetRaceSize(raceDef.HeightFeet);
            GD.Print($"EverQuest: player race={raceDef.Name} gender={draft.Gender} model={raceDef.ModelCode(draft.Gender)} face={draft.FaceIndex} height={ClassicHeights.GetHeightMeters(draft.Race):0.00}m template={_playerTemplate.SourcePath}");
        }
        Player.Water = Water;
        Player.Regions = Regions;
        Player.Ladders = Ladder.In(ZoneCode);
        WorldRoot.AddChild(Player);
        CameraRig.Follow(Player);
    }

    /// <summary>Where EverQuest starts a new character, and which way they look.</summary>
    internal (Vector3 Place, float Yaw) Home(StartLocationDef start)
    {
        float yaw = GameplaySession.YawOf(start.EqHeading);
        // The numbers are for the middle of the body, a little above the floor.
        if (Places is { } places && places.ToWorld(start.EqX, start.EqY, start.EqZ) is var at && Map.Contains(at.X, at.Z))
        {
            var place = new Vector3(at.X, ClosestFloor(at.X, at.Z, at.Y - ZonePopulation.StandingUnits * .3048f, 3f) + .1f, at.Z);
            return (place, OpenFacing(place, yaw, ClassicHeights.GetHeightMeters(start.Race)));
        }
        return (GuildHall(start.Class), yaw);
    }

    /// <summary>The hall of a class in this zone, or where EverQuest puts visitors when the zone has none.</summary>
    private Vector3 GuildHall(ClassId profession)
    {
        var focus = new Vector3(Meta.Focus.X, Meta.Focus.Y, Meta.Focus.Z);
        float x = 0f, z = 0f;
        float? floor = null;
        if (ClassicZoneContentDatabase.GetGuildHall(ZoneCode, profession.ToString()) is { } hall)
            ZoneEqPlacement.ResolveHallOffset(hall, Places, focus, out x, out z, out floor);
        // The offsets of a character's home mean nothing in another zone.
        else if ((StartLocation == null || EqAssetsIndex.CleanKey(StartLocation.ZoneCode) != ZoneCode)
            && Game.Content.ZoneExits.SafePoint(EqAssetsIndex.CleanKey(ZoneCode)) is { } safe && Landing(safe) is { } spot) return spot.At;
        else if (StartLocation is { } start) (x, z) = (start.GuildHallOffsetX, start.GuildHallOffsetZ);
        (x, z) = (focus.X + x, focus.Z + z);
        if (!Map.Contains(x, z)) (x, z) = (focus.X, focus.Z);
        return new Vector3(x, (floor is { } hint ? ClosestFloor(x, z, hint - .94f, 2f) : Map.SampleHeight(x, z, focus.Y)) + .6f, z);
    }

    private EqZoneMapper? _places;
    /// <summary>The maps can wait. They fill in when this is done, usually before the loading screen has gone.</summary>
    private void DrawMap(byte[][]? cells)
    {
        var (meta, assets, regions, dir) = (Meta, AssetsRoot, Regions, ZoneCacheReader.ZoneDir(CacheRoot, ZoneCode));
        MapTask = EngineWork.Run(() => ZoneMap.Build(cells ?? ZoneCacheReader.ReadCellFiles(dir, meta), meta, dir, assets, regions));
    }

    /// <summary>The cities inside this zone, such as Kelethin, in the middle of their guild halls. A city that is the zone itself needs no name on it.</summary>
    private List<UI.ZoneMapView.Place> Cities()
    {
        if (Places is not { } places) return [];
        return StartLocationResolver.Everywhere.Where(s => EqAssetsIndex.CleanKey(s.ZoneCode) == ZoneCode && s.CityName.Length > 0
                && !Meta.ZoneName.Contains(s.CityName, StringComparison.OrdinalIgnoreCase) && !s.CityName.Contains(Meta.ZoneName, StringComparison.OrdinalIgnoreCase))
            .GroupBy(s => s.CityName).Select(g =>
            {
                var halls = g.Select(s => places.ToWorld(s.EqX, s.EqY, s.EqZ)).ToList();
                return new UI.ZoneMapView.Place(g.Key, ZoneMap.Flat(halls.Average(h => h.X), halls.Average(h => h.Z)));
            }).ToList();
    }

    /// <summary>EverQuest's own zone at a place. Only a joined zone has more than one.</summary>
    internal string OldZoneAt(Vector3? at) => JoinedZones.Find(ZoneCode) is not { } joined ? ZoneCode
        : at is { } place && Places?.ToEq(place) is { } there ? joined.At(there.X, there.Y).Code : joined.Parts[0].Code;

    internal EqZoneMapper? Places => _places ??= EqZoneMapper.TryLoad(AssetsRoot, ZoneCode, Meta.UnitScale);

    /// <summary>Puts another character into this zone. Only for a zone where nothing lives yet.</summary>
    /// <param name="body">From <see cref="LoadBody"/>.</param>
    internal void ReplacePlayer(CharacterDraft draft, NearMobTemplate? body)
    {
        if (Player != null)
        {
            WorldRoot.RemoveChild(Player);
            Player.QueueFree();
        }
        FreePlayerTemplate();
        (Draft, StartLocation, HomeSpawn, Equipment) = (draft, StartLocationResolver.Get(draft), null, null);
        _playerTemplate = body ?? NearTemplate;
        PlacePlayer(null);
    }

    /// <summary>Shows the zone as this character sees it, before the game itself starts. Later the sight follows its spells and gear.</summary>
    internal void SeeAs(CharacterState who, UI.GameSettings settings) => (Sky.Eyes, Sky.Brightness) = (who.NightSight, settings.BrightnessPercent);

    /// <summary>The same body with another name, deity and attributes.</summary>
    internal void Recast(CharacterDraft draft)
    {
        Draft = draft;
        // Whatever they were shown in was only a preview.
        Equipment?.Refresh(Game.Items.PreviewGear.Model(draft, Game.Items.Outfit.Newcomer));
    }

    /// <summary>Loads a character's model, which takes long enough to be seen as a stutter, on another thread.</summary>
    internal Task<NearMobTemplate?> LoadBody(CharacterDraft draft)
    {
        draft = draft.Clone();
        return EngineWork.Run(() => TryLoadRaceTemplate(draft, AssetsRoot, msg => GD.Print("EverQuest: " + msg)));
    }

    // The create screen keeps the bodies on its sets.
    private bool _sharedBody;

    private void FreePlayerTemplate()
    {
        if (!_sharedBody && _playerTemplate != NearTemplate && GodotObject.IsInstanceValid(_playerTemplate.Template)) _playerTemplate.Template.Free();
    }

    /// <summary>The player's gear when character select has already put it on.</summary>
    internal PlayerEquipmentVisuals? Equipment { get; set; }

    /// <summary>Takes the zone out of the scene without unloading it, or puts it back.</summary>
    internal bool Parked
    {
        get => _parked;
        set
        {
            if (_parked == value) return;
            _parked = value;
            if (value) _host.RemoveChild(WorldRoot);
            else _host.AddChild(WorldRoot);
        }
    }

    /// <summary>The longest stop of the picture while the game started around a character on screen.</summary>
    internal double LongestPartMs { get; private set; }

    private ActorModels? _models;
    private Task? _warming;
    private CancellationTokenSource _leaving = new();

    /// <summary>Loads creature models and game data on another thread, so that entering only has to place them.</summary>
    internal void WarmUp()
    {
        if (_models != null || Draft == null) return;
        var models = _models = new ActorModels(ZoneCode, NearTemplate, AssetsRoot);
        var draft = Draft.Clone();
        _warming = EngineWork.Run(() =>
        {
            try
            {
                var someone = new Game.Characters.CharacterState(draft);
                CampCheck.Game.Combat.ProgressionHelper.LearnAutoAbilities(someone);
                Game.Items.StartingGear.Dress(someone);
                var zone = ZonePopulation.Merge(ZoneCode, Meta.ZoneName, ClassicZoneContentDatabase.GetZone(ZoneCode));
                if (zone != null) Pace.Share("warming", () => { models.Warm(zone.Npcs.ToArray(), CancellationTokenSource.CreateLinkedTokenSource(_leaving.Token, EngineWork.Closing).Token); return true; });
            }
            // Entering loads whatever is missing and reports what is wrong with it.
            catch (Exception ex) { GD.PushWarning($"EverQuest: {ZoneCode} was not loaded ahead: {ex.Message}"); }
        });
    }

    /// <summary>True once <see cref="WarmUp"/> has nothing left to load.</summary>
    internal bool Warmed => _warming is not { IsCompleted: false };

    /// <summary>Ends the loading ahead.</summary>
    internal void StopWarming() => _leaving.Cancel();

    /// <summary>The models loaded so far. The caller frees them.</summary>
    internal ActorModels TakeModels()
    {
        var models = _models ?? new ActorModels(ZoneCode, NearTemplate, AssetsRoot);
        (_models, _warming) = (null, null);
        return models;
    }

    private bool _parked;
    private Node _host = null!;
    private NearMobTemplate _playerTemplate = null!;
    private HashSet<Node> _scenery = null!;

    /// <summary>What <see cref="PopulateAsync"/> and the gameplay session put into the zone: creatures, doors, boats and the like.</summary>
    internal IEnumerable<Node> Living => WorldRoot.GetChildren().Where(n => n != Player && !_scenery.Contains(n));

    /// <summary>Removes everything <see cref="PopulateAsync"/> and the gameplay session added. The zone stays loaded.</summary>
    internal void Depopulate() => _ = Empty(true);

    /// <param name="stays">False when the zone goes too, so the next one who comes here needs nothing ready.</param>
    private Task Empty(bool stays, bool later = false)
    {
        var gone = new List<Node>();
        // Its windows go a few at a time, so nothing that the server says may still reach it.
        Gameplay?.GoOffline();
        if (Gameplay != null) gone.Add(Gameplay);
        if (Hud != null) gone.Add(Hud);
        (Gameplay, Hud, Mobs, Equipment) = (null, null!, null!, null);
        foreach (Node child in WorldRoot.GetChildren())
        {
            if (_scenery.Contains(child)) continue;
            if (child is Node3D shown) shown.Visible = false;
            // The player makes room for the next one. The other frees the shared model, which is checked below.
            if (child == Player || child is MobManager) { WorldRoot.RemoveChild(child); child.QueueFree(); }
            else gone.Add(child);
        }
        foreach (var node in gone)
        {
            _scenery.Add(node);
            node.ProcessMode = Node.ProcessModeEnum.Disabled;
            foreach (var layer in node.GetChildren().Append(node).OfType<CanvasLayer>()) layer.Visible = false;
        }
        var clearing = ClearAwayAsync(gone, later);
        Player = null;
        if (!stays) return clearing;
        // The creatures took their shared model with them.
        if (!GodotObject.IsInstanceValid(NearTemplate.Template))
        {
            bool shared = _playerTemplate == NearTemplate;
            NearTemplate = NearMobTemplate.Load(Meta.Mob, AssetsRoot, msg => GD.Print("EverQuest: " + msg));
            if (shared) _playerTemplate = NearTemplate;
        }
        return clearing;
    }

    private const int FramesFirst = 6;

    /// <summary>Frees a few nodes each frame. A crowded zone takes a quarter of a second to take apart, which would show.</summary>
    /// <param name="later">Leaves the first frames in the next zone alone. They have enough to do.</param>
    private async Task ClearAwayAsync(List<Node> roots, bool later = false)
    {
        for (int i = 0; later && i < FramesFirst; i++) await NextFrame(_host);
        var clock = Stopwatch.StartNew();
        foreach (var root in roots)
            foreach (Node node in root.GetChildren().Append(root))
            {
                // The whole zone may have been freed meanwhile.
                if (GodotObject.IsInstanceValid(node)) Pace.Step("free " + node.Name, node.Free);
                if (clock.Elapsed.TotalMilliseconds < 3) continue;
                await NextFrame(_host);
                clock.Restart();
            }
        foreach (var root in roots) _scenery.Remove(root);
    }

    private ArrayMesh _farMesh = null!;
    private Task? _filling;

    /// <summary>Makes creatures and windows for a zone that the player may enter soon. Nothing of it is in the scene before <see cref="PopulateAsync"/>.</summary>
    internal Task FillAheadAsync(CampCheckApp host, CmdLineOptions opts, Game.CharacterSave save) => _filling ??= BuildLivingAsync(host, opts, false, true, save);

    /// <summary>Everything that <see cref="PopulateAsync"/> then puts into the scene.</summary>
    private async Task BuildLivingAsync(CampCheckApp host, CmdLineOptions opts, bool benchmarkMode, bool entering, Game.CharacterSave? save)
    {
        if (_warming != null) await _warming;
        double warmed = _loadClock.Elapsed.TotalMilliseconds;
        var (meta, map, template, draft, start) = (Meta, Map, NearTemplate, Draft, StartLocation);
        Vector3 focus = new(meta.Focus.X, meta.Focus.Y, meta.Focus.Z);
        // Gameplay overlays and classic character session exist only when a draft was confirmed in the main menu.
        if (!benchmarkMode && draft != null && start != null)
            Gameplay = new GameplaySession(host, this, opts, draft, start, StartZoneFallback, ZoneNotice) { Entering = entering };
        bool Build()
        {
            // Gameplay sessions contain only the zone's own population; the benchmark stress-mob field is
            // disabled there (benchmark mode and the legacy self-test session keep --mobs stress mobs).
            int simMobCount = Gameplay != null ? 0 : opts.Mobs;
            Simulation = new MobSimulation(simMobCount, new System.Numerics.Vector3(focus.X, 0f, focus.Z), focus.Y, map);
            Mobs = new MobManager(Simulation, opts, CameraRig, meta, _farMesh, template);
            Hud = new Hud(meta, this, Cities(), Simulation, opts, benchmarkMode, 0);
            Pace.Share("gameplay", () => { Gameplay?.Prepare(save); return true; });
            return true;
        }
        // Never on the main thread: parts of this run side by side and need the main thread to answer the engine.
        await EngineWork.Run(() => Hurry != null ? Pace.Gently(Build, Hurry) : Build());
        if (entering) GD.Print($"EverQuest: {ZoneCode} made: models after {warmed:0} ms, all after {_loadClock.Elapsed.TotalMilliseconds:0} ms; {Pace.TakeShares()}");
    }

    /// <summary>Set while the zone loads ahead: whether somebody waits for it now.</summary>
    internal Func<bool>? Hurry { get; set; }
    private double _startedAt;
    private Stopwatch _loadClock = null!;

    /// <summary>Small parts share a frame until they have taken this long.</summary>
    private const double PartsMs = 8;

    /// <summary>Adds everything that lives: creatures, the HUD and the gameplay session.</summary>
    /// <param name="arrival">Set when the zone is already on screen. Then the work is done on another thread and in small parts.</param>
    internal async Task PopulateAsync(CampCheckApp host, CmdLineOptions opts, bool benchmarkMode, LoadingScreen? loading, Arrival? arrival = null)
    {
        LongestPartMs = 0;
        if (arrival != null) _loadClock.Restart();
        // What was made ahead was made for the spot where the player was expected.
        bool ahead = _filling != null;
        await (_filling ?? BuildLivingAsync(host, opts, benchmarkMode, arrival != null, arrival?.Save));
        if (ahead) Gameplay?.ComeFrom();
        double built = _loadClock.Elapsed.TotalMilliseconds;
        if (arrival?.Entered is { } entered) { await entered; built = _loadClock.Elapsed.TotalMilliseconds; }
        double work = 0, inFrame = 0;
        var meta = Meta;
        int parts = 0;
        var slowest = new List<(double Ms, string Part)>();

        IEnumerable<string> Parts()
        {
            WorldRoot.AddChild(Mobs);
            host.AddChild(Hud);
            Hud.SetMobManager(Mobs);
            yield return "hud";
            if (Gameplay == null) yield break;
            Gameplay.WindowsLater = arrival?.AtOnce == true;
            host.AddChild(Gameplay);
            if (arrival != null) Gameplay.Actors.Attached += arrival.Creature;
            foreach (string part in Gameplay.Attach()) yield return part;
            if (arrival == null) yield break;
            foreach (string part in arrival.Begin()) yield return part;
        }
        var clock = Stopwatch.StartNew();
        foreach (string part in Parts())
        {
            if (arrival == null) continue;
            arrival.Added();
            LongestPartMs = Math.Max(LongestPartMs, clock.Elapsed.TotalMilliseconds);
            work += clock.Elapsed.TotalMilliseconds;
            parts++;
            if (clock.Elapsed.TotalMilliseconds > 8) slowest.Add((clock.Elapsed.TotalMilliseconds, part));
            Pace.Mark("after " + part);
            inFrame += clock.Elapsed.TotalMilliseconds;
            if (!arrival.AtOnce && inFrame >= PartsMs) { await NextFrame(host); inFrame = 0; }
            clock.Restart();
        }
        if (Gameplay != null) Gameplay.WindowsLater = false;

        if (arrival != null)
            GD.Print($"EverQuest: {ZoneCode} filled: {(ahead ? "made ahead" : "prepared")}, waited {built:0} ms, {parts} parts {_loadClock.Elapsed.TotalMilliseconds - built:0} ms, of which work {work:0} ms; " +
                string.Join(", ", slowest.OrderByDescending(s => s.Ms).Take(6).Select(s => $"{s.Part} {s.Ms:0}")));

        // Let the first frame (including UI layout and first draw) complete before stopping the load timer.
        await NextFrame(host);
        if (!DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase))
        {
            await Task.WhenAny(WaitPostDraw(host), WaitTimeout(host, 2.0));
        }
        else
        {
            await NextFrame(host);
        }

        _loadClock.Stop();
        LoadWorkSeconds = _loadClock.Elapsed.TotalSeconds;
        // Gate metric: engine start to fully ready rendered scene (engine init + load + first presented frame).
        double sinceEngineStart = Math.Max(_startedAt, Time.GetTicksMsec() / 1000.0);
        LoadSeconds = arrival != null ? _loadClock.Elapsed.TotalSeconds : Math.Max(_loadClock.Elapsed.TotalSeconds, sinceEngineStart);
        Hud.SetLoadSeconds(LoadSeconds);
        loading?.SetStatus("Ready", 1.0, $"Loaded in {LoadSeconds:0.00} s");
        GD.Print($"CAMP_CHECK_LOAD_OK zone={ZoneCode} cells={meta.Cells.Count} blocks={Zone.BlockCount} pieces={Zone.DrawCount} " +
                 $"zoneSpan={meta.Bounds.MaxX - meta.Bounds.MinX:0}x{meta.Bounds.MaxZ - meta.Bounds.MinZ:0}m unitScale={meta.UnitScale:0.0000} " +
                 $"mobs={Mobs.TotalMobs} near={Mobs.NearCount} far={Mobs.FarCount} " +
                 $"load={LoadSeconds.ToString("0.000", CultureInfo.InvariantCulture)}s " +
                 $"loadWork={LoadWorkSeconds.ToString("0.000", CultureInfo.InvariantCulture)}s " +
                 $"shapes={BodyShape.ReadSoFar.Seconds.ToString("0.000", CultureInfo.InvariantCulture)}s/{BodyShape.ReadSoFar.Meshes} " +
                 $"cacheRead={CacheReadMs:0}ms meshBuild={MeshBuildMs:0}ms nearMob={NearMobLoadMs:0}ms " +
                 $"textures={TextureCount} fallback={TextureFallbackCount} nearCache={NearMobFromSceneCache} " +
                 $"player={(Player != null ? "on" : "off")} gameplay={(Gameplay != null ? "on" : "off")}");
    }

    private static NearMobTemplate? TryLoadRaceTemplate(CharacterDraft draft, string assetsRoot, Action<string> log)
    {
        try
        {
            RaceDef raceDef = ClassicCharacterData.GetRace(draft.Race);
            string code = raceDef.ModelCode(draft.Gender).Trim().ToLowerInvariant();
            EqRaceModelInfo? info = EqRaceModels.Resolve(assetsRoot, code, log);
            if (info == null || string.IsNullOrWhiteSpace(info.ModelPath) || !File.Exists(info.ModelPath))
            {
                log($"race model '{code}' is not in the local EQ asset index; using the zone mob template for the player.");
                return null;
            }
            log($"player race model {code} ({draft.Gender}) loaded from {info.ModelPath} ({info.Source}), face {draft.FaceIndex}");
            return NearMobTemplate.LoadRace(info, raceDef.Name, ClassicHeights.GetHeightMeters(draft.Race), assetsRoot, draft.FaceIndex, log);
        }
        catch (Exception ex)
        {
            log($"race model load failed ({ex.Message}); using the zone mob template for the player.");
            return null;
        }
    }

    /// <summary>Frees this session's world, HUD and gameplay overlays before a zone change rebuilds them.</summary>
    public void DisposeWorld()
    {
        Gameplay?.QueueFree();
        Gameplay = null;
        Hud?.QueueFree();
        if (_parked) FreePlayerTemplate();
        StopWarming();
        // MobManager frees the shared model once there are mobs. Creatures that still load may be copying it.
        var shared = Mobs == null ? NearTemplate?.Template : null;
        if (_models is { } unused) _warming!.ContinueWith(_ => { unused.Free(); if (GodotObject.IsInstanceValid(shared)) shared!.QueueFree(); });
        else if (GodotObject.IsInstanceValid(shared)) shared!.QueueFree();
        WorldRoot?.QueueFree();
    }

    private void BuildCollision(float[] collisionFloats)
    {
        LowestCollisionY = Meta.Bounds.MinY;
        if (collisionFloats.Length < 9)
        {
            CollisionFaceCount = 0;
            return;
        }
        int vectorCount = collisionFloats.Length / 3;
        var faces = new Vector3[vectorCount];
        LowestCollisionY = collisionFloats[1];
        for (int i = 0; i < vectorCount; i++)
        {
            faces[i] = new Vector3(collisionFloats[i * 3], collisionFloats[i * 3 + 1], collisionFloats[i * 3 + 2]);
            LowestCollisionY = Math.Min(LowestCollisionY, faces[i].Y);
        }
        SetFloor(faces, IndexFloor(faces));
        (var body, CollisionShape) = SolidBody(faces);
        WorldRoot.AddChild(body);
    }

    private static (StaticBody3D, ConcavePolygonShape3D) SolidBody(Vector3[] faces)
    {
        var shape = new ConcavePolygonShape3D { BackfaceCollision = true };
        shape.SetFaces(faces);
        // Mask 3 also covers the player's layer 2, so collision works from both bodies' point of view.
        var body = new StaticBody3D { Name = "ZoneCollision", CollisionLayer = 1, CollisionMask = 3 };
        var shapeNode = new CollisionShape3D { Name = "CollisionShape", Shape = shape };
        body.AddChild(shapeNode);
        return (body, shape);
    }

    /// <summary>
    /// Returns the collision floor height at (x, z) nearest to the hint height: the highest triangle under
    /// the point inside [hintY - below, hintY + above]. This keeps Kelethin NPCs on the platform at their EQ
    /// height instead of snapping to the map grid's highest surface (which can be the tree canopy above).
    /// Falls back to the map height grid when no collision triangle matches the window.
    /// </summary>
    public float SampleFloorNear(float x, float z, float hintY, float below, float above, float fallback)
    {
        Vector3[]? faces = _collisionFaces;
        if (faces == null || faces.Length < 3 || float.IsNaN(hintY)) return Map.SampleHeight(x, z, fallback);
        FloorSamples++;
        if (!_floorGrid.TryGetValue((Cell(x), Cell(z)), out var candidates)) return Map.SampleHeight(x, z, fallback);
        FloorCandidates += candidates.Count;
        return SampleTriangles(faces, candidates, x, z, hintY, below, above, fallback);
    }

    internal bool CheckFloorIndex()
    {
        var faces = _collisionFaces!;
        var all = Enumerable.Range(0, faces.Length / 3).Select(i => 3 * i).ToList();
        for (int k = 0; k < 40; k++)
        {
            int i = all[k * all.Count / 40];
            var p = (faces[i] + faces[i + 1] + faces[i + 2]) / 3f;
            if (k % 4 == 0) p.X = Cell(p.X) * 12f;
            if (SampleFloorNear(p.X,p.Z,p.Y,10,8,p.Y) != SampleTriangles(faces,all,p.X,p.Z,p.Y,10,8,p.Y))
                return false;
        }
        return true;
    }

    internal float ClosestFloor(float x, float z, float hint, float tolerance, float? missing = null)
    {
        if (_collisionFaces == null || !_floorGrid.TryGetValue((Cell(x), Cell(z)), out var candidates))
            return missing ?? hint;
        return SampleTriangles(_collisionFaces, candidates, x, z, hint, tolerance, tolerance, missing ?? hint, true);
    }

    /// <summary>
    /// A place that was saved before the ground was rounded can lie up to 2.5 m under it now. Gives the floor above such a place,
    /// and otherwise the place itself.
    /// </summary>
    internal Vector3 AboveNewGround(Vector3 feet)
        => OutdoorZones.HasRoundedGround(ZoneCode) && float.IsNaN(ClosestFloor(feet.X, feet.Z, feet.Y, .3f, float.NaN))
            && ClosestFloor(feet.X, feet.Z, feet.Y, 2.6f, float.NaN) is var floor && floor > feet.Y ? feet with { Y = floor } : feet;

    private ZoneTrunks.Trunk[]? _trunks;

    /// <summary>The trees whose trunks EverQuest left open.</summary>
    internal ZoneTrunks.Trunk[] Trunks => _trunks ??= ZoneTrunks.In(ZoneCacheReader.ZoneDir(CacheRoot, ZoneCode), Meta);

    /// <summary>Whether a place is inside one of those trunks, where nobody could get out.</summary>
    internal bool IsInTrunk(Vector3 feet) => TrunkAt(feet) != null;

    internal ZoneTrunks.Trunk? TrunkAt(Vector3 feet)
    {
        foreach (var trunk in Trunks)
        {
            float x = feet.X - trunk.Middle.X, z = feet.Z - trunk.Middle.Y, wide = trunk.Radius + .2f;
            if (trunk.Radius > 0f && x * x + z * z < wide * wide && feet.Y + 1.5f > trunk.Low && feet.Y < trunk.High) return trunk;
        }
        return null;
    }

    /// <summary>The closest ground beside a trunk for a place inside it, such as one saved before the trees were solid. Otherwise the place itself.</summary>
    internal Vector3 OutOfTrunk(Vector3 feet)
    {
        if (TrunkAt(feet) is not { } trunk) return feet;
        float away = MathF.Atan2(feet.Z - trunk.Middle.Y, feet.X - trunk.Middle.X);
        // Trees on a cliff have no footing close to their own height. Then the closest open ground has to do.
        foreach (bool cliff in new[] { false, true })
            for (float room = .8f; room < (cliff ? 30f : 12f); room += 1.2f)
                for (int i = 0; i < 16; i++)
                {
                    float angle = away + (i + 1) / 2 * MathF.Tau / 16f * (i % 2 == 0 ? 1f : -1f);
                    float x = trunk.Middle.X + MathF.Cos(angle) * (trunk.Radius + room), z = trunk.Middle.Y + MathF.Sin(angle) * (trunk.Radius + room);
                    float floor = cliff ? OpenGround(x, z) : ClosestFloor(x, z, feet.Y, room < 3f ? 3f : 6f, float.NaN);
                    if (!float.IsNaN(floor) && TrunkAt(new Vector3(x, floor, z)) == null) return new Vector3(x, floor, z);
                }
        return feet;
    }

    /// <summary>Like ClosestFloor, but steep roofs and slopes count too. NaN when there is nothing.</summary>
    internal float ClosestSlope(float x, float z, float hint, float tolerance)
        => _collisionFaces != null && _floorGrid.TryGetValue((Cell(x), Cell(z)), out var candidates)
            ? SampleTriangles(_collisionFaces, candidates, x, z, hint, tolerance, tolerance, float.NaN, true, .05f) : float.NaN;

    /// <summary>The highest floor from "below" meters under a point to "above" meters over it.</summary>
    internal float HighestFloor(float x, float z, float y, float below, float above)
        => _collisionFaces != null && _floorGrid.TryGetValue((Cell(x), Cell(z)), out var candidates)
            ? SampleTriangles(_collisionFaces, candidates, x, z, y + above, below + above, 0f, float.NaN, true) : float.NaN;

    private float SampleTriangles(Vector3[] faces, List<int> candidates, float x, float z,
        float hintY, float below, float above, float fallback, bool nearest = false, float flatness = .2f)
    {
        float minY = hintY - MathF.Max(0.1f, below);
        float maxY = hintY + MathF.Max(0.1f, above);
        float best = float.NegativeInfinity;
        foreach (int i in candidates)
        {
            Vector3 a = faces[i], b = faces[i + 1], c = faces[i + 2];
            if (x < MathF.Min(a.X, MathF.Min(b.X, c.X)) - 0.02f || x > MathF.Max(a.X, MathF.Max(b.X, c.X)) + 0.02f) continue;
            if (z < MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) - 0.02f || z > MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) + 0.02f) continue;
            if (MathF.Max(a.Y, MathF.Max(b.Y, c.Y)) < minY || MathF.Min(a.Y, MathF.Min(b.Y, c.Y)) > maxY) continue;
            float denom = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z);
            if (MathF.Abs(denom) < 1e-9f) continue;
            float w1 = ((b.Z - c.Z) * (x - c.X) + (c.X - b.X) * (z - c.Z)) / denom;
            float w2 = ((c.Z - a.Z) * (x - c.X) + (a.X - c.X) * (z - c.Z)) / denom;
            float w3 = 1f - w1 - w2;
            if (w1 < -0.001f || w2 < -0.001f || w3 < -0.001f) continue;
            float y = w1 * a.Y + w2 * b.Y + w3 * c.Y;
            if (y < minY || y > maxY) continue;
            if (nearest)
            {
                Vector3 normal = (b-a).Cross(c-a);
                if (normal.Y * normal.Y < flatness * normal.LengthSquared()) continue;
                if (MathF.Abs(y-hintY) < MathF.Abs(best-hintY)) best = y;
            }
            else if (y > best) best = y;
        }
        if (best > float.NegativeInfinity) return best;
        if (nearest) return fallback;
        return Map.SampleHeight(x, z, fallback);
    }

    /// <summary>Called every frame by CampCheckApp._Process.</summary>
    public void Process(double delta)
    {
        float dt = (float)Math.Min(delta, 0.1);
        _tickAccum += dt;
        int steps = 0;
        while (_tickAccum >= TickStep && steps < 4)
        {
            Simulation.Tick(TickStep);
            _tickAccum -= TickStep;
            steps++;
        }
        if (steps == 4) _tickAccum = 0;

        Pace.Lap("simulation");
        ulong start = Time.GetTicksUsec();
        Gameplay?.Tick(dt);
        Pace.Lap("hud");
        double tickMs = (Time.GetTicksUsec() - start) / 1000.0;
        Mobs.Advance(dt);
        Pace.Lap("mobs");

        if (!_warnedNoAnimation && Mobs.NearCount > 0 && Mobs.NearAnimationCount == 0)
        {
            _warnedNoAnimation = true;
            GD.PushWarning("EverQuest: near mobs spawned without an AnimationPlayer; the converted mob glTF has no animation.");
        }

        int draws = (int)Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame);
        if (Gameplay != null) Gameplay.Telemetry.Sample(delta, tickMs, Gameplay.ActorSyncMs, draws);
        int primitives = (int)Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame);
        double fps = Engine.GetFramesPerSecond();
        if (Player != null) Hud.SetPlayer(Player.GlobalPosition, Player.FacingYaw);
        Hud.SetLive(fps, Mobs.NearCount, Mobs.FarCount, draws, primitives,
            CameraRig.Camera.GlobalPosition, CameraRig.Yaw, CameraRig.Target);
    }

    public void HandleInput(InputEvent @event)
    {
        // Per-frame camera input is polled by CameraRig; HUD toggles are handled in Hud._UnhandledInput.
    }
}

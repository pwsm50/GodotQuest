using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>A new character ready to be shown: body, starting clothes, and the camera's place in front of them.</summary>
internal sealed record Cast(CharacterDraft Draft, WorldSession World, NearMobTemplate Body, PlayerController Player, PlayerEquipmentVisuals Equipment, float Facing, CharacterShot.Pose Front)
{
    internal void Free()
    {
        if (GodotObject.IsInstanceValid(Player)) Player.Free();
        if (GodotObject.IsInstanceValid(Body.Template)) Body.Template.Free();
    }
}

// The small sets of the create character screen: only what is close to a starting place, with mist around it. They are built
// completely on other threads, so showing one takes a single frame. Entering loads the rest of the zone into the same session.
public sealed partial class WorldSession
{
    /// <summary>What is cut out of the zone around a starting place, and around the far end of a wormhole. The mist is closed a little before it ends.</summary>
    private const float SetMeters = 50f, ArrivalMeters = 64f, MistMargin = 4f;

    /// <summary>The shapes of a whole zone in memory, from which sets are cut.</summary>
    private sealed record Source(ZoneCacheMeta Meta, string Dir, List<MeshSurfaceData>[] Cells, Vector3[] Collision);

    /// <summary>Everything a set lacks to be the zone.</summary>
    private sealed record Rest(MapFileData Map, Vector3[] Faces, Dictionary<(int, int), List<int>> Grid, StaticBody3D? Body, ConcavePolygonShape3D? Shape,
        ZoneRenderer Zone, FireVolumes Fire, Node3D Fires, SmokeVolumes Smoke, Node3D Smokes, RainbowVolumes Rainbows, Node3D Bows, ArrayMesh Far, NearMobTemplate Near, ZoneRegions? Regions, int Textures, int Missing);

    private Vector3[]? _setFaces;
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(Vector3, float), CharacterShot.Pose> _fronts = new();
    private List<Node> _setNodes = new();
    private Task<Rest>? _rest;

    /// <summary>True while only the surroundings of the starting place are there.</summary>
    internal bool IsSet { get; private set; }
    internal Mist? Mist { get; private set; }

    internal static string PlaceKey(StartLocationDef start) => $"{EqAssetsIndex.CleanKey(start.ZoneCode)} {start.EqX} {start.EqY} {start.EqZ}";

    /// <summary>A set as it is cut out of a zone, before anything of it is made for the graphics card.</summary>
    /// <param name="Light">How much open sky is above the place, up to 1.</param>
    private sealed record Piece(List<MeshSurfaceData>[] Cells, Vector3[] Faces, float LowestCollisionY, float Light);

    /// <summary>
    /// The sets around the starting places of one zone. Each is made when it is first asked for. What was cut out of the zone is
    /// kept beside its converted files, so that later only this small piece is read and not the whole zone.
    /// For other threads than the main one.
    /// </summary>
    internal sealed class Starts(Node host, CmdLineOptions opts, string code, IReadOnlyList<StartLocationDef> starts)
    {
        // Goes up when a piece comes out differently.
        private const int Version = 1;

        private readonly object _gate = new();
        private readonly Dictionary<string, WorldSession> _made = new();
        private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.Ordinal);
        private readonly string _cacheRoot = EqAssetsIndex.ResolveCacheRoot(opts.Cache), _assetsRoot = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        private ZoneCacheMeta? _meta;
        private EqZoneMapper? _places;

        internal List<WorldSession> Made { get { lock (_gate) return [.. _made.Values]; } }

        internal WorldSession Get(StartLocationDef start)
        {
            string key = PlaceKey(start);
            lock (_gate)
            {
                if (_made.TryGetValue(key, out var known)) return known;
                string dir = ZoneCacheReader.ZoneDir(_cacheRoot, code);
                _meta ??= ZoneCacheReader.LoadMeta(_cacheRoot, code);
                _places ??= EqZoneMapper.TryLoad(_assetsRoot, code, _meta.UnitScale) ?? throw new InvalidDataException($"{code} has no coordinates.");
                var piece = Read(FileOf(dir, start), dir) ?? CutAll(dir, start);
                return _made[key] = Build(host, opts, _meta, dir, piece, SetMeters, _textures, Middle(start), start, _cacheRoot, _assetsRoot, null, _places);
            }
        }

        private Vector3 Middle(StartLocationDef start) => _places!.ToWorld(start.EqX, start.EqY, start.EqZ);

        private static string FileOf(string dir, StartLocationDef start)
            => Path.Combine(dir, "starts", FormattableString.Invariant($"{start.EqX}_{start.EqY}_{start.EqZ}.bin"));

        /// <summary>Changes when the zone is converted anew.</summary>
        private static (long, long) Stamp(string dir) => new FileInfo(Path.Combine(dir, CacheFormat.ZoneMetaFileName)) is var file ? (file.Length, file.LastWriteTimeUtc.Ticks) : default;

        /// <summary>Reads the whole zone once and cuts out all of its starting places.</summary>
        private Piece CutAll(string dir, StartLocationDef wanted)
        {
            var bytes = ZoneCacheReader.ReadCellFiles(dir, _meta!);
            var cells = new List<MeshSurfaceData>[bytes.Length];
            for (int i = 0; i < bytes.Length; i++) cells[i] = ZoneCacheReader.Surfaces(bytes[i]);
            var collision = Points(ZoneCacheReader.LoadCollision(dir, _meta!));
            float lowest = collision.Length > 0 ? collision.Min(p => p.Y) : _meta!.Bounds.MinY;
            Piece? found = null;
            foreach (var start in starts.DistinctBy(PlaceKey))
            {
                var middle = Middle(start);
                var piece = new Piece([.. cells.Select(c => c.Select(s => Cut(s, middle, SetMeters)).OfType<MeshSurfaceData>().ToList())],
                    Cut(collision, middle, SetMeters), lowest, Openness(Cut(collision, middle, 64f), middle));
                Write(FileOf(dir, start), dir, piece);
                if (PlaceKey(start) == PlaceKey(wanted)) found = piece;
            }
            return found!;
        }

        private static void Write(string file, string dir, Piece piece)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                // Two programs may do this at once, and nobody may read half a file.
                string draft = $"{file}.{System.Environment.ProcessId}.tmp";
                using (var stream = File.Create(draft))
                using (var to = new BinaryWriter(stream))
                {
                    var (length, changed) = Stamp(dir);
                    to.Write(Version);
                    to.Write(SetMeters);
                    to.Write(length);
                    to.Write(changed);
                    to.Write(piece.LowestCollisionY);
                    to.Write(piece.Light);
                    to.Write(piece.Faces.Length);
                    to.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(piece.Faces.AsSpan()));
                    to.Write(piece.Cells.Length);
                    for (int i = 0; i < piece.Cells.Length; i++)
                    {
                        if (piece.Cells[i].Count == 0) continue;
                        using var cell = new MemoryStream();
                        ZoneBinary.WriteCell(cell, [new MeshLodData { Surfaces = piece.Cells[i] }]);
                        to.Write(i);
                        to.Write((int)cell.Length);
                        to.Write(cell.GetBuffer(), 0, (int)cell.Length);
                    }
                    to.Write(-1);
                }
                File.Move(draft, file, true);
            }
            // Then it is cut again next time.
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"EverQuest: {Path.GetFileName(file)} was not kept: {ex.Message}"); }
        }

        private static Piece? Read(string file, string dir)
        {
            if (!File.Exists(file)) return null;
            try
            {
                using var from = new BinaryReader(new MemoryStream(File.ReadAllBytes(file)));
                var (length, changed) = Stamp(dir);
                if (from.ReadInt32() != Version || from.ReadSingle() != SetMeters || from.ReadInt64() != length || from.ReadInt64() != changed) return null;
                float lowest = from.ReadSingle(), light = from.ReadSingle();
                var faces = new Vector3[from.ReadInt32()];
                from.BaseStream.ReadExactly(System.Runtime.InteropServices.MemoryMarshal.AsBytes(faces.AsSpan()));
                var cells = new List<MeshSurfaceData>[from.ReadInt32()];
                for (int i = 0; i < cells.Length; i++) cells[i] = [];
                for (int i = from.ReadInt32(); i >= 0; i = from.ReadInt32()) cells[i] = ZoneCacheReader.Surfaces(from.ReadBytes(from.ReadInt32()));
                return new Piece(cells, faces, lowest, light);
            }
            catch (Exception ex)
            {
                GD.PushWarning($"EverQuest: {Path.GetFileName(file)} is damaged and made anew: {ex.Message}");
                return null;
            }
        }
    }

    private static WorldSession MakeSet(Node host, CmdLineOptions opts, Source source, Dictionary<string, Texture2D> textures, Vector3 middle, StartLocationDef start, string cacheRoot, string assetsRoot, Ground ground)
    {
        var cells = source.Cells.Select(c => c.Select(s => Cut(s, middle, ArrivalMeters)).OfType<MeshSurfaceData>().ToList()).ToArray();
        float lowest = source.Collision.Length > 0 ? source.Collision.Min(p => p.Y) : source.Meta.Bounds.MinY;
        var piece = new Piece(cells, ground.Faces, lowest, Openness(Cut(source.Collision, middle, 64f), middle));
        return Build(host, opts, source.Meta, source.Dir, piece, ArrivalMeters, textures, middle, start, cacheRoot, assetsRoot, ground, null);
    }

    private static WorldSession Build(Node host, CmdLineOptions opts, ZoneCacheMeta meta, string dir, Piece piece, float meters, Dictionary<string, Texture2D> textures, Vector3 middle, StartLocationDef start,
        string cacheRoot, string assetsRoot, Ground? ground, EqZoneMapper? places)
    {
        var cells = piece.Cells;
        var used = cells.SelectMany(c => c).Select(s => s.MaterialId).ToHashSet();
        var materials = meta.Materials.Where(m => used.Contains(m.Id)).ToList();
        var images = TextureFactory.LoadImages(TextureFactory.BuildJobs(materials, dir).Where(j => !textures.ContainsKey(j.Key)).ToList(), 1);
        foreach (var (key, texture) in TextureFactory.CreateTextures(images)) textures[key] = texture;

        EngineWork.StopIfClosing();
        var bounds = meta.Bounds;
        var session = new WorldSession
        {
            Meta = meta, ZoneCode = EqAssetsIndex.CleanKey(meta.ZoneCode), CacheRoot = cacheRoot, AssetsRoot = assetsRoot, StartLocation = start, IsSet = true,
            // Enough to know what lies in the zone. The heights come with the rest.
            Map = ground?.Map ?? new MapFileData { MinX = bounds.MinX, MaxX = bounds.MaxX, MinZ = bounds.MinZ, MaxZ = bounds.MaxZ },
            _ground = ground, _places = places, Regions = ground?.Regions,
            _host = host, _parked = true, _loadClock = System.Diagnostics.Stopwatch.StartNew(), _sharedBody = true,
            WorldRoot = new Node3D { Name = "World" },
        };
        session.WorldRoot.TreeExiting += () => { if (!session._parked) session.FreePlayerTemplate(); };
        session.Sky = EnvironmentBuilder.Build(session.WorldRoot, session.ZoneCode, opts.Shadows);

        EngineWork.StopIfClosing();
        (session.Fire, session.Smoke, session.Rainbows) = (new FireVolumes(), new SmokeVolumes(), new RainbowVolumes());
        var portal = new FearPortal();
        var meteorite = new Meteorite();
        var skylights = new Skylights();
        var orb = new CrystalOrb(meta, session.ZoneCode);
        var wards = new WardCrystals(meta, session.ZoneCode);
        var painted = MakeMaterials(meta, materials, textures, session.Fire, session.Smoke, session.Rainbows, portal, meteorite, skylights, session.ZoneCode);
        session.Zone = new ZoneRenderer { Name = "Zone" };
        session.Zone.Build(ZoneCacheReader.BuildBlocks(cells, dir, meta, painted, out int undersides, out var walls, s => session.Fire.Take(s) || session.Smoke.Take(s) || session.Rainbows.Take(s) || portal.Take(s) || meteorite.Take(s) || skylights.Take(s) || orb.Take(s) || wards.Take(s)), undersides, walls);
        portal.Hang(session.Zone);
        meteorite.Hang(session.Zone);
        skylights.Hang(session.Zone);
        orb.Hang(session.Zone);
        wards.Hang(session.Zone);
        SkyDraft.Hang(session.Zone, session.ZoneCode, assetsRoot, meta.UnitScale);
        PortalCircles.Hang(session.Zone, session.ZoneCode, assetsRoot, meta.UnitScale);
        EngineWork.StopIfClosing();
        session.Fire.Solve();
        session.Smoke.Solve();
        session.Rainbows.Solve();

        EngineWork.StopIfClosing();
        var faces = piece.Faces;
        session.LowestCollisionY = piece.LowestCollisionY;
        session.SetFloor(faces, ground?.Grid ?? IndexFloor(faces, new Rect2(middle.X - meters, middle.Z - meters, meters * 2f, meters * 2f)));
        session._setFaces = ground == null ? faces : null;
        var (body, shape) = ground == null ? SolidBody(faces) : SolidParts(faces);
        session.CollisionShape = shape;
        session._setNodes = [session.Zone, session.Fire.Build(session.Zone.Walls), session.Smoke.Build(), session.Rainbows.Build(), body];
        foreach (var node in session._setNodes) session.WorldRoot.AddChild(node);

        EngineWork.StopIfClosing();
        session.CameraRig = new CameraRig(session.Map, middle, false);
        session.WorldRoot.AddChild(session.CameraRig);
        var place = ground != null ? middle : session.Home(start).Place;
        session.WorldRoot.AddChild(session.Mist = new Mist(place, piece.Light, meters - MistMargin));
        return session;
    }

    /// <summary>The mist is as bright as the place: pale under the sky, dim in a cave.</summary>
    private static float Openness(Vector3[] faces, Vector3 place)
    {
        int open = 0;
        const int ways = 48;
        for (int i = 0; i < ways; i++)
        {
            float up = (i + .5f) / ways, wide = MathF.Sqrt(1f - up * up), turn = i * 2.4f;
            if (Reach(faces, place + Vector3.Up * 1.6f, new Vector3(MathF.Cos(turn) * wide, up, MathF.Sin(turn) * wide), 60f) >= 60f) open++;
        }
        return Math.Min(1f, open * 4f / ways);
    }

    /// <summary>
    /// The ground in squares. The physics engine sorts each shape when it gets it, on the main thread, and a whole zone at once
    /// would take a quarter of a second.
    /// </summary>
    private static (StaticBody3D, ConcavePolygonShape3D) SolidParts(Vector3[] faces)
    {
        const float side = 96f;
        const int most = 1500 * 3;
        var squares = new Dictionary<(int, int), List<Vector3>>();
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            var mid = (faces[i] + faces[i + 1] + faces[i + 2]) / 3f;
            var key = (Mathf.FloorToInt(mid.X / side), Mathf.FloorToInt(mid.Z / side));
            if (!squares.TryGetValue(key, out var square)) squares[key] = square = new();
            square.Add(faces[i]);
            square.Add(faces[i + 1]);
            square.Add(faces[i + 2]);
        }
        StaticBody3D? all = null;
        ConcavePolygonShape3D? first = null;
        foreach (var part in squares.Values.SelectMany(s => s.Chunk(most)))
        {
            var (body, shape) = SolidBody(part);
            Pace.Solid(part.Length / 3);
            if (all == null) { (all, first) = (body, shape); continue; }
            var node = body.GetChild(0);
            body.RemoveChild(node);
            body.Free();
            node.Name = $"CollisionShape{all.GetChildCount()}";
            all.AddChild(node);
        }
        return (all!, first!);
    }

    /// <summary>Makes a character for this set, dressed and ready. For another thread than the main one.</summary>
    /// <param name="made">The body from <see cref="MakeBody"/>, if it is there already.</param>
    internal Cast MakeCast(CharacterDraft draft, Game.Items.Outfit outfit, NearMobTemplate? made = null)
    {
        var body = made ?? MakeBody(draft, AssetsRoot) ?? NearMobTemplate.Load(Meta.Mob, AssetsRoot, _ => { });
        var (place, yaw) = Home(StartLocationResolver.Get(draft));
        EngineWork.StopIfClosing();
        // They stand still from the first moment, so nothing is left to fall.
        place.Y -= .09f;
        var player = new PlayerController(Meta, LowestCollisionY, body, CameraRig, place, yaw) { InputEnabled = false };
        player.SetRaceSize(ClassicCharacterData.GetRace(draft.Race).HeightFeet);
        EngineWork.StopIfClosing();
        var equipment = new PlayerEquipmentVisuals(player, AssetsRoot) { Bareheaded = true };
        equipment.Refresh(Game.Items.PreviewGear.Model(draft, outfit));
        var front = _fronts.GetOrAdd((place, player.VisualHeightMeters), _ => CharacterShot.Front(this, place, yaw, player.VisualHeightMeters));
        return new Cast(draft, this, body, player, equipment, yaw, front);
    }

    internal static NearMobTemplate? MakeBody(CharacterDraft draft, string assetsRoot) => TryLoadRaceTemplate(draft, assetsRoot, _ => { });

    /// <summary>Puts a character on the set, in place of the one who stands there. That one stays usable.</summary>
    internal void Show(Cast cast)
    {
        if (Player != cast.Player)
        {
            if (Player != null && GodotObject.IsInstanceValid(Player)) WorldRoot.RemoveChild(Player);
            WorldRoot.AddChild(Player = cast.Player);
        }
        (Draft, _playerTemplate, Equipment) = (cast.Draft, cast.Body, cast.Equipment);
        StartLocation = StartLocationResolver.Get(cast.Draft);
        // The set may still be outside the scene, where a global position reads as zero.
        HomeSpawn = PlayerSpawn = cast.Player.Position;
        CameraRig.Follow(Player, cast.Facing);
    }

    /// <summary>From now on the body belongs to this session alone.</summary>
    internal void KeepBody() => _sharedBody = false;

    /// <summary>Takes the character off the set, so that both can be freed on their own.</summary>
    internal void ClearSet()
    {
        if (Player != null && GodotObject.IsInstanceValid(Player) && Player.GetParent() == WorldRoot) WorldRoot.RemoveChild(Player);
        Player = null;
    }

    /// <summary>Starts loading the rest of the zone, without showing any of it.</summary>
    internal async Task LoadRestAsync()
    {
        if (!IsSet) return;
        if (_rest != null) { await _rest; return; }
        var mine = _rest = EngineWork.Run(() => _ground != null ? Pace.Gently(ReadRest, Hurry) : ReadRest());
        var rest = await mine;
        if (_rest != mine) return;
        NearTemplate = rest.Near;
        Pace.Step("warm up", WarmUp);
    }

    private Rest ReadRest()
    {
        string dir = ZoneCacheReader.ZoneDir(CacheRoot, ZoneCode);
        MapFileData map = null!;
        Vector3[] faces = null!;
        Dictionary<(int, int), List<int>> grid = null!;
        (StaticBody3D? Body, ConcavePolygonShape3D? Shape) solid = default;
        ArrayMesh? far = null;
        NearMobTemplate near = null!;
        ZoneRegions? regions = null;
        ImageLoadResult images = null!;
        var (zone, fire, smoke, rainbows) = (new ZoneRenderer { Name = "Zone" }, new FireVolumes(), new SmokeVolumes(), new RainbowVolumes());
        Parallel.Invoke(
            () => map = _ground?.Map ?? ZoneCacheReader.LoadMap(dir, Meta),
            () =>
            {
                if (_ground != null) { (faces, grid) = (_ground.Faces, _ground.Grid); return; }
                faces = Points(ZoneCacheReader.LoadCollision(dir, Meta));
                grid = IndexFloor(faces);
                solid = SolidBody(faces);
            },
            () => { near = NearTemplate ?? NearMobTemplate.Load(Meta.Mob, AssetsRoot, _ => { }); Pace.Mark("near read"); },
            () => regions = _ground != null ? _ground.Regions : ZoneRegions.TryLoad(AssetsRoot, ZoneCode, Meta.UnitScale),
            () =>
            {
                var step = Pace.SharesInTurn();
                images = TextureFactory.LoadImages(TextureFactory.BuildJobs(Meta, dir));
                Pace.Mark("images read");
                step("images");
                var textures = TextureFactory.CreateTextures(images);
                Pace.Mark("textures made");
                step("textures");
                far = ZoneCacheReader.BuildMobFarMesh(ZoneCacheReader.LoadMobFarBytes(dir, Meta.Mob), MakeFarMaterials(Meta, textures));
                step("far creatures");
                var portal = new FearPortal();
                var meteorite = new Meteorite();
                var skylights = new Skylights();
                var orb = new CrystalOrb(Meta, ZoneCode);
                var wards = new WardCrystals(Meta, ZoneCode);
                var materials = MakeMaterials(Meta, Meta.Materials, textures, fire, smoke, rainbows, portal, meteorite, skylights, ZoneCode);
                step("materials");
                var cells = ZoneCacheReader.ReadCellFiles(dir, Meta);
                step("cell files");
                zone.Build(ZoneCacheReader.BuildBlocks(cells, dir, Meta, materials, out int undersides, out var walls, s => fire.Take(s) || smoke.Take(s) || rainbows.Take(s) || portal.Take(s) || meteorite.Take(s) || skylights.Take(s) || orb.Take(s) || wards.Take(s)), undersides, walls);
                portal.Hang(zone);
                meteorite.Hang(zone);
                skylights.Hang(zone);
                orb.Hang(zone);
                wards.Hang(zone);
                SkyDraft.Hang(zone, ZoneCode, AssetsRoot, Meta.UnitScale);
                PortalCircles.Hang(zone, ZoneCode, AssetsRoot, Meta.UnitScale);
                Pace.Mark("zone made");
                step("zone nodes");
                fire.ReadEmitters(AssetsRoot, ZoneCode, Meta.UnitScale);
                fire.Solve();
                smoke.Solve();
                rainbows.Solve();
                Pace.Mark("fires made");
                step("fires");
            });
        if (far == null) throw new InvalidDataException("Baked far-mob buffer produced no mesh surfaces.");
        return new Rest(map, faces, grid, solid.Body, solid.Shape, zone, fire, fire.Build(zone.Walls), smoke, smoke.Build(), rainbows, rainbows.Build(), far, near, regions, images.Images.Count, images.Failed);
    }

    /// <summary>Turns the set into the whole zone. The mist still hides the difference.</summary>
    internal async Task CompleteAsync()
    {
        if (!IsSet) return;
        await LoadRestAsync();
        var rest = await _rest!;
        _rest = null;
        Pace.Step("zone", () => WorldRoot.AddChild(rest.Zone));
        _setNodes[0].QueueFree();
        await NextFrame(_host);
        Pace.Step("fires", () => WorldRoot.AddChild(rest.Fires));
        Pace.Step("smokes", () => WorldRoot.AddChild(rest.Smokes));
        WorldRoot.AddChild(rest.Bows);
        _setNodes[1].QueueFree();
        _setNodes[2].QueueFree();
        _setNodes[3].QueueFree();
        await NextFrame(_host);
        if (_ground == null)
        {
            WorldRoot.AddChild(rest.Body);
            _setNodes[4].QueueFree();
            CollisionShape = rest.Shape;
        }
        _setNodes.Clear();
        (Map, Zone, Fire, Smoke, Rainbows, Regions, _farMesh) = (rest.Map, rest.Zone, rest.Fire, rest.Smoke, rest.Rainbows, rest.Regions, rest.Far);
        (TextureCount, TextureFallbackCount) = (rest.Textures, rest.Missing);
        if (_ground == null) SetFloor(rest.Faces, rest.Grid);
        else Pace.Step("sky", () => { Sky.Under(rest.Faces, rest.Map, rest.Zone); RollSea(rest.Faces); });
        _ground = null;
        CameraRig.Map = Map;
        (Player!.Water, Player.Regions, Player.Ladders) = (Water, Regions, Ladder.In(ZoneCode));
        Pace.Step("map", () => DrawMap(null));
        if (Water != null) WorldRoot.AddChild(new UnderwaterView(Water, Sky, ZoneCode, () => Sea));
        IsSet = false;
        await NextFrame(_host);
        _setFaces = null;
        _scenery = WorldRoot.GetChildren().Where(n => n != Player).ToHashSet();
    }

    /// <summary>Forgets a rest that is not needed after all.</summary>
    internal void DropRest()
    {
        if (_rest is not { } rest) return;
        _rest = null;
        var (models, warming) = (_models, _warming);
        (_models, _warming) = (null, null);
        StopWarming();
        _leaving = new CancellationTokenSource();
        NearTemplate = null!;
        _ = Free();

        async Task Free()
        {
            if (warming != null) await warming;
            models?.Free();
            try
            {
                var gone = await rest;
                foreach (var node in new Node?[] { gone.Zone, gone.Fires, gone.Smokes, gone.Bows, gone.Body, gone.Near.Template })
                    if (GodotObject.IsInstanceValid(node)) node.Free();
            }
            // Whoever enters this zone will see the reason.
            catch (Exception ex) { GD.PushWarning($"EverQuest: {ZoneCode} was not loaded ahead: {ex.Message}"); }
        }
    }

    /// <summary>How far one can see on a set, or null when the physics engine can answer that.</summary>
    internal float? SetReach(Vector3 from, Vector3 way, float reach) => _setFaces == null ? null : Reach(_setFaces, from, way, reach);

    /// <summary>
    /// The way to look, turned as little as possible, so that somebody has room to look them in the face. EverQuest starts
    /// some new characters nose to the wall.
    /// </summary>
    private float OpenFacing(Vector3 place, float yaw, float height)
    {
        if (_collisionFaces == null) return yaw;
        float needed = CharacterShot.RoomFor(height), best = 0f, found = yaw;
        var near = Cut(_collisionFaces, new Rect2(place.X - needed, place.Z - needed, needed * 2f, needed * 2f));
        var eyes = place + Vector3.Up * height * .55f;
        for (int i = 0; i < 24; i++)
        {
            float turned = yaw + (i + 1) / 2 * Mathf.Pi / 12f * (i % 2 == 0 ? 1f : -1f);
            float room = needed;
            for (int side = -1; side <= 1; side++)
                room = Math.Min(room, Reach(near, eyes, new Vector3(MathF.Sin(turned + side * .2f), .03f, MathF.Cos(turned + side * .2f)).Normalized(), needed));
            if (room <= best + .05f) continue;
            (best, found) = (room, turned);
            if (room >= needed) break;
        }
        return found;
    }

    private static float Reach(Vector3[] faces, Vector3 from, Vector3 way, float reach)
    {
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            Vector3 a = faces[i], ab = faces[i + 1] - a, ac = faces[i + 2] - a, p = way.Cross(ac);
            float det = ab.Dot(p);
            if (MathF.Abs(det) < 1e-7f) continue;
            var to = from - a;
            float u = to.Dot(p) / det;
            if (u < 0f || u > 1f) continue;
            var q = to.Cross(ab);
            float v = way.Dot(q) / det;
            if (v < 0f || u + v > 1f) continue;
            float t = ac.Dot(q) / det;
            if (t > 0f && t < reach) reach = t;
        }
        return reach;
    }

    private static Vector3[] Points(float[] numbers) => System.Runtime.InteropServices.MemoryMarshal.Cast<float, Vector3>(numbers.AsSpan(0, numbers.Length / 9 * 9)).ToArray();

    private static bool Touches(Rect2 area, Vector3 a, Vector3 b, Vector3 c)
        => Math.Max(a.X, Math.Max(b.X, c.X)) >= area.Position.X && Math.Min(a.X, Math.Min(b.X, c.X)) <= area.End.X
            && Math.Max(a.Z, Math.Max(b.Z, c.Z)) >= area.Position.Y && Math.Min(a.Z, Math.Min(b.Z, c.Z)) <= area.End.Y;

    /// <summary>Whether any of the triangle is within reach. Nothing further away shows through the mist.</summary>
    private static bool Near(Vector3 middle, float reach, Vector3 a, Vector3 b, Vector3 c)
    {
        var low = a.Min(b).Min(c);
        var high = a.Max(b).Max(c);
        if (middle.DistanceSquaredTo(middle.Clamp(low, high)) > reach * reach) return false;
        return middle.DistanceSquaredTo(Closest(middle, a, b, c)) <= reach * reach;
    }

    /// <summary>The point of a triangle that is closest to another point (C. Ericson, Real-Time Collision Detection, 5.1.5).</summary>
    private static Vector3 Closest(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a, bp = p - b, cp = p - c;
        float d1 = ab.Dot(ap), d2 = ac.Dot(ap), d3 = ab.Dot(bp), d4 = ac.Dot(bp), d5 = ab.Dot(cp), d6 = ac.Dot(cp);
        if (d1 <= 0f && d2 <= 0f) return a;
        if (d3 >= 0f && d4 <= d3) return b;
        if (d6 >= 0f && d5 <= d6) return c;
        float vc = d1 * d4 - d3 * d2, vb = d5 * d2 - d1 * d6, va = d3 * d6 - d5 * d4;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f && d1 > d3) return a + ab * (d1 / (d1 - d3));
        if (vb <= 0f && d2 >= 0f && d6 <= 0f && d2 > d6) return a + ac * (d2 / (d2 - d6));
        if (va <= 0f && d4 >= d3 && d5 >= d6 && d4 - d3 + d5 - d6 > 0f) return b + (c - b) * ((d4 - d3) / (d4 - d3 + d5 - d6));
        float all = va + vb + vc;
        return all > 1e-12f ? a + ab * (vb / all) + ac * (vc / all) : a;
    }

    private static Vector3[] Cut(Vector3[] faces, Rect2 area) => Cut(faces, (a, b, c) => Touches(area, a, b, c));

    private static Vector3[] Cut(Vector3[] faces, Vector3 middle, float reach) => Cut(faces, (a, b, c) => Near(middle, reach, a, b, c));

    private static Vector3[] Cut(Vector3[] faces, Func<Vector3, Vector3, Vector3, bool> wanted)
    {
        var kept = new List<Vector3>();
        for (int i = 0; i + 2 < faces.Length; i += 3)
            if (wanted(faces[i], faces[i + 1], faces[i + 2])) kept.AddRange([faces[i], faces[i + 1], faces[i + 2]]);
        return kept.ToArray();
    }

    /// <summary>The triangles within reach, or null when there are none.</summary>
    private static MeshSurfaceData? Cut(MeshSurfaceData s, Vector3 middle, float reach)
    {
        var at = System.Runtime.InteropServices.MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
        var fresh = new Dictionary<int, int>();
        var indices = new List<int>();
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            if (!Near(middle, reach, at[s.Indices[i]], at[s.Indices[i + 1]], at[s.Indices[i + 2]])) continue;
            for (int k = 0; k < 3; k++)
            {
                int old = s.Indices[i + k];
                if (!fresh.TryGetValue(old, out int index)) fresh[old] = index = fresh.Count;
                indices.Add(index);
            }
        }
        if (indices.Count == 0) return null;
        var part = new MeshSurfaceData { MaterialId = s.MaterialId, Indices = indices.ToArray(), Positions = new float[fresh.Count * 3], Normals = new float[fresh.Count * 3], Uvs = new float[fresh.Count * 2] };
        foreach (var (old, index) in fresh)
        {
            Array.Copy(s.Positions, old * 3, part.Positions, index * 3, 3);
            Array.Copy(s.Normals, old * 3, part.Normals, index * 3, 3);
            Array.Copy(s.Uvs, old * 2, part.Uvs, index * 2, 2);
        }
        return part;
    }
}

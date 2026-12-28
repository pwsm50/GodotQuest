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
    /// <summary>What is cut out of the zone. The mist is closed a little before it ends.</summary>
    private const float SetMeters = 68f;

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

    /// <summary>Builds the sets around several starting places of one zone. For another thread than the main one.</summary>
    internal static Dictionary<string, WorldSession> MakeSets(Node host, CmdLineOptions opts, IReadOnlyList<StartLocationDef> starts)
    {
        string cacheRoot = EqAssetsIndex.ResolveCacheRoot(opts.Cache), assetsRoot = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        string code = EqAssetsIndex.CleanKey(starts[0].ZoneCode);
        var meta = ZoneCacheReader.LoadMeta(cacheRoot, code);
        string dir = ZoneCacheReader.ZoneDir(cacheRoot, code);
        var places = EqZoneMapper.TryLoad(assetsRoot, code, meta.UnitScale) ?? throw new InvalidDataException($"{code} has no coordinates.");
        var bytes = ZoneCacheReader.ReadCellFiles(dir, meta);
        var cells = new List<MeshSurfaceData>[bytes.Length];
        for (int i = 0; i < bytes.Length; i++) cells[i] = ZoneCacheReader.Surfaces(bytes[i]);
        var source = new Source(meta, dir, cells, Points(ZoneCacheReader.LoadCollision(dir, meta)));
        var textures = new Dictionary<string, Texture2D>(StringComparer.Ordinal);
        var sets = new Dictionary<string, WorldSession>();
        foreach (var start in starts)
            if (!sets.ContainsKey(PlaceKey(start)))
                sets[PlaceKey(start)] = MakeSet(host, opts, source, textures, places.ToWorld(start.EqX, start.EqY, start.EqZ), start, cacheRoot, assetsRoot);
        return sets;
    }

    private static WorldSession MakeSet(Node host, CmdLineOptions opts, Source source, Dictionary<string, Texture2D> textures, Vector3 middle, StartLocationDef start, string cacheRoot, string assetsRoot, Ground? ground = null)
    {
        var meta = source.Meta;
        var area = new Rect2(middle.X - SetMeters, middle.Z - SetMeters, SetMeters * 2f, SetMeters * 2f);
        var cells = source.Cells.Select(c => c.Select(s => Cut(s, area)).OfType<MeshSurfaceData>().ToList()).ToArray();
        var used = cells.SelectMany(c => c).Select(s => s.MaterialId).ToHashSet();
        var materials = meta.Materials.Where(m => used.Contains(m.Id)).ToList();
        var images = TextureFactory.LoadImages(TextureFactory.BuildJobs(materials, source.Dir).Where(j => !textures.ContainsKey(j.Key)).ToList(), 1);
        foreach (var (key, texture) in TextureFactory.CreateTextures(images.Images)) textures[key] = texture;

        var bounds = meta.Bounds;
        var session = new WorldSession
        {
            Meta = meta, ZoneCode = EqAssetsIndex.CleanKey(meta.ZoneCode), CacheRoot = cacheRoot, AssetsRoot = assetsRoot, StartLocation = start, IsSet = true,
            // Enough to know what lies in the zone. The heights come with the rest.
            Map = ground?.Map ?? new MapFileData { MinX = bounds.MinX, MaxX = bounds.MaxX, MinZ = bounds.MinZ, MaxZ = bounds.MaxZ },
            _ground = ground, Regions = ground?.Regions,
            _host = host, _parked = true, _loadClock = System.Diagnostics.Stopwatch.StartNew(), _sharedBody = true,
            WorldRoot = new Node3D { Name = "World" },
        };
        session.WorldRoot.TreeExiting += () => { if (!session._parked) session.FreePlayerTemplate(); };
        session.Sky = EnvironmentBuilder.Build(session.WorldRoot, session.ZoneCode, opts.Shadows);

        (session.Fire, session.Smoke, session.Rainbows) = (new FireVolumes(), new SmokeVolumes(), new RainbowVolumes());
        var painted = MakeMaterials(meta, materials, textures, session.Fire, session.Smoke, session.Rainbows, session.ZoneCode);
        session.Zone = new ZoneRenderer { Name = "Zone" };
        session.Zone.Build(ZoneCacheReader.BuildBlocks(cells, meta, painted, out int undersides, out var walls, s => session.Fire.Take(s) || session.Smoke.Take(s) || session.Rainbows.Take(s)), undersides, walls);
        session.Fire.Solve();
        session.Smoke.Solve();
        session.Rainbows.Solve();

        var faces = ground?.Faces ?? Cut(source.Collision, area);
        session.LowestCollisionY = source.Collision.Length > 0 ? source.Collision.Min(p => p.Y) : bounds.MinY;
        session.SetFloor(faces, ground?.Grid ?? IndexFloor(faces));
        session._setFaces = ground == null ? faces : null;
        var (body, shape) = ground == null ? SolidBody(faces) : SolidParts(faces);
        session.CollisionShape = shape;
        session._setNodes = [session.Zone, session.Fire.Build(session.Zone.Walls), session.Smoke.Build(), session.Rainbows.Build(), body];
        foreach (var node in session._setNodes) session.WorldRoot.AddChild(node);

        session.CameraRig = new CameraRig(session.Map, middle, false);
        session.WorldRoot.AddChild(session.CameraRig);
        var place = ground != null ? middle : session.Home(start).Place;
        if (ground != null) faces = Cut(faces, new Rect2(place.X - 60f, place.Z - 60f, 120f, 120f));
        // The mist is as bright as the place: pale under the sky, dim in a cave.
        int open = 0;
        const int ways = 48;
        for (int i = 0; i < ways; i++)
        {
            float up = (i + .5f) / ways, wide = MathF.Sqrt(1f - up * up), turn = i * 2.4f;
            if (Reach(faces, place + Vector3.Up * 1.6f, new Vector3(MathF.Cos(turn) * wide, up, MathF.Sin(turn) * wide), 60f) >= 60f) open++;
        }
        session.WorldRoot.AddChild(session.Mist = new Mist(place, Math.Min(1f, open * 4f / ways)));
        return session;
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
    internal Cast MakeCast(CharacterDraft draft)
    {
        void Log(string text) { }
        var body = TryLoadRaceTemplate(draft, AssetsRoot, Log) ?? NearMobTemplate.Load(Meta.Mob, AssetsRoot, Log);
        var (place, yaw) = Home(StartLocationResolver.Get(draft));
        // They stand still from the first moment, so nothing is left to fall.
        place.Y -= .09f;
        var player = new PlayerController(Meta, LowestCollisionY, body, CameraRig, place, yaw) { InputEnabled = false };
        player.SetRaceSize(ClassicCharacterData.GetRace(draft.Race).HeightFeet);
        var wearer = new CharacterState(draft);
        wearer.SetEquipmentSet(Game.Items.GearTier.Starter);
        var equipment = new PlayerEquipmentVisuals(player, AssetsRoot) { Bareheaded = true };
        equipment.Refresh(wearer);
        var front = _fronts.GetOrAdd((place, player.VisualHeightMeters), _ => CharacterShot.Front(this, place, yaw, player.VisualHeightMeters));
        return new Cast(draft, this, body, player, equipment, yaw, front);
    }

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
        HomeSpawn = PlayerSpawn = cast.Player.GlobalPosition;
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
        var mine = _rest = EngineWork.Run(() => _ground != null ? Pace.Gently(ReadRest) : ReadRest());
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
            () => { near = NearMobTemplate.Load(Meta.Mob, AssetsRoot, _ => { }); Pace.Mark("near read"); },
            () => regions = _ground != null ? _ground.Regions : ZoneRegions.TryLoad(AssetsRoot, ZoneCode, Meta.UnitScale),
            () =>
            {
                images = TextureFactory.LoadImages(TextureFactory.BuildJobs(Meta, dir));
                Pace.Mark("images read");
                var textures = TextureFactory.CreateTextures(images.Images);
                Pace.Mark("textures made");
                far = ZoneCacheReader.BuildMobFarMesh(ZoneCacheReader.LoadMobFarBytes(dir, Meta.Mob), MakeFarMaterials(Meta, textures));
                var materials = MakeMaterials(Meta, Meta.Materials, textures, fire, smoke, rainbows, ZoneCode);
                zone.Build(ZoneCacheReader.BuildBlocks(ZoneCacheReader.ReadCellFiles(dir, Meta), Meta, materials, out int undersides, out var walls, s => fire.Take(s) || smoke.Take(s) || rainbows.Take(s)), undersides, walls);
                Pace.Mark("zone made");
                fire.ReadEmitters(AssetsRoot, ZoneCode, Meta.UnitScale);
                fire.Solve();
                smoke.Solve();
                rainbows.Solve();
                Pace.Mark("fires made");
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
        else Pace.Step("sky", () => Sky.Under(rest.Faces, rest.Map, rest.Zone));
        _ground = null;
        CameraRig.Map = Map;
        (Player!.Water, Player.Regions) = (Water, Regions);
        Pace.Step("map", () => DrawMap(null));
        if (Water != null) WorldRoot.AddChild(new UnderwaterView(Water, Sky, ZoneCode));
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

    private static Vector3[] Cut(Vector3[] faces, Rect2 area)
    {
        var kept = new List<Vector3>();
        for (int i = 0; i + 2 < faces.Length; i += 3)
            if (Touches(area, faces[i], faces[i + 1], faces[i + 2])) kept.AddRange([faces[i], faces[i + 1], faces[i + 2]]);
        return kept.ToArray();
    }

    /// <summary>The triangles that touch the area, or null when there are none.</summary>
    private static MeshSurfaceData? Cut(MeshSurfaceData s, Rect2 area)
    {
        var at = System.Runtime.InteropServices.MemoryMarshal.Cast<float, Vector3>(s.Positions.AsSpan());
        var fresh = new Dictionary<int, int>();
        var indices = new List<int>();
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
        {
            if (!Touches(area, at[s.Indices[i]], at[s.Indices[i + 1]], at[s.Indices[i + 2]])) continue;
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

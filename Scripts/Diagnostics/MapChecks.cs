using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Combat;
using CampCheck.Game.Tracking;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Pictures, rules and timings of the maps, the tracker and the guide trail. CAMP_CHECK_MAP_ONLY picks the part.</summary>
internal static class MapChecks
{
    private static bool _passed;
    private static void Check(bool ok, string what)
    {
        GD.Print($"MAP {(ok ? "ok  " : "FAIL")} {what}");
        _passed &= ok;
    }

    /// <summary>Draws the maps of the given zones, without entering them.</summary>
    internal static async Task<bool> Pictures(Node host, CmdLineOptions opts, string zones, Func<string, double, Task> capture)
    {
        _passed = true;
        string cache = EqAssetsIndex.ResolveCacheRoot(opts.Cache), assets = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        var layer = new CanvasLayer();
        host.AddChild(layer);
        var back = new ColorRect { Color = new Color("23262c") };
        layer.AddChild(back);
        back.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        foreach (string entry in zones.Split(','))
        {
            // zone or zone@height, to look at another floor.
            string zone = entry.Split('@')[0].TrimEnd('!');
            var meta = ZoneCacheReader.LoadMeta(cache, zone);
            string dir = ZoneCacheReader.ZoneDir(cache, zone);
            var regions = ZoneRegions.TryLoad(assets, zone, meta.UnitScale);
            var cells = ZoneCacheReader.ReadCellFiles(dir, meta);
            var map = await EngineWork.Run(() => ZoneMap.Build(cells, meta, dir, assets, regions));
            // zone! as under a roof.
            float roof = entry.Contains('!') || Game.Content.ZoneMood.Of(zone).Indoors ? 1 : 0;
            float y = entry.Contains('@') ? float.Parse(entry.Split('@')[1], System.Globalization.CultureInfo.InvariantCulture) : meta.Focus.Y;
            GD.Print($"MAP {zone}: {map.Width}x{map.Height} at {map.PerPixel:0.00} m, indoors {map.Indoors} ({map.Covered:P0}), {map.TreeCount} trees, {map.BuildMs:0} ms, heights {meta.Bounds.MinY:0}..{meta.Bounds.MaxY:0}, focus {meta.Focus.X:0}/{meta.Focus.Z:0} server {regions?.ToServer(new(meta.Focus.X,0,meta.Focus.Z))}; exits "
                + string.Join(", ", map.Exits.Select(e => $"{e.To} {e.At.X:0}/{e.At.Z:0}")));
            if (roof == 0) Walks(zone, map);
            var whole = Folio.At(back, new ZoneMapView(true), 40, 40, 1700, 1360);
            var close = Folio.At(back, new ZoneMapView(false), 1800, 40, 1000, 1000);
            var round = Folio.At(back, new ZoneMapView(false) { Round = true }, 2860, 40, 540, 540);
            var far = Folio.At(back, new ZoneMapView(false) { Round = true }, 2860, 620, 400, 400);
            var half = Folio.At(back, new ZoneMapView(false) { Round = true }, 2860, 1030, 400, 400);
            foreach (var view in new[] { whole, close, round, far, half })
            {
                view.SetMap(map, []);
                view.Roof = roof;
                view.Zoom = view == whole || view == close ? 1 : view == far ? MapChrome.MiniZooms[0] : view == half ? .5f : 4;
                view.Follow(new Vector3(meta.Focus.X, y, meta.Focus.Z), 2.3f);
            }
            await capture("map-" + entry.Replace('@', '_').Replace("-", "m").Replace("!", "-roof"), .3);
            foreach (var view in new[] { whole, close, round, far, half }) view.QueueFree();
        }
        layer.QueueFree();
        return _passed;
    }

    /// <summary>
    /// Every way to another zone has a name on the map: the zone lines of the research, the books and other objects, and the spires.
    /// The void below the Plane of Sky, which leads to East Freeport, has none.
    /// CAMP_CHECK_MAP_ONLY=ways checks all zones, ways:feerrott,nexus only these, and ways:2/4 the second quarter.
    /// </summary>
    internal static async Task<bool> Ways(Node host, CmdLineOptions opts, string which)
    {
        _passed = true;
        string cache = EqAssetsIndex.ResolveCacheRoot(opts.Cache), assets = EqAssetsIndex.ResolveAssetsRoot(opts.Assets);
        var lines = File.ReadLines(ProjectSettings.GlobalizePath("res://docs/research/zone-lines/zone-lines.tsv")).Skip(1).Select(l => l.Split('\t')).Where(c => c.Length > 8 && c[3] != "").ToLookup(c => c[1]);
        var zones = ZoneExits.Zones.Order(StringComparer.Ordinal).ToArray();
        if (which.Split('/') is [var part, var parts]) zones = zones.Where((_, i) => i % int.Parse(parts) == int.Parse(part) - 1).ToArray();
        else if (which != "") zones = which.Split(',');
        int before = Expansions.Open, all = 0, drawn = 0;
        foreach (string zone in zones)
        {
            if (!File.Exists(Path.Combine(ZoneCacheReader.ZoneDir(cache, zone), "zone.json")) && !Directory.Exists(ZoneCacheReader.ZoneDir(cache, zone))) { GD.Print($"MAP {zone} is not prepared on this computer"); continue; }
            var meta = ZoneCacheReader.LoadMeta(cache, zone);
            string dir = ZoneCacheReader.ZoneDir(cache, zone);
            var cells = ZoneCacheReader.ReadCellFiles(dir, meta);
            var map = await EngineWork.Run(() => ZoneMap.Build(cells, meta, dir, assets, ZoneRegions.TryLoad(assets, zone, meta.UnitScale)));
            if (EqZoneMapper.TryLoad(assets, zone, meta.UnitScale) is not { } mapper) { GD.Print($"MAP {zone} has no coordinates"); continue; }
            Vector3 At(string text) { var c = text.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); return mapper.ToWorld(c[0], c[1], c[2]); }
            Expansions.Set(Expansions.PlanesOfPower);
            var wanted = lines[zone].Where(c => c[5] != zone && ZoneExits.Knows(c[5]) && !c[8].Contains("does nothing") && !c[8].StartsWith("no volume") && !(zone == "airplane" && c[5] == "freporte")).Select(c => (To: CampCheck.Shared.JoinedZones.Now(c[5]), A: At(c[3]), B: At(c[4])))
                .Concat(ZoneDoorData.Load(zone).Where(d => d is { Kind: DoorKind.Teleporter, Present: true, Usable: true, To: not null } && d.To.Zone != zone).Select(d => (To: d.To!.Zone, A: mapper.ToWorld(d.X, d.Y, d.Z), B: mapper.ToWorld(d.X, d.Y, d.Z))))
                .Concat(ZoneExits.Portals.Where(p => p.Zone == zone).Select(p => (To: p.To.To, A: mapper.ToWorld(p.At[0], p.At[1], p.At[2]), B: mapper.ToWorld(p.At[0], p.At[1], p.At[2])))).ToArray();
            var missing = wanted.Where(w => !map.Exits.Any(e => e.To == w.To
                && e.At.X > MathF.Min(w.A.X, w.B.X) - 60 && e.At.X < MathF.Max(w.A.X, w.B.X) + 60 && e.At.Z > MathF.Min(w.A.Z, w.B.Z) - 60 && e.At.Z < MathF.Max(w.A.Z, w.B.Z) + 60)).Select(w => $"{w.To} at {w.A:0}").ToArray();
            all += wanted.Length;
            drawn += map.Exits.Count;
            Check(missing.Length == 0, $"{zone}: {wanted.Length} ways out, named on the map: {string.Join(", ", map.Exits.Select(e => $"{ZoneExits.NameOf(e.To)}{(e.Era > 0 ? $" ({Expansions.Names[e.Era]})" : "")}"))}{(missing.Length > 0 ? "; MISSING " + string.Join(", ", missing) : "")}");
            var view = new ZoneMapView(true) { Size = new(1700, 1360) };
            host.AddChild(view);
            view.SetMap(map, []);
            view.Follow(new Vector3(meta.Focus.X, meta.Focus.Y, meta.Focus.Z), 0);
            var (written, hidden, crossing) = view.LabelsForTest();
            Check(crossing == 0, $"{zone}: {written} names written, {hidden} marks without room for one, no name lies on another");
            view.QueueFree();
            Expansions.Set(Expansions.Classic);
            Check(map.Exits.All(e => e.Era == 0), $"{zone}: {map.Exits.Count} of them in the classic game");
        }
        Expansions.Set(before);
        GD.Print($"MAP {all} ways out in {zones.Length} zones, {drawn} names");
        return _passed;
    }

    /// <summary>Walks straight across a zone on many lines and counts how often the maps change between roof and sky.</summary>
    private static void Walks(string zone, ZoneMap map)
    {
        using var trees = map.TreeTexture.GetImage();
        int crowns = 0, open = 0;
        for (int z = 0; z < map.Height; z += 3)
            for (int x = 0; x < map.Width; x += 3)
            {
                if (trees.GetPixel(x, z).G < .6f || map.HeightOf(z * map.Width + x, 0) is var ground && float.IsNaN(ground)) continue;
                var at = map.Center(x, z);
                crowns++;
                if (map.CoverAt(at.X, at.Y) < ground + 2.5f) open++;
            }
        const float step = 1 / 30f, speed = 7;
        int flips = 0, passes = 0;
        float walked = 0, shortest = 999, under = 0;
        for (int line = 1; line < 40; line++)
        {
            var sky = new OpenSky();
            float since = 999, before = -1, y = float.NaN;
            bool covered = false;
            for (float x = map.MinX; x < map.MinX + map.Width * map.PerPixel; x += speed * step)
            {
                float z = map.MinZ + map.Height * map.PerPixel * line / 40;
                var (px, pz) = map.Pixel(x, z);
                // Along the ground, and up only what a step or a slope allows.
                int floor = float.IsNaN(y) ? 0 : map.FloorAt(px, pz, y);
                float h = floor < 0 || px >= map.Width ? float.NaN : map.HeightOf(pz * map.Width + px, floor);
                if (float.IsNaN(h)) { y = h; sky = new OpenSky(); before = -1; since = 999; continue; }
                y = h;
                sky.Tick(step, map, true, new Vector3(x, y, z));
                walked += step;
                since += step;
                under += sky.Roof * step;
                bool now = map.CoverAt(x, z) > y + 2.5f;
                if (now != covered) passes++;
                covered = now;
                float side = sky.Roof >= 1 ? 1 : sky.Roof <= 0 ? 0 : before;
                if (before >= 0 && side != before) { flips++; shortest = MathF.Min(shortest, since); since = 0; }
                before = side;
            }
        }
        GD.Print($"MAP {zone}: {open * 100f / Math.Max(1, crowns):0.0}% of the ground under tree crowns counts as open sky; {walked / 60:0} minutes of walking, {under * 100 / MathF.Max(1, walked):0}% under a roof, {passes} edges of roofs, {flips} changes of the map, at least {shortest:0.0} s apart");
        Check(shortest > 2.3f, $"{zone}: the map does not flicker");
    }

    /// <summary>The rules without a world: who tracks, how far, and what debug mode does to a skill and to the save.</summary>
    internal static bool Rules()
    {
        _passed = true;
        foreach (var zooms in new[] { MapChrome.Zooms, MapChrome.MiniZooms })
        {
            var dots = zooms.Select(z => ZoneMapView.DotPixels(zooms, z)).ToArray();
            Check(MathF.Abs(dots[0] - 4) < .01f && MathF.Abs(dots[^1] - 15) < .01f && dots.Zip(dots.Skip(1)).All(d => d.First < d.Second), "dots grow with the zoom: " + string.Join(", ", dots.Select(d => d.ToString("0.0"))) + " pixels");
        }
        foreach (var cls in Enum.GetValues<ClassId>())
        {
            var race = Enum.GetValues<RaceId>().First(r => CharacterCreationRules.GetAvailableDeities(r, cls).Count > 0);
            var draft = new CharacterDraft { Name = "Tester", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
            draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
            var who = new CharacterState(draft);
            string name = AbilityDatabase.NormalizeClass(cls.ToString());
            int highest = TrackingRules.Highest(name);
            var reach = new List<float>();
            for (int level = 1; level <= 50; level++)
            {
                who.SetLevel(level);
                SkillDatabase.LearnTracking(who);
                reach.Add(TrackingRules.RangeMeters(who));
            }
            if (highest == 0) Check(reach.All(r => r == 0), $"{name} never tracks");
            else
            {
                Check(reach[0] > 0 && TrackingRules.Cap(name, 1) == 10 && TrackingRules.Cap(name, 50) == highest, $"{name} starts at level 1 with {reach[0]:0} m");
                int most = SkillDatabase.GetFinalCap(who, SkillDatabase.Track), own = who.GetSkill(SkillDatabase.Track);
                float last = 0;
                bool grows = true;
                for (int v = 1; v <= most; v++)
                {
                    who.SetDebugSkill(SkillDatabase.Track, v);
                    float now = TrackingRules.RangeMeters(who);
                    grows &= now > last;
                    last = now;
                }
                Check(grows, $"{name} reaches farther with every point, up to {last:0} m at {most}");
                who.SetLevel(1);
                Check(TrackingRules.RangeMeters(who) == last, $"{name} can test the most at level 1");
                who.ResetDebugSkills();
                Check(who.GetSkill(SkillDatabase.Track) == own, $"{name} gets their own skill back");
            }
        }
        var table = System.Text.Json.JsonDocument.Parse(File.ReadAllText("Scripts/Game/Content/SkillCaps.json")).RootElement;
        foreach (string name in new[] { "RANGER", "DRUID", "BARD" })
            Check(TrackingRules.Cap(name, 50) == table.GetProperty(name).GetProperty("Track")[50].GetInt32(), $"{name} ends at the same cap as the Mac server's table");
        foreach (var cls in new[] { ClassId.Ranger, ClassId.Druid, ClassId.Bard })
        {
            var young = new CharacterDraft { Name = "Tester", Race = RaceId.HalfElf, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(RaceId.HalfElf, cls)[0] };
            young.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
            var who = new CharacterState(young);
            // A character from before, who has neither the skill nor the button.
            who.SetSkill(SkillDatabase.Track, 0);
            who.SetLevel(12);
            bool learned = SkillDatabase.LearnTracking(who);
            ProgressionHelper.LearnAutoAbilities(who);
            Check(learned && who.GetSkill(SkillDatabase.Track) == 65 && who.KnownAbilitySources.Keys.Any(k => k.EndsWith("_track")), $"an older level 12 {cls} gets the skill and the button");
        }
        var crowd = new Tracker();
        int losses = 0;
        crowd.Lost += _ => losses++;
        var elf = new CharacterDraft { Name = "Tester", Race = RaceId.WoodElf, Class = ClassId.Ranger, Deity = DeityId.Tunare };
        elf.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var ranger = new CharacterState(elf);
        SkillDatabase.LearnTracking(ranger);
        ranger.SetDebugSkill(SkillDatabase.Track, 100);
        var random = new Random(5);
        var npcs = Enumerable.Range(0, 1000).Select(i => new SpawnedNpc { Def = new NpcDef { Id = "d" + i, Name = i % 3 == 0 ? "a black wolf" : "an orc pawn", Kind = NpcKind.Mob, IsAttackable = true, Level = 1 + i % 20 }, WorldX = random.NextSingle() * 1000 - 500, WorldZ = random.NextSingle() * 1000 - 500 }).ToList();
        void Look() { crowd.LookSoon(); crowd.Tick(.016f, ranger, 0, 0, 0, npcs, _ => true); }
        for (int i = 0; i < 200; i++) Look();
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        // The fastest counts, as other programs can only slow it down.
        double ms = double.MaxValue;
        for (int i = 0; i < 200; i++)
        {
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            Look();
            ms = Math.Min(ms, System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }
        bytes = (GC.GetAllocatedBytesForCurrentThread() - bytes) / 200;
        int expected = npcs.Count(n => n.WorldX * n.WorldX + n.WorldZ * n.WorldZ <= crowd.Range * crowd.Range);
        Check(crowd.Contacts.Count == expected && crowd.Living == 1000, $"{expected} of 1000 creatures are within {crowd.Range:0} m");
        Check(crowd.Contacts.Zip(crowd.Contacts.Skip(1)).All(p => p.First.Distance <= p.Second.Distance), "nearest first");
        Check(ms < .5 && bytes < 2000, $"a look over 1000 creatures takes {ms:0.000} ms and {bytes} bytes, four times a second");
        var picked = npcs.First(n => n.Id == crowd.Contacts[3].Id);
        crowd.Follow(picked.Id);
        Check(crowd.Followed?.Id == picked.Id, "a picked creature is followed");
        picked.WorldX = 5000;
        Look();
        Check(crowd.FollowedId == null && losses == 1, "and lost once it is out of range");
        // Coming near ends it, unless the creature is far above or below.
        int found = 0;
        crowd.Found += _ => found++;
        picked = npcs.First(n => n.Id == crowd.Contacts[5].Id);
        crowd.Follow(picked.Id);
        (picked.WorldX, picked.WorldZ, picked.WorldY) = (8, 0, 30);
        Look();
        Check(crowd.FollowedId == picked.Id && found == 0, "a creature 8 m away but 30 m up is still followed");
        (picked.WorldX, picked.WorldY) = (10.5f, 0);
        Look();
        Check(crowd.FollowedId == picked.Id && found == 0, "so is one at 10.5 m");
        picked.WorldX = 9.5f;
        Look();
        Check(crowd.FollowedId == null && found == 1 && losses == 1 && crowd.CanTrack, "at 9.5 m it is found, and tracking goes on");
        crowd.Turn(false);
        Look();
        Check(crowd is { CanTrack: false, Able: true, Contacts.Count: 0 }, "turned off it finds nothing");
        crowd.Turn(true);
        Look();
        Check(crowd.Contacts.Count > 100, "turned on again it does");

        var filter = crowd.Filter;
        var shown = new List<Contact>();
        List<Contact> With(int skill) { filter.Apply(crowd.Contacts, skill, shown); return shown; }
        int all = crowd.Contacts.Count, wolves = crowd.Contacts.Count(c => c.Name.Contains("wolf"));
        filter.Text = "WOLF";
        Check(With(TrackingRules.SearchSkill - 1).Count == all && With(TrackingRules.SearchSkill).Count == wolves && wolves > 0, "the text works from its skill on");
        filter.Text = "";
        filter.SortBy(ContactOrder.Level);
        filter.SortBy(ContactOrder.Level);
        Check(With(TrackingRules.SortSkill - 1).SequenceEqual(crowd.Contacts), "without the skill the nearest come first");
        Check(With(TrackingRules.SortSkill).Zip(shown.Skip(1)).All(p => p.First.Level > p.Second.Level || p.First.Level == p.Second.Level && p.First.Distance <= p.Second.Distance), "sorted by level, highest first, then by distance");
        filter.SortBy(ContactOrder.Name);
        Check(With(TrackingRules.SortSkill)[0].Name == "a black wolf" && shown[^1].Name == "an orc pawn", "sorted by name");
        filter.Toggle(ContactKind.Beast);
        Check(With(TrackingRules.KindSkill - 1).Count == all && With(TrackingRules.KindSkill).Count == all - wolves, "kinds can be hidden from their skill on");
        Check(new[] { "RANGER", "DRUID", "BARD" }.All(c => TrackingRules.Highest(c) >= Math.Max(TrackingRules.KindSkill, Math.Max(TrackingRules.SortSkill, TrackingRules.SearchSkill))), "every tracking class gets all of it");

        // West of the player is yaw 0, and it grows counterclockwise.
        Check(CompassBar.HeadingOf(0) == 270 && MathF.Abs(CompassBar.HeadingOf(MathF.PI) - 90) < .01f && CompassBar.Turn(350, 10) == 20 && CompassBar.Turn(10, 350) == -20, "the compass knows its directions");
        return _passed & WaypointChecks.Rules();
    }

    /// <summary>The maps, the list, the trail and the debug window in the loaded world.</summary>
    internal static async Task<bool> World(GameplaySession game, WorldSession world, bool tracks, Func<string, double, Task> capture)
    {
        // Without a display everything but the pictures still runs.
        if (DisplayServer.GetName() == "headless")
        {
            capture = (_, _) => Task.CompletedTask;
            // It starts at 64 pixels, where a dot of 4 pixels would cover half the map.
            game.GetTree().Root.Size = new Vector2I(3440, 1440);
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            GD.Print($"MAP window {game.GetTree().Root.Size}, {(game.GetViewport().GetFinalTransform() * world.Hud.Minimap.GetGlobalTransformWithCanvas()).Scale.X:0.00} pixels a unit");
        }
        _passed = true;
        var hud = world.Hud;
        var mini = hud.Minimap;
        var big = hud.WorldMap;
        var view = game.GetViewport();
        var at = Vector2.Zero;
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Seconds(double s) => await game.ToSignal(game.GetTree().CreateTimer(s), SceneTreeTimer.SignalName.Timeout);
        void Move(Vector2 to, bool held = false) { view.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to, Relative = to - at, ButtonMask = held ? MouseButtonMask.Left : 0 }, true); at = to; }
        void Press(bool down) => view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true);
        async Task Click(Vector2 to) { Move(to); await Frames(2); Press(true); Press(false); await Frames(); }
        async Task Pull(Vector2 from, Vector2 by)
        {
            Move(from);
            await Frames(2);
            Press(true);
            for (int i = 1; i <= 6; i++) { Move(from + by * i / 6, true); await Frames(1); }
            Press(false);
            await Frames();
        }
        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        for (int i = 0; i < 400 && !mini.View.HasMap; i++) await Frames(1);
        if (world.ZoneCode == "gfaydark" && !tracks)
        {
            // Beside Kelethin's platforms, below one, and up on one.
            var map = world.MapTask!.Result;
            var home = world.Player!.GlobalPosition;
            bool Wide(int px, int pz, Func<float, float, bool> fits)
            {
                for (int dz = -4; dz <= 4; dz += 2) for (int dx = -4; dx <= 4; dx += 2)
                    if (map.HeightOf((pz + dz) * map.Width + px + dx, 0) is var low && (float.IsNaN(low) || !fits(low, map.CoverAt(map.Center(px + dx, pz + dz).X, map.Center(px + dx, pz + dz).Y)))) return false;
                return true;
            }
            async Task At(string what, bool up, Func<float, float, bool> fits, float roof)
            {
                var (cx, cz) = map.Pixel(0, 0);
                for (int r = 0; r < 260; r += 2)
                    for (int a = 0; a < 48; a++)
                    {
                        int px = cx + (int)(r * MathF.Cos(a * .131f)), pz = cz + (int)(r * MathF.Sin(a * .131f));
                        if (!Wide(px, pz, fits)) continue;
                        var spot = map.Center(px, pz);
                        float ground = up ? map.CoverAt(spot.X, spot.Y) : map.HeightOf(pz * map.Width + px, 0);
                        world.Player.TeleportTo(new Vector3(spot.X, ground + .1f, spot.Y));
                        await Seconds(2.4);
                        Check(hud.OpenSky.Roof == roof && mini.View.Roof == roof, $"{what} at {spot.X:0}/{spot.Y:0}: {(roof > 0 ? "only the floor of the player" : "all of it from above")}");
                        await capture("play-sky-" + what.Split(' ')[0], .1);
                        return;
                    }
                Check(false, $"no place found {what}");
            }
            await At("beside a platform", false, (low, cover) => cover < low + 1, 0);
            await At("under a platform", false, (low, cover) => cover > low + 12, 1);
            await At("on a platform", true, (low, cover) => cover > low + 12, 0);
            world.Player.TeleportTo(home);
        }
        Check(mini.View.HasMap, "the zone's map arrives");
        await Seconds(.6);
        string who = tracks ? "ranger" : "warrior";
        GD.Print($"MAP {who}: range {game.Tracker.Range:0} m, {game.Tracker.Contacts.Count} of {game.Tracker.Living}, mini map says {mini.ZoneText} | {mini.TimeText}");
        Check(game.Tracker.CanTrack == tracks, tracks ? "a ranger tracks from the start" : "a warrior cannot track");
        Check(mini.TimeText.Contains('M') && mini.TimeText.Contains(','), "time and position stand below the mini map");
        await capture($"play-{who}-mini", .2);

        bool round = mini.View.Round;
        await Click(mini.ShapeButton.GetGlobalRect().GetCenter());
        Check(mini.View.Round != round, "the button changes circle and square");
        await capture($"play-{who}-mini-square", .1);
        foreach (bool shape in new[] { false, true })
        {
            mini.SetRound(shape);
            foreach (var pull in new[] { Vector2.Left, Vector2.Down, new Vector2(-1, 1) })
            {
                var rect = mini.View.GetGlobalRect();
                float before = rect.Size.X;
                var rim = rect.GetCenter() + (shape ? pull.Normalized() : pull) * (rect.Size / 2 - Vector2.One * 2);
                await Pull(rim, pull * 90);
                var after = mini.View.GetGlobalRect().Size;
                // Windows keep to a grid of 5 pixels, which can cost the square up to 3 of them.
                Check(after.X > before + 25 && MathF.Abs(after.X - after.Y) <= 3.5f, $"{(shape ? "circle" : "square")} pulled {pull} grows from {before:0} to {after.X:0} by {after.Y:0}");
                rect = mini.View.GetGlobalRect();
                await Pull(rect.GetCenter() + (shape ? pull.Normalized() : pull) * (rect.Size / 2 - Vector2.One * 2), pull * -90);
            }
        }
        await capture($"play-{who}-mini-after", .1);

        Check(mini.View.MarksFill && big.View.MarksFill, "the marks are as large as their map, so they stay at the edge of the screen");
        float start = mini.View.Zoom;
        int steps = 0;
        for (; !mini.ZoomOut.Disabled && steps < 20; steps++) await Click(mini.ZoomOut.GetGlobalRect().GetCenter());
        await Seconds(.5);
        Check(mini.View.Zoom == MapChrome.MiniZooms[0] && MapChrome.MiniZooms[0] <= .5f, $"{steps} clicks take the mini map out from {start}x to {mini.View.Zoom}x");
        var self = world.Player!.GlobalPosition;
        // A creature may walk on a little between two looks of the tracker.
        Check(game.Tracker.Contacts.All(c => new Vector2(c.X - self.X, c.Z - self.Z).Length() <= game.Tracker.Range + 5), $"zoomed out, all {game.Tracker.Contacts.Count} creatures shown are within {game.Tracker.Range:0} m");
        await capture($"play-{who}-mini-far", .1);
        Check(MathF.Abs(mini.View.DotOnScreen - 4) < .05f, $"the dots are {mini.View.DotOnScreen:0.0} pixels wide furthest out");
        if (tracks)
        {
            for (int i = 0; i < 20 && !mini.ZoomIn.Disabled; i++) await Click(mini.ZoomIn.GetGlobalRect().GetCenter());
            await Seconds(.3);
            Check(MathF.Abs(mini.View.DotOnScreen - 15) < .05f, $"and {mini.View.DotOnScreen:0.0} closest in");
            await capture($"play-{who}-mini-close", .1);
            for (int i = 0; i < 20 && mini.View.Zoom > start; i++) await Click(mini.ZoomOut.GetGlobalRect().GetCenter());
        }
        for (int i = 0; i < 20 && mini.View.Zoom < start; i++) await Click(mini.ZoomIn.GetGlobalRect().GetCenter());
        Check(mini.View.Zoom == start, $"and back in to {mini.View.Zoom}x");

        hud.ToggleWorldMap();
        await Seconds(.5);
        Check(big.ListShown == tracks, tracks ? "the list is there" : "no list");
        await capture($"play-{who}-map", .2);
        if (big.Card.GetGlobalRect() is var card)
        {
            await Pull(card.End - Vector2.One * 5, new Vector2(-300, -169));
            var now = big.Card.GetGlobalRect().Size;
            Check(now.X < card.Size.X - 100 && MathF.Abs(now.X / now.Y - card.Size.X / card.Size.Y) < .03f, $"the full map shrinks from {card.Size.X:0} to {now.X:0} at its corner");
            await Pull(big.Card.GetGlobalRect().End - Vector2.One * 5, new Vector2(300, 169));
        }
        Check(big.FoldButton.IsVisibleInTree() == tracks && mini.TrackButton.IsVisibleInTree() == tracks, tracks ? "trackers can hide the map and turn tracking off" : "without tracking there is no button to hide the map or turn it off");
        var compass = hud.Compass!;
        for (int i = 0; i < 8; i++)
        {
            float yaw = i * MathF.PI / 4 + .2f;
            compass.Follow(world.Player.GlobalPosition, yaw);
            string[] points = ["N", "NE", "E", "SE", "S", "SW", "W", "NW"];
            Check(points[(int)MathF.Round(compass.Heading / 45) % 8] == MapChrome.Facing(yaw), $"compass and map both say {MapChrome.Facing(yaw)}");
        }
        var bar = compass.GetGlobalRect();
        await Pull(bar.GetCenter(), new Vector2(-220, 10));
        Check(compass.GetGlobalRect().Position.DistanceTo(bar.Position + new Vector2(-220, 10)) < 12, $"the compass can be dragged, from {bar.Position} to {compass.GetGlobalRect().Position}");
        await Pull(compass.GetGlobalRect().GetCenter(), new Vector2(220, -10));
        if (!tracks) return _passed;

        float first = game.Tracker.Range;
        game.OpenSkillTunerForTest();
        await Frames(6);
        await capture("play-tuner", .2);
        for (int i = 0; i < 5; i++) game.SkillTuner!.Nudge(SkillDatabase.Track, 10);
        await Seconds(.5);
        Check(game.Tracker.Range > first * 3, $"raising the skill widens the ring from {first:0} to {game.Tracker.Range:0} m");
        int own = game.Character.OwnSkills()[SkillDatabase.Track], set = game.Character.GetSkill(SkillDatabase.Track);
        var save = new CharacterSave { DebugEnabled = true };
        save.Capture(world);
        save.DebugEnabled = true;
        save = System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(save))!;
        Check(save.Skills[SkillDatabase.Track] == own && save.DebugSkills![SkillDatabase.Track] == set && set == own + 50, $"the save keeps {own} as the skill and {set} as the debug value");
        game.Character.RestoreSave(save);
        Check(game.Character.GetSkill(SkillDatabase.Track) == set && game.Character.OwnSkills()[SkillDatabase.Track] == own, "both come back from it");
        save.DebugSkills = null;
        game.Character.RestoreSave(save);
        Check(game.Character.GetSkill(SkillDatabase.Track) == own, "a save without debug values loads");
        game.Character.SetDebugSkill(SkillDatabase.Track, set);
        await Seconds(.4);
        game.SkillTuner!.Hide();
        await Seconds(.4);
        // Out of the town, beside one creature and with others to find.
        var wild = game.Content.Npcs.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Def.IsAttackable).ToList();
        var by = wild.MaxBy(n => wild.Count(o => new Vector2(o.WorldX - n.WorldX, o.WorldZ - n.WorldZ).Length() is > 60 and < 130))!;
        world.Player.TeleportTo(new Vector3(by.WorldX + 3, world.ClosestFloor(by.WorldX + 3, by.WorldZ, by.WorldY, 6) + .1f, by.WorldZ));
        await Seconds(1.2);
        var rows = big.List.Rows;
        Check(rows.Count == game.Tracker.Contacts.Count && rows.Count > 3, $"the list has all {rows.Count}");
        int pick = Enumerable.Range(0, Math.Min(rows.Count, 13)).FirstOrDefault(i => rows[i].Distance > 60 && rows[i].Kind != ContactKind.Folk, Math.Min(4, rows.Count - 1));
        string id = rows[pick].Id;
        await Tools();
        await Dots();
        await Seconds(.4);
        pick = Enumerable.Range(0, rows.Count).FirstOrDefault(i => rows[i].Id == id, pick);
        id = rows[pick].Id;
        await Click(big.List.GetGlobalTransform() * new Vector2(200, (pick + .5f) * ContactList.RowHeight));
        Check(game.Tracker.FollowedId == id, $"a click follows {game.Tracker.Followed?.Name} at {game.Tracker.Followed?.Distance:0} m");
        await Seconds(.3);
        Check(compass.Lead is { } lead && MathF.Abs(lead) <= 180, $"the compass has a dot at {compass.Lead:0} degrees");
        var trail = game.Trail!;
        for (int i = 0; i < 300 && !trail.Glowing; i++) await Frames(1);
        Check(trail.Glowing && trail.Arrived, $"a trail of {trail.WayForTest.Count} points found in {trail.SearchMs:0} ms leads there");
        await capture("play-ranger-followed", .4);
        hud.ToggleWorldMap();
        var way = trail.WayForTest.ToArray();
        var straight = way[0].DistanceTo(way[^1]);
        float length = way.Zip(way.Skip(1), (a, b) => a.DistanceTo(b)).Sum(), off = way.Average(p => MathF.Abs(p.Y - world.ClosestFloor(p.X, p.Z, p.Y, 3)));
        Check(off < .25f, $"it lies on the ground, {off:0.00} m off on average, {length:0} m long for {straight:0} m straight");
        await capture("play-trail-play", .8);
        var camera = new Camera3D { Fov = 60, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        hud.Hide();
        for (int shot = 0; shot < 3; shot++)
        {
            int i = Math.Min(way.Length - 2, 6 + shot * way.Length / 4);
            var ahead = way[Math.Min(way.Length - 1, i + 14)] - way[i];
            var from = way[i] - ahead.Normalized() * 5 + Vector3.Up * 2.4f;
            camera.GlobalPosition = from;
            camera.LookAt(way[i] + ahead * .7f);
            await capture($"play-trail-{shot}", .6);
        }
        hud.Show();
        game.FollowTrail(null);
        await Seconds(1);
        Check(!trail.Glowing && compass.Lead == null, "it goes out when nothing is followed, and the dot too");
        camera.QueueFree();
        world.CameraRig.Camera.MakeCurrent();
        game.FollowTrail(id);
        await Seconds(.5);
        if (game.Tracker.Followed is { } goal)
        {
            world.Player.TeleportTo(new Vector3(goal.X + 4, world.ClosestFloor(goal.X + 4, goal.Z, goal.Y, 6) + .1f, goal.Z));
            await Seconds(.8);
            Check(game.Tracker.FollowedId == null && game.Tracker.CanTrack && compass.Lead == null, "within 10 m the trail ends and tracking goes on");
            game.FollowTrail(goal.Id);
            Check(game.Tracker.FollowedId == null, "a creature right here is not followed");
        }
        else Check(false, "the creature can be followed again");
        await Click(mini.TrackButton.GetGlobalRect().GetCenter());
        await Seconds(.5);
        Check(game.Tracker is { Off: true, CanTrack: false } && mini.TrackButton.Visible, "the mini map turns tracking off");
        hud.ToggleWorldMap();
        await capture("play-ranger-off", .4);
        hud.ToggleWorldMap();
        await Click(mini.TrackButton.GetGlobalRect().GetCenter());
        await Seconds(.5);
        Check(game.Tracker.CanTrack, "and on again");
        return _passed;

        // Pointing at a dot, clicking it, and dragging the map from under it.
        async Task Dots()
        {
            void Move(Vector2 to, Vector2 by, bool held) => view.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to, Relative = by, ButtonMask = held ? MouseButtonMask.Left : 0 }, true);
            void Press(Vector2 to, bool down) => view.PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = down, Position = to, GlobalPosition = to, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
            game.FollowTrail(null);
            await Seconds(.3);
            float near = mini.View.Zoom;
            foreach (var (map, what) in new[] { (big.View, "full"), (mini.View, "mini"), (mini.View, "zoomed out mini") })
            {
                if (what.StartsWith("zoomed")) { map.Zoom = MapChrome.MiniZooms[0]; await Seconds(.3); }
                var inside = new Rect2(map.Size * .2f, map.Size * .6f);
                var c = game.Tracker.Contacts.FirstOrDefault(c => c.Distance > 14 && inside.HasPoint(map.SpotOf(c)));
                if (c.Id == null) { Check(false, $"a creature is on the {what} map"); continue; }
                Vector2 Spot() => map.GetGlobalTransform() * map.SpotOf(game.Tracker.Contacts.First(o => o.Id == c.Id));
                Move(Spot(), Vector2.One, false);
                await Seconds(.2);
                Check(map.Under.Any(u => u.Contact.Id == c.Id), $"pointing at {c.Name} on the {what} map names it, with {map.Under.Count - 1} more, on a dot of {map.DotOnScreen:0.0} pixels");
                await capture($"play-dot-{what}", .2);
                string wanted = map.Pointed?.Id ?? "";
                Press(Spot(), true);
                await Frames(2);
                Press(Spot(), false);
                await Seconds(.3);
                Check(game.Tracker.FollowedId != null && (game.Tracker.FollowedId == wanted || game.Tracker.FollowedId == c.Id), $"a click on the {what} map follows it");
                Move(Spot(), Vector2.One, false);
                await Seconds(.2);
                game.FollowTrail(map.Pointed?.Id);
                await Frames(2);
                Press(Spot(), true);
                await Frames(2);
                Press(Spot(), false);
                await Seconds(.3);
                Check(game.Tracker.FollowedId == null, "and a second click lets it go");
            }
            mini.View.Zoom = near;
            float zoom = big.View.Zoom;
            big.View.Zoom = 4;
            await Seconds(.4);
            var window = big.Card.GetGlobalRect();
            var middle = big.View.GetGlobalRect().GetCenter();
            var before = big.View.Center;
            Press(middle, true);
            for (int i = 1; i <= 10; i++) { Move(middle + new Vector2(-20, 8) * i, new Vector2(-20, 8), true); await Frames(1); }
            Press(middle + new Vector2(-200, 80), false);
            await Seconds(.3);
            Check(big.Card.GetGlobalRect().IsEqualApprox(window) && big.View.Center.DistanceTo(before) > 5 && big.View.Panned && big.CenterButton.Visible && game.Tracker.FollowedId == null,
                $"a drag moves the map by {big.View.Center.DistanceTo(before):0} m and not the window, and picks nothing");
            await capture("play-panned", .2);
            await Click(big.CenterButton.GetGlobalRect().GetCenter());
            await Seconds(.3);
            Check(!big.View.Panned && !big.CenterButton.Visible && big.View.Center.DistanceTo(before) < 2, "Center on me brings it back");
            var head = big.Card.GetGlobalTransform() * new Vector2(300, 60);
            Press(head, true);
            for (int i = 1; i <= 6; i++) { Move(head + new Vector2(10, 5) * i, new Vector2(10, 5), true); await Frames(1); }
            Press(head + new Vector2(60, 30), false);
            await Seconds(.3);
            Check(big.Card.GetGlobalRect().Position.DistanceTo(window.Position) > 10, "a drag on the header still moves the window");
            big.View.Zoom = zoom;
        }

        // The search, the order and the kinds in the open window, locked and unlocked by the debug buttons.
        async Task Tools()
        {
            int skill = game.Character.GetSkill(SkillDatabase.Track);
            async Task To(int value) { game.Character.SetDebugSkill(SkillDatabase.Track, value); game.Tracker.LookSoon(); await Seconds(.4); }
            await To(TrackingRules.SearchSkill - 1);
            Check(!big.Search.Editable && big.OrderButton(ContactOrder.Name).Disabled && !big.KindButton(ContactKind.Beast).Visible, "with little skill all three are locked");
            await capture("play-ranger-locked", .1);
            await To(TrackingRules.KindSkill);
            Check(big.Search.Editable && !big.OrderButton(ContactOrder.Name).Disabled && big.KindButton(ContactKind.Beast).Visible, "at 100 all three are open");
            int before = big.List.Rows.Count;
            await Click(big.Search.GetGlobalRect().GetCenter());
            string word = big.List.Rows[0].Name.Split(' ')[^1];
            foreach (char letter in word) view.PushInput(new InputEventKey { Pressed = true, Unicode = letter, Keycode = (Key)char.ToUpperInvariant(letter) }, true);
            await Seconds(.4);
            Check(hud.WorldMapVisible && big.Search.Text == word && big.List.Rows.Count > 0 && big.List.Rows.All(r => r.Name.Contains(word)), $"typing {word} leaves {big.List.Rows.Count} of {before}");
            await capture("play-ranger-search", .1);
            big.Search.Text = "";
            game.Tracker.Filter.Text = "";
            big.Search.ReleaseFocus();
            await Click(big.OrderButton(ContactOrder.Name).GetGlobalRect().GetCenter());
            await Seconds(.3);
            Check(big.List.Rows.Zip(big.List.Rows.Skip(1)).All(p => string.Compare(p.First.Name, p.Second.Name, StringComparison.OrdinalIgnoreCase) <= 0), "a click sorts by name");
            var kind = big.List.Rows[0].Kind;
            await Click(big.KindButton(kind).GetGlobalRect().GetCenter());
            await Seconds(.3);
            Check(big.List.Rows.All(r => r.Kind != kind), $"{kind} can be hidden");
            await capture("play-ranger-sorted", .1);
            await Click(big.KindButton(kind).GetGlobalRect().GetCenter());
            await Click(big.OrderButton(ContactOrder.Distance).GetGlobalRect().GetCenter());
            await Click(big.FoldButton.GetGlobalRect().GetCenter());
            await Seconds(.4);
            Check(big.Folded && !big.Card.Visible && big.List.IsVisibleInTree() && big.List.Rows.Count > 0, "the map can be hidden, and the list stays");
            await capture("play-ranger-folded", .1);
            await To(0);
            Check(!big.Folded && big.Card.Visible && !big.ListShown, "someone who cannot track has the map back");
            await To(skill);
            Check(big.Folded, "and with the skill it is hidden again");
            await Click(big.SmallCard.GetGlobalTransform() * new Vector2(414, 50));
            await Seconds(.4);
            Check(!big.Folded && big.Card.Visible && big.ListShown, "Show map brings it back");
        }
    }

    /// <summary>What tracking costs in the loaded zone, taken in turns so that other programs weigh on all parts equally.</summary>
    internal static async Task<bool> Timings(GameplaySession game, WorldSession world)
    {
        _passed = true;
        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        var hud = world.Hud;
        for (int i = 0; i < 600 && !hud.Minimap.View.HasMap; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        await game.ToSignal(game.GetTree().CreateTimer(3), SceneTreeTimer.SignalName.Timeout);
        int most = SkillDatabase.GetFinalCap(game.Character, SkillDatabase.Track);
        string[] parts = ["not tracking", "tracking all", "following a trail", "full map, not tracking", "full map, tracking and following", "not tracking again", "compass drawn anew each frame", "no compass"];
        var viewport = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(viewport, true);
        var times = parts.Select(_ => new List<double>()).ToArray();
        var gpu = parts.Select(_ => new List<double>()).ToArray();
        for (int turn = 0; turn < 7; turn++)
            for (int part = 0; part < parts.Length; part++)
            {
                bool tracking = part is 1 or 2 or 4;
                game.Character.SetDebugSkill(SkillDatabase.Track, tracking ? most : 0);
                game.Tracker.LookSoon();
                hud.Compass!.Visible = part != 7;
                if (hud.WorldMapVisible != (part is 3 or 4)) hud.ToggleWorldMap();
                for (int i = 0; i < 12; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (part is 2 or 4) game.FollowTrail(game.Tracker.Contacts.LastOrDefault(c => c.Distance < 250).Id);
                await game.ToSignal(game.GetTree().CreateTimer(.5), SceneTreeTimer.SignalName.Timeout);
                var clock = System.Diagnostics.Stopwatch.StartNew();
                double last = 0;
                while (clock.Elapsed.TotalSeconds < .9)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    if (part == 6) hud.Compass.QueueRedraw();
                    double now = clock.Elapsed.TotalMilliseconds;
                    times[part].Add(now - last);
                    last = now;
                    gpu[part].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(viewport));
                }
                if (turn == 0) GD.Print($"MAP {parts[part]}: {game.Tracker.Contacts.Count} of {game.Tracker.Living} within {game.Tracker.Range:0} m, trail {game.Trail!.Glowing}, search {game.Trail.SearchMs:0} ms");
            }
        for (int part = 0; part < parts.Length; part++)
        {
            var all = times[part].Order().ToArray();
            GD.Print($"MAP {world.ZoneCode} {parts[part]}: median {all[all.Length / 2]:0.00} ms, average {all.Average():0.00}, slowest 1% {all[(int)(all.Length * .99)]:0.00}, {all.Length} frames, graphics card {gpu[part].Order().ElementAt(gpu[part].Count / 2):0.00} ms");
        }
        // The work itself, without the noise of whole frames.
        game.Character.SetDebugSkill(SkillDatabase.Track, most);
        for (int skill = 0; skill < 2; skill++)
        {
            if (skill == 0) game.Character.SetDebugSkill(SkillDatabase.Track, 0);
            else game.Character.SetDebugSkill(SkillDatabase.Track, most);
            game.Tracker.LookSoon();
            var feet = world.Player.GlobalPosition;
            game.TickTrackingForTest(.3f, feet);
            const int rounds = 2000;
            var clock = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < rounds; i++) game.TickTrackingForTest(1 / 100f, feet);
            GD.Print($"MAP {(skill == 0 ? "not tracking" : "tracking")}: the tracker's own work is {clock.Elapsed.TotalMilliseconds / rounds:0.0000} ms a frame");
        }
        return true;
    }
}

using System.Numerics;
using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.World;
using Godot;
using Vector2 = System.Numerics.Vector2;
using Vector3 = System.Numerics.Vector3;
using EqPlace = CampCheck.Game.Quests.EqPlace;

namespace CampCheck.Diagnostics;

/// <summary>
/// Compares a joined zone with the zones it is made of. CAMP_CHECK_JOINED_ONLY=commonlands compares what lives there and what the
/// scripts do, and with all three zones prepared also the ground under every place, the seam, the waters and the zone lines.
/// </summary>
internal static class JoinedZoneChecks
{
    internal static bool Run(string code, string cache, string assets)
    {
        var zone = JoinedZones.Find(code) ?? throw new ArgumentException("no joined zone " + code);
        int wrong = 0;
        void Check(bool ok, string what) { if (!ok) wrong++; GD.Print($"JOINED {(ok ? "ok  " : "FAIL")} {what}"); }

        var all = ZonePopulation.Load(code)!;
        var places = new List<(ZonePart Part, string What, Vector3 At)>();
        int types = 0, points = 0, routes = 0, ground = 0, events = 0, conditions = 0;
        foreach (var part in zone.Parts)
        {
            var own = ZonePopulation.Load(part.Code) ?? ZonePopulation.LoadQuests(part.Code);
            string name = ZoneExits.OldNameOf(part.Code);
            types += own.Types.Count; points += own.Points.Count; routes += own.Routes.Count; ground += own.Ground.Count; events += own.Events.Count; conditions += own.Conditions.Count;
            Check(own.Types.Keys.All(all.Types.ContainsKey) && own.Types.Keys.All(t => JoinedContent.HomeOf(code, t) == part.Code), $"{own.Types.Count} creatures of {name}");

            var there = all.Points.Concat(all.Triggers).Where(p => p.Point!.Event == null).ToDictionary(p => p.SourcePoint!.Value);
            int off = 0;
            foreach (var p in own.Points.Concat(own.Triggers).Where(p => p.Point!.Event == null))
            {
                if (!there.TryGetValue(p.SourcePoint!.Value, out var twin) || !Near(twin.EqX, p.EqX + part.ShiftX) || !Near(twin.EqY, p.EqY + part.ShiftY) || !Near(twin.EqZ, p.EqZ + part.ShiftZ) || twin.SpawnYaw != p.SpawnYaw
                    || twin.RespawnSeconds != p.RespawnSeconds || !Same(own, p.RoamPathId, twin.RoamPathId, part)
                    || !twin.Point!.Group.Entries.SequenceEqual(p.Point!.Group.Entries) || zone.Number(part, p.Point.Condition) != twin.Point.Condition || !SameBox(p.Point.Group.Box, twin.Point.Group.Box, part)) off++;
                places.Add((part, p.Name, new(p.EqX, p.EqY, p.EqZ)));
                if (p.RoamPathId != null) foreach (var w in Stops(own, p.RoamPathId, part)) places.Add((part, p.Name + " on its way", new(w.EqWaypoint![0], w.EqWaypoint[1], w.EqWaypoint[2])));
            }
            Check(off == 0, $"{own.Points.Count + own.Triggers.Count} spawn points of {name} with their routes, areas, timers and hours, {off} wrong");
            for (int i = 0, first = all.Events.Count - 0; i < own.Events.Count; i++)
            {
                var e = own.Events[i];
                var twin = all.Events.FirstOrDefault(x => x.On.SequenceEqual(e.On) && x.Spawn.SequenceEqual(e.Spawn) && x.Points.Count == e.Points.Count);
                Check(twin != null && (!e.HasPlaces || e.Points.Zip(twin.Points).All(x => Near(x.Second.EqX, x.First.EqX + part.ShiftX) && Near(x.Second.EqY, x.First.EqY + part.ShiftY))), $"event {i + 1} of {name}");
            }
            foreach (var g in own.Ground)
                Check(all.Ground.Any(x => x.Item == g.Item && Near(x.X1, g.X1 + part.ShiftX) && Near(x.X2, g.X2 + part.ShiftX) && Near(x.Y1, g.Y1 + part.ShiftY) && Near(x.Z, g.Z + part.ShiftZ)), $"item {g.Item} on the ground of {name}");

            var doors = ZoneDoorData.Load(code);
            foreach (var d in ZoneDoorData.Load(part.Code))
            {
                // Where the zones overlap, both have the same door, and one is enough.
                if (zone.At(d.X + part.ShiftX, d.Y + part.ShiftY) != part) continue;
                bool lost = !doors.Any(x => x.Id == zone.Number(part, d.Id) && Near(x.X, d.X + part.ShiftX) && Near(x.Y, d.Y + part.ShiftY) && Near(x.Z, d.Z + part.ShiftZ));
                if (lost) Check(false, $"door {d.Id} of {name} at {d.X} {d.Y}");
            }
            Check(true, $"{ZoneDoorData.Load(part.Code).Length} doors of {name}");
            foreach (var type in own.Types.Values)
            {
                var def = new NpcDef().As(type, type.Level);
                var twin = def.Copy();
                twin.OldZone = JoinedContent.OwnListOf(code, type.Id);
                if (LootTables.Find(part.Code, def) != LootTables.Find(code, twin)) Check(false, "loot of " + type.Name);
                if (MobClassDatabase.Find(type.Id, part.Code, type.Name, type.Level).Class != MobClassDatabase.Find(type.Id, code, type.Name, type.Level).Class) Check(false, "class of " + type.Name);
                if (MerchantStock.For(part.Code, def).Count != MerchantStock.For(code, twin).Count) Check(false, "wares of " + type.Name);
                if (QuestScripts.Find(part.Code, type.Id, type.Name) != QuestScripts.Find(code, type.Id, type.Name)) Check(false, "script of " + type.Name);
            }
            var (did, differs) = Scripts(zone, part, own);
            Check(differs.Count == 0, $"scripts of {name} do {did} things at a place{string.Concat(differs.Take(6).Select(d => "\n  " + d))}");
        }
        Check(all.Types.Count == types && all.Points.Count == points && all.Routes.Count == routes && all.Ground.Count == ground && all.Events.Count == events && all.Conditions.Count == conditions,
            $"in all {all.Types.Count} creatures, {all.Points.Count} points, {all.Routes.Count} routes, {all.Events.Count} events, {all.Ground.Count} items on the ground");

        // Greater Faydark's people are in a list of its own.
        if (zone.Part("gfaydark") is { } faydark && ZonePopulation.Merge(faydark.Code, "", ClassicZoneContentDatabase.GetZone(faydark.Code)) is { } list && ZonePopulation.Merge(code, "", null) is { } whole)
        {
            var before = list.Npcs.Where(n => list.Scripted?.Points.Contains(n) != true).ToList();
            var now = whole.Npcs.Where(n => n.OldZone == faydark.Code && whole.Scripted?.Points.Contains(n) != true).ToList();
            Check(now.Count > 100 && before.Count == now.Count && before.Zip(now).All(n => n.First.Name == n.Second.Name && n.First.EqX == n.Second.EqX && n.First.EqY == n.Second.EqY && n.First.EqZ == n.Second.EqZ && n.First.RoamPathId == n.Second.RoamPathId),
                $"{before.Count} creatures of the own list of {ZoneExits.OldNameOf(faydark.Code)}, {now.Count} here");
            Check(now.All(n => n.RoamPathId == null || whole.RoamPaths.Any(r => r.Id == n.RoamPathId)), "and their routes");
            int bare = before.Zip(now).Count(n => LootTables.Find(faydark.Code, n.First) != LootTables.Find(code, n.Second) || MerchantStock.For(faydark.Code, n.First).Count != MerchantStock.For(code, n.Second).Count);
            Check(bare == 0, $"with their loot and wares, {bare} differ");
            places.AddRange(now.Where(n => n.HasEqCoords).Select(n => (faydark, n.Name, new Vector3(n.EqX, n.EqY, n.EqZ))));
        }

        if (!zone.Trial) Switched(zone, Check);
        else Check(zone.Parts.Select(p => p.Code).Append(code).All(ZoneExits.Zones.Contains) && !ZoneExits.Zones.Any(z => ZoneExits.Of(z).Values.Any(e => e.To == code)), "it stands beside the old zones, and no way leads to it");

        if (zone.Parts.Select(p => p.Code).Append(code).All(z => CacheLayout.IsCacheCurrent(cache, z))) Ground(zone, cache, assets, places, Check);
        else GD.Print("JOINED the ground was not compared, because not all of the zones are prepared");
        GD.Print($"JOINED {code}: {wrong} issues");
        return wrong == 0;

        // The stops of a route, without those that a rock wall has cut off.
        List<PathPointDef> Stops(ZonePopulation own, string route, ZonePart part)
        {
            var stops = own.Routes.Find(r => r.Id == route)!.Points;
            var left = stops.Where(w => !zone.Cliffs || zone.At(w.EqWaypoint![0] + part.ShiftX, w.EqWaypoint[1] + part.ShiftY) == part || zone.Opening?.Has(w.EqWaypoint[0] + part.ShiftX, w.EqWaypoint[1] + part.ShiftY) == true).ToList();
            return left.Count > 0 ? left : stops;
        }
        bool Same(ZonePopulation own, string? route, string? twin, ZonePart part)
        {
            if (route == null || twin == null) return route == twin;
            var a = own.Routes.Find(r => r.Id == route)!;
            var stops = Stops(own, route, part);
            return all.Routes.Find(r => r.Id == twin) is { } b && a.Wander == b.Wander && a.Pause == b.Pause && stops.Count == b.Points.Count && stops.Zip(b.Points).All(p =>
                Near(p.Second.EqWaypoint![0], p.First.EqWaypoint![0] + part.ShiftX) && Near(p.Second.EqWaypoint[1], p.First.EqWaypoint[1] + part.ShiftY) && Near(p.Second.EqWaypoint[2], p.First.EqWaypoint[2] + part.ShiftZ) && p.Second.WaitSeconds == p.First.WaitSeconds);
        }
        static bool SameBox(float[]? a, float[]? b, ZonePart part) => a == null || b == null ? a == b : Near(b[0], a[0] + part.ShiftX) && Near(b[1], a[1] + part.ShiftX) && Near(b[2], a[2] + part.ShiftY) && Near(b[3], a[3] + part.ShiftY);
    }

    /// <summary>Nothing leads to the old zones any more, and a character from before stands at the same spot.</summary>
    private static void Switched(JoinedZone zone, Action<bool, string> check)
    {
        bool Old(string? to) => to != null && JoinedZones.Around(to) != null;
        check(!ZoneExits.Zones.Any(Old) && !ZonePopulation.Codes.Any(Old) && !MobCatalog.Catalog.Mobs.Any(m => Old(m.Zone)), "the old zones are in no list");
        var ways = ZoneExits.Zones.SelectMany(z => ZoneExits.Of(z).Values.Select(e => e.To)).Concat(ZoneExits.Portals.Select(p => p.To.To)).Concat(ZoneExits.Spells.Select(s => s.At?.To))
            .Concat(ZoneDoorData.Zones.SelectMany(ZoneDoorData.Load).Select(d => d.To?.Zone)).Concat(AbilityDatabase.All.Select(a => a.Destination?.Zone)).OfType<string>().ToList();
        check(!ways.Any(Old) && ways.Contains(zone.Code), $"{ways.Count} ways, {ways.Count(w => w == zone.Code)} lead to {zone.Name} and {ways.Count(Old)} to the old zones {string.Join(" ", ways.Where(Old).Distinct())}");
        foreach (var part in zone.Parts)
        {
            string id = Guid.NewGuid().ToString("N");
            var save = new CharacterSave
            {
                Id = id, Level = 5, Zone = part.Code, Location = [10, 5, 300, 1], Draft = new() { Name = "Old" }, Corpses = [new() { Zone = part.Code, X = 10, Z = 300 }],
                ZoneLoot = new() { [part.Code] = [new() { X = 10, Z = 300 }] }, QuestRecord = new() { Bind = new(part.Code, 984, -33, 3, 0) },
            };
            save.QuestRecord.Notes.Add(new() { Id = part.Code + "|1|x", ZoneName = "old" });
            string text = System.Text.Json.JsonSerializer.Serialize(save);
            var now = CharacterSave.Parse(text, id);
            float x = 10 - part.ShiftY * .3048f, z = 300 + part.ShiftX * .3048f;
            check(now.Zone == zone.Code && Near(now.Location[0], x) && Near(now.Location[2], z) && now.Corpses![0].Zone == zone.Code && Near(now.Corpses[0].Z, z) && !now.ZoneLoot.ContainsKey(part.Code)
                && Near(now.ZoneLoot[zone.Code][0].Z, z) && now.QuestRecord!.Bind == new SpellDestination(zone.Code, 984 + part.ShiftX, -33 + part.ShiftY, 3, 0) && now.QuestRecord.Notes[0].Id == zone.Code + "|1|x"
                && CharacterSave.Parse(System.Text.Json.JsonSerializer.Serialize(now), id).Location[2] == now.Location[2], $"a character saved in {ZoneExits.OldNameOf(part.Code)} moves with bind point, corpse and notes to {z:0.0}, once");
        }
    }

    private static bool Near(float a, float b) => MathF.Abs(a - b) < .01f;

    /// <summary>What a script listens for.</summary>
    private static IEnumerable<string> Said(string path)
        => System.Text.RegularExpressions.Regex.Matches(QuestScripts.Read(path) ?? "", "findi\\(\"([^\"]+)\"\\)").Select(m => m.Groups[1].Value).Distinct();

    /// <summary>Lets every script run in its own zone and in the joined one, and compares where it sends, puts and brings things.</summary>
    private static (int Did, List<string> Differs) Scripts(JoinedZone zone, ZonePart part, ZonePopulation own)
    {
        int did = 0;
        var differs = new List<string>();
        foreach (var type in own.Types.Values.Where(t => QuestScripts.Find(part.Code, t.Id, t.Name) != null))
        {
            var wants = QuestScripts.WantedBy(QuestScripts.Find(part.Code, type.Id, type.Name)!).ToList();
            HashSet<(string, int, int, EqPlace)> Play(string code, float x, float y, float z)
            {
                var stage = new QuestChecks.Stage(code) { Points = 1500 };
                var engine = new QuestEngine(stage);
                // Chance decides in some scripts, so each gets many tries.
                for (int round = 0; round < 60; round++)
                {
                    var npc = stage.Spawn(type.Id, 0, new EqPlace(x, y, z, 0))!;
                    stage.Stands = new EqPlace(x + 5, y, z, 0);
                    engine.Fire(npc, "spawn");
                    engine.Say(npc, "Hail, " + npc.Name);
                    foreach (string said in Said(QuestScripts.Find(part.Code, type.Id, type.Name)!)) engine.Say(npc, said);
                    foreach (int signal in (int[])[1, 2, 3]) engine.Fire(npc, "signal", e => { e["signal"] = signal; e["data"] = ""; });
                    for (int stop = 0; stop < 30 && round < 5; stop++) engine.Fire(npc, "waypoint_arrive", e => { e["wp"] = stop; e["gridid"] = round; });
                    foreach (int item in wants) engine.Trade(npc, [item, item, item, item], 0);
                    if (wants.Count > 0) engine.Trade(npc, wants.Take(4).ToList(), 100000);
                    for (int i = 0; i < 4; i++) { stage.Time += 700; engine.Tick(1); }
                    if (npc.IsAlive) engine.Die(npc, true);
                    foreach (var other in stage.Living.ToList()) { engine.Leave(other); other.IsAlive = false; }
                }
                return stage.Done;
            }
            static EqPlace Round(EqPlace p) => new(MathF.Round(p.X), MathF.Round(p.Y), MathF.Round(p.Z), MathF.Round(p.Heading));
            HashSet<(string, int, int, EqPlace)> Then() => Play(part.Code, 1000, 10, 3).Select(d => (d.Item1, d.Item2, zone.Number(part, d.Item3), d.Item1 == "walks" ? default : Round(d.Item4 with { X = d.Item4.X + part.ShiftX, Y = d.Item4.Y + part.ShiftY, Z = d.Item4.Z + part.ShiftZ }))).ToHashSet();
            var before = Then();
            HashSet<(string, int, int, EqPlace)> Now() => Play(zone.Code, 1000 + part.ShiftX, 10 + part.ShiftY, 3 + part.ShiftZ).Select(d => (d.Item1, d.Item2, d.Item3, Round(d.Item4))).ToHashSet();
            var after = Now();
            // Something that comes once in a hundred deaths may need more tries.
            for (int i = 0; i < 12 && !before.SetEquals(after); i++) { before.UnionWith(Then()); after.UnionWith(Now()); }
            did += before.Count(d => d.Item2 != type.Id || d.Item1 != "comes");
            differs.AddRange(before.Except(after).Select(d => $"{type.Name}: only before {d}").Concat(after.Except(before).Select(d => $"{type.Name}: only now {d}")));
        }
        return (did, differs);
    }

    // ------------------------------------------------------------------------------------------------ light and weather

    /// <summary>
    /// Each old zone keeps its own light and weather, and they change softly at the borders. CAMP_CHECK_JOINED_ONLY=light:faydwer,
    /// with a display also pictures of each old zone.
    /// </summary>
    internal static async Task<bool> Light(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        var zone = JoinedZones.Find(world.ZoneCode)!;
        int wrong = 0;
        void Check(bool ok, string what) { if (!ok) wrong++; GD.Print($"JOINED {(ok ? "ok  " : "FAIL")} {what}"); }
        var tree = world.WorldRoot.GetTree();
        async Task Wait(double seconds) => await tree.ToSignal(tree.CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        game.ActionBar.Hide(); game.Chat.Hide(); world.Hud.Hide();
        var player = world.Player!;
        player.InputEnabled = false;
        player.SetDebugMovement(true, true);
        var camera = new Camera3D { Fov = 65, Far = 2500 };
        world.WorldRoot.AddChild(camera);
        camera.MakeCurrent();
        world.Sky.EyesForTest = Game.Characters.NightSight.None;
        Weather.Force(zone.Code, Falling.Dry, 1);
        foreach (double hour in (double[])[13, 0])
        {
            GameClock.SkipTo(hour);
            foreach (var part in zone.Parts)
            {
                // By a creature near the middle of those that stand in the open.
                var own = game.Content.Npcs.Where(n => n.IsAlive && world.OldZoneAt(new(n.WorldX, 0, n.WorldZ)) == part.Code && !game.IsWet(new(n.WorldX, n.WorldY, n.WorldZ))
                    && ZoneSky.SharesForTest(zone.Code, new(n.WorldX, 0, n.WorldZ))[part.Code] == 1f && ZoneSky.Reach(new(n.WorldX, n.WorldY + 2, n.WorldZ)) > .9f).ToList();
                if (own.Count == 0) { Check(false, "a place in " + part.Code); continue; }
                var middle = new Vector2(own.Average(n => n.WorldX), own.Average(n => n.WorldZ));
                var by = own.MinBy(n => new Vector2(n.WorldX - middle.X, n.WorldZ - middle.Y).Length())!;
                var at = new Godot.Vector3(by.WorldX, by.WorldY + 2.5f, by.WorldZ);
                player.TeleportTo(at + Godot.Vector3.Up * 40);
                camera.LookAtFromPosition(at, at + new Godot.Vector3(20, 3, 12));
                await Wait(.7);
                var mood = ZoneMood.Of(part.Code);
                var (look, alone) = (world.Sky.Look, SkyLook.Of(mood, GameClock.TimeOfDay, default));
                Check(MathF.Abs(look.Light.G - alone.Light.G) < .01f && MathF.Abs(look.Fog.R - alone.Fog.R) < .01f && MathF.Abs(look.FogDensity - alone.FogDensity) < .0001f && MathF.Abs(look.Cover - alone.Cover) < .01f,
                    $"{ZoneExits.OldNameOf(part.Code)} at {hour}: light {look.Light.G:0.00}, sun {look.ShineEnergy:0.00}, fog {look.FogDensity:0.0000}, as in the old zone ({alone.Light.G:0.00}, {alone.ShineEnergy:0.00}, {alone.FogDensity:0.0000})");
                Check(world.Sky.CanopyForTest == (mood.Canopy != null), $"dark air at the treetops: {world.Sky.CanopyForTest}");
                if (capture != null) await capture($"light-{zone.Code}-{part.Code}-{hour}", .5);
            }
        }
        // Over each border, a step of 7 meters is a second of running.
        foreach (var seam in zone.Seams.Where(s => s.To - s.From > 200))
        {
            float middle = Math.Clamp((Math.Max(seam.From, -12000) + Math.Min(seam.To, 14000)) / 2, Math.Max(seam.From, -12000), 14000), most = 0;
            SkyLook? last = null;
            Dictionary<string, float>? first = null, end = null;
            for (float along = -260; along <= 260; along += 23)
            {
                var at = seam.AlongX ? new Godot.Vector3(-middle * .3048f, 0, (seam.At + along) * .3048f) : new Godot.Vector3(-(seam.At + along) * .3048f, 0, middle * .3048f);
                var shares = ZoneSky.SharesForTest(zone.Code, at);
                if (MathF.Abs(shares.Values.Sum() - 1) > .001f) Check(false, $"the shares at {at} make {shares.Values.Sum()}");
                SkyLook? look = null;
                float sum = 0;
                foreach (var (code, share) in shares.Where(s => s.Value > 0)) { sum += share; var own = SkyLook.Of(ZoneMood.Of(code), 13, default); look = look?.Toward(own, share / sum) ?? own; }
                if (last is { } l) most = MathF.Max(most, MathF.Abs(l.Light.G - look!.Value.Light.G));
                last = look;
                first ??= shares;
                end = shares;
            }
            Check(most < .08f, $"over the border at {(seam.AlongX ? "X" : "Y")} {seam.At} the light changes by at most {most:0.000} in a second of running, from {string.Join("+", first!.Where(s => s.Value > 0).Select(s => s.Key))} to {string.Join("+", end!.Where(s => s.Value > 0).Select(s => s.Key))}");
        }
        if (zone.SeaFog is { } fog)
        {
            // On the island in the middle of it, by day and by night, and on the way there from the land.
            Godot.Vector3 In(float x, float y) => new(-y * .3048f, 0, x * .3048f);
            foreach (double hour in (double[])[13, 0])
            {
                GameClock.SkipTo(hour);
                var over = In(2728, 3518) with { Y = 5 };
                player.TeleportTo(over + Godot.Vector3.Up * 40);
                camera.LookAtFromPosition(over, over + Godot.Vector3.Back * 20);
                await Wait(.7);
                Check(MathF.Abs(world.Sky.Look.FogDensity - fog.Density) < .0001f && world.Sky.Look.FogSky > .99f, $"fog over the sea at {hour}: {world.Sky.Look.FogDensity:0.0000}, it lets {MathF.Exp(-world.Sky.Look.FogDensity * 500):P2} through from 500 meters");
            }
            float step = 0, before = 0, inland = zone.Parts.Max(p => ZoneSky.AtSea(fog, In(p.ShiftX, p.ShiftY)));
            for (float y = 2000; y < 3600; y += 23) { float now = ZoneSky.AtSea(fog, In(2728, y)); step = MathF.Max(step, now - before); before = now; }
            Check(before == 1 && step < .1f && inland == 0, $"it closes in by at most {step:P0} in a second of running, and there is none on land");
        }
        if (zone.FogBanks.Length > 0)
        {
            int covered = game.Content.Npcs.Count(n => zone.FogBanks.Any(b => b.Land.Has(n.WorldZ / .3048f, -n.WorldX / .3048f)));
            Check(covered == 0 && world.WorldRoot.FindChild("Banks", true, false) != null, $"{zone.FogBanks.Length} banks of fog before cut-off edges, {covered} creatures in them");
        }
        // Weather: what is set by hand counts everywhere, and by itself it comes and goes together.
        Weather.Force(zone.Code, Falling.Rain, 3);
        Check(zone.Parts.All(p => Weather.IsForced(JoinedZones.AreaOf(zone.Code, p.Code)) && Weather.At(JoinedZones.AreaOf(zone.Code, p.Code), GameClock.Exact + 30) is { Kind: Falling.Rain, Strength: 1 }), "rain by hand falls in all of it");
        Weather.Release(zone.Code);
        Weather.Forget();
        foreach (var part in zone.Parts)
        {
            string area = JoinedZones.AreaOf(zone.Code, part.Code);
            int storms = 0, with = 0, falls = 0;
            string kinds = "";
            for (long s = 0; s < 400; s++)
                if (Weather.StormOf(area, s) is { } storm) { storms++; if (Weather.StormOf(JoinedZones.AreaOf(zone.Code, zone.Parts[0].Code), s) is { } same && same.From == storm.From) with++; }
            for (double t = 0; t < 4000; t++) if (Weather.At(area, t * 37) is { Strength: > 0 } now) { falls++; if (!kinds.Contains(now.Kind.ToString())) kinds += now.Kind + " "; }
            var mood = ZoneMood.Of(part.Code);
            Check(storms == with && kinds.Contains("Snow") == (mood.Snow.Any(c => c.Percent > 0)), $"{ZoneExits.OldNameOf(part.Code)}: {falls / 40}% of the time {kinds}, {storms} great storms of the kind {mood.Storm}, {with} together with the first part");
        }
        world.Sky.EyesForTest = null;
        GD.Print($"JOINED light of {zone.Code}: {wrong} issues");
        return wrong == 0;
    }

    /// <summary>
    /// Whether one gets on foot from one old zone deep into the next: from spawn point to spawn point, over every border.
    /// CAMP_CHECK_JOINED_ONLY=walk:desertofro. Without a world, from the prepared files.
    /// </summary>
    internal static bool Walk(string code, string cache, string assets)
    {
        var zone = JoinedZones.Find(code) ?? throw new ArgumentException("no joined zone " + code);
        var meta = ZoneCacheReader.LoadMeta(cache, code);
        var map = EqZoneMapper.TryLoad(assets, code, meta.UnitScale)!;
        var faces = System.Runtime.InteropServices.MemoryMarshal.Cast<float, Godot.Vector3>(ZoneCacheReader.LoadCollision(ZoneCacheReader.ZoneDir(cache, code), meta).AsSpan()).ToArray();
        var blocks = new Dictionary<(int, int), List<int>>();
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            Godot.Vector3 low = faces[i].Min(faces[i + 1]).Min(faces[i + 2]), high = faces[i].Max(faces[i + 1]).Max(faces[i + 2]);
            if (high.X - low.X > 9000) continue;
            for (int x = Mathf.FloorToInt((low.X - .02f) / 12f); x <= Mathf.FloorToInt((high.X + .02f) / 12f); x++)
                for (int z = Mathf.FloorToInt((low.Z - .02f) / 12f); z <= Mathf.FloorToInt((high.Z + .02f) / 12f); z++)
                {
                    if (!blocks.TryGetValue((x, z), out var list)) blocks[(x, z)] = list = [];
                    list.Add(i);
                }
        }
        var paths = new ZonePaths(faces, blocks, () => null) { Immediate = true, PatienceForTest = 40 };
        var people = ZonePopulation.Merge(code, "", null)!.Npcs.Where(n => n.HasEqCoords && !n.IsAquatic).Select(n => new Vector3(n.EqX, n.EqY, n.EqZ)).Distinct().ToList();
        int wrong = 0;
        foreach (var pair in zone.Seams.Where(s => s.To - s.From > 60).GroupBy(s => (s.First, s.Second)))
        {
            Vector3 Nearest(ZoneSeam s, Vector3 p) => s.AlongX ? new(s.At, Math.Clamp(p.Y, s.From, s.To), 0) : new(Math.Clamp(p.X, s.From, s.To), s.At, 0);
            float Off(Vector3 p) => pair.Min(s => Vector2.Distance(new(p.X, p.Y), new(Nearest(s, p).X, Nearest(s, p).Y)));
            // Past the strip that both old zones had.
            List<Vector3> Side(int part) => people.Where(p => zone.At(p.X, p.Y) == zone.Parts[part] && Off(p) is > 700 and < 3500).ToList();
            var (here, there) = (Side(pair.Key.First), Side(pair.Key.Second));
            var tries = here.SelectMany(a => there.Select(b => (A: a, B: b))).OrderBy(t => Vector3.DistanceSquared(t.A, t.B)).ToList();
            var used = new HashSet<Vector3>();
            int went = 0, tried = 0;
            string why = "";
            foreach (var (a, b) in tries)
            {
                if (used.Contains(a) || used.Contains(b)) continue;
                (_, _) = (used.Add(a), used.Add(b));
                var (from, to) = (map.ToWorld(a.X, a.Y, a.Z), map.ToWorld(b.X, b.Y, b.Z));
                var way = paths.Chase(from, to, false);
                tried++;
                if (way.Arrives) went++;
                else if (why.Length < 300) why += $"; {a.X:0} {a.Y:0} to {b.X:0} {b.Y:0}: {way.Why}{(way.Steps.Length > 0 ? $" at {map.ToEq(way.Steps[^1])}" : "")}";
                if (tried == 6 || went == 3) break;
            }
            bool ok = went == 3;
            if (!ok) wrong++;
            GD.Print($"JOINED {(ok ? "ok  " : "FAIL")} on foot from {ZoneExits.OldNameOf(zone.Parts[pair.Key.First].Code)} to {ZoneExits.OldNameOf(zone.Parts[pair.Key.Second].Code)}: {went} of {tried} ways{why}");
        }
        if (zone.Opening is { } open)
        {
            // Straight across, every 100 units.
            var seam = zone.Seams.First(s => !s.AlongX && s.At > open.MinY && s.At < open.MaxY && s.From < open.MaxX && s.To > open.MinX);
            var (went, tried, why) = (0, 0, "");
            for (float x = open.MinX + 60; x < Math.Min(open.MaxX, seam.To) - 20; x += 100)
            {
                // Where a tree stands on one of the two spots, a few steps beside it.
                var way = ((float[])[0, 20, -20]).Select(aside => paths.Chase(map.ToWorld(x + aside, seam.At + 40, zone.OpeningHeight + 3), map.ToWorld(x + aside, seam.At - 110, zone.OpeningHeight + 3), false)).OrderByDescending(w => w.Arrives).First();
                tried++;
                if (way.Arrives) went++; else why += $"; X {x:0}: {way.Why}";
            }
            if (went < tried) wrong++;
            GD.Print($"JOINED {(went == tried ? "ok  " : "FAIL")} straight through the opening: {went} of {tried}{why}");
        }
        GD.Print($"JOINED walk through {code}: {wrong} issues");
        return wrong == 0;
    }

    /// <summary>
    /// Follows Butcherblock's orc runner all the way, past the docks, until he is gone and his point fills again.
    /// CAMP_CHECK_JOINED_ONLY=runner:butcher or runner:faydwer
    /// </summary>
    internal static async Task<bool> Runner(GameplaySession game, WorldSession world)
    {
        int wrong = 0;
        void Check(bool ok, string what) { if (!ok) wrong++; GD.Print($"JOINED {(ok ? "ok  " : "FAIL")} {what}"); }
        var part = JoinedZones.Find(world.ZoneCode)?.Part("butcher");
        var (shiftX, shiftY) = (part?.ShiftX ?? 0, part?.ShiftY ?? 0);
        var content = game.Content;
        bool IsRunner(SpawnedNpc n) => n.Name == "orc runner";
        // Everywhere else in the zone nobody of that name may come up.
        var points = content.Npcs.Where(n => IsRunner(n) || n.Def.Point?.Group.Entries.Any(e => e.Type != 0 && n.Def.Point.Zone.Types[e.Type].Name == "orc runner") == true).ToList();
        Check(points.Count == 1, $"{points.Count} place where the orc runner comes up");
        var runner = points[0];
        for (int i = 0; i < 400 && !(runner.IsAlive && IsRunner(runner)); i++)
        {
            if (runner.IsAlive) content.Vanish(runner);
            runner.RespawnTimer = 0;
            content.Tick(.05f);
        }
        Check(runner.IsAlive && IsRunner(runner), $"he comes up, with {string.Join(", ", runner.Def.Point!.Group.Entries.Select(e => $"{runner.Def.Point.Zone.Types[e.Type].Name} {e.Weight}"))}");
        // His script tells him to run.
        await world.WorldRoot.ToSignal(world.WorldRoot.GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
        int last = -1, reached = 0;
        float time = 0, still = 0, longest = 0, off = 0, docks = float.MaxValue, docksAt = 0, run = 0;
        void Arrived(SpawnedNpc n, int stop) { if (n == runner) { last = stop; reached++; } }
        content.Arrived += Arrived;
        var old = runner.WorldPosition;
        (float X, float Y) Eq(System.Numerics.Vector3 at) => (at.Z / .3048f - shiftX, -at.X / .3048f - shiftY);
        int stops = runner.Route!.Points.Count;
        var way = runner.Route;
        while (runner.IsAlive && IsRunner(runner) && time < 3600)
        {
            content.Viewer = runner.WorldPosition;
            content.Tick(.25f);
            time += .25f;
            var now = runner.WorldPosition;
            if (!runner.IsAlive) break;
            float went = System.Numerics.Vector3.Distance(now, old);
            run += went;
            still = went < .05f ? still + .25f : 0;
            longest = MathF.Max(longest, still);
            // Steep slopes are no floors, but he runs over some hills.
            float floor = world.ClosestFloor(now.X, now.Z, now.Y, 60, float.NaN), hill = world.Map.SampleHeight(now.X, now.Z, float.NaN);
            if (float.IsFinite(hill) && !(MathF.Abs(floor - now.Y) <= MathF.Abs(hill - now.Y))) floor = hill;
            var (x, y) = Eq(now);
            if (float.IsFinite(floor)) off = MathF.Max(off, MathF.Abs(floor - now.Y));
            // Where the road ends at the docks.
            float away = new Vector2(x - 2116, y - 1350).Length() * .3048f;
            if (away < docks) (docks, docksAt) = (away, time);
            old = now;
        }
        content.Arrived -= Arrived;
        var (endX, endY) = Eq(old);
        Check(docks < 15, $"he comes within {docks:0} m of the docks, {docksAt / 60:0.0} minutes after the start");
        Check(last == way.Points.Count - 1 && reached >= stops - 1, $"{reached} of {stops} stops, the last one was {last}, at X {endX:0}, Y {endY:0} of Butcherblock");
        // Near the docks and on the way north his stops lead over steep hills, and he cuts through a corner of them.
        Check(longest < 45 && off < 16, $"{run:0} m in {time / 60:0.0} minutes, {run / time:0.0} m/s, stood still for {longest:0} s at most, up to {off:0.0} m above or below the ground");
        for (float wait = 0; wait < 400 && !runner.IsAlive; wait += .5f) content.Tick(.5f);
        var (backX, backY) = Eq(runner.WorldPosition);
        Check(runner.IsAlive && MathF.Abs(backX + 2838) < 20 && MathF.Abs(backY + 971) < 20, $"then {runner.Name} stands at the start, X {backX:0}, Y {backY:0}");
        GD.Print($"JOINED the orc runner in {world.ZoneCode}: {wrong} issues");
        return wrong == 0;
    }

    // ------------------------------------------------------------------------------------------------ to look at

    /// <summary>
    /// The old border in pictures, or what a frame costs at the same places, in a joined zone or in one that it is made of.
    /// CAMP_CHECK_JOINED_ONLY=pictures:commonlands or frames:commons
    /// </summary>
    internal static async Task Look(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        var zone = JoinedZones.All.First(z => JoinedZones.Holds(z.Code, world.ZoneCode));
        var shift = zone.Part(world.ZoneCode) is { } p && world.ZoneCode != zone.Code ? (X: p.ShiftX, Y: p.ShiftY) : (X: 0f, Y: 0f);
        var map = world.Places!;
        Godot.Vector3 Spot(ZoneSeam seam, float along, float across, float up)
        {
            if (Pass(zone, seam) is { } way && MathF.Abs(along) < 101 && across == way.Across[3]) return OnPass(world, map, seam, way, Math.Clamp(along, -60, 60), shift.X, shift.Y) + Godot.Vector3.Up * up;
            var at = seam.AlongX ? map.ToWorld(seam.At + along - shift.X, across - shift.Y, 0) : map.ToWorld(across - shift.X, seam.At + along - shift.Y, 0);
            float ground = zone.Blend > 0 ? Top(world, at, High(zone)) : world.ClosestFloor(at.X, at.Z, -16, 80, -16);
            return at with { Y = (float.IsNaN(ground) ? High(zone) - 16 : ground) + up };
        }
        // Eye and goal, along the zone from the border and across it, in EverQuest's units, and meters over the ground.
        var seams = zone.Seams.Where(s => zone.Code == "commonlands" || Crossing(world, map, s, shift.X, shift.Y) != null).ToList();
        var views = seams.SelectMany((s, i) =>
        {
            float at = zone.Code == "commonlands" ? -40 : Crossing(world, map, s, shift.X, shift.Y)!.Value;
            string end = seams.Count > 1 ? "-" + (i + 1) : "";
            if (zone.Code != "commonlands")
                return (IEnumerable<(string Name, ZoneSeam Seam, float[] Eye, float[] Goal)>)
                [
                    ("road-east" + end, s, [100, at, 2.5f], [-60, at, 2]), ("road-west" + end, s, [-100, at, 2.5f], [60, at, 2]),
                    ("above" + end, s, [420, at, 60], [-60, at, 0]), ("above-east" + end, s, [-420, at, 60], [60, at, 0]),
                ];
            return (IEnumerable<(string Name, ZoneSeam Seam, float[] Eye, float[] Goal)>)
            [
                ("road-east" + end, s, [150, at, 2.5f], [-200, at, 2]), ("road-west" + end, s, [-150, at, 2.5f], [200, at, 2]),
                ("above" + end, s, [500, at + 740, 70], [-200, at - 160, 0]), ("above-east" + end, s, [-500, at + 740, 70], [200, at - 160, 0]),
            ];
        }).Concat(world.ZoneCode == zone.Code ? [.. Places.Where(p => p.Zone == zone.Code).Select(p => (p.Name, seams[0], new float[3], new float[] { 1, 0, 0 }))] : [])
            .Append(("whole", seams[0], [0, 0, 900], [0, 0, 0])).ToArray();
        // CAMP_CHECK_JOINED_VIEWS=rock takes only those whose names begin so.
        if (OS.GetEnvironment("CAMP_CHECK_JOINED_VIEWS") is { Length: > 0 } wanted) views = [.. views.Where(v => v.Name.StartsWith(wanted))];
        var player = world.Player!;
        var tree = world.WorldRoot.GetTree();
        game.ActionBar.Hide(); game.Chat.Hide(); world.Hud.Hide();
        player.InputEnabled = false;
        player.SetDebugMovement(true, true);
        var camera = new Camera3D { Fov = 65, Far = 2500 };
        world.WorldRoot.AddChild(camera);
        GameClock.SkipTo(13);
        // The ground is to be seen, not the weather.
        Weather.Force(world.ZoneCode, Falling.Dry, 1);
        var clear = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(.5f, .62f, .78f), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color(.62f, .62f, .66f) };
        foreach (var (name, seam, eye, goal) in views)
        {
            if (name == "whole" && (capture == null || world.ZoneCode != zone.Code)) continue;
            var from = Spot(seam, eye[0], eye[1], eye[2]);
            player.TeleportTo(from + Godot.Vector3.Up * 60);
            camera.LookAtFromPosition(from, Spot(seam, goal[0], goal[1], goal[2]));
            if (name == "whole")
            {
                // From straight above, the old west on the left.
                var box = world.Meta.Bounds;
                camera.Projection = Camera3D.ProjectionType.Orthogonal;
                bool wide = box.MaxX - box.MinX > box.MaxZ - box.MinZ;
                camera.Size = Math.Max(Math.Max(box.MaxX - box.MinX, box.MaxZ - box.MinZ) * 9 / 16, Math.Min(box.MaxX - box.MinX, box.MaxZ - box.MinZ)) * 1.03f;
                camera.LookAtFromPosition(new((box.MinX + box.MaxX) / 2, 900, (box.MinZ + box.MaxZ) / 2), new((box.MinX + box.MaxX) / 2, 0, (box.MinZ + box.MaxZ) / 2), wide ? Godot.Vector3.Back : Godot.Vector3.Left);
            }
            camera.Environment = capture != null && (name.StartsWith("above") || name == "whole") ? clear : null;
            if (Array.Find(Places, p => p.Zone == zone.Code && p.Name == name) is { Name: not null } place)
            {
                var (_, _, x, y, up, toX, toY) = place;
                Godot.Vector3 Stand(float x, float y, float up) { var at = map.ToWorld(x, y, 0); float floor = Top(world, at, 0); return at with { Y = (float.IsNaN(floor) ? 0 : floor) + up }; }
                from = Stand(x, y, up);
                player.TeleportTo(from + Godot.Vector3.Up * 60);
                camera.LookAtFromPosition(from, Stand(toX, toY, 4));
            }
            camera.MakeCurrent();
            GameClock.SkipTo(name.EndsWith("night") ? 0 : 13);
            // Without a graphics card a frame takes a second, and nobody looks at these.
            RenderingServer.RenderLoopEnabled = false;
            await tree.ToSignal(tree.CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
            RenderingServer.RenderLoopEnabled = true;
            if (capture != null)
            {
                await capture($"joined-{world.ZoneCode}-{name}", .2);
                if (!name.StartsWith("fog")) continue;
                world.Sky.BanksForTest = false;
                await capture($"joined-{world.ZoneCode}-{name}-without", .2);
                world.Sky.BanksForTest = true;
                continue;
            }
            double work = 0;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            int count = DisplayServer.GetName() == "headless" ? 180 : 5;
            for (int i = 0; i < count; i++) { await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame); work += Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000 / count; }
            GD.Print($"FRAME {world.ZoneCode} {name}: {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame):0} draws, {Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame):0} triangles, "
                + $"game's own work {work:0.00} ms, frame {watch.Elapsed.TotalMilliseconds / count:0.0} ms, pictures and models {Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed) / 1048576:0} MB, {game.Content.Npcs.Count(n => n.IsAlive)} creatures");
        }
        camera.QueueFree();
        if (capture == null || world.ZoneCode != zone.Code) return;
        world.CameraRig.Camera.MakeCurrent();
        player.TeleportTo(Spot(seams[0], 0, views[0].Eye[1], .1f));
        world.Hud.Show();
        world.Hud.ToggleWorldMap();
        await capture($"joined-{world.ZoneCode}-map", 3);
    }

    private static readonly (string Zone, string Name, float X, float Y, float Up, float ToX, float ToY)[] Places =
    [
        // Where the mountains between Butcherblock and Lesser Faydark were cut down.
        ("faydwer", "opening-valley", 3280, -2560, 5, 3300, -2900),
        ("faydwer", "opening-back", 3320, -3000, 5, 3290, -2700),
        ("faydwer", "opening-tower", 3660, -2900, 14, 3889, -2765),
        ("faydwer", "opening-along", 4040, -2840, 12, 3200, -2820),
        ("faydwer", "opening-high", 3480, -3060, 30, 3550, -2750),
        ("faydwer", "opening-west", 2960, -2920, 9, 3000, -2800),
        // The light of the Faydarks, and of Butcherblock to compare.
        ("faydwer", "wood-greater", 1500, 700, 3, 3000, 700),
        ("faydwer", "wood-greater-night", 1500, 700, 3, 3000, 700),
        ("faydwer", "wood-lesser", 1000, -3700, 3, 1000, -2400),
        ("faydwer", "wood-lesser-steamfont", -900, -4600, 3, -2500, -4600),
        ("faydwer", "wood-lesser-night", 1000, -3700, 3, 1000, -2400),
        ("faydwer", "wood-butcher", 5500, -1700, 3, 7000, -1700),
        // The sea of Field of Bone, from the island of the tangrin and from the shore.
        ("cabilisreach", "sea-west", 2728, 3518, 2, 4900, 3518),
        ("cabilisreach", "sea-night", 2728, 3518, 2, 4900, 3518),
        ("cabilisreach", "sea-shore", 900, 2300, 2, 900, 4000),
        ("cabilisreach", "sea-north", 2728, 3518, 2, 2700, 4600),
        ("cabilisreach", "sea-east", 2728, 3518, 2, -1500, 3518),
        ("cabilisreach", "sea-south", 2728, 3518, 2, 2728, 2400),
        // The cut-off edges, each with and without the banks of fog before them.
        ("cabilisreach", "fog-jungle", -880, 2853, 5, -2400, 2853),
        ("cabilisreach", "fog-jungle-night", -880, 2853, 5, -2400, 2853),
        ("cabilisreach", "fog-corner", -500, 3600, 26.5f, -2400, 3000),
        ("cabilisreach", "fog-warsliks", 3400, 3100, 26.5f, 5400, 3300),
        ("cabilisreach", "fog-inside", -2700, 2600, 3, -1500, 2600),
        ("cabilisreach", "fog-shore", 900, 2150, 4, -1500, 3000),
    ];

    /// <summary>About how high the land at the borders lies, in meters. Two passes in Kunark are up in the mountains.</summary>
    private static float High(JoinedZone zone) => zone.Code switch { "overthefrontier" => 210, "burningdread" => 90, _ => 0 };

    /// <summary>The highest ground at a place. NaN on a cliff, inside of one and outside of the zone.</summary>
    private static float Top(WorldSession world, Godot.Vector3 at, float level)
    {
        float floor = world.ClosestFloor(at.X, at.Z, level - 30, level > 0 ? 100 : 60, float.NaN);
        while (!float.IsNaN(floor) && world.ClosestFloor(at.X, at.Z, floor + 42, 40, float.NaN) is var above && !float.IsNaN(above)) floor = above;
        return floor > level + 55 ? float.NaN : floor;
    }

    /// <summary>The narrow passes of Faydwer, which wind and lie partly under rock: how high, and where across the border every 20 units from 60 before it to 60 behind it.</summary>
    private static (float Z, float[] Across)? Pass(JoinedZone zone, ZoneSeam seam) => (zone.Code, seam.AlongX, seam.At, seam.Second) switch
    {
        ("faydwer", true, 2620, 1) => (0, [-1550, -1545, -1548, -1563, -1605, -1640, -1645]),
        ("faydwer", false, -2650, 2) => (0, [-1030, -1040, -1080, -1110, -1110, -1108, -1080]),
        ("faydwer", true, -2161, 3) => (-5, [-3755, -3770, -3780, -3810, -3840, -3882, -3890]),
        _ => null,
    };

    private static Godot.Vector3 OnPass(WorldSession world, EqZoneMapper map, ZoneSeam seam, (float Z, float[] Across) pass, float along, float shiftX = 0, float shiftY = 0)
    {
        float at20 = (along + 60) / 20;
        int from = Math.Clamp((int)at20, 0, 5);
        float across = Mathf.Lerp(pass.Across[from], pass.Across[from + 1], at20 - from);
        // The bend is only roughly known, so the way keeps to the floor beside it.
        for (int i = 0; ; i++)
        {
            float beside = across + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * 3;
            var at = seam.AlongX ? map.ToWorld(seam.At + along - shiftX, beside - shiftY, pass.Z) : map.ToWorld(beside - shiftX, seam.At + along - shiftY, pass.Z);
            float floor = world.ClosestFloor(at.X, at.Z, at.Y, 1, float.NaN);
            if (!float.IsNaN(floor) || i == 16) return at with { Y = floor };
        }
    }

    /// <summary>Where a border is best to walk over: the middle of its longest gentle stretch, on the axis it lies along.</summary>
    private static float? Crossing(WorldSession world, EqZoneMapper map, ZoneSeam seam, float shiftX = 0, float shiftY = 0)
        => Crossing(world, map, seam, shiftX, shiftY, 6) ?? Crossing(world, map, seam, shiftX, shiftY, 14) ?? Crossing(world, map, seam, shiftX, shiftY, 22);

    /// <param name="hill">How much the ground may rise and fall within 36 m.</param>
    private static float? Crossing(WorldSession world, EqZoneMapper map, ZoneSeam seam, float shiftX, float shiftY, float hill)
    {
        var zone = JoinedZones.All.First(z => z.Seams.Contains(seam));
        if (zone.Cliffs) return Pass(zone, seam) is { } known && known.Across[3] > seam.From && known.Across[3] < seam.To ? known.Across[3] : null;
        float level = High(zone);
        (float Long, float Middle) best = (0, 0);
        float? start = null;
        float last = float.NaN;
        for (float across = Math.Max(seam.From, -14000); across <= Math.Min(seam.To, 16000); across += 5)
        {
            float low = float.MaxValue, high = float.MinValue;
            foreach (float along in (float[])[-60, 0, 60])
            {
                var at = seam.AlongX ? map.ToWorld(seam.At + along - shiftX, across - shiftY, 0) : map.ToWorld(across - shiftX, seam.At + along - shiftY, 0);
                float floor = zone.Blend > 0 ? Top(world, at, level) : world.ClosestFloor(at.X, at.Z, -30, 60, float.NaN);
                if (float.IsNaN(floor) || world.LooksUnderWater(at with { Y = floor + 1 })) { low = float.MinValue; break; }
                (low, high) = (Math.Min(low, floor), Math.Max(high, floor));
            }
            bool good = low > float.MinValue && high - low < hill && !(MathF.Abs(high - last) > 1);
            last = high;
            if (!good) { start = null; continue; }
            start ??= across;
            if (across - start > best.Long) best = (across - start.Value, (across + start.Value) / 2);
        }
        return best.Long > 30 ? best.Middle : null;
    }

    // ------------------------------------------------------------------------------------------------ on a server

    /// <summary>Two players in the joined zone of a server, one in each of its old zones. CAMP_CHECK_ONLINE_ONLY=joined or joined:desertofro, with the real files of all.</summary>
    internal static async Task Online(string code, CampCheckApp app, OnlineClient friend, Func<string, Task<string?>> enter, Action<Godot.Vector3> move, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait, Func<Task> again)
    {
        var zone = JoinedZones.Find(code) ?? JoinedZones.All[0];
        var told = new Dictionary<string, Vector3>();
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Creatures) return;
            r.BaseStream.Position = 1; // Another listener has read it already.
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); if (c.Alive) told[c.Id] = new(c.X, c.Y, c.Z); }
        };
        await app.TravelAsync(app.World!, zone.Code, null);
        told.Clear();
        check(app.World!.ZoneCode == zone.Code && await enter(zone.Code) == null, "both come to " + zone.Name);
        var game = app.World.Gameplay!;
        await until(() => game.HasCreatures && told.Count > 0, "the creatures", 30);
        await wait(3);
        var map = app.World.Places!;
        foreach (var part in zone.Parts)
        {
            // Those without a way or an area stand at their point in EverQuest's own numbers.
            // Greater Faydark's own list has no numbers for its points.
            var own = ZonePopulation.Load(part.Code)?.Points.Where(p => p.RoamPathId == null && p.Point!.Group.Box == null && p.Point.Event == null).ToDictionary(p => p.SourcePoint!.Value) ?? [];
            NpcDef? Home(SpawnedNpc n) => n.Def.OldZone == part.Code ? n.Def is { HasEqCoords: true, RoamPathId: null, EqX: not 0, Point: null or { Event: null, Group.Box: null } } ? n.Def : null : n.Def.OldZone == null && n.Def.SourcePoint is { } s ? own.GetValueOrDefault(s) : null;
            var here = game.Content.Npcs.Where(n => n.IsAlive && Home(n) != null).ToList();
            List<SpawnedNpc> Off() => here.Where(n =>
            {
                var p = Home(n)!;
                var at = map.ToWorld(p.EqX + part.ShiftX, p.EqY + part.ShiftY, p.EqZ + part.ShiftZ);
                return !told.TryGetValue(n.Id, out var seen) || new Vector2(seen.X - at.X, seen.Z - at.Z).Length() > 2.5f; // Whoever would stand in a wall steps out of it.
            }).ToList();
            // Some fight a neighbor for a while and go home again.
            var off = Off();
            for (int i = 0; i < 6 && off.Count > 0; i++)
            {
                foreach (var n in off) GD.Print($"  {n.Name} stands at {map.ToEq(new(n.WorldPosition.X, n.WorldPosition.Y, n.WorldPosition.Z))} instead of {Home(n)!.EqX + part.ShiftX:0} {Home(n)!.EqY + part.ShiftY:0}, second player {(told.TryGetValue(n.Id, out var t) ? map.ToEq(new(t.X, t.Y, t.Z)).ToString() : "nowhere")}, alive {n.IsAlive}");
                await wait(8);
                here.RemoveAll(n => !n.IsAlive);
                off = Off();
            }
            check(here.Count > 10 && off.Count == 0, $"{here.Count} standing creatures of {ZoneExits.OldNameOf(part.Code)} are for the second player where they belong, {off.Count} are not {string.Join(", ", off.Take(5).Select(n => n.Name))}");
        }

        // The road crosses the old border.
        var player = app.World.Player!;
        var crossed = zone.Seams.Select(s => (Seam: s, Across: zone.Code == "commonlands" ? -60 : Crossing(app.World!, map, s))).Where(s => s.Across != null).ToList();
        GD.Print("  crossed at " + string.Join(", ", crossed.Select(s => $"{(s.Seam.AlongX ? "X" : "Y")} {s.Seam.At}: {s.Across:0}")));
        check(crossed.SelectMany(s => (int[])[s.Seam.First, s.Seam.Second]).Distinct().Count() == zone.Parts.Length, $"{crossed.Count} borders to walk over");
        foreach (var (seam, across) in crossed)
        {
        Godot.Vector3 Road(float along)
        {
            if (Pass(zone, seam) is { } way) return OnPass(app.World!, map, seam, way, along);
            var at = seam.AlongX ? map.ToWorld(seam.At + along, across!.Value, 0) : map.ToWorld(across!.Value, seam.At + along, 0);
            return at with { Y = zone.Blend > 0 ? Top(app.World!, at, High(zone)) : app.World!.ClosestFloor(at.X, at.Z, -30, 60, float.NaN) };
        }
        bool firstAbove = zone.Parts[seam.First].Lands.Any(l => (seam.AlongX ? l.MinX : l.MinY) == seam.At);
        var (above, below) = firstAbove ? (zone.Parts[seam.First], zone.Parts[seam.Second]) : (zone.Parts[seam.Second], zone.Parts[seam.First]);
        player.TeleportTo(Road(40) + Godot.Vector3.Up * .1f);
        move(Road(-40));
        await wait(1.5);
        var other = game.OtherPlayers.Single();
        static Godot.Vector3 There(SpawnedNpc n) => new(n.WorldPosition.X, n.WorldPosition.Y, n.WorldPosition.Z);
        check(player.GlobalPosition.DistanceTo(There(other)) > 20 && player.GlobalPosition.DistanceTo(There(other)) < (zone.Cliffs ? 50 : 30) && There(other).DistanceTo(Road(-40)) < 1, $"one stands in {ZoneExits.OldNameOf(above.Code)}, one in {ZoneExits.OldNameOf(below.Code)}, {player.GlobalPosition.DistanceTo(There(other)):0} m apart, and they see each other");
        check(app.World.OldZoneAt(player.GlobalPosition) == above.Code && app.World.OldZoneAt(There(other)) == below.Code, "music and foraging know the old zones");
        float low = float.MaxValue, high = float.MinValue;
        for (float x = 40; x >= -40; x -= .5f)
        {
            player.TeleportTo(Road(x) + Godot.Vector3.Up * .1f);
            await player.ToSignal(player.GetTree(), SceneTree.SignalName.PhysicsFrame);
            float stands = player.GlobalPosition.Y - Road(x).Y;
            (low, high) = (Math.Min(low, stands), Math.Max(high, stands));
        }
        check(low > -.1f && high < .3f && app.World.ZoneCode == zone.Code, $"the player crosses it on foot without a zone change, {low:0.00} to {high:0.00} m above the road");
        }
        await wait(1);
        var left = player.GlobalPosition;

        await again();
        check(app.World!.ZoneCode == zone.Code && app.World.Player!.GlobalPosition.DistanceTo(left) < 1, $"after logging out and in the player stands where they were ({app.World.Player!.GlobalPosition.DistanceTo(left):0.0} m)");
        map = app.World.Places!;
        if (zone.Code != "commonlands") return;
        var ways = zone.Parts.SelectMany(p => ZoneExits.Of(zone.Code).Values).DistinctBy(e => e.To).ToList();
        if (ways.Find(e => e.To == "nro") is not { } nro) { check(false, "a way to North Ro"); return; }
        var (east, twin) = (zone.Parts[1], ZoneExits.Of("ecommons").Values.First(e => e.To == "nro"));
        SpellDestination now = nro.From(500 + east.ShiftX, 900 + east.ShiftY, 0, 0), before = twin.From(500, 900, 0, 0);
        check(now == before, $"the way to North Ro ends at the same place as from the old zone: {now}");
        await app.TravelAsync(app.World, "nro", now);
        check(app.World!.ZoneCode == "nro", "and the player gets there");
        if (ZoneExits.Of("nro").Values.FirstOrDefault(e => e.To == zone.Code) is not { } back) { check(false, "a way back"); return; }
        var arrival = back.From(0, 0, 0, 0);
        await app.TravelAsync(app.World, back.To, arrival);
        var arrived = app.World!.Places!.ToEq(app.World.Player!.GlobalPosition);
        check(app.World.ZoneCode == zone.Code && new Vector2(arrived.X - arrival.X, arrived.Y - arrival.Y).Length() < 5, $"and back to {arrived.X:0} {arrived.Y:0} {arrived.Z:0}, at the end of the tunnel");
    }

    // ------------------------------------------------------------------------------------------------ the ground

    private static void Ground(JoinedZone zone, string cache, string assets, List<(ZonePart Part, string What, Vector3 At)> places, Action<bool, string> check)
    {
        var meta = ZoneCacheReader.LoadMeta(cache, zone.Code);
        var ground = new Floors(cache, zone.Code);
        var map = EqZoneMapper.TryLoad(assets, zone.Code, meta.UnitScale)!;
        var waters = ZoneRegions.TryLoad(assets, zone.Code, meta.UnitScale)!;
        // Where the ground of two parts was made to meet, it is not at its old height.
        bool Blended(float x, float y) => zone.Blend > 0 && zone.Seams.Any(s =>
        {
            float along = MathF.Abs((s.AlongX ? x : y) - s.At), beside = s.AlongX ? y : x;
            return along < zone.Blend + 40 && beside > s.From - zone.Blend - 40 && beside < s.To + zone.Blend + 40;
        });
        foreach (var part in zone.Parts)
        {
            string name = ZoneExits.OldNameOf(part.Code);
            var old = new Floors(cache, part.Code);
            var oldMap = EqZoneMapper.TryLoad(assets, part.Code, meta.UnitScale)!;
            var oldWaters = ZoneRegions.TryLoad(assets, part.Code, meta.UnitScale)!;
            // How much higher the part lies now, in meters.
            float lift = map.ToWorld(0, 0, part.ShiftZ).Y - map.ToWorld(0, 0, 0).Y;
            float worst = 0;
            int off = 0, none = 0, wet = 0;
            string worstAt = "", lifted = "";
            int near = 0, away = 0;
            float nearMost = 0, awayMost = 0;
            var mine = places.Where(p => p.Part == part).ToList();
            foreach (var (_, what, at) in mine)
            {
                Godot.Vector3 a = oldMap.ToWorld(at.X, at.Y, at.Z), b = map.ToWorld(at.X + part.ShiftX, at.Y + part.ShiftY, at.Z + part.ShiftZ);
                if (oldWaters.Contains(a) != waters.Contains(b)) wet++;
                float before = old.Under(a) + lift, now = ground.Under(b);
                if (float.IsNaN(now) && zone.Blend > 0) now = ground.Under(b with { Y = b.Y + 4 });
                if (float.IsNaN(before)) { none++; continue; }
                float gap = float.IsNaN(now) ? 999 : MathF.Abs(before - now);
                if (zone.Blend > 0 && zone.At(at.X + part.ShiftX, at.Y + part.ShiftY) != part && gap < 5)
                {
                    // Behind the border it stands on the other zone's ground.
                    away++;
                    awayMost = MathF.Max(awayMost, gap);
                    continue;
                }
                if (Blended(at.X + part.ShiftX, at.Y + part.ShiftY) && gap < 4)
                {
                    if (gap > .25f) near++;
                    if (gap > nearMost) (nearMost, lifted) = (gap, $"{what} at {at.X:0} {at.Y:0}");
                    continue;
                }
                if (gap > (zone.Blend > 0 ? .3f : .25f)) { off++; GD.Print($"  {what} at {at}: floor {before:0.00} before and {now:0.00} now"); }
                if (gap > worst) (worst, worstAt) = (gap, $"{what} at {at.X:0} {at.Y:0}");
            }
            check(off == 0, $"{mine.Count} places of creatures of {name}: the floor differs by at most {worst * 100:0.0} cm ({worstAt}), {none} had none before{(near > 0 ? $", {near} near a border by up to {nearMost:0.00} m ({lifted})" : "")}{(away > 0 ? $", {away} beyond the border, where the ground is up to {awayMost:0.00} m off" : "")}");
            check(wet == 0, $"water at the places of creatures of {name}, {wet} differ");

            // The whole land on a grid, with its waters and zone lines.
            int land = 0, moved = 0, water = 0, lines = 0, spots = 0;
            float most = 0, blendedMost = 0;
            var box = ZoneCacheReader.LoadMeta(cache, part.Code).Bounds;
            for (float x = box.MinX + 4; x < box.MaxX; x += 9)
                for (float z = box.MinZ + 4; z < box.MaxZ; z += 9)
                {
                    var eq = oldMap.ToEq(new Godot.Vector3(x, 0, z));
                    if (zone.At(eq.X + part.ShiftX, eq.Y + part.ShiftY) != part || zone.Parts.Count(p => p.Lands.Any(l => l.Has(eq.X + part.ShiftX, eq.Y + part.ShiftY))) > 1) continue;
                    float before = old.Under(new(x, 40, z)) + lift;
                    if (float.IsNaN(before)) continue;
                    land++;
                    var here = map.ToWorld(eq.X + part.ShiftX, eq.Y + part.ShiftY, 0);
                    float now = ground.Under(here with { Y = 40 + lift });
                    // As high as the look begins, a hair decides whether the top of a mountain is seen.
                    if (zone.Blend > 0 && (before > 38.5f + lift || now > 38.5f + lift)) continue;
                    float gap = float.IsNaN(now) ? 999 : MathF.Abs(before - now);
                    bool blended = Blended(eq.X + part.ShiftX, eq.Y + part.ShiftY);
                    if (blended && gap < 900) { blendedMost = MathF.Max(blendedMost, gap); gap = 0; }
                    // At the edge of a cliff a hair decides between top and bottom.
                    if (gap > .25f)
                        foreach (var (dx, dz) in ((float, float)[])[(.2f, 0), (-.2f, 0), (0, .2f), (0, -.2f)])
                        {
                            float beside = ground.Under(here + new Godot.Vector3(dx, 40 + lift, dz)), was = old.Under(new(x + dx, 40, z + dz)) + lift;
                            if (!float.IsNaN(beside)) gap = MathF.Min(gap, MathF.Abs(before - beside));
                            if (!float.IsNaN(was) && !float.IsNaN(now)) gap = MathF.Min(gap, MathF.Abs(was - now));
                        }
                    if (gap > .25f) { if (moved++ < 5) GD.Print($"  land at {eq.X:0} {eq.Y:0} of {part.Code}: {before:0.00} before and {now:0.00} now"); }
                    if (gap < 900) most = MathF.Max(most, gap);
                    foreach (float up in (float[])[-2f, 1f, 6f])
                    {
                        Godot.Vector3 a = new(x, before - lift + up, z), b = here with { Y = before + up };
                        if (oldWaters.Contains(a) != waters.Contains(b) && water++ < 5) GD.Print($"  water at {eq.X:0.0} {eq.Y:0.0} {a.Y / .3048f:0.0} of {part.Code}: {oldWaters.Contains(a)} before");
                        var (was, isNow) = (oldWaters.LineAt(a)?.Exit, waters.LineAt(b)?.Exit);
                        if (was != null) spots++;
                        if (was != null && (was.To == zone.Code || zone.Part(was.To) != null)) { if (isNow != null) lines++; continue; }
                        if ((was == null) != (isNow == null)) { lines++; continue; }
                        if (was == null) continue;
                        SpellDestination p = was.From(eq.X, eq.Y, 0, 0), q = isNow!.From(eq.X + part.ShiftX, eq.Y + part.ShiftY, 0, 0);
                        if (p.Zone != q.Zone || !Near(p.X, q.X) || !Near(p.Y, q.Y) || !Near(p.Z, q.Z)) { if (lines++ < 3) GD.Print($"  line {was} became {isNow}"); }
                    }
                }
            // The corner of a border gives a few triangles more corners, and they are rounded a little differently.
            check(moved == 0 || zone.Blend > 0 && moved < land / 2000 && most < 1, $"{land} spots on the land of {name}, at most {most * 100:0.0} cm off, {moved} by more than 25{(zone.Blend > 0 ? $"; near the borders up to {blendedMost:0.00} m" : "")}");
            check((water == 0 || zone.Blend > 0 && water < 10) && lines == 0, $"waters and zone lines of {name}: {spots} spots in lines, {water} wrong in water, {lines} wrong at lines");
        }

        // Across every seam: a floor everywhere, and no step that neither zone had there, such as a tree.
        var olds = zone.Parts.Select(p => (Part: p, Floors: new Floors(cache, p.Code), Map: EqZoneMapper.TryLoad(assets, p.Code, meta.UnitScale)!)).ToList();
        float top = 200 + High(zone) / meta.UnitScale * 10;
        foreach (var seam in zone.Seams)
        {
            float step = 0, from = 0;
            int holes = 0, spots = 0, rock = 0;
            // Between two parts there is only something where both have ground.
            var pair = olds.Where(o => o.Part == zone.Parts[seam.First] || o.Part == zone.Parts[seam.Second]).ToList();
            float Old((ZonePart Part, Floors Floors, EqZoneMapper Map) o, float across, float along)
                => o.Floors.Under(o.Map.ToWorld((seam.AlongX ? seam.At + across : along) - o.Part.ShiftX, (seam.AlongX ? along : seam.At + across) - o.Part.ShiftY, top));
            // A cliff or a tree of the old zones.
            float Steep((ZonePart Part, Floors Floors, EqZoneMapper Map) o, float along)
            {
                float low = float.MaxValue, high = float.MinValue;
                for (float x = -1.5f; x <= 1.5f; x += .25f)
                    foreach (float y in (float[])[-1, 0, 1]) if (Old(o, x, along + y) is var h && !float.IsNaN(h)) (low, high) = (MathF.Min(low, h), MathF.Max(high, h));
                return high - low;
            }
            var where = new List<string>();
            for (float along = Math.Max(seam.From, -14000); along <= Math.Min(seam.To, 16000); along += .7f)
            {
                if (pair.Any(o => float.IsNaN(Old(o, 0, along)))) continue;
                // Where one part lies much higher, a wall of rock closes the border, and only a ledge of up to half a meter is a way.
                if (zone.Cliffs)
                {
                    var heights = Enumerable.Range(0, 13).Select(i => ground.Under(seam.AlongX ? map.ToWorld(seam.At - .6f + i * .1f, along, top) : map.ToWorld(along, seam.At - .6f + i * .1f, top))).Where(h => !float.IsNaN(h)).ToList();
                    if (heights.Count > 0 && heights.Max() - heights.Min() > .5f) { rock++; continue; }
                }
                float last = float.NaN;
                for (float across = -.6f; across <= .6f; across += .1f)
                {
                    var at = seam.AlongX ? map.ToWorld(seam.At + across, along, top) : map.ToWorld(along, seam.At + across, top);
                    float floor = ground.Under(at);
                    if (float.IsNaN(floor)) { if (!float.IsNaN(last) && !pair.Any(o => float.IsNaN(Old(o, across, along)))) { holes++; if (where.Count < 8) where.Add($"{along:0}"); } continue; }
                    if (!float.IsNaN(last) && MathF.Abs(floor - last) is var up && up > MathF.Max(step, .1f) && !pair.Any(o => Steep(o, along) > up * .7f))
                    {
                        if (up > .15f && where.Count < 8) where.Add($"step {along:0}: {up:0.0}");
                        (step, from) = (up, along);
                    }
                    last = floor;
                    spots++;
                }
            }
            check(holes == 0 && step < (zone.Cliffs ? .5f : .15f), $"seam at {(seam.AlongX ? "X" : "Y")} {seam.At}: {spots} spots, {holes} holes {string.Join(" ", where)},{(rock > 0 ? $" {rock} places with a wall of rock," : "")} the largest step over 3 cm of way is {step * 100:0.0} cm at {from:0}");
        }
    }

    /// <summary>What is solid in a prepared zone, for looking straight down.</summary>
    private sealed class Floors
    {
        private const float Cell = 8;
        private readonly float[] _t;
        private readonly Dictionary<(int, int), List<int>> _cells = new();

        internal Floors(string cache, string zone)
        {
            _t = ZoneCacheReader.LoadCollision(ZoneCacheReader.ZoneDir(cache, zone), ZoneCacheReader.LoadMeta(cache, zone));
            for (int t = 0; t + 8 < _t.Length; t += 9)
            {
                int C(float v) => (int)MathF.Floor(v / Cell);
                float x0 = Math.Min(_t[t], Math.Min(_t[t + 3], _t[t + 6])), x1 = Math.Max(_t[t], Math.Max(_t[t + 3], _t[t + 6]));
                float z0 = Math.Min(_t[t + 2], Math.Min(_t[t + 5], _t[t + 8])), z1 = Math.Max(_t[t + 2], Math.Max(_t[t + 5], _t[t + 8]));
                for (int x = C(x0); x <= C(x1); x++)
                    for (int z = C(z0); z <= C(z1); z++)
                    {
                        if (!_cells.TryGetValue((x, z), out var list)) _cells[(x, z)] = list = [];
                        list.Add(t);
                    }
            }
        }

        /// <summary>The highest floor below a place, or up to a meter over it.</summary>
        internal float Under(Godot.Vector3 at)
        {
            float best = float.NaN;
            if (!_cells.TryGetValue(((int)MathF.Floor(at.X / Cell), (int)MathF.Floor(at.Z / Cell)), out var list)) return best;
            foreach (int t in list)
            {
                float ax = _t[t], az = _t[t + 2], bx = _t[t + 3], bz = _t[t + 5], cx = _t[t + 6], cz = _t[t + 8];
                float area = (bx - ax) * (cz - az) - (cx - ax) * (bz - az);
                if (MathF.Abs(area) < 1e-7f) continue;
                float u = ((bx - at.X) * (cz - at.Z) - (cx - at.X) * (bz - at.Z)) / area, v = ((cx - at.X) * (az - at.Z) - (ax - at.X) * (cz - at.Z)) / area, w = 1 - u - v;
                if (u < -1e-4f || v < -1e-4f || w < -1e-4f) continue;
                float y = u * _t[t + 1] + v * _t[t + 4] + w * _t[t + 7];
                if (y <= at.Y + 1 && !(y <= best)) best = y;
            }
            return best;
        }
    }
}

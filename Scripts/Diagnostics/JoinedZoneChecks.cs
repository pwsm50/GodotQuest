using System.Numerics;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Shared;
using CampCheck.World;
using Godot;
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
            var own = ZonePopulation.Load(part.Code)!;
            string name = ZoneExits.NameOf(part.Code);
            types += own.Types.Count; points += own.Points.Count; routes += own.Routes.Count; ground += own.Ground.Count; events += own.Events.Count; conditions += own.Conditions.Count;
            Check(own.Types.Keys.All(all.Types.ContainsKey) && own.Types.Keys.All(t => JoinedContent.HomeOf(code, t) == part.Code), $"{own.Types.Count} creatures of {name}");

            var there = all.Points.Concat(all.Triggers).Where(p => p.Point!.Event == null).ToDictionary(p => p.SourcePoint!.Value);
            int off = 0;
            foreach (var p in own.Points.Concat(own.Triggers).Where(p => p.Point!.Event == null))
            {
                if (!there.TryGetValue(p.SourcePoint!.Value, out var twin) || !Near(twin.EqX, p.EqX + part.ShiftX) || !Near(twin.EqY, p.EqY + part.ShiftY) || twin.EqZ != p.EqZ || twin.SpawnYaw != p.SpawnYaw
                    || twin.RespawnSeconds != p.RespawnSeconds || !Same(own, p.RoamPathId, twin.RoamPathId, part)
                    || !twin.Point!.Group.Entries.SequenceEqual(p.Point!.Group.Entries) || zone.Number(part, p.Point.Condition) != twin.Point.Condition || !SameBox(p.Point.Group.Box, twin.Point.Group.Box, part)) off++;
                places.Add((part, p.Name, new(p.EqX, p.EqY, p.EqZ)));
                if (p.RoamPathId != null) foreach (var w in own.Routes.Find(r => r.Id == p.RoamPathId)!.Points) places.Add((part, p.Name + " on its way", new(w.EqWaypoint![0], w.EqWaypoint[1], w.EqWaypoint[2])));
            }
            Check(off == 0, $"{own.Points.Count + own.Triggers.Count} spawn points of {name} with their routes, areas, timers and hours, {off} wrong");
            for (int i = 0, first = all.Events.Count - 0; i < own.Events.Count; i++)
            {
                var e = own.Events[i];
                var twin = all.Events.FirstOrDefault(x => x.On.SequenceEqual(e.On) && x.Spawn.SequenceEqual(e.Spawn) && x.Points.Count == e.Points.Count);
                Check(twin != null && (!e.HasPlaces || e.Points.Zip(twin.Points).All(x => Near(x.Second.EqX, x.First.EqX + part.ShiftX) && Near(x.Second.EqY, x.First.EqY + part.ShiftY))), $"event {i + 1} of {name}");
            }
            foreach (var g in own.Ground)
                Check(all.Ground.Any(x => x.Item == g.Item && Near(x.X1, g.X1 + part.ShiftX) && Near(x.X2, g.X2 + part.ShiftX) && Near(x.Y1, g.Y1 + part.ShiftY) && x.Z == g.Z), $"item {g.Item} on the ground of {name}");

            var doors = ZoneDoorData.Load(code);
            foreach (var d in ZoneDoorData.Load(part.Code))
            {
                bool lost = !doors.Any(x => x.Id == zone.Number(part, d.Id) && Near(x.X, d.X + part.ShiftX) && Near(x.Y, d.Y + part.ShiftY) && x.Z == d.Z);
                if (lost) Check(false, $"door {d.Id} of {name} at {d.X} {d.Y}");
            }
            Check(true, $"{ZoneDoorData.Load(part.Code).Length} doors of {name}");
            foreach (var type in own.Types.Values)
            {
                var def = new NpcDef().As(type, type.Level);
                if (LootTables.Find(part.Code, def) != LootTables.Find(code, def)) Check(false, "loot of " + type.Name);
                if (MobClassDatabase.Find(type.Id, part.Code, type.Name, type.Level).Class != MobClassDatabase.Find(type.Id, code, type.Name, type.Level).Class) Check(false, "class of " + type.Name);
                if (MerchantStock.For(part.Code, def).Count != MerchantStock.For(code, def).Count) Check(false, "wares of " + type.Name);
                if (QuestScripts.Find(part.Code, type.Id, type.Name) != QuestScripts.Find(code, type.Id, type.Name)) Check(false, "script of " + type.Name);
            }
            var (did, differs) = Scripts(zone, part, own);
            Check(differs.Count == 0, $"scripts of {name} do {did} things at a place{string.Concat(differs.Take(6).Select(d => "\n  " + d))}");
        }
        Check(all.Types.Count == types && all.Points.Count == points && all.Routes.Count == routes && all.Ground.Count == ground && all.Events.Count == events && all.Conditions.Count == conditions,
            $"in all {all.Types.Count} creatures, {all.Points.Count} points, {all.Routes.Count} routes, {all.Events.Count} events, {all.Ground.Count} items on the ground");

        if (zone.Parts.Select(p => p.Code).Append(code).All(z => CacheLayout.IsCacheCurrent(cache, z))) Ground(zone, cache, assets, places, Check);
        else GD.Print("JOINED the ground was not compared, because not all of the zones are prepared");
        GD.Print($"JOINED {code}: {wrong} issues");
        return wrong == 0;

        bool Same(ZonePopulation own, string? route, string? twin, ZonePart part)
        {
            if (route == null || twin == null) return route == twin;
            var a = own.Routes.Find(r => r.Id == route)!;
            return all.Routes.Find(r => r.Id == twin) is { } b && a.Wander == b.Wander && a.Pause == b.Pause && a.Points.Count == b.Points.Count && a.Points.Zip(b.Points).All(p =>
                Near(p.Second.EqWaypoint![0], p.First.EqWaypoint![0] + part.ShiftX) && Near(p.Second.EqWaypoint[1], p.First.EqWaypoint[1] + part.ShiftY) && p.Second.EqWaypoint[2] == p.First.EqWaypoint[2] && p.Second.WaitSeconds == p.First.WaitSeconds);
        }
        static bool SameBox(float[]? a, float[]? b, ZonePart part) => a == null || b == null ? a == b : Near(b[0], a[0] + part.ShiftX) && Near(b[1], a[1] + part.ShiftX) && Near(b[2], a[2] + part.ShiftY) && Near(b[3], a[3] + part.ShiftY);
    }

    private static bool Near(float a, float b) => MathF.Abs(a - b) < .01f;

    /// <summary>Lets every script run in its own zone and in the joined one, and compares where it sends, puts and brings things.</summary>
    private static (int Did, List<string> Differs) Scripts(JoinedZone zone, ZonePart part, ZonePopulation own)
    {
        int did = 0;
        var differs = new List<string>();
        foreach (var type in own.Types.Values.Where(t => QuestScripts.Find(part.Code, t.Id, t.Name) != null))
        {
            var wants = QuestScripts.WantedBy(QuestScripts.Find(part.Code, type.Id, type.Name)!).ToList();
            HashSet<(string, int, int, EqPlace)> Play(string code, float x, float y)
            {
                var stage = new QuestChecks.Stage(code);
                var engine = new QuestEngine(stage);
                // Chance decides in some scripts, so each gets many tries.
                for (int round = 0; round < 60; round++)
                {
                    var npc = stage.Spawn(type.Id, 0, new EqPlace(x, y, 3, 0))!;
                    stage.Stands = new EqPlace(x + 5, y, 3, 0);
                    engine.Fire(npc, "spawn");
                    engine.Say(npc, "Hail, " + npc.Name);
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
            var before = Play(part.Code, 1000, 10).Select(d => (d.Item1, d.Item2, zone.Number(part, d.Item3), d.Item1 == "walks" ? default : Round(d.Item4 with { X = d.Item4.X + part.ShiftX, Y = d.Item4.Y + part.ShiftY }))).ToHashSet();
            var after = Play(zone.Code, 1000 + part.ShiftX, 10 + part.ShiftY).Select(d => (d.Item1, d.Item2, d.Item3, Round(d.Item4))).ToHashSet();
            did += before.Count(d => d.Item2 != type.Id || d.Item1 != "comes");
            differs.AddRange(before.Except(after).Select(d => $"{type.Name}: only before {d}").Concat(after.Except(before).Select(d => $"{type.Name}: only now {d}")));
        }
        return (did, differs);
    }

    // ------------------------------------------------------------------------------------------------ the ground

    private static void Ground(JoinedZone zone, string cache, string assets, List<(ZonePart Part, string What, Vector3 At)> places, Action<bool, string> check)
    {
        var meta = ZoneCacheReader.LoadMeta(cache, zone.Code);
        var ground = new Floors(cache, zone.Code);
        var map = EqZoneMapper.TryLoad(assets, zone.Code, meta.UnitScale)!;
        var waters = ZoneRegions.TryLoad(assets, zone.Code, meta.UnitScale)!;
        foreach (var part in zone.Parts)
        {
            string name = ZoneExits.NameOf(part.Code);
            var old = new Floors(cache, part.Code);
            var oldMap = EqZoneMapper.TryLoad(assets, part.Code, meta.UnitScale)!;
            var oldWaters = ZoneRegions.TryLoad(assets, part.Code, meta.UnitScale)!;
            float worst = 0;
            int off = 0, none = 0, wet = 0;
            string worstAt = "";
            var mine = places.Where(p => p.Part == part).ToList();
            foreach (var (_, what, at) in mine)
            {
                Godot.Vector3 a = oldMap.ToWorld(at.X, at.Y, at.Z), b = map.ToWorld(at.X + part.ShiftX, at.Y + part.ShiftY, at.Z);
                if (oldWaters.Contains(a) != waters.Contains(b)) wet++;
                float before = old.Under(a), now = ground.Under(b);
                if (float.IsNaN(before)) { none++; continue; }
                float gap = float.IsNaN(now) ? 999 : MathF.Abs(before - now);
                if (gap > .25f) { off++; GD.Print($"  {what} at {at}: floor {before:0.00} before and {now:0.00} now"); }
                if (gap > worst) (worst, worstAt) = (gap, $"{what} at {at.X:0} {at.Y:0}");
            }
            check(off == 0, $"{mine.Count} places of creatures of {name}: the floor differs by at most {worst * 100:0.0} cm ({worstAt}), {none} had none before");
            check(wet == 0, $"water at the places of creatures of {name}, {wet} differ");

            // The whole land on a grid, with its waters and zone lines.
            int land = 0, moved = 0, water = 0, lines = 0, spots = 0;
            float most = 0;
            var box = ZoneCacheReader.LoadMeta(cache, part.Code).Bounds;
            for (float x = box.MinX + 4; x < box.MaxX; x += 9)
                for (float z = box.MinZ + 4; z < box.MaxZ; z += 9)
                {
                    var eq = oldMap.ToEq(new Godot.Vector3(x, 0, z));
                    if (zone.At(eq.X + part.ShiftX, eq.Y + part.ShiftY) != part) continue;
                    float before = old.Under(new(x, 40, z));
                    if (float.IsNaN(before)) continue;
                    land++;
                    var here = map.ToWorld(eq.X + part.ShiftX, eq.Y + part.ShiftY, 0);
                    float now = ground.Under(here with { Y = 40 });
                    float gap = float.IsNaN(now) ? 999 : MathF.Abs(before - now);
                    if (gap > .25f) { if (moved++ < 5) GD.Print($"  land at {eq.X:0} {eq.Y:0} of {part.Code}: {before:0.00} before and {now:0.00} now"); }
                    most = MathF.Max(most, gap);
                    foreach (float up in (float[])[-2f, 1f, 6f])
                    {
                        Godot.Vector3 a = new(x, before + up, z), b = here with { Y = before + up };
                        if (oldWaters.Contains(a) != waters.Contains(b)) water++;
                        var (was, isNow) = (oldWaters.LineAt(a)?.Exit, waters.LineAt(b)?.Exit);
                        if (was != null) spots++;
                        if (was != null && zone.Part(was.To) != null) { if (isNow != null) lines++; continue; }
                        if ((was == null) != (isNow == null)) { lines++; continue; }
                        if (was == null) continue;
                        SpellDestination p = was.From(eq.X, eq.Y, 0, 0), q = isNow!.From(eq.X + part.ShiftX, eq.Y + part.ShiftY, 0, 0);
                        if (p.Zone != q.Zone || !Near(p.X, q.X) || !Near(p.Y, q.Y) || !Near(p.Z, q.Z)) { if (lines++ < 3) GD.Print($"  line {was} became {isNow}"); }
                    }
                }
            check(moved == 0, $"{land} spots on the land of {name}, at most {most * 100:0.0} cm off, {moved} by more than 25");
            check(water == 0 && lines == 0, $"waters and zone lines of {name}: {spots} spots in lines, {water} wrong in water, {lines} wrong at lines");
        }

        // Across every seam: a floor everywhere, and no step.
        for (int s = 0; s + 1 < zone.Parts.Length; s++)
        {
            float seam = zone.Parts[s].From == zone.Parts[s + 1].To ? zone.Parts[s].From : zone.Parts[s].To, step = 0, from = 0;
            int holes = 0, spots = 0;
            for (float along = -1200; along <= 1200; along += .7f)
            {
                float last = float.NaN;
                for (float across = -.6f; across <= .6f; across += .1f)
                {
                    var at = zone.AlongX ? map.ToWorld(seam + across, along, 200) : map.ToWorld(along, seam + across, 200);
                    float floor = ground.Under(at);
                    if (float.IsNaN(floor)) { if (!float.IsNaN(last)) holes++; continue; }
                    if (!float.IsNaN(last) && MathF.Abs(floor - last) is var up && up > step) (step, from) = (up, along);
                    last = floor;
                    spots++;
                }
            }
            check(holes == 0 && step < .15f && spots > 1000, $"seam at {seam}: {spots} spots, {holes} holes, the largest step over 3 cm of way is {step * 100:0.0} cm at {from:0}");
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

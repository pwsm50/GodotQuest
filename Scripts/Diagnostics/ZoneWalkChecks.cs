using System.Globalization;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Walks the player into every zone line of a zone with real movement and collision. It starts where travellers from the other
/// side arrive, or else a short way off, and finds a path that a player could take. CAMP_CHECK_ZONEWALK_ONLY is the zone.
/// </summary>
internal static class ZoneWalkChecks
{
    private const float Cell = .5f;
    private const uint Solid = 1 | ZoneDoors.SolidLayer;

    private sealed record Target(string Number, string To, bool Dead, bool Open, Vector3 Low, Vector3 High, List<Vector3> Inside);

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world)
    {
        string zone = world.ZoneCode, only = OS.GetEnvironment("CAMP_CHECK_ZONEWALK_LINE");
        if (world.Regions is not { } regions) { GD.Print($"ZONEWALK {zone}: no volumes"); return true; }
        var player = world.Player!;
        var tree = player.GetTree();
        var space = player.GetWorld3D().DirectSpaceState;
        var mapper = EqZoneMapper.TryLoad(world.AssetsRoot, zone, world.Meta.UnitScale)!;
        game.Character.DebugUnkillable = true;
        foreach (CombatMob mob in game.Combat.Mobs) mob.AttacksOnSight = false;
        // The planes ask for a level.
        game.Character.SetLevelToMax();
        if (PlaneAccess.Of(world.ZoneCode) != null)
        {
            Expansions.Set(Expansions.PlanesOfPower);
            PlaneAccess.SetAll(game.QuestRecord.Memory, true);
        }
        string? asked = null;
        bool tooFar = false;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        bool verbose = OS.GetEnvironment("CAMP_CHECK_ZONEWALK_VERBOSE") != "";
        void Note(string text) { if (verbose) GD.Print($"  {clock.Elapsed.TotalSeconds:0.0}s {text}"); }
        game.TravelRequested += (to, _) => asked = to;

        // Doors that a player can open are open. Everything else stays in the way.
        var opened = new List<ZoneDoors.Placed>();
        foreach (var door in game.Doors?.All ?? [])
            if (door.Def.Kind == DoorKind.Door && !door.Def.Fixed) { door.Body.CollisionLayer = ZoneDoors.PickLayer; opened.Add(door); }

        bool Is(Vector3 at, Target t) => regions.LineAt(at) is { } l && (l.Number >= 0 ? l.Number.ToString() == t.Number : t.Number == "own" && (l.Exit?.To ?? t.To) == t.To);
        // The feet and the middle of the body, as the game looks.
        bool In(Vector3 feet, Target t) => Is(feet + Vector3.Up * .9f, t) || Is(feet + Vector3.Up * .1f, t);
        ZoneRegions.Line? LineOf(Vector3 feet) => regions.LineAt(feet + Vector3.Up * .9f) ?? regions.LineAt(feet + Vector3.Up * .1f);
        bool Leads(ZoneRegions.Line? line) => line?.Exit is { } e && ZoneExits.IsOpen(zone, e.To);
        bool Wet(Vector3 feet) => regions.Contains(feet + Vector3.Up * .7f);

        (Vector3 At, Vector3 Normal, GodotObject Body)? Ray(Vector3 a, Vector3 b, uint mask)
        {
            using var query = PhysicsRayQueryParameters3D.Create(a, b, mask);
            query.HitFromInside = false;
            using var hit = space.IntersectRay(query);
            return hit.Count == 0 ? null : (hit["position"].AsVector3(), hit["normal"].AsVector3(), hit["collider"].AsGodotObject());
        }
        // The player's own body, a little above the ground.
        bool Clear(Vector3 a, Vector3 b, uint mask)
        {
            uint own = player.CollisionMask;
            player.CollisionMask = mask;
            bool Hits(float lift) => player.TestMove(new Transform3D(player.GlobalBasis, a with { Y = MathF.Max(a.Y, b.Y) + lift }), (b - a) with { Y = 0 });
            // On stairs the body already leans over the next step.
            bool hits = Hits(.12f) && Hits(.6f);
            player.CollisionMask = own;
            return !hits;
        }

        IEnumerable<(Vector3 To, float Cost)> Steps(Vector3 p, Target t, uint mask)
        {
            bool wet = Wet(p);
            for (int k = 0; k < 8; k++)
            {
                var d = new Vector3((k is 0 or 1 or 7 ? 1 : k is 3 or 4 or 5 ? -1 : 0) * Cell, 0, (k is 1 or 2 or 3 ? 1 : k is 5 or 6 or 7 ? -1 : 0) * Cell);
                Vector3 q = p + d;
                float far = d.Length();
                if (wet && Wet(q) && Clear(p, q, mask)) yield return (q, far * 1.5f);
                var floor = Ray(q + Vector3.Up * 1.3f, q + Vector3.Down * 80f, mask);
                float bottom = floor?.At.Y ?? p.Y - 80f;
                if (floor is { } f && f.At.Y > p.Y - 1.1f)
                {
                    float rise = f.At.Y - p.Y;
                    if (rise > PlayerController.StepHeight && (rise > 1.25f || f.Normal.Y < .42f)) continue;
                    Vector3 on = new(q.X, f.At.Y + .02f, q.Z);
                    if (Clear(p, on, mask)) yield return (on, far + MathF.Abs(rise));
                    continue;
                }
                if (wet || !Clear(p, q, mask)) continue;
                // Over an edge: down to the floor, into water or into a line.
                bool done = false;
                for (float y = p.Y - .25f; y > bottom && !done; y -= .25f)
                {
                    Vector3 at = q with { Y = y };
                    if (In(at, t) || Wet(at)) { yield return (at, far + (p.Y - y)); done = true; }
                }
                if (!done && floor is { } land) yield return (new Vector3(q.X, land.At.Y + .02f, q.Z), far + (p.Y - land.At.Y) * 2f);
            }
            if (!wet) yield break;
            foreach (float y in new[] { Cell, -Cell })
                if (Wet(p + Vector3.Up * y) && Ray(p + Vector3.Up * .7f, p + Vector3.Up * (.7f + y + MathF.Sign(y) * .6f), mask) == null) yield return (p + Vector3.Up * y, Cell * 1.5f);
        }

        // The way to the volume. Other lines that lead somewhere are walls, since they would take the player away.
        List<Vector3>? Path(Vector3 from, Target t, uint mask, int limit, out ZoneRegions.Line? other)
        {
            other = null;
            tooFar = false;
            static (int, int, int) Key(Vector3 p) => (Mathf.RoundToInt(p.X / Cell), Mathf.RoundToInt(p.Y / Cell), Mathf.RoundToInt(p.Z / Cell));
            float Left(Vector3 p) => p.DistanceTo(p.Clamp(t.Low, t.High));
            var back = new Dictionary<(int, int, int), (Vector3 At, (int, int, int) From, float Cost)>();
            var queue = new PriorityQueue<(int, int, int), float>();
            var start = Key(from);
            back[start] = (from, start, 0f);
            queue.Enqueue(start, 0f);
            var done = new HashSet<(int, int, int)>();
            List<Vector3> Way((int, int, int) last, Vector3 end, Vector3 on)
            {
                var way = new List<Vector3> { end + on * 3f, end };
                for (var k = last; ; k = back[k].From) { way.Add(back[k].At); if (k == back[k].From) break; }
                way.Reverse();
                return way;
            }
            while (queue.TryDequeue(out var key, out _))
            {
                if (!done.Add(key) || done.Count > limit) { if (done.Count > limit) { tooFar = true; Note($"gave up after {limit}, closest {done.Where(back.ContainsKey).Min(k => Left(back[k].At)):0.0} m at {back[done.MinBy(k => Left(back[k].At))].At:0.0}"); return null; } continue; }
                var (p, _, cost) = back[key];
                // Pressed against a sill, on foot or in a jump, as the game looks ahead.
                for (int k = 0; k < 8 && !Wet(p); k++)
                {
                    var on = new Vector3(MathF.Cos(k * MathF.Tau / 8), 0, MathF.Sin(k * MathF.Tau / 8));
                    if (Is(p + on * .45f + Vector3.Up * .9f, t) || Is(p + on * .45f + Vector3.Up * 1.8f, t)) return Way(key, p, on);
                }
                foreach (var (q, extra) in Steps(p, t, mask).ToList())
                {
                    bool here = false;
                    for (float s = .25f; s <= 1f && !here; s += .25f) here = In(p.Lerp(q, s), t);
                    if (here)
                    {
                        return Way(key, q, ((q - p) with { Y = 0 }).Normalized());
                    }
                    if (LineOf(q) is { } line && Leads(line)) { other ??= line; continue; }
                    var next = Key(q);
                    if (done.Contains(next) || back.TryGetValue(next, out var known) && known.Cost <= cost + extra) continue;
                    back[next] = (q, key, cost + extra);
                    queue.Enqueue(next, cost + extra + Left(q) * 1.6f);
                }
            }
            Note($"searched all {done.Count} places, closest {(done.Count == 0 ? 0 : done.Min(k => Left(back[k].At))):0.0} m at {(done.Count == 0 ? default : back[done.MinBy(k => Left(back[k].At))].At):0.0}");
            return null;
        }

        async Task Frame() => await player.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);

        // What stopped the walk, or null when the line took the player.
        async Task<string?> Walk(List<Vector3> way, Target t)
        {
            asked = null;
            int next = 1, stuck = 0, jump = 0;
            float best = float.MaxValue;
            Vector3 last = player.GlobalPosition;
            try
            {
                for (int i = 0; i < 60 * 90; i++)
                {
                    Vector3 at = player.GlobalPosition, to = way[next];
                    float flat = new Vector2(to.X - at.X, to.Z - at.Z).Length();
                    bool swims = player.IsSwimming;
                    while (next < way.Count - 1 && flat < .3f && (!swims || MathF.Abs(to.Y - at.Y) < .4f) && (swims || MathF.Abs(to.Y - at.Y) < 1.2f || !player.IsGrounded))
                    {
                        next++;
                        best = float.MaxValue;
                        to = way[next];
                        flat = new Vector2(to.X - at.X, to.Z - at.Z).Length();
                    }
                    float left = swims ? at.DistanceTo(to) : flat;
                    if (left < best - .02f) { best = left; stuck = 0; } else stuck++;
                    if (stuck > 60 * 4) return $"stuck at {at:0.0}, on the way to {to:0.0}" + Hindrance(at, to);
                    if (stuck is 60 or 120 or 180 || next == way.Count - 1 && i % 40 == 0 && t.Low.Y > at.Y + .9f) jump = 8;
                    Vector3 dir = ((to - at) with { Y = 0 }).Normalized();
                    float yaw = world.CameraRig.Yaw;
                    player.SetTestInput(new Vector2(dir.Dot(new Vector3(MathF.Cos(yaw), 0, -MathF.Sin(yaw))), dir.Dot(new Vector3(-MathF.Sin(yaw), 0, -MathF.Cos(yaw)))) * (flat < .05f ? 0f : 1f),
                        swims ? to.Y - at.Y > .15f : jump-- > 0, swims && to.Y - at.Y < -.15f);
                    await Frame();
                    Vector3 now = player.GlobalPosition;
                    if (asked != null) return asked == t.To ? null : $"led to {asked} instead";
                    if (t.To == zone && now.DistanceTo(last) > 2.5f) return null;
                    if ((!t.Open || t.Dead) && In(now, t)) return null;
                    last = now;
                }
                return "took too long";
            }
            finally { player.ClearTestInput(); player.SetTestInput(Vector2.Zero); }
        }
        string Hindrance(Vector3 at, Vector3 to)
        {
            Vector3 way = ((to - at) with { Y = 0 }).Normalized() * 1.2f;
            foreach (float h in new[] { .3f, .9f, 1.5f })
                if (Ray(at + Vector3.Up * h, at + Vector3.Up * h + way, Solid) is { } hit) return ", behind " + NameOf(hit.Body);
            return "";
        }
        string NameOf(GodotObject body) => game.Doors?.All.FirstOrDefault(d => d.Body == body) is { } door ? $"{door.Def.Kind} {door.Def.Model} {door.Def.Id}" : (body as Node)?.Name.ToString() ?? "?";

        // What stands on a way that would be free without the doors and other objects.
        string Blockers(Vector3 from, Target t)
        {
            if (game.Doors == null || Path(from, t, 1, 12000, out _) is not { } free) return "";
            var names = new List<string>();
            foreach (var (a, b) in free.Zip(free.Skip(1)))
            {
                using var hit = new KinematicCollision3D();
                if (player.TestMove(new Transform3D(player.GlobalBasis, a with { Y = MathF.Max(a.Y, b.Y) + .12f }), (b - a) with { Y = 0 }, hit)) names.Add($"{NameOf(hit.GetCollider())} at {hit.GetPosition():0.0}");
            }
            return "; blocked by " + string.Join(", ", names.Distinct().Take(3));
        }

        int bad = 0;
        var floats = CultureInfo.InvariantCulture;
        // Everywhere that travellers from elsewhere arrive.
        var landings = ZoneExits.Zones.SelectMany(z => ZoneExits.Of(z).Where(e => e.Value.To == zone).Select(e => (From: z, Exit: e.Value)))
            .Concat(ZoneDoorData.Zones.SelectMany(z => ZoneDoorData.Load(z).Where(d => d.To?.Zone == zone).Select(d => (From: z, Exit: new ZoneExit(zone, d.To!.X, d.To.Y, d.To.Z, d.To.Heading))))).ToList();
        foreach (string[] c in Godot.FileAccess.GetFileAsString("res://docs/research/zone-lines/zone-lines.tsv").Split('\n').Skip(1).Select(r => r.TrimEnd('\r').Split('\t')))
        {
            if (c.Length < 9 || c[1] != zone || !c[8].Contains("client") || c[8].StartsWith("no volume")) continue;
            float[] lo = c[3].Split(',').Select(v => float.Parse(v, floats)).ToArray(), hi = c[4].Split(',').Select(v => float.Parse(v, floats)).ToArray();
            Vector3 a = mapper.ToWorld(lo[0], lo[1], lo[2]), b = mapper.ToWorld(hi[0], hi[1], hi[2]);
            var t = new Target(c[2], c[5], c[8].Contains("does nothing"), ZoneExits.IsOpen(zone, c[5]), a.Min(b), a.Max(b), new());
            if (t.Dead || only != "" && t.Number != only) continue;
            for (int i = 0; i < 40 * 40 * 8; i++)
            {
                Vector3 mid = t.Low + (t.High - t.Low) * new Vector3((i % 40 + .5f) / 40, (i / 1600 + .5f) / 8, (i / 40 % 40 + .5f) / 40);
                if (Is(mid, t)) t.Inside.Add(mid - Vector3.Up * .9f);
            }
            string what = $"{zone} line {t.Number} to {t.To}{(t.Open ? "" : " (closed)")}";
            if (t.Inside.Count == 0) { bad++; GD.Print($"ZONEWALK FAILED: {what}: no volume"); continue; }

            // Starts: the arrivals close by, then spots around the volume, the farther ones first.
            var starts = new List<(string What, Vector3 At, bool Lands)>();
            foreach (var (from, exit) in landings.Where(l => l.From == t.To && t.To != zone))
            {
                if (exit.X == null || exit.Y == null || exit.Z == null) continue;
                var place = exit.From(0, 0, 0, 0);
                Vector3 at = mapper.ToWorld(place.X, place.Y, place.Z);
                if (at.DistanceTo(at.Clamp(t.Low, t.High)) < 160f) starts.Add(($"the arrival from {from}", at, true));
            }
            starts = starts.OrderBy(s => s.At.DistanceTo(s.At.Clamp(t.Low, t.High))).Take(4).ToList();
            var around = new List<(float Far, Vector3 At)>();
            var above = new List<(float Far, Vector3 At)>();
            for (int i = 0; i < 900; i++)
            {
                Vector3 inside = t.Inside[(int)((long)i * 7919 % t.Inside.Count)];
                float turn = i * 2.39996f, off = 4 + i % 12;
                var way = new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn));
                // Out of a wide volume first.
                int wide = 0;
                while (wide < 400 && LineOf(inside + way * wide) != null) wide += 2;
                Vector3 spot = inside + way * (wide + off);
                // A pit is entered from its rim.
                if (i % 3 == 0 && Ray(spot with { Y = t.High.Y + 60f }, spot with { Y = t.High.Y + 2f }, Solid) is { } rim && rim.Normal.Y > .7f && LineOf(rim.At + Vector3.Up * .05f) == null && Ray(rim.At + Vector3.Up * .3f, rim.At + Vector3.Up * 1.6f, Solid) == null)
                    above.Add((off, rim.At + Vector3.Up * .05f));
                if (Ray(spot + Vector3.Up * 3f, spot + Vector3.Down * (12f + (t.High.Y - t.Low.Y)), Solid) is not { } hit || hit.Normal.Y < .5f) { if (Wet(spot) && LineOf(spot) == null) around.Add((off, spot)); continue; }
                Vector3 on = hit.At + Vector3.Up * .05f;
                if (LineOf(on) == null && Ray(on + Vector3.Up * .3f, on + Vector3.Up * 1.6f, Solid) == null) around.Add((off, on));
            }
            starts.AddRange(around.OrderBy(s => s.Far).Where((_, i) => i < 6 || i % Math.Max(1, around.Count / 14) == 0).Take(20).Concat(above.Take(8)).Select(s => ($"{s.Far:0} m away", s.At, false)));

            // Under a floating zone: nothing to stand on, so fall into it.
            if (starts.Count == 0 || t.High.X - t.Low.X > 1000f && t.High.Z - t.Low.Z > 1000f) starts.Insert(0, ("a fall", new Vector3((t.Low.X + t.High.X) / 2, t.High.Y + 6f, (t.Low.Z + t.High.Z) / 2), false));

            string? why = null, how = null, back = null, far = null;
            ZoneRegions.Line? instead = null;
            Vector3 origin = default;
            Vector3? crossed = null;
            int walks = 0;
            // A quick look from every spot, then a long one from a few.
            for (int pass = 0; pass < 2 && how == null; pass++)
            foreach (var (name, spot, lands) in pass == 0 ? starts : starts.Where(s => !s.Lands).Take(4))
            {
                Vector3 at = spot;
                if (lands)
                {
                    asked = null;
                    if (!game.Arrive(new SpellDestination(zone, regions.ToServer(spot).X, regions.ToServer(spot).Y, regions.ToServer(spot).Z, 0))) continue;
                    player.SetTestInput(Vector2.Zero);
                    for (int i = 0; i < 90; i++) await Frame();
                    at = player.GlobalPosition;
                    if (LineOf(at) != null) { why ??= $"{name} is inside a line"; continue; }
                }
                Note($"{what}: from {name} at {at:0.0}");
                if (Path(at, t, Solid, lands ? 25000 : pass == 0 ? 5000 : 40000, out var other) is not { } way) { instead ??= other; if (lands && other == null && t.To != zone && name.EndsWith(" " + t.To)) { string blockers = Blockers(at, t); if (blockers != "" || !tooFar) back ??= $"no way from {name}{blockers}"; else far ??= $", with {name} too far to search"; } continue; }
                for (int again = 0; again < 2; again++)
                {
                    player.TeleportTo(at + Vector3.Up * .05f);
                    game.StepLineForTest(at, true);
                    for (int i = 0; i < 10; i++) await Frame();
                    Note($"path of {way.Count} steps to {way[^1]:0.0}");
                    string? result = await Walk(way, t);
                    Note(result ?? "arrived");
                    if (result == null) { how = name; origin = at; crossed = asked != null ? player.GlobalPosition : null; break; }
                    why = $"{result} (from {name}, {way.Count} steps)";
                    if (again == 0 && Path(at, t, Solid, lands ? 25000 : pass == 0 ? 5000 : 40000, out _) is not { } retry) break;
                }
                if (how != null || ++walks >= 14) break;
            }
            // Along a wide border the traveller keeps a coordinate, so whoever comes back over this spot must find the way again.
            // Of several borders with the same zone, only the closest is on the other side of this one.
            SpellDestination Back(ZoneExit exit) => regions.ToServer(crossed!.Value) is var mine ? exit.From(mine.X - exit.ShiftX, mine.Y, mine.Z, 0) : default!;
            Vector3 Spot(ZoneExit exit) => Back(exit) is var b ? mapper.ToWorld(b.X, b.Y, b.Z) : default;
            foreach (var (from, exit) in landings.Where(l => crossed != null && l.From == t.To && (l.Exit.X == null || l.Exit.Y == null || l.Exit.Z == null)).OrderBy(l => Spot(l.Exit).DistanceTo(crossed!.Value)).Take(1))
            {
                var place = Back(exit);
                Vector3 at = Spot(exit);
                if (at.DistanceTo(at.Clamp(t.Low, t.High)) > 25f || !game.Arrive(place)) continue;
                player.SetTestInput(Vector2.Zero);
                for (int i = 0; i < 90; i++) await Frame();
                at = player.GlobalPosition;
                Note($"{what}: back at {at:0.0}");
                if (LineOf(at) == null && Path(at, t, Solid, 12000, out var other) == null && other == null)
                {
                    string blockers = Blockers(at, t);
                    if (blockers != "" || !tooFar) back ??= $"no way from the arrival from {from} at {at:0.0}{blockers}";
                }
            }
            if (instead?.Exit is { } same && same.To == t.To) { GD.Print($"ZONEWALK ok: {what} is behind line {instead.Number}, which leads there too"); continue; }
            if (how != null && back != null && (crossed == null || !how.StartsWith("the arrival from " + t.To))) { bad++; GD.Print($"ZONEWALK FAILED: {what}: {back}, only from {how} at {origin:0.0}"); continue; }
            if (how != null) { GD.Print($"ZONEWALK ok: {what} from {how}{far}"); continue; }
            string blocked = "";
            foreach (var (_, spot, _) in starts.Take(3)) if ((blocked = Blockers(spot, t)) != "") break;
            bad++;
            GD.Print($"ZONEWALK FAILED: {what}: {why ?? back ?? "no way in"}{blocked}{(instead != null ? $"; line {instead.Number} to {instead.Exit?.To} is in front" : "")} [volume {t.Low:0.0} to {t.High:0.0}, {starts.Count} starts]");
        }
        GD.Print($"ZONEWALK {zone}: {bad} failures");
        return bad == 0;
    }
}

using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Zone lines, boats, travel spells and arrivals. CAMP_CHECK_ZONELINES_ONLY=1 checks the rules without a world, a zone code runs
/// through every line of that zone and lands at every way into it, and travel follows one line for real.
/// </summary>
internal static class ZoneLineChecks
{
    private static int _failures;

    private static void Check(bool ok, string what)
    {
        GD.Print($"ZONELINES {(ok ? "ok" : "FAILED")}: {what}");
        if (!ok) _failures++;
    }

    internal static bool RunRules()
    {
        _failures = 0;
        var exits = ZoneExits.Zones.SelectMany(z => ZoneExits.Of(z).Select(e => (From: z, Number: e.Key, Exit: e.Value))).ToList();
        Check(exits.Count > 450 && exits.All(e => ZoneExits.Knows(e.Exit.To)), $"{exits.Count} zone lines in {ZoneExits.Zones.Count()} zones lead to known zones");
        ZoneExit Line(string zone, int number) => ZoneExits.Of(zone)[number];
        Check(Line("gfaydark", 4).To == "crushbone" && Line("crushbone", 1).To == "gfaydark" && Line("gfaydark", 3).To == "butcher", "Greater Faydark leads to Crushbone and Butcherblock");
        Check(Line("airplane", 0).To == "freporte", "falling out of the Plane of Sky leads to East Freeport");
        var kept = Line("oasis", 2).From(120, -1900, 5, 77);
        Check(kept.X == 120 && kept.Y == 1530 && kept.Heading == 77, "a line without a coordinate or heading keeps the traveller's own");
        Check(Line("freporte", 11).From(-800, 0, 0, 0).X == 247 && Line("nro", 1).From(247, 0, 0, 0).X == -800, "the road between East Freeport and North Ro lines up both ways");

        Vector3 Way(float heading) => new(MathF.Sin(GameplaySession.YawOf(heading)), 0, MathF.Cos(GameplaySession.YawOf(heading)));
        // The world's x is minus the server's y, and its z is the server's x.
        Check(Way(0).DistanceTo(Vector3.Left) < .001f && Way(128).DistanceTo(Vector3.Back) < .001f, "headings turn the way EverQuest's do");
        Check(new[] { 0f, 77f, 300f, 511f }.All(h => Mathf.IsEqualApprox(GameplaySession.HeadingOf(GameplaySession.YawOf(h)), h, .01f)), "and survive a round trip");

        Check(ZoneExits.IsOpen("gfaydark", "crushbone") && ZoneExits.IsOpen("paineel", "hole"), "classic zones are open");
        Check(!ZoneExits.IsOpen("oasis", "timorous") && !ZoneExits.IsOpen("nro", "iceclad") && !ZoneExits.IsOpen("gfaydark", "poknowledge"), "later expansions are closed");
        Check(ZoneExits.IsOpen("fieldofbone", "kurn") && ZoneExits.IsOpen("fieldofbone", "cabeast") && !ZoneExits.IsOpen("fieldofbone", "nexus"), "but not to someone already in one");

        var spells = AbilityDatabase.All.Where(a => a.HasFlag("travel")).ToList();
        Check(spells.Count == ZoneExits.Spells.Count && spells.All(a => ZoneExits.Era(a.Destination?.Zone ?? "") <= a.Era) && spells.Count(a => a.Destination == null) == 7, $"{spells.Count} travel spells, 7 of them Gate");
        Check(spells.All(a => a.Level is > 0 and <= 50 && a.ManaCost > 0 && a.CastTimeSeconds > 0 && (!a.IsOpen || a.Destination is not { } to || ZoneExits.IsOpen("gfaydark", to.Zone))), "all of them can be learned and lead to open zones");
        Check(spells.Any(a => a.Destination?.Zone == "hateplane") && spells.Any(a => a.Destination?.Zone == "airplane"), "wizards reach the Planes of Hate and Sky");
        Check(ZoneExits.Boats.All(b => ZoneExits.Boats.Any(o => o.Zone == b.To.To)), "every boat leads to a pier with another boat");
        GD.Print($"ZONELINES rules: {_failures} failures");
        return _failures == 0;
    }

    // These end in the air, and the traveller falls to the ground, into the sea or into the arena.
    private static readonly HashSet<(string From, string To)> Falls = [("airplane 0", "freporte"), ("potactics 5", "potactics"), ("shadowhaven 10", "echo"), ("shadowhaven 12", "paludal"), ("mischiefplane PURPTREE200 128", "cobaltscar")];

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world)
    {
        _failures = 0;
        var player = world.Player!;
        string zone = world.ZoneCode;
        game.Character.DebugUnkillable = true;
        foreach (CombatMob mob in game.Combat.Mobs) mob.AttacksOnSight = false;
        if (PlaneAccess.Of(world.ZoneCode) != null)
        {
            Expansions.Set(Expansions.PlanesOfPower);
            game.Character.SetLevelToMax();
            PlaneAccess.SetAll(game.QuestRecord.Memory, true);
        }
        var mapper = EqZoneMapper.TryLoad(world.AssetsRoot, zone, world.Meta.UnitScale)!;
        (string Zone, SpellDestination? Place)? asked = null;
        game.TravelRequested += (to, place) => asked = (to, place);
        async Task Frames(int count)
        {
            for (int i = 0; i < count; i++) await player.ToSignal(player.GetTree(), SceneTree.SignalName.PhysicsFrame);
            await player.ToSignal(player.GetTree(), SceneTree.SignalName.ProcessFrame);
        }

        // A level 1 character can be dead by now in a place like Skyfire. Nothing works until they are back.
        for (int i = 0; i < 60 && !game.Character.IsAlive; i++) await Frames(30);

        if (world.Regions is { } regions)
        {
            foreach (string row in Godot.FileAccess.GetFileAsString("res://docs/research/zone-lines/zone-lines.tsv").Split('\n').Skip(1))
            {
                string[] c = row.TrimEnd('\r').Split('\t');
                if (c.Length < 9 || c[1] != zone || !c[8].Contains("client") || c[8].StartsWith("no volume")) continue;
                float[] lo = c[3].Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray(), hi = c[4].Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                bool Is(Vector3 at) => regions.LineAt(at) is { } l && (l.Number >= 0 ? l.Number.ToString() == c[2] : c[2] == "own" && (l.Exit?.To ?? c[5]) == c[5]);
                // A spot inside the volume with a spot outside it within a stride, on the floor where there is one.
                (Vector3 In, Vector3 Out)? step = null;
                bool standing = false;
                for (int i = 0; i < 60 * 60 * 8 && !standing; i++)
                {
                    int a = i % 60, b = i / 60 % 60, h = i / 3600;
                    Vector3 mid = mapper.ToWorld(lo[0] + (hi[0] - lo[0]) * (a + .5f) / 60, lo[1] + (hi[1] - lo[1]) * (b + .5f) / 60, lo[2] + (hi[2] - lo[2]) * (h + .5f) / 8);
                    bool On(float y) => !float.IsNaN(y) && (Is(new Vector3(mid.X, y + .9f, mid.Z)) || Is(new Vector3(mid.X, y + .1f, mid.Z)));
                    float near = world.ClosestFloor(mid.X, mid.Z, mid.Y - 1f, 1.5f, float.NaN), floor = On(near) ? near : world.ClosestFloor(mid.X, mid.Z, mid.Y, 30f, float.NaN);
                    bool stands = On(floor);
                    Vector3 body = stands ? new Vector3(mid.X, floor + .9f, mid.Z) : mid;
                    if (!stands && step != null || !Is(body) && !(stands && Is(body - Vector3.Up * .8f))) continue;
                    for (int k = 0; k < 48; k++)
                    {
                        Vector3 outside = body + new Vector3(MathF.Cos(k * MathF.Tau / 16), 0, MathF.Sin(k * MathF.Tau / 16)) * (3 + 3 * (k / 16));
                        if (k >= 32) outside = body + Vector3.Up * (1 + (k - 32) * .5f);
                        if (regions.LineAt(outside) != null || regions.LineAt(outside - Vector3.Up * .8f) != null) continue;
                        step = (body, outside);
                        standing = stands && k < 32;
                        break;
                    }
                }
                if (step is not { } found) { Check(false, $"line {c[2]} to {c[5]}: no way into its volume found"); continue; }
                player.TeleportTo(found.Out - Vector3.Up * .9f);
                // The front of the body counts, so look away from the line first.
                for (int k = 0; k < 16; k++)
                {
                    float yaw = k * MathF.Tau / 16;
                    player.SetFacingYaw(yaw);
                    if (regions.LineAt(found.Out + new Vector3(MathF.Sin(yaw), 0f, MathF.Cos(yaw)) * .6f) == null) break;
                }
                game.StepLineForTest(found.Out - Vector3.Up * .9f, true);
                asked = null;
                Vector3 before = player.GlobalPosition;
                game.StepLineForTest(found.In - Vector3.Up * .9f, false);
                if (PlaneAccess.Of(c[5]) != null) await Frames(4);
                bool dead = c[8].Contains("does nothing"), open = ZoneExits.IsOpen(zone, c[5]);
                bool went = c[5] == zone ? player.GlobalPosition.DistanceTo(before) > 1f : asked?.Zone == c[5];
                Check(dead || !open ? asked == null : went, $"line {c[2]} {(dead ? "does nothing" : open ? "leads to " + c[5] : "to " + c[5] + " is closed")}{(standing ? "" : " (not on foot)")}");
            }
        }

        // Before the landings, which may be far from here.
        foreach (var door in game.Doors?.All.Where(d => d.Def.Kind == DoorKind.Teleporter && d.Def.Present && d.Def.Usable).ToArray() ?? [])
        {
            asked = null;
            player.TeleportTo(door.Rest.Origin);
            if (door.Def.Keys is { Length: > 0 } keys)
            {
                Check(!game.UseDoor(door, player.GlobalPosition) && asked == null, $"{door.Def.Model} {door.Def.Id} is locked without its key");
                game.QuestRecord.Memory.Keys.Add(keys[0]);
            }
            if (door.Def.To!.Zone == zone)
            {
                bool used = game.UseDoor(door, player.GlobalPosition);
                Vector3 end = mapper.ToWorld(door.Def.To.X, door.Def.To.Y, door.Def.To.Z);
                await Frames(45);
                Vector3 now = player.GlobalPosition;
                float feet = world.ClosestFloor(now.X, now.Z, now.Y, 3f, float.NaN);
                Check(used && asked == null && !float.IsNaN(feet) && now.DistanceTo(end) < 4f, $"a click on {door.Def.Model} {door.Def.Id} leads within the zone ({end:0.0} -> {now:0.0})");
                foreach (int key in door.Def.Keys ?? []) game.QuestRecord.Memory.Keys.Remove(key);
                continue;
            }
            bool opened = game.UseDoor(door, player.GlobalPosition);
            await Frames(4);
            Check(opened && asked?.Zone == door.Def.To!.Zone, $"a click on {door.Def.Model} {door.Def.Id} leads to {asked?.Zone}");
        }

        // Everyone who comes here from anywhere lands on something, or in the water, and is not sent straight back.
        var arrivals = ZoneExits.Zones.Where(z => ZoneExits.IsOpen(zone, z)).SelectMany(z => ZoneExits.Of(z).Where(e => e.Value.To == zone && ZoneExits.IsOpen(z, zone)).Select(e => (What: $"{z} {e.Key}", e.Value)))
            .Concat(ZoneDoorData.Zones.Where(z => z != zone && ZoneExits.IsOpen(zone, z)).SelectMany(z => ZoneDoorData.Load(z).Where(d => d.Present && d.Kind == DoorKind.Teleporter && d.To?.Zone == zone)
                .Select(d => (What: $"{z} {d.Model} {d.Id}", Value: new ZoneExit(zone, d.To!.X, d.To.Y, d.To.Z, d.To.Heading)))))
            .Concat(ZoneExits.Boats.Where(b => b.To.To == zone).Select(b => (What: b.Name, Value: b.To)))
            .Concat(ZoneExits.Spells.Where(s => s.At?.To == zone).Select(s => (What: s.Name, Value: s.At!)));
        foreach (var (what, exit) in arrivals)
        {
            if (exit.X == null || exit.Y == null) continue;
            asked = null;
            bool placed = game.Arrive(exit.From(0, 0, 0, 0));
            Vector3 at = player.GlobalPosition;
            await Frames(45);
            Vector3 now = player.GlobalPosition;
            bool wet = world.Regions?.Contains(now + Vector3.Up * .3f) == true, drop = zone == "hole" && at.Y - now.Y > 6f || Falls.Contains((what, zone));
            float feet = world.ClosestFloor(now.X, now.Z, now.Y, 3f, float.NaN);
            Check(placed && asked == null && (wet || drop || !float.IsNaN(feet) && MathF.Abs(now.Y - at.Y) < 3f && new Vector2(now.X - at.X, now.Z - at.Z).Length() < 3f),
                $"arrival from {what} {(wet ? "in the water" : drop ? "falls" : "stands")}{(asked != null ? " and is sent on to " + asked.Value.Zone : "")} ({at:0.0} -> {now:0.0})");
        }

        foreach (Ferries.Moored boat in game.Ferries?.All ?? [])
        {
            asked = null;
            float floor = world.ClosestFloor(boat.Dock.X, boat.Dock.Z, boat.Dock.Y, 2f, float.NaN);
            Check(!float.IsNaN(floor), $"{boat.Def.Name}: the pier is there");
            player.TeleportTo(boat.Dock + Vector3.Up * .1f);
            await Frames(20);
            Vector3 eye = boat.Dock + Vector3.Up * 2f, middle = boat.Place * Ferries.Hull.GetCenter();
            Check(game.Ferries!.Hit(eye, eye.DirectionTo(middle), 200f) == boat, "its hull can be clicked from there");
            Vector3 pier = player.GlobalPosition;
            bool sailed = game.Board(boat);
            // Both ends can be in this zone.
            Check(sailed && (boat.Def.To.To == zone ? asked == null && player.GlobalPosition.DistanceTo(pier) > 30f : asked?.Zone == boat.Def.To.To), $"it sails to {boat.Def.To.To}");
            asked = null;
            player.TeleportTo(boat.Dock + Vector3.Right * 60f);
            Check(!game.Board(boat) && asked == null, "but not from afar");
        }
        if (zone == "butcher")
        {
            // Debug mode knows every spell and never fizzles.
            game.Escape.SetDebugEnabled(true);
            game.SetAllAbilities(true);
            foreach (var (id, to) in new[] { ("wizard_common_gate", "commons"), ("cleric_gate", "gfaydark") })
            {
                asked = null;
                bool began = game.Combat.TryUseAbility(id);
                for (int i = 0; i < 20 && asked == null; i++) await Frames(30);
                Check(began && asked?.Zone == to, $"{AbilityDatabase.Get(id)!.Name} leads to {asked?.Zone}");
            }
            game.Escape.SetDebugEnabled(false);
        }
        GD.Print($"ZONELINES {zone}: {_failures} failures");
        return _failures == 0;
    }
}

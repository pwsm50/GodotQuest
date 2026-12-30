using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Checks a zone's researched spawns in the loaded world. CAMP_CHECK_POPULATION=zone,zone runs them.</summary>
internal static class PopulationChecks
{
    /// <summary>The rules that need no world: weights, hours, clock rules and factions.</summary>
    internal static List<string> Rules()
    {
        var errors = new List<string>();
        void Check(bool ok, string what) { if (!ok) errors.Add(what); }
        var day = new SpawnEntry(1, 1, 5, 18);
        var night = new SpawnEntry(1, 1, 19, 4);
        for (int h = 0; h < 24; h++) Check(day.IsOpen(h) != night.IsOpen(h), "Hour windows overlap or leave a gap at " + h);
        var dusk = new SpawnCondition(1, "", 1, 2, [new(21 * 60 + 1, 1440, 1), new(7 * 60, 1440, 0)]);
        Check(dusk.ValueAt(22 * 60) == 1 && dusk.ValueAt(3 * 60) == 1 && dusk.ValueAt(12 * 60) == 0, "Clock rule");
        foreach (string zone in new[] { "butcher", "southkarana", "crushbone" }) Check(ZonePopulation.Load(zone) != null, "No data for " + zone);
        return errors;
    }

    internal static int Run(GameplaySession game, WorldSession world)
    {
        List<string> errors = new(), notes = new();
        var content = game.Content;
        if (content.Population is not { } data) { GD.Print($"POP {world.ZoneCode} has no population"); return 1; }
        var all = content.Populated;
        var alive = all.Where(n => n.IsAlive).ToList();

        // ----- Places.
        // Floors leave out steep ground, but a mob on a hillside is still on the ground.
        bool OnHill(SpawnedNpc n) => world.Map.Contains(n.WorldX, n.WorldZ) && MathF.Abs(world.Map.SampleHeight(n.WorldX, n.WorldZ, float.NaN) - n.WorldY) < 1f;
        int adrift = 0, still = 0;
        var floating = new List<string>();
        foreach (var npc in alive)
        {
            if (npc.Def.Creature is { Swims: true } or { Flies: true } || npc.Def.Point!.InWater) continue;
            still++;
            if (!float.IsFinite(world.ClosestFloor(npc.WorldX, npc.WorldZ, npc.WorldY, .3f, float.NaN)) && !OnHill(npc))
            {
                adrift++;
                floating.Add($"{npc.Def.SourcePoint} {npc.Name}@{npc.Def.EqX:0},{npc.Def.EqY:0},{npc.Def.EqZ:0} floor {world.ClosestFloor(npc.WorldX, npc.WorldZ, npc.WorldY, 60f, float.NaN) - npc.WorldY:0.0}");
            }
        }
        if (adrift > Math.Max(2, still / 50)) errors.Add($"{adrift} of {still} have no floor: {string.Join(" ", floating.Take(8))}");
        else if (adrift > 0) notes.Add($"{adrift} of {still} have no floor: {string.Join(" ", floating)}");
        var wrongModel = alive.Where(n => !Path.GetFileNameWithoutExtension(game.Actors.PortraitModel(n.Id)?.SourcePath ?? "").StartsWith(n.Def.ModelCode.Split('.')[0], StringComparison.OrdinalIgnoreCase))
            .Select(n => n.Name + " " + n.Def.ModelCode).Distinct().ToList();
        if (wrongModel.Count > 0) errors.Add("Models: " + string.Join(", ", wrongModel.Take(10)));

        // ----- Nobody stands inside a wall: something solid close by on nearly every side.
        var boxed = alive.Where(n => n.Def.Creature is { Swims: false } && Enumerable.Range(0, 8).Count(i =>
        {
            var way = new System.Numerics.Vector3(MathF.Sin(i * MathF.PI / 4), 0, MathF.Cos(i * MathF.PI / 4));
            return content.IsWalled(n.WorldPosition, way);
        }) >= 6).ToList();
        if (boxed.Count > 0) notes.Add($"{boxed.Count} in walls: {string.Join(" ", boxed.Take(12).Select(n => $"{n.Name}@{n.Def.EqX:0},{n.Def.EqY:0},{n.Def.EqZ:0}"))}");
        // Creatures that stand on one spot as a pair are a sign of data for two eras.
        var twins = alive.GroupBy(n => (n.Name, MathF.Round(n.WorldX), MathF.Round(n.WorldY), MathF.Round(n.WorldZ))).Where(g => g.Count() > 1).Select(g => $"{g.Key.Name} x{g.Count()}").ToList();
        if (twins.Count > 0) notes.Add("On one spot: " + string.Join(", ", twins.Take(12)));

        // ----- Groups never exceed their limit, whatever dies. Kills go through combat, as in play.
        content.Viewer = new(0, -9999, 1e6f);
        foreach (var group in all.GroupBy(n => n.Def.Point!.Group).Where(g => g.Key.Limit > 0))
            for (int i = 0; i < 40; i++)
            {
                var up = group.Where(n => n.IsAlive).ToList();
                if (up.Count > group.Key.Limit) { errors.Add($"Group {group.Key.Id} has {up.Count} up"); break; }
                if (up.Count == 0 && group.Any(n => n.RespawnTimer < 0 && !n.IsAlive) && group.All(n => n.IsAlive || n.RespawnTimer < 0) && group.All(n => n.Def.Point!.Condition == 0))
                { errors.Add($"Group {group.Key.Id} is stuck"); break; }
                foreach (var npc in up) content.Vanish(npc);
                foreach (var npc in group) if (npc.RespawnTimer > 0) npc.RespawnTimer = .01f;
                content.Tick(.02f);
            }

        // ----- Walking: twenty minutes, with the player far away and then near each walker.
        var start = all.Where(n => n.IsAlive).ToDictionary(n => n, n => (n.WorldPosition, n.Def));
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var lost = new HashSet<SpawnedNpc>();
        var moved = new HashSet<SpawnedNpc>();
        bool OverWater(SpawnedNpc n)
        {
            float bed = world.ClosestFloor(n.WorldX, n.WorldZ, n.WorldY, 400f, float.NaN);
            return float.IsFinite(bed) && game.IsWet(new(n.WorldX, bed + 2f, n.WorldZ));
        }
        const int Steps = 2400;
        for (int i = 0; i < Steps; i++)
        {
            if (i == Steps / 2 && start.Count > 0) content.Viewer = start.Keys.First().WorldPosition;
            content.Tick(.5f);
            if (i % 40 != 0) continue;
            foreach (var (npc, from) in start)
                if (System.Numerics.Vector3.Distance(npc.WorldPosition, from.WorldPosition) > .5f) moved.Add(npc);
            foreach (var npc in start.Keys)
                if (npc.IsAlive && !npc.Swimming && npc.Def.Creature is { Swims: false, Flies: false } && !npc.Def.Point!.InWater
                    && !float.IsFinite(world.ClosestFloor(npc.WorldX, npc.WorldZ, npc.WorldY, 1.5f, float.NaN)) && !OverWater(npc) && !OnHill(npc)) lost.Add(npc);
        }
        double tick = watch.Elapsed.TotalMilliseconds / Steps;
        var walkers = start.Where(p => p.Key.Route is { Points.Count: > 1 } r && r.Points.Any(w => MathF.Abs(w.OffsetX - r.Points[0].OffsetX) + MathF.Abs(w.OffsetZ - r.Points[0].OffsetZ) > 1f) && p.Key.Def.Creature!.Pace > .01f && p.Key.Def == p.Value.Def).ToList();
        int stuck = walkers.Count(p => !moved.Contains(p.Key));
        if (walkers.Count > 0 && stuck > walkers.Count / 3) errors.Add($"{stuck} of {walkers.Count} walkers never moved");
        if (lost.Count > Math.Max(3, start.Count / 14)) errors.Add($"{lost.Count} walked off the floor: {string.Join(" ", lost.Take(6).Select(n => $"{n.Name}/{n.Def.RoamPathId} now {n.WorldZ / .3048f:0},{-n.WorldX / .3048f:0},{n.WorldY / .3048f:0} floor {world.ClosestFloor(n.WorldX, n.WorldZ, n.WorldY, 60f, float.NaN) / .3048f:0}"))}");
        if (all.Any(n => n.IsAlive && !float.IsFinite(n.WorldX + n.WorldY + n.WorldZ))) errors.Add("Broken position");

        // ----- A kill starts the listed timer, and a save keeps timer, creature, level and place.
        var victim = all.FirstOrDefault(n => n.IsAlive && n.Def.IsAttackable && n.Def.Point!.Group.Limit == 0 && n.Def.Point.Event == null && n.Def.Creature!.RespawnSeconds == 0);
        if (victim != null)
        {
            var point = victim.Def.Point!;
            var mob = game.Combat.Mobs.FirstOrDefault(m => m.DefId == victim.Id);
            if (mob == null) { game.Tick(.01); mob = game.Combat.Mobs.FirstOrDefault(m => m.DefId == victim.Id); }
            if (mob == null) errors.Add("No fight for " + victim.Id);
            else
            {
                game.Combat.GuardStrike(mob, "test", 60, 2_000_000, 2_000_001);
                for (int i = 0; i < 40 && victim.IsAlive; i++) game.Combat.GuardStrike(mob, "test", 60, 2_000_000, 2_000_001);
                if (victim.IsAlive) errors.Add("Would not die: " + victim.Name);
                else if (GuardBook.Find(victim.Def.OccupantType)?.RespawnSeconds is > 0 and var soon ? MathF.Abs(victim.RespawnTimer - soon) > 1.1f : MathF.Abs(victim.RespawnTimer - point.RespawnSeconds) > point.VarianceSeconds / 2 + 1.1f) errors.Add($"Timer {victim.RespawnTimer} for {point.RespawnSeconds}±{point.VarianceSeconds / 2}");
            }
            var folder = Directory.CreateTempSubdirectory("CampCheck-pop-");
            try
            {
                var other = all.First(n => n.IsAlive && n.Def.Kind is not (NpcKind.Merchant or NpcKind.GuildMaster));
                var before = (other.WorldPosition, other.Def.OccupantType, other.PathIndex, victim.RespawnTimer);
                game.CaptureWorld("test").Write(folder.FullName);
                victim.RespawnTimer = 1e5f;
                other.OffsetX += 5;
                game.RestoreWorld(folder.FullName, "test");
                var after = (other.WorldPosition, other.Def.OccupantType, other.PathIndex, victim.RespawnTimer);
                if (before.OccupantType != after.OccupantType || before.PathIndex != after.PathIndex || MathF.Abs(before.RespawnTimer - after.RespawnTimer) > 5f || System.Numerics.Vector3.Distance(before.WorldPosition, after.WorldPosition) > .01f) errors.Add($"Save {before} came back as {after}");
            }
            finally { folder.Delete(true); }
        }

        // ----- Deaths that bring something else, and sets that come back together.
        foreach (var e in data.Events)
        {
            if (e.While.Length > 0)
            {
                var dead = all.First(n => n.Def.Point!.Group.Entries.Any(x => e.On.Contains(x.Type)));
                var keeper = all.First(n => n.Def.Point!.Group.Entries.Any(x => e.While.Contains(x.Type)));
                content.Occupy(keeper, data.Types[e.While.First(t => keeper.Def.Point!.Group.Entries.Any(x => x.Type == t))]);
                content.Occupy(dead, data.Types[e.On[0]]);
                dead.IsAlive = false;
                content.FollowDeath(dead);
                if (dead.RespawnTimer != 1f) errors.Add($"{dead.Name} was not called back by {keeper.Name}");
                continue;
            }
            var arrivals = all.Where(n => n.Def.Point!.Event == e).ToList();
            if (e.Cycle > 0)
            {
                foreach (var npc in arrivals.Where(n => n.IsAlive).ToList()) content.NotifyNpcKilled(npc.Id);
                if (arrivals.Any(n => n.IsAlive) || arrivals.Count(n => n.RespawnTimer == e.Cycle) != 1) errors.Add("Set timer did not start");
                foreach (var npc in arrivals) if (npc.RespawnTimer > 0) npc.RespawnTimer = .01f;
                content.Tick(.02f);
                if (!arrivals.Any(n => n.IsAlive)) errors.Add("Set did not return");
                continue;
            }
            if (e.Say != 0)
            {
                if (!data.Events.Any(o => o.Spawn.Contains(e.Say))) errors.Add("Nobody can say what brings " + e.Spawn[0]);
                continue;
            }
            var source = all.FirstOrDefault(n => n.Def.Point!.Event != e && (n.Def.Point.Event?.Spawn ?? n.Def.Point.Group.Entries.Select(x => x.Type)).Any(t => e.On.Contains(t)));
            if (source == null) { errors.Add("Nothing can set off " + e.Spawn[0]); continue; }
            int came = 0;
            content._eventLocks.Clear();
            foreach (var npc in all.Where(n => n.IsAlive && e.Spawn.Contains(n.Def.OccupantType)).ToList()) content.Vanish(npc);
            for (int i = 0; i < 600 && came == 0; i++)
            {
                content.Occupy(source, data.Types[(source.Def.Point!.Event?.Spawn ?? source.Def.Point.Group.Entries.Select(x => x.Type)).First(t => e.On.Contains(t))]);
                if (!source.Def.IsAttackable) break;
                source.IsAlive = false;
                if (e.Last) foreach (var npc in all.Where(n => n.IsAlive && e.On.Contains(n.Def.OccupantType)).ToList()) content.Vanish(npc);
                content.FollowDeath(source);
                if (e.DelayMax > 0f)
                {
                    foreach (var npc in arrivals) if (npc.RespawnTimer > 0f) npc.RespawnTimer = .01f;
                    content.Tick(.02f);
                }
                came = arrivals.Count(n => n.IsAlive);
            }
            if (!source.Def.IsAttackable) { GD.Print($"POP {world.ZoneCode} NOTE {source.Name} cannot be attacked, so {data.Types[e.Spawn[0]].Name} never comes"); continue; }
            if (came < 1 || came > e.CountMax) errors.Add($"{data.Types[e.Spawn[0]].Name} came {came} times for {source.Name}");
        }

        int hostile = all.Count(n => n.IsAlive && n.Def.AttacksOnSight);
        GD.Print($"POP {world.ZoneCode} points {all.Count}, up {alive.Count}, creatures {data.Types.Count}, routes {walkers.Count}, still {stuck}, adrift {adrift}, off floor {lost.Count}, hostile {hostile}, " +
                 $"tick {tick:0.00} ms, credits {data.Credits.Count}, kept [{string.Join(", ", data.Unmatched)}], {errors.Count} issues");
        foreach (string n in notes) GD.Print($"POP {world.ZoneCode} NOTE {n}");
        foreach (string e in errors) GD.Print($"POP {world.ZoneCode} ISSUE {e}");
        return errors.Count;
    }
}

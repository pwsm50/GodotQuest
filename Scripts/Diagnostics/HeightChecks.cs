using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Looks for creatures that hang in the air, and for fish on land. CAMP_CHECK_HEIGHTS=zone,zone runs zones the way a server
/// does, without pictures: every spawn point, every route, and twenty minutes of walking.
/// </summary>
internal static class HeightChecks
{
    private enum Place { Ground, Liquid, Air, Ashore, Treetop }

    private static bool IsFish(SpawnedNpc n) => n.Def.Creature is { Swims: true } || n.Def.IsAquatic;

    private static Place PlaceOf(WorldSession world, SpawnedNpc npc) => PlaceOf(world, new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ), IsFish(npc));

    private static Place PlaceOf(WorldSession world, Vector3 at, bool fish)
    {
        if (world.Water?.Contains(at + Vector3.Up * .3f) == true) return Place.Liquid;
        if (fish && !float.IsFinite(world.ClosestFloor(at.X, at.Z, at.Y, 1.5f, float.NaN))) return Place.Ashore;
        if (float.IsFinite(world.ClosestSlope(at.X, at.Z, at.Y, 1.5f))) return Place.Ground;
        // Floors leave out steep ground. The height map has it, but also the surface of lakes.
        if (world.OpenGround(at.X, at.Z, hills: true) is var top && MathF.Abs(top - at.Y) < 1.5f
            && world.Water?.Contains(new Vector3(at.X, top - .5f, at.Z)) != true) return Place.Ground;
        return Place.Air;
    }

    internal static async Task<bool> RunAll(Node host, CmdLineOptions opts, string cache, string assets, string zones)
    {
        int bad = 0;
        foreach (string zone in zones.Split(','))
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var folder = Directory.CreateTempSubdirectory("eq-heights-");
            var space = new SubViewport { OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, Size = new Vector2I(2, 2) };
            try
            {
                if (!WorldSession.CanServe(cache, zone)) { GD.Print($"HEIGHT {zone} ISSUE is not converted"); bad++; continue; }
                var world = await WorldSession.BuildShellAsync(cache, assets, zone);
                var game = await EngineWork.Run(() => GameplaySession.Serve(host, world, opts, folder.FullName));
                host.AddChild(space);
                space.AddChild(world.WorldRoot);
                game.SetProcess(false);
                world.WorldRoot.AddChild(game);
                game.Wake();
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                bad += Zone(game, world, clock);
            }
            catch (Exception e) { GD.Print($"HEIGHT {zone} ISSUE {e}"); bad++; }
            finally
            {
                space.QueueFree();
                folder.Delete(true);
            }
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        GD.Print($"HEIGHT finished, {bad} creatures or zones with issues");
        return bad == 0;
    }

    private static int Zone(GameplaySession game, WorldSession world, System.Diagnostics.Stopwatch clock)
    {
        var content = game.Content;
        string Loc(System.Numerics.Vector3 p) => world.Regions?.ToServer(new Vector3(p.X, p.Y, p.Z)) is { } s ? $"{s.X:0},{s.Y:0},{s.Z:0}" : $"{p.X:0},{p.Y:0},{p.Z:0} m";
        bool Counts(SpawnedNpc n) => n.IsAlive && n.Def.Creature is not { Flies: true };
        var moved = new HashSet<SpawnedNpc>();
        var wrong = new Dictionary<SpawnedNpc, (int Seen, string Where)>();
        string Under(SpawnedNpc n)
        {
            float floor = float.NaN, over = float.NaN;
            for (float d = 0; d < 200 && float.IsNaN(floor); d += 1) floor = world.ClosestFloor(n.WorldX, n.WorldZ, n.WorldY - d, .6f, float.NaN);
            for (float d = 0; d < 200 && float.IsNaN(over); d += 1) over = world.ClosestFloor(n.WorldX, n.WorldZ, n.WorldY + d, .6f, float.NaN);
            return $"floor {floor - n.WorldY:0.0} and {over - n.WorldY:+0.0} m";
        }
        // Higher than the ground, and higher than its data puts it anywhere: on a tree or a roof.
        bool OnTop(SpawnedNpc n) => !n.Swimming && content.IsOnTop(n);
        var tops = new HashSet<SpawnedNpc>();
        void Look(SpawnedNpc n, string when)
        {
            var place = PlaceOf(world, n);
            if (place == Place.Ground && OnTop(n)) { place = Place.Treetop; tops.Add(n); }
            // The sirens of the Ocean of Tears sit on their island. Nothing else that swims may leave the water.
            if (place == Place.Ground && IsFish(n) && (n.Def.Point is { InWater: true } || moved.Contains(n))) place = Place.Ashore;
            if (place is not (Place.Air or Place.Ashore or Place.Treetop)) return;
            var old = wrong.GetValueOrDefault(n);
            wrong[n] = (old.Seen + 1, old.Where ?? $"{n.Name} {n.Def.ModelCode} {n.Def.RoamPathId} {when} {(place == Place.Air ? "in the air" : place == Place.Treetop ? "on a treetop or roof" : "out of the water")} at {Loc(n.WorldPosition)}, {Under(n)}");
        }

        // Below something that is only solid ground from above, and not on a floor its data knows: slipped through, or listed there.
        var sunk = new Dictionary<SpawnedNpc, (int Seen, string Where)>();
        float lowest = world.Bottom;
        void Sunk(SpawnedNpc n, float start)
        {
            if (!n.IsAlive || n.Lost || n.Def.Point is not { } point) return;
            var feet = new Vector3(n.WorldX, n.WorldY + .5f, n.WorldZ);
            if (world.NextSurface(feet + Vector3.Up, true) is not { FacesUp: true } over) return;
            // Inside a rock or a tree, which have no inner side, it still stands on the land.
            if (MathF.Abs(world.OpenGround(n.WorldX, n.WorldZ, true) - n.WorldY) < .5f || world.IsLoose(over.Face)) return;
            float known = MathF.Min(start, n.Route?.Points.Min(p => p.FloorHint) ?? float.MaxValue);
            if (world.NextSurface(feet, false) is { } floor && floor.Y > lowest + 1f && (point.Box != null || n.WorldY > known - 3f)) return;
            sunk[n] = (sunk.GetValueOrDefault(n).Seen + 1, sunk.GetValueOrDefault(n).Where ?? $"at {Loc(n.WorldPosition)}, {over.Y - n.WorldY:0} m under it");
        }

        // ----- Every creature that can come up on every point.
        int stood = 0;
        if (content.Population is { } data)
            foreach (var npc in content.Populated.Where(n => !n.Lost && n.Def.Point!.Event == null).ToList())
                foreach (int type in npc.Def.Point!.Group.Entries.Select(e => e.Type).Where(t => t != 0).DistinctBy(t => (data.Types[t].Swims, data.Types[t].Flies, data.Types[t].Model)).Take(4).ToList())
                {
                    content.Occupy(npc, data.Types[type]);
                    if (!Counts(npc)) continue;
                    stood++;
                    Look(npc, "stands");
                }
        int spawns = wrong.Count;

        // ----- Somebody on every route that only quest scripts use.
        if (content.QuestRoutes is { } scripted)
            foreach (var route in scripted.Routes.Where(r => r.Points.Count > 1 && !content.Npcs.Any(n => n.Route == r)).ToList())
            {
                var start = route.Points[0];
                var walker = new CreatureType { Id = 1, Name = "a walker", Model = "hum", Kind = NpcKind.Npc, Level = 1, MaxLevel = 1, Size = 6, Hp = 10, Pace = 2 };
                content.AddScripted(scripted, walker, new System.Numerics.Vector3(content.OriginX + start.OffsetX, start.FloorHint ?? 0, content.OriginZ + start.OffsetZ), 0, route);
            }

        // ----- Twenty minutes of walking, with somebody near everyone.
        var all = content.Npcs.ToList();
        content.Viewers = all.Where(n => n.IsAlive).Select(n => n.WorldPosition).DistinctBy(p => ((int)(p.X / 100), (int)(p.Z / 100))).ToList();
        var from = all.ToDictionary(n => n, n => n.WorldPosition);
        int samples = 0, swimming = 0, liars = 0;
        const int Steps = 2400;
        var tick = new System.Diagnostics.Stopwatch();
        for (int i = 0; i < Steps; i++)
        {
            tick.Start();
            content.Tick(.5f);
            tick.Stop();
            if (i % 8 != 0) continue;
            foreach (var n in all)
            {
                if (!Counts(n)) continue;
                samples++;
                if (n.Swimming) swimming++;
                if (n.Swimming && PlaceOf(world, n) != Place.Liquid) liars++;
                if (System.Numerics.Vector3.Distance(n.WorldPosition, from[n]) > 1f) moved.Add(n);
                Look(n, "walks");
                Sunk(n, from[n].Y);
            }
        }
        // A fish whose route leads out of the water has nowhere to go, which is worth knowing.
        int fish = all.Count(n => n.IsAlive && IsFish(n) && n.Route is { Points.Count: > 1 }), stuck = all.Count(n => n.IsAlive && IsFish(n) && n.Route is { Points.Count: > 1 } && !moved.Contains(n));
        int dry = 0, places = 0;
        foreach (var route in (content.Population ?? content.QuestRoutes)?.Routes ?? [])
            foreach (var p in route.Points)
            {
                places++;
                if (PlaceOf(world, new Vector3(content.OriginX + p.OffsetX, p.FloorHint ?? 0, content.OriginZ + p.OffsetZ), false) == Place.Air) dry++;
            }
        // Where roamers may come up: how much of it has something above the ground, and where the ground cannot be told.
        var dice = new Random(1);
        int tried = 0, covered = 0, unsure = 0;
        var asked = new System.Diagnostics.Stopwatch();
        var boxes = content.Populated.Where(n => n.Def.Point!.Box != null).Select(n => n.Def.Point!.Box!.Value).ToList();
        for (int i = 0; i < 2000 && boxes.Count > 0; i++)
        {
            var box = boxes[dice.Next(boxes.Count)];
            float x = content.OriginX + float.Lerp(box.X1, box.X2, dice.NextSingle()), z = content.OriginZ + float.Lerp(box.Z1, box.Z2, dice.NextSingle());
            if (!world.Map.Contains(x, z) || float.IsNaN(world.ClosestFloor(x, z, world.Map.SampleHeight(x, z, float.NaN), 500f, float.NaN))) continue;
            asked.Start();
            float ground = world.OpenGround(x, z);
            asked.Stop();
            tried++;
            if (float.IsNaN(ground)) unsure++;
            else if (world.HighestFloor(x, z, ground, 0f, MathF.Max(0f, world.Map.SampleHeight(x, z, ground) + 1.5f - ground)) > ground + 3f) covered++;
        }
        // An older save can have left somebody on a treetop.
        int left = 0, still = 0;
        void Put(SpawnedNpc n, System.Numerics.Vector3 at)
        {
            (n.OffsetX, n.OffsetZ) = (at.X - content.OriginX, at.Z - content.OriginZ);
            (n.WorldX, n.WorldY, n.WorldZ) = (at.X, at.Y, at.Z);
        }
        foreach (var n in content.Populated.Where(n => n.IsAlive && n.Def.Point!.Box != null).Take(200).ToList())
        {
            var was = n.WorldPosition;
            var box = n.Def.Point!.Box!.Value;
            for (int i = 0; i < 40 && !content.IsOnTop(n); i++)
            {
                float x = content.OriginX + float.Lerp(box.X1, box.X2, dice.NextSingle()), z = content.OriginZ + float.Lerp(box.Z1, box.Z2, dice.NextSingle());
                float top = world.Map.Contains(x, z) ? world.HighestFloor(x, z, world.Map.SampleHeight(x, z, 0f), 2f, 2f) : float.NaN;
                if (float.IsFinite(top)) Put(n, new System.Numerics.Vector3(x, top, z));
            }
            if (content.IsOnTop(n))
            {
                left++;
                content.ComeDown(n);
                if (OnTop(n) || PlaceOf(world, n) is Place.Air)
                {
                    still++;
                    GD.Print($"HEIGHT {world.ZoneCode} did not come down: {n.Name} {n.Id} at {Loc(n.WorldPosition)}, {Under(n)}, ground {world.OpenGround(n.WorldX, n.WorldZ) - n.WorldY:0.0}, listed {n.Def.GroundHintY - n.WorldY:0.0}, {PlaceOf(world, n)}");
                }
            }
            else Put(n, was);
        }
        if (left > 0) GD.Print($"HEIGHT {world.ZoneCode} {(still == 0 ? "ok" : "ISSUE")}: {left} left on a treetop as by an old save, {still} still up there after it loads");
        if (tried > 0) GD.Print($"HEIGHT {world.ZoneCode} roaming area: {covered * 100f / tried:0.0}% has a treetop or roof above the ground, {unsure * 100f / tried:0.0}% unsure and not used, {asked.Elapsed.TotalMicroseconds / tried:0} us each");
        int often = wrong.Values.Sum(w => w.Seen);
        GD.Print($"HEIGHT {world.ZoneCode} {(wrong.Count == 0 ? "ok" : "FAIL")}: {all.Count} points, {stood} stood, {spawns} of them wrong, {wrong.Count} creatures wrong, {tops.Count} on treetops or roofs, {often} of {samples} samples, "
            + $"{swimming} swimming, {liars} swimming on land, {stuck} of {fish} fish stuck, {dry} of {places} route points in the air, tick {tick.Elapsed.TotalMilliseconds / Steps:0.00} ms, {clock.Elapsed.TotalSeconds:0} s");
        // ----- Nobody walks on the bottom of the box around the zone, and nobody stays there or outside its range after loading.
        int under = 0;
        float bottom = world.Bottom;
        foreach (var n in all.Where(n => n.IsAlive && n.WorldY < bottom + 2f && world.OpenGround(n.WorldX, n.WorldZ) > bottom + 30f))
        {
            under++;
            GD.Print($"HEIGHT {world.ZoneCode} ISSUE under the land: {n.Name} {n.Id} at {Loc(n.WorldPosition)}");
        }
        // Nor does anybody slip through a floor on the way.
        foreach (var (n, (seen, where)) in sunk.OrderByDescending(p => p.Value.Seen))
        {
            under++;
            GD.Print($"HEIGHT {world.ZoneCode} ISSUE {seen}x below the ground: {n.Name} {n.Id} {n.Def.RoamPathId} {where}");
        }
        if (ContentRuntime.IsOpenCountry(world.ZoneCode) && content.Populated.Count > 0)
        {
            var save = game.CaptureWorld("");
            var strays = content.Populated.Where(n => n.IsAlive && n.Def.Point!.Event == null && (n.Route != null || n.Def.Point.Box != null) && save.Actors.ContainsKey(n.Id)).ToList();
            foreach (var n in strays)
            {
                var state = save.Actors[n.Id];
                if (n.Route != null) state.Y = MathF.Min(n.Def.GroundHintY ?? 0f, n.Route.Points.Min(p => p.FloorHint) ?? 0f) - 60f;
                else state.X = MathF.Max(n.Def.Point!.Box!.Value.X1, n.Def.Point.Box.Value.X2) + 500f;
            }
            game.RestoreWorld(save);
            var astray = strays.Where(n => !n.IsAlive || content.HasLeftRange(n, n.OffsetX, n.WorldY, n.OffsetZ)).ToList();
            foreach (var n in astray) GD.Print($"HEIGHT {world.ZoneCode} did not go back: {n.Name} {n.Id} at {Loc(n.WorldPosition)}");
            int lost = astray.Count;
            under += lost;
            GD.Print($"HEIGHT {world.ZoneCode} {(lost == 0 ? "ok" : "ISSUE")}: {strays.Count} left outside their range or under the land as by an old save, {lost} still there after it loads");
        }
        under += Guards(game, world);
        // Our own people and animals have no height from the data to compare with. Those on a bridge or a floor of a house are fine.
        foreach (var n in all.Where(n => n.IsAlive && n.Def.Point == null && n.WorldY > world.OpenGround(n.WorldX, n.WorldZ) + 3f))
            GD.Print($"HEIGHT {world.ZoneCode} of our own, above the ground: {n.Name} {n.Id} at {Loc(n.WorldPosition)}, listed {n.Def.GroundHintY / .3048f:0}, ground {world.OpenGround(n.WorldX, n.WorldZ) / .3048f:0}");
        foreach (var n in all.Where(n => n.Lost))
            GD.Print($"HEIGHT {world.ZoneCode} left out, no ground anywhere near: {content.Population!.Types.GetValueOrDefault(n.Def.Point!.Group.Entries.First().Type)?.Name} {n.Id} at {Loc(new System.Numerics.Vector3(content.OriginX + n.OffsetX, n.Def.GroundHintY ?? 0, content.OriginZ + n.OffsetZ))}");
        foreach (var (seen, where) in wrong.Values.OrderByDescending(w => w.Seen).Take(6)) GD.Print($"HEIGHT {world.ZoneCode} ISSUE {seen}x {where}");
        return wrong.Count + still + under;
    }

    /// <summary>Every guard has a place, and those who were killed are back after a while in which nobody was in the zone.</summary>
    private static int Guards(GameplaySession game, WorldSession world)
    {
        var content = game.Content;
        var guards = content.Npcs.Where(n => n.Def.Kind == NpcKind.Guard && n.Def.Point is not { Event: not null }).ToList();
        if (guards.Count == 0) return 0;
        var lost = guards.Where(n => n.Lost || n.Off).ToList();
        var there = guards.Where(n => n.IsAlive).ToList();
        foreach (var n in there) content.NotifyNpcKilled(n.Id, "a check", credited: false);
        int fell = there.Count(n => !n.IsAlive);
        var save = game.CaptureWorld("");
        // Straight back into the zone, they are still dead.
        game.RestoreWorld(save);
        content.Tick(.5f);
        int early = there.Count(n => n.IsAlive);
        save.SavedMs -= 86_400_000;
        game.RestoreWorld(save);
        content.Tick(.5f);
        // Someone else may have come up in the place of one that shares it.
        var missing = there.Where(n => !n.IsAlive).ToList();
        bool fine = lost.Count == 0 && fell == there.Count && early == 0 && missing.Count == 0;
        GD.Print($"HEIGHT {world.ZoneCode} {(fine ? "ok" : "ISSUE")}: {guards.Count} guards, {there.Count} there, {lost.Count} without a place, {fell} killed, {early} back at once, {there.Count - missing.Count} back a day later"
            + (lost.Count + missing.Count > 0 ? ": " + string.Join(", ", lost.Concat(missing).Select(n => n.Name).Distinct()) : ""));
        return fine ? 0 : 1;
    }
}

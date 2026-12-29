using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using CampCheck.Player;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Doors, levers and lifts. CAMP_CHECK_DOORS_ONLY=1 checks the data without a world, models also looks for
/// the door models of every extracted zone, any zone code also uses every door
/// of that zone, a zone code with a number such as gfaydark:69 only rides that lift, gfaydark:-69 only looks for places where it catches the player, and gfaydark:spots measures the lifts for LiftSpots.json. gfaydark:riders lets a creature ride them after the player.
/// A zone needs its door models, so it needs an EverQuest installation.
/// </summary>
internal static class DoorChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"DOORS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    internal static bool RunRules()
    {
        _failures = 0;
        var zones = ZoneDoorData.Zones.ToDictionary(z => z, ZoneDoorData.Load);
        var all = zones.SelectMany(z => z.Value.Select(d => (Zone: z.Key, Door: d))).ToList();
        Check(zones.Count >= 150 && all.Count > 5000, $"{all.Count} objects in {zones.Count} zones");
        Check(zones.All(z => z.Value.Select(d => d.Id).Distinct().Count() == z.Value.Length), "ids are unique in each zone");
        var lost = all.Where(x => x.Door.Kind == DoorKind.Lever && x.Door.Trigger != 0 && zones[x.Zone].All(d => d.Id != x.Door.Trigger)).ToList();
        Check(lost.Count == 0, $"every linked lever has its target{string.Concat(lost.Select(x => $", {x.Zone} {x.Door.Id}"))}");
        var unknown = all.SelectMany(x => x.Door.Keys ?? []).Distinct().Where(k => DroppedItems.FindId(k) == null).ToList();
        Check(unknown.Count == 0, $"every key is an item in the game{string.Concat(unknown.Select(k => ", not " + k))}");
        string lifts = string.Join(", ", all.Where(x => x.Door.Kind == DoorKind.Lift).GroupBy(x => x.Zone).Select(g => $"{g.Key} {g.Count()}"));
        Check(zones["gfaydark"].Count(d => d.Kind == DoorKind.Lift) == 3 && zones["paineel"].Count(d => d.Kind == DoorKind.Lift) == 1, "lifts: " + lifts);
        Check(all.All(x => x.Door.Kind != DoorKind.Teleporter || x.Door.To != null), "every teleporter leads somewhere");
        GD.Print($"DOORS rules: {_failures} failures");
        return _failures == 0;
    }

    internal static bool RunModels(string assetsRoot)
    {
        _failures = 0;
        int zones = 0, found = 0;
        foreach (string zone in CampCheck.Shared.EqAssetsIndex.Load(assetsRoot).Zones.Keys)
        {
            var wanted = ZoneDoorData.Load(zone).Where(d => d.Present && d.Kind != DoorKind.Hidden).Select(d => d.Model).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (wanted.Count == 0) continue;
            var folders = EqObjectModels.Installations(assetsRoot, zone);
            if (folders.Count == 0) { Check(false, zone + " has no EverQuest folder"); continue; }
            var models = EqObjectModels.Load(folders, zone, wanted);
            var missing = wanted.Where(w => !models.Models.ContainsKey(w)).ToList();
            var bare = models.Models.Values.SelectMany(p => p).Where(p => p.Blend != EqModelBlend.Hidden && p.Texture != "" && models.Texture(p.Texture) == null).Select(p => p.Texture).Distinct().ToList();
            zones++; found += wanted.Count - missing.Count;
            if (missing.Count + bare.Count > 0) Check(false, $"{zone}: no model for {string.Join(", ", missing)}; no texture {string.Join(", ", bare)}");
        }
        Check(zones > 0, $"{found} door models found for {zones} zones");
        return _failures == 0;
    }

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task> capture, int only = 0, bool spots = false, bool riders = false)
    {
        _failures = 0;
        if (game.Doors is not { } doors || world.Player is not { } player) { Check(false, "the zone has no doors"); return false; }
        Check(doors.Missing.Count == 0, $"{doors.All.Count} objects have their model{string.Concat(doors.Missing.Select(m => ", not " + m))}");
        SceneTree tree = game.GetTree();
        var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
        async Task Tick(float seconds)
        {
            for (int i = (int)MathF.Ceiling(seconds * Engine.PhysicsTicksPerSecond); i > 0; i--) await game.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        }
        // Wide enough that the bars of a cell stop it. Boulders are hollow, so from inside them it looks outward.
        bool Stops(ZoneDoors.Placed door, Vector3 at)
        {
            var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(at, at + door.Rest.Basis.X * 3f, ZoneDoors.SolidLayer));
            return hit.Count != 0 && hit["collider"].AsGodotObject() == door.Body
                || space.IntersectShape(new PhysicsShapeQueryParameters3D { Shape = new SphereShape3D { Radius = .35f }, Transform = new Transform3D(Basis.Identity, at), CollisionMask = ZoneDoors.SolidLayer }).Count != 0;
        }
        bool Hits(Vector3 from, Vector3 to, uint mask) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(from, to, mask)).Count != 0;

        if (riders) return await LiftChecks.RunPrivate(game, world, Tick);
        if (spots) { await Spots(); return _failures == 0; }
        if (only == 0) await EveryDoor();
        if (only >= 0) await Lifts();
        await Caught();
        GD.Print($"DOORS {world.ZoneCode}: {_failures} failures");
        return _failures == 0;

        async Task EveryDoor()
        {
            world.Player.TeleportTo(player.GlobalPosition + Vector3.Up * 400f);
            var leaves = doors.All.Where(d => d.Def.Kind == DoorKind.Door && d.Def.Usable).ToList();
            var ways = leaves.ToDictionary(d => d, d => d.Body.GlobalTransform * d.Model.Bounds.GetCenter());
            int blocked = leaves.Count(d => Stops(d, ways[d]));
            Check(blocked == leaves.Count, $"{blocked} of {leaves.Count} closed doors stop the player{string.Concat(leaves.Where(d => !Stops(d, ways[d])).Take(12).Select(d => $", not {d.Def.Id} {d.Def.Model} type {d.Def.Type}"))}");
            foreach (var door in leaves) if (!door.Open) doors.Use(door);
            await Tick(3.3f);
            Check(leaves.All(d => d.Open && !d.IsMoving), "all of them open");
            var shut = leaves.Where(d => Stops(d, ways[d])).ToList();
            Check(shut.Count <= leaves.Count / 20, $"{leaves.Count - shut.Count} of {leaves.Count} open doors let the player through{string.Concat(shut.Take(12).Select(d => $", not {d.Def.Id} {d.Def.Model} type {d.Def.Type}"))}");
            await Tick(6f);
            var late = leaves.Where(d => d.Open && d.Def.Stay <= 5f).ToList();
            Check(late.Count == 0 && leaves.Where(d => d.Def.Stay <= 5f).All(d => Stops(d, ways[d])), $"all shut by themselves again{string.Concat(late.Take(8).Select(d => ", not " + d.Def.Id))}");

            // One door of each model, shut and open, with the camera behind the player.
            foreach (var door in leaves.Where(d => d.Def.Type <= 7 && d.Def.Trigger == 0).DistinctBy(d => d.Def.Model).Take(3))
            {
                Vector3 middle = door.Bounds.GetCenter(), front = middle + door.Rest.Basis.X * 3f;
                front.Y = world.ClosestFloor(front.X, front.Z, door.Rest.Origin.Y, 2f, door.Rest.Origin.Y) + .05f;
                player.TeleportTo(front);
                float yaw = MathF.Atan2(door.Rest.Basis.X.X, door.Rest.Basis.X.Z);
                player.SetFacingYaw(yaw + Mathf.Pi);
                world.CameraRig.AddYaw(yaw - world.CameraRig.Yaw);
                await capture($"door_{world.ZoneCode}_{door.Def.Model}_shut");
                doors.Use(door);
                await capture($"door_{world.ZoneCode}_{door.Def.Model}_open");
            }
            await Tick(6.5f);

            // ---- locks, reach and levers
            if (doors.All.FirstOrDefault(d => d.Def.Kind == DoorKind.Door && d.Def.Usable && d.Def.Keys is { Length: > 0 }) is { } locked)
            {
                string key = DroppedItems.IdOf(locked.Def.Keys![0]);
                var bag = game.Character.Inventory;
                player.TeleportTo(locked.Bounds.GetCenter());
                while (bag.Take(key)) { }
                bool closed = !game.UseDoor(locked, player.GlobalPosition);
                bag.Grant(key);
                Check(!game.UseDoor(locked, player.GlobalPosition + Vector3.Right * 20f), "a door 20 m away is out of reach");
                Check(closed && game.UseDoor(locked, player.GlobalPosition) && locked.Open, $"door {locked.Def.Id} needs {ItemDatabase.Get(key)!.Name}");
                bag.Take(key);
            }
            foreach (var lever in doors.All.Where(d => d.Def.Kind == DoorKind.Lever && doors.Find(d.Def.Trigger)?.Def.Kind is DoorKind.Door))
            {
                var target = doors.Find(lever.Def.Trigger)!;
                bool was = target.Open;
                Transform3D before = doors.At(target, target.Moved);
                bool used = doors.Use(lever);
                await Tick(target.Seconds + .2f);
                Check(used && target.Open != was && doors.At(target, target.Moved) != before, $"{lever.Def.Model} {lever.Def.Id} moves {target.Def.Model} {target.Def.Id}");
                await Tick(Math.Max(lever.Def.Stay, target.Def.Stay) + target.Seconds);
            }

        }

        async Task Lifts()
        {
            foreach (var lift in doors.All.Where(d => d.Def.Kind == DoorKind.Lift && (only == 0 || d.Def.Id == only)))
            {
                string name = $"{lift.Def.Model} {lift.Def.Id}";
                // Two levers, one at each end, or the lift itself.
                var levers = doors.All.Where(d => d.Def.Trigger == lift.Def.Id).DefaultIfEmpty(lift).ToList();
                if (Standing(lift, levers[0].Bounds.GetCenter()) is not { } spot) { Check(false, name + " has nowhere to stand"); continue; }
                float travel = lift.Def.Travel * .3048f;
                foreach (int turn in new[] { 1, 2 })
                {
                    bool up = lift.Def.Inverted == lift.Open;
                    spot = Standing(lift, levers[0].Bounds.GetCenter())!.Value;
                    player.TeleportTo(spot + Vector3.Up * .05f);
                    await Tick(.5f);
                    float from = player.GlobalPosition.Y;
                    bool standing = doors.Rides(lift), used = doors.Use(levers[Math.Min(turn, levers.Count) - 1]);
                    float worst = 0f;
                    for (int i = 0; lift.IsMoving && i < 6000; i++)
                    {
                        await game.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
                        worst = MathF.Max(worst, MathF.Abs(player.GlobalPosition.Y - spot.Y - (lift.Body.GlobalPosition.Y - lift.Rest.Origin.Y - (up ? 0f : travel))));
                    }
                    await Tick(.3f);
                    float moved = player.GlobalPosition.Y - from;
                    Check(standing && used && doors.Rides(lift) && MathF.Abs(moved - (up ? travel : -travel)) < .15f && worst < .4f,
                        $"{name} carries the player {moved:0.0} m {(up ? "up" : "down")}, never more than {worst * 100f:0} cm off its floor");
                    Vector3 off = Exit(player.GlobalPosition);
                    Check(off != Vector3.Zero, $"{name} meets a floor to step onto {(up ? "at the top" : "at the bottom")}");
                    await capture($"lift_{world.ZoneCode}_{lift.Def.Id}_{(up ? "top" : "bottom")}");
                    if (off == Vector3.Zero) continue;
                    Vector3 start = player.GlobalPosition;
                    for (int i = 0; i < 300 && Flat(off - player.GlobalPosition) > .3f; i++)
                {
                    Vector3 way = ((off - player.GlobalPosition) with { Y = 0f }).Normalized();
                    float yaw = world.CameraRig.Yaw;
                    player.SetTestInput(new Vector2(way.Dot(new Vector3(MathF.Cos(yaw), 0f, -MathF.Sin(yaw))), way.Dot(new Vector3(-MathF.Sin(yaw), 0f, -MathF.Cos(yaw)))));
                    await game.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
                }
                player.ClearTestInput();
                await Tick(.5f);
                    Check(Flat(off - player.GlobalPosition) < 1f && MathF.Abs(player.GlobalPosition.Y - off.Y) < 1.2f, $"the player walks off {name} {(up ? "at the top" : "at the bottom")}, {Flat(off - player.GlobalPosition):0.0} m away and {player.GlobalPosition.Y - off.Y:0.0} m up from {off}, was {start}");
                }
                await Tick(1f);
                bool raised = lift.Def.Inverted != lift.Open;
                if (!raised) { doors.Use(levers[0]); await Tick(lift.Seconds + .5f); }
                // Down onto somebody.
                Vector3 under = Standing(lift, levers[0].Bounds.GetCenter())!.Value;
                float ground = world.ClosestFloor(under.X, under.Z, under.Y - travel, 5f, float.NaN);
                if (!float.IsNaN(ground))
                {
                    player.TeleportTo(new Vector3(under.X, ground + .05f, under.Z));
                    await Tick(.3f);
                    doors.Use(levers[0]);
                    await Tick(lift.Seconds + 1f);
                    Check(player.GlobalPosition.Y > ground - .3f && Flat(player.GlobalPosition - under) < 3f, $"{name} coming down does not push the player into the ground");
                }
                await Tick(lift.Def.Stay is > 0f ? 25f : 0f);
                if (lift.Def.Stay > 0f) Check(!lift.Open && !lift.IsMoving, $"{name} goes back by itself");
            }
        }

        // From everywhere on a lift and below it, up and down: nobody may end up caught in it.
        async Task Caught()
        {
            const int fast = 25;
            // The creatures of the zone would end the ride.
            game.Character.DebugUnkillable = true;
            var (ticks, steps) = (Engine.PhysicsTicksPerSecond, Engine.MaxPhysicsStepsPerFrame);
            (Engine.TimeScale, Engine.PhysicsTicksPerSecond, Engine.MaxPhysicsStepsPerFrame) = (fast, ticks * fast, steps * fast);
            async Task Wait(float seconds) { for (int i = (int)(seconds * ticks); i > 0; i--) await game.ToSignal(tree, SceneTree.SignalName.PhysicsFrame); }
            foreach (var lift in doors.All.Where(d => d.Def.Kind == DoorKind.Lift && (only is 0 or -1 || d.Def.Id == Math.Abs(only))))
            {
                int runs = 0, pushed = 0;
                var caught = new List<string>();
                player.Jumped += Count;
                void Count(Vector3 at, string why) { if (why == "FreePlayer") { pushed++; if (OS.HasEnvironment("CAMP_CHECK_LIFTS_TRACE")) GD.Print($"PUSH {lift.Def.Id} to {at}, the lift is at {lift.Moved:0.00}"); } }
                foreach (bool rises in new[] { true, false })
                {
                    // Open is up, unless the lift rests at the top.
                    async Task Set(bool high) { doors.Force(lift.Def.Id, high != lift.Def.Inverted); await Wait(lift.Seconds + .2f); }
                    var spots = new List<Vector3>();
                    player.TeleportTo(player.GlobalPosition + Vector3.Up * 400f);
                    await Set(!rises);
                    Aabb box = lift.Bounds;
                    float step = MathF.Max(1f, MathF.Sqrt(box.Size.X * box.Size.Z / 70f));
                    for (float x = box.Position.X + .3f; x < box.End.X; x += step)
                        for (float z = box.Position.Z + .3f; z < box.End.Z; z += step)
                        {
                            var on = space.IntersectRay(PhysicsRayQueryParameters3D.Create(new Vector3(x, box.End.Y + .1f, z), new Vector3(x, box.Position.Y - .1f, z), ZoneDoors.PickLayer));
                            if (on.Count == 0 || on["collider"].AsGodotObject() != lift.Body) continue;
                            Vector3 top = on["position"].AsVector3();
                            float floor = world.ClosestFloor(x, z, rises ? top.Y : top.Y - lift.Def.Travel * .3048f, 4f, float.NaN);
                            foreach (float y in float.IsNaN(floor) || floor > top.Y - .1f ? new[] { top.Y } : [top.Y, floor])
                            {
                                var body = new PhysicsShapeQueryParameters3D { Shape = new CapsuleShape3D { Radius = player.CapsuleRadiusMeters, Height = player.CapsuleHeightMeters }, CollisionMask = PlayerController.Solids };
                                body.Transform = new Transform3D(Basis.Identity, new Vector3(x, y + .06f + player.CapsuleHeightMeters / 2f, z));
                                if (space.IntersectShape(body, 1).Count == 0) spots.Add(new Vector3(x, y + .05f, z));
                            }
                        }
                    foreach (Vector3 spot in spots)
                    {
                        player.TeleportTo(player.GlobalPosition + Vector3.Up * 400f);
                        await Set(!rises);
                        player.TeleportTo(spot);
                        await Wait(.2f);
                        await Set(rises);
                        await Wait(1.5f);
                        runs++;
                        // Free means that some way leads on, after a step up.
                        Transform3D raised = player.GlobalTransform.Translated(Vector3.Up * .1f);
                        bool walks = Enumerable.Range(0, 16).Any(k => !player.TestMove(raised, new Vector3(MathF.Sin(k * Mathf.Tau / 16f), 0f, MathF.Cos(k * Mathf.Tau / 16f)) * 1f));
                        if (doors.Holds(lift) || !walks) caught.Add($"{spot} {(rises ? "up" : "down")} ended at {player.GlobalPosition}, {(walks ? "in the lift" : "cannot walk")}");
                    }
                }
                player.Jumped -= Count;
                Check(runs > 0 && caught.Count == 0, $"{lift.Def.Model} {lift.Def.Id} catches nobody in {runs} rides, {pushed} were pushed out{string.Concat(caught.Take(12).Select(c => "; " + c))}{(caught.Count > 12 ? $"; and {caught.Count - 12} more" : "")}");
            }
            (Engine.TimeScale, Engine.PhysicsTicksPerSecond, Engine.MaxPhysicsStepsPerFrame) = (1.0, ticks, steps);
        }

        // Where creatures stand on each lift and step off it, for LiftSpots.json. In EverQuest's coordinates.
        async Task Spots()
        {
            var mapper = EqZoneMapper.TryLoad(world.AssetsRoot, world.ZoneCode, world.Meta.UnitScale)!;
            player.TeleportTo(player.GlobalPosition + Vector3.Up * 400f);
            string Eq(Vector3 at) { Vector3 e = mapper.ToEq(at); return FormattableString.Invariant($"[{e.X:0.0},{e.Y:0.0},{e.Z:0.0}]"); }
            foreach (var lift in doors.All.Where(d => d.Def.Kind == DoorKind.Lift))
            {
                Vector3 near = (doors.All.FirstOrDefault(d => d.Def.Trigger == lift.Def.Id) ?? lift).Bounds.GetCenter();
                var ends = new List<(Vector3 Deck, Vector3 Beside)>();
                for (int i = 0; i < 2; i++)
                {
                    if (Standing(lift, near) is not { } deck) { Check(false, $"{lift.Def.Id} has nowhere to stand"); break; }
                    ends.Add((deck, Exit(deck)));
                    if (i == 1) break;
                    // Some move only by their levers.
                    doors.Force(lift.Def.Id, !lift.Open);
                    await Tick(lift.Seconds + .5f);
                }
                if (ends.Count < 2) continue;
                ends.Sort((a, b) => a.Deck.Y.CompareTo(b.Deck.Y));
                float rise = ends[1].Deck.Y - ends[0].Deck.Y;
                Check(MathF.Abs(rise - lift.Def.Travel * .3048f) < .2f, $"lift {lift.Def.Id} rose {rise:0.0} m");
                Check(ends.All(e => e.Beside != Vector3.Zero) && Flat(ends[0].Deck - ends[1].Deck) < .6f, $"lift {lift.Def.Id} has a floor beside it at both ends");
                GD.Print($"SPOT {{\"zone\":\"{world.ZoneCode}\",\"id\":{lift.Def.Id},\"deck\":{Eq(ends[0].Deck)},\"low\":{Eq(ends[0].Beside)},\"top\":{Eq(ends[1].Deck)},\"high\":{Eq(ends[1].Beside)}}}");
            }
        }

        static float Flat(Vector3 v) => new Vector2(v.X, v.Z).Length();

        // The middle of the widest place on the lift with room for the player.
        Vector3? Standing(ZoneDoors.Placed lift, Vector3 near)
        {
            Aabb box = lift.Bounds;
            var free = new List<Vector3>();
            for (float x = box.Position.X; x <= box.End.X; x += .5f)
                for (float z = box.Position.Z; z <= box.End.Z; z += .5f)
                {
                    var ray = space.IntersectRay(PhysicsRayQueryParameters3D.Create(new Vector3(x, lift.Body.GlobalPosition.Y + 1.8f, z), new Vector3(x, lift.Body.GlobalPosition.Y - .5f, z), 1 | ZoneDoors.PickLayer));
                    if (ray.Count != 0 && ray["collider"].AsGodotObject() == lift.Body && ray["normal"].AsVector3().Y > .9f) free.Add(ray["position"].AsVector3());
                }
            var inner = free.Where(p => free.Count(q => Flat(p - q) < 1.6f) > 24).ToList();
            return inner.Count == 0 ? null : inner.OrderByDescending(p => free.Count(q => Flat(p - q) < 3f)).ThenBy(p => Flat(p - near)).First();
        }

        // The closest floor of the zone beside the lift at about its height.
        Vector3 Exit(Vector3 here)
        {
            for (float far = 1.5f; far < 9f; far += .5f)
                for (int k = 0; k < 48; k++)
                {
                    Vector3 way = new(MathF.Sin(k * Mathf.Tau / 48f), 0f, MathF.Cos(k * Mathf.Tau / 48f)), at = here + way * far;
                    float floor = world.ClosestFloor(at.X, at.Z, here.Y, 1.2f, float.NaN);
                    if (float.IsNaN(floor) || Hits(here + Vector3.Up, at + Vector3.Up, 1 | ZoneDoors.SolidLayer)) continue;
                    if (Hits(at with { Y = floor + 2f }, at with { Y = floor - .8f }, ZoneDoors.PickLayer) || Hits(at with { Y = floor + 2f }, at with { Y = floor + .3f }, 1)) continue;
                    // Creatures have to get there, so not on the edge.
                    bool Edge(Vector3 way) => float.IsNaN(world.ClosestFloor(at.X + way.X, at.Z + way.Z, floor, .3f, float.NaN));
                    if (new[] { Vector3.Left, Vector3.Right, Vector3.Forward, Vector3.Back }.Any(side => Edge(side * .7f))) continue;
                    return at with { Y = floor };
                }
            return Vector3.Zero;
        }
    }
}

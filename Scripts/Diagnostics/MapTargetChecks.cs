using CampCheck.Game.Content;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The mark of the target on both maps, how far Tab reaches, and that walls stop it. CAMP_CHECK_FEEL_ONLY=maptarget plays a Warrior and maptargetranger a Ranger in a private world, CAMP_CHECK_ONLINE_ONLY=maptarget does the same on a server.</summary>
internal static class MapTargetChecks
{
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, Task> capture, Func<Task>? allowDebug = null)
    {
        var (hud, tracker, player) = (world.Hud, game.Tracker, world.Player!);
        var (big, mini) = (hud.WorldMap.View, hud.Minimap.View);
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task<bool> Until(Func<bool> done, double seconds = 20)
        {
            for (var clock = System.Diagnostics.Stopwatch.StartNew(); !done(); await Frames(1)) if (clock.Elapsed.TotalSeconds > seconds) return false;
            return true;
        }
        Vector2 Spot(ZoneMapView view, SpawnedNpc npc) => view.SpotOf(new("", "", 0, default, npc.WorldX, npc.WorldY, npc.WorldZ, 0));

        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        check(await Until(() => big.HasMap && mini.HasMap, 60), "the maps are drawn");
        if (!hud.WorldMapVisible) hud.ToggleWorldMap();
        game.SelectTarget(null);
        await Frames(5);
        check(big.AimSpot == null && mini.AimSpot == null, "nothing is marked without a target");

        // Beside a creature that walks if there is one, but not on it, so that the arrow does not cover the mark.
        var living = game.Content.Npcs.Where(n => n is { IsAlive: true, IsPlayer: false, Unseen: false }).ToArray();
        var from = living.ToDictionary(n => n, n => new Vector2(n.WorldX, n.WorldZ));
        await Frames(90);
        var mob = living.Where(n => n.IsAlive).MaxBy(n => new Vector2(n.WorldX, n.WorldZ).DistanceSquaredTo(from[n]) is > .01f and < 100 ? 1 : 0)!;
        float x = mob.WorldX + 25, z = mob.WorldZ;
        player.TeleportTo(new Vector3(x, world.ClosestFloor(x, z, mob.WorldY, 1e5f, mob.WorldY) + .05f, z));
        await Frames(20);
        bool tracks = tracker.Able;
        if (tracks) tracker.Turn(false);
        await Frames(20);
        check(!tracker.CanTrack && tracker.Contacts.Count == 0, tracks ? "tracking is turned off" : "this character cannot track");
        game.SelectTarget(mob);
        check(await Until(() => big.AimSpot != null && mini.AimSpot != null, 5), $"{mob.Name} is marked on both maps as the target");
        int off = 0, looked = 0;
        var start = new Vector2(mob.WorldX, mob.WorldZ);
        for (int i = 0; i < 180 && mob.IsAlive; i++)
        {
            await Frames(1);
            foreach (var view in new[] { big, mini })
                if (view.AimSpot is { } at) { looked++; if (at.DistanceTo(Spot(view, mob)) > 3) off++; }
        }
        check(looked > 100 && off == 0, $"the mark stays with it ({off} of {looked} looks beside it, {start.DistanceTo(new(mob.WorldX, mob.WorldZ)):0.0} m walked)");
        check(!hud.WorldMap.List.IsVisibleInTree() && tracker.Contacts.Count == 0, "and nothing else is told without tracking");
        await capture("map-target-full");
        hud.ToggleWorldMap();
        await Frames(5);
        await capture("map-target-mini");

        if (living.FirstOrDefault(n => n.IsAlive && n != mob && new Vector2(n.WorldX, n.WorldZ).DistanceTo(new(mob.WorldX, mob.WorldZ)) is > 5 and < 40) is { } other)
        {
            game.SelectTarget(other);
            await Frames(2);
            check(mini.AimSpot is { } at && at.DistanceTo(Spot(mini, other)) < 3, "the mark goes to the next target");
        }
        if (tracks)
        {
            tracker.Turn(true);
            game.SelectTarget(mob);
            check(await Until(() => tracker.Contacts.Any(c => c.Id == mob.Id), 5) && mini.AimSpot != null, "with tracking the target is marked too");
            await Frames(10);
            await capture("map-target-tracking");
        }
        game.SelectTarget(null);
        await Frames(2);
        check(mini.AimSpot == null, "letting go of the target takes the mark away");

        // Tab from a spot whose nearest creature is further away than Tab once reached.
        var hostile = game.Content.Npcs.Where(n => n is { IsAlive: true, IsPlayer: false, Unseen: false } && n.Def.IsAttackable && !n.Def.IsPeacefulGuard).ToArray();
        float Nearest(Vector2 at) => hostile.Min(n => at.DistanceTo(new(n.WorldX, n.WorldZ)));
        var spots = hostile.SelectMany(n => Enumerable.Range(0, 16).Select(i => (Mob: n, At: new Vector2(n.WorldX, n.WorldZ) + Vector2.FromAngle(i * Mathf.Tau / 16) * 105)))
            .Where(s => Nearest(s.At) is > 95 and < 115).Take(40).ToArray();
        check(spots.Length > 0, "there is a spot with no creature within 95 m");
        // A hill may hide the creature from one spot, so several are tried.
        bool found = false;
        foreach (var lonely in spots)
        {
            player.TeleportTo(new Vector3(lonely.At.X, world.ClosestFloor(lonely.At.X, lonely.At.Y, lonely.Mob.WorldY, 1e5f, lonely.Mob.WorldY) + .05f, lonely.At.Y));
            await Frames(20);
            found = game.CycleTarget();
            if (!found && lonely != spots[^1]) continue;
            var eye = world.CameraRig.Camera.GlobalPosition;
            float reach = game.Target is { } far ? new Vector2(eye.X, eye.Z).DistanceTo(new(far.WorldX, far.WorldZ)) : 0;
            check(found && reach is > 70 and <= 141, $"Tab targets {game.Target?.Name} {reach:0} m away");
            game.SelectTarget(null);
            break;
        }
        await Walls(game, world, check, Frames, allowDebug);
        player.InputEnabled = true;
    }

    /// <summary>The player in a closed room beside a creature, once with walls and once with closed doors around.</summary>
    private static async Task Walls(GameplaySession game, WorldSession world, Action<bool, string> check, Func<int, Task> frames, Func<Task>? allowDebug)
    {
        var player = world.Player!;
        async Task<bool> Beside(Func<SpawnedNpc, bool> whom, Func<bool> key)
        {
            foreach (var npc in game.Content.Npcs.Where(n => n is { IsAlive: true, IsPlayer: false, Unseen: false } && whom(n)).Take(25).ToArray())
            {
                float x = npc.WorldX + 14, z = npc.WorldZ, y = world.ClosestFloor(x, z, npc.WorldY, 6f, float.NaN);
                if (float.IsNaN(y)) continue;
                player.TeleportTo(new Vector3(x, y + .05f, z));
                await frames(20);
                game.SelectTarget(null);
                if (key()) return true;
            }
            return false;
        }
        async Task Room(string who, Func<bool> key)
        {
            foreach (var (layer, name) in new[] { (1u, "walls"), (ZoneDoors.SolidLayer, "closed doors") })
            {
                var room = new StaticBody3D { CollisionLayer = layer, CollisionMask = 0 };
                foreach (var side in new[] { Vector3.Right, Vector3.Left, Vector3.Up, Vector3.Down, Vector3.Back, Vector3.Forward })
                    room.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = Vector3.One * 8 - side.Abs() * 7.8f }, Position = side * 4 });
                world.WorldRoot.AddChild(room);
                room.GlobalPosition = player.GlobalPosition + Vector3.Up * 3;
                await frames(20);
                game.SelectTarget(null);
                check(!key() && game.Target == null, $"{who} behind {name} are not found");
                if (allowDebug != null) await allowDebug();
                game.Escape.SetDebugEnabled(true);
                check(key() && game.Target != null, $"in debug mode they are ({game.Target?.Name})");
                game.Escape.SetDebugEnabled(false);
                game.SelectTarget(null);
                check(!key(), "and not any more after debug mode");
                room.Free();
                await frames(20);
                game.SelectTarget(null);
                check(key(), $"without the {name} they are found");
            }
            game.SelectTarget(null);
        }
        bool mob = await Beside(n => n.Def.IsAttackable && !n.Def.IsPeacefulGuard, game.CycleTarget);
        check(mob, "Tab finds a creature in plain sight");
        if (mob) await Room("creatures", game.CycleTarget);
        bool villager = await Beside(n => !n.Def.IsAttackable || n.Def.IsPeacefulGuard, game.TargetNearestVillager);
        check(villager, "the villager key finds somebody in plain sight");
        if (villager) await Room("villagers", game.TargetNearestVillager);
    }
}

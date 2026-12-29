using CampCheck.Game.Tracking;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Waypoints on the map. CAMP_CHECK_MAP_ONLY=rules looks for ways on a made-up map, CAMP_CHECK_FEEL_ONLY=mapwaypoint clicks through the
/// maps in a private world and CAMP_CHECK_ONLINE_ONLY=waypoint does the same on a server.
/// </summary>
internal static class WaypointChecks
{
    internal static bool Rules()
    {
        bool passed = true;
        void Check(bool ok, string what) { GD.Print($"MAP {(ok ? "ok  " : "FAIL")} {what}"); passed &= ok; }
        var map = MadeUp();
        var finder = new GuideFinder();
        Vector3[] Find(Vector3 from, Vector3 to, bool everywhere = false) => finder.Find(map, from, to, (_, _, y) => y, default, map.GroundNear(to.X, to.Z, 4)!.Value.Floors, everywhere);

        var start = new Vector3(0, 0, 0);
        Check(map.GroundNear(40, 0, 4) is { Floors: [< 1, > 5] }, "the house has a ground floor and a roof");
        Find(start, new Vector3(40, 6, 0));
        Check(finder.Arrived && MathF.Abs(finder.End.Y) < .5f, $"a waypoint on a roof without stairs leads to the ground floor below it ({finder.End.Y:0.0} m)");
        Check(Waypoint.IsReached(new(new(40, 6, 0), [0, 6]), new(41, 0, 0), finder.End.Y), "and counts as reached there");
        var bridge = Find(start, new Vector3(0, 6, 60));
        Check(finder.Arrived && finder.End.Y > 5 && bridge.Length > 60, $"one on a bridge leads up its ramp ({finder.End.Y:0.0} m)");
        Check(!Waypoint.IsReached(new(new(0, 6, 60), [0, 6]), new(0, 0, 60), finder.End.Y), "and is not reached from below");
        Vector3 near = new(-30, 0, -90), over = new(-70, 0, -90);
        Find(near, over);
        Check(!finder.Arrived && !finder.GaveUp, "a way that leads far around a gorge is not found nearby");
        var around = Find(near, over, everywhere: true);
        Check(finder.Arrived && around.Max(p => p.Z) > 75, $"but it is in the whole zone, {around.Length * .7f:0} m long");
        Check(map.GroundNear(-50, -90, 3) == null && map.GroundNear(-50, -90, 8) != null && map.GroundNear(900, 900, 20) == null, "a click beside the ground takes the ground next to it, and far from any there is none");
        return passed;
    }

    /// <summary>200 by 200 m of ground with a gorge that is open at one end, a house with a flat roof, and a bridge with a ramp.</summary>
    private static ZoneMap MadeUp()
    {
        var at = new List<float>();
        void Floor(float x0, float z0, float x1, float z1, float y0, float y1) // y0 at x0, y1 at x1.
        {
            foreach (var (x, z) in new[] { (x0, z0), (x0, z1), (x1, z0), (x1, z0), (x0, z1), (x1, z1) }) at.AddRange([x, x == x0 ? y0 : y1, z]);
        }
        Floor(-100, -100, -56, 100, 0, 0);
        Floor(-56, 80, -44, 100, 0, 0);
        Floor(-44, -100, 100, 100, 0, 0);
        Floor(34, -6, 46, 6, 6, 6);
        Floor(-24, 56, -6, 64, 0, 6);
        Floor(-6, 56, 10, 64, 6, 6);
        var surface = new MeshSurfaceData { MaterialId = 1, Positions = [.. at], Normals = new float[at.Count], Uvs = new float[at.Count / 3 * 2], Indices = Enumerable.Range(0, at.Count / 3).ToArray() };
        using var bytes = new MemoryStream();
        ZoneBinary.WriteCell(bytes, [new MeshLodData { Surfaces = [surface] }]);
        var meta = new ZoneCacheMeta { ZoneCode = "gfaydark", Map = new MapMeta { MinX = -100, MinZ = -100, MaxX = 100, MaxZ = 100 }, Materials = [new MaterialMeta { Id = 1, Name = "obj_floor" }] };
        return ZoneMap.Build([bytes.ToArray()], meta, "", "", null);
    }

    /// <summary>Real pointer events on both maps of the loaded world.</summary>
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, Task> capture)
    {
        var hud = world.Hud;
        var (big, mini, waypoint, trail, compass) = (hud.WorldMap, hud.Minimap, game.Waypoint, game.Trail!, hud.Compass!);
        var port = game.GetViewport();
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task<bool> Until(Func<bool> done, double seconds = 20)
        {
            for (var clock = System.Diagnostics.Stopwatch.StartNew(); !done(); await Frames(1)) if (clock.Elapsed.TotalSeconds > seconds) return false;
            return true;
        }
        async Task Move(Vector2 to) { port.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to, Relative = Vector2.One }, true); await Frames(2); }
        async Task Click(Vector2 to, MouseButton with = MouseButton.Left)
        {
            await Move(to);
            foreach (bool down in new[] { true, false }) port.PushInput(new InputEventMouseButton { Position = to, GlobalPosition = to, ButtonIndex = with, Pressed = down }, true);
            await Frames();
        }
        Vector2 OnBig(Vector2 local) => big.View.GetGlobalTransform() * local;
        bool Dark() => !trail.Glowing;

        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        check(await Until(() => big.View.HasMap && mini.View.HasMap, 60), "the maps are drawn");
        if (!hud.WorldMapVisible) hud.ToggleWorldMap();
        await Frames(6);

        // A place in the middle of the map, away from the player and from what else could be clicked.
        var feet = world.Player.GlobalPosition;
        Vector2 spot = default;
        for (int i = 0; i < 400 && spot == default; i++)
        {
            var to = big.View.Size * new Vector2(.3f + i % 20 * .02f, .2f + i / 20 * .03f);
            if (big.View.PlaceAt(to) is { } p && p.At.DistanceTo(feet) is > 60 and < 400) spot = to;
        }
        check(spot != default, "there is a place for a waypoint");
        await Click(OnBig(spot), MouseButton.Right);
        check(big.WaypointButton.IsVisibleInTree() && big.WaypointButton.Text == "Set Waypoint" && waypoint.Place == null, "a right click offers to set a waypoint, and sets none yet");
        await capture("waypoint-menu");
        await Click(OnBig(spot + new Vector2(-150, 60)));
        check(!big.WaypointButton.IsVisibleInTree() && waypoint.Place == null, "a click beside it closes the menu");
        await Click(OnBig(spot), MouseButton.Right);
        await Click(big.WaypointButton.GetGlobalRect().GetCenter());
        check(waypoint.Place is { Zone: "" } && big.View.WaypointSpot!.Value.DistanceTo(spot) < 3 && !big.WaypointButton.IsVisibleInTree(), "the button sets it where the click was");
        check(await Until(() => trail.Glowing && trail.Arrived), $"the wisp leads there, {trail.WayForTest.Count} points found in {trail.SearchMs:0} ms");
        check(trail.WayForTest.Count > 0 && trail.WayForTest[^1].DistanceTo(waypoint.Place!.At) < 3, "and ends at the waypoint");
        check(compass.Lead != null, $"the compass points to it, {compass.Lead:0} degrees");
        await capture("waypoint-set");

        await Click(OnBig(big.View.WaypointSpot!.Value), MouseButton.Right);
        check(waypoint.Place == null && !big.WaypointButton.IsVisibleInTree(), "a right click on it clears it without a menu");
        check(await Until(Dark) && compass.Lead == null, "the wisp and the mark on the compass go out");

        // Ways to other zones.
        var exits = world.MapTask!.Result.Exits;
        if (exits.Count == 0) GD.Print("WAYPOINT this zone has no zone lines, so its labels are not checked");
        else
        {
            // CAMP_CHECK_MAP_EXIT=fearplane picks the way to that zone.
            string to = OS.GetEnvironment("CAMP_CHECK_MAP_EXIT");
            int exit = Enumerable.Range(0, exits.Count).First(i => big.View.LabelSpot(i) != null && (to == "" || exits[i].To == to));
            var label = OnBig(big.View.LabelSpot(exit)!.Value);
            await Click(label);
            string name = Game.Content.ZoneExits.NameOf(exits[exit].To);
            check(waypoint.Place?.Zone == name && waypoint.Place.At == exits[exit].At, $"a click on the label sets a waypoint to {name}");
            check(await Until(() => trail.Glowing && trail.Arrived), $"the wisp leads to the zone line, {trail.WayForTest.Count} points in {trail.SearchMs:0} ms");
            await capture("waypoint-zone-line");
            await Click(label);
            check(waypoint.Place == null, "a second click on the label clears it");
            await Click(label, MouseButton.Right);
            await Click(big.WaypointButton.GetGlobalRect().GetCenter());
            check(waypoint.Place?.Zone == name, "a right click on the label sets it to the zone line too");
            await Click(label, MouseButton.Right);
            check(waypoint.Place == null, "and another one clears it");
        }

        // A followed creature leads first.
        if (game.Tracker.CanTrack)
        {
            game.SetWaypoint(big.View.PlaceAt(spot));
            if (game.Tracker.Contacts.FirstOrDefault(c => c.Distance > 14).Id is { } id)
            {
                game.FollowTrail(id);
                check(await Until(() => trail.GoalId == id), "the wisp turns to a creature that is followed after that");
                game.FollowTrail(null);
                check(await Until(() => trail.GoalId?.StartsWith("waypoint") == true && trail.Glowing), "and back to the waypoint when it is let go");
            }
            game.SetWaypoint(null);
        }

        // The mini map shows it too, and clears it.
        var close = world.MapTask.Result.GroundNear(feet.X + 25, feet.Z, 10)!.Value;
        game.SetWaypoint(new WaypointPlace(new(close.At.X, close.Floors.Max(), close.At.Y), close.Floors));
        hud.ToggleWorldMap();
        await Frames(4);
        await capture("waypoint-mini");
        var pin = mini.View.GetGlobalTransform() * mini.View.WaypointSpot!.Value;
        await Click(pin, MouseButton.Right);
        check(waypoint.Place == null, "a right click on the mini map's mark clears it");

        // Going there ends it.
        game.SetWaypoint(new WaypointPlace(new(close.At.X, close.Floors.Max(), close.At.Y), close.Floors));
        await Until(() => trail.Arrived && trail.Glowing);
        world.Player.TeleportTo(new Vector3(close.At.X + 1, world.ClosestFloor(close.At.X + 1, close.At.Y, close.Floors.Max(), 6) + .1f, close.At.Y));
        check(await Until(() => waypoint.Place == null, 5) && await Until(Dark), "on reaching it the waypoint and the wisp are gone");
        world.Player.InputEnabled = true;
    }
}

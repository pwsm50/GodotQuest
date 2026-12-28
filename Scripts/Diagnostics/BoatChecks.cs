using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The ships. CAMP_CHECK_BOATS=rules checks the timetable without a world. Zone codes, as in freporte,oot, go aboard each ship that
/// calls there, sail with it and leave it, in the real zone, and take pictures where there is a display. voyage:Stormbreaker sails
/// a whole round through every zone of that ship.
/// </summary>
internal static class BoatChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"BOATS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    // ------------------------------------------------------------------------------------------------ the timetable

    internal static int RunRules()
    {
        _failures = 0;
        int open = Expansions.Open;
        Check(Sailings.All.Count == 18 && Sailings.All.Select(b => b.Name).Distinct().Count() == 18, $"{Sailings.All.Count} ships, each with its own name");
        foreach (var boat in Sailings.All)
        {
            var routes = boat.Legs.Select(l => new BoatRoute(boat, l)).ToArray();
            Check(boat.Legs.All(l => ZoneExits.Knows(l.Zone) && ZoneExits.Era(l.Zone) <= boat.Era), $"{boat.Name} sails with the expansion of its zones");
            double lost = 0, quickest = 0, turn = 0, moored = 0;
            const double step = .1;
            for (int i = 0; i < boat.Legs.Length; i++)
            {
                var leg = boat.Legs[i];
                var was = routes[i].At(0);
                for (double t = step; t <= leg.End; t += step)
                {
                    var now = routes[i].At(t);
                    quickest = Math.Max(quickest, Math.Sqrt(Math.Pow(now.X - was.X, 2) + Math.Pow(now.Y - was.Y, 2)) / step);
                    turn = Math.Max(turn, Math.Abs(((now.Heading - was.Heading) % 512 + 768) % 512 - 256) * 360 / 512 / step);
                    if (now.Stop >= 0) moored += step;
                    was = now;
                }
                // The next zone has the ship from the moment this one loses it, and it still waits there.
                var next = boat.After(leg);
                double into = Sailings.Into(boat, next, leg.Start + leg.End + .01);
                if (!boat.StaysInZone) lost = Math.Max(lost, into < next.Stops[0].Go ? 0 : 1);
            }
            Check(lost == 0, $"{boat.Name} is in its next zone before it sails on from there");
            Check(quickest <= boat.Speed * 1.05, $"{boat.Name} keeps to {boat.Speed} units a second ({quickest:0.0})");
            Check(turn < 50, $"{boat.Name} turns at most {turn:0} degrees a second");
            Check(boat.Legs.All(l => l.Stops.Skip(1).Zip(l.Stops, (b, a) => b.Arrive > a.Go && b.Go >= b.Arrive).All(x => x)), $"{boat.Name} arrives before it leaves, {moored / boat.Period:0%} of its time in port");
        }
        foreach (int era in new[] { 0, 1, 2 })
        {
            Expansions.Set(era);
            Check(Sailings.All.All(b => Sailings.Sails(b, "freporte") == b.Era <= era), $"with expansion {era} open, {Sailings.All.Count(b => Sailings.Sails(b, "freporte"))} ships sail");
        }
        Expansions.Set(open);
        Check(Sailings.All.Any(b => b.Legs.Any(l => l.Zone == "freporte")) && Sailings.LegAt(Sailings.Find("Stormbreaker")!, 543 + 100).Zone == "freporte", "Stormbreaker lies in Freeport when the timetable says so");

        foreach (var move in new[] { new PlayerMove(7, 1, 2, 3, .5f, 1, 80), new PlayerMove(7, 1, 2, 3, .5f, 1, 80, 3, 4, 5, 6, .25f) })
        {
            using var buffer = new MemoryStream();
            move.Write(new BinaryWriter(buffer));
            buffer.Position = 0;
            Check(PlayerMove.Read(new BinaryReader(buffer)) == move && buffer.Position == buffer.Length, $"a position {(move.Boat > 0 ? "on deck" : "on land")} takes {buffer.Length} bytes to send and arrives as it was");
        }
        GD.Print($"BOATS rules: {_failures} failures");
        return _failures;
    }

    // ------------------------------------------------------------------------------------------------ aboard

    private static void SetTime(Boat boat, BoatLeg leg, double into)
    {
        double ahead = into - Sailings.Into(boat, leg, Sailings.Now);
        GameClock.Ahead += (ahead < 0 ? ahead + boat.Period : ahead) / 3;
    }

    private static async Task Steps(SceneTree tree, int count)
    {
        for (int i = 0; i < count; i++) await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
    }

    /// <summary>Runs in a direction of the world, as the keys would.</summary>
    private static void Run(WorldSession world, Vector3 way, bool jump = false)
    {
        way = (way with { Y = 0 }).Normalized();
        float yaw = world.CameraRig.Yaw;
        world.Player!.SetTestInput(new Vector2(way.Dot(new Vector3(MathF.Cos(yaw), 0, -MathF.Sin(yaw))), way.Dot(new Vector3(-MathF.Sin(yaw), 0, -MathF.Cos(yaw)))), jump);
    }

    internal static async Task<int> RunZone(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        _failures = 0;
        string zone = world.ZoneCode;
        var player = world.Player!;
        var tree = world.WorldRoot.GetTree();
        SpellDestination? asked = null;
        void Listen(string to, SpellDestination? place) => asked = place;
        game.TravelRequested += Listen;
        if (game.Ferries is not { } ships) { Check(false, $"{zone} has ships"); return _failures; }
        var mapper = EqZoneMapper.TryLoad(world.AssetsRoot, zone, world.Meta.UnitScale)!;
        var seen = new HashSet<string>();
        foreach (var ship in ships.Fleet)
        {
            var stop = ship.Leg.Stops.FirstOrDefault(s => s.Pier != null) ?? ship.Leg.Stops.FirstOrDefault(s => s.Name != null);
            // Two ships share most routes.
            if (stop == null || !seen.Add(ship.Def.Model + string.Join(",", stop.Pier ?? [stop.At, ship.Leg.Points[0]]))) continue;
            string name = $"{zone}: {ship.Def.Name}";
            ships.Carrier = null;
            asked = null;
            SetTime(ship.Def, ship.Leg, stop.Arrive + 2);
            await Steps(tree, 4);
            Check(ship.Here && ship.Stop == stop && ship.IsStill, $"{name} lies at {Sailings.Describe(ship.Leg, stop)}");
            Vector3 pier = ship.Place * ship.Spots[0];
            if (stop.Pier is [var x, var y, var z])
            {
                pier = world.Landing(new SpellDestination(zone, x, y, z, 0f))!.Value.At;
                Check(ship.Away(pier) < 60f, $"{name} is {ship.Away(pier):0.0} m from its pier");
                player.TeleportTo(pier);
                await Steps(tree, 30);
                Check(player.IsGrounded && ships.Carrier == null, "and the pier is dry and no part of the ship");
                if (capture != null) await Picture(world, capture, $"boat-{zone}-{ship.Def.Name}-pier", ship, pier);
                var plank = ship.Planks.GetValueOrDefault(stop);
                bool bridged = plank is { Length: > 0 };
                float way = bridged ? plank![0].Solid.Position.X : 0f;
                GD.Print($"BOATS note {name}: {(bridged ? $"a gangplank of {plank!.Length}" : "no gangplank")}");
                // By foot: along the pier to the middle of the ship, where it is widest, and across with a jump now and then.
                async Task<bool> Walk(Func<bool> there, float across)
                {
                    for (int i = 0; i < 600 && !there(); i++)
                    {
                        Vector3 local = ship.Place.AffineInverse() * player.GlobalPosition;
                        bool beside = MathF.Abs(local.X - way) < .3f;
                        Run(world, beside ? ship.Place.Basis.Z * across : ship.Place.Basis.X * (way - local.X), i % 50 > 40);
                        await Steps(tree, 1);
                    }
                    player.SetTestInput(Vector2.Zero);
                    await Steps(tree, 20);
                    return there();
                }
                float side = -MathF.Sign((ship.Place.AffineInverse() * pier).Z);
                bool walked = await Walk(() => ships.Carrier == ship, side);
                GD.Print($"BOATS note {name}: {(walked ? "can" : "CANNOT")} be boarded on foot from the pier ({(ship.Place.AffineInverse() * player.GlobalPosition) / world.Meta.UnitScale * 10f:0})");
                game.Board(ship);
                await Steps(tree, 20);
                // Round the mast, along the side.
                for (int i = 0; bridged && i < 200 && MathF.Abs((ship.Place.AffineInverse() * player.GlobalPosition).Z) < MathF.Max(ship.Plank.X, ship.Plank.Y); i++) { Run(world, ship.Place.Basis.Z * -side); await Steps(tree, 1); }
                walked = await Walk(() => player.IsSwimming || ships.Carrier == null && player.IsGrounded, -side);
                GD.Print($"BOATS note {name}: {(walked && !player.IsSwimming ? "can" : "CANNOT")} be left on foot ({(ship.Place.AffineInverse() * player.GlobalPosition) / world.Meta.UnitScale * 10f:0})");
                // Without a plank there has to be a way as well.
                player.TeleportTo(pier);
                await Steps(tree, 10);
                game.UseNearestDoor();
                await Steps(tree, 20);
                Check(ships.Carrier == ship && player.IsGrounded, $"{name}: the key leads aboard");
                game.UseNearestDoor();
                await Steps(tree, 20);
                Check(ships.Carrier == null && player.IsGrounded && player.GlobalPosition.DistanceTo(pier) < 3f, $"{name}: the key leads ashore");
                if (OS.GetEnvironment("CAMP_CHECK_BOATS_WALK") != "") continue;
                player.TeleportTo(pier);
                await Steps(tree, 10);
            }
            SetTime(ship.Def, ship.Leg, Math.Max(stop.Arrive + .5, stop.Go - 3));
            await Steps(tree, 3);
            if (stop.Pier == null) player.TeleportTo(pier + Vector3.Up * 2f);
            Check(game.Board(ship) && ships.Carrier == ship, $"{name}: a click leads aboard");
            await Steps(tree, 40);
            Vector3 deck = ship.Place.AffineInverse() * player.GlobalPosition, from = player.GlobalPosition;
            Check(ships.Carrier == ship && player.IsGrounded, $"{name}: stands on deck at {deck / world.Meta.UnitScale * 10f:0.0}");
            if (capture != null) await Picture(world, capture, $"boat-{zone}-{ship.Def.Name}-deck", ship, null);
            deck = ship.Place.AffineInverse() * player.GlobalPosition;
            float drift = 0f, shake = 0f;
            int air = 0;
            Vector3 drawn = ship.Drawn.AffineInverse() * player.VisualPosition;
            for (ulong end = Engine.GetPhysicsFrames() + 600; Engine.GetPhysicsFrames() < end;)
            {
                await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                drift = MathF.Max(drift, (ship.Place.AffineInverse() * player.GlobalPosition).DistanceTo(deck));
                Vector3 now = ship.Drawn.AffineInverse() * player.VisualPosition;
                shake = MathF.Max(shake, now.DistanceTo(drawn));
                drawn = now;
                if (!player.IsGrounded) air++;
            }
            Check(ships.Carrier == ship && !ship.IsStill && player.GlobalPosition.DistanceTo(from) > ship.Def.Speed * .5f, $"{name}: sails {player.GlobalPosition.DistanceTo(from):0} m away with the player");
            Check(drift < .1f && shake < .05f && air == 0, $"{name}: a player who stands still keeps their place ({drift * 100:0.0} cm off, {shake * 100:0.0} cm between two frames, {air} times in the air)");
            // Walks around and jumps while it sails.
            for (int i = 0; i < 60; i++) { Run(world, ship.Place.Basis.X, i is > 20 and < 24); await Steps(tree, 1); }
            for (int i = 0; i < 60; i++) { Run(world, -ship.Place.Basis.X, i is > 20 and < 24); await Steps(tree, 1); }
            player.SetTestInput(Vector2.Zero);
            await Steps(tree, 40);
            Check(ships.Carrier == ship && player.IsGrounded, $"{name}: running and jumping on deck works under way");
            Check(asked == null, $"{name}: no zone line takes the player off");

            if (!ship.Def.StaysInZone)
            {
                asked = null;
                SetTime(ship.Def, ship.Leg, ship.Leg.End - 8);
                await Steps(tree, 60 * 8 + 90);
                string next = ship.Def.After(ship.Leg).Zone;
                Check(ships.Carrier == ship && asked is { Deck: { } on } && asked.Zone == next && on.Boat == ship.Def.Name, $"{name}: at the end the player goes on to {asked?.Zone}, still aboard");
            }
            var keep = game.AboardNow!;
            player.TeleportTo(pier);
            await Steps(tree, 5);
            Check(ships.Carrier == null && game.AboardNow == null, $"{name}: a teleport leaves the ship");
            SetTime(ship.Def, ship.Leg, 1);
            Check(game.Arrive(new SpellDestination(zone, 0, 0, 0, 0, Deck: keep)) && ships.Carrier == ship, $"{name}: arrives on deck");
            await Steps(tree, 60);
            Check(ships.Carrier == ship && game.AboardNow is { } there && new Vector3(there.X - keep.X, there.Y - keep.Y, there.Z - keep.Z).Length() < .3f, "in the same place as before");
            if (!ship.Def.StaysInZone)
            {
                ships.Carrier = null;
                SetTime(ship.Def, ship.Leg, ship.Leg.End + 5);
                await Steps(tree, 3);
                Check(game.Arrive(new SpellDestination(zone, 0, 0, 0, 0, Deck: keep)) && ships.Carrier == null, $"{name}: whoever comes too late stands on a pier");
                await Steps(tree, 30);
                Check(player.IsGrounded, "on dry land");
            }

            // Overboard, from the side of the ship.
            SetTime(ship.Def, ship.Leg, ship.Leg.Stops[^2].Go + 14);
            await Steps(tree, 3);
            if (ship.IsStill) continue;
            game.StepAboard(keep);
            await Steps(tree, 5);
            // Along the side as well, where a post or the cabin is in the way.
            for (int i = 0; i < 700 && ships.Carrier == ship; i++)
            {
                Vector3 along = ship.Place.Basis.X * (i % 200 < 100 ? 0f : i % 400 < 200 ? 1f : -1f);
                Run(world, ship.Place.Basis.Z + along, i % 40 > 30);
                await Steps(tree, 1);
            }
            player.SetTestInput(Vector2.Zero);
            await Steps(tree, 30);
            Check(ships.Carrier == null && (player.IsSwimming || player.IsGrounded), $"{name}: over the side into the {(player.IsSwimming ? "water" : "land")}, {ship.Away(player.GlobalPosition):0} m behind, aboard {ships.Carrier?.Def.Name ?? "nothing"}");
            // In its way.
            SetTime(ship.Def, ship.Leg, ship.Leg.Stops[^2].Go + 10);
            var ahead = ship.Route.At(ship.Leg.Stops[^2].Go + 14);
            player.TeleportTo(mapper.ToWorld(ahead.X, ahead.Y, ahead.Z) + Vector3.Down * 1.2f);
            await Steps(tree, 10);
            Vector3 swim = player.GlobalPosition;
            bool afloat = player.IsSwimming;
            await Steps(tree, 60 * 9);
            GD.Print($"BOATS note {name}: afloat {afloat} before, {player.IsSwimming} after, aboard {ships.Carrier?.Def.Name}, at {(ship.Place.AffineInverse() * player.GlobalPosition) / world.Meta.UnitScale * 10f:0.0}");
            Check(ships.Carrier == null && player.GlobalPosition.DistanceTo(swim) < 6f, $"{name}: passes a swimmer without taking them along ({player.GlobalPosition.DistanceTo(swim):0.0} m)");
        }
        game.TravelRequested -= Listen;
        GD.Print($"BOATS {zone}: {_failures} failures");
        return _failures;
    }

    private static async Task Picture(WorldSession world, Func<string, double, Task> capture, string name, Ferries.Ship ship, Vector3? stand)
    {
        var camera = new Camera3D { Fov = 65, Far = 3000 };
        world.WorldRoot.AddChild(camera);
        Vector3 side = ship.Place.Basis.Z, bow = ship.Place.Basis.X, middle = ship.Place.Origin + Vector3.Up * 4f;
        float size = ship.Hull.Size.X;
        Vector3 at = stand is { } feet ? feet + (feet - middle).Normalized() * size * .35f + Vector3.Up * (6f + size * .12f) : middle - bow * size * .8f + side * size * .35f + Vector3.Up * size * .35f;
        camera.LookAtFromPosition(at, stand is { } two ? (middle + two) / 2 : middle);
        camera.MakeCurrent();
        await capture(name.Replace(' ', '-').Replace("'", "").ToLowerInvariant(), .3);
        world.CameraRig.Camera.MakeCurrent();
        camera.QueueFree();
    }

    // ------------------------------------------------------------------------------------------------ a whole round

    /// <summary>One leg of a voyage: waits for the ship's next zone and looks whether the player is aboard there.</summary>
    internal static void Skip(Boat boat, BoatLeg leg) => SetTime(boat, leg, leg.End - 4);
    internal static int Failures => _failures;
    internal static void CheckVoyage(bool ok, string text) => Check(ok, text);
}

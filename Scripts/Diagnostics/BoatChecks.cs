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
internal static partial class BoatChecks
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
        SmallRules();
        foreach (int era in new[] { 0, 1, 2 })
        {
            Expansions.Set(era);
            Check(Sailings.All.All(b => Sailings.Sails(b, "freporte") == b.Era <= era), $"with expansion {era} open, {Sailings.All.Count(b => Sailings.Sails(b, "freporte"))} ships sail");
        }
        Expansions.Set(open);
        Check(Sailings.All.Any(b => b.Legs.Any(l => l.Zone == "freporte")) && Sailings.LegAt(Sailings.Find("Stormbreaker")!, 543 + 100).Zone == "freporte", "Stormbreaker lies in Freeport when the timetable says so");

        foreach (var move in new[] { new PlayerMove(7, 1, 2, 3, .5f, 1, 80), new PlayerMove(7, 1, 2, 3, .5f, 1, 80, 3, 4, 5, 6, .25f, Hover: 97) })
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
        if (Sailings.SmallBoats(zone).Length > 0) await SmallBoats(game, world, capture, tree);
        var seen = new HashSet<string>();
        bool company = false;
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
                        bool beside = MathF.Abs(local.X - way) < .15f;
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
                // Paul: from the dock straight onto the top level of the barge.
                bool oasis = stop.Name == "Oasis of Marr";
                if (oasis && ship.Def.Model == "launch" && plank is [var deckEnd, .., var dockEnd])
                {
                    float End(CollisionShape3D plank, float way) => (plank.Transform * new Vector3(0, 0, way * ((BoxShape3D)plank.Shape).Size.Z / 2)).Y;
                    Check(walked && MathF.Abs(End(deckEnd.Solid, -1) - End(dockEnd.Solid, 1)) < .25f, $"{name}: its top level is as high as the dock ({End(deckEnd.Solid, -1) - End(dockEnd.Solid, 1):0.00} m apart) and one walks onto it");
                }
                else if (oasis) Check(false, $"{name}: a gangplank leads to the dock");
                float rim = bridged && plank![0].Solid is { Shape: BoxShape3D { Size: var size } } first ? MathF.Abs((first.Transform * new Vector3(0, 0, -size.Z / 2)).Z) - .3f : 0f;
                // Up to the foot of the plank, or closer to the rail where the cabin leaves less room.
                foreach (float aside in new[] { rim, rim + 1.2f })
                {
                    game.Board(ship);
                    await Steps(tree, 20);
                    for (int i = 0; i < 200 && MathF.Abs((ship.Place.AffineInverse() * player.GlobalPosition).Z) < aside; i++) { Run(world, ship.Place.Basis.Z * -side); await Steps(tree, 1); }
                    walked = await Walk(() => player.IsSwimming || ships.Carrier == null && player.IsGrounded, -side) && !player.IsSwimming;
                    if (walked || !bridged) break;
                }
                GD.Print($"BOATS note {name}: {(walked ? "can" : "CANNOT")} be left on foot ({(ship.Place.AffineInverse() * player.GlobalPosition) / world.Meta.UnitScale * 10f:0})");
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
            int Welcomes() => game.Chat.Texts.Count(t => t.Contains($"You are aboard {ship.Def.Name}."));
            int before = Welcomes();
            Check(game.Board(ship) && ships.Carrier == ship, $"{name}: a click leads aboard");
            await Steps(tree, 40);
            Check(Welcomes() == before + 1, $"{name}: the ship greets once ({Welcomes() - before})");
            Vector3 deck = ship.Place.AffineInverse() * player.GlobalPosition, from = player.GlobalPosition;
            Check(ships.Carrier == ship && player.IsGrounded, $"{name}: stands on deck at {deck / world.Meta.UnitScale * 10f:0.0}");
            if (capture != null) await Picture(world, capture, $"boat-{zone}-{ship.Def.Name}-deck", ship, null);
            deck = ship.Place.AffineInverse() * player.GlobalPosition;
            float drift = 0f, shake = 0f;
            int air = 0;
            Vector3 drawn = ship.Drawn.AffineInverse() * player.VisualPosition;
            var played = new List<string>();
            var rig = ship.Moves == null ? null : NearMobTemplate.FindFirst<Skeleton3D>(ship.Look);
            float jolt = 0f;
            Quaternion[] Pose() => rig == null ? [] : Enumerable.Range(0, rig.GetBoneCount()).Select(b => rig.GetBonePoseRotation(b).Normalized()).ToArray();
            var pose = Pose();
            ulong posed = Engine.GetPhysicsFrames();
            for (ulong end = Engine.GetPhysicsFrames() + 600; Engine.GetPhysicsFrames() < end;)
            {
                await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                drift = MathF.Max(drift, (ship.Place.AffineInverse() * player.GlobalPosition).DistanceTo(deck));
                Vector3 now = ship.Drawn.AffineInverse() * player.VisualPosition;
                shake = MathF.Max(shake, now.DistanceTo(drawn));
                drawn = now;
                if (!player.IsGrounded) air++;
                if (ship.Moves is { } moves && moves.CurrentAnimation is var clip && (played.Count == 0 || played[^1] != clip)) played.Add(clip);
                var posing = Pose();
                float steps = MathF.Max(1, Engine.GetPhysicsFrames() - posed);
                posed = Engine.GetPhysicsFrames();
                for (int b = 0; b < pose.Length; b++) jolt = MathF.Max(jolt, pose[b].AngleTo(posing[b]) / steps);
                pose = posing;
            }
            if (ship.Clips is { } clips && ship.Moves != null)
                Check(played.SequenceEqual([clips.Rests, clips.Between, clips.Under]) && jolt < .1f, $"{name}: sets sail once and then sails on ({string.Join(", ", played)}, {Mathf.RadToDeg(jolt):0.0} degrees in a step at most)");
            Check(ships.Carrier == ship && !ship.IsStill && player.GlobalPosition.DistanceTo(from) > ship.Def.Speed * .5f, $"{name}: sails {player.GlobalPosition.DistanceTo(from):0} m away with the player");
            Check(drift < .1f && shake < .05f && air == 0, $"{name}: a player who stands still keeps their place ({drift * 100:0.0} cm off, {shake * 100:0.0} cm between two frames, {air} times in the air)");
            if (!company) { company = true; await Company(game, world, ship, name, tree); }
            // Walks around and jumps while it sails. The deck of a small launch is short.
            int run = ship.Def.Model == "launchm" ? 14 : 60;
            for (int i = 0; i < run; i++) { Run(world, ship.Place.Basis.X, i is > 4 and < 8); await Steps(tree, 1); }
            for (int i = 0; i < run; i++) { Run(world, -ship.Place.Basis.X, i is > 4 and < 8); await Steps(tree, 1); }
            player.SetTestInput(Vector2.Zero);
            await Steps(tree, 40);
            Check(ships.Carrier == ship && player.IsGrounded, $"{name}: running and jumping on deck works under way");
            Check(asked == null, $"{name}: no zone line takes the player off");
            if (ship.Clips is { } parts && ship.Moves is { } turning && ship.Leg.Stops.FirstOrDefault(s => s.Arrive > 5 && s.Go - s.Arrive > 5) is { } berth)
            {
                SetTime(ship.Def, ship.Leg, berth.Arrive - 1);
                var order = new List<string>();
                for (int i = 0; i < 60 * 5; i++)
                {
                    await Steps(tree, 1);
                    if (order.Count == 0 || order[^1] != turning.CurrentAnimation) order.Add(turning.CurrentAnimation);
                }
                Check(order.SequenceEqual([parts.Under, parts.Between, parts.Rests]), $"{name}: comes to rest once ({string.Join(", ", order)})");
            }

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
            // In a narrow canal they may slide off the bank first.
            for (int i = 0; i < 120 && (i < 10 || !player.IsSwimming); i++) await Steps(tree, 1);
            Vector3 swim = player.GlobalPosition;
            await Steps(tree, 60 * 9);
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

    /// <summary>A pet and test players beside the player under way, and back on the ground without them.</summary>
    private static async Task Company(GameplaySession game, WorldSession world, Ferries.Ship ship, string name, SceneTree tree)
    {
        PetChecks.Pet(game.Combat, "Skeleton223");
        game.ChatInput("/bot hold");
        game.ChatInput("/summongroup medium 20 warrior cleric");
        await Steps(tree, 90);
        var all = game.OwnPets.Concat(game.TestPlayers.Select(t => t.Actor)).ToList();
        Vector3 On(SpawnedNpc npc) => ship.Place.AffineInverse() * new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        var places = all.ToDictionary(a => a, On);
        await Steps(tree, 120);
        float worst = all.Max(a => On(a).DistanceTo(places[a])), away = all.Max(a => On(a).DistanceTo(ship.Place.AffineInverse() * world.Player!.GlobalPosition));
        // The ship is up to one frame ahead of what is drawn.
        Check(game.OwnPets.Any() && all.Count > 3 && worst < .8f && away < 8f, $"{name}: a pet and {all.Count - 1} test players sail along ({worst * 100:0} cm off, at most {away:0.0} m from the player)");
        game.Combat.DismissPet();
        game.ChatInput("/bot clear");
        await Steps(tree, 5);
    }

    // ------------------------------------------------------------------------------------------------ on a server

    /// <summary>Two players on the ship that crosses into its next zone the soonest. The clock is the server's, so nothing can be skipped.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        PlayerMove heard = default;
        var company = new Dictionary<ushort, PlayerMove>();
        friend.Moved += (id, move) => { if (id == app.Online!.Id) heard = move; else company[id] = move; };
        // Time to get there and to board while it still lies at the pier.
        var (boat, leg, stop, _) = (from b in Sailings.All from l in b.Legs from s in l.Stops
                                    where s.Pier != null && !b.StaysInZone && Sailings.Into(b, l, Sailings.Now) < s.Go - 60
                                    let left = l.End - Sailings.Into(b, l, Sailings.Now)
                                    select (b, l, s, left)).MinBy(c => c.left);
        GD.Print($"ONLINE      {boat.Name} in {leg.Zone}");
        await app.TravelAsync(app.World!, leg.Zone, null);
        var game = app.World!.Gameplay!;
        PlayerMove Beside(float along)
        {
            var on = game.MoveNow();
            return on with { DeckX = on.DeckX + along, X = 0, Y = 0, Z = 0 };
        }
        async Task Share(float along, string where)
        {
            double worst = 0, pet = 0;
            friend.Tell(Msg.Pet, w => { w.Write((byte)0); new PetLook("Skeleton", "ske", 0, 12, 70, 5, false, 0).Write(w); });
            float went = 0f;
            Vector3 before = app.World.Player!.GlobalPosition;
            for (int i = 0; i < 40; i++)
            {
                friend.Move(Beside(along));
                Vector3 near = app.World.Player!.GlobalPosition + Vector3.Up * .1f;
                friend.Tell(Msg.PetMoves, w => PetMove.WriteAll(w, (uint)Time.GetTicksMsec(), [new(0, near.X, near.Y, near.Z, 0, false, 0)]), steady: false);
                await wait(.1);
                if (i < 15 || game.OtherPlayers.FirstOrDefault() is not { } other || game.AboardNow is not { } me) continue;
                var ship = game.Ferries!.Carrier!;
                Vector3 there = ship.Drawn.AffineInverse() * new Vector3(other.WorldX, other.WorldY, other.WorldZ);
                worst = Math.Max(worst, there.DistanceTo(new Vector3(me.X + along, me.Y, me.Z)));
                pet = Math.Max(pet, game.OtherPets.FirstOrDefault() is { } beast ? there.DistanceTo(ship.Drawn.AffineInverse() * new Vector3(beast.WorldX, beast.WorldY, beast.WorldZ)) : 99);
            }
            went = before.DistanceTo(app.World.Player!.GlobalPosition);
            check(game.OtherPlayers.Any() && worst < .15, $"the friend stands still on deck beside the player, {where} ({worst * 100:0} cm off at most, the ship moved {went:0} m)");
            check(pet < 4, $"their pet stays beside them on deck, at most {pet:0.0} m away");
            check(heard.Boat > 0 && Sailings.All[heard.Boat - 1] == boat && game.AboardNow is { } deck && MathF.Abs(heard.DeckX - deck.X) < .1f, "and hears that the player is aboard, and where");
        }
        await until(() => game.Ferries!.All.Any(s => s.Def == boat && s.Here), "the ship", 10);
        var ship = game.Ferries!.All.First(s => s.Def == boat && s.Here);
        await until(() => ship.Stop == stop, "the ship at its pier", 400);
        app.World.Player!.TeleportTo(app.World.Landing(new SpellDestination(leg.Zone, stop.Pier![0], stop.Pier[1], stop.Pier[2], 0f))!.Value.At);
        await wait(.5);
        game.UseNearestDoor();
        await wait(.5);
        check(game.Ferries.Carrier == ship, $"the key leads aboard {boat.Name} on a server");
        check(game.Chat.Texts.Count(t => t.Contains($"You are aboard {boat.Name}.")) == 1, "and the ship greets once");
        check(await friend.EnterAsync(character, leg.Zone, look, Beside(1f)) == null, "the friend comes to the same zone");
        await Share(1f, "at the pier");
        game.ChatInput("/bot hold");
        game.ChatInput("/summongroup medium 20 warrior cleric");
        await until(() => ship.Spot.Speed > boat.Speed * .8f, "the ship to sail", 700);
        await Share(1f, "under way");
        check(company.Count == game.TestPlayers.Count() && company.Count > 0 && company.Values.All(m => m.Boat == heard.Boat), $"and that the player's {company.Count} test players are aboard too");
        await until(() => app.World is { } now && now.ZoneCode != leg.Zone && now.Gameplay?.Ferries?.Carrier != null, "the next zone", 700);
        game = app.World!.Gameplay!;
        check(app.World.ZoneCode == boat.After(leg).Zone && game.AboardNow?.Boat == boat.Name, $"the player is still aboard in {app.World.ZoneCode}");
        check(await friend.EnterAsync(character, app.World.ZoneCode, look, Beside(1f)) == null, "the friend follows");
        await Share(1f, "in the next zone");
    }

    // ------------------------------------------------------------------------------------------------ a whole round

    /// <summary>One leg of a voyage: waits for the ship's next zone and looks whether the player is aboard there.</summary>
    internal static void Skip(Boat boat, BoatLeg leg) => SetTime(boat, leg, leg.End - 4);
    internal static int Failures => _failures;
    internal static void CheckVoyage(bool ok, string text) => Check(ok, text);
}

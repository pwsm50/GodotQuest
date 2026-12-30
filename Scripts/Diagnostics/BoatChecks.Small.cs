using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

// The small boats that players steer. Zones that have them check them before their ships. CAMP_CHECK_ONLINE_ONLY=rowing is for two players.
internal static partial class BoatChecks
{
    private static void SmallRules()
    {
        Check(Sailings.SmallBoatZones.Sum(z => Sailings.SmallBoats(z).Length) == 30 && Sailings.SmallBoatZones.All(z => ZoneExits.Knows(z) && ZoneExits.Era(z) == 0), "30 small boats, all in classic zones");
        var book = new RowBook();
        var heard = new List<(byte Boat, ushort But)>();
        book.Changed += (boat, but) => heard.Add((boat, but));
        Check(book.At(3).Home && book.Do(1, RowDeed.Take, new RowedBoat(3, 9, true, 5, 6, 1)) && book.At(3) is { Rower: 1, Home: false, X: 5, Speed: 0 }, "the first to ask gets the boat, where it lies");
        Check(!book.Do(2, RowDeed.Take, new RowedBoat(3, 2, false)) && !book.Do(2, RowDeed.Drive, new RowedBoat(3, 2, false, 99)) && !book.Do(2, RowDeed.LetGo, new RowedBoat(3, 2, false, 99)) && book.At(3) is { Rower: 1, X: 5 }, "nobody else can take, move or free it");
        Check(book.Do(1, RowDeed.Drive, new RowedBoat(3, 7, true, 8, 6, 1, 3)) && book.At(3) is { Rower: 1, Home: false, X: 8, Speed: 3 } && heard[^1] == (3, 1), "the rower moves it, and everyone else hears");
        book.Tick(RowBook.HomeSeconds + 1, _ => false);
        Check(!book.At(3).Home, "a steered boat never goes back");
        Check(book.Do(1, RowDeed.Take, new RowedBoat(4, 1, true, 1, 1, 0)) && book.At(3) is { Rower: 0, X: 8, Speed: 0 } && book.At(4).Rower == 1, "whoever takes another boat lets go of the first");
        book.LetGo(1);
        Check(book.At(4).Rower == 0 && book.Do(2, RowDeed.Take, new RowedBoat(4, 2, false, 70)) && book.At(4) is { Rower: 2, X: 1 }, "a player who is gone leaves the boat to others, where it was");
        book.LetGo(2);
        book.Tick(RowBook.HomeSeconds - 1, _ => false);
        book.Tick(2, boat => boat == 3);
        Check(book.At(4).Home && !book.At(3).Home, "an empty boat goes back after ten minutes, one with somebody in it does not");
        using var stream = new MemoryStream();
        RowBook.Write(new BinaryWriter(stream), true, book.Away.ToArray());
        stream.Position = 0;
        var (all, boats) = RowBook.Read(new BinaryReader(stream));
        Check(all && boats.SequenceEqual(book.Away) && stream.Position == stream.Length, "the message about boats arrives as it was sent");
    }

    private static async Task SmallBoats(GameplaySession game, WorldSession world, Func<string, double, Task>? capture, SceneTree tree)
    {
        var ships = game.Ferries!;
        var player = world.Player!;
        var water = world.Water!;
        string zone = world.ZoneCode;
        await Steps(tree, 20);
        game.Character.SetLevel(50);
        Vector3 Deck(Ferries.Ship s) => s.Place.AffineInverse() * player.GlobalPosition;
        // The floor just dry, the keel wet.
        bool Afloat(Ferries.Ship s) => water.Contains(s.Place.Origin + Vector3.Up * .02f) && !water.Contains(s.Place * new Vector3(0, .204f, 0));
        bool first = true;
        foreach (var ship in ships.Fleet.Where(s => s.Small != null).ToList())
        {
            var small = ship.Small!;
            string name = $"{zone}: small boat {small.Number + 1}";
            Check(small.Home is { } home && Afloat(ship) && home.Origin.DistanceTo(small.Berth.Origin) < 12f, $"{name} floats {ship.Place.Origin.DistanceTo(small.Berth.Origin):0.0} m from its place in the database");
            Check(ship.Hull.End.X > -ship.Hull.Position.X, $"{name}: the long, high end is the bow ({ship.Hull.End.X:0.0} m ahead, {-ship.Hull.Position.X:0.0} m behind)");
            float roams = ships.Roams(ship, 60f);
            Check(roams >= 60f, $"{name} can get {roams:0} m away");
            game.Character.RestoreAll();
            player.ClearTestInput();
            player.TeleportTo(ship.Place * new Vector3(0, .2f, 3f));
            await Steps(tree, 15);
            Check(ships.Carrier != ship, $"{name}: beside it the player is not in it");
            if (capture != null && first) await Picture(world, capture, $"small-{zone}", ship, null);
            game.Board(ship);
            await Steps(tree, 20);
            Check(ship.Look.GetNodeOrNull("Lid") != null, $"{name}: a sheet keeps the sea out of the picture of its floor");
            if (capture != null && first)
                foreach (var (from, view) in new[] { (new Vector3(-3.5f, 4.5f, 0), "above"), (new Vector3(-9f, 1.6f, 4f), "beside") })
                {
                    var camera = new Camera3D { Fov = 60, Far = 600 };
                    world.WorldRoot.AddChild(camera);
                    camera.LookAtFromPosition(ship.Drawn * from, ship.Drawn * new Vector3(.3f, .2f, 0));
                    camera.MakeCurrent();
                    await capture($"small-{zone}-{view}", .3);
                    world.CameraRig.Camera.MakeCurrent();
                    camera.QueueFree();
                }
            Check(ships.Carrier == ship && player.IsGrounded && !player.IsSwimming && game.Steers == null, $"{name}: the player stands in it, dry, at {Deck(ship)}");
            game.UseNearestDoor();
            await Steps(tree, 3);
            Check(game.Steers == ship, $"{name}: the key gives control of it");
            Vector3 start = ship.Place.Origin, seat = Deck(ship);
            float yaw = ship.Yaw, off = 0, quickest = 0;
            bool wet = true;
            async Task Drive(Vector2 helm, int steps, bool untilStill = false)
            {
                player.SetTestInput(helm);
                for (int i = 0; i < steps; i += 5)
                {
                    await Steps(tree, 5);
                    off = MathF.Max(off, Deck(ship).DistanceTo(seat));
                    quickest = MathF.Max(quickest, MathF.Abs(small.Speed));
                    wet &= Afloat(ship);
                    if (untilStill && i > 60 && small.Speed == 0f) break;
                }
            }
            await Drive(new(1, 0), 60);
            float turned = Mathf.AngleDifference(ship.Yaw, yaw);
            await Drive(new(0, 1), 150);
            float ahead = (ship.Place.Origin - start).Dot(ship.Place.Basis.X), gone = (ship.Place.Origin - start).Length();
            if (gone < 2f) { await Drive(new(0, -1), 150); gone = (ship.Place.Origin - start).Length(); }
            Check(gone > 1f && ahead > -8f && quickest < 3.6f * 1.55f, $"{name}: it turns {Mathf.RadToDeg(turned):0} degrees to the right and goes {gone:0.0} m at up to {quickest:0.00} m/s");
            if (first)
            {
                if (capture != null) await capture($"small-{zone}-steering", .2);
                game.Character.AddEffect(new ActiveEffect { Id = "wolf", Name = "Wolf", RunSpeedPct = 55f, DurationSeconds = 600f });
                await Drive(new(0, 1), 60 * 25, untilStill: true);
                // Out of a corner, as anyone would do it.
                int tries = 0;
                for (; tries < 12 && ship.Place.Origin.DistanceTo(start) < 15f; tries++)
                {
                    await Drive(new(0, -1), 100);
                    await Drive(new(1, 0), 70);
                    await Drive(new(0, 1), 60 * 8, untilStill: true);
                }
                Check(tries < 12, $"{name}: it gets clear of the shore after {tries} turns");
                Check(wet, $"{name}: after {ship.Place.Origin.DistanceTo(start):0} m it is still on the water, at {quickest:0.00} m/s with a spell of speed{(small.Speed == 0 ? ", stopped by the shore" : "")}");
                if (capture != null) await capture($"small-{zone}-far", .2);
            }
            Check(wet && off < .1f && ships.Carrier == ship, $"{name}: the player keeps their place in it ({off * 100:0} cm off)");
            player.SetTestInput(Vector2.Zero);
            game.UseNearestDoor();
            await Steps(tree, 5);
            Vector3 left = ship.Place.Origin;
            Check(game.Steers == null && player.Bow == null && small.Rower == 0 && !small.Told.Home && new Vector2(small.Told.X, small.Told.Z).DistanceTo(new(left.X, left.Z)) < .01f, $"{name}: the key also lets go, and it stays there");
            // Over the side.
            world.CameraRig.AddYaw(MathF.Atan2(ship.Place.Basis.Z.X, ship.Place.Basis.Z.Z) - MathF.PI - world.CameraRig.Yaw);
            player.SetTestInput(new(0, 1), jumpHeld: true);
            await Steps(tree, 60);
            player.ClearTestInput();
            Check(ships.Carrier == null && !player.IsAboard, $"{name}: and the player can jump out");
            Check(ship.Place.Origin == left, $"{name}: without moving it");
            first = false;
        }
    }

    // ------------------------------------------------------------------------------------------------ on a server

    internal static async Task OnlineSmall(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        const string zone = "desertofro";
        var heard = new Dictionary<byte, RowedBoat>();
        friend.Shared += (kind, r) => { if (kind == Msg.Rowed) foreach (var b in RowBook.Read(r).Boats) heard[b.Boat] = b; };
        await app.TravelAsync(app.World!, zone, null);
        var world = app.World!;
        var game = world.Gameplay!;
        var player = world.Player!;
        await until(() => game.IsShared && game.HasCreatures, "the zone from the server", 120);
        await until(() => game.Ferries!.Small(1)?.Small?.Home != null, "the boats", 10);
        var ship = game.Ferries!.Small(1)!;
        ushort me = app.Online!.Id;
        PlayerMove Near() => game.MoveNow() with { Boat = 0, X = ship.Place.Origin.X + 4 };
        check(await friend.EnterAsync(character, zone, look, Near()) == null, "the friend comes to the same zone");
        await wait(1);
        player.TeleportTo(ship.Place * new Vector3(0, .2f, 3f));
        await wait(.3);
        game.Board(ship);
        await wait(.4);
        game.UseNearestDoor();
        await until(() => game.Steers == ship, "control of the boat", 5);
        await until(() => heard.TryGetValue(1, out var b) && b.Rower == me, "word at the friend's", 5);
        var from = ship.Place.Origin;
        player.SetTestInput(new(0, 1));
        await wait(2);
        player.SetTestInput(Vector2.Zero);
        await wait(2);
        check(ship.Place.Origin.DistanceTo(from) > 3f && new Vector2(heard[1].X, heard[1].Z).DistanceTo(new(ship.Place.Origin.X, ship.Place.Origin.Z)) < .05f && heard[1].Speed == 0, $"the friend's game has the boat where the player took it, {ship.Place.Origin.DistanceTo(from):0.0} m away");
        void Deed(RowDeed what, RowedBoat boat) => friend.Tell(Msg.Row, w => RowBook.WriteDeed(w, what, boat));
        Deed(RowDeed.Take, heard[1]);
        Deed(RowDeed.Drive, heard[1] with { X = 0 });
        await wait(.5);
        check(game.Steers == ship && heard[1].Rower == me && ship.Place.Origin.DistanceTo(from) > 3f, "the friend cannot take it while the player steers");
        game.UseNearestDoor();
        await until(() => heard[1].Rower == 0, "the boat to be free", 5);
        Deed(RowDeed.Take, heard[1]);
        await until(() => heard[1].Rower != 0, "the friend to have it", 5);
        await wait(.3);
        game.UseNearestDoor();
        await wait(.5);
        check(game.Steers == null && ship.Small!.Rower == heard[1].Rower, "now the player cannot take it from the friend");
        // The friend rows with the player as a passenger.
        var boat = heard[1];
        Vector3 seat = ship.Place.AffineInverse() * player.GlobalPosition, was = ship.Place.Origin;
        float off = 0, most = 0;
        for (int i = 0; i < 20; i++)
        {
            float step = 3.4f * .1f;
            boat = boat with { X = boat.X - MathF.Cos(boat.Yaw) * step, Z = boat.Z + MathF.Sin(boat.Yaw) * step, Speed = -3.4f };
            Deed(RowDeed.Drive, boat);
            var before = ship.Place.Origin;
            await wait(.1);
            off = MathF.Max(off, (ship.Place.AffineInverse() * player.GlobalPosition).DistanceTo(seat));
            most = MathF.Max(most, ship.Place.Origin.DistanceTo(before));
        }
        Deed(RowDeed.Drive, boat with { Speed = 0 });
        await wait(1);
        check(game.Ferries.Carrier == ship && off < .1f && ship.Place.Origin.DistanceTo(was) > 5f, $"the friend rows the player {ship.Place.Origin.DistanceTo(was):0.0} m, who stays in place ({off * 100:0} cm off)");
        check(most < 1f && new Vector2(boat.X, boat.Z).DistanceTo(new(ship.Place.Origin.X, ship.Place.Origin.Z)) < .05f, $"smoothly, at most {most * 100:0} cm at once, and ends where the friend has it");
        friend.Tell(Msg.Leave, _ => { });
        await until(() => ship.Small!.Rower == 0, "the boat to be free after the friend has left", 5);
        game.UseNearestDoor();
        await until(() => game.Steers == ship, "control of the boat again", 5);
        // Whoever comes later finds it where it is.
        heard.Clear();
        check(await friend.EnterAsync(character, zone, look, Near()) == null, "the friend comes back");
        await until(() => heard.TryGetValue(1, out var b) && b.Rower == me && !b.Home, "word of the boat on arrival", 5);
        check(MathF.Abs(heard[1].X - ship.Place.Origin.X) < .05f, "and hears at once where the boat is and who steers it");
        // The way out of the zone and back.
        await app.TravelAsync(world, zone, null);
        await until(() => heard[1].Rower == 0, "the boat to be free after the player has left", 20);
        game = app.World!.Gameplay!;
        await until(() => game.HasCreatures && game.Ferries?.Small(1)?.Small is { Home: not null, Told.Home: false }, "the boats on arrival", 60);
        await wait(1);
        var again = game.Ferries!.Small(1)!;
        check(new Vector2(heard[1].X, heard[1].Z).DistanceTo(new(again.Place.Origin.X, again.Place.Origin.Z)) < .05f, "and the player finds it where they left it");
    }
}

using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// A lift of Kelethin catches a player of a server while another watches and the server looks for cheats. CAMP_CHECK_ONLINE_ONLY=lifts runs only this, and
/// needs the doors of Greater Faydark.
/// </summary>
internal static class OnlineLiftChecks
{
    internal static async Task Run(CampCheckApp app, OnlineClient friend, Func<Vector3, PlayerMove> now, string files, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        var world = app.World!;
        var (game, player) = (world.Gameplay!, world.Player!);
        if (game.Doors is not { } doors || doors.Find(69) is not { } lift) { check(false, "the lift part needs the doors of gfaydark"); return; }
        await until(() => game.HasCreatures, "the server's zone", 60);
        game.Character.DebugUnkillable = true;
        string[] Reports()
        {
            string folder = Path.Combine(files, "reports");
            return Directory.Exists(folder) ? Directory.GetFiles(folder, "case.json", SearchOption.AllDirectories) : [];
        }
        string Told() => string.Concat(Reports().Select(f => "; " + File.ReadAllText(f)[..300]));
        PlayerMove? heard = null;
        var freed = new List<Vector3>();
        void Hear(ushort _, PlayerMove at) => heard = at;
        void Count(Vector3 at, string why) { if (why == "FreePlayer") freed.Add(at); }
        friend.Moved += Hear;
        player.Jumped += Count;
        Vector3 Heard() => heard is { } at ? new Vector3(at.X, at.Y, at.Z) : default;
        async Task Place(Vector3 at) { player.TeleportTo(at); await wait(.1); }

        // Below the arm, on the ground. The friend is a few steps away and keeps talking to the server.
        var under = new Vector3(-43.47f, 0f, 109.23f);
        under.Y = world.ClosestFloor(under.X, under.Z, -1.2f, 3f, float.NaN) + .05f;
        var aside = under + new Vector3(12f, 0f, 0f);
        aside.Y = world.ClosestFloor(aside.X, aside.Z, under.Y, 6f, under.Y) + .05f;
        friend.Jump(aside, "check");
        for (int i = 0; i < 5; i++) { friend.Move(now(aside)); await wait(.1); }
        await Place(under);
        await wait(2);
        check(Heard().DistanceTo(player.GlobalPosition) < .3f, "the friend sees the player below the lift");

        async Task Ride(string what, Action? begin)
        {
            int before = freed.Count;
            begin?.Invoke();
            await until(() => lift.IsMoving, "the lift to set off", 30);
            await until(() => !lift.IsMoving, "the lift to arrive", 40);
            await wait(2);
            check(freed.Count > before && !doors.Holds(lift), $"{what}: the player is put at {player.GlobalPosition}");
            check(Heard().DistanceTo(player.GlobalPosition) < .3f, $"the friend sees them there, at {Heard()}");
        }
        await Ride("the lift comes down around them", () => friend.Tell(Msg.UseDoor, w => { w.Write(lift.Def.Id); w.Write(false); }));

        // As after logging in at a place that a lift has taken.
        int count = freed.Count;
        await Place(under);
        await wait(2);
        check(freed.Count == count + 1 && !doors.Holds(lift) && Heard().DistanceTo(player.GlobalPosition) < .3f, $"in a lift that stands still they are freed too, to {player.GlobalPosition}, and seen at {Heard()}");
        await Ride("the lift goes up by itself and presses them against the city", null);
        check(player.GlobalPosition.Y > 20f, "they stand on the platforms of the city");

        // The same the other way round: the friend's game frees its player, and this one shows it.
        var deck = player.GlobalPosition;
        var arm = deck + Vector3.Down * 4f;
        friend.Jump(arm, "check");
        for (int i = 0; i < 10; i++) { friend.Move(now(arm)); await wait(.1); }
        friend.Jump(deck, "FreePlayer");
        for (int i = 0; i < 10; i++) { friend.Move(now(deck)); await wait(.1); }
        var other = game.OtherPlayers.Single();
        check(new Vector3(other.WorldX, other.WorldY, other.WorldZ).DistanceTo(deck) < .1f, "a friend who is freed is shown at the new place");

        // Whoever says nothing for long may have come far, so the friend keeps telling where they are.
        for (int i = 0; i < 50; i++) { friend.Move(now(deck)); await wait(.2); }
        check(Reports().Length == 0, "the server suspects nobody" + Told());
        // It did look: the same without a word from the game, and farther.
        friend.Move(now(deck + new Vector3(80f, 0f, 0f)));
        await wait(10);
        check(Reports().Length == 1, "but it does notice a jump that no game announces");
        friend.Moved -= Hear;
        player.Jumped -= Count;
    }
}

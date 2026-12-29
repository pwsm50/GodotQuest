using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Many players on one server: CAMP_CHECK_ONLINE_ONLY=crowd with --zone gfaydark, and CAMP_CHECK_CROWD for how many. One is a real game, the
/// others are only connections that stand and walk. It needs gfaydark, soldungb and permafrost.
/// </summary>
internal static class CrowdChecks
{
    private static readonly string[] Zones = ["gfaydark", "soldungb", "permafrost"];
    private static int Count => int.TryParse(OS.GetEnvironment("CAMP_CHECK_CROWD"), out int n) ? n : 300;

    /// <summary>The accounts are there before the server starts, because it lets only so many be made in a day.</summary>
    internal static void Prepare(string files, string password)
    {
        var store = new ServerStore(files);
        var made = new Account[Count];
        Parallel.For(0, Count, i => made[i] = ServerStore.Make($"crowd{i}", password));
        foreach (var account in made) store.Add(account);
    }

    internal static async Task RunAsync(CampCheckApp app, LoginForm form, Action<string> tell, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        var all = new List<(OnlineClient Net, string Zone)>();
        string Letters(int i) => $"{(char)('a' + i / 676)}{(char)('a' + i / 26 % 26)}{(char)('a' + i % 26)}";
        PlayerMove At(float x) => new((uint)Time.GetTicksMsec(), x, 0, 0, 0, (byte)AvatarAnimState.Idle, 80);
        double began = Time.GetTicksMsec();
        for (int from = 0; from < Count; from += 3)
        {
            var some = await Task.WhenAll(Enumerable.Range(from, Math.Min(3, Count - from)).Select(async i =>
            {
                var net = await OnlineClient.LogInAsync(app, form with { Account = $"crowd{i}", Create = false });
                string zone = Zones[i % Zones.Length];
                string? no = await net.EnterAsync(Guid.NewGuid().ToString("N"), zone, new PlayerLook("Crowd" + Letters(i), (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 50), At(i % 40));
                if (no != null) check(false, $"player {i} does not get in: {no}");
                return (net, zone);
            }));
            all.AddRange(some);
        }
        check(all.Count == Count, $"{Count} players get in, after {(Time.GetTicksMsec() - began) / 1000:0} s");

        // Everybody walks for a while.
        for (int step = 0; step < 100; step++)
        {
            for (int i = 0; i < all.Count; i++) all[i].Net.Move(At(i % 40 + step % 10));
            await wait(.1);
        }
        check(all.All(p => p.Net.Connected) && app.Online!.Connected, "all are still connected after they walked for ten seconds");
        tell("load");
        int listed = 0;
        all[0].Net.Listed += who => listed = who.Count;
        all[0].Net.Who();
        await until(() => listed > 0, "the list of players", 20);
        check(listed >= Count, $"/who names all of them ({listed})");
        int players = await OnlineClient.AskAsync(app, KnownServer.Read().First(s => s.Port == form.Port));
        check(players >= Count, $"the list of servers counts them ({players})");
        await wait(1);
        foreach (var (net, _) in all) net.Close();
    }
}

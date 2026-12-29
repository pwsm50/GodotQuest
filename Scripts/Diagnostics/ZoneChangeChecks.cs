using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The loading screen from the first frame on, a zone that has never been visited, and the way back when a zone stays closed.
/// CAMP_CHECK_ZONELINES_ONLY=first in a private world, CAMP_CHECK_ONLINE_ONLY=zoning on a server. Both need --cache, and make butcher anew in it.
/// </summary>
internal static class ZoneChangeChecks
{
    private const string Here = "gfaydark", There = "butcher";

    private static bool _wasOld;

    /// <summary>The next visit is the first one again. Only in a cache made for checks.</summary>
    private static void Unvisit(CampCheckApp app)
    {
        if (!OS.GetCmdlineUserArgs().Contains("--cache")) throw new InvalidOperationException("Give this check a cache of its own with --cache.");
        string meta = CacheLayout.ZoneMetaPath(app.CacheForTest, There);
        // First a zone from before the rounded ground, then one that was never prepared.
        if (!_wasOld && File.Exists(meta) && CacheLayout.IsCacheCurrent(app.CacheForTest, There))
        {
            _wasOld = true;
            File.WriteAllText(meta, System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(meta), "(\"groundVersion\"\\s*:\\s*)\\d+", "${1}0"));
            GD.Print($"ZONING {There} has the old ground now, prepared: {CacheLayout.IsCacheCurrent(app.CacheForTest, There)}");
            return;
        }
        File.Delete(meta);
    }

    private static bool Settled(CampCheckApp app, string zone) => app.World is { Gameplay: not null } w && w.ZoneCode == zone && app.LoadingForTest == null && !app.Passing && !app.Entering && !app.ChangingForTest;

    private static bool Read(CampCheckApp app, string text) => app.World!.Gameplay!.Chat.Texts.Any(t => t.Contains(text));

    internal static async Task<bool> RunAsync(CampCheckApp app)
    {
        int failures = 0;
        void Check(bool ok, string what)
        {
            GD.Print($"ZONING {(ok ? "ok  " : "FAIL")} {what}");
            if (!ok) failures++;
        }
        async Task Frame() => await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> done, string what, double seconds)
        {
            for (ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000); !done(); await Frame())
                if (Time.GetTicksMsec() > end) throw new TimeoutException(what);
        }
        await Common(app, Check, Until, Frame);

        // A spell to a zone nobody has visited leaves at once too.
        Unvisit(app);
        CampCheckApp.SlowForTest = 1;
        app.TakePortForTest(new Port(There, null, 0f));
        await Until(() => app.LoadingForTest != null, "the loading screen of the teleport", 1);
        Check(app.LoadingForTest!.Status.StartsWith("Preparing"), "a teleport to an unvisited zone prepares it on the loading screen");
        await Until(() => Settled(app, There), "the arrival by teleport", 60);
        Check(app.Hole == null && !app.HasDestination, "nothing of the wormhole is left");
        // And one that is ready still goes through the wormhole.
        app.TakePortForTest(new Port(Here, null, 0f));
        await Until(() => app.Passing, "the wormhole", 5);
        await Until(() => Settled(app, Here), "the arrival through the wormhole", 60);
        Check(true, "a zone that is ready is still reached through the wormhole");
        GD.Print($"ZONING {failures} failures");
        return failures == 0;
    }

    /// <summary>Works the same in a private world and on a server. Begins and ends in Greater Faydark.</summary>
    private static async Task Common(CampCheckApp app, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<Task> Frame, Func<Task>? away = null, Func<Task>? back = null)
    {
        var place = ZoneExits.Of(Here)[3].From(0, 0, 0, 300);
        var world = app.World;
        var player = world.Player!;
        Unvisit(app);
        CampCheckApp.SlowForTest = 3;
        var stood = player.GlobalPosition;
        player.TeleportTo(stood + Vector3.Up * 6);
        var hung = player.GlobalPosition;
        world.Gameplay.Travel(place, onFoot: true);
        Check(app.LoadingForTest is { } first && first.Status.StartsWith("Preparing") && first.IsInsideTree(), "the loading screen is there in the same moment, and says that the zone is being prepared: " + app.LoadingForTest?.Status);
        await app.ToSignal(app.GetTree(), SceneTree.SignalName.PhysicsFrame);
        Check(!GodotObject.IsInstanceValid(player) || player.GlobalPosition.DistanceTo(hung) < .01f, "the player no longer falls in the old zone");
        await Until(() => app.World == null, "the old zone to go", 5);
        if (away != null) await away();
        double last = 0, before = 0;
        bool fell = false;
        while (!Settled(app, There))
        {
            if (app.LoadingForTest is { } screen)
            {
                fell |= screen.Filled < last - 1e-6;
                last = screen.Filled;
                if (screen.Status.StartsWith("Preparing")) before = last;
            }
            await Frame();
        }
        Check(!fell && before is > .05 and < .6 && last > .9, $"one bar for both parts, which never goes back ({before:0.00}, then {last:0.00})");
        Check(CacheLayout.IsCacheCurrent(app.CacheForTest, There), "the zone is prepared now");
        CampCheckApp.SlowForTest = 0;
        Check(app.World!.Gameplay!.Character.IsAlive, "the player arrives alive");
        if (back != null) await back();
        await app.TravelAsync(app.World, Here, null);
        Check(Settled(app, Here), "and comes back");

        // Preparing fails.
        await Until(() => app.World!.Player!.IsGrounded, "firm ground", 10);
        for (int i = 0; i < 90; i++) await Frame();
        var firm = app.World!.Player!.LastSafePosition;
        Unvisit(app);
        (CampCheckApp.UnpreparedForTest, CampCheckApp.SlowForTest) = (There, 1);
        app.World.Player.TeleportTo(firm);
        app.World.Gameplay!.Travel(place, onFoot: true);
        await Until(() => Settled(app, Here) && app.World!.Player != null, "the way back", 60);
        (CampCheckApp.UnpreparedForTest, CampCheckApp.SlowForTest) = (null, 0);
        Check(app.World!.Player!.GlobalPosition.DistanceTo(firm) < 1.5f && Read(app, "could not be prepared"), $"when that fails they are back where they stood, {app.World.Player.GlobalPosition.DistanceTo(firm):0.0} m off, and read why");
        if (back != null) await back();

        // A zone that is not in the files.
        var same = app.World;
        await app.TravelAsync(app.World, "nosuchzone", null);
        Check(app.World == same && Settled(app, Here) && Read(app, "is not in the local EverQuest files"), "a zone without files is not entered at all");
        for (int i = 0; i < 5; i++) await Frame();
        await Until(() => app.World.Player!.IsPhysicsProcessing(), "control", 1);
        // Two at once are one.
        Unvisit(app);
        var going = app.TravelAsync(app.World, There, null);
        await app.TravelAsync(same, Here, null);
        await going;
        Check(Settled(app, There), "a second way during the first is ignored");
        await app.TravelAsync(app.World!, Here, null);
        Check(Settled(app, Here), "and back again");
    }

    /// <summary>With a second player who watches, and is in the first one's group.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, Func<string> seen, Func<List<string>> said, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        async Task Frame() => await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
        int Said(string text) { var all = said(); lock (all) return all.Count(l => l.Contains(text)); }
        const int members = 2;
        var mine = app.World!.Gameplay!;
        mine.ChatInput("/invite " + mine.OtherPlayers.Single().Name);
        await app.ToSignal(app.GetTree().CreateTimer(.5), SceneTreeTimer.SignalName.Timeout);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => mine.Parties.Own?.Members.Count == members, "the group", 10);
        await Until(() => seen() == "Firsty", "the friend to see the player", 10);
        await Common(app, Check, Until, Frame, async () =>
        {
            await Until(() => seen() == "", "the player to vanish while the zone is prepared", 1.5);
            Check(app.LoadingForTest?.Status.StartsWith("Preparing") == true, "the others no longer see the player while the zone is still being prepared");
        }, async () =>
        {
            await Until(() => app.World!.Gameplay!.Parties.Own?.Members.Count == members, "the group again", 10);
            if (app.World!.ZoneCode == Here) await Until(() => seen() == "Firsty", "the friend to see the player again", 10);
            Check(true, $"the group holds in {app.World.ZoneCode}");
        });
        Check(Said("Firsty enters the world") == 1 && Said("Firsty has left") == 0, "the server never took them for offline");

        // The server says no.
        await Until(() => seen() == "Firsty" && app.World!.Player!.IsGrounded, "the player at home", 10);
        for (int i = 0; i < 90; i++) await Frame();
        var firm = app.World!.Player!.LastSafePosition;
        int hp = app.World.Gameplay!.Character.Hp;
        await app.TravelAsync(app.World, ZoneCopy.Make(RaidGates.All.First(g => g.Zone == "soldungb")), null);
        Check(Settled(app, Here) && app.Online is { Connected: true } && app.World!.Player!.GlobalPosition.DistanceTo(firm) < 1.5f && Read(app, RaidCopies.Gone), $"whom the server does not let in is back where they stood, in {app.World?.Place}");
        await Until(() => seen() == "Firsty", "the friend to see them once more", 10);
        await Until(() => app.World!.Gameplay!.HasCreatures, "the server's creatures", 20);
        Check(app.World!.Gameplay!.Character.Hp >= hp, "with the server's creatures around them");
    }
}

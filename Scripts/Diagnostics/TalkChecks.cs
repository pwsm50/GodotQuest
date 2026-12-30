using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The chat goes along into every zone and is empty after logging out: CAMP_CHECK_SELECT_ONLY=chat alone, CAMP_CHECK_ONLINE_ONLY=chat on a server. The character is in the world already.</summary>
internal static class TalkChecks
{
    internal static async Task Run(CampCheckApp app, Action<bool, string> check, Func<Func<bool>, string, Task> until, Func<double, Task> wait, Action enter)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        ChatUI Chat() => Game().Chat;
        void Say(string line, UI.ChatKind kind = UI.ChatKind.General) => Chat().Write(kind, line, DateTimeOffset.Now);
        async Task In(string zone)
        {
            await until(() => app.World is { Gameplay: not null } w && w.ZoneCode == zone && !app.Passing && !app.Entering && w.Gameplay.Character.IsAlive, "the way to " + zone);
            await wait(.6);
        }
        string home = app.World!.ZoneCode, cache = app.World.CacheRoot;
        string away = new[] { "butcher", "gfaydark", "commonlands" }.First(z => z != home && CacheLayout.IsCacheCurrent(cache, z));
        var item = ItemDatabase.All.GroupBy(i => i.Name).First(g => g.Count() == 1).Single();

        // A window that the player has scrolled up, one that follows, and a line they are typing.
        Say("said before the clearing");
        Game().ChatInput("/clear");
        for (int i = 0; i < 60; i++) Say($"line number {(char)('a' + i / 26)}{(char)('a' + i % 26)}");
        Say($"look at [{item.Name}]");
        Game().ChatInput("/newchat Combat");
        int combat = Chat().WindowCount - 1;
        for (int i = 0; i < 40; i++) Say($"a blow {(char)('a' + i / 26)}{(char)('a' + i % 26)}", UI.ChatKind.Combat);
        Chat().SetColor("General", new Color("12ab34"));
        Chat().ApplyColors();
        Chat().TypedForTest(0, "half a sentence");
        await wait(.4);
        Chat().ScrollForTest(0, "line number az");
        await wait(.2);
        string top = Chat().UpperForTest(0);
        check(top.Contains("line number az") && Chat().UpperForTest(combat) == "", $"one window is scrolled up ({top}), the other is not");

        void Same(string how, params string[] more)
        {
            string first = Chat().FeedForTest(0), second = Chat().FeedForTest(combat);
            check(Chat().Texts.Contains("line number aa") && first.Contains("line number aa") && first.Contains("line number ch") && first.Contains($"[{item.Name}]") && second.Contains("a blow aa") && second.Contains("a blow bn") && more.All(m => first.Contains(m)), $"{how}: all lines are there");
            check(!first.Contains("before the clearing") && !first.Contains("a blow"), $"{how}: what was cleared or moved stays away");
            check(Chat().LineColorForTest(0, "line number aa") == new Color("12ab34"), $"{how}: the colors are the same");
            check(Chat().UpperForTest(0) == top && Chat().UpperForTest(combat) == "", $"{how}: scrolled up as before ({Chat().UpperForTest(0)}), and the other at its end {Chat().UpperForTest(combat)}");
            check(Chat().TypedForTest(0) == "half a sentence", $"{how}: the line being typed");
            check(Chat().Texts.Count(t => t == "line number aa") == 1, $"{how}: nothing is there twice");
        }

        await app.TravelAsync(app.World!, away, null);
        await In(away);
        Same("a zone line", $"entered {app.World!.Meta.ZoneName}");
        Say("said in the second zone");
        CampCheckApp.WormholeInChecks = true;
        app.TakePortForTest(new Port(home, null, 0f));
        await In(home);
        Same("a teleport", "said in the second zone", $"entered {app.World!.Meta.ZoneName}");

        var was = app.World;
        Game().Character.TakeDamage(10_000_000);
        await until(() => !Game().Character.IsAlive || app.World != was, "death");
        await until(() => app.World is { Gameplay.Character.IsAlive: true } && !app.Passing && !app.Entering, "life after it");
        await wait(.6);
        Same("death", "said in the second zone");

        Game().Escape.CampToRoster();
        await until(() => app.SelectReady && app.World == null, "character select");
        enter();
        await until(() => app.World?.Gameplay != null && !app.Entering, "the game again");
        await wait(.4);
        check(!Chat().Texts.Any(t => t.Contains("line number") || t.Contains("said in")) && Chat().TypedForTest(0) == "" && Chat().WindowCount == combat + 1, "logging out empties the chat and keeps its windows");
    }
}

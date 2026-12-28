using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Game.Social;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Chat channels, links to items, the sound of a tell and hidden corpses: with CAMP_CHECK_CONTROLS_ONLY=1 alone, CAMP_CHECK_ONLINE_ONLY=chat with somebody else.</summary>
internal static class ChannelChecks
{
    /// <summary>What a boss shouts and why Debug Mode is refused stand in the chat once.</summary>
    private static void Once(GameplaySession game, Action<bool, string> check)
    {
        int Times(string text) => game.Chat.Texts.Count(t => t.Contains(text));
        game.ShowRaidShout(new Game.Combat.CombatMob { Name = "Shouter" }, "only once");
        var (rule, debug) = (game.Escape.WhyNoDebug, game.Escape.DebugEnabled);
        game.Escape.WhyNoDebug = () => "Refused by the check.";
        game.Escape.SetDebugEnabled(true);
        game.Escape.WhyNoDebug = rule;
        game.Escape.SetDebugEnabled(debug);
        check(Times("only once") == 1 && Times("Refused by the check.") == 1, $"a boss shout is written {Times("only once")} time, a refused Debug Mode {Times("Refused by the check.")} time");
    }

    internal static async Task Alone(GameplaySession game, WorldSession world, Action<bool, string> Check, Func<double, Task> Wait, Func<string, Task> Picture)
    {
        bool Said(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        Once(game, Check);
        game.ChatInput("/join friends");
        game.ChatInput("/1 hello");
        Check(Said("Channels need a server"), "channels say that they need a server");

        // Links.
        var all = ItemDatabase.All;
        var plain = all.GroupBy(i => i.Name).First(g => g.Count() == 1).Single();
        Check(ItemLinks.Pieces($"look [{plain.Name}] and [no such thing at all]").ToList() is [("look ", null), var link, (" and [no such thing at all]", null)] && link == ($"[{plain.Name}]", plain.Id), "a name in brackets is a link when the item exists");
        if (all.GroupBy(i => i.Name).FirstOrDefault(g => g.Count() > 1)?.Last() is { } twin)
            Check(ItemLinks.Pieces(ItemLinks.To(twin)).Single() is var (text, id) && id == twin.Id && text == $"[{twin.Name}]", $"items that share the name {twin.Name} keep apart");
        var broken = all.Where(i => ItemLinks.Pieces(ItemLinks.To(i)).ToList() is not [{ } one] || one.Id != i.Id).ToList();
        Check(broken.Count == 0, $"each of {all.Count} items can be linked {string.Join(", ", broken.Take(8).Select(ItemLinks.To))}");
        Check(ItemLinks.Plain($"[x #{plain.Id}]") == $"[{plain.Name}]", "a link shows the item's own name, whatever was written");

        var me = game.Character;
        me.Inventory.Root.Slots[0] = new InventoryItem { Id = plain.Id };
        game.Sheet.Toggle();
        await Wait(.3);
        var cell = game.Sheet.CellForTest(0);
        cell.EmitSignal(Control.SignalName.MouseEntered);
        game.Chat.DraftForTest = "";
        var click = new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, AltPressed = true };
        cell.EmitSignal(Control.SignalName.GuiInput, click);
        await Wait(.1);
        Check(game.Chat.DraftForTest.Trim() == ItemLinks.To(plain) && !game.Sheet.IsCarrying, $"Alt-click on an item writes its link ({game.Chat.DraftForTest})");
        game.ChatInput(game.Chat.DraftForTest);
        game.Chat.DraftForTest = "";
        game.GetViewport().GuiReleaseFocus();
        cell.EmitSignal(Control.SignalName.MouseExited);
        me.Inventory.Root.Slots[0] = null;
        game.Sheet.Toggle();
        Check(Said($"[{plain.Name}]") && game.Chat.CardsOf!(plain.Id) is [var card, ..] && card.TextForTest.Contains(plain.Name), "and whoever points at it reads about the item");
        await Picture("chat-links");

        // Corpses.
        var body = new Remains { Name = "a test corpse", Model = "wol", Height = 4, X = world.Player!.GlobalPosition.X + 2, Y = world.Player.GlobalPosition.Y, Z = world.Player.GlobalPosition.Z };
        game.Actors.ShowCorpse(body, true);
        bool Seen() => game.Actors.CorpseOf(body.Id)!.Visible;
        async Task<bool> With(string word) { game.ChatInput("/hidecorpses " + word); await Wait(.4); return Seen(); }
        Check(!await With("all") && !await With("allbutgroup") && await With("looted") && await With("none"), "/hidecorpses hides and shows corpses");
        game.Loot.Pending.Add(body);
        body.Touched = true;
        Check(!await With("looted") && await With("none"), "and those the player has taken from");
        game.Loot.Pending.Remove(body);
        game.Actors.RemoveCorpse(body.Id);
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        Once(game, Check);
        bool Said(string text) => app.World!.Gameplay!.Chat.Texts.Any(t => t.Contains(text));
        var heard = new List<string>();
        string joined = "", left = "", invited = "";
        friend.Roomed += (kind, r) =>
        {
            string name = r.ReadString();
            if (kind == Msg.RoomJoin) joined = r.ReadString() is { Length: > 0 } problem ? problem : $"{name}:{r.ReadString()}";
            else if (kind == Msg.RoomSay) heard.Add($"{name} {r.ReadString()}: {r.ReadString()}");
            else if (kind == Msg.RoomLeave) left = name;
            else if (kind == Msg.RoomInvite) invited = $"{name} {r.ReadString()} {r.ReadString()}";
        };
        friend.Heard += (kind, _, text, _) => { if (kind == ChatKind.System) heard.Add(text); };
        void Join(string name, string password) => friend.Tell(Msg.RoomJoin, w => { w.Write(name); w.Write(password); w.Write(false); });
        void Talk(string name, string text) => friend.Tell(Msg.RoomSay, w => { w.Write(name); w.Write(text); });
        void Rule(string name, RoomRule rule, string about) => friend.Tell(Msg.RoomRule, w => { w.Write(name); w.Write((byte)rule); w.Write(about); });
        string[] Rooms() => app.World!.Gameplay!.Character.Persona.Rooms;

        game.ChatInput("/join Camp, Secret:abc x");
        await Until(() => Rooms().Length == 2, "the two channels", 5);
        Check(Rooms().SequenceEqual(["Camp", "Secret:abc"]) && Said("3 to 20 letters"), "/join opens channels, and refuses a bad name");
        Join("camp", "");
        await Until(() => joined == "Camp:", "the friend in the channel", 5);
        Join("Secret", "wrong");
        await Until(() => joined.Contains("needs another password"), "the refusal", 5);
        Check(true, "a channel has one spelling, and a password keeps others out");
        var sword = ItemDatabase.All.First(i => i.Slot == EquipSlot.MainHand);
        game.ChatInput($"/1 who wants {ItemLinks.To(sword)}?");
        game.ChatInput("/2 to myself");
        await Until(() => heard.Any(h => h.StartsWith("Camp Firsty: who wants [")), "the line in the channel", 5);
        Talk("CAMP", $"I do, [{sword.Name}]!");
        Talk("Secret", "let me in");
        await Until(() => Said("Second tells Camp:1"), "the friend's line", 5);
        await Wait(.4);
        Check(Said("You tell Camp:1") && Said("You tell Secret:2") && !heard.Any(h => h.Contains("to myself")) && !Said("let me in"), "/1 talks in the first channel, and only those in it hear it");
        await Picture("chat-channels", .3);

        game.ChatInput("/list");
        game.ChatInput("/list 1");
        await Until(() => Said("In Camp: Firsty (owner), Second"), "who is in the channel", 5);
        Check(Said("Your channels: 1 Camp, 2 Secret"), "/list shows the channels and who is there");
        game.ChatInput("/chat invite 2 second");
        await Until(() => invited == "Secret Firsty abc", "the invitation", 5);
        Join("Secret", "abc");
        await Until(() => joined == "Secret:abc", "the friend in the secret channel", 5);
        Rule("Secret", RoomRule.Kick, "Firsty");
        await Until(() => heard.Any(h => h.Contains("Only its owner")), "the refusal of the friend", 5);
        game.ChatInput("/chat password secret xyz");
        await Until(() => joined == "Secret:xyz" && Rooms()[1] == "Secret:xyz", "the new password on both sides", 5);
        game.ChatInput("/chat kick 2 second");
        await Until(() => left == "Secret", "the friend to be out", 5);
        Check(true, "the owner invites, changes the password and takes somebody out, and nobody else can");
        game.ChatInput("/chat owner camp second");
        await Until(() => Said("Camp belongs to Second"), "the new owner", 5);
        Rule("Camp", RoomRule.Owner, "Firsty");
        await Until(() => Said("Camp belongs to Firsty"), "the old owner again", 5);
        game.ChatInput("/ignore Second");
        Talk("Camp", "unheard");
        await Wait(.6);
        Check(!Said("unheard"), "ignored players are not heard there either");
        game.ChatInput("/ignore Second");

        // The sound of a tell.
        game.Settings.TellSound = true;
        int rung = game.ChimesForTest;
        friend.Say(ChatKind.Tell, "Firsty", "psst");
        await Until(() => game.ChimesForTest == rung + 1, "the sound", 5);
        await Wait(1.6);
        game.Settings.TellSound = false;
        friend.Say(ChatKind.Tell, "Firsty", "quietly");
        await Until(() => Said("quietly"), "a quiet tell", 5);
        Check(game.ChimesForTest == rung + 1, "a tell rings, unless that is turned off");
        game.Settings.TellSound = true;

        // Corpses of others.
        game.ChatInput("/hidecorpses none");

        // Through a zone line, and as another character of the friend's would find it.
        string home = app.World!.ZoneCode, far = home == "butcher" ? "gfaydark" : "butcher";
        await app.TravelAsync(app.World, far, null);
        game = app.World!.Gameplay!;
        await Wait(1);
        Check(Rooms().SequenceEqual(["Camp", "Secret:xyz"]), "channels stay through a zone line");
        heard.Clear();
        game.ChatInput("/1 from afar");
        await Until(() => heard.Any(h => h == "Camp Firsty: from afar"), "a line from another zone", 5);
        game.ChatInput("/list camp");
        await Until(() => Said("In Camp: Firsty (owner)"), "the owner after the way", 5);
        Check(true, "they reach other zones, and the owner stays the owner");
        game.ChatInput("/leave 1");
        await Until(() => heard.Any(h => h.Contains("Camp is yours now")), "the friend to inherit it", 5);
        game.ChatInput("/1 still here");
        Check(Rooms().SequenceEqual(["Secret:xyz"]) && Said("You tell Secret:1"), "/leave with a number leaves a channel, and the others move up");
        game.ChatInput("/leave secret");
        Check(Rooms().Length == 0, "or with a name");
    }
}

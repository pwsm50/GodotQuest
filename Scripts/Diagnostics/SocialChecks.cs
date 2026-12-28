using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Following, sharing, inspecting, gestures, friends and ignored players: CAMP_CHECK_CONTROLS_ONLY=1 alone, CAMP_CHECK_ONLINE_ONLY=social with somebody else.</summary>
internal static class SocialChecks
{
    internal static async Task Alone(GameplaySession game, WorldSession world, Func<Key, Task> tap, Func<Key, Task> hold, Action<bool, string> Check, Func<string, Task> picture)
    {
        var tree = game.GetTree();
        async Task Wait(double seconds) => await tree.ToSignal(tree.CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task<bool> Until(Func<bool> done, double seconds)
        {
            for (double t = 0; t < seconds && !done(); t += .1) await Wait(.1);
            return done();
        }
        bool Said(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        var player = world.Player!;

        player.Autorun = false;
        await tap(Key.Numlock);
        Check(player.Autorun, "Num Lock starts running");
        await tap(Key.Numlock);
        Check(!player.Autorun, "and ends it");
        await tap(Key.O);
        Check(game.FriendPanel.Visible, "O opens the friends");
        await tap(Key.O);
        Check(!game.FriendPanel.Visible, "and closes them");

        game.SelectTarget(null);
        game.ChatInput("/wave");
        game.ChatInput("/nosuchthing");
        Check(Said("You wave") && !Said("You nosuchthing"), "/wave waves, and an unknown word does not");
        game.ChatInput("/friend bertha");
        game.ChatInput("/ignore Grump");
        game.ChatInput("/ignore Bertha");
        Check(game.Social.Friends.Count == 0 && game.Social.Ignores("grump") && game.Social.Ignores("BERTHA"), "nobody is a friend and ignored");
        game.ChatInput("/friend Bertha");
        var save = new CharacterSave();
        save.Capture(world);
        Check(save.Friends is ["Bertha"] && save.Ignored is ["Grump"], "both lists are saved with the character");
        game.ChatInput("/friend Bertha");
        game.ChatInput("/ignore Grump");

        // A test player in the private world.
        game.ChatInput("/bot 1 basic 6 warrior");
        await Wait(.3);
        var bot = game.TestPlayers.Last().Actor;
        game.SelectTarget(bot);
        game.ChatInput("/inspect");
        Check(game.InspectPanel.Visible && bot.Name.Contains(game.InspectPanel.NameForTest) && game.InspectPanel.WornForTest.Any(), $"/inspect shows the {game.InspectPanel.WornForTest.Count()} things a test player wears ({game.InspectPanel.NameForTest}, {bot.Name})");
        await picture("inspect");
        game.InspectPanel.Hide();
        int coins = game.Combat.CoinsCopper;
        game.Combat.AddCoins(1000);
        game.ChatInput("/split 1");
        Check(game.Combat.CoinsCopper == coins + 1000, "coin is not shared with test players");
        game.ChatInput("/follow");
        Check(game.IsFollowing(bot), "/follow follows a test player");
        await hold(Key.W);
        Check(!game.IsFollowing(bot), "and moving by hand ends it");
        game.ChatInput("/bot clear");
        await Until(() => !game.TestPlayers.Any(), 3);
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var player = app.World.Player!;
        ushort id = app.Online!.Id;
        var heard = new List<string>();
        var got = new List<(string From, int Copper)>();
        string gear = "";
        bool? shown = null;
        ushort by = 0, of = 0;
        friend.Heard += (kind, from, text, _) => heard.Add($"{kind} {from}: {text}");
        friend.Socialized += (kind, r) =>
        {
            if (kind == Msg.Split) got.Add((r.ReadString(), r.ReadInt32()));
            else if (kind == Msg.Inspect) (by, of) = (r.ReadUInt16(), r.ReadUInt16());
            else if (kind == Msg.Inspected) { r.ReadUInt16(); shown = r.ReadBoolean(); gear = r.ReadString(); }
        };
        bool Said(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        var other = game.OtherPlayers.Single();

        // Gestures.
        game.SelectTarget(other);
        game.ChatInput("/wave");
        await Until(() => heard.Any(h => h.Contains("waves at Second")), "the wave at the friend's", 5);
        Check(Said("You wave at Second"), "both read the wave");

        // A turn while running. The friend sees which way round it goes.
        int setting = player.TurnRadius;
        var turns = new List<PlayerMove>();
        void Watch(ushort _, PlayerMove move) => turns.Add(move);
        friend.Moved += Watch;
        game.ChatInput($"/turnradius {Player.PlayerController.DefaultTurnRadius}");
        player.InputEnabled = true;
        void Hold(bool down)
        {
            foreach (var key in new[] { Key.W, Key.D }) Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = down });
            Input.FlushBufferedEvents();
        }
        var spun = player.GlobalPosition;
        Hold(true);
        await Wait(1.5);
        Hold(false);
        friend.Moved -= Watch;
        game.ChatInput($"/turnradius {setting}");
        // A busy computer can leave a gap of most of a second, which says nothing about the way round.
        var steps = turns.Zip(turns.Skip(1)).Where(t => t.Second.Time - t.First.Time < 500).Select(t => GameplaySession.TurnBetween(t.First, t.Second)).Where(s => MathF.Abs(s) > .01f).ToList();
        Check(steps.Count > 2 && steps.All(s => s < 0f), $"a friend sees the player spin the right way round ({string.Join(", ", turns.Select(t => $"{t.Yaw:0.0} at {t.Time - turns[0].Time}"))})");
        Check(player.GlobalPosition.DistanceTo(spun) < 1.5f, "in a small circle");

        PlayerMove Faces(uint time, float yaw) => new(time, 0, 0, 0, yaw, 0, 100);
        Check(GameplaySession.TurnBetween(Faces(1000, 0), Faces(1300, -5f)) == -5f, "with messages lost, a spin still goes the right way round");
        Check(MathF.Abs(GameplaySession.TurnBetween(Faces(1000, 3f), Faces(1100, -3f)) - .283f) < .01f && MathF.Abs(GameplaySession.TurnBetween(Faces(1000, 3f), Faces(9000, -3f)) - .283f) < .01f,
            "and a new heading is reached the short way");

        // Following, around a corner.
        var start = player.GlobalPosition;
        walk(start + new Vector3(3, 0, 0));
        await Wait(.5);
        game.ChatInput("/follow");
        Check(game.IsFollowing(other), "/follow follows the friend");
        for (int i = 1; i <= 12; i++) { walk(start + new Vector3(3 + i, 0, 0)); await Wait(.2); }
        for (int i = 1; i <= 8; i++) { walk(start + new Vector3(15, 0, i)); await Wait(.2); }
        var end = start + new Vector3(15, 0, 8);
        float Apart() => new Vector2(player.GlobalPosition.X - end.X, player.GlobalPosition.Z - end.Z).Length();
        await Until(() => Apart() < 5.5f, "the player to catch up", 12);
        await Wait(1);
        Check(game.IsFollowing(other) && Apart() is > 1f and < 6f, $"and stops {Apart():F1} m away");
        game.ChatInput("/follow");
        Check(!game.IsFollowing(other), "a second /follow ends it");

        // Equipment.
        game.ChatInput("/inspect");
        await Until(() => by == id && of != 0, "the look at the friend", 5);
        string sword = game.Character.EquippedItemIds.Values.First(i => ItemDatabase.Get(i) != null);
        friend.Tell(Msg.Inspected, w => { w.Write(id); w.Write(of); w.Write(true); w.Write("|" + sword + "|no such thing"); });
        await Until(() => game.InspectPanel.Visible, "the friend's equipment", 5);
        Check(game.InspectPanel.NameForTest == "Second" && game.InspectPanel.WornForTest.SequenceEqual([sword]), "the window shows what the friend wears");
        await HoverChecks.Inspected(game, game.InspectPanel, Check);
        await Picture("3s-inspect", .3);
        game.InspectPanel.Hide();
        friend.Tell(Msg.Inspect, w => w.Write(id));
        await Until(() => shown != null, "the player's equipment", 5);
        Check(shown == true && gear.Split('|').Contains(sword) && Said("Second looks at your equipment"), "the friend sees what the player wears, and the player is told");
        game.ChatInput("/inspect off");
        shown = null;
        friend.Tell(Msg.Inspect, w => w.Write(id));
        await Until(() => shown != null, "the answer", 5);
        Check(shown == false && gear == "", "/inspect off hides it");
        game.ChatInput("/inspect on");

        // Coin. Nobody outside the group gets any.
        game.Combat.AddCoins(5000);
        int coins = game.Combat.CoinsCopper;
        game.ChatInput("/split 1");
        Check(game.Combat.CoinsCopper == coins, "nothing is shared without a group");
        game.ChatInput("/invite Second");
        await Wait(.5);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => game.Parties.Own?.Members.Count == 2, "the group", 5);
        game.ChatInput("/split 1 0 0 1");
        await Until(() => got.Count == 1, "the friend's share", 5);
        Check(got[0] == ("Firsty", 500) && game.Combat.CoinsCopper == coins - 500, "each has half, and the odd copper stays");
        friend.Tell(Msg.Split, w => { w.Write(300); w.Write((byte)1); });
        await Until(() => game.Combat.CoinsCopper == coins - 200, "the player's share", 5);
        friend.Tell(Msg.Split, w => { w.Write(300); w.Write((byte)3); });
        await Until(() => got.Count == 2, "what nobody took", 5);
        Check(got[1] == ("", 600), "shares of those who left come back");
        game.ChatInput("/split 9999999");
        Check(Said("do not have that much"), "nobody shares what they do not have");

        // Friends and ignored players.
        game.ChatInput("/friend Second");
        game.ChatInput("/friend Nobody");
        game.FriendPanel.Open();
        await Until(() => game.FriendPanel.RowsForTest.Any(r => r.Contains("Second") && r.Contains(" in ")), "the friend in the list", 6);
        Check(game.FriendPanel.RowsForTest.Any(r => r.Contains("Nobody") && r.Contains("Offline")), "friends show where they are: " + string.Join(", ", game.FriendPanel.RowsForTest));
        await Picture("3t-friends", .3);
        game.FriendPanel.Close();
        friend.Say(ChatKind.Tell, "Firsty", "one");
        await Until(() => Said("one"), "a tell", 5);
        game.ChatInput("/r answered");
        await Until(() => heard.Any(h => h.Contains("answered")), "the reply", 5);
        game.ChatInput("/ignore Second");
        friend.Say(ChatKind.Tell, "Firsty", "unwanted");
        friend.Say(ChatKind.Say, "", "unwanted too");
        friend.Tell(Msg.DuelAsk, w => w.Write(id));
        await Wait(1);
        Check(!Said("unwanted") && !game.DuelPrompt.Visible, "an ignored player is not heard and cannot challenge");
        game.ChatInput("/ignore Second");
        friend.Say(ChatKind.Tell, "Firsty", "wanted again");
        await Until(() => Said("wanted again"), "a tell again", 5);
        Check(true, "until they are no longer ignored");
        game.ChatInput("/leave");
    }
}

using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Game.Social;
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

        await PersonaAlone(game, world, Check, Wait);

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

    private static async Task PersonaAlone(GameplaySession game, WorldSession world, Action<bool, string> Check, Func<double, Task> Wait)
    {
        var me = game.Character;
        bool Said(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        int level = me.Level;
        me.SetLevel(19);
        game.ChatInput("/surname swift");
        Check(me.Persona.Surname == "" && Said("at level 20"), "a last name waits for level 20");
        me.SetLevel(20);
        game.ChatInput("/surname x7");
        game.ChatInput("/surname swiftblade");
        game.ChatInput("/surname Other");
        Check(me.Persona.Surname == "Swiftblade" && Said("only once"), "and is chosen once");
        double played = me.Persona.Played;
        await Wait(.6);
        game.ChatInput("/played");
        Check(me.Persona.Played - played is > .3 and < 3 && Said("Time played") && Persona.Span(93_900) == "1 day, 2 hours and 5 minutes" && Persona.Span(30) == "less than a minute", "/played counts the time");
        game.ChatInput("/afk Back soon");
        game.ChatInput("/lfg");
        game.ChatInput("/anon");
        game.ChatInput("/roleplay");
        game.ChatInput("/who");
        game.ChatInput("/yell");
        Check(me.Persona.Marks == (PlayerMarks.Away | PlayerMarks.Seeking | PlayerMarks.Roleplaying) && me.Persona.AwayText == "Back soon" && Said("Swiftblade") && Said("You yell for help"), "/afk, /lfg, /roleplay, /who and /yell work alone");
        var save = new CharacterSave();
        save.Capture(world);
        save = CharacterSave.Parse(System.Text.Json.JsonSerializer.Serialize(save), save.Id);
        foreach (string _ in save.RestoreParts(world, travel: true)) if (_ == "quests") break;
        bool kept = me.Persona.Has(PlayerMarks.Away) && me.Persona is { AwayText: "Back soon", Surname: "Swiftblade" };
        foreach (string _ in save.RestoreParts(world)) if (_ == "quests") break;
        Check(kept && me.Persona is { Surname: "Swiftblade", Marks: PlayerMarks.Roleplaying, Session: 0 } && me.Persona.Played >= played, "all of it lasts through a zone line, and AFK and LFG end with the visit");
        me.Persona = new();
        me.SetLevel(level);
    }

    private static async Task PersonaOnline(GameplaySession game, OnlineClient friend, PlayerLook look, List<string> heard, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var me = game.Character;
        bool Said(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        PlayerLook? seen = null;
        IReadOnlyList<(PlayerLook Look, string Zone)> list = [];
        friend.Appeared += (_, l, _) => seen = l;
        friend.Listed += all => list = all;
        me.SetLevel(20);
        game.ChatInput("/surname Swiftblade");
        game.ChatInput("/afk Back soon");
        game.ChatInput("/lfg");
        await Until(() => seen is { Surname: "Swiftblade", Marks: PlayerMarks.Away | PlayerMarks.Seeking }, "the name and marks at the friend's", 5);
        heard.Clear();
        friend.Say(ChatKind.Tell, "Firsty", "are you there");
        friend.Say(ChatKind.Tell, "Firsty", "hello");
        await Until(() => heard.Any(h => h.Contains("AFK Message: Back soon")), "the answer of somebody away", 5);
        await Wait(.6);
        Check(heard.Count(h => h.Contains("AFK Message")) == 1, "a tell to somebody who is AFK is answered once");
        friend.Say(ChatKind.Tell, "Firsty", "AFK Message: me too");
        await Until(() => Said("me too"), "the friend's own answer", 5);
        await Wait(.4);
        Check(heard.Count(h => h.Contains("AFK Message")) == 1, "and two who are away do not answer each other forever");
        game.ChatInput("/afk");

        friend.Look(look with { Surname = "Moonsong", Marks = PlayerMarks.Seeking });
        var other = game.OtherPlayers.Single();
        await Until(() => other.Surname == "Moonsong", "the friend's name", 5);
        Check(other.Marks == PlayerMarks.Seeking && game.OtherPlayers.Single() == other, "a last name and LFG show on the friend's name, and the body stays");
        await Picture("3v-names", .3);
        game.ChatInput("/who lfg");
        await Until(() => Said("Second Moonsong"), "/who lfg", 5);
        friend.Look(look with { Surname = "No good 7" });
        await Until(() => other.Surname == "", "the refusal of a wrong name", 5);
        Check(true, "the server lets no wrong last name through");

        friend.Who();
        await Until(() => list.Count == 2, "/who of the friend", 5);
        Check(list.Any(p => p.Look is { Name: "Firsty", Level: 20 } && p.Zone != ""), "/who shows level and zone");
        async Task<(PlayerLook Look, string Zone)> Asked()
        {
            await Wait(.4);
            list = [];
            friend.Who();
            await Until(() => list.Count == 2, "/who of the friend", 5);
            return list.Single(p => p.Look.Name == "Firsty");
        }
        game.ChatInput("/anon");
        var hidden = await Asked();
        Check(hidden is { Zone: "", Look: { Level: 0, Class: 0, Race: 0, Guild: "", Gear: "" } } && hidden.Look.Marks.HasFlag(PlayerMarks.Anonymous), "/anon keeps level, class and zone from /who");
        friend.Look(look with { Marks = PlayerMarks.Anonymous });
        await Wait(.4);
        game.ChatInput("/who 1 60");
        game.ChatInput("/who second");
        await Until(() => Said("Second · anonymous"), "an anonymous friend in /who", 5);
        Check(Said("Nobody like that is online"), "and a search by level does not find them");
        game.ChatInput("/anon");

        heard.Clear();
        game.ChatInput("/general to all of you");
        game.ChatInput("/yell");
        await Until(() => heard.Any(h => h.StartsWith("Yell Firsty")), "the call for help", 5);
        Check(heard.Any(h => h == "General Firsty: to all of you"), "/general reaches the zone");
        friend.Say(ChatKind.Yell, "", "help");
        friend.Say(ChatKind.General, "", "hear me");
        await Until(() => Said("Second yells for help") && Said("Second tells the zone"), "the friend's call", 5);
        Check(true, "/yell reaches those nearby");
        friend.Look(look);
        me.Persona = new();
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, PlayerLook look, Action<Vector3, bool> move, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var player = app.World.Player!;
        ushort id = app.Online!.Id;
        void walk(Vector3 p) => move(p, false);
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

        await PersonaOnline(game, friend, look, heard, Check, Until, Wait, Picture);
        game.SelectTarget(other);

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

        // Invisible, on both sides.
        var me = game.Character;
        var there = player.GlobalPosition + new Vector3(2, 0, 0);
        game.SelectTarget(other);
        game.ChatInput("/follow");
        move(there, true);
        await Until(() => other.Unseen && game.Target == null, "the friend to vanish", 5);
        await Wait(.3);
        Check(game.Actors.IsShownForTest(other.Id) == false && !game.IsFollowing(other), "an invisible player cannot be seen, targeted or followed");
        game.ChatInput("/target Second");
        Check(game.Target == null, "nor found by name");
        await Picture("3x-unseen", .3);
        me.AddEffect(new ActiveEffect { Id = "test:sight", Name = "See Invisible", SeesInvisible = true, DurationSeconds = 60 });
        await Until(() => !other.Unseen, "the friend to appear", 5);
        await Wait(.3);
        game.SelectTarget(other);
        Check(game.Actors.IsShownForTest(other.Id) == true && game.Target == other && game.Actors.NameForTest(other.Id).Contains("(Second)"), "whoever sees the invisible sees them, with the name in parentheses");
        await Picture("3y-seen", .3);
        me.RemoveEffect("test:sight");
        await Until(() => other.Unseen, "the friend to vanish again", 5);
        game.ChatInput("/invite Second");
        await Wait(.4);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => game.Parties.Own?.Members.Count == 2, "the group with somebody unseen", 5);
        game.SelectTarget(other);
        await Wait(.3);
        Check(other.Unseen && game.Target == other, "the group stays unseen too, but can be targeted to be helped");
        game.ChatInput("/leave");
        await Until(() => game.Target == null, "the target to go with the group", 5);
        walk(there);
        await Until(() => !other.Unseen, "the friend back in sight", 5);
        await Wait(.3);
        Check(game.Actors.NameForTest(other.Id).StartsWith("Second"), "and they are back as before");
        bool veiled = false;
        void Veils(ushort _, PlayerMove m) => veiled = m.Veiled;
        friend.Moved += Veils;
        me.AddEffect(new ActiveEffect { Id = "test:unseen", Name = "Invisibility", IsInvisible = true, DurationSeconds = 60 });
        await Until(() => veiled, "word of the invisible player", 5);
        me.RemoveEffect("test:unseen");
        await Until(() => !veiled, "word of their return", 5);
        me.AddEffect(new ActiveEffect { Id = Game.Combat.ClassSkills.HideEffect, Name = "Hidden", DurationSeconds = 60 });
        await Until(() => veiled, "word of the hidden player", 5);
        me.RemoveEffect(Game.Combat.ClassSkills.HideEffect);
        friend.Moved -= Veils;
        Check(true, "others learn when the player turns invisible, hides and comes back");
        game.SelectTarget(other);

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
        await InterfaceChecks.Online(game, other, Check);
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

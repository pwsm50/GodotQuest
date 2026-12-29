using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Game masters, petitions and moderation with two players on a server. CAMP_CHECK_ONLINE_ONLY=gms, see docs/reference/game-masters.md.</summary>
internal static class GmChecks
{
    /// <summary>In a private world there is nobody to ask. Part of the check of the commands.</summary>
    internal static void Alone(GameplaySession game, Action<bool, string> check)
    {
        foreach (string line in new[] { "/petition help", "/report Somebody bad", "/goto Somebody", "/ban Somebody", "/hideme" })
        {
            game.ChatInput(line);
            check(game.Chat.Texts.Last().Contains("Only a server has game masters"), line + " says that only a server has game masters");
        }
        check(!game.Character.Warded && !game.IsFrozen && game.StaffRank == StaffRank.None, "and nothing else happens");
        check(!ChatUI.Match("/goto").Any() && ChatUI.Match("/petition").Any(), "the chat offers petitions, but not the commands of the staff");
    }

    /// <summary>Only pictures of the window with made-up petitions: CAMP_CHECK_CONTROLS_ONLY=1 with CAMP_CHECK_GMS_PICTURES=1 and a display.</summary>
    internal static async Task Pictures(GameplaySession game, Func<string, Task> picture)
    {
        var now = DateTime.UtcNow;
        Petition.Line Line(string from, string text, bool staff = false) => new(now, from, text, staff);
        List<StaffView.Case> cases =
        [
            new(14, "Thessaly", "Petition", "", "Greater Faydark, 104, 86", now, true, "Firsty", "", true, [Line("Thessaly", "My corpse fell through the floor under Kelethin and I cannot reach it. It has all of my armor on it."), Line("Firsty", "I am on my way.", true), Line("Thessaly", "Thank you!")], [], [], [], null),
            new(13, "Brannoc", "Report about Grimtooth", "Grimtooth", "East Commonlands", now, true, "", "", false, [Line("Brannoc", "Shouts insults at everybody at the tunnel")], [.. Enumerable.Range(1, 12).Select(i => $"22:51:{i:00} UTC  Shout Grimtooth: something rude, line {i}")], [new("Grimtooth", 3, now.AddMinutes(-20), now)], ["Firsty, GM"], null),
            new(9, "Mira", "Petition", "", "Qeynos", now, false, "Firsty", "closed by Firsty", true, [Line("Mira", "How do I bind?")], [], [], [], null),
        ];
        List<StaffView.Person> people = [new("Brannoc", "12 Paladin", "East Commonlands", "", StaffRank.None), new("Firsty", "50 Warrior", "Greater Faydark", "hidden", StaffRank.GameMaster), new("Grimtooth", "14 Shaman", "East Commonlands", "frozen, muted", StaffRank.None), new("Thessaly", "22 Druid", "Greater Faydark", "", StaffRank.Guide)];
        var window = game.Petitions;
        window.Know(new(StaffRank.GameMaster, cases, people, [.. Enumerable.Range(1, 20).Select(i => $"2026-12-29 22:{i + 10} UTC  Firsty (GM, account someone) mutes Grimtooth (account other): for 30 minutes, insults")]));
        window.Open();
        foreach (var tab in Enum.GetValues<PetitionTab>()) { window.Choose(tab); await picture("gm-" + tab); }
        window.Choose(PetitionTab.Petitions);
        window.Pick(13);
        await picture("gm-report");
        window.Know(new(StaffRank.None, [cases[0] with { Heard = [] }], [], []));
        await picture("gm-player");
        window.Know(new(StaffRank.None, [], [], []));
        await picture("gm-player-empty");
        window.Close();
        KeptTell Tell(int ago, string with, bool mine, string text) => new(now.AddMinutes(-ago), with, mine, text);
        List<KeptTell> tells = [Tell(70, "Mira", false, "are you still coming tonight?"), Tell(69, "Mira", true, "yes, after dinner"), Tell(26, "Grimtooth", false, "give me that sword or you will regret it"), Tell(25, "Grimtooth", true, "I looted it fairly"), Tell(24, "Grimtooth", true, "my daughter is at the hospital, leave me alone tonight"), Tell(22, "Grimtooth", false, "I will train every guard in the zone onto you and I will do it again every single evening until you hand it over")];
        game.Sharing.Open(13, tells);
        await picture("gm-share-nothing");
        ((Dropdown)game.Sharing.FindChildren("*", "OptionButton", true, false)[0]).Selected = 3;
        game.Sharing.Pick("Grimtooth", 3);
        await picture("gm-share");
        game.Sharing.ShareForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await picture("gm-share-sure");
        game.Sharing.Close();
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, string friendId, PlayerLook look, LoginForm form, string files, Action<string> server, Func<string, bool> Said, Func<string> Page, Action<bool, string> Check,
        Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        Vector3 Here() => app.World!.Player!.GlobalPosition;
        var told = new List<string>();
        var (rank, frozen, hidden) = (StaffRank.None, false, false);
        var journeys = new List<(string Place, Vector3? At)>();
        var owed = new List<Msg>();
        string view = "";
        void Listen(OnlineClient to)
        {
            to.Heard += (kind, from, text, _) => told.Add($"{kind} {from}: {text}");
            to.Staffed += (kind, r) =>
            {
                if (kind == Msg.Staff) { rank = (StaffRank)r.ReadByte(); r.ReadBoolean(); (hidden, frozen) = (r.ReadBoolean(), r.ReadBoolean()); }
                if (kind == Msg.Petitions) view = r.ReadText();
                if (kind == Msg.StaffMove) journeys.Add((r.ReadString(), r.ReadBoolean() ? new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()) : null));
            };
        }
        Listen(friend);
        PlayerMove Now(Vector3 p) => new((uint)Time.GetTicksMsec(), p.X, p.Y, p.Z, 0, (byte)AvatarAnimState.Idle, 80);
        void Do(string verb, string arg = "", ushort creature = 0) => friend.Tell(Msg.Staff, w => { w.Write(verb); w.Write(arg); w.Write(creature); });
        async Task<string> Answer(string verb, string arg = "", ushort creature = 0)
        {
            told.Clear();
            Do(verb, arg, creature);
            await Until(() => told.Any(t => t.StartsWith("System")), "an answer to " + verb, 5);
            return told.First(t => t.StartsWith("System"));
        }
        bool Shows(string text) => Game().Chat.Texts.Any(t => t.Contains(text));
        await Until(() => Game().HasCreatures && Game().OtherPlayers.Any(), "the server's zone and the second player", 60);
        string first = Game().Character.Name;
        var start = Here();
        friend.Move(Now(start + new Vector3(3, 0, 0)), steady: true);

        // A changed game asks for everything.
        var refused = new List<string>();
        foreach (string verb in Staff.Needs.Keys) refused.Add(await Answer(verb, first + " 1d"));
        Check(refused.All(r => r.Contains("Only the game masters")), $"a player without a rank is refused all {refused.Count} commands");
        await Wait(.3);
        Check(!Game().IsFrozen && journeys.Count == 0 && !hidden && rank == StaffRank.None && !File.Exists(Path.Combine(files, "gmlog.txt")), "and nothing has happened");

        Game().ChatInput("/petition I am stuck in a tree");
        await Until(() => Shows("Your petition has number 1") && Said("Petition 1:"), "the petition", 5);
        Check(Shows("as soon as somebody is there"), "a petition without a game master waits, and the host hears of it");

        server("gm Second guide");
        await Until(() => rank == StaffRank.Guide, "the rank", 5);
        await Until(() => Staff.Tag(Game().OtherPlayers.Single().Staff) == "[Guide] ", "the rank at the name", 5);
        Check(true, "the host makes a character a Guide, which others see at the name");
        await Picture("gm-1-name", .5);
        Check((await Answer("petitions")).Contains("I am stuck"), "who reads the petition");
        Do("petitions", "1 reply I am on my way");
        await Until(() => Shows("Second, Guide, answers petition 1: I am on my way"), "the answer", 5);
        Check(true, "and answers it");
        foreach (string verb in new[] { "suspend", "ban", "restore", "travel", "announce" }) Check((await Answer(verb, first + " 1d")).Contains("Only a "), $"a Guide may not {verb}");
        Check((await Answer("find", first)).Contains("level"), "a Guide finds a player: " + told.First());

        // Moving people.
        var spot = start + new Vector3(4, 0, 0);
        friend.Move(Now(spot), steady: true);
        app.World!.Player!.TeleportTo(start + new Vector3(-6, 0, 0));
        await Wait(.5);
        Do("summon", first);
        await Until(() => Here().DistanceTo(spot) < 2f, "the summoned player", 5);
        Check(Shows("summons you"), "a Guide brings a player to them");
        app.World.Player.TeleportTo(start);
        await Wait(.6);
        Do("goto", first);
        await Until(() => journeys.Any(j => j.At is { } at && at.DistanceTo(Here()) < 2f), "the way to the player", 5);
        Check(journeys.All(j => j.Place == app.World.ZoneCode), "and goes to a player in the same zone at once");

        // Talk.
        Do("mute", first + " 10m shouting");
        await Until(() => Shows("has muted you for 10 minutes. Shouting"), "the mute", 5);
        told.Clear();
        Game().ChatInput("/ooc can anybody hear me");
        await Wait(2);
        Game().ChatInput("/petition I am sorry");
        await Until(() => told.Any(t => t.Contains("I am sorry")), "the petition of a muted player", 5);
        Check(!told.Any(t => t.Contains("can anybody hear me")) && Shows("You may not talk for another 10 minutes"), "a muted player is heard only in a petition");
        Check(File.ReadAllText(Path.Combine(files, "accounts.json")).Contains("MutedUntil"), "the server remembers it");
        Do("unmute", first);
        await Until(() => Shows("You may talk again"), "the end of it", 5);
        Game().ChatInput("/ooc hello again");
        await Until(() => told.Any(t => t.Contains("hello again")), "talk after it", 5);
        Check(true, "and may talk again");

        // Standing still.
        Do("freeze", first + " wait here");
        await Until(() => Game().IsFrozen, "the ice", 5);
        await Wait(.4);
        var held = Here();
        int health = Game().Character.Hp;
        Game().Character.TakeDamage(5);
        Check(Game().Character.Hp == health && !app.World.Player.InputEnabled, "a frozen player cannot move, and nothing hurts them");
        app.World.Player.TeleportTo(held + new Vector3(8, 0, 0));
        await Until(() => Here().DistanceTo(held) < 2f, "the way back to the spot", 5);
        Check(true, "and is brought back when their game moves them anyway");
        var victim = Game().Content.Npcs.First(n => n.IsAlive && n.IsRemote && n.Def.IsAttackable && !n.Def.IsRaidBoss && n.Number != 0);
        int whole = victim.CurrentHp;
        app.Online!.Tell(Msg.Hit, w => { w.Write(victim.Number); w.Write(1); w.Write(false); w.Write(false); w.Write(false); w.Write(""); });
        await Until(() => Shows("You are frozen."), "the refusal", 5);
        Check(victim.CurrentHp == whole, "nor can they strike");
        Do("unfreeze", first);
        await Until(() => !Game().IsFrozen && app.World.Player.InputEnabled, "the thaw", 5);
        Check(!Game().Character.Warded, "until they are let go");

        // Out of sight.
        Do("hide", "on");
        await Until(() => hidden && !Game().OtherPlayers.Any(), "the hidden Guide's going", 5);
        friend.Move(Now(spot + new Vector3(1, 0, 0)), steady: true);
        friend.Gesture((byte)AvatarAnimState.Attack);
        Game().ChatInput("/who all");
        await Until(() => Shows("1 player on"), "the list of players", 5);
        Game().ChatInput("/tell Second are you there");
        await Until(() => Shows("Second is not online."), "the answer to a tell", 5);
        Check(!Game().OtherPlayers.Any(), "a hidden Guide is seen nowhere, not in /who and not by a tell");
        friend.Tell(Msg.Hit, w => { w.Write(victim.Number); w.Write(1); w.Write(false); w.Write(false); w.Write(false); w.Write(""); });
        await Until(() => told.Any(t => t.Contains("while you are hidden")), "the refusal", 5);
        Check(victim.CurrentHp == whole, "and cannot fight");
        friend.Say(ChatKind.Tell, first, "I am with you");
        await Until(() => Shows("I am with you"), "a word from nobody", 5);
        Game().ChatInput("/tell Second good");
        await Until(() => told.Any(t => t.Contains(": good")), "the answer to it", 5);
        Check(true, "whoever hears from them can answer");
        Do("hide", "off");
        await Until(() => Game().OtherPlayers.Any(), "the Guide", 5);
        Check(true, "and they come back into sight");

        // A report takes along what was heard.
        friend.Say(ChatKind.Ooc, "", "something very rude");
        await Until(() => Shows("something very rude"), "the rude words", 5);
        await Wait(2);
        friend.Say(ChatKind.Tell, first, "my secret word");
        await Until(() => Shows("my secret word"), "the secret", 5);
        Game().ChatInput("/tell Second another secret");
        Game().ChatInput("/report Second rude words");
        await Until(() => Shows("Your report about Second"), "the report", 8);
        string petitions = File.ReadAllText(Path.Combine(files, "petitions.json"));
        Check(petitions.Contains("something very rude"), "a report brings what was said in the open");
        Check(!petitions.Contains("secret") && !petitions.Contains("[Tell]"), "and no tell at all");
        Check(!(await Answer("petitions")).Contains("rude"), "whoever it is about does not get to see it");

        // Private tells: only what the player picks, only after a second question, and only until they take it back.
        string shares = Path.Combine(files, "sharedtells.json");
        Do("watch", "on");
        await Until(() => view.Contains("stuck in a tree"), "the Guide's window", 5);
        Check((await Answer("petitions", "1 tells")).Contains("has not let anybody") && !view.Contains("secret"), "a Guide gets no tell that the player has not allowed");
        var sharing = Game().Sharing;
        Game().Petitions.ShareTells(1);
        Check(sharing.Visible && sharing.Picked.Count == 0 && sharing.ShareForTest.Disabled && sharing.WarningForTest.Contains("GM"), "the window to share tells warns, and picks nothing by itself");
        sharing.Pick("Second", 6);
        int all = sharing.Picked.Count;
        Check(all >= 4 && sharing.Picked.Any(t => t.Mine) && sharing.Picked.Any(t => !t.Mine), $"the player picks a person and how far back, and both sides go along ({all} tells)");
        var missing = sharing.Picked.Where(t => t.Text != "my secret word").ToList();
        await Picture("gm-6-share", .5);
        sharing.ShareForTest.EmitSignal(BaseButton.SignalName.Pressed);
        Check(sharing.AsksForTest, "then the game asks once more");
        await Picture("gm-7-sure", .5);
        sharing.NoForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Wait(.3);
        Check(!File.Exists(shares) && sharing.Visible && !sharing.AsksForTest, "a no shares nothing");
        friend.Say(ChatKind.Tell, first, "too late for this");
        await Until(() => Shows("too late for this"), "one more tell", 5);
        Check(sharing.Picked.Count == all, "and what arrives meanwhile does not slip in");
        sharing.ShareForTest.EmitSignal(BaseButton.SignalName.Pressed);
        sharing.YesForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => Shows($"The staff can now read {all} private tells with Second"), "the sharing", 5);
        await Until(() => view.Contains("\"Shared\":[{"), "word of it in the Guide's window", 5);
        string kept = File.ReadAllText(shares);
        Check(kept.Contains("another secret") && kept.Contains("my secret word") && !kept.Contains("too late"), "the server has exactly those");
        Check(!view.Contains("another secret"), "the Guide sees that there are some, but no text before opening them");
        Do("petitions", "1 tells");
        await Until(() => view.Contains("another secret"), "the text", 5);
        await Until(() => Shows("Second, Guide, has opened the"), "word to the player", 5);
        Check(view.Contains("my secret word") && !view.Contains("too late") && view.Contains("1 newer with Second"), "opening them shows no more than that, and that one came meanwhile, and the player hears of it");
        server("petitions 1 tells");
        await Until(() => Said("Private tells are not shown in this window"), "the refusal in the server's window", 5);
        server("backup");
        await Until(() => Said("Backup of "), "a backup", 10);
        await Wait(.5);
        using (var zip = System.IO.Compression.ZipFile.OpenRead(Directory.GetFiles(Path.Combine(files, "backups"), "*.zip").Order().Last()))
            Check(zip.Entries.Any(e => e.Name == "petitions.json") && !zip.Entries.Any(e => e.Name.Contains("sharedtells")), "backups leave them out");
        app.Online!.Tell(Msg.ShareTells, w => { w.Write(1); w.Write((ushort)1); w.Write("Second"); w.Write(false); w.Write("I hate you all"); });
        await Until(() => Shows("could not confirm these tells"), "the refusal of a made-up tell", 5);
        Check(!File.ReadAllText(shares).Contains("hate"), "nobody can make up a tell");
        // A changed game leaves one out: only what comes after the hole is a whole conversation.
        app.Online.Tell(Msg.ShareTells, w => { w.Write(1); w.Write((ushort)missing.Count); foreach (var t in missing) { w.Write(t.With); w.Write(t.Mine); w.Write(t.Text); } });
        await Until(() => Shows("could not confirm") && Shows("older ones"), "the server's answer", 5);
        Check(File.ReadAllText(shares) is var rest && !rest.Contains("my secret word") && !rest.Contains("I am with you") && rest.Contains("another secret"), "nobody can leave a tell out of the middle: what lies before the hole is not taken");
        friend.Tell(Msg.ShareTells, w => { w.Write(1); w.Write((ushort)0); });
        await Wait(.3);
        Check(File.Exists(shares), "nor change what somebody else shares");
        Game().Petitions.TakeBack(1);
        await Until(() => Shows("are private again") && !view.Contains("another secret"), "the end of it", 5);
        Check(!File.Exists(shares) && !File.Exists(shares + ".bak"), "taking them back deletes them from the server, and the Guide's window loses them");
        Game().Petitions.ShareTells(1);
        sharing.Pick("Second", 1);
        sharing.ShareForTest.EmitSignal(BaseButton.SignalName.Pressed);
        sharing.YesForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => File.Exists(shares), "sharing again", 5);
        Do("petitions", "1 close all done");
        await Until(() => Shows("are deleted from the server"), "the closed petition", 5);
        Check(!File.Exists(shares) && !File.Exists(shares + ".bak"), "closing the petition deletes them too");
        Check(!Directory.GetFiles(files).Any(f => File.ReadAllText(f).Contains("secret")) && !Page().Contains("secret"), "no file or window of the server has kept a word");
        Do("watch", "off");

        // The host's own game master.
        server($"gm {first}");
        await Until(() => Game().StaffRank == StaffRank.GameMaster, "the highest rank", 5);
        Check((await Answer("mute", first)).Contains("your rank or above"), "a Guide cannot mute a GM");
        Check(ChatUI.Match("/gmg").Any(), "the chat offers a GM their commands");
        Game().ChatInput("/petitions");
        await Until(() => Game().Petitions.ViewForTest.People.Count == 2, "the window", 5);
        Check(Game().Petitions.Visible && Game().Petitions.ViewForTest.Cases.Count == 0, "the window has the players, but not what the GM wrote themselves");
        friend.Tell(Msg.Staff, w => { w.Write("petition"); w.Write("my sword is gone"); w.Write((ushort)0); });
        await Until(() => Game().Petitions.ViewForTest.Cases.Any(c => c.Name == "Second"), "the friend's petition", 5);
        int number = Game().Petitions.ViewForTest.Cases.Single().Number;
        await Picture("gm-2-petitions", .5);
        Game().Petitions.Choose(PetitionTab.Players);
        await Picture("gm-3-players", .5);
        Game().Petitions.Choose(PetitionTab.Log);
        await Picture("gm-4-log", .5);
        Game().Petitions.Choose(PetitionTab.Petitions);
        Game().Petitions.Close();

        // A lost item, which comes the way of everything that the server owes somebody.
        told.Clear();
        friend.Shared += (kind, r) => { if (kind == Msg.Deed) { r.BaseStream.Position = 1; if ((Deed)r.ReadByte() == Deed.Give) owed.Add(kind); } };
        Game().ChatInput("/gmgive Second bread cakes");
        await Until(() => owed.Count > 0 && told.Any(t => t.Contains("gives you")), "the item", 5);
        Game().ChatInput($"/gmgive {first} bread cakes");
        await Until(() => Shows("cannot give anything to your own account"), "the refusal", 5);
        Check(owed.Count == 1, "a GM gives a lost item back, but nothing to themselves");
        Game().ChatInput($"/petitions {number} close here is another");
        await Until(() => told.Any(t => t.Contains("is closed")), "the end of the petition", 5);
        Check(told.Any(t => t.Contains("here is another")), "and closes the petition with an answer");

        // Creatures and health.
        Game().SelectTarget(victim);
        Game().ChatInput("/kill");
        await Until(() => !victim.IsAlive, "the creature's end", 5);
        Check(!Game().Bodies.Any(b => b.What.Id.Contains(victim.Id)), "a GM ends a creature without loot");
        Game().SelectTarget(null);
        Game().ChatInput("/repop");
        await Until(() => Shows("creature is back") || Shows("creatures are back"), "its return", 10);
        Check(true, "and brings the zone back");
        Game().Character.TakeDamage(20);
        Game().ChatInput("/gmheal");
        await Until(() => Game().Character.Hp == Game().Character.MaxHp, "the healing", 5);
        Check(true, "and heals");
        Game().ChatInput("/hideme on");
        await Until(() => Game().StaffHidden, "the hiding", 5);
        health = Game().Character.Hp;
        Game().Character.TakeDamage(10);
        Check(Game().Character.Hp == health && Game().OtherPlayers.Any(), "a hidden GM is not hurt, and still sees the others");
        await Picture("gm-5-hidden", .5);
        Game().ChatInput("/hideme off");
        await Until(() => !Game().StaffHidden, "the end of it", 5);

        // Death: called back, then the corpse itself. A Guide has no say over a GM.
        Check((await Answer("summon", first)).Contains("your rank or above"), "a Guide cannot summon a GM");
        server($"gm {first} off");
        await Until(() => Game().StaffRank == StaffRank.None, "the end of the GM's duties", 5);
        Game().Character.TakeDamage(1_000_000);
        await Until(() => Game().Graves.All.Count == 1, "the corpse", 10);
        await Until(() => Game().Character.IsAlive, "the bind point", 15);
        await Wait(.6);
        Do("revive", first);
        await Until(() => Game().RaisePrompt.Visible, "the call", 5);
        Game().RaisePrompt.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => Game().Graves.All.Single().Raised, "the way back", 10);
        Check(true, "a Guide calls the dead back to their corpse");
        spot = start + new Vector3(5, 0, 2);
        friend.Move(Now(spot), steady: true);
        await Wait(.3);
        string corpse = Game().Graves.All.Single().Id;
        Do("corpse", first);
        await Until(() => Game().Graves.All.Single() is { } c && new Vector2(c.X - spot.X, c.Z - spot.Z).Length() < 1f, "the corpse", 5);
        Check(Game().Graves.All.Single().Id == corpse && Game().LootCorpse(Game().Graves.All.Single()), "and brings the corpse itself, with everything on it");

        // From one zone to the other, both ways.
        string zone = app.World.ZoneCode, away = zone == "butcher" ? "gfaydark" : "butcher";
        friend.StepOut();
        Check(await friend.EnterAsync(friendId, away, look, Now(new Vector3(20, 5, 20))) == null, "the Guide goes to another zone");
        await Wait(.3);
        Do("summon", first);
        await Until(() => app.World is { } w && w.ZoneCode == away && w.Gameplay is { HasCreatures: true } && !app.Entering, "the journey to the Guide", 60);
        await Until(() => new Vector2(Here().X - 20, Here().Z - 20).Length() < 3f, "the place of the Guide", 10);
        Check(true, "a summoned player comes from another zone, to the very place");
        server($"gm {first}");
        await Until(() => Game().StaffRank == StaffRank.GameMaster, "the rank again", 5);
        friend.StepOut();
        Check(await friend.EnterAsync(friendId, zone, look, Now(start + new Vector3(3, 0, 0))) == null, "the Guide goes back");
        await Wait(.3);
        Game().ChatInput("/goto Second");
        await Until(() => app.World is { } w && w.ZoneCode == zone && w.Gameplay is { HasCreatures: true } && !app.Entering && Game().OtherPlayers.Any(), "the journey to the player", 60);
        await Until(() => Here().DistanceTo(start) < 12f, "the place of the player", 10);
        Check(true, "and a GM goes to a player in another zone");

        // Sent away, suspended, banned.
        async Task<string> LogIn()
        {
            try
            {
                friend = await OnlineClient.LogInAsync(app, form with { Create = false });
                Listen(friend);
                return await friend.EnterAsync(friendId, zone, look, Now(start + new Vector3(3, 0, 0))) ?? "";
            }
            catch (OnlineException ex) { return ex.Message; }
        }
        string gone = "";
        async Task Sent(string command)
        {
            gone = "";
            friend.Lost += why => gone = why;
            Game().ChatInput(command);
            await Until(() => gone != "", "the end of the connection after " + command, 10);
        }
        server("gm Second off");
        await Until(() => rank == StaffRank.None, "the end of the Guide's duties", 5);
        Check((await Answer("find", first)).Contains("Only the game masters"), "whoever is dismissed can do nothing any more");
        await Sent("/gmkick Second go outside");
        Check(gone.Contains("Go outside") && await LogIn() == "", "a player who is sent away may come back: " + gone);
        await Until(() => Game().OtherPlayers.Any(), "the player", 10);
        await Sent("/suspend Second 2h cool down");
        string no = await LogIn();
        Check(gone.Contains("suspended") && no.Contains("another 2 hours") && no.Contains("Cool down"), "a suspended one may not, and is told for how long: " + no);
        Game().ChatInput("/warn Second be kind");
        Game().ChatInput("/unsuspend Second");
        await Wait(.5);
        told.Clear();
        Check(await LogIn() == "", "until it is lifted");
        await Until(() => told.Any(t => t.Contains("be kind")), "the warning from meanwhile", 10);
        Check(true, "and then reads the warning from meanwhile");
        await Sent("/ban Second enough");
        no = await LogIn();
        Check(gone != "" && no != "", "a banned one is kept out: " + no);
        Game().ChatInput("/unban Second");
        await Wait(.5);
        Check(await LogIn() == "", "until that is lifted too");
        Game().ChatInput("/gmhistory Second");
        await Until(() => Shows("be kind") && Shows("enough"), "the history", 5);
        string log = File.ReadAllText(Path.Combine(files, "gmlog.txt"));
        Check(new[] { "mutes", "freezes", "gives to", "suspends", "bans", "unbans", "warns", "revive" }.Count(log.Contains) >= 7, "all of it is written down");

        // The host's page.
        var address = new System.Text.RegularExpressions.Regex(@"http://127\.0\.0\.1:\d+").Match(Page());
        Check(address.Success, "the server says where its page is");
        if (!address.Success) return;
        using var web = new System.Net.Http.HttpClient(new System.Net.Http.SocketsHttpHandler { UseProxy = false });
        async Task<string> Post(string path, string words)
        {
            using var ask = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Post, address.Value + path) { Content = new System.Net.Http.StringContent(System.Text.Json.JsonSerializer.Serialize(words)) };
            ask.Headers.Add("Origin", address.Value);
            using var answer = await web.SendAsync(ask);
            return await answer.Content.ReadAsStringAsync();
        }
        string state = await Post("/staff", "Second senior");
        Check(state.Contains("Second is now a Senior Guide") && state.Contains("\"rank\":\"Senior Guide\""), "the host appoints on the page as well");
        state = await Post("/petition", "2 close thank you");
        Check(state.Contains("Petition 2 is closed"), "and answers petitions there");
        if (OS.GetEnvironment("CAMP_CHECK_GMS_PAGE") is { Length: > 0 } wait) { GD.Print("ONLINE      page " + address.Value); await Wait(wait.ToFloat()); }
        friend.Close();
    }
}

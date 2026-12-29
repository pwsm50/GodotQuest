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

    /// <summary>New chat windows with ready filters: what moves there, where they open, what comes back, and that they are saved.</summary>
    private static async Task Windows(GameplaySession game, Action<bool, string> check, Func<double, Task> wait, Func<Task> picture)
    {
        var chat = game.Chat;
        string file = Path.Combine(Directory.CreateTempSubdirectory("CampCheck-windows-").FullName, "layout.json");
        chat.LoadLayout(file);
        async Task Pick(int window, string button, string item)
        {
            ((Button)chat.PanelsForTest[window].FindChild(button, owned: false)).EmitSignal(BaseButton.SignalName.Pressed);
            var menu = chat.MenuForTest;
            int at = Enumerable.Range(0, menu.ItemCount).First(i => menu.GetItemText(i) == item);
            menu.EmitSignal(PopupMenu.SignalName.IdPressed, menu.GetItemId(at));
            menu.Hide();
            await wait(.1);
        }
        void Write(string mark) { foreach (var kind in Enum.GetValues<UI.ChatKind>()) chat.Write(kind, $"{mark}-{kind}.", DateTimeOffset.Now); }
        bool Shows(int window, string text) => chat.FeedForTest(window).Contains(text);
        int start = chat.WindowCount;
        Write("old");
        await Pick(0, "New", "Combat");
        int combat = start;
        Write("new");
        check(chat.WindowCount == start + 1 && Shows(combat, "old-Combat.") && Shows(combat, "new-Combat.") && !Shows(combat, "new-Say.") && !Shows(0, "Combat.") && Shows(0, "new-System."), "a Combat window takes the lines of the fight out of the first one, also the old ones");
        foreach (string title in new[] { "Talk", "Group and raid", "Loot and quests", "System" }) await Pick(0, "New", title);
        Write("late");
        var missing = Enum.GetValues<UI.ChatKind>().Where(k => Enumerable.Range(0, chat.WindowCount).Count(w => Shows(w, $"late-{k}.")) != (k is UI.ChatKind.System or UI.ChatKind.Reports ? 2 : 1)).ToList();
        check(chat.WindowCount == start + 5 && missing.Count == 0, $"with all of them each kind of line is in one window, and the first keeps the last of its own {string.Join(", ", missing)}");
        var places = chat.PanelsForTest.Select(p => p.GetRect()).ToList();
        var bar = game.ActionBar.SlotButtonForTest(0).GetParent<Control>();
        check(!places.Where((a, i) => places.Skip(i + 1).Append(bar.GetRect()).Any(b => a.Intersects(b))).Any(), "no chat window covers another or the hotbar");
        await picture();
        chat.LoadLayout(file);
        await wait(.1);
        check(chat.WindowCount == start + 5 && Shows(combat, "late-Combat.") && !Shows(combat, "late-Loot."), "they are saved");
        while (chat.WindowCount > combat + 1) await Pick(combat + 1, "Filters", "Close window");
        check(Shows(0, "late-Say.") && Shows(0, "late-Loot.") && Shows(0, "late-System.") && !Shows(0, "late-Combat."), "closing one gives its lines back");
        await Pick(combat, "Filters", "Combat");
        await Pick(combat, "Filters", "Close window");
        check(chat.WindowCount == start && !Shows(0, "late-Combat."), "but not what was hidden in it");
        await Pick(0, "Filters", "Combat");
        game.ChatInput("/newchat combat");
        check(chat.WindowCount == start + 1 && Shows(combat, "late-Combat.") && !Shows(0, "late-Combat."), "/newchat Combat does the same");
        await Pick(combat, "Filters", "Close window");
        check(Shows(0, "late-Combat."), "and everything is as before");
        File.Delete(file);
        await Tidy(game, check, wait, file, Pick, picture);
        await Colored(game, check, wait, file, picture);
        await LookChecks.Run(game, check, wait, picture);
        while (chat.WindowCount > start) await Pick(chat.WindowCount - 1, "Filters", "Close window");
        File.Delete(file);
    }

    /// <summary>The colors in the settings: every kind has one, a change reaches the lines, is saved, belongs to the character and can be taken back.</summary>
    private static async Task Colored(GameplaySession game, Action<bool, string> check, Func<double, Task> wait, string file, Func<Task> picture)
    {
        var chat = game.Chat;
        var menu = game.Escape;
        chat.Reread(file);
        chat.Write(UI.ChatKind.Combat, "A colored line.", DateTimeOffset.Now);
        menu.OpenOptions();
        menu.SelectTab("chat");
        await wait(.1);
        var names = Enum.GetNames<UI.ChatKind>().Append("Item links").ToList();
        check(names.All(n => menu.ChatColorForTest(n) is var row && row.Picker.IsVisibleInTree() && row.Default.Disabled && row.Picker.Color == chat.ColorOf(n)) && menu.AllChatColorsForTest.Disabled, $"each of {names.Count} kinds of chat has a color in the settings");
        void Choose(string name, Color color)
        {
            var picker = menu.ChatColorForTest(name).Picker;
            picker.Color = color;
            picker.EmitSignal(ColorPickerButton.SignalName.ColorChanged, color);
            picker.EmitSignal(ColorPickerButton.SignalName.PopupClosed);
        }
        var (combat, own, other) = (chat.ColorOf("Combat"), new Color("12ab34"), new Color("3456ff"));
        Choose("Combat", own);
        Choose("Tell", other);
        check(chat.LineColorForTest(0, "A colored line.") == own && menu.ChatColorForTest("Combat").Sample.GetThemeColor("font_color") == own && !menu.ChatColorForTest("Combat").Default.Disabled && menu.ChatColorForTest("Say").Default.Disabled, "a chosen color is in the chat at once, also on older lines");
        // With the window to pick a color.
        menu.ChatColorForTest("Combat").Picker.EmitSignal(BaseButton.SignalName.Pressed);
        await wait(.2);
        await picture();
        string elsewhere = file + ".other";
        chat.Reread(elsewhere);
        check(!chat.HasOwnColor("Combat") && chat.LineColorForTest(0, "A colored line.") != own, "another character keeps its own colors");
        chat.Reread(file);
        await wait(.1);
        check(chat.ColorOf("Combat") == own && chat.ColorOf("Tell") == other && !chat.HasOwnColor("Say"), "the colors are saved");
        menu.OpenOptions();
        menu.ChatColorForTest("Combat").Default.EmitSignal(BaseButton.SignalName.Pressed);
        chat.Write(UI.ChatKind.Combat, "A line as before.", DateTimeOffset.Now);
        check(chat.LineColorForTest(0, "A line as before.") == combat && chat.ColorOf("Tell") == other, "Default brings back the color of one kind");
        menu.AllChatColorsForTest.EmitSignal(BaseButton.SignalName.Pressed);
        chat.Reread(file);
        check(names.All(n => !chat.HasOwnColor(n)), "and Reset All Colors those of all");
        menu.Close();
        chat.Reread(elsewhere);
        chat.LoadLayout(file);
        await wait(.1);
        File.Delete(file);
    }

    /// <summary>Hiding lines, how much a window shows, repeats and tabs.</summary>
    private static async Task Tidy(GameplaySession game, Action<bool, string> check, Func<double, Task> wait, string file, Func<int, string, string, Task> pick, Func<Task> picture)
    {
        var chat = game.Chat;
        void Write(UI.ChatKind kind, params string[] lines) { foreach (string line in lines) chat.Write(kind, line, DateTimeOffset.Now); }
        int Count(int window, string text) => chat.FeedForTest(window).Split(text).Length - 1;
        // A real click on the line, then the item of the menu that it opens.
        async Task On(int window, string line, string item)
        {
            await wait(.15);
            var at = chat.SpotForTest(window, line) ?? throw new InvalidOperationException("no line " + line);
            foreach (bool down in new[] { true, false })
                game.GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Right, Pressed = down, Position = at, GlobalPosition = at }, true);
            await wait(.1);
            var menu = chat.MenuForTest;
            int found = Enumerable.Range(0, menu.ItemCount).FirstOrDefault(i => menu.GetItemText(i) == item, -1);
            if (found < 0) throw new InvalidOperationException($"no \"{item}\" in the menu: {string.Join(", ", Enumerable.Range(0, menu.ItemCount).Select(menu.GetItemText))}");
            menu.EmitSignal(PopupMenu.SignalName.IdPressed, menu.GetItemId(found));
            menu.Hide();
            await wait(.1);
        }
        async Task Drag(Vector2 from, Vector2 to)
        {
            void Send(InputEventMouse e, Vector2 at) { e.Position = e.GlobalPosition = game.GetViewport().GetFinalTransform() * at; Input.ParseInputEvent(e); Input.FlushBufferedEvents(); }
            Send(new InputEventMouseMotion(), from);
            await wait(.3);
            await wait(.1);
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, from);
            for (int i = 1; i <= 6; i++)
            {
                await wait(.12);
                Send(new InputEventMouseMotion { ButtonMask = MouseButtonMask.Left }, from.Lerp(to, i / 6f));
            }
            await wait(.05);
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false }, to);
            await wait(.1);
        }
        string foe = game.Content.Npcs[0].Name;

        game.ChatInput("/clear");
        Write(UI.ChatKind.System, "You sit down and rest.", "Auto-attack off.", $"Attacking {foe}!", "A plain line.");
        Write(UI.ChatKind.Combat, "A guard tries to hit a rat, but misses!", $"1H Slash missed {foe}.");
        Write(UI.ChatKind.Say, "Somebody says, 'You sit down and rest.'");
        string feed = chat.FeedForTest(0);
        check(Count(0, "You sit down") == 1 && !feed.Contains("Auto-attack") && !feed.Contains("Attacking") && !feed.Contains("but misses") && feed.Contains("A plain line") && feed.Contains("1H Slash missed"), "routine lines are left out from the start");
        await pick(0, "Filters", "Everything");
        feed = chat.FeedForTest(0);
        check(Count(0, "You sit down") == 2 && feed.Contains("Auto-attack") && feed.Contains("but misses"), "Everything shows them, also the old ones");
        await pick(0, "Filters", "Quiet");
        Write(UI.ChatKind.Combat, $"Lifetap - 12 damage to {foe}", "Your target is too far away.", $"{foe} dies! You gain 40 experience.", "Root fades.");
        feed = chat.FeedForTest(0);
        check(!feed.Contains("damage") && !feed.Contains("1H Slash missed") && !feed.Contains("too far") && feed.Contains("You gain 40") && feed.Contains("Root fades") && feed.Contains("A plain line"), "Quiet leaves out the single blows and what did not work");
        await pick(0, "Filters", "Normal");

        game.ChatInput("/clear");
        for (int i = 0; i < 3; i++) Write(UI.ChatKind.Combat, "Your target is too far away, get closer!", $"1H Slash missed {foe}.");
        Write(UI.ChatKind.Combat, $"Lifetap - 12 damage to {foe}", $"Lifetap - 7 damage to {foe}", $"Lifetap - 12 damage to {foe}", $"Lifetap - 12 damage to {foe}");
        Write(UI.ChatKind.Say, "Hello", "Who?", "Hello");
        feed = chat.FeedForTest(0);
        check(Count(0, "get closer!") == 1 && feed.Contains("get closer!  (×3)") && feed.Contains($"missed {foe}.  (×3)") && Count(0, "- 12 damage") == 2 && feed.Contains($"- 12 damage to {foe}  (×2)") && Count(0, "Hello") == 2
            && feed.TrimEnd().Split('\n').Length == 8, "the same line again counts on, and talk and blows keep their order: " + feed.Replace('\n', '|'));

        game.ChatInput("/clear");
        Write(UI.ChatKind.System, "Bravely Bold has come online.", "Your Strength is 12 now.", "Something else.");
        await On(0, "has come online", "Hide lines like this");
        Write(UI.ChatKind.System, "Kessa has come online.", "Sir Robin has come online.", $"{game.Character.Name} has come online.", "Kessa has gone offline.");
        feed = chat.FeedForTest(0);
        check(!feed.Contains("come online") && feed.Contains("gone offline") && feed.Contains("Something else"), "a click on a line hides all like it, whatever the name");
        await On(0, "Strength is", "Hide lines like this");
        Write(UI.ChatKind.System, "Your Wisdom is 9 now.");
        check(!chat.FeedForTest(0).Contains("Wisdom"), "and whatever the number");
        chat.LoadLayout(file);
        await wait(.1);
        check(!chat.FeedForTest(0).Contains("come online"), "hidden lines are saved");
        await On(0, "Something else", "Hidden lines");
        await wait(.2);
        var list = chat.MenuForTest;
        check(list.ItemCount == 2 && list.GetItemText(0) == "Bravely Bold has come online.", "the list has one of each");
        foreach (int i in new[] { 0, 1 }) list.EmitSignal(PopupMenu.SignalName.IdPressed, list.GetItemId(i));
        list.Hide();
        check(Count(0, "come online") >= 4 && chat.FeedForTest(0).Contains("Wisdom"), "and brings them back");

        game.ChatInput("/clear");
        Write(UI.ChatKind.Combat, $"Chords of Dissonance - 13 damage to {foe}", $"1H Slash - 5 damage to {foe}");
        await On(0, "Chords of", "Hide lines like this");
        Write(UI.ChatKind.Combat, "Chords of Dissonance - 14 damage to a rat");
        feed = chat.FeedForTest(0);
        check(!feed.Contains("Chords of") && feed.Contains("1H Slash - 5"), "of blows, only those of the same spell");
        check(feed.Contains("[Combat] 1H Slash"), "a label tells the kind of a line");
        await pick(0, "Filters", "Show labels");
        check(chat.FeedForTest(0) is var bare && !bare.Contains("[Combat]") && bare.Contains("1H Slash - 5"), "labels can be hidden");
        chat.LoadLayout(file);
        await wait(.1);
        check(!chat.FeedForTest(0).Contains("[Combat]") && chat.FeedForTest(0).Contains("1H Slash - 5"), "that is saved");
        await pick(0, "Filters", "Show labels");
        game.ChatInput("/clear");
        Write(UI.ChatKind.System, "Something else.");

        int first = chat.WindowCount;
        Write(UI.ChatKind.Loot, "You loot a stick.");
        await On(0, "loot a stick", "Move Loot to its own window");
        Write(UI.ChatKind.Quest, "A task is done.");
        await On(0, "A task", $"Move Quest to \"Loot\"");
        check(chat.WindowCount == first + 1 && chat.FeedForTest(first).Contains("a stick") && chat.FeedForTest(first).Contains("A task") && !chat.FeedForTest(0).Contains("a stick") && !chat.FeedForTest(0).Contains("A task"), "a line's kind moves to its own window, or to another one");
        await On(0, "Something else", "Hide System here");
        check(!chat.FeedForTest(0).Contains("Something else"), "or goes from this window");
        await pick(0, "Filters", "System");

        await pick(0, "New", "Combat");
        int combat = first + 1;
        chat.DropForTest(first, 0);
        await Drag(chat.PanelsForTest[combat].GlobalPosition + new Vector2(30, 16), chat.PanelsForTest[first].GetGlobalRect().GetCenter());
        var panels = chat.PanelsForTest;
        check(chat.TabsForTest(combat).Split('|').Length == 3 && panels[combat].Visible && !panels[0].Visible && !panels[first].Visible && panels[0].GetRect() == panels[combat].GetRect(), "windows dropped on another are tabs of one place");
        Write(UI.ChatKind.Loot, "You loot a stone.");
        check(chat.TabsForTest(combat).Split('|').Count(t => t.EndsWith('*')) == 1, "a tab is marked when something new comes in");
        await wait(.2);
        await picture();
        chat.LoadLayout(file);
        await wait(.1);
        panels = chat.PanelsForTest;
        check(panels.Count(p => p.Visible) == 1 + first - 1 && chat.TabsForTest(combat).Split('|').Length == 3, "tabs are saved");
        ((Button)panels[combat].FindChildren("*", "Button", true, false).First(b => ((Button)b).Text == "Loot")).EmitSignal(BaseButton.SignalName.Pressed);
        await wait(.1);
        check(panels[first].Visible && !panels[combat].Visible && !chat.TabsForTest(first).Contains('*'), "a click brings a tab to the front");
        var tab = (Button)panels[first].FindChildren("*", "Button", true, false).First(b => ((Button)b).Text == "Combat");
        var away = game.GetViewport().GetVisibleRect().Size * new Vector2(.6f, .3f);
        await Drag(tab.GetGlobalRect().GetCenter(), away);
        check(panels[combat].GetGlobalRect().HasPoint(away), "a tab is pulled out under the pointer");
        check(panels[combat].Visible && panels[first].Visible && chat.TabsForTest(combat) == "" && chat.TabsForTest(first).Split('|').Length == 2, "and a tab comes out again");
        await pick(first, "Filters", "Close window");
        check(chat.PanelsForTest[0].Visible && chat.TabsForTest(0) == "" && chat.FeedForTest(0).Contains("a stone"), "closing the front tab shows the one behind it");
        await pick(first, "Filters", "Close window");
        check(chat.WindowCount == first && chat.FeedForTest(0).Contains("Something else"), "and all is in one window again");
    }

    internal static async Task Alone(GameplaySession game, WorldSession world, Action<bool, string> Check, Func<double, Task> Wait, Func<string, Task> Picture)
    {
        bool Said(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        Once(game, Check);
        await Windows(game, Check, Wait, () => Picture("chat-windows"));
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
        await Windows(game, Check, Wait, () => Picture("chat-windows", .4));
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

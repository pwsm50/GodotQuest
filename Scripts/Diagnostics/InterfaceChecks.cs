using CampCheck.Game;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Volumes, brightness, chat text size, the keys for targets and the help window: CAMP_CHECK_CONTROLS_ONLY=1 alone, CAMP_CHECK_ONLINE_ONLY=social on a server.</summary>
internal static class InterfaceChecks
{
    internal static async Task Alone(GameplaySession game, WorldSession world, Func<Key, Task> tap, Action<bool, string> Check, Func<string, Task> picture)
    {
        Volumes(game, Check);
        await Gear(game, tap, Check, picture);
        game.Escape.Open();
        await picture("menu");
        game.Escape.OpenOptions();
        foreach (string tab in new[] { "graphics", "audio", "chat" })
        {
            game.Escape.SelectTab(tab);
            await picture("settings-" + tab);
        }
        game.Escape.Close();
        await Brightness(game, world, Check);
        await ChatText(game, Check, picture);
        await Targets(game, tap, Check);
        await Help(game, tap, Check, picture);
        await MacroKey(game, tap, Check);
        await Search(game, tap, Check, picture);
    }

    /// <summary>The options button, with the pointer: it opens the menu and leaves the target and open windows alone.</summary>
    private static async Task Gear(GameplaySession game, Func<Key, Task> tap, Action<bool, string> Check, Func<string, Task> picture)
    {
        var view = game.GetViewport();
        var gear = game.World.Hud.Options;
        async Task Frames() { for (int i = 0; i < 2; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Move(Vector2 at, bool held) { view.PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at, ButtonMask = held ? MouseButtonMask.Left : 0 }, true); await Frames(); }
        async Task Press(Vector2 at, bool down) { view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true); await Frames(); }
        await Frames();
        var rect = gear.GetGlobalRect();
        var over = game.World.Hud.GetEditablePanels().Where(p => p.Control != gear && p.Id != "hud_info" && p.Control.IsVisibleInTree() && p.Control.GetGlobalRect().Intersects(rect)).Select(p => p.Id).ToArray();
        Check(gear.IsVisibleInTree() && view.GetVisibleRect().Encloses(rect) && over.Length == 0, $"the options button is on the screen and covers nothing  {rect} {string.Join(", ", over)}");
        game.SelectTarget(null, self: true);
        game.Journal.Toggle();
        await Move(rect.GetCenter(), false);
        await picture("options-button");
        await Press(rect.GetCenter(), true);
        await Press(rect.GetCenter(), false);
        Check(game.Escape.IsOpen && !game.Escape.IsOptionsOpen, "a click on it opens the menu at once");
        Check(game.TargetingSelf && game.Journal.IsOpen, "the target and the open window stay");
        await tap(Key.Escape);
        Check(!game.Escape.IsOpen && game.TargetingSelf && game.Journal.IsOpen, "one Escape leads back to the game");
        game.Journal.Toggle();
        game.SelectTarget(null);
        await Move(rect.GetCenter(), false);
        await Press(rect.GetCenter(), true);
        await Move(rect.GetCenter() - new Vector2(100, 80), true);
        await Move(rect.GetCenter() - new Vector2(200, 160), true);
        await Press(rect.GetCenter() - new Vector2(200, 160), false);
        Check(!game.Escape.IsOpen && gear.GetGlobalRect().Position.DistanceTo(rect.Position - new Vector2(200, 160)) < 12, "dragging moves it and opens nothing");
        FloatingPanel.Of(gear)!.Reset();
        Check(gear.GetGlobalRect().Position.DistanceTo(rect.Position) < 12, "a reset puts it back in its corner");
        await Move(new Vector2(10, 10), false);
    }

    private static async Task MacroKey(GameplaySession game, Func<Key, Task> tap, Action<bool, string> Check)
    {
        Check(KeyBindings.All.SelectMany(e => new[] { e.First, e.Second }).Where(c => !c.IsNone).GroupBy(c => c).All(g => g.Count() == 1), "no two actions start with the same key");
        await tap(Key.L);
        Check(game.MacroEditor.Visible, "L opens the macros");
        await tap(Key.L);
        Check(!game.MacroEditor.Visible, "L closes them");
        await tap(Key.L);
        game.MacroEditor.ScriptForTest.GrabFocus();
        await tap(Key.L);
        Check(game.MacroEditor.Visible, "L in the text of a macro does not close the window");
        game.MacroEditor.Close();
        // Somebody who already uses L for something else keeps it there.
        var saved = new ConfigFile();
        saved.SetValue("keys", nameof(GameAction.Journal), new[] { "L", "" });
        KeyBindings.Load(saved);
        Check(KeyBindings.Get(GameAction.Journal, 0).Key == Key.L && KeyBindings.Get(GameAction.Macros, 0).IsNone, "an L given to another action before the update stays there");
        KeyBindings.Reset();
    }

    private static async Task Search(GameplaySession game, Func<Key, Task> tap, Action<bool, string> Check, Func<string, Task> picture)
    {
        var menu = game.Escape;
        menu.OpenOptions();
        menu.SelectTab("controls");
        int all = menu.ActionsShownForTest.Count();
        var field = menu.KeySearchForTest;
        async Task<GameAction[]> Find(string text)
        {
            field.Text = text;
            field.EmitSignal(LineEdit.SignalName.TextChanged, text);
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            return menu.ActionsShownForTest.ToArray();
        }
        async Task Finds(string text, params GameAction[] wanted)
        {
            var got = await Find(text);
            Check(got.Order().SequenceEqual(wanted.Order()), $"searching \"{text}\" finds {(got.Length == 0 ? "nothing" : string.Join(", ", got))}");
        }
        Check(all == KeyBindings.All.Length, $"all {all} actions show without a search");
        await Finds("l", GameAction.Macros);
        await Finds("macro", GameAction.Macros);
        await Finds("F1", GameAction.TargetSelf);
        await Finds("page up", GameAction.PreviousHotbar);
        await Finds("left strafe", GameAction.StrafeLeft, GameAction.TurnLeft);
        await Finds("-", GameAction.Slot11);
        await Finds("zoom");
        await picture("controls-search-mouse");
        await Finds("b", GameAction.Bags);
        await Finds(";");
        await picture("controls-search-none");
        KeyBindings.Bind(GameAction.CharacterSheet, 1, new KeyChord(Key.E, Ctrl: true));
        await Finds("ctrl", GameAction.CharacterSheet, GameAction.StrafeHold);
        await Finds("ctrl e", GameAction.CharacterSheet);
        await Finds("journal", GameAction.Journal);
        menu.KeyButtonForTest(GameAction.Journal, 0).EmitSignal(BaseButton.SignalName.Pressed);
        await tap(Key.Semicolon);
        Check(KeyBindings.Get(GameAction.Journal, 0).Key == Key.Semicolon && menu.ActionsShownForTest.SequenceEqual([GameAction.Journal]), "a key found by a search can be changed there");
        await Finds(";", GameAction.Journal);
        KeyBindings.Reset();
        // Typed with real keys.
        await Find("");
        field.GrabFocus();
        await tap(Key.J);
        Check(!game.Journal.IsOpen && menu.IsOptionsOpen, "typing in the search does nothing in the game");
        await Find("target");
        await picture("controls-search");
        await tap(Key.Escape);
        Check(menu.IsOptionsOpen && field.Text == "" && !field.HasFocus() && menu.ActionsShownForTest.Count() == all, "Escape empties the search and stays in the menu");
        await tap(Key.Escape);
        Check(!menu.IsOptionsOpen, "the next Escape leaves the settings");
        await Find("target");
        menu.OpenOptions();
        Check(field.Text == "" && menu.ActionsShownForTest.Count() == all, "the search is empty when the settings open again");
        menu.Close();
    }

    private static void Volumes(GameplaySession game, Action<bool, string> Check)
    {
        static float Loud(string bus) => Mathf.DbToLinear(AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex(bus)));
        var menu = game.Escape;
        menu.OpenOptions();
        (menu.MusicVolumeForTest.Value, menu.CombatVolumeForTest.Value) = (40, 0);
        int combat = AudioServer.GetBusIndex(GameSettings.CombatBus);
        Check(MathF.Abs(Loud(GameSettings.MusicBus) - .4f) < .01f && AudioServer.IsBusMute(combat), "music plays at 40% and combat is silent");
        Check(MathF.Abs(Loud(GameSettings.EnvironmentBus) - 1f) < .01f && MathF.Abs(Loud("Master") - 1f) < .01f, "the other volumes stay");
        Check(new GameSettings() is { MusicVolumePercent: 40, CombatVolumePercent: 0 }, "both are saved");
        if (game.GetTree().Root.GetNodeOrNull<ZonePlayer>("ZonePlayer") is { } music) Check(music.Bus == GameSettings.MusicBus, "the zone's music follows its own volume");
        (menu.MusicVolumeForTest.Value, menu.CombatVolumeForTest.Value) = (100, 100);
        Check(!AudioServer.IsBusMute(combat), "and combat can be heard again");
        // Settings from before music had its own volume.
        var old = new ConfigFile();
        old.Load(GameSettings.ConfigPath);
        old.SetValue("settings", "environment_volume_percent", 30);
        old.EraseSectionKey("settings", "music_volume_percent");
        old.Save(GameSettings.ConfigPath);
        Check(new GameSettings() is { MusicVolumePercent: 30, CombatVolumePercent: 100 }, "after the update, music is as loud as it was");
        game.Settings.Save();
        menu.Close();
    }

    private static async Task Brightness(GameplaySession game, WorldSession world, Action<bool, string> Check)
    {
        float usual = world.Sky.ExposureForTest;
        async Task<float> Light(int percent)
        {
            game.Escape.BrightnessForTest.Value = percent;
            for (int i = 0; i < 4; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            if (DisplayServer.GetName() == "headless") return world.Sky.ExposureForTest;
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = game.GetViewport().GetTexture().GetImage();
            // The middle of the world, away from the windows.
            using var middle = image.GetRegion(new Rect2I(image.GetWidth() * 2 / 5, image.GetHeight() * 2 / 5, image.GetWidth() / 5, image.GetHeight() / 5));
            middle.Resize(1, 1, Image.Interpolation.Trilinear);
            return middle.GetPixel(0, 0).Luminance;
        }
        var (dark, normal, bright) = (await Light(50), await Light(100), await Light(150));
        Check(dark < normal * .8f && bright > normal * 1.1f, $"the slider makes the world darker and lighter ({dark:0.00}, {normal:0.00}, {bright:0.00})");
        await Light(100);
        Check(MathF.Abs(world.Sky.ExposureForTest - usual) < .001f, "100% looks as before");
    }

    private static async Task ChatText(GameplaySession game, Action<bool, string> Check, Func<string, Task> picture)
    {
        var slider = game.Escape.ChatTextForTest;
        game.ChatInput("/newchat Second");
        foreach (int size in new[] { 28, 10, 20 })
        {
            slider.Value = size;
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(game.Chat.PanelsForTest.Count > 1 && game.Chat.PanelsForTest.All(p =>
            {
                var (feed, line) = (p.GetChildren().OfType<RichTextLabel>().Single(), p.GetChildren().OfType<LineEdit>().Single());
                return feed.GetThemeFontSize("normal_font_size") == size && line.GetThemeFontSize("font_size") == size && feed.Size.Y > 30f
                    && feed.Position.Y + feed.Size.Y <= line.Position.Y && line.Position.Y + line.Size.Y <= p.Size.Y;
            }), $"text of size {size} in every chat window, and all of it fits ({string.Join(", ", game.Chat.PanelsForTest.Select(p => p.GetChildren().OfType<LineEdit>().Single().Size.Y))})");
            if (size != 10) await picture("chat-text-" + size);
        }
        Check(new GameSettings().ChatTextSize == 20, "the size is saved");
        slider.Value = GameSettings.DefaultChatTextSize;
    }

    private static async Task Targets(GameplaySession game, Func<Key, Task> tap, Action<bool, string> Check)
    {
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        game.SelectTarget(null);
        await tap(Key.F2);
        Check(game.Target == null && !game.TargetingSelf, "F2 does nothing without a group");
        game.ChatInput("/bot 5 basic 6");
        for (int i = 0; i < 80 && game.TestPlayers.Count() < 5; i++) await Wait(.1);
        foreach (var (_, state) in game.TestPlayers) game.Parties.Invite(game.Character, state);
        var others = game.Parties.Own?.Members.Where(m => m != game.Character).ToList() ?? [];
        var bodies = game.TestPlayers.ToDictionary(t => t.State, t => t.Actor);
        bool all = others.Count == 5;
        for (int i = 0; i < Math.Min(5, others.Count); i++)
        {
            await tap(Key.F2 + i);
            all &= game.Target == bodies[others[i]];
        }
        Check(all, $"F2 to F{others.Count + 1} target the {others.Count} others in the order of the group window");
        await tap(Key.F1);
        await tap(Key.F2);
        await tap(Key.T);
        Check(game.TargetingSelf, "T goes back to the target before");
        await tap(Key.T);
        Check(game.Target == bodies[others[0]], "and again swaps the two");
        await tap(Key.F10);
        var villager = game.Target;
        Check(villager != null && (!villager.Def.IsAttackable || villager.Def.IsPeacefulGuard), $"F10 targets a villager ({villager?.Name})");
        await tap(Key.F10);
        Check(game.Target != null && game.Target != villager, $"and again the next one ({game.Target?.Name})");
        game.SelectTarget(null);
        await tap(Key.F7);
        var at = game.World.Player!.GlobalPosition;
        float Far(CampCheck.Game.Content.SpawnedNpc n) => new Vector2(n.WorldX - at.X, n.WorldZ - at.Z).Length();
        Check(game.Target != null && bodies.Values.All(b => Far(b) > Far(game.Target) - 1f), $"F7 targets the nearest player ({game.Target?.Name})");
        game.ChatInput("/bot clear");
        await Wait(.5);
        await tap(Key.T);
        Check(game.Target == null || !bodies.ContainsValue(game.Target), "nobody who has left is targeted again");
        if (game.Parties.Own != null) game.ChatInput("/leave");
        game.SelectTarget(null);
    }

    private static async Task Help(GameplaySession game, Func<Key, Task> tap, Action<bool, string> Check, Func<string, Task> picture)
    {
        var help = game.HelpPanel;
        await tap(Key.F11);
        Check(help.Visible && help.RowsForTest.Any(r => r.Contains(KeyBindings.Name(GameAction.SpellBook))), "F11 opens the first steps, with the keys as they are now");
        await picture("help-steps");
        help.Open(HelpWindow.Page.Keys);
        Check(KeyBindings.All.All(e => help.RowsForTest.Any(r => r.EndsWith(e.Name))), $"all {KeyBindings.All.Length} actions are listed with their keys");
        KeyBindings.Bind(GameAction.Guild, 0, new KeyChord(Key.Y));
        Check(help.RowsForTest.Contains("Y Guild"), "a changed key shows at once");
        await picture("help-keys");
        await tap(Key.Escape);
        Check(!help.Visible && !game.Escape.IsOpen, "Escape closes it");
        game.ChatInput("/help");
        Check(help.Visible && help.RowsForTest.Any(r => r.StartsWith("/follow ")) && help.RowsForTest.Any(r => r.Contains("/wave")), "/help lists the commands");
        await picture("help-commands");
        await tap(Key.F11);
        Check(!help.Visible, "F11 closes it");
    }

    /// <summary>With one other player in the group.</summary>
    internal static async Task Online(GameplaySession game, CampCheck.Game.Content.SpawnedNpc other, Action<bool, string> Check)
    {
        async Task Tap(Key key)
        {
            foreach (bool down in new[] { true, false })
            {
                Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = down });
                Input.FlushBufferedEvents();
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        await Tap(Key.F1);
        await Tap(Key.F2);
        Check(game.Target == other, "F2 targets the friend in the group");
        await Tap(Key.T);
        Check(game.TargetingSelf, "T goes back");
        await Tap(Key.F7);
        Check(game.Target == other, "F7 targets the nearest player");
        game.SelectTarget(null);
        other.Unseen = true;
        await Tap(Key.F7);
        Check(game.Target != other, "F7 does not find somebody invisible");
        await Tap(Key.F2);
        Check(game.Target == other, "but F2 does, in the group");
        other.Unseen = false;
        await Tap(Key.F3);
        Check(game.Target == other, "F3 changes nothing with two in the group");
        Volumes(game, Check);
        await Gear(game, Tap, Check, _ => Task.CompletedTask);
        await MacroKey(game, Tap, Check);
        await Search(game, Tap, Check, _ => Task.CompletedTask);
        game.Escape.ChatTextForTest.Value = 20;
        Check(game.Chat.TextSize == 20, "the chat text size works on a server");
        game.Escape.ChatTextForTest.Value = GameSettings.DefaultChatTextSize;
    }
}

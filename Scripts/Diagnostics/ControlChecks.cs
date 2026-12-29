using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Changes keys through the menu with real key events and tries them. CAMP_CHECK_CONTROLS_ONLY=1 with --self-test.</summary>
internal static class ControlChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, Task> picture)
    {
        if (OS.GetEnvironment("CAMP_CHECK_GMS_PICTURES") == "1") { await GmChecks.Pictures(game, picture); return true; }
        int bad = 0;
        void Check(bool ok, string what)
        {
            if (!ok) bad++;
            GD.Print($"CONTROLS {(ok ? "ok  " : "FAIL")} {what}");
        }
        var tree = game.GetTree();
        async Task Frames(int count) { for (int i = 0; i < count; i++) await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame); }
        async Task Send(Key key, bool pressed, bool ctrl = false, bool shift = false, long unicode = 0)
        {
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = pressed, CtrlPressed = ctrl, ShiftPressed = shift, Unicode = unicode });
            Input.FlushBufferedEvents();
            await Frames(1);
        }
        async Task Tap(Key key, bool ctrl = false, bool shift = false, long unicode = 0) { await Send(key, true, ctrl, shift, unicode); await Send(key, false, ctrl, shift); }
        async Task Mouse(MouseButton button, bool pressed) { Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = button, Pressed = pressed, Position = new(1700, 300), GlobalPosition = new(1700, 300) }); Input.FlushBufferedEvents(); await Frames(1); }
        var menu = game.Escape;
        async Task Rebind(GameAction action, int choice, Key key, bool ctrl = false)
        {
            menu.OpenOptions();
            menu.SelectTab("controls");
            menu.KeyButtonForTest(action, choice).EmitSignal(BaseButton.SignalName.Pressed);
            if (ctrl) await Send(Key.Ctrl, true, true);
            await Tap(key, ctrl);
            if (ctrl) await Send(Key.Ctrl, false);
        }

        KeyBindings.Reset();
        await Tap(Key.J);
        Check(game.Journal.IsOpen, "J opens the journal");
        await Tap(Key.J);
        await Send(Key.Shift, true, shift: true);
        await Tap(Key.J, shift: true);
        await Send(Key.Shift, false);
        Check(game.Journal.IsOpen, "J opens it while Shift is held to walk");
        await Tap(Key.J);
        var pack = game.Character.Inventory;
        var whole = pack.Root;
        pack.Root = new() { Slots = [Inventory.Create("field_pouch"), Inventory.Create("field_pouch"), null] };
        await Tap(Key.B);
        Check(game.Sheet.BagWindows.Count == 2, "B opens all bags");
        await Tap(Key.B);
        Check(game.Sheet.BagWindows.Count == 0, "and closes them");
        pack.Root = whole;
        game.Sheet.UpdateBag();
        await Tap(Key.G);
        Check(game.GuildPanel.Visible, "G opens the guild window");
        await Tap(Key.Escape);
        Check(!game.GuildPanel.Visible, "Escape closes it");
        await Tap(Key.Key7, shift: true, unicode: '/');
        Check(game.GetViewport().GuiGetFocusOwner() is LineEdit { Text: "/" }, "a slash above the 7 starts a command");
        await Tap(Key.Escape);
        await Tap(Key.Escape);
        if (menu.IsOpen) menu.Close();

        menu.OpenOptions();
        menu.SelectTab("controls");
        await Frames(3);
        await picture("controls");
        await Rebind(GameAction.Journal, 0, Key.E);
        Check(KeyBindings.Get(GameAction.Journal, 0).Key == Key.E && KeyBindings.Get(GameAction.CharacterSheet, 0).IsNone, "E moves from the character sheet to the journal");
        Check(menu.KeyButtonForTest(GameAction.CharacterSheet, 0).Text == "—", "the menu shows that the character sheet lost its key");
        await Rebind(GameAction.CharacterSheet, 1, Key.E, ctrl: true);
        Check(KeyBindings.Get(GameAction.CharacterSheet, 1) == new KeyChord(Key.E, Ctrl: true), "Ctrl+E can be a key of its own");
        await Rebind(GameAction.MoveForward, 1, Key.Up);
        await Rebind(GameAction.Walk, 0, Key.Escape);
        Check(KeyBindings.Get(GameAction.Walk, 0).Key == Key.Shift && !menu.IsListening && menu.IsOptionsOpen, "Escape keeps the old key and stays in the menu");
        await picture("controls-changed");
        menu.Close();
        await Tap(Key.E);
        Check(game.Journal.IsOpen && !game.Sheet.IsOpen, "E opens the journal now");
        await Tap(Key.E);
        await Tap(Key.E, ctrl: true);
        Check(game.Sheet.IsOpen && !game.Journal.IsOpen, "Ctrl+E opens the character sheet");
        await Tap(Key.E, ctrl: true);
        Check(KeyBindings.Name(GameAction.Journal) == "E", "texts name the new key");

        var saved = new ConfigFile();
        KeyBindings.Save(saved);
        KeyBindings.Reset();
        Check(KeyBindings.Get(GameAction.Journal, 0).Key == Key.J, "reset brings J back");
        KeyBindings.Load(saved);
        Check(KeyBindings.Get(GameAction.Journal, 0).Key == Key.E && KeyBindings.Get(GameAction.CharacterSheet, 0).IsNone && KeyBindings.Get(GameAction.CharacterSheet, 1) == new KeyChord(Key.E, Ctrl: true),
            "saved keys come back, also the ones that were removed");

        KeyBindings.Bind(GameAction.WorldMap, 1, new KeyChord(Key.None, MouseButton.Xbutton1));
        await Mouse(MouseButton.Right, true);
        await Mouse(MouseButton.Xbutton1, true);
        await Mouse(MouseButton.Xbutton1, false);
        await Mouse(MouseButton.Right, false);
        Check(world.Hud.WorldMapVisible, "a side button of the mouse works, also while the camera turns");
        if (world.Hud.WorldMapVisible) world.Hud.ToggleWorldMap();

        var body = world.Player!;
        body.InputEnabled = true;
        var from = body.GlobalPosition;
        await Send(Key.Up, true);
        for (int i = 0; i < 30; i++) await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        await Send(Key.Up, false);
        Check(from.DistanceTo(body.GlobalPosition) > 1f, $"the arrow key walks ({from.DistanceTo(body.GlobalPosition):0.0} m)");
        await Turning(game, world, Send, Check);
        GmChecks.Alone(game, Check);
        await ChannelChecks.Alone(game, world, Check, async seconds => await tree.ToSignal(tree.CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout), picture);
        await SocialChecks.Alone(game, world, key => Tap(key), async key => { world.Player!.InputEnabled = true; await Send(key, true); for (int i = 0; i < 12; i++) await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame); await Send(key, false); }, Check, picture);
        KeyBindings.Reset();
        await InterfaceChecks.Alone(game, world, key => Tap(key), Check, picture);
        KeyBindings.Reset();

        // First person
        var rig = world.CameraRig;
        var eye = rig.Camera;
        float Above() => eye.GlobalPosition.Y - body.VisualPosition.Y;
        float Beside() => new Vector2(eye.GlobalPosition.X - body.VisualPosition.X, eye.GlobalPosition.Z - body.VisualPosition.Z).Length();
        async Task Seconds(double time) => await tree.ToSignal(tree.CreateTimer(time), SceneTreeTimer.SignalName.Timeout);
        await Seconds(.5);
        await picture("view-behind");
        await Tap(Key.F9);
        await Seconds(.5);
        Check(rig.FirstPerson && Beside() < .05f && MathF.Abs(Above() - body.VisualHeightMeters * .9f) < .06f, $"F9 looks through the eyes, {Above():0.00} m up");
        Check(body.IsBodyHidden && World.NearMobTemplate.FindAll<MeshInstance3D>(body.ModelRoot).All(m => m.CastShadow == GeometryInstance3D.ShadowCastingSetting.ShadowsOnly || m.VisibilityRangeBegin > 1f), "one's own body is not in the way");
        await picture("view-first");
        float yaw = body.FacingYaw;
        await Send(Key.D, true);
        await Seconds(.4);
        await Send(Key.D, false);
        await Seconds(.1);
        Check(MathF.Abs(Mathf.AngleDifference(yaw, body.FacingYaw)) > .3f && MathF.Abs(Mathf.AngleDifference(rig.Yaw + MathF.PI, body.FacingYaw)) < .01f, "the view turns with the character");
        body.SetSitting(true);
        await Seconds(.6);
        Check(MathF.Abs(Above() - body.VisualHeightMeters * .5f) < .06f, "sitting lowers the eyes");
        body.SetSitting(false);
        await Seconds(.6);
        rig._UnhandledInput(new InputEventMouseButton { ButtonIndex = MouseButton.WheelDown, Pressed = true });
        await Seconds(.3);
        Check(!rig.FirstPerson && !body.IsBodyHidden && Beside() > 1f && World.NearMobTemplate.FindAll<MeshInstance3D>(body.ModelRoot).Any(m => m.CastShadow == GeometryInstance3D.ShadowCastingSetting.On), "the wheel leads out again and the body is back");
        for (int i = 0; i < 20 && !rig.FirstPerson; i++) rig._UnhandledInput(new InputEventMouseButton { ButtonIndex = MouseButton.WheelUp, Pressed = true });
        Check(rig.FirstPerson, "zooming all the way in is first person");
        await Tap(Key.F9);
        Check(!rig.FirstPerson && !game.Settings.FirstPerson, "F9 leads back");
        GD.Print($"CONTROLS {(bad == 0 ? "PASS" : $"{bad} failed")}");
        return bad == 0;
    }

    /// <summary>The slider for the turn radius, measured on real circles.</summary>
    private static async Task Turning(GameplaySession game, WorldSession world, Func<Key, bool, bool, bool, long, Task> send, Action<bool, string> Check)
    {
        var body = world.Player!;
        var tree = game.GetTree();
        Task Press(Key key, bool down) => send(key, down, false, false, 0);
        async Task<(float Radius, float Rate)> Turn(params Key[] keys)
        {
            foreach (var key in keys) await Press(key, true);
            for (int i = 0; i < 5; i++) await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
            float way = 0f, turned = 0f;
            const int ticks = 30;
            for (int i = 0; i < ticks; i++)
            {
                var (at, yaw) = (body.GlobalPosition, body.FacingYaw);
                await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
                way += new Vector2(body.GlobalPosition.X - at.X, body.GlobalPosition.Z - at.Z).Length();
                turned += MathF.Abs(body.FacingYaw - yaw);
            }
            foreach (var key in keys) await Press(key, false);
            for (int i = 0; i < 5; i++) await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
            return (way / MathF.Max(turned, 1e-6f), turned * Engine.PhysicsTicksPerSecond / ticks);
        }
        int before = game.Settings.TurnRadius;
        var home = body.GlobalPosition;
        var slider = game.Escape.TurnRadiusForTest;
        Check(new GameSettings(false).TurnRadius == 11 && MathF.Abs(Player.PlayerController.TurnRadiusMeters(11) - .5f) < .01f, "the first setting makes a circle of 0.5 m, a quarter of the old 2 m");
        foreach (int setting in new[] { 1, 11, 31, 60, 100 })
        {
            slider.Value = setting;
            Check(game.Settings.TurnRadius == setting && body.TurnRadius == setting, $"the slider sets {setting} at once");
            body.TeleportTo(home);
            float want = Player.PlayerController.TurnRadiusMeters(setting);
            var run = await Turn(Key.W, Key.D);
            Check(MathF.Abs(run.Radius / want - 1f) < .1f, $"  running makes a circle of {run.Radius:0.00} m (wanted {want:0.00}), {run.Rate:0.00} rad/s");
            var spot = await Turn(Key.A);
            Check(MathF.Abs(spot.Rate - MathF.Max(5.6f / want, 2.8f)) < .1f, $"  on the spot {spot.Rate:0.00} rad/s");
        }
        slider.Value = 31;
        var walk = await Turn(Key.Shift, Key.W, Key.D);
        Check(MathF.Abs(walk.Rate - 2.8f) < .1f && walk.Radius < 1f, $"walking turns as fast, in a smaller circle ({walk.Radius:0.00} m)");
        Check(new GameSettings().TurnRadius == 31, "the setting is saved");
        game.ChatInput("/turnradius 60");
        Check(body.TurnRadius == 60 && new GameSettings().TurnRadius == 60, "/turnradius sets it at once and saves it");
        game.Escape.OpenOptions();
        Check((int)slider.Value == 60, "the slider follows");
        game.Escape.Close();
        foreach (var wrong in new[] { "0", "101", "wide", "5 6" }) game.ChatInput("/turnradius " + wrong);
        game.ChatInput("/turnradius");
        Check(body.TurnRadius == 60 && game.Settings.TurnRadius == 60, "anything but 1 to 100 changes nothing");
        slider.Value = before;
        body.TeleportTo(home);
    }
}

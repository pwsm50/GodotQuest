using System.Text.Json;
using CampCheck.Game;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The keys on the slots of the main hotbar, and which hotbar is the main one. CAMP_CHECK_INVENTORY_ONLY=hotbars runs only this in a private
/// world, =1 with the rest, CAMP_CHECK_ONLINE_ONLY=waits on a server. That it stays the main one is part of <see cref="SettingsKeepChecks"/>.
/// </summary>
internal static class HotbarKeyChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> check, Func<string, Task> capture)
    {
        var bar = game.ActionBar;
        var before = bar.Snapshot();
        async Task Frames() { for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Tap(Key key)
        {
            foreach (bool down in new[] { true, false })
            {
                Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = down });
                Input.FlushBufferedEvents();
                await Frames();
            }
        }
        string Keys(int of) => string.Join(" ", Enumerable.Range(0, 12).Select(i => bar.KeyForTest(i, of) is { Visible: true } label ? label.Text : "").Where(t => t != ""));
        const string usual = "1 2 3 4 5 6 7 8 9 0 - =";
        try
        {
            KeyBindings.Reset();
            string[] some = [HotbarWaitChecks.Slow, "", "", .. before[0].Slots[3..]];
            bar.Restore([new() { X = .5f, Y = .5f, Slots = some.ToArray() }, new() { X = .5f, Y = .65f, Slots = some.ToArray() }, new() { X = .5f, Y = .8f }], []);
            await Frames();
            check(bar.MainForTest == 0 && Keys(0) == usual && Keys(1) == "" && Keys(2) == "", $"the main hotbar shows its keys, also on empty slots, and the others none ({Keys(0)})");
            await Tap(Key.Pagedown);
            check(bar.MainForTest == 1 && Keys(0) == "" && Keys(1) == usual, "Page Down takes the keys to the next hotbar");
            var label = bar.KeyForTest(0, 1);
            var slot = bar.SlotButtonForTest(0, 1);
            check(slot.GetGlobalRect().Encloses(label.GetGlobalRect()), "the key lies within its slot");
            await capture("hotbar_keys");

            KeyBindings.Bind(GameAction.Slot1, 0, new KeyChord(Key.Key1, Ctrl: true));
            KeyBindings.Bind(GameAction.Slot2, 0, default);
            KeyBindings.Bind(GameAction.Slot3, 0, new KeyChord(Key.None, MouseButton.Xbutton1, Shift: true));
            KeyBindings.Bind(GameAction.Slot4, 0, new KeyChord(Key.Kp5));
            await Frames();
            check(Keys(1).StartsWith("C1 SM4 N5 5 ") && !bar.KeyForTest(1, 1).Visible, $"changed keys show at once, and a slot without one shows none ({Keys(1)})");
            await capture("hotbar_keys_changed");

            HotbarSave[] Saved() => JsonSerializer.Deserialize<HotbarSave[]>(JsonSerializer.Serialize(bar.Snapshot()))!;
            bar.Restore(Saved(), []);
            check(bar.MainForTest == 1 && Keys(0) == "", "a saved main hotbar is the main one again");
            bar.Arrange([new() { X = .2f, Y = .3f, Main = true }, new() { X = .2f, Y = .5f }]);
            check(bar.MainForTest == 1, "the interface of another character leaves it");
            var old = Saved();
            foreach (var b in old) b.Main = false;
            bar.Restore(old, []);
            check(bar.MainForTest == 0, "in a save from before it is the first");
            await Tap(Key.Pagedown);
            bar.DeleteBar(1);
            check(bar.MainForTest == 0 && Keys(0) != "", "when the main one is deleted the first takes over");
        }
        finally
        {
            KeyBindings.Reset();
            bar.Restore(before, []);
        }
    }
}

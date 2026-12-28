using Godot;

namespace CampCheck.UI;

/// <summary>The Controls tab: every action with its two keys. Click one, then press the new key.</summary>
public partial class EscapeMenuUI
{
    private readonly List<(GameAction Action, int Choice, Button Button)> _keyButtons = new();
    private (GameAction Action, int Choice)? _listening;

    internal HSlider TurnRadiusForTest => _turnRadiusSlider;
    internal HSlider MusicVolumeForTest => _musicVolumeSlider;
    internal HSlider CombatVolumeForTest => _combatVolumeSlider;
    internal HSlider BrightnessForTest => _brightnessSlider;
    internal HSlider ChatTextForTest => _chatTextSlider;
    internal bool IsListening => _listening != null;
    internal Button KeyButtonForTest(GameAction action, int choice) => _keyButtons.First(k => k.Action == action && k.Choice == choice).Button;

    private VBoxContainer BuildControlsTab()
    {
        var tab = MakeTabContent();
        tab.AddChild(SectionTitle("TURNING"));
        _turnRadiusSlider = AddSliderRow(tab, "Turn Radius", "How wide a circle you run while you hold a turn key. 1 spins almost on the spot, 100 leads around a large part of a zone.",
            Player.PlayerController.MinTurnRadius, Player.PlayerController.MaxTurnRadius, 1,
            v => Player.PlayerController.TurnRadiusText((int)v),
            v => { _settings.TurnRadius = (int)v; CommitSettings(); }, out _);
        tab.AddChild(UiKit.Label("The circle you run while holding a turn key. Low turns fast, high turns slowly. The mouse is not affected. /turnradius 20 in chat or a macro does the same.", 17, UiKit.Muted, false));
        var top = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        top.AddChild(UiKit.Label("Click a key, then press the new one. Right-click removes it. Ctrl, Alt and Shift combinations and extra mouse buttons work too.", 18, UiKit.Muted, false));
        top.AddChild(UiKit.Spacer());
        top.AddChild(MakeButton("Reset All Keys", ResetKeys, 19, minHeight: 44, paddingH: 18));
        tab.AddChild(top);
        foreach (var group in KeyBindings.All.GroupBy(e => e.Group))
        {
            tab.AddChild(SectionTitle(group.Key.ToUpperInvariant()));
            foreach (var entry in group)
            {
                var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
                row.AddThemeConstantOverride("separation", 12);
                var name = UiKit.Label(entry.Name, 20, UiKit.Text, false);
                name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                name.VerticalAlignment = VerticalAlignment.Center;
                row.AddChild(name);
                for (int i = 0; i < KeyBindings.Choices; i++)
                {
                    int choice = i;
                    var button = MakeButton("", () => Listen(entry.Action, choice), 19, minHeight: 42, paddingH: 10);
                    button.CustomMinimumSize = new Vector2(220, 42);
                    button.GuiInput += e =>
                    {
                        if (e is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right }) return;
                        KeyBindings.Bind(entry.Action, choice, default);
                        KeysChanged($"{entry.Name}: key removed.");
                    };
                    row.AddChild(button);
                    _keyButtons.Add((entry.Action, choice, button));
                }
                tab.AddChild(row);
            }
        }
        tab.AddChild(SectionTitle("ALWAYS THE SAME"));
        var grid = new GridContainer { Columns = 2, MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 32);
        grid.AddThemeConstantOverride("v_separation", 7);
        foreach (var (key, action) in new[]
        {
            ("Left + right mouse held", "Run where the camera looks"),
            ("Right mouse drag", "Turn yourself and the camera"),
            ("Left mouse drag", "Turn only the camera"),
            ("Mouse wheel", "Zoom. All the way in is the first-person view"),
            ("Left click", "Choose a target, open a door, loot a corpse"),
            ("Right click on a merchant", "Open the shop"),
            ("1 to 9 in a conversation", "Choose an answer"),
            ("Right-click a hotbar", "Lock, add, clear or delete"),
            ("Drag a window or its corner", "Move or resize it"),
            ("Esc", "Close a window, drop the target or open this menu"),
        })
        {
            Label keyLabel = UiKit.Label(key, 19, UiKit.Gold, false);
            keyLabel.CustomMinimumSize = new Vector2(330, 0);
            grid.AddChild(keyLabel);
            grid.AddChild(UiKit.Label(action, 19, UiKit.Text, false));
        }
        tab.AddChild(grid);
        ShowKeys();
        return tab;
    }

    private void ShowKeys()
    {
        foreach (var (action, choice, button) in _keyButtons)
        {
            bool waits = _listening == (action, choice);
            var chord = KeyBindings.Get(action, choice);
            button.Text = waits ? "Press a key" : chord.IsNone ? "—" : chord.Label;
            button.AddThemeColorOverride("font_color", waits ? UiKit.Gold : chord.IsNone ? UiKit.Muted : UiKit.Text);
        }
    }

    private void Listen(GameAction action, int choice)
    {
        _listening = (action, choice);
        _optionsStatus.Text = $"{KeyBindings.NameOf(action)}: press the new key. Esc keeps the old one.";
        ShowKeys();
    }

    private void StopListening()
    {
        if (_listening == null) return;
        _listening = null;
        ShowKeys();
    }

    private void ResetKeys()
    {
        KeyBindings.Reset();
        KeysChanged("All keys are back to how they were.");
    }

    private void KeysChanged(string news)
    {
        _listening = null;
        _settings.Save();
        ShowKeys();
        _optionsStatus.Text = news;
    }

    public override void _Input(InputEvent @event)
    {
        if (_listening is not { } wanted || !IsVisibleInTree()) return;
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right })
        {
            // A click elsewhere ends the wait, and does what it would do anyway.
            StopListening();
            return;
        }
        KeyChord chord;
        if (@event is InputEventKey { Echo: false } key)
        {
            GetViewport().SetInputAsHandled();
            if (key.PhysicalKeycode == Key.Escape || key.Keycode == Key.Escape)
            {
                StopListening();
                _optionsStatus.Text = "Nothing changed.";
                return;
            }
            chord = KeyChord.Of(key);
            bool modifier = chord.Key is Key.Ctrl or Key.Alt or Key.Shift;
            // Ctrl may be the start of Ctrl+E, so it only counts by itself once it is let go.
            if (key.Pressed == modifier) return;
        }
        else if (@event is InputEventMouseButton { Pressed: true }) chord = KeyChord.Of(@event);
        else return;
        if (!KeyBindings.CanBind(chord)) return;
        GetViewport().SetInputAsHandled();
        var lost = KeyBindings.Bind(wanted.Action, wanted.Choice, chord);
        KeysChanged($"{chord.Label} is now: {KeyBindings.NameOf(wanted.Action)}." + (lost is { } other ? $"  It no longer does: {KeyBindings.NameOf(other)}." : ""));
    }

    private bool IsVisibleInTree() => Visible && IsInsideTree();
}

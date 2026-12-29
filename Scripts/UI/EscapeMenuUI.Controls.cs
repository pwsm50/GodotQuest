using Godot;

namespace CampCheck.UI;

/// <summary>The Controls tab: every action with its two keys. Click one, then press the new key.</summary>
public partial class EscapeMenuUI
{
    private readonly List<(GameAction Action, int Choice, Button Button)> _keyButtons = new();
    /// <summary>What the search can hide: each heading with its lines and what decides about each line.</summary>
    private readonly List<(Control[] Heading, List<(Control[] Line, Func<string, bool> Fits)> Lines)> _controlGroups = new();
    private (GameAction Action, int Choice)? _listening;
    private LineEdit _keySearch = null!;
    private Label _noKeys = null!;

    internal HSlider TurnRadiusForTest => _turnRadiusSlider;
    internal HSlider MusicVolumeForTest => _musicVolumeSlider;
    internal HSlider CombatVolumeForTest => _combatVolumeSlider;
    internal HSlider BrightnessForTest => _brightnessSlider;
    internal HSlider ChatTextForTest => _chatTextSlider;
    internal LineEdit KeySearchForTest => _keySearch;
    internal IEnumerable<GameAction> ActionsShownForTest => _keyButtons.Where(k => k.Choice == 0 && k.Button.IsVisibleInTree()).Select(k => k.Action);
    internal bool IsListening => _listening != null;
    internal Button KeyButtonForTest(GameAction action, int choice) => _keyButtons.First(k => k.Action == action && k.Choice == choice).Button;

    private VBoxContainer BuildControlsTab()
    {
        var tab = MakeTabContent();
        _keySearch = new LineEdit { PlaceholderText = "Search by key or action", ClearButtonEnabled = true, CustomMinimumSize = new Vector2(0, 66), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        Folio.Field(_keySearch, 21);
        _keySearch.TextChanged += FilterControls;
        tab.AddChild(_keySearch);
        _noKeys = UiKit.Label("Nothing found.", 20, UiKit.Muted, false);
        _noKeys.Visible = false;
        tab.AddChild(_noKeys);
        var turning = SectionTitle("TURNING");
        tab.AddChild(turning);
        _turnRadiusSlider = AddSliderRow(tab, "Turn Radius", "How wide a circle you run while you hold a turn key. 1 spins almost on the spot, 100 leads around a large part of a zone.",
            Player.PlayerController.MinTurnRadius, Player.PlayerController.MaxTurnRadius, 1,
            v => Player.PlayerController.TurnRadiusText((int)v),
            v => { _settings.TurnRadius = (int)v; CommitSettings(); }, out _);
        _controlGroups.Add(([turning], [([_turnRadiusSlider.GetParent<Control>()], s => KeyBindings.Matches(s, "Turning", "Turn Radius"))]));
        var top = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        top.AddThemeConstantOverride("separation", 14);
        var how = UiKit.Label("Click a key, then press the new one. Right-click removes it. Ctrl, Alt and Shift combinations and extra mouse buttons work too.", 18, UiKit.Muted, false);
        // It wraps, or this page would make the whole window wider than the others do.
        how.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        how.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        top.AddChild(how);
        top.AddChild(MakeButton("Reset All Keys", ResetKeys, 19, minHeight: 44, paddingH: 18));
        tab.AddChild(top);
        foreach (var group in KeyBindings.All.GroupBy(e => e.Group))
        {
            var heading = SectionTitle(group.Key.ToUpperInvariant());
            tab.AddChild(heading);
            var lines = new List<(Control[], Func<string, bool>)>();
            _controlGroups.Add(([heading], lines));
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
                lines.Add(([row], s => KeyBindings.Matches(s, entry.Action)));
            }
        }
        var fixedHeading = SectionTitle("ALWAYS THE SAME");
        tab.AddChild(fixedHeading);
        var fixedLines = new List<(Control[], Func<string, bool>)>();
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
            Label actionLabel = UiKit.Label(action, 19, UiKit.Text, false);
            grid.AddChild(actionLabel);
            // These keys are described in words, so the search reads them like the action.
            fixedLines.Add(([keyLabel, actionLabel], s => KeyBindings.Matches(s, "", key + " " + action, key)));
        }
        tab.AddChild(grid);
        _controlGroups.Add(([fixedHeading, grid], fixedLines));
        ShowKeys();
        return tab;
    }

    /// <summary>Shows only what fits the search. A key changed meanwhile stays in view until something else is typed.</summary>
    private void FilterControls(string search)
    {
        StopListening();
        bool any = false;
        foreach (var (heading, lines) in _controlGroups)
        {
            bool some = false;
            foreach (var (line, fits) in lines)
            {
                bool show = fits(search);
                some |= show;
                foreach (var part in line) part.Visible = show;
            }
            foreach (var part in heading) part.Visible = some;
            any |= some;
        }
        _noKeys.Visible = !any;
    }

    private void ClearKeySearch()
    {
        _keySearch.ReleaseFocus();
        if (_keySearch.Text == "") return;
        _keySearch.Text = "";
        FilterControls("");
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
        if (!IsVisibleInTree()) return;
        if (_listening is not { } wanted)
        {
            // Escape leaves the search first and the menu only after that.
            if (!_keySearch.HasFocus() || @event is not InputEventKey { Pressed: true } esc || (esc.PhysicalKeycode != Key.Escape && esc.Keycode != Key.Escape)) return;
            GetViewport().SetInputAsHandled();
            ClearKeySearch();
            return;
        }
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

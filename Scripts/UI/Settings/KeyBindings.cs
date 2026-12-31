using Godot;

namespace CampCheck.UI;

/// <summary>What a key can do. The names are kept in settings.cfg, so do not rename them.</summary>
public enum GameAction
{
    MoveForward, MoveBack, TurnLeft, TurnRight, StrafeLeft, StrafeRight, StrafeHold, Jump, Walk, Sit, Crouch, FirstPerson,
    NextTarget, TargetSelf, Attack, Talk, UseDoor,
    Slot1, Slot2, Slot3, Slot4, Slot5, Slot6, Slot7, Slot8, Slot9, Slot10, Slot11, Slot12, PreviousHotbar, NextHotbar,
    CharacterSheet, SpellBook, Journal, WorldMap, Crafting, EditInterface, DebugWindow, Chat, ChatCommand, Advancement, Guild, Autorun, Friends, PetInventory,
    TargetGroup1, TargetGroup2, TargetGroup3, TargetGroup4, TargetGroup5, NearestPlayer, NearestVillager, LastTarget, Help, Macros, Bags, Bestiary, Lockouts, Factions, Reply,
    DetachCamera, DetachedKeys,
}

/// <summary>One key or extra mouse button, with the modifiers that have to be held.</summary>
public readonly record struct KeyChord(Key Key, MouseButton Button = MouseButton.None, bool Ctrl = false, bool Alt = false, bool Shift = false)
{
    public bool IsNone => Key == Key.None && Button == MouseButton.None;

    /// <summary>The key by its place on the keyboard, so that WASD stays together on any layout.</summary>
    internal static KeyChord Of(InputEvent input)
    {
        if (input is InputEventMouseButton { ButtonIndex: MouseButton.Middle or MouseButton.Xbutton1 or MouseButton.Xbutton2 } click)
            return new(Key.None, click.ButtonIndex, click.CtrlPressed, click.AltPressed, click.ShiftPressed);
        if (input is not InputEventKey key) return default;
        var code = Unify(key.PhysicalKeycode != Key.None ? key.PhysicalKeycode : key.Keycode);
        // A modifier pressed by itself is a key like any other.
        return code is Key.Ctrl or Key.Alt or Key.Shift ? new(code) : new(code, MouseButton.None, key.CtrlPressed, key.AltPressed, key.ShiftPressed);
    }

    private static Key Unify(Key key) => key == Key.KpEnter ? Key.Enter : key;

    internal bool IsHeld => !IsNone && (Button != MouseButton.None ? Input.IsMouseButtonPressed(Button) : Input.IsPhysicalKeyPressed(Key))
        && (!Ctrl || Input.IsPhysicalKeyPressed(Key.Ctrl)) && (!Alt || Input.IsPhysicalKeyPressed(Key.Alt)) && (!Shift || Input.IsPhysicalKeyPressed(Key.Shift));

    /// <summary>As it reads on this keyboard.</summary>
    public string Label
    {
        get
        {
            if (IsNone) return "";
            string name = Button switch
            {
                MouseButton.Middle => "Middle Mouse", MouseButton.Xbutton1 => "Mouse 4", MouseButton.Xbutton2 => "Mouse 5",
                _ => Key switch
                {
                    Key.Minus => "-", Key.Equal => "=", Key.Slash => "/", Key.Backslash => "\\", Key.Comma => ",", Key.Period => ".", Key.Semicolon => ";",
                    Key.Apostrophe => "'", Key.Bracketleft => "[", Key.Bracketright => "]", Key.Quoteleft => "`", Key.Pageup => "Page Up", Key.Pagedown => "Page Down",
                    _ => OS.GetKeycodeString(Printed(Key)),
                },
            };
            return (Ctrl ? "Ctrl+" : "") + (Alt ? "Alt+" : "") + (Shift ? "Shift+" : "") + name;
        }
    }

    /// <summary>The same for the corner of a small picture: "C1" for Ctrl+1, "M4" for Mouse 4, "PU" for Page Up.</summary>
    internal string Short
    {
        get
        {
            if (IsNone) return "";
            string name = (this with { Ctrl = false, Alt = false, Shift = false }).Label;
            name = name switch
            {
                "Middle Mouse" => "M3", "Page Up" => "PU", "Page Down" => "PD", "Space" => "Spc", "Enter" => "Ent", "Backspace" => "Bsp",
                "Insert" => "Ins", "Delete" => "Del", "Num Lock" => "NL",
                _ when name.StartsWith("Mouse ", StringComparison.Ordinal) => "M" + name[6..],
                _ when name.StartsWith("Kp ", StringComparison.Ordinal) => "N" + name[3..] switch { "Add" => "+", "Subtract" => "-", "Multiply" => "*", "Divide" => "/", "Period" => ".", var digit => digit },
                _ => name.Length > 4 ? name[..4] : name,
            };
            return (Ctrl ? "C" : "") + (Alt ? "A" : "") + (Shift ? "S" : "") + name;
        }
    }

    private static Key Printed(Key key)
    {
        if (key is < Key.A or > Key.Z || DisplayServer.GetName() == "headless") return key;
        var printed = DisplayServer.KeyboardGetKeycodeFromPhysical(key);
        return printed == Key.None ? key : printed;
    }

    internal string Text => IsNone ? "" : string.Join('+', new[] { Ctrl ? "Ctrl" : "", Alt ? "Alt" : "", Shift ? "Shift" : "", Button != MouseButton.None ? "Mouse:" + Button : Key.ToString() }.Where(p => p.Length > 0));

    internal static bool TryParse(string text, out KeyChord chord)
    {
        chord = default;
        if (text.Length == 0) return true;
        var parts = text.Split('+');
        // The last part is the key. "Shift" by itself is one too.
        string last = parts[^1];
        Key key = Key.None;
        var button = MouseButton.None;
        if (last.StartsWith("Mouse:", StringComparison.Ordinal) ? !Enum.TryParse(last[6..], out button) || button is not (MouseButton.Middle or MouseButton.Xbutton1 or MouseButton.Xbutton2)
            : !Enum.TryParse(last, out key) || !Enum.IsDefined(key) || key == Key.None) return false;
        if (parts[..^1].Any(p => p is not ("Ctrl" or "Alt" or "Shift"))) return false;
        chord = new(key, button, parts[..^1].Contains("Ctrl"), parts[..^1].Contains("Alt"), parts[..^1].Contains("Shift"));
        return true;
    }
}

/// <summary>
/// Which keys do what, for this computer. Code asks for an action and never for a key: <see cref="Held"/> for what is
/// held down, such as walking, and <see cref="Pressed"/> for the rest. Only changes are saved.
/// </summary>
public static class KeyBindings
{
    public const int Choices = 2;
    private const string Section = "keys";

    /// <param name="Held">Read every step instead of when it is pressed.</param>
    /// <param name="Alone">Does not react while Ctrl or Alt is held for something else.</param>
    internal sealed record Entry(GameAction Action, string Group, string Name, KeyChord First, KeyChord Second = default, bool Held = false, bool Alone = false);

    private static KeyChord K(Key key) => new(key);

    internal static readonly Entry[] All =
    [
        new(GameAction.MoveForward, "Movement", "Move forward, swim or fly ahead", K(Key.W), Held: true),
        new(GameAction.MoveBack, "Movement", "Move back", K(Key.S), Held: true),
        new(GameAction.TurnLeft, "Movement", "Turn left (strafe while the right mouse button is held)", K(Key.A), Held: true),
        new(GameAction.TurnRight, "Movement", "Turn right (strafe while the right mouse button is held)", K(Key.D), Held: true),
        new(GameAction.StrafeLeft, "Movement", "Strafe left", default, Held: true),
        new(GameAction.StrafeRight, "Movement", "Strafe right", default, Held: true),
        new(GameAction.StrafeHold, "Movement", "Hold to strafe instead of turning", K(Key.Ctrl), Held: true),
        new(GameAction.Autorun, "Movement", "Run on by yourself, on or off", K(Key.Numlock)),
        new(GameAction.Jump, "Movement", "Jump, swim up", K(Key.Space), Held: true),
        new(GameAction.Walk, "Movement", "Walk, swim down", K(Key.Shift), Held: true),
        new(GameAction.Sit, "Movement", "Sit or stand", K(Key.X)),
        new(GameAction.Crouch, "Movement", "Crouch", K(Key.Z)),
        new(GameAction.FirstPerson, "Movement", "First-person view on or off", K(Key.F9)),
        new(GameAction.NextTarget, "Combat and people", "Next target", K(Key.Tab)),
        new(GameAction.TargetSelf, "Combat and people", "Target yourself", K(Key.F1)),
        .. Enumerable.Range(0, 5).Select(i => new Entry(GameAction.TargetGroup1 + i, "Combat and people", $"Target group member {i + 2}", K(Key.F2 + i))),
        new(GameAction.NearestPlayer, "Combat and people", "Target the nearest player, again for the next", K(Key.F7)),
        new(GameAction.NearestVillager, "Combat and people", "Target the nearest merchant, guard or other villager, again for the next", K(Key.F10)),
        new(GameAction.LastTarget, "Combat and people", "Back to your last target", K(Key.T)),
        new(GameAction.Attack, "Combat and people", "Auto-attack on or off", K(Key.Q), K(Key.F)),
        new(GameAction.Talk, "Combat and people", "Talk to the target", K(Key.H)),
        new(GameAction.UseDoor, "Combat and people", "Open the nearest door, pull its lever, or board or leave a ship", K(Key.U)),
        .. Enumerable.Range(0, 12).Select(i => new Entry(GameAction.Slot1 + i, "Hotbars", $"Hotbar slot {i + 1}",
            K(new[] { Key.Key1, Key.Key2, Key.Key3, Key.Key4, Key.Key5, Key.Key6, Key.Key7, Key.Key8, Key.Key9, Key.Key0, Key.Minus, Key.Equal }[i]), Alone: true)),
        new(GameAction.PreviousHotbar, "Hotbars", "Use the previous hotbar", K(Key.Pageup), Alone: true),
        new(GameAction.NextHotbar, "Hotbars", "Use the next hotbar", K(Key.Pagedown), Alone: true),
        new(GameAction.CharacterSheet, "Windows", "Character sheet", K(Key.E)),
        new(GameAction.Bags, "Windows", "Open or close every bag in your inventory", K(Key.B)),
        new(GameAction.SpellBook, "Windows", "Spell book", K(Key.V)),
        new(GameAction.Journal, "Windows", "Quest journal", K(Key.J)),
        new(GameAction.Advancement, "Windows", "Alternate advancement", K(Key.N)),
        new(GameAction.Guild, "Windows", "Guild", K(Key.G)),
        new(GameAction.Friends, "Windows", "Friends and ignored players", K(Key.O)),
        new(GameAction.PetInventory, "Windows", "What your pet carries", K(Key.P)),
        new(GameAction.WorldMap, "Windows", "World map", K(Key.M)),
        new(GameAction.Bestiary, "Windows", "Bestiary, every creature of every zone", K(Key.Y)),
        new(GameAction.Lockouts, "Windows", "Raid lockouts", K(Key.I)),
        new(GameAction.Factions, "Windows", "Factions", new(Key.R, Alt: true)),
        new(GameAction.Macros, "Windows", "Macros", K(Key.L)),
        new(GameAction.Crafting, "Windows", "Crafting", K(Key.C), Alone: true),
        new(GameAction.Chat, "Windows", "Type in the chat", K(Key.Enter), Alone: true),
        new(GameAction.Reply, "Windows", "Answer whoever sent you the last tell", K(Key.R), Alone: true),
        new(GameAction.ChatCommand, "Windows", "Type a command", K(Key.Slash), Alone: true),
        new(GameAction.Help, "Windows", "Help", K(Key.F11)),
        new(GameAction.EditInterface, "Windows", "Arrange the interface", K(Key.K)),
        new(GameAction.DebugWindow, "Windows", "Debug window, in debug mode", K(Key.F8)),
        new(GameAction.DetachCamera, "Windows", "Detach the camera or go back to it, in debug mode", K(Key.F12)),
        new(GameAction.DetachedKeys, "Windows", "Move the detached camera or the character", new(Key.F12, Shift: true)),
    ];

    private static readonly Dictionary<GameAction, Entry> _entries = All.ToDictionary(e => e.Action);
    private static readonly Dictionary<GameAction, KeyChord[]> _now = All.ToDictionary(e => e.Action, e => new[] { e.First, e.Second });

    /// <summary>Raised after any change, for texts that name a key.</summary>
    public static event Action? Changed;

    public static KeyChord Get(GameAction action, int choice) => _now[action][choice];

    /// <summary>The key to name in a text: "J", or "no key" when the action has none.</summary>
    public static string Name(GameAction action)
    {
        var chord = _now[action].FirstOrDefault(c => !c.IsNone);
        return chord.IsNone ? "no key" : chord.Label;
    }

    /// <summary>The key for a label on a small picture, or nothing when the action has none.</summary>
    internal static string Short(GameAction action) => _now[action].FirstOrDefault(c => !c.IsNone).Short;

    /// <summary>Whether a key of this action is down now.</summary>
    public static bool Held(GameAction action) => _now[action][0].IsHeld || _now[action][1].IsHeld;

    /// <summary>What this key press does, or null. A combination such as Ctrl+E goes before E alone.</summary>
    public static GameAction? Pressed(InputEvent input)
    {
        if (input is InputEventKey { Pressed: false } or InputEventKey { Echo: true } or InputEventMouseButton { Pressed: false }) return null;
        var chord = KeyChord.Of(input);
        if (chord.IsNone) return null;
        if (Find(chord) is { } exact) return exact.Action;
        // A slash can be anywhere on a keyboard, even above the 7, so what the key types counts as well as its place.
        if (input is InputEventKey { CtrlPressed: false, AltPressed: false, Unicode: '/' } && _now[GameAction.ChatCommand].Contains(_entries[GameAction.ChatCommand].First)) return GameAction.ChatCommand;
        // Shift and Ctrl are often down already, to walk or strafe.
        return Find(new KeyChord(chord.Key, chord.Button)) is { } plain && !(plain.Alone && (chord.Ctrl || chord.Alt)) ? plain.Action : null;
    }

    private static Entry? Find(KeyChord chord) => All.FirstOrDefault(e => !e.Held && _now[e.Action].Contains(chord));

    /// <summary>Whether a key can be given to an action. Escape always closes and cancels.</summary>
    internal static bool CanBind(KeyChord chord) => !chord.IsNone && chord.Key is not (Key.Escape or Key.Meta or Key.Capslock or Key.Unknown);

    /// <summary>Gives a key to an action and takes it from any other. Returns the action that lost it.</summary>
    public static GameAction? Bind(GameAction action, int choice, KeyChord chord)
    {
        GameAction? lost = null;
        if (!chord.IsNone)
            foreach (var (other, keys) in _now)
                for (int i = 0; i < Choices; i++)
                    if (keys[i] == chord)
                    {
                        keys[i] = default;
                        if (other != action) lost = other;
                    }
        _now[action][choice] = chord;
        Changed?.Invoke();
        return lost;
    }

    public static void Reset()
    {
        foreach (var e in All) _now[e.Action] = [e.First, e.Second];
        Changed?.Invoke();
    }

    /// <summary>
    /// Whether an action or one of its keys fits what was typed in the search. One letter or sign is a key. Anything longer is
    /// the start of words in the name, or a key: "f1" finds F1 and not F10, "ctrl" finds Ctrl+E too.
    /// </summary>
    internal static bool Matches(string search, string group, string name, params string[] keys)
    {
        search = search.Trim();
        if (search.Length == 0) return true;
        string wanted = Plain(search);
        if (keys.Any(k => k.Length > 0 && (Plain(k).Replace("+", "") == wanted.Replace("+", "") && wanted != "+" || Plain(k).Split('+').Contains(wanted)))) return true;
        if (search.Length == 1) return false;
        // The start of a key that has a name, such as "pag" or "ctrl+". F1 is a whole key, so it does not find F10.
        if (!IsKey(wanted) && keys.Any(k => Plain(k).StartsWith(wanted, StringComparison.Ordinal))) return true;
        var words = Words(group + " " + name);
        return Words(search) is { Length: > 0 } typed && typed.All(t => words.Any(w => w.StartsWith(t, StringComparison.OrdinalIgnoreCase)));
    }

    internal static bool Matches(string search, GameAction action) => Matches(search, _entries[action].Group, _entries[action].Name, _now[action].Select(c => c.Label).ToArray());

    private static bool IsKey(string text) => text[0] == 'f' && int.TryParse(text[1..], out _);

    private static string Plain(string key) => key.Replace(" ", "").ToLowerInvariant().Replace("control", "ctrl").Replace("escape", "esc");

    private static string[] Words(string text) => text.Split([' ', ',', '.', '(', ')', '-', '+', '/'], StringSplitOptions.RemoveEmptyEntries);

    internal static string NameOf(GameAction action) => _entries[action].Name;

    internal static void Load(ConfigFile file)
    {
        foreach (var e in All)
        {
            KeyChord[] keys = [e.First, e.Second];
            if (file.HasSectionKey(Section, e.Action.ToString()))
            {
                var saved = file.GetValue(Section, e.Action.ToString()).AsStringArray();
                for (int i = 0; i < Choices; i++)
                    if (i < saved.Length && KeyChord.TryParse(saved[i], out var chord) && (chord.IsNone || CanBind(chord))) keys[i] = chord;
            }
            _now[e.Action] = keys;
        }
        // An action added by an update can come with a key that the player has already given to another one.
        foreach (var e in All)
            if (!file.HasSectionKey(Section, e.Action.ToString()))
                for (int i = 0; i < Choices; i++)
                    if (!_now[e.Action][i].IsNone && All.Any(o => o.Action != e.Action && file.HasSectionKey(Section, o.Action.ToString()) && _now[o.Action].Contains(_now[e.Action][i])))
                        _now[e.Action][i] = default;
        Changed?.Invoke();
    }

    internal static bool Knows(string section, string key) => section == Section && Enum.TryParse<GameAction>(key, out _);

    internal static void Save(ConfigFile file)
    {
        foreach (var e in All)
        {
            var keys = _now[e.Action];
            if (keys[0] != e.First || keys[1] != e.Second) file.SetValue(Section, e.Action.ToString(), new[] { keys[0].Text, keys[1].Text });
        }
    }
}

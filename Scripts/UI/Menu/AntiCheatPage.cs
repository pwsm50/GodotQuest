using static CampCheck.UI.Folio;
using CampCheck.Net;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Tells players what kinds of data a server collects against cheating, and that some details are left out on purpose: a list of every point would
/// tell a cheater what to change (Paul's choice). Nothing here may be untrue. Whoever adds a kind of data that no line covers adds a line.
/// docs/reference/anti-cheat.md.
/// </summary>
internal sealed partial class AntiCheatPage : Control
{
    private const int W = 1040, H = 980;

    internal static readonly (string Title, string[] Lines)[] Parts =
    [
        ("Why",
        [
            "To keep changed games and cheating tools out, and to recognize banned players who come back with a new account.",
        ]),
        ("What is collected",
        [
            "Account and characters: names, what a character owns and has learned, and how that changes.",
            "Connection: your internet address and your approximate region.",
            "Device: details about your computer, its system and its display.",
            "The game: its own files and memory, and signs of tools that change it.",
            "Play: how your character moves, fights and earns things.",
        ]),
        ("What is left out here",
        [
            "We do not publish every single detail that we collect, how it is compared, or what sets off a report. That would show cheaters what to change. Everything we collect is of the kinds above.",
        ]),
        ("What is not touched",
        [
            "Your documents, pictures, passwords for other things, browser, other programs and what is on your screen. Nothing is installed outside the game.",
        ]),
        ("Who sees it, and for how long",
        [
            "It goes to the server you play on and to nobody else. Its host reads the reports, and so can players whom the host has chosen for that.",
            $"Device and connection details for recognizing banned players are stored scrambled. They are deleted about {ServerStore.TraceDays} days after your last login. For banned players they stay as long as the ban. Backups can hold them a little longer.",
            "Your last internet address stays with your account. Reports stay until the host deletes them.",
        ]),
        ("What follows",
        [
            "The server can refuse what is impossible in the game, and a ban also blocks new accounts from the same place. A likeness to a banned player is no proof. The host, a person, decides about that and about every punishment.",
        ]),
    ];

    internal event Action? Closed;

    internal AntiCheatPage()
    {
        Name = "AntiCheatPage";
        MouseFilter = MouseFilterEnum.Stop;
        var dim = new ColorRect { Color = new Color(.012f, .016f, .026f, .72f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = Box(this, 0, 0, W, H, "101219", "433a2c", 16);
        if (Skin.Current != null) Corners(box, W, H);
        Txt(box, "Anti-Cheat Measures", 60, 36, 900, 72, 48, Gold, true);
        Rule(box, 60, 116, W - 120);
        Txt(box, ProjectCopy.Is ? "This applies when you play on a server. Your private world sends nothing to anybody." : "This applies when you play on a server.", 60, 128, W - 120, 40, 21, "d8d0c0");
        var scroll = At(box, new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, Name = "Measures" }, 60, 180, W - 100, H - 310);
        var list = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 8);
        scroll.AddChild(list);
        void Line(string text, int size, string color, bool bold)
        {
            var label = Txt(list, text, 0, 0, W - 140, 0, size, color, bold: bold, wrap: true);
            // A clipped label asks for no height.
            label.ClipText = false;
            label.CustomMinimumSize = new Vector2(W - 140, 0);
            label.VerticalAlignment = VerticalAlignment.Top;
        }
        foreach (var (title, lines) in Parts)
        {
            Line(title, 26, Gold, true);
            foreach (string line in lines) Line(line, 23, White, false);
            list.AddChild(new Control { CustomMinimumSize = new Vector2(0, 10) });
        }
        Btn(box, "Done", W - 250, H - 106, 190, 68, () => Closed?.Invoke(), true, 26).Name = "Done";
        StoneLook.Wear(box);
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(.85f * TitleArt.Scale(Size), Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        // Otherwise the field behind keeps the keys, Escape among them.
        FocusMode = FocusModeEnum.All;
        GrabFocus();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Keycode: Key.Escape }) return;
        GetViewport().SetInputAsHandled();
        Closed?.Invoke();
    }
}

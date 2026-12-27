using static CampCheck.UI.Folio;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The window with a checkbox for every expansion. The player opens and closes them for the private world of this computer. On a server
/// it shows what the host has opened.
/// </summary>
internal sealed partial class ExpansionsPage : Control
{
    private const int W = 1040, H = 800, RowHeight = 92;
    private readonly List<Button> _boxes = [];

    internal event Action? Closed;

    /// <param name="server">The name of the server the player is on, or null for the private world.</param>
    internal ExpansionsPage(string? server)
    {
        Name = "ExpansionsPage";
        MouseFilter = MouseFilterEnum.Stop;
        var dim = new ColorRect { Color = new Color(.012f, .016f, .026f, .72f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = Box(this, 0, 0, W, H, "101219", "433a2c", 16);
        Corners(box, W, H);
        Txt(box, "Expansions", 60, 36, 900, 72, 48, Gold, true);
        Rule(box, 60, 116, W - 120);
        Txt(box, server == null ? "Check an expansion to open it in this world. Each one needs those above it."
            : $"The host of {server} decides which expansions are open there.", 60, 132, W - 120, 40, 22, "d8d0c0");
        for (int i = 0; i < Expansions.Names.Length; i++)
        {
            int expansion = i;
            var row = Btn(box, "", 60, 190 + i * RowHeight, W - 120, RowHeight - 10, () => Choose(expansion));
            row.Name = $"Expansion{i}";
            row.Disabled = server != null || i == Expansions.Classic;
            Txt(row, Expansions.Names[i], 90, 8, 800, 40, 27, White, bold: true);
            Txt(row, i == Expansions.Classic ? "Always open" : Expansions.Brings[i], 90, 44, 820, 32, 20, Muted);
            var tick = Box(row, 26, 22, 38, 38, "07080c", "c9a662", 6);
            tick.MouseFilter = MouseFilterEnum.Ignore;
            Txt(tick, "✓", 0, 0, 38, 36, 27, Gold, bold: true, align: Center).Name = "Tick";
            _boxes.Add(row);
        }
        Btn(box, "Done", W - 250, H - 106, 190, 68, () => Closed?.Invoke(), true, 26).Name = "Done";
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(1.2f, Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
        Show(Expansions.Open);
        Expansions.Changed += Follow;
        TreeExited += () => Expansions.Changed -= Follow;
    }

    public override void _Ready() => SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

    private void Follow() => Show(Expansions.Open);

    /// <summary>Checking one opens those before it too, and unchecking closes the later ones too.</summary>
    private static void Choose(int expansion)
    {
        int open = Expansions.Has(expansion) ? expansion - 1 : expansion;
        Expansions.Private = open;
        Expansions.Set(open);
    }

    private void Show(int open)
    {
        for (int i = 0; i < _boxes.Count; i++) _boxes[i].FindChild("Tick", true, false)?.Set("visible", i <= open);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Keycode: Key.Escape }) return;
        GetViewport().SetInputAsHandled();
        Closed?.Invoke();
    }
}

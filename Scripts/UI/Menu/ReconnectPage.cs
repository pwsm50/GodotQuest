using static CampCheck.UI.Folio;
using Godot;

namespace CampCheck.UI;

/// <summary>Covers the world while the game looks for the server again.</summary>
internal sealed partial class ReconnectPage : CanvasLayer
{
    private const int W = 760, H = 330;

    /// <summary>The player does not want to wait.</summary>
    internal bool GivenUp { get; private set; }

    internal ReconnectPage(string server)
    {
        Layer = 95;
        Name = "ReconnectPage";
        var root = new Control { MouseFilter = Control.MouseFilterEnum.Stop, FocusMode = Control.FocusModeEnum.All };
        AddChild(root);
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var dim = new ColorRect { Color = new Color(.012f, .016f, .026f, .72f), MouseFilter = Control.MouseFilterEnum.Ignore };
        root.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var box = Box(root, 0, 0, W, H, "101219", "433a2c", 16);
        Corners(box, W, H);
        Txt(box, "Connection Lost", 40, 34, W - 80, 64, 42, Gold, true, Center);
        Txt(box, $"Looking for {server} again. Your character waits where you were.", 60, 116, W - 120, 76, 24, "d8d0c0", align: Center, wrap: true);
        Btn(box, "Log Out", W / 2 - 130, H - 104, 260, 68, () => GivenUp = true, size: 25).Name = "GiveUp";
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(1.3f, Math.Min((root.Size.X - 40) / W, (root.Size.Y - 40) / H));
            box.Position = (root.Size - box.Size * box.Scale) / 2;
        }
        root.Resized += Arrange;
        root.Ready += () => { Arrange(); root.GrabFocus(); };
    }

    // Nothing the player presses may reach the world behind.
    public override void _Input(InputEvent @event) { if (@event is InputEventKey) GetViewport().SetInputAsHandled(); }

    internal void GiveUpForTest() => GivenUp = true;
}

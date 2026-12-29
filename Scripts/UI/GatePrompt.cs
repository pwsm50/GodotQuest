using CampCheck.World;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The window at the entrance of a raid: into a private copy, or on into the open world. It goes away when the player does. docs/reference/raid-copies.md</summary>
internal partial class GatePrompt : CanvasLayer
{
    private const int Wide = 520, High = 190;
    private readonly Label _title, _detail;
    private readonly Button _private, _open;
    private Action? _enter, _stay;
    private Func<bool>? _still;

    internal string TitleForTest => _title.Text;
    internal string DetailForTest => _detail.Text;
    internal Button PrivateForTest => _private;
    internal Button OpenForTest => _open;

    internal GatePrompt()
    {
        Layer = 27;
        var root = Root(this, "GateRoot");
        var box = Box(root, 0, 0, Wide, High, "101219", "77603a", 14);
        box.MouseFilter = Control.MouseFilterEnum.Stop;
        _title = Txt(box, "", 20, 14, Wide - 40, 42, 23, Gold, true, Center);
        _detail = Txt(box, "", 20, 56, Wide - 40, 50, 18, Muted, align: Center, wrap: true);
        _private = Btn(box, "Private", 20, 120, 230, 52, () => Close(_enter), true, 21);
        _open = Btn(box, "", 270, 120, 230, 52, () => Close(_stay), size: 21);
        void Arrange() => box.Position = ((root.Size - box.Size) * new Vector2(.5f, .3f)).Max(Vector2.Zero);
        root.Resized += Arrange;
        Arrange();
        Hide();
    }

    /// <param name="still">The window goes away by itself once this is false.</param>
    internal void Ask(string title, string detail, string other, Action enter, Action stay, Func<bool> still)
    {
        (_title.Text, _detail.Text, _open.Text, _enter, _stay, _still) = (title, detail, other, enter, stay, still);
        Show();
    }

    private void Close(Action? then)
    {
        (_enter, _stay, _still) = (null, null, null);
        Hide();
        then?.Invoke();
    }

    public override void _Process(double delta)
    {
        if (Visible && _still?.Invoke() == false) Close(null);
    }

    public override void _Input(InputEvent input)
    {
        if (!Visible || input is not InputEventKey { Pressed: true } key || key.Keycode != Key.Escape && key.PhysicalKeycode != Key.Escape) return;
        Close(null);
        GetViewport().SetInputAsHandled();
    }
}

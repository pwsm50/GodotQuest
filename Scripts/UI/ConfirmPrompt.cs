using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Asks before something that cannot be taken back. Escape or a click elsewhere means no.</summary>
internal partial class ConfirmPrompt : CanvasLayer
{
    private const int Wide = 560, High = 214;
    private readonly Control _root;
    private readonly Label _title, _detail;
    private readonly Button _yes, _no;
    private Action? _done, _refused;

    internal string TitleForTest => _title.Text;
    internal string DetailForTest => _detail.Text;
    internal Button YesForTest => _yes;
    internal Button NoForTest => _no;

    internal ConfirmPrompt()
    {
        Layer = 49;
        _root = Root(this, "ConfirmRoot");
        _root.MouseFilter = Control.MouseFilterEnum.Stop;
        _root.GuiInput += e => { if (e is InputEventMouseButton { Pressed: true }) Close(false); };
        var box = Box(_root, 0, 0, Wide, High, "101219", "77603a", 14);
        box.MouseFilter = Control.MouseFilterEnum.Stop;
        _title = Txt(box, "", 20, 14, Wide - 40, 42, 23, Gold, true, Center);
        _detail = Txt(box, "", 20, 58, Wide - 40, 74, 18, Muted, align: Center, wrap: true);
        _yes = Btn(box, "", 20, 144, 250, 52, () => Close(true), true, 21);
        _no = Btn(box, "Keep it", 290, 144, 250, 52, () => Close(false), size: 21);
        void Arrange() => box.Position = ((_root.Size - box.Size) * new Vector2(.5f, .4f)).Max(Vector2.Zero);
        _root.Resized += Arrange;
        Arrange();
        Hide();
    }

    internal void Ask(string title, string detail, string yes, Action done, Action refused)
    {
        (_title.Text, _detail.Text, _yes.Text, _done, _refused) = (title, detail, yes, done, refused);
        Show();
    }

    private void Close(bool yes)
    {
        var then = yes ? _done : _refused;
        _done = _refused = null;
        Hide();
        then?.Invoke();
    }

    public override void _Input(InputEvent input)
    {
        if (!Visible || input is not InputEventKey { Pressed: true } key || key.Keycode != Key.Escape && key.PhysicalKeycode != Key.Escape) return;
        Close(false);
        GetViewport().SetInputAsHandled();
    }
}

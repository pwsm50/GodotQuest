using CampCheck.Game.Content;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The window at the entrance of a dungeon or raid: into one of the private copies that are open to the player, or on into the open world. It goes away when the player does. docs/reference/raid-copies.md</summary>
internal partial class GatePrompt : CanvasLayer
{
    private const int Wide = 520, Row = 62, LineLetters = 50;
    private const double LookSeconds = 2;
    private readonly Control _root;
    private readonly Panel _box;
    private readonly Label _title, _detail;
    private readonly Button _open;
    private readonly List<Button> _private = [];
    private IReadOnlyList<CopyChoice> _choices = [];
    private Action<CopyPick>? _enter;
    private Action? _stay, _look;
    private Func<bool>? _still;
    private double _lookIn;

    internal string TitleForTest => _title.Text;
    internal string DetailForTest => _detail.Text;
    internal IReadOnlyList<CopyChoice> ChoicesForTest => _choices;
    internal Button PrivateForTest => _private[0];
    internal Button ButtonForTest(CopyPick pick) => _private[_choices.ToList().FindIndex(c => c.Pick == pick)];
    internal Button OpenForTest => _open;

    internal GatePrompt()
    {
        Layer = 27;
        _root = Root(this, "GateRoot");
        _box = Box(_root, 0, 0, Wide, 190, "101219", "77603a", 14);
        _box.MouseFilter = Control.MouseFilterEnum.Stop;
        _title = Txt(_box, "", 20, 14, Wide - 40, 42, 23, Gold, true, Center);
        _detail = Txt(_box, "", 20, 56, Wide - 40, 56, 18, Muted, align: Center, wrap: true);
        _open = Btn(_box, "", 20, 120, Wide - 40, 52, () => { var stay = _stay; Close(); stay?.Invoke(); }, size: 21);
        _root.Resized += Arrange;
        Arrange();
        Hide();
    }

    private void Arrange()
    {
        // Two lines have room as it is, a third needs more.
        int lines = _detail.Text.Split('\n').Sum(l => (l.Length + LineLetters - 1) / LineLetters);
        float y = lines == 0 ? 68 : 120 + Math.Max(0, lines - 2) * 26;
        _detail.Size = new(Wide - 40, y - 64);
        foreach (var button in _private) { button.Position = new(20, y); y += Row; }
        _open.Position = new(20, y);
        _box.Size = new(Wide, y + Row + 8);
        _box.Position = ((_root.Size - _box.Size) * new Vector2(.5f, .3f)).Max(Vector2.Zero);
    }

    /// <param name="still">The window goes away by itself once this is false.</param>
    /// <param name="look">Asks which private copies there are now. The answer goes to <see cref="Offer"/>.</param>
    internal void Ask(string title, string other, Action<CopyPick> enter, Action stay, Func<bool> still, Action look)
    {
        (_title.Text, _open.Text, _enter, _stay, _still, _look, _lookIn) = (title, other, enter, stay, still, look, LookSeconds);
        Offer("", []);
        Show();
    }

    internal void Offer(string detail, IReadOnlyList<CopyChoice> choices)
    {
        // A button that only shows another number stays, so that a click on it is not lost.
        if (!choices.Select(c => c.Pick).SequenceEqual(_choices.Select(c => c.Pick)))
        {
            foreach (var old in _private) { _box.RemoveChild(old); old.QueueFree(); }
            _private.Clear();
            foreach (var pick in choices.Select(c => c.Pick)) _private.Add(Btn(_box, "", 20, 0, Wide - 40, 52, () => { var enter = _enter; Close(); enter?.Invoke(pick); }, true, 21));
        }
        (_choices, _detail.Text) = (choices, detail);
        for (int i = 0; i < choices.Count; i++) _private[i].Text = choices[i].Text;
        Arrange();
    }

    private void Close()
    {
        (_enter, _stay, _still, _look) = (null, null, null, null);
        Hide();
    }

    public override void _Process(double delta)
    {
        if (!Visible) return;
        if (_still?.Invoke() == false) { Close(); return; }
        if ((_lookIn -= delta) > 0) return;
        _lookIn = LookSeconds;
        _look?.Invoke();
    }

    public override void _Input(InputEvent input)
    {
        if (!Visible || input is not InputEventKey { Pressed: true } key || key.Keycode != Key.Escape && key.PhysicalKeycode != Key.Escape) return;
        Close();
        GetViewport().SetInputAsHandled();
    }
}

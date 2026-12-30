using static CampCheck.UI.Folio;
using CampCheck.Net;
using Godot;

namespace CampCheck.UI;

/// <summary>Where a player gives their account on a server another password.</summary>
internal sealed partial class PasswordPage : Control
{
    private const int W = 900, H = 580;
    private readonly LineEdit _old, _new, _again;
    private readonly Label _status;
    private readonly Button _change, _back;
    private bool _busy;

    internal event Action? Closed;
    /// <summary>The old password and the new one.</summary>
    internal event Action<string, string>? Confirmed;

    internal PasswordPage(string server, string account)
    {
        Name = "PasswordPage";
        MouseFilter = MouseFilterEnum.Stop;
        var dim = new ColorRect { Color = new Color(.012f, .016f, .026f, .8f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = Box(this, 0, 0, W, H, "101219", "433a2c", 16);
        Corners(box, W, H);
        Txt(box, "Change Password", 60, 36, W - 120, 72, 48, Gold, true);
        Rule(box, 60, 116, W - 120);
        Txt(box, $"For your account {account} on {server}", 60, 130, W - 120, 40, 23, Muted);
        int y = 186;
        LineEdit Entry(string name, string id, string hint)
        {
            Txt(box, name, 60, y, 280, 58, 25, "d8d0c0");
            var edit = At(box, new LineEdit { Name = id, PlaceholderText = hint, Secret = true, MaxLength = 100 }, 340, y, W - 400, 58);
            Field(edit, 25);
            edit.TextChanged += _ => Refresh();
            edit.TextSubmitted += _ => Submit();
            y += 72;
            return edit;
        }
        _old = Entry("Old password", "OldPassword", "");
        _new = Entry("New password", "NewPassword", "At least 8 characters");
        _again = Entry("New password again", "NewAgain", "");
        _status = Txt(box, "", 60, y, W - 120, 64, 22, "e8cf97", align: Center, wrap: true);
        _change = Btn(box, "Change Password", 60, H - 106, 330, 68, Submit, true, 26);
        _change.Name = "ChangePassword";
        _back = Btn(box, "Back", W - 250, H - 106, 190, 68, Close, size: 25);
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(.85f * TitleArt.Scale(Size), Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
        Refresh();
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _old.GrabFocus();
    }

    private void Refresh()
    {
        _change.Disabled = _busy || _old.Text == "" || _new.Text == "" || _again.Text == "";
        _back.Disabled = _busy;
        foreach (var edit in new[] { _old, _new, _again }) edit.Editable = !_busy;
    }

    private void Submit()
    {
        if (_change.Disabled) return;
        string? wrong = _new.Text != _again.Text ? "The two new passwords are not the same." : ServerStore.WhyNotPassword(_new.Text);
        if (wrong != null) { _status.Text = wrong; return; }
        _busy = true;
        _status.Text = "Changing…";
        Refresh();
        Confirmed?.Invoke(_old.Text, _new.Text);
    }

    /// <summary>What the server said. Null when the password is changed.</summary>
    internal void Report(string? problem)
    {
        _busy = false;
        _status.Text = problem ?? "Your password is changed. Use the new one from now on.";
        if (problem == null) foreach (var edit in new[] { _old, _new, _again }) edit.Clear();
        Refresh();
    }

    internal string StatusForTest => _status.Text;

    private void Close()
    {
        if (!_busy) Closed?.Invoke();
    }

    // Character select behind this must not see any key.
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        GetViewport().SetInputAsHandled();
        if (@event is InputEventKey { Pressed: true, Keycode: Key.Escape }) Close();
    }
}

using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>What the game asks about before it does it. The player can turn each one off by itself. The names are in the settings file.</summary>
internal enum Question { DropItem, DeleteItem, DeleteMacro, LeaveBySpell, LeaveGuild, RemoveMember, HandOverGuild, RemoveRank, CancelEvent, EndGuild }

/// <summary>
/// The one window that asks "are you sure". Every question has a box "Never ask again", and Options, Gameplay lists them all to turn
/// them on again. Wishes of other players, such as invitations, are no questions of this kind. docs/reference/questions.md
/// </summary>
internal partial class ConfirmPrompt : CanvasLayer
{
    /// <summary>What the options call each question. All of them are listed there in this order.</summary>
    internal static readonly (Question Kind, string Option)[] All =
    [
        (Question.DropItem, "Ask before dropping items"), (Question.DeleteItem, "Ask before destroying items"), (Question.DeleteMacro, "Ask before deleting macros"),
        (Question.LeaveBySpell, "Ask before your own spell takes you away"), (Question.LeaveGuild, "Ask before leaving the guild"), (Question.RemoveMember, "Ask before removing a guild member"),
        (Question.HandOverGuild, "Ask before making somebody else guild leader"), (Question.RemoveRank, "Ask before removing a guild rank"), (Question.CancelEvent, "Ask before canceling a guild event"),
        (Question.EndGuild, "Ask before ending the guild"),
    ];

    private const int Wide = 560, High = 252;
    private readonly GameSettings _settings;
    private readonly Control _root;
    private readonly Label _title, _detail;
    private readonly Button _yes, _no;
    private readonly CheckBox _never;
    private Question _kind;
    private Action? _done, _refused;
    private Func<bool>? _still;

    internal string TitleForTest => _title.Text;
    internal string DetailForTest => _detail.Text;
    internal Button YesForTest => _yes;
    internal Button NoForTest => _no;
    internal CheckBox NeverForTest => _never;

    internal ConfirmPrompt(GameSettings settings)
    {
        _settings = settings;
        Layer = 49;
        _root = Root(this, "ConfirmRoot");
        _root.MouseFilter = Control.MouseFilterEnum.Stop;
        _root.GuiInput += e => { if (e is InputEventMouseButton { Pressed: true }) Close(false); };
        var box = Box(_root, 0, 0, Wide, High, "101219", "77603a", 14);
        box.MouseFilter = Control.MouseFilterEnum.Stop;
        _title = Txt(box, "", 20, 14, Wide - 40, 42, 23, Gold, true, Center);
        _detail = Txt(box, "", 20, 58, Wide - 40, 74, 18, Muted, align: Center, wrap: true);
        _never = At(box, new CheckBox { Text = "Never ask again", FocusMode = Control.FocusModeEnum.None }, 0, 0, 0, 0);
        // Godot's own empty box is as dark as the window.
        _never.AddThemeIconOverride("unchecked", Tick(false));
        _never.AddThemeIconOverride("checked", Tick(true));
        foreach (string color in new[] { "checkbox_checked_color", "checkbox_unchecked_color" }) _never.AddThemeColorOverride(color, Colors.White);
        _never.AddThemeFontOverride("font", Typeface(false, false, 0));
        _never.AddThemeFontSizeOverride("font_size", 18);
        _never.Size = _never.GetCombinedMinimumSize();
        _never.Position = new Vector2((Wide - _never.Size.X) / 2, 158 - _never.Size.Y / 2);
        _yes = Btn(box, "", 20, 182, 250, 52, () => Close(true), true, 21);
        _no = Btn(box, "", 290, 182, 250, 52, () => Close(false), size: 21);
        void Arrange() => box.Position = ((_root.Size - box.Size) * new Vector2(.5f, .4f)).Max(Vector2.Zero);
        _root.Resized += Arrange;
        Arrange();
        Hide();
    }

    /// <summary>Asks, or does it at once when the player has turned this question off.</summary>
    /// <param name="still">The question goes away by itself, as a no, once this is false.</param>
    internal void Ask(Question kind, string title, string detail, string yes, string no, Action done, Action? refused = null, Func<bool>? still = null)
    {
        // Only one at a time.
        if (Visible) Close(false);
        if (!_settings.Asks(kind)) { done(); return; }
        (_kind, _title.Text, _detail.Text, _yes.Text, _no.Text, _done, _refused, _still) = (kind, title, detail, yes, no, done, refused, still);
        _never.ButtonPressed = false;
        Show();
    }

    private void Close(bool yes)
    {
        // A no with the box checked must not turn into a yes the next time.
        if (yes && _never.ButtonPressed)
        {
            _settings.SetAsks(_kind, false);
            _settings.Save();
        }
        var then = yes ? _done : _refused;
        (_done, _refused, _still) = (null, null, null);
        Hide();
        then?.Invoke();
    }

    public override void _Process(double delta)
    {
        if (Visible && _still?.Invoke() == false) Close(false);
    }

    public override void _Input(InputEvent input)
    {
        if (!Visible || input is not InputEventKey { Pressed: true } key || key.Keycode != Key.Escape && key.PhysicalKeycode != Key.Escape) return;
        Close(false);
        GetViewport().SetInputAsHandled();
    }

    private static ImageTexture Tick(bool on)
    {
        var picture = new Image();
        string mark = on ? "<path d='M6 12.5l4 4 8-9' fill='none' stroke='#f0d48a' stroke-width='3'/>" : "";
        picture.LoadSvgFromString($"<svg xmlns='http://www.w3.org/2000/svg' width='24' height='24'><rect x='2' y='2' width='20' height='20' rx='4' fill='#1a1b22' stroke='#b39a66' stroke-width='2'/>{mark}</svg>");
        return ImageTexture.CreateFromImage(picture);
    }
}

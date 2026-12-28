using Godot;

namespace CampCheck.UI;

/// <summary>
/// The wait of an ability on its hotbar picture. A shade covers the picture and draws back from the bottom to the top
/// with a hard edge, and small digits tell the minutes and seconds left. See docs/reference/controls.md#cooldowns-on-the-hotbar.
/// </summary>
internal sealed partial class CooldownShade : Control
{
    private readonly ColorRect _shade;
    private readonly Label _time;

    /// <param name="picture">The picture to cover.</param>
    /// <param name="side">How large it is.</param>
    internal CooldownShade(Control picture, int side)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
        Size = new(side, side);
        _shade = new ColorRect { Color = new Color(.02f, .02f, .04f, .72f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(_shade);
        // The bottom right corner belongs to the number on a stack.
        _time = Folio.Txt(this, "", 3, 0, side - 3, 20, 15, Folio.White, bold: true);
        _time.AddThemeColorOverride("font_outline_color", Colors.Black);
        _time.AddThemeConstantOverride("outline_size", 5);
        picture.AddChild(this);
    }

    internal float ShadeHeight => Visible ? _shade.Size.Y : 0f;
    internal string Time => Visible ? _time.Text : "";

    /// <param name="seconds">How long it still takes. None hides everything.</param>
    /// <param name="share">How much of the whole wait that is, from 1 down to 0.</param>
    internal void Set(float seconds, float share)
    {
        Visible = seconds > 0f;
        if (!Visible) return;
        _shade.Size = new(Size.X, Size.Y * share);
        string text = Clock(seconds);
        if (_time.Text != text) _time.Text = text;
    }

    /// <summary>Minutes and seconds, rounded up so that it never reads 0:00 while there is a wait.</summary>
    internal static string Clock(float seconds)
    {
        int whole = (int)MathF.Ceiling(seconds);
        return $"{whole / 60}:{whole % 60:00}";
    }
}

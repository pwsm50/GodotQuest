using Godot;

namespace CampCheck.UI;

/// <summary>
/// The key of a hotbar slot, in the top right corner. The time of a wait has the top left one and the number on a stack the
/// bottom right one. See docs/reference/controls.md#keys-on-the-hotbar.
/// </summary>
internal sealed partial class KeyLabel : Label
{
    /// <param name="slot">The slot. Its pictures come and go beneath the label.</param>
    /// <param name="side">How large the slot is.</param>
    internal KeyLabel(Control slot, int side)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 1;
        HorizontalAlignment = HorizontalAlignment.Right;
        AddThemeFontOverride("font", Folio.Typeface(false, true, 0));
        AddThemeFontSizeOverride("font_size", 17);
        AddThemeColorOverride("font_color", new Color(Folio.White));
        AddThemeColorOverride("font_outline_color", Colors.Black);
        AddThemeConstantOverride("outline_size", 5);
        // It lies on pictures, which no theme changes.
        Skin.Colored(this);
        slot.AddChild(this);
        (Position, Size) = (new(3, 2), new(side - 9, 20));
        Write("");
    }

    internal void Write(string text)
    {
        if (Text != text) Text = text;
        Beside("");
    }

    /// <summary>Makes room for a long time of a wait, such as 144:00. There is space for about six letters.</summary>
    internal void Beside(string time)
    {
        bool show = Text != "" && time.Length + Text.Length <= 6;
        if (Visible != show) Visible = show;
    }
}

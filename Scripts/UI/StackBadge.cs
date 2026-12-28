using Godot;

namespace CampCheck.UI;

/// <summary>How many there are of an item, in the bottom right corner of its picture. Every window with stacks uses this one.</summary>
internal sealed partial class StackBadge : Label
{
    /// <param name="item">What it lies on: a slot or a picture.</param>
    /// <param name="side">How large the item is there.</param>
    internal StackBadge(Control item, int side)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        // Above a picture that is added to the slot later.
        ZIndex = 1;
        AddThemeFontOverride("font", Folio.Typeface(false, true, 0));
        // Small pictures need larger digits for their size.
        AddThemeFontSizeOverride("font_size", Math.Max(21, Mathf.RoundToInt(side * .27f)));
        AddThemeColorOverride("font_color", Colors.White);
        var back = Folio.Style("06080dc8", "00000000", Math.Max(3, side / 16), 0);
        back.ContentMarginLeft = back.ContentMarginRight = side * .06f;
        AddThemeStyleboxOverride("normal", back);
        item.AddChild(this);
        int inset = Math.Max(2, side / 24);
        (AnchorLeft, AnchorTop, AnchorRight, AnchorBottom) = (1, 1, 1, 1);
        (OffsetLeft, OffsetTop, OffsetRight, OffsetBottom) = (-inset, -inset, -inset, -inset);
        (GrowHorizontal, GrowVertical) = (GrowDirection.Begin, GrowDirection.Begin);
        Write("");
    }

    /// <summary>One alone needs no number.</summary>
    internal void Count(int count) => Write(count > 1 ? count.ToString() : "");

    internal void Write(string text)
    {
        if (Text != text) Text = text;
        Visible = text != "";
    }
}

using Godot;

namespace CampCheck.UI;

/// <summary>
/// The grey stone of EverQuest's first windows, for the title screen while the game has its own look. It is the frame of the theme Old Norrath.
/// With a theme chosen, that dresses the title screen as it does everything else, and this does nothing.
/// </summary>
internal static class StoneLook
{
    private static readonly StringName[] Boxes = ["panel", "normal", "hover", "pressed", "disabled", "focus", "hover_pressed"];

    /// <summary>Everything in there, once. Parts that are made anew need it again.</summary>
    internal static void Wear(Control root)
    {
        if (Skin.Current != null) return;
        var stone = Skin.Of(UiTheme.OldNorrath);
        Dress(root, stone, false);
    }

    private static void Dress(Control part, Skin stone, bool nested)
    {
        bool button = part is BaseButton or LineEdit;
        StyleBoxFlat? ground = null;
        foreach (var name in Boxes)
        {
            if (!part.HasThemeStyleboxOverride(name) || part.GetThemeStylebox(name) is not StyleBoxFlat own) continue;
            if (name == Boxes[0] || name == Boxes[1]) ground = own;
            part.AddThemeStyleboxOverride(name, new SkinBox(own, name.ToString(), button, nested, false, stone));
        }
        if (part is Button { Flat: false } && ground != null)
        {
            part.AddThemeColorOverride("font_color", new Color(Skin.IsChosen(ground.BgColor) ? stone.ChosenInk : stone.ButtonInk));
            part.AddThemeColorOverride("font_hover_color", new Color(stone.Tones.Title));
            part.AddThemeColorOverride("font_pressed_color", new Color(stone.ChosenInk));
            part.AddThemeColorOverride("font_disabled_color", new Color(stone.ButtonInk) with { A = .45f });
        }
        else if (part is Label && part.HasThemeColorOverride("font_color") && part.GetThemeColor("font_color") != new Color(Folio.Gold)) part.AddThemeColorOverride("font_color", Skin.Text(part.GetThemeColor("font_color"), stone.Tones));
        if (part is LineEdit) part.AddThemeColorOverride("font_color", Colors.White);
        if (part is ColorRect line) line.Color = new Color("1d1d1fcc");
        foreach (var child in part.GetChildren().OfType<Control>()) Dress(child, stone, nested || ground != null && part is Panel);
    }
}

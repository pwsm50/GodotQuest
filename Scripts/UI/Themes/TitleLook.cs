using Godot;

namespace CampCheck.UI;

/// <summary>
/// The windows of the title screen always look like the theme Clean Slate (Paul's choice), whichever theme the player has for the game.
/// </summary>
internal static class TitleLook
{
    private static readonly StringName[] Boxes = ["panel", "normal", "hover", "pressed", "disabled", "focus", "hover_pressed"];
    internal static Skin Skin => Skin.Of(UiTheme.Clean);

    /// <summary>Everything in there, once. Parts that are made anew need it again.</summary>
    internal static void Wear(Control root)
    {
        // No theme may dress it again.
        Skin.Alone(root);
        Dress(root, Skin, false, null);
    }

    /// <param name="on">The chosen button that a text lies on.</param>
    private static void Dress(Control part, Skin skin, bool nested, StyleBoxFlat? on)
    {
        bool button = part is BaseButton or LineEdit;
        StyleBoxFlat? ground = null;
        foreach (var name in Boxes)
        {
            if (!part.HasThemeStyleboxOverride(name) || part.GetThemeStylebox(name) is not StyleBoxFlat own) continue;
            if (name == Boxes[0] || name == Boxes[1]) ground = own;
            part.AddThemeStyleboxOverride(name, new SkinBox(own, name.ToString(), button, nested, false, skin));
        }
        var ink = part.HasThemeColorOverride("font_color") ? part.GetThemeColor("font_color") : Colors.White;
        if (part is Button { Flat: false } && ground != null)
        {
            part.AddThemeColorOverride("font_color", new Color(Skin.IsChosen(ground.BgColor) ? skin.ChosenInk : skin.ButtonInk));
            part.AddThemeColorOverride("font_hover_color", new Color(skin.Tones.Title));
            part.AddThemeColorOverride("font_pressed_color", new Color(skin.ChosenInk));
            part.AddThemeColorOverride("font_disabled_color", new Color(skin.ButtonInk) with { A = .45f });
        }
        else if (part is Label) part.AddThemeColorOverride("font_color", on != null && Skin.IsChosen(on.BgColor) ? new Color(skin.ChosenInk) : Skin.Text(ink, skin.Tones));
        else if (part is LineEdit) part.AddThemeColorOverride("font_color", new Color(skin.Tones.Ink));
        else if (part is ColorRect line) line.Color = new Color(skin.Tones.Line);
        if (part is Label or LineEdit or BaseButton)
        {
            var (title, bold, spacing) = part.HasThemeFontOverride("font") ? Dresser.Look(part.GetThemeFont("font")) : (false, false, 0);
            part.AddThemeFontOverride("font", skin.Typeface(title, bold, spacing));
        }
        foreach (var child in part.GetChildren().OfType<Control>()) Dress(child, skin, nested || ground != null && part is Panel, part is Button ? ground : null);
    }
}

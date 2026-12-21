using Godot;

namespace CampCheck.UI;

/// <summary>Classic dark-stone and gold-brass styling helpers for the main menu and creation screen.</summary>
internal static class MenuStyles
{
    public static readonly Color Parchment = new(0.94f, 0.89f, 0.80f, 1f);
    public static readonly Color Dim = new(0.64f, 0.64f, 0.62f, 1f);
    public static readonly Color Deep = new(0.025f, 0.032f, 0.048f, 0.97f);
    public static readonly Color PanelDark = new(0.048f, 0.060f, 0.086f, 0.96f);
    public static readonly Color FieldBg = new(0.018f, 0.024f, 0.036f, 1f);
    public static readonly Color Gold = UiKit.Gold;
    public static readonly Color Green = new(0.55f, 0.88f, 0.55f, 1f);
    public static readonly Color Red = new(0.95f, 0.48f, 0.42f, 1f);

    public static StyleBoxFlat Box(Color bg, Color border, int borderWidth = 2, int radius = 5, int padH = 14, int padV = 8)
    {
        return new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            BorderWidthLeft = borderWidth,
            BorderWidthTop = borderWidth,
            BorderWidthRight = borderWidth,
            BorderWidthBottom = borderWidth,
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
            CornerRadiusBottomLeft = radius,
            CornerRadiusBottomRight = radius,
            ContentMarginLeft = padH,
            ContentMarginTop = padV,
            ContentMarginRight = padH,
            ContentMarginBottom = padV,
            ShadowColor = new Color(0f, 0f, 0f, 0.35f),
            ShadowSize = 4,
        };
    }

    public static StyleBoxFlat PanelBox(bool light = false)
    {
        return Box(light ? PanelDark : Deep, new Color(0.42f, 0.35f, 0.23f, 0.95f), 2, 8, 20, 18);
    }

    public static StyleBoxFlat RowBox()
    {
        return Box(new Color(0.07f, 0.085f, 0.115f, 0.72f), new Color(0.24f, 0.24f, 0.24f, 0.55f), 1, 4, 10, 6);
    }

    public static void StyleButton(Button button, bool primary = false, int fontSize = 21, int minHeight = 46)
    {
        Color bg = primary ? new Color(0.28f, 0.21f, 0.10f, 1f) : new Color(0.10f, 0.12f, 0.16f, 1f);
        Color hover = primary ? new Color(0.40f, 0.30f, 0.14f, 1f) : new Color(0.16f, 0.19f, 0.25f, 1f);
        Color pressed = primary ? new Color(0.20f, 0.15f, 0.07f, 1f) : new Color(0.07f, 0.085f, 0.12f, 1f);
        Color border = primary ? Gold : new Color(0.42f, 0.39f, 0.33f, 0.9f);
        button.AddThemeStyleboxOverride("normal", Box(bg, border, primary ? 2 : 1, 4, 14, 8));
        button.AddThemeStyleboxOverride("hover", Box(hover, Gold, 2, 4, 14, 8));
        button.AddThemeStyleboxOverride("pressed", Box(pressed, Gold, 2, 4, 14, 8));
        button.AddThemeStyleboxOverride("disabled", Box(new Color(0.06f, 0.065f, 0.075f, 0.8f), new Color(0.22f, 0.22f, 0.22f, 0.6f), 1, 4, 14, 8));
        button.AddThemeStyleboxOverride("focus", Box(hover, Gold, 2, 4, 14, 8));
        button.AddThemeColorOverride("font_color", Parchment);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeColorOverride("font_pressed_color", Gold);
        button.AddThemeColorOverride("font_focus_color", Colors.White);
        button.AddThemeColorOverride("font_hover_pressed_color", Gold);
        button.AddThemeColorOverride("font_disabled_color", new Color(0.45f, 0.45f, 0.45f, 0.8f));
        button.AddThemeFontSizeOverride("font_size", fontSize);
        button.CustomMinimumSize = new Vector2(button.CustomMinimumSize.X, minHeight);
        button.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
    }

    public static void StyleOption(OptionButton option, int fontSize = 21)
    {
        option.AddThemeStyleboxOverride("normal", Box(FieldBg, new Color(0.42f, 0.39f, 0.33f, 0.9f), 1, 4, 12, 7));
        option.AddThemeStyleboxOverride("hover", Box(new Color(0.08f, 0.10f, 0.14f, 1f), Gold, 1, 4, 12, 7));
        option.AddThemeStyleboxOverride("pressed", Box(new Color(0.05f, 0.065f, 0.095f, 1f), Gold, 1, 4, 12, 7));
        option.AddThemeStyleboxOverride("focus", Box(new Color(0.08f, 0.10f, 0.14f, 1f), Gold, 1, 4, 12, 7));
        option.AddThemeColorOverride("font_color", Parchment);
        option.AddThemeColorOverride("font_hover_color", Colors.White);
        option.AddThemeColorOverride("font_pressed_color", Gold);
        option.AddThemeColorOverride("font_focus_color", Colors.White);
        option.AddThemeFontSizeOverride("font_size", fontSize);
        option.CustomMinimumSize = new Vector2(option.CustomMinimumSize.X, 44);
        option.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
    }

    public static void StyleField(LineEdit field, int fontSize = 22)
    {
        field.AddThemeStyleboxOverride("normal", Box(FieldBg, new Color(0.42f, 0.39f, 0.33f, 0.9f), 1, 4, 12, 8));
        field.AddThemeStyleboxOverride("focus", Box(new Color(0.045f, 0.06f, 0.09f, 1f), Gold, 2, 4, 12, 8));
        field.AddThemeColorOverride("font_color", Parchment);
        field.AddThemeColorOverride("font_placeholder_color", new Color(0.48f, 0.48f, 0.48f, 0.9f));
        field.AddThemeColorOverride("caret_color", Gold);
        field.AddThemeColorOverride("selection_color", new Color(0.35f, 0.30f, 0.18f, 0.8f));
        field.AddThemeFontSizeOverride("font_size", fontSize);
        field.CustomMinimumSize = new Vector2(field.CustomMinimumSize.X, 46);
    }

    public static Label Label(string text, int fontSize, Color? color = null, bool wrap = false, bool outline = false)
    {
        var label = UiKit.Label(text, fontSize, color ?? Parchment, outline);
        if (wrap)
        {
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        }
        return label;
    }

    public static HSeparator Divider()
    {
        var sep = new HSeparator { MouseFilter = Control.MouseFilterEnum.Ignore };
        sep.AddThemeConstantOverride("separation", 12);
        var line = new StyleBoxFlat { BgColor = new Color(0.45f, 0.37f, 0.23f, 0.55f), ContentMarginTop = 1, ContentMarginBottom = 1 };
        sep.AddThemeStyleboxOverride("separator", line);
        return sep;
    }
}

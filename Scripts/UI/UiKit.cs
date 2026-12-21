using Godot;

namespace CampCheck.UI;

/// <summary>Small visual kit for the Phase 0 HUD. Keeps the look consistent without external theme assets.</summary>
public static class UiKit
{
    public static readonly Color Gold = new(0.91f, 0.78f, 0.47f, 1f);
    public static readonly Color Text = new(0.93f, 0.91f, 0.85f, 1f);
    public static readonly Color Muted = new(0.62f, 0.65f, 0.68f, 1f);
    public static readonly Color PanelBg = new(0.045f, 0.06f, 0.085f, 0.86f);
    public static readonly Color PanelSolid = new(0.045f, 0.06f, 0.085f, 0.96f);
    public static readonly Color PanelBorder = new(0.38f, 0.33f, 0.25f, 0.95f);
    public static readonly Color Good = new(0.49f, 0.86f, 0.52f, 1f);
    public static readonly Color Bad = new(0.95f, 0.43f, 0.39f, 1f);
    public static readonly Color Accent = new(0.40f, 0.64f, 0.90f, 1f);
    public static readonly Color BarBg = new(0.015f, 0.02f, 0.03f, 0.95f);
    public static readonly Color HpRed = new(0.72f, 0.20f, 0.20f, 1f);
    public static readonly Color ManaBlue = new(0.20f, 0.42f, 0.82f, 1f);
    public static readonly Color StaminaGold = new(0.80f, 0.65f, 0.22f, 1f);
    public static readonly Color TargetRed = new(0.78f, 0.31f, 0.22f, 1f);

    public static StyleBoxFlat PanelStyle(Color? bg = null, Color? border = null, int radius = 10, int borderWidth = 2, int padding = 14)
    {
        Color background = bg ?? PanelBg;
        Color edge = border ?? PanelBorder;
        var s = new StyleBoxFlat
        {
            BgColor = background,
            BorderColor = edge,
            BorderWidthLeft = borderWidth,
            BorderWidthTop = borderWidth,
            BorderWidthRight = borderWidth,
            BorderWidthBottom = borderWidth,
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
            CornerRadiusBottomLeft = radius,
            CornerRadiusBottomRight = radius,
            ContentMarginLeft = padding,
            ContentMarginTop = padding,
            ContentMarginRight = padding,
            ContentMarginBottom = padding,
            ShadowColor = new Color(0f, 0f, 0f, 0.35f),
            ShadowSize = 6,
        };
        return s;
    }

    public static Label Label(string text, int fontSize, Color? color = null, bool outline = true)
    {
        var label = new Label { Text = text, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? Text);
        if (outline)
        {
            label.AddThemeColorOverride("font_outline_color", new Color(0f, 0f, 0f, 0.75f));
            label.AddThemeConstantOverride("outline_size", 4);
        }
        return label;
    }

    public static PanelContainer Panel(Control child, StyleBoxFlat? style = null)
    {
        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        panel.AddThemeStyleboxOverride("panel", style ?? PanelStyle());
        panel.AddChild(child);
        return panel;
    }

    public static VBoxContainer VBox(int separation = 6)
    {
        return new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill }.WithSeparation(separation);
    }

    public static HBoxContainer HBox(int separation = 8)
    {
        return new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill }.WithSeparation(separation);
    }

    private static T WithSeparation<T>(this T box, int separation) where T : BoxContainer
    {
        box.AddThemeConstantOverride("separation", separation);
        return box;
    }

    public static Control Spacer(bool expand = true)
    {
        return new Control
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = expand ? new Vector2(1, 1) : Vector2.Zero,
            SizeFlagsHorizontal = expand ? Control.SizeFlags.ExpandFill : Control.SizeFlags.ShrinkBegin,
        };
    }

    public static ProgressBar Progress(Color fill, float height, int width = 0)
    {
        var bar = new ProgressBar
        {
            MinValue = 0,
            MaxValue = 100,
            Value = 100,
            ShowPercentage = false,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(width, height),
            SizeFlagsHorizontal = width <= 0 ? Control.SizeFlags.ExpandFill : Control.SizeFlags.ShrinkBegin,
        };
        var bg = new StyleBoxFlat { BgColor = BarBg, CornerRadiusTopLeft = 4, CornerRadiusTopRight = 4, CornerRadiusBottomLeft = 4, CornerRadiusBottomRight = 4 };
        var fg = new StyleBoxFlat { BgColor = fill, CornerRadiusTopLeft = 4, CornerRadiusTopRight = 4, CornerRadiusBottomLeft = 4, CornerRadiusBottomRight = 4 };
        bar.AddThemeStyleboxOverride("background", bg);
        bar.AddThemeStyleboxOverride("fill", fg);
        return bar;
    }

    /// <summary>A fixed-width bar with centered text overlay. Update the label separately.</summary>
    public static ProgressBar Bar(Color fill, float height, int width, out Label textLabel, string initialText = "")
    {
        ProgressBar bar = Progress(fill, height, width);
        textLabel = Label(initialText, 16, Text, true);
        textLabel.HorizontalAlignment = HorizontalAlignment.Center;
        textLabel.VerticalAlignment = VerticalAlignment.Center;
        textLabel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        textLabel.OffsetLeft = 0; textLabel.OffsetTop = -2; textLabel.OffsetRight = 0; textLabel.OffsetBottom = -2;
        bar.AddChild(textLabel);
        return bar;
    }

    public static void Place(Control control, Control.LayoutPreset preset, float left, float top, float right, float bottom)
    {
        control.SetAnchorsPreset(preset);
        control.OffsetLeft = left;
        control.OffsetTop = top;
        control.OffsetRight = right;
        control.OffsetBottom = bottom;
    }
}

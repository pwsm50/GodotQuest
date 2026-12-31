using static CampCheck.UI.Folio;
using Godot;

namespace CampCheck.UI;

/// <summary>What the screens in front of the world share: shades that fade into the picture, bare rows and the big button.</summary>
internal static class MenuStyles
{
    private const string Clear = "00000000";

    internal static GradientTexture2D Ramp(Color color, Vector2 from, Vector2 to, float middle = .42f) => new()
    {
        Width = 128, Height = 128, FillFrom = from, FillTo = to,
        // The middle stop makes the end of the shade invisible.
        Gradient = new Gradient { Offsets = [0f, .45f, 1f], Colors = [color, color with { A = color.A * middle }, color with { A = 0f }] },
    };

    /// <summary>Darkens one side of the picture, so that text on it can be read.</summary>
    /// <param name="reach">How far the shade goes into the picture.</param>
    /// <param name="middle">How much of it is left halfway.</param>
    internal static void Shade(Control page, Side side, float strength, int reach, float middle = .42f)
    {
        var (preset, from, to) = side switch
        {
            Side.Left => (Control.LayoutPreset.LeftWide, new Vector2(0, 0), new Vector2(1, 0)),
            Side.Right => (Control.LayoutPreset.RightWide, new Vector2(1, 0), new Vector2(0, 0)),
            _ => (Control.LayoutPreset.BottomWide, new Vector2(0, 1), new Vector2(0, 0)),
        };
        var shade = Picture(Ramp(new Color(.012f, .016f, .026f, strength), from, to, middle));
        page.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(preset);
        if (side == Side.Left) shade.OffsetRight = reach;
        else if (side == Side.Right) shade.OffsetLeft = -reach;
        else shade.OffsetTop = -reach;
    }

    /// <summary>Darkens the left side evenly behind a list and only then fades, so that text at the list's right edge can be read over snow and marble too.</summary>
    /// <remarks>The page sets <c>OffsetRight</c>, because the list grows with the screen.</remarks>
    internal static TextureRect ListShade(Control page)
    {
        var dark = new Color(.012f, .016f, .026f, .90f);
        var ramp = Ramp(dark, new Vector2(0, 0), new Vector2(1, 0));
        // Even up to the end of the text, then a slow start and a slow end, so that no edge shows.
        ramp.Gradient = new Gradient { Offsets = [0f, .56f, .68f, .84f, 1f], Colors = [dark, dark with { A = .84f }, dark with { A = .62f }, dark with { A = .18f }, dark with { A = 0f }] };
        var shade = Picture(ramp);
        page.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.LeftWide);
        return shade;
    }

    internal static TextureRect Picture(Texture2D? texture) => new()
    {
        Texture = texture, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = Control.MouseFilterEnum.Ignore,
    };

    /// <summary>The golden glow behind a chosen row, with a bar at its left edge.</summary>
    internal static Control Glow(Control row, int width, int height)
    {
        var mark = At(row, Picture(Ramp(new Color(.90f, .70f, .33f, .30f), new Vector2(0, 0), new Vector2(1, 0))), 0, 0, width, height);
        At(mark, new ColorRect { Color = new Color(Gold), MouseFilter = Control.MouseFilterEnum.Ignore }, 0, 0, 5, height);
        return mark;
    }

    /// <summary>A button without a frame, which only lights up under the mouse.</summary>
    internal static Button Plain(Control parent, string title, int x, int y, int w, int h, Action press, int size = 24)
    {
        var row = Btn(parent, title, x, y, w, h, press, size: size);
        foreach (var (state, fill) in new[] { ("normal", Clear), ("hover", "ffffff12"), ("pressed", "ffffff1c"), ("disabled", Clear) })
            row.AddThemeStyleboxOverride(state, Style(fill, Clear, 0, 0));
        return row;
    }

    internal static Button Main(Control parent, string title, int x, int y, int w, int h, Action press)
    {
        var button = Btn(parent, title, x, y, w, h, press, true, 34);
        button.AddThemeFontOverride("font", CourtTheme.Serif());
        foreach (var (state, fill, edge) in new[] { ("normal", "2a2114e6", "b98f48"), ("hover", "4a3719f2", Gold), ("pressed", "6b4f22f2", Gold), ("disabled", "14120fcc", "4a4032") })
            button.AddThemeStyleboxOverride(state, Style(fill, edge, 6));
        return button;
    }

    /// <summary>The look of the small windows in the game: dark glass with a thin brass edge, a soft shadow and a warm light from the top left.</summary>
    internal static StyleBoxFlat Glass(float strength = .93f)
    {
        var style = Style("0c0f17", "7a6035", 8, 1);
        style.BgColor = style.BgColor with { A = strength };
        style.ShadowColor = new Color(0, 0, 0, .5f);
        style.ShadowSize = 16;
        style.ShadowOffset = new Vector2(0, 5);
        return style;
    }

    /// <summary>The light of <see cref="Glass"/>, as a child that keeps the panel's width.</summary>
    internal static void Shine(Control panel, int height)
    {
        var light = Skin.Own(Picture(Ramp(new Color(.90f, .70f, .33f, .17f), new Vector2(0, 0), new Vector2(.75f, 1))));
        panel.AddChild(light);
        light.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
        // Clear of the edge and of its round corners.
        (light.OffsetLeft, light.OffsetTop, light.OffsetRight, light.OffsetBottom) = (3, 3, -3, height);
    }

    /// <summary>A soft dark edge for text that stands on the picture itself.</summary>
    internal static Label Outline(Label label)
    {
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, .75f));
        label.AddThemeConstantOverride("shadow_outline_size", 10);
        label.AddThemeConstantOverride("shadow_offset_x", 0);
        label.AddThemeConstantOverride("shadow_offset_y", 2);
        return label;
    }
}

/// <summary>A page in front of the world. Drags and the wheel on its empty parts turn and move the camera.</summary>
internal abstract partial class ScenePage : Control
{
    /// <summary>The canvas is this high on a wide screen and grows on narrower ones, so the panels grow with it.</summary>
    protected const float DrawnHeight = 1440f;
    protected const int Margin = 96;
    private bool _dragging;

    internal event Action<Vector2>? Dragged;
    internal event Action<float>? Zoomed;

    protected float PanelScale => Mathf.Clamp(Size.Y / DrawnHeight, .5f, 1.35f) * PanelSize;
    /// <summary>How large this page likes its panels.</summary>
    protected virtual float PanelSize => 1f;

    public override void _GuiInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Left or MouseButton.Right } button:
                _dragging = button.Pressed;
                if (button.Pressed) GetViewport().GuiReleaseFocus();
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp }: Zoomed?.Invoke(1 / 1.12f); break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }: Zoomed?.Invoke(1.12f); break;
            case InputEventMouseMotion motion when _dragging: Dragged?.Invoke(motion.Relative); break;
            default: return;
        }
        AcceptEvent();
    }
}

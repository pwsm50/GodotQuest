using Godot;

namespace CampCheck.UI;

/// <summary>
/// The border around the description and the window of a mythical item: a purple line along which light runs, a soft glow, and sparks that flash up on
/// it. It lies over the panel that it is added to and a little beyond, whatever size that gets. docs/reference/tooltips.md#mythical-items
/// </summary>
internal sealed partial class MythicalBorder : Control
{
    /// <summary>The color of the word, light enough to be read on the dark ground of a card.</summary>
    internal const string Purple = "b66bff";
    /// <summary>How far glow and sparks reach beyond the panel.</summary>
    private const int Beyond = 20;
    private static Shader? _shader;
    private readonly ShaderMaterial _look;

    internal MythicalBorder()
    {
        Name = "MythicalBorder";
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        (OffsetLeft, OffsetTop, OffsetRight, OffsetBottom) = (-Beyond, -Beyond, Beyond, Beyond);
        Material = _look = new ShaderMaterial { Shader = _shader ??= GD.Load<Shader>("res://Shaders/mythical_border.gdshader") };
        _look.SetShaderParameter("beyond", (float)Beyond);
        Skin.Alone(this);
    }

    public override void _Draw()
    {
        _look.SetShaderParameter("size", Size);
        DrawRect(new Rect2(Vector2.Zero, Size), Colors.White);
    }
}

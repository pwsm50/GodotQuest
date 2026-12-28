using Godot;

namespace CampCheck.UI;

/// <summary>The gear on the screen that opens the Escape menu. Dragging moves it, like every other part of the HUD.</summary>
internal sealed partial class OptionsButton : Panel
{
    internal const int Side = 52;
    private static readonly Lazy<Texture2D> Gear = new(() => CourtTheme.Vector(64, 64, """
        <g fill="none" stroke="#f6d68b" stroke-width="4.5" stroke-linejoin="round">
        <path d="M27 6H37L39 14L45 17L53 13L59 23L52 28V36L59 41L53 51L45 47L39 50L37 58H27L25 50L19 47L11 51L5 41L12 36V28L5 23L11 13L19 17L25 14Z"/>
        <circle cx="32" cy="32" r="9"/></g>
        """));

    internal event Action? Pressed;

    internal OptionsButton()
    {
        Name = "OptionsButton";
        Size = CustomMinimumSize = new Vector2(Side, Side);
        TooltipText = "Options";
        MouseDefaultCursorShape = CursorShape.PointingHand;
        var gear = new TextureRect
        {
            Texture = Gear.Value, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(10, 10), Size = new Vector2(Side - 20, Side - 20),
        };
        AddChild(gear);
        MouseEntered += () => Light(true);
        MouseExited += () => Light(false);
        // The menu hides the HUD under the pointer.
        VisibilityChanged += () => Light(false);
        Light(false);
    }

    private void Light(bool on) => AddThemeStyleboxOverride("panel", MapChrome.Pill(on ? "f6d68b" : "6d5a38", Side / 4));

    internal void EnableHandles() => FloatingPanel.AttachHud(this, "options-button", 1f, Grip, _ => Pressed?.Invoke());

    /// <summary>Only the very corners resize it, so that a click anywhere else opens the menu.</summary>
    private static Vector2 Grip(Vector2 at)
    {
        var from = at - Vector2.One * Side / 2;
        return MathF.Min(MathF.Abs(from.X), MathF.Abs(from.Y)) > Side / 2f - 6 ? from.Sign() : Vector2.Zero;
    }
}

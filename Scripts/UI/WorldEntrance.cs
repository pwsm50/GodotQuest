using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>Fades the game's panels and creatures in around a character who is already on screen, or the panels out again.</summary>
internal sealed class WorldEntrance
{
    private readonly List<(CanvasItem Item, float Alpha)> _panels = new();
    private readonly List<(GeometryInstance3D Part, float Clear)> _creatures = new();

    internal WorldEntrance(WorldSession world)
    {
        foreach (var layer in NearMobTemplate.FindAll<CanvasLayer>(world.Gameplay!).Append(world.Hud))
            foreach (var item in layer.GetChildren().OfType<CanvasItem>()) _panels.Add((item, item.Modulate.A));
        // The far ones are small enough to simply be there.
        var from = world.Player!.GlobalPosition;
        foreach (var part in world.Living.SelectMany(NearMobTemplate.FindAll<GeometryInstance3D>))
            if (part.GlobalPosition.DistanceSquaredTo(from) < 90f * 90f) _creatures.Add((part, part.Transparency));
    }

    internal void Panels(float shown)
    {
        foreach (var (item, alpha) in _panels)
            if (GodotObject.IsInstanceValid(item)) item.Modulate = item.Modulate with { A = alpha * shown };
    }

    internal void Creatures(float shown)
    {
        foreach (var (part, clear) in _creatures)
            if (GodotObject.IsInstanceValid(part)) part.Transparency = 1f - (1f - clear) * shown;
    }
}

/// <summary>Black between the world and the menu while the scene behind character select changes.</summary>
internal sealed partial class Curtain : CanvasLayer
{
    private readonly ColorRect _black = new() { Color = new Color("05070b"), MouseFilter = Control.MouseFilterEnum.Ignore, Modulate = Colors.Transparent };

    internal Curtain()
    {
        Name = "Curtain";
        Layer = 50;
        AddChild(_black);
        _black.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }

    internal async Task Fade(float to, double seconds)
    {
        if (Mathf.IsEqualApprox(_black.Modulate.A, to)) return;
        var tween = CreateTween();
        tween.TweenProperty(_black, "modulate:a", to, seconds).SetTrans(Tween.TransitionType.Sine);
        await ToSignal(tween, Tween.SignalName.Finished);
    }
}

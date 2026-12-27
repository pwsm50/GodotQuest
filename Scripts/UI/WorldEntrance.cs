using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Fades the game's panels and creatures in around a character who is already on screen, or out again. They can keep
/// arriving while it runs. A creature starts to appear when it arrives.
/// </summary>
internal sealed class WorldEntrance(WorldSession world)
{
    private const float FadeSeconds = .9f;

    private sealed class Arriving(GeometryInstance3D part) { public readonly GeometryInstance3D Part = part; public readonly float Clear = part.Transparency; public float Age; }

    private readonly List<(CanvasItem Item, float Alpha)> _panels = new();
    private readonly HashSet<ulong> _known = new();
    private readonly List<Arriving> _creatures = new();
    private readonly Vector3 _from = world.Player!.GlobalPosition;
    private float _shown;

    /// <summary>Takes in the panels that are new since the last call.</summary>
    internal void AddPanels()
    {
        foreach (var layer in NearMobTemplate.FindAll<CanvasLayer>(world.Gameplay!).Append(world.Hud))
            foreach (var item in layer.GetChildren().OfType<CanvasItem>())
            {
                if (!_known.Add(item.GetInstanceId())) continue;
                _panels.Add((item, item.Modulate.A));
                item.Modulate = item.Modulate with { A = item.Modulate.A * _shown };
            }
    }

    internal void AddCreature(Node3D root)
    {
        if (!_known.Add(root.GetInstanceId())) return;
        // The far ones are small enough to simply be there.
        if (root.GlobalPosition.DistanceSquaredTo(_from) > 90f * 90f) return;
        foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(root))
        {
            _creatures.Add(new Arriving(part));
            part.Transparency = 1f;
        }
    }

    /// <summary>Everything that is there now, already visible, so that it can fade out.</summary>
    internal void AddAll()
    {
        _shown = 1f;
        AddPanels();
        foreach (var part in world.Living.SelectMany(NearMobTemplate.FindAll<GeometryInstance3D>))
            if (part.GlobalPosition.DistanceSquaredTo(_from) < 90f * 90f) _creatures.Add(new Arriving(part));
    }

    internal void Panels(float shown)
    {
        _shown = shown;
        foreach (var (item, alpha) in _panels)
            if (GodotObject.IsInstanceValid(item)) item.Modulate = item.Modulate with { A = alpha * shown };
    }

    /// <summary>Lets the creatures that have arrived appear a little more.</summary>
    internal void Step(float seconds)
    {
        foreach (var creature in _creatures)
        {
            creature.Age += seconds / FadeSeconds;
            if (GodotObject.IsInstanceValid(creature.Part)) creature.Part.Transparency = 1f - (1f - creature.Clear) * Mathf.SmoothStep(0f, 1f, creature.Age);
        }
        _creatures.RemoveAll(c => c.Age >= 1f);
    }

    internal bool Settled => _creatures.Count == 0;

    internal void Hide(float hidden)
    {
        foreach (var creature in _creatures)
            if (GodotObject.IsInstanceValid(creature.Part)) creature.Part.Transparency = 1f - (1f - creature.Clear) * (1f - hidden);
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

using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The light that fires throw on what is around them. Flames that stand together share one light. It flickers, fades with
/// distance so that far fires cost nothing, and is weak by day. It does not pass around corners: it has no shadows, so it
/// also shines through thin walls. docs/reference/fire.md.
/// </summary>
internal sealed partial class FireLights : Node3D
{
    private const float Together = 3f, FadeFrom = 55f, FadeOver = 25f, Often = 1f / 30f;

    internal readonly record struct Fire(Vector3 At, Vector3 Size, Color Hue);

    private readonly List<(OmniLight3D Light, float Energy, float Phase)> _lights = new();
    private double _wait;

    /// <summary>How much of their full light fires show in the zone on screen, less in daylight.</summary>
    internal static float Strength { get; private set; } = 1f;

    internal int Count => _lights.Count;

    /// <summary>Tells the fires how bright the hour is.</summary>
    internal static void Follow(Color light) => Strength = Mathf.Lerp(1f, .25f, Mathf.SmoothStep(.4f, .95f, light.R * .3f + light.G * .59f + light.B * .11f));

    internal FireLights(IReadOnlyList<FireVolumes.Flame> flames)
    {
        Name = "Light";
        foreach (var fire in Gather(flames)) Add(fire);
    }

    /// <summary>Flames of one color that stand together, as one fire each.</summary>
    internal static List<Fire> Gather(IReadOnlyList<FireVolumes.Flame> flames)
    {
        var fires = new List<Fire>();
        // The largest first, so that small ones join them.
        foreach (var flame in flames.OrderByDescending(f => f.Size.X * f.Size.Y))
        {
            var at = flame.Base + Vector3.Up * flame.Size.Y * .55f;
            if (!fires.Any(f => f.Hue == flame.Hue && f.At.DistanceTo(at) < Together)) fires.Add(new Fire(at, flame.Size, flame.Hue));
        }
        return fires;
    }

    /// <summary>A light for a fire this wide and high.</summary>
    internal static OmniLight3D Make(Color hue, float wide, float high)
    {
        float reach = Mathf.Clamp(6.5f + 5.5f * Mathf.Sqrt(Mathf.Max(.01f, wide * high)), 7f, 24f);
        return new OmniLight3D
        {
            // What a fire lights is paler than the fire.
            LightColor = hue.Lerp(new Color(1f, .82f, .58f), .55f), OmniRange = reach, OmniAttenuation = .8f, LightEnergy = 0f, LightSpecular = .25f,
            DistanceFadeEnabled = true, DistanceFadeBegin = FadeFrom + reach, DistanceFadeLength = FadeOver, ShadowEnabled = false,
        };
    }

    internal static float EnergyOf(float wide, float high) => Mathf.Clamp(1.3f + .7f * Mathf.Sqrt(wide * high), 1.3f, 3f);

    private void Add(Fire fire)
    {
        var light = Make(fire.Hue, fire.Size.X, fire.Size.Y);
        light.Position = fire.At;
        AddChild(light);
        _lights.Add((light, EnergyOf(fire.Size.X, fire.Size.Y), fire.At.X * 1.7f + fire.At.Z * 2.3f));
    }

    /// <summary>Around 1, never the same twice in a row.</summary>
    internal static float Flicker(float phase)
    {
        float t = Time.GetTicksMsec() * .001f % 3600f + phase;
        return 1f + .07f * Mathf.Sin(t * 9.1f) + .05f * Mathf.Sin(t * 14.7f + 1.3f) + .05f * Mathf.Sin(t * 5.3f + .7f);
    }

    public override void _Process(double delta)
    {
        if ((_wait -= delta) > 0) return;
        _wait = Often;
        if (GetViewport()?.GetCamera3D() is not { } camera) return;
        var eye = camera.GlobalPosition;
        foreach (var (light, energy, phase) in _lights)
        {
            // Hidden lights leave the renderer's lists.
            bool near = light.GlobalPosition.DistanceSquaredTo(eye) is var d && d < Square(light.DistanceFadeBegin + FadeOver);
            if (light.Visible != near) light.Visible = near;
            if (near) light.LightEnergy = energy * Strength * Flicker(phase);
        }
    }

    private static float Square(float x) => x * x;
}

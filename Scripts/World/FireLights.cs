using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The light that fires throw on what is around them. Flames that stand together share one light. It flickers, fades with
/// distance so that far fires cost nothing, and is weak by day. Only the nearest have shadows, see LightShadows; the others
/// also shine through thin walls. docs/reference/fire.md.
/// </summary>
internal sealed partial class FireLights : Node3D
{
    private const float Together = 1f, FadeFrom = 55f, FadeOver = 25f, Often = 1f / 30f, Appear = .6f, Behind = 30f, Reach = FadeFrom + FadeOver + Behind;
    /// <summary>Lights that count at once, the nearest in view. Mistmoore has 130 fires within reach, and each costs time where it shines.</summary>
    private const int Most = 28;

    internal readonly record struct Fire(Vector3 At, Vector3 Size, Color Hue);

    /// <param name="steady">A lamp, which does not flicker.</param>
    private sealed class Lamp(OmniLight3D light, float energy, float phase, bool steady)
    {
        internal readonly OmniLight3D Light = light;
        internal readonly Vector3 At = light.Position;
        internal readonly float Energy = energy, Phase = phase, Reach = light.OmniRange;
        internal readonly bool Steady = steady;
        internal float Shown, Away;
        internal bool InView, Enters, Hidden, Lit = true;
    }

    private readonly List<Lamp> _lights = new();
    private double _wait;
    private int _next;
    private bool _first = true;

    /// <summary>How much of their full light fires show in the zone on screen, less in daylight.</summary>
    internal static float Strength { get; private set; } = 1f;

    /// <summary>The same at one place: in a tunnel or a house fires are strong by day too.</summary>
    internal static float StrengthAt(Vector3 place) => Mathf.Lerp(1f, Strength, Daylight.At(place));

    private static readonly List<FireLights> InWorld = new();
    /// <summary>All fires and lamps that shine now, of every zone there is.</summary>
    internal static IEnumerable<OmniLight3D> Shining => InWorld.SelectMany(f => f.Burning);
    public override void _EnterTree() => InWorld.Add(this);
    public override void _ExitTree() => InWorld.Remove(this);

    internal int Count => _lights.Count;
    /// <summary>Those that shine now.</summary>
    internal IEnumerable<OmniLight3D> Burning => _lights.Where(l => l.Lit).Select(l => l.Light);

    /// <summary>Tells the fires how bright the hour is.</summary>
    internal static void Follow(Color light) => Strength = Mathf.Lerp(1f, .25f, Mathf.SmoothStep(.4f, .95f, light.R * .3f + light.G * .59f + light.B * .11f));

    internal FireLights(IReadOnlyList<FireVolumes.Flame> flames, IReadOnlyList<FireVolumes.Flame> lamps)
    {
        Name = "Light";
        var fires = Gather(flames);
        foreach (var fire in fires) Add(fire, false);
        // A lamp with a flame in it already shines.
        foreach (var lamp in Gather(lamps)) if (!fires.Any(f => f.At.DistanceTo(lamp.At) < Together)) Add(lamp, true);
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
            LightColor = hue.Lerp(new Color(1f, .85f, .64f), .72f), OmniRange = reach, OmniAttenuation = .65f, LightEnergy = 0f, LightSpecular = .25f,
            DistanceFadeEnabled = true, DistanceFadeBegin = FadeFrom + reach, DistanceFadeLength = FadeOver, ShadowEnabled = false,
        };
    }

    internal static float EnergyOf(float wide, float high) => Mathf.Clamp(1.15f + .7f * Mathf.Sqrt(wide * high), 1.15f, 2.8f);

    private void Add(Fire fire, bool steady)
    {
        var light = Make(fire.Hue, fire.Size.X, fire.Size.Y);
        light.Position = fire.At;
        AddChild(light);
        _lights.Add(new Lamp(light, EnergyOf(fire.Size.X, fire.Size.Y), fire.At.X * 1.7f + fire.At.Z * 2.3f, steady));
    }

    /// <summary>Looks whether walls stand before the fires, a few at a time.</summary>
    private void Peek(Vector3 eye)
    {
        if (GetWorld3D()?.DirectSpaceState is not { } space) return;
        for (int i = 0, looked = 0; i < _lights.Count && looked < 12; i++)
        {
            var lamp = _lights[_next = (_next + 1) % _lights.Count];
            if (!lamp.InView) continue;
            looked++;
            var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(ToGlobal(eye), ToGlobal(lamp.At), 1));
            // The sconce of a torch is no wall.
            lamp.Hidden = hit.Count > 0 && ((Vector3)hit["position"]).DistanceTo(ToGlobal(lamp.At)) > 1f;
        }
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
        var eye = ToLocal(camera.GlobalPosition);
        var ahead = -camera.GlobalBasis.Z;
        // From the middle of the view to its corners.
        var size = GetViewport().GetVisibleRect().Size;
        float wide = Mathf.Tan(Mathf.DegToRad(camera.Fov) * .5f) * Mathf.Sqrt(1f + Mathf.Pow(size.X / Math.Max(1f, size.Y), 2f));
        foreach (var lamp in _lights)
        {
            var to = lamp.At - eye;
            // Farther off none shines, and a later zone can have 700 fires.
            if (to.LengthSquared() > Reach * Reach) { lamp.InView = lamp.Enters = false; continue; }
            float depth = ahead.Dot(to), aside = (to - ahead * depth).Length();
            bool seen = depth > -lamp.Reach && aside < Math.Max(0f, depth) * wide + lamp.Reach * Mathf.Sqrt(1f + wide * wide);
            lamp.Enters = seen && !lamp.InView;
            // A fire behind a wall gives way to those in the same room, but can still light a doorway.
            (lamp.InView, lamp.Away) = (seen, to.Length() - (lamp.Hidden ? 0f : Behind));
        }
        if (_lights.Count > Most) Peek(eye);
        float last = _lights.Where(l => l.InView).Select(l => l.Away).Order().Skip(Most).FirstOrDefault(float.MaxValue);
        float step = _first ? 1f : (float)Math.Max(Often, delta) / Appear;
        _first = false;
        foreach (var lamp in _lights)
        {
            float goal = lamp.Away < last && lamp.Away < FadeFrom + FadeOver ? 1f : 0f;
            // One that comes into view with a turn of the camera has been burning all along.
            lamp.Shown = lamp.Enters ? goal : Mathf.MoveToward(lamp.Shown, goal, step);
            // Hidden lights leave the renderer's lists.
            bool seen = lamp.InView && lamp.Shown > 0f;
            if (lamp.Lit != seen) lamp.Light.Visible = lamp.Lit = seen;
            if (seen) lamp.Light.LightEnergy = lamp.Energy * lamp.Shown * StrengthAt(ToGlobal(lamp.At)) * (lamp.Steady ? 1f : Flicker(lamp.Phase));
        }
    }
}

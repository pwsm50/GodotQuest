using Godot;

namespace CampCheck.World;

/// <summary>
/// How high somebody who levitates is drawn above the place where they stand. The body that bumps into things stays below, on the ground
/// or the water, so doors, stairs, ships and creatures treat them like anybody else. docs/reference/item-effects.md#levitation.
/// </summary>
internal sealed class Hover
{
    internal const float Height = 1f;
    /// <summary>They follow the ground this softly, but never closer than this share of the height.</summary>
    private const float Stiffness = 5.5f, Damping = .7f, Least = .45f, Most = .6f, GroundSeconds = .12f;

    /// <summary>Meters above the place where they stand, without the sway.</summary>
    internal float Offset { get; private set; }
    private float _speed, _ground, _groundSpeed;
    private bool _known;

    /// <param name="ground">Where they stand.</param>
    /// <param name="wanted">How high they should be above it, or 0 to come down.</param>
    internal void Step(float ground, float wanted, float dt)
    {
        if (dt <= 0f) return;
        if (Offset <= 0f && wanted <= 0f) { (Offset, _speed, _groundSpeed, _known) = (0f, 0f, 0f, false); return; }
        float moved = _known ? ground - _ground : 0f;
        (_ground, _known) = (ground, true);
        // Put somewhere else at once.
        if (MathF.Abs(moved) > MathF.Max(2f, 40f * dt)) moved = 0f;
        dt = MathF.Min(dt, .25f);
        int steps = Math.Max(1, (int)MathF.Ceiling(dt * 60f));
        float part = dt / steps, rise = moved / dt;
        for (int i = 0; i < steps; i++)
        {
            // They keep the pace of a slope or a lift once they have it, and only sway where it changes.
            _groundSpeed += (rise - _groundSpeed) * (1f - MathF.Exp(-part / GroundSeconds));
            _speed += (Stiffness * Stiffness * (wanted - Offset) + 2f * Damping * Stiffness * (_groundSpeed - _speed)) * part;
            float low = MathF.Min(Offset, wanted * Least), high = MathF.Max(Offset, wanted + Most);
            float next = Offset + (_speed - rise) * part;
            Offset = Math.Clamp(next, low, high);
            if (Offset != next) _speed = rise;
        }
        if (wanted <= 0f && Offset < .004f) Offset = 0f;
    }

    /// <summary>The slow sway of somebody who floats, in meters up or down. Two waves that never quite meet, so that it does not look like a machine.</summary>
    /// <param name="phase">Keeps people beside each other from swaying together.</param>
    internal static float Sway(double seconds, float offset, float phase = 0f)
        => (float)(.055 * Math.Sin(seconds * 1.7 + phase) + .03 * Math.Sin(seconds * 1.05 + phase * 2)) * Math.Clamp(offset / Height, 0f, 1f);
}

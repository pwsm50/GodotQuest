using Godot;

namespace CampCheck.World;

/// <summary>
/// How high somebody who levitates is drawn above the place where they stand. The body that bumps into things stays below, on the ground
/// or the water, so doors, stairs, ships and creatures treat them like anybody else. docs/reference/item-effects.md#levitation.
/// </summary>
internal sealed class Hover
{
    internal const float Height = 1f;
    private const float Stiffness = 5.5f, Damping = .7f, Most = .6f, GroundSeconds = .12f;
    /// <summary>Nothing pushes them up faster than this, in meters a second. Ground that rises faster uses up the height.</summary>
    internal const float PushSpeed = .7f;
    /// <summary>This close to rising ground they begin to slide along it, so that they do not hit each step of a stair hard.</summary>
    private const float Touch = .15f, TouchStiffness = 30f;

    /// <summary>Meters above the place where they stand, without the sway.</summary>
    internal float Offset { get; private set; }
    /// <summary>How much they sway. A step below them changes the height at once, and this only slowly.</summary>
    internal float Ease { get; private set; }
    private float _speed, _ground, _groundSpeed;
    private bool _known;

    /// <param name="ground">Where they stand.</param>
    /// <param name="wanted">How high they should be above it, or 0 to come down.</param>
    /// <param name="leaps">They rise by themselves, as in a jump. Otherwise it is the ground that comes up toward them.</param>
    internal void Step(float ground, float wanted, float dt, bool leaps = false)
    {
        if (dt <= 0f) return;
        if (Offset <= 0f && wanted <= 0f) { (Offset, Ease, _speed, _groundSpeed, _known) = (0f, 0f, 0f, 0f, false); return; }
        float moved = _known ? ground - _ground : 0f;
        (_ground, _known) = (ground, true);
        // Put somewhere else at once.
        if (MathF.Abs(moved) > MathF.Max(2f, 40f * dt)) moved = 0f;
        dt = MathF.Min(dt, .25f);
        int steps = Math.Max(1, (int)MathF.Ceiling(dt * 60f));
        float part = dt / steps, rise = moved / dt;
        for (int i = 0; i < steps; i++)
        {
            _groundSpeed += (rise - _groundSpeed) * (1f - MathF.Exp(-part / GroundSeconds));
            // Down a slope they keep its pace. Up a slope they do not, so the ground comes closer until it carries them.
            float along = leaps ? _groundSpeed : MathF.Min(_groundSpeed, 0f);
            _speed += (Stiffness * Stiffness * (wanted - Offset) + 2f * Damping * Stiffness * (along - _speed)) * part;
            if (!leaps) _speed = MathF.Min(_speed, PushSpeed);
            float carried = MathF.Min((MathF.Min(Touch, wanted) - Offset) * TouchStiffness, _groundSpeed);
            float next = Offset + (MathF.Max(_speed, carried) - rise) * part;
            Offset = Math.Clamp(next, 0f, MathF.Max(Offset, wanted + Most));
            if (Offset < next) _speed = rise;
            else if (Offset > next) _speed = MathF.Max(_speed, 0f);
        }
        Ease = MathF.Min(Ease + (Offset - Ease) * (1f - MathF.Exp(-dt / .6f)), Offset * 5f);
        if (wanted <= 0f && Offset < .004f) Offset = 0f;
    }

    /// <summary>The slow sway of somebody who floats, in meters up or down. Two waves that never quite meet, so that it does not look like a machine.</summary>
    /// <param name="phase">Keeps people beside each other from swaying together.</param>
    internal static float Sway(double seconds, float offset, float phase = 0f)
        => (float)(.055 * Math.Sin(seconds * 1.7 + phase) + .03 * Math.Sin(seconds * 1.05 + phase * 2)) * Math.Clamp(offset / Height, 0f, 1f);
}

/// <summary>
/// How far somebody on the water or on a boat is drawn above the calm surface by the waves. Who climbs aboard, falls in or wades
/// ashore goes over from one to the other without a jump.
/// </summary>
internal struct WaveRide
{
    internal enum On : byte { Land, Water, Deck }
    private const float GoOverSeconds = .2f;

    private On _on;
    private float _gap;
    internal float Lift { get; private set; }

    /// <param name="lift">Where the waves hold them now.</param>
    internal void Step(On on, float lift, float dt)
    {
        if (on != _on) (_gap, _on) = (Lift - lift, on);
        _gap *= MathF.Exp(-dt / GoOverSeconds);
        if (MathF.Abs(_gap) < .001f) _gap = 0f;
        Lift = lift + _gap;
    }
}

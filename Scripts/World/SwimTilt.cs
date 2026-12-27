using System.Collections.Concurrent;
using Godot;

namespace CampCheck.World;

/// <summary>
/// How a model lies in the water, measured from its swimming clips. All lengths are in the model's own units from its soles.
/// </summary>
internal sealed record SwimShape(float Pivot, float Follows, float RestPitch, float SurfaceLift, float BedLift)
{
    // The same model swims the same way with any face.
    private static readonly ConcurrentDictionary<string, SwimShape> Known = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>EverQuest gave women and the short races the same clip for swimming and for treading water, so they lean back to tread.</summary>
    internal bool TreadsLying => RestPitch > 0f;

    internal static SwimShape Of(NearMobTemplate look) => Known.GetOrAdd(look.SourcePath, _ => Measure(look));

    private static SwimShape Measure(NearMobTemplate look)
    {
        var stand = look.IdleBounds ?? look.RestBounds;
        float height = stand.Size.Y, sole = stand.Position.Y;
        // Stands on two legs, so lying down is a change.
        bool upright = height > stand.Size.X;
        var swim = Reach(look, AvatarAnimState.Swim);
        var tread = Reach(look, AvatarAnimState.SwimIdle);
        if (swim is not { } s) return new SwimShape(height * .5f, .35f, 0f, 0f, 0f);
        bool lies = s.Size.X > s.Size.Y;
        float pivot = s.GetCenter().Y - sole;
        float follows = lies ? 1f : .35f;
        if (!upright) return new SwimShape(pivot, follows, 0f, 0f, 0f);
        float low, high, rest = 0f;
        if (tread is { } t && t.Size.Y > t.Size.X) (low, high) = (t.Position.Y - sole, t.End.Y - sole);
        else
        {
            rest = lies ? Mathf.DegToRad(62f) : 0f;
            float middle = pivot + s.GetCenter().X * MathF.Sin(rest);
            float half = new Vector2(s.Size.X * .5f * MathF.Sin(rest), s.Size.Y * .5f * MathF.Cos(rest)).Length();
            (low, high) = (middle - half, middle + half);
        }
        // At the surface the water stands at 55% of the height, and only the head belongs above it.
        return new SwimShape(pivot, follows, rest, Math.Clamp(.75f * height - high, -.45f * height, 0f), MathF.Max(0f, -low));
    }

    // The average over the clip.
    private static Aabb? Reach(NearMobTemplate look, AvatarAnimState state)
    {
        const int steps = 3;
        foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(look.Template))
        {
            if (NearMobTemplate.PickClip(player, state, out double length) is not { } clip) continue;
            Vector3 from = default, to = default;
            for (int i = 0; i < steps; i++)
            {
                if (NearMobTemplate.SkinBounds(look.Template, clip, length * i / steps, look) is not { } box) return null;
                from += box.Position / steps;
                to += box.End / steps;
            }
            return new Aabb(from, to - from);
        }
        return null;
    }
}

/// <summary>
/// Tips a swimming body toward the way it moves, around its middle. Only for looks: turn the model with it, never the
/// collision shape, the camera or the name. Works for anyone whose model faces +X.
/// </summary>
internal sealed class SwimTilt
{
    private const float Ease = .16f, Steepest = 1.45f;
    /// <summary>Slower than this is treading water.</summary>
    internal const float StillSpeed = .25f;

    private float _pitchRate, _liftRate;
    private bool _started;

    /// <summary>Radians, nose up.</summary>
    internal float Pitch { get; private set; }
    /// <summary>In the model's own units.</summary>
    private float _lift;

    /// <summary>The slope of a movement, always between straight down and straight up. Backward and sideways tip the same way as forward, so nothing ever flips over.</summary>
    internal static float Slope(Vector3 velocity)
        => Math.Clamp(MathF.Atan2(velocity.Y, new Vector2(velocity.X, velocity.Z).Length()), -Steepest, Steepest);

    /// <summary>One frame. A null shape means not swimming, and brings the body upright again.</summary>
    internal void Step(SwimShape? shape, Vector3 velocity, bool atSurface, bool onBed, float dt)
    {
        float pitch = 0f, lift = 0f;
        if (shape != null)
        {
            bool still = velocity.Length() < StillSpeed;
            pitch = still ? shape.RestPitch : Slope(velocity) * shape.Follows;
            lift = !still ? 0f : onBed ? shape.BedLift : atSurface ? shape.SurfaceLift : 0f;
        }
        if (!_started)
        {
            _started = true;
            (Pitch, _lift) = (pitch, lift);
            return;
        }
        Pitch = Damp(Pitch, pitch, ref _pitchRate, dt);
        _lift = Damp(_lift, lift, ref _liftRate, dt);
    }

    /// <summary>How far the model's origin moves, in the frame of a body that faces +X. The origin lies the given height above the soles.</summary>
    internal Vector3 Shift(SwimShape shape, float origin, float scale)
    {
        float arm = shape.Pivot * scale - origin;
        return new Vector3(arm * MathF.Sin(Pitch), arm * (1f - MathF.Cos(Pitch)) + _lift * scale, 0f);
    }

    internal bool IsLevel => Pitch == 0f && _lift == 0f;

    // A critically damped spring: starts and stops gently, never overshoots, and is the same at any frame rate.
    private static float Damp(float value, float goal, ref float rate, float dt)
    {
        float omega = 2f / Ease, off = value - goal, decay = MathF.Exp(-omega * dt);
        float push = (rate + omega * off) * dt;
        rate = (rate - omega * push) * decay;
        float next = goal + (off + push) * decay;
        if (MathF.Abs(next - goal) > 1e-4f || MathF.Abs(rate) > 1e-3f) return next;
        rate = 0f;
        return goal;
    }
}

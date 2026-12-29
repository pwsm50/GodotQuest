using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Climbing. Walking or swimming against a ladder takes hold of it, moving toward it climbs up and moving away climbs down.
/// The feet follow the measured line of the ladder, so a narrow hatch never holds anyone up. Jumping lets go.
/// </summary>
public partial class PlayerController
{
    /// <summary>Meters a second at normal running speed. No source gives a number, so it is set by feel.</summary>
    internal const float ClimbSpeed = 3f;
    /// <summary>How fast the body moves between the ladder and the floor at its top.</summary>
    private const float StepOverSpeed = 3.2f;
    /// <summary>Someone falling faster than this cannot catch a ladder.</summary>
    private const float CatchSpeed = 12f;
    /// <summary>Many ladders end above the ground or the water. This far below the lowest rung the hands still reach it.</summary>
    private float Reach => MathF.Max(2.6f, _capsuleHeightMeters * 1.45f);
    /// <summary>The climb that the clip shows at its own pace, in meters a second.</summary>
    internal const float ClimbClipSpeed = 2.4f;

    internal IReadOnlyList<Ladder> Ladders { get; set; } = [];

    private Ladder? _ladder;
    private Vector3 _climbTo;
    private Vector3? _stepOver;
    private bool _leaving;
    // The way they walked onto the ladder from above, which goes down for as long as they keep it up.
    private Vector3 _wayDown;
    private bool _handsOff;
    private float _handsOffFor;
    private float _climbed;
    private float _bodyTurn;
    // For how long they have run without getting anywhere.
    private float _stuckFor;
    private Vector3 _wasAt;

    internal bool IsClimbing => _ladder != null;
    /// <summary>Where the body faces. On a ladder that is the ladder, wherever the player looks.</summary>
    internal float BodyYaw => FacingYaw + _bodyTurn;

    private void LetGo()
    {
        _ladder = null;
        _stepOver = null;
        _wayDown = Vector3.Zero;
        _climbed = 0f;
        _handsOff = true;
        _handsOffFor = 1f;
    }

    /// <summary>Whether they are on a ladder in this step, with the next place in <see cref="_climbTo"/>.</summary>
    /// <param name="free">They let go in this very step, and what they stood on last is long gone.</param>
    private bool Climb(Vector3 wish, bool jump, bool slow, float dt, out bool free)
    {
        free = false;
        _stuckFor = wish != Vector3.Zero && _ladder == null && new Vector2(GlobalPosition.X - _wasAt.X, GlobalPosition.Z - _wasAt.Z).Length() < .5f * dt ? _stuckFor + dt : 0f;
        _wasAt = GlobalPosition;
        bool was = _ladder != null;
        if (_dead || _sitting || _lying || Flying || _mount != null || _launch != null)
        {
            if (was) LetGo();
            free = was;
            return false;
        }
        if (_ladder == null)
        {
            _handsOffFor -= dt;
            if (wish == Vector3.Zero || _handsOffFor <= 0f && (IsOnFloor() || _swimming)) _handsOff = false;
            if (wish == Vector3.Zero || _handsOff || DrivenDirection != null || Ladders.Count == 0 || !TakeHold(wish)) return false;
        }
        var ladder = _ladder!;
        var at = GlobalPosition;
        // Whoever jumps or swims up against a ladder means to catch it.
        if (jump && was)
        {
            LetGo();
            Velocity = ladder.Toward * -2.5f + Vector3.Up * 2.5f;
            free = true;
            return false;
        }
        if (_stepOver is { } over)
        {
            _climbTo = at.MoveToward(over, StepOverSpeed * dt);
            _climbed = 0f;
            if (!_climbTo.IsEqualApprox(over)) return true;
            _stepOver = null;
            if (!_leaving) return true;
            GlobalPosition = over;
            LetGo();
            Velocity = Vector3.Zero;
            free = true;
            return false;
        }

        if (wish == Vector3.Zero) _wayDown = Vector3.Zero;
        float toward = _wayDown != Vector3.Zero && wish.Dot(_wayDown) > .5f ? -1f : wish.Dot(ladder.Toward);
        float way = toward > .3f ? 1f : toward < -.3f ? -1f : 0f;
        float speed = ClimbSpeed * Math.Clamp(MoveSpeedMetersPerSecond / RunSpeed, .4f, 1.6f) * (slow ? .5f : 1f);
        float height = Math.Clamp(at.Y + way * speed * dt, ladder.Foot.Y, ladder.Top.Y);
        // They may have caught it a little to one side, or from below.
        _climbTo = at.MoveToward(ladder.At(height), (speed + StepOverSpeed) * dt);
        _climbed = (_climbTo.Y - at.Y) / dt;
        if (way > 0f && height >= ladder.Top.Y - .001f && ladder.Off is { } off) (_stepOver, _leaving) = (off + Vector3.Up * .03f, true);
        // The ground, or water deep enough to swim in.
        if (way < 0f && (height <= ladder.Foot.Y + .001f && at.DistanceTo(ladder.Foot) < .1f || Submerged(.75f)))
        {
            LetGo();
            Velocity = Vector3.Zero;
            free = true;
            return false;
        }
        return true;
    }

    private bool TakeHold(Vector3 wish)
    {
        var feet = GlobalPosition;
        var heading = wish.Normalized();
        bool stands = IsOnFloor() && !_swimming;
        foreach (var ladder in Ladders)
        {
            if (feet.Y < ladder.Foot.Y - Reach || feet.Y > ladder.Top.Y + 1f) continue;
            // Those are run up like a hill. Only a body too wide for the hatch at the top has to climb the rest.
            if (ladder.IsRamp && _stuckFor < .25f && !_swimming) continue;
            var apart = feet - ladder.At(feet.Y);
            apart.Y = 0f;
            if (apart.LengthSquared() > 9f) continue;
            float beside = MathF.Abs(apart.Dot(ladder.Side)), depth = apart.Dot(ladder.Toward);
            if (ladder.Top.Y - feet.Y > (ladder.IsRamp ? .05f : .5f) && heading.Dot(ladder.Toward) > .6f && beside <= ladder.Half + .2f
                && depth > -MathF.Max(_capsuleRadiusMeters, CapsuleRadius) - .45f && depth < .4f && Velocity.Y > -CatchSpeed
                && (feet.Y > ladder.Foot.Y - 1.2f || !IsBlocked(feet + Vector3.Up, ladder.Foot + Vector3.Up)))
            {
                _ladder = ladder;
                _stepOver = null;
                _wayDown = Vector3.Zero;
                return true;
            }
            // Over the edge at the top.
            if (ladder.IsRamp || !stands || ladder.Off is not { } off || MathF.Abs(feet.Y - ladder.Top.Y) > .6f) continue;
            var edge = ladder.Top - feet;
            edge.Y = 0f;
            float gap = edge.Length();
            float reach = _capsuleRadiusMeters * 1.5f + 1f;
            if (gap > MathF.Max(reach, off.DistanceTo(ladder.Top) + .2f) || gap > .05f && heading.Dot(edge / gap) < .75f || !IsEdge(ladder)) continue;
            // Where the floor ends farther away, the very next step has to be the fall.
            var next = feet + heading * (_capsuleRadiusMeters + .15f);
            if (gap > reach && IsBlocked(next + Vector3.Up * .5f, next + Vector3.Down)) continue;
            _ladder = ladder;
            (_stepOver, _leaving, _wayDown) = (ladder.Top, false, heading);
            return true;
        }
        return false;
    }

    /// <summary>No floor at the top on the side of the rungs, so a step that way would be a fall. A ladder that leans has its own rungs there.</summary>
    private bool IsEdge(Ladder ladder)
    {
        for (float back = 0f; back < .7f; back += .3f)
        {
            var place = ladder.Top - ladder.Toward * back;
            if (!IsBlocked(place + Vector3.Up * .5f, place + Vector3.Down)) return true;
        }
        return false;
    }

    private bool IsBlocked(Vector3 from, Vector3 to)
    {
        using var ray = PhysicsRayQueryParameters3D.Create(from, to, CollisionMask);
        ray.Exclude = [GetRid()];
        return GetWorld3D().DirectSpaceState.IntersectRay(ray).Count > 0;
    }

    private void TurnBody(float dt)
    {
        float want = _ladder is { } ladder ? Mathf.AngleDifference(FacingYaw, ladder.Yaw) : 0f;
        _bodyTurn = MathF.Abs(want - _bodyTurn) < .001f ? want : Mathf.LerpAngle(_bodyTurn, want, 1f - MathF.Exp(-12f * dt));
    }
}

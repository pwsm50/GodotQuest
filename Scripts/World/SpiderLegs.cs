using Godot;

namespace CampCheck.World;

/// <summary>
/// Walks a giant spider on the real ground. Every foot is planted on a spot of the world and stays there until the body
/// has moved too far from it, so nothing slides. How the feet stand gives the height and the tilt of the body, and the
/// legs are bent to reach from the one to the other. Only a picture: each game works it out by itself from where the
/// creature is. docs/reference/terrorantula.md.
/// </summary>
public partial class SpiderLegs : SkeletonModifier3D
{
    /// <summary>What the legs have to know of whoever walks on them.</summary>
    /// <param name="Ground">Where they are, at their feet.</param>
    /// <param name="Yaw">Which way the body is turned.</param>
    /// <param name="Swims">Nothing is under the feet, however near the bottom is.</param>
    internal readonly record struct Stance(Vector3 Ground, float Yaw, bool Swims = false, bool Dead = false);

    /// <summary>The size of the raid spider, in meters to a unit of the model. Smaller ones have quicker legs.</summary>
    private const float Giant = 3.05f;
    // In units of the model "spi", whose front is +X. The ends of the feet have no bone of their own.
    private static readonly (string Bones, Vector3 Foot)[] Feet =
    [
        ("1l", new(.87f, -.35f, -.70f)), ("1r", new(.87f, -.35f, .70f)), ("2l", new(-.05f, -.36f, -1.20f)), ("2r", new(-.05f, -.36f, 1.20f)),
        ("3l", new(-.61f, -.32f, -1.09f)), ("3r", new(-.61f, -.32f, 1.09f)), ("4l", new(-1.18f, -.33f, -.57f)), ("4r", new(-1.18f, -.33f, .57f)),
    ];
    /// <summary>How high the body stands above its feet, how low it may hang over the ground, and how low it lies when dead.</summary>
    private const float Stands = 2.2f, Hangs = 1.8f, Lies = .98f;
    /// <summary>How much lower the clips hold the body than the skeleton at rest does.</summary>
    private const float Crouches = .62f;
    private const float MostTilt = 1.1f;
    /// <summary>How far the middle of a leg stays above the ground.</summary>
    private const float Clear = .3f;
    /// <summary>It turns at most this fast, whatever the server says about where it looks.</summary>
    private const float TurnsPerSecond = 1.5f;
    internal const float DeathSeconds = 2.6f;
    private const float StrikeSeconds = .95f, SlamAt = .42f, RearSeconds = 2f;

    private sealed class Leg
    {
        internal int[] Bones = null!;
        /// <summary>Where it joins the body and where its foot belongs, from the middle of the body.</summary>
        internal Vector3 Hip, Home;
        /// <summary>Its joints and the foot at rest: how far out and how high, from the hip.</summary>
        internal Vector2[] Rest = null!;
        internal float Azimuth;
        internal int Pair;
        /// <summary>Which of the two sets of four it steps with.</summary>
        internal bool Odd;
        internal Vector3 At, From, To, Wanted, Drift;
        /// <summary>Where it joins the body now, and how long it is.</summary>
        internal Vector3 Joint;
        internal float Length;
        /// <summary>How much higher its knees are held than at rest, so that they stay out of a slope.</summary>
        internal float Arch;
        /// <summary>For the ground under the knees and the checks: its joints and its end in the world.</summary>
        internal readonly Vector3[] Joints = new Vector3[5];
        /// <summary>Held up to strike or to threaten.</summary>
        internal bool Raised;
        /// <summary>How far through a step, below zero while it waits for its turn, or null on the ground.</summary>
        internal float? Step;
        internal float Seconds, Lift;
        internal bool Swings => Step != null;
    }

    private readonly Func<Stance> _stance;
    private bool _aloft, _fallen;
    private readonly Func<float, float, float, float> _ground;
    private Leg[]? _legs;
    private int _body, _abdomen;
    private Vector3 _bodyRest;
    private bool _stands;
    private Vector3 _place, _speed;
    private float _yaw, _turn;
    private float _height, _climb, _level;
    private float _scale = 1f;
    private Vector2 _tilt, _tilting;
    private Vector2 _tail, _tailing;
    private Vector3 _sway;
    private float _still, _strike = -1f, _rear, _rearing, _dying = -1f;
    private int _strikes;

    /// <param name="ground">The ground at a place, nearest to a height. NaN where there is none.</param>
    internal SpiderLegs(Func<Stance> stance, Func<float, float, float, float> ground) => (_stance, _ground) = (stance, ground);

    /// <summary>How quickly a body of this size moves, against the giant. Weight swings like a pendulum.</summary>
    private static float Quick(float scale) => MathF.Sqrt(Giant / MathF.Max(.05f, scale));

    /// <summary>How much of the clip that plays still moves the body.</summary>
    internal float ClipShare { get; set; } = .5f;
    /// <summary>For the checks: where the feet are, whether each is on the ground, and where the body is.</summary>
    internal IReadOnlyList<(Vector3 At, bool Down)> FeetForTest => (_legs ?? []).Select(l => (l.At, !l.Swings && !l.Raised)).ToList();
    internal string ReachForTest => string.Join(" ", (_legs ?? []).Select(l => $"{l.At.DistanceTo(l.Joint) / l.Length / _scale:0.00}"));
    internal string StateForTest => $"tilt {_tilt.Length():0.00}, " + string.Join("; ", (_legs ?? []).Select((l, i) => (l, i, deep: Buried(l))).Where(x => x.deep > .3f).Select(x => $"leg {x.i} deep {x.deep:0.0} arch {x.l.Arch:0.0} step {x.l.Step:0.0} out {(x.l.At.DistanceTo(x.l.Joint) / x.l.Length / _scale):0.00} to {(x.l.To.DistanceTo(x.l.Joint) / x.l.Length / _scale):0.00}"));
    internal IEnumerable<Vector3[]> JointsForTest => (_legs ?? []).Select(l => l.Joints);
    internal float ScaleForTest { get; private set; }
    internal Vector3 BodyForTest { get; private set; }
    internal Vector2 TiltForTest => _tilt;
    /// <summary>For the checks: how far the ends of the legs were from where the feet should be, at worst.</summary>
    internal float WorstReach { get; private set; }
    internal bool AloftForTest => _aloft;
    internal int StepsForTest { get; private set; }

    /// <summary>What it does with its legs for a swing, a wound or a spell.</summary>
    internal void Act(AvatarAnimState state)
    {
        // A blow that hardly moves a giant would shake it from side to side with a raid around it.
        ClipShare = state == AvatarAnimState.Damage ? .12f : .5f;
        if (state == AvatarAnimState.Attack) Strike();
        else if (state == AvatarAnimState.Cast) Rear(RearSeconds);
    }

    /// <summary>One of the front legs comes down on whoever stands before it.</summary>
    internal void Strike()
    {
        if (_strike >= 0f || _rearing > 0f || _dying >= 0f) return;
        _strike = 0f;
        _strikes++;
    }

    /// <summary>Stands up on its back legs while it casts.</summary>
    internal void Rear(float seconds) => _rearing = MathF.Max(_rearing, seconds);

    /// <summary>The legs give way.</summary>
    /// <param name="from">The living body, whose stance it takes over.</param>
    /// <param name="over">It has been lying there for long.</param>
    internal void Collapse(SpiderLegs? from, bool over)
    {
        _dying = over ? DeathSeconds : 0f;
        ClipShare = 0f;
        if (over || from is not { _legs: { } legs, _stands: true }) return;
        _legs = legs;
        (_body, _abdomen, _bodyRest, _stands) = (from._body, from._abdomen, from._bodyRest, true);
        (_place, _yaw, _height, _level, _tilt, _sway) = (from._place, from._yaw, from._height, from._level, from._tilt, from._sway);
        _scale = from._scale;
        foreach (var leg in legs) if (leg.Swings) { leg.Step = null; leg.At.Y = Floor(leg.At); }
        // They are the corpse's now. Whoever comes up again in the old body gets new ones.
        (from._legs, from._stands) = (null, false);
    }

    private void Prepare(Skeleton3D rig)
    {
        _body = rig.FindBone("pe");
        _abdomen = rig.FindBone("ab");
        _bodyRest = rig.GetBoneGlobalRest(_body).Origin;
        _legs = Feet.Select((foot, i) =>
        {
            int[] bones = new[] { "th", "ca", "bo", "to" }.Select(b => rig.FindBone(b + foot.Bones)).ToArray();
            var at = bones.Select(b => rig.GetBoneGlobalRest(b).Origin).ToList();
            at.Add(at[^1] + foot.Foot);
            Vector3 whole = at[^1] - at[0];
            return new Leg
            {
                Bones = bones, Hip = at[0] - _bodyRest, Home = at[^1] - _bodyRest, Azimuth = MathF.Atan2(whole.Z, whole.X), Pair = i / 2, Odd = (i / 2 + i) % 2 == 1,
                Length = at.Zip(at.Skip(1), (a, b) => a.DistanceTo(b)).Sum(),
                Rest = at.Select(p => new Vector2(new Vector2(p.X - at[0].X, p.Z - at[0].Z).Length(), p.Y - at[0].Y)).ToArray(),
            };
        }).ToArray();
    }

    /// <summary>Whether this skeleton is the one that the legs are made for.</summary>
    internal static bool Fits(Skeleton3D rig)
        => rig.FindBone("pe") >= 0 && rig.FindBone("ab") >= 0 && Feet.All(f => new[] { "th", "ca", "bo", "to" }.All(b => rig.FindBone(b + f.Bones) >= 0));

    /// <summary>
    /// The ground under a place, followed from under the body outward. So it is neither a treetop beside a raised foot nor
    /// missed on a steep slope. NaN where it breaks off.
    /// </summary>
    /// <param name="passed">Gets the ground on the way.</param>
    private float Trace(Vector3 at, float scale, List<Vector3>? passed = null)
    {
        Vector3 from = _place, way = Flat(at - from);
        int steps = Math.Clamp((int)MathF.Ceiling(way.Length() / MathF.Max(1.2f * scale, .6f)), 1, 16);
        float last = from.Y, y = last;
        for (int i = passed == null ? 1 : 0; i <= steps; i++)
        {
            Vector3 spot = from + way * ((float)i / steps);
            // A little above, so that it takes the top of a low rock and not the sand under it.
            y = _ground(spot.X, spot.Z, last + .6f * scale);
            if (!float.IsFinite(y)) continue;
            last = y;
            passed?.Add(spot with { Y = y });
        }
        _lastGround = last;
        return y;
    }

    private float _lastGround;
    private readonly List<Vector3> _way = [];

    private float Floor(Vector3 at) => Trace(at, _scale) is var y && float.IsFinite(y) ? y : _lastGround;

    /// <summary>
    /// The place nearest to the wanted one that has ground and that the leg reaches, over whatever lies between. At the edge of
    /// a pit and before a steep rise it steps shorter.
    /// </summary>
    private Vector3 Foothold(Leg leg, Vector3 at, float scale)
    {
        Vector3 best = at;
        float least = float.MaxValue, length = leg.Length * scale * .96f;
        foreach (float part in new[] { 1f, .85f, .7f, .55f, .4f, .28f })
        {
            Vector3 spot = leg.Joint.Lerp(at, part);
            _way.Clear();
            spot.Y = Trace(spot, scale, _way);
            bool lies = float.IsFinite(spot.Y);
            if (!lies) spot.Y = _lastGround;
            float far = spot.DistanceTo(leg.Joint);
            foreach (Vector3 rise in _way)
            {
                // Only what lies between the hip and the foot.
                Vector3 over = rise + Vector3.Up * (Clear * scale);
                float along = Flat(over - leg.Joint).Dot(Flat(spot - leg.Joint)) / MathF.Max(.01f, Flat(spot - leg.Joint).LengthSquared());
                if (along is > 0f and < .85f && over.Y > Mathf.Lerp(leg.Joint.Y, spot.Y, along)) far = MathF.Max(far, over.DistanceTo(leg.Joint) + over.DistanceTo(spot));
            }
            if (lies && far < length) return spot;
            if (!lies) far += 100f * scale;
            if (far < least) (best, least) = (spot, far);
        }
        return best;
    }

    private static Vector3 Flat(Vector3 v) => new(v.X, 0f, v.Z);
    private static float Ease(float t) => t <= 0f ? 0f : t >= 1f ? 1f : t * t * (3f - 2f * t);

    /// <summary>Pulls a value to its goal without swinging past it.</summary>
    private static void Spring(ref float value, ref float speed, float goal, float quick, float dt)
    {
        float x = value - goal, f = MathF.Exp(-quick * dt), b = speed + quick * x;
        value = goal + (x + b * dt) * f;
        speed = (speed - quick * b * dt) * f;
    }

    private static void Spring(ref Vector2 value, ref Vector2 speed, Vector2 goal, float quick, float dt)
    {
        Spring(ref value.X, ref speed.X, goal.X, quick, dt);
        Spring(ref value.Y, ref speed.Y, goal.Y, quick, dt);
    }

    public override void _ProcessModificationWithDelta(double delta)
    {
        if (GetSkeleton() is not { } rig || !rig.IsVisibleInTree()) return;
        if (_legs == null) Prepare(rig);
        // A long wait is no reason to leap.
        float dt = MathF.Min((float)delta, .1f);
        Transform3D world = rig.GlobalTransform;
        float scale = world.Basis.X.Length();
        if (scale < .001f) return;
        ScaleForTest = _scale = scale;
        Stance stance = _stance();
        // A corpse of its own has begun to fall already. Players fall and get up in the same body.
        if (_fallen != stance.Dead)
        {
            _fallen = stance.Dead;
            _dying = _fallen ? 0f : -1f;
        }
        var holder = new Transform3D(new Basis(Vector3.Up, stance.Yaw), stance.Ground);
        Transform3D within = holder.AffineInverse() * world;
        // Whoever runs up a steep slope is a little above it with their middle.
        float below = _ground(stance.Ground.X, stance.Ground.Z, stance.Ground.Y);
        _aloft = _dying < 0f && (stance.Swims || !float.IsFinite(below) || stance.Ground.Y - below > MathF.Max(.9f * scale, .5f));
        // The clips move the body as well, and the feet stay where they are.
        Transform3D plays = rig.GetBoneGlobalPose(_body);
        plays.Origin.Y += Crouches;
        Transform3D clip = new Transform3D(Basis.Identity, _bodyRest).InterpolateWith(plays, _dying >= 0f ? 0f : ClipShare);

        Move(holder, within, scale, dt);
        var still = new Transform3D(new Basis(Vector3.Up, _yaw), _place) * within;
        Walk(still, scale, dt);
        Transform3D stands = Carry(still, scale, dt);
        Transform3D inside = world.AffineInverse(), body = inside * stands * clip;
        body.Basis = body.Basis.Orthonormalized();
        rig.SetBoneGlobalPose(_body, body);
        BodyForTest = world * body.Origin;
        Transform3D fromBody = body.AffineInverse() * inside;
        foreach (Leg leg in _legs!) Reach(rig, leg, body, fromBody * leg.At, world, dt);
        _arches = false;
        Drag(rig, dt);
    }

    /// <summary>The body follows the creature a little softened, and turns no faster than such a weight can.</summary>
    private void Move(Transform3D holder, Transform3D within, float scale, float dt)
    {
        float yaw = holder.Basis.GetEuler().Y, quick = Quick(scale);
        if (!_stands || Flat(holder.Origin - _place).Length() > 8f * scale)
        {
            (_place, _yaw, _speed, _turn, _stands) = (holder.Origin, yaw, Vector3.Zero, 0f, true);
            var home = new Transform3D(new Basis(Vector3.Up, _yaw), _place) * within;
            (_level, _tilt) = (_place.Y, Vector2.Zero);
            (_height, _climb, _tilting, _sway) = (_place.Y + Stands * scale, 0f, Vector2.Zero, Vector3.Zero);
            // Take the slope it stands on at once: the feet give the tilt, and the tilt gives better places for the feet.
            for (int i = 0; i < 4; i++)
            {
                foreach (Leg leg in _legs!)
                {
                    Place(leg, home, scale);
                    leg.At = leg.From = leg.To = Foothold(leg, leg.Wanted, scale);
                    (leg.Step, leg.Drift, leg.Raised) = (null, Vector3.Zero, false);
                }
                _settle = true;
                if (i < 3) Carry(home, scale, 0f);
            }
            _arches = true;
        }
        if (dt <= 0f || _dying >= 0f) return;
        Vector3 before = _place;
        _place += (holder.Origin - _place) * (1f - MathF.Exp(-6f * quick * dt));
        _speed = _speed.Lerp((_place - before) / dt, 1f - MathF.Exp(-8f * quick * dt)).LimitLength(20f);
        float left = Mathf.AngleDifference(_yaw, yaw);
        _turn = Mathf.Lerp(_turn, Mathf.Clamp(left * 4f * quick, -TurnsPerSecond * quick * quick, TurnsPerSecond * quick * quick), 1f - MathF.Exp(-8f * quick * dt));
        float by = _turn * dt;
        _yaw += MathF.Abs(by) > MathF.Abs(left) ? left : by;
    }

    private bool _settle, _arches;

    /// <summary>Where a foot belongs and where its leg begins, on the slope that the body lies on.</summary>
    private void Place(Leg leg, Transform3D still, float scale)
    {
        Vector3 middle = still * _bodyRest;
        var lean = new Basis(new Quaternion(Vector3.Up, new Vector3(-_tilt.X, 1f, -_tilt.Y).Normalized()));
        Vector3 reach = Flat(still * (_bodyRest + leg.Home) - middle), hip = still * (_bodyRest + leg.Hip) - middle;
        leg.Wanted = middle + Flat(lean * reach);
        leg.Joint = (middle + _sway) with { Y = _height } + lean * hip;
    }

    // ------------------------------------------------------------------------------------------------ the feet

    private void Walk(Transform3D still, float scale, float dt)
    {
        float quickest = 0f;
        foreach (Leg leg in _legs!)
        {
            Place(leg, still, scale);
            // How the place moves where this foot belongs. In a turn it differs from leg to leg.
            leg.Drift = Flat(_speed) + Vector3.Up.Cross(Flat(leg.Wanted - _place)) * _turn;
            quickest = MathF.Max(quickest, leg.Drift.Length());
        }
        if (_dying >= 0f) { Crumple(still, scale, dt); return; }
        if (_aloft) { Dangle(still, scale, dt); return; }
        _still = quickest < .05f * scale ? _still + dt : 0f;
        bool strikes = _strike >= 0f || _rear > .02f;
        // Whatever hangs in the air when a strike is over steps down to its place.
        if (!strikes)
            foreach (Leg leg in _legs!.Where(l => l.Raised)) Lift(leg, scale, 3f, 0f);
        // Eight legs step in two sets of four, and one set always stands.
        foreach (bool odd in new[] { false, true })
        {
            if (_legs.Any(l => l.Odd != odd && l.Swings)) continue;
            var ready = _legs.Where(l => l.Odd == odd && !l.Swings && !(strikes && l.Pair == 0)).ToList();
            bool Behind(Leg l, float part)
            {
                if (_still > .5f) return Flat(Foothold(l, l.Wanted, scale) - l.At).Length() > MathF.Min(1.5f, .2f + .8f * (_still - .5f)) * scale;
                Vector3 off = Flat(l.Wanted - l.At);
                float pace = l.Drift.Length(), reach = Stride(pace, scale);
                return pace > .05f * scale && off.Dot(l.Drift / pace) > reach * part || off.Length() > reach * 1.4f * part;
            }
            if (!ready.Any(l => Behind(l, 1f))) continue;
            // Standing still again, it sorts its feet one after the other.
            bool sorts = _still > .5f;
            var go = sorts ? ready.Where(l => Behind(l, 1f)).Take(1) : ready.Where(l => Behind(l, .1f));
            foreach (Leg leg in go) Lift(leg, scale, quickest, delay: (3 - leg.Pair) * .07f / Quick(scale));
            break;
        }
        // Before a leg would have to stretch beyond its length, it lets go whatever the others do.
        // Standing still it sorts its feet instead, or it would trample where nothing is in reach.
        if (_still <= .5f) foreach (Leg leg in _legs.Where(l => !l.Swings && !l.Raised && l.At.DistanceTo(l.Joint) > l.Length * scale * .985f)) Lift(leg, scale, 6f, 0f);
        foreach (Leg leg in _legs) Swing(leg, scale, dt);
        if (strikes) Threaten(still, scale, dt);
    }

    /// <summary>How far ahead of its place a foot comes down, and how far behind it lets go.</summary>
    private static float Stride(float pace, float scale) => Mathf.Clamp(pace * .55f, .45f * scale, 1.5f * scale);

    private void Lift(Leg leg, float scale, float pace, float delay)
    {
        (leg.From, leg.Raised) = (leg.At, false);
        leg.Step = -delay;
        // A step has to be over before the other four legs are at their end.
        float swift = MathF.Sqrt(Giant * scale);
        leg.Seconds = MathF.Min(Mathf.Lerp(.8f, .45f, Mathf.Clamp(pace / (2f * swift), 0f, 1f)) / Quick(scale), 1.6f * Stride(pace, scale) / MathF.Max(.01f, pace));
        Aim(leg, scale);
        StepsForTest++;
    }

    private void Aim(Leg leg, float scale)
    {
        float pace = leg.Drift.Length();
        Vector3 at = leg.Wanted + (pace > .05f * scale ? leg.Drift / pace * Stride(pace, scale) + leg.Drift * (1f - Math.Max(0f, leg.Step ?? 0f)) * leg.Seconds : Vector3.Zero);
        leg.To = Foothold(leg, at, scale);
        Vector3 mid = (leg.From + leg.To) / 2f;
        float over = Floor(mid) - mid.Y;
        leg.Lift = .5f * scale + Flat(leg.To - leg.From).Length() * .15f + MathF.Max(0f, over);
    }

    private void Swing(Leg leg, float scale, float dt)
    {
        if (leg.Step is not { } step) return;
        step += dt / leg.Seconds;
        leg.Step = step;
        if (step <= 0f) return;
        if (step >= 1f) { (leg.At, leg.Step) = (leg.To, null); return; }
        if (step < .7f) Aim(leg, scale);
        Vector3 at = leg.From.Lerp(leg.To, Ease(step));
        // Up quickly, and down with weight.
        at.Y = Mathf.Lerp(leg.From.Y, leg.To.Y, Ease(step)) + leg.Lift * MathF.Sin(MathF.PI * MathF.Pow(step, .85f));
        // It never dips into a rise on the way.
        leg.At = at with { Y = MathF.Max(at.Y, Floor(at)) };
    }

    /// <summary>The front legs in the air: one that strikes, or both while it rears.</summary>
    private void Threaten(Transform3D still, float scale, float dt)
    {
        if (_strike >= 0f && (_strike += dt / StrikeSeconds) >= 1f) _strike = -1f;
        foreach (Leg leg in _legs!.Where(l => l.Pair == 0))
        {
            float side = MathF.Sign(leg.Home.Z);
            bool hits = _strike >= 0f && side == (_strikes % 2 == 0 ? 1f : -1f);
            if (!hits && _rear <= .02f)
            {
                // Down again beside the other one.
                if (!leg.Swings && Flat(leg.Wanted - leg.At).Length() > .6f * scale) Lift(leg, scale, 2f, 0f);
                continue;
            }
            Vector3 up = still * (_bodyRest + new Vector3(4.6f, 3.4f, side * 2.6f)), down = still * (_bodyRest + new Vector3(2.6f, 0f, side * .5f));
            down.Y = Floor(down);
            Vector3 goal = up;
            float quick = 7f;
            if (hits && _strike > .28f) (goal, quick) = (down, 22f);
            if (hits && _strike > .6f) (goal, quick) = (leg.Wanted + Vector3.Up * (.5f * scale * (1f - _strike) * 2.5f), 9f);
            leg.At += (goal - leg.At) * (1f - MathF.Exp(-quick * dt));
            leg.At.Y = MathF.Max(leg.At.Y, Floor(leg.At));
            (leg.From, leg.Step, leg.Raised) = (leg.At, null, true);
        }
    }

    /// <summary>In water, in a jump or in the air by magic there is nothing to stand on, and the legs hang from the body.</summary>
    private void Dangle(Transform3D still, float scale, float dt)
    {
        _level = _place.Y;
        foreach (Leg leg in _legs!)
        {
            Vector3 at = still * (_bodyRest + leg.Home * new Vector3(.8f, 1f, .8f));
            at.Y = _place.Y + .25f * scale * MathF.Sin(Time.GetTicksMsec() / 260f + leg.Pair * 1.6f + (leg.Odd ? 3.1f : 0f));
            leg.At += (at - leg.At) * (1f - MathF.Exp(-12f * dt));
            leg.At.Y = MathF.Max(leg.At.Y, Floor(leg.At));
            (leg.From, leg.To, leg.Step, leg.Raised) = (leg.At, leg.At, null, true);
        }
    }

    /// <summary>In death the feet are drawn in toward the body, one after the other.</summary>
    private void Crumple(Transform3D still, float scale, float dt)
    {
        _dying += dt;
        foreach (Leg leg in _legs!)
        {
            int order = leg.Pair * 2 + (leg.Odd ? 1 : 0);
            float after = order * 5 % 8 * .11f, part = _settle && _dying >= DeathSeconds ? 1f : 1f - MathF.Exp(-3.2f * dt);
            if (_dying < after) continue;
            Vector3 at = still * (_bodyRest + leg.Home * new Vector3(.6f + order % 3 * .06f, 1f, .55f + order % 2 * .08f));
            at.Y = Floor(at);
            leg.Step = null;
            leg.At += (at - leg.At) * part;
            leg.At.Y = Floor(leg.At);
        }
    }

    // ------------------------------------------------------------------------------------------------ the body

    /// <summary>Lays the body over the feet: the plane they stand on gives its height and tilt.</summary>
    private Transform3D Carry(Transform3D still, float scale, float dt)
    {
        Vector3 middle = still * _bodyRest;
        float sw = 0, sx = 0, sz = 0, sy = 0, xx = 0, xz = 0, zz = 0, xy = 0, zy = 0;
        Vector3 pull = Vector3.Zero;
        foreach (Leg leg in _legs!)
        {
            bool raised = leg.Pair == 0 && (_strike >= 0f || _rear > .02f);
            float w = leg.Swings ? .3f : raised ? .15f : 1f;
            Vector3 at = leg.Step is { } step ? leg.From.Lerp(leg.To, Ease(step)) : leg.At;
            if (raised) at.Y = Floor(at);
            float x = at.X - middle.X, z = at.Z - middle.Z, y = at.Y;
            sw += w; sx += w * x; sz += w * z; sy += w * y; xx += w * x * x; xz += w * x * z; zz += w * z * z; xy += w * x * y; zy += w * z * y;
            pull += Flat(at - leg.Wanted) * w;
        }
        // Least squares: y = base + a x + b z.
        float mx = sx / sw, mz = sz / sw, my = sy / sw, cxx = xx / sw - mx * mx, cxz = xz / sw - mx * mz, czz = zz / sw - mz * mz, cxy = xy / sw - mx * my, czy = zy / sw - mz * my;
        float det = MathF.Max(1e-4f, cxx * czz - cxz * cxz), a = (cxy * czz - czy * cxz) / det, b = (czy * cxx - cxy * cxz) / det;
        var slope = new Vector2(a, b) * .9f;
        if (slope.Length() > MostTilt) slope = slope.Normalized() * MostTilt;
        float ground = my - a * mx - b * mz;
        _level = ground;
        // Measured upright, a body on a slope is higher over the ground.
        float steep = MathF.Sqrt(1f + slope.LengthSquared());
        float goal = ground + Stands * scale * steep - .07f * scale * _legs.Count(l => l.Swings);

        // Nothing under the belly may touch it.
        Vector3 ahead = Flat(still.Basis.X).Normalized();
        float under = float.MinValue;
        foreach (float along in new[] { -1.6f, -.8f, 0f, .7f })
        {
            Vector3 at = middle + ahead * (along * scale);
            under = MathF.Max(under, Floor(at) - (ahead.X * slope.X + ahead.Z * slope.Y) * along * scale);
        }
        if (_aloft) (under, slope) = (_place.Y, Vector2.Zero);
        goal = MathF.Max(goal, under + Hangs * scale * steep);

        _rearing -= dt;
        _rear = Mathf.MoveToward(_rear, _rearing > 0f ? 1f : 0f, dt * (_rearing > 0f ? 1.6f : 2.4f));
        float lifts = Ease(_rear) * .28f;
        if (_strike >= 0f) lifts += _strike < SlamAt ? .13f * Ease(_strike / .28f) : -.07f * (1f - Ease((_strike - SlamAt) / (1f - SlamAt)));
        slope += new Vector2(ahead.X, ahead.Z) * lifts;
        goal += lifts * 1.2f * scale;
        float quick = (_aloft ? 20f : _strike >= 0f ? 9f : 6f) * Quick(scale);

        if (_dying >= 0f)
        {
            // It sinks, then drops, and rolls a little to one side.
            goal = Mathf.Lerp(MathF.Max(goal, under), under + Lies * scale, Ease(_dying / 1.1f));
            Vector3 across = ahead.Cross(Vector3.Up);
            slope += new Vector2(across.X, across.Z) * (.13f * Ease(_dying / 1.5f));
            quick = 9f;
        }
        Vector3 sway = _dying >= 0f ? _sway : pull / sw * .22f;
        if (sway.Length() > .5f * scale) sway = sway.Normalized() * (.5f * scale);
        if (_settle) { (_height, _tilt, _climb, _tilting) = (goal, slope, 0f, Vector2.Zero); _settle = false; }
        else if (dt > 0f)
        {
            Spring(ref _height, ref _climb, goal, quick, dt);
            Spring(ref _tilt, ref _tilting, slope, quick * .8f, dt);
            _sway = _sway.Lerp(sway, 1f - MathF.Exp(-5f * dt));
        }
        // Hard stops, whatever the springs do: neither in the ground nor off its legs.
        _height = MathF.Max(_height, under + (_dying >= 0f ? Lies * .93f : Hangs * .85f) * scale * steep);

        Vector3 normal = new Vector3(-_tilt.X, 1f, -_tilt.Y).Normalized();
        var lean = new Basis(new Quaternion(Vector3.Up, normal));
        return new Transform3D(lean, (middle + _sway) with { Y = _height }) * new Transform3D(Basis.Identity, -middle) * still;
    }

    /// <summary>The heavy abdomen comes after the rest of the body.</summary>
    private void Drag(Skeleton3D rig, float dt)
    {
        var goal = new Vector2(Mathf.Clamp(-_turn * .22f, -.3f, .3f), Mathf.Clamp(_climb * .025f, -.2f, .2f) + (_dying >= 0f ? .1f : 0f));
        if (dt > 0f) Spring(ref _tail, ref _tailing, goal, 5f, dt);
        var pose = rig.GetBoneGlobalPose(_abdomen);
        Basis body = rig.GetBoneGlobalPose(_body).Basis.Orthonormalized();
        pose.Basis = new Basis(body.Y, _tail.X) * new Basis(body.Z, _tail.Y) * pose.Basis;
        rig.SetBoneGlobalPose(_abdomen, pose);
    }

    // ------------------------------------------------------------------------------------------------ the bones

    /// <summary>Bends one leg so that its end stands on the foot's place. All its joints lie in one upright plane.</summary>
    /// <param name="foot">The place, seen from the body.</param>
    private void Reach(Skeleton3D rig, Leg leg, Transform3D body, Vector3 foot, Transform3D world, float dt)
    {
        Vector3 to = foot - leg.Hip;
        float azimuth = MathF.Atan2(to.Z, to.X);
        // Under its own hip a leg has no direction.
        if (new Vector2(to.X, to.Z).Length() < .8f) azimuth = leg.Azimuth;
        var goal = new Vector2(to.X * MathF.Cos(azimuth) + to.Z * MathF.Sin(azimuth), to.Y);
        Span<Vector2> joints = stackalloc Vector2[5];
        var outward = new Vector3(MathF.Cos(azimuth), 0f, MathF.Sin(azimuth));
        Span<Vector2> begins = stackalloc Vector2[5];
        // Knees that would be in a slope go up. At once when it has just come, and softly after that.
        for (int i = 0; ; i++)
        {
            for (int j = 0; j < 5; j++) begins[j] = leg.Rest[j] + new Vector2(0f, j is 0 or 4 ? 0f : leg.Arch);
            Bend(begins, goal, joints);
            Transform3D stands = world * body;
            for (int j = 0; j < 5; j++) leg.Joints[j] = stands * (leg.Hip + outward * joints[j].X + Vector3.Up * joints[j].Y);
            if (i > 10) break;
            float deep = Buried(leg);
            // Going up it never waits once a knee is really in the ground.
            bool now = _arches || deep > Clear * .6f;
            if (i > 0 && !now || deep <= 0f && (_arches || deep > -.3f)) break;
            if (now) leg.Arch = MathF.Min(6f, leg.Arch + MathF.Max(.2f, deep));
            else leg.Arch = Mathf.Clamp(leg.Arch + (deep > 0f ? MathF.Min(deep * 2f + .1f, 6f * dt * Quick(_scale)) : -dt * Quick(_scale)), 0f, 6f);
        }
        WorstReach = MathF.Max(WorstReach, joints[4].DistanceTo(goal));
        var turned = new Basis(Vector3.Up, leg.Azimuth - azimuth);
        Vector3 hinge = outward.Cross(Vector3.Up);
        for (int i = 0; i < 4; i++)
        {
            Vector2 now = joints[i + 1] - joints[i], rest = leg.Rest[i + 1] - leg.Rest[i];
            float raised = MathF.Atan2(now.Y, now.X) - MathF.Atan2(rest.Y, rest.X);
            Vector3 at = leg.Hip + outward * joints[i].X + Vector3.Up * joints[i].Y;
            rig.SetBoneGlobalPose(leg.Bones[i], body * new Transform3D(new Basis(hinge, raised) * turned, at));
        }
    }

    /// <summary>How deep a knee, or the middle of a part between them, is in the ground, in units of the model. Below zero over it.</summary>
    private float Buried(Leg leg)
    {
        float deep = float.MinValue;
        void Look(Vector3 at, float clear) => deep = MathF.Max(deep, (Floor(at) - at.Y) / _scale + clear);
        for (int j = 1; j < 4; j++) Look(leg.Joints[j], Clear);
        Look(leg.Joints[1].Lerp(leg.Joints[2], .5f), Clear);
        Look(leg.Joints[2].Lerp(leg.Joints[3], .5f), Clear);
        Look(leg.Joints[3].Lerp(leg.Joints[4], .5f), .1f);
        return deep;
    }

    /// <summary>
    /// Four links from the hip to the goal, keeping their lengths. It always begins with the leg at rest, so the same place
    /// gives the same bend, and a knee never jumps to the other side.
    /// </summary>
    internal static void Bend(ReadOnlySpan<Vector2> rest, Vector2 goal, Span<Vector2> joints)
    {
        Span<float> length = stackalloc float[4];
        float all = 0f;
        rest.CopyTo(joints);
        for (int i = 0; i < 4; i++) all += length[i] = rest[i].DistanceTo(rest[i + 1]);
        if (goal.Length() > all * .998f) goal = goal.Normalized() * all * .998f;
        for (int pass = 0; pass < 24 && joints[4].DistanceTo(goal) > .004f; pass++)
        {
            joints[4] = goal;
            for (int i = 3; i >= 0; i--) joints[i] = joints[i + 1] + (joints[i] - joints[i + 1]).Normalized() * length[i];
            joints[0] = Vector2.Zero;
            for (int i = 0; i < 4; i++) joints[i + 1] = joints[i] + (joints[i + 1] - joints[i]).Normalized() * length[i];
        }
    }
}

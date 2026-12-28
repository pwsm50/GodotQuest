using Godot;

namespace CampCheck.World;

/// <summary>
/// How one number over a head moves, in pixels around the point above the head, up being negative. It is tossed up on a
/// soft spring, runs a little past its place, settles, drifts, and slips away. Nothing here needs a scene.
/// </summary>
internal sealed class NumberMotion
{
    internal const float Life = 1.5f;
    private const float Leaves = .95f, Row = 42, Stiffness = 13, Damping = .5f, PopStiffness = 19, PopDamping = .42f;

    private readonly float _x, _width, _weight;
    private float _rest = -76, _pop = .35f, _popSpeed;
    private Vector2 _speed;

    internal float Age { get; private set; }
    internal Vector2 Offset { get; private set; }
    internal bool Done => Age >= Life;

    /// <param name="side">-1 left, 0 straight up, 1 right.</param>
    /// <param name="width">Of the text, so that neighbours keep clear of it.</param>
    /// <param name="weight">1 for damage and healing, less for words such as Miss, which pop less.</param>
    internal NumberMotion(int side, float width, float weight, float stray = 0)
    {
        _x = side * 100 + stray;
        _width = width;
        _weight = weight;
        _speed = new Vector2(side * 120 + stray * 6, -430);
    }

    /// <summary>Moves older numbers of the same head up, out of the newest one's way. Oldest first.</summary>
    internal static void MakeRoom(IReadOnlyList<NumberMotion> numbers)
    {
        for (int i = numbers.Count - 2; i >= 0; i--)
        for (int j = numbers.Count - 1; j > i; j--)
        {
            var (older, newer) = (numbers[i], numbers[j]);
            if (Math.Abs(older._x - newer._x) < (older._width + newer._width) / 2 + 14 && older._rest > newer._rest - Row)
                older._rest = newer._rest - Row;
        }
    }

    internal void Step(float delta)
    {
        // Short steps, so that the springs swing alike at any frame rate.
        int steps = Math.Max(1, (int)MathF.Ceiling(MathF.Min(delta, .25f) * 240));
        float dt = MathF.Min(delta, .25f) / steps;
        for (int i = 0; i < steps; i++)
        {
            Age += dt;
            float leaving = MathF.Max(0, Age - Leaves);
            var goal = new Vector2(_x, _rest - Age * 14 - leaving * leaving * 150);
            _speed += ((goal - Offset) * Stiffness * Stiffness - _speed * 2 * Damping * Stiffness) * dt;
            Offset += _speed * dt;
            _popSpeed += ((1 - _pop) * PopStiffness * PopStiffness - _popSpeed * 2 * PopDamping * PopStiffness) * dt;
            _pop += _popSpeed * dt;
        }
        // A stall longer than that still counts toward its life.
        Age += MathF.Max(0, delta - .25f);
    }

    /// <summary>Pops in, stretches along with its speed, and shrinks a little on the way out.</summary>
    internal Vector2 Scale
    {
        get
        {
            float size = (1 + (_pop - 1) * _weight) * (1 - .25f * Mathf.SmoothStep(Leaves, Life, Age));
            float stretch = Math.Clamp(-_speed.Y / 3200, -.1f, .14f);
            return new Vector2(size * (1 - stretch), size * (1 + stretch));
        }
    }

    /// <summary>Leans into sideways movement, in radians.</summary>
    internal float Lean => Math.Clamp(_speed.X / 1800, -.16f, .16f);

    internal float Alpha => Mathf.SmoothStep(0, .06f, Age) * (1 - Mathf.SmoothStep(Leaves, Life, Age));
}

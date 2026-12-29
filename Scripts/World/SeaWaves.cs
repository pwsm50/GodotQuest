using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The waves of a zone at one moment: eight of them, half long and half short, that run about where the wind blows. Everything
/// follows from Norrath's clock and the weather, so all players on a server see the same wave in the same place and nothing is sent.
/// Shaders/waves.gdshaderinc has the same sums.
/// </summary>
internal sealed class SeaWaves(string zone)
{
    internal const int Count = 8, Long = 4;
    private const double DrawSeconds = .5, SettleMinutes = 20;
    // Lengths in metres, turned away from the wind by so many radians, and the share of the height.
    private static readonly (float Length, float Turn, float Share)[] Kinds =
    [
        (74, 0, .38f), (47, .35f, .29f), (31, -.5f, .21f), (20, .9f, .12f),
        (13, -.9f, .38f), (8.5f, .2f, .29f), (5.6f, 1.3f, .2f), (3.7f, -1.6f, .13f),
    ];

    /// <summary>For each wave: the direction times 2 pi / length, the phase, and the height in metres.</summary>
    internal readonly Vector4[] Waves = new Vector4[Count];
    /// <summary>What keeps a wave from being one straight crest after the other without end: Bend curves its crests by up to
    /// <see cref="Bow"/>, and Group makes it swell and die away along and across them. Direction times 2 pi / length, and the phase.</summary>
    internal readonly Vector4[] Bend = new Vector4[Count], Group = new Vector4[Count];
    /// <summary>In radians of the wave.</summary>
    private const float Bow = 1.7f;
    /// <summary>From nothing to one: how hard the wind has blown lately. A storm is 1.</summary>
    internal float Rough { get; private set; }

    /// <summary>For checks: this instead of the wind.</summary>
    internal static float? TestRough;

    private readonly float _way = MathF.Atan2(Game.Content.Wind.Way(zone).Z, Game.Content.Wind.Way(zone).X);
    private double _clock = Seconds, _drawn = double.MinValue;
    private float _before, _after;

    /// <summary>Seconds on the clock that the server hands to every game.</summary>
    private static double Seconds => GameClock.Exact * 3;

    internal void Step(double delta)
    {
        // Smoother than reading the clock, which runs in milliseconds and may be corrected.
        _clock += delta;
        double late = Seconds - _clock;
        _clock += Math.Abs(late) > .5 ? late : late * Math.Min(1, delta);
        double slot = Math.Floor(_clock / DrawSeconds);
        if (slot != _drawn)
        {
            _before = slot == _drawn + 1 ? _after : Wind(slot * DrawSeconds);
            _after = Wind((slot + 1) * DrawSeconds);
            _drawn = slot;
        }
        Set(_clock, TestRough ?? Mathf.Lerp(_before, _after, (float)(_clock / DrawSeconds - slot)));
    }

    /// <summary>The sea follows the wind slowly: what counts is the mean of the last minute.</summary>
    private float Wind(double seconds)
    {
        float sum = 0;
        const int looks = 8;
        for (int i = 0; i < looks; i++) sum += Game.Content.Wind.At(zone, seconds / 3 - SettleMinutes * i / (looks - 1));
        return sum / looks;
    }

    internal void Set(double seconds, float rough)
    {
        Rough = rough;
        float far = .12f + 1.48f * rough, near = .07f + .34f * rough;
        for (int i = 0; i < Count; i++)
        {
            var (length, turn, share) = Kinds[i];
            double k = Math.Tau / length;
            // Deep water: long waves run faster than short ones.
            double phase = i * 2.4 - Math.Sqrt(9.81 * k) * seconds;
            Waves[i] = new Vector4((float)(Math.Cos(_way + turn) * k), (float)(Math.Sin(_way + turn) * k), (float)(phase - Math.Floor(phase / Math.Tau) * Math.Tau), share * (i < Long ? far : near));
            // Both move with the energy of the wave, at half the speed of its crests.
            double go = .5 * Math.Sqrt(9.81 / k) * seconds;
            Bend[i] = Slow(k / (4.7 + .37 * i), 1.25 - .4 * (i % 3), 3.1 * i);
            Group[i] = Slow(k / (3.1 + .23 * (i * 3 % 5)), -.95 + .45 * (i % 4), 1.7 * i + 1);

            // Turned away from the way of the wave by so much, so mostly across it.
            Vector4 Slow(double q, double aside, double start)
            {
                double angle = start - q * Math.Cos(aside) * go;
                return new Vector4((float)(Math.Cos(_way + turn + aside) * q), (float)(Math.Sin(_way + turn + aside) * q), (float)(angle - Math.Floor(angle / Math.Tau) * Math.Tau), 0f);
            }
        }
    }

    /// <summary>Metres above or below the calm water.</summary>
    /// <param name="size">From <see cref="WaveMap.SizeAt"/>.</param>
    internal float Lift(float x, float z, float size)
    {
        if (size <= 0f) return 0f;
        float lift = 0f;
        for (int i = 0; i < Count; i++)
        {
            var w = Waves[i];
            var (b, g) = (Bend[i], Group[i]);
            float angle = w.X * x + w.Y * z + w.Z + Bow * MathF.Sin(b.X * x + b.Y * z + b.Z);
            float swell = .7f + .5f * MathF.Sin(g.X * x + g.Y * z + g.Z);
            lift += w.W * swell * (i < Long ? size * MathF.Sqrt(size) : size) * (MathF.Sin(angle) - .2f * MathF.Cos(2f * angle));
        }
        return lift;
    }
}

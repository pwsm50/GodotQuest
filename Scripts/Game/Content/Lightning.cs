namespace CampCheck.Game.Content;

/// <summary>
/// Where and when lightning strikes in a storm, computed from the clock and the weather alone, so everybody in a zone sees the
/// same bolt at the same moment and nothing is sent. docs/reference/storms.md
/// </summary>
internal static class Lightning
{
    /// <summary>Every bolt strikes once in each square of this many meters, so there is one near everybody in a zone of any size.</summary>
    internal const float Square = 1400f;
    /// <summary>At most one bolt in this many seconds, and never two within <see cref="Slot"/> - <see cref="Latest"/>: flashes in quick turn can trigger fits.</summary>
    internal const double Slot = 7, Latest = 4;
    /// <summary>Below this height of a storm nothing strikes the ground.</summary>
    private const float Raging = .35f;

    /// <param name="Age">Seconds since it struck.</param>
    /// <param name="X">Where in each square.</param>
    /// <param name="Seed">Its shape.</param>
    /// <param name="Far">Only a glow in the clouds, as in heavy rain.</param>
    internal readonly record struct Strike(double Age, float X, float Z, int Seed, bool Far);

    /// <summary>The last one, if it is no older than this many seconds.</summary>
    internal static Strike? Last(string zone, double within) => Last(zone, GameClock.Exact * 3, within);

    internal static Strike? Last(string zone, double seconds, double within)
    {
        long slot = (long)Math.Floor(seconds / Slot);
        for (long s = slot; s >= slot - 1; s--)
        {
            var dice = new Random(Mix(zone, s));
            double at = s * Slot + dice.NextDouble() * Latest;
            if (at > seconds) continue;
            if (seconds - at > within) return null;
            var then = Weather.At(zone, at / 3);
            if (then.Kind != Falling.Rain) continue;
            bool raging = then.Rage > Raging;
            if (raging ? dice.NextDouble() > .85 : s % 6 != 0 || then.Force < 3f || then.Strength < .9f) continue;
            return new Strike(seconds - at, dice.NextSingle() * Square, dice.NextSingle() * Square, dice.Next(), !raging);
        }
        return null;
    }

    private static int Mix(string zone, long slot)
    {
        uint hash = 2166136261;
        foreach (char c in Shared.JoinedZones.WholeOf(zone)) hash = (hash ^ c) * 16777619;
        return (int)((hash ^ (uint)slot * 2654435761) & 0x7fffffff);
    }
}

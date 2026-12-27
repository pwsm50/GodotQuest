namespace CampCheck.Game.Content;

/// <summary>
/// Norrath's clock, the one place to read the time from. A day takes 72 minutes, as in EverQuest. It follows the computer's
/// clock, so it needs no saving. A server, or debug mode, sets it by moving <see cref="Ahead"/>.
/// </summary>
internal static class GameClock
{
    internal const float SecondsPerHour = 180f;
    private const int DayMinutes = 24 * 60;

    /// <summary>Stops the clock, for checks.</summary>
    internal static long? Fixed { get; set; }

    /// <summary>How many of Norrath's minutes this clock runs ahead of the computer's.</summary>
    internal static double Ahead { get; set; }

    /// <summary>Minutes of Norrath since its beginning, with fractions.</summary>
    public static double Exact => Fixed ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 3000d + Ahead;
    public static long Minutes => (long)Math.Floor(Exact);
    public static int Hour => HourOf(Minutes);
    /// <summary>The time of day in hours, from 0 up to 24.</summary>
    public static float TimeOfDay => (float)(Exact % DayMinutes / 60);
    public static int HourOf(long minutes) => (int)(minutes / 60 % 24);

    /// <summary>The time as players read it, such as 8:45 PM.</summary>
    public static string Describe()
    {
        long now = Minutes;
        int hour = HourOf(now);
        return $"{(hour + 11) % 12 + 1}:{now % 60:00} {(hour < 12 ? "AM" : "PM")}";
    }

    /// <summary>Moves the clock forward to a time of day.</summary>
    public static void SkipTo(double hour)
    {
        double wait = (hour * 60 - Exact % DayMinutes + DayMinutes) % DayMinutes;
        if (Fixed is { } still) Fixed = still + (long)Math.Round(wait);
        else Ahead += wait;
    }
}

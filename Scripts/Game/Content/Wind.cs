namespace CampCheck.Game.Content;

/// <summary>
/// The wind of every zone, computed from the clock and the weather alone, so everybody on a server has the same one and nothing
/// is sent. Whatever moves in the wind asks here: trees, waves. docs/reference/wind.md
/// </summary>
internal static class Wind
{
    /// <summary>What blows on a dry day.</summary>
    internal const float Calm = .25f;

    /// <summary>After this many seconds <see cref="Clock"/> begins anew. Movements must fit into it a whole number of times.</summary>
    internal const double Round = 600;

    /// <summary>From 0, no wind at all, to 1, a storm.</summary>
    internal static float At(string zone) => ZoneMood.Of(zone).Indoors ? 0f : Of(Weather.At(zone));

    /// <summary>The wind at another time of the clock, for what follows it with a delay.</summary>
    internal static float At(string zone, double minutes) => ZoneMood.Of(zone).Indoors ? 0f : Of(Weather.At(zone, minutes));

    internal static float Of(WeatherNow weather)
    {
        float full = (weather.Kind, weather.Force) switch
        {
            (Falling.Rain, >= 3) => 1f, (Falling.Rain, 2) => .6f, (Falling.Rain, _) => .4f,
            (Falling.Snow, >= 3) => .8f, (Falling.Snow, 2) => .5f, (Falling.Snow, _) => .35f,
            _ => Calm,
        };
        return Calm + (full - Calm) * Math.Clamp(weather.Strength, 0f, 1f);
    }

    /// <summary>Where it blows to, one long, along the world's x and z. Each zone has its own direction, which never changes.</summary>
    internal static (float X, float Z) Way(string zone)
    {
        uint hash = 2166136261;
        foreach (char c in zone.ToLowerInvariant()) hash = (hash ^ c) * 16777619;
        float angle = hash % 360 * MathF.PI / 180f;
        return (MathF.Cos(angle), MathF.Sin(angle));
    }

    /// <summary>Real seconds for everything that the wind moves, the same on all computers of a server.</summary>
    internal static double Clock => (GameClock.Exact * 3 % Round + Round) % Round;
}

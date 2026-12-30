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
        // The force goes up without steps while a storm builds up.
        float Between(float light, float steady, float heavy) => weather.Force < 2f ? light + (steady - light) * Math.Max(0f, weather.Force - 1f) : steady + (heavy - steady) * Math.Min(1f, weather.Force - 2f);
        float full = weather.Kind switch
        {
            Falling.Rain => Between(.4f, .6f, 1f),
            Falling.Snow => Between(.35f, .5f, .8f) is var snow ? snow + (1f - snow) * weather.Rage : 0f,
            Falling.Dust => 1f,
            _ => Calm,
        };
        return Calm + (full - Calm) * Math.Clamp(weather.Strength, 0f, 1f);
    }

    /// <summary>Where it blows to, one long, along the world's x and z. Each zone has its own direction, which never changes.</summary>
    internal static (float X, float Z) Way(string zone)
    {
        uint hash = 2166136261;
        foreach (char c in Shared.JoinedZones.WholeOf(zone).ToLowerInvariant()) hash = (hash ^ c) * 16777619;
        float angle = hash % 360 * MathF.PI / 180f;
        return (MathF.Cos(angle), MathF.Sin(angle));
    }

    /// <summary>Real seconds for everything that the wind moves, the same on all computers of a server.</summary>
    internal static double Clock => (GameClock.Exact * 3 % Round + Round) % Round;
}

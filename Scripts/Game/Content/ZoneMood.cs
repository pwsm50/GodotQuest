using CampCheck.Shared;
using System.Text.Json;

namespace CampCheck.Game.Content;

/// <summary>
/// The character of a zone's light and air: whether it lies under the sky, its fog, a fixed time of day and how often it
/// rains or snows. ZoneSkies.json has EverQuest's own values, written by tools/build-skies.cjs. What Paul wants different is
/// in <see cref="Change"/>. docs/reference/sky-and-weather.md explains it.
/// </summary>
internal sealed record ZoneMood
{
    internal enum Place { Dungeon, Outdoors, OutdoorCity, DungeonCity, IndoorCity, OutdoorDungeon }

    /// <summary>One of the emulator's four throws for weather: how likely it is in percent, and for how many of Norrath's hours.</summary>
    internal readonly record struct Chance(int Percent, int Hours);

    public Place Kind { get; init; } = Place.Outdoors;
    public bool Indoors => Kind is Place.Dungeon or Place.DungeonCity or Place.IndoorCity;
    /// <summary>EverQuest's sky: 0 has nothing but fog, 1 clouds, 2 desert, 3 Plane of Sky, 4 long clouds, 5 Plane of Fear.</summary>
    public int Sky { get; init; } = 1;
    public (float R, float G, float B) Fog { get; init; } = (.78f, .78f, .86f);
    /// <summary>Where EverQuest's fog hides everything. The game shows more, but keeps the order of thin and thick air.</summary>
    public float FogMeters { get; init; } = 244f;
    /// <summary>The time of day it always is here, or null when day and night pass.</summary>
    public float? Hour { get; init; }
    /// <summary>How bright the zone is next to an open field at the same hour.</summary>
    public float Light { get; init; } = 1f;
    /// <summary>How much of a darker <see cref="Light"/> also counts at night, from 0 to 1. Most dark zones lose less then, to stay easy to play.</summary>
    public float DarkNight { get; init; } = .4f;
    /// <summary>How much of its light it loses at midday. Less toward morning and evening, and nothing at night. Its air stays as clear as elsewhere.</summary>
    public float NoonDim { get; init; }
    /// <summary>How much of the fog's own color still glows at night, from 0 to 1.</summary>
    public float Glow { get; init; }
    public Chance[] Rain { get; init; } = [];
    public Chance[] Snow { get; init; } = [];
    /// <summary>The great storm that comes over the zone now and then.</summary>
    public StormKind Storm { get; init; }
    /// <summary>Rain that is not water, or null.</summary>
    public (float R, float G, float B)? RainColor { get; init; }

    /// <summary>
    /// Thick dark air among the crowns of giant trees. It begins at one height over the ground and hides everything from the
    /// other one on, in meters. Below it the sun gives only this share of its light.
    /// </summary>
    internal readonly record struct Crowns(float From, float Closed, float Sun);
    /// <summary>The dark air at the treetops, or null where the sky can be seen.</summary>
    public Crowns? Canopy { get; init; }

    /// <summary>The hour its light and sky follow. The clock itself runs on everywhere.</summary>
    public float HourNow => Hour ?? GameClock.TimeOfDay;

    private sealed record Row(int Kind, int Sky, float[] Fog, float Far, float? Hour, int[]? Rain, int[]? RainHours, int[]? Snow, int[]? SnowHours);

    private static readonly Lazy<Dictionary<string, Row>> Data = new(() =>
    {
        using var stream = typeof(ZoneMood).Assembly.GetManifestResourceStream("ZoneSkies.json") ?? throw new InvalidOperationException("ZoneSkies.json is not embedded");
        return JsonSerializer.Deserialize<Dictionary<string, Row>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    });

    internal static IEnumerable<string> Zones => Data.Value.Keys;

    internal static ZoneMood Of(string zone)
    {
        zone = JoinedZones.Like(JoinedZones.PartOf(zone.ToLowerInvariant()));
        if (!Data.Value.TryGetValue(zone, out var row)) return new();
        static Chance[] Chances(int[]? percent, int[]? hours) => percent == null ? [] : percent.Zip(hours!, (p, h) => new Chance(p, h)).ToArray();
        var mood = new ZoneMood
        {
            Kind = (Place)row.Kind, Sky = row.Sky, Hour = row.Hour, FogMeters = Math.Max(30f, row.Far * .3048f),
            Rain = Chances(row.Rain, row.RainHours), Snow = Chances(row.Snow, row.SnowHours),
        };
        // Black under an open sky means that nobody chose a color.
        if (mood.Indoors || row.Fog.Sum() > 0) mood = mood with { Fog = (row.Fog[0] / 255f, row.Fog[1] / 255f, row.Fog[2] / 255f) };
        mood = Change(zone, mood);
        return mood with { Canopy = Roof(zone), Storm = mood.Indoors ? StormKind.None : Storms(zone, mood) };
    }

    // Paul, 2026-12-29: blizzards in snowy zones, dust storms in deserts and rainstorms with huge lightning everywhere else.
    private static StormKind Storms(string zone, ZoneMood mood) => zone switch
    {
        "nro" or "sro" or "oasis" or "scarlet" => StormKind.Dust,
        // Luclin's bare plains of dust and rock, where EverQuest has no weather.
        "mseru" or "letalis" or "maiden" => StormKind.Dust,
        // Highlands and mountains that get both. Most of them are green.
        "stonebrunt" or "tenebrous" or "umbral" or "timorous" or "postorms" => StormKind.Thunder,
        // Open land and sea that EverQuest gave no weather, though it lies under an ordinary sky.
        "oot" or "arena" or "dawnshroud" or "twilight" => StormKind.Thunder,
        // Most of the ways through it lie inside a mountain or a building.
        "highkeep" => StormKind.None,
        // Lightning would light up what has to stay dark.
        "citymist" => StormKind.None,
        _ when mood.Snow.Any(s => s.Percent > 0) => StormKind.Blizzard,
        _ when mood.Rain.Any(r => r.Percent > 0) => StormKind.Thunder,
        // The other planes, the airless Grey and the like stay as they are.
        _ => StormKind.None,
    };

    // Paul, 2026-12-29: heavy, dark fog at the tops of the giant trees, so that they seem to block out the sun almost completely.
    // Measured in the zones: the crowns of the first group are 95 to 135 meters up. Those of the second go from 20 to 70.
    // Paul, 2026-12-30: not in Greater and Lesser Faydark, where the fog was too much.
    private static Crowns? Roof(string zone) => zone switch
    {
        "tox" or "kithicor" or "feerrott" => new(34f, 74f, .25f),
        "nektulos" => new(24f, 54f, .25f),
        _ => null,
    };

    private const float Midnight = 0f;

    private static ZoneMood Change(string zone, ZoneMood mood) => zone switch
    {
        // Paul, 2026-12-27: Fear has a red sky and always feels like night, Greater Faydark is always darker, Unrest is always night.
        // It rains red in Fear. EverQuest lets it rain there for a minute at most, so the lengths are made up.
        "fearplane" => mood with { Hour = Midnight, Glow = .42f, RainColor = (.62f, .03f, .02f), Rain = [new(30, 3), new(30, 2), new(30, 4), new(30, 3)] },
        "unrest" => mood with { Hour = Midnight, Glow = .5f },
        // Paul, 2026-12-30: no fog for that in the two Faydarks, only a sky that is dimmed on a curve, a lot at midday and not at all at night. So they have
        // the open sky and the clear air of Butcherblock next to them.
        "gfaydark" or "lfaydark" => mood with { NoonDim = .5f, Sky = 1, FogMeters = 305f },
        // In the same spirit: the vampires' castle, and the other forests that EverQuest wraps in dark fog.
        "mistmoore" => mood with { Hour = Midnight, Glow = .4f },
        "nektulos" or "kithicor" => mood with { Light = .6f },
        // Bright yellow and green air under crowns that let no sun in would look wrong.
        "tox" or "feerrott" => mood with { Light = .6f },
        // Paul, 2026-12-29: very dark and gloomy. No day comes, and a thick, murky green mist hides the far end of every street.
        // Grayer than EverQuest's own green, which would paint all walls green in the dark. The lamps with their purple gems stand out.
        "citymist" => mood with { Hour = Midnight, Light = .22f, DarkNight = 1f, Glow = .9f, Fog = (.55f, .64f, .50f), FogMeters = 25f },
        // Paul, 2026-12-29: the skies here should be dark. The bright teal over the orb of the Avatar of Fear was the pool above it, seen from below,
        // which shines with the light of the day.
        "cazicthule" => mood with { Hour = Midnight, Light = .55f, DarkNight = .7f, Glow = .12f },
        _ => mood,
    };
}

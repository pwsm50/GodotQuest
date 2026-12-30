using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// How a zone looks at one hour in one weather. EverQuest's own table of hourly light is not available as text, so the
/// curve of the day is an estimate. Fog colors and distances are EverQuest's.
/// </summary>
internal readonly record struct SkyLook
{
    internal Color Top { get; private init; }
    internal Color Horizon { get; private init; }
    internal Color Ground { get; private init; }
    internal Color GroundHorizon { get; private init; }
    internal Color Fog { get; private init; }
    internal float FogDensity { get; private init; }
    /// <summary>The same without any weather, for those who are inside.</summary>
    internal float ClearDensity { get; private init; }
    /// <summary>How much of the fog lies over the sky.</summary>
    internal float FogSky { get; private init; }
    internal Color Ambient { get; private init; }
    internal float AmbientEnergy { get; private init; }
    /// <summary>The share of the ambient light that comes from the sky's own colors.</summary>
    internal float AmbientSky { get; private init; }
    /// <summary>The way the light of the sun or moon travels.</summary>
    internal Vector3 Shine { get; private init; }
    internal Color ShineColor { get; private init; }
    internal float ShineEnergy { get; private init; }
    internal Vector3 ToSun { get; private init; }
    internal Vector3 ToMoon { get; private init; }
    internal Color SunColor { get; private init; }
    internal float SunDisc { get; private init; }
    internal float MoonDisc { get; private init; }
    internal float Stars { get; private init; }
    internal Color CloudLit { get; private init; }
    internal Color CloudShade { get; private init; }
    internal float Cover { get; private init; }
    /// <summary>The brightness of the hour, for shaders that color themselves.</summary>
    internal Color Light { get; private init; }

    private const float Dawn = 6f, Dusk = 20f;

    private static float Between(float from, float to, float x) => Mathf.SmoothStep(from, to, x);
    private static float Gray(Color c) => c.R * .3f + c.G * .59f + c.B * .11f;
    private static Color Times(Color c, float f) => new(c.R * f, c.G * f, c.B * f);

    /// <summary>1 in full daylight, 0 at night.</summary>
    internal static float Day(float hour) => Between(Dawn - 1f, Dawn + 1.2f, hour) * (1f - Between(Dusk - 1.2f, Dusk + 1f, hour));

    /// <summary>1 at the middle of the day, 0 at night. Mornings are not brighter than noon, so it follows the light of the day.</summary>
    internal static float Dim(float hour) => Day(hour) * Mathf.Lerp(.7f, 1f, Mathf.Sin(Mathf.Clamp((hour - Dawn) / (Dusk - Dawn), 0f, 1f) * Mathf.Pi));

    private static Vector3 Arc(float part, float highest)
    {
        float up = Mathf.Sin(part * Mathf.Pi) * Mathf.DegToRad(highest), round = Mathf.Lerp(-1.75f, 1.75f, part);
        // East to west, a little to the south.
        return new Vector3(-Mathf.Sin(round) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(round) * Mathf.Cos(up) * .8f + .2f).Normalized();
    }

    internal static SkyLook Of(ZoneMood mood, float hour, WeatherNow weather)
    {
        var fog = new Color(mood.Fog.R, mood.Fog.G, mood.Fog.B);
        // Half of a field's 0.0009 for each doubling of EverQuest's distance, so a swamp stays thick and a plain stays clear.
        float density = Mathf.Clamp(.22f / mood.FogMeters, .0006f, .009f);
        if (mood.Indoors) return Inside(mood, fog, density);

        float day = Day(hour), wet = weather.Strength * weather.Force / 3f, gloom = weather.Strength * (.45f + .55f * weather.Force / 3f) * Mathf.Lerp(.45f, 1f, day); // a night has little light left to lose
        float glow = Mathf.Max(0f, 1f - Mathf.Abs(hour - Dawn - .3f) / 1.3f) + Mathf.Max(0f, 1f - Mathf.Abs(hour - Dusk + .3f) / 1.3f);
        glow *= 1f - .85f * gloom;
        bool open = mood.Sky != 0;

        // By day
        Color top = open ? new Color(.24f, .43f, .70f) : Times(fog, .62f), horizon = open ? new Color(.74f, .80f, .84f).Lerp(Times(fog, .95f), .4f) : Times(fog, .85f);
        if (mood.Sky == 2) top = new Color(.27f, .47f, .72f);
        if (mood.Sky == 4) top = new Color(.17f, .33f, .62f);
        if (mood.Sky == 5) (top, horizon) = (new Color(.42f, .05f, .03f), new Color(.85f, .22f, .08f));
        // Air as red as Lavastorm's colors the whole sky, and would glare at EverQuest's full strength.
        float strong = Between(.4f, 1f, Mathf.Max(fog.R, Mathf.Max(fog.G, fog.B)) - Mathf.Min(fog.R, Mathf.Min(fog.G, fog.B)));
        if (mood.Sky != 5) top = top.Lerp(new Color(.08f, .07f, .07f) + Times(fog, .20f), strong * .8f);
        Color haze = Times(fog, .85f - .35f * strong);
        // By night
        Color own = new(fog.R * mood.Glow, fog.G * mood.Glow, fog.B * mood.Glow);
        Color nightTop = new Color(.016f, .026f, .070f) + Times(own, .45f), nightHorizon = new Color(.055f, .078f, .145f) + own, nightHaze = new Color(.060f, .080f, .130f) + Times(own, .85f);
        top = nightTop.Lerp(top, day);
        horizon = nightHorizon.Lerp(horizon, day);
        haze = nightHaze.Lerp(haze, day);
        // At dawn and dusk
        if (open)
        {
            top = top.Lerp(new Color(.20f, .19f, .38f), glow * .45f);
            horizon = horizon.Lerp(new Color(.93f, .47f, .22f), glow * .75f);
        }
        haze = haze.Lerp(new Color(.62f, .40f, .32f), glow * (open ? .45f : .2f));

        Color Dull(Color c, float much) => c.Lerp(new Color(Gray(c), Gray(c), Gray(c) * 1.06f), much) is var g ? Times(g, 1f - .38f * gloom) : c;
        (top, horizon, haze) = (Dull(top.Lerp(horizon, .5f * gloom), .8f * gloom), Dull(horizon, .8f * gloom), Dull(haze, .7f * gloom));
        // A dark zone loses less of its light at night, when there is little left to lose.
        float light = Mathf.Lerp(Mathf.Lerp(1f, mood.Light, mood.DarkNight), mood.Light, day) * (1f - mood.NoonDim * Dim(hour));
        (top, horizon, haze) = (Times(top, light), Times(horizon, light), Times(haze, light));

        // A great storm hides most of the land, but not what is near: something at 60 meters keeps two thirds of its colors.
        float thick = density * (1f + 1.6f * wet + (weather.Kind == Falling.Snow ? 1.2f * wet : 0f)), clear = density, over = open ? Mathf.Lerp(.15f, .5f, gloom) : .6f;
        if (weather.Rage > 0f)
        {
            // At night about as bright as the ground, or snow and sand would look like soot before it.
            float storms = light * Mathf.Lerp(.47f, 1f, day);
            var cold = new Color(.80f, .93f, 1.18f).Lerp(Colors.White, day);
            var (color, most, sky) = weather.Kind switch
            {
                Falling.Dust => (Times(new Color(.66f, .50f, .34f), storms), .0068f, .97f),
                Falling.Snow => (Times(new Color(.76f * cold.R, .81f * cold.G, .86f * cold.B), storms), .0070f, .97f),
                _ => (haze, .0050f, .60f),
            };
            (haze, horizon, top) = (haze.Lerp(color, weather.Rage), horizon.Lerp(color, weather.Rage), top.Lerp(Times(color, .9f), weather.Rage));
            (thick, over) = (Mathf.Lerp(thick, Mathf.Max(thick, most), weather.Rage), Mathf.Lerp(over, Mathf.Max(over, sky), weather.Rage));
        }

        // Under closed crowns the light comes from the sides, not from above.
        if (mood.Canopy != null) top = Times(top, .4f);

        bool sunUp = hour is >= Dawn and < Dusk;
        Vector3 toSun = sunUp ? Arc((hour - Dawn) / (Dusk - Dawn), 62f) : new Vector3(0f, -1f, 0f);
        Vector3 toMoon = sunUp ? new Vector3(0f, -1f, 0f) : Arc(((hour + 24f - Dusk) % 24f) / (24f - Dusk + Dawn), 55f);
        float sun = 1.35f * Between(Dawn, Dawn + 1.6f, hour) * (1f - Between(Dusk - 1.6f, Dusk, hour)) * (1f - .8f * gloom);
        float moon = sunUp ? 0f : .42f * Between(0f, 1f, (hour + 24f - Dusk) % 24f) * Between(0f, 1f, (Dawn + 24f - hour) % 24f) * (1f - .6f * gloom);
        // Fog lets less of a direct light through.
        float direct = (open ? 1f : .8f) * (mood.Canopy?.Sun ?? 1f);
        var sunColor = new Color(1f, .95f, .84f).Lerp(new Color(1f, .55f, .28f), Mathf.Min(1f, glow));

        var ambientNight = new Color(.40f, .46f, .63f).Lerp(Gray(own) > 0f ? Times(own, 1f / Mathf.Max(own.R, Mathf.Max(own.G, own.B))) : Colors.White, mood.Glow * .9f);
        float level = Mathf.Lerp(.16f, 1f, day) * (1f - .35f * gloom) * light;
        return new SkyLook
        {
            Top = top, Horizon = horizon,
            Ground = Times(new Color(.18f, .20f, .19f), level), GroundHorizon = horizon,
            Fog = haze, FogDensity = thick, ClearDensity = clear, FogSky = over,
            Ambient = ambientNight.Lerp(Colors.White, day), AmbientEnergy = Mathf.Lerp(.94f, .95f, day) * Mathf.Lerp(1f, light, Mathf.Lerp(.8f, 1f, Mathf.InverseLerp(.4f, 1f, mood.DarkNight))) * (1f - .25f * weather.Rage * (1f - day)), AmbientSky = Mathf.Lerp(.35f, .85f, day),
            Shine = sunUp ? -toSun : -toMoon, ShineColor = sunUp ? sunColor : new Color(.62f, .72f, 1f).Lerp(ambientNight, mood.Glow),
            ShineEnergy = (sunUp ? sun : moon) * light * direct * (1f - .7f * weather.Rage),
            ToSun = toSun, ToMoon = toMoon, SunColor = sunColor,
            SunDisc = open ? Between(Dawn, Dawn + .6f, hour) * (1f - Between(Dusk - .6f, Dusk, hour)) * (1f - gloom) : 0f,
            MoonDisc = open && mood.Sky != 5 ? (1f - day) * (1f - gloom) * (1f - weather.Rage) : 0f, Stars = open && mood.Sky != 5 ? Mathf.Pow(1f - day, 3f) * (1f - gloom) * (1f - weather.Rage) : 0f,
            // The sky of a blizzard or a dust storm is one color. Over a thunderstorm the clouds are dark and still to be seen.
            CloudLit = Clouds(1f).Lerp(haze, weather.Rage * (weather.Kind == Falling.Rain ? .35f : 1f)), CloudShade = Clouds(.62f).Lerp(haze, weather.Rage * (weather.Kind == Falling.Rain ? .15f : 1f)),
            Cover = Mathf.Lerp(mood.Sky switch { 0 => 0f, 2 => .22f, 3 => .5f, 4 => .55f, 5 => .8f, _ => .42f }, 1f, open ? gloom : 0f),
            Light = new Color(Mathf.Lerp(.20f, 1f, day), Mathf.Lerp(.24f, 1f, day), Mathf.Lerp(.34f, 1f, day)) is var l ? Times(l, (1f - .35f * gloom) * light) : default,
        };

        Color Clouds(float bright)
        {
            var c = mood.Sky == 5 ? new Color(.80f, .20f, .07f) : new Color(.93f, .94f, .96f).Lerp(new Color(1f, .62f, .42f), Mathf.Min(1f, glow) * .8f);
            if (mood.Sky != 5) c = c.Lerp(new Color(.30f, .24f, .23f) + Times(fog, .32f), strong * .8f);
            if (mood.Sky != 5) c = new Color(.72f, .80f, 1f).Lerp(c, day);
            c = Times(c, bright * Mathf.Lerp(mood.Sky == 5 ? .5f : .13f, 1f, day));
            return Times(Dull(c, gloom), light * (1f - .3f * gloom));
        }
    }

    /// <summary>On the way to another look, for the border between two old zones.</summary>
    internal SkyLook Toward(SkyLook other, float part)
    {
        Color C(Color a, Color b) => a.Lerp(b, part);
        float F(float a, float b) => Mathf.Lerp(a, b, part);
        Vector3 V(Vector3 a, Vector3 b) => a.IsEqualApprox(b) ? a : a.Lerp(b, part) is var way && way.LengthSquared() > .001f ? way.Normalized() : part < .5f ? a : b;
        return new SkyLook
        {
            Top = C(Top, other.Top), Horizon = C(Horizon, other.Horizon), Ground = C(Ground, other.Ground), GroundHorizon = C(GroundHorizon, other.GroundHorizon),
            Fog = C(Fog, other.Fog), FogDensity = F(FogDensity, other.FogDensity), ClearDensity = F(ClearDensity, other.ClearDensity), FogSky = F(FogSky, other.FogSky),
            Ambient = C(Ambient, other.Ambient), AmbientEnergy = F(AmbientEnergy, other.AmbientEnergy), AmbientSky = F(AmbientSky, other.AmbientSky),
            Shine = V(Shine, other.Shine), ShineColor = C(ShineColor, other.ShineColor), ShineEnergy = F(ShineEnergy, other.ShineEnergy),
            ToSun = V(ToSun, other.ToSun), ToMoon = V(ToMoon, other.ToMoon), SunColor = C(SunColor, other.SunColor),
            SunDisc = F(SunDisc, other.SunDisc), MoonDisc = F(MoonDisc, other.MoonDisc), Stars = F(Stars, other.Stars),
            CloudLit = C(CloudLit, other.CloudLit), CloudShade = C(CloudShade, other.CloudShade), Cover = F(Cover, other.Cover), Light = C(Light, other.Light),
        };
    }

    /// <summary>
    /// The same in thick fog. It lies over the sky as well, or whatever it hides would stand before the sky as a shadow.
    /// </summary>
    /// <param name="much">From 0 to 1, for the way into it.</param>
    internal SkyLook In(float density, float much)
    {
        float veil = 1f - .75f * much;
        // Grayer than the haze of a clear day, which would dazzle from all sides. The clouds are behind it.
        var fog = Fog.Lerp(new Color(Fog.R * .74f, Fog.G * .78f, Fog.B * .82f), much);
        return this with
        {
            Fog = fog, CloudLit = CloudLit.Lerp(fog, much), CloudShade = CloudShade.Lerp(fog, much),
            FogDensity = Mathf.Lerp(FogDensity, Mathf.Max(FogDensity, density), much), ClearDensity = Mathf.Lerp(ClearDensity, Mathf.Max(ClearDensity, density), much), FogSky = Mathf.Lerp(FogSky, 1f, much),
            // The sun is only a brighter spot behind it, and no stars.
            ShineEnergy = ShineEnergy * (1f - .5f * much), SunDisc = SunDisc * veil, MoonDisc = MoonDisc * veil, Stars = Stars * (1f - much),
        };
    }

    /// <summary>
    /// The same for eyes that see in the dark. EverQuest gives infravision a slightly red tint and ultravision, which is far
    /// better, a slightly purple one. The darker it is, the more they help. In full daylight nothing changes.
    /// </summary>
    internal SkyLook For(NightSight eyes)
    {
        float dark = Mathf.Clamp(1f - Gray(Light) * 1.15f, 0f, 1f);
        if (eyes == NightSight.None || dark <= 0f) return this;
        bool ultra = eyes == NightSight.Ultravision;
        var tint = ultra ? new Color(.86f, .78f, 1f) : new Color(1f, .77f, .69f);
        float lift = dark * (ultra ? 1.3f : .55f), hue = dark * (ultra ? .8f : .6f);
        Color Seen(Color c, float much) => Times(c.Lerp(Times(tint, Mathf.Max(c.R, Mathf.Max(c.G, c.B))), hue), 1f + lift * much);
        return this with
        {
            Ambient = Ambient.Lerp(tint, hue), AmbientEnergy = AmbientEnergy * (1f + lift), AmbientSky = AmbientSky * (1f - .8f * hue),
            // The air brightens less than what stands in it, or far things would drown in it.
            Fog = Seen(Fog, .45f), Light = Seen(Light, 1f),
        };
    }

    /// <summary>No sky, no sun, no hours. Cities are lit, and a dungeon takes on the color of its air.</summary>
    private static SkyLook Inside(ZoneMood mood, Color fog, float density)
    {
        float most = Mathf.Max(.01f, Mathf.Max(fog.R, Mathf.Max(fog.G, fog.B)));
        bool city = mood.Kind != ZoneMood.Place.Dungeon;
        var tint = Colors.White.Lerp(Times(fog, 1f / most), Gray(fog) < .01f ? 0f : city ? .22f : .35f);
        var air = Times(fog, Mathf.Min(1f, .22f / most));
        float level = (city ? .70f : .42f) * mood.Light;
        return new SkyLook
        {
            Top = air, Horizon = air, Ground = air, GroundHorizon = air, Fog = air, FogDensity = density, ClearDensity = density, FogSky = 1f,
            Ambient = tint, AmbientEnergy = level, ShineColor = tint.Lerp(Colors.White, .5f), ShineEnergy = level * .55f, Shine = new Vector3(-.35f, -.85f, -.4f).Normalized(),
            ToSun = Vector3.Down, ToMoon = Vector3.Down, Light = Times(tint, level),
        };
    }
}

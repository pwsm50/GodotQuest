using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Clock, weather and zone moods. CAMP_CHECK_SKY_ONLY=1 checks the rules, and zone codes add pictures of each zone at
/// several hours. CAMP_CHECK_SKY_HOURS=13,0 picks the hours.
/// </summary>
internal static class SkyChecks
{
    private static bool _ok;
    private static void Check(bool good, string text) { GD.Print($"SKY {(good ? "ok  " : "FAIL")} {text}"); _ok &= good; }

    internal static bool RunRules()
    {
        _ok = true;
        var fixedBefore = GameClock.Fixed;
        GameClock.Fixed = 5 * 1440 + 20 * 60 + 45;
        Check(GameClock.Describe() == "8:45 PM" && GameClock.Hour == 20, "the clock reads 8:45 PM");
        GameClock.SkipTo(0.5);
        Check(GameClock.Describe() == "12:30 AM" && GameClock.Minutes == 6 * 1440 + 30, "it only skips forward");
        GameClock.Fixed = fixedBefore;
        Check(GameplaySession.ParseHour("9 pm") == 21 && GameplaySession.ParseHour("12am") == 0 && GameplaySession.ParseHour("6:30") == 6.5 && GameplaySession.ParseHour("25") == null, "hours are read");

        var missing = ZoneExits.Zones.Except(ZoneMood.Zones).ToArray();
        Check(missing.Length == 0, $"every zone has a sky {string.Join(' ', missing)}");
        Check(ZoneMood.Of("unrest").Hour == 0 && ZoneMood.Of("fearplane") is { Hour: 0, Sky: 5 } && ZoneMood.Of("gfaydark").Light < 1, "Unrest and Fear are always night, Greater Faydark is darker");
        Check(ZoneMood.Of("gukbottom").Indoors && !ZoneMood.Of("qeynos").Indoors, "dungeons lie under no sky, cities do");

        // Two weeks of weather, once computed and once again as another computer would.
        foreach (string zone in new[] { "qeynos", "everfrost", "halas", "nro", "gukbottom", "oot", "unrest" })
        {
            var spells = Enumerable.Range(1000, 40).SelectMany(c => Weather.Of(zone, c)).ToArray();
            double rain = Share(Falling.Rain), snow = Share(Falling.Snow);
            GD.Print($"SKY {zone}: rain {rain:P0}, snow {snow:P0} of the time, {spells.Length} spells in 40 weeks");
            var mood = ZoneMood.Of(zone);
            Check((mood.Rain.Length > 0 && !mood.Indoors) == rain > 0 && mood.Snow.Length > 0 == snow > 0, $"{zone} gets what its data says");
            Check(spells.Zip(spells.Skip(1)).All(p => p.First.To <= p.Second.From) && spells.All(s => s.To > s.From), $"{zone}: one spell after the other");
            double Share(Falling kind) => spells.Where(s => s.Kind == kind).Sum(s => s.To - s.From) / (40 * 7 * 1440);
        }
        var one = Weather.Of("qeynos", 1000).First();
        Check(Weather.At("qeynos", one.From).Strength == 0 && Weather.At("qeynos", (one.From + one.To) / 2).Strength == 1, "rain fades in");

        // No jump anywhere in a day: the light must not change by more than an eye notices in a few seconds.
        foreach (string zone in new[] { "qeytoqrg", "gfaydark", "fearplane", "nro" })
        {
            var mood = ZoneMood.Of(zone);
            float worst = 0, dark = 9, bright = 0;
            SkyLook? last = null;
            for (float hour = 0; hour < 24; hour += 1 / 60f)
            {
                var look = SkyLook.Of(mood, mood.Hour ?? hour, default);
                if (last is { } l) worst = Mathf.Max(worst, Mathf.Max(Mathf.Abs(l.ShineEnergy - look.ShineEnergy), Mathf.Max(Mathf.Abs(l.Top.B - look.Top.B), Mathf.Abs(l.Horizon.R - look.Horizon.R))));
                (dark, bright, last) = (Mathf.Min(dark, look.Horizon.B), Mathf.Max(bright, look.Horizon.B), look);
            }
            Check(worst < .03f, $"{zone}: the light changes by at most {worst:F3} in three seconds, horizon {dark:F2} to {bright:F2}");
        }
        // A floor of 20 by 20 meters with a roof over one corner.
        static Vector3[] Slab(float y, float side) => [new(0, y, 0), new(side, y, 0), new(0, y, side), new(side, y, 0), new(side, y, side), new(0, y, side)];
        var roof = RoofMap.Of([.. Slab(0, 20), .. Slab(5, 8)])!;
        Check(roof.At(4, 4) == 5 && roof.At(7.6f, 7.6f) == 5 && roof.At(12, 12) == 0 && roof.At(-3, 4) < -1e6f, "rain knows where the roofs are");
        return _ok;
    }

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        _ok = true;
        string zone = world.ZoneCode;
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        game.Character.DebugUnkillable = true;
        world.Player!.InputEnabled = false;
        foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        var mood = world.Sky.Mood;
        GD.Print($"SKY {zone}: {mood}");
        string wanted = OS.GetEnvironment("CAMP_CHECK_SKY_HOURS");
        double[] hours = wanted != "" ? wanted.Split(',').Select(h => double.Parse(h, System.Globalization.CultureInfo.InvariantCulture)).ToArray() : mood.Indoors || mood.Hour != null ? [13] : [13, 19.6, 0];
        Weather.Force(zone, Falling.Dry, 1);
        foreach (double hour in hours)
        {
            GameClock.SkipTo(hour);
            await Wait(1);
            await capture($"sky-{zone}-{hour:0.#}");
        }
        int relit = world.Sky.Relit;
        await Wait(3);
        Check(world.Sky.Relit - relit <= 1, $"{zone}: relit {world.Sky.Relit - relit} times in 3 s of standing still");
        if (!mood.Indoors)
        {
            GameClock.SkipTo(13);
            foreach (var kind in new[] { mood.Snow.Length > 0 ? Falling.Snow : Falling.Rain })
            {
                Weather.Force(zone, kind, 3);
                GameClock.SkipTo(13.2);
                await Wait(1.5);
                Check(world.Sky.Falls is { Strength: 1f } f && f.Kind == kind, $"{zone}: {kind} falls");
                await capture($"sky-{zone}-{kind.ToString().ToLowerInvariant()}");
            }
        }
        Weather.Release(zone);
        return _ok;
    }
}

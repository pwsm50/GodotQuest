using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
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

        var missing = ZoneExits.Zones.Where(z => !ZoneMood.Zones.Contains(Shared.JoinedZones.Like(z))).ToArray();
        Check(missing.Length == 0, $"every zone has a sky {string.Join(' ', missing)}");
        Check(ZoneMood.Of("unrest").Hour == 0 && ZoneMood.Of("fearplane") is { Hour: 0, Sky: 5 } && ZoneMood.Of("gfaydark").NoonDim > 0, "Unrest and Fear are always night, Greater Faydark is darker");
        var mist = ZoneMood.Of("citymist");
        // By day too. Eyes that see in the dark help, but do not make a day of it.
        float Glare(string zone, float hour, NightSight eyes) => SkyLook.Of(ZoneMood.Of(zone), ZoneMood.Of(zone).Hour ?? hour, default).For(eyes) is var l ? (l.Ambient.R * .3f + l.Ambient.G * .59f + l.Ambient.B * .11f) * l.AmbientEnergy : 0;
        Check(mist is { Hour: 0, Storm: StormKind.None } && Glare("citymist", 13, NightSight.None) is > .1f and var gloom && gloom < .5f * Glare("qeynos", 0, NightSight.None),
            $"the City of Mist is always less than half as bright as another city's night, {Glare("citymist", 13, NightSight.None):F2} and {Glare("qeynos", 0, NightSight.None):F2}, but not black");
        Check(Glare("citymist", 13, NightSight.Ultravision) > 1.5f * Glare("citymist", 13, NightSight.None) && Glare("citymist", 13, NightSight.Ultravision) < Glare("qeynos", 0, NightSight.None), "ultravision helps in the City of Mist");
        Check(ZoneMood.Of("cazicthule").Hour == 0, "the sky over the Temple of Cazic-Thule is always dark");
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

        // Puddles: fuller while it rains, drier afterward, and never a jump, not even at the turn of a week.
        foreach (string zone in new[] { "qeynos", "fearplane", "unrest" })
        {
            float most = 0, jump = 0, last = Weather.Wet(zone, 1000 * 7 * 1440.0);
            for (double at = 1000 * 7 * 1440.0; at < 1003 * 7 * 1440.0; at += 1)
            {
                float wet = Weather.Wet(zone, at);
                (most, jump, last) = (Mathf.Max(most, wet), Mathf.Max(jump, Mathf.Abs(wet - last)), wet);
            }
            Check(most is > .5f and <= 1f && jump < .03f, $"{zone}: puddles fill to {most:P0}, by at most {jump:P1} in three seconds");
        }
        var bout = Weather.Of("qeynos", 1000).MaxBy(s => s.To - s.From);
        Check(Weather.Wet("qeynos", bout.To + 40) is > 0 and var damp && damp < Weather.Wet("qeynos", bout.To), "the ground stays wet for a while after the rain");
        Weather.Force("qeynos", Falling.Snow, 3);
        Weather.End("freporte", GameClock.Exact);
        Weather.Forget();
        Check(!Weather.IsForced("qeynos") && Weather.At("qeynos").Kind != Falling.Snow, "another world does not keep a weather set by hand");
        Check(Weather.Of("everfrost", 1000).All(s => Weather.Wet("everfrost", s.To) == 0) || ZoneMood.Of("everfrost").Rain.Length > 0, "snow makes no puddles");
        double red = Enumerable.Range(1000, 40).SelectMany(c => Weather.Of("fearplane", c)).Sum(s => s.To - s.From) / (40 * 7 * 1440);
        Check(ZoneMood.Of("fearplane").RainColor is { R: > .4f, G: < .1f } && red is > .05 and < .4, $"it rains red in Fear, {red:P0} of the time");

        // The dark air over giant forests follows the ground, not the trees and platforms on it.
        var slope = LowGround.Of([.. Slab(0, 400), .. Slab(60, 90), .. Slab(-9990, 400)])!;
        Check(slope.Lowest == 0 && slope.At(40, 40) == 0 && slope.At(390, 390) == 0, "a platform and a floor far below are not taken for the ground");
        var hill = LowGround.Of([new(0, 0, 0), new(400, 80, 0), new(0, 0, 400), new(400, 80, 0), new(400, 80, 400), new(0, 0, 400)])!;
        Check(Mathf.Abs(hill.At(200, 200) - 40) < 8 && hill.At(380, 200) > 60, $"it climbs with a hill, {hill.At(200, 200):F0} m halfway up");
        foreach (string zone in new[] { "tox", "kithicor", "feerrott", "nektulos" })
        {
            var mood = ZoneMood.Of(zone);
            Check(mood.Canopy is { Sun: < .5f } crowns && crowns.Closed > crowns.From && SkyLook.Of(mood, 13, default).ShineEnergy < .5f * SkyLook.Of(mood with { Canopy = null }, 13, default).ShineEnergy, $"{zone}: its crowns keep out the sun");
        }
        Check(ZoneMood.Of("qeytoqrg").Canopy == null, "open land has none");
        // The two Faydarks are dimmed on a curve instead, and never fogged.
        foreach (string zone in new[] { "gfaydark", "lfaydark" })
        {
            var mood = ZoneMood.Of(zone);
            float Left(float hour) => SkyLook.Of(mood, hour, default).Light.G / SkyLook.Of(mood with { NoonDim = 0f }, hour, default).Light.G;
            Check(mood.Canopy == null && SkyLook.Of(mood, 13, default).FogDensity <= SkyLook.Of(ZoneMood.Of("steamfont"), 13, default).FogDensity && Left(13) < .55f && Left(0) == 1f && Left(7) > Left(10) && Left(19) > Left(16),
                $"{zone}: no thick fog, light left at 0, 6, 7, 10, 13, 16, 19 and 22 o'clock: {string.Join(" ", new[] { 0f, 6, 7, 10, 13, 16, 19, 22 }.Select(h => Left(h).ToString("P0")))}");
            float last = 0f;
            for (float hour = 5f; hour <= 13f; hour += .1f) { float now = SkyLook.Of(mood, hour, default).Light.G; if (now < last - .012f) Check(false, $"{zone}: it gets darker in the morning, at {hour:0.0}"); last = now; }
        }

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
        var roof = RoofMap.Of([.. Slab(0, 20), .. Slab(5, 8)])!;
        Check(roof.At(4, 4) == 5 && roof.At(7.6f, 7.6f) == 5 && roof.At(12, 12) == 0 && roof.At(-3, 4) < -1e6f, "rain knows where the roofs are");
        // The same under an invisible ceiling. The map shows the floor and the roof only.
        var seen = new CampCheck.Shared.MapFileData { Width = 40, Height = 40, MinX = 0, MinZ = 0, MaxX = 20, MaxZ = 20, Heights = Enumerable.Range(0, 1600).Select(i => i % 40 < 16 && i / 40 < 16 ? 5f : 0f).ToArray() };
        var ceiling = RoofMap.Of([.. Slab(0, 20), .. Slab(5, 8), .. Slab(140, 20)], seen)!;
        Check(ceiling.At(4, 4) == 5 && ceiling.At(12, 12) == 0, "an invisible ceiling keeps no rain off");
        return StormChecks.Rules() && _ok;
    }

    private static Vector3[] Slab(float y, float side) => [new(0, y, 0), new(side, y, 0), new(0, y, side), new(side, y, 0), new(side, y, side), new(0, y, side)];

    /// <summary>The treetops of a giant forest from below, with and without the dark air. CAMP_CHECK_SKY_CANOPY=1, or a place as x:z, or x:z:y to look for the floor from that height down, not from 25.</summary>
    private static async Task<bool> Canopy(GameplaySession game, WorldSession world, Camera3D camera, double[] hours, Func<double, Task> wait, Func<string, Task> capture)
    {
        string zone = world.ZoneCode, place = OS.GetEnvironment("CAMP_CHECK_SKY_CANOPY");
        for (int i = 0; i < 40 && !world.Sky.CanopyForTest; i++) await wait(.25);
        Check(world.Sky.CanopyForTest == (world.Sky.Mood.Canopy != null), $"{zone}: dark air over the forest {world.Sky.CanopyForTest}");
        var at = world.PlayerSpawn;
        if (place.Split(':') is [var px, var pz, .. var height])
        {
            at = new Vector3(float.Parse(px, System.Globalization.CultureInfo.InvariantCulture), height.Length > 0 ? float.Parse(height[0]) - 25 : 0, float.Parse(pz, System.Globalization.CultureInfo.InvariantCulture));
            if (game.GetViewport().World3D.DirectSpaceState.IntersectRay(PhysicsRayQueryParameters3D.Create(at + Vector3.Up * 25, at + Vector3.Down * 300, 1)) is { Count: > 0 } hit) at = (Vector3)hit["position"];
        }
        world.Player!.TeleportTo(at + Vector3.Up * .1f);
        var sheet = world.Sky.GetNodeOrNull<MeshInstance3D>("Canopy");
        foreach (double hour in hours)
        {
            GameClock.SkipTo(hour);
            await wait(.8);
            foreach (var (name, pitch, turn, high) in new[] { ("ahead", 6f, 30f, 2.2f), ("up", 38f, 30f, 1.2f), ("steep", 70f, 150f, 1.2f) })
            {
                camera.Basis = Basis.FromEuler(new Vector3(Mathf.DegToRad(pitch), Mathf.DegToRad(turn), 0));
                camera.GlobalPosition = at + Vector3.Up * high + camera.Basis.Z with { Y = 0 } * 4f;
                foreach (bool dark in name == "up" ? new[] { false, true } : [true])
                {
                    if (sheet != null) sheet.Layers = dark ? 1u : 0u;
                    await wait(.2);
                    await capture($"canopy-{zone}-{hour:0.#}-{name}{(dark ? "" : "-without")}");
                }
                if (name != "up" || sheet == null) continue;
                // Hot air bends a copy of the screen that the sheet is not in. The dark air must not have a hole there.
                var hot = new MeshInstance3D { Mesh = FireVolumes.UnitBox(FireVolumes.HotAir()), Scale = new Vector3(4, 14, 4) };
                game.AddChild(hot);
                hot.GlobalPosition = camera.GlobalPosition - camera.Basis.Z * 9 + Vector3.Down * 7;
                double Middle()
                {
                    using var shot = game.GetViewport().GetTexture().GetImage();
                    double sum = 0;
                    int n = 0;
                    for (int y = shot.GetHeight() * 4 / 10; y < shot.GetHeight() * 6 / 10; y += 2)
                        for (int x = shot.GetWidth() * 46 / 100; x < shot.GetWidth() * 54 / 100; x += 2, n++) sum += shot.GetPixel(x, y).Luminance * 255;
                    return sum / n;
                }
                await wait(.4);
                double bent = Middle();
                await capture($"canopy-{zone}-{hour:0.#}-{name}-hot");
                hot.QueueFree();
                await wait(.4);
                double plain = Middle();
                Check(Math.Abs(bent - plain) < 2.5, $"{zone} at {hour:0.#}: hot air leaves the dark air whole, brightness {bent:F1} and {plain:F1} without it");
            }
        }
        return _ok;
    }

    /// <summary>
    /// How a zone looks as a whole: CAMP_CHECK_SKY_PLACES=6 goes to the arrival and to five creatures far apart and
    /// looks along the longest free view. The last one also with eyes that see in the dark and with a light. Creatures walk about, so for a second
    /// run with the same places give the list that the first one printed, as x:y:z,x:y:z. Two more numbers in a place are the way to
    /// look, in degrees to the left and up.
    /// </summary>
    private static async Task Places(GameplaySession game, WorldSession world, Camera3D camera, string wanted, double[] hours, Func<double, Task> wait, Func<string, Task> capture)
    {
        var places = new List<Vector3> { world.PlayerSpawn };
        float[][] views = [];
        if (int.TryParse(wanted, out int count))
        {
            var stands = game.Combat.Mobs.Select(m => new Vector3(m.X, m.Y, m.Z)).ToArray();
            while (places.Count < count && stands.Length > 0) places.Add(stands.MaxBy(s => places.Min(p => p.DistanceTo(s))));
        }
        else places = wanted.Split(',').Select(p => p.Split(':').Select(n => float.Parse(n, System.Globalization.CultureInfo.InvariantCulture)).ToArray()).ToArray() is var list ? (views = list).Select(n => new Vector3(n[0], n[1], n[2])).ToList() : places;
        GD.Print(FormattableString.Invariant($"SKY {world.ZoneCode}: places {string.Join(',', places.Select(p => FormattableString.Invariant($"{p.X:F1}:{p.Y:F1}:{p.Z:F1}")))}"));
        var space = game.GetViewport().World3D.DirectSpaceState;
        world.Sky.EyesForTest = NightSight.None;
        foreach (double hour in hours)
        {
            GameClock.SkipTo(hour);
            string name = FormattableString.Invariant($"place-{world.ZoneCode}-{hour:0.#}-");
            for (int i = 0; i < places.Count; i++)
            {
                var eye = places[i] + Vector3.Up * 2.2f;
                float Free(Vector3 way) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(eye, eye + way * 150f, 1)) is { Count: > 0 } hit ? ((Vector3)hit["position"]).DistanceTo(eye) : 150f;
                var best = Enumerable.Range(0, 24).Select(k => Vector3.Forward.Rotated(Vector3.Up, k * Mathf.Pi / 12)).MaxBy(Free);
                world.Player!.TeleportTo(places[i] + Vector3.Up * .1f);
                camera.GlobalPosition = eye + best * 1.2f;
                camera.Basis = Basis.LookingAt(best, Vector3.Up);
                if (views.ElementAtOrDefault(i) is { Length: 5 } own) (camera.GlobalPosition, camera.Basis) = (eye, Basis.FromEuler(new Vector3(Mathf.DegToRad(own[4]), Mathf.DegToRad(own[3]), 0)));
                await wait(.8);
                await capture($"{name}{i}");
                if (i < places.Count - 1) continue;
                foreach (var eyes in new[] { NightSight.Infravision, NightSight.Ultravision })
                {
                    world.Sky.EyesForTest = eyes;
                    await wait(.6);
                    await capture($"{name}{i}-{eyes}");
                }
                world.Sky.EyesForTest = NightSight.None;
                var slots = game.Character.Inventory.Root.Slots;
                var first = slots[0];
                slots[0] = new() { Id = ItemDatabase.All.First(item => item.EqNumber == 10400).Id };
                await wait(.6);
                await capture($"{name}{i}-lightstone");
                slots[0] = first;
            }
        }
    }

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        if (OS.GetEnvironment("CAMP_CHECK_SKY_STORM") != "") return await StormChecks.Run(game, world, capture);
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
        bool timing = OS.GetEnvironment("CAMP_CHECK_SKY_TIMING") == "1";
        string wanted = OS.GetEnvironment("CAMP_CHECK_SKY_HOURS");
        double[] hours = wanted != "" ? wanted.Split(',').Select(h => double.Parse(h, System.Globalization.CultureInfo.InvariantCulture)).ToArray() : mood.Indoors || mood.Hour != null ? [13] : [13, 19.6, 0];
        var camera = new Camera3D { Fov = 68, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();

        if (OS.GetEnvironment("CAMP_CHECK_SKY_CANOPY") != "")
        {
            Weather.Force(zone, Falling.Dry, 1);
            bool good = await Canopy(game, world, camera, hours, Wait, capture);
            Weather.Release(zone);
            camera.QueueFree();
            return good;
        }

        if (OS.GetEnvironment("CAMP_CHECK_SKY_PLACES") is { Length: > 0 } spots)
        {
            Weather.Force(zone, OS.GetEnvironment("CAMP_CHECK_SKY_RAIN") == "1" ? Falling.Rain : Falling.Dry, 2);
            await Places(game, world, camera, spots, hours, Wait, capture);
            Weather.Release(zone);
            camera.QueueFree();
            return _ok;
        }

        // Rain first, because it needs the map of roofs that the places are chosen by.
        var falls = mood.Snow.Length > 0 ? Falling.Snow : Falling.Rain;
        GameClock.SkipTo(12.5);
        await Wait(1);
        // The first rain makes the map of roofs, the drops and the skin of the ground. None of it may hold the game up.
        async Task<double> Longest(double seconds, Func<bool> done)
        {
            var paused = GC.GetTotalPauseDuration();
            var (watch, last, worst) = (System.Diagnostics.Stopwatch.StartNew(), 0.0, 0.0);
            while (watch.Elapsed.TotalSeconds < seconds && !done())
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                double now = watch.Elapsed.TotalMilliseconds;
                if (now - last > 200) GD.Print($"SKY {zone}: a frame of {now - last:F0} ms, {now:F0} ms on, roofs {world.Sky.Cover != null}, ground {world.Sky.GetNodeOrNull<WetGround>("WetGround")?.Built}, collecting garbage took {(GC.GetTotalPauseDuration() - paused).TotalMilliseconds:F0} ms");
                (worst, last) = (Math.Max(worst, now - last), now);
            }
            return worst;
        }
        double calm = await Longest(2, () => false);
        Weather.Force(zone, mood.Indoors ? Falling.Dry : falls, 3);
        GameClock.SkipTo(13);
        var skin = world.Sky.GetNodeOrNull<WetGround>("WetGround");
        if (!mood.Indoors)
        {
            double busy = await Longest(12, () => world.Sky.Cover != null && (falls == Falling.Snow || skin is not { Built: false }));
            GD.Print($"SKY {zone}: longest frame {calm:F0} ms while dry, {Math.Max(busy, await Longest(1, () => false)):F0} ms as the first rain falls");
        }
        var cover = world.Sky.Cover;
        Check(mood.Indoors || cover != null, $"{zone}: the roofs are known");
        float Over(Vector3 at) => cover?.At(at.X, at.Z) ?? 1e6f;
        var stands = game.Combat.Mobs.Select(m => new Vector3(m.X, m.Y, m.Z)).Append(world.PlayerSpawn).ToArray();
        var free = stands.Where(p => Over(p) < p.Y + 1.5f).ToArray();
        GD.Print($"SKY {zone}: {free.Length} of {stands.Length} creatures stand under the open sky, the others under a roof {string.Join(' ', stands.Except(free).Select(p => (int)(Over(p) - p.Y)).GroupBy(h => h / 20 * 20).OrderByDescending(g => g.Count()).Take(4).Select(g => $"{g.Key}+ m x{g.Count()}"))}");
        // From behind a creature, along the longest free view.
        async Task Shots(string name, Vector3 at, params (string Name, float Pitch)[] ways)
        {
            var space = game.GetViewport().World3D.DirectSpaceState;
            var eye = at + Vector3.Up * 2.2f;
            float Free(Vector3 way) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(eye, eye + way * 150f, 1)) is { Count: > 0 } hit ? ((Vector3)hit["position"]).DistanceTo(eye) : 150f;
            var best = Enumerable.Range(0, 24).Select(i => Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Pi / 12)).MaxBy(Free);
            camera.GlobalPosition = eye - best * Mathf.Min(3f, Free(-best) * .6f);
            foreach (var (way, pitch) in ways)
            {
                camera.Basis = Basis.LookingAt(best.Rotated(best.Cross(Vector3.Up).Normalized(), Mathf.DegToRad(pitch)), Vector3.Up);
                await Wait(.35);
                await capture($"sky-{zone}-{name}{way}");
            }
        }
        // In turns within one run, so that other programs weigh on all of them equally.
        async Task Time(string way)
        {
            var rid = game.GetViewport().GetViewportRid();
            RenderingServer.ViewportSetMeasureRenderTime(rid, true);
            var clouds = world.Sky.GetNodeOrNull<MeshInstance3D>("Dome");
            var drops = world.Sky.GetNodeOrNull<MeshInstance3D>("Drops");
            var ground = world.Sky.GetNodeOrNull<Node3D>("WetGround");
            async Task<double> Gpu(bool sky, bool rain, bool wet)
            {
                if (ground != null) ground.Position = Vector3.Up * (wet ? 0f : -1e6f);
                world.Sky.HeavensForTest = sky;
                if (drops != null) drops.Layers = rain ? 1u : 0u;
                var times = new List<double>();
                for (int i = 0; i < 26; i++)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    if (i >= 6) times.Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                }
                times.Sort();
                return times[1]; // among the fastest, since other programs only ever make a frame slower
            }
            var turns = new List<(double None, double Clouds, double Rain, double Wet)>();
            for (int turn = 0; turn < 15; turn++) turns.Add((await Gpu(false, false, false), await Gpu(true, false, false), await Gpu(true, true, false), await Gpu(true, true, true)));
            double Middle(Func<(double None, double Clouds, double Rain, double Wet), double> f) => turns.Select(f).Order().ElementAt(turns.Count / 2);
            GD.Print($"SKY gpu {zone}, looking {way}, at {DisplayServer.WindowGetSize()}: whole picture {Middle(t => t.None):F2} ms, clouds {(clouds == null ? "none here" : $"add {Middle(t => t.Clouds - t.None):F2}")}, {(drops == null ? "no rain" : $"heavy rain adds {Middle(t => t.Rain - t.Clouds):F2}")}, wet ground adds {Middle(t => t.Wet - t.Rain):F2}");
        }
        // Where most creatures are near, so that something can be seen at all.
        Vector3? Busy(IEnumerable<Vector3> places) => places.Take(120).Select(p => (Vector3?)p).MaxBy(p => stands.Count(o => o.DistanceTo(p!.Value) is > 4 and < 45));
        var field = (free.Length * 10 > stands.Length ? Busy(free) : null) ?? Busy(stands)!.Value;
        if (!mood.Indoors)
        {
            Check(world.Sky.Falls is { Strength: 1f } f && f.Kind == falls, $"{zone}: {falls} falls");
            await Shots(falls.ToString().ToLowerInvariant(), field, ("", 0));
            // Where the water goes: a flat place and a slope near the most creatures, once the rain has lasted.
            GameClock.SkipTo(14.5);
            for (int i = 0; i < 40 && !(world.Sky.Wet > .9f || falls == Falling.Snow); i++) await Wait(.25);
            Check(falls == Falling.Snow ? world.Sky.Wet == 0 : world.Sky.Wet > .9f, $"{zone}: the ground is {world.Sky.Wet:P0} wet");
            float Lean(Vector3 p) => new Vector2(Over(p + Vector3.Right * 2) - Over(p - Vector3.Right * 2), Over(p + Vector3.Back * 2) - Over(p - Vector3.Back * 2)).Length() / 4f;
            var dice2 = new Random(9);
            var around = Enumerable.Range(0, 6000).Select(_ => field + new Vector3(dice2.NextSingle() - .5f, 0, dice2.NextSingle() - .5f) * 260f).Select(p => p with { Y = Over(p) }).Where(p => p.Y > -1e5f && world.Water?.Contains(p + Vector3.Up * .3f) != true).OrderBy(p => p.DistanceTo(field)).ToArray();
            var places = new List<(string Name, Vector3 At, Vector3 Way)>();
            void Find(string name, Func<Vector3, Vector3?> way)
            {
                foreach (var at in around)
                    if (way(at) is { } found) { places.Add((name, at, found)); return; }
                GD.Print($"SKY {zone}: no {name} here");
            }
            // From below a slope, looking up it.
            Vector3 Fall(Vector3 at)
            {
                var fall = new Vector3(Over(at - Vector3.Right * 2) - Over(at + Vector3.Right * 2), 0, Over(at - Vector3.Back * 2) - Over(at + Vector3.Back * 2));
                return fall.Length() > .1f ? fall.Normalized() : Vector3.Right;
            }
            Func<Vector3, Vector3?> Leaning(float from, float to) => at =>
                new[] { Vector3.Zero, Vector3.Right * 3, Vector3.Left * 3, Vector3.Back * 3, Vector3.Forward * 3 }.All(o => Lean(at + o) is var l && l >= from && l < to) ? Fall(at) : null;
            var sides = Enumerable.Range(0, 8).Select(i => Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Pi / 4)).ToArray();
            var solid = game.GetViewport().World3D.DirectSpaceState;
            bool Sheltered(Vector3 at, float floor)
                => Over(at) is var top && top > floor + 2.5f && top < floor + 25f
                && solid.IntersectRay(PhysicsRayQueryParameters3D.Create(at with { Y = floor + 2f }, at with { Y = floor - 1f }, 1)) is { Count: > 0 } hit && Mathf.Abs(((Vector3)hit["position"]).Y - floor) < .5f;
            if (falls == Falling.Rain && !timing)
            {
                Find("flat", Leaning(0, .03f));
                Find("slope", Leaning(.25f, .7f));
                Find("steep", Leaning(.8f, 1.6f));
                Find("shore", at => sides.Where(w => world.Water?.Contains(at + w * 4 + Vector3.Down * .5f) == true).Select(w => (Vector3?)-w).FirstOrDefault());
                Find("eaves", at => sides.Where(w => Sheltered(at + w * 1.5f, at.Y) && Sheltered(at + w * 4f, at.Y)).Select(w => (Vector3?)-w).FirstOrDefault());
            }
            // The sun is out again while the ground is still wet: toward it, where the water should glint, and away from it.
            async Task Sunny()
            {
                GameClock.SkipTo(16.8);
                await Wait(.6);
                Weather.Force(zone, Falling.Dry, 1);
                GameClock.SkipTo(16.9);
                await Wait(.6);
                var sun = world.Sky.Look.ToSun;
                var level = new Vector3(sun.X, 0, sun.Z).Normalized();
                foreach (var (name, at, _) in places.Where(p => p.Name is "flat" or "slope"))
                    foreach (var (view, side) in new[] { ("sun", -1f), ("shade", 1f) })
                    {
                        var eye = at + level * side * 2.4f * new Vector2(sun.X, sun.Z).Length() / sun.Y;
                        camera.GlobalPosition = eye with { Y = Mathf.Max(Over(eye), at.Y) + 2.4f };
                        camera.LookAt(at + level * -side * 3f, Vector3.Up);
                        await Wait(.35);
                        await capture($"sky-{zone}-wet-{name}-{view}");
                        // A few steps on, to see whether anything flickers.
                        for (int step = 1; step <= 4 && view == "sun" && name == "flat"; step++)
                        {
                            camera.GlobalPosition -= level * side * .15f;
                            await capture($"sky-{zone}-wet-{name}-{view}-step{step}");
                        }
                    }
                Weather.Force(zone, falls, 3);
            }
            foreach (string hour in new[] { "", "-night" })
            {
                if (hour != "") { if (mood.Hour != null || places.Count == 0) break; await Sunny(); GameClock.SkipTo(22.5); await Wait(1); }
                foreach (var (name, at, way) in places)
                    foreach (var (view, back, high) in new[] { ("", 7f, 2.6f), ("-near", 2.5f, 1.8f), ("-high", 26f, 16f) })
                    {
                        if (view == "-high" && (name != "flat" || hour != "")) continue;
                        var eye = at + way * back;
                        camera.GlobalPosition = eye with { Y = Mathf.Max(view == "-high" ? at.Y : Over(eye), at.Y) + high };
                        camera.LookAt(at, Vector3.Up);
                        await Wait(.35);
                        await capture($"sky-{zone}-wet-{name}{view}{hour}");
                        // Water has to move downhill between the two.
                        if (name == "slope" && view == "-near" && hour == "") { await Wait(.2); await capture($"sky-{zone}-wet-{name}{view}-later"); }
                    }
            }
            if (Busy(stands.Where(p => Over(p) > p.Y + 2.5f && Over(p) < p.Y + 60f)) is { } house) await Shots(falls.ToString().ToLowerInvariant(), house, ("-inside", 0));
        }
        if (timing && !mood.Indoors)
        {
            await Shots("timing", field, ("", 0));
            await Time("ahead");
            await Shots("timing", field, ("-down", -30));
            await Time("down");
            Weather.Release(zone);
            camera.QueueFree();
            return _ok;
        }
        if (ClassicSounds.Shared is { } sounds)
            foreach (string name in new[] { "rainloop", "thunder1", "thunder2" })
                Check(!sounds.Has(name) || sounds.Get(name) is { } sound && sound.GetLength() > .5, $"{name}: {(sounds.Has(name) ? $"{sounds.Get(name)?.GetLength():F1} s" : "not in this installation")}");
        Weather.Force(zone, Falling.Dry, 1);
        // A spot a little below the surface of some water.
        Vector3? pool = null;
        if (world.Water is { HasWater: true } water)
        {
            var (low, high) = (stands.Aggregate((a, b) => a.Min(b)), stands.Aggregate((a, b) => a.Max(b)));
            var dice = new Random(5);
            for (int i = 0; i < 60000 && pool == null; i++)
            {
                var p = new Vector3(Mathf.Lerp(low.X, high.X, dice.NextSingle()), Mathf.Lerp(low.Y - 8, high.Y, dice.NextSingle()), Mathf.Lerp(low.Z, high.Z, dice.NextSingle()));
                if (water.Contains(p) && water.Contains(p + Vector3.Up) && !water.IsLava(p) && !water.Contains(p + Vector3.Up * 3) && water.Contains(p + Vector3.Right * 6) && water.Contains(p + Vector3.Back * 6)) pool = p;
            }
        }
        foreach (double hour in hours)
        {
            GameClock.SkipTo(hour);
            await Wait(.6);
            await Shots($"{hour:0.#}", field, hour is > 19 or (> 5 and < 7) ? [("", 0)] : [("", 0), ("-up", 32)]);
            if (world.Sky.Look is { MoonDisc: > .2f } night)
            {
                // Once as the player sees it, turned to the moon, and once from close by to judge its picture.
                camera.GlobalPosition = field + Vector3.Up * 2.2f;
                camera.Basis = Basis.LookingAt(night.ToMoon, Vector3.Up);
                foreach (var (name, fov) in new[] { ("-moon", 68f), ("-moon-near", 12f) })
                {
                    camera.Fov = fov;
                    await Wait(.35);
                    await capture($"sky-{zone}-{hour:0.#}{name}");
                }
                camera.Fov = 68;
            }
            if (pool is not { } wet) continue;
            await Shots($"{hour:0.#}", wet - Vector3.Up * 2.2f, ("-under", 0));
            await Shots($"{hour:0.#}", wet + Vector3.Up * 2f, ("-water", -12));
        }
        int relit = world.Sky.Relit;
        await Wait(1.5);
        Check(world.Sky.Relit - relit <= 1, $"{zone}: relit {world.Sky.Relit - relit} times in 1.5 s of standing still");
        camera.QueueFree();
        Weather.Release(zone);
        return _ok;
    }
}

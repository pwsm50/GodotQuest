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
        Check(Weather.Of("everfrost", 1000).All(s => Weather.Wet("everfrost", s.To) == 0) || ZoneMood.Of("everfrost").Rain.Length > 0, "snow makes no puddles");
        double red = Enumerable.Range(1000, 40).SelectMany(c => Weather.Of("fearplane", c)).Sum(s => s.To - s.From) / (40 * 7 * 1440);
        Check(ZoneMood.Of("fearplane").RainColor is { R: > .4f, G: < .1f } && red is > .05 and < .4, $"it rains red in Fear, {red:P0} of the time");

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
        // The same under an invisible ceiling. The map shows the floor and the roof only.
        var seen = new CampCheck.Shared.MapFileData { Width = 40, Height = 40, MinX = 0, MinZ = 0, MaxX = 20, MaxZ = 20, Heights = Enumerable.Range(0, 1600).Select(i => i % 40 < 16 && i / 40 < 16 ? 5f : 0f).ToArray() };
        var ceiling = RoofMap.Of([.. Slab(0, 20), .. Slab(5, 8), .. Slab(140, 20)], seen)!;
        Check(ceiling.At(4, 4) == 5 && ceiling.At(12, 12) == 0, "an invisible ceiling keeps no rain off");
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
        var camera = new Camera3D { Fov = 68, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();

        // Rain first, because it needs the map of roofs that the places are chosen by.
        var falls = mood.Snow.Length > 0 ? Falling.Snow : Falling.Rain;
        GameClock.SkipTo(12.5);
        Weather.Force(zone, mood.Indoors ? Falling.Dry : falls, 3);
        GameClock.SkipTo(13);
        for (int i = 0; i < 40 && !mood.Indoors && world.Sky.Cover == null; i++) await Wait(.25);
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
        async Task Time()
        {
            var rid = game.GetViewport().GetViewportRid();
            RenderingServer.ViewportSetMeasureRenderTime(rid, true);
            var clouds = world.Sky.GetNodeOrNull<MeshInstance3D>("Dome");
            var drops = world.Sky.GetNodeOrNull<MeshInstance3D>("Drops");
            var ground = world.Sky.GetNodeOrNull<Node3D>("WetGround");
            async Task<double> Gpu(bool sky, bool rain, bool wet)
            {
                if (ground != null) ground.Position = Vector3.Up * (wet ? 0f : -1e6f);
                if (clouds != null) clouds.Layers = sky ? 1u : 0u;
                if (drops != null) drops.Layers = rain ? 1u : 0u;
                var times = new List<double>();
                for (int i = 0; i < 26; i++)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    if (i >= 6) times.Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                }
                times.Sort();
                return times[times.Count / 2];
            }
            var turns = new List<(double None, double Clouds, double Rain, double Wet)>();
            for (int turn = 0; turn < 15; turn++) turns.Add((await Gpu(false, false, false), await Gpu(true, false, false), await Gpu(true, true, false), await Gpu(true, true, true)));
            double Middle(Func<(double None, double Clouds, double Rain, double Wet), double> f) => turns.Select(f).Order().ElementAt(turns.Count / 2);
            GD.Print($"SKY gpu {zone} at {DisplayServer.WindowGetSize()}: whole picture {Middle(t => t.None):F2} ms, clouds {(clouds == null ? "none here" : $"add {Middle(t => t.Clouds - t.None):F2}")}, {(drops == null ? "no rain" : $"heavy rain adds {Middle(t => t.Rain - t.Clouds):F2}")}, wet ground adds {Middle(t => t.Wet - t.Rain):F2}");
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
            async Task Look(string name, Func<float, bool> lean)
            {
                if (around.Where(p => new[] { Vector3.Zero, Vector3.Right * 3, Vector3.Left * 3, Vector3.Back * 3, Vector3.Forward * 3 }.All(o => lean(Lean(p + o)))).Take(1).ToArray() is not [var at]) { GD.Print($"SKY {zone}: no {name} here"); return; }
                // From below a slope, looking up it.
                var fall = new Vector3(Over(at - Vector3.Right * 2) - Over(at + Vector3.Right * 2), 0, Over(at - Vector3.Back * 2) - Over(at + Vector3.Back * 2));
                fall = fall.Length() > .1f ? fall.Normalized() : Vector3.Right;
                foreach (var (way, back, high) in new[] { ("", 7f, 2.6f), ("-near", 2.5f, 1.8f) })
                {
                    var eye = at + fall * back;
                    camera.GlobalPosition = eye with { Y = Mathf.Max(Over(eye), at.Y) + high };
                    camera.LookAt(at, Vector3.Up);
                    await Wait(.35);
                    await capture($"sky-{zone}-wet-{name}{way}");
                }
            }
            if (falls == Falling.Rain)
            {
                await Look("flat", l => l < .03f);
                await Look("slope", l => l is > .25f and < .7f);
                await Look("steep", l => l is > .8f and < 1.6f);
            }
            if (Busy(stands.Where(p => Over(p) > p.Y + 2.5f && Over(p) < p.Y + 60f)) is { } house) await Shots(falls.ToString().ToLowerInvariant(), house, ("-inside", 0));
        }
        if (OS.GetEnvironment("CAMP_CHECK_SKY_TIMING") == "1" && !mood.Indoors) { await Time(); Weather.Release(zone); camera.QueueFree(); return _ok; }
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

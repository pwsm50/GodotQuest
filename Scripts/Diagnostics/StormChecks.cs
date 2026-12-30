using System.Globalization;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Blizzards, thunderstorms and dust storms. The rules run with CAMP_CHECK_SKY_ONLY=1. With zone codes instead of 1 and
/// CAMP_CHECK_SKY_STORM=1 it checks what is drawn there and takes pictures. CAMP_CHECK_SKY_STORM=film (with --fixed-fps 15) saves every
/// frame of a run through the storm, =up and =up-clear a look straight up. docs/reference/storms.md
/// </summary>
internal static class StormChecks
{
    private static bool _ok;
    private static void Check(bool good, string text) { GD.Print($"STORM {(good ? "ok  " : "FAIL")} {text}"); _ok &= good; }

    internal static bool Rules()
    {
        _ok = true;
        foreach (var (zone, kind) in new[] { ("everfrost", StormKind.Blizzard), ("halas", StormKind.Blizzard), ("greatdivide", StormKind.Blizzard), ("nro", StormKind.Dust), ("sro", StormKind.Dust), ("oasis", StormKind.Dust),
            ("scarlet", StormKind.Dust), ("qeytoqrg", StormKind.Thunder), ("gfaydark", StormKind.Thunder), ("oot", StormKind.Thunder), ("gukbottom", StormKind.None), ("airplane", StormKind.None) })
            Check(ZoneMood.Of(zone).Storm == kind, $"{zone}: {ZoneMood.Of(zone).Storm}");
        foreach (var kind in Enum.GetValues<StormKind>()) GD.Print($"STORM {kind}: {string.Join(' ', ZoneMood.Zones.Where(z => ZoneMood.Of(z) is { Indoors: false } m && m.Storm == kind))}");

        Weather.Forget();
        const double start = 1000 * 7 * 1440.0;
        foreach (string zone in new[] { "everfrost", "qeytoqrg", "nro", "stonebrunt", "commonlands" })
        {
            var storms = Enumerable.Range(0, 2000).Select(i => Weather.StormOf(zone, (long)(start / Weather.StormEvery) + i)).OfType<Weather.Spell>().ToArray();
            double share = storms.Sum(s => s.To - s.From) / (2000.0 * Weather.StormEvery);
            Check(share is > .09 and < .18 && storms.All(s => s.To - s.From is >= 100 and <= 180), $"{zone}: a storm rages {share:P0} of the time, {storms.Length / (2000 * Weather.StormEvery / 1200.0):F1} in an hour");
            float jump = 0, wind = 0, wet = 0;
            var (last, blew, lay) = (Weather.At(zone, start), Wind.At(zone, start), Weather.Wet(zone, start));
            bool strange = false;
            for (double at = start; at < start + 6 * 1440; at += .5)
            {
                var (now, blows, lies) = (Weather.At(zone, at), Wind.At(zone, at), Weather.Wet(zone, at));
                static float Much(WeatherNow w) => w.Strength * w.Force / 3f;
                jump = Mathf.Max(jump, Mathf.Max(Mathf.Abs(now.Rage - last.Rage), Mathf.Abs(Much(now) - Much(last))));
                (wind, wet) = (Mathf.Max(wind, Mathf.Abs(blows - blew)), Mathf.Max(wet, Mathf.Abs(lies - lay)));
                // What falls may only change into something else while nothing falls.
                strange |= now.Kind != last.Kind && now.Kind != Falling.Dry && last.Kind != Falling.Dry && Mathf.Min(Much(now), Much(last)) > .12f;
                (last, blew, lay) = (now, blows, lies);
            }
            Check(jump < .12f && wind < .1f && wet < .02f && !strange, $"{zone}: in 1.5 seconds weather changes by at most {jump:P0}, wind by {wind:P0}, puddles by {wet:P1}");
        }
        // Whoever clears the sky ends it too, from any height and without a jump.
        var one = Enumerable.Range(0, 100).Select(i => Weather.StormOf("everfrost", (long)(start / Weather.StormEvery) + i)).OfType<Weather.Spell>().First();
        foreach (double part in new[] { .1, .5, .93 })
        {
            Weather.Forget();
            double end = one.From + (one.To - one.From) * part;
            float before = Weather.At("everfrost", end - .01).Rage;
            Weather.End("everfrost", end);
            float at = Weather.At("everfrost", end + .01).Rage;
            Check(Mathf.Abs(at - before) < .02f && Weather.At("everfrost", end + Weather.FadeMinutes + .1).Rage == 0 && Weather.At("everfrost", one.To - 1).Rage == 0, $"a spell ends the blizzard at {part:P0}, from {before:P0}");
        }
        Weather.Forget();
        Weather.Force("nro", StormKind.Dust);
        double later = GameClock.Exact + 5;
        Check(Weather.At("nro", later) is { Kind: Falling.Dust, Rage: 1f } && Wind.At("nro", later) == 1f && Weather.Wet("nro", later) == 0, "a dust storm by hand is dry and blows as hard as any");

        // Lightning: the same for all, never in quick turn, and only in storms.
        Weather.Force("qeytoqrg", StormKind.Thunder);
        double from = (GameClock.Exact + 20) * 3, least = 99;
        var strikes = new List<double>();
        for (double s = from; s < from + 1200; s += .05)
            if (Lightning.Last("qeytoqrg", s, .049) is { } strike) strikes.Add(s - strike.Age);
        for (int i = 1; i < strikes.Count; i++) if (strikes[i] - strikes[i - 1] > .1) least = Math.Min(least, strikes[i] - strikes[i - 1]);
        Check(strikes.Count is > 110 and < 175 && least >= 2.99, $"{strikes.Count} bolts in 20 minutes, never two within {least:F1} s");
        Check(Lightning.Last("qeytoqrg", strikes[3] + .5, 1) is { } a && Lightning.Last("qeytoqrg", strikes[3] + .9, 1) is { } b && (a.Seed, a.X, a.Z) == (b.Seed, b.X, b.Z), "it stays the same bolt until it is gone");
        Weather.Force("qeytoqrg", Falling.Rain, 3);
        Check(Enumerable.Range(0, 12000).All(i => Lightning.Last("qeytoqrg", from + 3000 + i * .1, .1) is not { Far: false }), "heavy rain has only a glow in the clouds");
        Weather.Force("everfrost", StormKind.Blizzard);
        Check(Enumerable.Range(0, 3000).All(i => Lightning.Last("everfrost", from + i * .1, .1) == null), "a blizzard has no lightning");
        Weather.Forget();

        // How far one sees.
        foreach (var (zone, kind) in new[] { ("everfrost", Falling.Snow), ("qeytoqrg", Falling.Rain), ("nro", Falling.Dust) })
            foreach (float hour in new[] { 13f, 0f })
            {
                var look = SkyLook.Of(ZoneMood.Of(zone), hour, new(kind, 3, 1f, 1f));
                float Left(float meters) => Mathf.Exp(-meters * look.FogDensity);
                Check(Left(25) > .8f && Left(60) > .62f && Left(200) is > .2f and < .4f && look.ClearDensity < look.FogDensity, $"{zone} at {hour}: {Left(25):P0} is left of something at 25 m, {Left(60):P0} at 60 m, {Left(200):P0} at 200 m");
            }
        return _ok;
    }

    /// <summary>How far a server's clock has to run ahead to be in the middle of a storm in all of these zones, wherever the new character starts.</summary>
    internal static double UntilStorm(params string[] zones)
    {
        double at = GameClock.Exact + 100;
        while (!zones.All(z => Weather.At(z, at).Rage == 1f && Weather.At(z, at + 60).Rage == 1f)) at += 5;
        return at - GameClock.Exact;
    }

    /// <summary>One storm for a server, the game of a player and a second player, each with a clock of its own.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, Action<string> tell, Func<string, bool> said, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        var world = app.World!;
        var game = world.Gameplay!;
        string zone = world.ZoneCode;
        string line = $"{zone}: {Weather.Outlook(zone, GameClock.Exact)}";
        check(line.Contains(" for another "), $"the player's game says {line}");
        tell($"weather {zone}");
        await until(() => said($"{zone}: a "), "the server's answer", 5);
        check(said(line) || said($"{zone}: {Weather.Outlook(zone, GameClock.Exact)}"), "the server says the same");
        await until(() => world.Sky.Falls.Rage == 1f, "the storm on the player's screen", 30);

        // The bolts of both, each by the clock that the server gave them.
        double Theirs() => (GameClock.Exact - GameClock.Ahead + friend.ClockAhead) * 3;
        double apart = Math.Abs(Theirs() - GameClock.Exact * 3);
        check(apart < .3, $"the clocks of two players are {apart * 1000:F0} ms apart");
        var (mine, other) = (new HashSet<int>(), new HashSet<int>());
        for (int i = 0; i < 400; i++)
        {
            if (Lightning.Last(zone, 1) is { } a) mine.Add(a.Seed);
            if (Lightning.Last(zone, Theirs(), 1) is { } b) other.Add(b.Seed);
            await wait(.05);
        }
        check(mine.Count >= 2 && mine.Intersect(other).Count() >= Math.Max(mine.Count, other.Count) - 1, $"in 20 seconds one sees {mine.Count} bolts, the other {other.Count}, {mine.Intersect(other).Count()} of them the same");

        // Nobody changes the weather of others by hand, but a spell that clears the sky clears it for all.
        game.Escape.SetDebugEnabled(true);
        game.ChatInput("/weather clear");
        check(!Weather.IsForced(zone), "/weather is refused on a server");
        string? dry = null;
        friend.RainEnded += (where, _) => dry = where;
        app.Online!.Tell(Msg.RainEnds, _ => { });
        await until(() => dry == zone, "word of the spell for the second player", 5);
        await until(() => world.Sky.Falls.Rage == 0f, "the end of the storm", 40);
        check(true, "a spell ends the storm for everyone");
        await wait(1);
        tell($"weather {zone}");
        await until(() => said($"storm in "), "the server's next storm", 5);
        check(true, "the server knows that it is over");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        _ok = true;
        string zone = world.ZoneCode, what = OS.GetEnvironment("CAMP_CHECK_SKY_STORM");
        bool shown = DisplayServer.GetName() != "headless";
        var player = world.Player!;
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        game.Character.DebugUnkillable = true;
        foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        var before = WorldEffects.Now;
        var full = UI.GraphicsPreset.Usual.Effects;
        WorldEffects.Use(full);
        // Exact is the hour of the check, not the computer's.
        double shift = GameClock.Ahead;
        void Hold(double minutes) => GameClock.Ahead += minutes - GameClock.Exact;

        Weather.Force(zone, Falling.Rain, 1);
        GameClock.SkipTo(13);
        for (int i = 0; i < 80 && world.Sky.Cover == null; i++) await Wait(.25);
        Check(world.Sky.Cover != null, $"{zone}: the roofs are known");
        float Over(Vector3 at) => world.Sky.Cover?.At(at.X, at.Z) ?? 0f;
        var stands = game.Combat.Mobs.Select(m => new Vector3(m.X, m.Y, m.Z)).ToArray();
        var open = stands.Where(p => Over(p) < p.Y + 1f).DefaultIfEmpty(world.PlayerSpawn).ToArray();
        var place = open.MaxBy(p => open.Count(o => o.DistanceTo(p) is > 6 and < 60));
        if (OS.GetEnvironment("CAMP_CHECK_SKY_PLACE").Split(':') is [var px, var pz, ..]) place = new Vector3(float.Parse(px, CultureInfo.InvariantCulture), 0, float.Parse(pz, CultureInfo.InvariantCulture)) is var p2 ? p2 with { Y = Over(p2) } : place;
        // Under a roof, where the highest surface is not the floor.
        if (float.TryParse(OS.GetEnvironment("CAMP_CHECK_SKY_HEIGHT"), CultureInfo.InvariantCulture, out float floor)) place.Y = floor;
        GD.Print($"STORM {zone}: stands at {place}, {stands.Length} creatures");
        player.TeleportTo(place + Vector3.Up * .2f);
        var kind = world.Sky.Mood.Storm;
        async Task Picture(string name) { if (shown) await capture($"storm-{zone}-{name}"); }
        void Face(Vector3 at, Vector3 way) { player.TeleportTo(at + Vector3.Up * .2f); world.CameraRig.Follow(player, Mathf.Atan2(way.X, way.Z)); }
        if (OS.GetEnvironment("CAMP_CHECK_SKY_PLACE").Split(':') is [_, _, var degrees]) Face(place, Vector3.Back.Rotated(Vector3.Up, Mathf.DegToRad(float.Parse(degrees, CultureInfo.InvariantCulture))));

        // Lonely places with a free way ahead, to choose from for a film.
        if (what == "scout")
        {
            Weather.Force(zone, Falling.Dry, 1);
            var rock = game.GetViewport().World3D.DirectSpaceState;
            var dice = new Random(int.TryParse(OS.GetEnvironment("CAMP_CHECK_SKY_FRAMES"), out int seed) ? seed : 4);
            for (int found = 0, tries = 0; found < 12 && tries < 4000; tries++)
            {
                var near = open[dice.Next(open.Length)];
                var at = near + new Vector3(dice.NextSingle() - .5f, 0, dice.NextSingle() - .5f) * 160;
                at.Y = Over(at);
                if (at.Y < -1e5f || Mathf.Abs(at.Y - near.Y) > 25 || world.Water?.Contains(at + Vector3.Up * .3f) == true || stands.Any(m => m.DistanceTo(at) < 28)) continue;
                var way = Vector3.Forward.Rotated(Vector3.Up, dice.NextSingle() * Mathf.Tau);
                if (Enumerable.Range(1, 12).Any(i => Mathf.Abs(Over(at + way * i * 4) - Over(at + way * (i - 1) * 4)) > 1.2f) || rock.IntersectRay(PhysicsRayQueryParameters3D.Create(at + Vector3.Up * 2, at + way * 50 + Vector3.Up * 4, 1)).Count > 0) continue;
                Face(at, way);
                await Wait(1.2);
                GD.Print($"STORM scout {found}: CAMP_CHECK_SKY_PLACE={at.X:F0}:{at.Z:F0}:{Mathf.RadToDeg(Mathf.Atan2(way.X, way.Z)):F0}");
                await Picture($"scout{found++:00}");
            }
            return _ok;
        }

        if (what is "film" or "film-clear" or "film-rain" or "up" or "up-clear")
        {
            // Every frame counts the same, however long it takes to draw.
            int fps = 15, frames = int.TryParse(OS.GetEnvironment("CAMP_CHECK_SKY_FRAMES"), out int wanted) ? wanted : 90;
            if (what.EndsWith("-clear")) Weather.Force(zone, Falling.Dry, 1);
            else Weather.Force(zone, what == "film-rain" ? StormKind.Thunder : kind);
            double from = GameClock.Exact + 30;
            world.CameraRig.TiltForTest = kind == StormKind.Thunder ? .1f : .2f;
            // Tunnels are too low for a camera behind the player.
            if (OS.GetEnvironment("CAMP_CHECK_SKY_HEIGHT") != "") world.CameraRig.SetFirstPerson(true, true);
            // Begins shortly before a bolt that strikes ahead, by day, with another one ahead soon after.
            var ahead = new Vector2(Mathf.Sin(player.FacingYaw), Mathf.Cos(player.FacingYaw));
            bool Seen(Lightning.Strike bolt)
            {
                var to = new Vector2(Mathf.PosMod(bolt.X - place.X + 700, 1400) - 700, Mathf.PosMod(bolt.Z - place.Z + 700, 1400) - 700);
                return to.Length() is > 110 and < 480 && Mathf.Abs(to.AngleTo(ahead)) < .5f;
            }
            double first = 0;
            for (double s = Math.Ceiling(from * 3 / 4320) * 4320 + 1980; kind == StormKind.Thunder && s < from * 3 + 90000; s += .1)
            {
                if (s % 4320 > 2700) s += 4320 - 720;
                if (Lightning.Last(zone, s, .1) is not { } bolt || !Seen(bolt)) continue;
                if (s - first < 9 && s - first > 1) { from = (first - 1.2) / 3; GD.Print($"STORM bolts {s - first:F1} s apart"); break; }
                first = s;
            }
            var pictures = ProjectSettings.GlobalizePath($"res://BenchmarkResults/{what}-{zone}");
            System.IO.Directory.CreateDirectory(pictures);
            Camera3D? eye = null;
            if (what.StartsWith("film")) player.SetTestInput(new Vector2(0, 1));
            else
            {
                game.AddChild(eye = new Camera3D { Fov = world.CameraRig.Camera.Fov, Far = world.CameraRig.Camera.Far });
                eye.GlobalPosition = player.GlobalPosition + Vector3.Up * 2f;
                eye.MakeCurrent();
            }
            for (int i = -30; i < frames; i++)
            {
                Hold(from + i / (double)fps / 3);
                // Around the point straight above, which stays in the picture.
                if (eye != null) eye.Rotation = new Vector3(Mathf.DegToRad(75), Mathf.Tau * .25f * i / frames, 0);
                await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (i < 0) continue;
                using var image = game.GetViewport().GetTexture().GetImage();
                image.SavePng($"{pictures}/{i:000}.png");
            }
            player.ClearTestInput();
            eye?.QueueFree();
            Weather.Release(zone);
            return _ok;
        }

        Weather.Force(zone, Falling.Dry, 1);
        await Wait(1);
        await Picture("clear");
        Weather.Force(zone, kind);
        Hold(GameClock.Exact + 5);
        await Wait(2);
        var sky = world.Sky;
        Check(sky.Falls is { Rage: 1f } falls && falls.Kind == Weather.Brings(kind) && sky.GustsForTest, $"{zone}: {kind} rages");
        await Picture("day");
        GameClock.SkipTo(23);
        await Wait(1);
        await Picture("night");
        GameClock.SkipTo(13);

        if (kind == StormKind.Thunder)
        {
            async Task<(int Bolts, float Flash)> Watch(string name)
            {
                double s = GameClock.Exact * 3 + 3;
                while (Lightning.Last(zone, s, .05) == null) s += .05;
                var (most, flash) = (0, 0f);
                foreach (double age in new[] { .02, .06, .12, .3, .6, .9 })
                {
                    // Twice, because a frame may take longer than the bolt.
                    for (int i = 0; i < 2; i++) { Hold((s + age) / 3); await Frame(); }
                    Hold((s + age) / 3);
                    await Frame();
                    (most, flash) = (Math.Max(most, sky.BoltsForTest), Mathf.Max(flash, sky.FlashForTest));
                    if (age == .12 && shown)
                    {
                        // Toward it, wherever it struck.
                        var bolt = sky.GetChildren().OfType<MeshInstance3D>().Where(c => c.Mesh is ArrayMesh && c.MaterialOverride is ShaderMaterial).MinBy(c => c.GlobalPosition.DistanceTo(player.GlobalPosition));
                        if (bolt != null) { var eye = new Camera3D { Fov = 68, Far = 1800 }; game.AddChild(eye); eye.GlobalPosition = player.GlobalPosition + Vector3.Up * 3f; eye.LookAt(bolt.GlobalPosition + Vector3.Up * 120f); eye.MakeCurrent(); Hold((s + .1) / 3); await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw); Hold((s + .1) / 3); await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw); game.GetViewport().GetTexture().GetImage().SavePng(ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/storm-{zone}-{name}.png")); eye.QueueFree(); await Frame(); }
                    }
                }
                Hold((s + 2) / 3);
                await Frame();
                await Frame();
                Check(sky.BoltsForTest == 0 && sky.FlashForTest == 0, $"{zone}: it is over after two seconds");
                return (most, flash);
            }
            var strike = await Watch("bolt");
            Check(strike.Bolts > 0 && strike.Flash > .1f, $"{zone}: {strike.Bolts} bolts, a flash of {strike.Flash:F2}");
            WorldEffects.Use(full with { FlashesLess = 100 });
            strike = await Watch("bolt-noflash");
            Check(strike.Bolts > 0 && strike.Flash == 0, $"{zone}: without flashes {strike.Bolts} bolts and a flash of {strike.Flash:F2}");
            WorldEffects.Use(full);
        }

        float air = sky.AirForTest.FogDensity;
        WorldEffects.Use(full with { StormDetail = StormDetail.Low });
        await Wait(.6);
        Check(!sky.GustsForTest && Mathf.IsEqualApprox(sky.AirForTest.FogDensity, air), $"{zone}: with little detail the air is as thick, without gusts");
        await Picture("low");
        WorldEffects.Use(full with { StormsLess = 100 });
        await Wait(.6);
        Check(!sky.GustsForTest && sky.AirForTest.FogDensity < air && sky.Falls.Rage == 1f, $"{zone}: turned off it leaves the air clear, {sky.AirForTest.FogDensity:F4} and not {air:F4}");
        await Picture("off");
        WorldEffects.Use(full);

        // In a house or a cave, where the camera is as dark as the player.
        bool dark = false;
        foreach (var house in stands.Where(p => Over(p) > p.Y + 5f).OrderByDescending(p => Over(p) - p.Y).Take(8))
        {
            player.TeleportTo(house + Vector3.Up * .2f);
            await Wait(2.5);
            var eye = world.CameraRig.Camera.GlobalPosition;
            if (ZoneSky.Reach(eye) > .02f) continue;
            dark = true;
            float left = SkyLook.Of(sky.Mood, sky.Mood.HourNow, default).FogDensity;
            Check(sky.ShelterForTest > .9f && sky.AirForTest.FogDensity < left * 1.2f, $"{zone}: inside at {house} the air is {sky.AirForTest.FogDensity:F4}, and {left:F4} in dry weather");
            await Picture("inside");
            break;
        }
        if (!dark) GD.Print($"STORM {zone}: nobody stands deep inside");
        Face(place, Vector3.Forward);
        for (int i = 0; i < 50 && sky.ShelterForTest >= .1f; i++) await Wait(.2);
        await Picture("again");
        Check(sky.ShelterForTest < .1f || OS.GetEnvironment("CAMP_CHECK_SKY_HEIGHT") != "", $"{zone}: outside again it storms, {sky.ShelterForTest:F2} sheltered at {world.CameraRig.Camera.GlobalPosition}, daylight {Daylight.At(world.CameraRig.Camera.GlobalPosition):F2} there and {Daylight.At(player.GlobalPosition + Vector3.Up * 2):F2} at the player {player.GlobalPosition}, {Daylight.Now?.Moves} grids");
        // Under a tree or a canopy: something solid is above, and the sky still comes in from all sides.
        var solid = game.GetViewport().World3D.DirectSpaceState;
        Vector3? shade = null;
        for (int i = 0; i < 6400 && shade == null; i++)
        {
            var at = place + new Vector3(i % 80 - 40, 60, i / 80 - 40);
            if (solid.IntersectRay(PhysicsRayQueryParameters3D.Create(at, at + Vector3.Down * 120, 1)) is not { Count: > 0 } top) continue;
            var crown = (Vector3)top["position"];
            if (solid.IntersectRay(PhysicsRayQueryParameters3D.Create(crown + Vector3.Down * .3f, crown + Vector3.Down * 60, 1)) is not { Count: > 0 } under) continue;
            var floor2 = (Vector3)under["position"];
            if (crown.Y - floor2.Y is > 5f and < 40f && ZoneSky.Reach(floor2 + Vector3.Up * 1.5f) > .95f) shade = floor2;
        }
        if (shade is { } tree)
        {
            Face(tree, Vector3.Back);
            await Wait(2.5);
            Check(sky.ShelterForTest < .1f, $"{zone}: under a tree or a canopy at {tree} it storms as outside");
            await Picture("tree");
        }
        else GD.Print($"STORM {zone}: no tree near");
        sky.Dive(Colors.DarkBlue, .1f);
        await Frame();
        await Frame();
        Check(!sky.GustsForTest && Mathf.IsEqualApprox(sky.AirForTest.FogDensity, .1f), $"{zone}: under water there is no storm");
        sky.Surface();
        Weather.Release(zone);
        WorldEffects.Use(before);
        GameClock.Ahead = shift;
        return _ok;
    }
}

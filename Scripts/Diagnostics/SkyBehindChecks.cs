using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Clouds, sun, moon and stars behind hot air, flames, ice and water. CAMP_CHECK_FEEL_ONLY=skybehind, with --zone, and
/// CAMP_CHECK_SKY_HOURS=13,0 to pick the hours. It hangs them before the open sky, far above the zone.
/// </summary>
internal static class SkyBehindChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"SKYBEHIND {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        string zone = world.ZoneCode, wanted = OS.GetEnvironment("CAMP_CHECK_SKY_HOURS");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;
        Engine.MaxFps = 20;
        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        world.Hud.Hide();
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        Weather.Force(zone, Falling.Dry, 3);
        var camera = new Camera3D { Fov = 60, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var stage = new Node3D { Position = world.PlayerSpawn + Vector3.Up * 400 };
        game.AddChild(stage);
        async Task Wait(int frames) { for (int i = 0; i < frames; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task<Image> Picture()
        {
            await Wait(4);
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            return game.GetViewport().GetTexture().GetImage();
        }
        // How far apart two pictures are, on average and in the color of whole patches, from 0 to 255.
        static (double Point, double Patch) Apart(Image a, Image b, Rect2 part)
        {
            const int Side = 24;
            int x0 = (int)(part.Position.X * a.GetWidth()), y0 = (int)(part.Position.Y * a.GetHeight()), w = (int)(part.Size.X * a.GetWidth()), h = (int)(part.Size.Y * a.GetHeight());
            double point = 0, worst = 0;
            int count = 0;
            for (int py = 0; py + Side <= h; py += Side)
                for (int px = 0; px + Side <= w; px += Side)
                {
                    var sum = Vector3.Zero;
                    for (int y = 0; y < Side; y += 2)
                        for (int x = 0; x < Side; x += 2)
                        {
                            Color p = a.GetPixel(x0 + px + x, y0 + py + y), q = b.GetPixel(x0 + px + x, y0 + py + y);
                            var d = new Vector3(p.R - q.R, p.G - q.G, p.B - q.B) * 255;
                            sum += d;
                            point += (Math.Abs(d.X) + Math.Abs(d.Y) + Math.Abs(d.Z)) / 3;
                            count++;
                        }
                    worst = Math.Max(worst, sum.Length() / (Side * Side / 4));
                }
            return (point / Math.Max(1, count), worst);
        }

        var hot = new MeshInstance3D { Mesh = FireVolumes.UnitBox(FireVolumes.HotAir()), Position = new Vector3(0, -3, 0), Scale = new Vector3(4, 14, 4) };
        stage.AddChild(hot);
        await Wait(30);
        var middle = new Rect2(.44f, .25f, .12f, .5f);
        foreach (double hour in (wanted != "" ? wanted : "13,0").Split(',').Select(h => double.Parse(h, System.Globalization.CultureInfo.InvariantCulture)))
        {
            GameClock.SkipTo(hour);
            await Wait(16);
            var look = world.Sky.Look;
            foreach (var (name, way) in new[] { ("", new Vector3(.3f, .75f, .6f)), ("-moon", look.MoonDisc > .2f ? look.ToMoon : look.SunDisc > .2f ? look.ToSun : Vector3.Zero) })
            {
                if (way == Vector3.Zero) continue;
                var ahead = way.Normalized();
                camera.GlobalPosition = stage.GlobalPosition + Vector3.Up * 4 - ahead * 16;
                camera.LookAt(stage.GlobalPosition + Vector3.Up * 4);
                hot.Hide();
                using var earlier = await Picture();
                using var clear = await Picture();
                world.Sky.SheetForTest(true);
                using var sheet = await Picture();
                world.Sky.SheetForTest(false);
                hot.Show();
                using var shimmer = await Picture();
                await capture($"skybehind-{zone}-{hour:0.#}{name}", .1);
                // The fault this check is for: hot air before a sheet of clouds that comes after the copy of the screen.
                world.Sky.SheetForTest(true);
                using var faulty = await Picture();
                world.Sky.SheetForTest(false);
                GD.Print($"SKYBEHIND      with the old fault it would be {Apart(clear, faulty, middle).Patch:F1} at worst");
                var (point, patch) = Apart(clear, sheet, new Rect2(0, 0, 1, 1));
                var (drift, drifted) = Apart(earlier, clear, new Rect2(0, 0, 1, 1)); // the clouds move on between two pictures
                Check(point < drift * 2 + .5 && patch < drifted * 2 + 3, $"{zone} at {hour:0.#}{name}: the sky looks as it does as a sheet, {point:F2} apart, {patch:F1} at worst, and {drift:F2} and {drifted:F1} from one picture to the next");
                (point, patch) = Apart(clear, shimmer, middle);
                Check(patch < 25 && point > .01, $"{zone} at {hour:0.#}{name}: hot air only bends the sky, {point:F2} apart, {patch:F1} at worst");
            }
        }
        // As the player meets them: from the foot of the largest fires, looking up past them.
        int number = 0;
        foreach (var flame in world.Fire.Flames.OrderByDescending(f => f.Size.Y * f.Size.X).DistinctBy(f => f.Base.Snapped(40f)).Take(3))
        {
            float tall = flame.Size.Y;
            var from = flame.Base + new Vector3(.6f, 0, .8f) * Mathf.Max(tall * 2.2f, 2.5f);
            camera.GlobalPosition = from + Vector3.Up * tall * .1f;
            camera.LookAt(flame.Base + Vector3.Up * tall * 1.3f);
            await capture($"skybehind-{zone}-fire{++number}", .6);
        }
        Weather.Release(zone);
        return ok;
    }
}

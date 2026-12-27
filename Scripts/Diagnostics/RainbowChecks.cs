using CampCheck.World;
using CampCheck.Game;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Volumetric rainbows in whichever zone is loaded: nothing painted left, the arc and colours of the picture, pictures, and what it costs. CAMP_CHECK_FEEL_ONLY=rainbow.</summary>
internal static class RainbowChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true, painted = RainbowVolumes.KeepPainted;
        void Check(bool good, string text) { GD.Print($"RAINBOW {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        string zone = world.ZoneCode;
        // The zone's own, then those of the objects in it.
        var bows = world.Rainbows.Bows.Select(b => (Bow: b, Name: "")).ToList();
        foreach (var door in game.Doors?.All ?? [])
            foreach (var b in door.Model.Rainbows)
            {
                var at = door.Body.GlobalTransform;
                bows.Add((b with { Middle = at * b.Middle, Across = at.Basis * b.Across, Up = at.Basis * b.Up }, $"door{door.Def.Id}-"));
                Check(door.Body.CollisionLayer != 0 && door.Body.GetChildren().OfType<CollisionShape3D>().Any(), $"{door.Def.Model} {door.Def.Id} can still be clicked");
            }
        var cards = NearMobTemplate.FindAll<MeshInstance3D>(world.Zone).Concat(game.Doors == null ? [] : NearMobTemplate.FindAll<MeshInstance3D>(game.Doors)).Where(n => n.Mesh is ArrayMesh).SelectMany(n => Enumerable.Range(0, n.Mesh.GetSurfaceCount()).Select(i => (n.Mesh, Surface: i, Paint: n.Mesh.SurfaceGetMaterial(i))))
            .Where(c => RainbowVolumes.IsRainbow(c.Paint?.ResourceName ?? "", zone)).DistinctBy(c => (c.Mesh, c.Surface)).ToList();
        int materials = world.Meta.Materials.Count(m => RainbowVolumes.IsRainbow(m.Name, zone));
        Check(painted || cards.Count == 0, $"{zone}: no painted rainbow drawn, {world.Rainbows.CardTriangles} triangles replaced");
        Check(world.Rainbows.Bows.Count > 0 == materials > 0, $"{materials} rainbow materials became {world.Rainbows.Bows.Count} rainbows, and {bows.Count - world.Rainbows.Bows.Count} hang in objects");
        foreach (var (bow, _) in bows)
        {
            // Draw the picture again from what was measured, and compare.
            var picture = bow.Picture;
            var path = RainbowVolumes.Trace(picture, bow.Up.Length() / (bow.Across.Length() * 2));
            int w = picture.GetWidth(), h = picture.GetHeight();
            double off = 0, worst = 0;
            int count = 0;
            for (int y = 2; y < h; y += 4)
                for (int x = 2; x < w; x += 4)
                {
                    var was = picture.GetPixel(x, y);
                    var (across, strength) = path.Find((x + .5f) / w, (y + .5f) / h);
                    var now = path.Shade(across);
                    float k = now.A * strength;
                    double d = Math.Max(Math.Abs(was.R * was.A - now.R * k), Math.Max(Math.Abs(was.G * was.A - now.G * k), Math.Abs(was.B * was.A - now.B * k)));
                    worst = Math.Max(worst, d);
                    if (was.A * Math.Max(was.R, Math.Max(was.G, was.B)) < .02f && k < .02f) continue;
                    off += d;
                    count++;
                }
            Check(count > 500 && off / count < .06, $"arc and colours match the picture: {off / count:P1} off on average, {worst:P0} at worst");
            GD.Print($"RAINBOW at {bow.Middle}, {bow.Across.Length() * 2:F1} m wide, {bow.Up.Length():F1} m high, band {path.Band * bow.Across.Length() * 2:F1} m");
        }
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase) || bows.Count == 0) return ok;

        world.Player!.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        var camera = new Camera3D { Fov = 68, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var volumes = game.GetTree().GetNodesInGroup(RainbowVolumes.Group).OfType<Node3D>().ToList();
        Check(volumes.Count == bows.Count, $"{volumes.Count} bands of light hang there");
        var gone = new ShaderMaterial { Shader = new Shader { Code = "shader_type spatial; void vertex() { POSITION = vec4(2.0, 2.0, 2.0, 1.0); }" } };
        void Show(bool paint, bool light)
        {
            foreach (var v in volumes) v.Visible = light;
            foreach (var c in cards) c.Mesh.SurfaceSetMaterial(c.Surface, paint ? c.Paint : gone);
        }
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        async Task<double> Gpu()
        {
            var times = new List<double>();
            for (int i = 0; i < 22; i++)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i >= 6) times.Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
            }
            times.Sort();
            return times[times.Count / 2];
        }
        string[] only = OS.GetEnvironment("CAMP_CHECK_RAINBOW_VIEWS").Split(',', StringSplitOptions.RemoveEmptyEntries);
        bool timing = OS.GetEnvironment("CAMP_CHECK_NO_TIMING") != "1";
        async Task Look(string name, Vector3 at, Vector3 target, bool time = false)
        {
            if (only.Length > 0 && !only.Contains(name)) return;
            camera.GlobalPosition = at;
            camera.LookAt(target, MathF.Abs((target - at).Normalized().Y) > .98f ? Vector3.Forward : Vector3.Up);
            if (painted) { Show(true, false); await capture($"rainbow-{zone}-{name}-painted", .3); }
            Show(false, true);
            await capture($"rainbow-{zone}-{name}-new", .3);
            if (!time || !timing) return;
            // In turns, so that other programs weigh on all of them equally.
            var turns = new List<(double None, double Paint, double Light)>();
            for (int turn = 0; turn < 9; turn++)
            {
                Show(false, false);
                double none = await Gpu();
                Show(true, false);
                double old = await Gpu();
                Show(false, true);
                turns.Add((none, old, await Gpu()));
            }
            double Middle(Func<(double None, double Paint, double Light), double> f) => turns.Select(f).Order().ElementAt(turns.Count / 2);
            GD.Print($"RAINBOW gpu {zone} {name} at {DisplayServer.WindowGetSize()}: whole picture {Middle(t => t.None):F2} ms, {(painted ? $"painted adds {Middle(t => t.Paint - t.None):F2}, " : "")}volumetric adds {Middle(t => t.Light - t.None):F2}");
        }
        GameClock.SkipTo(10.6);
        await Wait(1.5); // the noise builds on a thread
        foreach (var (bow, n) in bows)
        {
            Vector3 mid = bow.Middle + bow.Up * .5f, side = bow.Across.Normalized(), up = bow.Up.Normalized(), out1 = side.Cross(up);
            float half = bow.Across.Length();
            var crown = bow.At(.5f, .19f);
            // Where the owner stood for the first picture of it.
            if (zone == "poair" && n == "") await Look(n + "ground", new Vector3(67, world.Map.SampleHeight(67, -44, bow.Middle.Y) + 2.2f, -44), mid + up * half * .15f, true);
            await Look(n + "front", mid + out1 * half * 1.7f, mid, true);
            await Look(n + "back", mid - out1 * half * 1.7f, mid);
            await Look(n + "far", mid + out1 * half * 5f, mid, true);
            await Look(n + "near", crown + out1 * half * .3f - up * half * .2f, crown, true);
            await Look(n + "edge", mid + side * half * 2.2f + up * half * .2f, mid, true);
            await Look(n + "slant", mid + side * half * 1.7f + out1 * half * .6f, mid);
            await Look(n + "above", mid + up * half * 2f + out1 * half * .1f, mid);
            await Look(n + "inside", crown, bow.At(.72f, .3f), true);
            await Look(n + "foot", bow.At(.1f, .75f) + out1 * half * .4f, bow.At(.1f, .75f));
            foreach (var (name, hour) in new[] { ("dusk", 19.3), ("night", 0d) })
            {
                GameClock.SkipTo(hour);
                await Wait(1);
                await Look(n + name, mid + out1 * half * 1.7f, mid);
            }
            GameClock.SkipTo(12.5);
            Weather.Force(zone, Falling.Rain, 3);
            GameClock.SkipTo(13.5);
            await Wait(2);
            await Look(n + "storm", mid + out1 * half * 1.7f, mid);
            Weather.Release(zone);
            GameClock.SkipTo(12.6);
            await Wait(1);
            // A few seconds in a row, for a clip.
            if (OS.GetEnvironment("CAMP_CHECK_RAINBOW_CLIP") != "1") continue;
            camera.GlobalPosition = crown + out1 * half * .75f - up * half * .35f;
            camera.LookAt(crown);
            for (int i = 0; i < 60; i++) await capture($"clip-{i:00}", .05);
        }
        camera.QueueFree();
        return ok;
    }
}

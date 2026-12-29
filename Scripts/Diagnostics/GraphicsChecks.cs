using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The presets and effects of the graphics settings. CAMP_CHECK_FEEL_ONLY=graphics with --zone. With a display it takes the same
/// views with each preset: toward the sun, away from it, a fire at night and a shore. CAMP_CHECK_GRAPHICS=effects takes them
/// with each effect alone instead, and =timing measures what presets and effects cost (with CAMP_CHECK_OFFSCREEN=full and
/// --disable-vsync). CAMP_CHECK_GRAPHICS_VIEWS and _ONLY pick some by name. CAMP_CHECK_GRAPHICS_AT=name:hour,eye x,y,z,toward x,y,z;...
/// takes these views instead. CAMP_CHECK_GRAPHICS_STAGE=1 puts trees, a pond and a glowing ball into a stand-in zone.
/// </summary>
internal static class GraphicsChecks
{
    private static bool _ok;
    private static void Check(bool good, string text) { GD.Print($"GRAPHICS {(good ? "ok  " : "FAIL")} {text}"); _ok &= good; }

    private sealed record View(string Name, double Hour, Vector3 Eye, Vector3 Toward);

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        _ok = true;
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var settings = game.Settings;
        var env = world.Sky.AirForTest;
        Check(GraphicsPreset.Of(new GameSettings(false)) == GraphicsPreset.Usual, "a new player starts with a preset");
        foreach (var preset in GraphicsPreset.All)
        {
            game.Escape.PresetsForTest[preset.Name].EmitSignal(BaseButton.SignalName.Pressed);
            await Wait(.1);
            Check(GraphicsPreset.Of(settings) == preset && GraphicsPreset.Of(new GameSettings()) == preset, $"{preset.Name} counts at once and is saved");
            var e = preset.Effects;
            Check(env.GlowEnabled == e.Bloom > 0 && env.SsaoEnabled == e.ContactShading && env.SsilEnabled == e.BouncedLight && env.VolumetricFogEnabled == e.LitAir && env.AdjustmentEnabled == e.RichColors, $"{preset.Name} reaches the zone");
            Check(world.Sun.ShadowEnabled == (preset.SunShadows != SunShadows.Off) && game.GetTree().Root.Msaa3D == (preset.EdgeSmoothing == EdgeSmoothing.Finest ? Viewport.Msaa.Msaa4X : Viewport.Msaa.Disabled), $"{preset.Name} sets shadows and edges");
        }
        game.Escape.BloomForTest.Value = 0;
        await Wait(.1);
        Check(!env.GlowEnabled && GraphicsPreset.Of(settings) == null && new GameSettings().Effects == GraphicsPreset.All[3].Effects with { Bloom = 0 }, $"bloom alone can be turned off ({game.Escape.PresetNoteForTest})");
        var file = new ConfigFile();
        file.SetValue("settings", "shadows", false);
        file.Save(GameSettings.ConfigPath);
        Check(new GameSettings() is { SunShadows: SunShadows.Off } old && old.Effects == GraphicsPreset.Usual.Effects, "shadows that were off before the presets stay off");
        GraphicsPreset.Usual.ApplyTo(settings);
        settings.Save();
        settings.Apply();
        if (capture == null) return _ok;

        game.Character.DebugUnkillable = true;
        world.Player!.InputEnabled = false;
        await Wait(1);
        game.Escape.OpenOptions();
        game.Escape.SelectTab("graphics");
        if (OS.GetEnvironment("CAMP_CHECK_GRAPHICS_STAGE") != "1") await capture("graphics-settings", 1);
        game.Escape.Close();
        foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        if (!world.Sky.Mood.Indoors) Weather.Force(world.ZoneCode, Falling.Dry, 1);
        var camera = new Camera3D { Fov = 68, Far = settings.ViewDistanceMeters };
        game.AddChild(camera);
        camera.MakeCurrent();
        string mode = OS.GetEnvironment("CAMP_CHECK_GRAPHICS");
        var views = OS.GetEnvironment("CAMP_CHECK_GRAPHICS_STAGE") == "1" ? Stage(world) : OS.GetEnvironment("CAMP_CHECK_GRAPHICS_AT") is { Length: > 0 } at ? At(at) : Find(game, world);
        if (OS.GetEnvironment("CAMP_CHECK_GRAPHICS_VIEWS") is { Length: > 0 } some) views = views.Where(v => some.Split(',').Contains(v.Name)).ToList();
        var mixes = new List<(string Name, Action Use)>();
        if (mode == "effects") Effects(settings, mixes);
        else foreach (var preset in GraphicsPreset.All) mixes.Add((preset.Name, () => preset.ApplyTo(settings)));
        if (mode == "timing") Effects(settings, mixes);
        if (OS.GetEnvironment("CAMP_CHECK_GRAPHICS_ONLY") is { Length: > 0 } wanted) mixes.RemoveAll(m => !wanted.Split(',').Contains(m.Name));
        foreach (var view in views)
        {
            GameClock.SkipTo(world.Sky.Mood.Hour ?? view.Hour);
            (camera.GlobalPosition, camera.Basis) = (view.Eye, Basis.LookingAt(view.Toward, Vector3.Up));
            await Wait(1.5);
            GD.Print($"GRAPHICS {world.ZoneCode} {view.Name} at {view.Eye}, looking {view.Toward}, {GameClock.Describe()}");
            if (mode == "timing") { await Time(game, settings, $"{world.ZoneCode} {view.Name}", mixes); continue; }
            foreach (var (name, use) in mixes)
            {
                use();
                settings.TextureLook = TextureLook.Redrawn; // The pictures are about the rest, and a change takes long.
                settings.Apply();
                camera.MakeCurrent();
                camera.Far = settings.ViewDistanceMeters;
                await capture($"graphics-{world.ZoneCode}-{view.Name}-{name}", .8);
            }
        }
        return _ok;
    }

    private static List<View> At(string text) => text.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(one =>
    {
        var (name, n) = (one.Split(':')[0], one.Split(':')[1].Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray());
        var eye = new Vector3(n[1], n[2], n[3]);
        return new View(name, n[0], eye, (new Vector3(n[4], n[5], n[6]) - eye).Normalized());
    }).ToList();

    /// <summary>High without any effect, and with each one alone.</summary>
    private static void Effects(GameSettings settings, List<(string, Action)> mixes)
    {
        void Add(string name, WorldEffects effects, SunShadows sun = SunShadows.Near, EdgeSmoothing edges = EdgeSmoothing.Off) => mixes.Add((name, () =>
        {
            GraphicsPreset.Usual.ApplyTo(settings);
            (settings.Effects, settings.SunShadows, settings.EdgeSmoothing) = (effects, sun, edges);
        }));
        Add("plain", default);
        Add("bloom", new() { Bloom = 50 });
        Add("rays", new() { SunRays = 50 });
        Add("contact", new() { ContactShading = true });
        Add("bounced", new() { BouncedLight = true });
        Add("air", new() { LitAir = true });
        Add("water", new() { WaterReflections = true });
        Add("colors", new() { RichColors = true });
        Add("shadows-far", default, SunShadows.Far);
        Add("shadows-finest", default, SunShadows.Finest);
        Add("edges-fast", default, edges: EdgeSmoothing.Fast);
        Add("edges-fine", default, edges: EdgeSmoothing.Fine);
        Add("edges-finest", default, edges: EdgeSmoothing.Finest);
    }

    // In turns within one run, so that other programs weigh on all of them equally.
    private static async Task Time(GameplaySession game, GameSettings settings, string where, List<(string Name, Action Use)> mixes)
    {
        var rid = game.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(rid, true);
        var taken = mixes.Select(_ => new List<double>()).ToArray();
        settings.VSync = false; // An idle graphics card slows its clock, and the times grow.
        for (int turn = 0; turn < 3; turn++)
            for (int m = 0; m < mixes.Count; m++)
            {
                mixes[m].Use();
                settings.TextureLook = TextureLook.Redrawn;
                settings.Apply();
                if (game.GetViewport().GetCamera3D() is { } camera) camera.Far = settings.ViewDistanceMeters;
                // The shadows of fires fade in.
                await game.ToSignal(game.GetTree().CreateTimer(.9), SceneTreeTimer.SignalName.Timeout);
                var times = new List<double>();
                for (int i = 0; i < 40; i++)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    times.Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                }
                times.Sort();
                taken[m].Add(times[2]); // among the fastest, since other programs only ever make a frame slower
            }
        double Middle(int m) => taken[m].Order().ElementAt(taken[m].Count / 2);
        double plain = Middle(mixes.FindIndex(m => m.Name == "plain"));
        for (int m = 0; m < mixes.Count; m++) GD.Print($"GRAPHICS gpu {where} at {DisplayServer.WindowGetSize()}: {mixes[m].Name} {Middle(m):F2} ms ({Middle(m) - plain:+0.00;-0.00})");
    }

    private static List<View> Find(GameplaySession game, WorldSession world)
    {
        var views = new List<View>();
        var space = game.GetViewport().World3D.DirectSpaceState;
        float Free(Vector3 eye, Vector3 way, float far = 150f) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(eye, eye + way * far, 1)) is { Count: > 0 } hit ? ((Vector3)hit["position"]).DistanceTo(eye) : far;
        var stands = game.Combat.Mobs.Select(m => new Vector3(m.X, m.Y, m.Z)).Append(world.PlayerSpawn).ToArray();
        var ways = Enumerable.Range(0, 24).Select(i => Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Pi / 12)).ToArray();
        var mood = world.Sky.Mood;
        if (!mood.Indoors)
        {
            // Toward the sun, where something stands before it, but not much.
            const double late = 17.6;
            var sun = SkyLook.Of(mood, (float)late, default).ToSun;
            var side = sun.Cross(Vector3.Up).Normalized();
            float Half(Vector3 eye)
            {
                if (Free(eye, sun, 60f) < 6f) return 9f;
                int shut = 0;
                for (int x = -4; x <= 4; x++) for (int y = -3; y <= 2; y++) if (Free(eye, (sun + side * x * .07f + Vector3.Up * y * .07f).Normalized(), 200f) < 200f) shut++;
                return Mathf.Abs(shut / 54f - .45f);
            }
            var spots = stands.Take(150).SelectMany(p => new[] { Vector3.Zero, Vector3.Right * 9, Vector3.Left * 9, Vector3.Back * 9, Vector3.Forward * 9 }.Select(o => p + o + Vector3.Up * 2f)).ToArray();
            var best = spots.MinBy(Half);
            var level = (sun with { Y = 0 }).Normalized();
            views.Add(new("sun", late, best, (sun + level * .5f - Vector3.Up * .12f).Normalized()));
            var wide = spots.MaxBy(p => ways.Sum(w => Mathf.Min(Free(p, w), 80f)) + 20 * stands.Count(o => o.DistanceTo(p) is > 4 and < 40));
            var long_ = ways.MaxBy(w => Free(wide, w) - 40f * w.Dot(level));
            views.Add(new("open", 11, wide, (long_ - Vector3.Up * .08f).Normalized()));
        }
        else
        {
            var wide = stands.Take(200).Select(p => p + Vector3.Up * 2f).MaxBy(p => ways.Max(w => Mathf.Min(Free(p, w), 60f)) + 4 * stands.Count(o => o.DistanceTo(p) is > 4 and < 25));
            views.Add(new("open", 11, wide, (ways.MaxBy(w => Free(wide, w)) - Vector3.Up * .08f).Normalized()));
        }
        var flames = world.Fire.Flames.Count > 0 ? world.Fire.Flames : world.Fire.Lamps;
        if (flames.Count > 0)
        {
            var spot = flames.MaxBy(f => flames.Count(g => g.Base.DistanceTo(f.Base) < 25) + 3 * stands.Count(n => n.DistanceTo(f.Base) < 20)).Base + Vector3.Up * .8f;
            var away = ways.MaxBy(w => Mathf.Min(Free(spot + w * .7f, w, 10f), 8f));
            float far = Mathf.Min(Free(spot + away * .7f, away, 10f) * .85f, 7f) + .7f;
            views.Add(new("fire", 0, spot + away * far + Vector3.Up * .6f, (-away * far - Vector3.Up * .7f).Normalized()));
        }
        if (world.Water is { HasWater: true } water)
        {
            // Low above the water, toward the highest shore.
            var dice = new Random(5);
            float reach = 0; Vector3 from = default, to = default;
            foreach (var p in stands.Take(200))
                for (int i = 0; i < 40; i++)
                {
                    var at = p + new Vector3(dice.NextSingle() - .5f, 0, dice.NextSingle() - .5f) * 120f;
                    float top = float.NaN;
                    for (float y = 6f; y > -12f; y -= .5f) if (water.Contains(at + Vector3.Up * y)) { top = at.Y + y; break; }
                    if (float.IsNaN(top) || water.Contains(at with { Y = top + 6f })) continue;
                    var eye = at with { Y = top + 2f };
                    foreach (var w in ways.Where((_, k) => k % 3 == 0))
                    {
                        float d = Free(eye, w, 70f);
                        if (d is < 12f or >= 70f) continue;
                        float score = Free(eye, (w * d + Vector3.Up * 7f).Normalized(), 70f) < 70f ? 30f - Mathf.Abs(d - 25f) : 1f;
                        if (score > reach) (reach, from, to) = (score, eye, w);
                    }
                }
            if (reach > 0) views.Add(new("shore", 15, from, (to - Vector3.Up * .12f).Normalized()));
        }
        return views;
    }

    /// <summary>Something to look at where no EverQuest files are.</summary>
    private static List<View> Stage(WorldSession world)
    {
        var at = world.PlayerSpawn + Vector3.Up * 30f;
        var root = new Node3D { Position = at };
        world.WorldRoot.AddChild(root);
        void Put(Mesh mesh, Vector3 place, Material look) => root.AddChild(new MeshInstance3D { Mesh = mesh, Position = place, MaterialOverride = look });
        StandardMaterial3D Paint(string color) => new() { AlbedoColor = new Color(color), Roughness = 1f };
        Put(new BoxMesh { Size = new Vector3(160, 1, 160) }, new Vector3(0, -2.5f, 0), Paint("4c6a33"));
        var water = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/water.gdshader") };
        foreach (var (name, seed) in new[] { ("ripple_a", 11), ("ripple_b", 23) })
            water.SetShaderParameter(name, new NoiseTexture2D { Width = 256, Height = 256, Seamless = true, AsNormalMap = true, BumpStrength = 6f, GenerateMipmaps = true, Noise = new FastNoiseLite { Seed = seed, Frequency = .02f } });
        water.SetShaderParameter("foam_tex", WaterSurface.Foam);
        Put(new PlaneMesh { Size = new Vector2(44, 30) }, new Vector3(0, -1.4f, 0), water);
        foreach (int side in new[] { -1, 1 }) { Put(new BoxMesh { Size = new Vector3(160, 2, 40) }, new Vector3(0, -1.1f, side * 35), Paint("5d7a3c")); Put(new BoxMesh { Size = new Vector3(40, 2, 160) }, new Vector3(side * 42, -1.1f, 0), Paint("5d7a3c")); }
        var dice = new Random(4);
        for (int i = 0; i < 46; i++)
        {
            float turn = dice.NextSingle() * Mathf.Tau, far = 26 + dice.NextSingle() * 32;
            var foot = new Vector3(Mathf.Cos(turn) * far, 0, Mathf.Sin(turn) * far);
            Put(new CylinderMesh { TopRadius = .25f, BottomRadius = .4f, Height = 9 }, foot + Vector3.Up * 4, Paint("5b4632"));
            for (int k = 0; k < 9; k++) Put(new SphereMesh { Radius = .9f, Height = 1.6f }, foot + new Vector3(dice.NextSingle() * 5 - 2.5f, 6 + dice.NextSingle() * 4, dice.NextSingle() * 5 - 2.5f), Paint("2f5a25"));
        }
        Put(new BoxMesh { Size = new Vector3(8, 6, 5) }, new Vector3(6, 2.5f, -22), Paint("b8b2a4"));
        Put(new SphereMesh { Radius = .35f, Height = .7f }, new Vector3(-3, 1.6f, -19), new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = new Color(4f, 1.6f, .5f) });
        root.AddChild(new OmniLight3D { Position = new Vector3(-3, 1.6f, -18.4f), LightColor = new Color(1f, .6f, .3f), LightEnergy = 2.5f, OmniRange = 12 });
        var sun = SkyLook.Of(world.Sky.Mood, 18.6f, default).ToSun;
        var level = (sun with { Y = 0 }).Normalized();
        // A cliff that reaches out of the picture, and trees close before the sun.
        Put(new BoxMesh { Size = new Vector3(14, 40, 6) }, new Vector3(-17, 18, -24), Paint("8a7a66"));
        var across = level.Cross(Vector3.Up);
        for (int i = -5; i <= 5; i++) Put(new CylinderMesh { TopRadius = .3f, BottomRadius = .5f, Height = 40 }, level * (8 + 3 * (i & 1)) + across * i * 1.7f + Vector3.Up * 10, Paint("5b4632"));
        return
        [
            new("sun", 18.6, at - level * 14 + Vector3.Up * 1.5f, (sun + level * .5f - Vector3.Up * .1f).Normalized()),
            new("open", 12, at + new Vector3(0, 1.5f, 17), new Vector3(0, -.06f, -1).Normalized()),
            new("fire", 0, at + new Vector3(-3, 2f, -8), new Vector3(.1f, -.05f, -1).Normalized()),
        ];
    }
}

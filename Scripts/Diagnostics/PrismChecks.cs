using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Pictures of the prismatic breastplates and of a prismatic player. CAMP_CHECK_LOOKS=prism. CAMP_CHECK_PRISM takes some of
/// "sheet", "races", "turn0", "turn1" and "body", the last two for the races in CAMP_CHECK_PRISM_RACES; the last three save frames, to be run with --fixed-fps 12.
/// </summary>
internal sealed class PrismChecks(Node parent, string root, Func<string, double, Task>? capture)
{
    /// <summary>EverQuest's material under each style.</summary>
    private static readonly int[] Under = { 3, 2, 19, 3, 18, 20, 22, 21, 17, 1 };

    private const string Races = "hum huf bam baf erm erf elm elf him hif dam daf ham haf dwm dwf trm trf ogm ogf hom hof gnm gnf ikm ikf kem kef";

    internal async Task<bool> Run()
    {
        if (capture == null) return true;
        string what = OS.GetEnvironment("CAMP_CHECK_PRISM") is { Length: > 0 } given ? given : "sheet";
        if (what.Contains("sheet"))
            foreach (float side in new[] { -65f, 100f })
                for (int row = 0; row < 2; row++)
                {
                    var (stage, _) = Row(side, row);
                    await capture($"prism-{(side < 0 ? "front" : "back")}-{row}", 1.2);
                    stage.QueueFree();
                }
        if (what.Contains("races"))
            foreach (string race in (OS.GetEnvironment("CAMP_CHECK_PRISM_RACES") is { Length: > 0 } some ? some : Races).Split(' '))
                foreach (float side in new[] { -65f, 115f })
                {
                    var stage = new Node3D();
                    var kept = new List<ShaderMaterial>();
                    for (int i = 0; i < 11; i++)
                    {
                        // The last one shows the effect, over the third breastplate.
                        var one = Man(Under[i < 10 ? i : 2], i < 10 ? i + 1 : 3, "p01", race);
                        stage.AddChild(Even(one, side, i * 1.18f, out _));
                        if (i == 10) kept = Crystal(one);
                    }
                    EquipmentLookChecks.Stage(parent, stage, 2.35f, new Vector3(5.9f, .98f, 20));
                    Mood(stage, .55f);
                    await capture($"prism-race-{race}-{(side < 0 ? "front" : "back")}", 1.0);
                    GD.Print($"PRISM {race}: {kept.Count} changed surfaces");
                    stage.QueueFree();
                }
        for (int row = 0; row < 2; row++)
        {
            if (!what.Contains("turn" + row)) continue;
            var (stage, holders) = Row(-65, row);
            await Clip("turn" + row, 72, i => { foreach (var h in holders) h.RotationDegrees = new Vector3(0, -65 + i * 5, 0); });
            stage.QueueFree();
        }
        if (what.Contains("shadow")) await Running();
        if (what.Contains("body")) await Turning((OS.GetEnvironment("CAMP_CHECK_PRISM_RACES") is { Length: > 0 } few ? few : "hum").Split(' '));
        return true;
    }

    private Node3D Man(int look, int style, string clip, string race = "hum")
    {
        var scene = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, race)!.ModelPath, 0, race, null, out _, animations: ["p01", "o01", clip])!;
        // The rest of the suit is dull steel, so that the breastplate can be judged.
        ItemDef Piece(EquipSlot slot, int material, string tint, int prism = 0) => new() { Slot = slot, Name = "test", ArmorVisual = new ArmorVisualDef { Look = material, TintHex = tint, Prism = prism } };
        new ArmorTextures().Apply(scene, slot => slot switch
        {
            EquipSlot.Chest => Piece(slot, look, "#FFFFFF", style),
            EquipSlot.Arms or EquipSlot.Wrist1 or EquipSlot.Hands or EquipSlot.Legs or EquipSlot.Feet => Piece(slot, 3, "#77777F"),
            _ => null,
        }, 0);
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(scene))
        {
            if (mesh.Mesh == null || mesh.Skin == null) continue;
            var over = Enumerable.Range(0, mesh.Mesh.GetSurfaceCount()).Select(mesh.GetSurfaceOverrideMaterial).ToArray();
            mesh.Mesh = BodyNormals.Of(mesh.Mesh);
            for (int i = 0; i < over.Length; i++) mesh.SetSurfaceOverrideMaterial(i, over[i]);
        }
        var player = NearMobTemplate.FindFirst<AnimationPlayer>(scene)!;
        player.Play(player.GetAnimationList().First(c => c.StartsWith(clip, StringComparison.OrdinalIgnoreCase)));
        return scene;
    }

    private (Node3D, List<Node3D>) Row(float side, int row)
    {
        var stage = new Node3D();
        var holders = new List<Node3D>();
        for (int i = row * 5; i < row * 5 + 5; i++)
        {
            var holder = new Node3D { Scale = Vector3.One * .5f, RotationDegrees = new Vector3(0, side, 0), Position = new Vector3(i % 5 * 1.3f, 0, 0) };
            holder.AddChild(Man(Under[i], i + 1, "p01"));
            stage.AddChild(holder);
            holders.Add(holder);
        }
        EquipmentLookChecks.Stage(parent, stage, 2.72f, new Vector3(2.6f, .45f, 20));
        Mood(stage, .55f);
        return (stage, holders);
    }

    private static void Mood(Node3D stage, float ambient)
    {
        var environment = stage.GetChildren().OfType<WorldEnvironment>().First().Environment;
        environment.BackgroundColor = new Color(.085f, .09f, .11f);
        environment.AmbientLightEnergy = ambient;
        environment.TonemapMode = Godot.Environment.ToneMapper.Aces;
        environment.GlowEnabled = true;
        environment.GlowIntensity = .5f;
        environment.GlowBloom = .02f;
    }

    /// <summary>Every race at the same height, feet on the ground, so that small ones can be judged as well.</summary>
    private static Node3D Even(Node3D one, float side, float x, out float scale)
    {
        var box = EqWeaponModels.MeasureBounds(one);
        scale = 1.8f / box.Size.Y;
        var holder = new Node3D { Scale = Vector3.One * scale, RotationDegrees = new Vector3(0, side, 0), Position = new Vector3(x, -box.Position.Y * scale, 0) };
        holder.AddChild(one);
        return holder;
    }

    /// <summary>Turns all that somebody is and wears to crystal.</summary>
    private static List<ShaderMaterial> Crystal(Node3D one)
    {
        var looks = new List<ShaderMaterial>();
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(one))
            for (int i = 0; mesh.Mesh != null && i < mesh.Mesh.GetSurfaceCount(); i++)
            {
                var own = mesh.GetActiveMaterial(i);
                var body = own is BaseMaterial3D b && b.AlbedoColor.A > 0 ? PrismLook.Body(b) : null;
                if (own is ShaderMaterial s) { body = FireVolumes.Material("prism_body"); body.SetShaderParameter("skin", s.GetShaderParameter("skin")); }
                if (body == null) continue;
                var box = mesh.GetAabb();
                body.SetShaderParameter("foot", box.Position.Y);
                body.SetShaderParameter("tall", box.Size.Y);
                mesh.SetSurfaceOverrideMaterial(i, body);
                looks.Add(body);
            }
        return looks;
    }

    /// <summary>The effect from start to end: the light sweeps up them, stays with its ice crystals in the air, and goes.</summary>
    private async Task Turning(string[] races)
    {
        var stage = new Node3D();
        var holders = new List<Node3D>();
        var looks = new List<ShaderMaterial>();
        for (int i = 0; i < races.Length; i++)
        {
            var one = Man(Under[2], 3, "p01", races[i]);
            var holder = Even(one, -65, i * 2.2f, out _);
            stage.AddChild(holder);
            holders.Add(holder);
            looks.AddRange(Crystal(one));
            foreach (var part in PrismLook.Air(1.8f, out var air)) { part.Position += new Vector3(i * 2.2f, 0, 0); stage.AddChild(part); looks.AddRange(air); }
        }
        EquipmentLookChecks.Stage(parent, stage, 2.6f, new Vector3((races.Length - 1) * 1.1f, 1.0f, 20));
        Mood(stage, .5f);
        await Clip("body", 96, i =>
        {
            float amount = i < 6 ? 0 : i < 24 ? (i - 6) / 18f : i < 84 ? 1 : MathF.Max(0, 1 - (i - 84) / 10f);
            foreach (var look in looks) look.SetShaderParameter("amount", amount);
            foreach (var holder in holders) holder.RotationDegrees = new Vector3(0, -65 + i * 360f / 96f, 0);
        });
        stage.QueueFree();
    }

    /// <summary>Running a circle over open ground in the afternoon, with Kerafyrm's shadow and prismatic footprints.</summary>
    private async Task Running()
    {
        const int Frames = 120;
        const float Fps = 15, Radius = 6.4f;
        bool night = OS.GetEnvironment("CAMP_CHECK_PRISM_NIGHT") == "1";
        var stage = new Node3D();
        parent.AddChild(stage);
        stage.AddChild(new WorldEnvironment { Environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = night ? new Color(.02f, .03f, .06f) : new Color(.55f, .70f, .88f), AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(.62f, .74f, 1f), AmbientLightEnergy = night ? .20f : .38f, TonemapMode = Godot.Environment.ToneMapper.Aces, GlowEnabled = true, GlowIntensity = .4f, GlowBloom = .01f,
            FogEnabled = true, FogLightColor = night ? new Color(.02f, .03f, .06f) : new Color(.55f, .70f, .88f), FogDensity = .003f,
        } });
        var sun = new DirectionalLight3D { RotationDegrees = new Vector3(-42, 28, 0), LightEnergy = night ? .32f : 1.9f, LightColor = night ? new Color(.6f, .7f, 1f) : new Color(1, .94f, .82f) };
        WorldEffects.Shade(sun, SunShadows.Far);
        sun.DirectionalShadowMaxDistance = 60;
        stage.AddChild(sun);
        var ground = new MeshInstance3D { Mesh = Meadow(), MaterialOverride = Grass() };
        stage.AddChild(ground);
        foreach (var (x, z, big) in new[] { (-10f, -9f, 1.1f), (11f, -7f, .8f), (3f, -14f, 1.6f), (-13f, 4f, .7f), (9f, 10f, .6f) })
            stage.AddChild(new MeshInstance3D { Mesh = new SphereMesh { Radius = big, Height = big * 1.3f, RadialSegments = 9, Rings = 5 }, Position = new Vector3(x, Height(x, z) + big * .2f, z), RotationDegrees = new Vector3(8, x * 40, 5), MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(.42f, .40f, .37f), Roughness = 1 } });

        var one = Man(Under[2], 3, "l02");
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(one)) mesh.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        var holder = Even(one, 0, 0, out _);
        float lift = holder.Position.Y;
        var player = new Node3D();
        player.AddChild(holder);
        stage.AddChild(player);
        var looks = Crystal(one);
        foreach (var part in PrismLook.Air(1.8f, out var air)) { player.AddChild(part); looks.AddRange(air); }
        foreach (var look in looks) look.SetShaderParameter("amount", 1f);
        var shadow = PrismShadow.Of(root);
        if (shadow == null) { GD.PushError("PRISM no Kerafyrm"); return; }
        stage.AddChild(shadow);
        var camera = new Camera3D { Fov = 50 };
        stage.AddChild(camera);
        camera.MakeCurrent();
        var step = FireVolumes.Material("prism_step");
        var prints = new List<(MeshInstance3D Quad, float Born)>();
        var away = -sun.Basis.Z with { Y = 0 };
        float turn = MathF.Tau / Frames, last = -1000;
        (Vector3 At, Vector3 Way) Spot(float frame)
        {
            float a = frame * turn;
            var at = new Vector3(MathF.Cos(a) * Radius, 0, MathF.Sin(a) * Radius);
            at.Y = Height(at.X, at.Z);
            return (at, new Vector3(-MathF.Sin(a), 0, MathF.Cos(a)));
        }
        const int Lead = 90; // so that the first frame already has all footprints and the clip closes
        int foot = 0;
        await Clip(night ? "shadow-night" : "shadow", Frames, i =>
        {
            for (int f = last < -Lead ? -Lead : (int)last + 1; f <= i; f++)
            {
                if (f - last < 5) continue;
                last = f;
                var (at, way) = Spot(f);
                var side = way.Cross(Vector3.Up);
                var spot = at + side * (foot++ % 2 == 0 ? .13f : -.13f);
                spot.Y = Height(spot.X, spot.Z) + .03f;
                var up = new Vector3(Height(spot.X - .1f, spot.Z) - Height(spot.X + .1f, spot.Z), .2f, Height(spot.X, spot.Z - .1f) - Height(spot.X, spot.Z + .1f)).Normalized();
                var quad = new MeshInstance3D { Mesh = new PlaneMesh { Size = new Vector2(2, 2) }, MaterialOverride = step, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
                quad.Transform = new Transform3D(Basis.LookingAt((way - up * way.Dot(up)).Normalized(), up).Scaled(Vector3.One * .36f), spot);
                stage.AddChild(quad);
                quad.SetInstanceShaderParameter("dice", foot * .377f % 1f);
                prints.Add((quad, f / Fps));
            }
            foreach (var (quad, born) in prints) quad.SetInstanceShaderParameter("age", i / Fps - born);
            var (now, ahead) = Spot(i);
            player.Position = now;
            // The model looks along +X.
            holder.Basis = new Basis(ahead, Vector3.Up, ahead.Cross(Vector3.Up)).Scaled(holder.Scale);
            holder.Position = new Vector3(0, lift, 0);
            shadow.Position = now;
            shadow.Move(1 / Fps, away, Radius * turn * Fps, turn * Fps * 0.6f, 1, night ? 0 : 1);
            var eye = now * .62f + new Vector3(-1.2f, 4.6f, 6.6f);
            camera.LookAtFromPosition(eye, now * .86f + new Vector3(-.5f, .3f, -.3f), Vector3.Up);
        }, warm: 4);
        stage.QueueFree();
    }

    private static float Height(float x, float z) => .35f * MathF.Sin(x * .22f + 1) * MathF.Cos(z * .19f) + .10f * MathF.Sin(x * .6f + z * .45f);

    private static ArrayMesh Meadow()
    {
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        const int Half = 60;
        for (int x = -Half; x < Half; x++)
            for (int z = -Half; z < Half; z++)
                foreach (var (dx, dz) in new[] { (0, 0), (1, 0), (0, 1), (1, 0), (1, 1), (0, 1) })
                    tool.AddVertex(new Vector3(x + dx, Height(x + dx, z + dz), z + dz));
        tool.Index();
        tool.GenerateNormals();
        return tool.Commit();
    }

    private static Material Grass()
    {
        Texture2D Clouds(float often, int seed, Color low, Color middle, Color high) => new NoiseTexture2D
        {
            Width = 512, Height = 512, Seamless = true, GenerateMipmaps = true, Noise = new FastNoiseLite { Frequency = often, Seed = seed, FractalOctaves = 8, FractalGain = .72f },
            ColorRamp = new Gradient { Offsets = [.25f, .5f, .75f], Colors = [low, middle, high] },
        };
        return new StandardMaterial3D
        {
            AlbedoTexture = Clouds(.012f, 3, new Color(.17f, .22f, .08f), new Color(.24f, .30f, .11f), new Color(.34f, .36f, .17f)), Uv1Triplanar = true, Uv1WorldTriplanar = true, Uv1Scale = Vector3.One * .16f, Roughness = 1,
            TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic,
        };
    }

    private async Task Clip(string name, int frames, Action<int> step, int warm = 0)
    {
        string folder = ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/prism-{name}");
        System.IO.Directory.CreateDirectory(folder);
        int every = OS.GetEnvironment("CAMP_CHECK_PRISM_QUICK") == "1" ? frames / 4 : 1;
        for (int i = -warm; i < frames; i++)
        {
            if (i >= 0 && i % every != 0) continue;
            step(Math.Max(i, 0));
            await parent.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            if (i < 0) continue;
            using var image = parent.GetViewport().GetTexture().GetImage();
            image.SaveJpg(System.IO.Path.Combine(folder, $"{i:D3}.jpg"), .95f);
        }
    }
}

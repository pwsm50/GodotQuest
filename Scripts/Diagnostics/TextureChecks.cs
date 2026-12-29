using CampCheck.Shared;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The ways to draw EverQuest's pictures. CAMP_CHECK_FEEL_ONLY=textures with --zone. With a display it changes the look during
/// the game, measures, and takes a picture of a face in each look. CAMP_CHECK_TEXTURE_RACE picks another model than gnm.
/// </summary>
internal static class TextureChecks
{
    private static bool _ok;
    private static void Check(bool good, string text) { GD.Print($"TEXTURE {(good ? "ok  " : "FAIL")} {text}"); _ok &= good; }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        _ok = true;
        Rules();
        Check(new GameSettings(false).TextureLook == TextureLook.Redrawn, "nothing is pixelated at first");
        var list = game.Escape.TexturesForTest;
        Check(list.ItemCount == Enum.GetValues<TextureLook>().Length, "the settings list every look");
        list.EmitSignal(OptionButton.SignalName.ItemSelected, (int)TextureLook.Soft);
        Check(game.Settings.TextureLook == TextureLook.Soft && new GameSettings().TextureLook == TextureLook.Soft && WorldTextures.Look == TextureLook.Soft, "a choice counts at once and is saved");
        list.EmitSignal(OptionButton.SignalName.ItemSelected, (int)TextureLook.Redrawn);
        var worn = NearMobTemplate.FindAll<MeshInstance3D>(world.Player!).Where(m => m.Mesh != null).SelectMany(m => Enumerable.Range(0, m.Mesh.GetSurfaceCount()).Select(m.GetActiveMaterial)).OfType<BaseMaterial3D>().Where(m => m.AlbedoTexture != null).ToArray();
        Check(!worn.Any(m => m.TextureFilter is BaseMaterial3D.TextureFilterEnum.Nearest or BaseMaterial3D.TextureFilterEnum.NearestWithMipmaps), $"none of the player's {worn.Length} materials shows bare pixels");
        if (capture == null)
        {
            Check(WorldTextures.Pending == 0, "without a display nothing is enlarged");
            return _ok;
        }
        // Leaves the game at once, with the work of the threads unfinished, or done.
        if (OS.GetEnvironment("CAMP_CHECK_TEXTURE_LEAVE") is { Length: > 0 } leave)
        {
            if (leave != "busy") await Settled(game);
            GD.Print($"TEXTURE leaving with {WorldTextures.Pending} pictures to go");
            return _ok;
        }
        await Settled(game);
        game.Escape.OpenOptions();
        game.Escape.SelectTab("graphics");
        await capture("textures-settings", 1);
        game.Escape.Close();
        foreach (var look in new[] { TextureLook.Pixels, TextureLook.Smooth, TextureLook.Soft, TextureLook.Crisp, TextureLook.Redrawn })
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            game.Settings.TextureLook = look;
            game.Settings.Apply();
            double worst = await Settled(game);
            GD.Print($"TEXTURE time {look}: {clock.ElapsedMilliseconds} ms until all is changed, longest frame {worst:0} ms, texture memory {RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TextureMemUsed) / 1048576} MB");
            var view = game.GetViewport().GetViewportRid();
            RenderingServer.ViewportSetMeasureRenderTime(view, true);
            var frames = new List<double>();
            double gpu = 0;
            for (ulong last = Time.GetTicksUsec(), end = last + 5_000_000; last < end;)
            {
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                ulong now = Time.GetTicksUsec();
                frames.Add((now - last) / 1000.0);
                gpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(view);
                last = now;
            }
            frames.Sort();
            GD.Print($"TEXTURE speed {look}: median frame {frames[frames.Count / 2]:0.0} ms, slowest of 100 {frames[frames.Count * 99 / 100]:0.0} ms, graphics card {gpu / frames.Count:0.0} ms");
            await capture($"textures-world-{look}", .3);
        }
        await Faces(game, world.AssetsRoot, capture);
        return _ok;
    }

    private static async Task<double> Settled(Node node)
    {
        double worst = 0;
        ulong last = Time.GetTicksUsec(), start = last;
        for (int quiet = 0; quiet < 5; )
        {
            await node.ToSignal(node.GetTree(), SceneTree.SignalName.ProcessFrame);
            ulong now = Time.GetTicksUsec();
            (worst, last) = (Math.Max(worst, (now - last) / 1000.0), now);
            quiet = WorldTextures.Pending == 0 ? quiet + 1 : 0;
            if (now - start > 240_000_000) { Check(false, $"{WorldTextures.Pending} pictures are still not changed"); break; }
        }
        return worst;
    }

    private static async Task Faces(GameplaySession game, string root, Func<string, double, Task> capture)
    {
        string code = OS.GetEnvironment("CAMP_CHECK_TEXTURE_RACE") is { Length: 3 } wanted ? wanted : "gnm";
        if (EqRaceModels.Resolve(root, code, _ => { }) is not { } info || EqGltfLoader.LoadScene(info.ModelPath, 0, code, _ => { }, out _, animations: ["p01"]) is not { } body)
        {
            GD.Print($"TEXTURE no model of {code} here, so no pictures of a face");
            return;
        }
        var cap = ItemDatabase.All.FirstOrDefault(i => EquipmentVisualResolver.ResolveArmorVisual(EquipSlot.Head, i) is { OlderLook: 1 });
        var view = new SubViewport { Size = new Vector2I(960, 960), OwnWorld3D = true, Msaa3D = Viewport.Msaa.Msaa4X, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
        var layer = new CanvasLayer { Layer = 120 };
        layer.AddChild(new TextureRect { Texture = view.GetTexture(), Position = new Vector2(40, 40) });
        game.AddChild(view);
        game.AddChild(layer);
        view.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("20242e"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = .75f } });
        view.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-28f, 62f, 0f), LightEnergy = .8f });
        view.AddChild(body);
        foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(body))
            if (player.GetAnimationList().FirstOrDefault(n => n != "RESET") is { } pose) { player.Play(pose); player.Seek(0, true); player.Pause(); }
        new ArmorTextures().Apply(body, slot => slot == EquipSlot.Head ? cap : null, 0);
        var head = FaceGallery.Head(body);
        float size = Math.Max(head.Size.Y, head.Size.Z);
        var camera = new Camera3D { Fov = 24f };
        view.AddChild(camera);
        camera.LookAtFromPosition(head.GetCenter() + new Vector3(1f, .04f, .12f).Normalized() * size * 2.9f, head.GetCenter(), Vector3.Up);
        (camera.Near, camera.Far) = (size * .3f, size * 20f);
        foreach (var look in Enum.GetValues<TextureLook>())
        {
            WorldTextures.Look = look;
            await Settled(game);
            await capture($"textures-face-{look}", .2);
            view.GetTexture().GetImage().SavePng(ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/textures-closeup-{look}.png"));
            var sizes = WorldTextures.SizesForTest(body);
            GD.Print($"TEXTURE {look}: pictures on the body are {string.Join(", ", sizes.Distinct())}");
            Check(look == TextureLook.Smooth ? sizes.All(s => s.X <= 256) : sizes.Any(s => s.X >= 256), $"{look} reaches the body");
        }
        WorldTextures.Look = game.Settings.TextureLook;
        layer.QueueFree();
        view.QueueFree();
    }

    private static void Rules()
    {
        // A disc on magenta that is see-through, as leaves are.
        const int side = 32;
        var leaf = new byte[side * side * 4];
        for (int i = 0; i < side * side; i++)
        {
            bool inside = new Vector2(i % side - 15.5f, i / side - 15.5f).Length() < 11;
            (leaf[i * 4], leaf[i * 4 + 1], leaf[i * 4 + 2], leaf[i * 4 + 3]) = inside ? ((byte)40, (byte)120, (byte)30, (byte)255) : ((byte)255, (byte)0, (byte)255, (byte)0);
        }
        // Stripes that go on from the right edge to the left one.
        var stripes = new byte[side * side * 4];
        for (int i = 0; i < side * side; i++)
        {
            byte light = (byte)(128 + 100 * Math.Sin(i % side * Math.Tau / 8));
            (stripes[i * 4], stripes[i * 4 + 1], stripes[i * 4 + 2], stripes[i * 4 + 3]) = (light, light, light, 255);
        }
        foreach (var look in Enum.GetValues<TextureLook>())
        {
            int k = TextureScaler.Factor(side, side, look), wide = side * k;
            if (k == 1) { Check(look == TextureLook.Smooth, $"{look} leaves pictures as they are"); continue; }
            byte[] big = TextureScaler.Enlarge(leaf, side, side, k, look);
            int shown = 0, rim = 0;
            for (int i = 0; i < big.Length; i += 4)
                if (big[i + 3] >= 128) { shown++; if (big[i] > 70) rim++; }
            float share = shown / (float)(wide * wide), before = MathF.PI * 121 / (side * side);
            Check(big.Length == wide * wide * 4 && rim == 0 && MathF.Abs(share - before) < .02f, $"{look}: cutouts keep their shape ({share:P0} of {before:P0}) without a rim of the hidden color ({rim})");
            big = TextureScaler.Enlarge(stripes, side, side, k, look);
            int Step(int a, int b) => Math.Abs(big[(wide * wide / 2 + a) * 4] - big[(wide * wide / 2 + b) * 4]);
            int most = Enumerable.Range(0, wide - 1).Max(x => Step(x, x + 1));
            Check(Step(0, wide - 1) <= most + 1, $"{look}: a picture that repeats has no seam");
            Check(look == TextureLook.Pixels ? Step(k - 1, k) > 40 : most < 60, $"{look}: neighbors differ by {most} at most");
        }
        Check(TextureScaler.Factor(512, 512, TextureLook.Redrawn) == 1 && TextureScaler.Factor(256, 128, TextureLook.Redrawn) == 2, "large pictures do not grow further");
        CheckEdges();
    }

    /// <summary>Grass that turns into sand toward the bottom, on triangles that show it once, several times along the shore, and all over.</summary>
    private static void CheckEdges()
    {
        const int side = 64;
        var shore = new byte[side * side * 4];
        for (int i = 0; i < side * side; i++)
            (shore[i * 4], shore[i * 4 + 1], shore[i * 4 + 2], shore[i * 4 + 3]) = i / side < side / 2 ? ((byte)40, (byte)90, (byte)30, (byte)255) : ((byte)220, (byte)190, (byte)120, (byte)255);
        var image = Image.CreateFromData(side, side, false, Image.Format.Rgba8, shore);
        var texture = ImageTexture.CreateFromImage(image);
        TileEdges.Note(texture, image);
        var materials = new List<Material> { new StandardMaterial3D { AlbedoTexture = texture } };
        float[] uvs = [3, -2, 4, -2, 3, -1, /* along the shore */ 0, 5, 3, 5, 0, 6, /* all over */ 0, 0, 3, 0, 0, 3];
        var surface = new MeshSurfaceData { Positions = Enumerable.Range(0, 27).Select(i => (float)i).ToArray(), Normals = new float[27], Uvs = uvs, Indices = [.. Enumerable.Range(0, 9)] };
        var parts = TileEdges.Split(surface, materials, []).ToList();
        Check(parts.Sum(p => p.TriangleCount) == 3 && parts.Count == 3 && materials.Count == 2, "a picture that ends: every triangle stays, in three groups");
        var once = parts.Single(p => p.MaterialId == 1);
        Check(!((StandardMaterial3D)materials[1]).TextureRepeat && once.Uvs.SequenceEqual(new float[] { 0, 0, 1, 0, 0, 1 }) && once.Positions.SequenceEqual(surface.Positions[..9]), "ground that shows it once ends at its edge");
        var along = parts.Single(p => p.MaterialId == 0 && p.Uvs[1] > 0);
        Check(along.Uvs[0] == 0 && along.Uvs[1] is > 0 and < .02f && along.Uvs[5] is < 1 and > .98f, "along a shore the corners stay inside the picture");
    }
}

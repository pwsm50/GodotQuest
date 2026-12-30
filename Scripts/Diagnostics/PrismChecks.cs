using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Pictures of the prismatic breastplates and of a prismatic player. CAMP_CHECK_LOOKS=prism. CAMP_CHECK_PRISM takes some of
/// "sheet", "turn0", "turn1", "body0" and "body1"; the last three save frames, to be run with --fixed-fps 12.
/// </summary>
internal sealed class PrismChecks(Node parent, string root, Func<string, double, Task>? capture)
{
    /// <summary>EverQuest's material under each style.</summary>
    private static readonly int[] Under = { 3, 2, 19, 3, 18, 20, 22, 21, 17, 1 };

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
        for (int row = 0; row < 2; row++)
        {
            if (!what.Contains("turn" + row)) continue;
            var (stage, holders) = Row(-65, row);
            await Clip("turn" + row, 72, i => { foreach (var h in holders) h.RotationDegrees = new Vector3(0, -65 + i * 5, 0); });
            stage.QueueFree();
        }
        foreach (int kind in new[] { 0, 1 })
            if (what.Contains("body" + kind)) await Turning(kind);
        return true;
    }

    private Node3D Man(int look, int style, string clip)
    {
        var scene = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, "hum")!.ModelPath, 0, "hum", null, out _, animations: ["p01", "o01", clip])!;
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

    /// <summary>One man in ordinary armor: the light sweeps up him, stays, and goes.</summary>
    private async Task Turning(int kind)
    {
        var stage = new Node3D();
        var holder = new Node3D { RotationDegrees = new Vector3(0, -65, 0) };
        var man = Man(3, 1, "p01");
        holder.AddChild(man);
        stage.AddChild(holder);
        var looks = new List<ShaderMaterial>();
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(man))
            for (int i = 0; mesh.Mesh != null && i < mesh.Mesh.GetSurfaceCount(); i++)
            {
                var own = mesh.GetActiveMaterial(i);
                var body = own is BaseMaterial3D b && b.AlbedoColor.A > 0 ? PrismLook.Body(b) : null;
                if (own is ShaderMaterial s) { body = FireVolumes.Material("prism_body"); body.SetShaderParameter("skin", s.GetShaderParameter("skin")); }
                if (body == null) continue;
                var box = mesh.GetAabb();
                body.SetShaderParameter("foot", box.Position.Y);
                body.SetShaderParameter("tall", box.Size.Y);
                body.SetShaderParameter("crystal", (float)kind);
                mesh.SetSurfaceOverrideMaterial(i, body);
                looks.Add(body);
            }
        GD.Print($"PRISM {looks.Count} surfaces, {NearMobTemplate.FindAll<MeshInstance3D>(man).First().GetAabb()}");
        EquipmentLookChecks.Stage(parent, stage, 7f, new Vector3(0, .2f, 20));
        Mood(stage, .5f);
        await Clip("body" + kind, 84, i =>
        {
            float amount = i < 8 ? 0 : i < 24 ? (i - 8) / 16f : i < 72 ? 1 : MathF.Max(0, 1 - (i - 72) / 10f);
            foreach (var look in looks) look.SetShaderParameter("amount", amount);
            holder.RotationDegrees = new Vector3(0, -65 + i * 360f / 84f, 0);
        });
        stage.QueueFree();
    }

    private async Task Clip(string name, int frames, Action<int> step)
    {
        string folder = ProjectSettings.GlobalizePath($"res://BenchmarkResults/visual/prism-{name}");
        System.IO.Directory.CreateDirectory(folder);
        for (int i = 0; i < frames; i++)
        {
            step(i);
            await parent.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = parent.GetViewport().GetTexture().GetImage();
            image.SaveJpg(System.IO.Path.Combine(folder, $"{i:D3}.jpg"), .95f);
        }
    }
}

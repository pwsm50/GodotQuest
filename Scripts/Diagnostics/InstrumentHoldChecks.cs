using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Pictures of every instrument in the off hand of every playable body, standing, running and playing. CAMP_CHECK_LOOKS=instruments.</summary>
internal sealed class InstrumentHoldChecks(Node parent, string root, Func<string, double, Task>? capture)
{
    private static readonly string[] Poses = { "stand", "run", "play" };

    internal async Task<bool> Run()
    {
        // One of each model, with the playing animation of its kind.
        var items = ItemDatabase.All.Where(i => i.ItemType == "Instrument" && i.WeaponVisual != null).DistinctBy(i => i.WeaponVisual!.EqModelCode).OrderBy(i => i.WeaponVisual!.EqModelCode).ToList();
        foreach (var i in items) GD.Print($"HOLD {i.WeaponVisual!.EqModelCode} {i.Name}");
        string only = OS.GetEnvironment("CAMP_CHECK_HOLD_BODIES"), models = OS.GetEnvironment("CAMP_CHECK_HOLD_MODELS");
        if (models != "") items = items.Where(i => models.Split(',').Contains(i.WeaponVisual!.EqModelCode)).ToList();
        bool raw = OS.GetEnvironment("HOLD_RAW") != "";
        foreach (GenderId gender in new[] { GenderId.Male, GenderId.Female })
            foreach (RaceId race in Enum.GetValues<RaceId>())
            {
                string code = ClassicCharacterData.GetRace(race).ModelCode(gender);
                if (only != "" && !only.Split(',').Contains(code)) continue;
                foreach (string pose in Poses)
                {
                    var stage = new Node3D();
                    float[] sides = { -65, 155 };
                    for (int m = 0; m < items.Count; m++)
                        for (int side = 0; side < sides.Length; side++)
                        {
                            string play = PlayClip(items[m]);
                            var scene = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, code)!.ModelPath, 0, code, null, out _, animations: ["p01", "l02", play]);
                            if (scene == null) continue;
                            var player = NearMobTemplate.FindFirst<AnimationPlayer>(scene)!;
                            var held = EqWeaponModels.TryLoad(root, items[m].WeaponVisual, null, out _, out _, out _)!;
                            var box = EqWeaponModels.MeasureBounds(scene);
                            float scale = 2f / box.Size.Y;
                            var holder = new Node3D { Scale = Vector3.One * scale, RotationDegrees = new Vector3(0, sides[side], 0), Position = new Vector3(m * 1.7f, side * 2.3f - box.Position.Y * scale, 0) };
                            holder.AddChild(scene);
                            stage.AddChild(holder);
                            if (raw)
                            {
                                var rig = NearMobTemplate.FindFirst<Skeleton3D>(scene)!;
                                var socket = new BoneAttachment3D { BoneName = "l_point" };
                                rig.AddChild(socket);
                                if (!NearMobTemplate.FindAll<Skeleton3D>(held).Any()) held.Basis = new Basis(Vector3.Up, MathF.PI) * held.Basis;
                                socket.AddChild(held);
                            }
                            else EqWeaponModels.AttachToBone(scene, held, EqWeaponModels.OffHandBone);
                            string clip = pose == "stand" ? "p01" : pose == "run" ? "l02" : play;
                            clip = player.GetAnimationList().FirstOrDefault(c => c.Equals(clip, StringComparison.OrdinalIgnoreCase)) ?? "";
                            if (clip == "") { GD.Print($"HOLD {code} has no {pose} clip"); continue; }
                            player.Play(clip);
                            player.Seek(player.GetAnimation(clip).Length * .3, true);
                            player.Pause();
                        }
                    EquipmentLookChecks.Stage(parent, stage, 4.8f, new Vector3((items.Count - 1) * .85f, 2.2f, 20));
                    if (capture != null) await capture($"hold-{(raw ? "raw-" : "")}{code}-{pose}", .1);
                    stage.QueueFree();
                }
            }
        return true;
    }

    /// <summary>Every held model in the main hand of a human, from the front and the side. CAMP_CHECK_LOOKS=held.</summary>
    internal async Task<bool> RunAll()
    {
        const int Columns = 9;
        string only = OS.GetEnvironment("CAMP_CHECK_HOLD_MODELS");
        string body = OS.GetEnvironment("CAMP_CHECK_HOLD_BODIES") is { Length: > 0 } code ? code : "hum";
        var items = ItemDatabase.All.Where(i => i.WeaponVisual?.EqModelCode is { Length: > 2 }).DistinctBy(i => i.WeaponVisual!.EqModelCode)
            .OrderBy(i => int.TryParse(i.WeaponVisual!.EqModelCode[2..], out int n) ? n : 0).Where(i => only == "" || only.Split(',').Contains(i.WeaponVisual!.EqModelCode)).ToList();
        for (int page = 0; page * Columns < items.Count; page++)
        {
            var stage = new Node3D();
            var row = items.Skip(page * Columns).Take(Columns).ToList();
            float[] sides = { -30, -120 };
            for (int m = 0; m < row.Count; m++)
                for (int side = 0; side < 2; side++)
                {
                    if (EqWeaponModels.TryLoad(root, row[m].WeaponVisual, null, out _, out _, out string error) is not { } held) { GD.Print($"HOLD {row[m].Name}: {error}"); continue; }
                    var scene = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, body)!.ModelPath, 0, body, null, out _, animations: ["p01"])!;
                    var player = NearMobTemplate.FindFirst<AnimationPlayer>(scene)!;
                    var holder = new Node3D { Scale = Vector3.One * .33f, RotationDegrees = new Vector3(0, sides[side], 0), Position = new Vector3(m * 1.9f, side * 3.4f + 1, 0) };
                    holder.AddChild(scene);
                    stage.AddChild(holder);
                    holder.AddChild(new Label3D { Text = row[m].WeaponVisual!.EqModelCode, FontSize = 64, PixelSize = .01f, Position = new Vector3(0, -3.6f, 0), Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true });
                    EqWeaponModels.AttachToBone(scene, held, row[m].Kind == ItemKind.Shield ? EqWeaponModels.ShieldBone : EqWeaponModels.MainHandBone);
                    player.Play(NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out _));
                }
            EquipmentLookChecks.Stage(parent, stage, 7.2f, new Vector3((Columns - 1) * .95f, 2.8f, 20));
            GD.Print($"HOLD page {page}: {string.Join(" ", row.Select(i => i.WeaponVisual!.EqModelCode + "=" + i.Name))}");
            if (capture != null) await capture($"held-{page:00}", .1);
            stage.QueueFree();
        }
        return true;
    }

    private static string PlayClip(ItemDef item) => item.WeaponVisual!.EqModelCode switch
    {
        "it11501" or "it10602" or "it10509" or "it137" => "t01",
        "it11502" or "it10603" or "it138" or "it21" => "t02",
        _ => "t03",
    };
}

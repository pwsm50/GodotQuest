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
                            var holder = new Node3D { Scale = Vector3.One * scale, RotationDegrees = new Vector3(0, sides[side], 0), Position = new Vector3(m * 1.6f, side * 2.3f - box.Position.Y * scale, 0) };
                            holder.AddChild(scene);
                            stage.AddChild(holder);
                            EqWeaponModels.AttachToBone(scene, held, EqWeaponModels.OffHandBone);
                            string clip = pose == "stand" ? "p01" : pose == "run" ? "l02" : play;
                            clip = player.GetAnimationList().FirstOrDefault(c => c.Equals(clip, StringComparison.OrdinalIgnoreCase)) ?? "";
                            if (clip == "") { GD.Print($"HOLD {code} has no {pose} clip"); continue; }
                            player.Play(clip);
                            player.Seek(player.GetAnimation(clip).Length * .3, true);
                            player.Pause();
                        }
                    EquipmentLookChecks.Stage(parent, stage, 4.8f, new Vector3((items.Count - 1) * .8f, 2.2f, 20));
                    if (capture != null) await capture($"hold-{code}-{pose}", .1);
                    stage.QueueFree();
                }
            }
        return true;
    }

    /// <summary>Every held model in the main hand of a human, at rest. CAMP_CHECK_LOOKS=held.</summary>
    internal async Task<bool> RunAll()
    {
        const int Columns = 13, Rows = 2;
        string only = OS.GetEnvironment("CAMP_CHECK_HOLD_MODELS");
        string body = OS.GetEnvironment("CAMP_CHECK_HOLD_BODIES") is { Length: > 0 } code ? code : "hum";
        // "2/3" does the second third, so that several can run side by side.
        int[] part = (OS.GetEnvironment("CAMP_CHECK_HOLD_PART") is { Length: > 0 } share ? share : "1/1").Split('/').Select(int.Parse).ToArray();
        var pages = ItemDatabase.All.Where(i => i.WeaponVisual?.EqModelCode is { Length: > 2 }).DistinctBy(i => i.WeaponVisual!.EqModelCode)
            .OrderBy(i => int.TryParse(i.WeaponVisual!.EqModelCode[2..], out int n) ? n : 0).Where(i => only == "" || only.Split(',').Contains(i.WeaponVisual!.EqModelCode)).Chunk(Columns * Rows).ToList();
        for (int page = part[0] - 1; page < pages.Count; page += part[1])
        {
            var stage = new Node3D();
            for (int m = 0; m < pages[page].Length; m++)
            {
                var item = pages[page][m];
                if (EqWeaponModels.TryLoad(root, item.WeaponVisual, null, out string shown, out _, out string error) is not { } held) { GD.Print($"HOLD {item.WeaponVisual!.EqModelCode} {item.Name}: {error}"); continue; }
                if (shown != item.WeaponVisual!.EqModelCode) GD.Print($"HOLD {item.WeaponVisual.EqModelCode} {item.Name}: shows {shown}");
                var scene = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, body)!.ModelPath, 0, body, null, out _, animations: ["p01"])!;
                var player = NearMobTemplate.FindFirst<AnimationPlayer>(scene)!;
                var holder = new Node3D { Scale = Vector3.One * .36f, RotationDegrees = new Vector3(0, -35, 0), Position = new Vector3(m % Columns * 1.6f, (Rows - 1 - m / Columns) * 4 + 1, 0) };
                holder.AddChild(scene);
                stage.AddChild(holder);
                stage.AddChild(new Label3D { Text = item.WeaponVisual.EqModelCode, FontSize = 48, PixelSize = .005f, Position = holder.Position + new Vector3(0, -1.35f, 1) });
                EqWeaponModels.AttachToBone(scene, held, item.Kind == ItemKind.Shield ? EqWeaponModels.ShieldBone : EqWeaponModels.MainHandBone);
                player.Play(NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out _));
            }
            EquipmentLookChecks.Stage(parent, stage, 8.4f, new Vector3((Columns - 1) * .8f, 3.4f, 20));
            GD.Print($"HOLD page {page}: {string.Join(", ", pages[page].Select(i => i.WeaponVisual!.EqModelCode + " " + i.Name))}");
            if (capture != null) await capture($"held-{page:00}", .1);
            stage.QueueFree();
        }
        GD.Print($"HOLD finished, {pages.Sum(p => p.Length)} models");
        return true;
    }

    /// <summary>The fists of some bodies from nearby, with something in both hands, from three sides. CAMP_CHECK_LOOKS=grip.</summary>
    internal async Task<bool> RunGrip()
    {
        string[] Listed(string name, string usual) => (OS.GetEnvironment(name) is { Length: > 0 } given ? given : usual).Split(',');
        var models = Listed("CAMP_CHECK_HOLD_MODELS", "it1,it2,it3,it7,it29,it4,it36,it71");
        string clip = OS.GetEnvironment("CAMP_CHECK_HOLD_CLIP") is { Length: > 0 } pose ? pose : "p01";
        float[] sides = { -65, 25, 115 };
        foreach (string body in Listed("CAMP_CHECK_HOLD_BODIES", "kem,kef"))
            foreach (bool offHand in new[] { false, true })
            {
                var stage = new Node3D();
                EquipmentLookChecks.Stage(parent, stage, 4, new Vector3(0, 500, 0));
                var layer = new CanvasLayer { Layer = 120 };
                parent.AddChild(layer);
                // One small picture each, because the bodies would stand in front of each other.
                var cell = parent.GetViewport().GetVisibleRect().Size / new Vector2(models.Length, sides.Length);
                for (int m = 0; m < models.Length; m++)
                    for (int side = 0; side < sides.Length; side++)
                    {
                        var scene = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, body)!.ModelPath, 0, body, null, out _, animations: [clip, "p01"])!;
                        var player = NearMobTemplate.FindFirst<AnimationPlayer>(scene)!;
                        var skeleton = NearMobTemplate.FindFirst<Skeleton3D>(scene)!;
                        var turned = new Node3D { RotationDegrees = new Vector3(0, sides[side], 0) };
                        turned.AddChild(scene);
                        var holder = new Node3D { Scale = Vector3.One * .8f };
                        holder.AddChild(turned);
                        stage.AddChild(holder);
                        string bone = !offHand ? EqWeaponModels.MainHandBone : EqWeaponModels.IsShield(models[m]) ? EqWeaponModels.ShieldBone : EqWeaponModels.OffHandBone;
                        if (EqWeaponModels.TryLoad(root, new WeaponVisualDef { EqModelCode = models[m] }, null, out _, out _, out string error) is not { } held) { GD.Print($"HOLD {models[m]}: {error}"); continue; }
                        EqWeaponModels.AttachToBone(scene, held, bone);
                        player.Play(player.GetAnimationList().First(c => c.Equals(clip, StringComparison.OrdinalIgnoreCase)));
                        player.Seek(player.GetAnimation(player.CurrentAnimation).Length * .4, true);
                        player.Pause();
                        var hand = skeleton.GlobalTransform * skeleton.GetBoneGlobalPose(skeleton.FindBone(bone)).Origin;
                        var view = new SubViewport { Size = (Vector2I)(cell * 2), RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
                        holder.Position = new Vector3(m * 30, side * 30, 0) - hand;
                        layer.AddChild(view);
                        var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 2.2f, Position = new Vector3(m * 30, side * 30 + .2f, 8), Far = 14 };
                        view.AddChild(camera);
                        camera.MakeCurrent();
                        layer.AddChild(new TextureRect { Texture = view.GetTexture(), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, Position = cell * new Vector2(m, side), Size = cell });
                    }
                if (capture != null) await capture($"grip-{body}-{clip}-{(offHand ? "off" : "main")}", .1);
                layer.QueueFree();
                stage.QueueFree();
            }
        return true;
    }

    /// <summary>Every held item in each hand that takes it, on the character window's doll. CAMP_CHECK_LOOKS=doll.</summary>
    internal async Task<bool> RunDoll()
    {
        var layer = new CanvasLayer { Layer = 120 };
        parent.AddChild(layer);
        layer.AddChild(new ColorRect { Size = new Vector2(1720, 720) });
        CharacterState Hero(RaceId race, GenderId gender)
        {
            ClassId job = CharacterCreationRules.GetAvailableClasses(race)[0];
            var draft = new CharacterDraft { Name = "Look", Race = race, Gender = gender, Class = job, Deity = CharacterCreationRules.GetAvailableDeities(race, job)[0] };
            draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
            return new CharacterState(draft);
        }
        UI.CharacterDollView Doll(float x)
        {
            var doll = new UI.CharacterDollView { CustomMinimumSize = Vector2.Zero };
            doll.SetAutoRotate(false);
            layer.AddChild(doll);
            doll.Position = new Vector2(x, 0);
            doll.Size = new Vector2(416, 720);
            return doll;
        }
        string Shown(Node doll, string bone) => string.Join(",", NearMobTemplate.FindAll<BoneAttachment3D>(doll).Where(a => !a.IsQueuedForDeletion() && a.BoneName.Equals(bone, StringComparison.OrdinalIgnoreCase))
            .SelectMany(a => a.GetChildren()).OfType<Node3D>().Where(n => n.HasMeta("eq_code") && n.IsVisibleInTree() && EqWeaponModels.MeasureBounds(n).Size.Length() > .05f).Select(n => (string)n.GetMeta("eq_code")));

        int count = 0, wrong = 0;
        var hero = Hero(RaceId.Human, GenderId.Male);
        var worn = (Dictionary<EquipSlot, string>)hero.EquippedItemIds;
        var one = Doll(0);
        foreach (EquipSlot slot in new[] { EquipSlot.MainHand, EquipSlot.OffHand })
            foreach (var item in ItemDatabase.All.Where(i => i.WeaponVisual != null && i.Fits(slot)).DistinctBy(i => i.WeaponVisual!.EqModelCode))
            {
                worn.Clear();
                worn[slot] = item.Id;
                one.SetCharacter(hero, root);
                string bone = slot == EquipSlot.MainHand ? EqWeaponModels.MainHandBone : item.Kind == ItemKind.Shield ? EqWeaponModels.ShieldBone : EqWeaponModels.OffHandBone;
                EqWeaponModels.ResolveEquipment(EqWeaponModels.LoadIndex(root), item.WeaponVisual, out string want);
                count++;
                if (want != "" && Shown(one, bone) == want) continue;
                wrong++;
                GD.Print($"HOLD doll {slot} {item.Name}: wants {item.WeaponVisual!.EqModelCode}, shows '{Shown(one, bone)}'");
                if (count % 40 == 0) await parent.ToSignal(parent.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        one.QueueFree();
        var drum = ItemDatabase.All.First(i => i.WeaponVisual?.EqModelCode == "it11501");
        var horn = ItemDatabase.All.First(i => i.WeaponVisual?.EqModelCode == "it15");
        int at = 0;
        foreach (var (race, gender) in new[] { (RaceId.WoodElf, GenderId.Male), (RaceId.WoodElf, GenderId.Female), (RaceId.Human, GenderId.Male), (RaceId.HalfElf, GenderId.Female) })
        {
            var bard = Hero(race, gender);
            var gear = (Dictionary<EquipSlot, string>)bard.EquippedItemIds;
            gear.Clear();
            gear[EquipSlot.MainHand] = horn.Id;
            gear[EquipSlot.OffHand] = drum.Id;
            Doll(at++ * 430).SetCharacter(bard, root);
        }
        if (capture != null) await capture("doll-horn-drum", .5);
        // A dwarf man's off hand has twice the scale of his main hand, which the game evens out.
        foreach (var old in layer.GetChildren().OfType<UI.CharacterDollView>().ToList()) old.Free();
        var stage = new Node3D();
        var sword = ItemDatabase.All.First(i => i.WeaponVisual?.EqModelCode == "it1" && i.Fits(EquipSlot.OffHand));
        var shield = ItemDatabase.All.First(i => i.Kind == ItemKind.Shield && i.WeaponVisual?.EqModelCode == "it201");
        at = 0;
        foreach (var off in new[] { sword, shield, drum })
        {
            var dwarf = Hero(RaceId.Dwarf, GenderId.Male);
            var gear = (Dictionary<EquipSlot, string>)dwarf.EquippedItemIds;
            gear.Clear();
            gear[EquipSlot.MainHand] = sword.Id;
            gear[EquipSlot.OffHand] = off.Id;
            Doll(at * 430).SetCharacter(dwarf, root);
            var body = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, "dwm")!.ModelPath, 0, "dwm", null, out _, animations: ["p01"])!;
            var player = NearMobTemplate.FindFirst<AnimationPlayer>(body)!;
            EqWeaponModels.AttachToBone(body, EqWeaponModels.TryLoad(root, sword.WeaponVisual, null, out _, out _, out _)!, EqWeaponModels.MainHandBone);
            new EqOffHand().Apply(body, dwarf, root);
            player.Play(NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out _));
            var holder = new Node3D { Scale = Vector3.One * .4f, RotationDegrees = new Vector3(0, -65, 0), Position = new Vector3(at++ * 3, 0, 0) };
            holder.AddChild(body);
            stage.AddChild(holder);
        }
        if (capture != null) await capture("doll-dwarf", .5);
        foreach (var old in layer.GetChildren().OfType<UI.CharacterDollView>().ToList()) old.Free();
        at = 0;
        foreach (var (race, gender) in new[] { (RaceId.Troll, GenderId.Male), (RaceId.Ogre, GenderId.Male), (RaceId.Halfling, GenderId.Male), (RaceId.Dwarf, GenderId.Female) })
        {
            var wide = Hero(race, gender);
            var gear = (Dictionary<EquipSlot, string>)wide.EquippedItemIds;
            gear.Clear();
            gear[EquipSlot.MainHand] = sword.Id;
            gear[EquipSlot.OffHand] = shield.Id;
            Doll(at++ * 430).SetCharacter(wide, root);
        }
        if (capture != null) await capture("doll-wide", .5);
        layer.Visible = false;
        EquipmentLookChecks.Stage(parent, stage, 4.2f, new Vector3(3, 0, 20));
        if (capture != null) await capture("held-dwarf", .2);
        stage.QueueFree();
        layer.QueueFree();
        GD.Print($"HOLD doll finished, {count} looks, {wrong} missing");
        return wrong == 0;
    }

    private static string PlayClip(ItemDef item) => item.WeaponVisual!.EqModelCode switch
    {
        "it11501" or "it10602" or "it10509" or "it137" => "t01",
        "it11502" or "it10603" or "it138" or "it21" => "t02",
        _ => "t03",
    };
}

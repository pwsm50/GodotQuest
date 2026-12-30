using System.Text.RegularExpressions;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Gear on all 24 playable bodies. CAMP_CHECK_LOOKS=items lists what has no sourced look, =1 dresses every body in
/// every material and shows every creature head, and with a display it also takes pictures.
/// </summary>
internal sealed class EquipmentLookChecks(Node parent, string? assets, Func<string, double, Task>? capture)
{
    private static readonly EquipSlot[] Body = { EquipSlot.Chest, EquipSlot.Arms, EquipSlot.Wrist1, EquipSlot.Hands, EquipSlot.Legs, EquipSlot.Feet };
    // EverQuest does not draw what is worn here.
    private static readonly EquipSlot[] Unseen = { EquipSlot.Waist, EquipSlot.Neck, EquipSlot.Face, EquipSlot.Ear1, EquipSlot.Ear2, EquipSlot.Finger1, EquipSlot.Finger2, EquipSlot.Shoulders, EquipSlot.Back };
    private readonly string _root = EqAssetsIndex.ResolveAssetsRoot(assets);
    private readonly List<string> _errors = new();

    internal async Task<bool> Run(string mode)
    {
        if (mode == "items")
        {
            foreach (var item in Unsourced()) GD.Print($"LOOKITEM {item.Name}\t{(int)item.Slot}");
            return true;
        }
        if (mode == "instruments") return await new InstrumentHoldChecks(parent, _root, capture).Run();
        if (mode == "held") return await new InstrumentHoldChecks(parent, _root, capture).RunAll();
        if (mode == "grip") return await new InstrumentHoldChecks(parent, _root, capture).RunGrip();
        if (mode == "epics") return await new EpicChecks(parent, _root, capture).Run();
        if (mode == "prism") return await new PrismChecks(parent, _root, capture).Run();
        if (mode == "light") return await Light();
        if (mode == "doll") return await new InstrumentHoldChecks(parent, _root, capture).RunDoll();
        _errors.AddRange(Items(_root));
        await Heads();
        await Shields();
        await Bodies();
        foreach (string error in _errors.Distinct()) GD.Print("LOOK " + error);
        GD.Print($"LOOK finished, {_errors.Distinct().Count()} issues, {Unsourced().Count()} items without a sourced look");
        return _errors.Count == 0;
    }

    private static IEnumerable<ItemDef> Unsourced()
        => ItemDatabase.All.Where(i => (i.WeaponVisual ?? (object?)i.ArmorVisual) != null && !i.HasSourcedLook && !Unseen.Contains(i.Slot)).DistinctBy(i => i.Name);

    /// <summary>Every held item has its own model file, and every worn item a material that EverQuest had in this era.</summary>
    internal static List<string> Items(string root)
    {
        var errors = new List<string>();
        var index = EqWeaponModels.LoadIndex(root);
        // The head of a weapon is up, and its face or edge, which is at -Y, looks forward. With bones it points to +X, without them to -X.
        foreach (bool offHand in new[] { false, true })
            foreach (bool boned in new[] { true, false })
            {
                var blade = EqWeaponModels.FindBladeDirection(new Aabb(new Vector3(-2, -.4f, -.4f), new Vector3(6, .8f, .8f)), boned, out _);
                var turn = EqWeaponModels.Upright(blade, offHand);
                Vector3 head = turn * blade, face = turn * Vector3.Down;
                if (head.Y < .95f || face.X < .95f || MathF.Abs(turn.Determinant() - 1f) > .001f)
                    errors.Add($"a weapon {(boned ? "with" : "without")} bones in the {(offHand ? "off" : "main")} hand has its head at {head} and its face to {face}");
            }
        foreach (ItemDef item in ItemDatabase.All)
        {
            if (item.WeaponVisual is { } held && index != null && !EqWeaponModels.IsOwn(held.EqModelCode) &&
                (EqWeaponModels.ResolveEquipment(index, held, out string code) == null || item.HasSourcedLook && !code.Equals(held.EqModelCode, StringComparison.OrdinalIgnoreCase)))
                errors.Add($"{item.Name} has no model {held.EqModelCode}");
            if (item.ArmorVisual is { } worn && (worn.Look is < 0 or > 23 or (> 4 and < 10) || !Regex.IsMatch(worn.TintHex, "^#[0-9A-F]{6}$", RegexOptions.IgnoreCase)))
                errors.Add($"{item.Name} has material {worn.Look} and color {worn.TintHex}");
        }
        return errors;
    }

    private static ItemDef? Example(EquipSlot slot, int look, bool colored = false)
        => ItemDatabase.All.FirstOrDefault(i => i.HasSourcedLook && i.Slot == slot && i.ArmorVisual?.Look == look && i.ArmorVisual.TintHex == "#FFFFFF" != colored)
            ?? (colored ? Example(slot, look) : null);

    private static Dictionary<EquipSlot, string> Suit(int look, bool colored)
    {
        var suit = new Dictionary<EquipSlot, string>();
        foreach (EquipSlot slot in Body)
            if (Example(slot, slot != EquipSlot.Chest && look is >= 10 and <= 16 ? 1 : look, colored) is { } item) suit[slot] = item.Id;
        if (Example(EquipSlot.Head, look, colored) is { } helm) suit[EquipSlot.Head] = helm.Id;
        return suit;
    }

    /// <summary>Puts on a suit, a sword and a shield, whatever the class may use.</summary>
    internal static void Dress(CharacterState state, int look)
    {
        var worn = (Dictionary<EquipSlot, string>)state.EquippedItemIds;
        worn.Clear();
        foreach (var (slot, id) in Suit(look, look < 10)) worn[slot] = id;
        worn[EquipSlot.MainHand] = ItemDatabase.All.First(i => i.WeaponVisual?.EqModelCode == "it1").Id;
        worn[EquipSlot.OffHand] = ItemDatabase.All.First(i => i.Kind == ItemKind.Shield).Id;
    }

    internal static Camera3D Stage(Node parent, Node3D stage, float size, Vector3 at)
    {
        parent.AddChild(stage);
        stage.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(.35f, .38f, .42f), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = .6f } });
        stage.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-35, 25, 0), LightEnergy = .5f });
        var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = size, Position = at };
        stage.AddChild(camera);
        camera.MakeCurrent();
        return camera;
    }

    private Node3D? Model(string file, int skin, string[] clips)
    {
        var scene = EqGltfLoader.LoadScene(file, 0, null, null, out string error, skin, clips);
        if (scene == null) { _errors.Add(error); return null; }
        foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(scene))
            if (NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out _) is { } clip) player.Play(clip);
        return scene;
    }

    /// <summary>
    /// Bodies, creatures and held items in light from one side. Every normal has to face the way of the surface that is drawn, or the light falls
    /// on the wrong side. CAMP_CHECK_LIGHT names the models, otherwise some of each kind; those that are not extracted are left out.
    /// </summary>
    private async Task<bool> Light()
    {
        var index = EqWeaponModels.LoadIndex(_root)!;
        string[] rows = OS.GetEnvironment("CAMP_CHECK_LIGHT") is { Length: > 0 } some ? some.Split(',')
            : ["hum huf elf dwm trf ikm kef", "ske orc wol spi dra ele pri", "it1 it2 it3 it10 it200"];
        bool well = true;
        foreach (string row in rows)
        {
            var stage = new Node3D();
            float x = 0;
            foreach (string code in row.Split(' '))
            {
                string? file = index.Races.TryGetValue(code, out var race) ? race.FileFull : index.Mobs.TryGetValue(code, out var mob) ? mob.FileFull
                    : index.Equipment.TryGetValue(code, out var held) ? held.FileFull : null;
                if (file == null || !System.IO.File.Exists(file)) { GD.Print($"LOOK {code} is not extracted"); continue; }
                var clock = System.Diagnostics.Stopwatch.StartNew();
                if (Model(file, 0, ["p01", "o01"]) is not { } scene) continue;
                double took = clock.Elapsed.TotalMilliseconds;
                var (sum, all) = (0f, 0);
                foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(scene))
                {
                    bool mirrored = part.Skin is { } skin && NearMobTemplate.FindFirst<Skeleton3D>(scene) is { } bones
                        ? bones.GetBoneGlobalRest(Math.Max(skin.GetBindBone(0), 0)).Basis.Determinant() * skin.GetBindPose(0).Basis.Determinant() < 0
                        : part.Transform.Basis.Determinant() < 0;
                    for (int s = 0; s < part.Mesh.GetSurfaceCount(); s++)
                    {
                        using var arrays = part.Mesh.SurfaceGetArrays(s);
                        var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                        var normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
                        var corners = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                        for (int i = 0; i + 2 < corners.Length; i += 3)
                        {
                            Vector3 a = points[corners[i]], face = (points[corners[i + 1]] - a).Cross(points[corners[i + 2]] - a).Normalized() * (mirrored ? 1 : -1);
                            if (face == Vector3.Zero) continue;
                            for (int k = 0; k < 3; k++, all++) sum += face.Dot(normals[corners[i + k]]);
                        }
                    }
                }
                float fits = sum / Math.Max(all, 1);
                GD.Print($"LOOK {code}: normals face the way of the surface by {fits:0.00}, loaded in {took:0} ms");
                if (fits < .6f) { well = false; GD.Print($"LOOK {code} is lit from the wrong side"); }
                var box = EqWeaponModels.MeasureBounds(scene);
                float scale = 2f / MathF.Max(box.Size.Y, MathF.Max(box.Size.X, box.Size.Z) * .7f);
                var holder = new Node3D { Scale = Vector3.One * scale, RotationDegrees = new Vector3(0, -65, 0), Position = new Vector3(x, -box.GetCenter().Y * scale, 0) };
                holder.AddChild(scene);
                stage.AddChild(holder);
                x += 2.1f;
            }
            if (x == 0) continue;
            var camera = Stage(parent, stage, x * .5f + .6f, new Vector3(x / 2 - 1.05f, 0, 20));
            stage.GetChildren().OfType<WorldEnvironment>().First().Environment.AmbientLightEnergy = .12f;
            var lamp = stage.GetChildren().OfType<DirectionalLight3D>().First();
            (lamp.RotationDegrees, lamp.LightEnergy) = (new Vector3(-25, 70, 0), 1.6f); // from the right
            if (capture != null) await capture("light-" + row.Split(' ')[0], 1.0);
            stage.QueueFree();
        }
        return well;
    }

    /// <summary>Every creature that has more than one head, with the skin of the same number.</summary>
    private async Task Heads()
    {
        var index = EqWeaponModels.LoadIndex(_root)!;
        foreach (string row in new[] { "gia frt fgi", "avi bea fun", "fis der dra all", "ele zom gol kob", "qcm qcf fpm okm", "egm kam ngm grm hlm rim", "wol sha mam uni" })
        {
            var stage = new Node3D();
            float x = 0;
            foreach (string code in row.Split(' '))
            {
                if (!index.Mobs.TryGetValue(code, out var mob)) { _errors.Add("no " + code); continue; }
                for (int head = 0; head < 8; head++)
                {
                    string file = ActorModels.HeadFile(mob.FileFull, head);
                    if (head > 0 && file == mob.FileFull) break;
                    if (Model(file, head, ["p01", "o01"]) is not { } scene) continue;
                    var box = EqWeaponModels.MeasureBounds(scene);
                    float scale = 2f / MathF.Max(box.Size.Y, MathF.Max(box.Size.X, box.Size.Z) * .6f);
                    var holder = new Node3D { Scale = Vector3.One * scale, RotationDegrees = new Vector3(0, -65, 0), Position = new Vector3(x, -box.Position.Y * scale, 0) };
                    holder.AddChild(scene);
                    stage.AddChild(holder);
                    x += 1.9f;
                }
            }
            Stage(parent, stage, MathF.Max(2.6f, x / 1.7f), new Vector3(x / 2 - .95f, 1, 20));
            if (capture != null) await capture("heads-" + row.Split(' ')[0], .3);
            stage.QueueFree();
        }
    }

    /// <summary>Every shield from outside, from the front and from behind.</summary>
    private async Task Shields()
    {
        var stage = new Node3D();
        var shields = ItemDatabase.All.Where(i => i.Kind == ItemKind.Shield).DistinctBy(i => i.WeaponVisual!.EqModelCode).ToList();
        float[] sides = { 180, -65, 110 };
        for (int s = 0; s < shields.Count; s++)
            for (int t = 0; t < sides.Length; t++)
            {
                if (Model(EqRaceModels.Resolve(_root, "hum")!.ModelPath, 0, ["p01"]) is not { } scene) continue;
                var holder = new Node3D { Scale = Vector3.One * .33f, RotationDegrees = new Vector3(0, sides[t], 0), Position = new Vector3(s * 1.3f, t * 2.2f + 1, 0) };
                holder.AddChild(scene);
                stage.AddChild(holder);
                if (EqWeaponModels.TryLoad(_root, shields[s].WeaponVisual, null, out _, out _, out _) is { } held) EqWeaponModels.AttachToBone(scene, held, EqWeaponModels.ShieldBone);
            }
        Stage(parent, stage, 6.8f, new Vector3((shields.Count - 1) * .65f, 3.2f, 20));
        if (capture != null) await capture("look-shields", .3);
        stage.QueueFree();
    }

    private async Task Bodies()
    {
        var stage = new Node3D();
        var camera = Stage(parent, stage, 6.4f, new Vector3(0, 2.7f, 20));

        var bodies = new List<(Node3D Root, CharacterState State, ArmorTextures Armor, EqOffHand Hand, string Code)>();
        foreach (GenderId gender in new[] { GenderId.Male, GenderId.Female })
            foreach (RaceId race in Enum.GetValues<RaceId>())
            {
                ClassId job = ClassicCharacterData.GetPlayableClasses(race)[0]; // Whatever expansions are open.
                var draft = new CharacterDraft { Name = "Look", Race = race, Gender = gender, Class = job, FaceIndex = 3, Deity = CharacterCreationRules.GetAvailableDeities(race, job)[0] };
                draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
                var state = new CharacterState(draft);
                string code = state.RaceDef.ModelCode(gender);
                var info = EqRaceModels.Resolve(_root, code);
                var scene = info == null ? null : EqGltfLoader.LoadScene(info.ModelPath, 3, code, null, out _, animations: ["p01"]);
                if (scene == null) { _errors.Add(code + " has no body"); continue; }
                foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(scene))
                    if (NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out _) is { } clip) player.Play(clip);
                float scale = EqModelSizes.Scale(code, state.RaceDef.HeightFeet);
                int place = bodies.Count % 12;
                var holder = new Node3D { Scale = Vector3.One * scale, RotationDegrees = new Vector3(0, -65, 0), Position = new Vector3((place - 5.5f) * 1.25f, (gender == GenderId.Male ? 2.9f : 0) + scale * 3.1f, 0) };
                holder.AddChild(scene);
                stage.AddChild(holder);
                bodies.Add((holder, state, new ArmorTextures(), new EqOffHand(), code));
            }

        var weapon = ItemDatabase.All.First(i => i.Name == "Dagger" || i.Name == "Dagger*");
        var shields = ItemDatabase.All.Where(i => i.Kind == ItemKind.Shield).DistinctBy(i => i.WeaponVisual!.EqModelCode).ToList();
        foreach (var (name, look, colored) in new[] { ("bare", 0, false), ("cloth", 0, true), ("leather", 1, false), ("chain", 2, false), ("plate", 3, false), ("plate-color", 3, true), ("monk", 4, false) }
                     .Concat(Enumerable.Range(17, 7).Select(n => ("velious" + n, n, false)))
                     .Concat(Enumerable.Range(10, 7).Select(n => ("robe" + n, n, false))))
        {
            var suit = name == "bare" ? new() : Suit(look, colored);
            bool robe = look is >= 10 and <= 16;
            if (robe && Example(EquipSlot.Head, look % 3 + 1) is { } helm && look > 11) suit[EquipSlot.Head] = helm.Id;
            if (robe && !suit.ContainsKey(EquipSlot.Chest)) _errors.Add("No robe in the game uses material " + look);
            for (int i = 0; i < bodies.Count; i++)
            {
                var (root, state, armor, hand, code) = bodies[i];
                var worn = (Dictionary<EquipSlot, string>)state.EquippedItemIds;
                worn.Clear();
                foreach (var (slot, id) in suit) worn[slot] = id;
                if (name != "bare") worn[EquipSlot.OffHand] = i % 4 == 3 ? weapon.Id : shields[(i + look) % shields.Count].Id;
                armor.Apply(root, state);
                hand.Apply(root, state, _root);
                if (armor.Missing > 0) _errors.Add($"{code} {name}: {armor.Missing} surfaces missing");
                if (name == "bare" && armor.Count + armor.Meshes.Length > 0) _errors.Add($"{code} still shows gear after taking it off");
                // EverQuest made no robes and no helmets for the Vah Shir. A robe shows as cloth.
                bool fur = code is "kem" or "kef";
                if (fur && name != "bare" && armor.Count == 0) _errors.Add($"{code} {name}: still in bare fur");
                if (fur && armor.Meshes != "") _errors.Add($"{code} {name}: wears {armor.Meshes}, which is only a mane");
                if (robe && !fur && !armor.Meshes.Contains("_00")) _errors.Add($"{code} {name}: no robe");
                if (!fur && suit.ContainsKey(EquipSlot.Head) && look is >= 1 and <= 3 && !armor.Meshes.Contains($"_0{look}")) _errors.Add($"{code} {name}: no helmet");
                // Only the two races that can be monks have the monk armor.
                if (look >= 17 && (look != 23 || code is "hum" or "huf" or "ikm" or "ikf") && !fur && armor.Fallbacks > 0) _errors.Add($"{code} {name}: {armor.Fallbacks} surfaces show the older armor");
                if (name != "bare" && hand.Model == "") _errors.Add($"{code} {name}: nothing in the off hand");
            }
            if (capture != null) await capture("look-" + name, .3);
        }
        if (capture != null)
        {
            // Something different in both hands of the first men, from nearby.
            string[] models = { "it1", "it36", "it52", "it63", "it56", "it11502", "it11501", "it6", "it15" };
            for (int i = 0; i < Math.Min(7, bodies.Count); i++)
            {
                var (root, state, _, hand, _) = bodies[i];
                var worn = (Dictionary<EquipSlot, string>)state.EquippedItemIds;
                worn.Clear();
                ItemDef Pick(int n) => ItemDatabase.All.First(w => w.WeaponVisual?.EqModelCode == models[n % models.Length]);
                worn[EquipSlot.OffHand] = Pick(i + 1).Id;
                hand.Apply(root, state, _root);
                if (EqWeaponModels.TryLoad(_root, Pick(i).WeaponVisual, null, out _, out _, out _) is { } main) EqWeaponModels.AttachToBone(root, main, EqWeaponModels.MainHandBone);
            }
            camera.Size = 3.4f;
            camera.Position = new Vector3(-3.1f, 4.1f, 20);
            await capture("look-hands", .3);
        }
        stage.QueueFree();
    }
}

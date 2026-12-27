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
/// every material, and with a display it also takes pictures.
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
        _errors.AddRange(Items(_root));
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
        foreach (ItemDef item in ItemDatabase.All)
        {
            if (item.WeaponVisual is { } held && index != null &&
                (EqWeaponModels.ResolveEquipment(index, held, out string code) == null || item.HasSourcedLook && !code.Equals(held.EqModelCode, StringComparison.OrdinalIgnoreCase)))
                errors.Add($"{item.Name} has no model {held.EqModelCode}");
            if (item.ArmorVisual is { } worn && (worn.Look is < 0 or > 16 or (> 4 and < 10) || !Regex.IsMatch(worn.TintHex, "^#[0-9A-F]{6}$", RegexOptions.IgnoreCase)))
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
            if (Example(slot, slot != EquipSlot.Chest && look >= 10 ? 1 : look, colored) is { } item) suit[slot] = item.Id;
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

    private async Task Bodies()
    {
        var stage = new Node3D();
        parent.AddChild(stage);
        stage.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(.35f, .38f, .42f), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = .6f } });
        stage.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-35, 25, 0), LightEnergy = .5f });
        var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 6.4f, Position = new Vector3(0, 2.7f, 20) };
        stage.AddChild(camera);
        camera.MakeCurrent();

        var bodies = new List<(Node3D Root, CharacterState State, ArmorTextures Armor, EqOffHand Hand, string Code)>();
        foreach (GenderId gender in new[] { GenderId.Male, GenderId.Female })
            foreach (RaceId race in Enum.GetValues<RaceId>())
            {
                ClassId job = CharacterCreationRules.GetAvailableClasses(race)[0];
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
                     .Concat(Enumerable.Range(10, 7).Select(n => ("robe" + n, n, false))))
        {
            var suit = name == "bare" ? new() : Suit(look, colored);
            if (look >= 10 && Example(EquipSlot.Head, look % 3 + 1) is { } helm && look > 11) suit[EquipSlot.Head] = helm.Id;
            if (look >= 10 && !suit.ContainsKey(EquipSlot.Chest)) _errors.Add("No robe in the game uses material " + look);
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
                if (look >= 10 && !armor.Meshes.Contains("_00")) _errors.Add($"{code} {name}: no robe");
                if (suit.ContainsKey(EquipSlot.Head) && look is >= 1 and <= 3 && !armor.Meshes.Contains($"_0{look}")) _errors.Add($"{code} {name}: no helmet");
                if (name != "bare" && hand.Model == "") _errors.Add($"{code} {name}: nothing in the off hand");
            }
            if (capture != null) await capture("look-" + name, .3);
        }
        if (capture != null)
        {
            // Something different in both hands of the first men, from nearby.
            string[] models = { "it1", "it36", "it52", "it63", "it56", "it11502", "it11501", "it6", "it15" };
            for (int i = 0; i < 7; i++)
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

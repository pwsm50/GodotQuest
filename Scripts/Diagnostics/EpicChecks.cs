using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Every epic weapon has its effect, copies for other people have it too, and only the nearest ones give light. With a display it
/// takes pictures of each in a human's hand, at rest and in a swing, and of a crowd that holds them all. CAMP_CHECK_LOOKS=epics.
/// CAMP_CHECK_FEEL_ONLY=epics looks at the player in the world, and CAMP_CHECK_ONLINE_ONLY=epics at the player and somebody else on a server.
/// CAMP_CHECK_HOLD_MODELS narrows the pictures down to some items, by their ids, or to the "crowd".
/// </summary>
internal sealed class EpicChecks(Node parent, string root, Func<string, double, Task>? capture)
{
    private const int Crowd = 40;
    private static readonly string[] Epics =
    {
        "singing_short_sword", "water_sprinkler_of_nem_ankh", "nature_walkers_scimitar", "staff_of_the_serpent", "orb_of_mastery", WeaponLooks.FistsItem,
        "scythe_of_the_shadowed_soul", "fiery_defender", "swiftwind", "earthcaller", "ragebringer", "innoruuks_curse", "spear_of_fate",
        "blade_of_tactics", "blade_of_strategy", "jagged_blade_of_war", "staff_of_the_four", "claw_of_the_savage_spirit", "claw_of_the_savage_spirit_8496",
    };
    private readonly List<string> _errors = new();

    internal async Task<bool> Run()
    {
        Models();
        await Lights();
        await Sheet();
        string only = OS.GetEnvironment("CAMP_CHECK_HOLD_MODELS");
        if (capture != null)
        {
            foreach (string id in only == "" ? Epics : only.Split(',').Intersect(Epics)) await Pictures(id);
            if (only is "" or "crowd") await Together();
        }
        foreach (string error in _errors) GD.PrintErr("EPIC: " + error);
        GD.Print($"EPIC {Epics.Length} weapons, {_errors.Count} faults");
        return _errors.Count == 0;
    }

    private void Models()
    {
        foreach (string id in Epics)
        {
            if (ItemDatabase.Get(id) is not { } item) { _errors.Add($"no item {id}"); continue; }
            if (id == WeaponLooks.FistsItem) continue;
            if (Load(item) is not { } model) { _errors.Add($"no model for {id} ({item.WeaponVisual?.EqModelCode})"); continue; }
            // Others hold a copy, see ActorModels.Held.
            var copy = (Node3D)model.Duplicate();
            foreach (var (kind, one) in new[] { ("model", model), ("copy", copy) })
            {
                parent.AddChild(one);
                var effect = one.GetNodeOrNull<WeaponEffect>("Effect");
                if (effect == null || WeaponLooks.Get(effect.Look) is not { } look || effect.Parts != (look.Auras.Length, look.Motes.Length)) _errors.Add($"{id}, {kind}: shows {effect?.Parts}");
                var flame = one.GetNodeOrNull<HeldFlame>("Flame");
                if ((flame != null) != (id == "fiery_defender") || flame is { Size.X: 0 }) _errors.Add($"{id}, {kind}: flame {flame?.Size}");
                parent.RemoveChild(one);
                one.Free();
            }
        }
        var gloves = ItemDatabase.Get(WeaponLooks.FistsItem);
        var staff = ItemDatabase.Get("staff_of_the_serpent");
        Fists("bare hands", 2, null);
        Fists("two-handed staff", staff!.WeaponVisual!.IsTwoHanded ? 0 : 1, staff);

        void Fists(string what, int expected, ItemDef? main)
        {
            var body = Body(out _);
            int hands = EqFists.Attach(body, slot => slot == EquipSlot.Hands ? gloves : slot == EquipSlot.MainHand ? main : null).Count();
            if (hands != expected) _errors.Add($"Celestial Fists with {what}: on {hands} hands");
            body.Free();
        }
    }

    private async Task Lights()
    {
        var stage = new Node3D();
        var camera = new Camera3D();
        stage.AddChild(camera);
        for (int i = 0; i < Crowd; i++) stage.AddChild(new WeaponEffect { Look = "it148", Position = new Vector3(i, 0, -3) });
        parent.AddChild(stage);
        camera.MakeCurrent();
        await parent.ToSignal(parent.GetTree().CreateTimer(.6), SceneTreeTimer.SignalName.Timeout);
        if (WeaponEffect.Shining is < 1 or > 8) _errors.Add($"{WeaponEffect.Shining} weapons give light at once");
        stage.Free();
    }

    /// <summary>The character sheet shows it too, but lights nothing.</summary>
    private async Task Sheet()
    {
        var layer = new CanvasLayer { Layer = 120 };
        parent.AddChild(layer);
        layer.AddChild(new ColorRect { Size = new Vector2(1720, 720), Color = new Color(.1f, .1f, .12f) });
        string[] shown = { "singing_short_sword", WeaponLooks.FistsItem, "innoruuks_curse", "fiery_defender" };
        for (int i = 0; i < shown.Length; i++)
        {
            var doll = new UI.CharacterDollView { CustomMinimumSize = Vector2.Zero, Position = new Vector2(i * 250, 0), Size = new Vector2(250, 600) };
            doll.SetAutoRotate(false);
            layer.AddChild(doll);
            doll.SetCharacter(Bearer(shown[i]), root);
            var effects = Effects(doll);
            if (effects.Count != Expected(shown[i]) || effects.Any(e => e.HasNode("Light"))) _errors.Add($"character sheet with {shown[i]}: {effects.Count} effects");
        }
        if (capture != null) await capture("epic-sheet", 5);
        layer.QueueFree();
    }

    private static int Expected(string id) => id == WeaponLooks.FistsItem ? 2 : 1;

    private static List<WeaponEffect> Effects(Node body) => NearMobTemplate.FindAll<WeaponEffect>(body).Where(e => !e.IsQueuedForDeletion() && !Leaving(e)).ToList();

    private static bool Leaving(Node node) => node.GetParent() is { } above && (above.IsQueuedForDeletion() || Leaving(above));

    private static CharacterState Bearer(string id)
    {
        var bearer = GameplaySession.StandIn(new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Bard, (byte)GenderId.Male, 0, 50));
        ((Dictionary<EquipSlot, string>)bearer.EquippedItemIds)[id == WeaponLooks.FistsItem ? EquipSlot.Hands : id == "claw_of_the_savage_spirit_8496" ? EquipSlot.OffHand : EquipSlot.MainHand] = id;
        return bearer;
    }

    /// <summary>The player in the world takes up every epic weapon, and on a server somebody else does.</summary>
    internal static async Task<bool> World(GameplaySession game, WorldSession world, OnlineClient? friend, Action<Vector3>? walk, Func<string, double, Task>? capture)
    {
        int failures = 0;
        void Check(bool ok, string text) { GD.Print($"EPIC {(ok ? "ok  " : "FAIL")} {text}"); if (!ok) failures++; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var here = world.Player!.GlobalPosition;
        foreach (string id in Epics.Append(""))
        {
            var bearer = id == "" ? GameplaySession.StandIn(new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Bard, (byte)GenderId.Male, 0, 50)) : Bearer(id);
            int expected = id == "" ? 0 : Expected(id);
            game.Equipment.Refresh(bearer);
            await Wait(.2);
            Check(Effects(world.Player.ModelRoot).Count == expected, $"the player with {(id == "" ? "empty hands" : id)}: {Effects(world.Player.ModelRoot).Count} effects");
            if (friend != null)
            {
                string gear = WornGear.Of(bearer).Items;
                friend.Look(new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Bard, (byte)GenderId.Male, 0, 50, gear));
                walk!(here + new Vector3(1.5f, 0, 1f));
                for (int i = 0; i < 50 && game.OtherPlayers.FirstOrDefault()?.Gear?.Items != gear; i++) await Wait(.1);
                await Wait(.2);
                var body = game.OtherPlayers.FirstOrDefault() is { } other ? game.Actors.BodyOf(other.Id) : null;
                var seen = body == null ? new() : Effects(body);
                Check(seen.Count == expected && seen.All(e => e.Parts.Volumes > 0 && e.Parts.Motes > 0), $"another player with {(id == "" ? "empty hands" : id)}: {seen.Count} effects");
            }
            if (capture != null && id is "singing_short_sword" or WeaponLooks.FistsItem or "fiery_defender") await capture($"epic-world-{(friend == null ? "alone" : "online")}-{id}", 4);
        }
        game.Equipment.Refresh(game.Character);
        return failures == 0;
    }

    private async Task Pictures(string id)
    {
        foreach (string pose in new[] { "rest", "swing" })
        {
            var stage = Stage( new Vector3(-.25f, 1.7f, 3.5f), new Vector3(-.25f, 1.5f, 0));
            var player = Hold(stage, id, Vector3.Zero);
            // A fight repeats the swing, and the picture falls in the middle of one.
            string clip = NearMobTemplate.PickClip(player, pose == "rest" ? AvatarAnimState.Idle : AvatarAnimState.Attack, out double length)!;
            player.GetAnimation(clip).LoopMode = Animation.LoopModeEnum.Linear;
            player.Play(clip);
            await capture!($"epic-{id}-{pose}", pose == "rest" ? 5 : length * 3.45);
            stage.QueueFree();
        }
    }

    /// <summary>Everybody with an epic weapon at once, and what that costs. Only a real graphics card gives meaningful numbers.</summary>
    private async Task Together()
    {
        var stage = Stage( new Vector3(0, 3.2f, 6.5f), new Vector3(0, 1f, -2));
        for (int i = 0; i < Crowd; i++)
        {
            var player = Hold(stage, Epics[i % Epics.Length], new Vector3((i % 8 - 3.5f) * 1.15f, 0, -(i / 8) * 1.4f));
            player.Play(NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out _));
        }
        await capture!("epic-crowd", 3);
        var view = parent.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(view, true);
        foreach (bool shown in new[] { true, false })
        {
            foreach (var effect in NearMobTemplate.FindAll<WeaponEffect>(stage)) effect.Visible = shown;
            double gpu = 0, cpu = 0;
            for (int i = 0; i < 40; i++)
            {
                await parent.ToSignal(parent.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (i < 10) continue;
                gpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(view) / 30;
                cpu += RenderingServer.ViewportGetMeasuredRenderTimeCpu(view) / 30;
            }
            GD.Print($"EPIC crowd of {Crowd}, effects {(shown ? "on" : "off")}: graphics card {gpu:0.0} ms, processor {cpu:0.00} ms");
        }
        stage.QueueFree();
    }

    private Node3D Stage(Vector3 eye, Vector3 at)
    {
        bool day = OS.GetEnvironment("CAMP_CHECK_EPIC_DAY") != "";
        var stage = new Node3D();
        stage.AddChild(new WorldEnvironment { Environment = new Godot.Environment { TonemapMode = Godot.Environment.ToneMapper.Filmic, TonemapExposure = 1.02f, BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = day ? new Color(.45f, .62f, .8f) : new Color(.06f, .08f, .07f), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color(.55f, .58f, .65f), AmbientLightEnergy = day ? 1.4f : .8f } });
        stage.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-50, 30, 0), LightEnergy = day ? 1.3f : .5f });
        stage.AddChild(new MeshInstance3D { Mesh = new PlaneMesh { Size = Vector2.One * 24, Material = new StandardMaterial3D { AlbedoColor = new Color(.16f, .2f, .12f), Roughness = 1 } } });
        parent.AddChild(stage);
        var camera = new Camera3D { Position = eye, Fov = 45 };
        stage.AddChild(camera);
        camera.LookAt(at);
        camera.MakeCurrent();
        return stage;
    }

    private AnimationPlayer Hold(Node3D stage, string id, Vector3 at)
    {
        var holder = new Node3D { Scale = Vector3.One * .36f, RotationDegrees = new Vector3(0, -75, 0), Position = at + Vector3.Up };
        // The player comes before the weapon, which can bring clips of its own.
        var body = Body(out var player);
        holder.AddChild(body);
        stage.AddChild(holder);
        var item = ItemDatabase.Get(id)!;
        if (id == WeaponLooks.FistsItem) _ = EqFists.Attach(body, slot => slot == EquipSlot.Hands ? item : null).Count();
        else if (Load(item) is { } held) EqWeaponModels.AttachToBone(body, held, EqWeaponModels.MainHandBone);
        return player;
    }

    private Node3D? Load(ItemDef item) => EqWeaponModels.TryLoad(root, item.WeaponVisual, null, out _, out _, out _);

    private Node3D Body(out AnimationPlayer player)
    {
        var body = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, "hum")!.ModelPath, 0, "hum", null, out string error) ?? throw new InvalidOperationException(error);
        player = NearMobTemplate.FindFirst<AnimationPlayer>(body)!;
        return body;
    }
}

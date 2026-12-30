using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Night vision, what creatures wear and hold, items on the ground, skill icons and the click of buttons.
/// CAMP_CHECK_FEEL_ONLY=looks with --zone. With a display it also takes pictures, the night ones once for each kind of eyes.
/// </summary>
internal static class LooksChecks
{
    private static bool _ok;
    private static void Check(bool good, string text) { GD.Print($"LOOKS {(good ? "ok  " : "FAIL")} {text}"); _ok &= good; }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        _ok = true;
        async Task Frames(int count) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        Eyes(game);
        Masks();
        await Lights(game, world, Frames, capture);
        var drawn = AbilityDatabase.All.Where(a => !GameIcons.SpellTable.ContainsKey(a.Id)).ToArray();
        GD.Print($"LOOKS still with a drawn symbol: {string.Join(", ", drawn.Select(a => a.Name).Distinct())}");
        Check(!drawn.Any(a => a.Kind != AbilityKind.Ability || a.HasFlag(CombatEngine.StrikeFlag) || a.Name is "Taunt" or "Track" or "Hide" or "Sneak" or "Mend" or "Melody"), "spells, songs and fighting skills have icons");

        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        var (spot, way, ground) = ShadowmanChecks.Clearing(game, world);
        var side = way.Cross(Vector3.Up);
        player.TeleportTo(spot - way * 6.5f - side * 6f);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);

        var homes = new Dictionary<int, string>();
        var types = ZonePopulation.Codes.Order().SelectMany(z => (ZonePopulation.Load(z) ?? ZonePopulation.LoadQuests(z)).Types.Values.Select(t => { homes.TryAdd(t.Id, z); return t; })).Where(t => !t.Unseen && t.Name.Length > 0).DistinctBy(t => t.Id).ToList();
        var geared = types.Where(t => CreatureGear.Of(t.Id) != null).ToList();
        Check(geared.Count > 500, $"{geared.Count} of {CreatureGear.Count} kinds with gear of their own live in a zone");
        if (EqWeaponModels.LoadIndex(world.AssetsRoot) is { Equipment.Count: > 0 } index)
        {
            var codes = CreatureGear.All.Values.SelectMany(g => new[] { g.Main, g.Off }).Concat(DroppedItems.All.Select(CreatureGear.OnGround)).Where(c => c != "").Distinct().ToArray();
            var gone = codes.Where(c => EqWeaponModels.ResolveEquipment(index, new WeaponVisualDef { EqModelCode = c }, out string found) == null || found != c).ToArray();
            Check(gone.Length == 0, $"{codes.Length} models to hold and to lie on the ground exist {string.Join(' ', gone)}");
        }

        var living = game.Content.Npcs.Where(n => n.IsAlive).ToArray();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        foreach (var npc in living) LootTables.InHands(world.ZoneCode, npc);
        double hands = clock.Elapsed.TotalMilliseconds;
        clock.Restart();
        game.CaptureWorld("check");
        double save = clock.Elapsed.TotalMilliseconds;
        GD.Print($"LOOKS {living.Length} creatures: {hands:0.00} ms to look into all hands, {save:0.00} ms to note the zone for a save");
        Check(hands < 5 + .05 * living.Length, "looking into hands is quick");

        int made = 0;
        SpawnedNpc Place(CreatureType type, float along, float back = 0)
        {
            var at = spot + side * along + way * back;
            at = ground(at) ?? at;
            var npc = game.SpawnForTest(new NpcDef
            {
                Id = $"debug_looks_{made++}", RespawnSeconds = float.PositiveInfinity, SummonedAs = homes[type.Id] + "/" + type.Id,
                OffsetX = at.X - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y,
            }.As(type, 1));
            // Only what its kind always has, whatever it might drop.
            npc.LootSeed = SpawnedNpc.NoLoot;
            npc.Yaw = MathF.Atan2(-way.X, -way.Z);
            return npc;
        }

        // Robes of different colors, somebody with a weapon and a shield, and somebody in mixed armor.
        CreatureGear Gear(CreatureType t) => CreatureGear.Of(t.Id)!;
        int Chest(CreatureType t) => Gear(t).At(EquipSlot.Chest)?.ArmorVisual?.Look ?? 0;
        var robed = geared.Where(t => Chest(t) is >= 10 and <= 16).DistinctBy(t => Gear(t).Look).DistinctBy(t => t.Model).Take(3);
        var armed = geared.Where(t => Gear(t).Main != "" && EqWeaponModels.IsShield(Gear(t).Off)).DistinctBy(t => t.Model).Take(2);
        var mixed = geared.Where(t => Gear(t).IsDressed && Chest(t) < 10).DistinctBy(t => t.Model).Take(2);
        var cast = robed.Concat(armed).Concat(mixed).ToArray();
        var people = cast.Select((t, i) => (Type: t, Npc: Place(t, (i - (cast.Length - 1) / 2f) * 1.7f))).ToArray();
        await Frames(4);
        bool real = game.Actors.HeldModel(DroppedItems.NoModel) is { } probe;
        if (!real) GD.Print("LOOKS there are no EverQuest models here, so hands and the ground show nothing of their own");
        foreach (var (type, npc) in people)
        {
            var gear = Gear(type);
            string[] wanted = LootTables.InHands(world.ZoneCode, npc) ?? ["", ""], shown = game.Actors.InHands(npc.Id);
            string wears = string.Join(' ', ContentWorldRenderer.BodyTextures(game.Actors.BodyOf(npc.Id)!).Select(Path.GetFileNameWithoutExtension).Distinct().Order());
            GD.Print($"LOOKS {type.Id} {type.Name} ({type.Model}) holds [{string.Join(' ', shown)}], gear {gear.Look}, wears {wears}");
            if (!real || !NearMobTemplate.FindAll<Skeleton3D>(game.Actors.BodyOf(npc.Id)!).Any(k => k.FindBone(EqWeaponModels.MainHandBone) >= 0)) continue;
            if (Chest(type) is >= 10 and <= 16) Check(wears.Contains("clk"), $"{type.Name} wears a robe");
            else if (gear.IsDressed) Check(wears.Contains($"{type.Model}ch{Chest(type):00}", StringComparison.OrdinalIgnoreCase), $"{type.Name} wears armor {Chest(type)}");
            Check(shown.Length == wanted.Count(w => w != ""), $"{type.Name} shows what it holds ({string.Join('+', wanted)})");
            Check(!EqWeaponModels.IsShield(wanted[1]) || shown.Any(s => s.StartsWith(EqWeaponModels.ShieldBone)), $"{type.Name} carries a shield on the arm");
        }

        // The same person as a corpse, sent to another player as text.
        var (dressed, one) = people.First(p => Gear(p.Type).IsDressed);
        var over = GameIcons.SpellTable.Keys.Where(id => AbilityDatabase.Get(id) == null && !id.StartsWith(AlternateAbilities.Prefix)).ToArray();
        Check(over.Length == 0, $"no icon is left over {string.Join(" ", over)}");
        var body = Remains.Of(world.ZoneCode, one);
        body = JsonSerializer.Deserialize<Remains>(JsonSerializer.Serialize(body))!;
        Check(body.Kind == dressed.Id, "a corpse still knows what it wore after going to another player");

        // The skeleton whose bone for a shield stands at an angle, and the bone of a person.
        var bones = new Skeleton3D();
        bones.AddBone("foforearml");
        bones.AddBone("shield_point");
        bones.SetBoneParent(1, 0);
        var tilted = new Basis(new Vector3(.67f, -.44f, -.59f), new Vector3(.10f, .85f, -.52f), new Vector3(.73f, .29f, .62f));
        bones.SetBoneRest(1, new Transform3D(tilted, new Vector3(.44f, .19f, -.19f)));
        var painted = (tilted.Orthonormalized() * EqWeaponModels.OnForearm(bones, 1) * Vector3.Forward).Normalized();
        Check(painted.Dot(new Vector3(0, .19f, -.19f).Normalized()) > .99f, "a shield lies on the outside of a skeleton's arm");
        bones.Free();

        await OnGround(game, spot, way, side, ground, real);
        await Clicks(game);

        if (capture != null)
        {
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            var camera = new Camera3D { Fov = 55 };
            game.AddChild(camera);
            camera.MakeCurrent();
            var before = GameClock.Fixed;
            async Task At(double hour) { GameClock.Fixed = 5 * 1440 + (long)(hour * 60); await game.ToSignal(game.GetTree().CreateTimer(1.2), SceneTreeTimer.SignalName.Timeout); }
            camera.GlobalPosition = spot - way * 7.5f + Vector3.Up * 2f;
            camera.LookAt(spot + Vector3.Up * .9f);
            await At(13);
            await capture($"looks-{world.ZoneCode}-people", .2);
            foreach (var ((type, npc), i) in people.Where(p => EqWeaponModels.IsShield(Gear(p.Type).Off)).Select((p, i) => (p, i)))
            {
                var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
                float tall = game.Actors.GetActorHeight(npc.Id);
                // From the front, a little to its left, where the shield is.
                camera.GlobalPosition = at - way * tall * 1.5f - side * tall * .9f + Vector3.Up * tall * .7f;
                camera.LookAt(at + Vector3.Up * tall * .5f);
                await capture($"looks-{world.ZoneCode}-shield{i}", .2);
            }
            camera.GlobalPosition = spot - way * 5.2f + Vector3.Up * 1.3f;
            camera.LookAt(spot - way * 3f);
            await capture($"looks-{world.ZoneCode}-ground", .2);
            camera.GlobalPosition = spot - way * 7.5f + Vector3.Up * 2f;
            camera.LookAt(spot + Vector3.Up * 1.6f);
            foreach (var (spell, name) in new[] { (0, "human"), (65, "infravision"), (66, "ultravision") })
            {
                See(game, spell, 0);
                await At(0);
                await capture($"looks-{world.ZoneCode}-night-{name}", .2);
            }
            See(game, 0, 0);
            GameClock.Fixed = before;
            camera.QueueFree();
        }
        GD.Print($"LOOKS {(_ok ? "passed" : "failed")}");
        return _ok;
    }

    /// <summary>What shines on somebody, worn, in the pack and in a bag.</summary>
    private static async Task Lights(GameplaySession game, WorldSession world, Func<int, Task> frames, Func<string, double, Task>? capture)
    {
        ItemDef Item(int eq) => ItemDatabase.All.First(i => i.EqNumber == eq);
        var (stone, greater, lantern, eye) = (Item(10300), Item(10400), Item(13004), Item(10307));
        Check((stone.Light, greater.Light, lantern.Light, eye.Light) == (10, 11, 6, 12), "lightstones, a lantern and a fire beetle eye have their lights");
        var slots = game.Character.Inventory.Root.Slots;
        var before = slots.ToArray();
        var held = new[] { EquipSlot.MainHand, EquipSlot.OffHand }.Where(game.Character.EquippedItemIds.ContainsKey).Select(s => (Slot: s, Id: game.Character.EquippedItemIds[s])).ToArray();
        CarriedLight? Light() => world.Player!.GetNodeOrNull<CarriedLight>("CarriedLight");
        try
        {
            Array.Clear(slots);
            foreach (var (slot, _) in held) game.Character.Unequip(slot);
            await frames(2);
            Check(ItemLight.Of(game.Character) == 0 && Light() == null, "nobody shines without such an item");
            if (capture != null) { GameClock.SkipTo(0); await capture("looks-light-none", 1); }
            slots[0] = new() { Id = stone.Id };
            await frames(2);
            Check(Light() is { Kind: 10, Visible: true }, "a lightstone in the pack shines");
            float reach = Light()?.OmniRange ?? 0;
            slots[1] = new() { Id = greater.Id };
            await frames(2);
            Check(Light() is { Kind: 11 } more && more.OmniRange > reach, "a greater one beside it wins, and reaches farther");
            if (capture != null) await capture("looks-light-greater", 1);
            slots[0] = new() { Id = eye.Id }; slots[1] = null;
            await frames(2);
            Check(Light() is { Kind: 12 } red && red.LightColor.R > red.LightColor.B, "a fire beetle eye shines red");
            if (capture != null) await capture("looks-light-eye", 1);
            slots[0] = new() { Id = lantern.Id };
            Check(ItemLight.Of(game.Character) == 0, "a lantern in the pack stays dark");
            Check(game.Character.Equip(lantern.Id, EquipSlot.OffHand), "the lantern fits the second hand");
            await frames(2);
            Check(Light() is { Kind: 6 }, "a lantern in the hand shines");
            game.Character.Unequip(EquipSlot.OffHand);
            game.Character.Equip(Item(13002).Id, EquipSlot.OffHand);
            Check(ItemLight.Of(game.Character) == 0, "a torch in the hand has only the light of its flame");
        }
        finally
        {
            before.CopyTo(slots, 0);
            game.Character.Unequip(EquipSlot.OffHand);
            foreach (var (slot, id) in held) game.Character.Equip(id, slot);
        }
        await frames(2);
    }

    private static void Masks()
    {
        // A rope across an orange picture, with an orange speck in the rope.
        const int Side = 64;
        byte[] Rope(byte alpha)
        {
            var picture = new byte[Side * Side * 4];
            for (int i = 0; i < Side * Side; i++)
            {
                bool rope = i % Side is >= 28 and < 36 && i != 20 * Side + 31;
                (picture[i * 4], picture[i * 4 + 1], picture[i * 4 + 2], picture[i * 4 + 3]) = rope ? ((byte)230, (byte)190, (byte)150, (byte)255) : ((byte)150, (byte)105, (byte)50, alpha);
            }
            return picture;
        }
        var orange = LostMasks.Of("tm_cazfrope")!;
        var solid = Rope(255);
        float cut = LostMasks.Cut(solid, Side, Side, orange);
        Check(MathF.Abs(cut - 56f / 64) < .001f && solid[3] == 0 && solid[(20 * Side + 31) * 4 + 3] == 255, "the background around a rope is cut out, and a speck in it stays");
        // Two copies of one picture on different dark colors, with cloth as dark as either in the middle.
        foreach (byte red in new byte[] { 24, 0 })
        {
            var cloth = new byte[Side * Side * 4];
            for (int i = 0; i < Side * Side; i++)
            {
                int x = i % Side, y = i / Side;
                bool within = x is >= 8 and < 56 && y is >= 8 and < 56, dark = x is >= 24 and < 40 && y is >= 24 and < 40;
                (cloth[i * 4], cloth[i * 4 + 1], cloth[i * 4 + 3]) = (within && !dark ? (byte)120 : red, red == 24 && (!within || dark) ? (byte)4 : (byte)0, (byte)255);
            }
            float share = LostMasks.Cut(cloth, Side, Side, LostMasks.Of("tm_cdbedsd")!);
            Check(cloth[3] == 0 && cloth[(32 * Side + 32) * 4 + 3] == 255 && MathF.Abs(share - (1 - 48f * 48 / (64 * 64))) < .001f, $"dark cloth stays, and the background of red {red} goes");
        }
        Check(LostMasks.Cut(Rope(0), Side, Side, orange) == 0 && LostMasks.Of("tm_treebark") == null, "pictures that have their transparency are left alone");
        bool Drawn(string name) => TextureFactory.CreateMaterial(new CampCheck.Shared.MaterialMeta { Name = name, AlphaMode = 1 }, null).AlbedoColor.A > 0f;
        Check(!Drawn("t50_translayer") && !Drawn("d_1transp") && Drawn("d_inurn") && Drawn("t50_falls1"), "stand-in pictures for see-through surfaces are not drawn, and others are");
    }

    private static void Eyes(GameplaySession game)
    {
        var none = Enum.GetValues<RaceId>().Where(r => ClassicCharacterData.SightOf(r) == NightSight.None);
        Check(string.Join(' ', none) == "Human Barbarian Erudite" && ClassicCharacterData.SightOf(RaceId.DarkElf) == NightSight.Ultravision && ClassicCharacterData.SightOf(RaceId.Troll) == NightSight.Infravision,
            "humans, barbarians and erudites see nothing special at night, dark elves see best");

        var who = game.Character;
        Check(who.Race == RaceId.Human && who.NightSight == NightSight.None, "a human without spells");
        See(game, 65, 0);
        Check(who.NightSight == NightSight.Infravision, "a human with infravision");
        See(game, 0, 6);
        Check(who.NightSight == NightSight.Ultravision, "a human who looks like a dark elf");
        See(game, 0, 0);
        Check(who.NightSight == NightSight.None, "it ends with the spell");

        var sights = AbilityDatabase.All.Where(a => a.Spell is { } spell && spell.Effects.Any(e => e.Kind is 65 or 66)).Select(a => a.Name).Distinct().ToArray();
        Check(sights.Length > 3, $"{sights.Length} spells give sight: {string.Join(", ", sights)}");

        float Gray(Color c) => c.R * .3f + c.G * .59f + c.B * .11f;
        foreach (string zone in new[] { "qeynos", "gfaydark", "gukbottom", "fearplane" })
        {
            float Lit(float hour, NightSight eyes) => SkyLook.Of(ZoneMood.Of(zone), hour, default).For(eyes) is var l ? Gray(l.Ambient) * l.AmbientEnergy : 0;
            float human = Lit(0, NightSight.None), dwarf = Lit(0, NightSight.Infravision), elf = Lit(0, NightSight.Ultravision);
            Check(human > .1f && dwarf > human * 1.1f && elf > dwarf * 1.1f, $"{zone} at midnight: {human:0.00} human, {dwarf:0.00} infravision, {elf:0.00} ultravision");
            Check(Lit(13, NightSight.Ultravision) <= 1.25f * Lit(13, NightSight.None) || zone != "qeynos", $"{zone} at one in the afternoon looks nearly the same to all");
        }
    }

    /// <summary>Gives the player a spell with this sight, or the shape of this race, and takes the last one away.</summary>
    private static void See(GameplaySession game, int spell, int race)
    {
        game.Character.RemoveEffect("looks");
        if (spell != 0 || race != 0)
            game.Character.AddEffect(new ActiveEffect
            {
                Id = "looks", IllusionRace = race, DurationSeconds = 600, RemainingSeconds = 600,
                NightSight = spell switch { 65 => NightSight.Infravision, 66 => NightSight.Ultravision, _ => NightSight.None },
            });
    }

    private static async Task OnGround(GameplaySession game, Vector3 spot, Vector3 way, Vector3 side, Func<Vector3, Vector3?> ground, bool real)
    {
        var items = DroppedItems.All.OrderByDescending(i => CreatureGear.OnGround(i) != DroppedItems.NoModel).DistinctBy(CreatureGear.OnGround).Take(5).Append(0).Where(i => i > 0).ToList();
        items.Add(DroppedItems.All.First(i => CreatureGear.OnGround(i) == DroppedItems.NoModel));
        int n = 0;
        foreach (int item in items.Distinct())
        {
            var at = spot - way * 3f + side * (n++ - 2.5f) * .8f;
            at = ground(at) ?? at;
            var thing = new GroundThing { Item = item };
            game.ShowOnGroundForTest(thing, at);
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            var box = game.GroundBoxForTest(thing);
            string? model = game.GroundModelForTest(thing);
            GD.Print($"LOOKS on the ground: {QuestRecord.NameOf(item)} as {model ?? "a bag"}, {box.Size}");
            Check(!real || model == CreatureGear.OnGround(item), $"{QuestRecord.NameOf(item)} has its model");
            Check(MathF.Abs(box.Position.Y - at.Y) < .06f && box.Size.Length() is > .1f and < 4f, $"it lies on the ground ({box.Position.Y - at.Y:0.00} m)");
        }
    }

    private static async Task Clicks(GameplaySession game)
    {
        var layer = new CanvasLayer { Layer = 120 };
        var button = new Button { Text = "Check", Position = new Vector2(40, 40), Size = new Vector2(120, 40) };
        layer.AddChild(button);
        game.AddChild(layer);
        var sounds = game.GetTree().Root.FindChild("ButtonSounds", true, false) as ButtonSounds;
        async Task Click(Vector2 at)
        {
            var view = game.GetViewport();
            view.PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true);
            foreach (bool down in new[] { true, false }) view.PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true);
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        int before = sounds?.Clicks ?? -1;
        await Click(new Vector2(90, 60));
        Check(sounds?.Clicks == before + 1, "a button clicks once");
        button.Disabled = true;
        await Click(new Vector2(90, 60));
        Check(sounds?.Clicks == before + 1, "a button that is off stays quiet");
        Check(!ButtonSounds.Clicked(game.ActionBar.SlotButtonForTest(0)), "hotbar slots stay quiet");
        if (ClassicSounds.Shared is { Count: > 0 } all) Check(all.Get(ButtonSounds.Sound) != null, "EverQuest's click is there");
        layer.QueueFree();
    }
}

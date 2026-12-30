using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The Sleeper's breastplate and its click: CAMP_CHECK_FEEL_ONLY=prism in a private world, with pictures when there is a display,
/// CAMP_CHECK_ONLINE_ONLY=prism with a second player on a server, and CAMP_CHECK_LOOKS=prism for a picture of every race in it.
/// docs/reference/sleepers-breastplate.md
/// </summary>
internal static class PrismChecks
{
    private const string Races = "hum huf bam baf erm erf elm elf him hif dam daf ham haf dwm dwf trm trf ogm ogf hom hof gnm gnf ikm ikf kem kef";
    private const string Item = "sleepers_breastplate";
    private static readonly ActiveEffect Unseen = new() { Id = "test:unseen", Name = "Invisibility", IsInvisible = true, DurationSeconds = 600 };

    private static int Cracked(Node body) => NearMobTemplate.FindAll<MeshInstance3D>(body).Where(m => m.Mesh != null)
        .Sum(m => Enumerable.Range(0, m.Mesh.GetSurfaceCount()).Count(i => PrismLook.Under(m.GetActiveMaterial(i)) != null));

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"PRISM {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task<bool> Until(Func<bool> done, double seconds) { for (double t = 0; t < seconds && !done(); t += .1) await Wait(.1); return done(); }
        var player = world.Player!;
        var me = game.Character;
        me.DebugUnkillable = true;
        player.InputEnabled = false;
        var item = ItemDatabase.Get(Item)!;
        Check(item is { IsNoDrop: false, IsLore: true, IsMythical: true, ArmorVisual.Prism: true, Click.SpellId: RaidGear.Breastplate } && item.ValueCopper == 0, "it can be traded, is one of a kind, and has no price");
        var (spot, way, _) = ShadowmanChecks.Clearing(game, world);
        me.DebugUnkillable = true;
        player.TeleportTo(spot);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 200).ToArray()) game.Content.Vanish(other);
        // What met the player before that may have stunned them.
        foreach (var left in me.ActiveEffects.Where(e => e.IsDebuff).ToArray()) me.RemoveEffect(left.Id);
        GameClock.SkipTo(14);
        Weather.Force(world.ZoneCode, Falling.Dry, 0);
        EquipmentLookChecks.Dress(me, 3);
        var chest = me.EquippedItemIds.ToDictionary(e => e.Key, e => e.Value);
        me.WearOnly([Item]);
        game.Equipment.Refresh(me);
        await Wait(.6);
        Check(Cracked(player) > 0, $"worn, it shines on {Cracked(player)} surfaces");
        Check(PrismBody.CheckForTest(player).Film == 0 && game.PrismaticForTest() == null, "and nothing else does");
        void Use()
        {
            string said = "";
            void Hear(string text) => said = text;
            game.Combat.Message += Hear;
            Check(game.Combat.TryUseItem(ItemUse.Find(me, Item)!), $"it is used: {said} {(me.IsAlive ? "" : "(dead)")}");
            game.Combat.Message -= Hear;
        }
        PrismaticLook? Look() => game.PrismaticForTest();
        Use();
        Check(await Until(() => Look() is { Amount: >= 1f }, 5), "the light rises");
        await Wait(.3);
        Check(PrismBody.CheckForTest(player) is { Film: > 0, Plain: 0 } && Cracked(player) > 0, $"over the whole body: {PrismBody.CheckForTest(player)}, and the breastplate keeps its own");
        Check(await Until(() => Look() is { HasShadow: true }, 10), "Kerafyrm's shadow falls");
        for (int i = 0; i < 90; i++)
        {
            player.GlobalPosition += way * .07f;
            await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
        }
        Check(Look()!.Prints >= 4, $"steps leave frost: {Look()!.Prints}");

        me.AddEffect(Unseen.Clone());
        await Wait(1);
        Check(Look() is null or { Amount: 0f, HasShadow: false } && GhostLook.CheckForTest(player) is { Ghostly: > 0, Plain: 0 }, $"invisible, nothing gives them away: {GhostLook.CheckForTest(player)}");
        me.RemoveEffect(Unseen.Id);
        Check(await Until(() => Look() is { Amount: >= 1f, HasShadow: true } && PrismBody.CheckForTest(player) is { Film: > 0, Plain: 0 }, 6), "and it comes back with them");
        me.AddEffect(new ActiveEffect { Id = "test:wolf", Name = "Illusion", IllusionRace = 5, DurationSeconds = 600 });
        await Wait(1.5);
        Check(Look() is { Amount: >= 1f } && PrismBody.CheckForTest(player) is { Film: > 0, Plain: 0 }, $"under an illusion: {PrismBody.CheckForTest(player)}");
        me.RemoveEffect("test:wolf");
        await Wait(1.5);
        Check(PrismBody.CheckForTest(player) is { Film: > 0, Plain: 0 } && Cracked(player) > 0, "and out of it");
        me.AddEffect(new ActiveEffect { Id = "test:horse", Name = "Mount", MountSpell = Mounts.All.First().Spell, DurationSeconds = 600 });
        await Wait(1.5);
        Check(PrismBody.CheckForTest(player) is { Film: > 0, Plain: 0 }, $"on a mount: {PrismBody.CheckForTest(player)}");
        if (capture != null) await Pictures("mount", 14);
        me.RemoveEffect("test:horse");
        await Wait(.5);

        if (capture != null)
        {
            await Pictures("day", 14);
            await Pictures("dusk", 18.4);
            await Pictures("night", 0);
        }
        me.WearOnly(chest.Values.ToList());
        me.Inventory.Gain(Item);
        await Wait(1);
        Check(me.IsPrismatic && Cracked(player) == 0 && PrismBody.CheckForTest(player) is { Film: > 0, Plain: 0 }, "in a bag it still shines, over other gear");
        me.RemoveEffect(me.ActiveEffects.First(e => e.IsPrismatic).Id);
        await Until(() => Look() == null, 8);
        Use();
        Check(await Until(() => Look() is { Amount: >= 1f }, 5), "it can be used from the bag");
        me.Inventory.Take(Item);
        await Wait(.2);
        Check(!me.IsPrismatic, "whoever no longer has it no longer shines");
        await Wait(1.5);
        Check(PrismBody.CheckForTest(player).Film == 0 && Cracked(player) == 0, "and the body is as before");
        Check(await Until(() => Look() == null, 8), "the last prints melt");
        return ok;

        async Task Pictures(string name, double hour)
        {
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            game.ActionBar.Hide(); game.Chat.Hide(); world.Hud.Hide();
            GameClock.SkipTo(hour);
            var camera = new Camera3D { Fov = 50 };
            game.AddChild(camera);
            camera.MakeCurrent();
            var side = way.Cross(Vector3.Up);
            var start = spot - way * 3f;
            player.TeleportTo(start);
            await Wait(1.2);
            for (int i = 0; i < 70; i++)
            {
                player.GlobalPosition += way * .07f;
                camera.GlobalPosition = player.GlobalPosition - way * 4.2f + side * 3f + Vector3.Up * 3.6f;
                camera.LookAt(player.GlobalPosition + Vector3.Up * .5f);
                await game.ToSignal(game.GetTree(), SceneTree.SignalName.PhysicsFrame);
            }
            await capture!($"prism-world-{name}", .15);
            camera.QueueFree();
            player.TeleportTo(spot);
        }
    }

    internal static async Task Online(WorldSession world, OnlineClient friend, CharacterSave guest, Func<Vector3, PlayerMove> now, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = world.Gameplay!;
        var me = game.Character;
        var at = world.Player!.GlobalPosition + new Vector3(2, 0, 0);
        friend.Move(now(at));
        await Until(() => game.OtherPlayers.Any(), "the friend", 5);
        SpawnedNpc other() => game.OtherPlayers.First();
        PrismaticLook? Look() => game.PrismaticForTest(other().Id);
        var bearer = GameplaySession.StandIn(new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Bard, (byte)GenderId.Male, 0, 50));
        string bare = WornGear.Of(bearer).Items;
        ((Dictionary<EquipSlot, string>)bearer.EquippedItemIds)[EquipSlot.Chest] = Item;
        var look = new PlayerLook("Second", (byte)RaceId.Human, (byte)ClassId.Bard, (byte)GenderId.Male, 0, 50, bare, Prismatic: true);
        friend.Look(look);
        await Wait(1);
        Check(!other().Prismatic && Look() == null, "the server lets nobody shine without the breastplate");
        friend.Look(look with { Gear = WornGear.Of(bearer).Items, Prismatic = false });
        await Until(() => game.Actors.HolderOf(other().Id) is { } body && Cracked(body) > 0, "the breastplate on the friend", 5);
        friend.Look(look with { Gear = WornGear.Of(bearer).Items });
        await Wait(1);
        Check(!other().Prismatic, "nor for saying that it is worn");
        guest.World = friend.World;
        (guest.Pack ??= new()).Gain(Item);
        friend.Writer(guest)();
        friend.SendSaves();
        await Until(() => Look() is { Amount: >= 1f, HasShadow: true }, "the friend to turn prismatic once a save has it", 12);
        friend.Look(look);
        await Wait(1);
        Check(other().Prismatic, "carried is enough");
        Check(game.Actors.HolderOf(other().Id) is { } all && PrismBody.CheckForTest(all) is { Film: > 0, Plain: 0 }, "all of the friend shines");
        for (int i = 0; i < 25; i++) { friend.Move(now(at += new Vector3(.35f, 0, 0))); await Wait(.1); }
        Check(Look() is { Prints: >= 3 }, $"the friend's steps leave frost here: {Look()?.Prints}");
        await Picture("prism-friend", .3);
        friend.Move(now(at) with { Ghostly = true, Veiled = true });
        await Until(() => other().Unseen, "the friend to vanish", 5);
        await Wait(.3);
        Check(Look() is null or { Amount: 0f, HasShadow: false }, "neither light nor shadow gives away an unseen friend");
        friend.Move(now(at));
        await Until(() => Look() is { Amount: >= 1f }, "the friend to shine again", 6);
        friend.Look(look with { Prismatic = false });
        await Until(() => Look() == null, "the friend as ever", 10);

        PlayerLook? heard = null;
        void Hear(ushort _, PlayerLook l, PlayerMove __) => heard = l;
        friend.Appeared += Hear;
        me.Inventory.Gain(Item);
        game.Combat.TryUseItem(ItemUse.Find(me, Item)!);
        await Until(() => heard is { Prismatic: true }, "word of the player's own light", 20);
        me.Inventory.Take(Item);
        await Until(() => heard is { Prismatic: false }, "word that it ended", 5);
        friend.Appeared -= Hear;
        Check(true, "the others learn when it begins and ends");
    }

    // ------------------------------------------------------------------------------------------------ pictures of every race

    /// <summary>CAMP_CHECK_PRISM_RACES picks some. Front, back and with the light on, all at the same height.</summary>
    internal static async Task<bool> EveryRace(Node parent, string root, Func<string, double, Task>? capture)
    {
        if (capture == null) return true;
        bool ok = true;
        var item = ItemDatabase.Get(Item)!;
        foreach (string race in (OS.GetEnvironment("CAMP_CHECK_PRISM_RACES") is { Length: > 0 } some ? some : Races).Split(' '))
        {
            var stage = new Node3D();
            var film = new PrismBody();
            for (int i = 0; i < 3; i++)
            {
                var one = EqGltfLoader.LoadScene(EqRaceModels.Resolve(root, race)!.ModelPath, 0, race, null, out _, animations: ["p01", "o01"])!;
                ItemDef Steel(EquipSlot slot) => new() { Slot = slot, Name = "test", ArmorVisual = new ArmorVisualDef { Look = 3, TintHex = "#77777F" } };
                new ArmorTextures().Apply(one, slot => slot switch
                {
                    EquipSlot.Chest => item, EquipSlot.Arms or EquipSlot.Wrist1 or EquipSlot.Hands or EquipSlot.Legs or EquipSlot.Feet => Steel(slot), _ => null,
                }, 0);
                if (Cracked(one) == 0) { GD.Print($"PRISM FAIL {race}: the breastplate does not show"); ok = false; }
                var player = NearMobTemplate.FindFirst<AnimationPlayer>(one)!;
                player.Play(player.GetAnimationList().First(c => c.StartsWith("p01", StringComparison.OrdinalIgnoreCase)));
                var box = EqWeaponModels.MeasureBounds(one);
                float scale = 1.8f / box.Size.Y;
                var holder = new Node3D { Scale = Vector3.One * scale, RotationDegrees = new Vector3(0, i == 1 ? 115 : -65, 0), Position = new Vector3(i * 1.8f, -box.Position.Y * scale, 0) };
                holder.AddChild(one);
                stage.AddChild(holder);
                if (i < 2) continue;
                film.Step(one, 1, false, 1);
                foreach (var part in PrismLook.Air(1.8f, out _)) { part.Position += Vector3.Right * i * 1.8f; stage.AddChild(part); }
            }
            EquipmentLookChecks.Stage(parent, stage, 2.5f, new Vector3(2f, .98f, 20));
            await capture($"prism-race-{race}", 1.0);
            film.End();
            stage.QueueFree();
        }
        return ok;
    }
}

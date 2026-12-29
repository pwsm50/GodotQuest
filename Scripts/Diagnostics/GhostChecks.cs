using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The ghostly look under invisibility: CAMP_CHECK_FEEL_ONLY=ghost in a private world, with pictures when there is a display, and
/// CAMP_CHECK_ONLINE_ONLY=ghost with a second player on a server. docs/reference/ghost-look.md
/// </summary>
internal static class GhostChecks
{
    private static readonly (string Name, Func<ActiveEffect> Effect)[] Kinds =
    [
        ("invisibility", () => new ActiveEffect { Id = "test:unseen", Name = "Invisibility", IsInvisible = true, DurationSeconds = 600 }),
        ("invisibility to undead", () => new ActiveEffect { Id = "test:undead", Name = "Invisibility versus Undead", HidesFromUndead = true, DurationSeconds = 600 }),
        ("invisibility to animals", () => new ActiveEffect { Id = "test:animals", Name = "Invisibility versus Animals", HidesFromAnimals = true, DurationSeconds = 600 }),
        ("hiding", () => new ActiveEffect { Id = ClassSkills.HideEffect, Name = "Hidden", DurationSeconds = 600 }),
    ];

    private static Material?[] MaterialsOf(Node body) => NearMobTemplate.FindAll<MeshInstance3D>(body).Where(m => m.Mesh != null)
        .SelectMany(m => Enumerable.Range(0, m.Mesh.GetSurfaceCount()).Select(m.GetActiveMaterial).Append(m.MaterialOverride)).ToArray();

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"GHOST {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var player = world.Player!;
        var me = game.Character;
        me.DebugUnkillable = true;
        player.InputEnabled = false;
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(player.GlobalPosition) < 60).ToArray()) game.Content.Vanish(other);
        EquipmentLookChecks.Dress(me, 3);
        game.Equipment.Refresh(me);
        await Wait(.3);
        var plain = MaterialsOf(player);
        Check(GhostLook.CheckForTest(player) is { Ghostly: 0, Plain: > 0 } start, $"as ever: {GhostLook.CheckForTest(player)}");
        foreach (var (name, effect) in Kinds)
        {
            var given = effect();
            me.AddEffect(given);
            await Wait(.8);
            Check(GhostLook.CheckForTest(player) is { Ghostly: > 0, Plain: 0 }, $"{name}: {GhostLook.CheckForTest(player)}");
            me.RemoveEffect(given.Id);
            await Wait(.8);
            Check(MaterialsOf(player).SequenceEqual(plain), $"{name}: all as before afterwards");
        }

        // Dressing, undressing and arming while it lasts.
        var veil = Kinds[0].Effect();
        me.AddEffect(veil);
        await Wait(.8);
        foreach (int look in new[] { 1, 12, 3 })
        {
            EquipmentLookChecks.Dress(me, look);
            int missing = game.Equipment.MissingArmorTextures;
            game.Equipment.Refresh(me);
            await Wait(.3);
            Check(GhostLook.CheckForTest(player) is { Ghostly: > 0, Plain: 0 }, $"in other gear ({look}): {GhostLook.CheckForTest(player)}, {game.Equipment.ArmorTextureCount} pictures of armor, {game.Equipment.MissingArmorTextures} missing");
        }
        me.RemoveEffect(veil.Id);
        await Wait(.8);
        var after = MaterialsOf(player);
        Check(GhostLook.CheckForTest(player).Ghostly == 0 && after.Length == plain.Length, "and visible again in it");

        // A test player of the private world.
        game.ChatInput("/bot warrior");
        await Wait(1);
        if (game.TestPlayers.FirstOrDefault() is { Actor: not null } bot)
        {
            bot.State.AddEffect(Kinds[1].Effect());
            await Wait(1);
            Check(game.Actors.BodyOf(bot.Actor.Id) is { } body && GhostLook.CheckForTest(body) is { Ghostly: > 0, Plain: 0 }, "a test player too");
            bot.State.RemoveEffect("test:undead");
            await Wait(1);
            Check(game.Actors.BodyOf(bot.Actor.Id) is { } again && GhostLook.CheckForTest(again).Ghostly == 0, "and back");
            game.ChatInput("/bot clear");
        }
        else Check(false, "a test player came");
        if (capture == null) return ok;

        foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        game.ActionBar.Hide(); game.Chat.Hide(); world.Hud.Hide();
        var camera = new Camera3D { Fov = 45 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var (spot, way, _) = ShadowmanChecks.Clearing(game, world);
        player.TeleportTo(spot);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 30).ToArray()) game.Content.Vanish(other);
        game.Actors.ShowNames = false;
        await Wait(.6);
        // Something with edges behind them, so that one sees through whom one looks.
        var box = new MeshInstance3D { Mesh = new BoxMesh { Size = new Vector3(.5f, 1.3f, .5f) }, MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(.75f, .25f, .1f) } };
        game.AddChild(box);
        box.GlobalPosition = player.GlobalPosition + way * 1.6f + way.Cross(Vector3.Up) * .3f + Vector3.Up * .65f;
        foreach (double hour in new[] { 13.0, 0.0 })
        {
            string time = hour == 0 ? "night" : "day";
            GameClock.SkipTo(hour);
            Weather.Force(world.ZoneCode, Falling.Dry, 0);
            camera.GlobalPosition = player.GlobalPosition - way * 3.4f + way.Cross(Vector3.Up) * .8f + Vector3.Up * 1.6f;
            camera.LookAt(player.GlobalPosition + Vector3.Up * .95f);
            await capture($"ghost-{time}-before", 1.2);
            me.AddEffect(Kinds[0].Effect());
            await capture($"ghost-{time}-fading", .22);
            await capture($"ghost-{time}-after", 1);
            // From the front, as the target with an outline, and in water up to the waist.
            if (hour != 0)
            {
                camera.GlobalPosition = player.GlobalPosition + way * 2.4f + way.Cross(Vector3.Up) * 1.2f + Vector3.Up * 1.8f;
                camera.LookAt(player.GlobalPosition + Vector3.Up * .95f);
                await capture("ghost-front", .3);
                var settings = new GameSettings(false) { OutlineTargets = true };
                game.Actors.ConfigureMarker(settings, me);
                game.SelectTarget(null, self: true);
                game.Actors.InvalidateMarker();
                await capture("ghost-outline", .4);
                Check(game.Actors.TargetOutlineVisible, "the outline of the target goes around a ghost");
                me.RemoveEffect("test:unseen");
                await capture("ghost-outline-before", .9);
                me.AddEffect(Kinds[0].Effect());
                game.SelectTarget(null);
                var pond = new MeshInstance3D { Mesh = new PlaneMesh { Size = Vector2.One * 6 }, MaterialOverride = WaterSurface.TryCreate(new CampCheck.Shared.MaterialMeta { Name = "d_w1" }, null, world.ZoneCode) };
                game.AddChild(pond);
                pond.GlobalPosition = player.GlobalPosition + Vector3.Up * .8f;
                foreach (bool wet in new[] { false, true })
                {
                    game.GhostWetForTest = wet;
                    await capture($"ghost-pond-{(wet ? "after" : "before")}-the-water", .4);
                }
                game.GhostWetForTest = null;
                pond.QueueFree();
            }
            me.RemoveEffect("test:unseen");
            await Wait(.8);
        }
        return ok;
    }

    internal static async Task Online(WorldSession world, OnlineClient friend, Func<Vector3, PlayerMove> now, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = world.Gameplay!;
        var me = game.Character;
        var there = world.Player!.GlobalPosition + new Vector3(2, 0, 0);
        friend.Move(now(there));
        await Until(() => game.OtherPlayers.Any(), "the friend", 5);
        SpawnedNpc other() => game.OtherPlayers.First();
        (int Ghostly, int Plain) Look() => game.Actors.BodyOf(other().Id) is { } body ? GhostLook.CheckForTest(body) : default;
        await Wait(.5);
        Check(Look().Ghostly == 0, "the friend looks as ever");
        // To the undead or animals only: everybody still sees them.
        friend.Move(now(there) with { Ghostly = true });
        await Until(() => Look() is { Ghostly: > 0, Plain: 0 }, "the friend to become a ghost", 5);
        Check(!other().Unseen && game.Actors.IsShownForTest(other().Id) == true && !game.Actors.NameForTest(other().Id).Contains('('), "hidden from the undead or animals only: a ghost whom everybody sees");
        await Picture("ghost-friend", .8);
        friend.Move(now(there) with { Ghostly = true, Veiled = true });
        await Until(() => other().Unseen, "the friend to vanish", 5);
        await Wait(.2);
        Check(game.Actors.IsShownForTest(other().Id) == false, "invisible: still unseen by those who cannot see it");
        me.AddEffect(new ActiveEffect { Id = "test:sight", Name = "See Invisible", SeesInvisible = true, DurationSeconds = 60 });
        await Until(() => !other().Unseen, "the friend to appear", 5);
        await Wait(.8);
        Check(Look() is { Ghostly: > 0, Plain: 0 }, "and a ghost to whoever sees the invisible");
        me.RemoveEffect("test:sight");
        friend.Move(now(there));
        await Until(() => !other().Unseen && Look().Ghostly == 0, "the friend as ever", 5);
        Check(true, "and back as before");
        foreach (var (name, effect) in Kinds)
        {
            PlayerMove? heard = null;
            void Hear(ushort _, PlayerMove m) => heard = m;
            friend.Moved += Hear;
            var given = effect();
            me.AddEffect(given);
            await Until(() => heard is { Ghostly: true }, $"word of {name}", 5);
            Check(heard!.Value.Veiled == (given.IsInvisible || given.Id == ClassSkills.HideEffect), $"others learn of {name}, and only whom all must overlook is unseen");
            me.RemoveEffect(given.Id);
            await Until(() => heard is { Ghostly: false }, $"word that {name} ended", 5);
            friend.Moved -= Hear;
        }
    }
}

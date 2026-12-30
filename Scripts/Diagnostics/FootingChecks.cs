using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The small wolf stands, walks and lies on the ground, though its feet are as high in its model as those of a flyer.
/// CAMP_CHECK_FEEL_ONLY=footing in a private world, CAMP_CHECK_ONLINE_ONLY=footing with creatures that a server moves.
/// Needs the real model "woe".
/// </summary>
internal static class FootingChecks
{
    private const string Wolf = "woe";

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        void Check(bool ok, string text) { GD.Print($"FOOTING {(ok ? "ok  " : "FAIL")} {text}"); passed &= ok; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        var (spot, way, ground) = ShadowmanChecks.Clearing(game, world);
        spot = ground(spot) ?? spot;
        player.TeleportTo(spot - way * 4f);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);
        var npc = game.SpawnForTest(new NpcDef
        {
            Id = "debug_footing", Name = "a black wolf", Kind = NpcKind.Mob, IsAttackable = true, ModelCode = Wolf, Level = 1, HeightFeet = 3, MaxHp = 11,
            AttackDelaySeconds = 3, RespawnSeconds = float.PositiveInfinity, OffsetX = spot.X - game.Content.OriginX, OffsetZ = spot.Z - game.Content.OriginZ, GroundHintY = spot.Y,
        });
        npc.Yaw = MathF.Atan2(way.Z, -way.X);
        await Wait(.5);
        Stands(game, npc, Check);
        if (capture != null) await capture("footing-stands", 0);
        var record = Remains.Of(world.ZoneCode, npc);
        npc.IsAlive = false;
        game.Actors.ShowCorpse(record, false);
        await Wait(3);
        Lies(game, record.Id, Check);
        if (capture != null) await capture("footing-lies", 0);
        game.Actors.RemoveCorpse(record.Id);
        await Wait(.1);
        game.Actors.ShowCorpse(record, true);
        await Wait(.1);
        Lies(game, record.Id, Check);
        game.Actors.RemoveCorpse(record.Id);
        game.RemoveForTest(npc);
        return passed;
    }

    /// <summary>The server moves the wolf. Here it is only measured.</summary>
    internal static async Task Online(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        game.Character.DebugUnkillable = true;
        world.Player!.SetDebugMovement(true, true);
        if (game.Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.ModelCode == Wolf) is not { } npc) { check(false, "a wolf in this zone"); return; }
        world.Player.TeleportTo(new Vector3(npc.WorldX, npc.WorldY + 6, npc.WorldZ + 6));
        await game.ToSignal(game.GetTree().CreateTimer(2), SceneTreeTimer.SignalName.Timeout);
        Stands(game, npc, check);
        var record = Remains.Of(world.ZoneCode, npc);
        game.Actors.ShowCorpse(record, false);
        await game.ToSignal(game.GetTree().CreateTimer(3), SceneTreeTimer.SignalName.Timeout);
        Lies(game, record.Id, check);
        game.Actors.RemoveCorpse(record.Id);
    }

    private static void Stands(GameplaySession game, SpawnedNpc npc, Action<bool, string> check)
    {
        bool real = game.Actors.Animation(npc.Id).Player.HasAnimation("d05");
        float low = Low(game.Actors.BodyOf(npc.Id)!);
        check(real && low is > -.08f and < .1f, $"{npc.Name}{(real ? "" : ", without its real model,")} has its feet {low:0.00} m above the ground");
    }

    private static void Lies(GameplaySession game, string corpse, Action<bool, string> check)
    {
        float low = Low(game.Actors.CorpseOf(corpse)!.GetNode<Node3D>("Model"));
        check(low is > -.08f and < .08f, $"its corpse lies {low:0.00} m above the ground");
    }

    private static float Low(Node3D body) => NearMobTemplate.SkinBounds(body, null)?.Position.Y ?? 9f;
}

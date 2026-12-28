using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Creatures whose model has only one gait, or none, never leap along instead: aviaks can run but not walk, the old dragons walk
/// but do not run. CAMP_CHECK_FEEL_ONLY=gait in a private world, CAMP_CHECK_ONLINE_ONLY=gait with creatures that a server moves.
/// Needs the real models. One that is missing is skipped, and none at all is a failure.
/// </summary>
internal static class GaitChecks
{
    private static readonly (string Model, string Clip)[] Models = [("avi", "l02"), ("dra", "l01"), ("gdr", "l01"), ("wur", "l01")];

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        bool passed = true;
        void Check(bool ok, string text) { GD.Print($"GAIT {(ok ? "ok  " : "FAIL")} {text}"); passed &= ok; }
        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        var (spot, way, ground) = ShadowmanChecks.Clearing(game, world);
        var side = way.Cross(Vector3.Up);
        player.TeleportTo(spot - way * 6.5f);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);

        int seen = 0;
        foreach (var (model, wanted) in Models)
        {
            var npc = game.SpawnForTest(new NpcDef
            {
                Id = $"debug_gait_{model}", Name = model, Kind = NpcKind.Mob, IsAttackable = true, ModelCode = model, Level = 5, HeightFeet = 6, MaxHp = 700,
                AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity, OffsetX = spot.X - game.Content.OriginX, OffsetZ = spot.Z - game.Content.OriginZ, GroundHintY = spot.Y,
            });
            await Frame();
            if (!Has(game, npc, wanted)) { GD.Print($"GAIT      no real model of {model} here"); game.RemoveForTest(npc); continue; }
            seen++;
            npc.Yaw = MathF.Atan2(side.X, side.Z);
            foreach (var (name, speed) in new[] { ("walk", PlayerController.WalkSpeed), ("run", PlayerController.RunSpeed) })
            {
                var clips = new HashSet<string>();
                float rate = 0;
                double clock = 0;
                for (int pictures = 0; clock < 1.6;)
                {
                    await Frame();
                    float step = (float)game.GetProcessDeltaTime();
                    clock += step;
                    // Up and down the same few meters, so that it stays on even ground and in the picture.
                    var at = spot + side * (Mathf.PingPong((float)clock * speed, 4f) - 2f);
                    (npc.WorldX, npc.WorldY, npc.WorldZ) = (at.X, ground(at)?.Y ?? at.Y, at.Z);
                    if (clock < .4) continue;
                    var body = game.Actors.Animation(npc.Id).Player;
                    clips.Add(body.CurrentAnimation);
                    rate = body.SpeedScale;
                    if (capture != null && pictures < 3 && clock > .5 + pictures * .3) await capture($"gait-{model}-{name}-{pictures++}", 0);
                }
                Check(clips.SetEquals([wanted]) && rate < 3, $"{model} at a {name} plays {string.Join(", ", clips)}, wanted {wanted}, at {rate:0.00} times its speed");
            }
            game.RemoveForTest(npc);
        }
        Check(seen > 0, $"{seen} real models tried");
        return passed;
    }

    /// <summary>The server moves the creatures of the zone. Here they only get another body.</summary>
    internal static async Task Online(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        game.Character.DebugUnkillable = true;
        var player = world.Player!;
        player.SetDebugMovement(true, true);
        foreach (var (model, wanted) in Models)
        {
            var clips = new HashSet<string>();
            string name = "";
            int moving = 0;
            foreach (var npc in game.Content.Npcs.Where(n => n.IsAlive && n.Def.IsAttackable && !n.Swimming).Take(40).ToArray())
            {
                var from = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
                player.TeleportTo(from + new Vector3(0, 12, 12));
                double clock = 0;
                for (; clock < 1.5; clock += game.GetProcessDeltaTime()) await Frame();
                if (!npc.IsAlive || new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ).DistanceTo(from) < .5f) continue;
                string before = npc.Def.ModelCode;
                npc.Def.ModelCode = model;
                game.Actors.ReplaceActor(npc);
                if (Has(game, npc, wanted))
                    for (clock = 0; clock < 4; clock += game.GetProcessDeltaTime())
                    {
                        await Frame();
                        if (game.Actors.ActOf(npc.Id) is not (AvatarAnimState.Walk or AvatarAnimState.Run)) continue;
                        moving++;
                        clips.Add(game.Actors.Animation(npc.Id).Player.CurrentAnimation);
                    }
                npc.Def.ModelCode = before;
                game.Actors.ReplaceActor(npc);
                name = npc.Name;
                if (moving > 20) break;
            }
            check(moving > 20 && clips.SetEquals([wanted]), $"{name}, moved by the server with the body of {model}, plays {string.Join(", ", clips)} in {moving} frames, wanted {wanted}");
        }
    }

    private static bool Has(GameplaySession game, SpawnedNpc npc, string clip) => game.Actors.Animation(npc.Id).Player.HasAnimation(clip);
}

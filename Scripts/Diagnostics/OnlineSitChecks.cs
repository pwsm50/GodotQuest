using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Creatures of a server and players who sit down. CAMP_CHECK_ONLINE_ONLY=sitting runs only this.</summary>
internal static class OnlineSitChecks
{
    internal static async Task Run(CampCheckApp app, OnlineClient friend, Action<Vector3, AvatarAnimState> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        var player = app.World.Player!;
        game.Character.SetLevel(50);
        game.Character.RestoreAll();
        game.Character.DebugUnkillable = true;
        static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        var npc = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Route == null && game.MobOf(n) is { MaxHp: > 100, Owner: null, Raid: null, Aggroed: false, IsAttackable: true })
            .MaxBy(n => game.MobOf(n)!.MaxHp)!;
        var mob = game.MobOf(npc)!;
        void Anger(float hate) => friend.Tell(Msg.Anger, w => { w.Write(npc.Number); w.Write(hate); w.Write(false); });
        async Task Pass(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        // Both beside it, the friend a little ahead in its hate.
        walk(At(npc) + new Vector3(1.5f, 0, 0), AvatarAnimState.Idle);
        player.TeleportTo(At(npc) + new Vector3(-1.5f, .1f, 0));
        await Pass(.5);
        Anger(100_000);
        await Until(() => mob.Aggroed && mob.Holder != null, "the creature to turn to the friend", 5);
        game.Combat.Anger(mob, 90_000);
        await Pass(1.5);
        Check(mob.Holder != null, $"{npc.Name} stays with the friend");
        player.SetSitting(true);
        await Until(() => mob.Holder == null, "it to turn to the player who sits", 5);
        Check(true, "it turns to the player who sits down");
        // Its blows make the player stand up, and then the friend's next one counts for more.
        player.SetSitting(false);
        await Pass(.5);
        Anger(1);
        await Until(() => mob.Holder != null, "it to go back", 5);
        Check(true, "and back to the friend once the player stands");
        // The friend may sit as well.
        game.Combat.Anger(mob, 25_000);
        await Until(() => mob.Holder == null, "it to turn to the player's blows", 5);
        walk(At(npc) + new Vector3(1.5f, 0, 0), AvatarAnimState.Sit);
        await Until(() => mob.Holder != null, "it to turn to the friend who sits", 5);
        Check(true, "a friend who sits draws it from the player, though the server alone knows of it");
        game.Character.DebugUnkillable = false;
    }
}

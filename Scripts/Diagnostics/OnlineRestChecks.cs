using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Creatures of a server that heal, hide and gate. CAMP_CHECK_ONLINE_ONLY=rest runs only this.</summary>
internal static class OnlineRestChecks
{
    internal static async Task Run(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        var player = app.World.Player!;
        game.Character.SetLevel(50);
        game.Character.RestoreAll();
        game.Character.DebugUnkillable = true;
        static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        // Somebody of flesh and blood with a fixed post, whom one wound does not kill.
        var npc = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Route == null && game.MobOf(n) is { MaxHp: > 100, Owner: null, Raid: null, Aggroed: false } m && !m.Profile.Has(MobSpecial.StunImmune))
            .MaxBy(n => game.MobOf(n)!.MaxHp)!;
        var mob = game.MobOf(npc)!;
        void Ask(Msg kind, Action<BinaryWriter> body) => friend.Tell(kind, w => { w.Write(npc.Number); body(w); });
        void Hit(int amount) => Ask(Msg.Hit, w => { w.Write(amount); w.Write(false); w.Write(false); w.Write(false); });

        walk(At(npc) + new Vector3(3, 0, 0));
        player.TeleportTo(At(npc) + new Vector3(-4, .1f, 0));
        await Until(() => !mob.Aggroed, "peace", 20);

        // Hidden, and given away by a wound.
        game.SelectTarget(npc);
        Ask(Msg.Enchant, w => { w.Write(false); SharedZone.WriteEffect(w, new ActiveEffect { Id = "test_veil", Name = "Veil", IsInvisible = true, DurationSeconds = 600, RemainingSeconds = 600 }); });
        await Until(() => npc.Unseen && game.Target == null, "the creature to vanish", 5);
        Check(true, $"{npc.Name} vanishes for a player who cannot see the invisible, and stops being the target");
        Hit(5);
        await Until(() => !npc.Unseen && !mob.IsInvisible, "the creature to appear", 5);
        Check(true, "the friend's blow gives it away for both");

        // Away from its post in a fight that goes badly.
        var post = At(npc);
        game.Combat.Anger(mob, 100_000);
        await Until(() => mob.Aggroed && mob.Holder == null, "the creature to turn", 5);
        for (int i = 1; i <= 12 && !mob.Astray; i++)
        {
            player.TeleportTo(post + new Vector3(-5 * i, .1f, 0));
            await Until(() => mob.Astray || At(npc).DistanceTo(player.GlobalPosition) < 4, "the creature to follow", 20);
        }
        Check(mob.Astray, $"it follows the player {At(npc).DistanceTo(post):0} m");
        Hit(mob.Hp - mob.MaxHp * 3 / 10);
        await Until(() => mob.Hp < mob.MaxHp * 35 / 100, "its wounds", 5);
        int low = mob.Hp;
        await Until(() => { if (mob.Casting == null) game.Combat.MobBeginCast(mob, MobClassDatabase.Spell("Gate")!, mob); return At(npc).DistanceTo(post) < 12f; }, "its gate", 40);
        await Until(() => mob.Hp > low, "its new strength", 5);
        Check(mob.Aggroed, $"it gates to its post, {low} to {mob.Hp} of {mob.MaxHp} health, and does not forget the player");

        // A beastlord's companion, called in this game and made by the server.
        var call = MobClassDatabase.Spell("Spirit of Keshuval")!;
        SpawnedNpc? Warder() => game.Content.Npcs.FirstOrDefault(n => n.IsRemote && n.IsAlive && n.Name == npc.Name + "'s warder");
        await Until(() => { if (mob.Casting == null && Warder() == null) game.Combat.MobBeginCast(mob, call, mob); return Warder() != null; }, "its warder", 60);
        Check(Warder() is { Def: { ModelCode: "wol", Level: 22 } }, "it calls a warder, which the server shows as a wolf");
        friend.Tell(Msg.Hit, w => { w.Write(Warder()!.Number); w.Write(100_000); w.Write(false); w.Write(false); w.Write(false); });
        await Until(() => Warder() == null, "the warder's death", 5);

        // Nobody is left to fight. Its friends may have made it whole by now, and would do so again while they are after the player.
        foreach (var foe in game.Combat.Mobs.Where(m => m.Aggroed).ToList()) game.Combat.Forget(foe);
        await Until(() => !game.Combat.Mobs.Any(m => m.Aggroed && m.Holder == null), "the end of the player's fights", 5);
        Hit(mob.Hp - mob.MaxHp * 3 / 10);
        await Until(() => mob.Hp < mob.MaxHp * 35 / 100, "a last wound", 5);
        game.Combat.Forget(mob);
        Ask(Msg.Forget, w => w.Write(false));
        await Until(() => !mob.Aggroed, "the end of the fight", 5);
        low = mob.Hp;
        await Until(() => mob.Hp > low, "its healing", 15);
        Check(!mob.Aggroed && mob.Hp - low <= mob.MaxHp / 10, $"after the fight it heals by itself, {low} to {mob.Hp}");
        await Until(() => mob.Hp == mob.MaxHp, "full health", 130);
        Check(mob.PlayerDamage == 0, "to full health, and old wounds no longer count");
        game.Character.DebugUnkillable = false;
        player.TeleportTo(post + new Vector3(-60, .1f, 0));
    }
}

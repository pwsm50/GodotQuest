using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Raid bosses of a server have the strength of RaidTuning. CAMP_CHECK_ONLINE_ONLY=bosses with the --zone of one, such as kedge.</summary>
internal static class OnlineBossChecks
{
    internal static async Task Run(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> check, Func<Func<bool>, string, double, Task> until)
    {
        var game = app.World!.Gameplay!;
        await until(() => game.HasCreatures, "the server's creatures", 30);
        game.Character.SetLevel(50);
        game.Character.RestoreAll();
        game.Character.DebugUnkillable = true;
        var found = game.Content.Npcs.Where(n => n is { IsRemote: true, IsAlive: true } && RaidTuning.Find(n.Def.NpcTypeId) != null && game.MobOf(n) != null).ToList();
        check(found.Count > 0, $"raid bosses are here ({string.Join(", ", found.Select(n => n.Name))})");
        foreach (var npc in found)
        {
            var (mob, boss) = (game.MobOf(npc)!, RaidTuning.Find(npc.Def.NpcTypeId)!);
            check(npc.Def.IsRaidBoss && mob.MaxHp == boss.Now.Hp && mob.Hp == mob.MaxHp && mob.DamageMax == boss.Now.Max && mob.SpellPower == boss.Spells && mob.IsTuned && (mob.Profile.Has(MobSpecial.StunImmune) || mob.Raid is { StunnableSeconds: > 0f }),
                $"{npc.Name} has {mob.MaxHp} health of {boss.Now.Hp}, hits to {mob.DamageMax} of {boss.Now.Max}, spells times {mob.SpellPower}, and is steady");
        }
        if (found.Count == 0) return;

        // The friend's word that a roar went off frightens this player, but only once in a while.
        var one = found[0];
        var foe = game.MobOf(one)!;
        var at = new Vector3(one.WorldX, one.WorldY, one.WorldZ);
        walk(at + new Vector3(3, 0, 0));
        app.World.Player!.TeleportTo(at + new Vector3(-2.5f, .1f, 0));
        void Ask(Msg kind, Action<BinaryWriter> body) => friend.Tell(kind, w => { w.Write(one.Number); body(w); });
        Ask(Msg.Anger, w => { w.Write(100_000f); w.Write(false); });
        await until(() => foe.Aggroed, "the boss to be angry", 5);
        var roar = MobClassDatabase.Spells.First(s => s.Name == "Dragon Roar" && s.IsAroundCaster);
        void Roar() => Ask(Msg.CastPhase, w => { w.Write(roar.Id); w.Write((byte)CastPhase.Done); AreaCast.Write(w, new(at.X, at.Y, at.Z, -1000)); });
        await until(() => { if (!game.Character.IsFeared) Roar(); return game.Character.IsFeared; }, "the fear", 10);
        float left = game.Character.ActiveEffects.Where(e => e.IsFear).Max(e => e.RemainingSeconds);
        check(left is > 0 and <= 8, $"{roar.Name} frightens for {left:0.0} s, at most 8");
        await until(() => !game.Character.IsFeared, "the fear to end", 12);
        bool again = false;
        for (int i = 0; i < 6; i++) { Roar(); await Task.Delay(500); again |= game.Character.IsFeared; }
        check(!again, "six more roars right after do not");
    }
}

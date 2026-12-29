using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Debug mode's /repop: every dead creature of the zone comes back at once. CAMP_CHECK_REPOP_ONLY=zone in a private world,
/// CAMP_CHECK_ONLINE_ONLY=repop for two players on a server.
/// </summary>
internal static class RepopChecks
{
    /// <summary>Whether a place always has somebody, whatever the dice and the hour say.</summary>
    private static bool Always(SpawnedNpc n) => n.Def.Point is not { } p || p.Event == null && p.Condition == 0 && p.Group.Limit == 0
        && p.Group.Entries.All(e => e.Type != 0 && e.IsOpen(GameClock.HourOf(GameClock.Minutes)) && p.Zone.Types[e.Type].Limit == 0);

    internal static void Run(GameplaySession game)
    {
        void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
            GD.Print("REPOP ok: " + message);
        }
        var content = game.Content;
        void Kill(SpawnedNpc npc)
        {
            game.Combat.DebugKill(game.Combat.Mobs.Single(m => m.DefId == npc.Id));
            if (npc.IsAlive) throw new InvalidOperationException($"{npc.Name} lives");
        }
        game.Escape.SetDebugEnabled(true);
        var summoned = game.Summon(MobCatalog.Catalog.Resolve("Fippy Darkpaw")!.Value.Entry.Item)[0];
        var targets = content.Npcs.Where(n => n != summoned && n.IsAlive && n.Def.IsAttackable && Always(n)).OrderByDescending(n => n.Def.IsRaidBoss).ThenBy(n => n.Id).ToList();
        int half = Math.Min(80, targets.Count / 2 + 1);
        var (dead, living) = (targets.Take(half).ToList(), targets.Skip(half).ToList());
        Kill(summoned);
        foreach (var npc in dead) Kill(npc);
        Check(dead.Count > 0, $"{dead.Count} creatures are dead, {dead.Count(n => n.Def.IsRaidBoss)} raid bosses among them: {string.Join(", ", dead.Where(n => n.Def.IsRaidBoss).Select(n => n.Name))}");
        var before = living.Select(n => (n, n.Def, n.WorldPosition)).ToList();

        game.Escape.SetDebugEnabled(false);
        game.ChatInput("/repop");
        Check(dead.All(n => !n.IsAlive), "without debug mode nobody comes back");
        game.Escape.SetDebugEnabled(true);
        game.ChatInput("/repop now");
        Check(dead.All(n => !n.IsAlive), "nor with words that mean nothing");
        game.ChatInput("/repop");
        var missing = dead.Where(n => !n.IsAlive).ToList();
        Check(missing.Count == 0, $"all of them are back{string.Concat(missing.Take(5).Select(n => $", but not {n.Name} {n.Id}"))}");
        Check(!summoned.IsAlive, "a summoned creature is not");
        Check(before.All(b => b.n.IsAlive && b.n.Def == b.Def && b.n.WorldPosition == b.WorldPosition), $"{living.Count} who lived have not changed");
        foreach (var limited in content.Npcs.Where(n => n.Def.Point?.Group.Limit > 0).GroupBy(n => n.Def.Point!.Group))
            if (limited.Count(n => n.IsAlive) > limited.Key.Limit) throw new InvalidOperationException($"group {limited.Key.Id} has more than {limited.Key.Limit}");
        game.TickForTest(.1f, 2);
        Check(dead.All(n => n.IsAlive && game.Combat.Mobs.Single(m => m.DefId == n.Id) is { IsAlive: true } mob && mob.Hp == n.MaxHp), "they are whole and can be fought again");
        Kill(dead[0]);
        Check(game.Repopulate() is var one && dead[0].IsAlive, "and killed and called once more: " + one);
        // Whoever is still dead may have rolled an empty place, so only those who always stand there count.
        Check(content.Npcs.Where(n => n != summoned && !n.Off && Always(n)).All(n => n.IsAlive), "nobody is missing");
        GD.Print("REPOP passed");
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, Action<string> server, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures && game.OtherPlayers.Any(), "the server's zone and the second player", 60);
        var seen = new Dictionary<ushort, bool>();
        var told = new List<string>();
        friend.Shared += (kind, r) =>
        {
            if (kind == Msg.Told) { r.ReadByte(); told.Add(r.ReadString()); }
            if (kind != Msg.Creatures) return;
            r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) { var c = CreatureState.Read(r); seen[c.Number] = c.Alive; }
        };
        server("debug Paula");
        await Until(() => app.Online!.MayDebug, "word of the debug tools", 5);
        game.Escape.SetDebugEnabled(true);
        // A long timer, so that nobody comes back by themselves meanwhile.
        var dead = game.Content.Npcs.Where(n => n.IsAlive && n.IsRemote && n.Def.IsAttackable && Always(n) && (n.Def.Point?.RespawnSeconds ?? n.Def.RespawnSeconds) > 120).Take(12).ToList();
        foreach (var npc in dead) game.Combat.DebugKill(game.Combat.Mobs.Single(m => m.DefId == npc.Id));
        await Until(() => dead.All(n => !n.IsAlive && seen.TryGetValue(n.Number, out bool lives) && !lives), $"{dead.Count} deaths, for both players", 15);
        friend.Tell(Msg.Repop, _ => { });
        await Until(() => told.Any(t => t.Contains("debug tools")), "the refusal", 5);
        Check(dead.Count > 0 && dead.All(n => !n.IsAlive), "a player without the host's word cannot bring anybody back");
        game.ChatInput("/repop");
        await Until(() => dead.All(n => n.IsAlive && seen[n.Number]), "everybody's return, for both players", 10);
        Check(dead.All(n => n.CurrentHp > 0), $"with it all {dead.Count} are back for both players");
        game.Combat.DebugKill(game.Combat.Mobs.Single(m => m.DefId == dead[0].Id));
        await Until(() => !dead[0].IsAlive && !seen[dead[0].Number], "another death", 10);
        Check(true, "and can be killed again");
        server("debug Paula");
        await Until(() => !game.Escape.DebugEnabled, "the end of the debug tools", 5);
        game.ChatInput("/repop");
        app.Online!.Tell(Msg.Repop, _ => { });
        await app.ToSignal(app.GetTree().CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout);
        Check(!dead[0].IsAlive, "once the host takes the tools away it does nothing");
    }
}

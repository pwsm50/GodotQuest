using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>What players gave themselves in debug mode stays theirs on a server, and the server believes them. CAMP_CHECK_ONLINE_ONLY=gifts.</summary>
internal static class DebugGiftChecks
{
    /// <summary>The hardest that a character of level 1 can cast with every ability at hand.</summary>
    private static readonly AbilityDef Bolt = AbilityDatabase.ForClass(ClassId.Wizard).Where(a => a is { Kind: AbilityKind.Spell, TargetType: AbilityTarget.SingleEnemy, CastTimeSeconds: < 8, RecastSeconds: < 20 } && SpellReagents.Of(a).Count == 0).MaxBy(a => a.DamageAt(1))!;

    internal static async Task Online(CampCheckApp app, OnlineClient friend, CharacterSave guest, string files, Action<string> server, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<Task> relog)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        CheatCase[] Cases()
        {
            string reports = Path.Combine(files, "reports");
            for (int tries = 0; ; tries++)
                try { return Directory.Exists(reports) ? Directory.GetFiles(reports, "case.json", SearchOption.AllDirectories).Select(f => JsonSerializer.Deserialize<CheatCase>(File.ReadAllText(f))!).ToArray() : []; }
                catch (Exception ex) when (ex is IOException or JsonException && tries < 40) { System.Threading.Thread.Sleep(25); }
        }
        // A level 1 warrior strikes with a spell far beyond the limits of that level.
        async Task Strike(string when)
        {
            var game = Game();
            var player = app.World!.Player!;
            var prey = game.Content.Npcs.Where(n => n is { IsAlive: true, Number: not 0, Def.Kind: NpcKind.Mob, Def.IsAttackable: true, Def.Level: < 25 }).MaxBy(n => n.CurrentHp)!;
            game.Character.DebugUnkillable = true;
            player.TeleportTo(new Vector3(prey.WorldX + 2, prey.WorldY + .1f, prey.WorldZ));
            await Wait(1);
            game.SelectTarget(prey);
            int before = prey.CurrentHp;
            bool cast = false;
            void OnCast(AbilityDef a) => cast |= a.Id == Bolt.Id;
            game.Combat.AbilityCast += OnCast;
            // Creatures resist now and then.
            for (int i = 0; i < 160 && prey.IsAlive && prey.CurrentHp >= before; i++)
            {
                if (!game.Combat.IsCasting)
                {
                    player.TeleportTo(new Vector3(prey.WorldX + 2, prey.WorldY + .1f, prey.WorldZ));
                    game.SelectTarget(prey);
                    game.Combat.TryUseAbility(Bolt.Id, game.MobOf(prey));
                }
                await Wait(.25);
            }
            game.Combat.AbilityCast -= OnCast;
            Check(cast && (!prey.IsAlive || prey.CurrentHp < before), $"{when} a level {game.Character.Level} {game.Character.Class} casts {Bolt.Name} on {prey.Def.Name} (level {prey.Def.Level}): {before} to {prey.CurrentHp} health, {Bolt.DamageAt(1):0} damage where {FightLimits.Blow(1)} is the most at level 1");
        }

        await Until(() => Game().HasCreatures && Game().OtherPlayers.Any(), "the server's zone and the second player", 60);
        Game().Escape.SetDebugEnabled(true);
        Game().SetAllAbilities(true);
        Check(!Game().Character.AllAbilities, "nobody gives themselves all abilities without the host's word");
        server("debug Paula");
        await Until(() => app.Online!.MayDebug, "word of the debug tools", 5);
        Game().Escape.SetDebugEnabled(true);
        Game().SetAllAbilities(true);
        Check(Game().Character.IsEffortless, "with it they do");
        Game().Escape.SetDebugEnabled(false);
        Check(Game().Character.AllAbilities && !Game().Character.IsEffortless, "leaving debug mode keeps them");
        // Straight away, before the next save.
        server("debug Paula");
        await Until(() => !app.Online!.MayDebug, "the end of the debug tools", 5);
        Check(Game().Character.AllAbilities, "so does the host taking the tools back");
        await Strike("without the tools");
        await relog();
        await Until(() => Game().HasCreatures, "the server's zone again", 60);
        Check(!Game().Escape.DebugEnabled && Game().Character.AllAbilities && !Game().Character.IsEffortless, "they are still there after logging out and in");
        await Strike("after logging in again");
        await Wait(18);
        Check(!Cases().Any(c => c.Account == "Paula"), "the server reports nothing about it" + string.Concat(Cases().Where(c => c.Account == "Paula").Select(c => $"; {c.Kind}: {c.Summary}")));

        guest.DebugAbilities = true;
        friend.Writer(guest)();
        await Until(() => Cases().Any(c => c.Account == "friend" && c.Kind == CheatKind.Character), "the report about somebody who never had the tools", 10);
        Check(true, "but somebody who claims them without the host's word is reported: " + Cases().First(c => c.Account == "friend" && c.Kind == CheatKind.Character).Summary);
    }
}

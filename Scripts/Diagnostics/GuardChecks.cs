using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>City guards: their numbers before and after the patch of May 2000, and how one fights. Part of CAMP_CHECK_FACTION_ONLY.</summary>
internal static class GuardChecks
{
    /// <summary>The numbers, without a world.</summary>
    internal static void Rules(Action<bool, string> check)
    {
        int open = Expansions.Open;
        try
        {
            foreach (var (id, book) in GuardBook.All)
            {
                Expansions.Set(Expansions.Classic);
                var first = book.Now;
                Expansions.Set(Expansions.PlanesOfPower);
                var last = book.Now;
                if (book.HasTwoVersions) check(first != null && last != null && first.MaxLevel < last.Level && first.Hp < last.Hp, $"guard {id} has two versions that one level cannot tell apart");
                foreach (var v in new[] { first, last })
                    if (v != null) check(v is { Level: > 0 and <= 60, Hp: > 50, DamageMin: > 0 and < 100, DamageMax: > 1 and <= 250, AttackDelay: >= 1f and <= 4f } && v.MaxLevel >= v.Level && book.At(v.Level) == v, $"guard {id}: {v}");
            }

            // Every guard of every zone can be fought and moves a faction.
            int guards = 0, loot = 0;
            var odd = new List<string>();
            foreach (string zone in ZonePopulation.Codes)
            {
                var (_, people) = ZonePopulation.Census(zone);
                foreach (var g in people.Where(n => n.Kind == NpcKind.Guard))
                {
                    guards++;
                    if (LootTables.Find(zone, g) != null) loot++;
                    if (!g.IsAttackable) odd.Add($"{zone} {g.Name} {g.NpcTypeId}");
                }
            }
            GD.Print($"FACTION {guards} guard places, {loot} with a loot table, {odd.Count} not attackable: {string.Join(", ", odd.Distinct().Take(40))}");
            check(guards > 900, $"only {guards} guards");

            // One at the gate of Freeport, on both sides of the patch.
            NpcDef Bonlo(int expansion, Random rng)
            {
                Expansions.Set(expansion);
                var type = ZonePopulation.Load("freportw")!.Types[9034];
                return new NpcDef().As(type, GuardBook.Find(9034)!.Now!.Roll(rng));
            }
            var early = Bonlo(Expansions.Classic, new Random(1));
            var late = Bonlo(Expansions.Kunark, new Random(1));
            check(early is { Level: 35, MaxHp: 1675, DamageMax: 74 } && late is { Level: 50, MaxHp: 32000, DamageMax: 175 }, $"Guard Bonlo is {early.Level}/{early.MaxHp}, then {late.Level}/{late.MaxHp}");
            MobProfile Of(NpcDef d) => GuardBook.Find(9034)!.At(d.Level)!.Adjust(MobClassDatabase.Find(9034, "freportw", d.Name, d.Level));
            check(Of(early).Resists[ResistType.Magic] < 200 && Of(late).Resists[ResistType.Magic] > 300, "Guard Bonlo's resistance did not change with the patch");
            check(GuardBook.Restore(9034, 35) == 50, "a guard from an old save keeps the old level");
            check(GuardBook.Restore(9034, 50) == 50 && GuardBook.Restore(1, 7) == 7, "a save changed a level it should keep");

            // Greater Faydark has spawn data of its own.
            Expansions.Set(Expansions.Classic);
            var fay = ZonePopulation.Census("gfaydark").Npcs.First(n => n.Name == "Guard Highmoon");
            var young = fay.SelectOccupant(new Random(1), null, false);
            Expansions.Set(Expansions.Kunark);
            var old = fay.SelectOccupant(new Random(1), null, false);
            check(young is { Level: >= 38 and <= 41, MaxHp: < 4000 } && old is { Level: 50, MaxHp: 32000 } && fay.SelectOccupant(new Random(1), null, false, 39).Level == 39, $"Guard Highmoon is {young.Level}/{young.MaxHp}, then {old.Level}/{old.MaxHp}");
        }
        finally { Expansions.Set(open); }
    }

    /// <summary>A guard at peace: one press or a spell starts the fight, and its death counts.</summary>
    /// <param name="tick">Runs the world for some seconds.</param>
    /// <param name="calm">Ends every fight.</param>
    internal static void Fight(GameplaySession game, WorldSession world, SpawnedNpc guard, Action<bool, string> check, Action<float> tick, Action calm)
    {
        var player = world.Player!;
        Vector3 Beside() => new(guard.WorldX + 2f, guard.WorldY + .1f, guard.WorldZ);
        CombatMob Mob() => game.Combat.Mobs.First(m => m.DefId == guard.Id);

        // Tab passes it over while there is anything else to fight.
        check(guard.Def.IsPeacefulGuard && guard.Def.IsAttackable && guard.Def.MaxHp == Mob().MaxHp && guard.Def.DamageMax == Mob().DamageMax && guard.Def.Level == Mob().Level, "a peaceful guard is not in combat with its own numbers");
        player.TeleportTo(Beside());
        game.SelectTarget(guard);
        game.ToggleAutoAttack();
        check(game.Combat.IsAutoAttacking && game.Combat.Target?.DefId == guard.Id, "one press did not start a fight with a guard");
        for (int i = 0; i < 20 && !Mob().Aggroed; i++)
        {
            player.TeleportTo(Beside());
            player.SetFacingYaw(-MathF.PI / 2f);
            // In a city that hates the player others may break it off.
            if (!game.Combat.IsAutoAttacking) { game.SelectTarget(guard); game.ToggleAutoAttack(); }
            tick(.5f);
        }
        check(Mob().Aggroed && !guard.Def.IsPeacefulGuard, $"{guard.Name} let itself be hit: alive {guard.IsAlive}, attacking {game.Combat.IsAutoAttacking}, helpless {game.Character.IsHelpless}, player dead {player.IsDead}, {Mob().Hp}/{Mob().MaxHp}, {guard.WorldPosition.X:0.0} {guard.WorldPosition.Y:0.0} {guard.WorldPosition.Z:0.0}, player {player.GlobalPosition}, fighting {string.Join(", ", game.Combat.Mobs.Where(m => m.Aggroed).Select(m => m.Name))}");
        game.Combat.StopAutoAttack();
        calm();

        // Greater numbers from Kunark on. Whoever lives changes at once, with nothing left of the old wounds.
        int open = Expansions.Open;
        var two = game.Content.Npcs.Where(n => n.IsAlive && !n.Busy && GuardBook.Find(n.Def.NpcTypeId) is { HasTwoVersions: true }).ToList();
        if (two.Count > 0)
        {
            var one = two[0];
            Expansions.Set(Expansions.Classic);
            tick(.2f);
            var (level, hp) = (one.Def.Level, one.CurrentHp);
            Expansions.Set(Expansions.PlanesOfPower);
            tick(.2f);
            var mob = game.MobOf(one)!;
            check(level < 50 && one.Def.Level >= level + 5 && one.CurrentHp > hp && mob.Hp == one.CurrentHp && mob.MaxHp == one.MaxHp && mob.Level == one.Def.Level,
                $"{one.Name} went from {level}/{hp} to {one.Def.Level}/{one.CurrentHp}, in combat {mob.Level}/{mob.Hp}/{mob.MaxHp}");
            GD.Print($"FACTION {one.Name}: {level}/{hp}, then {one.Def.Level}/{one.CurrentHp}");
            Expansions.Set(open);
            tick(.2f);
        }

        var peaceful = Mob();
        game.Combat.StopAutoAttack();
        peaceful.Aggroed = false;

        // A bard's area song passes over it, by hand and each time it sounds again, until it fights.
        game.Character.SetAllAbilities(true);
        peaceful.Hp = guard.CurrentHp = peaceful.MaxHp;
        int sounded = 0;
        void Sound(AbilityDef ability, float reach, bool again) { if (ability.Id == "bard_chords_of_dissonance") sounded++; }
        game.Combat.AreaStruck += Sound;
        for (int i = 0; i < 40 && sounded < 3; i++)
        {
            player.TeleportTo(Beside());
            if (!game.Combat.HasActiveSong && !game.Combat.IsSongCasting) game.Combat.TryUseAbility("bard_chords_of_dissonance");
            tick(.5f);
        }
        game.Combat.AreaStruck -= Sound;
        game.Combat.StopSong();
        check(sounded >= 3 && !Mob().Aggroed && Mob().Hp == Mob().MaxHp && !Mob().Effects.Any(e => e.Id == "song:bard_chords_of_dissonance"), $"an area song that sounded {sounded} times reached {guard.Name}: {Mob().Hp}/{Mob().MaxHp}, fighting {Mob().Aggroed}");
        calm();

        // A spell starts the fight as well.
        player.TeleportTo(Beside());
        game.SelectTarget(guard);
        game.Character.SetAllAbilities(true);
        string heard = "";
        void Hear(string text) => heard = text;
        game.Combat.Message += Hear;
        for (int i = 0; i < 12 && Mob().LocalDamage <= 0; i++)
        {
            // In a city that hates the player others interrupt the spell.
            if (i > 0) calm();
            player.TeleportTo(Beside());
            tick(.1f);
            game.SelectTarget(guard);
            game.Combat.TryUseAbility("cleric_smite");
            tick(3f);
        }
        check(Mob().LocalDamage > 0 || !guard.IsAlive, $"no spell worked on {guard.Name}: {heard} {Mob().Hp}/{Mob().MaxHp}, helpless {game.Character.IsHelpless}, target {game.Combat.Target?.Name}, resists {Mob().Profile.Resists.GetValueOrDefault(CampCheck.Game.Combat.ResistType.Magic)}, level {game.Character.Level} against {guard.Def.Level}, fighting {string.Join(", ", game.Combat.Mobs.Where(m => m.Aggroed).Select(m => m.Name))}");
        game.Combat.Message -= Hear;
        game.Character.SetAllAbilities(false);
    }
}

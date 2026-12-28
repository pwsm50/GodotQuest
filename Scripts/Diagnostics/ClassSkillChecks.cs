using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;
using static CampCheck.Diagnostics.MobClassChecks;

namespace CampCheck.Diagnostics;

/// <summary>
/// Sneak, Hide, Evade, Feign Death, Disarm, Pick Pocket, Bind Wound, Begging, Sense Heading and traps. CAMP_CHECK_CLASSSKILLS_ONLY=1
/// checks the rules without a world, a zone code also plays them there.
/// </summary>
internal static class ClassSkillChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"SKILLS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    internal static bool RunRules()
    {
        _failures = 0;
        Learning();
        Sneaking();
        Evading();
        Feigning();
        Disarming();
        Bandaging();
        int open = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        try { Advancing(); }
        finally { Expansions.Set(open); }
        Numbers();
        GD.Print($"SKILLS rules: {_failures} failures");
        return _failures == 0;
    }

    /// <summary>Uses the ability until it does what is wanted. Its reuse time passes in between.</summary>
    private static bool Until(CombatEngine engine, string ability, Func<bool> done, int tries = 200)
    {
        for (int i = 0; i < tries; i++)
        {
            for (int wait = 0; wait < 200 && engine.GetCooldownRemaining(ability) > 0f; wait++) engine.Tick(.1f);
            foreach (string stun in engine.Player.ActiveEffects.Where(e => e.IsStun).Select(e => e.Id).ToList()) engine.Player.RemoveEffect(stun);
            engine.TryUseAbility(ability);
            if (done()) return true;
        }
        return false;
    }

    private static (CharacterState Who, CombatEngine Engine) Fighter(ClassId of, int level)
    {
        CharacterState who = MobClassChecks.Player(of, level);
        CombatEngine engine = Engine(who);
        ProgressionHelper.LearnAutoAbilities(who);
        SkillDatabase.SetAllSkillsToCap(who);
        engine.SetPlayerPosition(0f, 0f, 0f);
        engine.SetPlayerFacing(0f);
        return (who, engine);
    }

    private static void Learning()
    {
        void Has(ClassId of, int level, string id)
        {
            CharacterState before = MobClassChecks.Player(of, level - 1), after = MobClassChecks.Player(of, level);
            ProgressionHelper.LearnAutoAbilities(before);
            ProgressionHelper.LearnAutoAbilities(after);
            Check((level == 1 || !before.HasLearned(id)) && after.HasLearned(id) && AbilityDatabase.Get(id)!.Level == level, $"{of} learns {id} at level {level}");
        }
        Has(ClassId.Rogue, 3, "rogue_hide");
        Has(ClassId.Rogue, 3, "rogue_evade");
        Has(ClassId.Rogue, 7, "rogue_pick_pocket");
        Has(ClassId.Rogue, 21, "rogue_disarm_traps");
        Has(ClassId.Ranger, 25, "ranger_hide");
        Has(ClassId.Monk, 17, "monk_feign_death");
        Has(ClassId.Warrior, 35, "warrior_disarm");
        CharacterState wizard = MobClassChecks.Player(ClassId.Wizard, 1);
        ProgressionHelper.LearnAutoAbilities(wizard);
        Check(ClassSkills.ForAll.Count == 3 && ClassSkills.ForAll.All(a => wizard.HasLearned(a.Id)), "everyone can bind wounds, sense their heading and beg");
        Check(!AbilityDatabase.All.Any(a => a.IsClassSkill && a.HasVendorScroll), "nobody sells class skills as scrolls");
        CharacterState old = MobClassChecks.Player(ClassId.Warrior, 12);
        CombatEngine engine = Engine(old);
        old.LearnAbility("warrior_disarm");
        engine.SetTarget(Custom(engine, ClassId.Warrior, 5));
        Check(!engine.TryUseAbility("warrior_disarm"), "an old character who learned Disarm at 10 waits for level 35");
    }

    private static void Sneaking()
    {
        var (who, engine) = Fighter(ClassId.Rogue, 30);
        CombatMob mob = Custom(engine, ClassId.Warrior, 20), sharp = Custom(engine, ClassId.Warrior, 20);
        sharp.Name = "a Royal Guard";
        // It looks along +Z, and the player stands in front of it, beside it or behind it.
        foreach (var m in new[] { mob, sharp }) (m.X, m.Y, m.Z, m.Yaw) = (0f, 0f, 0f, 0f);
        engine.SetPlayerPosition(0f, 0f, 5f);
        Check(!engine.GoesUnnoticedBy(mob), "someone who walks up is noticed");
        Check(Until(engine, "rogue_sneak", () => engine.IsSneaking), "Sneak works");
        Check(who.RunSpeedPercent <= -50f, $"it slows down ({who.RunSpeedPercent:0}%)");
        Check(!engine.GoesUnnoticedBy(mob) && engine.NoticeRange < 1f, "a creature still sees what is in front of it, a little later");
        engine.SetPlayerPosition(5f, 0f, 0f);
        Check(engine.GoesUnnoticedBy(mob), "but not what is beside it");
        engine.SetPlayerPosition(0f, 0f, -5f);
        Check(engine.GoesUnnoticedBy(mob), "or behind it");
        engine.SetPlayerPosition(0f, 0f, 5f);
        Check(Until(engine, "rogue_hide", () => engine.IsHidden) && engine.IsSneaking, "Hide works, and does not end Sneak");
        Check(engine.GoesUnnoticedBy(mob), "a hidden rogue is not seen from the front either");
        Check(!engine.GoesUnnoticedBy(sharp), "a Royal Guard sees through it");
        mob.Profile = new MobProfile { Level = 20, Class = ClassId.Warrior, SeesInvisible = true };
        Check(engine.GoesUnnoticedBy(mob), "seeing the invisible does not help against a rogue");
        engine.PlayerMoving = true;
        engine.Tick(.1f);
        Check(engine.IsHidden, "a sneaking rogue can move while hidden");
        for (int i = 0; i < 40; i++) engine.Tick(.1f);
        engine.TryUseAbility(ClassSkills.SenseHeadingId);
        Check(engine.IsHidden && engine.IsSneaking, "sensing the heading keeps both");
        for (int i = 0; i < 120; i++) engine.Tick(.1f);
        engine.TryUseAbility("rogue_sneak");
        engine.Tick(.1f);
        Check(!engine.IsSneaking && !engine.IsHidden, "without Sneak, moving ends Hide");
        engine.PlayerMoving = false;
        Until(engine, "rogue_sneak", () => engine.IsSneaking);
        Until(engine, "rogue_hide", () => engine.IsHidden);
        engine.HurtByTrap(1);
        Check(!engine.IsSneaking && !engine.IsHidden, "being hurt ends both");
        Until(engine, "rogue_hide", () => engine.IsHidden);
        mob.Hp = mob.MaxHp = 100000;
        engine.SetPlayerPosition(0f, 0f, -1f);
        engine.SetTarget(mob);
        engine.StartAutoAttack();
        for (int i = 0; i < 40; i++) engine.Tick(.1f);
        Check(!engine.IsHidden, "so does a blow");

        (_, engine) = Fighter(ClassId.Ranger, 40);
        mob = Custom(engine, ClassId.Warrior, 20);
        engine.SetPlayerPosition(0f, 0f, 5f);
        Until(engine, "ranger_hide", () => engine.IsHidden);
        Check(engine.GoesUnnoticedBy(mob), "a ranger hides from most");
        mob.Profile = new MobProfile { Level = 20, Class = ClassId.Warrior, SeesInvisible = true };
        Check(!engine.GoesUnnoticedBy(mob), "but not from those who see the invisible");
        engine.PlayerMoving = true;
        engine.Tick(.1f);
        Check(!engine.IsHidden && !engine.TryUseAbility("ranger_hide"), "and only while standing still");
    }

    private static void Evading()
    {
        var (_, world) = Fighter(ClassId.Rogue, 30);
        var tank = new CombatEngine(MobClassChecks.Player(ClassId.Warrior, 30), world);
        CombatMob mob = Custom(world, ClassId.Warrior, 25);
        mob.Hp = mob.MaxHp = 100000;
        tank.Anger(mob, 100f);
        world.Anger(mob, 300f);
        Check(mob.Aggroed && mob.Holder == null, "the creature is after the rogue");
        world.SetTarget(mob);
        world.StartAutoAttack();
        Check(!world.TryUseAbility(ClassSkills.EvadeId) && world.GetCooldownRemaining(ClassSkills.EvadeId) <= 0f, "Evade needs the attack to be off");
        world.StopAutoAttack();
        Check(Until(world, ClassSkills.EvadeId, () => mob.Holder == tank, 30), "Evade turns it to the tank");
        Check(mob.Threat.ContainsKey(world), "it has not forgotten the rogue");
        Check(world.GetCooldownRemaining("rogue_hide") > 5f, "Hide and Evade share their reuse time");
    }

    private static void Feigning()
    {
        var (who, engine) = Fighter(ClassId.Monk, 50);
        CombatMob young = Custom(engine, ClassId.Warrior, 30), old = Custom(engine, ClassId.Warrior, 45);
        int again = 0, feigned = 0, failed = 0;
        bool youngForgets = true, lies = true;
        for (int i = 0; i < 400; i++)
        {
            who.RestoreAll();
            old.Hp = old.MaxHp;
            engine.Anger(young);
            engine.Anger(old);
            for (int wait = 0; engine.GetCooldownRemaining("monk_feign_death") > 0f && wait < 200; wait++) { who.RestoreAll(); engine.Tick(.1f); }
            // A stunned monk cannot fall down.
            who.ClearEffects();
            engine.TryUseAbility("monk_feign_death");
            lies &= engine.IsLying;
            if (!engine.IsFeigned) { failed++; engine.StopFeigning(); continue; }
            feigned++;
            youngForgets &= !young.Aggroed && !old.Aggroed;
            if (i == 0 || feigned == 1)
            {
                for (int s = 0; s < 60; s++) engine.Tick(1f);
                Check(engine.IsFeigned && !old.Aggroed, "a minute later the monk still lies there, and nobody minds");
            }
            engine.StopFeigning();
            engine.Tick(.3f);
            engine.Tick(.3f);
            youngForgets &= !young.Aggroed;
            if (old.Aggroed) again++;
        }
        Check(lies && failed is > 10 and < 60, $"it failed {failed} times in 400 (about 6% at a skill of 200)");
        Check(youngForgets, "creatures below level 35 always forget");
        Check(again is > 0 and < 12, $"an older one came back {again} times in {feigned}, less often each time");

        (who, engine) = Fighter(ClassId.Monk, 50);
        engine.IsAtHome = _ => false;
        int returned = 0;
        for (int i = 0; i < 400; i++)
        {
            CombatMob mob = Custom(engine, ClassId.Warrior, 45);
            engine.Anger(mob);
            if (!Until(engine, "monk_feign_death", () => engine.IsFeigned)) break;
            engine.StopFeigning();
            engine.Tick(.6f);
            if (mob.Aggroed) returned++;
            engine.RemoveMob(mob.Id);
            who.RestoreAll();
        }
        Check(returned is > 50 and < 115, $"one that is still on the move comes back {returned} times in 400 (about 20%)");

        (_, engine) = Fighter(ClassId.Monk, 17);
        Check(engine.TryUseAbility("monk_feign_death") && engine.IsLying && engine.StartAutoAttack() == false, "without a target the attack does not start");
        var foe = Custom(engine, ClassId.Warrior, 10);
        engine.SetTarget(foe);
        engine.StartAutoAttack();
        Check(!engine.IsLying && !engine.IsFeigned, "attacking gets the monk up");
    }

    private static void Disarming()
    {
        var (_, engine) = Fighter(ClassId.Warrior, 60);
        CombatMob mob = Custom(engine, ClassId.Warrior, 30);
        mob.Hp = mob.MaxHp = 100000;
        (mob.X, mob.Z) = (0f, 1f);
        engine.SetTarget(mob);
        engine.WeaponOf = _ => null;
        Check(engine.TryUseAbility("warrior_disarm") && mob.Aggroed && mob.Effects.Count == 0, "someone without a weapon only gets angry");
        engine.WeaponOf = _ => ItemDatabase.All.First(i => i.WeaponDamage > 0);
        for (int i = 0; i < 130; i++) engine.Tick(.1f);
        engine.Player.RestoreAll();
        engine.Player.DebugUnkillable = true;
        Check(Until(engine, "warrior_disarm", () => mob.Effects.Any(e => e.Id == ClassSkills.DisarmEffect)), "sooner or later it loses its weapon");
        Check(mob.Effects.Sum(e => e.AttackModifier) == ClassSkills.DisarmedPower, "and hits less hard");
    }

    private static void Bandaging()
    {
        var (who, engine) = Fighter(ClassId.Warrior, 50);
        int Bandages() => who.Inventory.AllIds().Count(i => i == "bandages");
        who.Inventory.Store("bandages", 5);
        Check(!engine.TryUseAbility(ClassSkills.BindWoundId), "a healthy warrior needs no bandage");
        who.TakeDamage(who.Hp * 8 / 10);
        int hp = who.Hp;
        Check(engine.TryUseAbility(ClassSkills.BindWoundId) && engine.IsBandaging, "a wounded one begins to bind");
        for (int i = 0; i < 50; i++) engine.Tick(.1f);
        Check(Bandages() == 5 && who.Hp < hp + 40, "nothing happens before the end");
        for (int i = 0; i < 60; i++) engine.Tick(.1f);
        Check(!engine.IsBandaging && Bandages() == 4 && who.Hp >= hp + 43, $"175 skill heals 43 with one bandage ({who.Hp - hp} with resting)");
        engine.TryUseAbility(ClassSkills.BindWoundId);
        engine.PlayerMoving = true;
        engine.Tick(.1f);
        Check(!engine.IsBandaging && Bandages() == 4, "moving breaks it off and saves the bandage");
        engine.PlayerMoving = false;
        engine.TryUseAbility(ClassSkills.BindWoundId);
        engine.HurtByTrap(1);
        Check(!engine.IsBandaging, "so does being hurt");
        var friend = new CombatEngine(MobClassChecks.Player(ClassId.Wizard, 50), engine);
        friend.Player.TakeDamage(friend.Player.Hp * 9 / 10);
        engine.AllyTarget = friend;
        friend.SetPlayerPosition(30f, 0f, 0f);
        Check(!engine.TryUseAbility(ClassSkills.BindWoundId), "a friend far away cannot be reached");
        friend.SetPlayerPosition(1f, 0f, 0f);
        int theirs = friend.Player.Hp;
        engine.TryUseAbility(ClassSkills.BindWoundId);
        for (int i = 0; i < 105; i++) engine.Tick(.1f);
        Check(friend.Player.Hp > theirs && Bandages() == 3, $"one close by is healed for {friend.Player.Hp - theirs}");
        Check(ClassSkills.BindHeal(200) == 50 && ClassSkills.BindHeal(210) == 84 && ClassSkills.BindLimit(200) == .5f && ClassSkills.BindLimit(201) == .7f, "50 at a skill of 200 up to half health, 84 at 210 up to 70%");
    }

    /// <summary>What alternate advancement does for these skills.</summary>
    private static void Advancing()
    {
        static void Give(CharacterState who, params (int Id, int Rank)[] ranks)
            => who.Alternate.Restore(new AlternateSave { Ranks = ranks.ToDictionary(r => r.Id, r => r.Rank) });
        const int firstAid = 74, rapidFeign = 237, bandageWound = 263, trapNegotiation = 280, nimbleEvasion = 606, hastenedStealth = 622;

        var (monk, feigner) = Fighter(ClassId.Monk, 65);
        feigner.TryUseAbility("monk_feign_death");
        float before = feigner.GetCooldownRemaining("monk_feign_death");
        for (int i = 0; i < 200; i++) feigner.Tick(.1f);
        Give(monk, (rapidFeign, 3));
        feigner.TryUseAbility("monk_feign_death");
        Check(before > 5f && Math.Abs(before - 5f - feigner.GetCooldownRemaining("monk_feign_death")) < .01f, "Rapid Feign makes Feign Death ready 5 seconds sooner");

        var (warrior, medic) = Fighter(ClassId.Warrior, 65);
        warrior.Inventory.Store("bandages", 2);
        warrior.TakeDamage(warrior.Hp - warrior.MaxHp * 72 / 100);
        Check(!medic.TryUseAbility(ClassSkills.BindWoundId), "a bandage does nothing for a warrior at 72% health");
        Give(warrior, (firstAid, 3), (bandageWound, 3));
        int hp = warrior.Hp, heals = 0;
        medic.Message += text => { if (text.StartsWith("You bandage yourself for ")) heals = int.Parse(text["You bandage yourself for ".Length..^1]); };
        Check(medic.TryUseAbility(ClassSkills.BindWoundId), "with First Aid it does");
        for (int i = 0; i < 105; i++) medic.Tick(.1f);
        int skill = warrior.GetSkill(SkillDatabase.BindWound);
        Check(warrior.Hp > hp && heals == ClassSkills.BindHeal(skill) * 150 / 100, $"and heals half as much again with Bandage Wound ({heals})");

        var (rogue, thief) = Fighter(ClassId.Rogue, 65);
        thief.PlayerMoving = true;
        Check(!thief.TryUseAbility("rogue_hide"), "a rogue who runs cannot hide");
        Give(rogue, (nimbleEvasion, 5), (Aa.ShroudOfStealth, 1), (hastenedStealth, 3), (trapNegotiation, 3));
        Check(Until(thief, "rogue_hide", () => thief.IsHidden) && !thief.IsSneaking, "with Nimble Evasion they can");
        Check(Math.Abs(thief.GetCooldownRemaining("rogue_hide") - (AbilityDatabase.Get("rogue_hide")!.RecastSeconds - 3f)) < .01f, "Hastened Stealth makes it ready 3 seconds sooner");
        thief.Tick(.1f);
        CombatMob guard = Custom(thief, ClassId.Warrior, 60);
        guard.Name = "a Royal Guard";
        Check(thief.IsHidden && thief.GoesUnnoticedBy(guard), "with Shroud of Stealth not even a Royal Guard sees them");
    }

    private static void Numbers()
    {
        Check(ClassSkills.MostRobbedLevel(50) == 45 && ClassSkills.MostRobbedLevel(60) == 55, "thieves rob people up to level 45, and 55 at level 60");
        Check(GameplaySession.WindOf(GameplaySession.YawOf(0)) == "North" && GameplaySession.WindOf(GameplaySession.YawOf(128)) == "West"
              && GameplaySession.WindOf(GameplaySession.YawOf(256)) == "South" && GameplaySession.WindOf(GameplaySession.YawOf(384)) == "East", "the four winds");
        var npc = new SpawnedNpc { LootSeed = 5 };
        var left = new LootRoll(100, [new() { Id = "bandages", Count = 1 }]);
        Check(npc.Rob(left, 500, "bandages") == (100, "bandages") && npc.Rob(new(0, []), 5, "bandages") == (0, ""), "nobody can take more than there is");
        Check(npc.Stolen.Copper == 100 && npc.Stolen.Items.Count == 1, "a creature knows what was stolen");
        npc.Disarmed = true;
        npc.LootSeed = 6;
        Check(npc.Stolen.Copper == 0 && npc.Stolen.Items.Count == 0 && !npc.Disarmed, "the next one that comes up has everything again");
    }

    /// <summary>A known order of luck: the same number every time.</summary>
    private sealed class Fate(double value) : Random
    {
        public override double NextDouble() => value;
        public override int Next(int most) => (int)(value * most);
        public override int Next(int least, int most) => least + (int)(value * (most - least));
    }

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        _failures = 0;
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var who = game.Character;
        var player = world.Player!;
        who.SetAllAbilities(false);
        who.SetLevel(50);
        who.DebugUnkillable = true;
        // The checks use a rogue's and a monk's skills whatever the character is.
        foreach (string id in new[] { "rogue_sneak", "rogue_hide", "rogue_pick_pocket", "rogue_sense_traps", "rogue_disarm_traps", "monk_feign_death" }) who.LearnAbility(id);
        foreach (string skill in new[] { SkillDatabase.Sneak, SkillDatabase.Hide, SkillDatabase.PickPocket, SkillDatabase.FeignDeath, SkillDatabase.SenseTraps, SkillDatabase.DisarmTraps, SkillDatabase.Begging }) who.SetSkill(skill, 200);
        void Beside(SpawnedNpc npc, float away = 1.5f)
        {
            player.TeleportTo(new Vector3(npc.WorldX + away, npc.WorldY + .1f, npc.WorldZ));
            game.SelectTarget(npc);
        }

        // Someone with money in their pockets.
        var rich = game.Content.Npcs.Where(n => n.IsAlive && n.Def.IsAttackable && n.Def.Level < 40 && game.LeftOn(n) is { Copper: > 0 } && game.MobOf(n) is { AttacksOnSight: false }).ToList();
        GD.Print($"SKILLS      {rich.Count} peaceful creatures have coins");
        SpawnedNpc? victim = null;
        foreach (var npc in rich)
        {
            Beside(npc);
            game.TickForTest(.1f, 1);
            game.SkillLuck = new Fate(.2);
            int before = game.Combat.CoinsCopper, had = game.LeftOn(npc).Copper;
            if (!game.Combat.TryUseAbility("rogue_pick_pocket") || game.Combat.CoinsCopper == before && game.LeftOn(npc).Drops.Count == 0) continue;
            victim = npc;
            Check(game.Combat.CoinsCopper - before == had - game.LeftOn(npc).Copper || npc.Stolen.Items.Count > 0, $"stole {game.Combat.CoinsCopper - before} copper or {npc.Stolen.Items.Count} items from {npc.Name}, who now has less");
            Check(!game.MobOf(npc)!.Aggroed, "and does not notice");
            break;
        }
        if (rich.Count > 0) Check(victim != null, "somebody can be robbed");
        if (victim != null)
        {
            for (int i = 0; i < 12; i++) game.TickForTest(1f, 4);
            Beside(victim);
            game.TickForTest(.1f, 1);
            game.SkillLuck = new Fate(.01);
            game.Combat.TryUseAbility("rogue_pick_pocket");
            Check(game.MobOf(victim)!.Aggroed, "a clumsy thief gets a fight");

            // Lying down.
            who.RestoreAll();
            bool fell = false;
            for (int i = 0; i < 20 && !(fell = game.Combat.IsFeigned); i++) { game.Combat.TryUseAbility("monk_feign_death"); if (!game.Combat.IsFeigned) for (int s = 0; s < 11; s++) game.TickForTest(1f, 4); }
            game.TickForTest(.2f, 2);
            await Wait(1);
            Check(fell && player.IsLying && !player.IsDead && game.MoveNow().State == (byte)AvatarAnimState.Death, "the monk lies on the ground, for others as well");
            Check(!game.MobOf(victim)!.Aggroed, "and the fight is over");
            await capture("skills-feign");
            game.Combat.StopFeigning();
            game.TickForTest(.2f, 2);
            await Wait(.2);
            Check(!player.IsLying && player.CurrentState != AvatarAnimState.Death, "and gets up again");
        }

        // An enemy that attacks on sight does not notice a sneaking character behind it.
        var hunters = game.Content.Npcs.Where(n => n.IsAlive && n.Def.Kind == NpcKind.Mob && game.MobOf(n) is { AttacksOnSight: true, Aggroed: false }).OrderByDescending(n => n.Def.Level).Take(10).ToList();
        bool noticed = false;
        foreach (var hunter in hunters)
        {
            var mob = game.MobOf(hunter)!;
            who.SetLevel(Math.Max(1, hunter.Def.Level));
            who.AddEffect(new ActiveEffect { Id = ClassSkills.SneakEffect, Name = "Sneaking" });
            bool Notices()
            {
                for (int i = 0; i < 20 && !mob.Aggroed; i++)
                {
                    var forward = new Vector3(MathF.Sin(hunter.Yaw), 0, MathF.Cos(hunter.Yaw)) * -3f;
                    player.TeleportTo(new Vector3(hunter.WorldX, hunter.WorldY + .1f, hunter.WorldZ) + forward);
                    game.TickForTest(.1f, 1);
                }
                return mob.Aggroed;
            }
            bool heard = Notices(), sneaking = who.HasEffect(ClassSkills.SneakEffect);
            who.RemoveEffect(ClassSkills.SneakEffect);
            // Behind some there is a wall, and they notice nobody there.
            noticed = Notices();
            mob.Aggroed = false;
            if (!noticed) continue;
            Check(!heard, $"{hunter.Name} does not notice someone sneaking behind it, but does once they walk normally (still sneaking: {sneaking})");
            break;
        }
        if (hunters.Count == 0) GD.Print("SKILLS      nothing here attacks on sight");
        else Check(noticed, "somebody who walks normally is noticed");

        // Begging.
        game.SkillLuck = new Fate(.2);
        foreach (var merchant in game.Content.Npcs.Where(n => n.IsAlive && n.Def.IsMerchant).Take(1))
        {
            Beside(merchant);
            game.TickForTest(.1f, 1);
            int before = game.Combat.CoinsCopper;
            for (int i = 0; i < 12; i++) game.TickForTest(1f, 4);
            Beside(merchant);
            game.TickForTest(.1f, 1);
            Check(game.Combat.TryUseAbility(ClassSkills.BeggingId) && game.Combat.CoinsCopper == before, $"{merchant.Name} gives nothing to beggars");
        }

        // Traps.
        var traps = game.Traps.ToArray();
        GD.Print($"SKILLS      {traps.Length} traps");
        // A floor may be missing, so the character is put back every time.
        void Meet(ZoneDoors.Placed trap)
        {
            Vector3 middle = trap.Body.GlobalTransform * trap.Model.Bounds.GetCenter();
            player.TeleportTo(trap.Falls ? middle with { Y = trap.Bounds.Position.Y - 3f } : middle + Vector3.Down * .9f);
        }
        bool hurt = false;
        // Lava and falls hurt too, so only what a trap says counts.
        game.Combat.Message += text => hurt |= text.StartsWith("A trap hits");
        game.SkillLuck = new Fate(.2);
        foreach (var trap in traps.DistinctBy(t => t.Def.Model))
        {
            string name = $"{trap.Def.Model} {trap.Def.Id}";
            who.RestoreAll();
            hurt = false;
            for (int i = 0; i < 4 && !hurt; i++) { Meet(trap); game.TickForTest(1f, 4); }
            Check(hurt, trap.Falls ? $"{name} falls on whoever walks below" : $"{name} hurts whoever touches it");
            if (trap.Falls)
            {
                float hung = trap.Rest.Origin.Y;
                // Out from under it, or it would fall again.
                player.TeleportTo(player.GlobalPosition + Vector3.Right * 15f);
                await Wait(1);
                Check(trap.Body.GlobalPosition.Y < hung - 1f, "it has come down");
                await Wait(5);
                Check(Math.Abs(trap.Body.GlobalPosition.Y - hung) < .1f, "and goes up again");
            }
            for (int i = 0; i < 12; i++) { Meet(trap); game.TickForTest(1f, 4); }
            Meet(trap);
            Check(game.Combat.TryUseAbility("rogue_disarm_traps") && traps.Count(t => !game.IsArmed(t)) > 0, "a thief disarms it");
            hurt = false;
            for (int i = 0; i < 4; i++) { Meet(trap); game.TickForTest(1f, 4); }
            // The skill picks the nearest trap, and others may hang beside it.
            if (traps.Count(t => ZoneDoors.Distance(t, player.GlobalPosition) < 6f) == 1) Check(!hurt, "and it is harmless");
        }
        GD.Print($"SKILLS zone: {_failures} failures");
        return _failures == 0;
    }
}

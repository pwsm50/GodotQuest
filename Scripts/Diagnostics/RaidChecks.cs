using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Raid bosses. CAMP_CHECK_RAID_ONLY=1 checks the rules without a world, a zone code checks how they act on the world.</summary>
internal static class RaidChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"RAID {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    private static bool Done()
    {
        GD.Print($"RAID {_failures} failures");
        return _failures == 0;
    }

    private static CombatEngine Arena(int seed = 3)
    {
        var draft = new CharacterDraft { Name = "Tester", Race = RaceId.Human, Class = ClassId.Warrior, Deity = CharacterCreationRules.GetAvailableDeities(RaceId.Human, ClassId.Warrior)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var player = new CharacterState(draft);
        player.SetLevel(50);
        player.RestoreAll();
        player.DebugUnkillable = true;
        var engine = new CombatEngine(player, seed);
        engine.SetPlayerFacing(0f);
        return engine;
    }

    private static CombatMob Boss(CombatEngine engine, int type, float distance = 1.5f)
    {
        RaidRules rules = RaidMobs.Find(type)!;
        MobProfile profile = MobClassDatabase.Find(type, "", rules.Name, 55);
        int hp = rules.Hp > 0 ? rules.Hp : 32000;
        var mob = new CombatMob { Id = type, DefId = "raid" + type, Name = rules.Name, Level = rules.Level > 0 ? rules.Level : profile.Level, Hp = hp, MaxHp = hp, DamageMin = 1, DamageMax = 2, Z = distance, Yaw = MathF.PI };
        mob.Profile = profile;
        mob.SetRaid(rules);
        engine.AddMob(mob);
        return mob;
    }

    private static void Run(CombatEngine engine, float seconds)
    {
        for (float t = 0; t < seconds; t += 1f) { engine.Tick(1f); engine.Player.Heal(100000); }
    }

    internal static bool RunRules()
    {
        _failures = 0;
        Data();
        DeathTouch();
        Fear();
        Spells();
        Summoning();
        Later();
        Words();
        return Done();
    }

    /// <summary>What the bosses of the later expansions can do beside their spells.</summary>
    private static void Later()
    {
        (int, string) gorenaire = (86000, "Gorenaire"), silverwing = (108509, "Silverwing"), magmaton = (217059, "Magmaton");
        MobProfile Of((int Type, string Name) who) => MobClassDatabase.Find(who.Type, "", who.Name, 60);
        int open = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        try
        {
            (CombatEngine Engine, CombatMob Mob) Meet((int Type, string Name) who, ClassId cls, float distance, int seed = 3)
            {
                var draft = new CharacterDraft { Name = "Tester", Race = cls == ClassId.Shaman ? RaceId.Barbarian : RaceId.Human, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(cls == ClassId.Shaman ? RaceId.Barbarian : RaceId.Human, cls)[0] };
                draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
                var player = new CharacterState(draft);
                player.SetLevel(65);
                SkillDatabase.SetAllSkillsToCap(player);
                ProgressionHelper.LearnAutoAbilities(player);
                player.RestoreAll();
                player.DebugUnkillable = true;
                var engine = new CombatEngine(player, seed);
                engine.SetPlayerFacing(0f);
                var mob = new CombatMob { Id = who.Type, DefId = "later" + who.Type, Name = who.Name, Level = 60, Hp = 100000, MaxHp = 100000, DamageMin = 1, DamageMax = 2, Z = distance, CastsFromList = false };
                mob.Profile = Of(who);
                engine.AddMob(mob);
                engine.SetTarget(mob);
                return (engine, mob);
            }
            bool Burns((int, string) type, float distance)
            {
                for (int seed = 1; seed < 9; seed++)
                {
                    var (engine, mob) = Meet(type, ClassId.Wizard, distance, seed);
                    engine.Player.LearnAbility(Lure.Id, "check");
                    if (!engine.TryUseAbility(Lure.Id)) continue;
                    for (int i = 0; i < 150; i++) engine.Tick(.1f);
                    if (mob.Hp < mob.MaxHp) return true;
                }
                return false;
            }
            Check(!Burns(gorenaire, 20f) && Burns(gorenaire, 2f), $"{Lure.Name} does nothing to Gorenaire from afar, but does from below");
            Check(Burns(magmaton, 20f), "other bosses can be burned from afar");
            var (knight, silver) = Meet(silverwing, ClassId.Warrior, 2f);
            var said = new List<string>();
            knight.Message += said.Add;
            knight.TryUseAbility("warrior_taunt");
            Check(said.Any(s => s.Contains("ignores your taunts")), "Silverwing cannot be taunted");
            Check(Of(gorenaire).Setting(MobSpecial.FleesAt, 0, 0) == 10 && Of(silverwing).Setting(MobSpecial.FleesAt, 0, 0) == 0, "Gorenaire runs at a tenth of her health, Silverwing never");
            // From afar, since up close his blows stop the spell.
            var (shaman, magma) = Meet(magmaton, ClassId.Shaman, 20f);
            var slow = AbilityDatabase.All.Last(a => a.ClassName == "SHAMAN" && a.SlowPct > 0f && !a.HasFlag("snare") && a.TargetType == AbilityTarget.SingleEnemy);
            shaman.Player.LearnAbility(slow.Id, "check");
            for (int n = 0; n < 40 && magma.HastePercent <= 0f; n++)
            {
                shaman.Player.RestoreAll();
                shaman.TryUseAbility(slow.Id);
                for (int i = 0; i < 120; i++) shaman.Tick(.1f);
            }
            Check(magma.HastePercent > 0f && magma.SlowPercent == 0f, $"{slow.Name} quickens Magmaton by {magma.HastePercent:0}%");
        }
        finally { Expansions.Set(open); }
    }

    private static AbilityDef Lure => AbilityDatabase.All.Last(a => a.ClassName == "WIZARD" && a.Name.StartsWith("Lure of Ice"));

    /// <summary>Battle cries and last words.</summary>
    private static void Words()
    {
        Check(CreatureWords.Types.Count > 6000, $"{CreatureWords.Types.Count} creatures have something to say");
        var stage = new QuestChecks.Stage("dreadlands");
        var engine = new Game.Quests.QuestEngine(stage);
        stage.Came = engine.Arrive;
        SpawnedNpc dragon = stage.Spawn(86000, 0, default)!;
        engine.Tick(1f);
        stage.Said.Clear();
        stage.Foes.Add(dragon);
        engine.Tick(1f);
        Check(stage.Said.Any(s => s.Contains("Why must you mortals")), "Gorenaire shouts when she is attacked: " + string.Join(" | ", stage.Said));
        stage.Said.Clear();
        engine.Slay(dragon);
        Check(stage.Said.Any(s => s.Contains("lost soul")), "and when she kills: " + string.Join(" | ", stage.Said));
    }

    private static void Data()
    {
        Check(RaidMobs.All.Count == 23, $"{RaidMobs.All.Count} raid bosses");
        foreach (RaidRules rules in RaidMobs.All)
        {
            MobProfile profile = MobClassDatabase.Find(rules.TypeId, "", rules.Name, 55);
            MobProfile raid = RaidMobs.Adjust(profile, rules);
            bool touched = profile.Spells.Entries.Any(e => e.Spell.Name == "Cazic Touch");
            Check(profile.TypeId == rules.TypeId && profile.Source == MobClassSource.Takp && raid.Has(MobSpecial.Summon)
                && touched == rules.DeathTouchSeconds > 0f && raid.Spells.Entries.All(e => e.Spell.Name != "Cazic Touch")
                && !raid.Has(MobSpecial.Rampage) && !raid.Has(MobSpecial.Flurry),
                $"{rules.Name}: level {profile.Level} {raid.Class}, summons, {(touched ? "death touch" : "no death touch")}");
        }
        bool Enrages(int type) => MobClassDatabase.Find(type, "", RaidMobs.Find(type)!.Name, 55).Has(MobSpecial.Enrage);
        Check(!new[] { 32040, 73057, 64001, 39138, 72005, 72006, 76003, 76006, 71059, 71012, 71013 }.Any(Enrages) && new[] { 71021, 71034, 71057, 71060, 71065, 71072, 71075, 71076 }.All(Enrages), "only the Sky bosses that should enrage do");
    }

    private static void DeathTouch()
    {
        List<string> Names(int type, float distance, float seconds, int resist, out int damage)
        {
            CombatEngine engine = Arena();
            engine.Player.AddEffect(new ActiveEffect { Id = "mr", Name = "mr", DurationSeconds = 9999, RemainingSeconds = 9999, ResistModifiers = { ["SV_MAGIC"] = resist } });
            CombatMob boss = Boss(engine, type, distance);
            boss.CastsFromList = false;
            var said = new List<string>();
            int most = 0;
            engine.RaidShout += (_, text) => { if (text == "TESTER") said.Add(text); };
            engine.DamageReceived += (_, amount) => { if (amount >= 20000) most++; };
            boss.Aggroed = true;
            Run(engine, seconds);
            damage = most;
            return said;
        }
        int close = Names(76003, 1.5f, 95, 300, out int hits).Count;
        Check(close == 3 && hits == 3, $"Innoruuk calls the name every 30 seconds and nothing helps beside him ({close} calls, {hits} deaths in 95 s)");
        int far = Names(76003, 40f, 610, 100, out hits).Count;
        Check(far == 20 && hits is > 0 and < 16, $"at a distance magic resistance saves some ({hits} of {far} deaths)");
        far = Names(76003, 40f, 610, 0, out int bare).Count;
        Check(bare > hits, $"and without resistance more land ({bare} of {far})");
        Check(Names(71075, 1.5f, 4, 0, out _).Count == 1, "the Keeper of Souls opens with it");
        Check(Names(71012, 1.5f, 40, 0, out _).Count == 0, "the Spiroc Lord waits 45 seconds");
    }

    private static void Fear()
    {
        CombatEngine engine = Arena();
        CombatMob thule = Boss(engine, 72005, 200f), dread = Boss(engine, 72007), idle = Boss(engine, 72009, 100f);
        var said = new List<string>();
        engine.RaidShout += (mob, text) => { if (mob == thule) said.Add(text); };
        Run(engine, 40);
        Check(said.Count == 0, "Cazic Thule is quiet while nobody fights");
        dread.Aggroed = true;
        dread.PlayerDamage = 1;
        Run(engine, 65);
        Check(said.Count(s => s == "TESTER") == 2 && !thule.Aggroed, $"fighting Dread makes him death touch from across the plane ({said.Count})");
        dread.Aggroed = false;
        said.Clear();
        thule.Aggroed = true;
        engine.Tick(1);
        Check(said.Count == 1 && said[0].StartsWith("Denizens of Fear") && dread.Aggroed && idle.Aggroed, "attacking him calls the whole plane");

        engine = Arena();
        thule = Boss(engine, 72005, 200f);
        Boss(engine, 72007, 10f).AttacksOnSight = false;
        said.Clear();
        var heard = new List<string>();
        engine.RaidShout += (_, text) => said.Add(text);
        engine.Message += heard.Add;
        Run(engine, 605);
        Check(said.Count == 1 && said[0].StartsWith("Beware all infidels") && heard.Contains("Dread says, 'Such is the will of Cazic-Thule!'"), "every ten minutes he threatens, and his minions answer");
    }

    private static void Spells()
    {
        Dictionary<string, int> Cast(int type, float seconds, out CombatEngine engine, out CombatMob boss, int healthPercent = 90)
        {
            var cast = new Dictionary<string, int>();
            engine = Arena();
            boss = Boss(engine, type);
            engine.MobCastFinished += (_, spell, _, _) => cast[spell.Name] = cast.GetValueOrDefault(spell.Name) + 1;
            boss.Aggroed = true;
            // Some spells wait until the boss is hurt.
            boss.Hp = boss.MaxHp * healthPercent / 100;
            Run(engine, seconds);
            return cast;
        }
        string Text(Dictionary<string, int> cast) => string.Join(", ", cast.Select(c => $"{c.Key} x{c.Value}"));
        var nagafen = Cast(32040, 120, out _, out _);
        Check(nagafen.GetValueOrDefault("Lava Breath") is >= 6 and <= 10 && nagafen.GetValueOrDefault("Dragon Roar") is >= 3 and <= 4, "Lord Nagafen in two minutes: " + Text(nagafen));
        var vox = Cast(73057, 60, out _, out CombatMob lady);
        Check(vox.GetValueOrDefault("Frost Breath") >= 3 && vox.GetValueOrDefault("Dragon Roar") >= 1, "Lady Vox: " + Text(vox));

        // Hurt, she heals. Drained, she cannot.
        foreach (bool drained in new[] { false, true })
        {
            CombatEngine arena = Arena();
            lady = Boss(arena, 73057);
            lady.Hp = 12000;
            lady.Aggroed = true;
            for (int i = 0; i < 60; i++) { if (drained) lady.Mana = 0; arena.Tick(1); arena.Player.Heal(100000); }
            Check(drained ? lady.Hp == 12000 : lady.Hp > 12000, $"Lady Vox {(drained ? "without mana cannot heal" : "heals herself")} ({lady.Hp})");
        }
        var fear = Cast(72006, 120, out _, out _);
        Check(fear.GetValueOrDefault("Rotting Flesh") >= 3 && fear.GetValueOrDefault("Dragon Roar") >= 3, "a dracoliche: " + Text(fear));
        // His touches heal him, so he starts low enough to stay hurt for the whole minute.
        var maestro = Cast(76006, 60, out _, out CombatMob rancor, healthPercent: 50);
        Check(maestro.GetValueOrDefault("Life Drain") >= 2 && rancor.Spells.First(e => e.Spell.Name == "Life Drain").Spell.Resist == ResistType.Poison && rancor.Profile.Has(MobSpecial.DualWield), "Maestro of Rancor: " + Text(maestro));
        Check(MobClassDatabase.Spell("Life Drain")!.Resist == ResistType.Magic, "the Maestro's own version leaves the shared spell alone");

        CombatEngine tap = Arena();
        rancor = Boss(tap, 76006);
        rancor.Hp = 1000;
        for (int i = 0; i < 20; i++) tap.MobCastNow(rancor, rancor.Spells.First(e => e.Spell.Name == "Life Drain").Spell);
        Check(rancor.Hp > 1000, $"Life Drain gives the Maestro health ({rancor.Hp})");

        CombatEngine thrown = Arena();
        CombatMob thule = Boss(thrown, 72005);
        var throws = new List<(float Out, float Up)>();
        thrown.PlayerThrown += (_, outward, upward) => throws.Add((outward, upward));
        thrown.MobCastNow(thule, MobClassDatabase.Spell("Avatar Power")!);
        for (int i = 0; i < 10 && throws.Count < 2; i++) thrown.MobCastNow(thule, MobClassDatabase.Spell("Gravity Flux")!);
        Check(throws.Count == 2 && throws[0].Out > 20 && throws[1].Up > throws[0].Up, "Avatar Power throws back and Gravity Flux up");
    }

    private static void Summoning()
    {
        CombatEngine engine = Arena();
        CombatMob boss = Boss(engine, 72008, 40f);
        boss.Level = 50;
        int summons = 0;
        engine.PlayerSummoned += _ => summons++;
        boss.Aggroed = true;
        boss.Hp = boss.MaxHp / 2;
        boss.PlayerDamage = boss.MaxHp / 10;
        engine.Tick(5);
        Check(summons == 0, "no summoning at ten percent of its health");
        boss.PlayerDamage = boss.MaxHp / 10 + 1;
        engine.Tick(5);
        Check(summons == 1, "one point more and it summons");
    }

    /// <summary>How a boss, a throw and a fright act on the world.</summary>
    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world)
    {
        _failures = 0;
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        if (game.Content.Population != null)
        {
            Residents(game, world);
            if (world.ZoneCode == "airplane") KeeperOfSouls(game);
            return Done();
        }
        // Everything else stays out of this.
        foreach (CombatMob mob in game.Combat.Mobs) mob.AttacksOnSight = false;
        Vector3 at = player.GlobalPosition;
        NpcDef Def(int type, string name, int level, int hp) => new()
        {
            Id = "raid_" + type, Name = name, Kind = NpcKind.Mob, IsAttackable = true, ModelCode = "hum", Level = level, HeightFeet = 6, SourceType = type,
            MaxHp = hp, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity,
            OffsetX = at.X + 2 - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y,
        };
        SpawnedNpc phinigel = game.SpawnForTest(Def(64001, "Phinigel Autropos", 53, 16250));
        CombatMob wizard = game.Combat.Mobs.Single(m => m.DefId == phinigel.Id);
        Check(phinigel.Def.IsRaidBoss && wizard.Raid != null && wizard.Level == 50 && wizard.MaxHp == RaidTuning.Find(64001)!.Now.Hp && wizard.Hp == wizard.MaxHp && phinigel.CurrentHp == wizard.MaxHp, $"Phinigel is a raid boss with level 50 and {wizard.MaxHp} health");
        Check(wizard.IsTuned && !wizard.Profile.Has(MobSpecial.StunImmune) && wizard.Profile.Has(MobSpecial.CharmImmune) && wizard.SpellPower == RaidTuning.Find(64001)!.Spells, "he can be stunned but not charmed, as in EverQuest, and his spells are as strong as his blows");
        game.Combat.DismissMob(wizard);
        SpawnedNpc imitation = game.SpawnForTest(Def(0, "Lord Nagafen", 55, 32000));
        Check(!imitation.Def.IsRaidBoss, "a name alone makes no raid boss");
        game.Combat.DismissMob(game.Combat.Mobs.Single(m => m.DefId == imitation.Id));

        SpawnedNpc npc = game.SpawnForTest(Def(72007, "Dread", 51, 15616));
        CombatMob boss = game.Combat.Mobs.Single(m => m.DefId == npc.Id);
        boss.CastsFromList = false;
        game.TickForTest(1, 20);
        Check(boss.Aggroed, "Dread attacks on sight");
        boss.Aggroed = boss.AttacksOnSight = false;

        async Task Wait(double seconds) => await player.ToSignal(player.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        MobSpell power = MobClassDatabase.Spell("Avatar Power")!;
        Vector3 before = player.GlobalPosition;
        game.Combat.SetPlayerPosition(before.X, before.Y, before.Z);
        game.Combat.MobCastNow(boss, power);
        float top = 0f;
        for (int i = 0; i < 12; i++) { await Wait(.2); top = MathF.Max(top, player.GlobalPosition.Y - before.Y); }
        float flown = new Vector2(player.GlobalPosition.X - before.X, player.GlobalPosition.Z - before.Z).Length();
        Check(top > 1f && flown > 5f, $"Avatar Power throws the player {flown:F0} m, {top:F1} m high");

        player.TeleportTo(before);
        await Wait(.5);
        before = player.GlobalPosition;
        game.Character.AddEffect(new ActiveEffect { Id = "fear", Name = "Fear", IsDebuff = true, IsFear = true, DurationSeconds = 3, RemainingSeconds = 3 });
        float ran = 0f;
        for (int i = 0; i < 10; i++) { await Wait(.2); ran = MathF.Max(ran, player.GlobalPosition.DistanceTo(before)); }
        Check(ran > 3f && player.DrivenDirection != null, $"a frightened player runs ({ran:F0} m in 2 s)");
        game.Character.ClearEffects();
        await Wait(.3);
        Check(player.DrivenDirection == null && player.InputEnabled, "and is in control again afterward");

        // Lord Nagafen frightens and then kills. Whoever wakes up is no longer afraid.
        game.Character.DebugUnkillable = false;
        game.Character.AddEffect(new ActiveEffect { Id = "fear", Name = "Fear", IsDebuff = true, IsFear = true, DurationSeconds = 600, RemainingSeconds = 600 });
        await Wait(.3);
        bool ranFirst = player.DrivenDirection != null;
        game.Character.TakeDamage(1000000);
        bool died = !game.Character.IsAlive;
        for (int i = 0; i < 30 && !game.Character.IsAlive; i++) await Wait(.2);
        await Wait(.3);
        Check(ranFirst && died && game.Character.IsAlive && !game.Character.IsFeared && player.DrivenDirection == null && player.InputEnabled, "death ends the fear, and the player wakes up in control");
        return Done();
    }

    /// <summary>
    /// The Keeper of Souls comes 20 minutes after the first death on his island, whoever it was, and that also while nobody is there.
    /// In the open world he leaves again, and 4 hours pass before another death calls him. In a private copy he waits.
    /// </summary>
    private static void KeeperOfSouls(GameplaySession game)
    {
        const int keeper = 71075, carrier = 71017, harvester = 71018;
        static bool Up(ContentRuntime c) => c.Populated.Any(n => n.IsAlive && n.Def.OccupantType == keeper);
        static bool Kill(ContentRuntime c, int type)
        {
            if (c.Populated.FirstOrDefault(n => n.IsAlive && n.Def.OccupantType == type) is not { } npc) return false;
            c.NotifyNpcKilled(npc.Id, "a check", credited: false);
            return !npc.IsAlive;
        }
        static void Pass(ContentRuntime c, float minutes) { for (int i = 0; i < minutes * 120; i++) c.Tick(.5f); }

        foreach (var copy in new[] { null, RaidGates.Of("sky") })
        {
            string where = copy == null ? "in the open world" : "in a private copy";
            foreach (int first in new[] { carrier, harvester, 71070, 71110, 71071, 71100 })
            {
                var plane = new ContentRuntime(game.Content.Zone, copy: copy);
                string name = plane.Population!.Types[first].Name;
                // Those who come from others: their forebears die, and only the last death counts here.
                foreach (int before in first switch { 71070 => new[] { carrier }, 71110 => [harvester], 71071 => [carrier, 71070], 71100 => [harvester, 71110], _ => [] })
                    if (!Kill(plane, before)) Check(false, $"no {before} to kill");
                foreach (var n in plane.Populated.Where(n => !n.IsAlive && n.Def.Point!.Event?.Spawn.Contains(keeper) == true)) n.RespawnTimer = -1f;
                plane._eventLocks.Clear();
                Pass(plane, 60);
                bool calm = !Up(plane), fell = Kill(plane, first);
                Pass(plane, 10);
                // Another one in between changes nothing.
                Kill(plane, carrier);
                Pass(plane, 9.9f);
                bool early = Up(plane);
                Pass(plane, .2f);
                Check(calm && fell && !early && Up(plane), $"{where} the Keeper of Souls comes 20 minutes after the death of {name}, not before and not without it");
                if (first is not (carrier or harvester)) continue;
                Pass(plane, 47);
                bool stays = Up(plane);
                Pass(plane, 5);
                Check(stays && Up(plane) == (copy != null), copy == null ? "and leaves after 48 minutes" : "and waits for the raid, however long that takes");
                if (copy != null) { Pass(plane, 240); Check(Up(plane), "also after hours"); continue; }
                bool again = Kill(plane, harvester);
                Pass(plane, 21);
                Check(again && !Up(plane), "another death does not call him so soon");
                Pass(plane, 150);
                again = Kill(plane, harvester);
                Pass(plane, 20.1f);
                Check(again && Up(plane), "but 4 hours after the first one it does");
            }
        }

        // Nobody is there, or the game is closed.
        ContentRuntime content = game.Content;
        foreach (var n in content.Populated.Where(n => n.IsAlive && n.Def.OccupantType is keeper).ToList()) content.Vanish(n);
        foreach (var n in content.Populated.Where(n => n.Def.Point!.Event?.Spawn.Contains(keeper) == true)) n.RespawnTimer = -1f;
        content._eventLocks.Clear();
        game.Repopulate();
        bool killed = Kill(content, carrier);
        WorldSave save = game.CaptureWorld("");
        game.RestoreWorld(save);
        content.Tick(.5f);
        bool soon = Up(content);
        save.SavedMs -= 19 * 60_000;
        game.RestoreWorld(save);
        content.Tick(.5f);
        bool almost = Up(content);
        save.SavedMs -= 61_000;
        game.RestoreWorld(save);
        content.Tick(.5f);
        Check(killed && !soon && !almost && Up(content), "his 20 minutes go on while nobody is in the zone");
        Kill(content, keeper);
        save = game.CaptureWorld("");
        content._eventLocks.Clear();
        game.RestoreWorld(save);
        killed = Kill(content, harvester);
        Pass(content, 21);
        Check(killed && !Up(content), "whoever leaves and comes back cannot call him again at once");
        save.SavedMs -= 4 * 3_600_000;
        game.RestoreWorld(save);
        killed = Kill(content, harvester);
        Pass(content, 20.1f);
        Check(killed && Up(content), "4 hours later they can");
    }

    /// <summary>The bosses of a zone as its spawn data brings them, each through the deaths that call it, and again after its own.</summary>
    private static void Residents(GameplaySession game, WorldSession world)
    {
        ContentRuntime content = game.Content;
        ZonePopulation data = content.Population!;
        SpawnedNpc? Up(int type) => content.Populated.FirstOrDefault(n => n.IsAlive && n.Def.OccupantType == type);
        CombatMob? Fighter(SpawnedNpc npc) => game.Combat.Mobs.FirstOrDefault(m => m.DefId == npc.Id && m.IsAlive);
        // How each boss arrived, noted before the check calms them all.
        var temper = new Dictionary<int, bool>();
        void Settle()
        {
            game.TickForTest(.2f, 2);
            foreach (CombatMob mob in game.Combat.Mobs) if (mob.IsAlive && mob.Raid is { } raid) temper.TryAdd(raid.TypeId, mob.AttacksOnSight);
            foreach (CombatMob mob in game.Combat.Mobs) { mob.Aggroed = false; mob.AttacksOnSight = false; }
        }
        // Whatever keeps a creature coming back dies first. Then the creature stays dead.
        bool Slay(int type, HashSet<int>? busy = null)
        {
            busy ??= new();
            if (!busy.Add(type)) return true;
            foreach (int keeper in data.Events.Where(e => e.While.Length > 0 && e.On.Contains(type)).SelectMany(e => e.While)) Slay(keeper, busy);
            for (int i = 0; i < 80 && Up(type) is { } npc; i++)
            {
                if (Fighter(npc) is { } mob) game.Combat.DismissMob(mob);
                Settle();
            }
            return Up(type) == null;
        }
        // Says something from beside it, as typed in the chat window.
        void Speak(SpawnedNpc npc, string words)
        {
            world.Player!.TeleportTo(new Vector3(npc.WorldX + 1f, npc.WorldY, npc.WorldZ));
            content.EndDialog();
            game.SelectTarget(npc);
            game.ChatInput(words);
        }
        // Follows the chain of deaths back to something that is simply there.
        bool Bring(int type, HashSet<int> tried)
        {
            if (Up(type) != null) return true;
            if (!tried.Add(type)) return false;
            foreach (SpawnEvent told in data.Events.Where(e => e.Say != 0 && e.Spawn.Contains(type)))
                if (Bring(told.Say, tried))
                {
                    Speak(Up(told.Say)!, "Llaw eht htiw eno ma I");
                    Settle();
                    if (Up(type) != null) return true;
                }
            foreach (SpawnEvent cause in data.Events.Where(e => e.Spawn.Contains(type)))
                foreach (int victim in cause.On)
                {
                    if (!Bring(victim, tried)) continue;
                    foreach (int each in cause.Last ? cause.On : new[] { victim }) Slay(each);
                    foreach (SpawnedNpc late in content.Populated.Where(n => n.Def.Point!.Event == cause && n.RespawnTimer > 0f)) late.RespawnTimer = .1f;
                    Settle();
                    if (Up(type) != null) return true;
                }
            return false;
        }

        Settle();
        foreach (RaidRules rules in RaidMobs.All.Where(r => data.Types.ContainsKey(r.TypeId)))
        {
            CreatureType type = data.Types[rules.TypeId];
            for (int visit = 1; visit <= 2; visit++)
            {
                if (!Bring(rules.TypeId, new())) { Check(false, $"{rules.Name} never came (visit {visit})"); break; }
                SpawnedNpc npc = Up(rules.TypeId)!;
                CombatMob? mob = Fighter(npc);
                if (mob == null) { Check(false, $"{rules.Name} has no fight (visit {visit})"); break; }
                int level = rules.Level > 0 ? rules.Level : type.Level, hp = rules.Health > 0 ? rules.Health : type.Hp;
                MobProfile expected = RaidMobs.Adjust(MobClassDatabase.Find(rules.TypeId, "", rules.Name, level), rules);
                bool same = npc.Def.IsRaidBoss && mob.Raid?.TypeId == rules.TypeId && (rules.AggroMeters <= 0f || npc.Def.AggroRangeMeters == rules.AggroMeters)
                    && mob.Level == level && npc.MaxHp == hp && mob.DamageMax == type.DamageMax && mob.Name == rules.Name
                    && mob.Spells.Select(e => e.Spell.Name).SequenceEqual(expected.Spells.Entries.Where(e => level >= e.MinLevel && level <= e.MaxLevel).Select(e => e.Spell.Name)) && mob.Profile.Has(MobSpecial.Summon);
                float floor = world.ClosestFloor(npc.WorldX, npc.WorldZ, npc.WorldY, 60f, float.NaN);
                Check(same && temper.TryGetValue(rules.TypeId, out bool angry) && angry == rules.AttacksOnSight,
                    $"{rules.Name} (visit {visit}): level {mob.Level}, {npc.MaxHp} health, hits to {mob.DamageMax}, {mob.Spells.Count} spells, at {npc.Def.EqX:0},{npc.Def.EqY:0},{npc.WorldY / .3048f:0}, {npc.WorldY - floor:0.0} m above the floor");
                bool gone = Slay(rules.TypeId);
                temper.Remove(rules.TypeId);
                float timer = npc.RespawnTimer;
                bool waits = npc.Def.Point!.Event != null ? timer < 0f : MathF.Abs(timer - npc.Def.Point.RespawnSeconds) <= npc.Def.Point.VarianceSeconds / 2 + 100f;
                Check(gone && waits, $"{rules.Name} stays dead and {(timer < 0f ? "waits for its chain" : $"returns in {timer / 3600f:0.0} hours")}");
                content._eventLocks.Clear();
                foreach (SpawnedNpc dead in content.Populated.Where(n => !n.IsAlive && n.Def.Point!.Event == null && n.RespawnTimer > 0f)) dead.RespawnTimer = .1f;
                Settle();
            }
        }
        if (data.Types.ContainsKey(RaidMobs.CazicThule)) Refill();
        if (data.Types.ContainsKey(CreatureTalk.SirranOfTheBees)) { Talk(); Journey(); }

        void Talk()
        {
            Slay(71076);
            Slay(CreatureTalk.SirranOfTheBees);
            Check(Bring(CreatureTalk.SirranOfTheBees, new()), "Bazzt Zzzt's death brings the Sirran who knows the riddle");
            SpawnedNpc sirran = Up(CreatureTalk.SirranOfTheBees)!;
            foreach (string wrong in new[] { "Hail, Sirran the Lunatic", "I am one with the wall", "Citanul eht Narris, liah" })
            {
                Speak(sirran, wrong);
                string answer = content.DialogText;
                Check(Up(71076) == null && answer.StartsWith("Lortap") == wrong.StartsWith("Citanul"), $"\"{wrong}\" brings no Sister ({(answer == "" ? "no answer" : answer)})");
                content.EndDialog();
            }
            foreach (string right in new[] { "llaw eht htiw eno ma i", "llaw eht htiw eno I ma" })
            {
                Speak(sirran, right);
                Check(Up(71076) != null && content.DialogText.StartsWith("Kcul doog"), $"\"{right}\" brings the Sister of the Spire");
                content.EndDialog();
                Settle();
                Slay(71076);
            }

            const int gorgalosk = 71021;
            Bring(gorgalosk, new());
            SpawnedNpc npc = Up(gorgalosk)!;
            CombatMob mob = Fighter(npc)!;
            Speak(npc, "Hail, Gorgalosk");
            Check(content.DialogText.StartsWith($"Greetings, {game.Character.Name}.") && !mob.Aggroed, "Gorgalosk greets the player by name");
            for (int i = 0; i < 3; i++) content.ChooseDialogOption(0);
            Check(mob.Aggroed && !content.InDialog, "clicking through his talk ends in a fight");
            Speak(npc, "strange things");
            Check(!content.InDialog, "in a fight he does not listen");
            mob.Aggroed = false;
            Speak(npc, "What strange things?");
            Check(mob.Aggroed && !content.InDialog, "typing the words does the same");
        }

        // From the first island to the last with nothing but what the creatures drop.
        void Journey()
        {
            var bag = game.Character.Inventory;
            bool Has(int item) => bag.AllIds().Contains(DroppedItems.IdOf(item));
            RunedPlatforms? platforms = game.Platforms;
            Check(platforms?.All.Count == SkyPlatforms.All.Length, $"{platforms?.All.Count ?? 0} runed platforms stand in the plane");
            if (platforms == null) return;
            foreach (var p in platforms.All) if (!p.OnGround || !p.LandsOnGround) Check(false, $"platform to {p.Def.To}: on ground {p.OnGround}, lands on ground {p.LandsOnGround}");
            foreach (int key in SkyPlatforms.Keys) while (bag.Take(DroppedItems.IdOf(key))) { }

            var drops = LootTables.Creatures.Where(c => c.Key / 1000 == 71 && data.Types.ContainsKey(c.Key))
                .SelectMany(c => LootTables.Tables.TryGetValue(c.Value.Table, out var table) ? table.Groups.SelectMany(g => g.Entries).Where(e => e.Chance >= 100).Select(e => e.Item) : []).ToHashSet();
            Check(SkyPlatforms.Tokens.All(drops.Contains), "a creature of the plane always drops each thing that Sirran takes");

            (int Sirran, int Token, int Key)[] legs =
            [
                (CreatureTalk.SirranOfTheFairies, 20920, SkyPlatforms.KeyOfSwords), (CreatureTalk.SirranOfTheFairies, 20921, SkyPlatforms.KeyOfTheMisplaced),
                (CreatureTalk.SirranOfTheAzaracks, 20922, SkyPlatforms.KeyOfMisfortune), (CreatureTalk.SirranOfTheGorgalosk, 20923, SkyPlatforms.KeyOfBeasts),
                (CreatureTalk.SirranOfTheKeeper, 20924, SkyPlatforms.AvianKey), (CreatureTalk.SirranOfTheSpirocs, 20925, SkyPlatforms.KeyOfTheSwarm),
                (CreatureTalk.SirranOfTheBees, 20926, SkyPlatforms.KeyOfScale), (CreatureTalk.SirranOfTheSister, 20927, SkyPlatforms.VeeshansKey),
            ];
            foreach (var (type, token, key) in legs)
            {
                string gift = ItemDatabase.Get(DroppedItems.IdOf(token))!.Name, prize = ItemDatabase.Get(DroppedItems.IdOf(key))!.Name;
                content._eventLocks.Clear();
                if (!Bring(type, new())) { Check(false, $"the Sirran who takes {gift} never came"); continue; }
                SpawnedNpc sirran = Up(type)!;
                Speak(sirran, "Hail, Sirran the Lunatic");
                bool empty = content.InDialog && !content.DialogOptions.Any(o => o.Action == DialogAction.Trade);
                bag.Grant(DroppedItems.IdOf(token));
                Speak(sirran, "Hail, Sirran the Lunatic");
                int offer = content.DialogOptions.ToList().FindIndex(o => o.Action == DialogAction.Trade && o.Text.Contains(gift));
                bool dealt = offer >= 0 && content.ChooseDialogOption(offer);
                Check(empty && dealt && Has(key) && !Has(token) && content.DialogText.Length > 0, $"Sirran trades {gift} for {prize}, and offers nothing without it");
                content.EndDialog();
                foreach (var platform in platforms.All.Where(p => p.Def.Key == key)) Ride(platform);
            }
            foreach (var platform in platforms.All.Where(p => p.Def.Key == 0)) Ride(platform);

            // The item under the pointer, clicked onto him, is the other way to trade.
            Bring(CreatureTalk.SirranOfTheKeeper, new());
            SpawnedNpc keeper = Up(CreatureTalk.SirranOfTheKeeper)!;
            string whistle = DroppedItems.IdOf(20924);
            game.Sheet.PutBack();
            Speak(keeper, "Hail, Sirran the Lunatic");
            content.EndDialog();
            while (bag.Take(whistle)) { }
            bag.Grant(whistle);
            Check(!game.HandOver(keeper), "with nothing under the pointer a click on Sirran is a plain click");
            game.Sheet.Open();
            var slots = bag.Root.Slots;
            game.Sheet.CellForTest(Array.FindIndex(slots, x => x?.Id == whistle)).EmitSignal(BaseButton.SignalName.Pressed);
            void Give() => game.Giving.GiveForTest.EmitSignal(BaseButton.SignalName.Pressed);
            Check(game.HandOver(keeper) && game.Giving.Visible, "the whistle clicked onto Sirran lies in the window for giving");
            Give();
            Check(Has(20924) && !game.Giving.Visible, "he keeps his hands off the whistle while the player has the Avian Key");
            bag.Take(DroppedItems.IdOf(SkyPlatforms.AvianKey));
            game.Sheet.Open();
            game.Sheet.CellForTest(Array.FindIndex(slots, x => x?.Id == whistle)).EmitSignal(BaseButton.SignalName.Pressed);
            game.HandOver(keeper);
            Give();
            Check(!Has(20924) && Has(SkyPlatforms.AvianKey) && !game.Sheet.IsCarrying, "given to Sirran, the whistle becomes the Avian Key");
            content.EndDialog();
            game.DropSkyKeys();
            Check(Has(SkyPlatforms.AvianKey), "the keys stay while the player is in the plane");

            SpawnedNpc master = Up(71056)!;
            Check(new[] { SkyPlatforms.KeyOfSwords, SkyPlatforms.KeyOfTheMisplaced, SkyPlatforms.EfreetisKey }.All(k => MerchantStock.For(world.ZoneCode, master.Def).Any(o => o.Item.Id == DroppedItems.IdOf(k))),
                "the Key Master sells the three keys of the first island");
            Ride(platforms.All.First(p => p.Def.Key == SkyPlatforms.EfreetisKey));

            void Ride(RunedPlatforms.Placed platform)
            {
                string key = platform.Def.Key == 0 ? "" : DroppedItems.IdOf(platform.Def.Key);
                bool had = key == "" || bag.Take(key);
                world.Player!.TeleportTo(platform.At);
                bool locked = key == "" || !game.UsePlatform(platform);
                if (key != "") bag.Grant(key);
                world.Player.TeleportTo(platform.At + new Vector3(12f, 0f, 0f));
                bool far = !game.UsePlatform(platform);
                world.Player.TeleportTo(platform.At + new Vector3(1.5f, 0f, 0f));
                SpawnedNpc hunter = content.Populated.First(n => n.IsAlive && Fighter(n) != null);
                Fighter(hunter)!.Aggroed = true;
                Vector3 eye = platform.At + new Vector3(3f, 4f, 0f);
                bool seen = platforms!.Hit(eye, (platform.At - eye).Normalized(), 100f) == platform;
                bool went = game.UsePlatform(platform) && world.Player.GlobalPosition.DistanceTo(platform.Landing) < .1f;
                Check(locked && far && seen && went && !Fighter(hunter)!.Aggroed && (key == "" || Has(platform.Def.Key)),
                    $"{platform.Def.From} to {platform.Def.To}" + (key == "" ? ", no key needed" : $" with {ItemDatabase.Get(key)!.Name}, which stays with the player") +
                    (had ? "" : " (bought)"));
            }
        }

        void Refill()
        {
            Slay(RaidMobs.CazicThule);
            var minions = content.Populated.Where(n => n.IsAlive && n.Def.Point!.Condition != 0).Take(20).ToList();
            foreach (SpawnedNpc minion in minions) if (Fighter(minion) is { } mob) game.Combat.DismissMob(mob);
            Check(minions.Count == 20 && minions.All(m => !m.IsAlive), "twenty of his creatures are dead");
            content.Populated.First(n => n.Def.Point!.Group.Entries.Any(e => e.Type == RaidMobs.CazicThule)).RespawnTimer = .1f;
            Settle();
            Settle();
            Check(Up(RaidMobs.CazicThule) != null && minions.All(m => m.IsAlive), $"Cazic Thule's return refills the plane ({minions.Count(m => m.IsAlive)} of {minions.Count} back)");
            CombatMob thule = Fighter(Up(RaidMobs.CazicThule)!)!;
            thule.Aggroed = true;
            game.Combat.Tick(.1f);
            int awake = game.Combat.Mobs.Count(m => m.IsAlive && m.Aggroed), all = game.Combat.Mobs.Count(m => m.IsAlive && m.Profile.TypeId > 0);
            Check(awake >= all, $"attacking him calls the whole plane ({awake} of {all})");
        }
    }
}

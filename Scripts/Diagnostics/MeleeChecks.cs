using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Avoiding blows, strikes, bows, critical hits and disciplines, without a world. CAMP_CHECK_MELEE_ONLY=1 with --self-test.</summary>
internal static class MeleeChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"MELEE {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    /// <summary>A shot in a real world: CAMP_CHECK_FEEL_ONLY=shots with --zone. With a display it takes a picture of the arrow.</summary>
    internal static async Task<bool> Shots(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        _failures = 0;
        var player = world.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.Character.SetLevel(30);
        var (spot, way, ground) = ShadowmanChecks.Clearing(game, world);
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);
        player.TeleportTo(spot);
        player.FaceDirection(way);
        var goal = spot + way * 14f;
        var npc = CombatFeelChecks.Spawn(game, ground(goal) ?? goal, "hum", aggro: 0);
        var mob = game.Combat.Mobs.Single(m => m.DefId == npc.Id);
        mob.AttacksOnSight = false;
        game.Character.Equip(ItemDatabase.All.First(i => i is { WeaponSkill: "Archery", WeaponDamage: > 0, Range: > 0 } && i.AllowsClass("RANGER")).Id, EquipSlot.Range);
        game.Character.Equip(ItemDatabase.All.First(i => i.IsArrow && i.StackLimit > 1 && i.Fits(EquipSlot.Ammo) && i.AllowsClass("RANGER")).Id, EquipSlot.Ammo, 5);
        await Frames(5);
        game.Combat.SetTarget(mob);
        var missiles = game.GetNode<Missiles>("Missiles");
        string? said = null;
        game.Combat.Message += text => said = text;
        Check(game.Combat.TryUseAbility(CombatEngine.RangedAttackId), $"a shot at {mob.DistanceTo(player.GlobalPosition.X, player.GlobalPosition.Y, player.GlobalPosition.Z):0} meters ({said})");
        Check(missiles.Count == 1, "an arrow is in the air");
        if (capture != null) await capture("arrow", 0);
        for (int i = 0; i < 600 && missiles.Count > 0; i++) await Frames(1);
        Check(missiles.Count == 0 && missiles.GetChildCount() == 0, "and gone when it arrives");
        await Frames(20);
        Check(mob.Aggroed, "the creature minds");
        return _failures == 0;

        async Task Frames(int count) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
    }

    /// <summary>
    /// The first swing at creatures that walk about, followed just out of ordinary reach: CAMP_CHECK_FEEL_ONLY=swing with --zone,
    /// and CAMP_CHECK_ONLINE_ONLY=swing at the creatures of a server.
    /// </summary>
    internal static async Task<bool> FirstSwings(GameplaySession game, WorldSession world)
    {
        _failures = 0;
        var player = world.Player!;
        player.InputEnabled = false;
        game.Character.DebugUnkillable = true;
        game.Character.SetLevel(20);
        Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        void Stand(SpawnedNpc npc, Vector3 side, float away)
        {
            player.TeleportTo(At(npc) + side * away);
            player.FaceDirection(-side);
        }

        bool Peaceful(SpawnedNpc n) => n.IsAlive && n.Def is { Kind: NpcKind.Mob, IsAttackable: true } && game.MobOf(n) is { AttacksOnSight: false, Aggroed: false };
        var all = game.Content.Npcs.Where(Peaceful).ToList();
        var before = all.ToDictionary(n => n, At);
        for (ulong end = Time.GetTicksMsec() + 1500; Time.GetTicksMsec() < end;) await Frame();
        var still = all.FirstOrDefault(n => Peaceful(n) && At(n) == before[n]);
        var walkers = all.Where(n => Peaceful(n) && At(n).DistanceTo(before[n]) > 1f).OrderBy(n => n.Def.Level).Take(4).ToList();
        Check(walkers.Count > 0 && still != null, $"{walkers.Count} creatures on the move{(walkers.Any(n => n.IsRemote) ? ", from the server" : "")}");
        if (_failures > 0) return false;

        var swung = new HashSet<CombatMob>();
        game.Combat.PlayerSwung += mob => swung.Add(mob);
        async Task<double> Follow(SpawnedNpc npc, float beyond, double seconds)
        {
            var mob = game.MobOf(npc)!;
            var side = Vector3.Right;
            float away = CombatEngine.MeleeRange(mob) + beyond;
            game.Combat.StopAutoAttack();
            game.SelectTarget(npc);
            // Long enough for any weapon to get ready.
            for (ulong end = Time.GetTicksMsec() + 4000; Time.GetTicksMsec() < end;) { Stand(npc, side, away); await Frame(); }
            game.ToggleAutoAttack();
            ulong start = Time.GetTicksMsec();
            while (!swung.Contains(mob) && Time.GetTicksMsec() < start + seconds * 1000) { Stand(npc, side, away); await Frame(); }
            return swung.Contains(mob) ? (Time.GetTicksMsec() - start) / 1000.0 : -1;
        }

        // Someone who stands may set off meanwhile, but not all the time.
        var was = At(still!);
        double none = await Follow(still!, 1.2f, 1);
        Check(none < 0 || At(still!) != was, "a creature that stands is out of reach 1.2 m too far away");
        int quick = 0;
        foreach (var npc in walkers.Where(Peaceful))
        {
            var from = At(npc);
            double took = await Follow(npc, 1.2f, 3);
            GD.Print($"MELEE      {npc.Name} walked {At(npc).DistanceTo(from):0.0} m, first swing after {took:0.00} s");
            if (took is >= 0 and < .25) quick++;
            if (took < 0) continue;
            // It is hurt, on a server as well.
            var mob = game.MobOf(npc)!;
            for (ulong end = Time.GetTicksMsec() + 30000; mob.PlayerDamage == 0 && npc.IsAlive && Time.GetTicksMsec() < end;) { Stand(npc, Vector3.Right, 2f); await Frame(); }
            Check(mob.PlayerDamage > 0 || !npc.IsAlive, "and blows hurt it");
            break;
        }
        Check(quick > 0, "the first swing at a walking creature begins within a quarter of a second");
        game.Combat.StopAutoAttack();
        return _failures == 0;
    }

    private sealed class Ring
    {
        public required CharacterState Player;
        public required CombatEngine Engine;
        public required CombatMob Mob;
        public readonly Dictionary<string, int> Texts = new();
        public readonly List<string> Said = new();
        public readonly List<int> Dealt = new();
        public int Taken;
        public int Of(string kind) => Texts.GetValueOrDefault(kind);
        public void Clear() { Texts.Clear(); Said.Clear(); Dealt.Clear(); Taken = 0; }
        public void Run(float seconds) { for (float t = 0; t < seconds; t += .1f) { Refill(); Engine.Tick(.1f); } }
        public void Refill() { Player.Heal(999999); Mob.Hp = Mob.MaxHp; }
        /// <summary>Uses an ability as soon as it is ready, over and over.</summary>
        public bool Use(string id, int times = 1)
        {
            for (int n = 0; n < times; n++)
            {
                for (int i = 0; i < 60000 && Engine.GetCooldownRemaining(id) > 0f; i++) Engine.Tick(1f);
                Refill();
                if (!Engine.TryUseAbility(id)) return false;
                Run(1f);
            }
            return true;
        }
    }

    private static Ring Fight(RaceId race, ClassId cls, int level, int mobLevel, float distance = 2f, bool passive = true, bool behind = false, int body = 1, string weapon = "", string off = "", bool rival = false)
    {
        var draft = new CharacterDraft { Name = "Checker", Race = race, Class = cls, Gender = GenderId.Male, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var player = new CharacterState(draft);
        player.SetLevel(level);
        SkillDatabase.SetAllSkillsToCap(player);
        ProgressionHelper.LearnAutoAbilities(player);
        if (weapon != "" && !player.Equip(weapon, EquipSlot.MainHand)) throw new InvalidOperationException("cannot wear " + weapon);
        if (off != "" && !player.Equip(off, EquipSlot.OffHand)) throw new InvalidOperationException("cannot wear " + off);
        var engine = new CombatEngine(player, 4711);
        // The player looks along +Z at the mob. A mob with yaw pi looks back.
        var mob = new CombatMob
        {
            Id = 1, DefId = "m", Name = "Sparring Partner", Level = mobLevel, Hp = 1000000, MaxHp = 1000000, DamageMin = 10, DamageMax = 20,
            AttackDelaySeconds = passive ? 9999f : 1f, Aggroed = !passive, Z = distance, Yaw = behind ? 0f : MathF.PI, IsRival = rival,
        };
        mob.Profile = new MobProfile { BodyType = body, Class = ClassId.Wizard };
        engine.AddMob(mob);
        engine.SetTarget(mob);
        engine.SetPlayerFacing(0f);
        var ring = new Ring { Player = player, Engine = engine, Mob = mob };
        engine.CombatText += (m, kind, value) =>
        {
            ring.Texts[m == null ? "me " + kind : kind] = ring.Of(m == null ? "me " + kind : kind) + 1;
            if (m != null && kind == "Damage") ring.Dealt.Add(-value);
            if (m == null && kind == "Damage") ring.Taken -= value;
        };
        engine.Message += ring.Said.Add;
        return ring;
    }

    private static string Find(Func<ItemDef, bool> wanted, string what)
        => ItemDatabase.All.Where(i => i.LevelRequirement <= 1 && i.RecommendedLevel <= 1 && i.Races == null && i.Deities == 0 && i.Proc == null && i.Element.Amount == 0 && wanted(i)).OrderBy(i => i.WeaponDamage).FirstOrDefault()?.Id
            ?? throw new InvalidOperationException("no " + what);

    private static string Sword(ClassId c) => Find(i => i is { IsWeapon: true, WeaponSkill: "1H Slash", Slot: EquipSlot.MainHand } && i.AllowsClass(c.ToString()) && i.WeaponDamage >= 5 && i.Stats.Count == 0, "sword");
    private static string Dagger(ClassId c) => Find(i => i is { IsWeapon: true, WeaponSkill: "1H Piercing", Slot: EquipSlot.MainHand } && i.AllowsClass(c.ToString()) && i.WeaponDamage >= 8, "dagger");
    private static string Shield(ClassId c) => Find(i => i.Kind == ItemKind.Shield && i.Fits(EquipSlot.OffHand) && i.AllowsClass(c.ToString()) && i.Ac >= 5, "shield");

    /// <summary>How often creatures hit, against what players of 2003 and 2004 measured. The chances leave out dodge, parry and riposte.</summary>
    private static void HitChances()
    {
        static float Chance(int creature, int defense, int agility, int level, int learned, bool planes = false)
            => CombatEngine.HitChance(CombatEngine.Aim(new CombatMob { Level = creature, OfLatePlanes = planes }), CombatEngine.Evasion(defense, agility, level) * (100 + learned) / 100);
        foreach (var (who, creature, defense, agility, learned, hits) in new[]
        {
            ("enchanter, Combat Agility 2", 60, 145, 114, 5, .748f), ("enchanter, Combat Agility 3", 60, 145, 114, 10, .717f),
            ("druid, Combat Agility 3", 60, 200, 170, 10, .632f), ("druid with Lightning Reflexes 5", 60, 203, 193, 25, .557f),
        })
        {
            float chance = Chance(creature, defense, agility, 65, learned);
            Check(MathF.Abs(chance - hits) < .03f, $"{who}: {chance:P1} against {hits:P1} measured");
        }
        Check(Chance(65, 252, 200, 65, 0, true) > Chance(65, 252, 200, 65, 0), "creatures of the Planes of Power aim better");
        foreach (var (level, foe, least, most) in new[] { (60, 45, .48f, .58f), (50, 50, .48f, .58f), (50, 30, .33f, .43f), (50, 10, .1f, .2f), (1, 1, .4f, .6f) })
        {
            var r = Fight(RaceId.Human, ClassId.Warrior, level, foe, passive: false, behind: false);
            r.Run(600f);
            float hits = r.Of("me Damage") / (float)Math.Max(1, r.Of("me Damage") + r.Of("me Miss"));
            Check(hits > least && hits < most, $"a level {foe} creature finds a level {level} warrior {hits:P0} of the time");
        }
    }

    /// <summary>Health and mana against numbers worked out from EverQuest's tables. docs/reference/balance.md.</summary>
    private static void Pools()
    {
        foreach (var (cls, level, stamina, health) in new[] { (ClassId.Warrior, 1, 75, 32), (ClassId.Warrior, 50, 200, 2255), (ClassId.Paladin, 60, 100, 2085), (ClassId.Ranger, 50, 100, 1338), (ClassId.Cleric, 60, 255, 1670), (ClassId.Wizard, 50, 100, 805), (ClassId.Warrior, 65, 305, 3775) })
            Check(LifePools.Health(cls, level, stamina) == health, $"a level {level} {cls} with {stamina} stamina has {LifePools.Health(cls, level, stamina)} health");
        Check(LifePools.Mana(50, 200, false) == 1882 && LifePools.Mana(60, 255, false) == 2568 && LifePools.Mana(8, 200, true) == 0 && LifePools.Mana(9, 100, true) == 169,
            $"mana: {LifePools.Mana(50, 200, false)} at 50, {LifePools.Mana(60, 255, false)} at 60, {LifePools.Mana(9, 100, true)} for a hybrid of 9");
    }

    internal static bool RunRules()
    {
        _failures = 0;
        HitChances();
        Pools();
        int open = Expansions.Open;
        try
        {
            Expansions.Set(Expansions.PlanesOfPower);
            Learning();
            Swings();
            Avoiding();
            Strikes();
            BesideSpells();
            LateBlows();
            Backstabs();
            Great();
            Shooting();
            Criticals();
            Styles();
            Mastered();
        }
        finally { Expansions.Set(open); }
        GD.Print(_failures == 0 ? "MELEE all passed" : $"MELEE {_failures} failed");
        return _failures == 0;
    }

    /// <summary>When auto attack swings: at once when the weapon is ready, and forgiving while the target or the player moves.</summary>
    private static void Swings()
    {
        const float Step = 1f / 60f;
        static Ring Ready(float distance, bool moving = false, bool rival = false, string off = "")
        {
            var r = Fight(RaceId.Human, ClassId.Warrior, 20, 20, distance, off: off, weapon: off, rival: rival);
            Go(r, .1f, moving ? 3f : 0f);
            r.Engine.StartAutoAttack();
            return r;
        }
        // Seconds until the first swing begins, or -1. The creature may walk sideways, at the same distance to within a few centimeters.
        static float Go(Ring r, float seconds, float speed = 0f)
        {
            bool swung = false;
            void Note(CombatMob _) => swung = true;
            r.Engine.PlayerSwung += Note;
            float at = -1f;
            for (float t = Step; t <= seconds && at < 0f; t += Step)
            {
                r.Refill();
                r.Mob.X += speed * Step * (r.Mob.X > .2f ? -1f : 1f);
                r.Engine.Tick(Step);
                if (swung) at = t;
            }
            r.Engine.PlayerSwung -= Note;
            return at;
        }
        static bool Soon(float at) => at is > 0f and < .05f;

        var ring = Ready(2f);
        float reach = CombatEngine.MeleeRange(ring.Mob);
        Check(Soon(Go(ring, 1f)), "the first swing begins at once");
        float delay = Go(ring, 10f);
        Check(delay > 1f, $"the second waits for the weapon ({delay:0.0} s)");
        ring.Engine.StopAutoAttack();
        ring.Engine.StartAutoAttack();
        float again = Go(ring, 10f);
        Check(MathF.Abs(again - delay) < .1f, $"switching attack off and on gains nothing ({again:0.0} s)");
        ring.Engine.StopAutoAttack();
        Go(ring, delay + .1f);
        ring.Engine.StartAutoAttack();
        Check(Soon(Go(ring, 1f)), "the weapon gets ready between fights");
        ring.Mob.Z = 20f;
        Check(Go(ring, delay + 1f) < 0f, "nobody swings at something far away");
        ring.Mob.Z = 2f;
        Check(Soon(Go(ring, 1f)), "the weapon gets ready while closing in");

        Check(Go(Ready(reach + .3f), 1f) < 0f, "a creature that stands still is out of reach where it always was");
        Check(Soon(Go(Ready(reach + 1.2f, moving: true), 1f, 3f)), "one on the move is reached from farther away");
        Check(Go(Ready(reach + 1.8f, moving: true), 1f, 3f) < 0f, "but not from any distance");
        Check(Go(Ready(reach + .3f, moving: true, rival: true), 1f, 3f) < 0f, "other players are not");

        foreach (var (degrees, swings) in new[] { (80f, true), (95f, false) })
        {
            ring = Ready(2f);
            ring.Engine.SetPlayerFacing(degrees * MathF.PI / 180f);
            Check(Soon(Go(ring, 1f)) == swings, $"{degrees} degrees to the side {(swings ? "is" : "is not")} in front");
        }
        ring = Ready(2f, rival: true);
        ring.Engine.SetPlayerFacing(80f * MathF.PI / 180f);
        Check(Go(ring, 1f) < 0f, "80 degrees is too far to the side for a player");

        // The weapon is ready the given time after range or facing is lost.
        foreach (bool turn in new[] { false, true })
            foreach (var (late, rival, swings) in new[] { (.25f, false, true), (.9f, false, false), (.25f, true, false) })
            {
                ring = Ready(2f, rival: rival);
                Go(ring, 1f);
                Go(ring, delay - late);
                if (turn) ring.Engine.SetPlayerFacing(MathF.PI);
                else ring.Mob.Z = reach + 2f;
                float at = Go(ring, 1.5f);
                Check(at > 0f == swings, $"a swing {late:0.00} s after losing {(turn ? "the facing" : "the range")}{(rival ? " of a player" : "")}: {(swings ? "yes" : "no")} ({at:0.00})");
            }

        ring = Ready(2f, off: Sword(ClassId.Warrior));
        ring.Player.SetLevel(60);
        SkillDatabase.SetAllSkillsToCap(ring.Player);
        List<float> times = [];
        float now = 0f;
        ring.Engine.PlayerSwung += _ => times.Add(now);
        for (; now < 60f; now += Step) { ring.Refill(); ring.Engine.Tick(Step); }
        Check(times[0] < .05f && times.Zip(times.Skip(1)).All(p => p.Second - p.First > .1f), $"two weapons take turns ({times.Count} swings in a minute)");
    }

    private static void Learning()
    {
        bool Knows(Ring r, string id) => r.Player.HasLearned(id);
        var monk = Fight(RaceId.Human, ClassId.Monk, 60, 50);
        Check(new[] { "monk_kick", "monk_mend", "monk_round_kick", "monk_tiger_claw", "monk_eagle_strike", "monk_dragon_punch", "monk_flying_kick", "monk_intimidation", "disc_monk_voiddance", "disc_monk_ashenhand", CombatEngine.RangedAttackId }
            .All(id => Knows(monk, id)), "a level 60 monk knows every strike and discipline");
        Check(!Knows(Fight(RaceId.Human, ClassId.Monk, 24, 20), "monk_dragon_punch") && !Knows(Fight(RaceId.Human, ClassId.Rogue, 9, 9), "rogue_backstab"), "nothing comes before its level");
        Check(Knows(Fight(RaceId.Ogre, ClassId.Shaman, 1, 1), "all_slam") && !Knows(Fight(RaceId.Human, ClassId.Monk, 1, 1), "all_slam") && !Knows(Fight(RaceId.Ogre, ClassId.Warrior, 10, 10), "all_slam"), "big races without Bash have Slam");
        foreach (string cls in new[] { "WARRIOR", "MONK", "ROGUE" }) Check(AbilityDatabase.GetVendorSpells(cls, 20, 65).Count == 0, $"no scrolls teach a {cls.ToLowerInvariant()} what the body learns");
        Expansions.Set(Expansions.Classic);
        Check(!Knows(Fight(RaceId.Human, ClassId.Monk, 50, 50), "disc_monk_resistant"), "no disciplines before Kunark");
        Expansions.Set(Expansions.PlanesOfPower);
        foreach (var a in AbilityDatabase.All.Where(a => a.HasFlag(CombatEngine.StrikeFlag) && a.Name != "Slam"))
            for (int level = a.Level; level <= 65; level++)
                if (SkillDatabase.GetCap(a.ClassName, level, a.SkillId) <= 0) { Check(false, $"{a.Id} has no {a.SkillId} skill at level {level}"); break; }
        foreach (var a in AbilityDatabase.All.Where(a => a.HasFlag(CombatEngine.StrikeFlag) && a.Name != "Slam" && a.Level > 1))
            Check(SkillDatabase.GetCap(a.ClassName, a.Level - 1, a.SkillId) == 0, $"{a.Id} comes at the first level with its skill");
    }

    private static void Avoiding()
    {
        var warrior = Fight(RaceId.Human, ClassId.Warrior, 50, 50, passive: false, weapon: Sword(ClassId.Warrior));
        warrior.Run(2000f);
        float all = warrior.Of("me Parry") + warrior.Of("me Riposte") + warrior.Of("me Dodge") + warrior.Of("me Miss") + warrior.Of("me Damage");
        bool Near(string kind, int percent) => MathF.Abs(warrior.Of("me " + kind) / all * 100f - percent) < 2f;
        int parry = (warrior.Player.GetSkill("Parry") + 100) / 50, riposte = (warrior.Player.GetSkill("Riposte") + 100) / 55, dodge = (warrior.Player.GetSkill("Dodge") + 100) / 45;
        Check(Near("Parry", parry) && Near("Riposte", riposte) && Near("Dodge", dodge) && warrior.Of("me Block") == 0,
            $"a warrior parries {warrior.Of("me Parry")}, ripostes {warrior.Of("me Riposte")}, dodges {warrior.Of("me Dodge")} of {all} blows (about {parry}, {riposte} and {dodge}%)");
        Check(warrior.Dealt.Count > 0, "a riposte strikes back without auto-attack");
        var monk = Fight(RaceId.Human, ClassId.Monk, 50, 50, passive: false);
        monk.Run(1000f);
        Check(monk.Of("me Block") > 50 && monk.Of("me Parry") == 0, "monks block and do not parry");
        monk.Engine.SetPlayerFacing(MathF.PI);
        monk.Clear();
        monk.Run(300f);
        Check(monk.Of("me Block") + monk.Of("me Riposte") + monk.Of("me Dodge") == 0 && monk.Of("me Damage") > 0, "nobody turns aside a blow from behind");
        var learner = Fight(RaceId.Human, ClassId.Warrior, 20, 20, passive: false);
        learner.Player.SetSkill("Dodge", 1);
        learner.Run(200f);
        Check(learner.Player.GetSkill("Dodge") > 5, "being attacked teaches to dodge");
        var wizard = Fight(RaceId.Human, ClassId.Wizard, 10, 10, passive: false);
        wizard.Run(300f);
        Check(wizard.Of("me Dodge") == 0, "a level 10 wizard cannot dodge yet");
    }

    private static double Mean(Ring r) => r.Dealt.DefaultIfEmpty().Average();

    private static void Strikes()
    {
        double Kick(int level, int skill)
        {
            var r = Fight(RaceId.Human, ClassId.Warrior, level, level);
            r.Player.SetSkill("Kick", skill);
            r.Use("warrior_kick", 150);
            return Mean(r);
        }
        double low = Kick(5, 5), mid = Kick(50, 100), high = Kick(50, 200);
        Check(low < mid && mid < high, $"Kick grows with the skill: {low:0.0}, {mid:0.0}, {high:0.0}");
        var monk = Fight(RaceId.Human, ClassId.Monk, 50, 50);
        var means = new List<double>();
        foreach (string id in new[] { "monk_kick", "monk_round_kick", "monk_eagle_strike", "monk_dragon_punch", "monk_flying_kick" }) { monk.Clear(); monk.Use(id, 120); means.Add(Mean(monk)); }
        Check(means.Zip(means.Skip(1)).All(p => p.First < p.Second), "each monk strike beats the one before: " + string.Join(", ", means.Select(m => $"{m:0.0}")));
        Check(monk.Dealt.Min() >= 40, $"no Flying Kick lands below four fifths of the level ({monk.Dealt.Min()})");
        monk.Refill();
        while (monk.Engine.GetCooldownRemaining("monk_kick") > 0f) monk.Engine.Tick(.1f);
        Check(monk.Engine.TryUseAbility("monk_flying_kick") && monk.Engine.GetCooldownRemaining("monk_kick") > 7f && !monk.Engine.TryUseAbility("monk_kick"), "all strikes share one timer");

        var paladin = Fight(RaceId.Human, ClassId.Paladin, 30, 30, weapon: Sword(ClassId.Paladin));
        Check(!paladin.Engine.TryUseAbility("paladin_bash") && paladin.Said.Any(s => s.Contains("shield")), "bashing takes a shield");
        paladin = Fight(RaceId.Human, ClassId.Paladin, 30, 30, weapon: Sword(ClassId.Paladin), off: Shield(ClassId.Paladin));
        Check(paladin.Use("paladin_bash", 60) && paladin.Said.Count(s => s.EndsWith("is stunned!")) is > 8 and < 45, $"bashes stun now and then ({paladin.Said.Count(s => s.EndsWith("is stunned!"))} of 60)");
        var high60 = Fight(RaceId.Human, ClassId.Warrior, 60, 56, off: Shield(ClassId.Warrior));
        high60.Use("warrior_bash", 40);
        Check(!high60.Said.Any(s => s.EndsWith("is stunned!")), "creatures above level 55 are not stunned");
        var ogre = Fight(RaceId.Ogre, ClassId.Shaman, 20, 20);
        Check(ogre.Use("all_slam", 40) && ogre.Dealt.All(d => d == 1), "Slam does one point of damage and needs no shield");
        var fearsome = Fight(RaceId.Human, ClassId.Monk, 50, 30);
        fearsome.Use("monk_intimidation");
        fearsome.Run(6f);
        bool afraid = false;
        for (int i = 0; i < 60 && !afraid; i++) { fearsome.Use("monk_intimidation"); for (int t = 0; t < 70 && !afraid; t++) { fearsome.Engine.Tick(.1f); afraid = fearsome.Mob.Effects.Any(e => e.IsFear); } }
        Check(afraid, "Intimidation frightens in the end");
    }

    private static CombatMob Second(Ring r)
    {
        var other = new CombatMob { Id = 2, DefId = "n", Name = "Bystander", Level = 1, Hp = 1000000, MaxHp = 1000000, AttackDelaySeconds = 9999f, Z = 1f, Yaw = MathF.PI, Profile = new MobProfile { Class = ClassId.Wizard } };
        r.Engine.AddMob(other);
        return other;
    }

    /// <summary>A strike in the middle of a cast hits its own target, and the spell keeps the one it was begun on.</summary>
    private static void BesideSpells()
    {
        var knight = Fight(RaceId.Human, ClassId.Paladin, 50, 1, off: Shield(ClassId.Paladin));
        knight.Player.SetAllAbilities(true);
        CombatMob first = knight.Mob, second = Second(knight);
        AbilityDef Longest(Func<AbilityDef, bool> fits) => AbilityDatabase.All.Where(a => a is { ClassName: "PALADIN", Level: <= 50, Kind: AbilityKind.Spell } && fits(a)).MaxBy(a => a.CastTimeSeconds)!;
        AbilityDef stun = Longest(a => a.TargetType == AbilityTarget.SingleEnemy && a.HasFlag("stun") || a.Spell?.Has(21) == true && a.TargetType == AbilityTarget.SingleEnemy);
        AbilityDef mending = Longest(a => a.TargetType == AbilityTarget.SingleAlly && a.Spell?.Effects.Any(e => e.Kind == 0 && e.Base > 0) == true);
        bool Begin(Func<bool> cast)
        {
            for (int i = 0; i < 30; i++)
            {
                knight.Player.RestoreMana(99999);
                knight.Refill();
                if (cast() && knight.Engine.ActiveCast != null) return true;
                for (int t = 0; t < 40; t++) knight.Engine.Tick(1f);
            }
            return false;
        }
        bool began = Begin(() => knight.Engine.TryUseAbility(stun.Id, first));
        knight.Engine.SetTarget(second);
        bool bashed = knight.Engine.TryUseAbility("paladin_bash");
        Check(began && bashed && second.Aggroed && !first.Aggroed && knight.Engine.ActiveCast != null, $"a bash while {stun.Name} is cast goes to the target of the bash ({string.Join(" ", knight.Said.TakeLast(3))})");
        knight.Engine.Tick(stun.CastTimeSeconds + .2f);
        Check(first.Aggroed, $"and {stun.Name} to the one it was begun on");

        var friend = new CombatEngine(MobClassChecks.Player(ClassId.Wizard, 50), knight.Engine);
        friend.SetPlayerPosition(1f, 0f, 0f);
        for (int i = 0; i < 40; i++) knight.Engine.Tick(1f);
        knight.Engine.AllyTarget = friend;
        began = Begin(() => knight.Engine.TryUseAbility(mending.Id));
        friend.Player.TakeDamage(friend.Player.Hp / 2);
        knight.Player.TakeDamage(knight.Player.Hp / 2);
        int theirs = friend.Player.Hp;
        bashed = knight.Engine.TryUseAbility("paladin_bash");
        knight.Engine.Tick(mending.CastTimeSeconds + .2f);
        Check(began && bashed && friend.Player.Hp > theirs, $"a bash while {mending.Name} is cast on a friend leaves it with the friend ({friend.Player.Hp - theirs} healed)");
    }

    /// <summary>A blow on its way is gone when the attack ends, for either hand.</summary>
    private static void LateBlows()
    {
        string sword = Sword(ClassId.Warrior);
        var fighter = Fight(RaceId.Human, ClassId.Warrior, 50, 50, weapon: sword, off: sword);
        CombatMob first = fighter.Mob, second = Second(fighter);
        int late = 0, swings = 0;
        bool watching = false;
        fighter.Engine.PlayerSwung += _ => swings++;
        fighter.Engine.PlayerStruck += (mob, _, _) => { if (watching && mob == first) late++; };
        for (int i = 0; i < 60; i++)
        {
            watching = false;
            fighter.Engine.SetTarget(first);
            fighter.Engine.StartAutoAttack();
            for (int before = swings, n = 0; swings == before && n < 200; n++) fighter.Engine.Tick(.1f);
            fighter.Engine.StopAutoAttack();
            first.Z = 500f;
            watching = true;
            fighter.Engine.SetTarget(second);
            fighter.Engine.StartAutoAttack();
            fighter.Engine.Tick(1f);
            fighter.Engine.StopAutoAttack();
            first.Z = 2f;
        }
        Check(swings > 60 && late == 0, $"no blow lands on a creature after the attack on it ended ({late} did)");
    }

    private static void Backstabs()
    {
        string dagger = Dagger(ClassId.Rogue);
        var front = Fight(RaceId.Human, ClassId.Rogue, 50, 50, weapon: dagger);
        front.Use("rogue_backstab", 100);
        var back = Fight(RaceId.Human, ClassId.Rogue, 50, 50, weapon: dagger, behind: true);
        back.Use("rogue_backstab", 100);
        Check(Mean(back) > Mean(front) * 3, $"a stab from behind does {Mean(back):0} and from the front {Mean(front):0}");
        Check(back.Dealt.Min() >= 50, "no backstab does less than the level");
        var young = Fight(RaceId.Human, ClassId.Rogue, 10, 10, weapon: dagger, behind: true);
        young.Use("rogue_backstab", 100);
        Check(Mean(young) < Mean(back) / 2, $"at level 10 it does {Mean(young):0}");
        var bare = Fight(RaceId.Human, ClassId.Rogue, 50, 50, behind: true);
        Check(!bare.Engine.TryUseAbility("rogue_backstab"), "no backstab without a piercing weapon");
        var old = Fight(RaceId.Human, ClassId.Rogue, 60, 46, weapon: dagger, behind: true);
        old.Use("rogue_backstab", 300);
        Check(old.Dealt.Contains(32000), "from level 60 a rogue sometimes assassinates");
        Check(back.Dealt.Max() < 32000, "and not before");
    }

    private static void Great()
    {
        var knight = Fight(RaceId.Human, ClassId.ShadowKnight, 50, 50);
        knight.Use("shadowknight_harm_touch");
        Check(knight.Dealt is [701], $"Harm Touch does 701 at level 50 with Velious ({string.Join(",", knight.Dealt)})");
        Check(knight.Engine.GetCooldownRemaining("shadowknight_harm_touch") > 4300f, "and takes 72 minutes to come back");
        Expansions.Set(Expansions.Kunark);
        Check(CombatEngine.HarmTouchDamage(50) == 501, "without Velious it does 501");
        Expansions.Set(Expansions.PlanesOfPower);
        var paladin = Fight(RaceId.Human, ClassId.Paladin, 20, 20);
        paladin.Player.TakeDamage(paladin.Player.MaxHp - 5);
        Check(paladin.Engine.TryUseAbility("paladin_lay_on_hands") && paladin.Player.Hp == Math.Min(paladin.Player.MaxHp, 5 + CombatEngine.LayOnHandsHealing(20)), "Lay on Hands heals 32 a level");
        var monk = Fight(RaceId.Human, ClassId.Monk, 50, 50);
        int healed = 0;
        for (int i = 0; i < 100; i++)
        {
            for (int t = 0; t < 400 && monk.Engine.GetCooldownRemaining("monk_mend") > 0f; t++) monk.Engine.Tick(1f);
            monk.Player.Heal(99999);
            monk.Player.TakeDamage(monk.Player.MaxHp / 2);
            int before = monk.Player.Hp;
            if (monk.Engine.TryUseAbility("monk_mend") && monk.Player.Hp - before == monk.Player.MaxHp / 4) healed++;
        }
        int mend = monk.Player.GetSkill("Mend");
        Check(mend > 0 && Math.Abs(healed - Math.Min(100, mend)) < 15, $"Mend worked {healed} times of 100 at skill {mend}");
    }

    private static void Shooting()
    {
        string bow = Find(i => i is { WeaponSkill: "Archery", WeaponDamage: > 0, Range: > 0 } && i.AllowsClass("RANGER"), "bow");
        string arrow = Find(i => i.IsArrow && i.StackLimit > 1 && i.Fits(EquipSlot.Ammo) && i.AllowsClass("RANGER"), "arrow");
        string knife = Find(i => i.WeaponSkill == "Throwing" && i.WeaponDamage > 0 && i.StackLimit > 1 && i.Fits(EquipSlot.Range) && i.AllowsClass("ROGUE"), "throwing knife");
        int bows = ItemDatabase.All.Count(i => i.WeaponSkill == "Archery"), arrows = ItemDatabase.All.Count(i => i.ItemType == "Arrow" && i.Fits(EquipSlot.Ammo));
        Check(ItemDatabase.All.Count(i => i.IsArrow) > arrows * .95, $"{ItemDatabase.All.Count(i => i.IsArrow)} of {arrows} arrows have damage, {ItemDatabase.All.Count(i => i.WeaponSkill == "Archery" && i.Range > 0)} of {bows} bows a range");
        foreach (var lame in ItemDatabase.All.Where(i => i.WeaponSkill is "Archery" or "Throwing" && i.Range == 0 || i.ItemType == "Arrow" && i.Fits(EquipSlot.Ammo) && !i.IsArrow)) GD.Print($"MELEE note {lame.Id} ({lame.EqNumber}) lacks damage or range");

        var ranger = Fight(RaceId.HalfElf, ClassId.Ranger, 50, 50, distance: 20f);
        const string shoot = CombatEngine.RangedAttackId;
        Check(!ranger.Engine.TryUseAbility(shoot) && ranger.Said[^1].Contains("bow"), "nothing to shoot with");
        ranger.Player.Equip(bow, EquipSlot.Range);
        Check(!ranger.Engine.TryUseAbility(shoot) && ranger.Said[^1].Contains("arrows"), "a bow needs arrows");
        ranger.Player.Equip(arrow, EquipSlot.Ammo, 5);
        ranger.Player.Inventory.Store(arrow, 7);
        int flights = 0;
        ranger.Engine.PlayerShot += (_, _, _) => flights++;
        Check(ranger.Engine.TryUseAbility(shoot) && flights == 1 && ranger.Player.EquippedCount(EquipSlot.Ammo) == 4 && ranger.Dealt.Count == 0, "one press is one arrow, and it takes a moment to arrive");
        Check(ranger.Engine.GetCooldownRemaining(shoot) is > .5f and < 10f, "the bow's delay is the pause between shots");
        Check(ranger.Use(shoot, 11), "eleven more shots");
        Check(ranger.Player.GetEquippedItem(EquipSlot.Ammo) == null && ranger.Of("Miss") + ranger.Dealt.Count == 12 && ranger.Dealt.Count > 4, "the bags refill the slot until all twelve are gone");
        ranger.Player.Equip(arrow, EquipSlot.Ammo, 20);
        ranger.Mob.Z = 5f;
        ranger.Run(10f);
        Check(!ranger.Engine.TryUseAbility(shoot) && ranger.Said[^1].Contains("too close"), "too close to shoot");
        ranger.Mob.Z = ranger.Engine.ShotRange(ranger.Mob) + 1f;
        Check(!ranger.Engine.TryUseAbility(shoot) && ranger.Said[^1].Contains("too far"), $"too far beyond {ranger.Engine.ShotRange(ranger.Mob):0} meters");
        ranger.Mob.Z = 20f;
        ranger.Engine.SetPlayerFacing(MathF.PI);
        Check(!ranger.Engine.TryUseAbility(shoot), "nobody shoots backwards");

        var rogue = Fight(RaceId.Human, ClassId.Rogue, 50, 50, distance: 9f, behind: true);
        rogue.Player.Equip(knife, EquipSlot.Range, 20);
        for (int i = 0; i < 20; i++) rogue.Player.Inventory.Store(knife, 20);
        Check(rogue.Use(shoot, 200) && rogue.Dealt.Count > 80 && rogue.Said.Any(s => s.StartsWith("You score a deadly strike")), $"a rogue throws {rogue.Dealt.Count} of 200 knives home, some of them deadly");
        var wizard = Fight(RaceId.Human, ClassId.Wizard, 20, 20, distance: 20f);
        Check(!wizard.Engine.CanShoot, "a wizard without a bow cannot shoot");
    }

    private static void Criticals()
    {
        Ring Swing(ClassId cls, int level)
        {
            var r = Fight(RaceId.Human, cls, level, level, weapon: Sword(cls));
            r.Engine.StartAutoAttack();
            r.Run(2500f);
            return r;
        }
        int Crits(Ring r) => r.Said.Count(s => s.StartsWith("You score a critical hit"));
        var warrior = Swing(ClassId.Warrior, 40);
        Check(Crits(warrior) * 100f / warrior.Dealt.Count is > .5f and < 3.5f, $"a warrior lands {Crits(warrior)} critical hits in {warrior.Dealt.Count}");
        Check(Crits(Swing(ClassId.Paladin, 40)) == 0, "a paladin none");
        var hurt = Fight(RaceId.Human, ClassId.Warrior, 40, 40);
        hurt.Player.TakeDamage(hurt.Player.MaxHp * 7 / 10);
        hurt.Engine.Tick(.1f);
        Check(hurt.Said.Any(s => s.Contains("frenzy")), "a badly hurt warrior goes berserk");
    }

    /// <summary>What alternate advancement adds: the same fight without and with every rank.</summary>
    private static void Mastered()
    {
        (Ring Without, Ring With) Both(Func<Ring> make, Action<Ring> fight)
        {
            Ring without = make(), with = make();
            with.Player.Alternate.BuyAll();
            fight(without);
            fight(with);
            return (without, with);
        }
        Ring Swinging(ClassId cls, string? weapon = null, int body = 1, bool passive = true)
            => Fight(RaceId.Human, cls, 65, 60, passive: passive, body: body, weapon: weapon ?? Sword(cls));
        void Swing(Ring r) { r.Engine.StartAutoAttack(); r.Run(1500f); }
        int Count(Ring r, string said) => r.Said.Count(s => s.Contains(said));

        var warrior = Both(() => Swinging(ClassId.Warrior), Swing);
        Check(Count(warrior.With, "critical hit") > Count(warrior.Without, "critical hit") * 2, $"Combat Fury: {Count(warrior.Without, "critical hit")} critical hits, then {Count(warrior.With, "critical hit")}");
        Check(Count(warrior.With, "flurry") > 0 && Count(warrior.Without, "flurry") == 0, $"a warrior flurries {Count(warrior.With, "flurry")} times");
        var hurt = Both(() => Swinging(ClassId.Warrior, passive: false), r => r.Run(1500f));
        Check(hurt.With.Taken < hurt.Without.Taken * .8f, $"a trained warrior takes {hurt.With.Taken} instead of {hurt.Without.Taken}");
        var paladin = Both(() => Swinging(ClassId.Paladin, body: 3), Swing);
        Check(Count(paladin.With, "holy blade") > 0 && Count(paladin.Without, "holy blade") == 0 && Count(paladin.With, "critical hit") > 0, $"a paladin slays undead {Count(paladin.With, "holy blade")} times and lands critical hits");
        var bard = Both(() => Swinging(ClassId.Bard), Swing);
        Check(bard.With.Dealt.Count > bard.Without.Dealt.Count * 1.08f, $"a bard strikes twice now and then: {bard.Without.Dealt.Count} blows, then {bard.With.Dealt.Count}");
        var knight = Both(() => Swinging(ClassId.ShadowKnight), r => { r.Use("shadowknight_harm_touch"); });
        Check(knight.With.Engine.GetCooldownRemaining("shadowknight_harm_touch") < 2200f, "Touch of the Wicked: Harm Touch comes back 36 minutes sooner");
        knight.With.Clear();
        knight.With.Use(AlternateAbilities.Prefix + 207);
        Check(Count(knight.With, "critical blast") == 1, $"Unholy Touch: Improved Harm Touch does {string.Join(",", knight.With.Dealt)}");
        string great = Find(i => i is { IsWeapon: true, IsTwoHanded: true, WeaponSkill: "2H Slash" } && i.AllowsClass("PALADIN"), "two-handed sword");
        var basher = Both(() => Swinging(ClassId.Paladin, great), r => r.Use("paladin_bash"));
        Check(!Count(basher.With, "need a shield").Equals(1) && Count(basher.Without, "need a shield") == 1, "2 Hand Bash");
        var monk = Both(() => Fight(RaceId.Human, ClassId.Monk, 65, 60), r => r.Use("monk_flying_kick", 100));
        Check(monk.With.Dealt.Count > monk.Without.Dealt.Count * 1.8f, $"Technique of Master Wu: 100 kicks land {monk.Without.Dealt.Count} blows, then {monk.With.Dealt.Count}");
        var rogue = Both(() => Fight(RaceId.Human, ClassId.Rogue, 65, 60, weapon: Dagger(ClassId.Rogue)), r => r.Use("rogue_backstab", 60));
        Check(rogue.With.Dealt.Contains(130), "Chaotic Stab does 130 from the front at level 65");
        var healer = Fight(RaceId.Human, ClassId.Paladin, 65, 60);
        healer.Player.Alternate.BuyAll();
        healer.Refill();
        healer.Player.TakeDamage(healer.Player.MaxHp - 5);
        healer.Engine.TryUseAbility("paladin_lay_on_hands");
        Check(healer.Player.Hp == healer.Player.MaxHp, $"Improved Lay on Hands heals completely ({healer.Player.Hp} of {healer.Player.MaxHp}, {healer.Said.LastOrDefault()})");

        var running = Swinging(ClassId.Warrior);
        running.Player.Alternate.BuyAll();
        running.Mob.Level = 55;
        running.Engine.StartAutoAttack();
        for (int i = 0; i < 20000 && !running.Dealt.Contains(32000); i++) { running.Mob.Hp = running.Mob.MaxHp / 20; running.Mob.Fleeing = true; running.Engine.Tick(.1f); }
        Check(running.Dealt.Contains(running.Mob.MaxHp / 20) || running.Dealt.Contains(32000), "a finishing blow ends a creature that runs");
    }

    private static void Styles()
    {
        string sword = Sword(ClassId.Warrior);
        Ring War(bool passive) => Fight(RaceId.Human, ClassId.Warrior, 65, 60, passive: passive, weapon: sword);
        (int Taken, int Dealt) Under(string? disc, float seconds)
        {
            var r = War(false);
            if (disc != null && !r.Engine.TryUseAbility(disc)) throw new InvalidOperationException(disc);
            r.Engine.StartAutoAttack();
            r.Clear();
            r.Run(seconds);
            return (r.Taken, r.Dealt.Sum());
        }
        var plain = Under(null, 178f);
        var guarded = Under("disc_warrior_defensive", 178f);
        Check(guarded.Taken < plain.Taken * .65f && guarded.Dealt < plain.Dealt * .65f, $"Defensive: takes {guarded.Taken} instead of {plain.Taken}, deals {guarded.Dealt} instead of {plain.Dealt}");
        var evading = Under("disc_warrior_evasive", 178f);
        Check(evading.Taken < plain.Taken * .85f && evading.Dealt < plain.Dealt * .85f, $"Evasive: takes {evading.Taken}, deals {evading.Dealt}");
        var raging = Under("disc_warrior_aggressive", 178f);
        Check(raging.Taken > plain.Taken * 1.25f && raging.Dealt > plain.Dealt * 1.1f, $"Aggressive: takes {raging.Taken}, deals {raging.Dealt}");
        Check(Under("disc_warrior_fortitude", 7.5f).Taken == 0, "Fortitude: nothing hits");
        var furious = War(false);
        furious.Engine.TryUseAbility("disc_warrior_furious");
        furious.Clear();
        furious.Run(8.5f);
        Check(furious.Of("me Riposte") >= 6 && furious.Of("me Damage") == 0, "Furious: ripostes everything that is not parried");
        var mighty = War(true);
        mighty.Engine.TryUseAbility("disc_warrior_mighty_strike");
        mighty.Engine.StartAutoAttack();
        mighty.Run(9f);
        Check(mighty.Dealt.Count > 0 && mighty.Said.Count(s => s.StartsWith("You score a critical hit")) == mighty.Dealt.Count, "Mighty Strike: every hit is critical");
        mighty.Run(3f);
        Check(mighty.Said.Contains("Your killer instinct fades.") && mighty.Engine.ActiveDiscipline == null, "it fades and says so");
        Check(!mighty.Engine.TryUseAbility("disc_warrior_defensive") && mighty.Engine.GetCooldownRemaining("disc_warrior_defensive") > 2900f, "all disciplines wait for the same timer");
        Check(Discipline.Of("disc_warrior_evasive")!.ReuseAt(52) == 900f && Discipline.Of("disc_warrior_evasive")!.ReuseAt(65) == 468f && Discipline.Of("disc_warrior_furious")!.ReuseAt(65) == 3114f, "the timer shortens with the level");

        var monk = Fight(RaceId.Human, ClassId.Monk, 60, 55);
        monk.Use("monk_flying_kick", 60);
        double usual = Mean(monk);
        double Ready(string disc, string strike, int times)
        {
            monk.Clear();
            for (int i = 0; i < times; i++) { monk.Use(disc); monk.Use(strike); }
            return Mean(monk);
        }
        double thunder = Ready("disc_monk_thunderkick", "monk_flying_kick", 60);
        Check(thunder > usual * 1.4 && monk.Engine.ActiveDiscipline == null, $"Thunderkick: the next Flying Kick does {thunder:0} instead of {usual:0}, once");
        int Blows(string? disc)
        {
            var r = Fight(RaceId.Human, ClassId.Monk, 60, 55);
            int swings = 0;
            r.Engine.PlayerSwung += _ => swings++;
            for (int i = 0; i < 20; i++)
            {
                r.Engine.StopAutoAttack();
                if (disc != null) { while (r.Engine.GetCooldownRemaining(disc) > 0f) r.Engine.Tick(1f); r.Engine.TryUseAbility(disc); }
                r.Engine.StartAutoAttack();
                r.Run(14.5f);
            }
            return swings;
        }
        int usualBlows = Blows(null), fastBlows = Blows("disc_monk_hundred_fists");
        Check(fastBlows > usualBlows * 1.08f, $"Hundred Fists: {fastBlows} blows instead of {usualBlows}");
        var ranger = Fight(RaceId.HalfElf, ClassId.Ranger, 60, 55, passive: false, weapon: Sword(ClassId.Ranger));
        ranger.Engine.TryUseAbility("disc_ranger_weapon_shield");
        ranger.Run(19f);
        Check(ranger.Of("me Damage") == 0 && ranger.Of("me Parry") > 15, "Weapon Shield: parries everything");
        var knight = Fight(RaceId.Human, ClassId.ShadowKnight, 60, 55, weapon: Sword(ClassId.ShadowKnight));
        knight.Engine.TryUseAbility("disc_shadowknight_leechcurse");
        knight.Player.TakeDamage(knight.Player.MaxHp / 2);
        knight.Clear();
        int low = knight.Player.Hp;
        knight.Engine.StartAutoAttack();
        for (int i = 0; i < 150; i++) knight.Engine.Tick(.1f);
        Check(knight.Player.Hp >= Math.Min(knight.Player.MaxHp, low + knight.Dealt.Sum() - knight.Taken), "Leechcurse: damage comes back as health");
        knight = Fight(RaceId.Human, ClassId.ShadowKnight, 60, 55);
        knight.Engine.TryUseAbility("disc_shadowknight_unholy_aura");
        knight.Use("shadowknight_harm_touch");
        Check(knight.Dealt is [1501], $"Unholy Aura: Harm Touch does half as much again ({string.Join(",", knight.Dealt)})");
        var iron = War(true);
        iron.Engine.TryUseAbility("disc_warrior_resistant");
        int before = War(true).Player.GetResist("SV_FIRE");
        Check(iron.Player.GetResist("SV_FIRE") == before + 10, "Resistant: ten more of each resistance at the top");
        var saved = iron.Player.ActiveEffects.First(e => Discipline.Of(e.Id) != null).Clone();
        Check(Discipline.Of(saved.Id) != null, "a discipline lives through a save");
        foreach (var style in Discipline.All)
            if (style.Started == "" || style.Faded == "" || style.Does == "" || AbilityDatabase.Get(style.Id) == null || !UI.GameIcons.SpellTable.ContainsKey(style.Id)) Check(false, style.Id + " is incomplete");
        Check(Discipline.All.Count() == 49, $"{Discipline.All.Count()} disciplines");
    }
}

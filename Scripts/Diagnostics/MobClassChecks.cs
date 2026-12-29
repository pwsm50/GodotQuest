using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Mob classes, spells and special abilities. CAMP_CHECK_MOBCLASS_ONLY=1 checks the rules without a world, any zone code checks that zone in play.</summary>
internal static class MobClassChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"MOBCLASS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    internal static bool RunRules()
    {
        _failures = 0;
        Data();
        Casting();
        Fighting();
        Defending();
        Resting();
        Sitting();
        foreach (string error in CombatEngine.CombatSelfCheck()) Check(false, "combat self-check: " + error);
        GD.Print($"MOBCLASS rules: {_failures} failures");
        return _failures == 0;
    }

    /// <summary>Two people fight one creature, and one of them sits down.</summary>
    private static void Sitting()
    {
        CombatEngine first = Engine(Player(ClassId.Cleric, 50)), tank = new(Player(ClassId.Warrior, 50), first);
        CombatMob mob = Custom(first, ClassId.Warrior, 50);
        mob.Hp = mob.MaxHp = 100_000;
        foreach (var who in new[] { first, tank }) who.SetPlayerPosition(mob.X + 1, mob.Y, mob.Z);
        tank.Anger(mob, 1000);
        first.Anger(mob, 850);
        CombatEngine Holder() => mob.Holder ?? first;
        CombatEngine.WeighSitters(mob, Holder());
        bool before = mob.Holder == tank;
        first.PlayerSitting = true;
        CombatEngine.WeighSitters(mob, Holder());
        Check(before && mob.Holder == null, "a creature turns to a healer who sits down with nearly as much hate");
        first.PlayerSitting = false;
        tank.Anger(mob, 1);
        Check(mob.Holder == tank && Math.Abs(mob.Threat[first] - 850) < 1, "and back at the next blow once the healer stands, because sitting leaves no hate behind");
        first.SetPlayerPosition(mob.X + 30, mob.Y, mob.Z);
        first.PlayerSitting = true;
        CombatEngine.WeighSitters(mob, Holder());
        Check(mob.Holder == tank, "from far away the same hate is not enough");
        first.Anger(mob, 200);
        Check(mob.Holder == null, "but a little more is");
        mob.Threat[first] = 100;
        tank.PlayerSitting = false;
        mob.Holder = tank;
        CombatEngine.WeighSitters(mob, tank);
        Check(mob.Holder == tank, "whoever has done little can rest in peace");
    }

    private static void Data()
    {
        var all = MobClassDatabase.Profiles;
        Check(all.Count > 6000, $"{all.Count} creatures loaded");
        MobProfile vox = MobClassDatabase.Find(73057, "permafrost", "Lady Vox", 55);
        Check(vox.Class == ClassId.Cleric && vox.Source == MobClassSource.Takp && vox.Spells.Entries.Any(e => e.Spell.Name == "Complete Healing"), "Lady Vox is a cleric with Complete Healing");
        // Everything the game can put into a zone, with quest and event creatures.
        var guessed = MobCatalog.Catalog.Mobs.Where(m => MobClassDatabase.Find(m.Type?.Id ?? (m.ChoiceType > 0 ? m.ChoiceType : m.Character?.NpcTypeId ?? 0), m.Zone, m.Name, m.Level, m.Character?.GuildClass ?? "").Source == MobClassSource.Inferred).ToList();
        GD.Print($"MOBCLASS {MobCatalog.Catalog.Mobs.Count} creatures in the game, class guessed for {guessed.Count}: {string.Join(", ", guessed.Select(m => m.Key + " " + m.Name))}");
        // Unseen helpers of events have no name, and a few hand-written creatures of the starting cities are in no source.
        Check(!guessed.Any(m => m.Type != null && m.Name.Trim() != "" && m.Zone != "gfaydark"), "every creature that comes from the source has its class from there too");
        MobProfile oracle = MobClassDatabase.Find(54001, "gfaydark", "orc oracle", 5);
        string[] later = ["Annul Magic", "Rune V", "Tashanian", "Asphyxiate", "Fetter", "Calefaction"];
        // The first digits of a type number are its zone's. Zones of later expansions keep the creatures of their own time.
        bool Old(MobProfile p) => p.TypeId < 78000 || p.TypeId / 1000 is 80 or 98;
        // Beastlords came with Luclin, and with them their spells.
        Check(!all.Any(p => Old(p) && p.Class != ClassId.Beastlord && p.Spells.Entries.Any(e => later.Contains(e.Spell.Name))), "no creature knows a spell from after March 2000");
        Check(!all.Any(p => Old(p) && (p.Has(MobSpecial.Flurry) || p.Has(MobSpecial.Rampage) || p.Has(MobSpecial.AreaRampage))), "flurry and rampage came later");
        Check(MobClassDatabase.Find(0, "gukbottom", "a froglok tal shaman", 30).Spells.Entries.Any(e => e.Spell.Name == "Companion Spirit"), "a froglok tal shaman calls the pet it was seen with");
        Check(all.Where(p => p.Class == ClassId.Wizard && p.Level > 50 && p.Source == MobClassSource.Takp && p.Spells.Entries.Count > 0)
            .All(p => p.Spells.Entries.Any(e => e.Use.HasFlag(MobSpellUse.Nuke) && e.MinLevel <= p.Level && e.MaxLevel >= p.Level)), "wizards above level 50 still have nukes");
        Check(oracle.Class == ClassId.Shaman && oracle.Spells.Entries.Count > 0, "the Greater Faydark orc oracle is a shaman by name");
        Check(MobClassDatabase.Find(0, "nowhere", "a made up wizard", 10) is { Class: ClassId.Wizard, Source: MobClassSource.Inferred }, "an unknown wizard is one by name");
        MobProfile[] beastlords = all.Where(p => p.Class == ClassId.Beastlord).ToArray();
        Check(beastlords.Length >= 28 && beastlords.All(p => p.Spells.Entries.Count > 0 && !p.Spells.Name.Contains("Shaman")) && all.Any(p => p.Class == ClassId.Shaman),
            $"{beastlords.Length} beastlords have spells of their own");
        MobSpellEntry[] calls = beastlords.SelectMany(p => p.Spells.Entries).Where(e => e.Use == MobSpellUse.Pet).Distinct().ToArray();
        Check(calls.Length > 0 && calls.All(e => MobClassDatabase.Pet(e.Spell.PetType) is { Hp: > 0, Profile.ListedMaxHit: > 0 }), $"{calls.Length} spells call a warder that exists");
        Check(MobClassDatabase.Find(0, "nowhere", "somebody", 61, "Beastlord") is { Class: ClassId.Beastlord, Spells.Entries.Count: > 0 }, "a beastlord guild master is one");
        Check(MobClassDatabase.Find(0, "nowhere", "a large rat", 1).Class == ClassId.Warrior, "an unknown animal fights as a warrior");
        foreach (var (caster, floor) in new[] { (ClassId.Wizard, 1), (ClassId.Cleric, 1), (ClassId.Shaman, 1), (ClassId.Necromancer, 1) })
        {
            var bare = all.Where(p => Old(p) && p.Class == caster && p.Level >= floor && p.Spells.Entries.Count == 0).ToList();
            Check(bare.Count == 0, $"every {caster} has spells ({string.Join(", ", bare.Take(3).Select(p => p.Name))})");
        }
        // Known values from the game's own spell descriptions.
        var rng = new Random(1);
        int Value(string name, int kind, int level) => MobClassDatabase.Spell(name)!.Effects.First(e => e.Kind == kind).Value(level, rng);
        Check(Value("Snare", 3, 10) == -50 && Value("Snare", 3, 40) == -55, "Snare slows 50% at level 10 and stops at 55%");
        Check(Value("Walking Sleep", 11, 20) == 75, "Walking Sleep leaves 75% attack speed at level 20");
        Check(Value("Harm Touch", 0, 20) == -201, "Harm Touch does 201 at level 20");
        Check(MobClassDatabase.Spell("Stun")!.Effects[0].Value(30, rng) == 4000, "Stun holds 4 seconds");
    }

    internal static CharacterState Player(ClassId cls, int level)
    {
        RaceId race = Enum.GetValues<RaceId>().OrderBy(r => r != RaceId.Human).First(r => CharacterCreationRules.GetAvailableDeities(r, cls).Count > 0);
        var draft = new CharacterDraft { Name = "Tester", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var state = new CharacterState(draft);
        state.SetLevel(level);
        SkillDatabase.SetAllSkillsToCap(state);
        state.RestoreAll();
        return state;
    }

    private static CombatMob Mob(CombatEngine engine, string name, string zone, int level, float distance = 1.5f, int hp = 100000)
    {
        var mob = new CombatMob { Id = engine.Mobs.Count + 1, DefId = "test" + engine.Mobs.Count, Name = name, Level = level, Hp = hp, MaxHp = hp, DamageMin = 1, DamageMax = 2, Z = distance, Yaw = MathF.PI };
        mob.Profile = MobClassDatabase.Find(0, zone, name, level);
        engine.AddMob(mob);
        return mob;
    }

    /// <summary>Only some magicians in the source keep pets, so the checks borrow the list of one that does.</summary>
    private static MobProfile PetMagician(int level) => MobClassDatabase.Profiles.First(p => p.Class == ClassId.Magician && p.Spells.Entries.Any(e => e.Use == MobSpellUse.Pet && level >= e.MinLevel && level <= e.MaxLevel));

    internal static CombatMob Custom(CombatEngine engine, ClassId cls, int level, params MobSpecial[] specials)
    {
        CombatMob mob = Mob(engine, "a test " + cls, "nowhere", level);
        mob.Profile = new MobProfile { Level = level, Class = cls, Specials = specials.ToDictionary(s => s, _ => Array.Empty<int>()) };
        return mob;
    }

    internal static CombatEngine Engine(CharacterState player, int seed = 7)
    {
        var engine = new CombatEngine(player, seed);
        engine.SetPlayerFacing(0f);
        return engine;
    }

    /// <summary>Runs a fight in which neither side can die from ordinary hits.</summary>
    internal static void Fight(CombatEngine engine, float seconds)
    {
        for (float t = 0; t < seconds; t += 1f) { engine.Tick(1f); engine.Player.Heal(100000); }
    }

    private static void Casting()
    {
        CharacterState player = Player(ClassId.Warrior, 20);
        player.DebugUnkillable = true;
        CombatEngine engine = Engine(player);
        CombatMob wizard = Mob(engine, "a test wizard", "nowhere", 20, 15f);
        var cast = new Dictionary<string, int>();
        int started = 0, damage = 0;
        engine.MobCastStarted += (_, _, _) => started++;
        engine.MobCastFinished += (_, spell, _, _) => cast[spell.Name] = cast.GetValueOrDefault(spell.Name) + 1;
        engine.CombatText += (mob, kind, value) => { if (mob == null && kind == "Damage") damage -= value; };
        wizard.Aggroed = true;
        int full = wizard.Mana;
        Fight(engine, 120);
        Check(started > 0 && damage > 0, $"a wizard out of reach nukes: {string.Join(", ", cast.Select(p => p.Key + " x" + p.Value))}, {damage} damage");
        Check(wizard.Mana < full, $"spells cost mana ({wizard.Mana}/{full})");
        wizard.Aggroed = false;
        engine.Tick(10);
        for (int i = 0; i < 40; i++) engine.Tick(10);
        Check(wizard.Mana == full, "mana comes back at rest");
        Check(wizard.Effects.Any(e => e.Rune > 0), "a resting wizard shields itself");

        wizard.Effects.Clear();
        MobSpell slow = MobClassDatabase.Spell("Frost Shock")!;
        int interrupted = 0;
        engine.MobCastInterrupted += (_, _) => interrupted++;
        Check(engine.MobBeginCast(wizard, slow) && wizard.Casting == slow, "a script can start a spell");
        wizard.Effects.Add(new ActiveEffect { Id = "stun", IsStun = true, DurationSeconds = 1, RemainingSeconds = 1 });
        engine.Tick(.2f);
        Check(interrupted == 1 && wizard.Casting == null, "a stun interrupts it");

        engine = Engine(Player(ClassId.Warrior, 30));
        CombatMob cleric = Mob(engine, "a test cleric", "nowhere", 30, hp: 1000);
        cleric.Aggroed = true;
        cleric.Hp = 400;
        Fight(engine, 60);
        Check(cleric.Hp > 400, $"a hurt cleric heals itself ({cleric.Hp}/1000)");

        engine = Engine(Player(ClassId.Warrior, 30));
        CombatMob magician = Mob(engine, "a test magician", "nowhere", 20, 10f);
        magician.Profile = PetMagician(20);
        string pet = "";
        engine.MobPetSummoned += (owner, template) =>
        {
            pet = template.Type;
            var summoned = new CombatMob { Id = 99, DefId = "pet", Name = "pet", Level = template.Profile.Level, Hp = 50, MaxHp = 50, Owner = owner };
            owner.Pet = summoned;
            engine.AddMob(summoned);
        };
        engine.Tick(10); engine.Tick(10); engine.Tick(10); engine.Tick(10);
        Check(pet != "", $"a resting magician calls a pet ({pet})");
        if (magician.Pet is { } called)
        {
            engine.DismissMob(magician);
            Check(!called.IsAlive && !called.KillCredited, "the pet goes with its owner and gives no reward");
        }

        Rains();
        Areas();

        player = Player(ClassId.Warrior, 20);
        engine = Engine(player);
        CombatMob ghoul = Mob(engine, "a ghoul", "unrest", 13);
        for (int i = 0; i < 40 && !player.IsRooted; i++) engine.MobCastNow(ghoul, MobClassDatabase.Spell("GhoulRoot")!);
        Check(player.IsRooted, "ghoul root holds the player");
        player.ClearEffects();
        for (int i = 0; i < 40 && !player.IsFeared; i++) engine.MobCastNow(ghoul, MobClassDatabase.Spell("Dragon Roar")!);
        Check(player.IsFeared && player.IsHelpless, "Dragon Roar frightens the player");
        foreach (string way in new[] { "a blow", "a damage spell" })
        {
            ActiveEffect Lasting(string id) => new() { Id = id, Name = id, DurationSeconds = 600, RemainingSeconds = 600 };
            player.RestoreAll();
            var harms = new[] { Lasting("fear"), Lasting("stun"), Lasting("mez"), Lasting("root"), Lasting("snare"), Lasting("poison"), Lasting("buff") };
            harms[0].IsFear = harms[1].IsStun = harms[2].IsMez = harms[3].IsRoot = true;
            harms[4].IsSnare = true;
            harms[5].HpPerTick = -100000;
            harms[6].MaxHpModifier = 50;
            foreach (ActiveEffect harm in harms) player.AddEffect(harm);
            bool held = player.IsFeared && player.IsStunned && player.IsMezzed && player.IsRooted;
            if (way == "a blow") player.TakeDamage(1000000);
            else engine.Tick(CombatEngine.EffectTickSeconds + 1f);
            int left = player.ActiveEffects.Count(e => !e.IsWorn);
            player.AddEffect(Lasting("late"));
            player.RestoreAll();
            engine.NotifyPlayerRevived();
            Check(held && left == 0 && !player.HasEffect("late") && !player.IsHelpless && !player.IsRooted, $"death by {way} ends every effect, and none lands on the dead ({left} left)");
        }
    }

    /// <summary>A creature's rain falls three times on the spot where the player stood.</summary>
    private static void Rains()
    {
        MobSpell lava = MobClassDatabase.Spell("Rain of Lava")!;
        CharacterState player = Player(ClassId.Warrior, 50);
        CombatEngine engine = Engine(player);
        int hits = 0;
        engine.DamageReceived += (_, _) => hits++;
        CombatMob wizard = Custom(engine, ClassId.Wizard, 55);
        engine.MobCastNow(wizard, lava, resistAdjust: -1000);
        int first = hits;
        engine.Tick(9f);
        Check(lava.Waves == 3 && first == 1 && hits == 3, $"{lava.Name} hits {first} time at once and {hits} in all");
        player.RestoreAll();
        hits = 0;
        engine.MobCastNow(wizard, lava, resistAdjust: -1000);
        engine.SetPlayerPosition(200, 0, 0);
        engine.Tick(9f);
        Check(hits == 1, "whoever leaves the spot escapes the rest");
        engine.SetPlayerPosition(0, 0, 0);
        player.RestoreAll();
        hits = 0;
        engine.MobCastNow(wizard, lava, resistAdjust: -1000);
        wizard.Hp = 0;
        engine.Tick(9f);
        Check(hits == 1, "the rain ends with its caster");
    }

    /// <summary>An area spell strikes everybody who stands there, whoever the creature is after.</summary>
    private static void Areas()
    {
        MobSpell blast = MobClassDatabase.Spells.First(s => s is { IsAroundCaster: true, IsDirectDamage: true, AreaMeters: > 8 and < 60, IgnoresWalls: false } && !s.Has(22, 31)), rain = MobClassDatabase.Spell("Rain of Lava")!;
        CharacterState player = Player(ClassId.Warrior, 60);
        CombatEngine engine = Engine(player);
        var others = Enumerable.Range(0, 3).Select(_ => new CombatEngine(Player(ClassId.Warrior, 60), engine)).ToList();
        engine.Everyone = () => others;
        var all = others.Prepend(engine).ToList();
        int[] hits = new int[4];
        for (int i = 0; i < 4; i++) { int n = i; all[i].DamageReceived += (_, _) => hits[n]++; }
        CombatMob mob = Custom(engine, ClassId.Wizard, 55);
        (mob.X, mob.Y, mob.Z) = (0, 0, 0);
        engine.SetPlayerPosition(3, 0, 0);
        others[0].SetPlayerPosition(-4, 0, 0);
        others[1].SetPlayerPosition(0, 0, 5);
        others[2].SetPlayerPosition(blast.AreaMeters + 5, 0, 0);
        engine.IsOpen = (_, to) => to.Z < 4;
        engine.Anger(mob, 100);
        engine.MobCastNow(mob, blast, resistAdjust: -1000);
        Check(hits.SequenceEqual([1, 1, 0, 0]), $"{blast.Name} strikes the one it is after and the one beside it, but nobody behind a wall or further than {blast.AreaMeters:0} m: {string.Join(" ", hits)}");
        Array.Clear(hits);
        engine.IsOpen = null;
        foreach (var one in all) one.Player.RestoreAll();
        engine.LoseAll();
        mob.Aggroed = false;
        others[0].SetPlayerPosition(3, 0, 2);
        others[1].SetPlayerPosition(4, 0, 0);
        engine.MobCastNow(mob, rain, resistAdjust: -1000);
        engine.Tick(9f);
        Check(hits[0] == 3 && hits[1] == 3 && hits[2] == 3, $"{rain.Name} falls three times on all who stand around its target: {string.Join(" ", hits)}");
    }

    private static void Fighting()
    {
        foreach (var (cls, level, word) in new[] { (ClassId.Warrior, 20, "bashes"), (ClassId.Warrior, 20, "kicks"), (ClassId.Rogue, 20, "backstabs"), (ClassId.Monk, 30, "flying kicks"), (ClassId.Ranger, 20, "kicks"), (ClassId.Beastlord, 20, "kicks"), (ClassId.Cleric, 20, "bashes") })
        {
            CharacterState player = Player(ClassId.Warrior, level);
            player.DebugUnkillable = true;
            CombatEngine engine = Engine(player);
            CombatMob mob = Custom(engine, cls, level);
            if (cls == ClassId.Rogue) engine.SetPlayerFacing(MathF.PI);
            int used = 0;
            engine.MobSpecialAttack += (_, name) => { if (name == word) used++; };
            mob.Aggroed = true;
            int stamina = mob.Stamina;
            Fight(engine, 60);
            Check(used is > 0 and <= 8 && mob.Stamina < stamina, $"a {cls} {word} ({used} in a minute, stamina {mob.Stamina}/{stamina})");
        }

        CharacterState victim = Player(ClassId.Warrior, 20);
        CombatEngine arena = Engine(victim);
        CombatMob knight = Custom(arena, ClassId.ShadowKnight, 20);
        int touches = 0;
        arena.MobCastFinished += (_, spell, _, _) => { if (spell.Name == "Harm Touch") touches++; };
        knight.Aggroed = true;
        victim.DebugUnkillable = true;
        Fight(arena, 60);
        Check(touches == 1, $"a shadowknight uses Harm Touch once ({touches})");

        arena = Engine(Player(ClassId.Warrior, 20));
        CombatMob summoner = Custom(arena, ClassId.Warrior, 60, MobSpecial.Summon);
        summoner.Z = 40f;
        int summons = 0;
        arena.PlayerSummoned += _ => summons++;
        summoner.Aggroed = true;
        arena.Tick(5);
        Check(summons == 0, "no summoning while unhurt");
        summoner.Hp = summoner.MaxHp / 2;
        summoner.PlayerDamage = summoner.MaxHp / 2;
        arena.Tick(5);
        Check(summons == 1, "a hurt creature summons the player");
    }

    /// <summary>What a creature does when its fight is over or going badly: heal, gate and hide.</summary>
    private static void Resting()
    {
        int open = Expansions.Open;
        CharacterState player = Player(ClassId.Warrior, 30);
        player.DebugUnkillable = true;
        CombatEngine engine = Engine(player);
        CombatMob hurt = Custom(engine, ClassId.Warrior, 20);
        hurt.MaxHp = 1000;
        hurt.Hp = 500;
        hurt.PlayerDamage = 500;
        hurt.Aggroed = true;
        hurt.Z = 50f;
        Fight(engine, 30);
        Check(hurt.Hp == 500, "a creature in a fight does not heal by itself");
        hurt.Aggroed = false;
        hurt.IsQuarreling = true;
        Fight(engine, 30);
        Check(hurt.Hp == 500, "nor while it fights another creature");
        hurt.IsQuarreling = false;
        Fight(engine, 30);
        int soon = hurt.Hp;
        Fight(engine, 60);
        Check(soon is >= 700 and <= 800 && hurt.Hp == 1000 && hurt.PlayerDamage == 0, $"at rest it has {soon} of 1000 after half a minute, all after two, and forgets who hurt it");

        CombatMob Priest(int seed, bool astray)
        {
            engine = Engine(player, seed);
            CombatMob priest = Mob(engine, "a test cleric", "nowhere", 40, 20f, 1000);
            priest.Hp = 190;
            priest.Aggroed = priest.Fleeing = true;
            priest.Astray = astray;
            return priest;
        }
        bool Gates(int expansion, bool astray, int seed = 7)
        {
            Expansions.Set(expansion);
            CombatMob priest = Priest(seed, astray);
            bool gone = false;
            engine.MobCastFinished += (_, spell, _, _) => gone |= spell.Name == "Gate";
            for (float t = 0; t < 12 && !gone; t += .1f) engine.Tick(.1f);
            return gone;
        }
        Check(Enumerable.Range(0, 10).Count(i => Gates(Expansions.Kunark, true, i)) >= 9, "a caster on the run at a fifth of its health gates");
        Check(!Gates(Expansions.Classic, true), "but not before Kunark is open");
        Check(!Gates(Expansions.Kunark, false), "nor beside its post");
        Expansions.Set(Expansions.Kunark);
        CombatMob stunned = Priest(3, true);
        for (float t = 0; t < 4 && stunned.Casting == null; t += .1f) engine.Tick(.1f);
        bool began = stunned.Casting?.Name == "Gate";
        stunned.Effects.Add(new ActiveEffect { Id = "stun", IsStun = true, DurationSeconds = 1, RemainingSeconds = 1 });
        engine.Tick(.2f);
        Check(began && stunned.Casting == null, "a stun keeps it here");
        Expansions.Set(open);

        engine = Engine(player);
        CombatMob spirit = Custom(engine, ClassId.Warrior, 20);
        spirit.Profile = MobClassDatabase.Profiles.First(p => p.Name == "a mist elemental" && p.Spells.Entries.Any(e => e.Spell.Has(12))) with { Level = 20 };
        for (int i = 0; i < 10; i++) engine.Tick(1f);
        Check(spirit.IsInvisible, "an air elemental at rest is invisible");
        spirit.Aggroed = true;
        Fight(engine, 10);
        Check(!spirit.IsInvisible, "and appears with its first blow");
        Fight(engine, 60);
        Check(!spirit.IsInvisible, "and stays in sight for the fight");
        spirit.Aggroed = false;
        for (int i = 0; i < 10; i++) engine.Tick(1f);
        Check(spirit.IsInvisible, "then it vanishes again");
        engine.DamageMob(spirit, 5, "Tester");
        Check(!spirit.IsInvisible, "a wound gives it away");
    }

    private static void Defending()
    {
        CharacterState player = Player(ClassId.Warrior, 50);
        player.DebugUnkillable = true;
        CombatEngine engine = Engine(player);
        CombatMob mob = Custom(engine, ClassId.Warrior, 50, MobSpecial.Enrage);
        mob.CastsFromList = false;
        var said = new List<string>();
        engine.Message += said.Add;
        engine.SetTarget(mob);
        mob.Hp = mob.MaxHp / 20;
        mob.Aggroed = true;
        int hp = mob.Hp;
        engine.StartAutoAttack();
        Fight(engine, 8);
        Check(mob.IsEnraged && mob.Hp == hp && said.Any(s => s.Contains("ripostes")), "an enraged creature ripostes everything from the front");
        Fight(engine, 60);
        Check(!mob.IsEnraged && mob.Hp < hp, "enrage ends");

        CombatEngine ring = Engine(player);
        CombatMob beastlord = Custom(ring, ClassId.Beastlord, 50);
        said.Clear();
        ring.Message += said.Add;
        ring.SetTarget(beastlord);
        beastlord.Aggroed = true;
        ring.StartAutoAttack();
        Fight(ring, 300);
        Check(new[] { "blocks", "ripostes", "dodges" }.All(way => said.Any(s => s.Contains(way))) && !said.Any(s => s.Contains("parries")), "a beastlord blocks, ripostes and dodges, but does not parry");

        bool Hurts(ClassId cls, int level, string weapon, string? gloves = null)
        {
            CharacterState fighter = Player(cls, level);
            fighter.DebugUnkillable = true;
            fighter.Equip(weapon);
            if (gloves != null) fighter.Equip(gloves);
            CombatEngine e = Engine(fighter);
            CombatMob wisp = Custom(e, ClassId.Warrior, 10, MobSpecial.MagicWeaponOnly);
            e.SetTarget(wisp);
            e.StartAutoAttack();
            Fight(e, 30);
            return wisp.Hp < wisp.MaxHp;
        }
        Check(!Hurts(ClassId.Warrior, 20, "fine_steel_long_sword") && Hurts(ClassId.Warrior, 20, "short_sword_of_the_ykesha"), "only a magic weapon hurts a wisp");
        Check(!Hurts(ClassId.Monk, 20, "hand_wraps") && Hurts(ClassId.Monk, 30, "hand_wraps") && Hurts(ClassId.Monk, 20, "hand_wraps", "gauntlets_of_fiery_might"), "so do a monk's fists from level 30 or in magic gloves");

        // Bosses that only a bane weapon hurts.
        foreach (var (type, name) in new[] { (162491, "Emperor Ssraeshza"), (159000, "Lord Inquisitor Seru"), (172014, "Valdanov Zevfeer"), (157009, "Draz Nurakk"), (155107, "Khala Dun Rorya"), (204070, "Thelin Poxbourne") })
        {
            var profile = MobClassDatabase.Find(type, "", name, 65);
            int Wounds(ItemDef weapon)
            {
                CharacterState fighter = Wielder(weapon)!;
                fighter.DebugUnkillable = true;
                CombatEngine e = Engine(fighter);
                // Weak enough that blows land.
                CombatMob boss = Custom(e, ClassId.Warrior, 40);
                boss.Profile = profile;
                e.SetTarget(boss);
                e.StartAutoAttack();
                Fight(e, 30);
                return boss.MaxHp - boss.Hp;
            }
            // Somebody who can hold it.
            CharacterState? Wielder(ItemDef weapon) => new[] { ClassId.Warrior, ClassId.Paladin, ClassId.ShadowKnight, ClassId.Rogue, ClassId.Monk, ClassId.Cleric, ClassId.Beastlord }
                .Select(c => Player(c, 65)).FirstOrDefault(p => p.Equip(weapon.Id, EquipSlot.MainHand));
            CombatMob Kind() => new() { Id = 9, Name = name, Profile = profile };
            var made = ItemDatabase.All.Where(i => i.IsWeapon && i.Bane.Amount > 0 && CombatEngine.IsBane(i, Kind()) && Wielder(i) != null).ToList();
            var other = ItemDatabase.All.First(i => i.IsWeapon && i.Bane.Amount > 0 && !CombatEngine.IsBane(i, Kind()) && Wielder(i) != null);
            int plain = Wounds(ItemDatabase.All.First(i => i is { IsWeapon: true, IsMagic: true, Proc: null, Bane.Amount: 0 } && Wielder(i) != null)), wrong = Wounds(other), right = made.Count == 0 ? 0 : Wounds(made[0]);
            int ByPet(string gift)
            {
                CombatEngine e = Engine(Player(ClassId.Magician, 60));
                e.Player.DebugUnkillable = true;
                CombatMob boss = Custom(e, ClassId.Warrior, 20);
                // Pets have spells too, which hurt any of them.
                boss.Profile = profile with { Specials = new Dictionary<MobSpecial, int[]>(profile.Specials) { [MobSpecial.MagicImmune] = [] } };
                PetState pet = PetChecks.Pet(e, "SumAirR14");
                if (gift != "") pet.Items.Add(gift);
                e.SetTarget(boss);
                e.OrderPet(PetCommand.Attack, boss);
                for (int i = 0; i < 60; i++) { pet.Hp = pet.MaxHp; e.Tick(1); }
                return boss.MaxHp - boss.Hp;
            }
            int bare = ByPet(""), armed = made.Count == 0 ? 0 : ByPet(made[0].Id);
            Check(bare == 0 && armed > 0, $"and a pet hurts it only with such a weapon: {bare} without, {armed} with");
            Check(profile.Has(MobSpecial.BaneOnly) && plain == 0 && wrong == 0 && right > 0, $"{name} feels only what is made against it: {plain} from a magic sword, {wrong} from {other.Name}, {right} from {(made.Count == 0 ? "nothing" : made[0].Name)}");
        }

        CharacterState enchanter = Player(ClassId.Enchanter, 50);
        AbilityDef mez = AbilityDatabase.All.First(a => a.HasFlag("mez") && a.TargetType == AbilityTarget.SingleEnemy && a.Kind == AbilityKind.Spell);
        int Mezzed(params MobSpecial[] specials)
        {
            int count = 0;
            for (int i = 0; i < 30; i++)
            {
                CharacterState caster = Player(ClassId.Enchanter, 50);
                caster.LearnAbility(mez.Id, "test");
                CombatEngine e = Engine(caster, i);
                CombatMob target = Custom(e, ClassId.Warrior, 20, specials);
                e.TryUseAbility(mez.Id, target);
                e.Tick(6);
                if (target.IsMezzed) count++;
            }
            return count;
        }
        Check(Mezzed() > 15, $"{mez.Name} holds an ordinary creature");
        Check(Mezzed(MobSpecial.MezImmune) == 0 && Mezzed(MobSpecial.MagicImmune) == 0, "and does nothing to an immune one");

        int Landed(int resist, int targetLevel) => Enumerable.Range(0, 1000).Count(_ => engine.SpellStrength(ResistType.Magic, resist, 20, targetLevel, 0, false, false) > 0);
        int easy = Landed(25, 20), hard = Landed(150, 20), above = Landed(25, 30);
        Check(easy > 800 && hard < 350 && above < 100, $"resists: {easy / 10}% land on an even creature, {hard / 10}% at 150 resist, {above / 10}% ten levels up");
    }

    /// <summary>Every creature of a zone as the game sees it, and one of its casters in a fight.</summary>
    internal static bool RunZone(GameplaySession game, WorldSession world)
    {
        _failures = 0;
        var mobs = game.Combat.Mobs.ToList();
        foreach (var group in mobs.GroupBy(m => (m.Profile.Class, m.Profile.Source)).OrderByDescending(g => g.Count()))
            GD.Print($"MOBCLASS {world.ZoneCode} {group.Key.Class} from {group.Key.Source}: {group.Count()}");
        Check(mobs.Count > 0 && mobs.All(m => m.MaxStamina > 0 && (!m.Profile.IsCaster || m.MaxMana > 0)), $"{mobs.Count} creatures have stamina, and casters have mana");
        foreach (string name in mobs.Where(m => m.Profile.Source == MobClassSource.Inferred).Select(m => m.Name).Distinct()) GD.Print("MOBCLASS inferred " + name);

        game.Character.DebugUnkillable = true;
        var player = world.Player!;
        player.InputEnabled = false;
        var at = player.GlobalPosition + new Vector3(3, 0, 0);
        SpawnedNpc npc = game.SpawnForTest(new NpcDef
        {
            Id = "mobclass_" + Guid.NewGuid().ToString("N"), Name = "a test magician", Kind = NpcKind.Mob, IsAttackable = true, ModelCode = "hum", Level = 20, HeightFeet = 6,
            MaxHp = 100000, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity,
            OffsetX = at.X - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y,
        });
        CombatMob mob = game.Combat.Mobs.Single(m => m.DefId == npc.Id);
        mob.Profile = PetMagician(20);
        for (int i = 0; i < 60 && mob.Pet == null; i++) game.TickForTest(1, 10);
        Check(mob.Pet != null, "a magician calls a pet into the world");
        if (mob.Pet is { } pet)
        {
            int before = game.Content.Npcs.Count;
            Check(game.Content.FindNpc(pet.DefId) is { IsAlive: true }, "the pet stands in the world");
            Check(!game.CaptureWorld("test").Actors.ContainsKey(pet.DefId), "a pet is not saved");
            mob.Aggroed = true;
            game.TickForTest(1, 10);
            Check(pet.Aggroed, "it joins its owner's fight");
            Vector3 stood = default;
            bool still = true, casting = false;
            for (int i = 0; i < 900; i++)
            {
                game.TickForTest(.1f, 1);
                var now = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
                if (mob.Casting != null && casting) still &= now.DistanceTo(stood) < .01f;
                casting = mob.Casting != null;
                stood = now;
            }
            Check(mob.Mana < mob.MaxMana && still, $"it casts standing still ({mob.Mana}/{mob.MaxMana} mana left)");
            game.Combat.DismissMob(mob);
            game.TickForTest(8, 80);
            Check(game.Content.FindNpc(pet.DefId) == null && game.Content.Npcs.Count < before, "the pet leaves with its owner");
        }
        // A beastlord of the Vah Shir has a tiger.
        SpawnedNpc keeper = game.SpawnForTest(new NpcDef
        {
            Id = "mobclass_" + Guid.NewGuid().ToString("N"), Name = "a test beastlord", Kind = NpcKind.Mob, IsAttackable = true, ModelCode = "kem", Level = 53, HeightFeet = 6,
            MaxHp = 100000, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity,
            OffsetX = at.X - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y,
        });
        CombatMob lord = game.Combat.Mobs.Single(m => m.DefId == keeper.Id);
        lord.Profile = MobClassDatabase.Profiles.First(p => p.Name == "Gesha Mraal");
        for (int i = 0; i < 90 && lord.Pet == null; i++) game.TickForTest(1, 10);
        Check(lord.Pet is { Name: "a test beastlord's warder" } tiger && game.Content.FindNpc(tiger.DefId) is { IsAlive: true, Def.ModelCode: "tig" }, $"a beastlord calls a warder ({lord.Pet?.Name}, level {lord.Pet?.Level})");
        game.Combat.DismissMob(lord);
        game.TickForTest(8, 80);
        Leaving(game, world);
        Noticing(game, world);
        GD.Print($"MOBCLASS {world.ZoneCode}: {_failures} failures");
        return _failures == 0;
    }

    /// <summary>Who sits is noticed by weaker creatures too, and from farther away.</summary>
    private static void Noticing(GameplaySession game, WorldSession world)
    {
        var player = world.Player!;
        var home = player.GlobalPosition;
        int level = game.Character.Level;
        game.Character.SetLevel(40);
        bool Attacks(int mobLevel, float meters, bool sits)
        {
            SpawnedNpc npc = game.SpawnForTest(new NpcDef
            {
                Id = "mobclass_" + Guid.NewGuid().ToString("N"), Name = "a test watcher", Kind = NpcKind.Mob, IsAttackable = true, ModelCode = "hum", Level = mobLevel, HeightFeet = 6, AggroRangeMeters = 10,
                MaxHp = 1000, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity,
                OffsetX = home.X + meters - game.Content.OriginX, OffsetZ = home.Z - game.Content.OriginZ, GroundHintY = home.Y,
            });
            CombatMob mob = game.MobOf(npc)!;
            mob.AttacksOnSight = true;
            player.TeleportTo(home);
            player.SetSitting(sits);
            for (int i = 0; i < 5 && !mob.Aggroed; i++) game.TickForTest(.1f, 1);
            bool attacks = mob.Aggroed;
            player.SetSitting(false);
            game.Combat.DismissMob(mob);
            game.TickForTest(.2f, 2);
            return attacks;
        }
        Check(!Attacks(20, 5, false) && Attacks(20, 5, true), "a creature far below the player's level leaves them alone until they sit");
        Check(Attacks(40, 9, false) && !Attacks(40, 11.5f, false) && Attacks(40, 11.5f, true), "an equal one notices whoever sits from farther away");
        Check(!Attacks(40, 14, true), "but not from everywhere");
        game.Character.SetLevel(level);
        player.TeleportTo(home);
    }

    /// <summary>A creature gates out of a fight in the world, comes back, heals and hides.</summary>
    private static void Leaving(GameplaySession game, WorldSession world)
    {
        int open = Expansions.Open;
        Expansions.Set(Expansions.Kunark);
        var player = world.Player!;
        var home = player.GlobalPosition;
        SpawnedNpc npc = game.SpawnForTest(new NpcDef
        {
            Id = "mobclass_" + Guid.NewGuid().ToString("N"), Name = "a test cleric", Kind = NpcKind.Mob, IsAttackable = true, ModelCode = "hum", Level = 40, HeightFeet = 6,
            MaxHp = 1000, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity,
            OffsetX = home.X - game.Content.OriginX, OffsetZ = home.Z - game.Content.OriginZ, GroundHintY = home.Y,
        });
        CombatMob mob = game.MobOf(npc)!;
        mob.Profile = MobClassDatabase.Find(0, "nowhere", "a test cleric", 40);
        Vector3 Now() => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        var post = Now();
        game.Combat.Anger(mob, 50);
        game.TickForTest(.2f, 2);
        // It has followed the player this far.
        var away = post + new Vector3(45, 0, 0);
        game.PlaceForTest(npc, away);
        player.TeleportTo(away + new Vector3(4, 1, 0));
        mob.Hp = 180;
        bool gated = false;
        for (int i = 0; i < 300 && !gated; i++) { game.TickForTest(.1f, 1); gated = Now().DistanceTo(post) < 2f; }
        Check(gated && mob.Hp >= 400 && mob.Aggroed, $"it gates to its post and is stronger there ({mob.Hp}/1000), and still hates the player");
        for (int i = 0; i < 100 && Now().DistanceTo(post) < 8f; i++) game.TickForTest(.1f, 1);
        Check(Now().DistanceTo(post) >= 8f, "then it comes back for more");
        game.Combat.Forget(mob);
        int hp = mob.Hp;
        game.TickForTest(20, 200);
        Check(!mob.Aggroed && mob.Hp > hp, $"it heals once the fight is over ({hp} to {mob.Hp})");

        ActiveEffect Lasting() => new() { Id = "test", Name = "Test", DurationSeconds = 600, RemainingSeconds = 600 };
        game.SelectTarget(npc);
        var veil = Lasting();
        veil.IsInvisible = true;
        mob.Effects.Add(veil);
        game.TickForTest(.2f, 2);
        game.SelectTarget(npc);
        Check(npc.Unseen && game.Target != npc, "nobody can see or target an invisible creature");
        var sight = Lasting();
        sight.SeesInvisible = true;
        game.Character.AddEffect(sight);
        game.TickForTest(.2f, 2);
        game.SelectTarget(npc);
        Check(!npc.Unseen && game.Target == npc, "except who sees the invisible");
        game.Character.RemoveEffect(sight.Id);
        Expansions.Set(open);
        game.Combat.DismissMob(mob);
    }
}

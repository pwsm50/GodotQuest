using System.Globalization;
using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Focus items of every class: each is worn, the spell cast, and the result compared with the same cast without it.
/// CAMP_CHECK_FOCUS_ONLY=1, or a file to write which focus fits which spell to. The part between players is in OnlineChecks.</summary>
internal static class FocusChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"FOCUS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    internal static bool Rules(string file = "1")
    {
        _failures = 0;
        int before = Expansions.Open;
        try
        {
            Expansions.Set(Expansions.PlanesOfPower);
            Pets();
            PetLife();
            Catalog(file);
            Damage();
            Helping();
            Casting();
            Hate();
        }
        catch (Exception e) { Check(false, e.ToString()); }
        finally { Expansions.Set(before); }
        GD.Print($"FOCUS rules: {_failures} failures");
        return _failures == 0;
    }

    // ------------------------------------------------------------------------------------------------ helpers

    private static CharacterState Who(ClassId cls, int level, ItemDef? wears = null)
    {
        RaceId race = Enum.GetValues<RaceId>().OrderBy(r => r != RaceId.Human)
            .First(r => CharacterCreationRules.GetAvailableDeities(r, cls).Count > 0 && (wears?.Races == null || wears.Races.Contains(r)));
        var draft = new CharacterDraft { Name = "Tester", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var who = new CharacterState(draft);
        who.SetLevel(level);
        foreach (AbilityDef a in AbilityDatabase.ForClass(cls)) who.LearnAbility(a.Id);
        foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) who.Unequip(slot);
        SkillDatabase.SetAllSkillsToCap(who);
        foreach (string skill in who.Skills.Keys.ToList()) who.SetSkill(skill, 300);
        if (wears != null && !who.Equip(wears.Id)) Check(false, $"a {cls} of level {level} can wear {wears.Name}: {who.CannotEquip(wears, wears.Slot)}");
        who.RestoreAll();
        return who;
    }

    private static ItemDef Item(int number) => ItemDatabase.Get(DroppedItems.FindId(number)!)!;

    /// <summary>The first thing that a class can wear with a focus of this name.</summary>
    private static ItemDef With(string focus, ClassId cls)
        => ItemDatabase.All.First(i => i.FocusSpell != 0 && ItemSpells.Get(i.FocusSpell)!.Name == focus && i.Slots.Any() && i.AllowsClass(cls.ToString().ToUpperInvariant()) && i.Deities == 0);

    private static AbilityDef Spell(ClassId cls, string name)
        => AbilityDatabase.All.First(a => a.IsSpell && a.Spell?.Name == name && a.Id.StartsWith(cls.ToString(), StringComparison.OrdinalIgnoreCase));

    private static bool Cast(CombatEngine engine, AbilityDef spell, CombatMob? mob = null)
    {
        for (int tries = 0; tries < 60; tries++)
        {
            engine.Player.RestoreMana(20000);
            if (engine.TryUseAbility(spell.Id, mob)) break;
            engine.Tick(1f);
            if (tries == 59) return false;
        }
        for (int i = 0; i < 600 && engine.IsCasting; i++) engine.Tick(.1f);
        return true;
    }

    /// <summary>Casts it many times and gives the lowest, the highest and the average result.</summary>
    private static (int Low, int High, double Mean) Many(CombatEngine engine, AbilityDef spell, CombatMob? mob, Action reset, Func<int> result, int times = 60)
    {
        var all = new List<int>();
        for (int i = 0; i < times; i++)
        {
            reset();
            if (!Cast(engine, spell, mob)) { Check(false, $"{spell.Name} can be cast"); break; }
            all.Add(result());
        }
        return all.Count == 0 ? default : (all.Min(), all.Max(), all.Average());
    }

    /// <summary>It stands there and strikes nobody, so it breaks off no spell.</summary>
    private static void Still(CombatMob mob)
    {
        mob.Effects.Clear();
        mob.Effects.Add(new ActiveEffect { Id = "test_still", Name = "Still", IsStun = true, IsDebuff = true, DurationSeconds = 1e6f, RemainingSeconds = 1e6f });
    }

    private static CombatMob Foe(CombatEngine engine, int level = 40)
    {
        CombatMob mob = MobClassChecks.Custom(engine, ClassId.Warrior, level);
        mob.Hp = mob.MaxHp = 10_000_000;
        engine.SetTarget(mob);
        Still(mob);
        return mob;
    }

    // ------------------------------------------------------------------------------------------------ pets

    private static PetState? Summon(CharacterState who, AbilityDef spell, bool takeOff = false)
    {
        CombatEngine engine = MobClassChecks.Engine(who);
        if (!Cast(engine, spell)) return null;
        if (takeOff) foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) who.Unequip(slot);
        engine.Tick(.1f);
        return engine.Pet;
    }

    private static void Pets()
    {
        foreach (ClassId cls in Enum.GetValues<ClassId>())
        {
            var calls = AbilityDatabase.All.Where(a => a.IsSpell && a.IsPetSummon && a.Spell != null && ClassSpells.Pet(a.PetTemplateId) != null && a.Id.StartsWith(cls.ToString(), StringComparison.OrdinalIgnoreCase)).ToList();
            if (calls.Count == 0) continue;
            var plain = calls.ToDictionary(c => c, c => Summon(Who(cls, 65), c));
            Check(plain.Values.All(p => p != null), $"a {cls} calls {calls.Count} pets");
            foreach (var group in PetFocus.All.Where(f => f.Classes.Contains(cls)))
            {
                ItemDef item = Item(group.Item);
                var stronger = new List<string>();
                bool right = true;
                foreach (AbilityDef call in calls)
                {
                    PetState bare = plain[call]!, pet = Summon(Who(cls, 65, item), call, takeOff: true)!;
                    string type = call.PetTemplateId[(call.PetTemplateId.IndexOf(':') + 1)..];
                    bool fits = group.Fits(Who(cls, 65), type, bare.Level);
                    var (min, max) = fits ? (group.Min, group.MaxFor(type)) : (0, 0);
                    bool ok = pet.Level == bare.Level + (fits ? group.Level : 0) && pet.MaxHp == bare.MaxHp + (fits ? bare.MaxHp * group.HpPercent / 100 : 0) && pet.Hp == pet.MaxHp
                        && pet.DamageMin == bare.DamageMin + min && pet.DamageMax == bare.DamageMax + max
                        && pet.Armor == bare.Armor + (fits ? group.Armor + group.Level * 3 : 0) && pet.FocusAttack == (fits ? group.Attack : 0);
                    right &= ok;
                    if (!ok) Check(false, $"{call.Name} with {item.Name}: level {bare.Level} to {pet.Level}, health {bare.MaxHp} to {pet.MaxHp}, blows {bare.DamageMin}-{bare.DamageMax} to {pet.DamageMin}-{pet.DamageMax}, armor {bare.Armor} to {pet.Armor}");
                    if (fits) stronger.Add($"{call.Name} {bare.Level}>{pet.Level}, {bare.MaxHp}>{pet.MaxHp} hp, {bare.DamageMin}-{bare.DamageMax}>{pet.DamageMin}-{pet.DamageMax}");
                }
                Check(right && stronger.Count > 0, $"{item.Name} ({cls}): {string.Join("; ", stronger)}");
            }
        }
    }

    private static void PetLife()
    {
        ItemDef staff = Item(11567), symbol = Item(20508);
        AbilityDef call = Spell(ClassId.Magician, "Greater Conjuration: Earth");
        PetState bare = Summon(Who(ClassId.Magician, 65), call)!;

        CharacterState mage = Who(ClassId.Magician, 65);
        if (mage.Inventory.Store(staff.Id, 1, 0) > 0) Check(false, "the bag has room");
        Check(Summon(mage, call)!.Level == bare.Level, $"{staff.Name} in the bag does nothing for {call.Name}");
        CombatEngine engine = MobClassChecks.Engine(Who(ClassId.Magician, 65));
        Cast(engine, call);
        engine.Player.Equip(staff.Id);
        engine.Tick(1f);
        Check(engine.Pet!.Level == bare.Level, "nor does it for a pet that is there already");
        Check(!Who(ClassId.Magician, 64).Equip(symbol.Id), $"{symbol.Name} waits for level 65");

        PetState strong = Summon(Who(ClassId.Magician, 65, symbol), call)!;
        PetState kept = JsonSerializer.Deserialize<PetState>(JsonSerializer.Serialize(strong))!;
        Check((kept.Level, kept.MaxHp, kept.Hp, kept.DamageMin, kept.DamageMax, kept.Armor, kept.FocusAttack) == (strong.Level, strong.MaxHp, strong.Hp, strong.DamageMin, strong.DamageMax, strong.Armor, strong.FocusAttack), "the save keeps what the item gave");

        // Whether it really hits harder and bears more.
        double Dealt(ItemDef? item, out double taken)
        {
            CombatEngine fight = MobClassChecks.Engine(Who(ClassId.Magician, 65, item));
            Cast(fight, call);
            CombatMob mob = Foe(fight, 45);
            mob.Effects.Clear();
            (mob.DamageMin, mob.DamageMax) = (60, 120);
            PetState pet = fight.Pet!;
            pet.Stand(mob.X, mob.Y, mob.Z);
            fight.OrderPet(PetCommand.Attack, mob);
            double lost = 0;
            fight.PetHurt += p => { lost += p.MaxHp - p.Hp; p.Hp = p.MaxHp; };
            for (int i = 0; i < 6000; i++) { fight.Tick(.5f); pet.Stand(mob.X, mob.Y, mob.Z); }
            taken = lost;
            return mob.MaxHp - mob.Hp;
        }
        double usual = Dealt(null, out double hurt), more = Dealt(symbol, out double less);
        Check(more > usual * 1.1 && less < hurt, $"in 50 minutes the pet with {symbol.Name} does {more / usual:0.00} times the damage and takes {less / hurt:0.00} times as much");
        var card = PetFocus.About(symbol.EqNumber);
        Check(card is { } c && c.Detail.Contains("30% health"), $"the card says: {card?.What}. {card?.Detail}");
    }

    // ------------------------------------------------------------------------------------------------ which focus fits which spell

    private static void Catalog(string file)
    {
        var spells = AbilityDatabase.All.Where(a => a is { IsSpell: true, IsAlternate: false, Spell: not null }).ToList();
        var items = ItemDatabase.All.Where(i => i.FocusSpell != 0 && i.Slots.Any()).ToList();
        int[] kinds = [124, 125, 127, 128, 129, 130, 131, 132];
        var useless = new List<string>();
        using StreamWriter? table = file == "1" ? null : new StreamWriter(file);
        foreach (var group in items.GroupBy(i => i.FocusSpell))
        {
            MobSpell focus = ItemSpells.Get(group.Key)!;
            int kind = focus.Effects.Select(e => e.Kind).FirstOrDefault(kinds.Contains);
            if (kind == 0) { useless.Add($"{focus.Name} ({string.Join(",", focus.Effects.Select(e => e.Kind))})"); continue; }
            var fitting = spells.Where(s => CombatEngine.Allows(focus, s, 65, kind)).ToList();
            foreach (AbilityDef s in table == null ? [] : fitting) table!.WriteLine(FormattableString.Invariant($"{focus.Id}\t{kind}\t{s.Spell!.Id}\t{s.Level}"));
            foreach (ItemDef item in group)
                if (!fitting.Any(s => item.AllowsClass(s.Id[..s.Id.IndexOf('_')].ToUpperInvariant()))) useless.Add($"{item.Name} ({focus.Name})");
        }
        Check(true, $"{items.Count} items with {items.Select(i => i.FocusSpell).Distinct().Count()} focus effects; without a use for anybody who can wear them: {string.Join(", ", useless)}");
    }

    // ------------------------------------------------------------------------------------------------ casts

    private static void Damage()
    {
        AbilityDef comet = Spell(ClassId.Wizard, "Ice Comet"), around = Spell(ClassId.Wizard, "Jyll's Wave of Heat");
        ItemDef stronger = With("Improved Damage III", ClassId.Wizard);
        (int Low, int High, double Mean) Hits(ClassId cls, AbilityDef spell, ItemDef? item)
        {
            CombatEngine engine = MobClassChecks.Engine(Who(cls, 60, item));
            CombatMob mob = Foe(engine);
            return Many(engine, spell, mob, () => mob.Hp = mob.MaxHp, () => mob.MaxHp - mob.Hp);
        }
        var (plain, with) = (Hits(ClassId.Wizard, comet, null), Hits(ClassId.Wizard, comet, stronger));
        Check(plain.Low == plain.High && with.Low > plain.High && with.High <= plain.High * 1.2 + 1 && with.High > plain.High * 1.15, $"{comet.Name} does {plain.Low}, and {with.Low} to {with.High} with {stronger.Name}");
        plain = Hits(ClassId.Wizard, around, null); with = Hits(ClassId.Wizard, around, stronger);
        Check(plain == with && plain.Low > 0, $"which does nothing for an area spell, {around.Name}: {plain.Low} and {with.High}");

        // Damage over time, from what the creature really loses.
        AbilityDef boil = Spell(ClassId.Necromancer, "Envenomed Bolt");
        ItemDef burning = ItemDatabase.All.First(i => i.FocusSpell != 0 && i.AllowsClass("NECROMANCER") && i.Deities == 0 && i.Slots.Any() && ItemSpells.Get(i.FocusSpell) is { } f && f.Effects[0].Kind == 124 && f.Name.StartsWith("Burning Affliction") && CombatEngine.Allows(f, boil, 60, 124));
        (int, int, double) Ticks(ItemDef? item)
        {
            CombatEngine engine = MobClassChecks.Engine(Who(ClassId.Necromancer, 60, item));
            CombatMob mob = Foe(engine);
            return Many(engine, boil, mob, () => { Still(mob); mob.Hp = mob.MaxHp; }, () => { engine.Tick(6f); engine.Tick(6f); return mob.MaxHp - mob.Hp; }, 30);
        }
        var (_, _, slow) = Ticks(null);
        var (_, _, fast) = Ticks(burning);
        Check(fast > slow * 1.03, $"{boil.Name} takes {slow:0} in twelve seconds, and {fast:0} with {burning.Name} ({ItemSpells.Get(burning.FocusSpell)!.Name})");
    }

    private static void Helping()
    {
        AbilityDef light = Spell(ClassId.Cleric, "Superior Healing"), courage = Spell(ClassId.Cleric, "Symbol of Naltron");
        ItemDef healing = ItemDatabase.All.First(i => i.FocusSpell != 0 && i.AllowsClass("CLERIC") && i.Deities == 0 && i.Slots.Any() && ItemSpells.Get(i.FocusSpell) is { } f && f.Effects[0].Kind == 125 && CombatEngine.Allows(f, light, 60, 125));
        ItemDef longer = ItemDatabase.All.First(i => i.FocusSpell != 0 && i.AllowsClass("CLERIC") && i.Deities == 0 && i.Slots.Any() && ItemSpells.Get(i.FocusSpell) is { } f && f.Effects[0].Kind == 128 && CombatEngine.Allows(f, courage, 60, 128));
        int most = ItemSpells.Get(healing.FocusSpell)!.Effects[0].Base, stretch = ItemSpells.Get(longer.FocusSpell)!.Effects[0].Base;
        foreach (string whom in new[] { "the caster", "a friend", "a friend's pet" })
        {
            (CombatEngine Healer, Func<int> Hp, Action Hurt, Func<float> Lasts) Scene(ItemDef? item)
            {
                var healer = MobClassChecks.Engine(Who(ClassId.Cleric, 60, item));
                // The friend's own things and level must not matter.
                var friend = MobClassChecks.Engine(Who(ClassId.Magician, 60));
                PetState pet = PetChecks.Pet(friend, "SumEarthR14");
                pet.MaxHp = 5000;
                if (whom != "the caster") healer.AllyTarget = friend;
                healer.AllyPet = whom == "a friend's pet";
                CharacterState target = whom == "the caster" ? healer.Player : friend.Player;
                target.AddEffect(new ActiveEffect { Id = "test_hp", Name = "Big", MaxHpModifier = 5000, DurationSeconds = 90000, RemainingSeconds = 90000 });
                return whom == "a friend's pet" ? (healer, () => pet.Hp, () => pet.Hp = 1, () => pet.Effects.Find(e => e.Name == courage.Name)?.DurationSeconds ?? 0f)
                    : (healer, () => target.Hp, () => target.SetHp(1), () => target.ActiveEffects.FirstOrDefault(e => e.Name == courage.Name)?.DurationSeconds ?? 0f);
            }
            (int Low, int High, double Mean) Heals(ItemDef? item) { var s = Scene(item); return Many(s.Healer, light, null, s.Hurt, s.Hp, 40); }
            var (plain, with) = (Heals(null), Heals(healing));
            Check(with.Mean > plain.Mean * (1 + most / 400.0) && with.High <= plain.High * (1 + most / 100.0) + 5, $"{light.Name} heals {whom} by {plain.Mean:0}, and by {with.Low} to {with.High} with {healing.Name} (up to {most}%)");
            var (a, b) = (Scene(null), Scene(longer));
            Cast(a.Healer, courage); Cast(b.Healer, courage);
            Check(a.Lasts() > 0 && Math.Abs(b.Lasts() / a.Lasts() - 1 - stretch / 100f) < .01f, $"{courage.Name} on {whom} lasts {a.Lasts():0} s, and {b.Lasts():0} s with {longer.Name} ({stretch}%)");
        }
    }

    private static void Casting()
    {
        // Slows are afflictions without damage, and the focus items for afflictions quicken them as well.
        AbilityDef slow = Spell(ClassId.Enchanter, "Shiftless Deeds"), comet = Spell(ClassId.Wizard, "Ice Comet");
        ItemDef Any(ClassId cls, int kind, AbilityDef spell, string name = "") => ItemDatabase.All.First(i => i.FocusSpell != 0 && i.AllowsClass(cls.ToString().ToUpperInvariant()) && i.Deities == 0 && i.Slots.Any() && !i.IsTwoHanded
            && ItemSpells.Get(i.FocusSpell) is { } f && f.Effects[0].Kind == kind && f.Name.StartsWith(name) && CombatEngine.Allows(f, spell, 60, kind));
        float Seconds(ClassId cls, AbilityDef spell, ItemDef? item)
        {
            CombatEngine engine = MobClassChecks.Engine(Who(cls, 60, item));
            CombatMob mob = Foe(engine);
            for (int i = 0; i < 50 && !engine.TryUseAbility(spell.Id, mob); i++) { engine.Tick(2f); engine.Player.RestoreMana(9999); }
            return engine.CastTotal;
        }
        foreach (var (cls, spell, name) in new[] { (ClassId.Enchanter, slow, "Affliction Haste"), (ClassId.Wizard, comet, "") })
        {
            ItemDef quick = Any(cls, 127, spell, name);
            int percent = ItemSpells.Get(quick.FocusSpell)!.Effects[0].Base;
            float usual = Seconds(cls, spell, null), faster = Seconds(cls, spell, quick);
            Check(usual > 0 && Math.Abs(faster - usual * (1 - percent / 100f)) < .02f, $"{spell.Name} takes {usual:0.00} s, and {faster:0.00} s with {quick.Name} ({ItemSpells.Get(quick.FocusSpell)!.Name}, {percent}%)");
        }
        foreach (var (cls, spell, name) in new[] { (ClassId.Enchanter, slow, "Affliction Efficiency"), (ClassId.Wizard, comet, "") })
        {
            ItemDef cheap = Any(cls, 132, spell, name);
            int percent = ItemSpells.Get(cheap.FocusSpell)!.Effects[0].Base;
            (int Low, int High, double) Costs(ItemDef? item)
            {
                CombatEngine engine = MobClassChecks.Engine(Who(cls, 60, item));
                CombatMob mob = Foe(engine);
                var all = new List<int>();
                for (int i = 0; i < 400 && all.Count < 60; i++)
                {
                    engine.Player.RestoreMana(20000);
                    int had = engine.Player.Mana;
                    if (engine.TryUseAbility(spell.Id, mob)) all.Add(had - engine.Player.Mana);
                    for (int t = 0; t < 40; t++) engine.Tick(.5f);
                }
                return (all.Min(), all.Max(), all.Average());
            }
            var (usual, less) = (Costs(null), Costs(cheap));
            Check(less.Low < usual.Low && less.Low >= usual.Low * (1 - percent / 100f) - 1 && less.High < usual.High, $"{spell.Name} costs {usual.Low}, and {less.Low} to {less.High} with {cheap.Name} ({ItemSpells.Get(cheap.FocusSpell)!.Name}, up to {percent}%)");
        }
        // Range: just out of reach without the item.
        ItemDef far = Any(ClassId.Wizard, 129, comet);
        bool Reaches(ItemDef? item)
        {
            CombatEngine engine = MobClassChecks.Engine(Who(ClassId.Wizard, 60, item));
            CombatMob mob = Foe(engine);
            mob.Z = comet.Spell!.RangeMeters * 1.07f + mob.BodyRadius;
            for (int i = 0; i < 6 && mob.Hp == mob.MaxHp; i++) { engine.Player.RestoreMana(9999); engine.TryUseAbility(comet.Id, mob); for (int t = 0; t < 150; t++) { engine.Tick(.1f); mob.Z = comet.Spell.RangeMeters * 1.07f + mob.BodyRadius; } }
            return mob.Hp < mob.MaxHp;
        }
        Check(!Reaches(null) && Reaches(far), $"{comet.Name} reaches 7% farther only with {far.Name} ({ItemSpells.Get(far.FocusSpell)!.Effects[0].Base}%)");
    }

    private static void Hate()
    {
        ItemDef shield = ItemDatabase.All.First(i => i.Name == "Shield of Strife" && i.FocusSpell != 0);
        float Angers(ClassId cls, ItemDef wears, bool focus, string ability)
        {
            CharacterState who = Who(cls, 65, wears);
            CombatEngine engine = MobClassChecks.Engine(who, 11);
            CombatMob mob = Foe(engine);
            int known = wears.FocusSpell;
            float hate = 0;
            int damage = 0;
            try
            {
                if (!focus) wears.FocusSpell = 0;
                for (int i = 0; i < 80; i++)
                {
                    mob.Hp = mob.MaxHp;
                    Still(mob);
                    mob.Threat.Clear();
                    who.RestoreMana(9999);
                    engine.TryUseAbility(ability, mob);
                    for (int t = 0; t < 600 && engine.IsCasting; t++) engine.Tick(.1f);
                    hate += mob.Threat.GetValueOrDefault(engine);
                    damage += mob.MaxHp - mob.Hp;
                    engine.Tick(12f);
                }
            }
            finally { wears.FocusSpell = known; }
            return damage > 0 ? hate / damage : hate;
        }
        string bash = AbilityDatabase.All.First(a => a.Name == "Bash" && a.Id.StartsWith("paladin")).Id;
        float plain = Angers(ClassId.Paladin, shield, false, bash), more = Angers(ClassId.Paladin, shield, true, bash);
        Check(more > plain * 1.15f && more < plain * 1.7f, FormattableString.Invariant($"a bash with {shield.Name} angers {plain:0.00} per damage without its focus and {more:0.00} with it"));
        ItemDef calm = ItemDatabase.All.First(i => i.FocusSpell != 0 && ItemSpells.Get(i.FocusSpell)!.Name == "Innoruuk's Sarcasm" && i.Slots.Any());
        var (poisoner, venom) = Enum.GetValues<ClassId>().Where(c => calm.AllowsClass(c.ToString().ToUpperInvariant())).SelectMany(c => AbilityDatabase.All
            .Where(a => a.IsSpell && a.Id.StartsWith(c.ToString(), StringComparison.OrdinalIgnoreCase) && a.TargetType == AbilityTarget.SingleEnemy && CombatEngine.Allows(ItemSpells.Get(calm.FocusSpell)!, a, 65, 130)).Select(a => (c, a))).First();
        plain = Angers(poisoner, calm, false, venom.Id); more = Angers(poisoner, calm, true, venom.Id);
        Check(plain > 0 && more < plain * .95f, FormattableString.Invariant($"{venom.Name} angers {plain:0.00}, and {more:0.00} with {calm.Name}"));
    }
}

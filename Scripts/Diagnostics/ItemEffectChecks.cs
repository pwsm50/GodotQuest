using System.Text.Json;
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
/// Clicks, procs, poisons and worn effects. CAMP_CHECK_ITEMFX_ONLY=1 checks the rules without a world, "texts" only that every effect says what it does,
/// any zone code also checks travel, illusions and levitation in that zone.
/// </summary>
internal static class ItemEffectChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"ITEMFX {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }


    /// <summary>The item in the pack, new unless some charges are already spent.</summary>
    private static ItemUse Give(CharacterState player, string id, int count = 1, int used = 0)
    {
        Inventory pack = player.Inventory;
        if (pack.Store(id, count, used) > 0) throw new InvalidOperationException("no room for " + id);
        int index = Array.FindLastIndex(pack.Root.Slots, s => s?.Id == id);
        return ItemUse.Carried(pack, pack.Root, index)!;
    }

    private static int Held(CharacterState player, string id) => player.Inventory.Root.Slots.Where(s => s?.Id == id).Sum(s => s!.Count);

    private static void Finish(CombatEngine engine)
    {
        for (int i = 0; i < 400 && engine.IsCasting; i++) engine.Tick(.1f);
        // Items without a cast time wait a moment before the next one.
        engine.Tick(.3f);
    }

    private static List<string> Listen(CombatEngine engine)
    {
        var said = new List<string>();
        engine.Message += said.Add;
        return said;
    }

    internal static bool RunGear() => RaidGearChecks.Rules(Check);

    internal static bool RunTexts()
    {
        _failures = 0;
        EffectTextChecks.Rules(Check);
        AbilitySearchChecks.Rules(Check);
        return _failures == 0;
    }

    internal static bool RunRules()
    {
        _failures = 0;
        Catalog();
        Data();
        Clicks();
        Rare();
        Charges();
        Procs();
        Worn();
        Hiding();
        RaidGearChecks.Rules(Check);
        EffectTextChecks.Rules(Check);
        AbilitySearchChecks.Rules(Check);
        GD.Print($"ITEMFX rules: {_failures} failures");
        return _failures == 0;
    }

    private static void Data()
    {
        var all = ItemDatabase.All.ToList();
        int clicks = all.Count(i => i.Click != null), procs = all.Count(i => i.Proc != null), worn = all.Count(i => i.Worn != null);
        Check(clicks >= 100 && procs > 50 && worn > 10, $"{clicks} items cast when used, {procs} have a proc, {worn} have a worn effect");
        var unknown = all.Where(i => i.Click is { } c && ItemSpells.Get(c.SpellId) == null || i.Proc is { } p && ItemSpells.Get(p.SpellId) == null || i.Worn is { } w && ItemSpells.Get(w.SpellId) == null);
        Check(!unknown.Any(), "every effect has its spell");
        Check(all.Where(i => i.IsUsable).All(i => i.StackLimit <= 1 || i.ChargesLeft(0) == 1), "stacks hold one charge an item");

        // Every item that can be used does something the player can see or read.
        var silent = new List<string>();
        // The ones that say that they do nothing yet are listed in docs/reference/item-catalog.md.
        foreach (ItemDef item in all.Where(i => i.Click != null).DistinctBy(i => (i.Click!.SpellId, i.InWorld ? i.Id : "")))
        {
            CharacterState player = MobClassChecks.Player(ClassId.Bard, 50);
            player.DebugUnkillable = true;
            CombatEngine engine = Engine(player);
            CombatMob mob = Custom(engine, ClassId.Warrior, 30);
            engine.SetTarget(mob);
            int seen = 0;
            engine.PlayerTeleported += _ => seen++;
            engine.PlayerGated += () => seen++;
            engine.CorpseSought += () => seen++;
            engine.ItemIdentified += () => seen++;
            engine.CorpseRaised += _ => seen++;
            engine.PlayerBound += () => seen++;
            engine.WorldTouched += _ => seen++;
            engine.PlayerShadowStepped += () => seen++;
            engine.ItemSummoned += _ => seen++;
            engine.Befriended += (_, _) => seen++;
            engine.Message += text => { if (!text.EndsWith("begins to glow.")) seen++; };
            player.TakeDamage(100);
            player.RestoreEndurance(-20);
            foreach (string ill in new[] { "blind", "poison", "disease", "curse" })
                player.AddEffect(new ActiveEffect { Id = ill, Name = ill, IsDebuff = true, DurationSeconds = 60f, RemainingSeconds = 60f, IsBlind = ill == "blind", PoisonCounters = ill == "poison" ? 1 : 0, DiseaseCounters = ill == "disease" ? 1 : 0, CurseCounters = ill == "curse" ? 1 : 0 });
            int hp = player.Hp, effects = player.ActiveEffects.Count, enemy = mob.Hp, endurance = player.Endurance;
            bool started = engine.TryUseItem(new ItemUse(item, true, () => -1, () => { }));
            Finish(engine);
            if (seen == 0 && player.Hp <= hp && player.Endurance == endurance && player.ActiveEffects.Count == effects && mob.Hp == enemy && mob.Effects.Count == 0 && engine.Pet == null || !started && seen == 0) silent.Add(item.Name);
        }
        Check(silent.Count == 0, $"no item is used without a result ({string.Join(", ", silent.Take(8))})");
    }

    private static void Catalog()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var all = ItemDatabase.All;
        Check(all.Count > 26000 && all.Count(i => i.InWorld) is > 10000 and < 14000, $"{all.Count} items, {all.Count(i => i.InWorld)} of them in the world, loaded in {clock.ElapsedMilliseconds} ms");
        Check(all.Where(i => i.EqNumber > 0 && !i.Id.EndsWith("_2")).GroupBy(i => i.EqNumber).All(g => g.Count() == 1), "every EverQuest number is one item");
        Check(all.All(i => i.EqNumber == 0 || DroppedItems.FindId(i.EqNumber) != null) && DroppedItems.FindId(-1) == null, "and is found by it");
        Check(all.All(i => i.FocusSpell == 0 || ItemSpells.Get(i.FocusSpell) != null), $"{all.Count(i => i.FocusSpell != 0)} items have a focus with a known spell");
        var procs = ItemSpells.All.Values.SelectMany(s => s.Effects.Where(e => e.Kind == 85)).Select(e => e.Base).Distinct().Where(id => CombatEngine.ProcSpell(id) == null);
        Check(!procs.Any(), $"every spell that adds a proc knows its proc ({string.Join(", ", procs)})");

        // Levels.
        CharacterState player = MobClassChecks.Player(ClassId.Warrior, 49);
        ItemDef late = all.First(i => i.LevelRequirement > 50 && i.AllowsClass("WARRIOR") && i.Slot == EquipSlot.Chest && i.Kind == ItemKind.Armor);
        Check(!player.Equip(late.Id) && player.CannotEquip(late, EquipSlot.Chest) is { } why && why.Contains("50"), $"{late.Name} waits for level 50");
        player.SetLevel(50);
        Check(player.Equip(late.Id), "which is enough for items of later expansions");
        ItemDef young = all.First(i => i.RecommendedLevel == 50 && i.LevelRequirement <= 20 && i.AllowsClass("WARRIOR") && i.Kind == ItemKind.Armor && i.Ac >= 10 && i.Slot == EquipSlot.Chest);
        player = MobClassChecks.Player(ClassId.Warrior, 25);
        player.Unequip(EquipSlot.Chest);
        int bare = player.ArmorClass;
        player.Equip(young.Id);
        Check(player.ArmorClass - bare == player.Scaled(young, young.Ac) && player.Scaled(young, 10) == 5, $"at half the recommended level {young.Name} gives half its armor");

        // Focus effects.
        player = MobClassChecks.Player(ClassId.Wizard, 50);
        CombatEngine engine = Engine(player);
        CombatMob mob = Custom(engine, ClassId.Warrior, 40);
        ItemDef Focused(int kind) => all.First(i => i.FocusSpell != 0 && i.Slots.Any() && i.AllowsClass("WIZARD") && !i.IsTwoHanded &&
            ItemSpells.Get(i.FocusSpell)!.Has(kind) && AbilityDatabase.Get("wizard_shock_of_frost") is { } a && CombatEngine.Allows(ItemSpells.Get(i.FocusSpell)!, a));
        AbilityDef shock = AbilityDatabase.Get("wizard_shock_of_frost")!;
        ItemDef quick = Focused(127);
        player.LearnAbility(shock.Id);
        foreach (string skill in player.Skills.Keys.ToList()) player.SetSkill(skill, 250);
        engine.SetTarget(mob);
        float CastTime()
        {
            for (int i = 0; i < 40; i++)
            {
                if (engine.TryUseAbility(shock.Id, mob)) break;
                engine.Tick(2f);
                player.RestoreMana(5000);
            }
            float seconds = engine.CastTotal;
            for (int i = 0; i < 200 && engine.IsCasting; i++) engine.Tick(.1f);
            return seconds;
        }
        foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) player.Unequip(slot);
        float slow = CastTime();
        Check(player.Equip(quick.Id), $"a wizard wears {quick.Name}");
        Check(CastTime() < slow - .01f && slow > 0f, $"and casts {shock.Name} faster than in {slow:0.0} s");
        Check(!CombatEngine.Allows(ItemSpells.Get(quick.FocusSpell)!, new AbilityDef { Kind = AbilityKind.Spell, Level = 200, CastTimeSeconds = 9f, DamageMax = 1, TargetType = AbilityTarget.SingleEnemy }), "but not spells above the level of the focus");

        // Bane damage and spells that others put on a weapon.
        ItemDef bane = all.First(i => i.Bane is { Race: 0, Body: 3 });
        var undead = new CombatMob { Id = 1, Name = "a skeleton" };
        Check(CombatEngine.IsBane(bane, undead) && !CombatEngine.IsBane(bane, new CombatMob { Id = 2, Name = "an orc pawn" }), $"{bane.Name} is made for the undead");
        foreach (int race in new[] { 39, 51, 60, 202, 206, 208, 215, 217, 220, 230, 232, 236, 257 })
        {
            ItemDef made = all.First(i => i.Bane.Race == race);
            var prey = MobClassDatabase.Profiles.Where(p => p.Race == race).Select(p => new CombatMob { Id = 1, Name = p.Name, Profile = p }).ToList();
            var other = new CombatMob { Id = 2, Name = "an orc pawn", Profile = new MobProfile { Race = 54, BodyType = 1 } };
            Check(prey.Count > 0 && prey.All(m => CombatEngine.IsBane(made, m)) && !CombatEngine.IsBane(made, other), $"{made.Name} is made for {DroppedItems.BaneTarget(made.Bane.Race, made.Bane.Body)}, such as {prey.FirstOrDefault()?.Name}");
        }
        Check(all.All(i => i.Bane.Amount == 0 || DroppedItems.BaneTarget(i.Bane.Race, i.Bane.Body) != "one kind of creature"), "every bane weapon says what it is made for");
        player = MobClassChecks.Player(ClassId.Rogue, 50);
        engine = Engine(player);
        ItemDef coat = all.First(i => i.Click is { } c && !i.InWorld && ItemSpells.Get(c.SpellId)!.Has(85) && i.AllowsClass("ROGUE") && ItemDatabase.ClassFits(c.Classes, "ROGUE") && c.Rule != ItemClickRule.Worn);
        engine.TryUseItem(Give(player, coat.Id));
        Finish(engine);
        Check(player.ActiveEffects.Any(e => e.ProcSpell > 0), $"{coat.Name} gives the weapon a proc");
    }

    private static void Clicks()
    {
        CharacterState player = MobClassChecks.Player(ClassId.Cleric, 30);
        CombatEngine engine = Engine(player);
        var said = Listen(engine);
        ItemUse stone = Give(player, "manastone");
        player.SpendMana(100);
        int hp = player.Hp, mana = player.Mana;
        Check(engine.TryUseItem(stone) && player.Hp == hp - 60 && player.Mana == mana + 20, $"the Manastone turns 60 health into 20 mana ({player.Hp - hp}, {player.Mana - mana})");
        Check(!engine.TryUseItem(stone), "and not twice in the same moment");
        engine.Tick(.3f);
        Check(engine.TryUseItem(stone) && stone.Left() == -1, "it works again at once and never runs out");
        engine.Tick(.3f);
        player.TakeDamage(player.Hp - 50);
        Check(!engine.TryUseItem(stone) && player.Hp >= 50 && said.Last().Contains("health"), "it will not kill its owner");

        player = MobClassChecks.Player(ClassId.Rogue, 30);
        engine = Engine(player);
        said = Listen(engine);
        ItemUse guise = Give(player, "guise_of_the_deceiver");
        Check(engine.TryUseItem(guise) && engine.IsCasting && player.IllusionRace == 0, "the Guise has a cast time");
        Finish(engine);
        Check(player.IllusionRace == 6, "and makes its wearer a dark elf");
        engine.TryUseItem(Give(player, "amulet_of_necropotence"));
        Finish(engine);
        Check(player.IllusionRace is 6 or 60 && player.ActiveEffects.Count(e => e.IllusionRace != 0) == 1, "only one illusion at a time");
        player.RemoveEffect(player.ActiveEffects.First(e => e.IllusionRace != 0).Id);
        Check(player.IllusionRace == 0, "taking the buff off ends it");
        int lent = 0;
        engine.FriendTarget = _ => null;
        engine.Befriended += (points, _) => lent += points;
        var glamour = ItemDatabase.All.First(item => item.Name == "Ornate Velium Pendant" && item.Click != null && ItemSpells.Get(item.Click.SpellId)!.Has(19));
        Check(ItemSpells.Get(glamour.Click!.SpellId)!.Effects.First(e => e.Kind == 19).Value(50, new Random(1)) == 100, "the pendant lends 100 points of standing");
        engine.TryUseItem(new ItemUse(glamour, true, () => -1, () => { }));
        Finish(engine);
        Check(lent == 100, $"using the pendant lends them ({lent}, {said.Last()})");

        engine.TryUseItem(guise);
        player.Inventory.Root.Slots[Array.FindIndex(player.Inventory.Root.Slots, s => s?.Id == "guise_of_the_deceiver")] = null;
        Finish(engine);
        Check(player.IllusionRace == 0, "an item that is gone at the end of the cast does nothing");

        player = MobClassChecks.Player(ClassId.Warrior, 46);
        engine = Engine(player);
        said = Listen(engine);
        Check(!engine.TryUseItem(Give(player, "diamond_rod")) && said.Last().Contains("wear"), "some items must be worn");
        player.Equip("blazing_vambraces");
        if (player.GetEquippedItem(EquipSlot.Arms)?.Id == "blazing_vambraces")
        {
            Check(engine.TryUseItem(ItemUse.Equipped(player, EquipSlot.Arms)!), "and work when they are");
            Finish(engine);
            Check(player.ActiveEffects.Any(e => e.DamageShield > 0), "a flame shield hurts attackers");
        }

        // Harmful spells need a target in reach.
        player = MobClassChecks.Player(ClassId.Wizard, 30);
        engine = Engine(player);
        said = Listen(engine);
        ItemUse wand = Give(player, "wand_of_ice");
        Check(!engine.TryUseItem(wand) && wand.Left() == 5, "a wand needs a target and keeps its charge without one");
        CombatMob mob = Custom(engine, ClassId.Warrior, 10);
        engine.SetTarget(mob);
        engine.TryUseItem(wand);
        Finish(engine);
        Check(mob.Hp < mob.MaxHp && mob.Aggroed && wand.Left() == 4, $"with one it does {mob.MaxHp - mob.Hp} damage and uses a charge");

        mob.Aggroed = false;
        int homes = 0;
        engine.PlayerGated += () => homes++;
        SpellDestination? place = null;
        engine.PlayerTeleported += to => place = to;
        engine.TryUseItem(Give(player, "vial_of_swirling_smoke"));
        Finish(engine);
        Check(homes == 1, "Gate leads home");
        engine.TryUseItem(Give(player, "circle_of_stones"));
        Finish(engine);
        Check(place is { Zone: "northkarana" }, $"Circle of Karana leads to North Karana ({place})");
    }

    /// <summary>What only a few items do: identify, bind, raise the dead, soothe a foe, travel, and help a pet.</summary>
    private static void Rare()
    {
        CharacterState player = MobClassChecks.Player(ClassId.Magician, 60);
        CombatEngine engine = Engine(player);
        var said = Listen(engine);
        bool Use(int spell)
        {
            var item = new ItemDef { Id = "test_" + spell, Name = "test item", Click = new(spell, ItemClickRule.Anywhere, 0f, 0, 0, false, []) };
            bool done = engine.TryUseItem(new ItemUse(item, true, () => -1, () => { }));
            Finish(engine);
            return done;
        }
        int identified = 0, bound = 0;
        AbilityDef? raise = null;
        SpellDestination? place = null;
        engine.ItemIdentified += () => identified++;
        engine.PlayerBound += () => bound++;
        engine.CorpseRaised += spell => raise = spell;
        engine.PlayerTeleported += to => place = to;
        Check(Use(305) && identified == 1 && Use(35) && bound == 1, "Identify and Bind Affinity work from an item");
        Check(Use(392) && raise is { RestoresPercent: 90, Name: "Resurrection" } && RaiseSpells.Get(raise.Id) is { RestoresPercent: 90 }, $"an item's Resurrection gives back 90% ({raise?.RestoresPercent})");
        Check(RaiseSpells.Get("item-raise:35") == null && RaiseSpells.Get("cleric_revive") != null && RaiseSpells.Get("cleric_courage") == null, "and nothing else passes for one");
        Check(Use(2931) && place is { Zone: "sseru" }, "the Arx Key leads to Sanctus Seru");
        Check(ItemDatabase.All.Count(i => i.Story != "") > 3000, "many items have more to tell than their name");

        Check(!Use(107) && said.Last() == "You do not have a pet.", "a spell for a pet needs one");
        var pet = new PetState { TemplateId = "spell:SumEarthR5", Name = "Gabober", Level = 20, Hp = 500, MaxHp = 500 };
        engine.RestoreCompanionAndCooldowns(pet, new());
        pet = engine.Pet!;
        int called = 0, size = 0;
        engine.PetCalled += _ => called++;
        engine.PetResized += (_, percent) => size = percent;
        int own = player.ActiveEffects.Count;
        Check(Use(107) && pet.Effects.Any(e => e.HastePct > 0) && player.ActiveEffects.Count == own, "Burnout III from an item reaches the pet and not its owner");
        Check(Use(371) && pet.Effects.Any(e => e.LendsVoice) && Use(1285) && called == 1 && Use(3583) && size is > 0 and < 100, $"Voice Graft, Summon Companion and Tiny Companion too ({size}%)");

        player = MobClassChecks.Player(ClassId.Wizard, 60);
        engine = Engine(player);
        CombatMob mob = Custom(engine, ClassId.Warrior, 30);
        engine.Anger(mob, 1000);
        float hate = mob.Threat[engine];
        engine.SetTarget(mob);
        for (int i = 0; i < 5 && mob.Threat[engine] >= hate; i++) Use(752);
        Check(mob.Threat[engine] < hate, $"Concussion soothes ({hate:0} to {mob.Threat[engine]:0})");
        Check(Use(2785) && player.ActiveEffects.Any(e => e.StopsScreech), "the owlbear earring");
    }

    private static void Charges()
    {
        CharacterState player = MobClassChecks.Player(ClassId.Cleric, 50);
        CombatEngine engine = Engine(player);
        ItemUse potion = Give(player, "potion_of_light_healing");
        player.TakeDamage(player.Hp / 2);
        int hp = player.Hp;
        engine.TryUseItem(potion);
        Finish(engine);
        Check(player.Hp > hp && Held(player, "potion_of_light_healing") == 0, "a potion heals and is gone");
        ItemUse beads = Give(player, "prayer_beads");
        for (int i = 0; i < 3; i++) { engine.TryUseItem(beads); Finish(engine); }
        Check(beads.Left() == 0 && Held(player, "prayer_beads") == 1, "prayer beads stay when their two charges are spent");
        Check(!engine.TryUseItem(beads), "and then do nothing");

        engine.SetTarget(Custom(engine, ClassId.Warrior, 10));
        ItemUse flares = Give(player, "flare_stone", 5);
        engine.TryUseItem(flares);
        Finish(engine);
        Check(Held(player, "flare_stone") == 4 && flares.Left() == 4, "a stack loses one item a use");

        // Spent charges follow the item through gear, bags and saves.
        CharacterState rogue = MobClassChecks.Player(ClassId.Warrior, 50);
        Check(rogue.Equip("bladestopper", null, 1, 3) && rogue.EquippedUsed(EquipSlot.MainHand) + rogue.EquippedUsed(EquipSlot.OffHand) == 3, "a worn item remembers its spent charges");
        EquipSlot slot = rogue.EquippedUsed(EquipSlot.MainHand) == 3 ? EquipSlot.MainHand : EquipSlot.OffHand;
        engine = Engine(rogue);
        engine.TryUseItem(ItemUse.Equipped(rogue, slot)!);
        Finish(engine);
        Check(rogue.EquippedUsed(slot) == 4 && rogue.ActiveEffects.Any(e => e.Rune > 0), "using it from the hand spends one more");
        rogue.Inventory.Store("wand_of_ice", 1, 2);
        var save = new CharacterSave { Level = 50, Gear = new(rogue.EquippedItemIds), GearUsed = new(rogue.SpentCharges), Pack = rogue.Inventory };
        CharacterState loaded = MobClassChecks.Player(ClassId.Warrior, 50);
        loaded.RestoreSave(JsonSerializer.Deserialize<CharacterSave>(JsonSerializer.Serialize(save))!);
        Check(loaded.EquippedUsed(slot) == 4 && loaded.Inventory.Root.Slots.Any(s => s is { Id: "wand_of_ice", Used: 2 }), "a save keeps charges");
        loaded.Unequip(slot);
        loaded.Equip("bladestopper", slot);
        Check(loaded.EquippedUsed(slot) == 0, "a new item in the same slot starts full");
    }

    private static void Procs()
    {
        (int Procs, int Damage) Swing(int level, string weapon, EquipSlot hand, bool poisoned = false, ClassId cls = ClassId.Warrior, float seconds = 600)
        {
            CharacterState player = MobClassChecks.Player(cls, level);
            player.DebugUnkillable = true;
            player.Equip(hand == EquipSlot.MainHand ? weapon : "fine_steel_long_sword", EquipSlot.MainHand);
            if (hand == EquipSlot.OffHand) player.Equip(weapon, EquipSlot.OffHand);
            CombatEngine engine = Engine(player);
            CombatMob mob = Custom(engine, ClassId.Warrior, level);
            int procs = 0;
            engine.VisualEffect += (spell, _, _) => { if (spell.Name == "Ykesha") procs++; };
            engine.SetTarget(mob);
            engine.StartAutoAttack();
            Fight(engine, seconds);
            return (procs, mob.MaxHp - mob.Hp);
        }
        var able = Swing(40, "short_sword_of_the_ykesha", EquipSlot.MainHand);
        var young = Swing(30, "short_sword_of_the_ykesha", EquipSlot.MainHand);
        // Dual Wield skips many swings, so a short fight can pass without one.
        var off = Swing(40, "short_sword_of_the_ykesha", EquipSlot.OffHand, seconds: 3600);
        Check(able.Procs is > 3 and < 60, $"the Short Sword of the Ykesha procs {able.Procs} times in ten minutes");
        Check(young.Procs == 0, "and never below level 37");
        Check(off.Procs > 0 && off.Procs < able.Procs * 9f, $"it also does in the off hand ({off.Procs} times in an hour)");

        CharacterState rogue = MobClassChecks.Player(ClassId.Rogue, 30);
        rogue.DebugUnkillable = true;
        CombatEngine fight = Engine(rogue);
        var said = Listen(fight);
        ItemUse poison = Give(rogue, "crookstinger_poison");
        rogue.Unequip(EquipSlot.MainHand);
        Check(!fight.TryUseItem(poison) && said.Last().Contains("weapon"), "poison needs a weapon");
        rogue.Equip("dagger", EquipSlot.MainHand);
        // The skill decides how often it sticks, and grows with use.
        int skill = SkillDatabase.GetCap(rogue, SkillDatabase.ApplyPoison);
        int Sticks(int at, int tries)
        {
            int stuck = 0;
            for (int i = 0; i < tries; i++)
            {
                rogue.SetSkill(SkillDatabase.ApplyPoison, at);
                if (!fight.TryUseItem(Give(rogue, "crookstinger_poison"))) return -1;
                if (said.Last(s => s.Contains("Crookstinger", StringComparison.OrdinalIgnoreCase)).StartsWith("You coat")) stuck++;
            }
            return stuck;
        }
        int beginner = Sticks(1, 400), able30 = Sticks(skill, 400);
        Check(beginner is > 30 and < 100 && able30 is > 340 and < 392 && Held(rogue, "crookstinger_poison") == 1, $"of 400 vials a beginner puts {beginner} on the blade and skill {skill} {able30}, and each try uses its vial up");
        rogue.SetSkill(SkillDatabase.ApplyPoison, 1);
        for (int i = 0; i < 400; i++) fight.TryUseItem(Give(rogue, "crookstinger_poison"));
        Check(rogue.GetSkill(SkillDatabase.ApplyPoison) > 1, $"400 vials teach Apply Poison up to {rogue.GetSkill(SkillDatabase.ApplyPoison)}");
        Check(CombatEngine.PoisonChance(200, 60) == .95, "a master still fails one in twenty");
        rogue.SetSkill(SkillDatabase.ApplyPoison, skill);
        while (!fight.HasPoisonedWeapon) fight.TryUseItem(Give(rogue, "crookstinger_poison"));
        CombatMob bitten = Custom(fight, ClassId.Warrior, 30);
        int blows = 0, poisonedAt = 0;
        fight.PlayerStruck += (_, _, hit) => { if (hit && fight.HasPoisonedWeapon) blows++; };
        fight.SetTarget(bitten);
        fight.StartAutoAttack();
        for (int i = 0; i < 120 && fight.HasPoisonedWeapon; i++) { Fight(fight, .5f); poisonedAt++; }
        Check(!fight.HasPoisonedWeapon && blows == 1, $"the first blow that lands delivers it ({blows} blows, {poisonedAt / 2} s)");
        rogue.Equip("rusty_long_sword", EquipSlot.MainHand);
        Check(!fight.TryUseItem(Give(rogue, "crookstinger_poison")) && said.Last().Contains("piercing"), "a sword takes no poison");
        CharacterState novice = MobClassChecks.Player(ClassId.Rogue, 17);
        novice.Equip("dagger", EquipSlot.MainHand);
        CombatEngine early = Engine(novice);
        var told = Listen(early);
        Check(!early.TryUseItem(Give(novice, "crookstinger_poison")) && told.Last().Contains("level 18") && Held(novice, "crookstinger_poison") == 1, "before level 18 the vial stays full");
        CombatEngine cleric = Engine(MobClassChecks.Player(ClassId.Cleric, 30));
        Check(!cleric.TryUseItem(Give(cleric.Player, "crookstinger_poison")), "nobody else can");
    }

    private static void Worn()
    {
        CharacterState player = MobClassChecks.Player(ClassId.ShadowKnight, 50);
        string plate = ItemDatabase.All.First(i => i.Name == "Rubicite Breastplate").Id;
        Check(player.Equip(plate), "a shadow knight wears the Rubicite Breastplate");
        Check(player.ActiveEffects.Any(e => e.IsWorn && e.HpPerTick > 0), "it heals a little every tick");
        int hp = player.Hp / 2;
        player.TakeDamage(player.Hp - hp);
        player.ClearEffects();
        Check(player.ActiveEffects.Any(e => e.IsWorn), "death does not take a worn effect away");
        player.Unequip(EquipSlot.Chest);
        Check(!player.ActiveEffects.Any(e => e.IsWorn), "taking it off does");
        CharacterState young = MobClassChecks.Player(ClassId.ShadowKnight, 30);
        young.Equip(plate);
        Check(young.ActiveEffects.Any(e => e.IsWorn), "its level is the strength of the effect, not a requirement");
    }

    private static void Hiding()
    {
        CharacterState player = MobClassChecks.Player(ClassId.Rogue, 30);
        CombatEngine engine = Engine(player);
        CombatMob living = Custom(engine, ClassId.Warrior, 20), sharp = Custom(engine, ClassId.Warrior, 20);
        sharp.Profile = new MobProfile { Level = 20, Class = ClassId.Warrior, SeesInvisible = true };
        engine.TryUseItem(Give(player, "cloudy_potion"));
        Finish(engine);
        Check(player.IsInvisible && living.Overlooks(player) && !sharp.Overlooks(player), "the cloudy potion hides from creatures that cannot see the invisible");
        engine.SetTarget(living);
        engine.StartAutoAttack();
        for (int i = 0; i < 6; i++) engine.Tick(1f);
        Check(!player.IsInvisible, "an attack ends it");

        engine = Engine(player = MobClassChecks.Player(ClassId.Cleric, 30));
        var said = Listen(engine);
        CombatMob attacker = Custom(engine, ClassId.Warrior, 30);
        engine.TryUseItem(Give(player, "shiny_brass_idol"));
        Finish(engine);
        attacker.Aggroed = true;
        int hp = player.Hp;
        engine.Tick(1f); engine.Tick(1f); engine.Tick(1f);
        Check(player.IsInvulnerable && player.Hp >= hp, "Divine Aura stops every blow");
        engine.SetTarget(attacker);
        engine.StartAutoAttack();
        engine.Tick(1f);
        Check(attacker.Hp == attacker.MaxHp, "and its owner cannot fight");
    }

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world)
    {
        CharacterState player = game.Character;
        player.SetLevel(50);
        game.Escape.SetDebugEnabled(true);
        player.DebugUnkillable = true;
        var body = world.Player!;
        async Task Wait(float seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Use(string id)
        {
            game.Combat.TryUseItem(Give(player, id));
            Finish(game.Combat);
            await Wait(.2f);
        }

        // Right-click in the pack, through the same handler as the pointer.
        player.SpendMana(player.Mana / 2);
        ItemUse stone = Give(player, "manastone");
        int mana = player.Mana;
        game.Combat.TryUseItem(stone);
        Check(player.MaxMana == 0 || player.Mana > mana, "the Manastone works in the world");

        float height = body.VisualHeightMeters;
        bool hasModel = EqRaceModels.Resolve(world.AssetsRoot, ClassicCharacterData.GetRace(RaceId.DarkElf).ModelCode(world.Draft!.Gender)) != null;
        await Use("guise_of_the_deceiver");
        Check(player.IllusionRace == 6 && body.InIllusion == hasModel, $"the body changes when the model is there (model: {hasModel})");
        Check(!hasModel || Mathf.IsEqualApprox(body.ModelScale, EqModelSizes.Scale("dam", ClassicCharacterData.GetRace(RaceId.DarkElf).HeightFeet)), "to the size of a dark elf");
        player.RemoveEffect(player.ActiveEffects.First(e => e.IllusionRace != 0).Id);
        await Wait(.2f);
        Check(!body.InIllusion && Mathf.IsEqualApprox(body.VisualHeightMeters, height) && body.IdleClip != "", "and back");

        await Use("evil_eye_lens");
        Check(world.CameraRig.Camera.Fov < game.Settings.FovDegrees * .6f, $"Glimpse zooms in ({world.CameraRig.Camera.Fov:0} degrees)");
        player.ClearEffects();
        await Wait(.1f);
        Check(Mathf.IsEqualApprox(world.CameraRig.Camera.Fov, game.Settings.FovDegrees), "and out again");

        game.Escape.SetDebugEnabled(false);
        await Use("pegasus_feather_cloak");
        Check(player.IsLevitating && body.IsLevitating, "the Pegasus Feather Cloak lifts its wearer");
        Vector3 ground = body.GlobalPosition;
        body.TeleportTo(ground + Vector3.Up * 10f);
        await Wait(1.5f);
        float dropped = ground.Y + 10f - body.GlobalPosition.Y;
        Check(dropped is > 1f and < 5f, $"a fall is slow ({dropped:0.0} m in 1.5 seconds)");
        player.ClearEffects();
        await Wait(1.5f);
        Check(body.GlobalPosition.Y < ground.Y + 1f, "until it ends");

        Vector3 before = body.GlobalPosition;
        await Use("mask_of_shadow");
        float moved = new Vector2(body.GlobalPosition.X - before.X, body.GlobalPosition.Z - before.Z).Length();
        Check(moved is > 2f and < 16f, $"Shadow Step moves its caster {moved:0.0} m");

        string? asked = null;
        game.TravelRequested += (zone, _) => asked = zone;
        await Use("circle_of_stones");
        Check(asked == "northkarana", $"Circle of Karana asks for the zone ({asked})");
        asked = null;
        await Use("vial_of_swirling_smoke");
        Check(world.HomeSpawn is { } home ? asked == null && body.GlobalPosition.DistanceTo(home) < 3f : asked != null, $"Gate leads home ({(world.HomeSpawn is null ? asked : "same zone")})");
        GD.Print($"ITEMFX zone: {_failures} failures");
        return _failures == 0;
    }
}

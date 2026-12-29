using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Pets: whom creatures go for, what pets do and obey, charm, and their bodies in the world. CAMP_CHECK_PETS_ONLY=1, or
/// "rules" for the part without a world. The part between players is in OnlineChecks.</summary>
internal static class PetChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"PETS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    internal static CharacterDraft Draft(ClassId cls)
    {
        var race = Enum.GetValues<RaceId>().First(r => CharacterCreationRules.GetAvailableDeities(r, cls).Count > 0);
        var draft = new CharacterDraft { Name = "Tester", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return draft;
    }

    private static CharacterState Who(ClassId cls, int level)
    {
        var state = new CharacterState(Draft(cls));
        state.SetLevel(level);
        SkillDatabase.SetAllSkillsToCap(state);
        state.RestoreAll();
        return state;
    }

    private static CombatMob Mob(CombatEngine engine, int level, float x, int hp = 100000)
    {
        var mob = new CombatMob { Id = engine.Mobs.Count + 1, DefId = "mob" + engine.Mobs.Count, Name = "a test creature", Level = level, Hp = hp, MaxHp = hp, DamageMin = 1, DamageMax = 3, X = x };
        mob.Profile = new MobProfile { Level = level, Class = ClassId.Warrior };
        engine.AddMob(mob);
        return mob;
    }

    internal static PetState Pet(CombatEngine engine, string type)
    {
        var made = ClassSpells.Pet("spell:" + type) ?? ClassSpells.Pet("spell:" + PetState.Kin(type))!;
        engine.RestoreCompanionAndCooldowns(new PetState { TemplateId = "spell:" + type, Name = "Gabober", ModelCode = type.StartsWith("Animation") ? "animation" : "elemental_earth", Level = made.Level, Hp = made.Hp, MaxHp = made.Hp,
            DamageMin = made.DamageMin, DamageMax = made.DamageMax, AttackDelaySeconds = made.Delay / 10f }, new());
        engine.Pet!.Stand(1, 0, 0);
        return engine.Pet;
    }

    internal static bool Rules()
    {
        _failures = 0;
        int before = Expansions.Open;
        try
        {
            Expansions.Set(Expansions.PlanesOfPower);
            Hate();
            Orders();
            Charm();
            Unseen();
            Blows();
            Spells();
            Sizes();
        }
        catch (Exception e) { Check(false, e.ToString()); }
        finally { Expansions.Set(before); }
        GD.Print($"PETS rules: {_failures} failures");
        return _failures == 0;
    }

    private static void Hate()
    {
        var engine = new CombatEngine(Who(ClassId.Magician, 30), 7);
        var pet = Pet(engine, "Skeleton223");
        var far = Mob(engine, 25, 30);
        engine.OrderPet(PetCommand.Attack, far);
        engine.Tick(5);
        Check(!far.Aggroed && far.Hp == far.MaxHp, "a pet out of reach does nothing yet, and the creature does not mind the order");
        pet.Stand(28, 0, 0);
        engine.Tick(6);
        Check(far.Hp < far.MaxHp && far.Aggroed && far.AggroPet && engine.Holds(far), $"in reach it strikes for {far.MaxHp - far.Hp}, and the creature turns on the pet");
        int own = engine.Player.Hp;
        engine.Tick(20);
        Check(pet.Hp < pet.MaxHp && engine.Player.Hp >= own, $"the pet takes the blows, {pet.Hp} of {pet.MaxHp} left, and its owner none");
        engine.Anger(far, 50);
        Check(far.AggroPet, "a little of the owner's own hate changes nothing");
        engine.Anger(far, 1_000_000);
        Check(!far.AggroPet, "a lot of it does");
        pet.Taunts = true;
        for (int i = 0; i < 12 && !far.AggroPet; i++) engine.Tick(3);
        Check(far.AggroPet, "the pet taunts it back");
        far.Threat.Clear();
        bool wide = true;
        engine.SetPlayerPosition(0, 0, 0);
        engine.Player.RestoreAll();
        for (int i = 0; i < 10; i++) { engine.Tick(1); wide &= engine.Player.Hp >= own; }
        Check(wide, "thirty meters away the owner is safe");
        string died = "";
        engine.PetKilled += p => died = p.Name;
        pet.Hp = 1;
        for (int i = 0; i < 60 && engine.Pet != null; i++) engine.Tick(1);
        Check(engine.Pet == null && died == "Gabober" && far.Aggroed && !far.AggroPet && engine.Holds(far), "when the pet dies its foe comes for the owner");

        // Feigning death does not take the pet out of the fight.
        engine = new CombatEngine(Who(ClassId.Necromancer, 60), 3);
        pet = Pet(engine, "SumEarthR14");
        var foe = Mob(engine, 40, 2);
        engine.OrderPet(PetCommand.Attack, foe);
        engine.Tick(8);
        engine.LoseAll();
        Check(foe.Aggroed && foe.AggroPet && !foe.Threat.ContainsKey(engine), "a fight that the owner drops out of goes on with the pet");

        // Two characters in one fight.
        var world = new CombatEngine(Who(ClassId.Warrior, 30), 5);
        var other = new CombatEngine(Who(ClassId.Magician, 30), world);
        var shared = Mob(world, 25, 2);
        other.SetPlayerPosition(20, 0, 0);
        pet = Pet(other, "SumEarthR9");
        other.OrderPet(PetCommand.Attack, shared);
        for (int i = 0; i < 8; i++) other.Tick(1);
        Check(shared.Aggroed && shared.AggroPet && shared.Holder == other, "it goes for somebody else's pet too");
        // An earth elemental roots what it fights, and roots make a creature hit whoever is closest.
        shared.Effects.Clear();
        world.Anger(shared, 100_000);
        Check(!shared.AggroPet && shared.Holder == null, "and turns to whoever it hates more");
        world.Forget(shared);
        Check(shared.AggroPet && shared.Holder == other, "and back once they are gone");
        other.Retire();
        Check(!shared.Aggroed, "and is at peace when everybody has left");
    }

    private static void Orders()
    {
        var said = new List<string>();
        var engine = new CombatEngine(Who(ClassId.Magician, 60), 11);
        engine.Message += said.Add;
        var pet = Pet(engine, "SumEarthR14");
        var foe = Mob(engine, 30, 2);
        engine.Anger(foe);
        engine.Tick(1);
        Check(pet.Target == foe, "it defends its owner by itself");
        engine.OrderPet(PetCommand.BackOff);
        foe.AttackTimer = 5;
        engine.Tick(1);
        Check(pet.Target == null, "called off it stops");
        engine.Tick(8);
        Check(pet.Target == foe, "until the next blow");
        engine.OrderPet(PetCommand.Hold);
        Check(!pet.Holds && said[^1].Contains("Pet Discipline"), "holding takes Pet Discipline");
        engine.Player.Alternate.BuyAll();
        engine.OrderPet(PetCommand.BackOff);
        engine.OrderPet(PetCommand.Hold);
        engine.Tick(10);
        Check(pet.Holds && pet.Target == null, "a pet that holds does nothing by itself");
        engine.OrderPet(PetCommand.Attack, foe);
        engine.Tick(1);
        Check(pet.Target == foe && !pet.Holds, "but attacks on command");
        engine.OrderPet(PetCommand.Sit);
        Check(pet.Order == PetOrder.Sit, "it sits");
        foe.Hp = 1;
        for (int i = 0; i < 20 && foe.IsAlive; i++) engine.Tick(1);
        engine.Tick(.2f);
        Check(!foe.IsAlive && pet.Order == PetOrder.Follow, "and follows again after a kill");
        engine.OrderPet(PetCommand.Taunt, on: false);
        Check(!pet.Taunts, "taunting can be turned off");
        engine.OrderPet(PetCommand.Health);
        Check(said[^1].Contains("percent"), said[^1]);
        engine.OrderPet(PetCommand.GetLost);
        Check(engine.Pet == null, "get lost");

        engine = new CombatEngine(Who(ClassId.Enchanter, 65), 11);
        pet = Pet(engine, "Animation12");
        foe = Mob(engine, 30, 2);
        engine.OrderPet(PetCommand.Attack, foe);
        engine.Tick(1);
        Check(pet.Target == null, "an animation takes no orders");
        engine.Anger(foe);
        engine.Tick(1);
        Check(pet.Target == foe, "but defends its owner");
        engine.Player.Alternate.BuyAll();
        engine.OrderPet(PetCommand.BackOff);
        Check(pet.Target == null, "Animation Empathy teaches it");
    }

    private static void Unseen()
    {
        var owner = Who(ClassId.Magician, 60);
        var engine = new CombatEngine(owner, 21);
        Pet(engine, "SumEarthR2");
        owner.AddEffect(new ActiveEffect { Id = ClassSkills.HideEffect, Name = "Hidden", DurationSeconds = 60 });
        engine.Tick(.1f);
        Check(engine.Pet != null, "a pet stays with an owner who hides");
        owner.AddEffect(new ActiveEffect { Id = "test:unseen", Name = "Invisibility", IsInvisible = true, DurationSeconds = 60 });
        engine.Tick(.1f);
        Check(engine.Pet == null, "but leaves one whom magic makes invisible");
        owner.RemoveEffect("test:unseen");
        owner.RemoveEffect(ClassSkills.HideEffect);
        var slave = Mob(engine, 50, 5);
        slave.Effects.Add(new ActiveEffect { Id = "test_charm", Name = "Charm", IsCharm = true, IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600, Caster = engine });
        engine.Enchanted(slave, new ActiveEffect { Id = "test_charm", Name = "Charm", IsCharm = true, IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600 }, false);
        bool held = engine.Pet?.Creature == slave;
        owner.AddEffect(new ActiveEffect { Id = "test:undead", Name = "Invisibility versus Undead", HidesFromUndead = true, DurationSeconds = 60 });
        engine.Tick(.1f);
        Check(held && engine.Pet == null && slave.Aggroed && !slave.IsCharmed, "and a charm breaks");
    }

    private static void Charm()
    {
        var engine = new CombatEngine(Who(ClassId.Enchanter, 60), 21);
        var slave = Mob(engine, 58, 5, 30000);
        var foe = Mob(engine, 40, 6, 3000);
        engine.Anger(slave, 500);
        void Bind() => slave.Effects.Add(new ActiveEffect { Id = "test_charm", Name = "Charm", IsCharm = true, IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600, Caster = engine });
        Bind();
        engine.Enchanted(slave, new ActiveEffect { Id = "test_charm", Name = "Charm", IsCharm = true, IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600 }, false);
        Check(engine.Pet?.Creature == slave && !slave.Aggroed && engine.Pet.Hp == 30000, "a charmed creature is the caster's pet and forgets its anger");
        Check(engine.KeptPet == null, "and is not saved with the character");
        // Gifts: two weapons, haste, armor and a curse against magic resistance.
        var all = ItemDatabase.All.Where(i => !i.IsNoDrop && i.BagSlots == 0 && i.Click == null).ToList();
        var blades = all.Where(i => CarriedGear.Wields(i) && !i.IsTwoHanded && i.Proc == null).OrderByDescending(i => i.WeaponDamage).Take(2).ToArray();
        string magic = CombatEngine.ResistCode(ResistType.Magic);
        var belt = all.Where(i => i.HastePct > 0 && !CarriedGear.Wields(i)).MaxBy(i => i.HastePct)!;
        var curse = all.Where(i => !CarriedGear.Wields(i)).MinBy(i => i.Stat(magic))!;
        var (blow, armor, resists, haste) = (engine.Pet.HighestBlow(false), slave.Mitigation, slave.Resist(ResistType.Magic), engine.Pet.HastePct);
        foreach (var item in new[] { blades[0], blades[1], belt, curse }) engine.GivePet(item);
        Check(slave.Gifts.Count == 4 && engine.Pet.InHand(false) == blades[0] && engine.Pet.InHand(true) == blades[1] && engine.Pet.HighestBlow(false) == Math.Max(blow, blades[0].WeaponDamage * 2),
            $"it takes {blades[0].Name} and {blades[1].Name}, and hits for up to {engine.Pet.HighestBlow(false)} after {blow}");
        Check(engine.Pet.HastePct == haste + belt.HastePct && slave.Mitigation == armor + slave.Gifts.Sum(g => ItemDatabase.Get(g)!.Ac), $"{belt.Name} makes it {engine.Pet.HastePct}% faster, armor {armor} to {slave.Mitigation}");
        Check(curse.Stat(magic) < 0 && slave.Resist(ResistType.Magic) == resists + slave.Gifts.Sum(g => ItemDatabase.Get(g)!.Stat(magic)), $"{curse.Name} weakens it against the next charm, {resists} to {slave.Resist(ResistType.Magic)}");
        Check(engine.WhyNotGive(ItemDatabase.All.First(i => i.Click is { Charges: > 0 } && !i.IsNoDrop && i.BagSlots == 0)) != null, "it takes nothing with charges");
        Check(CarriedGear.InHand([all.First(i => CarriedGear.Wields(i) && i.IsTwoHanded).Id, blades[0].Id], off: true) == null, "a weapon for two hands leaves none for another");
        engine.OrderPet(PetCommand.Attack, foe);
        for (int i = 0; i < 10 && engine.Pet != null; i++) engine.Tick(1);
        Check(foe.Hp < foe.MaxHp && foe.AggroPet, "it fights for them");
        Check(slave.Hp < slave.MaxHp, $"and is hurt for it, {slave.Hp} left");
        int seconds = 10;
        for (; seconds < 600 && engine.Pet != null; seconds++) engine.Tick(1);
        Check(engine.Pet == null && !slave.IsCharmed && slave.Aggroed && !slave.AggroPet && engine.Holds(slave), $"after {seconds} s it broke free and hates them");
        engine.SetPlayerPosition(slave.X - 1, slave.Y, slave.Z);
        int worst = 0;
        engine.DamageReceived += (by, damage) => { if (by == slave) worst = Math.Max(worst, damage); };
        void Fight(int rounds)
        {
            worst = 0;
            for (int i = 0; i < rounds; i++) { engine.Player.RestoreAll(); engine.Anger(slave, 100); engine.Tick(1); }
        }
        Fight(200);
        int armed = worst;
        slave.Gifts.Clear();
        Fight(200);
        Check(armed > worst && worst > 0, $"it strikes them with what they gave it, for up to {armed}, and {worst} without");

        // What the creature's body knows of it.
        var npc = new SpawnedNpc { Def = new NpcDef { Id = "test_slave", Name = "a slave", ModelCode = "orc" }, LootSeed = 5 };
        npc.Gifts.AddRange([blades[0].Id, belt.Id]);
        Check(LootTables.Left("gfaydark", npc).Drops.Count(d => d.Id == blades[0].Id || d.Id == belt.Id) == 2 && LootTables.InHands("gfaydark", npc) != null, "it holds the weapon, and all of it lies on the corpse");
        npc.NoteTheft(0, belt.Id);
        Check(npc.Gifts.SequenceEqual([blades[0].Id]) && LootTables.Left("gfaydark", npc).Drops.All(d => d.Id != belt.Id), "a thief can take a gift");
        npc.LootSeed = 6;
        Check(npc.Gifts.Count == 0, "the next one that comes up has none");
    }

    private static void Blows()
    {
        // What each sort does in five minutes against a creature of its own level.
        foreach (string type in new[] { "SumEarthR2", "SumWaterR13", "SumFireR14", "Skeleton223", "skel_pet_43_", "skel_pet_44_", "skel_pet_65_", "SpiritWolf234", "Animation12", "BLpet41", "MonsterSum3", "SumHammer" })
        {
            var engine = new CombatEngine(Who(ClassId.Magician, 60), 31);
            var pet = Pet(engine, type);
            var foe = Mob(engine, pet.Level, 2, 10_000_000);
            foe.DamageMax = foe.DamageMin = 1;
            foe.Ac = pet.Level * 5;
            engine.Anger(foe);
            for (int i = 0; i < 300; i++) { engine.Tick(1); pet.Hp = pet.MaxHp; }
            float each = (foe.MaxHp - foe.Hp) / 300f;
            Check(each > 0, $"{type}: level {pet.Level} {pet.Profile.Class}, {pet.DamageMin} to {pet.DamageMax}, {each:0.0} a second, spells {pet.Profile.Spells.Entries.Count}");
        }
    }

    /// <summary>Orders dragged from the pet window to a hotbar, with the pointer.</summary>
    private static async Task OnTheHotbar(GameplaySession game, PetWindow window, PetState pet, Func<string, double, Task> picture)
    {
        async Task Frames() { for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        var bar = game.ActionBar;
        var hand = new Pointer(game.GetViewport());
        string On(int slot) => bar.Snapshot()[0].Slots[slot];
        var before = bar.Snapshot();
        var empty = bar.Snapshot();
        Array.Fill(empty[0].Slots, "");
        bar.Restore(empty, []);
        await Frames();
        for (int i = 0; i < PetWindow.Orders.Length; i++) hand.Drag(window.ButtonForTest(PetWindow.Orders[i].Order), bar.SlotButtonForTest(i));
        Check(Enumerable.Range(0, PetWindow.Orders.Length).All(i => On(i) == "pet:" + PetWindow.Orders[i].Order), "every order can be dragged to the hotbar: " + string.Join(" ", bar.Snapshot()[0].Slots));
        Check(game.Combat.Pet == pet && pet.Order == PetOrder.Follow && pet.Taunts, "dragging gives no order");
        await Frames();
        hand.Over(bar.SlotButtonForTest(3));
        await picture("pets-0-hotbar", .3);
        hand.Click(bar.SlotButtonForTest(3));
        Check(pet.Order == PetOrder.Guard, "a click on the slot gives the order");
        hand.Type(Key.Key5);
        Check(pet.Order == PetOrder.Sit, "so does its key");
        game.ChatInput("/cast 3");
        Check(pet.Order == PetOrder.Follow, "and /cast with its number");
        hand.Click(window.ButtonForTest(PetCommand.Guard));
        Check(pet.Order == PetOrder.Guard, "the buttons of the window still work");
        game.Combat.OrderPet(PetCommand.Follow);
        hand.Drag(bar.SlotButtonForTest(3), bar.SlotButtonForTest(10));
        Check(On(10) == "pet:Guard" && On(3) == "", "an order moves between slots");
        bar.Restore(bar.Snapshot(), []);
        await Frames();
        Check(On(10) == "pet:Guard", "it is there again after loading");
        hand.Click(bar.SlotButtonForTest(10), MouseButton.Right);
        Check(On(10) == "", "a right-click clears it");
        bar.Restore(before, []);
        await Frames();
    }

    /// <summary>A charmed creature of the zone gets a weapon, keeps it when the charm ends, and leaves it on its corpse.</summary>
    private static async Task Slave(GameplaySession game, Player.PlayerController player, Func<SpawnedNpc, Vector3> At, Func<string, double, Task> picture)
    {
        var me = game.Character;
        var here = player.GlobalPosition;
        var npc = game.SpawnForTest(new NpcDef { Id = "test_slave", Name = "a willing orc", Kind = NpcKind.Mob, ModelCode = "orc", IsAttackable = true, MaxHp = 4000, Level = 15, DamageMin = 1, DamageMax = 4,
            OffsetX = here.X - game.Content.OriginX + 3, OffsetZ = here.Z - game.Content.OriginZ, GroundHintY = here.Y });
        var mob = game.MobOf(npc)!;
        void Bind() => game.Combat.Enchanted(mob, new ActiveEffect { Id = "test_charm", Name = "Charm", IsCharm = true, IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600, Caster = game.Combat }, false);
        Bind();
        game.TickForTest(.2f, 2);
        Check(game.Combat.Pet?.Creature == mob, "a creature is charmed");
        var sword = ItemDatabase.All.Where(i => i.InWorld && !i.IsNoDrop && !i.IsTwoHanded && CarriedGear.Wields(i) && i.WeaponVisual?.EqModelCode is { Length: > 0 } && i.Slot == EquipSlot.MainHand).MaxBy(i => i.WeaponDamage)!;
        me.Inventory.Grant(sword.Id);
        int cell = Array.FindIndex(me.Inventory.Root.Slots, x => x?.Id == sword.Id);
        game.Sheet.Open();
        var hand = new Pointer(game.GetViewport());
        if (!game.PetItems.Visible) hand.Type(Key.P);
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        hand.Drag(game.Sheet.CellForTest(cell), game.PetItems.CellForTest(0));
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        Check(npc.Gifts.SequenceEqual([sword.Id]) && !me.Inventory.AllIds().Contains(sword.Id) && game.PetItems.ItemsForTest.Contains(sword.Id) && game.PetItems.HandForTest(0) == "Main hand", $"it takes {sword.Name} from the window");
        Check(LootTables.InHands("gfaydark", npc)?[0] == sword.WeaponVisual!.EqModelCode, "and holds it in its hand");
        await picture("pets-6-charmed", .5);
        game.Sheet.Close();
        hand.Type(Key.P);

        var folder = System.IO.Directory.CreateTempSubdirectory("pets");
        try
        {
            game.CaptureWorld("test").Write(folder.FullName);
            npc.Gifts.Clear();
            game.RestoreWorld(folder.FullName, "test");
            Check(npc.Gifts.SequenceEqual([sword.Id]) && mob.Gifts == npc.Gifts, "it still has it after loading");
        }
        finally { folder.Delete(true); }

        game.ChatInput("/pet get lost");
        game.TickForTest(.2f, 2);
        Check(!mob.IsCharmed && mob.Gifts.Count == 1, "it keeps the weapon when it is let go");
        Remains? body = null;
        void Note(Remains corpse, bool old) => body = corpse;
        game.Loot.Created += Note;
        game.Combat.HandleMobDeath(mob, "");
        game.Loot.Created -= Note;
        // A rule of the player may have collected it at once.
        Check(!npc.IsAlive && body != null && (body.Drops.Any(d => d.Id == sword.Id) || me.Inventory.AllIds().Contains(sword.Id)), "whoever kills it finds the weapon on its corpse");
        Check(npc.Gifts.Count == 0, "and its place in the zone is empty of gifts");
    }

    /// <summary>The window with what it carries: its key and button, and giving by click and by drag.</summary>
    /// <returns>Whether all of it went well.</returns>
    internal static async Task<bool> Carries(GameplaySession game, PetWindow window, PetState pet, Func<string, double, Task> picture)
    {
        async Task Frames() { for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        int failed = _failures;
        var (hand, me, items) = (new Pointer(game.GetViewport()), game.Character, game.PetItems);
        var weapons = ItemDatabase.All.Where(i => i.InWorld && i.IsWeapon && !i.IsNoDrop && !i.IsTwoHanded && CarriedGear.Wields(i)).OrderByDescending(i => i.WeaponDamage).Take(2).ToArray();
        var armor = ItemDatabase.All.First(i => i.InWorld && i.Slot == EquipSlot.Chest && !i.IsNoDrop && i.Ac > 0);
        var bound = ItemDatabase.All.First(i => i.InWorld && i.IsNoDrop && i.IsWeapon);
        Button Cell(ItemDef item) => game.Sheet.CellForTest(Array.FindIndex(me.Inventory.Root.Slots, x => x?.Id == item.Id));
        bool Has(ItemDef item) => me.Inventory.AllIds().Contains(item.Id);

        hand.Type(Key.P);
        await Frames();
        Check(items.Visible && items.NameForTest == pet.Name && !items.ItemsForTest.Any(), $"P shows what {items.NameForTest} carries, nothing yet");
        hand.Type(Key.P);
        Check(!items.Visible, "and P closes it");
        hand.Click(window.ItemsButtonForTest);
        Check(items.Visible, "so does the button of the pet window");

        var stored = me.Inventory.Root.Slots.ToArray();
        Array.Clear(me.Inventory.Root.Slots);
        foreach (var item in new[] { weapons[0], weapons[1], armor, bound }) me.Inventory.Grant(item.Id);
        game.Sheet.Open();
        await Frames();
        int before = pet.HighestBlow(false), ac = pet.Armor;
        hand.Drag(Cell(weapons[0]), items.CellForTest(0));
        await Frames();
        Check(pet.Items.SequenceEqual([weapons[0].Id]) && !Has(weapons[0]) && pet.HighestBlow(false) >= before, $"it takes {weapons[0].Name} by dragging, and hits for up to {pet.HighestBlow(false)} after {before}");
        hand.Click(Cell(weapons[1]));
        await Frames();
        Check(game.Sheet.CarriedId == weapons[1].Id, "an item is picked up");
        hand.Click(items.CellForTest(5));
        await Frames();
        Check(pet.Items.SequenceEqual(weapons.Select(w => w.Id)) && !Has(weapons[1]) && !game.Sheet.IsCarrying, $"and {weapons[1].Name} by clicking");
        hand.Drag(Cell(armor), items.CellForTest(5));
        await Frames();
        Check(pet.Armor > ac && items.ItemsForTest.SequenceEqual(pet.Items) && items.HandForTest(0) == "Main hand" && items.HandForTest(1) == "Off hand" && items.HandForTest(2) == "",
            "the window shows all three, and what is in which hand: " + string.Join(", ", items.ItemsForTest));
        hand.Drag(Cell(bound), items.CellForTest(5));
        await Frames();
        Check(pet.Items.Count == 3 && Has(bound), "a No Drop item stays with its owner");
        var saved = System.Text.Json.JsonSerializer.Deserialize<PetState>(System.Text.Json.JsonSerializer.Serialize(game.Combat.KeptPet));
        Check(saved?.Items.SequenceEqual(pet.Items) == true, "all of it is saved with the pet");
        hand.Over(items.CellForTest(0));
        await picture("pets-4-items", .5);
        hand.Click(items.CellForTest(0));
        await Frames();
        Check(!game.Sheet.IsCarrying && pet.Items.Count == 3, "nothing can be taken back");
        game.Sheet.Close();
        stored.CopyTo(me.Inventory.Root.Slots, 0);
        hand.Type(Key.Escape);
        Check(!items.Visible, "Escape closes it");
        return _failures == failed;
    }

    /// <summary>The player's mouse and keyboard.</summary>
    private sealed class Pointer(Viewport view)
    {
        private Vector2 _at;
        private static Vector2 Center(Control c) => c.GetGlobalRect().GetCenter();
        private void Motion(Vector2 to, MouseButtonMask held = 0)
        {
            view.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to, Relative = to - _at, ButtonMask = held }, true);
            _at = to;
        }
        private void Press(bool down, MouseButton button = MouseButton.Left) => view.PushInput(new InputEventMouseButton { Position = _at, GlobalPosition = _at, ButtonIndex = button, Pressed = down,
            ButtonMask = !down ? 0 : button == MouseButton.Left ? MouseButtonMask.Left : MouseButtonMask.Right }, true);

        internal void Over(Control c) => Motion(Center(c));
        internal void Click(Control c, MouseButton button = MouseButton.Left) { Over(c); Press(true, button); Press(false, button); }
        internal void Drag(Control from, Control to)
        {
            Over(from);
            Press(true);
            Motion(Center(from).MoveToward(Center(to), 20), MouseButtonMask.Left);
            Motion(Center(to), MouseButtonMask.Left);
            Press(false);
        }
        internal void Type(Key key) { foreach (bool down in new[] { true, false }) view.PushInput(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = down }, true); }
    }

    private static AbilityDef Named(string spell, ClassId cls) => AbilityDatabase.ForClass(cls.ToString()).First(a => a.Name == spell);

    private static CombatEngine Caster(ClassId cls, int level, out List<string> said)
    {
        var state = Who(cls, level);
        state.SetAllAbilities(true);
        var engine = new CombatEngine(state, 5);
        var lines = said = new List<string>();
        engine.Message += lines.Add;
        return engine;
    }

    private static bool Cast(CombatEngine engine, AbilityDef spell)
    {
        for (int i = 0; i < 12; i++)
        {
            engine.Player.RestoreAll();
            bool done = false;
            void Note(AbilityDef a) => done |= a.Id == spell.Id;
            engine.AbilityCast += Note;
            engine.TryUseAbility(spell.Id);
            for (int t = 0; t < 120 && !done && (t == 0 || engine.IsCasting); t++) engine.Tick(.1f);
            engine.AbilityCast -= Note;
            if (done) return true;
            engine.Tick(1.5f);
        }
        return false;
    }

    private static void Spells()
    {
        var engine = Caster(ClassId.Magician, 60, out var said);
        var pet = Pet(engine, "SumEarthR14");
        Cast(engine, Named("Elementalkin: Fire", ClassId.Magician));
        Check(engine.Pet == pet && said.Any(s => s.Contains("more than one pet")), "nobody calls a second pet");
        var foe = Mob(engine, 30, 2);
        engine.OrderPet(PetCommand.Attack, foe);
        engine.OrderPet(PetCommand.Guard);
        bool called = false;
        engine.PetCalled += p => called = p == pet;
        engine.Tick(1);
        Check(pet.Target == foe && Cast(engine, Named("Summon Companion", ClassId.Magician)) && called && pet.Target == null && pet.Order == PetOrder.Follow, "Summon Companion brings the pet and ends its fight");
        int size = 0;
        engine.PetResized += (p, percent) => size = percent;
        Check(Cast(engine, Named("Tiny Companion", ClassId.Magician)) && size == 50, "Tiny Companion halves it");
        Check(Cast(engine, Named("Valiant Companion", ClassId.Magician)) && pet.Shown.Any(e => e.IsFearless && e.DurationSeconds is > 200 and < 220), "Valiant Companion makes it fearless for 3.5 minutes: " + said.LastOrDefault());
        foe.Hp = foe.MaxHp;
        engine.SetTarget(foe);
        Check(Cast(engine, Named("Rage of Zomm", ClassId.Magician)) && engine.Servants.SingleOrDefault() is { ModelCode: "elemental_fire" } && engine.Pet == pet, "Rage of Zomm calls a servant beside the pet");
        for (int i = 0; i < 19; i++) engine.Tick(1);
        Check(!engine.Servants.Any(), "for 18 seconds");

        engine = Caster(ClassId.Magician, 60, out said);
        foe = Mob(engine, 50, 3);
        engine.Anger(foe, 200);
        var calm = Mob(engine, 50, 4);
        Check(Cast(engine, Named("Dyzil's Deafening Decoy", ClassId.Magician)) && engine.Pet is { Name: "Deafening Decoy" } && engine.KeptPet == null, "the decoy comes as the pet and is not saved");
        engine.Pet?.Stand(0, 0, 0);
        engine.OrderPet(PetCommand.Taunt, on: false);
        for (int i = 0; i < 9; i++) engine.Tick(1);
        Check(foe.AggroPet && foe.Hp < foe.MaxHp && !calm.Aggroed, "it draws who is in the fight, and nobody else");
        for (int i = 0; i < 25; i++) engine.Tick(1);
        Check(engine.Pet == null && foe is { Aggroed: true, AggroPet: false }, "and is gone after half a minute");

        engine = Caster(ClassId.Wizard, 60, out said);
        Check(engine.Familiar == null && Cast(engine, Named("Greater Familiar", ClassId.Wizard)) && Ticked(engine).Familiar is { ModelCode: "imp" }, "a familiar walks with its wizard");
        foreach (var e in engine.Player.ActiveEffects.Where(e => e.CallsFamiliar).ToList()) engine.Player.RemoveEffect(e.Id);
        Check(Ticked(engine).Familiar == null, "until the spell ends");
        static CombatEngine Ticked(CombatEngine e) { e.Tick(.1f); return e; }

        engine = Caster(ClassId.Enchanter, 60, out said);
        Pet(engine, "Animation12");
        foe = Mob(engine, 30, 3);
        engine.SetTarget(foe);
        Cast(engine, Named("Charm", ClassId.Enchanter));
        Check(!foe.IsCharmed && said.Any(s => s.Contains("more than one pet")), "nobody charms a creature beside a pet");
    }

    /// <summary>The higher its level, the bigger, up to the height of a high elf.</summary>
    private static void Sizes()
    {
        static (float High, float Long) Body(string model, int level, float resized = 1f)
        {
            var pet = new PetState { ModelCode = model, Level = level, Resized = resized };
            string code = GameplaySession.PetBody(model).Model;
            float size = GameplaySession.UsualSize(pet);
            return (EqModelSizes.Height(code, size), EqModelSizes.Length(code, size));
        }
        float elf = EqModelSizes.Height("him", ClassicHeights.GetHeightFeet(RaceId.HighElf)), gnome = EqModelSizes.Height("gnm", ClassicHeights.GetHeightFeet(RaceId.Gnome));
        string[] models = ["skeleton", "elemental_earth", "elemental_fire", "elemental_water", "elemental_air", "wolf", "animation", "spe", "bea", "tig", "all", "orc", "min", "gol", "liz", "gob"];
        int top = AbilityDatabase.All.Select(a => a.PetTemplateId).Where(t => !string.IsNullOrEmpty(t)).Max(t => ClassSpells.Pet(t)?.Level ?? 0);
        Check(models.All(m => Enumerable.Range(1, top - 1).All(l => Body(m, l).High < Body(m, l + 1).High)), $"every level makes a pet bigger, up to {top}");
        Check(models.All(m => Body(m, top) is var b && Mathf.IsEqualApprox(Math.Max(b.High, b.Long / 2), elf) && Body(m, 1) is var s && Mathf.IsEqualApprox(Math.Max(s.High, s.Long / 2), gnome)),
            $"from a gnome's {gnome:0.00} m to a high elf's {elf:0.00} m: " + string.Join(", ", models.Select(m => $"{m} {Body(m, 1).High:0.0}-{Body(m, top).High:0.0}")));
        var saved = System.Text.Json.JsonSerializer.Deserialize<PetState>(System.Text.Json.JsonSerializer.Serialize(new PetState { ModelCode = "wolf", Level = 30, Resized = .5f }))!;
        Check(saved.Resized == .5f && System.Text.Json.JsonSerializer.Deserialize<PetState>("""{"ModelCode":"wolf","Level":30,"Height":6}""") is { Resized: 1f, Height: 0f }, "a shrunk pet is saved as such, and one of an older save gets its new size");
    }

    internal static async Task<bool> WorldAsync(GameplaySession game, WorldSession world, Func<string, double, Task> picture)
    {
        _failures = 0;
        var player = world.Player!;
        var me = game.Character;
        me.SetLevel(20);
        me.RestoreAll();
        me.SetAllAbilities(true);
        game.CalmForTest();
        var call = AbilityDatabase.All.First(a => a.PetTemplateId == "spell:SumEarthR5");
        for (int i = 0; i < 6 && game.Combat.Pet == null; i++) { game.Combat.TryUseAbility(call.Id); game.TickForTest(call.CastTimeSeconds + 1, 100); }
        var pet = game.Combat.Pet;
        Check(pet != null, "the spell calls it");
        if (pet == null) return false;
        game.TickForTest(.2f, 2);
        var body = game.BodyOf(pet);
        Check(body != null && game.OwnPets.Single() == body, $"{pet.Name} has a body, {body?.Def.ModelCode} {body?.Def.HeightFeet} feet");
        if (body == null) return false;
        Vector3 At(SpawnedNpc n) => new(n.WorldX, n.WorldY, n.WorldZ);
        Check(At(body).DistanceTo(player.GlobalPosition) < 4, $"beside its owner, {At(body).DistanceTo(player.GlobalPosition):0.0} m");
        await picture("pets-1-called", .5);
        game.SelectTarget(body);
        Check(game.Target == body, "it can be targeted");
        var window = world.Hud.Pet;
        Check(window.Visible, "its window is open");
        await OnTheHotbar(game, world.Hud.Pet, pet, picture);

        // A friend's sort of spell on it, and what it carries.
        pet.Hp = 10;
        var heal = AbilityDatabase.Get("cleric_light_healing")!;
        for (int i = 0; i < 4 && pet.Hp == 10; i++) { game.Combat.TryUseAbility(heal.Id); game.TickForTest(heal.CastTimeSeconds + 3, 60); }
        Check(pet.Hp > 10, $"a healing spell on it works, {pet.Hp} of {pet.MaxHp}");
        var spirit = AbilityDatabase.Get("cleric_courage")!;
        for (int i = 0; i < 4 && !pet.Shown.Any(); i++) { game.Combat.TryUseAbility(spirit.Id); game.TickForTest(spirit.CastTimeSeconds + 3, 60); }
        Check(pet.Shown.Any(e => e.Name == "Courage") && me.ActiveEffects.All(e => e.Name != "Courage"), "and so does a blessing");
        await Carries(game, window, pet, picture);
        var start = player.GlobalPosition;
        float x = start.X - game.Content.OriginX, z = start.Z - game.Content.OriginZ;
        var victim = game.SpawnForTest(new NpcDef { Id = "test_pet_foe", Name = "Practice opponent", Kind = NpcKind.Mob, ModelCode = "ske", IsAttackable = true, MaxHp = 4000, Level = 15, DamageMin = 1, DamageMax = 4,
            OffsetX = x + 9f, OffsetZ = z, GroundHintY = start.Y });
        var mob = game.MobOf(victim)!;
        game.SelectTarget(victim);
        game.ChatInput("/pet attack");
        game.TickForTest(6, 120);
        Check(pet.Target == mob && At(body).DistanceTo(At(victim)) < 4f, $"it runs to its foe, {At(body).DistanceTo(At(victim)):0.0} m away");
        Check(mob.Hp < mob.MaxHp && mob.AggroPet, $"and fights it: {mob.MaxHp - mob.Hp} damage");
        await picture("pets-2-fight", .3);

        // What happens to the pet is shown over the pet, and its owner does not flinch.
        var texts = new List<string>();
        int others = 0, felt = 0;
        bool over = true;
        static float Beside(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();
        game.Combat.PetText += (_, kind, value) =>
        {
            texts.Add($"{kind} {value}");
            over &= game.Feedback.LatestForTest is { } last && Beside(last.At, At(body)) < .5f && Beside(last.At, player.GlobalPosition) > .5f;
        };
        game.Combat.CombatText += (on, _, _) => { if (on == null) others++; };
        game.Combat.DamageReceived += (_, _) => felt++;
        pet.DamageMin = pet.DamageMax = 1;
        for (int i = 0; i < 40 && !(texts.Any(t => t.StartsWith("Damage")) && texts.Any(t => t.StartsWith("Miss"))); i++) { game.TickForTest(1, 10); await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        Check(texts.Any(t => t.StartsWith("Damage")) && texts.Any(t => t.StartsWith("Miss")) && over, $"blows and misses show over the pet: {string.Join(", ", texts.Take(6))}");
        Check(others == 0 && felt == 0 && game.Chat.Texts.Any(t => t.Contains($" missed {pet.Name}.")), "and nothing over its owner");
        Check(game.Chat.Texts.Any(t => t.Contains($"{pet.Name} - ") && t.EndsWith($" damage to {mob.Name}")) && game.Chat.Texts.Any(t => t.Contains($"{mob.Name} - ") && t.EndsWith($" damage to {pet.Name}")), "the chat names who hits whom: " + string.Join(" | ", game.Chat.Texts.TakeLast(6)));
        await picture("pets-2-text", .2);
        game.ChatInput("/pet back off");
        mob.Hp = 0;
        victim.IsAlive = false;
        game.TickForTest(4, 80);
        game.ChatInput("/pet guard here");
        var there = At(body);
        player.TeleportTo(start + new Vector3(-10, .1f, 0));
        game.TickForTest(3, 60);
        Check(At(body).DistanceTo(there) < 2f, "it guards its place");
        game.ChatInput("/pet follow me");
        game.TickForTest(5, 100);
        Check(At(body).DistanceTo(player.GlobalPosition) < 5f, "and comes when it is called");
        player.TeleportTo(start + new Vector3(0, .1f, 0));
        game.ChatInput("/pet sit");
        game.TickForTest(1, 10);
        Check(body.Pose == AvatarAnimState.Sit, "it sits");
        await picture("pets-3-sits", .3);
        game.ChatInput("/pet follow");

        // The spells for it.
        async Task<bool> Cast(string id)
        {
            var spell = AbilityDatabase.Get(id)!;
            for (int i = 0; i < 6; i++)
            {
                me.RestoreAll();
                bool done = false;
                void Note(AbilityDef a) => done |= a.Id == id;
                game.Combat.AbilityCast += Note;
                game.Combat.TryUseAbility(id);
                game.TickForTest(spell.CastTimeSeconds + .5f, 40);
                game.Combat.AbilityCast -= Note;
                if (done) { await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); return true; }
                game.TickForTest(2, 10);
            }
            return false;
        }
        float tall = body.Def.HeightFeet;
        Check(await Cast("magician_tiny_companion") && Mathf.IsEqualApprox(body.Def.HeightFeet, tall / 2) && pet.Resized == .5f, $"Tiny Companion: {tall:0.0} to {body.Def.HeightFeet:0.0} feet");
        await picture("pets-4-tiny", .5);
        await Cast("magician_tiny_companion");
        await Cast("magician_tiny_companion");
        Check(Mathf.IsEqualApprox(body.Def.HeightFeet, tall / 4), "a quarter is the smallest");
        game.ChatInput("/pet guard");
        player.TeleportTo(start + new Vector3(-20, .1f, 0));
        game.TickForTest(.1f, 1);
        float far = At(body).DistanceTo(player.GlobalPosition);
        Check(await Cast("magician_summon_companion") && far > 12 && At(body).DistanceTo(player.GlobalPosition) < 5, $"Summon Companion fetches it from {far:0} m");
        player.TeleportTo(start + new Vector3(0, .1f, 0));
        game.TickForTest(3, 60);
        game.SelectTarget(null);
        Check(await Cast("necromancer_sight_graft") && game.SightForTest.Through == body, "Sight Graft looks through its eyes");
        player.TeleportTo(start + new Vector3(2, .1f, 0));
        game.TickForTest(.2f, 2);
        Check(game.SightForTest.Through == null, "until its owner moves");
        await Cast("necromancer_voice_graft");
        game.ChatInput("Good evening");
        Check(game.Chat.Texts.Last(t => t.Contains("Good evening")).StartsWith(pet.Name), "Voice Graft speaks through it");
        int actors = game.Actors.ActorCount;
        game.ChatInput("/pet get lost");
        game.TickForTest(.2f, 2);
        Check(game.Combat.Pet == null && !game.OwnPets.Any() && game.Actors.ActorCount == actors - 1, "and goes away");

        await Cast("wizard_minor_familiar");
        game.TickForTest(.2f, 2);
        var small = game.OwnPets.SingleOrDefault();
        Check(small is { Def.ModelCode: "imp" } && At(small).DistanceTo(player.GlobalPosition) < 4, $"a familiar has a body: {small?.Name}");
        await picture("pets-5-familiar", .5);
        if (small != null)
        {
            game.SelectTarget(small);
            Check(!game.Combat.AllyPet && !game.GiveToPet(small), "but is nobody's pet");
            game.SelectTarget(null);
        }
        foreach (var e in me.ActiveEffects.Where(e => e.CallsFamiliar).ToList()) me.RemoveEffect(e.Id);
        game.TickForTest(.2f, 2);
        Check(!game.OwnPets.Any(), "and goes with its spell");
        await Slave(game, player, At, picture);
        GD.Print($"PETS world: {_failures} failures");
        me.SetAllAbilities(false);
        return _failures == 0;
    }
}

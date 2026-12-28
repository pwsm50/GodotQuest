using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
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
            Blows();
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
        engine.OrderPet(PetCommand.Attack, foe);
        for (int i = 0; i < 10 && engine.Pet != null; i++) engine.Tick(1);
        Check(foe.Hp < foe.MaxHp && foe.AggroPet, "it fights for them");
        Check(slave.Hp < slave.MaxHp, $"and is hurt for it, {slave.Hp} left");
        int seconds = 10;
        for (; seconds < 600 && engine.Pet != null; seconds++) engine.Tick(1);
        Check(engine.Pet == null && !slave.IsCharmed && slave.Aggroed && !slave.AggroPet && engine.Holds(slave), $"after {seconds} s it broke free and hates them");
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

        // A friend's sort of spell on it, and a weapon.
        pet.Hp = 10;
        var heal = AbilityDatabase.Get("cleric_light_healing")!;
        for (int i = 0; i < 4 && pet.Hp == 10; i++) { game.Combat.TryUseAbility(heal.Id); game.TickForTest(heal.CastTimeSeconds + 3, 60); }
        Check(pet.Hp > 10, $"a healing spell on it works, {pet.Hp} of {pet.MaxHp}");
        var spirit = AbilityDatabase.Get("cleric_courage")!;
        for (int i = 0; i < 4 && !pet.Shown.Any(); i++) { game.Combat.TryUseAbility(spirit.Id); game.TickForTest(spirit.CastTimeSeconds + 3, 60); }
        Check(pet.Shown.Any(e => e.Name == "Courage") && me.ActiveEffects.All(e => e.Name != "Courage"), "and so does a blessing");
        var sword = ItemDatabase.All.Where(i => i.InWorld && i.IsWeapon && !i.IsNoDrop && !i.IsTwoHanded && i.WeaponSkill != "Throwing").MaxBy(i => i.WeaponDamage)!;
        int before = pet.HighestBlow(false);
        me.Inventory.Grant(sword.Id);
        game.Sheet.Open();
        game.Sheet.CellForTest(Array.FindIndex(me.Inventory.Root.Slots, x => x?.Id == sword.Id)).EmitSignal(BaseButton.SignalName.Pressed);
        Check(game.GiveToPet(body) && pet.Items.Contains(sword.Id) && !me.Inventory.AllIds().Contains(sword.Id) && pet.HighestBlow(false) >= before,
            $"it takes {sword.Name}, and hits for up to {pet.HighestBlow(false)} after {before}");
        game.Sheet.Close();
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
        int actors = game.Actors.ActorCount;
        game.ChatInput("/pet get lost");
        game.TickForTest(.2f, 2);
        Check(game.Combat.Pet == null && !game.OwnPets.Any() && game.Actors.ActorCount == actors - 1, "and goes away");
        GD.Print($"PETS world: {_failures} failures");
        me.SetAllAbilities(false);
        return _failures == 0;
    }
}

using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Falls, breath, weight, food, drink and the bank. CAMP_CHECK_SURVIVAL_ONLY=1.</summary>
internal static class SurvivalChecks
{
    internal static async Task Run(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
            GD.Print("SURVIVAL ok: " + message);
        }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        Rules(Check);
        Meals(Check);

        // A real fall, and one that a teleport caused.
        var (player, c) = (world.Player!, game.Character);
        c.SetLevel(30);
        c.RestoreAll();
        var ground = player.GlobalPosition;
        await Wait(.5);
        async Task<int> Drop(float height, bool own)
        {
            c.RestoreAll();
            player.TeleportTo(ground + Vector3.Up * .1f);
            await Wait(.4);
            if (own) player.Launch(Vector3.Up * MathF.Sqrt(2f * 24f * height));
            else player.TeleportTo(ground + Vector3.Up * height);
            int before = c.Hp;
            for (int i = 0; i < 100; i++) { await Wait(.05); if (i > 4 && player.IsGrounded) break; }
            await Wait(.1);
            return before - c.Hp;
        }
        int hurt = await Drop(15f, true);
        Check(hurt is > 10 and < 50, $"a fall of 15 m costs {hurt} health");
        Check(await Drop(15f, false) <= 0, "whoever is put into the air by a teleport lands softly");
        Check(await Drop(1.2f, true) <= 0, "a jump costs nothing");

        // Weight on the character sheet and on the feet.
        c.Inventory.Root.Slots[11] = null;
        game.Combat.AddCoins(4_000_000);
        await Wait(.7);
        Check(c.Overload > 0f && player.MoveSpeedMetersPerSecond < CharacterState.BaseRunSpeedMetersPerSecond, "4,000 platinum slow a character down");
        game.Sheet.Open();
        await Wait(.3);
        await capture("sheet-overloaded");
        game.Sheet.Close();
        game.Combat.TrySpendCoins(4_000_000);
        await Wait(.7);
        Check(c.Overload == 0f, "and without them the load is fine");
        game.UnderWaterForTest = true;
        await Wait(3);
        Check(game.Combat.Breath is > .9f and < 1f, "under water the breath runs out slowly");
        await capture("breath");
        game.UnderWaterForTest = false;
        GD.Print("SURVIVAL passed");
    }

    private static void Rules(Action<bool, string> check)
    {
        check(CombatEngine.FallDamage(5f, 0, 0f) == 0 && CombatEngine.FallDamage(25f, 0, 0f) is > 60 and < 80, "falls hurt from 5 m on");
        check(CombatEngine.FallDamage(25f, 200, 0f) < 8 && CombatEngine.FallDamage(25f, 0, .5f) > CombatEngine.FallDamage(25f, 0, 0f), "Safe Fall softens them and a heavy load makes them worse");
        check(Load.OfCoins(1_234_567) == 1234 + 5 + 6 + 7, "ten coins weigh a pound");
        check(Load.MonkArmorClass(50, 170) == 55 && Load.MonkArmorClass(50, 320) == 0 && Load.MonkArmorClass(50, 1000) < 0, "monks lose their armor bonus with weight");

        var c = new CharacterState(GameplaySession.Sketch("Porter", RaceId.Human, ClassId.Warrior, GenderId.Male));
        var engine = new CombatEngine(c, 1);
        var bag = new InventoryItem { Id = "field_pouch", Slots = new InventoryItem?[6] };
        c.Inventory.Root.Slots[0] = bag;
        ItemDef ration = ItemDatabase.All.First(i => i.IsFood && i.StackLimit >= 20 && i.Weight > 0);
        int before = Load.Carried(c, 0);
        bag.Slots[0] = new InventoryItem { Id = ration.Id, Count = 10 };
        check(Load.Carried(c, 0) - before == 10 * ration.Weight, "a stack in a bag weighs what its items weigh");
        ItemDef light = ItemDatabase.All.First(i => i.BagSlots > 0 && i.Lighter == 100);
        int all = Load.Of(new InventoryItem { Id = light.Id, Slots = [new InventoryItem { Id = ration.Id, Count = 10 }] });
        check(all == light.Weight, $"{light.Name} takes the weight off its contents");
        int agility = c.GetStat(StatId.Agility);
        c.SetCarriedWeight(c.WeightLimit * 3 / 2);
        check(c.RunSpeedPercent == -50f && c.GetStat(StatId.Agility) == agility - agility / 2, "half too much takes half the speed and agility");
        c.SetCarriedWeight(c.WeightLimit * 10);
        check(MathF.Abs(c.RunSpeedPercent + 80f) < .01f, "nobody is stuck in their place");
        c.SetCarriedWeight(0);

        // Breath.
        check(engine.TickBreath(true, CombatEngine.BreathSeconds(c.GetStat(StatId.Stamina)) - 1f) == 0 && engine.Breath > 0f, "there is air for a while");
        check(engine.TickBreath(true, 2f) > 0 && engine.TickBreath(true, 1f) == 0 && engine.TickBreath(true, 1.1f) > 0, "then drowning hurts every two seconds");
        engine.TickBreath(false, .1f);
        check(engine.Breath == 1f, "one breath of air is enough");
        c.AddEffect(new ActiveEffect { Id = "fish", Name = "Enduring Breath", DurationSeconds = 9999, RemainingSeconds = 9999, BreathesWater = true });
        check(engine.TickBreath(true, 9000f) == 0, "Enduring Breath needs no air");
        c.RemoveEffect("fish");
        bool died = false;
        engine.PlayerDied += () => died = true;
        for (int i = 0; i < 200 && !died; i++) engine.TickBreath(true, 2.1f);
        check(died && !c.IsAlive, "and drowning can kill");

        check(new CombatEngine(new CharacterState(GameplaySession.Sketch("Scales", RaceId.Iksar, ClassId.Warrior, GenderId.Male)), 1) is not null
            && SkillDatabase.StartingSwimming(RaceId.Iksar) == 100, "the Iksar swim from birth");
    }

    private static void Meals(Action<bool, string> check)
    {
        var c = new CharacterState(GameplaySession.Sketch("Cook", RaceId.Human, ClassId.Cleric, GenderId.Male));
        var engine = new CombatEngine(c, 1);
        var said = new List<string>();
        engine.Message += said.Add;
        var pack = c.Inventory;
        pack.Store("bread_cakes", 2);
        pack.Store("skin_of_milk", 1);
        ItemDef bread = ItemDatabase.Get("bread_cakes")!;
        check(bread is { IsFood: true, MealSeconds: 30 * 144 } && ItemDatabase.Get("skin_of_milk")!.IsDrink, "bread is food and milk a drink");
        ItemUse Use(string id) { int at = Array.FindIndex(pack.Root.Slots, s => s?.Id == id); return ItemUse.Carried(pack, pack.Root, at)!; }
        int Count(string id) => pack.AllIds().Count(i => i == id);

        for (int i = 0; i < 59 * 60; i++) engine.TickAppetite(1f);
        check(Count("bread_cakes") == 2 && !c.Appetite.IsHungry, "nobody eats before they are hungry");
        for (int i = 0; i < 180; i++) engine.TickAppetite(1f);
        check(Count("bread_cakes") == 1 && Count("skin_of_milk") == 0 && !c.Appetite.IsHungry && !c.Appetite.IsThirsty, "then they eat and drink from their bags");
        check(said.Any(s => s.Contains("eat Bread Cakes")) && said.Contains("You are low on food.") && said.Contains("You are out of drink."), "and are told what runs low");
        check(engine.TryUseItem(Use("bread_cakes")) && Count("bread_cakes") == 0 && c.Appetite.IsFull(false), "a right-click eats at once");
        pack.Store("bread_cakes", 1);
        check(!engine.TryUseItem(Use("bread_cakes")) && Count("bread_cakes") == 1 && said[^1] == "You could not possibly eat any more.", "but not on a full stomach");

        // Hunger's end, then food again.
        pack.Take("bread_cakes");
        for (int i = 0; i < 6 * 3600; i++) engine.TickAppetite(1f);
        check(c.Appetite.IsStarving && said.Contains("You are hungry.") && said.Contains("You are thirsty.") && c.Endurance == 0, "without anything endurance runs out");
        c.SpendMana(c.Mana);
        engine.Tick(9f);
        check(c.IsAlive && c.Mana == 0, "and mana stays away, but nobody starves to death");
        pack.Store("bread_cakes", 4);
        pack.Store("skin_of_milk", 4);
        for (int i = 0; i < 300; i++) engine.TickAppetite(1f);
        engine.Tick(9f);
        check(!c.Appetite.IsStarving && c.Mana > 0 && c.Endurance > 0, "a meal brings both back");
        check(Appetite.Rate(RaceId.Ogre) == 2f && Appetite.Rate(RaceId.Gnome) == 1f, "big eaters need twice as much");

        // The bonuses of the next meal.
        ItemDef feast = ItemDatabase.All.First(i => i.IsFood && i.Stat("STR") > 0);
        int strength = c.GetStat(StatId.Strength);
        c.SetMeals(feast, null);
        check(c.GetStat(StatId.Strength) == strength + feast.Stat("STR"), $"{feast.Name} strengthens as the next meal");
        c.SetMeals();

        // Alcohol.
        ItemDef ale = ItemDatabase.All.First(i => i.IsAlcohol && i.Click == null && i.StackLimit > 1);
        Array.Clear(pack.Root.Slots);
        pack.StoreAt(pack.Root, 0, ale.Id, ale.StackLimit);
        int wisdom = c.GetStat(StatId.Wisdom);
        c.SetSkill(SkillDatabase.AlcoholTolerance, 0);
        for (int i = 0; i < 5; i++) engine.TryUseItem(Use(ale.Id));
        check(engine.Drunkenness is >= 4 and <= 6 && c.GetStat(StatId.Wisdom) <= wisdom - 32 && c.GetStat(StatId.Strength) > strength && engine.Stagger > 0f, $"{ale.Name} makes strong, dull and unsteady");
        for (int i = 0; i < 1500 * 4; i++) { c.TickEffects(.25f); engine.TickAlcohol(); }
        check(engine.Drunkenness == 0 && c.GetStat(StatId.Wisdom) == wisdom && engine.Stagger == 0f, "and wears off");
        check(CombatEngine.DrinkSeconds(0) == 240f && CombatEngine.DrinkSeconds(255) is > 8.9f and < 9.1f, "sooner with tolerance");

        // Older saves know nothing of hunger.
        c.Appetite.Restore(null, float.NaN);
        check(!c.Appetite.IsHungry && !c.Appetite.IsThirsty, "older characters start fed");
    }
}

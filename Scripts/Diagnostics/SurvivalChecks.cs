using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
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
        BankRules(Check);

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
        await BankByHand(game, Check, capture);
        GD.Print("SURVIVAL passed");
    }

    /// <summary>Every banker of a real zone, a dive in its water and a fall. CAMP_CHECK_SURVIVAL_ONLY=a zone.</summary>
    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        bool passed = true;
        void Check(bool ok, string message) { GD.Print($"SURVIVAL {(ok ? "ok  " : "FAIL")} {world.ZoneCode}: {message}"); passed &= ok; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var (player, c) = (world.Player!, game.Character);
        c.SetLevel(30);
        c.RestoreAll();
        var start = player.GlobalPosition;
        player.SetTestInput(Vector2.Zero);
        await Wait(1);
        // A bridge or a roof in the way would spoil a throw or a dive.
        float Roof(Vector3 from, float most)
        {
            using var ray = PhysicsRayQueryParameters3D.Create(from, from + Vector3.Up * most, 1);
            var hit = world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(ray);
            return hit.Count == 0 ? most : hit["position"].AsVector3().Y - from.Y;
        }
        string Where() => $"at {player.GlobalPosition}, {(player.IsSwimming ? "swimming" : player.IsGrounded ? "on the ground" : "in the air")}, {c.Hp} of {c.MaxHp} health";
        float WaterTop()
        {
            var at = player.GlobalPosition + Vector3.Up * .2f;
            while (at.Y < player.GlobalPosition.Y + 80f && world.Water!.Contains(at)) at.Y += .1f;
            return at.Y;
        }
        GD.Print($"SURVIVAL {world.ZoneCode}: starts {Where()}, {Roof(start + Vector3.Up * 2f, 30f) + 2f:0} m of room above");

        player.Launch(Vector3.Up * MathF.Sqrt(2f * PlayerController.Gravity * 12f));
        await Wait(3);
        Check(player.IsGrounded || player.IsSwimming, $"thrown 12 m up at the start, landed with {c.MaxHp - c.Hp} damage {Where()}");
        c.RestoreAll();

        foreach (SpawnedNpc banker in game.Content.Npcs.Where(n => n.Def.IsBanker))
        {
            float floor = world.ClosestFloor(banker.WorldX, banker.WorldZ, banker.WorldY, 3f, float.NaN);
            player.TeleportTo(new Vector3(banker.WorldX + MathF.Sin(banker.Yaw) * 1.5f, banker.WorldY + .3f, banker.WorldZ + MathF.Cos(banker.Yaw) * 1.5f));
            await Wait(.7);
            game.SelectTarget(banker);
            game.TryTalkForTest();
            await Wait(.1);
            if (game.Dialog.IsShowing) game.Dialog.CloseDialog();
            if (!game.Bank.Visible) game.OpenBank(banker);
            await Wait(.2);
            Check(banker.IsAlive && MathF.Abs(banker.WorldY - floor) < .6f && game.Bank.Visible,
                $"{banker.Name} at {banker.WorldX:0}, {banker.WorldY:0}, {banker.WorldZ:0} opens the bank, feet {banker.WorldY - floor:0.0} m from the floor");
            await capture($"bank-{world.ZoneCode}-{banker.Def.NpcTypeId}");
            game.CloseBank();
            game.Sheet.Close();
        }

        if (world.Water != null)
        {
            var (bed, surface) = CombatFeelChecks.DeepWater(world, (floor, top) => Roof(floor + Vector3.Up * .3f, top - floor.Y + 3f) >= top - floor.Y + 3f);
            GD.Print($"SURVIVAL {world.ZoneCode}: water {surface - bed.Y:0.0} m deep at {bed.X:0}, {bed.Z:0}");
            if (surface - bed.Y > 3.5f)
            {
                player.TeleportTo(bed + Vector3.Up * .2f);
                await Wait(4);
                Check(player.IsUnderWater && game.Combat.Breath is > .8f and < .99f, $"the breath runs under water ({game.Combat.Breath:P0})");
                await capture($"breath-{world.ZoneCode}");
                player.SetTestInput(Vector2.Zero, jumpHeld: true);
                for (int i = 0; i < 250 && player.IsUnderWater; i++) await Wait(.1);
                await Wait(1);
                Check(!player.IsUnderWater && game.Combat.Breath == 1f, $"and is back at the surface, {surface - player.GlobalPosition.Y:0.0} m above the feet, breath {game.Combat.Breath:P0}, {Where()}");
                player.SetTestInput(new Vector2(0, 1));
                await Wait(3);
                // Pools of different heights meet in Ak'Anon, where swimming level leads under the higher one.
                Check(!player.IsUnderWater || WaterTop() > surface + .5f, $"swimming along the surface needs no air, {Where()}, the water there reaches up to {WaterTop():0.0}");
                player.SetTestInput(Vector2.Zero);
                player.TeleportTo(bed + Vector3.Up * MathF.Min(surface - bed.Y + 20f, Roof(bed + Vector3.Up * .3f, 40f) - 2.5f));
                int hp = c.Hp;
                await Wait(3);
                Check(c.Hp >= hp, $"a fall into it does not hurt ({hp} health before), {Where()}");
            }
        }
        player.TeleportTo(start);
        GD.Print($"SURVIVAL {world.ZoneCode} {(passed ? "passed" : "failed")}");
        return passed;
    }

    private static void BankRules(Action<bool, string> check)
    {
        var here = new HashSet<int>();
        foreach (string zone in ZonePopulation.Codes.Append("gfaydark"))
            foreach (NpcDef npc in ZonePopulation.Merge(zone, zone, ClassicZoneContentDatabase.GetZone(zone)).Npcs)
            {
                here.Add(npc.NpcTypeId);
                foreach (int type in npc.Point?.Group.Entries.Select(e => e.Type) ?? []) here.Add(type);
            }
        var missing = Bankers.All.Where(b => !here.Contains(b)).ToList();
        check(missing.Count == 0, $"all {Bankers.All.Count()} bankers stand somewhere{(missing.Count > 0 ? ": not " + string.Join(", ", missing) : "")}");

        var pack = new Inventory();
        var vault = new Vault().Settle();
        ItemDef bound = ItemDatabase.All.First(i => i.IsNoDrop && i.Kind == ItemKind.Other && i.BagSlots == 0 && i.StackLimit <= 1);
        pack.StoreAt(pack.Root, 0, bound.Id);
        pack.StoreAt(pack.Root, 1, "bone_chip", 5);
        pack.StoreAt(pack.Root, 2, "field_pouch");
        check(!pack.Move(pack.Root, 1, vault.Own, 0), "a closed bank takes nothing");
        pack.Vault = vault;
        check(pack.Move(pack.Root, 0, vault.Own, 0) && !pack.Move(vault.Own, 0, vault.Shared, 0), "No Drop items go into the bank, but not into the shared places");
        InventoryItem pouch = pack.Root.Slots[2]!;
        check(pack.Split(pack.Root, 1, vault.Shared, 0, 2) && pack.Move(pack.Root, 2, vault.Shared, 1) && !pack.Move(vault.Own, 0, pouch, 0), "nor into a bag there");
        check(pack.Holds(pouch) && !pack.AllIds().Contains("field_pouch"), "what is there is no longer carried");
        pack.Vault = null;
        check(!pack.Holds(pouch), "and out of reach without a banker");

        // Two characters of one player.
        CharacterSave Save(string world, Vault? bank) => new() { World = world, Bank = bank };
        vault.Stamped();
        var first = Save("", vault);
        var second = Save("", null);
        var copy = System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(first))!;
        check(vault.SharedStamp == 1 && copy.Bank!.Shared.Slots[0]!.Count == 2 && copy.Bank.Own.Slots[0]!.Id == bound.Id, "a save keeps the bank");
        var other = new Vault().Settle();
        other.Share([copy.Bank, null]);
        check(other.Shared.Slots[0]!.Count == 2 && other.IsEmpty, "another character finds the shared things and not the rest");
        other.Shared.Slots[0] = null;
        other.Stamped();
        vault.Share([other]);
        check(other.SharedStamp == 2 && vault.Shared.Slots[0] == null && vault.Own.Slots[0] != null, "and what one takes is gone for both");
        check(Vault.HandOver(first, [first, second, Save("elsewhere", null)]) == second && second.Bank!.Shared.Slots[1]?.Id == "field_pouch" && Vault.HandOver(first, [first, second]) == null,
            "a deleted character leaves the shared things to another");
        check(new Vault { Own = new() { Slots = [] }, Copper = -5 }.Settle() is { Copper: 0, Own.Slots.Length: Vault.OwnPlaces }, "a damaged bank is mended");
    }

    private static async Task BankByHand(GameplaySession game, Action<bool, string> check, Func<string, Task> capture)
    {
        async Task Frames() { for (int i = 0; i < 4; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        void Click(Button b, Key key = Key.None)
        {
            void Hold(bool down)
            {
                if (key == Key.None) return;
                Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = down });
                Input.FlushBufferedEvents();
            }
            var at = b.GetGlobalRect().GetCenter();
            Hold(true);
            foreach (var e in new InputEvent[] { new InputEventMouseMotion { Position = at, GlobalPosition = at },
                new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = true, ButtonMask = MouseButtonMask.Left },
                new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left } }) game.GetViewport().PushInput(e, true);
            Hold(false);
        }
        var (pack, vault, player) = (game.Character.Inventory, game.Character.Vault, game.GetViewport());
        Array.Clear(pack.Root.Slots);
        pack.StoreAt(pack.Root, 0, "bone_chip", 7);
        pack.StoreAt(pack.Root, 1, "field_pouch");
        pack.Root.Slots[1]!.Slots[0] = new InventoryItem { Id = "silk_thread", Count = 3 };
        SpawnedNpc banker = game.Content.Npcs.First(n => n.Def.IsBanker);
        check(banker.Name == "Banker Willaen", $"{banker.Name} keeps the bank of Greater Faydark");
        CampCheck.Game.Content.Expansions.Set(CampCheck.Game.Content.Expansions.Luclin);
        var home = game.SpotForTest;
        game.SpotForTest = new Vector3(banker.WorldX, banker.WorldY + .2f, banker.WorldZ + 2f);
        game.SelectTarget(banker);
        game.TryTalkForTest();
        await Frames();
        check(game.Bank.Visible && game.Sheet.IsOpen, "hailing a banker opens the bank next to the inventory");
        Click(game.Sheet.CellForTest(0));
        Click(game.Bank.OwnForTest(3));
        check(vault.Own.Slots[3]?.Count == 7 && pack.Root.Slots[0] == null, "one click picks up, the next puts it into the bank");
        Click(game.Sheet.CellForTest(1));
        Click(game.Bank.OwnForTest(3));
        check(vault.Own.Slots[3]?.Id == "field_pouch" && pack.Root.Slots[1]?.Id == "bone_chip", "an occupied place trades");
        Click(game.Sheet.CellForTest(1), Key.Ctrl);
        game.Sheet.PromptForTest.FieldForTest.Text = "2";
        game.Sheet.PromptForTest.FieldForTest.EmitSignal(LineEdit.SignalName.TextSubmitted, "2");
        Click(game.Bank.SharedForTest(1));
        check(vault.Shared.Slots[1]?.Count == 2 && pack.Root.Slots[1]?.Count == 5, "Ctrl-click puts a part into the shared places");
        game.Combat.AddCoins(1234 - game.Combat.CoinsCopper);
        game.Bank.CoinForTest(0).Text = "1";
        Click(game.Bank.DepositForTest);
        check(vault.Copper == 1000 && game.Combat.CoinsCopper == 234, "coins go into the bank");
        await Frames();
        await capture("bank");
        game.Sheet.ToggleBag(vault.Own.Slots[3]!);
        await Frames();
        check(game.Sheet.BagWindows.Count == 1, "a bag opens in the bank");
        Click(game.Sheet.CellForTest(1));
        Click(game.Bank.OwnForTest(3));
        check(vault.Own.Slots[3]?.Id == "field_pouch" && pack.Root.Slots[1] == null && vault.Own.Slots[3]!.Contents().Any(i => i.Id == "bone_chip" && i.Count == 5), "and takes what is put on its icon");
        Click(game.Bank.WithdrawForTest);
        check(vault.Copper == 0 && game.Combat.CoinsCopper == 1234, "and out again, all of them without an amount");
        game.Sheet.CarryCoins(1200);
        Click(game.Bank.OwnForTest(0));
        check(vault.Copper == 1200 && game.Combat.CoinsCopper == 34, "coins on the pointer go into the bank with a click");
        game.Sheet.CarryCoins(1200, true);
        Click(game.Sheet.CellForTest(1));
        check(vault.Copper == 0 && game.Combat.CoinsCopper == 1234, "and out of it");
        game.SpotForTest += new Vector3(30f, 0f, 0f);
        for (int i = 0; i < 4; i++) await Frames();
        check(!game.Bank.Visible && game.Sheet.BagWindows.Count == 0 && pack.Vault == null, "walking away closes the bank and the bags in it");
        game.Sheet.Close();
        game.SpotForTest = home;
        await LeaveChecks.Run(game, check);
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

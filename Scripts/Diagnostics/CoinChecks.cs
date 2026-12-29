using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Coin pictures beside money. Part of CAMP_CHECK_INVENTORY_ONLY=1, alone with =coins.</summary>
internal static class CoinChecks
{
    /// <summary>Coins on the pointer: from the purse and the bank to the ground, a creature, a trade and back. Part of <see cref="DropChecks"/>.</summary>
    internal static async Task Carry(GameplaySession game, Action<bool, string> Check, Action<Control, MouseButton> click, Action world, Action<Vector2> point, Func<Task> frames, Func<string, Task> capture)
    {
        var (sheet, combat, sure, prompt) = (game.Sheet, game.Combat, game.SureForTest, game.Sheet.CoinPromptForTest);
        var pack = game.Character.Inventory;
        combat.TrySpendCoins(combat.CoinsCopper);
        combat.AddCoins(12_345);
        sheet.Open();
        await frames();
        var money = sheet.MoneyForTest;
        void Left(Control on) => click(on, MouseButton.Left);
        void Enter(int p, int g, int s, int c)
        {
            Left(money);
            foreach (var (n, i) in new[] { p, g, s, c }.Select((n, i) => (n, i))) prompt.CoinForTest(i).Text = n > 0 ? n.ToString() : "";
        }
        string Shown() => Coins.Without(money.Text);

        Enter(0, 0, 0, 0);
        Check(prompt.Visible && !sheet.IsCarrying, "a click on the money asks how much");
        Left(prompt.TakeForTest);
        Check(prompt.Visible, "nothing is no answer");
        prompt.CoinForTest(1).Text = "999";
        prompt.CoinForTest(1).EmitSignal(LineEdit.SignalName.TextChanged, "999");
        Check(prompt.CoinForTest(0).Text == "12" && prompt.CoinForTest(3).Text == "5", "nobody takes more than they have");
        await capture("coins-ask");
        Enter(0, 0, 0, 0);
        prompt.Close();
        var font = money.GetThemeFont("font");
        float last = font.GetStringSize("  " + money.Text.Split("  ")[3], fontSize: money.GetThemeFontSize("font_size")).X;
        var spot = money.GetGlobalRect();
        var copper = spot.Position + new Vector2(spot.Size.X * (1 - last / money.Size.X / 2), spot.Size.Y / 2);
        point(copper);
        var view = game.GetViewport();
        foreach (bool down in new[] { true, false }) view.PushInput(new InputEventMouseButton { Position = copper, GlobalPosition = copper, ButtonIndex = MouseButton.Left, Pressed = down }, true);
        Check(prompt.Visible && view.GuiGetFocusOwner() == prompt.CoinForTest(3), "a click on the copper asks for copper first");
        prompt.Close();

        Enter(2, 3, 0, 0);
        Left(prompt.TakeForTest);
        Check(sheet.CarriedCoins == 2300 && combat.CoinsCopper == 12_345 && Shown() == Currency.Format(10_045, true), $"the coins are on the pointer, and the line shows the rest ({Shown()})");
        await frames();
        await capture("coins-pointer");
        var copy = System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(new CharacterSave { Copper = combat.CoinsCopper }))!;
        Check(copy.Copper == 12_345, "a save still has them in the purse");
        Left(money);
        Check(!sheet.IsCarrying && Shown() == Currency.Format(12_345, true), "a click on the money puts them back");
        Enter(1, 0, 0, 0); Left(prompt.TakeForTest);
        Check(sheet.PutBack() && !sheet.IsCarrying && combat.CoinsCopper == 12_345, "Escape does as well");
        Enter(1, 0, 0, 0); Left(prompt.TakeForTest);
        Left(sheet.CellForTest(5));
        Check(!sheet.IsCarrying && combat.CoinsCopper == 12_345, "and a click on an inventory slot");
        Enter(1, 0, 0, 0); Left(prompt.TakeForTest);
        sheet.Close();
        Check(!sheet.IsCarrying && combat.CoinsCopper == 12_345, "and closing the window");
        sheet.Open();
        await frames();
        Enter(12, 0, 0, 0); Left(prompt.TakeForTest);
        combat.TrySpendCoins(1000);
        sheet.UpdateBag();
        Check(!sheet.IsCarrying && combat.CoinsCopper == 11_345, "coins that were spent elsewhere leave the pointer");
        combat.AddCoins(1000);

        // The ground.
        int lying = game.Dropped.Count;
        Enter(1, 0, 5, 0); Left(prompt.TakeForTest);
        world();
        Check(sure.Visible && sure.TitleForTest == $"Drop {Coins.Of(1050)}?" && combat.CoinsCopper == 12_345, "over the ground the game asks first");
        await capture("coins-drop");
        Left(sure.NoForTest);
        Check(!sheet.IsCarrying && combat.CoinsCopper == 12_345 && game.Dropped.Count == lying, "no keeps them");
        Enter(1, 0, 5, 0); Left(prompt.TakeForTest);
        world();
        Left(sure.YesForTest);
        var (number, thing) = game.Dropped.MaxBy(d => d.Key);
        Check(!sheet.IsCarrying && combat.CoinsCopper == 11_295 && game.Dropped.Count == lying + 1 && thing.Copper == 1050, "yes puts them there");
        Check(!game.GroundWordsForTest(game.DroppedThingForTest(number)).Any(), "in a bag that does not say what it holds");
        var saved = System.Text.Json.JsonSerializer.Deserialize<WorldSave>(System.Text.Json.JsonSerializer.Serialize(game.CaptureWorld("test")))!;
        Check(saved.Dropped!.Count(d => d.Copper == 1050) == 1, "the zone's save has them");
        game.PickUp(game.DroppedThingForTest(number));
        Check(sheet.CarriedCoins == 1050 && combat.CoinsCopper == 12_345 && game.Dropped.Count == lying, "picked up they are on the pointer");
        Left(sheet.DeleteForTest);
        Check(sure.Visible && sure.TitleForTest == $"Destroy {Coins.Of(1050)}?", "the button that destroys asks");
        Left(sure.YesForTest);
        Check(!sheet.IsCarrying && combat.CoinsCopper == 11_295, "and destroys them");

        // The bank.
        var vault = game.Character.Vault;
        int stored = vault.Copper;
        vault.Copper = 5000;
        pack.Vault = vault;
        var kept = game.Bank.MoneyForTest(true);
        game.Bank.Open(vault, "Banker", true);
        // The game only moves money while a banker is there, so this counts what it is told.
        int moved = 0;
        void Count(int copper) => moved += copper;
        sheet.CoinsBanked += Count;
        await frames();
        Left(kept); prompt.CoinForTest(0).Text = "3"; Left(prompt.TakeForTest);
        await frames();
        Check(sheet.CarriedCoins == 3000 && Coins.Without(kept.Text) == Currency.Format(2000, true) && Shown() == Currency.Format(11_295, true), "coins come out of the bank onto the pointer");
        await capture("coins-from-bank");
        world();
        Check(!sure.Visible && sheet.CarriedCoins == 3000, "from there they do not go on the ground");
        Left(kept);
        Check(!sheet.IsCarrying && moved == 0, "but back");
        Left(kept); prompt.CoinForTest(0).Text = "3"; Left(prompt.TakeForTest);
        Left(money);
        Check(!sheet.IsCarrying && moved == -3000, "or into the purse");
        Enter(4, 0, 0, 0); Left(prompt.TakeForTest);
        Left(kept);
        Check(!sheet.IsCarrying && moved == 1000, "and coins of the purse go into the bank");
        sheet.CoinsBanked -= Count;
        game.Bank.Hide();
        (pack.Vault, vault.Copper) = (null, stored);

        // To a creature.
        pack.Handing = new InventoryItem { Slots = new InventoryItem?[GiveWindow.Places] };
        game.Giving.Open("Guard");
        await frames();
        Enter(1, 2, 0, 0); Left(prompt.TakeForTest);
        Left(game.Giving.CellForTest(1));
        Check(!sheet.IsCarrying && game.Giving.Copper == 1200 && combat.CoinsCopper == 11_295, "a click into the window for giving fills in the coins");
        Enter(1, 2, 0, 0); Left(prompt.TakeForTest);
        Left(game.Giving.CoinForTest(2));
        Check(!sheet.IsCarrying && game.Giving.Copper == 2400, "more come on top");
        await capture("coins-given");
        game.Giving.Hide();
        pack.Handing = null;
        combat.TrySpendCoins(combat.CoinsCopper);
        combat.AddCoins(1_234_321);
        sheet.UpdateBag();
    }

    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Func<string, Task> capture)
    {
        // As it is shown, with the first letter of the metal in brackets for each coin.
        static string Seen(string text) => Coins.In(text).Replace(Coins.Copper, "(c)").Replace(Coins.Silver, "(s)").Replace(Coins.Gold, "(g)").Replace(Coins.Platinum, "(p)");
        foreach (var (text, seen) in new[]
        {
            ("You receive 1,234p  2g  3s  4c.", "You receive (p)1,234p  (g)2g  (s)3s  (c)4c."),
            ("You loot 5s.", "You loot (s)5s."),
            ("Quest complete: Rats — +120 XP, +5g.", "Quest complete: Rats — +120 XP, +(g)5g."),
            ("[Dana] selling bone chips 75pp a stack, 2g each", "[Dana] selling bone chips (p)75pp a stack, (g)2g each"),
            ("Bring me 20 gold pieces and 5 platinum.", "Bring me (g)20 gold pieces and (p)5 platinum."),
            ("one gold piece", "one (g)gold piece"),
            ("Reuse in 5s. It lasts 30s or 2.5s, 5s timer started", "Reuse in 5s. It lasts 30s or 2.5s, 5s timer started"),
            ("You loot 2 gold rings, a Gold Coin and 3 potions at 12 mana", "You loot 2 gold rings, a Gold Coin and 3 potions at 12 mana"),
        }) Check(Seen(text) == seen, $"\"{text}\" shows as \"{Seen(text)}\"");
        Check(Currency.Format(1_234_056) == "1,234p  5s  6c" && Currency.Format(0) == "0c" && Currency.Format(5, true) == "0p  0g  0s  5c", "platinum comes first and copper last");
        var fee = new Game.Quests.Exchange { Wants = [], Copper = 1234 };
        Check(Game.Quests.QuestRecord.IdOf(7, "qeynos", fee) == "qeynos|7|4c  3s  2g  1p", "notes of quests in older saves are still found");
        string wallet = Coins.Of(1234, true);
        Check(Coins.In(wallet) == wallet && Coins.Without(wallet) == Currency.Format(1234, true), "an amount never gets its coins twice, and loses them again");

        foreach (var (name, font) in new[] { ("plain", Folio.Typeface(false, false, 0)), ("bold", Folio.Typeface(false, true, 0)), ("serif", Folio.Typeface(true, false, 0)), ("heading", CourtTheme.Serif()), ("chat", ThemeDB.FallbackFont) })
            Check(new[] { Coins.Copper, Coins.Silver, Coins.Gold, Coins.Platinum }.All(c => MathF.Abs(font.GetStringSize(c, fontSize: 100).X - 85) < 6)
                && MathF.Abs(font.GetStringSize("5g", fontSize: 40).Y - font.GetStringSize(Coins.In("5g"), fontSize: 40).Y) < .5f, $"the {name} font has the four coins, and no line gets higher");

        game.Combat.AddCoins(1_234_321);
        var pack = game.Character.Inventory;
        game.ChatInput("/say WTS bone chips 75pp a stack or 3g 5s each");
        game.Chat.Write(ChatKind.Loot, $"You receive {Currency.Format(4321)}.", DateTimeOffset.Now);
        game.Chat.Write(ChatKind.System, "Reuse in 5s.", DateTimeOffset.Now);
        var feed = game.Chat.PanelsForTest[0].GetChildren().OfType<RichTextLabel>().First();
        string shown = feed.GetParsedText();
        Check(shown.Contains($"You receive {Coins.Of(4321)}.") && shown.Contains("Reuse in 5s."), "chat shows the coins");
        Check(game.Chat.Texts.Any(t => t.Contains($"You receive {Currency.Format(4321)}.")) && game.Chat.Texts.All(t => Coins.Without(t) == t), "and keeps the plain text");

        game.Sheet.Open();
        await capture("coins-sheet");
        var view = game.GetViewport();
        var money = game.Sheet.MoneyForTest;
        // The load is weighed anew every now and then.
        for (int i = 0; i < 50 && (i < 3 || !game.Character.GetAttributeLines().First(l => l.Key == "WEIGHT").Parts.Any(p => p.Source == "Coins")); i++) await game.ToSignal(game.GetTree().CreateTimer(.1), SceneTreeTimer.SignalName.Timeout);
        var over = money.GetGlobalRect().GetCenter() + new Vector2(money.GetGlobalRect().Size.X / 4, 0);
        view.PushInput(new InputEventMouseMotion { Position = over, GlobalPosition = over }, true);
        await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        int purse = game.Combat.CoinsCopper;
        string weights = HoverCard.CardsForTest(game) is [var told] ? string.Join("\n", told.FindChildren("*", "Label", true, false).OfType<Label>().Select(l => l.Text)) : "";
        var share = game.Character.GetAttributeLines().First(l => l.Key == "WEIGHT").Parts.First(p => p.Source == "Coins");
        Check(purse == 1_234_321 && weights.Contains("124 pounds") && weights.Contains($"{Coins.Platinum} 1,234 Platinum\n123.4") && weights.Contains($"{Coins.Copper} 1 Copper\n0.1")
            && Math.Abs(share.Amount - 124) < .01, $"the pointer over the money tells what it weighs, as the sheet counts it ({share.Amount}): {weights.Replace('\n', ' ')}");
        await capture("coins-weight");
        HoverCard.Hide(game);
        game.Sheet.Close();
        game.Bank.Open(game.Character.Vault, "Banker", true);
        await capture("coins-bank");
        game.Bank.Hide();
        game.Giving.Open("Guard");
        await capture("coins-give");
        game.Giving.Hide();
        // The game only has this one on a server.
        var trade = new TradeWindow(game.Sheet, pack, () => game.Combat.CoinsCopper);
        game.AddChild(trade);
        trade.Open(pack, 1, "Friend");
        trade.Show([], 54321, false);
        await capture("coins-trade");
        trade.QueueFree();
        game.Skills.Teach("Trainer", 1);
        await capture("coins-skills");
        game.Skills.Hide();
        game.Vendor.Open("CLERIC", "Merchant");
        await capture("coins-shop");
        game.Vendor.Close();
        HoverCard.Show(game.Chat.PanelsForTest[0], ItemCards.For(game.Character, ItemDatabase.All.First(i => i.ValueCopper > 1000 && i.IsWeapon)));
        await capture("coins-tooltip");
        HoverCard.Hide(game.Chat.PanelsForTest[0]);
    }
}

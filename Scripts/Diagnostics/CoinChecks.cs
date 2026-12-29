using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Coin pictures beside money. Part of CAMP_CHECK_INVENTORY_ONLY=1, alone with =coins.</summary>
internal static class CoinChecks
{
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

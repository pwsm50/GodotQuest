using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Nothing may come out twice, and nobody gets behind a closed expansion. ItemRuleChecks runs Rules, InventoryChecks runs Ways,
/// and OnlineChecks runs the rest with a real server. docs/reference/duplication.md
/// </summary>
internal static class DupeChecks
{
    /// <summary>Charges, bags and coins. Needs no world.</summary>
    internal static void Rules(Action<bool, string> Check, CharacterState who)
    {
        var wand = ItemDatabase.All.First(i => i.Click is { Charges: > 3, UsedUp: false } && i.StackLimit <= 1 && i.ValueCopper > 100 && i.BagSlots == 0 && !i.IsNoDrop && !i.IsNoRent && !i.IsLore);
        var pack = who.Inventory;
        InventoryItem?[] Full() => Enumerable.Range(0, 12).Select(_ => (InventoryItem?)new InventoryItem { Id = "short_sword_of_the_ykesha" }).ToArray();
        pack.Root = new() { Slots = Full() };
        pack.Receive(new() { Id = wand.Id, Used = 3 });
        Check(pack.Waiting == 1 && pack.AllIds().Contains(wand.Id), "a used wand waits for a free place");
        var saved = System.Text.Json.JsonSerializer.Deserialize<Inventory>(System.Text.Json.JsonSerializer.Serialize(pack))!;
        saved.Root.Slots[4] = null;
        saved.Recover();
        Check(saved.Root.Slots[4] is { Used: 3 } && saved.Waiting == 0, "and comes in with its spent charges, not as good as new");
        Check(pack.Take(wand.Id, out int used) && used == 3 && pack.Waiting == 0, "it can be handed over while it waits");

        // A spell from the bag takes a moment, and meanwhile the bag goes into a trade.
        var bag = new InventoryItem { Id = "field_pouch", Slots = new InventoryItem?[ItemDatabase.Get("field_pouch")!.BagSlots] };
        bag.Slots[0] = new() { Id = wand.Id };
        pack.Root = new() { Slots = [bag, null] };
        var use = ItemUse.Carried(pack, bag, 0)!;
        Check(use.Left() > 0, "a wand in a bag can be used");
        pack.OpenOffer(8);
        pack.Move(pack.Root, 0, pack.Offer!, 0);
        Check(use.Left() == 0 && ItemUse.Carried(pack, bag, 0) == null, "but not once its bag lies in a trade");
        pack.Move(pack.Offer!, 0, pack.Root, 0);
        pack.CloseOffer();
        Check(use.Left() > 0, "and again when it is back");

        // Of two bags of a kind the empty one goes, and nothing is lost with a full one.
        var empty = new InventoryItem { Id = bag.Id, Slots = new InventoryItem?[bag.Slots.Length] };
        pack.Root = new() { Slots = [bag, empty, null] };
        Check(pack.Take(bag.Id) && pack.Root.Slots[0] == bag && pack.Root.Slots[1] == null, "the empty one of two bags is handed over");
        Check(pack.Take(bag.Id) && pack.AllIds().SequenceEqual([wand.Id]), "what is in the last one stays");

        // A merchant who has a few of something does not make a spent one new.
        var shops = new Shops();
        foreach (var (type, found) in MerchantStock.Source.Npcs)
        {
            if (!MerchantStock.Source.Limits.TryGetValue(found[0], out var few) || few.Keys.Select(DroppedItems.FindId).FirstOrDefault(i => i != null && ItemDatabase.Get(i) is { IsNoDrop: false, IsNoRent: false }) is not { } id) continue;
            var def = new NpcDef { Name = "a merchant", Kind = NpcKind.Merchant, SourceType = type };
            int all = MerchantStock.Limits("somewhere", def)[id];
            shops.Take("m", "somewhere", def, id, all, 0);
            shops.Give("m", "somewhere", def, id, 1, 2);
            Check(shops.Take("m", "somewhere", def, id, 1, 0) == 0 && shops.Take("m", "somewhere", def, id, 1, 2) == 1, "a merchant keeps a spent one apart from the new ones that they ran out of");
            break;
        }

        var purse = new CombatEngine(who, 5);
        purse.AddCoins(int.MaxValue - 5);
        purse.AddCoins(1000);
        Check(purse.CoinsCopper == int.MaxValue, "a full purse does not run over");
    }

    /// <summary>Binds, spells, items and corpses that lead behind a closed expansion.</summary>
    internal static void Ways(GameplaySession game, Action<bool, string> Check)
    {
        int open = Expansions.Open;
        var (bind, gone) = (game.QuestRecord.Bind, new List<string>());
        var listeners = game.PortsForTest;
        game.PortsForTest = port => gone.Add(port.Zone);
        try
        {
            Expansions.Set(Expansions.Luclin);
            game.QuestRecord.Bind = new SpellDestination("nexus", 0, 0, 0, 0);
            Check(game.Home.Zone == "nexus", "with Luclin open a bind point in the Nexus works");
            Expansions.Set(Expansions.Classic);
            Check(ZoneExits.IsOpen("gfaydark", game.Home.Zone), $"once it is closed the player comes out in {game.Home.Zone}");
            game.Teleported(new SpellDestination("nexus", 0, 0, 0, 0));
            game.Teleported(new SpellDestination("poknowledge", 0, 0, 0, 0));
            Check(gone.Count == 0, "no spell or item leads into a closed expansion");
            Expansions.Set(Expansions.PlanesOfPower);
            game.Teleported(new SpellDestination("poknowledge", 0, 0, 0, 0));
            Check(gone.SequenceEqual(["poknowledge"]), "but it does once it is open");
        }
        finally
        {
            Expansions.Set(open);
            game.QuestRecord.Bind = bind;
            game.PortsForTest = listeners;
        }
    }
}

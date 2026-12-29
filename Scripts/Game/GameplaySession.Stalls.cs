using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Player traders in the Bazaar. What the player sells stays in their trader's satchels, locked, until the server says that
// it is sold. docs/reference/bazaar.md.
public partial class GameplaySession
{
    private const float StallStepMeters = .5f;
    private const double StallsEvery = 4;
    internal BazaarWindow? Market { get; private set; }
    /// <summary>Asked for, or open.</summary>
    private bool _stall;
    private bool _stallEnding;
    private Vector3 _stallAt;
    private double _stallsIn;
    private bool _buying;

    private void ShareStalls(OnlineClient net)
    {
        Market = new BazaarWindow(Sheet, Character, () => Combat.CoinsCopper);
        AddChild(Market);
        Market.Asked += AskStalls;
        Market.Opened += OpenStall;
        Market.Ended += EndStall;
        Market.Bought += BuyFrom;
        Market.Sought += id => { if (_peers.TryGetValue(id, out var peer)) SelectTarget(peer.Actor); };
        Sheet.InventoryChanged += Market.Refresh;
        net.Stalled += HearStall;
        WentOffline += () => net.Stalled -= HearStall;
    }

    /// <summary>The window of the Bazaar, or a word on why there is none here.</summary>
    private void OpenBazaar(bool selling)
    {
        string? why = Market == null ? "Players only trade with each other on a server. The merchants of the Bazaar trade with everyone."
            : !StallRow.IsPlace(_world.ZoneCode) ? "Players only trade like this in the Bazaar." : null;
        if (why != null) { Say(ChatKind.System, why); return; }
        Market!.Open(selling);
    }

    /// <summary>The goods of one trader.</summary>
    private void Browse(SpawnedNpc actor)
    {
        if (Market == null || _peers.FirstOrDefault(p => p.Value.Actor == actor) is not { Value: not null, Key: var id }) return;
        Market.Open(false, id);
    }

    private void AskStalls()
    {
        _stallsIn = StallsEvery;
        Online?.Tell(Msg.StallAsk, _ => { });
    }

    private void OpenStall()
    {
        var pack = Character.Inventory;
        if (_stall || Online is not { } net || _world.Player is not { } player || !Character.IsAlive) return;
        Sheet.PutBack();
        var rows = pack.Goods().Select(g => new StallRow(g.Item.Id, g.Used, g.Count, pack.Prices?.GetValueOrDefault(g.Item.Id) ?? 0)).Where(r => r.IsSound).ToList();
        if (rows.Count == 0)
        {
            Market!.Tell(!pack.Satchels.Any() ? "You need a Trader's Satchel. Merchants here sell them." : pack.Goods().Count == 0 ? "Your trader's satchels hold nothing that you can sell." : "Set a price first.");
            return;
        }
        if (rows.Count > StallRow.Most) { Market!.Tell($"A stall has {StallRow.Most} places. Price fewer things."); return; }
        if (!_reckoned || SaveFirst?.Invoke() != true) { Market!.Tell("The server is not listening. Try again in a moment."); return; }
        (_stall, _stallEnding, _stallAt, pack.OnSale) = (true, false, player.GlobalPosition, true);
        net.Tell(Msg.StallOpen, w => StallRow.WriteAll(w, rows));
    }

    /// <summary>The satchels stay locked until the server answers, because it may just have sold something.</summary>
    private void EndStall()
    {
        if (!_stall || _stallEnding) return;
        _stallEnding = true;
        Online?.Tell(Msg.StallClose, _ => { });
    }

    private void TickStall(double dt)
    {
        if (_stall && !_stallEnding && (!Character.IsAlive || _world.Player!.GlobalPosition.DistanceTo(_stallAt) > StallStepMeters)) EndStall();
        if (Market is not { Visible: true } market) return;
        if (!StallRow.IsPlace(_world.ZoneCode)) { market.Close(); return; }
        if ((_stallsIn -= dt) <= 0 && !market.Selling) AskStalls();
    }

    private void BuyFrom(ushort id, StallRow row, int count)
    {
        var pack = Character.Inventory;
        if (_buying || Online is not { } net || !_peers.TryGetValue(id, out var peer)) return;
        var at = _world.Player!.GlobalPosition;
        long cost = (long)row.Price * count;
        string? why = at.DistanceTo(new Vector3(peer.Actor.WorldX, peer.Actor.WorldY, peer.Actor.WorldZ)) > TradeRange ? $"Move closer to {peer.Actor.Name} first."
            : cost > Combat.CoinsCopper ? "You cannot afford that."
            : !pack.HasRoom(row.Id, Inventory.PlacesFor(row.Id, count)) ? "You have no room for that." : null;
        if (why == null && !_reckoned) why = "The server is not listening. Try again in a moment.";
        if (why != null) { Market!.Tell(why); return; }
        Combat.TrySpendCoins((int)cost);
        (_buying, pack.Pledge) = (true, (int)cost);
        if (SaveFirst?.Invoke() != true) { _buying = false; Combat.AddCoins(pack.ReturnPledge()); return; }
        net.Tell(Msg.StallBuy, w => { w.Write(id); (row with { Count = count }).Write(w); });
    }

    private void HearStall(Msg kind, BinaryReader r)
    {
        if (Market == null || !IsInstanceValid(Market)) return;
        var pack = Character.Inventory;
        switch (kind)
        {
            case Msg.StallOpen:
                Market.SetOpen(true);
                Say(ChatKind.System, "You are now a trader. You stop when you move.");
                break;
            case Msg.StallClose:
                string why = r.ReadString();
                (_stall, _stallEnding, pack.OnSale) = (false, false, false);
                Market.SetOpen(false);
                Say(ChatKind.System, why);
                break;
            case Msg.StallGoods:
                var all = new List<StallOffer>();
                for (int i = r.ReadUInt16(); i > 0; i--)
                {
                    ushort id = r.ReadUInt16();
                    string name = _peers.GetValueOrDefault(id)?.Actor.Name ?? "";
                    // What this game does not know cannot be shown either.
                    foreach (var row in StallRow.ReadAll(r)) if (name != "" && row.IsSound) all.Add(new(id, name, row));
                }
                Market.ShowGoods(all);
                break;
            case Msg.StallSold:
                string buyer = r.ReadString();
                var sold = StallRow.Read(r);
                pack.Sell(sold.Id, sold.Used, sold.Count);
                int earned = sold.Count * sold.Price;
                Combat.AddCoins(Math.Min(earned, int.MaxValue - Combat.CoinsCopper));
                Say(ChatKind.Loot, $"{buyer} buys {Named(sold)} from you for {Currency.Format(earned)}.");
                Market.Sold(earned);
                AfterTrade();
                break;
            case Msg.StallBought:
                string problem = r.ReadString(), seller = r.ReadString();
                var bought = StallRow.Read(r);
                int cost = bought.Count * bought.Price, held = pack.ReturnPledge();
                _buying = false;
                Combat.AddCoins(held);
                if (problem == "")
                {
                    Combat.TrySpendCoins(Math.Min(cost, Combat.CoinsCopper));
                    pack.Receive(new InventoryItem { Id = bought.Id, Count = bought.Count, Used = bought.Used, Slots = new InventoryItem?[ItemDatabase.Get(bought.Id)?.BagSlots ?? 0] });
                    Say(ChatKind.Loot, $"You buy {Named(bought)} from {seller} for {Currency.Format(cost)}.");
                }
                Market.Tell(problem == "" ? $"You have bought {Named(bought)}." : problem);
                AskStalls();
                AfterTrade();
                break;
        }

        static string Named(StallRow row) => (row.Count > 1 ? row.Count + " " : "") + (ItemDatabase.Get(row.Id)?.Name ?? row.Id);
    }
}

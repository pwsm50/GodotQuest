using CampCheck.Game;
using CampCheck.Game.Items;

namespace CampCheck.Net;

// Trades between two players. Each game sets aside what its player offers. The server only passes the offers on,
// and ends the trade for both at once when each has accepted what the other offers now. docs/reference/online.md.
internal sealed partial class GameServer
{
    private const float TradeMeters = 10f, TradeEndMeters = 15f;
    private const int MostGoods = 128 * 1024;

    private sealed class TradeSide(ushort id)
    {
        internal readonly ushort Id = id;
        /// <summary>The number of the last message of theirs that this server has worked through.</summary>
        internal uint Heard;
        internal bool Accepts;
        internal int Copper;
        internal byte[] Goods = Wire.Squeeze("[]");
    }

    private sealed class PlayerTrade(int number, ushort a, ushort b)
    {
        internal readonly int Number = number;
        internal readonly TradeSide A = new(a), B = new(b);
        /// <summary>Counts the changes of either offer, so that nobody accepts one that they have not seen.</summary>
        internal int Version;
        internal (TradeSide Mine, TradeSide Theirs) From(ushort id) => A.Id == id ? (A, B) : (B, A);
    }

    private readonly List<PlayerTrade> _trades = [];
    private int _tradeNumber;

    private PlayerTrade? TradeOf(ushort id) => _trades.Find(t => t.A.Id == id || t.B.Id == id);

    private void HandleTrade(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null) return;
        if (kind == Msg.TradeAsk) { OpenTrade(guest, GuestOf(r.ReadUInt16())); return; }
        int number = r.ReadInt32();
        // A message about a trade that has just ended is late, not wrong.
        if (TradeOf(guest.Id) is not { } trade || trade.Number != number) return;
        var (mine, theirs) = trade.From(guest.Id);
        switch (kind)
        {
            case Msg.TradeEnd: EndTrade(trade, $"{guest.Look.Name} ended the trade."); return;
            case Msg.TradeOffer:
                mine.Heard = r.ReadUInt32();
                mine.Copper = Math.Max(0, r.ReadInt32());
                mine.Goods = r.ReadBlock();
                if (mine.Goods.Length > MostGoods) throw new InvalidDataException("That is too much for one trade.");
                // Their game does not let them offer that, so it is an older or a changed one. Both get their things back.
                if (GameplaySession.ReadGoods(Wire.Unpack(mine.Goods, Wire.MaxThings)).Exists(Inventory.HoldsFilled)) { EndTrade(trade, "A bag with a filled bag in it cannot be traded, so the trade is off."); return; }
                trade.Version++;
                mine.Accepts = theirs.Accepts = false;
                break;
            case Msg.TradeAccept:
                mine.Heard = r.ReadUInt32();
                int seen = r.ReadInt32();
                mine.Accepts = r.ReadBoolean() && seen == trade.Version;
                break;
            default: throw new InvalidDataException("That is nothing a trade can do.");
        }
        if (mine.Accepts && theirs.Accepts) EndTrade(trade, null);
        else TellTrade(trade);
    }

    private void OpenTrade(Guest guest, Guest? other)
    {
        string? problem = other == null || other == guest || other.Zone != guest.Zone ? "They are not here."
            : TradeOf(guest.Id) != null ? "You are already trading."
            : TradeOf(other.Id) != null ? $"{other.Look!.Name} is trading with somebody else."
            : Apart(guest, other) > TradeMeters ? $"Move closer to {other.Look!.Name} first."
            : guest.Move is not { Health: > 0 } || other.Move is not { Health: > 0 } ? "The dead cannot trade." : null;
        if (problem != null) { Tell([guest], problem); return; }
        var trade = new PlayerTrade(++_tradeNumber, guest.Id, other!.Id);
        _trades.Add(trade);
        Tell([other], $"{guest.Look!.Name} wants to trade with you.");
        TellTrade(trade);
    }

    private void TellTrade(PlayerTrade trade)
    {
        foreach (var side in new[] { trade.A, trade.B })
        {
            var (mine, theirs) = trade.From(side.Id);
            if (GuestOf(mine.Id) is not { } to || GuestOf(theirs.Id) is not { } other) continue;
            Send(to, Msg.TradeState, w =>
            {
                w.Write(trade.Number); w.Write(theirs.Id); w.Write(other.Look!.Name); w.Write(trade.Version);
                w.Write(mine.Heard); w.Write(mine.Accepts); w.Write(theirs.Accepts); w.Write(theirs.Copper); w.WriteBlock(theirs.Goods);
            });
        }
    }

    /// <param name="why">Why nothing changes hands, or null when both accepted.</param>
    private void EndTrade(PlayerTrade trade, string? why)
    {
        _trades.Remove(trade);
        foreach (var side in new[] { trade.A, trade.B })
        {
            var (mine, theirs) = trade.From(side.Id);
            if (GuestOf(mine.Id) is not { } to) continue;
            if (why == null) Owe(to, Msg.TradeEnd, w => { w.Write(trade.Number); w.Write(""); w.Write(theirs.Copper); w.WriteBlock(theirs.Goods); });
            else Send(to, Msg.TradeEnd, w => { w.Write(trade.Number); w.Write(why); w.Write(0); w.WriteBlock(Wire.Squeeze("[]")); });
        }
        if (why == null) Log($"{GuestOf(trade.A.Id)?.Look?.Name} and {GuestOf(trade.B.Id)?.Look?.Name} have traded.");
    }

    private void LeaveTrade(Guest guest)
    {
        if (TradeOf(guest.Id) is { } trade) EndTrade(trade, $"{guest.Look?.Name ?? "The other"} has left, so the trade is off.");
    }

    private void SweepTrades()
    {
        foreach (var trade in _trades.ToList())
            if (GuestOf(trade.A.Id) is not { } a || GuestOf(trade.B.Id) is not { } b || Apart(a, b) > TradeEndMeters) EndTrade(trade, "You are too far apart to trade.");
    }
}

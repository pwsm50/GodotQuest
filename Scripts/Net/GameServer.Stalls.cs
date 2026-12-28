using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Net;

// The stalls of player traders in the Bazaar. The seller's game keeps the goods and locks them. The server has the list,
// and what it says is sold is sold: it takes the goods off the list and tells both games at once. docs/reference/bazaar.md.
internal sealed partial class GameServer
{
    /// <summary>A trader who is moved this far no longer trades. Their own game ends it much sooner.</summary>
    private const float StallMeters = 3f;

    private sealed class Stall(List<StallRow> rows, PlayerMove at)
    {
        internal readonly List<StallRow> Rows = rows;
        internal readonly PlayerMove At = at;
    }

    private readonly Dictionary<ushort, Stall> _stalls = new();

    private void HandleStall(Guest guest, Msg kind, BinaryReader r)
    {
        switch (kind)
        {
            case Msg.StallOpen: OpenStall(guest, StallRow.ReadAll(r)); break;
            case Msg.StallClose: CloseStall(guest, "You are no longer a trader."); break;
            case Msg.StallAsk: ShowStalls(guest); break;
            case Msg.StallBuy: Buy(guest, r.ReadUInt16(), StallRow.Read(r)); break;
            default: throw new InvalidDataException("That is nothing a stall can do.");
        }
    }

    private void OpenStall(Guest guest, List<StallRow> rows)
    {
        // A second list could bring back what has just been sold.
        if (guest.Look == null || _stalls.ContainsKey(guest.Id)) return;
        string? problem = !StallRow.IsPlace(guest.Zone) ? "Players only trade like this in the Bazaar."
            : guest.Move is not { Health: > 0 } ? "The dead cannot trade."
            : rows.Count == 0 || !rows.All(row => row.IsSound) || rows.DistinctBy(row => (row.Id, row.Used)).Count() < rows.Count ? "The server does not take these goods." : null;
        if (problem != null) { Send(guest, Msg.StallClose, w => w.Write(problem)); return; }
        _stalls[guest.Id] = new Stall(rows, guest.Move!.Value);
        Send(guest, Msg.StallOpen);
        ShowTrader(guest);
        Log($"{guest.Look.Name} sells {rows.Count} kinds of goods in the Bazaar.");
    }

    private void CloseStall(Guest guest, string why)
    {
        // The game waits for this answer, also when there is no stall any more.
        Send(guest, Msg.StallClose, w => w.Write(why));
        if (_stalls.Remove(guest.Id)) ShowTrader(guest);
    }

    /// <summary>Others see from the name whether somebody trades.</summary>
    private void ShowTrader(Guest guest)
    {
        if (guest.Look == null) return;
        guest.Look = guest.Look with { Trades = _stalls.ContainsKey(guest.Id) };
        foreach (var other in Near(guest)) Show(other, guest);
    }

    private void ShowStalls(Guest guest)
    {
        if (guest.Look == null) return;
        var open = _stalls.Where(s => s.Key != guest.Id && GuestOf(s.Key)?.Zone == guest.Zone).Take(255).ToList();
        Send(guest, Msg.StallGoods, w =>
        {
            w.Write((byte)open.Count);
            foreach (var (id, stall) in open) { w.Write(id); StallRow.WriteAll(w, stall.Rows); }
        });
    }

    /// <param name="wish">The row as the buyer sees it, with the count that they want.</param>
    private void Buy(Guest guest, ushort from, StallRow wish)
    {
        if (guest.Look == null) return;
        int at = -1;
        _stalls.TryGetValue(from, out var stall);
        var seller = GuestOf(from);
        string? problem = stall == null || seller == null || seller == guest || seller.Zone != guest.Zone ? "They no longer trade."
            : Apart(guest, seller) > TradeEndMeters ? $"Move closer to {seller.Look!.Name} first."
            : guest.Move is not { Health: > 0 } ? "The dead cannot trade."
            : (at = stall.Rows.FindIndex(row => row.Id == wish.Id && row.Used == wish.Used)) < 0 || stall.Rows[at].Count < wish.Count ? "Somebody else was faster."
            : stall.Rows[at].Price != wish.Price ? "The price has changed."
            : wish.Count < 1 || (long)wish.Count * wish.Price > int.MaxValue ? "That is too much at once." : null;
        if (problem != null)
        {
            Send(guest, Msg.StallBought, w => { w.Write(problem); w.Write(""); wish.Write(w); });
            return;
        }
        var row = stall!.Rows[at];
        if (row.Count == wish.Count) stall.Rows.RemoveAt(at);
        else stall.Rows[at] = row with { Count = row.Count - wish.Count };
        Send(seller!, Msg.StallSold, w => { w.Write(guest.Look.Name); wish.Write(w); });
        Send(guest, Msg.StallBought, w => { w.Write(""); w.Write(seller!.Look!.Name); wish.Write(w); });
        Log($"{guest.Look.Name} has bought {wish.Count} {ItemDatabase.Get(wish.Id)!.Name} from {seller!.Look!.Name} for {Currency.Format(wish.Count * wish.Price)}.");
        if (stall.Rows.Count == 0) CloseStall(seller, "You have sold everything.");
    }

    private void SweepStalls()
    {
        foreach (var (id, stall) in _stalls.ToList())
        {
            if (GuestOf(id) is not { } guest) { _stalls.Remove(id); continue; }
            if (!StallRow.IsPlace(guest.Zone)) CloseStall(guest, "The Bazaar is closed.");
            else if (guest.Move is not { Health: > 0 } now || new Vector3(now.X - stall.At.X, now.Y - stall.At.Y, now.Z - stall.At.Z).Length() > StallMeters) CloseStall(guest, "You are no longer a trader.");
        }
    }
}

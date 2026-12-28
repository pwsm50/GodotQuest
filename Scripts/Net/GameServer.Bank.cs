using System.Text.Json;

namespace CampCheck.Net;

// The bank places that the characters of one account share. Each game keeps them with its character, and the server knows
// which copy is the newest. docs/reference/bank.md.
internal sealed partial class GameServer
{
    /// <summary>Answers a game that opens the bank: whether another character of the account is in the world, and the newest shared places.</summary>
    private void TellBank(Guest guest)
    {
        if (guest.Account is not { } account || !guest.Playing) return;
        // Two games with their own copies could take the same thing twice.
        bool busy = _guests.Values.Any(g => g != guest && g.Playing && g.Account == account);
        var newest = _store.Of(account).Select(c => c.Bank).OfType<Game.Items.Vault>().MaxBy(v => v.SharedStamp);
        Send(guest, Msg.Bank, w =>
        {
            w.Write(busy);
            w.Write(newest?.SharedStamp ?? 0);
            w.WriteText(JsonSerializer.Serialize(newest?.Shared));
        });
    }
}

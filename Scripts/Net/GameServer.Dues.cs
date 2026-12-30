using CampCheck.Game.Items;
using CampCheck.Game.Quests;

namespace CampCheck.Net;

// Items and coins on their way between the server and a player. What the server owes is written down first and sent again until the
// character has been saved with it. What a player gives away has a number, so that both sides know after a lost connection whether it
// arrived. docs/reference/duplication.md
internal sealed partial class GameServer
{
    private void Owe(Guest to, Msg kind, Action<BinaryWriter> body) => Owe(to, Wire.Pack(kind, body));

    private void Owe(Guest to, byte[] data)
    {
        if (to.Gets is { } gets) { gets(data); return; }
        if (WatchMode > 0) { var record = RecordOf(to); record.Earned.Hear(Now, data, record.Last?.Who); }
        SendDue(to, _store.Owe(to.Character, data), data);
    }

    private void SendDue(Guest to, int number, byte[] data) => Send(to, Msg.Due, w => { w.Write(number); w.WriteBlock(data); });

    /// <summary>For somebody who has just come into the world or another zone. The game leaves out what it already has.</summary>
    private void SendDues(Guest guest)
    {
        var ledger = _store.LedgerOf(guest.Character);
        foreach (var due in ledger.Dues.ToList()) SendDue(guest, due.Number, due.Data);
        Send(guest, Msg.Ledger, w => w.Write(ledger.Heard));
    }

    /// <summary>Whether a message of a zone brings its player something that must not get lost or come twice.</summary>
    private static bool Brings(byte[] data) => (Msg)data[0] switch
    {
        Msg.Granted => true,
        Msg.Dropped => data[1] is (byte)DropNews.Yours or (byte)DropNews.Won,
        // Number 0: the creature could not take it, so it goes back.
        Msg.PetGift => data[1] == 0 && data[2] == 0,
        Msg.Deed => Brings((Deed)data[1]),
        Msg.Deeds => Wire.Parts(data).Any(Brings),
        _ => false,
    };

    private static bool Brings(Deed deed) => deed is Deed.Give or Deed.Take or Deed.Copper or Deed.Found or Deed.Experience or Deed.ExperiencePercent or Deed.Memory or Deed.Bind;

    /// <summary>A player gives something away. It has left their character already, and the save with that came right before.</summary>
    private void TakeGift(Guest guest, int number, byte[] data)
    {
        var ledger = _store.LedgerOf(guest.Character);
        // The number is spent. The game's own copy of it goes, not another thing.
        if (number <= ledger.Heard || data.Length == 0) return;
        var kind = (Msg)data[0];
        if (kind is not (Msg.LayDown or Msg.QuestTrade or Msg.PetGift or Msg.RivalGift)) throw new InvalidDataException("That is nothing to give away.");
        bool can = guest.Look != null && !IsApart(guest) && (kind == Msg.RivalGift || _zones.ContainsKey(guest.Zone));
        if (can)
        {
            ledger.Heard = number;
            _store.PutLedger(guest.Character);
            Handle(guest, data);
        }
        Send(guest, Msg.Heard, w => { w.Write(number); w.Write(can); });
    }
}

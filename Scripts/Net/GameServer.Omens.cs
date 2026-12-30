using CampCheck.Game.Content;

namespace CampCheck.Net;

// The half hour before the Sleeper wakes in the open world. It goes on whether anybody is in the tomb or not, and everybody who is logged in sees
// the omens. docs/reference/sleepers-tomb.md.
internal sealed partial class GameServer
{
    private (long Stir, int Omen) _omen = (0, -1);

    private void SweepOmens()
    {
        var book = Awakening.Of(Path.Combine(_store.Folder, "zones"));
        var now = (book.StirMs, book.Tick(Awakening.Now));
        // The time may have moved with a pause, so it is looked at again.
        now.StirMs = book.StirMs;
        if (now == _omen) return;
        _omen = now;
        if (_omen.Omen < 0) return;
        Log($"An omen for everybody: {Awakening.Omens[_omen.Omen]}");
        foreach (var guest in _guests.Values.Where(g => g.Playing).ToList()) TellOmen(guest);
    }

    private void TellOmen(Guest guest)
    {
        if (_omen.Omen >= 0) Send(guest, Msg.Omen, w => { w.Write(_omen.Stir); w.Write((byte)_omen.Omen); });
    }
}

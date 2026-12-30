using CampCheck.Game;
using CampCheck.Game.Content;

namespace CampCheck;

// The omens before the Sleeper wakes. In the open world everybody in the whole world sees them, whatever zone they are in: the server counts and
// tells every game, and in a private world this game counts by itself. In a private copy only those in it do, and whoever runs it counts.
// docs/reference/sleepers-tomb.md.
public partial class GameplaySession
{
    /// <summary>What this player has seen, by when that waking began. It stays over changes of zone and character.</summary>
    private static readonly HashSet<(long, int)> SeenOmens = [];
    private long _stirMs, _toldStir;
    private int _toldOmen = -1;
    private float _omenCheck;

    /// <summary>On a server: the copy that this is has an omen for those in it.</summary>
    internal event Action<long, int>? Foretold;
    internal bool StirsForTest => _world.Copy != null ? _stirMs > 0 : _awakening.IsStirring;
    /// <summary>As if he had stirred for that long.</summary>
    internal void StirForTest(long since) { if (_world.Copy != null) _stirMs = Awakening.Now - since; else _awakening.StirMs = Awakening.Now - since; }

    /// <summary>It is time for that omen. Called again and again until the next.</summary>
    private void Foretell(long stir, int omen)
    {
        if (_toldStir == stir && _toldOmen == omen) return;
        (_toldStir, _toldOmen) = (stir, omen);
        if (IsServer) Foretold?.Invoke(stir, omen);
        else ShowOmen(stir, omen);
    }

    private void ShowOmen(long stir, int omen)
    {
        if (omen < 0 || omen >= Awakening.Omens.Length || !SeenOmens.Add((stir, omen))) return;
        _world.Hud.Omen.Tell(Awakening.Omens[omen], omen / (Awakening.Omens.Length - 1f));
        Say(UI.ChatKind.System, Awakening.Omens[omen]);
    }

    private void TickOmens(float dt)
    {
        if (IsServer || Entering || (_omenCheck += dt) < .5f) return;
        _omenCheck = 0f;
        if (Online != null) { while (Online.Omens.TryDequeue(out var told)) ShowOmen(told.Stir, told.Omen); return; }
        var book = _world.Copy == null ? _awakening : Awakening.Of(WorldSave.DirectoryPath);
        if (book.Tick(Awakening.Now) is >= 0 and var omen) ShowOmen(book.StirMs, omen);
    }
}

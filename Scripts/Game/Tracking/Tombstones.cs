using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Game.Tracking;

/// <summary>
/// Where this player's own corpses lie in the zone, for the maps. A corpse with nothing left on it has no tombstone, even while it can
/// still be resurrected. It exists only in the player's own game, which also keeps the corpses.
/// </summary>
internal sealed class Tombstones
{
    internal IReadOnlyList<Vector3> Places { get; private set; } = [];
    /// <summary>Goes up when a tombstone comes, moves or goes.</summary>
    internal int Version { get; private set; }

    internal void Show(IEnumerable<PlayerCorpse> here)
    {
        var now = here.Where(c => !c.IsEmpty).Select(c => new Vector3(c.X, c.Y, c.Z)).ToList();
        if (now.SequenceEqual(Places)) return;
        Places = now;
        Version++;
    }
}

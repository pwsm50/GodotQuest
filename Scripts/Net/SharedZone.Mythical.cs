using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Net;

// Who takes part in the fight against a creature that leaves something mythical, and the corpses with such things. Only those may loot them.
// The records and decisions are in GameServer.Relic.cs. docs/reference/mythical-items.md.
internal sealed partial class SharedZone
{
    /// <summary>So near a friend of a fighter has to be to take part, whatever they do there.</summary>
    private const float FightMeters = 200f;
    /// <summary>When nobody has fought it for so long, that attempt is over, and the next one begins anew.</summary>
    private const double CalmSeconds = 30;

    private sealed class Fight
    {
        internal readonly HashSet<ushort> Who = [];
        internal double Last;
    }

    private readonly Dictionary<string, Fight> _fought = [];
    private double _watchIn;

    /// <summary>Such a creature has died. By who took part, who gets the corpse, what it leaves and the id for a free corpse: what of it is still to be had, and whether it lies on the corpse of the one who gets the rest.</summary>
    internal Func<SpawnedNpc, IReadOnlyCollection<ushort>, ushort, IReadOnlyList<int>, string, (IReadOnlyList<int> Items, bool Holds)> Slain = (_, _, _, _, _) => ([], false);
    /// <summary>Whether a player's game really had that item, which now lies on the free corpse of that id.</summary>
    internal Func<ushort, string, string, bool> LetsGo = (_, _, _) => false;
    /// <summary>Why a player may not have what is mythical on a free corpse. Null: they may, and their game has it from now on.</summary>
    internal Func<ushort, string, string?> WhyNotLoot = (_, _) => "";
    /// <summary>It lies on another free corpse now.</summary>
    internal Action<string, string> Moved = (_, _) => { };

    /// <summary>Whether that item lies on the ground here, by itself or in a bag.</summary>
    internal bool HasOnGround(string item) => _game.Dropped.Values.Any(d => d.What is { } what && (what.Id == item || what.Contents().Any(i => i.Id == item)));

    /// <summary>Somebody has it.</summary>
    internal void StripMythical(string item)
    {
        foreach (var corpse in _game.FreeCorpses.Values.Where(c => Relic.Strip(c, i => i == item)).ToList())
        {
            _game.Changed = true;
            if (corpse.Drops.Count == 0 && corpse.Copper == 0) Bury(corpse.Id);
        }
    }

    /// <summary>For a raid boss a guild can give points to everybody who took part, see GameServer.Dkp.cs.</summary>
    private bool IsWatched(SpawnedNpc npc) => npc.Def.IsRaidBoss || _game.MythicalOf(npc).Count > 0;

    private void TakesPart(ushort id, SpawnedNpc npc)
    {
        if (!IsWatched(npc)) return;
        if (!_fought.TryGetValue(npc.Id, out var fight)) _fought[npc.Id] = fight = new();
        fight.Who.Add(id);
        fight.Last = _age;
    }

    /// <summary>Whoever it hates takes part, which is everybody who has hurt it, angered it or healed somebody who fights it, and so do their friends nearby.</summary>
    private void WatchFights()
    {
        foreach (var npc in _game.Content.Npcs)
        {
            if (!npc.IsAlive || !IsWatched(npc) || _game.MobOf(npc) is not { } mob) continue;
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            var fighters = _game.Fighters.Values.Where(f => mob.Threat.ContainsKey(f.Engine) || mob.PetThreat.ContainsKey(f.Engine)).Select(f => f.Id).ToList();
            foreach (ushort id in fighters)
            {
                TakesPart(id, npc);
                foreach (ushort friend in Allies(id))
                    if (_game.Fighters.TryGetValue(friend, out var f) && f.At.DistanceTo(at) <= FightMeters && !IsApart(friend)) TakesPart(friend, npc);
            }
            if (_fought.TryGetValue(npc.Id, out var fight) && _age - fight.Last > CalmSeconds) _fought.Remove(npc.Id);
        }
    }
}

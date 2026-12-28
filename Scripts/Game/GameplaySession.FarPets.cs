using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The pets of other players. Their owner's game runs them and says what they are, how they are and where. A creature that
// somebody holds by a charm is not among them, because the server shows it like any other. docs/reference/pets.md
public partial class GameplaySession
{
    private const string FarPetPrefix = "farpet_";

    private sealed class FarPet(PetLook look, SpawnedNpc actor)
    {
        internal PetLook Look = look;
        internal readonly SpawnedNpc Actor = actor;
        internal readonly Track Track = new(actor);
        /// <summary>This computer's clock minus the owner's, by the quickest message so far.</summary>
        internal double Ahead = double.MaxValue;
        internal byte? Swings;
    }

    private readonly Dictionary<(ushort Owner, byte Slot), FarPet> _farPets = new();

    /// <summary>The zone's creatures that other players hold by a charm.</summary>
    private readonly Dictionary<(ushort Owner, byte Slot), (ushort Creature, SpawnedNpc? Npc)> _farCharms = new();

    internal IEnumerable<SpawnedNpc> OtherPets => _farPets.Values.Select(p => p.Actor);
    /// <summary>The player whose pet this is, or 0.</summary>
    private ushort OwnerOfFar(SpawnedNpc? npc) => npc == null ? (ushort)0 : _farPets.FirstOrDefault(p => p.Value.Actor == npc && p.Key.Slot == MainPet && p.Value.Look.Health > 0).Key.Owner;

    private void ShowPet(ushort owner, byte slot, PetLook look)
    {
        if (!_peers.TryGetValue(owner, out var peer)) return;
        var key = (owner, slot);
        _farPets.TryGetValue(key, out var known);
        if (known != null && look with { Health = known.Look.Health, Sits = known.Look.Sits } != known.Look)
        {
            DropPet(key);
            known = null;
        }
        if (_farCharms.Remove(key, out var held) && held.Npc != null) held.Npc.Casting = null;
        if (look.Creature != 0) _farCharms[key] = (look.Creature, null);
        if (look.Name == "" || look.Creature != 0) return;
        if (known == null)
        {
            if (look.Health == 0) return;
            var actor = MakePetBody($"{FarPetPrefix}{owner}_{slot}_{++_petsMade}", look.Name, look.Model, look.Skin, look.Level, 100, look.Height, peer.Look.Name);
            _farPets[key] = known = new FarPet(look, actor);
            Place(actor, OnGround(PetPost(At(peer.Actor), peer.Actor.Yaw, slot)));
            Actors.SpawnActor(actor);
        }
        known.Look = look;
        known.Actor.CurrentHp = look.Health;
        known.Actor.Pose = look.Health == 0 ? AvatarAnimState.Death : look.Sits ? AvatarAnimState.Sit : null;
        if (Target != known.Actor) return;
        if (look.Health == 0) SelectTarget(null);
        else UpdateTargetFrame();
    }

    private void DropPets(ushort owner)
    {
        foreach (var key in _farPets.Keys.Where(k => k.Owner == owner).ToList()) DropPet(key);
        foreach (var key in _farCharms.Keys.Where(k => k.Owner == owner).ToList())
            if (_farCharms.Remove(key, out var held) && held.Npc != null) held.Npc.Casting = null;
    }

    private void DropPet((ushort, byte) key)
    {
        if (!_farPets.Remove(key, out var pet)) return;
        if (Target == pet.Actor) SelectTarget(null);
        Actors.RemoveTestPlayer(pet.Actor.Id);
    }

    private void MoveFarPets(ushort owner, uint time, IReadOnlyList<PetMove> moves)
    {
        foreach (var move in moves)
        {
            if (_farCharms.TryGetValue((owner, move.Slot), out var held))
            {
                // The server moves it like any other creature. Only its spells come from here.
                if (_tracks.TryGetValue(held.Creature, out var track))
                {
                    track.Npc.Casting = CastFrom(move.Spell);
                    _farCharms[(owner, move.Slot)] = (held.Creature, track.Npc);
                }
                continue;
            }
            if (!_farPets.TryGetValue((owner, move.Slot), out var pet)) continue;
            double ahead = Clock - (double)time;
            bool first = pet.Ahead == double.MaxValue;
            // The clocks of two computers drift apart, so an old best is slowly given up.
            pet.Ahead = first ? ahead : Math.Min(ahead, pet.Ahead + .5);
            var at = new Vector3(move.X, move.Y, move.Z);
            if (first) Place(pet.Actor, at);
            AddSpot(pet.Track, new Spot(time, at, move.Yaw, move.Swims));
            if (pet.Swings is { } before && before != move.Swings) Actors.PlayOneShot(pet.Actor.Id, AvatarAnimState.Attack);
            pet.Swings = move.Swings;
            pet.Actor.Casting = CastFrom(move.Spell);
        }
    }

    private void TickFarPets()
    {
        foreach (var ((owner, slot), pet) in _farPets)
        {
            if (pet.Ahead == double.MaxValue || pet.Look.Health == 0) continue;
            Follow(pet.Track, Clock - pet.Ahead - CreatureDelay * 1000);
            // Its owner's game says where it was, but by now the ship is somewhere else.
            if (_peers.TryGetValue(owner, out var peer) && _decks.TryGetValue(peer.Actor, out var deck) && At(pet.Actor).DistanceTo(At(peer.Actor)) < PetAboardMeters)
                PlaceOnDeck(pet.Actor, deck.Ship, deck.Ship.Drawn.AffineInverse() * PetPost(At(peer.Actor), peer.Actor.Yaw, slot), peer.Actor.Yaw - deck.Ship.Yaw);
            else _decks.Remove(pet.Actor);
        }
    }
}

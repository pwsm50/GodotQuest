using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The pets of other players. Their owner's game says what the pet is, how it is and whom it fights. Where it walks is worked
// out here, because a pet has no place of its own yet. docs/reference/online.md.
public partial class GameplaySession
{
    private const float PetSideMeters = 2f, PetLostMeters = 45f;
    private const string FarPetPrefix = "farpet_";

    private sealed class FarPet(PetLook look, SpawnedNpc actor)
    {
        internal PetLook Look = look;
        internal readonly SpawnedNpc Actor = actor;
        internal readonly Pursuit Steering = new();
        internal float SwingIn;
    }

    private readonly Dictionary<ushort, FarPet> _farPets = new();
    private PetLook? _petTold;

    internal IEnumerable<SpawnedNpc> OtherPets => _farPets.Values.Select(p => p.Actor);

    /// <summary>The body for the names that <see cref="PetState.ModelCode"/> has.</summary>
    internal static (string Model, byte Skin) PetBody(string code) => code switch
    {
        "skeleton" => ("ske", 0),
        "elemental_earth" => ("ele", 0), "elemental_fire" => ("ele", 1), "elemental_water" => ("ele", 2), "elemental_air" => ("ele", 3),
        "wolf" => ("wol", 0), "animation" => ("ana", 0), "" => ("ele", 0), _ => (code, 0),
    };

    private static PetLook PetNow(CombatEngine owner)
    {
        if (owner.Pet is not { IsAlive: true } pet || !owner.Player.IsAlive) return PetLook.None;
        var (model, skin) = PetBody(pet.ModelCode);
        return new PetLook(pet.Name, model, skin, (byte)Math.Clamp(pet.Level, 1, 255), (byte)Math.Clamp(100 * pet.Hp / Math.Max(1, pet.MaxHp), 1, 100),
            pet.Target is { IsAlive: true } target ? target.DefId : "");
    }

    /// <param name="bot">The test player whose pet it is, or 0 for the player.</param>
    /// <returns>What the server knows now, if that is new.</returns>
    private PetLook? TellPet(ushort bot, CombatEngine owner, PetLook? told)
    {
        var now = PetNow(owner);
        if (now == (told ?? PetLook.None)) return null;
        TellFor(bot, Msg.Pet, now.Write);
        return now;
    }

    private void ShowPet(ushort owner, PetLook look)
    {
        if (!_peers.TryGetValue(owner, out var peer)) return;
        _farPets.TryGetValue(owner, out var known);
        if (known != null && look with { Health = known.Look.Health, Target = known.Look.Target } != known.Look)
        {
            DropPet(owner);
            known = null;
        }
        if (look.Name == "") return;
        if (known == null)
        {
            var actor = new SpawnedNpc
            {
                Def = new NpcDef
                {
                    Id = FarPetPrefix + owner, Name = look.Name, Kind = NpcKind.Npc, ModelCode = look.Model, Level = look.Level, MaxHp = 100,
                    HeightFeet = EqRaceHeights.HeightMetersForRace(look.Model, look.Name) / .3048f, Look = (look.Skin, 0),
                },
                CurrentHp = look.Health, IsPlayer = true, Title = $"{peer.Look.Name}'s pet",
            };
            _farPets[owner] = known = new FarPet(look, actor);
            Place(actor, OnGround(PetPost(peer)));
            Actors.SpawnActor(actor);
        }
        known.Look = look;
        known.Actor.CurrentHp = look.Health;
        if (Target == known.Actor) UpdateTargetFrame();
    }

    private void DropPet(ushort owner)
    {
        if (!_farPets.Remove(owner, out var pet)) return;
        if (Target == pet.Actor) SelectTarget(null);
        Actors.RemoveTestPlayer(pet.Actor.Id);
    }

    /// <summary>Behind their owner, a little to the side.</summary>
    private static Vector3 PetPost(Peer owner)
        => new Vector3(owner.Actor.WorldX, owner.Actor.WorldY, owner.Actor.WorldZ) - new Vector3(0, 0, PetSideMeters).Rotated(Vector3.Up, owner.Actor.Yaw + .6f);

    private Vector3 OnGround(Vector3 at) => at with { Y = _world.ClosestFloor(at.X, at.Z, at.Y, 6f, at.Y) };

    /// <summary>Where whoever the pet fights is, and how close it has to be, or null when that cannot be seen here.</summary>
    private (Vector3 At, float Reach)? PetPrey(string target)
    {
        if (target == "") return null;
        if (Online != null && target == PeerPrefix + Online.Id) return (_world.Player!.GlobalPosition, 2f);
        if (_bots.FirstOrDefault(b => b.Id != 0 && target == PeerPrefix + b.Id) is { } bot) return (At(bot.Actor), 2f);
        if (_peers.Values.FirstOrDefault(p => p.Actor.Id == target) is { } peer) return (At(peer.Actor), 2f);
        // In a zone that is not shared, each player has creatures of their own.
        return IsShared && Content.FindNpc(target) is { IsAlive: true } npc ? (At(npc), BodyRadius(npc.Def) + 1.5f) : null;
    }

    private void TickFarPets(float dt)
    {
        foreach (var (owner, pet) in _farPets)
        {
            if (!_peers.TryGetValue(owner, out var peer)) continue;
            var actor = pet.Actor;
            var post = PetPost(peer);
            if (_decks.TryGetValue(peer.Actor, out var deck))
            {
                PlaceOnDeck(actor, deck.Ship, deck.Ship.Drawn.AffineInverse() * post, peer.Actor.Yaw - deck.Ship.Yaw);
                continue;
            }
            _decks.Remove(actor);
            var prey = PetPrey(pet.Look.Target);
            var (goal, reach) = prey ?? (post, 1.2f);
            float away = At(actor).DistanceTo(goal);
            if (At(actor).DistanceTo(post) > PetLostMeters && away > PetLostMeters)
            {
                Place(actor, OnGround(post));
                pet.Steering.Holding = false;
                continue;
            }
            // It keeps up with an owner who runs faster than any creature.
            Chase(actor, pet.Steering, goal, reach, ChaseSpeed * (away > 8f ? 1.7f : 1f), dt, followTrail: false);
            if (prey == null || away > reach + .5f) { pet.SwingIn = .4f; continue; }
            if ((pet.SwingIn -= dt) > 0f) continue;
            // Its real blows are the owner's. These only show that it fights.
            pet.SwingIn = 2.5f;
            Actors.PlayOneShot(actor.Id, AvatarAnimState.Attack);
        }
    }
}

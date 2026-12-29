using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Boarding ships, riding them and crossing into the next zone aboard. See docs/reference/boats.md.
public partial class GameplaySession
{
    private const float PetAboardMeters = 40f;
    private const float BoardingMeters = 60f;
    /// <summary>In EverQuest units a second. Whoever is faster than this has left the pier behind.</summary>
    private const float CastOffSpeed = 30f;
    private const double SailOnSeconds = 2;

    /// <summary>The next zone of the ship that the player boarded, so that its files can be made ready on the way.</summary>
    internal event Action<string>? ZoneAhead;

    internal Ferries? Ferries { get; private set; }

    private (Ferries.Ship Ship, int Stop)? _toldOf;
    private Ferries.Ship? _aboard;
    private bool _lying;
    private float? _shipYaw;
    private double _askAt;
    /// <summary>Others on deck: their place there, and where in the world that was when they were last drawn.</summary>
    private readonly Dictionary<SpawnedNpc, (Ferries.Ship Ship, Vector3 At, Vector3 World)> _decks = new();

    private void LoadFerries()
    {
        if (IsServer || Sailings.SmallBoats(_world.ZoneCode).Length == 0 && !Sailings.All.Any(b => b.Legs.Any(l => l.Zone == _world.ZoneCode) && Sailings.Sails(b, _world.ZoneCode))
            || EqZoneMapper.TryLoad(_world.AssetsRoot, _world.ZoneCode, _world.Meta.UnitScale) is not { } mapper) return;
        Ferries = new Ferries(mapper, _world.AssetsRoot, _world.ZoneCode, _world.Meta.UnitScale, _world.Water);
    }

    private void WireFerries()
    {
        if (Ferries == null) return;
        Ferries.CatchUp();
        Ferries.Sailed += RideShips;
        Ferries.Sea = () => _world.Sea;
        _world.WorldRoot.AddChild(Ferries);
    }

    // ------------------------------------------------------------------------------------------------ riding

    /// <summary>After each step of the ships: takes the player along, and finds out what they stand on.</summary>
    private void RideShips()
    {
        if (_world.Player is not { } player || Ferries is not { } ships) return;
        var ride = ships.Carrier;
        if (ride != null) player.Carry(ride.Before, ride.Place);
        Vector3 feet = player.GlobalPosition;
        if (player.Flying || player.IsSwimming) ships.Carrier = null;
        else if (player.IsGrounded) ships.Carrier = ships.Under(feet, .6f, player.CollisionMask, out bool land) ?? (!land && ride?.Covers(feet, 1f) == true ? ride : null);
        else if (ride?.Covers(feet, 1f) != true) ships.Carrier = null; // They jumped off.
        ride = ships.Carrier;
        player.IsAboard = ride != null;
        if (_steers != null && _steers != ride) LetGo();
        TakeHelm(player);

        // Invisible walls close off some harbors. Ships pass through them, and so does whoever is aboard.
        bool world = ride == null || ride.Small != null || ride.IsStill || !player.IsGrounded && ride.Spot.Speed < CastOffSpeed;
        // A hull would bury a swimmer in its way or push along whoever wades there, so it lets them through until they are clear of it.
        bool hulls = ride != null
            || !ships.All.Any(s => (player.IsSwimming || feet.Y < s.Place.Origin.Y) && s.Covers(feet, 1f) && (!s.IsStill || (player.CollisionMask & Ferries.HullLayer) == 0));
        player.CollisionMask = (world ? PlayerController.Solids : 0) & ~Ferries.HullLayer | (hulls ? Ferries.HullLayer : 0);
    }

    /// <summary>How far the waves hold the deck below somebody, or null on land. Everybody's place on deck is that on calm water.</summary>
    private float? LiftOnDeck(SpawnedNpc actor) => _decks.TryGetValue(actor, out var deck) ? Ferries?.LiftOn(deck.Ship, deck.At) : null;

    private float LiftBelow(Vector3 feet) => Ferries?.Carrier is { } ship ? Ferries.LiftOn(ship, ship.Drawn.AffineInverse() * feet) : 0f;

    private void LeaveShip()
    {
        LetGo();
        if (Ferries is { } ships) ships.Carrier = null;
        if (_world.Player is { } player) (player.IsAboard, player.CollisionMask, player.Bow) = (false, PlayerController.Solids, null);
    }

    /// <summary>The player's place on a ship, or null on land.</summary>
    internal Aboard? AboardNow
    {
        get
        {
            if (Ferries?.Carrier is not { } ship || _world.Player is not { } player) return null;
            Vector3 at = ship.Place.AffineInverse() * player.GlobalPosition;
            return new Aboard(ship.Def.Name, at.X, at.Y, at.Z, Mathf.Wrap(player.FacingYaw - ship.Yaw, -MathF.PI, MathF.PI));
        }
    }

    private void TickShips(float dt)
    {
        if (_world.Player is { } rider) (rider.Sea, rider.DeckLift) = (_world.Sea, Ferries == null ? null : LiftBelow);
        if (Ferries is not { } ships || _world.Player is not { } player) return;
        TickOars(dt);
        var ship = ships.Carrier;
        // The view turns with the ship, as smoothly as the ship is drawn.
        float? yaw = ship == null ? null : Ferries.YawOf(ship.Drawn.Basis);
        // With both mouse buttons down the boat turns to where the player looks instead.
        if (ship == _aboard && !(_steers != null && _world.CameraRig.MouseRun) && yaw is { } now && _shipYaw is { } before) _world.CameraRig.AddYaw(Mathf.Wrap(now - before, -MathF.PI, MathF.PI));
        _shipYaw = yaw;
        if (ship != _aboard)
        {
            if (ship == null) DisbandCrew(player.GlobalPosition);
            _aboard = ship;
            if (ship != null) Welcome(ship);
        }
        else if (ship is { Small: null } && ship.IsStill != _lying) TellStop(ship);
        _lying = ship?.IsStill == true;
        if (ship == null) NoticeBoats(player.GlobalPosition);
        else if (!ship.Def.StaysInZone && ship.Into >= ship.Leg.End) SailOn(ship);
    }

    /// <summary>The ship is in the next zone now, and the player with it.</summary>
    private void SailOn(Ferries.Ship ship)
    {
        double now = Time.GetTicksMsec() / 1000.0;
        // The app may be busy with that zone's files. The ship waits as long.
        if (now < _askAt || !Character.IsAlive || _reviveTimer > 0f) return;
        _askAt = now + SailOnSeconds;
        var leg = Sailings.LegAt(ship.Def, Sailings.Now);
        if (leg == ship.Leg) leg = ship.Def.After(leg);
        Travel(new SpellDestination(leg.Zone, 0f, 0f, 0f, 0f, Deck: AboardNow), onFoot: true);
    }

    // ------------------------------------------------------------------------------------------------ coming aboard

    private bool ClickBoat(Vector2 screen)
    {
        if (Ferries?.Pick(_world.CameraRig.Camera, screen) is not { } ship || ship == Ferries.Carrier) return false;
        Board(ship);
        return true;
    }

    /// <summary>Climbs onto a ship that lies still, from its pier, from the water or from another ship.</summary>
    internal bool Board(Ferries.Ship ship)
    {
        if (_world.Player is not { } player || !Character.IsAlive || _reviveTimer > 0f) return false;
        if (ship.Away(player.GlobalPosition) > ReachOf(ship)) { ShowMessage($"You are too far away from {ship.Def.Name}."); return false; }
        if (ship.Spot.Speed > CastOffSpeed) { ShowMessage($"{ship.Def.Name} is too fast to climb aboard."); return false; }
        StandOn(ship, ship.Place.AffineInverse() * Ferries!.SpotOn(ship, player.GlobalPosition));
        return true;
    }

    /// <summary>The key for doors also leads aboard a ship that lies still, from one ship to another, and ashore.</summary>
    /// <returns>False if there is no ship to board or to leave.</returns>
    private bool UseNearestShip()
    {
        if (Ferries is not { } ships || _world.Player is not { } player || !Character.IsAlive || _reviveTimer > 0f) return false;
        if (ships.Carrier is { } ride)
        {
            if (ride.Small != null) { Steer(ride); return true; }
            if (ride.Spot.Speed > CastOffSpeed) { ShowMessage($"{ride.Def.Name} is under way. {Course(ride)}"); return true; }
            if (ride.Stop?.Pier is [var x, var y, var z] && _world.Landing(new SpellDestination(_world.ZoneCode, x, y, z, 0f)) is var (at, _)) { MovePlayer(at); return true; }
        }
        var other = ships.All.Where(s => s != ships.Carrier && s.IsStill && s.Away(player.GlobalPosition) <= ReachOf(s)).MinBy(s => s.Away(player.GlobalPosition));
        if (other != null) return Board(other);
        if (ships.Carrier == null) return false;
        ShowMessage("There is no pier here.");
        return true;
    }

    /// <summary>The name of the key that leads aboard and ashore.</summary>
    private static string ShipKey => KeyBindings.Name(GameAction.UseDoor);

    private void StandOn(Ferries.Ship ship, Vector3 at)
    {
        MovePlayer(ship.Place * at + Vector3.Up * .1f);
        Ferries!.Carrier = ship;
        _world.Player!.IsAboard = true;
    }

    /// <summary>Back to the same place on a ship's deck, if the ship is in this zone.</summary>
    internal bool StepAboard(Aboard deck)
    {
        if (Ferries is not { } ships || _world.Player is not { } player) return false;
        ships.Settle();
        if (ships.All.FirstOrDefault(s => s.Def.Name == deck.Boat) is not { } ship) return false;
        // Nobody comes back next to the ship, whatever a file says.
        var at = new Vector3(deck.X, deck.Y, deck.Z);
        StandOn(ship, ship.Hull.Grow(1f).HasPoint(at) ? at : ship.Spots[0]);
        Look(deck.Yaw + ship.Yaw);
        return true;
    }

    /// <summary>On the pier, for someone whose ship is gone.</summary>
    internal bool LandBeside(Aboard deck)
    {
        if (Sailings.Find(deck.Boat) is not { } boat || (boat.Legs.FirstOrDefault(l => l.Zone == _world.ZoneCode) is { } leg ? Sailings.PierOf(boat, leg) : null) is not [var x, var y, var z]
            || _world.Landing(new SpellDestination(_world.ZoneCode, x, y, z, 0f)) is not var (at, _)) return false;
        MovePlayer(at);
        ShowMessage($"{boat.Name} has sailed without you.", 6.0);
        return true;
    }

    private void Look(float yaw)
    {
        _world.Player?.SetFacingYaw(yaw);
        _world.CameraRig.AddYaw(yaw - Mathf.Pi - _world.CameraRig.Yaw);
    }

    /// <summary>Where the belongings of someone who dies aboard end up: on the pier, or in the water once the ship is under way.</summary>
    private Vector3? OverboardAt()
    {
        if (Ferries?.Carrier is not { } ship || _world.Player is not { } player) return null;
        if (ship.Stop?.Pier is [var x, var y, var z] && _world.Landing(new SpellDestination(_world.ZoneCode, x, y, z, 0f)) is var (at, _)) return at;
        return player.GlobalPosition with { Y = ship.Place.Origin.Y - .5f };
    }

    // ------------------------------------------------------------------------------------------------ others aboard

    /// <summary>Where another player on a ship is by this computer's clock. The server only knows where they were.</summary>
    private PlayerMove OnDeck(PlayerMove move)
    {
        if (ShipOf(move.Boat) is not { } ship) return move;
        var place = ship.Drawn;
        Vector3 at = place * new Vector3(move.DeckX, move.DeckY, move.DeckZ);
        return move with { X = at.X, Y = at.Y, Z = at.Z, Yaw = move.DeckYaw + Ferries.YawOf(place.Basis) };
    }

    /// <summary>The numbers of a zone's small boats follow those of the ships.</summary>
    private static byte NumberOf(Ferries.Ship ship) => ship.Small is { } small ? NumberOfSmall(small.Number) : (byte)(Sailings.All.TakeWhile(b => b != ship.Def).Count() + 1);
    internal static byte NumberOfSmall(byte boat) => (byte)(Sailings.All.Count + 1 + boat);

    private Ferries.Ship? ShipOf(byte boat)
        => boat == 0 ? null : boat > Sailings.All.Count ? Ferries?.Small(boat - Sailings.All.Count - 1) : Ferries?.All.FirstOrDefault(s => s.Def == Sailings.All[boat - 1]);

    /// <summary>Notes how much of somebody's way was the ship's, after they were put on its deck.</summary>
    private void BringAlong(SpawnedNpc actor, byte boat)
    {
        if (ShipOf(boat) is not { } ship) { _decks.Remove(actor); return; }
        var place = ship.Drawn;
        if (_decks.TryGetValue(actor, out var last) && last.Ship == ship)
        {
            Vector3 carried = place * last.At - last.World;
            actor.Carried = (actor.Carried.X + carried.X, actor.Carried.Z + carried.Z);
        }
        Vector3 at = At(actor);
        _decks[actor] = (ship, place.AffineInverse() * at, at);
    }

    private void PlaceOnDeck(SpawnedNpc actor, Ferries.Ship ship, Vector3 at, float yaw)
    {
        var place = ship.Drawn;
        Place(actor, place * at);
        actor.Yaw = yaw + Ferries.YawOf(place.Basis);
        actor.Swimming = false;
        BringAlong(actor, NumberOf(ship));
    }

    /// <summary>Keeps one of the player's company beside them on deck. False on land.</summary>
    private bool KeepAboard(SpawnedNpc actor, int number)
    {
        if (Ferries?.Carrier is not { } ship || _world.Player is not { } player) return false;
        Vector3 me = ship.Place.AffineInverse() * player.GlobalPosition, at = me;
        if (_decks.TryGetValue(actor, out var last) && last.Ship == ship && last.At.DistanceTo(me) < 4f) at = last.At;
        else
            for (int i = 0; i < 6; i++)
            {
                // A free spot around the player with the deck below it.
                Vector3 beside = me + Vector3.Right.Rotated(Vector3.Up, (number + i) * Mathf.Tau / 6f) * (1.3f + number / 6 * .9f);
                using var query = PhysicsRayQueryParameters3D.Create(ship.Place * (beside + Vector3.Up * 1.2f), ship.Place * (beside + Vector3.Down * 1.2f), Ferries.HullLayer);
                if (Ferries.GetWorld3D().DirectSpaceState.IntersectRay(query) is not { Count: > 0 } hit) continue;
                at = ship.Place.AffineInverse() * hit["position"].AsVector3();
                break;
            }
        PlaceOnDeck(actor, ship, at, player.FacingYaw - ship.Yaw);
        return true;
    }

    /// <summary>Adds the place on deck for a test player who is aboard, so that others see them there too.</summary>
    private PlayerMove WithDeck(PlayerMove move, SpawnedNpc actor)
        => _decks.TryGetValue(actor, out var deck) && Ferries?.Carrier == deck.Ship
            ? move with { Boat = NumberOf(deck.Ship), DeckX = deck.At.X, DeckY = deck.At.Y, DeckZ = deck.At.Z, DeckYaw = Mathf.Wrap(actor.Yaw - deck.Ship.Yaw, -MathF.PI, MathF.PI) } : move;

    /// <summary>Whether they are the player on a ship, or a test player beside them there.</summary>
    private bool IsAboard(CombatEngine person)
        => Ferries?.Carrier != null && (person == Combat || _bots.Find(b => b.Engine == person) is { } bot && _decks.ContainsKey(bot.Actor));

    /// <summary>The player has left the ship, and their company with them.</summary>
    private void DisbandCrew(Vector3 to)
    {
        foreach (var bot in _bots.Where(b => _decks.ContainsKey(b.Actor)))
        {
            Place(bot.Actor, to);
            _decks.Remove(bot.Actor);
        }
        foreach (var pet in _pets.Where(p => _decks.ContainsKey(p.Npc)))
        {
            Place(pet.Npc, to);
            _decks.Remove(pet.Npc);
        }
    }

    // ------------------------------------------------------------------------------------------------ announcements

    private static string Clock12(double seconds) => $"{(int)seconds / 60}:{(int)seconds % 60:00}";

    private static string Course(Ferries.Ship ship)
    {
        var (leg, stop, wait) = Sailings.NextStop(ship.Def, ship.Leg, ship.Into);
        return $"Next stop: {Sailings.Describe(leg, stop)}, in {Clock12(wait)}.";
    }

    private void Welcome(Ferries.Ship ship)
    {
        if (ship.Small != null) { ShowMessage($"Right-click the boat or press {ShipKey} to take control of it.", 6.0); return; }
        string text = $"You are aboard {ship.Def.Name}." + (ship.Stop != null ? $" It sails in {Clock12(Math.Max(0, ship.Stop.Go - ship.Into))}." : "") + " " + Course(ship);
        ShowMessage(text, 6.0);
        if (!ship.Def.StaysInZone) ZoneAhead?.Invoke(ship.Def.After(ship.Leg).Zone);
    }

    private void TellStop(Ferries.Ship ship)
    {
        // Where a ship only waits for its next zone, there is nothing to tell.
        if (ship.Stop is { } stop && stop.Pier == null && stop.Name == null) return;
        string text = ship.Stop != null ? $"{ship.Def.Name} has reached {Sailings.Describe(ship.Leg, ship.Stop)}. It sails on in {Clock12(Math.Max(0, ship.Stop.Go - ship.Into))}.{(ship.Stop.Pier != null ? $" Press {ShipKey} to step ashore." : "")}"
            : $"{ship.Def.Name} is under way. {Course(ship)}";
        ShowMessage(text, 6.0);
    }

    /// <summary>Tells whoever comes to a pier about the ship there, or about the next one.</summary>
    private void NoticeBoats(Vector3 feet)
    {
        (Ferries.Ship Ship, int Stop)? near = null;
        foreach (var ship in Ferries!.All)
            if (ship.Small == null && ship.IsStill && ship.Away(feet) <= BoardingMeters) near = (ship, ship.Spot.Stop);
        if (near == null && Ferries.All.FirstOrDefault(s => s.Small != null && s.IsStill && s.Away(feet) <= SmallReachMeters) is { } small)
        {
            if (_toldOf?.Ship != small) ShowMessage($"A small boat lies here. Click it or press {ShipKey} to get in.", 5.0);
            _toldOf = (small, 0);
            return;
        }
        if (near is { } moored)
        {
            if (_toldOf == near) return;
            _toldOf = near;
            var stop = moored.Ship.Stop!;
            ShowMessage($"{moored.Ship.Def.Name} lies here for another {Clock12(Math.Max(0, stop.Go - moored.Ship.Into))}. Walk aboard, click it or press {ShipKey}. {Course(moored.Ship)}", 7.0);
            return;
        }
        if (_mapper is not { } mapper) return;
        // The one that comes next, of all that call at this pier.
        double soonest = double.MaxValue;
        foreach (var ship in Ferries.Fleet)
            for (int i = 0; i < ship.Leg.Stops.Length; i++)
                if (ship.Leg.Stops[i].Pier is [var x, var y, var z] && mapper.ToWorld(x, y, z).DistanceTo(feet) <= BoardingMeters && Until(ship, ship.Leg.Stops[i]) is var wait && wait < soonest)
                    (near, soonest) = ((ship, -1 - i), wait);
        if (near is { } coming && _toldOf != near)
            ShowMessage($"{coming.Ship.Def.Name} comes here in {Clock12(soonest)}. Type /boats for the timetable.", 6.0);
        _toldOf = near;
    }

    private static double Until(Ferries.Ship ship, BoatStop stop) => ((stop.Arrive - ship.Into) % ship.Def.Period + ship.Def.Period) % ship.Def.Period;

    /// <summary>/boats: every ship that calls here, and when.</summary>
    private void ListBoats()
    {
        if (Ferries is not { } ships || ships.Fleet.All(s => s.Small != null)) { Say(ChatKind.System, "No ships call here." + SmallHere); return; }
        Say(ChatKind.System, $"Ships in {ZoneExits.NameOf(_world.ZoneCode)}:");
        foreach (var (ship, stop) in ships.Fleet.SelectMany(s => s.Leg.Stops.Where(t => t.Pier != null || t.Name != null).Select(t => (s, t))).OrderBy(p => p.s.Stop == p.t ? 0 : Until(p.s, p.t)))
        {
            var (leg, next, _) = Sailings.NextStop(ship.Def, ship.Leg, stop.Go);
            string there = stop.Name is { } name ? $" at {name}" : "", on = $"then to {Sailings.Describe(leg, next)}";
            Say(ChatKind.System, ship.Here && ship.Stop == stop ? $"{ship.Def.Name} is{(there == "" ? " here" : there)} for another {Clock12(Math.Max(0, stop.Go - ship.Into))}, {on}."
                : $"{ship.Def.Name}{there} in {Clock12(Until(ship, stop))}, {on}.");
        }
        if (SmallHere != "") Say(ChatKind.System, SmallHere.Trim());
    }
}

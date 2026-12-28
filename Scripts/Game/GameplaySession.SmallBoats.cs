using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Steering the small boats. See docs/reference/boats.md.
public partial class GameplaySession
{
    private const float SmallReachMeters = 10f;
    private const float TellBoatSeconds = .1f;

    /// <summary>The boats of a world that no server shares. The player is number 1 there.</summary>
    private RowBook? _rowBook;
    /// <summary>The boat that the player steers, and the one they have asked the server for.</summary>
    private Ferries.Ship? _steers, _asked;
    private RowedBoat _lastTold;
    private float _tellBoatIn;

    private ushort RowerId => IsShared ? Online?.Id ?? 0 : (ushort)1;
    private static float ReachOf(Ferries.Ship ship) => ship.Small != null ? SmallReachMeters : BoardingMeters;
    private string SmallHere => Ferries?.Fleet.Count(s => s.Small != null) is > 0 and var n ? $" {(n == 1 ? "One small boat" : n + " small boats")} to steer yourself {(n == 1 ? "lies" : "lie")} here." : "";
    /// <summary>For the checks.</summary>
    internal Ferries.Ship? Steers => _steers;

    private void SteerByClick(Vector2 screen)
    {
        if (Ferries?.Pick(_world.CameraRig.Camera, screen) is not { Small: not null } ship) return;
        if (ship == Ferries.Carrier) Steer(ship);
        else Board(ship);
    }

    /// <summary>Takes control of the boat that the player is in, or lets go of it.</summary>
    internal void Steer(Ferries.Ship ship)
    {
        if (!Character.IsAlive || _reviveTimer > 0f) return;
        if (_steers == ship) { LetGo(); ShowMessage("You let go of the boat."); return; }
        if (ship.Small!.Rower != 0 && ship.Small.Rower != RowerId) { ShowMessage("Somebody else controls this boat."); return; }
        _asked = ship;
        Tell(RowDeed.Take, ship);
    }

    private RowedBoat Now(Ferries.Ship ship) => new(ship.Small!.Number, RowerId, false, ship.Place.Origin.X, ship.Place.Origin.Z, ship.Yaw, ship.Small.Speed);

    private void Tell(RowDeed what, Ferries.Ship ship)
    {
        var now = Now(ship);
        (_lastTold, _tellBoatIn) = (now, TellBoatSeconds);
        if (IsShared) { Online?.Tell(Msg.Row, w => RowBook.WriteDeed(w, what, now)); return; }
        if (_rowBook == null)
        {
            _rowBook = new RowBook();
            _rowBook.Changed += (boat, _) => HearRowed(_rowBook!.At(boat));
        }
        _rowBook.Do(RowerId, what, now);
    }

    private void HearRowed(BinaryReader r)
    {
        var (all, boats) = RowBook.Read(r);
        if (Ferries is not { } ships) return;
        if (all)
            foreach (var ship in ships.Fleet)
                if (ship.Small is { } small && boats.All(b => b.Boat != small.Number)) HearRowed(new RowedBoat(small.Number, 0, true));
        foreach (var boat in boats) HearRowed(boat);
    }

    private void HearRowed(RowedBoat told)
    {
        if (Ferries is not { } ships || ships.Small(told.Boat) is not { } ship) return;
        ships.Tell(told);
        bool mine = told.Rower != 0 && told.Rower == RowerId;
        if (_steers == ship && !mine) EndSteering();
        if (_asked != ship) return;
        _asked = null;
        if (!mine) { ShowMessage("Somebody else controls this boat."); return; }
        // They may have jumped out before the answer came.
        if (ships.Carrier != ship) { Tell(RowDeed.LetGo, ship); return; }
        _steers = ship;
        ship.Small!.Helm = Vector2.Zero;
        _world.Player!.Autorun = false;
        Look(BowOf(ship));
        ShowMessage($"You have control of the boat. Steer it with the movement keys. Right-click it or press {ShipKey} to let go.", 7.0);
    }

    /// <summary>The way a person faces who looks over the bow.</summary>
    private static float BowOf(Ferries.Ship ship) => MathF.Atan2(ship.Place.Basis.X.X, ship.Place.Basis.X.Z);

    /// <summary>In every physics step: the movement keys go to the boat.</summary>
    private void TakeHelm(PlayerController player)
    {
        player.Bow = _steers == null ? null : BowOf(_steers);
        if (_steers?.Small is not { } small) return;
        small.Helm = player.Helm;
        small.Haste = player.MoveSpeedMetersPerSecond / PlayerController.RunSpeed;
    }

    private void EndSteering()
    {
        if (_steers?.Small is not { } small) return;
        (small.Helm, small.Speed) = (null, 0f);
        _steers = null;
        if (_world.Player is { } player) (player.Bow, player.Autorun) = (null, false);
    }

    internal void LetGo()
    {
        if (_steers is not { } ship) return;
        ship.Small!.Speed = 0f;
        var now = Now(ship) with { Rower = 0 };
        EndSteering();
        Ferries!.Tell(now);
        Tell(RowDeed.LetGo, ship);
    }

    /// <summary>The server takes over the boats of this zone, or gives them back.</summary>
    private void ForgetOars()
    {
        EndSteering();
        (_asked, _rowBook) = (null, null);
        if (Ferries is { } ships)
            foreach (var ship in ships.Fleet) if (ship.Small is { } small) ships.Tell(new RowedBoat(small.Number, 0, true));
    }

    private void TickOars(float dt)
    {
        _rowBook?.Tick(dt, boat => Ferries?.Carrier?.Small?.Number == boat);
        if (_steers is not { } ship) return;
        if (!Character.IsAlive) { LetGo(); return; }
        _tellBoatIn -= dt;
        if (_tellBoatIn <= 0f && Now(ship) != _lastTold) Tell(RowDeed.Drive, ship);
    }
}

using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck;

/// <summary>A teleport that is on its way. Without a place it leads to the character's home.</summary>
/// <param name="Seconds">How long the spell takes, or 0 when it happens at once.</param>
internal sealed record Port(string Zone, SpellDestination? Place, float Seconds);

// Says when a teleport is coming, called off or done. The app shows it as a wormhole. Without a listener, as in most checks,
// the player is simply there. See docs/reference/wormhole.md.
public partial class GameplaySession
{
    /// <summary>The player is going to be teleported. It can come from their own cast or from somebody else's.</summary>
    internal event Action<Port>? PortOpened;
    /// <summary>Nothing came of it.</summary>
    internal event Action? PortClosed;
    /// <summary>The player leaves for another zone.</summary>
    internal event Action<Port>? PortTaken;
    /// <summary>The player goes elsewhere in this zone. The listener calls the action when nobody sees the change.</summary>
    internal event Action<Vector3, float, Action>? JumpTaken;

    private AbilityDef? _portCast;

    internal void OpenPort(Port port) => PortOpened?.Invoke(port);
    internal void ClosePort() => PortClosed?.Invoke();

    /// <summary>Follows the player's own cast, however it ends.</summary>
    private void WatchPorts()
    {
        SpellDestination? place = null;
        var cast = Character.IsAlive ? Combat.TravelCast(out place) : null;
        if (cast == _portCast) return;
        if (_portCast != null) ClosePort();
        _portCast = cast;
        if (cast == null) return;
        place ??= QuestRecord.Bind;
        OpenPort(new Port(EqAssetsIndex.CleanKey(place?.Zone ?? _start.ZoneCode), place, Combat.CastTotal));
    }

    private void TakePort(string zone, SpellDestination? place)
    {
        if (PortTaken != null) PortTaken(new Port(zone, place, 0f));
        else TravelRequested?.Invoke(zone, place);
    }

    /// <summary>Where a teleport inside this zone ends.</summary>
    internal (Vector3 At, float Yaw)? LandingHere(SpellDestination? place)
        => place != null ? _world.Landing(place) : (_world.HomeSpawn ?? _spawnPosition, _world.Player?.FacingYaw ?? 0f);

    private void Jump(Vector3 at, float yaw, Action go)
    {
        if (JumpTaken != null) JumpTaken(at, yaw, go);
        else go();
    }

    private bool JumpTo(SpellDestination place)
    {
        if (_world.Landing(place) is not { } spot) return false;
        Jump(spot.At, spot.Yaw, () => Arrive(place));
        return true;
    }
}

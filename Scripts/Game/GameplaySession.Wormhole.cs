using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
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
    internal Action<Port>? PortsForTest { get => PortTaken; set => PortTaken = value; }
    /// <summary>The player goes elsewhere in this zone. The listener calls the action when nobody sees the change.</summary>
    internal event Action<Vector3, float, Action>? JumpTaken;

    private AbilityDef? _portCast;
    /// <summary>The members of the group who see the wormhole of the player's own spell.</summary>
    private List<FarAid> _portWith = new();
    /// <summary>Whose spell will take the player along, and until when it can be believed.</summary>
    private (ushort From, string Spell, double Until)? _farPort;

    internal void OpenPort(Port port) => PortOpened?.Invoke(port);
    internal void ClosePort() => PortClosed?.Invoke();

    /// <summary>Follows the player's own cast, however it ends.</summary>
    private void WatchPorts()
    {
        if (_farPort is { } far && (Time.GetTicksMsec() / 1000.0 > far.Until || !Character.IsAlive)) EndFarPort();
        SpellDestination? place = null;
        var cast = Character.IsAlive ? Combat.TravelCast(out place) : null;
        if (cast == _portCast) return;
        if (_portCast != null)
        {
            ClosePort();
            foreach (var member in _portWith) member.Port(AidKind.PortClosed, _portCast, 0f);
            _portWith.Clear();
        }
        _portCast = cast;
        if (cast == null) return;
        if (cast is { TargetType: AbilityTarget.Group, Destination: not null })
        {
            _portWith = Combat.Companions(cast).Select(c => c.Aid).OfType<FarAid>().ToList();
            foreach (var member in _portWith) member.Port(AidKind.PortOpened, cast, Combat.CastTotal);
        }
        if (place != null && WhyNotPort(place.Zone) != null) return;
        var (zone, spot) = place != null ? (place.Zone, place) : Home;
        OpenPort(new Port(EqAssetsIndex.CleanKey(zone), spot, Combat.CastTotal));
    }

    /// <summary>The player's own spell is done. Everyone who still stands close comes along.</summary>
    private void TakeGroupAlong()
    {
        if (_portCast is not { TargetType: AbilityTarget.Group, Destination: { } place } spell) return;
        var reached = Combat.Companions(spell).ToList();
        foreach (var bot in _bots.Where(b => reached.Contains(b.Engine))) SendAway(bot, place);
        var near = reached.Select(c => c.Aid).OfType<FarAid>().ToHashSet();
        // Test players first: once their owner is gone, that game no longer hears what happens here.
        foreach (var member in near.OrderBy(m => m.IsPerson)) member.Port(AidKind.PortTaken, spell, 0f);
        _portWith.RemoveAll(near.Contains);
    }

    /// <summary>Somebody in the group is casting a spell that takes the player along. Only what the spell itself says counts.</summary>
    private void ReceivePort(ushort from, Peer peer, AidKind kind, AbilityDef spell, float seconds)
    {
        if (!spell.HasFlag("travel") || spell is not { TargetType: AbilityTarget.Group, Destination: { } place }) return;
        if (kind == AidKind.PortClosed) { if (_farPort is { } mine && mine.From == from && mine.Spell == spell.Id) EndFarPort(); return; }
        if (Parties.Own?.Members.Contains(PersonOf(from, peer.Look)) != true) return;
        if (kind == AidKind.PortOpened)
        {
            // Their own spell comes first.
            if (_portCast != null) return;
            if (WhyNotPort(place.Zone) is { } why) { ShowMessage(why, 4.0); return; }
            seconds = Math.Clamp(seconds, .5f, 30f);
            _farPort = (from, spell.Id, Time.GetTicksMsec() / 1000.0 + seconds + 5);
            ShowMessage($"{peer.Look.Name} is opening a way to {ZoneExits.NameOf(place.Zone)}.");
            OpenPort(new Port(EqAssetsIndex.CleanKey(place.Zone), place, seconds));
            return;
        }
        // Whoever dies in the last moment wakes up at the bind point instead.
        if (!Character.IsAlive) { EndFarPort(); return; }
        _farPort = null;
        Combat.CancelCast();
        TravelBySpell(place.Zone, place);
    }

    private void EndFarPort()
    {
        _farPort = null;
        if (_portCast == null) ClosePort();
    }

    private void TakePort(string zone, SpellDestination? place)
    {
        if (!ComeToRaidZone(zone, place, () => StartPort(zone, place))) StartPort(zone, place);
    }

    private void StartPort(string zone, SpellDestination? place)
    {
        _leftAt = RealSeconds;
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

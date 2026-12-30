using System.Reflection;
using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Which zone the player may enter next, so that it can be loaded before they are there. docs/reference/zone-lines.md.
public partial class GameplaySession
{
    /// <summary>A ship reaches the next zone this soon.</summary>
    private const double SailsSoonSeconds = 45;

    /// <param name="only">Only ways into this zone count.</param>
    /// <summary>The closest way into another zone that is open to the player: a zone line, a door or stone to click, a portal they wait in, or the ship they are on.</summary>
    internal (SpellDestination Place, float Meters)? WayNear(float reach, string? only = null)
    {
        if (_world.Player is not { } player || !Character.IsAlive || _reviveTimer > 0f || IsServer) return null;
        if (Ferries?.Carrier is { Small: null } ship)
        {
            if (ship.Def.StaysInZone || ship.Leg.End - ship.Into > SailsSoonSeconds) return null;
            string next = ship.Def.After(ship.Leg).Zone;
            return Goes(next) ? (new SpellDestination(next, 0f, 0f, 0f, 0f, Deck: AboardNow), 0f) : null;
        }
        // Whoever only runs through the circle does not want to go there.
        if (_inPortal is { } portal && Time.GetTicksMsec() / 1000.0 - _portalSince > PortalMeantSeconds) return Goes(portal.To.To) ? (portal.To.From(0, 0, 0, 0), 0f) : null;
        Vector3 at = player.GlobalPosition + Vector3.Up * .8f;
        (SpellDestination, float)? best = null;
        if (_world.Regions is { } regions && regions.LineNear(at, reach, exit => Goes(exit.To)) is var (exit, meters))
        {
            Vector3 here = regions.ToServer(player.GlobalPosition);
            (best, reach) = ((exit.From(here.X, here.Y, here.Z, HeadingOf(player.FacingYaw)), meters), meters);
        }
        foreach (var door in Doors?.All ?? [])
        {
            if (door.Def is not { Kind: DoorKind.Teleporter, Usable: true, To: { } to } || !IsInstanceValid(door.Body)) continue;
            float far = door.Body.GlobalPosition.DistanceTo(at);
            if (far >= reach || !Goes(to.Zone)) continue;
            (best, reach) = ((new SpellDestination(to.Zone, to.X, to.Y, to.Z, to.Heading), far), far);
        }
        return best;

        bool Goes(string zone) => (only == null || EqAssetsIndex.CleanKey(zone) == only) && Leads(zone);
    }

    /// <summary>Whether the player could walk into that zone now. Raid zones are left out, because most players go into a copy of their own there. Of a dungeon the open one is loaded, and dropped if they choose otherwise.</summary>
    private bool Leads(string zone)
    {
        zone = EqAssetsIndex.CleanKey(zone);
        return zone != EqAssetsIndex.CleanKey(_world.ZoneCode) && RaidGates.ByZone(zone) is null or { IsDungeon: true } && WhyNotPort(zone) == null;
    }

    /// <summary>Everything that was made for a session that never began. Its windows are not in the scene yet, so nothing else frees them.</summary>
    internal List<Node> Unused()
    {
        Actors?.DropWaiting();
        var found = new HashSet<Node>();
        Look(this);
        return [.. found];

        // A window may keep parts that it only puts together once it is in the scene.
        void Look(Node owner)
        {
            if (!found.Add(owner)) return;
            for (var type = owner.GetType(); type != null && type.Assembly == typeof(GameplaySession).Assembly; type = type.BaseType)
                foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    if (field.GetValue(owner) is Node node && IsInstanceValid(node) && node.GetParent() == null && !node.IsInsideTree()) Look(node);
        }
    }
}

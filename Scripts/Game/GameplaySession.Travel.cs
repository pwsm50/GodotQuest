using CampCheck.Game.Combat;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Ways into another zone: zone lines, boats and arrivals. See docs/reference/zone-lines.md.
public partial class GameplaySession
{
    private const float BoardingMeters = 25f;
    /// <summary>A wider step than this between two looks is a teleport, not running.</summary>
    private const float LongestStepMeters = 10f;
    private const float BodyReachMeters = .5f;

    /// <summary>The player leaves for another zone. Without a destination they go to their guild hall.</summary>
    internal event Action<string, SpellDestination?>? TravelRequested;

    internal Ferries? Ferries { get; private set; }

    private Vector3? _lineFrom;
    /// <summary>Off after every arrival until the player stands clear of all lines, so nobody is sent straight back.</summary>
    private bool _lineArmed;
    private Ferries.Moored? _nearBoat;

    private void WireFerries()
    {
        var here = ZoneExits.Boats.Where(b => b.Zone == _world.ZoneCode && ZoneExits.IsOpen(b.Zone, b.To.To)).ToList();
        if (here.Count == 0 || EqZoneMapper.TryLoad(_world.AssetsRoot, _world.ZoneCode, _world.Meta.UnitScale) is not { } mapper) return;
        Ferries = new Ferries(mapper, _world.AssetsRoot, here, _world.Meta.UnitScale);
        _world.WorldRoot.AddChild(Ferries);
    }

    private void CheckZoneLines(Vector3 feet)
    {
        NoticeBoats(feet);
        if (WaitInPortal(feet)) return;
        var regions = _world.Regions;
        if (regions == null && Doors == null) return;
        Vector3 to = feet + Vector3.Up * .1f, from = _lineFrom ?? to;
        _lineFrom = to;
        if (from.DistanceTo(to) > LongestStepMeters) from = to;
        // Some volumes are thinner than a fast runner's step.
        int steps = Math.Max(1, (int)MathF.Ceiling(from.DistanceTo(to) / .25f));
        Vector3 ahead = _world.Player is { } walker ? new Vector3(MathF.Sin(walker.FacingYaw), 0f, MathF.Cos(walker.FacingYaw)) * BodyReachMeters : Vector3.Zero;
        ZoneRegions.Line? line = null;
        ZoneDoors.Placed? touched = null;
        for (int i = 1; i <= steps && line == null && touched == null; i++)
        {
            Vector3 at = from.Lerp(to, (float)i / steps);
            // One in the canals of Freeport lies flat on the bottom, so the feet count too.
            // So does the front of the body: some portals stand on a sill that only a good jump reaches.
            line = regions?.LineAt(at + Vector3.Up * .8f) ?? regions?.LineAt(at) ?? regions?.LineAt(at + ahead + Vector3.Up * .8f);
            if (line?.Exit == null) touched = Doors?.Touched(at);
        }
        if (line == null && touched == null) { _lineArmed = true; return; }
        if (!_lineArmed) return;
        _lineArmed = false;
        if (touched != null) { UseDoor(touched, feet, onFoot: true); return; }
        if (line?.Exit is not { } exit) return;
        Vector3 left = regions!.ToServer(feet);
        GD.Print($"EverQuest: zone line {line.Number} in {_world.ZoneCode} -> {exit.To}");
        var place = exit.From(left.X, left.Y, left.Z, HeadingOf(_world.Player!.FacingYaw));
        if (PlaneAccess.Of(exit.To) is { } plane) AskQuestLeave(plane.Id, () => EnterPlane(place, onFoot: true));
        else Travel(place, onFoot: true);
    }

    /// <summary>Through a portal or over a zone line into one of the Planes of Power, for those who may.</summary>
    private void EnterPlane(SpellDestination place, bool onFoot)
    {
        if (!Character.IsAlive) return;
        string zone = EqAssetsIndex.CleanKey(place.Zone);
        if (zone != EqAssetsIndex.CleanKey(_world.ZoneCode) && ZoneExits.IsOpen(_world.ZoneCode, zone) && PlaneAccess.WhyNot(zone, Character.Level, QuestRecord.Memory) is { } why)
        {
            ShowMessage(why, 4.0);
            Say(ChatKind.System, why + (PlaneAccess.Of(zone) is { Hint: { } hint } ? $" It takes: {hint}." : "") + (Escape.DebugEnabled ? " Debug Mode: /flags all gives you every flag." : " /flags lists what you have."));
            return;
        }
        Travel(place, onFoot);
    }

    /// <summary>/flags shows which planes the character may enter. In Debug Mode "all" and "none" give and take the flags.</summary>
    private void ShowFlags(string order)
    {
        if (!Expansions.Has(Expansions.PlanesOfPower)) { Say(ChatKind.System, "The Planes of Power are not open yet."); return; }
        string wish = order.Trim().ToLowerInvariant();
        if (wish is "all" or "none")
        {
            if (!Escape.DebugEnabled) { Say(ChatKind.System, "Only in Debug Mode."); return; }
            PlaneAccess.SetAll(QuestRecord.Memory, wish == "all");
            WorldChanged?.Invoke();
            Say(ChatKind.System, wish == "all" ? "You have every flag of the Planes of Power." : "Your flags for the Planes of Power are gone.");
            return;
        }
        Say(ChatKind.System, "Planes of Power. Seer Mal Nae`Shi in the Plane of Knowledge tells you more about your progress.");
        foreach (var plane in PlaneAccess.All.OrderBy(p => PlaneAccess.WhyNot(p.Zone, Character.Level, QuestRecord.Memory) != null))
            Say(ChatKind.System, PlaneAccess.WhyNot(plane.Zone, Character.Level, QuestRecord.Memory) == null ? $"Open: {plane.Name}"
                : $"Closed: {plane.Name}. {(Character.Level < plane.Level ? $"Level {plane.Level} at least. " : "")}{plane.Hint}");
    }

    internal void StepLineForTest(Vector3 feet, bool fresh)
    {
        if (fresh) _lineFrom = null;
        CheckZoneLines(feet);
    }

    /// <summary>Takes the player to a place in this zone or another one, unless its expansion is closed.</summary>
    /// <param name="onFoot">Over a zone line or by boat. Everything else is a teleport.</param>
    internal bool Travel(SpellDestination place, bool onFoot = false)
    {
        string zone = EqAssetsIndex.CleanKey(place.Zone), here = EqAssetsIndex.CleanKey(_world.ZoneCode);
        if (!ZoneExits.IsOpen(here, zone)) { ShowMessage($"The way to {ZoneExits.NameOf(zone)} is not open yet.", 4.0); return false; }
        if (zone == here) return onFoot ? Arrive(place) : JumpTo(place);
        if (onFoot) TravelRequested?.Invoke(zone, place);
        else TakePort(zone, place);
        return true;
    }

    private void NoticeBoats(Vector3 feet)
    {
        var near = Ferries?.All.FirstOrDefault(b => b.Dock.DistanceTo(feet) <= BoardingMeters);
        if (near != null && near != _nearBoat) ShowMessage($"{near.Def.Name} is moored here. Click the boat to sail to {ZoneExits.NameOf(near.Def.To.To)}.", 6.0);
        _nearBoat = near;
    }

    private const double PortalSeconds = 10;
    private (Portal Def, Vector3 At, float Reach)[]? _portals;
    private Portal? _inPortal;
    private double _portalSince;
    /// <summary>Off after every arrival until the player has left the circle, like the zone lines.</summary>
    private bool _portalArmed;

    /// <summary>Whoever stays in the circle of the spires for a while goes to the Nexus or back.</summary>
    private bool WaitInPortal(Vector3 feet)
    {
        if (_portals == null)
        {
            var here = ZoneExits.Portals.Where(p => p.Zone == _world.ZoneCode).ToArray();
            _portals = here.Length > 0 && EqZoneMapper.TryLoad(_world.AssetsRoot, _world.ZoneCode, _world.Meta.UnitScale) is { } mapper
                ? here.Select(p => (p, mapper.ToWorld(p.At[0], p.At[1], p.At[2]), mapper.ToWorld(p.Reach, 0f, 0f).DistanceTo(mapper.ToWorld(0f, 0f, 0f)))).ToArray() : [];
        }
        Portal? inside = null;
        foreach (var (def, at, reach) in _portals)
            if (new Vector2(at.X - feet.X, at.Z - feet.Z).Length() <= reach && Math.Abs(at.Y - feet.Y) < 4f) inside = def;
        if (inside == null) { (_inPortal, _portalArmed) = (null, true); return false; }
        if (!_portalArmed || !Character.IsAlive || !ZoneExits.IsOpen(inside.Zone, inside.To.To)) return false;
        double now = Time.GetTicksMsec() / 1000.0;
        if (inside != _inPortal)
        {
            (_inPortal, _portalSince) = (inside, now);
            ShowMessage($"The portal to {inside.Name} opens in {PortalSeconds:0} seconds. Stay where you are to go through.", 6.0);
            return false;
        }
        if (now - _portalSince < PortalSeconds) return false;
        (_inPortal, _portalArmed) = (null, false);
        return Travel(inside.To.From(0, 0, 0, 0), onFoot: true);
    }

    private bool ClickBoat(Vector2 screen)
    {
        if (Ferries?.Pick(_world.CameraRig.Camera, screen) is not { } boat) return false;
        Board(boat);
        return true;
    }

    internal bool Board(Ferries.Moored boat)
    {
        if (_world.Player is not { } player || !Character.IsAlive || _reviveTimer > 0f) return false;
        if (player.GlobalPosition.DistanceTo(boat.Dock) > BoardingMeters) { ShowMessage($"You are too far away from {boat.Def.Name}."); return false; }
        return Travel(boat.Def.To.From(0, 0, 0, 0), onFoot: true);
    }

    /// <summary>EverQuest headings count 512 to a circle, 0 along the server's y and 128 along its x.</summary>
    internal static float YawOf(float heading) => heading * MathF.Tau / 512f - MathF.PI / 2f;
    internal static float HeadingOf(float yaw) => Mathf.PosMod((yaw + MathF.PI / 2f) * 512f / MathF.Tau, 512f);

    /// <summary>Puts the player on a spot given in server coordinates. False when the zone has no map for them.</summary>
    internal bool Arrive(SpellDestination place)
    {
        if (_world.Landing(place) is not var (at, yaw)) return false;
        MovePlayer(at);
        _world.Player?.SetFacingYaw(yaw);
        _world.CameraRig.AddYaw(yaw - Mathf.Pi - _world.CameraRig.Yaw);
        return true;
    }
}

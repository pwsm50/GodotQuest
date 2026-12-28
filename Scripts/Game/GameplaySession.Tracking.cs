using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Tracking;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// What this character tracks. The rules are in Scripts/Game/Tracking, the maps and the trail only show them.
public partial class GameplaySession
{
    /// <summary>Following a trail trains the skill, but not each time the list is clicked.</summary>
    private const float PracticeSeconds = 8f;
    private readonly Tracker _tracker = new();
    private GuideTrail? _trail3D;
    private float _practiceWait;
    private (string, int, string) _who;
    internal Tracker Tracker => _tracker;
    private readonly Waypoint _waypoint = new();
    internal Waypoint Waypoint => _waypoint;
    internal GuideTrail? Trail => _trail3D;
    internal Tombstones Tombstones { get; } = new();
    private bool _tombstonesStale = true;
    internal SkillTunerUI? SkillTuner { get; private set; }

    private void WireTracking()
    {
        _trail3D = new GuideTrail(_world);
        _world.WorldRoot.AddChild(_trail3D);
        _world.Hud.SetTracker(_tracker);
        _world.Hud.SetWaypoint(_waypoint);
        _world.Hud.SetTombstones(Tombstones);
        _world.Hud.SetTarget(() => Target);
        Graves.Appeared += (_, _) => _tombstonesStale = true;
        Graves.Vanished += _ => _tombstonesStale = true;
        _world.Hud.WaypointPicked += SetWaypoint;
        _world.Hud.NoGround += () => ShowMessage("There is no ground there to walk to.");
        _world.Hud.TrailPicked += FollowTrail;
        _tracker.Lost += name => ShowMessage($"You have lost the trail of {name}.");
        _tracker.Found += name => ShowMessage($"You have found {name}.");
        _tracker.Turned += on => ShowMessage(on ? "You look for tracks again." : "You stop looking for tracks.");
        Combat.AbilityCast += ability => { if (ability.IsTracking) ShowTracks(); };
        LearnToTrack();
    }

    private void LearnToTrack()
    {
        if (Character.DebugSkills.ContainsKey(SkillDatabase.Track)) return;
        if (SkillDatabase.LearnTracking(Character)) _tracker.LookSoon();
        // Druids from before this skill did anything lack its button.
        if (SkillDatabase.IsUsable(Character, SkillDatabase.Track)) ProgressionHelper.LearnAutoAbilities(Character);
    }

    private void ShowTracks()
    {
        if (!_tracker.Able) { ShowMessage("You find no tracks."); return; }
        _tracker.Turn(true);
        if (!_world.Hud.WorldMapVisible) _world.Hud.ToggleWorldMap();
    }

    internal void FollowTrail(string? id)
    {
        bool had = _tracker.FollowedId != null;
        foreach (var c in _tracker.Contacts)
            if (c.Id == id && Tracker.IsFound(c, _world.Player!.GlobalPosition.Y))
            {
                ShowMessage($"{c.Name} is right beside you.");
                return;
            }
        _tracker.Follow(id);
        if (_tracker.Followed is not { } mob)
        {
            if (had) ShowMessage("You stop following the trail.");
            return;
        }
        ShowMessage($"You begin to track {mob.Name}.");
        if (_practiceWait > 0) return;
        _practiceWait = PracticeSeconds;
        Combat.Practice(SkillDatabase.Track);
    }

    /// <summary>Sends the wisp to a place on the map, or clears the waypoint with null. The newest choice leads, so a creature is let go of.</summary>
    internal void SetWaypoint(WaypointPlace? place)
    {
        if (place == null)
        {
            if (_waypoint.Place == null) return;
            _waypoint.Set(null);
            ShowMessage("Your waypoint is cleared.");
            return;
        }
        if (place.Zone == "" && Waypoint.IsReached(place, _world.Player!.GlobalPosition, null)) { ShowMessage("You are already there."); return; }
        _tracker.Follow(null);
        _waypoint.Set(place);
        ShowMessage(place.Zone == "" ? "Waypoint set. The wisp leads you there." : $"Waypoint set. The wisp leads you to {place.Zone}.");
    }

    /// <summary>The followed creature comes first. The waypoint waits until it is found, lost or let go.</summary>
    private GuideTrail.Goal? GuideTo()
    {
        if (_tracker.Followed is { } mob) return new(mob.Id, new Vector3(mob.X, mob.Y, mob.Z));
        return _waypoint.Place is { } place ? new(WaypointId, place.At, place.Floors) : null;
    }

    private string WaypointId => "waypoint " + _waypoint.Version;

    private void CheckWaypoint(Vector3 feet)
    {
        // Whoever goes to a zone line wants to cross it, and leaves the waypoint behind with the zone.
        if (_waypoint.Place is not { Zone: "" } place || !Character.IsAlive) return;
        float? found = _trail3D is { Arrived: true } trail && trail.GoalId == WaypointId ? trail.End.Y : null;
        if (!Waypoint.IsReached(place, feet, found)) return;
        _waypoint.Set(null);
        ShowMessage("You have reached your waypoint.");
    }

    private void TickTracking(float step, Vector3 feet)
    {
        _practiceWait -= step;
        if (_tombstonesStale)
        {
            _tombstonesStale = false;
            Tombstones.Show(Graves.All.Where(IsHere));
        }
        _tracker.Tick(step, Character, feet.X, feet.Y, feet.Z, Content.Npcs, npc => !_combatMobs.TryGetValue(npc.Id, out var mob) || mob.Owner == null);
        CheckWaypoint(feet);
        _trail3D?.Tick(step, GuideTo(), feet);
        var who = (Character.Name, Character.Level, Character.ClassName);
        if (who == _who) return;
        _who = who;
        LearnToTrack();
        _world.Hud.SetWho(Character.Name, Character.Level, Character.ClassName);
    }

    internal void OpenSkillTunerForTest() => OpenSkillTuner();

    internal void TickTrackingForTest(float step, Vector3 feet) => TickTracking(step, feet);

    private void OpenSkillTuner()
    {
        if (SkillTuner == null)
        {
            SkillTuner = new SkillTunerUI(Character);
            SkillTuner.Changed += () =>
            {
                _tracker.LookSoon();
                Sheet.Refresh();
            };
            AddChild(SkillTuner);
        }
        DebugTools?.Hide();
        SkillTuner.Open();
    }
}

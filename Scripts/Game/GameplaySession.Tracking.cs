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
    internal GuideTrail? Trail => _trail3D;
    internal SkillTunerUI? SkillTuner { get; private set; }

    private void WireTracking()
    {
        _trail3D = new GuideTrail(_world);
        _world.WorldRoot.AddChild(_trail3D);
        _world.Hud.SetTracker(_tracker);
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

    private void TickTracking(float step, Vector3 feet)
    {
        _practiceWait -= step;
        _tracker.Tick(step, Character, feet.X, feet.Y, feet.Z, Content.Npcs, npc => !_combatMobs.TryGetValue(npc.Id, out var mob) || mob.Owner == null);
        _trail3D?.Tick(step, _tracker, feet);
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

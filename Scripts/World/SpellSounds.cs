using CampCheck.Game.Combat;
using CampCheck.UI;
using Godot;

namespace CampCheck.World;

internal sealed partial class CombatSounds
{
    private Vector3? _previousStep;
    private float _walked;
    private bool _left;
    private readonly HashSet<string> _melodyHeard = new();
    private int _melodyStart;
    /// <summary>How many songs of the player were meant to be heard.</summary>
    internal int SongCues { get; private set; }

    /// <summary>With the setting for it, Melody lets each of its songs be heard once until it is started again.</summary>
    private bool Heard(AbilityDef song)
    {
        if (!_game.Combat.IsMelodyEnabled) return true;
        if (_melodyStart != _game.Combat.MelodyStarts) { _melodyStart = _game.Combat.MelodyStarts; _melodyHeard.Clear(); }
        return _melodyHeard.Add(song.Id) || !_game.Settings.MelodyHeardOnce;
    }

    public override void _EnterTree()
    {
        _game.Combat.AbilityCast += CastCue;
        _game.Character.LeveledUp += LevelCue;
    }

    public override void _ExitTree()
    {
        _game.Combat.AbilityCast -= CastCue;
        _game.Character.LeveledUp -= LevelCue;
    }

    private void LevelCue(int level)
    {
        if (_world.Player is { } player)
            Play("levelup", player.GlobalPosition + Vector3.Up, -3, "Master", vary: 0);
    }

    private void CastCue(AbilityDef ability)
    {
        if (_world.Player is not { } player || !(ability.IsSpell || ability.IsSong)) return;
        if (ability.IsSong)
        {
            if (!Heard(ability)) return;
            SongCues++;
        }
        // The archives expose five generic effects. These assignments are mix choices.
        string cue = ability.IsSong ? ability.InstrumentType switch
        {
            BardInstrument.Percussion => "spell_1",
            BardInstrument.Stringed => "spell_2",
            BardInstrument.Wind => "spell_3",
            BardInstrument.Brass => "spell_4",
            _ => "spell_5"
        } : ability.School switch
        {
            MagicSchool.Abjuration => "spell_1",
            MagicSchool.Alteration => "spell_2",
            MagicSchool.Conjuration => "spell_3",
            MagicSchool.Divination => "spell_4",
            MagicSchool.Evocation => "spell_5",
            _ => "spelcast"
        };
        Play(cue, player.GlobalPosition + Vector3.Up, ability.IsSong ? -9 : -5, vary: 0);
    }

    private void Footsteps(double delta)
    {
        if (_world.Player is not { IsGrounded:true, IsSwimming:false, IsLevitating:false,
            IsDead:false, Flying:false } player)
        {
            _walked = 0;
            _previousStep = null;
            return;
        }
        var position = player.GlobalPosition;
        var offset = position - (_previousStep ?? position);
        _previousStep = position;
        float distance = new Vector2(offset.X,offset.Z).Length();
        if (delta <= 0 || distance > 3 || distance < .0001f) { _walked = 0; return; }
        bool run = distance / delta >= 3.5;
        float stride = run ? 1.75f : 1.1f;
        _walked += distance;
        if (_walked < stride) return;
        _walked %= stride;
        _left = !_left;
        Play((run ? "steprun" : "stepwlk") + (_left ? "l" : "r"), position, -10, GameSettings.EnvironmentBus);
    }
}

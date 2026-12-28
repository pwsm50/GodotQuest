using System;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

// What health and mana come back by themselves, the same for the player and for test players. The numbers come from
// the EQMacEmu (TAKP) server source, which follows the client. See docs/reference/combat-movement.md.
public sealed partial class CombatEngine
{
    private const float RestedAfterSeconds = 60f;
    private const string MustStand = "You must be standing to cast a spell.";

    private float _recoveryTimer;
    private float _satFor;

    /// <summary>Sitting brings health and mana back faster, but every blow lands with full force.</summary>
    public bool PlayerSitting { get; set; }
    /// <summary>The character has to get up, because an attack was started.</summary>
    public event Action? StoodUp;

    private void StandUp()
    {
        if (!PlayerSitting) return;
        PlayerSitting = false;
        StoodUp?.Invoke();
    }

    /// <summary>Health every six seconds: 1, or 2 sitting. After a minute of sitting 1 more from level 20 and another at 50. Trolls and Iksar get twice as much.</summary>
    public static int HealthRecovery(RaceId race, int level, bool sitting, bool rested)
    {
        int amount = sitting ? 2 : 1;
        if (sitting && rested) amount += level >= 50 ? 2 : level >= 20 ? 1 : 0;
        return race is RaceId.Troll or RaceId.Iksar ? amount * 2 : amount;
    }

    /// <summary>Mana every six seconds: 1, or 2 sitting. Those who can meditate get 4 and a fifteenth of the skill instead. Bards cannot.</summary>
    public static int ManaRecovery(ClassId cls, int meditate, bool sitting)
        => !sitting ? 1 : cls == ClassId.Bard || meditate <= 0 ? 2 : meditate == 1 ? 3 : 4 + meditate / 15;

    private void TickRecovery(float dt)
    {
        bool resting = IsResting;
        _satFor = resting ? _satFor + dt : 0f;
        _recoveryTimer += dt;
        if (_recoveryTimer < EffectTickSeconds) return;
        _recoveryTimer -= EffectTickSeconds;
        if (_player.Hp < _player.MaxHp) _player.Heal(HealthRecovery(_player.Race, _player.Level, resting, _satFor >= RestedAfterSeconds) + _player.Alternate.Value(AaEffect.Health));
        if (_player.Mana >= _player.MaxMana || _player.Appetite.IsStarving) return;
        _player.RestoreMana(ManaRecovery(_player.Class, _player.GetSkill(SkillDatabase.Meditate), resting) + _player.Alternate.Value(AaEffect.Mana));
        if (resting && _player.Class != ClassId.Bard) RollSkillUp(SkillDatabase.Meditate);
    }
}

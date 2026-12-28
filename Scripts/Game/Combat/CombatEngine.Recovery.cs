using System;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;

namespace CampCheck.Game.Combat;

// What health and mana come back by themselves, the same for the player and for test players. The numbers come from
// the EQMacEmu (TAKP) server source, which follows the client. See docs/reference/combat-movement.md.
public sealed partial class CombatEngine
{
    private const float RestedAfterSeconds = 60f;
    private const string MustStand = "You must be standing to cast a spell.";

    private float _recoveryTimer;
    private float _satFor;
    /// <summary>Hundredths of a point that wait for the next time, so that 150% of 1 is 3 in two times.</summary>
    private int _healthRest, _manaRest;

    /// <summary>Sitting brings health back faster, but every blow lands with full force.</summary>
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

    /// <summary>Mana every six seconds: 2. Those who can meditate get 4 and a fifteenth of the skill instead. Bards cannot. EverQuest gives this only to those who sit. Here nobody has to, as Paul wishes.</summary>
    public static int ManaRecovery(ClassId cls, int meditate)
        => cls == ClassId.Bard || meditate <= 0 ? 2 : meditate == 1 ? 3 : 4 + meditate / 15;

    private void TickRecovery(float dt)
    {
        bool resting = IsResting;
        _satFor = resting ? _satFor + dt : 0f;
        _recoveryTimer += dt;
        if (_recoveryTimer < EffectTickSeconds) return;
        _recoveryTimer -= EffectTickSeconds;
        var rates = RecoveryRates.Current;
        bool fighting = HasEngagedEnemy();
        if (_player.Hp < _player.MaxHp)
            _player.Heal(AtRate(HealthRecovery(_player.Race, _player.Level, resting, _satFor >= RestedAfterSeconds) + _player.Alternate.Value(AaEffect.Health), fighting ? rates.HealthFighting : rates.Health, ref _healthRest));
        if (_player.Mana >= _player.MaxMana || _player.Appetite.IsStarving) return;
        _player.RestoreMana(AtRate(ManaRecovery(_player.Class, _player.GetSkill(SkillDatabase.Meditate)) + _player.Alternate.Value(AaEffect.Mana), fighting ? rates.ManaFighting : rates.Mana, ref _manaRest));
        if (_player.Class != ClassId.Bard) RollSkillUp(SkillDatabase.Meditate);
    }

    private static int AtRate(int amount, int percent, ref int rest)
    {
        int hundredths = amount * percent + rest;
        rest = hundredths % 100;
        return hundredths / 100;
    }
}

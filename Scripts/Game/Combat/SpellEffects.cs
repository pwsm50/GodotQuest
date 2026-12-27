using System;
using System.Collections.Generic;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

/// <summary>Turns the lasting part of an EverQuest spell into an effect on a creature or a player.</summary>
internal static class SpellEffects
{
    /// <param name="level">Level of the caster.</param>
    public static ActiveEffect? Build(MobSpell spell, int level, int targetLevel, bool onPlayer, Random rng)
    {
        float seconds = spell.Duration(level), held = 0f;
        var effect = new ActiveEffect
        {
            Id = spell.EffectId, Name = spell.Name, Source = "Spell", IsDebuff = !spell.IsBeneficial,
            IconGlyph = spell.Name.Length > 0 ? spell.Name[..1].ToUpperInvariant() : "*",
        };
        bool any = false;
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(level, rng);
            bool lasts = seconds != 0f, used = true;
            if (fx.HasLevelLimit && fx.Max > 0 && targetLevel > fx.Max) continue;
            if (fx.Kind is 21 or 64) { effect.IsStun = true; held = Math.Max(held, Math.Clamp(value / 1000f, 0.5f, 12f)); any = true; continue; }
            if (!lasts) continue;
            switch (fx.Kind)
            {
                case 0 or 100: effect.HpPerTick += value; break;
                case 1: effect.AcModifier += value / 3; break;
                case 2: effect.AttackModifier += value; break;
                case 3: if (value < 0) { effect.SlowPct = Math.Max(effect.SlowPct, -value); effect.IsSnare = true; } else effect.RunSpeedPct = value; break;
                case 4: AddStat(StatId.Strength, value); break;
                case 5: AddStat(StatId.Dexterity, value); break;
                case 6: AddStat(StatId.Agility, value); break;
                case 7: AddStat(StatId.Stamina, value); break;
                case 8: AddStat(StatId.Intelligence, value); break;
                case 9: AddStat(StatId.Wisdom, value); break;
                case 10: AddStat(StatId.Charisma, value); break;
                // Percent of normal attack speed.
                case 11: if (value >= 100) effect.HastePct = value - 100; else if (onPlayer) effect.HastePct = value - 100; else effect.SlowPct = 100 - value; break;
                case 15: effect.ManaPerTick += value; break;
                case 12 when onPlayer: effect.IsInvisible = true; break;
                // Seeing the invisible, breathing water and night vision show as a buff. The game has nothing they would change.
                case 13 or 14 or 65 or 66 when onPlayer: break;
                case 18 or 30 or 86 when !onPlayer: effect.IsLull = true; break;
                case 20: effect.IsBlind = true; break;
                case 22: effect.IsCharm = true; break;
                case 23: effect.IsFear = true; break;
                case 28 when onPlayer: effect.HidesFromUndead = true; break;
                case 31: effect.IsMez = true; break;
                // Not worth a place among the effects by themselves, but cures count them down.
                case 35: effect.DiseaseCounters += value; used = false; break;
                case 36: effect.PoisonCounters += value; used = false; break;
                case 40 when onPlayer: effect.IsInvulnerable = true; break;
                case 46: AddResist(ResistType.Fire, value); break;
                case 47: AddResist(ResistType.Cold, value); break;
                case 48: AddResist(ResistType.Poison, value); break;
                case 49: AddResist(ResistType.Disease, value); break;
                case 50: AddResist(ResistType.Magic, value); break;
                case 111: foreach (ResistType type in Enum.GetValues<ResistType>()) if (type != ResistType.None) AddResist(type, value); break;
                case 55: effect.Rune += value; break;
                case 57 when onPlayer: effect.IsLevitating = true; break;
                case 58 when onPlayer: effect.IllusionRace = value; break;
                case 59: effect.DamageShield += Math.Abs(value); break;
                case 69: effect.MaxHpModifier += value; break;
                case 85 when onPlayer: effect.ProcSpell = fx.Base; break;
                case 97 when onPlayer: effect.MaxManaModifier += value; break;
                case 87 when onPlayer: effect.ZoomPercent = value; break;
                case 96: effect.IsSilence = true; break;
                case 99: effect.IsRoot = true; break;
                default: used = false; break;
            }
            any |= used;
        }
        if (!any) return null;
        // A stun has its own length. The rest of the spell, if it has any, lasts as long as the spell.
        effect.DurationSeconds = effect.RemainingSeconds = seconds == 0f ? held : seconds < 0f ? 0f : effect.IsStun ? held : seconds;
        return effect;

        void AddStat(StatId stat, int value) => effect.StatModifiers[stat] = effect.StatModifiers.GetValueOrDefault(stat) + value;
        void AddResist(ResistType type, int value) => effect.ResistModifiers[CombatEngine.ResistCode(type)] = effect.ResistModifiers.GetValueOrDefault(CombatEngine.ResistCode(type)) + value;
    }
}

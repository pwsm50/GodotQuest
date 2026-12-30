using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

/// <summary>Turns the lasting part of an EverQuest spell into an effect on a creature or a player.</summary>
internal static class SpellEffects
{
    internal const int Growing = 122, Screech = 123;
    /// <summary>The most percent that a spell takes from running.</summary>
    internal const int MostSnare = 85;
    private const int GrowthPerTick = 12, FirstFocus = 124, LastFocus = 132;

    internal static StatId StatOf(int kind) => kind switch
    {
        4 => StatId.Strength, 5 => StatId.Dexterity, 6 => StatId.Agility, 7 => StatId.Stamina, 8 => StatId.Intelligence, 9 => StatId.Wisdom, _ => StatId.Charisma,
    };
    internal static ResistType ResistOf(int kind) => kind switch
    {
        46 => ResistType.Fire, 47 => ResistType.Cold, 48 => ResistType.Poison, 49 => ResistType.Disease, _ => ResistType.Magic,
    };

    /// <summary>
    /// What an instrument strengthens in a song, as in IsInstrumentModdableSpellEffect of the TAKP server: health, armor, attack, running, attributes,
    /// endurance, resistances, runes and damage shields. Haste, mana over time, sleep, charm and fear are the same with any instrument.
    /// </summary>
    internal static bool InstrumentsReach(int kind) => kind is >= 0 and <= 10 or 24 or >= 46 and <= 50 or 55 or 59 or 78 or 111;

    /// <param name="level">Level of the caster.</param>
    /// <param name="tenths">What the bard's instrument makes of a song, in tenths.</param>
    public static ActiveEffect? Build(MobSpell spell, int level, int targetLevel, bool onPlayer, Random rng, int tenths = 10)
    {
        float seconds = spell.Duration(level), held = 0f;
        var effect = new ActiveEffect
        {
            Id = spell.EffectId, Name = spell.Name, Source = "Spell", IsDebuff = !spell.IsBeneficial,
            IconGlyph = spell.Name.Length > 0 ? spell.Name[..1].ToUpperInvariant() : "*",
        };
        bool any = false, slowsHands = false;
        var lines = new List<int[]>();
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(level, rng);
            // Lists made for creatures and items do not say which slot an effect is in, but the class spell does.
            int slot = fx.Slot >= 0 ? fx.Slot : ClassSpells.Get(spell.Id)?.Spell.Effects.Where(e => e.Kind == fx.Kind).Select(e => e.Slot).DefaultIfEmpty(-1).First() ?? -1;
            // An empty effect only fills a slot, and harmful spells that wound or weaken armor work side by side.
            if (slot >= 0 && value != 0 && !(fx.Kind is 0 or 1 && value < 0) && SpellStacking.Competes(fx.Kind)) lines.Add([slot, fx.Kind, fx.Kind is 11 or 98 ? Math.Abs(value - 100) : Math.Abs(value)]);
            if (InstrumentsReach(fx.Kind)) value = value * tenths / 10;
            bool lasts = seconds != 0f, used = true;
            if (!onPlayer && fx.HasLevelLimit && targetLevel > fx.LevelLimit) continue;
            if (fx.Kind is 21 or 64) { effect.IsStun = true; held = Math.Max(held, Math.Clamp(value / 1000f, 0.5f, 12f)); any = true; continue; }
            if (!lasts) continue;
            switch (fx.Kind)
            {
                // Splurt hurts more with every tick.
                case 0 when fx.Formula == Growing: effect.HpPerTick -= GrowthPerTick - value; effect.HpPerTickGrowth -= GrowthPerTick; break;
                case 0 or 100: effect.HpPerTick += value; break;
                case 1: effect.AcModifier += value / 3; break;
                case 2: effect.AttackModifier += value; break;
                case 3: if (value < 0) { effect.SnarePct = Math.Max(effect.SnarePct, Math.Min(MostSnare, -value)); effect.IsSnare = true; } else effect.RunSpeedPct = value; break;
                case >= 4 and <= 10: AddStat(StatOf(fx.Kind), value); break;
                // Percent of normal attack speed.
                case 11: if (value >= 100) effect.HastePct = value - 100; else if (onPlayer) effect.HastePct = value - 100; else { effect.SlowPct = Math.Max(effect.SlowPct, 100 - value); slowsHands = true; } break;
                // Haste that adds to the best of the ordinary kind.
                case 98: effect.ExtraHastePct = value - 100; break;
                case 119: effect.ExtraHastePct = value; break;
                case 15: effect.ManaPerTick += value; break;
                case 12: effect.IsInvisible = true; break;
                case 13 when onPlayer: effect.SeesInvisible = true; break;
                case 14 when onPlayer: effect.BreathesWater = true; break;
                // EverQuest counts fatigue, so less of it is more endurance.
                case 24 when onPlayer: effect.EndurancePerTick -= value; break;
                case 115 when onPlayer: effect.IsNourished = true; break;
                case 65 or 66 when onPlayer: effect.NightSight = (NightSight)Math.Max((int)effect.NightSight, fx.Kind == 66 ? (int)NightSight.Ultravision : (int)NightSight.Infravision); break;
                case CombatEngine.FlyingEye or CombatEngine.BindSight when onPlayer: effect.SharesSight = true; break;
                case CombatEngine.LendVoice when onPlayer: effect.LendsVoice = true; break;
                case CombatEngine.Fearless when onPlayer: effect.IsFearless = true; break;
                case CombatEngine.ShowFamiliar when onPlayer: effect.CallsFamiliar = true; break;
                case 29 when onPlayer: effect.HidesFromAnimals = true; break;
                case 78 when onPlayer: effect.SpellRune += value; break;
                case 110 when onPlayer: effect.ArcheryPct += value; break;
                case 112 when onPlayer: effect.CastingSkill += value; break;
                case 114 when onPlayer: effect.HatePct += value; break;
                case Screech when onPlayer && value > 0: effect.StopsScreech = true; break;
                case 117 when onPlayer: effect.HasMagicHands = true; break;
                case 118 when onPlayer: effect.SingingSkill += value; break;
                case 121 when !onPlayer: effect.RecoilDamage += Math.Abs(value); break;
                case >= FirstFocus and <= LastFocus when onPlayer: effect.FocusSpell = spell.Id; break;
                case 150 when onPlayer: effect.DeathSave = Math.Max(effect.DeathSave, value); break;
                case 18 or 30 or 86 when !onPlayer: effect.IsLull = true; break;
                case 20: effect.IsBlind = true; break;
                case 22: effect.IsCharm = true; break;
                case 23: effect.IsFear = true; break;
                case 28 when onPlayer: effect.HidesFromUndead = true; break;
                case 31: effect.IsMez = true; break;
                // Not worth a place among the effects by themselves, but cures count them down.
                case 35: effect.DiseaseCounters += value; used = false; break;
                case 36: effect.PoisonCounters += value; used = false; break;
                case 116: effect.CurseCounters += value; used = false; break;
                case 40 when onPlayer: effect.IsInvulnerable = true; break;
                case >= 46 and <= 50: AddResist(ResistOf(fx.Kind), value); break;
                case 111: foreach (ResistType type in Enum.GetValues<ResistType>()) if (type != ResistType.None) AddResist(type, value); break;
                case 55: effect.Rune += value; break;
                case 57 when onPlayer: effect.IsLevitating = true; break;
                case 58 when onPlayer: effect.IllusionRace = value; break;
                case CombatEngine.SpiderKin when onPlayer: effect.IsSpider = true; break;
                case CombatEngine.Prismatic when onPlayer: effect.IsPrismatic = true; break;
                case Mounts.Summons when onPlayer: effect.MountSpell = Mounts.Get(spell.Id)?.Spell ?? 0; used = effect.MountSpell != 0; break;
                case 59: effect.DamageShield += Math.Abs(value); break;
                case 69: effect.MaxHpModifier += value; break;
                case 85 when onPlayer: effect.ProcSpell = fx.Base; break;
                case 97 when onPlayer: effect.MaxManaModifier += value; break;
                case 87 when onPlayer: effect.ZoomPercent = value; break;
                case 96: effect.IsSilence = true; break;
                case 99: (effect.IsRoot, effect.RootLevel, effect.RootResist, effect.RootAdjust) = (true, level, spell.Resist, spell.ResistAdjust); break;
                default: used = false; break;
            }
            any |= used;
        }
        if (!any) return null;
        effect.Lines = lines.ToArray();
        effect.OnlySlowsFeet = effect.IsSnare && !slowsHands;
        if (effect.OnlySlowsFeet) effect.SlowPct = effect.SnarePct;
        // A stun has its own length. The rest of the spell, if it has any, lasts as long as the spell.
        effect.DurationSeconds = effect.RemainingSeconds = seconds == 0f ? held : seconds < 0f ? 0f : effect.IsStun ? held : seconds;
        // A mount stays until it is sent away.
        if (effect.MountSpell != 0) effect.DurationSeconds = effect.RemainingSeconds = 0f;
        return effect;

        void AddStat(StatId stat, int value) => effect.StatModifiers[stat] = effect.StatModifiers.GetValueOrDefault(stat) + value;
        void AddResist(ResistType type, int value) => effect.ResistModifiers[CombatEngine.ResistCode(type)] = effect.ResistModifiers.GetValueOrDefault(CombatEngine.ResistCode(type)) + value;
    }
}

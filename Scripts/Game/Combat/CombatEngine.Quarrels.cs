using System;
using System.Linq;
using System.Text.Json.Serialization;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>The creature this one is fighting, renewed with every step of that fight.</summary>
    [JsonIgnore] internal CombatMob? Rival { get; set; }
    /// <summary>Another creature finished it off before a player had done half of the work.</summary>
    [JsonIgnore] internal bool Unearned { get; set; }
}

// Spells and wounds in fights among creatures. Who fights whom is decided in GameplaySession.Quarrels.cs.
public sealed partial class CombatEngine
{
    private const MobSpellUse RivalSpells = MobSpellUse.Nuke | MobSpellUse.Dot | MobSpellUse.Debuff | MobSpellUse.Slow | MobSpellUse.Snare | MobSpellUse.Lifetap;

    /// <summary>What a creature casts while it fights another. It goes on whether or not a player is there or alive.</summary>
    internal void TickRivalry(CombatMob mob, CombatMob? foe, float dt)
    {
        // Without a foe that takes part in combat it is its own rival, so that nothing here falls back on the player.
        mob.Rival = foe ?? mob;
        if (mob.Casting != null) { TickMobCast(mob, dt); return; }
        mob.NextLook -= dt;
        if (mob.NextLook > 0f || mob.IsControlled || mob.IsCharmed || !mob.CastsFromList || mob.Spells.Count == 0) return;
        MobSpellList list = mob.Profile.Spells;
        mob.NextLook = list.WaitMin + _rng.NextSingle() * Math.Max(0f, list.WaitMax - list.WaitMin);

        const MobSpellUse helpful = MobSpellUse.Heal | MobSpellUse.CombatBuff;
        if (foe != null && TryList(mob, RivalSpells, foe, true) || TryList(mob, helpful | MobSpellUse.Buff, mob, true)) return;
        if (Roll(list.SelfChance) && TryList(mob, helpful, mob, false)) return;
        if (Roll(list.AllyChance) && HurtFriendOf(mob) is { } friend && TryList(mob, MobSpellUse.Heal, friend, false)) return;
        if (foe != null && Roll(HarmfulChance(mob))) TryList(mob, RivalSpells, foe, false);
    }

    private CombatMob? HurtFriendOf(CombatMob mob)
        => AllMobs.FirstOrDefault(m => m.IsAlive && m != mob && m.Hp * 2 <= m.MaxHp && IsFriend(mob, m) && m.DistanceTo(mob.X, mob.Y, mob.Z) <= AllyCastMeters);

    private bool WantsOnRival(CombatMob mob, MobSpellEntry entry, CombatMob foe, bool always, int bonus)
    {
        bool fresh = foe.Effects.All(e => e.Id != entry.Spell.EffectId);
        int chance = entry.Use switch
        {
            MobSpellUse.Nuke => (always || mob.Profile.Class != ClassId.Cleric || mob.Hp * 2 > mob.MaxHp) && (entry.Spell.DurationFormula == 0 || fresh) ? 40 : 0,
            MobSpellUse.Lifetap => mob.Hp * 100 <= mob.MaxHp * 95 ? 50 : 0,
            MobSpellUse.Slow => fresh ? 70 : 0,
            MobSpellUse.Debuff => fresh ? 50 : 0,
            MobSpellUse.Dot => fresh ? 40 : 0,
            MobSpellUse.Snare => fresh ? 30 : 0,
            _ => 0,
        };
        return chance > 0 && (always || Roll(chance + bonus));
    }

    /// <summary>A harmful spell of one creature on another.</summary>
    private bool LandOnRival(CombatMob mob, MobSpell spell, CombatMob foe, int resistAdjust)
    {
        if (foe.DebugUnkillable || foe.IsRemote || foe.IsShielded || foe.Profile.Has(MobSpecial.MagicImmune)) return false;
        int strength = SpellStrength(spell.Resist, foe.Resist(spell.Resist), mob.Level, foe.Level, spell.ResistAdjust + resistAdjust, spell.IsDirectDamage, targetIsPlayer: false, spell.IsLifetap);
        if (strength <= 0)
        {
            Near(foe, $"{foe.Name} resists {mob.Name}'s {spell.Name}!");
            return false;
        }
        Reveal(mob);
        if (spell.OnOther != "") Near(foe, foe.Name + spell.OnOther);
        int damage = 0;
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(mob.Level, _rng);
            if (fx.Kind is 0 or 79 && value < 0 && (spell.DurationFormula == 0 || fx.Kind == 79)) damage += Math.Max(1, -value * strength / 100);
        }
        if (SpellEffects.Build(spell, mob.Level, foe.Level, onPlayer: false, _rng) is { } lasting && TrimForImmunity(foe, lasting, tells: false))
        {
            lasting.FromCreature = mob.Name;
            PlaceOn(foe, lasting, own: true);
            SyncHpBonus(foe);
        }
        if (damage > 0)
        {
            TellClose(foe, DamageLine(Of(mob.Name, spell.Name), Math.Min(damage, foe.Hp), foe.Name));
            HurtByCreature(foe, damage, mob.Name, shares: true);
            if (spell.IsLifetap && mob.IsAlive) HealMob(mob, damage, Of(mob.Name, spell.Name));
        }
        return true;
    }

    /// <summary>For the many small events of a fight, which only those right beside it hear about.</summary>
    private void TellClose(CombatMob mob, string text)
    {
        CombatEngine audience = _world ?? this;
        if (audience.Overheard != null) audience.Overheard(mob, text);
        else if (audience.InTextRange(mob)) audience.Message?.Invoke(text);
    }

    internal void GuardStrikeForTest(CombatMob mob, int damage) => HurtByCreature(mob, damage, "a guard", shares: false);

    /// <summary>Takes health without drawing anybody's anger.</summary>
    /// <param name="shares">Whether a player who did half of the work still gets the kill. Guards share with nobody.</param>
    private void HurtByCreature(CombatMob mob, int damage, string by, bool shares)
    {
        mob.HitsWhileCasting++;
        mob.Hp -= Math.Min(mob.Hp, damage);
        if (mob.Hp > 0) { Rouse(mob, mob.Level, jolts: false); return; }
        TellClose(mob, $"{mob.Name} has been slain by {by}!");
        bool earned = shares && mob.PlayerDamage * 2 >= mob.MaxHp;
        mob.Unearned = !earned;
        HandleMobDeath(mob, by, credited: earned && (mob.LocalDamage > 0 || Serves));
    }
}

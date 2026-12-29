using System;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// What worn items add to the player's own spells and blows: focus effects, elemental and bane damage.
// The rules follow the TAKP server, written fresh for this engine. See docs/reference/item-catalog.md.
public sealed partial class CombatEngine
{
    // EverQuest's numbers for what a focus effect improves.
    private const int MoreDamage = 124, MoreHealing = 125, FasterCast = 127, LongerSpell = 128, LongerRange = 129, MoreHate = 130, LessMana = 132;

    /// <summary>The percentage that the best worn focus item adds, and the best focus spell on top of it. Songs have no focus.</summary>
    private int Focus(int kind, AbilityDef ability)
    {
        if (ability.Kind != AbilityKind.Spell || ability.IsAlternate) return 0;
        if (Aid != null) return kind == MoreHealing ? _aidFocus.Healing : kind == LongerSpell ? _aidFocus.Longer : 0;
        int best = 0;
        foreach (EquipSlot slot in Enum.GetValues<EquipSlot>())
        {
            if (_player.GetEquippedItem(slot) is not { FocusSpell: > 0 } item || ItemSpells.Get(item.FocusSpell) is not { } focus) continue;
            int strength = StrengthOf(focus, kind);
            // Only the hate of a spell can also be lowered.
            if ((strength > best || best == 0 && strength < 0) && Allows(focus, ability, _player.Level, kind)) best = strength;
        }
        int lent = 0;
        foreach (ActiveEffect effect in _player.ActiveEffects)
            if (effect.FocusSpell != 0 && (ClassSpells.Get(effect.FocusSpell)?.Spell ?? ItemSpells.Get(effect.FocusSpell)) is { } focus && Allows(focus, ability, _player.Level, kind))
                lent = Math.Max(lent, StrengthOf(focus, kind));
        // Better damage, healing, mana cost and hate vary from cast to cast.
        int Rolled(int most) => most == 0 || kind is not (MoreDamage or MoreHealing or LessMana or MoreHate) ? most : Math.Sign(most) * _rng.Next(1, Math.Abs(most) + 1);
        return WithAbilities(kind, ability, Rolled(best) + Rolled(lent));
    }

    private static int StrengthOf(MobSpell focus, int kind) => focus.Effects.Where(e => e.Kind == kind).Select(e => e.Base).FirstOrDefault();

    /// <summary>How much more a bash angers its target with a shield of the Furious Bash kind, which knows no limits.</summary>
    private int BashHate()
    {
        int most = Enum.GetValues<EquipSlot>().Select(_player.GetEquippedItem).Where(i => i is { FocusSpell: > 0 })
            .Select(i => ItemSpells.Get(i!.FocusSpell)).Where(f => f is { Effects.Count: 1 }).Select(f => StrengthOf(f!, MoreHate)).DefaultIfEmpty().Max();
        return most > 0 ? _rng.Next(1, most + 1) : 0;
    }

    /// <summary>A spell's range or area with the focus effects for range.</summary>
    private float Farther(AbilityDef ability, float meters) => meters * (1f + Focus(LongerRange, ability) / 100f);

    /// <param name="level">The caster's, which decides how long some spells last.</param>
    /// <param name="kind">What the focus is asked for.</param>
    internal static bool Allows(MobSpell focus, AbilityDef ability, int level = ClassicLeveling.LastLevel, int kind = 0)
    {
        const int maxLevel = 134, resist = 135, target = 136, effect = 137, spellType = 138, onlySpell = 139, minTicks = 140, instant = 141, minLevel = 142, minCast = 143;
        foreach (MobSpellEffect limit in focus.Effects)
        {
            int n = limit.Base;
            bool ok = limit.Kind switch
            {
                maxLevel => ability.Level <= n,
                minLevel => ability.Level >= n,
                spellType => (ability.Spell is { } spell ? !spell.IsBeneficial : ability.TargetsEnemy) == (n == 0),
                minTicks => (ability.Spell?.Duration(level) ?? ability.DurationSeconds) is var seconds && (seconds < 0f || seconds >= n * CharacterState.EffectTickSeconds),
                // A stun that comes with a blow does not make it a lasting spell.
                instant => (ability.Spell is { } spell ? spell.DurationFormula == 0 : ability.DurationSeconds <= 0f) == (n == 1),
                minCast => ability.CastTimeSeconds * 1000f >= n,
                _ => true,
            };
            if (!ok) return false;
        }
        return Listed(focus, onlySpell, n => ability.Spell?.Id == n) && Listed(focus, resist, n => (int)ability.Resist == n) && Listed(focus, target, n => ability.Spell?.TargetType == n)
            // Faster casts and lower costs "for damage" also help slows and other afflictions.
            && Listed(focus, effect, n => HasKind(ability, n), always: kind is FasterCast or LessMana ? 0 : -1);
    }

    /// <summary>Negative numbers are left out. Of the positive ones, one has to fit.</summary>
    /// <param name="always">A positive number that counts as fitting.</param>
    private static bool Listed(MobSpell focus, int kind, Func<int, bool> fits, int always = -1)
    {
        int[] numbers = focus.Effects.Where(e => e.Kind == kind).Select(e => e.Base).ToArray();
        return !numbers.Any(n => n < 0 && fits(-n)) && (!numbers.Any(n => n >= 0) || numbers.Any(n => n >= 0 && (n == always || fits(n))));
    }

    // Necromancers and beastlords call their pets with effects of their own. A necromancer's Decaying Bone Idol would do nothing otherwise.
    private static bool HasKind(AbilityDef a, int kind) => (kind == 33 && a.IsPetSummon ? true : a.Spell?.Has(kind)) ?? kind switch
    {
        0 or 79 or 100 => a.DamageMax > 0f || a.HealMax > 0f || a.HpPerTick != 0,
        1 => a.AcModifier != 0,
        3 => a.RunSpeedPct != 0f || a.HasFlag("snare"),
        11 => a.HastePct != 0f || a.SlowPct != 0f && !a.HasFlag("snare"),
        15 => a.ManaPerTick != 0,
        21 => a.HasFlag("stun"),
        22 => a.HasFlag("charm"),
        23 => a.HasFlag("fear"),
        31 => a.HasFlag("mez"),
        33 or 71 => a.IsPetSummon,
        99 => a.HasFlag("root"),
        _ => false,
    };

    /// <summary>Elemental damage, which the target may resist in part, and bane damage, which it cannot.</summary>
    private int ExtraDamage(ItemDef weapon, CombatMob mob)
    {
        int extra = 0;
        if (weapon.Element.Amount > 0 && !mob.Profile.Has(MobSpecial.MagicImmune))
        {
            int resist = mob.Profile.Resists.Count == 0 ? 0 : mob.Resist(weapon.Element.Type), roll = _rng.Next(1, 202) - resist;
            if (resist <= 200 && roll > 0) extra += _player.Scaled(weapon, weapon.Element.Amount) * Math.Min(roll, 100) / 100;
        }
        if (weapon.Bane.Amount > 0 && IsBane(weapon, mob)) extra += _player.Scaled(weapon, weapon.Bane.Amount);
        return extra;
    }

    /// <summary>Whether the weapon is made against creatures of this race or of this kind of body. One of the two is enough.</summary>
    internal static bool IsBane(ItemDef weapon, CombatMob mob) => IsRace(weapon.Bane.Race, mob) || weapon.Bane.Body switch
    {
        0 => false,
        3 => mob.IsUndead,
        24 or 28 => mob.IsSummoned,
        var body => mob.Profile.BodyType == body,
    };

    /// <summary>A few creatures come from a source without race numbers. Those are told by name.</summary>
    private static bool IsRace(int race, CombatMob mob) => race > 0 && (mob.Profile.Race > 0 ? mob.Profile.Race == race : race switch
    {
        39 => Content.NpcDef.HasWord(mob.Name, "gnoll"),
        51 => Content.NpcDef.HasWord(mob.Name, "lizard"),
        60 => Content.NpcDef.HasWord(mob.Name, "skeleton"),
        202 => Content.NpcDef.HasWord(mob.Name, "grimling"),
        206 => Content.NpcDef.HasWord(mob.Name, "owlbear"),
        _ => false,
    });
}

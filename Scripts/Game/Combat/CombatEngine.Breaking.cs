using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Combat;

// How sleep and roots end before their time, and what walls stop. The numbers are those of the TAKP server.
// docs/reference/class-spells.md
public sealed partial class CombatEngine
{
    /// <summary>Percent chance that a spell which hurts tears the roots, before levels count.</summary>
    internal const int RootBreaks = 55, RootBreaksLeast = 10;
    /// <summary>Percent chance that the one held by roots may try to resist them again, on every tick.</summary>
    private const int RootTries = 75;
    private const int LeastEscape = 5, HolderBonus = 4;

    /// <summary>Whether nothing solid stands between a spot, given at the feet, and a creature. Everything is in the open when the world does not say.</summary>
    internal Func<float, float, float, CombatMob, bool>? HasClearPath { get; set; }

    /// <summary>The same for a person who stands at the second spot.</summary>
    internal Func<(float X, float Y, float Z), (float X, float Y, float Z), bool>? IsOpen { get; set; }

    /// <summary>Whether the character's spells can reach the creature.</summary>
    internal bool Sees(CombatMob mob) => HasClearPath?.Invoke(_playerX, _playerY, _playerZ, mob) != false;

    private CombatMob? _lookedAt;
    private double _lookAgain;
    private bool _saw;

    /// <summary>The same for the hotbar, which asks for every spell in every frame.</summary>
    private bool StillSees(CombatMob mob)
    {
        if (mob == _lookedAt && _clock < _lookAgain) return _saw;
        (_lookedAt, _lookAgain) = (mob, _clock + .2);
        return _saw = Sees(mob);
    }

    /// <summary>Calming spells find their target behind a wall as well, unless they work on an area.</summary>
    internal static bool NeedsSight(AbilityDef ability)
        => ability.TargetType == AbilityTarget.SingleEnemy && ability.Kind is AbilityKind.Spell or AbilityKind.Song
           && !(ability.Spell is { } spell ? spell.Has(CalmingEffect) && spell.TargetType != AreaAroundTarget || spell.Has(BindSight) : ability.HasFlag("lull"));

    private const int CalmingEffect = 86, RootEffect = 99;

    /// <summary>Any damage wakes a sleeper. Spells that hurt can also tear the roots of whoever they hit.</summary>
    /// <param name="jolts">The damage comes at once from a spell, and not from the one that holds the creature.</param>
    private void Rouse(CombatMob mob, int level, bool jolts)
    {
        mob.Effects.RemoveAll(e => e.IsMez);
        if (jolts && TornRoot(mob.Effects, level, mob.Level) is { } root) mob.Effects.Remove(root);
    }

    /// <summary>The roots that a spell has just torn, or null.</summary>
    private ActiveEffect? TornRoot(IEnumerable<ActiveEffect> on, int level, int targetLevel)
        => on.FirstOrDefault(e => e is { IsRoot: true, IsDebuff: true }) is { } root && Roll(RootBreakChance(root.RootHold, level, targetLevel)) ? root : null;

    internal static int RootBreakChance(int hold, int level, int targetLevel) => Math.Max(RootBreaksLeast, RootBreaks - RootBreaks * hold / 100 - (level - targetLevel));

    /// <summary>Whether the one held gets free on this tick. The spell's own resistance decides, with a little on its caster's side.</summary>
    private bool Escapes(ActiveEffect root, int resist, int targetLevel, bool isPlayer)
        => root is { IsRoot: true, IsDebuff: true, RootLevel: > 0 } && Roll(RootTries)
           && _rng.Next(0, 201) <= Math.Max(LeastEscape, ResistChance(resist, root.RootLevel + HolderBonus, targetLevel, root.RootAdjust, false, isPlayer, false));

    internal void TickEffectsForTest(CombatMob mob, float dt) => TickMobEffects(mob, dt);

    private float _rootTick;

    /// <summary>A rooted player tries to get free every six seconds.</summary>
    private void TickOwnRoots(float dt)
    {
        if (!_player.IsRooted) { _rootTick = EffectTickSeconds; return; }
        if ((_rootTick -= dt) > 0f) return;
        _rootTick += EffectTickSeconds;
        foreach (ActiveEffect root in _player.ActiveEffects.Where(e => e.IsRoot && Escapes(e, PlayerResist(e.RootResist), _player.Level, true)).ToList()) _player.RemoveEffect(root.Id);
    }

    /// <summary>A creature's spell hurts the rooted player.</summary>
    private void TearOwnRoots(int level) { if (TornRoot(_player.ActiveEffects, level, _player.Level) is { } root) _player.RemoveEffect(root.Id); }

    private void TearPetRoots(PetState pet, int level)
    {
        // The server decides for a creature that a charm holds.
        if (pet.Creature?.IsRemote != true && TornRoot(pet.Shown, level, pet.Level) is { } root) (pet.Creature?.Effects ?? pet.Effects).Remove(root);
    }

    /// <summary>A rooted creature hits whoever stands closest, however much it hates somebody else.</summary>
    private static void TurnToClosest(CombatMob mob)
    {
        if (!mob.Aggroed || mob.IsCharmed || !mob.IsRooted) return;
        CombatEngine? closest = null;
        bool closestPet = false;
        float nearest = float.MaxValue, current = float.MaxValue;
        foreach (var (foe, pet) in mob.Threat.Keys.Select(f => (f, false)).Concat(mob.PetThreat.Keys.Select(f => (f, true))))
        {
            if (!foe.Fights(pet)) continue;
            float away = foe.DistanceToFoe(mob, pet);
            if (foe.Holds(mob) && mob.AggroPet == pet) current = away;
            if (away < nearest) (closest, closestPet, nearest) = (foe, pet, away);
        }
        // Two who stand side by side do not make it turn to and fro.
        if (closest != null && nearest < current - .5f) closest.Take(mob, closestPet);
    }
}

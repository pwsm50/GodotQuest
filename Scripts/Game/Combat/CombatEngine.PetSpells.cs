using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Combat;

// Spells for pets that only make sense now that pets have bodies, the decoy, and the familiars of wizards.
// docs/reference/pets.md
public sealed partial class CombatEngine
{
    /// <summary>EverQuest's name for the pet of Dyzil's Deafening Decoy.</summary>
    internal const string Decoy = "SumDecoy";
    private const string OnePet = "You cannot have more than one pet at a time.", NotCharmed = "This spell does not work on a charmed creature.";
    private const float DecoySeconds = 30f, NoiseSeconds = 3f, NoiseMeters = 12f, NoiseHate = 100f, FamiliarFeet = 2f;

    /// <summary>The owner calls the pet to their side. The world moves it.</summary>
    internal event Action<PetState>? PetCalled;
    /// <summary>A spell makes the pet this many percent of its size. The world does it.</summary>
    internal event Action<PetState, int>? PetResized;

    /// <summary>The small creature beside somebody who has a familiar. It neither fights nor can be hurt.</summary>
    internal PetState? Familiar { get; private set; }

    /// <summary>What speaks against a spell that brings a pet, or that is for one, or null.</summary>
    private string? WhyNoPet(AbilityDef ability, MobSpell spell, CombatMob? target)
    {
        PetState? pet = _pet is { IsAlive: true } ? _pet : null;
        if (ability.IsPetSummon && pet != null) return OnePet;
        // A bard may renew the charm on the same creature.
        if (spell.Has(22) && pet != null && (target == null || pet.Creature != target)) return OnePet;
        if (!spell.Has(CallCompanion)) return null;
        return pet == null ? "You do not have a pet." : pet.Creature != null ? NotCharmed : null;
    }

    private void CallPet()
    {
        if (_pet is not { IsAlive: true, Creature: null } pet) return;
        CallOff(pet);
        if (pet.Order != PetOrder.Follow) pet.Order = PetOrder.Follow;
        PetCalled?.Invoke(pet);
    }

    /// <summary>The noise of a decoy hurts and angers everything around it that is in the fight.</summary>
    /// <returns>False when its time is over.</returns>
    private bool TickDecoy(PetState pet, float dt)
    {
        if (pet.Left <= 0f) return true;
        if ((pet.Left -= dt) <= 0f)
        {
            Message?.Invoke($"{pet.Name} falls silent and is gone.");
            LosePet();
            return false;
        }
        if ((pet.NoiseIn -= dt) > 0f) return true;
        pet.NoiseIn += NoiseSeconds;
        foreach (CombatMob mob in AllMobs.Where(m => m.IsAlive && m.Aggroed && m.IsAttackable && !m.IsCharmed && !m.IsMezzed && PetReach(pet, m) <= NoiseMeters).ToList())
        {
            DamageMob(mob, pet.Level, pet.Name, "Pet", by: pet);
            if (mob.IsAlive) AngerAtPet(mob, NoiseHate);
            if (_pet != pet) return false;
        }
        return true;
    }

    private void KeepFamiliar()
    {
        if (_player.IsAlive && _player.ActiveEffects.Any(e => e.CallsFamiliar))
            Familiar ??= new PetState { Name = $"{_player.Name}'s familiar", ModelCode = "imp", Level = _player.Level, Height = FamiliarFeet };
        else Familiar = null;
    }
}

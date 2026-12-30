using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    /// <summary>How much the mob hates everyone's pets.</summary>
    [JsonIgnore] internal Dictionary<CombatEngine, float> PetThreat { get; } = new();
}

/// <summary>What an owner can tell a pet. An animation only knows those that Animation Empathy taught it.</summary>
internal enum PetCommand { Attack, BackOff, Follow, Guard, Sit, Taunt, Hold, Feign, Health, Target, Leader, GetLost }

// Pets: how they fight, whom they fight, what creatures think of them and what they obey. The game of the owner runs
// the pet, on a server too. The world moves its body, see GameplaySession.Pets.cs. docs/reference/pets.md
public sealed partial class CombatEngine
{
    /// <summary>A pet defends its owner, and itself, against whatever is this near to one of them.</summary>
    private const float DefendMeters = 60f;
    private const float PetTauntSeconds = 6f, PetStunSeconds = 2f, UncharmedSeconds = 1f;
    private const int StrongPetLevel = 39, WeakPetHealing = 6, StrongPetHealing = 30;
    /// <summary>How often a charmed creature gets the chance to shake off the spell, in percent for each six seconds.</summary>
    private const int CharmTestPercent = 25;

    /// <summary>A pet begins to swing. The world shows it.</summary>
    internal event Action<PetState, CombatMob>? PetSwung;
    internal event Action<PetState>? PetHurt;
    /// <summary>What becomes of an attack on the pet, like <see cref="CombatText"/>: damage, a miss, a resisted spell.</summary>
    internal event Action<PetState, string, int>? PetText;
    /// <summary>A pet was killed, and leaves its body for a moment.</summary>
    internal event Action<PetState>? PetKilled;
    /// <summary>A creature pulls the pet to it. The world moves the pet.</summary>
    internal event Action<CombatMob, PetState>? PetSummoned;

    /// <summary>The pet that goes into the save. A charmed creature stays behind.</summary>
    internal PetState? KeptPet => _pet is { Creature: null, Left: <= 0f } ? _pet : null;

    /// <summary>On a server: the pet as its owner's game describes it.</summary>
    internal void ShowPet(PetState? pet)
    {
        if (ReferenceEquals(_pet, pet)) return;
        if (pet == null || _pet?.Creature != pet.Creature) LosePet();
        _pet = pet;
    }

    private bool PetFights => _pet is { IsAlive: true } && !_retired;
    private bool Fights(bool pet) => pet ? PetFights : CanFight;
    /// <summary>Whether the creature has somebody in front of it: the pet, or an owner who does not feign death.</summary>
    private bool Faces(CombatMob mob) => !_feigned || PetGuards(mob) != null;

    /// <summary>Whether the creature reaches whom it fights, the pet or the player.</summary>
    private bool Reaches(CombatMob mob) => PetGuards(mob) is { Stands: true } pet ? pet.Reaches(mob) : InMeleeRange(mob);
    private float DistanceToFoe(CombatMob mob) => DistanceToFoe(mob, PetGuards(mob) != null);
    private float DistanceToFoe(CombatMob mob, bool pet) => pet && _pet is { Stands: true } own ? own.DistanceTo(mob) : DistanceToPlayer(mob);
    private IEnumerable<ActiveEffect> OnFoe(CombatMob mob) => PetGuards(mob)?.Shown ?? _player.ActiveEffects;

    // ------------------------------------------------------------------------------------------------ hate

    private void AngerAtPet(CombatMob mob, float threat) => AddHate(mob, threat, pet: true);

    /// <summary>The pet leaves the fight with this creature, which turns to somebody else.</summary>
    internal void LosePetHate(CombatMob mob)
    {
        bool known = mob.PetThreat.Remove(this);
        if (mob.IsRemote) { if (known) Far?.Forget(mob, pet: true); return; }
        if (mob.Aggroed && Holds(mob) && mob.AggroPet) Turn(mob);
    }

    /// <summary>The creature goes for whoever it hates most of those who can fight. Without anybody the fight is over.</summary>
    private static void Turn(CombatMob mob)
    {
        var next = mob.Threat.Where(t => t.Key.Fights(false)).Select(t => (Who: t.Key, Pet: false, Hate: t.Key.HateFor(mob, false)))
            .Concat(mob.PetThreat.Where(t => t.Key.Fights(true)).Select(t => (Who: t.Key, Pet: true, Hate: t.Value)))
            .OrderByDescending(t => t.Hate).FirstOrDefault();
        if (next.Who != null) next.Who.Take(mob, next.Pet);
        else mob.Aggroed = mob.AggroPet = false;
    }

    // ------------------------------------------------------------------------------------------------ coming and going

    /// <summary>The pet is gone, whatever became of it. What fought it turns to the owner.</summary>
    private void LosePet()
    {
        if (_pet is not { } pet) return;
        _pet = null;
        pet.Target = null;
        pet.Vanish();
        foreach (CombatMob mob in AllMobs)
        {
            if (!mob.PetThreat.ContainsKey(this)) { if (Holds(mob)) mob.AggroPet = false; continue; }
            if (CanFight) mob.Threat[this] = Math.Max(LeastThreat, mob.Threat.GetValueOrDefault(this));
            LosePetHate(mob);
        }
        if (pet.Creature is { } freed && freed.IsCharmed) Uncharm(freed);
    }

    private void KillPet(PetState pet)
    {
        pet.Hp = 0;
        Message?.Invoke($"{pet.Name} dies!");
        LosePet();
        PetKilled?.Invoke(pet);
    }

    // ------------------------------------------------------------------------------------------------ charm

    /// <summary>A creature whose will is broken serves the caster until the spell ends.</summary>
    private void BeginCharm(CombatMob mob)
    {
        if (_pet?.Creature == mob) return;
        LosePet();
        mob.Aggroed = mob.AggroPet = mob.Fleeing = mob.Cornered = false;
        mob.Casting = null;
        mob.StrikeTimer = 0f;
        _pet = new PetState
        {
            Name = mob.Name, Level = mob.Level, DamageMin = mob.DamageMin, DamageMax = mob.DamageMax, AttackDelaySeconds = mob.AttackDelaySeconds,
            Creature = mob, IsUndead = mob.IsUndead, BodyRadius = mob.BodyRadius,
        };
        _pet.Stand(mob.X, mob.Y, mob.Z);
        Message?.Invoke($"{mob.Name} does your bidding now.");
    }

    internal bool HasCharmed(CombatMob mob) => mob.IsCharmed && _pet?.Creature == mob;

    /// <summary>Ends the charm on a creature. Whoever held it has to answer for that.</summary>
    internal void Uncharm(CombatMob mob)
    {
        mob.Effects.RemoveAll(e => e.IsCharm);
        if (mob.IsRemote) Far?.Uncharm(mob);
    }

    /// <summary>Watches a charmed creature. False when it is its own master again.</summary>
    private bool TickCharm(PetState pet, CombatMob mob, float dt)
    {
        if (mob.IsAlive && mob.IsCharmed)
        {
            pet.Uncharmed = 0f;
            (float x, float y, float z) = (mob.X, mob.Y, mob.Z);
            pet.Stand(x, y, z);
            if ((pet.TickIn -= dt) > 0f) return true;
            pet.TickIn += EffectTickSeconds;
            if (mob.Effects.FirstOrDefault(e => e.IsCharm) is not { } charm || charm.Id.StartsWith("song:", StringComparison.Ordinal) || !Roll(CharmTestPercent)) return true;
            int resist = mob.Profile.Resists.Count == 0 ? BaseResist : mob.Resist(ResistType.Magic);
            if (SpellStrength(ResistType.Magic, resist, _player.Level, mob.Level, 0, false, targetIsPlayer: false) > 0 || Roll(_player.Alternate.Most(AaEffect.CharmHolds))) return true;
        }
        // The server may take a moment to confirm a new charm.
        else if (mob.IsAlive && mob.IsRemote && (pet.Uncharmed += dt) < UncharmedSeconds) return true;
        else if (!mob.IsAlive)
        {
            LosePet();
            return false;
        }
        BreakCharm(mob);
        return false;
    }

    private void BreakCharm(CombatMob mob)
    {
        Message?.Invoke("Your charm spell has worn off.");
        LosePet();
        if (CanFight) Anger(mob, _player.Level);
    }

    /// <summary>Nobody keeps a pet while magic makes them invisible, of whatever kind. Hiding in the shadows is no magic.</summary>
    private bool ShunsPet(PetState pet)
    {
        if (!_player.IsInvisible && !_player.HidesFromUndead && !_player.HidesFromAnimals) return false;
        if (pet.Creature is { } creature) BreakCharm(creature);
        else
        {
            Message?.Invoke($"{pet.Name} cannot follow an invisible master and is gone.");
            LosePet();
        }
        return true;
    }

    /// <summary>On the server: a creature whose charm has run out serves nobody. The game of its master tells whom it hates.</summary>
    internal void WatchCharm()
    {
        if (_pet?.Creature is { } creature && (!creature.IsAlive || !creature.IsCharmed)) LosePet();
    }

    // ------------------------------------------------------------------------------------------------ orders

    private bool PetHears(PetCommand order)
    {
        if (_pet is not { IsAlive: true } pet) { Message?.Invoke("You do not have a pet."); return false; }
        if (!pet.IsAnimation || order == PetCommand.GetLost) return true;
        int needed = order switch { PetCommand.Follow or PetCommand.Guard => 1, PetCommand.Attack => 2, _ => 3 };
        if (_player.Alternate.Rank(Aa.AnimationEmpathy) >= needed) return true;
        Message?.Invoke("Your animation does not understand that. Animation Empathy would teach it.");
        return false;
    }

    private void PetSays(string text) { if (_pet is { } pet) Message?.Invoke($"{pet.Name} says, '{text}'"); }

    /// <summary>Tells the pet something, as with /pet.</summary>
    /// <param name="on">For taunting and holding: on, off, or null to change it.</param>
    internal void OrderPet(PetCommand order, CombatMob? mob = null, bool? on = null)
    {
        if (!PetHears(order)) return;
        PetState pet = _pet!;
        switch (order)
        {
            case PetCommand.Attack: SendPet(pet, mob ?? Target); break;
            case PetCommand.BackOff:
                CallOff(pet);
                PetSays("Sorry, Master..calming down.");
                break;
            case PetCommand.Follow:
                pet.Order = PetOrder.Follow;
                PetSays("Following you, Master.");
                break;
            case PetCommand.Guard:
                pet.Order = PetOrder.Guard;
                PetSays("Guarding with my life..oh splendid one.");
                break;
            case PetCommand.Sit:
                pet.Order = pet.Order == PetOrder.Sit ? PetOrder.Follow : PetOrder.Sit;
                PetSays("Changing position, Master.");
                break;
            case PetCommand.Taunt:
                pet.Taunts = on ?? !pet.Taunts;
                PetSays(pet.Taunts ? "Taunting attackers as normal, Master." : "No longer taunting attackers, Master.");
                break;
            case PetCommand.Hold:
                if (_player.Alternate.Most(AaEffect.PetHold) <= 0) { Message?.Invoke("Your pet only learns that from the ability Pet Discipline."); break; }
                pet.Holds = on ?? !pet.Holds;
                PetSays(pet.Holds ? "Waiting for your order to attack, Master." : "I will defend you again, Master.");
                break;
            case PetCommand.Feign: FeignPet(pet); break;
            case PetCommand.Health:
                PetSays($"I have {pet.Hp * 100 / Math.Max(1, pet.MaxHp)} percent of my hit points left.");
                foreach (string name in pet.Shown.Select(e => e.Name).Distinct()) PetSays($"I am under the influence of {name}.");
                break;
            case PetCommand.Target: PetSays(pet.Target is { } foe ? $"I am fighting {foe.Name}, Master." : "I am fighting nobody, Master."); break;
            case PetCommand.Leader: PetSays($"My leader is {_player.Name}."); break;
            case PetCommand.GetLost:
                PetSays("As you wish, oh great one.");
                DismissPet();
                // A creature that was forced to serve is not grateful.
                if (pet.Creature is { IsAlive: true } freed && CanFight) Anger(freed, _player.Level);
                break;
        }
    }

    private void SendPet(PetState pet, CombatMob? mob)
    {
        if (mob is not { IsAlive: true }) { Message?.Invoke("You have no target."); return; }
        if (!mob.IsAttackable || mob.IsCharmed || mob == pet.Creature) { PetSays("I beg forgiveness, Master. That is not a legal target."); return; }
        AddMob(mob);
        pet.Target = mob;
        pet.Holds = pet.Calmed = false;
        PetSays($"Attacking {mob.Name} Master.");
    }

    private static void CallOff(PetState pet)
    {
        pet.Target = null;
        pet.Casting = null;
        pet.Calmed = true;
    }

    private void FeignPet(PetState pet)
    {
        int chance = _player.Alternate.Rank(Aa.FeignedMinion) switch { 0 => 0, 1 => 25, 2 => 50, _ => 75 };
        if (chance == 0) { Message?.Invoke("Your pet only learns that from the ability Feigned Minion."); return; }
        CallOff(pet);
        if (!Roll(chance)) { Message?.Invoke($"{pet.Name} has fallen to the ground."); return; }
        foreach (CombatMob mob in AllMobs) if (mob.PetThreat.ContainsKey(this)) LosePetHate(mob);
        Message?.Invoke($"{pet.Name} feigns death.");
    }

    // ------------------------------------------------------------------------------------------------ what it does by itself

    private void TickPet(float dt)
    {
        if (_pet is not { IsAlive: true } pet || ShunsPet(pet)) return;
        if (pet.Creature is { } creature) { if (!TickCharm(pet, creature, dt)) return; }
        else if (!TickPetEffects(pet, dt) || !TickDecoy(pet, dt)) return;
        if (pet.Target is { } old && (!old.IsAlive || old.IsCharmed || !AllMobs.Contains(old))) EndPetFight(pet);
        if (pet.Target == null && !pet.Holds && !pet.Calmed) pet.Target = Attacker(pet) ?? Provoker(pet);
        TickPetBlows(pet, pet.Target, dt);
    }

    private static void EndPetFight(PetState pet)
    {
        pet.Target = null;
        // Once it has got up to fight, it comes back.
        if (pet.Order == PetOrder.Sit) pet.Order = PetOrder.Follow;
    }

    /// <summary>The nearest creature that has it in for the owner or the pet.</summary>
    private CombatMob? Attacker(PetState pet) => AllMobs
        .Where(m => m.IsAlive && m.Aggroed && Holds(m) && !m.IsCharmed && !m.IsMezzed && m.IsAttackable && Math.Min(DistanceToPlayer(m), PetReach(pet, m)) <= DefendMeters)
        .MinBy(m => PetReach(pet, m));

    private float PetReach(PetState pet, CombatMob mob) => pet.Stands ? pet.DistanceTo(mob) : DistanceToPlayer(mob);

    /// <summary>Whether the pet stands where it can strike. One without a body fights from its owner's side.</summary>
    private bool PetStrikes(PetState pet, CombatMob mob) => pet.Stands ? pet.Reaches(mob) : DistanceToPlayer(mob) <= PetRangeMeters;

    /// <returns>False when a spell on it has killed the pet.</returns>
    private bool TickPetEffects(PetState pet, float dt)
    {
        foreach (ActiveEffect effect in pet.Effects) if (effect.DurationSeconds > 0f) effect.RemainingSeconds -= dt;
        pet.Effects.RemoveAll(e => e.DurationSeconds > 0f && e.RemainingSeconds <= 0f || e.Rune < 0);
        foreach (ActiveEffect song in pet.Effects) if (song.Bites(dt)) { pet.Hp = Math.Min(pet.MaxHp, pet.Hp + song.HpPerTick); song.HpPerTick += song.HpPerTickGrowth; }
        if (pet.Hp <= 0) { KillPet(pet); return false; }
        if ((pet.TickIn -= dt) > 0f) return true;
        pet.TickIn += EffectTickSeconds;
        int change = pet.Level < StrongPetLevel ? WeakPetHealing : StrongPetHealing;
        if (pet.Order == PetOrder.Sit && pet.Target == null && pet.Level < StrongPetLevel) change += change / 2;
        pet.Effects.RemoveAll(e => Escapes(e, pet.Profile.Resists.GetValueOrDefault(e.RootResist, BaseResist), pet.Level, false));
        foreach (ActiveEffect effect in pet.Effects.Where(e => e.BiteIn == null)) { change += effect.HpPerTick; effect.HpPerTick += effect.HpPerTickGrowth; }
        pet.Hp = Math.Min(pet.MaxHp, pet.Hp + change);
        if (pet.Hp > 0) return true;
        KillPet(pet);
        return false;
    }

    private void TickPetBlows(PetState pet, CombatMob? target, float dt)
    {
        pet.TauntIn -= dt;
        pet.ClassAttackIn -= dt * pet.SwingSpeed;
        if (pet.AttackTimer > 0f) pet.AttackTimer -= dt * pet.SwingSpeed;
        if (pet.IsHelpless) { pet.StrikeIn = 0f; pet.Casting = null; return; }
        if (TickPetSpells(pet, target, dt)) return;
        if (target is not { IsAlive: true }) { pet.StrikeIn = 0f; return; }
        bool near = PetStrikes(pet, target);
        if (pet.StrikeIn > 0f && (pet.StrikeIn -= dt) <= 0f && near) PetRound(pet, target);
        if (!near || !target.IsAlive || !pet.IsAlive || !StillServes(pet)) return;
        if (pet.Taunts && pet.TauntIn <= 0f && target.Aggroed && target.Raid == null)
        {
            pet.TauntIn = PetTauntSeconds;
            if (PetGuards(target) != pet || !Holds(target)) PetTaunts(pet, target);
        }
        if (pet.ClassAttackIn <= 0f) PetClassAttack(pet, target);
        if (pet.AttackTimer > 0f || pet.StrikeIn > 0f || !target.IsAlive || !StillServes(pet)) return;
        pet.AttackTimer = Math.Max(.5f, pet.AttackDelaySeconds);
        pet.StrikeIn = ImpactSeconds;
        PetSwung?.Invoke(pet, target);
    }

    /// <summary>A blow that comes back can cost the pet its life, or its owner theirs.</summary>
    private bool StillServes(PetState pet) => pet == _pet || _servants.Any(s => s.Pet == pet);

    private void PetTaunts(PetState pet, CombatMob mob)
    {
        if (mob.Profile.Has(MobSpecial.TauntImmune) || !Roll(Math.Clamp(60 + (pet.Level - mob.Level) * 5, 10, 95))) return;
        if (mob.IsRemote) { Far?.Taunt(mob, pet: true); return; }
        AngerAtPet(mob, 1f);
        mob.PetThreat[this] = MostHate(mob) + 1f;
        if (!Holds(mob) || !mob.AggroPet) Take(mob, pet: true);
    }

    /// <summary>The same rules as for any other creature: skill decides on second and third blows.</summary>
    private void PetRound(PetState pet, CombatMob mob)
    {
        PetBlow(pet, mob);
        int skill = pet.Skill(8), twice = skill + (pet.Level > 35 ? pet.Level : 0);
        if (skill > 0 && _rng.Next(500) < twice) PetBlow(pet, mob);
        bool twoHands = pet.InHand(off: true) != null || pet.Profile.Has(MobSpecial.DualWield) || pet.Profile.Class == ClassId.Monk;
        if (twoHands && skill > 0 && _rng.Next(375) < twice) PetBlow(pet, mob, off: true);
        if (pet.Profile.Has(MobSpecial.Flurry) && Roll(pet.Profile.Setting(MobSpecial.Flurry, 0, 20))) { PetBlow(pet, mob); PetBlow(pet, mob); }
    }

    private bool PetHits(PetState pet, CombatMob mob, bool off)
    {
        // What a spell has called up hits as magic does, so only full immunity stops it, or a creature that takes a bane weapon.
        bool immune = mob.Profile.Has(MobSpecial.MeleeImmune) || mob.IsShielded || mob.Profile.Has(MobSpecial.BaneOnly) && !IsBaneOf(pet.InHand(off), mob);
        if (!immune && _rng.NextSingle() < Math.Clamp(.82f + (pet.Level - mob.Level) * .02f, .35f, .95f)) return true;
        Show(mob, immune ? "Immune" : "Miss", 0, pet.Name);
        // Being struck at is enough to start a fight.
        HatePetFor(pet, mob, LeastThreat);
        return false;
    }

    private void HatePetFor(PetState pet, CombatMob mob, float threat)
    {
        if (pet == _pet) AngerAtPet(mob, threat);
        else Anger(mob, threat);
    }

    private void PetBlow(PetState pet, CombatMob mob, bool off = false)
    {
        if (!mob.IsAlive || !pet.IsAlive || !StillServes(pet) || !PetHits(pet, mob, off)) return;
        StrikeByPet(pet, mob, CreatureBlow(pet.Level, pet.DamageMin, pet.HighestBlow(off), mob, pet.Strength, pet.FocusAttack));
        if (mob.IsAlive && pet.InHand(off) is { Proc: { } proc } weapon && pet.Level >= proc.Level && _rng.NextSingle() < ProcChance(75, weapon.WeaponDelay)) PetProc(pet, proc.SpellId, mob);
        if (mob.IsAlive && pet.Shown.FirstOrDefault(e => e.ProcSpell > 0) is { } gift && Roll(PetProcPercent)) PetProc(pet, gift.ProcSpell, mob);
        if (mob.IsAlive && pet.Profile.Spells is { Proc: { } own } list && Roll(list.ProcChance)) PetSpellLands(pet, own, mob);
        int shield = mob.Effects.Sum(e => e.DamageShield);
        if (shield > 0 && pet == _pet && !mob.IsDuelist) HurtPet(pet, mob, shield, with: ShieldName(mob.Effects));
    }

    private void StrikeByPet(PetState pet, CombatMob mob, int damage, string spell = "") => DamageMob(mob, damage, Of(pet.Name, spell), "Pet", by: pet == _pet ? pet : null, jolts: spell != "");

    private void PetClassAttack(PetState pet, CombatMob mob)
    {
        if (ClassAttackOf(pet.Profile.Class, pet.Level) is not { } attack) return;
        pet.ClassAttackIn = attack.Wait;
        if (!PetHits(pet, mob, off: false)) return;
        var (min, max) = ClassAttackDamage(attack, pet.Level, pet.Skill(1), pet.DamageMin);
        if (attack.Name == "backstabs" && !IsBehind(mob, pet)) (min, max) = (pet.DamageMin, pet.DamageMax);
        StrikeByPet(pet, mob, CreatureBlow(pet.Level, min, max, mob, pet.Strength, pet.FocusAttack));
        if (attack.Name != "bashes" || !mob.IsAlive || mob.IsDuelist || !Roll(Math.Clamp(45 + (pet.Level - mob.Level) * 5, 2, 90))) return;
        var stun = new ActiveEffect { Id = "pet:bash", Name = "Stunned", Source = pet.Name, IsDebuff = true, IsStun = true, DurationSeconds = PetStunSeconds, RemainingSeconds = PetStunSeconds, IconGlyph = "!", Caster = this };
        if (mob.ShrugsOffStuns || !PlaceOn(mob, stun)) return;
        if (mob.Casting != null) InterruptMobCast(mob);
    }

    private static bool IsBehind(CombatMob mob, PetState pet)
        => pet.Stands && (pet.X - mob.X) * MathF.Sin(mob.Yaw) + (pet.Z - mob.Z) * MathF.Cos(mob.Yaw) < 0f;

    // ------------------------------------------------------------------------------------------------ its spells

    /// <returns>True while it is busy with a spell and does not swing.</returns>
    private bool TickPetSpells(PetState pet, CombatMob? target, float dt)
    {
        if (pet.Casting is { } casting)
        {
            if ((pet.CastLeft -= dt) > 0f) return true;
            pet.Casting = null;
            if (casting.IsBeneficial) PetSpellLands(pet, casting, null);
            else if (target is { IsAlive: true } && PetReach(pet, target) <= casting.ReachMeters + target.BodyRadius) PetSpellLands(pet, casting, target);
            return false;
        }
        MobSpellList list = pet.Profile.Spells;
        if (list.Entries.Count == 0 || (pet.SpellIn -= dt) > 0f) return false;
        pet.SpellIn = list.WaitMin + _rng.NextSingle() * Math.Max(1f, list.WaitMax - list.WaitMin);
        if (pet.Shown.Any(e => e.IsSilence)) return false;
        foreach (MobSpellEntry entry in list.Entries)
        {
            MobSpell spell = entry.Spell;
            if (pet.Level < entry.MinLevel || pet.Level > entry.MaxLevel || pet.SpellReady.GetValueOrDefault(spell.Id) > _clock || spell.PetType != "") continue;
            bool wanted = (entry.Use & MobSpellUse.Harmful) != 0
                ? target is { IsAlive: true } && (entry.Use & (MobSpellUse.Charm | MobSpellUse.Mez)) == 0 && PetReach(pet, target) <= spell.ReachMeters + target.BodyRadius
                    && (spell.DurationFormula == 0 || target.Effects.All(e => e.Id != spell.EffectId)) && Roll(entry.Priority <= 0 ? 100 : 40)
                : spell.IsBeneficial && entry.Use switch
                {
                    MobSpellUse.Heal => pet.Hp * 2 < pet.MaxHp,
                    MobSpellUse.Buff or MobSpellUse.CombatBuff => pet.Shown.All(e => e.Id != spell.EffectId) && (target != null || entry.Use == MobSpellUse.Buff),
                    _ => false,
                };
            if (!wanted) continue;
            pet.SpellReady[spell.Id] = _clock + spell.CastSeconds + Math.Max(entry.Recast, Math.Max(spell.RecastSeconds, 6f));
            pet.Casting = spell;
            pet.CastLeft = spell.CastSeconds;
            return true;
        }
        return false;
    }

    private void PetProc(PetState pet, int spellId, CombatMob mob)
    {
        if (ProcOf(spellId) is { } spell) PetSpellLands(pet, spell, mob);
    }

    private static MobSpell? ProcOf(int spellId) => ItemSpells.Get(spellId) ?? ClassSpells.Get(spellId)?.Spell ?? AlternateAbilities.Spell(spellId) ?? MobClassDatabase.Spell(spellId);

    private void PetSpellLands(PetState pet, MobSpell spell, CombatMob? mob)
    {
        if (spell.IsBeneficial || spell.IsSelfOnly || mob == null)
        {
            foreach (MobSpellEffect fx in spell.Effects)
                if (fx.Kind is 0 or 79 && spell.DurationFormula == 0 && fx.Value(pet.Level, _rng) is var healing and > 0) pet.Hp = Math.Min(pet.MaxHp, pet.Hp + healing);
            if (SpellEffects.Build(spell, pet.Level, pet.Level, onPlayer: false, _rng) is { } good) PlaceOnPet(pet, good);
            return;
        }
        VisualEffect?.Invoke(spell.Look, mob, false);
        int strength = mob.Profile.Has(MobSpecial.MagicImmune) ? 0 : mob.Profile.Resists.Count == 0 ? 100
            : SpellStrength(spell.Resist, mob.Resist(spell.Resist), pet.Level, mob.Level, spell.ResistAdjust, spell.IsDirectDamage, targetIsPlayer: mob.IsDuelist, spell.IsLifetap);
        if (strength <= 0) { HatePetFor(pet, mob, LeastThreat); CombatText?.Invoke(mob, "Resist", 0); return; }
        if (spell.OnOther != "") Near(mob, mob.Name + spell.OnOther);
        int damage = spell.Effects.Where(fx => fx.Kind is 0 or 79 && (spell.DurationFormula == 0 || fx.Kind == 79)).Sum(fx => Math.Max(0, -fx.Value(pet.Level, _rng))) * strength / 100;
        if (SpellEffects.Build(spell, pet.Level, mob.Level, onPlayer: mob.IsDuelist, _rng) is { } bad && TrimForImmunity(mob, bad))
        {
            // Nobody serves a servant.
            bad.IsCharm = false;
            bad.IsDebuff = true;
            bad.Caster = this;
            if (PlaceOn(mob, bad) && mob.IsControlled && mob.Casting != null) InterruptMobCast(mob);
        }
        HatePetFor(pet, mob, 5f + pet.Level * .5f);
        if (damage <= 0) return;
        StrikeByPet(pet, mob, damage, spell.Name);
        if (spell.IsLifetap && pet.IsAlive) pet.Hp = Math.Min(pet.MaxHp, pet.Hp + damage);
    }

    private bool PlaceOnPet(PetState pet, ActiveEffect effect)
        => !(effect.IsFear && pet.Shown.Any(e => e.IsFearless)) && (pet.Creature is { } creature ? PlaceOn(creature, effect) : SpellStacking.Place(pet.Effects, effect));

    // ------------------------------------------------------------------------------------------------ being hurt

    /// <summary>A creature's spell reaches the pet it fights.</summary>
    private bool LandMobSpellOnPet(CombatMob mob, MobSpell spell, PetState pet, int resistAdjust)
    {
        if (spell.SafeMeters > 0f && (pet.Stands ? mob.DistanceTo(pet.X, pet.Y, pet.Z) : DistanceToPlayer(mob)) <= spell.SafeMeters) return false;
        int resist = pet.Creature?.Resist(spell.Resist) ?? pet.Profile.Resists.GetValueOrDefault(spell.Resist, BaseResist);
        int strength = SpellStrength(spell.Resist, resist, mob.Level, pet.Level, spell.ResistAdjust + resistAdjust, spell.IsDirectDamage, targetIsPlayer: false, spell.IsLifetap);
        if (strength <= 0) { PetText?.Invoke(pet, "Resist", 0); return false; }
        if (spell.OnOther != "") Message?.Invoke(pet.Name + spell.OnOther);
        int damage = 0;
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(mob.Level, _rng);
            if (fx.Kind is 0 or 79 && value < 0 && (spell.DurationFormula == 0 || fx.Kind == 79)) damage += Math.Max(1, (int)(-value * mob.SpellPower * strength / 100));
        }
        if (spell.HealthPercentAtOnce > 0) damage = Math.Max(1, pet.MaxHp * spell.HealthPercentAtOnce / (spell.IsAroundCaster && PetGuards(mob) == pet ? 200 : 100));
        if (SpellEffects.Build(spell, mob.Level, pet.Level, onPlayer: false, _rng) is { } lasting)
        {
            lasting.IsCharm = false;
            Weaken(lasting, mob);
            PlaceOnPet(pet, lasting);
        }
        if (damage <= 0) return true;
        HurtPet(pet, mob, damage, with: spell.Name);
        if (pet.IsAlive && !spell.Has(RootEffect)) TearPetRoots(pet, mob.Level);
        if (spell.IsLifetap && mob.IsAlive) HealMob(mob, damage, Of(mob.Name, spell.Name));
        return true;
    }

    private void HurtPet(PetState pet, CombatMob mob, int damage, bool melee = false, string? with = null)
    {
        if (!pet.IsAlive) return;
        if (melee)
        {
            damage = SoakWithRune(pet.Shown, damage);
            int shield = pet.Shown.Sum(e => e.DamageShield);
            if (shield > 0) DamageMob(mob, shield, Of(pet.Name, ShieldName(pet.Shown)), by: pet);
            if (!pet.IsAlive || pet != _pet) return;
        }
        if (damage <= 0) { ShowOnPet(pet, "Absorbed", 0, Of(mob.Name, with)); return; }
        ShowOnPet(pet, "Damage", -Math.Min(pet.Hp, damage), Of(mob.Name, with));
        if (pet.Creature is { } creature)
        {
            creature.Effects.RemoveAll(e => e.IsMez);
            if (creature.IsRemote) Far?.Wound(creature, damage);
            int left = creature.Hp - damage;
            if (left > 0 || creature.IsRemote) { creature.Hp = Math.Max(1, left); PetHurt?.Invoke(pet); return; }
            Message?.Invoke($"{pet.Name} dies!");
            LosePet();
            (_world ?? this).HandleMobDeath(creature, mob.Name, credited: false);
            return;
        }
        pet.Effects.RemoveAll(e => e.IsMez);
        pet.Hp -= damage;
        PetHurt?.Invoke(pet);
        if (pet.Hp <= 0) KillPet(pet);
    }

    /// <summary>On the server: a charmed creature is hurt in a fight that its master's game runs.</summary>
    internal void Wounded(CombatMob mob, int damage)
    {
        if (!HasCharmed(mob) || damage <= 0) return;
        mob.Hp -= Math.Min(damage, mob.Hp);
        if (mob.IsAlive) return;
        LosePet();
        (_world ?? this).HandleMobDeath(mob, "", credited: false);
    }

    /// <summary>Another player's spell reaches this one's pet.</summary>
    internal void LandOnPetFrom(CombatEngine caster, AbilityDef ability, float power, int healing, int longer)
    {
        if (ability.Spell == null) return;
        caster._aidFocus = (healing, longer, 0);
        LandOnPet(new ClassCast(caster, ability, power, false));
    }

    // ------------------------------------------------------------------------------------------------ what it carries

    internal const int MostPetItems = 8;

    /// <summary>Why the pet cannot take this, or null.</summary>
    internal string? WhyNotGive(ItemDef item)
    {
        if (_pet is not { IsAlive: true } pet) return "You do not have a pet.";
        if (item.IsNoDrop) return $"You cannot give {item.Name} away.";
        if (item.BagSlots > 0) return $"{pet.Name} has no use for a bag.";
        // Its corpse would give the item back with all charges.
        if (pet.Creature != null && item.Click is { Charges: > 0 }) return $"{pet.Name} has no use for {item.Name}.";
        return pet.Items.Count >= MostPetItems ? $"{pet.Name} cannot carry more." : null;
    }

    internal bool GivePet(ItemDef item)
    {
        if (WhyNotGive(item) is { } why) { Message?.Invoke(why); return false; }
        PetState pet = _pet!;
        pet.Items.Add(item.Id);
        Message?.Invoke($"You give {item.Name} to {pet.Name}.");
        return true;
    }
}

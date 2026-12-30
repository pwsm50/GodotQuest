using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// What alternate advancement does in a fight: how the lasting abilities change spells, songs and blows, and those that
// are used. Numbers and rules follow the TAKP server, written fresh for this engine. docs/reference/alternate-advancement.md
public sealed partial class CombatEngine
{
    // What EverQuest calls the actions that no spell describes.
    private const int AreaTaunt = 1, MassGroupBuff = 2, PurgePoison = 3, Warcry = 4, RampageAll = 5, ActOfValor = 10, Escape = 12, ProjectIllusion = 15, FadingMemories = 16;
    private const int ManaBurn = 154, Lifeburn = 183, FleshToBone = 186, CharmHold = 22, IllusionEffect = 58, BalanceHealth = 153, SuspendPetEffect = 151, BoneChips = 13073;
    private const int MostManaBurn = 9492;
    private const float ManaBurnSeconds = 60f, HiddenSeconds = 600f, AreaTauntUnits = 25f;
    /// <summary>How often a spell on the pet, such as Hobble of Spirits, passes to what it strikes. A guess.</summary>
    private const int PetProcPercent = 10;

    /// <summary>What the shadow knights' own spells put on their weapon, from Vampiric Embrace to Shroud of Chaos. Soul Abrasion strengthens them.</summary>
    private static readonly int[] SoulBlows = [822, 1471, 1966, 2717, 2718, 3228];
    private const int DragonForce = 2767;

    /// <summary>Dragon Punch, or Tail Rake: the blow carries a spell that hurts a little and pushes, unless the target resists it.</summary>
    private void ForceBack(CombatMob mob)
    {
        if (Learned(AaEffect.Knockback) == 0 || AlternateAbilities.Spell(DragonForce) is not { } force) return;
        int before = mob.Hp;
        LandItemSpell(force, mob);
        if (mob.Hp >= before || !mob.IsAlive || mob.IsDuelist) return;
        if (mob.IsRemote) Far?.Push(mob);
        else MobPushed?.Invoke(mob, this);
    }

    /// <summary>A creature is knocked back from this character.</summary>
    internal event Action<CombatMob, CombatEngine>? MobPushed;

    private bool _massBuff, _lendIllusion;
    /// <summary>The share of hate that the spell landing now draws.</summary>
    private float _spellHate = 1f;

    /// <summary>Everybody in the zone, for Mass Group Buff.</summary>
    internal Func<IEnumerable<CombatEngine>>? Everyone { get; set; }

    // ------------------------------------------------------------------------------------------------ better spells

    /// <summary>The level that a spell or song is cast with. Jam Fest lets a bard sing above their own, up to the highest there is.</summary>
    private int CasterLevel(AbilityDef? ability) => CasterLevel(_player, ability);
    internal static int CasterLevel(CharacterState who, AbilityDef? ability)
        => ability is { IsSong: true } && who.Alternate.Value(AaEffect.SongLevel) is var more and > 0
            ? Math.Max(who.Level, Math.Min(CharacterState.MaxLevel, who.Level + more)) : who.Level;

    private float SongReach => (1f + _player.Alternate.Value(AaEffect.SongRange) / 100f);

    private float SongPower(AbilityDef song) => SkillDatabase.SongPower(song, _player, ActiveDiscipline?.SongPower ?? 0f);

    private bool NeverFizzles(AbilityDef ability) => ability.IsAlternate || ability.IsSpell && ability.Level <= _player.Alternate.Most(AaEffect.NoFizzle);

    /// <summary>Adds what abilities give to the percentage from worn focus items.</summary>
    private int WithAbilities(int kind, AbilityDef ability, int worn)
    {
        AlternateAdvancement alternate = _player.Alternate;
        if (alternate.Ranks.Count == 0) return worn;
        int more = kind switch
        {
            LessMana => alternate.Rank(Aa.CastingMastery) switch { 1 => 2, 2 => 5, 3 => 10, _ => 0 },
            LongerSpell when !ability.IsDebuff => alternate.Rank(Aa.Reinforcement) switch { 1 => 5, 2 => 15, 3 => 30, _ => 0 } + 20 * alternate.Rank(Aa.ReinforcementMastery),
            _ => BestOf(kind, ability),
        };
        int total = worn + more;
        if (kind != MoreHealing || !Roll(alternate.Value(AaEffect.HealTwice) - alternate.ValueOf(Aa.TheftOfLife, AaEffect.HealTwice))) return total;
        Message?.Invoke("You perform an exceptional heal!");
        return 100 + total * 2;
    }

    /// <summary>The best of the abilities that work like a focus item. Each has one or more limits after its strength.</summary>
    private int BestOf(int kind, AbilityDef ability)
    {
        int best = 0;
        foreach (AaDef a in _player.Alternate.Held())
        {
            var effects = _player.Alternate.EffectsOf(a);
            for (int i = 0; i < effects.Length; i++)
            {
                if (effects[i].Effect != kind || effects[i].Value <= best) continue;
                var limits = effects.Skip(i + 1).TakeWhile(e => e.Effect != kind).Select(e => new MobSpellEffect(e.Effect, e.Value, 0, 0, -1)).ToArray();
                if (Allows(new MobSpell { Effects = limits }, ability, _player.Level, kind)) best = effects[i].Value;
            }
        }
        return best;
    }

    /// <summary>Spell Casting Fury and its kin: a damage spell that hits harder, now and then.</summary>
    /// <param name="focused">What a focus item adds. It isn't part of what a critical blast multiplies.</param>
    private int Fury(int damage, MobSpell? spell, AbilityDef? ability, int focused = 0)
    {
        AlternateAdvancement alternate = _player.Alternate;
        if (damage > 0 && spell is { Id: LeechTouch or ImprovedHarmTouch }) return StrongerTouch(damage, spell) + focused;
        if (damage <= 0 || alternate.Ranks.Count == 0 || ability is { IsAlternate: true } or { IsSong: true }) return damage + focused;
        int fromItems = alternate.ValueOf(Aa.Ingenuity, AaEffect.SpellTwice);
        int chance = ability == null && spell != null ? fromItems : alternate.Value(AaEffect.SpellTwice) - fromItems;
        if (spell is { IsLifetap: true }) chance += alternate.ValueOf(Aa.TheftOfLife, AaEffect.HealTwice);
        if (!Roll(chance)) return damage + focused;
        const int spellFury = 92;
        int stronger = alternate.Rank(spellFury) switch { 1 => 33, 2 => 66, _ => 100 };
        damage += damage * stronger / 100 + focused;
        Message?.Invoke($"You deliver a critical blast! ({damage})");
        return damage;
    }

    private int AcrobaticsPercent => _player.Alternate.Rank(Aa.Acrobatics) switch { 1 => 5, 2 => 10, 3 => 20, _ => 0 };

    /// <summary>How many times as long breath or food lasts.</summary>
    private float LongerBy(AaEffect effect) => Math.Max(100, _player.Alternate.Most(effect)) / 100f;

    // ------------------------------------------------------------------------------------------------ abilities that are used

    private void StartCooldown(AbilityDef ability)
    {
        float wait = ability.IsAlternate && AlternateAbilities.Of(ability) is { } a ? AlternateAbilities.WaitOf(a, _player) : ReuseOf(ability);
        if (wait > 0f) BeginCooldown(TimerOf(ability), wait);
    }

    private static bool IsGroupBuff(AbilityDef ability)
        => ability is { TargetType: AbilityTarget.Group, IsSpell: true, IsAlternate: false } && (ability.Spell is { DurationFormula: not 0 } || ability.DurationSeconds > 0f);

    /// <summary>Project Illusion gives the caster's next illusion to somebody else.</summary>
    private CombatEngine? LendsIllusion(AbilityDef ability)
        => _lendIllusion && ability.Spell is { IsSelfOnly: true } spell && spell.Has(IllusionEffect) && AllyTarget is { _player.IsAlive: true } ally && ally != this && DistanceTo(ally) <= SpellRangeMeters ? ally : null;

    /// <summary>The next spell of its kind has used up Mass Group Buff or Project Illusion.</summary>
    private void SpendPreparation(AbilityDef ability)
    {
        if (_massBuff && IsGroupBuff(ability)) _massBuff = false;
        if (LendsIllusion(ability) != null) _lendIllusion = false;
    }

    private string? WhyNoAlternate(AbilityDef ability)
    {
        if (!ability.IsAlternate || AlternateAbilities.Of(ability) is not { Use: { } use } a) return null;
        if (use.Act == ActOfValor && (AllyTarget == null || AllyTarget == this)) return "Target the friend you want to save.";
        if (use.Act == MassGroupBuff && _massBuff || use.Act == ProjectIllusion && _lendIllusion) return $"{a.Name} is waiting for your next spell already.";
        if (a.Id == FleshToBone && FleshIn(_player.Inventory) == null) return "You carry nothing that has bones in it.";
        if (ability.Spell is not { } spell) return null;
        if (spell.Has(SuspendPetEffect))
        {
            if (_pet is { IsAlive: true } && SuspendedPet != null) return "You have a suspended pet already.";
            if (_pet is not { IsAlive: true } && SuspendedPet == null) return "You do not have a pet.";
            if (_pet is { Creature: not null }) return "Only a pet of your own can be suspended.";
            if (_pet is { IsAlive: true, Target: not null }) return "Your pet is fighting.";
        }
        if (AlternateAbilities.Swarm(spell.Id) is { } swarm)
        {
            if (_servants.Count > 0) return "Your last servants are still here.";
            if (swarm.Type == "animateDead" && !_mobs.Any(m => !m.IsAlive && DistanceToPlayer(m) <= spell.RangeMeters)) return "There is no corpse nearby.";
        }
        return null;
    }

    /// <summary>Does what no spell of this game could. False when the ability's spell does it all.</summary>
    private bool UseAlternate(AbilityDef ability, CombatMob? target)
    {
        if (AlternateAbilities.Of(ability) is not { Use: { } use } a) return false;
        int rank = Math.Max(1, _player.Alternate.Rank(a.Id));
        switch (use.Act)
        {
            case AreaTaunt:
                AreaStruck?.Invoke(ability, AreaTauntUnits * MobClassDatabase.MetersPerUnit, false);
                foreach (CombatMob mob in Around(AreaTauntUnits * MobClassDatabase.MetersPerUnit)) Taunt(mob, always: true);
                return true;
            case MassGroupBuff:
                _massBuff = true;
                Message?.Invoke("Your next group spell will reach everybody around you.");
                return true;
            case PurgePoison:
                (_castAlly is { Aid: null } friend ? friend : this).Cure(e => e.IsDebuff && e.PoisonCounters > 0);
                Message?.Invoke("The poison leaves the blood.");
                return true;
            case Warcry:
                var brave = new ActiveEffect { Id = ability.Id, Name = a.Name, Source = "Alternate advancement", IsFearless = true, DurationSeconds = rank * 10f };
                foreach (CombatEngine ally in Friends(ability)) { ally.Cure(e => e.IsFear); StrengthenFriend(ally, ability, brave); }
                Message?.Invoke("You let loose a warcry. Nothing frightens your group now.");
                return true;
            case RampageAll:
                Message?.Invoke("You go on a rampage!");
                foreach (CombatMob mob in Around(0f))
                {
                    PlayerMeleeSwing(mob);
                    if (OffHandStrikes && mob.IsAlive && _player.IsAlive) PlayerMeleeSwing(mob, EquipSlot.OffHand);
                    if (!_player.IsAlive) break;
                }
                return true;
            case ActOfValor:
                if (_castAlly == null || _castAlly == this) return true;
                HealFriend(_castAlly, ability, _player.Hp);
                Message?.Invoke("You give your life for another.");
                _player.Die();
                OnCharacterDied();
                return true;
            case Escape or FadingMemories:
                LoseAll();
                StopAutoAttack();
                _player.AddEffect(new ActiveEffect { Id = ability.Id, Name = a.Name, Source = "Alternate advancement", IsInvisible = true, DurationSeconds = HiddenSeconds });
                Message?.Invoke("Everything forgets you.");
                return true;
            case ProjectIllusion:
                _lendIllusion = true;
                Message?.Invoke("Your next illusion goes to the friend you have targeted.");
                return true;
        }
        if (a.Id == FleshToBone) { TurnToBone(); return true; }
        if (ability.Spell is not { } spell) return false;
        if (a.Id is ManaBurn or Lifeburn) { Burn(a, ability, spell, target); return true; }
        if (spell.Has(SuspendPetEffect)) { SuspendPet(keepsSpells: spell.Effects[0].Base > 0); return true; }
        if (spell.Has(BalanceHealth)) { ShareWounds(ability, spell); return true; }
        if (AlternateAbilities.Swarm(spell.Id) is { } swarm) { CallServants(AlternateAbilities.Prefix + a.Id, spell, swarm.Type, swarm.Pet, target); return true; }
        return false;
    }

    /// <summary>Living creatures around the player. Without a distance, those in reach of a weapon.</summary>
    private List<CombatMob> Around(float meters)
        => _mobs.Where(m => m.IsAlive && m.IsAttackable && !m.IsCharmed && (meters <= 0f ? InMeleeRange(m) : DistanceToPlayer(m) <= meters + m.BodyRadius)).ToList();

    private void Burn(AaDef a, AbilityDef ability, MobSpell spell, CombatMob? mob)
    {
        if (mob is not { IsAlive: true }) return;
        VisualEffect?.Invoke(ability, mob, false);
        if (TooFarForSpells(mob, ability.Name)) return;
        if (mob.Profile.Has(MobSpecial.MagicImmune) || mob.IsShielded) { Anger(mob); Message?.Invoke($"{mob.Name} is immune to magic."); return; }
        if (a.Id == ManaBurn)
        {
            // One burn at a time, whoever it comes from.
            var mark = new ActiveEffect { Id = ability.Id, Name = a.Name, IsDebuff = true, DurationSeconds = ManaBurnSeconds, RemainingSeconds = ManaBurnSeconds, Caster = this };
            if (mob.Effects.Any(e => e.Id == mark.Id) || !PlaceOn(mob, mark)) { Message?.Invoke(NoHold); return; }
            int mana = _player.Mana, damage = Math.Min(MostManaBurn, _rng.Next(mana * 3 / 2, mana * 2 + 1));
            _player.SpendMana(mana);
            DamageMob(mob, damage, a.Name, jolts: true);
            return;
        }
        int health = _player.Hp;
        _player.SetHp(_player.MaxHp / 5 + 1);
        if (SpellEffects.Build(spell, _player.Level, mob.Level, onPlayer: false, _rng) is { } burning)
        {
            burning.Id = ability.Id;
            burning.Caster = this;
            PlaceOn(mob, burning);
        }
        DamageMob(mob, health, a.Name, jolts: true);
        if (AlternateAbilities.Spell(spell.RecourseId) is { } fuel) LandOnPlayer(fuel);
    }

    /// <summary>The wounds of the whole group, and a little more, are shared out equally.</summary>
    private void ShareWounds(AbilityDef ability, MobSpell spell)
    {
        var group = (Group?.Invoke() ?? []).Append(this).Distinct().Where(e => e._player.IsAlive && DistanceTo(e) <= spell.RangeMeters).ToList();
        VisualEffect?.Invoke(ability, null, false);
        int wounds = group.Sum(e => e._player.MaxHp - e._player.Hp);
        int share = (wounds + wounds * spell.Effects[0].Base / 100) / group.Count;
        foreach (CombatEngine friend in group)
        {
            int change = Math.Max(1, friend._player.MaxHp - share) - friend._player.Hp;
            if (friend.Aid is { } far) far.Heal(this, ability, change);
            else friend._player.SetHp(friend._player.Hp + change);
        }
        Message?.Invoke("The wounds of your group are shared.");
    }

    /// <summary>Another player's healing arrives. When it shares wounds it can also take health, but never the last of it.</summary>
    internal void HealedBy(CombatEngine healer, AbilityDef ability, int amount)
    {
        if (amount >= 0) healer.HealFriend(this, ability, amount);
        else if (ability.Spell?.Has(BalanceHealth) == true) _player.SetHp(_player.Hp + amount);
    }

    private static InventoryItem? FleshIn(Inventory pack) => pack.Root.Contents().FirstOrDefault(i => DroppedItems.NumberOf(i.Id) is { } number && AlternateAbilities.IsFlesh(number));

    private void TurnToBone()
    {
        if (FleshIn(_player.Inventory) is not { } flesh || !_player.Inventory.Take(flesh.Id)) return;
        SummonItem(BoneChips);
    }

    // ------------------------------------------------------------------------------------------------ pets for a while

    /// <summary>A pet that waits out of the world.</summary>
    internal PetState? SuspendedPet { get; set; }

    private void SuspendPet(bool keepsSpells)
    {
        if (_pet is { IsAlive: true } pet)
        {
            if (!keepsSpells) pet.Effects.Clear();
            pet.Target = null;
            LosePet();
            SuspendedPet = pet;
            Message?.Invoke($"{pet.Name} is suspended.");
            return;
        }
        (_pet, SuspendedPet) = (SuspendedPet, null);
        if (_pet != null) Message?.Invoke($"{_pet.Name} is back.");
    }

    /// <summary>A creature that fights for the player for a short time, next to the pet. It cannot be hurt.</summary>
    private sealed class Servant
    {
        public required PetState Pet;
        public required CombatMob? Target;
        public float Left;
    }

    private readonly List<Servant> _servants = new();
    internal IEnumerable<PetState> Servants => _servants.Select(s => s.Pet);

    private void CallServants(string templateId, MobSpell spell, string type, ItemPet made, CombatMob? target)
    {
        var (name, model) = type switch
        {
            "ServantRo" => ("Servant of Ro", "drk"), "animateDead" => ("Risen corpse", "spe"), "mageSwarm" => ("Elemental", "elemental_fire"), "SumZomm" => ("Rage of Zomm", "elemental_fire"),
            "SumSword" => ("Flying sword", "animation"), _ => ("Spirit wolf", "wolf"),
        };
        MobSpellEffect swarm = spell.Effects[0];
        for (int i = 0; i < swarm.Base; i++)
            _servants.Add(new Servant
            {
                Target = target, Left = swarm.Max,
                Pet = new PetState
                {
                    TemplateId = templateId, Name = name, ModelCode = model, Level = made.Level, Hp = made.Hp, MaxHp = made.Hp, DamageMin = made.DamageMin, DamageMax = made.DamageMax,
                    AttackDelaySeconds = made.Delay / 10f, AttackTimer = .3f * i,
                },
            });
        if (target != null) Anger(target);
        Message?.Invoke(swarm.Base == 1 ? $"A {name.ToLowerInvariant()} fights for you for {swarm.Max} seconds." : $"{swarm.Base} creatures fight for you for {swarm.Max} seconds: {name.ToLowerInvariant()}.");
    }

    private void TickServants(float dt)
    {
        if (_servants.Count == 0) return;
        foreach (Servant servant in _servants)
        {
            servant.Left -= dt;
            if (servant.Target is not { IsAlive: true })
                servant.Target = _mobs.FirstOrDefault(m => m.IsAlive && m.Aggroed && TakesPart(m) && !m.IsControlled && !m.IsCharmed && DistanceToPlayer(m) <= PetRangeMeters);
            if (servant.Target is not { } target || DistanceToPlayer(target) > PetRangeMeters || (servant.Pet.AttackTimer -= dt) > 0f) continue;
            servant.Pet.AttackTimer = Math.Max(.8f, servant.Pet.AttackDelaySeconds);
            if (_rng.NextDouble() > .82) { Show(target, "Miss", 0, servant.Pet.Name); continue; }
            DamageMob(target, CreatureBlow(servant.Pet.Level, servant.Pet.DamageMin, servant.Pet.DamageMax, target), servant.Pet.Name, "Pet");
        }
        if (_servants.RemoveAll(s => s.Left <= 0f) > 0 && _servants.Count == 0) Message?.Invoke("Your servants fade away.");
    }
}

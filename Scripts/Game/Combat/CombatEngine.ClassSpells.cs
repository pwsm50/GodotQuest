using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// How the class spells of EverQuest's own list land. What a spell does to a friend or a mob is shared with items, in
// CombatEngine.ItemEffects.cs. docs/reference/class-spells.md
public sealed partial class CombatEngine
{
    internal const int AreaAroundTarget = 8;
    internal const int PetTarget = 14;
    private const int AreaTargets = 4;
    /// <summary>Healing by a share of all health.</summary>
    internal const int HealShare = 147;
    internal const float WaveSeconds = 2.5f;

    /// <summary>A class spell on its way to whoever it reaches.</summary>
    /// <param name="Power">What the instrument makes of a song.</param>
    private sealed record ClassCast(CombatEngine Caster, AbilityDef Ability, float Power, bool Pulse)
    {
        public string EffectId => Ability.IsSong ? "song:" + Ability.Id : Ability.Id;
        /// <summary>EverQuest counts the power in tenths and drops the rest.</summary>
        public int Scaled(int value) => value * (int)MathF.Round(Power * 10f) / 10;
    }

    /// <summary>The waves of a rain that are still to fall.</summary>
    private sealed class Rain
    {
        public required Action<float, float, float> Fall;
        public float X, Y, Z, Wait = WaveSeconds;
        public int Waves;
    }

    private readonly List<Rain> _rains = new();

    /// <summary>A spell that strips magic works on the caster when nothing is targeted.</summary>
    private static bool NeedsEnemy(AbilityDef ability, CombatMob? target)
        => ability.TargetType == AbilityTarget.SingleEnemy && !(ability.Spell is { IsBeneficial: true } spell && spell.Has(27) && target is not { IsAlive: true });

    /// <summary>
    /// Whether a lasting spell is too strong for a friend of this level. It concerns spells learned after level 50, and only when
    /// they are cast on the friend alone: songs and spells for a whole group take hold of everyone.
    /// </summary>
    internal static bool Overpowers(AbilityDef ability, int level)
        => ability is { Kind: AbilityKind.Spell, TargetType: AbilityTarget.SingleAlly, Spell: { IsBeneficial: true, DurationFormula: not 0 } spell }
           && ClassSpells.Get(spell.Id)?.Level is > FreeForAll and var needed && level < needed && level < needed / 2 + 15;

    private const int FreeForAll = 50;

    /// <summary>What keeps a class spell from being cast at all, or null.</summary>
    private string? WhyNoSpell(AbilityDef ability, CombatMob? target)
    {
        if (WhyNoAlternate(ability) is { } why) return why;
        if (ability.Spell is not { } spell) return null;
        if (WhyNoMount(spell) is { } unhorsed) return unhorsed;
        if (WhyNoSummon(spell) is { } owned) return owned;
        if (WhyNoPet(ability, spell, target) is { } alone) return alone;
        if (ability.TargetType == AbilityTarget.Pet)
        {
            if (_pet is not { IsAlive: true } pet) return "You do not have a pet.";
            return spell.TargetType == UndeadTarget && !pet.IsUndead ? $"{spell.Name} only works on the undead." : null;
        }
        if (NeedsEnemy(ability, target)) return target == null ? null : WrongKind(spell, target);
        if (NeedsSomebodyElse(ability) && (AllyTarget == null || AllyTarget == this || AllyPet)) return $"{spell.Name} needs somebody else as its target.";
        // Nobody is allowed to die of their own spell.
        return HealthCost(spell) is var cost and > 0 && _player.Hp <= cost && (spell.IsSelfOnly || AllyTarget != null && AllyTarget != this || AllyPet) ? "You do not have enough health." : null;
    }

    /// <summary>What the spell takes from its caster at once.</summary>
    private int HealthCost(MobSpell spell)
    {
        if (!spell.IsBeneficial || spell.DurationFormula != 0 || !spell.IsSelfOnly && !spell.IsLifetap) return 0;
        int sum = spell.Effects.Where(e => e.Kind == 0).Sum(e => e.Value(_player.Level, _rng));
        return spell.IsLifetap ? Math.Max(0, sum) : Math.Max(0, -sum);
    }

    /// <summary>Whether the spell can do its work on this creature: the right kind, and not too powerful for it.</summary>
    internal static bool Suits(AbilityDef ability, CombatMob mob) => ability.Spell is not { } spell
        || WrongKind(spell, mob) == null && (ability.DamageMax > 0f || !spell.Effects.Any(e => e.HasLevelLimit && mob.Level > e.LevelLimit));

    private void CastClassSpell(AbilityDef ability, CombatMob? target, float power, bool pulse)
    {
        MobSpell spell = ability.Spell!;
        var by = new ClassCast(this, ability, power, pulse);
        bool hostile = ability.TargetsEnemy && (ability.TargetType == AbilityTarget.PBAE || NeedsEnemy(ability, target));
        if (!pulse && ability.IsInstant) VisualEffect?.Invoke(ability, null, true);
        if (spell.Has(Swarm))
        {
            VisualEffect?.Invoke(ability, null, false);
            if (ClassSpells.Pet(ClassSpells.PetPrefix + spell.PetType) is { } made) CallServants(ClassSpells.PetPrefix + spell.PetType, spell, spell.PetType, made, target);
            return;
        }
        if (ability.IsPetSummon)
        {
            VisualEffect?.Invoke(ability, null, false);
            if (!pulse) SummonPet(ability);
            return;
        }
        if (ability.TargetType == AbilityTarget.Pet)
        {
            VisualEffect?.Invoke(ability, null, false);
            LandOnPet(by);
            return;
        }
        if (!hostile)
        {
            VisualEffect?.Invoke(ability, null, false);
            if (_castOnPet && !pulse && ability.TargetType == AbilityTarget.SingleAlly && _castAlly is { } master)
            {
                AidPet(master, by);
                return;
            }
            foreach (CombatEngine friend in Friends(ability))
            {
                if (friend.Aid is { } far)
                {
                    far.Land(this, ability, power, pulse, Focus(MoreHealing, ability), Focus(LongerSpell, ability), again: _player.Alternate.Value(AaEffect.DeathPact));
                    if (ClassSpells.Direct(spell, _player.Level).Healing is var healing and > 0) HealedFar(friend, by.Scaled(healing));
                    if (!pulse) Message?.Invoke($"{spell.Name} lands on {friend._player.Name}.");
                }
                else friend.LandOnPlayer(spell, by);
                if (friend == this) continue;
                if (spell.IsLifetap) PayFor(by);
                // Healing says so itself, except where another game does it.
                if (!pulse && (ability.HealMax <= 0f || friend.Aid != null)) AllyReached?.Invoke(ability, friend);
            }
            return;
        }
        if (ability.TargetType == AbilityTarget.PBAE)
        {
            VisualEffect?.Invoke(ability, null, false);
            AreaStruck?.Invoke(ability, Farther(ability, spell.AreaMeters), pulse);
            Strike(by, _playerX, _playerY, _playerZ, int.MaxValue);
            return;
        }
        if (target is not { IsAlive: true }) return;
        if (spell.TargetType != AreaAroundTarget)
        {
            LandOnMob(spell, target, by);
            return;
        }
        LetRain(spell, (target.X, target.Y, target.Z), (x, y, z) => Strike(by, x, y, z, AreaTargets, target));
        Strike(by, target.X, target.Y, target.Z, AreaTargets, target);
    }

    /// <summary>The first wave falls with the cast. This is for those that follow, on the same spot.</summary>
    private void LetRain(MobSpell spell, (float X, float Y, float Z) at, Action<float, float, float> fall)
    {
        if (spell is { Waves: > 1, IsBeneficial: false }) _rains.Add(new Rain { Fall = fall, X = at.X, Y = at.Y, Z = at.Z, Waves = spell.Waves - 1 });
    }

    /// <summary>
    /// A song that strikes an area passes over a guard who is not fighting the singer's side, so that nobody turns a city
    /// against them by accident. A guard who fights an orc or a stranger counts as one of those.
    /// </summary>
    private bool Overlooks(AbilityDef ability, CombatMob mob) => ability.IsSong && mob.IsGuard && !FightsOurSide(mob);

    /// <param name="aimed">Whom the caster chose as the target, if anybody.</param>
    private void Strike(ClassCast by, float x, float y, float z, int most, CombatMob? aimed = null)
    {
        MobSpell spell = by.Ability.Spell!;
        float reach = Farther(by.Ability, spell.AreaMeters);
        foreach (CombatMob mob in _mobs.Where(m => m.IsAlive && m.IsAttackable && !m.IsCharmed && m.DistanceTo(x, y, z) <= reach + m.BodyRadius && HasClearPath?.Invoke(x, y, z, m) != false && (m == aimed || !Overlooks(by.Ability, m)))
                     .OrderBy(m => m.DistanceTo(x, y, z)).Take(most).ToList())
        {
            if (!_player.IsAlive) return;
            LandOnMob(spell, mob, by);
        }
    }

    private void TickRains(float dt)
    {
        for (int i = _rains.Count - 1; i >= 0; i--)
        {
            Rain rain = _rains[i];
            if ((rain.Wait -= dt) > 0f) continue;
            rain.Wait += WaveSeconds;
            if (--rain.Waves <= 0) _rains.RemoveAt(i);
            rain.Fall(rain.X, rain.Y, rain.Z);
        }
    }

    /// <summary>The lasting part of a class spell, with the instrument and worn focus items in it.</summary>
    private ActiveEffect? LastingPart(ClassCast by, int targetLevel, bool onPlayer)
    {
        MobSpell spell = by.Ability.Spell!;
        if (SpellEffects.Build(spell, CasterLevel(by.Ability), targetLevel, onPlayer, _rng) is not { } effect) return null;
        if (by.Ability.IsSong && effect.RunSpeedPct > 0f) effect.RunSpeedPct += _player.Alternate.Value(AaEffect.SongRunSpeed);
        effect.Id = by.EffectId;
        effect.Source = by.Ability.IsSong ? "Bard song" : "Spell";
        if (effect.DeathSave > 0) effect.SecondSave = Aid != null ? _aidFocus.Again : _player.Alternate.Value(AaEffect.DeathPact);
        if (effect.IsRoot) effect.RootHold = _player.Alternate.Value(AaEffect.RootHolds);
        if (by.Ability.IsSong && !effect.IsStun) effect.DurationSeconds = effect.RemainingSeconds = effect.HpPerTick < 0 ? Math.Max(SongDurationSeconds, effect.DurationSeconds) : SongDurationSeconds;
        else if (effect.DurationSeconds > 0f && !effect.IsStun)
            effect.DurationSeconds = effect.RemainingSeconds = effect.DurationSeconds * (1f + Focus(LongerSpell, by.Ability) / 100f);
        if (by.Power != 1f)
        {
            // Haste, slows, mana and speed depend on the singer and not on the instrument, except for running.
            effect.HpPerTick = by.Scaled(effect.HpPerTick);
            effect.AcModifier = by.Scaled(effect.AcModifier);
            effect.AttackModifier = by.Scaled(effect.AttackModifier);
            effect.DamageShield = by.Scaled(effect.DamageShield);
            foreach (StatId stat in effect.StatModifiers.Keys.ToList()) effect.StatModifiers[stat] = by.Scaled(effect.StatModifiers[stat]);
            foreach (string code in effect.ResistModifiers.Keys.ToList()) effect.ResistModifiers[code] = by.Scaled(effect.ResistModifiers[code]);
        }
        if (effect.HpPerTick < 0) effect.HpPerTick += effect.HpPerTick * Focus(MoreDamage, by.Ability) / 100;
        return effect;
    }

    /// <summary>A spell that moves strength or health from one to another does the opposite to its caster.</summary>
    private void TakeOpposite(ActiveEffect given)
    {
        ActiveEffect own = given.Clone();
        own.IsDebuff = !given.IsDebuff;
        own.Caster = null;
        own.Lines = [];
        own.HpPerTick = -own.HpPerTick;
        own.AcModifier = -own.AcModifier;
        own.AttackModifier = -own.AttackModifier;
        own.StatModifiers = given.StatModifiers.ToDictionary(s => s.Key, s => -s.Value);
        own.ResistModifiers = given.ResistModifiers.ToDictionary(r => r.Key, r => -r.Value, StringComparer.OrdinalIgnoreCase);
        _player.AddEffect(own);
    }

    private void PayFor(ClassCast by)
    {
        MobSpell spell = by.Ability.Spell!;
        if (HealthCost(spell) is var cost and > 0)
        {
            cost = Math.Min(cost, _player.Hp - 1);
            Show(null, "Damage", -cost, by.Ability.Name);
            _player.TakeDamage(cost);
        }
        if (LastingPart(by, _player.Level, onPlayer: true) is { } given) TakeOpposite(given);
    }

    // ------------------------------------------------------------------------------------------------ pets

    /// <summary>Calls one of EverQuest's own pets, with the level, health and blows it had there.</summary>
    private void SummonCreature(string templateId, string type, ItemPet pet)
    {
        var (name, model) = pet.Race switch
        {
            60 => ("Skeleton", "skeleton"),
            75 when type == Decoy => ("Deafening Decoy", "elemental_fire"),
            75 when type.Contains("Earth", StringComparison.Ordinal) => ("Earth Elemental", "elemental_earth"),
            75 when type.Contains("Water", StringComparison.Ordinal) => ("Water Elemental", "elemental_water"),
            75 when type.Contains("Air", StringComparison.Ordinal) => ("Air Elemental", "elemental_air"),
            75 => ("Fire Elemental", "elemental_fire"),
            43 => ("Bear", "bea"),
            85 => ("Spectre", "spe"),
            // The companion of a beastlord depends on their people. Conjured monsters are of any kind.
            0 when type.Contains("BLpet", StringComparison.Ordinal) => _player.Race switch
            {
                RaceId.VahShir => ("Warder", "tig"),
                RaceId.Troll => ("Warder", "all"),
                RaceId.Ogre => ("Warder", "bea"),
                _ => ("Warder", "wolf"),
            },
            0 when type.Contains("MonsterSum", StringComparison.Ordinal) => ("Monster", new[] { "orc", "min", "gol", "liz", "gob" }[_rng.Next(5)]),
            120 => (type == "Mistwalker" ? type : "Spirit Wolf", "wolf"),
            127 when type.Contains("SumHammer", StringComparison.Ordinal) => ("Hammer of Faith", "animation"),
            127 when type.Contains("SumSword", StringComparison.Ordinal) => ("Flaming Sword", "animation"),
            127 => ("Animation", "animation"),
            _ => ("Pet", ""),
        };
        LosePet();
        _pet = new PetState
        {
            TemplateId = templateId, Level = pet.Level, Hp = pet.Hp, MaxHp = pet.Hp, DamageMin = pet.DamageMin, DamageMax = pet.DamageMax,
            AttackDelaySeconds = pet.Delay / 10f, Name = PetNames(type, name), ModelCode = model, IsUndead = pet.Race is 60 or 85, Left = type == Decoy ? DecoySeconds : 0f,
        };
        Message?.Invoke($"{_pet.Name} answers your call.");
    }

    /// <summary>A beastlord's companion is named for its owner, a conjured weapon for what it is, and everything else has a name of its own.</summary>
    private string PetNames(string type, string kind)
        => type.Contains("BLpet", StringComparison.Ordinal) ? $"{_player.Name}'s warder" : type.StartsWith("Sum", StringComparison.Ordinal) && kind.Contains(' ') && !kind.EndsWith("Elemental", StringComparison.Ordinal) ? kind : PetState.RandomName(_rng);

    /// <summary>A helpful spell on a pet: the player's own, a friend's, or that of somebody in another game.</summary>
    private void AidPet(CombatEngine master, ClassCast by)
    {
        if (by.Ability.Spell!.IsLifetap) PayFor(by);
        if (master.Aid is { } far)
        {
            far.Land(this, by.Ability, by.Power, false, Focus(MoreHealing, by.Ability), Focus(LongerSpell, by.Ability), pet: true);
            Message?.Invoke($"{by.Ability.Name} lands on {master._player.Name}'s pet.");
        }
        else if (master == this) LandOnPet(by);
        else master.LandOnPetFrom(this, by.Ability, by.Power, Focus(MoreHealing, by.Ability), Focus(LongerSpell, by.Ability));
    }

    private void LandOnPet(ClassCast by)
    {
        if (_pet is not { IsAlive: true } pet) return;
        MobSpell spell = by.Ability.Spell!;
        if (spell.Has(68)) { ReclaimPet(); return; }
        // Its owner sees through its eyes.
        if (spell.Has(BindSight)) { LandOnPlayer(spell, by); return; }
        foreach (MobSpellEffect fx in spell.Effects.Where(e => e.Kind == ChangeSize)) PetResized?.Invoke(pet, fx.Base);
        int healing = ClassSpells.Direct(spell, _player.Level).Healing;
        if (healing > 0)
        {
            healing = Math.Min(pet.MaxHp - pet.Hp, healing + healing * Focus(MoreHealing, by.Ability) / 100);
            pet.Hp += healing;
            if (healing > 0) Message?.Invoke(HealingLine(by.Ability.Name, healing, pet.Name));
        }
        if (LastingPart(by, pet.Level, onPlayer: true) is { } lasting && !PlaceOnPet(pet, lasting)) Message?.Invoke(NoHold);
    }

    private const string NoHold = "Your spell did not take hold.";
}

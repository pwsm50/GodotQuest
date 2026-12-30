using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

public sealed partial class CombatMob
{
    private MobProfile _profile = new();

    /// <summary>Class, stats, spell list and special abilities. Setting it refills mana and stamina.</summary>
    [JsonIgnore]
    public MobProfile Profile
    {
        get => _profile;
        set
        {
            _profile = value;
            // The list is fixed for the creature's level, so work it out once and not on every look.
            Spells = value.Spells.Entries.Where(e => Level >= e.MinLevel && Level <= e.MaxLevel).ToArray();
            MaxMana = value.MaxMana(Level);
            MaxStamina = value.MaxStamina(Level);
            ResetAbilities();
        }
    }

    [JsonIgnore] internal IReadOnlyList<MobSpellEntry> Spells { get; private set; } = Array.Empty<MobSpellEntry>();
    public string ClassName => Profile.Class.ToString();
    public string ClassSource => Profile.Source.ToString();
    public int Mana { get; set; }
    public int MaxMana { get; private set; }
    public int Stamina { get; set; }
    public int MaxStamina { get; private set; }
    /// <summary>Turn off to script every spell of this mob instead of letting it pick from its list.</summary>
    public bool CastsFromList { get; set; } = true;

    [JsonIgnore] public MobSpell? Casting { get; internal set; }
    public string CastingName => Casting?.Name ?? "";
    public float CastRemaining { get; internal set; }
    internal CombatMob? CastTarget;
    internal int CastMana;
    internal int CastResistAdjust;
    /// <summary>The middle of the area spell that has just gone off, or null.</summary>
    internal (float X, float Y, float Z)? CastSpot;
    internal int HitsWhileCasting;

    /// <summary>The creature that summoned this one. It gives no reward and leaves with its owner.</summary>
    [JsonIgnore] public CombatMob? Owner { get; set; }
    [JsonIgnore] public CombatMob? Pet { get; set; }
    // EverQuest's body numbers. Where no source gives one, the name decides.
    public bool IsUndead => Profile.BodyType > 0 ? Profile.BodyType is 3 or 8 or 12 : Content.NpcDef.SoundsUndead(Name);
    public bool IsSummoned => Profile.BodyType > 0 ? Profile.BodyType is 24 or 27 or 28 : Content.NpcDef.HasWord(Name, "elemental");
    public bool IsAnimal => Profile.BodyType > 0 ? Profile.BodyType == 21
        : Content.NpcDef.HasWord(Name, "wolf", "bear", "bat", "rat", "snake", "lion", "puma", "alligator", "crocodile", "shark", "piranha");
    /// <summary>Whether a character hidden by magic escapes this creature's notice.</summary>
    public bool Overlooks(CharacterState player)
        => player.IsInvisible && !Profile.SeesInvisible || player.HidesFromUndead && IsUndead && !Profile.SeesHiddenFromUndead || player.HidesFromAnimals && IsAnimal;
    public bool IsEnraged => EnrageRemaining > 0f;
    /// <summary>Only characters who see the invisible can see it. Its first blow or harmful spell gives it away, and so does any wound.</summary>
    public bool IsInvisible => Effects.Any(e => e.IsInvisible);
    /// <summary>Busy with another creature, so it neither heals nor hides.</summary>
    [JsonIgnore] internal bool IsQuarreling { get; set; }
    /// <summary>Far enough from its post that gating there would get it away.</summary>
    [JsonIgnore] internal bool Astray { get; set; }

    internal float EnrageRemaining, EnrageWait, SummonWait, NextLook, ClassAttackWait, RegenWait;
    internal bool KnightAbilityUsed;
    internal int AppliedHpBonus;
    internal readonly Dictionary<int, double> SpellReady = new();

    public float HastePercent => Math.Clamp(Effects.Sum(e => Math.Max(0f, e.HastePct)) + CarriedGear.Haste(Gifts), 0f, 100f);

    /// <summary>Back to a fresh spawn: full mana and stamina, nothing being cast, every ability ready.</summary>
    public void ResetAbilities()
    {
        Mana = MaxMana;
        Stamina = MaxStamina;
        Casting = null;
        CastTarget = null;
        CastRemaining = EnrageRemaining = EnrageWait = SummonWait = NextLook = ClassAttackWait = 0f;
        KnightAbilityUsed = false;
        SpellReady.Clear();
        ResetRaid();
    }

    public int Resist(ResistType type)
    {
        int total = Profile.Resists.GetValueOrDefault(type);
        // A player's game has added it all up.
        if (IsDuelist) return total;
        foreach (ActiveEffect effect in Effects) total += effect.ResistModifiers.GetValueOrDefault(CombatEngine.ResistCode(type));
        return total + CarriedGear.Sum(Gifts, CombatEngine.ResistCode(type));
    }

    /// <summary>EverQuest's creature skills: five points a level from the level the skill begins.</summary>
    internal int Skill(int fromLevel, int cap = 210) => Level < fromLevel ? 0 : Level > 50 ? Math.Max(cap, Math.Min(250, Level * 5)) : Math.Min(Level * 5, cap);
}

// What mobs do besides swinging a weapon. The rules follow the TAKP server, written fresh for this engine:
// docs/reference/mob-classes.md lists them and says where the game differs.
public sealed partial class CombatEngine
{
    /// <summary>How close the player must be before a resting mob bothers with its buffs and its pet.</summary>
    private const float IdleCastMeters = 60f;
    private const float AllyCastMeters = 30f;
    private const float RampageMeters = 23f;
    private const int BaseResist = 25;
    private const int HarmTouchId = 88, LayOnHandsId = 87, CompleteHealId = 13;
    private const int SpecialAttackStamina = 10;
    internal const int GateEffect = 26;
    /// <summary>A creature gates from this share of its health down, and has gained this much when it arrives.</summary>
    private const int GatePercent = 20;
    internal const int GateHealPercent = 25;
    /// <summary>Percent of its health and mana that a resting creature gets back every six seconds. An estimate.</summary>
    internal const int RestPercent = 5;

    private double _clock;

    /// <summary>A mob starts a spell. The target is null for the player.</summary>
    public event Action<CombatMob, MobSpell, CombatMob?>? MobCastStarted;
    /// <summary>A spell went off. The last value is false when the player resisted it.</summary>
    public event Action<CombatMob, MobSpell, CombatMob?, bool>? MobCastFinished;
    public event Action<CombatMob, MobSpell>? MobCastInterrupted;
    /// <summary>A mob pulls the player to it. The world moves the player.</summary>
    public event Action<CombatMob>? PlayerSummoned;
    /// <summary>A mob calls a pet. The world makes the creature and sets its owner.</summary>
    public event Action<CombatMob, MobPetTemplate>? MobPetSummoned;
    /// <summary>A mob's kick, bash, backstab or strike lands or misses.</summary>
    public event Action<CombatMob, string>? MobSpecialAttack;

    /// <summary>Whether a mob can see the player. Everything is in the open when the world does not say.</summary>
    public Func<CombatMob, bool>? CanSeePlayer { get; set; }

    internal static string ResistCode(ResistType type) => type switch
    {
        ResistType.Magic => "SV_MAGIC", ResistType.Fire => "SV_FIRE", ResistType.Cold => "SV_COLD",
        ResistType.Poison => "SV_POISON", ResistType.Disease => "SV_DISEASE", _ => "",
    };

    // ------------------------------------------------------------------------------------------------ casting

    /// <summary>
    /// Starts a spell, with its casting time, mana and interruptions. Scripted fights can call this for any spell in
    /// <see cref="MobClassDatabase"/>. A null target is the player. Returns false when the mob is in no state to cast.
    /// </summary>
    public bool MobBeginCast(CombatMob mob, MobSpell spell, CombatMob? target = null, int? mana = null, int resistAdjust = 0)
    {
        if (!mob.IsAlive || mob.Casting != null || mob.IsControlled || mob.IsCharmed || mob.Effects.Any(e => e.IsSilence)) return false;
        if (target == null && !spell.IsBeneficial && !spell.IsSelfOnly) Reveal(mob);
        mob.Casting = spell;
        mob.CastTarget = target;
        mob.CastMana = mana ?? spell.Mana;
        mob.CastResistAdjust = resistAdjust;
        mob.CastRemaining = spell.CastSeconds;
        mob.HitsWhileCasting = 0;
        if (spell.CastSeconds <= 0.01f) { FinishMobCast(mob); return true; }
        Near(mob, $"{mob.Name} begins to cast a spell.");
        MobCastStarted?.Invoke(mob, spell, target);
        VisualEffect?.Invoke(spell.Look, mob, true);
        return true;
    }

    /// <summary>The spell takes hold at once, with no casting time, mana or interruption. Resists still count.</summary>
    /// <param name="alone">An area spell strikes nobody but its target.</param>
    public void MobCastNow(CombatMob mob, MobSpell spell, CombatMob? target = null, int resistAdjust = 0, bool alone = false)
    {
        if (!mob.IsAlive) return;
        if (target == null && !spell.IsBeneficial && !spell.IsSelfOnly) Reveal(mob);
        bool spreads = Spreads(spell, target) && !alone, onPet = PetGuards(mob) != null;
        mob.CastResistAdjust = resistAdjust;
        mob.CastSpot = spreads ? MiddleOf(mob, spell) : null;
        // One creature's rain on another.
        if (target != null && spell is { Waves: > 1, IsBeneficial: false })
            LetRain(spell, (target.X, target.Y, target.Z), (x, y, z) => { if (mob.IsAlive && target.IsAlive && target.DistanceTo(x, y, z) <= spell.AreaMeters) LandMobSpell(mob, spell, target, resistAdjust); });
        bool landed = LandMobSpell(mob, spell, target, resistAdjust);
        if (mob.CastSpot is { } spot) Overwhelm(mob, spell, spot, resistAdjust, this, onPet);
        MobCastFinished?.Invoke(mob, spell, target, landed);
    }

    /// <summary>Whether the spell, aimed at the player's side, also reaches whoever stands near.</summary>
    private static bool Spreads(MobSpell spell, CombatMob? target)
        => target == null && !spell.IsBeneficial && !spell.IsSelfOnly && spell.AreaMeters > 0f && (spell.IsAroundCaster || spell.TargetType == AreaAroundTarget);

    /// <summary>The middle of an area spell: the creature itself, or the one it is after.</summary>
    private (float X, float Y, float Z) MiddleOf(CombatMob mob, MobSpell spell)
        => spell.IsAroundCaster ? (mob.X, mob.Y, mob.Z) : PetGuards(mob) is { Stands: true } pet ? (pet.X, pet.Y, pet.Z) : (_playerX, _playerY, _playerZ);

    /// <summary>
    /// An area spell strikes everybody this game plays: the player, their test players, and the pets of all of them. Other
    /// players' games do the same for their own. The later waves of a rain fall on the same spot, so whoever leaves it escapes them.
    /// </summary>
    /// <param name="already">The one it was aimed at has had the first wave.</param>
    internal void Overwhelm(CombatMob mob, MobSpell spell, (float X, float Y, float Z) at, int resistAdjust, CombatEngine? already = null, bool alreadyPet = false)
    {
        CombatEngine world = _world ?? this;
        Strike(already, alreadyPet);
        LetRain(spell, at, (_, _, _) => { if (mob.IsAlive) Strike(null, false); });

        void Strike(CombatEngine? spared, bool sparedPet)
        {
            foreach (CombatEngine one in (world.Everyone?.Invoke() ?? []).Append(world).Append(this).Distinct().Where(e => e.Aid == null && !e.Serves).ToList())
            {
                PetState? pet = one._pet;
                if ((one != spared || sparedPet) && one._player.IsAlive && !one._feigned && !one.Away && Reaches(one._playerX, one._playerY, one._playerZ))
                {
                    one.SplashFoe(mob, spell, resistAdjust);
                    // Test players do not wait for the next blast, but join the fight.
                    if (one._world != null && one.CanFight && mob.IsAttackable && !mob.Threat.ContainsKey(one)) one.Anger(mob, 0f);
                }
                if (pet is { IsAlive: true } && pet == one._pet && pet.Creature != mob && (one != spared || !sparedPet) && (pet.Stands ? Reaches(pet.X, pet.Y, pet.Z) : Reaches(one._playerX, one._playerY, one._playerZ))) one.LandMobSpellOnPet(mob, spell, pet, resistAdjust);
            }
        }
        bool Reaches(float x, float y, float z)
            => (x - at.X) * (x - at.X) + (y - at.Y) * (y - at.Y) + (z - at.Z) * (z - at.Z) <= spell.AreaMeters * spell.AreaMeters
               && (spell.IgnoresWalls || world.IsOpen?.Invoke(at, (x, y, z)) != false);
    }

    public void InterruptMobCast(CombatMob mob)
    {
        if (mob.Casting is not { } spell) return;
        mob.Casting = null;
        mob.CastTarget = null;
        mob.CastRemaining = 0f;
        mob.NextLook = 1f;
        Near(mob, $"{mob.Name}'s casting is interrupted!");
        MobCastInterrupted?.Invoke(mob, spell);
    }

    private void TickMobCast(CombatMob mob, float dt)
    {
        if (mob.IsControlled || mob.IsCharmed || mob.Casting!.Warning == "" && mob.Effects.Any(e => e.IsSilence)) { InterruptMobCast(mob); return; }
        mob.CastRemaining -= dt;
        if (mob.CastRemaining > 0f) return;
        if (mob.HitsWhileCasting > 0 && mob.Casting!.Warning == "" && !KeepsConcentration(mob)) { InterruptMobCast(mob); return; }
        FinishMobCast(mob);
    }

    private bool KeepsConcentration(CombatMob mob)
    {
        if (!Roll(mob.Level > 70 ? 10 : mob.Level > 30 ? 20 : 30)) return true;
        if (mob.Profile.Class is ClassId.Warrior or ClassId.Rogue or ClassId.Monk) return false;
        return _rng.Next(1, 391) > (mob.Level < 51 ? 325 : 225) - mob.Level * 3;
    }

    private void FinishMobCast(CombatMob mob)
    {
        MobSpell spell = mob.Casting!;
        CombatMob? target = mob.CastTarget;
        mob.Casting = null;
        mob.CastTarget = null;
        mob.CastRemaining = 0f;
        mob.NextLook = Math.Max(mob.NextLook, spell.RecoverySeconds);
        if (target is { IsAlive: false } || target != null && target != mob && target.DistanceTo(mob.X, mob.Y, mob.Z) > spell.ReachMeters * 1.3f + MeleeRange(mob))
        {
            MobCastInterrupted?.Invoke(mob, spell);
            return;
        }
        if (target == null && !spell.IsSelfOnly && !spell.IsBeneficial && DistanceToFoe(mob) > spell.ReachMeters * 1.3f + MeleeRange(mob))
        {
            Near(mob, $"{mob.Name}'s target is out of range.");
            MobCastInterrupted?.Invoke(mob, spell);
            return;
        }
        TakeMana(mob, mob.CastMana);
        MobCastNow(mob, spell, target, mob.CastResistAdjust);
    }

    // ------------------------------------------------------------------------------------------------ choosing a spell

    /// <summary>Everything a mob does besides its weapon swings, whether it is fighting or not.</summary>
    private void TickMobAbilities(CombatMob mob, float dt)
    {
        SyncHpBonus(mob);
        TickMobRecovery(mob, dt);
        if (mob.Rival != null) return;
        if (mob.Casting != null) { TickMobCast(mob, dt); return; }
        bool fighting = mob.Aggroed && Faces(mob) && _player.IsAlive;
        if (fighting) TickMobSpecials(mob, dt);
        if (!_player.IsAlive) return;
        if (fighting && TickTimers(mob)) return;
        mob.NextLook -= dt;
        if (mob.NextLook > 0f || mob.IsControlled || mob.IsCharmed) return;
        // It stops running for this one.
        if (fighting && MayGate(mob) && (TryList(mob, MobSpellUse.Escape, mob, true) || TryList(mob, MobSpellUse.Escape, mob, false))) { mob.NextLook = 1f; return; }
        if (mob.Fleeing && !mob.Cornered) return;
        if (!fighting)
        {
            mob.NextLook = 1.5f + _rng.NextSingle() * 4.5f;
            if (mob.CastsFromList && mob.Spells.Count > 0 && DistanceToPlayer(mob) < IdleCastMeters) ChooseRestingSpell(mob);
            return;
        }
        MobSpellList list = mob.Profile.Spells;
        mob.NextLook = list.WaitMin + _rng.NextSingle() * Math.Max(0f, list.WaitMax - list.WaitMin);
        if (UseKnightAbility(mob) || !mob.CastsFromList || mob.Spells.Count == 0) return;
        ChooseFightingSpell(mob);
    }

    private void ChooseRestingSpell(CombatMob mob)
    {
        const MobSpellUse uses = MobSpellUse.Heal | MobSpellUse.Buff | MobSpellUse.Pet;
        if (!TryList(mob, uses, mob, true)) TryList(mob, uses, mob, false);
    }

    private void ChooseFightingSpell(CombatMob mob)
    {
        const MobSpellUse helpful = MobSpellUse.Heal | MobSpellUse.CombatBuff | MobSpellUse.Pet;
        MobSpellList list = mob.Profile.Spells;
        if (TryList(mob, MobSpellUse.Harmful, null, true) || TryList(mob, helpful | MobSpellUse.Buff, mob, true)) return;
        if (Roll(list.SelfChance) && TryList(mob, helpful, mob, false)) return;
        if (Roll(list.AllyChance))
        {
            CombatMob? friend = HurtFriendOf(mob);
            if (friend != null && TryList(mob, MobSpellUse.Heal, friend, false)) return;
        }
        if (Roll(HarmfulChance(mob))) TryList(mob, MobSpellUse.Harmful, null, false);
    }

    private static int HarmfulChance(CombatMob mob)
        => mob.Profile.Spells.HarmfulChance is > 0 and var own ? own
            : mob.Profile.Class is ClassId.Ranger or ClassId.Paladin or ClassId.ShadowKnight or ClassId.Bard or ClassId.Beastlord ? 3 : 25;

    /// <summary>Creatures gate since the first expansion. Bosses follow their own rules, and a pet stays with its owner.</summary>
    private static bool MayGate(CombatMob mob)
        => mob.Astray && mob.CastsFromList && mob.Raid == null && mob.Owner == null && mob.Hp * 100L <= mob.MaxHp * (long)GatePercent && Content.Expansions.Has(Content.Expansions.Kunark);

    /// <summary>What nobody saw stands in the open again.</summary>
    internal void Reveal(CombatMob mob)
    {
        if (mob.Effects.RemoveAll(e => e.IsInvisible) > 0) Near(mob, $"{mob.Name} appears.");
    }

    private static bool IsFriend(CombatMob a, CombatMob b)
        => ReferenceEquals(a.Owner, b) || ReferenceEquals(b.Owner, a) || a.Profile.Faction != 0 && a.Profile.Faction == b.Profile.Faction;

    /// <param name="always">Look only at the spells a creature uses whenever they are ready.</param>
    private bool TryList(CombatMob mob, MobSpellUse uses, CombatMob? target, bool always)
    {
        // Creatures with few spells lean on them, those with many take their pick.
        int bonus = mob.Spells.Count < 4 ? 10 : mob.Spells.Count > 9 ? -10 : mob.Spells.Count > 6 ? -5 : 0;
        bool? sees = null;
        foreach (MobSpellEntry entry in mob.Spells)
        {
            MobSpell spell = entry.Spell;
            if ((entry.Use & uses) == 0 || (entry.Priority <= 0) != always) continue;
            if (mob.Raid?.Timed.Any(t => t.Spell.Id == spell.Id) == true) continue;
            if (entry.Mana > mob.Mana && mob.Mana < mob.MaxMana) continue;
            if (mob.SpellReady.TryGetValue(spell.Id, out double ready) && ready > _clock) continue;
            if (target == null && DistanceToFoe(mob) > spell.ReachMeters + mob.BodyRadius) continue;
            if (target != null && target != mob && (spell.IsSelfOnly || target.DistanceTo(mob.X, mob.Y, mob.Z) > spell.ReachMeters + mob.BodyRadius)) continue;
            if (!Wants(mob, entry, target, always, bonus)) continue;
            if (target == null && !spell.IsAroundCaster && !spell.IgnoresWalls && !(sees ??= CanSeePlayer?.Invoke(mob) ?? true)) continue;
            if (!MobBeginCast(mob, spell, target, entry.Mana, entry.ResistAdjust)) return false;
            mob.SpellReady[spell.Id] = _clock + spell.CastSeconds + entry.Recast switch
            {
                > 0 => entry.Recast + _rng.NextSingle() * 4f, -2 => 0f,
                // A spell that costs nothing and has no pause of its own would otherwise go off without end.
                _ => Math.Max(spell.RecastSeconds, spell.Mana == 0 ? 6f : 0f) + _rng.NextSingle() * 4f,
            };
            if (spell.Id == CompleteHealId) mob.SpellReady[spell.Id] = _clock + spell.CastSeconds + 8f;
            return true;
        }
        return false;
    }

    private bool Wants(CombatMob mob, MobSpellEntry entry, CombatMob? target, bool always, int bonus)
    {
        if (target != null && target != mob && ReferenceEquals(target, mob.Rival)) return WantsOnRival(mob, entry, target, always, bonus);
        MobSpell spell = entry.Spell;
        bool Chance(int percent) => always || Roll(percent + bonus);
        bool Fresh() => (target != null ? target.Effects : OnFoe(mob)).All(e => e.Id != spell.EffectId);
        bool Rooted() => OnFoe(mob).Any(e => e.IsRoot);
        PetState? pet = PetGuards(mob);
        switch (entry.Use)
        {
            case MobSpellUse.Heal: return target != null && target.Hp * 2 <= target.MaxHp;
            // Nobody vanishes in the middle of a fight.
            case MobSpellUse.Buff: return Fresh() && !(spell.Has(12) && (mob.Aggroed || mob.IsQuarreling));
            case MobSpellUse.CombatBuff: return Fresh() && Chance(50);
            case MobSpellUse.Pet: return mob.Pet is not { IsAlive: true } && mob.Owner == null && MobClassDatabase.Pet(spell.PetType) != null && Chance(mob.Aggroed ? 25 : 100);
            case MobSpellUse.Escape: return spell.Has(GateEffect) && Chance(100);
            case MobSpellUse.Root: return !Rooted() && Chance(40);
            case MobSpellUse.Snare: return !Rooted() && Fresh() && Chance(30);
            case MobSpellUse.Slow: return (pet?.Profile.Class ?? _player.Class) is ClassId.Warrior or ClassId.Paladin or ClassId.Ranger or ClassId.ShadowKnight
                or ClassId.Monk or ClassId.Bard or ClassId.Rogue or ClassId.Beastlord && Fresh() && Chance(70);
            case MobSpellUse.Debuff: return Fresh() && Chance(50);
            case MobSpellUse.Dot: return Fresh() && Chance(40);
            case MobSpellUse.Mez: return OnFoe(mob).All(e => !e.IsMez) && Chance(30);
            case MobSpellUse.Charm: return pet == null && !_player.IsCharmed && Chance(30);
            case MobSpellUse.Dispel: return pet == null && _player.ActiveEffects.Any(e => !e.IsDebuff) && (mob.Profile.Class != ClassId.Cleric || Roll(34)) && Chance(10);
            case MobSpellUse.Lifetap: return mob.Hp * 100 <= mob.MaxHp * 95 && Chance(50);
            // A hurt cleric saves its strength for healing. A lasting debuff listed as a nuke is not worth repeating.
            case MobSpellUse.Nuke: return (always || mob.Profile.Class != ClassId.Cleric || mob.Hp * 2 > mob.MaxHp) && (spell.DurationFormula == 0 || Fresh()) && Chance(40);
            default: return false;
        }
    }

    // ------------------------------------------------------------------------------------------------ what a spell does

    private bool LandMobSpell(CombatMob mob, MobSpell spell, CombatMob? target, int resistAdjust)
    {
        if (spell.PetType != "" && MobClassDatabase.Pet(spell.PetType) is { } called)
        {
            if (mob.Pet is not { IsAlive: true }) MobPetSummoned?.Invoke(mob, called);
            return true;
        }
        if (spell.IsBeneficial || spell.IsSelfOnly) target ??= mob;
        VisualEffect?.Invoke(spell.Look, target, false);
        if (target != null && target != mob && !spell.IsBeneficial) return LandOnRival(mob, spell, target, resistAdjust);
        if (target != null)
        {
            if (spell.OnOther != "") Near(target, target.Name + spell.OnOther);
            ApplyToMob(target, spell, mob.Level, mob);
            return true;
        }

        return PetGuards(mob) is { } pet ? LandMobSpellOnPet(mob, spell, pet, resistAdjust) : LandOnFoe(mob, spell, resistAdjust);
    }

    /// <summary>An area spell catches the player, whether or not the pet has the creature's attention.</summary>
    private void SplashFoe(CombatMob mob, MobSpell spell, int resistAdjust)
    {
        VisualEffect?.Invoke(spell.Look, null, false);
        bool before = mob.AggroPet;
        mob.AggroPet = false;
        LandOnFoe(mob, spell, resistAdjust);
        mob.AggroPet = before && (_pet != null || !Holds(mob));
    }

    /// <summary>A creature's harmful spell reaches the player, who may still resist it.</summary>
    private bool LandOnFoe(CombatMob mob, MobSpell spell, int resistAdjust)
    {
        if (spell.SafeMeters > 0f && DistanceToPlayer(mob) <= spell.SafeMeters) return false;
        if (_player.IsInvulnerable) { Message?.Invoke($"The {spell.Name} spell cannot reach you."); return false; }
        if (spell.Has(SpellEffects.Screech) && _player.ActiveEffects.Any(e => e.StopsScreech)) { Message?.Invoke($"The {spell.Name} does nothing to you."); return false; }
        if (ActiveDiscipline is { StopsSpells: true } && !spell.IsBeneficial)
        {
            Message?.Invoke($"You resist the {spell.Name} spell!");
            CombatText?.Invoke(null, "Resist", 0);
            return false;
        }
        int strength = SpellStrength(spell.Resist, PlayerResist(spell.Resist), mob.Level, _player.Level, spell.ResistAdjust + resistAdjust, spell.IsDirectDamage, targetIsPlayer: true, spell.IsLifetap);
        if (strength <= 0)
        {
            Message?.Invoke($"You resist the {spell.Name} spell!");
            CombatText?.Invoke(null, "Resist", 0);
            return false;
        }
        if (spell.OnYou != "") Message?.Invoke(spell.OnYou);
        ApplyToPlayer(mob, spell, strength);
        if (spell.RecourseId > 0 && MobClassDatabase.Spell(spell.RecourseId) is { } recourse) ApplyToMob(mob, recourse, mob.Level, mob);
        return true;
    }

    private int PlayerResist(ResistType type) => (type is ResistType.Poison or ResistType.Disease ? BaseResist - 10 : BaseResist) + _player.GetResist(ResistCode(type));

    /// <summary>Percent of a spell that gets through: 100 in full, 0 resisted, and in between only for direct damage.</summary>
    internal int SpellStrength(ResistType type, int resist, int casterLevel, int targetLevel, int adjust, bool canBePartial, bool targetIsPlayer, bool lifetap = false)
    {
        if (type == ResistType.None) return 100;
        int chance = ResistChance(resist, casterLevel, targetLevel, adjust, canBePartial, targetIsPlayer, lifetap);
        int roll = _rng.Next(0, 201);
        if (roll > chance) return 100;
        if (!canBePartial || chance <= 0) return 0;
        return Math.Clamp(100 - 150 * (chance - roll) / chance, 0, 100);
    }

    /// <summary>Out of 200, how likely the target is to resist.</summary>
    private static int ResistChance(int resist, int casterLevel, int targetLevel, int adjust, bool canBePartial, bool targetIsPlayer, bool lifetap)
    {
        int above = targetLevel - casterLevel;
        int levels = targetIsPlayer ? targetLevel >= 21 ? Math.Min(above, 15) : above : Math.Max(above, -9);
        int chance = resist + Math.Sign(levels) * levels * levels / 2;
        if (targetIsPlayer)
        {
            if (lifetap) chance = Math.Min(chance, 200);
            chance = Math.Min(chance, 250);
            if (chance > 200) chance = 200 + (chance - 200) / 2;
            // Dragon breath was easier to resist in this era.
            if (adjust == -150) adjust = -100;
        }
        else
        {
            // Creatures far above the caster shrug spells off.
            if (casterLevel < 50 && targetLevel >= casterLevel + 4 + casterLevel / 6) chance += 70 + casterLevel * 6;
            else if (casterLevel >= 50 && above >= 13) chance = resist + casterLevel * 5;
            if (canBePartial && above > 0 && targetLevel >= 17) chance += 2 * above;
        }
        return chance + adjust;
    }

    /// <summary>What a tuned boss's poison does with each bite.</summary>
    private static void Weaken(ActiveEffect effect, CombatMob mob)
    {
        if (mob.SpellPower == 1f || effect.HpPerTick >= 0) return;
        effect.HpPerTick = Math.Min(-1, (int)(effect.HpPerTick * mob.SpellPower));
        effect.HpPerTickGrowth = (int)(effect.HpPerTickGrowth * mob.SpellPower);
    }

    private const float LongestHold = 8f, BreathAfterHold = 16f;
    private double _breathUntil;

    /// <summary>
    /// The roars and breaths of a raid boss took a whole raid out of the fight for most of the time, so whether it won was luck. A boss made for 24
    /// or 12 holds nobody longer than some seconds, and then not again for a while. False when nothing is left of the effect.
    /// </summary>
    private bool LeavesBreath(ActiveEffect effect, MobSpell spell)
    {
        if (!(effect.IsFear || effect.IsStun || effect.IsMez || effect.IsSilence || effect.IsCharm)) return true;
        if (_clock >= _breathUntil)
        {
            if (effect.DurationSeconds > LongestHold || effect.DurationSeconds < 0f) effect.DurationSeconds = effect.RemainingSeconds = LongestHold;
            _breathUntil = _clock + effect.DurationSeconds + BreathAfterHold;
            return true;
        }
        effect.IsFear = effect.IsStun = effect.IsMez = effect.IsSilence = effect.IsCharm = false;
        Message?.Invoke($"You hold out against the {spell.Name} spell.");
        return effect.HpPerTick < 0 || effect.ManaPerTick < 0 || effect.SlowPct > 0f || effect.StatModifiers.Count > 0 || effect.IsRoot || effect.IsSnare;
    }

    private void ApplyToPlayer(CombatMob mob, MobSpell spell, int strength)
    {
        int damage = 0;
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(mob.Level, _rng);
            if (fx.Kind is 0 or 79 && value < 0 && (spell.DurationFormula == 0 || fx.Kind == 79)) damage += Math.Max(1, (int)(-value * mob.SpellPower * strength / 100));
            else if (fx.Kind == 15 && spell.DurationFormula == 0 && value < 0) _player.SpendMana(Math.Min(_player.Mana, -value));
            else if (fx.Kind == 27) DispelPlayer(value);
        }
        if (spell.HealthPercentAtOnce > 0) damage = Math.Max(1, _player.MaxHp * spell.HealthPercentAtOnce / (spell.IsAroundCaster && Holds(mob) ? 200 : 100));
        ThrowPlayer(mob, spell);
        ActiveEffect? lasting = SpellEffects.Build(spell, mob.Level, _player.Level, onPlayer: true, _rng);
        if (lasting is { IsFear: true } && ActiveDiscipline is { StopsFear: true })
        {
            lasting.IsFear = false;
            Message?.Invoke("You are not afraid.");
        }
        if (lasting != null)
        {
            Weaken(lasting, mob);
            if (spell.HealthPercent > 0) lasting.HpPerTick = -Math.Max(1, _player.MaxHp * spell.HealthPercent / 100);
            if (!mob.IsTuned || LeavesBreath(lasting, spell)) _player.AddEffect(lasting);
            if (_player.IsHelpless) { StopAutoAttack(); InterruptCast("Your spell is interrupted."); }
        }
        if (damage <= 0) return;
        DamagePlayerSide(mob, damage, magic: true, with: spell.Name);
        if (lasting?.IsRoot != true) TearOwnRoots(mob.Level);
        // A lifetap gives the caster what it takes.
        if (spell.IsLifetap && mob.IsAlive) HealMob(mob, damage, Of(mob.Name, spell.Name));
    }

    /// <summary>Applies a mob's own or a friend's spell to a mob. The raid scripts can use it for buffs as well.</summary>
    public void ApplyToMob(CombatMob target, MobSpell spell, int casterLevel, CombatMob? by = null)
    {
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(casterLevel, _rng);
            if (value > 0 && (fx.Kind == 101 || fx.Kind is 0 or 79 && (spell.DurationFormula == 0 || fx.Kind == 79 && !spell.Has(69))))
                HealMob(target, fx.Kind == 101 ? target.MaxHp : value, by == null ? spell.Name : Of(by.Name, spell.Name));
        }
        ActiveEffect? lasting = SpellEffects.Build(spell, casterLevel, target.Level, onPlayer: false, _rng);
        if (lasting == null) return;
        PlaceOn(target, lasting, own: true);
        SyncHpBonus(target);
    }

    private void HealMob(CombatMob mob, int amount, string source)
    {
        int healed = Math.Min(amount, mob.MaxHp - mob.Hp);
        if (healed <= 0) return;
        if (mob.IsRemote) Far?.Heal(mob, healed);
        else mob.Hp += healed;
        Show(mob, "Heal", healed, source);
    }

    /// <summary>Extra health from a buff raises the pool while it lasts, wherever the effect is added or removed.</summary>
    private static void SyncHpBonus(CombatMob mob)
    {
        if (mob.IsRemote) return;
        int bonus = 0;
        foreach (ActiveEffect effect in mob.Effects) bonus += effect.MaxHpModifier;
        int change = bonus - mob.AppliedHpBonus;
        if (change == 0) return;
        mob.AppliedHpBonus = bonus;
        mob.MaxHp = Math.Max(1, mob.MaxHp + change);
        if (change > 0) mob.Hp += change;
        else mob.Hp = Math.Min(mob.Hp, mob.MaxHp);
    }

    private void DispelPlayer(int strength)
    {
        ActiveEffect? buff = _player.ActiveEffects.FirstOrDefault(e => !e.IsDebuff && !e.IsPermanent && Discipline.Of(e.Id) == null && !e.Id.StartsWith("song:", StringComparison.Ordinal));
        if (buff == null || !Roll(50 + strength * 5)) return;
        _player.RemoveEffect(buff.Id);
        Message?.Invoke($"{buff.Name} fades.");
    }

    // ------------------------------------------------------------------------------------------------ mana, stamina and special abilities

    private void TickMobRecovery(CombatMob mob, float dt)
    {
        mob.RegenWait -= dt;
        if (mob.RegenWait > 0f) return;
        mob.RegenWait = EffectTickSeconds;
        // The server keeps the mana of its creatures, whoever they fight.
        if (!mob.IsRemote) RegainMana(mob);
        if (mob.Hp < mob.MaxHp && !mob.Aggroed && !mob.IsQuarreling && !mob.IsCharmed && !mob.IsRemote)
        {
            mob.Hp = Math.Min(mob.MaxHp, mob.Hp + Math.Max(1, mob.MaxHp * RestPercent / 100));
            // Whoever hurt it before has no part in its next fight.
            if (mob.Hp == mob.MaxHp) mob.PlayerDamage = 0;
        }
        if (mob.Stamina < mob.MaxStamina) mob.Stamina = Math.Min(mob.MaxStamina, mob.Stamina + 2 + (mob.Aggroed ? mob.Level / 10 : mob.MaxStamina / 10));
    }

    /// <summary>Six seconds have passed for a creature's mana.</summary>
    private static void RegainMana(CombatMob mob)
    {
        if (mob.Mana < mob.MaxMana)
            mob.Mana = Math.Min(mob.MaxMana, mob.Mana + (mob.Aggroed ? mob.Level / 10 + 4 : Math.Max(mob.Level / 10 + 4, mob.MaxMana * RestPercent / 100)));
        mob.Mana = Math.Clamp(mob.Mana + mob.Effects.Sum(e => e.ManaPerTick), 0, mob.MaxMana);
    }

    /// <summary>A spell of the creature, or one that drains it. On a server everybody's game has to know.</summary>
    private void TakeMana(CombatMob mob, int amount)
    {
        amount = Math.Min(amount, mob.Mana);
        if (amount <= 0) return;
        mob.Mana -= amount;
        if (mob.IsRemote && !mob.IsDuelist) Far?.Drain(mob, amount);
    }

    private void TickMobSpecials(CombatMob mob, float dt)
    {
        MobProfile profile = mob.Profile;
        mob.EnrageWait -= dt;
        mob.SummonWait -= dt;
        mob.ClassAttackWait -= dt * MobSwingSpeed(mob);
        if (mob.EnrageRemaining > 0f)
        {
            mob.EnrageRemaining -= dt;
            if (mob.EnrageRemaining <= 0f) Near(mob, $"{mob.Name} is no longer enraged.");
        }
        else if (mob.EnrageWait <= 0f && profile.Has(MobSpecial.Enrage) && !mob.Fleeing && mob.Hp * 100L <= mob.MaxHp * (long)profile.Setting(MobSpecial.Enrage, 0, 10))
        {
            mob.EnrageRemaining = profile.Setting(MobSpecial.Enrage, 1, 10000) / 1000f;
            mob.EnrageWait = mob.EnrageRemaining + profile.Setting(MobSpecial.Enrage, 2, 360000) / 1000f;
            Near(mob, $"{mob.Name} has become ENRAGED.");
        }
        if (mob.IsControlled || mob.IsCharmed || mob.Fleeing && !mob.Cornered) return;
        if (Reaches(mob)) { UseClassAttack(mob); return; }
        // The game leaves out levels 48 to 50, because some creatures share one entry with levels that should not summon.
        if (mob.SummonWait > 0f || !profile.Has(MobSpecial.Summon) || mob.Level is > 47 and < 51 && mob.Raid == null) return;
        if (mob.PlayerDamage * 100L <= mob.MaxHp * (long)SummonDamagePercent) return;
        if (mob.Hp * 100L > mob.MaxHp * (long)profile.Setting(MobSpecial.Summon, 1, 97)) return;
        mob.SummonWait = profile.Setting(MobSpecial.Summon, 0, 11000) / 1000f;
        PetState? pet = PetGuards(mob);
        Near(mob, $"{mob.Name} says, 'You will not evade me, {pet?.Name ?? _player.Name}!'");
        if (pet != null) PetSummoned?.Invoke(mob, pet);
        else PlayerSummoned?.Invoke(mob);
    }

    private bool UseKnightAbility(CombatMob mob)
    {
        if (mob.KnightAbilityUsed || mob.Owner != null) return false;
        int id = mob.Profile.Class == ClassId.ShadowKnight && Reaches(mob) ? HarmTouchId
            : mob.Profile.Class == ClassId.Paladin && mob.Hp * 5 < mob.MaxHp ? LayOnHandsId : 0;
        if (id == 0 || MobClassDatabase.Spell(id) is not { } spell) return false;
        // Both come back only after 40 minutes, longer than any fight. A new spawn has them again.
        mob.KnightAbilityUsed = true;
        if (id == LayOnHandsId) Near(mob, $"{mob.Name} lays hands on itself.");
        MobCastNow(mob, spell, id == LayOnHandsId ? mob : null);
        return true;
    }

    private void UseClassAttack(CombatMob mob)
    {
        if (mob.ClassAttackWait > 0f || mob.Stamina < SpecialAttackStamina) return;
        int level = mob.Level;
        if (ClassAttackOf(mob.Profile.Class, level) is not { } attack) return;
        mob.ClassAttackWait = attack.Wait;
        mob.Stamina -= SpecialAttackStamina;
        MobSpecialAttack?.Invoke(mob, attack.Name);
        // From the front a rogue only gets an ordinary stab in, and a pet is never stabbed from behind.
        if (attack.Name == "backstabs" && (PetGuards(mob) != null || !IsBehindPlayer(mob))) { MobAttacksPlayer(mob); return; }
        var (min, max) = ClassAttackDamage(attack, level, mob.Skill(1), mob.DamageMin);
        bool hit = MobAttacksPlayer(mob, NameOf(attack.Name), min, max);
        if (attack.Name == "bashes" || attack.Name == "kicks" && level >= 55 && mob.Profile.Class == ClassId.Warrior) TryStunPlayer(mob, hit);
    }

    /// <summary>What a creature of a class does besides swinging, and how long until it can do so again.</summary>
    private (string Name, int Base, float Wait)? ClassAttackOf(ClassId cls, int level) => cls switch
        {
            ClassId.Rogue when level > 9 => ("backstabs", 0, 10f),
            ClassId.Monk when level > 29 => ("flying kicks", 25, 8f),
            ClassId.Monk when level > 24 => ("dragon punches", 12, 7f),
            ClassId.Monk when level > 19 => ("eagle strikes", 7, 6f),
            ClassId.Monk when level > 9 => ("tiger claws", 4, 7f),
            ClassId.Monk when level > 4 => ("round kicks", 5, 8f),
            ClassId.Warrior when level > 15 && !Roll(66) => ("kicks", 3, 8f),
            ClassId.Warrior or ClassId.Paladin or ClassId.ShadowKnight or ClassId.Cleric when level > 5 => ("bashes", 2, 8f),
            ClassId.Ranger or ClassId.Beastlord when level > 15 => ("kicks", 3, 8f),
            _ => null,
        };

    /// <summary>"flying kicks" is a Flying Kick.</summary>
    private static string NameOf(string attack) => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(attack is "bashes" or "dragon punches" ? attack[..^2] : attack[..^1]);

    private static (int Min, int Max) ClassAttackDamage((string Name, int Base, float Wait) attack, int level, int skill, int least)
    {
        if (attack.Name == "backstabs") return (level + least, Math.Max(level, Math.Clamp((skill * 2 + 200) * level / 145, 5, 220)) + least);
        int strength = attack.Base + new[] { 25, 75, 125, 175 }.Count(step => skill >= step);
        return (least, strength * 2 + least);
    }

    private void TryStunPlayer(CombatMob mob, bool hit)
    {
        if (!hit || !_player.IsAlive || PetGuards(mob) != null) return;
        int above = mob.Level - _player.Level;
        int chance = Math.Max(2, (mob.Level > 60 ? 40 : 45) + Math.Sign(above) * above * above / 2);
        if (!Roll(chance))
        {
            if (Roll(above < 0 ? 80 : 100)) InterruptCast($"{_player.Name}'s spell is interrupted!");
            return;
        }
        if (_player.Race == RaceId.Ogre && !IsBehindPlayer(mob)) { Message?.Invoke("You shake off the stun."); return; }
        _player.AddEffect(new ActiveEffect
        {
            Id = "mob:bash", Name = "Stunned", Source = mob.Name, IsDebuff = true, IsStun = true, DurationSeconds = 2f, RemainingSeconds = 2f, IconGlyph = "!",
        });
        InterruptCast($"{_player.Name}'s spell is interrupted!");
        Message?.Invoke("You are stunned!");
    }

    private bool IsBehindPlayer(CombatMob mob)
    {
        if (_playerYaw is not { } yaw) return false;
        float dx = mob.X - _playerX, dz = mob.Z - _playerZ;
        return dx * MathF.Sin(yaw) + dz * MathF.Cos(yaw) < 0f;
    }

    // ------------------------------------------------------------------------------------------------ swinging

    private static float MobSwingSpeed(CombatMob mob)
        => Math.Clamp(1f - mob.SlowPercent / 100f, 0.2f, 1f) * (1f + mob.HastePercent / 100f);

    /// <summary>All the hits of one round: the swing itself, then whatever skill and special abilities add.</summary>
    private void MobAttackRound(CombatMob mob)
    {
        MobProfile profile = mob.Profile;
        MobAttacksPlayer(mob);
        // Every creature learns to attack twice at level 8, whatever its class.
        int twice = mob.Skill(8) + (mob.Level > 35 ? mob.Level : 0);
        if (mob.Skill(8) > 0 && _rng.Next(500) < twice)
        {
            MobAttacksPlayer(mob);
            if (profile.Has(MobSpecial.TripleAttack) || mob.Level >= 60 && profile.Class is ClassId.Warrior or ClassId.Monk && _rng.Next(1000) < 135) MobAttacksPlayer(mob);
        }
        // Beastlords learn to strike with both fists at level 17.
        if ((profile.Has(MobSpecial.DualWield) || profile.Class == ClassId.Monk || profile.Class == ClassId.Beastlord && mob.Level >= 17 || mob.InHand(off: true) != null) && mob.Skill(8) > 0 && _rng.Next(375) < twice) MobAttacksPlayer(mob, off: true);
        if (profile.Has(MobSpecial.Flurry) && Roll(profile.Setting(MobSpecial.Flurry, 0, 20)))
        {
            Near(mob, $"{mob.Name} executes a FLURRY of attacks on {_player.Name}!");
            MobAttacksPlayer(mob);
            MobAttacksPlayer(mob);
        }
        else if (profile.Has(MobSpecial.AreaRampage) && Roll(profile.Setting(MobSpecial.AreaRampage, 0, 20))) Rampage(mob, everyone: true);
        else if (profile.Has(MobSpecial.Rampage) && Roll(profile.Setting(MobSpecial.Rampage, 0, 20))) Rampage(mob, everyone: false);
    }

    /// <summary>Hits someone other than the one being fought, so it only reaches the player past a pet that holds the mob's attention.</summary>
    private void Rampage(CombatMob mob, bool everyone)
    {
        Near(mob, $"{mob.Name} goes on a RAMPAGE!");
        bool petHolds = PetGuards(mob) != null;
        if (DistanceToPlayer(mob) > RampageMeters || !petHolds && !everyone) return;
        bool before = mob.AggroPet;
        mob.AggroPet = false;
        MobAttacksPlayer(mob);
        mob.AggroPet = before;
    }

    /// <param name="weapon">The gift that it struck with.</param>
    private void TryMobProc(CombatMob mob, Items.ItemDef? weapon)
    {
        if (weapon?.Proc is { } gift && mob.Level >= gift.Level && _rng.NextSingle() < ProcChance(75, weapon.WeaponDelay) && ProcOf(gift.SpellId) is { } spell)
        {
            MobCastNow(mob, spell, spell.IsBeneficial ? mob : null);
            if (!_player.IsAlive || !mob.IsAlive) return;
        }
        MobSpellList list = mob.Profile.Spells;
        if (list.Proc == null || mob.Level < 1 || !Roll(list.ProcChance)) return;
        MobCastNow(mob, list.Proc, list.Proc.IsBeneficial ? mob : null);
    }

    /// <summary>How the mob keeps a melee swing off itself, or null when the swing goes through.</summary>
    private string? MobAvoids(CombatMob mob, bool fromBehind, bool ranged = false)
    {
        if (fromBehind || mob.IsControlled || mob.Casting != null) return null;
        // Nobody ripostes an arrow, nor someone who ripostes everything.
        bool ripostes = !ranged && ActiveDiscipline?.AlwaysRipostes != true;
        if (mob.IsEnraged && ripostes) return "ripostes";
        ClassId cls = mob.Profile.Class;
        bool fighter = cls is ClassId.Warrior or ClassId.Paladin or ClassId.ShadowKnight or ClassId.Ranger or ClassId.Rogue or ClassId.Bard || mob.Profile.Has(MobSpecial.WarriorSkills);
        bool Skilled(int from, int cap, int divisor) => mob.Skill(from, cap) is > 0 and int skill && Roll((skill + 100) / divisor);
        if (cls == ClassId.Monk && Skilled(12, 210, 25) || cls == ClassId.Beastlord && Skilled(25, mob.Level > 50 ? 200 : 150, 25)) return "blocks";
        if (fighter && !ranged && Skilled(7, 225, 50)) return "parries";
        if (ripostes && (fighter || cls == ClassId.Monk) && Skilled(12, 225, 55)) return "ripostes";
        if (ripostes && cls == ClassId.Beastlord && Skilled(40, mob.Level > 50 ? 185 : 150, 55)) return "ripostes";
        if (Skilled(11, cls == ClassId.Monk ? 230 : 190, 45)) return "dodges";
        return null;
    }

    private bool IsBehind(CombatMob mob)
    {
        float dx = _playerX - mob.X, dz = _playerZ - mob.Z;
        return dx * MathF.Sin(mob.Yaw) + dz * MathF.Cos(mob.Yaw) < 0f;
    }

    // ------------------------------------------------------------------------------------------------ immunities and resists of mobs

    /// <summary>
    /// Whether the player's blows count as magical, by the emulator's rule: a magic weapon, or fists of a monk of
    /// level 30, or fists of a monk or bard in magic gloves.
    /// </summary>
    public bool WeaponIsMagical => IsMagicalIn(EquipSlot.MainHand);

    private bool IsMagicalIn(EquipSlot hand)
    {
        ItemDef? weapon = _player.GetEquippedItem(hand);
        // A shield, or boots for a kick, count by themselves.
        if (hand is EquipSlot.OffHand or EquipSlot.Feet && weapon is { IsWeapon: false, IsMagic: true }) return true;
        if (_player.HasMagicHands) return true;
        if (weapon is { IsWeapon: true } && (weapon.IsMagic || weapon.WeaponSkill != "Hand to Hand")) return weapon.IsMagic;
        if (_player.Class is ClassId.Monk or ClassId.Beastlord && _player.Level >= 30) return true;
        return _player.Class is ClassId.Monk or ClassId.Beastlord or ClassId.Bard && _player.GetEquippedItem(EquipSlot.Hands)?.IsMagic == true;
    }

    private bool IsImmuneToMelee(CombatMob mob, EquipSlot hand = EquipSlot.MainHand)
        => mob.Profile.Has(MobSpecial.MeleeImmune) || mob.IsShielded
           || mob.Profile.Has(MobSpecial.MagicWeaponOnly) && !IsMagicalIn(hand)
           || mob.Profile.Has(MobSpecial.BaneOnly) && !IsBaneOf(_player.GetEquippedItem(hand), mob);

    /// <summary>Bosses such as Emperor Ssraeshza feel only a weapon made against their kind. Spells hurt them all the same.</summary>
    private static bool IsBaneOf(ItemDef? weapon, CombatMob mob) => weapon is { Bane.Amount: > 0 } && IsBane(weapon, mob);

    /// <summary>Takes the parts a mob is immune to out of an effect. False when nothing is left.</summary>
    private bool TrimForImmunity(CombatMob mob, ActiveEffect effect, bool tells = true)
    {
        MobProfile p = mob.Profile;
        bool blocked = false;
        if (effect.IsStun && mob.ShrugsOffStuns) { effect.IsStun = false; blocked = true; }
        if (effect.IsMez && p.Has(MobSpecial.MezImmune)) { effect.IsMez = false; blocked = true; }
        if (effect.IsCharm && p.Has(MobSpecial.CharmImmune)) { effect.IsCharm = false; blocked = true; }
        if (effect.IsFear && p.Has(MobSpecial.FearImmune)) { effect.IsFear = false; blocked = true; }
        if (effect.IsLull && p.Has(MobSpecial.PacifyImmune)) { effect.IsLull = false; blocked = true; }
        if (effect.IsSnare && p.Has(MobSpecial.SnareImmune)) { effect.IsSnare = false; effect.SnarePct = 0f; if (effect.OnlySlowsFeet) effect.SlowPct = 0f; blocked = true; }
        if (effect.IsRoot && p.Has(MobSpecial.SnareImmune)) { effect.IsRoot = false; blocked = true; }
        if (!effect.OnlySlowsFeet && effect.SlowPct > 0f && p.Has(MobSpecial.SlowQuickens))
        {
            effect.HastePct = 100f - effect.SlowPct;
            effect.SlowPct = 0f;
            if (tells) Message?.Invoke($"{mob.Name} seems to grow faster!");
        }
        if (!effect.OnlySlowsFeet && effect.SlowPct > 0f && p.Has(MobSpecial.SlowImmune)) { effect.SlowPct = 0f; blocked = true; }
        if (!blocked) return true;
        if (tells) Message?.Invoke($"{mob.Name} is immune to that.");
        return effect.IsStun || effect.IsMez || effect.IsCharm || effect.IsFear || effect.IsLull || effect.IsRoot || effect.IsSilence || effect.SlowPct > 0f
            || effect.HpPerTick != 0 || effect.AcModifier != 0 || effect.StatModifiers.Count > 0 || effect.ResistModifiers.Count > 0;
    }

    /// <summary>A spell cast from afar at one of the great dragons does nothing at all, and does not even anger it.</summary>
    private bool TooFarForSpells(CombatMob mob, string spell)
    {
        if (!mob.Profile.Has(MobSpecial.NoSpellsFromAfar) || InMeleeRange(mob)) return false;
        Message?.Invoke($"{mob.Name} resisted your {spell}! It has to be cast from right beside it.");
        CombatText?.Invoke(mob, "Resist", 0);
        return true;
    }

    /// <summary>Percent of a player's spell that a mob takes.</summary>
    private int MobTakes(CombatMob mob, AbilityDef ability)
    {
        if (ability.Kind is not (AbilityKind.Spell or AbilityKind.Song)) return 100;
        if (TooFarForSpells(mob, ability.Name)) return 0;
        if (mob.Profile.Has(MobSpecial.MagicImmune) || mob.IsShielded)
        {
            Message?.Invoke($"{mob.Name} is immune to magic.");
            return 0;
        }
        if (mob.Profile.Resists.Count == 0) return 100;
        int strength = SpellStrength(ability.Resist, mob.Resist(ability.Resist), _player.Level, mob.Level, ability.HealMax > 0f ? -200 : 0,
            ability.DamageMax > 0f, targetIsPlayer: mob.IsDuelist);
        if (strength > 0) return strength;
        Anger(mob);
        Message?.Invoke($"{mob.Name} resisted your {ability.Name}!");
        CombatText?.Invoke(mob, "Resist", 0);
        return 0;
    }

    // ------------------------------------------------------------------------------------------------ helpers

    private bool Roll(int percent) => _rng.Next(100) < percent;
    private float DistanceToPlayer(CombatMob mob) => mob.DistanceTo(_playerX, _playerY, _playerZ);
    private PetState? PetGuards(CombatMob mob) => _pet is { IsAlive: true } && mob.AggroPet ? _pet : null;

    /// <summary>A combat message that only matters to someone close enough to notice.</summary>
    private void Near(CombatMob mob, string text)
    {
        CombatEngine audience = _world ?? this;
        if (audience.Overheard != null) { audience.Overheard(mob, text); return; }
        if (audience.DistanceToPlayer(mob) <= IdleCastMeters) audience.Message?.Invoke(text);
    }
}

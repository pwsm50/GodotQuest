using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>Runtime mob/NPC target used by CombatEngine. World actors adapt to this and mirror Hp back to their nodes.</summary>
public sealed partial class CombatMob
{
    public int Id { get; set; }
    public string DefId { get; set; } = "";
    public string Name { get; set; } = "";
    public int Level { get; set; } = 1;
    public int Hp { get; set; } = 20;
    public int MaxHp { get; set; } = 20;
    public int Ac { get; set; } = 10;
    public int DamageMin { get; set; } = 1;
    public int DamageMax { get; set; } = 4;
    public float AttackDelaySeconds { get; set; } = 2.5f;
    public bool IsNpc { get; set; }
    /// <summary>At home in a zone of the Planes of Power, where creatures aim better.</summary>
    public bool OfLatePlanes { get; set; }
    public bool IsAttackable { get; set; } = true;
    /// <summary>One of a city's guards, whom bard songs around the singer or a target leave out until there is a fight.</summary>
    public bool IsGuard { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    public float Yaw { get; set; }
    public int CoinReward { get; set; }
    public bool AggroPet { get; set; }
    /// <summary>Starts a fight with a player who comes close. Everything else waits to be attacked.</summary>
    public bool AttacksOnSight { get; set; }
    /// <summary>Regards the player threateningly, so each look at them nearby may start a fight.</summary>
    public bool Wary { get; set; }
    internal double NextWaryLook;
    /// <summary>Running away. It only hits back while cornered.</summary>
    public bool Fleeing { get; set; }
    public bool Cornered { get; set; }
    public string Abilities { get; set; } = "";
    public string Flags { get; set; } = "";
    /// <summary>Distance from the middle of the body to its edge. Large creatures reach, and can be reached, from farther out.</summary>
    public float BodyRadius { get; set; } = 0.4f;
    /// <summary>False when a guard made the kill, which gives no experience, loot or quest credit.</summary>
    public bool KillCredited { get; internal set; } = true;
    public bool IsFeignedTarget { get; set; }
    /// <summary>World position convenience wrapper used by callers that keep System.Numerics vectors.</summary>
    public Vector3 Position
    {
        get => new(X, Y, Z);
        set { X = value.X; Y = value.Y; Z = value.Z; }
    }
    /// <summary>Counts down while the mob waits between swings; the engine owns this.</summary>
    public float AttackTimer { get; set; }
    /// <summary>Counts down from the start of a swing to the moment it lands.</summary>
    internal float StrikeTimer { get; set; }
    public float EffectTickAccum { get; set; }
    public List<ActiveEffect> Effects { get; } = new();

    internal bool DebugUnkillable { get; set; }
    /// <summary>Its health does not fall below this, because something keeps it alive.</summary>
    internal int LeastHp { get; set; }
    /// <summary>A quest script has decided whether players can hurt it. Without a word from one its own nature counts.</summary>
    internal bool? Shield { get; set; }
    /// <summary>It only watches, until a script lets it fight.</summary>
    internal bool StaysOut => Shield ?? Profile.Has(MobSpecial.PlayerImmune) && Profile.Has(MobSpecial.NeverAttacks);
    internal bool IsShielded => Shield ?? Profile.Has(MobSpecial.PlayerImmune);
    public bool IsAlive => Hp > 0;
    public bool IsStunned => Effects.Any(e => e.IsStun);
    public bool IsMezzed => Effects.Any(e => e.IsMez);
    public bool IsFeared => Effects.Any(e => e.IsFear);
    public bool IsRooted => Effects.Any(e => e.IsRoot);
    public bool IsCharmed => Effects.Any(e => e.IsCharm);
    public bool IsLulled => Effects.Any(e => e.IsLull);
    public bool IsControlled => IsStunned || IsMezzed || IsFeared || IsBusy;
    /// <summary>It fights an empty skin, see CombatEngine.RaidGear.cs.</summary>
    internal bool IsBusy => Effects.Any(e => e.IsBusy);
    internal bool IsSpider { get; set; }
    internal bool IsBoss { get; set; }
    public float SlowPercent => Math.Clamp(Effects.Where(e => !e.OnlySlowsFeet).Select(e => e.SlowPct).DefaultIfEmpty().Max(), 0f, 85f);
    public float SnarePercent => Math.Clamp(Effects.Where(e => e.IsSnare).Select(e => e.FeetSlowPct).DefaultIfEmpty().Max(), 0f, 85f);
    /// <summary>Held in place, but a rooted mob can still swing at anything in reach.</summary>
    public bool CanMove => !IsControlled && !IsRooted && !IsCharmed;

    /// <summary>What blows are weakened by. A quarter of a spell's armor counts, of which <see cref="ActiveEffect.AcModifier"/> already is a third.</summary>
    public int Mitigation => IsDuelist ? Ac : Math.Max(1, Ac + Effects.Sum(e => e.AcModifier) * 3 / 4 + CarriedGear.Sum(Gifts, "AC"));

    public float DistanceTo(float x, float y, float z)
    {
        float dx = X - x, dy = Y - y, dz = Z - z;
        return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
    }
}

/// <summary>One place in the bard's song row, without a song for an empty Melody slot. Remaining is 0 for a song that is not on anyone.</summary>
public readonly record struct SongStatus(AbilityDef? Song, float Remaining, bool Singing);

/// <summary>
/// Deterministic tick-based classic EverQuest combat: melee auto-attack rounds, spells, bard songs,
/// buffs/debuffs/control effects, pets, skill-ups and kill XP. Pure C# so it runs headless in tests.
/// Values are classic-style approximations normalized for a single-player level 1-50 game.
/// </summary>
public sealed partial class CombatEngine
{
    public const float EffectTickSeconds = 6f;
    public const float SongDurationSeconds = 18f;
    public const float SongCastSeconds = 3f;
    public const float SongPulseSeconds = 6f;
    /// <summary>Arm and weapon reach. The target's body radius is added, see <see cref="MeleeRange"/>.</summary>
    public const float MeleeReachMeters = 3.0f;
    /// <summary>Half of the arc in front of the player in which melee attacks can land.</summary>
    public const float MeleeFacingDegrees = 60f;
    /// <summary>Auto attack is more forgiving than strikes, by feel: a wider arc, farther at creatures on the move, and a swing still starts shortly after losing either.</summary>
    private const float SwingFacingDegrees = 85f;
    private const float ChaseReachMeters = 1.5f;
    private const float SwingGraceSeconds = 0.4f;
    private const float SwingGraceMeters = 1.5f;
    private const float MovingMetersPerSecond = 0.5f;
    // The places of creatures do not change with every step.
    private const float MovingHoldSeconds = 0.3f;
    private const float OffHandLagSeconds = 0.35f;
    /// <summary>Time from the start of a swing until it lands, matched to the attack animations.</summary>
    public const float ImpactSeconds = 0.3f;
    /// <summary>For abilities that no spell stands behind.</summary>
    public const float SpellRangeMeters = 40f;
    public const float SongRangeMeters = 30f;
    public const float PbaERadiusMeters = 20f;
    /// <summary>How far from its owner a pet without a body fights.</summary>
    public const float PetRangeMeters = 80f;
    internal const float FeignDeathSeconds = 12f;

    private readonly CharacterState _player;
    private readonly Random _rng;
    private readonly List<CombatMob> _mobs = new();
    private readonly Dictionary<string, float> _cooldowns = new(StringComparer.OrdinalIgnoreCase);
    // How long each of them was when it began.
    private readonly Dictionary<string, float> _cooldownLengths = new(StringComparer.OrdinalIgnoreCase);
    public const int MelodySlotCount = 5;
    private readonly string[] _melody = Enumerable.Repeat("", MelodySlotCount).ToArray();

    private bool _autoAttack;
    private float _swingTimer;
    private CombatMob? _strikeTarget;
    private float _strikeTimer;
    // The off hand has its own rhythm, as in EverQuest.
    private float _offSwingTimer;
    private CombatMob? _offStrikeTarget;
    private float _offStrikeTimer;
    private float _swingGrace;
    private CombatMob? _watched;
    private float _watchedX, _watchedY, _watchedZ, _watchedMoving;
    private bool _engagedSinceArmed;
    private float _rangeWarning;
    private AbilityDef? _casting;
    private CombatMob? _castTarget;
    private float _castRemaining;
    private float _castTotal;
    private AbilityDef? _activeSong;
    private float _songPulseTimer;
    private bool _melodyEnabled;
    private bool _melodyCasting;
    private int _melodyIndex;
    private int _melodySlot;
    private readonly List<AbilityDef> _sungOrder = new();
    private float _melodyTimer;
    private PetState? _pet;
    private bool _feigned;
    private bool _deathHandled;
    private float _playerX, _playerY, _playerZ;
    private float? _playerYaw;
    private float _facingWarning;

    public CharacterState Player => _player;
    public CombatMob? Target { get; private set; }
    public IReadOnlyList<CombatMob> Mobs => _mobs;
    public PetState? Pet => _pet;
    internal Dictionary<string,float> SnapshotCooldowns() => new(_cooldowns);
    internal Dictionary<string,float> SnapshotCooldownLengths() => _cooldownLengths.Where(c => _cooldowns.ContainsKey(c.Key)).ToDictionary(c => c.Key, c => c.Value);

    internal void RestoreCompanionAndCooldowns(PetState? pet, Dictionary<string,float> cooldowns, Dictionary<string,float>? lengths = null)
    {
        _pet = pet is { IsAlive:true } ? pet : null;
        _cooldowns.Clear();
        foreach (var (ability,seconds) in cooldowns)
        {
            if (seconds <= 0) continue;
            BeginCooldown(ability, seconds);
            if (lengths?.GetValueOrDefault(ability) is { } length && length > seconds) _cooldownLengths[ability] = length;
        }
    }

    private void BeginCooldown(string timer, float seconds) => _cooldowns[timer] = _cooldownLengths[timer] = seconds;
    public bool IsAutoAttacking => _autoAttack;
    public bool IsCasting => _casting != null;
    public AbilityDef? ActiveCast => _casting;
    public float CastRemainingSeconds => _castRemaining;
    internal float CastTotal => _castTotal;
    public float CastProgress01 => _casting == null || _castTotal <= 0f ? 0f : Math.Clamp(1f - _castRemaining / _castTotal, 0f, 1f);
    public AbilityDef? ActiveSong => _activeSong;
    public string ActiveSongName => _activeSong?.Name ?? "";
    /// <summary>Song ids by slot, with an empty string for an empty slot.</summary>
    public IReadOnlyList<string> MelodySlots => _melody;
    public bool IsMelodyEnabled => _melodyEnabled;
    /// <summary>Counts how often Melody was started.</summary>
    internal int MelodyStarts { get; private set; }
    /// <summary>The songs that could be heard since Melody was started.</summary>
    internal HashSet<string> MelodyHeard { get; } = new();
    public bool IsFeigned => _feigned;
    private Guarded _coins;
    public int CoinsCopper { get => (int)_coins.Get("Coins"); private set => _coins.Set(value); }
    internal void WriteOverCoinsForTest(int copper) => _coins.WriteOver(copper);

    /// <summary>Adds coin (quest rewards, loot, debug).</summary>
    public void AddCoins(int copper)
    {
        if (copper > 0) CoinsCopper = (int)Math.Min(int.MaxValue, (long)CoinsCopper + copper);
    }

    /// <summary>Spends coin if the player has enough (used by guild spell merchants).</summary>
    public bool TrySpendCoins(int copper)
    {
        if (copper < 0 || CoinsCopper < copper) return false;
        CoinsCopper -= copper;
        return true;
    }
    /// <summary>Set by the movement controller so spells with a cast time fail if the caster runs (songs are exempt).</summary>
    public bool PlayerMoving { get; set; }
    public float PlayerX => _playerX;
    public float PlayerY => _playerY;
    public float PlayerZ => _playerZ;

    public event Action<CombatMob>? MobKilled;
    /// <summary>Chooses the player's target, who need not be an enemy, for a spell such as Alliance. Takes the range in EverQuest's units and says what is wrong, if anything.</summary>
    internal Func<float, string?>? FriendTarget;
    /// <summary>Such a spell has landed on that target: points of standing, and whether to say so.</summary>
    internal event Action<int, bool>? Befriended;
    public event Action? PlayerDied;
    /// <summary>The caster made this place their home.</summary>
    public event Action? PlayerBound;
    /// <summary>A resurrection was cast.</summary>
    public event Action<AbilityDef>? CorpseRaised;
    public event Action<string>? Message;
    public event Action<CombatMob, int>? DamageDealt;
    public event Action<CombatMob?,string,int>? CombatText;
    public event Action<AbilityDef,CombatMob?,bool>? VisualEffect;
    /// <summary>Something strikes everything around this character: what, how many meters far, and whether it is only a song that goes on.</summary>
    internal event Action<AbilityDef, float, bool>? AreaStruck;
    public event Action<CombatMob>? MobSwung;
    public event Action<CombatMob>? PlayerSwung;
    /// <summary>The player's weapon reached the target. The skill id says what kind of weapon, the flag whether it hit.</summary>
    public event Action<CombatMob, string, bool>? PlayerStruck;
    public event Action<CombatMob, int>? DamageReceived;
    public event Action<AbilityDef>? AbilityCast;
    /// <summary>Asked before an ability starts. A returned message stops it, and its reuse time does not begin.</summary>
    internal Func<AbilityDef, string?>? Hindrance;
    public event Action<string>? AbilityLearned;
    public event Action<string, int>? SkillRaised;
    public event Action<long>? XpGained;

    public CombatEngine(CharacterState player, int? randomSeed = null)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
        player.Alternate.PointGained += () => Message?.Invoke($"You have gained an ability point! You now have {player.Alternate.Unspent}.");
        _rng = randomSeed.HasValue ? new Random(randomSeed.Value) : new Random();
        SkillDatabase.EnsureInitialSkills(_player);
        _player.Died += OnCharacterDied;
        _player.BuffPushedOut += buff => Message?.Invoke($"{buff.Name} fades.");
    }

    // ------------------------------------------------------------------------------------------------ setup / state

    public void SetPlayerPosition(float x, float y, float z) { _playerX = x; _playerY = y; _playerZ = z; }

    /// <summary>Heading in radians, forward = (sin yaw, 0, cos yaw). Without one, facing is not checked.</summary>
    public void SetPlayerFacing(float? yaw) => _playerYaw = yaw;

    public void AddMob(CombatMob mob)
    {
        if (mob == null || _mobs.Any(m => ReferenceEquals(m, mob) || m.Id == mob.Id)) return;
        if (mob.MaxHp <= 0) mob.MaxHp = Math.Max(1, mob.Hp);
        if (mob.Hp <= 0) mob.Hp = mob.MaxHp;
        _mobs.Add(mob);
    }

    public bool RemoveMob(int id)
    {
        int index = _mobs.FindIndex(m => m.Id == id);
        if (index < 0) return false;
        CombatMob mob = _mobs[index];
        if (ReferenceEquals(Target, mob)) SetTarget(null);
        if (ReferenceEquals(_pet?.Target, mob) && _pet != null) _pet.Target = null;
        if (ReferenceEquals(_castTarget, mob)) _castTarget = null;
        if (ReferenceEquals(_strikeTarget, mob)) _strikeTarget = null;
        if (ReferenceEquals(_offStrikeTarget, mob)) _offStrikeTarget = null;
        _mobs.RemoveAt(index);
        return true;
    }

    public void ClearMobs()
    {
        SetTarget(null);
        // A pet of the owner's own comes along, but not a creature of the place.
        if (_pet?.Creature != null) LosePet();
        else if (_pet != null) { _pet.Target = null; _pet.Vanish(); }
        _mobs.Clear();
        StopAutoAttack();
    }

    public void SetTarget(CombatMob? mob)
    {
        if (mob != null && !mob.IsAlive) mob = null;
        Target = mob;
        if (mob != null)
        {
            AddMob(mob);
            if (mob.AttackTimer <= 0f) mob.AttackTimer = 0.8f;
        }
    }

    /// <summary>Alias for TryUseAbility; both instant abilities and cast-time spells/songs are supported.</summary>
    public bool TryCast(string abilityId, CombatMob? target = null) => TryUseAbility(abilityId, target);

    /// <summary>Casts a helpful spell on a friend.</summary>
    internal bool TryCast(string abilityId, CombatEngine ally) => TryUseAbility(abilityId, null, ally);

    public void CommandPetAttack(CombatMob? mob = null)
    {
        if (_pet is { IsAlive: true }) OrderPet(PetCommand.Attack, mob);
    }

    public void CommandPetFollow()
    {
        if (_pet != null) CallOff(_pet);
    }

    public void DismissPet() => LosePet();

    /// <summary>Ends whatever the character could only do while they had every ability.</summary>
    internal void DropUnlearned()
    {
        bool Lost(AbilityDef? a) => a != null && !_player.CanUse(a);
        if (Lost(_activeSong) || Lost(_casting) && _casting!.Kind == AbilityKind.Song || _melody.Any(id => Lost(AbilityDatabase.Get(id)))) StopSong();
        if (Lost(_casting)) InterruptCast("");
        if (_pet is { Creature: null, IsFromItem: false } && !AbilityDatabase.All.Any(a => a.PetTemplateId == _pet.TemplateId && _player.CanUse(a))) DismissPet();
        foreach (var effect in _player.ActiveEffects.Where(e => !e.IsDebuff).ToArray())
            if (AbilityDatabase.ForEffect(effect.Id) is { } source && !_player.HasLearned(source.Id)) _player.RemoveEffect(effect.Id);
    }

    public bool HasActiveSong => _activeSong != null;
    public bool IsSongCasting => _casting?.Kind == AbilityKind.Song;

    // ------------------------------------------------------------------------------------------------ cooldowns / queries

    public float GetCooldownRemaining(string abilityId)
        => !string.IsNullOrWhiteSpace(abilityId) && _cooldowns.TryGetValue(TimerOf(abilityId), out float value) ? Math.Max(0f, value) : 0f;

    /// <summary>How much of the wait is still ahead: 1 when it begins, 0 when the ability is ready.</summary>
    internal float GetCooldownShare(string abilityId)
        => GetCooldownRemaining(abilityId) is > 0f and var left ? Math.Clamp(left / _cooldownLengths.GetValueOrDefault(TimerOf(abilityId), left), 0f, 1f) : 0f;

    private static string TimerOf(string abilityId) => AbilityDatabase.Get(abilityId) is { } ability ? TimerOf(ability) : abilityId;

    public bool IsAbilityReady(string abilityId, out string reason)
    {
        reason = "";
        AbilityDef? ability = AbilityDatabase.Get(abilityId);
        if (ability == null) { reason = "Unknown ability."; return false; }
        if (!_player.KnowsAbility(ability.Id)) { reason = "Not learned."; return false; }
        if (AlternateAbilities.For(ability, _player) is not { } ranked) { reason = "Not bought, or its expansion is closed."; return false; }
        ability = ranked;
        if (!_player.IsAlive) { reason = "You are dead."; return false; }
        if (_player.IsHelpless) { reason = "You cannot act."; return false; }
        if (ability.Kind is AbilityKind.Spell or AbilityKind.Song && _player.IsSilenced) { reason = "You are silenced."; return false; }
        if (GetCooldownRemaining(ability.Id) > 0f) { reason = $"Reuse in {Math.Ceiling(GetCooldownRemaining(ability.Id))}s."; return false; }
        if (_player.Mana < _player.ManaFor(ability)) { reason = "Not enough mana."; return false; }
        if (_casting != null && ability.Kind != AbilityKind.Song && ability.Kind != AbilityKind.Ability)
        {
            reason = "Already casting.";
            return false;
        }
        if ((WhyNoSpell(ability, Target) ?? WhyNoStrike(ability, Target) ?? WhyNoReagents(ability)) is { } hindrance) { reason = hindrance; return false; }
        if (NeedsEnemy(ability, Target))
        {
            CombatMob? target = Target;
            if (target == null || !target.IsAlive) { reason = "No valid target."; return false; }
            if (!InRange(ability, target)) { reason = "Target is too far away."; return false; }
            if (IsMelee(ability) && !IsFacing(target)) { reason = "You must face your target."; return false; }
            if (NeedsSight(ability) && !StillSees(target)) { reason = FacingMessage; return false; }
        }
        return true;
    }

    public IReadOnlyList<AbilityDef> GetKnownAbilities()
        => _player.KnownAbilityIds.Select(AbilityDatabase.Get).Where(a => a != null).Select(a => a!).OrderBy(a => a.Level).ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase).ToList();

    // ------------------------------------------------------------------------------------------------ ability use

    public bool TryUseAbility(string abilityId, CombatMob? target = null) => TryUseAbility(abilityId, target, AllyTarget);

    private bool TryUseAbility(string abilityId, CombatMob? target, CombatEngine? ally)
    {
        AbilityDef? ability = AbilityDatabase.Get(abilityId);
        if (ability == null) return false;
        if (!_player.KnowsAbility(ability.Id)) { Message?.Invoke($"You have not learned {ability.Name}."); return false; }
        if (AlternateAbilities.For(ability, _player) is not { } ranked) { Message?.Invoke($"You cannot use {ability.Name} now."); return false; }
        ability = ranked;
        if (!_player.IsAlive) return false;
        if (ability.Id == "bard_melody") return ToggleMelody();
        if (_player.IsHelpless) { Message?.Invoke("You cannot act."); return false; }
        if (_player.IsInvulnerable) { Message?.Invoke(InvulnerableMessage); return false; }
        if (_player.IsSpider && ability.Kind == AbilityKind.Spell) { Message?.Invoke("A spider cannot cast spells."); return false; }
        StopFeigning();
        if (ability.Kind is AbilityKind.Spell or AbilityKind.Song && _player.IsSilenced) { Message?.Invoke("You are silenced."); return false; }
        if (_casting != null && ability.Kind == AbilityKind.Spell) { Message?.Invoke("You are already casting."); return false; }
        if (_casting != null && ability.Kind == AbilityKind.Song && _casting.Kind == AbilityKind.Spell) { Message?.Invoke("You are already casting."); return false; }

        if (NeedsEnemy(ability, target ?? Target))
        {
            if (target != null) SetTarget(target);
            CombatMob? resolved = target ?? Target;
            if (resolved == null || !resolved.IsAlive) { Message?.Invoke("You have no valid target."); return false; }
            SetTarget(resolved);
            if (!InRange(ability, resolved)) { Message?.Invoke("Your target is too far away."); return false; }
            if (IsMelee(ability) && !IsFacing(resolved) || NeedsSight(ability) && !Sees(resolved)) { Message?.Invoke(FacingMessage); return false; }
        }

        if ((WhyNoSpell(ability, target ?? Target) ?? WhyNoStrike(ability, target ?? Target) ?? WhyNoReagents(ability)) is { } hindrance) { Message?.Invoke(hindrance); return false; }
        if (ability.LendsGoodwill && FriendTarget?.Invoke(ability.IsSong ? 100f : 200f) is { } unfriendly) { Message?.Invoke(unfriendly); return false; }
        if (ability.TargetType != AbilityTarget.SingleAlly || ally is not { _player.IsAlive: true }) ally = null;
        else if (DistanceToHelped(ally) is var far && far > ReachOf(ability) && far > Farther(ability, ReachOf(ability))) { Message?.Invoke("Your target is too far away."); return false; }
        else if (ally != this && !(AllyPet && ally == AllyTarget) && Overpowers(ability, ally._player.Level)) { Message?.Invoke("Your spell is too powerful for your intended target."); return false; }

        // No message: the hotbar shows the wait.
        if (GetCooldownRemaining(ability.Id) > 0f) return false;

        if (PlayerSitting && ability.Kind != AbilityKind.Ability)
        {
            Message?.Invoke(MustStand);
            return false;
        }

        if ((WhyUntaught(ability) ?? WhyNoSkill(ability, ally) ?? Hindrance?.Invoke(ability)) is { } obstacle) { Message?.Invoke(obstacle); return false; }

        int manaCost = _player.ManaFor(ability);
        if (manaCost > 0 && _player.Mana < manaCost)
        {
            Message?.Invoke("Insufficient mana.");
            return false;
        }

        // A song the player starts by hand takes over from Melody.
        if (ability.Kind == AbilityKind.Song && _melodyEnabled && !_melodyCasting)
        {
            _melodyEnabled = false;
            Message?.Invoke("Your melody ends.");
        }

        if (!ability.HasFlag(ClassSkills.Quiet))
        {
            if (IsBandaging) InterruptCast(BandageBroken);
            BreakInvisibility(ability);
            if (ability.Kind != AbilityKind.Ability || ability.HasFlag(ClassSkills.StealFlag)) StopSneaking();
        }

        // Fizzle is rolled when the cast starts (docs/reference/classes-leveling.md). Spells burn half mana on a fizzle;
        // bard songs simply miss a note and cost nothing.
        if (ability.Kind is AbilityKind.Spell or AbilityKind.Song && !_player.IsEffortless && !_player.IsBorrowed(ability) && !NeverFizzles(ability))
        {
            string castingSkill = SkillDatabase.CastingSkillFor(ability, _player);
            float fizzle = SkillDatabase.FizzleChance(castingSkill, _player, ability.Level);
            if (_rng.NextDouble() < fizzle)
            {
                if (ability.Kind == AbilityKind.Spell)
                {
                    if (manaCost > 0)
                    {
                        _player.SpendMana(manaCost);
                        _player.RestoreMana(manaCost / 2);
                    }
                    Message?.Invoke($"{ability.Name} fizzles!{(Training.Untaught(_player, castingSkill) is { } hint ? " " + hint : "")}");
                }
                else
                {
                    Message?.Invoke($"{_player.Name} misses a note.");
                }
                BeginCooldown(ability.Id, ability.Kind == AbilityKind.Spell ? 1.2f : 0.8f);
                return false;
            }
        }

        if (manaCost > 0) manaCost = Math.Max(1, manaCost - manaCost * Focus(LessMana, ability) / 100);
        if (manaCost > 0) manaCost = Math.Max(1, manaCost - manaCost * SkillDatabase.ManaSaved(_player, ability) / 100);
        if (_massBuff && IsGroupBuff(ability)) manaCost = _player.IsBorrowed(ability) ? Math.Min(manaCost * 2, _player.MaxMana) : manaCost * 2;
        if (manaCost > 0 && !_player.SpendMana(manaCost))
        {
            Message?.Invoke("Insufficient mana.");
            return false;
        }

        if (ability.Kind == AbilityKind.Song)
        {
            // Twisting: a new song replaces the current song's pulse; an in-progress song cast is cancelled.
            if (_casting != null && _casting.Kind == AbilityKind.Song) { _casting = null; _castTarget = null; _castRemaining = 0f; }
            _activeSong = null;
            _songPulseTimer = 0f;
        }

        // A kick or a taunt goes off beside a spell that is still being cast, and leaves that spell its own target.
        var running = (Ally: _castAlly, OnPet: _castOnPet);
        _castAlly = ally;
        _castOnPet = AllyPet && ally != null && ally == AllyTarget;
        if (ability.CastTimeSeconds > 0.001f && (ability.Kind != AbilityKind.Ability || ability.IsClassSkill))
        {
            _casting = ability;
            _castTarget = target ?? Target;
            _castTotal = _castRemaining = ability.CastTimeSeconds * (1f - Math.Clamp(Focus(FasterCast, ability), 0, 50) / 100f);
            VisualEffect?.Invoke(ability,null,true);
            return true;
        }

        // Instant ability / spell.
        UseReagents(ability);
        ExecuteAbility(ability, target ?? Target, pulse: false);
        StartCooldown(ability);
        AbilityCast?.Invoke(ability);
        RollAbilitySkillUp(ability);
        if (_casting == null) _castTarget = null;
        else (_castAlly, _castOnPet) = running;
        return true;
    }

    private void ExecuteAbility(AbilityDef ability, CombatMob? target, bool pulse)
    {
        float songPower = 1f;
        if (ability.Kind == AbilityKind.Song)
        {
            songPower = SongPower(ability);
        }
        if (ability.IsAlternate && !pulse && UseAlternate(ability, target)) return;
        if (ability.Kind == AbilityKind.Ability && UseMeleeAbility(ability, target)) return;

        if (UseClassSkill(ability, target))
        {
            VisualEffect?.Invoke(ability, null, false);
            return;
        }

        if (ability.Spell != null)
        {
            if (ability.IsSpell) _spellHate = Math.Max(0f, 1f + (_player.Alternate.Value(AaEffect.SpellHate) + Focus(MoreHate, ability)) / 100f);
            CastClassSpell(ability, target, songPower, pulse);
            _spellHate = 1f;
            SpendPreparation(ability);
            return;
        }

        if (ability.IsPetSummon && !pulse)
        {
            SummonPet(ability);
        }

        if (!pulse)
        {
            if (ability.HasFlag("taunt"))
            {
                if (target != null && target.IsAlive)
                    Taunt(target);
            }
            if (ability.HasFlag("travel"))
            {
                VisualEffect?.Invoke(ability, null, false);
                if (ability.Destination is { } place) PlayerTeleported?.Invoke(place);
                else PlayerGated?.Invoke();
                return;
            }
            if (ability.HasFlag("bind")) { VisualEffect?.Invoke(ability, null, false); PlayerBound?.Invoke(); return; }
            if (ability.HasFlag("resurrect")) { VisualEffect?.Invoke(ability, null, false); CorpseRaised?.Invoke(ability); return; }
            if (ability.HasFlag("feign"))
            {
                DoFeignDeath();
            }
        }

        if (ability.LendsGoodwill)
        {
            // A song follows the singer's target. A spell stays with whoever it was begun on.
            if (!pulse || FriendTarget?.Invoke(100f) == null) Befriended?.Invoke(ability.GoodwillAt(_player.Level), !pulse);
            if (!pulse) VisualEffect?.Invoke(ability, null, false);
            return;
        }

        bool enemyTargeted = ability.TargetType is AbilityTarget.SingleEnemy or AbilityTarget.PBAE;

        if (!pulse && ability.IsInstant) VisualEffect?.Invoke(ability,null,true);
        if (ability.TargetType == AbilityTarget.PBAE)
        {
            VisualEffect?.Invoke(ability,null,false);
            AreaStruck?.Invoke(ability, PbaERadiusMeters, pulse);
            foreach (var hit in MobsInPbaERange()) VisualEffect?.Invoke(ability,hit,false);
        }
        else VisualEffect?.Invoke(ability,enemyTargeted ? target : null,false);

        // Direct heals (self/ally/group).
        if (!pulse && !enemyTargeted && ability.HealMax > 0f)
        {
            int heal = RollRange(ability.HealMin, ability.HealMax);
            heal += heal * Focus(MoreHealing, ability) / 100;
            foreach (CombatEngine friend in Friends(ability)) HealFriend(friend, ability, heal);
        }

        if (!pulse && enemyTargeted)
        {
            // Direct damage.
            if (ability.DamageMax > 0f)
            {
                int direct = (int)MathF.Round(RollRange(ability.DamageMin, ability.DamageMax) * songPower);
                direct = Fury(direct, null, ability, direct * Focus(MoreDamage, ability) / 100);
                if (ability.TargetType == AbilityTarget.SingleEnemy)
                {
                    if (target != null && target.IsAlive)
                    {
                        int applied = ApplyResist(target, direct, ability);
                        if (applied <= 0) return;
                        DamageMob(target, applied, ability.Name, jolts: !ability.HasFlag("root"));
                        // Lifetap heal.
                        if (ability.HealMax > 0f)
                        {
                            int heal = RollRange(ability.HealMin, ability.HealMax);
                            heal = ApplyHealing(heal, ability.Name);
                        }
                    }
                }
                else
                {
                    foreach (CombatMob mob in MobsInPbaERange())
                    {
                        int applied = ApplyResist(mob, direct, ability);
                        DamageMob(mob, applied, ability.Name, jolts: !ability.HasFlag("root"));
                    }
                }
            }
            else if (ability.HealMax > 0f && target != null && target.IsAlive)
            {
                // Pure lifetap (no damage roll defined falls back to heal roll).
                int heal = RollRange(ability.HealMin, ability.HealMax);
                heal = ApplyHealing(heal, ability.Name);
            }
        }

        if (HasEffectPayload(ability))
        {
            ActiveEffect effect = BuildEffect(ability, songPower);
            effect.DurationSeconds = effect.RemainingSeconds = effect.DurationSeconds * (1f + Focus(LongerSpell, ability) / 100f);
            if (effect.HpPerTick < 0) effect.HpPerTick += effect.HpPerTick * Focus(MoreDamage, ability) / 100;
            if (enemyTargeted)
            {
                if (ability.TargetType == AbilityTarget.SingleEnemy)
                {
                    if (target != null && target.IsAlive && (ability.DamageMax > 0f || MobTakes(target, ability) > 0)) ApplyEffectToMob(target, effect, ability);
                }
                else
                {
                    foreach (CombatMob mob in MobsInPbaERange())
                        if (MobTakes(mob, ability) > 0) ApplyEffectToMob(mob, effect, ability);
                }
            }
            else
            {
                foreach (CombatEngine friend in Friends(ability)) StrengthenFriend(friend, ability, effect);
            }
        }
    }

    /// <param name="source">What the chat calls it. Empty when another line tells of it.</param>
    /// <param name="always">Tells of it even when nothing was left to heal.</param>
    private int ApplyHealing(int amount, string source, bool always = false)
    {
        int before = _player.Hp;
        _player.Heal(amount);
        int actual = _player.Hp - before;
        Show(null, "Heal", actual, actual > 0 || always ? source : "");
        return actual;
    }

    private static bool HasEffectPayload(AbilityDef a)
        => a.DurationSeconds > 0f || a.StatModifiers.Count > 0 || a.ResistModifiers.Count > 0 || a.AcModifier != 0 ||
           a.HpPerTick != 0 || a.ManaPerTick != 0 || a.RunSpeedPct != 0f || a.HastePct != 0f || a.SlowPct != 0f ||
           a.HasFlag("root") || a.HasFlag("mez") || a.HasFlag("stun") || a.HasFlag("silence") || a.HasFlag("charm") || a.HasFlag("fear") || a.HasFlag("lull");

    internal static ActiveEffect BuildEffect(AbilityDef a, float power = 1f)
    {
        float duration = a.DurationSeconds > 0f ? a.DurationSeconds : 0f;
        if (a.Kind == AbilityKind.Song && duration <= 0f) duration = SongDurationSeconds;
        float p = MathF.Max(0.1f, power);
        int scaledHpTick = a.HpPerTick == 0 ? 0 : (int)MathF.Round(a.HpPerTick * (a.HpPerTick < 0 ? p : 1f));
        return new ActiveEffect
        {
            Id = a.Kind == AbilityKind.Song ? "song:" + a.Id : a.Id,
            Name = a.Name,
            Source = a.Kind == AbilityKind.Song ? "Bard song" : (a.Kind == AbilityKind.Spell ? "Spell" : "Ability"),
            IsDebuff = a.IsDebuff || a.TargetsEnemy,
            DurationSeconds = duration,
            RemainingSeconds = duration,
            StatModifiers = new Dictionary<StatId, int>(a.StatModifiers),
            ResistModifiers = new Dictionary<string, int>(a.ResistModifiers, StringComparer.OrdinalIgnoreCase),
            AcModifier = a.AcModifier,
            HpPerTick = scaledHpTick,
            ManaPerTick = a.ManaPerTick,
            RunSpeedPct = a.RunSpeedPct == 0f ? 0f : MathF.Min(150f, a.RunSpeedPct * p),
            HastePct = a.HastePct == 0f ? 0f : MathF.Min(100f, a.HastePct * p),
            SlowPct = a.SlowPct == 0f ? 0f : MathF.Min(80f, a.SlowPct * p),
            IsSnare = a.HasFlag("snare"),
            IsRoot = a.HasFlag("root"),
            IsMez = a.HasFlag("mez"),
            IsStun = a.HasFlag("stun"),
            IsSilence = a.HasFlag("silence"),
            IsCharm = a.HasFlag("charm"),
            IsLull = a.HasFlag("lull"),
            IsFear = a.HasFlag("fear"),
            OnlySlowsFeet = a.HasFlag("snare"),
            IconGlyph = string.IsNullOrEmpty(a.Name) ? "*" : a.Name.Substring(0, 1).ToUpperInvariant(),
        };
    }

    private void ApplyEffectToMob(CombatMob mob, ActiveEffect effect, AbilityDef ability)
    {
        ActiveEffect copy = effect.Clone();
        if (!TrimForImmunity(mob, copy)) { Anger(mob); return; }
        copy.IsDebuff = true;
        copy.Caster = this;
        if (!PlaceOn(mob, copy)) Message?.Invoke(NoHold);
        else if (copy.IsCharm) { BeginCharm(mob); return; }
        if (!copy.IsLull) Anger(mob, EffectThreat(copy));
    }

    private IEnumerable<CombatMob> MobsInPbaERange()
    {
        foreach (CombatMob mob in _mobs)
        {
            if (!mob.IsAlive) continue;
            if (mob.DistanceTo(_playerX, _playerY, _playerZ) <= PbaERadiusMeters + 0.5f && Sees(mob)) yield return mob;
        }
    }

    private int ApplyResist(CombatMob mob, int damage, AbilityDef ability)
    {
        if (damage <= 0) return 0;
        // The mob's own resistance comes first, then the level difference nudges what is left.
        damage = damage * MobTakes(mob, ability) / 100;
        if (damage <= 0) return 0;
        float scale = 1f + Math.Clamp((_player.Level - mob.Level) * 0.015f, -0.15f, 0.15f);
        return Math.Max(1, (int)MathF.Round(damage * scale));
    }

    // ------------------------------------------------------------------------------------------------ casting

    private void CompleteCast()
    {
        AbilityDef? ability = _casting;
        CombatMob? target = _castTarget;
        _casting = null;
        _castTarget = null;
        _castRemaining = 0f;
        _castTotal = 0f;
        if (ability == null || !_player.IsAlive) return;
        if (ReferenceEquals(ability, _itemLook)) { FinishItemCast(target); return; }

        if (NeedsEnemy(ability, target) && (target == null || !target.IsAlive))
        {
            Message?.Invoke($"{ability.Name} has no target.");
            if (ability.Kind == AbilityKind.Song && _melodyEnabled) _melodyTimer = 0.5f;
            return;
        }

        // They may have been given away since the cast began.
        if (WhyNoReagents(ability) is { } missing) { Message?.Invoke(missing); return; }
        UseReagents(ability);
        ExecuteAbility(ability, target ?? Target, pulse: false);
        StartCooldown(ability);
        AbilityCast?.Invoke(ability);
        RollAbilitySkillUp(ability);

        if (ability.Kind == AbilityKind.Song)
        {
            _activeSong = ability;
            _songPulseTimer = SongPulseSeconds;
            _melodyTimer = _melodyEnabled ? 0.25f : 0f;
        }
    }

    private void PulseActiveSong()
    {
        AbilityDef? song = _activeSong;
        if (song == null || !_player.IsAlive) return;
        if (_player.IsStunned || _player.IsMezzed || _player.IsSilenced) return;
        // It goes on, but does not reach a creature that is far away or behind a wall.
        if (NeedsEnemy(song, Target) && Target is { IsAlive: true } listener && (!InRange(song, listener) || NeedsSight(song) && !Sees(listener))) return;
        ExecuteAbility(song, Target, pulse: true);
        RollAbilitySkillUp(song);
    }

    /// <summary>Breaks off the current spell without a word.</summary>
    internal void CancelCast() => InterruptCast("");

    private void InterruptCast(string why)
    {
        if (_casting == null) return;
        _casting = null;
        _castTarget = null;
        _castRemaining = 0f;
        _castTotal = 0f;
        if (!string.IsNullOrWhiteSpace(why)) Message?.Invoke(why);
        if (_melodyEnabled) _melodyTimer = 1.0f;
    }

    private void OnPlayerDamagedDuringCast()
    {
        StopSneaking();
        if (_casting == null) return;
        if (IsBandaging) { InterruptCast(BandageBroken); return; }
        if (_casting.Kind == AbilityKind.Ability) return;
        // Those whose class has no channeling could never finish a borrowed spell in a fight.
        if (_player.IsEffortless || _player.IsBorrowed(_casting) && SkillDatabase.GetCap(_player, SkillDatabase.Channeling) <= 0) return;
        if (_casting.Kind == AbilityKind.Song) return; // songs are not interrupted by damage (docs/reference/classes-leveling.md)
        float keep = SkillDatabase.ChannelingKeepChance(_player) * (1f + _player.Alternate.Value(AaEffect.Channeling) / 100f);
        if (_rng.NextDouble() < keep)
        {
            _regained = true;
            Message?.Invoke($"{_player.Name} keeps concentration.");
            return;
        }
        InterruptCast($"{_player.Name}'s spell is interrupted!");
    }

    private void RollAbilitySkillUp(AbilityDef ability)
    {
        // Strikes and shots practice their skill with the blow itself.
        if (_player.IsEffortless || _player.IsBorrowed(ability) || ability.IsAlternate || ability.HasFlag(ClassSkills.ZoneFlag) || ability.HasFlag(StrikeFlag) || ability.HasFlag(RangedFlag) || ability.HasFlag(HealingFlag)) return;
        if (ability.Kind == AbilityKind.Song) RollSkillUp(SkillDatabase.CastingSkillFor(ability, _player));
        else if (ability.Kind == AbilityKind.Spell)
        {
            string school = SkillDatabase.CastingSkillFor(ability);
            RollSkillUp(school);
            if (SkillDatabase.SpecializationFor(school) is { } special) RollSkillUp(special);
            // Those who keep a spell together under blows learn the most from it.
            RollSkillUp(SkillDatabase.Channeling, success: _regained, harder: _regained ? 0 : 2);
            _regained = false;
        }
        else if (!string.IsNullOrWhiteSpace(ability.SkillId) && SkillDatabase.IsKnownSkill(ability.SkillId))
            RollSkillUp(ability.SkillId);
    }

    /// <summary>One chance to get better at something done outside of a fight.</summary>
    internal void Practice(string skillId, bool success = true) => RollSkillUp(skillId, success: success);

    /// <summary>The spell being cast survived a blow.</summary>
    private bool _regained;

    /// <summary>A skill of the body that nobody has taught this character yet. Spells of an untaught school still work, badly.</summary>
    private string? WhyUntaught(AbilityDef ability)
        => ability.Kind == AbilityKind.Ability && !ability.IsAlternate ? Training.Untaught(_player, ability.SkillId) : null;

    /// <param name="against">Weaklings and other players teach nothing.</param>
    private void RollSkillUp(string skillId, CombatMob? against = null, bool success = true, int harder = 0)
    {
        if (against != null && (against.IsDuelist || Experience.Con(_player.Level, against.Level) == ConColor.Gray)) return;
        if (SkillDatabase.TrySkillUp(_player, skillId, _rng, success, harder))
            SkillRaised?.Invoke(skillId, _player.GetSkill(skillId));
    }

    // ------------------------------------------------------------------------------------------------ pets

    private void SummonPet(AbilityDef ability)
    {
        if (ClassSpells.Pet(ability.PetTemplateId) is not { } creature) return;
        if (_pet is { IsAlive: true }) { Message?.Invoke(OnePet); return; }
        SummonCreature(ability.PetTemplateId, ability.PetTemplateId[ClassSpells.PetPrefix.Length..], creature);
    }

    // ------------------------------------------------------------------------------------------------ auto attack + melee

    public bool StartAutoAttack()
    {
        if (!_player.IsAlive) return false;
        if (Target == null || !Target.IsAlive) { Message?.Invoke("You have no target."); return false; }
        if (_player.IsHelpless) { Message?.Invoke("You cannot act."); return false; }
        StopFeigning();
        StandUp();
        // Attack can be armed from any distance. The first swing starts the fight.
        _autoAttack = true;
        _engagedSinceArmed = false;
        _rangeWarning = 3f;
        if (!InSwingRange(Target)) Message?.Invoke("Your target is too far away, get closer!");
        return true;
    }

    public void StopAutoAttack()
    {
        _autoAttack = false;
        _swingGrace = 0f;
        _strikeTarget = _offStrikeTarget = null;
    }

    private const string FacingMessage = "You cannot see your target.";

    public static float MeleeRange(CombatMob mob) => MeleeReachMeters + mob.BodyRadius;

    private bool InMeleeRange(CombatMob mob) => mob.DistanceTo(_playerX, _playerY, _playerZ) <= MeleeRange(mob);

    public bool IsFacing(CombatMob mob) => IsFacing(mob, MeleeFacingDegrees);

    private bool IsFacing(CombatMob mob, float degrees)
    {
        if (_playerYaw is not { } yaw) return true;
        float dx = mob.X - _playerX, dz = mob.Z - _playerZ;
        float distance = MathF.Sqrt(dx * dx + dz * dz);
        // Standing on top of each other there is no meaningful direction.
        if (distance < 0.35f) return true;
        return (dx * MathF.Sin(yaw) + dz * MathF.Cos(yaw)) / distance >= MathF.Cos(degrees * MathF.PI / 180f);
    }

    /// <summary>Kicks, bashes, backstabs and other weapon skills. Taunt and spells reach farther.</summary>
    private static bool IsMelee(AbilityDef a)
        => a.Kind == AbilityKind.Ability && a.TargetType == AbilityTarget.SingleEnemy && !a.HasFlag("taunt") && !a.HasFlag(RangedFlag) && !a.IsAlternate;

    private float GetWeaponDelaySeconds(EquipSlot hand = EquipSlot.MainHand)
    {
        ItemDef? weapon = _player.GetEquippedItem(hand);
        float delay = weapon != null && weapon.IsWeapon && weapon.WeaponDelay > 0 ? weapon.WeaponDelay / 10f : FistDelaySeconds;
        float haste = Math.Clamp(_player.HastePct, -50f, 150f);
        delay = delay / (1f + haste / 100f) - delay * (ActiveDiscipline?.Quicker ?? 0) / 100f;
        return Math.Clamp(delay, 0.5f, 10f);
    }

    internal bool HasEngagedEnemy()
    {
        if (Foe is { IsAlive: true } || HasEngagedRival()) return true;
        foreach (var enemy in _mobs)
            if (enemy.IsAlive && enemy.Aggroed && !enemy.IsCharmed && TakesPart(enemy)) return true;
        return false;
    }

    // Against other players and their pets the plain rules hold.
    private static bool IsPlayers(CombatMob mob) => mob.IsDuelist || mob.IsRival;

    /// <summary>How far auto attack reaches: farther at creatures on the move, so that a chase does not cost swings.</summary>
    private float SwingRange(CombatMob mob)
        => MeleeRange(mob) + (mob == _watched && _watchedMoving > 0f && !IsPlayers(mob) ? ChaseReachMeters : 0f);

    private bool InSwingRange(CombatMob mob) => DistanceToPlayer(mob) <= SwingRange(mob);

    /// <summary>Notices whether the target is on the move, from the places it is shown at. That also works for the creatures of a server.</summary>
    private void WatchTarget(float dt)
    {
        if (Target != _watched)
        {
            _watched = Target;
            _watchedMoving = _swingGrace = 0f;
        }
        else if (Target != null)
        {
            _watchedMoving -= dt;
            if (Target.DistanceTo(_watchedX, _watchedY, _watchedZ) > MovingMetersPerSecond * dt) _watchedMoving = MovingHoldSeconds;
        }
        if (Target != null) (_watchedX, _watchedY, _watchedZ) = (Target.X, Target.Y, Target.Z);
    }

    private void TickAutoAttack(float dt)
    {
        // Weapons get ready again at all times, also between fights and out of range.
        _swingTimer = MathF.Max(0f, _swingTimer - dt);
        _offSwingTimer = MathF.Max(0f, _offSwingTimer - dt);
        WatchTarget(dt);
        if (!_autoAttack) return;
        bool engaged = HasEngagedEnemy();
        _engagedSinceArmed |= engaged;
        // Stay armed while closing in, and disarm once the fight is over.
        if (!engaged && (_engagedSinceArmed || Target is not { IsAlive: true })) { StopAutoAttack(); return; }
        if (_strikeTarget != null)
        {
            _strikeTimer -= dt;
            if (_strikeTimer <= 0f)
            {
                CombatMob struck = _strikeTarget;
                _strikeTarget = null;
                if (struck.IsAlive)
                {
                    PlayerMeleeSwing(struck);
                    TryWeaponProc(struck, EquipSlot.MainHand);
                    TryDoubleAttack(struck, EquipSlot.MainHand);
                }
                if (!_autoAttack) return;
            }
        }
        if (_offStrikeTarget != null)
        {
            _offStrikeTimer -= dt;
            if (_offStrikeTimer <= 0f)
            {
                CombatMob struck = _offStrikeTarget;
                _offStrikeTarget = null;
                if (struck.IsAlive)
                {
                    PlayerMeleeSwing(struck, EquipSlot.OffHand);
                    TryWeaponProc(struck, EquipSlot.OffHand);
                    TryDoubleAttack(struck, EquipSlot.OffHand);
                }
                if (!_autoAttack) return;
            }
        }
        // Stay armed while engaged, but never pick a replacement target for the player.
        if (Target == null || !Target.IsAlive || Target.IsCharmed) return;
        if (!_player.IsAlive || _player.IsHelpless || _player.IsInvulnerable || _feigned) return;
        // A short lapse of range or facing does not cost the swing.
        bool inRange = InSwingRange(Target), ready = inRange && IsFacing(Target, IsPlayers(Target) ? MeleeFacingDegrees : SwingFacingDegrees);
        _swingGrace = !ready ? _swingGrace - dt : IsPlayers(Target) ? 0f : SwingGraceSeconds;
        bool forgiven = !ready && _swingGrace > 0f && DistanceToPlayer(Target) <= SwingRange(Target) + SwingGraceMeters;
        if (!inRange && !forgiven)
        {
            _rangeWarning -= dt;
            if (_rangeWarning <= 0f) { _rangeWarning = 5f; Message?.Invoke("Your target is too far away, get closer!"); }
            return;
        }
        _facingWarning -= dt;
        if (!ready && !forgiven)
        {
            if (_facingWarning <= 0f) { _facingWarning = 3f; Message?.Invoke(FacingMessage); }
            return;
        }
        // When both hands have waited, the second follows the first.
        if (_swingTimer <= 0f && _offSwingTimer <= 0f) _offSwingTimer = OffHandLagSeconds;
        TickOffHand(Target);
        if (_swingTimer > 0f) return;
        _swingTimer = GetWeaponDelaySeconds();
        BreakInvisibility();
        Anger(Target);
        _strikeTarget = Target;
        _strikeTimer = ImpactSeconds;
        PlayerSwung?.Invoke(Target);
    }

    /// <summary>A second weapon, or a monk's bare fist unless the main hand needs both.</summary>
    private bool OffHandStrikes
        => SkillDatabase.IsUsable(_player, SkillDatabase.DualWield)
           && (_player.GetEquippedItem(EquipSlot.OffHand) is { } held ? held.IsWeapon
               : _player.Class == ClassId.Monk && _player.GetEquippedItem(EquipSlot.MainHand)?.IsTwoHanded != true);

    /// <summary>Each time the off hand is ready, Dual Wield decides whether it strikes: (skill + level) / 400.</summary>
    private void TickOffHand(CombatMob target)
    {
        if (!OffHandStrikes || _offSwingTimer > 0f) return;
        _offSwingTimer = GetWeaponDelaySeconds(EquipSlot.OffHand);
        RollSkillUp(SkillDatabase.DualWield, target);
        if (_rng.Next(400) >= DualWieldChance) return;
        BreakInvisibility();
        Anger(target);
        _offStrikeTarget = target;
        _offStrikeTimer = ImpactSeconds;
        PlayerSwung?.Invoke(target);
    }

    private void PlayerMeleeSwing(CombatMob mob, EquipSlot hand = EquipSlot.MainHand)
    {
        if (mob.IsRival) EngageRival(mob); // A miss is a fight as well.
        ItemDef? weapon = _player.GetEquippedItem(hand);
        string skillId = SkillDatabase.CombatSkillForWeapon(weapon, _player);
        bool hit = BlowLands(mob, skillId, hand);
        if (!_player.IsAlive) return;
        PlayerStruck?.Invoke(mob, skillId, hit);
        if (!hit) return;

        if (Finishes(mob)) return;
        int weaponDamage = weapon is { IsWeapon: true, WeaponDamage: > 0 } ? _player.Scaled(weapon, weapon.WeaponDamage) + ExtraDamage(weapon, mob) : FistDamage;
        int damage = PlayerBlow(mob, skillId, weaponDamage, hand == EquipSlot.MainHand ? DamageBonus(weapon) : 0);
        int before = mob.Hp;
        DamageMob(mob, damage, skillId, melee: true);
        DeliverPoison(mob, hand, damage);
        TryLayEgg(mob, hand);
        if (ActiveDiscipline is { Leech: > 0 } style) ApplyHealing(Math.Max(1, Math.Min(before, damage) * style.Leech / 100), style.Name);
        int shield = mob.Effects.Sum(e => e.DamageShield);
        // The game of a foe in a duel sends what its shield does.
        if (shield > 0 && !mob.IsDuelist) DamagePlayerSide(mob, Math.Max(1, (int)(shield * mob.SpellPower)), with: ShieldName(mob.Effects));
    }

    private int RollRange(float min, float max)
    {
        int lo = (int)MathF.Round(Math.Min(min, max));
        int hi = (int)MathF.Round(Math.Max(min, max));
        if (hi <= lo) return Math.Max(0, lo);
        return _rng.Next(lo, hi + 1);
    }

    private bool InRange(AbilityDef ability, CombatMob target)
    {
        if (ability.TargetType != AbilityTarget.SingleEnemy) return true;
        // WhyNoShot knows how far the bow carries.
        if (ability.HasFlag(RangedFlag)) return true;
        float distance = target.DistanceTo(_playerX, _playerY, _playerZ);
        if (IsMelee(ability)) return distance <= MeleeRange(target);
        distance -= target.BodyRadius;
        return distance <= ReachOf(ability) || distance <= Farther(ability, ReachOf(ability));
    }

    /// <summary>How far away the target of a spell, or a member of the group, may be.</summary>
    internal static float ReachOf(AbilityDef ability)
    {
        float reach = ability.Spell is not { } spell ? 0f : ability.TargetType == AbilityTarget.Group ? spell.AreaMeters : spell.RangeMeters;
        return reach > 0f ? reach : ability.IsSong || ability.TargetType == AbilityTarget.Group ? SongRangeMeters : SpellRangeMeters;
    }

    // ------------------------------------------------------------------------------------------------ damage / death

    internal void DamageMob(CombatMob mob, int amount, string source, string kind = "Damage", bool melee = false, PetState? by = null, bool jolts = false)
    {
        if (mob == null || !mob.IsAlive || amount <= 0) return;
        mob.HitsWhileCasting++;
        Reveal(mob);
        if (mob.IsRemote) { HitFar(mob, amount, source, kind, melee, by != null, jolts); return; }
        amount = ShareOfCrowd(mob, amount);
        if (melee || kind == "Pet") amount = SoakWithRune(mob.Effects, amount);
        if (amount <= 0) { if (by != null) AngerAtPet(mob, LeastThreat); else Anger(mob); Show(mob, "Absorbed", 0, source); return; }
        // Practice targets still trigger aggro, combat text and hit reactions.
        int applied = mob.DebugUnkillable ? amount : Math.Min(mob.Hp, amount);
        if (!mob.DebugUnkillable) mob.Hp = Math.Max(Math.Min(mob.Hp, mob.LeastHp), mob.Hp - applied);
        mob.PlayerDamage += applied;
        if (_world != null) mob.OthersDamage += applied;
        if (by != null) AngerAtPet(mob, applied); else Anger(mob, applied);
        Show(mob, kind, -applied, source);
        DamageDealt?.Invoke(mob, applied);
        _world?.OtherHit?.Invoke(this, mob, applied, by != null ? $"pet {source}".TrimEnd() : source);
        PassOn(mob, applied);
        if (mob.Hp > 0) { Rouse(mob, by?.Level ?? _player.Level, jolts); return; }
        if (_world != null) _world.FinishKill(mob, this);
        else HandleMobDeath(mob, source);
    }

    /// <summary>A creature's swing at another. It draws no player aggro.</summary>
    /// <param name="shares">Guards' kills never reward the player. Others leave them the kill if they did half of the work.</param>
    public void GuardStrike(CombatMob mob, string guard, int level, int min, int max, bool shares = false)
    {
        if (!mob.IsAlive || mob.DebugUnkillable) return;
        float hitChance = Math.Clamp(0.65f + (level - mob.Level) * 0.02f, 0.35f, 0.95f);
        if (_rng.NextDouble() > hitChance)
        {
            TellClose(mob, $"{guard} tries to hit {mob.Name}, but misses!");
            return;
        }
        Reveal(mob);
        int damage = Math.Min(mob.Hp, CreatureBlow(level, min, max, mob));
        TellClose(mob, DamageLine(guard, damage, mob.Name));
        HurtByCreature(mob, damage, guard, shares);
    }

    internal void DebugKill(CombatMob mob)
    {
        // Explicit debug kills bypass practice protection and mitigation for
        // this hit alone. All credit, XP and pet cleanup stay in HandleMobDeath.
        if (!mob.IsAlive || !mob.IsAttackable || !_player.IsAlive) return;
        bool protectedTarget=mob.DebugUnkillable;
        try
        {
            mob.DebugUnkillable=false;
            mob.LeastHp=0;
            DamageMob(mob,mob.Hp,_player.Name);
        }
        finally { mob.DebugUnkillable=protectedTarget; }
    }

    internal bool InTextRange(CombatMob mob)=>mob.DistanceTo(_playerX,_playerY,_playerZ)<=20f;
    // The player's own fights always show, since spells reach well past the text range.
    internal bool ShowsText(CombatMob mob)=>mob.LocalDamage>0 || Holds(mob) && (mob.Aggroed || mob.AggroPet) || InTextRange(mob);

    /// <summary>Ends a mob without a reward, such as a summoned pet whose owner is gone.</summary>
    public void DismissMob(CombatMob mob)
    {
        if (mob.IsAlive) HandleMobDeath(mob, mob.Name, credited: false);
    }

    internal void HandleMobDeath(CombatMob mob, string source, bool credited = true)
    {
        mob.Hp = 0;
        credited &= mob.Owner == null;
        mob.KillCredited = credited;
        mob.Casting = null;
        mob.EnrageRemaining = 0f;
        int xp = credited ? Share(mob) : 0;
        foreach (CombatEngine one in (Everyone?.Invoke() ?? []).Append(this).Distinct().Where(e => e.Aid == null).ToList()) one.Hatch(mob, credited);
        mob.PlayerDamage = 0;
        mob.Effects.Clear();
        mob.Aggroed = false;
        mob.AggroPet = false;
        mob.Fleeing = mob.Cornered = false;
        mob.StrikeTimer = 0f;
        if (ReferenceEquals(Target, mob)) Target = null;
        if (_autoAttack && !HasEngagedEnemy()) StopAutoAttack();
        if (_pet != null && ReferenceEquals(_pet.Target, mob)) EndPetFight(_pet);
        if (ReferenceEquals(_castTarget, mob)) { _castTarget = null; }

        // The chat tells the death first, then what follows from it: standings, loot, sales.
        if (credited && _player.IsAlive)
        {
            if (xp > 0)
            {
                bool owing = _player.ExperienceDebt > 0;
                long gained = _player.AddExperience(xp);
                XpGained?.Invoke(gained);
                Message?.Invoke($"{mob.Name} dies! You gain {gained} experience{(owing ? ", less for your debt" : "")}.");
                SyncLearnedAbilities();
            }
            else Message?.Invoke($"{mob.Name} dies!");
        }
        MobKilled?.Invoke(mob);
        if (mob.Pet is { IsAlive: true } pet) DismissMob(pet);
        mob.Pet = null;
    }

    /// <summary>Grants any missing auto-learned class abilities for the current level (capped at 20).</summary>
    public IReadOnlyList<string> SyncLearnedAbilities()
    {
        const int named = 5;
        IReadOnlyList<string> learned = ProgressionHelper.LearnAutoAbilities(_player);
        foreach (string id in learned)
        {
            AbilityLearned?.Invoke(id);
            if (learned.Count <= named && AbilityDatabase.Get(id) is { } ability) Message?.Invoke($"You have learned {ability.Name}!");
        }
        if (learned.Count > named) Message?.Invoke($"You have learned {learned.Count} new spells and abilities!");
        return learned;
    }

    /// <summary>The player gives their life for a spell.</summary>
    internal void GiveLife()
    {
        if (!_player.IsAlive) return;
        _player.Die();
        if (!_player.IsAlive) OnCharacterDied();
    }

    private void OnCharacterDied()
    {
        if (_deathHandled) return;
        _deathHandled = true;
        _out = false;
        _player.ClearEffects();
        StopAutoAttack();
        _casting = null;
        _castTarget = null;
        _castRemaining = 0f;
        _activeSong = null;
        _songPulseTimer = 0f;
        _melodyEnabled = false;
        ForgetFeigning();
        if (_pet != null)
        {
            Message?.Invoke(_pet.Creature != null ? $"{_pet.Name} is free again." : $"{_pet.Name} vanishes as its master falls.");
            LosePet();
        }
        Message?.Invoke($"{_player.Name} has died.");
        FeedBosses();
        PassOnFights();
        _servants.Clear();
        PlayerDied?.Invoke();
    }

    /// <param name="verb">The name of a special attack such as Kick, with its own damage. Null for an ordinary swing.</param>
    /// <returns>Whether the blow landed.</returns>
    private bool MobAttacksPlayer(CombatMob mob, string? verb = null, int min = 0, int max = 0, bool off = false)
    {
        if (!_player.IsAlive || !mob.IsAlive || !Faces(mob) || mob.IsControlled || mob.IsCharmed) return false;
        // Defensive pet takes the blow when it has aggro and is alive.
        PetState? pet = PetGuards(mob);
        if (pet != null) pet.Calmed = false;
        else if (_pet != null) _pet.Calmed = false;
        int targetAc = pet != null ? pet.Armor : _player.ArmorClass + _player.GetSkill(SkillDatabase.Defense) / 5;
        bool sitting = pet == null && PlayerSitting;
        if (pet == null && !sitting && PlayerAvoids(mob)) return false;
        float hitChance = pet == null ? MobHitChance(mob) : MobHitChance(mob, pet);
        if (!sitting && _rng.NextDouble() >= hitChance)
        {
            if (pet != null) { ShowOnPet(pet, "Miss", 0, Of(mob.Name, verb)); return false; }
            RollSkillUp(SkillDatabase.Defense, mob);
            Show(null, "Miss", 0, Of(mob.Name, verb));
            return false;
        }

        var weapon = verb == null ? mob.InHand(off) : null;
        if (verb == null) { min = mob.DamageMin; max = CarriedGear.HighestBlow(weapon, mob.Level, mob.DamageMax); }
        float raw = (sitting ? Math.Max(Math.Max(1, min), max) : _rng.Next(Math.Max(1, min), Math.Max(Math.Max(1, min), max) + 1)) + mob.Level / 2;
        // Strength and attack buffs, and the player's debuffs, count for a little more or less on every hit.
        int power = mob.Effects.Sum(e => e.AttackModifier + e.StatModifiers.GetValueOrDefault(StatId.Strength));
        raw *= Math.Clamp(1f + power / 400f, 0.5f, 1.5f);
        int damage = Math.Max(1, (int)MathF.Round(raw * 100f / (100f + Math.Max(0, targetAc))));
        if (pet == null) damage = SoftenBlow(damage);
        DamagePlayerSide(mob, ShareBlow(mob, damage), melee: true, with: verb);
        if (mob.Effects.Sum(e => e.RecoilDamage) is var recoil and > 0) DamageMob(mob, recoil, Strongest(mob.Effects, e => e.RecoilDamage, "Recoil"));
        if (_player.IsAlive && mob.IsAlive) TryMobProc(mob, weapon);
        return true;
    }

    private const long SlayerMilliseconds = 10000;
    private CombatMob? _hurtBy;
    private long _hurtAt;
    /// <summary>In death, the creature that killed the player: the last one to hurt them, unless that was a while ago.</summary>
    internal CombatMob? Slayer => Environment.TickCount64 - _hurtAt < SlayerMilliseconds ? _hurtBy : null;

    /// <summary>Damage from a mob to the player, or to the pet that holds its attention.</summary>
    /// <param name="with">The spell or special attack. Null for an ordinary blow.</param>
    private void DamagePlayerSide(CombatMob mob, int damage, bool melee = false, bool magic = false, string? with = null)
    {
        if (damage <= 0 || !_player.IsAlive) return;
        damage = (int)MathF.Min(1_000_000f, damage * FuryOf(mob));
        (_hurtBy, _hurtAt) = (mob, Environment.TickCount64);
        if (PetGuards(mob) is { } pet)
        {
            HurtPet(pet, mob, damage, melee, with);
            return;
        }
        HurtPlayer(mob, damage, melee, magic, with);
    }

    private void HurtPlayer(CombatMob mob, int damage, bool melee, bool magic, string? with = null)
    {
        if (_player.IsInvulnerable) return;
        if (IsPrey(mob)) damage *= ArenaFight.UnprovenTimes;
        if (melee)
        {
            int shield = _player.ActiveEffects.Sum(e => e.DamageShield);
            string thorns = ShieldName(_player.ActiveEffects);
            damage = SoakWithRune(_player.ActiveEffects, damage);
            foreach (string spent in _player.ActiveEffects.Where(e => e.Rune < 0).Select(e => e.Id).ToList()) _player.RemoveEffect(spent);
            if (shield > 0) DamageMob(mob, shield, thorns);
            if (damage <= 0) { Show(null, "Absorbed", 0, Of(mob.Name, with)); return; }
        }
        if (magic)
        {
            damage = SoakWithSpellRune(damage);
            if (damage <= 0) { Show(null, "Absorbed", 0, Of(mob.Name, with)); return; }
        }
        foreach (string asleep in _player.ActiveEffects.Where(e => e.IsMez).Select(e => e.Id).ToList()) _player.RemoveEffect(asleep);
        damage = Spare(mob, damage);
        if ((damage = SoakWithSilk(damage)) <= 0) { Show(null, "Absorbed", 0, Of(mob.Name, with)); return; }
        damage = ShareWithSilk(damage);
        if (TryShed(mob, damage)) return;
        int before = _player.Hp;
        Show(null, "Damage", -Math.Min(_player.TrueHp - CharacterState.LeastHp + 1, damage), Of(mob.Name, with));
        bool died = _player.TakeDamage(damage); if (mob.Raid?.TypeId == RaidMobs.Sleeper && (died || with != null)) Godot.GD.Print($"T {(died ? "DIED" : "hurt")} {mob.FightSeconds:0.0} {mob.Hp * 100L / mob.MaxHp}% {_player.ClassName} by {with ?? "blow"} {damage} of {before}/{_player.MaxHp} at {DistanceToPlayer(mob):0} holds {Holds(mob)}");
        DamageReceived?.Invoke(mob, damage);
        if (died) { OnCharacterDied(); return; }
        TryDeathSave();
        TryHairs(before);
        WatchConsciousness();
        OnPlayerDamagedDuringCast();
    }

    private int SoakWithSpellRune(int damage)
    {
        foreach (ActiveEffect effect in _player.ActiveEffects.Where(e => e.SpellRune > 0).ToList())
        {
            int soaked = Math.Min(effect.SpellRune, damage);
            damage -= soaked;
            effect.SpellRune -= soaked;
            if (effect.SpellRune <= 0) _player.RemoveEffect(effect.Id);
            if (damage <= 0) break;
        }
        return damage;
    }

    private const float NearDeath = .16f;

    /// <summary>Death Pact and Divine Intervention: someone who is almost dead may be healed, more likely with charisma.</summary>
    private void TryDeathSave()
    {
        if (_player.Hp >= _player.MaxHp * NearDeath || _player.ActiveEffects.MaxBy(e => e.DeathSave) is not { DeathSave: > 0 } save) return;
        int charisma = _player.GetStat(StatId.Charisma), chance = charisma < 97 ? 30 : charisma > 245 ? 80 : (int)((charisma * 3.2f + 1f) / 10f), share = 100;
        if (!Roll(chance))
        {
            // Unfailing Divinity gives a second chance at a part of the healing.
            if (save.SecondSave <= 0 || !Roll(chance)) return;
            share = save.SecondSave;
        }
        _player.RemoveEffect(save.Id);
        ApplyHealing((save.DeathSave >= 2 ? 8000 : 300) * share / 100, save.Name);
        Message?.Invoke($"{save.Name} saves you from death.");
    }

    /// <summary>Runes soak up melee damage until they run out. A used-up rune is marked with a negative amount.</summary>
    private static int SoakWithRune(IEnumerable<ActiveEffect> effects, int damage)
    {
        foreach (ActiveEffect effect in effects)
        {
            if (effect.Rune <= 0 || damage <= 0) continue;
            int soaked = Math.Min(effect.Rune, damage);
            damage -= soaked;
            effect.Rune = effect.Rune == soaked ? -1 : effect.Rune - soaked;
        }
        return damage;
    }

    /// <summary>What an effect does to a creature's health every six seconds.</summary>
    private void WorkOn(CombatMob mob, ActiveEffect effect)
    {
        if (effect.HpPerTick < 0 && effect.FromCreature is { } creature)
        {
            TellClose(mob, DamageLine(Of(creature, effect.Name), Math.Min(mob.Hp, -effect.HpPerTick), mob.Name));
            HurtByCreature(mob, -effect.HpPerTick, creature, shares: true);
        }
        else if (effect.HpPerTick < 0 && mob.IsAlive)
            (effect.Caster ?? this).DamageMob(mob, -effect.HpPerTick, effect.Name, "DoT");
        effect.HpPerTick += effect.HpPerTickGrowth;
        if (effect.HpPerTick > 0 && mob.IsAlive)
            mob.Hp = Math.Min(mob.MaxHp, mob.Hp + effect.HpPerTick);
    }

    private void TickMobEffects(CombatMob mob, float dt)
    {
        if (!mob.IsAlive || mob.Effects.Count == 0 || mob.IsRemote) return;
        for (int i = mob.Effects.Count - 1; i >= 0; i--)
        {
            ActiveEffect effect = mob.Effects[i];
            if (effect.Rune < 0) { mob.Effects.RemoveAt(i); continue; }
            if (effect.DurationSeconds > 0f)
            {
                effect.RemainingSeconds -= dt;
                if (effect.RemainingSeconds <= 0f) mob.Effects.RemoveAt(i);
            }
        }
        mob.EffectTickAccum += dt;
        while (mob.EffectTickAccum >= EffectTickSeconds && mob.IsAlive)
        {
            mob.EffectTickAccum -= EffectTickSeconds;
            // Damage can end sleep, and roots may give way, so the list changes on the way.
            foreach (ActiveEffect effect in mob.Effects.ToList())
            {
                if (!mob.IsAlive) break;
                if (Escapes(effect, mob.Resist(effect.RootResist), mob.Level, false)) { mob.Effects.Remove(effect); continue; }
                if (effect.BiteIn == null) WorkOn(mob, effect);
            }
        }
        foreach (ActiveEffect song in mob.Effects.Where(e => e.BiteIn != null).ToList())
            if (mob.IsAlive && song.Bites(dt)) WorkOn(mob, song);
        if (mob.IsAlive) TurnToClosest(mob);
    }

    // ------------------------------------------------------------------------------------------------ tick

    /// <summary>Advances combat by dt seconds. Large dt values are split into deterministic 0.1 s steps.</summary>
    public void Tick(float dt)
    {
        if (dt <= 0f) return;
        float remaining = Math.Min(dt, 10f);
        while (remaining > 0f)
        {
            float step = Math.Min(remaining, 0.1f);
            TickStep(step);
            remaining -= step;
        }
        UpdateSungOrder();
    }

    // ------------------------------------------------------------------------------------------------ song row

    private AbilityDef? CurrentSong => _casting?.Kind == AbilityKind.Song ? _casting : _activeSong;

    /// <summary>Longest time left on the player or any mob, so a dead or cleared target drops the song at once.</summary>
    private float SongRemaining(AbilityDef song)
    {
        string id = "song:" + song.Id;
        float left = 0f;
        foreach (ActiveEffect e in _player.ActiveEffects)
            if (e.Id == id) left = Math.Max(left, e.RemainingSeconds);
        foreach (CombatMob mob in _mobs)
        {
            if (!mob.IsAlive) continue;
            foreach (ActiveEffect e in mob.Effects)
                if (e.Id == id) left = Math.Max(left, e.RemainingSeconds);
        }
        return left;
    }

    /// <summary>A song keeps its place from the first time it is sung until it fades.</summary>
    private void UpdateSungOrder()
    {
        AbilityDef? current = CurrentSong;
        _sungOrder.RemoveAll(s => s != current && SongRemaining(s) <= 0f);
        foreach (ActiveEffect e in _player.ActiveEffects) // songs restored from a save
            if (e.Id.StartsWith("song:") && AbilityDatabase.Get(e.Id[5..]) is { } song && !_sungOrder.Contains(song))
                _sungOrder.Add(song);
        if (current != null && !_sungOrder.Contains(current)) _sungOrder.Add(current);
    }

    /// <summary>All Melody slots, also the empty ones, then any other songs still going in the order they were first sung.</summary>
    public List<SongStatus> GetSongRow()
    {
        var row = new List<SongStatus>();
        AbilityDef? current = _player.IsAlive ? CurrentSong : null;
        // A song can be in two slots, and a slot can change while its song is sung.
        int singing = current == null ? -1 : _melodyEnabled && _melody[_melodySlot] == current.Id ? _melodySlot : Array.IndexOf(_melody, current.Id);
        for (int slot = 0; slot < MelodySlotCount; slot++)
        {
            AbilityDef? song = AbilityDatabase.Get(_melody[slot]);
            row.Add(new SongStatus(song, song == null ? 0f : SongRemaining(song), slot == singing));
        }
        foreach (AbilityDef song in _sungOrder)
        {
            if (_melody.Contains(song.Id)) continue;
            float left = SongRemaining(song);
            if (left > 0f || song == current) row.Add(new SongStatus(song, left, song == current));
        }
        return row;
    }

    private void TickStep(float dt)
    {
        if (_player.IsAlive) _deathHandled = false;
        _clock += dt;
        TickShield();

        // Timers.
        if (_cooldowns.Count > 0)
        {
            foreach (string key in _cooldowns.Keys.ToList())
            {
                float next = _cooldowns[key] - dt;
                if (next <= 0f) _cooldowns.Remove(key);
                else _cooldowns[key] = next;
            }
        }

        // Player buffs/debuffs/DoTs/HoTs.
        _player.TickEffects(dt);
        if (_player.TakeSpared() && Foe != null) LoseDuel();
        if (!_player.IsAlive)
        {
            OnCharacterDied();
            return;
        }

        TickRecovery(dt);
        TickGear(dt);
        WatchConsciousness();
        WatchFrenzy();
        WatchDiscipline();

        TickClassSkills(dt);

        // Movement interrupts long spell casts (songs and instant abilities are castable on the move).
        if (_casting != null && _casting.Kind == AbilityKind.Spell && _casting.CastTimeSeconds > 0f && PlayerMoving)
        {
            InterruptCast($"{_player.Name}'s spell is interrupted by movement!");
        }

        // Active cast.
        if (_casting != null && _player.IsAlive)
        {
            if (_player.IsHelpless)
            {
                InterruptCast("You cannot cast while you have no control of yourself!");
            }
            else
            {
                _castRemaining -= dt;
                if (_castRemaining <= 0f) CompleteCast();
            }
        }

        // Single-song pulse every 6 seconds while the song is kept active.
        if (_activeSong != null && _casting == null && _player.IsAlive)
        {
            _songPulseTimer -= dt;
            if (_songPulseTimer <= 0f)
            {
                _songPulseTimer = SongPulseSeconds;
                PulseActiveSong();
            }
        }

        // Melody loop.
        if (_melodyEnabled && _casting == null && _player.IsAlive)
        {
            _melodyTimer -= dt;
            if (_melodyTimer <= 0f) TickMelodyStep();
        }

        // Player melee.
        TickAutoAttack(dt);
        TickShots(dt);
        TickDoubt(dt);
        TickRains(dt);
        TickOwnRoots(dt);

        // Pet.
        TickPet(dt);
        TickServants(dt);
        KeepFamiliar();

        // Mobs: effects then attacks.
        for (int i = 0; i < _mobs.Count; i++)
        {
            CombatMob mob = _mobs[i];
            if (!mob.IsAlive || !Holds(mob)) continue;
            // The server looks after its creatures while they rest.
            if (mob.IsRemote && !mob.Aggroed) continue;
            TickMobEffects(mob, dt);
            if (!mob.IsAlive || !Holds(mob)) continue;
            TickRaid(mob, dt);
            if (!_player.IsAlive) break;
            TickMobAbilities(mob, dt);
            if (!_player.IsAlive) break;
            if (!mob.IsAlive) continue;
            if (!mob.Aggroed || !Faces(mob)) { mob.StrikeTimer = 0f; continue; }
            if (mob.StrikeTimer > 0f)
            {
                mob.StrikeTimer -= dt;
                if (mob.StrikeTimer <= 0f) MobAttackRound(mob);
                if (!_player.IsAlive) break;
            }
            if (mob.IsControlled || mob.IsCharmed || mob.Casting != null) continue;
            // A mob in pursuit keeps its swing ready but cannot land it until it catches up.
            if (!Reaches(mob) || mob.Fleeing && !mob.Cornered) continue;
            if (mob.AttackTimer <= 0f) mob.AttackTimer = 0.8f;
            mob.AttackTimer -= dt * MobSwingSpeed(mob);
            if (mob.AttackTimer > 0f) continue;
            mob.AttackTimer = Math.Max(0.5f, mob.AttackDelaySeconds);
            Reveal(mob);
            MobSwung?.Invoke(mob);
            mob.StrikeTimer = ImpactSeconds;
        }
    }

    private void TickMelodyStep()
    {
        for (int n = 0; n < MelodySlotCount; n++)
        {
            int slot = (_melodyIndex + n) % MelodySlotCount;
            string id = _melody[slot];
            // Skips empty slots, and songs whose target is missing or out of range.
            if (id.Length == 0 || !IsAbilityReady(id, out _)) continue;
            _melodyCasting = true;
            bool began = TryUseAbility(id);
            _melodyCasting = false;
            // After a missed note the same song is tried again, so the order holds.
            if (began) _melodySlot = slot;
            _melodyIndex = began ? (slot + 1) % MelodySlotCount : slot;
            _melodyTimer = began ? 0f : GetCooldownRemaining(id) + 0.05f;
            return;
        }
        _melodyTimer = 0.5f;
    }

    /// <summary>Puts a song in a Melody slot, or clears the slot when the id is not a song.</summary>
    public void SetMelodySlot(int slot, string? abilityId)
    {
        if (slot < 0 || slot >= MelodySlotCount) return;
        _melody[slot] = AbilityDatabase.Get(abilityId ?? "") is { Kind: AbilityKind.Song } song ? song.Id : "";
        if (_melodyEnabled && _melody.All(id => id.Length == 0)) StopSong();
    }

    /// <summary>The Melody ability: starts the rotation from the first slot, or stops all singing.</summary>
    public bool ToggleMelody()
    {
        if (_melodyEnabled)
        {
            StopSong();
            Message?.Invoke("Your melody ends.");
            return true;
        }
        if (!_player.IsAlive) return false;
        if (_player.Class != ClassId.Bard)
        {
            Message?.Invoke("Only bards can play a melody.");
            return false;
        }
        if (!_melody.Any(id => id.Length > 0 && _player.KnowsAbility(id)))
        {
            Message?.Invoke("Your Melody is empty. Click a slot in the Bard Songs row to add songs.");
            return false;
        }
        _melodyEnabled = true;
        MelodyStarts++;
        MelodyHeard.Clear();
        _melodyIndex = 0;
        _melodyTimer = 0f;
        Message?.Invoke("You begin your melody.");
        return true;
    }

    /// <summary>Goes on with what the character sang in the zone they come from, at the song after the last one.</summary>
    internal void SingOn(CombatEngine before)
    {
        if (!_player.IsAlive || _player.Class != ClassId.Bard) return;
        _activeSong = before.CurrentSong is { } song && _player.KnowsAbility(song.Id) ? song : null;
        _songPulseTimer = Math.Min(before._songPulseTimer, 1f);
        if (!before._melodyEnabled || !_melody.Any(id => id.Length > 0 && _player.KnowsAbility(id))) return;
        _melodyEnabled = true;
        (_melodyIndex, _melodySlot) = (before._melodyIndex, before._melodySlot);
        MelodyHeard.UnionWith(before.MelodyHeard);
    }

    /// <summary>Stops the current pulsing song (effects already on targets expire normally) and cancels melody.</summary>
    public void StopSong()
    {
        _melodyEnabled = false;
        _melodyIndex = 0;
        _melodyTimer = 0f;
        _activeSong = null;
        _songPulseTimer = 0f;
        if (_casting != null && _casting.Kind == AbilityKind.Song)
        {
            _casting = null;
            _castTarget = null;
            _castRemaining = 0f;
            _castTotal = 0f;
        }
    }

    /// <summary>Called by the lead after reviving/respawning a dead player.</summary>
    public void NotifyPlayerRevived()
    {
        _deathHandled = false;
        ForgetFeigning();
        StopAutoAttack();
        _casting = null;
        _castTarget = null;
        _activeSong = null;
        _melodyEnabled = false;
        LosePet();
        _mobs.Clear();
        Target = null;
    }

    // ------------------------------------------------------------------------------------------------ self check

    /// <summary>
    /// Deterministic headless self-check used by SelfTestRunner. Returns an empty list on success.
    /// Covers melee kill + XP, spell damage, buff modifier source, bard songs, pet attack, skill caps/ups,
    /// merchant scrolls and tab/click targeting.
    /// </summary>
    public static List<string> CombatSelfCheck()
    {
        var errors = new List<string>();
        void Check(bool condition, string message)
        {
            if (!condition) errors.Add(message);
        }

        CharacterState NewChar(RaceId race, ClassId cls, string name)
        {
            IReadOnlyList<DeityId> deities = CharacterCreationRules.GetAvailableDeities(race, cls);
            var draft = new CharacterDraft
            {
                Name = name,
                Race = race,
                Class = cls,
                Gender = GenderId.Male,
                FaceIndex = 0,
                Deity = deities.Count > 0 ? deities[0] : DeityId.Agnostic,
            };
            draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
            return new CharacterState(draft);
        }

        // Catalogue coverage.
        foreach (ClassId cls in ClassicCharacterData.Classes.Keys.Where(c => ClassicCharacterData.Era(c) <= Content.Expansions.Open))
        {
            string name = cls.ToString();
            IReadOnlyList<AbilityDef> auto = AbilityDatabase.GetAutoLearned(name, ClassicLeveling.AutoGrantMaxLevel);
            // Warriors have Taunt, Kick and Bash.
            int least = cls == ClassId.Warrior ? 3 : 4;
            Check(auto.Count >= least, $"{name} has fewer than {least} auto-granted abilities up to level 20 ({auto.Count})");
            Check(auto.All(a => a.Level <= 20), $"{name} auto list contains an ability above level 20");
        }
        foreach (string cls in new[] { "CLERIC", "PALADIN", "RANGER", "SHADOWKNIGHT", "DRUID", "BARD", "SHAMAN", "NECROMANCER", "WIZARD", "MAGICIAN", "ENCHANTER" })
            Check(AbilityDatabase.GetVendorSpells(cls, 20, 50).Count > 0, $"{cls} has no vendor scrolls above level 20");
        Check(AbilityDatabase.ForClass("BARD").Any(a => a.Kind == AbilityKind.Song && a.InstrumentType == BardInstrument.Percussion && a.Name == "Selo's Accelerando"),
            "bard song list missing Selo's Accelerando (percussion)");
        Check(AbilityDatabase.Get("bard_selos_accelerando")?.Level == 5 && AbilityDatabase.Get("bard_selos_accelerando")?.CastTimeSeconds == 3f,
            "Selo's Accelerando should be level 5 with a 3 s song cast");
        Check(AbilityDatabase.Get("magician_elementaling_fire")?.IsPetSummon == true && AbilityDatabase.Get("necromancer_cavorting_bones")?.IsPetSummon == true,
            "magician/necromancer pet spells missing");

        // 1) Warrior melee, auto-attack, kill XP and auto-learn.
        CharacterState warrior = NewChar(RaceId.WoodElf, ClassId.Warrior, "Tester");
        warrior.SetEquipmentSet(GearTier.Starter);
        SkillDatabase.SetAllSkillsToCap(warrior);
        IReadOnlyList<string> learned = ProgressionHelper.LearnAutoAbilities(warrior);
        Check(learned.Count >= 2 && warrior.KnowsAbility("warrior_taunt") && warrior.KnowsAbility("warrior_kick"), "warrior level 1 auto abilities not learned");
        Check(AbilityDatabase.GetAutoLearned("WARRIOR", 6).Any(a => a.Id == "warrior_bash") && AbilityDatabase.Get("warrior_disarm")?.Level == 35, "warriors should learn Bash at level 6 and Disarm at 35");
        Check(!AbilityDatabase.GetAutoLearned("WARRIOR", 20).Any(a => a.Level > 20), "auto list should stop at level 20");
        var engine = new CombatEngine(warrior, 12345);
        var practiceTarget = new CombatMob { Hp = 10, MaxHp = 10, DebugUnkillable = true };
        engine.DamageMob(practiceTarget, 100, "practice");
        engine.DamageMob(practiceTarget, 100, "practice", "DoT");
        Check(practiceTarget.Hp == 10 && practiceTarget.Aggroed, "Practice mob lost health or failed to engage");
        warrior.DebugUnkillable = true;
        int beforePractice = warrior.Hp;
        Check(!warrior.TakeDamage(beforePractice) && warrior.Hp == beforePractice, "Player protection failed");
        warrior.DebugUnkillable = false;
        long xpEvents = 0;
        engine.XpGained += _ => xpEvents++;
        engine.SetPlayerPosition(0f, 0f, 0f);
        var orc = new CombatMob { Id = 1, DefId = "orc_pawn", Name = "Orc Pawn", Level = 1, Hp = 40, MaxHp = 40, Ac = 8, DamageMin = 1, DamageMax = 3, AttackDelaySeconds = 2.5f, X = 2f, Y = 0f, Z = 0f };
        engine.AddMob(orc);
        engine.SetTarget(orc);
        Check(engine.StartAutoAttack(), "warrior could not start auto-attack");
        // Arming alone angers nobody, so let the first swing begin the fight.
        for (int i = 0; i < 20 && !orc.Aggroed; i++) engine.Tick(.1f);
        Check(orc.Aggroed && orc.IsAlive, "the first swing did not start the fight");
        engine.SetTarget(null);
        engine.Tick(.01f);
        Check(engine.IsAutoAttacking && engine.Target == null, "clearing the target during combat disarmed auto-attack");
        engine.StopAutoAttack();
        Check(!engine.IsAutoAttacking, "manual stop failed without a selected target");
        engine.SetTarget(orc);
        Check(engine.StartAutoAttack(), "warrior could not resume auto-attack");
        var add = new CombatMob { Id=2, DefId="add", Name="Second attacker", Level=1, Hp=20, MaxHp=20,
            Aggroed=true, AttackTimer=90, X=3 };
        engine.AddMob(add);
        for (int i = 0; i < 400 && orc.IsAlive && warrior.IsAlive; i++) engine.Tick(0.1f);
        Check(!orc.IsAlive, "warrior auto-attack did not kill the level 1 orc in 40 s");
        Check(engine.IsAutoAttacking && engine.Target == null, "killing one enemy ended auto-attack while another was engaged");
        engine.SetTarget(add);
        engine.Tick(.01f);
        Check(engine.IsAutoAttacking, "retargeting during combat stopped auto-attack");
        add.Aggroed = false;
        engine.Tick(.01f);
        Check(!engine.IsAutoAttacking, "auto-attack remained on after disengaging");
        Check(warrior.Experience > 0 && xpEvents > 0, "mob kill did not grant experience");
        engine.StopAutoAttack();

        // A creature's armor takes little off a skilled fighter's blows, and more off a poor one's.
        Check(MobMitigation(1) == 5 && MobMitigation(14) == 42 && MobMitigation(50) == 190 && MobMitigation(70) == 200, "mob mitigation is off");
        CharacterState veteran = NewChar(RaceId.Barbarian, ClassId.Warrior, "Veteran");
        veteran.SetLevel(50);
        SkillDatabase.SetAllSkillsToCap(veteran);
        var bout = new CombatEngine(veteran, 86420);
        var giant = new CombatMob { Id = 8, Name = "Giant", Level = 50, Hp = 1, MaxHp = 1, Ac = MobMitigation(50) };
        double Average(int skill)
        {
            veteran.SetSkill(SkillDatabase.OneHandSlash, skill);
            return Enumerable.Range(0, 4000).Average(_ => bout.PlayerBlow(giant, SkillDatabase.OneHandSlash, 20));
        }
        double weak = Average(20), strong = Average(200);
        Check(strong is > 22 and < 34 && weak < strong * .6, $"a weapon of 20 damage does {strong:0.0} at skill 200 and {weak:0.0} at skill 20");
        Check(bout.DamageBonus(null) == 8 && bout.FistDamage == 2, "damage bonus of a level 50 warrior is off");

        // Double Attack: classic levels, skills and chances, and a second blow in real swings.
        int[] doubles = [15, 20, 20, 20, 16, 15, 0];
        ClassId[] fighters = [ClassId.Warrior, ClassId.Paladin, ClassId.Ranger, ClassId.ShadowKnight, ClassId.Rogue, ClassId.Monk, ClassId.Bard];
        int DoubleCap(ClassId cls, int level) => SkillDatabase.GetCap(cls.ToString(), level, SkillDatabase.DoubleAttack);
        for (int i = 0; i < fighters.Length; i++)
        {
            int taughtAt = Enumerable.Range(1, 50).FirstOrDefault(level => DoubleCap(fighters[i], level) > 0);
            Check(taughtAt == doubles[i] && (taughtAt == 0 || DoubleCap(fighters[i], taughtAt) == 5 * (taughtAt + 1)), $"{fighters[i]} learns Double Attack at level {taughtAt}");
        }
        Check(DoubleCap(ClassId.Warrior, 50) == 205 && DoubleCap(ClassId.Monk, 50) == 210 && DoubleCap(ClassId.Rogue, 50) == 200 && DoubleCap(ClassId.Cleric, 50) == 0, "Double Attack at level 50 is off");
        double Doubles(int level, int skill, EquipSlot hand)
        {
            veteran.SetLevel(level);
            veteran.SetSkill(SkillDatabase.DoubleAttack, skill);
            var ring = new CombatEngine(veteran, 1357);
            veteran.SetSkill(SkillDatabase.DoubleAttack, skill);
            var post = new CombatMob { Id = 9, Name = "Post", Level = 50, Hp = int.MaxValue, MaxHp = int.MaxValue, Ac = 190 };
            int blows = 0;
            ring.PlayerStruck += (_, _, _) => blows++;
            for (int i = 0; i < 10000; i++) ring.TryDoubleAttack(post, hand);
            return blows / 10000.0;
        }
        double main = Doubles(50, 205, EquipSlot.MainHand), off = Doubles(50, 205, EquipSlot.OffHand);
        Check(Math.Abs(main - .51) < .02 && Math.Abs(off - .51) < .02, $"a level 50 warrior strikes twice in {main:P0} of swings, off hand {off:P0}");
        Check(Doubles(28, 145, EquipSlot.OffHand) == 0 && Doubles(28, 145, EquipSlot.MainHand) > .3, "the off hand strikes twice before skill 150");
        Check(Doubles(14, 75, EquipSlot.MainHand) == 0, "a warrior strikes twice before level 15");
        veteran.SetLevel(50);
        SkillDatabase.SetAllSkillsToCap(veteran);
        veteran.RestoreAll();
        var spar = new CombatEngine(veteran, 97531);
        var stuffed = new CombatMob { Id = 10, Name = "Dummy", Level = 50, Hp = 1000000, MaxHp = 1000000, Ac = 190, DamageMin = 1, DamageMax = 1, Z = 1.5f };
        spar.AddMob(stuffed);
        spar.SetPlayerFacing(0f);
        spar.SetTarget(stuffed);
        int swung = 0, struck = 0;
        spar.PlayerSwung += _ => swung++;
        spar.PlayerStruck += (_, _, _) => struck++;
        spar.StartAutoAttack();
        for (int i = 0; i < 20000; i++) { spar.Tick(.1f); veteran.Heal(100000); }
        Check(swung > 300 && struck > swung * 1.4 && struck < swung * 1.62, $"{swung} swings gave {struck} blows");

        // A monk's off hand punches when it is empty. Nobody else's does.
        int Punches(ClassId cls, string mainHand)
        {
            CharacterState fighter = NewChar(RaceId.Human, cls, "Puncher");
            fighter.SetLevel(50);
            SkillDatabase.SetAllSkillsToCap(fighter);
            fighter.Unequip(EquipSlot.MainHand);
            fighter.Unequip(EquipSlot.OffHand);
            if (mainHand != "")
            {
                ItemDef weapon = ItemDatabase.All.First(i => i.IsWeapon && i.Slot == EquipSlot.MainHand && i.IsTwoHanded == (mainHand == "two") && fighter.Equip(i.Id, EquipSlot.MainHand));
                Check(fighter.GetEquippedItem(EquipSlot.MainHand)?.Id == weapon.Id, "no weapon in the main hand");
            }
            var bout = new CombatEngine(fighter, 8642);
            int thrown = 0;
            bout.PlayerSwung += _ => thrown++;
            var bag = new CombatMob { Id = 11, Name = "Bag", Level = 50, Hp = 1000000, MaxHp = 1000000, Ac = 190 };
            for (int i = 0; i < 1000; i++) { bout._offSwingTimer = 0f; bout.TickOffHand(bag); }
            return thrown;
        }
        int bare = Punches(ClassId.Monk, "");
        // Skill 252 and level 50 out of 400 is three in four.
        Check(bare is > 700 and < 810, $"a bare-handed monk's off hand punched {bare} of 1000 times");
        Check(Punches(ClassId.Monk, "one") == bare && Punches(ClassId.Monk, "two") == 0, "a monk's free hand should punch beside a one-handed weapon only");
        Check(Punches(ClassId.Warrior, "") == 0, "a bare-handed warrior punched with the off hand");

        // Rest: everyone recovers a little, those who meditate much more, and nobody casts sitting down.
        CharacterState sleeper = NewChar(RaceId.Human, ClassId.Cleric, "Sleeper");
        sleeper.SetLevel(50);
        SkillDatabase.SetAllSkillsToCap(sleeper);
        ProgressionHelper.LearnAutoAbilities(sleeper);
        var rest = new CombatEngine(sleeper, 1357);
        int Gain(bool sitting, out int health)
        {
            sleeper.SetHp(1);
            sleeper.RestoreMana(-sleeper.Mana);
            rest.PlayerSitting = sitting;
            rest.Tick(6.05f);
            health = sleeper.Hp - 1;
            return sleeper.Mana;
        }
        Check(Gain(false, out int stood) == 4 + sleeper.GetSkill(SkillDatabase.Meditate) / 15 && stood == 1, "standing should give 1 health every six seconds, and as much mana as sitting");
        Check(Gain(true, out int sat) == 4 + sleeper.GetSkill(SkillDatabase.Meditate) / 15 && sat == 2, "sitting and meditating gives the wrong recovery");
        for (int i = 0; i < 10; i++) rest.Tick(6f);
        Check(Gain(true, out int rested) >= 19 && rested == 4, "a minute of sitting should heal faster");
        Check(!rest.TryUseAbility("cleric_minor_healing"), "a spell was cast sitting down");
        Check(HealthRecovery(RaceId.Troll, 50, true, true) == 8 && ManaRecovery(ClassId.Bard, 200) == 2, "recovery of trolls or bards is off");

        // Melee needs reach and facing, in both directions.
        CharacterState duelist = NewChar(RaceId.WoodElf, ClassId.Warrior, "Duelist");
        SkillDatabase.SetAllSkillsToCap(duelist);
        ProgressionHelper.LearnAutoAbilities(duelist);
        var duel = new CombatEngine(duelist, 97531);
        var boar = new CombatMob { Id = 9, Name = "Boar", Hp = 5000, MaxHp = 5000, DamageMin = 1, DamageMax = 1, AttackDelaySeconds = 1f, Aggroed = true, Z = 20f };
        int swings = 0;
        duel.MobSwung += _ => swings++;
        duel.AddMob(boar);
        duel.SetTarget(boar);
        duel.SetPlayerFacing(0f);
        for (int i = 0; i < 50; i++) duel.Tick(0.1f);
        Check(swings == 0, "mob hit the player from outside melee range");
        Check(!duel.TryUseAbility("warrior_kick"), "player kicked from outside melee range");
        boar.Aggroed = false;
        Check(duel.StartAutoAttack(), "auto-attack should arm out of range");
        for (int i = 0; i < 50; i++) duel.Tick(0.1f);
        Check(duel.IsAutoAttacking && !boar.Aggroed && boar.Hp == boar.MaxHp, "armed attack reached or angered a distant mob");
        boar.Z = 2f;
        for (int i = 0; i < 20 && !boar.Aggroed; i++) duel.Tick(0.1f);
        Check(boar.Aggroed, "armed attack did not start on closing in");
        boar.Hp = boar.MaxHp;
        duel.StopAutoAttack();
        boar.Fleeing = true;
        swings = 0;
        for (int i = 0; i < 40; i++) duel.Tick(0.1f);
        Check(swings == 0, "a fleeing mob attacked");
        boar.Cornered = true;
        for (int i = 0; i < 40; i++) duel.Tick(0.1f);
        Check(swings > 0, "a cornered mob did not fight back");
        boar.Fleeing = boar.Cornered = false;
        duel.SetPlayerFacing(MathF.PI);
        Check(duel.StartAutoAttack(), "auto-attack should arm while facing away");
        for (int i = 0; i < 60; i++) duel.Tick(0.1f);
        Check(swings > 0, "mob in melee range did not swing");
        Check(boar.Hp == boar.MaxHp && !duel.TryUseAbility("warrior_kick"), "player hit a mob behind them");
        duel.SetPlayerFacing(MathF.PI / 4f);
        for (int i = 0; i < 200 && boar.Hp == boar.MaxHp; i++) duel.Tick(0.1f);
        Check(boar.Hp < boar.MaxHp, "player could not hit a mob in front of them");
        long duelXp = duelist.Experience;
        boar.PlayerDamage = boar.MaxHp - 1;
        boar.Hp = 1;
        for (int i = 0; i < 50 && boar.IsAlive; i++) duel.GuardStrike(boar, "Guard", 50, 60, 120);
        Check(!boar.IsAlive && !boar.KillCredited && duelist.Experience == duelXp, "a guard's kill rewarded the player");

        // 2) Cleric spell damage and buff modifier source.
        CharacterState cleric = NewChar(RaceId.Human, ClassId.Cleric, "Healer");
        cleric.SetLevel(6);
        cleric.SetEquipmentSet(GearTier.Starter);
        SkillDatabase.SetAllSkillsToCap(cleric);
        ProgressionHelper.LearnAutoAbilities(cleric);
        var clericEngine = new CombatEngine(cleric, 24680);
        clericEngine.SetPlayerPosition(0f, 0f, 0f);
        var dummy = new CombatMob { Id = 2, DefId = "test_dummy", Name = "Test Dummy", Level = 1, Hp = 80, MaxHp = 80, Ac = 10, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 4f, X = 8f, Y = 0f, Z = 0f };
        clericEngine.AddMob(dummy);
        clericEngine.SetTarget(dummy);
        int hpBeforeSmite = dummy.Hp;
        bool smiteLanded = false;
        for (int attempt = 0; attempt < 20 && !smiteLanded; attempt++)
        {
            if (clericEngine.TryUseAbility("cleric_strike"))
            {
                clericEngine.Tick(2.3f);
                if (dummy.Hp < hpBeforeSmite) smiteLanded = true;
            }
            else clericEngine.Tick(1.3f);
        }
        Check(smiteLanded, "cleric Strike did not damage the dummy (fizzle retries exhausted)");
        CharacterState druid = NewChar(RaceId.Human, ClassId.Druid, "Grower");
        druid.SetLevel(9);
        SkillDatabase.SetAllSkillsToCap(druid);
        ProgressionHelper.LearnAutoAbilities(druid);
        druid.RestoreAll();
        var druidEngine = new CombatEngine(druid, 24680);
        bool buffLanded = false;
        for (int attempt = 0; attempt < 20 && !buffLanded; attempt++)
        {
            if (druidEngine.TryUseAbility("druid_strength_of_earth"))
            {
                druidEngine.Tick(4.6f);
                buffLanded = druid.HasEffect("druid_strength_of_earth");
            }
            else druidEngine.Tick(1.3f);
        }
        Check(buffLanded, "Strength of Earth was not applied");
        int stronger = druid.ActiveEffects.Sum(e => e.StatModifiers.GetValueOrDefault(StatId.Strength));
        Check(stronger > 0 && druid.GetStatModifiers(StatId.Strength).Any(m => m.SourceType == ModifierSourceType.Buff && m.Source.Contains("Strength of Earth") && m.Amount == stronger),
            "buff stat modifier is not listed in GetStatModifiers for tooltips");

        // 3) Bard songs: Chords PBAE DoT and Selo's run-speed buff.
        CharacterState bard = NewChar(RaceId.WoodElf, ClassId.Bard, "Bardly");
        bard.SetLevel(5);
        SkillDatabase.SetAllSkillsToCap(bard);
        ProgressionHelper.LearnAutoAbilities(bard);
        var bardEngine = new CombatEngine(bard, 13579);
        bardEngine.SetPlayerPosition(0f, 0f, 0f);
        var rat = new CombatMob { Id = 3, DefId = "giant_rat", Name = "Giant Rat", Level = 1, Hp = 200, MaxHp = 200, Ac = 10, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 5f, X = 4f, Y = 0f, Z = 0f };
        bardEngine.AddMob(rat);
        bool chordsLanded = false;
        for (int attempt = 0; attempt < 20 && !chordsLanded; attempt++)
        {
            if (bardEngine.TryUseAbility("bard_chords_of_dissonance"))
            {
                bardEngine.Tick(3.2f);
                if (rat.Effects.Any(e => e.Id == "song:bard_chords_of_dissonance")) chordsLanded = true;
            }
            else bardEngine.Tick(0.9f);
        }
        Check(chordsLanded, "Chords of Dissonance did not apply its song effect");
        int ratHpBeforeTick = rat.Hp;
        bardEngine.Tick(6.2f);
        Check(rat.Hp < ratHpBeforeTick, "Chords of Dissonance did not tick damage on the mob");
        bool selosLanded = false;
        for (int attempt = 0; attempt < 20 && !selosLanded; attempt++)
        {
            if (bardEngine.TryUseAbility("bard_selos_accelerando"))
            {
                bardEngine.Tick(3.2f);
                selosLanded = bard.RunSpeedPercent >= 19f && bardEngine.ActiveSongName == "Selo's Accelerando";
            }
            else bardEngine.Tick(0.9f);
        }
        Check(selosLanded, $"Selo's Accelerando did not grant +20% run speed (got {bard.RunSpeedPercent:0.0}%)");
        Check(MathF.Abs(bard.RunSpeedMetersPerSecond - CharacterState.BaseRunSpeedMetersPerSecond * 1.20f) < 0.05f,
            "bard run speed is not reflected in RunSpeedMetersPerSecond");

        // Melody: slots play in order around an empty one, hold together, and give way to a song played by hand.
        bardEngine.StopSong();
        Check(!bardEngine.TryUseAbility("bard_melody"), "empty Melody started");
        string[] rotation = ["bard_chant_of_battle", "", "bard_jaxans_jig", "bard_selos_accelerando", "bard_chords_of_dissonance"];
        for (int i = 0; i < rotation.Length; i++) bardEngine.SetMelodySlot(i, rotation[i]);
        bardEngine.SetMelodySlot(1, "bard_melody");
        Check(bardEngine.MelodySlots[1] == "", "Melody accepted something that is not a song");
        var sung = new List<string>();
        void OnSung(AbilityDef a) => sung.Add(a.Id);
        bardEngine.AbilityCast += OnSung;
        Check(bardEngine.TryUseAbility("bard_melody") && bardEngine.IsMelodyEnabled, "Melody did not start");
        for (int i = 0; i < 1200 && sung.Count < 8; i++) bardEngine.Tick(0.1f);
        string[] order = rotation.Where(id => id != "").ToArray();
        Check(sung.SequenceEqual(order.Concat(order)), "Melody order was " + string.Join(",", sung));
        Check(order.Take(3).All(id => bard.ActiveEffects.Any(e => e.Id == "song:" + id)), "Melody songs do not overlap");
        bardEngine.SetMelodySlot(2, null);
        sung.Clear();
        for (int i = 0; i < 1200 && sung.Count < 4; i++) bardEngine.Tick(0.1f);
        Check(sung.Count == 4 && !sung.Contains("bard_jaxans_jig"), "removed song still played");
        bardEngine.TryUseAbility("bard_jaxans_jig");
        Check(!bardEngine.IsMelodyEnabled, "a song played by hand did not end Melody");
        bardEngine.TryUseAbility("bard_melody");
        bardEngine.TryUseAbility("bard_melody");
        Check(!bardEngine.IsMelodyEnabled && bardEngine.ActiveCast == null && bardEngine.ActiveSong == null, "Melody did not stop");
        bardEngine.AbilityCast -= OnSung;

        // Song row: melody slots in order, then first-sung order by hand, and nothing once the songs fade.
        void Sing(string id)
        {
            for (int i = 0; i < 40 && !bardEngine.TryUseAbility(id); i++) bardEngine.Tick(0.1f);
            bardEngine.Tick(3.2f);
        }
        string Row() => string.Join(",", bardEngine.GetSongRow().Select(s => s.Song == null ? "" : s.Song.Id[5..] + (s.Singing ? "*" : "")));
        string[] slots = bardEngine.MelodySlots.ToArray();
        for (int i = 0; i < slots.Length; i++) bardEngine.SetMelodySlot(i, null);
        bardEngine.Tick(10f);
        bardEngine.Tick(10f);
        Check(Row() == ",,,,", "faded songs stay in the song row: " + Row());
        Sing("bard_selos_accelerando");
        Sing("bard_chant_of_battle");
        Sing("bard_selos_accelerando");
        Check(Row() == ",,,,,selos_accelerando*,chant_of_battle", "twisted songs lost their order: " + Row());
        Check(bardEngine.GetSongRow() is [_, _, _, _, _, { Remaining: > 17f }, { Remaining: > 10f and < 16f }], "song row times are wrong");
        for (int i = 0; i < slots.Length; i++) bardEngine.SetMelodySlot(i, slots[i]);
        Check(Row() == "chant_of_battle,,,selos_accelerando*,chords_of_dissonance", "songs sung by hand are not marked in their slots: " + Row());
        bardEngine.TryUseAbility("bard_melody");
        Check(Row() == "chant_of_battle,,,selos_accelerando*,chords_of_dissonance", "Melody row ignores the slots: " + Row());
        for (int i = 0; i < 100 && !bardEngine.GetSongRow()[0].Singing; i++) bardEngine.Tick(0.1f);
        Check(Row().StartsWith("chant_of_battle*"), "Melody row does not mark its first song: " + Row());
        bardEngine.StopSong();
        bool Lasts() => bardEngine.GetSongRow().Any(r => r.Song?.Id == "bard_chords_of_dissonance" && r.Remaining > 0f);
        Sing("bard_chords_of_dissonance");
        bardEngine.StopSong();
        Check(Lasts(), "a song on a mob is missing from the row");
        bardEngine.RemoveMob(rat.Id);
        bardEngine.Tick(0.1f);
        Check(!Lasts(), "a song stayed in the row after its target left");

        // 4) Magician pet summon + attack.
        CharacterState mage = NewChar(RaceId.Human, ClassId.Magician, "Summoner");
        mage.SetLevel(8);
        SkillDatabase.SetAllSkillsToCap(mage);
        ProgressionHelper.LearnAutoAbilities(mage);
        var mageEngine = new CombatEngine(mage, 11223);
        mageEngine.SetPlayerPosition(0f, 0f, 0f);
        var beetle = new CombatMob { Id = 4, DefId = "beetle", Name = "Giant Beetle", Level = 1, Hp = 120, MaxHp = 120, Ac = 10, DamageMin = 1, DamageMax = 2, AttackDelaySeconds = 5f, X = 3f, Y = 0f, Z = 0f };
        mageEngine.AddMob(beetle);
        bool petSummoned = false;
        for (int attempt = 0; attempt < 20 && !petSummoned; attempt++)
        {
            if (mageEngine.TryUseAbility("magician_elementaling_fire"))
                mageEngine.Tick(6.2f);
            else mageEngine.Tick(1.3f);
            petSummoned = mageEngine.Pet is { IsAlive: true };
        }
        Check(petSummoned, "Magician pet was not summoned");
        if (mageEngine.Pet != null)
        {
            int beetleHp = beetle.Hp;
            mageEngine.CommandPetAttack(beetle);
            for (int i = 0; i < 100 && beetle.Hp == beetleHp; i++) mageEngine.Tick(0.1f);
            Check(beetle.Hp < beetleHp, "pet did not damage the target");
            Check(mageEngine.Pet.Target == beetle, "pet did not keep its attack target");
        }

        // 5) Skill caps, fizzle, instrument multipliers and a forced skill-up.
        Check(SkillDatabase.GetCap("MONK", 50, SkillDatabase.SafeFall) == 200, "Monk Safe Fall cap should be 200");
        Check(SkillDatabase.GetCap("WIZARD", 50, SkillDatabase.Evocation) == 235, "Wizard Evocation cap should be 235");
        Check(SkillDatabase.GetCap("BARD", 1, SkillDatabase.Percussion) == 0, "Bard percussion should be unavailable before level 5");
        Check(SkillDatabase.GetCap("BARD", 5, SkillDatabase.Percussion) > 0, "Bard percussion should be available at level 5");
        Check(SkillDatabase.FizzleChance(5, 1, 75) > SkillDatabase.FizzleChance(100, 1, 100), "higher skill/stat should lower fizzle chance");
        var skillRng = new Random(777);
        CharacterState trainee = NewChar(RaceId.WoodElf, ClassId.Warrior, "Trainee");
        trainee.SetSkill(SkillDatabase.OneHandSlash, 0);
        bool raised = false;
        for (int i = 0; i < 200 && !raised; i++) raised = SkillDatabase.TrySkillUp(trainee, SkillDatabase.OneHandSlash, skillRng);
        Check(raised && trainee.GetSkill(SkillDatabase.OneHandSlash) >= 1, "TrySkillUp did not raise 1H Slash from 0");
        Check(trainee.GetSkill(SkillDatabase.OneHandSlash) <= SkillDatabase.GetCap(trainee, SkillDatabase.OneHandSlash), "skill exceeded its class/level cap");

        // 6) Merchant scrolls above level 20.
        CharacterState buyer = NewChar(RaceId.Human, ClassId.Cleric, "Buyer");
        IReadOnlyList<string> buyerAuto = ProgressionHelper.LearnAutoAbilities(buyer);
        Check(buyerAuto.All(id => AbilityDatabase.Get(id)?.Level <= 20), "auto-granted ability above level 20");
        buyer.SetLevel(24);
        Check(MerchantSpellCatalog.GetScrollsForSale("CLERIC", 24).Any(a => a.Id == "cleric_greater_healing"), "Greater Healing missing from level 24 cleric vendor list");
        Check(!buyer.KnowsAbility("cleric_greater_healing"), "level 24 spell should not be auto-known at level 24");
        bool bought = MerchantSpellCatalog.TryBuyScroll(buyer, "cleric_greater_healing", out int price);
        Check(bought && price > 0 && buyer.Inventory.AllIds().Any(id => ItemDatabase.Get(id) is { IsScroll: true } scroll && Scrolls.LessonFor(buyer, scroll)?.Id == "cleric_greater_healing"), "merchant scroll purchase put no scroll in the bags");
        Check(!buyer.KnowsAbility("cleric_greater_healing"), "a scroll should teach only when it is scribed");

        // 7) Tab targeting and screen-ray click selection.
        var candidates = new List<TargetCandidate>
        {
            new() { Id = 10, Name = "Near Front Mob", X = 0f, Y = 0f, Z = -5f },
            new() { Id = 11, Name = "Far Front Mob", X = 0f, Y = 0f, Z = -12f },
            new() { Id = 12, Name = "Near Back Mob", X = 0f, Y = 0f, Z = 4f },
            new() { Id = 13, Name = "Town Npc", X = 0f, Y = 0f, Z = -3f, IsNpc = true, IsAttackable = false },
        };
        TargetCandidate? first = TabTargetSelector.PickNext(candidates, -1, 0f, 0f, 0f, -1f);
        Check(first?.Id == 10, $"tab targeting should pick nearest front mob (got {first?.Id})");
        TargetCandidate? second = TabTargetSelector.PickNext(candidates, 10, 0f, 0f, 0f, -1f);
        Check(second?.Id == 11, $"second Tab should cycle to next front mob (got {second?.Id})");
        TargetCandidate? npc = TabTargetSelector.PickNext(candidates.Where(c => c.IsNpc).ToList(), -1, 0f, 0f, 0f, -1f);
        Check(npc?.Id == 13, "NPC should be selectable when no mobs are in range");
        TargetCandidate? Tab(params TargetCandidate[] around) => TabTargetSelector.PickNext(around, -1, 0f, 0f, 0f, -1f, TabTargetSelector.TabRangeMeters);
        Check(Tab(new TargetCandidate { Id = 14, Z = -139f })?.Id == 14, "Tab should reach a creature 139 m away");
        Check(Tab(new TargetCandidate { Id = 14, Z = -141f }) == null, "Tab should not reach a creature 141 m away");
        Check(Tab(new() { Id = 14, Z = -20f }, new() { Id = 15, Z = -60f, InCombat = true })?.Id == 15, "a fight close by should go before a nearer creature at rest");
        Check(Tab(new() { Id = 14, Z = -20f }, new() { Id = 15, Z = -120f, InCombat = true })?.Id == 14, "a distant fight should not go before a creature close by");
        List<TargetCandidate> mobCandidates = candidates.Where(c => c.IsAttackable && !c.IsNpc).ToList();
        TargetCandidate? clicked = TabTargetSelector.PickClosestToScreenRay(mobCandidates, 0.5f, 0.5f,
            0f, 1f, 0f, 0f, 0f, -1f, 1f, 0f, 0f, 0f, 1f, 0f, 60f, 1.777f, 70f);
        Check(clicked?.Id == 10, $"screen-center click should hit the nearest front candidate (got {clicked?.Id})");
        TargetCandidate? missed = TabTargetSelector.PickClosestToScreenRay(mobCandidates, 0.02f, 0.02f,
            0f, 1f, 0f, 0f, 0f, -1f, 1f, 0f, 0f, 0f, 1f, 0f, 60f, 1.777f, 70f);
        Check(missed == null, "click far from every candidate should return null");

        return errors;
    }
}

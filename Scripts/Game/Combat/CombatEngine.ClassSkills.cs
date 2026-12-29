using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using static CampCheck.Game.Combat.ClassSkills;

namespace CampCheck.Game.Combat;

// Sneaking, hiding, evading, feigning death, disarming and bandaging. What needs the zone around the character, such as picking
// pockets, is in GameplaySession.ClassSkills.cs. docs/reference/class-skills.md.
public sealed partial class CombatEngine
{
    public bool IsSneaking => _player.HasEffect(SneakEffect);
    public bool IsHidden => _player.HasEffect(HideEffect);
    /// <summary>Under any invisibility, also one that fools only the undead or animals, or hiding.</summary>
    internal bool IsGhostly => _player.IsAlive && (_player.IsInvisible || _player.HidesFromUndead || _player.HidesFromAnimals || IsHidden);
    /// <summary>Lies on the ground after feigning death, whether or not anybody was fooled.</summary>
    internal bool IsLying => _lies || _player.IsUnconscious;
    private bool _lies;
    /// <summary>What a creature has in its hand, for those who want to knock it out.</summary>
    internal Func<CombatMob, ItemDef?>? WeaponOf { get; set; }
    /// <summary>Whether a creature stands where it belongs.</summary>
    internal Func<CombatMob, bool>? IsAtHome { get; set; }

    private const float WakeSeconds = .5f, FooledMeters = 100f;
    private readonly Dictionary<CombatMob, int> _fooled = [];
    private readonly HashSet<CombatMob> _doubtful = [];
    private float _wakeIn, _lainFor;
    /// <summary>Test players get up by themselves after this long.</summary>
    internal bool HasLainLong => _lainFor >= FeignDeathSeconds;

    // ------------------------------------------------------------------------------------------------ being noticed

    /// <summary>The creature does not notice the character, because of magic, hiding or quiet feet.</summary>
    internal bool GoesUnnoticedBy(CombatMob mob)
        => mob.Overlooks(_player) || IsKin(mob) || Unseen(mob.X, mob.Z, mob.Yaw, SeesHiding(mob) && _player.Alternate.Rank(Aa.ShroudOfStealth) == 0 || mob.Profile.SeesInvisible && _player.Class != ClassId.Rogue);

    internal bool Unseen(float x, float z, float yaw, bool seesHiding = false)
        => IsHidden && !seesHiding || IsSneaking && !InFront(yaw, _playerX - x, _playerZ - z);

    internal float NoticeRange => IsSneaking ? SneakSight : 1f;

    private void EndSkill(string effect, string text) { if (_player.RemoveEffect(effect)) Message?.Invoke(text); }
    private void StopHiding() => EndSkill(HideEffect, "You are no longer hidden.");

    /// <summary>A blow, a spell or a stolen purse gives everything away.</summary>
    private void StopSneaking()
    {
        StopHiding();
        EndSkill(SneakEffect, "You stop sneaking.");
    }

    // ------------------------------------------------------------------------------------------------ using them

    /// <summary>What keeps a class skill from being tried, or null.</summary>
    private string? WhyNoSkill(AbilityDef ability, CombatEngine? ally)
    {
        if (!ability.IsClassSkill) return null;
        if (!_player.CanUse(ability)) return $"You need level {ability.Level} for {ability.Name}.";
        if (ability.HasFlag(HideFlag) && !MayMoveHidden && PlayerMoving) return "You must stand still to hide.";
        if (ability.HasFlag(EvadeFlag) && _autoAttack) return "Stop attacking before you evade.";
        if (ability.HasFlag(BindFlag)) return WhyNoBandage(ally ?? this);
        return null;
    }

    private bool MayMoveHidden => _player.Class == ClassId.Rogue && IsSneaking || NimblePercent > 0;
    /// <summary>Nimble Evasion hides those who run, without sneaking, this often.</summary>
    private int NimblePercent => _player.Alternate.Value(AaEffect.HideMoving);
    private double HideChanceNow(int skill) => HideChance(skill) * (PlayerMoving && !IsSneaking ? NimblePercent / 100.0 : 1);
    /// <summary>First Aid lets bandages heal closer to full health.</summary>
    private float BandageLimit => Math.Min(1f, BindLimit(_player.GetSkill(SkillDatabase.BindWound)) + _player.Alternate.Value(AaEffect.BindWoundLimit) / 100f);

    /// <summary>Takes care of a class skill. False for any other ability.</summary>
    private bool UseClassSkill(AbilityDef ability, CombatMob? target)
    {
        if (!ability.IsClassSkill) return false;
        int skill = _player.GetSkill(ability.SkillId);
        if (ability.HasFlag(SneakFlag)) Sneak(skill);
        else if (ability.HasFlag(EvadeFlag) && AllMobs.Any(InFightWith)) Evade(skill);
        else if (ability.HasFlag(HideFlag) || ability.HasFlag(EvadeFlag)) Hide(skill);
        else if (ability.HasFlag("feign")) TryFeignDeath(skill);
        else if (ability.HasFlag(DisarmFlag)) { if (target is { IsAlive: true }) Disarm(target, skill); }
        else if (ability.HasFlag(BindFlag)) BindWound(_castAlly ?? this, skill);
        return true;
    }

    private void Sneak(int skill)
    {
        if (IsSneaking)
        {
            EndSkill(SneakEffect, "You are as quiet as a herd of stampeding elephants.");
            return;
        }
        if (_rng.NextDouble() >= SneakChance(skill)) { Message?.Invoke("You are as quiet as a herd of stampeding elephants."); return; }
        _player.AddEffect(new ActiveEffect { Id = SneakEffect, Name = "Sneaking", Source = "Skill", SlowPct = SneakSlow, IsSnare = true, OnlySlowsFeet = true });
        Message?.Invoke("You are as quiet as a cat stalking its prey.");
    }

    private void Hide(int skill)
    {
        if (IsHidden) { StopHiding(); return; }
        if (PlayerMoving && !MayMoveHidden || _rng.NextDouble() >= HideChanceNow(skill)) { Message?.Invoke("You failed to hide yourself."); return; }
        _player.AddEffect(new ActiveEffect { Id = HideEffect, Name = "Hidden", Source = "Skill" });
        Message?.Invoke("You have hidden yourself from view.");
    }

    internal bool InFightWith(CombatMob mob) => mob.IsAlive && mob.Aggroed && TakesPart(mob);

    private void Evade(int skill)
    {
        if (_rng.NextDouble() >= EvadeChance(skill)) { Message?.Invoke("Your attempts at ducking clear of combat fail."); return; }
        float less = _player.Level * 13f;
        foreach (CombatMob mob in AllMobs.Where(InFightWith).ToList())
        {
            if (mob.IsRemote)
            {
                mob.Threat[this] = Math.Max(1f, mob.Threat.GetValueOrDefault(this) - less);
                Far?.Evade(mob, less);
            }
            else Evaded(mob, less);
        }
        Message?.Invoke("You have momentarily ducked away from the main combat.");
    }

    /// <summary>The creature hates this character less, and turns to whoever it now hates more.</summary>
    internal void Evaded(CombatMob mob, float less)
    {
        if (!mob.Aggroed || !TakesPart(mob)) return;
        float left = mob.Threat[this] = Math.Max(1f, mob.Threat.GetValueOrDefault(this) - less);
        if (!Holds(mob)) return;
        if (!mob.AggroPet && MostHatedBeside(mob, pet: false) > left) Turn(mob);
    }

    // ------------------------------------------------------------------------------------------------ feigning death

    private void TryFeignDeath(int skill)
    {
        if (_rng.NextDouble() < FeignChance(skill)) { DoFeignDeath(); return; }
        LieDown();
        Message?.Invoke($"{_player.Name} has fallen to the ground.");
    }

    private void LieDown()
    {
        _lies = true;
        StopAutoAttack();
        if (_casting != null) InterruptCast("");
        _activeSong = null;
        _melodyEnabled = false;
    }

    private void DoFeignDeath()
    {
        foreach (CombatMob gone in _fooled.Keys.Where(m => !m.IsAlive).ToList()) _fooled.Remove(gone);
        foreach (CombatMob mob in AllMobs)
        {
            if (mob.Level < RemembersFrom || !InFightWith(mob)) continue;
            _doubtful.Add(mob);
        }
        Dismount();
        LieDown();
        _feigned = true;
        _wakeIn = 0f;
        LoseAll();
        Message?.Invoke($"{_player.Name} feigns death.");
    }

    /// <summary>Gets up again. Some of those who were fooled may think better of it a moment later.</summary>
    internal void StopFeigning()
    {
        if (!_lies && !_feigned) return;
        // The server has to hear first that there is somebody to fight again.
        if (_feigned && _doubtful.Count > 0) _wakeIn = WakeSeconds;
        _lies = _feigned = false;
    }

    private void ForgetFeigning()
    {
        _lies = _feigned = false;
        _doubtful.Clear();
        _fooled.Clear();
    }

    private void TickClassSkills(float dt)
    {
        _lainFor = _lies ? _lainFor + dt : 0f;
        if (IsHidden && PlayerMoving && !MayMoveHidden) StopHiding();
        if (IsBandaging && (PlayerMoving || _autoAttack)) InterruptCast(BandageBroken);
        if (_wakeIn <= 0f || (_wakeIn -= dt) > 0f) return;
        foreach (CombatMob mob in _doubtful)
        {
            if (!mob.IsAlive || mob.IsCharmed || DistanceToPlayer(mob) > FooledMeters) continue;
            int before = _fooled.GetValueOrDefault(mob);
            _fooled[mob] = before + 1;
            if (_rng.NextDouble() < RememberChance(IsAtHome?.Invoke(mob) ?? true, before)) Anger(mob);
        }
        _doubtful.Clear();
    }

    // ------------------------------------------------------------------------------------------------ disarming

    /// <summary>Checks may set it, because an untrained hand succeeds once in a hundred tries.</summary>
    internal Random? DisarmLuck { get; set; }

    private void Disarm(CombatMob mob, int skill)
    {
        // Trying is an insult already.
        Anger(mob, 6f);
        if (mob.Effects.Any(e => e.Id == DisarmEffect) || WeaponOf?.Invoke(mob) is not { } weapon) { Message?.Invoke($"{mob.Name} has no weapon to lose."); return; }
        if ((DisarmLuck ?? _rng).NextDouble() >= DisarmChance(skill, mob.Level)) { Message?.Invoke($"You fail to disarm {mob.Name}."); return; }
        PlaceOn(mob, new ActiveEffect { Id = DisarmEffect, Name = "Disarmed", Source = "Skill", IsDebuff = true, AttackModifier = DisarmedPower, Caster = this });
        Message?.Invoke($"You knock the {weapon.Name} out of {mob.Name}'s hand!");
    }

    // ------------------------------------------------------------------------------------------------ bandaging

    private const string BandageBroken = "You stop bandaging.";
    internal bool IsBandaging => _casting?.HasFlag(BindFlag) == true;

    private string? WhyNoBandage(CombatEngine whom)
    {
        if (Bandage(_player) == null) return "You need a bandage.";
        if (PlayerMoving) return "You must stand still to bandage.";
        if (_autoAttack) return "You cannot bandage while attacking.";
        if (whom != this && DistanceTo(whom) > MeleeReachMeters) return "Your target is too far away.";
        float most = BandageLimit;
        return whom._player.Hp >= whom._player.MaxHp * most ? $"Bandages only help below {most * 100:0}% health." : null;
    }

    private void BindWound(CombatEngine whom, int skill)
    {
        if (WhyNoBandage(whom) is { } why) { Message?.Invoke(why); return; }
        _player.Inventory.Take(Bandage(_player)!);
        ItemSpent?.Invoke();
        int room = (int)(whom._player.MaxHp * BandageLimit) - whom._player.TrueHp;
        int heal = Math.Min(BindHeal(skill) * (100 + _player.Alternate.Value(AaEffect.BindWound)) / 100, Math.Max(1, room));
        if (whom.Aid is { } far) far.Heal(this, AbilityDatabase.Get(BindWoundId)!, heal);
        else heal = whom.ApplyHealing(heal, "");
        if (whom == this) { Message?.Invoke($"You bandage yourself for {heal}."); return; }
        whom.Message?.Invoke($"{_player.Name} bandages you for {heal}.");
        Message?.Invoke($"You bandage {whom._player.Name} for {heal}.");
    }

    // ------------------------------------------------------------------------------------------------ traps

    internal void HurtByTrap(int damage)
    {
        if (!_player.IsAlive || _player.IsInvulnerable) return;
        foreach (string asleep in _player.ActiveEffects.Where(e => e.IsMez).Select(e => e.Id).ToList()) _player.RemoveEffect(asleep);
        CombatText?.Invoke(null, "Damage", -Math.Min(_player.TrueHp - CharacterState.LeastHp + 1, damage));
        Message?.Invoke($"A trap hits {_player.Name} for {damage} points of damage.");
        if (_player.TakeDamage(damage)) OnCharacterDied();
        else OnPlayerDamagedDuringCast();
    }
}

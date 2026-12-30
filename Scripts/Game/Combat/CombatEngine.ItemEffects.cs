using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

// What items cast: clicks, weapon procs and poisons. The rules follow the TAKP server, written fresh for this engine.
// docs/reference/item-effects.md lists them and says where the game differs.
public sealed partial class CombatEngine
{
    private const float InstantClickSeconds = .25f;
    private const int GoodwillEffect = 19;
    /// <summary>Banishment and Disintegrate end what is not above this level.</summary>
    private const int Destroys = 41, MostDestroyed = 52;
    private const string InvulnerableMessage = "You cannot do that while nothing can harm you.";

    private ItemUse? _itemCast;
    private AbilityDef? _itemLook;
    private bool _itemHasTarget;
    private double _nextInstantClick;
    private ItemEffect? _poison;

    /// <summary>A spell carries the player to another place. The world moves the player.</summary>
    public event Action<SpellDestination>? PlayerTeleported;
    /// <summary>A spell drops the player somewhere close by. The world picks the spot.</summary>
    public event Action? PlayerShadowStepped;
    /// <summary>A charge is gone, or was free. The item may be gone with it.</summary>
    public event Action? ItemSpent;
    /// <summary>The item whose spell is being cast.</summary>
    internal string? ItemBeingCast => _casting != null && _casting == _itemLook ? _itemCast?.Item.Id : null;
    /// <summary>The teleport being cast, by spell or item, or null. Without a place it leads home.</summary>
    internal AbilityDef? TravelCast(out SpellDestination? place)
    {
        place = _casting?.Destination;
        if (_casting?.HasFlag("travel") == true) return _casting;
        if (_casting?.Spell?.Has(Evacuate) == true && _casting.TargetType != AbilityTarget.SingleAlly) { place = SafePoint?.Invoke(); return place != null ? _casting : null; }
        if (_casting == null || _casting != _itemLook || _itemCast?.Item.Click is not { } click || ItemSpells.Get(click.SpellId) is not { } spell) return null;
        place = spell.Destination;
        return place != null || spell.Has(26) ? _casting : null;
    }

    /// <summary>Where Evacuate leads to in this zone.</summary>
    internal Func<SpellDestination?>? SafePoint { get; set; }

    /// <summary>A spell takes the player home.</summary>
    public event Action? PlayerGated;
    /// <summary>A spell looks for the caster's corpse.</summary>
    public event Action? CorpseSought;
    /// <summary>A spell tells what is known about the item under the pointer.</summary>
    internal event Action? ItemIdentified;
    internal static bool Identifies(ItemDef item) => item.Click is { } click && ItemSpells.Get(click.SpellId)?.Has(Identify) == true;
    /// <summary>A spell made an item, which is already in the pack.</summary>
    public event Action<ItemDef>? ItemSummoned;

    /// <summary>The weapon carries a poison that has not gone off yet.</summary>
    public bool HasPoisonedWeapon => _poison != null;

    // ------------------------------------------------------------------------------------------------ using an item

    /// <summary>Casts what the item holds, or puts a poison on the weapon. False when nothing came of it.</summary>
    public bool TryUseItem(ItemUse use)
    {
        ItemDef item = use.Item;
        bool poison = item.IsPoison;
        if (!poison && item.Click == null) return item.IsEdible && _player.IsAlive && TryEat(use);
        ItemClick? click = item.Click;
        MobSpell? spell = ItemSpells.Get(poison ? item.Proc!.SpellId : click!.SpellId);
        if (spell == null || !_player.IsAlive) return false;
        CombatMob? target = null;
        string? problem = poison ? WhyNoPoison(item) : WhyNoUse(use, click!, spell);
        problem ??= use.Left() == 0 ? $"{item.Name} has no charges left." : null;
        if (problem == null && !poison) problem = FindTarget(spell, out target) ?? WhyNoGear(spell, target);
        if (problem != null) { Message?.Invoke(problem); return false; }

        StopFeigning();
        if (poison)
        {
            use.Spend();
            ItemSpent?.Invoke();
            bool sticks = _player.Alternate.Rank(Aa.PoisonMastery) > 0 || _rng.NextDouble() < PoisonChance(_player.GetSkill(SkillDatabase.ApplyPoison), _player.Level);
            RollSkillUp(SkillDatabase.ApplyPoison, success: sticks);
            // What was on the blade before stays when the new one does not stick.
            if (sticks) _poison = item.Proc;
            Message?.Invoke(sticks ? $"You coat your weapon with {item.Name}." : $"You fail to apply {item.Name}, and it is wasted.");
            return true;
        }

        if (click!.CastSeconds <= 0f)
        {
            if (_clock < _nextInstantClick) return false;
            _nextInstantClick = _clock + InstantClickSeconds;
            BreakInvisibility();
            StopSneaking();
            use.Spend();
            BeginWait(item, spell);
            ItemSpent?.Invoke();
            LandItemSpell(spell, target);
            return true;
        }

        if (HasActiveSong || IsSongCasting || _melodyEnabled) StopSong();
        BreakInvisibility();
        StopSneaking();
        AbilityDef look = spell.Look;
        _itemCast = use;
        _casting = _itemLook = new AbilityDef
        {
            Id = look.Id, Name = look.Name, Kind = AbilityKind.Spell, Resist = look.Resist, IsDebuff = look.IsDebuff, CastTimeSeconds = click.CastSeconds,
            TargetType = look.TargetType, DamageMax = look.DamageMax, HealMax = look.HealMax, HpPerTick = look.HpPerTick,
        };
        _castTarget = target;
        _itemHasTarget = target != null;
        _castTotal = _castRemaining = click.CastSeconds;
        Message?.Invoke($"Your {item.Name} begins to glow.");
        VisualEffect?.Invoke(_itemLook, null, true);
        return true;
    }

    private string? WhyNoUse(ItemUse use, ItemClick click, MobSpell spell)
    {
        if (use.Item.IsStaffOnly && !_player.IsStaff) return StaffShops.NotYours;
        if (_player.IsHelpless) return "You cannot act.";
        if (_player.IsInvulnerable) return InvulnerableMessage;
        if (_player.IsSilenced) return "You are silenced.";
        if (_casting is { Kind: AbilityKind.Spell }) return "You are already casting.";
        if (click.Rule == ItemClickRule.Worn && !use.Worn) return $"You must wear {use.Item.Name} to use it.";
        if (click.Rule == ItemClickRule.ByClass && !ItemDatabase.ClassFits(click.Classes, _player.Class.ToString())) return $"Your class cannot use {use.Item.Name}.";
        if (click.Rule != ItemClickRule.Anywhere && !click.UsedUp && click.CastSeconds > 0f && _player.Level < click.Level)
            return $"You must be level {click.Level} to use {use.Item.Name}.";
        if (!spell.Effects.Any(e => e.Kind == 83 ? spell.Destination != null : Works.Contains(e.Kind))) return $"{spell.Name} does nothing in this game yet.";
        if (WhyNotYet(use.Item) is { } early) return early;
        if ((WhyNoMount(spell) ?? WhyNoSummon(spell)) is { } hindrance) return hindrance;
        if (spell.PetType != "" && _pet is { IsAlive: true }) return OnePet;
        if ((spell.TargetType == PetTarget || spell.Has(68, CallCompanion)) && _pet is not { IsAlive: true }) return "You do not have a pet.";
        if (spell.Has(CallCompanion) && _pet?.Creature != null) return NotCharmed;
        // The Manastone would rather not work than kill its owner.
        int cost = spell.DurationFormula == 0 && spell.IsSelfOnly ? spell.Effects.Where(e => e.Kind == 0).Sum(e => -e.Base) : 0;
        return cost > 0 && _player.Hp <= cost ? "You do not have enough health." : null;
    }

    /// <summary>The effects that do something here, by EverQuest's numbers: at once (LandOnPlayer, LandOnMob) or for a while (SpellEffects).</summary>
    internal static bool WorksForTest(int effect) => Works.Contains(effect);
    private static readonly HashSet<int> Works = new()
    {
        0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 18, GoodwillEffect, Mounts.Summons, 20, 21, 22, 23, 24, 26, 27, 28, 29, 30, 31, 32, 33, 35, 36, 40, Destroys, 42, 46, 47, 48, 49, 50, 55, 57, 58, 59,
        63, 64, 65, 66, 68, 69, 71, 74, 77, 79, 78, 83, 85, 86, 87, 96, 97, 99, 100, 101, 110, 111, 112, 114, 115, 116, 117, 118, 121, 124, 125, 126, 127, 128, 129, 130, 131, 132, 150, 154,
        SenseUndead, SenseSummoned, SenseAnimals, TrueNorth, FlyingEye, BindSight, Sentinel, Evacuate, ChangeSize, SummonCorpse, EndRain, CallCompanion, LendVoice, ShowFamiliar, Fearless,
        Bind, Identify, RaiseSpells.Effect, Hate, Translocate, SpellEffects.Screech, SpiderKin, SilkTrail, CocoonFriend, ShareSilk, DragHere, Prismatic,
    };

    internal const int SenseUndead = 52, SenseSummoned = 53, SenseAnimals = 54, TrueNorth = 56, FlyingEye = 67, BindSight = 73, Sentinel = 76, CallHero = 82, Evacuate = 88,
        ChangeSize = 89, SummonCorpse = 91, EndRain = 93, Sacrifice = 95, Translocate = 104;
    /// <summary>The effects of spells for pets, see CombatEngine.PetSpells.cs.</summary>
    internal const int LendVoice = 75, CallCompanion = 103, ShowFamiliar = 108, Swarm = 152, Fearless = 181;
    private const int Bind = 25, Identify = 61, Hate = 92;

    /// <summary>What a spell does to the world around the character it lands on. The session sees to it.</summary>
    /// <param name="Caster">May play on another computer.</param>
    internal sealed record WorldTouch(int Kind, int Value, MobSpell Spell, AbilityDef? Ability, CombatEngine Caster);
    internal event Action<WorldTouch>? WorldTouched;
    private static readonly HashSet<int> WorldKinds = [SenseUndead, SenseSummoned, SenseAnimals, TrueNorth, FlyingEye, BindSight, Sentinel, CallHero, Evacuate, ChangeSize, SummonCorpse, EndRain, Sacrifice, Translocate];
    internal static bool NeedsSomebodyElse(AbilityDef ability)
        => ability is { TargetType: AbilityTarget.SingleAlly, Spell: { } spell } && (spell.Has(CallHero) || spell.Has(Sacrifice) || spell.Has(Translocate));

    /// <summary>How often a poison sticks to the blade: the TAKP server's own estimate.</summary>
    internal static double PoisonChance(int skill, int level) => Math.Min(.95, (skill + level) / 200.0);

    /// <summary>The first blow of a poisoned blade that hurts delivers the poison.</summary>
    private void DeliverPoison(CombatMob mob, EquipSlot hand, int damage)
    {
        if (_poison is not { } poison || hand != EquipSlot.MainHand || damage <= 0 || !mob.IsAlive || !_player.IsAlive || !StabsWith(_player.GetEquippedItem(hand))) return;
        _poison = null;
        Proc(poison, mob);
    }

    private string? WhyNoPoison(ItemDef item)
    {
        if (_player.Class != ClassId.Rogue) return "Only rogues can use poison.";
        if (SkillDatabase.GetCap(_player, SkillDatabase.ApplyPoison) == 0) return "Rogues learn to apply poison at level 18.";
        if (Training.Untaught(_player, SkillDatabase.ApplyPoison) is { } untaught) return untaught;
        if (_player.Level < item.Proc!.Level) return $"You must be level {item.Proc.Level} to use {item.Name}.";
        return StabsWith(_player.GetEquippedItem(EquipSlot.MainHand)) ? null : "You need a piercing weapon in your main hand to put the poison on.";
    }

    private void FinishItemCast(CombatMob? target)
    {
        ItemUse use = _itemCast!;
        MobSpell spell = ItemSpells.Get(use.Item.Click!.SpellId)!;
        _itemCast = null;
        _itemLook = null;
        if (use.Left() == 0 || use.Item.Click.Rule == ItemClickRule.Worn && !use.Worn) { Message?.Invoke($"{use.Item.Name} is no longer there."); return; }
        if (_itemHasTarget && WhyNoTarget(spell, target) is { } problem) { Message?.Invoke(problem); return; }
        use.Spend();
        ItemSpent?.Invoke();
        LandItemSpell(spell, target);
    }

    // ------------------------------------------------------------------------------------------------ targets

    /// <summary>Harmful spells go to the target. So does a spell that strips magic, but without a target it works on the player.</summary>
    private static bool HitsEnemies(MobSpell spell) => !spell.IsSelfOnly && (!spell.IsBeneficial || spell.Has(27));

    private string? FindTarget(MobSpell spell, out CombatMob? target)
    {
        target = null;
        if (spell.Has(GoodwillEffect)) return FriendTarget?.Invoke(spell.RangeMeters / MobClassDatabase.MetersPerUnit);
        if (!HitsEnemies(spell) || spell.IsAroundCaster || spell.IsBeneficial && Target == null) return null;
        if (WhyNoTarget(spell, Target) is { } problem) return problem;
        target = Target;
        return null;
    }

    private string? WhyNoTarget(MobSpell spell, CombatMob? target)
    {
        if (target is not { IsAlive: true }) return "You have no valid target.";
        if (!target.IsAttackable) return $"You cannot attack {target.Name}.";
        if (DistanceToPlayer(target) > spell.RangeMeters + target.BodyRadius) return "Your target is too far away.";
        if (!Sees(target)) return FacingMessage;
        return WrongKind(spell, target);
    }

    private const int AnimalTarget = 9, UndeadTarget = 10, SummonedTarget = 11, PlantTarget = 16, GiantTarget = 17, DragonTarget = 18;

    private static string? WrongKind(MobSpell spell, CombatMob mob) => (spell.OnlyKind != 0 ? spell.OnlyKind : spell.TargetType) switch
    {
        AnimalTarget when !mob.IsAnimal => $"{spell.Name} only works on animals.",
        UndeadTarget when !mob.IsUndead => $"{spell.Name} only works on the undead.",
        SummonedTarget when !mob.IsSummoned => $"{spell.Name} only works on summoned creatures.",
        PlantTarget when mob.Profile.BodyType != 25 => $"{spell.Name} only works on plants.",
        GiantTarget when mob.Profile.BodyType != 4 => $"{spell.Name} only works on giants.",
        DragonTarget when mob.Profile.BodyType != 30 => $"{spell.Name} only works on dragons.",
        _ => null,
    };

    // ------------------------------------------------------------------------------------------------ what the spell does

    internal void LandItemSpell(MobSpell spell, CombatMob? target)
    {
        if (LandGear(spell, target)) return;
        if (spell.Has(GoodwillEffect))
        {
            VisualEffect?.Invoke(spell.Look, null, false);
            Befriended?.Invoke(spell.Effects.First(e => e.Kind == GoodwillEffect).Value(_player.Level, _rng), true);
            return;
        }
        if (spell.TargetType == PetTarget)
        {
            VisualEffect?.Invoke(spell.Look, null, false);
            LandOnPet(new ClassCast(this, new AbilityDef { Id = spell.EffectId, Name = spell.Name, Kind = AbilityKind.Spell, Spell = spell }, 1f, false));
            return;
        }
        if (!HitsEnemies(spell) || spell.IsBeneficial && target == null) { LandOnPlayer(spell); return; }
        if (!spell.IsAroundCaster && spell.TargetType != AreaAroundTarget)
        {
            if (target != null) LandOnMob(spell, target);
            return;
        }
        if (!spell.IsAroundCaster && target == null) return;
        if (spell.IsAroundCaster) AreaStruck?.Invoke(spell.Look, spell.AreaMeters, false);
        var (x, y, z) = spell.IsAroundCaster ? (_playerX, _playerY, _playerZ) : (target!.X, target.Y, target.Z);
        LetRain(spell, (x, y, z), Fall);
        Fall(x, y, z);

        void Fall(float x, float y, float z)
        {
            foreach (CombatMob mob in _mobs.Where(m => m.IsAlive && m.IsAttackable && !m.IsCharmed && m.DistanceTo(x, y, z) <= spell.AreaMeters + m.BodyRadius && HasClearPath?.Invoke(x, y, z, m) != false).ToList())
            {
                if (!_player.IsAlive) return;
                LandOnMob(spell, mob);
            }
        }
    }

    internal void LandForTest(MobSpell spell) => LandOnPlayer(spell);

    /// <param name="by">The class spell behind it, or null when an item casts.</param>
    private void LandOnPlayer(MobSpell spell, ClassCast? by = null)
    {
        int level = by?.Caster.CasterLevel(by.Ability) ?? _player.Level;
        bool instant = spell.DurationFormula == 0;
        if (by == null) VisualEffect?.Invoke(spell.Look, null, false);
        if (spell.OnYou != "" && by?.Pulse != true) Message?.Invoke(spell.OnYou);
        if (spell.PetType != "") { SummonItemPet(spell.PetType); return; }
        if (spell.Destination is { } place && !spell.Has(Translocate)) { PlayerTeleported?.Invoke(place); return; }
        // More health at most comes before what fills it.
        ActiveEffect? lasting = by != null ? by.Caster.LastingPart(by, _player.Level, onPlayer: true) : SpellEffects.Build(spell, level, level, onPlayer: true, _rng);
        if (lasting != null)
        {
            if (by == null) lasting.Source = "Item";
            if (lasting.IllusionRace != 0 && (by == null || by.Caster == this) && !LesserIllusions.Contains(spell.Name) && _player.Alternate.Rank(Aa.PermanentIllusion) > 0)
            {
                lasting.OutlastsZoning = true;
                lasting.DurationSeconds = lasting.RemainingSeconds = KeptIllusionSeconds;
            }
            if (!_player.AddEffect(lasting))
            {
                if (by is not { Pulse: true } && !(by is { Ability.IsSong: true } && by.Caster._melodyEnabled)) (by?.Caster ?? this).Message?.Invoke(NoHold);
                return;
            }
            if (lasting.IllusionRace != 0) Cure(e => e.IllusionRace != 0 && e.Id != lasting.Id);
            if (!CanSit(lasting.IllusionRace)) Dismount();
            if (lasting.IsInvulnerable) StopAutoAttack();
            if (lasting.MountSpell != 0) StandUp();
        }
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(level, _rng);
            switch (fx.Kind)
            {
                case 0 when !instant: break;
                case 0 or 79:
                    if (value > 0 && by != null) by.Caster.HealFriend(this, by.Ability, by.Scaled(value + value * by.Caster.Focus(MoreHealing, by.Ability) / 100));
                    else if (value > 0) ApplyHealing(value, spell.Name);
                    else if (value < 0) { Show(null, "Damage", -Math.Min(_player.TrueHp - CharacterState.LeastHp + 1, -value), by != null && by.Caster != this ? Of(by.Caster._player.Name, spell.Name) : spell.Name); _player.TakeDamage(-value); }
                    break;
                case HealShare:
                    int share = Math.Min(fx.Max, _player.MaxHp * fx.Base / 100);
                    if (by != null) by.Caster.HealFriend(this, by.Ability, share);
                    else ApplyHealing(share, spell.Name);
                    break;
                case 15 when instant: _player.RestoreMana(value); break;
                case 20 when instant: Cure(e => e.IsBlind); break;
                // EverQuest counts fatigue, so less of it is more endurance.
                case 24 when instant: _player.RestoreEndurance(-value); break;
                case Bind: PlayerBound?.Invoke(); break;
                case Identify: ItemIdentified?.Invoke(); break;
                case RaiseSpells.Effect: if (RaiseSpells.Of(spell) is { } raise) CorpseRaised?.Invoke(raise); break;
                case 26: PlayerGated?.Invoke(); break;
                case 27: DispelSelf(value); break;
                case 32: SummonItem(fx.Base); break;
                case 35 when value < 0: Cure(e => e.DiseaseCounters > 0 && (e.DiseaseCounters += value) <= 0); break;
                case 36 when value < 0: Cure(e => e.PoisonCounters > 0 && (e.PoisonCounters += value) <= 0); break;
                case 116 when value < 0: Cure(e => e.CurseCounters > 0 && (e.CurseCounters += value) <= 0); break;
                case 42: PlayerShadowStepped?.Invoke(); break;
                case 68: ReclaimPet(); break;
                case CallCompanion: CallPet(); break;
                case 74: DoFeignDeath(); break;
                case 101: ApplyHealing(_player.MaxHp, spell.Name); break;
                case 77: CorpseSought?.Invoke(); break;
                case 154: Cure(e => e.IsDebuff); break;
                default:
                    if (WorldKinds.Contains(fx.Kind)) WorldTouched?.Invoke(new WorldTouch(fx.Kind, value, spell, by?.Ability, by?.Caster ?? this));
                    break;
            }
        }
    }

    // Permanent Illusion does nothing for these.
    private static readonly string[] LesserIllusions = ["Minor Illusion", "Illusion: Tree"];
    private const float KeptIllusionSeconds = 60000f;

    private void Cure(Func<ActiveEffect, bool> cured)
    {
        foreach (string id in _player.ActiveEffects.Where(e => !e.IsWorn && cured(e)).Select(e => e.Id).ToList()) _player.RemoveEffect(id);
    }

    private void LandOnMob(MobSpell spell, CombatMob mob, ClassCast? by = null)
    {
        VisualEffect?.Invoke(by?.Ability ?? spell.Look, mob, false);
        if (WrongKind(spell, mob) != null || TooFarForSpells(mob, spell.Name)) return;
        if (mob.Profile.Has(MobSpecial.MagicImmune) || mob.IsShielded)
        {
            Anger(mob);
            Message?.Invoke($"{mob.Name} is immune to magic.");
            return;
        }
        int level = CasterLevel(by?.Ability);
        int strength = mob.Profile.Resists.Count == 0 ? 100
            : SpellStrength(spell.Resist, mob.Resist(spell.Resist), level, mob.Level, spell.ResistAdjust, spell.IsDirectDamage, targetIsPlayer: mob.IsDuelist, spell.IsLifetap);
        if (strength <= 0)
        {
            Anger(mob);
            Message?.Invoke($"{mob.Name} resisted your {spell.Name}!");
            CombatText?.Invoke(mob, "Resist", 0);
            return;
        }
        if (spell.OnOther != "" && by?.Pulse != true) Near(mob, mob.Name + spell.OnOther);

        if (spell.Has(Destroys))
        {
            if (mob.Level <= MostDestroyed && !mob.IsDuelist) { Banish(mob); return; }
            Message?.Invoke($"{mob.Name} is too powerful for {spell.Name}.");
        }
        int damage = 0;
        bool forgets = false;
        int hate = 0;
        foreach (MobSpellEffect fx in spell.Effects)
        {
            int value = fx.Value(level, _rng);
            if (fx.Kind == 63) forgets |= Roll(value);
            if (fx.Kind is 0 or 79 && value < 0 && (spell.DurationFormula == 0 || fx.Kind == 79)) damage += Math.Max(1, -value * strength / 100);
            else if (fx.Kind == 0 && value > 0 && spell.DurationFormula == 0) HealMob(mob, value, spell.Name);
            else if (fx.Kind == 15 && spell.DurationFormula == 0 && value < 0) TakeMana(mob, -(by?.Scaled(value) ?? value));
            else if (fx.Kind == 27) DispelMob(mob, value);
            else if (fx.Kind == Hate) hate += value;
            else if (fx.HasLevelLimit && mob.Level > fx.LevelLimit) Message?.Invoke($"{mob.Name} is too powerful for {spell.Name}.");
        }
        int focused = 0;
        if (by != null) (damage, focused) = (by.Scaled(damage), by.Scaled(damage) * Focus(MoreDamage, by.Ability) / 100);
        else if (SoulBlows.Contains(spell.Id)) damage += damage * _player.Alternate.Value(AaEffect.WeaponSpellDamage) / 100;
        damage = Fury(damage, spell, by?.Ability, focused);
        ActiveEffect? lasting = by != null ? LastingPart(by, mob.Level, onPlayer: mob.IsDuelist) : SpellEffects.Build(spell, level, mob.Level, onPlayer: mob.IsDuelist, _rng);
        if (lasting != null && TrimForImmunity(mob, lasting))
        {
            lasting.Caster = this;
            // Kind spells such as a calming one count as harm to a creature that hates the caster.
            if (by != null) lasting.IsDebuff = true;
            bool holds = PlaceOn(mob, lasting);
            if (holds && lasting.IsCharm) { BeginCharm(mob); return; }
            if (holds && by != null) NoteSpell(mob, lasting);
            if (!holds) Message?.Invoke(NoHold);
            else if (by != null && spell.IsLifetap) TakeOpposite(lasting);
            SyncHpBonus(mob);
            if (mob.IsControlled && mob.Casting != null) InterruptMobCast(mob);
        }
        if (forgets) { Lose(mob); Message?.Invoke($"{mob.Name} forgets you."); return; }
        if (lasting?.IsLull != true) Anger(mob, hate + (lasting != null ? EffectThreat(lasting) : hate < 0 ? 0f : 1f));
        if (damage <= 0) return;
        int taken = Math.Min(damage, mob.Hp);
        DamageMob(mob, damage, spell.Name, jolts: !spell.Has(RootEffect));
        if (spell.IsLifetap && _player.IsAlive) ApplyHealing(taken, spell.Name);
    }

    /// <summary>The creature is gone without a reward for anybody.</summary>
    internal void Banish(CombatMob mob)
    {
        if (!mob.IsAlive || mob.Level > MostDestroyed || mob.DebugUnkillable) return;
        if (mob.IsRemote) Far?.Banish(mob);
        else (_world ?? this).DismissMob(mob);
    }

    private void DispelMob(CombatMob mob, int strength)
    {
        if (mob.Profile.Has(MobSpecial.DispelImmune) || mob.Effects.FirstOrDefault(e => !e.IsDebuff) is not { } buff || !Roll(50 + strength * 5)) return;
        mob.Effects.Remove(buff);
        if (mob.IsRemote) Far?.Dispel(mob, buff);
        SyncHpBonus(mob);
        Message?.Invoke($"{mob.Name} loses {buff.Name}.");
    }

    /// <summary>Takes the first timed effect, good or bad.</summary>
    private void DispelSelf(int strength)
    {
        if (_player.ActiveEffects.FirstOrDefault(e => !e.IsPermanent && e.Id != Experience.ExhaustionEffect && Discipline.Of(e.Id) == null) is not { } effect || !Roll(50 + strength * 5)) return;
        _player.RemoveEffect(effect.Id);
        Message?.Invoke($"{effect.Name} fades.");
    }

    /// <summary>A spell that only brings Lore items the player has already.</summary>
    private string? WhyNoSummon(MobSpell spell)
    {
        var brings = spell.Effects.Where(e => e.Kind == 32).Select(e => ItemDatabase.Get(DroppedItems.FindId(e.Base) ?? "")).OfType<ItemDef>().ToList();
        return brings.Count > 0 && brings.All(i => _player.Inventory.Refuses(i.Id)) ? brings[0].AlreadyOwned : null;
    }

    private void SummonItem(int eqItem)
    {
        if (ItemDatabase.Get(DroppedItems.FindId(eqItem) ?? "") is not { } item) return;
        if (!_player.Inventory.Grant(item.Id)) { Message?.Invoke(item.AlreadyOwned); return; }
        Message?.Invoke($"You summon {item.Name}.");
        ItemSummoned?.Invoke(item);
    }

    private void SummonItemPet(string type)
    {
        if (ItemSpells.Pet(type) is { } pet && _pet is not { IsAlive: true }) SummonCreature(PetState.FromItem + type, type, pet);
    }

    /// <summary>Sends the pet back for most of the mana its spell costs, less when it is hurt.</summary>
    private void ReclaimPet()
    {
        if (_pet is not { IsAlive: true } pet) return;
        float cost = pet.IsFromItem ? ItemSpells.All.Values.FirstOrDefault(s => PetState.FromItem + s.PetType == pet.TemplateId)?.Mana ?? 0
            : AbilityDatabase.All.FirstOrDefault(a => a.PetTemplateId == pet.TemplateId)?.ManaCost ?? 0f;
        _player.RestoreMana((int)(cost * Math.Min(Math.Max(75, _player.Alternate.Most(AaEffect.Reclaim)), pet.Hp * 100 / Math.Max(1, pet.MaxHp)) / 100f));
        Message?.Invoke($"{pet.Name} returns to where it came from.");
        DismissPet();
    }

    /// <summary>
    /// A spell of invisibility ends as a whole. A song only loses that part: the rest of Selo's Song of Travel stays. In EverQuest all of it ends.
    /// </summary>
    /// <param name="sung">A song that is being started. One that helps leaves the invisibility of other songs alone, so that Melody can go round.</param>
    private void BreakInvisibility(AbilityDef? sung = null)
    {
        StopHiding();
        bool spares = sung is { IsSong: true, TargetsEnemy: false };
        bool Hides(ActiveEffect e) => (e.IsInvisible || e.HidesFromUndead || e.HidesFromAnimals) && !(spares && IsSung(e));
        if (!_player.ActiveEffects.Any(Hides)) return;
        foreach (ActiveEffect song in _player.ActiveEffects.Where(e => Hides(e) && IsSung(e) && (e.IsLevitating || e.RunSpeedPct > 0f)))
            song.IsInvisible = song.HidesFromUndead = song.HidesFromAnimals = false;
        Cure(Hides);
        Message?.Invoke("You appear.");
    }

    private static bool IsSung(ActiveEffect e) => e.Id.StartsWith("song:", StringComparison.Ordinal);

    // ------------------------------------------------------------------------------------------------ procs

    /// <summary>
    /// Every swing may set off the weapon's spell, whether it hits or not. Slow weapons and high dexterity help:
    /// at 100 dexterity it is about once or twice a minute with any weapon.
    /// </summary>
    internal static float ProcChance(int dexterity, int weaponDelay)
        => (0.0004166667f + 1.1437908496732e-5f * Math.Clamp(dexterity, 0, 255)) * weaponDelay;

    /// <summary>What a blessed weapon casts. For shadow knights it is always the spell with the next number.</summary>
    internal int BlessingOf(int spell) => _player.Class == ClassId.ShadowKnight && ProcSpell(spell + 1) != null ? spell + 1 : spell;

    private void TryWeaponProc(CombatMob mob, EquipSlot hand)
    {
        ItemDef? weapon = _player.GetEquippedItem(hand);
        if (weapon is not { IsWeapon: true } || !mob.IsAlive || !_player.IsAlive || _player.IsSilenced) return;
        int dexterity = _player.GetStat(StatId.Dexterity);
        float chance = ProcChance(dexterity, weapon.WeaponDelay);
        if (hand == EquipSlot.MainHand)
            foreach (int spell in _player.ActiveEffects.Where(e => e.ProcSpell > 0).Select(e => e.ProcSpell).ToList())
                if (mob.IsAlive && _rng.NextSingle() < chance) Proc(new ItemEffect(BlessingOf(spell), 0), mob);
        if (mob.IsAlive && RaidGear.Is(weapon, RaidGear.Leg) && _rng.NextSingle() < chance) TryLink(mob);
        if (weapon.Proc is not { } proc || !mob.IsAlive || _rng.NextSingle() >= chance) return;
        if (_player.Level < proc.Level) { Message?.Invoke("Your will is not sufficient to command this weapon."); return; }
        Proc(proc, mob);
    }

    private void Proc(ItemEffect proc, CombatMob mob)
    {
        if (ProcSpell(proc.SpellId) is { } spell) LandItemSpell(spell, mob);
    }

    internal static MobSpell? ProcSpell(int id) => ItemSpells.Get(id) ?? ClassSpells.Get(id)?.Spell ?? AlternateAbilities.Spell(id);
}

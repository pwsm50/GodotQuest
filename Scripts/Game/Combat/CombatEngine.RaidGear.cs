using System;
using System.Collections.Generic;
using System.Linq;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Game.Combat;

/// <summary>What the loot of this game's own raid bosses does to another player.</summary>
internal enum SilkHelp { Cocoon, Tie, Untie, Share }

// What the loot of this game's own raid bosses does. EverQuest has none of it. Whatever touches a creature goes there as an effect, so that
// a server spreads it by itself. docs/reference/raid-gear.md.
public sealed partial class CombatEngine
{
    /// <summary>The kinds of effects in RaidGear.json. EverQuest's end far below.</summary>
    internal const int SpiderKin = 1001, SilkTrail = 1002, CocoonFriend = 1003, ShareSilk = 1004, DragHere = 1005, Prismatic = 1020;

    internal const string EggsEffect = "gear:eggs", LinkEffect = "gear:link", HairsEffect = "gear:hairs", BusyEffect = "gear:busy", TrailEffect = "gear:trail",
        SilkEffect = "gear:silk", TieEffect = "gear:tie", CocoonEffect = "gear:cocoon", WrappedEffect = "gear:wrapped";

    internal const int EggsToHatch = 8, EggDamage = 160, EggPercent = 25;
    internal const float EggSeconds = 60f, EggsAgainSeconds = 45f;
    internal const int LinkPercent = 25, LinkMost = 500;
    internal const float LinkSeconds = 12f, LinkMeters = 15f;
    internal const int HairsMiss = 20, HairsMissBoss = 10;
    internal const float HairsMeters = 6f, HairsSeconds = 10f, HairsAgain = 60f;
    internal const int SilkMost = 150;
    internal const float SilkSeconds = 30f;
    internal const int BroodMost = 3;
    internal const float BroodSeconds = 45f, BroodMemory = 3f;
    internal const int SkinHealth = 10;
    internal const float SkinMeters = 5f, SkinBusy = 4f, SkinReach = 8f, SkinAgain = 1800f;
    internal const int TrailSnare = 40;
    internal const float TrailSnareSeconds = 6f;
    internal const float StillSeconds = 10f, StillShare = .5f;
    internal const float FriendMeters = 20f, SnapMeters = 30f, TieSeconds = 180f;
    internal const int SharePercent = 20, CocoonHeal = 40;
    internal const float CocoonSeconds = 6f, CocoonAgain = 600f;
    private const string HairsTimer = "gear:hairs", SkinTimer = "gear:skin", WrapTimer = "gear:wrap";

    /// <summary>The player left an empty skin behind. The world moves them aside.</summary>
    internal event Action? SkinShed;
    /// <summary>The player lays a trail of web from now on.</summary>
    internal event Action? TrailBegun;
    /// <summary>Silk wraps the player.</summary>
    internal event Action? Wrapped;
    /// <summary>A creature is dragged to this character. The world moves it.</summary>
    internal event Action<CombatMob, CombatEngine>? MobDragged;
    /// <summary>On a server: the damage being done now is more than the player's game knows of, although it began with their blow.</summary>
    internal bool Carries { get; private set; }

    private float _stillFor, _gearLook, _wrappedFor;
    private (float X, float Y, float Z) _stoodAt;
    /// <summary>What still has a spell of this character on it, and until when.</summary>
    private readonly Dictionary<CombatMob, double> _spellbound = new();

    internal bool Wears(EquipSlot slot, int item) => _player.GetEquippedItem(slot) is { } worn && RaidGear.Is(worn, item);
    private static bool IsBoss(CombatMob mob) => mob.Raid != null || mob.IsTuned || mob.IsBoss;
    private static ActiveEffect Gear(string id, string name, float seconds, bool harms) => new()
    { Id = id, Name = name, Source = "Gear", IsDebuff = harms, IconGlyph = name[..1], DurationSeconds = seconds, RemainingSeconds = seconds };

    private static ActiveEffect Counted(ActiveEffect effect, int count) { effect.Count = count; return effect; }

    // ------------------------------------------------------------------------------------------------ using it

    private static string WaitOf(ItemDef item) => "item:" + item.Id;
    /// <summary>Seconds until an item can be used again, and which part of the wait that is.</summary>
    internal (float Seconds, float Share) ItemWait(ItemDef item) => (GetCooldownRemaining(WaitOf(item)), GetCooldownShare(WaitOf(item)));

    private string? WhyNotYet(ItemDef item)
    {
        if (!RaidGear.IsOwn(item)) return null;
        if (_player.Level < item.Click!.Level) return $"You must be level {item.Click.Level} to use {item.Name}.";
        float wait = GetCooldownRemaining(WaitOf(item));
        return wait <= 0f ? null : $"{item.Name} is ready again in {(wait >= 60f ? $"{MathF.Ceiling(wait / 60f):0} minutes" : $"{MathF.Ceiling(wait):0} seconds")}.";
    }

    private void BeginWait(ItemDef item, MobSpell spell)
    {
        if (RaidGear.IsOwn(item) && spell.RecastSeconds > 0f) BeginCooldown(WaitOf(item), spell.RecastSeconds);
    }

    /// <summary>What speaks against a spell of this gear, or null.</summary>
    private string? WhyNoGear(MobSpell spell, CombatMob? target)
    {
        if (spell.Has(DragHere)) return target == null ? null : IsBoss(target) ? $"{target.Name} does not budge." : target.IsRival || target.IsDuelist ? "That works on creatures only." : null;
        if (!spell.Has(CocoonFriend) && !spell.Has(ShareSilk)) return null;
        if (AllyTarget is not { } friend || friend == this || AllyPet || Group?.Invoke().Contains(friend) != true) return "Target somebody else in your group.";
        string name = friend._player.Name;
        if (!friend._player.IsAlive) return $"{name} is dead.";
        if (DistanceTo(friend) > FriendMeters) return $"{name} is too far away.";
        if (spell.Has(CocoonFriend)) return friend._player.HasEffect(WrappedEffect) || friend.GetCooldownRemaining(WrapTimer) > 0f ? $"{name} was in a cocoon not long ago." : null;
        return _player.HasEffect(TieEffect) ? "You are tied to somebody already." : friend._player.HasEffect(TieEffect) ? $"{name} is tied to somebody already." : null;
    }

    /// <summary>True when the spell is one of this gear and has done its work.</summary>
    private bool LandGear(MobSpell spell, CombatMob? target)
    {
        if (spell.Has(SilkTrail)) { Message?.Invoke(spell.OnYou); TrailBegun?.Invoke(); return true; }
        if (spell.Has(DragHere))
        {
            if (target == null) return true;
            Message?.Invoke($"Your silk drags {target.Name} to you!");
            if (target.IsRemote) Far?.Drag(target); else Drag(target);
            Anger(target, 1f + _player.Level);
            return true;
        }
        bool cocoon = spell.Has(CocoonFriend);
        if (!cocoon && !spell.Has(ShareSilk)) return false;
        if (AllyTarget is not { } friend) return true;
        if (cocoon) Message?.Invoke($"You wrap {friend._player.Name} in silk.");
        else TieTo(friend);
        if (friend.Aid is { } far) far.Silk(this, cocoon ? SilkHelp.Cocoon : SilkHelp.Tie);
        else if (cocoon) friend.WrapIn(this);
        else friend.TieTo(this);
        return true;
    }

    internal void Drag(CombatMob mob)
    {
        if (!mob.IsAlive || IsBoss(mob)) return;
        MobDragged?.Invoke(mob, this);
    }

    // ------------------------------------------------------------------------------------------------ on creatures

    /// <summary>Every fourth hit of the Fang lays an egg. The server counts them, so that all Fangs share one clutch.</summary>
    private void TryLayEgg(CombatMob mob, EquipSlot hand)
    {
        if (!mob.IsAlive || mob.IsDuelist || !Wears(hand, RaidGear.Fang) || !Roll(EggPercent)) return;
        if (mob.IsRemote) Far?.Enchant(mob, Counted(Gear(EggsEffect, EggsName(1), EggSeconds, true), 1), false);
        else LayEgg(mob);
    }

    private static string EggsName(int eggs) => eggs == 1 ? "An egg in the wound" : $"{eggs} eggs in the wound";

    private void LayEgg(CombatMob mob)
    {
        var clutch = mob.Effects.Find(e => e.Id == EggsEffect);
        // Empty shells: nothing takes root there for a while.
        if (clutch is { Count: 0 }) return;
        int eggs = (clutch?.Count ?? 0) + 1;
        if (clutch != null) mob.Effects.Remove(clutch);
        if (eggs < EggsToHatch)
        {
            mob.Effects.Add(Counted(Gear(EggsEffect, EggsName(eggs), EggSeconds, true), eggs));
            return;
        }
        mob.Effects.Add(Gear(EggsEffect, "Empty egg shells", EggsAgainSeconds, true));
        Near(mob, $"The eggs in {mob.Name} hatch!");
        DamageMob(mob, EggDamage, "Hatching eggs");
    }

    /// <summary>The Leg ties what it strikes to the nearest other enemy in the fight.</summary>
    private void TryLink(CombatMob mob)
    {
        if (mob.IsDuelist) return;
        var other = AllMobs.Where(m => m != mob && m.IsAlive && m.Aggroed && m.IsAttackable && !m.IsDuelist && !m.IsMezzed && !m.IsCharmed && m.DistanceTo(mob.X, mob.Y, mob.Z) <= LinkMeters)
            .MinBy(m => m.DistanceTo(mob.X, mob.Y, mob.Z));
        if (other == null) return;
        Tie(mob, other);
        Tie(other, mob);
        Near(mob, $"Web ties {mob.Name} to {other.Name}.");

        void Tie(CombatMob one, CombatMob to)
        {
            var link = Counted(Gear(LinkEffect, $"Tied to {to.Name}", LinkSeconds, true), LinkMost);
            link.TiedTo = to.DefId;
            PlaceOn(one, link);
        }
    }

    /// <summary>A part of the damage goes on to the creature at the other end of the web. Never back again, and it wakes nobody.</summary>
    private void PassOn(CombatMob mob, int damage)
    {
        if (Carries || mob.Effects.Find(e => e.Id == LinkEffect) is not { Count: > 0 } link) return;
        var other = (_world ?? this)._mobs.Find(m => m.DefId == link.TiedTo);
        if (other is not { IsAlive: true, IsMezzed: false, IsCharmed: false } || !other.Aggroed) return;
        int part = Math.Min(link.Count, damage * LinkPercent / 100);
        if (part <= 0) return;
        link.Count -= part;
        Carries = true;
        try { DamageMob(other, part, "Web"); }
        finally { Carries = false; }
    }

    /// <summary>The Carapace: whoever falls below half health is harder to hit for a while.</summary>
    private void TryHairs(int before)
    {
        if (before * 2 < _player.MaxHp || _player.Hp * 2 >= _player.MaxHp || !Wears(EquipSlot.OffHand, RaidGear.Carapace) || GetCooldownRemaining(HairsTimer) > 0f) return;
        BeginCooldown(HairsTimer, HairsAgain);
        Message?.Invoke("A cloud of hairs bursts from your shield.");
        foreach (var mob in AllMobs.Where(m => m.IsAlive && m.IsAttackable && !m.IsCharmed && DistanceToPlayer(m) <= HairsMeters + m.BodyRadius).ToList())
        {
            var hairs = Gear(HairsEffect, "Hairs in the eyes", HairsSeconds, true);
            hairs.MissPct = IsBoss(mob) ? HairsMissBoss : HairsMiss;
            PlaceOn(mob, hairs);
        }
    }

    /// <summary>What is left of a creature's chance to hit.</summary>
    private static float Blinded(CombatMob mob) => mob.Effects.Count == 0 ? 1f : 1f - mob.Effects.Max(e => e.MissPct) / 100f;

    /// <summary>The Tunic: a blow that would kill finds an empty skin.</summary>
    private bool TryShed(CombatMob mob, int damage)
    {
        if (damage < _player.TrueHp || _player.DebugUnkillable || !Wears(EquipSlot.Chest, RaidGear.Tunic) || GetCooldownRemaining(SkinTimer) > 0f) return false;
        BeginCooldown(SkinTimer, SkinAgain);
        _player.SetHp(Math.Max(1, _player.MaxHp * SkinHealth / 100));
        Message?.Invoke($"{mob.Name} strikes an empty skin. You slip away.");
        foreach (var foe in AllMobs.Where(m => m.IsAlive && m.Aggroed && Holds(m) && !IsBoss(m) && !m.IsDuelist && DistanceToPlayer(m) <= SkinReach + m.BodyRadius).ToList())
        {
            var busy = Gear(BusyEffect, "Busy with an empty skin", SkinBusy, true);
            busy.IsBusy = true;
            if (PlaceOn(foe, busy) && foe.Casting != null) InterruptMobCast(foe);
        }
        SkinShed?.Invoke();
        return true;
    }

    /// <summary>A creature walks through the player's web.</summary>
    internal void Snag(CombatMob mob)
    {
        if (!mob.IsAlive || IsBoss(mob) || mob.IsDuelist || mob.Effects.Any(e => e.Id == TrailEffect && e.RemainingSeconds > TrailSnareSeconds - 1f)) return;
        var web = Gear(TrailEffect, "Sticky web", TrailSnareSeconds, true);
        (web.IsSnare, web.OnlySlowsFeet, web.SnarePct, web.SlowPct) = (true, true, TrailSnare, TrailSnare);
        if (TrimForImmunity(mob, web, tells: false) && web.IsSnare) PlaceOn(mob, web);
    }

    // ------------------------------------------------------------------------------------------------ the brood

    private void NoteSpell(CombatMob mob, ActiveEffect effect)
    {
        if (!mob.IsDuelist && effect.DurationSeconds > 0f && Wears(EquipSlot.MainHand, RaidGear.Rod)) _spellbound[mob] = Math.Max(_spellbound.GetValueOrDefault(mob), _clock + effect.DurationSeconds);
    }

    /// <summary>A creature died. With a spell of the Rod's owner on it, something digs its way out.</summary>
    private void Hatch(CombatMob mob, bool credited)
    {
        // Online its death is known a moment after the last bite of the spell.
        if (!_spellbound.Remove(mob, out double until) || !credited || until + BroodMemory < _clock || !_player.IsAlive || !Wears(EquipSlot.MainHand, RaidGear.Rod)) return;
        if (Experience.ForKill(_player, mob.Level, Experience.UsualZone, 1) <= 0) return;
        if (_servants.Count(s => s.Pet.TemplateId == Brood) >= BroodMost) return;
        int level = Math.Clamp(_player.Level - 5, 1, 50);
        _servants.Add(new Servant
        {
            Target = null, Left = BroodSeconds,
            Pet = new PetState
            {
                TemplateId = Brood, Name = "A terrorantuling", ModelCode = "spi", Level = level, Hp = level * 20, MaxHp = level * 20, DamageMin = Math.Max(1, level / 5), DamageMax = Math.Max(3, level * 3 / 5),
                AttackDelaySeconds = 2.6f, AttackTimer = .6f, Height = BroodFeet,
            },
        });
        Message?.Invoke($"A terrorantuling digs its way out of {mob.Name}.");
    }

    private const string Brood = "gear:brood";
    private const float BroodFeet = 1.4f;

    // ------------------------------------------------------------------------------------------------ silk on players

    private bool HasRune => _player.ActiveEffects.Any(e => !e.IsWorn && (e.Rune > 0 || e.SpellRune > 0));
    private bool? _aidSpins;
    private bool SpinsSilk => _aidSpins ?? (Aid == null && Wears(EquipSlot.MainHand, RaidGear.Distaff));
    /// <summary>For healing that goes to another player's game.</summary>
    internal bool HasDistaff => Wears(EquipSlot.MainHand, RaidGear.Distaff);
    internal void SpinsFrom(bool far) => _aidSpins = far;

    /// <summary>The Distaff: half of what a spell healed too much stays as silk.</summary>
    private void SpinSilk(CombatEngine friend, AbilityDef ability, int wasted)
    {
        if (wasted < 2 || ability.IsSong || !SpinsSilk || !friend._player.IsAlive || friend.HasRune) return;
        int silk = Math.Min(SilkMost, wasted / 2 + (friend._player.GetEffect(SilkEffect)?.Count ?? 0));
        friend._player.AddEffect(Counted(Gear(SilkEffect, "Silk", SilkSeconds, false), silk));
    }

    private int SoakWithSilk(int damage)
    {
        if (damage <= 0 || _player.GetEffect(SilkEffect) is not { } silk) return damage;
        int soaked = HasRune ? 0 : Math.Min(silk.Count, damage);
        silk.Count -= soaked;
        if (soaked == 0 || silk.Count <= 0) _player.RemoveEffect(SilkEffect);
        return damage - soaked;
    }

    /// <summary>Somebody wraps this character in silk.</summary>
    internal void WrapIn(CombatEngine by)
    {
        if (!_player.IsAlive || GetCooldownRemaining(WrapTimer) > 0f || Group?.Invoke().Contains(by) != true) return;
        BeginCooldown(WrapTimer, CocoonAgain);
        var cocoon = Gear(CocoonEffect, "Preserving Cocoon", CocoonSeconds, false);
        cocoon.IsInvulnerable = cocoon.IsStun = true;
        if (!_player.AddEffect(cocoon)) return;
        _player.AddEffect(Gear(WrappedEffect, "Out of the cocoon", CocoonAgain, true));
        _wrappedFor = CocoonSeconds;
        StopAutoAttack();
        Message?.Invoke($"{by._player.Name} wraps you in silk.");
        Wrapped?.Invoke();
    }

    /// <summary>The thread between two friends begins at this end.</summary>
    internal void TieTo(CombatEngine friend)
    {
        if (!_player.IsAlive || _player.HasEffect(TieEffect)) { if (_player.GetEffect(TieEffect)?.TiedTo != friend._player.Name) friend.Aid?.Silk(this, SilkHelp.Untie); return; }
        var tie = Gear(TieEffect, $"Shared Silk: {friend._player.Name}", TieSeconds, false);
        tie.TiedTo = friend._player.Name;
        if (_player.AddEffect(tie)) Message?.Invoke($"A thread of silk ties you to {friend._player.Name}.");
    }

    private CombatEngine? OtherEnd(ActiveEffect tie) => Group?.Invoke().FirstOrDefault(f => f != this && f._player.Name == tie.TiedTo);

    /// <param name="tells">The other end does not know yet.</param>
    internal void Untie(CombatEngine? friend, bool tells)
    {
        if (_player.GetEffect(TieEffect) is not { } tie || friend != null && tie.TiedTo != friend._player.Name) return;
        friend ??= OtherEnd(tie);
        _player.RemoveEffect(TieEffect);
        Message?.Invoke("The thread of silk snaps.");
        if (!tells || friend == null) return;
        if (friend.Aid is { } far) far.Silk(this, SilkHelp.Untie);
        else friend.Untie(this, false);
    }

    /// <summary>A part of the damage goes down the thread, unless it would kill at the other end.</summary>
    private int ShareWithSilk(int damage)
    {
        if (_player.GetEffect(TieEffect) is not { } tie) return damage;
        int part = damage * SharePercent / 100;
        if (part <= 0) return damage;
        if (OtherEnd(tie) is not { } friend || !friend._player.IsAlive || DistanceTo(friend) > SnapMeters || friend._player.Hp <= part) { Untie(null, true); return damage; }
        if (friend.Aid is { } far) far.Silk(this, SilkHelp.Share, part);
        else if (!friend.TakeShare(this, part)) return damage;
        return damage - part;
    }

    /// <summary>False when the thread was not there any more, or could not bear it.</summary>
    internal bool TakeShare(CombatEngine from, int part)
    {
        if (_player.GetEffect(TieEffect)?.TiedTo != from._player.Name) { from.Aid?.Silk(this, SilkHelp.Untie); return false; }
        if (!_player.IsAlive || _player.Hp <= part) { Untie(from, true); return false; }
        if (_player.IsInvulnerable) return true;
        Show(null, "Damage", -part, "Shared Silk");
        _player.TakeDamage(part);
        return true;
    }

    internal void LandForTest(AbilityDef ability, CombatMob mob) => LandOnMob(ability.Spell!, mob, new ClassCast(this, ability, 1f, false));
    internal void HurtForTest(CombatMob mob, int damage) => HurtPlayer(mob, damage, melee: true, magic: false);
    internal void ShedForTest() => SkinShed?.Invoke();

    // ------------------------------------------------------------------------------------------------ time

    /// <summary>The Boots: the character has stood in one place for long enough, and nothing fights them.</summary>
    internal bool LiesInWait => _stillFor >= StillSeconds && Wears(EquipSlot.Feet, RaidGear.Boots);

    /// <summary>How much of its usual range a creature has for this character because of what they wear.</summary>
    internal float NoticeShare(CombatMob mob) => LiesInWait && !IsBoss(mob) && !mob.IsGuard ? StillShare : 1f;

    /// <summary>Spiders take a spider for one of their own, until it attacks them.</summary>
    private bool IsKin(CombatMob mob) => mob.IsSpider && !IsBoss(mob) && _player.IsSpider;

    private void TickGear(float dt)
    {
        if (_wrappedFor > 0f)
        {
            if (_player.GetEffect(CocoonEffect) is { } cocoon) _wrappedFor = cocoon.RemainingSeconds;
            else
            {
                // Whoever gets out early gets nothing.
                if (_wrappedFor <= dt + .05f) ApplyHealing(_player.MaxHp * CocoonHeal / 100, "Preserving Cocoon", always: true);
                _wrappedFor = 0f;
            }
        }
        var (x, y, z) = _stoodAt;
        bool moved = MathF.Abs(_playerX - x) + MathF.Abs(_playerZ - z) > .3f || MathF.Abs(_playerY - y) > 1f;
        if (moved) _stoodAt = (_playerX, _playerY, _playerZ);
        bool waited = _stillFor >= StillSeconds;
        _stillFor = moved || _casting != null || _autoAttack ? 0f : _stillFor + dt;
        if ((_gearLook -= dt) > 0f) { TellWaiting(waited); return; }
        _gearLook = .5f;
        if (_stillFor > 0f && AllMobs.Any(m => m.IsAlive && m.Aggroed && TakesPart(m))) _stillFor = 0f;
        TellWaiting(waited);
        if (_player.GetEffect(TieEffect) is { } tie && (OtherEnd(tie) is not { } friend || !friend._player.IsAlive || DistanceTo(friend) > SnapMeters)) Untie(null, true);
        if (_spellbound.Count > 0) foreach (var gone in _spellbound.Where(s => s.Value + 30 < _clock).Select(s => s.Key).ToList()) _spellbound.Remove(gone);
    }

    private void TellWaiting(bool before)
    {
        bool now = _stillFor >= StillSeconds;
        if (now != before && Wears(EquipSlot.Feet, RaidGear.Boots)) Message?.Invoke(now ? "You lie in wait." : "You no longer lie in wait.");
    }
}

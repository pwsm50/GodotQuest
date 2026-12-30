using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The Sleeper stirs when his fourth warder dies and wakes half an hour later, once in a world. Omens tell everybody, see GameplaySession.Omens.cs. He kills his way out of the tomb, comes to Skyshrine and empties it, and is
// gone. Whoever runs the zone does this: the server, or the game of somebody who plays alone. Everybody else sees creatures come and go.
// docs/reference/sleepers-tomb.md.
public partial class GameplaySession
{
    /// <summary>What he does to other creatures, against what he does to players, and what part of their blows he feels.</summary>
    private const int AwakeBlows = 7, AwakeShrugs = 25;
    private const float AgainSeconds = 30f, HuntMeters = 32f, HuntHeight = 14f, GivesUpSeconds = 20f, CalmSeconds = 30f;
    /// <summary>So long he hunts whatever lives beside his way. After that he only goes on.</summary>
    private const float TombHuntSeconds = 20 * 60, ShrineHuntSeconds = 50 * 60;
    /// <summary>In a copy: he is awake, and he has got away.</summary>
    private const int PassedAwake = Awakening.Sleeper, PassedAway = -Awakening.Sleeper;

    private Awakening.Book _awakening = new();
    private SpawnedNpc? _awake;
    private float _awakeCheck, _awakeCalm, _awakeAge, _awakeNote, _wakeIn = -1f, _comesIn = -1f;
    private readonly Dictionary<string, float> _notWorthIt = new();
    private long _heardAwake, _warnedFor;
    private bool _warnedLate;
    private bool InTomb => _world.ZoneCode == Awakening.Tomb;
    private bool InOpenWorld => _world.Copy == null && Online == null;

    internal SpawnedNpc? AwakeSleeper => Content.Npcs.FirstOrDefault(n => n.IsAlive && Awakening.IsAwake(n));
    internal Awakening.Book AwakeningForTest => _awakening;

    private void BeginAwakening()
    {
        if (InOpenWorld && (IsServer || !_opts.SelfTest || CharacterSave.TestFolder != null)) _awakening = Awakening.Of(_serverFolder ?? WorldSave.DirectoryPath, fresh: !IsServer);
        _heardAwake = _awakening.WokeMs;
        if (InTomb && _world.Copy != null)
        {
            if (!_passed.Contains(PassedAwake)) return;
            RemoveBosses([Awakening.Sleeper]);
            // The raid was beaten or went home. He is still in there until he finds the way out.
            if (!_passed.Contains(PassedAway) && !Fallen.Contains(Awakening.Sleeper)) Quests!.Later(() => WakeSleeper(again: true));
        }
        else if (InTomb && _awakening.WokeMs > 0) RemoveBosses([.. Awakening.Warders, Awakening.Sleeper]);
        else if (InTomb && _awakening.IsStirring) RemoveBosses(Awakening.Warders);
        else if (_world.ZoneCode == Awakening.Shrine && InOpenWorld && IsShrineDead) Desert();
    }

    private void TickAwakening(float dt)
    {
        _awakeAge += dt;
        if ((_awakeCheck += dt) < .5f) return;
        dt = _awakeCheck;
        _awakeCheck = 0f;
        if (_awake is { IsAlive: true }) Hunt(_awake, dt);
        if (InTomb) TickTomb(dt);
        else if (InOpenWorld && _world.ZoneCode == Awakening.Shrine) TickShrine(dt);
        if (InTomb || !InOpenWorld || _heardAwake == _awakening.WokeMs) return;
        _heardAwake = _awakening.WokeMs;
        if (_heardAwake == 0) return;
        foreach (int type in Awakening.Listeners)
            foreach (var dragon in Quests!.OfType(type).ToList()) Quests.Later(() => Quests.Signal(dragon, 1));
    }

    // ------------------------------------------------------------------------------------------------ the tomb

    private void TickTomb(float dt)
    {
        if (_awake == null && AwakeSleeper is { } risen && IsScripted(risen))
        {
            (_awake, _awakeAge, _wakeIn) = (risen, 0f, -1f);
            WriteAwake();
            RemoveSleepers();
            WorldChanged?.Invoke();
            return;
        }
        if (_awake is { } he)
        {
            if (he.IsAlive)
            {
                _awakening.SeenMs = Awakening.Now;
                if ((_awakeNote += dt) >= 60f && _world.Copy == null) { _awakeNote = 0f; _awakening.Keep(); }
                return;
            }
            _awake = null;
            if (_awakening.OverMs > 0 || Fallen.Contains(Awakening.Sleeper)) return;
            // Nobody killed him, so he has reached the end of his way.
            Say(UI.ChatKind.Shout, "A roar fades into the distance. Kerafyrm has left his tomb.");
            if (_world.Copy != null) { _passed.Add(PassedAway); Changed = true; }
            else { _awakening.LeftMs = Awakening.Now; _awakening.Keep(); }
            WorldChanged?.Invoke();
            return;
        }
        bool woken = _world.Copy != null ? _passed.Contains(PassedAwake) : _awakening.WokeMs > 0;
        bool sleeps = Content.Npcs.Any(n => n.IsAlive && n.Def.NpcTypeId == Awakening.Sleeper);
        // In the open world he may have got away while nobody was here.
        if (woken) { if (sleeps && _world.Copy == null) RemoveSleepers(); return; }
        bool stirs = _world.Copy != null ? _stirMs > 0 : _awakening.IsStirring;
        if (!stirs)
        {
            if (!sleeps || Content.Npcs.Any(n => n.IsAlive && Awakening.Warders.Contains(n.Def.NpcTypeId))) return;
            // From now on nothing holds it up, and no warder comes back.
            foreach (int warder in Awakening.Warders) Content.Barred.Add(warder);
            if (_world.Copy != null) _stirMs = Awakening.Now;
            else _awakening.Stir(Awakening.Now);
            WorldChanged?.Invoke();
        }
        long since = Awakening.Now - (_world.Copy != null ? _stirMs : _awakening.StirMs);
        if (_world.Copy != null && Awakening.OmenAt(since, Awakening.StirsInCopyMs) is >= 0 and var omen) Foretell(_stirMs, omen);
        if (since < (_world.Copy != null ? Awakening.StirsInCopyMs : Awakening.StirsMs) || (_wakeIn -= dt) > 0f) return;
        _wakeIn = AgainSeconds;
        WakeSleeper(again: !sleeps);
    }

    /// <summary>His script has just brought him. It is written down in the same moment, so that nobody finds an empty bed after leaving right then.</summary>
    private void WriteAwake()
    {
        if (_world.Copy != null) { if (_passed.Add(PassedAwake)) Changed = true; }
        else if (_awakening.WokeMs == 0)
        {
            (_awakening.WokeMs, _awakening.SeenMs) = (Awakening.Now, Awakening.Now);
            _awakening.Keep();
        }
    }

    private void WakeSleeper(bool again)
    {
        if (again && Content.Npcs.FirstOrDefault(n => n.Def.NpcTypeId == Awakening.Sleeper) is { } bed)
        {
            // The script puts him where the sleeping one lies, so he lies there for that moment.
            Content.Barred.Remove(Awakening.Sleeper);
            Content.Refill(bed);
        }
        foreach (var controller in Quests!.OfType(Awakening.Controller).ToList()) Quests.Signal(controller, 1);
    }

    /// <summary>The warders do not come back, and nobody lies down in his place.</summary>
    private void RemoveSleepers()
    {
        foreach (int type in _world.Copy == null ? [.. Awakening.Warders, Awakening.Sleeper] : new[] { Awakening.Sleeper }) Content.Barred.Add(type);
        foreach (var npc in Content.Npcs.Where(n => n.IsAlive && n.Def.NpcTypeId == Awakening.Sleeper && !Awakening.IsAwake(n)).ToList()) Content.Vanish(npc);
    }

    // ------------------------------------------------------------------------------------------------ Skyshrine

    private bool IsShrineDead => _awakening.RampageMs > 0 && !_awakening.Slain && Awakening.Now < _awakening.RampageMs + Awakening.DayMs;

    private void TickShrine(float dt)
    {
        long now = Awakening.Now;
        if (_awake is { } he)
        {
            if (he.IsAlive) return;
            _awake = null;
            _notWorthIt.Clear();
            if (_awakening.Slain) { Content.Deserted = false; return; }
            _awakening.OverMs = now;
            _awakening.Keep();
            Say(UI.ChatKind.Shout, "Silence falls over Skyshrine. Kerafyrm is gone, and nothing is left alive here.");
            Desert();
            WorldChanged?.Invoke();
            return;
        }
        if (Content.Deserted)
        {
            if (IsShrineDead) return;
            Content.Deserted = false;
            Repopulate(all: false);
            return;
        }
        long due = _awakening.DueMs(now);
        if (due == 0) { _comesIn = -1f; return; }
        if (now > due + Awakening.DayMs)
        {
            // Nobody was there to see him.
            _awakening.OverMs = now;
            _awakening.Keep();
            return;
        }
        if (now < due)
        {
            if (_warnedFor != due) { _warnedFor = due; _warnedLate = false; WarnShrine(); }
            else if (!_warnedLate && due - now < 60_000) { _warnedLate = true; WarnShrine(); }
            return;
        }
        if (IsServer && _fighters.Count == 0) return;
        // Whoever comes in later than he would have still gets a warning.
        if (_comesIn < 0f)
        {
            _comesIn = _warnedLate ? 0f : 45f;
            if (!_warnedLate) WarnShrine();
            _warnedLate = true;
        }
        if ((_comesIn -= dt) > 0f) return;
        _comesIn = -1f;
        if (_questWorld.Spawn(Awakening.Sleeper, 0, new EqPlace(-328, 447, 46, 0)) is not { } kerafyrm) return;
        (_awake, _awakeAge) = (kerafyrm, 0f);
        _awakening.RampageMs = now;
        _awakening.Keep();
        Content.Deserted = true;
        _questWorld.Speak(kerafyrm, "Children of Yelinak! You left me to rot beneath the ice. Now I have come for all of you!", Speech.Shout);
        WorldChanged?.Invoke();
    }

    private void WarnShrine()
    {
        bool first = true;
        foreach (int type in Awakening.Heralds)
        {
            if (Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.NpcTypeId == type) is not { } herald) continue;
            _questWorld.Speak(herald, first ? "BEWARE! The Sleeper has been awakened! Flee the shrine immediately, it intends death to all here!"
                : "BEWARE! BEWARE! The Sleeper has been awakened! He means death for all who remain here! Time is short, flee the Skyshrine now if you value your life!", Speech.Shout);
            first = false;
        }
    }

    /// <summary>Nobody lives here now, and nobody comes back for a while.</summary>
    private void Desert()
    {
        Content.Deserted = true;
        foreach (var npc in Content.Npcs.Where(n => n.IsAlive && !n.IsRemote && MobOf(n) is not { Owner: not null }).ToList())
        {
            EndPursuit(npc);
            if (IsScripted(npc)) _questWorld.Remove(npc, false);
            else Content.Vanish(npc, waits: false);
        }
    }

    // ------------------------------------------------------------------------------------------------ what he does

    /// <summary>The nearest creature that he can see is next. Players come first, see <see cref="TryAggro"/>.</summary>
    private void Hunt(SpawnedNpc he, float dt)
    {
        if (MobOf(he) is not { IsAlive: true } mob) return;
        _awakeCalm = mob.Aggroed ? 0f : _awakeCalm + dt;
        // A raid that has fallen begins anew.
        if (_awakeCalm >= CalmSeconds && mob.Hp < mob.MaxHp) { mob.Hp = he.CurrentHp = mob.MaxHp; mob.PlayerDamage = 0; }
        if (mob.Aggroed) return;
        var at = At(he);
        if (_pursuits.GetValueOrDefault(he.Id) is { Foe: { IsAlive: true } foe })
        {
            // Somebody behind a wall, or up where he cannot go from here.
            bool reached = at.DistanceTo(At(foe)) <= CombatEngine.MeleeRange(mob) + 1f;
            float tried = reached ? 0f : _notWorthIt.GetValueOrDefault(foe.Id) + dt;
            _notWorthIt[foe.Id] = tried;
            if (tried < GivesUpSeconds) return;
            EndPursuit(he);
        }
        if (_awakeAge > (InTomb ? TombHuntSeconds : ShrineHuntSeconds)) return;
        SpawnedNpc? next = null;
        float nearest = HuntMeters;
        foreach (var other in Content.Npcs)
        {
            if (other == he || !other.IsAlive || other.IsRemote || other.Def.IsMerchant || _notWorthIt.GetValueOrDefault(other.Id) >= GivesUpSeconds) continue;
            var there = At(other);
            float away = Planar(at, there);
            if (away >= nearest || MathF.Abs(there.Y - at.Y) > HuntHeight || MobOf(other) is { DebugUnkillable: true } or { Owner: not null } || !HasLineOfSight(he, there)) continue;
            (next, nearest) = (other, away);
        }
        if (next != null) StartQuarrel(he, next, toDeath: true);
    }

    /// <summary>Somebody has done it.</summary>
    private void EndAwakening(SpawnedNpc he)
    {
        if (IsShared || _world.Copy != null || !InOpenWorld) return;
        (_awakening.OverMs, _awakening.Slain) = (Awakening.Now, true);
        _awakening.Keep();
    }

    /// <summary>For the debug tools: as if it had never happened here.</summary>
    private void ForgetAwakening()
    {
        if (!_questsRun || !InTomb && _world.ZoneCode != Awakening.Shrine) return;
        if (AwakeSleeper is { } he) { EndPursuit(he); _questWorld.Remove(he, false); }
        (_awake, _wakeIn, _comesIn, _stirMs, Content.Deserted) = (null, -1f, -1f, 0, false);
        _notWorthIt.Clear();
        Content.Barred.ExceptWith([.. Awakening.Warders, Awakening.Sleeper]);
        if (_world.Copy == null) _awakening.Clear();
        _heardAwake = 0;
    }
}
public partial class GameplaySession
{
    internal string AwakeStateForTest => _awake is not { } he ? "" : MobOf(he) is not { } m ? "no mob" : $"hp {m.Hp}/{m.MaxHp} aggro {m.Aggroed} busy {he.Busy} casts {m.Casting?.Name} {m.CastRemaining} controlled {m.IsControlled} moves {m.CanMove} foe {_pursuits.GetValueOrDefault(he.Id)?.Foe?.Name} away {(_pursuits.GetValueOrDefault(he.Id)?.Foe is { } f ? At(he).DistanceTo(At(f)) : -1)} fleeing {m.Fleeing} age {_awakeAge}";
}

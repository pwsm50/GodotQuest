using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// What the two dragons do in the Arena. Whoever owns the zone chooses every move and says where it lands. Each game then hurts its own
// player, test players and pets, as with every other area spell. docs/reference/dragon-flight.md.
public partial class GameplaySession
{
    /// <summary>The same line is not shouted again before this.</summary>
    private const float QuietSeconds = 12f, TauntPercent = 35f;

    /// <summary>One dragon in the fight: when it can do each of its moves again, and what it is gathering for.</summary>
    private sealed class DragonMind
    {
        internal readonly float[] Wait = new float[4];
        internal DragonMove? Next;
        internal float Left;
        /// <summary>Where the head has snapped to. Everything else goes where the dragon looks when it lands.</summary>
        internal float? Aim;
        /// <summary>Whom it has shouted at for not having beaten both.</summary>
        internal CombatEngine? Hunts;
    }

    private DragonMind[] _minds = [];
    /// <summary>How many of their lines on the way in are said.</summary>
    private int _said;
    /// <summary>From the save: they were here when the zone stopped.</summary>
    private float[]? _dragonsWait;
    private bool _engaged;
    private float _near, _uneven, _quiet;
    private int _nearBlasts, _unevenBlasts;
    /// <summary>The one who is left does not heal any more.</summary>
    private int _lastHp;
    private float _taunted;

    internal bool DragonsClash => _nearBlasts > 0;
    internal bool DragonsUneven => _unevenBlasts > 0;

    private void Shout(int who, string text) { if (text != "") TellArena($"{ArenaFight.Both[who].Name} shouts, '{text}'"); }

    private readonly List<(float In, string Text)> _farewell = [];

    /// <summary>Every game lets the dragon that it sees escape speak by itself.</summary>
    private void SayFarewell(SpawnedNpc npc)
    {
        if (IsServer) return;
        int who = Array.FindIndex(ArenaFight.Both, d => d.Type == npc.Def.NpcTypeId);
        if (who < 0) return;
        foreach (var (at, far, text) in ArenaFight.Farewell[who]) _farewell.Add((at, $"{npc.Name} {(far ? "roars from far above" : "shouts")}, '{text}'"));
    }

    private void TickFarewell(float dt)
    {
        for (int i = 0; i < _farewell.Count; i++)
        {
            var (left, text) = _farewell[i];
            if ((left -= dt) > 0f) { _farewell[i] = (left, text); continue; }
            _farewell.RemoveAt(i--);
            Say(ChatKind.Shout, text);
            if (UserFolder.Test != null) Heard.Add(text);
        }
    }

    private void BeginFight()
    {
        _minds = [NewMind(), NewMind()];
        (_near, _uneven, _nearBlasts, _unevenBlasts, _lastHp, _engaged) = (0f, 0f, 0, 0, int.MaxValue, false);
        _fight!.Idle = 0f;
        TurnFight(ArenaPhase.Fighting);
        if (IsServer) Changed = true;
        else WorldChanged?.Invoke();
    }

    /// <summary>They never begin with everything at once.</summary>
    private static DragonMind NewMind()
    {
        var mind = new DragonMind();
        for (int i = 0; i < mind.Wait.Length; i++) mind.Wait[i] = 4f + i * 2.5f + Random.Shared.NextSingle() * 6f;
        return mind;
    }

    /// <summary>For the save of the zone. They are not lost when a server stops or a player leaves the private world's Arena.</summary>
    private float[]? DragonsLeft()
    {
        if (_dragonsWait != null) return _dragonsWait;
        if (_fight == null || !RunsFight || _fight.Phase == ArenaPhase.Quiet) return null;
        return _fight.Phase == ArenaPhase.Arriving ? [1f, 1f]
            : ArenaFight.Both.Select(d => Content.FindNpc(d.Id) is { IsAlive: true } npc && _combatMobs.GetValueOrDefault(npc.Id) is { IsAlive: true } mob ? (float)mob.Hp / mob.MaxHp : 0f).ToArray();
    }

    private void BringBack()
    {
        var left = _dragonsWait!;
        _dragonsWait = null;
        if (left.Length != ArenaFight.Both.Length || left.All(l => !(l > 0f)) || _fight!.Phase != ArenaPhase.Quiet) return;
        bool both = left.All(l => l > 0f);
        BeginFight();
        for (int i = 0; i < left.Length; i++)
        {
            if (!(left[i] > 0f)) continue;
            BringDragon(ArenaFight.Both[i]);
            if (both || Content.FindNpc(ArenaFight.Both[i].Id) is not { } npc || _combatMobs.GetValueOrDefault(npc.Id) is not { } mob) continue;
            _lastHp = mob.Hp = npc.CurrentHp = Math.Clamp((int)(mob.MaxHp * left[i]), 1, mob.MaxHp);
        }
    }

    // ------------------------------------------------------------------------------------------------ the owner of the zone decides

    private IEnumerable<(CombatEngine Engine, Vector3 At, string Name)> Challengers()
        => IsServer ? _fighters.Values.Where(f => f.Engine.CanFight).Select(f => (f.Engine, f.At, f.Name))
            : _bots.Where(b => b.Up).Select(b => (b.Engine, At(b.Actor), b.Actor.Name))
                .Concat(Combat.CanFight && _reviveTimer <= 0f ? [(Combat, new Vector3(Combat.PlayerX, Combat.PlayerY, Combat.PlayerZ), Character.Name)] : []);

    private void RunFight(float dt)
    {
        var alive = new List<(int Who, SpawnedNpc Npc, CombatMob Mob)>();
        for (int i = 0; i < ArenaFight.Both.Length; i++)
        {
            string id = ArenaFight.Both[i].Id;
            var npc = Content.FindNpc(id);
            if (npc is { IsAlive: true } && _combatMobs.GetValueOrDefault(id) is { } mob) alive.Add((i, npc, mob));
            else if (npc is { IsAlive: false } && _fallen.TryAdd(id, BodySeconds))
            {
                int other = 1 - i;
                if (Content.FindNpc(ArenaFight.Both[other].Id) is { IsAlive: true }) Shout(other, ArenaFight.MournLine(other));
                if (IsServer) Changed = true;
                else WorldChanged?.Invoke();
            }
        }
        if (alive.Count == 0) { EndFight(); return; }
        _quiet -= dt;
        _taunted -= dt;
        // Neither dies while the other is still strong.
        for (int i = 0; i < alive.Count; i++)
            alive[i].Mob.LeastHp = alive.Count == 2 && Percent(alive[1 - i].Mob) > ArenaFight.EvenPercent ? alive[i].Mob.MaxHp / 100 : 0;
        if (alive.Count == 1)
        {
            var mob = alive[0].Mob;
            // Rest does not heal it. Vox's own spells do.
            if (!mob.Aggroed && mob.Hp > _lastHp) mob.Hp = alive[0].Npc.CurrentHp = _lastHp;
            _lastHp = mob.Hp;
        }

        if (!alive.Any(a => a.Mob.Aggroed)) { Rest(alive, dt); return; }
        _fight!.Idle = 0f;
        if (!_engaged)
        {
            _engaged = true;
            foreach (var (who, _, _) in alive) _minds[who] = NewMind();
        }
        // Whoever fights one fights both, and whoever survives one has the other to deal with.
        // The second one takes whoever is nearest to it, so that a raid that stands ready in two halves is not mixed up at once.
        foreach (var (_, npc, mob) in alive)
            if (!mob.Aggroed && Challengers().Where(c => Planar(c.At, _ringMiddle) < ArenaFight.PunishMeters).OrderBy(c => Planar(c.At, At(npc))).Select(c => c.Engine).FirstOrDefault() is { } foe) foe.Anger(mob);
        // Those who have not beaten both need not do anything to be attacked.
        foreach (var (who, _, mob) in alive)
        {
            foreach (var guest in Challengers().Where(c => c.Engine.Unproven && (!mob.Threat.ContainsKey(c.Engine) || !(mob.Holder ?? Combat).Unproven || mob.AggroPet) && Planar(c.At, _ringMiddle) < ArenaFight.PunishMeters)) guest.Engine.Anger(mob);
            var held = mob.Holder ?? Combat;
            if (!held.Unproven || mob.AggroPet || _minds[who].Hunts == held) continue;
            _minds[who].Hunts = held;
            if (Challengers().FirstOrDefault(c => c.Engine == held).Name is { } name) Shout(who, ArenaFight.UnprovenLine(who, name));
        }
        foreach (var (who, npc, mob) in alive) TickMind(who, npc, mob, dt);
        if (alive.Count == 2) Punish(alive[0].Npc, alive[0].Mob, alive[1].Npc, alive[1].Mob, dt);
        else PunishUneven(alive[0].Who, Percent(alive[0].Mob), alive[0].Npc, null, dt);
    }

    private static float Percent(CombatMob mob) => 100f * mob.Hp / Math.Max(1, mob.MaxHp);

    /// <summary>Nobody is left. They stay, and whoever comes next finds them whole.</summary>
    private void Rest(List<(int Who, SpawnedNpc Npc, CombatMob Mob)> alive, float dt)
    {
        _fight!.Idle += dt;
        if (!_engaged || _fight.Idle < ArenaFight.RestSeconds) return;
        _engaged = false;
        (_near, _uneven, _nearBlasts, _unevenBlasts) = (0f, 0f, 0, 0);
        foreach (var (who, npc, mob) in alive)
        {
            _minds[who] = NewMind();
            mob.Effects.Clear();
            mob.Mana = mob.MaxMana;
            if (alive.Count < 2) continue;
            mob.Hp = npc.CurrentHp = mob.MaxHp;
            mob.PlayerDamage = 0;
        }
        int speaker = alive[Random.Shared.Next(alive.Count)].Who;
        Shout(speaker, ArenaFight.VictoryLine(speaker));
    }

    private void TickMind(int who, SpawnedNpc npc, CombatMob mob, float dt)
    {
        var mind = _minds[who];
        for (int i = 0; i < mind.Wait.Length; i++) mind.Wait[i] -= dt;
        if (mind.Next is { } gathers)
        {
            if ((mind.Left -= dt) > 0f) return;
            mind.Next = null;
            var (least, most) = ArenaFight.Pause(gathers);
            mind.Wait[(int)gathers] = least + Random.Shared.NextSingle() * (most - least);
            // A moment between two moves, so that each can be told from the next.
            for (int i = 0; i < mind.Wait.Length; i++) mind.Wait[i] = MathF.Max(mind.Wait[i], 1.5f);
            Move(who, npc, gathers, true, mind.Aim ?? LooksForTest ?? npc.Yaw);
            return;
        }
        // A spell takes all its attention, as at home.
        if (!mob.Aggroed || mob.IsControlled || mob.Casting != null) return;
        if (LooksForTest is { } looks) npc.Yaw = looks;
        var at = At(npc);
        var here = Challengers().ToList();
        bool Feels(DragonMove move) => here.Any(c => ArenaFight.Share(new DragonDeed((byte)who, move, true, at.X, at.Y, at.Z, npc.Yaw, 0f), c.At.X, c.At.Z) >= 1f);
        for (int i = 0; i < mind.Wait.Length; i++)
        {
            var move = (DragonMove)i;
            if (mind.Wait[i] > 0f || (move is DragonMove.Buffet or DragonMove.Rake) && !Feels(move)) continue;
            string target = "";
            mind.Aim = null;
            if (move == DragonMove.Snap)
            {
                // Anybody but the one it is fighting, if there is anybody else.
                var all = here.Where(c => Planar(c.At, at) <= ArenaFight.ConeMeters).ToList();
                var others = all.Where(c => c.Engine != (mob.Holder ?? Combat)).ToList();
                if (others.Count > 0) all = others;
                if (all.Any(c => c.Engine.Unproven)) all = all.Where(c => c.Engine.Unproven).ToList();
                if (all.Count == 0) continue;
                var chosen = all[Random.Shared.Next(all.Count)];
                target = chosen.Name;
                mind.Aim = MathF.Atan2(chosen.At.X - at.X, chosen.At.Z - at.Z);
            }
            (mind.Next, mind.Left) = (move, ArenaFight.WindUp(move));
            Tell(at, ChatKind.Emote, ArenaFight.Sign(who, move, target));
            // Not every time, or two dragons would never be quiet.
            if (_taunted <= 0f && Random.Shared.Next(100) < TauntPercent)
            {
                _taunted = QuietSeconds;
                Shout(who, ArenaFight.Taunt(who, move, target));
            }
            Move(who, npc, move, false, mind.Aim ?? npc.Yaw);
            return;
        }
    }

    private void Punish(SpawnedNpc a, CombatMob first, SpawnedNpc b, CombatMob second, float dt)
    {
        if (Planar(At(a), At(b)) < ArenaFight.TooCloseMeters)
        {
            if (_near == 0f) { int who = Random.Shared.Next(2); Shout(who, ArenaFight.Taunt(who, DragonMove.Clash, "")); }
            _near += dt;
            if (_near < ArenaFight.ClashFirst + _nearBlasts * ArenaFight.ClashEvery) return;
            // Fire and frost in turn.
            Move(_nearBlasts % 2, _nearBlasts % 2 == 0 ? a : b, DragonMove.Clash, true, 0f, ArenaFight.ClashPercent(_nearBlasts++));
            return;
        }
        if (_nearBlasts > 0) { int who = Random.Shared.Next(2); Shout(who, ArenaFight.ApartLine(who)); }
        (_near, _nearBlasts) = (0f, 0);
        float x = Percent(first), y = Percent(second);
        PunishUneven(x > y ? 0 : 1, MathF.Abs(x - y), a, b, dt);
    }

    /// <param name="healthier">Whoever has more health left.</param>
    /// <param name="b">Null when only one is left. The dead one counts as having none.</param>
    private void PunishUneven(int healthier, float apart, SpawnedNpc a, SpawnedNpc? b, float dt)
    {
        if (apart <= ArenaFight.EvenPercent)
        {
            if (_unevenBlasts > 0 && b != null) Shout(healthier, ArenaFight.EvenLine(healthier));
            (_uneven, _unevenBlasts) = (0f, 0);
            return;
        }
        if (_uneven == 0f && _quiet <= 0f) { _quiet = QuietSeconds; Shout(healthier, ArenaFight.UnevenLine(healthier)); }
        _uneven += dt;
        if (_uneven < ArenaFight.UnevenFirst + _unevenBlasts * ArenaFight.UnevenEvery) return;
        int who = b == null ? healthier : _unevenBlasts % 2;
        Move(who, b != null && who == 1 ? b : a, DragonMove.Uneven, true, 0f, ArenaFight.UnevenPercent(_unevenBlasts++));
    }

    private void Tell(Vector3 at, ChatKind kind, string text)
    {
        if (IsServer) Ear?.Told(at, kind, text);
        else Say(kind, text);
    }

    private void Move(int who, SpawnedNpc npc, DragonMove move, bool lands, float yaw, float percent = 0f)
    {
        var deed = new DragonDeed((byte)who, move, lands, npc.WorldX, npc.WorldY, npc.WorldZ, yaw, percent);
        if (IsServer) Ear?.DragonMoved(deed);
        else ShowMove(deed);
    }

    // ------------------------------------------------------------------------------------------------ every game shows it and feels it

    /// <summary>For the checks: this move comes next, and no other for a while.</summary>
    internal void HastenMove(int who, DragonMove? move)
    {
        for (int i = 0; i < 4; i++) _minds[who].Wait[i] = move == (DragonMove)i ? 0f : 600f;
        if (move != null) _minds[who].Next = null;
    }

    /// <summary>For the checks: both look this way, whoever they fight.</summary>
    internal float? LooksForTest { get; set; }

    internal void BringBackForTest(float[] left) => _dragonsWait = left;
    /// <summary>For the checks: what everybody in a private world was told about the fight.</summary>
    internal List<string> Heard { get; } = [];

    internal void PutDragon(SpawnedNpc npc, Vector3 at) => Place(npc, at);

    /// <summary>For the checks: every move as it comes.</summary>
    internal event Action<DragonDeed>? DragonActed;

    private void ShowMove(DragonDeed deed)
    {
        var dragon = ArenaFight.Both[deed.Who];
        if (Content.FindNpc(dragon.Id) is not { IsAlive: true } npc || _combatMobs.GetValueOrDefault(npc.Id) is not { } mob) return;
        Actors.ShowMove(npc, deed);
        bool fire = deed.Who == 0;
        if (deed.Lands)
        {
            var spell = MobClassDatabase.Spell(fire ? "Lava Breath" : "Frost Breath");
            var (name, damage, outward, upward) = deed.Move switch
            {
                DragonMove.Breath or DragonMove.Snap => (fire ? "Lava Breath" : "Frost Breath", ArenaFight.BreathDamage, 0f, 0f),
                DragonMove.Buffet => ("Wing Buffet", ArenaFight.BuffetDamage, 11f, 6f),
                DragonMove.Rake => ("Tail Rake", ArenaFight.RakeDamage, 7f, 4f),
                _ => (fire ? "Wildfire" : "Wild Frost", 0, 0f, 0f),
            };
            bool aimed = deed.Move is DragonMove.Breath or DragonMove.Snap;
            var look = deed.Move is DragonMove.Buffet or DragonMove.Rake ? null : spell?.Look;
            if (!aimed && look != null) Feedback.Pulses.Show(npc.Id, name, fire ? new Color(1f, .42f, .1f) : new Color(.45f, .8f, 1f), new(deed.X, deed.Y, deed.Z), MathF.Min(60f, ArenaFight.PunishMeters), false);
            Combat.DragonStrike(mob, name, aimed ? fire ? ResistType.Fire : ResistType.Cold : ResistType.None, damage, deed.Percent, look, (x, y, z) => MathF.Abs(y - deed.Y) > 60f ? 0f : ArenaFight.Share(deed, x, z), outward, upward);
        }
        DragonActed?.Invoke(deed);
    }
}

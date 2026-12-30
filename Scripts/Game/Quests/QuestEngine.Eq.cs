using CampCheck.Shared;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using MoonSharp.Interpreter;

namespace CampCheck.Game.Quests;

// The "eq." commands. The names and their arguments are the emulator's.
internal sealed partial class QuestEngine
{
    private readonly Dictionary<string, DynValue> _eqCommands = new();

    private DynValue EqCommand(string name)
    {
        if (_eqCommands.TryGetValue(name, out var known)) return known;
        return _eqCommands[name] = Command((_, a) =>
        {
            if (name is "spawn2" or "unique_spawn" or "attack" or "depop" or "depop_with_timer" or "signal" or "move_to" or "start" or "follow" or "set_global" or "create_ground_object") WouldAct = true;
            if (Eq(name, a) is { } answer) return answer;
            Complain($"eq.{name} is not built");
            return DynValue.Nil;
        });
    }

    private object? Owner => (object?)_current ?? _encounter;
    /// <summary>Whoever gives a flag for a dead boss, or a piece of the key to the Plane of Time.</summary>
    private static bool GivesFlags(Life who) => who.Script is { } script && QuestScripts.Read(script) is { } text && (text.Contains("a character flag") || text.Contains("ClientCanFlag"));
    /// <summary>Planes where a chain of creatures leads to the boss, and each of them comes only once.</summary>
    private static readonly string[] Chains = ["codecay", "bothunder", "solrotower", "poair", "poearthb"];
    /// <summary>The Mystical Arbitor of Earth. The events before him may still run out of time, and then begin anew.</summary>
    private const int Arbitor = 218375;
    /// <summary>
    /// In a private copy nothing comes back. So the next one of a chain waits however long the raid takes, and whoever gives the flag waits for
    /// everybody who should get it.
    /// </summary>
    private bool Stays(object owner, string timer, double seconds)
    {
        if (!World.IsCopy || owner is not Life who) return false;
        // The one who began the way to Fennin Ro is dead for good.
        if (timer == "fail" && World.Zone == "pofire") return true;
        if (timer != "depop" || !(seconds >= 1800 && (Chains.Contains(World.Zone) || who.Type == Arbitor) || seconds >= 600 && GivesFlags(who))) return false;
        who.Waits = true;
        World.Remember();
        return true;
    }
    private static readonly DynValue Nothing = DynValue.Nil;

    private DynValue? Eq(string name, LuaArgs a)
    {
        var npc = _current?.Npc;
        switch (name)
        {
            // ---- coming and going
            case "spawn2": return Spawn(a);
            case "unique_spawn":
                return OfType(a.Int(0)).FirstOrDefault() is { } there ? Wrap(there) : Spawn(a);
            case "spawn_from_spawn2":
                if (!Rehearses) World.FillPoint(a.Int(0));
                return Wrap(World.AtPoint(a.Int(0)));
            case "depop": Depop(a, timer: false); return Nothing;
            case "depop_with_timer": Depop(a, timer: true); return Nothing;
            case "depop_all":
                foreach (var one in a.Missing(0) ? (npc == null ? [] : [npc]) : OfType(a.Int(0)).ToList()) Remove(one, false);
                return Nothing;
            case "update_spawn_timer": if (!Rehearses) World.SetPointTimer(a.Int(0), a.Float(1) / 1000f); return Nothing;
            case "spawn_condition":
                if (Rehearses) return Nothing;
                if (JoinedZones.Holds(World.Zone, a.Text(0)))
                    World.SetCondition(JoinedZones.Find(World.Zone) is { } joined && joined.Part(a.Text(0)) is { } part ? joined.Number(part, a.Int(1)) : a.Int(1), a.Int(2));
                else if (JoinedZones.Around(a.Text(0)) is { } around) World.SetConditionIn(around.Zone.Code, around.Zone.Number(around.Part, a.Int(1)), a.Int(2));
                else World.SetConditionIn(a.Text(0).ToLowerInvariant(), a.Int(1), a.Int(2));
                return Nothing;
            case "repop_zone": if (!Rehearses) Later(World.Repop); return Nothing;

            // ---- timers and signals
            case "set_timer":
            {
                if (Rehearses || (a.Creature(2) ?? Owner) is not { } owner) return Nothing;
                _clocks.RemoveAll(c => c.Owner.Equals(owner) && c.Name == a.Text(0));
                double every = Math.Max(1, a.Number(1)) / 1000.0;
                if (Stays(owner, a.Text(0), every)) return Nothing;
                _clocks.Add(new Clock { Owner = owner, Name = a.Text(0), Every = every, Due = World.Now + every });
                return Nothing;
            }
            case "stop_timer":
            {
                object? owner = a.Creature(1) ?? Owner;
                _clocks.RemoveAll(c => c.Owner.Equals(owner) && c.Name == a.Text(0));
                return Nothing;
            }
            case "stop_all_timers": _clocks.RemoveAll(c => c.Owner.Equals(Owner)); return Nothing;
            case "pause_timer": if (Find(a) is { Left: null } running) running.Left = Math.Max(0, running.Due - World.Now); return Nothing;
            case "resume_timer":
                if (Find(a) is { Left: { } left } paused) { paused.Due = World.Now + left; paused.Left = null; }
                return Nothing;
            case "is_paused_timer": return DynValue.NewBoolean(Find(a)?.Left != null);
            case "signal":
            {
                if (Rehearses) return Nothing;
                int type = a.Int(0);
                DynValue what = a.Missing(1) ? DynValue.NewNumber(0) : a[1], data = a[3];
                if (AtTheDials(type, a.Int(1), a.Text(3))) return Nothing;
                HearTrial(type, a.Int(1), a.Text(3));
                _later.Add((World.Now + a.Number(2) / 1000.0, () =>
                {
                    foreach (var one in OfType(type).ToList()) Signal(one, what, data);
                }));
                return Nothing;
            }

            // ---- walking
            case "move_to":
                if (npc != null && !Rehearses) World.MoveTo(npc, In(new EqPlace(a.Float(0), a.Float(1), a.Float(2), a.Float(3))), !a.Missing(3), a.Flag(4));
                return Nothing;
            case "start": if (npc != null && !Rehearses) World.Walk(npc, Number(a.Int(0))); return Nothing;
            case "stop": if (npc != null && !Rehearses) World.Walk(npc, 0); return Nothing;
            case "pause": if (npc != null && !Rehearses) { npc.Halted = a.Number(0) < 1; npc.WaitTimer = a.Float(0); } return Nothing;
            case "resume": if (npc != null && !Rehearses) { npc.Halted = false; npc.WaitTimer = 0; } return Nothing;
            case "follow":
                if (_current == null || Rehearses) return Nothing;
                _current.FollowsPlayer = a.Int(0) == ClientThing.PlayerId;
                _current.Follows = _byId.GetValueOrDefault(a.Int(0));
                return Nothing;
            case "stop_follow":
                if (_current == null || Rehearses) return Nothing;
                _current.FollowsPlayer = false;
                _current.Follows = null;
                if (npc != null) npc.Errand = null;
                return Nothing;
            case "set_anim": foreach (var one in OfType(a.Int(0))) if (!Rehearses) World.Play(one, a.Int(1)); return Nothing;

            // ---- fights
            case "attack": if (npc != null && !Rehearses) World.Attack(npc); return Nothing;
            case "attack_npc_type":
                if (npc != null && !Rehearses && OfType(a.Int(0)).FirstOrDefault() is { } foe) World.AttackCreature(npc, foe);
                return Nothing;
            case "set_next_hp_event": if (_current != null) _current.NextHp = a.Int(0); return Nothing;
            case "set_next_inc_hp_event": return Nothing;

            // ---- watching a place
            case "set_proximity":
                if (_current != null) _current.Watch = (a.Float(0), a.Float(1), a.Float(2), a.Float(3), a.Float(4, float.MinValue), a.Float(5, float.MaxValue));
                return Nothing;
            case "clear_proximity": if (_current != null) { _current.Watch = null; _current.Inside.Clear(); } return Nothing;
            case "enable_proximity_say": if (_current != null) _current.WatchHears = true; return Nothing;
            case "disable_proximity_say": if (_current != null) _current.WatchHears = false; return Nothing;

            // ---- what a character's quests remember
            case "set_global": Remember(a.Text(0), a.Text(1), a.Int(2), a.Text(3)); return Nothing;
            case "target_global": Remember(a.Text(0), a.Text(1), 5, a.Text(2)); return Nothing;
            case "delete_global": if (!World.IsCopy || !ForEverybody.Contains(a.Text(0))) World.Memory.Forget(Named(a.Text(0)), _current?.Type ?? 0, ZoneId); return Nothing;
            case "get_qglobals":
            {
                int type = (a.Creature(0) ?? _current)?.Type ?? 0;
                var marks = new Table(_lua);
                foreach (var (key, value) in Marks(type)) marks[key] = value;
                return DynValue.NewTable(marks);
            }

            // ---- speech and time
            case "zone_emote": World.Announce(a.Count > 1 ? a.Text(1) : a.Text(0)); return Nothing;
            case "get_zone_time":
            {
                var time = new Table(_lua);
                time["zone_hour"] = World.Hour;
                time["zone_minute"] = World.Minute;
                time["zone_time"] = World.Hour * 100 + World.Minute;
                return DynValue.NewTable(time);
            }
            case "clock": return DynValue.NewNumber(World.Now);
            case "debug" or "discord_send" or "rain": return Nothing;

            // ---- encounters
            case "load_encounter": OpenEncounter(a.Text(0)); return Nothing;
            case "load_encounter_with_data": OpenEncounter(a.Text(0), a[1]); return Nothing;
            case "unload_encounter":
                foreach (var calls in _registered.Values) calls.Remove(a.Text(0));
                return Nothing;
            case "register_npc_event":
            {
                // The name of the encounter may be left out.
                bool named = a.Count > 3;
                int at = named ? 1 : 0;
                var key = (a.Text(at), a.Int(at + 1));
                if (!_registered.TryGetValue(key, out var calls)) _registered[key] = calls = new();
                calls[named ? a.Text(0) : _encounter ?? ""] = a[at + 2];
                return Nothing;
            }
            case "unregister_npc_event":
            {
                bool named = a.Count > 2;
                if (_registered.TryGetValue((a.Text(named ? 1 : 0), a.Int(named ? 2 : 1)), out var calls)) calls.Remove(named ? a.Text(0) : _encounter ?? "");
                return Nothing;
            }

            // ---- who and what
            case "get_entity_list": return _everyone ??= Wrap(new EveryoneThing(this));
            case "get_initiator": return _player;
            case "get_owner": return Wrap(_current);
            case "get_npc_name_by_id": return DynValue.NewString((World.Scripted?.Types.GetValueOrDefault(a.Int(0))?.Name ?? "").Replace(' ', '_'));
            case "get_zone_id": return DynValue.NewNumber(ZoneId);
            case "get_zone_short_name": return DynValue.NewString(Part?.Code ?? World.Zone);
            case "get_rule": return DynValue.NewString("");
            case "create_ground_object":
                if (!Rehearses) World.Drop(a.Int(0), In(new EqPlace(a.Float(1), a.Float(2), a.Float(3), a.Float(4))), a.Float(5, 300000) / 1000f);
                return Nothing;

            // ---- what is open
            case "is_content_flag_enabled": return DynValue.NewBoolean(a.Text(0) != "Classic_OldWorldDrops");
        }
        if (name.StartsWith("is_current_expansion_", StringComparison.Ordinal)) return DynValue.NewBoolean(EraOf(name) == Expansions.Open);
        if (name.StartsWith("is_", StringComparison.Ordinal) && name.EndsWith("_enabled", StringComparison.Ordinal)) 
        {
            // Nagafen and Vox send people away since the patch of 22 June 2000, half a year before Velious, which their scripts wait for.
            int era = EraOf(name);
            return DynValue.NewBoolean(Expansions.Has(_current != null && RaidMobs.Find(_current.Type)?.PicksFights == true ? Math.Min(era, Expansions.Kunark) : era));
        }
        return null;
    }

    private static int EraOf(string question) => question switch
    {
        _ when question.Contains("kunark", StringComparison.Ordinal) => Expansions.Kunark,
        _ when question.Contains("velious", StringComparison.Ordinal) => Expansions.Velious,
        _ when question.Contains("luclin", StringComparison.Ordinal) => Expansions.Luclin,
        _ when question.Contains("planes_of_power", StringComparison.Ordinal) => Expansions.PlanesOfPower,
        _ => Expansions.Classic,
    };

    // ---- joined zones: every script still thinks in the coordinates and numbers of the zone it was written for

    private ZonePart? Part => _current != null ? _current.Part : JoinedZones.Find(World.Zone) is { } joined ? joined.At(World.PlayerPlace.X, World.PlayerPlace.Y) : null;
    internal int ZoneId => Part is { } part ? World.NumberOf(part.Code) : World.ZoneId;
    /// <summary>From the coordinates of the script that runs to those of the zone.</summary>
    internal EqPlace In(EqPlace at) => Part is { } part ? at with { X = at.X + part.ShiftX, Y = at.Y + part.ShiftY, Z = at.Z + part.ShiftZ } : at;
    /// <summary>And back.</summary>
    internal EqPlace Out(EqPlace at) => Out(at, Part);
    private static EqPlace Out(EqPlace at, ZonePart? part) => part != null ? at with { X = at.X - part.ShiftX, Y = at.Y - part.ShiftY, Z = at.Z - part.ShiftZ } : at;
    internal int Number(int route) => Part is { } part ? JoinedZones.Find(World.Zone)!.Number(part, route) : route;

    private DynValue? _everyone;

    internal IEnumerable<SpawnedNpc> OfType(int type) => type == DialKeeper && _keeper != null ? [_keeper] : World.Living.Where(n => World.TypeOf(n) == type);

    private Clock? Find(LuaArgs a)
    {
        string name = a.Text(0);
        return _clocks.Find(c => c.Owner.Equals(Owner) && c.Name == name);
    }

    internal void Signal(SpawnedNpc npc, int what) => Signal(npc, DynValue.NewNumber(what));
    internal void Signal(SpawnedNpc npc, DynValue what, DynValue? data = null) => Fire(npc, "signal", e => { e["signal"] = what; e["data"] = data ?? DynValue.Nil; });

    private DynValue Spawn(LuaArgs a)
        => Rehearses ? _nobody : Wrap(World.Spawn(a.Int(0), Number(a.Int(1)), In(new EqPlace(a.Float(3), a.Float(4), a.Float(5), a.Float(6)))));

    private void Depop(LuaArgs a, bool timer)
    {
        var who = a.Missing(0) || a.Int(0) == 0 ? _current?.Npc : OfType(a.Int(0)).FirstOrDefault();
        if (who != null) Remove(who, timer);
    }

    internal void Remove(SpawnedNpc npc, bool timer)
    {
        if (Rehearses || !npc.IsAlive || Ignored?.Invoke(npc) == true) return;
        World.Remove(npc, timer);
        Leave(npc);
    }

    /// <param name="scope">Adds up: 1 for every creature, 2 for every character, 4 for every zone.</param>
    /// <summary>Notes that bring the next stage of a fight in Kael and in Ssraeshza Temple when the zone starts anew.</summary>
    private static readonly HashSet<string> ForEverybody = ["Idol", "Avatar", "Rhag", "Lich"];

    private void Remember(string name, string value, int scope, string lasts)
    {
        if (World.IsCopy && ForEverybody.Contains(name)) return;
        long now = World.Date, unit = lasts.Length == 0 ? 0 : char.ToUpperInvariant(lasts[0]) switch { 'S' => 1, 'M' => 60, 'H' => 3600, 'D' => 86400, 'Y' => 31536000, _ => 0 };
        long ends = unit > 0 && long.TryParse(lasts[1..], out long count) ? now + count * unit : 0;
        World.Memory.Set(Named(name), value, (scope & 1) != 0 ? 0 : _current?.Type ?? 0, (scope & 4) != 0 ? 0 : ZoneId, ends);
    }
}

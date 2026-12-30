using CampCheck.Shared;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using MoonSharp.Interpreter;

namespace CampCheck.Game.Quests;

/// <summary>One stay of a creature in the world, from its arrival to its end. Timers and marks of its script live as long.</summary>
internal sealed class Life(SpawnedNpc npc, int type, int id)
{
    public SpawnedNpc Npc { get; } = npc;
    public int Type { get; } = type;
    /// <summary>The number by which scripts find it again.</summary>
    public int Id { get; } = id;
    public bool Gone { get; set; }
    public string? Script { get; init; }
    public Dictionary<string, string> Notes { get; } = new();
    public (float X1, float X2, float Y1, float Y2, float Z1, float Z2)? Watch { get; set; }
    /// <summary>The players who stand in the place it watches, by their numbers on a server and as 0 in a private world.</summary>
    public HashSet<int> Inside { get; } = [];
    public bool WatchHears { get; set; }
    public int NextHp { get; set; }
    public bool Fought { get; set; }
    public Life? Follows { get; set; }
    public bool FollowsPlayer { get; set; }
    public bool Safe { get; set; }
    /// <summary>In a joined zone, the original one that its script knows.</summary>
    public ZonePart? Part { get; set; }
    /// <summary>In a private copy it waits for the raid, also while the copy sleeps.</summary>
    public bool Waits { get; set; }
    /// <summary>It is back after the copy slept and no longer knows whose victory it was.</summary>
    public bool Forgot { get; set; }
    /// <summary>How it walks a route that its script puts together.</summary>
    public WanderKind Wander { get; set; }
    public PauseKind Pause { get; set; }
    /// <summary>The armor a script gave it, or 0.</summary>
    public int Armor { get; set; }
}

/// <summary>
/// Runs the quest scripts of one zone. The game tells it what happens. It calls the scripts, keeps their timers
/// and signals, and passes what they do to the world. An error in a script is logged and ends only that call.
/// </summary>
internal sealed partial class QuestEngine
{
    private const float LookSeconds = .25f;
    /// <summary>The name of a route that a script put together for one creature.</summary>
    internal const string OwnRoute = "made";

    private sealed class Clock
    {
        public required object Owner;
        public required string Name;
        public double Every, Due;
        public double? Left;
    }

    private readonly Dictionary<SpawnedNpc, Life> _lives = new();
    private readonly Dictionary<int, Life> _byId = new();
    private readonly List<Clock> _clocks = [];
    private readonly List<(double Due, Action Act)> _later = [];
    private readonly Queue<Action> _queue = new();
    private readonly HashSet<string> _complaints = [];
    private double _look;
    private int _nextId = 100;

    internal QuestWorld World { get; }
    /// <summary>A rehearsal changes nothing: no timers, no signals, no creatures.</summary>
    internal bool Rehearses { get; }
    /// <summary>Scripts whose creature the game already handles by its own rules hear only talk and trades. Asked for each thing that happens.</summary>
    internal Func<SpawnedNpc, string, bool>? OnlyTalks { get; set; }
    /// <summary>Creatures that no script may touch.</summary>
    internal Func<SpawnedNpc, bool>? Ignored { get; set; }
    internal int Errors { get; private set; }
    internal event Action<string>? Complained;

    internal QuestEngine(QuestWorld world, bool rehearses = false)
    {
        World = world;
        Rehearses = rehearses;
        if (world.Zone == SecondHalf && !rehearses) _keeper = MakeKeeper();
        BuildLua();
        Load("global/script_init", "global/script_init");
        foreach (string zone in QuestScripts.Folders(world.Zone)) if (QuestScripts.Exists(zone + "/script_init")) Load(zone + "/script_init", zone + "/script_init");
    }

    // ------------------------------------------------------------------------------------------------ creatures

    internal Life LifeOf(SpawnedNpc npc)
    {
        int type = World.TypeOf(npc);
        if (_lives.TryGetValue(npc, out var life) && !life.Gone && life.Type == type) return life;
        if (life != null) End(life);
        life = new Life(npc, type, ++_nextId) { Script = Ignored?.Invoke(npc) == true ? null : QuestScripts.Find(npc == _keeper ? FirstHalf : npc.Def.HomeZone ?? World.Zone, type, npc.Name) };
        life.Part = JoinedZones.Find(World.Zone)?.Part(JoinedContent.HomeOf(World.Zone, type));
        life.Safe = MobClassDatabase.Find(type, npc.Def.HomeZone ?? World.Zone, npc.Name, npc.Def.Level).Has(MobSpecial.PlayerImmune);
        _lives[npc] = _byId[life.Id] = life;
        // Some scripts count what they hand out from the moment the creature appears.
        if (Rehearses) Fire(npc, "spawn");
        return life;
    }

    private void End(Life life)
    {
        life.Gone = true;
        if (life.Waits) World.Remember();
        _byId.Remove(life.Id);
        if (_lives.GetValueOrDefault(life.Npc) == life) _lives.Remove(life.Npc);
        _clocks.RemoveAll(c => c.Owner == life);
        _things.Remove(life);
    }

    /// <summary>Whether anything happens when this creature hears or gets something.</summary>
    internal bool Handles(SpawnedNpc npc, string happening)
    {
        var life = LifeOf(npc);
        return Handlers(life, happening).Any() || happening == "say" && (life.Type == Vortex || CreatureWords.Has(life.Type, WordsWhen.Greeted));
    }

    /// <summary>Whether an encounter waits for something from this type of creature.</summary>
    internal bool Registers(int type) => _registered.Keys.Any(k => k.Type == type);

    private IEnumerable<DynValue> Handlers(Life life, string happening)
    {
        if (_registered.TryGetValue((happening, life.Type), out var calls) || _registered.TryGetValue((happening, -1), out calls))
            foreach (var call in calls.Values.ToList()) yield return call;
        if (life.Script == null || happening is not ("say" or "trade") && OnlyTalks?.Invoke(life.Npc, happening) == true) yield break;
        if (Load(life.Script, life.Script + ":" + life.Type)?.Get("event_" + happening) is { Type: DataType.Function } own) yield return own;
    }

    /// <summary>Calls what the creature's scripts have for this. True when there was something.</summary>
    internal bool Fire(SpawnedNpc npc, string happening, Action<Table>? details = null)
    {
        var life = LifeOf(npc);
        bool any = false;
        foreach (var handler in Handlers(life, happening).ToList())
        {
            if (!any) World.Attend(npc, nearest: happening is "enter" or "exit" or "proximity_say");
            any = true;
            var e = new Table(_lua);
            e["self"] = Wrap(life);
            e["other"] = _player;
            details?.Invoke(e);
            Call(handler, e, life, $"{World.Zone} {npc.Name} ({life.Type}) {happening}");
        }
        return any;
    }

    /// <summary>For the checks: every timer of this name is up. Returns how many there were.</summary>
    internal int Hurry(string timer)
    {
        var due = _clocks.Where(c => c.Name == timer).ToList();
        foreach (var clock in due) clock.Due = World.Now;
        return due.Count;
    }

    /// <summary>For the checks: lets a creature do a line of script.</summary>
    internal void Run(SpawnedNpc npc, string lua)
    {
        var life = LifeOf(npc);
        var e = new Table(_lua);
        e["self"] = Wrap(life);
        Call(_lua.DoString($"return function(e) {lua} end"), e, life, lua);
    }

    /// <summary>For scripts that belong to the player in this zone.</summary>
    internal bool FirePlayer(string happening, Action<Table>? details = null)
    {
        bool any = false;
        foreach (string path in QuestScripts.Folders(World.Zone).Select(z => z + "/player").Append("global/player"))
        {
            if (!QuestScripts.Exists(path) || Load(path, path)?.Get("event_" + happening) is not { Type: DataType.Function } handler) continue;
            any = true;
            var e = new Table(_lua);
            e["self"] = _player;
            details?.Invoke(e);
            Call(handler, e, null, $"{path} {happening}");
        }
        if (happening == "enter_zone") ComeThroughDial();
        return any;
    }

    /// <summary>What the player has in hand at a door. EverQuest wanted some keys on the cursor, here it is enough to carry them.</summary>
    internal int InHand { get; private set; }

    private static readonly Dictionary<(string Zone, int Door), int> KeysInHand = new()
    {
        [("potranquility", 12)] = 9294, [("potranquility", 93)] = 29213, [("potranquility", 23)] = 29214, [("potranquility", 24)] = 29215,
        [("bothunder", 51)] = 9433, [("bothunder", 61)] = 9425, [("bothunder", 63)] = 9425, [("bothunder", 65)] = 9425, [("bothunder", 67)] = 9425,
        [("poair", 1)] = 28638, [("povalor", 8)] = 25596, [("povalor", 9)] = 25596,
        [("pojustice", 1)] = 31599, [("pojustice", 2)] = 31599, [("pojustice", 3)] = 31599, [("pojustice", 4)] = 31599, [("pojustice", 5)] = 31599, [("pojustice", 6)] = 31599,
    };

    internal bool ClickDoor(int door)
    {
        if (NextTrial(door)) return true;
        InHand = KeysInHand.TryGetValue((World.Zone, door), out int key) && World.Has(key) ? key : 0;
        try { return FirePlayer("click_door", e => e["door"] = Wrap(new DoorThing(this, door))); }
        finally { InHand = 0; }
    }

    // ------------------------------------------------------------------------------------------------ what happens in the world

    /// <summary>Keeps something for the next tick. Use it from inside anything that walks the spawn lists.</summary>
    internal void Later(Action act) => _queue.Enqueue(act);

    internal void Arrive(SpawnedNpc npc)
    {
        // At once, because the script that called it may already keep its number.
        if (_lives.TryGetValue(npc, out var old)) End(old);
        Later(() =>
        {
            if (!npc.IsAlive) return;
            Fire(npc, "spawn");
            Utter(npc, WordsWhen.Arrives);
        });
    }

    internal void Reach(SpawnedNpc npc, int stop) => Later(() =>
    {
        if (npc.IsAlive) Fire(npc, "waypoint_arrive", e => { e["wp"] = stop; e["gridid"] = Grid(npc); });
        // Doors open and people greet when it moves on, so the departure needs no moment of its own.
        if (npc.IsAlive) Fire(npc, "waypoint_depart", e => { e["wp"] = stop; e["gridid"] = Grid(npc); });
    });

    private readonly HashSet<SpawnedNpc> _falling = [];
    /// <summary>
    /// Has died, and its script will hear of it. Several can die at the same moment. Each of them then has to find the others that are still to
    /// come, or everyone would be the last one.
    /// </summary>
    internal void Falls(SpawnedNpc npc) => _falling.Add(npc);
    internal bool IsLeft(int type) => OfType(type).Any() || _falling.Any(n => World.TypeOf(n) == type);

    /// <param name="slayer">The creature that killed it, if one did.</param>
    internal void Die(SpawnedNpc npc, bool byPlayer, SpawnedNpc? slayer = null)
    {
        _falling.Remove(npc);
        if (!_lives.TryGetValue(npc, out var life)) life = LifeOf(npc);
        // The point may hold someone else by the next tick, so the end is told now and only its results wait.
        void Tell(Table e)
        {
            var killer = byPlayer ? _player : slayer is { IsAlive: true } ? Wrap(slayer) : _nobody;
            e["other"] = killer;
            e["killer"] = killer;
            e["damage"] = 1;
            e["skill_id"] = 0;
        }
        Fire(npc, "death", Tell);
        Fire(npc, "death_complete", Tell);
        Utter(npc, WordsWhen.Dies);
        Utter(npc, WordsWhen.Fell);
        if (_lives.GetValueOrDefault(npc) == life) End(life);
    }

    /// <summary>A creature has killed a player.</summary>
    internal void Slay(SpawnedNpc npc)
    {
        if (!npc.IsAlive) return;
        Fire(npc, "slay");
        Utter(npc, WordsWhen.SlaysPlayer);
        Utter(npc, WordsWhen.Slays);
    }

    /// <summary>A creature has killed another.</summary>
    internal void Slay(SpawnedNpc npc, SpawnedNpc foe)
    {
        if (!npc.IsAlive) return;
        Utter(npc, WordsWhen.SlaysCreature, foe);
        Utter(npc, WordsWhen.Slays, foe);
    }

    /// <summary>Says what the creature has to say at this moment, if anything.</summary>
    private bool Utter(SpawnedNpc npc, WordsWhen when, SpawnedNpc? foe = null)
    {
        if (Rehearses || CreatureWords.Pick(LifeOf(npc).Type, when) is not var (how, text)) return false;
        World.Attend(npc, nearest: false);
        text = CreatureWords.Fill(text, npc.Name, foe?.Name ?? World.PlayerName, foe == null ? CreatureWords.ClassName(World.Class) : "creature", foe == null ? CreatureWords.RaceName(World.Race) : "creature");
        if (how == CreatureWords.Aside) World.Notice(npc, text);
        else World.Speak(npc, text, how == CreatureWords.Emote ? Speech.Emote : how == CreatureWords.Shout ? Speech.Shout : Speech.Say);
        return true;
    }

    internal void Leave(SpawnedNpc npc)
    {
        if (_lives.TryGetValue(npc, out var life)) End(life);
    }

    internal static int Grid(SpawnedNpc npc)
        => npc.Route is { } route && int.TryParse(route.Id[(route.Id.LastIndexOf('_') + 1)..], out int grid) ? JoinedZones.Find(route.Id[..Math.Max(0, route.Id.IndexOf('_'))]) != null ? grid % JoinedZone.NumbersPerPart : grid : 0;

    internal void Tick(float dt)
    {
        for (int i = _queue.Count; i > 0; i--) _queue.Dequeue()();
        double now = World.Now;
        foreach (var due in _later.Where(l => l.Due <= now).ToList())
        {
            _later.Remove(due);
            due.Act();
        }
        foreach (var clock in _clocks.Where(c => c.Left == null && c.Due <= now).ToList())
        {
            if (!_clocks.Contains(clock)) continue;
            clock.Due = now + Math.Max(.05, clock.Every);
            if (clock.Owner is Life life)
            {
                if (life.Gone || !life.Npc.IsAlive) _clocks.Remove(clock);
                else Fire(life.Npc, "timer", e => e["timer"] = clock.Name);
            }
            else if (_files.GetValueOrDefault((string)clock.Owner)?.Get("event_timer") is { Type: DataType.Function } handler)
            {
                var e = new Table(_lua);
                e["timer"] = clock.Name;
                Call(handler, e, null, $"{clock.Owner} timer");
            }
        }
        if ((_look -= dt) > 0) return;
        _look = LookSeconds;
        Look();
    }

    private void Look()
    {
        foreach (var life in _lives.Values.ToList())
        {
            var npc = life.Npc;
            if (life.Gone || !npc.IsAlive) continue;
            if (life.Watch != null || life.FollowsPlayer) World.Attend(npc, nearest: life.Watch != null);
            var player = World.PlayerPlace;
            if (life.Watch is { } w)
            {
                // Each player who comes in is met, not only the nearest one.
                IReadOnlyList<int> players = World.Players;
                if (World.IsShared) life.Inside.RemoveWhere(who => !players.Contains(who));
                foreach (int who in World.IsShared ? players : [0])
                {
                    if (life.Gone || !npc.IsAlive || life.Watch == null) break;
                    World.As(who, () =>
                    {
                        var at = Out(World.PlayerPlace, life.Part);
                        bool inside = World.PlayerAlive && at.X >= w.X1 && at.X <= w.X2 && at.Y >= w.Y1 && at.Y <= w.Y2 && at.Z >= w.Z1 && at.Z <= w.Z2;
                        return (inside ? life.Inside.Add(who) : life.Inside.Remove(who)) && Fire(npc, inside ? "enter" : "exit");
                    });
                }
                if (life.Gone || !npc.IsAlive) continue;
            }
            bool fights = World.Fighting(npc);
            if (fights != life.Fought)
            {
                life.Fought = fights;
                Fire(npc, "combat", e =>
                {
                    e["joined"] = fights;
                    if (World.FoeOf(npc) is { } foe) e["other"] = Wrap(foe);
                });
                if (npc.IsAlive) Utter(npc, fights ? WordsWhen.Attacks : WordsWhen.CalmsDown, World.FoeOf(npc));
            }
            if (life.NextHp > 0 && World.MaxHp(npc) > 0 && World.Hp(npc) * 100L / World.MaxHp(npc) <= life.NextHp)
            {
                int at = life.NextHp;
                life.NextHp = 0;
                Fire(npc, "hp", e => { e["hp_event"] = at; e["inc_hp_event"] = 0; });
            }
            if (life.Follows is { Gone: true }) life.Follows = null;
            if (!fights && (life.FollowsPlayer || life.Follows != null))
            {
                var to = life.FollowsPlayer ? player : World.PlaceOf(life.Follows!.Npc);
                var at = World.PlaceOf(npc);
                if (Math.Abs(to.X - at.X) + Math.Abs(to.Y - at.Y) > 15) World.MoveTo(npc, to, facing: false, stays: true);
            }
        }
    }

    /// <summary>The player says something out loud. Those who watch a place hear it from anywhere inside.</summary>
    /// <summary>A player is speaking right now.</summary>
    internal bool Hears { get; private set; }

    internal void Overhear(string words)
    {
        Hears = true;
        FirePlayer("say", e => { e["message"] = words; e["language"] = World.Tongue; });
        Hears = false;
        foreach (var life in _lives.Values.Where(l => l is { WatchHears: true, Gone: false } && l.Inside.Contains(World.Who)).ToList())
            Fire(life.Npc, "proximity_say", e => { e["message"] = words; e["language"] = World.Tongue; });
    }

    /// <summary>
    /// Whoever gives a flag was told of the killer when it came, and that does not survive a pause. In a copy everybody counts as one group, so
    /// whoever speaks first will do.
    /// </summary>
    private Life Reminded(SpawnedNpc npc)
    {
        var life = LifeOf(npc);
        if (!life.Forgot) return life;
        life.Forgot = false;
        if (QuestScripts.Read(life.Script!)?.Contains("GetClientByID(e.signal)") == true) Signal(npc, ClientThing.PlayerId);
        return life;
    }

    /// <summary>Those who wait for the raid while a private copy sleeps.</summary>
    internal IEnumerable<Life> Waiting(Func<SpawnedNpc, bool> also) => _lives.Values.Where(l => !l.Gone && l.Npc.IsAlive && (l.Waits || also(l.Npc))).ToList();

    /// <summary>One of them is back. It stands open to attack, or does not, as before.</summary>
    internal void Return(SpawnedNpc npc, bool safe)
    {
        LifeOf(npc).Forgot = LifeOf(npc).Script != null;
        Later(() =>
        {
            var life = LifeOf(npc);
            if (npc.IsAlive && life.Safe != safe) World.SetSafe(npc, life.Safe = safe);
        });
    }

    /// <summary>The way up to Agnarr. The one merchant whose window does something else, so a greeting does it here.</summary>
    private const int Vortex = 209158;

    internal bool Say(SpawnedNpc npc, string words)
        => Reminded(npc).Type == Vortex ? FirePlayer("click_merchant", e => e["merchant_type_id"] = Vortex)
            : Fire(npc, "say", e => { e["message"] = words; e["language"] = World.Tongue; })
                | (words.StartsWith("hail", StringComparison.OrdinalIgnoreCase) && Utter(npc, WordsWhen.Greeted));

    // ------------------------------------------------------------------------------------------------ trades

    /// <summary>
    /// Hands things to a creature. It keeps part of a set until somebody brings the rest. Whatever else its script does not use
    /// comes back, also where the original script would have swallowed it. The caller has already taken the items and coins from the player.
    /// </summary>
    /// <param name="alone">What is handed over makes a whole set, so what the creature holds from before stays out of it.</param>
    /// <returns>Whether it made a trade. False as well when it only keeps something for later.</returns>
    internal bool Trade(SpawnedNpc npc, IReadOnlyList<int> items, int copper, bool alone = false)
    {
        _alone = alone;
        _wanted.Clear();
        _kept.Clear();
        var before = npc.Holding.ToList();
        _gifts = _checks = 0;
        _returned = _accepted = _refused = Answered = WouldAct = false;
        _counted.Clear();
        Table? trade = null;
        bool heard = Fire(npc, "trade", e =>
        {
            trade = TradeTable(items, copper);
            e["trade"] = trade;
        });
        SetAside(npc, trade);
        // Left over: things still on the table that nobody looked at.
        var back = new List<int>();
        int coins = 0;
        if (trade == null) { back.AddRange(items); coins = copper; }
        else if (!_returned && (_checks > 0 || _gifts == 0))
        {
            for (int i = 1; i <= 4; i++)
                if (trade.Get("item" + i).UserData?.Object is ItemThing { Exists: true } left) back.Add(left.Item);
            coins = Coins(trade);
        }
        // A few scripts take things one at a time and do nothing at all when they get two of a kind.
        if (_gifts == 0 && !_accepted && !Answered && !WouldAct && _counted.Count > 0)
        {
            back.AddRange(_counted);
            // What others had brought for it was not used up either.
            npc.Holding.Clear();
            npc.Holding.AddRange(before);
        }
        foreach (int item in back) World.Give(item, 1);
        if (coins > 0) World.AddCopper(coins);
        if (!before.SequenceEqual(npc.Holding)) World.HoldingChanged(npc);
        if (_kept.Count > 0) World.Keep(npc, [.. _kept]);
        return heard && (_gifts > 0 || _accepted || back.Count + (coins > 0 ? 1 : 0) == 0 && !_refused && _kept.Count == 0);
    }

    private Table TradeTable(IReadOnlyList<int> items, int copper)
    {
        var trade = new Table(_lua);
        for (int i = 0; i < 4; i++) trade["item" + (i + 1)] = Wrap(new ItemThing(this, i < items.Count ? items[i] : 0));
        (trade["platinum"], trade["gold"], trade["silver"], trade["copper"]) = (copper / 1000, copper / 100 % 10, copper / 10 % 10, copper % 10);
        trade["other"] = _player;
        return trade;
    }

    private static int Coins(Table t)
        => (int)((t.Get("platinum").CastToNumber() ?? 0) * 1000 + (t.Get("gold").CastToNumber() ?? 0) * 100 + (t.Get("silver").CastToNumber() ?? 0) * 10 + (t.Get("copper").CastToNumber() ?? 0));

    private int _gifts, _checks;
    /// <summary>The script gave back what was left, found its set complete, and had something left to give back.</summary>
    private bool _returned, _accepted, _refused;
    /// <summary>The script said something or made a note during the trade.</summary>
    internal bool Answered { get; set; }
    /// <summary>What a set needs that was not complete, with the most pieces that any of them wants.</summary>
    private readonly Dictionary<int, int> _wanted = new();
    /// <summary>What the creature keeps from this trade.</summary>
    private readonly List<int> _kept = [];
    private bool _alone;
    /// <summary>What a script counted and took.</summary>
    private readonly List<int> _counted = [];

    /// <summary>A script rewarded the player.</summary>
    internal void Gave() => _gifts++;
    internal Life? LifeById(int id) => _byId.GetValueOrDefault(id);

    internal void Complain(string text)
    {
        if (!_complaints.Add(text)) return;
        Complained?.Invoke(text);
        if (!Rehearses) World.Log(text);
    }
}

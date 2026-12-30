using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Characters;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Plays the battles that quest scripts lead, from the words that start them to their end. CAMP_CHECK_BATTLES_ONLY takes the zone code.
/// By itself it runs without anybody's help. With ":help" behind the zone code the players do their part, where they have one.
/// With ":server" the zone runs on a server with two players in it.
/// </summary>
internal static class BattleChecks
{
    private const float Step = .1f;

    /// <summary>One battle, seen by whoever plays or serves the zone.</summary>
    internal sealed class Field(GameplaySession game, Action<float> tick, List<string> errors)
    {
        private readonly Dictionary<int, int> _fallen = new();
        private readonly HashSet<SpawnedNpc> _watched = [];
        internal GameplaySession Game => game;
        internal QuestEngine Engine => game.Quests!;
        internal double Clock { get; private set; }
        /// <summary>Something the players do, looked at once a second.</summary>
        internal Action? Help { get; set; }
        /// <summary>Where the zones are kept, which is how a battle reaches another zone.</summary>
        internal string Folder { get; init; } = "";

        internal void Check(bool ok, string what) { if (!ok) errors.Add(what); }
        internal List<SpawnedNpc> All(params int[] types) => Engine.World.Living.Where(n => types.Contains(Engine.World.TypeOf(n))).ToList();
        internal SpawnedNpc? One(int type) => All(type).FirstOrDefault();
        internal SpawnedNpc? Bring(int type, float x, float y, float z, int grid = 0) => Engine.World.Spawn(type, grid, new EqPlace(x, y, z, 0));
        internal int Fallen(params int[] types) => types.Sum(t => _fallen.GetValueOrDefault(t));
        internal bool Scripted(SpawnedNpc npc) => npc.Id.StartsWith(ContentRuntime.QuestPrefix, StringComparison.Ordinal);
        internal bool Hurt(SpawnedNpc npc) => game.MobOf(npc) is { } mob && mob.Hp < mob.MaxHp;
        internal void Forget() => _fallen.Clear();
        internal Awakening.Book Book => game.AwakeningForTest;
        internal SpawnedNpc? Kerafyrm => game.AwakeSleeper;
        internal int Alive => game.Content.Npcs.Count(n => n.IsAlive);
        /// <summary>Fills every empty place at once, as if its time had come.</summary>
        internal void Due() { foreach (var npc in game.Content.Npcs) if (!npc.IsAlive && npc.RespawnTimer > 0) npc.RespawnTimer = 0; }

        /// <summary>What a player gives to somebody or says to them. On a server it comes from their own game.</summary>
        internal Action<SpawnedNpc, List<int>, int> Trade { get; init; } = (npc, items, copper) => game.Quests!.Trade(npc, items, copper);
        internal Action<SpawnedNpc, string> Say { get; init; } = (npc, words) => game.Quests!.Say(npc, words);

        internal void Watch() => game.Content.NpcKilled += (npc, _) =>
        {
            int type = Engine.World.TypeOf(npc);
            _fallen[type] = _fallen.GetValueOrDefault(type) + 1;
            _watched.Remove(npc);
        };

        /// <summary>Lets time pass until something is so.</summary>
        internal bool Until(Func<bool> done, float seconds)
        {
            double end = Clock + seconds, look = Clock;
            while (Clock < end)
            {
                if (done()) return true;
                tick(Step);
                Clock += Step;
                Awakening.AheadForTest += (long)(Step * 1000);
                if (Clock < look) continue;
                look = Clock + 1;
                Help?.Invoke();
            }
            return done();
        }

        internal void Pass(float seconds) => Until(() => false, seconds);
        internal string Count(string side, params int[] types) => $"{side} {All(types).Count} left, {Fallen(types)} fell";
    }

    internal static bool RunZone(GameplaySession game, WorldSession world, bool helped)
    {
        var errors = new List<string>();
        if (game.Quests is not { } engine) return QuestChecks.Report(world.ZoneCode, ["no scripts"]) == 0;
        engine.Complained += errors.Add;
        game.Character.DebugUnkillable = true;
        // Far from everything, so nobody turns on the player and nothing may depend on them being near.
        world.Player!.TeleportTo(new Vector3(0, 3000, 0));
        string? before = CharacterSave.TestFolder;
        var folder = Directory.CreateTempSubdirectory("eq-battles-");
        CharacterSave.TestFolder = folder.FullName;
        try { Play(); }
        finally { CharacterSave.TestFolder = before; folder.Delete(true); }
        return QuestChecks.Report(world.ZoneCode, errors) == 0;

        void Play()
        {
        var field = new Field(game, dt => { game.TickForTest(dt, 1); if (!world.Player.IsDead) world.Player.TeleportTo(new Vector3(0, 3000, 0)); }, errors) { Folder = WorldSave.DirectoryPath };
        field.Watch();
        BattleChecks.Play(field, world.ZoneCode, npc => { if (game.Combat.Mobs.FirstOrDefault(m => m.DefId == npc.Id) is { } mob) game.Combat.DebugKill(mob); }, helped);
        GD.Print($"BATTLE {world.ZoneCode}: {field.Clock / 60:0} minutes of battle");
        }
    }

    /// <summary>The same on a server, with two players in the zone who are told everything.</summary>
    internal static async Task<bool> RunServedAsync(Node host, CmdLineOptions opts, string cache, string assets, string zone, bool helped)
    {
        var errors = new List<string>();
        var folder = Directory.CreateTempSubdirectory("eq-battles-");
        try
        {
            var told = new Dictionary<ushort, long>();
            var shared = await SharedZone.OpenAsync(host, opts, cache, assets, zone, folder.FullName, (to, data, _) => told[to] = told.GetValueOrDefault(to) + data.Length);
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
            var game = shared.Game;
            if (game.Quests is not { } engine) return QuestChecks.Report(zone, ["no scripts"]) == 0;
            engine.Complained += errors.Add;
            foreach (ushort id in new ushort[] { 1, 2 })
                shared.Join(id, new PlayerLook("Player" + (id == 1 ? "a" : "b"), (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 60), new PlayerMove(0, 0, 3000, 0, 0, 0, 100));
            var visitor = new QuestVisitor { Level = 60, Hp = 5000, MaxHp = 5000 };
            game.QuestEnter(1, visitor);
            var field = new Field(game, dt => shared.Tick(dt), errors)
            {
                Folder = folder.FullName,
                Trade = (npc, items, copper) => { visitor.Held = items.GroupBy(i => i).ToDictionary(g => g.Key, g => g.Count()); game.QuestTrade(1, npc, items, copper, visitor); },
                Say = (npc, words) => game.QuestSay(1, npc, words, visitor),
            };
            field.Watch();
            Play(field, zone, npc => { if (game.Challenge(npc) is { } mob) game.Fighters[1].Engine.Struck(mob, 1_000_000, false, false); }, helped);
            GD.Print($"BATTLE {zone} on a server: {field.Clock / 60:0} minutes of battle, {told.GetValueOrDefault((ushort)1) / 1024} and {told.GetValueOrDefault((ushort)2) / 1024} KB told");
            if (told.GetValueOrDefault((ushort)2) == 0) errors.Add("the second player was told nothing");
            shared.Drop();
            return QuestChecks.Report(zone, errors) == 0;
        }
        finally { folder.Delete(true); }
    }

    /// <param name="slay">How a player kills something.</param>
    internal static void Play(Field f, string zone, Action<SpawnedNpc> slay, bool helped)
    {
        f.Pass(2);
        switch (zone)
        {
            case "greatdivide": RingWar(f, slay, helped); break;
            case "eastwastes": RingEight(f, slay, helped); break;
            case "wakening": Reinforcement(f); break;
            case "hollowshade": MoorWar(f, slay); break;
            case "grimling": GrimlingWar(f, slay, helped); break;
            case "sleeper": Waking(f, slay); break;
            case "skyshrine": Rampage(f, slay, helped); break;
            case "jaggedpine": GnollRaid(f, slay, helped); break;
            default: f.Check(false, "no battle to check here"); break;
        }
    }

    // ------------------------------------------------------------------------------------------------ the Sleeper

    private static void Waking(Field f, Action<SpawnedNpc> slay)
    {
        int before = f.Alive;
        foreach (int warder in Awakening.Warders) if (f.One(warder) is { } one) slay(one); else f.Check(false, $"warder {warder} is not there");
        f.Pass(5);
        f.Check(f.Book.IsStirring, "nothing begins with the fourth warder's death");
        f.Pass(Awakening.StirsMs / 1000 - 15);
        f.Check(f.Kerafyrm == null && f.One(Awakening.Sleeper) != null, "he wakes too early");
        f.Due();
        f.Pass(1);
        f.Check(f.All(Awakening.Warders).Count == 0, "a warder came back while he stirs");
        if (!f.Until(() => f.Kerafyrm != null, 25)) { f.Check(false, "he does not wake"); return; }
        f.Pass(2);
        f.Check(f.All(Awakening.Sleeper).Count == 1, $"{f.All(Awakening.Sleeper).Count} of him");
        f.Check(!World.SleeperLook.IsAsleep(f.Kerafyrm!.Def), "the sphere would hold");
        f.Check(f.Book.WokeMs > 0, "it is not written down");
        double woke = f.Clock, told = f.Clock;
        f.Help = () =>
        {
            if (f.Clock - told < 120 || f.Kerafyrm is not { } he) return;
            told = f.Clock;
            GD.Print($"BATTLE   {(f.Clock - woke) / 60:0} min: stop {he.PathIndex}, {before - f.Alive} dead, {f.Engine.World.PlaceOf(he)}");
        };
        bool left = f.Until(() => f.Kerafyrm == null, 3600);
        f.Help = null;
        GD.Print($"BATTLE waking: {(f.Clock - woke) / 60:0.0} min, {before} before, {f.Alive} left");
        f.Check(left, "he never got out");
        f.Pass(2);
        f.Check(f.Book.LeftMs > 0 && f.Book.OverMs == 0, "his leaving is not written down");
        f.Check(before - f.Alive > 20, "he killed hardly anybody");
        f.Due();
        f.Pass(5);
        f.Check(f.All(Awakening.Warders).Count == 0 && f.One(Awakening.Sleeper) == null, "a warder or the Sleeper came back");
        f.Check(f.Alive > before / 2, "the others did not come back");
        // Read anew, as after a restart.
        f.Check(f.Book.Folder == "" || Awakening.Of(f.Book.Folder, fresh: true) is { WokeMs: > 0, LeftMs: > 0 }, "the file does not have it");
    }

    private static void Rampage(Field f, Action<SpawnedNpc> slay, bool helped)
    {
        int before = f.Alive;
        f.Check(f.Kerafyrm == null && before > 100, $"{before} live here");
        long now = Awakening.Now;
        (f.Book.WokeMs, f.Book.SeenMs, f.Book.LeftMs) = (now - 20 * 60_000, now - 60_000, now);
        f.Pass(Awakening.WayMs / 1000 - 20);
        f.Check(f.Kerafyrm == null && f.Alive > before - 10, "he comes too early");
        if (!f.Until(() => f.Kerafyrm != null, 40)) { f.Check(false, "he does not come"); return; }
        double came = f.Clock, told = f.Clock;
        f.Help = () =>
        {
            if (helped && f.Clock - came > 120 && f.Kerafyrm is { } foe) slay(foe);
            if (f.Clock - told < 300 || f.Kerafyrm is not { } he) return;
            told = f.Clock;
            GD.Print($"BATTLE   {(f.Clock - came) / 60:0} min: stop {he.PathIndex}, {before - f.Alive} dead, {f.Engine.World.PlaceOf(he)} {f.Game.AwakeStateForTest}");
        };
        bool gone = f.Until(() => f.Kerafyrm == null, 7200);
        f.Help = null;
        GD.Print($"BATTLE rampage: {(f.Clock - came) / 60:0.0} min, {before} before, {f.Alive} left when he went");
        f.Check(gone, "he never goes");
        f.Pass(5);
        if (helped)
        {
            f.Check(f.Book is { Slain: true, OverMs: > 0 }, "his death is not written down");
            f.Check(f.Alive > before / 3, $"{f.Alive} are left after his death");
            f.Due();
            f.Pass(5);
            f.Check(f.Alive > before * 3 / 4, $"only {f.Alive} of {before} came back after his death");
            return;
        }
        f.Check(f.Fallen(114618) == 1, "Yelinak lives");
        f.Check(f.Alive == 0, $"{f.Alive} still live here");
        f.Due();
        f.Pass(5);
        f.Check(f.Alive == 0, $"{f.Alive} came back too early");
        Awakening.AheadForTest += Awakening.DayMs;
        f.Pass(5);
        f.Check(f.Alive > before * 3 / 4, $"only {f.Alive} of {before} came back a day later");
        f.Pass(20);
        f.Check(f.Kerafyrm == null, "he came twice");
    }

    // ------------------------------------------------------------------------------------------------ Eastern Wastes

    private static void RingEight(Field f, Action<SpawnedNpc> slay, bool helped)
    {
        int[] coldain = [116042, 116043, 116045, 116046, 116047, 116049, 116068], giants = [116050, 116051, 116053, 116054, 116056, 116057, 116066];
        f.Bring(116064, -390, -2713, 181.5f, 22);
        // Orcs who live on the way are the players' work. Garadain dies of them otherwise, and with him the battle.
        void Escort() { foreach (var foe in f.All(116064, 116067).Select(f.Engine.World.FoeOf).OfType<SpawnedNpc>().ToList()) if (!f.Scripted(foe) || helped) slay(foe); }
        f.Help = Escort;
        f.Check(f.Until(() => f.One(116067) != null, 2400), "Garadain never gathered his men");
        f.Check(f.All(coldain).Count == 28, $"{f.All(coldain).Count} of 28 dwarves came");
        GD.Print($"BATTLE ring eight: {f.Count("dwarves", coldain)}, {f.Count("giants and orcs", giants)}");
        if (helped) f.Help = () => { Escort(); if (f.Fallen(coldain) + f.Fallen(giants) > 0 && f.One(116056) is { } chief) slay(chief); };
        bool hurt = false;
        f.Until(() => (hurt |= f.All(coldain).Any(f.Hurt)) && f.Fallen(giants) > 0 && (f.All(coldain).Count == 0 || f.All(giants).Count == 0), 1800);
        f.Help = null;
        GD.Print($"BATTLE ring eight: {f.Count("Garadain", 116067)}, {f.Count("dwarves", coldain)}, {f.Count("giants and orcs", giants)}, {f.Fallen(116056)} chief fell");
        f.Check(f.Fallen(giants) > 4, "hardly a giant or orc fell");
        if (helped) f.Check(f.Fallen(116067) == 0 && f.Fallen(116056) == 1, "Garadain fell, or the chief did not");
        // They have 20,000 health each, so sometimes all of them live.
        f.Check(hurt, "no dwarf was hurt");
        f.Check(f.Until(() => f.All(coldain).Count + f.All(giants).Count == 0, 5400), $"{f.Count("dwarves", coldain)} and {f.Count("giants and orcs", giants)} after everything");
    }

    // ------------------------------------------------------------------------------------------------ The Wakening Land

    private static void Reinforcement(Field f)
    {
        int[] squad = [119022, 119025, 119027, 119028];
        f.Bring(119022, -4975, -699, -182);
        f.Bring(119025, -4954, -697, -182);
        f.Bring(119027, -4954, -671, -182);
        f.Bring(119028, -4976, -672, -182);
        f.Check(f.Until(() => f.One(119022)?.Route != null, 400), "the squad never set off");
        // Whoever is spoken to stops for a moment, so nobody talks to the leader all the time.
        double said = 0;
        f.Check(f.Until(() => { if (f.Clock - said > 20 && f.One(119022) is { } leader) { said = f.Clock; f.Say(leader, "troop attack"); } return f.One(119029) != null; }, 3600), "the squad never came to the village");
        GD.Print($"BATTLE reinforcement: {f.Count("squad", squad)}, {f.Count("defenders", 119029)}");
        f.Pass(290);
        GD.Print($"BATTLE reinforcement: {f.Count("squad", squad)}, {f.Count("defenders", 119029)}");
        f.Check(f.Fallen(squad) + f.Fallen(119029) > 0, "nobody fell");
        f.Check(f.Until(() => f.One(119029) == null, 60), "the defenders stayed");
        f.Check(f.One(119030) != null, "the lieutenant is not there to report to");
    }

    // ------------------------------------------------------------------------------------------------ Hollowshade Moor

    /// <summary>Three peoples fight over the moor. Here the owlbears are helped until it is all theirs, then their mother is killed.</summary>
    private static void MoorWar(Field f, Action<SpawnedNpc> slay)
    {
        int[] owls = [166046, 166053], others = [166055, 166056, 166057, 166054, 166058, 166015], bosses = [166059, 166051, 166045];
        f.Pass(10);
        if (f.One(166232) is not { } war) { f.Check(false, "nobody leads the war"); return; }
        f.Engine.Signal(war, MoonSharp.Interpreter.DynValue.NewNumber(1));
        f.Pass(20);
        f.Check(f.All(owls).Count == 5 && f.All(others).Count == 5, $"{f.Count("owlbears", owls)}, {f.Count("defenders", others)} at the start");
        f.Until(() => f.All(owls).Count == 0 || f.All(others).Count == 0, 700);
        GD.Print($"BATTLE moor: first attack, {f.Count("owlbears", owls)}, {f.Count("grimlings and wolves", others)}");
        f.Check(f.Fallen(owls) + f.Fallen(others) > 0, "the first attack met nobody");
        // A lost first attack changes nothing on the map, so the war rests until somebody stirs it up again.
        double seen = f.Clock;
        f.Help = () =>
        {
            foreach (var foe in f.All(others)) slay(foe);
            if (f.All(owls).Count + f.All(others).Count > 0) seen = f.Clock;
            else if (f.Clock - seen > 780) { seen = f.Clock; f.Engine.Signal(war, MoonSharp.Interpreter.DynValue.NewNumber(1)); }
        };
        f.Check(f.Until(() => f.All(bosses).Count > 0, 6 * 3600), "nobody won the moor");
        f.Help = null;
        GD.Print($"BATTLE moor: {string.Join(", ", f.All(bosses).Select(b => b.Name))} after {f.Clock / 60:0} min, {f.Count("owlbears", owls)}, {f.Count("grimlings and wolves", others)}");
        f.Pass(120);
        foreach (var boss in f.All(bosses)) slay(boss);
        f.Pass(30);
        f.Check(f.All(bosses).Count == 0, "a boss is still there after the war");
        f.Engine.Signal(war, MoonSharp.Interpreter.DynValue.NewNumber(2));
        f.Pass(20);
        f.Check(f.All(others).Count > 5, $"the next war does not begin: {f.All(others).Count} came");
    }

    // ------------------------------------------------------------------------------------------------ Grimling Forest

    private static void GrimlingWar(Field f, Action<SpawnedNpc> slay, bool helped)
    {
        int[] walking = [167670, 167673, 167674, 167672], standing = [167671, 167676, 167677, 167675], grimlings = [167663, 167664, 167665, 167666, 167667, 167668, 167669];
        if (f.One(167196) is not { } cullin) { f.Check(false, "no Veteran Cullin"); return; }
        f.Trade(cullin, [6191], 0);
        f.Check(f.Until(() => f.All(walking).Count == 4, 60), "the four leaders did not come");
        // The camps on the way are the players' work.
        f.Help = () =>
        {
            foreach (var cat in f.All(walking))
                if (f.Engine.World.FoeOf(cat) is { } foe) slay(foe);
        };
        bool stands = f.Until(() => f.All(standing).Count == 4 || f.All(walking).Count < 4 && f.All(standing).Count == 0, 3600);
        f.Help = null;
        f.Check(stands && f.All(standing).Count == 4, $"{f.All(walking).Count} walking and {f.All(standing).Count} standing leaders");
        GD.Print($"BATTLE grimling war: the leaders stand after {f.Clock / 60:0} min");
        double told = f.Clock;
        if (helped) f.Help = () =>
        {
            foreach (var cat in f.All(standing))
                if (f.Engine.World.FoeOf(cat) is { } foe) slay(foe);
            if (f.Clock - told > 1200 && f.One(167671) is { } chief) { told = double.MaxValue; f.Trade(chief, [6270], 0); }
        };
        f.Check(f.Until(() => f.All(standing).Count < 4, 7200), "no end after two hours");
        f.Help = null;
        GD.Print($"BATTLE grimling war: {f.Clock / 60:0} min, {f.Count("leaders", standing)}, {f.Count("grimlings", grimlings)}");
        f.Check(helped ? f.Fallen(standing) == 0 : f.Fallen(standing) > 0, helped ? "a leader fell in the victory" : "nobody fell, but it ended");
        f.Check(!helped || f.Fallen(grimlings) > 0, "no grimling fell");
        f.Check(f.Until(() => f.All(standing).Count + f.All(walking).Count == 0 && f.One(167196) != null, 400), "it does not start over");
    }

    // ------------------------------------------------------------------------------------------------ Jaggedpine Forest

    private static void GnollRaid(Field f, Action<SpawnedNpc> slay, bool helped)
    {
        int[] gnolls = [181016, 181047];
        int[] village = [181019, 181020, 181021, 181023, 181024, 181025, 181026, 181027, 181029, 181031, 181033, 181034, 181035, 181036, 181038, 181040, 181041, 181042, 181045, 181046];
        if (f.One(181192) is not { } war) { f.Check(false, "nobody leads the war"); return; }
        f.Engine.Signal(war, MoonSharp.Interpreter.DynValue.NewNumber(1));
        f.Check(f.Until(() => f.All(gnolls).Count > 0, 400), "no gnoll came");
        f.Pass(5);
        GD.Print($"BATTLE gnoll raid: {f.Count("village", village)}, {f.Count("gnolls", gnolls)}, {f.All(181028).Count} sergeant");
        if (helped) f.Help = () => { foreach (var gnoll in f.All(gnolls).Where(g => f.Engine.World.FoeOf(g) != null)) slay(gnoll); };
        double begun = f.Clock;
        double told = f.Clock;
        // The village cannot hold by itself, and often no gnoll falls. It has to hurt them, though.
        bool hurt = false;
        var look = f.Help;
        f.Help = () => { hurt |= f.All(gnolls).Any(f.Hurt); look?.Invoke(); };
        bool over = f.Until(() =>
        {
            if (f.Clock - told > 900) { told = f.Clock; GD.Print($"BATTLE   {(f.Clock - begun) / 60:0} min: {f.Count("village", village)}, {f.Count("gnolls", gnolls)}, {f.All(181028).Count} sergeant, Jardor {(f.One(181049) is { } j ? $"{j.PathIndex} {j.WaitTimer:0}" : "away")}"); }
            return f.All(gnolls).Count == 0 && f.Clock > begun + 60 && (f.One(181048) != null || f.All(village).Count == 0);
        }, 9000);
        f.Help = null;
        GD.Print($"BATTLE gnoll raid: {(f.Clock - begun) / 60:0} min, {f.Count("village", village)}, {f.Count("gnolls", gnolls)}, sergeant {(f.One(181048) != null ? "won" : "lost")}");
        f.Check(over, "no end after two and a half hours");
        f.Check(hurt, "no gnoll was hurt");
        f.Check(!helped || f.Fallen(gnolls) > 0, "no gnoll fell");
        f.Check(helped == (f.One(181048) != null), helped ? "help was not enough" : "the village won by itself");
        f.Check(f.Until(() => f.All(village).Count == 0 && f.One(181048) == null, 1000), "the village stays at war");
    }

    // ------------------------------------------------------------------------------------------------ Great Divide

    private static void RingWar(Field f, Action<SpawnedNpc> slay, bool helped)
    {
        int[] coldain = [118037, 118038, 118039, 118041, 118043, 118097, 118099], leaders = [118048, 118055, 118056, 118057, 118058];
        int[] giants = [118044, 118045, 118046, 118059, 118060, 118062, 118064, 118067, 118071];
        string how = helped ? "with help" : "without help";
        f.Forget();
        var badain = f.Engine.World.Living.FirstOrDefault(n => n.Name.Contains("Badain") && f.Engine.World.TypeOf(n) != 118021);
        if (badain == null) { f.Check(false, $"ring war {how}: no Sentry Badain to start it"); return; }
        f.Trade(badain, [1567, 30369], 0);
        if (!f.Until(() => f.One(118029) != null && f.One(118022) != null, 600)) { f.Check(false, $"ring war {how}: the leaders did not come"); return; }
        f.Trade(f.One(118029)!, [30369], 0);
        if (!f.Until(() => f.One(118052) != null, 5)) { f.Check(false, $"ring war {how}: no herald"); return; }
        f.Trade(f.One(118052)!, [18511], 0);
        f.Until(() => f.One(118044) != null, 120);
        GD.Print($"BATTLE ring war {how}: {f.Count("Coldain", coldain)}, {f.Count("leaders", leaders)}, {f.Count("giants", giants)}");
        double begun = f.Clock, told = f.Clock;
        bool narandi = false;
        f.Help = () =>
        {
            narandi |= f.One(118083) != null;
            if (f.Clock - told > 600)
            {
                told = f.Clock;
                GD.Print($"BATTLE   {(f.Clock - begun) / 60:0} min: {f.Count("Coldain", coldain)}, {f.Count("leaders", leaders)}, {f.Count("giants", giants)}");
            }
            if (!helped) return;
            // Whoever comes near the gate, where the leaders and the Seneschal stand. Those who fall do not come back.
            foreach (var giant in f.All(giants).Where(g => g.PathIndex >= 4)) slay(giant);
            if (f.One(118083) is { PathIndex: >= 3 } chief) slay(chief);
        };
        bool over = f.Until(() => narandi && f.One(118083) == null || f.One(118054) == null, 7200);
        f.Help = null;
        GD.Print($"BATTLE ring war {how}: {(f.Clock - begun) / 60:0} min, Narandi {(narandi ? "came" : "did not come")}, {f.Count("Coldain", coldain)}, {f.Count("leaders", leaders)}, {f.Count("giants", giants)}");
        f.Check(over, $"ring war {how}: no end after two hours");
        // Without help hardly any falls, and now and then none.
        f.Check(f.Fallen(giants) > 0 || f.All(giants).Any(f.Hurt), $"ring war {how}: no giant was hurt");
        f.Check(f.Fallen(coldain) > 0, $"ring war {how}: no dwarf fell");
        if (helped) f.Check(f.Until(() => f.One(118085) != null, 10), "ring war: won, but nobody gives the reward");
        else f.Check(!narandi, "ring war: the dwarves needed nobody to win");
        string Fate(string zone) => string.Join(' ', ZoneOrders.For(f.Folder, zone)?.Set.Select(s => $"{s[0]}={s[1]}") ?? []);
        f.Pass(5);
        f.Check(Fate("thurgadina") == (helped ? "" : "1=0 1=1 2=1") && Fate("thurgadinb") == (helped ? "" : "4=0 4=1 5=1"), $"ring war {how}: Thurgadin was told \"{Fate("thurgadina")}\" and Icewell Keep \"{Fate("thurgadinb")}\"");
        // The zone goes back to what it was.
        f.Check(f.Until(() => f.One(118137) == null, 7300), $"ring war {how}: the war never ends");
        f.Pass(5);
        f.Check(!f.Engine.World.Living.Any(n => f.Scripted(n) && giants.Contains(f.Engine.World.TypeOf(n))), $"ring war {how}: giants stayed behind");
        f.Check(f.Engine.World.Living.Any(n => n.Name.Contains("Badain")), $"ring war {how}: Sentry Badain did not come back");
    }
}

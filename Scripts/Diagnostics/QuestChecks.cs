using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Runs quest scripts against a make-believe zone. CAMP_CHECK_QUESTS_ONLY=1 runs every script, a zone code plays that zone's quests in the game.</summary>
internal static class QuestChecks
{
    /// <summary>A zone without a floor: creatures come and go, and everything the player gets is written down.</summary>
    internal sealed class Stage : QuestWorld
    {
        private static readonly Dictionary<string, int> Ids = ReadIds();
        private readonly List<SpawnedNpc> _living = [];
        private readonly Dictionary<SpawnedNpc, EqPlace> _places = new();

        internal static int IdOf(string zone) => Ids.GetValueOrDefault(zone);

        internal Stage(string zone, QuestMemory? memory = null)
        {
            Memory = memory ?? new();
            Zone = zone;
            ZoneId = Ids.GetValueOrDefault(Shared.JoinedZones.Like(zone));
            Scripted = ZonePopulation.Load(zone) ?? ZonePopulation.LoadQuests(zone);
        }

        private static Dictionary<string, int> ReadIds()
        {
            using var doc = ZonePopulation.Open("_zones", "Quests")!;
            return doc.RootElement.EnumerateObject().ToDictionary(p => p.Value[0].GetString()!, p => int.Parse(p.Name));
        }

        internal readonly List<string> Said = [];
        internal readonly List<int> Pack = [];
        internal int Copper, Xp, Points = 1000;
        internal double Time;
        internal int Grown = 50;
        internal Action<SpawnedNpc>? Came;
        /// <summary>The zone that a script moved the player to last.</summary>
        internal int Went;
        internal EqPlace Stands;
        internal readonly HashSet<int> Opened = [];
        internal readonly HashSet<SpawnedNpc> Bare = [];
        internal int Friends;
        internal bool Debug;
        internal bool? Discord;
        public override void FollowDiscord(bool follows) => Discord = follows;
        public override bool InDebugMode => Debug;
        internal int Talks;
        public override int Tongue => Talks;
        public override int Companions => Friends;
        public override EqPlace PlayerPlace => Stands;
        public override void Move(int zone, EqPlace to)
        {
            (Went, Stands) = (zone, IsShared ? Stands : to);
            Sent.Add(_who);
        }
        public override void Announce(string text) => Said.Add(text);
        /// <summary>Spells that scripts cast on the player, and zones they bound them to.</summary>
        internal readonly List<int> Spells = [], Bound = [];
        /// <summary>Creatures that a script called for and the zone does not have.</summary>
        internal readonly HashSet<int> Unknown = [];
        internal int Percent, Skill;
        public override void CastOnPlayer(int spell) => Spells.Add(spell);
        public override void Cast(SpawnedNpc npc, int spell, SpawnedNpc? target) { if (target == null) Spells.Add(spell); }
        public override void BindHere(int zone, EqPlace to) => Bound.Add(zone);
        public override void AddExperiencePercent(int percent, int level) => Percent += percent;
        public override int SkillOf(int eqSkill) => Skill;
        public override void UseDoor(int door, bool open) { if (open) Opened.Add(door); }
        public override void Strip(SpawnedNpc npc) => Bare.Add(npc);
        public override void SetHp(SpawnedNpc npc, int hp) => npc.CurrentHp = hp;
        internal readonly Dictionary<int, int> Moved = new();

        public override string Zone { get; }
        public override int ZoneId { get; }
        public override int NumberOf(string zone) => IdOf(zone);
        public override ZonePopulation? Scripted { get; }
        public override IEnumerable<SpawnedNpc> Living => _living.Where(n => n.IsAlive);
        public override double Now => Time;
        public override string PlayerName => "Tester";
        public override int Level => Party.GetValueOrDefault(_who, Grown);
        public override int Race => Kin;
        public override int Class => Calling;
        internal int Calling = 1, Kin = 1, Faith = 140;
        public override int Deity => Faith;
        public override int Gender => 0;
        public override QuestMemory Memory { get; }
        /// <summary>Several players, as on a server: their levels, and who the script moved away.</summary>
        internal readonly Dictionary<int, int> Party = new();
        internal readonly List<int> Sent = [];
        private int _who;
        public override bool IsShared => Party.Count > 0;
        public override IReadOnlyList<int> Players => [.. Party.Keys];
        public override int Who => _who;
        public override IEnumerable<int> AngryAt(SpawnedNpc npc) => IsShared && Fighting(npc) ? Party.Keys : base.AngryAt(npc);
        public override T As<T>(int player, Func<T> act)
        {
            (int before, _who) = (_who, player);
            try { return act(); }
            finally { _who = before; }
        }
        public override EqPlace PlaceOf(SpawnedNpc npc) => _places.GetValueOrDefault(npc);
        public override EqPlace HomeOf(SpawnedNpc npc) => PlaceOf(npc);
        public override int StandingWith(SpawnedNpc npc) => Points;
        public override int Standing(int faction) => Points;
        public override void ChangeStanding(int faction, int amount) => Moved[faction] = Moved.GetValueOrDefault(faction) + amount;
        public override void Speak(SpawnedNpc npc, string words, Speech how) => Said.Add(words);
        public override void Notice(SpawnedNpc npc, string text) => Said.Add(text);
        /// <summary>Creatures that are fighting the player.</summary>
        internal readonly HashSet<SpawnedNpc> Foes = [];
        public override bool Fighting(SpawnedNpc npc) => Foes.Contains(npc);
        public override void Tell(string text) => Said.Add(text);
        public override bool Has(int item) => Pack.Contains(item);
        public override void Give(int item, int count) => Pack.AddRange(Enumerable.Repeat(item, count));
        public override bool Take(int item) => Pack.Remove(item);
        public override void AddCopper(int copper) => Copper += copper;
        public override void AddExperience(int xp) => Xp += xp;

        public override SpawnedNpc? Spawn(int type, int grid, EqPlace at)
        {
            if (Scripted?.Types.GetValueOrDefault(type) is not { } kind) { Unknown.Add(type); return null; }
            var npc = new SpawnedNpc { Def = new NpcDef { Id = $"stage_{_living.Count}" }.As(kind, kind.Level) };
            npc.CurrentHp = npc.MaxHp;
            _living.Add(npc);
            _places[npc] = at;
            Done.Add(("comes", type, grid, at));
            Came?.Invoke(npc);
            return npc;
        }

        public override void Remove(SpawnedNpc npc, bool timer) => npc.IsAlive = false;

        /// <summary>Everything that a script did at a place or with a route.</summary>
        internal readonly HashSet<(string What, int Number, int Route, EqPlace At)> Done = [];
        public override void MoveTo(SpawnedNpc npc, EqPlace to, bool facing, bool stays) => Done.Add(("goes to", npc.Def.NpcTypeId, 0, to));
        public override void Put(SpawnedNpc npc, EqPlace to) => Done.Add(("is put", npc.Def.NpcTypeId, 0, to));
        public override void Walk(SpawnedNpc npc, int grid) => Done.Add(("walks", npc.Def.NpcTypeId, grid, default));
        public override void Drop(int item, EqPlace at, float seconds) => Done.Add(("item", item, 0, at));
    }

    internal static (List<string> Errors, string Summary) RunScripts(Func<string, bool>? only = null)
    {
        var errors = new List<string>();
        int zones = 0, creatures = 0, talkers = 0, topics = 0, exchanges = 0, rewards = 0, unknownItems = 0;
        var folders = QuestScripts.All.Select(f => f.Split('/')[0]).Where(f => f is not ("global" or "lua_modules")).Distinct().Where(f => only?.Invoke(f) != false).ToList();
        Parallel.ForEach(folders, folder =>
        {
            var stage = new Stage(folder);
            var engine = new QuestEngine(stage);
            var stand = new RehearsalWorld(stage);
            var trial = new QuestEngine(stand, rehearses: true);
            var found = new List<string>();
            engine.Complained += found.Add;
            trial.Complained += found.Add;
            int c = 0, t = 0, k = 0, x = 0, r = 0, u = 0;
            foreach (var type in stage.Scripted!.Types.Values.ToList())
            {
                if (QuestScripts.Find(folder, type.Id, type.Name) == null && !engine.Registers(type.Id)) continue;
                c++;
                stage.Said.Clear();
                var npc = stage.Spawn(type.Id, 0, new EqPlace(10, 10, 3, 0))!;
                string hail = trial.Answer(npc, "Hail, " + npc.Name, stand);
                if (hail.Length > 0) t++;
                k += trial.Topics(npc, hail, stand).Count;
                foreach (var one in trial.Exchanges(npc, stand))
                {
                    x++;
                    if (one.Rewards) r++;
                    foreach (int item in one.Wants.Concat(one.Gives.SelectMany(g => g)).Distinct())
                        if (item is not (28079 or 48037 or 48039) && DroppedItems.FindId(item) == null) { // Those three are missing from the database itself.
                            u++; found.Add($"{folder} {npc.Name}: no item {item}"); }
                }
                engine.Fire(npc, "spawn");
                engine.Say(npc, "Hail, " + npc.Name);
                engine.Fire(npc, "combat", e => e["joined"] = true);
                engine.Fire(npc, "combat", e => e["joined"] = false);
                engine.Fire(npc, "waypoint_arrive", e => { e["wp"] = 1; e["gridid"] = 1; });
                engine.Fire(npc, "signal", e => { e["signal"] = 1; e["data"] = ""; });
                engine.Trade(npc, [13073], 5);
                for (int i = 0; i < 3; i++) { stage.Time += 700; engine.Tick(1); }
                if (npc.IsAlive) engine.Die(npc, true);
                npc.IsAlive = false;
                foreach (var other in stage.Living.ToList()) { engine.Leave(other); other.IsAlive = false; }
            }
            lock (errors)
            {
                errors.AddRange(found);
                zones++;
                creatures += c; talkers += t; topics += k; exchanges += x; rewards += r; unknownItems += u;
            }
        });
        return (errors, $"{zones} zones, {creatures} creatures with scripts, {talkers} answer a hail, {topics} follow-up phrases, {exchanges} trades, {rewards} with a reward, {unknownItems} unknown items");
    }

    internal static int Report(string part, List<string> errors)
    {
        foreach (string error in errors) GD.Print("QUESTS " + error);
        GD.Print($"QUESTS {part}: {errors.Count} issues");
        return errors.Count;
    }

    /// <summary>Every script, and a few trades with known results.</summary>
    internal static bool RunRules()
    {
        var (errors, summary) = RunScripts();
        // The check calls events out of order, so an encounter that has not begun lacks its counters.
        errors.RemoveAll(e => e.Contains("/encounters/") || e.Contains("pojustice/The_Tribunal"));
        GD.Print("QUESTS " + summary);
        errors.AddRange(Examples());
        return Report("scripts", errors) == 0;
    }

    private static List<string> Examples()
    {
        var errors = new List<string>();
        void Check(bool ok, string what) { if (!ok) errors.Add(what); }
        {
            var (stage, engine, dragon) = Meet("pojustice", "Zenoux");
            engine.Say(dragon, "Hail");
            bool deaf = stage.Said.Any(s => s.Contains("does not appear to understand"));
            stage.Said.Clear();
            stage.Talks = Game.Characters.Languages.Find("Elder Dragon")!.Value;
            engine.Say(dragon, "Hail");
            Check(deaf && stage.Said.Any(s => s.Contains("Mortal")), "Zenoux should answer only in Elder Dragon: " + string.Join(" | ", stage.Said));
        }
        (Stage, QuestEngine, SpawnedNpc) Meet(string zone, string name, EqPlace at = default)
        {
            var stage = new Stage(zone);
            var engine = new QuestEngine(stage);
            engine.Complained += errors.Add;
            var type = stage.Scripted!.Types.Values.First(t => t.Name == name);
            return (stage, engine, stage.Spawn(type.Id, 0, at)!);
        }

        // Nagafen and Vox fight nobody above level 52, from the patch of 22 June 2000 on, which came after Kunark.
        int era = Expansions.Open;
        try
        {
            foreach (var (zone, name, x, y, away) in new[] { ("soldungb", "Lord Nagafen", -870f, -1394f, 27), ("permafrost", "Lady Vox", -261f, 857f, 30) })
            {
                var home = new EqPlace(x, y, zone == "soldungb" ? 105 : 22, 0);
                (Stage, QuestEngine, SpawnedNpc) Before(int open)
                {
                    Expansions.Set(open);
                    var met = Meet(zone, name, home);
                    met.Item2.Fire(met.Item3, "spawn");
                    return met;
                }
                void Pass(QuestEngine engine, Stage stage) { for (int i = 0; i < 8; i++) { stage.Time += .3; engine.Tick(.3f); } }
                foreach (var (level, open, sent) in new[] { (52, Expansions.Kunark, false), (53, Expansions.Kunark, true), (60, Expansions.Classic, false) })
                {
                    var (stage, engine, dragon) = Before(open);
                    (stage.Grown, stage.Stands) = (level, home);
                    Pass(engine, stage);
                    Check(stage.Went == (sent ? away : 0) && stage.Said.Any(s => s.Contains("banish")) == sent, $"{name} and a visitor of level {level} with expansion {open}: sent to {stage.Went}");
                }
                // Three on a server. The third stays outside and fights from there.
                var (shared, many, foe) = Before(Expansions.PlanesOfPower);
                foreach (var (who, level) in new[] { (7, 50), (8, 60), (9, 65) }) shared.Party[who] = level;
                shared.Stands = home;
                Pass(many, shared);
                Check(shared.Sent.Order().SequenceEqual([8, 9]), $"{name} sends away each who is too strong: " + string.Join(" ", shared.Sent));
                shared.Sent.Clear();
                shared.Stands = new EqPlace(9000, 9000, 0, 0);
                shared.Foes.Add(foe);
                Pass(many, shared);
                Check(shared.Sent.Distinct().Order().SequenceEqual([8, 9]), $"{name} sends away those who fight from afar: " + string.Join(" ", shared.Sent));
            }
        }
        finally { Expansions.Set(era); }

        // The Priest of Discord takes the tome, and gives a new one to whoever wants to go back.
        var (_, priestEngine, priest) = Meet("qeynos2", "Priest of Discord");
        var priestStage = (Stage)priestEngine.World;
        priestEngine.Say(priest, "read");
        Check(priestStage.Discord == false && priestStage.Pack.Contains(18700), "the Priest of Discord gives the tome");
        priestEngine.Trade(priest, [18700], 0);
        Check(priestStage.Discord == true, "the Priest of Discord takes the tome");

        // Two bandit sashes for Dill Fireshine: of one alone he waits for the other, which anybody can bring.
        var (faydark, dillEngine, dill) = Meet("gfaydark", "Dill Fireshine");
        dillEngine.Trade(dill, [12108], 0);
        Check(faydark.Pack.Count == 0 && dill.Holding.SequenceEqual([12108]) && faydark.Xp == 0, "one sash was not kept");
        bool taken = dillEngine.Trade(dill, [12108, 12108], 0, alone: true);
        Check(dill.Holding.SequenceEqual([12108]), "two sashes used up the one from before");
        dillEngine.Trade(dill, [12108], 0);
        Check(dill.Holding.Count == 0, "the second sash did not complete the set");
        Check(taken && !faydark.Pack.Contains(12108) && faydark.Xp > 0, $"two sashes gave {faydark.Xp} experience");
        Check(faydark.Moved.Count > 0, "no faction moved");

        // Tylfon takes two kinds of dagger in any mix and must not hand any of them back.
        var (lift, tylfonEngine, tylfon) = Meet("gfaydark", "Tylfon");
        tylfonEngine.Trade(tylfon, [7007, 13346], 200);
        Check(lift.Pack.SequenceEqual([7021]) && lift.Copper < 100, $"two daggers for Tylfon gave {string.Join(",", lift.Pack)} and {lift.Copper} copper");

        // The Journeyman's Boots, and the wrong amount of money.
        var (rathe, hastenEngine, hasten) = Meet("rathemtn", "Hasten Bootstrutter");
        hastenEngine.Trade(hasten, [12268, 7100], 1000);
        Check(rathe.Pack.Count == 0 && hasten.Holding.Order().SequenceEqual([7100, 12268]) && rathe.Copper == 1000, "too little money for the boots was not returned, or the rest not kept");
        rathe.Copper = 0;
        hastenEngine.Trade(hasten, [], 325000);
        Check(hasten.Holding.Count == 0, "the boots left something with Hasten");
        Check(rathe.Pack.SequenceEqual([2300]) && rathe.Copper == 0, $"the boots: {string.Join(",", rathe.Pack)} and {rathe.Copper} copper");

        // Everyone's note is for someone in or beside the city where they begin.
        var beside = new HashSet<(string, string)> { ("qeynos", "qcat"), ("freportn", "freportw") };
        foreach (var race in Enum.GetValues<RaceId>())
            foreach (var cls in CharacterCreationRules.GetAvailableClasses(race))
                foreach (var deity in CharacterCreationRules.GetAvailableDeities(race, cls))
                    foreach (bool old in new[] { false, true })
                    {
                        var draft = new CharacterDraft { Race = race, Class = cls, Deity = deity, DeityHome = !old };
                        string home = StartLocationResolver.Get(draft).ZoneCode;
                        var note = GameplaySession.NoteFor(draft);
                        Check(note != null && (note.At == home || beside.Contains((home, note.At))), $"{race} {cls} of {deity}{(old ? ", made earlier," : "")} begins in {home} with a note for {note?.To} in {note?.At}");
                    }

        // Marks: any scope, and an end.
        var memory = new QuestMemory();
        memory.Set("a", "1", 5, 7, 0);
        memory.Set("b", "2", 0, 0, 100);
        Check(memory.For(5, 7, 50).Count() == 2 && memory.For(6, 7, 50).Single().Name == "b" && !memory.For(6, 7, 101).Any(), "marks");
        return errors;
    }

    /// <summary>Every race, class and deity whose note is for someone here: the note, the greeting, the response, the welcome.</summary>
    private static (int Notes, int Folk) StartingNotes(GameplaySession game, WorldSession world, Action<bool, string> check)
    {
        var seen = new HashSet<int>();
        int folk = 0;
        var before = game.QuestRecord;
        var own = world.Draft!.Clone();
        foreach (var race in Enum.GetValues<RaceId>())
            foreach (var cls in CharacterCreationRules.GetAvailableClasses(race))
                foreach (var deity in CharacterCreationRules.GetAvailableDeities(race, cls))
                {
                    var draft = new CharacterDraft { Race = race, Class = cls, Deity = deity, DeityHome = true };
                    if (GameplaySession.NoteFor(draft) is not { } note || note.At != world.ZoneCode) continue;
                    folk++;
                    seen.Add(note.Item);
                    string who = $"{race} {cls} of {deity}, {QuestRecord.NameOf(note.Item)} {note.Item} for {note.To}";
                    game.BecomeForTest(draft);
                    var kept = game.Character.Inventory.AllIds().ToList();
                    game.GiveStartingNote();
                    var journal = game.QuestRecord.Notes[^1];
                    var master = game.Content.Npcs.FirstOrDefault(n => n.IsAlive && GameplaySession.IsCalled(n.Name, note.To));
                    if (master == null) { check(false, $"{who}: nobody of that name"); continue; }
                    game.CalmForTest();
                    check((int)game.Factions.Con(master) < (int)FactionCon.Threatening, $"{who}: {game.Factions.Con(master)}");
                    world.Player!.TeleportTo(new Vector3(master.WorldX + 1f, master.WorldY + .1f, master.WorldZ));
                    game.Content.EndDialog();
                    game.SelectTarget(master);
                    game.TryTalkForTest();
                    int give = game.Content.DialogOptions.ToList().FindIndex(o => o.Text == $"Give {QuestRecord.NameOf(note.Item)}.");
                    if (give < 0) { check(false, who + ": not among the responses"); continue; }
                    int pack = game.Character.Inventory.AllIds().Count();
                    game.Content.ChooseDialogOption(give);
                    check(journal.Done && !game.Character.Inventory.Take(DroppedItems.IdOf(note.Item)), who + ": not taken");
                    check(game.Character.Inventory.AllIds().Count() >= pack, who + ": no gift");
                    // The next one may get the same thing, and nobody takes a second Lore item.
                    foreach (string gift in game.Character.Inventory.AllIds().ToList()) if (!kept.Remove(gift)) game.Character.Inventory.Take(gift);
                }
        game.BecomeForTest(own);
        game.RestoreQuests(before);
        return (seen.Count, folk);
    }

    /// <summary>The game itself: talk, trades, the journal, spawns, things on the ground and a save.</summary>
    internal static bool RunZone(GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        void Check(bool ok, string what) { if (!ok) errors.Add(what); }
        if (game.Quests is not { } engine) { errors.Add("no scripts"); return Report(world.ZoneCode, errors) == 0; }
        engine.Complained += errors.Add;
        game.Character.DebugUnkillable = true;
        game.TickForTest(1f, 10);
        int asked = 0, answered = 0, traded = 0, topics = 0;
        void Near(SpawnedNpc npc) => world.Player!.TeleportTo(new Vector3(npc.WorldX + 1f, npc.WorldY + .1f, npc.WorldZ));

        var (notes, folk) = StartingNotes(game, world, Check);

        foreach (var npc in game.Content.Npcs.Where(n => n.IsAlive).ToList())
        {
            if (!npc.IsAlive || !engine.Handles(npc, "say") || npc.Def.IsRaidBoss) continue;
            asked++;
            Near(npc);
            game.SelectTarget(npc);
            if (!game.Converse(npc, "Hail, " + npc.Name)) continue;
            answered++;
            if (!npc.IsAlive || !game.Content.InDialog) continue;
            Check(game.Content.DialogOptions.Count > 0 && game.Content.DialogText.Length > 0, $"{npc.Name}: an empty dialog");
            Check(game.Dialog.OptionsAreBelowText && game.Dialog.HiddenHeight.Options <= 1f, $"{npc.Name}: responses out of view");
            int ask = game.Content.DialogOptions.ToList().FindIndex(o => o.Action == DialogAction.Ask);
            if (ask >= 0) { topics++; game.Content.ChooseDialogOption(ask); }
            game.TickForTest(.2f, 2);
        }

        // Every trade, the way a player makes it: greet, and pick the response that hands the things over.
        int gone = 0, bare = 0;
        var met = new HashSet<int>();
        void TradeWith(SpawnedNpc npc)
        {
            if (!npc.IsAlive || !engine.Handles(npc, "trade") || npc.Def.IsRaidBoss) return;
            met.Add(game.TypeForTest(npc));
            Near(npc);
            foreach (var offer in game.ExchangesForTest(npc))
            {
                game.TrustForTest(npc);
                if (!npc.IsAlive) { gone++; continue; }
                string what = $"{npc.Name}: {QuestRecord.List(offer)}";
                // Rewards that a script rolls itself differ from the rehearsal, so some may still lie in the pack.
                foreach (int item in offer.Wants) while (game.Character.Inventory.Take(DroppedItems.IdOf(item))) { }
                foreach (int item in offer.AnyOf ? Enumerable.Repeat(offer.Wants[0], offer.Pieces) : offer.Wants) game.Character.Inventory.Grant(DroppedItems.IdOf(item));
                game.Combat.AddCoins(offer.Copper);
                int coins = game.Combat.CoinsCopper;
                game.Content.EndDialog();
                game.SelectTarget(npc);
                game.TryTalkForTest();
                int give = game.Content.DialogOptions.ToList().FindIndex(o => o.Text == $"Give {QuestRecord.List(offer)}.");
                if (give < 0) { errors.Add($"{what} is not among the responses{(npc.IsAlive ? "" : ", gone after the greeting")}"); continue; }
                game.Content.ChooseDialogOption(give);
                Check(game.QuestRecord.Find(QuestRecord.IdOf(game.TypeForTest(npc), npc.Def.HomeZone ?? world.ZoneCode, offer)) is { Done: true }, $"{what} is not complete");
                foreach (int item in offer.Wants.Distinct().Where(i => !offer.Gives.Any(g => g.Contains(i))))
                    while (game.Character.Inventory.Take(DroppedItems.IdOf(item))) errors.Add($"{what}: {QuestRecord.NameOf(item)} came back");
                Check(game.Combat.CoinsCopper >= coins - offer.Copper, $"{what} took too much money");
                foreach (var g in offer.Gives) foreach (int item in g) while (game.Character.Inventory.Take(DroppedItems.IdOf(item))) { }
                traded++;
                if (!offer.Rewards) bare++;
            }
            game.TickForTest(.2f, 2);
        }
        foreach (var npc in game.Content.Npcs.Where(n => n.IsAlive).ToList()) TradeWith(npc);
        // Those who only come now and then, or when a script calls them.
        int called = 0;
        foreach (var type in game.Content.Zone.Scripted?.Types.Values.Where(t => !met.Contains(t.Id)).ToList() ?? [])
        {
            if (QuestScripts.Find(world.ZoneCode, type.Id, type.Name) == null || engine.World.Spawn(type.Id, 0, engine.World.PlayerPlace) is not { } guest) continue;
            called++;
            TradeWith(guest);
            if (guest.IsAlive) engine.World.Remove(guest, false);
        }
        Check(game.QuestRecord.Notes.Count > 0 || traded == 0, "nothing in the journal");
        game.Journal.Open();
        game.Journal.Close();
        game.QuestRecord.Tracked = game.QuestRecord.Notes.Take(3).Select(n => n.Id).ToList();
        int open = game.QuestRecord.Notes.Take(3).Count(n => !n.Done);
        game.Journal.Refresh();
        Check(game.QuestRecord.Tracked.Count == open && game.Journal.TrackerPanel.Visible == open > 0, "finished quests stay in the tracker");

        int ground = game.GroundForTest.Count;
        if (game.GroundForTest.FirstOrDefault() is { } thing)
        {
            world.Player!.TeleportTo(game.PlaceForTest(thing));
            foreach (string id in game.Character.Inventory.AllIds().ToList()) game.Character.Inventory.Take(id);
            int before = game.Character.Inventory.AllIds().Count();
            Check(game.PickUp(thing) && game.Character.Inventory.AllIds().Count() == before + 1 && game.GroundForTest.Count == ground - 1, "picking up " + thing.Item);
        }

        game.QuestRecord.Memory.Set("test", "7", 0, 0, 0);
        game.QuestRecord.Bind = new("gfaydark", 1, 2, 3, 4);
        var save = new CharacterSave();
        save.Capture(world);
        var copy = System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(save))!;
        Check(copy.QuestRecord!.Notes.Count == game.QuestRecord.Notes.Count && copy.QuestRecord.Memory.For(1, 1, 0).Any(m => m.Name == "test")
            && copy.QuestRecord.Notes.Zip(game.QuestRecord.Notes).All(p => p.First.Gives.Count == p.Second.Gives.Count && p.First.Wants.SequenceEqual(p.Second.Wants)), "a save round trip");
        Check(System.Text.Json.JsonSerializer.Deserialize<CharacterSave>("{}")!.QuestRecord == null, "an older save");
        Check(copy.QuestRecord.Tracked.SequenceEqual(game.QuestRecord.Tracked), "the tracker was not saved");
        Check(copy.QuestRecord.Bind == game.QuestRecord.Bind, "the bind point was not saved");
        game.QuestRecord.Bind = null;

        var clock = System.Diagnostics.Stopwatch.StartNew();
        int count = game.Content.Npcs.Count;
        game.TickForTest(120f, 1200);
        GD.Print($"QUESTS {world.ZoneCode}: {asked} with talk, {answered} answered a hail, {topics} follow-ups, {traded} trades ({bare} without a reward, {gone} not tried, the creature had left), {called} called for it, {notes} starting notes for {folk} kinds of character, {ground} things on the ground, "
            + $"{game.QuestRecord.Notes.Count} notes, {count} then {game.Content.Npcs.Count} creatures, two minutes took {clock.Elapsed.TotalSeconds:0.0} s");
        return Report(world.ZoneCode, errors) == 0;
    }
}

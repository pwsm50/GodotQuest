using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;

namespace CampCheck.Diagnostics;

/// <summary>Runs quest scripts against a make-believe zone. CAMP_CHECK_QUESTS_ONLY=1 runs this and the check in the real zone.</summary>
internal static class QuestChecks
{
    /// <summary>A zone without a floor: creatures come and go, and everything the player gets is written down.</summary>
    internal sealed class Stage : QuestWorld
    {
        private static readonly Dictionary<string, int> Ids = ReadIds();
        private readonly List<SpawnedNpc> _living = [];
        private readonly Dictionary<SpawnedNpc, EqPlace> _places = new();

        internal Stage(string zone)
        {
            Zone = zone;
            ZoneId = Ids.GetValueOrDefault(zone);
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
        internal readonly Dictionary<int, int> Moved = new();

        public override string Zone { get; }
        public override int ZoneId { get; }
        public override ZonePopulation? Scripted { get; }
        public override IEnumerable<SpawnedNpc> Living => _living.Where(n => n.IsAlive);
        public override double Now => Time;
        public override string PlayerName => "Tester";
        public override int Level => 50;
        public override int Race => 1;
        public override int Class => 1;
        public override int Deity => 140;
        public override int Gender => 0;
        public override QuestMemory Memory { get; } = new();
        public override EqPlace PlaceOf(SpawnedNpc npc) => _places.GetValueOrDefault(npc);
        public override EqPlace HomeOf(SpawnedNpc npc) => PlaceOf(npc);
        public override int StandingWith(SpawnedNpc npc) => Points;
        public override int Standing(int faction) => Points;
        public override void ChangeStanding(int faction, int amount) => Moved[faction] = Moved.GetValueOrDefault(faction) + amount;
        public override void Speak(SpawnedNpc npc, string words, Speech how) => Said.Add(words);
        public override void Tell(string text) => Said.Add(text);
        public override bool Has(int item) => Pack.Contains(item);
        public override void Give(int item, int count) => Pack.AddRange(Enumerable.Repeat(item, count));
        public override bool Take(int item) => Pack.Remove(item);
        public override void AddCopper(int copper) => Copper += copper;
        public override void AddExperience(int xp) => Xp += xp;

        public override SpawnedNpc? Spawn(int type, int grid, EqPlace at)
        {
            if (Scripted?.Types.GetValueOrDefault(type) is not { } kind) return null;
            var npc = new SpawnedNpc { Def = new NpcDef { Id = $"stage_{_living.Count}" }.As(kind, kind.Level) };
            npc.CurrentHp = npc.MaxHp;
            _living.Add(npc);
            _places[npc] = at;
            return npc;
        }

        public override void Remove(SpawnedNpc npc, bool timer) => npc.IsAlive = false;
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
                        if (DroppedItems.FindId(item) == null) { u++; found.Add($"{folder} {npc.Name}: no item {item}"); }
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
}

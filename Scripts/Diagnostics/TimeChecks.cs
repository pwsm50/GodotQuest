using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The Plane of Time from the first dial to the end of Quarm, with EverQuest's own scripts on a make-believe stage.
/// CAMP_CHECK_TIME_ONLY=1. Needs no EverQuest files.
/// </summary>
internal static class TimeChecks
{
    private static readonly HashSet<int> Bosses = [223000, 223001, 223002, 223003, 223004, 223005, 223006, 223007, 223008];

    internal static bool Run()
    {
        int failures = 0;
        void Check(bool ok, string what) { GD.Print($"TIME {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) failures++; }
        int before = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        try { Climb(Check); }
        finally { Expansions.Set(before); }
        GD.Print($"TIME {failures} failures");
        return failures == 0;
    }

    private static (QuestChecks.Stage, QuestEngine) Enter(string zone, QuestMemory memory, Action<bool, string> check)
    {
        var stage = new QuestChecks.Stage(zone, memory) { Grown = 65 };
        var engine = new QuestEngine(stage);
        stage.Came = engine.Arrive;
        engine.Complained += c => check(false, c);
        foreach (int type in stage.Scripted!.Types.Values.Where(t => t.Name == "").Select(t => t.Id).Where(id => id is 219053 or 223077 or 223078)) stage.Spawn(type, 0, default);
        return (stage, engine);
    }

    private static void Climb(Action<bool, string> check)
    {
        var memory = new QuestMemory();
        void Dial(int friends)
        {
            var (hall, dials) = Enter("potimea", memory, check);
            (hall.Friends, hall.Went) = (friends, 0);
            dials.ClickDoor(8);
            for (int i = 0; i < 3; i++) { hall.Time += 1; dials.Tick(1); }
            check(hall.Went == (friends > 5 ? 223 : 0), $"a dial with {friends} others leads to {hall.Went}: {string.Join(" ", hall.Said)}");
        }
        Dial(3);
        Dial(6);

        var (stage, engine) = Enter("potimeb", memory, check);
        stage.Stands = new(851, -141, 396, 0);
        stage.Friends = 6;
        var seen = new List<string>();
        var beaten = new HashSet<int>();
        // Hits the first creature it may, a tenth at a time, until nothing is left or the time is up.
        void Fight(double seconds, Func<bool> until)
        {
            for (double end = stage.Time + seconds; stage.Time < end && !until();)
            {
                stage.Time += 1;
                engine.Tick(1);
                seen.AddRange(stage.Said);
                stage.Said.Clear();
                // Whoever walks a route is at each stop at once and stays as long as it says.
                foreach (var walker in stage.Living.Where(n => n is { Halted: false, Route: { } way } && n.PathIndex < way.Points.Count).ToList())
                {
                    if ((walker.WaitTimer -= 1) > 0) continue;
                    walker.WaitTimer = walker.Route!.Points[walker.PathIndex].WaitSeconds;
                    engine.Reach(walker, walker.PathIndex++);
                }
                var foe = stage.Living.Where(n => n.Name != "" && !engine.LifeOf(n).Safe).OrderBy(n => Bosses.Contains(n.Def.NpcTypeId)).FirstOrDefault();
                stage.Foes.Clear();
                if (foe == null) continue;
                stage.Foes.Add(foe);
                if ((foe.CurrentHp -= Math.Max(1, foe.MaxHp / (Bosses.Contains(foe.Def.NpcTypeId) ? 40 : 2))) > 0) continue;
                beaten.Add(foe.Def.NpcTypeId);
                foe.IsAlive = false;
                engine.Die(foe, true);
            }
        }
        void Wait() { for (int i = 0; i < 2; i++) { stage.Time += 1; engine.Tick(1); } }
        string Left() => string.Concat(stage.Living.Where(n => n.Name != "").Select(n => $", {n.Name} {(engine.LifeOf(n).Safe ? "watches" : "lives")}"));
        bool Told(string words) => seen.Any(s => s.Contains(words));

        engine.FirePlayer("enter_zone");
        for (int i = 0; i < 6; i++) { stage.Time += 1; engine.Tick(1); }
        check(stage.Stands is { X: < 0, Y: > 500 }, $"from the graveyard the dial puts the player into a trial: {stage.Stands}");
        check(memory.For(0, 223, stage.Date).Any(m => m.Name == "time_instance") || memory.For(223077, 223, stage.Date).Any(m => m.Name.StartsWith("time_kills")), "the character belongs to this raid from now on");
        engine.ClickDoor(42);
        engine.Tick(1);
        check(stage.Opened.Count == 0, "the walls are shut during the trials");
        // The dial led to the trial of air. The walls of a trial that is won lead to the next.
        foreach (var (name, y, wall) in new[] { ("air", 1352f, 46), ("earth", 1636f, 42), ("undead", 1103f, 29), ("water", 857f, 25), ("fire", 569f, 5) })
        {
            check(stage.Went == 223 && Math.Abs(stage.Stands.Y - y) < 60, $"the player is in the trial of {name}: {stage.Stands.Y}");
            int had = beaten.Count, focus = seen.Count(s => s.StartsWith("Ethereal mists"));
            Fight(400, () => seen.Count(s => s.StartsWith("Ethereal mists")) > focus);
            check(seen.Count(s => s.StartsWith("Ethereal mists")) > focus, $"the trial of {name} is won after {beaten.Count - had} kinds of creatures");
            engine.ClickDoor(wall);
            Wait();
        }
        Fight(120, () => Told("one additional hour"));
        check(Told("one additional hour"), "the second phase begins after the gods have talked");
        engine.ClickDoor(42);
        engine.Tick(1);
        check(stage.Opened.Contains(42), "now the walls of the trials open");
        Fight(900, () => Told("an additional one hour and fifteen minutes"));
        check(Told("an additional one hour and fifteen minutes"), "the third phase begins");
        Fight(1500, () => Told("four additional hours"));
        check(Told("four additional hours"), "the fourth phase begins");
        Wait();
        engine.ClickDoor(17);
        check(stage.Went == 223, $"Tallon's portal stays closed while he lives: {stage.Went}{Left()}");
        engine.ClickDoor(62);
        Wait();
        check(stage.Stands.Z > 340 && stage.Stands.X < -400, $"the portal leads up to the gods' rooms: {stage.Stands}");
        Fight(900, () => seen.Count(s => s.Contains("four additional hours")) > 1);
        check(new[] { 223000, 223001, 223002, 223003 }.All(beaten.Contains), "Vallon, Tallon, Terris Thule and Saryrn are dead");
        engine.ClickDoor(17);
        check(stage.Went != 223, "now the portal leads out");
        Fight(1500, () => Told("two additional hours"));
        check(new[] { 223004, 223005, 223006, 223007 }.All(beaten.Contains), $"Cazic Thule, Bertoxxulous, Rallos Zek and Innoruuk are dead: {string.Join(",", beaten.Where(Bosses.Contains))}");
        Wait();
        check(stage.Living.Any(n => n.Name == "Quarm"), "Quarm waits");

        // Everybody dies and the zone empties. Whoever comes back does not begin again.
        Dial(6);
        var (again, second) = Enter("potimeb", memory, check);
        again.Stands = new(851, -141, 396, 0);
        second.FirePlayer("enter_zone");
        for (int i = 0; i < 120; i++) { again.Time += 1; second.Tick(1); }
        check(again.Living.Any(n => n.Name == "Quarm"), "after a wipe the raid goes on with Quarm");

        Fight(900, () => beaten.Contains(223008));
        check(beaten.Contains(223008), "Quarm falls");
        Fight(200, () => false);
        check(Told("Zebuxoruk") || stage.Living.Any(n => n.Name.Contains("Zebuxoruk")) || beaten.Contains(223159), "and Zebuxoruk is free");
        GD.Print($"TIME      {beaten.Count} kinds of creatures beaten, {stage.Bare.Count} of them without loot, {stage.Time:0} seconds");
    }
}

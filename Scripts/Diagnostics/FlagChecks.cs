using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The flags of the Planes of Power, from the first talk to the Plane of Time, with EverQuest's own scripts on a make-believe stage.
/// CAMP_CHECK_FLAGS_ONLY=1. Needs no EverQuest files.
/// </summary>
internal static class FlagChecks
{
    internal static bool Run()
    {
        int failures = 0;
        void Check(bool ok, string what) { GD.Print($"FLAGS {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) failures++; }
        int before = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        try
        {
            Climb(Check);
            foreach (var plane in PlaneAccess.All) Check(ZoneExits.Knows(plane.Zone) && QuestChecks.Stage.IdOf(plane.Zone) == plane.Id, $"{plane.Zone} is zone {plane.Id}");
        }
        finally { Expansions.Set(before); }
        GD.Print($"FLAGS {failures} failures");
        return failures == 0;
    }

    private static void Climb(Action<bool, string> check)
    {
        var memory = new QuestMemory();
        QuestChecks.Stage stage = null!;
        QuestEngine engine = null!;
        void Enter(string zone)
        {
            stage = new QuestChecks.Stage(zone, memory);
            engine = new QuestEngine(stage);
            stage.Came = engine.Arrive;
            engine.Complained += c => check(false, c);
        }
        void Heard(string what) { if (OS.GetEnvironment("CAMP_CHECK_FLAGS_ONLY") == "talk") foreach (string line in stage.Said) GD.Print($"FLAGS    {what}: {line}"); }
        SpawnedNpc Meet(string name)
        {
            if (stage.Living.LastOrDefault(n => n.Name == name) is { } there) return there;
            var type = stage.Scripted!.Types.Values.First(t => t.Name == name && (engine.Registers(t.Id) || QuestScripts.Find(stage.Zone, t.Id, t.Name) != null) || t.Id.ToString() == name);
            if (stage.Living.LastOrDefault(n => n.Def.NpcTypeId == type.Id) is { } here) return here;
            var npc = stage.Spawn(type.Id, 0, default)!;
            engine.Tick(0);
            return npc;
        }
        void Talk(string name, params string[] words)
        {
            var npc = Meet(name);
            stage.Said.Clear();
            foreach (string w in words) engine.Say(npc, w);
            Heard($"{name} {npc.Def.NpcTypeId}");
        }
        void Kill(string name)
        {
            var npc = Meet(name);
            npc.IsAlive = false;
            engine.Die(npc, byPlayer: true);
            for (int i = 0; i < 4; i++) { stage.Time += 1; engine.Tick(1); }
        }
        string Mark(string name) => memory.For(0, 0, 0).Where(m => m.Name == name).Select(m => m.Value).FirstOrDefault() ?? "";
        void Is(string name, string value, string how) => check(Mark(name) == value, $"{how} ({name} {Mark(name)})");
        bool Opens(string from, int door, string to)
        {
            Enter(from);
            engine.ClickDoor(door);
            return PlaneAccess.WhyNot(to, 65, memory) == null;
        }

        check(!Opens("potranquility", 21, "povalor") && !Opens("potranquility", 12, "codecay") && !Opens("potranquility", 93, "potorment")
            && !Opens("potranquility", 48, "bothunder") && !Opens("potranquility", 84, "powater") && stage.Said.Count > 0, "without flags at level 50 the portals stay shut and say so");

        Enter("pojustice");
        Talk("Mavuin", "Hail", "information");
        Is("mavuin", "1", "Mavuin asks for help");
        stage.Pack.Add(31842);
        Talk("The Tribunal", "I am here on behalf of Mavuin");
        Is("mavuin", "2", "a mark of a trial convinces the Tribunal");
        Talk("Mavuin", "Hail");
        Is("mavuin", "3", "Mavuin is grateful");
        check(Opens("potranquility", 21, "povalor") && PlaneAccess.WhyNot("postorms", 50, memory) == null, "Valor and Storms open");

        Enter("potranquility");
        Talk("Adler Fuirstel", "ward");
        Is("fuirstel", "1", "Adler asks for the ward");
        Enter("podisease");
        engine.FirePlayer("zone", e => e["zone_id"] = 200);
        check(PlaneAccess.WhyNot("codecay", 50, memory) != null, "the pipe in the Plane of Disease stays shut before Grummus falls");
        Kill("Grummus");
        Talk("A Planar Projection", "Hail");
        Is("fuirstel", "2", "Grummus falls and his projection gives the ward");
        engine.FirePlayer("zone", e => e["zone_id"] = 200);
        check(PlaneAccess.WhyNot("codecay", 50, memory) == null, "the Crypt of Decay opens through the pipe");
        Enter("potranquility");
        Talk("Elder Fuirstel", "Hail");
        Is("fuirstel", "3", "Milyk takes the ward");
        Enter("codecay");
        Kill("High Priest Ultor Szanvon");
        Talk("Tarkil Adan", "Hail");
        Is("bertox_key", "1", "Ultor Szanvon falls and Tarkil Adan opens the way to the throne");
        Kill("Bertoxxulous");
        Talk("A Planar Projection", "Hail");
        Enter("potranquility");
        Talk("Elder Fuirstel", "Hail");
        Is("fuirstel", "5", "Bertoxxulous falls and Milyk is well");

        Talk("Adroha Jezith", "tortured by nightmares");
        Is("thelin", "1", "Adroha tells of Thelin");
        check(!Opens("ponightmare", 59, "nightmareb"), "the Lair of Terris Thule stays shut");
        // The maze is a walk with waves of creatures, which the stage cannot play. Its last word is what counts.
        memory.Set("thelin", "2", 0, 0, 0);
        check(Opens("ponightmare", 59, "nightmareb"), "after the maze the lair opens");
        Enter("nightmareb");
        Kill("Terris Thule");
        Talk("A Planar Projection", "Hail");
        Enter("potranquility");
        Talk("Elder Poxbourne", "Hail");
        Is("thelin", "4", "Terris Thule falls and Poxbourne has Thelin back");
        check(Opens("potranquility", 93, "potorment"), "Torment opens");
        Talk("Fahlia Shadyglade", "I will go");
        Is("tylis", "1", "Fahlia sends you to Tylis");
        Enter("potorment");
        Kill("The Keeper of Sorrows");
        Talk("207318", "Hail");
        Is("tylis", "2", "the Keeper of Sorrows falls and Tylis is free");
        Kill("Saryrn");
        Talk("A Planar Projection", "Hail");
        Is("saryrn", "1", "Saryrn gives half of the cipher");

        Enter("povalor");
        check(!Opens("povalor", 3, "hohonora"), "the Halls of Honor stay shut");
        Kill("Aerin`Dar");
        Talk("A Planar Projection", "Hail");
        check(Opens("povalor", 3, "hohonora"), "Aerin`Dar falls and the Halls of Honor open");
        Enter("hohonora");
        Talk("211051", "ready");
        Kill("A Custodian of Marr");
        Kill("Rydda`Dar");
        Talk("211117", "Hail");
        Is("hohtrials", "100", "Rydda`Dar falls and the first trial counts");
        check(!Opens("hohonora", 19, "hohonorb"), "one trial does not open the Temple of Marr");
        memory.Set("hohtrials", "111", 0, 0, 0);
        check(Opens("hohonora", 19, "hohonorb"), "three trials do");
        Enter("hohonorb");
        Kill("Lord Mithaniel Marr");
        Talk("A Planar Projection", "Hail");
        check(Mark("mmarr") == "1" && Mark("mmarr_book") == "1", "Mithaniel Marr gives his half of the cipher and his book");

        Enter("postorms");
        var askr = Meet("Askr the Lost");
        engine.Trade(askr, [11487], 0);
        engine.Trade(askr, [11488], 0);
        Is("karana", "2", "Askr takes the bag and the meld");
        check(Opens("postorms", 4, "bothunder"), "the shrine opens the Bastion of Thunder");
        Enter("bothunder");
        Talk("209158", "Hail");
        check(stage.Went == 209, "the vortex leads up to Agnarr");
        Kill("Agnarr the Storm Lord");
        Talk("Karana", "Hail", "follow the path of the Fallen");
        Is("karana", "4", "Agnarr falls and Karana speaks");

        Enter("poknowledge");
        Talk("Grand Librarian Maelin", "Hail", "lore", "lore");
        check(Mark("cipher") == "1" && Mark("zebuxoruk") == "1", "Maelin reads the cipher and the lore");

        Enter("poinnovation");
        Talk("Giwin Mirakon", "test the machine");
        Kill("Manaetic Behemoth");
        Talk("206203", "Hail");
        Is("zeks", "2", "the Behemoth falls and Giwin invites you to Drunder");
        check(Opens("potranquility", 24, "potactics"), "Drunder opens");
        Enter("potactics");
        Kill("214317");
        Talk("214324", "Hail");
        Kill("214026");
        Talk("214323", "Hail");
        Is("zeks", "5", "Vallon and Tallon Zek fall");
        Enter("poknowledge");
        Talk("Grand Librarian Maelin", "information");
        Is("zeks", "6", "Maelin reads their notes");
        check(Opens("potranquility", 22, "solrotower"), "the Tower of Solusek Ro opens");
        Enter("potactics");
        Kill("Rallos Zek the Warlord");
        Talk("214322", "Hail");
        Is("zeks", "7", "Rallos Zek falls");
        Enter("potranquility");
        Talk("Miak the Searedsoul", "portal's destination");
        memory.Set("sol_room", "11111", 0, 0, 0);
        Enter("solrotower");
        engine.ClickDoor(44);
        check(stage.Went == 212, "five rooms and the Zeks lead to Solusek Ro");
        Kill("Solusek Ro");
        Talk("A Planar Projection", "Hail");
        engine.FirePlayer("zone", e => e["zone_id"] = 217);
        check(PlaneAccess.WhyNot("pofire", 50, memory) == null, "Solusek Ro falls and the Plane of Fire opens");

        Enter("poknowledge");
        Talk("Grand Librarian Maelin", "information");
        Is("zebuxoruk", "2", "Maelin sends you to the elements");
        check(Opens("potranquility", 84, "powater") && new[] { "poair", "poeartha" }.All(z => PlaneAccess.WhyNot(z, 50, memory) == null), "Water, Air and Earth open");
        memory.Set("earthb_key", "1", 0, 0, 0);
        Enter("poeartha");
        engine.ClickDoor(9);
        check(stage.Went == 222 && PlaneAccess.WhyNot("poearthb", 50, memory) == null, "the Arbitor's word leads to Ragrax");
        Enter("poinnovation");
        engine.ClickDoor(145);
        check(PlaneAccess.WhyNot("potimea", 65, memory) != null, "the machine does nothing without the Quintessence");
        stage.Pack.Add(29165);
        engine.ClickDoor(145);
        check(stage.Went == 219 && PlaneAccess.WhyNot("potimea", 65, memory) == null && PlaneAccess.WhyNot("potimeb", 65, memory) == null, "the machine leads to the Plane of Time");
        check(PlaneAccess.WhyNot("potimea", 63, memory) != null, "but not below level 64");

        Enter("poknowledge");
        engine.Say(Meet("Seer Mal Nae`Shi"), "guided meditation");
        int seen = stage.Said.Count;
        check(Mark("time") == "1" && seen > 5, $"the Seer tells of it in {seen} lines");

        PlaneAccess.SetAll(memory, false);
        check(PlaneAccess.All.All(p => !p.NeedsFlag || PlaneAccess.WhyNot(p.Zone, 65, memory) != null) && memory.Marks.Count == 0, "Debug Mode takes every flag back" + string.Concat(memory.Marks.Keys.Select(k => " " + k)));
        PlaneAccess.SetAll(memory, true);
        check(PlaneAccess.All.All(p => PlaneAccess.WhyNot(p.Zone, 65, memory) == null), "and gives them all");

        // By level alone.
        var climber = new QuestMemory();
        bool Lets(int door, string to, int level)
        {
            var hall = new QuestChecks.Stage("potranquility", climber) { Grown = level };
            new QuestEngine(hall).ClickDoor(door);
            return PlaneAccess.WhyNot(to, level, climber) == null;
        }
        check(!Lets(21, "povalor", 54) && Lets(21, "povalor", 55) && Lets(12, "codecay", 55) && Lets(93, "potorment", 55) && !Lets(48, "bothunder", 61)
            && Lets(48, "bothunder", 62) && Lets(23, "hohonora", 62) && !Lets(22, "solrotower", 65) && !Lets(84, "powater", 65), "levels 55 and 62 open what they opened in EverQuest");
        climber = new QuestMemory();
        var keyed = new QuestChecks.Stage("potranquility", climber);
        keyed.Pack.Add(9294);
        new QuestEngine(keyed).ClickDoor(12);
        check(PlaneAccess.WhyNot("codecay", 50, climber) == null, "the key to the crypt does it as well");
    }
}

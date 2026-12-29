using CampCheck.Game.Quests;

namespace CampCheck.Game.Content;

/// <summary>
/// Who may enter the Planes of Power: from what level, and with which flag. The numbers are those of TAKP's zone table.
/// The quest scripts give the flags, QuestMemory.Zones keeps them. See docs/reference/planar-flags.md.
/// </summary>
internal static class PlaneAccess
{
    /// <param name="Id">EverQuest's number of the zone, which is also the number of its flag.</param>
    /// <param name="Hint">What the character has to do for the flag.</param>
    internal sealed record Plane(int Id, string Zone, int Level, string? Hint = null)
    {
        internal bool NeedsFlag => Hint != null;
        internal string Name => Zone switch
        {
            "poearthb" => "Plane of Earth, Ragrax", "potimea" => "Plane of Time, entrance", "potimeb" => "Plane of Time, trials", _ => ZoneExits.NameOf(Zone),
        };
    }

    internal static readonly Plane[] All =
    [
        new(203, "potranquility", 46), new(204, "ponightmare", 46), new(205, "podisease", 46), new(206, "poinnovation", 46), new(201, "pojustice", 46),
        new(200, "codecay", 46, "Level 55, or Grummus in the Plane of Disease"),
        new(208, "povalor", 46, "Level 55, or a trial in the Plane of Justice for Mavuin"),
        new(210, "postorms", 46, "Level 55, or a trial in the Plane of Justice for Mavuin"),
        new(207, "potorment", 46, "Level 55, or Terris Thule and Bertoxxulous, for Poxbourne and Fuirstel in Tranquility"),
        new(221, "nightmareb", 46, "Thelin's maze in the Plane of Nightmares, for Adroha Jezith in Tranquility"),
        new(214, "potactics", 46, "Level 60, or the Manaetic Behemoth in the Plane of Innovation, for Giwin Mirakon"),
        new(211, "hohonora", 0, "Level 62, or Aerin`Dar in the Plane of Valor"),
        new(209, "bothunder", 46, "Level 62, or the giants of the Plane of Storms, for Askr the Lost"),
        new(220, "hohonorb", 0, "The three trials in the Halls of Honor"),
        new(212, "solrotower", 46, "Saryrn, Mithaniel Marr, Vallon and Tallon Zek, for Grand Librarian Maelin in Knowledge"),
        new(217, "pofire", 46, "Solusek Ro and Rallos Zek, for Miak in Tranquility"),
        new(215, "poair", 46, "Karana and Mithaniel Marr, for Grand Librarian Maelin in Knowledge"),
        new(216, "powater", 46, "Karana and Mithaniel Marr, for Grand Librarian Maelin in Knowledge"),
        new(218, "poeartha", 46, "Karana and Mithaniel Marr, for Grand Librarian Maelin in Knowledge"),
        new(222, "poearthb", 46, "The Mystical Arbitor of Earth in the Plane of Earth"),
        new(219, "potimea", 64, "The machine in the Plane of Innovation, with the Quintessence of Elements"),
        new(223, "potimeb", 64, "The machine in the Plane of Innovation, with the Quintessence of Elements"),
    ];

    private static readonly Dictionary<string, Plane> ByZone = All.ToDictionary(p => p.Zone);
    internal static Plane? Of(string zone) => ByZone.GetValueOrDefault(zone);
    internal static int IdOf(string zone) => Of(zone)?.Id ?? 0;

    /// <summary>The older planes that ask for a level and nothing else. Fear has done so since the patch of 10 August 1999.</summary>
    private static readonly Dictionary<string, int> Lowest = new() { ["fearplane"] = 46, ["hateplane"] = 46, ["airplane"] = 46, ["growthplane"] = 46 };

    /// <summary>Why a character of this level is too low for one of the older planes, or null. By every way in, and for test players too.</summary>
    internal static string? TooLow(string zone, int level)
        => level < Lowest.GetValueOrDefault(zone) ? $"You must be level {Lowest[zone]} to enter the {ZoneExits.NameOf(zone)}." : null;

    /// <summary>Why the character may not walk in, or null.</summary>
    internal static string? WhyNot(string zone, int level, QuestMemory memory)
    {
        if (Of(zone) is not { } plane) return null;
        if (level < plane.Level) return $"You must be level {plane.Level} to enter {plane.Name}.";
        return !plane.NeedsFlag || memory.Zones.Contains(plane.Id) ? null : $"You do not have the flag to enter {plane.Name}.";
    }

    /// <summary>The marks of a character who has done everything, by the names of the quest scripts.</summary>
    private static readonly (string Name, string Value)[] Finished =
    [
        ("mavuin", "3"), ("thelin", "4"), ("poi_door", "1"), ("zeks", "7"), ("fuirstel", "5"), ("grummus", "1"), ("aerindar", "2"), ("bertox_key", "1"),
        ("hohtrials", "111"), ("tylis", "2"), ("cipher", "1"), ("sol_room", "11111"), ("zebuxoruk", "2"), ("pofire", "2"), ("time", "1"), ("earthb_key", "1"),
    ];
    /// <summary>Marks on the way there, and those that wait for the Seer in the Plane of Knowledge.</summary>
    private static readonly string[] Passing =
    [
        "seventh", "mmarr", "mmarr_book", "saryrn", "karana", "cl_grummus", "cl_maze", "cl_behemoth", "cl_aerindar", "cl_terris", "cl_bertox", "cl_keeper",
        "cl_saryrn", "cl_vallon", "cl_tallon", "cl_rallos", "cl_karana", "cl_mmarr", "cl_mmarr_book", "cl_solusek",
    ];

    /// <summary>Gives every flag at once, or takes all of them. For Debug Mode.</summary>
    internal static void SetAll(QuestMemory memory, bool given)
    {
        foreach (string name in Finished.Select(f => f.Name).Concat(Passing)) memory.Forget(name, 0, 0);
        memory.Zones.RemoveWhere(z => All.Any(p => p.Id == z));
        if (!given) return;
        foreach (var (name, value) in Finished) memory.Set(name, value, 0, 0, 0);
        foreach (var plane in All.Where(p => p.NeedsFlag)) memory.Zones.Add(plane.Id);
    }
}

// Display names for the extracted zones and NPC model codes. Codes not listed fall back to "EQ model <CODE>".
static class Names
{
    private static readonly (string era, string shortName, string name)[] Named =
    {
        ("classic","qeynos","South Qeynos"),("classic","qeynos2","North Qeynos"),("classic","qrg","Surefall Glade"),
        ("classic","qeytoqrg","Qeynos Hills"),("classic","highpass","Highpass Hold"),("classic","highkeep","High Keep"),
        ("classic","freportn","North Freeport"),("classic","freportw","West Freeport"),("classic","freporte","East Freeport"),
        ("classic","runnyeye","Clan RunnyEye"),("classic","qey2hh1","West Karana"),("classic","northkarana","North Karana"),
        ("classic","southkarana","South Karana"),("classic","eastkarana","East Karana"),("classic","beholder","Gorge of King Xorbb"),
        ("classic","blackburrow","Blackburrow"),("classic","paw","Infected Paw"),("classic","rivervale","Rivervale"),
        ("classic","kithicor","Kithicor Forest"),("classic","commons","West Commonlands"),("classic","ecommons","East Commonlands"),
        ("classic","erudnint","Erudin Palace"),("classic","erudnext","Erudin"),("classic","nektulos","Nektulos Forest"),
        ("classic","lavastorm","Lavastorm Mountains"),("classic","halas","Halas"),("classic","everfrost","Everfrost Peaks"),
        ("classic","soldunga","Solusek's Eye"),("classic","soldungb","Nagafen's Lair"),("classic","misty","Misty Thicket"),
        ("classic","nro","North Ro"),("classic","sro","South Ro"),("classic","befallen","Befallen"),("classic","oasis","Oasis of Marr"),
        ("classic","tox","Toxxulia Forest"),("classic","hole","The Hole"),("classic","neriaka","Neriak Foreign Quarter"),
        ("classic","neriakb","Neriak Commons"),("classic","neriakc","Neriak Third Gate"),("classic","najena","Najena"),
        ("classic","qcat","Qeynos Catacombs"),("classic","innothule","Innothule Swamp"),("classic","feerrott","The Feerrott"),
        ("classic","cazicthule","Cazic-Thule"),("classic","oggok","Oggok"),("classic","rathemtn","Rathe Mountains"),
        ("classic","lakerathe","Lake Rathetear"),("classic","grobb","Grobb"),("classic","gfaydark","Greater Faydark"),
        ("classic","akanon","Ak'Anon"),("classic","steamfont","Steamfont Mountains"),("classic","lfaydark","Lesser Faydark"),
        ("classic","crushbone","Crushbone"),("classic","mistmoore","Castle Mistmoore"),("classic","kaladima","South Kaladim"),
        ("classic","felwithea","North Felwithe"),("classic","felwitheb","South Felwithe"),("classic","unrest","Estate of Unrest"),
        ("classic","kedge","Kedge Keep"),("classic","guktop","Upper Guk"),("classic","gukbottom","Lower Guk"),
        ("classic","kaladimb","North Kaladim"),("classic","butcher","Butcherblock Mountains"),("classic","oot","Ocean of Tears"),
        ("classic","cauldron","Dagnor's Cauldron"),("classic","airplane","Plane of Sky"),("classic","fearplane","Plane of Fear"),
        ("classic","permafrost","Permafrost Keep"),("classic","kerraridge","Kerra Isle"),("classic","paineel","Paineel"),
        ("classic","hateplane","Plane of Hate"),("classic","arena","The Arena"),("classic","erudsxing","Erud's Crossing"),
        ("kunark","fieldofbone","Field of Bone"),("kunark","warslikswood","Warsliks Woods"),("kunark","soltemple","Temple of Solusek Ro"),
        ("kunark","droga","Temple of Droga"),("kunark","cabwest","West Cabilis"),("kunark","cabeast","East Cabilis"),
        ("kunark","swampofnohope","Swamp of No Hope"),("kunark","firiona","Firiona Vie"),("kunark","lakeofillomen","Lake of Ill Omen"),
        ("kunark","dreadlands","Dreadlands"),("kunark","burningwood","Burning Woods"),("kunark","kaesora","Kaesora"),
        ("kunark","sebilis","Old Sebilis"),("kunark","citymist","City of Mist"),("kunark","skyfire","Skyfire Mountains"),
        ("kunark","frontiermtns","Frontier Mountains"),("kunark","overthere","The Overthere"),("kunark","emeraldjungle","Emerald Jungle"),
        ("kunark","trakanon","Trakanon's Teeth"),("kunark","timorous","Timorous Deep"),("kunark","kurn","Kurn's Tower"),
        ("kunark","karnor","Karnor's Castle"),("kunark","chardok","Chardok"),("kunark","dalnir","Dalnir"),
        ("kunark","charasis","Howling Stones"),("kunark","nurga","Mines of Nurga"),("kunark","veeshan","Veeshan's Peak"),
        ("kunark","veksar","Veksar"),("kunark","stonebrunt","Stonebrunt Mountains"),("kunark","warrens","The Warrens"),
    };

    /// <summary>The zones listed here keep their names and eras. All others through Planes of Power come from the game's ZoneLines.json.</summary>
    public static readonly (string era, string shortName, string name)[] Zones = AllZones();

    private static (string, string, string)[] AllZones()
    {
        using var stream = typeof(Names).Assembly.GetManifestResourceStream("ZoneLines.json");
        using var data = System.Text.Json.JsonDocument.Parse(stream);
        string[] eras = { "classic", "kunark", "velious", "luclin", "planes" };
        var named = Named.Select(z => z.shortName).ToHashSet();
        return Named.Concat(data.RootElement.GetProperty("zones").EnumerateObject().Where(z => !named.Contains(z.Name))
            .Select(z => (eras[z.Value.GetProperty("era").GetInt32()], z.Name, z.Value.GetProperty("name").GetString()))).ToArray();
    }

    public static readonly Dictionary<string, string> Mobs = new()
    {
        ["all"] = "Alligator", ["arm"] = "Armadillo", ["avi"] = "Aviak", ["bat"] = "Bat", ["bea"] = "Bear",
        ["beh"] = "Beholder", ["bet"] = "Beetle", ["bix"] = "Bixie", ["cen"] = "Centaur", ["coc"] = "Cockatrice",
        ["cof"] = "Coffin", ["dra"] = "Dragon", ["drk"] = "Drake", ["drv"] = "Drolvarg", ["eel"] = "Eel",
        ["ele"] = "Elemental", ["eye"] = "Evil Eye", ["fis"] = "Fish", ["fun"] = "Fungus Man", ["gar"] = "Gargoyle",
        ["gia"] = "Giant", ["gnn"] = "Gnoll", ["gob"] = "Goblin", ["gol"] = "Golem", ["gor"] = "Gorilla",
        ["gri"] = "Griffin", ["ghu"] = "Ghoul", ["hag"] = "Hag", ["har"] = "Harpy", ["imp"] = "Imp",
        ["kob"] = "Kobold", ["liz"] = "Lizard", ["lim"] = "Lizard Man", ["lyc"] = "Werewolf", ["mim"] = "Mimic",
        ["min"] = "Minotaur", ["mos"] = "Mosquito", ["orc"] = "Orc", ["peg"] = "Pegasus", ["phx"] = "Phoenix",
        ["pif"] = "Pixie", ["pum"] = "Puma", ["rap"] = "Raptor", ["rat"] = "Rat", ["sar"] = "Sarnak",
        ["scr"] = "Scarecrow", ["ske"] = "Skeleton", ["sku"] = "Skunk", ["sna"] = "Snake", ["spi"] = "Spider",
        ["sph"] = "Sphinx", ["tig"] = "Tiger", ["tre"] = "Treant", ["uni"] = "Unicorn", ["was"] = "Wasp",
        ["wer"] = "Werewolf", ["wil"] = "Will-o-Wisp", ["wol"] = "Wolf", ["wur"] = "Wurm", ["wyv"] = "Wyvern",
        ["yet"] = "Yeti", ["zom"] = "Zombie", ["zof"] = "Zombie (female)", ["ten"] = "Tentacle Terror",
        ["mer"] = "Mermaid", ["goo"] = "Goo", ["lee"] = "Leech", ["inn"] = "Innoruuk", ["caz"] = "Cazic-Thule",
        ["trk"] = "Trakanon", ["frg"] = "Froglok", ["iks"] = "Iksar (NPC)", ["box"] = "Chest",
        ["ship1"] = "Ship", ["ship2"] = "Ship", ["ship3"] = "Ship", ["boat"] = "Boat", ["ske_v2"] = "Skeleton",
    };

    public static string Mob(string code) =>
        Mobs.TryGetValue(code, out var n) ? n : "EQ model " + code.ToUpperInvariant();
}

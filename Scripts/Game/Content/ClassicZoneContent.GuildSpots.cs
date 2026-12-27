using System;
using CampCheck.Game.Characters;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private sealed record Spot(string Name, string Model, float X, float Y, float Z, float Heading);
    private sealed record GuildSpot(string Zone, string Class, Spot Master, Spot? Seller);

    // Server positions from docs/research/zone-populations (takp.json, headings run 0 to 256).
    // Each seller is the closest researched merchant that stands still within 110 EQ units of the
    // guild master. The place and name are researched, but which scrolls they stock is assumed.
    // Null means no merchant stands that close, so nobody sells that guild's scrolls there.
    private static readonly GuildSpot[] GuildSpots =
    {
        new("qeynos2", "MONK", new("LuSun", "hum", 301f, 342f, 3.7f, 175.41f), new("Shenro Kazpur", "hum", 302f, 257f, 17.7f, 249.86f)),
        new("qeynos2", "CLERIC", new("Nomsoe Jusagta", "hum", -260f, -232f, 3.7f, 4.08f), new("Ladia Qursii", "huf", -239f, -227f, 3.7f, 18.36f)),
        new("qeynos2", "PALADIN", new("Astaed Wemor", "hum", -470f, -174f, 33.7f, 62.21f), null),
        new("qeynos2", "ROGUE", new("Renux Herkanor", "huf", 160f, 18f, -30.2f, 230.48f), new("Pelshia Thuxpire", "huf", 160f, 69f, -29.2f, 64.25f)),
        new("qeynos", "PALADIN", new("Runethar Hamest", "hum", -519f, -149f, 6.7f, 64.25f), new("Lisdon Trekka", "hum", -482f, -238f, 3.7f, 70.37f)),
        new("qeynos", "CLERIC", new("Daedet Losaren", "hum", -543f, -175f, 3.7f, 136.66f), new("Oriyame Nelafre", "huf", -539f, -257f, 3.7f, 26.52f)),
        new("qeynos", "WIZARD", new("Daenor Casthopur", "hum", -631f, 282f, 2.7f, 236.6f), new("Khensol Undesta", "hum", -622f, 288f, 3.7f, 21.42f)),
        new("qeynos", "WARRIOR", new("Captain Tillin", "hum", -511f, 37f, 31.7f, 66.29f), new("Rabley Trumend", "hum", -549f, 35f, 3.7f, 22.44f)),
        new("qeynos", "ENCHANTER", new("Basten Ghunret", "hum", -614f, 361f, 3.7f, 96.88f), new("Celamari Marre", "huf", -624f, 330f, 3.7f, 100.96f)),
        new("qeynos", "BARD", new("Belious Naliedin", "hum", -140f, 509f, 3.75f, 4.08f), new("Chalea Volesga", "huf", -132f, 513f, 3.75f, 255.98f)),
        new("qeynos", "MAGICIAN", new("Kinloc Flamepaw", "hum", -663f, 308f, 4.7f, 1.02f), new("Trisco Qental", "hum", -665f, 300f, 4.7f, 259.04f)),
        new("qrg", "DRUID", new("Gerael Woodone", "hum", -395f, -176f, 3.75f, 101.98f), new("Arrivae Valleren", "huf", -300f, -159f, 3.7f, 12.24f)),
        new("qrg", "RANGER", new("Gillarian Naelev", "hum", -35f, 179f, 3.75f, 121.36f), new("Bukem Breewood", "hum", -78f, 106f, 3.7f, 246.8f)),
        new("halas", "WARRIOR", new("Kylan O'Danos", "bam", -492f, 561f, -17.62f, 70.37f), null),
        new("halas", "ROGUE", new("Dun McDowell", "bam", 165f, 277f, 9.3f, 64.25f), new("Leopok Terrilon", "bam", 151f, 205f, 6.3f, 193.77f)),
        new("halas", "SHAMAN", new("Margyn McCann", "baf", 485f, 334f, -19.6f, 188.67f), new("Toralia", "baf", 480f, 340f, -19.6f, 162.15f)),
        new("rivervale", "WARRIOR", new("Sheriff Roglio", "hom", -152f, 92f, 46.1f, 131.56f), new("Rantho Goobler", "hom", -139f, 85f, 4.1f, 193.77f)),
        new("rivervale", "CLERIC", new("Beek Guinders", "hom", -386f, -223f, -12f, 64f), new("Slim Waterman", "hom", -386f, -229f, -13.81f, 65.27f)),
        new("rivervale", "DRUID", new("Hibbs Rootenpaw", "hom", -424f, -36f, -11.8f, 151.95f), new("Ilscent Tagglefoot", "hom", -418f, -28f, -11.8f, 157.05f)),
        new("rivervale", "ROGUE", new("Lendel Deeppockets", "hom", -188f, -50f, 40.1f, 93.82f), new("Gaffin Deeppockets", "hom", -177f, -52f, 40.1f, 156.03f)),
        new("neriakb", "WARRIOR", new("Seloxia Punox", "daf", -1126f, 24f, -48.8f, 138.7f), new("Issva H'Rugla", "daf", -1122f, -73f, -52.8f, 4.08f)),
        new("neriakb", "WIZARD", new("Asyln C'Luzz", "daf", -899f, 132f, 17.13f, 32.63f), new("Syrn L'Crit", "daf", -899f, 139f, 17.13f, 96.88f)),
        new("neriakb", "MAGICIAN", new("Jayna D'Bious", "daf", -968f, 149f, -38.8f, 67.31f), new("Tal G'Noir", "dam", -975f, 156f, -38.8f, 75.47f)),
        new("neriakb", "ENCHANTER", new("Camia V'Retta", "daf", -962f, 156f, -38.8f, 129.52f), new("Mignar Mi'Draskch", "dam", -951f, 148f, -38.8f, 193.77f)),
        new("neriakc", "CLERIC", new("Perrir Zexus", "dam", -788f, 408f, -52.8f, 73.43f), new("Friz Punox", "dam", -790f, 412f, -52.8f, 75.47f)),
        new("neriakc", "SHADOWKNIGHT", new("Nezzka Tolax", "dam", -1234f, 1276f, -80.8f, 134.62f), new("Vissa D'Dbth", "daf", -1239f, 1320f, -80.8f, 60.17f)),
        new("neriakc", "ROGUE", new("Hekzin G'Zule", "dam", -1360f, 654f, -108.8f, 3.06f), new("Kanthu M'Rekkor", "dam", -1350f, 621f, -94.8f, 203.97f)),
        new("neriakc", "NECROMANCER", new("Xon Quexill", "dam", -1252f, 1282f, -78.8f, 127.48f), new("Jys D'Bious", "daf", -1263f, 1320f, -80.8f, 198.87f)),
        new("grobb", "WARRIOR", new("Ranjor", "trm", -168f, 305f, 26.69f, 127.48f), new("Bukton", "trm", -196f, 369f, -4.9f, 238.64f)),
        new("grobb", "SHADOWKNIGHT", new("Hukulk", "trm", -959f, 511f, 15f, 60.17f), new("Gluku", "trf", -1007f, 443f, 15f, 207.03f)),
        new("grobb", "SHAMAN", new("Kaglari", "trf", -488f, 16f, 54.9f, 3.06f), new("Chamt", "trm", -429f, 16f, 54.9f, 238.64f)),
        new("oggok", "WARRIOR", new("Guntrik", "ogm", 74f, 26f, -25.3f, 176.43f), new("Snarg Bonesmacker", "ogm", 1f, 83f, -25.3f, 128.5f)),
        new("oggok", "SHADOWKNIGHT", new("Soonog", "ogm", -41f, 335f, 17.6f, 66.29f), new("Crilt", "ogm", -5f, 272f, 5.6f, 9.18f)),
        new("oggok", "SHAMAN", new("Zulort", "ogm", 983f, 630f, 81.47f, 18.36f), new("Squeea", "ogf", 977f, 647f, 81.59f, 55.07f)),
        new("felwithea", "CLERIC", new("Yeolarn Bronzeleaf", "him", -434f, 13f, -0.25f, 189.69f), new("Terren Starwatcher", "him", -426f, 15f, -0.2f, 193.77f)),
        new("felwithea", "PALADIN", new("General Jyleel", "him", -197f, 17f, -18.2f, 136.66f), new("Seria Woodwind", "hif", -196f, -14f, -18.2f, 217.22f)),
        new("felwitheb", "WIZARD", new("Tarker Blazetoss", "him", -408f, 507f, -0.2f, 194.79f), new("Quiss Stormseeker", "him", -438f, 465f, 3.7f, 167.25f)),
        new("felwitheb", "MAGICIAN", new("Niola Impholder", "hif", -598f, 795f, 3.7f, 146.86f), new("Vellera Wintergreen", "hif", -527f, 719f, -8.2f, 130.54f)),
        new("felwitheb", "ENCHANTER", new("Kinool Goldsinger", "him", -838f, 556f, 3.7f, 166.23f), new("Berill Gladeleaper", "him", -868f, 531f, 3.7f, 38.75f)),
        new("kaladima", "WARRIOR", new("Furtog Ogrebane", "dwm", 300f, 73f, 14.5f, 7.14f), new("Dura Darkfoam", "dwf", 236f, 99f, 2.5f, 66.29f)),
        new("kaladimb", "CLERIC", new("Priestess Ghalea", "dwf", 134f, 787f, 2.5f, 132.58f), new("Krako Stonesplitter", "dwm", 153f, 788f, 2.5f, 178.47f)),
        new("kaladimb", "PALADIN", new("Datur Nightseer", "dwm", 132f, 1337f, 46.47f, 129.52f), new("Tempia Lauley", "dwf", 107f, 1314f, 38.5f, 68.33f)),
        new("kaladimb", "ROGUE", new("Mater", "dwm", 203f, 564f, -33.4f, 61.19f), new("Myre", "dwf", 224f, 570f, -33.4f, 171.33f)),
        new("akanon", "WARRIOR", new("Baxok Curhunter", "gnm", -430f, 848f, -30.1f, 219.26f), new("Drekon Vebnebber", "gnm", -474f, 866f, -30.1f, 63.23f)),
        new("akanon", "CLERIC", new("Iony Gredlong", "gnf", -576f, 1191f, -33.1f, 65.27f), new("Clockwork Merchant", "clf", -560f, 1199f, -40f, 130.54f)),
        new("akanon", "ROGUE", new("Welno Tanboots", "gnm", -580f, 1235f, -40.7f, 62.21f), new("Clockwork Merchant", "clf", -547f, 1240f, -40f, 129.52f)),
        new("akanon", "NECROMANCER", new("Eonis Mournunder", "gnm", -406f, 2101f, -182f, 127.48f), new("Clockwork Merchant", "clm", -410f, 2098f, -182f, 89.75f)),
        new("akanon", "WIZARD", new("Tobon Starpyre", "gnm", -989f, 1049f, 29.88f, 254.96f), new("Clockwork Merchant", "clm", -983f, 1050f, 29.88f, 227.42f)),
        new("akanon", "MAGICIAN", new("Wuggan Azusphere", "gnm", -1025f, 1108f, 29.88f, 120.34f), new("Clockwork Merchant", "clf", -1022f, 1107f, 29.88f, 124.42f)),
        new("akanon", "ENCHANTER", new("Juline Urncaller", "gnf", -978f, 1096f, 29.8f, 96.88f), new("Clockwork Merchant", "clf", -975f, 1093f, 29.8f, 201.93f)),
        new("freportw", "WARRIOR", new("Cain Darkmoore", "hum", -41f, -321f, -8.2f, 260.06f), new("Tyeg Envil", "hum", -40f, -245f, -24.2f, 103f)),
        new("freportw", "MONK", new("Puab Closk", "hum", -793f, -240f, -10.2f, 206.01f), new("Fania Esruc", "huf", -819f, -250f, -24.2f, 49.97f)),
        new("freportw", "WIZARD", new("Hemia Skemner", "huf", -753f, 133f, 31.7f, 50.99f), new("Charia Betou", "huf", -742f, 132f, 31.7f, 0f)),
        new("freportw", "MAGICIAN", new("Lorme Tredore", "hum", -758f, 151f, 31.7f, 101.98f), new("Mirpa Arana", "huf", -759f, 142f, 31.7f, 66.29f)),
        new("freportw", "ENCHANTER", new("Romiak Jusathorn", "hum", -791f, 75f, -53.1f, 146.86f), new("Dulia Jestes", "huf", -816f, 19f, -52.2f, 49.97f)),
        new("freportn", "CLERIC", new("Eestyana Naestra", "huf", -125f, 186f, 17.7f, 1.02f), new("Donala Baris", "huf", -130f, 212f, 17.7f, 101.98f)),
        new("freportn", "PALADIN", new("Valeron Dushire", "hum", -182f, 229f, 3.7f, 128.5f), new("Jusia Vapious", "huf", -132f, 244f, 3.7f, 79.55f)),
        new("freportn", "BARD", new("Nashia Lanseb", "elf", 584f, -90f, 5.1f, 196.83f), new("Inisis Trimpet", "huf", 579f, -118f, 17.7f, 177.45f)),
        new("freporte", "ROGUE", new("Elisi Nasin", "huf", -860f, -328f, -108.2f, 254.96f), null),
        new("freporte", "NECROMANCER", new("Opal Darkbriar", "daf", -184f, -59f, -94.8f, 135.64f), new("Sermio Capret", "hum", -257f, -67f, -94.2f, 167.25f)),
        new("freporte", "SHADOWKNIGHT", new("Pietro Zarn", "hum", -302f, -206f, -108.2f, 132.58f), new("Celanie Xtoria", "hum", -311f, -204f, -108.2f, 112.18f)),
        new("erudnext", "CLERIC", new("Leraena Shelyrak", "erf", -90f, -648f, 67.72f, 15.3f), new("Ayth Niphiria", "erf", -82f, -621f, 67.7f, 64.25f)),
        new("erudnext", "PALADIN", new("Depnar Bulrious", "erm", -41f, -649f, 67.72f, 173.37f), new("Lissa Respelti", "erf", -43f, -650f, 67.72f, 193.77f)),
        new("erudnint", "WIZARD", new("Ghanlin Skyphire", "erm", 712f, 887f, 84.7f, 74.45f), new("Tika Shockstep", "erf", 721f, 917f, 83.7f, 108.1f)),
        new("erudnint", "MAGICIAN", new("Markus Jaevins", "erm", 919f, 744f, 84.7f, 129.52f), new("Frena Runeflash", "erf", 953f, 732f, 83.7f, 181.53f)),
        new("erudnint", "ENCHANTER", new("Lanken Rjarn", "erm", 776f, 537f, 84.7f, 193.77f), new("Jeliala Glimmercharm", "erf", 765f, 507f, 83.7f, 245.78f)),
        new("paineel", "NECROMANCER", new("Coriante Verisue", "erf", 839f, 797f, -23.2f, 130.54f), new("Linnleu Brackmar", "erm", 820f, 734f, -22.2f, 63.23f)),
        new("paineel", "SHADOWKNIGHT", new("Mandaril Dark Knife", "erm", 456f, 849f, -117.1f, 0f), new("Brettas Norval", "erm", 470f, 889f, -120.1f, 190.71f)),
        new("paineel", "CLERIC", new("Sern Adolia", "erm", 522f, 1130f, -35.2f, 232.52f), new("Ishen Lelelan", "erf", 523f, 1212f, -38.2f, 65.27f)),
    };

    /// <summary>
    /// Puts guild masters and scroll sellers outside Greater Faydark on their researched spots. City shops
    /// without one keep no coordinates, and <see cref="ContentRuntime"/> leaves them out of the world.
    /// </summary>
    private static void PlaceGuildServices()
    {
        foreach (var spot in GuildSpots)
        {
            var zone = GetZone(spot.Zone) ?? throw new InvalidOperationException(spot.Zone);
            string id = $"npc_{spot.Zone}_{spot.Class.ToLowerInvariant()}";
            var master = zone.FindNpc(id + "_gm") ?? throw new InvalidOperationException(id);
            Stand(master, spot.Master);
            master.Name = spot.Master.Name;
            if (spot.Seller != null)
            {
                var seller = zone.FindNpc(id + "_scrolls") ?? throw new InvalidOperationException(id);
                Stand(seller, spot.Seller);
                seller.Name = spot.Seller.Name;
            }
            foreach (var hall in zone.GuildHalls)
            {
                if (hall.ClassName != spot.Class) continue;
                // New characters start on the classic start point, or beside a guild master who has none.
                StartLocationDef? start = null;
                foreach (var s in StartLocationResolver.All.Values)
                    if (s.ZoneCode == spot.Zone && NormalizeClass(s.Class.ToString()) == spot.Class) { start = s; break; }
                hall.HasEqCoords = true;
                hall.EqX = start?.EqX ?? spot.Master.X;
                hall.EqY = start?.EqY ?? spot.Master.Y;
                hall.EqZ = start?.EqZ ?? spot.Master.Z;
            }
        }
    }

    private static void Stand(NpcDef npc, Spot spot)
    {
        npc.ModelCode = spot.Model;
        npc.HasEqCoords = true;
        npc.EqX = spot.X;
        npc.EqY = spot.Y;
        npc.EqZ = spot.Z;
        npc.SpawnYaw = spot.Heading * MathF.Tau / 256 - MathF.PI / 2;
    }
}

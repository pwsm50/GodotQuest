using System;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    // Greater Faydark / Kelethin. Sources: Project 1999 Wiki (Greater Faydark, Kelethin, Kelethin Starting
    // Guide, Orc Hatchets, Orc Runner, Pixie Dust, Spiderling Silks), Firionia Vie Project guild list,
    // EQ Atlas (GFay), and docs/reference/zone-population-research.md (PEQ spawn/grid rules).
    private static void BuildGfaydark()
    {
        var b = new ZoneBuilder("gfaydark", "Greater Faydark", "1-12 (Crushbone 5-20)",
            "Classic-era reconstruction from the local ProjectEQ export, P99 and EQ Atlas. See docs/reference/gfaydark-population.md.");

        // ----- Kelethin guild halls (5 Wood Elf classes) with researched guildmasters and newbie quests. -----
        b.AddGuildMaster("WARRIOR", "The Emerald Warriors", "Regren Steelforger", "Wood Elf", "elf", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Wasp Drones of the Faydark", Summary = "Regren asks new warriors to thin the giant wasp drones near Kelethin.", KillMobId = "mob_gfay_wasp_drone", KillCount = 5, XpReward = 400, CoinCopper = 80 },
            KillQuest("quest_gfay_wasp_drones", "Wasp Drones of the Faydark", "Regren asks new warriors to thin the giant wasp drones near Kelethin.", "mob_gfay_wasp_drone", 5, 400, 80));
        b.AddGuildMaster("RANGER", "Faydark's Champions", "Maesyn Trueshot", "Wood Elf", "elf", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Orc Pawn Patrol", Summary = "Thin the orc pawn scouts that probe the forest roads.", KillMobId = "mob_gfay_orc_pawn", KillCount = 5, XpReward = 450, CoinCopper = 60 },
            KillQuest("quest_gfay_scout_patrol", "Orc Pawn Patrol", "Thin the orc pawn scouts that probe the forest roads.", "mob_gfay_orc_pawn", 5, 450, 60));
        b.AddGuildMaster("DRUID", "Soldiers of Tunare", "Heartwood Master", "Wood Elf", "elf", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Wolves at the Roots", Summary = "Cull the black wolves that stalk the forest floor beneath Kelethin.", KillMobId = "mob_gfay_black_wolf", KillCount = 4, XpReward = 450, CoinCopper = 60 },
            KillQuest("quest_gfay_wolf_cull", "Wolves at the Roots", "Cull the black wolves that stalk the forest floor beneath Kelethin.", "mob_gfay_black_wolf", 4, 450, 60));
        b.AddGuildMaster("BARD", "Songweavers", "Sylia Windlehands", "Wood Elf", "elf", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Spiderling Silks", Summary = "Gather spiderling silk from widow hatchlings to replace worn lute strings.", KillMobId = "mob_gfay_widow_hatchling", KillCount = 4, XpReward = 500, CoinCopper = 100 },
            KillQuest("quest_gfay_spiderling_silks", "Spiderling Silks", "Gather spiderling silk from widow hatchlings to replace worn lute strings.", "mob_gfay_widow_hatchling", 4, 500, 100));
        b.AddGuildMaster("ROGUE", "Scouts of Tunare", "Tylfon", "Wood Elf", "elf", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Restless Bones", Summary = "Clear the decaying skeletons that rise near the old forest ruins.", KillMobId = "mob_gfay_decaying_skeleton", KillCount = 5, XpReward = 400, CoinCopper = 70 },
            KillQuest("quest_gfay_skeleton_cleanup", "Restless Bones", "Clear the decaying skeletons that rise near the old forest ruins.", "mob_gfay_decaying_skeleton", 5, 400, 70));

        // Quest NPCs from the classic Kelethin newbie quests.
        b.AddQuestGiver("dill_fireshine", "Dill Fireshine", "Wood Elf", "elf", 5.0f, 8f, 22f,
            new ZoneBuilder.QuestSpec { Id = "quest_gfay_orc_hatchets", Title = "Orc Hatchets", Summary = "Dill Fireshine rewards every two orc hatchets taken from orc pawns and orc hatchetmen.", KillMobId = "mob_gfay_orc_hatchetman", KillCount = 2, XpReward = 500, CoinCopper = 100, ItemRewards = new[] { "rusty_short_sword" } },
            new ZoneBuilder.QuestSpec { Id = "quest_gfay_orc_runner", Title = "Orc Runner", Summary = "Slay the orc runner that carries dispatches near the road to Butcherblock.", KillMobId = "mob_gfay_orc_runner", KillCount = 1, XpReward = 1200, CoinCopper = 300 });
        b.AddQuestGiver("expin", "Expin", "Wood Elf", "elf", 5.0f, -22f, -11f,
            new ZoneBuilder.QuestSpec { Id = "quest_gfay_pixie_dust_rogue", Title = "Pixie Dust (Scouts of Tunare)", Summary = "Expin asks young rogues to collect pixie dust from pixie tricksters.", KillMobId = "mob_gfay_pixie_trickster", KillCount = 6, XpReward = 800, CoinCopper = 63 });

        // Guards, merchants, and city NPCs.
        b.AddGuard("guard_brookrock", "Guard Brookrock", "gfm", 5.0f, 12f, 8f,
            "The Newbie Lift is just behind me. The road east leads to Northern Felwithe and Southern Felwithe. The road west and north leads to Butcherblock Mountains. The path south-east leads to Lesser Faydark, and Crushbone lies to the north.");
        b.AddGuard("guard_orcflayer", "Guard Orcflayer", "gfm", 5.0f, 62f, -56f,
            "The Orc Lift is behind me. Follow the road north to Crushbone, east to Felwithe, west to Butcherblock Mountains, or south to Lesser Faydark.");
        b.AddGuard("guard_highmoon", "Guard Highmoon", "hie", 6.0f, 128f, 48f,
            "The gates of Felwithe are just east of here. Kelethin is west, Crushbone north, and Butcherblock and Lesser Faydark lie along the outer roads.");
        b.AddCityMerchant("merchant_kelethin_arms", "Kelethin Weaponsmith", "elf", 5.0f, -4f, 4f,
            "Fine wood and steel from Kelethin. Bows, blades, and staves for the Fier'Dal.",
            "rusty_short_sword", "rusty_long_sword", "rusty_dagger", "rusty_mace", "rusty_quarterstaff", "fine_steel_long_sword", "fine_steel_dagger");
        b.AddCityMerchant("merchant_kelethin_provisions", "Kelethin Provisioner", "elf", 5.0f, 14f, -6f,
            "Food, water, and trail supplies for the forest. Safe travels beneath the leaves.",
            // No source knows the merchant who stands here, so this is the general stock of the neighbors.
            "torch", "small_lantern", "large_lantern", "iron_ration", "ration", "water_flask", "mead", "bandages");

        // ----- Zone lines. Offsets come from the P99/Atlas map directions and are approximate relative to the focus. -----
        b.AddZoneLine("crushbone", 0f, -170f, 6f, 0f, 140f, 0f, "Crushbone lies to the north of Greater Faydark; static orc camps ring the tunnel (P99/PEQ).");
        b.AddZoneLine("felwithea", 155f, 45f, 4f, -150f, -25f, MathF.PI, "Road east from Kelethin leads to Northern Felwithe (P99: Felwithe is in the south-east of GFay).");
        b.AddZoneLine("felwitheb", 155f, 90f, 4f, -150f, -25f, MathF.PI, "Road east leads to Southern Felwithe.");
        b.AddZoneLine("butcher", -155f, 150f, 6f, 150f, -140f, 0f, "P99 map lists Butcherblock Mountains zone point at (-1564, 2609) in GFay.");
        b.AddZoneLine("lfaydark", 120f, 165f, 6f, -100f, -150f, 0f, "Lesser Faydark lies along the southern edge of Greater Faydark (P99/EQ Atlas).");

        // ----- EQ coordinates (x, y, z in EQ order) from docs/reference/start_zones.json and PEQ research
        // (docs/reference/zone-population-research.md). They are converted with the zone regions file's
        // toScene matrix at load; without that file the offsets above stay as fallback. -----
        // Kelethin class guild halls = the classic start_zones entries; the GM stands inside the hall and
        // the scroll merchant stands next to the GM on the same platform.
        b.SetGuildHallEq("WARRIOR", 283f, 340f, 77.09f);
        b.SetGuildHallEq("RANGER", 523f, -447f, 117.53f);
        b.SetGuildHallEq("DRUID", 226f, -629f, 77.06f);
        b.SetGuildHallEq("BARD", 252f, -234f, 77.09f);
        b.SetGuildHallEq("ROGUE", -216f, -504f, 161.09f);

        PopulateFaydark(b.Zone);
        b.SetZoneLineEq("crushbone", -55f, 2600f, 19f);
        b.SetZoneLineEq("butcher", 2609f, -1564f, 19f);
        Register(b.Zone);
    }
}

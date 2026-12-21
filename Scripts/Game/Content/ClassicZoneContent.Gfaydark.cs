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
            "Kelethin guild halls, Wood Elf class quests, newbie mobs, static Crushbone-entrance orc camps and roaming patrols are researched. Guild halls, guildmasters, scroll merchants, Crushbone-entrance orc camps, the arsonist, the bandit camp, Crushbone and Butcherblock zone lines use EQ coordinates mapped through the zone regions file; guards and city NPCs are anchored to the nearest researched Kelethin platform when exact spawn coordinates are not in the repo. Entries without EQ coordinates keep focus-relative fallback offsets.");

        // ----- Roaming paths (researched behavior: orc patrols, wildlife; camp orcs near Crushbone are static). -----
        b.AddRoam("roam_gfay_orc_patrol", 1.7f, RoamLoopMode.Loop,
            (55f, -95f, 2f), (85f, -112f, 1f), (104f, -88f, 2f), (78f, -68f, 1f));
        b.AddRoam("roam_gfay_wasps", 1.4f, RoamLoopMode.Loop,
            (34f, 26f, 2f), (58f, 38f, 1f), (68f, 16f, 2f), (46f, 4f, 1f));
        b.AddRoam("roam_gfay_wolves", 2.0f, RoamLoopMode.Loop,
            (-42f, 42f, 1f), (-68f, 22f, 2f), (-72f, -10f, 1f), (-36f, -6f, 2f));
        b.AddRoam("roam_gfay_pixies", 1.5f, RoamLoopMode.Loop,
            (94f, 56f, 2f), (116f, 72f, 1f), (132f, 50f, 2f), (106f, 34f, 1f));
        b.AddRoam("roam_gfay_brownies", 1.6f, RoamLoopMode.Loop,
            (-95f, 70f, 2f), (-120f, 85f, 1f), (-132f, 60f, 2f), (-108f, 48f, 1f));
        b.AddRoam("roam_gfay_drakes", 1.8f, RoamLoopMode.PingPong,
            (120f, -40f, 2f), (140f, -62f, 2f), (118f, -82f, 2f));
        b.AddRoam("roam_gfay_wisps", 1.9f, RoamLoopMode.Loop,
            (-60f, -110f, 2f), (-92f, -128f, 1f), (-106f, -98f, 2f), (-74f, -80f, 1f));
        b.AddRoam("roam_gfay_bandits", 2.1f, RoamLoopMode.Loop,
            (-128f, -106f, 3f), (-154f, -124f, 2f), (-140f, -150f, 3f), (-114f, -132f, 2f));

        // ----- Mobs. -----
        b.Mob("mob_gfay_orc_pawn", "an orc pawn", 1, 18, 1, 3, "orc", 4.5f, 55f, -90f, 10, 2, true, 10f, "roam_gfay_orc_patrol",
            "Lowest orc rank; roams GFay in classic EQ. Drops Orc Hatchet (quest item).");
        b.Mob("mob_gfay_orc_hatchetman", "an orc hatchetman", 2, 30, 2, 4, "orc", 4.5f, 84f, -108f, 16, 3, true, 10f, "roam_gfay_orc_patrol",
            "Carries Orc Hatchets for Dill Fireshine's quest.");
        b.Mob("mob_gfay_orc_centurion", "an orc centurion", 6, 80, 4, 9, "orc", 5f, 42f, -82f, 60, 8, true, 12f, null,
            "Static camp guard outside the Crushbone tunnel (PEQ: orcs near Crushbone are pathgrid 0).");
        b.Mob("mob_gfay_orc_shaman", "an orc shaman", 5, 65, 3, 7, "orc", 5f, 48f, -86f, 45, 6, true, 12f, null, "Static Crushbone-entrance camp.");
        b.Mob("mob_gfay_orc_oracle", "an orc oracle", 9, 130, 6, 12, "orc", 5f, 38f, -78f, 110, 12, true, 12f, null, "Casts blind and heals; static camp.");
        b.Mob("mob_gfay_orc_arsonist", "an orc arsonist", 12, 220, 9, 18, "orc", 5.5f, 138f, -152f, 180, 20, true, 12f, null,
            "Named orc near the far north-east of GFay (P99: 100% at 1958, 2271); drops Orcish Arson's Torch.");
        b.Mob("mob_gfay_orc_runner", "an orc runner", 8, 120, 6, 11, "orc", 5f, -140f, 132f, 100, 15, true, 10f, null,
            "Quest target for Dill Fireshine's Orc Runner quest (classic runner roams near the Butcherblock road).");
        b.Mob("mob_gfay_wasp_drone", "a giant wasp drone", 1, 16, 1, 3, "wasp", 2.5f, 34f, 26f, 8, 1, true, 8f, "roam_gfay_wasps",
            "Common newbie mob; venom sac sells for coin.");
        b.Mob("mob_gfay_black_wolf", "a black wolf", 2, 28, 2, 4, "wolf", 3.5f, -42f, 42f, 14, 0, true, 10f, "roam_gfay_wolves", "Roaming forest wolf.");
        b.Mob("mob_gfay_widow_hatchling", "a widow hatchling", 2, 26, 2, 4, "spider", 2f, 22f, 18f, 14, 0, true, 8f, null, "Drops Spiderling Silk for Sylia Windlehands.");
        b.Mob("mob_gfay_pixie_trickster", "a pixie trickster", 2, 30, 2, 5, "fairy", 3f, 94f, 56f, 16, 2, true, 8f, "roam_gfay_pixies", "Drops Pixie Dust.");
        b.Mob("mob_gfay_pixie_prankster", "a pixie prankster", 4, 45, 3, 6, "fairy", 3f, 116f, 72f, 28, 3, true, 8f, "roam_gfay_pixies", "Social with pixies.");
        b.Mob("mob_gfay_brownie_scout", "a brownie scout", 5, 55, 3, 7, "brownie", 3.2f, -95f, 70f, 35, 4, true, 9f, "roam_gfay_brownies", "Roams the western forest.");
        b.Mob("mob_gfay_decaying_skeleton", "a decaying skeleton", 1, 20, 1, 4, "skeleton", 5.5f, -30f, -35f, 10, 1, true, 8f, null, "Newbie undead near the old ruins.");
        b.Mob("mob_gfay_fae_drake_hatchling", "a fae drake hatchling", 6, 90, 5, 10, "drake", 4f, 120f, -40f, 70, 5, true, 12f, "roam_gfay_drakes", "Roams east of Kelethin.");
        b.Mob("mob_gfay_will_o_wisp", "a will-o'-wisp", 8, 110, 6, 11, "wisp", 3f, -60f, -110f, 95, 0, true, 12f, "roam_gfay_wisps", "Glows in the dark; roams southwest.");
        b.Mob("mob_gfay_bandit", "a bandit", 8, 120, 6, 12, "hum", 6f, -128f, -106f, 100, 25, true, 12f, "roam_gfay_bandits",
            "Bandit camp is at P99 (-1260, -706); represented here as a roaming camp patrol.");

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
            "Food, water, and trail supplies for the forest. Safe travels beneath the leaves.");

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
        b.SetNpcEq("npc_gfaydark_warrior_gm", 283f, 340f, 77.09f);
        b.SetNpcEq("npc_gfaydark_warrior_scrolls", 291f, 344f, 77.09f);
        b.SetNpcEq("npc_gfaydark_ranger_gm", 523f, -447f, 117.53f);
        b.SetNpcEq("npc_gfaydark_ranger_scrolls", 531f, -443f, 117.53f);
        b.SetNpcEq("npc_gfaydark_druid_gm", 226f, -629f, 77.06f);
        b.SetNpcEq("npc_gfaydark_druid_scrolls", 234f, -625f, 77.06f);
        b.SetNpcEq("npc_gfaydark_bard_gm", 252f, -234f, 77.09f);
        b.SetNpcEq("npc_gfaydark_bard_scrolls", 260f, -230f, 77.09f);
        b.SetNpcEq("npc_gfaydark_rogue_gm", -216f, -504f, 161.09f);
        b.SetNpcEq("npc_gfaydark_rogue_scrolls", -208f, -500f, 161.09f);

        // Static orcs outside the Crushbone tunnel (PEQ pathgrid 0 camps near the tunnel at -55, 2600).
        b.SetNpcEq("mob_gfay_orc_centurion", 60f, 2390f, 19f);
        b.SetNpcEq("mob_gfay_orc_shaman", -40f, 2380f, 19f);
        b.SetNpcEq("mob_gfay_orc_oracle", 110f, 2395f, 19f);
        b.SetRoamAnchorEq("roam_gfay_orc_patrol", 428f, 1889f, 19f);
        b.SetNpcEq("mob_gfay_orc_arsonist", 1958f, 2271f, 19f); // P99: 100% at 1958, 2271
        b.SetRoamAnchorEq("roam_gfay_bandits", -1260f, -706f, 19f); // P99 bandit camp -1260, -706

        // Guards, quest givers and city merchants: exact PEQ spawn coordinates are not in the repo, so they
        // are anchored to the nearest researched Kelethin start-zone platform instead of the zone focus.
        b.SetNpcEq("npc_gfaydark_guard_brookrock", 303f, 350f, 77.09f);
        b.SetNpcEq("npc_gfaydark_guard_orcflayer", 267f, -244f, 77.09f);
        b.SetNpcEq("npc_gfaydark_guard_highmoon", 538f, -440f, 117.53f);
        b.SetNpcEq("npc_gfaydark_dill_fireshine", 268f, 355f, 77.09f);
        b.SetNpcEq("npc_gfaydark_expin", -206f, -496f, 161.09f);
        b.SetNpcEq("npc_gfaydark_merchant_kelethin_arms", 295f, 326f, 77.09f);
        b.SetNpcEq("npc_gfaydark_merchant_kelethin_provisions", 238f, -222f, 77.09f);

        // Zone lines: Crushbone tunnel and the Butcherblock road (PEQ/P99 research).
        b.SetZoneLineEq("crushbone", -55f, 2600f, 19f);
        b.SetZoneLineEq("butcher", -1564f, 2609f, 19f);

        Register(b.Zone);
    }
}

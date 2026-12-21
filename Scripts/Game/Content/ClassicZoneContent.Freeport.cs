using System;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private static void BuildFreeportWest()
    {
        var b = new ZoneBuilder("freportw", "West Freeport", "City (1-10 streets)",
            "Freeport guildmasters follow the official Freeport town guide and P99 class lists. Human and Half Elf Warrior, Wizard, Magician and Enchanter starts use this zone.");
        b.AddRoam("roam_freportw_vermin", 1.5f, RoamLoopMode.Loop, (-22f, 18f, 1f), (-8f, 30f, 2f), (6f, 16f, 1f), (-10f, 4f, 2f));
        b.AddRoam("roam_freportw_patrol", 1.7f, RoamLoopMode.Loop, (72f, -62f, 2f), (108f, -82f, 1f), (130f, -42f, 2f), (92f, -22f, 1f));
        b.Mob("mob_freportw_rat", "a rat", 1, 14, 1, 2, "rat", 1.2f, -22f, 18f, 5, 1, true, 6f, "roam_freportw_vermin");
        b.Mob("mob_freportw_fire_beetle", "a fire beetle", 2, 24, 2, 4, "beetle", 1.8f, -8f, 30f, 12, 2, true, 6f, "roam_freportw_vermin");
        b.Mob("mob_freportw_decaying_skeleton", "a decaying skeleton", 2, 26, 2, 4, "skeleton", 5.5f, 36f, 24f, 14, 1, true, 8f, null);
        b.Mob("mob_freportw_deathfist_pawn", "a Deathfist pawn", 3, 38, 2, 6, "orc", 4.5f, 72f, -62f, 22, 4, true, 10f, "roam_freportw_patrol",
            "PEQ West Freeport has roaming low-level street mobs including deathfist pawns.");

        b.AddGuildMaster("WARRIOR", "Freeport Militia", "Cain Darkmoore", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Street Patrol", Summary = "Cain asks new Militia recruits to clear the Deathfist pawns from the streets.", KillMobId = "mob_freportw_deathfist_pawn", KillCount = 3, XpReward = 300, CoinCopper = 60 });
        b.AddGuildMaster("MONK", "Ashen Order", "Master Closk", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Breath and Stone", Summary = "Master Closk asks students to test themselves against the street vermin.", KillMobId = "mob_freportw_rat", KillCount = 5, XpReward = 250, CoinCopper = 40 });
        b.AddGuildMaster("WIZARD", "Academy of Arcane Science", "Nexvok Thirod", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Sparks in the Streets", Summary = "Thin the fire beetles whose glands are useful to the academy.", KillMobId = "mob_freportw_fire_beetle", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("MAGICIAN", "Academy of Arcane Science", "Lorme Tredore", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Beetle Glands", Summary = "Gather fire beetle reagents for the summoners' experiments.", KillMobId = "mob_freportw_fire_beetle", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("ENCHANTER", "Academy of Arcane Science", "Romiak Jusathorn", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "A Calm Street", Summary = "Remove the rats and beetles disturbing the academy's evening lessons.", KillMobId = "mob_freportw_rat", KillCount = 5, XpReward = 250, CoinCopper = 40 });

        b.AddGuard("guard_drazden", "Guard Drazden", "hum", 6.0f, -38f, 8f,
            "West Freeport: the east gate leads to East Freeport, the north gate to North Freeport, and the west gate to East Commonlands. The taverns and Academy of Arcane Science are nearby.");
        b.AddCityMerchant("merchant_armory", "Freeport Armory", "hum", 6.0f, 12f, 12f,
            "Militia steel, blades, and shields for the streets of Freeport.",
            "rusty_short_sword", "rusty_long_sword", "rusty_dagger", "rusty_mace", "fine_steel_long_sword");

        b.AddZoneLine("freportn", 0f, -150f, 5f, 0f, 130f, 0f, "North gate of West Freeport leads to North Freeport.");
        b.AddZoneLine("freporte", 150f, 0f, 5f, -130f, 0f, MathF.PI * 0.5f, "East gate of West Freeport leads to East Freeport.");
        b.AddZoneLine("ecommons", -155f, 0f, 6f, 150f, 0f, MathF.PI * 0.5f, "West gate of West Freeport leads to East Commonlands.");
        Register(b.Zone);
    }

    private static void BuildFreeportNorth()
    {
        var b = new ZoneBuilder("freportn", "North Freeport", "City (1-8 streets)",
            "Hall of Truth paladin and cleric guilds and the bard guild use researched Freeport names (P99, zone-population-research.md).");
        b.AddRoam("roam_freportn_courtyard", 1.3f, RoamLoopMode.Loop, (-20f, 14f, 2f), (-4f, 28f, 1f), (12f, 14f, 2f), (-4f, 0f, 1f));
        b.Mob("mob_freportn_rat", "a rat", 1, 14, 1, 2, "rat", 1.2f, -20f, 14f, 5, 1, true, 6f, "roam_freportn_courtyard");
        b.Mob("mob_freportn_decaying_skeleton", "a decaying skeleton", 2, 26, 2, 4, "skeleton", 5.5f, 40f, 30f, 14, 1, true, 8f, null);

        b.AddGuildMaster("CLERIC", "Hall of Truth", "Eestyana Naestra", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Mercy for the Fallen", Summary = "Put the restless skeletons near the Hall of Truth to rest.", KillMobId = "mob_freportn_decaying_skeleton", KillCount = 3, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("PALADIN", "Hall of Truth", "Valeron Dushire", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "The Hall's Charge", Summary = "Valeron asks squires to clear the courtyard rats and prove their diligence.", KillMobId = "mob_freportn_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("BARD", "Bards of Freeport", "Nashia Lanseb", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "A Song for the Streets", Summary = "Thin the rats that spoil the bard guild's evening performances.", KillMobId = "mob_freportn_rat", KillCount = 5, XpReward = 260, CoinCopper = 40 });

        b.AddGuard("guard_warren", "Sentry Warren", "hum", 6.0f, 30f, -24f,
            "North Freeport: the west gate leads to West Freeport and the east gate to East Freeport. The Hall of Truth stands in the centre of the district.");
        b.AddCityMerchant("merchant_market", "North Freeport Market", "hum", 6.0f, 14f, 16f,
            "Bread, torches, and simple arms for travellers.",
            "rusty_short_sword", "rusty_dagger", "rusty_mace");

        b.AddZoneLine("freportw", -150f, 0f, 5f, 130f, 0f, MathF.PI * 0.5f, "West gate of North Freeport leads to West Freeport.");
        b.AddZoneLine("freporte", 150f, 0f, 5f, -130f, 0f, MathF.PI * 0.5f, "East gate of North Freeport leads to East Freeport.");
        Register(b.Zone);
    }

    private static void BuildFreeportEast()
    {
        var b = new ZoneBuilder("freporte", "East Freeport", "City (1-10 docks)",
            "Rogue, Necromancer and Shadow Knight guildmasters follow the official Freeport town guide and P99 lists. The docks connect to Ocean of Tears boats.");
        b.AddRoam("roam_freporte_docks", 1.6f, RoamLoopMode.Loop, (-28f, 20f, 2f), (-10f, 34f, 1f), (8f, 20f, 2f), (-10f, 6f, 1f));
        b.Mob("mob_freporte_rat", "a rat", 1, 14, 1, 2, "rat", 1.2f, -28f, 20f, 5, 1, true, 6f, "roam_freporte_docks");
        b.Mob("mob_freporte_fire_beetle", "a fire beetle", 2, 24, 2, 4, "beetle", 1.8f, -10f, 34f, 12, 2, true, 6f, "roam_freporte_docks");
        b.Mob("mob_freporte_decaying_skeleton", "a decaying skeleton", 2, 26, 2, 4, "skeleton", 5.5f, 36f, 34f, 14, 1, true, 8f, null);
        b.Mob("mob_freporte_myotis_bat", "a myotis bat", 2, 22, 2, 4, "bat", 1.5f, 62f, -44f, 12, 1, true, 8f, null, "PEQ East Freeport has dockside vermin roambox spawns.");

        b.AddGuildMaster("ROGUE", "Ebon Mask", "Elisi Nasin", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Dockside Shadows", Summary = "Elisi asks new rogues to clear the rats and bats around the docks.", KillMobId = "mob_freporte_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("NECROMANCER", "Dismal Rage", "Opal Darkbriar", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Bones for Study", Summary = "Opal asks for the destruction of decaying skeletons so their bones can be studied.", KillMobId = "mob_freporte_decaying_skeleton", KillCount = 3, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("SHADOWKNIGHT", "Dismal Rage", "Pietro Zarn", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Order from Decay", Summary = "Pietro asks initiates to put down the skeletons prowling the east quarter.", KillMobId = "mob_freporte_decaying_skeleton", KillCount = 3, XpReward = 300, CoinCopper = 50 });

        b.AddGuard("guard_goemin", "Guard Goemin", "hum", 6.0f, 34f, -22f,
            "East Freeport: the west gate leads to West Freeport and the north gate to North Freeport. The docks run boats to Ocean of Tears and Butcherblock.");
        b.AddCityMerchant("merchant_docks", "Seafarers Roost Supplier", "hum", 6.0f, 14f, 18f,
            "Rope, rations, blades, and dock supplies.",
            "rusty_short_sword", "rusty_dagger", "fine_steel_dagger");

        b.AddZoneLine("freportw", -150f, 0f, 5f, 130f, 0f, MathF.PI * 0.5f, "West gate of East Freeport leads to West Freeport.");
        b.AddZoneLine("freportn", 0f, -150f, 5f, 0f, 130f, MathF.PI, "North gate of East Freeport leads to North Freeport.");
        b.AddZoneLine("oot", 140f, 100f, 6f, -100f, -120f, 0f, "Docks of East Freeport: boat route to Ocean of Tears and Butcherblock (classic boat).");
        Register(b.Zone);
    }
}

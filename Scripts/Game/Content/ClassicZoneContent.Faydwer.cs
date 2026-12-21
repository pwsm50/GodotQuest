using System;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private static void BuildFelwithea()
    {
        var b = new ZoneBuilder("felwithea", "Northern Felwithe", "City (1-5 outer)",
            "High Elf Cleric and Paladin guild halls (Cathedral of Fortitude) and city layout follow P99/official Felwithe lore. Spawn offsets are placed near the zone focus.");
        b.AddRoam("roam_felwithea_courtyard", 1.2f, RoamLoopMode.Loop, (-28f, 12f, 2f), (-18f, 24f, 2f), (-34f, 30f, 2f));
        b.Mob("mob_felwithea_rat", "a courtyard rat", 1, 14, 1, 2, "rat", 1.2f, -28f, 12f, 6, 1, true, 6f, "roam_felwithea_courtyard");
        b.Mob("mob_felwithea_sewer_snake", "a sewer snake", 2, 24, 2, 4, "snake", 2.5f, -38f, -22f, 12, 0, true, 6f, null);

        b.AddGuildMaster("CLERIC", "Cathedral of Fortitude", "Yeolarn Bronzeleaf", "High Elf", "hie", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Vermin in the Cathedral", Summary = "Yeolarn asks acolytes to clear the courtyard rats.", KillMobId = "mob_felwithea_rat", KillCount = 4, XpReward = 250, CoinCopper = 40 });
        b.AddGuildMaster("PALADIN", "Cathedral of Fortitude", "General Jyleel", "High Elf", "hie", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Guard the Sacred Halls", Summary = "General Jyleel asks young paladins to keep the cathedral courtyard clear of vermin.", KillMobId = "mob_felwithea_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });

        b.AddGuard("guard_gate", "Felwithe Gate Guard", "hie", 6.0f, -42f, 12f,
            "The road west leads to Greater Faydark and Kelethin. Southern Felwithe lies to the south through the city. Crushbone is far to the north-west.");
        b.AddCityMerchant("merchant_felwithe_armory", "Felwithe Armory", "hie", 6.0f, 12f, 16f,
            "Fine elven arms for the Koada'Dal and their allies.",
            "rusty_short_sword", "rusty_long_sword", "rusty_mace", "fine_steel_long_sword", "fine_steel_warhammer");

        b.AddZoneLine("gfaydark", -150f, 20f, 5f, 150f, -45f, MathF.PI * 0.5f, "Northern Felwithe opens onto Greater Faydark east of Kelethin.");
        b.AddZoneLine("felwitheb", 0f, 150f, 4f, 0f, -140f, 0f, "Northern and Southern Felwithe are joined inside the city.");
        Register(b.Zone);
    }

    private static void BuildFelwitheb()
    {
        var b = new ZoneBuilder("felwitheb", "Southern Felwithe", "City (1-5 outer)",
            "Keepers of the Art magic academy: Wizard, Magician and Enchanter guild masters follow the official Felwithe town guide. Spawn offsets are placed near the zone focus.");
        b.AddRoam("roam_felwitheb_library", 1.2f, RoamLoopMode.Loop, (-22f, -18f, 2f), (-8f, -30f, 2f), (6f, -18f, 2f));
        b.Mob("mob_felwitheb_library_rat", "a library rat", 1, 14, 1, 2, "rat", 1.2f, -22f, -18f, 6, 1, true, 6f, "roam_felwitheb_library");

        b.AddGuildMaster("WIZARD", "Keepers of the Art", "Tarker Blazetoss", "High Elf", "hie", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Reagents for the Academy", Summary = "Clear the library rats that chew spell scrolls.", KillMobId = "mob_felwitheb_library_rat", KillCount = 4, XpReward = 260, CoinCopper = 40 });
        b.AddGuildMaster("MAGICIAN", "Keepers of the Art", "Niola Impholder", "High Elf", "hie", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Pests in the Scriptorium", Summary = "Keep the academy free of rats while the mages study.", KillMobId = "mob_felwitheb_library_rat", KillCount = 4, XpReward = 260, CoinCopper = 40 });
        b.AddGuildMaster("ENCHANTER", "Keepers of the Art", "Kinool Goldsinger", "High Elf", "hie", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "A Quiet Library", Summary = "Remove the rats disturbing the enchanters' studies.", KillMobId = "mob_felwitheb_library_rat", KillCount = 4, XpReward = 260, CoinCopper = 40 });

        b.AddGuard("guard_palace", "Palace Gate Guard", "hie", 6.0f, 22f, -14f,
            "Northern Felwithe is to the north. Greater Faydark and Kelethin lie beyond the city's west gate.");
        b.AddCityMerchant("merchant_felwithe_scrolls", "Felwithe Reagent Seller", "hie", 6.0f, 14f, -30f,
            "Reagents, scroll cases, and spell components for the academy.",
            "rusty_quarterstaff", "fine_steel_dagger");

        b.AddZoneLine("felwithea", 0f, -150f, 4f, 0f, 140f, MathF.PI, "Passage to Northern Felwithe.");
        b.AddZoneLine("gfaydark", -150f, 10f, 5f, 150f, -80f, MathF.PI * 0.5f, "West gate of Southern Felwithe leads to Greater Faydark.");
        Register(b.Zone);
    }

    private static void BuildKaladima()
    {
        var b = new ZoneBuilder("kaladima", "South Kaladim", "City (1-5 outer)",
            "Dwarf Warrior guild (Storm Guard, guildmaster Furtog Ogrebane) follows the official Kaladim town guide. South Kaladim also holds shops and taverns.");
        b.AddRoam("roam_kaladima_mines", 1.3f, RoamLoopMode.Loop, (-30f, -16f, 2f), (-42f, -4f, 1f), (-24f, 8f, 2f), (-12f, -6f, 1f));
        b.Mob("mob_kaladima_cave_rat", "a cave rat", 1, 15, 1, 3, "rat", 1.2f, -30f, -16f, 6, 1, true, 6f, "roam_kaladima_mines");
        b.Mob("mob_kaladima_rock_beetle", "a rock beetle", 2, 26, 2, 4, "beetle", 2f, 34f, -28f, 14, 2, true, 8f, null);

        b.AddGuildMaster("WARRIOR", "Storm Guard", "Furtog Ogrebane", "Dwarf", "dwf", 4.0f,
            new ZoneBuilder.QuestSpec { Title = "Mines of Kaladim", Summary = "Furtog asks young warriors to clear the cave rats from the lower mines.", KillMobId = "mob_kaladima_cave_rat", KillCount = 5, XpReward = 300, CoinCopper = 50 });

        b.AddGuard("guard_storm", "Storm Guard Sentry", "dwf", 4.0f, 30f, 22f,
            "North Kaladim is through the city to the north. The gates to Butcherblock Mountains open to the east and west.");
        b.AddCityMerchant("merchant_kaladim_forge", "Kaladim Forge", "dwf", 4.0f, 8f, 12f,
            "Sturdy dwarven steel, forged under the mountain.",
            "rusty_short_sword", "rusty_mace", "fine_steel_battle_axe", "fine_steel_long_sword");

        b.AddZoneLine("kaladimb", 0f, -150f, 4f, 0f, 140f, MathF.PI, "Passage to North Kaladim.");
        b.AddZoneLine("butcher", 155f, 0f, 6f, -150f, 0f, MathF.PI * 0.5f, "Kaladim's gates open into Butcherblock Mountains.");
        Register(b.Zone);
    }

    private static void BuildKaladimb()
    {
        var b = new ZoneBuilder("kaladimb", "North Kaladim", "City (1-5 outer)",
            "Dwarf Cleric, Paladin and Rogue guilds follow the official Kaladim guildmaster list. Spawn offsets are placed near the zone focus.");
        b.AddRoam("roam_kaladimb_halls", 1.2f, RoamLoopMode.Loop, (12f, -24f, 2f), (28f, -12f, 2f), (18f, 6f, 2f), (4f, -8f, 2f));
        b.Mob("mob_kaladimb_mine_rat", "a mine rat", 1, 15, 1, 3, "rat", 1.2f, 12f, -24f, 6, 1, true, 6f, "roam_kaladimb_halls");

        b.AddGuildMaster("CLERIC", "North Kaladim Cleric Guild", "Priestess Ghalea", "Dwarf", "dwf", 4.0f,
            new ZoneBuilder.QuestSpec { Title = "Rats in the Halls", Summary = "Priestess Ghalea asks initiates to clear rats from the temple stores.", KillMobId = "mob_kaladimb_mine_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("PALADIN", "North Kaladim Paladin Guild", "Datur Nightseer", "Dwarf", "dwf", 4.0f,
            new ZoneBuilder.QuestSpec { Title = "Guard the Deep Halls", Summary = "Datur asks young paladins to keep the temple halls free of vermin.", KillMobId = "mob_kaladimb_mine_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("ROGUE", "North Kaladim Rogue Guild", "Mater", "Dwarf", "dwf", 4.0f,
            new ZoneBuilder.QuestSpec { Title = "Quiet Paws", Summary = "Mater wants the mine rats dealt with before they chew the guild's stores.", KillMobId = "mob_kaladimb_mine_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });

        b.AddGuard("guard_vault", "Kaladim Vault Guard", "dwf", 4.0f, -26f, 18f,
            "South Kaladim is to the south. Butcherblock Mountains lie outside the city gates.");
        b.AddCityMerchant("merchant_kaladim_armory", "North Kaladim Armory", "dwf", 4.0f, -12f, 26f,
            "Plate, chain, and axes from the dwarven smiths.",
            "rusty_long_sword", "fine_steel_long_sword", "fine_steel_warhammer");

        b.AddZoneLine("kaladima", 0f, 150f, 4f, 0f, -140f, 0f, "Passage to South Kaladim.");
        b.AddZoneLine("butcher", -155f, 0f, 6f, 150f, 0f, MathF.PI * 0.5f, "Kaladim's gates open into Butcherblock Mountains.");
        Register(b.Zone);
    }

    private static void BuildAkanon()
    {
        var b = new ZoneBuilder("akanon", "Ak'Anon", "City (1-8 outer)",
            "Gnome guilds follow the official Ak'Anon town guide (Gemchoppers, Deep Muses, Dark Reflection, Eldritch Collective). Spawn offsets are placed near the zone focus.");
        b.AddRoam("roam_akanon_gears", 1.4f, RoamLoopMode.Loop, (-26f, 14f, 2f), (-10f, 26f, 1f), (4f, 12f, 2f), (-12f, -2f, 1f));
        b.Mob("mob_akanon_cave_rat", "a cave rat", 1, 14, 1, 2, "rat", 1.2f, -26f, 14f, 6, 1, true, 6f, "roam_akanon_gears");
        b.Mob("mob_akanon_clockwork_spider", "a clockwork spider", 3, 36, 2, 5, "spider", 2f, 30f, -24f, 22, 3, true, 8f, null, "Clockwork vermin in the lower halls.");
        b.Mob("mob_akanon_malfunctioning_clockwork", "a malfunctioning clockwork", 5, 60, 4, 8, "clockwork", 4f, 42f, 18f, 40, 5, true, 9f, null, "A rogue clockwork guardian.");

        b.AddGuildMaster("WARRIOR", "Gemchoppers", "Baxok Curhunter", "Gnome", "gnm", 3.0f,
            new ZoneBuilder.QuestSpec { Title = "Clockwork Pest Control", Summary = "Baxok asks Gemchoppers to smash the clockwork spiders loose in the halls.", KillMobId = "mob_akanon_clockwork_spider", KillCount = 3, XpReward = 350, CoinCopper = 60 });
        b.AddGuildMaster("CLERIC", "Deep Muses", "Iony Gredlong", "Gnome", "gnm", 3.0f,
            new ZoneBuilder.QuestSpec { Title = "Rats in the Abbey", Summary = "Clear the cave rats from the abbey stores.", KillMobId = "mob_akanon_cave_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("ROGUE", "Deep Muses", "Welno Tanlonikan", "Gnome", "gnm", 3.0f,
            new ZoneBuilder.QuestSpec { Title = "Silent Gears", Summary = "Deal with the cave rats that gnaw at the abbey's supplies.", KillMobId = "mob_akanon_cave_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("NECROMANCER", "Dark Reflection", "Eonis Mournunder", "Gnome", "gnm", 3.0f,
            new ZoneBuilder.QuestSpec { Title = "The Malfunctioning Guardian", Summary = "Eonis wants a rogue clockwork destroyed and its parts studied.", KillMobId = "mob_akanon_malfunctioning_clockwork", KillCount = 1, XpReward = 450, CoinCopper = 80 });
        b.AddGuildMaster("WIZARD", "Eldritch Collective", "Tobon Starpyre", "Gnome", "gnm", 3.0f,
            new ZoneBuilder.QuestSpec { Title = "Reagents and Sparks", Summary = "Clear clockwork spiders that threaten the collective's experiments.", KillMobId = "mob_akanon_clockwork_spider", KillCount = 3, XpReward = 350, CoinCopper = 60 });
        b.AddGuildMaster("MAGICIAN", "Eldritch Collective", "Wuggan Azushpere", "Gnome", "gnm", 3.0f,
            new ZoneBuilder.QuestSpec { Title = "Sparks in the Lab", Summary = "Destroy the clockwork spiders loose near the summoning labs.", KillMobId = "mob_akanon_clockwork_spider", KillCount = 3, XpReward = 350, CoinCopper = 60 });
        b.AddGuildMaster("ENCHANTER", "Eldritch Collective", "Juline Urncaller", "Gnome", "gnm", 3.0f,
            new ZoneBuilder.QuestSpec { Title = "Order in the Collective", Summary = "Quiet the stray clockwork spiders in the collective's halls.", KillMobId = "mob_akanon_clockwork_spider", KillCount = 3, XpReward = 350, CoinCopper = 60 });

        b.AddGuard("guard_gear", "Ak'Anon Gate Guard", "gnm", 3.0f, 28f, -12f,
            "The gates to Steamfont Mountains lie east of the city. Kelethin and Greater Faydark are reached through Steamfont and Lesser Faydark.");
        b.AddCityMerchant("merchant_akanon_tinkerer", "Ak'Anon Tinkerer", "gnm", 3.0f, 12f, 20f,
            "Gears, blades, and clockwork curios from the workshops of Ak'Anon.",
            "rusty_dagger", "rusty_short_sword", "fine_steel_dagger", "fine_steel_warhammer");

        b.AddZoneLine("steamfont", 150f, 0f, 6f, -150f, 0f, MathF.PI * 0.5f, "Ak'Anon opens onto Steamfont Mountains; Lesser Faydark lies beyond them.");
        Register(b.Zone);
    }
}

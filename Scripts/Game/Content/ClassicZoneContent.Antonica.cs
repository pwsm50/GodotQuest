using System;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private static void BuildQeynosNorth()
    {
        var b = new ZoneBuilder("qeynos2", "North Qeynos", "City (1-8 streets)",
            "Temple of Life cleric guild, paladin, rogue and monk guilds follow P99 and docs/reference/zone-population-research.md. Fippy Darkpaw is a classic roaming newbie mob.");
        b.AddRoam("roam_qeynos2_yard", 1.5f, RoamLoopMode.Loop, (-26f, 20f, 2f), (-10f, 34f, 1f), (8f, 20f, 2f), (-8f, 6f, 1f));
        b.AddRoam("roam_qeynos2_fippy", 1.8f, RoamLoopMode.Loop, (48f, -52f, 2f), (76f, -72f, 1f), (96f, -36f, 2f), (62f, -14f, 1f));
        b.Mob("mob_qeynos2_large_rat", "a large rat", 1, 15, 1, 2, "rat", 1.2f, -26f, 20f, 6, 1, true, 6f, "roam_qeynos2_yard");
        b.Mob("mob_qeynos2_fippy_darkpaw", "Fippy Darkpaw", 3, 45, 3, 6, "gnoll", 4.5f, 48f, -52f, 25, 3, true, 10f, "roam_qeynos2_fippy",
            "Classic Qeynos Hills/North Qeynos gnoll roamer (P99/PEQ: Fippy Darkpaw L3-5 with Darkpaw placeholder family).");

        b.AddGuildMaster("MONK", "Silent Fist Clan", "LuSun", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Discipline in the Yard", Summary = "LuSun asks students to clear the large rats from the yard behind the monastery.", KillMobId = "mob_qeynos2_large_rat", KillCount = 5, XpReward = 280, CoinCopper = 40 });
        b.AddGuildMaster("CLERIC", "Temple of Life", "Nomsoe Jusagta", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "A Clean Temple", Summary = "Clear the rats that have burrowed near the Temple of Life.", KillMobId = "mob_qeynos2_large_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("PALADIN", "North Qeynos Paladin Guild", "Astaed Wemor", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "The Gnoll Menace", Summary = "Drive off Fippy Darkpaw and his gnoll kin from the Qeynos streets.", KillMobId = "mob_qeynos2_fippy_darkpaw", KillCount = 1, XpReward = 450, CoinCopper = 80 });
        b.AddGuildMaster("ROGUE", "Circle of Unseen Hands", "Renux Herkanor", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "A Quiet Rat Problem", Summary = "Deal with the large rats near the guild's back entrances.", KillMobId = "mob_qeynos2_large_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });

        b.AddGuard("guard_cheslin", "Guard Cheslin", "hum", 6.0f, 30f, -22f,
            "North Qeynos: South Qeynos lies to the south through the city. Qeynos Hills and Surefall Glade lie beyond the north gate.");
        b.AddCityMerchant("merchant_qeynos_north", "North Qeynos Outfitter", "hum", 6.0f, 12f, 18f,
            "Arms, packs, and rations for the road to Qeynos Hills.",
            "rusty_short_sword", "rusty_dagger", "rusty_mace", "fine_steel_short_sword");

        b.AddZoneLine("qeynos", 0f, 150f, 5f, 0f, -140f, 0f, "South gate of North Qeynos leads to South Qeynos.");
        b.AddZoneLine("qeytoqrg", 0f, -155f, 6f, 0f, 150f, MathF.PI, "North gate of North Qeynos leads to Qeynos Hills; Surefall Glade lies west from there.");
        Register(b.Zone);
    }

    private static void BuildQeynos()
    {
        var b = new ZoneBuilder("qeynos", "South Qeynos", "City (1-6 streets)",
            "South Qeynos is included as the classic Qeynos hub and boat dock (Erud's Crossing). Verified guildmasters: Runethar Hamest, Daedet Losaren, Daenor Casthopur, Captain Tillin. A few other guildmaster names use generic titles pending verification.");
        b.AddRoam("roam_qeynos_streets", 1.4f, RoamLoopMode.Loop, (-24f, 16f, 2f), (-8f, 30f, 1f), (10f, 16f, 2f), (-6f, 2f, 1f));
        b.Mob("mob_qeynos_rat", "a rat", 1, 14, 1, 2, "rat", 1.2f, -24f, 16f, 5, 1, true, 6f, "roam_qeynos_streets");

        b.AddGuildMaster("PALADIN", "Qeynos Paladin Guild", "Runethar Hamest", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Guard the Streets", Summary = "Runethar asks young paladins to clear rats from the city streets.", KillMobId = "mob_qeynos_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("CLERIC", "Qeynos Cleric Guild", "Daedet Losaren", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Mercy in the Alleys", Summary = "Clear the rats that trouble the poor near the temple.", KillMobId = "mob_qeynos_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("WIZARD", "Qeynos Wizard Guild", "Daenor Casthopur", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Pests in the Tower", Summary = "Remove rats from the base of the wizard tower.", KillMobId = "mob_qeynos_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("WARRIOR", "Qeynos Guard", "Captain Tillin", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "The Captain's Yard", Summary = "Keep the rats down around the Qeynos barracks.", KillMobId = "mob_qeynos_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("ENCHANTER", "Qeynos Enchanter Guild", "Qeynos Enchanter Guildmaster", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Quiet Studies", Summary = "Clear rats from the enchanter hall.", KillMobId = "mob_qeynos_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("BARD", "League of Antonican Bards", "Qeynos Bard Guildmaster", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "A Song for Qeynos", Summary = "Deal with the rats spoiling the evening music.", KillMobId = "mob_qeynos_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("MAGICIAN", "Qeynos Magician Guild", "Qeynos Magician Guildmaster", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Reagent Hunt", Summary = "Clear rats from the summoners' hall.", KillMobId = "mob_qeynos_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });

        b.AddGuard("guard_beren", "Guard Beren", "hum", 6.0f, 32f, -20f,
            "South Qeynos: the north gate leads to North Qeynos. The docks east of the city sail to Erud's Crossing and Erudin. The Qeynos Catacombs lie below the streets.");
        b.AddCityMerchant("merchant_qeynos_market", "Qeynos Market", "hum", 6.0f, 12f, 18f,
            "Fine steel, provisions, and travel gear from the Qeynos market.",
            "rusty_short_sword", "fine_steel_long_sword", "fine_steel_dagger", "rusty_mace");

        b.AddZoneLine("qeynos2", 0f, -150f, 5f, 0f, 140f, MathF.PI, "North gate of South Qeynos leads to North Qeynos.");
        b.AddZoneLine("erudsxing", 150f, 80f, 6f, -100f, -120f, 0f, "Qeynos docks: boat route to Erud's Crossing and Erudin.");
        b.AddZoneLine("qcat", 60f, 150f, 4f, 0f, -120f, 0f, "Entrance to the Qeynos Catacombs beneath the city.");
        Register(b.Zone);
    }

    private static void BuildSurefallGlade()
    {
        var b = new ZoneBuilder("qrg", "Surefall Glade", "1-15",
            "Druid and ranger guilds and the roaming bear Mammoth follow docs/reference/zone-population-research.md and P99 Surefall Glade data.");
        b.AddRoam("roam_qrg_wildlife", 1.6f, RoamLoopMode.Loop, (-40f, 30f, 2f), (-70f, 44f, 1f), (-84f, 14f, 2f), (-54f, -4f, 1f));
        b.AddRoam("roam_qrg_mammoth", 1.5f, RoamLoopMode.PingPong, (-118f, 62f, 4f), (-140f, 96f, 3f), (-96f, 118f, 4f));
        b.Mob("mob_qrg_bear_cub", "a bear cub", 2, 28, 2, 4, "bear", 3.0f, -40f, 30f, 14, 0, true, 8f, "roam_qrg_wildlife");
        b.Mob("mob_qrg_black_bear", "a black bear", 6, 85, 4, 9, "bear", 4.5f, -70f, 44f, 60, 2, true, 10f, "roam_qrg_wildlife");
        b.Mob("mob_qrg_poacher", "a poacher", 5, 70, 4, 8, "hum", 6.0f, -58f, 64f, 45, 9, true, 10f, null, "Poachers threaten the glade's wildlife.");
        b.Mob("mob_qrg_mammoth", "Mammoth", 20, 900, 14, 28, "bear", 6.5f, -118f, 62f, 400, 50, true, 12f, "roam_qrg_mammoth",
            "PEQ Surefall Glade: Mammoth (level 20 bear) roams grid 26, x -430..-179, y 214..503.");

        b.AddGuildMaster("DRUID", "Surefall Druids", "Gerael Woodone", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Balance of the Glade", Summary = "Thin the bear population and deal with the poachers threatening Surefall.", KillMobId = "mob_qrg_bear_cub", KillCount = 4, XpReward = 320, CoinCopper = 50 });
        b.AddGuildMaster("RANGER", "Jaggedpine Treefolk", "Gillarian Naelev", "Human", "hum", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Poachers in the Glade", Summary = "Gillarian asks rangers to drive the poachers out of Surefall Glade.", KillMobId = "mob_qrg_poacher", KillCount = 2, XpReward = 420, CoinCopper = 70 });

        b.AddGuard("guard_surefall", "Surefall Ranger", "hum", 6.0f, 30f, 20f,
            "The tunnel north leads to Qeynos Hills. North Qeynos lies east through the hills, and Western Karana lies west.");
        b.AddCityMerchant("merchant_surefall", "Surefall Trader", "hum", 6.0f, 12f, 24f,
            "Druid reagents, trail food, and sturdy staves.",
            "rusty_quarterstaff", "rusty_long_sword", "fine_steel_great_staff");

        b.AddZoneLine("qeytoqrg", 0f, -155f, 6f, 0f, 150f, MathF.PI, "The Surefall tunnel opens into Qeynos Hills.");
        Register(b.Zone);
    }

    private static void BuildHalas()
    {
        var b = new ZoneBuilder("halas", "Halas", "City (1-6 outer)",
            "Barbarian Warrior (Pit of Doom), Rogue (White Rose) and Shaman guilds follow P99/official town notes. Everfrost Peaks lies outside the gates.");
        b.AddRoam("roam_halas_wolf", 1.8f, RoamLoopMode.Loop, (-48f, 44f, 2f), (-76f, 60f, 1f), (-88f, 30f, 2f), (-58f, 12f, 1f));
        b.Mob("mob_halas_snow_rat", "a snow rat", 1, 15, 1, 3, "rat", 1.2f, -26f, 16f, 6, 1, true, 6f, null);
        b.Mob("mob_halas_white_wolf", "a white wolf", 2, 30, 2, 5, "wolf", 3.5f, -48f, 44f, 16, 0, true, 10f, "roam_halas_wolf");

        b.AddGuildMaster("WARRIOR", "Pit of Doom", "Kylan O'Danos", "Barbarian", "bar", 7.0f,
            new ZoneBuilder.QuestSpec { Title = "Teeth of the North", Summary = "Kylan asks young warriors to slay the white wolves prowling near Halas.", KillMobId = "mob_halas_white_wolf", KillCount = 3, XpReward = 320, CoinCopper = 50 });
        b.AddGuildMaster("ROGUE", "White Rose", "Dun McDowell", "Barbarian", "bar", 7.0f,
            new ZoneBuilder.QuestSpec { Title = "Winter Pests", Summary = "Clear the snow rats from the cellars and alleys of Halas.", KillMobId = "mob_halas_snow_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("SHAMAN", "Halas Shaman Guild", "Margyn McCann", "Barbarian", "bar", 7.0f,
            new ZoneBuilder.QuestSpec { Title = "Spirits of the Snow", Summary = "Gather wolf pelts and rat ears for the shaman's winter rites.", KillMobId = "mob_halas_white_wolf", KillCount = 3, XpReward = 320, CoinCopper = 50 });

        b.AddGuard("guard_everfrost", "Halas Gate Guard", "bar", 7.0f, -32f, 12f,
            "The gates behind me open onto Everfrost Peaks. Blackburrow and the road to Qeynos lie through the peaks.");
        b.AddCityMerchant("merchant_halas", "Halas Armory", "bar", 7.0f, 12f, 16f,
            "Large axes, furs, and stout shields for the northern cold.",
            "rusty_short_sword", "rusty_long_sword", "fine_steel_battle_axe");

        b.AddZoneLine("everfrost", 0f, -155f, 6f, 0f, 150f, MathF.PI, "Halas gates open onto Everfrost Peaks; Blackburrow lies beyond.");
        Register(b.Zone);
    }

    private static void BuildRivervale()
    {
        var b = new ZoneBuilder("rivervale", "Rivervale", "City (1-6 outer)",
            "Halfling Cleric, Druid, Rogue and Warrior guildmasters follow the official Rivervale town guide. Misty Thicket lies outside the city.");
        b.AddRoam("roam_rivervale_fields", 1.5f, RoamLoopMode.Loop, (38f, 30f, 2f), (62f, 44f, 1f), (76f, 16f, 2f), (48f, 2f, 1f));
        b.Mob("mob_rivervale_field_rat", "a field rat", 1, 14, 1, 2, "rat", 1.2f, 38f, 30f, 6, 1, true, 6f, "roam_rivervale_fields");
        b.Mob("mob_rivervale_wasp_drone", "a giant wasp drone", 1, 16, 1, 3, "wasp", 2.5f, 62f, 44f, 8, 1, true, 8f, "roam_rivervale_fields");
        b.Mob("mob_rivervale_young_wolf", "a young wolf", 3, 38, 2, 6, "wolf", 3.2f, 64f, -38f, 24, 2, true, 10f, null);

        b.AddGuildMaster("WARRIOR", "Rivervale Militia", "Sheriff Roglio Bruth", "Halfling", "hfl", 3.5f,
            new ZoneBuilder.QuestSpec { Title = "Keep the Thicket Road Safe", Summary = "Sheriff Bruth asks deputies to chase off the young wolves near the gate.", KillMobId = "mob_rivervale_young_wolf", KillCount = 2, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("CLERIC", "Rivervale Cleric Guild", "Beek Guinders", "Halfling", "hfl", 3.5f,
            new ZoneBuilder.QuestSpec { Title = "Rats in the Pantry", Summary = "Clear the field rats from the temple gardens.", KillMobId = "mob_rivervale_field_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("DRUID", "Rivervale Druid Guild", "Hibbs Rootenpaw", "Halfling", "hfl", 3.5f,
            new ZoneBuilder.QuestSpec { Title = "Wasps in the Clover", Summary = "Thin the giant wasp drones that sting the farmers outside Rivervale.", KillMobId = "mob_rivervale_wasp_drone", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("ROGUE", "Fool's Gold", "Lendel Deepockets", "Halfling", "hfl", 3.5f,
            new ZoneBuilder.QuestSpec { Title = "A Quiet Field", Summary = "Deal with the field rats that keep digging into the pub's cellar.", KillMobId = "mob_rivervale_field_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });

        b.AddGuard("guard_deputy", "Rivervale Deputy", "hfl", 3.5f, -30f, 10f,
            "The west gate of Rivervale opens onto Misty Thicket. Kithicor Forest lies beyond the thicket.");
        b.AddCityMerchant("merchant_rivervale", "Rivervale Market", "hfl", 3.5f, 12f, 16f,
            "Pies, ale, and small blades from the hills of Rivervale.",
            "rusty_dagger", "rusty_short_sword", "fine_steel_dagger");

        b.AddZoneLine("misty", -155f, 0f, 6f, 150f, 0f, MathF.PI * 0.5f, "Rivervale's west gate opens onto Misty Thicket.");
        b.AddZoneLine("kithicor", -155f, 100f, 6f, 150f, -100f, MathF.PI * 0.5f, "Kithicor Forest lies beyond Misty Thicket (link shown for travel reference).");
        Register(b.Zone);
    }

    private static void BuildNeriakCommons()
    {
        var b = new ZoneBuilder("neriakb", "Neriak Commons", "City (1-8 tunnels)",
            "Dark Elf Warrior (Cauldron of Hate) and Tower of the Spurned casters follow P99 and official Neriak lore. EQ backticks in names are written as apostrophes. Nektulos Forest is reached through the Foreign Quarter.");
        b.AddRoam("roam_neriakb_bats", 1.5f, RoamLoopMode.Loop, (-24f, 16f, 2f), (-8f, 30f, 1f), (10f, 16f, 2f), (-6f, 0f, 1f));
        b.Mob("mob_neriakb_cave_rat", "a cave rat", 1, 15, 1, 2, "rat", 1.2f, -24f, 16f, 6, 1, true, 6f, null);
        b.Mob("mob_neriakb_shadow_bat", "a shadow bat", 2, 24, 2, 4, "bat", 1.5f, -8f, 30f, 12, 1, true, 8f, "roam_neriakb_bats");

        b.AddGuildMaster("WARRIOR", "The Cauldron of Hate", "Seloxia Punox", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Bats in the Dark", Summary = "Seloxia asks warriors to clear the shadow bats from the Commons tunnels.", KillMobId = "mob_neriakb_shadow_bat", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("WIZARD", "Tower of the Spurned", "Aslyn C'Luzz", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Reagents in the Dark", Summary = "Destroy the cave rats that disturb the wizards' studies.", KillMobId = "mob_neriakb_cave_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("MAGICIAN", "Tower of the Spurned", "Jayna D'Bious", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Summoner's Vermin", Summary = "Clear the cave rats from the summoners' tower.", KillMobId = "mob_neriakb_cave_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("ENCHANTER", "Tower of the Spurned", "Camia V'Retta", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Shadows and Whispers", Summary = "Deal with the shadow bats flocking around the Tower of the Spurned.", KillMobId = "mob_neriakb_shadow_bat", KillCount = 4, XpReward = 300, CoinCopper = 50 });

        b.AddGuard("guard_commons", "Neriak Commons Guard", "def", 5.0f, 30f, -20f,
            "Neriak Third Gate lies through the south tunnel. The Foreign Quarter and the exit to Nektulos Forest lie west.");
        b.AddCityMerchant("merchant_neriak_commons", "Neriak Commons Market", "def", 5.0f, 12f, 18f,
            "Dark steel, reagents, and silent blades from the Commons.",
            "rusty_dagger", "rusty_long_sword", "fine_steel_dagger", "fine_steel_long_sword");

        b.AddZoneLine("neriakc", 0f, 150f, 5f, 0f, -140f, 0f, "South tunnel leads to Neriak Third Gate.");
        b.AddZoneLine("neriaka", -150f, 0f, 5f, 130f, 0f, MathF.PI * 0.5f, "West tunnel leads to the Neriak Foreign Quarter.");
        b.AddZoneLine("nektulos", -155f, 80f, 6f, 150f, -80f, MathF.PI * 0.5f, "Exit to Nektulos Forest is reached through the Neriak Foreign Quarter (neriaka).");
        Register(b.Zone);
    }

    private static void BuildNeriakThirdGate()
    {
        var b = new ZoneBuilder("neriakc", "Neriak Third Gate", "City (1-8 tunnels)",
            "Cleric, Shadow Knight, Rogue and Necromancer guild halls follow P99 and official Neriak lore (Spires of Innoruuk, Lodge of the Dead, Hall of the Ebon Mask).");
        b.AddRoam("roam_neriakc_patrol", 1.5f, RoamLoopMode.Loop, (-22f, 18f, 2f), (-6f, 32f, 1f), (10f, 18f, 2f), (-6f, 2f, 1f));
        b.Mob("mob_neriakc_decaying_skeleton", "a decaying skeleton", 1, 22, 1, 3, "skeleton", 5.5f, -22f, 18f, 10, 1, true, 8f, null);
        b.Mob("mob_neriakc_shadow_bat", "a shadow bat", 2, 26, 2, 4, "bat", 1.5f, -6f, 32f, 14, 1, true, 8f, "roam_neriakc_patrol");

        b.AddGuildMaster("CLERIC", "The Spires of Innoruuk", "Perrir Zexus", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Bones in the Third Gate", Summary = "Put the decaying skeletons in the Third Gate to rest.", KillMobId = "mob_neriakc_decaying_skeleton", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("SHADOWKNIGHT", "The Lodge of the Dead", "Nezzka Tolax", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "The Dead Keep Watch", Summary = "Destroy the skeletons and bats that trespass in the Lodge's tunnels.", KillMobId = "mob_neriakc_decaying_skeleton", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("ROGUE", "Hall of the Ebon Mask", "Hekzin G'Zule", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Silent Wings", Summary = "Clear the shadow bats from the passages around the Hall of the Ebon Mask.", KillMobId = "mob_neriakc_shadow_bat", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("NECROMANCER", "The Lodge of the Dead", "Xon Quexill", "Dark Elf", "def", 5.0f,
            new ZoneBuilder.QuestSpec { Title = "Bones for the Lodge", Summary = "Gather bones by destroying the decaying skeletons in the Third Gate.", KillMobId = "mob_neriakc_decaying_skeleton", KillCount = 4, XpReward = 300, CoinCopper = 50 });

        b.AddGuard("guard_third_gate", "Third Gate Guard", "def", 5.0f, 30f, -20f,
            "The tunnel north leads back to Neriak Commons. Nektulos Forest lies beyond the Foreign Quarter.");
        b.AddCityMerchant("merchant_neriak_third", "Third Gate Market", "def", 5.0f, 12f, 18f,
            "Reagents, bone charms, and dark steel.",
            "rusty_dagger", "rusty_quarterstaff", "fine_steel_dagger");

        b.AddZoneLine("neriakb", 0f, -150f, 5f, 0f, 140f, MathF.PI, "North tunnel leads to Neriak Commons.");
        Register(b.Zone);
    }

    private static void BuildGrobb()
    {
        var b = new ZoneBuilder("grobb", "Grobb", "City (1-8 swamp edge)",
            "Troll Warrior, Shadow Knight and Shaman guildmasters follow the official Grobb town guide (Ranjor, Hukulk, Kaglari). Innothule Swamp lies outside.");
        b.AddRoam("roam_grobb_swamp", 1.5f, RoamLoopMode.Loop, (-34f, 34f, 2f), (-56f, 48f, 1f), (-68f, 20f, 2f), (-42f, 6f, 1f));
        b.Mob("mob_grobb_swamp_rat", "a swamp rat", 1, 16, 1, 3, "rat", 1.2f, -34f, 34f, 6, 1, true, 6f, null);
        b.Mob("mob_grobb_swamp_spider", "a swamp spider", 3, 38, 2, 6, "spider", 2.2f, -56f, 48f, 24, 2, true, 8f, "roam_grobb_swamp");

        b.AddGuildMaster("WARRIOR", "Grobb Warrior Guild", "Ranjor", "Troll", "trl", 8.0f,
            new ZoneBuilder.QuestSpec { Title = "Swamp Vermin", Summary = "Ranjor wants the swamp rats cleared from Grobb's outer huts.", KillMobId = "mob_grobb_swamp_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("SHADOWKNIGHT", "Grobb Shadow Knight Guild", "Hukulk", "Troll", "trl", 8.0f,
            new ZoneBuilder.QuestSpec { Title = "Fangs of the Marsh", Summary = "Destroy the swamp spiders lurking near the city edge.", KillMobId = "mob_grobb_swamp_spider", KillCount = 2, XpReward = 320, CoinCopper = 55 });
        b.AddGuildMaster("SHAMAN", "Grobb Shaman Guild", "Kaglari", "Troll", "trl", 8.0f,
            new ZoneBuilder.QuestSpec { Title = "Spirits of the Swamp", Summary = "Gather spider ichor and rat tails for the shaman's charms.", KillMobId = "mob_grobb_swamp_spider", KillCount = 2, XpReward = 320, CoinCopper = 55 });

        b.AddGuard("guard_grobb", "Grobb Gate Guard", "trl", 8.0f, -30f, 12f,
            "The gate behind me opens onto Innothule Swamp. The Feerrott and Oggok lie through the swamp.");
        b.AddCityMerchant("merchant_grobb", "Grobb Trader", "trl", 8.0f, 12f, 16f,
            "Crude blades, swamp charms, and travel supplies.",
            "rusty_short_sword", "rusty_mace", "fine_steel_battle_axe");

        b.AddZoneLine("innothule", 0f, 155f, 6f, 0f, -150f, 0f, "Grobb's gates open onto Innothule Swamp.");
        Register(b.Zone);
    }

    private static void BuildOggok()
    {
        var b = new ZoneBuilder("oggok", "Oggok", "City (1-8 jungle edge)",
            "Ogre Warrior (Guntrik), Shadow Knight (Soonog) and Shaman (Zulort) guildmasters follow the official Oggok town guide. The Feerrott lies outside.");
        b.AddRoam("roam_oggok_jungle", 1.6f, RoamLoopMode.Loop, (38f, 32f, 2f), (62f, 48f, 1f), (76f, 20f, 2f), (48f, 6f, 1f));
        b.Mob("mob_oggok_cave_lizard", "a cave lizard", 2, 26, 2, 4, "lizard", 2.5f, 38f, 32f, 14, 1, true, 8f, null);
        b.Mob("mob_oggok_jungle_spider", "a jungle spider", 3, 40, 3, 6, "spider", 2.2f, 62f, 48f, 24, 2, true, 8f, "roam_oggok_jungle");

        b.AddGuildMaster("WARRIOR", "Oggok Warrior Guild", "Guntrik", "Ogre", "ogr", 9.0f,
            new ZoneBuilder.QuestSpec { Title = "Strength of the Rock", Summary = "Guntrik asks young warriors to clear the cave lizards near Oggok.", KillMobId = "mob_oggok_cave_lizard", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("SHADOWKNIGHT", "Oggok Shadow Knight Guild", "Soonog", "Ogre", "ogr", 9.0f,
            new ZoneBuilder.QuestSpec { Title = "Terror in the Jungle", Summary = "Soonog asks initiates to destroy the jungle spiders near the city.", KillMobId = "mob_oggok_jungle_spider", KillCount = 2, XpReward = 330, CoinCopper = 55 });
        b.AddGuildMaster("SHAMAN", "Greenblood Shaman", "Zulort", "Ogre", "ogr", 9.0f,
            new ZoneBuilder.QuestSpec { Title = "Greenblood Rites", Summary = "Zulort requires spider venom and lizard scales for the Greenblood rites.", KillMobId = "mob_oggok_jungle_spider", KillCount = 2, XpReward = 330, CoinCopper = 55 });

        b.AddGuard("guard_oggok", "Oggok Gate Guard", "ogr", 9.0f, -30f, 12f,
            "The gate behind me opens onto the Feerrott. Grobb and Innothule Swamp lie to the north-east through the jungle.");
        b.AddCityMerchant("merchant_oggok", "Oggok Trader", "ogr", 9.0f, 12f, 16f,
            "Heavy clubs, hides, and jungle supplies.",
            "rusty_long_sword", "rusty_mace", "fine_steel_warhammer");

        b.AddZoneLine("feerrott", 0f, 155f, 6f, 0f, -150f, 0f, "Oggok's gates open onto the Feerrott.");
        Register(b.Zone);
    }
}

using System;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private static void BuildErudin()
    {
        var b = new ZoneBuilder("erudnext", "Erudin", "City (1-6 outer)",
            "Erudin Cleric and Paladin guilds (Temple of Divine Light / Deepwater Temple) use official Erudin guildmaster names. Toxxulia Forest, Erudin Palace and the docks lie beyond the city.");
        b.AddRoam("roam_erudnext_cellar", 1.3f, RoamLoopMode.Loop, (-26f, 16f, 2f), (-10f, 30f, 1f), (8f, 16f, 2f), (-8f, 2f, 1f));
        b.Mob("mob_erudnext_cellar_rat", "a cellar rat", 1, 14, 1, 2, "rat", 1.2f, -26f, 16f, 6, 1, true, 6f, "roam_erudnext_cellar");
        b.Mob("mob_erudnext_sewer_snake", "a sewer snake", 2, 24, 2, 4, "snake", 2.5f, 38f, 30f, 12, 0, true, 6f, null);

        b.AddGuildMaster("CLERIC", "Temple of Divine Light", "Leraena Shelyrak", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Vermin in the Vaults", Summary = "Clear the cellar rats from the temple vaults.", KillMobId = "mob_erudnext_cellar_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("PALADIN", "Temple of Divine Light", "Depnar Bulrious", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Guard the Temple Steps", Summary = "Destroy the cellar rats and sewer snakes near the temple.", KillMobId = "mob_erudnext_cellar_rat", KillCount = 4, XpReward = 300, CoinCopper = 50 });

        b.AddGuard("guard_erudin", "Erudin Gate Guard", "erd", 6.0f, 30f, -22f,
            "West lies Toxxulia Forest and the road to Paineel. Erudin Palace is south through the city. The docks east sail to Erud's Crossing and Qeynos.");
        b.AddCityMerchant("merchant_erudin", "Erudin Provisioner", "erd", 6.0f, 12f, 18f,
            "Ink, scroll cases, rations, and simple steel.",
            "rusty_quarterstaff", "rusty_short_sword", "fine_steel_dagger");

        b.AddZoneLine("erudnint", 150f, 0f, 5f, -130f, 0f, MathF.PI * 0.5f, "Erudin Palace lies south of Erudin.");
        b.AddZoneLine("tox", -155f, 0f, 6f, 150f, 0f, MathF.PI * 0.5f, "West gate of Erudin opens onto Toxxulia Forest; Paineel lies through the forest.");
        b.AddZoneLine("erudsxing", 100f, 150f, 6f, -100f, -120f, 0f, "Erudin docks: boat route to Erud's Crossing and Qeynos.");
        Register(b.Zone);
    }

    private static void BuildErudinPalace()
    {
        var b = new ZoneBuilder("erudnint", "Erudin Palace", "City (1-6 halls)",
            "Erudin Palace houses the Tower of the Craft Keepers and Tower of the Crimson Hands (official Erudin guide: Ghanlin Skyphire, Markus Jaevins, Lanken Rjarn).");
        b.AddRoam("roam_erudnint_halls", 1.2f, RoamLoopMode.Loop, (-24f, 14f, 2f), (-8f, 28f, 1f), (8f, 16f, 2f), (-8f, 2f, 1f));
        b.Mob("mob_erudnint_library_rat", "a library rat", 1, 14, 1, 2, "rat", 1.2f, -24f, 14f, 6, 1, true, 6f, "roam_erudnint_halls");

        b.AddGuildMaster("WIZARD", "Tower of Crimson Hands", "Ghanlin Skyphire", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Reagents for the Tower", Summary = "Clear the library rats that chew the wizards' scrolls.", KillMobId = "mob_erudnint_library_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("MAGICIAN", "Tower of the Craft Keepers", "Markus Jaevins", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Pests in the Scriptorium", Summary = "Keep the palace free of rats while the summoners experiment.", KillMobId = "mob_erudnint_library_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });
        b.AddGuildMaster("ENCHANTER", "Tower of the Craft Keepers", "Lanken Rjarn", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "A Quiet Palace", Summary = "Remove the rats disturbing the enchanters' studies.", KillMobId = "mob_erudnint_library_rat", KillCount = 4, XpReward = 280, CoinCopper = 45 });

        b.AddGuard("guard_palace", "Palace Gate Guard", "erd", 6.0f, 30f, -20f,
            "Erudin lies north through the palace gates. Toxxulia Forest and Paineel lie west beyond the city.");
        b.AddCityMerchant("merchant_palace", "Erudin Palace Reagents", "erd", 6.0f, 12f, 18f,
            "Rare inks, parchment, and focus stones for the academy.",
            "rusty_quarterstaff", "fine_steel_dagger");

        b.AddZoneLine("erudnext", 0f, 150f, 5f, 0f, -140f, 0f, "North gate of Erudin Palace leads to Erudin.");
        Register(b.Zone);
    }

    private static void BuildPaineel()
    {
        var b = new ZoneBuilder("paineel", "Paineel", "City (1-8 caverns)",
            "Paineel guilds follow the official Paineel guide and Allakhazam/P99 lore: The Abattoir (Coriante Verisue), The Fell Blade (Mandaril Dark Knife), Tabernacle of Terror (Sern Adolia).");
        b.AddRoam("roam_paineel_caverns", 1.5f, RoamLoopMode.Loop, (-26f, 18f, 2f), (-10f, 32f, 1f), (8f, 18f, 2f), (-8f, 2f, 1f));
        b.Mob("mob_paineel_cave_rat", "a cave rat", 1, 15, 1, 2, "rat", 1.2f, -26f, 18f, 6, 1, true, 6f, null);
        b.Mob("mob_paineel_decaying_skeleton", "a decaying skeleton", 2, 26, 2, 4, "skeleton", 5.5f, 40f, 30f, 14, 1, true, 8f, null);
        b.Mob("mob_paineel_cave_bat", "a cave bat", 2, 24, 2, 4, "bat", 1.5f, -10f, 32f, 12, 1, true, 8f, "roam_paineel_caverns");

        b.AddGuildMaster("NECROMANCER", "The Abattoir", "Coriante Verisue", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Bones for the Abattoir", Summary = "Coriante asks acolytes to destroy the decaying skeletons in the outer caves.", KillMobId = "mob_paineel_decaying_skeleton", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("SHADOWKNIGHT", "The Fell Blade", "Mandaril Dark Knife", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "The Fell Blade's Test", Summary = "Clear the cave bats that infest the tunnels near the Fell Blade.", KillMobId = "mob_paineel_cave_bat", KillCount = 4, XpReward = 300, CoinCopper = 50 });
        b.AddGuildMaster("CLERIC", "Tabernacle of Terror", "Sern Adolia", "Erudite", "erd", 6.0f,
            new ZoneBuilder.QuestSpec { Title = "Terror's Due", Summary = "Deal with the cave rats defiling the Tabernacle's stores.", KillMobId = "mob_paineel_cave_rat", KillCount = 5, XpReward = 280, CoinCopper = 45 });

        b.AddGuard("guard_paineel", "Paineel Gate Guard", "erd", 6.0f, -30f, 12f,
            "The tunnel behind me leads to Toxxulia Forest and Erudin. The entrance to The Hole lies deep in the caverns below.");
        b.AddCityMerchant("merchant_paineel", "Paineel Reagents", "erd", 6.0f, 12f, 16f,
            "Bone dust, dark inks, and silent steel.",
            "rusty_dagger", "rusty_quarterstaff", "fine_steel_dagger");

        b.AddZoneLine("tox", 0f, 155f, 6f, 0f, -150f, 0f, "Paineel's gate tunnel opens onto Toxxulia Forest.");
        b.AddZoneLine("hole", 80f, 150f, 6f, 0f, -140f, 0f, "The Hole: cavern entrance deep beneath Paineel (P99: Paineel connects to Toxxulia Forest and The Hole).");
        Register(b.Zone);
    }
}

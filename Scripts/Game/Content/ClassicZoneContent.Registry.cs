using System;

namespace CampCheck.Game.Content;

public static partial class ClassicZoneContentDatabase
{
    private static void Register(ZoneContentDef zone)
    {
        _zones[zone.ZoneCode] = zone;
    }

    private static QuestDef KillQuest(string id, string title, string summary, string mobId, int count, int xp, int coin, params string[] itemRewards)
    {
        var quest = new QuestDef
        {
            Id = id,
            Title = title,
            Summary = summary,
            XpReward = xp,
            CoinRewardCopper = coin,
            Steps =
            {
                new QuestStepDef
                {
                    Kind = QuestStepKind.KillMob,
                    TargetId = mobId,
                    Count = Math.Max(1, count),
                    Description = $"Defeat {Math.Max(1, count)} {mobId.Replace('_', ' ')}.",
                },
            },
        };
        quest.ItemRewards.AddRange(itemRewards);
        return quest;
    }

    private static void BuildAllZones()
    {
        // Faydwer
        BuildGfaydark();
        BuildFelwithea();
        BuildFelwitheb();
        BuildKaladima();
        BuildKaladimb();
        BuildAkanon();

        // Antonica
        BuildFreeportWest();
        BuildFreeportNorth();
        BuildFreeportEast();
        BuildQeynosNorth();
        BuildQeynos();
        BuildSurefallGlade();
        BuildHalas();
        BuildRivervale();
        BuildNeriakCommons();
        BuildNeriakThirdGate();
        BuildGrobb();
        BuildOggok();

        // Odus
        BuildErudin();
        BuildErudinPalace();
        BuildPaineel();

        AddRaceAliasGuildHalls();
        PlaceGuildServices();
    }

    /// <summary>
    /// Classic Half Elves train in the same Freeport and Surefall Glade guild halls as Humans. Add alias
    /// GuildHallDef entries so a race+class lookup finds the correct hall for every playable race.
    /// </summary>
    private static void AddRaceAliasGuildHalls()
    {
        AddGuildAlias("freportw", "Half Elf", "WARRIOR");
        AddGuildAlias("freportn", "Half Elf", "PALADIN");
        AddGuildAlias("freportn", "Half Elf", "BARD");
        AddGuildAlias("freporte", "Half Elf", "ROGUE");
        AddGuildAlias("qrg", "Half Elf", "RANGER");
        AddGuildAlias("qrg", "Half Elf", "DRUID");
    }

    private static void AddGuildAlias(string zoneCode, string aliasRace, string className)
    {
        ZoneContentDef? zone = GetZone(zoneCode);
        if (zone == null) return;
        string cls = NormalizeClass(className);
        GuildHallDef? existing = null;
        foreach (GuildHallDef hall in zone.GuildHalls)
        {
            if (NormalizeClass(hall.ClassName) != cls) continue;
            if (string.Equals(hall.RaceName, aliasRace, StringComparison.OrdinalIgnoreCase)) return;
            existing ??= hall;
        }
        if (existing == null) return;
        zone.GuildHalls.Add(new GuildHallDef
        {
            ZoneCode = existing.ZoneCode,
            CityName = existing.CityName,
            RaceName = aliasRace,
            ClassName = cls,
            GuildHallName = existing.GuildHallName,
            GuildMasterNpcId = existing.GuildMasterNpcId,
            OffsetX = existing.OffsetX,
            OffsetZ = existing.OffsetZ,
        });
    }
}

using System;
using System.Collections.Generic;

namespace CampCheck.Game.Content;

/// <summary>Small helper used by the classic zone data files to build guild halls, dialogs and quests consistently.</summary>
internal sealed class ZoneBuilder
{
    public ZoneContentDef Zone { get; }

    public sealed class QuestSpec
    {
        public string Id = "";
        public string Title = "";
        public string Summary = "";
        public string KillMobId = "";
        public int KillCount = 1;
        public int XpReward = 300;
        public int CoinCopper = 50;
        public string[] ItemRewards = Array.Empty<string>();
    }

    private static readonly string[] ClassOrder =
    {
        "WARRIOR", "CLERIC", "PALADIN", "RANGER", "SHADOWKNIGHT", "DRUID", "MONK",
        "BARD", "ROGUE", "SHAMAN", "NECROMANCER", "WIZARD", "MAGICIAN", "ENCHANTER",
    };

    public ZoneBuilder(string zoneCode, string zoneName, string levelRange, string coverageNote)
    {
        Zone = new ZoneContentDef
        {
            ZoneCode = zoneCode,
            ZoneName = zoneName,
            LevelRange = levelRange,
            CoverageNote = coverageNote,
        };
    }

    public static (float X, float Z) GuildHallRing(string className, float radius = 18f)
    {
        string normalized = ClassicZoneContentDatabase.NormalizeClass(className);
        int index = Array.IndexOf(ClassOrder, normalized);
        if (index < 0) index = 0;
        double angle = index * Math.Tau / ClassOrder.Length;
        return ((float)(Math.Cos(angle) * radius), (float)(Math.Sin(angle) * radius));
    }

    public static DialogOptionDef Opt(string text, string nextNode, DialogAction action = DialogAction.None, string questId = "")
        => new() { Text = text, NextNodeId = nextNode, Action = action, QuestId = questId };

    public DialogNodeDef AddDialog(string id, string npcText, params DialogOptionDef[] options)
    {
        var node = new DialogNodeDef { Id = id, NpcText = npcText };
        node.Options.AddRange(options);
        Zone.Dialogs.Add(node);
        return node;
    }

    public NpcDef AddGuildMaster(
        string className, string guildHallName, string gmName, string raceName, string modelCode, float heightFeet,
        QuestSpec spec, QuestDef? customQuest = null)
    {
        string cls = ClassicZoneContentDatabase.NormalizeClass(className);
        string display = ClassicZoneContentDatabase.ClassDisplayName(cls);
        string slug = cls.ToLowerInvariant();
        string zone = Zone.ZoneCode;
        string gmId = $"npc_{zone}_{slug}_gm";
        string scrollId = $"npc_{zone}_{slug}_scrolls";
        string gmDialogId = $"dlg_{zone}_{slug}_gm";
        string scrollDialogId = $"dlg_{zone}_{slug}_scrolls";
        string infoId = gmDialogId + "_training";
        string thanksId = gmDialogId + "_thanks";

        (float gx, float gz) = GuildHallRing(cls, 18f);
        (float sx, float sz) = GuildHallRing(cls, 21.5f);
        sx += 0.8f;

        QuestDef quest;
        if (customQuest != null)
        {
            quest = customQuest;
            quest.GiverNpcId = gmId;
            if (string.IsNullOrEmpty(quest.Id)) quest.Id = $"quest_{zone}_{slug}_starter";
        }
        else
        {
            quest = new QuestDef
            {
                Id = $"quest_{zone}_{slug}_starter",
                Title = spec.Title,
                GiverNpcId = gmId,
                Summary = spec.Summary,
                XpReward = spec.XpReward,
                CoinRewardCopper = spec.CoinCopper,
                Steps = { new QuestStepDef { Kind = QuestStepKind.KillMob, TargetId = spec.KillMobId, Count = Math.Max(1, spec.KillCount), Description = $"Defeat {Math.Max(1, spec.KillCount)} {MobName(spec.KillMobId)}." } },
            };
            quest.ItemRewards.AddRange(spec.ItemRewards);
        }
        Zone.Quests.Add(quest);

        var gm = new NpcDef
        {
            Id = gmId,
            Name = gmName,
            Kind = NpcKind.GuildMaster,
            Level = 61,
            MaxHp = 2000000,
            DamageMin = 100,
            DamageMax = 300,
            ModelCode = modelCode,
            HeightFeet = heightFeet,
            IsAttackable = false,
            DialogId = gmDialogId,
            QuestIds = { quest.Id },
            IsGuildMaster = true,
            GuildClass = cls,
            OffsetX = gx,
            OffsetZ = gz,
            Notes = $"{display} guild master of {guildHallName}.",
        };
        Zone.Npcs.Add(gm);

        AddDialog(gmDialogId,
            $"Well met, traveler. I am {gmName}, guild master of the {display} of {Zone.ZoneName}. Do you seek training, or will you take up a task for the guild?",
            Opt("I seek training.", infoId),
            Opt($"I will help: {quest.Title}", gmDialogId, DialogAction.AcceptQuest, quest.Id),
            Opt($"I have finished: {quest.Title}", thanksId, DialogAction.CompleteQuest, quest.Id),
            Opt("Farewell.", "", DialogAction.End));
        AddDialog(infoId,
            $"Train your {display.ToLowerInvariant()} skills here as you grow. When you are ready to prove yourself, ask me about work for the guild.",
            Opt("Farewell.", "", DialogAction.End));
        AddDialog(thanksId,
            $"Well done. The guild thanks you for your service. Take your reward and continue to grow strong.",
            Opt("Farewell.", "", DialogAction.End));

        var scrollMerchant = new NpcDef
        {
            Id = scrollId,
            Name = $"{ClassicZoneContentDatabase.ClassDisplayName(cls)} Scroll Merchant",
            Kind = NpcKind.Merchant,
            Level = 40,
            MaxHp = 5000,
            ModelCode = modelCode,
            HeightFeet = heightFeet,
            IsAttackable = false,
            DialogId = scrollDialogId,
            SellsSpells = cls,
            OffsetX = sx,
            OffsetZ = sz,
            Notes = $"Sells {ClassicZoneContentDatabase.ClassDisplayName(cls)} spell scrolls and tomes in {guildHallName}. Levels above 20 must be purchased.",
        };
        Zone.Npcs.Add(scrollMerchant);

        AddDialog(scrollDialogId,
            $"Scrolls and tomes of the {display} are sold here. Training beyond level twenty must be purchased with coin.",
            Opt("Show me your scrolls and tomes.", "", DialogAction.OpenVendor),
            Opt("Farewell.", "", DialogAction.End));

        Zone.GuildHalls.Add(new GuildHallDef
        {
            ZoneCode = zone,
            CityName = Zone.ZoneName,
            RaceName = raceName,
            ClassName = cls,
            GuildHallName = guildHallName,
            GuildMasterNpcId = gmId,
            OffsetX = gx,
            OffsetZ = gz,
        });
        return gm;
    }

    public NpcDef AddQuestGiver(string slug, string name, string raceName, string modelCode, float heightFeet,
        float offsetX, float offsetZ, params QuestSpec[] quests)
    {
        string zone = Zone.ZoneCode;
        string npcId = $"npc_{zone}_{slug}";
        string dialogId = $"dlg_{zone}_{slug}";
        var npc = new NpcDef
        {
            Id = npcId,
            Name = name,
            Kind = NpcKind.QuestNpc,
            Level = 61,
            MaxHp = 1000000,
            ModelCode = modelCode,
            HeightFeet = heightFeet,
            IsAttackable = false,
            DialogId = dialogId,
            OffsetX = offsetX,
            OffsetZ = offsetZ,
            Notes = $"{raceName} quest NPC.",
        };
        Zone.Npcs.Add(npc);

        var options = new List<DialogOptionDef>();
        for (int i = 0; i < quests.Length; i++)
        {
            QuestSpec spec = quests[i];
            string questId = string.IsNullOrWhiteSpace(spec.Id) ? $"quest_{zone}_{slug}_{i + 1}" : spec.Id;
            var quest = new QuestDef
            {
                Id = questId,
                Title = spec.Title,
                GiverNpcId = npcId,
                Summary = spec.Summary,
                XpReward = spec.XpReward,
                CoinRewardCopper = spec.CoinCopper,
                Steps = { new QuestStepDef { Kind = QuestStepKind.KillMob, TargetId = spec.KillMobId, Count = Math.Max(1, spec.KillCount), Description = $"Defeat {Math.Max(1, spec.KillCount)} {MobName(spec.KillMobId)}." } },
            };
            quest.ItemRewards.AddRange(spec.ItemRewards);
            Zone.Quests.Add(quest);
            npc.QuestIds.Add(questId);
            string thanksId = $"{dialogId}_thanks_{i + 1}";
            options.Add(Opt($"I will help: {spec.Title}", dialogId, DialogAction.AcceptQuest, questId));
            options.Add(Opt($"I have finished: {spec.Title}", thanksId, DialogAction.CompleteQuest, questId));
            AddDialog(thanksId,
                "Good work. The forest is safer because of you. Take this reward and speak with me again if you wish to help further.",
                Opt("Farewell.", "", DialogAction.End));
        }
        options.Add(Opt("Farewell.", "", DialogAction.End));
        AddDialog(dialogId,
            $"Hail, {raceName}. I am {name}. The wilds around {Zone.ZoneName} are dangerous, and I have work for a capable adventurer. Will you help?",
            options.ToArray());
        return npc;
    }

    public NpcDef AddGuard(string slug, string name, string modelCode, float heightFeet, float offsetX, float offsetZ, string directions)
    {
        string zone = Zone.ZoneCode;
        string npcId = $"npc_{zone}_{slug}";
        string dialogId = $"dlg_{zone}_{slug}";
        string dirsId = dialogId + "_directions";
        var guard = new NpcDef
        {
            Id = npcId,
            Name = name,
            Kind = NpcKind.Guard,
            Level = 50,
            MaxHp = 12000,
            DamageMin = 30,
            DamageMax = 70,
            ModelCode = modelCode,
            HeightFeet = heightFeet,
            IsAttackable = false,
            AggroRangeMeters = 0f,
            DialogId = dialogId,
            OffsetX = offsetX,
            OffsetZ = offsetZ,
            Notes = "City guard.",
        };
        Zone.Npcs.Add(guard);
        AddDialog(dialogId,
            $"Hail, traveler. Keep your weapon sheathed inside {Zone.ZoneName} and mind the laws of the city.",
            Opt("Where do the zone lines lead?", dirsId),
            Opt("Farewell.", "", DialogAction.End));
        AddDialog(dirsId, directions, Opt("Farewell.", "", DialogAction.End));
        return guard;
    }

    public NpcDef AddCityMerchant(string slug, string name, string modelCode, float heightFeet, float offsetX, float offsetZ,
        string intro, params string[] itemIds)
    {
        string zone = Zone.ZoneCode;
        string npcId = $"npc_{zone}_{slug}";
        string dialogId = $"dlg_{zone}_{slug}";
        var merchant = new NpcDef
        {
            Id = npcId,
            Name = name,
            Kind = NpcKind.Merchant,
            Level = 40,
            MaxHp = 4000,
            ModelCode = modelCode,
            HeightFeet = heightFeet,
            IsAttackable = false,
            DialogId = dialogId,
            OffsetX = offsetX,
            OffsetZ = offsetZ,
            Notes = "City merchant.",
        };
        merchant.SellsItems.AddRange(itemIds);
        Zone.Npcs.Add(merchant);
        if (itemIds.Length > 0)
        {
            AddDialog(dialogId, intro,
                Opt("Show me your wares.", "", DialogAction.OpenVendor),
                Opt("Farewell.", "", DialogAction.End));
        }
        else
        {
            AddDialog(dialogId, intro, Opt("Farewell.", "", DialogAction.End));
        }
        return merchant;
    }

    public NpcDef AddMob(NpcDef mob)
    {
        Zone.Npcs.Add(mob);
        return mob;
    }

    public NpcDef Mob(string id, string name, int level, int maxHp, int dmgMin, int dmgMax, string modelCode, float heightFeet,
        float x, float z, int xp, int coin, bool attackable = true, float aggro = 10f, string? roamPathId = null, string notes = "")
    {
        var npc = new NpcDef
        {
            Id = id,
            Name = name,
            Kind = NpcKind.Mob,
            Level = level,
            MaxHp = maxHp,
            DamageMin = dmgMin,
            DamageMax = dmgMax,
            ModelCode = modelCode,
            HeightFeet = heightFeet,
            IsAttackable = attackable,
            AggroRangeMeters = aggro,
            XpReward = xp,
            CoinRewardCopper = coin,
            RoamPathId = roamPathId,
            OffsetX = x,
            OffsetZ = z,
            RespawnSeconds = 45f,
            Notes = notes,
        };
        Zone.Npcs.Add(npc);
        return npc;
    }

    public RoamPathDef AddRoam(string id, float speed, RoamLoopMode mode, params (float X, float Z, float Wait)[] points)
    {
        var path = new RoamPathDef { Id = id, SpeedMetersPerSecond = speed, LoopMode = mode };
        foreach ((float x, float z, float wait) in points)
            path.Points.Add(new PathPointDef { OffsetX = x, OffsetZ = z, WaitSeconds = wait });
        Zone.RoamPaths.Add(path);
        return path;
    }

    public ZoneLineDef AddZoneLine(string toZone, float x, float z, float radius, float destX, float destZ, float destYaw, string note)
    {
        string id = $"line_{Zone.ZoneCode}_to_{toZone}";
        int dup = 2;
        while (Zone.ZoneLines.Exists(l => l.Id == id)) id = $"line_{Zone.ZoneCode}_to_{toZone}_{dup++}";
        var line = new ZoneLineDef
        {
            Id = id,
            FromZone = Zone.ZoneCode,
            ToZone = toZone,
            ToZoneName = ClassicZoneContentDatabase.ZoneDisplayName(toZone),
            OffsetX = x,
            OffsetZ = z,
            RadiusMeters = radius,
            DestinationOffsetX = destX,
            DestinationOffsetZ = destZ,
            DestinationYawRadians = destYaw,
            Note = note,
        };
        Zone.ZoneLines.Add(line);
        return line;
    }

    public void SetNpcEq(string npcId, float eqX, float eqY, float eqZ)
    {
        NpcDef? npc = Zone.FindNpc(npcId);
        if (npc == null) return;
        npc.HasEqCoords = true;
        npc.EqX = eqX;
        npc.EqY = eqY;
        npc.EqZ = eqZ;
    }

    public void SetGuildHallEq(string className, float eqX, float eqY, float eqZ)
    {
        string cls = ClassicZoneContentDatabase.NormalizeClass(className);
        foreach (GuildHallDef hall in Zone.GuildHalls)
        {
            if (!string.Equals(hall.ClassName, cls, StringComparison.OrdinalIgnoreCase)) continue;
            hall.HasEqCoords = true;
            hall.EqX = eqX;
            hall.EqY = eqY;
            hall.EqZ = eqZ;
            return;
        }
    }

    public void SetRoamAnchorEq(string pathId, float eqX, float eqY, float eqZ)
    {
        RoamPathDef? path = Zone.FindRoamPath(pathId);
        if (path == null) return;
        path.HasEqCoords = true;
        path.EqX = eqX;
        path.EqY = eqY;
        path.EqZ = eqZ;
    }

    public void SetZoneLineEq(string toZone, float eqX, float eqY, float eqZ)
    {
        foreach (ZoneLineDef line in Zone.ZoneLines)
        {
            if (!string.Equals(line.ToZone, toZone, StringComparison.OrdinalIgnoreCase)) continue;
            line.HasEqCoords = true;
            line.EqX = eqX;
            line.EqY = eqY;
            line.EqZ = eqZ;
            return;
        }
    }

    private string MobName(string mobId)
    {
        foreach (NpcDef n in Zone.Npcs)
            if (string.Equals(n.Id, mobId, StringComparison.OrdinalIgnoreCase)) return n.Name;
        return mobId.Replace('_', ' ');
    }
}

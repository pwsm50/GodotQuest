using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Content;

/// <summary>Headless validation of the classic zone data and ContentRuntime state machine.</summary>
public static class ContentSelfCheck
{
    public static List<string> Run() => Run(out _);

    public static List<string> Run(out string summary)
    {
        var errors = new List<string>();
        summary = "";
        try
        {
            ValidateData(errors);
            ValidateRuntime(errors);
            errors.AddRange(CampCheck.Diagnostics.ModelSizeChecks.Rules());

            int npcCount = 0, dialogCount = 0, questCount = 0, roamCount = 0, hallCount = 0, mobCount = 0;
            foreach (ZoneContentDef zone in ClassicZoneContentDatabase.Zones.Values)
            {
                npcCount += zone.Npcs.Count;
                dialogCount += zone.Dialogs.Count;
                questCount += zone.Quests.Count;
                roamCount += zone.RoamPaths.Count;
                hallCount += zone.GuildHalls.Count;
                mobCount += zone.Npcs.Count(n => n.IsMob);
            }
            summary = $"zones={ClassicZoneContentDatabase.Zones.Count} npcs={npcCount} mobs={mobCount} guildHalls={hallCount} " +
                      $"dialogs={dialogCount} quests={questCount} roamPaths={roamCount} zoneLines={ClassicZoneContentDatabase.GetAllZoneLines().Count}";
        }
        catch (Exception ex)
        {
            errors.Add("exception: " + ex.GetType().Name + ": " + ex.Message);
        }
        return errors;
    }

    private static void ValidateData(List<string> errors)
    {
        string[] requiredZones =
        {
            "gfaydark", "felwithea", "felwitheb", "kaladima", "kaladimb", "akanon",
            "freportw", "freportn", "freporte", "qeynos2", "qeynos", "qrg", "halas", "rivervale",
            "neriakb", "neriakc", "grobb", "oggok", "erudnext", "erudnint", "paineel",
        };
        foreach (string code in requiredZones)
            if (!ClassicZoneContentDatabase.HasZone(code)) errors.Add($"missing required zone '{code}'");

        string[] races =
        {
            "Human", "Barbarian", "Erudite", "Wood Elf", "High Elf", "Dark Elf",
            "Half Elf", "Dwarf", "Troll", "Ogre", "Halfling", "Gnome",
        };
        foreach (string race in races)
        {
            bool found = ClassicZoneContentDatabase.Zones.Values.Any(z => z.GuildHalls.Any(h => string.Equals(h.RaceName, race, StringComparison.OrdinalIgnoreCase)));
            if (!found) errors.Add($"no guild hall found for race '{race}'");
        }

        ZoneContentDef? gfay = ClassicZoneContentDatabase.GetZone("gfaydark");
        if (gfay == null)
        {
            errors.Add("gfaydark zone content missing");
            return;
        }
        foreach (string cls in new[] { "WARRIOR", "RANGER", "DRUID", "BARD", "ROGUE" })
        {
            GuildHallDef? hall = ClassicZoneContentDatabase.GetGuildHall("gfaydark", cls);
            if (hall == null) { errors.Add($"gfaydark missing Wood Elf {cls} guild hall"); continue; }
            NpcDef? gm = gfay.FindNpc(hall.GuildMasterNpcId);
            if (gm == null) errors.Add($"gfaydark {cls} guild hall points to missing NPC '{hall.GuildMasterNpcId}'");
            else if (!gm.IsGuildMaster || !string.Equals(gm.GuildClass, cls, StringComparison.OrdinalIgnoreCase))
                errors.Add($"gfaydark {cls} guild hall NPC '{gm.Id}' is not a {cls} guild master");
        }

        foreach (ZoneContentDef zone in ClassicZoneContentDatabase.Zones.Values)
        {
            string z = zone.ZoneCode;
            if (zone.Npcs.Count == 0) errors.Add($"{z}: no NPCs");
            if (zone.Dialogs.Count == 0) errors.Add($"{z}: no dialogs");
            if (zone.Quests.Count == 0) errors.Add($"{z}: no quests");
            if (zone.GuildHalls.Count == 0) errors.Add($"{z}: no guild halls");
            if (!zone.Npcs.Any(n => n.IsMob)) errors.Add($"{z}: no attackable mobs");
            if (zone.ZoneLines.Count == 0) errors.Add($"{z}: no zone lines");
            if (!zone.Npcs.Any(n => n.Kind == NpcKind.Guard || n.Kind == NpcKind.Merchant)) errors.Add($"{z}: no guard or merchant NPC");

            CheckUnique(zone.Npcs.Select(n => n.Id), $"{z} NPC", errors);
            CheckUnique(zone.Dialogs.Select(d => d.Id), $"{z} dialog", errors);
            CheckUnique(zone.Quests.Select(q => q.Id), $"{z} quest", errors);
            CheckUnique(zone.RoamPaths.Select(p => p.Id), $"{z} roam path", errors);
            CheckUnique(zone.ZoneLines.Select(l => l.Id), $"{z} zone line", errors);

            foreach (NpcDef npc in zone.Npcs)
            {
                if (string.IsNullOrWhiteSpace(npc.Id)) errors.Add($"{z}: NPC with empty id");
                if (!string.IsNullOrWhiteSpace(npc.DialogId) && zone.FindDialogNode(npc.DialogId!) == null)
                    errors.Add($"{z}: NPC '{npc.Id}' dialog '{npc.DialogId}' not found");
                if (!string.IsNullOrEmpty(npc.RoamPathId))
                {
                    RoamPathDef? path = zone.FindRoamPath(npc.RoamPathId!);
                    if (path == null) errors.Add($"{z}: NPC '{npc.Id}' roam path '{npc.RoamPathId}' not found");
                    else if (path.Points.Count < 2) errors.Add($"{z}: roam path '{path.Id}' needs at least 2 points");
                }
                if (npc.IsMob && npc.MaxHp <= 0) errors.Add($"{z}: mob '{npc.Id}' has non-positive HP");
                foreach (string qid in npc.QuestIds)
                    if (zone.FindQuest(qid) == null) errors.Add($"{z}: NPC '{npc.Id}' references missing quest '{qid}'");
            }

            foreach (GuildHallDef hall in zone.GuildHalls)
            {
                NpcDef? gm = zone.FindNpc(hall.GuildMasterNpcId);
                if (gm == null) errors.Add($"{z}: guild hall '{hall.GuildHallName}' missing guild master '{hall.GuildMasterNpcId}'");
                else if (!gm.IsGuildMaster) errors.Add($"{z}: guild hall NPC '{gm.Id}' is not flagged IsGuildMaster");
                if (!zone.Npcs.Any(n => n.IsGuildMaster && string.Equals(n.GuildClass, hall.ClassName, StringComparison.OrdinalIgnoreCase)))
                    errors.Add($"{z}: no guild master for class {hall.ClassName}");
            }

            foreach (DialogNodeDef dialog in zone.Dialogs)
            {
                if (dialog.Options.Count == 0) errors.Add($"{z}: dialog '{dialog.Id}' has no options");
                foreach (DialogOptionDef opt in dialog.Options)
                {
                    if (!string.IsNullOrWhiteSpace(opt.NextNodeId) && zone.FindDialogNode(opt.NextNodeId) == null)
                        errors.Add($"{z}: dialog '{dialog.Id}' points to missing next node '{opt.NextNodeId}'");
                    if (opt.Action is DialogAction.AcceptQuest or DialogAction.CompleteQuest)
                    {
                        if (string.IsNullOrWhiteSpace(opt.QuestId)) errors.Add($"{z}: dialog '{dialog.Id}' option '{opt.Text}' has no quest id");
                        else if (zone.FindQuest(opt.QuestId) == null) errors.Add($"{z}: dialog '{dialog.Id}' references missing quest '{opt.QuestId}'");
                    }
                    if (string.IsNullOrWhiteSpace(opt.Text)) errors.Add($"{z}: dialog '{dialog.Id}' has an option with empty text");
                }
            }

            foreach (QuestDef quest in zone.Quests)
            {
                if (quest.XpReward <= 0) errors.Add($"{z}: quest '{quest.Id}' has no XP reward");
                if (quest.Steps.Count == 0) errors.Add($"{z}: quest '{quest.Id}' has no steps");
                NpcDef? giver = zone.FindNpc(quest.GiverNpcId);
                if (giver == null) errors.Add($"{z}: quest '{quest.Id}' giver '{quest.GiverNpcId}' not found");
                else if (!giver.QuestIds.Contains(quest.Id)) errors.Add($"{z}: quest '{quest.Id}' is not listed in giver '{giver.Id}'.QuestIds");
                foreach (QuestStepDef step in quest.Steps)
                {
                    if (step.Count < 1) errors.Add($"{z}: quest '{quest.Id}' step has count < 1");
                    if (step.Kind == QuestStepKind.KillMob)
                    {
                        NpcDef? mob = zone.FindNpc(step.TargetId);
                        if (mob == null) errors.Add($"{z}: quest '{quest.Id}' kill target '{step.TargetId}' not found");
                        else if (!mob.IsAttackable) errors.Add($"{z}: quest '{quest.Id}' kill target '{step.TargetId}' is not attackable");
                    }
                }
                bool hasAccept = zone.Dialogs.Any(d => d.Options.Any(o => o.Action == DialogAction.AcceptQuest && string.Equals(o.QuestId, quest.Id, StringComparison.OrdinalIgnoreCase)));
                bool hasComplete = zone.Dialogs.Any(d => d.Options.Any(o => o.Action == DialogAction.CompleteQuest && string.Equals(o.QuestId, quest.Id, StringComparison.OrdinalIgnoreCase)));
                if (!hasAccept) errors.Add($"{z}: quest '{quest.Id}' has no dialog option to accept it");
                if (!hasComplete) errors.Add($"{z}: quest '{quest.Id}' has no dialog option to complete it");
            }
        }

        var allLineIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (ZoneLineDef line in ClassicZoneContentDatabase.GetAllZoneLines())
        {
            if (!allLineIds.Add(line.Id)) errors.Add($"duplicate zone line id '{line.Id}'");
            if (!ClassicZoneContentDatabase.ZoneNames.ContainsKey(line.ToZone))
                errors.Add($"zone line '{line.Id}' points to unknown zone '{line.ToZone}'");
            if (line.RadiusMeters <= 0f) errors.Add($"zone line '{line.Id}' has non-positive radius");
            if (float.IsNaN(line.OffsetX) || float.IsNaN(line.OffsetZ) || MathF.Abs(line.OffsetX) > 500f || MathF.Abs(line.OffsetZ) > 500f)
                errors.Add($"zone line '{line.Id}' has an out-of-range offset");
        }
        if (!ClassicZoneContentDatabase.GetZoneLines("butcher").Any(l => string.Equals(l.ToZone, "gfaydark", StringComparison.OrdinalIgnoreCase)))
            errors.Add("reverse zone line Butcherblock -> gfaydark was not generated");
        ZoneLineDef? gfayLine = ClassicZoneContentDatabase.GetZone("gfaydark")?.ZoneLines.FirstOrDefault(l => l.ToZone == "crushbone");
        if (gfayLine == null) errors.Add("gfaydark -> crushbone zone line missing");
    }

    private static void CheckUnique(IEnumerable<string> ids, string label, List<string> errors)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string id in ids)
            if (!seen.Add(id)) errors.Add($"duplicate {label} id '{id}'");
    }

    private static void ValidateRuntime(List<string> errors)
    {
        ZoneContentDef? gfay = ClassicZoneContentDatabase.GetZone("gfaydark");
        if (gfay == null) return;

        // Roaming: an orc pawn roamer must move along its path.
        var rt = new ContentRuntime(gfay, 0f, 0f, (x, z, hint) => 0f);
        SpawnedNpc? pawn = rt.FindNpc("mob_gfay_orc_pawn");
        if (pawn == null) errors.Add("gfaydark orc pawn spawn missing");
        else
        {
            float sx = pawn.WorldX, sz = pawn.WorldZ;
            for (int i = 0; i < 24; i++) rt.Tick(0.25f);
            float moved = MathF.Sqrt((pawn.WorldX - sx) * (pawn.WorldX - sx) + (pawn.WorldZ - sz) * (pawn.WorldZ - sz));
            if (moved < 0.2f) errors.Add($"roaming orc pawn did not move (moved {moved:0.00} m)");
        }

        // Dialog filtering + quest accept/progress/turn-in on the researched Orc Hatchets quest.
        QuestDef? hatchets = gfay.FindQuest("quest_gfay_orc_hatchets");
        if (hatchets == null) errors.Add("quest_gfay_orc_hatchets missing");
        else
        {
            var qrt = new ContentRuntime(gfay);
            IReadOnlyList<DialogOptionView>? options = qrt.StartDialog(hatchets.GiverNpcId);
            if (options == null) errors.Add($"could not start dialog with quest giver '{hatchets.GiverNpcId}'");
            else
            {
                if (!options.Any(o => o.Action == DialogAction.AcceptQuest && o.QuestId == hatchets.Id))
                    errors.Add("AcceptQuest option missing for " + hatchets.Id);
                if (options.Any(o => o.Action == DialogAction.CompleteQuest && o.QuestId == hatchets.Id))
                    errors.Add("CompleteQuest option visible before quest is ready");

                int acceptIndex = FindOption(options, DialogAction.AcceptQuest, hatchets.Id);
                if (acceptIndex < 0 || !qrt.ChooseDialogOption(acceptIndex))
                    errors.Add("ChooseDialogOption(AcceptQuest) failed");
                else
                {
                    if (!qrt.Quests.IsActive(hatchets.Id)) errors.Add("quest not active after accepting");
                    IReadOnlyList<DialogOptionView> afterAccept = qrt.DialogOptions;
                    if (afterAccept.Any(o => o.Action == DialogAction.AcceptQuest && o.QuestId == hatchets.Id))
                        errors.Add("AcceptQuest option still visible after accepting");

                    QuestStepDef? killStep = hatchets.Steps.FirstOrDefault(s => s.Kind == QuestStepKind.KillMob);
                    if (killStep == null) errors.Add("Orc Hatchets quest has no KillMob step");
                    else
                    {
                        if (qrt.DialogOptions.Any(o => o.Action == DialogAction.CompleteQuest && o.QuestId == hatchets.Id))
                            errors.Add("CompleteQuest option visible before kills");
                        qrt.NotifyNpcKilled(killStep.TargetId, "self-test", killStep.Count);
                        int completeIndex = FindOption(qrt.DialogOptions, DialogAction.CompleteQuest, hatchets.Id);
                        if (completeIndex < 0) errors.Add("CompleteQuest option not visible after quest objectives are complete");
                        else
                        {
                            QuestEntry? entry = qrt.Quests.GetEntry(hatchets.Id);
                            if (entry == null || !entry.ReadyToTurnIn) errors.Add("quest entry not marked ready to turn in");
                            bool ok = qrt.ChooseDialogOption(completeIndex);
                            if (!ok) errors.Add("ChooseDialogOption(CompleteQuest) failed");
                            if (qrt.Quests.IsActive(hatchets.Id)) errors.Add("quest still active after turn-in");
                            if (!qrt.Quests.IsCompleted(hatchets.Id)) errors.Add("quest not recorded as completed");
                        }
                    }
                }
            }
        }

        // Dialog end option closes the window.
        var drt = new ContentRuntime(gfay);
        drt.StartDialog("npc_gfaydark_guard_brookrock");
        int endIndex = FindOption(drt.DialogOptions, DialogAction.End, "");
        if (endIndex < 0 || !drt.ChooseDialogOption(endIndex) || drt.InDialog)
            errors.Add("End dialog option did not close the dialog");

        // Zone line detection and 3 second cooldown.
        ZoneLineDef? line = gfay.ZoneLines.FirstOrDefault();
        if (line == null) errors.Add("gfaydark has no zone line to test");
        else
        {
            var zrt = new ContentRuntime(gfay);
            ZoneLineDef? first = zrt.CheckZoneLines(line.OffsetX, line.OffsetZ);
            if (first == null || first.Id != line.Id) errors.Add("zone line did not fire at its offset");
            ZoneLineDef? blocked = zrt.CheckZoneLines(line.OffsetX, line.OffsetZ);
            if (blocked != null) errors.Add("zone line fired twice inside the 3 second cooldown");
            for (int i = 0; i < 8; i++) zrt.Tick(0.5f);
            ZoneLineDef? again = zrt.CheckZoneLines(line.OffsetX, line.OffsetZ);
            if (again == null) errors.Add("zone line did not fire again after cooldown");
        }
    }

    private static int FindOption(IReadOnlyList<DialogOptionView> options, DialogAction action, string questId)
    {
        for (int i = 0; i < options.Count; i++)
            if (options[i].Action == action && string.Equals(options[i].QuestId, questId, StringComparison.OrdinalIgnoreCase)) return i;
        return -1;
    }
}

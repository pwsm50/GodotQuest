# drachnidhive · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i01142) · [a drachnid egg sac](#i01145) · [Drithnak the Exiled](#i01141) · [Trap Adds](#i01143) · [Trap Snare](#i01144)

## I01142

**** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/drachnidhive/354017.lua)

NPC candidates 354017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell eq.ChooseRandom(7741,7743), NPC.ID |
| event\_cast · - | — | depop\_with\_timer |

## I01145

**a drachnid egg sac** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/drachnidhive/a_drachnid_egg_sac.lua)

NPC candidates 354109

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "explode", 20 \* 1000 |
| event\_timer · - | — | spawn2 an\_enraged\_hatchling · 354110, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · - | — | depop |

## I01141

**Drithnak the Exiled** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/drachnidhive/%2523Drithnak_the_Exiled.lua)

NPC candidates 354066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "eggs", eq.ChooseRandom(45,65) \* 1000 • set\_timer "OOBcheck", 6 \* 1000 • set\_timer "agro", 6 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "eggs" • stop\_timer "OOBcheck" • stop\_timer "aggro" |
| event\_timer · 14 | e.timer == "OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 14>16 | e.timer == "OOBcheck" → NPC.X \< 1073 or NPC.Y \>424 | [L22 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/drachnidhive/%2523Drithnak_the_Exiled.lua#L22) Drithnak, confines, quarters, retreats, fleeing, battle • depop\_all 354109 • depop\_all 354110 • SetHP NPC.MaxHP |
| event\_timer · 14>23 | e.timer == "OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| event\_timer · 26 | e.timer == "eggs" | [L30 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/drachnidhive/%2523Drithnak_the_Exiled.lua#L30) tremble, begins, clutch, ground, throat • spawn2 a\_drachnid\_egg\_sac · 354109, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_drachnid\_egg\_sac · 354109, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z+5, NPC.Heading • spawn2 a\_drachnid\_egg\_sac · 354109, 0, 0, NPC.X+7, NPC.Y-7, NPC.Z+5, NPC.Heading |
| event\_timer · 31>34 | e.timer == "aggro" → npc.valid and (npc.NPCTypeID == 354110) | AddToHateList NPC.HateRandom, 1 |

## I01143

**Trap Adds** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/drachnidhive/Trap_Adds.lua)

NPC candidates 354037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 a\_hungry\_spiderling · 354113, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z+5, NPC.Heading • spawn2 a\_hungry\_spiderling · 354113, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_hungry\_spiderling · 354113, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z+5, NPC.Heading • depop\_with\_timer |

## I01144

**Trap Snare** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/drachnidhive/Trap_Snare.lua)

NPC candidates 354019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 7740, 0 |
| event\_cast · - | — | depop\_with\_timer |


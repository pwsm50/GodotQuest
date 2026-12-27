# global · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a boat](#t01429) · [A Mystic Voice](#t01425) · [a row boat](#t01430) · [guardresist](#t01431) · [Nexus Scion](#t01426) · [Priest of Discord](#t01427) · [script init](#t01432) · [SumMageMultiElement](#t01428)

## T01429

**a boat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/a_boat.lua)

NPC candidates 4058, 38068, 51053, 69063, 70030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | stop\_timer "respawn" |
| event\_signal · - | — | set\_timer "checkuse", 60 |
| event\_timer · 11>12 | e.timer == "checkuse" → not NPC.Target | stop\_timer "checkuse" • set\_timer "respawn", 3600000 |
| event\_timer · 18 | e.timer == "respawn" | depop\_with\_timer |

## T01425

**A Mystic Voice** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/A_Mystic_Voice.lua)

NPC candidates 13114, 38163, 54301, 86153, 118165

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/A_Mystic_Voice.lua#L3) Luclin, Spires, gathering, minutes, active, become, portal · directions |
| event\_signal · 5 | e.signal == 2 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/A_Mystic_Voice.lua#L6) reminder, minutes, active, become, portal |
| event\_signal · 8 | e.signal == 3 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/A_Mystic_Voice.lua#L9) Two, Spires, teleportation, prepared, minutes, circle, inside |
| event\_signal · 11 | e.signal == 4 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/A_Mystic_Voice.lua#L12) Spires, teleportation, prepared, circle, inside, minute |
| event\_signal · 14 | e.signal == 5 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/A_Mystic_Voice.lua#L15) Luclin, Spires, active, become, circle, inside, person |

## T01430

**a row boat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/a_row_boat.lua)

NPC candidates 4059, 37064, 98102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | stop\_timer "respawn" |
| event\_signal · - | — | set\_timer "checkuse", 60 |
| event\_timer · 11>12 | e.timer == "checkuse" → not NPC.Target | stop\_timer "checkuse" • set\_timer "respawn", 3600 |
| event\_timer · 17 | e.timer == "respawn" | depop |

## T01431

**guardresist** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/encounters/guardresist.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_encounter\_load · - | — | register\_npc\_event "guardresist" Event.spawn GuardSpawn GuardResistSpawn |

## T01426

**Nexus Scion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Nexus_Scion.lua)

NPC candidates 13060, 38065, 54177, 86098, 118086

**Inputs** · hail / journey to Luclin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Nexus_Scion.lua#L3) \[journey to Luclin\] · Luclin, concentrate, journey, portal, chat, open · directions, greeting · variable |
| event\_say · 4 | e.message:findi("journey to Luclin") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Nexus_Scion.lua#L5) Spires, Luclin, another, destroy, caught, circle, inside · request, hunt, directions, standing · variable • SummonCursorItem Spire Stone #19720 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01427

**Priest of Discord** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Priest_of_Discord.lua)

NPC candidates 2034, 10132, 19116, 24103, 29085, 41096, 49015, 52046, 54063, 55158, 60049, 61071, 202340

**Inputs** · Hail / tome / read

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Priest_of_Discord.lua#L3) \[Tome of Order and Discord\] · Order, Discord, Tome, Order's, restraints, confining, require, seeking, child · request, greeting, question · variable |
| event\_say · 4 | e.message:findi("tome") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Priest_of_Discord.lua#L5) \[like to read\] · Tome, Order, Discord, Tribunal, author's, warnings, pitiful, seventh, become · question |
| event\_say · 6 | e.message:findi("read") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Priest_of_Discord.lua#L7) Simply, Order, released, chains, return · request • SetPVP false • SummonCursorItem Tome of Order and Discord #18700 |
| event\_trade · 15 | Tome of Order and Discord #18700 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/Priest_of_Discord.lua#L16) Discord, Order, Remember, opportunities, protection, turning, welcome, harmed · greeting • SetPVP true |

## T01432

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "guardresist" |

## T01428

**SumMageMultiElement** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/global/SumMageMultiElement.lua)

NPC candidates 598

See the source for control flow or shared behavior.


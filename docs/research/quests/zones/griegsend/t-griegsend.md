# Grieg's End · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Grieg Veneficus](#t01458) · [IanitorGovernor](#t01459) · [Prast Ianitor](#t01460) · [script init](#t01462) · [traps](#t01461)

## T01458

**Grieg Veneficus** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/griegsend/%23Grieg_Veneficus.lua)

NPC candidates 163156

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Grieg\_Veneficus · 163389, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T01459

**IanitorGovernor** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/griegsend/IanitorGovernor.lua)

NPC candidates 163350

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckSpawns · 11>20 | npcList → numSpawns == 3 | DepopSpawns DepopSpawns • set\_timer "repop", 3000 |
| DepopSpawns · 31>36 | npcList → npc.valid and npc.NPCTypeID == INVIS\_IANITOR | Depop true |
| event\_signal · 44 | e.signal == 1 | CheckSpawns CheckSpawns |
| event\_timer · 50 | e.timer == "repop" | stop\_timer "repop" |

## T01460

**Prast Ianitor** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/griegsend/Prast_Ianitor.lua)

NPC candidates 163086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal IanitorGovernor · 163350, 1 |

## T01462

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/griegsend/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "traps" |

## T01461

**traps** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/griegsend/encounters/traps.lua)

NPC candidates 163002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrapCombatEvent · 95>99 | e.joined → EMOTE\_TRAP\_TYPES\[typeId\] | depop\_with\_timer |
| TrapCombatEvent · 95>103 | e.joined → typeId == FAKE\_SENDING | [L104 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/griegsend/encounters/traps.lua#L104) tries, form • depop\_with\_timer |
| TrapCombatEvent · 95>103>105 | e.joined → typeId == FAKE\_SENDING → math.random(100) \> 25 | [L106 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/griegsend/encounters/traps.lua#L106) reality, pierce, unable, veil |
| TrapCombatEvent · 95>112 | e.joined → TYPES\[typeId\] and TYPES\[typeId\]\[1\] and SPAWN\_CHANCE\[typeId\] and SPAWN\_CHANCE\[typeId\]\[1\] | spawn2 spawnType, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 900000, npc |
| TrapCombatEvent · 95 | e.joined | depop\_with\_timer |
| TimerEvent · 148 | e.timer == "depop" | depop\_with\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat FAKE\_SENDING TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat typeId TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat typeId TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.timer typeId TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat typeId MobCombatEvent |


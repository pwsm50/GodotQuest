# Plane of Fire · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Essence of Fire](#t02891) · [Fennin](#t02892) · [script init](#t02894) · [SnareImmunity](#t02893)

## T02891

**Essence of Fire** · say, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/Essence_of_Fire.lua)

NPC candidates 217454

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 58 | e.timer == "depop" | depop |
| event\_say · 65>67 | ClientCanFlag(player) and e.message:findi("hail") → not player:HasItem(29147) and not player:HasItem(29165) | SummonCursorItem Globe of Dancing Flame #29147 |
| event\_say · 65>72 | ClientCanFlag(player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## T02892

**Fennin** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua)

NPC candidates 217050, 217068, 217417, 217418, 217419, 217421, 217420, 217422, 217425, 217426, 217453, 217427, 217432, 217433, 217429, 217428, 217440

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L124 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L124) Guardian, Doomfire, Feel, Test, yourselves, collapses, against, booming, mortals |
| file · - | — | [L125 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L125) Four, Rexanous, Azobian, Hebabbilys, Javonn, cacophany, intruders, powerful, destroy, enraged · hunt, conflict |
| file · - | — | [L126 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L126) Suddenly, Prepare, Council, Fire, defeated, burning, endless, intrude, visions |
| file · - | — | [L127 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L127) Prepare, Doomfire, destructions, creature, maddened, booming, burning |
| SpawnPhase · - | — | spawn2 typ, 0, 0, l\[2\], l\[1\], l\[3\], l\[4\]\*0.7 |
| SpawnPhase · - | — | [L159 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L159) variable |
| SpawnPhase · 161 | phase == 4 | ToggleElites ToggleElites true |
| GuardianCombat · 167 | e.joined | [L168 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L168) Guardian, Doomfire, reverbrates, throughout, landscape, scorched, echoing · conflict |
| GuardianDeathComplete · - | — | SpawnPhase SpawnPhase phase |
| GuardianDeathComplete · - | — | signal A\_booming · CONTROLLER\_TYPE, 1 |
| ControllerSignal · 179 | e.signal == 1 | set\_timer "fail", 17500000 |
| ControllerSignal · 182 | e.signal == 2 | stop\_timer "fail" • ToggleElites ToggleElites false |
| ControllerTimer · 191 | e.timer == "fail" | [L194 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L194) Doomfire, creatures, booming, shouts, match, voice • stop\_timer e.timer • depop\_all typ • depop\_all FENNIN\_TYPE • ToggleElites ToggleElites false |
| TrashDeathComplete · - | — | SpawnPhase SpawnPhase phase |
| FenninDeathComplete · - | — | signal A\_booming · CONTROLLER\_TYPE, 2 |
| FenninDeathComplete · - | — | spawn2 Essence\_of\_Fire · PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| FenninDeathComplete · - | — | signal Essence\_of\_Fire · PROJECTION\_TYPE, e.killer.ID |
| FenninDeathComplete · - | — | [L221 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/Fennin.lua#L221) Loud, Doomfire, Fennin, Tyrant, Fire, hopelessness, adventurers, throughout, creatures, burning |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.combat GUARDIAN\_TYPE GuardianCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete GUARDIAN\_TYPE GuardianDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete REAVER\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete HEALER\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete MAGUS\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete DARKFIEND\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete CHAOSFIEND\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete RAGEFIEND\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete AZOBIAN\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete JAVONN\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete HEBAB\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete REAX\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete KIRTRA\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete TRAXOM\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete CRATO\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete PROLLAZ\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fennin" Event.death\_complete FENNIN\_TYPE FenninDeathComplete |

## T02894

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Fennin" |
| file · - | — | load\_encounter "SnareImmunity" |

## T02893

**SnareImmunity** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pofire/encounters/SnareImmunity.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_encounter\_load · - | — | register\_npc\_event "SnareImmunity" Event.spawn id SpawnEvent |


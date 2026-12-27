# Plane of Innovation · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Behemoth](#t02904) · [Chronographer Muon](#t02895) · [EnduranceRoom](#t02905) · [Giwin Mirakon](#t02896) · [Giwin Mirakon](#t02898) · [JunkBeast](#t02906) · [Loreseeker Maelin](#t02899) · [Manaetic Prototype IX](#t02900) · [Manaetic Prototype X](#t02901) · [Manaetic Prototype XI](#t02902) · [Nitram Anizok](#t02903) · [player](#t02907) · [script init](#t02908) · [Xanamech Nezmirthafen](#t02897)

## T02904

**Behemoth** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/Behemoth.lua)

NPC candidates 206197, 206046, 206001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSpawn · - | — | set\_timer "wave", WAVE\_TIME |
| ControllerSpawn · - | — | set\_timer "wake", WAKE\_TIME |
| ControllerTimer · 76 | e.timer == "wave" | SpawnWave SpawnWave |
| ControllerTimer · 78>82 | e.timer == "wake" and not woken → behe and behe.valid | set\_timer "depop", 1200000, behe • set\_timer "boundscheck", 2000, behe |
| ControllerSignal · 115 | e.signal == 1 | set\_timer "wake", WAKE\_TIME |
| SpawnWave · - | — | spawn2 a\_clockwork\_device · CLOCKWORK\_DEVICE\_TYPE, grid, 0, t\[loc\].x, t\[loc\].y, 75, 0 |
| BehemothTimer · 148>149 | e.timer == "boundscheck" → NPC.X \> 1215 or NPC.X \< 1033 or NPC.Y \> 120 or NPC.Y \< -120 | CastSpell 3230, NPC.ID |
| BehemothTimer · 153 | e.timer == "depop" | depop\_with\_timer |
| BehemothDeathComplete · - | — | spawn2 #Giwin\_Mirakon · GIWIN\_FLAGGER\_TYPE, 0, 0, 1013, 0, 2.1, 193 |
| BehemothDeathComplete · - | — | signal #Giwin\_Mirakon · GIWIN\_FLAGGER\_TYPE, e.killer.ID |
| BlowUp · - | — | CastSpell 2321, NPC.ID |
| BlowUp · - | — | set\_timer "depop", 100 |
| BlowUp · - | — | signal Weapon\_Event\_Master · CONTROLLER\_TYPE, 1 |
| DeviceWaypointArrive · 172 | NPC.X \> 1069 and NPC.X \< 1176 and NPC.Y \< 38 and NPC.Y \> -39 and (NPC.Y \> 30 or NPC.Y \< -30) | set\_timer "boom", 2000 |
| DeviceTimer · 181 | e.timer == "boom" | stop\_timer "boom" • BlowUp BlowUp e |
| DeviceTimer · 188 | e.timer == "depop" | depop |
| DeviceCombat · 194 | not e.joined and exploders\[NPC.ID\] | BlowUp BlowUp e |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · 213 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(CONTROLLER\_TYPE) | depop\_with\_timer CONTROLLER\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.spawn BEHEMOTH\_TYPE BehemothSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.combat BEHEMOTH\_TYPE BehemothCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.timer BEHEMOTH\_TYPE BehemothTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.death\_complete BEHEMOTH\_TYPE BehemothDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.timer CLOCKWORK\_DEVICE\_TYPE DeviceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.combat CLOCKWORK\_DEVICE\_TYPE DeviceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.death CLOCKWORK\_DEVICE\_TYPE DeviceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.waypoint\_arrive CLOCKWORK\_DEVICE\_TYPE DeviceWaypointArrive |

## T02895

**Chronographer Muon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Chronographer_Muon.lua)

NPC candidates 206044

**Inputs** · hail / yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 26>28 | qglobals.zebuxoruk == "2" and HasItemInvOnly(player, 29165) → e.message:findi("hail") | [L29 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Chronographer_Muon.lua#L29) Chronographer, Muon, Acquisition, transported, completed, chamber, power, tells · question |
| event\_say · 26>31 | qglobals.zebuxoruk == "2" and HasItemInvOnly(player, 29165) → e.message:findi("yes") | [L32 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Chronographer_Muon.lua#L32) Chronographer, Muon, Compliance, tells • MovePC 206, 291, -860, -1850, 64\*2 • unique\_spawn Loreseeker\_Maelin · MAELIN\_TYPE, 0, 0, 763, -837, -1887.122, 184 |
| event\_say · 36>38 | otherwise → e.message:findi("hail") | [L39 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Chronographer_Muon.lua#L39) Chronographer, Muon, Greeting, acknowledged, tells |

## T02905

**EnduranceRoom** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua)

NPC candidates 206094, 206045, 206204

**Inputs** · hail / comply to endurance testing / ready / quit

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSignal · 37 | e.signal == 1 or e.signal == 2 | set\_timer "room"..e.signal.."wave", 120000 • set\_timer "reset"..e.signal, 1800000 • stop\_timer "room"..e.signal.."check" |
| ControllerSignal · 47 | e.signal == 3 or e.signal == 4 | set\_timer "reset"..roomNum, 720000 |
| ControllerTimer · 55>63 | e.timer == "room1wave" or e.timer == "room2wave" → room\[r\].wave \< 8 | set\_timer e.timer, (math.random(0, 21) + 107) \* 1000 |
| ControllerTimer · 55>65 | e.timer == "room1wave" or e.timer == "room2wave" → otherwise | stop\_timer e.timer |
| ControllerTimer · 55 | e.timer == "room1wave" or e.timer == "room2wave" | SpawnWave SpawnWave r |
| ControllerTimer · 70 | e.timer == "reset1" or e.timer == "reset2" | stop\_timer e.timer • stop\_timer "room"..r.."wave" • set\_timer "room"..r.."check", 3000000 |
| ControllerTimer · 70>79 | e.timer == "reset1" or e.timer == "reset2" → room\[r\].kelrig and room\[r\].kelrig.valid | Depop |
| ControllerTimer · 90 | e.timer == "room1check" or e.timer == "room2check" | stop\_timer e.timer |
| ControllerTimer · 90>96 | e.timer == "room1check" or e.timer == "room2check" → not room\[r\].occupied and MobInTrial(r) | signal Endurance\_Listener · CONTROLLER\_TYPE, r |
| SpawnWave · 131 | spawnLocs\[i\] and WAVE\_SPAWN\_LOCS\[i\] | spawn2 typeId, 0, 0, WAVE\_SPAWN\_LOCS\[i\].x, WAVE\_SPAWN\_LOCS\[i\].y, z, 0 • MoveTo -290, -760, z2, -1, true |
| MobSpawn · - | — | set\_timer "depop", 720000 |
| MobTimer · 169 | e.timer == "depop" | depop |
| MobDeath · 207 | roomNum and room\[roomNum\].wave == 8 and room\[roomNum\].kills \> (TOTAL\_SPAWNS\_NUM - 15) and NPC.CleanName == "a manaetic device" | spawn2 #Assistant\_Kelrig · KELRIG\_TYPE, 0, 0, -196, -759, z, 192 • signal Endurance\_Listener · CONTROLLER\_TYPE, roomNum + 2 |
| MoveGroup · 224>228>229 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 238>244>246 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 254 | otherwise | MovePC zone, x, y, z, h\*2 |
| KaeonSay · 317 | e.message:findi("hail") | [L318 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L318) Salutations, capabilities, performance, monitoring, abilities, endurance · question |
| KaeonSay · 320 | e.message:findi("comply to endurance testing") | [L321 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L321) Excellent, maximum, testing, begin, ready, test · question |
| KaeonSay · 323 | e.message:findi("ready") | MobInTrial MobInTrial 1 • MobInTrial MobInTrial 2 |
| KaeonSay · 323>334 | e.message:findi("ready") → not room1available and not room2available | [L335 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L335) Sorry, currently, resetting, previous, testing |
| KaeonSay · 323>336 | e.message:findi("ready") → otherwise | [L344 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L344) Excellent, Assistant, Kelrig, instructions, further, shortly, testing, down • MoveCorpses MoveCorpses roomNum • MoveGroup MoveGroup 206, player:CastToClient(), 150, -274, -760, z, 0 • signal Endurance\_Listener · CONTROLLER\_TYPE, roomNum |
| KelrigSay · 361>362 | e.message:findi("hail") → not roomNum or room\[roomNum\].runs \< 2 | [L363 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L363) Interesting, sufficient, abilities, continue, testing, ready · question |
| KelrigSay · 361>364 | e.message:findi("hail") → room\[roomNum\].runs == 2 | [L365 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L365) sufficient, continue, provided, required, ready · question |
| KelrigSay · 361>366 | e.message:findi("hail") → room\[roomNum\].runs == 3 | [L367 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L367) Data, standards, continue, mortals, success, working · question |
| KelrigSay · 361>368 | e.message:findi("hail") → room\[roomNum\].runs \> 3 | [L369 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L369) Excellent, goodbye, data · gratitude • CastSpell 1090, player.ID |
| KelrigSay · 373 | roomNum and e.message:findi("ready") | [L374 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L374) appreciated, cooperation, yourselves, prepare • signal Endurance\_Listener · CONTROLLER\_TYPE, roomNum • Depop |
| KelrigSay · 380 | e.message:findi("quit") | [L381 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/EnduranceRoom.lua#L381) afforded, process, data • CastSpell 1090, player.ID |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.say KAEON\_TYPE KaeonSay |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.say KELRIG\_TYPE KelrigSay |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.combat id MobCombat |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.death id MobDeath |

## T02896

**Giwin Mirakon** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Giwin_Mirakon.lua)

NPC candidates 206038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 51 | e.timer == "depop" | depop |
| event\_say · 59>61>63 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.zeks | [L64 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Giwin_Mirakon.lua#L64) Giwin, Mirakon, Rallos, caused, happy, tells, mess |
| event\_say · 59>61>63>65 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.zeks → not qglobals.cl\_behemoth and flags \< FLAG\_LIMIT | [L67 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Giwin_Mirakon.lua#L67) checklist, received, flag • set\_global "cl\_behemoth", "1", 5, "F" |
| event\_say · 59>61>71 | ClientCanFlag(player) → e.message:findi("hail") → otherwise | [L72 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Giwin_Mirakon.lua#L72) Giwin, Mirakon, Plane, Tactics, Surely, Zeks, Tranquility, Battlefields, Zek, anticipate, destroyed, disbelief, tranquil, arrival · question |
| event\_say · 59>61>71>73 | ClientCanFlag(player) → e.message:findi("hail") → otherwise → qglobals.zeks == "1" and flags \<= FLAG\_LIMIT | [L75 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Giwin_Mirakon.lua#L75) character, received, flag • set\_global "zeks", "2", 5, "F" |
| event\_say · 59>61>71>73>78 | ClientCanFlag(player) → e.message:findi("hail") → otherwise → qglobals.zeks == "1" and flags \<= FLAG\_LIMIT → qglobals.cl\_behemoth | delete\_global "cl\_behemoth" |

## T02898

**Giwin Mirakon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua)

NPC candidates 206038

**Inputs** · hail / great warrior / task / test the machine

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | qglobals.zeks | [L6 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua#L6) Giwin, Mirakon, cowering, warrior, tells, kind |
| event\_say · 7>8 | otherwise → e.message:findi("hail") | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua#L9) \[great warrior\] · Giwin, Mirakon, Hrmm, Rallos, Zek, helping, provoke, warrior, matter, tells · question |
| event\_say · 7>11 | otherwise → e.message:findi("great warrior") | [L12 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua#L12) \[task\] · Giwin, Mirakon, Yeah, Rallos, Even, battlefield, desperate, important, complete, eternal · request |
| event\_say · 7>14 | otherwise → e.message:findi("task") | [L15 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua#L15) \[test the machine\] · Giwin, Mirakon, Rallos, battlefield, destruction, completed, machinery, contract |
| event\_say · 7>17 | otherwise → e.message:findi("test the machine") | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua#L18) Giwin, Mirakon, Haha, Ignore, Long, Rallos, construction, perimeters, destroyed, releasing, activate • [L20 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua#L20) character, received, flag • set\_global "zeks", "1", 5, "F" |
| event\_trade · 33 | itemInst and itemInst.valid | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Giwin_Mirakon.lua#L36) thanks · gratitude · variable |
| event\_trade · 33>38 | itemInst and itemInst.valid → item:NoDrop() == 255 and NPC:CountLoot() \< 30 | RemoveItem variable itemInst.ID • AddItem variable itemInst.ID · itemInst.Charges, true |

## T02906

**JunkBeast** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/encounters/JunkBeast.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnEvent · 32 | id == 345196 | set\_timer "type1", 3000 |
| SpawnEvent · 35 | id \> 700000 | set\_timer "type2", 3000 |
| TimerEvent · 43 | e.timer == "type1" | stop\_timer "type1" • MoveTo -690, 962, -44.5, -1, true |
| TimerEvent · 50 | e.timer == "type2" | stop\_timer "type2" |
| event\_encounter\_load · - | — | register\_npc\_event "JunkBeast" Event.spawn id SpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "JunkBeast" Event.timer id TimerEvent |

## T02899

**Loreseeker Maelin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Loreseeker_Maelin.lua)

NPC candidates 206209

**Inputs** · hail / researched

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>6 | qglobals.zebuxoruk == "2" and player:HasItem(29165) → e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Loreseeker_Maelin.lua#L7) \[researched\] · coordinated, clockworks, excitement, impressive, researched |
| event\_say · 4>9 | qglobals.zebuxoruk == "2" and player:HasItem(29165) → e.message:findi("researched") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Loreseeker_Maelin.lua#L10) Based, Plane, Time, Tranquility, information, determined, activate, findings, attuned |
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## T02900

**Manaetic Prototype IX** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Manaetic_Prototype_IX.lua)

NPC candidates 206054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 3 | e.timer == "teleport" | set\_timer "teleport", math.random(2, 30) \* 1000 |
| event\_timer · 3>8>10 | e.timer == "teleport" → target and target.valid → target:IsClient() | MovePC 206, 281, -239, 2, 64\*2 |
| event\_timer · 15>16 | e.timer == "boundscheck" → NPC.Y \> -350 or NPC.Y \< -600 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Manaetic_Prototype_IX.lua#L17) disappears, violently, rattles • CastSpell 3230, NPC.ID |
| event\_combat · 27 | e.joined | set\_timer "teleport", math.random(2, 30) \* 1000 • set\_timer "boundscheck", 3000 |
| event\_combat · 30 | otherwise | stop\_timer "teleport" • stop\_timer "boundscheck" |

## T02901

**Manaetic Prototype X** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Manaetic_Prototype_X.lua)

NPC candidates 206053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 3 | e.timer == "teleport" | set\_timer "teleport", math.random(2, 30) \* 1000 |
| event\_timer · 3>8>10 | e.timer == "teleport" → target and target.valid → target:IsClient() | MovePC 206, 1, -473, 2, 128\*2 |
| event\_timer · 15>16 | e.timer == "boundscheck" → NPC.X \> -100 or NPC.X \< -400 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Manaetic_Prototype_X.lua#L17) disappears, violently, rattles • CastSpell 3230, NPC.ID |
| event\_combat · 27 | e.joined | set\_timer "teleport", math.random(2, 30) \* 1000 • set\_timer "boundscheck", 3000 |
| event\_combat · 30 | otherwise | stop\_timer "teleport" • stop\_timer "boundscheck" |

## T02902

**Manaetic Prototype XI** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Manaetic_Prototype_XI.lua)

NPC candidates 206055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 3 | e.timer == "teleport" | set\_timer "teleport", math.random(2, 30) \* 1000 |
| event\_timer · 3>8>10 | e.timer == "teleport" → target and target.valid → target:IsClient() | MovePC 206, -231, -241, 2, 192\*2 |
| event\_timer · 15>16 | e.timer == "boundscheck" → NPC.X \> 400 or NPC.X \< 100 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Manaetic_Prototype_XI.lua#L17) disappears, violently, rattles • CastSpell 3230, NPC.ID |
| event\_combat · 27 | e.joined | set\_timer "teleport", math.random(2, 30) \* 1000 • set\_timer "boundscheck", 3000 |
| event\_combat · 30 | otherwise | stop\_timer "teleport" • stop\_timer "boundscheck" |

## T02903

**Nitram Anizok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua)

NPC candidates 206033

**Inputs** · hail / advanced tinkering / construction / instinct for survival / combination of batteries / collecting materials

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer "depop", 600000 |
| event\_say · 59>61 | dragonSlain → e.message:findi("hail") and ClientCanFlag(player) | [L63 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L63) Nitram, Anizok, Whew, Maybe, Anyhow, schematics, changed, correct, factory, beasts · question |
| event\_say · 59>61>66 | dragonSlain → e.message:findi("hail") and ClientCanFlag(player) → not qglobals.poi\_door and flags \< FLAG\_LIMIT | [L68 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L68) character, received, flag • set\_global "poi\_door", "1", 5, "F" |
| event\_say · 73>75 | not walking → e.message:findi("hail") | [L76 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L76) \[advanced tinkering\] · tinkering, advanced, visitors, learn, since · greeting, question |
| event\_say · 73>78 | not walking → e.message:findi("advanced tinkering") | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L79) \[construction\] · Aye, Anon, construction, compromised, abilities, materials, tinkering |
| event\_say · 73>81 | not walking → e.message:findi("construction") | [L82 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L82) \[instinct for survival\] · Meldrath, Needless, perpetuation, malfunction, replacement, clockworks, impressive · request |
| event\_say · 73>84 | not walking → e.message:findi("instinct for survival") | [L85 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L85) increasingly, combination, desperation, aggressive, batteries · directions |
| event\_say · 73>87 | not walking → e.message:findi("combination of batteries") | [L88 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L88) \[collecting materials\] · extricate-kinetoconvertor, mycological, clockworks, collecting, desolation · question |
| event\_say · 73>90 | not walking → e.message:findi("collecting materials") | [L91 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L91) conductive, schematics, together, collect, machine · request, trade · variable |
| event\_trade · 99 | not walking and Copper Node #9295 + Bundle of Super Conductive Wires #9426 + Intact Power Cell #9434 | [L100 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L100) Excellent, invention, wonderful, greatest, follow, power • set\_timer "depop", 3600000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 113 | e.wp == 20 | spawn2 #Xanamech\_Nezmirthafen · DRAGON\_TYPE, 0, 0, -711, 1583, -45, 128 |
| event\_waypoint\_arrive · 116>117 | e.wp == 27 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DRAGON\_TYPE) | [L118 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/Nitram_Anizok.lua#L118) Suddenly, Malfunction, recognization, destroys, metallic, pouring, process · conflict • signal #Xanamech\_Nezmirthafen · DRAGON\_TYPE, 1 |
| event\_waypoint\_arrive · 116>120 | e.wp == 27 → otherwise | depop\_with\_timer |
| event\_timer · 127 | e.timer == "depop" | depop\_with\_timer |

## T02907

**player** · dialogue, quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 2 | NPC.Y \< -500 and NPC.Y \> -1000 and NPC.X \< -150 and NPC.X \> -500 | MovePC 206, 270, 518, -48, 90\*2 |
| event\_click\_door · 17>19 | id == 145 → qglobals.zebuxoruk == "2" and NPC:HasItem(29165) | [L23 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/player.lua#L23) character, received, flag • [L24 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/player.lua#L24) yourself, another, begin, ages, body · directions • set\_global "time", "1", 5, "F" • SetZoneFlag 219 • SetZoneFlag 223 • MovePC 219, 223, 140, 11, 94 |

## T02908

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Behemoth" |
| file · - | — | load\_encounter "JunkBeast" |
| file · - | — | load\_encounter "EnduranceRoom" |

## T02897

**Xanamech Nezmirthafen** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poinnovation/%23Xanamech_Nezmirthafen.lua)

NPC candidates 206208

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | SetAppearance 0 • set\_timer "wake", 3500 |
| event\_spawn · - | — | set\_timer "lie", 300 |
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_timer · 20 | e.timer == "lie" | SetAppearance 1 |
| event\_death\_complete · - | — | signal Nitram\_Anizok · 206033, e.killer.ID |


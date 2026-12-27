# Plane of Innovation · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Behemoth](#q03142) · [Chronographer Muon](#q03133) · [EnduranceRoom](#q03143) · [Giwin Mirakon](#q03134) · [Giwin Mirakon](#q03136) · [JunkBeast](#q03144) · [Loreseeker Maelin](#q03137) · [Manaetic Prototype IX](#q03138) · [Manaetic Prototype X](#q03139) · [Manaetic Prototype XI](#q03140) · [Nitram Anizok](#q03141) · [player](#q03145) · [script init](#q03146) · [Xanamech Nezmirthafen](#q03135)

## Q03142

**Behemoth** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/Behemoth.lua)

NPC candidates 206197, 206046, 206001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSpawn · - | — | set\_timer "wave", WAVE\_TIME |
| WakeBehemoth · 78>81 | not woken and kills \>= 10 → behe and behe.valid | set\_timer "depop", 10800000, behe • set\_timer "boundscheck", 2000, behe |
| ControllerTimer · 108 | e.timer == "wave" | SpawnWave SpawnWave |
| BehemothSpawn · 117 | controller and controller.valid | set\_timer "wave", WAVE\_TIME, controller |
| SpawnWave · - | — | spawn2 a\_clockwork\_device · CLOCKWORK\_DEVICE\_TYPE, grid, 0, t\[loc\].x, t\[loc\].y, 75, 0 |
| BehemothTimer · 145>146 | e.timer == "boundscheck" → NPC.X \> 1215 or NPC.X \< 1033 or NPC.Y \> 120 or NPC.Y \< -120 | CastSpell 3230, NPC.ID |
| BehemothTimer · 152>154 | e.timer == "depop" → controller and controller.valid | stop\_timer "wave", controller |
| BehemothTimer · 152 | e.timer == "depop" | depop\_all CLOCKWORK\_DEVICE\_TYPE • SetTimer FAILURE\_RETRY • depop |
| BehemothDeathComplete · 167 | controller and controller.valid | stop\_timer "wave", controller |
| BehemothDeathComplete · - | — | depop\_all CLOCKWORK\_DEVICE\_TYPE |
| BlowUp · - | — | CastSpell 2321, NPC.ID |
| BlowUp · - | — | set\_timer "depop", 100 |
| DeviceWaypointArrive · 182 | NPC.X \> 1069 and NPC.X \< 1176 and NPC.Y \< 38 and NPC.Y \> -39 and (NPC.Y \> 30 or NPC.Y \< -30) | set\_timer "boom", 2000 |
| DeviceTimer · 191 | e.timer == "boom" | stop\_timer "boom" • BlowUp BlowUp e |
| DeviceTimer · 198 | e.timer == "depop" | depop |
| DeviceCombat · 204 | not e.joined and exploders\[NPC.ID\] | BlowUp BlowUp e |
| DeviceDeath · 212 | kills == 10 | WakeBehemoth WakeBehemoth |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · 226 | controller and controller.valid | set\_timer "wave", WAVE\_TIME, controller |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.spawn BEHEMOTH\_TYPE BehemothSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.combat BEHEMOTH\_TYPE BehemothCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.timer BEHEMOTH\_TYPE BehemothTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.death\_complete BEHEMOTH\_TYPE BehemothDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.timer CLOCKWORK\_DEVICE\_TYPE DeviceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.combat CLOCKWORK\_DEVICE\_TYPE DeviceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.death CLOCKWORK\_DEVICE\_TYPE DeviceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Behemoth" Event.waypoint\_arrive CLOCKWORK\_DEVICE\_TYPE DeviceWaypointArrive |

## Q03133

**Chronographer Muon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Chronographer_Muon.lua)

NPC candidates 206044

**Inputs** · hail \| yes / hail / yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12>14 | qglobals.zebuxoruk == "2" and Quintessence.HasQuintessence(player) → e.message:findi("hail") | [L15 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Chronographer_Muon.lua#L15) Chronographer, Muon, Acquisition, transported, completed, chamber, power, tells · question |
| event\_say · 12>17 | qglobals.zebuxoruk == "2" and Quintessence.HasQuintessence(player) → e.message:findi("yes") | [L18 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Chronographer_Muon.lua#L18) Chronographer, Muon, Compliance, tells • MovePC 206, 291, -860, -1850, 64\*2 • unique\_spawn Loreseeker\_Maelin · MAELIN\_TYPE, 0, 0, 763, -837, -1887.122, 184 |
| event\_say · 22>24 | otherwise → e.message:findi("hail") | [L25 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Chronographer_Muon.lua#L25) Chronographer, Muon, Greeting, acknowledged, tells |

## Q03143

**EnduranceRoom** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua)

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
| MobDeath · 213 | roomNum and room\[roomNum\].wave == 8 and room\[roomNum\].kills \> (TOTAL\_SPAWNS\_NUM - 15) and is\_final\_device | spawn2 #Assistant\_Kelrig · KELRIG\_TYPE, 0, 0, -196, -759, z, 192 • signal Endurance\_Listener · CONTROLLER\_TYPE, roomNum + 2 |
| MoveGroup · 230>234>235 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(client.X, client.Y, client.Z) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 244>250>252 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(client.X, client.Y, client.Z) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 260 | otherwise | MovePC zone, x, y, z, h\*2 |
| KaeonSay · 323 | e.message:findi("hail") | [L324 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L324) Salutations, capabilities, performance, monitoring, abilities, endurance · question |
| KaeonSay · 326 | e.message:findi("comply to endurance testing") | [L327 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L327) Excellent, maximum, testing, begin, ready, test · question |
| KaeonSay · 329 | e.message:findi("ready") | MobInTrial MobInTrial 1 • MobInTrial MobInTrial 2 |
| KaeonSay · 329>340 | e.message:findi("ready") → not room1available and not room2available | [L341 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L341) Sorry, currently, resetting, previous, testing |
| KaeonSay · 329>342 | e.message:findi("ready") → otherwise | [L350 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L350) Excellent, Assistant, Kelrig, instructions, further, shortly, testing, down • MoveCorpses MoveCorpses roomNum • MoveGroup MoveGroup 206, player:CastToClient(), 150, -274, -760, z, 0 • signal Endurance\_Listener · CONTROLLER\_TYPE, roomNum |
| KelrigSay · 367>368 | e.message:findi("hail") → not roomNum or room\[roomNum\].runs \< 2 | [L369 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L369) Interesting, sufficient, abilities, continue, testing, ready · question |
| KelrigSay · 367>370 | e.message:findi("hail") → room\[roomNum\].runs == 2 | [L371 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L371) sufficient, continue, provided, required, ready · question |
| KelrigSay · 367>372 | e.message:findi("hail") → room\[roomNum\].runs == 3 | [L373 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L373) Data, standards, continue, mortals, success, working · question |
| KelrigSay · 367>374 | e.message:findi("hail") → room\[roomNum\].runs \> 3 | [L375 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L375) Excellent, goodbye, data · gratitude • CastSpell 1090, player.ID |
| KelrigSay · 379 | roomNum and e.message:findi("ready") | [L380 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L380) appreciated, cooperation, yourselves, prepare • signal Endurance\_Listener · CONTROLLER\_TYPE, roomNum • Depop |
| KelrigSay · 386 | e.message:findi("quit") | [L387 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/EnduranceRoom.lua#L387) afforded, process, data • CastSpell 1090, player.ID |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.say KAEON\_TYPE KaeonSay |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.say KELRIG\_TYPE KelrigSay |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.combat id MobCombat |
| event\_encounter\_load · - | — | register\_npc\_event "EnduranceRoom" Event.death id MobDeath |

## Q03134

**Giwin Mirakon** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Giwin_Mirakon.lua)

NPC candidates 206038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 18 | e.timer == "depop" | depop |
| event\_say · 28>30>32 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → not qglobals.zeks | [L33 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Giwin_Mirakon.lua#L33) Giwin, Mirakon, Rallos, caused, happy, tells, mess |
| event\_say · 28>30>32>34 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → not qglobals.zeks → not qglobals.cl\_behemoth and flags \< FLAG\_LIMIT | [L36 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Giwin_Mirakon.lua#L36) checklist, received, flag • set\_global "cl\_behemoth", "1", 5, "F" |
| event\_say · 28>30>40 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → otherwise | [L41 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Giwin_Mirakon.lua#L41) Giwin, Mirakon, Plane, Tactics, Surely, Zeks, Tranquility, Battlefields, Zek, anticipate, destroyed, disbelief, tranquil, arrival · question |
| event\_say · 28>30>40>42 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → otherwise → qglobals.zeks == "1" and flags \<= FLAG\_LIMIT | [L44 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Giwin_Mirakon.lua#L44) character, received, flag • set\_global "zeks", "2", 5, "F" |
| event\_say · 28>30>40>42>47 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → otherwise → qglobals.zeks == "1" and flags \<= FLAG\_LIMIT → qglobals.cl\_behemoth | delete\_global "cl\_behemoth" |

## Q03136

**Giwin Mirakon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Giwin_Mirakon.lua)

NPC candidates 206038

**Inputs** · hail / great warrior / task / test the machine

Source text matches [T02898](../../zones/poinnovation/t-poinnovation.md#t02898). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03144

**JunkBeast** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/encounters/JunkBeast.lua)

Source text matches [T02906](../../zones/poinnovation/t-poinnovation.md#t02906). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03137

**Loreseeker Maelin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Loreseeker_Maelin.lua)

NPC candidates 206209

**Inputs** · hail / researched

Source text matches [T02899](../../zones/poinnovation/t-poinnovation.md#t02899). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03138

**Manaetic Prototype IX** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Manaetic_Prototype_IX.lua)

NPC candidates 206054

Source text matches [T02900](../../zones/poinnovation/t-poinnovation.md#t02900). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03139

**Manaetic Prototype X** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Manaetic_Prototype_X.lua)

NPC candidates 206053

Source text matches [T02901](../../zones/poinnovation/t-poinnovation.md#t02901). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03140

**Manaetic Prototype XI** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Manaetic_Prototype_XI.lua)

NPC candidates 206055

Source text matches [T02902](../../zones/poinnovation/t-poinnovation.md#t02902). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03141

**Nitram Anizok** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua)

NPC candidates 206033

**Inputs** · hail / advanced tinkering / construction / instinct for survival / combination of batteries / collecting materials

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer "depop", 600000 |
| event\_say · 63>65 | dragonSlain → e.message:findi("hail") and ClientCanFlag(player) | [L67 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L67) Nitram, Anizok, Whew, Maybe, Anyhow, schematics, changed, correct, factory, beasts · question |
| event\_say · 63>65>70 | dragonSlain → e.message:findi("hail") and ClientCanFlag(player) → not qglobals.poi\_door and flags \< FLAG\_LIMIT | [L72 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L72) character, received, flag • set\_global "poi\_door", "1", 5, "F" |
| event\_say · 77>79 | not walking → e.message:findi("hail") | [L80 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L80) \[advanced tinkering\] · tinkering, advanced, visitors, learn, since · greeting, question |
| event\_say · 77>82 | not walking → e.message:findi("advanced tinkering") | [L83 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L83) \[construction\] · Aye, Anon, construction, compromised, abilities, materials, tinkering |
| event\_say · 77>85 | not walking → e.message:findi("construction") | [L86 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L86) \[instinct for survival\] · Meldrath, Needless, perpetuation, malfunction, replacement, clockworks, impressive · request |
| event\_say · 77>88 | not walking → e.message:findi("instinct for survival") | [L89 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L89) increasingly, combination, desperation, aggressive, batteries · directions |
| event\_say · 77>91 | not walking → e.message:findi("combination of batteries") | [L92 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L92) \[collecting materials\] · extricate-kinetoconvertor, mycological, clockworks, collecting, desolation · question |
| event\_say · 77>94 | not walking → e.message:findi("collecting materials") | [L95 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L95) conductive, schematics, together, collect, machine · request, trade · variable |
| event\_trade · 103 | not walking and Copper Node #9295 + Bundle of Super Conductive Wires #9426 + Intact Power Cell #9434 | [L104 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L104) Excellent, invention, wonderful, greatest, follow, power • CastSpell 278, NPC.ID • set\_timer "depop", 3600000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 118 | e.wp == 20 | spawn2 #Xanamech\_Nezmirthafen · DRAGON\_TYPE, 0, 0, -711, 1583, -45, 128 |
| event\_waypoint\_arrive · 122>123 | e.wp == 27 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DRAGON\_TYPE) | [L124 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/Nitram_Anizok.lua#L124) Suddenly, Malfunction, recognization, destroys, metallic, pouring, process · conflict • signal #Xanamech\_Nezmirthafen · DRAGON\_TYPE, 1 |
| event\_waypoint\_arrive · 122>126 | e.wp == 27 → otherwise | depop\_with\_timer |
| event\_timer · 133 | e.timer == "depop" | depop\_with\_timer |

## Q03145

**player** · dialogue, quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | NPC.Y \< -500 and NPC.Y \> -1000 and NPC.X \< -150 and NPC.X \> -500 | MovePC 206, 270, 518, -48, 90\*2 |
| event\_click\_door · 19>21 | id == 145 → Quintessence.Complete(NPC, qglobals) | [L25 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/player.lua#L25) character, received, flag • [L26 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/player.lua#L26) yourself, another, begin, ages, body · directions • set\_global "time", "1", 5, "F" • SetZoneFlag 219 • SetZoneFlag 223 • MovePC 219, 223, 140, 11, 94 |

## Q03146

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/script_init.lua)

Source text matches [T02908](../../zones/poinnovation/t-poinnovation.md#t02908). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03135

**Xanamech Nezmirthafen** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poinnovation/%23Xanamech_Nezmirthafen.lua)

NPC candidates 206208

Source text matches [T02897](../../zones/poinnovation/t-poinnovation.md#t02897). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


# Plane of Water · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a swarm](#t03397) · [Coirnav](#t03398) · [Essence of Water](#t03396) · [Fishlords](#t03399) · [script init](#t03401) · [Traps](#t03400)

## T03397

**a swarm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/a_swarm.lua)

NPC candidates 216073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | spawn2 typ, 0, 0, NPC.X + math.random(-5, 5), NPC.Y + math.random(-5, 5), NPC.Z, 0 • depop\_with\_timer |

## T03398

**Coirnav** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua)

NPC candidates 216048, 216053, 216257, 216260, 216258, 216236, 216245, 216247, 216072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnWave · - | — | spawn2 t, 70, 0, SPAWN\_LOCS\[i\]\[1\], SPAWN\_LOCS\[i\]\[2\], SPAWN\_LOCS\[i\]\[3\], 0 |
| CoirnavSignal · 86 | e.signal == 1 | [L87 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L87) Povar, intruders, destroy, minions, violate, domain · hunt, trade • set\_timer "phase1.2", 180000 • set\_timer "phase1.3", 300000 • set\_timer "warning1", 600000 • set\_timer "warning2", 720000 • set\_timer "warning3", 840000 • set\_timer "fail", 900000 • SpawnWave SpawnWave 1 • spawn2 Pwelon\_of\_Vapor · PWELON\_TYPE, 0, 0, -860, 1065, -480, 64 |
| CoirnavSignal · 100 | e.signal == 2 | [L106 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L106) Fools, Pwelon, Nrinda, Vamuil, intruders, succeed, gotten, kill · hunt • depop\_all PWELON\_TYPE • depop\_all NRINDA\_TYPE • depop\_all VAMUIL\_TYPE • spawn2 Pwelon\_of\_Vapor · PWELON\_TYPE, 0, 0, -860, 1065, -480, 64 • spawn2 Nrinda\_of\_Ice · NRINDA\_TYPE, 0, 0, -877, 1095, -480, 64 • spawn2 Vamuil\_of\_Water · VAMUIL\_TYPE, 0, 0, -860, 1120, -480, 64 |
| CoirnavSignal · 116 | e.signal == 3 | [L117 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L117) Defenders, Destroy, defilers, vapor, water, call, thee · hunt • SpawnWave SpawnWave 4 • set\_timer "phase3wave", 49000 |
| CoirnavTimer · 129 | e.timer == "aoe" | CastSpell 3061, NPC.ID |
| CoirnavTimer · 133 | e.timer == "phase3wave" | SpawnWave SpawnWave 4 |
| CoirnavTimer · - | — | stop\_timer e.timer |
| CoirnavTimer · 140 | e.timer == "phase1.2" | [L141 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L141) intruders, destroy, minions, violate, domain · hunt, trade • SpawnWave SpawnWave 2 • spawn2 Nrinda\_of\_Ice · NRINDA\_TYPE, 0, 0, -877, 1095, -480, 64 |
| CoirnavTimer · 145 | e.timer == "phase1.3" | [L146 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L146) Tarew, Marr, intruders, destroy, minions, violate, domain · hunt, trade • SpawnWave SpawnWave 3 • spawn2 Vamuil\_of\_Water · VAMUIL\_TYPE, 0, 0, -860, 1120, -480, 64 |
| CoirnavTimer · 150 | e.timer == "warning1" | [L151 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L151) Coirnav, Avatar, Water, background, surrounded, constant, suddenly, humming |
| CoirnavTimer · 153 | e.timer == "warning2" | [L154 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L154) Coirnav, Avatar, Water, noticeably, brighter, constant, getting, glowing |
| CoirnavTimer · 156 | e.timer == "warning3" | [L157 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L157) Coirnav, Avatar, Water, mysteriously, brilliant, deafening, constant, suddenly · standing |
| CoirnavTimer · 159 | e.timer == "fail" | [L160 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L160) Violaters, banished, domain, plane • CastSpell 1099, NPC.ID • signal The\_monstrous · MONSTROUS\_TYPE, 1, 2000 |
| GuardianDeathComplete · - | — | signal Coirnav\_the\_Avatar\_of\_Water · COIRNAV\_TYPE, 1 |
| AddDeathComplete · 172 | kills \>= (#SPAWN\_LOCS \* 3) | signal Coirnav\_the\_Avatar\_of\_Water · COIRNAV\_TYPE, 2 |
| MiniBossDeathComplete · 182 | not elist:IsMobSpawnedByNpcTypeID(PWELON\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(NRINDA\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(VAMUIL\_TYPE) | signal Coirnav\_the\_Avatar\_of\_Water · COIRNAV\_TYPE, 3 |
| CoirnavDeathComplete · - | — | depop\_all VAPORLING\_TYPE |
| CoirnavDeathComplete · - | — | depop\_all ICELING\_TYPE |
| CoirnavDeathComplete · - | — | depop\_all WATERLING\_TYPE |
| CoirnavDeathComplete · - | — | [L194 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Coirnav.lua#L194) Corinav, Avatar, Water, Triumvirate, adventurers, shockwaves, empowered, monstrous, creature · conflict |
| CoirnavDeathComplete · - | — | spawn2 Essence\_of\_Water · PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| CoirnavDeathComplete · - | — | signal Essence\_of\_Water · PROJECTION\_TYPE, e.killer.ID |
| MonstrousSignal · 201 | e.signal == 1 | depop\_all VAPORLING\_TYPE • depop\_all ICELING\_TYPE • depop\_all WATERLING\_TYPE • depop\_all VAPORFIEND\_TYPE • depop\_all ICEFIEND\_TYPE • depop\_all WATERFIEND\_TYPE • depop\_all PWELON\_TYPE • depop\_all NRINDA\_TYPE • depop\_all VAMUIL\_TYPE • depop\_with\_timer COIRNAV\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.spawn COIRNAV\_TYPE CoirnavSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.timer COIRNAV\_TYPE CoirnavTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.signal COIRNAV\_TYPE CoirnavSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete COIRNAV\_TYPE CoirnavDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete GUARDIAN\_TYPE GuardianDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete VAPORFIEND\_TYPE AddDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete ICEFIEND\_TYPE AddDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete WATERFIEND\_TYPE AddDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete PWELON\_TYPE MiniBossDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete NRINDA\_TYPE MiniBossDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.death\_complete VAMUIL\_TYPE MiniBossDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Coirnav" Event.signal MONSTROUS\_TYPE MonstrousSignal |

## T03396

**Essence of Water** · say, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/Essence_of_Water.lua)

NPC candidates 216266

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 57>59 | ClientCanFlag(player) and e.message:findi("hail") → not player:HasItem(29163) and not player:HasItem(29165) | SummonCursorItem Sphere of Coalesced Water #29163 |
| event\_say · 57>64 | ClientCanFlag(player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## T03399

**Fishlords** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Fishlords.lua)

NPC candidates 216020, 216019, 216284, 216283, 216268, 216270, 216269

**Inputs** · hail / dwellers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| FishlordSay · 83 | e.message:findi("hail") | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Fishlords.lua#L84) dwellers, fishlord, summoner, fortold, spirits · variable |
| FishlordSay · 85 | e.message:findi("dwellers") | [L86 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Fishlords.lua#L86) 100, creatures, platinum, reaches, nether, summon · trade |
| FishlordTrade · 93 | platinum 100 | [L109 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Fishlords.lua#L109) During, vulnerable, creatures, disturbed, summoning, dwellers · conflict • MoveTo x, y, z, -1, true • spawn2 npcType, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| WaypointArrive · - | — | [L129 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Fishlords.lua#L129) Suddenly, azkhazkkky, seemingly, dwellers, mystical, podiggle |
| WaypointArrive · - | — | ToggleSpawns ToggleSpawns NPC.NPCTypeID, true |
| TrashDeathComplete · 154 | t and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(lordType) | spawn2 t\[1\], 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| TrashDeathComplete · 154>168 | t and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(lordType) → kills == 25 | [L169 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Fishlords.lua#L169) creature, finished, summoned, immense, mortals • EndEvent EndEvent lordType • depop lordType |
| TrashDeathComplete · 154>172 | t and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(lordType) → otherwise | [L173 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Fishlords.lua#L173) yourself, dweller, prepare, comes, power |
| FishlordDeathComplete · - | — | EndEvent EndEvent NPC.NPCTypeID |
| EndEvent · - | — | ToggleSpawns ToggleSpawns typ, false |
| TrashSpawn · - | — | set\_timer "depop", 180000 |
| TrashTimer · 201 | e.timer == "depop" | depop\_with\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.say LEZOM1\_TYPE FishlordSay |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.trade LEZOM1\_TYPE FishlordTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.say CRAIYK1\_TYPE FishlordSay |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.trade CRAIYK1\_TYPE FishlordTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.death\_complete LEZOM2\_TYPE FishlordDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.death\_complete CRAIYK2\_TYPE FishlordDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.waypoint\_arrive LEZOM2\_TYPE WaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.waypoint\_arrive CRAIYK2\_TYPE WaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.death\_complete FEROCIOUS\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.death\_complete FIERCE\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.death\_complete FURIOUS\_TYPE TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.spawn id TrashSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.combat id TrashCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Fishlords" Event.timer id TrashTimer |

## T03401

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Coirnav" |
| file · - | — | load\_encounter "Fishlords" |
| file · - | — | load\_encounter "Traps" |

## T03400

**Traps** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/powater/encounters/Traps.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MobSpawn · - | — | set\_timer "depop", 1200000 |
| MobTimer · 16 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.combat id MobCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.timer id MobTimer |


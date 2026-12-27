# Plane of Earth · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Deadly Earth Armadillo](#t02867) · [A Mystical Arbitor of Earth](#t02868) · [A Planar Projection](#t02869) · [arbitor guy](#t02871) · [DustRing](#t02872) · [MudRing](#t02873) · [player](#t02877) · [script init](#t02878) · [StoneRing](#t02874) · [Tantisala Jaggedtooth](#t02870) · [Traps](#t02875) · [VineRing](#t02876)

## T02867

**A Deadly Earth Armadillo** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/A_Deadly_Earth_Armadillo.lua)

NPC candidates 218007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Miniature\_Dustrunner · 218383, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T02868

**A Mystical Arbitor of Earth** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/A_Mystical_Arbitor_of_Earth.lua)

NPC candidates 218375

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3000000 |
| event\_combat · 8 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 10 | otherwise | stop\_timer "drophate" |
| event\_combat · 10>18 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 36 | e.timer == "depop" | depop |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |

## T02869

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_say · 65>67>69 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.earthb\_key and keys \< MAX\_KEYS | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/A_Planar_Projection.lua#L71) Seek, council, strong, twelve, wish · directions · variable • [L73 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/A_Planar_Projection.lua#L73) character, received, flag • set\_global "earthb\_key", "1", 5, "F" |
| event\_say · 65>67>69>76 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.earthb\_key and keys \< MAX\_KEYS → keys == MAX\_KEYS | depop |

## T02871

**arbitor guy** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/arbitor_guy.lua)

NPC candidates 218393

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | unique\_spawn A\_Mystical\_Arbitor\_of\_Earth · 218375, 0, 0, 1530, -2739, 28, 192 |
| event\_signal · - | — | depop\_with\_timer |

## T02872

**DustRing** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/DustRing.lua)

NPC candidates 218022, 218366, 218367, 218413, 218415, 218397, 218411

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| WarderDeath · - | — | MoveTo moveX\[i\], moveY\[i\], -33, 0, true • spawn2 A\_Dust\_Devotee · DEVOTEE\_TYPE, 0, 0, x + xOffset\[i\], y + yOffset\[i\], z+5, 0 |
| WarderDeath · - | — | spawn2 A\_Dust\_Devotee · DEVOTEE\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| WarderDeath · - | — | spawn2 Triumvirate\_of\_Soil · TRIUMVIRATE\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| WarderDeath · - | — | spawn2 elemdespawn · ELEMDESPAWN\_TYPE, 0, 0, 28, -560, 28.625, 0 |
| WarderDeath · - | — | [L90 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/DustRing.lua#L90) Suddenly, different, elemental, maelstrom, remainder, creature |
| DevoteeDeath · 95>102 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DEVOTEE\_TYPE) → npc.valid and npc.NPCTypeID == TRIUMVIRATE\_TYPE | MoveTo x, y, z, -1, true |
| DevoteeDeath · 95 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DEVOTEE\_TYPE) | [L113 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/DustRing.lua#L113) Triumvirate, Soil, deafening, coming, heard, roar · variable |
| TriumvirateDeath · 120 | triKills == 3 | [L132 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/DustRing.lua#L132) Within, earthen, perfect, temple, warder, earth · variable • unique\_spawn t, 0, 0, 6, -560, 37.376, 128 • MoveTo x, y, z, -1, true |
| TriumvirateSpawn · 137 | triKills \< 3 | set\_timer "invis", 60000 |
| TriumvirateCombat · 146 | otherwise | stop\_timer "drophate" |
| TriumvirateCombat · 146>149 | otherwise → NPC.Race == 233 | SetRace 209 |
| TriumvirateTimer · 167>168 | e.timer == "invis" → NPC.Race == 209 | SetRace 233 |
| TriumvirateTimer · 167>171 | e.timer == "invis" → otherwise | SetRace 209 |
| TriumvirateTimer · 167 | e.timer == "invis" | set\_timer "drophate", 1000 |
| BossSpawn · - | — | set\_timer bossTimer, 60000 |
| BossCombat · 192 | e.joined | set\_timer "drophate", 1000 |
| BossCombat · 198 | otherwise | stop\_timer "drophate" |
| BossCombat · 198>207 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| BossTimer · 216>227 | e.timer == "drophate" → NPC.HPRatio \< 49 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TRIUMVIRATE2\_TYPE) | SetHP NPC.MaxHP / 2 |
| BossTimer · 231 | e.timer == "protectors" | MoveTo x, y, z, -1, true • spawn2 A\_Triumvirate\_Protector · PROTECTOR\_TYPE, 0, 0, x + xOffset\[j\], y + yOffset\[j\], z+5, 0 |
| BossTimer · 248>253 | e.timer == "triumvirates" → bossWave == 1 | MoveTo x, y, z, -1, true • spawn2 Triumvirate\_of\_Soil · TRIUMVIRATE2\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| BossTimer · 248>259>264 | e.timer == "triumvirates" → otherwise → npc.valid and npc.NPCTypeID == TRIUMVIRATE2\_TYPE and not npc:IsEngaged() | MoveTo x, y, z, -1, true |
| EventSuccess · - | — | depop\_all ELEMDESPAWN\_TYPE |
| EventSuccess · - | — | spawn2 elemreset · ELEMRESET\_TYPE, 0, 0, 28, -560, 28.627, 0 |
| EventSuccess · 278 | NPC.NPCTypeID == PROTECTOR\_TYPE | depop\_with\_timer POEELEM3DAY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 4 |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 291 | e.timer == "depop" | depop\_all DEVOTEE\_TYPE • depop\_all TRIUMVIRATE\_TYPE • depop\_all TRIUMVIRATE2\_TYPE • depop\_all PERFECTED\_TYPE • depop\_all PROTECTOR\_TYPE • depop\_all FOLLOWER\_TYPE • depop |
| ResetSpawn · - | — | set\_timer "depop", 18000000 |
| ResetTimer · 312 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete WARDER\_TYPE WarderDeath |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete DEVOTEE\_TYPE DevoteeDeath |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete TRIUMVIRATE\_TYPE TriumvirateDeath |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn TRIUMVIRATE\_TYPE TriumvirateSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.combat TRIUMVIRATE\_TYPE TriumvirateCombat |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer TRIUMVIRATE\_TYPE TriumvirateTimer |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn PERFECTED\_TYPE BossSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.combat PERFECTED\_TYPE BossCombat |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer PERFECTED\_TYPE BossTimer |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete PERFECTED\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn FOLLOWER\_TYPE BossSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.combat FOLLOWER\_TYPE BossCombat |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer FOLLOWER\_TYPE BossTimer |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete FOLLOWER\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn ELEMDESPAWN\_TYPE DespawnSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer ELEMDESPAWN\_TYPE DespawnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn ELEMRESET\_TYPE ResetSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer ELEMRESET\_TYPE ResetTimer |

## T02873

**MudRing** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/MudRing.lua)

NPC candidates 218317, 218418, 218419, 218357, 218358, 218359, 218360, 218365, 218394, 218387

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| BlueDeath · 60 | not reds\[i\] | spawn2 An\_Earthen\_Mudwalker · RED\_MUDWALKER\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| BlueDeath · 67 | blueKills \>= 16 and not elist:IsMobSpawnedByNpcTypeID(BLUE\_MUDWALKER\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(MUDRESET\_TYPE) | [L95 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/MudRing.lua#L95) Sludge, Lurker, muddite, walkers, center, temple, comes • spawn2 mudespawn · MUDESPAWN\_TYPE, 0, 0, 338, 88, 68.625, 0 • spawn2 A\_Sludge\_Lurker · SLUDGE\_LURKER\_TYPE, 0, 0, 339, 92, 81.751, 0 • SetTimer 7200000 • stop\_timer "depop", mob |
| RedSpawn · - | — | set\_timer "depop", 7200000 |
| RedTimer · 113 | e.timer == "depop" | RemoveFromReds RemoveFromReds NPC.ID • depop |
| RedDeath · - | — | spawn2 \_ · RUNNER\_TYPE, 0, 0, runX + math.random(-10, 10), runY + math.random(-10, 10), runZ, 0 |
| RedDeath · - | — | RemoveFromReds RemoveFromReds NPC.ID |
| RunnerSpawn · - | — | MoveTo 339, 92, 81.751, -1, true |
| RunnerWaypointArrive · 136 | runners == 64 | signal A\_Sludge\_Lurker · SLUDGE\_LURKER\_TYPE, 1 |
| RunnerWaypointArrive · - | — | depop |
| LurkerSpawn · 143 | lurkerState == 0 | set\_next\_hp\_event 80 |
| LurkerSpawn · 146 | lurkerState == 1 | SetHP math.floor(NPC.MaxHP \* 0.80) • set\_next\_hp\_event 60 |
| LurkerSpawn · 150 | lurkerState == 2 | SetHP math.floor(NPC.MaxHP \* 0.60) • set\_next\_hp\_event 40 |
| LurkerSpawn · 154 | lurkerState == 3 | SetHP math.floor(NPC.MaxHP \* 0.40) • set\_next\_hp\_event 20 |
| LurkerSpawn · 158 | lurkerState == 4 | SetHP math.floor(NPC.MaxHP \* 0.20) |
| LurkerSignal · 164 | e.signal == 1 | MoveTo runX, runY, runZ, -1, true |
| LurkerHpEvent · - | — | spawn2 A\_Muck\_Mudlet · MUCK\_MUDLET\_TYPE, 0, 0, x + xt\[i\], y + yt\[i\], z, 0 |
| LurkerHpEvent · - | — | [L184 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/MudRing.lua#L184) Massive, everywhere, creatures, coalesce, creature, explodes |
| LurkerHpEvent · - | — | depop |
| MudletSpawn · - | — | set\_timer "depop", 300000 |
| MudletTimer · 201 | e.timer == "depop" | depop\_all MUCK\_MUDLET\_TYPE |
| MudletDeath · 207 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(MUCK\_MUDLET\_TYPE) | spawn2 A\_Sludge\_Lurker · SLUDGE\_LURKER\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z + 10, 0 |
| LurkerDeath · - | — | [L217 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/MudRing.lua#L217) coalescing, everywhere, creatures, gorged, filth |
| LurkerDeath · - | — | spawn2 A\_Filth\_Gorger · FILTH\_GORGER\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], 0 |
| LurkerDeath · - | — | MoveTo runX, runY, runZ, -1, true |
| GorgerDeath · 230 | not elist:IsMobSpawnedByNpcTypeID(FILTH\_GORGER\_TYPE) | [L242 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/MudRing.lua#L242) Suddenly, motionless, monstrous, creature, remains, filthy · variable • spawn2 t, 0, 0, 339, 92, 77, 0 • MoveTo runX, runY, runZ, -1, true |
| MonsterousSpawn · - | — | set\_timer "adds", 60000 |
| MonsterousCombat · 252 | e.joined | set\_timer "drophate", 1000 |
| MonsterousCombat · 255 | otherwise | stop\_timer "drophate" |
| MonsterousCombat · 255>264 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| MonsterousTimer · 282 | e.timer == "adds" | spawn2 A\_Muddite\_Mudling · MUDDITE\_MUDLING\_TYPE, 0, 0, x + math.random(-50, 50), y + math.random(-50, 50), z, 0 |
| EventSuccess · - | — | depop\_all MUDESPAWN\_TYPE |
| EventSuccess · - | — | spawn2 mudreset · MUDRESET\_TYPE, 0, 0, 0, 0, 6, 0 |
| EventSuccess · 296 | NPC.NPCTypeID == MONSTEROUS\_MUDWALKER\_TYPE | depop\_with\_timer MUDDITE\_GUY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 2 |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 318 | e.timer == "depop" | depop\_all RED\_MUDWALKER\_TYPE • depop\_all RUNNER\_TYPE • depop\_all SLUDGE\_LURKER\_TYPE • depop\_all MUCK\_MUDLET\_TYPE • depop\_all MUDDITE\_MUDLING\_TYPE • depop\_all FILTH\_GORGER\_TYPE • depop\_all MONSTEROUS\_MUDWALKER\_TYPE • depop\_all MERCILESS\_MUDSLINGER\_TYPE • depop |
| ResetSpawn · - | — | set\_timer "depop", 18000000 |
| ResetTimer · 350 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete BLUE\_MUDWALKER\_TYPE BlueDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn RED\_MUDWALKER\_TYPE RedSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer RED\_MUDWALKER\_TYPE RedTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete RED\_MUDWALKER\_TYPE RedDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn RUNNER\_TYPE RunnerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.waypoint\_arrive RUNNER\_TYPE RunnerWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn SLUDGE\_LURKER\_TYPE LurkerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.signal SLUDGE\_LURKER\_TYPE LurkerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.hp SLUDGE\_LURKER\_TYPE LurkerHpEvent |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete SLUDGE\_LURKER\_TYPE LurkerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn MUCK\_MUDLET\_TYPE MudletSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer MUCK\_MUDLET\_TYPE MudletTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete MUCK\_MUDLET\_TYPE MudletDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete FILTH\_GORGER\_TYPE GorgerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn MONSTEROUS\_MUDWALKER\_TYPE MonsterousSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.combat MONSTEROUS\_MUDWALKER\_TYPE MonsterousCombat |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer MONSTEROUS\_MUDWALKER\_TYPE MonsterousTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete MONSTEROUS\_MUDWALKER\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn MERCILESS\_MUDSLINGER\_TYPE MonsterousSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.combat MERCILESS\_MUDSLINGER\_TYPE MonsterousCombat |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer MERCILESS\_MUDSLINGER\_TYPE MonsterousTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete MERCILESS\_MUDSLINGER\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.spawn MUDESPAWN\_TYPE DespawnSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer MUDESPAWN\_TYPE DespawnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.spawn MUDRESET\_TYPE ResetSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer MUDRESET\_TYPE ResetTimer |

## T02877

**player** · quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 4>6>7 | door\_id \>= 9 and door\_id \<= 11 → eq.get\_qglobals(NPC).earthb\_key → NPC:HasZoneFlag(222) == false | SetZoneFlag 222 |
| event\_click\_door · 4>6 | door\_id \>= 9 and door\_id \<= 11 → eq.get\_qglobals(NPC).earthb\_key | MovePC 222, -764, 333, -59, 132 |

## T02878

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "StoneRing" |
| file · - | — | load\_encounter "MudRing" |
| file · - | — | load\_encounter "VineRing" |
| file · - | — | load\_encounter "DustRing" |
| file · - | — | load\_encounter "Traps" |

## T02874

**StoneRing** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/StoneRing.lua)

NPC candidates 218369, 218370, 218395, 218371, 218372, 218373, 218374, 218388

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TriggerDeath · 102>104 | not elist:IsMobSpawnedByNpcTypeID(myType) → not elist:IsMobSpawnedByNpcTypeID(STONEDESPAWN\_TYPE) | spawn2 stonedespawn · STONEDESPAWN\_TYPE, 0, 0, -587, -206, 82.627, 0 |
| TriggerDeath · 102 | not elist:IsMobSpawnedByNpcTypeID(myType) | [L119 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/StoneRing.lua#L119) fortifications, shudders, summoned, ground, forth · variable • spawn2 A\_Stone\_Fortification · FORTIFICATION\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| FortDeath · 129 | fortKills == 43 | [L131 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/StoneRing.lua#L131) Rock, Monstrosity, crumbles, mounds, rubble · variable • spawn2 A\_Mound\_of\_Rubble · MOUND\_OF\_RUBBLE\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| RubbleSpawnEvent · - | — | set\_next\_hp\_event 20 |
| RubbleHpEvent · 145 | e.hp\_event == 20 | set\_timer "wipe", 5000 • MoveTo loc\[1\], loc\[2\], loc\[3\], loc\[4\], true |
| RubbleWaypointArrive · 186 | n == 4 | [L188 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/StoneRing.lua#L188) Rock, Monstrosity, mounds, reform, rubble · variable • spawn2 A\_Rock\_Monstrosity · ROCK\_MONSTROSITY\_TYPE, 0, 0, -614, -261, 95.375, 64 • depop\_all MOUND\_OF\_RUBBLE\_TYPE |
| RubbleWaypointArrive · 186>192 | n == 4 → runX and runY and runZ | MoveTo runX, runY, runZ, -1, false |
| MonstrosityDeath · - | — | SpawnHeaps SpawnHeaps e |
| SpawnHeaps · - | — | spawn2 A\_Stone\_Heap · STONE\_HEAP\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], 0 |
| SpawnHeaps · 211 | runX and runY and runZ | MoveTo runX, runY, runZ, -1, true |
| SpawnHeaps · 216 | heapKills == 0 | [L225 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/StoneRing.lua#L225) collapses, contained, formation, misshapen, gigantic · conflict · variable • spawn2 Peregrin\_Rockskull · PEREGRIN\_ROCKSKULL\_TYPE, 0, 0, -616, -261, 95.375, 64 • set\_timer "lie", 1000, mob |
| SpawnHeaps · 226 | otherwise | [L228 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/StoneRing.lua#L228) Heaps, misshapen, corners, attack, temple, close · conflict · variable |
| HeapDeath · 236 | heapKills == 4 or heapKills == 8 or heapKills == 12 or heapKills == 16 or heapKills == 20 | SpawnHeaps SpawnHeaps |
| HeapDeath · 239 | heapKills == 24 | [L241 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/StoneRing.lua#L241) Fools, Invaders, Prepare, collapses, formation, gigantic, gravelly, readies · conflict · variable • depop\_all PEREGRIN\_ROCKSKULL\_TYPE • spawn2 t, 0, 0, -614, -261, 95.375, 64 • MoveTo runX, runY, runZ, -1, false |
| BossCombat · 258 | e.joined | set\_timer "drophate", 1000 |
| BossCombat · 260 | otherwise | stop\_timer "drophate" |
| BossCombat · 260>268 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| BossTimer · 286 | e.timer == "lie" | SetAppearance 3 • stop\_timer e.timer |
| EventSuccess · - | — | depop\_all STONEDESPAWN\_TYPE |
| EventSuccess · - | — | spawn2 stonereset · STONERESET\_TYPE, 0, 0, -587, -206, 85.75, 0 |
| EventSuccess · 297 | NPC.NPCTypeID == PEREGRIN\_ROCKSKULL\_TYPE | depop\_with\_timer STONE\_GUY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 1 |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 310 | e.timer == "depop" | depop\_all FORTIFICATION\_TYPE • depop\_all MOUND\_OF\_RUBBLE\_TYPE • depop\_all ROCK\_MONSTROSITY\_TYPE • depop\_all STONE\_HEAP\_TYPE • depop\_all ENCRUSTED\_DIRT\_CLOUD\_TYPE • depop\_all PEREGRIN\_ROCKSKULL\_TYPE • depop |
| ResetSpawn · - | — | set\_timer "depop", 18000000 |
| ResetTimer · 336 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete id TriggerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete FORTIFICATION\_TYPE FortDeath |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.spawn MOUND\_OF\_RUBBLE\_TYPE RubbleSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.hp MOUND\_OF\_RUBBLE\_TYPE RubbleHpEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer MOUND\_OF\_RUBBLE\_TYPE RubbleTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.waypoint\_arrive MOUND\_OF\_RUBBLE\_TYPE RubbleWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.spawn STONEDESPAWN\_TYPE DespawnSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer STONEDESPAWN\_TYPE DespawnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete ROCK\_MONSTROSITY\_TYPE MonstrosityDeath |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete STONE\_HEAP\_TYPE HeapDeath |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete ENCRUSTED\_DIRT\_CLOUD\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete PEREGRIN\_ROCKSKULL\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.combat ENCRUSTED\_DIRT\_CLOUD\_TYPE BossCombat |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.combat PEREGRIN\_ROCKSKULL\_TYPE BossCombat |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer ENCRUSTED\_DIRT\_CLOUD\_TYPE BossTimer |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer PEREGRIN\_ROCKSKULL\_TYPE BossTimer |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.spawn STONERESET\_TYPE ResetSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer STONERESET\_TYPE ResetTimer |

## T02870

**Tantisala Jaggedtooth** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/Tantisala_Jaggedtooth.lua)

NPC candidates 218038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T02875

**Traps** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/Traps.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrapCombat · 21>49 | e.joined → TRAP\_SPAWNS\[myType\] | spawn2 t, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| TrapCombat · 21 | e.joined | depop\_with\_timer |
| MobSpawn · - | — | set\_timer "depop", 1200000 |
| MobTimer · 69 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.combat id TrapCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.spawn spawns\[1\] MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.spawn spawns\[2\] MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.combat spawns\[1\] MobCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.combat spawns\[2\] MobCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.timer spawns\[1\] MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Traps" Event.timer spawns\[2\] MobTimer |

## T02876

**VineRing** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/VineRing.lua)

NPC candidates 218019, 218362, 218363, 218364, 218420, 218396, 218389

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TaintedDeath · 41 | taintedKills == 3 | spawn2 vegdespawn · VEGDESPAWN\_TYPE, 0, 0, 485, -835, 33.752, 0 |
| TaintedDeath · 50 | taintedKills \>= 3 and taintedKills \<= 30 and taintedKills % 3 == 0 | spawn2 A\_Bloodthirsty\_Vegerog · BLOODTHIRSTY\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| TaintedDeath · 50>53 | taintedKills \>= 3 and taintedKills \<= 30 and taintedKills % 3 == 0 → taintedKills \< 30 | [L54 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/VineRing.lua#L54) creature, tainted, beasts, bodies, rises · variable |
| TaintedDeath · 58 | taintedKills \>= 30 and not elist:IsMobSpawnedByNpcTypeID(TAINTED\_TYPE) | [L73 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/VineRing.lua#L73) creature, another, crashes, tainted, beasts · variable |
| BloodthirstyDeath · 82 | not elist:IsMobSpawnedByNpcTypeID(BLOODTHIRSTY\_TYPE) | [L94 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/VineRing.lua#L94) Derugoak, Bloodwalker, trembles, defend, ground, shakes, temple · variable • spawn2 t, 0, 0, 483, -832, 39.376, 128 • MoveTo runX, runY, runZ, -1, true |
| BossSpawn · - | — | set\_timer "adds", 60000 |
| BossCombat · 105 | e.joined | set\_timer "drophate", 1000 • stop\_timer "depop\_adds" |
| BossCombat · 110 | otherwise | stop\_timer "drophate" • set\_timer "depop\_adds", 600000 |
| BossCombat · 110>120 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| BossTimer · 138 | e.timer == "adds" | [L154 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poeartha/encounters/VineRing.lua#L154) Derugoak, minions, summons, side • spawn2 A\_Mangled\_Vegerog · MANGLED\_TYPE, 0, 0, x + xOffset, y + yOffset, z+5, 0 |
| BossTimer · 156 | e.timer == "depop\_adds" | stop\_timer e.timer • depop\_all MANGLED\_TYPE |
| EventSuccess · - | — | depop\_all MANGLED\_TYPE |
| EventSuccess · - | — | depop\_all VEGDESPAWN\_TYPE |
| EventSuccess · - | — | spawn2 vegreset · VEGRESET\_TYPE, 0, 0, 485, -835, 33.752, 0 |
| EventSuccess · 168 | NPC.NPCTypeID == BOSS\_TYPE | depop\_with\_timer VEGEROG\_GUY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 3 |
| MangledSpawn · - | — | set\_timer "depop", 600000 |
| MangledTimer · 188 | e.timer == "depop" | depop |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 199 | e.timer == "depop" | depop\_all BLOODTHIRSTY\_TYPE • depop\_all BOSS\_TYPE • depop\_all FAKE\_BOSS\_TYPE • depop\_all MANGLED\_TYPE • depop |
| ResetSpawn · - | — | set\_timer "depop", 18000000 |
| ResetTimer · 223 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete TAINTED\_TYPE TaintedDeath |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete BLOODTHIRSTY\_TYPE BloodthirstyDeath |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn BOSS\_TYPE BossSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.combat BOSS\_TYPE BossCombat |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer BOSS\_TYPE BossTimer |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete BOSS\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn FAKE\_BOSS\_TYPE BossSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.combat FAKE\_BOSS\_TYPE BossCombat |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer FAKE\_BOSS\_TYPE BossTimer |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete FAKE\_BOSS\_TYPE EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn MANGLED\_TYPE MangledSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.combat MANGLED\_TYPE MangledCombat |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer MANGLED\_TYPE MangledTimer |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn VEGDESPAWN\_TYPE DespawnSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer VEGDESPAWN\_TYPE DespawnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn VEGRESET\_TYPE ResetSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer VEGRESET\_TYPE ResetTimer |


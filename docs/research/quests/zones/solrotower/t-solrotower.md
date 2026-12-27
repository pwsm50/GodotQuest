# Tower of Solusek Ro · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a flaming cauldron](#t04584) · [a focus of Sol](#t04585) · [A Planar Projection](#t04575) · [a warder of Arlyxir](#t04586) · [a warder of Dresolik](#t04587) · [a warder of Jiva](#t04588) · [a warder of Rizlona](#t04589) · [a warder of Xuzl](#t04590) · [Arlyxir](#t04576) · [Galremos](#t04577) · [Guardian of Dresolik](#t04578) · [Jiva](#t04579) · [JivaAdds](#t04591) · [player](#t04592) · [Rizlona](#t04574) · [Rizlona](#t04580) · [script init](#t04593) · [Solusek Ro](#t04581) · [The Protector of Dresolik](#t04582) · [Xuzl](#t04583)

## T04584

**a flaming cauldron** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/a_flaming_cauldron.lua)

NPC candidates 212410, 212411, 212412, 212413, 212414

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T04585

**a focus of Sol** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/a_focus_of_Sol.lua)

NPC candidates 212013

See the source for control flow or shared behavior.

## T04575

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail \| 2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 58>65>67 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and (not qglobals.pofire or qglobals.pofire ~= "2") → qglobals.pofire and qglobals.pofire == "1" and qglobals.zeks and qglobals.zeks == "7" | [L69 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/A_Planar_Projection.lua#L69) Miak, Searedsoul's, Plane, Fire, Lava, Tranquility, Element, adjustments, thoughts, access, portal, within • [L71 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/A_Planar_Projection.lua#L71) character, received, flag • set\_global "pofire", "2", 5, "F" |
| event\_say · 58>65>67>74 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and (not qglobals.pofire or qglobals.pofire ~= "2") → qglobals.pofire and qglobals.pofire == "1" and qglobals.zeks and qglobals.zeks == "7" → qglobals.cl\_solusek | delete\_global "cl\_solusek" |
| event\_say · 58>65>78 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and (not qglobals.pofire or qglobals.pofire ~= "2") → not qglobals.cl\_solusek | [L79 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/A_Planar_Projection.lua#L79) Planar, Projection, Solusek, existence, impressed, flickers, defeat, seems · hunt • [L81 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/A_Planar_Projection.lua#L81) checklist, received, flag • set\_global "cl\_solusek", "1", 5, "F" |

## T04586

**a warder of Arlyxir** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/a_warder_of_Arlyxir.lua)

NPC candidates 212416

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T04587

**a warder of Dresolik** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/a_warder_of_Dresolik.lua)

NPC candidates 212419

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T04588

**a warder of Jiva** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/a_warder_of_Jiva.lua)

NPC candidates 212417

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T04589

**a warder of Rizlona** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/a_warder_of_Rizlona.lua)

NPC candidates 212418

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T04590

**a warder of Xuzl** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/a_warder_of_Xuzl.lua)

NPC candidates 212415

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T04576

**Arlyxir** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Arlyxir.lua)

NPC candidates 212023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_flaming\_cauldron · 212411, 0, 0, 1607, 1891, 627, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Arlyxir · 212416, 0, 0, 1726, 1165, 624, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Arlyxir · 212416, 0, 0, 1713, 1207, 633, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Arlyxir · 212416, 0, 0, 1738, 1207, 633, 128 |
| event\_combat · 9 | e.joined | set\_timer "bounds", 6000 • set\_timer "heal", 750000 |
| event\_combat · 12 | otherwise | stop\_timer "bounds" • stop\_timer "heal" |
| event\_timer · 20>22 | e.timer == "bounds" → NPC.Y \< 1230 | CastSpell 2830, NPC.ID |
| event\_timer · 28 | e.timer == "heal" | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Arlyxir.lua#L29) immolated, flames, reborn • CastSpell 1281, NPC.Target.ID |

## T04577

**Galremos** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Galremos.lua)

NPC candidates 212033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnMagmite · - | — | spawn2 a\_magmite · 212397, 0, 0, x, y, z, 0 |
| event\_spawn · - | — | set\_next\_hp\_event 90 |
| event\_hp · - | — | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Galremos.lua#L13) smaller, begins, pieces, break |
| event\_hp · 15 | e.hp\_event == 90 | SpawnMagmite SpawnMagmite NPC.X, NPC.Y, NPC.Z, 1 • set\_next\_hp\_event 60 |
| event\_hp · 20 | e.hp\_event == 60 | SpawnMagmite SpawnMagmite NPC.X, NPC.Y, NPC.Z, 2 • set\_next\_hp\_event 35 |
| event\_hp · 25 | e.hp\_event == 35 | SpawnMagmite SpawnMagmite NPC.X, NPC.Y, NPC.Z, 1 • set\_next\_hp\_event 20 |
| event\_hp · 30 | e.hp\_event == 20 | SpawnMagmite SpawnMagmite NPC.X, NPC.Y, NPC.Z, 4 • set\_next\_hp\_event 5 |
| event\_hp · 35 | e.hp\_event == 5 | SpawnMagmite SpawnMagmite NPC.X, NPC.Y, NPC.Z, 6 |

## T04578

**Guardian of Dresolik** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Guardian_of_Dresolik.lua)

NPC candidates 212046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | SetTimer 1 |
| event\_death\_complete · 11 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212046) | unique\_spawn The\_Protector\_of\_Dresolik · 212408, 0, 0, 606, 1584, -152, 64 |
| event\_timer · 18>20 | e.timer == "bounds" → NPC.X \> 978 or NPC.X \< 558 | CastSpell 2830, NPC.ID |
| event\_combat · 31 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 33 | otherwise | stop\_timer "bounds" |

## T04579

**Jiva** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua)

NPC candidates 212014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L13) Makin |
| file · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L14) Adeel, assistance, require |
| file · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L15) Jiri, lend |
| file · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L16) Seif, side |
| file · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L17) Nabil |
| file · - | — | [L18 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L18) Aydin, knowledge, arcane, needed |
| file · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L19) Cemal, enchanted, ones |
| file · - | — | [L20 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L20) Fahim, elements, control, needed |
| event\_death\_complete · - | — | spawn2 a\_flaming\_cauldron · 212412, 0, 0, -2126, 105, -1100, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Jiva · 212417, 0, 0, -2211, -790, -1094, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Jiva · 212417, 0, 0, -2255, -790, -1094, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Jiva · 212417, 0, 0, -2301, -790, -1094, 128 |
| event\_combat · 33 | e.joined | set\_timer "adds", 45000 |
| event\_combat · 36 | otherwise | stop\_timer "adds" |
| event\_timer · 42 | e.timer == "adds" | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Jiva.lua#L48) variable • spawn2 TYPES\[add\], 0, 0, LOCS\[add\]\[1\], LOCS\[add\]\[2\], LOCS\[add\]\[3\], 0 |

## T04591

**JivaAdds** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/encounters/JivaAdds.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| EventSpawn · - | — | set\_timer "depop", 600000 |
| EventTimer · 10 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "JivaAdds" Event.combat id EventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "JivaAdds" Event.timer id EventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "JivaAdds" Event.spawn id EventSpawn |

## T04592

**player** · dialogue, quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 4>9 | door\_id == 44 or door\_id == 45 → not qglobals.sol\_room or qglobals.sol\_room ~= "11111" | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L10) across, scorch, runes, hand, lava |
| event\_click\_door · 4>12 | door\_id == 44 or door\_id == 45 → not qglobals.zeks or qglobals.zeks ~= "7" | [L13 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L13) experience, knowledge, prevents, passage, passing |
| event\_click\_door · 4>17 | door\_id == 44 or door\_id == 45 → not pass | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L18) portal, safely, lack, pass |
| event\_click\_door · 4 | door\_id == 44 or door\_id == 45 | MovePC 212, 0, -847, 244, 128 |
| event\_click\_door · 27>29 | door\_id == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212413) | [L34 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L34) cauldron, thoughts, burning, relaxed, place • [L35 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L35) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 27>36 | door\_id == 6 → otherwise | [L37 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L37) disoriented, become, flames, portal, pass |
| event\_click\_door · 40>42 | door\_id == 7 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212411) | [L47 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L47) knowledge, cauldron, burning, wealth, enter • [L48 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L48) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 40>49 | door\_id == 7 → otherwise | [L50 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L50) disoriented, become, flames, portal, pass |
| event\_click\_door · 53>55 | door\_id == 10 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212414) | [L60 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L60) cauldron, burning, energy, place, surge • [L61 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L61) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 53>62 | door\_id == 10 → otherwise | [L63 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L63) disoriented, become, flames, portal, pass |
| event\_click\_door · 66>68 | door\_id == 11 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212412) | [L73 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L73) cauldron, strength, burning, place, body • [L74 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L74) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 66>75 | door\_id == 11 → otherwise | [L76 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L76) disoriented, become, flames, portal, pass |
| event\_click\_door · 79>81 | door\_id == 12 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212410) | [L86 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L86) cauldron, burning, pulsing, arcane, wisdom • [L87 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L87) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 79>88 | door\_id == 12 → otherwise | [L89 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/player.lua#L89) disoriented, become, flames, portal, pass |
| event\_zone · 103 | e.zone\_id == 217 and NPC:HasZoneFlag(217) == false and eq.get\_qglobals(NPC).pofire and eq.get\_qglobals(NPC).pofire == "2" | SetZoneFlag 217 |

## T04574

**Rizlona** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/%23Rizlona.lua)

NPC candidates 212026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_flaming\_cauldron · 212413, 0, 0, -980, 2717, -908, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Rizlona · 212418, 0, 0, -1087, 2022, -902, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Rizlona · 212418, 0, 0, -1118, 2022, -902, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Rizlona · 212418, 0, 0, -1102, 1975, -914, 128 |
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 14>16 | e.timer == "bounds" → NPC.Y \< 2047 or NPC.Y \> 2538 | CastSpell 2830, NPC.ID |
| event\_timer · 24 | e.timer == "depop" | depop |
| event\_combat · 30 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 33 | otherwise | stop\_timer "bounds" |

## T04580

**Rizlona** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Rizlona.lua)

NPC candidates 212026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Rizlona · 212407, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_combat · 6 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 8 | otherwise | stop\_timer "bounds" |
| event\_timer · 15>17 | e.timer == "bounds" → NPC.Y \< 2047 or NPC.Y \> 2538 | CastSpell 2830, NPC.ID |

## T04593

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "JivaAdds" |

## T04581

**Solusek Ro** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Solusek_Ro.lua)

NPC candidates 212025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "anti\_cheat", 30000 |
| event\_combat · 4 | otherwise | stop\_timer "anti\_cheat" |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · 212420, 0, 0, 0, -815, 244, 128 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · 212420, e.killer.ID |

## T04582

**The Protector of Dresolik** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/The_Protector_of_Dresolik.lua)

NPC candidates 212408

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_flaming\_cauldron · 212414, 0, 0, 166, 1449, -68, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Dresolik · 212419, 0, 0, 976, 1918, -158, 64 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Dresolik · 212419, 0, 0, 1007, 1982, -158, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Dresolik · 212419, 0, 0, 1041, 1918, -158, 192 |
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 14>16 | e.timer == "bounds" → NPC.X \> 978 or NPC.X \< 558 | CastSpell 2830, NPC.ID |
| event\_timer · 23 | e.timer == "depop" | depop |
| event\_combat · 29 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 32 | otherwise | stop\_timer "bounds" |

## T04583

**Xuzl** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Xuzl.lua)

NPC candidates 212055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_flaming\_cauldron · 212410, 0, 0, 1780, -336, 339, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Xuzl · 212415, 0, 0, 1837, -1040, 297, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Xuzl · 212415, 0, 0, 1880, -1091, 297, 192 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Xuzl · 212415, 0, 0, 1800, -1091, 297, 64 |
| event\_combat · 9 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 11 | otherwise | stop\_timer "bounds" |
| event\_timer · 18>20 | e.timer == "bounds" → NPC.Y \< -914 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/solrotower/Xuzl.lua#L21) conjurings, distract, bellows, voice, deep • CastSpell 2830, NPC.ID |


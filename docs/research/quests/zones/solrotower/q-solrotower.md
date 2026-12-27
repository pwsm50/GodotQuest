# Tower of Solusek Ro · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a flaming cauldron](#q04833) · [a focus of Sol](#q04834) · [A Planar Projection](#q04824) · [a warder of Arlyxir](#q04835) · [a warder of Dresolik](#q04836) · [a warder of Jiva](#q04837) · [a warder of Rizlona](#q04838) · [a warder of Xuzl](#q04839) · [Arlyxir](#q04825) · [Galremos](#q04826) · [Guardian of Dresolik](#q04827) · [Jiva](#q04828) · [JivaAdds](#q04840) · [player](#q04841) · [Rizlona](#q04823) · [Rizlona](#q04829) · [script init](#q04842) · [Solusek Ro](#q04830) · [The Protector of Dresolik](#q04831) · [Xuzl](#q04832)

## Q04833

**a flaming cauldron** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/a_flaming_cauldron.lua)

NPC candidates 212410, 212411, 212412, 212413, 212414

Source text matches [T04584](../../zones/solrotower/t-solrotower.md#t04584). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04834

**a focus of Sol** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/a_focus_of_Sol.lua)

NPC candidates 212013

Source text matches [T04585](../../zones/solrotower/t-solrotower.md#t04585). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04824

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail \| 2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_say · 27>31>33 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and (not qglobals.pofire or qglobals.pofire ~= "2") → qglobals.pofire == "1" and qglobals.zeks == "7" | [L35 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/A_Planar_Projection.lua#L35) Miak, Searedsoul's, Plane, Fire, Lava, Tranquility, Element, adjustments, thoughts, access, portal, within • [L37 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/A_Planar_Projection.lua#L37) character, received, flag • set\_global "pofire", "2", 5, "F" |
| event\_say · 27>31>33>40 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and (not qglobals.pofire or qglobals.pofire ~= "2") → qglobals.pofire == "1" and qglobals.zeks == "7" → qglobals.cl\_solusek | delete\_global "cl\_solusek" |
| event\_say · 27>31>44 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and (not qglobals.pofire or qglobals.pofire ~= "2") → not qglobals.cl\_solusek | [L45 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/A_Planar_Projection.lua#L45) Planar, Projection, Solusek, existence, impressed, flickers, defeat, seems · hunt • [L47 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/A_Planar_Projection.lua#L47) checklist, received, flag • set\_global "cl\_solusek", "1", 5, "F" |

## Q04835

**a warder of Arlyxir** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/a_warder_of_Arlyxir.lua)

NPC candidates 212416

Source text matches [T04586](../../zones/solrotower/t-solrotower.md#t04586). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04836

**a warder of Dresolik** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/a_warder_of_Dresolik.lua)

NPC candidates 212419

Source text matches [T04587](../../zones/solrotower/t-solrotower.md#t04587). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04837

**a warder of Jiva** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/a_warder_of_Jiva.lua)

NPC candidates 212417

Source text matches [T04588](../../zones/solrotower/t-solrotower.md#t04588). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04838

**a warder of Rizlona** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/a_warder_of_Rizlona.lua)

NPC candidates 212418

Source text matches [T04589](../../zones/solrotower/t-solrotower.md#t04589). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04839

**a warder of Xuzl** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/a_warder_of_Xuzl.lua)

NPC candidates 212415

Source text matches [T04590](../../zones/solrotower/t-solrotower.md#t04590). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04825

**Arlyxir** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/Arlyxir.lua)

NPC candidates 212023

Source text matches [T04576](../../zones/solrotower/t-solrotower.md#t04576). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04826

**Galremos** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/Galremos.lua)

NPC candidates 212033

Source text matches [T04577](../../zones/solrotower/t-solrotower.md#t04577). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04827

**Guardian of Dresolik** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/Guardian_of_Dresolik.lua)

NPC candidates 212046

Source text matches [T04578](../../zones/solrotower/t-solrotower.md#t04578). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04828

**Jiva** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/Jiva.lua)

NPC candidates 212014

Source text matches [T04579](../../zones/solrotower/t-solrotower.md#t04579). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04840

**JivaAdds** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/encounters/JivaAdds.lua)

Source text matches [T04591](../../zones/solrotower/t-solrotower.md#t04591). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04841

**player** · dialogue, quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 6>12 | door\_id == 44 or door\_id == 45 → not borrowed and (not qglobals.sol\_room or qglobals.sol\_room ~= "11111") | [L13 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L13) across, scorch, runes, hand, lava |
| event\_click\_door · 6>15 | door\_id == 44 or door\_id == 45 → not borrowed and (not qglobals.zeks or qglobals.zeks ~= "7") | [L16 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L16) experience, knowledge, prevents, passage, passing |
| event\_click\_door · 6>20 | door\_id == 44 or door\_id == 45 → not pass | [L21 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L21) portal, safely, lack, pass |
| event\_click\_door · 6 | door\_id == 44 or door\_id == 45 | MovePC 212, 0, -847, 244, 128 |
| event\_click\_door · 30>32 | door\_id == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212413) | [L37 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L37) cauldron, thoughts, burning, relaxed, place • [L38 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L38) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 30>39 | door\_id == 6 → otherwise | [L40 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L40) disoriented, become, flames, portal, pass |
| event\_click\_door · 43>45 | door\_id == 7 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212411) | [L50 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L50) knowledge, cauldron, burning, wealth, enter • [L51 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L51) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 43>52 | door\_id == 7 → otherwise | [L53 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L53) disoriented, become, flames, portal, pass |
| event\_click\_door · 56>58 | door\_id == 10 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212414) | [L63 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L63) cauldron, burning, energy, place, surge • [L64 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L64) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 56>65 | door\_id == 10 → otherwise | [L66 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L66) disoriented, become, flames, portal, pass |
| event\_click\_door · 69>71 | door\_id == 11 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212412) | [L76 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L76) cauldron, strength, burning, place, body • [L77 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L77) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 69>78 | door\_id == 11 → otherwise | [L79 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L79) disoriented, become, flames, portal, pass |
| event\_click\_door · 82>84 | door\_id == 12 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(212410) | [L89 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L89) cauldron, burning, pulsing, arcane, wisdom • [L90 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L90) character, received, flag • set\_global "sol\_room", newGlobal, 5, "F" |
| event\_click\_door · 82>91 | door\_id == 12 → otherwise | [L92 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/player.lua#L92) disoriented, become, flames, portal, pass |
| event\_zone · 106 | e.zone\_id == 217 and NPC:HasZoneFlag(217) == false and eq.get\_qglobals(NPC).pofire and eq.get\_qglobals(NPC).pofire == "2" | SetZoneFlag 217 |

## Q04823

**Rizlona** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/%23Rizlona.lua)

NPC candidates 212026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_flaming\_cauldron · 212413, 0, 0, -980, 2717, -908, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Rizlona · 212418, 0, 0, -1087, 2022, -902, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Rizlona · 212418, 0, 0, -1118, 2022, -902, 128 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Rizlona · 212418, 0, 0, -1102, 1975, -914, 128 |
| event\_spawn · - | — | set\_timer "depop", 9000000 |
| event\_timer · 16>18 | e.timer == "bounds" → NPC.Y \< 2047 or NPC.Y \> 2538 | CastSpell 2830, NPC.ID |
| event\_timer · 26 | e.timer == "depop" | SetTimer 600000 • depop |
| event\_combat · 34 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 37 | otherwise | stop\_timer "bounds" |

## Q04829

**Rizlona** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/Rizlona.lua)

NPC candidates 212026

Source text matches [T04580](../../zones/solrotower/t-solrotower.md#t04580). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04842

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/script_init.lua)

Source text matches [T04593](../../zones/solrotower/t-solrotower.md#t04593). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04830

**Solusek Ro** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/Solusek_Ro.lua)

NPC candidates 212025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "anti\_cheat", 30000 |
| event\_combat · 6 | otherwise | stop\_timer "anti\_cheat" |

## Q04831

**The Protector of Dresolik** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/The_Protector_of_Dresolik.lua)

NPC candidates 212408

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_flaming\_cauldron · 212414, 0, 0, 166, 1449, -68, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Dresolik · 212419, 0, 0, 976, 1918, -158, 64 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Dresolik · 212419, 0, 0, 1007, 1982, -158, 0 |
| event\_death\_complete · - | — | spawn2 a\_warder\_of\_Dresolik · 212419, 0, 0, 1041, 1918, -158, 192 |
| event\_spawn · - | — | set\_timer "depop", 9000000 |
| event\_timer · 16>18 | e.timer == "bounds" → NPC.X \> 978 or NPC.X \< 558 | CastSpell 2830, NPC.ID |
| event\_timer · 25 | e.timer == "depop" | SetTimer 600000 • depop |
| event\_combat · 36 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 39 | otherwise | stop\_timer "bounds" |

## Q04832

**Xuzl** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/solrotower/Xuzl.lua)

NPC candidates 212055

Source text matches [T04583](../../zones/solrotower/t-solrotower.md#t04583). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


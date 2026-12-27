# Eastern Plains of Karana (`eastkarana`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 213 | 221 |
| Path grids | 11 (114 waypoints) | 135 |
| Same place within 5 units | 38 | |
| Groups with several entries | 20 of 51 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 9 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 99, mob 76, merchant 12, named 9, questNpc 9, guard 8.

Respawn seconds in TAKP: 400 (191), 360 (12), 580 (5), 7200 (3), 40 (1), 400 ± 30 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 210 of 213 TAKP points. The next best convention supports 52. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 16 have geometry overhead, and 212 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/easternkarana.html) (text 03/13/01, map 09/03/01). Listed types with no name match in either database: Bullhorn Snake. Listed notable NPCs with no match: Chief SaNre'Rexxa, Grennix Mucktail, Jairn.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Eastern_Plains_of_Karana) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 400 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Paulina | 15054 | 45 | -731, -193, 9 | - |
| Bradly | 15063 | 45 | -857, -99, 18 | - |
| Julie | 15064 | 45 | -890, -136, 15 | - |
| Stace | 15065 | 45 | 1228, -2644, 8 | - |
| Sorn | 15066 | 45 | 1198, -2633, 8 | - |
| Bryan | 15067 | 45 | -885, -11, 14 | - |
| Tanrak | 15068 | 45 | 1531, -2678, 5 | - |
| Merchant Silvia | 15069 | 45 | 1309, -2502, 11 | - |
| Sharna | 15071 | 45 | -3789, -2398, -43 | - |
| Iago | 15072 | 45 | -694, -133, 4 | - |
| Lucetta | 15073 | 45 | 1306, -2756, 10 | - |
| Balthazar | 15074 | 45 | 1328, -2721, 10 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Viola | 15001 | 35 | 1477, -2660, 4; 1324, -2681, 2 | - |
| Guard Boyet | 15003 | 35 | -957, -91, 17; -636, -52, 4; -640, -268, 10 | - |
| Guard Sebastian | 15004 | 35 | 1477, -2660, 4; 1324, -2681, 2 | - |
| Guard Silvia | 15005 | 35 | 1477, -2660, 4; 1324, -2681, 2 | - |
| Guard Iris | 15006 | 35 | 1477, -2660, 4; 1324, -2681, 2 | - |
| Guard Cloten | 15047 | 35 | -957, -91, 17; -636, -52, 4 | - |
| Guard Titan | 15057 | 35 | -3546, -2308, 4 | 5 |
| Guard Philip | 15058 | 35 | -1137, 149, 4 | - |
| Guard Peter | 15060 | 35 | -3546, -2308, 4 | 5 |
| Guard Alonso | 15076 | 35 | 1324, -2681, 2 | - |
| Guard Juno | 15113 | 35 | 1477, -2660, 4 | - |
| Guard Beatrice | 15123 | 35 | -640, -268, 10 | - |
| Guard Celia | 15124 | 35 | -640, -268, 10 | - |
| Guard Sara | 15141 | 35 | -957, -91, 17; -636, -52, 4 | - |
| Guard Miranda | 15146 | 35 | 1477, -2660, 4 | - |
| Guard Gonlo | 15152 | 35 | 1324, -2681, 2 | - |
| Guard Calin | 15155 | 35 | 1477, -2660, 4 | - |
| Guard Angus | 15157 | 35 | -957, -91, 17; -636, -52, 4 | - |
| Guard Tubal | 15163 | 35 | -3563, -2003, 4 | 5 |
| Guard Diana | 15175 | 35 | -594, -24, 4 | - |
| Guard Mercyl | 15181 | 35 | -3563, -2003, 4; -3546, -2308, 4 | 5 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Theoris Bladespur | 15034 | 32 | -1274, 20, 17 | 2 |
| Tholris | 15043 | 51 | -3661, -1597, -19 | - |
| Althele | 15044 | 60 | -3657, -1592, -17 | - |
| Sir Morgan | 15045 | 30 | -14, 202, 4 | 3 |
| Ganelorn Oast | 15056 | 50 | -3458, -1782, 3 | 6 |
| Felodius Sworddancer | 15059 | 55 | -298, -3147, 10 | - |
| Tenal Redblade | 15077 | 50 | -3254, -7467, 4 | - |
| Squire Wimbley | 15103 | 20 | -21, 863, -36 | - |
| Milea Clothspinner | 15118 | 14-15 | -1799, -6072, 6 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a carrion spider | animal | 15100 | 10-12 | 98 |
| a silvermist wolf | animal | 15010 | 8-10 | 69 |
| a dark stalker | mob | 15020 | 15-17 | 69 |
| a bullnose snake | animal | 15029 | 7-9 | 69 |
| a griffawn | mob | 15038 | 13-17 | 69 |
| a lioness matriarch | animal | 15083 | 10-12 | 69 |
| a lion patriarch | animal | 15101 | 12-14 | 69 |
| a lioness | animal | 15207 | 6-8 | 69 |
| a lion | animal | 15211 | 8-10 | 69 |
| a chasm crawler | mob | 15007 | 11-13 | 40 |
| a crag spider | animal | 15205 | 18-20 | 33 |
| a gorge hound | mob | 15030 | 15-17 | 25 |
| a willowisp | mob | 15031 | 9-11 | 25 |
| an evil eye | mob | 15135 | 17-19 | 25 |
| a gnoll reaver | mob | 15002 | 13-15 | 20 |
| an undead reaver | mob | 15099 | 15-17 | 20 |
| a war wolf | animal | 15011 | 10-12 | 17 |
| a spirit stalker | mob | 15221 | 12-16 | 17 |
| a hill giant | mob | 15062 | 33-35 | 15 |
| a griffon | mob | 15222 | 33-37 | 11 |
| a cyclops | mob | 15226 | 28-32 | 11 |
| a bandit | mob | 15129, 15218, 15219, 15227, 15228, 15229, 15230 | 9-12 | 7 |
| a brigand | mob | 15231 | 14-16 | 7 |
| a highwayman | mob | 15013, 15014, 15015, 15016 | 9-16 | 5 |
| twisted ajrah treant | mob | 15224 | 20-20 | 4 |
| a druid | mob | 15008, 15009, 15012, 15121, 15215, 15216 | 25-27 | 3 |
| a farmer | mob | 15114, 15213 | 5-7 | 3 |
| a treant | mob | 15223 | 23-27 | 3 |
| a rogue lion | animal | 15082 | 11-13 | 1 |
| a fisherman | mob | 15125 | 5-7 | 1 |
| a fisherwoman | mob | 15126 | 5-7 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Guard Viola | 35-35 | stationaryPlaceholder | g15113: 329584 | Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Guard Juno 14, Guard Miranda 15, Guard Calin 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Guard Viola | 35-35 | stationaryPlaceholder | g15148: 329585 | Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Guard Alonso 14, Adrian 15, Guard Gonlo 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Guard Boyet | 35-35 | stationaryPlaceholder | g15141: 329582, 329583 | Guard Cloten 25, Guard Sara 25, Guard Angus 25 | 25 | 0.25 | 400 | - | emulator data only, low |
| Guard Boyet | 35-35 | stationaryPlaceholder | g222252: 368000 | Guard Beatrice 25, Guard Celia 25, Aagron 25 | 25 | 0.12 | 400 | - | emulator data only, low |
| Guard Sebastian | 35-35 | stationaryPlaceholder | g15113: 329584 | Guard Viola 14, Guard Silvia 14, Guard Iris 14, Guard Juno 14, Guard Miranda 15, Guard Calin 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Guard Sebastian | 35-35 | stationaryPlaceholder | g15148: 329585 | Guard Viola 14, Guard Silvia 14, Guard Iris 14, Guard Alonso 14, Adrian 15, Guard Gonlo 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Guard Silvia | 35-35 | stationaryPlaceholder | g15113: 329584 | Guard Viola 14, Guard Sebastian 14, Guard Iris 14, Guard Juno 14, Guard Miranda 15, Guard Calin 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Guard Silvia | 35-35 | stationaryPlaceholder | g15148: 329585 | Guard Viola 14, Guard Sebastian 14, Guard Iris 14, Guard Alonso 14, Adrian 15, Guard Gonlo 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Guard Iris | 35-35 | stationaryPlaceholder | g15113: 329584 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Juno 14, Guard Miranda 15, Guard Calin 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Guard Iris | 35-35 | stationaryPlaceholder | g15148: 329585 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Alonso 14, Adrian 15, Guard Gonlo 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Tallus Holton | 15-15 | fixed | g15024: 329485 |  | 100 | 0.49 | 400 | 1 | partly corroborated, low |
| Fang | 51-51 | fixed (later era) | g15042: 329482 |  | 100 | 0 | 7200 | - | emulator data only, low |
| Tholris | 51-51 | fixed (later era) | g15043: 329483 |  | 100 | 0 | 7200 | - | emulator data only, low |
| Althele | 60-60 | fixed (later era) | g15044: 329484 |  | 100 | 0 | 7200 | - | emulator data only, low |
| Guard Cloten | 35-35 | stationaryPlaceholder | g15141: 329582, 329583 | Guard Boyet 25, Guard Sara 25, Guard Angus 25 | 25 | 0.25 | 400 | - | emulator data only, low |
| Broon | 23-23 | fixed (later era) | g15051: 329557 |  | 100 | 0 | 360 | 19 | partly corroborated, low |
| Guard Titan | 35-35 | roamingPlaceholder | g15057: 329580 | Guard Peter 33, Guard Mercyl 34 | 33 | 0.16 | 400 | 5 | emulator data only, low |
| Guard Peter | 35-35 | roamingPlaceholder | g15057: 329580 | Guard Titan 33, Guard Mercyl 34 | 33 | 0.16 | 400 | 5 | emulator data only, low |
| Leon | 35-35 | fixed | g15075: 329581 |  | 100 | 0.49 | 400 | - | emulator data only, low |
| Guard Alonso | 35-35 | stationaryPlaceholder | g15148: 329585 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Adrian 15, Guard Gonlo 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Grenix Mucktail | 10-12 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5, Burah Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Nre`Loxe Mucktail | 12-14 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5, Burah Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Vexven Mucktail | 14-16 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5, Burah Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | partly corroborated, low |
| Chief SaNre`Rexsa | 21-21 | roamingPlaceholder | g15082: 329417, 329439, 329446 and 8 more | a chasm crawler 50, a hill giant 25, a griffon 10, a cyclops 10 | 5 | 0.27 | 400 | - | emulator data only, low |
| Guard Juno | 35-35 | stationaryPlaceholder | g15113: 329584 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Guard Miranda 15, Guard Calin 15 | 14 | 0.07 | 400 | - | emulator data only, low |
| Shalena Roan | 13-17 | fixed | g15122: 329574 |  | 100 | 0.49 | 400 | - | emulator data only, low |
| Guard Beatrice | 35-35 | stationaryPlaceholder | g222252: 368000 | Guard Boyet 25, Guard Celia 25, Aagron 25 | 25 | 0.12 | 400 | - | emulator data only, low |
| Guard Celia | 35-35 | stationaryPlaceholder | g222252: 368000 | Guard Boyet 25, Guard Beatrice 25, Aagron 25 | 25 | 0.12 | 400 | - | emulator data only, low |
| Hibber Mucktail | 9-11 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Beanu Mucktail 5, Hukex Mucktail 5, Burah Mucktail 5 and 14 more | 4 | 0.06 | 360 | - | emulator data only, low |
| Guard Sara | 35-35 | stationaryPlaceholder | g15141: 329582, 329583 | Guard Boyet 25, Guard Cloten 25, Guard Angus 25 | 25 | 0.25 | 400 | - | emulator data only, low |
| Guard Miranda | 35-35 | stationaryPlaceholder | g15113: 329584 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Guard Juno 14, Guard Calin 15 | 15 | 0.07 | 400 | - | emulator data only, low |
| Adrian | 35-35 | stationaryPlaceholder | g15148: 329585 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Guard Alonso 14, Guard Gonlo 15 | 15 | 0.07 | 400 | - | emulator data only, low |
| Guard Gonlo | 35-35 | stationaryPlaceholder | g15148: 329585 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Guard Alonso 14, Adrian 15 | 15 | 0.07 | 400 | - | emulator data only, low |
| Guard Calin | 35-35 | stationaryPlaceholder | g15113: 329584 | Guard Viola 14, Guard Sebastian 14, Guard Silvia 14, Guard Iris 14, Guard Juno 14, Guard Miranda 15 | 15 | 0.07 | 400 | - | emulator data only, low |
| Guard Angus | 35-35 | stationaryPlaceholder | g15141: 329582, 329583 | Guard Boyet 25, Guard Cloten 25, Guard Sara 25 | 25 | 0.25 | 400 | - | emulator data only, low |
| Guard Tubal | 35-35 | roamingPlaceholder | g15163: 329560 | Guard Mercyl 50 | 50 | 0.25 | 400 | 5 | emulator data only, low |
| Beanu Mucktail | 8-10 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Hukex Mucktail 5, Burah Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Hukex Mucktail | 15-17 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Burah Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Tarbul Earthstrider | 48-48 | roamingPlaceholder (later era) | g225746: 329477 | a rogue lion 95 | 5 | 0 | 40 | 17 | partly corroborated, low |
| Guard Mercyl | 35-35 | roamingPlaceholder | g15163: 329560 | Guard Tubal 50 | 50 | 0.25 | 400 | 5 | emulator data only, low |
| Guard Mercyl | 35-35 | roamingPlaceholder | g15057: 329580 | Guard Titan 33, Guard Peter 33 | 34 | 0.17 | 400 | 5 | emulator data only, low |
| a treant | 23-27 | roamingPlaceholder | g15121: 329561, 329562, 329563 | a druid 10, a druid 10, a druid 10, a druid 10, a druid 10, a druid 10 | 40 | 0.59 | 400 | 18 | emulator data only, low |
| twisted ajrah treant | 20-20 | roamingPlaceholder | g15030: 329408, 329445, 329457 and 1 more | a gnoll reaver 25, a chasm crawler 8, a war wolf 5, a gorge hound 44, a willowisp 5, a hill giant 1 and 4 more | 1 | 0.02 | 400 | - | emulator data only, low |
| Splintered Claw | 20-20 | roamingPlaceholder | g15002: 329419, 329422, 329427 | a gnoll reaver 100, an undead reaver 97 | 1-4h: 3; 5-18h: 0; 19-24h: 3 |  | 400 | 8, 9, 10 | partly corroborated, low |
| Burah Mucktail | 8-10 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Klage Mucktail | 8-10 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Mechi Mucktail | 9-11 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Nra`Vren Mucktail | 12-14 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Nre`Glega Mucktail | 12-14 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Canik Mucktail | 10-12 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Emhu Mucktail | 8-10 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | partly corroborated, low |
| Jekca Mucktail | 10-12 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Nra`Brox Mucktail | 15-17 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 1 | 0.01 | 360 | - | emulator data only, low |
| Olixen Mucktail | 8-10 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Plur Mucktail | 14-16 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Prark Mucktail | 12-14 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Rheg Mucktail | 8-10 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Tregil Mucktail | 10-12 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Yahg Mucktail | 8-10 | stationaryPlaceholder | g222250: 329401, 367998, 367999 | Grenix Mucktail 5, Nre`Loxe Mucktail 5, Vexven Mucktail 5, Hibber Mucktail 4, Beanu Mucktail 5, Hukex Mucktail 5 and 14 more | 5 | 0.07 | 360 | - | emulator data only, low |
| Aagron | 35-35 | stationaryPlaceholder | g222252: 368000 | Guard Boyet 25, Guard Beatrice 25, Guard Celia 25 | 25 | 0.12 | 400 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: eastkarana/Althele.lua:16 | Sionae (15178) | -1595, -2595, 4 | 0 |
| takp-quests: eastkarana/Broon.lua:14 | unresolved (computed) | 807, 2105, 135 | 7 |
| takp-quests: eastkarana/Ganelorn_Oast.lua:25 | Vance Bearstalker (15183) | -800, -2712, 15.6 | 0 |
| takp-quests: eastkarana/Milea_Clothspinner.lua:35 | Guard Elias (15193) | -5521, -1870, 3 | 11 |
| takp-quests: eastkarana/Nuien.lua:16 | Teloa (15170) | -2854, -3840, 126.5 | 0 |
| takp-quests: eastkarana/Sionae.lua:16 | Nuien (15167) | 300, -3657, 3 | 0 |
| takp-quests: eastkarana/Teloa.lua:18 | Dark Elf Corruptor (15153) | -996, -1529, 354 | 14 |
| takp-quests: eastkarana/Teloa.lua:19 | Dark Elf Reaver (15150) | -1090, -1529, 355.4 | 13 |
| takp-quests: eastkarana/Teloa.lua:20 | Dark Elf Reaver (15000) | -1063, -1490, 367.5 | 15 |
| peq-quests: eastkarana/Althele.pl:56 | Sionae (15178) | -1595, -2595, 3.2 | 0 |
| peq-quests: eastkarana/Althele.pl:134 | Dark Elf Corruptor (15153) | -996, -1529, 354 | 0 |
| peq-quests: eastkarana/Althele.pl:135 | Dark Elf Reaver (15150) | -1090, -1529, 355.4 | 0 |
| peq-quests: eastkarana/Althele.pl:136 | Dark Elf Reaver (15150) | -1063, -1490, 367.5 | 0 |
| peq-quests: eastkarana/Broon.lua:2 | unresolved (151562) | ?, ?, ? | - |
| peq-quests: eastkarana/Broon.lua:6 | unresolved (151562) | ?, ?, ? | - |
| peq-quests: eastkarana/Ganelorn_Oast.lua:30 | Vance Bearstalker (15183) | -800, -2712, 15.6 | 0 |
| peq-quests: eastkarana/Milea_Clothspinner.lua:21 | Guard Elias (15193) | -5521, -1870, 3 | 135 |
| peq-quests: eastkarana/Nuien.pl:11 | Teloa (15170) | -2854, -3840, 126.5 | 0 |
| peq-quests: eastkarana/Nuien.pl:29 | Nuien (15167) | -1590, -3671, -18 | 0 |
| peq-quests: eastkarana/Sionae.pl:12 | Nuien (15167) | 300, -3657, 3 | 0 |
| peq-quests: eastkarana/Sionae.pl:30 | Sionae (15178) | -1584, -3669, -18 | 0 |
| peq-quests: eastkarana/Teloa.pl:31 | Teloa (15170) | -1597, -3670, -18 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 8 | random | picks any other waypoint | 5 | 739 | none | 1 |
| 9 | random | picks any other waypoint | 5 | 609 | none | 1 |
| 10 | random | picks any other waypoint | 5 | 779 | 3 | 1 |
| 17 | random | picks any other waypoint | 45 | 2299 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 3 | 1101 | none | 1 |
| 2 | random | picks any other waypoint | 9 | 4852 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 3 | 95 | none | 1 |
| 19 | patrol | reverses at each end | 20 | 1378 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 11 | 2959 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 4 | 631 | none | 2 |
| 18 | circular | after the last waypoint it goes to the first | 4 | 55 | none | 3 |

## Problems found

floorMismatch 3, offMesh 4. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.

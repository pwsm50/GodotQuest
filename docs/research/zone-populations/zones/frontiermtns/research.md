# Frontier Mountains · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

For the named cycle compare groups, roaming bounds, script signals and limits together. Killing an unrelated giant is not evidence that every named independently rerolls.

## Evidence comparison

70 of 327 TAKP points have a ProjectEQ position within five units. ProjectEQ has 332 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 2 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/frontiermtns.html) has a text date of 03/06/01. The roster comparison found 32 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Goblin Herb Collector, Goblin Trail Blazer, Goblin Chieftain, Goblin Headhunter, Goblin Dustscryer, Wandering Stonehealer, Overseer Miklik, Diseased Brute, Drake Tamer, Sarnak Bloodbinder, Sarnak Rebel, Eldrak Howlingbear.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Eldak Howlingbear | takp:g92043 | fixed | 1 | 100 | — |
| a goblin dirttracer | takp:g223125 | roamingPlaceholder | 1 | 33 | a goblin whipcracker ×33, a goblin dirtcaller ×34 |
| Thuuga Dengible | takp:g92081 | fixed | 1 | 100 | — |
| Snaorf | takp:g92133 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- 92198 · [frontiermtns/#a_goblin_whipcracker.lua L7](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/frontiermtns/%23a_goblin_whipcracker.lua#L7) · unique_spawn · grid 0
- 92199 · [frontiermtns/#a_goblin_whipcracker.lua L8](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/frontiermtns/%23a_goblin_whipcracker.lua#L8) · unique_spawn · grid 0
- 92200 · [frontiermtns/#a_goblin_whipcracker.lua L9](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/frontiermtns/%23a_goblin_whipcracker.lua#L9) · unique_spawn · grid 0
- 92185 · [frontiermtns/an_angry_goblin.pl L23](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/frontiermtns/an_angry_goblin.pl#L23) · unique_spawn · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 19 | random | 1 | 3 | -1349, -593, -124.1 | 66 |
| 23 | random | 1 | 4 | -1018, -336, -125.5 | 171 |
| 30 | random | 1 | 10 | 1027, -981, -189 | 2112 |
| 5 | patrol | 1 | 14 | -625, -2806, -483.1 | 82 |
| 4 | random | 1 | 5 | -2323, 916, -34.1 | 49 |
| 3 | patrol | 1 | 8 | -2331, 918, -34.1 | 110 |
| 2 | random | 1 | 5 | -2681, 795, -1.1 | 61 |
| 1 | random | 1 | 7 | -2941, 801, -7.1 | 67 |
| 7 | patrol | 1 | 20 | 2759, 2964, 293.2 | 275 |
| 6 | patrol | 1 | 7 | 2775, 3468, 322.6 | 227 |
| 8 | random | 1 | 4 | 1972, -1611, -376.2 | 74 |
| 9 | patrol | 1 | 10 | 1959, -1646, -376.8 | 87 |
| 13 | random | 1 | 5 | 1717, -1786, -376.2 | 28 |
| 12 | patrol | 1 | 9 | 1799, -1971, -390.8 | 67 |
| 14 | patrol | 1 | 10 | 1674, -2170, -434.5 | 98 |
| 10 | random | 1 | 6 | 2132, -1894, -388.9 | 140 |
| 15 | patrol | 1 | 25 | 244, 120, -263.2 | 399 |
| 16 | patrol | 1 | 16 | 219, -35, -234.8 | 380 |
| 21 | patrol | 1 | 10 | -930, -740, -124.1 | 342 |
| 22 | random | 1 | 6 | -1057, -332, -125.5 | 365 |
| 26 | patrol | 1 | 18 | -802, -583, -126.2 | 466 |
| 24 | patrol | 1 | 7 | -831, -309, -125.6 | 473 |
| 20 | random | 1 | 3 | -1108, -679, -124.1 | 61 |
| 25 | patrol | 1 | 7 | -1188, -280, -125.5 | 306 |
| 18 | random | 1 | 4 | -1074, -12, -125.4 | 27 |
| 17 | random | 1 | 3 | -886, -47, -125.4 | 78 |
| 11 | patrol | 1 | 20 | 2113, -1897, -384.1 | 83 |

Check 39 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 3, floorMismatch 215.

## Encounter override

[TAKP encounter registration and event handlers](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/encounters/FMCycle.lua) govern the following behavior independently of the static weights. Confirm that the encounter is loaded before applying it.

Controller 92042 starts a five-second timer. The timer picks one of three stages independently for each chain. Each registered death immediately starts the next stage in its chain.

1. Goblins SE → giants SW → burynai NW → goblins SE.
2. Brutes SE → miscellaneous SW → sarnaks NW → brutes SE.

The two mountain giant hillocks have different IDs. Killing 92055 advances the first chain, while 92057 advances the second. Never infer a trigger from the displayed name. Each stage chooses one of six positions and uses grid 28. The 55% default and 45% alternate branch are independent of the position roll. Individual percentages below assume uniform selection inside ChooseRandom.

### GOBLINS

a goblin raider (92011) carries 55%. Each of the 9 alternatives carries approximately 5.000% per visit.

Rockwolf (92004), a goblin dustscryer (92009), Blugtigin (92012), goblin iksar slayer (92020), a goblin chieftain (92021), a goblin herbcollector (92022), a goblin trailblazer (92023), a wandering stonehealer (92024), a goblin headhunter (92197).

Server coordinates in descending location-roll order — (-3247,-2839,-376) · (-1417,-3093,-435) · (-1682,-2082,-370) · (-2320,-2071,55) · (-2255,-2642,-425) · (-2812,-2431,-420).

### GIANTS

a mountain giant hillock (92055) carries 55%. Each of the 5 alternatives carries approximately 9.000% per visit.

mountain giant prospector (92030), Gromlok (92025), Krenlek (92028), Overseer Miklek (92031), Goblinstomper (92018).

Server coordinates in descending location-roll order — (504,-3191,-499) · (3088,-549,-70) · (3043,48,-35) · (2297,-288,-70) · (1483,226,-45) · (1083,-604,-165).

### BURYNAIS

a Burynai miner (92010) carries 55%. Each of the 7 alternatives carries approximately 6.429% per visit.

Burynai treasure seeker (92003), Burynai grand cenobite (92013), Bonedigger (92008), Stonegrinder (92034), Gemeye (92017), Dustback (92145), Eboneyes (92015).

Server coordinates in descending location-roll order — (3006,1960,233) · (2430,1534,240) · (2770,2088,170) · (2172,2830,270) · (3333,2794,180) · (3449,1924,170).

### BRUTES

a gorging brute (92056) carries 55%. Each of the 5 alternatives carries approximately 9.000% per visit.

Boogoog (92176), a berserk brute (92036), a diseased brute (92037), a mangy brute (92038), a rabid brute (92039).

Server coordinates in descending location-roll order — (-3247,-2839,-376) · (-1417,-3093,-435) · (-1682,-2082,-370) · (-2320,-2071,55) · (-2255,-2642,-425) · (-2812,-2431,-420).

### MISCS

a mountain giant hillock (92057) carries 55%. Each of the 6 alternatives carries approximately 7.500% per visit.

Miner Bordakn (92029), Joojooga (92026), a goblin coward (92044), a goblin scavenger (92045), a Sarnak bloodbinder (92046), a Sarnak rebel (92047).

Server coordinates in descending location-roll order — (504,-3191,-499) · (3088,-549,-70) · (3043,48,-35) · (2297,-288,-70) · (1483,226,-45) · (1083,-604,-165).

### SARNAKS

a Sarnak dragoon (92048) carries 55%. Each of the 10 alternatives carries approximately 4.500% per visit.

a sarnak warlord (92040), Bloodscale the Vicious (92007), Clazxiss (92014), Slithinis (92033), Varithyx (92035), Draketamer (92041), a Sarnak scavenger (92050), a Sarnak assassin (92053), a Sarnak mystic (92054), a Sarnak seer (92059).

Server coordinates in descending location-roll order — (3006,1960,233) · (2430,1534,240) · (2770,2088,170) · (2172,2830,270) · (3333,2794,180) · (3449,1924,170).

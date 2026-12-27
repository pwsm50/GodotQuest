# Infected Paw: findings

**This zone has two rosters. The launch version is the low-level one with Grisok, Phido, Ghanex Drah and Kurrpok. The Ishva, Nisch, Tesch and Rosch gnolls arrived with the patch of 2000-04-10.** An earlier version of this page had them the wrong way round.

## Launch version (to 2000-04-10)

| Named | How it appears | Chance per roll | Timer |
| --- | --- | --- | --- |
| High Shaman Grisok | One point, /loc 1434, 133, with Shaman Lenrel 20 and a Splitpaw shaman 70 | 10% | 1,200 s |
| Shaman Lenrel | The same point | 20% | 1,200 s |
| High Shaman Phido | One point, /loc 440, -162, with Shaman Ren'Rex 20 and a Splitpaw shaman 70 | 10% | 1,200 s |
| Shaman Ren'Rex | The same point | 20% | 1,200 s |
| Kurrpok Splitpaw | One point, /loc 710, -450, with a gnoll shaman 25 and a gnoll high shaman 25 | 50% | 1,200 s |
| Gelatinous Cube | Five roaming points, one route each, with a bat 80 | 20% | 1,200 s |
| Ghanex Drah | Fixed, /loc 1321, -121 | 100% | 1,200 s |
| Brother Hayle, Brother Gruff | Fixed, in the prison | 100% | 1,200 s |

- **Each shaman pair rolls at one point.** Grisok and Lenrel cannot both be up, nor can Phido and Ren'Rex. One of each pair can be up together. Eleven other points hold only a Splitpaw shaman and never give a named one.
- The rest is Splitpaw gnolls, guards, nobles and commanders, plus snakes, two skeletons and two zombies.

## Version of 2000-04-10

| Named | How it appears | Chance per roll | Timer |
| --- | --- | --- | --- |
| The Ishva Mal | One point with an Ishva Lteth gnoll 50 | 50% | 1,200 s |
| Nisch Val Torash Mashk | One point with a Nisch Val gnoll 65 | 35% | 1,200 s |
| Tesch Val Kadvem, Tesch Val Deval'Nmak | One point each with a Tesch Val gnoll 65 | 35% | 1,200 s |
| Rosch Val L'Vlor | One point with three Rosch Val gnoll types | 25% | 1,200 s |
| Kurrpok Splitpaw | Fixed | 100% | 300 s |

Two Nisch Val points at other places look the same and cannot produce Torash Mashk.

## Evidence for the order

| Evidence | Date | Kind |
| --- | --- | --- |
| Everlore map: Ghanex Drah, Ren'Rex and a high shaman, with gnoll guards and nobles | 1999 stamp | read directly |
| Hoppas map: "Lenrel or High Shaman Grisok" and "Ren Rexx or High Shaman Phido", the same pairs TAKP stores | undated | read directly |
| EQ Atlas uses the Mas and Val rank names | 2001-05-27 | read directly |
| Allakhazam zone page: the second version was released on 2000-04-10. A comment says the old gnolls then roamed South Karana | undated comment | search extract |
| Firionia Vie Project: the low-level version lasted until the 2000-04-10 patch | - | search extract |
| Project 1999 forum: the original suited levels 6 to 25 and had Ghanex Drah, the monk quest shamans and Kurrpok | - | search extract |

TAKP separates the versions with the flag `OldPlane_Hate_Sky`. In this zone and in South Karana, entries that need it are the later version and entries it switches off are the launch version. Nothing documents the name, so the reading rests on the table above. **Confidence: high for the order, medium for the exact date.**

**ProjectEQ's export holds only the later version**, so it cannot check the launch roster. The launch weights and timers rest on TAKP alone. The period map supports the pairing, not the percentages.

## Player accounts of the Ishva Mal

All are search extracts for the later version, and they disagree: 36 hours, 30 minutes, and 28 minutes with an Ishva Lteth gnoll as placeholder. TAKP has 20 minutes and the wiki gives 22 minutes for the rest of the zone. An undated map note says the guards beside him stayed away for three hours and then came back with him, so he and they may share a trigger. TAKP has no such link.

## Test plan for the launch shamans

1. Clear /loc 1434, 133 and wait 1,200 s. Expect a Splitpaw shaman 70%, Lenrel 20%, Grisok 10%.
2. Kill Splitpaw shamans elsewhere. Neither named shaman may result.
3. Check that Grisok and Lenrel are never up together, and that Grisok and Phido can be.
4. Save and reload during the wait. The remaining time must be kept and nothing rerolled.
5. Over 100 rolls expect about 10 Grisok (95% range 4 to 17).

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Maps are described in [PERIOD-MAPS.md](../../PERIOD-MAPS.md). No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

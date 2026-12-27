# South Karana: other cycles

Quillmane has [her own page](quillmane.md). Weights and timers here are TAKP values unless stated.

## Linked pools, one living member each

| Pool | Points | Route | Named share | Other members |
| --- | --- | --- | --- | --- |
| g223791 | 58 | 1, 2, 3 | Quillmane 18 | see her page |
| g222356 | 3 | 9 | Grizzleknot 20 | mist wolf 20, lioness 10 and 10 (two types), elephant 20, treant 20 |
| g225874 | 3 | 16 | Coloth Meadowgreen 5, Synger Foxfyre 5 | wolf, lioness, rook, archer, gnoll 30, lion 10 and others |
| g224100 | 3 | 17 | Kroldir Thunderhoof 5 | archer, foal, courser, sheltie, charger 19 each |

The three small pools use a 36 s timer. The 2026 wiki places Grizzleknot near /loc (-535, -315), (1245, -1830) and (-1690, -1300), and it doubts that centaurs are placeholders. TAKP agrees on both.

g223792, with Narra Tanith 10 and Brother Qwinn 10, also has a limit of 1, but it has a single point, so it is an ordinary roaming placeholder.

## Lord Grimrot

EQ Atlas (2002-04-24) describes him at the northern undead ruins as either a human in plate or a skeleton. TAKP has two NPC types there, 14134 (level 29-30) and 14143 (level 35-36), sharing one point with a putrid skeleton and split by hour window. The respawn is 12,000 s. The human form is eligible from hour 19 to 4 and the skeleton form from hour 5 to 18, each at 25 against 75 for the placeholder, so the roll is 25% at any hour. The two forms cannot coexist.

## Triggered encounters

| Trigger | Result | Emulator source |
| --- | --- | --- |
| Shaman Lenrel dies | High Shaman Phido (14124) at one of two places | TAKP `#Shaman_Lenrel.lua` |
| Shaman Ren'Rex dies | High Shaman Grisok (14011) at one of two places | TAKP `#Shaman_Ren-Rex.lua` |
| Hermit quest step | Jale Phlintoes (14172) | both script sets |
| Interrogator quest step | Theodore Exanthem, Morley Murrain, Markus Cachexia, two servants, a ghoul | both script sets |

The 2026 wiki instead describes Grisok or Phido sharing a point near /loc (-5600, 150) with a roughly 22 minute respawn. TAKP has Lenrel (40 of 100 at one point) and Ren'Rex (20 of 100 at three points) on 36 s timers, and their death scripts always spawn the High Shaman. **These accounts conflict and neither is dated to 1999.**

**These shamans are not launch content.** They lived in [Infected Paw](../paw/research.md) until the patch of 2000-04-10 and moved outdoors with it. A launch build must leave Lenrel, Ren'Rex and both death scripts out of South Karana. The same patch replaced `a Splitpaw gnoll` with `a Tesch Mas Gnoll` at eight points on 360 s, near the Splitpaw entrance.

**An escaped Splitpaw gnoll is probably from the same patch, but this is unproven.** Its name, and an Allakhazam comment seen as a search extract, say that the old Splitpaw gnolls came to roam here after the change. TAKP puts no date on it. It holds a share in eight pools, including Quillmane's. Those shares at launch are therefore unknown, and the files keep the TAKP weights.

## Day and night

Condition 1, werewolves, turns on at hour 21 and off at hour 7. Condition 2, the day sentry, does the reverse.

## Not in either database

EQ Atlas lists Grgaraxx as notable. No type, script or point with that name was found.

## Era exclusions

Sir Nandruar and Zrithsadioun share ordinary animal points and are gated to later expansions in TAKP. Remove those entries for a launch build. The remaining weights then no longer total 100, and the emulator rolls against the eligible total.

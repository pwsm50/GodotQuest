# Linked rare pools, all zones

These are the TAKP groups where a limit on living members links several points, so killing the current member decides what appears next elsewhere. They work like [Quillmane](zones/southkarana/quillmane.md). Exact points are in each zone's data. **All weights and timers are emulator values. None is proven for 1999.**

| Zone | Group | Points, limit | Timer s | Named and weight | Status |
| --- | --- | --- | --- | --- | --- |
| South Karana | g223791 | 58, 1 | 78 | Quillmane 18 of 100 | [researched](zones/southkarana/quillmane.md), rate disputed |
| South Karana | g222356 | 3, 1 | 36 | Grizzleknot 20 of 100 | [researched](zones/southkarana/research.md) |
| South Karana | g225874 | 3, 1 | 36 | Coloth Meadowgreen 5, Synger Foxfyre 5 | traced |
| South Karana | g224100 | 3, 1 | 36 | Kroldir Thunderhoof 5 | traced |
| Dagnor's Cauldron | g222547 | 6, 1 | 360 | Bilge Farfathom 8 of 100 | [researched](zones/cauldron/research.md), disputed |
| Butcherblock | g448179 | 2, 1 | 720 | Zarchoomi 5 of 100 | [researched](zones/butcher/research.md) |
| South Ro | g222535 | 8, 1 | 1840 | an ancient cyclops 10, hours 19-4 | partly checked, see below |
| Qeynos (north) | g214295 | 10, 1 | 600 | Fippy 89, Nixx 7, Grarrax 2, Holinix Darkpaw 2 | [researched](zones/qeynos2/research.md) |
| Rathe Mountains | g222562, g222563 | 6 and 3, 1 each | 360 | Petrifin 1 of 100 in each | [researched](zones/rathemtn/research.md) |
| Rathe Mountains | g222625 | 5, 2 | 360 | Broog Bloodbeard 5 | traced. One entry is later-era |
| Rathe Mountains | g224162, g224163 | 3 and 3, 1 each | 720 | Oculys Ogrefiend 1 | later era |
| Innothule | g222186 | 6, 2 | 30 | Jojongua 13 of 100 | [researched](zones/innothule/research.md) |
| Highpass | g5082 | 3, 1 | 838 and 360 | Vopuk, Recfek and Hagnis Shralok 5 each | [researched](zones/highpass/research.md) |
| Highpass | g5001, g448352-g448355 | 14, then 5 each, 1 | 360 | none | orc patrols |
| North Karana | g13078 | 4, 1 | 7200 | Zahal the Vile, two types by hour | day and night forms |
| Lower Guk | g448320 | 44, 1 | 1714 | none | a basilisk placed at one of 44 points |

## Ancient cyclops, South Ro

By night (hours 19-4) the eligible weights are ancient cyclops 10, mummy 20, dervish cutthroat 30, sand giant 10 and desert madman 30, so the chance is 10%. By day it is 0%, and only the replacement mobs roll. The 1,840 s timer equals the 30.6 minutes reported for Project 1999.

| Account | Timer | Window | Placeholders |
| --- | --- | --- | --- |
| TAKP | 30:40 | hours 19-4 | mummy, sand giant, madman, cutthroat |
| Project 1999 wiki, search extract | 30.6 min | 9 PM to 7 AM | mummy, madman, cutthroat |
| Allakhazam, search extract | 24:42 on progression servers | one report at 8 PM | the same four, with the cutthroat doubted |

A Project 1999 thread from 2015, also seen as an extract, describes three timers in the zone and says only the 30.6 minute one is the placeholder. So a mummy or madman on another timer does not count. The window's edges remain disputed.

## Cycles that only look linked

These use independent points. Several members can be alive at once, and each point rolls alone.

| Zone | Named | Points | What decides the roll |
| --- | --- | --- | --- |
| Qeynos Hills | [Pyzjn and Varsoon](zones/qeytoqrg/research.md) | 2 | the hour when the creature spawns |
| Lower Guk | [a frenzied ghoul](zones/gukbottom/research.md) | 3 | each kill at those points |
| Oasis | [Lockjaw](zones/oasis/research.md) | 23 | each kill at those points |
| North Karana | [Timbur, Midraim](zones/northkarana/research.md) | 10 | each kill at those points |

## Cycles driven by the clock

A zone condition can remove a living mob and roll again with no kill. The points and hours are in `clockRules` in each `rares.json`.

| Zone | What changes |
| --- | --- |
| Lower Guk | [Raster of Guk](zones/gukbottom/research.md): removed at 8:00, a free roll at 10:00 |
| Kithicor | 167 day points and 142 night points swap |
| Plane of Fear | 161 points respawn five seconds after Cazic Thule appears |

## Cycles driven by deaths

| Zone | Trigger |
| --- | --- |
| Befallen | [Sir Ariam Arcanum](zones/befallen/research.md): 20% of excavator deaths call the foreman, whose death leaves him |
| Upper Guk | [the ancient croc](zones/guktop/research.md): 10% of crocodile waves, after the whole wave is dead |
| Plane of Sky | [island chains](zones/airplane/research.md) |

## Shared rules to test

1. Never more living members than the limit, over 200 cycles.
2. A death of the same species outside the group leaves the timer alone.
3. The next point is picked evenly among the free points.
4. Entries outside their hours are never picked, and the others keep their relative weights.
5. Save and reload keeps the living member, its place on the route and the remaining time.

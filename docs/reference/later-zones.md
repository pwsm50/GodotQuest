# Zones of the later expansions

97 zones of Kunark, Velious, Luclin and Planes of Power are filled: about 26,000 spawn points with timers, weights, routes, levels, spells, factions, loot and merchants. The rules are those of the [old zones](zone-populations.md). This page holds what differs, and what is missing.

| Expansion | Filled zones | Spawn points | Without data |
| --- | --- | --- | --- |
| Kunark | 26 | 7,046 | Veksar |
| Velious | 21 | 4,777 | |
| Luclin | 29 | 8,703 | |
| Planes of Power | 21 | 5,479 | Plane of War. The [Plane of Time](plane-of-time.md) is filled by its scripts |

## The time of each zone

A zone is as it was when its own expansion was the newest: Chardok before its revamp, Kunark without the additions of Velious. The old zones stay in March 2000. The Hole opened with Kunark but was reviewed with the old zones and keeps that data. Loot, stock, abilities and spells follow the same rule. Where a table of the database differs between two eras, the later zones use a copy whose number is 10,000,000 higher.

All of it comes from the TAKP emulator database of 2026-11-18, a later rebuild. Nothing here was compared with sources from 2000 to 2002, except that a second, separate reading of the Kunark spawns gave the same points and creatures. 506 points in Kunark come [from a second database](#gaps-in-kunark).

Which zones can be entered is set in [zone lines](zone-lines.md), not here.

## What differs from the old zones

- **Spawn data** is read from the database by `tools/zone-research.cjs`. Research files exist only for Kunark, in `docs/research/zone-populations/zones/`; the builder uses their ProjectEQ part.
- **Raid bosses.** The database marks none. A creature with a name of its own and far more health than others of its time counts as one: 32,000 in Kunark, 95,000 in Velious, 150,000 in Luclin, 250,000 in the Planes (`isBoss`). 168 do. They have the 60 m leash of [raid bosses](raid-bosses.md), rampage and flurry from Velious on, and their fight scripts run where one exists.
- **Models without movements** borrow those of a model with the same bones: `Teachers` in `ActorModels.cs`. The Coldain use the king's, sirens the hag's.
- **Townspeople** are the peoples in `folk` of `tools/population-rules.json`. Outposts such as Firiona Vie have guards but are no cities.
- **Hills.** Zones in `OpenCountry` let walkers climb slopes too steep to count as floor.

## Gaps in Kunark

TAKP leaves stretches of 13 Kunark zones without anyone. East of the Lake of Ill Omen it only holds roamers that are switched off. In Firiona Vie few drachnids come near the stream to the lake, though a [guide of June 2001](https://eqatlas.ca/firionavie.html) has them wander the whole forest and that route in particular.

`tools/fill-gaps.cjs`, part of the population builder, takes creatures from ProjectEQ for those places:

- Only where our crowd within about 300 units is under 60% of ProjectEQ's, or the same race is under half of it and the crowd is smaller too.
- Only creatures that TAKP has in the same zone and time. Level, spells, loot and faction stay TAKP's. No merchants, guards or creatures with a name of their own.
- They need ground that is not too steep, or water. They may move up to 60 units for it.
- Spawn ids are 90,000,000 plus ProjectEQ's number, routes 10,000 plus its number.

| Zone | Added | Zone | Added |
| --- | --- | --- | --- |
| Firiona Vie | 80 | Trakanon's Teeth | 12 |
| Lake of Ill Omen | 58 | Emerald Jungle | 21 |
| Warsliks Wood | 53 | Burning Wood | 23 |
| Frontier Mountains | 49 | Skyfire Mountains | 40 |
| Field of Bone | 42 | Dreadlands | 39 |
| Swamp of No Hope | 30 | Overthere | 29 |
| Timorous Deep | 30, mostly fish | | |

Which creature stands where is ProjectEQ's word, a later rebuild too. The dungeons had no such gaps. Places where ProjectEQ only has creatures of a later time stay thin.

## Changed on purpose

- **Hornets of the Burning Wood.** Paul's wish of 2026-12-29: half of the roaming hornets, 30 of 60, come up in the burned forests of the southwest and roam all of them, server x 50 to 2850 and y -2600 to -800. The other half and the three in the nest stay where the data has them. The data does not say this. The rule is `ranges` in `tools/population-rules.json`. The builder applies it at its end, and `node tools/move-spawns.cjs burningwood` applies it to the file alone.
- **Under the land.** ProjectEQ walks nine creatures of the Dreadlands on the bottom of the invisible box around the zone, and TAKP lists one there and one in the Overthere. `raise` in the rules puts them and their routes on the ground above (`tools/raise-spawns.cjs`). Two hornets of the Burning Wood were there too and are among those that moved.
- **Listed under the ground.** Six creatures of Velious, Luclin and Planes of Power were listed under the ground, behind a wall or in the water below the land: the Stonegrabber in the Letalis Mountains (340105), Xi Vius in the Maiden's Eye (340690 and 340691), two mud burrowers in the Paludal Caverns (344346 and 344347) and Ilia Hightree in Sanctus Seru (352177). `move` puts them on the nearest open floor at that place, an estimate. `stops` corrects two routes: stop 8 of route 30 in the Plane of Mischief had a lost sign (-74 for 74), and stop 9 of route 1 in Vex Thal lies under the floor and is taken out. `node tools/move-spawns.cjs <zone>` applies both to the file alone.
- **Walking under the ground.** Most of it was not in the data. See [under the ground](zone-populations.md#under-the-ground).
- **Saves.** Whoever an older save left outside its range or under the land goes to its new place when the zone loads (`ContentRuntime.HasLeftRange`).

`CAMP_CHECK_HEIGHTS` looks for creatures under the land and tries such a save. `CAMP_CHECK_ONLINE_ONLY=underground` does so with two players in the Twilight Sea and the Swamp of No Hope, and needs both zones. `CAMP_CHECK_ONLINE_ONLY=hornets` looks at the burned forests with two players and needs the real Burning Wood.

## Known gaps

### By zone

| Zone | Gap |
| --- | --- |
| Veksar, Plane of War | No spawns in the database. They stay empty |
| Kael, Thurgadin, Icewell Keep | The war between giants and dwarves starts only through its scripts, untested |
| Hollowshade Moor | The war of owlbears, wolves and grimlings runs from its script. The start is checked, the course is not |
| Cabilis, Shar Vahl and other later cities | Guild masters stand there and answer, but have no guild hall or scroll shop of their own as those of the old cities do |
| Timorous Deep, Firiona Vie, Overthere, Cabilis, Iceclad | The [ships](boats.md) sail. |
| Charasis, City of Mist, Dalnir, Droga, Karnor, Kurn, Veeshan's Peak | One to five walkers each cross a gap in the floor for a moment |
| Sanctus Seru, Great Divide, Dreadlands | A few walkers pass through a bridge or the foot of a hill for some seconds, on EverQuest's own routes |
| Plane of Storms, Letalis, Jaggedpine | Some walkers step onto a rock or a ledge above them for a moment, where their route cuts through it |
| Jaggedpine | The spirits of wind and flame have no body |
| Ssraeshza Temple | A level 62 copy of Rhag`Zhezum (352884) is listed outside the map and left out. The boss himself (361451) is there |
| Plane of Tactics | One Gladiator (369363) is listed at 10000, 0, far outside the map, and left out |

### Everywhere

- **Boss mechanics.** Bosses fight with their level, health, hits, spells, [special abilities](mob-classes.md#how-they-fight) and battle cries. About 25 have a script on top. The emulator has nothing more for the rest, so whatever else those fights did in 2000 to 2002 is not in the game.
- Scripted fights were loaded and run without errors, but nobody has fought them.
- Three quest items (28079, 48037 and 48039) are missing from the database.

## Rebuilding

The dump folder holds the TAKP tables as JSON. `takp.sql` is the dump itself. In this order:

```
node tools/import-loot.cjs <takp.sql>
node tools/import-items.cjs
node tools/mob-classes/build.cjs <takp.sql>
node tools/build-populations.cjs <dump folder> 1
node tools/import-quests.cjs - <takp.sql>
```

The population builder takes zones or expansion numbers. Expansions can run side by side. `-` keeps the quest scripts as they are. The quest import takes about four minutes, because it reads the floors.

## Checking

`CAMP_CHECK_POPULATION=zone,zone` with `--self-test` looks for creatures without ground, model or space around them. With a display it also takes three pictures of the busiest places and the time of a frame there. `CAMP_CHECK_HEIGHTS` is [quicker](zone-populations.md#water). `CAMP_CHECK_SPREAD=1` beside it plays twenty minutes instead and reports routes whose walkers bunch up; a folder instead of `1` gets a list of who was where.

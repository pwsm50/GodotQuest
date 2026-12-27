# Zones of the later expansions

97 zones of Kunark, Velious, Luclin and Planes of Power are filled: about 25,500 spawn points with timers, weights, routes, levels, spells, factions, loot and merchants. The rules are those of the [old zones](zone-populations.md). This page holds what differs, and what is missing.

| Expansion | Filled zones | Spawn points | Without data |
| --- | --- | --- | --- |
| Kunark | 26 | 6,540 | Veksar |
| Velious | 21 | 4,777 | |
| Luclin | 29 | 8,703 | |
| Planes of Power | 21 | 5,479 | Plane of War, both Planes of Time |

## The time of each zone

A zone is as it was when its own expansion was the newest: Chardok before its revamp, Kunark without the additions of Velious. The old zones stay in March 2000. The Hole opened with Kunark but was reviewed with the old zones and keeps that data. Loot, stock, abilities and spells follow the same rule. Where a table of the database differs between two eras, the later zones use a copy whose number is 10,000,000 higher.

All of it comes from the TAKP emulator database of 2026-11-18, a later rebuild. Nothing here was compared with sources from 2000 to 2002, except that a second, separate reading of the Kunark spawns gave the same points and creatures.

Which zones can be entered is set in [zone lines](zone-lines.md), not here.

## What differs from the old zones

- **Spawn data** has no research files. `tools/zone-research.cjs` reads the database in the same shape.
- **Raid bosses.** The database marks none. A creature with a name of its own and far more health than others of its time counts as one: 32,000 in Kunark, 95,000 in Velious, 150,000 in Luclin, 250,000 in the Planes (`isBoss`). 168 do. They have the 60 m leash of [raid bosses](raid-bosses.md), rampage and flurry from Velious on, and their fight scripts run where one exists.
- **Models without movements** borrow those of a model with the same bones: `Teachers` in `ActorModels.cs`. The Coldain use the king's, sirens the hag's.
- **Townspeople** are the peoples in `folk` of `tools/population-rules.json`. Outposts such as Firiona Vie have guards but are no cities.
- **Hills.** Zones in `OpenCountry` let walkers climb slopes too steep to count as floor.

## Known gaps

### By zone

| Zone | Gap |
| --- | --- |
| Veksar, Plane of War | No spawns in the database. They stay empty |
| Plane of Time A and B | Only quest scripts bring creatures. Nobody has tested them |
| Kael, Thurgadin, Icewell Keep | The war between giants and dwarves starts only through its scripts, untested |
| Hollowshade Moor | The war of owlbears, wolves and grimlings runs from its script. The start is checked, the course is not |
| Bazaar | Only the zone's own merchants, no player traders |
| Cabilis, Shar Vahl and other later cities | Guild masters stand there and answer, but have no guild hall or scroll shop of their own as those of the old cities do |
| Timorous Deep, Firiona Vie, Overthere, Cabilis, Iceclad | 15 boats are left out |
| Charasis, City of Mist, Dalnir, Droga, Karnor, Kurn, Veeshan's Peak | One to five walkers each cross a gap in the floor for a moment |
| Jaggedpine | The spirits of wind and flame have no body |
| Ssraeshza Temple | A level 62 copy of Rhag`Zhezum (352884) is listed outside the map and left out. The boss himself (361451) is there |
| Plane of Tactics | One Gladiator (369363) is listed at 10000, 0, far outside the map, and left out |

### Everywhere

- **Beastlords** fight as shamans.
- **Boss mechanics.** Bosses have their level, health, hits, spells, immunities and summoning. Special parts of their fights exist only where a script brings them. These have no script:

  - akheva: The Va`Dyn
  - chardok: Overking Bathezid
  - cobaltscar: Kelorek`Dar
  - dreadlands: Gorenaire
  - emeraldjungle: Severilous
  - griegsend: Grieg Veneficus
  - growthplane: Guardian of Tunare, Guardian of Takish
  - hohonorb: Ralthazor, Champion of Marr
  - necropolis: Jaled Dar`s shade, Zlandicar
  - podisease: Grummus
  - pofire: Blazzax the Omnifiend, Babnoxis the Spider Queen, Arch Mage Yozanni, General Reparm, General Druav Flamesinger, Jaxoliz Dawneyes, Criare Sunmane, Quavonis Firetail, Magmaton, Pyronis
  - povalor: Aerin`Dar
  - powater: Ofossaa the Enlightened, Krziik the Mighty, Grioihin the Wise, Hydrotha
  - sharvahl: King Raja Kerrath
  - skyfire: Talendor
  - skyshrine: The Seer, Lord Yelinak
  - sleeper: Master of the Guard, The Progenitor, The Final Arbiter
  - solrotower: Zrexul, Naelizar, Instadis, Grezou
  - sseru: Praesertum Matpa, Praesertum Bikun, Praesertum Rhugol, Praesertum Vantorus
  - ssratemple: Advisor Zekuzh, Arbiter Korazhk, General Kizuhx, Rhag`Zhezum, Xerkizh The Creator
  - swampofnohope: Ulump Pujluk
  - templeveeshan: Ikatiar the Venom, Dozekar the Cursed, Sevalak, Quellod Earthspirit, Yrrindor Emerald Claw, Malteor Flamecaller, Aaryonar, Dagarn the Destroyer, Eashen of the Sky, Cyndor Lightningfang, Lendiniara the Keeper, Lepethida, Essedera, Midayor, Krigara, Grozzmel, Ymmeln, Casalen, Tavekalem, Zyerek Onyxblood, Cekenar, Jorlleag, Zlexak, Lady Nevederia, Lord Koi`Doken, Telkorenar, Gozzrem, Vyldin Flamereaver, Kalkar of the Maelstrom, Beldion Icewind
  - thedeep: Thought Horror Overfiend
  - timorous: Faydedar
  - trakanon: Emperor Ganak
  - umbral: Zelnithak
  - veeshan: Silverwing, Phara Dar, Xygoz, Druushk, Nexona, Hoshkar
  - velketor: Velketor the Sorcerer
  - vexthal: Va Dyn Khar, Diabo Xi Va
  - westwastes: Sontalak, Klandicar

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

`CAMP_CHECK_POPULATION=zone,zone` with `--self-test` looks for creatures without ground, model or space around them. With a display it also takes three pictures of the busiest places and the time of a frame there. `CAMP_CHECK_HEIGHTS` is [quicker](zone-populations.md#water).

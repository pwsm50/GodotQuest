# Planar flags

The Planes of Power let nobody in without the right flag, once [that expansion](expansions.md) is open. Flags belong to the character and are saved with it.

## In the game

- `/flags` lists which planes are open to you, and what the closed ones ask for.
- A portal or zone line that you may not use says why.
- In Debug Mode `/flags all` gives every flag and `/flags none` takes them back. Debug Mode alone does not open the portals.
- Seer Mal Nae`Shi in the Plane of Knowledge tells you about your progress. Ask for a guided meditation. She also unlocks flags that you earned too early.

## Who gets in

| Plane | Lowest level | Without flags from | Otherwise |
| --- | --- | --- | --- |
| Tranquility, Nightmares, Disease, Innovation, Justice | 46 | 46 | |
| Crypt of Decay | 46 | 55 | Grummus |
| Valor, Storms | 46 | 55 | Mavuin, a trial of Justice, Mavuin again |
| Torment | 46 | 55 | Terris Thule and Bertoxxulous |
| Drunder | 46 | 60 | The Manaetic Behemoth |
| Halls of Honor | | 62 | Aerin`Dar |
| Bastion of Thunder | 46 | 62 | Askr the Lost in the Plane of Storms |
| Lair of Terris Thule | 46 | | The maze in the Plane of Nightmares |
| Temple of Marr | | | The three trials of Honor |
| Tower of Solusek Ro | 46 | | Saryrn, Mithaniel Marr, Vallon and Tallon Zek |
| Fire | 46 | | Rallos Zek and Solusek Ro |
| Air, Water, Earth | 46 | | Karana, Mithaniel Marr and Rallos Zek |
| Ragrax in the Plane of Earth | 46 | | The Mystical Arbitor of Earth |
| Time | 64 | | The Quintessence of Elements |

After a boss falls a projection or a friend appears. Whoever greets it gets the flag:

- In a [private copy](raid-copies.md) everybody who is there, in whatever group. Whoever gives the flag waits as long as somebody is locked to the copy, also when it is empty and after the server has been started again. So do those who lead on to the next boss in the Crypt of Decay, the Bastion of Thunder, the Tower of Solusek Ro, the Plane of Air and the two halves of the Plane of Earth.
- In the open world everyone in the group or raid of the killer, within ten minutes.

## How it works

- The flags, talks and doors come from the original [quest scripts](quests.md), which are unchanged. `QuestMemory.Zones` holds the zones, `QuestMemory.Marks` the steps between.
- `PlaneAccess` holds the lowest levels and the zones that need a flag, from the zone table of the TAKP server.
- A door or zone line first runs the script, which may give the flag, and then asks `PlaneAccess`. On a server the script runs there and the player's game waits for its answer.
- Death, a summons or logging in inside a plane need no flag.
- A key that had to be on the cursor works from the bags.
- The Seer speaks to those who stand as well.

## Checking

Behind the last flag: [the Plane of Time](plane-of-time.md).

`CAMP_CHECK_FLAGS_ONLY=1` with `--self-test` plays the whole chain, from Mavuin to the Plane of Time, with the real scripts on a make-believe stage. `talk` instead of `1` prints what everybody says. The maze, two of the trials of Honor, the rooms in the Tower of Solusek Ro and the rings in the Plane of Earth are skipped there, because they need a real zone.

`CAMP_CHECK_COPIES_FLAGS=1` plays the raids of 16 planes in private copies of the prepared zones, at level 50, where only a flag opens the next plane: the event before the boss, the boss, a pause in which everybody leaves and the copy sleeps, whoever gives the flag, and the way on. That includes the armies of Fire, the island of the phoenixes in Air, the 15 minutes against Coirnav, the four rings of Earth and the council of Ragrax. With `CAMP_CHECK_FEEL_ONLY=copies` and `--zone potranquility` alone, with `CAMP_CHECK_ONLINE_ONLY=copies` and `--zone gfaydark` for two players, of whom the second is in no group. `CAMP_CHECK_COPIES` names the raids, such as `grummus`; on a server one at a time, and not `time`, whose dials ask for a raid of seven there. Maelin's part in the Plane of Knowledge is only in the chain above.

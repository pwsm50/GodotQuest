# The Plane of Time

The end of the Planes of Power: six phases of bosses, up to Quarm. The fights are TAKP's own scripts (`Quests/potimea`, `Quests/potimeb`), unchanged.

## The way in

The machine in the Plane of Innovation leads to the entrance, for those with the Quintessence of Elements at level 64 (see [planar flags](planar-flags.md)). There are five sundials, one for each trial. A dial works from level 65 for someone in a raid of seven or more. Test players count, but only in a private world. In Debug Mode one is enough.

## The six phases

| Phase | What | Done when |
| --- | --- | --- |
| 1 | Trials of earth, air, the undead, water and fire. An hour for all of them | All five are won |
| 2 | Three rooms behind the trials, with five bosses. The creatures join the fight in waves | Everyone there is dead |
| 3 | Waves of two bosses with their followers | All waves are dead |
| 4 | Saryrn, Terris Thule, Tallon Zek and Vallon Zek | All four are dead |
| 5 | Bertoxxulous, Cazic Thule, Innoruuk and Rallos Zek, who grow stronger as they are hurt | All four are dead |
| 6 | Quarm, who changes what he resists at each quarter of his health. Then Zebuxoruk | Quarm is dead |

Between the phases the gods talk, for up to a minute. The walls of the trials then open with a click, and the portals and sundials inside lead on. Each phase adds time. When it runs out, everyone is put outside.

A dead boss comes back after 12 hours (phase 1), 3.5 days (2 and 3) or 6.5 days. Until then a shadow without loot stands in, or the phase is skipped.

## Where the game differs

- **Trials one by one.** EverQuest sent five teams in at once. Here a click on the wall of a trial that is won leads to the next one.
- **After a wipe** the raid goes on with the phase it had reached. If the zone emptied, the later bosses of that phase that still lived are whole again.
- Everyone in the zone counts as one raid.
- Each [private copy](raid-copies.md) notes its own dead, so a new one begins with all bosses. Only the open plane has the long waits above.
- Creatures lured out of a trial do not go back by themselves.

## In the code

EverQuest ran both halves of the plane at once, and their scripts talk to each other. Here the second half runs the first one's keeper too: `QuestEngine.Time.cs`.

## Checks

`CAMP_CHECK_TIME_ONLY=1` with `--self-test` plays everything from the dial to Zebuxoruk on a stage without a map. Nobody has fought it in the real zone.

To try it in Debug Mode: `/flags all`, level 65, travel to the Plane of Time, click a sundial. Say `skip phase 1` to begin with phase 2.

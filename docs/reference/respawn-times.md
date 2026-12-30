# Respawn times

The host sets how long creatures take to come back, in percent of the usual time: one rate for normal creatures, one for named ones, from 5 to 1000. 50 is twice as fast. Paul's wish of 2026-12-30.

- **Where:** World settings in the control panel, the server's settings page, the game's World Settings, or `respawn normal 50` and `respawn named 200`. The private world has rates of its own.
- **At once:** The timers themselves run faster or slower (`RespawnPace.Of`), so a change also counts for creatures that are already waiting, and for zones that sleep.
- **Raid bosses** keep their times, and so does every place where one can come up. Raid lockouts and private copies are separate.
- **Events** keep their delays: what a quest or a death brings is no respawn. Sets that live and return together follow the rates.
- Guards and townsfolk count as normal. Things on the ground are not part of it.

## Who is named

`ZonePopulation.PaceOf` decides:

1. The name has a capital and no article, as EverQuest writes named creatures, and it is a creature, not a guard or one of the townsfolk.
2. On average at most two of that name are up in the zone. Some whole kinds have capitals too, such as the 78 Burynai excavators in Kurn's Tower, and are normal.

A named creature often takes turns with placeholders. The rate of the named counts for them too if the creature has at most five places, because their deaths decide how soon it comes. Where it wanders in for any creature of the zone, such as Quillmane in South Karana, the others stay normal, and the rate of the named counts only after its own death.

Greater Faydark has its own list. There every place that a named creature can take follows the rate of the named.

The Bestiary shows the times with the host's rates. Both limits, two and five, are estimates.

Checks: `CAMP_CHECK_EXPANSIONS_ONLY=1` for the rules, `CAMP_CHECK_ONLINE_ONLY=recovery` for the server.

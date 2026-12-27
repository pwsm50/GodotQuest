# Plane of Fear: findings

| Named | How it appears | Chance per roll | Timer |
| --- | --- | --- | --- |
| Cazic Thule | Fixed route, grid 33 | 100% | 604,800 ± 21,600 s |
| Dread, Terror, Fright | Fixed, one point each | 100% | 259,200 ± 21,600 s |
| a dracoliche | Fixed route, grid 17 | 100% | 604,800 ± 21,600 s |
| Amygdalan warriors and knights, most others | Fixed | 100% | 43,200 ± 2,160 s |

**Cazic Thule resets the plane.** Five seconds after he spawns, TAKP's script switches the condition Cazic_Spawned off and on. That removes and respawns 161 of 170 points at once. His combat also calls the whole zone to help, and repeats the call every five minutes.

- There is no placeholder cycle. The raid state to save is the timer of each boss plus every ordinary point.
- Each boss has two stored entries, one per era. Use one.
- The three golems leave an iksar broodling 76% of the time (rolls 25 to 100), only once Kunark is open. The file's own comment says 75%. **Leave this out of a launch build.**
- A broken golem turns into an enraged golem by hand-in. The Tempest Reaver and Wraith of a Shissir are absent from the classic state.
- EQ Atlas text for this zone could not be used.

## Respawn accounts

| Mob | TAKP | Other accounts, all search extracts |
| --- | --- | --- |
| Cazic Thule | 7 days ± 6 hours | Project 1999: 7 days ± 8 hours. An old player guide: one week. ZAM: 5 days ± 12 hours. Others: 2 to 3.5 days |
| a dracoliche | 7 days ± 6 hours | the same old guide: one week |
| Dread, Terror, Fright | 3 days ± 6 hours | ZAM: 3 days ± 12 hours |
| a broken golem | 3 days ± 30 minutes | ZAM: 3 days, no variance |
| Ordinary mobs | 12 hours ± 36 minutes | the old guide: 13 to 14 hours |

One week for Cazic Thule has the most support. The old guide has no date and its site refused a direct read, so none of this is proven for 1999.

**Revamp:** the Firionia Vie Project wiki dates changes to drops and spawn times to 2000-04-11, and the Project 1999 timeline puts new Fear and Hate mobs in March 2001. Both are extracts. A launch-era build should ignore anything tied to those changes.

## Temples and golems

**The temple names on player maps do not match their golems.** Terror stands 19 units from the Temple of Fright, Fright about 106 from the Temple of Dread, and Dread about 126 from the Temple of Terror, using TAKP points and positions read off a gridded map. Allakhazam comments seen as extracts report the same swap. Other comments say each golem can appear at any temple. TAKP and a second database give one fixed point each. Use the creature positions, not the temple names.

An undated map adds that two amygdalan knights guard each golem and that the dracoliche is usually at the graveyard. TAKP has knights within about 25 to 140 units of all three temples.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Project 1999 and Allakhazam claims come from search extracts. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

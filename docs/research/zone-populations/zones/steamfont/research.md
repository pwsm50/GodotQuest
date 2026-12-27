# Steamfont Mountains: findings

| Named | How it appears | Chance | Timer |
| --- | --- | --- | --- |
| Minotaur Lord | Four independent roaming points, g222623, grids 10, 12, 13, 16, with slavers 35 and 55 and a Sentry 1 | 9% each | 341 s |
| Minotaur Hero | **Triggered.** Depends on the slaver variant that dies: `a minotaur slaver` succeeds above 98 of 100, `minotaur slaver` above 99 | 2% or 1% per kill | none |
| Feddi Dooger | One point with a kobold scout | 25% | 600 s |
| Bugglegupp | Roaming point, grid 8, with a gnome skeleton, runaway clockwork, kobold shaman | 15% | 360 s |
| Nilit's contraption | Roaming point, grid 2, with a kobold scout | 15% | 270 s |
| Meldrath the Malignant | Fixed | 100% | 1,320 s |

- **The Hero is a chance per random kill, not a placeholder roll.** The two slaver names are different NPC types with different scripts, so keep them apart. He appears at one fixed place, server (-1294, 1360, -103), on grid 28, and only if he is not already up. No cooldown is stored. This rule is emulator-only. The wiki describes placeholders in the mines.
- The four Lord points can produce more than one Lord at once, because no limit is stored.
- The wiki says a gnome skeleton near /loc (-1442, -390) shares Bugglegupp's path, which agrees with TAKP.
- Yendar Starpyre and nine gnome NPCs are gated later. The Cargo Clockwork event spawns three bandits by script and uses the `Cargo` condition.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server, partly copied from the Project 1999 wiki. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

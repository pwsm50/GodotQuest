# Butcherblock Mountains: findings

| Named | How it appears | Chance per roll | Timer | Player evidence |
| --- | --- | --- | --- | --- |
| Zarchoomi | **Linked pool** g448179: one living member at two points, grids 9 and 10. Shares with a goblin shaman 95 | 5% | 720 s | Wiki: 5% at /loc (-135, -2030), walks south. A Project 1999 extract gives 6:40 instead of 12 minutes. A search extract of Allakhazam also names a goblin shaman as placeholder |
| Corflunk | One roaming point, g68146, with a goblin 65 and a large snake 30 | 5% | 1200 s | Wiki: 9% at /loc (-2001, -202), with its placeholder near (-2083, -194) |
| Glubbsink | One roaming point in the sea, g222473, with three aqua goblin types | 10% | 360 s | Wiki: aqua goblin placeholder near /loc (1235, 3500) |
| Peg Leg, Nyzil Bloodforge | Fixed | 100% | 720 s, 570 s | Both are on the EQ Atlas page |

- **Zarchoomi differs by era inside TAKP.** Up to Velious it is one pool at two points. From Luclin on it is three independent points (g68183) with a goblin shaman 25 and a wandering greenblood 70. Do not merge them.
- Only the shaman holding the pool slot qualifies. Goblin shamans in g68224 and elsewhere never do.
- A crazed goblin (g222155) is gated to a later expansion in TAKP, yet the EQ Atlas page lists it. That page's original date is not shown, so the gate is unresolved.
- SirensBane, Stormbreaker, the shuttles and the skiff are boats, not creatures. Treat them as scripted objects. Shuttles belong to the Kunark route.
- Peg Leg's death and two guards' scripts add a lesser spirit and dwarven bandits.

**Bad data:** four TAKP grids (58, 59, 60, 173) have no waypoints. Two ProjectEQ points have Z -32767.88 and must not be used.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server, partly copied from the Project 1999 wiki. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

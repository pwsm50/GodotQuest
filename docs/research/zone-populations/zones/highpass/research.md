# Highpass Hold: findings

| Named | How it appears | Chance per roll | Timer |
| --- | --- | --- | --- |
| Grenix Mucktail, Vexven Mucktail | One roaming gnoll point, grid 20 | 5% each | 360 s |
| Vopuk, Recfek and Hagnis Shralok | A linked orc pool, g5082, with three places on grid 14 and a limit of one | 5% each | 838 s at one place, 360 s at two |
| Dyllin Starsine | Fixed route, grid 19 | 100% | 25,200 ± 1,800 s |
| Cytodl Krish | One point, hours 8-19 | 34 raw, alone in its hours | 180 s |
| Sir Edwin Motte, Cordelia Minster | Same point, hours 20-7 | 50% each at night | 180 s |

- **The three Shraloks are a small linked pool.** One orc is up at a time among three places. In EQMacEmu, that orc's death resets every place's timer to its own length, so a place with a shorter timer comes ready first.
- The gnoll groups g222363 and g224134 look the same as the Mucktail point but cannot produce either name.
- Dyllin's seven hour timer agrees with the wiki, which says there is no placeholder but still shows 50%.
- The same Shralok and Mucktail names also appear in Kithicor and East Karana. They are separate cycles.

**Bad data:** ProjectEQ point 108780 uses grid 540966, which its export lacks.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Project 1999 and Allakhazam claims come from search extracts. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

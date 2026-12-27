# Kedge Keep: findings

The whole zone is under water: all 113 points are in water, 111 with geometry overhead. Creatures need three-dimensional movement. Only 56 points have a floor near them, which is expected.

| Named | How it appears | Chance | Timer |
| --- | --- | --- | --- |
| Phinigel Autropos | Fixed | 100% | 43,200 s |
| Estrella of gloomwater | Fixed | 100% | 216,000 s |
| Cauldronboil, Cauldronbubble | Separate roaming points, grids 71 and 11, each with a hammerhead and a shark | 34% | 21,600 s |
| Undertow | One point with a swirlspine seahorse 70 | 30% | 28,800 s |
| Coralyn Kelpmaiden | One point with a gloomstalker mermaid 80 | 20% | 1,200 s |
| Shellara Ebbhunter | Six points with a gloomwater mermaid | 4% each | 1,200 s |
| a seahorse patriarch, a seahorse matriarch | One point each | 22.2% and 20%. The patriarch's raw weight is 20 of 90 once a later entry is left out | 1,200 s |
| a golden haired mermaid | One point | 20% | 1,200 s |
| a fierce impaler, a frenzied cauldron shark, a ferocious hammerhead | One roaming point each | 25%, 20%, 10% | 1,200 s |

- Phinigel's 12 hours also appears in extracts of the Project 1999 wiki and Allakhazam. Others give 6 to 12 hours.
- Undertow is 6 or 7 hours in Allakhazam extracts, against 8 in TAKP.
- The wiki puts the ferocious hammerhead near 1 in 15, against 10%.
- EQ Atlas (2000-07-16) lists most of these names.
- Auraline (1%), Nyrein, Priestess Auraia a frenzied bull shark and the tainted seahorse are gated later. The tainted seahorse's death script always leaves a corrupted seahorse. A swirlspine seahorse's death has a 44% chance of calling a Swirlspine Guardian at one fixed place, server (133, -22, -283).
- **Opening date is disputed.** One extract says the zone opened on 1999-10-28, another calls that date a revamp. The index keeps the date with low confidence.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server, partly copied from the Project 1999 wiki. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

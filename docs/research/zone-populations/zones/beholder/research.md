# Gorge of King Xorbb: findings

| Named | How it appears | Chance per roll | Timer |
| --- | --- | --- | --- |
| Lord Syrkl | One point with an evil eye | 50% | 360 s |
| Lord Sviir | One point with an evil eye | 50% | 360 s |
| Lord Soptyvr | Fixed, absent from the classic state | 100% | 25,200 s |
| a goblin alchemist | One roaming point, grid 32, with other goblins | 10% | 3,480 s |

- Most groups here hold two copies of each creature, one per era, so raw totals reach 200. Use one half at a time.
- The wiki gives 15% for Syrkl and Sviir and 25% for Soptyvr, whom TAKP and ProjectEQ treat as fixed. **Disputed.**
- EQ Atlas (2000-09-17) lists Lord Syrtil, Lord Soptyver and Brahm. The first two are probably spellings of Syrkl and Soptyvr.
- **Lord Soptyvr's launch status is unresolved.** That page shows he was known by September 2000, before Velious. TAKP stores him twice: one entry with no expansion limit and one from Velious on. The point itself is switched off by TAKP's flag Classic_OldWorldDrops, while Quarm, which shares most of this data, leaves it on. ProjectEQ has him with no date. Nothing found shows him in 1999, so mark him as Kunark at the latest and leave the launch value null.
- **His timer is disputed:** 7 hours in TAKP and one player report, 6.5 to 8 hours in another, and 4 hours in ProjectEQ and the Project 1999 wiki. The player reports and the Project 1999 value are search extracts.
- 26 roaming points use one route each. There are only 44 points in all.

**Bad data:** ProjectEQ point 7940 has Z -32767.88 and must not be used.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Project 1999 and Allakhazam claims come from search extracts. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

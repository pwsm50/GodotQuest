# Castle Mistmoore: findings

**Day and night replace the population.** Most interior groups hold one list for hours 5-18 (gypsies, nobles, deathly servants) and another for 19-4 (vampires, werewolves). Weights apply only within the active list.

| Named | Chance | Hours |
| --- | --- | --- |
| Maid Issis, Butler Syncall, Lasna Cheroon, Garton Viswin, Princess Cherista, a cloaked dhampyre, an avenging caitiff | 15% | any |
| Xicotl | 15%, with a Mistmoore guard 85 | any |
| Mynthi Davissi | 15% | 5-18. At night the point holds only werewolves |
| Enynti | fixed | any |
| Black Dire | Later era in TAKP, 14,400 s, also called by an advisor's script | any |

- TAKP uses 1,400 s, or 23:20. The wiki table says 22 minutes and adds that dawn and dusk (6 AM and 8 PM) reset vampires. Its zone page also carries a shorter 6.5 minute figure for a modern server.
- **Open point:** the wiki says living creatures are replaced at dawn and dusk. TAKP's hour windows only choose the next spawn and do not remove the living one. This decides whether a cycle advances without a kill.
- The dhampyre's 11 minutes and Xicotl's 22 minutes on the wiki do not agree with one shared timer.
- The avenging caitiff is a quest NPC. A completed hand-in removes him and starts his timer.
- EQ Atlas lists Mayong Mistmoore. Neither database has him.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server, partly copied from the Project 1999 wiki. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

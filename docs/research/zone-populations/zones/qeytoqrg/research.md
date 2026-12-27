# Qeynos Hills: findings

## Pyzjn and Varsoon

This is the best documented hour-based cycle outside South Karana. TAKP has **two independent points** in group g214589, at `/loc` (4690, -780) and (4943, -556). Both use grid 26 and a 180 s timer.

| Hours 5-18 | Weight | Hours 19-4 | Weight |
| --- | --- | --- | --- |
| a mangy rat | 3 | **Varsoon** | 3 |
| a brown bear | 5 | a decaying skeleton | 5 |
| a fire beetle | 7 | **Pyzjn** | 7 |
| a grizzly bear | 15 | a skeleton | 15 |
| a gray wolf | 20 | a dread corpse | 20 |
| a giant rat | 20 | a skeleton | 20 |
| a large rat | 30 | a putrid skeleton | 30 |

**A developer table agrees.** A [2017 Allakhazam post](https://everquest.allakhazam.com/db/npc.html?id=3677) repeats a live encounter table that its author believed came from an EverQuest developer. It is named for Varsoon and Pyzjn. It pairs each day creature with a night one and carries the same weights: 3, 5, 15, 30, 7, 20 and 20. The attribution is second hand and its era is not stated, so confidence is medium. It is still the strongest support found for TAKP weights in any zone.

**Rules**

- A roll at night gives Pyzjn 7% and Varsoon 3%. A roll by day gives neither.
- The hour is read when the creature spawns, not when the last one died. A kill just before 19:00 can count.
- Any occupant of these two points advances the cycle, by day or night. A skeleton from any other point does not.
- With two independent points, both can exist together, and nothing stops two Pyzjns.
- **Despawn:** in TAKP's script, a Pyzjn or Varsoon left alive for 2 hours 24 minutes leaves when next at waypoint 0 in hours 5-18, then the normal timer runs. A plain sunrise does not remove them.
- Varsoon's death always leaves Varsoon the Undying at the body, on grid 26.

**Conflicts**

| Claim | Source | Assessment |
| --- | --- | --- |
| About 11.5 minutes between spawns | Project 1999 hunting guide, extract | Conflicts with 180 s |
| 3 minutes | older forum post, extract | Agrees with TAKP |
| Five known places, and a six-spawn cycle on Project 1999 Green | Project 1999, extract | Describes a larger set than TAKP's two points |
| Varsoon can appear by day or from another point | player posts, extract | Not supported by TAKP's group. The day claim fits a leftover from the night |

**Test plan:** force hour 18 and hour 19 rolls at both points and check the two tables. Run 10,000 night rolls and expect 7% and 3%. Leave Pyzjn alive past the limit and check the waypoint and hour rule. Kill Varsoon and check the second form. Save and reload with one point down, and with the despawn clock running.

## Other named

| Named | How it appears | Chance per roll | Timer |
| --- | --- | --- | --- |
| Hadden | Fixed | 100% | 21,600 ± 108 s |
| Gnasher Furgutt | Fixed route, grid 14 | 100% | 1,800 ± 250 s |
| a gnoll hunter | One point with bear, wolves, beetle, pup and grizzly at 16 each | 4% | 360 s |
| Tovax Vmar, Scruffy | One route, grid 13, hours 19-6 and 7-18 | 100% in its hours | 225 s |
| Cros Treewind | Fixed route, grid 6 | 100% | 1,200 s |
| Twelve travelers (Barn Bloodstone and others) | One route, grid 12 | 8-9% each | 360 s |

- Hadden's six hours agree with Allakhazam and part of the wiki. The wiki's own page says 6 to 8 minutes.
- The EQ Atlas page has no original date.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Project 1999 and Allakhazam claims come from search extracts. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

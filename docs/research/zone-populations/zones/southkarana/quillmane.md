# Quillmane, South Karana

**Finding.** Quillmane belongs to one zone-wide pool with a single living member. Killing that member, whatever it is, starts a shared timer, and the pool then rolls a new member at one of many points. No species qualifies as such: only the individual mob holding the pool's slot does. This structure is well supported on live servers from 2005 onward and in two emulator databases. **Nothing found shows whether it worked this way in 1999.**

| Question | Answer | Confidence |
| --- | --- | --- |
| One shared pool? | Yes, on live since 2005 and in TAKP | high for later eras, unknown for 1999 |
| Timer | 78 s in 2005-2007, about 63-70 s in 2018-2026 | high for those dates |
| Chance per eligible roll | 21 of 192 logged rolls in 2026, 10.9% | medium for 2026, unknown for 1999 |
| Points | 58 in TAKP, 57 distinct places | medium |
| Chance per random kill | 0.08% in TAKP (18% of 1 mob in about 234) | derived from the emulator only |

## Emulator data

**TAKP and Quarm.** Group `takp:g223791`, `spawn_limit` 1, 58 points (`takp:368363`-`368368`, `takp:368412`-`368463`), 78 s with no variance, no hour windows or conditions. Quarm has the same weights but descends from TAKP, so it is not a second witness. `368429` and `368449` are at the same place.

| Member (type ID) | Raw weight, sum 100 | Expected copies elsewhere in the zone | Chance that a random one holds the slot |
| --- | --- | --- | --- |
| a lion (14014) | 23 | 11.5 | 2.0% |
| **Quillmane (14139)** | **18** | 0 | 100% |
| a lioness (14003) | 14 | 3.0 | 4.5% |
| an escaped Splitpaw gnoll (14012) | 13 | 5.5 | 2.3% |
| an elephant (14044) | 10 | 5.2 | 1.9% |
| a mist wolf (14001) | 8 | 7.7 | 1.0% |
| aviak egret (14034) | 3 | 11.7 | 0.3% |
| a shadow wolf (14038) | 3 | 5.5 | 0.5% |
| centaur sheltie (14088) | 3 | 11.7 | 0.3% |
| centaur charger (14231) | 2 | 6.2 | 0.3% |
| aviak harrier (14043) | 1 | 7.5 | 0.1% |
| centaur foal (14056) | 1 | 8.9 | 0.1% |
| a cyclops (14162) | 1 | 1.1 | 0.9% |

A second lioness type, 14004, has the same name and is **not** in the pool. It has about 8.3 copies elsewhere, so most lionesses can never matter.

How the server applies this ([EQMacEmu source](https://github.com/EQMacEmu/Server/tree/main/zone), `spawn2.cpp` `UpdateGroupTimers`):

1. While a member lives, the other points cannot spawn.
2. When it dies or despawns, all the group's timers are reset together to the remaining time.
3. At expiry one of the free points is picked evenly at random. The weights then choose the member.
4. There is no "no spawn" result. The weights total 100 and something always appears.

**ProjectEQ.** The export has no Quillmane. Instead `a_lioness`, `#a_lioness`, `an_elephant_calf` and `#an_elephant_calf` run a death script. If Quillmane is not up, a roll of 1-100 gives 3 + 4 + 4 = **11%** at three fixed places.

| Roll share | Server X, Y, Z | /loc Y, X, Z | Grid |
| --- | --- | --- | --- |
| 3% | 3210, -6821.6, 38.3 | -6821.6, 3210, 38.3 | 101 |
| 4% | -2761.8, -6076, 0.7 | -6076, -2761.8, 0.7 | 102 |
| 4% | -2333.8, 1296.5, 38.7 | 1296.5, -2333.8, 38.7 | 103 |

Here every lioness and calf death counts, there is no 78 s cycle, and Quillmane appears at once. The player reports below contradict this model.

## Routes in TAKP

Each point is tied to one grid. Coordinates are in [takp.json](takp.json).

| Grid | Points | Waypoints | Type | Pauses |
| --- | --- | --- | --- | --- |
| 1 | 20 | 42 | circular: last waypoint leads to the first | full listed time |
| 2 | 19 | 10 | patrol: reverses at each end | full listed time |
| 3 | 19 | 38 | circular | full listed time |

Only grid 2 reverses. Some legs exceed 5,000 units, so a straight walk crosses hills and needs ground following. TAKP does not record a spawn facing: every pool point has heading 0. Quillmane is a race 125 pegasus, level 30, size 7, walk 0.5, run 1.25. The waypoints sit near ground level, so sustained flight is not shown by the data. EQ Atlas (text 2002-04-24) says she flies across the northern edge or middle of the zone.

## Competing accounts

| Claim | Source and date | Assessment |
| --- | --- | --- |
| Occasionally flies across the north edge or middle | [EQ Atlas](https://eqatlas.ca/southernkarana.html), 2002-04-24 | A sighting, not a spawn rule. The only period evidence found |
| One placeholder at a time, about 80 s; another poster measures exactly 78 s | [Allakhazam](https://everquest.allakhazam.com/db/npc.html?id=3677), 2005 | Strong for 2005 |
| 78 s, more than 60 consecutive spawns followed | Allakhazam, April 2007 | Strong |
| Weights from memory: lion 19, gnoll 17, elephant 13, Quillmane 11, others less | [Allakhazam](https://everquest.allakhazam.com/db/npc.html?id=14838), June 2009 | Similar order to the logs. Self-described as memory |
| 66 s, "was 78"; about 11%; list of points | Allakhazam, 2018 | Agrees with logs |
| 63-64 s by stopwatch | Allakhazam, November 2020 | Agrees |
| Several chains can produce her, each marked by "an elephant" | Allakhazam, 2022 | Unconfirmed. Another poster says elephants are not unique to the cycle, and TAKP agrees |
| About 66 s; an NPC killing Quillmane still advanced the cycle | [EQL Wiki](https://eqlwiki.com/Quillmane), September 2026 | Strong for that server |
| Elephant calf and lioness near the aviak tree are the triggers | EQL Wiki zone page, undated older text | Matches ProjectEQ's script, contradicted by the logs |
| Emulator code once used three fixed points, later 50 or more; another table gives 7% | Project 1999 forum, search extracts only | Emulator history. Pages could not be read |
| Treants, cyclopes, Cracktusk and aviaks | Disputed across posts | Aviaks: yes. Treant: seen in the May 2026 log and noted on the EQL Wiki, absent from TAKP. Cyclops: TAKP only. Cracktusk: separate cycle |

## Checking the rate

Only rolls after the first Quillmane are counted, because before that the player may be on the wrong mob.

| Log | Rolls | Quillmane | Share |
| --- | --- | --- | --- |
| Live, 2018-11-10 | 22 | 8 | 36.4% |
| Live, 2026-05-12 | 55 | 6 | 10.9% |
| EQ Legends, 2026-09-05 | 90 | 9 | 10.0% |
| EQ Legends, 2026-09-18 | 47 | 6 | 12.8% |

- The three 2026 logs give 21 of 192, or 10.9% (95% range 7-16%). They fit 11%. A true 18% would give so few only 0.5% of the time.
- The 2018 log is far higher. An 11% rate would give 8 or more of 22 only 0.2% of the time. That server may have had a rare-spawn bonus, or the player may have posted a lucky run. It is not pooled with the others.
- Logs that end on a Quillmane slightly overstate the rate.
- 2026 evidence describes 2026 servers. It does not show that TAKP's 18% is wrong for 2002, or what 1999 used.
- "A lioness always follows Quillmane" fails: the logs show wolves, gnolls, elephants, lions, foals and Quillmane herself.

## Recommendation for Camp Check

Use one linked pool: one living member, 78 s, no variance, the 58 TAKP points and their grids. **Label the timer and weights as a reconstruction.** For the rate, 11% has better support than 18%, from player logs, the 2009 list and the ProjectEQ script. If 11% is used, the other weights need rescaling, and that is a design choice rather than a source value. Do not use the death-script model.

**Launch warning:** an escaped Splitpaw gnoll (raw 13 in her pool) probably arrived with the patch of 2000-04-10, when the old Splitpaw gnolls moved outdoors. What held that share before is unknown. If it was simply absent, her TAKP share would be 18 of 87, or 20.7%. This is arithmetic, not evidence, so keep the rate marked as a reconstruction.

- **Advances the cycle:** any death of the current member, including by another NPC. In the emulator a despawn also counts.
- **Does not:** killing the same species outside the pool, killing several mobs quickly, waiting while the member lives, day or night.
- **Coexistence:** Quillmane never coexists with another pool member. She can coexist with every other South Karana cycle.
- **Despawn:** no despawn rule is recorded. An unkilled member blocks the pool indefinitely.
- **Persist:** member type, point, grid, waypoint and direction, position, health, remaining time and random state.
- **Restart:** the emulator reads saved spawn times. What a 1999 zone reset did to the pool is unknown.

## Test plan

1. Simulate 20,000 rolls. Each member's share should fall within 1 point of its weight, and each of the 58 points should receive about 1.7% of spawns.
2. Follow 200 cycles and confirm that no more than one member is ever alive.
3. Kill ten lionesses of type 14004 and ten pool-type lionesses outside the slot. The pool timer must not start.
4. Let a guard kill the member. The timer must start.
5. Save with 40 s left, reload and confirm 40 s remain. Save with a member mid-route and confirm its waypoint and direction.
6. At 11%, 26 rolls give a 95% chance of at least one Quillmane. At 18% it is 16.

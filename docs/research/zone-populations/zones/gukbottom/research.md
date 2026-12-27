# Lower Guk: findings

Nearly every point uses **1,714 s** (28:34). Each named below has its own point.

| Named | Stand-ins at the same point | Chance | Wiki |
| --- | --- | --- | --- |
| a ghoul assassin | wan ghoul knight 50, zol ghoul knight 25, grid 61 | 25% | 20% |
| a ghoul supplier | wan ghoul knight 75 | 25% | 25% |
| the ghoul lord | guk ghoul knight 40 and five others | 25% | 25% |
| the ghoul arch magi | kor wizard 50, jin wizard 15, yun wizard 10 | 25% | 25% |
| a ghoul executioner, savant, sage, scribe, ritualist, cavalier, sentinel | mixed ghoul knights and wizards | 25% each | 14% to 100% |
| the froglok king | guk knight 45, guk shaman 25, jin shaman 5 | 25% | 20% |
| a froglok noble, crusader, tactician, herbalist, yun priest | mixed frogloks | 25% each | 17% to 50% |
| a minotaur patriarch | greater minotaur 40, vis knight 35, grid 4 | 25% | 30% |
| a minotaur elder | greater minotaur 50, vis knight 25, grid 19 | 25% | - |
| Raster of Guk | greater minotaur 49, vis knight 49 | 2% | - |

## The frenzied ghoul

The frenzied ghoul is **not** a one-point 25% named in TAKP. Group g66147 has **three independent points**. Each gives a frenzied ghoul 5%, a bloodthirsty ghoul 50%, a dar ghoul knight 15%, a zol ghoul knight 10%, and four others at 5% each.

| Source | Chance | Timer |
| --- | --- | --- |
| TAKP | 5% at each of three points | 1,714 s |
| Project 1999 wiki, extract | 8% at various places | 28 min |
| EQ Legends wiki, extract | 100% at one place | 9.5 min |
| Allakhazam, extract | not given | 23 min |

The first two agree on the shape of the cycle: several places and a low chance. The third describes a changed server. **Recommendation:** use three points and 5% as TAKP does, and note 8% as the alternative.

## Raster of Guk

Raster has 2% at **one point**, `/loc` (944, -386), with a greater minotaur 49 and a froglok vis knight 49. The game clock also drives it. TAKP's condition named Raster turns off at 8:00 and on at 10:00.

| Game hour | What TAKP does |
| --- | --- |
| 8:00 | removes whatever stands at the point |
| 10:00 | rolls at once, even if nothing was killed |
| 10:00 to 8:00 | a kill starts the normal 1,714 s timer |

Events at 5:00 and 19:00 also set the condition on. It is normally on already, so they do nothing.

**Player accounts describe the same clock.** The Project 1999 wiki, seen as an extract, says Raster or his placeholder leaves at 8 AM and returns at 10 AM, that nothing needs to be present for the 10 AM spawn, and that he can appear on any roll. This is the closest match between data and players found for any triggered cycle. A Project 1999 forum post calls the free 10 AM roll a bug, so **its place in 1999 is disputed**.

**Chance and wait**

- A game day is 72 minutes. The 10 AM roll plus two prompt kills gives three rolls a day, and the wiki says three as well.
- At TAKP's 2% that averages 50 rolls, or about 20 hours. At the 5% that players estimate it is 20 rolls, or about 8 hours. Both are calculations.
- Timer reports are 28 minutes on Project 1999, 27 on a 2020 progression server and 23:40 on live.

**Does not qualify:** any other minotaur or vis knight. Slaythe the Slayer's point has the same two species and is a different, later cycle.

**Save:** the living mob or remaining timer, the game hour and the condition value.

**Test plan:** cross 8:00 with the placeholder alive and expect it gone. Cross 10:00 with no kill and expect one roll. Kill at 7:50 and confirm that nothing spawns before 10:00. Cross 5:00 and 19:00 and expect no change. Simulate 20,000 rolls and expect 2%.

**Other:** the ghoul arch magus replaces the arch magi in a later state. EQ Atlas (2000-07-17) lists Brother Raster. Grid 52 has no waypoints.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Project 1999 and Allakhazam claims come from search extracts. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).

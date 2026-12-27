# Blackburrow · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a gnoll](#t00256) · [an elite gnoll guard](#t00257) · [Lord Elgnub](#t00258) · [Scout Malityn](#t00259)

## T00256

**a gnoll** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/blackburrow/%23a_gnoll.lua)

NPC candidates 17003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_with\_timer |

## T00257

**an elite gnoll guard** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/blackburrow/%23an_elite_gnoll_guard.lua)

NPC candidates 17112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_with\_timer |

## T00258

**Lord Elgnub** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/blackburrow/Lord_Elgnub.lua)

NPC candidates 17029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_with\_timer |

## T00259

**Scout Malityn** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/blackburrow/Scout_Malityn.lua)

NPC candidates 17028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Bag of Rations #27498 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/blackburrow/Scout_Malityn.lua#L5) thankful, rations, regards, teacher, hungry • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward Malityn's Report #27420 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


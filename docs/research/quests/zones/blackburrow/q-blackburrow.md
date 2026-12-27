# Blackburrow · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a gnoll](#q00376) · [an elite gnoll guard](#q00377) · [Lord Elgnub](#q00378) · [Scout Malityn](#q00379)

## Q00376

**a gnoll** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/blackburrow/%23a_gnoll.lua)

NPC candidates 17003

Source text matches [T00256](../../zones/blackburrow/t-blackburrow.md#t00256). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00377

**an elite gnoll guard** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/blackburrow/%23an_elite_gnoll_guard.lua)

NPC candidates 17112

Source text matches [T00257](../../zones/blackburrow/t-blackburrow.md#t00257). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00378

**Lord Elgnub** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/blackburrow/Lord_Elgnub.lua)

NPC candidates 17029

Source text matches [T00258](../../zones/blackburrow/t-blackburrow.md#t00258). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00379

**Scout Malityn** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/blackburrow/Scout_Malityn.lua)

NPC candidates 17028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Bag of Rations #27498 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/blackburrow/Scout_Malityn.lua#L5) thankful, rations, regards, teacher, hungry • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward Malityn's Report #27420 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


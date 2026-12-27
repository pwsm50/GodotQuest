# broodlands · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Brood Drone](#i00579) · [Grel Strongboom](#i00580) · [player](#i00581)

## I00579

**Brood Drone** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Brood_Drone.lua)

NPC candidates 337060, 337090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(337060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(337090) | [L4 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Brood_Drone.lua#L4) You've, Something's, rumbling, furious, stirred, jungle, really • spawn2 The\_Broodqueen · 337254, 0, 0, 1403, -282, 26.47, 253 |
| event\_death\_complete · 5 | otherwise | [L6 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Brood_Drone.lua#L6) beyond, caused, rustle, sounds, brush · conflict |

## I00580

**Grel Strongboom** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Grel_Strongboom.lua)

NPC candidates 337250

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Grel_Strongboom.lua#L3) Where's, despicable, a'fore, bloody, leave, place · standing, question |
| event\_waypoint\_arrive · 4 | e.wp == 11 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Grel_Strongboom.lua#L5) Where's, despicable, a'fore, bloody, leave, place · standing, question |
| event\_waypoint\_arrive · 6 | e.wp == 19 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Grel_Strongboom.lua#L7) Grr, Minions, Search, thing, i'll, it's, last · directions |
| event\_waypoint\_arrive · 8 | e.wp == 24 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Grel_Strongboom.lua#L9) Filthy, despicable, disgusting, quickly, place, hope · directions |
| event\_waypoint\_arrive · 10 | e.wp == 35 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Grel_Strongboom.lua#L11) Where's, despicable, a'fore, bloody, leave, place · standing, question |
| event\_waypoint\_arrive · 12 | e.wp == 40 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/Grel_Strongboom.lua#L13) Arr, Grel, Minions, retreat, whelps, count, guard, later · directions |
| event\_spawn · - | — | spawn2 a\_Grelian\_bonebreaker · 337039, 87, 0, 1573, 734, 26.93, 295 |
| event\_spawn · - | — | spawn2 a\_Grelian\_pactbinder · 337052, 87, 0, 1573, 734, 26.93, 295 |
| event\_spawn · - | — | spawn2 a\_Grelian\_firelunger · 337063, 87, 0, 1573, 734, 26.93, 295 |
| event\_spawn · - | — | spawn2 a\_Grelian\_woundmender · 337112, 87, 0, 1573, 734, 26.93, 295 |
| event\_spawn · - | — | spawn2 a\_Grelian\_backslicer · 337116, 87, 0, 1573, 734, 26.93, 295 |

## I00581

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 4 | e.corpse:IsNPCCorpse() and e.item.ID == 60284 | [L5 Popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/broodlands/player.lua#L5) Journey, Yar, Lir, questions, creature, answers, possess, uncover · directions, question • set\_timer "remove\_symbol", 100 |
| event\_timer · - | — | RemoveItem ? #60284 |
| event\_timer · - | — | stop\_timer "remove\_symbol" |


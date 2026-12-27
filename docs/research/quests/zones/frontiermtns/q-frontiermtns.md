# Frontier Mountains · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[92118](#q01434) · [a human skeleton](#q01436) · [a sarnak spy](#q01437) · [FMCycle](#q01438) · [Mentrax Mountainbone](#q01435) · [script init](#q01439)

## Q01434

**92118** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/frontiermtns/92118.lua)

**Inputs** · hail / veltar / master rinmark sent / coppernickel key

Source text matches [T01309](../../zones/frontiermtns/t-frontiermtns.md#t01309). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01436

**a human skeleton** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/frontiermtns/a_human_skeleton.lua)

NPC candidates 92084

Source text matches [T01311](../../zones/frontiermtns/t-frontiermtns.md#t01311). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01437

**a sarnak spy** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/frontiermtns/a_sarnak_spy.lua)

NPC candidates 92107

**Inputs** · proceed / report

Source text matches [T01312](../../zones/frontiermtns/t-frontiermtns.md#t01312). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01438

**FMCycle** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/frontiermtns/encounters/FMCycle.lua)

NPC candidates 92042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CycleSpawn · - | — | set\_timer "FMSpawn", 5000 |
| CycleTimer · - | — | stop\_timer "FMSpawn" |
| CycleTimer · 16 | Cycle1 == 3 | GoblinSE GoblinSE e |
| CycleTimer · 18 | Cycle1 == 2 | GiantSW GiantSW e |
| CycleTimer · 20 | otherwise | BurynaiNW BurynaiNW e |
| CycleTimer · 23 | Cycle2 == 3 | BruteSE BruteSE e |
| CycleTimer · 25 | Cycle2 == 2 | MiscSW MiscSW e |
| CycleTimer · 27 | otherwise | SarnakNW SarnakNW e |
| GoblinSE · 40 | location == 6 | spawn2 a\_goblin\_raider · goblin, 28, 0, -3247, -2839, -376, 0 |
| GoblinSE · 42 | location == 5 | spawn2 a\_goblin\_raider · goblin, 28, 0, -1417, -3093, -435, 0 |
| GoblinSE · 44 | location == 4 | spawn2 a\_goblin\_raider · goblin, 28, 0, -1682, -2082, -370, 0 |
| GoblinSE · 46 | location == 3 | spawn2 a\_goblin\_raider · goblin, 28, 0, -2320, -2071, 55, 0 |
| GoblinSE · 48 | location == 2 | spawn2 a\_goblin\_raider · goblin, 28, 0, -2255, -2642, -425, 0 |
| GoblinSE · 50 | otherwise | spawn2 a\_goblin\_raider · goblin, 28, 0, -2812, -2431, -420, 0 |
| GoblinSE · - | — | CheckNPCSpawn CheckNPCSpawn goblin |
| GiantSW · 65 | location == 6 | spawn2 a\_mountain\_giant\_hillock · giant, 28, 0, 504, -3191, -499, 0 |
| GiantSW · 67 | location == 5 | spawn2 a\_mountain\_giant\_hillock · giant, 28, 0, 3088, -549, -70, 0 |
| GiantSW · 69 | location == 4 | spawn2 a\_mountain\_giant\_hillock · giant, 28, 0, 3043, 48, -35, 0 |
| GiantSW · 71 | location == 3 | spawn2 a\_mountain\_giant\_hillock · giant, 28, 0, 2297, -288, -70, 0 |
| GiantSW · 73 | location == 2 | spawn2 a\_mountain\_giant\_hillock · giant, 28, 0, 1483, 226, -45, 0 |
| GiantSW · 75 | otherwise | spawn2 a\_mountain\_giant\_hillock · giant, 28, 0, 1083, -604, -165, 0 |
| GiantSW · - | — | CheckNPCSpawn CheckNPCSpawn giant |
| BurynaiNW · 90 | location == 6 | spawn2 a\_Burynai\_miner · burynai, 28, 0, 3006, 1960, 233, 0 |
| BurynaiNW · 92 | location == 5 | spawn2 a\_Burynai\_miner · burynai, 28, 0, 2430, 1534, 240, 0 |
| BurynaiNW · 94 | location == 4 | spawn2 a\_Burynai\_miner · burynai, 28, 0, 2770, 2088, 170, 0 |
| BurynaiNW · 96 | location == 3 | spawn2 a\_Burynai\_miner · burynai, 28, 0, 2172, 2830, 270, 0 |
| BurynaiNW · 98 | location == 2 | spawn2 a\_Burynai\_miner · burynai, 28, 0, 3333, 2794, 180, 0 |
| BurynaiNW · 100 | otherwise | spawn2 a\_Burynai\_miner · burynai, 28, 0, 3449, 1924, 170, 0 |
| BurynaiNW · - | — | CheckNPCSpawn CheckNPCSpawn burynai |
| BruteSE · 115 | location == 6 | spawn2 a\_gorging\_brute · brute, 28, 0, -3247, -2839, -376, 0 |
| BruteSE · 117 | location == 5 | spawn2 a\_gorging\_brute · brute, 28, 0, -1417, -3093, -435, 0 |
| BruteSE · 119 | location == 4 | spawn2 a\_gorging\_brute · brute, 28, 0, -1682, -2082, -370, 0 |
| BruteSE · 121 | location == 3 | spawn2 a\_gorging\_brute · brute, 28, 0, -2320, -2071, 55, 0 |
| BruteSE · 123 | location == 2 | spawn2 a\_gorging\_brute · brute, 28, 0, -2255, -2642, -425, 0 |
| BruteSE · 125 | otherwise | spawn2 a\_gorging\_brute · brute, 28, 0, -2812, -2431, -420, 0 |
| BruteSE · - | — | CheckNPCSpawn CheckNPCSpawn brute |
| MiscSW · 140 | location == 6 | spawn2 a\_mountain\_giant\_hillock · misc, 28, 0, 504, -3191, -499, 0 |
| MiscSW · 142 | location == 5 | spawn2 a\_mountain\_giant\_hillock · misc, 28, 0, 3088, -549, -70, 0 |
| MiscSW · 144 | location == 4 | spawn2 a\_mountain\_giant\_hillock · misc, 28, 0, 3043, 48, -35, 0 |
| MiscSW · 146 | location == 3 | spawn2 a\_mountain\_giant\_hillock · misc, 28, 0, 2297, -288, -70, 0 |
| MiscSW · 148 | location == 2 | spawn2 a\_mountain\_giant\_hillock · misc, 28, 0, 1483, 226, -45, 0 |
| MiscSW · 150 | otherwise | spawn2 a\_mountain\_giant\_hillock · misc, 28, 0, 1083, -604, -165, 0 |
| MiscSW · - | — | CheckNPCSpawn CheckNPCSpawn misc |
| SarnakNW · 165 | location == 6 | spawn2 a\_Sarnak\_dragoon · sarnak, 28, 0, 3006, 1960, 233, 0 |
| SarnakNW · 167 | location == 5 | spawn2 a\_Sarnak\_dragoon · sarnak, 28, 0, 2430, 1534, 240, 0 |
| SarnakNW · 169 | location == 4 | spawn2 a\_Sarnak\_dragoon · sarnak, 28, 0, 2770, 2088, 170, 0 |
| SarnakNW · 171 | location == 3 | spawn2 a\_Sarnak\_dragoon · sarnak, 28, 0, 2172, 2830, 270, 0 |
| SarnakNW · 173 | location == 2 | spawn2 a\_Sarnak\_dragoon · sarnak, 28, 0, 3333, 2794, 180, 0 |
| SarnakNW · 175 | otherwise | spawn2 a\_Sarnak\_dragoon · sarnak, 28, 0, 3449, 1924, 170, 0 |
| SarnakNW · - | — | CheckNPCSpawn CheckNPCSpawn sarnak |
| GoblinDeath · - | — | GiantSW GiantSW e |
| GiantDeath · - | — | BurynaiNW BurynaiNW e |
| BurynaiDeath · - | — | GoblinSE GoblinSE e |
| BruteDeath · - | — | MiscSW MiscSW e |
| MiscDeath · - | — | SarnakNW SarnakNW e |
| SarnakDeath · - | — | BruteSE BruteSE e |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.timer 92042 CycleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.spawn 92042 CycleSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.death\_complete GoblinCycle GoblinDeath |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.death\_complete GiantCycle GiantDeath |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.death\_complete BurynaiCycle BurynaiDeath |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.death\_complete BruteCycle BruteDeath |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.death\_complete MiscCycle MiscDeath |
| event\_encounter\_load · - | — | register\_npc\_event "FMCycle" Event.death\_complete SarnakCycle SarnakDeath |

## Q01435

**Mentrax Mountainbone** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/frontiermtns/Mentrax_Mountainbone.lua)

NPC candidates 92148

**Inputs** · hail / wenden sent me

Source text matches [T01310](../../zones/frontiermtns/t-frontiermtns.md#t01310). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01439

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/frontiermtns/script_init.lua)

Source text matches [T01314](../../zones/frontiermtns/t-frontiermtns.md#t01314). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


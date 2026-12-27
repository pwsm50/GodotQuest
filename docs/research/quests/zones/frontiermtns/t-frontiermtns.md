# Frontier Mountains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[92118](#t01309) · [a human skeleton](#t01311) · [a sarnak spy](#t01312) · [FMCycle](#t01313) · [Mentrax Mountainbone](#t01310) · [script init](#t01314)

## T01309

**92118** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/92118.lua)

**Inputs** · hail / veltar / master rinmark sent / coppernickel key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/92118.lua#L4) definitely, unfamiliar, different, shackles, design |
| event\_say · 5 | e.message:findi("veltar") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/92118.lua#L6) \[sent\] · shines, soiled, glint, face, hope · directions, question |
| event\_say · 7 | e.message:findi("master rinmark sent") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/92118.lua#L8) \[coppernickel key\] · coppernickel, required, shackles, release, shackle · request, directions, gratitude |
| event\_say · 9 | e.message:findi("coppernickel key") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/92118.lua#L10) Part, chattering, recognized, overheard, remainder, combined |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/92118.lua#L16) coppernickel, shackles, deliver, shackle, bronze · request, gratitude, trade |
| event\_trade · 18 | A Coppernickel Key #12839 + Shackle of Copper #4194 + Shackle of Bronze #4195 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/92118.lua#L19) coppernickel, darkness, shackles, removes, shackle • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • QuestReward Shackle of Steel #4196 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01311

**a human skeleton** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/a_human_skeleton.lua)

NPC candidates 92084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Wood Painting #20475 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/a_human_skeleton.lua#L5) disintegrate, collapsing, scatters, begins, ground • QuestReward Silver Chained Locket #20476 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01312

**a sarnak spy** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/a_sarnak_spy.lua)

NPC candidates 92107

**Inputs** · proceed / report

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("proceed") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/a_sarnak_spy.lua#L8) \[get the report\] · Skargus, Iksar, Cabilis, Droga, outskirts, actually, finished, troubles, courier · directions, question |
| event\_say · 9 | e.message:findi("report") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/a_sarnak_spy.lua#L10) Okay, Droga, Warslik's, Skargus, Gragbar, unimpressed, warlord's, insignia, believe, clearly · request, directions, conflict, question • SummonCursorItem Forged Note to Courier #6471 |
| event\_trade · 18 | Traitor's note #6472 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/a_sarnak_spy.lua#L19) \[proceed\] · completing, dependable, penmanship, illegible, situation · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01313

**FMCycle** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/encounters/FMCycle.lua)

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

## T01310

**Mentrax Mountainbone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/Mentrax_Mountainbone.lua)

NPC candidates 92148

**Inputs** · hail / wenden sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/Mentrax_Mountainbone.lua#L3) dinner · standing |
| event\_say · 4 | e.message:findi("wenden sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/Mentrax_Mountainbone.lua#L5) Wenden, Don't, monocle, wanting, either, unless, can't · request, question |
| event\_trade · 11 | Giant Sized Monocle #20678 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/Mentrax_Mountainbone.lua#L12) actually, giants, block, found · gratitude · variable • QuestReward Rejesiam Ore #20666 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01314

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frontiermtns/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "FMCycle" |


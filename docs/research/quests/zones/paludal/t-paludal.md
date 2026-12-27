# The Paludal Caverns · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A rain of spores](#t02816) · [Daesorak Steelknuckle](#t02817) · [Diojb Waksom](#t02818) · [Farlol Duriclo](#t02819) · [Noppta Mottun](#t02820) · [Overslo Herlsal](#t02821)

## T02816

**A rain of spores** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/A_rain_of_spores.lua)

NPC candidates 156117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 65, ex + 65, ey - 65, ey + 65, ez - 10, ez + 20 |
| event\_enter · - | — | CastSpell 2770, player.ID, 0, 0 |
| event\_enter · - | — | depop\_with\_timer |

## T02817

**Daesorak Steelknuckle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua)

NPC candidates 156067

**Inputs** · hail / supplies / retrieve the mining pick / return a letter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L5) dangerous, stranger, supplies, finest, miners · question |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L7) Mostly, Coglirax, Shadowhaven, Coggo, interested, operation, smoothly, supplies, deliver · request |
| event\_say · 8 | e.message:findi("retrieve the mining pick") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L9) Excellent, Terasol, Katta, retrieve, supplies, mining, needs, stray · request · variable • SummonCursorItem A Jarbled Note #4754 |
| event\_say · 11 | e.message:findi("return a letter") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L12) Without, Aliane, Patriarch, journeys, project, telling, finish, return · request, gratitude · variable • SummonCursorItem Letter to Aliane #4756 |
| event\_trade · 20 | Bag of Rations #4747 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L21) \[retrieve the mining picks\] · Coggo, Katta, operation, retrieve, returned, haven't, friend · request, question • Faction House of Stout #1512 5 • Faction Traders of the Haven #1508 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | A Bundle of Mining Picks #4755 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L26) \[return a letter\] · Dis, delivered, operation, outlander, supplies, letter · request, question · variable • Faction House of Stout #1512 5 • Faction Traders of the Haven #1508 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p • yippee yippee e |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| yippee · - | — | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L36) Hurray |
| yippee · - | — | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L37) Hurray |
| yippee · - | — | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L38) Hurray |
| yippee · - | — | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Daesorak_Steelknuckle.lua#L39) Hurray |
| yippee · - | — | DoAnim 8 |
| yippee · - | — | DoAnim 8 |
| yippee · - | — | DoAnim 8 |
| yippee · - | — | DoAnim 8 |

## T02818

**Diojb Waksom** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Diojb_Waksom.lua)

NPC candidates 156065

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Diojb_Waksom.lua#L3) Greetins, Deres, Daesorak, concerning, operation, someone, meself, mining · variable |

## T02819

**Farlol Duriclo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Farlol_Duriclo.lua)

NPC candidates 156066

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Farlol_Duriclo.lua#L3) Allo, Aye, Daesorak, schedule, indeed, mining, caves, keeps · directions · variable |

## T02820

**Noppta Mottun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Noppta_Mottun.lua)

NPC candidates 156064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Noppta_Mottun.lua#L3) Dwarven, halfling, thinking, amongst, indeed, miners · greeting · variable |

## T02821

**Overslo Herlsal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Overslo_Herlsal.lua)

NPC candidates 156061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paludal/Overslo_Herlsal.lua#L3) Har, appear, dainty, looks, miner, dont · question · variable |


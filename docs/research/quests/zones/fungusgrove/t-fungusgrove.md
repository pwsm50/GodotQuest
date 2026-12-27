# The Fungus Grove · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Callers](#t01358) · [Draz Nurakk](#t01352) · [Draz Nuraks Warder](#t01353) · [Ebben Quickblade](#t01354) · [Rebecca Cabbageleaf](#t01355) · [Scout Halmia](#t01356) · [script init](#t01359) · [Thar Anton](#t01357)

## T01358

**Callers** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua)

NPC candidates 157099, 157006, 157010, 157011, 157004, 157012, 157023, 157003, 157037, 157070

**Inputs** · hail / blargrot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GovernorSpawn · - | — | set\_timer "SpawnCallers", 60000 |
| GovernorTimer · 106>111 | e.timer == "SpawnCallers" → not elist:IsMobSpawnedByNpcTypeID(GROO\_TOWN) and not elist:IsMobSpawnedByNpcTypeID(GROO\_GRID) and not elist:IsMobSpawnedByNpcTypeID(GROO\_CAVE) | unique\_spawn #Caller\_Groo · GROO\_TOWN, 0, 0, loc.x, loc.y, loc.z, loc.h |
| GovernorTimer · 106>119 | e.timer == "SpawnCallers" → not elist:IsMobSpawnedByNpcTypeID(MURKIN\_TOWN) and not elist:IsMobSpawnedByNpcTypeID(MURKIN\_GRID) and not elist:IsMobSpawnedByNpcTypeID(MURKIN\_CAVE) | unique\_spawn #Caller\_Murkin · MURKIN\_TOWN, 0, 0, loc.x, loc.y, loc.z, loc.h |
| GovernorTimer · 106>127 | e.timer == "SpawnCallers" → not elist:IsMobSpawnedByNpcTypeID(TORGAL\_TOWN) and not elist:IsMobSpawnedByNpcTypeID(TORGAL\_GRID) and not elist:IsMobSpawnedByNpcTypeID(TORGAL\_CAVE) | unique\_spawn #Caller\_Torgal · TORGAL\_TOWN, 0, 0, loc.x, loc.y, loc.z, loc.h |
| TownCallerSayEvent · 138 | e.message:findi("hail") | [L139 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L139) Werk, beasties, blargrot, harder, people, cheap · request, hunt, question |
| TownCallerSayEvent · 140 | e.message:findi("blargrot") | [L141 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L141) Blargrot, Loves, beasties, belly, grins, hruge, outta · request |
| TownCallerTradeEvent · 172 | timer \> 0 | [L174 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L174) Aieee, Beastie, beasties, contrac, huntin', follow, minute · request, directions • QuestReward variable CALLER\_INFO\[myType\].contract · XP 1000 · coin 0c 0s 0g 0p |
| TownCallerTradeEvent · 172>177 | timer \> 0 → not depop | spawn2 gridType, grid, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| TownCallerTradeEvent · - | — | return\_items NPC, player, e.trade |
| TownCallerTradeEvent · 187 | depop | depop |
| WaypointEvent · 198 | endPoint and e.wp == endPoint and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(CALLER\_INFO\[myNpcType\].caveNpc) | spawn2 CALLER\_INFO\[myNpcType\].caveNpc, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| CaveCallerSpawnEvent · - | — | set\_timer "startwave", 60000 |
| SpawnWave · - | — | spawn2 mobType1, loc.grid, 0, loc.x, loc.y, loc.z, loc.h |
| SpawnWave · - | — | spawn2 mobType2, loc.grid, 0, loc.x, loc.y, loc.z, loc.h |
| SpawnWave · - | — | spawn2 mobType3, loc.grid, 0, loc.x, loc.y, loc.z, loc.h |
| CaveCallerTimer · 274>278 | e.timer == "startwave" → wave \< 5 | [L279 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L279) Graka, Mootogo, Naga, shouts, moans, waves, arms • DoAnim 42 • set\_timer "startwave", timers\[NPC.ID\] or BOTTLE\_TIMER • SpawnWave SpawnWave NPC.NPCTypeID |
| CaveCallerTimer · 274>283 | e.timer == "startwave" → wave == 5 | [L284 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L284) Graka, Mootogo, Naga, shouts, moans, waves, arms • DoAnim 42 • set\_timer "startwave", 47000 • SpawnWave SpawnWave NPC.NPCTypeID |
| CaveCallerTimer · 274>288 | e.timer == "startwave" → wave == 6 | [L289 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L289) Hard, aaaagh, sweat, tired, wipes, brow • set\_timer "startwave", 235000 |
| CaveCallerTimer · 274>291 | e.timer == "startwave" → wave == 7 | [L292 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L292) Calling, stretches, beasts, shakes, hunt · hunt • DoAnim 42 • set\_timer "startwave", 93000 |
| CaveCallerTrade · 305 | item1 contract | [L306 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/encounters/Callers.lua#L306) Oook, Tanks, vanishing, grunts, tunnel, later, says • QuestReward Crystallized Sulfur #16976 · XP 10000 · coin 0c 0s 0g 0p • stop\_timer "startwave" • depop |
| CaveCallerTrade · - | — | return\_items NPC, player, e.trade |
| BeastEventSpawn · - | — | set\_timer "depop", t |
| BeastEventTimer · 345 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.spawn CALLER\_GOVERNOR GovernorSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.timer CALLER\_GOVERNOR GovernorTimer |
| event\_encounter\_load · 353 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(CALLER\_GOVERNOR) | set\_timer "SpawnCallers", 60000, eq.get\_entity\_list():GetMobByNpcTypeID(CALLER\_GOVERNOR) |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.say GROO\_TOWN TownCallerSayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.trade GROO\_TOWN TownCallerTradeEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.waypoint\_arrive GROO\_GRID WaypointEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.spawn GROO\_CAVE CaveCallerSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.timer GROO\_CAVE CaveCallerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.trade GROO\_CAVE CaveCallerTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.death GROO\_CAVE CaveCallerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.say MURKIN\_TOWN TownCallerSayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.trade MURKIN\_TOWN TownCallerTradeEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.waypoint\_arrive MURKIN\_GRID WaypointEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.spawn MURKIN\_CAVE CaveCallerSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.timer MURKIN\_CAVE CaveCallerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.trade MURKIN\_CAVE CaveCallerTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.death MURKIN\_CAVE CaveCallerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.say TORGAL\_TOWN TownCallerSayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.trade TORGAL\_TOWN TownCallerTradeEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.waypoint\_arrive TORGAL\_GRID WaypointEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.spawn TORGAL\_CAVE CaveCallerSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.timer TORGAL\_CAVE CaveCallerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.trade TORGAL\_CAVE CaveCallerTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.death TORGAL\_CAVE CaveCallerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.spawn id BeastEventSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.timer id BeastEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.combat id BeastEventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.spawn id BeastEventSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.timer id BeastEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Callers" Event.combat id BeastEventCombat |

## T01352

**Draz Nurakk** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/%23Draz_Nurakk.lua)

NPC candidates 157009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | stop\_timer "depop" • depop 157069 • depop |
| event\_combat · 14 | e.joined | AddToHateList player, 1 |
| event\_death · - | — | signal #Draz\_Nurakks\_Warder · 157069, 1 |

## T01353

**Draz Nuraks Warder** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/%23Draz_Nuraks_Warder.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | set\_timer "depop", 120000 |
| event\_timer · 8 | e.timer == "depop" | depop |

## T01354

**Ebben Quickblade** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Ebben_Quickblade.lua)

NPC candidates 157068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Ebben_Quickblade.lua#L3) Talikars, Hahaha, wouldn't, daddys, lookin, robbed, grave · question |

## T01355

**Rebecca Cabbageleaf** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua)

NPC candidates 157046

**Inputs** · hail / scroll / ingredients / earring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua#L5) \[scroll / earring\] · New, Thicket, Inn, briefly, copying, earring, thought, welcome · greeting · variable |
| event\_say · 6 | e.message:findi("scroll") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua#L7) \[ingredients\] · Protection, Norrath, ingredients, completed, important, exciting, blessed · request |
| event\_say · 8 | e.message:findi("ingredients") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua#L9) Blessed, Dark, Root, Stormraven's, Someone's, certainly, parchment, yourself, several, better · request, directions |
| event\_say · 10 | e.message:findi("earring") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua#L11) That's, Sadly, Earrings, Nature, Earring, Solstice, participate, collecting, delightful, completed, wonderful · request, question |
| event\_trade · 18 | Blessed Parchment #5761 + Dark Root Ink #5762 + Stormraven's Quill #5766 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua#L19) Brilliant, supplies, brought, planned, myself, smiles · request • QuestReward Spell: Protection of the Cabbage #9722 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Xanthe\`s Earring of Nature #9721 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua#L22) Solstice, Safe, earring, travels, better, friend, druid • QuestReward Earring of the Solstice #28771 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Earring of the Solstice #28771 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Rebecca_Cabbageleaf.lua#L25) Xanthe's, Earring, Nature, Safe, someone, travels, better, friend, goes • QuestReward Xanthe\`s Earring of Nature #9721 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01356

**Scout Halmia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Scout_Halmia.lua)

NPC candidates 157008

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Scout_Halmia.lua#L3) Khati, Sha, Seal, War, identification, speaking, ordered, refrain, anyone |
| event\_trade · 10 | Khati Sha Seal of War #9057 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Scout_Halmia.lua#L11) location, animist, arrived, attempt, spirits · gratitude, standing • QuestReward Khati Sha Seal of War #9062 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn #Draz\_Nurakk · 157009, 0, 0, -13, 638, -259, 128 • unique\_spawn #Draz\_Nurakks\_Warder · 157069, 0, 0, -86, 585, -259, 90 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01359

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Callers" |

## T01357

**Thar Anton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Thar_Anton.lua)

NPC candidates 157051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Thar_Anton.lua#L3) understand, traveler, someone, though, goods · greeting, trade |
| event\_trade · 10 | Book of Sales Secrets #26057 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fungusgrove/Thar_Anton.lua#L11) Commissioner, Anyways, interested, anything, increase, brought, reading • Faction Traders of the Haven #1508 5 • Faction House of Fordel #1510 1 • Faction House of Midst #1511 1 • Faction House of Stout #1512 1 • QuestReward Thars Sales Report #26058 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


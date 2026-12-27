# Eastern Wastes · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[116006](#i01366) · [116012](#i01367) · [116548](#i01368) · [116556](#i01369) · [116577](#i01370) · [a coldain lookout](#i01410) · [a Ry-Gorr invader](#i01407) · [a Ry-Gorr messenger](#i01408) · [a Ry-Gorr prison guard](#i01409) · [a Ry\`Gorr Oracle](#i01406) · [an oracle of Ry-Gorr](#i01411) · [Boridain Glacierbane](#i01371) · [Captain Berradin](#i01352) · [Captain Berradin](#i01372) · [Chief Ry\`Gorr](#i01353) · [Coldain Icechipper](#i01373) · [Commander Bahreck](#i01374) · [Corbin Blackwell](#i01354) · [Corbin Blackwell](#i01375) · [Dobbin Crossaxe](#i01355) · [Dobbin Crossaxe](#i01376) · [Firbrand the Black](#i01356) · [Fjloaren Icebane](#i01377) · [Garadain Glacierbane](#i01357) · [Garadain Glacierbane](#i01378) · [Garath the Trader](#i01379) · [Gloradin Coldheart](#i01358) · [Gloradin Coldheart](#i01380) · [Icefang](#i01381) · [Korrigain](#i01382) · [Kromrif Commander](#i01383) · [Kromrif Elite](#i01359) · [Kromrif Elite](#i01384) · [Kromrif Guard](#i01385) · [Kromrif Soldier](#i01360) · [Kromrif Soldier](#i01386) · [Larnik the Recluse](#i01387) · [Nelef the Trader](#i01388) · [Oracle of Ry\`Gorr](#i01361) · [Paladin of Brell](#i01389) · [Peffin Ambersnow](#i01362) · [Peffin Ambersnow](#i01390) · [player](#i01412) · [Poxbreath Yellowfang](#i01391) · [Priest of Brell](#i01392) · [Rabid Tundra Kodiak](#i01393) · [ringfivecoord](#i01413) · [ringsixcoord](#i01414) · [Rodrick Tardok](#i01394) · [Royal Archer](#i01395) · [Royal Guard of the Dain](#i01396) · [Royal Wolven Guard](#i01397) · [Ry\`Gorr Basher](#i01398) · [Ry\`Gorr Elite](#i01399) · [Ry\`Gorr Emissary](#i01400) · [Scarbrow Ga-Hruk](#i01401) · [Tain Hammerfrost](#i01402) · [Tanik Greskil](#i01403) · [Translocator Kurione](#i01363) · [Warden Bruke](#i01404) · [warr trap](#i01365) · [You have](#i01405) · [You stumble](#i01364)

## I01366

**116006** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/116006.lua)

Empty file. No dialogue inferred.

## I01367

**116012** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/116012.lua)

Empty file. No dialogue inferred.

## I01368

**116548** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/116548.lua)

Empty file. No dialogue inferred.

## I01369

**116556** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/116556.lua)

Empty file. No dialogue inferred.

## I01370

**116577** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/116577.lua)

Empty file. No dialogue inferred.

## I01410

**a coldain lookout** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/a_coldain_lookout.lua)

NPC candidates 116177, 116130, 116088, 116205, 116163, 116207, 116531, 116530

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Ry'Gorr Invasion Plans #30136 | [L7 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/a_coldain_lookout.lua#L7) Aahhh, You're, They're, Death, Scarbrow, arms, late · conflict • spawn2 ringfivecoord · 116570, 0, 0, -642, -2591, 190, 0 • Signal 1 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01407

**a Ry-Gorr invader** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/a_Ry-Gorr_invader.lua)

NPC candidates 116546

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer "move", 10000 |
| event\_signal · - | — | set\_timer "depop", 600000 |
| event\_timer · 18 | e.timer == "move" and destination | stop\_timer "move" • MoveTo destination\[1\], destination\[2\], destination\[3\], 90, true |
| event\_timer · 21 | e.timer == "depop" | stop\_timer "move" • stop\_timer "depop" • depop |
| event\_death\_complete · - | — | stop\_timer "move" • stop\_timer "depop" |

## I01408

**a Ry-Gorr messenger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/a_Ry-Gorr_messenger.lua)

NPC candidates 116210, 116211, 116142

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 233 |
| event\_waypoint\_depart · 14 | e.wp == 19 | set\_timer "leave", 60000 |
| event\_timer · - | — | stop\_timer "leave" |
| event\_timer · - | — | depop\_with\_timer |

## I01409

**a Ry-Gorr prison guard** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/a_Ry-Gorr_prison_guard.lua)

Empty file. No dialogue inferred.

## I01406

**a Ry\`Gorr Oracle** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/a_Ry%2560Gorr_Oracle.lua)

NPC candidates 116538

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 22 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 28 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 32 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01411

**an oracle of Ry-Gorr** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/an_oracle_of_Ry-Gorr.lua)

NPC candidates 116544

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 14 | e.signal == 6 | set\_timer "depop", 600000 |
| event\_signal · - | — | set\_timer "move", 10000 |
| event\_signal · - | — | set\_timer "depop", 600000 |
| event\_timer · 22 | e.timer == "move" and destination | stop\_timer "move" • MoveTo destination\[1\], destination\[2\], destination\[3\], 90, true |
| event\_timer · 25 | e.timer == "depop" | stop\_timer "move" • stop\_timer "depop" • depop |
| event\_death\_complete · - | — | stop\_timer "move" • stop\_timer "depop" |

## I01371

**Boridain Glacierbane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua)

NPC candidates 116149

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 8 | NPC.NPCTypeID == 116191 | start 230 |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L17) Boridain, Coldain, Glad, stranger, hunter, master, meet · greeting |
| event\_trade · 22 | NPC.NPCTypeID == 116149 and Dull Bladed Axe #30265 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L23) Say, Thurgadin, kodiak, return, tundra, beast, looks · request, hunt • spawn2 Boridain\_Glacierbane · 116191, 0, 0, 1547, -2459, 306.5, 0 • depop\_with\_timer |
| event\_trade · 26 | NPC.NPCTypeID == 116191 and Rabid Kodiak Skin #30266 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L29) Coldain, greatest, finally, history, killing, revered • SummonItem Broken Axe #30267 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 38 | e.wp == 3 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L39) Boy, Time, hunting, hungry, snack |
| event\_waypoint\_arrive · 40 | e.wp == 5 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L41) yawns • [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L42) Time, tracking, lookout, little, mighty, sleepy |
| event\_waypoint\_arrive · 45 | e.wp == 7 and not hunt\_finished | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L50) kidding, become, hunter, miner, i'll · request • spawn2 Rabid\_Tundra\_Kodiak · 116545, 0, 0, 1559, -2304, 313, 251 • set\_timer "finish", 60000 |
| event\_waypoint\_depart · 60 | e.wp == 1 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L61) Hmmm, They're, hunting, thought, easier, prints, fresh |
| event\_waypoint\_depart · 62 | e.wp == 2 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L63) Hmm, Let's, tundra, wasn't, beast, rabid · question |
| event\_waypoint\_depart · 64 | e.wp == 3 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L65) Back, Stay, better, yonder, hear, hunt · hunt |
| event\_waypoint\_depart · 66 | e.wp == 4 | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L67) beast, vile, wait · directions, question |
| event\_waypoint\_depart · 68 | e.wp == 5 | [L69 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L69) stretches • [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L70) Back, refreshing, beast, smell, work |
| event\_waypoint\_depart · 71 | e.wp == 6 | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Boridain_Glacierbane.lua#L72) thought, sign |
| event\_timer · 77 | e.timer == "finish" | stop\_timer "finish" • depop |
| event\_death\_complete · - | — | stop\_timer "finish" |

## I01352

**Captain Berradin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Captain_Berradin.lua)

NPC candidates 116098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| stop\_timers · - | — | stop\_timer "settle" • stop\_timer "expire" |
| event\_spawn · - | — | set\_timer "settle", 1000 |
| event\_combat · - | — | stop\_timers stop\_timers |
| event\_combat · 14 | otherwise | set\_timer "expire", 50000 |
| event\_timer · 19 | NPC:IsEngaged() | stop\_timers stop\_timers |
| event\_timer · 20 | e.timer == "settle" and phase == "settling" | stop\_timer "settle" • set\_timer "expire", 50000 |
| event\_timer · 24 | e.timer == "expire" and phase == "waiting" | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Captain_Berradin.lua#L26) Uhhhh, Carry, Don't, poisoned, i've, vain, work · conflict • stop\_timers stop\_timers • depop |
| event\_timer · 24>28 | e.timer == "expire" and phase == "waiting" → witness.valid | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Captain_Berradin.lua#L28) Heh, anyway, liked |
| event\_death\_complete · - | — | stop\_timers stop\_timers |

## I01372

**Captain Berradin** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Captain_Berradin.lua)

NPC candidates 116098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | phase == "ready" and not replacement.valid and Tainted Avalanche Ale #1459 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Captain_Berradin.lua#L11) Avalanche, Ale, Haven't, Brell, Glug, bottle, kiddin, bless, gotta, stuff · question · variable • set\_timer "drink", 53000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 18 | e.timer == "drink" and phase == "pending" | stop\_timer "drink" • set\_timer "transform", 5000 |
| event\_timer · 23 | e.timer == "transform" and phase == "poisoned" | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Captain_Berradin.lua#L25) Uhhh, Someone, feeling, cleric, call • stop\_timer "transform" • unique\_spawn #Captain\_Berradin · 116573, 0, 0, 2365, -61, 150, 119 • depop\_with\_timer |
| event\_death\_complete · - | — | stop\_timer "drink" • stop\_timer "transform" |

## I01353

**Chief Ry\`Gorr** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Chief_Ry%2560Gorr.lua)

NPC candidates 116165

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 15 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 21 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 25 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01373

**Coldain Icechipper** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Coldain_Icechipper.lua)

NPC candidates 116564

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 17 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 23 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 27 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01374

**Commander Bahreck** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Commander_Bahreck.lua)

NPC candidates 116569

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L11 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Commander_Bahreck.lua#L11) Rallos, Zek, Attack, honor · conflict |
| event\_signal · - | — | set\_timer "leave", 1200000 |
| event\_timer · 16 | e.timer == "leave" and rescue | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |
| event\_death\_complete · 20 | rescue | signal #Corbin\_Blackwell · 2000944, 7 |

## I01354

**Corbin Blackwell** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Corbin_Blackwell.lua)

NPC candidates 116119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\], 0, true |
| stop\_timers · - | — | stop\_timer "pause" • stop\_timer "resume" • stop\_timer "failure" • stop\_timer "leave" |
| resume · - | — | stop\_timer "resume" • stop\_timer "failure" |
| resume · - | — | walk walk e, 5 |
| event\_spawn · 36 | phase == "new" | walk walk e, 1 |
| event\_waypoint\_depart · 41 | leg == 3 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Corbin_Blackwell.lua#L41) Almost, further |
| event\_waypoint\_depart · 42 | leg == 4 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Corbin_Blackwell.lua#L44) somehow, handle, tipped, looks, hope • spawn2 Commander\_Bahreck · 116569, 0, 0, -2366, -428, 205, 0 • Signal 7 • spawn2 Ry\`Gorr\_Basher · 116553, 0, 0, -2364, -448, 205, 0 • Signal 7 • spawn2 Ry\`Gorr\_Basher · 116553, 0, 0, -2392, -436, 205, 0 • Signal 7 • spawn2 Kromrif\_Soldier · 116548, 0, 0, -1756, -951, 220, 0 • Signal 7 • spawn2 Kromrif\_Soldier · 116548, 0, 0, -1780, -935, 220, 0 • Signal 7 • spawn2 Ry\`Gorr\_Basher · 116553, 0, 0, -1808, -952, 215, 0 • Signal 7 • spawn2 Ry\`Gorr\_Basher · 116553, 0, 0, -1512, -244, 186, 0 • Signal 7 • spawn2 Kromrif\_Soldier · 116548, 0, 0, -1487, -262, 188, 0 • Signal 7 • set\_timer "failure", 1200000 |
| event\_waypoint\_depart · 64 | leg == 6 | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Corbin_Blackwell.lua#L64) tougher, credit, friend, given, camp |
| event\_waypoint\_depart · 65 | leg == 7 | depop\_with\_timer 116118 • unique\_spawn #Dobbin\_Crossaxe · 2000945, 0, 0, -3188, -574, 158, 62 |
| event\_waypoint\_depart · 69 | leg == 8 | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Corbin_Blackwell.lua#L70) certain, escaped, friends, death, saved · conflict • signal #Dobbin\_Crossaxe · 2000945, 1 |
| event\_waypoint\_depart · 73 | leg == 9 | signal #Dobbin\_Crossaxe · 2000945, 2 • set\_timer "leave", 30000 |
| event\_waypoint\_depart · 80 | pause \> 0 | set\_timer "pause", pause \* 1000 |
| event\_waypoint\_depart · 81 | otherwise | walk walk e, leg + 1 |
| event\_signal · 84 | e.signal == 7 and phase == "ambush" and not commander\_dead | set\_timer "resume", 1000 • resume resume e |
| event\_combat · 91 | not e.joined | resume resume e |
| event\_timer · 94 | e.timer == "resume" | resume resume e |
| event\_timer · 95 | e.timer == "pause" and phase == "paused" | stop\_timer "pause" |
| event\_timer · 95>97 | e.timer == "pause" and phase == "paused" → otherwise | set\_timer "pause", 1000 • walk walk e, leg + 1 |
| event\_timer · 98 | (e.timer == "failure" and phase == "ambush") or (e.timer == "leave" and phase == "finished") | stop\_timers stop\_timers • depop |
| event\_death\_complete · - | — | stop\_timers stop\_timers |

## I01375

**Corbin Blackwell** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Corbin_Blackwell.lua)

NPC candidates 116119

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Corbin_Blackwell.lua#L9) Hurry, There's, friend, rescue, proof, sent, show · request |
| event\_trade · 14 | not rescued and not escort.valid and Shackle key #1046 + Mithril Coldain Insignia Ring #30162 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Corbin_Blackwell.lua#L16) Brell, dwarfskin, stranger, weakened, thought, endure · gratitude • SummonItem Mithril Coldain Insignia Ring #30162 • depop 2000945 • unique\_spawn #Corbin\_Blackwell · 2000944, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01355

**Dobbin Crossaxe** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Dobbin_Crossaxe.lua)

NPC candidates 116118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 8 | e.signal == 1 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Dobbin_Crossaxe.lua#L8) Dain, pleased, thought, late |
| event\_signal · 9 | e.signal == 2 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Dobbin_Crossaxe.lua#L9) Mithril, gratitude, friend, ring, show |
| event\_trade · 12 | not rewarded and Mithril Coldain Insignia Ring #30162 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Dobbin_Crossaxe.lua#L14) Dain, Corbin, Garadain, mentioned, achieve, victory, deeds, enemy · request, gratitude · variable • Faction Coldain #406 15 • Faction Dain Frostreaver IV #405 3 • Faction Kromzek #448 -1 • Faction Kromrif #419 -7 • SummonItem Note from Corbin #1047 • AddEXP 5000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01376

**Dobbin Crossaxe** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Dobbin_Crossaxe.lua)

NPC candidates 116118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01356

**Firbrand the Black** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Firbrand_the_Black.lua)

NPC candidates 116012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 14 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 20 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 24 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01377

**Fjloaren Icebane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Fjloaren_Icebane.lua)

NPC candidates 116069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Fjloaren_Icebane.lua#L10) speak, kind · question · variable |
| event\_trade · 15 | Giant Sack of Supplies #25266 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Fjloaren_Icebane.lua#L16) Coldain, Svekk, bringing, supplies, animals, treated, brazen · request, hunt, gratitude · variable • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction Coldain #406 -30 • Faction Claws of Veeshan #430 -30 • AddEXP 250 • SummonItem Velium Torque #25278 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01357

**Garadain Glacierbane** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua)

NPC candidates 116084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| signal\_army · 47 | army\_ids\[tostring(npc.NPCTypeID)\] | Signal signal |
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\], route\_heading(NPC,p), true • route\_heading route\_heading NPC, p |
| event\_spawn · 57 | state == "new" | walk walk e |
| event\_waypoint\_depart · 62>63 | route == "march" → leg == 1 | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L64) Follow, situation, describe, closely, essence, friend • spawn2 Royal\_Archer · 2000946, 0, 0, 776, -2953, 188, 0 • Signal a\_bat · 10001 • spawn2 Royal\_Archer · 2000946, 0, 0, 876, -2711, 191, 0 • Signal a\_deathfist\_pawn · 10002 • spawn2 Royal\_Archer · 2000946, 0, 0, 497, -2905, 163, 0 • Signal a\_decaying\_skeleton · 10003 • spawn2 Royal\_Archer · 2000946, 0, 0, 1305, -2775, 172, 0 • Signal a\_decaying\_skeleton · 10004 • spawn2 Royal\_Archer · 2000946, 0, 0, 1180, -3069, 226, 0 • Signal a\_large\_rat · 10005 • spawn2 Royal\_Archer · 2000946, 0, 0, 875, -2687, 187, 0 • Signal a\_fire\_beetle · 10006 • spawn2 Royal\_Archer · 2000946, 0, 0, 539, -2861, 157, 0 • Signal Swiftfingers · 10007 • spawn2 Royal\_Archer · 2000946, 0, 0, 1287, -2753, 170, 0 • Signal Jyle\_Windshot · 10008 • spawn2 Royal\_Wolven\_Guard · 116563, 0, 0, 1157, -3009, 222, 0 • Signal Scar · 10009 • spawn2 Royal\_Wolven\_Guard · 116563, 0, 0, 793, -2947, 188, 0 • Signal Giz\_Dinree · 10010 • spawn2 Royal\_Wolven\_Guard · 116563, 0, 0, 887, -2730, 195, 0 • Signal Lunce\_Nasin · 10011 • spawn2 Royal\_Wolven\_Guard · 116563, 0, 0, 887, -2730, 195, 0 • Signal Imxil\_Tbrow · 10012 |
| event\_waypoint\_depart · 62>89 | route == "march" → leg == 3 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L92) Dain's, experienced, unfortunate, disposal, hardened, indicate · conflict • depop\_with\_timer 116165 • depop\_with\_timer 116006 • spawn2 Royal\_Guard\_of\_the\_Dain · 116562, 0, 0, 844, -2727, 190, 0 • Signal a\_rodent · 10013 • spawn2 Royal\_Guard\_of\_the\_Dain · 116562, 0, 0, 762, -2915, 182, 0 • Signal Jasmine\_Yiur · 10014 • spawn2 Royal\_Guard\_of\_the\_Dain · 116562, 0, 0, 524, -2895, 161, 0 • Signal Guard\_Hirazen · 10015 • spawn2 Royal\_Guard\_of\_the\_Dain · 116562, 0, 0, 1287, -2795, 177, 0 • Signal Olunea\_Miltin · 10016 • spawn2 Coldain\_Icechipper · 116564, 0, 0, 848, -2699, 187, 0 • Signal Rin\_Distlemor · 10017 • spawn2 Coldain\_Icechipper · 116564, 0, 0, 1199, -3089, 227, 0 • Signal Guard\_Zeph · 10018 • spawn2 Coldain\_Icechipper · 116564, 0, 0, 1197, -2974, 223, 0 • Signal Guard\_Popal · 10019 • spawn2 Coldain\_Icechipper · 116564, 0, 0, 758, -2940, 183, 0 • Signal Guard\_Xyxax · 10020 • spawn2 Priest\_of\_Brell · 116541, 0, 0, 520, -2870, 158, 0 • Signal Guard\_Orpheen · 10021 • spawn2 Priest\_of\_Brell · 116541, 0, 0, 780, -2927, 186, 0 • Signal Guard\_Yandellen · 10022 • spawn2 Priest\_of\_Brell · 116541, 0, 0, 1173, -2986, 222, 0 • Signal Guard\_Quallith · 10023 • spawn2 Priest\_of\_Brell · 116541, 0, 0, 495, -2872, 158, 0 • Signal Guard\_Goemin · 10024 • spawn2 Paladin\_of\_Brell · 116549, 0, 0, 1333, -2783, 172, 0 • Signal Guard\_Dreikin · 10025 • spawn2 Paladin\_of\_Brell · 116549, 0, 0, 1330, -2755, 167, 0 • Signal Brunar\_Rankin · 10026 • spawn2 Paladin\_of\_Brell · 116549, 0, 0, 1214, -3074, 227, 0 • Signal Guard\_Zintrin · 10027 • spawn2 Paladin\_of\_Brell · 116549, 0, 0, 1178, -2965, 222, 0 • Signal a\_shark · 10028 • spawn2 #Firbrand\_the\_Black · 2000948, 0, 0, 440, -3630, 147, 0 • Signal a\_grubby\_rogue · 10029 • spawn2 #Oracle\_of\_Ry\`Gorr · 2000949, 0, 0, 420, -3630, 147, 0 • Signal Tagus\_Wunne · 10030 • spawn2 #Chief\_Ry\`Gorr · 116577, 0, 0, 430, -3640, 147, 0 • Signal Sermio\_Capret · 10031 • spawn2 Kromrif\_Commander · 116550, 0, 0, 450, -3640, 155, 0 • Signal Itzia\_Vunpe · 10032 • spawn2 Kromrif\_Commander · 116550, 0, 0, 410, -3640, 155, 0 • Signal Ainla\_Yurimar · 10033 • spawn2 #Kromrif\_Soldier · 2000947, 0, 0, 275, -3476, 155, 0 • Signal Hundle\_Quatvel · 10034 • spawn2 #Kromrif\_Soldier · 2000947, 0, 0, 255, -3476, 155, 0 • Signal Peku\_Croxe · 10035 • spawn2 #Kromrif\_Soldier · 2000947, 0, 0, 275, -3496, 155, 0 • Signal Mika\_Fugas · 10036 |
| event\_waypoint\_depart · 62>141 | route == "march" → leg == 5 | [L142 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L142) Chief, Rygorr, Dain's, definitely, distracted, importance, throughout, keeping • spawn2 #Kromrif\_Soldier · 2000947, 0, 0, 595, -3476, 155, 0 • Signal Xon\_Stonehands · 10037 • spawn2 #Kromrif\_Soldier · 2000947, 0, 0, 575, -3496, 155, 0 • Signal Ralfson\_Gerositan · 10038 • spawn2 #Kromrif\_Soldier · 2000947, 0, 0, 595, -3496, 155, 0 • Signal Guard\_Bribbely · 10039 • spawn2 #Kromrif\_Soldier · 2000947, 0, 0, 575, -3476, 155, 0 • Signal Saxarivza\_Zaxun · 10040 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 515, -3496, 147, 0 • Signal Gartrog\_Smitehammer · 10041 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 495, -3496, 147, 0 • Signal Innkeep\_Paggie · 10042 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 475, -3496, 147, 0 • Signal Innkeep\_Rastle · 10043 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 455, -3496, 147, 0 • Signal Tarn\_Bearcrusher · 10044 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 395, -3496, 147, 0 • Signal Jak\_Sindin · 10045 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 375, -3496, 147, 0 • Signal Jenna\_Smith · 10046 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 355, -3496, 147, 0 • Signal Klan\_Smith · 10047 • spawn2 a\_Ry\`Gorr\_Oracle · 116538, 0, 0, 315, -3496, 147, 0 • Signal Gord\_Smith · 10048 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 315, -3476, 147, 0 • Signal Lynda\_Tapper · 10049 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 355, -3476, 147, 0 • Signal Canlan\_Talespinner · 10050 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 375, -3476, 147, 0 • Signal Nesin\_Tapper · 10051 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 395, -3476, 147, 0 • Signal Harg\_Tonicka · 10052 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 455, -3476, 147, 0 • Signal Tohsan\_Hallard · 10053 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 475, -3476, 147, 0 • Signal Guard\_Wytiffin · 10054 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 495, -3476, 147, 0 • Signal Guard\_Ullindin · 10055 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 515, -3476, 147, 0 • Signal Guard\_Topplo · 10056 • spawn2 Ry\`Gorr\_Elite · 116556, 0, 0, 535, -3476, 147, 0 • Signal Guard\_Sheg · 10057 |
| event\_waypoint\_depart · 62>185 | route == "march" → leg == 7 | [L186 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L186) Kromrif, prepared, thought, attack, tested, troops · conflict |
| event\_waypoint\_depart · 62>187 | route == "march" → leg == 9 | [L188 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L188) troops, fall • signal\_army signal\_army 1 |
| event\_waypoint\_depart · 191>192 | otherwise → leg == 1 | [L193 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L193) listen • signal\_army signal\_army 2 |
| event\_waypoint\_depart · 191>195 | otherwise → leg == 2 | [L196 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L196) Recent, Dain, annihilation, declared, decades, menaced, nothing |
| event\_waypoint\_depart · 191>197 | otherwise → leg == 3 | [L198 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L198) Coldain, Kromrif, presence, tolerate, heathen, longer, deeds |
| event\_waypoint\_depart · 191>199 | otherwise → leg == 4 | [L200 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L200) Today, Tomorrow, Kromrif, fall, gorr |
| event\_waypoint\_depart · 191>201 | otherwise → leg == 5 | [L202 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L202) Fall • signal\_army signal\_army 3 |
| event\_waypoint\_depart · 191>204 | otherwise → leg == 6 | [L205 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L205) Stay, Follow, directly, closely, engaged, initial, charge |
| event\_waypoint\_depart · 191>206 | otherwise → leg == 8 | [L208 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L208) Glory, Thurgadin, charge • signal\_army signal\_army 4 |
| event\_waypoint\_depart · 191>210 | otherwise → leg == 9 | depop\_all 2000946 • spawn2 Royal\_Archer · 116555, 0, 0, 315, -3400, 145, 128 • Signal Innkeep\_Nasumi · 10058 • spawn2 Royal\_Archer · 116555, 0, 0, 335, -3400, 145, 128 • Signal Innkeep\_Hunter · 10059 • spawn2 Royal\_Archer · 116555, 0, 0, 355, -3400, 145, 128 • Signal Runthar · 10060 • spawn2 Royal\_Archer · 116555, 0, 0, 375, -3400, 145, 128 • Signal Jaleel\_Hoglomp · 10061 • spawn2 Royal\_Archer · 116555, 0, 0, 495, -3400, 146, 128 • Signal Winda\_Lylil · 10062 • spawn2 Royal\_Archer · 116555, 0, 0, 515, -3400, 146, 128 • Signal Henna\_Treghost · 10063 • spawn2 Royal\_Archer · 116555, 0, 0, 535, -3400, 146, 128 • Signal Gregor\_Nasin · 10064 |
| event\_waypoint\_depart · - | — | set\_timer "advance", math.max(1, p\[5\] \* 1000) |
| event\_timer · - | — | stop\_timer "advance" |
| event\_timer · 236 | NPC:IsEngaged() | set\_timer "advance", 1000 |
| event\_timer · 239 | route == "charge" and leg \> #charge | depop |
| event\_timer · - | — | walk walk e |
| event\_trade · 243 | charged and not rewarded and state ~= "ended" and Chief Ry\`Gorr's Head #1092 | [L245 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Garadain_Glacierbane.lua#L245) Dain, Coldain, Seneschal, Farewell, couldn't, defeated, pleasure, knowing, ry'gorr · request, standing · variable • stop\_timer "advance" • SummonItem Velium Coldain Insignia Ring #30164 • AddEXP 8000 • Faction Coldain #406 35 • Faction Dain Frostreaver IV #405 8 • Faction Kromzek #448 -3 • Faction Kromrif #419 -17 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | stop\_timer "advance" |
| event\_death\_complete · - | — | signal\_army signal\_army 99 |

## I01378

**Garadain Glacierbane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua)

NPC candidates 116084

**Inputs** · hail / friend / tired / blanket / nephew / beast / assistance / hunting / slow / knife / smithing hammer / tain / plans / orders / favor / mission / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L10) \[friend\] · Hrmff, Either, Coldain, selfrighteous, heathens, friend, giant, wurms · question |
| event\_say · 11 | e.message:findi("friend") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L12) \[tired\] · Coldain, Anyway, haven't, remains, friend, sayin', argue · question |
| event\_say · 13 | e.message:findi("tired") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L14) \[blanket\] · Exhausted, Ever, blizzard, blanket, haven't, huntin', rustle · directions, standing, question |
| event\_say · 15 | e.message:findi("blanket") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L16) Say, Sew, couldn't, blanket, blended, panther, wrapped |
| event\_say · 17 | e.message:findi("nephew") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L18) \[beast\] · Boridain, Thurgadin, Every, bothersome, hysterical, thinking, running, hunter · hunt, directions, standing |
| event\_say · 19 | e.message:findi("beast") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L20) \[assistance\] · Boridain, assistance, outsider, solution, stumbled, critter |
| event\_say · 21 | e.message:findi("assistance") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L22) eagerness, unnoticed, stranger, hurting, liking · request, directions |
| event\_say · 21>23 | e.message:findi("assistance") → not player:HasItem(30265) | SummonItem Dull Bladed Axe #30265 |
| event\_say · 24 | e.message:findi("hunting") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L25) \[slow\] · Coldain, Things, frustratingly, proficient, recorded, history, hunters |
| event\_say · 26 | e.message:findi("slow") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L27) \[knife\] · considerably, proficient, giantmen, skinning, hunting |
| event\_say · 28 | e.message:findi("knife") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L29) Hunt, Combine, flawless, insignia, skinning, silver, walrus · request, hunt, trade |
| event\_say · 30 | e.message:findi("smithing hammer") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L31) \[Tain\] · Tain, Hammerfrost · request, directions |
| event\_say · 30>32 | e.message:findi("smithing hammer") → not player:HasItem(30139) | SummonItem Note to Tain #30139 |
| event\_say · 33 | e.message:findi("tain") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L34) Tain, Kromriff, particular, settle, score, short, left |
| event\_say · 35 | e.message:findi("plans") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L36) \[orders\] · Gorr, Scarbrow, Without, encampment, intercept, captain, friends, ga'hruk · conflict |
| event\_say · 37 | e.message:findi("orders") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L38) Gorr, Scarbrow, messenger, insignia, platinum, thwarted, carries · request, directions, trade, conflict |
| event\_say · 39 | e.message:findi("favor") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L40) Coldain, Kromrif, responsible, gathered, unsolved, mystery, seasons · request |
| event\_say · 41 | e.message:findi("mission") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L42) Coldain, Corbin, Blackwell, information, imperative, brainless, gathering, important · request, directions |
| event\_say · 43 | e.message:findi("ready") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L44) Adamantite, Gloradin, Chief, Gorr, battleground, marching, underway, ry'gorr, follow · request · variable |
| event\_trade · 49 | Coldain Hunting Blanket #30135 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L50) \[nephew\] · Coldain, disappeared, continue, tomorrow, trinket, nephew · request • SummonItem Copper Coldain Insignia Ring #30131 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 30 • Faction Kromzek #448 -30 • AddEXP 50000 |
| event\_trade · 57 | Broken Axe #30267 + Copper Coldain Insignia Ring #30131 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L58) \[hunting\] · adventure, business, couldn't, quenched, handled · gratitude • SummonItem Silver Coldain Insignia Ring #30133 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 30 • Faction Kromzek #448 -30 • AddEXP 60000 |
| event\_trade · 65 | Silver Coldain Insignia Ring #30133 + Coldain Hunting Knife #30137 | [L66 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L66) \[smithing hammer\] · Hrmm, Coldain, Barely, Fetch, Thurgadin, associates, functional, smithing, needing, hammer · request • SummonItem Gold Coldain Insignia Ring #30132 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 30 • Faction Kromzek #448 -30 • AddEXP 70000 |
| event\_trade · 73 | Coldain Smithing Hammer #30140 + Gold Coldain Insignia Ring #30132 | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L74) \[plans\] · discovered, return, plans, spies, hunt · request, hunt • SummonItem Platinum Coldain Insignia Ring #30134 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 • AddEXP 80000 |
| event\_trade · 81 | Head of Scarbrow #30141 + Platinum Coldain Insignia Ring #30134 | [L82 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L82) \[favor\] · Without, assistance, loyalty, special, proven, throne · gratitude • SummonItem Obsidian Coldain Insignia Ring #30268 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 • AddEXP 90000 |
| event\_trade · 89 | Rodrick's Head #1045 + Note from Kromrif #18084 + Obsidian Coldain Insignia Ring #30268 | [L90 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L90) \[mission\] · delicate, families, invasion, closure, mission · gratitude, trade • SummonItem Mithril Coldain Insignia Ring #30162 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 • AddEXP 100000 |
| event\_trade · 97 | Note from Corbin #1047 | [L98 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L98) \[ready\] · Prepare, transgressions, glorious, yourself, against, helpful · gratitude, trade · variable • SummonItem Adamantium Coldain Insignia Ring #30163 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 • AddEXP 110000 |
| event\_trade · 105 | Adamantium Coldain Insignia Ring #30163 | [L106 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garadain_Glacierbane.lua#L106) Gloradin, Brell, immediately, return · request • SummonItem Marching Orders #1093 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 • AddEXP 120000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01379

**Garath the Trader** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garath_the_Trader.lua)

NPC candidates 116136

**Inputs** · hail / weapons / monk / knight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garath_the_Trader.lua#L9) \[weapons to trade\] · Traveller, Name's, Garath, encountered, merchanting, exploring, wonderous, ventured · greeting |
| event\_say · 11 | e.message:findi("weapons") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garath_the_Trader.lua#L12) \[Monk / Knight\] · Interested, Humm, Anyhow, Sadly, Monk, Knight, warhammer, finding, getting, unlucky, warrior · question |
| event\_say · 14 | e.message:findi("monk") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garath_the_Trader.lua#L15) Maybe, Tomb, Heck, priceless, warhammer, straight, getting, weather · request, question |
| event\_say · 17 | e.message:findi("knight") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garath_the_Trader.lua#L18) Knight, Yeah, Clearly, That's, distinction, priceless, knight's, knightly, warsword · directions, question |
| event\_trade · - | — | SummonItem variable trade\[2\] |
| event\_trade · - | — | AddEXP 1000 |
| event\_trade · 41 | accepted | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Garath_the_Trader.lua#L42) Guess, Safe, worthwhile, excellent, getting, standin, friend · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01358

**Gloradin Coldheart** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Gloradin_Coldheart.lua)

NPC candidates 116169, 116055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\], route\_heading(NPC,p), true • route\_heading route\_heading NPC, p |
| event\_spawn · 23 | not finished and leg == 0 | walk walk e |
| event\_waypoint\_depart · 26 | leg == #route | depop |
| event\_waypoint\_depart · - | — | walk walk e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01380

**Gloradin Coldheart** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Gloradin_Coldheart.lua)

NPC candidates 116169, 116055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | not started and not leader.valid and ordinary.valid and Marching Orders #1093 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Gloradin_Coldheart.lua#L11) Dain, Garadain, Brell, battlefield, underway, returns, victory, battle · request, gratitude • depop\_with\_timer 116084 • depop\_with\_timer 116170 • depop\_with\_timer 116196 • depop\_with\_timer 116012 • depop\_all 116007 • depop\_all 116010 • depop\_all 116014 • depop\_all 116018 • depop\_all 116026 • depop\_all 116206 • depop\_all 116525 • depop\_all 116526 • depop\_all 116013 • depop\_all 116016 • depop\_all 116168 • depop\_all 116172 • depop\_all 116522 • depop\_all 116197 • depop\_all 116015 • depop\_all 116017 • depop\_all 116101 • depop\_all 116171 • unique\_spawn #Garadain\_Glacierbane · 116576, 0, 0, -390, -2713, 181.5, 19 • unique\_spawn #Gloradin\_Coldheart · 2000950, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01381

**Icefang** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Icefang.lua)

NPC candidates 116110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo point\[1\], point\[2\], point\[3\] |
| event\_signal · 39 | e.signal == 1161101 and not started | walk walk NPC, 10 |
| event\_signal · 42 | e.signal == 1161102 and started and state == 0 | walk walk NPC, 25 |
| event\_waypoint\_depart · 48 | state == 20 | signal Korrigain · 116567, 116567 |
| event\_waypoint\_depart · 52 | state == 170 | [L53 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Icefang.lua#L53) ground, growls, sniffs • spawn2 ringsixcoord · 116571, 0, 0, -4319, -3500, 150, 0 • set\_timer "icefang", 600000 |
| event\_waypoint\_depart · - | — | walk walk NPC, route\[state\]\[4\] |
| event\_timer · 62 | e.timer == "icefang" | stop\_timer "icefang" • depop\_with\_timer |
| event\_death\_complete · - | — | stop\_timer "icefang" |

## I01382

**Korrigain** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Korrigain.lua)

NPC candidates 116567

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Korrigain.lua#L5) Coldain, disturb, friend, mighty, plight, dares · question |
| event\_trade · 8>11 | Obsidian Coldain Insignia Ring #30268 → dog.valid | Signal 1161101 |
| event\_trade · 8>12 | Obsidian Coldain Insignia Ring #30268 → otherwise | spawn2 Icefang · 116110, 0, 0, 3244, -8102, 147, 0 • Signal 1161101 |
| event\_trade · 8 | Obsidian Coldain Insignia Ring #30268 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Korrigain.lua#L16) Thurgadin, Along, Kromrif, Somehow, Gorr, eliminate, comrades, faithful, presence, surprise · conflict • SummonItem Obsidian Coldain Insignia Ring #30268 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 21 | e.signal == 116567 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Korrigain.lua#L22) Icefang, Follow, Brell, attackers, farewell, overcome, avenged, remains • signal Icefang · 116110, 1161102, 100 |

## I01383

**Kromrif Commander** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Kromrif_Commander.lua)

NPC candidates 116550

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 15 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 21 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 25 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01359

**Kromrif Elite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Kromrif_Elite.lua)

NPC candidates 2000951

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 6 | e.signal == 9 and phase == "guarding" | set\_timer "leave", 630000 |
| event\_timer · 11 | e.timer == "leave" and phase == "leaving" | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01384

**Kromrif Elite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Kromrif_Elite.lua)

NPC candidates 116182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | AddToHateList player, 1 |
| event\_signal · 14 | e.signal == 9 and phase == "guarding" | set\_timer "leave", 630000 |
| event\_timer · 19 | e.timer == "leave" and phase == "leaving" | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01385

**Kromrif Guard** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Kromrif_Guard.lua)

NPC candidates 116552

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 7 | e.signal == 7 and not called | attack player.Name |

## I01360

**Kromrif Soldier** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Kromrif_Soldier.lua)

NPC candidates 2000947

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 20 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 26 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 30 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01386

**Kromrif Soldier** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Kromrif_Soldier.lua)

NPC candidates 116548

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer "leave", 1200000 |
| event\_timer · 15 | e.timer == "leave" and rescue | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01387

**Larnik the Recluse** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Larnik_the_Recluse.lua)

NPC candidates 116609

**Inputs** · hail \| warrior\_epic \| 18 / korbuk sent me \| warrior\_epic \| 18 / the great purification \| warrior\_epic \| 18

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") and qglobals\["warrior\_epic"\] == "18" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Larnik_the_Recluse.lua#L8) Fazzle, Leave, Away, bothersome, bothered, couldn't, trusted, wasn't · directions, standing, question |
| event\_say · 9 | e.message:findi("korbuk sent me") and qglobals\["warrior\_epic"\] == "18" | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Larnik_the_Recluse.lua#L10) Korbuk, That's, impossible, anyone, speak, fool, gone · conflict, question • set\_timer "depop", 60\*1000 |
| event\_say · 14 | e.message:findi("the great purification") and qglobals\["warrior\_epic"\] == "18" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Larnik_the_Recluse.lua#L15) Raaaa, business, another, anyone, purify, thing · standing • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Larnik_the_Recluse.lua#L16) Begone, hunted, i'll · standing • AddToHateList player |
| event\_waypoint\_arrive · 31 | e.wp == 5 | depop |
| event\_timer · - | — | depop |
| event\_combat · 41 | e.joined | stop\_timer "depop" |
| event\_combat · 43 | otherwise | set\_timer "depop", 60\*1000 |

## I01388

**Nelef the Trader** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Nelef_the_Trader.lua)

Empty file. No dialogue inferred.

## I01361

**Oracle of Ry\`Gorr** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Oracle_of_Ry%2560Gorr.lua)

NPC candidates 116006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 15 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 21 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 25 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01389

**Paladin of Brell** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Paladin_of_Brell.lua)

NPC candidates 116549

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 17 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 23 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 27 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01362

**Peffin Ambersnow** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Peffin_Ambersnow.lua)

NPC candidates 116107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 #Kromrif\_Elite · 2000951, 0, 0, 3406.9, -1722.2, 142.9, 383 |
| event\_spawn · - | — | spawn2 #Kromrif\_Elite · 2000951, 0, 0, 3408.7, -1693.2, 142.5, 383 |
| event\_spawn · - | — | spawn2 #Kromrif\_Elite · 2000951, 0, 0, 3390.1, -1744.3, 146.4, 383 |
| event\_spawn · - | — | spawn2 #Kromrif\_Elite · 2000951, 0, 0, 3393.8, -1777.2, 149, 383 |
| event\_spawn · - | — | spawn2 #Kromrif\_Elite · 2000951, 0, 0, 3395.6, -1794.3, 151.6, 383 |
| event\_spawn · - | — | set\_timer "expire", 265000 |
| event\_combat · 17 | e.joined | [L18 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Peffin_Ambersnow.lua#L18) Kromrif, outlander, enjoy, steel, taste, ends · hunt |
| event\_timer · - | — | stop\_timer "expire" |
| event\_timer · - | — | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Peffin_Ambersnow.lua#L26) protection, cowards, friends, fled, seem · gratitude |
| event\_timer · - | — | depop\_all 116182 • depop\_all 2000951 • depop |
| event\_death\_complete · - | — | stop\_timer "expire" |
| event\_death\_complete · - | — | signal Kromrif\_Elite · 116182, 9 • signal #Kromrif\_Elite · 2000951, 9 |

## I01390

**Peffin Ambersnow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Peffin_Ambersnow.lua)

NPC candidates 116107

**Inputs** · hail / murdrick / berradin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| transform · - | — | stop\_timer "escape" |
| transform · - | — | unique\_spawn #Peffin\_Ambersnow · 116574, 0, 0, 3419.4, -1739.7, 143.9, 383 |
| transform · - | — | depop\_with\_timer |
| event\_say · 15 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Peffin_Ambersnow.lua#L15) Umm, Brelll, Kromrif, torture, bloody, you've, repay, saved · gratitude, greeting, question |
| event\_say · 16 | e.message:findi("murdrick") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Peffin_Ambersnow.lua#L16) Ehh, Mur, stammers, looks · standing, question |
| event\_say · 17 | e.message:findi("berradin") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Peffin_Ambersnow.lua#L17) Hmm, Berradin, Sorry, heard, paler, usual, goes, i've · question |
| event\_trade · 23 | phase == "ready" and not camp.valid and not hut\_guard.valid and not camp\_guard.valid and Letter to Peffin #18171 | spawn2 Kromrif\_Elite · 116182, 0, 0, 3364, -1579, 163.8, 71.6 • spawn2 Kromrif\_Elite · 116182, 0, 0, 3314, -1557, 163.8, 84.8 • spawn2 Kromrif\_Elite · 116182, 0, 0, 3355, -1625, 163.8, 73.8 • MoveTo 3303, -1623, 163.3 • set\_timer "escape", 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_depart · 37 | phase == "escaping" | transform transform e |
| event\_timer · 40 | e.timer == "escape" and phase == "escaping" | stop\_timer "escape" • transform transform e |
| event\_death\_complete · - | — | stop\_timer "escape" |
| event\_death\_complete · - | — | depop\_all 116182 • depop\_all 2000951 |

## I01412

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 9 | qglobals\["druid\_epic"\] == "1" and qglobals\["druid\_epic\_ew"\] == nil and NPC:HasItem(62812) | spawn2 #Ulthork\_Raider · 116608, 0, 0, 4752, -9171, 259, 344 • spawn2 an\_ulthork\_man\_o\_war · 116066, 0, 0, 4750, -9150, 259, 344 • spawn2 an\_ulthork\_man\_o\_war · 116066, 0, 0, 4750, -9192, 259, 344 • set\_global "druid\_epic\_ew", "1", 3, "H2" |

## I01391

**Poxbreath Yellowfang** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Poxbreath_Yellowfang.lua)

NPC candidates 116566

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 6 and not started | set\_timer "depop", 600000 |
| event\_timer · 8 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | stop\_timer "depop" |

## I01392

**Priest of Brell** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Priest_of_Brell.lua)

NPC candidates 116541

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 17 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 23 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 27 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01393

**Rabid Tundra Kodiak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Rabid_Tundra_Kodiak.lua)

NPC candidates 116545

See the source for control flow or shared behavior.

## I01413

**ringfivecoord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/ringfivecoord.lua)

NPC candidates 116570

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 7 | e.signal == 1 and not started | spawn2 Scarbrow\_Ga\`Hruk · 116568, 0, 0, -650, -2744, 180, 90 • Signal 1 • spawn2 a\_Ry\`Gorr\_invader · 116546, 0, 0, -654, -2723, 180, 90 • Signal 2 • spawn2 a\_Ry\`Gorr\_invader · 116546, 0, 0, -643, -2768, 180, 90 • Signal 3 • spawn2 an\_oracle\_of\_Ry\`Gorr · 116544, 0, 0, -681, -2739, 180, 90 • Signal 4 • spawn2 an\_oracle\_of\_Ry\`Gorr · 116544, 0, 0, -673, -2766, 180, 90 • Signal 5 • set\_timer "depop", 600000 |
| event\_timer · 23 | e.timer == "depop" | stop\_timer "depop" • depop |

## I01414

**ringsixcoord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/ringsixcoord.lua)

NPC candidates 116571

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 Poxbreath\_Yellowfang · 116566, 0, 0, -4446, -3350, 150, 148 |
| event\_spawn · - | — | Signal 6 |
| event\_spawn · - | — | spawn2 an\_oracle\_of\_Ry\`Gorr · 116544, 0, 0, -4423, -3332, 150, 262 |
| event\_spawn · - | — | Signal 6 |
| event\_spawn · - | — | spawn2 an\_oracle\_of\_Ry\`Gorr · 116544, 0, 0, -4391, -3353, 150, 382 |
| event\_spawn · - | — | Signal 6 |
| event\_spawn · - | — | spawn2 an\_oracle\_of\_Ry\`Gorr · 116544, 0, 0, -4413, -3380, 150, 480 |
| event\_spawn · - | — | Signal 6 |
| event\_spawn · - | — | spawn2 an\_oracle\_of\_Ry\`Gorr · 116544, 0, 0, -4443, -3371, 150, 72 |
| event\_spawn · - | — | Signal 6 |
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 17 | e.timer == "depop" | stop\_timer "depop" • depop |

## I01394

**Rodrick Tardok** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Rodrick_Tardok.lua)

NPC candidates 116140

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 200000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | stop\_timer "depop" |

## I01395

**Royal Archer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Royal_Archer.lua)

NPC candidates 116555, 118141, 2000946

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 28 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 34 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 38 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01396

**Royal Guard of the Dain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Royal_Guard_of_the_Dain.lua)

NPC candidates 116562

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 17 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 23 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 27 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01397

**Royal Wolven Guard** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Royal_Wolven_Guard.lua)

NPC candidates 116563

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 17 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 23 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 27 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01398

**Ry\`Gorr Basher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Ry%2560Gorr_Basher.lua)

NPC candidates 116553

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer "leave", 1200000 |
| event\_timer · 16 | e.timer == "leave" and rescue | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01399

**Ry\`Gorr Elite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Ry%2560Gorr_Elite.lua)

NPC candidates 116556

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 23 | slot == 0 and slots\[initial\] and slots\[initial\].id == NPC.NPCTypeID | set\_timer "leave", slots\[slot\].life |
| event\_signal · 29 | e.signal == 99 | stop\_timer "leave" • depop |
| event\_signal · 33 | p | MoveTo p\[1\], p\[2\], p\[3\], p\[4\], true |
| event\_timer · - | — | stop\_timer "leave" • depop |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01400

**Ry\`Gorr Emissary** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Ry%2560Gorr_Emissary.lua)

NPC candidates 116138, 116004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "meeting", 180000 |
| event\_timer · - | — | stop\_timer "meeting" |
| event\_timer · - | — | unique\_spawn Rodrick\_Tardok · 116140, 0, 0, 1056, -3406, 149.130005, 390 |
| event\_timer · - | — | depop\_with\_timer |
| event\_death\_complete · - | — | stop\_timer "meeting" |

## I01401

**Scarbrow Ga-Hruk** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Scarbrow_Ga-Hruk.lua)

NPC candidates 116568

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer "move", 10000 |
| event\_signal · - | — | set\_timer "depop", 600000 |
| event\_timer · 17 | e.timer == "move" and destination | stop\_timer "move" • MoveTo destination\[1\], destination\[2\], destination\[3\], 90, true |
| event\_timer · 20 | e.timer == "depop" | stop\_timer "move" • stop\_timer "depop" • depop |
| event\_death\_complete · - | — | stop\_timer "move" • stop\_timer "depop" |
| event\_spawn · - | — | [L28 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Scarbrow_Ga-Hruk.lua#L28) Gorr, charge, glory |
| event\_combat · 30 | e.joined | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Scarbrow_Ga-Hruk.lua#L30) Crush, tonight, brains, dinner, defy, kill · hunt |

## I01402

**Tain Hammerfrost** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tain_Hammerfrost.lua)

NPC candidates 116005

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "moan", 60000 |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tain_Hammerfrost.lua#L19) \[help\] · Kromrif, They'll, Without, ambushed, tracking, escaped, bloody, finish · conflict |
| event\_say · 20 | e.message:findi("help") and not helping and not rewarded | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tain_Hammerfrost.lua#L23) Brell, Slay, Ghrek, approaching, elixir, leader, hear, hill · request, hunt, gratitude • set\_timer "help", 600000 • spawn2 entry\[1\], 0, 0, -2991, entry\[2\], 229, 130 • MoveTo entry\[3\], entry\[4\], 150, 130, true |
| event\_trade · 40 | not rewarded and helping and Frozen Elixir #30138 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tain_Hammerfrost.lua#L45) Thurgadin, Fare, selfless, troubles, actions, friend, report · request, directions • stop\_timer "moan" • stop\_timer "help" • SummonItem Coldain Smithing Hammer #30140 • Faction Coldain #406 30 • Faction Dain Frostreaver IV #405 30 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 • AddEXP 80000 • set\_timer "leave", 15000 |
| event\_trade · 53 | Note to Tain #30139 |  |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 60 | e.timer == "moan" | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tain_Hammerfrost.lua#L61) Ohhhh, someone |
| event\_timer · 62 | e.timer == "help" | stop\_timer "help" |
| event\_timer · 65 | e.timer == "leave" | stop\_timer "leave" • depop\_with\_timer |
| event\_death\_complete · - | — | stop\_timer "moan" |
| event\_death\_complete · - | — | stop\_timer "help" |
| event\_death\_complete · - | — | stop\_timer "leave" |

## I01403

**Tanik Greskil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tanik_Greskil.lua)

NPC candidates 116542

**Inputs** · hail / help / velium vapors

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "moveloc", 300000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tanik_Greskil.lua#L13) Outlander, Brell, Kromrif, compromised, surviving, wandered, imagine, mission · directions, gratitude |
| event\_say · 14 | e.message:findi("help") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tanik_Greskil.lua#L15) Quickly, Velium, Vapors, attention, desperate, clerics, return, home · request |
| event\_say · 16 | e.message:findi("velium vapors") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tanik_Greskil.lua#L17) Drat, Run, Thurgadin, Frundle, Hurry, discovered, outlander, telling, alive, speak · question |
| event\_trade · 22 | Vial of Velium Vapors #1553 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Tanik_Greskil.lua#L23) Borannin, Dain, Farewell, assistance, imperative, eternally, outlander, grateful · request, gratitude · variable • SummonItem Tanik's note #1560 • stop\_timer "moveloc" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 32 | e.timer == "moveloc" | stop\_timer "moveloc" • depop |
| event\_death\_complete · - | — | stop\_timer "moveloc" |

## I01363

**Translocator Kurione** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523Translocator_Kurione.lua)

Empty file. No dialogue inferred.

## I01404

**Warden Bruke** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/Warden_Bruke.lua)

NPC candidates 116198

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | spawn2 Kromrif\_Guard · 116552, 0, 0, NPC.X + 15, NPC.Y + 5, NPC.Z, NPC.Heading |
| event\_combat · - | — | Signal 7 |
| event\_combat · - | — | spawn2 Kromrif\_Guard · 116552, 0, 0, NPC.X + -15, NPC.Y + 5, NPC.Z, NPC.Heading |
| event\_combat · - | — | Signal 7 |
| event\_combat · - | — | spawn2 Kromrif\_Guard · 116552, 0, 0, NPC.X + 0, NPC.Y + -15, NPC.Z, NPC.Heading |
| event\_combat · - | — | Signal 7 |
| event\_combat · - | — | set\_timer "reset", 7200000 |
| event\_timer · 18 | e.timer == "reset" | stop\_timer "reset" |
| event\_death\_complete · - | — | stop\_timer "reset" |

## I01365

**warr trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523warr_trap.lua)

NPC candidates 116610

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 100, xloc + 100, yloc - 100, yloc + 100 |
| event\_enter · 13 | player:HasItem(60324) and zone\_time\["zone\_hour"\]\>=20 and zone\_time\["zone\_hour"\]\<= 23 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116609) | spawn2 Larnik\_the\_Recluse · 116609, 270, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I01405

**You have** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/You_have.lua)

NPC candidates 116565

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/You_have.lua#L10) ambushed |
| event\_enter · - | — | spawn2 Kromrif\_Death\_Squad · 116540, 0, 0, x + 5, y - 5, z, 0 |
| event\_enter · - | — | spawn2 Kromrif\_Death\_Squad · 116540, 0, 0, x - 5, y + 5, z, 0 |
| event\_enter · - | — | depop\_with\_timer |

## I01364

**You stumble** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523You_stumble.lua)

NPC candidates 116558

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 50, x + 50, y - 50, y + 50 |
| event\_enter · 9 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(116542) | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523You_stumble.lua#L10) snow |
| event\_enter · - | — | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastwastes/%2523You_stumble.lua#L13) coldain, injured, uncover, body |
| event\_enter · - | — | unique\_spawn Tanik\_Greskil · 116542, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_enter · - | — | depop\_with\_timer |


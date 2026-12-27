# The Great Divide · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Mystic Voice](#i02487) · [Bekerak Coldbones](#i02488) · [Bloodmaw](#i02489) · [bloody gnome captive](#i02498) · [Churn the Axeman](#i02476) · [Churn the Axeman](#i02481) · [Cleric of Zek](#i02467) · [Coldain mine guard](#i02458) · [Coldain War Controller](#i02490) · [Corbin Blackwell](#i02477) · [Corbin Blackwell](#i02482) · [Dobbin Crossaxe](#i02478) · [Dobbin Crossaxe](#i02483) · [Fergul Frostsky](#i02459) · [Garadain Glacierbane](#i02479) · [Garadain Glacierbane](#i02484) · [Gavon Morant](#i02491) · [gnomish captive](#i02499) · [gnomish deserter](#i02500) · [Gralk Dwarfkiller](#i02460) · [High Priest of Zek](#i02473) · [Kardakor](#i02492) · [Kargin the Archer](#i02480) · [Kargin the Archer](#i02485) · [Korf Brokenhammer](#i02461) · [Kromrif Captain](#i02465) · [Kromrif General](#i02468) · [Kromrif Recruit](#i02466) · [Kromrif Veteran](#i02472) · [Kromrif Warlord](#i02471) · [Kromrif Warrior](#i02469) · [Murdrick Tardok](#i02462) · [Narandi the Wretched](#i02474) · [player](#i02501) · [Priest of Zek](#i02470) · [Relik](#i02493) · [script init](#i02502) · [Seneschal Aldikar](#i02463) · [Seneschal Aldikar](#i02475) · [Seneschal Aldikar](#i02486) · [Sentry Badain](#i02494) · [Sentry Badain](#i02495) · [shardwurm broodmother](#i02503) · [Velious Spires](#i02496) · [Vores the Hunter](#i02497) · [Zrelik the Scout](#i02464)

## I02487

**A Mystic Voice** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/A_Mystic_Voice.lua)

Empty file. No dialogue inferred.

## I02488

**Bekerak Coldbones** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Bekerak_Coldbones.lua)

NPC candidates 118011

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Bekerak_Coldbones.lua#L10) supplies, another, waiting, arrive, boring |
| event\_trade · 15 | Bekerak's New Spear #25106 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Bekerak_Coldbones.lua#L16) Wenglawks, Bahaha, Payment, merchant, talisman, together, fashion, finally · hunt, directions, question • spawn2 #an\_angry\_shardwurm · 118164, 0, 0, -2589, -4083, 136, 131 |
| event\_trade · 18 | Giant Shard Wurm Tooth #25191 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Bekerak_Coldbones.lua#L19) reconsider, fashions, necklace, minutes, payment • SummonItem Giant Icewurm Talisman #25130 |
| event\_trade · 21 | Giant Sack of Supplies #25266 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Bekerak_Coldbones.lua#L22) Supplies, Svekk, Coldain, Leave, deliver, portion, pushing, quickly, little · request, standing, conflict, question · variable • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction Coldain #406 -30 • Faction Claws of Veeshan #430 -30 • AddEXP 250 • SummonItem Bekerak's Letter to Svekk #25267 |
| event\_trade · 29 | Large Supply Sack for Bekerak #25269 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Bekerak_Coldbones.lua#L30) Coldain, Bekerak, Lord, Rallos, supplies, destroy, looking, pockets, strange · request, hunt · variable • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction Coldain #406 -30 • Faction Claws of Veeshan #430 -30 • AddEXP 250 • SummonItem Kromrif Battle Totem #25268 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02489

**Bloodmaw** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Bloodmaw.lua)

NPC candidates 118027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Yakman Parts #30264 + Yakman Parts #30264 + Yakman Parts #30264 + Yakman Parts #30264 | AddEXP 100 • spawn2 bloody\_gnome\_captive · 118026, 0, 0, 3172, -5931, -107.2, 161 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02498

**bloody gnome captive** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/bloody_gnome_captive.lua)

NPC candidates 118026

**Inputs** · hail / map

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/bloody_gnome_captive.lua#L10) Knowing, Anon, mountains, couldn't, ak'anon, believe, heading |
| event\_say · 11 | e.message:findi("map") | SummonItem Third part of an Iceclad Map #30045 • AddEXP 100 • stop\_timer "despawn" • depop |
| event\_spawn · - | — | set\_timer "despawn", 60000 |
| event\_timer · 24 | e.timer == "despawn" | stop\_timer "despawn" • depop |

## I02476

**Churn the Axeman** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000982.lua)

NPC candidates 2000982

See the source for control flow or shared behavior.

## I02481

**Churn the Axeman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000990.lua)

NPC candidates 2000990

See the source for control flow or shared behavior.

## I02467

**Cleric of Zek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000972.lua)

NPC candidates 2000972

See the source for control flow or shared behavior.

## I02458

**Coldain mine guard** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Coldain_mine_guard.lua)

NPC candidates 5390002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "mine\_cleanup", 180000 |
| event\_timer · 7 | e.timer == "mine\_cleanup" and not NPC:IsCombatReserved() | stop\_timer "mine\_cleanup" • Depop false |

## I02490

**Coldain War Controller** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Coldain_War_Controller.lua)

NPC candidates 2000968

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 14 | e.signal==1 and staging(e) and not e.qglobals.coldainWarController | set\_global "coldainWarController", "started", 3, "M30" • set\_timer "staging\_reveal", 10000 • set\_timer "staging\_deadline", 1800000 |
| event\_timer · 26 | e.timer=="staging\_reveal" | stop\_timer e.timer |
| event\_timer · 26>28 | e.timer=="staging\_reveal" → staging(e) | spawn\_condition "greatdivide", 0, 24, 1 • set\_timer "launch\_walker", 1000 |
| event\_timer · 34>35 | e.timer=="launch\_walker" → not staging(e) | stop\_timer e.timer |
| event\_timer · 34 | e.timer=="launch\_walker" | signal Sentry\_Badain\_ · 2000967, 1 • stop\_timer e.timer |
| event\_timer · 39 | e.timer=="staging\_deadline" | stop\_timer e.timer |
| event\_timer · 39>41 | e.timer=="staging\_deadline" → e.qglobals.coldainWarPhase=="staging" | spawn\_condition "greatdivide", 0, 23, 0 • spawn\_condition "greatdivide", 0, 148, 0 • spawn\_condition "greatdivide", 0, 24, 0 • spawn\_condition "greatdivide", 0, 25, 0 • spawn\_condition "greatdivide", 0, 27, 1 |

## I02477

**Corbin Blackwell** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000983.lua)

NPC candidates 2000983

See the source for control flow or shared behavior.

## I02482

**Corbin Blackwell** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000991.lua)

NPC candidates 2000991

See the source for control flow or shared behavior.

## I02478

**Dobbin Crossaxe** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000984.lua)

NPC candidates 2000984

See the source for control flow or shared behavior.

## I02483

**Dobbin Crossaxe** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000992.lua)

NPC candidates 2000992

See the source for control flow or shared behavior.

## I02459

**Fergul Frostsky** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Fergul_Frostsky.lua)

NPC candidates 118090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 8 | e.signal == 1 and not fleeing | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Fergul_Frostsky.lua#L10) Kromrif, Kael, assistance, returning, anger, bolts, claws • AddItem Kromrif Military Leggings #30167 · 1 • start 58 |
| event\_waypoint\_arrive · 18 | fleeing and e.wp == 6 | signal #Gralk\_Dwarfkiller · 118208, 1 • signal shardwurm\_broodmother · 118040, 1 |
| event\_death\_complete · - | — | signal #Gralk\_Dwarfkiller · 118208, 1 |
| event\_death\_complete · - | — | signal shardwurm\_broodmother · 118040, 1 |

## I02479

**Garadain Glacierbane** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000985.lua)

NPC candidates 2000985

See the source for control flow or shared behavior.

## I02484

**Garadain Glacierbane** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000993.lua)

NPC candidates 2000993

See the source for control flow or shared behavior.

## I02491

**Gavon Morant** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Gavon_Morant.lua)

NPC candidates 118206

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 14 | ? #56010 | SummonItem ? #56010 • spawn2 High\_Priest\_Maltan · 118211, 0, 0, -489, -6115, -557, 0 • spawn2 A\_Plasmatic\_Priest · 27129, 0, 0, -510, -6104, -557, 124 • spawn2 A\_Plasmatic\_Priest · 27129, 0, 0, -501, -6085, -555, 204 • spawn2 A\_Plasmatic\_Priestess · 27130, 0, 0, -476, -6084, -555, 296 • spawn2 A\_Plasmatic\_Priestess · 27130, 0, 0, -469, -6104, -557, 376 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02499

**gnomish captive** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/gnomish_captive.lua)

NPC candidates 118154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/gnomish_captive.lua#L12) somebody, leave, won't, bear · standing |
| event\_enter · - | — | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/gnomish_captive.lua#L13) Bloodmaw, deeper, tries, cave, hide |
| event\_enter · - | — | depop |

## I02500

**gnomish deserter** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/gnomish_deserter.lua)

NPC candidates 118078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Dissolving Liquid #30061 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/gnomish_deserter.lua#L8) Hah, burning, thought, ground, sizzle, thumps • SummonItem Locked Rum Box #30039 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02460

**Gralk Dwarfkiller** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Gralk_Dwarfkiller.lua)

NPC candidates 118091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop |

## I02473

**High Priest of Zek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000978.lua)

NPC candidates 2000978

See the source for control flow or shared behavior.

## I02492

**Kardakor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Kardakor.lua)

Empty file. No dialogue inferred.

## I02480

**Kargin the Archer** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000986.lua)

NPC candidates 2000986

See the source for control flow or shared behavior.

## I02485

**Kargin the Archer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000994.lua)

NPC candidates 2000994

See the source for control flow or shared behavior.

## I02461

**Korf Brokenhammer** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Korf_Brokenhammer.lua)

NPC candidates 118066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | AddItem Coldain Military Wristguard #30168 · 1 |
| event\_spawn · - | — | start 540 |

## I02465

**Kromrif Captain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000970.lua)

NPC candidates 2000970

See the source for control flow or shared behavior.

## I02468

**Kromrif General** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000973.lua)

NPC candidates 2000973

See the source for control flow or shared behavior.

## I02466

**Kromrif Recruit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000971.lua)

NPC candidates 2000971

See the source for control flow or shared behavior.

## I02472

**Kromrif Veteran** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000977.lua)

NPC candidates 2000977

See the source for control flow or shared behavior.

## I02471

**Kromrif Warlord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000976.lua)

NPC candidates 2000976

See the source for control flow or shared behavior.

## I02469

**Kromrif Warrior** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000974.lua)

NPC candidates 2000974

See the source for control flow or shared behavior.

## I02462

**Murdrick Tardok** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua)

NPC candidates 118061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L11) friends, alive |
| file · - | — | [L12 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L12) Rodrick, Dain, Thurgadin, Kromrif, opposition, citizens, dealings, calling, bottom · conflict |
| file · - | — | [L13 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L13) Dain, gathered, nothing, thought, matter, given |
| file · - | — | [L14 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L14) Rodrick, Dain, happened, friends, agreed, eager, none |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L15) Rodrick, hesitation, thoughts, getting, passed, recall |
| file · - | — | [L16 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L16) Murdrick, ahead, plan · question |
| file · - | — | [L17 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L17) Berradin, Dain's, destroying, rebellion, situation, captain, thought · warning |
| file · - | — | [L18 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L18) Dain, Kromrif, responsibility, discovery, continue, actions, closure · request |
| file · - | — | [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L19) Sounds, poisoning, boss, plan · question • [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L19) Berradin, Avalanche, Ale, particular, slightly, weakness, altered, include · request • [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L19) Chuckles, Murdrick, predicament, treacherous, volunteer, middle, you've |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L20) Send, finished, rewarded, efforts, exactly, assure · request |
| file · - | — | [L21 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/%2523Murdrick_Tardok.lua#L21) Consider, Murd, Dain's, Rodrick's, Gorr, suspicious, dangerous, outlander, yourself, brother |
| stop\_timers · - | — | stop\_timer "start" • stop\_timer "murdrick" |
| event\_spawn · - | — | set\_timer "start", 267000 |
| event\_timer · 37 | NPC:IsEngaged() | stop\_timers stop\_timers |
| event\_timer · 38 | e.timer == "start" and phase ~= "talking" | set\_timer "murdrick", 10000 |
| event\_timer · 42>43 | e.timer == "murdrick" and phase == "talking" → not speakers\_present() | stop\_timer "murdrick" |
| event\_timer · 42>51 | e.timer == "murdrick" and phase == "talking" → line == #dialogue | stop\_timer "murdrick" |
| event\_combat · 56 | e.joined | stop\_timers stop\_timers |
| event\_combat · 56>60>63 | e.joined → target.ID \> 0 → ally.valid and ally.HPRatio \> 0 | AddToHateList target, 1 |
| event\_combat · 66 | otherwise | set\_timer "start", 267000 |
| event\_death\_complete · - | — | stop\_timers stop\_timers |

## I02474

**Narandi the Wretched** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000980.lua)

NPC candidates 2000980

See the source for control flow or shared behavior.

## I02501

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/player.lua)

Empty file. No dialogue inferred.

## I02470

**Priest of Zek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000975.lua)

NPC candidates 2000975

See the source for control flow or shared behavior.

## I02493

**Relik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Relik.lua)

NPC candidates 118065

**Inputs** · hail / here to help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Relik.lua#L10) Huh, Speak, chatting, valuable, needin', ain't · question |
| event\_say · 11 | e.message:findi("here to help") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Relik.lua#L12) That's, improvise, pickheads, shardwurm, supplies, crawled · request |
| event\_trade · 17 | Shardwurm Claw #30262 + Shardwurm Claw #30262 + Shardwurm Claw #30262 + Shardwurm Claw #30262 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Relik.lua#L18) That's, properly, shipment, thankin', anytime, strong · variable • SummonItem Coldain Velium-Pick #30263 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02502

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'ring\_war' |

## I02463

**Seneschal Aldikar** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua)

NPC candidates 2000965

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L14 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L14) Kromrif, Outlander, Dain, Thurgadin, circumstance, developments, appointed, adjusted, discover |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L15) Use, rewarded, soldiers, command, defense, handful |
| file · - | — | [L16 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L16) Garadain, Churn, Dobbin, Kromrif, clearing, directly, vicinity, command, attack · directions, conflict |
| file · - | — | [L17 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L17) Lastly, Corbin, Remember, outlander, stationed, surprise, attack, people · directions, conflict |
| file · - | — | [L18 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L18) Kromrif, Narandi, Rumor, invasion, powerful, leader, named, ninth |
| file · - | — | [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L19) Scout, Zrelik, Show, identity, memorize, follow, herald, orders · request |
| event\_signal · 21 | NPC.NPCTypeID==2000965 and e.signal==1 and staging(e) | set\_timer "conversation", 14000 |
| event\_timer · 27 | e.timer=="conversation" | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L29) variable • stop\_timer e.timer • set\_timer "continue", 7000 |
| event\_timer · 30 | e.timer=="continue" | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L32) variable |
| event\_timer · 30>33 | e.timer=="continue" → nextconv==#briefing | stop\_timer e.timer |
| event\_trade · 37 | NPC.NPCTypeID==2000965 and staging(e) and Coldain Hero's Insignia Ring #30369 | SummonItem Coldain Hero's Insignia Ring #30369 |
| event\_trade · 37>39 | NPC.NPCTypeID==2000965 and staging(e) and Coldain Hero's Insignia Ring #30369 → not player:HasItem(18511) | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000965.lua#L41) Commit, Zrelik, memorizing, themselves, positions, finished, moment's · variable • SummonItem Orders of engagement #18511 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02475

**Seneschal Aldikar** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000981.lua)

NPC candidates 2000981

See the source for control flow or shared behavior.

## I02486

**Seneschal Aldikar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000995.lua)

NPC candidates 2000995

See the source for control flow or shared behavior.

## I02494

**Sentry Badain** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain.lua)

NPC candidates 118067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 14 | NPC.NPCTypeID==118067 and not e.qglobals.coldainWarPhase and Declaration of War #1567 + Coldain Hero's Insignia Ring #30369 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain.lua#L15) inhabitants, breathes, mountain, deeply, echoes • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain.lua#L16) i'll · variable • SummonItem Coldain Hero's Insignia Ring #30369 • set\_global "coldainWarPhase", "staging", 3, "F" • set\_global "coldainWarStaging", "active", 3, "M30" • signal Coldain\_War\_Controller · 2000968, 1 • spawn\_condition "greatdivide", 0, 27, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02495

**Sentry Badain** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua)

NPC candidates 2000967

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 14 | e.signal==1 and staging(e) | start 120 |
| event\_waypoint\_arrive · 18 | e.wp==1 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua#L19) Excellent, Dain, Kromrif, Follow, Seneschal, preparations, commanders, movement, reported, getting • spawn\_condition "greatdivide", 0, 25, 1 |
| event\_waypoint\_arrive · 21 | e.wp==2 | spawn\_condition "greatdivide", 0, 23, 1 • spawn\_condition "greatdivide", 0, 148, 1 |
| event\_waypoint\_arrive · 24 | e.wp==5 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua#L25) Seneschal, definitely, outlander, soldiers, defense, eastern · directions |
| event\_waypoint\_arrive · 26 | e.wp==6 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua#L27) Garadain, Kargin, Churn, eastern, station, bowmen, troops, caves · directions • set\_timer "ChurnSay", 5000 |
| event\_waypoint\_arrive · 29 | e.wp==7 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua#L30) Excuse, Seneschal, Aldikar, instructed, outlander, returned, brought, report • [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua#L31) Perfect, Badain, carefully, dismissed, outlander, listen, seated • signal Seneschal\_Aldikar · 2000965, 1 |
| event\_waypoint\_arrive · 33 | e.wp==8 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua#L34) Sir, yessir |
| event\_timer · 38 | e.timer=="ChurnSay" | stop\_timer e.timer |
| event\_timer · 38>40 | e.timer=="ChurnSay" → staging(e) | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Sentry_Badain_.lua#L40) Understood |

## I02503

**shardwurm broodmother** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/shardwurm_broodmother.lua)

NPC candidates 118040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 27 | route ~= "" | return\_items NPC, player, e.trade |
| event\_trade · 31>33 | Harness of Control #30272 → not fergul | [L35 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/shardwurm_broodmother.lua#L35) Fergul, Gralk, harness, combat, alive, fails, both • return\_items NPC, player, e.trade |
| event\_trade · 31 | Harness of Control #30272 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/shardwurm_broodmother.lua#L39) fortress, harness, shamble, strange, tightly • original\_giants original\_giants • AddEXP 20000 • start 57 |
| event\_trade · 46 | available\_korf() and Giants Harness of Control #30274 | [L48 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/shardwurm_broodmother.lua#L48) Coldain, tightens, harness, towards, starts, mines • start 539 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 56>57 | route:sub(1, 4) == "mine" → route == "mine" and e.wp == 10 | available\_korf available\_korf |
| event\_waypoint\_arrive · 56>57>59 | route:sub(1, 4) == "mine" → route == "mine" and e.wp == 10 → korf | Depop true • spawn2 #Korf\_Brokenhammer · 5390001, 0, 0, -3514.512451, -5620.581055, -515.599976, 0 • spawn2 #Coldain\_mine\_guard · 5390002, 0, 0, -3380.722656, -5556.319824, -515.599976, 0 |
| event\_waypoint\_arrive · 56>57>64 | route:sub(1, 4) == "mine" → route == "mine" and e.wp == 10 → otherwise | [L65 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/shardwurm_broodmother.lua#L65) Korf, broodmother, unavailable, reaches |
| event\_waypoint\_arrive · 77 | e.wp == 15 | set\_proximity NPC.X-45, NPC.X+45, NPC.Y-45, NPC.Y+45, NPC.Z-25, NPC.Z+25 |
| event\_waypoint\_arrive · 80>83 | e.wp == 19 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(118208) | signal #Fergul\_Frostsky · 118207, 1 |
| event\_enter · - | — | original\_giants original\_giants |
| event\_enter · 96 | not fergul | [L98 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/shardwurm_broodmother.lua#L98) broodmother, available, encounter, complete, giants |
| event\_enter · - | — | Depop true |
| event\_enter · - | — | Depop true |
| event\_enter · - | — | spawn2 #Fergul\_Frostsky · 118207, 0, 0, -2397, -2615, 294, 0 |
| event\_enter · - | — | spawn2 #Gralk\_Dwarfkiller · 118208, 0, 0, -2391, -2569, 299, 0 |
| event\_signal · 111 | route:sub(1, 4) ~= "mine" and e.signal == 1 | depop\_with\_timer |

## I02496

**Velious Spires** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Velious_Spires.lua)

Empty file. No dialogue inferred.

## I02497

**Vores the Hunter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Vores_the_Hunter.lua)

NPC candidates 118079

**Inputs** · hail / wurm / control / theories

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Vores_the_Hunter.lua#L6) Coldain, direction, already, bashin', sniffin, squints · question |
| event\_say · 7 | e.message:findi("wurm") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Vores_the_Hunter.lua#L8) Sure'n, shardwurms, outlander, stabbin', kidding, yerself |
| event\_say · 9 | e.message:findi("control") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Vores_the_Hunter.lua#L10) Control, Aye, Break, Domesticate, theories, ain't, found, dogs |
| event\_say · 11 | e.message:findi("theories") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Vores_the_Hunter.lua#L12) Ain't, Unfortunately, Them, somethin', caster's, diagrams, hundread, thinkin' · question |
| event\_trade · 19 | Gem of Persuasion #30270 + Blood Wolf Harness #30249 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/Vores_the_Hunter.lua#L20) Heh, travelin', harness, mother, pretty, wantin · request, directions, question • SummonItem Harness of Control #30272 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02464

**Zrelik the Scout** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000966.lua)

NPC candidates 2000966

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 15 | NPC.NPCTypeID==2000966 and staging(e) and Orders of engagement #18511 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/greatdivide/2000966.lua#L20) Remember, leadership, disengage, crucial, issuing, service · variable • set\_global "coldainWarPhase", "preparing", 3, "F" • follow player.ID • signal Coldain\_War\_Controller · 2000968, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


# causeway · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A parasitic murkglider](#i00774) · [Alkron Wyrmsong](#i00763) · [Alpha Feran](#i00775) · [Bazu Smasher](#i00776) · [Bazu Terror](#i00764) · [Essence of Kreljnok](#i00777) · [feran attendant](#i00783) · [feran defender](#i00784) · [Gorvoroth](#i00778) · [Jillaa Oogblat](#i00765) · [Korbuk Brimblade](#i00779) · [Kupiop Iku](#i00766) · [Murkglider School Leader](#i00767) · [Nerask](#i00780) · [Oshiruk](#i00768) · [player](#i00785) · [rng trap](#i00772) · [Siflu](#i00769) · [Tarlang](#i00770) · [Tarlang](#i00781) · [Vorkiev](#i00782) · [warr trap](#i00773) · [Withering Murkglider](#i00771)

## I00774

**A parasitic murkglider** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/A_parasitic_murkglider.lua)

NPC candidates 303121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | CastSpell 2321, 0 |
| event\_spawn · - | — | set\_timer "depop", 90 \* 1000 |
| event\_combat · 10 | e.joined | stop\_timer "depop" |
| event\_combat · 12 | otherwise | set\_timer "depop", 90 \* 1000 |
| event\_timer · 18 | e.timer == "depop" | depop |

## I00763

**Alkron Wyrmsong** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua)

NPC candidates 303034

**Inputs** · hail / Oshiruk / tell / armies / darkness / orb / summon \| bard20 \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.message:findi("hail") → qglobals\["bard20"\] == "1" | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L9) \[summon\] · You've, Oshiruk, devouring, destroy, summon, eye's, power · hunt · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L9) summon |
| event\_say · 7>10 | e.message:findi("hail") → qglobals\["bard15"\] == "6" | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L11) Oshiruk, contained, destroyed, slightly, brought, destroy · request, hunt, standing, conflict • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L12) \[Oshiruk\] · Alkron, Oshiruk, subconsciously, comprehension, crystalline, frantically, continues · hunt, conflict · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L12) Oshiruk |
| event\_say · 7>13 | e.message:findi("hail") → otherwise | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L14) Speak, Mata, Muram, yourselves, destroyed, opposing, pathetic, powerful · variable |
| event\_say · 18>19 | qglobals\["bard15"\] == "6" → e.message:findi("Oshiruk") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L20) \[tell\] · Oshiruk, cackles, control, unknown, warrior, darkly · question · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L20) See source |
| event\_say · 18>21 | qglobals\["bard15"\] == "6" → e.message:findi("tell") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L22) \[armies\] · Millennia, Dragorn, Anguish, While, Ten, Oshiruk, destruction, appearance, consuming, ourselves, surprised · hunt, directions · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L22) armies |
| event\_say · 18>23 | qglobals\["bard15"\] == "6" → e.message:findi("armies") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L24) \[darkness\] · Eventually, Oshiruk, Dranik, Dragorn, Vesagran, Oshiruk's, crystalline, ultimately, creatures, expecting, answered · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L24) darkness |
| event\_say · 18>25 | qglobals\["bard15"\] == "6" → e.message:findi("darkness") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L26) \[orb\] · Dark, Oshiruk, Vesagran, Oshiruk's, cataclysmic, chestplate, collapsed, destroyed, lightning · request, hunt, standing · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L26) See source |
| event\_say · 18>27 | qglobals\["bard15"\] == "6" → e.message:findi("orb") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L28) Oshiruk, Mata, Muram, Oshiruk's, breastplate, discordant, certainly, existence, gauntlets · request, hunt, directions, conflict |
| event\_say · 32 | e.message:findi("summon") and qglobals\["bard20"\] == "1" | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L33) Alkron, Fight, Norrathian, incantation, devourer, pervades, quietly, recites • unique\_spawn #Oshiruk · 303125, 0, 0, 556, 1921, 320, 332 |
| event\_trade · 43>44 | qglobals\["bard15"\] == "6" → ? #77641 + ? #77642 + ? #77643 + Globe of Discordant Energy #47100 | [L45 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L45) Dragorn, Alkron, destruction, discordant, dissolves, salvation, crackles · hunt, conflict • [L46 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L46) struggle, begins, flying, blade, flesh · standing • set\_global "bard20", "1", 5, "F" • unique\_spawn #Oshiruk · 303125, 0, 0, 556, 1921, 320, 332 |
| event\_trade · 53>54 | qglobals\["bard20"\] == "1" → ? #77644 + ? #77613 + ? #77631 | [L56 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L56) 10, ability, gained, point • [L57 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Alkron_Wyrmsong.lua#L57) Energy, culminates, eventually, disappear, ancient, between • QuestReward ? #77640 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00775

**Alpha Feran** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Alpha_Feran.lua)

NPC candidates 303074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "howl", 10 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "howl" |
| event\_timer · 10>14 | e.timer == "howl" → npc.valid and (npc.NPCTypeID == 303071 or npc.NPCTypeID == 303072) | AddToHateList NPC.HateRandom, 1 |
| event\_timer · 10 | e.timer == "howl" | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Alpha_Feran.lua#L18) assistance, howls • stop\_timer "howl" • set\_timer "howl", 15 \* 1000 |

## I00776

**Bazu Smasher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Bazu_Smasher.lua)

NPC candidates 303081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_next\_hp\_event 90 • stop\_timer 'wipecheck' |
| event\_combat · 7 | otherwise | set\_timer 'wipecheck', 300 \* 1000 |
| event\_hp · 17 | e.hp\_event == 90 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 75 |
| event\_hp · 22 | e.hp\_event == 75 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 70 |
| event\_hp · 27 | e.hp\_event == 70 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 55 |
| event\_hp · 32 | e.hp\_event == 55 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 50 |
| event\_hp · 37 | e.hp\_event == 50 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 35 |
| event\_hp · 42 | e.hp\_event == 35 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 30 |
| event\_hp · 47 | e.hp\_event == 30 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 15 |
| event\_hp · 52 | e.hp\_event == 15 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • set\_next\_hp\_event 10 |
| event\_hp · 57 | e.hp\_event == 10 | spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading • spawn2 Bazu\_Hulk · 303106, 0, 0, xloc, yloc - 15, zloc, heading |
| event\_timer · 65 | e.timer == 'wipecheck' | depop\_all 303106 • spawn2 Bazu\_Smasher · 303081, 0, 0, 1753.99, 1788, 316.853, 328.75 • depop • stop\_timer 'wipecheck' |

## I00764

**Bazu Terror** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Bazu_Terror.lua)

NPC candidates 303092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_death\_complete · - | — | spawn2 #Discordling\_Dark\_Animist · 303094, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 10 | e.timer=="depop" | depop\_all 303093 • depop |

## I00777

**Essence of Kreljnok** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Essence_of_Kreljnok.lua)

NPC candidates 303129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_spawn · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Essence_of_Kreljnok.lua#L3) Korbuk's, powerful, released, mortal, spirit, death · conflict |
| event\_spawn · - | — | [L4 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Essence_of_Kreljnok.lua#L4) Kreljnok, Hand, rightfully, foolish, mortals, reborn, sword |
| event\_combat · 9 | e.joined | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Essence_of_Kreljnok.lua#L12) Prepare, revived, power, sword · conflict • set\_timer "spawn\_adds", 150\*1000 • set\_timer "check\_adds\_alive", 2000 |
| event\_combat · 13 | otherwise | stop\_timer "spawn\_adds" • stop\_timer "check\_adds\_alive" |
| event\_timer · 20 | e.timer=="depop" | stop\_timer "depop" • depop\_all 303131 • depop\_all 303130 • depop |
| event\_timer · 25 | e.timer=="spawn\_adds" | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Essence_of_Kreljnok.lua#L26) harvest, brood, calls, forth, souls • AddToHateList NPC.HateRandom, 1 • spawn2 Kreljnok\`s\_Power · 303131, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 • spawn2 Kreljnok\`s\_Rage · 303130, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Essence_of_Kreljnok.lua#L39) Kreljnok, powerful, superior, signals, warrior, region · conflict |

## I00783

**feran attendant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/feran_attendant.lua)

NPC candidates 303071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "howl", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "howl" |
| event\_timer · 10 | e.timer == "howl" | stop\_timer "howl" • set\_timer "howl", 5 \* 1000 |
| event\_timer · 10>14 | e.timer == "howl" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 303071 or npc.NPCTypeID == 303072 or npc.NPCTypeID == 303074) | AddToHateList NPC.HateRandom, 1 |

## I00784

**feran defender** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/feran_defender.lua)

NPC candidates 303072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "howl", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "howl" |
| event\_timer · 10 | e.timer == "howl" | stop\_timer "howl" • set\_timer "howl", 5 \* 1000 |
| event\_timer · 10>14 | e.timer == "howl" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 303071 or npc.NPCTypeID == 303072 or npc.NPCTypeID == 303074) | AddToHateList NPC.HateRandom, 1 |

## I00778

**Gorvoroth** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Gorvoroth.lua)

NPC candidates 303080

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 15 | ? #55835 | Faction Guide1 #410 1 • Faction Othmir #432 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00765

**Jillaa Oogblat** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Jillaa_Oogblat.lua)

NPC candidates 303085

**Inputs** · hail \| beast\_epic \| 18 / keep \| beast\_epic \| 19

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and qglobals\["beast\_epic"\] == "18" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(303092) | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Jillaa_Oogblat.lua#L5) Dem, Dey, Dere, already, control, running, spirits, trouble · hunt • spawn2 #Bazu\_Terror · 303092, 0, 0, 378.32, 70.83, 267.45, 220 • spawn2 a\_bazu\_crusher · 303093, 0, 0, 410.5, 62.8, 262, 256 • spawn2 a\_bazu\_crusher · 303093, 0, 0, 346, 70.6, 262, 156 • spawn2 a\_bazu\_crusher · 303093, 0, 0, 361, 112.6, 262, 168 • spawn2 a\_bazu\_crusher · 303093, 0, 0, 410, 120, 262, 276 |
| event\_say · 11 | e.message:findi("keep") and qglobals\["beast\_epic"\] == "19" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Jillaa_Oogblat.lua#L12) Muada, powerful, really, dough, sense, dere |
| event\_trade · 19 | qglobals\["beast\_epic"\] == "18" and ? #57012 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Jillaa_Oogblat.lua#L21) \[keep\] · Dat, Muada, creatures, creature, infected, happen, solved · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Jillaa_Oogblat.lua#L21) keep • set\_global "beast\_epic", "19", 5, "F" |
| event\_trade · 22 | ? #57051 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Jillaa_Oogblat.lua#L23) Someone, tattered, covered, strange, welcome, worried · directions, greeting • set\_global "beast\_epic", "20", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00779

**Korbuk Brimblade** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Korbuk_Brimblade.lua)

NPC candidates 303128

**Inputs** · sword

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "say", 1000 |
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_say · 9 | e.message:findi("sword") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Korbuk_Brimblade.lua#L10) existence, miserable, lived • AddToHateList player |
| event\_death\_complete · - | — | spawn2 Essence\_of\_Kreljnok · 303129, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 25 | e.timer=="say" | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Korbuk_Brimblade.lua#L26) \[won't give you da sword won't give me da sword\] · destinedfor, everything, greatness, arrived, journey · request, directions · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Korbuk_Brimblade.lua#L26) sword, won't · request • stop\_timer "say" |
| event\_timer · 28 | e.timer=="depop" | depop |

## I00766

**Kupiop Iku** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Kupiop_Iku.lua)

NPC candidates 303060

**Inputs** · hail \| shaman\_epic \| 11 / ready \| shaman\_epic \| 11

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") and qglobals\["shaman\_epic"\] == "11" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Kupiop_Iku.lua#L6) \[ready\] · Elder, Spirit, Enlightenment, creatures, creature, believe, essence, heyokah · request · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Kupiop_Iku.lua#L6) ready |
| event\_say · 7 | e.message:findi("ready") and qglobals\["shaman\_epic"\] == "11" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Kupiop_Iku.lua#L8) beasts, depart, moves, down, hive • spawn2 #Murkglider\_School\_Leader · 303116, 0, 0, -536.6, 701.3, 317, 180 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00767

**Murkglider School Leader** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Murkglider_School_Leader.lua)

NPC candidates 303116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_timer · 7 | e.timer=="depop" | depop |

## I00780

**Nerask** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua)

NPC candidates 303069

**Inputs** · hail / master / belonging / head / arm / wrist / hand / chest / leg / feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L6) \[master\] · Nerask, strangers, traveler, whispers, present, little · greeting, question |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 1 → e.message:findi("master") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L8) \[belongings\] · Patorav, Muramites, belongings, betraying, protected, darkness, favorite · request, standing |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 1 → e.message:findi("belonging") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L10) \[head / arms / wrists / hands / chest / legs / feet\] · favorite, honoring, master's, respects, clothes · request, trade, standing |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 1 → e.message:findi("head") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L12) Nashtar, most-favored, possessions, whispering, befitting, contained · request |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 1 → e.message:findi("arm") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L14) Muramite, Balemoon, performing, contained, embossing, ransacked, addition · request, standing |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 1 → e.message:findi("wrist") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L16) Rurof, Negotiator, Bloodfields, Muramite, Though, Muramites, outnumbered, riftseekers, destroying, everything, riftseeker · request |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 1 → e.message:findi("hand") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L18) Makyah, Fierce, Muramites, Kuuan, celebrated, tremendous, whetstones, enchanted, master's · request, directions |
| event\_say · 4>19 | player:GetFaction(NPC) \<= 1 → e.message:findi("chest") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L20) Jayruk, Jayruk's, Vrenlar, communications, ceremonial, expecting, important, receiving · request, directions |
| event\_say · 4>21 | player:GetFaction(NPC) \<= 1 → e.message:findi("leg") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L22) Upon, Though, Muramites, recognizing, ceremonial, ransacked, becoming, softened · request |
| event\_say · 4>23 | player:GetFaction(NPC) \<= 1 → e.message:findi("feet") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L24) Muramites, Father, Proving, Grounds, Muramite, Cruelty, Ikaav, viciousness, everything, creatures, labyrinth, grounds' · request, hunt |
| event\_say · 26 | otherwise | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L27) hisses |
| event\_trade · 36>38 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51475 + ? #51503 + ? #51503 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L39) Even, Darkening, disappeared, searching, favorite, master's, preserve |
| event\_trade · 36>38>40 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51475 + ? #51503 + ? #51503 → class == "Enchanter" or player.GM | QuestReward ? #70944 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>38>43 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51475 + ? #51503 + ? #51503 → class == "Wizard" or player.GM | QuestReward ? #70930 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>38>46 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51475 + ? #51503 + ? #51503 → class == "Magician" or player.GM | QuestReward ? #70937 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>38>49 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51475 + ? #51503 + ? #51503 → class == "Necromancer" or player.GM | QuestReward ? #70923 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51479 + ? #51507 + ? #51507 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L55) Truly, tailoring, contents, required, searches, believe |
| event\_trade · 36>54>56 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51479 + ? #51507 + ? #51507 → class == "Enchanter" or player.GM | QuestReward ? #70945 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54>59 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51479 + ? #51507 + ? #51507 → class == "Wizard" or player.GM | QuestReward ? #70931 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54>62 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51479 + ? #51507 + ? #51507 → class == "Magician" or player.GM | QuestReward ? #70938 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54>65 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51479 + ? #51507 + ? #51507 → class == "Necromancer" or player.GM | QuestReward ? #70924 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51480 + ? #51508 + ? #51508 | [L69 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L69) riftseekers, mysterious, defeated, embolden, imagined · directions, gratitude |
| event\_trade · 36>68>70 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51480 + ? #51508 + ? #51508 → class == "Enchanter" or player.GM | QuestReward ? #70946 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68>73 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51480 + ? #51508 + ? #51508 → class == "Wizard" or player.GM | QuestReward ? #70932 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68>76 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51480 + ? #51508 + ? #51508 → class == "Magician" or player.GM | QuestReward ? #70939 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68>79 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51480 + ? #51508 + ? #51508 → class == "Necromancer" or player.GM | QuestReward ? #70925 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51481 + ? #51509 + ? #51509 | [L83 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L83) therefore, unlocking, master's, earlier, fulfill · request, gratitude |
| event\_trade · 36>82>84 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51481 + ? #51509 + ? #51509 → class == "Enchanter" or player.GM | QuestReward ? #70947 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82>87 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51481 + ? #51509 + ? #51509 → class == "Wizard" or player.GM | QuestReward ? #70933 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82>90 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51481 + ? #51509 + ? #51509 → class == "Magician" or player.GM | QuestReward ? #70940 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82>93 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51481 + ? #51509 + ? #51509 → class == "Necromancer" or player.GM | QuestReward ? #70926 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51476 + ? #51504 + ? #51504 + ? #51504 | [L97 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L97) Moment, Nerask, ingredients, thoroughly, blue-gray, important, remaining · request, gratitude |
| event\_trade · 36>96>98 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51476 + ? #51504 + ? #51504 + ? #51504 → class == "Enchanter" or player.GM | QuestReward ? #70949 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96>101 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51476 + ? #51504 + ? #51504 + ? #51504 → class == "Wizard" or player.GM | QuestReward ? #70935 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96>104 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51476 + ? #51504 + ? #51504 + ? #51504 → class == "Magician" or player.GM | QuestReward ? #70942 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96>107 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51476 + ? #51504 + ? #51504 + ? #51504 → class == "Necromancer" or player.GM | QuestReward ? #70928 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51477 + ? #51505 + ? #51505 + ? #51505 | [L111 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L111) ornamental, performing, befitting, elevation, respected |
| event\_trade · 36>110>112 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51477 + ? #51505 + ? #51505 + ? #51505 → class == "Enchanter" or player.GM | QuestReward ? #70950 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110>115 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51477 + ? #51505 + ? #51505 + ? #51505 → class == "Wizard" or player.GM | QuestReward ? #70936 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110>118 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51477 + ? #51505 + ? #51505 + ? #51505 → class == "Magician" or player.GM | QuestReward ? #70943 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110>121 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51477 + ? #51505 + ? #51505 + ? #51505 → class == "Necromancer" or player.GM | QuestReward ? #70929 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51478 + ? #51506 + ? #51506 | [L125 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Nerask.lua#L125) accompanied, footwraps, journeys, exacted, justice |
| event\_trade · 36>124>126 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51478 + ? #51506 + ? #51506 → class == "Enchanter" or player.GM | QuestReward ? #70948 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124>129 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51478 + ? #51506 + ? #51506 → class == "Wizard" or player.GM | QuestReward ? #70934 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124>132 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51478 + ? #51506 + ? #51506 → class == "Magician" or player.GM | QuestReward ? #70941 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124>135 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51478 + ? #51506 + ? #51506 → class == "Necromancer" or player.GM | QuestReward ? #70927 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00768

**Oshiruk** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Oshiruk.lua)

NPC candidates 303125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "ae", 12000 |
| event\_timer · 9>11 | e.timer == "ae" → tar.valid | CastSpell 5975, tar.ID |
| event\_timer · 9>13 | e.timer == "ae" → otherwise | stop\_timer "ae" |

## I00785

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | qglobals\["mage\_epic\_air1"\] == "1" and qglobals\["air\_ess\_respawn"\] == nil and not el:IsMobSpawnedByNpcTypeID(303100) | load\_encounter 'mageepic\_1\_5' • unique\_spawn Elemental\_Essence\_of\_Air · 303100, 0, 0, -1097, -1732, 254, 0 • set\_global "air\_ess\_respawn", "1", 2, "H2" |
| event\_loot · 12>14 | NPC:Class() == "Magician" and e.item.ID == 16773 → qglobals\["mage\_epic\_air1"\] == "1" and qglobals\["mage\_epic\_causeway"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "mage\_epic\_causeway", "1", 5, "F" |
| event\_loot · 18>20 | NPC:Class() == "Necromancer" and e.item.ID == 55855 → qglobals\["Soulwhisper"\] == "3" and qglobals\["nec\_epic\_causeway"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "nec\_epic\_causeway", "1", 5, "F" |
| event\_loot · 24>26>27 | NPC:Class() == "Bard" and e.item.ID == 77644 and e.corpse.NPCTypeID == 303125 → qglobals\["bard20"\] == "1" → qglobals\["bard20\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "bard20\_chest", "1", 5, "F" |
| event\_loot · 35>37>38 | NPC:Class() == "Warrior" and e.item.ID == 60330 and e.corpse.NPCTypeID == 303129 → qglobals\["warrior\_epic"\] == "20" → qglobals\["warr\_chest\_causeway"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "warr\_chest\_causeway", "1", 5, "F" |
| event\_loot · 46>48>49 | NPC:Class() == "Berserker" and e.item.ID == 17349 and e.corpse.NPCTypeID == 303081 → qglobals\["berserk\_epic"\] == "9" → qglobals\["ber\_chest\_causeway"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "ber\_chest\_causeway", "1", 5, "F" |
| event\_loot · 64>66>67 | NPC:Class() == "Enchanter" and (e.item.ID == 52951) → qglobals\["ench\_epic"\] == "9" → qglobals\["ench\_chest\_causeway"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "ench\_chest\_causeway", "1", 5, "F" |

## I00772

**rng trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523rng_trap.lua)

NPC candidates 303133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 75, NPC.X + 75, NPC.Y - 75, NPC.Y + 75 |
| event\_enter · 6>8 | player:Class() == "Ranger" → qglobals\["ranger\_epic"\] == "6" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(303091) | spawn2 #Siflu · 303091, 0, 0, NPC.X, NPC.Y, NPC.Z, 100 • depop\_with\_timer |

## I00769

**Siflu** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Siflu.lua)

NPC candidates 303091

**Inputs** · adventurers \| ranger\_epic \| 6

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 15\*60\*1000 |
| event\_spawn · - | — | set\_next\_hp\_event 15 |
| event\_hp · 8 | e.hp\_event == 15 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Siflu.lua#L15) \[adventurers\] · You're, adventurers, interesting, muramites, grateful, beating · question · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Siflu.lua#L15) adventurers |
| event\_timer · 20 | e.timer=="depop" | depop |
| event\_say · 27 | e.message:findi("adventurers") and qglobals\["ranger\_epic"\] == "6" | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Siflu.lua#L28) loadstone, recently, getting, hunting, suppose · hunt, directions • SummonItem ? #62628 • depop |

## I00770

**Tarlang** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Tarlang.lua)

Empty file. No dialogue inferred.

## I00781

**Tarlang** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Tarlang.lua)

Empty file. No dialogue inferred.

## I00782

**Vorkiev** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua)

NPC candidates 303068

**Inputs** · hail / service / head / arm / wrist / hand / chest / leg / feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 2 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L6) \[service\] · Vorkiev, Dranik, Word, Muramites, Kuua, Mata, Muram, against, another, battles, dragorn, service · request, greeting, question · variable |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 2 → e.message:findi("service") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L8) \[hands / wrists / arms / head / chest / legs / feet\] · Kuua's, Muramites, Rather, accomplished, wilderness, conscript, kowtowing, strongest · gratitude, question |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 2 → e.message:findi("head") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L10) Discord, Dragorn, Noble, Yemall, Arcane, Although, Muramites, Duskfall, Chronicles, Retrieve, Hopefully, Kuua, longstanding, friendships · gratitude |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 2 → e.message:findi("arm") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L12) Mata, Muram, Discord's, Darkening, Kuua, Old, Discord, wilderness, landmarks, landscape, denizens, reorient · request, directions, gratitude |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 2 → e.message:findi("wrist") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L14) Dranik, Kuua, Among, Dranik's, Muramites, Blood, Standard, Ashlock, powerfully, wristguard, creations, firstborn, artifact · request, gratitude, standing, conflict, question |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 2 → e.message:findi("hand") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L16) Muramite, Harbinger's, Spire, Mata, Muram, Darkening, Kuua, Recover, discordling, appreciate, enthusiasm, messengers, entrusted · request, gratitude, warning |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 2 → e.message:findi("chest") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L18) Muramites, High, Council, Eight, Dranik, Jelvan, Eldest, Mata, Muram, Its, most-prized, collection, murkglider, searching · request |
| event\_say · 4>19 | player:GetFaction(NPC) \<= 2 → e.message:findi("leg") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L20) Kuua, Discord, Muramites, Discord-ravaged, Others, Discord's, Regardless, Mata, Muram, Dranik, conquests, lingering, captains, fiercest · request, gratitude |
| event\_say · 4>21 | player:GetFaction(NPC) \<= 2 → e.message:findi("feet") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L22) Discord, Kuua, Most, Dranik, Muramites, Muramite, Kuuan, Although, established, bowstrings, punishment, conspired, descended · request, hunt, gratitude |
| event\_say · 24 | otherwise | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L25) hisses |
| event\_trade · 34>36 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51446 + ? #51453 + ? #51453 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L37) Muramite, Muramites, scrambling, disrupted, surviving, brothers, promised · gratitude · variable |
| event\_trade · 34>36>38 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51446 + ? #51453 + ? #51453 → class == "Warrior" or player.GM | QuestReward ? #70744 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>36>41 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51446 + ? #51453 + ? #51453 → class == "Paladin" or player.GM | QuestReward ? #70758 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>36>44 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51446 + ? #51453 + ? #51453 → class == "Shadow Knight" or player.GM | QuestReward ? #70772 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>36>47 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51446 + ? #51453 + ? #51453 → class == "Bard" or player.GM | QuestReward ? #70793 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>36>50 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51446 + ? #51453 + ? #51453 → class == "Cleric" or player.GM | QuestReward ? #70751 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>55 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51445 + ? #51452 + ? #51452 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L56) Blood, Standard, Dranik, Kuua, Muramites, wristguard, destroyed, promised, against, battles · gratitude, conflict · variable |
| event\_trade · 34>55>57 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51445 + ? #51452 + ? #51452 → class == "Warrior" or player.GM | QuestReward ? #70743 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>55>60 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51445 + ? #51452 + ? #51452 → class == "Paladin" or player.GM | QuestReward ? #70757 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>55>63 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51445 + ? #51452 + ? #51452 → class == "Shadow Knight" or player.GM | QuestReward ? #70771 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>55>66 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51445 + ? #51452 + ? #51452 → class == "Bard" or player.GM | QuestReward ? #70792 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>55>69 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51445 + ? #51452 + ? #51452 → class == "Cleric" or player.GM | QuestReward ? #70750 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>72 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51444 + ? #51451 + ? #51451 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L73) Old, Kuua, landscape, context, relearn, guards, ornate · gratitude · variable |
| event\_trade · 34>72>74 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51444 + ? #51451 + ? #51451 → class == "Warrior" or player.GM | QuestReward ? #70742 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>72>77 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51444 + ? #51451 + ? #51451 → class == "Paladin" or player.GM | QuestReward ? #70756 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>72>80 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51444 + ? #51451 + ? #51451 → class == "Shadow Knight" or player.GM | QuestReward ? #70770 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>72>83 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51444 + ? #51451 + ? #51451 → class == "Bard" or player.GM | QuestReward ? #70791 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>72>86 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51444 + ? #51451 + ? #51451 → class == "Cleric" or player.GM | QuestReward ? #70749 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>89 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51440 + ? #51447 + ? #51447 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L90) Hopefully, Discord, information, understand, affecting, dangerous, promised · gratitude · variable |
| event\_trade · 34>89>91 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51440 + ? #51447 + ? #51447 → class == "Warrior" or player.GM | QuestReward ? #70741 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>89>94 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51440 + ? #51447 + ? #51447 → class == "Paladin" or player.GM | QuestReward ? #70755 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>89>97 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51440 + ? #51447 + ? #51447 → class == "Shadow Knight" or player.GM | QuestReward ? #70769 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>89>100 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51440 + ? #51447 + ? #51447 → class == "Bard" or player.GM | QuestReward ? #70790 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>89>103 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51440 + ? #51447 + ? #51447 → class == "Cleric" or player.GM | QuestReward ? #70748 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>106 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51441 + ? #51448 + ? #51448 + ? #51448 | [L107 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L107) Noble, Pravel, Diviner, Though, Muramites, Dranik, cumbersome, wanderings, recognize, recovered, grateful · gratitude · variable |
| event\_trade · 34>106>108 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51441 + ? #51448 + ? #51448 + ? #51448 → class == "Warrior" or player.GM | QuestReward ? #70746 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>106>111 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51441 + ? #51448 + ? #51448 + ? #51448 → class == "Paladin" or player.GM | QuestReward ? #70760 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>106>114 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51441 + ? #51448 + ? #51448 + ? #51448 → class == "Shadow Knight" or player.GM | QuestReward ? #70774 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>106>117 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51441 + ? #51448 + ? #51448 + ? #51448 → class == "Bard" or player.GM | QuestReward ? #70795 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>106>120 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51441 + ? #51448 + ? #51448 + ? #51448 → class == "Cleric" or player.GM | QuestReward ? #70753 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>123 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51442 + ? #51449 + ? #51449 + ? #51449 | [L124 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L124) Hmm, Hopefully, Mata, Muram, dissention, promised, dragorn, loyalty, scribed · directions, gratitude · variable |
| event\_trade · 34>123>125 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51442 + ? #51449 + ? #51449 + ? #51449 → class == "Warrior" or player.GM | QuestReward ? #70747 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>123>128 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51442 + ? #51449 + ? #51449 + ? #51449 → class == "Paladin" or player.GM | QuestReward ? #70761 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>123>131 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51442 + ? #51449 + ? #51449 + ? #51449 → class == "Shadow Knight" or player.GM | QuestReward ? #70775 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>123>134 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51442 + ? #51449 + ? #51449 + ? #51449 → class == "Bard" or player.GM | QuestReward ? #70796 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>123>137 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51442 + ? #51449 + ? #51449 + ? #51449 → class == "Cleric" or player.GM | QuestReward ? #70754 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>140 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51443 + ? #51450 + ? #51450 | [L141 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/Vorkiev.lua#L141) Excellent, Muramites, Poetic, crafting, promised, efforts, ember's, enemies · question · variable |
| event\_trade · 34>140>142 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51443 + ? #51450 + ? #51450 → class == "Warrior" or player.GM | QuestReward ? #70745 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>140>145 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51443 + ? #51450 + ? #51450 → class == "Paladin" or player.GM | QuestReward ? #70759 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>140>148 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51443 + ? #51450 + ? #51450 → class == "Shadow Knight" or player.GM | QuestReward ? #70773 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>140>151 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51443 + ? #51450 + ? #51450 → class == "Bard" or player.GM | QuestReward ? #70794 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>140>154 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51443 + ? #51450 + ? #51450 → class == "Cleric" or player.GM | QuestReward ? #70752 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00773

**warr trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523warr_trap.lua)

NPC candidates 303132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 30, NPC.X + 30, NPC.Y - 30, NPC.Y + 30 |
| event\_enter · 6>8 | player:Class() == "Warrior" → qglobals\["warrior\_epic"\] == "20" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(303129) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(303128) | spawn2 Korbuk\_Brimblade · 303128, 0, 0, NPC.X, NPC.Y, NPC.Z, 100 • depop\_with\_timer |

## I00771

**Withering Murkglider** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/causeway/%2523Withering_Murkglider.lua)

NPC candidates 303078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 99 |
| event\_combat · 6 | not e.joined | SetHP NPC.MaxHP • set\_next\_hp\_event 99 |
| event\_hp · 18 | e.hp\_event == 99 | spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • set\_next\_hp\_event 79 |
| event\_hp · 24 | e.hp\_event == 79 | spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • set\_next\_hp\_event 59 |
| event\_hp · 30 | e.hp\_event == 59 | spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • set\_next\_hp\_event 39 |
| event\_hp · 36 | e.hp\_event == 39 | spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • set\_next\_hp\_event 19 |
| event\_hp · 42 | e.hp\_event == 19 | spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading • spawn2 A\_parasitic\_murkglider · 303121, 0, 0, xloc, yloc, zloc, heading |


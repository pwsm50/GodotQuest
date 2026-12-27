# Icewell Keep · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[129097](#i07236) · [129098](#i07237) · [Chamberlain Krystorf](#i07238) · [Councilor Amberfeld](#i07239) · [Councilor Coldember](#i07240) · [Councilor Darakor](#i07241) · [Councilor Darkfrost](#i07242) · [Councilor Deynekn](#i07243) · [Councilor Dirkins](#i07244) · [Councilor Glacierbane](#i07245) · [Councilor Icelok](#i07246) · [Councilor Icepike](#i07247) · [Councilor Juliah Lockheart](#i07234) · [Councilor Juliah Lockheart](#i07248) · [Councilor Thubins](#i07249) · [Councilor Wintershade](#i07250) · [Dain Frostreaver IV](#i07235) · [Grand Huntsman Darral](#i07251) · [Loremaster Solstrin](#i07252) · [Royal Armorer Slade](#i07253) · [Royal Scribe Kaavin](#i07254) · [Seneschal Aldikar](#i07255) · [Sentinel Paxin](#i07256) · [Watcher Devin](#i07257)

## I07236

**129097** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/129097.lua)

Empty file. No dialogue inferred.

## I07237

**129098** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/129098.lua)

Empty file. No dialogue inferred.

## I07238

**Chamberlain Krystorf** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Chamberlain_Krystorf.lua)

NPC candidates 129028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Chamberlain_Krystorf.lua#L11) Thurgadin, Chamberlain, Krystorf, Dain, Icewell, Royal, Court, Seneschal, Aldikar, Sword, Shield, management, protecting, interests · greeting · variable |
| event\_trade · 16 | Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Chamberlain_Krystorf.lua#L17) Dain, Kael, Drakkel, efforts, pleased, tearing, allies, brave · gratitude · variable • SummonItem pool Coldain Velium Morning Star #30215 \| Coldain Velium Rapier #30219 \| Coldain Velium Short Sword #30212 \| Coldain Velium-Pick #30263 • Faction Coldain #406 50 • Faction Dain Frostreaver IV #405 50 • Faction King Tormax #429 -25 • AddEXP 64000 • AddMoneyToPP 0, 0, 0, 20, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07239

**Councilor Amberfeld** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Amberfeld.lua)

NPC candidates 129035, 129073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Amberfeld.lua#L7) Amberfeld's, Snowchippers, representative, politicians, warmongers, council, weapons · request, greeting · variable |
| event\_signal · 12 | e.signal == 1 | MoveTo 108, 665, 38, 126, true |
| event\_signal · 14 | e.signal == 2 | MoveTo 25, 542, 65, 0, true |

## I07240

**Councilor Coldember** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Coldember.lua)

NPC candidates 129075, 129037

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Coldember.lua#L7) Watch, Icewell, punishment, creatures, resemble, dropped, waiting · variable |
| event\_signal · 12 | e.signal == 1 | MoveTo 93, 655, 39, 488, true |
| event\_signal · 14 | e.signal == 2 | MoveTo 15, 543, 66, 0, true |

## I07241

**Councilor Darakor** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Darakor.lua)

NPC candidates 129043

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Darakor.lua#L7) Hmmph, Dain, Coldain, Kromrif, accomplished, endlessly, actually, luxuries, politics |
| event\_signal · 12 | e.signal == 1 | MoveTo -79, 656, 39, 0, true |
| event\_signal · 14 | e.signal == 2 | MoveTo -15, 544, 66, 0, true |

## I07242

**Councilor Darkfrost** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Darkfrost.lua)

NPC candidates 129078, 129041

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Darkfrost.lua#L7) Tormax, Sure, honorable, specially, assasins, wouldn't, bastard |
| event\_signal · 12 | e.signal == 1 | MoveTo -4, 887, -1, 81, true |
| event\_signal · 14 | e.signal == 2 | MoveTo -5, 543, 66, 0, true |

## I07243

**Councilor Deynekn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Deynekn.lua)

NPC candidates 129036, 129074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 6 | e.signal == 1 | MoveTo 92, 703, 39, 262, true |
| event\_signal · 8 | e.signal == 2 | MoveTo 20, 534, 68, 0, true |

## I07244

**Councilor Dirkins** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Dirkins.lua)

NPC candidates 129077, 129040

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Dirkins.lua#L7) Thats, Dain's, Dain, Frostreaver, councilors, decisions, listened, opinions, decides · standing |
| event\_signal · 12 | e.signal == 1 | MoveTo -103, 703, 39, 264, true |
| event\_signal · 14 | e.signal == 2 | MoveTo 0, 535, 68, 0, true |

## I07245

**Councilor Glacierbane** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Glacierbane.lua)

NPC candidates 129039, 129076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Glacierbane.lua#L7) Them, Rygorr, Orcs, Garadain, wouldn't, problem, almost, aren't, giants · question |
| event\_signal · 12 | e.signal == 1 | MoveTo 67, 654, 39, 510, true |
| event\_signal · 14 | e.signal == 2 | MoveTo 5, 545, 66, 0, true |

## I07246

**Councilor Icelok** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Icelok.lua)

NPC candidates 129038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Icelok.lua#L7) Isn't, Icewell, Thurgadin, attractions, remembrance, sculptures, beautiful, artistic · directions, question |
| event\_signal · 12 | e.signal == 1 | MoveTo 67, 703, 39, 270, true |
| event\_signal · 14 | e.signal == 2 | MoveTo 10, 535, 68, 0, true |

## I07247

**Councilor Icepike** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Icepike.lua)

NPC candidates 129072, 129034

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Icepike.lua#L7) King, Tormax, stopped, matter, cost |
| event\_signal · 12 | e.signal == 1 | MoveTo 117, 701, 39, 256, true |
| event\_signal · 14 | e.signal == 2 | MoveTo 30, 533, 68, 0, true |

## I07234

**Councilor Juliah Lockheart** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Councilor_Juliah_Lockheart.lua)

NPC candidates 129045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Councilor_Juliah_Lockheart.lua#L8) You'll, meddling, affairs, others, life · trade |
| event\_spawn · - | — | set\_timer "expire", 600000 |
| event\_timer · 13 | e.timer == "expire" and phase == "alive" | stop\_timer "expire" • depop |
| event\_death\_complete · - | — | stop\_timer "expire" |

## I07248

**Councilor Juliah Lockheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Juliah_Lockheart.lua)

NPC candidates 129045

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Juliah_Lockheart.lua#L7) Councilor, Lockheart, Thurgadin, Dain, representing, presenting, interest, peoples', looking · greeting · variable |
| event\_trade · 11 | phase == "ready" and not replacement.valid and Ring of the Coldain Council #1464 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Juliah_Lockheart.lua#L13) You've, everything, ruined, fool · conflict • AddToHateList player, 1 • unique\_spawn #Councilor\_Juliah\_Lockheart · 129063, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07249

**Councilor Thubins** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Thubins.lua)

NPC candidates 129080, 129044

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Thubins.lua#L7) Dain, fascinating, absolutely, excitement, ordinance, disposal · question |
| event\_signal · 12 | e.signal == 1 | MoveTo -53, 703, 39, 258, true |
| event\_signal · 14 | e.signal == 2 | MoveTo -20, 535, 68, 0, true |

## I07250

**Councilor Wintershade** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Wintershade.lua)

NPC candidates 129042, 129079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Councilor_Wintershade.lua#L7) Councilor, Darakor, Kael, unreasonable, senseless, conflict, tommorow, believe · conflict |
| event\_signal · 12 | e.signal == 1 | MoveTo 6, 895, -2, 256, true |
| event\_signal · 14 | e.signal == 2 | MoveTo -10, 534, 67, 0, true |

## I07235

**Dain Frostreaver IV** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Dain_Frostreaver_IV.lua)

NPC candidates 129003

**Inputs** · count on my help \| coldain\_ring10\_invitation \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("count on my help") and eq.get\_qglobals()\["coldain\_ring10\_invitation"\] == "1" | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Dain_Frostreaver_IV.lua#L14) Several, Yesterwinter, Gather, Sentry, Badain, Brell, assembling, including, parchment, penetrate, greatest · request · variable • SummonItem Declaration of War #1567 |
| event\_trade · 21 | Box of the Guilty #1500 + Velium Coldain Insignia Ring #30164 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Dain_Frostreaver_IV.lua#L22) Thurgadin, Coldain, Hero's, Ring, Until, Brell, interested, assisting, gratitude, against, further · directions · variable • SummonItem Coldain Hero's Insignia Ring #30369 • SummonItem Dirk of the Dain #1465 • Faction Coldain #406 50 • Faction Dain Frostreaver IV #405 50 • Faction Kromrif #419 -50 • Faction Kromzek #448 -50 • AddEXP 4000000 |
| event\_trade · 30 | Dirk of the Dain #1465 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Dain_Frostreaver_IV.lua#L31) Kromrif, anticipated, retaliation, dissension, population, outlander · conflict, question · variable • SummonItem Dirk of the Dain #1465 • set\_global "coldain\_ring10\_invitation", "1", 2, "S60" |
| event\_trade · 34 | Ring of Dain Frostreaver IV #30385 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Dain_Frostreaver_IV.lua#L35) Colin, Dain, Accept, selflessly, gratitude, sacrifice, blessing, changed · variable • SummonItem Ring of Dain Frostreaver IV #30385 • SummonItem Protection of the Dain #1747 |
| event\_trade · 38 | King Tormax's Head #30516 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Dain_Frostreaver_IV.lua#L39) Coldain, Tri-plated, Golden, Hackle, Hammer, Its, invaluable, glorious, people's, powerful, history · request • [L40 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/%2523Dain_Frostreaver_IV.lua#L40) Heroes, Coldain, Kingdom, King, Tormax, celebration, companions, unfilled, tankard, known · variable • SummonItem Tri-Plated Golden Hackle Hammer #30502 • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 100 • Faction King Tormax #429 -100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07251

**Grand Huntsman Darral** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Grand_Huntsman_Darral.lua)

NPC candidates 129022

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Grand_Huntsman_Darral.lua#L7) Dain's, Frostreaver, Eastern, Wastes, handiwork, including, manticore, critters, examples · directions, greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07252

**Loremaster Solstrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Loremaster_Solstrin.lua)

NPC candidates 129054

**Inputs** · hail / interested \| what hero / sacred tomb

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Loremaster_Solstrin.lua#L10) Hall, Ancestors, Brell's, interested, recently, bravest, honored, tribute · greeting, trade · variable |
| event\_say · 11 | e.message:findi("interested") or e.message:findi("what hero") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Loremaster_Solstrin.lua#L12) obviously, interest, pleased, smiles • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Loremaster_Solstrin.lua#L13) Dain, Frostreavers, Grand, Historian, Nicmar, awaiting, contains, behind, bodies, people |
| event\_say · 14 | e.message:findi("sacred tomb") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Loremaster_Solstrin.lua#L15) Colin, Dain, While, Froststone, Without, Coldain, Amidst, Colin's, breastplate, destruction, realization, dispatched, volunteers · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07253

**Royal Armorer Slade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua)

NPC candidates 129004

**Inputs** · hail / services

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L10) \[services\] · Slade, Royal, Armorer, Dain, apparently, guardsmen, personal, services, respect · gratitude, greeting · variable |
| event\_say · 11 | e.message:findi("services") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L12) Dark, Runed, Crown, Protector's, Helm, Resonant, Forbidden, Rites, Kromzek, Kings, Frostreaver's, Velium, Cowl, Mortality · request · variable |
| event\_trade · 17 | Champion's Crown #31084 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L19) perfect, serve · variable • SummonItem Custom Champion's Crown #31519 |
| event\_trade · 20 | Cowl of Mortality #26025 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L22) perfect, serve · variable • SummonItem Custom Cowl of Mortality #2612 |
| event\_trade · 23 | Crown of Forbidden Rites #31042 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L25) perfect, serve · variable • SummonItem Custom Crown of Forbidden Rites #31518 |
| event\_trade · 26 | Crown of the Kromzek Kings #25194 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L28) perfect, serve · variable • SummonItem Custom Crown of the Kromzek Kings #2611 |
| event\_trade · 29 | Dark Runed Crown #31000 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L31) perfect, serve · variable • SummonItem Custom Dark Runed Crown #31515 |
| event\_trade · 32 | Frostreaver's Velium Crown #30507 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L34) perfect, serve · variable • SummonItem Custom Frostreaver's Velium Crown #2610 |
| event\_trade · 35 | Resonant Helm #31035 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L37) perfect, serve · variable • SummonItem Custom Resonant Helm #31517 |
| event\_trade · 38 | Runed Protector's Helm #31021 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Armorer_Slade.lua#L40) perfect, serve · variable • SummonItem Custom Runed Protector's Helm #31516 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07254

**Royal Scribe Kaavin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Scribe_Kaavin.lua)

NPC candidates 129021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Royal_Scribe_Kaavin.lua#L7) Royal, Scribe, Dain, Frostreaver, 11, 982, Anyhow, everything, currently, detailing, posterity, business · directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07255

**Seneschal Aldikar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua)

NPC candidates 129000

**Inputs** · accept this task / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L10) overheard, behind, share, door, shut |
| file · - | — | [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L11) Kael, completed, prepared, assault, happen, itself |
| file · - | — | [L12 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L12) Rodrick, Coldain, Kromrif, hostilities, impossible, treachery, believe, faction |
| file · - | — | [L13 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L13) Dain, masterminds, outlander, poisoning, promising, citizens |
| file · - | — | [L14 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L14) outlander, accept, task · question |
| update\_place · - | — | court\_open court\_open |
| update\_place · 26 | wanted == "day" | MoveTo -3, 693, 69, 252, true |
| update\_place · 27 | otherwise | MoveTo 5, 780, 38, 260, true |
| event\_spawn · - | — | set\_timer "court", 5000 |
| event\_spawn · - | — | update\_place update\_place e |
| event\_timer · 36 | e.timer == "court" | update\_place update\_place e |
| event\_say · 39>42 | e.message:findi("accept this task") → court\_open() | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L43) Rodrick, Dain, Coldain, Brell, accursed, directly, insignia, combine, dispose · request, gratitude • SummonItem Traitor's Bane Box #17055 |
| event\_say · 39>45 | e.message:findi("accept this task") → otherwise | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L45) session, court, royal, speak · directions |
| event\_say · 46 | e.message:findi("hail") | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L47) \[accept this task\] · Seneschal, Aldikar, Commander, Armies, Thurgadin, accept, assist, crown, task |
| event\_trade · 51 | Velium Coldain Insignia Ring #30164 | SummonItem Velium Coldain Insignia Ring #30164 |
| event\_trade · 51>55 | Velium Coldain Insignia Ring #30164 → court\_open() and phase == "idle" and place == "day" | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L56) Gorr, further, ry'gorr, victory, willing, assist · gratitude · variable • start 27 |
| event\_trade · 51>59 | Velium Coldain Insignia Ring #30164 → otherwise | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L59) Dain, instruct, further, session, court, royal · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 66>67 | phase == "tour" → speech\[e.wp\] | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Seneschal_Aldikar.lua#L67) variable |
| event\_death\_complete · - | — | stop\_timer "court" |

## I07256

**Sentinel Paxin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Sentinel_Paxin.lua)

NPC candidates 129089, 129057

**Inputs** · hail / door / beyond this entrance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Sentinel_Paxin.lua#L7) Dain, Icewell, Enjoy, offlanders, exploring, offlander, permitted, friendly · greeting |
| event\_say · 9 | e.message:findi("door") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Sentinel_Paxin.lua#L10) Dain, permitted, entrance, behind, beyond, chance · variable |
| event\_say · 12 | e.message:findi("beyond this entrance") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Sentinel_Paxin.lua#L13) Grand, Historian, magically, wonderous, beyond, sealed, along · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07257

**Watcher Devin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Watcher_Devin.lua)

NPC candidates 129088, 129056

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadinb/Watcher_Devin.lua#L7) Down, Brell, ancestors, desecrate, attempt, swiftly, sacred · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |


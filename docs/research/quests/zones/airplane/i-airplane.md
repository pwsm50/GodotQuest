# Plane of Sky · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a presence](#i00360) · [a soul carrier](#i00361) · [a soul harvester](#i00362) · [a spiroc arbiter](#i00363) · [a spiroc banisher](#i00364) · [a spiroc caller](#i00365) · [a spiroc expulser](#i00366) · [a spiroc revolter](#i00367) · [a spiroc walker](#i00368) · [a thunder spirit princess](#i00369) · [Abec Ianor](#i00302) · [Alan Harten](#i00303) · [an azarack](#i00370) · [an essence carrier](#i00371) · [an essence harvester](#i00372) · [Bazzt Zzzt](#i00304) · [Bazzzazzt](#i00299) · [Bazzzazzt](#i00301) · [Bzzazzt](#i00297) · [Bzzazzt](#i00298) · [Bzzazzt](#i00300) · [Bzzzt](#i00305) · [Cilin Spellsinger](#i00306) · [Clarisa Spiritsong](#i00307) · [Dason Goldblade](#i00308) · [Denise Songweaver](#i00309) · [Deric Lennox](#i00310) · [Dirkog Steelhand](#i00311) · [Drakis Bloodcaster](#i00312) · [Dugaas Helpyre](#i00313) · [Enchanter Jolas](#i00314) · [Enderbite](#i00315) · [Eternal Spirit](#i00316) · [Falorn](#i00317) · [Fenalla Moonshadow](#i00318) · [Frederic Calermin](#i00319) · [Gina McStargan](#i00320) · [Gkzzallk](#i00321) · [Gordon Treecaller](#i00322) · [Gorgalosk](#i00323) · [Gragrot](#i00324) · [Gregori Lightbringer](#i00325) · [Gwan](#i00326) · [Holwin](#i00327) · [Inte Akera](#i00328) · [Josin Faithbringer](#i00329) · [Jzil GSix](#i00330) · [Keeper of Souls](#i00331) · [Kendrick](#i00332) · [Key Master](#i00333) · [Kihun Solstin](#i00334) · [Lelulean](#i00335) · [Magus Frinon](#i00336) · [Master of Elements](#i00258) · [Medicine Man Veetra](#i00337) · [Neasin Leornic](#i00338) · [Noble Dojorn](#i00339) · [Ogog](#i00340) · [Ooga](#i00341) · [Overseer of Air](#i00342) · [player](#i00373) · [Protector of Sky](#i00343) · [Ranger Spirit](#i00344) · [Rayne](#i00345) · [Relinin Skyrunner](#i00346) · [Roanis Elindar](#i00347) · [Sarkis Ebonblade](#i00348) · [Sirran the Lunatic](#i00349) · [Sister of the Spire](#i00259) · [sk pet 68](#i00295) · [skel pet 1](#i00275) · [skel pet 11](#i00278) · [skel pet 16](#i00279) · [skel pet 19](#i00280) · [skel pet 22](#i00281) · [skel pet 25](#i00282) · [skel pet 29](#i00283) · [skel pet 33](#i00284) · [skel pet 37](#i00285) · [skel pet 41](#i00286) · [skel pet 43](#i00287) · [skel pet 44](#i00288) · [skel pet 47](#i00289) · [skel pet 5](#i00276) · [skel pet 61](#i00290) · [skel pet 63](#i00291) · [skel pet 65](#i00292) · [skel pet 66](#i00296) · [skel pet 67](#i00293) · [skel pet 70](#i00294) · [skel pet 9](#i00277) · [Strandar Pinemist](#i00350) · [SumAirR10](#i00268) · [SumAirR11](#i00269) · [SumAirR12](#i00270) · [SumAirR13](#i00271) · [SumAirR14](#i00272) · [SumAirR15](#i00273) · [SumAirR16](#i00274) · [SumAirR2](#i00260) · [SumAirR3](#i00261) · [SumAirR4](#i00262) · [SumAirR5](#i00263) · [SumAirR6](#i00264) · [SumAirR7](#i00265) · [SumAirR8](#i00266) · [SumAirR9](#i00267) · [Thalik Silenthand](#i00351) · [The Spiroc Guardian](#i00352) · [The Spiroc Lord](#i00353) · [Ton Po](#i00354) · [Torgon Blademaster](#i00355) · [Tynicon DLin](#i00356) · [Will Treewalker](#i00357) · [Wizard Schrock](#i00358) · [Wu the Enlightened](#i00359) · [zoner](#i00374)

## I00360

**a presence** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_presence.lua)

NPC candidates 71066

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_presence.lua#L7) ignores |
| event\_trade · 13 | player:Class() == "Monk" and Charred Scale #1684 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_presence.lua#L14) Hahaha, Eejag, Normally, challenge, obligated, surprised, defeated, brother · question • depop\_with\_timer • spawn2 Gwan · 71069, 0, 0, NPC.X, NPC.Y, -8, NPC.Heading |
| event\_trade · 17 | otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_presence.lua#L18) variable • return\_items NPC, player, e.trade |

## I00361

**a soul carrier** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_soul_carrier.lua)

NPC candidates 71017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Key\_Master · 71056, 2, 200000 |
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 an\_essence\_carrier · 71070, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 an\_essence\_carrier · 71070, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading |

## I00362

**a soul harvester** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_soul_harvester.lua)

NPC candidates 71110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 a\_soul\_tamer · 71100, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading |

## I00363

**a spiroc arbiter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_spiroc_arbiter.lua)

NPC candidates 71008

See the source for control flow or shared behavior.

## I00364

**a spiroc banisher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_spiroc_banisher.lua)

NPC candidates 71007

See the source for control flow or shared behavior.

## I00365

**a spiroc caller** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_spiroc_caller.lua)

NPC candidates 71015

See the source for control flow or shared behavior.

## I00366

**a spiroc expulser** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_spiroc_expulser.lua)

NPC candidates 71011

See the source for control flow or shared behavior.

## I00367

**a spiroc revolter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_spiroc_revolter.lua)

NPC candidates 71010

See the source for control flow or shared behavior.

## I00368

**a spiroc walker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_spiroc_walker.lua)

NPC candidates 71014

See the source for control flow or shared behavior.

## I00369

**a thunder spirit princess** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_thunder_spirit_princess.lua)

NPC candidates 71032

**Inputs** · hail / gkzzallk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_thunder_spirit_princess.lua#L6) Plane, Sky, Key, Master, travelers, purchase, islands, spirits, thunder · directions, greeting |
| event\_say · 7 | e.message:findi("gkzzallk") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_thunder_spirit_princess.lua#L8) Gkzzallk, fairies, others, temple, above, found · request |
| event\_trade · 14 | gold 10 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/a_thunder_spirit_princess.lua#L15) visitors, expect · gratitude · variable • spawn2 Gkzzallk · 71073, 0, 0, 287.9, 662.5, -54.1, 218.6 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | set\_global "sirran", "1", 3, "M20" |
| event\_death\_complete · - | — | unique\_spawn Sirran\_the\_Lunatic · 71058, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00302

**Abec Ianor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua)

NPC candidates 71079

**Inputs** · hail / test my powers / already finished \| finished all / conception / visualization / preparation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L11) Apprentice, Abec, finished, already, welcome, powers, tests · greeting, question |
| event\_say · 12 | e.message:findi("test my powers") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L13) visualization, preparation, conception, begin, waste · question |
| event\_say · 14 | e.message:findi("already finished") or e.message:findi("finished all") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L15) Amulets, Planar, Transference, inferior, recently, upgraded, replace, version · request, gratitude, question |
| event\_say · 16 | e.message:findi("conception") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L17) Conception, Travel, Efreeti, Statuette, Mithril, Air, Ring, Box, Winds, produce, protect, beyond, forth, vital · request, directions |
| event\_say · 18 | e.message:findi("visualization") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L19) Visualize, Proceed, White, Tipped, Spiroc, Feather, Pulsating, Sapphire, Amethyst, Amulet, white-tipped, produce, succeed, travels · request |
| event\_say · 20 | e.message:findi("preparation") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L21) Always, Adventure, Efreeti, War, Staff, Lush, Nectar, Copper, Air, Band, Sky, Sapphire, Storms, prepared · request, trade |
| event\_trade · 28 | Efreeti Statuette #20951 + Mithril Air Ring #20747 + Box of Winds #20748 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L31) Excellent · request • SummonItem Solidate Mithril Ring #11686 • AddEXP 100000 • depop |
| event\_trade · 33 | White-tipped Spiroc Feather #20958 + Pulsating Sapphire #20749 + Amethyst Amulet #20750 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L36) Excellent · request • SummonItem Amulet of the Void #27710 • AddEXP 100000 • depop |
| event\_trade · 38 | Amulet of Planar Transference #14556 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L41) Excellent · request • SummonItem Amulet of the Void #27710 • AddEXP 1000 • depop |
| event\_trade · 43 | Efreeti War Staff #20753 + Lush Nectar #20965 + Copper Air Band #20751 + Large Sky Sapphire #20752 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Abec_Ianor.lua#L46) Excellent · request • SummonItem Nargon's Staff #11685 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00303

**Alan Harten** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua)

NPC candidates 71080

**Inputs** · hail / courage / skill / protection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua#L9) Shall, protection, faithful, courage, tested, faith · greeting, question |
| event\_say · 10 | e.message:findi("courage") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua#L11) Ochre, Tessera, Sky, Emerald, Silver, Hoop, exemplify, knowledge, treasures, matters, seeking · request, trade |
| event\_say · 12 | e.message:findi("skill") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua#L13) Gold, Disc, Dark, Wood, Small, Shield, rewarded, return, skill, test · request, trade |
| event\_say · 14 | e.message:findi("protection") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua#L15) Adumbrate, Globe, Glowing, Diamond, Shiny, Pauldrons, protector, ventured, reward · request, gratitude |
| event\_trade · 21 | Ochre Tessera #20933 + Silver Hoop #20807 + Sky Emerald #20806 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua#L24) Wonderful, reward · request, gratitude • SummonItem Truewind Earring #14563 • AddEXP 100000 • depop |
| event\_trade · 26 | Dark Wood #20808 + Gold Disc #20939 + Small Shield #20809 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua#L29) Wonderful, reward · request, gratitude • SummonItem Aegis of the Wind #27716 • AddEXP 100000 • depop |
| event\_trade · 31 | Adumbrate Globe #20946 + Faintly Glowing Diamond #20810 + Shiny Pauldrons #20811 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Alan_Harten.lua#L34) Wonderful, reward · request, gratitude • SummonItem Pauldrons of Piety #27717 • AddEXP 100000 • depop |
| event\_trade · 36 | Darkwood Aegis #9201 | SummonItem Aegis of the Wind #27716 |
| event\_trade · 38 | Glowing Pauldrons #4323 | SummonItem Pauldrons of Piety #27717 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00370

**an azarack** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/an_azarack.lua)

NPC candidates 71031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Key\_Master · 71056, 1 |

## I00371

**an essence carrier** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/an_essence_carrier.lua)

NPC candidates 71070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 an\_essence\_tamer · 71071, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading |

## I00372

**an essence harvester** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/an_essence_harvester.lua)

NPC candidates 71018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 a\_soul\_harvester · 71110, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 a\_soul\_harvester · 71110, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading |

## I00304

**Bazzt Zzzt** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Bazzt_Zzzt.lua)

NPC candidates 71072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | set\_global "sirran", "6", 3, "M20" |
| event\_death\_complete · - | — | unique\_spawn Sirran\_the\_Lunatic · 71058, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00299

**Bazzzazzt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/71103.lua)

NPC candidates 71103

Source text matches [T00052](../../zones/airplane/t-airplane.md#t00052). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00301

**Bazzzazzt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/71107.lua)

NPC candidates 71107

Source text matches [T00054](../../zones/airplane/t-airplane.md#t00054). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00297

**Bzzazzt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/71005.lua)

NPC candidates 71005

Source text matches [T00050](../../zones/airplane/t-airplane.md#t00050). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00298

**Bzzazzt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/71006.lua)

NPC candidates 71006

Source text matches [T00051](../../zones/airplane/t-airplane.md#t00051). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00300

**Bzzazzt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/71105.lua)

NPC candidates 71105

Source text matches [T00053](../../zones/airplane/t-airplane.md#t00053). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00305

**Bzzzt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Bzzzt.lua)

NPC candidates 71101

Source text matches [T00058](../../zones/airplane/t-airplane.md#t00058). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00306

**Cilin Spellsinger** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Cilin_Spellsinger.lua)

NPC candidates 71042

**Inputs** · Hail / tested in song \| Bard / Clarisa \| Bard / Denise \| Bard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Cilin_Spellsinger.lua#L3) tested, ready, feel, song · greeting, question · variable |
| event\_say · 4 | (e.message:findi("tested in song")) and (player:Class() == "Bard") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Cilin_Spellsinger.lua#L5) Choose, Denise, Clarisa, sorrow, begin, holds, songs, both |
| event\_say · 6 | (e.message:findi("Clarisa")) and (player:Class() == "Bard") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Cilin_Spellsinger.lua#L7) summon • spawn2 Clarisa\_Spiritsong · 71081, 0, 0, 660.7, 1388.9, -766.9, 385.2 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Denise")) and (player:Class() == "Bard") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Cilin_Spellsinger.lua#L11) summon • spawn2 Denise\_Songweaver · 71082, 0, 0, 660.7, 1368.4, -766.9, 385.2 • depop\_with\_timer |

## I00307

**Clarisa Spiritsong** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua)

NPC candidates 71081

**Inputs** · hail / brass / wind / harmony

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua#L9) between, harmony, choose, second, brass · request, greeting · variable |
| event\_say · 10 | e.message:findi("brass") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua#L11) Efreeti, War, Horn, Saffron, Spiroc, Feather, Adamintium, Bands, Glowing, Diamond, disaster · request |
| event\_say · 12 | e.message:findi("wind") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua#L13) statuette, amulet, stone, woven, dull · request |
| event\_say · 14 | e.message:findi("harmony") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua#L15) Working, environment, importance, enthrall, harmonic, nebulous · request, gratitude |
| event\_trade · 21 | Efreeti War Horn #20830 + Saffron Spiroc Feather #20961 + Adamantium Bands #20828 + Glowing Diamond #20829 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua#L24) reward, done · gratitude · variable • SummonItem Denon's Horn of Disaster #27724 • AddEXP 100000 • depop |
| event\_trade · 26 | Imp Statuette #20953 + Dull Stone #20826 + Amulet of Woven Hair #20827 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua#L29) reward, done · gratitude · variable • SummonItem Amulet of the Fae #27723 • AddEXP 100000 • depop |
| event\_trade · 31 | Efreeti War Spear #20831 + Manna Nectar #20968 + Nebulous Emerald #20832 + Nebulous Diamond #20833 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Clarisa_Spiritsong.lua#L34) reward, done · gratitude · variable • SummonItem Harmonic Spear #10852 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00308

**Dason Goldblade** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dason_Goldblade.lua)

NPC candidates 71037

**Inputs** · Hail / Heart and Soul / Gregori / Dirkog

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dason_Goldblade.lua#L3) heart, pure, soul · greeting, question · variable |
| event\_say · 4 | e.message:findi("Heart and Soul") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dason_Goldblade.lua#L5) Gregori, Dirkog, choose, purity, tested, wish · question |
| event\_say · 6 | e.message:findi("Gregori") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dason_Goldblade.lua#L7) summon • spawn2 Gregori\_Lightbringer · 71089, 0, 0, 563, 1331.1, -766.9, 126.8 • depop\_with\_timer |
| event\_say · 10 | e.message:findi("Dirkog") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dason_Goldblade.lua#L11) summon • spawn2 Dirkog\_Steelhand · 71077, 0, 0, 563, 1331.1, -766.9, 126.8 • depop\_with\_timer |

## I00309

**Denise Songweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua)

NPC candidates 71082

**Inputs** · hail / pitch / voice / tone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua#L10) Clarisa, sections, pitch, songs, three, voice · request, question · variable |
| event\_say · 11 | e.message:findi("pitch") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua#L12) Phosphoric, Globe, Shimmering, Diamond, Ervaj's, Flute, Flight, taverns, welcome, affect, always, listen · request, greeting |
| event\_say · 13 | e.message:findi("voice") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua#L14) Songweaver's, Mantle, platinum, throats, return, rising, woolen · request, trade |
| event\_say · 15 | e.message:findi("tone") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua#L16) Tone, Prove, Ochre, Tessera, Mask, Songbird, important, statuette, bringing, singers, woolen · request |
| event\_trade · 22 | Phosphoric Globe #20947 + Shimmering Diamond #20824 + Crude Wooden Flute #20825 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua#L25) Excellent, reward · request, gratitude • SummonItem Ervaj's Flute of Flight #27722 • AddEXP 100000 • depop |
| event\_trade · 27 | Platinum Disc #20940 + Music Box #20822 + Light Woolen Mantle #20823 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua#L30) Excellent, reward · request, gratitude • SummonItem Mantle of the Songweaver #27721 • AddEXP 100000 • depop |
| event\_trade · 32 | Ochre Tessera #20933 + Songbird Statuette #20820 + Light Woolen Mask #20821 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Denise_Songweaver.lua#L35) Excellent, reward · request, gratitude • SummonItem Mask of Song #27720 • AddEXP 100000 • depop |
| event\_trade · 37 | Mask of the Songbird #2711 | SummonItem Mask of Song #27720 |
| event\_trade · 39 | Songweaver's Mantle #2710 | SummonItem Mantle of the Songweaver #27721 |
| event\_trade · 41 | Agilmente's Flute of Flight #14564 | SummonItem Ervaj's Flute of Flight #27722 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00310

**Deric Lennox** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua)

NPC candidates 71083

**Inputs** · hail / resolution / theurgy / weak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua#L9) Alrighty, Test, Resolution, Theurgy, Weak, glorious, seekin, glory, light, tests · greeting, question |
| event\_say · 10 | e.message:findi("resolution") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua#L11) Trust, Spiroc, Stattuete, Healing, Totem, Silvered, Necklace, resolution, birdies, anyway, needin, liked · request, standing |
| event\_say · 12 | e.message:findi("theurgy") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua#L13) Theurgy, Efreeti, Mace, Saffron, Spiroc, Feather, Glowing, Sapphire, Djinni, Aura, understood, meself, calls, ne'r · request |
| event\_say · 14 | e.message:findi("weak") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua#L15) Aye, Right, Efreeti, Standard, Manna, Nectar, Shimmering, Topaz, Yup, places, laugh, weak · request |
| event\_trade · 21 | Silvered Spiroc Necklace #20813 + Spiroc Healing Totem #20812 + Spiroc Statuette #20954 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua#L24) See source • SummonItem Necklace of Resolution #14562 • AddEXP 100000 • depop |
| event\_trade · 26 | Djinni Aura #20815 + Efreeti Mace #20816 + Glowing Sapphire #20814 + Saffron Spiroc Feather #20961 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua#L29) See source • SummonItem Theurgist's Star #27718 • AddEXP 100000 • depop |
| event\_trade · 31 | Efreeti Standard #20817 + Manna Nectar #20968 + Mithril Bands #20819 + Shimmering Topaz #20818 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Deric_Lennox.lua#L34) See source • SummonItem Truwian Baton #11691 • AddEXP 100000 • depop |
| event\_trade · 36 | Theurgist #11692 | SummonItem Theurgist's Star #27718 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00311

**Dirkog Steelhand** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua)

NPC candidates 71077

**Inputs** · hail / I am not a son of Innoruuk / holy swords / who do I need to talk to / where is inte akera / donate / ready to get started

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L8) Leave, Innoruuk, kissin' · standing |
| event\_say · 9 | e.message:findi("I am not a son of Innoruuk") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L10) somethin', started, cursed, laddie, ain't · question |
| event\_say · 11 | e.message:findi("holy swords") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L12) needin', swords, ain't, hear, holy · question |
| event\_say · 13 | e.message:findi("who do I need to talk to") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L14) Norrath, Inte, Akera, follower, powerful, knights, wantin', water |
| event\_say · 15 | e.message:findi("where is inte akera") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L16) crusade, earlier, trouble, change, didn't · question |
| event\_say · 17 | e.message:findi("donate") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L18) 500, platinum, laddie, plenty · trade, question |
| event\_say · 19 | e.message:findi("ready to get started") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L20) diaphanous, diamond, silvery, girdle, globe |
| event\_trade · 26 | Diaphanous Globe #20943 + Ivory Sky Diamond #20869 + Silvery Girdle #20868 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L29) laddie • SummonItem Girdle of Faith #2716 • AddEXP 100000 • depop |
| event\_trade · 31 | platinum 500 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dirkog_Steelhand.lua#L32) awaitin', laddie, he's · gratitude • spawn2 Inte\_Akera · 71091, 0, 0, -586, 767, 176, 128 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00312

**Drakis Bloodcaster** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Drakis_Bloodcaster.lua)

NPC candidates 71053

**Inputs** · hail / ready to begin / jzil / Dugaas \| Necromancer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Drakis_Bloodcaster.lua#L4) begin, ready · greeting, question · variable |
| event\_say · 5 | e.message:findi("ready to begin") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Drakis_Bloodcaster.lua#L6) Jzil, Dugaas, tested · question |
| event\_say · 7 | e.message:findi("jzil") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Drakis_Bloodcaster.lua#L8) See source • spawn2 Jzil\_GSix · 71074, 0, 0, 654.9, 1305, -762.2, 44 • depop\_with\_timer |
| event\_say · 11 | e.message:findi("Dugaas") and player:Class() == "Necromancer" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Drakis_Bloodcaster.lua#L12) summon • spawn2 Dugaas\_Helpyre · 71084, 0, 0, 661.6, 1302.8, -766.9, 509.8 • depop\_with\_timer |

## I00313

**Dugaas Helpyre** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua)

NPC candidates 71084

**Inputs** · trade / hail / heart / hands / finger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 9 | e.message:findi("trade") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L10) Band, Screaming, Winds, fashioned, searching, improved, recently, already · gratitude |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L14) \[trade\] · Truly, Shall, Heart, Hands, Finger, precense, seeking, brave, glory, trade · directions, conflict, question |
| event\_say · 15 | e.message:findi("heart") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L16) Imp, Statuette, Obsidian, Amulet, Pulsating, Ruby, foolish, reward, heart · request, directions, gratitude |
| event\_say · 17 | e.message:findi("hands") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L18) Hands, Gorgon's, Head, Aged, Nectar, Glowing, Black, Pearl, Efreeti's, Staff, Hahaha, experience, assuming, return · request, gratitude |
| event\_say · 19 | e.message:findi("finger") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L20) Needed, White, Spiroc, Feather, Nebulous, Ring, Veeshan, comprehend, creation, powerful, casting, produce · request, gratitude |
| event\_trade · 26 | Imp Statuette #20953 + Obsidian Amulet #20786 + Pulsating Ruby #20787 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L29) Haha, lived, gone · request • SummonItem Sphinx Heart Amulet #14560 • AddEXP 100000 • depop |
| event\_trade · 31 | Gorgon Head #20790 + Aged Nectar #20967 + Glowing Black Pearl #20791 + Efreeti Great Staff #20792 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L34) Haha, lived, gone · request • SummonItem Gorgon Head Staff #11689 • AddEXP 100000 • depop |
| event\_trade · 36 | White Spiroc Feather #20960 + Nebulous Ruby #20788 + Ring of Veeshan #20789 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L39) Haha, lived, gone · request • SummonItem Band of Wailing Winds #27713 • AddEXP 100000 • depop |
| event\_trade · 41 | Band of Screaming Winds #14561 | SummonItem Band of Wailing Winds #27713 |
| event\_trade · 44 | otherwise | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Dugaas_Helpyre.lua#L45) Away · standing, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 51 | e.timer == "depop" | stop\_timer "depop" • depop |

## I00314

**Enchanter Jolas** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enchanter_Jolas.lua)

NPC candidates 71049

**Inputs** · hail / enchantment / enderbite \| lelulean

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enchanter_Jolas.lua#L6) \[enchantment\] · enchantment, powers, test · greeting, question · variable |
| event\_say · 7 | e.message:findi("enchantment") and player.Class == 14 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enchanter_Jolas.lua#L8) \[Lelulean / Enderbite\] · Choose, Lelulean, Enderbite, instructors |
| event\_say · 9 | player.Class == 14 and (message == "enderbite" or message == "lelulean") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enchanter_Jolas.lua#L11) instructor, summon • unique\_spawn examiner, 0, 0, 640, 1303.2, -766.9, 0.8 • depop\_with\_timer |

## I00315

**Enderbite** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua)

NPC candidates 71085

**Inputs** · hail / disillusion / memorization / incapacitation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua#L10) \[Disillusion / Memorization / Incapacitation\] · Disillusion, Memorization, Incapacitation, choose, tests, three, waste |
| event\_say · 11 | e.message:findi("disillusion") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua#L12) Disillusion, Proceed, Harpy, Statuette, Black, Nebulous, Sapphire, Adamantium, Earring, Displacement, abilities, return, reward, upward · request, gratitude |
| event\_say · 13 | e.message:findi("memorization") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua#L14) Memorization, Proceed, Carmine, Spiroc, Feather, Ganoric, Poison, Glowing, Necklace, Whispering, Winds, abilities, return, reward · request, gratitude |
| event\_say · 15 | e.message:findi("incapacitation") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua#L16) Incapacitation, Proceed, Efreeti, Wind, Staff, Sweet, Nectar, Black, Sky, Diamond, Large, Sapphire, Warding, Winds · request, gratitude |
| event\_trade · 22 | Adamantium Earring #20774 + Harpy Statuette #20952 + Black Nebulous Sapphire #20773 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua#L25) reward · request, gratitude • SummonItem Earring of Displacement #14559 • AddEXP 100000 • depop |
| event\_trade · 27 | Carmine Spiroc Feather #20959 + Ganoric Poison #20775 + Glowing Necklace #20776 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua#L30) reward · request, gratitude • SummonItem Necklace of Whispering Winds #14558 • AddEXP 100000 • depop |
| event\_trade · 32 | Black Sky Diamond #20777 + Efreeti Wind Staff #20779 + Large Sky Sapphire #20778 + Sweet Nectar #20966 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Enderbite.lua#L35) reward · request, gratitude • SummonItem Rod of the Protecting Winds #27711 • AddEXP 100000 • depop |
| event\_trade · 37 | Rod of Warding Winds #11688 | SummonItem Rod of the Protecting Winds #27711 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00316

**Eternal Spirit** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Eternal_Spirit.lua)

NPC candidates 71078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 a\_soul\_harvester · 71110, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 a\_soul\_harvester · 71110, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 16 | ? #57081 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Eternal_Spirit.lua#L17) Ruchu, importance, understand, retrieve, somewhat, talisman · greeting · variable • SummonItem ? #57083 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00317

**Falorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua)

NPC candidates 71067

**Inputs** · hail / trinket / blades / strength / force / skill

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L11) trinkets, blades, trade, waste, test · question · variable |
| event\_say · 12 | e.message:findi("trinket") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L13) Aerated, Pauldrons, Blue, Sky, trinkets, willing, accept, gotten, lesser |
| event\_say · 14 | e.message:findi("blades") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L15) Strength, powerful, blades, strive, brave, force · question |
| event\_say · 16 | e.message:findi("strength") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L17) Remember, strength, amulet, bronze, manage, return · request |
| event\_say · 18 | e.message:findi("force") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L19) Foolishness, Gendal, pearlescent, pauldrons, aerated, bravery, deepest · request, trade, question |
| event\_say · 20 | e.message:findi("skill") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L21) retrieve, tessera, return, upward, azure · request |
| event\_trade · 27 | Bronze Disc #20935 + Small Pick #20972 + Stone Amulet #20973 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L30) yourself, proven, worthy · standing • SummonItem Runed Wind Amulet #14569 • AddEXP 100000 • depop |
| event\_trade · 32 | Pearlescent Globe #20942 + Silver Mesh #20974 + Spiroc Air Totem #20975 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L35) yourself, proven, worthy · standing • SummonItem Aerated Pauldrons #4321 • AddEXP 100000 • depop |
| event\_trade · 37 | Ivory Tessera #20928 + Small Ruby #20970 + Azure Ring #20971 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L40) yourself, proven, worthy · standing • SummonItem Azure Ruby Ring #14551 • AddEXP 100000 • depop |
| event\_trade · 42 | Aerated Pauldrons #4321 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Falorn.lua#L45) yourself, proven, worthy · standing • SummonItem Pauldrons of the Blue Sky #27701 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00318

**Fenalla Moonshadow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua)

NPC candidates 71086

**Inputs** · hail / nature / bee / eagle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua#L10) Children, Pine, Nature, Bee, Eagle, protector, brothers, sisters, filled, friend · question |
| event\_say · 11 | e.message:findi("nature") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua#L12) Nature, Mother, Efreeti, Scimitar, Lush, Nectar, Fire, Sky, Ruby, Storm, Opal, understanding, devotion, recieve · request, gratitude |
| event\_say · 13 | e.message:findi("bee") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua#L14) Efreeti, Statuette, Wilder's, Girdle, Piece, Divine, Honeycomb, industriousness, understanding, creature, little, bee's · request |
| event\_say · 15 | e.message:findi("eagle") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua#L16) Acidic, Venom, Ethereal, Ruby, Spiroc, Elder's, Totem, White-tipped, Feather, eagle, means, goal, soar, wind · request |
| event\_trade · 22 | Efreeti Scimitar #20739 + Fire Sky Ruby #20738 + Lush Nectar #20965 + Storm Sky Opal #20740 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua#L25) young, done • SummonItem Espri #11683 • AddEXP 100000 • depop |
| event\_trade · 27 | Divine Honeycomb #20735 + Efreeti Statuette #20951 + Wilder's Girdle #20734 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua#L30) young, done • SummonItem Honeycomb Belt #11684 • AddEXP 100000 • depop |
| event\_trade · 32 | Acidic Venom #20736 + Ethereal Ruby #20737 + Spiroc Elder's Totem #20867 + White-tipped Spiroc Feather #20958 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Fenalla_Moonshadow.lua#L35) young, done • SummonItem Spiroc Banisher Focus #14555 • AddEXP 100000 • depop |
| event\_trade · 37 | Cloak of Leaves #2322 | SummonItem Spiroc Banisher Focus #14555 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00319

**Frederic Calermin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua)

NPC candidates 71088

**Inputs** · hail / test my powers \| test your powers / clarification / empowerment / gesticulation / shielding

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L8) Magus, Frederic, welcome, powers, test, wish · greeting, question |
| event\_say · 9 | e.message:findi("test my powers") or e.message:findi("test your powers") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L10) Clarification, Empowerment, Gesticulation, Shielding, challenges, choose, offer, three, waste |
| event\_say · 11 | e.message:findi("clarification") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L12) Clarification, Proceed, Crimson, Tessera, Ethereal, Sapphire, Feathered, Cape, Bracelet, abilities, return, reward, upward, prove · request, gratitude |
| event\_say · 13 | e.message:findi("empowerment") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L14) Empowerment, Proceed, Iron, Disc, Gem, Ceramic, Mask, abilities, return, reward, upward, prove · request, gratitude |
| event\_say · 15 | e.message:findi("gesticulation") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L16) Gesticulation, Proceed, Efreeti, Magi, Staff, Sweet, Nectar, Sphinx, Crown, Hazy, Opal, Magister, abilities, return · request, gratitude |
| event\_say · 17 | e.message:findi("shielding") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L18) Shielding, Proceed, Hyaline, Globe, Ivory, Pendant, Golden, Coffer, Gold, White, abilities, return, reward, upward · request, gratitude, trade |
| event\_trade · 24 | Crimson Tessera #20931 + Ethereal Sapphire #20754 + Feathered Cape #20755 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L27) reward · request, gratitude • SummonItem Bracelet of Clarification #1274 • AddEXP 100000 • depop |
| event\_trade · 29 | Iron Disc #20937 + Gem of Empowerment #20756 + Ceramic Mask #20757 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L32) reward · request, gratitude • SummonItem Mask of Empowerment #2707 • AddEXP 100000 • depop |
| event\_trade · 34 | Efreeti Magi Staff #20870 + Sweet Nectar #20966 + Sphinx Crown #20871 + Hazy Opal #20872 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L37) reward · request, gratitude • SummonItem Staff of the Magister #11650 • AddEXP 100000 • depop |
| event\_trade · 39 | Hyaline Globe #20944 + Ivory Pendant #20758 + Golden Coffer #20759 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Frederic_Calermin.lua#L42) reward · request, gratitude • SummonItem Gold White Pendant #14557 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00320

**Gina McStargan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua)

NPC candidates 71087

**Inputs** · hail / might / health / sight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua#L14) Which, health, sight, tests, test · greeting, question · variable |
| event\_say · 15 | e.message:findi("might") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua#L16) Auburn, Tessera, Drake, Fang, Leather, Chord, reward, test · request, directions, gratitude |
| event\_say · 17 | e.message:findi("health") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua#L18) Platinum, Disc, Ethereal, Amber, Shimmering, Ceremonial, Belt, challenge, difficult, finally, health, return · request, directions, gratitude, trade |
| event\_say · 19 | e.message:findi("sight") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua#L20) Phosphoric, Globe, Sphinx, Hide, Light, Damask, Mantle, reward, sight, same, test, wish · request, gratitude, question |
| event\_trade · 26 | Auburn Tessera #20934 + Drake Fang #20834 + Leather Cord #20835 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua#L29) Excellent, reward · request, gratitude • SummonItem Amulet of the Fang #27726 • AddEXP 100000 • depop |
| event\_trade · 31 | Platinum Disc #20940 + Ethereal Amber #20836 + Shimmering Amber #20837 + Ceremonial Belt #20838 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua#L34) Excellent, reward · request, gratitude • SummonItem Bracelet of the Spirits #27727 • AddEXP 100000 • depop |
| event\_trade · 36 | Phosphoric Globe #20947 + Sphinx Hide #20839 + Light Damask Mantle #20840 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gina_McStargan.lua#L39) Excellent, reward · request, gratitude • SummonItem Fairy-Hide Mantle #27728 • AddEXP 100000 • depop |
| event\_trade · 41 | Drake Fang Amulet #14566 | SummonItem Amulet of the Fang #27726 |
| event\_trade · 43 | Elder Shaman's Ceremonial Bracelet #2713 | SummonItem Bracelet of the Spirits #27727 |
| event\_trade · 45 | Sphinx-Hide Mantle #2712 | SummonItem Fairy-Hide Mantle #27728 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00321

**Gkzzallk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gkzzallk.lua)

NPC candidates 71073

**Inputs** · hail / tea

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gkzzallk.lua#L6) care · greeting, question |
| event\_say · 7 | e.message:findi("tea") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gkzzallk.lua#L8) bringing, fairies, soon |
| event\_trade · 13 | Tome of Instruction #18087 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gkzzallk.lua#L14) Gkzzallk, backward, shifting, shimmers, silenced, finally • SummonItem Gkzzallk in a Box #20652 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00322

**Gordon Treecaller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua)

NPC candidates 71090

**Inputs** · trade / hail / element of thunder / blade / art of ranged attack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("trade") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L8) Yannikil, embarrassment, searching, perform, replace, called |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L12) \[trade\] · disturbance, necessary, decently, element, thunder · greeting, conflict, question · variable |
| event\_say · 13 | e.message:findi("element of thunder") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L14) Thunder, statuette, greatest, powerful, properly, earring · request, trade |
| event\_say · 15 | e.message:findi("blade") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L16) Retrieve, brambles, complete, careful, circlet, efreeti · warning |
| event\_say · 17 | e.message:findi("art of ranged attack") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L18) Norrath, Efreeti, shimmering, thickened, powerful, realize, nectar · request |
| event\_trade · 24 | Djinni Statuette #20955 + Spiroc Thunder Totem #20856 + White Gold Earring #20857 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L27) reward · request, gratitude • SummonItem Thunderforged Earring #14568 • AddEXP 100000 • depop |
| event\_trade · 29 | Bitter Honey #20859 + Circlet of Brambles #20860 + Efreeti Long Sword #20858 + Emerald Spiroc Feather #20962 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L32) reward · request, gratitude • SummonItem Arydryidriyorn #27732 • AddEXP 100000 • depop |
| event\_trade · 34 | Efreeti War Bow #20861 + Thickened Nectar #20969 + Sphinx Tallow #20862 + Shimmering Pearl #20863 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gordon_Treecaller.lua#L37) reward · request, gratitude • SummonItem Windstriker #11696 • AddEXP 100000 • depop |
| event\_trade · 39 | Yannikil #11697 | SummonItem Arydryidriyorn #27732 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 47 | e.timer == "depop" | stop\_timer "depop" • depop |

## I00323

**Gorgalosk** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gorgalosk.lua)

NPC candidates 71021

**Inputs** · hail / lunatic sent me / cursed markers / strange things

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gorgalosk.lua#L3) \[lunatic sent you\] · peaceful, lunatic, domain, unless, hope · greeting · variable |
| event\_say · 4 | e.message:findi("lunatic sent me") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gorgalosk.lua#L5) \[want these cursed markers\] · lunatic, markers, suppose, cursed, hold · question |
| event\_say · 6 | e.message:findi("cursed markers") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gorgalosk.lua#L7) \[strange things\] · lunatic, strange, afraid, cursed, things · request, standing |
| event\_say · 8 | e.message:findi("strange things") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gorgalosk.lua#L9) attack · conflict • attack player.Name |
| event\_death\_complete · - | — | set\_global "sirran", "3", 3, "M20" |
| event\_death\_complete · - | — | unique\_spawn Sirran\_the\_Lunatic · 71058, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00324

**Gragrot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua)

NPC candidates 71063

**Inputs** · hail / ready / bash / smash / slash

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L12) Knight, Shadows, already, mighty, skills, begin, deeds · greeting, question |
| event\_say · 13 | e.message:findi("ready") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L14) Bash, challenges, tested, offer, slash, smash · question |
| event\_say · 15 | e.message:findi("bash") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L16) Gragrot, Ebon, Tessera, Sphinx, Eye, Opal, Finely, Crafted, Amulet, bashin · request |
| event\_say · 17 | e.message:findi("smash") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L18) Gragrot, Smash, Copper, Disk, Small, Sapphire, Silvery, Ring, Crimson, Djinni, smashin, return, wants · request, trade |
| event\_say · 19 | e.message:findi("slash") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L20) Gragrot, Slashin, Diaphanous, Globe, Finely, Woven, Cloth, Belt, powerful, leather, pegasus, wonders, return · request |
| event\_trade · 26 | Ebon Tessera #20929 + Sphinx Eye Opal #20997 + Finely Crafted Amulet #20998 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L29) powerful · request • SummonItem Amulet of the Sphinx Eye #27705 • AddEXP 100000 • depop |
| event\_trade · 31 | Copper Disc #20936 + Small Sapphire #20999 + Silvery Ring #20700 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L34) powerful · request • SummonItem Crimson Ring of the Djinni #27706 • AddEXP 100000 • depop |
| event\_trade · 36 | Diaphanous Globe #20943 + Dried Leather #20701 + Finely Woven Cloth Belt #20702 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gragrot.lua#L39) powerful · request • SummonItem Pegasus-Hide Belt #2704 • AddEXP 100000 • depop |
| event\_trade · 41 | Sphinx Eye Amulet #14554 | SummonItem Amulet of the Sphinx Eye #27705 |
| event\_trade · 43 | Djinni Finger Ring #14553 | SummonItem Crimson Ring of the Djinni #27706 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00325

**Gregori Lightbringer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gregori_Lightbringer.lua)

NPC candidates 71089

**Inputs** · trade \| interested / hail / compassion / sacrifice / love

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("trade") or e.message:findi("interested") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gregori_Lightbringer.lua#L11) Senki, Zephywind, accomplished, interested, fitting, getting, reward · request, directions, gratitude |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gregori_Lightbringer.lua#L15) \[trade\] · Compassion, Sacrifice, Love, Choose, begin, heart, parts, three, trade · question |
| event\_say · 16 | e.message:findi("compassion") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gregori_Lightbringer.lua#L17) Compassion, Without, Efreeti, Truvinan, importance, zweihander, diamond, empathy, present · request, directions |
| event\_say · 18 | e.message:findi("sacrifice") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gregori_Lightbringer.lua#L19) Erudite, Sacrifice, Retrieve, sacrificed, statuette, griffon, breeze, spiroc |
| event\_say · 20 | e.message:findi("love") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gregori_Lightbringer.lua#L21) Love, Without, Prove, Thelvorn, ethereal, yourself, feather, worship, follow · request |
| event\_trade · 28 | Efreeti Zweihander #20725 + Dulcet Nectar #20964 + Golden Hilt #20726 + Large Sky Diamond #20727 | SummonItem Truvinan #11682 • AddEXP 100000 • depop |
| event\_trade · 32 | Griffon Statuette #20950 + Spiroc Peace Totem #20721 + Bixie Sword Blade #20722 | SummonItem Aldryn, Blade of the Ocean #27708 • AddEXP 100000 • depop |
| event\_trade · 36 | Dark Spiroc Feather #20957 + Ethereal Topaz #20723 + Sphinx Claw #20724 | SummonItem Thelvorn, Blade of Light #27709 • AddEXP 100000 • depop |
| event\_trade · 40 | Zephyrwind #11681 | SummonItem Thelvorn, Blade of Light #27709 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 49 | e.timer == "depop" | stop\_timer "depop" • depop |

## I00326

**Gwan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gwan.lua)

NPC candidates 71069

**Inputs** · hail / prepared \| Monk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gwan.lua#L5) ignores |
| event\_say · 6 | (e.message:findi("prepared")) and (player:Class() == "Monk") | attack player.Name |
| event\_spawn · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gwan.lua#L12) \[prepared\] · prepared, ready |
| event\_death\_complete · - | — | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gwan.lua#L16) frustrated, breath, gasps, last, lets |
| event\_death\_complete · - | — | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Gwan.lua#L17) Trunt, Prepare, yourself |

## I00327

**Holwin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Holwin.lua)

NPC candidates 71046

**Inputs** · Hail / tranquility and enlightenment \| Monk / wu \| Monk / ton po \| Monk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Holwin.lua#L3) Peace, enlightenment, tranquility, complete, yourself, further · question · variable |
| event\_say · 4 | (e.message:findi("tranquility and enlightenment")) and (player:Class() == "Monk") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Holwin.lua#L5) Choose, Ton, path |
| event\_say · 6 | (e.message:findi("wu")) and (player:Class() == "Monk") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Holwin.lua#L7) summon • spawn2 Wu\_the\_Enlightened · 71097, 0, 0, 660.0, 1332.3, -766.9, 379.8 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("ton po")) and (player:Class() == "Monk") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Holwin.lua#L11) summon • spawn2 Ton\_Po · 71096, 0, 0, 660.0, 1315.0, -766.9, 379.8 • depop\_with\_timer |

## I00328

**Inte Akera** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua)

NPC candidates 71091

**Inputs** · hail / toil / blessing / prove myself / nobility / sacrifice / accomplish / failed / miragul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L11) Inte, Akera, Plane, Sky, Norrath's, retreated, visiting, retired, toiling, merely · greeting, question · variable |
| event\_say · 12 | e.message:findi("toil") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L13) Long, Prexus, Norrath, accomplished, occasionally, everything, treasures, blessing · directions, standing |
| event\_say · 14 | e.message:findi("blessing") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L15) blessings, qualities, blessing, paladin, seeking |
| event\_say · 16 | e.message:findi("prove myself") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L17) Hand, understand, important, qualities, sacrifice, blessing · request |
| event\_say · 18 | e.message:findi("nobility") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L19) wondering, nobility, yourself, burning, measure · request |
| event\_say · 20 | e.message:findi("sacrifice") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L21) Sacrifice, devotion, paladins, strive, undead, unholy |
| event\_say · 22 | e.message:findi("accomplish") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L23) accomplished, destitue, kingdoms, failed, helped |
| event\_say · 24 | e.message:findi("failed") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L25) Miragul, necromancer, restoring, wretched, forever, justice · hunt |
| event\_say · 26 | e.message:findi("miragul") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L27) Miragul, blessings, bequeath, succeed, friend, return · request, question |
| event\_trade · 33>34 | player:GetFaction(NPC) \<= 2 → SoulFire #5504 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L37) blessing, chosen, friend, wisely, token · request • SummonItem Inte's First Blessing #18033 • AddEXP 100000 |
| event\_trade · 33>38 | player:GetFaction(NPC) \<= 2 → Ghoulbane #5403 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L41) blessing, chosen, friend, wisely, token · request • SummonItem Inte's Second Blessing #18034 • AddEXP 100000 |
| event\_trade · 33>42 | player:GetFaction(NPC) \<= 2 → Inte's First Blessing #18033 + Inte's Second Blessing #18034 + Miragul's Head #19073 + Miragul's Robe #1254 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Inte_Akera.lua#L45) Long, Fiery, Avenger, impossible, awaited, deepest, respect, thought · request, gratitude • SummonItem Fiery Avenger #11050 • AddEXP 1000000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00329

**Josin Faithbringer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Josin_Faithbringer.lua)

NPC candidates 71052

**Inputs** · Hail / test of faith \| Cleric / Alan \| Cleric / Deric \| Cleric

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Josin_Faithbringer.lua#L3) begin, faith, ready, test · greeting, question · variable |
| event\_say · 4 | (e.message:findi("test of faith")) and (player:Class() == "Cleric") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Josin_Faithbringer.lua#L5) Choose, Alan, Deric, faith |
| event\_say · 6 | (e.message:findi("Alan")) and (player:Class() == "Cleric") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Josin_Faithbringer.lua#L7) summon • spawn2 Alan\_Harten · 71080, 0, 0, 660.7, 1361.6, -766.9, 386.4 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Deric")) and (player:Class() == "Cleric") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Josin_Faithbringer.lua#L11) summon • spawn2 Deric\_Lennox · 71083, 0, 0, 660.7, 1338.0, -766.9, 386.4 • depop\_with\_timer |

## I00330

**Jzil GSix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua)

NPC candidates 71074

**Inputs** · trade / hail / flight / power / mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 9 | e.message:findi("trade") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L10) Rotted, Griffon, Hide, Wrist, Guard, griffon-hide, searching, creating, mastered, replace |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L14) \[trade\] · Shall, administer, flight, reward, tested, things · gratitude, question |
| event\_say · 15 | e.message:findi("flight") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L16) Verdant, Tessera, Ebon, Shard, Griffons, Beak, darkness, rewards, flight, return, guide · request, question |
| event\_say · 17 | e.message:findi("power") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L18) Prove, feathers, yourself, silver, spiroc, worthy · request, trade, standing |
| event\_say · 19 | e.message:findi("mind") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L20) Rogous, Globe, Djinni, Blood, Fine, Cloth, Raiments, deserve, return, reward, place, mind · request, gratitude, conflict |
| event\_trade · 26 | Verdant Tessera #20932 + Ebon Shard #20780 + Griffon's Beak #20781 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L29) leave · request, standing • SummonItem Bloody Griffon-Hide Wrist Guard #27712 • AddEXP 1000000 • stop\_timer "depop" • depop |
| event\_trade · 32 | Silver Disc #20938 + Spiroc Feathers #20782 + Black Silk Cape #20783 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L35) leave · request, standing • SummonItem Cloak of Spiroc Feathers #1278 • AddEXP 1000000 • stop\_timer "depop" • depop |
| event\_trade · 38 | Rugous Globe #20945 + Djinni Blood #20784 + Fine Cloth Raiment #20785 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Jzil_GSix.lua#L41) leave · request, standing • SummonItem Bloodsoaked Raiment #1279 • AddEXP 1000000 • stop\_timer "depop" • depop |
| event\_trade · 44 | Rotted Griffon-Hide Wrist Guard #2709 | SummonItem Bloody Griffon-Hide Wrist Guard #27712 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 52 | e.timer == "depop" | stop\_timer "depop" • depop |

## I00331

**Keeper of Souls** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Keeper_of_Souls.lua)

NPC candidates 71075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "summit", 1800000 |
| event\_timer · 8 | e.timer == "summit" | stop\_timer "summit" • depop |
| event\_death\_complete · - | — | set\_global "sirran", "4", 3, "M20" |
| event\_death\_complete · - | — | unique\_spawn Sirran\_the\_Lunatic · 71058, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00332

**Kendrick** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua)

NPC candidates 71068

**Inputs** · hail / thievery / silence / trickery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua#L8) Thievery, Silence, Trickery, begin, waste, test, wish · question |
| event\_say · 9 | e.message:findi("thievery") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua#L10) Thievery, Travel, Ivory, Tessera, invigoration, absolute, complete, beyond, choker · request, directions |
| event\_say · 11 | e.message:findi("silence") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua#L12) Silence, Proceed, Griffon, Wing, Spauldors, pearlescent, complete, feather, deadly, spiroc · request |
| event\_say · 13 | e.message:findi("trickery") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua#L14) Trickery, Fizzlethorpe, Adventure, Renards, Belt, Quickness, sphinxian, complete, blesses, circlet, cracked · request |
| event\_trade · 20 | Ivory Tessera #20928 + Gem of Invigoration #20984 + Inlaid Choker #20985 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua#L23) Excellent, Fizzlethorpe, blesses, gift • SummonItem Wispy Choker of Vigor #14552 • AddEXP 100000 • depop |
| event\_trade · 26 | Spiroc Sky Totem #20989 + Pearlescent Globe #20942 + Black Griffon Feather #20988 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua#L29) Excellent, Fizzlethorpe, blesses, gift • SummonItem Griffon Wing Spauldors #2703 • AddEXP 100000 • depop |
| event\_trade · 32 | Mottled Spiroc Feather #20956 + Cracked Leather Belt #20992 + Sphinxian Circlet #20993 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kendrick.lua#L35) Excellent, Fizzlethorpe, blesses, gift • SummonItem Renard's Belt of Quickness #11676 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00333

**Key Master** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Key_Master.lua)

NPC candidates 71056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 10>12 | e.signal == 1 → counter == 10 | spawn2 Protector\_of\_Sky · 71059, 0, 0, -602.2, -254.4, -333.5, 403 |
| event\_signal · 16 | e.signal == 2 and qglobals\["keeper"\] == nil | set\_global "keeper", "1", 3, "H2" • set\_timer "87", math.random(1500000) + 3600000 |
| event\_say · 25 | e.message:findi("hail") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Key_Master.lua#L26) Plane, Sky, Heh, traveller, islands, prices, brave, best · greeting, trade |
| event\_timer · 31 | e.timer == "87" | spawn2 Keeper\_of\_Souls · 71075, 0, 0, -996.3, 910.5, 192.3, 36 • stop\_timer "87" |

## I00334

**Kihun Solstin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kihun_Solstin.lua)

NPC candidates 71055

**Inputs** · hail / i seek the element of wind / see the master

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kihun_Solstin.lua#L4) Kihun, Solstin, Master, Wind, Element, Air, Elements, Fire, Water, Earth, Knowing, unfettered, comprised, restrain · directions, question |
| event\_say · 5 | e.message:findi("i seek the element of wind") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kihun_Solstin.lua#L6) Sky, Crown, Elemental, Mastery, Binder, Pegusus, Element, Wind, fashioned, feathers, wondrous, return, search · request, directions |
| event\_say · 7 | e.message:findi("see the master") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kihun_Solstin.lua#L8) See source • spawn2 #Master\_of\_Elements · 71040, 0, 0, 604.5, 1346.3, -766, 0 |
| event\_trade · 15 | Crown of Elemental Mastery #20764 + Elemental Binder #28043 + Pegasus Feather Cloak #2463 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Kihun_Solstin.lua#L16) Elements, Master, completed, obtained, waiting, lesser, speak • SummonItem Element of Wind #28033 • AddEXP 5000 • spawn2 #Master\_of\_Elements · 71040, 0, 0, 604.5, 1346.3, -766, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00335

**Lelulean** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua)

NPC candidates 71104

**Inputs** · hail / illusion / metamorphism / deception

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua#L9) \[Illusion / Metamorphism / Deception\] · Illusion, Metamorphism, Deception, choose, tests, three, waste |
| event\_say · 10 | e.message:findi("illusion") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua#L11) Illusion, Proceed, Crimson, Tessera, Darkstone, Emerald, Finely, Woven, Gold, Cord, Sphinx, Hair, abilities, return · request, gratitude, trade |
| event\_say · 12 | e.message:findi("metamorphism") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua#L13) Metamorphism, Proceed, Silver, Disk, Bluish, Stone, Light, Cloth, Mantle, Wind, Walker's, abilities, return, reward · request, gratitude, trade |
| event\_say · 14 | e.message:findi("deception") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua#L15) Deception, Proceed, Rugous, Globe, Sky, Pearl, Silken, Mask, Ivory, abilities, return, reward, upward, prove · request, gratitude |
| event\_trade · 21 | Crimson Tessera #20931 + Darkstone Emerald #20767 + Finely Woven Cloth Cord #20768 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua#L24) Excellent, work • SummonItem Sphinx Hair Cord #1277 • AddEXP 100000 • depop |
| event\_trade · 26 | Bluish Stone #20769 + Light Cloth Mantle #20770 + Silver Disc #20938 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua#L29) Excellent, work • SummonItem Wind Walker's Mantle #1276 • AddEXP 100000 • depop |
| event\_trade · 31 | Rugous Globe #20945 + Silken Mask #20772 + Sky Pearl #20771 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Lelulean.lua#L34) Excellent, work • SummonItem Ivory Mask #1275 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00336

**Magus Frinon** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Magus_Frinon.lua)

NPC candidates 71050

**Inputs** · Hail / magician / Frederic \| Magician / Roanis \| Magician

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Magus_Frinon.lua#L3) abilities, magician, test · greeting, question · variable |
| event\_say · 4 | e.message:findi("magician") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Magus_Frinon.lua#L5) Choose, Frederic, Roanis, tester |
| event\_say · 6 | (e.message:findi("Frederic")) and (player:Class() == "Magician") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Magus_Frinon.lua#L7) summon • spawn2 Frederic\_Calermin · 71088, 0, 0, 614.5, 1304.1, -766.9, 510 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Roanis")) and (player:Class() == "Magician") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Magus_Frinon.lua#L11) summon • spawn2 Roanis\_Elindar · 71094, 0, 0, 614.5, 1304.1, -766.9, 510 • depop\_with\_timer |

## I00258

**Master of Elements** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/%2523Master_of_Elements.lua)

NPC candidates 71040

**Inputs** · hail / i am the one

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 180000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/%2523Master_of_Elements.lua#L8) Master, Elements, Forgive, unaccustomed, speaking, mortal, tongue · question |
| event\_say · 9 | e.message:findi("i am the one") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/%2523Master_of_Elements.lua#L10) Trilith, Magi'kot, Coming, Orb, Mastery, Elements, believed, gathered, balance, control, moments · request |
| event\_trade · 16 | Element of Earth #28032 + Element of Fire #28009 + Element of Water #28006 + Element of Wind #28033 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/%2523Master_of_Elements.lua#L17) Magi'kot, Orb, Mastery, contained, transcend, balanced, powerful, ultimate · gratitude, standing · variable • SummonItem Spell: Summon Orb #19436 • depop • stop\_timer "depop" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |
| event\_timer · - | — | stop\_timer "depop" |

## I00337

**Medicine Man Veetra** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Medicine_Man_Veetra.lua)

NPC candidates 71044

**Inputs** · Hail / much experience / Gina MacStargan \| Shaman / Ooga \| Shaman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Medicine_Man_Veetra.lua#L3) \[much experience\] · experience, shaman · question · variable |
| event\_say · 4 | e.message:findi("much experience") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Medicine_Man_Veetra.lua#L5) Gina, Ooga, Simply, accomplishment, macstargan, medicine, welcome, shaman · greeting |
| event\_say · 6 | (e.message:findi("Gina MacStargan")) and (player:Class() == "Shaman") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Medicine_Man_Veetra.lua#L7) summon • spawn2 Gina\_McStargan · 71087, 0, 0, 631.9, 1401.9, -766.9, 259.6 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Ooga")) and (player:Class() == "Shaman") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Medicine_Man_Veetra.lua#L11) summon • spawn2 Ooga · 71093, 0, 0, 653.4, 1399.0, -766.9, 259.6 • depop\_with\_timer |

## I00338

**Neasin Leornic** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua)

NPC candidates 71092

**Inputs** · hail / test my powers / concentration / focus / meditation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L8) Neasin, apprentice, welcome, powers, test, wish · greeting, question |
| event\_say · 9 | e.message:findi("test my powers") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L10) concentration, meditation, begin, focus, waste · question |
| event\_say · 11 | e.message:findi("concentration") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L12) Concentration, Proceed, Azure, Tessera, Augmentors, Gem, Grey, Damask, Cloak, Mask, concentrate, ability, return, reward · request, gratitude |
| event\_say · 13 | e.message:findi("focus") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L14) Focus, Travel, Iron, Disc, Ethereal, Opal, Woven, Skull, Cap, Kabors, residents, ability, reward, among · request, directions, gratitude |
| event\_say · 15 | e.message:findi("meditation") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L16) Meditation, Fly, Hyaline, Globe, Sky, Topaz, High, Quality, Raiment, Thunder, successful, return, reward, above · request, gratitude |
| event\_trade · 22 | Azure Tessera #20930 + Augmentor's Gem #20741 + Grey Damask Cloak #20742 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L25) reward · request, gratitude • SummonItem Augmentor's Mask #1272 • AddEXP 100000 • depop |
| event\_trade · 28 | Iron Disc #20937 + Ethereal Opal #20743 + Woven Skull Cap #20744 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L31) reward · request, gratitude • SummonItem Al\`Kabor's Cap of Binding #1271 • AddEXP 100000 • depop |
| event\_trade · 34 | Hyaline Globe #20944 + Sky Topaz #20745 + High Quality Raiment #20746 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Neasin_Leornic.lua#L37) reward · request, gratitude • SummonItem Raiment of Thunder #1273 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00339

**Noble Dojorn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Noble_Dojorn.lua)

NPC candidates 71057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Overseer\_of\_Air · 71034, 0, 0, -540.6, 767.1, 174.1, 130 |

## I00340

**Ogog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua)

NPC candidates 71064

**Inputs** · hail / ready / think / smash / bash

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L11) Ogog, smarter, ready, smart · question |
| event\_say · 12 | e.message:findi("ready") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L13) Ogog, things, smash, bash, hard, test · question · variable |
| event\_say · 14 | e.message:findi("think") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L15) Ogog, efreeti, pegasus, spiroc, statue, tablet · request |
| event\_say · 16 | e.message:findi("smash") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L17) Ogog, Djinni, War, Blade, virulent, feather, mottled, warrior, poison |
| event\_say · 18 | e.message:findi("bash") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L19) Ogog, ethereal, bottled, efreeti, emerald, basher |
| event\_trade · 25 | Efreeti Battle Axe #20983 + Honeyed Nectar #20963 + Bottled Djinni #20981 + Ethereal Emerald #20982 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L28) Yuz • SummonItem Fangol #11675 • AddEXP 100000 • depop |
| event\_trade · 30 | Djinni War Blade #20980 + Virulent Poison #20979 + Mottled Spiroc Feather #20956 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L33) Yuz • SummonItem Dagas #11674 • AddEXP 100000 • depop |
| event\_trade · 35 | Efreeti Belt #20976 + Pegasus Statuette #20949 + Spiroc Wind Totem #20977 + Wind Tablet #20978 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ogog.lua#L38) Yuz • SummonItem Belt of the Four Winds #11673 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00341

**Ooga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua)

NPC candidates 71093

**Inputs** · hail / shrink / snake / witch doctor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua#L8) Euh, Ooga, doctor, shaman, shrink, snake, tests · question |
| event\_say · 9 | e.message:findi("shrink") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua#L10) Ohh, Dat, Efreeti, War, Club, Djinni, Statuette, Corrosive, Venom, Wooden, Bands, Ooga, Yuz, hard · request |
| event\_say · 11 | e.message:findi("snake") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua#L12) Mmm, Emerald, Spiroc, Feather, Bixie, Essence, Spiritualists, Ring, Yuz, alive, snake, stuff · request |
| event\_say · 13 | e.message:findi("witch doctor") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua#L14) Efreeti, War, Maul, Thickened, Nectar, Fire, Sky, Ruby, Symbol, Veeshan, Yuz, trouble, prize, easy |
| event\_trade · 20 | Efreeti War Club #20845 + Djinni Statuette #20955 + Corrosive Venom #20842 + Wooden Bands #20841 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua#L23) See source • SummonItem Warhammer of the Wind #27729 • AddEXP 100000 • depop |
| event\_trade · 26 | Emerald Spiroc Feather #20962 + Bixie Essence #20843 + Spiritualist\`s Ring #20844 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua#L29) See source • SummonItem Vermilion Sky Ring #27730 • AddEXP 100000 • depop |
| event\_trade · 32 | Efreeti War Maul #20846 + Thickened Nectar #20969 + Fire Sky Ruby #20848 + Symbol of Veeshan #20847 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ooga.lua#L35) See source • SummonItem Garduk #11694 • AddEXP 100000 • depop |
| event\_trade · 37 | Crimson Ring of Desinence #11695 | SummonItem Vermilion Sky Ring #27730 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00342

**Overseer of Air** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Overseer_of_Air.lua)

NPC candidates 71034

**Inputs** · hail / matters / information

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Overseer_of_Air.lua#L3) addressed, challenge, awakened, business, address |
| event\_say · 4 | e.message:findi("matters") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Overseer_of_Air.lua#L5) information, oversleeps, halfling, believe, showing |
| event\_say · 6 | e.message:findi("information") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Overseer_of_Air.lua#L7) Plane, Sky, substantially, forewarned, harvesters, creatures, carriers |
| event\_death\_complete · - | — | spawn2 the\_Hand\_of\_Veeshan · 71060, 48, 0, -1462.2, -270.1, 1250.9, 125.8 |

## I00373

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/player.lua)

See the source for control flow or shared behavior.

## I00343

**Protector of Sky** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Protector_of_Sky.lua)

NPC candidates 71059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | set\_global "sirran", "2", 3, "M20" |
| event\_death\_complete · - | — | unique\_spawn Sirran\_the\_Lunatic · 71058, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00344

**Ranger Spirit** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ranger_Spirit.lua)

NPC candidates 71054

**Inputs** · Hail / servant of the pine \| Ranger / Relinin Skyrunner \| Ranger / Gordon Treecaller \| Ranger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ranger_Spirit.lua#L3) Pine, servant, true · greeting, question · variable |
| event\_say · 4 | e.message:findi("servant of the pine") and player:Class() == "Ranger" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ranger_Spirit.lua#L5) Relinin, Skyrunner, Gordon, Treecaller, potential, perform, choose, friend, order |
| event\_say · 6 | e.message:findi("Relinin Skyrunner") and player:Class() == "Ranger" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ranger_Spirit.lua#L7) summon • spawn2 Relinin\_Skyrunner · 71095, 0, 0, 617.1, 1399.5, -766.9, 258.8 • depop\_with\_timer |
| event\_say · 10 | e.message:findi("Gordon Treecaller") and player:Class() == "Ranger" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ranger_Spirit.lua#L11) summon • spawn2 Gordon\_Treecaller · 71090, 0, 0, 592.8, 1400.1, -766.9, 258.8 • depop\_with\_timer |

## I00345

**Rayne** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua)

NPC candidates 71061

**Inputs** · trade / hail / deception / stealth / cunning

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 11 | e.message:findi("trade") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L12) Bartering, Sometimes, Transparent, Mask, Bracer, Protection, Ebonsting, different, important, consider, another, finding · directions |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L16) \[trade\] · Deception, Stealth, Cunning, begin, trade, waste, test, wish · question |
| event\_say · 17 | e.message:findi("deception") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L18) Deception, Proceed, Thornstinger, lightning, bloodsky, sapphire, honeyed, stinger · request |
| event\_say · 19 | e.message:findi("stealth") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L20) Stealth, Travel, Pegasus, Statuette, Prismatic, Sphere, Fine, Wool, Cloak, Scintillating, Bracer, Protection, residents, return · request, directions |
| event\_say · 21 | e.message:findi("cunning") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L22) Cunning, Plan, Crystal, Mask, complete, jester's, succeed, bronze, return · request |
| event\_trade · 28 | Honeyed Nectar #20963 + Bixie Stinger #20994 + Lightning Rod #20995 + Bloodsky Sapphire #20996 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L31) Here's, reward · gratitude • SummonItem Thornstinger #27704 • AddEXP 100000 • depop |
| event\_trade · 33 | Pegasus Statuette #20949 + Prismatic Sphere #20990 + Fine Wool Cloak #20991 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L36) Here's, reward · gratitude • SummonItem Scintillating Bracer of Protection #2701 • AddEXP 100000 • depop |
| event\_trade · 38 | Bronze Disc #20935 + Jester's Mask #20987 + Red Face Paint #20986 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Rayne.lua#L41) Here's, reward · gratitude • SummonItem Crystal Mask #27702 • AddEXP 100000 • depop |
| event\_trade · 43 | Transparent Mask #2702 | SummonItem Crystal Mask #27702 |
| event\_trade · 46 | Ebonsting #11677 | SummonItem Thornstinger #27704 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 54 | e.timer == "depop" | stop\_timer "depop" • depop |

## I00346

**Relinin Skyrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua)

NPC candidates 71095

**Inputs** · trade / hail / body / defense / element of earth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("trade") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L11) Spiroc, Healer's, Cloak, interested, currently, trading, better, trade |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L15) \[trade\] · summoned, defense, element, assume, reason · greeting, question · variable |
| event\_say · 17 | e.message:findi("body") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L18) components, griffon, tessera, ysgaril, auburn · request |
| event\_say · 20 | e.message:findi("defense") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L21) Defense, yourself, mithril, spirits, spiroc, tongue · request, standing |
| event\_say · 23 | e.message:findi("element of earth") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L24) Elemental, Retrieve, controlled, elements, gridelin, adeptly, element · question |
| event\_trade · 30 | Auburn Tessera #20934 + Griffon Talon #20850 + Ysgaril Root #20849 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L33) ranger, work • SummonItem Griffon Talon Necklace #14567 • AddEXP 100000 • depop |
| event\_trade · 35 | Fine Velvet Cloak #20853 + Harpy Tongue #20852 + Mithril Disc #20851 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L38) ranger, work • SummonItem Dark Cloak of the Sky #27731 • AddEXP 100000 • depop |
| event\_trade · 40 | Dragon-hide Mantle #20854 + Gridelin Globe #20948 + Spiroc Earth totem #20855 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Relinin_Skyrunner.lua#L43) ranger, work • SummonItem Earthshaker's Mantle #2714 • AddEXP 100000 • depop |
| event\_trade · 45 | Spiroc Healer's Cloak #2715 | SummonItem Dark Cloak of the Sky #27731 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 53 | e.timer == "depop" | stop\_timer "depop" • depop |

## I00347

**Roanis Elindar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua)

NPC candidates 71094

**Inputs** · hail / summoning / interpretation / displacement

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua#L8) Summoning, Interpretation, Displacement, challenges, choose, offer, three, waste |
| event\_say · 9 | e.message:findi("summoning") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua#L10) Summoning, Proceed, Harpy, Statuette, Finely, Woven, Cloth, Amice, Large, Diamond, Drake, Hide, abilities, return · request, gratitude |
| event\_say · 11 | e.message:findi("interpretation") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua#L12) Interpretation, Proceed, Carmine, Spiroc, Feather, Blood, Sky, Amethyst, Golden, Efreeti, Ring, Duennan, Shielding, abilities · request, gratitude, conflict |
| event\_say · 13 | e.message:findi("displacement") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua#L14) Displacement, Proceed, Sweet, Nectar, Crown, Elemental, Mastery, Large, Opal, Djinni's, Stave, Staff, abilities, return · request, gratitude |
| event\_trade · 20 | Harpy Statuette #20952 + Finely Woven Cloth Amice #20760 + Large Diamond #20761 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua#L23) request • SummonItem Drake-Hide Amice #2708 • AddEXP 100000 • depop |
| event\_trade · 25 | Carmine Spiroc Feather #20959 + Blood Sky Amethyst #20762 + Golden Efreeti Ring #20763 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua#L28) request • SummonItem Duennan Shielding Ring #11687 • AddEXP 100000 • depop |
| event\_trade · 30 | Sweet Nectar #20966 + Crown of Elemental Mastery #20764 + Large Opal #20766 + Djinni Stave #20765 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Roanis_Elindar.lua#L33) request • SummonItem Staff of Elemental Mastery: Air #11568 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00348

**Sarkis Ebonblade** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sarkis_Ebonblade.lua)

NPC candidates 71048

**Inputs** · Hail / dark powers of skill / Gragrot / Tynicon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sarkis_Ebonblade.lua#L3) casting, powers, skill, spell, dark · greeting, question · variable |
| event\_say · 4 | e.message:findi("dark powers of skill") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sarkis_Ebonblade.lua#L5) Gragrot, Tynicon, Choose, either, tested |
| event\_say · 6 | (e.message:findi("Gragrot")) and (player.Class == 5) | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sarkis_Ebonblade.lua#L7) summon • spawn2 Gragrot · 71063, 0, 0, 563.3, 1351.9, -766.9, 126.8 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Tynicon")) and (player.Class == 5) | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sarkis_Ebonblade.lua#L11) summon • spawn2 Tynicon\_DLin · 71098, 0, 0, 563.3, 1351.9, -766.9, 126.8 • depop\_with\_timer |

## I00349

**Sirran the Lunatic** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua)

NPC candidates 71058

**Inputs** · hail / citanul eht narris, liah \| sirran \| 6 / llaw eht htiw eno I ma \| Am I one with the wall \| sirran \| 6 / traverse this plane \| sirran \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "bye", 1200000 |
| event\_say · 9>10 | e.message:findi("hail") → qglobals\["sirran"\] == "1" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L11) Ehem, Sirran, Plane, Sky, Killed, Hah, traverse, fairies, listen, wish · greeting, standing, question |
| event\_say · 9>12 | e.message:findi("hail") → qglobals\["sirran"\] == "2" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L13) \[vain\] · Swords, Spin, Unlucky, thought, crazy, vain |
| event\_say · 9>14 | e.message:findi("hail") → qglobals\["sirran"\] == "3" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L15) Die, Can't, Bah, anything, already, cloak, cold, type · request, conflict • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L16) \[Teleport\] · Always, Used, Teleport, Haha, nothing, gave, kill · request, hunt, standing, question |
| event\_say · 9>17 | e.message:findi("hail") → qglobals\["sirran"\] == "4" | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L18) \[Icky Bicky Barket\] · Bah, Icky, Bicky, Barket, Aye, teleporters, thinking, best · question |
| event\_say · 9>19 | e.message:findi("hail") → qglobals\["sirran"\] == "5" | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L20) Children, deputies, trinkets, almost, forgot, death · request, conflict |
| event\_say · 9>21 | e.message:findi("hail") → qglobals\["sirran"\] == "7" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L22) Nyah, Sniff, Veeshan, welling, father, death, proud, tears · request, conflict |
| event\_say · 24 | e.message:findi("citanul eht narris, liah") and qglobals\["sirran"\] == "6" | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L25) Lortap, Narris, Flesym, Sgniteerg, ecudortni, lahsram, taerg, wolla, llaw |
| event\_say · 26 | (e.message:findi("llaw eht htiw eno I ma") or e.message:findi("Am I one with the wall")) and qglobals\["sirran"\] == "6" | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L27) Kcul, Ouy, retsis, erips, ydaer, doog, sdik |
| event\_say · 26>28 | (e.message:findi("llaw eht htiw eno I ma") or e.message:findi("Am I one with the wall")) and qglobals\["sirran"\] == "6" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(71076) | spawn2 #Sister\_of\_the\_Spire · 71076, 0, 0, -929, -1035, 1093, 128 |
| event\_say · 31 | e.message:findi("traverse this plane") and qglobals\["sirran"\] == "1" | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L32) Ahah, Wise, Hrm, Don't, Fairies, Hand, Haha, swords, lucky, stole, treat, wings · request, question |
| event\_trade · 38 | Miniature Sword #20920 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L39) \[hassle\] · Use, Hold, Guide, Hah, platforms, hassle, runed, touch, hand • SummonItem Key of Swords #20911 |
| event\_trade · 41 | Lost Rabbit's Foot #20921 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L42) \[hassle\] · Use, Hold, Guide, Hah, platforms, hassle, runed, touch, hand • SummonItem Key of the Misplaced #20912 |
| event\_trade · 44 | Broken Mirror #20922 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L45) \[done\] · Prod, Stuck, Haha, crazy, done, fast, keep, kids • SummonItem Key of Misfortune #20913 |
| event\_trade · 47 | Animal Figurine #20923 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L48) \[Teleport\] · Always, Used, Teleport, Haha, nothing, gave, kill · request, hunt, standing, question • SummonItem Key of Beasts #20914 |
| event\_trade · 50 | Bird Whistle #20924 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L51) \[Icky Bicky Barket\] · Bah, Icky, Bicky, Barket, Aye, teleporters, thinking, best · question • SummonItem Avian Key #20915 |
| event\_trade · 53 | Noise Maker #20925 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L54) \[leaving\] · Phew, leaving, really, remind, heavy • SummonItem Key of the Swarm #20916 |
| event\_trade · 56 | Dull Dragon Scale #20926 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L57) Dnib, Sruoy, Erom, ahahahahah, esarhp, seixib, gnits, romra • SummonItem Key of Scale #20917 |
| event\_trade · 59 | Replica of the Wyrm Queen #20927 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L60) \[leaving\] · Ehem, Narris, Sirran, Hah, fortunes, farther, leaving, cares, knave · question • SummonItem Veeshan's Key #20918 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 67 | e.joined | [L68 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Sirran_the_Lunatic.lua#L68) bunnies, you've, angry, done · question |
| event\_timer · 73 | e.timer == "bye" | stop\_timer "bye" • depop |
| event\_death\_complete · - | — | delete\_global "sirran" |

## I00259

**Sister of the Spire** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/%2523Sister_of_the_Spire.lua)

NPC candidates 71076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | set\_global "sirran", "7", 3, "M20" |
| event\_death\_complete · - | — | unique\_spawn Sirran\_the\_Lunatic · 71058, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00295

**sk pet 68** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/634.lua)

NPC candidates 634

Source text matches [T00048](../../zones/airplane/t-airplane.md#t00048). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00275

**skel pet 1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/614.lua)

NPC candidates 614

Source text matches [T00028](../../zones/airplane/t-airplane.md#t00028). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00278

**skel pet 11** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/617.lua)

NPC candidates 617

Source text matches [T00031](../../zones/airplane/t-airplane.md#t00031). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00279

**skel pet 16** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/618.lua)

NPC candidates 618

Source text matches [T00032](../../zones/airplane/t-airplane.md#t00032). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00280

**skel pet 19** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/619.lua)

NPC candidates 619

Source text matches [T00033](../../zones/airplane/t-airplane.md#t00033). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00281

**skel pet 22** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/620.lua)

NPC candidates 620

Source text matches [T00034](../../zones/airplane/t-airplane.md#t00034). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00282

**skel pet 25** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/621.lua)

NPC candidates 621

Source text matches [T00035](../../zones/airplane/t-airplane.md#t00035). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00283

**skel pet 29** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/622.lua)

NPC candidates 622

Source text matches [T00036](../../zones/airplane/t-airplane.md#t00036). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00284

**skel pet 33** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/623.lua)

NPC candidates 623

Source text matches [T00037](../../zones/airplane/t-airplane.md#t00037). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00285

**skel pet 37** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/624.lua)

NPC candidates 624

Source text matches [T00038](../../zones/airplane/t-airplane.md#t00038). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00286

**skel pet 41** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/625.lua)

NPC candidates 625

Source text matches [T00039](../../zones/airplane/t-airplane.md#t00039). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00287

**skel pet 43** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/626.lua)

NPC candidates 626

Source text matches [T00040](../../zones/airplane/t-airplane.md#t00040). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00288

**skel pet 44** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/627.lua)

NPC candidates 627

Source text matches [T00041](../../zones/airplane/t-airplane.md#t00041). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00289

**skel pet 47** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/628.lua)

NPC candidates 628

Source text matches [T00042](../../zones/airplane/t-airplane.md#t00042). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00276

**skel pet 5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/615.lua)

NPC candidates 615

Source text matches [T00029](../../zones/airplane/t-airplane.md#t00029). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00290

**skel pet 61** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/629.lua)

NPC candidates 629

Source text matches [T00043](../../zones/airplane/t-airplane.md#t00043). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00291

**skel pet 63** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/630.lua)

NPC candidates 630

Source text matches [T00044](../../zones/airplane/t-airplane.md#t00044). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00292

**skel pet 65** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/631.lua)

NPC candidates 631

Source text matches [T00045](../../zones/airplane/t-airplane.md#t00045). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00296

**skel pet 66** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/663.lua)

NPC candidates 663

Source text matches [T00049](../../zones/airplane/t-airplane.md#t00049). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00293

**skel pet 67** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/632.lua)

NPC candidates 632

Source text matches [T00046](../../zones/airplane/t-airplane.md#t00046). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00294

**skel pet 70** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/633.lua)

NPC candidates 633

Source text matches [T00047](../../zones/airplane/t-airplane.md#t00047). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00277

**skel pet 9** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/616.lua)

NPC candidates 616

Source text matches [T00030](../../zones/airplane/t-airplane.md#t00030). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00350

**Strandar Pinemist** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Strandar_Pinemist.lua)

NPC candidates 71043

**Inputs** · Hail / child of the trees / Will \| Druid / Fenalla \| Druid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Strandar_Pinemist.lua#L3) \[child of the trees\] · child, trees, young · greeting, question |
| event\_say · 4 | e.message:findi("child of the trees") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Strandar_Pinemist.lua#L5) Fenalla, children, presence, welcome, forth, loyal · greeting |
| event\_say · 6 | (e.message:findi("Will")) and (player:Class() == "Druid") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Strandar_Pinemist.lua#L7) summon • spawn2 Will\_Treewalker · 71099, 0, 0, 563, 1311.4, -766.9, 130.8 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Fenalla")) and (player:Class() == "Druid") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Strandar_Pinemist.lua#L11) summon • spawn2 Fenalla\_Moonshadow · 71086, 0, 0, 562.5, 1329.3, -766.9, 130.8 • depop\_with\_timer |

## I00268

**SumAirR10** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/560.lua)

NPC candidates 560

Source text matches [T00021](../../zones/airplane/t-airplane.md#t00021). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00269

**SumAirR11** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/561.lua)

NPC candidates 561

Source text matches [T00022](../../zones/airplane/t-airplane.md#t00022). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00270

**SumAirR12** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/562.lua)

NPC candidates 562

Source text matches [T00023](../../zones/airplane/t-airplane.md#t00023). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00271

**SumAirR13** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/563.lua)

NPC candidates 563

Source text matches [T00024](../../zones/airplane/t-airplane.md#t00024). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00272

**SumAirR14** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/564.lua)

NPC candidates 564

Source text matches [T00025](../../zones/airplane/t-airplane.md#t00025). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00273

**SumAirR15** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/565.lua)

NPC candidates 565

Source text matches [T00026](../../zones/airplane/t-airplane.md#t00026). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00274

**SumAirR16** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/566.lua)

NPC candidates 566

Source text matches [T00027](../../zones/airplane/t-airplane.md#t00027). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00260

**SumAirR2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/552.lua)

NPC candidates 552

Source text matches [T00013](../../zones/airplane/t-airplane.md#t00013). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00261

**SumAirR3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/553.lua)

NPC candidates 553

Source text matches [T00014](../../zones/airplane/t-airplane.md#t00014). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00262

**SumAirR4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/554.lua)

NPC candidates 554

Source text matches [T00015](../../zones/airplane/t-airplane.md#t00015). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00263

**SumAirR5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/555.lua)

NPC candidates 555

Source text matches [T00016](../../zones/airplane/t-airplane.md#t00016). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00264

**SumAirR6** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/556.lua)

NPC candidates 556

Source text matches [T00017](../../zones/airplane/t-airplane.md#t00017). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00265

**SumAirR7** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/557.lua)

NPC candidates 557

Source text matches [T00018](../../zones/airplane/t-airplane.md#t00018). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00266

**SumAirR8** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/558.lua)

NPC candidates 558

Source text matches [T00019](../../zones/airplane/t-airplane.md#t00019). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00267

**SumAirR9** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/559.lua)

NPC candidates 559

Source text matches [T00020](../../zones/airplane/t-airplane.md#t00020). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00351

**Thalik Silenthand** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Thalik_Silenthand.lua)

NPC candidates 71051

**Inputs** · Hail / great rogue / Rayne \| Rogue / Kendrick \| Rogue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Thalik_Silenthand.lua#L3) believe, rogue · greeting, question · variable |
| event\_say · 4 | e.message:findi("great rogue") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Thalik_Silenthand.lua#L5) Rayne, Kendrick, apprentices, greatness, tested, prove, wish · question |
| event\_say · 6 | (e.message:findi("Rayne")) and (player:Class() == "Rogue") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Thalik_Silenthand.lua#L7) summon • spawn2 Rayne · 71061, 0, 0, 563.3, 1372.6, -766.9, 126.8 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Kendrick")) and (player:Class() == "Rogue") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Thalik_Silenthand.lua#L11) summon • spawn2 Kendrick · 71068, 0, 0, 563.3, 1372.6, -766.9, 126.8 • depop\_with\_timer |

## I00352

**The Spiroc Guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/The_Spiroc_Guardian.lua)

NPC candidates 71013

See the source for control flow or shared behavior.

## I00353

**The Spiroc Lord** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/The_Spiroc_Lord.lua)

NPC candidates 71012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | set\_global "sirran", "5", 3, "M20" |
| event\_death\_complete · - | — | unique\_spawn Sirran\_the\_Lunatic · 71058, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00354

**Ton Po** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua)

NPC candidates 71096

**Inputs** · hail / something new / strength / sight / speed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L11) Shall, enlightened, choosing, strength, called, gotten · request |
| event\_say · 12 | e.message:findi("something new") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L13) Mystical, Back, Straps, Ill, compensate, currently, misplaced, looking, glad · directions |
| event\_say · 14 | e.message:findi("strength") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L15) abilities, adequate, strength, strands, tessera · request, trade |
| event\_say · 16 | e.message:findi("sight") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L17) invisible, eyepatch, cracked, leather, usually · request, trade |
| event\_say · 18 | e.message:findi("speed") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L19) Every, Speed, shimmering, adumbrate, essential, opponent, slippers · request |
| event\_trade · 27 | Mystical Back Straps #1282 | SummonItem Back Straps of Mastery #27714 |
| event\_trade · 29 | Finely Woven Gold Mesh #20793 + Silken Strands #20794 + Verdant Tessera #20932 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L32) done · variable • SummonItem Back Straps of Mastery #27714 • AddEXP 100000 • depop |
| event\_trade · 34 | Cracked Leather Eyepatch #20796 + Gold Disc #20939 + Tiny Ruby #20795 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L37) done · variable • SummonItem Ton Po's Eye Patch #1281 • AddEXP 100000 • depop |
| event\_trade · 39 | Adumbrate Globe #20946 + Dove Slippers #20798 + Shimmering Opal #20797 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Ton_Po.lua#L42) done · variable • SummonItem Sandals of Alacrity #1280 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00355

**Torgon Blademaster** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Torgon_Blademaster.lua)

NPC candidates 71045

**Inputs** · hail / true warrior / falorn \| Warrior / ogog \| Warrior

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Torgon_Blademaster.lua#L3) \[true warrior\] · warrior, true · greeting, question · variable |
| event\_say · 4 | e.message:findi("true warrior") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Torgon_Blademaster.lua#L5) Choose, Falorn, Ogog, tested, wish · question |
| event\_say · 6 | (e.message:findi("falorn")) and (player:Class() == "Warrior") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Torgon_Blademaster.lua#L7) summon • spawn2 Falorn · 71067, 0, 0, 563.3, 1392.4, -766.9, 126.8 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("ogog")) and (player:Class() == "Warrior") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Torgon_Blademaster.lua#L11) summon • spawn2 Ogog · 71064, 0, 0, 563.3, 1392.4, -766.9, 126.8 • depop\_with\_timer |

## I00356

**Tynicon DLin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua)

NPC candidates 71098

**Inputs** · hail / disempowerment / envenoming / raising of the dead / necropotence

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L12) Disempowement, Envenoming, Raising, Dead, Necropotence, Choose, challenges, tested, offer, waste, four |
| event\_say · 13 | e.message:findi("disempowerment") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L14) Disempowerment, Proceed, Griffon, Statuette, Blood, Sky, Emerald, Rusted, Pauldrons, Face, destroying, abilities, return, reward · request, gratitude, conflict |
| event\_say · 15 | e.message:findi("envenoming") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L16) Venom, Efreeti, War, Shield, Dark, Spiroc, Feather, Obsidian, Obtenebrate, Mithril, Guard, envenomed, permeates, brohers · request |
| event\_say · 17 | e.message:findi("raising of the dead") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L18) Proceed, Large, Sky, Pearl, Jar, Honey, Sphinxian, Ring, Fae, Pauldrons, Pearlescent, abilities, against, allies · request, gratitude |
| event\_say · 19 | e.message:findi("necropotence") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L20) Efreeti, War, Axe, Dulcet, Nectar, Bloodstained, Hilt, Blood, Sky, Ruby, Doing, Khyldorn, Drinker, complete · request, conflict |
| event\_trade · 26 | Griffon Statuette #20950 + Blood Sky Emerald #20703 + Rusted Pauldrons #20704 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L29) Disempowerment, learned, ways • SummonItem Blood Sky Face Plate #4322 • AddEXP 100000 • depop |
| event\_trade · 31 | Efreeti War Shield #20705 + Dark Spiroc Feather #20957 + Obsidian Shard #20706 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L34) envenomed, truly, hate, soul • SummonItem Obtenebrate Mithril Guard #11678 • AddEXP 100000 • depop |
| event\_trade · 36 | Large Sky Pearl #20707 + Jar of Honey #20708 + Sphinxian Ring #20709 + Fae Pauldrons #20710 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L39) abilities, proven • SummonItem Pearlescent Pauldrons #11699 • AddEXP 100000 • depop |
| event\_trade · 41 | Efreeti War Axe #20711 + Dulcet Nectar #20964 + Blood Sky Ruby #20713 + Bloodstained Hilt #20712 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Tynicon_DLin.lua#L44) earned, truly · gratitude • SummonItem Khyldorn the Blood Drinker #27707 • AddEXP 100000 • depop |
| event\_trade · 46 | Rheumguls #11679 | SummonItem Khyldorn the Blood Drinker #27707 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00357

**Will Treewalker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua)

NPC candidates 71099

**Inputs** · hail / test of the wolf / test of the bear / test of the tree

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua#L8) Wolf, Bear, Tree, perseverance, dangerous, difficult, rewards, tests |
| event\_say · 9 | e.message:findi("test of the wolf") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua#L10) Wolf, Azure, Tessera, Black, Face, Paint, Worn, Leather, Mask, rewarded, finally, islands, forth, three · request, directions, question |
| event\_say · 11 | e.message:findi("test of the bear") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua#L12) Bear, Copper, Disc, Sky, Emerald, Mantle, Woven, Grass, reward, plane, three, test · request, directions, gratitude, trade |
| event\_say · 13 | e.message:findi("test of the tree") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua#L14) Tree, Nature, Diaphanous, Globe, Hardened, Clay, Spiroc, Battle, Staff, Hand, Reward, succeed, stout, bark · request, gratitude |
| event\_trade · 20 | Azure Tessera #20930 + Black Face Paint #20728 + Worn Leather Mask #20729 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua#L23) work • SummonItem Drake-Hide Mask #2706 • AddEXP 100000 • depop |
| event\_trade · 25 | Copper Disc #20936 + Mantle of Woven Grass #20731 + Nature Walker's Sky Emerald #20730 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua#L28) work • SummonItem Nature Walker's Mantle #2705 • AddEXP 100000 • depop |
| event\_trade · 30 | Diaphanous Globe #20943 + Hardened Clay #20732 + Spiroc Battle Staff #20733 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Will_Treewalker.lua#L33) work • SummonItem Shillelagh #6411 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00358

**Wizard Schrock** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wizard_Schrock.lua)

NPC candidates 71047

**Inputs** · hail / great wizard \| great and powerful wizard / Neasin \| Wizard / Abec \| Wizard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wizard_Schrock.lua#L3) \[great Wizard\] · Wizard, believe · greeting, question · variable |
| event\_say · 4 | e.message:findi("great wizard") or e.message:findi("great and powerful wizard") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wizard_Schrock.lua#L5) Neasin, Abec, apprentices, greatness, tested, prove, wish · question |
| event\_say · 6 | (e.message:findi("Neasin")) and (player:Class() == "Wizard") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wizard_Schrock.lua#L7) summon • spawn2 Neasin\_Leornic · 71092, 0, 0, 585, 1304.3, -766.9, 0.2 • depop\_with\_timer |
| event\_say · 10 | (e.message:findi("Abec")) and (player:Class() == "Wizard") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wizard_Schrock.lua#L11) summon • spawn2 Abec\_Ianor · 71079, 0, 0, 585, 1304.3, -766.9, 0.2 • depop\_with\_timer |

## I00359

**Wu the Enlightened** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua)

NPC candidates 71097

**Inputs** · hail / interested in trade / tears / fists / tranquility

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L11) Warrior, Which, tranquility, complete, permit, fists, prove · greeting, question |
| event\_say · 12 | e.message:findi("interested in trade") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L13) Wus, Tranquil, Fist, performance, complaint, searching, rewarded, improve · request |
| event\_say · 14 | e.message:findi("tears") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L15) statuette, involves, shoulder, another, knowing · request |
| event\_say · 16 | e.message:findi("fists") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L17) amethyst, endeavor, ethereal, knuckles, nebulous · request |
| event\_say · 18 | e.message:findi("tranquility") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L19) Time, Retrieve, Writ, Decree, Quellious, Tear, enlightenment, tranquility, individual, tranquil, ability · request, question |
| event\_trade · 27 | Wu's Tranquil Fist #11690 | SummonItem Wu's Fist of Mastery #27715 |
| event\_trade · 29 | Silken Wrap #20800 + Spiroc Statuette #20954 + Spiroc Talon #20799 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L32) enlightenment, closer, moved • SummonItem Ton Po's Shoulder Wraps #1283 • AddEXP 100000 • depop |
| event\_trade · 34 | Brass Knuckles #20803 + Ethereal Amethyst #20801 + Nebulous Sapphire #20802 + White Spiroc Feather #20960 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L37) enlightenment, closer, moved • SummonItem Wu's Fist of Mastery #27715 • AddEXP 100000 • depop |
| event\_trade · 39 | Aged Nectar #20967 + Decree of Quellious #20804 + Tear of Quellious #20805 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/Wu_the_Enlightened.lua#L42) enlightenment, closer, moved • SummonItem Golden Sash of Tranquility #11698 • AddEXP 100000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00374

**zoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/airplane/zoner.lua)

NPC candidates 71108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 4000, NPC.X + 4000, NPC.Y - 4000, NPC.Y + 4000, -2400, -1200 |
| event\_spawn · - | — | set\_timer "Zcheck", 60 \* 1000 |
| event\_enter · - | — | MovePC 10, -1570, -25, 20, 462 |
| event\_timer · 11>13>15 | e.timer == "Zcheck" → player\_list ~= nil → player.Z \< -1200 | MovePC 10, -1570, -25, 20, 462 |


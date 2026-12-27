# South Qeynos · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a sewer rat](#i05593) · [a young lion](#i05478) · [a young lion](#i05594) · [an investigator](#i05595) · [Anehan Treol](#i05479) · [Barthal](#i05480) · [Bassanio Weekin](#i05481) · [Behroe Dlexon](#i05482) · [Belious Naliedin](#i05483) · [Brin Stolunger](#i05484) · [Bruno Barstomper](#i05485) · [Byjan Timbokker](#i05486) · [Caleah Herblender](#i05487) · [campday](#i05596) · [campnight](#i05597) · [Captain Rohand](#i05488) · [Captain Tillin](#i05489) · [Cassius Messus](#i05490) · [Chesgard Sydwen](#i05491) · [Daedet Losaren](#i05492) · [Daenor Casthopur](#i05493) · [Danaria Hollin](#i05494) · [Den Magason](#i05495) · [Dionna](#i05496) · [Donally Stultz](#i05471) · [Dravel Axethrasher](#i05497) · [Drawna Opimsor](#i05498) · [Dun](#i05499) · [Earron Huntlan](#i05500) · [Ebon Strongbear](#i05501) · [Edvard Tommels](#i05502) · [Endric](#i05503) · [Eracon Krengon](#i05504) · [Eve Marsinger](#i05505) · [Executioner](#i05506) · [Exterminator Rasmon](#i05507) · [Faren](#i05508) · [Fhara Semhart](#i05509) · [Fish Ranamer](#i05510) · [Gahlith Wrannstad](#i05511) · [Gahna Salbeen](#i05512) · [Gash Flockwalker](#i05513) · [Gehna Solbenya](#i05514) · [Gharin](#i05515) · [Ginleen Harltop](#i05516) · [Golden Maiden](#i05477) · [Grahan Rothkar](#i05517) · [Guard Augos](#i05518) · [Guard Beren](#i05519) · [Guard Calik](#i05520) · [Guard Corshin](#i05521) · [Guard Cyrillian](#i05522) · [Guard Dunix](#i05523) · [Guard Forbly](#i05524) · [Guard Jerith](#i05525) · [Guard Kwint](#i05526) · [Guard Lasen](#i05527) · [Guard Mezzt](#i05528) · [Guard Naret](#i05529) · [Guard Oleph](#i05530) · [Guard Perin](#i05531) · [Guard Phaeton](#i05532) · [Guard Quedal](#i05533) · [Guard Relam](#i05534) · [Guard Sylus](#i05472) · [Guard Sylus](#i05535) · [Guard Tyrak](#i05536) · [Guard Urius](#i05537) · [Guard Wenbie](#i05538) · [Hansl Bigroon](#i05539) · [Indaria](#i05540) · [Jalorin Tar-Visgur](#i05541) · [Joffrey Clay](#i05542) · [Jusean Evanesque](#i05543) · [Karn Tassen](#i05544) · [Kasine Paegra](#i05545) · [Kazlo Naedra](#i05546) · [Kinloc Flamepaw](#i05547) · [Klieb Torne](#i05548) · [Lanhern Firepride](#i05473) · [Lanhern Firepride](#i05549) · [Lieutenant Arathur](#i05550) · [Lomarc](#i05551) · [Lord Mrallon](#i05552) · [Madame Serena](#i05553) · [Mar Sedder](#i05554) · [Marlin Bizmite](#i05555) · [McNeal Jocub](#i05556) · [Menkes Tabolet](#i05557) · [Mespha Tevalian](#i05558) · [Micc Koter](#i05559) · [Miltiades Tal-Azroth](#i05560) · [Moran Smith](#i05561) · [Morty Prysmith](#i05562) · [Nesiff Tallaherd](#i05563) · [Nindle Hogster](#i05564) · [Nostahla Westfend](#i05565) · [player](#i05598) · [Rabley Trumend](#i05566) · [Raffel Minnmorn](#i05567) · [Raz The Rat Misk](#i05568) · [Renic Losaren](#i05569) · [Riley Shplots](#i05474) · [Runethar Hamest](#i05570) · [Sansa Nusk](#i05571) · [script init](#i05599) · [Solani Dayadil](#i05572) · [Sollari Bekines](#i05573) · [Soulbinder Novalu](#i05574) · [Sunsa Jocub](#i05575) · [Tabure Ahendle](#i05576) · [Tasya Huntlan](#i05577) · [Ton Firepride](#i05578) · [Tralyn Marsinger](#i05579) · [Translocator Sedina](#i05475) · [Trumpy Irontoe](#i05580) · [Umvera Dekash](#i05581) · [Unsar Koldhagon](#i05582) · [Vansted Rohenga](#i05583) · [Vicus Nonad](#i05584) · [Voleen Tassen](#i05585) · [Warehnn Awlne](#i05586) · [Willie Garrote](#i05476) · [Wolten Grafe](#i05587) · [Wrin Liltin](#i05588) · [Wylin Dodmil](#i05589) · [Xantomo Salmor](#i05590) · [Yakem Oreslinger](#i05591) · [Zamel](#i05592)

## I05593

**a sewer rat** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/a_sewer_rat.lua)

NPC candidates 1156, 1145, 1157

See the source for control flow or shared behavior.

## I05478

**a young lion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/1303.lua)

NPC candidates 1303

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | depop |

## I05594

**a young lion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/a_young_lion.lua)

NPC candidates 1303

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "arena\_trial", 600000 |
| event\_timer · 7 | e.timer == "arena\_trial" | stop\_timer "arena\_trial" • depop |

## I05595

**an investigator** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua)

NPC candidates 1031

**Inputs** · hail / confession document

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| assign · 10 | n~=3 or not player:HasItem(2279) | unique\_spawn p\[1\], 0, 0, p\[2\], p\[3\], p\[4\], p\[5\] |
| assign · - | — | [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L11) Riley, Shplots, Fireprides, near • [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L11) Willie, Garrote, Grounds, Fate, below • [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L11) Donally, Stultz, docks, near |
| assign · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L12) confession, document, another, suspect, locate · request · variable |
| event\_say · 16>17 | e.message:findi("hail") → n==0 and player.Level\<24 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L17) 24, return, level · request |
| event\_say · 16 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L18) Ask, Bloodsabers, investigate, confession, document · variable |
| event\_say · 16>19 | e.message:findi("hail") → n==3 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L19) Riley, Willie, Donally, Investigator, Badge, confession, head · request |
| event\_say · 16>20 | e.message:findi("hail") → n==4 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L20) Investigator, Badge, Vegalys, 30, level |
| event\_say · 21>22 | e.message:findi("confession document") and player.Level\>=24 → n==0 | assign assign e, 1 |
| event\_say · 21>23 | e.message:findi("confession document") and player.Level\>=24 → n\<=3 | assign assign e, n |
| event\_trade · 28 | n==0 and player.Level\>=24 and Investigator's Briefing #18289 | assign assign e, 1 |
| event\_trade · 30 | n==3 and Riley's Confession #2369 + Willie's Confession #2394 + Head of Donally Stultz #2279 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/an_investigator.lua#L32) Wear, Investigator, Badge, Report, Vegalys, 30, progress, level, pride • AddEXP 4500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05479

**Anehan Treol** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Anehan_Treol.lua)

NPC candidates 1158

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Anehan_Treol.lua#L5) Anyhow, Anehan, Treol, League, Antonican, Bards, Feel, South, Qeynos, Wind, Spirit's, Song, Anyway, chatting · directions, greeting, question · variable |
| event\_trade · 11 | Jusean's Report Request #18021 | SummonItem Anehan's Report #18022 • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 2 • Faction Guards of Qeynos #262 2 • Faction Ring of Scale #304 -2 • Faction Mayong Mistmoore #285 -2 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05480

**Barthal** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Barthal.lua)

NPC candidates 1115

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Barthal.lua#L3) Heh, prices, slogan, we've, best, i'll · greeting · variable |
| event\_signal · 11 | e.signal == 2 | start 61 |
| event\_signal · 14 | e.signal == 3 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Barthal.lua#L15) Heh, Freeport, Erudin, anywhere |

## I05481

**Bassanio Weekin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Bassanio_Weekin.lua)

NPC candidates 1095

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 2 | start 58 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Bassanio_Weekin.lua#L13) looking, taverns, talk · directions |

## I05482

**Behroe Dlexon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Behroe_Dlexon.lua)

NPC candidates 1000

**Inputs** · hail / aenia / ballad

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("ballad") | SummonItem The Thornless Rose #18026 |
| event\_trade · 16 | Letter to Behroe #18027 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Behroe_Dlexon.lua#L17) You've, Though, Karana, generosity, lovebirds, kindness, yourself, foolish · request, gratitude · variable • SummonItem Shawl of the Wind Spirit #1055 • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 2 • Faction Guards of Qeynos #262 2 • Faction Ring of Scale #304 -2 • Faction Mayong Mistmoore #285 -2 • AddEXP 250 |
| event\_trade · 26 | Jusean's Report Request #18021 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Behroe_Dlexon.lua#L27) Yeah, characters, already, careful, looking, lurking · warning, question · variable • SummonItem Behroe's Report #18023 • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 2 • Faction Guards of Qeynos #262 2 • Faction Ring of Scale #304 -2 • Faction Mayong Mistmoore #285 -2 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05483

**Belious Naliedin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua)

NPC candidates 1125

**Inputs** · hail / famous bard / audience with him / letter of introduction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18717) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L11) Wind, Spirit's, Song, Belious, Naliedin, Read, beautiful, inventory, surrounds, bearings, training · greeting |
| event\_signal · - | — | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L16) Sure, Ahead, clear, stage, play |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L21) Belious, Naliedin, League, Antonican, Bards, finally, settled, welcome, working, bought · greeting |
| event\_say · 22 | e.message:findi("famous bard") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L23) Baenar, Swiftsong, Mayhap, Leave, songwriting, preoccupy, audience, continue, everyone · directions, standing, question |
| event\_say · 24 | e.message:findi("audience with him") | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L25) introduction, otherwise, audience, briefly, laughs · request |
| event\_say · 26 | e.message:findi("letter of introduction") | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L27) introduction, platinum, friend, letter, pieces · trade, question |
| event\_trade · 34 | Tattered Note #18717 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L35) Wind, Spirit's, Song, Jusean, Evanesque, joining, welcome, friend, cause, speak · gratitude, greeting • SummonItem Brown Tunic\* #13502 • Faction League of Antonican Bards #284 100 • Faction Knights of Truth #281 15 • Faction Guards of Qeynos #262 15 • Faction Ring of Scale #304 -5 • Faction Mayong Mistmoore #285 -5 • AddEXP 100 |
| event\_trade · 44 | Ripped Qeynos Bards Guild Flyer #20374 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L45) Baenar, Swiftsong, Mayhap, Leave, songwriting, preoccupy, audience, continue, everyone · directions, standing, question • AddEXP 100 |
| event\_trade · 48 | platinum 50 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Belious_Naliedin.lua#L49) Baenar, Karanas, accommodating, introduction, fountain, frequent, southern • SummonItem Letter of Introduction #20373 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05484

**Brin Stolunger** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Brin_Stolunger.lua)

NPC candidates 1063

**Inputs** · Hail / i am a spectator / young steel warrior

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Brin_Stolunger.lua#L6) \[young steel warrior / spectator\] · Arena, spectator, another, warrior, steel, young · question |
| event\_say · 7 | e.message:findi("i am a spectator") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Brin_Stolunger.lua#L8) dreadful, ramparts, citizen, injured, thought |
| event\_say · 9>11 | e.message:findi("young steel warrior") → fac \> 4 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Brin_Stolunger.lua#L12) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_say · 9>13 | e.message:findi("young steel warrior") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Brin_Stolunger.lua#L14) Brin, Stolunger, Still, 5, contents, combine, warrior, behind, filled · request • SummonItem Empty Arena Sack #17935 |
| event\_trade · 24>25 | fac \< 5 → Full Arena Sack #13399 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Brin_Stolunger.lua#L26) Jolly, Steel, Warriors, explained, addition, clearly, message, person · request • SummonItem Sealed Letter #18893 • Faction Steel Warriors #311 5 • Faction Guards of Qeynos #262 5 • Faction Corrupt Qeynos Guards #230 -5 • Faction The Freeport Militia #330 -5 • Faction Knights of Truth #281 5 • AddEXP 6000 |
| event\_trade · 24>35 | fac \< 5 → Letter of Recommendation #18895 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Brin_Stolunger.lua#L36) Grahan, Rothkar, brotherhood, performed, beneath, mettle, tested · request • SummonItem Sealed Letter #18894 • Faction Steel Warriors #311 5 • Faction Guards of Qeynos #262 5 • Faction Corrupt Qeynos Guards #230 -5 • Faction The Freeport Militia #330 -5 • Faction Knights of Truth #281 5 • AddEXP 6000 • GiveCash 7, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05485

**Bruno Barstomper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Bruno_Barstomper.lua)

NPC candidates 1075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Bruno_Barstomper.lua#L2) Yeah, little, creep, fall, hope |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Bruno_Barstomper.lua#L7) Fish's, Ale, started, trouble, welcome, crowd, rough · greeting · variable |

## I05486

**Byjan Timbokker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Byjan_Timbokker.lua)

NPC candidates 1140

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Byjan_Timbokker.lua#L3) Knights, Truth, Priests, Life, Qeynos, donate, taxes, city, gold · greeting, trade |

## I05487

**Caleah Herblender** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Caleah_Herblender.lua)

NPC candidates 1118

**Inputs** · hail / bat fur \| rat whiskers \| beetle eye

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Caleah_Herblender.lua#L5) Order, Three, Hanlore, Drawna, enchanters', assistants, magicians', specialize, various · greeting, trade |
| event\_say · 6>7 | e.message:findi("bat fur") or e.message:findi("rat whiskers") or e.message:findi("beetle eye") → fac \< 5 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Caleah_Herblender.lua#L8) \[rat whiskers / fire beetle eye / bat fur\] · ingredients, whiskers, helping, someone, working · request, gratitude · variable |
| event\_say · 6>9 | e.message:findi("bat fur") or e.message:findi("rat whiskers") or e.message:findi("beetle eye") → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Caleah_Herblender.lua#L10) Order, Three, activities, monitoring, appalled, actions, begone · standing |
| event\_trade · 17 | Rat Whiskers #13071 + Bat Fur #13069 + Fire Beetle Eye #10307 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Caleah_Herblender.lua#L18) Hmm, Flame, Heat, Touch, effort, little, stills, thanks, guess · request, gratitude · variable • Faction Order of Three #342 5 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -10 • Faction Opal Darkbriar #296 -10 • AddEXP 300 • GiveCash 8, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_timer "repeat", 350000 |
| event\_timer · - | — | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Caleah_Herblender.lua#L35) Drawna · question |
| event\_timer · - | — | signal Drawna\_Opimsor · 1051, 1 |
| event\_signal · - | — | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Caleah_Herblender.lua#L40) \[rat whiskers / bat fur\] · Hmmm, Let's, experiment, relenish, whiskers, someone, working · directions |

## I05596

**campday** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/campday.lua)

NPC candidates 1315

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "stop", 5000 |
| event\_timer · - | — | signal Bassanio\_Weekin · 1095, 2 |
| event\_timer · - | — | signal Gahna\_Salbeen · 1120, 2 |
| event\_timer · - | — | signal Barthal · 1115, 2 |
| event\_timer · - | — | signal Moran\_Smith · 1078, 2 |
| event\_timer · - | — | signal Solani\_Dayadil · 1094, 2 |
| event\_timer · - | — | stop\_timer "stop" |

## I05597

**campnight** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/campnight.lua)

NPC candidates 1316

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "stop", 5000 |
| event\_timer · - | — | signal Bassanio\_Weekin · 1095, 1 |
| event\_timer · - | — | signal Gahna\_Salbeen · 1120, 1 |
| event\_timer · - | — | signal Barthal · 1115, 1 |
| event\_timer · - | — | signal Moran\_Smith · 1078, 1 |
| event\_timer · - | — | signal Solani\_Dayadil · 1094, 1 |
| event\_timer · - | — | stop\_timer "stop" |

## I05488

**Captain Rohand** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua)

NPC candidates 1101

**Inputs** · hail / story / odus / faydwer / kunark / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua#L10) \[story\] · Mermaid's, Lure, imported, supplies, far-off, fishing, minutes · greeting, trade |
| event\_say · 11 | e.message:findi("story") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua#L12) \[Odus / Faydwer / Kunark\] · Stories, Odus, Faydwer, Kunark, everywhere, adventure, existence, miserable, brandy · trade, question |
| event\_say · 13 | e.message:findi("odus") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua#L14) Odus, Erud, Erudin, prosperous, dangerous, founded, haven't, routes |
| event\_say · 15 | e.message:findi("faydwer") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua#L16) Faydwer, Felwithe, continent, ancient, another, vampire, landed |
| event\_say · 17 | e.message:findi("kunark") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua#L18) Even, Kunark, Faydwer, Kunark's, continent, creatures, establish, populated, hostile |
| event\_say · 19 | e.message:findi("tax collection") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua#L20) Argh, Taxes, Peh, Captain, Rohand, services, supposed, provide, goblin, curvy · question • SummonItem Rohand's Tax Payment #13177 • Faction Merchants of Qeynos #291 -10 |
| event\_trade · 29 | Brandy #13034 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Rohand.lua#L30) Yeah, craving, i've • Faction Merchants of Qeynos #291 10 • Faction Circle of Unseen Hands #223 -30 • Faction Antonius Bayle #219 10 • Faction Coalition of TradeFolk III #5015 2 • Faction Guards of Qeynos #262 10 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05489

**Captain Tillin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua)

NPC candidates 1068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L7) Spend, Qeynos, outbreaks, thoughts, bravado, citizen, easily · greeting · variable |
| event\_signal · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L12) Executioner, Jocub, Fish's, Tavern, sentence, violated, arrived, mcneal, death · directions, conflict |
| event\_signal · - | — | signal Executioner · 1202 |
| qeynos\_guard\_factions · - | — | Faction Antonius Bayle #219 amount |
| qeynos\_guard\_factions · - | — | Faction Circle of Unseen Hands #223 -amount |
| qeynos\_guard\_factions · - | — | Faction Corrupt Qeynos Guards #230 -amount |
| qeynos\_guard\_factions · - | — | Faction Guards of Qeynos #262 amount |
| qeynos\_guard\_factions · - | — | Faction Merchants of Qeynos #291 amount |
| event\_trade · 27 | Gnoll Fang #13915 + Gnoll Fang #13915 + Gnoll Fang #13915 + Gnoll Fang #13915 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L28) Qeynos, promised, bounty, people, gnoll, fear • SummonItem Moonstone #10070 • SummonItem Moonstone #10070 • SummonItem Moonstone #10070 • SummonItem Moonstone #10070 • qeynos\_guard\_factions qeynos\_guard\_factions e, 4 • AddEXP 28000 |
| event\_trade · 36 | Gnoll Fang #13915 + Gnoll Fang #13915 + Gnoll Fang #13915 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L37) Qeynos, promised, bounty, people, gnoll, fear • SummonItem Moonstone #10070 • SummonItem Moonstone #10070 • SummonItem Moonstone #10070 • qeynos\_guard\_factions qeynos\_guard\_factions e, 3 • AddEXP 21000 |
| event\_trade · 44 | Gnoll Fang #13915 + Gnoll Fang #13915 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L45) Qeynos, promised, bounty, people, gnoll, fear • SummonItem Moonstone #10070 • SummonItem Moonstone #10070 • qeynos\_guard\_factions qeynos\_guard\_factions e, 2 • AddEXP 14000 |
| event\_trade · 51 | Gnoll Fang #13915 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L52) Qeynos, promised, bounty, people, gnoll, fear • SummonItem Moonstone #10070 • qeynos\_guard\_factions qeynos\_guard\_factions e, 1 • AddEXP 7000 |
| event\_trade · 57 | Tattered Note #18815 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L58) Jocub, executioner, citizen, called, friend, mcneal · gratitude • SummonItem Medal of Merit #13305 • qeynos\_guard\_factions qeynos\_guard\_factions e, 1 • AddEXP 500 • GiveCash 0, 1, 9, 6 • spawn2 Executioner · 1202, 62, 0, -412, 75, -24, 0 |
| event\_trade · 65 | Tattered Cloth Note #18912 | [L66 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Captain_Tillin.lua#L66) \[an assassin has been sent to kill\] · Qeynos, Surefall, Glade, Ambassador, Gash, Lion's, Mane, Inn, South, Inform, suspicious, assassin, visitors, looking · hunt, directions • qeynos\_guard\_factions qeynos\_guard\_factions e, 1 • AddEXP 500 • GiveCash math.random(10), math.random(10), math.random(10), math.random(10) |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05490

**Cassius Messus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Cassius_Messus.lua)

NPC candidates 1160, 1048

**Inputs** · hail / Lisera / interested in the job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Cassius_Messus.lua#L7) \[Lisera\] · Lisera, singing, aint', soon · greeting, question |
| event\_say · 8 | e.message:findi("Lisera") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Cassius_Messus.lua#L9) \[interested in the job\] · Lisera, League's, Master, Tuner, Plains, Karana, interested, horrible, fellow, sounds, tuned · question |
| event\_say · 10 | e.message:findi("interested in the job") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Cassius_Messus.lua#L11) Lisera, Vhalen, Nostrolo, Hymn, Restoration, composing, songsheet, complete, entitled, careful · request, warning • SummonItem Lisera Lute #13114 |
| event\_trade · 18 | Note To Cassius #18803 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Cassius_Messus.lua#L19) songsheet, promised, debt, sing · gratitude • SummonItem Song: Hymn of Restoration #15007 • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 100 • GiveCash 3, 6, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05491

**Chesgard Sydwen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua)

NPC candidates 1044

**Inputs** · hail / citizen of qeynos / lost / member of thunder / ready / karana bandit / cheslin / deliver provisions to needy members

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L7) \[citizen of Qeynos\] · Karana, Qeynos, strengths, citizen, visitor, guide · question |
| event\_say · 9 | e.message:findi("citizen of qeynos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L10) \[member of Thunder / lost\] · Temple, Thunder, mistaken, services, attend, member, daily · question |
| event\_say · 11 | e.message:findi("lost") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L12) \[Cheslin\] · Karana, Rainkeeper, Cheslin, controlled, spread, storms, heart, study |
| event\_say · 13 | e.message:findi("member of thunder") and fac \<= 4 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L14) \[deliver provisions to needy members\] · Karana, Clerics, Paladins, Speaking, assistance, provisions, bestows, deliver, members · request, greeting |
| event\_say · 15 | e.message:findi("ready") and fac \> 4 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L16) Temple, Thunder, appreciates, importance, recognized, devotion, friend |
| event\_say · 17 | e.message:findi("karana bandit") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L18) \[Karana Bandits\] · Plains, Karana, Bandits, Rainkeeper, Bandit, Sash, Gehna, Binder, Spectacles, collectible, followers, commands, returned, clerics |
| event\_say · 19 | e.message:findi("cheslin") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L20) Cheslin, Qeynos, Guard, Hills, appreciate, currently, training, warriors, calling · gratitude |
| event\_say · 21 | e.message:findi("deliver provisions to needy members") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L22) Ask, Karana, dangerous, followers, blankets, resident, careful · warning • SummonItem Temple Blankets #12102 |
| event\_trade · 30>32 | Bandit Sash #12100 → exchange \> 1 and not Bandit Sash #12100 |  |
| event\_trade · 30 | Bandit Sash #12100 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L33) \[Cheslin\] · Karana, Bandits, Rainkeepers, Continue, Cheslin, devotion, plaguing, against, equally, skilled · request, gratitude · variable • SummonItem pool Bronze Rapier #7013 \| Bronze Dagger #7012 \| Bronze Two Handed Battle Axe #5037 \| Bronze Axe #5032 \| Bronze Short Sword #5026 \| Bronze Mace #6019 \| Bronze Spear #7014 \| Bronze Main Gauche #7015 \| Bronze Morning Star #6024 \| Bronze Two Handed Sword #5030 \| Bronze Long Sword #5027 \| Bronze Claymore #5036 \| Bronze Bro • Faction Knights of Thunder #280 20 • Faction Bloodsabers #221 -20 • Faction Priests of Life #341 15 • Faction Guards of Qeynos #262 15 • AddEXP 6200 • GiveCash 0, 0, eq.ChooseRandom(4,5,6,7,8,9,10,11,12,13,14,15), 0 |
| event\_trade · 44 | Sealed Letter #18839 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Chesgard_Sydwen.lua#L45) Hmmph, Still, appreciation, fantasy, living, handy, token · request • SummonItem pool Raw-hide Gorget #2139 \| Small Raw-hide Mask #2150 • Faction Knights of Thunder #280 10 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 10 • Faction Guards of Qeynos #262 10 • AddEXP 1500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05492

**Daedet Losaren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua)

NPC candidates 1067

**Inputs** · hail / guidance / collect donation / visitor to the temple of thunder / holy armor / components / gather the required items / Kerra Isle beetles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L9) \[guidance / visitor to the temple of thunder / holy armor\] · Deadet, Losaren, Karana, blessing, faithful, guidance, thunder, visitor · greeting, question · variable |
| event\_say · 10 | e.message:findi("guidance") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L11) \[collect donations\] · donations, guidance, bashing, collect, bottom · request, directions |
| event\_say · 12>13 | e.message:findi("collect donation") → fac \<= 5 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L14) Chest, Faith, Qeynos, Hills, Temple, Thunder, Combine, Ward, Undead, Word, Karana, donations, residents, acolyte · request, directions, gratitude • SummonItem Chest of Faith #17925 |
| event\_say · 12>16 | e.message:findi("collect donation") → otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L17) Knights, Thunder, Karana, yourself, proven, enemy, leave, sewer · standing |
| event\_say · 19 | e.message:findi("visitor to the temple of thunder") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L20) Thunder, Rainkeeper, paladins, priests, serve, speak, feel · directions |
| event\_say · 21 | e.message:findi("holy armor") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L22) \[Components\] · Holy, Armor, Knights, Thunder, Components, expensive, blessing, standing, members, service · trade, question |
| event\_say · 23 | e.message:findi("components") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L24) \[gather the required items\] · Components, Rainkeeper, faithful, required, acolyte, require, tribute · request |
| event\_say · 25>26 | e.message:findi("gather the required items") → fac \<= 5 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L27) \[Kerra Isle beetles\] · Four, Kerra, Isle, Combine, Holy, Armor, protection, beetles, require, beetle, filled · request, gratitude • SummonItem Beetle Eye Chest #17934 |
| event\_say · 25>29 | e.message:findi("gather the required items") → otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L30) Knights, Thunder, Karana, yourself, proven, enemy, leave, sewer · standing |
| event\_say · 32 | e.message:findi("Kerra Isle beetles") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L33) Kerra, Isle, Ridge, Antonica, Odus, catpeople, dangerous, location, normally, vicinity |
| event\_trade · 40 | (fac \<= 5) and gold 10 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L41) Temple, Thunder, Karana, donation, boon, lord · request, gratitude |
| event\_trade · 43 | Beetle Eye Chest #13395 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L44) Karana, pleased, people, reward, serve, wills · gratitude • SummonItem Spell: Holy Armor #15011 • Faction Knights of Thunder #280 5 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 5 • Faction Guards of Qeynos #262 5 • AddEXP 200 |
| event\_trade · 52 | Chest of Faith #13289 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daedet_Losaren.lua#L53) Thunder, Temple, Antonica, supremely, populace, acolyte, service, storm • SummonItem Spell: Ward Undead #15218 • Faction Knights of Thunder #280 5 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 5 • Faction Guards of Qeynos #262 5 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05493

**Daenor Casthopur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daenor_Casthopur.lua)

NPC candidates 1053

**Inputs** · hail / neclo

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daenor_Casthopur.lua#L5) Hall, Sorcery, Daenor, Order, Three, practice, welcome, skills, wizard, learn · greeting · variable |
| event\_say · 6>7 | e.message:findi("neclo") → fac \< 6 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daenor_Casthopur.lua#L8) Neclo, Rheslar, Right, Qeynos, Hills, working, friend, thanks, fact, free · request, gratitude • SummonItem Note to Neclo #18823 |
| event\_say · 6>10 | e.message:findi("neclo") → otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Daenor_Casthopur.lua#L11) Order, Three, activities, monitoring, appalled, actions, begone · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05494

**Danaria Hollin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua)

NPC candidates 1066

**Inputs** · hail / delivery / find him

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 5 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua#L3) Erudian, tart • signal Karn\_Tassen · 1110, 1 |
| event\_waypoint\_arrive · 5 | e.wp == 8 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua#L6) Time, advancing, learn, level, keep, mind · question |
| event\_waypoint\_arrive · 7 | e.wp == 26 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua#L8) magnificent, workmanship, clock, piece |
| event\_signal · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua#L13) sockets, eyes, i'll, tart |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua#L18) Nice, delivery, madhouse, ruffians, manners, someone · greeting |
| event\_say · 19 | e.message:findi("delivery") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua#L20) Qeynos, Erudite, Freeport, coming, fellow, lackey, weeks, worst · directions |
| event\_say · 21 | e.message:findi("find him") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Danaria_Hollin.lua#L22) Freeport, Palatos, Kynarn, Danaria, painting, quick, sent, work · directions, gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05495

**Den Magason** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua)

NPC candidates 1153

**Inputs** · hail / rohand / shipments \| merchants / blank scroll sheets / Odus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 16 or e.wp == 43 or e.wp == 70 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L7) \[blank scroll sheets\] · Psst, Yeah, shipment, looking, special, scroll, sheets |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L13) \[Rohand / shipments\] · Den, Rohand, shipments, unloading, overseas, work · question |
| event\_say · 14 | e.message:findi("rohand") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L15) \[merchants\] · Captain, Rohand, Mermaid's, Lure, merchants, sailors, stories, scales, trades |
| event\_say · 16 | e.message:findi("shipments") or e.message:findi("merchants") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L17) \[Odus\] · Yeah, Odus, merchants, traders, goods |
| event\_say · 18 | e.message:findi("blank scroll sheets") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L19) Blank, Denny-boy, 2, shortage, friend, lately, scroll, sheets · trade, question |
| event\_say · 20 | e.message:findi("Odus") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L21) Odus, journey, hear, i've, it's · directions, question |
| event\_trade · 28 | gold 2 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L29) Yeah, Odus, Enjoy, buddies, pretty, came, fact, hard • SummonItem Blank Scroll Sheets #18006 • Faction Circle of Unseen Hands #223 2 • Faction Merchants of Qeynos #291 -2 • Faction Corrupt Qeynos Guards #230 2 • Faction Guards of Qeynos #262 -2 • Faction Kane Bayle #273 2 • AddEXP 200 |
| event\_trade · 38 | Package for Den #13784 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L39) Erudin, Since, Qeynos, Hills, Odus, customer, quality, samples, someone, started · request • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -2 • Faction Antonius Bayle #219 2 • Faction Coalition of Tradefolk #229 2 • Faction Guards of Qeynos #262 2 • AddEXP 200 |
| event\_trade · 47 | Snake Scales #13070 + High Quality Bear Skin #13752 + High Quality Wolf Skin #13755 + Bat Fur #13069 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Den_Magason.lua#L48) Odus, Ghil, consider, shipment, perfect, packed, square · request • SummonItem Note for Ghil #18796 • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -2 • Faction Antonius Bayle #219 2 • Faction Coalition of Tradefolk #229 2 • Faction Guards of Qeynos #262 2 • AddEXP 200 • GiveCash 0, 0, 5, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05496

**Dionna** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Dionna.lua)

NPC candidates 1069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Note from Fabian #13708 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Dionna.lua#L10) Fabian, returning, trouble, little, asked, lucky · gratitude, trade • GiveCash 0, 0, 6, 0 • AddEXP 1000 • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 5 • Faction Guards of Qeynos #262 5 • Faction Ring of Scale #304 -5 • Faction Mayong Mistmoore #285 -5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05471

**Donally Stultz** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Donally_Stultz.lua)

NPC candidates 1197

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Q.stage(e)==3 and Confession Document #2344 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Donally_Stultz.lua#L4) alive • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05497

**Dravel Axethrasher** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Dravel_Axethrasher.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05498

**Drawna Opimsor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Drawna_Opimsor.lua)

NPC candidates 1051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Drawna_Opimsor.lua#L2) Yeah, whiskers, lately, seems, we're, hard |
| event\_signal · - | — | signal Caleah\_Herblender · 1118, 1 |

## I05499

**Dun** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Dun.lua)

NPC candidates 1087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Wanted Poster #12620 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Dun.lua#L8) Tis, Jinkus, Northman, Halas, Qeynos, criminals, brethren, fugitive, poster, aware · request • SummonItem List of Qeynos Most Wanted #12622 • Faction Banker #5002 20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05500

**Earron Huntlan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Earron_Huntlan.lua)

NPC candidates 1106

**Inputs** · hail / kwint sent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Earron_Huntlan.lua#L4) Lion's, Main, Tavern, Allow, adventurer, selection, yourself, indulge, spirits · greeting |
| event\_say · 5 | e.message:findi("kwint sent") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Earron_Huntlan.lua#L6) Kwint, Gave, customers, drinking, brother, voucher, person · request, gratitude, question • SummonItem Scrap of Parchment #18821 |
| event\_trade · 13 | Scrap of Parchment #18821 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Earron_Huntlan.lua#L14) Kwint, trustworthy, someone, voucher · directions, question • Faction Merchants of Qeynos #291 -10 • Faction Circle of Unseen Hands #223 5 • Faction Antonius Bayle #219 -10 • Faction Coalition of Tradefolk #229 -10 • Faction Guards of Qeynos #262 -10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05501

**Ebon Strongbear** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ebon_Strongbear.lua)

NPC candidates 1130

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ebon_Strongbear.lua#L6) Steel, Warriors, Qeynos, Freeport, brotherhood, challenge, champion, welcome, taught · greeting |
| event\_trade · 12 | Recruitment Flyer #18707 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ebon_Strongbear.lua#L13) Steel, Warriors, Visit, Remember, preparations, represent, trainers, thought, battle · request, directions, question • SummonItem Dirty Training Tunic\* #13504 • Faction Steel Warriors #311 100 • Faction Guards of Qeynos #262 15 • Faction Corrupt Qeynos Guards #230 -15 • Faction The Freeport Militia #330 -15 • Faction Knights of Truth #281 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05502

**Edvard Tommels** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Edvard_Tommels.lua)

NPC candidates 1134

**Inputs** · hail / scrolls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Edvard_Tommels.lua#L6) \[Tesch Val scrolls\] · Had, Tesch, Val, information, incursion, knowledge, regarding, stopping · request, directions, gratitude, greeting, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Edvard_Tommels.lua#L6) Tesch, Val, scrolls |
| event\_say · 7 | e.message:findi("scrolls") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Edvard_Tommels.lua#L8) Splitpaw, collection, handsomely, preparing, scrolls, reward · request, directions, gratitude |
| event\_trade · 14 | Tanned Splitpaw Skin #18504 + Tanned Split Paw Skin #18505 + Tanned Split Paw Skin #18506 + Tanned Split Paw Skin #18507 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Edvard_Tommels.lua#L19) across, happen · request, gratitude · variable • SummonItem Karana's Tear #12076 • Faction Sirens of the Grotto #434 30 • AddEXP 5000 • GiveCash cp, sp, gp, pp |
| event\_trade · 25 | Tanned Splitpaw Skin #18504 or Tanned Split Paw Skin #18505 or Tanned Split Paw Skin #18506 or Tanned Split Paw Skin #18507 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Edvard_Tommels.lua#L30) across, happen · request, gratitude · variable • Faction Sirens of the Grotto #434 2 • AddEXP 5000 • GiveCash cp, sp, gp, pp |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05503

**Endric** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Endric.lua)

NPC candidates 1080

**Inputs** · aqueducts / beasts

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("aqueducts") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Endric.lua#L4) \[beasts\] · Aye, disappeared, aqueducts, horrible, playing, beasts |
| event\_say · 5 | e.message:findi("beasts") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Endric.lua#L6) \[child's\] · However, possibilities, appreciative, foolishly, evidence, child's · request |
| event\_trade · 12 | Small Tattered Dress #13713 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Endric.lua#L13) heartbroken, believe, child's, father, reward · request, gratitude • SummonItem pool Hematite #10018 \| Hematite #10018 \| Golden Ear Stud #10320 • Faction Guards of Qeynos #262 5 • Faction Antonius Bayle #219 5 • Faction Corrupt Qeynos Guards #230 -5 • Faction Circle of Unseen Hands #223 -5 • Faction Merchants of Qeynos #291 5 • GiveCash 0, 4, 0, 0 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05504

**Eracon Krengon** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eracon_Krengon.lua)

NPC candidates 1086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Wanted Poster #12620 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eracon_Krengon.lua#L5) Tis, Jinkus, Northman, Halas, Qeynos, criminals, brethren, fugitive, poster, aware · request • SummonItem List of Qeynos Most Wanted #12622 • Faction Banker #5002 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05505

**Eve Marsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua)

NPC candidates 1131

**Inputs** · hail / interested / agents / freeport / mail \| deliver \| interested \| highpass / deliver \| highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L6) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 7 | e.message:findi("interested") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L8) \[Highpass / Freeport\] · Highpass, Freeport, deliver, letters · request, question |
| event\_say · 9 | e.message:findi("agents") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L10) Sivina, Lutewhisper, Marton, Stringsinger, Ticar, Lorestring, Mistrana, Two, Notes, Tralyn, two-notes, husband, report |
| event\_say · 11>12 | e.message:findi("freeport") → not player:HasItem(18159) | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L13) Felisity, Starbright, North, Freeport, letter, guild, bard · request, directions • SummonItem Bardic Letter (Freeport) #18159 |
| event\_say · 11>15 | e.message:findi("freeport") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L16) Felisity, Starbright, already, deliver, letter, carry · request |
| event\_say · 18 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("highpass") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L19) \[agents / interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade |
| event\_say · 20 | e.message:findi("deliver") or e.message:findi("highpass") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L21) Lislia, Goldtune, Highpass, compensate, entrance, highkeep, troubles, pouch · request, directions • SummonItem Pouch of Mail (Highpass) #18152 |
| event\_trade · 28 | Pouch of Mail (Qeynos) #18165 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Eve_Marsinger.lua#L29) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 1550 • GiveCash 0, 0, gp, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05506

**Executioner** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Executioner.lua)

NPC candidates 1202

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Executioner.lua#L3) citizen, aside, step, talk |
| event\_waypoint\_arrive · 8 | e.wp == 14 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Executioner.lua#L9) Sir, called · question • signal Captain\_Tillin · 1068, 1 |
| event\_waypoint\_arrive · 11 | e.wp == 40 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Executioner.lua#L12) Jocub, Qeynos, against, crimes, guilty, mcneal, found · question |
| event\_waypoint\_arrive · 13 | e.wp == 41 | signal McNeal\_Jocub · 1099, 1 |
| event\_signal · - | — | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Executioner.lua#L19) Aye |

## I05507

**Exterminator Rasmon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Exterminator_Rasmon.lua)

NPC candidates 1144

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Exterminator_Rasmon.lua#L4) everywhere, cleaning, whiskers, rodents, willing · request, gratitude, greeting, question · variable |
| event\_trade · 10 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Exterminator_Rasmon.lua#L11) Qeynos, rodent-free, impressed, cleaners, yourself · variable • Faction Guards of Qeynos #262 1 • Faction Antonius Bayle #219 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction Circle of Unseen Hands #223 -1 • Faction Merchants of Qeynos #291 1 • AddEXP 50 • GiveCash 0, 4, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05508

**Faren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua)

NPC candidates 1159

**Inputs** · hail / bait / tacklebox / dwarf / irontoes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "fishing", 300000 |
| event\_timer · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L10) \[bite\] · Whoo, Darn, Seaweed, bite |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L15) \[bait\] · Hiya, catches, fishing, bought, can't, since · directions |
| event\_say · 16 | e.message:findi("bait") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L17) Captain, Rohand's, Secret, Recipe, Super, Magic, Catch, Lot, Sneed's, catch-a-lot, bought, brand, north, bait · directions |
| event\_say · 18 | e.message:findi("tacklebox") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L19) \[dwarf\] · Trumpy, tacklebox, knocked, can't, dwarf, water · question |
| event\_say · 20 | e.message:findi("dwarf") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L21) \[Irontoes\] · Trumpy, Irontoes, Fish's, Ale, hanging, torment, likes, i've, seen |
| event\_say · 22 | e.message:findi("irontoes") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L23) Irontoes, Kaladim, frequent, dwarves, basis, bunch, drunk |
| event\_signal · 28 | e.signal == 1 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L29) \[dwarf\] · Beren, bothering, dwarf, keeps • signal Guard\_Beren · 1090, 2 |
| event\_trade · 36 | Wooden Fishing Tackle #13702 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Faren.lua#L37) \[Irontoes\] · Irontoes, nothing, somehow, trouble, advice, clear · gratitude • SummonItem Hurrieta's Tunic #13129 • Faction Guards of Qeynos #262 4 • Faction Antonius Bayle #219 4 • Faction Corrupt Qeynos Guards #230 -5 • Faction Circle of Unseen Hands #223 -5 • Faction Merchants of Qeynos #291 4 • AddEXP 200 • GiveCash 9, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05509

**Fhara Semhart** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Fhara_Semhart.lua)

NPC candidates 1109

**Inputs** · tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("tax collection") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Fhara_Semhart.lua#L6) Taxes, Qeynos, Freeport, merchants, looking, afford, better, every · question • SummonItem Semhart's Tax Payment #13175 • Faction Merchants of Qeynos #291 -10 |

## I05510

**Fish Ranamer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Fish_Ranamer.lua)

NPC candidates 1100

**Inputs** · hail / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Fish_Ranamer.lua#L7) Fish's, Ale, Fish, Ranamer, Bruno, startin', trouble, welcome, joint, owner · greeting · variable |
| event\_say · 8 | e.message:findi("tax collection") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Fish_Ranamer.lua#L9) Taxes, Tax, Unless, business, course, drinks, folks, care · trade, question • SummonItem Ranamer's Tax Payment #13178 • Faction Merchants of Qeynos #291 -10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05511

**Gahlith Wrannstad** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gahlith_Wrannstad.lua)

NPC candidates 1055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 14 | player:HasItem(18718) | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gahlith_Wrannstad.lua#L15) Gahlith, Wrannstad, Wizard, inventory, recruits, training, crowded, glance · request, greeting, question |
| event\_say · 21 | e.message:findi("hail") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gahlith_Wrannstad.lua#L22) Gahlith, Wrannstad, Arch, Wizard, Order, Three · greeting · variable |
| event\_trade · 30 | Tattered Note #18718 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gahlith_Wrannstad.lua#L31) Gahlith, Master, Wizard's, Order, Hall, Sorcery, Kazlo, Naedra, Unsar, fundamentals, foundations, apprentice, difficulty, tinkering · directions, greeting • SummonItem Blue Training Robe\* #13508 • Faction Order of Three #342 100 • Faction Bloodsabers #221 -25 • Faction Guards of Qeynos #262 15 • Faction Opal Darkbriar #296 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05512

**Gahna Salbeen** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gahna_Salbeen.lua)

NPC candidates 1120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 2 | start 57 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gahna_Salbeen.lua#L13) profit, grand, city, plan · greeting |

## I05513

**Gash Flockwalker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gash_Flockwalker.lua)

NPC candidates 1138

**Inputs** · hail / assassin / black wood chip

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gash_Flockwalker.lua#L3) Still, Surefall, Glade, magnificent, glory, quite, shame, stone |
| event\_say · 4 | e.message:findi("assassin") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gash_Flockwalker.lua#L5) \[black wood chip\] · Unkempt, Druid, Assassin, carrying, believe, fortune, nearby, stands · hunt, directions, question • spawn2 Raffel\_Minnmorn · 1179, 0, 0, -100, 222, 3, 256 |
| event\_say · 7 | e.message:findi("black wood chip") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gash_Flockwalker.lua#L8) Unkempt, Druid, Long, Norrath, Tunarbos, Legend, Combine, Era, Druids, Gerael, Woodone, Surefall, Glade, centuries · directions |
| event\_waypoint\_arrive · 13 | e.wp == 17 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gash_Flockwalker.lua#L14) Even, Surefall, Glade, comparison, towering, beauty, ocean, pales |
| event\_waypoint\_arrive · 15 | e.wp == 27 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gash_Flockwalker.lua#L16) Surefall, Glade, better, tastes, tree |

## I05514

**Gehna Solbenya** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua)

NPC candidates 1076

**Inputs** · hail / serve karana / blessings to the flock / hunt bandit binders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua#L5) \[desire to serve Karana\] · Karana, Temple, Thunder, protection, blessings, guidance, accept, cleric · directions, greeting · variable |
| event\_say · 6 | e.message:findi("serve karana") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua#L7) \[deliver blessings to the flock / hunt bandit binders\] · blessings, acolyte, binders, deliver, skilled · request, hunt |
| event\_say · 8 | e.message:findi("blessings to the flock") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua#L9) \[require Karana's blessings\] · Plains, Karana, Ask, Karana's, blessings, followers, resident, chalice, require · request, directions • SummonItem Full Chalice #12103 |
| event\_say · 11 | e.message:findi("hunt bandit binders") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua#L12) Plains, Karana, Bandits, Among, Which, spectacles, spectacle, bestowed, returned, binders · directions, gratitude |
| event\_trade · 18 | Empty Chalice #12104 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua#L19) Karana, Study, service, scroll, thirst, flock, words • SummonItem pool Spell: Center #15219 \| Spell: Hammer of Wrath #15223 \| Spell: Root #15230 \| Spell: Soothe #15501 • Faction Knights of Thunder #280 5 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 5 • Faction Guards of Qeynos #262 5 • AddEXP 500 • GiveCash 16, 9, 0, 0 |
| event\_trade · 28 | Spectacle #12101 + Spectacle #12101 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua#L29) spectacles, received, bounty, paid • [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gehna_Solbenya.lua#L30) Excellent, Use, Karana, proficient, continued, against, bandits, healing • SummonItem pool Spell: Center #15219 \| Spell: Endure Poison #15227 • Faction Knights of Thunder #280 20 • Faction Bloodsabers #221 -20 • Faction Priests of Life #341 15 • Faction Guards of Qeynos #262 15 • AddEXP 500 • GiveCash 0, 1, 3, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05515

**Gharin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua)

NPC candidates 1081

**Inputs** · hail / job / lion's mane

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L7) \[job\] · Qeynos, instead, soldier, armies, future, myself |
| event\_say · 8 | e.message:findi("job") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L9) \[messenger / Jaggedpine\] · Antonius, Bayle, Jaggedpine, Lion's, Mane, messenger, tomorrow, morning, rather, fight |
| event\_say · 10 | e.message:findi("lion's mane") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L11) \[special brew\] · Lion's, Mane, Crow's, Still, expecting, enjoying, probably, shipment, believe · request |
| event\_say · 12 | otherwise | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L13) \[Lion's Mane\] · Jaggedpine, Treefolk, Matter, Lion's, Mane, carrying, tomorrow, mission, private, taking |
| event\_trade · 19 | Crow's Special Brew #13799 + Crow's Special Brew #13799 + Crow's Special Brew #13799 + Crow's Special Brew #13799 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L20) That's, handle, guess, tasty • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L21) That's, handle, guess, tasty • [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L22) That's, handle, guess, tasty • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Gharin.lua#L23) Oohhh, Jaggedpine, Anara, Treefolk, Ooohhhh, spinning, te'anara, feeling, little, silver · request, gratitude, trade • SummonItem Sealed Letter #18807 • Faction Guards of Qeynos #262 10 • Faction Antonius Bayle #219 10 • Faction Corrupt Qeynos Guards #230 -20 • Faction Circle of Unseen Hands #223 -20 • Faction Merchants of Qeynos #291 10 • AddEXP 8000 • GiveCash 0, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05516

**Ginleen Harltop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ginleen_Harltop.lua)

NPC candidates 1136

**Inputs** · hail / ebon strongbear

Source text matches [T03541](../../zones/qeynos/t-qeynos.md#t03541). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I05477

**Golden Maiden** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/1173.lua)

NPC candidates 1173

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 23 | set\_proximity xloc - 40, xloc + 40, yloc - 40, yloc + 40 |

## I05517

**Grahan Rothkar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua)

NPC candidates 1064

**Inputs** · hail / escaped catman / retrieve key seven / kerra isle \| erud's crossing / second escaped gladiator

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L5) \[escaped catman\] · Qeynos, Arena, business, escaped, catman, report, pens · greeting, question · variable |
| event\_say · 6 | e.message:findi("escaped catman") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L7) \[retrieve key seven\] · assistant's, imprisoned, gladiator, retrieve, battles · directions |
| event\_say · 8 | e.message:findi("retrieve key seven") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L9) \[Erud's Crossing\] · Hmmm, Seek, Nomala, Kerran, Erud's, Crossing, Erudin, Qeynos, Retrieve, Pen, Key, 7, between, catman · request, directions, gratitude |
| event\_say · 10 | e.message:findi("kerra isle") or e.message:findi("erud's crossing") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L11) Kerra, Isle, Nomala, Kerran, Erud's, Crossing, dangerous, island, isn't, place, stops |
| event\_say · 12 | e.message:findi("second escaped gladiator") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L13) Trained, Rumor, Steamfont, Mountains, gladiator, minotaurs, champion, greatest, homeland · request |
| event\_trade · 20 | Pen Key # 7 #20031 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L21) \[second escaped gladiator\] · assistance, gladiator, yourself, escaped, waiting · gratitude • SummonItem Bronze Broad Sword #5033 • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 2 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 2 • AddEXP 2550 • GiveCash 0, 0, 0, 2 |
| event\_trade · 31 | Minotaur Hero Shackles #12188 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L32) Steel, Warrior, gladiators, designed, greatest, yourself, bracers • SummonItem Hero Bracers #12189 • Faction Steel Warriors #311 75 • Faction Guards of Qeynos #262 15 • Faction Corrupt Qeynos Guards #230 -11 • Faction The Freeport Militia #330 -11 • Faction Knights of Truth #281 15 • AddEXP 640800 • GiveCash 0, 0, 0, 2 |
| event\_trade · 42 | Arena Lion Skin #13398 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L43) Steel, Warriors, Warrior, Live, brotherhood, crossed, welcome, salute, done · request, greeting • SummonItem Steel Warrior Bracer #13229 • Faction Steel Warriors #311 25 • Faction Guards of Qeynos #262 5 • Faction Corrupt Qeynos Guards #230 -3 • Faction The Freeport Militia #330 -3 • Faction Knights of Truth #281 5 • AddEXP 8000 |
| event\_trade · 52 | Sealed Letter #18894 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Grahan_Rothkar.lua#L53) Exit, challenge, encounter, victory, warrior, return · request • SummonItem Pen Key # 5 #20029 • unique\_spawn a\_young\_lion · 1303, 0, 0, -520, -120, -24.5, 0 • Faction Steel Warriors #311 5 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05518

**Guard Augos** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Augos.lua)

NPC candidates 1306

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Augos.lua#L3) Time · conflict · variable |

## I05519

**Guard Beren** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua)

NPC candidates 1090

**Inputs** · hail / dwarf / his kind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua#L3) \[dwarf\] · bleeding, friends, better, unless, dwarf · question |
| event\_say · 4 | e.message:findi("dwarf") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua#L5) \[his kind\] · Trumpy, Corshin, Commander, Bayle's, Faren, pestering, brother, friend, thinks, dwarf |
| event\_say · 6 | e.message:findi("his kind") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua#L7) Decent, murderers, anymore, thieves, chance, drunks |
| event\_waypoint\_arrive · 12 | e.wp == 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua#L13) brother, biting, little · question • signal Faren · 1159, 1 |
| event\_signal · 21 | e.signal == 1 and xloc == -145 and yloc == -247 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua#L22) See source |
| event\_signal · 23 | e.signal == 2 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua#L24) \[Trumpy\] · Don't, Trumpy, Irontoe, worry, care |
| event\_signal · 25 | e.signal == 5 and xloc == -145 and yloc == -247 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Beren.lua#L26) Heh, Speak, Corshin, troublemaker, yourself, looks |

## I05520

**Guard Calik** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Calik.lua)

NPC candidates 1149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Calik.lua#L3) Time · conflict · variable |

## I05521

**Guard Corshin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Corshin.lua)

NPC candidates 1091

**Inputs** · hail / bodies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Corshin.lua#L3) \[bodies\] · Guard, Corshin, Kiniss, Qeynos, anything, wouldn't, careful, service, several · warning, greeting · variable • signal Guard\_Beren · 1090, 5 |
| event\_say · 5 | e.message:findi("bodies") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Corshin.lua#L6) Qeynos, Commander, Bayle, aqueducts, dangerous, beneath, patrols, refuses |
| event\_signal · 11 | e.signal == 1 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Corshin.lua#L12) See source |

## I05522

**Guard Cyrillian** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Cyrillian.lua)

NPC candidates 1006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Cyrillian.lua#L2) See source |

## I05523

**Guard Dunix** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Dunix.lua)

NPC candidates 1181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Dunix.lua#L2) See source |

## I05524

**Guard Forbly** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Forbly.lua)

NPC candidates 1174

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Forbly.lua#L2) See source |

## I05525

**Guard Jerith** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Jerith.lua)

NPC candidates 1002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Jerith.lua#L8) See source |

## I05526

**Guard Kwint** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Kwint.lua)

NPC candidates 1151

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Kwint.lua#L4) \[Kwint sent\] · Qeynos, Lion's, Mane, Tavern, Antonica, Earron, Kwint, recommend, stopping, brother, mention, brewer · greeting, question · variable |
| event\_trade · 10 | Scrap of Parchment #18821 | Faction Guards of Qeynos #262 10 • Faction Antonius Bayle #219 10 • Faction Circle of Unseen Hands #223 -20 • Faction Corrupt Qeynos Guards #230 -20 • Faction Merchants of Qeynos #291 10 • AddEXP 8000 • GiveCash 8, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 24 | e.joined | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Kwint.lua#L25) Time · conflict · variable |

## I05527

**Guard Lasen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Lasen.lua)

NPC candidates 1150

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Lasen.lua#L6) blasted, really, wasn't, water, wish |
| event\_trade · 12 | Water Flask #13006 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Lasen.lua#L13) trouble, kind · request, gratitude • Faction Merchants of Qeynos #291 5 • Faction Circle of Unseen Hands #223 -10 • Faction Kane Bayle #273 5 • Faction Corrupt Qeynos Guards #230 -10 • Faction Guards of Qeynos #262 5 • GiveCash 4, 0, 0, 0 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05528

**Guard Mezzt** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Mezzt.lua)

NPC candidates 1001

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Mezzt.lua#L3) Haawwwl, Whasnsuud, grurffnunnnsuuuss |
| event\_signal · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Mezzt.lua#L8) See source |

## I05529

**Guard Naret** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Naret.lua)

NPC candidates 1152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Naret.lua#L3) Time · conflict · variable |

## I05530

**Guard Oleph** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Oleph.lua)

NPC candidates 1307

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Oleph.lua#L3) Time · conflict · variable |

## I05531

**Guard Perin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Perin.lua)

NPC candidates 1308

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Perin.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Perin.lua#L9) Perin, careful, smarts, talk · warning, greeting |

## I05532

**Guard Phaeton** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Phaeton.lua)

NPC candidates 1189

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Phaeton.lua#L2) See source |

## I05533

**Guard Quedal** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Quedal.lua)

NPC candidates 1309

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Quedal.lua#L3) Time · conflict · variable |

## I05534

**Guard Relam** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Relam.lua)

NPC candidates 1148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Relam.lua#L3) Time · conflict · variable |

## I05472

**Guard Sylus** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Guard_Sylus.lua)

NPC candidates 1182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 4 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Guard_Sylus.lua#L3) prisoner, along • signal #Riley\_Shplots · 1183, 1 |

## I05535

**Guard Sylus** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Sylus.lua)

NPC candidates 1314

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 4 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Sylus.lua#L3) haven't, along, fiend • signal #Willie\_Garrote · 1201, 4 |

## I05536

**Guard Tyrak** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Tyrak.lua)

NPC candidates 1310

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Tyrak.lua#L3) Time · conflict · variable |

## I05537

**Guard Urius** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Urius.lua)

NPC candidates 1200

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Urius.lua#L3) Qeynos, operating, thieves, walking, guards, though · greeting · variable |

## I05538

**Guard Wenbie** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Wenbie.lua)

NPC candidates 1147

**Inputs** · hail / voleen's bakery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Wenbie.lua#L7) Time · conflict · variable |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Wenbie.lua#L13) \[Voleen's Bakery\] · Qeynos, Voleen's, Bakery, muffins, brings, mighty, fine, love · greeting, question · variable |
| event\_say · 14 | e.message:findi("voleen's bakery") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Wenbie.lua#L15) Follow, easier, patrol, quick, both, show |
| event\_trade · 23 | Muffin #13014 + Muffin #13014 + Muffin #13014 + Muffin #13014 |  |
| event\_trade · 25 | Muffin #13014 + Muffin #13014 + Muffin #13014 |  |
| event\_trade · 27 | Muffin #13014 + Muffin #13014 |  |
| event\_trade · 29 | Muffin #13014 |  |
| event\_trade · - | — | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Guard_Wenbie.lua#L34) kindness, hungry, patrol, reward · request, gratitude |
| event\_trade · - | — | Faction Guards of Qeynos #262 1 |
| event\_trade · - | — | Faction Antonius Bayle #219 1 |
| event\_trade · - | — | Faction Merchants of Qeynos #291 1 |
| event\_trade · - | — | Faction Corrupt Qeynos Guards #230 -1 |
| event\_trade · - | — | Faction Circle of Unseen Hands #223 -1 |
| event\_trade · - | — | AddEXP 75 |
| event\_trade · - | — | GiveCash math.random(3, 5), 0, 0, 0 |
| event\_trade · 43 | math.random(10) == 1 | SummonItem Brass Ring #13053 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05539

**Hansl Bigroon** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua)

NPC candidates 1096

**Inputs** · hail / traveler of sorts / erudin / three great engineers / citizen of qeynos / titanic bridge / donation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L4) \[citizen of Qeynos / traveler of sorts\] · Qeynos, traveler, citizen, sorts · greeting, question · variable |
| event\_say · 5 | e.message:findi("traveler of sorts") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L6) Traveling, Erudin, dangerous, place, truly, care · question |
| event\_say · 7 | e.message:findi("erudin") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L8) \[titanic bridge / three great engineers\] · Erudin, designing, engineers, designed, shorten, titanic |
| event\_say · 9 | e.message:findi("three great engineers") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L10) Norrath, Young, architects, engineers, somewhere, reminds, finest · question |
| event\_say · 11 | e.message:findi("citizen of qeynos") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L12) \[titanic bridge\] · Erudin, authority, continent, designing, engineers, planning · directions |
| event\_say · 13 | e.message:findi("titanic bridge") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L14) Qeynos, Odus, Erudin, Antonius, Bayle, territories, impossible, opposition, adjacent, distance |
| event\_say · 15 | e.message:findi("donation") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L16) organization, services, pleased, friend, weekly • SummonItem Donation #13290 |
| event\_waypoint\_depart · 24 | e.wp == 0 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L25) doesn't, notice, drops, seems, walks · standing • set\_proximity xloc - 10, xloc + 10, yloc - 10, yloc +10 |
| event\_waypoint\_depart · 27 | e.wp == 13 | stop\_timer "repeat" |
| event\_waypoint\_depart · 30 | e.wp == 36 | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L31) Don't, discarded, respect, streets, ground, people · question • set\_timer "repeat", 320000 |
| event\_enter · - | — | [L37 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L37) catches, ground, note |
| event\_enter · - | — | SummonItem Sealed List #18835 |
| event\_timer · - | — | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Hansl_Bigroon.lua#L43) Don't, discarded, respect, streets, ground, people · question |

## I05540

**Indaria** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Indaria.lua)

NPC candidates 1082

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Indaria.lua#L4) daughter, seen · greeting, question |
| event\_trade · 10 | Doll #13712 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Indaria.lua#L11) composure, bursts, effort, locket, silver · trade • SummonItem Velvet Choker #1316 • Faction Guards of Qeynos #262 2 • Faction Antonius Bayle #219 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction Circle of Unseen Hands #223 -1 • Faction Merchants of Qeynos #291 1 • AddEXP 27440 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05541

**Jalorin Tar-Visgur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua)

NPC candidates 1034

**Inputs** · hail / fate \| challenge / elisi \| challenge / sent from erudin / incantations \| parchment / return

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | e.message:findi("hail") → stage == "introduced" or stage == "letter" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L11) \[sent from Erudin\] · Erudin, sent |
| event\_say · 9>12 | e.message:findi("hail") → stage == "challenge" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L13) \[forget about Elisi\] · Elisi, forget, told |
| event\_say · 9>14 | e.message:findi("hail") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L15) studies, busy · question |
| event\_say · 17 | stage == "challenge" and e.message:findi("fate") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L18) You've, pressed, luck • attack player.Name |
| event\_say · 20 | stage == "challenge" and e.message:findi("elisi") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L21) \[fate\] · Elisi, didn't, share, fate, quit |
| event\_say · 22>23 | stage == "introduced" or stage == "letter" → e.message:findi("sent from erudin") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L24) \[incantations\] · incantations, finish, sent · question |
| event\_say · 22>25 | stage == "introduced" or stage == "letter" → e.message:findi("incantations") or e.message:findi("parchment") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L26) \[return it to Brianna\] · Elisi, Brianna, parchment, return, left · request, question |
| event\_say · 22>27 | stage == "introduced" or stage == "letter" → e.message:findi("return") and not player:HasItem(21699) | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L28) Brianna, Erudin · request • SummonItem Scribbled Parchment #21699 • set\_global state\_key, "letter", 5, "F" |
| event\_trade · 37 | stage == "medal" and Tarnished Erudin Medal #21971 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L38) \[sent from Erudin\] · Erudin, course, sent • set\_global state\_key, "introduced", 5, "F" |
| event\_trade · 40 | stage == "note" and Note From Brianna #21969 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jalorin_Tar-Visgur.lua#L41) \[Forget about Elisi\] · Elisi's, Forget, Elisi, parchments, having, regret · request • set\_global state\_key, "challenge", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05542

**Joffrey Clay** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Joffrey_Clay.lua)

NPC candidates 1123

**Inputs** · hail / kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Joffrey_Clay.lua#L3) \[flute / Kelethin\] · Joffrey, Kelethin, visiting, learned, working, friend, trying · greeting |
| event\_say · 4 | e.message:findi("kelethin") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Joffrey_Clay.lua#L5) Faydwer, Tunare, Kelethin, beautiful, recommend, studying, visiting, chance |
| event\_waypoint\_arrive · 10 | e.wp == 1 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Joffrey_Clay.lua#L11) Belious, Kelethin, Tunare, learned, working, listen, care, free · question • signal Belious\_Naliedin · 1125, 1 |
| event\_waypoint\_arrive · 13 | e.wp == 2 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Joffrey_Clay.lua#L14) Ahem, Tunare, Pact, Joffrey, Clay, sung • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Joffrey_Clay.lua#L16) See source • DoAnim 58 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05543

**Jusean Evanesque** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua)

NPC candidates 1049

**Inputs** · hail / watch report / anehan and behroe / leanon and quinon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L5) \[watch reports\] · Jusean, League, Antonican, Bards, reliable, reports, someone, agents, member · greeting, question · variable |
| event\_say · 6 | e.message:findi("watch report") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L7) \[Anehan and Behroe / Leanon and Quinon\] · Qeynos, Anehan, Behroe, Leanon, Quinon, North, Gate, happening, stationed, entries, someone, working · directions |
| event\_say · 8 | e.message:findi("anehan and behroe") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L9) Anehan, Behroe, report, return, reward, docks, small · request, gratitude • SummonItem Jusean's Report Request #18021 |
| event\_say · 11 | e.message:findi("leanon and quinon") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L12) Leanon, North, Gates, Qeynos, Quinon, stationed, charge, during, either, return · request, directions • SummonItem Jusean's Report Request #18020 |
| event\_waypoint\_arrive · 18 | e.wp == 3 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L19) revealing, growls, fangs |
| event\_trade · 27 | Behroe's Report #18023 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L28) Behroe, Hmm, activity, sleeping, efforts, hotbed, little · gratitude · variable |
| event\_trade · 30 | Leanon's Report #18024 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L31) Leanon's, Here's, journals, troubles, little, report, i'll · variable |
| event\_trade · 33 | Anehan's Report #18022 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L34) Anehan's, Here's, journals, little, report, quick, cash · variable |
| event\_trade · 36 | Quinon's Report #18025 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Jusean_Evanesque.lua#L37) Quinon's, Here's, journals, troubles, little, report, i'll · variable |
| event\_trade · 41 | copper \> 0 | Faction League of Antonican Bards #284 3 • Faction Knights of Truth #281 3 • Faction Guards of Qeynos #262 3 • Faction Ring of Scale #304 -3 • Faction Mayong Mistmoore #285 -3 • AddEXP 500 • GiveCash copper, silver, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05544

**Karn Tassen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Karn_Tassen.lua)

NPC candidates 1110

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Karn_Tassen.lua#L2) Ooh, honey, yeah |
| event\_signal · - | — | signal Danaria\_Hollin · 1066, 1 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Karn_Tassen.lua#L8) shipment, supplies, welcome, bakery, humble · greeting · variable |
| event\_trade · 15 | Full Muffin Crate #1839 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Karn_Tassen.lua#L16) Here's, trouble, thanks, baker, notch, coin · gratitude, trade • GiveCash 0, 0, 7, 0 • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05545

**Kasine Paegra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua)

NPC candidates 1045

**Inputs** · hail / enchant bonethunder / order of thunder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua#L9) \[Order of Thunder\] · Rainkeeper, Kasine, Paegra, Order, Thunder, medallions, blessings, protect, travels, keeper |
| event\_say · 10 | e.message:findi("enchant bonethunder") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua#L11) Bonethunder, 500, enchant, ordered, coins, spell, both · trade |
| event\_say · 12 | standing \< 0 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua#L13) Knights, Thunder, Karana, yourself, proven, enemy, leave, sewer · standing |
| event\_say · 14 | e.message:findi("order of thunder") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua#L15) Order, Thunder, Knight, Along, Kasine, Paegra, charismatic, otherwise, superior, youngest, average · request, directions |
| event\_trade · 24 | Bonethunder Staff #6358 + gold 500 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua#L25) Rainkeeper, bestowed, defend, temple, weapon, power • SummonItem Bonethunder Staff #6358 |
| event\_trade · 27 | standing \> -1 and Order of Thunder #13287 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua#L28) Order, Thunder, Rainkeeper, protection, honorable, returned, person, serve · request • CastSpell 11, player.ID • Faction Knights of Thunder #280 10 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 7 • Faction Guards of Qeynos #262 7 |
| event\_trade · 35 | standing \> -1 and Order of Thunder #13288 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kasine_Paegra.lua#L36) Order, Thunder, Karana, Rainkeeper, blessings, happened, returned, drained, behind · request, gratitude • CastSpell 200, player.ID • Faction Knights of Thunder #280 20 • Faction Bloodsabers #221 -20 • Faction Priests of Life #341 15 • Faction Guards of Qeynos #262 15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05546

**Kazlo Naedra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua)

NPC candidates 1054

**Inputs** · hail / blank scroll sheets / supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua#L9) \[supplies\] · Kazlo, Naedra, Order, Three, distracting, supplies, running, studies, always · greeting · variable |
| event\_say · 10 | e.message:findi("blank scroll sheets") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua#L11) Hopefully, Surefall, merchants, harder, sheets, blank, every · directions |
| event\_say · 12>13 | e.message:findi("supplies") → fac \< 5 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua#L14) \[blank scroll sheets\] · Gahlith, inventory, replenish, almost, scroll, sheets |
| event\_say · 12>15 | e.message:findi("supplies") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua#L16) Order, Three, activities, monitoring, appalled, actions, begone · standing |
| event\_trade · 23 | Blank Scroll Sheets #18006 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua#L24) Here's, Order, Three, troubles, loyalty, little, noted, quick · variable • Faction Order of Three #342 5 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -5 • Faction Opal Darkbriar #296 -5 • AddEXP 500 • GiveCash 5, 1, 0, 0 |
| event\_trade · 32 | e.qglobals.niclaus\_arcane\_page == "issued" and Torn Parchment #13718 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua#L33) Whoever, Niclaus, protective, carried, trying, undead, found · standing • GiveCash 0, 3, 0, 0 • AddEXP 1200 • set\_global "niclaus\_arcane\_page", "complete", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 42 | e.wp == 10 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kazlo_Naedra.lua#L43) scroll, sheets, blank, guys, sale · question • signal Barthal · 1115, 3 |

## I05547

**Kinloc Flamepaw** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kinloc_Flamepaw.lua)

NPC candidates 1122

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kinloc_Flamepaw.lua#L6) Kinloc, Flamepaw, Arch, Magician, Order, Three · greeting · variable |
| event\_trade · 12 | Tattered Note #18719 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Kinloc_Flamepaw.lua#L13) Order, Three, Kinloc, Study, Yestura, guildmaster, important, introduce, magicians, welcome · greeting • SummonItem Blue Training Robe\* #13508 • Faction Order of Three #342 100 • Faction Bloodsabers #221 -25 • Faction Guards of Qeynos #262 15 • Faction Opal Darkbriar #296 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05548

**Klieb Torne** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Klieb_Torne.lua)

NPC candidates 1071

**Inputs** · hail / paw of opolla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "paw", 600000 |
| event\_timer · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Klieb_Torne.lua#L6) \[Paw of Opolla!\] · Paw, Opolla, Bwah, actually, believe, thinks · directions, question |
| event\_timer · - | — | signal Micc\_Koter · 1072, 1 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Klieb_Torne.lua#L12) Highpass, Nah, somewhere, thought, drinks, ain't, keep · trade, question · variable |
| event\_say · 13 | e.message:findi("paw of opolla") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Klieb_Torne.lua#L14) Heh, Buzz, business, mind · question • signal Micc\_Koter · 1072, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Klieb_Torne.lua#L26) Shut, Micc, kobold, dirty, hole |

## I05473

**Lanhern Firepride** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Lanhern_Firepride.lua)

NPC candidates 1305

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Lanhern_Firepride.lua#L4) adventurer, powerful, yourself, buying, little · greeting, question |
| event\_trade · 10 | Ogre Swill #13038 + Ogre Swill #13038 + Ogre Swill #13038 + Ogre Swill #13038 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Lanhern_Firepride.lua#L11) Mmmm, Burp, Hic, generosity, mmmoney, little, dona · gratitude • SummonItem Donation #13291 • Faction Merchants of Qeynos #291 5 • Faction Circle of Unseen Hands #223 -10 • Faction Antonius Bayle #219 5 • Faction Coalition of Tradefolk #229 5 • Faction Guards of Qeynos #262 5 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05549

**Lanhern Firepride** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lanhern_Firepride.lua)

NPC candidates 1155

**Inputs** · hail / superior armor / drinking skill

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lanhern_Firepride.lua#L3) \[superior armor\] · Firepride's, specialized, superior, traveler, though, armor |
| event\_say · 4 | e.message:findi("superior armor") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lanhern_Firepride.lua#L5) \[drinking skills\] · Kaladim, acquired, drinking, skills, armor, forge |
| event\_say · 6 | e.message:findi("drinking skill") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lanhern_Firepride.lua#L7) Kaladim, Maybe, Fish's, Ogre, Swill, backroom, dwarves, learned, someday, forget · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05550

**Lieutenant Arathur** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lieutenant_Arathur.lua)

NPC candidates 1085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 12 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lieutenant_Arathur.lua#L3) Guard, straight, stand • signal Guard\_Jerith · 1002, 1 • signal Guard\_Dunix · 1181, 1 |
| event\_waypoint\_arrive · 6 | e.wp == 28 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lieutenant_Arathur.lua#L7) Guard, straight, stand • signal Guard\_Beren · 1090, 1 • signal Guard\_Corshin · 1091, 1 |
| event\_waypoint\_arrive · 10 | e.wp == 38 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lieutenant_Arathur.lua#L11) Guard, straight, stand • signal Guard\_Mezzt · 1001, 1 • signal Guard\_Phaeton · 1189, 1 • signal Guard\_Cyrillian · 1006, 1 • signal Guard\_Forbly · 1174, 1 |

## I05551

**Lomarc** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lomarc.lua)

NPC candidates 1190

**Inputs** · hail / blank scroll sheets

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 16 or e.wp == 43 or e.wp == 70 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lomarc.lua#L7) \[blank scroll sheets\] · Psst, Yeah, shipment, looking, special, scroll, sheets |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lomarc.lua#L13) Don't, belong, stick, nose · question |
| event\_say · 14 | e.message:findi("blank scroll sheets") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lomarc.lua#L15) Blank, Denny-boy, 2, shortage, friend, lately, scroll, sheets · trade, question |
| event\_trade · 22 | Lomarc's Payment #18793 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lomarc.lua#L23) You'll, money, heck, punk · trade, question • [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lomarc.lua#L24) Fishbait, finished • attack player.Name |
| event\_trade · 26 | gold 2 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lomarc.lua#L27) Yeah, Odus, Enjoy, buddies, pretty, came, fact, hard • SummonItem Blank Scroll Sheets #18006 • Faction Circle of Unseen Hands #223 2 • Faction Merchants of Qeynos #291 -2 • Faction Corrupt Qeynos Guards #230 2 • Faction Guards of Qeynos #262 -2 • Faction Kane Bayle #273 2 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05552

**Lord Mrallon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lord_Mrallon.lua)

NPC candidates 1029

**Inputs** · tale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | fac \< 3 → e.message:findi("tale") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lord_Mrallon.lua#L8) Nyrein, Shadowstorm, Jaggedpine, However, Norrath, Nyrein's, Faceless, Plane, Fear, Tempest, Guard, Reaver, Essence, Hollowed · request, directions |
| event\_trade · 15 | Nyrein's Prayer #8919 + Tempest Rune #8951 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Lord_Mrallon.lua#L16) \[tale\] · Aaaah, Rainkeeper, Hollowed, Tempest, Stone, Guard, Jaggedpine, Within, Essence, Reaver, Cazic, Thule, cazic-thule, reminiscing · directions • SummonItem Hollowed Tempest Stone #8955 • Faction Knights of Thunder #280 10 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 7 • Faction Guards of Qeynos #262 7 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05553

**Madame Serena** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua)

NPC candidates 1092

**Inputs** · follow / no one \| agnostic / bristlebane / Bertoxxulous / brell / cazic \| thule / innoruuk / karana / marr / erollisi / mithaniel / prexus / quellious / rodcet nife / tribunal / tunare / veeshan / zek / ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.message:findi("follow") → e.message:findi("no one") or e.message:findi("agnostic") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L9) agnostic, chosen, hearth, holds, power |
| event\_say · 7>10 | e.message:findi("follow") → e.message:findi("bristlebane") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L11) Crow's, sundown, thieves, better, stray, king · directions |
| event\_say · 7>12 | e.message:findi("follow") → e.message:findi("Bertoxxulous") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L13) catacombs, contain, haven, place, safe |
| event\_say · 7>14 | e.message:findi("follow") → e.message:findi("brell") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L15) Stay, beneath, usually, enemy, place, power |
| event\_say · 7>16 | e.message:findi("follow") → e.message:findi("cazic") or e.message:findi("thule") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L17) acquaintance, forewarned, elvish, bark, best · directions |
| event\_say · 7>18 | e.message:findi("follow") → e.message:findi("innoruuk") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L19) Nektulos, father, forth, dark, hate, pace |
| event\_say · 7>20 | e.message:findi("follow") → e.message:findi("karana") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L21) Travel, catacombs, plunder, thunder, city, easy · directions |
| event\_say · 7>22>23 | e.message:findi("follow") → e.message:findi("marr") → e.message:findi("erollisi") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L24) Karana's, Paw, strong, enjoy, truly, love, ways |
| event\_say · 7>22>25 | e.message:findi("follow") → e.message:findi("marr") → e.message:findi("mithaniel") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L26) Mister, Bloodheart, catacombs, forth, valor, part, true · greeting |
| event\_say · 7>22>27 | e.message:findi("follow") → e.message:findi("marr") → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L28) Which, Marr, work · question |
| event\_say · 7>30 | e.message:findi("follow") → e.message:findi("prexus") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L31) Kedge, Jaggedpine, created, someone, freaks, caves, deep |
| event\_say · 7>32 | e.message:findi("follow") → e.message:findi("quellious") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L33) tranquility, fighting, child, elves, heart |
| event\_say · 7>34 | e.message:findi("follow") → e.message:findi("rodcet nife") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L35) Zutros, Highpass, brought, healing, forth, gates, power |
| event\_say · 7>36 | e.message:findi("follow") → e.message:findi("tribunal") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L37) Start, Freeport, unafraid, justice, mission, crimes, unpaid · request |
| event\_say · 7>38 | e.message:findi("follow") → e.message:findi("tunare") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L39) Walk, Karana, troubles, comfort, fields, mother, cease · directions |
| event\_say · 7>40 | e.message:findi("follow") → e.message:findi("veeshan") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L41) cities, mother, alone, aware, blood · conflict |
| event\_say · 7>42 | e.message:findi("follow") → e.message:findi("zek") | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L43) Blackburrow, battle, fray, join, true · conflict |
| event\_say · 7>44 | e.message:findi("follow") → e.message:findi("ro") | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L45) Freeport, ablaze, north, body, foot, land · directions |
| event\_trade · 52 | gold 50 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Madame_Serena.lua#L53) Fifty, Mizr, Mar, Neriak, another, fortune, library, n'mar, gold · request, trade, question • SummonItem Rune of Fortune #10531 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05554

**Mar Sedder** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Mar_Sedder.lua)

NPC candidates 1113

**Inputs** · hail / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Mar_Sedder.lua#L7) Tin, Soldier, Feel, previously, weapons, brings, browse, finest · greeting, question · variable |
| event\_say · 8 | e.message:findi("tax collection") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Mar_Sedder.lua#L9) Boy, Sheesh, guards, goons, taxes, call, days · variable • Faction Merchants of Qeynos #291 -10 • SummonItem Sedder's Tax Payment #13171 |

## I05555

**Marlin Bizmite** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Marlin_Bizmite.lua)

NPC candidates 1003

**Inputs** · hail / prexus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Marlin_Bizmite.lua#L4) fisherman, pastime, suggest, fellow, stench · greeting, question |
| event\_say · 5 | e.message:findi("prexus") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Marlin_Bizmite.lua#L6) Prexus, Marlin, blessing, another, fishing, chance, coming · directions |

## I05556

**McNeal Jocub** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua)

NPC candidates 1099

**Inputs** · hail / low / shipment / blackburrow stout / moonstone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L5) poodlewalkers, showin', drinks, start, fish |
| event\_say · 6 | e.message:findi("low") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L7) \[Blackburrow Stout / pick up my shipment\] · Blackburrow, Stout, themselves, shipment, supplier, brewers, someone |
| event\_say · 8 | e.message:findi("shipment") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L9) Qeynos, Hills, Somewhere, Gnasher, called, moving, gnoll, night, note · request, directions • SummonItem Tattered Note #18800 |
| event\_say · 11 | e.message:findi("blackburrow stout") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L12) \[moonstone\] · Blackburrow, Stout, Fish's, Backroom, Qeynos, Guards, moonstone, wouldn't, illegal, finest, gnolls · trade, question |
| event\_say · 13 | e.message:findi("moonstone") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L14) Looking, Captain, Tillin, Qeynos, Guards, moonstones, moonstone, getting, gnolls, hunt · hunt, question |
| event\_waypoint\_arrive · 19 | e.wp == 5 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L20) \[low\] · Blast, running |
| event\_signal · - | — | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L26) alive |
| event\_trade · 35 | Case of Blackburrow Stout #13131 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L36) Here's, little, dough, spend, work • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • AddEXP 500 • GiveCash 12, 3, 0, 0 |
| event\_trade · 44 | Moonstone #10070 + Moonstone #10070 + Moonstone #10070 + Moonstone #10070 |  |
| event\_trade · 46 | Moonstone #10070 + Moonstone #10070 + Moonstone #10070 |  |
| event\_trade · 48 | Moonstone #10070 + Moonstone #10070 |  |
| event\_trade · 50 | Moonstone #10070 |  |
| event\_trade · 53 | moonstone \> 0 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/McNeal_Jocub.lua#L55) Don't, Guards, customer, tellin', myself, paying, came • SummonItem Black Burrow Stout #13107 · 1 • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05557

**Menkes Tabolet** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua)

NPC candidates 1142

**Inputs** · hail / rat fur cap / rat pelt cape / snake fang necklace / lucky rat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L8) \[rat fur cap / rat pelt cape / snake fang necklace / lucky rat's foot necklace\] · Qeynos, Maybe, handmade, necklace, citizen, genuine, lovely · greeting, question |
| event\_say · 9 | e.message:findi("rat fur cap") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L10) Rat, You're, 2, 3, specialty, happens, pieces, gold, i'll · request, trade, question · variable |
| event\_say · 11 | e.message:findi("rat pelt cape") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L12) 3, 4, Qeynos, specialty, everyone, happens, perfect, wearing · trade |
| event\_say · 13 | e.message:findi("snake fang necklace") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L14) 3, 2, Crow's, attention, specialty, anywhere, necklace, happens · request, trade · variable |
| event\_say · 15 | e.message:findi("lucky rat") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L16) Highpass, specialty, luckiest, necklace, whiskers, exactly · request, trade |
| event\_waypoint\_arrive · 21 | e.wp == 6 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L22) Special, necklaces, discount, prices, snakes, caps |
| event\_waypoint\_arrive · 23 | e.wp == 9 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L24) Custom, capes, cheap, made, pelt |
| event\_waypoint\_arrive · 25 | e.wp == 12 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L26) Feeling, Gnoll, Fire, Satisfaction, guaranteed, attacking, necklace, beetles, looking · question |
| event\_waypoint\_arrive · 27 | e.wp == 17 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L28) Special, necklaces, discount, prices, snake, caps |
| event\_waypoint\_arrive · 29 | e.wp == 23 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L30) Feeling, Gnoll, Fire, Satisfaction, guaranteed, attacking, necklace, beetles, looking · question |
| event\_waypoint\_arrive · 31 | e.wp == 27 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L32) Menkes, business, discount, fashions, jewelry, menkes' |
| event\_trade · 38 | Piece of Rat Fur #13064 + Piece of Rat Fur #13064 + gold 3 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L39) Enjoy, friends, myself, best, work • SummonItem Rat Fur Cap #1050 • Faction Qeynos Citizens #121 5 • AddEXP 200 |
| event\_trade · 44 | Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + gold 4 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L45) Karanas, nights, stormy, turned, it'll, cape • SummonItem Rat Pelt Cape #1051 • Faction Qeynos Citizens #121 5 • AddEXP 200 |
| event\_trade · 50 | Snake Fang #13067 + Snake Fang #13067 + Snake Fang #13067 + gold 2 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L51) Enjoy, friends, myself, best, work • SummonItem Snake Fang Necklace #1052 • Faction Qeynos Citizens #121 5 • AddEXP 200 |
| event\_trade · 56 | Rat Foot #13065 + Rat Whiskers #13071 + Honey Mead #13033 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Menkes_Tabolet.lua#L57) Enjoy, necklace, quality, someone, friend, higher · directions • SummonItem Rat's Foot Necklace #1053 • Faction Qeynos Citizens #121 5 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05558

**Mespha Tevalian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Mespha_Tevalian.lua)

NPC candidates 1059

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18720) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Mespha_Tevalian.lua#L11) Mespha, Tevalian, Enchanter, inventory, recruits, training, glance, greets · request, greeting, question |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Mespha_Tevalian.lua#L17) Mespha, Tevalian, Arch, Enchantress, Order, Three, Qeynos, Rumors, Bloodsabers, underground, themselves, spreading, citizens, recently · greeting · variable |
| event\_trade · 23 | Tattered Note #18720 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Mespha_Tevalian.lua#L24) Order, Three, Wear, represent, welcome, learn, robe · greeting · variable • SummonItem Blue Training Robe\* #13508 • Faction Order of Three #342 100 • Faction Bloodsabers #221 -25 • Faction Guards of Qeynos #262 15 • Faction Opal Darkbriar #296 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05559

**Micc Koter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua)

NPC candidates 1072

**Inputs** · hail / paw of opolla / ranger / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua#L4) Don't, Klieb, Qeynos, opportunity, relatively, associate, ourselves, friends · greeting · variable |
| event\_say · 5 | e.message:findi("paw of opolla") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua#L6) Paw, Opolla, Buy, Brandy, information, anything, claiming, supposed, except · directions, trade |
| event\_say · 7 | e.message:findi("ranger") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua#L8) Beats, Try, Surefall, Glade, goodies, goodie, north, hang, near · directions |
| event\_say · 9 | e.message:findi("gnoll") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua#L10) Klieb, Heh, upright, humans, stinky, stupid, dirty • signal Klieb\_Torne · 1071, 1 |
| event\_trade · 17 | Brandy #13034 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua#L18) \[ranger\] · Plains, Karana, Caninel, Paw, Opolla, Heck, Klieb, location, ol'klieb, remember, finding, looking |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 24 | e.signal == 1 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua#L25) See source |
| event\_signal · 26 | e.signal == 2 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Micc_Koter.lua#L27) \[gnoll\] · Lighten, Klieb, sometimes, gnoll, dang · question |

## I05560

**Miltiades Tal-Azroth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua)

NPC candidates 1007

**Inputs** · hail / paladin of karana / test / fashioning your materials / armguard / boot / bracer / breastplate / gauntlet / greave / helm / final favor / responsible

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L6) \[Paladin of Karana\] · Miltiades, Tal, Azroth, Crusader, Karana, Qeynos, Holy, Warrior, Paladin, enlightenment, salutations, knowledge, complete, gathered · directions, greeting · variable |
| event\_say · 7 | e.message:findi("paladin of karana") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L8) \[tests\] · Knight, Karana, excellent, devotion, training, yourself, series · variable |
| event\_say · 9 | e.message:findi("test") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L10) \[fashioning your materials\] · Rainkeepers, Assembly, Kit, Qeynos, Combining, fashioning, materials, assorted, material, recruits · request, question |
| event\_say · 11 | e.message:findi("fashioning your materials") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L12) \[want / Helm / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Excellent, Rainkeepers, Assembly, Kit, Simply, Rainkeeper, Helm, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplate, materials · request · variable • SummonItem Rainkeepers Assembly Kit #17264 |
| event\_say · 14 | e.message:findi("armguard") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L15) Rainkeepers, Armguards, Mold, 2, Bricks, Crude, Iron, 1, Snake, Fang, Burned, Lightstone, Fishing, Bait • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 17 | e.message:findi("boot") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L18) Rainkeepers, Boot, Mold, 3, Bricks, Crude, Iron, 1, Patch, Gnoll, Fur, Giant, Snake, Fang • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L21) Rainkeepers, Bracer, Mold, 1, Brick, Crude, Iron, 2, Gnoll, Pup, Scalps, Patch, Fur, Water • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 23 | e.message:findi("breastplate") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L24) \[final favor\] · Rainkeepers, Breastplate, Mold, 5, Bricks, Crude, Iron, 1, Coyote, Skull, Golden, Bandit, Tooth, Young • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 26 | e.message:findi("gauntlet") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L27) Rainkeepers, Gauntlets, Mold, 3, Bricks, Crude, Iron, 1, Chunk, Meat, Shadow, Wolf, Paw, 2 • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 29 | e.message:findi("greave") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L30) Rainkeepers, Greaves, Mold, 4, Bricks, Crude, Iron, 2, Ruined, Lion, Skins, 1, Spider, Legs • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 32 | e.message:findi("helm") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L33) Rainkeepers, Helm, Mold, 2, Bricks, Crude, Iron, 1, Patch, Gnoll, Fur, Large, Snake, Skin • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 35 | e.message:findi("final favor") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L36) \[responsible\] · Qeynos, Hills, Sayers, However, Bloodsabers, Bloodsaber, responsibility, responsible, messengers, happened, messages · request |
| event\_say · 37 | e.message:findi("responsible") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L38) Tovax, Vmar, Having, Bloodsabers, 2, Enchanted, Wisp, Globes, Karana, necromancer, necklace, numbered, suitable, believe · request, directions, gratitude |
| event\_trade · 45 | Tovaxs Necklace #27414 + Enchanted Wisp Globe #27415 + Enchanted Wisp Globe #27415 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Miltiades_Tal-Azroth.lua#L46) Bloodsabers, Karana, forever, allow, live · request • SummonItem Rainkeepers Defender Blade #27488 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05561

**Moran Smith** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Moran_Smith.lua)

NPC candidates 1078

**Inputs** · hail / freeport militia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 9 | e.signal == 2 | start 60 |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Moran_Smith.lua#L17) \[Freeport Militia\] · Moran, Freeport, Qeynos, Militia, traveled, city, love, stay · greeting |
| event\_say · 18 | e.message:findi("freeport militia") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Moran_Smith.lua#L19) Freeport, Militia, adventurers, muscles, nothing, reason, dozen |

## I05562

**Morty Prysmith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Morty_Prysmith.lua)

NPC candidates 1154

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Morty_Prysmith.lua#L3) Try, Ogre, Swills, consistency, straight, dagger, place, stand · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05563

**Nesiff Tallaherd** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nesiff_Tallaherd.lua)

NPC candidates 1098

**Inputs** · hail / guard weleth / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nesiff_Tallaherd.lua#L9) \[Guard Weleth\] · Nesiff, Tallaherd, Nesiff's, Wooden, Weapons, Qeynos, Even, Guard, Weleth, woodworker, operator, service, arrows, finest · gratitude, greeting · variable |
| event\_say · 10 | e.message:findi("guard weleth") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nesiff_Tallaherd.lua#L11) Guard, Weleth, Qeynos, North, Gate, responsible, purchasing, stationed, supplies, usually · directions |
| event\_say · 12 | e.message:findi("tax collection") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nesiff_Tallaherd.lua#L13) Tax, High, Weleth, yesterday, business, already, longer, taking · question • Faction Merchants of Qeynos #291 -10 • SummonItem Tallaherd's Tax Payment #13173 |
| event\_trade · 22 | Crate of Defective Arrows #13925 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nesiff_Tallaherd.lua#L23) Weleth, business, shipment, account, invoice, mistake · request, gratitude, standing, question • SummonItem Slip of Parchment #18824 • Faction Merchants of Qeynos #291 10 • Faction Circle of Unseen Hands #223 -20 • Faction Antonius Bayle #219 10 • Faction Coalition of Tradefolk #229 10 • Faction Guards of Qeynos #262 10 • AddEXP 8000 |
| event\_trade · 32 | Claim Check #18012 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nesiff_Tallaherd.lua#L33) Vesteri, Anara, te'anara, likes, hope, sent · question • SummonItem Wooden Statue #13864 • Faction Merchants of Qeynos #291 10 • Faction Circle of Unseen Hands #223 -20 • Faction Antonius Bayle #219 10 • Faction Coalition of Tradefolk #229 10 • Faction Guards of Qeynos #262 10 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05564

**Nindle Hogster** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nindle_Hogster.lua)

NPC candidates 1191

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nindle_Hogster.lua#L3) accompanies, adventuring, relieves, fishing, really · greeting |

## I05565

**Nostahla Westfend** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Nostahla_Westfend.lua)

NPC candidates 1121

**Inputs** · hail

Source text matches [T03599](../../zones/qeynos/t-qeynos.md#t03599). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I05598

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/player.lua#L7) Warehnn, Awlne, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I05566

**Rabley Trumend** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Rabley_Trumend.lua)

NPC candidates 1129

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Rabley_Trumend.lua#L3) Buy, conversation, selling, tavern · trade |

## I05567

**Raffel Minnmorn** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Raffel_Minnmorn.lua)

NPC candidates 1179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "talk", 60000 |
| event\_timer · 6 | e.timer == "talk" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Raffel_Minnmorn.lua#L7) Pardon, Gash, Flockwalker, Surefall, Glade, hails, named, seen · question • stop\_timer "talk" • signal Tasya\_Huntlan · 1104, 2 |

## I05568

**Raz The Rat Misk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Raz_The_Rat_Misk.lua)

NPC candidates 1089

**Inputs** · hail / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Raz_The_Rat_Misk.lua#L4) Spare, 3, decent, master, gold, meal · trade, question |
| event\_say · 5 | e.message:findi("favor") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Raz_The_Rat_Misk.lua#L6) 5, probably, willing, reward, found, owner · gratitude, trade |
| event\_trade · 13 | gold 5 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Raz_The_Rat_Misk.lua#L14) Best, Maybe, Crow, North, Qeynos, Everyone, locating, missing, always, giving, master · directions • SummonItem Tattered Leather Pouch #17600 • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Qeynos #291 -10 • Faction Corrupt Qeynos Guards #230 10 • Faction Guards of Qeynos #262 -10 • Faction Kane Bayle #273 10 • AddEXP 200 |
| event\_trade · 23 | gold 3 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Raz_The_Rat_Misk.lua#L24) \[favor\] · another, further, trouble, master, favor · gratitude • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Qeynos #291 -10 • Faction Corrupt Qeynos Guards #230 10 • Faction Guards of Qeynos #262 -10 • Faction Kane Bayle #273 10 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05569

**Renic Losaren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Renic_Losaren.lua)

NPC candidates 1046

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18715) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Renic_Losaren.lua#L11) Renic, Losaren, Karana, inventory, training, recruit, become, cleric · request, greeting, question |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Renic_Losaren.lua#L17) Temple, Thunder, Knights, welcome, guide, serve, ease, feel · greeting · variable |
| event\_trade · 24 | Tattered Note #18715 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Renic_Losaren.lua#L25) Temple, Thunder, Karana, Priest, practice, welcome, friend, skills, learn · request, greeting • SummonItem Old Gray Tunic\* #13505 • Faction Knights of Thunder #280 100 • Faction Bloodsabers #221 -100 • Faction Priests of Life #341 75 • Faction Guards of Qeynos #262 75 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05474

**Riley Shplots** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Riley_Shplots.lua)

NPC candidates 1183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Q.stage(e)==1 and Confession Document #2344 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Riley_Shplots.lua#L5) Willie, investigator, confession, signed, next, send • Depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05570

**Runethar Hamest** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua)

NPC candidates 1128

**Inputs** · hail / need guidance / follower of karana \| wish to assist \| retrieve / follower of karana / wish to assist \| retrieve / drosco

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18710) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L13) Runethar, Hamest, Karana, inventory, training, paladin, recruit, become · request, greeting, question |
| event\_signal · - | — | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L18) Hire, Wolten, Drosco, touch, soon |
| event\_say · 22 | e.message:findi("hail") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L23) \[need guidance / already a follower of Karana\] · Temple, Thunder, Karana, follower, guidance, paladins, already, clerics · greeting, question |
| event\_say · 24 | e.message:findi("need guidance") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L25) Gehna, Solbenya, assist, church, forth, speak |
| event\_say · 26>27>28 | e.message:findi("follower of karana") or e.message:findi("wish to assist") or e.message:findi("retrieve") → player:GetFaction(NPC) \<= 4 → e.message:findi("follower of karana") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L29) \[wish to assist Lord Bayle\] · Qeynos, Guard, Karana, Antonius, Bayle, Lord, destruction, children, requests, together, assist · question |
| event\_say · 26>27>30 | e.message:findi("follower of karana") or e.message:findi("wish to assist") or e.message:findi("retrieve") → player:GetFaction(NPC) \<= 4 → e.message:findi("wish to assist") or e.message:findi("retrieve") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L31) \[gnolls of Blackburrow / retrieve the Bayle list\] · Qeynos, Guard, Blackburrow, Report, Captain, Tillin, Thunder, Staff, Bayle, destruction, retrieve, believe, command, assist · gratitude |
| event\_say · 26>33 | e.message:findi("follower of karana") or e.message:findi("wish to assist") or e.message:findi("retrieve") → player:GetFaction(NPC) == 5 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L34) Temple, Thunder, appreciates, importance, recognized, devotion, friend |
| event\_say · 26>35 | e.message:findi("follower of karana") or e.message:findi("wish to assist") or e.message:findi("retrieve") → otherwise | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L36) Knights, Thunder, Karana, yourself, proven, enemy, leave, sewer · standing |
| event\_say · 38 | e.message:findi("drosco") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L39) Sir, Drosco, Knight, Thunder, Wolten, knowledge, believe, missing, reports, search · question |
| event\_trade · 46 | Tattered Note #18710 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L47) Temple, Thunder, Wear, Karana, Gehna, Solbenya, complete, wherever, protect, welcome, duties · gratitude, greeting · variable • Faction Knights of Thunder #280 100 • Faction Bloodsabers #221 -100 • Faction Priests of Life #341 75 • Faction Guards of Qeynos #262 75 • QuestReward Old Gray Tunic\* #13505 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 53 | player:GetFaction(NPC) \< 3 and Bayle List II #18809 + Thunder Staff #6357 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Runethar_Hamest.lua#L54) \[enchant Bonethunder\] · Antonius, Bayle, Temple, Bonethunder, Kasine, Rainkeeper, enchantment, disciples, enchanted, enchant, pleased · directions • Faction Knights of Thunder #280 50 • Faction Bloodsabers #221 -50 • Faction Priests of Life #341 37 • Faction Guards of Qeynos #262 37 • QuestReward Bonethunder Staff #6358 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05571

**Sansa Nusk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sansa_Nusk.lua)

NPC candidates 1124

**Inputs** · hail / fabian / special things / troll guts

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sansa_Nusk.lua#L7) Wind, Spirit's, Song, Sansa, welcome, bards, local · greeting |
| event\_say · 8 | e.message:findi("fabian") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sansa_Nusk.lua#L9) Fabian, Anyhow, Unfortunately, customers, business, heaviest, fingers, procure |
| event\_say · 10 | e.message:findi("special things") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sansa_Nusk.lua#L11) Uhh, Fabian, strings, troll, guts, made, uhhh |
| event\_say · 12 | e.message:findi("troll guts") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sansa_Nusk.lua#L13) Fabian, Trouble, Trolls, Karanas, Anyhow, resonance, sometimes, suppliers, provide, strings · request, directions, gratitude |
| event\_trade · 19 | Bag of Troll Guts #13703 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sansa_Nusk.lua#L20) Fabian, already, asking, bother, hurry, made · request • SummonItem Lute Strings #13709 • Faction League of Antonican Bards #284 30 • Faction Knights of Truth #281 30 • Faction Guards of Qeynos #262 30 • Faction Ring of Scale #304 -30 • Faction Mayong Mistmoore #285 -30 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05599

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/script_init.lua)

Source text matches [T03636](../../zones/qeynos/t-qeynos.md#t03636). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I05572

**Solani Dayadil** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Solani_Dayadil.lua)

NPC candidates 1094

**Inputs** · hail / deal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 9 | e.signal == 2 | start 59 |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Solani_Dayadil.lua#L17) \[deal\] · Antonius, Bayle, Surefall, Glade, inevitable, increase, merchant, fellow, people |
| event\_say · 18 | e.message:findi("deal") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Solani_Dayadil.lua#L19) Bayle, treehuggers, purchase, minimum, happy, hides |

## I05573

**Sollari Bekines** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua)

NPC candidates 1050

**Inputs** · hail / young bard in search of training / i am ready to begin / helm / bracer / armguard / boot / greave / gauntlet / breastplate / final exercise

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L6) \[young bard in search of training\] · Sollari, Bekines, League, Antonican, Bards, entering, guidance, training, concert, seeking · greeting |
| event\_say · 7 | e.message:findi("young bard in search of training") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L8) \[ready to begin\] · songweaver, completed, exercises, gathering, knowledge |
| event\_say · 9 | e.message:findi("i am ready to begin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L10) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Wind, Spirits, Assembly, Kit, Armor, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, applicable, quantities · request • SummonItem Wind Spirits Assembly Kit #17269 |
| event\_say · 12 | e.message:findi("helm") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L13) 2, Bricks, Crude, Iron, 1, Coyote, Skull, Bat, Fur, Honey, Mead, Wind, Spirits, Helm • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 15 | e.message:findi("bracer") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L16) 1, Brick, Crude, Iron, Gnoll, Backbone, Scoutsmans, Documents, Throwing, Spear, Wind, Spirits, Bracer, assembly • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 18 | e.message:findi("armguard") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L19) 2, Bricks, Crude, Iron, Ruined, Wolf, Pelts, 1, Diseased, Pelt, Arrow, Wind, Spirits, Armguards • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 21 | e.message:findi("boot") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L22) 3, Bricks, Crude, Iron, 1, Brown, Bear, Femur, 2, Blackburrow, Gnoll, Pelts, Wind, Spirits • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 24 | e.message:findi("greave") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L25) 4, Bricks, Crude, Iron, 1, Giant, Spider, Egg, Sack, Black, Wolf, Tooth, Bottle, Young • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 27 | e.message:findi("gauntlet") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L28) 3, Bricks, Crude, Iron, 1, Giant, Fire, Beetle, Carapace, Lion, Tooth, 2, Spider, Legs • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 30 | e.message:findi("breastplate") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L31) \[final exercise\] · 5, Bricks, Crude, Iron, 1, Low, Quality, Bear, Skin, Woven, Spider, Silk, Lock, Scarecrow • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 33 | e.message:findi("final exercise") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L34) 2, Vials, Gnoll, Blood, Pelvises, Qeynos, Songweaver, instructed, alchemist, creatures, antidote, furballs · request, gratitude, standing, conflict |
| event\_trade · 41 | Vial of Gnoll Blood #27423 + Vial of Gnoll Blood #27423 + Gnoll Pelvis #27424 + Gnoll Pelvis #27424 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sollari_Bekines.lua#L42) components, brought, require, gnolls, blade · request · variable • SummonItem Wind Spirits Longsword #27493 • Faction League of Antonican Bards #284 1 • Faction Merchants of Qeynos #291 1 • Faction Guards of Qeynos #262 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05574

**Soulbinder Novalu** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Soulbinder_Novalu.lua)

NPC candidates 1033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05575

**Sunsa Jocub** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Sunsa_Jocub.lua)

NPC candidates 1074

Source text matches [T03613](../../zones/qeynos/t-qeynos.md#t03613). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I05576

**Tabure Ahendle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tabure_Ahendle.lua)

NPC candidates 1088

**Inputs** · hail / steel warrior / dangerous task / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tabure_Ahendle.lua#L6) \[member of the Steel Warriors\] · Ebon, Strongbear, Steel, Warriors, League, Antonican, Bards, joining, suggest, warrior, damage, future · question |
| event\_say · 7 | e.message:findi("steel warrior") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tabure_Ahendle.lua#L8) \[bunker / assist\] · Brin, Stolunger, recruit, warrior, assist, bunker, skills · question |
| event\_say · 9 | e.message:findi("dangerous task") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tabure_Ahendle.lua#L10) Odus, Tombor, returning, rotting, bottom, return, search · request |
| event\_say · 11 | e.message:findi("assist") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tabure_Ahendle.lua#L12) Travel, Erudin, Kobolds, Kobold, Hides, assistance, rawhide, barely, beasts, called · directions, question |
| event\_trade · 19 | Blurred Map #13423 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tabure_Ahendle.lua#L20) Still, assistance, completion, decipher, supplied, blurred • SummonItem pool Cast-Iron Long Sword #5082 \| Cast-Iron Mace #6042 • Faction Guards of Qeynos #262 1 • Faction Knights of Truth #281 1 • Faction Steel Warriors #311 1 • Faction Corrupt Qeynos Guards #230 -5 • Faction The Freeport Militia #330 -5 • AddEXP 500 • GiveCash 0, 10, 0, 0 |
| event\_trade · 30 | Kobold Hide #13424 + Kobold Hide #13424 + Kobold Hide #13424 + Kobold Hide #13424 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tabure_Ahendle.lua#L31) \[dangerous task\] · Incredible, dangerous, perform, skilled, always, cover · question • SummonItem pool Raw-hide Skullcap #2137 \| Raw-hide Mask #2138 \| Raw-hide Gorget #2139 \| Raw-hide Tunic #2140 \| Raw-hide Shoulderpads #2141 \| Raw-hide Cloak #2142 \| Raw-hide Belt #2143 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Raw-hide Boots #2148 • Faction Guards of Qeynos #262 1 • Faction Knights of Truth #281 1 • Faction Steel Warriors #311 1 • Faction Corrupt Qeynos Guards #230 -5 • Faction The Freeport Militia #330 -5 • AddEXP 500 • GiveCash 0, 7, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05577

**Tasya Huntlan** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tasya_Huntlan.lua)

NPC candidates 1104

**Inputs** · hail / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tasya_Huntlan.lua#L7) Qeynos, Earron, available, visiting, parched, always, plenty · directions, greeting, question · variable |
| event\_say · 8 | e.message:findi("tax collection") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tasya_Huntlan.lua#L9) Taxes, Vicus, weather, best, hear · request, question • SummonItem Huntlan's Tax Payment #13176 • Faction Merchants of Qeynos #291 -10 |
| event\_signal · 18 | e.signal == 2 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tasya_Huntlan.lua#L19) Lion's, Mane, Inn, regulations, against, numbers, staying, loves · request |

## I05578

**Ton Firepride** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ton_Firepride.lua)

NPC candidates 1119

**Inputs** · hail / other items / ironforge estate / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ton_Firepride.lua#L9) \[other items\] · Firepride's, adventurer, branching, crafting, deserves, yourself · greeting |
| event\_say · 10 | e.message:findi("other items") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ton_Firepride.lua#L11) \[Ironforge Estates\] · Qeynos, Ironforge, Estates, blacksmith, purchasing, fantastic, inweapons, so-called |
| event\_say · 12 | e.message:findi("ironforge estate") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ton_Firepride.lua#L13) Ironforge, Qeynos, techniques, cornering, dwarven, trained, weapons |
| event\_say · 14 | e.message:findi("tax collection") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ton_Firepride.lua#L15) Vicus, Fine, Kane, different, stinking, charge, things, taxes • Faction Corrupt Qeynos Guards #230 -10 • SummonItem Firepride's Tax Payment #13170 |
| event\_trade · 24 | Hurrieta's Tunic #13129 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Ton_Firepride.lua#L26) Here's, Hope, Maybe, Garuc, murderer, guards, reward, money, tunic · directions, gratitude • SummonItem Hurrieta's Bloody Dress #13134 • Faction Corrupt Qeynos Guards #230 5 • Faction Guards of Qeynos #262 -5 • Faction Kane Bayle #273 5 • Faction Circle of Unseen Hands #223 5 • Faction Bloodsabers #221 5 • AddEXP 400 • GiveCash 0, random\_silver, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05579

**Tralyn Marsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tralyn_Marsinger.lua)

NPC candidates 1132

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tralyn_Marsinger.lua#L6) League, Antonican, Bards, Eve, delivering, interested, helping, mail, talk · greeting · variable |
| event\_trade · 14 | Bardic Letter (Qeynos) #18150 or Bardic Letter (Qeynos) #18151 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tralyn_Marsinger.lua#L16) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 1550 • GiveCash 0, 0, random\_gold, 0 |
| event\_trade · 25 | Bardic Letter (Qeynos) #18153 or Bardic Letter (Qeynos) #18154 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Tralyn_Marsinger.lua#L27) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 1550 • GiveCash 0, 0, random\_gold, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05475

**Translocator Sedina** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Translocator_Sedina.lua)

NPC candidates 1135

**Inputs** · hail / crossing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Translocator_Sedina.lua#L3) \[travel to / Crossing\] · Academy, Arcane, Sciences, Erud's, Crossing, investigate, companion, transport, meantime, problems · directions, greeting |

## I05580

**Trumpy Irontoe** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua)

NPC candidates 1042

**Inputs** · hail / drinks \| honey mead / kaladim / skippy / beren / kane / sragg

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L5) \[drinks\] · Heh, What's, breathin', drinks, heard, quit · trade, question · variable |
| event\_say · 6 | e.message:findi("drinks") or e.message:findi("honey mead") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L7) Yeah, Gimme, honey, burp, mead |
| event\_say · 8 | e.message:findi("kaladim") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L9) Heh, Kaladim, Home, Its, Cripes, Peh, Buy, swashbuckling, misty-eyed, sometimes, dwarves, envious · trade, question · variable |
| event\_say · 10>11 | fac \< 4 → e.message:findi("skippy") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L12) \[Beren / Kane\] · Skippy, Heh, Beren, Burp, Bah, Remind, Kane, actually, steaming, threaten, brother, farmer · question |
| event\_say · 10>13 | fac \< 4 → e.message:findi("beren") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L14) \[Kane\] · Don't, Keeps, Trumpy, Peh, Kane, threatening, weakling's, against, irontoe, mention |
| event\_say · 10>15 | fac \< 4 → e.message:findi("kane") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L16) \[Sragg\] · Kane, Sragg, together, least, piece, burg, burp · question |
| event\_say · 10>17 | fac \< 4 → e.message:findi("sragg") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L18) Sragg, Bloodsabers, hobgoblins, nothing, trouble, didn't, sewers · standing, question |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L21) \[Kaladim\] · Gnollbreath, Irontoes, Kaladim, weaklings, business, dwarves, minding, better |
| event\_trade · 29 | Honey Mead #13033 + Honey Mead #13033 + Honey Mead #13033 + Honey Mead #13033 |  |
| event\_trade · 32 | Honey Mead #13033 + Honey Mead #13033 + Honey Mead #13033 |  |
| event\_trade · 34 | Honey Mead #13033 + Honey Mead #13033 |  |
| event\_trade · 36 | Honey Mead #13033 |  |
| event\_trade · 39 | drinks \> 0 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L41) Beh, Skippy, yourself, another, thanks, burp, gulp · gratitude, trade, question |
| event\_trade · 45 | moredrinks == 4 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Trumpy_Irontoe.lua#L46) \[Kane\] · Kane, Maybe, appear, wasn't, loser, burp, bwah • Faction Circle of Unseen Hands #223 2 • Faction Merchants of Qeynos #291 -2 • Faction Corrupt Qeynos Guards #230 2 • Faction Guards of Qeynos #262 -2 • Faction Kane Bayle #273 2 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05581

**Umvera Dekash** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Umvera_Dekash.lua)

NPC candidates 1143

**Inputs** · hail / interested / offer / information

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Umvera_Dekash.lua#L5) \[interested\] · interested, merchants, merchant, doesn't, library · question · variable |
| event\_say · 6 | e.message:findi("interested") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Umvera_Dekash.lua#L7) \[offer\] · purchasing, librarian, building, clearly, divine · question |
| event\_say · 8 | e.message:findi("offer") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Umvera_Dekash.lua#L9) \[information\] · Excellent, information, difficult, gather, days, idea · request, question |
| event\_say · 10 | e.message:findi("information") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Umvera_Dekash.lua#L11) Even, Tesch, Val, Split, Paw, diviners, believe, nothing, origins, scrolls · request, gratitude |
| event\_trade · 20 | Tanned Splitpaw Skin #18504 + Tanned Split Paw Skin #18505 + Tanned Split Paw Skin #18506 + Tanned Split Paw Skin #18507 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Umvera_Dekash.lua#L21) Let's, Right, Jheron, Felkis, Freeport, Velith, Bardo's, establishment, translated, correctly, complete, believe · request • SummonItem Tesch Val Compilation #18508 • AddEXP 8000 |
| event\_trade · 25 | Pawbook #18510 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Umvera_Dekash.lua#L26) Durkis, Battlemore, Butcherblock, Mountains, importantly, remarkable, wonderful, returned, scribble · request, question • SummonItem Note To Battlemore #8910 • AddEXP 16000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05582

**Unsar Koldhagon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Unsar_Koldhagon.lua)

NPC candidates 1057

**Inputs** · hail / unsar's glory

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Unsar_Koldhagon.lua#L4) \[Unsar's Glory\] · Unsar, Mespha, Unsar's, Glory, student, working, spell, call · greeting, question · variable |
| event\_say · 5 | e.message:findi("unsar's glory") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Unsar_Koldhagon.lua#L6) \[rat whiskers / snake scales / bat wings\] · Unsar's, Glory, Mind, perfected, whiskers, haven't, scales, snake · request |
| event\_trade · 12 | Rat Whiskers #13071 + Snake Scales #13070 + Bat Wing #13068 + Bat Wing #13068 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Unsar_Koldhagon.lua#L13) Maybe, check • Faction Order of Three #342 5 • Faction Bloodsabers #221 -5 • Faction Guards of Qeynos #262 5 • Faction Opal Darkbriar #296 -5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05583

**Vansted Rohenga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua)

NPC candidates 1127

**Inputs** · hail / training program / enchanted armor materials / begin forging armor materials / helms / bracers / armguard / boot / greave / gauntlet / breastplate / favor / important document

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L7) \[training program\] · Pleased, Vansted, Rohenga, High, Priest, Karana, Cleric, Temple, Thunder, wonderful, recruits, studying, training, program · variable |
| event\_say · 8 | e.message:findi("training program") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L9) \[enchanted armor materials\] · Karana, collecting, developed, enchanted, exercises, materials |
| event\_say · 10 | e.message:findi("enchanted armor materials") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L11) \[begin forging armor materials\] · Recently, Stormhealer, Armor, Stormhealers, Assembly, Kit, discovered, quantities, enchanted, materials, material |
| event\_say · 12 | e.message:findi("begin forging armor materials") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L13) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want\] · Excellent, Stormhealers, Assembly, Kit, Stormhealer, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, applicable, materials · request · variable • SummonItem Stormhealers Assembly Kit #17265 |
| event\_say · 15 | e.message:findi("helms") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L16) Stormhealers, Helm, Mold, 2, Bricks, Crude, Iron, 1, Field, Rat, Ribcage, Tooth, Honey, Mead • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 18 | e.message:findi("bracers") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L19) Stormhealers, Bracer, Mold, 1, Brick, Crude, Iron, Field, Rat, Skull, Coyote, Grapes, Stormhealer, assembly • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 21 | e.message:findi("armguard") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L22) Stormhealers, Armguard, Mold, 2, Bricks, Crude, Iron, Whiskered, Bat, Fangs, 1, Torch, Armguards, Stormhealer • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 24 | e.message:findi("boot") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L25) Stormhealers, Boot, Mold, 3, Bricks, Crude, Iron, 1, Ruined, Blackburrow, Gnoll, Pelt, 2, Fangs • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 27 | e.message:findi("greave") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L28) Stormhealers, Greaves, Mold, 5, Bricks, Crude, Iron, 1, Giant, Fire, Beetle, Brain, Shadow, Wolf • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 30 | e.message:findi("gauntlet") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L31) Stormhealers, Gauntlet, Mold, 3, Bricks, Crude, Iron, 1, Puma, Skin, Bear, Meat, Bandit, Sash • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 33 | e.message:findi("breastplate") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L34) \[final favor\] · Stormhealers, Breastplate, Mold, 5, Bricks, Crude, Iron, 1, Young, Plains, Cat, Scalp, Low, Quality • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 36 | e.message:findi("favor") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L37) \[important documents\] · Blackburrow, Qeynos, Although, infiltrate, attention, defenders, documents, hairballs · gratitude, conflict |
| event\_say · 38 | e.message:findi("important document") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L39) Blackburrow, 2, Gnoll, Backbones, accordingly, dedication, possession, somewhere, tactician · request, directions, gratitude |
| event\_trade · 48 | Blackburrow Battle Plans #27416 + Gnoll Backbone #27405 + Gnoll Backbone #27405 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vansted_Rohenga.lua#L49) Congratulations, accordingly, dedication, position, reward, troops · request, gratitude · variable • SummonItem Stormhealers Mace #27489 • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 10 • Faction Bloodsabers #221 -10 • Faction Guards of Qeynos #262 10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05584

**Vicus Nonad** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua)

NPC candidates 1047

**Inputs** · hail / cough / help \| collections / list

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "cough", 350000 |
| event\_timer · 7 | e.timer == "cough" | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L8) wheezes, coughs |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L14) \[cough\] · Vicus, Nonad, Qeynos, Antonius, Bayle, collector, glorious, official, excuse, leader · greeting · variable |
| event\_say · 15 | e.message:findi("cough") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L16) \[help / collections\] · collections, someone, today's, caught, chills |
| event\_say · 17 | e.message:findi("help") or e.message:findi("collections") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L18) \[list\] · collections, collection, combined, merchant, official · request, gratitude • SummonItem Tax Collection Box #17012 • set\_global "tax\_collection", "0", 5, "F" |
| event\_say · 21 | e.message:findi("list") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L22) finished, forgot, cough, sorry · request • SummonItem List of Debtors #18009 |
| event\_trade · 30 | Full Tax Collection Box #13181 + List of Debtors #18009 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L31) Antonius, Bayle, People, Qeynos, appreciate, gratuity, cough, small, done · gratitude • delete\_global "tax\_collection" • Faction Antonius Bayle #219 10 • Faction Guards of Qeynos #262 10 • Faction Ring of Scale #304 -15 • Faction Kane Bayle #273 -15 • Faction Merchants of Qeynos #291 10 • AddEXP 500 • GiveCash 0, 1, 2, 0 |
| event\_trade · 41 | Full Tax Collection Box #13181 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L42) \[list\] · collection, debtors, cough, both, full · question • SummonItem Full Tax Collection Box #13181 |
| event\_trade · 44 | List of Debtors #18009 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Vicus_Nonad.lua#L45) \[list\] · collection, debtors, cough, both, full · question • SummonItem List of Debtors #18009 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05585

**Voleen Tassen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Voleen_Tassen.lua)

NPC candidates 1111

**Inputs** · hail / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Voleen_Tassen.lua#L7) yourself, today, it's, nice · trade, question · variable |
| event\_say · 8 | e.message:findi("tax collection") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Voleen_Tassen.lua#L9) Sorry, forgotten, collect, pesky, taxes, dear · request · variable • SummonItem Tassen's Tax Payment #13179 • Faction Merchants of Qeynos #291 -10 |
| event\_trade · 20 | Full Muffin Crate #1839 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Voleen_Tassen.lua#L21) Smell, delicious, muffins, trouble, fresh, money • GiveCash 0, 0, 6, 0 • Faction Merchants of Qeynos #291 5 • Faction Coalition of Tradefolk #229 1 • Faction Antonius Bayle #219 1 • Faction Guards of Qeynos #262 1 • Faction Circle of Unseen Hands #223 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05586

**Warehnn Awlne** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua)

NPC candidates 1133

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Warehnn_Awlne.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05476

**Willie Garrote** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Willie_Garrote.lua)

NPC candidates 1201

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Q.stage(e)==2 and Confession Document #2344 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/%2523Willie_Garrote.lua#L5) You'll, Donally, getting, trouble, signed, talk • Depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05587

**Wolten Grafe** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua)

NPC candidates 1043

**Inputs** · hail / join the cause \| wish to join our cause / crush the undead / dangerous mission / rat king

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L7) \[wish to join our cause\] · Remember, Karana, Temple, Thunder, throughout, faraway, looking, members, people · greeting · variable |
| event\_say · 8 | e.message:findi("join the cause") or e.message:findi("wish to join our cause") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L9) \[dangerous mission / Rat King / crush the undead\] · Rainkeeper, Karana, Rat, King, dangerous, righteous, mission, perform, someone · directions |
| event\_say · 10 | e.message:findi("crush the undead") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L11) Karana, generations, creatures, enchanted, skeletons, exhumed · request • SummonItem Box For Bones #17941 |
| event\_say · 13 | e.message:findi("dangerous mission") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L14) Drosco, Finlayer, Pass, Shrine, Bertoxxulous, allegiance, directions, undercover, catacombs, surely · directions • SummonItem Tattered Note #18804 |
| event\_say · 16 | e.message:findi("rat king") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L17) sewers, truly, seen |
| event\_waypoint\_arrive · 22 | e.wp == 4 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L23) Excellency, Shrine, Bertoxxulous, Shrine's, infiltrate, newcomer, watching, recruit, moves · directions • signal Runethar\_Hamest · 1128, 1 |
| temple\_of\_thunder\_faction · - | — | Faction Knights of Thunder #280 amount |
| temple\_of\_thunder\_faction · - | — | Faction Priests of Life #341 amount |
| temple\_of\_thunder\_faction · - | — | Faction Guards of Qeynos #262 amount |
| temple\_of\_thunder\_faction · - | — | Faction Bloodsabers #221 -amount |
| event\_trade · 38 | Box of Bones #13882 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L39) Rainkeeper, continue, battle, fight, known, done • SummonItem Water Flask #13006 • SummonItem Loaf of Bread #13015 • Faction Knights of Thunder #280 5 • Faction Priests of Life #341 5 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -7 • AddEXP 100 • GiveCash 0, 2, 0, 0 |
| event\_trade · 49 | Sealed Letter #18805 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L50) Knight, Thunder, Events, Freeport, Eestyana, Naestra, Hall, Truth, Beware, Shrine, Bertoxxulous, righteousness, allegiance, regardless · request, directions, gratitude, warning • SummonItem Note to Eestyana #6537 • temple\_of\_thunder\_faction temple\_of\_thunder\_faction e, 1 • AddEXP 500 • GiveCash 0, 0, 8, 0 |
| event\_trade · 56 | Order of Thunder #13288 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L57) Drosco's, Order, Thunder, Meant, honorable, rewarding, paladins, clerics, greatly · request, gratitude, trade, standing • SummonItem Thunder Staff #6357 • temple\_of\_thunder\_faction temple\_of\_thunder\_faction e, 1 • AddEXP 500 |
| event\_trade · 62 | Human Head #13396 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wolten_Grafe.lua#L63) trouble, exist, done, true · request, gratitude · variable • SummonItem pool Patchwork Boots #2112 \| Patchwork Cloak #2106 \| Patchwork Pants #2111 \| Patchwork Tunic #2104 \| Patchwork Sleeves #2108 • Faction Knights of Thunder #280 5 • Faction Priests of Life #341 5 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -10 • AddEXP 500 • GiveCash 7, 5, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05588

**Wrin Liltin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wrin_Liltin.lua)

NPC candidates 1139

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wrin_Liltin.lua#L3) adventurers, adventurer, excessive, platinum, purchase · trade, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05589

**Wylin Dodmil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wylin_Dodmil.lua)

NPC candidates 1137

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Wylin_Dodmil.lua#L3) Excuse, creatures, dangerous, gladiator, games, down |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05590

**Xantomo Salmor** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Xantomo_Salmor.lua)

NPC candidates 1027

**Inputs** · hail / interested / go on / say

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Xantomo_Salmor.lua#L3) \[interested\] · happenings, interested, inquiring, legendary, hearing · greeting, question · variable |
| event\_say · 4 | e.message:findi("interested") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Xantomo_Salmor.lua#L5) \[go on\] · Sit, Shall, individually, adventurous, individual, themselves, mentioned · question |
| event\_say · 6 | e.message:findi("go on") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Xantomo_Salmor.lua#L7) \[what it said\] · Time, companions, respective, adventure, revisited, appeared · directions, question |
| event\_say · 8 | e.message:findi("say") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Xantomo_Salmor.lua#L9) Norrath, Soon, completion, fellowship, succeeding, challenge, differing · gratitude, trade, question |

## I05591

**Yakem Oreslinger** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Yakem_Oreslinger.lua)

NPC candidates 1030

**Inputs** · hail / looking for a job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Yakem_Oreslinger.lua#L7) \[looking for a job\] · Norrath, difficult, provider, supplies, highest, looking · directions, greeting, trade · variable |
| event\_say · 8 | e.message:findi("looking for a job") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Yakem_Oreslinger.lua#L9) Small, Bracks, Unrefined, Ore, Large, Bricks, Permafrost, goblins, require, either, refine, return · request, trade • SummonItem Empty Ore Crate #17814 |
| event\_trade · 17 | Small Shipment of High Quality Ore #10952 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Yakem_Oreslinger.lua#L19) across, happen · request, gratitude · variable • Faction Qeynos Citizens #121 10 • AddEXP 500 • GiveCash 0, 0, 0, random\_plat |
| event\_trade · 24 | Large Shipment of High Quality Ore #10953 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Yakem_Oreslinger.lua#L26) across, happen · request, gratitude · variable • Faction Qeynos Citizens #121 10 • AddEXP 500 • GiveCash 0, 0, 0, random\_plat |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05592

**Zamel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Zamel.lua)

NPC candidates 1079

**Inputs** · hail / aqueducts / beasts / child

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "help", 300000 |
| event\_timer · 8>10 | e.timer == "help" → endicRandom \< 16 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Zamel.lua#L11) \[aqueducts\] · Clean, Peh, aqueducts, climb, filth · trade |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Zamel.lua#L18) \[aqueducts\] · Zamel, Qeynos, aqueducts, coveted, pulling, sludge, pools · greeting · variable |
| event\_say · 19 | e.message:findi("aqueducts") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Zamel.lua#L20) \[beasts\] · Aye, disappeared, aqueducts, horrible, playing, beasts |
| event\_say · 21 | e.message:findi("beasts") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Zamel.lua#L22) \[child's\] · However, possibilities, appreciative, foolishly, evidence, child's · request |
| event\_say · 23 | e.message:findi("child") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Zamel.lua#L24) disappearance, information, guardsmen, anything, daughter · directions, gratitude |
| event\_trade · 30 | Small Tattered Dress #13713 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos/Zamel.lua#L31) heartbroken, believe, child's, father, reward · request, gratitude • SummonItem pool Hematite #10018 \| Hematite #10018 \| Golden Ear Stud #10320 • Faction Guards of Qeynos #262 5 • Faction Antonius Bayle #219 5 • Faction Corrupt Qeynos Guards #230 -5 • Faction Circle of Unseen Hands #223 -5 • Faction Merchants of Qeynos #291 5 • GiveCash 0, 4, 0, 0 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


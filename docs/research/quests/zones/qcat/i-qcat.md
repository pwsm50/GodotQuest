# Qeynos Aqueduct System · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Beggar](#i05415) · [a zombie](#i05385) · [an investigator](#i05416) · [Argyn Shieldstan](#i05386) · [Bait Masterson](#i05387) · [Beggar Wyllin](#i05388) · [Commander Kane](#i05389) · [Corrupt Guard Helminth](#i05390) · [Dollin Nusmag](#i05391) · [Garuc Anehm](#i05392) · [Guard Helminth](#i05393) · [Illie Roln](#i05394) · [Kurne Rextula](#i05395) · [Lyris Moonbane](#i05396) · [Malka Rale](#i05397) · [Nomaria Doseniar](#i05398) · [Perkon Malok](#i05399) · [Ranthor Bekesna](#i05400) · [Reania Jukle](#i05401) · [Rihtur Fullome](#i05402) · [Rocthar Bekesna](#i05403) · [Ronn Castekin](#i05404) · [Sragg Bloodheart](#i05405) · [Teydar](#i05406) · [Timvu](#i05407) · [Torin Krentar](#i05408) · [Trenon Callust](#i05409) · [Unmuz Tukore](#i05410) · [Vin Moltor](#i05411) · [Wellis Pestule](#i05412) · [Xeture Demiagar](#i05413) · [Zaen Kalystir](#i05414)

## I05415

**a Beggar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/a_Beggar.lua)

NPC candidates 45021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/a_Beggar.lua#L6) Guards • [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/a_Beggar.lua#L7) Guards |

## I05385

**a zombie** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/%2523a_zombie.lua)

NPC candidates 45126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tattered Note #18804 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/%2523a_zombie.lua#L8) Rele, Bloodsabers, Karana, entering, domain, argh, ment · conflict, question • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/%2523a_zombie.lua#L15) argh · gratitude |

## I05416

**an investigator** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/an_investigator.lua)

NPC candidates 45093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/an_investigator.lua#L4) Vegalys, powerful, coughs, magic, seal, sent |
| event\_trade · 8 | Q.until\_stage(e,13,16) and not player:HasItem(2392) and Seal of Vegalys #2694 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/an_investigator.lua#L10) Helminth, disappeared, ambushed, beyond, false, wall · directions • SummonItem Seal of Vegalys #2694 • unique\_spawn Guard\_Helminth · 45131, 0, 0, -49, 378, -39, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05386

**Argyn Shieldstan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Argyn_Shieldstan.lua)

NPC candidates 45015

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Argyn_Shieldstan.lua#L6) Shrine, Bertoxxulous, business, grounds, become, sacred, grave |

## I05387

**Bait Masterson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Bait_Masterson.lua)

NPC candidates 45094

**Inputs** · hail / blessing of prexus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Bait_Masterson.lua#L7) Most, conversing, strangers, activity, fishing, picture · question |
| event\_say · 8 | e.message:findi("blessing of prexus") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Bait_Masterson.lua#L9) Prexus, Aye, Ocean, Lord, compelled, followed, peaceful, remember, fishing · request, question |
| event\_trade · 15 | Old Blue Tunic\* #13544 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Bait_Masterson.lua#L16) Nice, Prexus, Unngh, enlightening, material, fishing, broken, feel · greeting • SummonItem Snapped Pole #13922 • Faction Deepwater Knights #242 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05388

**Beggar Wyllin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Beggar_Wyllin.lua)

NPC candidates 45115

**Inputs** · hail / rat king

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Beggar_Wyllin.lua#L6) dangerous, standards, beggar, person, among · greeting, standing |
| event\_say · 7 | e.message:findi("rat king") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Beggar_Wyllin.lua#L8) child's, fairy, tale |

## I05389

**Commander Kane** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua)

NPC candidates 45114

**Inputs** · hail / bloodsabers / priests of life / knights of thunder / nerissa / milea / antonius bayle / disease is spreading / highpass / home

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L7) Commander, Qeynos, Guard, mistaken, sewers, quite, speak, trod · question |
| event\_say · 8 | e.message:findi("bloodsabers") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L9) Priests, Life, Knights, Thunder, Bah, remember, whispers, believe, group, heard |
| event\_say · 10 | e.message:findi("priests of life") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L11) Temple, Life, North, Qeynos, Priest, Hills, extermination, assisting, inspiring, paladins, resident · directions |
| event\_say · 12 | e.message:findi("knights of thunder") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L13) Knights, Thunder, Qeynos, Tower, Guards, Plains, Karana, respected, paladins, clerics, grounds, located |
| event\_say · 14 | e.message:findi("nerissa") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L15) innocent, sweet, care, eyes, girl |
| event\_say · 16 | e.message:findi("milea") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L17) Milea, Clothspinner, Unfortunately, warrior, become, chose, flame, fine |
| event\_say · 18 | e.message:findi("antonius bayle") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L19) Antonius, Bayle, Brother, Qeynos, Freeport, Emperor, Kane, possibly, control, stretch, empire, person |
| event\_say · 20 | e.message:findi("disease is spreading") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L21) \[going to Highpass / going home\] · Highpass, sending, finest, friend, s'ragg, feel · question |
| event\_say · 22 | e.message:findi("highpass") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L23) Barn, Bloodstone, Golden, Rooster, Time, instructions, destination, essence, package, bottle · request • SummonItem Blackburrow Stout #13130 |
| event\_say · 25 | e.message:findi("home") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Commander_Kane.lua#L26) strength, cowards, someone, shrine, send |

## I05390

**Corrupt Guard Helminth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Corrupt_Guard_Helminth.lua)

NPC candidates 45130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | unique\_spawn #a\_sepsis\_rat · 45104, 0, 0, -130, 425, -36, 0 |
| event\_death · - | — | unique\_spawn #sepsis\_rat · 45113, 0, 0, -130, 455, -36, 128 |
| event\_death · - | — | unique\_spawn Azibelle\_Spavin · 45119, 0, 0, -270, 441, -38, 64 |

## I05391

**Dollin Nusmag** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua)

NPC candidates 45127

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Dollin_Nusmag.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05392

**Garuc Anehm** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua)

NPC candidates 45069

**Inputs** · hail / new to the shrine / young shadowknight / loathe paladins / commander kane \| on duty / common goal / on duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| bloodsaber\_reward · - | — | SummonItem variable item\_id |
| bloodsaber\_reward · - | — | Faction Bloodsabers #221 10 |
| bloodsaber\_reward · - | — | Faction Guards of Qeynos #262 -1 |
| bloodsaber\_reward · - | — | Faction Opal Darkbriar #296 1 |
| bloodsaber\_reward · - | — | Faction Priests of Life #341 -2 |
| bloodsaber\_reward · - | — | Faction Corrupt Qeynos Guards #230 1 |
| bloodsaber\_reward · - | — | AddEXP 500 |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L18) \[new to the shrine\] · Shrine, Bertoxxulous, remember, welcome, appear, seeing · greeting |
| event\_say · 19 | e.message:findi("new to the shrine") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L20) \[young shadowknight\] · New, Bertoxxulous, bertoxxulous', shadowknight, presently, carried, certain · conflict, question |
| event\_say · 21 | e.message:findi("young shadowknight") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L22) \[loathe paladins\] · Priests, Life, Lord, Bertoxxulous, Temple, extermination, paladins, threaten, paladin, supreme · question |
| event\_say · 23 | e.message:findi("loathe paladins") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L24) \[Commander Kane\] · Qeynos, Hall, Thunder, Temple, Life, Destroy, Order, Commander, Kane, inferior, paladins, knights, bounty, either · request, hunt |
| event\_say · 25 | e.message:findi("commander kane") and not e.message:findi("on duty") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L26) \[common goal / on duty\] · Kane, Bayle, Commander, Qeynos, Guard, Bloodsabers, Bloodsaber, advantageous, information, befriend, assists, common |
| event\_say · 27 | e.message:findi("common goal") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L28) Kane, Bayle, Antonius, Bertoxxulous, deforming, overthrow, diseased, spitting, eternal · conflict |
| event\_say · 29 | e.message:findi("on duty") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L30) Kane, Qeynos, gatehouse, quartered, shrine, within, found |
| event\_trade · 36 | Order of Thunder #13287 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L37) Knights, Thunder, Bertoxxulous, continue, pitiful, member, reward, slain · request, gratitude • bloodsaber\_reward bloodsaber\_reward e, 5013 |
| event\_trade · 39 | Prayer Beads #13296 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L40) Fine, disease, become, shrine, spread, threat · request • bloodsaber\_reward bloodsaber\_reward e, 17001 |
| event\_trade · 42 | Busted Prayer Beads #13908 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L43) Brother, Trintle, Priests, Life, killed, within, fool, mole · conflict • Faction Bloodsabers #221 -50 • Faction Guards of Qeynos #262 7 • Faction Opal Darkbriar #296 -5 • Faction Priests of Life #341 12 • Faction Corrupt Qeynos Guards #230 -2 |
| event\_trade · 49 | Hurrieta's Bloody Dress #13134 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Garuc_Anehm.lua#L50) Hahaha, Qeynos, Maybe, Guards, certainly, respected, actually, citizen, killed · hunt • bloodsaber\_reward bloodsaber\_reward e, eq.ChooseRandom(9006, 17002, 2104, 7009, 13301, 15235) |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05393

**Guard Helminth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Guard_Helminth.lua)

NPC candidates 45131

**Inputs** · hail / ready to complete the mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → Q.stage(e)==15 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Guard_Helminth.lua#L4) complete, mission, ready · question · variable |
| event\_say · 3>5 | e.message:findi("hail") → otherwise | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Guard_Helminth.lua#L5) Prove, Vegalys, Show, seal, sent |
| event\_say · 6 | Q.stage(e)==15 and player:HasItem(2694) and e.message:findi("ready to complete the mission") | unique\_spawn Corrupt\_Guard\_Helminth · 45130, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn a\_necromancer · 45106, 0, 0, -49, 410, -38, 128 • unique\_spawn a\_rotting\_sentry · 45118, 0, 0, -49, 330, -38, 0 • Depop |
| event\_trade · 15 | Q.until\_stage(e,14,15) and Seal of Vegalys #2694 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Guard_Helminth.lua#L18) Vegalys, complete, mission, ready, sent · question · variable • SummonItem Seal of Vegalys #2694 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05394

**Illie Roln** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Illie_Roln.lua)

NPC candidates 45076

**Inputs** · hail / gauntlets / boots / bracers / helm / greaves / vambraces / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| armor\_dialog · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Illie_Roln.lua#L8) variable |
| armor\_dialog · - | — | SummonItem variable item |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Illie_Roln.lua#L14) Plague, Bringer, greatest, blessed, healthy, appear, gifts · question · variable |
| event\_say · 15 | e.message:findi("gauntlets") | armor\_dialog armor\_dialog e, 19633, "To assemble scourge warrior gauntlets you will need to obtain two bricks of crude iron and smelt them in a \[forge\] with a Water Flask and this crude Gauntlet Mold. Once that is done combine the Crude Iron Gauntlets with a Ruined Wolf Pelt and two Gnoll Finger Bones in the Mail Assembly Kit." |
| event\_say · 17 | e.message:findi("boots") | armor\_dialog armor\_dialog e, 19634, "To assemble scourge warrior boots you will need to obtain two bricks of crude iron and smelt them in a \[forge\] with a Water Flask and this crude Boot Mold. Once that is done combine the Crude Iron Boots with two Ruined Wolf Pelts, and two Gnoll Foot Bones in the Mail Assembly Kit." |
| event\_say · 19 | e.message:findi("bracers") | armor\_dialog armor\_dialog e, 19632, "To assemble a scourge warrior bracer you will need to obtain a brick of crude iron and smelt it in a \[forge\] with a Water Flask and this Crude Bracer Mold. Once that is done, combine the Crude Iron Bracer with a Ruined Wolf Pelt and a Gnoll Ulna Bone in the Mail Assembly Kit." |
| event\_say · 21 | e.message:findi("helm") | armor\_dialog armor\_dialog e, 19631, "To assemble a Scourge Warrior Helm you will need to obtain two bricks of crude iron and smelt them in a \[forge\] with a Water Flask and this Crude Helm Mold. Once that is done combine the Crude Iron Helm with a Ruined Wolf Pelt and a Gnoll Skull in the Mail Assembly Kit." |
| event\_say · 23 | e.message:findi("greaves") | armor\_dialog armor\_dialog e, 19636, "To assemble scourge warrior greaves you will need to obtain two bricks of crude iron and smelt them in a \[forge\] with a Water Flask and this Crude Greaves Mold. Once that is done combine the Crude Iron Greaves with two Low Quality Wolf Pelts and two Gnoll Tibia in the Mail Assembly Kit." |
| event\_say · 25 | e.message:findi("vambraces") | armor\_dialog armor\_dialog e, 19635, "To assemble scourge warrior vambraces you will need to obtain two bricks of crude iron and smelt them in a \[forge\] with a Water Flask and this Crude Vambrace Mold. Once that is done combine the Crude Iron Vambraces with a Low Quality Wolf Pelt and two Gnoll Humerus Bones in the Mail Assembly Kit |
| event\_say · 27 | e.message:findi("breastplate") | armor\_dialog armor\_dialog e, 19637, "To assemble a scourge warrior breastplate you will need to obtain four bricks of crude iron and smelt them in a \[forge\] with a Water Flask and this Crude Breastplate Mold. Once that is done combine the Crude Iron Breastplate with a Medium Quality Wolf Pelt, a Gnoll Sternum, and a Gnoll Ribcage i |
| event\_trade · 34 | Note to Illie Roln #20205 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Illie_Roln.lua#L35) \[Gauntlets of the Scourge Warrior / Boots of the Scourge Warrior / Bracer of the Scourge Warrior / Helm of the Scourge Warrior / Greaves of the Scourge Warrior / Vambraces of the Scourge Warrior / Breastplate of the Scourge Warrior\] · Bloodsabers, Mail, Assembly, Kit, Gauntlets, Scourge, Warrior, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, construction · directions, question • SummonItem Mail Assembly Kit #17124 |
| event\_trade · 37 | Sharp Scourge Warrior Broadsword #20177 + Giant King Snake Skin #19946 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Illie_Roln.lua#L38) Excellent, Use, further, mission, sword, work • SummonItem Scourge Warrior Broadsword #20262 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05395

**Kurne Rextula** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua)

NPC candidates 45066

**Inputs** · hail / pets / drosco / compromise / new task / retrieve the commander / irontoe brigade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| bloodsaber\_faction · - | — | Faction Bloodsabers #221 10 |
| bloodsaber\_faction · - | — | Faction Guards of Qeynos #262 -1 |
| bloodsaber\_faction · - | — | Faction Opal Darkbriar #296 1 |
| bloodsaber\_faction · - | — | Faction Priests of Life #341 priests\_delta |
| bloodsaber\_faction · - | — | Faction Corrupt Qeynos Guards #230 1 |
| bloodsaber\_faction · - | — | AddEXP exp |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L17) \[pets\] · Lord, Bertoxxulous, encounter, diseased, service, welcome, order · greeting, question |
| event\_say · 18 | e.message:findi("pets") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L19) \[Drosco\] · Drosco, erratically, catacombs, guardians, behaving, skeleton |
| event\_say · 20 | e.message:findi("drosco") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L21) \[compromise the shrine's location\] · Drosco, Knights, Thunder, Temple, Life, apprehended, eradication, compromise, assisting, location |
| event\_say · 22 | e.message:findi("compromise") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L23) Karana's, interferes, resonance, sometimes, believe, control · request, hunt, directions |
| event\_say · 24 | e.message:findi("new task") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L25) \[retrieve the commander\] · Lord, Grimrot, Plains, Karana, Qeynos, Bloodsaber, attempting, commander, retrieve, working, attack · directions, conflict |
| event\_say · 26 | e.message:findi("retrieve the commander") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L27) \[Irontoe Brigade\] · Sir, Lucan, Freeport, Field, Marshal, Ralem, Anrey, Rivervale, Commander, Kane, Bayle, Trumpy, Irontoe, Brigade · request, hunt |
| event\_say · 28 | e.message:findi("irontoe brigade") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L29) Irontoe, Brigade, Kaladim, Fish's, Bar, Qeynos, Trumpy, dangerous, disbanded, legendary, military, quarters · directions |
| event\_trade · 35 | Sealed Letter #18805 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L36) \[new task\] · collection, quickly, assist, betray, shrine • SummonItem pool Belt Pouch #17002 \| Hematite #10018 • bloodsaber\_faction bloodsaber\_faction e, -1, 1000 • GiveCash 0, 3, 0, 0 |
| event\_trade · 40 | Dwarf Head #12136 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Kurne_Rextula.lua#L41) Incredible, Qeynos, Presto, Lord, Grimrot, Plains, Karana, eventually, skeletons, somewhere, greatest, warriors · request, standing • SummonItem Dwarf Skull #12137 • bloodsaber\_faction bloodsaber\_faction e, -2, 125 • GiveCash eq.ChooseRandom(50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70), 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05396

**Lyris Moonbane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua)

NPC candidates 45090

**Inputs** · assignment / goblin source / green river sludge / experimental / deliver

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("assignment") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L7) \[goblin source / green river sludge / experimental substance\] · Combine, experimental, substance, measures, goblin, sealed · request |
| event\_say · 8 | e.message:findi("goblin source") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L9) Runnyeye, Citadel, substance, portions, carries, janitor, sewers · request, directions |
| event\_say · 10 | e.message:findi("green river sludge") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L11) Search, Greenblood, River, Oggok, Feerrott, bottom, near |
| event\_say · 12 | e.message:findi("experimental") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L13) Driana, Poxsbourne, West, Freeport, Ask, reagents, portion, sewers, below, works · directions |
| event\_say · 14 | e.message:findi("deliver") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L15) Empty, Harbinger, Warrens, Sheltuin, Paineel, kobolds', return, source, water · request |
| event\_trade · 21 | Blood Stained Note #18721 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L22) initiate, pleases, always, tunic • SummonItem Dark Stained Purple Robe\* #13552 • AddEXP 100 • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 |
| event\_trade · 31 | Heavy Locked Chest #1792 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L32) \[assignment\] · assignment, delivered, message, safely, coin · request, trade • SummonItem Thick Glass Jar #17060 • AddEXP 100 |
| event\_trade · 35 | Sealed Jar #1795 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Lyris_Moonbane.lua#L36) \[deliver\] · Harbinger, Bertoxxulous, deliver, mixture, ready, seal · request • SummonItem Harbinger of Bertoxxulous #1799 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05397

**Malka Rale** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Malka_Rale.lua)

NPC candidates 45095

**Inputs** · hail / hanns / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Malka_Rale.lua#L8) Whew, Hanns, thought, hanns', really, sewers, goons |
| event\_say · 9 | e.message:findi("hanns") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Malka_Rale.lua#L10) Hanns, Circle, Unseen, Hands, catacombs, reacquire, stealing, stinking, managed |
| event\_say · 11 | e.message:findi("help") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Malka_Rale.lua#L12) Vilnius, West, Karana, Last, While, Circle, Qeynos, slimehole, thinking, trusting, careful, delayed · request, directions, warning, standing • SummonItem Stanos' Pouch #28014 |

## I05398

**Nomaria Doseniar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Nomaria_Doseniar.lua)

NPC candidates 45086

**Inputs** · hail / serve the lord of disease

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Nomaria_Doseniar.lua#L8) Qeynos, Shrine, Bertoxxulous, Lord, Disease, disciples, outsmart, yourself, welcome, filled · greeting, question |
| event\_say · 9 | e.message:findi("serve the lord of disease") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Nomaria_Doseniar.lua#L10) Aye, Treefolk, Jaggedpine, Antonius, Bayle, Bayle's, Gharin, intercept, messenger, necessary, requests, certain · request, directions |
| event\_trade · 16 | Sealed Letter #18807 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Nomaria_Doseniar.lua#L17) Anara, Jaggedpine, Treefolk, Qeynos, questions, te'anara, forged, guards, plague · request • SummonItem Sealed Letter #18806 • GiveCash 0, 8, 0, 0 • Faction Bloodsabers #221 50 • Faction Guards of Qeynos #262 -10 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -10 • Faction Corrupt Qeynos Guards #230 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05399

**Perkon Malok** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Perkon_Malok.lua)

NPC candidates 45083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Blood Stained Note #18850 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Perkon_Malok.lua#L8) initiate, pleases, always, tunic • SummonItem Dirty Purple Robe\* #13596 • AddEXP 100 • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05400

**Ranthor Bekesna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ranthor_Bekesna.lua)

NPC candidates 45129

**Inputs** · hail / new warrior / learn to defend / small task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ranthor_Bekesna.lua#L9) \[new warrior\] · Bloodsabers, training, warrior, banter, little, unless |
| event\_say · 10 | e.message:findi("new warrior") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ranthor_Bekesna.lua#L11) \[learn to defend\] · You've, Bertoxxulous, Plague, Bringer, Antonius, Bayle, Rodcet, Nife, Karana, Qeynos, Catacombs, Guards, devotion, discover |
| event\_say · 12 | e.message:findi("learn to defend") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ranthor_Bekesna.lua#L13) \[small task\] · Illie, Roln, outfitted, properly, yourself, return, useful · request • SummonItem Note to Illie Roln #20205 |
| event\_say · 15 | e.message:findi("small task") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ranthor_Bekesna.lua#L16) Priests, Life, Knights, Thunder, Qeynos, Plains, Karana, Truth, Freeport, Antonica, Bloodsabers, Bloodsaber, Lukas, Hergo · request, directions |
| event\_trade · 22 | Lukas Hergo's Head #20175 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ranthor_Bekesna.lua#L23) Rusty, Scourge, Warrior, Broadsword, Tarnished, Sword, Giant, King, Snake, Skin, Illie, Roln, sharpening, unfamiliar · request, gratitude · variable • SummonItem Rusty Scourge Warrior Broadsword #20176 • Faction Bloodsabers #221 1 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 -1 • Faction Priests of Life #341 -1 • Faction Corrupt Qeynos Guards #230 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05401

**Reania Jukle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Reania_Jukle.lua)

NPC candidates 45082

**Inputs** · hail / ink of the dark / supply

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Reania_Jukle.lua#L9) greeting, question · variable |
| event\_say · 10 | e.message:findi("ink of the dark") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Reania_Jukle.lua#L11) Ink, Dark, supply · directions, question |
| event\_say · 12 | e.message:findi("supply") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Reania_Jukle.lua#L13) Tempt, scribe, blood, dark, vial · request, conflict • SummonItem Empty Ink Vial #10626 |
| event\_trade · 20 | Blood Stained Note #18851 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Reania_Jukle.lua#L21) initiate, pleases, always, tunic • SummonItem Dirty Purple Robe\* #13596 • AddEXP 100 • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05402

**Rihtur Fullome** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rihtur_Fullome.lua)

NPC candidates 45087

**Inputs** · hail / soldier / nerissa / plans

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rihtur_Fullome.lua#L8) \[soldier\] · increased, citizens, defenses, scarred, soldier · greeting · variable |
| event\_say · 9 | e.message:findi("soldier") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rihtur_Fullome.lua#L10) \[Nerissa\] · Commander, Kane, Bayle, Don't, Nerissa, officer, soldier, supreme, black, heart · standing |
| event\_say · 11 | e.message:findi("nerissa") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rihtur_Fullome.lua#L12) \[plans\] · Nerissa, Clothspinner, Kane's, Qeynos, Kane, believe, venture, allied, church, friend |
| event\_say · 13 | e.message:findi("plans") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rihtur_Fullome.lua#L14) Nerissa, Kane, Milea, Clothspinner, Milea's, operations, suspicions, protected, attempt, someone · request, hunt, directions, gratitude, conflict |
| event\_trade · 20 | player:GetFaction(NPC) \<= 4 and Monogrammed Cloth #13302 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rihtur_Fullome.lua#L21) Hah, indeed, done · gratitude • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -10 • Faction Corrupt Qeynos Guards #230 10 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05403

**Rocthar Bekesna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rocthar_Bekesna.lua)

NPC candidates 45080

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Rocthar_Bekesna.lua#L7) \[new warrior\] · Bloodsabers, training, warrior, banter, little, unless |
| event\_trade · 13 | Blood Stained Note #18853 | SummonItem Dirty Training Tunic\* #13504 • AddEXP 100 • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05404

**Ronn Castekin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ronn_Castekin.lua)

NPC candidates 45124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Ronn_Castekin.lua#L5) Argh, Mer, arhhh, fault, it's |

## I05405

**Sragg Bloodheart** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Sragg_Bloodheart.lua)

NPC candidates 45091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Sealed Letter #18802 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Sragg_Bloodheart.lua#L9) Hmm, Tovax, Bertoxxulous, Bloodsabers, disappointing, brought, loyalty, failed, noted · question • Faction Bloodsabers #221 50 • Faction Guards of Qeynos #262 -10 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -10 • Faction Corrupt Qeynos Guards #230 10 • GiveCash 11, 11, 0, 0 • AddEXP 500 |
| event\_trade · 18 | Stained Cloth Note #18706 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Sragg_Bloodheart.lua#L19) Plaguebringer, Begone, another, soldier, army · standing • SummonItem Ruined Training Tunic\* #13598 • AddEXP 100 • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05406

**Teydar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Teydar.lua)

NPC candidates 45044

**Inputs** · hail / decrepit sheath

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") and player.Class == 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Teydar.lua#L10) Teydar, shadowknight, scabbards, suitable, another, fashion · greeting · variable |
| event\_say · 11 | e.message:findi("decrepit sheath") and faction \>= 28 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Teydar.lua#L12) Nearly, difficulty, impossible, difficult, enchanted, contents · request, trade |
| event\_trade · 18 | player:GetCharacterFactionLevel(404) \>= 28 and Drake Spine #14372 + Decrepit Hide #14371 + Enchanted Platinum Bar #16507 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Teydar.lua#L19) shadowknights, perfect, saddens, course, effort • Faction Truespirit #404 7 • SummonItem Decrepit Sheath #14366 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05407

**Timvu** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Timvu.lua)

NPC candidates 45112

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Timvu.lua#L6) Circle, enemies, escape, finish, sharks |

## I05408

**Torin Krentar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Torin_Krentar.lua)

NPC candidates 45074

**Inputs** · hail / gauntlet / boot / bracer / helm / greaves / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| give\_mold · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Torin_Krentar.lua#L8) variable |
| give\_mold · - | — | SummonItem variable item |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Torin_Krentar.lua#L14) otherworldly, watching, young, dead, gaze · question |
| event\_say · 15 | e.message:findi("gauntlet") | give\_mold give\_mold e, 19633, "To assemble pestilence priest gauntlets you will need to obtain two bricks of crude iron and smelt them in a forge with a Water Flask and this crude Gauntlet Mold. Once that is done combine the Crude Iron Gauntlets with a Large King Snake Skin and two Gnoll Finger Bones in the Mail Assembly Kit." |
| event\_say · 17 | e.message:findi("boot") | give\_mold give\_mold e, 19634, "To assemble pestilence priest boots you will need to obtain two bricks of crude iron and smelt them in a forge with a Water Flask and this crude Boot Mold. Once that is done combine the Crude Iron Boots with two Large King Snake Skins, and two Gnoll Foot Bones in the Mail Assembly Kit." |
| event\_say · 19 | e.message:findi("bracer") | give\_mold give\_mold e, 19632, "To assemble a pestilence priest bracer you will need to obtain a brick of crude iron and smelt it in a forge with a Water Flask and this Crude Bracer Mold. Once that is done, combine the Crude Iron Bracer with a Large King Snake Skin and a Gnoll Ulna Bone in the Mail Assembly Kit." |
| event\_say · 21 | e.message:findi("helm") | give\_mold give\_mold e, 19631, "To assemble a pestilence priest helm you will need to obtain two bricks of crude iron and smelt them in a forge with a Water Flask and this Crude Helm Mold. Once that is done combine the Crude Iron Helm with a Large King Snake Skin and a Gnoll Skull in the Mail Assembly Kit." |
| event\_say · 23 | e.message:findi("greaves") | give\_mold give\_mold e, 19636, "To assemble pestilence priest greaves you will need to obtain two bricks of crude iron and smelt them in a forge with a Water Flask and this Crude Greaves Mold. Once that is done combine the Crude Iron Greaves with two Giant King Snake Skins and two Gnoll Tibia in the Mail Assembly Kit." |
| event\_say · 25 | e.message:findi("vambrace") | give\_mold give\_mold e, 19635, "To assemble pestilence priest vambraces you will need to obtain two bricks of crude iron and smelt them in a forge with a Water Flask and this Crude Vambrace Mold. Once that is done combine the Crude Iron Vambraces with a Giant King Snake Skin and two Gnoll Humerus Bones in the Mail Assembly Kit." |
| event\_say · 27 | e.message:findi("breastplate") | give\_mold give\_mold e, 19637, "To assemble a pestilence priest breastplate you will need to obtain four bricks of crude iron and smelt them in a forge with a Water Flask and this Crude Breastplate Mold. Once that is done combine the Crude Iron Breastplate with a Giant King Snake Skin, a Gnoll Sternum, and a Gnoll Ribcage in the |
| event\_trade · 34 | Note to Torin Krentar #20207 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Torin_Krentar.lua#L35) \[Gauntlets / Boots / Bracer / Helm / Greaves / Vambraces / Breastplate\] · Bertoxxulous, Plague, Lord, Bloodsabers, Norrath, Mail, Assembly, Kit, Gauntlets, Pestilence, Priests, Boots, Bracer, Helm · directions, question • SummonItem Mail Assembly Kit #17124 |
| event\_trade · 37 | Refined Bloodsaber Mace #20199 + Giant King Snake Skin #19946 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Torin_Krentar.lua#L38) Plague, Lord, spread, gifts, world, done · gratitude · variable • AddEXP 15000 • SummonItem Pestilence Priest Mace #20261 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05409

**Trenon Callust** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Trenon_Callust.lua)

NPC candidates 45081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Blood Stained Note #18852 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Trenon_Callust.lua#L8) initiate, pleases, always, tunic • SummonItem Dirty Purple Robe\* #13596 • AddEXP 100 • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05410

**Unmuz Tukore** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Unmuz_Tukore.lua)

NPC candidates 45067

**Inputs** · hail / training as a shadowknight / suit of armor / pressing matter / enemies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Unmuz_Tukore.lua#L9) \[training as a Shadowknight\] · Unmuz, Tukore, Scourge, Knight, Bloodsabers, Shadowknight, eagerness, guidance, training, naivety, seeking |
| event\_say · 10 | e.message:findi("training as a shadowknight") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Unmuz_Tukore.lua#L11) \[suit of armor / enemies\] · Scourge, Knights, Bloodsabers, Bertoxxulous, Plague, Lord, knowledgeable, shadowknights, discipline, devotion, training |
| event\_say · 12 | e.message:findi("suit of armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Unmuz_Tukore.lua#L13) \[pressing matter\] · Wellis, Pestule, obtaining, outfitted, pressing, properly, assist · request • SummonItem Note to Wellis Pestule #20206 |
| event\_say · 15 | e.message:findi("pressing matter") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Unmuz_Tukore.lua#L16) Knights, Thunder, Karana, Storm, Lord, Bloodsabers, Qeynos, Antonius, Bayle, Plague, Grennet, Stormhands, Bloodsaber, Knight · request, directions |
| event\_say · 17 | e.message:findi("enemies") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Unmuz_Tukore.lua#L18) Knights, Thunder, Priests, Life, Antonius, Bayle, Plague, Lord, Instead, Qeynos, Guards, Bloodsabers, allegiance, catacombs |
| event\_trade · 24 | Grennet Stormhand's Head #20186 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Unmuz_Tukore.lua#L25) Excellent, Knights, Thunder, Bloodsabers, Rusty, Scourge, Knight, Saber, Tarnished, Giant, King, Snake, Skin, Wellis · request • SummonItem Rusty Scourge Knight Saber #20187 • Faction Bloodsabers #221 1 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -1 • Faction Corrupt Qeynos Guards #230 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05411

**Vin Moltor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Vin_Moltor.lua)

NPC candidates 45111

**Inputs** · hail / paw of opolla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Vin_Moltor.lua#L7) Heh, Leave, burrp · standing, question |
| event\_say · 8 | e.message:findi("paw of opolla") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Vin_Moltor.lua#L9) Paw, Yeah, Its, Bottle, Kalish, Two, Three, Gold, Pie, Rat, Ear, Bottles, Eat, price · trade, question |
| event\_trade · 15 | Bottle of Kalish #13016 + Bottle of Kalish #13016 + Bottle of Kalish #13016 + Rat Ear Pie #13192 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Vin_Moltor.lua#L16) promised, thanks · gratitude • SummonItem Severed Paw #17014 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05412

**Wellis Pestule** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua)

NPC candidates 45075

**Inputs** · hail / gauntlets / boots / bracer / helm / greaves / vambraces / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L9) Plague, Bringer, Wellis, faithful, servants, bestows, aroma, death · directions, conflict, question |
| event\_say · 10 | e.message:findi("gauntlets") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L11) \[forge\] · Water, Flask, Gauntlet, Mold, Crude, Iron, Gauntlets, Ruined, Wolf, Pelt, Decaying, Finger, Bones, Mail • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 13 | e.message:findi("boots") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L14) \[forge\] · Water, Flask, Boot, Mold, Crude, Iron, Boots, Ruined, Wolf, Pelts, Decaying, Foot, Bones, Mail • SummonItem Crude Boot Mold #19634 |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L17) \[forge\] · Water, Flask, Crude, Bracer, Mold, Iron, Ruined, Wolf, Pelt, Decaying, Ulna, Bone, Mail, Assembly • SummonItem Crude Bracer Mold #19632 |
| event\_say · 19 | e.message:findi("helm") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L20) \[forge\] · Water, Flask, Crude, Helm, Mold, Iron, Ruined, Wolf, Pelt, Decaying, Skull, Mail, Assembly, Kit • SummonItem Crude Helm Mold #19631 |
| event\_say · 22 | e.message:findi("greaves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L23) \[forge\] · Water, Flask, Crude, Greaves, Mold, Iron, Low, Quality, Wolf, Pelts, Decaying, Tibia, Mail, Assembly • SummonItem Crude Greaves Mold #19636 |
| event\_say · 25 | e.message:findi("vambraces") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L26) \[forge\] · Water, Flask, Crude, Vambrace, Mold, Iron, Vambraces, Low, Quality, Wolf, Pelt, Decaying, Humerus, Bones • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 28 | e.message:findi("breastplate") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L29) \[forge\] · Water, Flask, Crude, Breastplate, Mold, Iron, Medium, Quality, Wolf, Pelt, Decaying, Sternum, Ribcage, Mail • SummonItem Crude Breastplate Mold #19637 |
| event\_trade · 36 | Note to Wellis Pestule #20206 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L37) \[Gauntlets of the Scourge Knight / Boots of the Scourge Knight / Bracer of the Scourge Knight / Helm of the Scourge Knight / Greaves of the Scourge Knight / Vambraces of the Scourge Knight / Breastplate of the Scourge Knight\] · Bloodsabers, Scourge, Knight, Mail, Assembly, Kit, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, construction · greeting, question • SummonItem Mail Assembly Kit #17124 |
| event\_trade · 39 | Sharp Scourge Knight Saber #20188 + Giant King Snake Skin #19946 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L40) Wellis, Pestule, substance, fashions, polishes, sharpens, strange · conflict • [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Wellis_Pestule.lua#L41) Knight, Bloodsabers, Disease, spread, weapon, fine • SummonItem Scourge Knight Saber #20260 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05413

**Xeture Demiagar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Xeture_Demiagar.lua)

NPC candidates 45089

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Xeture_Demiagar.lua#L7) Temple, Bertoxxulous, Plague, Lord, Bloodsabers, appeasing, interrupt, defense, patron, guild · request, standing |
| event\_trade · 13 | Tattered Note #18716 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Xeture_Demiagar.lua#L14) Hmmm, Another, Rihtur, doorstep, errand, found, maybe · directions, question • SummonItem Ruined Training Tunic\* #13598 • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Knights of Thunder #280 -15 • Faction Corrupt Qeynos Guards #230 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05414

**Zaen Kalystir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Zaen_Kalystir.lua)

NPC candidates 45068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qcat/Zaen_Kalystir.lua#L5) Shrine, Diseased, Bertoxxulous, bertoxxulous', available, bidding, crosses, service · greeting, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |


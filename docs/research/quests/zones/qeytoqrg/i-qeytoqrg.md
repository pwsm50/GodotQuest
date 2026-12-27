# Qeynos Hills · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a strange skeleton](#i05726) · [Axe Broadsmith](#i05687) · [Baobob Miller](#i05688) · [Barn Bloodstone](#i05689) · [Buzzlin Bornahm](#i05690) · [Cethernee Vellestan](#i05691) · [Chanda Miller](#i05692) · [Crumpy Irontoe](#i05693) · [Gnasher Furgutt](#i05694) · [Guard Bixby](#i05695) · [Guard Cheslin](#i05696) · [Guard Chrighton](#i05697) · [Guard Kellot](#i05698) · [Guard Leopold](#i05699) · [Guard Miles](#i05700) · [Guard Monroe](#i05701) · [Guard Nash](#i05702) · [Guard Philbin](#i05703) · [Hefax Tinmar](#i05704) · [Holly Windstalker](#i05705) · [Konem Matse](#i05706) · [Lamangao Fallstine](#i05707) · [Marton Sayer](#i05708) · [Mira Sayer](#i05709) · [Misty Storyswapper](#i05710) · [Mogan Delfin](#i05711) · [Neclo Rheslar](#i05712) · [Niclaus Ressinn](#i05713) · [Pemawen Vorana](#i05714) · [Rephas](#i05715) · [Rilca Leafrunner](#i05716) · [Sarri Modav](#i05717) · [Sir Edwin Motte](#i05718) · [Talym Shoontar](#i05719) · [Tol Nicelot](#i05720) · [Tovax Vmar](#i05721) · [Ubzial Iyeaql](#i05722) · [Varsoon](#i05723) · [Waradern Skymoor](#i05724) · [Wyle Bimlin](#i05725)

## I05726

**a strange skeleton** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/a_strange_skeleton.lua)

NPC candidates 4192

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## I05687

**Axe Broadsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Axe_Broadsmith.lua)

NPC candidates 4038

**Inputs** · hail / lake rathe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Axe_Broadsmith.lua#L8) \[Lake Rathe\] · Lake, Rathe, fishing, better, sparse, fare · greeting |
| event\_say · 9 | e.message:findi("lake rathe") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Axe_Broadsmith.lua#L10) Beyond, Plains, Karana, Lake, Rathe, underwater, stories, cities, beast, found |
| event\_trade · 17 | Sealed Letter #18893 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Axe_Broadsmith.lua#L18) Across, Engage, Steel, Warrior, dissipate, skeleton, awaits, combat, return · request, question • unique\_spawn a\_strange\_skeleton · 4192, 0, 0, 1055, 3858, -19, 0 • Faction Steel Warriors #311 15 • Faction Guards of Qeynos #262 15 • Faction Corrupt Qeynos Guards #230 -15 • Faction The Freeport Militia #330 -15 • Faction Knights of Truth #281 15 • AddEXP 2000 |
| event\_trade · 27 | Skull #13397 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Axe_Broadsmith.lua#L28) Victory, Steel, Warrior, Brin, Stolunger, Qeynos, recommendation, returned, letter, passed, arena · request • SummonItem Letter of Recommendation #18895 • Faction Steel Warriors #311 15 • Faction Guards of Qeynos #262 15 • Faction Corrupt Qeynos Guards #230 -15 • Faction The Freeport Militia #330 -15 • Faction Knights of Truth #281 15 • AddEXP 6000 • GiveCash 7, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05688

**Baobob Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua)

NPC candidates 4055

**Inputs** · hail / sister / garment / boot / cloak / belt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 3 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L7) befallen, sister, wanted, harm · greeting • signal Chanda\_Miller · 4052, 5 |
| event\_signal · - | — | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L18) Fare, Chanda, always, little, sister, soon |
| event\_say · 24>25 | fac \< 6 → e.message:findi("hail") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L26) \[sister / garment\] · Baobob, Miller, Norath, Wolves, accessory, specialty, ensemble, garment, perfect · greeting |
| event\_say · 24>27 | fac \< 6 → e.message:findi("sister") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L28) \[Baobob sent you\] · Chanda, Seriously, Baobob, acquire, artisan, doesn't, skilled, cloaks · directions |
| event\_say · 24>29 | fac \< 6 → e.message:findi("garment") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L30) \[boots / cloaks / belts\] · Antonica, cloaks, finest, belts, boots, skin |
| event\_say · 24>31 | fac \< 6 → e.message:findi("boot") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L32) 15, Qeynos, quality, medium, pieces, boots, hmmmm · request, trade |
| event\_say · 24>33 | fac \< 6 → e.message:findi("cloak") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L34) Ahem, Let's, 21, highest, provide, quality, cloaks, pieces · trade |
| event\_say · 24>35 | fac \< 6 → e.message:findi("belt") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L36) Belts, 5, forgiving, wolf-hide, quality, cloaks, lesser · trade |
| event\_say · 38 | otherwise | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L39) Hmm, Plains, Karana, comfortable, yourself, friends, helping, aiding |
| wolfhide\_faction · - | — | Faction Karana Residents #345 1 |
| wolfhide\_faction · - | — | Faction Guards of Qeynos #262 1 |
| wolfhide\_faction · - | — | Faction Priests of Life #341 1 |
| wolfhide\_faction · - | — | Faction Knights of Thunder #280 1 |
| event\_trade · 53 | High Quality Wolf Skin #13755 + gold 21 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L54) require, rest, work · question • [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L55) Although, probably, already, friends, impress, cloak • SummonItem Wolf-hide Cape #2905 • wolfhide\_faction wolfhide\_faction e • AddEXP 500 |
| event\_trade · 60 | Medium Quality Wolf Skin #13754 + gold 15 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L61) require, rest, work · question • [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L62) Hope, exquisite, myself • SummonItem Wolf-hide Boots #2906 • wolfhide\_faction wolfhide\_faction e • AddEXP 500 |
| event\_trade · 67 | Low Quality Wolf Skin #13753 + gold 5 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L68) require, rest, work · question • [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Baobob_Miller.lua#L69) Anyhow, quality, working, hides, makes, sheen • SummonItem Wolf-hide Belt #2907 • wolfhide\_faction wolfhide\_faction e • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05689

**Barn Bloodstone** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Barn_Bloodstone.lua)

NPC candidates 4203

See the source for control flow or shared behavior.

## I05690

**Buzzlin Bornahm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Buzzlin_Bornahm.lua)

NPC candidates 4149

See the source for control flow or shared behavior.

## I05691

**Cethernee Vellestan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Cethernee_Vellestan.lua)

NPC candidates 4201

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Cethernee_Vellestan.lua#L3) important, someone, waiting, afraid, arrive · variable |

## I05692

**Chanda Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua)

NPC candidates 4052

**Inputs** · hail / baobob sent me / brother / clothes / cloak / belt / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L13) brother, worry, fine, girl |
| event\_signal · - | — | signal Baobob\_Miller · 4055, 5 |
| event\_say · 20>21 | fac \< 6 → e.message:findi("hail") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L22) leave · standing |
| event\_say · 20>23 | fac \< 6 → e.message:findi("baobob sent me") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L24) \[brother / clothes\] · Chanda, That's, brother, clothes, bear, nice, sent · greeting, question · variable |
| event\_say · 20>25 | fac \< 6 → e.message:findi("brother") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L26) Baobob, brother, finest, tanner, love, mean |
| event\_say · 20>27 | fac \< 6 → e.message:findi("clothes") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L28) \[cloaks / boots / belts / brother\] · charging, brother, cloaks, really, though · trade |
| event\_say · 20>29 | fac \< 6 → e.message:findi("cloak") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L30) \[Baobob\] · 21, Baobob, anymore, brother, quality, pieces, unless · request, trade, standing |
| event\_say · 20>31 | fac \< 6 → e.message:findi("belt") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L32) 5, brother's, doesn't, making, pieces, ruined · request, trade |
| event\_say · 20>33 | fac \< 6 → e.message:findi("boot") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L34) 15, Baobob, quality, harder, medium, pieces, really · request, trade |
| event\_say · 36 | otherwise | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L37) Hmm, Plains, Karana, comfortable, yourself, friends, helping, aiding |
| event\_trade · 44 | High Quality Bear Skin #13752 + gold 21 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L45) anything, sorry, thing • [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L46) Nice, cloak, bear • SummonItem Bear-hide Cape #2902 • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • AddEXP 500 |
| event\_trade · 54 | Medium Quality Bear Skin #13751 + gold 15 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L55) anything, sorry, thing • [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L56) Ohh, friends, always, things, bear, best • SummonItem Bear-hide Boots #2903 • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • AddEXP 500 |
| event\_trade · 64 | Low Quality Bear Skin #13750 + gold 5 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L65) anything, sorry, thing • [L66 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Chanda_Miller.lua#L66) making, belts, bear, hope, love • SummonItem Bear-hide Belt #2904 • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05693

**Crumpy Irontoe** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Crumpy_Irontoe.lua)

NPC candidates 4164

See the source for control flow or shared behavior.

## I05694

**Gnasher Furgutt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Gnasher_Furgutt.lua)

NPC candidates 4181

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Gnasher_Furgutt.lua#L4) Gnasher, yourself, friends, mcneal, places, alone · standing, question |
| event\_trade · 11 | Tattered Note #18800 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Gnasher_Furgutt.lua#L12) weapons, mcneal, stout, next · request • SummonItem Case of Blackburrow Stout #13131 • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Qeynos #291 -10 • Faction Corrupt Qeynos Guards #230 5 • Faction Guards of Qeynos #262 -10 • Faction Kane Bayle #273 5 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05695

**Guard Bixby** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Bixby.lua)

NPC candidates 4063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Bixby.lua#L3) Time · conflict · variable |

## I05696

**Guard Cheslin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua)

NPC candidates 4004, 4081, 4076

**Inputs** · hail / father sent me / donate / illusion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L18) Guard, Cheslin, Sydwend, Feel, Qeynos, adventurer, protect, guards, mighty, serve · greeting |
| event\_say · 19 | e.message:findi("father sent me") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L20) Qeynos, formidable, antonius, opponent, training, beware · warning, greeting |
| event\_say · 21 | e.message:findi("donate") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L22) Leopold, creature, esteemed, injured, course, donate • SummonItem Donation #13295 |
| event\_say · 24>25 | e.message:findi("illusion") → illusionResponse == 0 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L26) \[Illusion\] · Illusion, dropped, cards, seem |
| event\_say · 24>28 | e.message:findi("illusion") → otherwise | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L29) Illusion, Darn, somewhere, probably, dropped, during, minute · directions, standing, question |
| event\_trade · 38 | Chrono Cyclone #13906 |  |
| event\_trade · 42 | Diamond Vale #13907 |  |
| event\_trade · 46 | Ebon Lotus #13904 |  |
| event\_trade · 50 | Library of Erudin #13905 |  |
| event\_trade · 54 | correctHandin == 1 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L55) \[illusion\] · Wow, Ebon, Lotus, Library, Erudin, Chrono, Cyclone, Diamond, Vale, Man, illusion, together, thought, cards |
| event\_trade · 57 | correctHandin == 1 and chronoReturned == 1 and diamondReturned == 1 and ebanReturned == 1 and libraryReturned == 1 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L58) Qeynos, Cheslin, Master, Chesgard, Knights, Thunder, assisting, swordsman, trouble, father, follow • SummonItem Sealed Letter #18839 • Faction Guards of Qeynos #262 5 • Faction Antonius Bayle #219 5 • Faction Corrupt Qeynos Guards #230 -10 • Faction Circle of Unseen Hands #223 -10 • Faction Merchants of Qeynos #291 5 • AddEXP 1500 • GiveCash 0, 0, 2, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 81 | e.wp == 1 | [L82 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L82) travelers, protect, fellow, guards, return · request, greeting • signal Hefax\_Tinmar · 4142, 1 • signal Mogan\_Delfin · 4069, 1 |
| event\_waypoint\_arrive · 85 | e.wp == 3 | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L86) Fear, Cheslin, masterful, travelers, protect, simple • [L88 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L88) drop · question |
| event\_waypoint\_arrive · 89 | e.wp == 4 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L90) Fear, Cheslin, masterful, travelers, protect, simple • [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L92) drop · question |
| event\_waypoint\_arrive · 93 | e.wp == 7 | [L94 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L94) Fear, Cheslin, masterful, travelers, protect, simple • [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L96) drop · question |
| event\_waypoint\_arrive · 97 | e.wp == 9 | [L98 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L98) Fear, Cheslin, masterful, travelers, protect, simple • [L100 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L100) drop · question |
| event\_waypoint\_arrive · 101 | e.wp == 11 | [L102 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Cheslin.lua#L102) \[illusion\] · Darn, illusion, playing, anyone, return, cards · request |

## I05697

**Guard Chrighton** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Chrighton.lua)

NPC candidates 4180

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Chrighton.lua#L3) Time · conflict · variable |

## I05698

**Guard Kellot** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Kellot.lua)

NPC candidates 4067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Kellot.lua#L3) Time · conflict · variable |

## I05699

**Guard Leopold** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Leopold.lua)

NPC candidates 4061

**Inputs** · hail / donate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Leopold.lua#L4) Qeynos, Hills, creatures, surprised, vicious, moving, stands · greeting · variable |
| event\_say · 5 | e.message:findi("donate") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Leopold.lua#L6) Temple, Thunder, Guard, Cheslin, members, donate, father, member, along • SummonItem Donation #13294 |
| event\_combat · 12 | e.joined | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Leopold.lua#L13) Time · conflict · variable |
| event\_waypoint\_arrive · 18 | e.wp == 2 | DoAnim 29 |

## I05700

**Guard Miles** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Miles.lua)

NPC candidates 4141

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Miles.lua#L3) Time · conflict · variable |

## I05701

**Guard Monroe** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Monroe.lua)

NPC candidates 4068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Monroe.lua#L3) Time · conflict · variable |

## I05702

**Guard Nash** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Nash.lua)

NPC candidates 4066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 1 | DoAnim 29 |
| event\_combat · 8 | e.joined | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Nash.lua#L9) Time · conflict · variable |

## I05703

**Guard Philbin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Philbin.lua)

NPC candidates 4062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Guard_Philbin.lua#L3) Time · conflict · variable |

## I05704

**Hefax Tinmar** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Hefax_Tinmar.lua)

NPC candidates 4142

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Hefax_Tinmar.lua#L3) Time · conflict · variable |
| event\_signal · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Hefax_Tinmar.lua#L8) already, feel, safe |

## I05705

**Holly Windstalker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Holly_Windstalker.lua)

NPC candidates 4057

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Holly_Windstalker.lua#L3) Holly, Windstalker, Protector, Pine, Qeynos, Hills, adventurer, friends, harming, hunting, brings · question · variable |

## I05706

**Konem Matse** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Konem_Matse.lua)

NPC candidates 4072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 13 | Message to Konem #18921 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Konem_Matse.lua#L14) Phin's, Phin, always, friend, hasn't, fault, order · request, question • SummonItem Grathin's Invoice #18922 • Faction Silent Fist Clan #309 5 • Faction Guards of Qeynos #262 1 • Faction Ashen Order #361 1 • AddEXP 1500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05707

**Lamangao Fallstine** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Lamangao_Fallstine.lua)

NPC candidates 4202

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Lamangao_Fallstine.lua#L3) important, someone, waiting, afraid, arrive · variable |

## I05708

**Marton Sayer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Marton_Sayer.lua)

NPC candidates 4065

**Inputs** · hail / powerful dog / gnoll slayer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Marton_Sayer.lua#L7) \[powerful dog\] · especially, provisions, encounter, knowledge, powerful · greeting |
| event\_say · 8 | e.message:findi("powerful dog") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Marton_Sayer.lua#L9) \[Gnoll Slayer\] · Lord, Elgnub, Joseph, Gnoll, Slayer, encountered, against, chance, common, infant |
| event\_say · 10 | e.message:findi("gnoll slayer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Marton_Sayer.lua#L11) Gnoll, Slayer, Sayers, Joseph, Sayer, generations, longsword, ferocity, precious, battle |
| event\_trade · 18 | Baby Joseph Sayer #12204 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Marton_Sayer.lua#L19) Baby, Joseph, Momma, Lord, Elgnub, Gnoll, Slayer, adventurer, snatched, rescued, slayer', noses • SummonItem Gnoll Slayer #5416 • Faction Merchants of Qeynos #291 20 • Faction Circle of Unseen Hands #223 -4 • Faction Antonius Bayle #219 3 • Faction Coalition of Tradefolk #229 2 • Faction Guards of Qeynos #262 4 • AddEXP 500 • GiveCash 0, 0, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05709

**Mira Sayer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Mira_Sayer.lua)

NPC candidates 4064

**Inputs** · hail / tax collection / crying

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Mira_Sayer.lua#L6) problems, bandits, careful, welcome, brings · warning, greeting, question · variable |
| event\_say · 7 | e.message:findi("tax collection") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Mira_Sayer.lua#L8) uncontrollably, tear-filled, looks, eyes, sobs |
| event\_say · 9 | e.message:findi("crying") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Mira_Sayer.lua#L10) Flynn, Antonius, highwayman, dreadful, halfling, retrieve, payment · directions |

## I05710

**Misty Storyswapper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Misty_Storyswapper.lua)

NPC candidates 4193

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Misty_Storyswapper.lua#L3) Nice, Guard, mccluskey, fellow, inform, profit, bard · variable |

## I05711

**Mogan Delfin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Mogan_Delfin.lua)

NPC candidates 4069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Mogan_Delfin.lua#L3) Time · conflict · variable |
| event\_signal · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Mogan_Delfin.lua#L8) already, feel, safe |

## I05712

**Neclo Rheslar** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Neclo_Rheslar.lua)

NPC candidates 4032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Note to Neclo #18823 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Neclo_Rheslar.lua#L6) Daenor, Here's, Practice, protect, friend, useful, harsh, world · greeting • SummonItem Spell: Minor Shielding #15288 • Faction Order of Three #342 10 • Faction Bloodsabers #221 -10 • Faction Guards of Qeynos #262 10 • Faction Opal Darkbriar #296 -10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05713

**Niclaus Ressinn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua)

NPC candidates 4060

**Inputs** · hail / undead prowling / parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L6) \[undead prowling\] · Niclaus, Ressinn, Paladin, Life, Qeynos, Hills, High, Priestess, Jahnda, prowling, received, scouting, reports, orders · greeting · variable |
| event\_say · 7 | e.message:findi("undead prowling") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L8) \[parchment\] · Bertoxxulous, bertoxxulous', adventurers, misfortune, clutching, obviously |
| event\_say · 9>10 | e.message:findi("parchment") → e.qglobals.niclaus\_arcane\_page == "complete" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L11) Kazlo, explained, drawings, already, thanks · gratitude |
| event\_say · 9>12 | e.message:findi("parchment") → not player:HasItem(13718) | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L13) Kazlo, Naedra, Order, Three, South, Qeynos, decipher, drawings, believe, spell, book · directions • SummonItem Torn Parchment #13718 • set\_global "niclaus\_arcane\_page", "issued", 5, "F" |
| putrid\_factions · - | — | Faction Priests of Life #341 50 |
| putrid\_factions · - | — | Faction Knights of Thunder #280 15 |
| putrid\_factions · - | — | Faction Guards of Qeynos #262 25 |
| putrid\_factions · - | — | Faction Bloodsabers #221 -12 |
| putrid\_factions · - | — | Faction Antonius Bayle #219 7 |
| event\_trade · 32 | Note to Niclaus #18970 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L33) Norrath, Rodcet, Jahnda, Bertoxxulous, assistance, skeletons, becoming, evidence, gathered · request • putrid\_factions putrid\_factions e • GiveCash 4, 0, 0, 0 • set\_global "niclaus", "1", 1, "H12" |
| event\_trade · 38 | qglobals\["niclaus"\] == "1" and Putrid Rib Bone #13722 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L39) Excellent, Rodcet, Jahnda, Temple, Life, Bertoxxlous, Norrath, Plaguebringer, appreciation, influence, evidence, efforts, minions · request, gratitude • delete\_global "niclaus" • putrid\_factions putrid\_factions e • QuestReward Pouch of Evidence #13724 · XP 16000 · coin 6c 2s 1g 0p |
| event\_trade · 44 | item\_lib.return\_items(NPC, player, e.trade, false) | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L45) thanks, guess, quite · gratitude |
| event\_waypoint\_arrive · 50 | e.wp == 4 or e.wp == 8 | DoAnim 62 |
| event\_waypoint\_arrive · 54 | e.wp == 6 | DoAnim 29 |
| event\_waypoint\_arrive · 56 | e.wp == 7 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L57) Guard, Geupal, gather, undead, quick, ruins, near · request |
| event\_waypoint\_arrive · 59 | e.wp == 9 | DoAnim 7 |
| event\_waypoint\_arrive · 61 | e.wp == 10 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Niclaus_Ressinn.lua#L62) Shh, congregate, eventually, amongst, protect, fiends |

## I05714

**Pemawen Vorana** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Pemawen_Vorana.lua)

NPC candidates 4200

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Pemawen_Vorana.lua#L3) important, someone, waiting, afraid, arrive · variable |

## I05715

**Rephas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rephas.lua)

NPC candidates 4037

**Inputs** · hail / karana

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rephas.lua#L7) \[Karana's\] · Aagggh, Far, Karana's, wrath, call · standing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rephas.lua#L9) Heh, Ignorant, Begone, stupidity · standing |
| event\_trade · 16 | Rat Ears #13072 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rephas.lua#L17) Karana, course, eating, fields, little, enjoy • SummonItem Grilled Rat Ears #13719 • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction The Freeport Militia #330 -1 • Faction Opal Darkbriar #296 -1 • AddEXP 200 |
| event\_trade · 25 | Grilled Rat Ears #13719 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rephas.lua#L26) Wha, Rephas, acquired, ain't, guess, hands, least · request, directions, question • SummonItem Fish Scales #13076 • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction The Freeport Militia #330 -1 • Faction Opal Darkbriar #296 -1 • AddEXP 200 |
| event\_trade · 34 | Giant Rat Ear #13050 + Giant Rat Ear #13050 + Giant Rat Ear #13050 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rephas.lua#L35) Wow, Bigger'n, You've, Karana, grizzly, running, varmint, earned, friend · gratitude, question • SummonItem Rat Ear Pie #18103 • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction The Freeport Militia #330 -1 • Faction Opal Darkbriar #296 -1 • AddEXP 200 |
| event\_trade · 43 | Giant Rat Ear #13050 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rephas.lua#L44) beauties, cooking, recipe, secret, meaty · request • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction The Freeport Militia #330 -1 • Faction Opal Darkbriar #296 -1 • AddEXP 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05716

**Rilca Leafrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rilca_Leafrunner.lua)

NPC candidates 4054

**Inputs** · hail / for you / invasion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(1200000,3600000) |
| event\_timer · 9 | e.timer == "depop" | depop\_with\_timer |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rilca_Leafrunner.lua#L16) \[for me\] · importance, seems, speak, wish · directions, question |
| event\_say · 17 | e.message:findi("for you") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rilca_Leafrunner.lua#L18) \[invasion\] · Surefall, Blackburrow, information, encryption, couriers, invasion, marching · request |
| event\_say · 19 | e.message:findi("invasion") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rilca_Leafrunner.lua#L20) Apparently, Jaggedpine, Surefall, While, information, assistance, entrance, invasion, believe |
| event\_trade · 27 | Marching Orders #15931 + Invasion Plans #15932 + Area Maps of Qeynos Hills #15933 + Encryption Key #15934 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Rilca_Leafrunner.lua#L28) Surefall, documents, actually, prepared, defense, exactly · conflict • SummonItem Club of Gnoll Bashing #15935 • AddEXP 15000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05717

**Sarri Modav** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Sarri_Modav.lua)

NPC candidates 4070

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Sarri_Modav.lua#L6) \[ready\] · Council, New, Tanaan, Shadowrest, Until, Keeper, gatekeeper, transport, greeting, pleasure, recently · gratitude • [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Sarri_Modav.lua#L7) Shadowrest, available, bodies · variable |
| event\_say · 8 | e.message:findi("ready") | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Sarri_Modav.lua#L9) stretches, yourself, pulled, twists, world • MovePC 187, -27, -245.6, 8, 384 |

## I05718

**Sir Edwin Motte** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Sir_Edwin_Motte.lua)

NPC candidates 4077

See the source for control flow or shared behavior.

## I05719

**Talym Shoontar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Talym_Shoontar.lua)

NPC candidates 4157

See the source for control flow or shared behavior.

## I05720

**Tol Nicelot** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Tol_Nicelot.lua)

NPC candidates 4205

See the source for control flow or shared behavior.

## I05721

**Tovax Vmar** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Tovax_Vmar.lua)

NPC candidates 4020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Tovax_Vmar.lua#L7) Tovax's, letter, sealed, lands, robes, slips |
| event\_trade · 13 | Sealed Letter #18802 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Tovax_Vmar.lua#L14) Here's, little, thanks, chump, chum, mean · gratitude • Faction Bloodsabers #221 50 • Faction Guards of Qeynos #262 -10 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -10 • Faction Corrupt Qeynos Guards #230 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05722

**Ubzial Iyeaql** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Ubzial_Iyeaql.lua)

Empty file. No dialogue inferred.

## I05723

**Varsoon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Varsoon.lua)

NPC candidates 4171

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Varsoon\_the\_Undying · 4190, 105, 0, xloc, yloc, zloc, hloc |

## I05724

**Waradern Skymoor** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Waradern_Skymoor.lua)

NPC candidates 4204

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Waradern_Skymoor.lua#L3) important, someone, waiting, afraid, arrive · variable |

## I05725

**Wyle Bimlin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeytoqrg/Wyle_Bimlin.lua)

NPC candidates 4073

See the source for control flow or shared behavior.


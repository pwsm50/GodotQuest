# Neriak - 3rd Gate · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a spectral shimmer](#i04134) · [Draan N-Ryt](#i04135) · [Eolorn J-Axx](#i04137) · [Eolorn J\`Axx](#i04136) · [Exterminator Gilea](#i04138) · [Gribnor the Small](#i04133) · [Hekzin G-Zule](#i04139) · [High Priestess Alexandria](#i04140) · [Ithvol K-Jasn](#i04141) · [Kanthu M-Rekkor](#i04142) · [Lokar To-Biath](#i04143) · [Loveal S-Nez](#i04144) · [Mare X-Lottl](#i04145) · [Medron Y-Lask](#i04146) · [Mizr N-Mar](#i04147) · [Molon T-Plth](#i04148) · [Nallar Q-Tentu](#i04149) · [Nezzka Tolax](#i04150) · [Noxhil V-Sek](#i04151) · [Pazin Punox](#i04152) · [Perrir Zexus](#i04153) · [player](#i04166) · [Qrixat Du-voy](#i04154) · [Sazan K-Jartan](#i04155) · [Selzar L-Crit](#i04156) · [Talorial D-Estalian](#i04157) · [Tani N-Mar](#i04158) · [Torxal Smalane](#i04159) · [Tralon Din-a](#i04160) · [Ulazia W\`Selo](#i04161) · [Ulraz S-Lon](#i04162) · [Verina Tomb](#i04163) · [Xantis Ixtax](#i04164) · [Xon Quexill](#i04165)

## I04134

**a spectral shimmer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/%2523a_spectral_shimmer.lua)

Empty file. No dialogue inferred.

## I04135

**Draan N-Ryt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Draan_N-Ryt.lua)

NPC candidates 42086

**Inputs** · hail / adamantite ore / adamantite chainmail / enchanted adamantite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Draan_N-Ryt.lua#L6) \[adamantite ore / adamantite chainmail\] · Draan, Ryt, adamantite, chainmail, provider, master, purest |
| event\_say · 7 | e.message:findi("adamantite ore") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Draan_N-Ryt.lua#L8) Adamantite, Teir, Dal, Neriak, Nectar, Folded, Ogres, Ogre, Swill, specialized, enchanters, techniques, developed, crafting |
| event\_say · 9 | e.message:findi("adamantite chainmail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Draan_N-Ryt.lua#L10) \[enchanted adamantite\] · Adamantite, Teir, Dal, Veils, Coifs, Tunics, appropriate, specialized, neckguards, techniques, bracelets |
| event\_say · 11 | e.message:findi("enchanted adamantite") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Draan_N-Ryt.lua#L12) Enchanted, Teir, Dal, Forge, adamanatite, appropriate, adamantite, chainmail, requires |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04137

**Eolorn J-Axx** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Eolorn_J-Axx.lua)

Empty file. No dialogue inferred.

## I04136

**Eolorn J\`Axx** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Eolorn_J%2560Axx.lua)

NPC candidates 42072

**Inputs** · hail / foreign take / retrieve the chest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Eolorn_J%2560Axx.lua#L8) \[foreign take\] · guidance, recruits, retrieve, appoint, foreign · directions, conflict |
| event\_say · 9 | e.message:findi("foreign take") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Eolorn_J%2560Axx.lua#L10) \[retrieve the chest\] · Freeport, operating, awaiting, delivery, retrieve, monthly |
| event\_say · 11 | e.message:findi("retrieve the chest") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Eolorn_J%2560Axx.lua#L12) Freeport, Commonlands, Search, Giz, accessible, aqueducts, encounter, passages, careful · request, warning • SummonItem Sealed Letter #18844 |
| event\_trade · 19 | Tattered Note #18752 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Eolorn_J%2560Axx.lua#L20) Ebon, Mask, Here's, Seek, Don't, breathin', impress, masters, pretty, trophy · directions, question • SummonItem Old Black Tunic\* #13581 • AddEXP 100 • Faction Ebon Mask #244 100 • Faction Guards of Qeynos #262 -5 • Faction Wolves of the North #320 -25 • Faction Guardians of the Vale #263 -10 • Faction Carson McCabe #329 -25 |
| event\_trade · 29 | Locked Chest #13891 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Eolorn_J%2560Axx.lua#L30) Freeport, survived, belongs, rewards, hands, house · variable • SummonItem Rat Pelt Cape #1051 • AddEXP 200 • GiveCash 0, 0, 5, 0 • Faction Ebon Mask #244 10 • Faction Guards of Qeynos #262 -5 • Faction Wolves of the North #320 -5 • Faction Guardians of the Vale #263 -5 • Faction Carson McCabe #329 -5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04138

**Exterminator Gilea** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Exterminator_Gilea.lua)

NPC candidates 42021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Exterminator_Gilea.lua#L7) eradicate, bringing, whiskers, rodents, running · greeting · variable |
| event\_trade · 13 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Exterminator_Gilea.lua#L14) rodents, coins, honor, deal, work • Faction Dreadguard Inner #370 10 • Faction Dark Bargainers #236 10 • Faction Indigo Brotherhood #270 10 • Faction Primordial Malice #1522 -10 • AddEXP 5 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04133

**Gribnor the Small** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/%2523Gribnor_the_Small.lua)

Empty file. No dialogue inferred.

## I04139

**Hekzin G-Zule** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Hekzin_G-Zule.lua)

NPC candidates 42045

**Inputs** · hail / new rogue \| joining this house of rogues / dark shield of ebon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Hekzin_G-Zule.lua#L7) \[new rogue / joining this house of rogues\] · How's, Correct, interest, speaking, joining, appear, rogues · question |
| event\_say · 8 | e.message:findi("new rogue") or e.message:findi("joining this house of rogues") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Hekzin_G-Zule.lua#L9) \[Dark Shield of Ebon\] · Ebon, Mask, Nektulos, Dark, Shield, attempting, combine, respect, skilled, create · request • SummonItem Empty Bag #17943 |
| event\_say · 11 | e.message:findi("dark shield of ebon") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Hekzin_G-Zule.lua#L12) Dark, Shield, Ebon, Neriak, Besides, advantage, craftsmen, carried, lighter, shields |
| event\_trade · 18 | Bag of Snake Parts #13889 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Hekzin_G-Zule.lua#L19) \[Dark Shield of Ebon\] · Fine, Maybe, Dark, Shield, Ebon, snakescale, already, moment, armor, scrub • SummonItem Dark Shield of Ebon #12258 • GiveCash 0, 4, 0, 0 • Faction Wolves of the North #320 -1 • Faction Guards of Qeynos #262 -1 • Faction Ebon Mask #244 2 • Faction Guardians of the Vale #263 -1 • Faction Carson McCabe #329 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04140

**High Priestess Alexandria** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua)

NPC candidates 42019

**Inputs** · hail / cleric of innoruuk / interested in proving myself / magical relic / important items / armor recipes / armguards / boots / bracer / breastplate / gauntlets / greaves / helm / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L9) \[Cleric of Innoruuk\] · Clerics, Innoruuk, Cleric, necessary, business, training, heathen, loyalty · greeting, question |
| event\_say · 10 | e.message:findi("cleric of innoruuk") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L11) \[interested in proving yourself\] · However, God, Obviously, determination, willingness, interested, anything, elements · variable |
| event\_say · 12 | e.message:findi("interested in proving myself") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L13) \[magical relic\] · Lord, Innoruuk, Lets, Initiate, Darkpriest, Armor, eagerness, gathering, impressed, promising, devotion |
| event\_say · 14 | e.message:findi("magical relic") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L15) \[Helms / Bracers / Boots / Armguards / Greaves / Gauntlets / Breastplates / important items\] · Someone, Initiate, Darkpriest, Helms, Bracers, Boots, Armguards, Greaves, Gauntlets, Breastplates, However, Breastplate, difficulty, important · request • SummonItem Dark Blessed Box #17245 |
| event\_say · 17 | e.message:findi("important items") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L18) \[armor recipes\] · Neriak, Forest, Nektulos, Helms, Priests, Rodcet, Nife, responsibility, adventuring, component, creatures, different · request, directions |
| event\_say · 19 | e.message:findi("armor recipes") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L20) Dark, Blessed, Box, Simply, applicable, presented, combine, almost, course · request |
| event\_say · 21 | e.message:findi("armguards") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L22) Excellent, Dark, Blessed, Box, Initiate, Darkpriest's, Armguards, 3, Helms, Lifebringer, 1, Garter, Snake, Tongue · request · variable • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 24 | e.message:findi("boots") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L25) Boots, Lavastorm, Combine, 2, Helms, Lifebringer, Fire, Beetle, Legs, Flasks, Water, Refined, Holy, Metal • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 27 | e.message:findi("bracer") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L28) Initiate, Darkpriest's, Bracer, 1, Helm, Lifebringer, Orc, Scalp, Snake, Egg, Red, Wine, Combine, Refined · request • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 30 | e.message:findi("breastplate") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L31) Armor, Branaddar, 5, Helms, Lifebringer, 1, Deathfist, Templar, Scalp, Embalming, Dust, Matted, Halfling, Hide · request • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 33 | e.message:findi("gauntlets") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L34) Initiate, Darkpriest's, Gauntlets, 3, Helms, Lifebringer, 1, Halfling, Blood, Leatherfoot, Raiders, Skullcap, Combine, Box · request, conflict • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 36 | e.message:findi("greaves") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L37) Forge, Refined, Holy, Metal, Initiate, Darkpriest's, Greaves, 4, Helms, Lifebringer, 2, Spiderling, Eyes, Deathfist · request · variable • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 39 | e.message:findi("helm") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L40) Helm, God, Rodcet, Nife, Seek, 1, Lifebringer, Low, Quality, Wolf, Skin, Black, Mamba, Short · request, directions, question · variable • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 42 | e.message:findi("final test") | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L43) Ultricle, Provide, initiates, separated, progress, training, collect · request, gratitude |
| event\_trade · 49 | Tattered Journal Page 1 #22617 + Tattered Journal Page 2 #22618 + Tattered Journal Page 3 #22619 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/High_Priestess_Alexandria.lua#L50) battlefield, certainly, classroom, dedicated, initiates · request • SummonItem Mace of the Darkpriest #22698 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04141

**Ithvol K-Jasn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua)

NPC candidates 42043

**Inputs** · hail / initiate / willing / disciple / deliver the provisions

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| innoruuk\_faction · - | — | Faction King Naythox Thex #278 10 |
| innoruuk\_faction · - | — | Faction Priests of Innoruuk #340 10 |
| innoruuk\_faction · - | — | Faction Clerics of Tunare #226 -30 |
| innoruuk\_faction · - | — | Faction Priests of Life #341 -30 |
| innoruuk\_faction · - | — | Faction Priests of Marr #362 -30 |
| innoruuk\_faction · - | — | Faction Primordial Malice #1522 -30 |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua#L16) Spires, hatred, status, within, sense, aura · greeting, question · variable |
| event\_say · 17 | player:HasItem(1369) and e.message:findi("initiate") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua#L18) Initiate, station, willing, accept, desire, temple · question · variable |
| event\_say · 19 | player:HasItem(1369) and e.message:findi("willing") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua#L20) Spires, Nektulos, Master, Whoopal, Draxiz, Ryt, desecrating, anticipate, halflings, hopeless, initiate · hunt |
| event\_say · 21 | player:HasItem(1370) and e.message:findi("disciple") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua#L22) Hate, King, Naythox, Thex, Teir, Dal, Empire, Faydwer, Lesser, Faydark, Mayong, Mistmoore, Fier, Koada · question |
| event\_say · 23 | player:HasItem(1370) and e.message:findi("deliver the provisions") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua#L24) Dran, Slug, Rembor, Foreign, Quarter, Ithvol, Hate, Empire, Faydark, Camp, establishment, provisions, disciple, prepared · directions |
| event\_trade · 30 | Head of a Halfling Spy #12497 + Initiate Symbol of Innoruuk #1369 | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua#L31) Hate, Kingdom, King, Naythox, Thex, Innoruuk, Wear, calculating, discovered, deceptive, defending, disciple · variable • SummonItem Disciple Symbol of Innoruuk #1370 • AddEXP 4000 • innoruuk\_faction innoruuk\_faction e |
| event\_trade · 35 | Voucher of Service to Naythox #12499 + Swiftmoon's Head #12498 + Receipt for Provisions Crate #19029 + Disciple Symbol of Innoruuk #1370 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ithvol_K-Jasn.lua#L36) King, Naythox, Thex, Regent, Symbol, Innoruuk, Congratulations, usefulness, devotion, service, hatred, ideals · variable • SummonItem Regent Symbol of Innoruuk #1371 • AddEXP 8000 • innoruuk\_faction innoruuk\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04142

**Kanthu M-Rekkor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua)

NPC candidates 42075

**Inputs** · hail / materials / boots / bracer / coif / gloves / leggings / sleeves / tunic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L9) \[materials\] · Selzar's, Rogue, House, Ebon, Mask, Ashen, Bone, Mail, Neriak, Nektulos, Forest, construction, assembled, materials · directions, greeting · variable |
| event\_say · 10 | e.message:findi("materials") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L11) \[gloves / boots / bracer / coif / leggings / sleeves / tunic\] · Rivervale, Nektulos, Forest, creatures, dangerous, halflings, materials, halfling · hunt, directions, question • SummonItem Mail Assembly Kit #17124 |
| event\_say · 13 | e.message:findi("boots") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L14) \[silk thread\] · Ashen, Bone, Mail, Boots, Assembly, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, halfling, combine • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L17) \[silk thread\] · Ashen, Bone, Mail, Bracer, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 19 | e.message:findi("coif") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L20) \[silk thread\] · Ashen, Bone, Mail, Coif, Assembly, Kit, Tattered, Cap, Pattern, components, drakeling, necessary, halfling, combine • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 22 | e.message:findi("gloves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L23) \[silk thread\] · Ashen, Bone, Mail, Gloves, Assembly, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, halfling, combine • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 25 | e.message:findi("leggings") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L26) \[silk thread\] · Ashen, Bone, Mail, Leggings, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 28 | e.message:findi("sleeves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L29) \[silk thread\] · Ashen, Bone, Mail, Sleeves, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 31 | e.message:findi("tunic") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L32) \[silk thread\] · Ashen, Bone, Mail, Tunic, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, pristine • SummonItem Tattered Tunic Pattern #19556 |
| event\_trade · 39 | Note to Kanthuk #2416 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Kanthu_M-Rekkor.lua#L40) \[materials\] · Selzar's, Rogue, House, Ebon, Mask, Ashen, Bone, Mail, Neriak, Nektulos, Forest, construction, assembled, materials · directions, greeting · variable • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04143

**Lokar To-Biath** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua)

NPC candidates 42098, 42036

**Inputs** · hail / innoruuk / scribe of dal / dead / vow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| lokar\_faction · - | — | Faction Dark Bargainers #236 10 |
| lokar\_faction · - | — | Faction Dreadguard Outer #334 1 |
| lokar\_faction · - | — | Faction Dreadguard Inner #370 1 |
| lokar\_faction · - | — | AddEXP exp |
| event\_combat · 14 | e.joined | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L15) Dark, Bargainers, blade, feel |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L21) Scribe, Innoruuk, business, begone · standing |
| event\_say · 22 | e.message:findi("innoruuk") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L23) nothing, scribe |
| event\_say · 24 | e.message:findi("scribe of dal") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L25) \[dead\] · Scribes, Dal, least, since, dead, most · question |
| event\_say · 26 | e.message:findi("dead") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L27) Innoruuk, Blind, Fish, remember, bottle, tithe, wine |
| event\_say · 28 | e.message:findi("vow") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L29) Break, Were, 70, Innoruuk, tithe, gold · trade, question |
| event\_trade · 35 | gold 70 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L36) Scribe, Dal, break, note · request • SummonItem Note #18200 • lokar\_faction lokar\_faction e, 100 |
| event\_trade · 39>41 | Red Wine #13030 → exchange \> 1 and not Red Wine #13030 |  |
| event\_trade · 39 | Red Wine #13030 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L42) \[vow\] · Innoruuk, Scribe, Dal, Blind, Fish, information, disguised, barkeep, silence, exists • lokar\_faction lokar\_faction e, 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Lokar_To-Biath.lua#L50) Dark, Bargainer, unnoticed, death, goes · conflict |

## I04144

**Loveal S-Nez** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua)

NPC candidates 42042

**Inputs** · hail / delegated duties / perform a test / befallen / thex mallet / queen cristanos thex / king naythox thex / appointed tasks

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L8) \[delegated duties\] · Dead, conversation, delegated, continue, stronger, bravado · question |
| event\_say · 9 | e.message:findi("delegated duties") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L10) \[perform a test\] · Glory, Still, affections, captured, assured, perform, require · directions, conflict, question |
| event\_say · 11>12 | e.message:findi("perform a test") → player:GetFaction(NPC) \>= 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L13) Dead, presence, strike, enter, dare, down · question |
| event\_say · 11>14 | e.message:findi("perform a test") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L15) Lavastorm, Mountain, Range, Sir, Lindeal, Temple, Marr, Use, compromised, everlasting, assistance, sightings, between |
| event\_say · 17 | e.message:findi("befallen") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L18) \[Thex Mallet\] · Long, Befallen, Koada, Dal, Faydwer, Commander, Windstream, Thex, Mallet, abandoned, centuries, continent, koada'dal, military · directions |
| event\_say · 19 | e.message:findi("thex mallet") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L20) Thex, Mallet, Queen, successful, retrieval, location, separate, believe |
| event\_say · 21 | e.message:findi("queen cristanos thex") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L22) Queen, Teir, Dal, King, Naythox, Dead, Neriak, position, powerful, rightful, servants, teir'dal |
| event\_say · 23 | e.message:findi("king naythox thex") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L24) Teir, Dal, Neriak, nonetheless, suppressed, competent, powerful, teir'dal |
| event\_say · 25 | e.message:findi("appointed tasks") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L26) Commonlands, Kizdean, Gix, Utalk, Adarev, Otcin, Remember, appropriate, important, password, journey, require · directions |
| event\_trade · 32 | Testimony #18828 |  |
| event\_trade · 32>33 | Testimony #18828 → player:GetFaction(NPC) \>= 5 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L34) Dead, presence, strike, enter, dare, down · question • SummonItem Testimony #18828 |
| event\_trade · 32>36 | Testimony #18828 → otherwise | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L37) \[appointed tasks\] · Dead, interested, appointed, succeeded, valuable, promise · request, question • SummonItem Cloak of the Undead Eye #2317 • GiveCash 0, 0, 14, 0 • AddEXP 33750 • Faction The Dead #239 25 • Faction Queen Cristanos Thex #303 3 • Faction King Naythox Thex #278 -3 • Faction Keepers of the Art #275 -3 • Faction Eldritch Collective #245 -3 • Faction Primordial Malice #1522 -50 |
| event\_trade · 49 | Thex Mallet #13390 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L50) Queen, Cristanos, Reaper, Dead, abandoned, performed, supremely, trembling, believe · gratitude, question • SummonItem Reaper of the Dead #5374 • AddEXP 33750 • Faction The Dead #239 100 • Faction Queen Cristanos Thex #303 15 • Faction King Naythox Thex #278 -15 • Faction Keepers of the Art #275 -15 • Faction Eldritch Collective #245 -15 • Faction Primordial Malice #1522 -200 |
| event\_trade · 60 | Sealed Letter #18889 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Loveal_S-Nez.lua#L61) \[Befallen / Thex Mallet\] · Befallen, Thex, Mallet, expeditionary, encountered, adventurer, problems, dragoon • GiveCash 4, 0, 0, 0 • SummonItem Bandages #13009 · 2 • SummonItem Iron Ration #13005 · 2 • SummonItem Torch #13002 • AddEXP 100 • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04145

**Mare X-Lottl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua)

NPC candidates 42051

**Inputs** · hail / tayla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua#L9) Guards |
| event\_waypoint\_arrive · 14 | e.wp == 10 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua#L15) Yoohoo |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua#L21) Two, letting, sweetie, little, dance, gold · greeting, trade, question |
| event\_say · 22 | e.message:findi("tayla") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua#L23) Mare, Jasper, belongs, little, really, heart, scamp · directions, question |
| event\_trade · 29 | Jasper #10020 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua#L30) Jasper, Tayla, King's, Court, Belyea, Baron, beautiful, important, compared, creature, half-elf · request • SummonItem Klok's Seal #54026 |
| event\_trade · 32 | gold 2 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua#L33) Oooh, abundance, patron, gold, love · trade • set\_timer "dance", 3000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 40>42 | e.timer == "dance" → dance\_count \< 5 | DoAnim eq.ChooseRandom(28, 36, 40, 42, 51, 52, 53, 58, 60, 62, 64, 70) |
| event\_timer · 40>44 | e.timer == "dance" → otherwise | stop\_timer "dance" |
| event\_death\_complete · - | — | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mare_X-Lottl.lua#L52) Dark, Bargainer, unnoticed, death, goes · conflict |

## I04146

**Medron Y-Lask** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Medron_Y-Lask.lua)

NPC candidates 42014

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Medron_Y-Lask.lua#L4) Furrier, Royale, Norraths, creatures, variety, welcome, finest, lesser · directions, greeting • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04147

**Mizr N-Mar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mizr_N-Mar.lua)

NPC candidates 42011

**Inputs** · hail / coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mizr_N-Mar.lua#L8) scroll · trade, question |
| event\_say · 9 | e.message:findi("coin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mizr_N-Mar.lua#L10) coin · trade, question |
| event\_trade · 16 | gold 50 or platinum 5 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mizr_N-Mar.lua#L17) Sultin, rune, sent • SummonItem Rune of Fortune #10532 |
| event\_trade · 19 | Glowing Coin of Tash #10791 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Mizr_N-Mar.lua#L20) Coin, Tash, Tarn, Raine, Beteria, Library, Erudin, enchantment, enchanted, already, further, final · trade, question • SummonItem Gleaming Coin of Tash #10792 • Faction Temple Of Sol Ro #5029 10 • Faction Shadowed Men #416 -10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04148

**Molon T-Plth** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Molon_T-Plth.lua)

NPC candidates 42039, 42097

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Molon_T-Plth.lua#L6) What's, Maiden's, Fancy, downstairs, real · question |

## I04149

**Nallar Q-Tentu** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua)

NPC candidates 42058

**Inputs** · hail / denouncer ixtaz sent me / here for the ritual \| blue flame / flayed / vengeance / summon / yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L7) Lower, Say, Heed, secrets, warning, curses, loudly, repeat · warning · variable |
| event\_say · 8 | e.message:findi("denouncer ixtaz sent me") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L9) inaudible, librarian, speaking, stiffens, already · request, question |
| event\_say · 10 | e.message:findi("here for the ritual") or e.message:findi("blue flame") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L11) \[flayed\] · Ritual, Blue, Flame, Father, adamantium, expression, confusion, influence, librarian · conflict, question |
| event\_say · 12 | e.message:findi("flayed") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L13) \[vengeance\] · Denouncer, Flaying, perpetrator, ancestors, vengeance, allowing, instance |
| event\_say · 14 | e.message:findi("vengeance") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L15) \[summon\] · Vengeance, Since, Ironically, Blue, Flame, House, possible, recorded, doorway, usually, wrought · warning |
| event\_say · 16 | e.message:findi("summon") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L17) Denouncer, House, questions, negative, vengeful, victim's, emerge · conflict, question |
| event\_say · 18 | e.message:findi("yes") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L19) Fortunately, House, Hand, translation, questions, vengeance, wouldn't, ability · request, directions, gratitude |
| event\_trade · 25 | Scroll of Flayed Goblin Skin #18401 + Star Ruby #10032 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nallar_Q-Tentu.lua#L26) Hmmm, Unlucky, House, Houses, Everliving, Mayong, Teir, Dal, Try, interjections, examination, magnifying, successful, attacking · directions • SummonItem Scroll of Flayed Goblin Skin #18401 • AddEXP 53110 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04150

**Nezzka Tolax** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nezzka_Tolax.lua)

NPC candidates 42066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tattered Note #18757 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Nezzka_Tolax.lua#L8) Hmmm, There's, tougher, turning, better, you'd, hope · question • SummonItem Black Training Tunic\* #13586 • AddEXP 100 • Faction The Dead #239 100 • Faction Queen Cristanos Thex #303 15 • Faction King Naythox Thex #278 -15 • Faction Keepers of the Art #275 -15 • Faction Eldritch Collective #245 -15 • Faction Primordial Malice #1522 -200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04151

**Noxhil V-Sek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua)

NPC candidates 42041

**Inputs** · hail / menial tasks / innoruuk / scroll of g'han / collecting beetle eyes \| collecting fire beetle eyes / courier duties / other components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L8) \[menial tasks\] · Dead, Still, performed, inducted, echelon, lineage, member · greeting · variable |
| event\_say · 9 | e.message:findi("menial tasks") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L10) \[collecting beetle eyes / courier duties\] · collecting, courier, beetle, duties, avoid |
| event\_say · 11 | e.message:findi("innoruuk") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L12) \[scroll of G'han\] · Prince, Hate, Innoruuk, Dead, Teir, Dal, Norrath, destruction, enveloped, glorious, servants, teir'dal |
| event\_say · 13>14 | e.message:findi("scroll of g'han") → player:GetFaction(NPC) \> 6 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L15) Dead, things, learn, serve, speak · directions |
| event\_say · 13>16 | e.message:findi("scroll of g'han") → otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L17) Innoruuk, Unfortunately, Koada, Dal, Felwithe, Indigo, Brotherhood, necromancer, koada'dal, attempts, directly, commune |
| event\_say · 19>20 | e.message:findi("collecting beetle eyes") or e.message:findi("collecting fire beetle eyes") → player:GetFaction(NPC) \<= 4 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L21) experiments, designed, further, require, beetle · request • SummonItem Empty Box #17930 |
| event\_say · 19>23 | e.message:findi("collecting beetle eyes") or e.message:findi("collecting fire beetle eyes") → otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L24) Dead, presence, strike, enter, dare, down · question |
| event\_say · 26>27 | e.message:findi("courier duties") → player:GetFaction(NPC) \<= 4 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L28) Periodically, Neriak, Presently, correspondence, designated, messages, required, retrieve · request • SummonItem Sealed List #18890 |
| event\_say · 26>30 | e.message:findi("courier duties") → otherwise | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L31) Dead, presence, strike, enter, dare, down · question |
| event\_say · 33>34 | e.message:findi("other components") → player:GetFaction(NPC) \<= 4 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L35) Kerra, Isle, Beetle, mammoth, filled, return, chest, quick · request • SummonItem Beetle Eye Chest #17934 |
| event\_say · 33>37 | e.message:findi("other components") → otherwise | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L38) Dead, presence, strike, enter, dare, down · question |
| event\_trade · 45 | Box of Beetle Eyes #13389 |  |
| event\_trade · 45>46 | Box of Beetle Eyes #13389 → player:GetFaction(NPC) \<= 4 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L47) \[other components\] · Fantastic, experiments, components, obtaining, believe, further · request • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • AddEXP 6400 • GiveCash 0, 16, 0, 0 • SummonItem pool Neriak Nectar #13021 \| Rotgrub Rye #13022 |
| event\_trade · 45>57 | Box of Beetle Eyes #13389 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L58) Dead, presence, strike, enter, dare, down · question • SummonItem Box of Beetle Eyes #13389 |
| event\_trade · 61 | Beetle Eye Chest #13395 + Mammoth Tusks #10124 |  |
| event\_trade · 61>62 | Beetle Eye Chest #13395 + Mammoth Tusks #10124 → player:GetFaction(NPC) \<= 4 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L63) Excellent, Dead, necromancer, assistance, expecting, combined, believe · directions • Faction The Dead #239 5 • Faction Queen Cristanos Thex #303 5 • Faction King Naythox Thex #278 -10 • Faction Keepers of the Art #275 -10 • Faction Eldritch Collective #245 -10 • Faction Primordial Malice #1522 -10 • AddEXP 17150 • SummonItem Spell: Engulfing Darkness #15355 |
| event\_trade · 61>72 | Beetle Eye Chest #13395 + Mammoth Tusks #10124 → otherwise | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Noxhil_V-Sek.lua#L73) Dead, presence, strike, enter, dare, down · question • SummonItem Beetle Eye Chest #13395 • SummonItem Mammoth Tusks #10124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04152

**Pazin Punox** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Pazin_Punox.lua)

NPC candidates 42073

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Pazin_Punox.lua#L7) Hall, Ebon, Mask, outsiders, business, nothing, welcome, rogue · greeting |
| event\_trade · 15 | fac \< 5 and Halfling Head #12148 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Pazin_Punox.lua#L16) Foolish, King, Naythox, Lil, Honeybugger, Halfling, territory, contract, exploits, garbage, killed · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04153

**Perrir Zexus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua)

NPC candidates 42081

**Inputs** · hail / hematite symbol of innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 14 | player:HasItem(18756) | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L15) Dark, Elf, Cleric, Perrir, Zexus, Read, True, inventory, address, looking, begin, power |
| event\_say · 22 | fac \> 5 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L23) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 24 | fac == 5 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L25) Although, building, service, trusted, temple, within |
| event\_say · 26 | e.message:findi("hail") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L27) \[hematite symbol of Innoruuk\] · Salutations, Lord, Innoruuk, Spires, initiates, devotion, hematite, required, actions · variable |
| event\_say · 28 | e.message:findi("hematite symbol of innoruuk") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L29) Lord, Innoruuk, Karana, insignificant, hospitable, restoring, halfling, initiate · request |
| innoruuk\_recommendation\_faction · - | — | Faction Priests of Innoruuk #340 100 \* multiplier |
| innoruuk\_recommendation\_faction · - | — | Faction King Naythox Thex #278 15 \* multiplier |
| innoruuk\_recommendation\_faction · - | — | Faction Priests of Marr #362 -35 \* multiplier |
| innoruuk\_recommendation\_faction · - | — | Faction Clerics of Tunare #226 -25 \* multiplier |
| innoruuk\_recommendation\_faction · - | — | Faction Priests of Life #341 -15 \* multiplier |
| innoruuk\_recommendation\_faction · - | — | Faction Primordial Malice #1522 -400 \* multiplier |
| event\_trade · 46 | Tattered Note #18756 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L47) Hate, Perrir, Zexus, High, Priest, Innoruuk, created, welcome, source, child, guild · greeting • SummonItem Crimson Training Tunic\* #13585 • AddEXP 100 • innoruuk\_recommendation\_faction innoruuk\_recommendation\_faction e |
| event\_trade · 52 | player:GetFaction(NPC) \<= 5 and Note of Recommendation #18148 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L53) Prove, Lord, Innoruuk, Leatherfoot, Raider, perception, abundance, different, requested, bringing · question · variable • innoruuk\_recommendation\_faction innoruuk\_recommendation\_faction e, 2 • AddEXP 100 |
| event\_trade · 57 | player:GetFaction(NPC) \<= 5 and Leatherfoot Raider Skullcap #13113 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L58) Fine, Spires, Innoruuk, reaping, rewards, work · variable • Faction Priests of Innoruuk #340 10 • Faction King Naythox Thex #278 1 • Faction Priests of Marr #362 -3 • Faction Clerics of Tunare #226 -2 • Faction Priests of Life #341 -1 • Faction Primordial Malice #1522 -40 • AddEXP 100 |
| event\_trade · 67 | player:GetFaction(NPC) \<= 5 and Woven Grass Amulet #14550 + Woven Grass Amulet #14550 + Woven Grass Amulet #14550 + Woven Grass Amulet #14550 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Perrir_Zexus.lua#L68) Initiate, Innoruuk, Wear, representation, importance, medallion, halfling, invested • SummonItem Initiate Symbol of Innoruuk #1369 • AddEXP 2000 • Faction King Naythox Thex #278 7 • Faction Priests of Innoruuk #340 50 • Faction Clerics of Tunare #226 -12 • Faction Priests of Life #341 -7 • Faction Priests of Marr #362 -17 • Faction Primordial Malice #1522 -200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04166

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/player.lua)

Empty file. No dialogue inferred.

## I04154

**Qrixat Du-voy** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Qrixat_Du-voy.lua)

Empty file. No dialogue inferred.

## I04155

**Sazan K-Jartan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Sazan_K-Jartan.lua)

Empty file. No dialogue inferred.

## I04156

**Selzar L-Crit** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Selzar_L-Crit.lua)

NPC candidates 42085

**Inputs** · hail / armor / other task / bow / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Selzar_L-Crit.lua#L9) \[armor\] · Another, House, Ebon, Mask, You've, King, Queen, First, operations, yourself, hopeful, support, thrones · question · variable |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Selzar_L-Crit.lua#L11) \[another task\] · Seek, Kanthu, Rekkor, House, Ebon, Mask, outfitted, parchment, m'rekkor, yourself, another · request, directions • SummonItem Note to Kanthuk #2416 |
| event\_say · 13 | e.message:findi("other task") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Selzar_L-Crit.lua#L14) \[weapon / bow\] · House, Ebon, Mask, Although, Rogue, construction, arrogance, position, training, advance · standing |
| event\_say · 15 | e.message:findi("bow") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Selzar_L-Crit.lua#L16) Halfling, Druids, Rivervale, Nektulos, Forest, Leatherfoot, Warriors, Innoruuks, Short, Bow, Black, Mamba, Skin, Lock · hunt |
| event\_say · 17 | e.message:findi("weapon") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Selzar_L-Crit.lua#L18) Beyond, Neriak, Nektulos, Forest, Halflings, Rivervale, Innoruuks, Slay, Large, Snake, Skin, Halfling, Fibula, Clavicle · request, hunt |
| event\_trade · 24 | Halfling Clavicle #19578 + Halfling Fibula #19577 + Large Snake Skin #13060 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Selzar_L-Crit.lua#L27) Carry, enemies, weapon, order, pride, slain • AddEXP 150 • SummonItem Scaled Bone Rapier #19608 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04157

**Talorial D-Estalian** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua)

NPC candidates 42020

**Inputs** · hail / worthy / tasks / gather some items / gloves / bracers / trousers / slippers / sleeves / skullcap / robe / final test / i am ready to be tested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L9) \[worthy\] · yourself, address, grounds, respect, welcome · greeting, standing, question |
| event\_say · 10 | e.message:findi("worthy") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L11) \[tasks\] · unfortunately, apprentice, gathering, halflings, complete |
| event\_say · 12 | e.message:findi("tasks") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L13) \[gather some items\] · necessary, resources, halfling, specific, fashion · request |
| event\_say · 14 | e.message:findi("gather some items") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L15) \[Gloves / Robe / Trousers / Sleeves / Skullcap / Bracers / slippers\] · Excellent, Old, Enchanted, Tailors, Kit, Necromancer, Simply, Gloves, Robe, Trousers, Sleeves, Skullcap, Bracers, components · request · variable • SummonItem Old Enchanted Box #17244 |
| event\_say · 17 | e.message:findi("gloves") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L18) Unholy, Silk, Gloves, 3, Halfling, Hides, 2, Snake, Eggs, Spiderling, Silks, Cask, Old, Enchanted · request • SummonItem Enchanted Gloves Pattern #22588 |
| event\_say · 20 | e.message:findi("bracers") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L21) Unholy, Silk, Bracer, 1, Halfling, Hide, Deathfist, Scouts, Scalp, 2, Snake, Eggs, Old, Enchanted · request • SummonItem Enchanted Bracer Pattern #22584 |
| event\_say · 23 | e.message:findi("trousers") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L24) Unholy, Silk, Trousers, 4, Halfling, Hides, 2, Bone, Chips, 3, Spiderling, Silks, 1, Raw · request • SummonItem Enchanted Trousers Pattern #22587 |
| event\_say · 26 | e.message:findi("slippers") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L27) Unholy, Silk, Gloves, 2, Halfling, Hides, Malachites, Old, Enchanted, Infused, interested, collected, approach, prepared · request • SummonItem Enchanted Slippers Pattern #22630 |
| event\_say · 29 | e.message:findi("sleeves") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L30) Unholy, Silk, Sleeves, 3, Halfling, Hides, 1, Fire, Beetle, Leg, 4, Bone, Chips, 2 · request • SummonItem Enchanted Sleeves Pattern #22586 |
| event\_say · 32 | e.message:findi("skullcap") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L33) Unholy, Silk, Skullcap, Gather, 1, Halfling, Hide, 2, Deathfist, Scouts, Scalp, Red, Wine, Infused · request, directions • SummonItem Enchanted Cap Pattern #22583 |
| event\_say · 35 | e.message:findi("robe") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L36) \[final test\] · Unholy, Silk, Gown, 4, Halfling, Hides, 1, Black, Wolf, Pelt, 2, Embalming, Dusts, Toe · request • SummonItem Enchanted Robe Pattern #22589 |
| event\_say · 38 | e.message:findi("final test") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L39) Necromancy, determination, knowledgable, complete, content, require · question |
| event\_say · 40 | e.message:findi("i am ready to be tested") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Talorial_D-Estalian.lua#L41) Necromancy, Writ, Fallen, 4, Seek, Ultricle, construct, excellent, searched, ancient, believe · request, directions • SummonItem Ancient Book Binding #17243 |

## I04158

**Tani N-Mar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua)

NPC candidates 42000

**Inputs** · hail / i am new to the hall \| new to the Hall / i am ready to venture to freeport \| ready to venture to Freeport / book of souls / note / pickpocket

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L10) \[new to the Hall\] · Hall, Ebon, Mask, intended, stranger, another, member, warned · greeting • [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L11) \[pickpocket\] · Neriak, pickpocket, attention, guildhall, parchment, measured · warning |
| event\_say · 12 | e.message:findi("i am new to the hall") or e.message:findi("new to the Hall") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L13) \[ready to venture to Freeport\] · Freeport, acquaintance, prepared, cunning, venture, ready · question |
| event\_say · 14 | e.message:findi("i am ready to venture to freeport") or e.message:findi("ready to venture to Freeport") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L15) \[sent by TanI\] · Freeport, Seek, Giz, Dinree, practicing, contact, mission, usually, shores · directions |
| event\_say · 16 | e.message:findi("book of souls") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L17) Book, Souls, Innoruuk, Maestro, Rancor, non-detection, practitioner, experienced, translation, chronicles · request, question |
| event\_say · 18 | e.message:findi("note") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L19) Stanos, You're, Hanns, practice, getting, scamper, scratch, decide · question |
| event\_say · 20 | e.message:findi("pickpocket") | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L21) attention, guildhall, heartbeat, parchment, beneath • SummonItem Stained Parchment Bottom #28011 |
| event\_trade · 28 | player:GetFaction(NPC) \<= 4 and Human Head #13892 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tani_N-Mar.lua#L29) Most, Remember, Neriak, countless, robberies, faithful, training, yourself · request, gratitude • AddEXP 5000 • GiveCash 0, 8, 0, 0 • Faction Ebon Mask #244 5 • Faction Guards of Qeynos #262 -5 • Faction Wolves of the North #320 -5 • Faction Guardians of the Vale #263 -5 • Faction Carson McCabe #329 -5 • SummonItem Cinctured Whip #5066 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04159

**Torxal Smalane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua)

NPC candidates 42116

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Torxal_Smalane.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04160

**Tralon Din-a** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Tralon_Din-a.lua)

Empty file. No dialogue inferred.

## I04161

**Ulazia W\`Selo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua)

NPC candidates 42080

**Inputs** · hail / healing / curing of disease / curing of poison / innoruuk / heretics / teir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| cast\_divine\_duty\_spell · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L9) Unnngh, Praise, Innoruuk, failing, breath, body, cast, foes |
| cast\_divine\_duty\_spell · - | — | CastSpell spell\_id, player.ID |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L15) \[Healing / Curing of disease / Curing of poison\] · Spires, Innoruuk, Words, Healing, Curing, Master, Zexus, commands, destiny, disease, welcome, divine · directions, greeting, question |
| event\_say · 16 | e.message:findi("healing") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L17) Spires, Innoruuk, 10, corridors, sacrifice, donation, drifting, binding · trade |
| event\_say · 18 | e.message:findi("curing of disease") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L19) Whatever, First, 6, Innoruuk, acquired, donate, easily, follow, malady · trade |
| event\_say · 20 | e.message:findi("curing of poison") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L21) 8, substance, donation, required, coins, heart · trade, question |
| event\_say · 22 | e.message:findi("innoruuk") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L23) \[heretics\] · Prince, Hate, Teir, Dal, heretics, teir'dal, higher, homage, surely · trade, conflict |
| event\_say · 24 | e.message:findi("heretics") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L25) Speak, Teir, Dal, Heretics, Innoruuk, Master, Kerton, Spires, teir'dal, follow, seeing, down |
| event\_say · 26 | e.message:findi("teir") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulazia_W%2560Selo.lua#L27) Teir, Dal, Koada, Feir, koada'dal, neglected, feir'dal, language, superior |
| event\_trade · 33 | priests\_of\_innoruuk\_liked(e) and gold 10 | cast\_divine\_duty\_spell cast\_divine\_duty\_spell e, 17 |
| event\_trade · 35 | priests\_of\_innoruuk\_liked(e) and gold 8 | cast\_divine\_duty\_spell cast\_divine\_duty\_spell e, 203 |
| event\_trade · 37 | priests\_of\_innoruuk\_liked(e) and gold 6 | cast\_divine\_duty\_spell cast\_divine\_duty\_spell e, 213 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04162

**Ulraz S-Lon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulraz_S-Lon.lua)

NPC candidates 42064

**Inputs** · hail / ultricle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulraz_S-Lon.lua#L6) Shadowknight, Lodge, Dead, displeasure, pathetic, training, maggot, useful |
| event\_say · 7 | e.message:findi("ultricle") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulraz_S-Lon.lua#L8) Nektulos, Forest, Lavastorm, Mountains, Ultricle, Teir, Dal, Undead, boundaries, displaying, teir'dal, freshly, barren · gratitude, conflict |
| event\_trade · 13 | Tattered Note #18757 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Ulraz_S-Lon.lua#L14) thanks · gratitude • SummonItem Black Training Tunic\* #13586 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04163

**Verina Tomb** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Verina_Tomb.lua)

NPC candidates 42112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Verina_Tomb.lua#L5) Hatred, Universal, Truth |

## I04164

**Xantis Ixtax** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Xantis_Ixtax.lua)

NPC candidates 42060

**Inputs** · hail / ring of the dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Xantis_Ixtax.lua#L7) \[Ring of the Dead\] · Feel, Dead, Ring, necromancers, disciple, enchant, inspect, serve · greeting · variable |
| event\_say · 8 | e.message:findi("ring of the dead") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Xantis_Ixtax.lua#L9) Dead, enchantment, believe, drained, enchant, members · trade |
| event\_trade · 15 | Ring of the Dead #13394 + gold 10 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Xantis_Ixtax.lua#L16) enchanted, disciple, ring • SummonItem Ring of the Dead #13394 · 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04165

**Xon Quexill** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Xon_Quexill.lua)

NPC candidates 42063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tattered Note #18758 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakc/Xon_Quexill.lua#L8) You'd, experienced, platinum, yourself, another, fortune · request, trade • SummonItem Dark Stained Training Robe\* #13587 • AddEXP 100 • Faction The Dead #239 100 • Faction Queen Cristanos Thex #303 15 • Faction King Naythox Thex #278 -15 • Faction Keepers of the Art #275 -15 • Faction Eldritch Collective #245 -15 • Faction Primordial Malice #1522 -200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


# Northern Felwithe · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Arrias Arcanum](#i01762) · [Artisan Elistar Vorann](#i01763) · [Challice](#i01764) · [Chenori Berinal](#i01765) · [Elia the Pure](#i01766) · [Exterminator Valern](#i01767) · [Galrun Starforge](#i01761) · [General Jyleel](#i01768) · [Guard Settine](#i01769) · [Inkeeper Freegraze](#i01770) · [Larroniae Huial](#i01771) · [Lieutenant Rosaed](#i01772) · [Lord Nethryn](#i01773) · [Merchant Irontree](#i01774) · [Merchant Nora](#i01775) · [Opal Leganyn](#i01776) · [player](#i01786) · [Seria Woodwind](#i01777) · [Soulbinder Elendalira](#i01778) · [Tacar Tissleplay](#i01779) · [Tanalin Silverkale](#i01780) · [Terren Starwatcher](#i01781) · [Tolkar Parlone](#i01782) · [Tolon Nurbyte](#i01783) · [Tynkale](#i01784) · [Yeolarn Bronzeleaf](#i01785)

## I01762

**Arrias Arcanum** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Arrias_Arcanum.lua)

NPC candidates 61027

**Inputs** · hail / trouble

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Arrias_Arcanum.lua#L7) \[troubles\] · burdened, troubles, another, faith, sorry · directions |
| event\_say · 8 | e.message:findi("trouble") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Arrias_Arcanum.lua#L9) Ariam, Until, remaining, comfort, hopeful, missing, paladin · directions |
| event\_trade · 16 | Arrialla's Expended Token #31493 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Arrias_Arcanum.lua#L17) Ariam, celebration, troubling, believes, continue, daughter • SummonItem Arrialla's Token #31495 • Faction Anti-mage #5001 3 • Faction Clerics of Tunare #226 3 • Faction King Tearis Thex #279 3 • AddEXP 300 • GiveCash 0, 5, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01763

**Artisan Elistar Vorann** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Artisan_Elistar_Vorann.lua)

**Inputs** · hail / Felwithe / designs / interested / symbols

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Artisan_Elistar_Vorann.lua#L11) \[Felwithe\] · Artisan, Elistar, Vorann, Felwithe, travels, welcome, city, fair, says · greeting · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("Felwithe") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Artisan_Elistar_Vorann.lua#L13) \[designs\] · Artisan, Elistar, Vorann, While, Kaladim, advancement, preparation, alliance, artisans, meantime · standing |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("designs") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Artisan_Elistar_Vorann.lua#L15) \[interested / symbols\] · Artisan, Elistar, Vorann, beneficial, discovered, interested, protection, difficult · question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("interested") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Artisan_Elistar_Vorann.lua#L17) Artisan, Elistar, Vorann, Estate, Unrest, Crushbone, complete, darkbone, pattern, rotting, battle · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("symbols") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Artisan_Elistar_Vorann.lua#L19) Artisan, Elistar, Vorann, Though, During, capabilities, consistency, impressions, inspiration, impression · request, directions |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Artisan_Elistar_Vorann.lua#L23) Artisan, Elistar, Vorann, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
| event\_task\_accepted · 82 | e.task\_id == 5784 or e.task\_id == 5785 or e.task\_id == 5786 | SummonItem Blessed Impression Book #34997 |
| event\_task\_accepted · 84 | e.task\_id == 5787 or e.task\_id == 5788 or e.task\_id == 5789 | SummonItem Revered Impression Book #34998 |
| event\_task\_accepted · 86 | e.task\_id == 5790 | SummonItem Sacred Impression Book #34999 |
| event\_task\_accepted · 88 | e.task\_id == 5791 | SummonItem Eminent Impression Book #35000 |
| event\_task\_accepted · 91 | e.task\_id == 5792 | SummonItem Exalted Impression Book #35017 |
| event\_task\_accepted · 93 | e.task\_id == 5793 | SummonItem Sublime Impression Book #35018 |
| event\_task\_accepted · 95 | e.task\_id == 6955 | SummonItem ? #88388 |
| event\_task\_accepted · 97 | e.task\_id == 7070 | SummonItem Illustrious Impression Book #17835 |
| event\_task\_accepted · 99 | e.task\_id == 7071 | SummonItem ? #54449 |
| event\_task\_accepted · 101 | e.task\_id == 7078 | SummonItem ? #55727 |
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of High Elven Culture #38418 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of High Elven Culture #38419 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of High Elven Culture #38420 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of High Elven Culture #38421 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of High Elven Culture #35743 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of High Elven Culture #35744 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49961 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123413 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112547 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134596 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01764

**Challice** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Challice.lua)

NPC candidates 61012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Challice.lua#L4) Remove, powerful, presence, yourself, husband, noble · question |
| event\_trade · 11 | Arantir's Ring #14334 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Challice.lua#L12) Arantir, intelligence, mysteriously, everything, understand, anything · request, conflict, question • Faction Truespirit #404 10 • AddEXP 100000 • SummonItem Arantir's Ring #14335 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01765

**Chenori Berinal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Chenori_Berinal.lua)

Empty file. No dialogue inferred.

## I01766

**Elia the Pure** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Elia_the_Pure.lua)

NPC candidates 61013

**Inputs** · hail / task / purity

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Elia_the_Pure.lua#L6) assistance, require, friend, return, tasks · request, greeting |
| event\_say · 7 | e.message:findi("task") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Elia_the_Pure.lua#L8) Spells, luminescence, transcribing, brightest, scrolls, easier · directions |
| event\_say · 9 | e.message:findi("purity") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Elia_the_Pure.lua#L10) Cleansing, Often, Merely, cleanse, examine, temple, thing, evil |
| event\_trade · 17 | Tainted Darksteel Shield #29002 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Elia_the_Pure.lua#L18) exhausted, existence, honored, squints, twisted • SummonItem Gleaming Crested Shield #29005 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01767

**Exterminator Valern** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Exterminator_Valern.lua)

NPC candidates 61014

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Exterminator_Valern.lua#L7) Nice, disgusting, infested, whiskers, collect, killing · request, hunt, gratitude, greeting, question |
| event\_trade · 13 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Exterminator_Valern.lua#L14) promised, coins, nice, wish • Faction Merchants of Felwithe #325 5 • Faction Anti-mage #5001 5 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01761

**Galrun Starforge** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua)

NPC candidates 61089

**Inputs** · hail / occurrences / explained / valdoon \| paladin\_epic\_mmcc \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L8) Asylum, Invoked, Stone |
| event\_say · 17>18 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L19) \[odd occurrences\] · Felwithe, occurrences, yourself, paladin, glad, late · greeting · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L19) occurrences |
| event\_say · 17>20 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("occurrences") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L21) \[explained\] · Nora, Shop, Holos, Felwithe, Vampire, Lord, Tynkale, explained, cleric's, returned, believe, decided · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L21) explained |
| event\_say · 17>22 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("explained") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L23) Vampire, Lord, Tynkale, Felwithe, Faydwer, investigate, occurrences, throughout, continent, sightings · request, directions · variable • SummonItem ? #69975 |
| event\_say · 17>25>28 | qglobals\["paladin\_epic"\] == "9" → qglobals\["paladin\_epic\_mmcc"\] == "1" and e.message:findi("valdoon") → not is\_gm and player.RaidMemberCountInZone \< paladin\_minimum\_players | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L29) people, begin, sorry · variable |
| event\_say · 17>25>30 | qglobals\["paladin\_epic"\] == "9" → qglobals\["paladin\_epic\_mmcc"\] == "1" and e.message:findi("valdoon") → otherwise | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L31) Cleanse, Mistmoore, Catacombs, Vampire, Valdoon, Kel, Novar, Lord, Tynkale, infestation, continent, residents, finished, invasion · request · variable |
| event\_trade · 42 | qglobals\["paladin\_epic"\] == "9" and ? #69976 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L43) \[ready to fight Valdoon\] · Vampires, Faydwer, Orcs, Kelethin, Teir, Dal, Lesser, Faydark, Felwithe, Kaladim, Valdoon, Kel, Novar, Gather · request, conflict · variable • [L43 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L43) Valdoon, fight, ready • set\_global "paladin\_epic\_mmcc", "1", 5, "F" |
| event\_trade · 46 | ? #69981 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/%2523Galrun_Starforge.lua#L47) Amazing, Mistmoore, Catacombs, Vampire, Valdoon, Kel, Novar, Lord, Tynkale, everything, potential, cleansed, defeated, impeding · request, conflict · variable • SummonItem ? #69956 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01768

**General Jyleel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua)

NPC candidates 61026

**Inputs** · hail / follow Tunar / enlightenment / assist the defenders / crushbone runners / faithful paladin of this court

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| say\_low\_faction · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L11) Koada, Vie, dedication, koada'vie, entrust, matters, prove |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L16) \[follow Tunare  /  seek my enlightenment seek your enlightenment\] · Stand, General, Jyleel, Koada, Vie, Felwithe, Tunare, Mother, enlightenment, attention, defenders, koada'vie, follow · directions, question · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L16) Tunare, follow • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L16) enlightenment, seek · directions |
| event\_say · 17 | e.message:findi("follow Tunar") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L18) \[assist the defenders\] · conflicts, defenders, business, assist, attend · question |
| event\_say · 19 | e.message:findi("enlightenment") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L20) Koada, Dal, upstanding, koada'dal, welcome, within, walls · directions, greeting |
| event\_say · 21 | e.message:findi("assist the defenders") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L22) \[Crushbone runners\] · Seek, Crushbone, Faydarks, Felwithe, illegible, careful, oracles, problem, runners · directions, warning · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L22) Crushbone, runners |
| event\_say · 23 | e.message:findi("crushbone runners") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L24) Crushbone, Ocean, Tears, Antonica, Butcherblock, messages, pathways, running, sending, spotted · request, hunt, directions |
| event\_say · 25 | e.message:findi("faithful paladin of this court") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L26) Ambassor, Next, Teir, Dal, 3, falchion, lifeless, supplies, command, dropped · request, directions |
| event\_trade · 32 | not has\_jyleel\_faction(e) | say\_low\_faction say\_low\_faction e |
| event\_trade · 34 | Illegible Scroll #13225 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L35) Koada, Vie, Anytime, koada'vie, remember, battle, oracle, return · request, directions, gratitude • SummonItem pool Iron Ration #13005 \| Large Lantern #13004 \| Mead #13008 \| Lockpicks #13010 • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5001 3 • AddEXP 500 • GiveCash 1, 2, 0, 0 |
| event\_trade · 43 | Runner Pouch #13226 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L44) Crushbone, Felwithe, succeeded, grateful, stopping, people, reward · request, gratitude • SummonItem pool Bandages #13009 \| Iron Ration #13005 \| Ration #13007 \| Water Flask #13006 • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5001 7 • AddEXP 500 • GiveCash 6, 7, 1, 0 |
| event\_trade · 52 | Sealed Letter #18840 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L53) \[faithful paladin of this court\] · Teir, Dal, advances, faithful, teir'dal, yourself, paladin · question · variable • [L53 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L53) faithful, paladin, court • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5001 3 • AddEXP 500 • GiveCash 6, 7, 1, 0 |
| event\_trade · 60 | Large Locked Crate #12330 + Blue Orc Head #12329 + Black Heart #13227 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/General_Jyleel.lua#L61) Koada, Vie, Felwithe, honorable, alliance, defender, falchion, present · greeting • SummonItem Falchion of the Koada'Vie #5379 • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5001 3 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01769

**Guard Settine** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Guard_Settine.lua)

NPC candidates 61004, 61086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Ragged Cloth Note #18901 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Guard_Settine.lua#L6) guess · request • AddEXP 100 • SummonItem Silver Amber Ring #14640 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01770

**Inkeeper Freegraze** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Inkeeper_Freegraze.lua)

NPC candidates 61050

**Inputs** · tolon nurbyte

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("tolon nurbyte") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Inkeeper_Freegraze.lua#L3) Mister, Tolon, Nurbyte, Felwithe, inquiring, mischief, kingdom, little, second · question • unique\_spawn Tolon\_Nurbyte · 61095, 0, 0, -343, 155, 17, 16 |

## I01771

**Larroniae Huial** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua)

NPC candidates 61070

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Larroniae_Huial.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01772

**Lieutenant Rosaed** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lieutenant_Rosaed.lua)

NPC candidates 61085, 61035

**Inputs** · hail / what defender of felwithe / am a defender of felwithe / frightening development

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lieutenant_Rosaed.lua#L3) \[defender of Felwithe\] · Koada, Vie, Felwithe, koada'vie, defender, leave, area · standing, question |
| event\_say · 4 | e.message:findi("what defender of felwithe") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lieutenant_Rosaed.lua#L5) Felwithe, Defenders, paladins, charged, defense, called |
| event\_say · 6 | e.message:findi("am a defender of felwithe") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lieutenant_Rosaed.lua#L7) \[frightening development\] · Hmmph, development, frightening, little, guard, short |
| event\_say · 8 | e.message:findi("frightening development") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lieutenant_Rosaed.lua#L9) Felwithe, Princess, Lenya, Thex, Lord, Tynkale, Tolon, Nurbyte, disappearance, beautiful, reported, answers, looking · directions |

## I01773

**Lord Nethryn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua)

NPC candidates 61066

**Inputs** · hail / am well / to pry / you that I seek / council / activities / souls / last / threat / task and glory / accepted / travel / realm / serve / coin \| heroes and servants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L3) \[you are well\] · sincere, manner, regal, smile, trust · greeting, standing, question · variable |
| event\_say · 4 | e.message:findi("am well") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L5) \[to pry / travel / me\] · Excellent, However, Tunare, pleasant, pleasure, company, curious, indeed · directions, question |
| event\_say · 6 | e.message:findi("to pry") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L7) Tunare's, apologize, rewarding, travels, offend, grace · variable |
| event\_say · 8 | e.message:findi("you that I seek") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L9) \[this realm / my post\] · Tunare, guidance, lighting, surprise, answers, however · directions, standing, question |
| event\_say · 10 | e.message:findi("council") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L11) \[activities / Lord Mistmoore / disease\] · Earth, Mother, Lord, Mistmoore, activities, infected, council, disease, meaning |
| event\_say · 12 | e.message:findi("activities") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L13) \[souls\] · Vampire, Lord, Mayong, Mistmoore, Faydwer, Lord's, Lycanthropy, neighboring, unfortunate, eliminated, tyrannical, continent |
| event\_say · 14 | e.message:findi("souls") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L15) \[last\] · Far, Tunare, inhabitants, ascension, condemned, continues, spreading |
| event\_say · 16 | e.message:findi("last") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L17) \[threat\] · Khasra, Forever, ignorance, decision, pleading, youngest, council |
| event\_say · 18 | e.message:findi("threat") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L19) \[task and glory\] · Khasra, Lord's, Mistmoore, Tunare, threatened, creations, eternally, monstrous, daughter · directions |
| event\_say · 20 | e.message:findi("task and glory") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L21) \[accepting\] · Earth, Mother, recognition, accepting, harbinger, returning, charged · gratitude |
| event\_say · 22 | e.message:findi("accepted") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L23) \[coin / heroes and servants\] · recognition, recently, returned, servants, accept · request, trade, standing |
| event\_say · 24 | e.message:findi("travel") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L25) Indeed, Tunare's, reminiscence, consequence, adventure, remember, traveler · question |
| event\_say · 26 | e.message:findi("realm") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L27) \[serve\] · Lord, Nethryn, Arbitrator, Tunare, Realm, Heroes, resided, servant, called, devout, mortal |
| event\_say · 28 | e.message:findi("serve") | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L29) \[his majesty's / council / what needed to be done\] · Several, High, Priest, Tunare, Fier, Dal, Koada, centuries, koada'dal, majesty's, dreadful, fier'dal |
| event\_say · 30 | e.message:findi("coin") or e.message:findi("heroes and servants") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Lord_Nethryn.lua#L31) Even, Honor, Insight, Gallantry, Tranquility, Faith, contains, specific, crafted, essence, artist |

## I01774

**Merchant Irontree** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Merchant_Irontree.lua)

NPC candidates 61057

**Inputs** · hail / mithril plate / woodlanders shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Merchant_Irontree.lua#L3) \[mithril plate / woodlanders shields\] · Mothers, woodlanders, craftsman, creator, forests, mithril · variable |
| event\_say · 4 | e.message:findi("mithril plate") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Merchant_Irontree.lua#L5) Mithril, Koada, Dal, Forge, Mother, Plate, Mold, Moonlight, Temper, Elven, Smithy, Hammer, Chain, Jointing |
| event\_say · 6 | e.message:findi("woodlanders shield") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Merchant_Irontree.lua#L7) Woodlanders, Koada, Dal, Forge, Kite, Shield, Mold, Sheets, Mithril, Elven, Smithy, Hammer, Moonlight, Temper |

## I01775

**Merchant Nora** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Merchant_Nora.lua)

NPC candidates 61034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Grocery List #20458 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Merchant_Nora.lua#L8) Farios, groceries, usually, chokes, errand, hardly · request, trade • SummonItem Bag of Provisions #20459 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01776

**Opal Leganyn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Opal_Leganyn.lua)

NPC candidates 61048

**Inputs** · koada dal falchion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("koada dal falchion") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Opal_Leganyn.lua#L3) Koada, Dal, Falchions, Forge, Mold, Mother, specialized, koada'dal, moonlight, creation, faithful |

## I01786

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/player.lua#L7) Larroniae, Huial, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I01777

**Seria Woodwind** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua)

NPC candidates 61015

**Inputs** · hail / become a member / enemies / suit of armor / felwithe defender gauntlets / felwithe defender boots / felwithe defender bracer / felwithe defender helm / felwithe defender greaves / felwithe defender vambraces / felwithe defender breastplate / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L7) \[wish to become a member\] · Seria, Woodwind, Royal, Order, Koada, Vie, Felwithe, Dal, Tunare's, defenders, koada'dal, koada'vie, learning, paladin · greeting, question |
| event\_say · 5>8 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("become a member") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L9) \[suit of armor / enemies\] · Felwithe, Norrath, Every, Koada, Vie, protecting, themselves, koada'vie, citizens, defender |
| event\_say · 5>10 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("enemies") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L11) Norrath, Koada, Dal, Crushbone, Clan, Orcs, North, Fier, Faydarks, Arboreans, Despite, Teir, Innoruuk, destructive · directions |
| event\_say · 5>12 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("suit of armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L13) \[further instruction / Felwithe Defender Gauntlets / Felwithe Defender Boots / Felwithe Defender Bracer / Felwithe Defender Helm / Felwithe Defender Greaves / Felwithe Defender Vambraces / Felwithe Defender Breastplate\] · Mail, Assembly, Kit, Felwithe, Defender's, Armor, Defender, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate · request, question • SummonItem Mail Assembly Kit #17124 |
| event\_say · 5>15 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("felwithe defender gauntlets") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L16) Water, Flask, Gauntlet, Mold, Crude, Bronze, Gauntlets, Large, Sylvan, Bat, Fur, Giant, Wasp, Worker • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 5>18 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("felwithe defender boots") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L19) Water, Flask, Boot, Mold, Crude, Bronze, Boots, Large, Sylvan, Bat, Fur, Giant, Wasp, Worker • SummonItem Crude Boot Mold #19634 |
| event\_say · 5>21 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("felwithe defender bracer") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L22) Water, Flask, Crude, Bracer, Mold, Bronze, Large, Sylvan, Bat, Fur, Giant, Wasp, Drone, Sternite • SummonItem Crude Bracer Mold #19632 |
| event\_say · 5>24 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("felwithe defender helm") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L25) Water, Flask, Crude, Helm, Mold, Bronze, Large, Sylvan, Bat, Fur, Giant, Wasp, Worker, Tergite • SummonItem Crude Helm Mold #19631 |
| event\_say · 5>27 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("felwithe defender greaves") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L28) Water, Flask, Crude, Greaves, Mold, Bronze, Giant, Sylvan, Bat, Furs, Wasp, Warrior, Sternites, Mail • SummonItem Crude Greaves Mold #19636 |
| event\_say · 5>30 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("felwithe defender vambraces") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L31) Water, Flask, Crude, Vambrace, Bronze, Vambraces, Giant, Sylvan, Bat, Fur, Wasp, Warrior, Tergites, Mail • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 5>33 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("felwithe defender breastplate") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L34) Water, Flask, Crude, Breastplate, Mold, Bronze, Giant, Sylvan, Bat, Fur, Wasp, Warrior, Thorax, Mail • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 5>36 | player:Class()== "Paladin" and (player.RaceName == "High Elf" or player.RaceName == "Half Elf") → e.message:findi("further instruction") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L37) Keepers, Art, Teir, Dal, Ebon, Mask, Faydarks, Clan, Crushbone, Relgle, Centurion, Koada, communicating, intelligence · request, hunt, directions |
| event\_say · 39>40 | otherwise → e.message:findi("hail") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L41) Seria, Woodwind, Royal, Order, Koada, Vie, Felwithe, Dal, Tunare's, defenders, koada'dal, koada'vie, learning, paladin · greeting |
| event\_trade · 48 | Centurion Relgle's Head #20288 + Head of an Ebon Mask Spy #20289 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L49) King, Tearis, Thex, Royal, Order, Koada, Vie, Dull, Felwithe, Defenders, Sword, Sharp, Pristine, Forest · request • SummonItem Dull Felwithe Defenders Sword #20295 |
| event\_trade · 52 | Sharp Felwithe Defenders Sword #20299 + Pristine Forest Drakeling Scales #20271 + Arborean Amber #20274 | [L53 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L53) luminescent, drakeling, substance, arborean, fashions • [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Seria_Woodwind.lua#L54) Koada, Vie, koada'vie, defender, service, weapon, serve • SummonItem Felwithe Defenders Falchion #20329 • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 9 • Faction Anti-mage #5001 5001 • AddEXP 75000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01778

**Soulbinder Elendalira** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Soulbinder_Elendalira.lua)

NPC candidates 61067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01779

**Tacar Tissleplay** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tacar_Tissleplay.lua)

NPC candidates 61069

**Inputs** · hail / mail / interested / deliver to kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tacar_Tissleplay.lua#L6) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 7 | e.message:findi("mail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tacar_Tissleplay.lua#L8) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 9 | e.message:findi("interested") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tacar_Tissleplay.lua#L10) \[deliver / Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 11 | e.message:findi("deliver to kelethin") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tacar_Tissleplay.lua#L12) Jakum, Webdancer, Kelethin, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Kelethin) #18161 |

## I01780

**Tanalin Silverkale** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tanalin_Silverkale.lua)

NPC candidates 61033

**Inputs** · hail / mithril ore / mithril chainmail / enchanted mithril

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tanalin_Silverkale.lua#L3) \[mithril ore / mithril chainmail\] · Tanalin, Silverkale, chainmail, craftsman, provider, mithril, finest · variable |
| event\_say · 4 | e.message:findi("mithril ore") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tanalin_Silverkale.lua#L5) Mithril, Koada, Dal, Norrath, Forge, Morning, Dew, Water, Folded, Sheets, Elven, Smithy, Hammers, Hammer · trade |
| event\_say · 6 | e.message:findi("mithril chainmail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tanalin_Silverkale.lua#L7) \[enchanted mithril\] · Mithril, Chainmail, Chain, Koada, Dal, Forge, Elven, Smithy, Hammer, Pattern, Silk, Swatch, Moonlight, Temper |
| event\_say · 8 | e.message:findi("enchanted mithril") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tanalin_Silverkale.lua#L9) Enchanted, Felwithe, Koada, Dal, Forge, invaluable, chainmail, koada'dal, mystical, standard |

## I01781

**Terren Starwatcher** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua)

NPC candidates 61017

**Inputs** · hail / further guidance / guidance / creatures / suit of armor / gauntlets / boots / bracer / helm / greaves / vambraces / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L6) \[guidance\] · Temple, Tunare, Cleric, guidance, seeking, welcome, elders, friend · request, greeting, question |
| event\_say · 7 | e.message:findi("further guidance") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L8) Crushbone, Clan, Orcs, Koada, Dal, Recently, Fier, Kelethin, Gurleg, Bribgok, adversaries, despicable, possession, assaulted · request, directions |
| event\_say · 9 | e.message:findi("guidance") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L10) \[creatures / suit of armor\] · Tunare, Koada, Dal, Clerics, Felwithe, Paladins, Keepers, Art, Every, Felwithes, themselves, acquiring, creatures, spiritual · directions |
| event\_say · 11 | e.message:findi("creatures") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L12) Norrath, Even, Faydarks, Koada, Dal, Clan, Crushbone, communities, mischievous, arboreans, centuries, creatures · directions |
| event\_say · 13 | e.message:findi("suit of armor") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L14) \[further guidance / Sylvan Initiate Gauntlets / Sylvan Initiate Boots / Sylvan Initiate Bracer / Sylvan Initiate Helm / Sylvan Initiate Greaves / Sylvan Initiate Vambraces / Sylvan Initiate Breastplate\] · Mail, Assembly, Kit, Sylvan, Initiate, Armor, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, according · request, question • SummonItem Mail Assembly Kit #17124 |
| event\_say · 16 | e.message:findi("gauntlets") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L17) Water, Flask, Gauntlet, Mold, Crude, Bronze, Gauntlets, Large, Sylvan, Bat, Fur, Arborean, Sprout, Twigs • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 19 | e.message:findi("boots") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L20) Water, Flask, Boot, Mold, Crude, Bronze, Boots, Large, Sylvan, Bat, Fur, Arborean, Sprout, Roots • SummonItem Crude Boot Mold #19634 |
| event\_say · 22 | e.message:findi("bracer") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L23) Water, Flask, Crude, Bracer, Mold, Bronze, Large, Sylvan, Bat, Fur, Arborean, Sprout, Bark, Mail • SummonItem Crude Bracer Mold #19632 |
| event\_say · 25 | e.message:findi("helm") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L26) Water, Flask, Crude, Helm, Mold, Bronze, Large, Sylvan, Bat, Fur, Arborean, Sapling, Bark, Mail • SummonItem Crude Helm Mold #19631 |
| event\_say · 28 | e.message:findi("greaves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L29) Water, Flask, Crude, Greaves, Mold, Bronze, Giant, Sylvan, Bat, Furs, Arborean, Sapling, Barks, Mail • SummonItem Crude Greaves Mold #19636 |
| event\_say · 31 | e.message:findi("vambraces") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L32) Water, Flask, Crude, Vambrace, Mold, Bronze, Vambraces, Giant, Sylvan, Bat, Fur, Arborean, Sapling, Barks • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 34 | e.message:findi("breastplate") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L35) Water, Flask, Crude, Breastplate, Mold, Bronze, Giant, Sylvan, Bat, Fur, Mature, Arborean, Barks, Mail • SummonItem Crude Breastplate Mold #19637 |
| event\_trade · 43 | Silver Leafed Emerald Amulet #20280 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L44) King, Tearis, Thex, Rusty, Sylvan, Morning, Star, Refined, Pristine, Drakeling, Scales, Arborean, Amber, sharpening · request • SummonItem Rusty Sylvan Morning Star #20297 • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5001 10 • AddEXP 36450 |
| event\_trade · 51 | Refined Sylvan Morning Star #20300 + Pristine Forest Drakeling Scales #20271 + Arborean Amber #20274 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Terren_Starwatcher.lua#L52) Terren, Starwatcher, Sylvan, Initiate, Morning, Star, Mother, luminescent, drakeling, substance, arborean, fashions • SummonItem Sylvan Initiate Morningstar #20330 • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5001 10 • AddEXP 36450 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01782

**Tolkar Parlone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolkar_Parlone.lua)

NPC candidates 61011

**Inputs** · hail / daughter / where did she go \| where is she adventuring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolkar_Parlone.lua#L7) \[daughter\] · adventurer, available, daughter, services, worried · greeting |
| event\_say · 8 | e.message:findi("daughter") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolkar_Parlone.lua#L9) Linara, adventuring, daughter's, dangerous, several, months |
| event\_say · 10 | e.message:findi("where did she go") or e.message:findi("where is she adventuring") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolkar_Parlone.lua#L11) mentioned, thinking, shivers, thought, sends |
| event\_trade · 18 | Folded Note #5573 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolkar_Parlone.lua#L19) Erudin, currently, rescuing, studying, herself, trouble · request, gratitude • SummonItem Faded Cloak #1056 • Faction Keepers of the Art #275 15 • Faction King Tearis Thex #279 3 • Faction Faydarks Champions #246 2 • Faction The Dead #239 -3 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01783

**Tolon Nurbyte** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua)

NPC candidates 61095

**Inputs** · hail / princess lenya thex / the glory of the mother shines bright / wish to leave / the glory of the mother shines bright \| wish to leave / accept the mission / silent watcher / accept the mission \| silent watcher

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "visit", 150000 |
| event\_timer · 7 | e.timer == "visit" | depop |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L14) Didn't, courtesy, knocking, people's, behind, mother · question |
| event\_say · 15 | e.message:findi("princess lenya thex") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L16) Princess, Tearon, Tunaria, Tynkale, reported, yourself, believe, missing, better · standing, question |
| event\_say · 19>20 | player:GetFaction(NPC) \< 5 → e.message:findi("the glory of the mother shines bright") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L21) \[accept the mission / wish to leave\] · Jojongua, Funny, Tolon, Nurbyte, Silent, Watch, King, Tearis, Thex, mission, thought, accept, slayer, taller · hunt, standing, question |
| event\_say · 19>22 | player:GetFaction(NPC) \< 5 → e.message:findi("wish to leave") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L23) \[effort and struggles\] · Kaya, Rishareth, War, Forge, insufferable, malignantly, ultimately, condemned, existence • attack player.Name |
| event\_say · 26>27 | otherwise → e.message:findi("the glory of the mother shines bright") or e.message:findi("wish to leave") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L28) Paladins, Tunare, conversation, furthered, service |
| event\_say · 32>33 | player:GetFaction(NPC) \< 4 → e.message:findi("accept the mission") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L35) Tearon, Bleanix, Highkeep, princess, became, bright, clouds, above · directions |
| event\_say · 32>36 | player:GetFaction(NPC) \< 4 → e.message:findi("silent watcher") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L37) Silent, Watch, Felwithe, King, Tearis, Thex, Koad, Vie, Fier, Dal, Kelethin, Koada, established, operations · request |
| event\_say · 39>40 | otherwise → e.message:findi("accept the mission") or e.message:findi("silent watcher") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tolon_Nurbyte.lua#L41) Paladins, Tunare, conversation, furthered, service |

## I01784

**Tynkale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua)

NPC candidates 61024

**Inputs** · hail / service to the clerics of tunare / new to felwithe / veteran of the good fight / service to the clerics of tunare \| new to felwithe \| veteran of the good fight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18781) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L11) Tynkale, High, Elf, Tunare, Guild, Master, Read, important, inventory, bearings, training, against · request, greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L17) \[service to the Clerics of Tunare\] · Clerics, Tunare, service, noble, order · greeting, question · variable |
| event\_say · 18>19 | player:GetFaction(NPC) \< 5 → e.message:findi("service to the clerics of tunare") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L20) \[new to Felwithe / veteran of the good fight\] · Prove, Felwithe, conversing, yourself, veteran, fight · question |
| event\_say · 18>21 | player:GetFaction(NPC) \< 5 → e.message:findi("new to felwithe") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L22) Kelethin, Tandan, Nybright, Tunare's, Greet, attention, hardships, venture, worried, family · directions |
| event\_say · 18>23 | player:GetFaction(NPC) \< 5 → e.message:findi("veteran of the good fight") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L24) Innothule, Jojongua, Beware, dangerous, resembles, beast's, believe, command · request, directions, warning, question |
| event\_say · 26>27 | player:GetFaction(NPC) \> 4 → e.message:findi("service to the clerics of tunare") or e.message:findi("new to felwithe") or e.message:findi("veteran of the good fight") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L28) Paladins, Tunare, conversation, furthered, service |
| event\_trade · 36 | Tattered Note #18781 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L37) Master, Tynkale, Clerics, Tunare, Wear, diseased, enemies, paladin, protect, defeat · request, hunt, greeting • SummonItem Used Gold Training Tunic\* #13591 • Faction Clerics of Tunare #226 100 • Faction King Tearis Thex #279 100 • Faction Anti-mage #5001 75 • AddEXP 100 |
| event\_trade · 44>45 | player:GetFaction(NPC) \< 5 → Very Large Pelt #13351 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Tynkale.lua#L46) Crown, Tolon, Nurbyte, Mother, adventure, upcoming, yourself, beasts, bright · directions • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5001 10 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01785

**Yeolarn Bronzeleaf** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua)

NPC candidates 61025

**Inputs** · hail / protect / initiate of tunare / slay the necromancer / warden of tunare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18780) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L14) High, Elf, Yeolarn, Bronzeleaf, Guild, Master, Clerics, Tunare, Felwithe, Read, important, inventory, training, looking · request, greeting |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L20) \[protect the Mother\] · Tunare, Mother, Innoruuk, Even, despoiling, protecting, charged, minions, protect · greeting, question · variable |
| event\_say · 21 | e.message:findi("protect") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L22) Felwithe, Innoruuk, unrewarded, skeletons, vigilance, decaying, outside · request |
| event\_say · 23 | e.message:findi("initiate of tunare") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L24) Teir, Dal, Ghast, Ghasts, Lesser, Faydark, discovered, creatures, destroyed, creating, teir'dal · request |
| event\_say · 25 | e.message:findi("slay the necromancer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L26) Fier, Dal, Lesser, Faydark, Teir, Castle, Mistmoore, Ghasts, Another, Seek, Initiate, Symbol, Tunare, necromancer · request, directions |
| event\_say · 27 | e.message:findi("warden of tunare") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L28) Courier, Lady, Trilani, High, Men, Erudin, Crusader, Swiftmoon, Eldrich, Collective, Disciple, Symbol, candlestick, purchasing · request • SummonItem Black Stone Candlestick #1598 |
| event\_trade · 36 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L37) \[Initiate of Tunare\] · Praise, Tunare, Innoruk, Initiate, victorious, against, forces, reward, unholy · gratitude • SummonItem Spell: Strike #15014 • Faction Clerics of Tunare #226 2 • Faction King Tearis Thex #279 2 • Faction Anti-mage #5001 2 • AddEXP 250 |
| event\_trade · 44 | Putrescent Heart #10199 + Putrescent Heart #10199 + Putrescent Heart #10199 + Putrescent Heart #10199 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L45) \[slay the necromancer\] · Praise, Tunare, Initiate, necromancer, creating, station, return, symbol · request, hunt • SummonItem Initiate Symbol of Tunare #1570 • Faction Clerics of Tunare #226 15 • Faction King Tearis Thex #279 15 • Faction Anti-mage #5001 15 • AddEXP 3250 |
| event\_trade · 52 | Initiate Symbol of Tunare #1570 + Teir\`Dal Courier's Head #12514 + Teir\`Dal Crate #19065 + Larik Z\`Vole's Head #12513 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L53) \[Warden of Tunare\] · Praise, Tunare, Mother, Disciple, Priests, Warden, present, station, become, return, smiles · request · variable • SummonItem Disciple Symbol of Tunare #1571 • Faction Clerics of Tunare #226 30 • Faction King Tearis Thex #279 30 • Faction Anti-mage #5001 22 • AddEXP 4000 |
| event\_trade · 60 | Disciple Symbol of Tunare #1571 + Powder of Unanimation #1599 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L61) Praise, Tunare, Warden, Mother, immediately, quantities, eliminate, reproduce, sorcerers · variable • SummonItem Warden Symbol of Tunare #1572 • Faction Clerics of Tunare #226 40 • Faction King Tearis Thex #279 40 • Faction Anti-mage #5001 30 • AddEXP 5000 |
| event\_trade · 68 | Tattered Note #18780 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/felwithea/Yeolarn_Bronzeleaf.lua#L69) Clerics, Tunare, Yeolarn, Bronzeleaf, Terren, Starwatcher, developing, gathering, follower, training, against · greeting • SummonItem Faded Gold Training Tunic\* #13590 • Faction Clerics of Tunare #226 100 • Faction King Tearis Thex #279 100 • Faction Anti-mage #5001 75 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


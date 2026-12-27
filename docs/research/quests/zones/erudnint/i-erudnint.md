# Erudin Palace · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Agryn Moonfield](#i01641) · [Akbaq Salid](#i01642) · [Barodreth Firefingers](#i01643) · [Chief Adair](#i01644) · [Ghanlin Skyphire](#i01645) · [Ienala Eceiaiu](#i01646) · [Josper Kenshed](#i01647) · [Lanken Rjarn](#i01648) · [Mairee Silentone](#i01649) · [Markus Jaevins](#i01650) · [Nolusia Finharn](#i01651) · [player](#i01660) · [Raskena Djor](#i01652) · [Shondo Billin](#i01653) · [Slansin](#i01654) · [Sparlus Penfold](#i01655) · [Toresian Fhabel](#i01656) · [Trilani Parlone](#i01657) · [Vasile Jahnir](#i01658) · [Warden Lius](#i01659)

## I01641

**Agryn Moonfield** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Agryn_Moonfield.lua)

NPC candidates 23065

**Inputs** · hail / vasty deep water / guild coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Agryn_Moonfield.lua#L6) Bank, Erudin, Agryn, manager, service, welcome · greeting, question |
| event\_say · 7 | e.message:findi("vasty deep water") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Agryn_Moonfield.lua#L8) Vasty, Deep, exchange, guilds, guild, water, coin · request, trade |
| event\_say · 9 | e.message:findi("guild coin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Agryn_Moonfield.lua#L10) guildmaster, guild, coin · trade |
| event\_trade · 17 | Peacekeeper Token #13989 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Agryn_Moonfield.lua#L18) Peacekeeper, Vasty, Deep, already, sitting, hands, water, wrong • SummonItem Clear Water #13939 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01642

**Akbaq Salid** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua)

NPC candidates 23077

**Inputs** · hail / sample / other / ancient snake

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L8) \[samples\] · Erudin, Stonebrunt, Mountains, interested, acquiring, direction, recently, returned · greeting · variable |
| event\_say · 6>9 | player:GetFaction(NPC) \<= 5 → e.message:findi("sample") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L10) \[others\] · Stonebrunt, Mountains, experiments, conducting, interested, sabretooth, different · directions |
| event\_say · 6>11 | player:GetFaction(NPC) \<= 5 → e.message:findi("other") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L12) \[ancient snake\] · experimenting, gargantuan, interested, stonebrunt, mountains |
| event\_say · 6>13 | player:GetFaction(NPC) \<= 5 → e.message:findi("ancient snake") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L14) assistance, properties, fashioned, uncovered, material · request, gratitude, trade |
| event\_say · 16>17 | otherwise → e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L18) entrust, quest |
| event\_trade · 26>27 | player:GetFaction(NPC) \<= 5 → Giant Leopard Hide #6960 + Giant White Sabertooth Hide #6946 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L28) Titan, powerful, rewarded, services, spirits, known • Faction Crimson Hands #233 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -30 • Faction High Guard of Erudin #267 10 • AddEXP 500 • SummonItem Astral Cloak of the Titans #2573 |
| event\_trade · 26>36 | player:GetFaction(NPC) \<= 5 → Gigantic Gorilla Hide #6958 + Gargantuan Panda Pelt #6964 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L37) Excellent, condition, physical, happen, titans, unsure • Faction Crimson Hands #233 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -30 • Faction High Guard of Erudin #267 10 • AddEXP 500 • SummonItem Astral Leggings of the Titans #2575 |
| event\_trade · 26>45 | player:GetFaction(NPC) \<= 5 → Ancient Snake Skin #6947 + Platinum Thread #12097 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Akbaq_Salid.lua#L46) oppurtunity, anxiously, awaiting, mystical, powerful • Faction Crimson Hands #233 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -30 • Faction High Guard of Erudin #267 10 • AddEXP 500 • SummonItem Scaled Robe of the Elder Serpent #2574 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01643

**Barodreth Firefingers** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua)

NPC candidates 23076

**Inputs** · hail / young initiate / begin / important components / bracer / cap / gloves / sandals / sleeves / trousers / robe / final task / seek out

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L8) \[young initiate\] · Craft, Keepers, currently, initiate, recruits, training, process · greeting, question · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L8) initiate, young |
| event\_say · 9 | e.message:findi("young initiate") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L10) Excellent, practicioner, different, greatest, started, amount · variable |
| event\_say · 11 | e.message:findi("begin") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L12) \[important components  /  gather\] · Fantastic, Toxxulia, components, delighted, important, majority, training · request · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L12) components, important • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L12) gather · request |
| event\_say · 13 | e.message:findi("important components") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) \[Caps  /  Bracers  /  Sleeves  /  Sandals  /  Trousers  /  Gloves  /  Robes\] · Craft, Keepers, Sewing, Kit, Keeper, Caps, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, Its, appropriate · request · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) Caps • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) Bracers • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) Sleeves • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) Sandals • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) Trousers • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) Gloves • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L14) Robes • SummonItem ? #61094 |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L17) Woven, Spider, Silk, Bone, Chips, Fire, Beetle, Leg, Red, Wine, Bracer, Craft, Keeper, assembly • SummonItem Enchanted Bracer Pattern #22584 |
| event\_say · 19 | e.message:findi("cap") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L20) Woven, Spider, Silks, Rat, Ear, Spiderling, Legs, Short, Ale, Cap, Craft, Keeper, assembly, material • SummonItem Enchanted Cap Pattern #22583 |
| event\_say · 22 | e.message:findi("gloves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L23) Woven, Spider, Silks, Rat, Whiskers, Snake, Scales, Bat, Wing, Gloves, Craft, Keeper, assembly, material • SummonItem Enchanted Gloves Pattern #22633 |
| event\_say · 25 | e.message:findi("sandals") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L26) Woven, Spider, Silks, Kobold, Skull, Snake, Fang, Ration, Sandals, Craft, Keeper, assembly, material, combine • SummonItem Enchanted Sandals Pattern #22585 |
| event\_say · 28 | e.message:findi("sleeves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L29) Woven, Spider, Silks, Legs, Fire, Beetle, Leg, Bandage, Sleeves, Craft, Keeper, armguards, assembly, material • SummonItem Enchanted Sleeves Pattern #22631 |
| event\_say · 31 | e.message:findi("trousers") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L32) Woven, Spider, Silks, Spiderling, Skunk, Scent, Gland, Bottle, Kalish, Trousers, Craft, Keeper, assembly, material • SummonItem Enchanted Trousers Pattern #22632 |
| event\_say · 34 | e.message:findi("robe") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L35) \[final task\] · Woven, Spider, Silks, Giant, Wood, Thorax, Skunk, Tail, Venom, Fire, Beetle, Leg, Rat, Tooth · request · variable • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L35) final, task • SummonItem Enchanted Robe Pattern #22634 |
| event\_say · 37 | e.message:findi("final task") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L38) \[seek out my items\] · personal, retrieve, studies, walking, willing · request, directions, gratitude · variable • [L38 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L38) items, seek · directions |
| event\_say · 39 | e.message:findi("seek out") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L40) Calcified, Ribcage, Kobold, Hide, Twilight, Bloom, Giant, Wood, Spider, Femur, retrieve, eagerly, return, await · request |
| event\_trade · 46 | Calcified Ribcage #19552 + Giant Wood Spider Femur #19659 + Kobold Hide #13424 + ? #63125 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Barodreth_Firefingers.lua#L48) promised, reward · gratitude · variable • QuestReward ? #61099 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01644

**Chief Adair** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Chief_Adair.lua)

NPC candidates 23053

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Chief_Adair.lua#L3) business, citizen, quickly, speak · greeting, question |

## I01645

**Ghanlin Skyphire** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ghanlin_Skyphire.lua)

NPC candidates 23042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18727) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ghanlin_Skyphire.lua#L10) Ghanlin, Skyphire, apprentice, inventory, becoming, powerful, training · question |
| event\_trade · 17 | Tattered Note #18727 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ghanlin_Skyphire.lua#L18) Ghanlin, Skyphire, Master, Wizard, Crimson, Hands, Let's, Here's, Raskena, She'll, mystical, training, devoted, started · request, directions, greeting • SummonItem Old Used Robe\* #13550 • Faction Crimson Hands #233 100 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • Faction High Guard of Erudin #267 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01646

**Ienala Eceiaiu** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua)

NPC candidates 23079

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Ienala_Eceiaiu.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01647

**Josper Kenshed** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Josper_Kenshed.lua)

NPC candidates 23072

**Inputs** · hail / servant of wizardry / collect component / special matter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Josper_Kenshed.lua#L10) \[servant of wizardry\] · knowledge, wizardry, forward, servant, within · directions, question |
| event\_say · 11 | e.message:findi("servant of wizardry") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Josper_Kenshed.lua#L12) \[collect components / special matter\] · apprentice, components, yourself, believe, collect · request, question |
| event\_say · 13 | fac \< 5 and e.message:findi("collect component") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Josper_Kenshed.lua#L14) Everfrost, Off, None, rust-covered, associates, creatures, wizard's, certain · request, directions • SummonItem Empty Bag #17944 |
| event\_say · 16 | fac \< 5 and e.message:findi("special matter") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Josper_Kenshed.lua#L17) Ilanic, Goto, Toxxulia, information, researching, finished, research, working · request, directions |
| event\_trade · 25 | fac \< 5 and Bag of Ice Necklaces #13898 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Josper_Kenshed.lua#L26) apprentice, component, creation, greatest, nothing · request, gratitude, standing • SummonItem Servant's Staff #12208 • Faction Crimson Hands #233 15 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -2 • Faction High Guard of Erudin #267 2 • AddEXP 1000 • GiveCash 0, 0, 7, 0 |
| event\_trade · 35 | fac \< 5 and Half of a Spell #12207 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Josper_Kenshed.lua#L36) Seems, Ilanic's, knowledge, research, yourself, better, lack • SummonItem Spell: Column of Frost #15380 • Faction Crimson Hands #233 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • Faction High Guard of Erudin #267 11 • AddEXP 1000 • GiveCash 0, 7, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01648

**Lanken Rjarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Lanken_Rjarn.lua)

NPC candidates 23034

**Inputs** · hail / problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18729) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Lanken_Rjarn.lua#L10) Erudite, Lanken, Rjarn, Guild, Master, Enchanters, Read, commanding, inventory, aspiring, startled, training |
| event\_say · 15 | e.message:findi("hail") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Lanken_Rjarn.lua#L16) Feel, irritably, trainers, problem, hands, looks |
| event\_say · 17 | e.message:findi("problem") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Lanken_Rjarn.lua#L18) Nolusia's, Leave, problems, brother, concern, deals · standing |
| event\_trade · 25 | Tattered Note #18729 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Lanken_Rjarn.lua#L26) Craft, Keepers, Here's, Nolusia, training, anxious, started, welcome, lesson · request, greeting • SummonItem Old Patched Robe\* #13549 • Faction Craftkeepers #231 100 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • Faction High Guard of Erudin #267 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01649

**Mairee Silentone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Mairee_Silentone.lua)

NPC candidates 23019

**Inputs** · ancient hammer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("ancient hammer") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Mairee_Silentone.lua#L7) ancient, hammer, heard, mind · question |
| event\_trade · 15 | Soulbound Hammer #20478 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Mairee_Silentone.lua#L16) Interesting, Plane, Sky, artifact, retrieve, swirling, ancient, cursing · request, directions • SummonItem Dwarven Smiths Hammer #20479 |
| event\_trade · 19 | Dwarven Smiths Hammer #20479 + Swirling Sphere of Color #20494 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Mairee_Silentone.lua#L20) Kinlo, eventually, intricate, patterns, crystal, raising • SummonItem Hammer of the Ancients #20485 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01650

**Markus Jaevins** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua)

NPC candidates 23037

**Inputs** · hail / who are you / jail master lius / crime / heretic \| heretic has escaped / prisoner / purged / heretic has escaped

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18728) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L10) Markus, Jaevins, Tower, Gate, Callers, Magician, inventory, learning, welcome, ready, start · greeting |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L16) Erudin, overseer, address, manner, proper, city · greeting |
| event\_say · 17 | e.message:findi("who are you") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L18) Markus, Jaevins, Erudin, official, highest, ranking |
| event\_say · 19 | e.message:findi("jail master lius") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L20) City, Office, inside, palace, prison, level, lower |
| event\_say · 21 | e.message:findi("crime") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L22) \[heretics\] · Erudin, Actually, Most, Erudite, non-erudite, committed, defective, heretics, inferior |
| event\_say · 23 | e.message:findi("heretic") and not e.message:findi("heretic has escaped") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L24) \[prisoner\] · Erudites, necromancy, magicians, heretics, prisoner, snooping |
| event\_say · 25 | e.message:findi("prisoner") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L26) \[purged\] · Jail, Master, Lius, memorizing, heretic's, finally, heretic, infidel · request, directions, question |
| event\_say · 27 | e.message:findi("purged") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L28) Through, Erudite, Cleansers, accused's, cleansed, assured, magical, organs |
| event\_say · 29 | e.message:findi("heretic has escaped") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L30) Escaped, sentinels, release, proof, body, evil · request, directions |
| event\_trade · 37 | Tattered Note #18728 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L38) Nowhere, Norrath, Gatecallers, Remember, Gatecaller, Vasile, summoning, interest, training, greater, welcome · directions, greeting • SummonItem Old Torn Robe\* #13548 • Faction Gate Callers #254 100 • Faction High Guard of Erudin #267 15 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • AddEXP 100 |
| event\_trade · 46 | Bones #13128 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Markus_Jaevins.lua#L47) knighted, young, fine, keep, work • Faction Gate Callers #254 10 • Faction High Guard of Erudin #267 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -30 • AddEXP 2500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01651

**Nolusia Finharn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Nolusia_Finharn.lua)

NPC candidates 23000

**Inputs** · hail / visitor of erudin / citizen of erudin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Nolusia_Finharn.lua#L3) \[visitor or citizen of Erudin\] · Lanken, Erudin, citizen, visitor, sent · greeting, question · variable |
| event\_say · 4 | e.message:findi("visitor of erudin") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Nolusia_Finharn.lua#L5) Vasty, Inn, questions, defilers, remember, tonight, answer |
| event\_say · 6 | e.message:findi("citizen of erudin") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Nolusia_Finharn.lua#L7) Inn, defilers, evening, better, inside, palace |

## I01660

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/player.lua#L7) Ienala, Eceiaiu, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I01652

**Raskena Djor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Raskena_Djor.lua)

NPC candidates 23041

**Inputs** · hail / ghanlin / gather

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Raskena_Djor.lua#L7) Raskena, Ghanlin, brings, send · greeting, question |
| event\_say · 8 | e.message:findi("ghanlin") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Raskena_Djor.lua#L9) \[gather\] · components, experiment, rewarded, conduct, meaning · request |
| event\_say · 10 | e.message:findi("gather") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Raskena_Djor.lua#L11) Toxxulia, Forest, collected, beetles, require, beetle, reward · request, directions, gratitude |
| event\_trade · 18 | Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Leg #13250 + Fire Beetle Leg #13250 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Raskena_Djor.lua#L20) Nice, payment, passed, spell, task, work · request • SummonItem pool Spell: Sphere of Light #15373 \| Spell: Frost Bolt #15054 \| Spell: Minor Shielding #15288 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01653

**Shondo Billin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Shondo_Billin.lua)

NPC candidates 23021

**Inputs** · hail / tonic / where is the heretic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Shondo_Billin.lua#L10) \[tonic\] · Brell, nothing, tonic, wrong, city |
| event\_say · 11 | e.message:findi("tonic") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Shondo_Billin.lua#L12) Erudite, Qeynos, Erud's, Tonic, Brell, vomiting, insides, called, needed, wanted · question |
| event\_say · 13 | e.message:findi("where is the heretic") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Shondo_Billin.lua#L14) Vasty, Deep, Ale, heretic, request, asking, bottle, drink · conflict, question |
| event\_trade · 21 | Vasty Deep Ale #13126 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Shondo_Billin.lua#L22) Gulp, Aaahhh, Paineel, That's, rendezvous, heretic's, floating, mumbled, sailing • Faction Gem Choppers #255 10 • Faction Merchants of Ak\`Anon #288 2 • Faction King Ak\`Anon #333 2 • Faction Dark Reflection #238 -2 • Faction Clan Grikbar #1604 -1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01654

**Slansin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Slansin.lua)

NPC candidates 23001, 23080

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Slansin.lua#L6) welcome, feel, free · greeting |
| event\_trade · 13 | Inert Potion #13983 |  |
| event\_trade · 13>14 | Inert Potion #13983 → NPC.Class == Class.MERCHANT | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Slansin.lua#L15) expecting, require, mixing · gratitude • Faction Craftkeepers #231 -5 • Faction High Council of Erudin #266 -5 • Faction Heretics #265 1 • Faction High Guard of Erudin #267 -5 • AddEXP 300 • depop |
| event\_trade · 13>23 | Inert Potion #13983 → NPC.Class == Class.ENCHANTER | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Slansin.lua#L24) Slansin, another, fortune, potion, stolen, crate · standing, conflict • Faction Coalition of Tradefolk Underground #336 1 • Faction Coalition of Tradefolk #229 1 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01655

**Sparlus Penfold** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Sparlus_Penfold.lua)

NPC candidates 23017

**Inputs** · hail

Source text matches [T00871](../../zones/erudnint/t-erudnint.md#t00871). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01656

**Toresian Fhabel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Toresian_Fhabel.lua)

NPC candidates 23073

**Inputs** · hail / study enchantment \| study / assist Toresian

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Toresian_Fhabel.lua#L7) \[study\] · Craftkeepers, enchantment, welcome, called, circle, friend · greeting, question |
| event\_say · 8 | e.message:findi("study enchantment") or e.message:lower() == "study" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Toresian_Fhabel.lua#L9) \[assist Toresian\] · Toresian, welcome, assist, circle, blood, favor · greeting, conflict, question |
| event\_say · 8>10 | e.message:findi("study enchantment") or e.message:lower() == "study" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(23080) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(23001) | unique\_spawn eq.ChooseRandom(23080,23001), 0, 0, 575, 683, -12.13, 156 |
| event\_say · 13>14 | e.message:findi("assist Toresian") → player:GetFaction(NPC) \< 5 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Toresian_Fhabel.lua#L15) Ahhhhh, Slansin, Church, Marr, Freeport, mysteriously, disappeared, however, potions, cleric · variable • SummonItem Inert Potion #13983 |
| event\_say · 13>17 | e.message:findi("assist Toresian") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Toresian_Fhabel.lua#L18) Leave, Craftkeepers, consequences, immediately, standing, amongst, welcome · greeting, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01657

**Trilani Parlone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Trilani_Parlone.lua)

NPC candidates 23020

**Inputs** · hail / husband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Trilani_Parlone.lua#L7) \[husband\] · adventurer, husband, word · request, greeting, question |
| event\_say · 8 | e.message:findi("husband") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Trilani_Parlone.lua#L9) Tolkar, Felwithe, beloved, husband, lives, study, hard |
| event\_trade · 16 | Black Stone Candlestick #1598 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Trilani_Parlone.lua#L17) Fire, Peak, Goblin, Wizards, Unrest, candlestick, divinatory, suspension, hellebore, substance · request • SummonItem Magical Suspension Fluid #1596 |
| event\_trade · 20 | Divinatory Concoction #1597 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Trilani_Parlone.lua#L21) Teir, Dal, Ghasts, Yeolarn, High, Tower, Erudin, monstrosities, candlestick, divinatory, unordinary, creations • SummonItem Powder of Unanimation #1599 • Faction Faydarks Champions #246 10 • Faction Keepers of the Art #275 10 • Faction King Tearis Thex #279 10 • Faction The Dead #239 -30 • AddEXP 1500 |
| event\_trade · 29 | Faded Cloak #1056 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Trilani_Parlone.lua#L30) Tunare, Wear, gratitude, daughter, humblest, returned, trouble · gratitude • SummonItem Mystic Cloak #1057 • Faction Faydarks Champions #246 2 • Faction Keepers of the Art #275 15 • Faction King Tearis Thex #279 3 • Faction The Dead #239 -3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01658

**Vasile Jahnir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua)

NPC candidates 23074

**Inputs** · hail / gatecaller / slight problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua#L8) \[Gatecallers\] · Gatecallers, knowledge, taught, offer, power, seek · directions, greeting, question |
| event\_say · 9 | e.message:findi("gatecaller") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua#L10) Norrath, Gatecaller, summoners, summoning, summoned, daggers, supreme · request |
| event\_say · 11>12 | e.message:findi("slight problem") → player:GetFaction(NPC) \> 4 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua#L13) Gatecallers, earned, among, trust, task · gratitude, standing |
| event\_say · 11>14 | e.message:findi("slight problem") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua#L15) Toxxulia, During, Slay, Fire, Flux, Burn, available, residence, whichever, watchful, command · request, hunt |
| event\_trade · 23 | Summoned: Black Bread #13078 + Summoned: Black Bread #13078 + Summoned: Dagger #7305 + Summoned: Dagger #7305 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua#L25) \[slight problem\] · Gatecaller, Cumbersome, Nevertheless, Gatecallers, assistance, merchants, magician, mastered, circles • SummonItem Gloves of the Gatecaller #12209 • Faction Gate Callers #254 10 • Faction High Council of Erudin #266 10 • Faction High Guard of Erudin #267 10 • Faction Heretics #265 -30 • AddEXP 175 • GiveCash 0, 0, 5, 0 |
| event\_trade · 33 | Troll Head #13895 |  |
| event\_trade · 33>34 | Troll Head #13895 → player:GetFaction(NPC) \> 4 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua#L35) Gatecallers, earned, among, trust, task · gratitude, standing • SummonItem Troll Head #13895 |
| event\_trade · 33>37 | Troll Head #13895 → otherwise | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Vasile_Jahnir.lua#L39) Erudite, excellent, knowledge, promised, student, brain • SummonItem Spell: Fire Flux #15313 • Faction Gate Callers #254 10 • Faction High Council of Erudin #266 10 • Faction High Guard of Erudin #267 10 • Faction Heretics #265 -30 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01659

**Warden Lius** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Warden_Lius.lua)

NPC candidates 23022

**Inputs** · hail / hollow men / heretic's remain \| heretic remain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Warden_Lius.lua#L5) \[hollow men\] · citizen, hollow, place, keep · greeting |
| event\_say · 6 | e.message:findi("hollow men") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Warden_Lius.lua#L7) Erudin, Erud's, Crossing, literally, cleansed, criminal, sentence, anarchy · conflict |
| event\_say · 8 | e.message:findi("heretic's remain") or e.message:findi("heretic remain") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnint/Warden_Lius.lua#L9) Guildmaster, Markus, impossible, prisoner, returned, skirmish, thieving · directions, standing |


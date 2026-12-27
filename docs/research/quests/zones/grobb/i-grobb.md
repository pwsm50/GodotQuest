# Grobb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#i02574) · [a skeleton](#i02575) · [Artisan Zermak](#i02550) · [Basher Avisk](#i02551) · [Basher Nanrum](#i02552) · [Blorgok Gkapbron](#i02553) · [Bregna](#i02554) · [Carver Cagrek](#i02555) · [Daboo Dogak](#i02556) · [Exterminator Filrog](#i02557) · [Gardunk](#i02558) · [Gargh](#i02559) · [Goldush](#i02560) · [Grigdor](#i02561) · [Hergor](#i02562) · [Hukulk](#i02563) · [Kaglari](#i02564) · [Kragia](#i02565) · [Kugaran](#i02566) · [player](#i02576) · [Prashnak](#i02567) · [Ranjor](#i02568) · [Rasrok the Blotched](#i02569) · [Savarixsa Zexus](#i02570) · [Soulbinder Snog](#i02571) · [Treskar](#i02572) · [Urako](#i02573)

## I02574

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_prisoner.lua)

NPC candidates 52047

**Inputs** · hail / glib sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_prisoner.lua#L6) Rrrribit, eaten |
| event\_say · 7 | e.message:findi("glib sent me") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_prisoner.lua#L8) Liessss, Groakk, necklace, believe, basher, proof · request |
| event\_trade · 14 | Intestine Necklace #13311 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_prisoner.lua#L15) Groak, Grooakk, Grikk, Innothule, delicacy, precious, brother, contact, forager · request, conflict • SummonItem Empty Vial #13375 • AddEXP 500 |
| event\_trade · 19 | Ochre Liquid #13376 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_prisoner.lua#L20) Grooak, Marda's, Farewell, information, handy, done, soon · gratitude • SummonItem Tattered Note #18884 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02575

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua)

NPC candidates 52056, 51148, 52118, 52119, 46108

**Inputs** · Hail / come back to the closet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.message:findi("Hail") → NPC.NPCTypeID == 52056 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L9) Sorry, Nothing, Maybe, later, sell · trade |
| event\_say · 7>10 | e.message:findi("Hail") → NPC.NPCTypeID == 52118 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L11) Step, butcher, fileted, best, next, seen · question |
| event\_say · 7>12 | e.message:findi("Hail") → NPC.NPCTypeID == 52119 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L13) Love, Tabaz, minstrel, between, supreme, except, above |
| event\_say · 16>17 | e.message:findi("come back to the closet") → pfaction \> 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L18) Darkones, masters, assist, friend, rather, dead |
| event\_say · 16>19 | e.message:findi("come back to the closet") → pfaction \> 4 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L20) You're, Darkones, stronger, yourself, masters, prove |
| event\_say · 16>21>22 | e.message:findi("come back to the closet") → otherwise → NPC.NPCTypeID == 52056 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L23) Back, mittens, closet, oven, pair · question |
| event\_say · 16>21>24 | e.message:findi("come back to the closet") → otherwise → NPC.NPCTypeID == 52118 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L25) Darn, quarters, starting, butcher, cramped, gladly · directions |
| event\_say · 16>21>26 | e.message:findi("come back to the closet") → otherwise → NPC.NPCTypeID == 52119 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L27) Back, instrument, lizardman, friends, promise, closet · request, question |
| event\_trade · 36 | NPC.NPCTypeID == 52056 and Grobb Oven Mittens #12211 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L37) \[where the skeleton\] · Oven, Kinda, Lets, Nanrum, overheard, skeleton, burning, butcher, mittens · question • SummonItem The Baker #12213 • depop |
| event\_trade · 40 | NPC.NPCTypeID == 52118 and Ogre Butcher Apron #12217 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L41) \[where the Captain\] · Lets, Captain, Basher, Sklama, bonehead, spotted, called, moving, roomie · gratitude • SummonItem The Butcher #12214 • depop |
| event\_trade · 44 | NPC.NPCTypeID == 52119 and Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/a_skeleton.lua#L45) Let's, lizards, finish, hoping, kinda, deal • SummonItem The Minstrel #12216 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02550

**Artisan Zermak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Artisan_Zermak.lua)

NPC candidates 52102

**Inputs** · hail / armor / design / ingredients / more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Artisan_Zermak.lua#L11) \[armor\] · Artisan, Zermak, Yer, Whadda, uncomfortable, chafing, looking, matter, armor · question · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Artisan_Zermak.lua#L13) \[design\] · Artisan, Zermak, Nothing, Lanys, Vyl, Vile, clatt'ring, anything, marching, yourself, lighter |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("design") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Artisan_Zermak.lua#L15) \[ingredients / more\] · Artisan, Zermak, Heh, Lany's, Had, ingredients, patterns, already, another, pattern · request, standing |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("ingredients") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Artisan_Zermak.lua#L17) Artisan, Zermak, First, Western, Karanas, carapace, pattern, bandit, beetle, golden · request, question |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("more") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Artisan_Zermak.lua#L19) Artisan, Zermak, Mebbe, reinforcements, impressions, dependin, patterns, inspire · request |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Artisan_Zermak.lua#L23) Artisan, Zermak, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5786,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Troll Culture #38443 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5789,4) and Revered Impression Book #34998 | QuestReward Revered Book of Troll Culture #38444 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Troll Culture #38445 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Troll Culture #38446 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Troll Culture #35753 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Troll Culture #35754 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49966 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123418 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112552 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134601 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02551

**Basher Avisk** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Avisk.lua)

NPC candidates 52002

**Inputs** · hail / where the minstrel \| tune

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Avisk.lua#L3) Ranjor, Gud, shaddernites, guardian, spore, gets, rids |
| event\_say · 4 | e.message:findi("where the minstrel") or e.message:findi("tune") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Avisk.lua#L5) Dere, Basher, Ganbaku, skeleton, singing, stewpid, high, post • unique\_spawn a\_skeleton · 52119, 0, 0, -182, 313, 26.7, 459 |

## I02552

**Basher Nanrum** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua)

NPC candidates 52012

**Inputs** · hail / job / where is the skeleton \| wheres the skeleton \| where the skeleton

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua#L9) \[job job\] · Peh, Basher, Nanrum, Heh, Hmm, weakling, wanted, mebbe, tinks, works · question · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua#L9) See source |
| event\_say · 10 | e.message:findi("job") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua#L11) Nanrum, Dem, burneded, wanteded, giveded, patrols, thingie · variable |
| event\_say · 12 | e.message:findi("where is the skeleton") or e.message:findi("wheres the skeleton") or e.message:findi("where the skeleton") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua#L13) Yeah, Cleaver, butcher, sumting, bone, tink • unique\_spawn a\_skeleton · 52118, 0, 0, -459, 359, 10, 0 |
| event\_trade · 20 | Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua#L21) Heh, eyeballses, shinies, always, didn't, shiny • SummonItem pool Brass Earring #10351 \| Cat's Eye Agate #10026 \| Chunk of Metal Ore #10060 \| Hematite #10018 \| Silver Earring #10006 \| Turquoise #10017 • Faction DaBashers #235 1 • Faction Broken Skull Clan #222 -1 • AddEXP 100 |
| event\_trade · 27 | Fire Beetle Eye #10307 + Fire Beetle Eye #10307 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua#L28) eyeballses, askeded, needs, shiny, three · request • SummonItem Fire Beetle Eye #10307 · 2 |
| event\_trade · 30 | Fire Beetle Eye #10307 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Basher_Nanrum.lua#L31) eyeballses, askeded, needs, shiny, three · request • SummonItem Fire Beetle Eye #10307 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02553

**Blorgok Gkapbron** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua)

NPC candidates 52098

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Blorgok_Gkapbron.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02554

**Bregna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Bregna.lua)

NPC candidates 52023

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Bregna.lua#L8) \[help\] · Innoruuk, Hate, None, Him, Dis, follower, bicious, brings, follow, spread · greeting, question · variable |
| event\_say · 9 | e.message:findi("help") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Bregna.lua#L10) Neriak, Dark, Deathfist, Clan, Say, Dey, Shows, Brings, cen-tu-ri-ons, organize, slashed, trubble, called |
| event\_trade · 16 | Deathfist Slashed Belt #13916 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Bregna.lua#L17) Dat, Takes, Him, hateful, prouds, starts, lerns, tings • SummonItem Spell: Spirit Pouch #15272 • Faction Frogloks of Guk #251 -1 • Faction Dark Ones #237 5 • Faction Shadowknights of Night Keep #308 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02555

**Carver Cagrek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua)

NPC candidates 52024

**Inputs** · hail / hehe meat / hergor wants his fungus dung pie / oven mittens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua#L8) \[meat\] · Away, Cagrek, Grobb, Trolls, Dey, pris'ners, complain, special, better, carver · standing, question |
| event\_say · 9 | e.message:findi("hehe meat") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua#L10) Mes, Gos, Cagrek, Grobb, Cleaver, honeraree, butter, carver, recipe, twenny · question · variable |
| event\_say · 11 | e.message:findi("hergor wants his fungus dung pie") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua#L12) Dat, Hergor, Gets, mushrooms, carefuls, sumtimes, apparts, buggin · request |
| event\_say · 13 | e.message:findi("oven mittens") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua#L14) Oven, Whut, Grobb, froglok, mittens, brings, tinkin, gives · trade, question |
| event\_trade · 20 | HEHE Meat #13368 + HEHE Meat #13368 + HEHE Meat #13368 + Tattered Recipe #18940 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua#L21) Finally, Cagrek, Yous, Mes, Grobb, cleaver, getting, carver, deputy, smarts · request, question • SummonItem Grobb Cleaver #5413 • GiveCash 0, 0, 0, 3 • AddEXP 100 • Faction DaBashers #235 30 • Faction Broken Skull Clan #222 -4 |
| event\_trade · 28 | Spore Mushroom #12191 + Spore Mushroom #12191 + Spore Mushroom #12191 + Spore Mushroom #12191 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua#L29) Gud, Enjoys, already, founds, fungus, dung, made • SummonItem Fungus Spore Pie #12210 • AddEXP 145 • Faction DaBashers #235 5 • Faction Broken Skull Clan #222 -1 • GiveCash 0, 0, 5, 0 |
| event\_trade · 36 | Froglok Meat #13409 + Froglok Meat #13409 + Froglok Meat #13409 + gold 10 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Carver_Cagrek.lua#L37) Bouts, Grobb, Oven, Mittens, Dey, everting, stuff, gets, keep • SummonItem Grobb Oven Mittens #12211 • AddEXP 145 • Faction DaBashers #235 2 • Faction Broken Skull Clan #222 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02556

**Daboo Dogak** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Daboo_Dogak.lua)

NPC candidates 52085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Smelly Crumpled Note #36002 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Daboo_Dogak.lua#L10) Dethslashers, berserker, training, little, strong, stuffs • SummonItem Gore-Covered Tunic\* #36008 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02557

**Exterminator Filrog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Exterminator_Filrog.lua)

NPC candidates 40004

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Exterminator_Filrog.lua#L7) Dey, spiders, called, little, reward, dere · request, hunt, gratitude |
| event\_trade · 13 | Spiderling Eye #13253 + Spiderling Eye #13253 + Spiderling Eye #13253 + Spiderling Eye #13253 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Exterminator_Filrog.lua#L14) Mebbe, killing, spiders, anuder, coins · directions • Faction Grobb Merchants #376 1 • AddEXP 100 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02558

**Gardunk** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gardunk.lua)

NPC candidates 52070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18845) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gardunk.lua#L12) Gardunk, inventory, darkness, training, covered, towards |
| event\_trade · 18 | Tattered Note #18845 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gardunk.lua#L19) Wear, Dark, Ones, Gargh, alligator, brodder, devour, enemy, fight • SummonItem Molding Tunic\* #13576 • Faction Dark Ones #237 15 • Faction Shadowknights of Night Keep #308 3 • Faction Frogloks of Guk #251 -2 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02559

**Gargh** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua)

NPC candidates 52076

**Inputs** · hail / friend of Gardunk / ready to start / learn about da animals / fight like da alligator / next part of your training / one more task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L12) \[friend of Gardunk friend of Gardunk\] · Gardunk, Meez, friend · question · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L12) Gardunk, friend |
| event\_say · 13 | pfaction \> 4 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L14) Meez, trust · standing |
| event\_say · 15 | e.message:findi("friend of Gardunk") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L16) \[ready to start ready to start\] · Dat, Meez, Dominate, Strike, alligator, enemies, comin', fight, heart · question · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L16) ready, start |
| event\_say · 17 | e.message:findi("ready to start") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L18) Little, Froglok, Tadpole, Flesh, Strip, Dat, froggies, tadpoles, enemies, pieces, place · request, hunt, directions |
| event\_say · 19 | e.message:findi("learn about da animals") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L20) Tear, Giant, Rat, Ear, Pelt, apart, start, kill, rats · request, hunt |
| event\_say · 21 | e.message:findi("fight like da alligator") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L22) Best, alligators, alligator, believe, fight, swamp · request |
| event\_say · 23 | e.message:findi("next part of your training") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L24) Froglok, Blood, Meez, froggies, training, waiting, hearts, little · request, conflict |
| event\_say · 25 | e.message:findi("one more task") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L26) Feerrott, Fight, Lizard, Tail, stronger, getting, venture, spread, parts · request, directions |
| event\_trade · 34 | pfaction \> 4 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L35) trust · standing |
| event\_trade · 36 | Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L37) \[learn about da animals learn about da animals\] · Next, fighting, animals, causing, tearing, apart · question · variable • [L37 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L37) animals, learn • SummonItem Dark One's Bracer #7380 • Faction Dark Ones #237 1 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • AddEXP 210 |
| event\_trade · 44 | Giant Rat Ear #13050 + Giant Rat Pelt #13054 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L45) \[fight like da alligator fight like da alligator\] · Dat, Next, alligator, important, fight, learn, step · variable • [L45 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L45) alligator, fight • SummonItem Dark One's Cap #7381 • Faction Dark Ones #237 2 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • AddEXP 210 |
| event\_trade · 52 | Alligator Tooth #13725 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L53) \[next part of your training next part of your training\] · Meez, training, believe, reward, ready, next · gratitude · variable • [L53 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L53) training, next, part • SummonItem Dark One's Leggings #7382 • Faction Dark Ones #237 6 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • AddEXP 210 |
| event\_trade · 60 | Froglok Blood #22524 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L61) \[one more task one more task\] · Dat, Even, Soon, starting, spirits, tremble, cause, fear · variable • [L61 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L61) task • SummonItem Dark One's Claw #7383 • Faction Dark Ones #237 28 • Faction Shadowknights of Night Keep #308 7 • Faction Frogloks of Guk #251 -4 • AddEXP 210 |
| event\_trade · 68 | Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Gargh.lua#L69) Meez, Fight, alligator, impressed, dominate, enemies, spirits • SummonItem Dark One's Leather #7384 • Faction Dark Ones #237 10 • Faction Shadowknights of Night Keep #308 2 • Faction Frogloks of Guk #251 -1 • AddEXP 210 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02560

**Goldush** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Goldush.lua)

Empty file. No dialogue inferred.

## I02561

**Grigdor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Grigdor.lua)

Empty file. No dialogue inferred.

## I02562

**Hergor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hergor.lua)

NPC candidates 52034

**Inputs** · hail / get fatter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hergor.lua#L9) \[helps Hergor get fatter\] · Whats, Yooz, Hergor, trainin', weaklin', bashers, lookin', fatter · question |
| event\_say · 10 | pfaction \> 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hergor.lua#L11) bashers, basher, coming, death, smell · conflict |
| event\_say · 12 | pfaction \> 4 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hergor.lua#L13) bashers, service, listen |
| event\_say · 14 | e.message:findi("get fatter") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hergor.lua#L15) \[Hergor wants his fungus dung pie\] · Yooz, Eats, Cagrek, Hergor, stronger, rawhide, tatters, always, carver |
| event\_trade · 23 | pfaction \< 5 and Fungus Spore Pie #12210 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hergor.lua#L24) Mmmmm, Mmm, Dat, strength, weekling, getting, bashed, smells · standing • Faction DaBashers #235 5 • Faction Broken Skull Clan #222 -1 • AddEXP 145 • GiveCash 0, 0, 2, 0 • SummonItem pool Large Tattered Skullcap #2125 \| Large Tattered Mask #2126 \| Large Tattered Gorget #2127 \| Large Patchwork Tunic #2128 \| Large Tattered Shoulderpads #2129 \| Large Patchwork Cloak #2130 \| Large Tattered Belt #2131 \| Large Patchwork Sleeves #2132 \| Large Tattered Wristbands #2133 \| Large Tattered Gloves #2134 \| Large |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02563

**Hukulk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua)

NPC candidates 52036

**Inputs** · hail / helm of Hukulk / want join Nightkeep / make deal with Hukulk / happy love bracer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18792) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L14) Hukulk, inventory, darkness, training, towards, adjust |
| event\_say · 21 | e.message:findi("hail") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L22) \[helm of Hukulk helm of Hukulk  /  want join Nightkeep want join Nightkeep\] · Hukulk, Maybe, Hate, Fear, Pain, Nightkeep, learn, power, smash, dark, helm · question · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L22) Hukulk, helm • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L22) Nightkeep, join |
| event\_say · 23 | e.message:findi("helm of Hukulk") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L24) \[make deal with Hukulk make deal with Hukulk\] · Yooz, Hukulk, Youz, another, revenge, useless, better, strong · question · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L24) Hukulk, deal |
| event\_say · 25 | pfaction \> 4 | reject reject e, pfaction |
| event\_say · 27 | e.message:findi("want join Nightkeep") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L28) Hate, Pain, Innoruuk, creature, chips, power, teach, bone · request, hunt |
| event\_say · 29 | e.message:findi("make deal with Hukulk") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L30) \[happy love bracer happy love bracer\] · Yooz, Lynuga, Hukulk, Maybe, Den, Bash, bracers, wrecker, bracer, breaks, visits · request, directions · variable • [L30 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L30) bracer, happy, love |
| event\_say · 31 | e.message:findi("happy love bracer") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L32) \[happy love bracers\] · Happy, Lynuga, Dey, Hukulk, Den, Yooz, adventures, bracers, forests, green, heart · request |
| event\_trade · 40 | Tattered Note #18792 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L41) Haaah, Bow, Hukulk, Dark, Hate, Fear, Treskar, powered, feared, lesson, blood, power · request, directions, conflict • SummonItem Black and Green Tunic\* #13530 • Faction Shadowknights of Night Keep #308 100 • Faction Green Blood Knights #261 15 • Faction Broken Skull Clan #222 -25 • Faction DaBashers #235 5 • AddEXP 30 |
| event\_trade · 49 | pfaction \> 4 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L50) Hukulk, friend |
| event\_trade · 51 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L52) Kill, Innoruuk, Teach, bleeds, tings, hurt, pain · hunt • SummonItem Rusty Two Handed Sword #5023 • Faction Shadowknights of Night Keep #308 5 • Faction Green Blood Knights #261 -1 • Faction Broken Skull Clan #222 -1 • Faction DaBashers #235 1 • AddEXP 250 |
| event\_trade · 60 | Troll Head #12201 + Happy Love Bracers #12202 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L61) Hukulk, extra, laugh, helm, last, werk · request, standing • SummonItem Helm of Hukulk #3316 • Faction Shadowknights of Night Keep #308 50 • Faction Green Blood Knights #261 -6 • Faction Broken Skull Clan #222 -10 • Faction DaBashers #235 2 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| reject · 74 | pfaction \< 6 | [L75 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L75) Nightkeep, Kill, Greenbloods, froggies, bout, talk · hunt |
| reject · 76 | otherwise | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Hukulk.lua#L77) Sniff, Nightkeep, shadowknight, bleed, blood, enemy, smell · conflict |

## I02564

**Kaglari** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua)

NPC candidates 52041

**Inputs** · hail / wish majik power / help innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18791) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L13) Kaglari, inventory, standards, darkness, training, trollish |
| say\_low\_faction · - | — | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L22) dedication, discuss, matters, cause, prove |
| event\_say · 28 | e.message:findi("hail") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L29) \[wish majik power wish majik power\] · Peh, Kaglari, High, Priestess, Dark, Ones, Children, Hate, Spawn, Innoruuk, hhuuuucccssh, majik, power, snort · question · variable • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L29) majik, power, wish |
| event\_say · 30 | pfaction \> 6 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L31) talking, refuse, novel, lump · standing |
| event\_say · 32 | not can\_help\_innoruuk(e) | say\_low\_faction say\_low\_faction e |
| event\_say · 34 | e.message:findi("wish majik power") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L35) Innoruuk, childrens, scales, bones, chips, majik · request |
| event\_say · 36 | e.message:findi("help innoruuk") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L37) Neriak, Dark, Deathfist, Clan, Say, Dey, Shows, Brings, cen-tu-ri-ons, organize, slashed, trubble, called |
| event\_trade · 44 | not can\_help\_innoruuk(e) | say\_low\_faction say\_low\_faction e |
| event\_trade · 46 | Bone Chips #13073 + Bone Chips #13073 + Snake Scales #13070 + Snake Scales #13070 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L47) \[help Innoruuk help Innoruuk\] · Innoruuk, Learning, special, majik, gift · question · variable • [L47 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L47) Innoruuk • SummonItem Spell: Burst of Flame #15093 • Faction Dark Ones #237 5 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • AddEXP 30 |
| event\_trade · 54 | Deathfist Slashed Belt #13916 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L55) Dat, Takes, Him, hateful, prouds, starts, lerns, tings • SummonItem Spell: Spirit Pouch #15272 • Faction Dark Ones #237 5 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -10 • AddEXP 150 |
| event\_trade · 62 | Tattered Note #18791 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kaglari.lua#L63) Kaglari, Yooz, advanced, strongur, reeturn, majik, ready • SummonItem Muck Stained Tunic\* #13529 • Faction Dark Ones #237 100 • Faction Shadowknights of Night Keep #308 25 • Faction Frogloks of Guk #251 -15 • AddEXP 20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02565

**Kragia** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua)

NPC candidates 52042

**Inputs** · hail / secretz / work / acrylia ore / mold / magical temper / old weapon / finish / bile temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L8) \[secretz secretz\] · Mez, Kragia's, secretz, menace, glint, wantz, eyes · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L8) secretz |
| event\_say · 9 | e.message:findi("secretz") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L10) \[work /  finish finish\] · Dark, Stranger, Kragia, Yoo, brandishes, crackles, cackles, weaponz, bashin · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L10) finish |
| event\_say · 11 | e.message:findi("work") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L12) \[old weapon old weapon  /  acrylia ore acrylia ore  /  mold mold\] · Trollz, Yooz, Grobb, recycling, acrylia, special, always, hammer · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L12) weapon • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L12) acrylia • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L12) mold |
| event\_say · 13 | e.message:findi("acrylia ore") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L14) \[magical temper magical temper\] · Den, magical, hammer, smithy, temper, block · standing · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L14) magical, temper |
| event\_say · 15 | e.message:findi("mold") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L16) Yooz, Short, Blade, Curved, Thin, Dagger, Long, Mace, Head, Hammer, Large, Kite, Shield, Oak |
| event\_say · 17 | e.message:findi("magical temper") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L18) Dis, Kragia's, Mez, magical, stuffz, dart, eyes, yooz · request |
| event\_say · 19 | e.message:findi("old weapon") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L20) Dark, Stranger, Kragia, Shortsword, Ykesha, Runed, Falchion, Electrum, Bladed, Wakizashi, Obsidian, Shard, Gigantic, Zweihander |
| event\_say · 21 | e.message:findi("finish") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L22) \[bile temper bile temper\] · Dis, Yooz, Kragia, Dey, shinystonez, whispers, magical, special, weaponz · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L22) temper, bile |
| event\_say · 23 | e.message:findi("bile temper") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kragia.lua#L24) Dis, Youz, Special, Brew, Den, Swampy, Veggies, Mushroomz, froglok, alwayz, tongue, trollz, swamp |

## I02566

**Kugaran** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Kugaran.lua)

Empty file. No dialogue inferred.

## I02576

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/player.lua#L7) Blorgok, Gkapbron, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I02567

**Prashnak** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Prashnak.lua)

Empty file. No dialogue inferred.

## I02568

**Ranjor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua)

NPC candidates 52048

**Inputs** · hail / willin ta test \| willing to test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18790) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L13) Ranjor, inventory, darkness, training, towards, adjust |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L21) \[willin ta test\] · Bashers, shouldn't, oughtta, making, member, proves · question |
| event\_say · 22 | pfaction \> 5 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L23) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_say · 24 | pfaction \> 4 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L25) dedication, discuss, matters, cause, prove |
| event\_say · 26 | e.message:findi("willin ta test") or e.message:findi("willing to test") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L27) Stoopid, Brings, Dey, anyways, fleshes, froglok, tadpole, sumday |
| event\_trade · 35 | Tattered Note #18790 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L36) Arhh, Ranjor, warrior, mighty, fight, teach • SummonItem Mud Covered Tunic\* #13528 • Faction DaBashers #235 100 • Faction Broken Skull Clan #222 -15 • AddEXP 100 |
| event\_trade · 42 | pfaction \> 4 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L43) Yuz, friend |
| event\_trade · 44 | Froglok Meat #13409 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Ranjor.lua#L45) Gib, Bashers, teeches, bedder, hungry, reesun, backs · hunt • Faction DaBashers #235 5 • Faction Broken Skull Clan #222 -1 • AddEXP 100 • SummonItem Rusty Two Handed Battle Axe #5025 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02569

**Rasrok the Blotched** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua)

NPC candidates 52071

**Inputs** · hail / nightmares / high elves / ring / problem / cave / show you how / shop near kelethin / step up production / enough / bad / iron collar / voices coming / What happened next / legend / realm of heroes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L6) \[nightmares nightmares  /  Realm of Heroes Realm of Heroes\] · Youse, Cazic, Thule, Realm, Heroes, cazic-thule, nightmares, peeples, yerself, hee-ro · request, gratitude, greeting, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L6) nightmares • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L6) Realm, Heroes |
| event\_say · 7 | e.message:findi("nightmares") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L8) \[high elves high elves\] · Dis, Trolls, Meez, Faydwer, Sometimes, Den, ingredients, friends, always, really, tellin · request, standing · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L8) elves, high |
| event\_say · 9 | e.message:findi("high elves") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L10) \[ring ring\] · Day, Tink, Makes, Soes, vegetables, stringy, weren't, anyway, rabbit · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L10) ring |
| event\_say · 11 | e.message:findi("ring") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L12) \[problem problem\] · Yup, Soes, Meez, Even, villages, wouldn't, problem, thought, follow · standing · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L12) problem |
| event\_say · 13 | e.message:findi("problem") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L14) \[cave cave\] · Day, Soes, learnin, problem, accent, caught, didn't · standing · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L14) cave |
| event\_say · 15 | e.message:findi("cave") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L16) \[show you how show you how\] · Soes, Took, figgered, learned, teachin, effort, months · question · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L16) show |
| event\_say · 17 | e.message:findi("show you how") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L18) \[started started  /  path path\] · Day, Meez, Soes, Cazic, Thule, cazic-thule, interested, purchasing, gentlemen, started · question · variable • [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L18) started • [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L18) path |
| event\_say · 19 | e.message:findi("shop near kelethin") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L20) \[step up production step up production\] · Meez, Udders, Everybody, Troll, production, peeples, started, thought, commin · trade · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L20) production, step |
| event\_say · 21 | e.message:findi("step up production") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L22) \[enough enough\] · Yeah, Meez, Pretty, Felwithe, Castle, Mistmoore, Anyways, standards, actually, vampires, missing, peeples · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L22) See source |
| event\_say · 23 | e.message:findi("enough") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L24) \[bad bad\] · Usually, Meez, Dat, Something, happened, better, cookin, needed, though · hunt · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L24) See source |
| event\_say · 25 | e.message:findi("bad") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L26) \[iron collar iron collar\] · Soes, screaming, stumblin, thoughts, cleaver, sumthin · directions · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L26) collar, iron |
| event\_say · 27 | e.message:findi("iron collar") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L28) \[voices coming voices coming\] · Yeah, Dem, Turn, Den, bellowing, vampires, collars, smother, started · variable • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L28) coming, voices |
| event\_say · 29 | e.message:findi("voices coming") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L30) \[What happened next What happened next\] · Since, Dats, Cazic, Thule, cazic-thule, attention, attracted, magicians, happened · standing · variable • [L30 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L30) happened, next |
| event\_say · 31 | e.message:findi("What happened next") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L32) \[fun part fun part\] · Meez, Everyone, Faydwer, Dats, Dis, Cazic, Thule's, cazic-thule's, attention, realized, searched, finally · standing · variable • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L32) part |
| event\_say · 33 | e.message:findi("legend") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L34) Day, Rasrok, Cazic, Thule, Heh, Meez, peeples, stoopid, whether, caused, legend |
| event\_say · 35 | e.message:findi("realm of heroes") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Rasrok_the_Blotched.lua#L36) Yeah, First, Youse, Maybe, Realm, Heroes, heero-ick, sumtimes, peeples, sumthin, yerself · request, trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02570

**Savarixsa Zexus** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Savarixsa_Zexus.lua)

NPC candidates 52055

**Inputs** · hail / devoted to innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Savarixsa_Zexus.lua#L4) \[devoted to Innoruuk devoted to Innoruuk\] · Salutations, High, Priest, Perrir, Innoruuk, Spires, followers, hierarchy, brother, devoted, among · directions, question · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Savarixsa_Zexus.lua#L4) Innoruuk, devoted |
| event\_say · 5 | e.message:findi("devoted to innoruuk") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Savarixsa_Zexus.lua#L6) Neriak, Spires, Innoruuk, Perrir, presence, requests, brother, inform, note · request · variable • SummonItem Note of Recommendation #18148 |

## I02571

**Soulbinder Snog** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Soulbinder_Snog.lua)

NPC candidates 52068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02572

**Treskar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua)

NPC candidates 52060

**Inputs** · hail / sent by hukulk / other weak shadowknights / secret mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L9) \[sent by Hukulk\] · Master, Treskar, Hukulk, hurtin', speak, waste, dare, sent · directions |
| event\_say · 10 | pfaction \> 4 | reject reject e, pfaction |
| event\_say · 12 | e.message:findi("sent by hukulk") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L13) \[other weak shadowknights / secret mission\] · Hukulk, Nightkeep, Them, Treskar, shadowknights, mission, accept, secret, enemy · question · variable |
| event\_say · 14 | e.message:findi("other weak shadowknights") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L15) Other, Greenbloods, Nightkeep, Treskar, Greenblood, shadowknights, treasures, powerful, members, bodies · request, hunt · variable |
| event\_say · 16 | e.message:findi("secret mission") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L17) Nightkeep, Innothule, Him, Smash, Treskar, guardian, mushroom, bashers, froglok, protect · request, directions, conflict |
| event\_trade · 25 | pfaction \> 4 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L26) Treskar, friend |
| event\_trade · 27 | Huge Mushroom Head #12190 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L28) Shaman, Nightkeep, Treskar, froglok, smarter, special, knight, mask · request • SummonItem Froglok Skin Mask #2308 • Faction DaBashers #235 1 • Faction Broken Skull Clan #222 -5 • Faction Shadowknights of Night Keep #308 20 • Faction Green Blood Knights #261 -3 • AddEXP 10000 • GiveCash 3, 1, 2, 0 |
| event\_trade · 37 | Black Shadow Tunic #12199 + Black Shadow Tunic #12199 + Black Shadow Tunic #12199 + gold 2 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L38) \[secret mission\] · Hmm, Treskar, Maybe, surprise, mission, secret · request • SummonItem Rusty Battle Axe #5020 • Faction DaBashers #235 1 • Faction Broken Skull Clan #222 -5 • Faction Shadowknights of Night Keep #308 20 • Faction Green Blood Knights #261 -3 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| reject · 52 | pfaction \< 6 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L53) Nightkeep, Kill, Greenbloods, froggies, bout, talk · hunt |
| reject · 54 | otherwise | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Treskar.lua#L55) Sniff, Nightkeep, shadowknight, bleed, blood, enemy, smell · conflict |

## I02573

**Urako** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua)

NPC candidates 52062

**Inputs** · hail / shaman darkone / big mistake / collect kaglari skeletons / kaglari mana doll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L9) \[shaman Darkone shaman Darkone\] · Darkone, trainer, shaman, says · question · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L9) Darkone, shaman |
| event\_say · 10 | pfaction \> 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L11) Darkone, frend · conflict |
| event\_say · 12 | pfaction \> 4 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L13) Darkones, enuff, hates, helps, buts |
| event\_say · 14 | e.message:findi("shaman darkone") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L15) \[big mistake big mistake\] · Wes, Kaglari, Urako, remember, mistake, choose, shaman, berry · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L15) mistake |
| event\_say · 16 | e.message:findi("big mistake") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L17) \[collect Kaglari skeletons collect Kaglari skeletons\] · Kaglari, Urako, Dey, Grobb, skeletons, kwarters, collect, mistake, cleans · request · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L17) Kaglari, skeletons, collect · request |
| event\_say · 18 | e.message:findi("collect kaglari skeletons") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L19) \[come back to the closet come back to the closet  /  Kaglari mana doll Kaglari mana doll\] · Tank, Dere, Grobb, Kaglari's, Kaglari, promise, closet, finds, fours, gives · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L19) closet • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L19) Kaglari, doll, mana • unique\_spawn a\_skeleton · 52056, 0, 0, -266, 153, 11, 0 |
| event\_say · 21 | e.message:findi("kaglari mana doll") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L22) Kaglari, Dey, someting, humans, shaman, source, spirit · request |
| event\_trade · 29 | The Baker #12213 + The Butcher #12214 + The Captain #12215 + The Minstrel #12216 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/grobb/Urako.lua#L30) Ohh, Kaglari, Urako, berry, hafta, happy, tanks, tings • SummonItem Kaglari Mana Doll #12212 • GiveCash 0, 0, 0, 5 • AddEXP 145 • Faction Frogloks of Guk #251 -1 • Faction Dark Ones #237 10 • Faction Shadowknights of Night Keep #308 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


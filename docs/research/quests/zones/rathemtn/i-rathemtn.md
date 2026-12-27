# Rathe Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a bandit](#i05858) · [a lesser spirit](#i05859) · [a monstrous zombie](#i05860) · [a pile of froglok remains](#i05804) · [Abigail](#i05805) · [Animal Trainer Visop](#i05806) · [Ankhefenmut](#i05807) · [Artisan Srekta Froreki](#i05808) · [Bibsy Gakdoo](#i05809) · [Blinde the Cutpurse](#i05810) · [Bok Master Thragnog](#i05811) · [Brother Zephyl](#i05812) · [Chalex the Redeemed](#i05813) · [Cynthia](#i05814) · [Dar Collector Reokar](#i05815) · [Dar Forager Lumun](#i05816) · [Dar Master Griblok](#i05799) · [Dar Strategist Guib](#i05817) · [Darfumpel Zirubbel](#i05818) · [David](#i05819) · [Delila](#i05820) · [Elisabeth](#i05821) · [Exterminator Galub](#i05822) · [Fipnoc Birribit](#i05823) · [Gaz Master Shargnol](#i05824) · [Glaron the Wicked](#i05825) · [Guard Gruilka](#i05826) · [Guard Shiznak](#i05827) · [Hasten Bootstrutter](#i05828) · [High Seer Flogk](#i05829) · [Innkeep Serge](#i05830) · [Innkeep Troy](#i05831) · [Jin Master Sergug](#i05800) · [Karam Dragonforge](#i05832) · [Kazzel D-Leryt](#i05833) · [Kor Master Gloorg](#i05801) · [Lianna Ferasa](#i05834) · [Marianna](#i05835) · [Master Scribe Uklo](#i05836) · [Memory of Chalex](#i05837) · [Nemeen Pekasr](#i05838) · [Nicholas](#i05839) · [player](#i05861) · [Rambling Sphinx Spiritservant](#i05840) · [Raving Sphinx Spiritservant](#i05841) · [Scribe Figglebog](#i05842) · [Scribe Flogglebig](#i05843) · [Sentry Joanna](#i05844) · [Shin Master Grubbus](#i05802) · [Solvedi Aldeberan](#i05845) · [Soulbinder Zlippi](#i05846) · [Sugal the Fist](#i05847) · [Tabien the Goodly](#i05848) · [tainted hill giant](#i05862) · [Thomas](#i05849) · [Tibrinn Ember](#i05850) · [Troll Captain Krignok](#i05851) · [Undead Troll Marauder](#i05852) · [Warrior Spirit Chalex](#i05853) · [Xenyari Lisariel](#i05854) · [Yilbit Gerbigo](#i05855) · [Ytyrs the Reborn](#i05856) · [Yun Master Arglug](#i05803) · [Zazamoukh](#i05857)

## I05858

**a bandit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_bandit.lua)

NPC candidates 50301, 50315, 50006, 50074, 50286, 50285

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_bandit.lua#L8) Time · conflict · variable |

## I05859

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_lesser_spirit.lua)

NPC candidates 69149, 68251, 78211, 50306

**Inputs** · hail / yes / disliked \| profit / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_lesser_spirit.lua#L12) person's, shaman, life · request, question |
| event\_say · 13 | e.message:findi("yes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_lesser_spirit.lua#L14) person's, threaten, dislike, profit, death · conflict, question |
| event\_say · 15 | e.message:findi("disliked") or e.message:findi("profit") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_lesser_spirit.lua#L16) Farewell |
| event\_say · 17 | e.message:findi("threatened my life") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_lesser_spirit.lua#L18) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 19 | e.message:findi("what are you") or e.message:findi("who are you") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_lesser_spirit.lua#L20) important, shaman, isn't, wish · question |
| event\_say · 21 | e.message:findi("know more") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_lesser_spirit.lua#L23) grandfather, wonderful, yourself, spirits, clouds · request, directions • SummonItem Tiny Gem #1665 |
| event\_timer · 29 | e.timer == "depop" | depop |

## I05860

**a monstrous zombie** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/a_monstrous_zombie.lua)

NPC candidates 50335

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I05804

**a pile of froglok remains** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/%2523a_pile_of_froglok_remains.lua)

Empty file. No dialogue inferred.

## I05805

**Abigail** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Abigail.lua)

NPC candidates 50237

**Inputs** · hail / breastplate of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Abigail.lua#L7) \[Breastplate of Ro\] · Breastplate, paladins, holder, secret, within, quite · greeting |
| event\_say · 8 | player:GetModCharacterFactionLevel(226) \< 25 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Abigail.lua#L9) \[honored member\] · Felwithe, Clerics, Tunare, Prove, honored, loyalty, church, leader, member · directions |
| event\_say · 10 | e.message:findi("breastplate of ro") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Abigail.lua#L11) Breastplate, First, Faydwer, Teir, Dal, Koada, Fier, capturing, cauldrons, koada'dal, venturing, fier'dal · request, hunt, directions |
| event\_trade · 17 | player:GetModCharacterFactionLevel(226) \> 24 and Dark Cauldron #12309 + Dark Cauldron #12309 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Abigail.lua#L18) \[Lord Searfire\] · Thomas, Lord, Searfire, earned, speak, mold · gratitude • SummonItem Mold of Ro Breastplate #12299 • Faction Clerics of Tunare #226 20 • Faction King Tearis Thex #279 20 |
| event\_trade · 22 | player:GetModCharacterFactionLevel(226) \> 24 and Dark Cauldron #12309 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Abigail.lua#L23) instructed, return, dark, less, pots · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05806

**Animal Trainer Visop** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Animal_Trainer_Visop.lua)

Empty file. No dialogue inferred.

## I05807

**Ankhefenmut** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Ankhefenmut.lua)

Empty file. No dialogue inferred.

## I05808

**Artisan Srekta Froreki** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Artisan_Srekta_Froreki.lua)

**Inputs** · hail / things / pattern / symbol

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Artisan_Srekta_Froreki.lua#L11) \[things\] · Artisan, Srekta, Froreki, Koribia, Cripes, You've, rehabilitate, interesting, dry-foot, welcome, awhile · greeting, standing |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("things") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Artisan_Srekta_Froreki.lua#L13) \[pattern book / cultural symbol patterns\] · Artisan, Srekta, Froreki, Guk, Turns, craftsmanship, enslavement, expedition, interested, remarkable |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("pattern") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Artisan_Srekta_Froreki.lua#L15) Artisan, Srekta, Froreki, Southern, Desert, tarantula, finished, preserve, abdomen, pattern · request |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("symbol") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Artisan_Srekta_Froreki.lua#L17) Artisan, Srekta, Froreki, You're, impressions, inspiration, impression, interested, different · request, directions |
| event\_say · 20 | otherwise | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Artisan_Srekta_Froreki.lua#L21) Artisan, Srekta, Froreki, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
| event\_task\_accepted · 80 | e.task\_id == 5784 or e.task\_id == 5785 or e.task\_id == 5786 | SummonItem Blessed Impression Book #34997 |
| event\_task\_accepted · 82 | e.task\_id == 5787 or e.task\_id == 5788 or e.task\_id == 5789 | SummonItem Revered Impression Book #34998 |
| event\_task\_accepted · 84 | e.task\_id == 5790 | SummonItem Sacred Impression Book #34999 |
| event\_task\_accepted · 86 | e.task\_id == 5791 | SummonItem Eminent Impression Book #35000 |
| event\_task\_accepted · 89 | e.task\_id == 5792 | SummonItem Exalted Impression Book #35017 |
| event\_task\_accepted · 91 | e.task\_id == 5793 | SummonItem Sublime Impression Book #35018 |
| event\_task\_accepted · 93 | e.task\_id == 6955 | SummonItem ? #88388 |
| event\_task\_accepted · 95 | e.task\_id == 7070 | SummonItem Illustrious Impression Book #17835 |
| event\_task\_accepted · 97 | e.task\_id == 7071 | SummonItem ? #54449 |
| event\_task\_accepted · 99 | e.task\_id == 7078 | SummonItem ? #55727 |
| event\_trade · 107>109 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5784,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Froglok Culture #38473 |
| event\_trade · 107>112 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5787,4) and Revered Impression Book #34998 | QuestReward Revered Book of Froglok Culture #38474 |
| event\_trade · 107>115 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Froglok Culture #38475 |
| event\_trade · 107>118 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Froglok Culture #38476 |
| event\_trade · 107>122 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Froglok Culture #35765 |
| event\_trade · 107>125 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Froglok Culture #35766 |
| event\_trade · 107>128 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49972 |
| event\_trade · 107>131 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123424 |
| event\_trade · 107>134 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112558 |
| event\_trade · 107>137 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134607 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05809

**Bibsy Gakdoo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Bibsy_Gakdoo.lua)

Empty file. No dialogue inferred.

## I05810

**Blinde the Cutpurse** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Blinde_the_Cutpurse.lua)

NPC candidates 50058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lesser\_spirit · 50306, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I05811

**Bok Master Thragnog** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Bok_Master_Thragnog.lua)

Empty file. No dialogue inferred.

## I05812

**Brother Zephyl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua)

NPC candidates 50321

**Inputs** · hail / lost circle / interested monk / idol of zan fi / brother qwinn / return the sash

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua#L8) \[Lost Circle\] · Lost, Circle, desire, found · greeting, question |
| event\_say · 9 | e.message:findi("lost circle") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua#L10) \[monks of the Whistling Fist / Brother Qwinn / idol of Zan Fi\] · Whistling, Fist, Lost, Circle, Long, Within, Brother, Qwinn, Zan, forgotten, ancient, called, league, others · directions |
| event\_say · 11 | e.message:findi("interested monk") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua#L12) Raster, Ashen, Order, reappearance, brotherhood, joining, venture, called · request, directions, gratitude |
| event\_say · 13 | e.message:findi("idol of zan fi") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua#L14) \[interested monk\] · Zan, brotherhood, interested, secrets, return, reward · request, gratitude, question |
| event\_say · 15 | e.message:findi("brother qwinn") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua#L16) Brother, Qwinn, Code, Whistling, Fist, searching, return · request |
| event\_say · 17 | e.message:findi("return the sash") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua#L18) rewarded, tailored, robe · request |
| event\_trade · 24 | The Idol #12317 + Red Sash of Order #10133 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Brother_Zephyl.lua#L25) \[Brother Qwinn / return the sash\] · Zan, Brother, Qwinn, Jonathan's, Whistling, Warsong, Into, brotherhood, containing, pattern, return, scroll · request, directions, gratitude • SummonItem Rare Robe Pattern #12315 • AddEXP 200 |
| event\_trade · 28 | Rare Robe Pattern #12315 | SummonItem Red Sash of Order #10133 |
| event\_trade · 30 | Robe of the Lost Circle #12256 | SummonItem Red Sash of Order #10133 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05813

**Chalex the Redeemed** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Chalex_the_Redeemed.lua)

Empty file. No dialogue inferred.

## I05814

**Cynthia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Cynthia.lua)

NPC candidates 50268

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Cynthia.lua#L7) Cynthia · greeting |
| event\_trade · 13 | Shining Stone #10085 + gold 50 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Cynthia.lua#L14) Shining, Stone, Tarn, Visilin, Tip, 50, enchanted, highkeep, further, golden, coins · request • SummonItem Glamour Stone #10086 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05815

**Dar Collector Reokar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Collector_Reokar.lua)

NPC candidates 50113

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_step · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Collector_Reokar.lua#L6) variable |
| reward\_step · 7 | value == nil | delete\_global "darcollect" |
| reward\_step · 9 | otherwise | set\_global "darcollect", tostring(value), 2, "D30" |
| reward\_step · - | — | Faction Citizens of Gukta #1719 4 |
| reward\_step · - | — | Faction Guktan Elders #1718 4 |
| reward\_step · - | — | Faction High Council of Gukta #1716 4 |
| reward\_step · - | — | Faction Lorekeepers of Gukta #1717 4 |
| reward\_step · - | — | Faction Protectors of Gukta #1709 4 |
| reward\_step · - | — | AddEXP 100 |
| event\_say · 22 | e.message:findi("hail") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Collector_Reokar.lua#L23) Don't, Odds, Rat, anything, freshly, always, caught, parts · greeting, question |
| event\_trade · 31 | state == nil and Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | reward\_step reward\_step e, "Thank you!", 1 |
| event\_trade · 33 | state == "1" and Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | reward\_step reward\_step e, "I'm going to need some fish now.", 2 |
| event\_trade · 35 | state == "2" and Fresh Fish #13019 + Fresh Fish #13019 + Fresh Fish #13019 + Fresh Fish #13019 | reward\_step reward\_step e, "Thank you!", 3 |
| event\_trade · 37 | state == "3" and Fresh Fish #13019 + Fresh Fish #13019 + Fresh Fish #13019 + Fresh Fish #13019 | reward\_step reward\_step e, "I'm going to need some rat ears now.", 4 |
| event\_trade · 39 | state == "4" and Giant Rat Ear #13050 + Giant Rat Ear #13050 + Giant Rat Ear #13050 + Giant Rat Ear #13050 | reward\_step reward\_step e, "Thank you!", 5 |
| event\_trade · 41 | state == "5" and Giant Rat Ear #13050 + Giant Rat Ear #13050 + Giant Rat Ear #13050 + Giant Rat Ear #13050 | reward\_step reward\_step e, "I'm going to need some bone chips now.", nil |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05816

**Dar Forager Lumun** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Forager_Lumun.lua)

NPC candidates 50114

**Inputs** · hail / exchange

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| exchange · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Forager_Lumun.lua#L10) Hmm, specimen, superior, quality, satchel, agree |
| exchange · - | — | AddEXP 150 |
| exchange · - | — | SummonItem variable reward |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Forager_Lumun.lua#L20) \[exchange\] · Nice, mountains, exchange, brings, offer, pains · question · variable |
| event\_say · 21 | e.message:findi("exchange") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Forager_Lumun.lua#L22) identical, unruined, versions, quality, always |
| event\_trade · 28>29 | is\_froglok(e) → Low Quality Cat Pelt #12084 + Low Quality Cat Pelt #12084 + Low Quality Cat Pelt #12084 | exchange exchange e, 12085 |
| event\_trade · 28>31 | is\_froglok(e) → Medium Quality Cat Pelt #12085 + Medium Quality Cat Pelt #12085 + Medium Quality Cat Pelt #12085 | exchange exchange e, 12086 |
| event\_trade · 28>33 | is\_froglok(e) → Low Quality Wolf Skin #13753 + Low Quality Wolf Skin #13753 + Low Quality Wolf Skin #13753 | exchange exchange e, 13754 |
| event\_trade · 28>35 | is\_froglok(e) → Medium Quality Wolf Skin #13754 + Medium Quality Wolf Skin #13754 + Medium Quality Wolf Skin #13754 | exchange exchange e, 13755 |
| event\_trade · 28>37 | is\_froglok(e) → Low Quality Bear Skin #13750 + Low Quality Bear Skin #13750 + Low Quality Bear Skin #13750 | exchange exchange e, 13751 |
| event\_trade · 28>39 | is\_froglok(e) → Medium Quality Bear Skin #13751 + Medium Quality Bear Skin #13751 + Medium Quality Bear Skin #13751 | exchange exchange e, 13752 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05799

**Dar Master Griblok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/%2523Dar_Master_Griblok.lua)

Empty file. No dialogue inferred.

## I05817

**Dar Strategist Guib** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Dar_Strategist_Guib.lua)

Empty file. No dialogue inferred.

## I05818

**Darfumpel Zirubbel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Darfumpel_Zirubbel.lua)

NPC candidates 50270

**Inputs** · hail / cut / repaired / hyacinth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Darfumpel_Zirubbel.lua#L7) \[cut / repaired\] · Darfumpel, proprietor, repaired, jeweler, jewelry, assist · greeting, question · variable |
| event\_say · 8 | e.message:findi("cut") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Darfumpel_Zirubbel.lua#L9) However, extraordinary, exceptional, gemcutting, technique, arrogant · request, question |
| event\_say · 10 | e.message:findi("repaired") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Darfumpel_Zirubbel.lua#L11) Although, jewelry, mundane, nominal, repair, keep |
| event\_say · 12 | e.message:findi("hyacinth") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Darfumpel_Zirubbel.lua#L13) Quite, 1000, Provide, shattered, technique, hyacinth, platinum, destroy · hunt, trade, question |
| event\_trade · 19 | Uncut Hyacinth #10191 + platinum 1000 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Darfumpel_Zirubbel.lua#L20) dabbled, leave, necro, quite, since · standing, question • SummonItem Faceted Hyacinth #10192 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05819

**David** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/David.lua)

NPC candidates 50232

**Inputs** · hail / bracers of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/David.lua#L7) \[Bracers of Ro\] · Bracers, righteous, gathered, nothing, welcome, keeper · greeting |
| event\_say · 8 | player:GetModCharacterFactionLevel(242) \< 25 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/David.lua#L9) \[honored member\] · Erudin, Deepwater, Knights, Lord, Weligon, Prexus, answers, honored, member, serve · directions |
| event\_say · 10 | e.message:findi("bracers of ro") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/David.lua#L11) Rathe, rewarded, elusive, masters, bracer, goblin · request |
| event\_trade · 17 | player:GetModCharacterFactionLevel(242) \> 24 and Deepwater Goblin Net #12311 + Deepwater Goblin Net #12311 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/David.lua#L18) \[Lord Searfire\] · Thomas, Lord, Searfire, components, bracer, forth, known, speak • SummonItem Mold of Ro Bracer #12301 • Faction Deepwater Knights #242 20 • Faction Clockwork Gnome (Race) #695 3 • Faction Heretics #265 -3 |
| event\_trade · 23 | player:GetModCharacterFactionLevel(242) \> 24 and Deepwater Goblin Net #12311 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/David.lua#L24) Two, Deepwater, required, goblin, nets • SummonItem Deepwater Goblin Net #12311 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05820

**Delila** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Delila.lua)

Empty file. No dialogue inferred.

## I05821

**Elisabeth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Elisabeth.lua)

NPC candidates 50233

**Inputs** · hail / greaves of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Elisabeth.lua#L7) \[Greaves of Ro\] · Greaves, Rathe, Mountains, recuperate, keeper, evils, feel, free · variable |
| event\_say · 8 | player:GetModCharacterFactionLevel(281) \< 25 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Elisabeth.lua#L9) \[I an honored member\] · Knights, Truth, Freeport, Hall, Thruth, Theron, Rolius, honored, venture, member, enter · directions, question |
| event\_say · 10 | e.message:findi("greaves of ro") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Elisabeth.lua#L11) Freeport, Rely, countryside, protection, terrorized, nightfall, tracking · request, directions |
| event\_trade · 17 | player:GetModCharacterFactionLevel(281) \> 24 and Nightfall Giant's Head #12313 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Elisabeth.lua#L18) \[Lord Searfire\] · Commonlands, Greaves, Thomas, Lord, Searfire, component, filled, giants, purged, final • SummonItem Mold of Ro Greaves #12303 • Faction Knights of Truth #281 20 • Faction Priests of Marr #362 4 • Faction Steel Warriors #311 2 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05822

**Exterminator Galub** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Exterminator_Galub.lua)

NPC candidates 50111

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Exterminator_Galub.lua#L7) Gukta, Recently, assistance, hatchlings, population, hatchling, brought · request, hunt, gratitude, greeting |
| event\_trade · 13 | Spiderling Eye #13253 + Spiderling Eye #13253 + Spiderling Eye #13253 + Spiderling Eye #13253 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Exterminator_Galub.lua#L14) exterminate, spiders · gratitude • Faction Protectors of Gukta #1709 10 • AddEXP 5 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05823

**Fipnoc Birribit** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua)

NPC candidates 50275

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Fipnoc_Birribit.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05824

**Gaz Master Shargnol** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Gaz_Master_Shargnol.lua)

Empty file. No dialogue inferred.

## I05825

**Glaron the Wicked** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Glaron_the_Wicked.lua)

NPC candidates 50053

**Inputs** · hail / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Glaron_the_Wicked.lua#L8) blessing, fulfill, impress, masters, cause · question |
| event\_say · 9 | e.message:findi("task") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Glaron_the_Wicked.lua#L10) wicked-looking, brandishes, dagger, bone • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Glaron_the_Wicked.lua#L11) Woe, Envy, End, Marr's, festering, follower, scorched, called, blade · request |
| event\_trade · 17 | Marr's Promise #1675 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Glaron_the_Wicked.lua#L18) Hahahah, Even, master, fool · request, standing, conflict • SummonItem Obsidian Pebble #1669 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05826

**Guard Gruilka** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Gruilka.lua)

NPC candidates 50068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Gruilka.lua#L6) Time · conflict · variable |
| event\_aggro · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Gruilka.lua#L12-L16) Norrath, affront, insult, really, senses, hate · variable |
| event\_death\_complete · - | — | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Gruilka.lua#L20) comrades, avenge, death · hunt, conflict |

## I05827

**Guard Shiznak** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Shiznak.lua)

NPC candidates 50069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Shiznak.lua#L6) Time · conflict · variable |
| event\_aggro · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Shiznak.lua#L11) place, realm · variable |
| event\_death\_complete · - | — | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Guard_Shiznak.lua#L15) comrades, avenge, death · hunt, conflict |

## I05828

**Hasten Bootstrutter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua)

NPC candidates 50320

**Inputs** · hail / journeyman boot / rare trade / shadowed rapier / ring of the ancients

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua#L11) Stopped, Greet, Hmm, Speak, business · question |
| event\_say · 12 | e.message:findi("journeyman boot") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua#L13) \[rare trade\] · Journeyman's, Extra, disintegrate, possibly, boots, taken, trade · directions, question |
| event\_say · 14 | e.message:findi("rare trade") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua#L15) \[shadowed rapier / ring of the ancients\] · Three, 3250, journeyman, ancients, shadowed, rapier, things · trade |
| event\_say · 16 | e.message:findi("shadowed rapier") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua#L17) Shadowed, Invisible, Seek, appeared, rapier, return, haste, items · request, directions |
| event\_say · 18 | e.message:findi("ring of the ancients") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua#L19) Ancient, Long, Seek, ancients, cyclopes, crafted, cyclops, island · request, directions |
| event\_trade · 26 | Ring of the Ancients #12268 + Shadowed Rapier #7100 + gold 3250 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua#L27) journeyman, boots, trade, fast, rich • QuestReward Journeyman's Boots #2300 · XP 1250 · coin 0c 0s 0g 0p |
| event\_trade · 29 | e.trade.item1 == 12268 or e.trade.item2 == 12268 or e.trade.item3 == 12268 or e.trade.item4 == 12268 or e.trade.item1 == 7100 or e.trade.item2 == 7100 or e.trade.item3 == 7100 or e.trade.item4 == 7100 or (e.trade.gold or 0) \> 0 or (e.trade.platinum or 0) \> 0 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Hasten_Bootstrutter.lua#L32) Trade, Ring, Ancients, Shadowed, Rapier, 3250, Gold, Coins, Journeyman, Boots, hands, hold, wear · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05829

**High Seer Flogk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/High_Seer_Flogk.lua)

Empty file. No dialogue inferred.

## I05830

**Innkeep Serge** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Innkeep_Serge.lua)

NPC candidates 50254

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Innkeep_Serge.lua#L6) Rathe, Mountains, hideaway, welcome · greeting |

## I05831

**Innkeep Troy** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Innkeep_Troy.lua)

NPC candidates 50253

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Innkeep_Troy.lua#L6) Rathe, Mountains, hideaway, welcome · greeting |

## I05800

**Jin Master Sergug** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/%2523Jin_Master_Sergug.lua)

Empty file. No dialogue inferred.

## I05832

**Karam Dragonforge** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua)

NPC candidates 50269

**Inputs** · hail / smith / white dragonscale cloak / fiancee / wedding ring / present / red dragonscale armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L7) \[smith\] · interested, materials, platemail, welcome, dragon · greeting |
| event\_say · 8 | e.message:findi("smith") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L9) \[white dragonscale cloak / red dragonscale armor\] · Dragon, dragonscale, interested, terrific, variants, colored |
| event\_say · 10 | e.message:findi("white dragonscale cloak") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L11) \[fiancee / wedding ring / present\] · Hrmmm, dragonscale, footwork, fashion, fiancee, neither · request, question |
| event\_say · 12 | e.message:findi("fiancee") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L13) Long, Between, arm-wrestling, similarly, existing, colored, dwarven · directions, conflict |
| event\_say · 14 | e.message:findi("wedding ring") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L15) anything, platinum, diamond, propose, wedding · trade |
| event\_say · 16 | e.message:findi("present") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L17) exquisitely, complement, necklace, platinum, sapphire · trade |
| event\_say · 18 | e.message:findi("red dragonscale armor") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L19) Heck, 1000, returning, platinum, swirling, bargain, fiancee · request, trade, question |
| event\_trade · 25 | player:GetFaction(NPC) \> 5 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L26) dragon-scale, trust, work · standing |
| event\_trade · 27 | Platinum Diamond Wedding Ring #14707 + Black Sapphire Platinum Necklace #14703 + White Dragon Hide #9240 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L28) dragonscale, exquisite, gorgeous, necklace, promised • SummonItem White Dragonscale Cloak #11603 |
| event\_trade · 30 | Red Dragon Scales #11622 + Vial of Swirling Smoke #14402 + platinum 1000 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Karam_Dragonforge.lua#L31) Wonderful, Isn't, Love, Red, Dragonscale, Armor, Farewell, instantly, fiance, grand, done · question • SummonItem Red Dragonscale Armor #11623 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05833

**Kazzel D-Leryt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua)

NPC candidates 50272

**Inputs** · hail / jeweler / darfumpel / blood of xenyari

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L7) \[jeweler\] · Finally, Apparently, faceting, capable, fragile, jeweler, magical · standing, question |
| event\_say · 8 | e.message:findi("jeweler") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L9) \[Darfumpel / blood of Xenyari\] · 2000, Darfumpel, Xenyari, darkness, necklace, platinum, crystal, deposit · request, trade, conflict |
| event\_say · 10 | e.message:findi("darfumpel") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L11) Darfumpel, Rathe, Mountains, Speak, affiliation, apparently, gemcutting, necromancy, shopkeeper · trade |
| event\_say · 12 | e.message:findi("blood of xenyari") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L13) Xenyari, Rather, willingly, darkness, inhabits, droplet, herself · request, conflict |
| event\_trade · 19 | Faceted Hyacinth #10192 + White Gold Necklace #10147 + Crystalline Orb #10218 + Bloodied Piece of Parchment #10196 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L20) Xenyari, another, cunning, fashion, enjoy', telesm · question • SummonItem Faceted Hyacinth Telesm #10193 |
| event\_trade · 22 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(50335) and Pulsating Hyacinth Telesm #10194 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L24) servitude, heartily, whispers, expired, laughs · gratitude • AddEXP 25000 • unique\_spawn a\_monstrous\_zombie · 50335, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 27 | Monstrous Zombie Heart #10197 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L28) Umm, Certainly, Bye, agreement, services, payment, playing, joking • SummonItem Spell: Life Leech #15692 • AddEXP 25000 |
| event\_trade · 31 | not e.trade.item1.valid and platinum 2000 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Kazzel_D-Leryt.lua#L32) jeweler, master, return, items, three · request · variable • SummonItem Uncut Hyacinth #10191 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05801

**Kor Master Gloorg** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/%2523Kor_Master_Gloorg.lua)

Empty file. No dialogue inferred.

## I05834

**Lianna Ferasa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Lianna_Ferasa.lua)

NPC candidates 50262

**Inputs** · regis / killed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("regis") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Lianna_Ferasa.lua#L7) \[killed\] · Regis, Zahal, Vile, enslaved, killed, love, soul, true |
| event\_say · 8 | e.message:findi("killed") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Lianna_Ferasa.lua#L9) North, Karana, Zahal, Regis, northern, killed, regis', flute, place · request, hunt, directions |
| event\_trade · 15 | Lianna's Flute #13899 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Lianna_Ferasa.lua#L16) setting, memory, spirit, alive, free · gratitude • SummonItem Icon of the Reverent #19010 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05835

**Marianna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Marianna.lua)

NPC candidates 50076

**Inputs** · hail / vambraces of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Marianna.lua#L7) \[Vambraces of Ro\] · Rodcet, Nife, Vambraces, welcomes, keeper, noble, camp |
| event\_say · 8 | player:GetModCharacterFactionLevel(341) \< 25 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Marianna.lua#L9) \[I an honored member\] · Rodcet, Nife, Qeynos, Temple, Life, High, Priestess, Jhanda, responds, honored, venture, member, serve · directions, question |
| event\_say · 10 | e.message:findi("vambraces of ro") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Marianna.lua#L11) Temple, Life, Qeynos, Hills, Kill, performed, infected, portions, offered, turning · request, hunt |
| event\_trade · 17 | player:GetModCharacterFactionLevel(341) \> 24 and Rotten Shark Meat #12310 + Rotten Shark Meat #12310 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Marianna.lua#L18) \[Lord Searfire\] · Vambracers, Thomas, Lord, Searfire, component, final, mold • SummonItem Mold of Ro Vambrace #12300 • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05836

**Master Scribe Uklo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Master_Scribe_Uklo.lua)

Empty file. No dialogue inferred.

## I05837

**Memory of Chalex** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Memory_of_Chalex.lua)

Empty file. No dialogue inferred.

## I05838

**Nemeen Pekasr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua)

NPC candidates 50274

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nemeen_Pekasr.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05839

**Nicholas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua)

NPC candidates 50075

**Inputs** · hail / boots of ro / orc onslaught / blue orc / odd druid / chalice of conquest \| candle of bravery / orc remnants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L7) \[Boots of Ro\] · Boots, righteousness, paladins, friend, keeper, watch · greeting |
| event\_say · 8 | e.message:findi("boots of ro") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L9) Boots, Faydwer, Seek, detailed, smithing, ancient, brazen, called · request, directions |
| event\_say · 10 | e.message:findi("orc onslaught") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L11) \[blue orc / Chalice of Conquest\] · Chalice, Conquest, attempted, opportune, frequent, repelled, believe |
| event\_say · 12 | e.message:findi("blue orc") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L13) \[orc remnants\] · Lake, Rathetear, Apparently, following, lifeless, paladins, remnants, returned · standing |
| event\_say · 14 | e.message:findi("odd druid") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L15) \[Candle of Bravery\] · Candle, Bravery, Long, candlestick, mountains, remember, attempt, plagued |
| event\_say · 16 | e.message:findi("chalice of conquest") or e.message:findi("candle of bravery") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L17) \[orc onslaught / odd druid\] · Sir, Dru, Kaladim, candlestick, possession, mountains, onslaught, retrieve • SummonItem Stem of Candlestick #12276 |
| event\_say · 19 | e.message:findi("orc remnants") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L20) Klunga, Cauldron, Lake, Rathe, green-skinned, worthless, bracelet, advise, course • SummonItem Klunga's Bracelet #12280 |
| event\_trade · 27 | Kilij Plans #12206 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Nicholas.lua#L28) \[Lord Searfire\] · Boots, Thomas, Ask, Lord, Searfire, Brell, component, legend, final, kilij, speak • SummonItem Mold of Ro Boots #12304 • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • AddEXP 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05861

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/player.lua)

Empty file. No dialogue inferred.

## I05840

**Rambling Sphinx Spiritservant** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Rambling_Sphinx_Spiritservant.lua)

NPC candidates 50326

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Rambling_Sphinx_Spiritservant.lua#L8) rushes, toward, dark, glow |
| event\_death\_complete · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Rambling_Sphinx_Spiritservant.lua#L12) extinguished, incoherently, babbles, eyes, glow |
| event\_death\_complete · - | — | spawn2 Zazamoukh · 50230, 0, 0, -3241, 3550, 39, 1224 |

## I05841

**Raving Sphinx Spiritservant** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Raving_Sphinx_Spiritservant.lua)

NPC candidates 50327

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Raving_Sphinx_Spiritservant.lua#L8) rushes, toward, dark, glow |
| event\_death\_complete · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Raving_Sphinx_Spiritservant.lua#L12) extinguished, incoherently, babbles, eyes, glow |
| event\_death\_complete · - | — | spawn2 Ankhefenmut · 50231, 0, 0, -3304, 3476, 28, 1180 |

## I05842

**Scribe Figglebog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Scribe_Figglebog.lua)

NPC candidates 50122

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Scribe_Figglebog.lua#L7) anything, welcome, browse, store, wares · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05843

**Scribe Flogglebig** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Scribe_Flogglebig.lua)

NPC candidates 50121

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Scribe_Flogglebig.lua#L7) anything, welcome, browse, store, wares · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05844

**Sentry Joanna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Sentry_Joanna.lua)

NPC candidates 50235

**Inputs** · hail / gauntlets of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Sentry_Joanna.lua#L7) \[Gauntlets of Ro\] · Love, Seek, Gauntlets, passion, friend, safety, offer, camp · directions, question |
| event\_say · 8 | e.message:findi("gauntlets of ro") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Sentry_Joanna.lua#L9) Erollisi, Marr, Sentry, Alechin, Qeynos, Release, journeyed, travelers, complete, innocent, werewolf · request, hunt |
| event\_trade · 15 | Locket #12312 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Sentry_Joanna.lua#L16) \[Lord Searfire\] · Thomas, Lord, Searfire, information, gauntlets, promised, friend, speak · gratitude • SummonItem Mold of Ro Gauntlets #12302 • Faction Knights of Truth #281 1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05802

**Shin Master Grubbus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/%2523Shin_Master_Grubbus.lua)

Empty file. No dialogue inferred.

## I05845

**Solvedi Aldeberan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Solvedi_Aldeberan.lua)

NPC candidates 50333

**Inputs** · hail / defilers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Solvedi_Aldeberan.lua#L7) \[defilers\] · Rathe, Unkempt, Druids, forestwalker, diligence, prejudice, defilers, preserve · greeting |
| event\_say · 8 | e.message:findi("defilers") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Solvedi_Aldeberan.lua#L9) Groi, Gutblade, South, Karana, Slay, Lionhide, Backpack, Timbur, Tiny, North, Laceless, Sandal, eradication, loathsome · request, hunt, directions, trade |
| event\_trade · 15 | Giant Laceless Sandal #9352 + Lionhide Backpack #17350 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Solvedi_Aldeberan.lua#L16) promised, blade, done • SummonItem Solvedi Scimitar #5378 • AddEXP 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05846

**Soulbinder Zlippi** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Soulbinder_Zlippi.lua)

See the source for control flow or shared behavior.

## I05847

**Sugal the Fist** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Sugal_the_Fist.lua)

Empty file. No dialogue inferred.

## I05848

**Tabien the Goodly** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tabien_the_Goodly.lua)

NPC candidates 50276

**Inputs** · hail / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tabien_the_Goodly.lua#L8) Marr, Mithaniel, complete, patron, task · gratitude · variable |
| event\_say · 9 | e.message:findi("task") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tabien_the_Goodly.lua#L10) battered, displays, shield • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tabien_the_Goodly.lua#L11) Marr's, Promise, Bertoxxulous, patriarch, stopped, shield, false, known |
| event\_trade · 17 | Woe #1676 + Envy #1677 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tabien_the_Goodly.lua#L18) Mithaniel, Glaron, terrible, reign, sent · request, gratitude • SummonItem Marble Pebble #1670 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05862

**tainted hill giant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/tainted_hill_giant.lua)

NPC candidates 50304

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_hill\_giant · 50322, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I05849

**Thomas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua)

NPC candidates 50236

**Inputs** · hail / seek the sacred molds / ronium / helm of ro / lord searfire

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | player:GetModCharacterFactionLevel(280) \< 25 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L7) Qeynos, Temple, Thunder, nobility, venture, fully, prove, trust · directions, standing |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L9) \[seek the sacred molds\] · Ours, righteousness, gathered, happened, paladins, crusade · directions, greeting, question |
| event\_say · 10 | e.message:findi("seek the sacred molds") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L11) \[Helm of Ro\] · Helm, breastplates, themselves, gauntlets, vambraces, bracers · directions |
| event\_say · 12 | e.message:findi("ronium") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L13) \[Lord Searfire\] · Lord, Searfire, created, formula, metals, alloy, knows |
| event\_say · 14 | e.message:findi("helm of ro") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L15) Helm, Seek, Fetch, demonstrate, encountered, creatures, dangerous, cyclopes · request, hunt, directions |
| event\_say · 16 | e.message:findi("lord searfire") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L17) \[ronium\] · Lord, Searfire, Solusek, Armor, component, forging, called, hidden, master |
| event\_trade · 23 | player:GetModCharacterFactionLevel(280) \> 24 and Cyclops skull #12308 + Cyclops skull #12308 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L24) \[Lord Searfire / ronium\] · Karana, Helm, Lord, Searfire, blacksmith, component, fashioned, complete, yourself · directions • SummonItem Mold of Ro Helm #12298 • Faction Knights of Thunder #280 20 • Faction Bloodsabers #221 -20 • Faction Priests of Life #341 15 • Faction Guards of Qeynos #262 15 |
| event\_trade · 30 | player:GetModCharacterFactionLevel(280) \> 24 and Cyclops skull #12308 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Thomas.lua#L31) cyclops, called, skulls • SummonItem Cyclops skull #12308 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05850

**Tibrinn Ember** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tibrinn_Ember.lua)

NPC candidates 50197

**Inputs** · hail / conflict

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tibrinn_Ember.lua#L7) \[conflict\] · Tibrinn, Ember, Unkempt, Druid, Aid, polluters, conflict, against, forest, friend · gratitude |
| event\_say · 8 | e.message:findi("conflict") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tibrinn_Ember.lua#L9) Grazhak, Berzerker, Slay, Mithril, Plated, Girth, King, Xorbb, Dispatch, Slime, Crystal, Staff, mountains, brothers · request, hunt, gratitude |
| event\_trade · 15 | Mithril Plated Girth #4310 + Slime Crystal Staff #6335 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Tibrinn_Ember.lua#L16) reward, deeds, done · gratitude • SummonItem Sap Sheen Staff #6364 • AddEXP 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05851

**Troll Captain Krignok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Troll_Captain_Krignok.lua)

Empty file. No dialogue inferred.

## I05852

**Undead Troll Marauder** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Undead_Troll_Marauder.lua)

Empty file. No dialogue inferred.

## I05853

**Warrior Spirit Chalex** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Warrior_Spirit_Chalex.lua)

Empty file. No dialogue inferred.

## I05854

**Xenyari Lisariel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Xenyari_Lisariel.lua)

NPC candidates 50271

**Inputs** · hail / prickly pear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Xenyari_Lisariel.lua#L7) Permafrost, Sigh, insatiable, craving, prickly, pear, wish · greeting · variable |
| event\_say · 8 | e.message:findi("prickly pear") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Xenyari_Lisariel.lua#L9) Prickly, Permafrost, druids, pears, love · standing, question |
| event\_trade · 15 | Prickly Pear #10195 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Xenyari_Lisariel.lua#L16) Prickly, Sigh, appreciate, bleeding, getting, needles, moment · gratitude, question • SummonItem Bloodied Piece of Parchment #10196 • AddEXP 1000 |
| event\_trade · 19 | Faceted Hyacinth Telesm #10193 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Xenyari_Lisariel.lua#L20) pulsating, bounces, leaving, vibrant, begins • depop\_with\_timer • SummonItem Pulsating Hyacinth Telesm #10194 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05855

**Yilbit Gerbigo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua)

NPC candidates 50108

**Inputs** · hail / business / mistmoore / assistance / look into this

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | player.RaceName == "Froglok" or fac \< 5 → e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L9) \[business\] · Salutations, business, drink |
| event\_say · 7>10 | player.RaceName == "Froglok" or fac \< 5 → e.message:findi("business") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L11) Marr's, Paladins, Freeport, Let's, delivered, teachings, document, follower, assist • [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L12) begins, scroll, read • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L13) \[Mistmoore\] · Hmm, Interesting, Most, Castle, Mistmoore, unfortunate, heard · question |
| event\_say · 7>14 | player.RaceName == "Froglok" or fac \< 5 → e.message:findi("mistmoore") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L15) \[assistance\] · Faydwer, According, Sir, Bronthas, Paladin, Marr, Castle, Mistmoore, Rumors, Lord, Still, Truth, Paladins, Freeport · directions |
| event\_say · 7>16 | player.RaceName == "Froglok" or fac \< 5 → e.message:findi("assistance") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L17) \[look into this\] · Sir, Bronthas, Trolls, Shin, Master, Grubbus, happened, recruits, training, however, venture · directions, question |
| event\_say · 7>18 | player.RaceName == "Froglok" or fac \< 5 → e.message:findi("look into this") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L19) Marr, However, Sir, Bronthas's, Marr's, apparently, completing, blessing, follower, remains · request, directions, gratitude |
| event\_say · 21 | otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L22) Hmm, exactly, trust · standing · variable |
| event\_trade · 30>31 | player.RaceName == "Froglok" or fac \< 5 → ? #55035 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L32) Sir, Bronthas, remarkable, actually, promised, remains, burial · gratitude, question • Faction Guktan Elders #1718 10 • Faction Protectors of Gukta #1709 10 • Faction High Council of Gukta #1716 10 • Faction Lorekeepers of Gukta #1717 10 • QuestReward ? #55036 · XP 1750000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | otherwise | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Yilbit_Gerbigo.lua#L40) Hmm, exactly, trust · standing · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05856

**Ytyrs the Reborn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Ytyrs_the_Reborn.lua)

NPC candidates 50340

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Ytyrs\_Reborn · 50346, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I05803

**Yun Master Arglug** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/%2523Yun_Master_Arglug.lua)

Empty file. No dialogue inferred.

## I05857

**Zazamoukh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rathemtn/Zazamoukh.lua)

Empty file. No dialogue inferred.


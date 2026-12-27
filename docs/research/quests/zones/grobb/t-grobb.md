# Grobb · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#t01528) · [a skeleton](#t01487) · [a skeleton](#t01489) · [a skeleton](#t01529) · [Basher Avisk](#t01490) · [Basher Banzuk](#t01491) · [Basher Bibeka](#t01492) · [Basher Bugak](#t01493) · [Basher Gamuk](#t01494) · [Basher Ganbaku](#t01495) · [Basher Glaum](#t01496) · [Basher Gobzin](#t01497) · [Basher Gubaku](#t01498) · [Basher Kankuk](#t01499) · [Basher Kigak](#t01500) · [Basher Kumek](#t01501) · [Basher Nagkuma](#t01502) · [Basher Nanrum](#t01503) · [Basher Rakguk](#t01504) · [Basher Razbaz](#t01505) · [Basher Roruma](#t01506) · [Basher Scintok](#t01507) · [Basher Stizik](#t01508) · [Basher Sutok](#t01509) · [Basher Thintan](#t01510) · [Basher Uvgin](#t01511) · [Basher Wisthak](#t01512) · [Basher Zabaak](#t01513) · [Basher Zazluk](#t01514) · [Bregna](#t01515) · [Carver Cagrek](#t01516) · [Gardunk](#t01488) · [Gargh](#t01517) · [Hergor](#t01518) · [Hukulk](#t01519) · [Kaglari](#t01520) · [Kragia](#t01521) · [Ranjor](#t01522) · [Rasrok the Blotched](#t01523) · [Savarixsa Zexus](#t01524) · [Soulbinder Snog](#t01525) · [Treskar](#t01526) · [Urako](#t01527)

## T01528

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_prisoner.lua)

NPC candidates 52047

**Inputs** · hail / glib sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_prisoner.lua#L3) Rrrribit, eaten |
| event\_say · 4 | e.message:findi("glib sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_prisoner.lua#L5) Liessss, Groakk, necklace, believe, basher, proof · request |
| event\_trade · 11 | Intestine Necklace #13311 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_prisoner.lua#L12) Groak, Grooakk, Grikk, Innothule, delicacy, precious, brother, contact, forager · request, conflict • QuestReward Empty Vial #13375 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 14 | Ochre Liquid #13376 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_prisoner.lua#L15) Grooak, Marda's, Farewell, information, handy, done, soon · gratitude • QuestReward pool Tattered Note #18884 \| A Tattered Cloth Note #18885 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01487

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23%23a_skeleton.lua)

NPC candidates 52126

**Inputs** · hail / back to the closet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23%23a_skeleton.lua#L3) Love, Tabaz, minstrel, between, supreme, except, above |
| event\_say · 4>5 | e.message:findi("back to the closet") → player:GetFactionValue(NPC) \>= 200 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23%23a_skeleton.lua#L6) Back, instrument, lizardman, friends, promise, closet · request, question |
| event\_say · 4>7 | e.message:findi("back to the closet") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23%23a_skeleton.lua#L8) You're, Darkones, stronger, yourself, masters, prove |
| event\_say · 4>9 | e.message:findi("back to the closet") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23%23a_skeleton.lua#L10) Darkones, masters, assist, friend, rather, dead |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23%23a_skeleton.lua#L17) lizardman, fifes, scout, four |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 200 and Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23%23a_skeleton.lua#L20) Let's, lizards, finish, hoping, kinda, deal • QuestReward The Minstrel #12216 · XP 25 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01489

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23a_skeleton.lua)

NPC candidates 46220, 52125

**Inputs** · hail / back to the closet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23a_skeleton.lua#L3) Step, butcher, fileted, best, next, seen · question |
| event\_say · 4>5 | e.message:findi("back to the closet") → player:GetFactionValue(NPC) \>= 200 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23a_skeleton.lua#L6) Darn, quarters, starting, butcher, cramped, gladly · directions |
| event\_say · 4>7 | e.message:findi("back to the closet") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23a_skeleton.lua#L8) You're, Darkones, stronger, yourself, masters, prove |
| event\_say · 4>9 | e.message:findi("back to the closet") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23a_skeleton.lua#L10) Darkones, masters, assist, friend, rather, dead |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 200 and Ogre Butcher Apron #12217 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23a_skeleton.lua#L19) \[where the Captain\] · Lets, Captain, Basher, Sklama, bonehead, spotted, called, moving, roomie · gratitude • QuestReward The Butcher #12214 · XP 25 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01529

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_skeleton.lua)

NPC candidates 52056

**Inputs** · hail / back to the closet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_skeleton.lua#L3) Sorry, Nothing, Maybe, later, sell · trade |
| event\_say · 4>5 | e.message:findi("back to the closet") → player:GetFactionValue(NPC) \>= 200 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_skeleton.lua#L6) Back, mittens, closet, oven, pair · question |
| event\_say · 4>7 | e.message:findi("back to the closet") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_skeleton.lua#L8) You're, Darkones, stronger, yourself, masters, prove |
| event\_say · 4>9 | e.message:findi("back to the closet") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_skeleton.lua#L10) Darkones, masters, assist, friend, rather, dead |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 200 and Grobb Oven Mittens #12211 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/a_skeleton.lua#L19) \[where the skeleton\] · Oven, Kinda, Lets, Nanrum, overheard, skeleton, burning, butcher, mittens · question • QuestReward The Baker #12213 · XP 25 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01490

**Basher Avisk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua)

NPC candidates 52002

**Inputs** · hail / minstrel / armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L3) Ranjor, Gud, shaddernites, guardian, spore, gets, rids |
| event\_say · 4 | e.message:findi("minstrel") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L5) Dere, Basher, Ganbaku, skeleton, singing, stewpid, high, post • unique\_spawn ##a\_skeleton · 52126, 0, 0, -107, 194, 46.6, 64 |
| event\_say · 7 | e.message:findi("armor") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L8) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 9 | e.message:findi("warrior guild") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L10) Grobb, entrance, warriors, bashers, close |
| event\_say · 11 | e.message:findi("supplies") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L12) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 13 | e.message:findi("bank") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L14) Back, bank, rear · directions |
| event\_say · 15 | e.message:findi("tavern") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L16) Gunthak's, Belch, entrance, toward |
| event\_say · 17 | e.message:findi("food") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L18) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 19 | e.message:findi("shaman guild") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L20) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 21 | e.message:findi("darkone") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L22) Darkones, Shaman, Grobb, found |
| event\_say · 23 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L24) Rocks, Grobb, ground, inside · directions |
| event\_say · 25 | e.message:findi("shadowknight guild") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Avisk.lua#L26) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01491

**Basher Banzuk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua)

NPC candidates 52003

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Banzuk.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01492

**Basher Bibeka** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua)

NPC candidates 52004

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bibeka.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01493

**Basher Bugak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua)

NPC candidates 52005

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Bugak.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01494

**Basher Gamuk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua)

NPC candidates 52006

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gamuk.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01495

**Basher Ganbaku** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua)

NPC candidates 52123

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Ganbaku.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01496

**Basher Glaum** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua)

NPC candidates 52007

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Glaum.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01497

**Basher Gobzin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua)

NPC candidates 52008

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gobzin.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01498

**Basher Gubaku** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua)

NPC candidates 52112

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Gubaku.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01499

**Basher Kankuk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua)

NPC candidates 52009

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kankuk.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01500

**Basher Kigak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua)

NPC candidates 52114

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kigak.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01501

**Basher Kumek** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua)

NPC candidates 52010

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Kumek.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01502

**Basher Nagkuma** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua)

NPC candidates 52011

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nagkuma.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01503

**Basher Nanrum** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua)

NPC candidates 52012

**Inputs** · hail / skeleton / job / armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L7) \[job\] · Peh, Basher, Nanrum, Heh, Hmm, weakling, wanted, mebbe, tinks, works · question · variable |
| event\_say · 8 | e.message:findi("skeleton") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L9) Yeah, Cleaver, butcher, sumting, bone, tink • unique\_spawn #a\_skeleton · 52125, 0, 0, -466, 361, 9.8, 41 |
| event\_say · 11 | e.message:findi("job") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L12) Nanrum, Dem, burneded, wanteded, giveded, patrols, thingie · variable |
| event\_say · 13 | e.message:findi("armor") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L14) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 15 | e.message:findi("warrior guild") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L16) Grobb, entrance, warriors, bashers, close |
| event\_say · 17 | e.message:findi("supplies") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L18) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 19 | e.message:findi("bank") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L20) Back, bank, rear · directions |
| event\_say · 21 | e.message:findi("tavern") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L22) Gunthak's, Belch, entrance, toward |
| event\_say · 23 | e.message:findi("food") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L24) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 25 | e.message:findi("shaman guild") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L26) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 27 | e.message:findi("darkone") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L28) Darkones, Shaman, Grobb, found |
| event\_say · 29 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L30) Rocks, Grobb, ground, inside · directions |
| event\_say · 31 | e.message:findi("shadowknight guild") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L32) Shadowknights, Knightkeep, middle, guild, side · directions |
| event\_trade · - | — | [L38 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L38) eyeballses, askeded, needs, shiny, three · request |
| event\_trade · 40 | Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Nanrum.lua#L41) Heh, eyeballses, shinies, always, didn't, shiny • Faction Da Bashers #235 1 • Faction Broken Skull Clan #222 -1 • QuestReward pool Brass Earring #10351 \| Cat's Eye Agate #10026 \| Chunk of Metal Ore #10060 \| Hematite #10018 \| Silver Earring #10006 \| Turquoise #10017 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01504

**Basher Rakguk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua)

NPC candidates 52013

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Rakguk.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01505

**Basher Razbaz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua)

NPC candidates 52014

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Razbaz.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01506

**Basher Roruma** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua)

NPC candidates 52015

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Roruma.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01507

**Basher Scintok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua)

NPC candidates 52115

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Scintok.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01508

**Basher Stizik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua)

NPC candidates 52016

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Stizik.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01509

**Basher Sutok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua)

NPC candidates 52017

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Sutok.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01510

**Basher Thintan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua)

NPC candidates 52116

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Thintan.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01511

**Basher Uvgin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua)

NPC candidates 52018

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Uvgin.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01512

**Basher Wisthak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua)

NPC candidates 52019

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Wisthak.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01513

**Basher Zabaak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua)

NPC candidates 52020

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zabaak.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01514

**Basher Zazluk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua)

NPC candidates 52091

**Inputs** · armor / warrior guild / supplies / bank / tavern / food / shaman guild / darkone / inn \| rest \| sleep / shadowknight guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L3) Chain, Krung's, Clubs, Junk, Grobb, leather, center, inside, plate · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L5) Grobb, entrance, warriors, bashers, close |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L7) Entrance, Gunthak's, Belch, inside, toward, front · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L9) Back, bank, rear · directions |
| event\_say · 10 | e.message:findi("tavern") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L11) Gunthak's, Belch, entrance, toward |
| event\_say · 12 | e.message:findi("food") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L13) Gunthak's, Belch, entrance, hungry, side · directions |
| event\_say · 14 | e.message:findi("shaman guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L15) Shaman, Grobb, Darkones, Back, Carver, towards, called · directions |
| event\_say · 16 | e.message:findi("darkone") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L17) Darkones, Shaman, Grobb, found |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L19) Rocks, Grobb, ground, inside · directions |
| event\_say · 20 | e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Basher_Zazluk.lua#L21) Shadowknights, Knightkeep, middle, guild, side · directions |

## T01515

**Bregna** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Bregna.lua)

NPC candidates 52023

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Bregna.lua#L7) \[help\] · Innoruuk, Hate, None, Him, Dis, follower, bicious, brings, follow, spread · greeting, question · variable |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Bregna.lua#L9) Darkone, frend · conflict |
| event\_say · 11>12 | e.message:findi("help") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Bregna.lua#L13) Neriak, Dark, Deathfist, Clan, Say, Dey, Shows, Brings, cen-tu-ri-ons, organize, slashed, trubble, called |
| event\_say · 11>14 | e.message:findi("help") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Bregna.lua#L15) Darkone, frend · conflict |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 0 and Deathfist Slashed Belt #13916 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Bregna.lua#L23) Dat, Takes, Him, hateful, prouds, starts, lerns, tings • Faction Dark Ones #237 5 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • QuestReward Spell: Spirit Pouch #15272 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · 28 | A Blood Raven Tailfeather #26632 + A Wrulon Claw #26640 + Arachnae Fangs #29921 + Swirling Banshee Essence #26662 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Bregna.lua#L29) Dis, Garuuk, Methanks, Tanks, talkin', helped, you've, knows, note • Faction Dark Ones #237 10 • Faction Shadowknights of Night Keep #308 2 • Faction Frogloks of Guk #251 -1 • QuestReward Troll Receipt #28740 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01516

**Carver Cagrek** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua)

NPC candidates 52024

**Inputs** · hail / fungus dung pie / oven mitten / hehe meat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L4) \[meat\] · Away, Cagrek, Grobb, Trolls, Dey, complains, pris'ners, complain, special, better · standing, question |
| event\_say · 5 | e.message:findi("fungus dung pie") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L6) Him, Yooz, Cagrek, Dey, Gets, mushrooms, carefuls, sumtimes, anudder, aparts · question |
| event\_say · 7 | e.message:findi("oven mitten") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L8) Oven, Whut, Grobb, froglok, mittens, brings, tinkin, gives · trade, question |
| event\_say · 9 | e.message:findi("hehe meat") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L10) Mes, Gos, Cagrek, Grobb, Cleaver, honeraree, butter, carver, recipe, twenny · question · variable |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L16) mushrooms, needs, spore, four |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L17) Yous, maroon, recipe, three, hehe, meat · request |
| event\_trade · - | — | [L18 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L18) froglok, mittens, gives, meats, three · trade |
| event\_trade · 20 | A Spore Mushroom #12191 + A Spore Mushroom #12191 + A Spore Mushroom #12191 + A Spore Mushroom #12191 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L21) Gud, Enjoys, already, founds, fungus, dung, made • Faction Da Bashers #235 5 • Faction Broken Skull Clan #222 -1 • QuestReward Fungus Spore Pie #12210 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Froglok Meat #13409 + Froglok Meat #13409 + Froglok Meat #13409 + gold 10 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L26) Bouts, Grobb, Dey, everyting, mittens, stuff, gets, keep • Faction Da Bashers #235 2 • Faction Broken Skull Clan #222 -1 • QuestReward Grobb Oven Mittens #12211 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | HEHE Meat #13368 + HEHE Meat #13368 + HEHE Meat #13368 + A Tattered Recipe #18940 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Carver_Cagrek.lua#L31) Finally, Cagrek, Yous, Mes, Grobb, cleaver, getting, carver, deputy, smarts · request, question • Faction Da Bashers #235 30 • Faction Broken Skull Clan #222 -4 • QuestReward Grobb Cleaver #5413 · XP 20000 · coin 0c 0s 0g 3p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01488

**Gardunk** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23Gardunk.lua)

NPC candidates 52121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | A tattered note #18845 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/%23Gardunk.lua#L6) Wear, Dark, Ones, Gargh, alligator, brodder, devour, enemy, fight • Faction Dark Ones #237 15 • Faction Shadowknights of Night Keep #308 3 • Faction Frogloks of Guk #251 -2 • QuestReward Molding Tunic\* #13576 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01517

**Gargh** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua)

NPC candidates 52076

**Inputs** · hail / friend.\* gardunk / ready to start / animals / alligator / training / one more task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L3) \[friend of Gardunk\] · Gardunk, Meez, friend · question |
| event\_say · 4>5 | e.message:findi("friend.\* gardunk") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L6) \[ready to start\] · Dat, Meez, Dominate, Strike, alligator, enemies, comin', fight, heart · question |
| event\_say · 4>7 | e.message:findi("friend.\* gardunk") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L8) Meez, trust · standing |
| event\_say · 10>11 | e.message:findi("ready to start") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L12) Little, Froglok, Tadpole, Flesh, Strip, Dat, froggies, tadpoles, enemies, pieces, place · request, hunt, directions |
| event\_say · 10>13 | e.message:findi("ready to start") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L14) Meez, trust · standing |
| event\_say · 16>17 | e.message:findi("animals") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L18) Tear, Giant, Rat, Ear, Pelt, apart, start, kill, rats · request, hunt |
| event\_say · 16>19 | e.message:findi("animals") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L20) Meez, trust · standing |
| event\_say · 22>23 | e.message:findi("alligator") → player:GetFactionValue(NPC) \>= 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L24) Best, alligators, alligator, believe, fight, swamp · request |
| event\_say · 22>25 | e.message:findi("alligator") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L26) Meez, trust · standing |
| event\_say · 28>29 | e.message:findi("training") → player:GetFactionValue(NPC) \>= 100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L30) Froglok, Blood, Meez, froggies, training, waiting, hearts, little · request, conflict |
| event\_say · 28>31 | e.message:findi("training") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L32) Meez, trust · standing |
| event\_say · 34>35 | e.message:findi("one more task") → player:GetFactionValue(NPC) \>= 100 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L36) Feerrott, Fight, Lizard, Tail, stronger, getting, venture, spread, parts · request, directions |
| event\_say · 34>37 | e.message:findi("one more task") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L38) Meez, trust · standing |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 100 and Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L47) \[learn about da animals\] · fighting, learning, animals, causing, tearing · question • Faction Dark Ones #237 1 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • QuestReward Dark One's Bracer #7380 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 52 | player:GetFactionValue(NPC) \>= 100 and Giant Rat Ear #13050 + Giant Rat Pelt #13054 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L53) \[fight like da alligator\] · Dat, Next, alligator, important, fight, learn, step • Faction Dark Ones #237 2 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • QuestReward Dark One's Cap #7381 · XP 400 · coin 0c 0s 0g 0p |
| event\_trade · 58 | player:GetFactionValue(NPC) \>= 100 and An Alligator Tooth #13725 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L59) \[next part of your training\] · Meez, training, believe, reward, ready, next · gratitude • Faction Dark Ones #237 6 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • QuestReward Dark One's Leggings #7382 · XP 600 · coin 0c 0s 0g 0p |
| event\_trade · 64 | player:GetFactionValue(NPC) \>= 100 and Froglok Blood #22524 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L65) \[one more task\] · Dat, Even, Soon, starting, spirits, tremble, cause, fear • Faction Dark Ones #237 28 • Faction Shadowknights of Night Keep #308 7 • Faction Frogloks of Guk #251 -4 • QuestReward Dark One's Claw #7383 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 70 | player:GetFactionValue(NPC) \>= 100 and Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Gargh.lua#L71) Meez, Fight, alligator, impressed, dominate, enemies, spirits • Faction Dark Ones #237 10 • Faction Shadowknights of Night Keep #308 2 • Faction Frogloks of Guk #251 -1 • QuestReward Dark One's Leather #7384 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01518

**Hergor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hergor.lua)

NPC candidates 52034

**Inputs** · hail / get fatter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hergor.lua#L3) \[helps Hergor get fatter\] · Whats, Yooz, Hergor, trainin', weaklin', bashers, lookin', fatter · question |
| event\_say · 4>5 | e.message:findi("get fatter") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hergor.lua#L6) \[Hergor wants his fungus dung pie\] · Yooz, Eats, Cagrek, Hergor, stronger, rawhide, tatters, always, carver |
| event\_say · 4>7 | e.message:findi("get fatter") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hergor.lua#L8) bashers, service, listen |
| event\_say · 4>9 | e.message:findi("get fatter") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hergor.lua#L10) bashers, basher, coming, death, smell · conflict |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 100 and Fungus Spore Pie #12210 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hergor.lua#L19) Mmmmm, Mmm, Dat, strength, weekling, getting, bashed, smells · standing • Faction Da Bashers #235 5 • Faction Broken Skull Clan #222 -1 • QuestReward pool Large Raw-hide Skullcap #2161 \| Large Raw-hide Mask #2162 \| Large Raw-hide Gorget #2163 \| Large Raw-hide Tunic #2164 \| Large Raw-hide Shoulderpads #2165 \| Large Raw-hide Cloak #2166 \| Large Raw-hide Belt #2167 \| Large Raw-hide Sleeves #2168 \| Large Raw-hide Wristbands #2169 \| Large Raw-hide Gloves #2170 \| Large Ra |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01519

**Hukulk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua)

NPC candidates 52036

**Inputs** · hail / helm / deal / bracer / join / lynuga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L4) \[helm of Hukulk / want join Nightkeep\] · Hukulk, Maybe, Hate, Fear, Pain, Nightkeep, learn, power, smash, dark, helm · question |
| event\_say · 5 | e.message:findi("helm") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L6) \[make deal with Hukulk\] · Yooz, Hukulk, Youz, another, revenge, useless, better, strong · question |
| event\_say · 7>8 | e.message:findi("deal") → player:GetFactionValue(NPC) \>= 100 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L9) \[happy love bracer\] · Yooz, Lynuga, Hukulk, Maybe, Den, Bash, bracers, wrecker, bracer, breaks, visits · request, directions |
| event\_say · 7>10 | e.message:findi("deal") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L11) Nightkeep, Kill, Greenbloods, froggies, bout, talk · hunt |
| event\_say · 7>12 | e.message:findi("deal") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L13) Sniff, Nightkeep, shadowknight, bleed, blood, enemy, smell · conflict |
| event\_say · 15>16 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L17) \[happy love bracers\] · Happy, Lynuga, Dey, Hukulk, Den, Yooz, adventures, bracers, forests, green, heart · request |
| event\_say · 15>18 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L19) Nightkeep, Kill, Greenbloods, froggies, bout, talk · hunt |
| event\_say · 15>20 | e.message:findi("bracer") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L21) Sniff, Nightkeep, shadowknight, bleed, blood, enemy, smell · conflict |
| event\_say · 23>24 | e.message:findi("join") → player:GetFactionValue(NPC) \>= 100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L25) Hate, Pain, Innoruuk, creature, chips, power, teach, bone · request, hunt |
| event\_say · 23>26 | e.message:findi("join") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L27) Nightkeep, Kill, Greenbloods, froggies, bout, talk · hunt |
| event\_say · 23>28 | e.message:findi("join") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L29) Sniff, Nightkeep, shadowknight, bleed, blood, enemy, smell · conflict |
| event\_say · 31 | e.message:findi("lynuga") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L32) Oooh, Lynuga, Hukulk, Innothule, collectin', powerful, leave, spen', tings · standing, question |
| event\_trade · - | — | [L38 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L38) Messed, homewrecker, bracers, things, happy, troll · request |
| event\_trade · 40 | A tattered note #18792 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L41) Haaah, Bow, Hukulk, Dark, Hate, Fear, Vergad, powered, feared, lesson, blood, power · request, directions, conflict • Faction Shadowknights of Night Keep #308 100 • Faction Green Blood Knights #261 -15 • Faction Broken Skull Clan #222 -25 • Faction Da Bashers #235 5 • QuestReward Black and Green Tunic\* #13530 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 100 and Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L48) Kill, Innoruuk, Teach, bleeds, tings, hurt, pain · hunt • Faction Shadowknights of Night Keep #308 5 • Faction Green Blood Knights #261 -1 • Faction Broken Skull Clan #222 -1 • Faction Da Bashers #235 1 • QuestReward Rusty Two Handed Sword #5023 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 55 | player:GetFactionValue(NPC) \>= 100 and Troll Head #12201 + Happy Love Bracers #12202 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Hukulk.lua#L56) Hukulk, extra, laugh, helm, last, werk · request, standing • Faction Shadowknights of Night Keep #308 40 • Faction Green Blood Knights #261 -6 • Faction Broken Skull Clan #222 -10 • Faction Da Bashers #235 2 • QuestReward Helm of Hukulk #3316 · XP 5000 · coin 0c 0s 0g math.random(10)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01520

**Kaglari** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kaglari.lua)

NPC candidates 52041

**Inputs** · hail / wish majik power

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kaglari.lua#L4) \[wish majik power\] · Peh, Kaglari, High, Priestess, Dark, Ones, Children, Hate, Spawn, Innoruuk, hhuuuucccssh, majik, power, snort · question · variable |
| event\_say · 5>6 | e.message:findi("wish majik power") → player:GetFactionValue(NPC) \>= 100 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kaglari.lua#L7) Innoruuk, childrens, fleshes, tadpole, bones, chips · request |
| event\_say · 5>8 | e.message:findi("wish majik power") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kaglari.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 5>10 | e.message:findi("wish majik power") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kaglari.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 100 and Bone Chips #13073 + Bone Chips #13073 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kaglari.lua#L19) Innoruuk, Learning, special, majik, snort, gift · question • Faction Dark Ones #237 5 • Faction Shadowknights of Night Keep #308 1 • Faction Frogloks of Guk #251 -1 • QuestReward Spell: Burst of Flame #15093 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 24 | A tattered note #18791 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kaglari.lua#L25) Kaglari, majik, teach • Faction Dark Ones #237 100 • Faction Shadowknights of Night Keep #308 25 • Faction Frogloks of Guk #251 -15 • QuestReward Muck Stained Tunic\* #13529 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01521

**Kragia** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua)

NPC candidates 52042

**Inputs** · hail / secretz / work / acrylia ore / mold / magical temper / old weapon / finish / bile temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L5) \[secretz\] · Mez, Kragia's, secretz, menace, glint, wantz, eyes |
| event\_say · 6 | e.message:findi("secretz") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L7) \[work / finish\] · Dark, Stranger, Kragia, Yoo, brandishes, crackles, cackles, weaponz, bashin |
| event\_say · 8 | e.message:findi("work") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L9) \[old weapon / acrylia ore / mold\] · Trollz, Yooz, Grobb, recycling, acrylia, special, always, hammer |
| event\_say · 10 | e.message:findi("acrylia ore") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L11) \[magical temper\] · Den, magical, hammer, smithy, temper, block · standing |
| event\_say · 12 | e.message:findi("mold") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L13) Yooz, Short, Blade, Curved, Thin, Dagger, Long, Mace, Head, Hammer, Large, Kite, Shield, Oak |
| event\_say · 14 | e.message:findi("magical temper") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L15) Dis, Kragia's, Mez, magical, stuffz, dart, eyes, yooz · request |
| event\_say · 16 | e.message:findi("old weapon") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L17) Dark, Stranger, Kragia, Shortsword, Ykesha, Runed, Falchion, Electrum, Bladed, Wakizashi, Obsidian, Shard, Gigantic, Zweihander |
| event\_say · 18 | e.message:findi("finish") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L19) \[bile temper\] · Dis, Yooz, Kragia, Dey, shinystonez, whispers, magical, special, weaponz |
| event\_say · 20 | e.message:findi("bile temper") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Kragia.lua#L21) Dis, Youz, Special, Brew, Den, Swampy, Veggies, Mushroomz, froglok, alwayz, tongue, trollz, swamp |

## T01522

**Ranjor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Ranjor.lua)

NPC candidates 52048

**Inputs** · hail / willin ta test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Ranjor.lua#L5) \[willin ta test\] · Bashers, shouldn't, oughtta, making, member, proves · question |
| event\_say · 6>7 | e.message:findi("willin ta test") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Ranjor.lua#L8) Stoopid, Brings, Dey, anyways, fleshes, froglok, tadpole, sumday |
| event\_say · 6>9 | e.message:findi("willin ta test") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Ranjor.lua#L10) dedication, discuss, matters, cause, prove |
| event\_say · 6>11 | e.message:findi("willin ta test") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Ranjor.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 19 | A tattered note #18790 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Ranjor.lua#L20) Arhh, Ranjor, warrior, mighty, fight, teach • Faction Da Bashers #235 100 • Faction Broken Skull Clan #222 -15 • QuestReward Mud Covered Tunic\* #13528 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 100 and Froglok Meat #13409 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Ranjor.lua#L25) Gib, Bashers, teeches, bedder, hungry, reesun, backs · hunt • Faction Da Bashers #235 5 • Faction Broken Skull Clan #222 -1 • QuestReward Rusty Two Handed Battle Axe #5025 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01523

**Rasrok the Blotched** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua)

NPC candidates 52071

**Inputs** · hail / nightmares / high elves / ring / problem / cave / show / shop near kelethin / step up production / enough / bad / iron collar / voices coming / happened next / legend / realm of heroes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L5) \[nightmares / Realm of Heroes\] · Youse, Cazic, Thule, Realm, Heroes, cazic-thule, nightmares, peeples, yerself, hee-ro · request, gratitude, greeting, question |
| event\_say · 6 | e.message:findi("nightmares") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L7) \[high elves\] · Dis, Trolls, Meez, Faydwer, Sometimes, Den, ingredients, friends, always, really, tellin · request, standing |
| event\_say · 8 | e.message:findi("high elves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L9) \[ring\] · Day, Tink, Makes, Soes, vegetables, stringy, weren't, anyway, rabbit |
| event\_say · 10 | e.message:findi("ring") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L11) \[problem\] · Yup, Soes, Meez, Even, villages, wouldn't, problem, thought, follow · standing |
| event\_say · 12 | e.message:findi("problem") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L13) \[cave\] · Day, Soes, learnin, problem, accent, caught, didn't · standing |
| event\_say · 14 | e.message:findi("cave") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L15) \[show you how\] · Soes, Took, figgered, learned, teachin, effort, months · question |
| event\_say · 16 | e.message:findi("show") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L17) \[started / path\] · Day, Meez, Soes, Cazic, Thule, cazic-thule, interested, purchasing, gentlemen, started · question |
| event\_say · 18 | e.message:findi("shop near kelethin") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L19) \[step up production\] · Meez, Udders, Everybody, Troll, production, peeples, started, thought, commin · trade |
| event\_say · 20 | e.message:findi("step up production") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L21) \[enough\] · Yeah, Meez, Pretty, Felwithe, Castle, Mistmoore, Anyways, standards, actually, vampires, missing, peeples |
| event\_say · 22 | e.message:findi("enough") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L23) \[bad\] · Usually, Meez, Dat, Something, happened, better, cookin, needed, though · hunt |
| event\_say · 24 | e.message:findi("bad") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L25) \[iron collar\] · Soes, screaming, stumblin, thoughts, cleaver, sumthin · directions |
| event\_say · 26 | e.message:findi("iron collar") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L27) \[voices coming\] · Yeah, Dem, Turn, Den, bellowing, vampires, collars, smother, started |
| event\_say · 28 | e.message:findi("voices coming") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L29) \[What happened next\] · Since, Dats, Cazic, Thule, cazic-thule, attention, attracted, magicians, happened · standing |
| event\_say · 30 | e.message:findi("happened next") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L31) \[fun part\] · Meez, Everyone, Faydwer, Dats, Dis, Cazic, Thule's, cazic-thule's, attention, realized, searched, finally · standing |
| event\_say · 32 | e.message:findi("legend") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L33) Day, Rasrok, Cazic, Thule, Heh, Meez, peeples, stoopid, whether, caused, legend |
| event\_say · 34 | e.message:findi("realm of heroes") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Rasrok_the_Blotched.lua#L35) Yeah, First, Youse, Maybe, Realm, Heroes, heero-ick, sumtimes, peeples, sumthin, yerself · request, trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01524

**Savarixsa Zexus** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Savarixsa_Zexus.lua)

NPC candidates 52055

**Inputs** · hail / devoted to innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Savarixsa_Zexus.lua#L3) \[devoted to Innoruuk\] · Salutations, High, Priest, Perrir, Innoruuk, Spires, followers, hierarchy, brother, devoted, among · directions, question · variable |
| event\_say · 4>5 | e.message:findi("devoted to innoruuk") → player:GetFactionValue(NPC) \>= -200 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Savarixsa_Zexus.lua#L6) Neriak, Spires, Innoruuk, Perrir, presence, requests, brother, inform, note · request · variable • SummonCursorItem note of recommendation #18148 |
| event\_say · 4>8 | e.message:findi("devoted to innoruuk") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Savarixsa_Zexus.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable • SummonCursorItem note of recommendation #18148 |

## T01525

**Soulbinder Snog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Soulbinder_Snog.lua)

NPC candidates 52068

**Inputs** · hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Soulbinder_Snog.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Soulbinder_Snog.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01526

**Treskar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua)

NPC candidates 52060

**Inputs** · hail / sent by hukulk / other weak shadowknights / secret mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L6) \[sent by Hukulk\] · Master, Treskar, Hukulk, hurtin', speak, waste, dare, sent · directions |
| event\_say · 7 | e.message:findi("sent by hukulk") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L8) \[other weak shadowknights / secret mission\] · Hukulk, Nightkeep, Them, Treskar, shadowknights, mission, accept, secret, enemy · question · variable |
| event\_say · 9>10 | e.message:findi("other weak shadowknights") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L11) Other, Greenbloods, Nightkeep, Treskar, Greenblood, shadowknights, treasures, powerful, members, bodies · request, hunt · variable |
| event\_say · 9>12 | e.message:findi("other weak shadowknights") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L13) Nightkeep, Kill, Greenbloods, froggies, bout, talk · hunt |
| event\_say · 9>14 | e.message:findi("other weak shadowknights") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L15) Sniff, Nightkeep, shadowknight, bleed, blood, enemy, smell · conflict |
| event\_say · 17>18 | e.message:findi("secret mission") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L19) Nightkeep, Innothule, Him, Smash, Treskar, guardian, mushroom, bashers, froglok, protect · request, directions, conflict |
| event\_say · 17>20 | e.message:findi("secret mission") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L21) Nightkeep, Kill, Greenbloods, froggies, bout, talk · hunt |
| event\_say · 17>22 | e.message:findi("secret mission") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L23) Sniff, Nightkeep, shadowknight, bleed, blood, enemy, smell · conflict |
| event\_trade · - | — | [L30 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L30) Nightkeep, change, shadow, tunics, black, three · trade |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= 100 and Huge Mushroom Head #12190 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L33) Shaman, Nightkeep, Treskar, froglok, smarter, special, knight, mask · request • Faction Shadowknights of Night Keep #308 20 • Faction Broken Skull Clan #222 -3 • Faction Broken Skull Clan #222 -5 • Faction Da Bashers #235 1 • QuestReward Froglok Skin Mask #2308 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | player:GetFactionValue(NPC) \>= 100 and Black Shadow Tunic #12199 + Black Shadow Tunic #12199 + Black Shadow Tunic #12199 + gold 2 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Treskar.lua#L40) \[secret mission\] · Hmm, Treskar, Maybe, surprise, mission, secret · request • Faction Shadowknights of Night Keep #308 20 • Faction Broken Skull Clan #222 -3 • Faction Broken Skull Clan #222 -5 • Faction Da Bashers #235 1 • QuestReward pool Rusty Warhammer #6014 \| Rusty Two Handed Sword #5023 \| Rusty Two Handed Hammer #6013 \| Rusty Spear #7009 \| Rusty Short Sword #5013 \| Rusty Scimitar #5021 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01527

**Urako** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua)

NPC candidates 52062

**Inputs** · Hail / i.\* shaman darkone / big mistake / i.\* collect kaglari skeleton / kaglari mana doll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L5) \[shaman Darkone\] · Darkone, trainer, shaman, says · question |
| event\_say · 6>7 | e.message:findi("i.\* shaman darkone") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L8) \[big mistake\] · Wes, Kaglari, Urako, remember, mistake, choose, shaman, berry |
| event\_say · 6>9 | e.message:findi("i.\* shaman darkone") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L10) Darkones, enuff, hates, helps, buts |
| event\_say · 6>11 | e.message:findi("i.\* shaman darkone") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L12) Darkone, frend · conflict |
| event\_say · 14>15 | e.message:findi("big mistake") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L16) \[collect Kaglari skeletons\] · Kaglari, Urako, Dey, Grobb, skeletons, kwarters, collect, mistake, cleans · request |
| event\_say · 14>17 | e.message:findi("big mistake") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L18) Darkones, enuff, hates, helps, buts |
| event\_say · 14>19 | e.message:findi("big mistake") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L20) Darkone, frend · conflict |
| event\_say · 22>23 | e.message:findi("i.\* collect kaglari skeleton") → player:GetFactionValue(NPC) \>= 200 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L24) \[come back to the closet / Kaglari mana doll\] · Tank, Dere, Grobb, Kaglari's, Kaglari, promise, closet, finds, fours, gives • unique\_spawn a\_skeleton · 52056, 0, 0, -265, 156, 8, 258 |
| event\_say · 22>26 | e.message:findi("i.\* collect kaglari skeleton") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L27) Darkones, enuff, hates, helps, buts |
| event\_say · 22>28 | e.message:findi("i.\* collect kaglari skeleton") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L29) Darkone, frend · conflict |
| event\_say · 31 | e.message:findi("kaglari mana doll") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L32) Kaglari, Dey, someting, humans, shaman, source, spirit · request |
| event\_trade · - | — | [L38 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L38) Dis, minstrel, butcher, captain, baker |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 200 and The Baker #12213 + The Butcher #12214 + The Captain #12215 + The Minstrel #12216 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grobb/Urako.lua#L41) \[Kaglari mana doll\] · Tank, Kaglari, mistake, learn, saved, doll, mana · request • Faction Dark Ones #237 10 • Faction Shadowknights of Night Keep #308 2 • Faction Frogloks of Guk #251 -1 • QuestReward Kaglari Mana Doll #12212 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


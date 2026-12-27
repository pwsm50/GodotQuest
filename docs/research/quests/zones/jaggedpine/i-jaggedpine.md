# Jaggedpine Forest · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dire kodiak](#i03336) · [a dryad](#i03337) · [a forest dragon](#i03327) · [Annous Pineshadow](#i03317) · [Chef Brargus](#i03329) · [Cheyloh Greenwood](#i03318) · [Derick Goodroot](#i03328) · [Ervonis Leaflow](#i03330) · [Guard Finewine](#i03319) · [Jeremy Leafrunner](#i03320) · [Kaithys Galestrider](#i03321) · [Lady Deira](#i03322) · [Nolan Greenwood](#i03323) · [Oracle Jaarl](#i03331) · [Randel Stormwind](#i03324) · [Rashara Wrualla](#i03325) · [Red Dogwood Treant](#i03332) · [Sergeant Caelin](#i03326) · [Snarla the Fang](#i03333) · [The flame](#i03334) · [The wind](#i03335)

## I03336

**a dire kodiak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/a_dire_kodiak.lua)

NPC candidates 181223

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 80 |
| event\_hp · 11 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(dragon\_id) | set\_next\_hp\_event 80 |
| event\_hp · - | — | spawn2 #a\_forest\_dragon · dragon\_id, 0, 0, x, y, z, h |
| event\_hp · - | — | depop\_with\_timer |

## I03337

**a dryad** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/a_dryad.lua)

NPC candidates 181152, 181153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 90 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I03327

**a forest dragon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523a_forest_dragon.lua)

NPC candidates 181224

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | not e.joined and NPC.HPRatio \< 97 | set\_timer "depop", 12000 |
| event\_combat · 8 | e.joined | stop\_timer "depop)" |
| event\_timer · 14 | NPC.HPRatio == 100 | depop |

## I03317

**Annous Pineshadow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua)

NPC candidates 181166

**Inputs** · hail / long / sacred ways / faith in my heart / i am willing / azure idol of karana / prove myself worthy \| 1 / dormant crystal sphere \| 1 / unique to the rainkeeper \| 1 / writ \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_factions · - | — | Faction Residents of Jaggedpine #1597 10 |
| reward\_factions · - | — | Faction Jaggedpine Treefolk #272 10 |
| reward\_factions · - | — | Faction Protectors of Pine #302 10 |
| reward\_factions · - | — | Faction Guards of Qeynos #262 10 |
| event\_say · - | — | galeweaver\_state galeweaver\_state e |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L20) \[long\] · Annous, Pineshadow, Rainkeeper, Qeynos, Jaggedpine, ambassador, priest, within, since, foot · variable |
| event\_say · 21 | e.message:findi("long") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L22) \[sacred ways\] · Sixty, Rainkeeper, confines, continue, forest's, remained, outside · request |
| event\_say · 23 | e.message:findi("sacred ways") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L24) \[have the faith in your heart\] · Rainkeeper, ceremonies, different, hundreds, prayers, rituals |
| event\_say · 25 | e.message:findi("faith in my heart") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L26) \[you are willing\] · discovery, answers, willing, guide, lead |
| event\_say · 27 | e.message:findi("i am willing") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L28) \[Azure Idol of Karana\] · Excellent, Azure, Idol, Karana, acquisition, journey, embark, result, child · directions |
| event\_say · 29 | e.message:findi("azure idol of karana") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L30) Drayen, Blackguard, Rathe, mountains, possesses, correct, present, raiders · directions |
| event\_say · 31 | e.message:findi("prove myself worthy") and state == "1" | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L32) \[Dormant Crystal Sphere / The Rainkeeper's Writ\] · Dormant, Crystal, Sphere, Rainkeeper's, Writ, successfully, understand, acquired, continue, endeavor · request • SummonItem Ancient White Scroll #8962 |
| event\_say · 34 | e.message:findi("dormant crystal sphere") and state == "1" | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L35) \[unique to The Rainkeeper\] · Norrath, Rainkeeper, throughout, magical, several, spheres, sphere |
| event\_say · 36 | e.message:findi("unique to the rainkeeper") and state == "1" | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L37) Solusek's, Eye, Neiroth, Tyrant, retrieve, ancient, nestled, depths, rumors · directions |
| event\_say · 38 | e.message:findi("writ") and state == "1" | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L39) Jaggedpine, Karana, Naundruar, remnants, sometime, southern, priest, sealed · directions |
| event\_trade · - | — | galeweaver\_state galeweaver\_state e |
| event\_trade · 46 | Azure Idol of Karana #8956 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L47) \[you wish to prove yourself worthy\] · Marvelously, Gale, Weavers, continue, yourself, further, notable, success · request, standing • AddEXP 10000 • reward\_factions reward\_factions e • set\_global "galeweaver", "1", 0, "F" |
| event\_trade · 52 | state == "1" and The Rainkeeper's Writ #8964 + Dormant Crystal Sphere #8963 + Ancient White Scroll #8962 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L53) Orb, Gale, Essence, Plane, Sky, journey, child, woven, done, ends · directions • AddEXP 10000 • reward\_factions reward\_factions e • SummonItem Dormant Gale Stone #17135 • set\_global "galeweaver", "2", 0, "F" |
| event\_trade · 59 | state == "2" and Orb of the Gale #8966 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Annous_Pineshadow.lua#L60) Gale, Weavers, astound, welcome, bestow, indeed, sacred · gratitude, greeting • AddEXP 10000 • reward\_factions reward\_factions e • SummonItem The Gale Weaver #8967 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03329

**Chef Brargus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua)

NPC candidates 181071

**Inputs** · hail / dryad pate / patty melt / grilled cheese sandwich / firwyn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L7) Whatchoo · question |
| event\_say · 8 | e.message:findi("dryad pate") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L9) Nymph, Pate, Patty, Melt, disgusting, delicate, refined, making, recipe · question |
| event\_say · 10 | e.message:findi("patty melt") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L11) Yeah, Grilled, Cheese, Sandwich, Sheesh, vegetarian, between, patty, stuck, whole · question |
| event\_say · 12 | e.message:findi("grilled cheese sandwich") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L13) Brell's, Patty, Melt, Nymph, Pate, together, halfway, aren't, cheese, edible · request |
| event\_say · 14 | e.message:findi("firwyn") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L15) Feyana, Firwyn, Off, surprised, mountain, suppose, trusted, working · request, directions, question |
| event\_trade · 21 | Patty Melt #8194 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L22) Patty, Melt, wolfs, bite, down • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L23) Yeah, nearly, though, guess, isn't, done • [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L24) scribbles, hands, paper, piece · variable • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L25) recipe, wanted • SummonItem Elegant Pates #18430 |
| event\_trade · 27 | ? #54240 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Chef_Brargus.lua#L28) Firwyn, careful, exactly, warrior, feisty, forest · directions, warning • spawn2 #Firwyn · 181226, 0, 0, -386, -37, -27.3, 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03318

**Cheyloh Greenwood** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua)

NPC candidates 181086

**Inputs** · hail / wares or talents / ancient suit of leather / path of devotion / prove myself worthy / pieces / leggings / polished jade acorns / rawhide leggings / sleeves / boots / bracer / gloves / circlet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L7) gives, smile, warm • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L8) \[wares or talents\] · Fort, Jaggedpine, hesitate, traveler, inquire, talents, welcome · greeting |
| event\_say · 9 | e.message:findi("wares or talents") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L10) \[ancient suit of leather\] · Jaggedpine, seamstress, dedicated, ancient, leather, talents |
| event\_say · 11 | e.message:findi("ancient suit of leather") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L12) \[path of devotion\] · successfully, acquired, devotion, devoted, druids |
| event\_say · 13 | e.message:findi("path of devotion") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L14) \[proven themselves worthy\] · themselves, abilities, fullest, protect, create · standing |
| event\_say · 15 | e.message:findi("prove myself worthy") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L16) another, gentle, raises, toward, gives · variable • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L17) \[pieces\] · individual, several, mystic, pieces, armor |
| event\_say · 18 | e.message:findi("pieces") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L19) \[leggings / sleeves / bracer / boots / gloves / circlet\] · Armor, Pine, leggings, circlet, sleeves, bracer, create |
| event\_say · 20 | e.message:findi("leggings") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L21) \[Polished Jade Acorns / Moss Threaded Rawhide Leggings\] · Polished, Jade, Acorns, Moss, Threaded, Rawhide, Leggings, return · request |
| event\_say · 22 | e.message:findi("polished jade acorns") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L23) Blackguard, Scouts, Myraephe, Pure, Polished, Stone, Acorns, necklace, family, sacred, stones, stole |
| event\_say · 24 | e.message:findi("rawhide leggings") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L25) Venture, Surefall, Glade, Lerian, Wyndrunner, Moss, Threaded, Rawhide, Leggings, speak |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L27) Polished, Jade, Leaves, Shark, Tooth, Sleeves, return · request |
| event\_say · 28 | e.message:findi("boots") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L29) Mithril, Fern, Boots, Polished, Jade, Plates, return · request |
| event\_say · 30 | e.message:findi("bracer") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L31) Polished, Jade, Blossoms, Bracer, Braided, Pine, return · request |
| event\_say · 32 | e.message:findi("gloves") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L33) Polished, Jade, Studs, Forest, Woven, Gloves, return · request |
| event\_say · 34 | e.message:findi("circlet") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L35) Polished, Jade, Tear, Shadowjade, Circlet, return · request |
| event\_trade · 41 | Moss-Threaded Rawhide Leggings #8790 + Polished Jade Acorns #8769 | [L42 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L42) smiles, warmly · variable • [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L43) Excellent, Polished, Jade, Acorns, leggings, natural, friend, served, serve • SummonItem Leggings of the Pine #8442 |
| event\_trade · 45 | Shark Tooth Sleeves #8796 + Polished Jade Leaves #8795 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L46) Marvelously, Polished, Jade, Leaves, complete, sleeves, friend, thread, bound • SummonItem Sleeves of the Pine #8445 |
| event\_trade · 48 | Mithril Fern Boots #8877 + Polished Jade Plate #8876 + Polished Jade Plate #8876 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L49) Aaaah, earned, justly, nicely, reward · gratitude • SummonItem Boots of the Pine #8758 |
| event\_trade · 51 | Bracer of Braided Pine #8865 + Polished Jade Blossoms #8864 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L52) Marvelously, Polished, Jade, Blossoms, complete, braided, bracer, friend, bound • SummonItem Bracer of the Pine #8499 |
| event\_trade · 54 | Forest Woven Gloves #8871 + Polished Jade Studs #8870 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L55) Jade, Studs, Forest, Woven, Gloves, enchantment, easily, bound, done · gratitude · variable • SummonItem Gloves of the Pine #8757 |
| event\_trade · 57 | Shadowjade Circlet #8883 + Polished Jade Tear #8882 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Cheyloh_Greenwood.lua#L58) Marvelously, Polished, Jade, Tear, shadowjade, circlet, friend, bound, done • SummonItem Circlet of the Pine #8759 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03328

**Derick Goodroot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua)

NPC candidates 181160

**Inputs** · hail / work / river / Potameids / seed rituals \| DruPQ \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:Class() == "Druid" → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L7) \[Work  /  river\] · Can't, Work, There's, Qeynos, Banker, Mardalson, important, traipsing, anything, inequity, arrived · request, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L7) Work • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L7) river |
| event\_say · 5>8 | player:Class() == "Druid" → e.message:findi("work") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L9) Wayfarers, Derick, adventures, accursed, planting, tolerate, barking · request, directions, standing, question |
| event\_say · 5>10 | player:Class() == "Druid" → e.message:findi("river") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L11) \[Potamides\] · Yeah, Say, Potamides, They'll, yourself, happy, river, visit, nice · directions, greeting · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L11) Potamides |
| event\_say · 5>12 | player:Class() == "Druid" → e.message:findi("Potameids") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L13) Water, Legend, Unkempt, Woods, Queen, intruders, potamides, crossing, entering, everyone · standing, question |
| event\_say · 5>14 | player:Class() == "Druid" → (e.message:findi("seed rituals")) and qglobals\["DruPQ"\] == "1" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L15) unlikely, exists, ritual, though, hopes · request, directions |
| event\_trade · 23 | ? #62800 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L24) \[seed rituals\] · Unkempt, unblemished, wonderful, powerful, specimen, unlikely · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L24) rituals, seed • SummonItem ? #62800 |
| event\_trade · 23>26 | ? #62800 → qglobals\["DruPQ"\] == nil | set\_global "DruPQ", "1", 5, "F" |
| event\_trade · 29 | qglobals\["DruPQ"\] == "1" and ? #62801 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L30) Nobody, Marshes, Magical, understand, certainly, cleansing, actually, language · directions • [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L31) Unkempt, different, anything, creature, strength, believe · request, directions, standing • SummonItem ? #62802 • set\_global "DruPQ", "2", 5, "F" |
| event\_trade · 34 | qglobals\["DruPQ"\] == "2" and ? #62805 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L35) You'll, Plane, Storms, Pouring, honorable, original, certain, cleanse, corrupt · request, hunt, directions • SummonItem ? #62805 • SummonItem ? #62807 • set\_global "DruPQ", "3", 5, "F" |
| event\_trade · 39 | qglobals\["DruPQ"\] == "3" and ? #62809 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/181160.lua#L40) Wonderful, Storm, Wardens, Nature, Walkers, Scimitars, resonance, familiar, amazing, examine, feeling · gratitude • SummonItem ? #62809 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03330

**Ervonis Leaflow** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Ervonis_Leaflow.lua)

Empty file. No dialogue inferred.

## I03319

**Guard Finewine** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua)

NPC candidates 181173

**Inputs** · hail / bossamir / pate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L6) \[Bossamir\] · Yeah, Lovely, Humid, Bossamir, Why-oh, Qeynos, why-oh-why, assigned, ravaging, animals, finding · question |
| event\_say · 7 | e.message:findi("bossamir") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L8) Hmm, Yeah, According, Bossamir, Woe, Sergeant, Caelin, Kane, Antonica, completely, settlement, colleague, miserable, backward |
| event\_say · 9>10 | e.message:findi("pate") → player:GetFaction(NPC) \< 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L11) Pate, actually, feeling, warning, faint, maybe · request, warning |
| event\_say · 9>12 | e.message:findi("pate") → player:GetFaction(NPC) \< 7 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L13) dedication, discuss, matters, cause, prove |
| event\_say · 9>14 | e.message:findi("pate") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 23 | player:GetFaction(NPC) \< 5 and Official Warning #8283 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L24) Maybe, suggestions, pedestrian, anything, breeding, decrepit · request, standing, question |
| event\_trade · 25 | player:GetFaction(NPC) \< 5 and (Dryad Pate #8199 or Potameid Pate #8198) | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L26) Rather, Brandy, Panther, Liver, Prepare, Pate, interesting, whatever, instead, mayhaps, peasant · request, warning • QuestReward Finewine Family Brandy #8284 + Official Warning #8283 |
| event\_trade · 28 | player:GetFaction(NPC) \< 5 and Panther Pate #8278 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Guard_Finewine.lua#L29) Hard, Sergeant, Caelin, clearing, already, hideous, perfect, reports · question • QuestReward Stack of Shift Reports #8279 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03320

**Jeremy Leafrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Jeremy_Leafrunner.lua)

NPC candidates 181090

**Inputs** · hail / Fort Jaggedpine / planning a trip to Felwithe / willing to deliver a letter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Jeremy_Leafrunner.lua#L7) \[Fort Jaggedpine\] · Nice, Qeynos, Fort, Jaggedpine, appreciate, defense, offered, really, isn't · gratitude, greeting, question · variable |
| event\_say · 8 | e.message:findi("Fort Jaggedpine") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Jeremy_Leafrunner.lua#L9) \[planning a trip to Felwithe\] · That's, Felwithe, grandfather, grandmother, planning, place, gave · question |
| event\_say · 10 | e.message:findi("planning a trip to Felwithe") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Jeremy_Leafrunner.lua#L11) \[willing to deliver a letter\] · grandmother, deliver, willing, letter, days · request, question |
| event\_say · 12 | e.message:findi("willing to deliver a letter") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Jeremy_Leafrunner.lua#L13) Elishia, appreciate, really, thanks, bunch · request, gratitude • SummonItem Letter to Elishia #8969 |
| event\_trade · 20 | Letter to Jeremy #8970 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Jeremy_Leafrunner.lua#L21) grandmother, hear · gratitude • Faction Residents of Jaggedpine #1597 20 • Faction Jaggedpine Treefolk #272 20 • Faction Protectors of Pine #302 20 • Faction Guards of Qeynos #262 20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03321

**Kaithys Galestrider** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua)

NPC candidates 181205

**Inputs** · hail / great knowledge / threat / turmoil / interest / greater threat / report / group / troubling / return the tome / key materials \| 1 / horrible danger \| 1 / turned \| 1 / victor \| 1 / blade \| 1 / purge the corruption \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_factions · - | — | Faction Residents of Jaggedpine #1597 20 |
| reward\_factions · - | — | Faction Jaggedpine Treefolk #272 20 |
| reward\_factions · - | — | Faction Protectors of Pine #302 20 |
| reward\_factions · - | — | Faction Guards of Qeynos #262 20 |
| event\_say · 18 | e.message:findi("hail") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L19) \[I still hold a great knowledge\] · Kaithys, Galestrider, knowledge, traveler, mid-bow, closes, toward · greeting |
| event\_say · 20 | e.message:findi("great knowledge") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L21) \[threat\] · blacksmithing, production, unexpected, continue, arrival |
| event\_say · 22 | e.message:findi("threat") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L23) \[turmoil\] · Blackburrow, worrisome, turmoil, forest, gnolls, came |
| event\_say · 24 | e.message:findi("turmoil") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L25) \[interest\] · Poachers, interest, thieves, taken, ways |
| event\_say · 26 | e.message:findi("interest") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L27) \[aiding a much greater threat\] · unwittingly, protectors, greater, natural, aiding |
| event\_say · 28 | e.message:findi("greater threat") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L29) \[report\] · Tome, Thunder, disturbing, scout's, report, stolen |
| event\_say · 30 | e.message:findi("report") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L31) \[group\] · commissioned, believes, stolen, group, scout |
| event\_say · 32 | e.message:findi("group") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L33) \[troubling\] · so-called, troubling, believes, militant, rangers |
| event\_say · 34 | e.message:findi("troubling") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L35) \[return the tome\] · Still, philosophies, threaten, return, ours, tome · request |
| event\_say · 36 | e.message:findi("return the tome") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L37) Tome, Thunder, endeavor, retrieve, believe, return, brave · request |
| event\_say · 38 | silver\_state(e) == "1" and e.message:findi("key materials") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L39) \[horrible danger\] · Its, horrible, begins, cursed, danger, blade · warning |
| event\_say · 40 | silver\_state(e) == "1" and e.message:findi("horrible danger") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L41) \[tides were turned\] · ourselves, turned, found, place, realm |
| event\_say · 42 | silver\_state(e) == "1" and e.message:findi("turned") | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L43) \[Victory\] · Victory, impossible, engaged, seemed, agent, hate |
| event\_say · 44 | silver\_state(e) == "1" and e.message:findi("victor") | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L45) \[blade\] · consequence, recovered, defeated, massive, monster |
| event\_say · 46 | silver\_state(e) == "1" and e.message:findi("blade") | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L47) \[purge the corruption\] · Yanous, corruption, entirely, unable, blade, purge |
| event\_say · 48 | silver\_state(e) == "1" and e.message:findi("purge the corruption") | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L49) Gurrin, Writ, Thunder, proper, return, stolen, blade · request |
| event\_trade · 55 | Tome of Thunder #8907 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L56) Writ, Thunder, Gurrin, Nitestorm, Surefall, Glade, assistant, nicely, child, done · request, directions • AddEXP 1000 • reward\_factions reward\_factions e • set\_global "silverbladeofthunder", "1", 0, "F" • SummonItem Writ of Thunder #8908 |
| event\_trade · 62 | silver\_state(e) == "1" and Purified Silver Blade #8915 | [L63 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Kaithys_Galestrider.lua#L63) Satisfied, examines, intently, purified, quality, blade • AddEXP 10000 • reward\_factions reward\_factions e • SummonItem Purified Silver Blade #17505 • delete\_global "silverbladeofthunder" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03322

**Lady Deira** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua)

NPC candidates 181103

**Inputs** · hail / duties / lost / undisciplined / secrets / no place / alive once again / ways of your ancestors / Tempest Guard / worthy to bear the Tempest Guard symbol / items / Nyrein's Tome / Tempest Rune / entrusted with the stone / history / decision / truth / doubt / would not have his tale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L7) closes, formal, polite, gives, eyes · variable • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L8) \[duties\] · Lady, Deira, Veteran, Thunder, attentions, fullest, duties, uphold, fort · request |
| event\_say · 9 | e.message:findi("duties") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L10) \[lost\] · fortifying, military, warfare, modern, front |
| event\_say · 11 | e.message:findi("lost") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L12) \[undisciplined\] · undisciplined, artisans, capable, scouts |
| event\_say · 13 | e.message:findi("undisciplined") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L14) \[secrets\] · protection, citizens, training, secrets, duties · request |
| event\_say · 15 | e.message:findi("secrets") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L16) \[no place\] · Jaggedpine, blacksmiths, recently, ancient, culture, secrets |
| event\_say · 17 | e.message:findi("no place") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L18) \[alive once again\] · Jaggedpine, reunion, alive, ways |
| event\_say · 19 | e.message:findi("alive once again") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L20) \[ways of my ancestors\] · ancestors, learning, given, honor, ways |
| event\_say · 21 | e.message:findi("ways of your ancestors") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L22) \[Tempest Guard\] · Tempest, Guard, ancient, invited, symbol, learn, rites |
| event\_say · 23 | e.message:findi("Tempest Guard") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L24) \[worthy to bear the Tempest Guard symbol\] · Tempest, Guard, themselves, veteran, symbol, worthy, storm · standing |
| event\_say · 25 | e.message:findi("worthy to bear the Tempest Guard symbol") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L26) \[items\] · constructed, require, obtain, symbol, items |
| event\_say · 27 | e.message:findi("items") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L28) \[Nyrein's Tome\] · Retrieve, Earthen, Crown, Underfoot, Nyrein's, Tome |
| event\_say · 29 | e.message:findi("Nyrein's Tome") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L30) \[Tempest Rune\] · Nyrein, Shadowstorm, Tempest, Guard, Rune, leads, story, title, bear |
| event\_say · 31 | e.message:findi("Tempest Rune") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L32) \[entrusted with the stone\] · entrusted, warrior, stone, young, rune |
| event\_say · 33 | e.message:findi("entrusted with the stone") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L34) \[history\] · Eventually, history, become, sacred, symbol, weave |
| event\_say · 35 | e.message:findi("history") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L36) \[decision\] · Anumnan, decision, devoted, gravest, father, priest |
| event\_say · 37 | e.message:findi("decision") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L38) \[truth\] · Anumnan, confronted, changed, forever, truth |
| event\_say · 39 | e.message:findi("truth") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L40) \[doubt\] · consuming, alone, doubt, truth, left |
| event\_say · 41 | e.message:findi("doubt") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L42) \[would not have his tale\] · allies, tale |
| event\_say · 43 | e.message:findi("would not have his tale") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L44) Seek, Anumnan, southern, recover, desert, wears, rune · request, directions |
| event\_trade · 50 | Nyrein's Tome #8918 + Earthen Crown of the Underfoot #8917 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L51) Nyrein's, Prayer, Lord, Mrallon, Qeynos, Tempest, Rune, expect, done, thus · request • SummonItem Nyrein's Prayer #8919 • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 1 • AddEXP 1000 |
| event\_trade · 58 | Tempest Guard's Stone #8952 | [L59 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L59) ornamented, extends, respect, gentle, single · variable • [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Lady_Deira.lua#L60) Veterans, Storm, Tempest, Guard, welcome, honor · greeting · variable • SummonItem Crown of the Tempest Guard #8954 • Faction Residents of Jaggedpine #1597 15 • Faction Jaggedpine Treefolk #272 7 • Faction Protectors of Pine #302 7 • Faction Guards of Qeynos #262 1 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03323

**Nolan Greenwood** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua)

NPC candidates 181085

**Inputs** · hail / ancient ways / accept them / trials / tools / ask of her / guide me / silver griffon / jade studded

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L7) gentle, gives · variable • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L8) \[ancient ways\] · Nolan, Greenwood, Jaggedpine, retainer, ancient, warder, ways · greeting |
| event\_say · 9 | e.message:findi("ancient ways") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L10) \[accept them as your own\] · experience, understand, accept, fully |
| event\_say · 11 | e.message:findi("accept them") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L12) \[trials\] · trials, guide, words · request |
| event\_say · 13 | e.message:findi("trials") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L14) \[tools\] · natural, provide, tools, world |
| event\_say · 15 | e.message:findi("tools") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L16) \[ask of her\] · provide, invest, nature, prayer |
| event\_say · 17 | e.message:findi("ask of her") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L18) \[guide you\] · Cheyloh, daughter, beloved, guide, quest |
| event\_say · 19 | e.message:findi("guide me") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L20) \[Silver Griffon Feathers / Jade Studded Rawhide Tunic\] · Acquire, Silver, Griffon, Feathers, Jade, Studded, Rawhide, Tunic, return · request, trade |
| event\_say · 21 | e.message:findi("silver griffon") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L22) Put, Silver, Griffon, feathers, rest · request, trade |
| event\_say · 23 | e.message:findi("jade studded") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L24) Speak, Jhaya, Wyndrunner, Jade, Studded, Rawhide, Tunic · directions |
| event\_trade · 30 | Jade Studded Rawhide Tunic #8761 + Silver Griffon Feathers #8760 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Nolan_Greenwood.lua#L31) accepting, impressed, troubling, adapting, pleased · request · variable • SummonItem Tunic of the Pine #8400 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03331

**Oracle Jaarl** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua)

NPC candidates 181077

**Inputs** · i have come to worship / i have come to pay your respects / i have come to pay my respects / what present / I / I have come to pay respects

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("i have come to worship") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua#L6) Brell, Serilis, quietly, worship, bless |
| event\_say · 7 | e.message:findi("i have come to pay your respects") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua#L8) \[present\] · bringing, respects, present · trade |
| event\_say · 9 | e.message:findi("i have come to pay my respects") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua#L10) \[present\] · bringing, respects, present · trade |
| event\_say · 11 | e.message:findi("what present") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua#L12) \[favor\] · Bear, Fang, Necklace, Wolf, Panther, contained, necklaces, devotion, greater, temple · request |
| event\_say · 13 | e.message:findi("I") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua#L14) \[present\] · bringing, respects, present · trade |
| event\_say · 15 | e.message:findi("I") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua#L16) Brell, Serilis, quietly, worship, bless |
| event\_say · 17 | e.message:findi("I have come to pay respects") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Oracle_Jaarl.lua#L18) \[present\] · bringing, respects, present · trade |

## I03324

**Randel Stormwind** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua)

NPC candidates 181091

**Inputs** · hail / change / access was restricted / Throne of Karana / poacher / group / Pirates of the Pine

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L7) \[change\] · stressful, change, sudden, edge, left · variable |
| event\_say · 8 | e.message:findi("change") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L9) \[access / was restricted\] · Jaggedpine, restricted, access, begins, public, story |
| event\_say · 10 | e.message:findi("access was restricted") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L11) \[Throne of Karana's Fury\] · Protectors, Pine, Unkempt, Throne, Karana's, Fury, retaliation, peaceful, longest, feared, things |
| event\_say · 12 | e.message:findi("Throne of Karana") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L13) \[poacher\] · problems, poacher |
| event\_say · 14 | e.message:findi("poacher") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L15) \[group\] · particularly, poachers, worried, group |
| event\_say · 16 | e.message:findi("group") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L17) \[Pirates of the Pine\] · Pirates, Pine, themselves, call |
| event\_say · 18 | e.message:findi("Pirates of the Pine") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L19) compensated, justice, justly, return, proof · request |
| event\_trade · 25 | Head of Elishia Blackguard #9270 + Head of Reynold Blackguard #9271 + Head of Zed Sticklebush #9272 + Head of Vaurien Sticklebush #9273 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Randel_Stormwind.lua#L26) Karana's, gratitude, blessing, eternal, justice, swift · request • SummonItem Sigil Ring of Jaggedpine #9226 • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Guards of Qeynos #262 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03325

**Rashara Wrualla** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Rashara_Wrualla.lua)

Empty file. No dialogue inferred.

## I03332

**Red Dogwood Treant** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Red_Dogwood_Treant.lua)

NPC candidates 181222

**Inputs** · hail \| ranger\_epic \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | Client Client |
| event\_spawn · - | — | set\_timer "grow", 2000 |
| event\_timer · 12>15 | e.timer=="grow" → treesize\>=8 | stop\_timer "grow" |
| event\_timer · 18 | e.timer=="e1" | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Red_Dogwood_Treant.lua#L20) understand, heartwood, branches, singular, blessed · request, directions, gratitude • stop\_timer "e1" |
| event\_timer · 21 | e.timer=="e2" | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Red_Dogwood_Treant.lua#L23) Red, Dogwood, Treant, Something, understand, dangerous, becoming, directly, glorious • stop\_timer "e2" |
| event\_timer · 24 | e.timer=="e3" | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Red_Dogwood_Treant.lua#L26) Something, consume, grasped, screams, begins, treant • stop\_timer "e3" |
| event\_timer · 27 | e.timer=="e4" | [L29 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Red_Dogwood_Treant.lua#L29) Senvial, Grinbik, consumption, destruction, completely, everything, permission · directions, gratitude, standing • stop\_timer "e4" |
| event\_timer · 30 | e.timer=="depop" | depop |
| event\_say · 37 | e.message:findi("hail") and treesize\>=8 and qglobals\["ranger\_epic"\] == "3" | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Red_Dogwood_Treant.lua#L38) understand, heartwood, branches, singular, blessed · request, directions, gratitude • SummonItem ? #62623 • SummonItem ? #62624 • set\_timer "e2", 4000 • set\_timer "e3", 8000 • set\_timer "e4", 12000 • set\_timer "depop", 15000 |

## I03326

**Sergeant Caelin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua)

NPC candidates 181206

**Inputs** · hail / bounty / docile / men / shift report

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L9) \[bounty\] · Qeynos, Fort, Jaggedpine, Were, However, worthless, assuming, yourself, mission, mistake · directions, greeting · variable |
| event\_say · 10 | e.message:findi("bounty") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L11) \[docile\] · adventurous, settlement, against, bounty, canine · request |
| event\_say · 12 | e.message:findi("docile") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L13) \[men\] · acknowledge, concerned, dangerous, downfall, extended · request |
| event\_say · 14 | e.message:findi("men") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L15) \[shift report\] · Guard, Bossamir, Finewine, Captain, Tillin, discipline, character, complain, enrolled, watching · request, trade |
| event\_say · 16>17 | e.message:findi("shift report") → player:GetFaction(NPC) \< 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L18) However, Qeynos, Show, Badge, Honor, information, authority, assisted, carrying, consider · warning, standing |
| event\_say · 16>19 | e.message:findi("shift report") → player:GetFaction(NPC) \< 7 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L20) dedication, discuss, matters, cause, prove |
| event\_say · 16>21 | e.message:findi("shift report") → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L22) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 31 | Qeynos Badge of Honor #2388 |  |
| event\_trade · 31>32 | Qeynos Badge of Honor #2388 → player:GetFaction(NPC) \< 5 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L33) Were, Guard, Finewine, Unfortunately, Official, Warning, Deliver, court-martialed, assuredly, uncertain, missing, reports · request, warning • QuestReward Marked Qeynos Badge of Honor #8285 + Official Warning #8283 |
| event\_trade · 36 | player:GetFaction(NPC) \< 5 and Stack of Shift Reports #8279 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L37) Karana, Compiled, Report, Captain, Tillin, Qeynos, manage, praise, really, care, mind · request, question • QuestReward Compiled Report #8280 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 39 | player:GetFaction(NPC) \< 5 and Orders for Sergeant Caelin #8287 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L40) Bossamir, Writ, Execution, Barducks, Darkpaw, Affix, Head, Black, Satchel, Closed, Marked, Qeynos, Badge, Honor · request, gratitude • QuestReward Writ of Execution #8282 + Black Satchel #17160 |
| event\_trade · 42 | player:GetFaction(NPC) \< 5 and Closed Black Satchel #8286 + Marked Qeynos Badge of Honor #8285 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L43) Qeynos, surrounding, territories, willingness, themselves, empowered · request, gratitude • QuestReward Qeynos Badge of Nobility #8968 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Gnoll Canine #8264 + Gnoll Canine #8264 + Gnoll Canine #8264 + Gnoll Canine #8264 |  |
| event\_trade · 47 | Gnoll Canine #8264 + Gnoll Canine #8264 + Gnoll Canine #8264 |  |
| event\_trade · 49 | Gnoll Canine #8264 + Gnoll Canine #8264 |  |
| event\_trade · 51 | Gnoll Canine #8264 |  |
| event\_trade · 55 | canine \> 0 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/%2523Sergeant_Caelin.lua#L57) gnoll, worry, less, work • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03333

**Snarla the Fang** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua)

NPC candidates 181130

**Inputs** · hail / respect temple / food / dryad pate / necklace

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L7) \[respect temple\] · Shhh, solitude, respect, temple, peace, place |
| event\_say · 8 | e.message:findi("respect temple") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L9) \[food\] · Something, respect, guests, really, food, host · request |
| event\_say · 10 | e.message:findi("food") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L11) \[Dryad Pate\] · Lessee, Dryad, Pate, Maybe, return, favor, guest · request |
| event\_say · 12 | e.message:findi("dryad pate") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L13) Talk, Brargus, cook, made |
| event\_say · 14 | e.message:findi("necklace") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L15) Stuff, Anaconda, Skin, Wolf, Bear, Panther, Fangs, friendship, different, necklaces, matching, friends · request |
| event\_trade · 21 | Dryad Pate #8199 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L22) \[necklaces\] · Ohh, friendship, necklaces, friends, really, thanks · request, gratitude • SummonItem Token of Friendship #8270 • Faction Anchorites of Brell Serilis #1598 50 |
| event\_trade · 25 | Token of Friendship #8270 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L26) collect, pouch, stuff, fall, full · request • SummonItem Token of Friendship #8270 • SummonItem Necklace Component Pouch #17263 |
| event\_trade · 29 | Sealed Wolf Fang Pouch #9228 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L30) necklace, friend, spirit, feel, nice · greeting • SummonItem Wolf Fang Necklace #8258 • Faction Anchorites of Brell Serilis #1598 50 |
| event\_trade · 33 | Sealed Bear Fang Pouch #9229 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L34) Wear, necklace, essence, returns, friend, bear • SummonItem Bear Fang Necklace #8261 • Faction Anchorites of Brell Serilis #1598 50 |
| event\_trade · 37 | Sealed Panther Fang Pouch #9230 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/Snarla_the_Fang.lua#L38) necklace, panther, friend, imbued, spirit · request, greeting • SummonItem Panther Fang Necklace #8257 • Faction Anchorites of Brell Serilis #1598 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03334

**The flame** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/The_flame.lua)

NPC candidates 181044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/The_flame.lua#L3) coalesces, corporeal, form • spawn2 a\_dryad · 181152, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I03335

**The wind** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/The_wind.lua)

NPC candidates 181043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/jaggedpine/The_wind.lua#L3) coalesces, corporeal, form • spawn2 a\_dryad · 181153, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |


# Jaggedpine Forest · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a defiled bear](#t01841) · [a docile bear](#t01842) · [a dryad](#t01843) · [Annous Pineshadow](#t01812) · [Banker Mardalson](#t01813) · [Cathleen Goodroot](#t01814) · [Chef Brargus](#t01835) · [Cheyloh Greenwood](#t01815) · [Derick Goodroot](#t01816) · [Diedra Twothorns](#t01817) · [Donna Twothorns](#t01818) · [Farkus Grime](#t01819) · [Guard Bossamir](#t01820) · [Guard Finewine](#t01821) · [Jeremy Leafrunner](#t01822) · [jpfwar](#t01844) · [Kaithys Galestrider](#t01823) · [Lady Deira](#t01824) · [Morgan Wetstone](#t01825) · [Nerdala Darkcloud](#t01826) · [Nolan Greenwood](#t01827) · [Oracle Jaarl](#t01836) · [Pergan Darkcloud](#t01828) · [Ralleford Twothorns](#t01829) · [Randel Stormwind](#t01830) · [script init](#t01845) · [Selia Wetstone](#t01831) · [Sergeant Caelin](#t01832) · [Shayna Thunderhand](#t01833) · [Snarla the Fang](#t01837) · [Tallien Brightflash](#t01834) · [The flame](#t01838) · [The wind](#t01839) · [Waldo Pinemyer](#t01840)

## T01841

**a defiled bear** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/a_defiled_bear.lua)

NPC candidates 181015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T01842

**a docile bear** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/a_docile_bear.lua)

NPC candidates 181102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow eq.get\_entity\_list():GetMobByNpcTypeID(181164).ID, 15 |
| event\_signal · 6 | e.signal == 2 | set\_timer "react", 3000 |
| event\_timer · 13>15 | e.timer == "react" → reaction == 1 | DoAnim 12 |
| event\_timer · 13>17 | e.timer == "react" → reaction == 2 | DoAnim 12 |
| event\_timer · 13>19 | e.timer == "react" → reaction == 3 | DoAnim 12 |
| event\_timer · 13>21 | e.timer == "react" → reaction == 4 | DoAnim 12 • stop\_timer "react" • unique\_spawn a\_defiled\_bear · 181015, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T01843

**a dryad** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/a_dryad.lua)

NPC candidates 181013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T01812

**Annous Pineshadow** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua)

NPC candidates 181166

**Inputs** · hail \| long \| sacred way \| faith in my heart \| willing \| azure idol of karana / hail / long / sacred way / faith in my heart / willing / azure idol of karana / prove myself worthy \| dormant crystal sphere \| unique to the rainkeeper \| writ / prove myself worthy / dormant crystal sphere / unique to the rainkeeper / writ

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5>6 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L7) \[long\] · Annous, Pineshadow, Rainkeeper, Qeynos, Jaggedpine, Norrath, ambassador, awestruck, surprised, untouched, although · variable |
| event\_say · 4>5>8 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → player:GetFaction(NPC) \< 2 → e.message:findi("long") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L9) \[sacred ways\] · Sixty, Qeynos, Karana, Antonious, Jaggedpine, Rainkeeper, preservation, understood, important, servitude, confines · request |
| event\_say · 4>5>10 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → player:GetFaction(NPC) \< 2 → e.message:findi("sacred way") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L11) \[have the faith in your heart\] · Rainkeeper, Aaaah, explanations, performance, ceremonies, understand, consuming · request |
| event\_say · 4>5>12 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → player:GetFaction(NPC) \< 2 → e.message:findi("faith in my heart") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L13) \[you are willing\] · Aaaah, consequences, challenge, discovery, remaining, sacrifice · question |
| event\_say · 4>5>14 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → player:GetFaction(NPC) \< 2 → e.message:findi("willing") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L15) \[Azure Idol of Karana\] · Excellent, Rainkeeper, Rainkeeper's, Gale, Weavers, Druids, Clerics, Azure, Idol, Karana, disappointment, acquisition, completing, dedication · directions |
| event\_say · 4>5>16 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → player:GetFaction(NPC) \< 2 → e.message:findi("azure idol of karana") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L17) Hierophant, Tanirun, Galeweaver, Shrine, Karana, Karana's, Eye, Storm, Drayen, Blackguard, Rathe, predecessor's, mountains, possesses · request, directions |
| event\_say · 4>19 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → player:GetFaction(NPC) \< 6 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L20) dedication, discuss, matters, cause, prove |
| event\_say · 4>21 | e.message:findi("hail") or e.message:findi("long") or e.message:findi("sacred way") or e.message:findi("faith in my heart") or e.message:findi("willing") or e.message:findi("azure idol of karana") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L22) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 24>25>26 | e.message:findi("prove myself worthy") or e.message:findi("dormant crystal sphere") or e.message:findi("unique to the rainkeeper") or e.message:findi("writ") → player:GetFaction(NPC) \< 2 and eq.get\_qglobals(NPC,player)\["galeweaver"\] == "1" → e.message:findi("prove myself worthy") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L27) \[Dormant Crystal Sphere / The Rainkeeper's Writ\] · Dormant, Crystal, Sphere, Rainkeeper's, Writ, successfully, understand, acquired, continue, endeavor · request • SummonCursorItem Ancient White Scroll #8962 |
| event\_say · 24>25>29 | e.message:findi("prove myself worthy") or e.message:findi("dormant crystal sphere") or e.message:findi("unique to the rainkeeper") or e.message:findi("writ") → player:GetFaction(NPC) \< 2 and eq.get\_qglobals(NPC,player)\["galeweaver"\] == "1" → e.message:findi("dormant crystal sphere") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L30) \[unique to The Rainkeeper\] · Norrath, Rainkeeper, Karana, Nearly, Karana's, Shrine, Throne, Thunder, Tanirun, Galeweaver, Tanirun's, unexplainable, crystallized, acceptance |
| event\_say · 24>25>31 | e.message:findi("prove myself worthy") or e.message:findi("dormant crystal sphere") or e.message:findi("unique to the rainkeeper") or e.message:findi("writ") → player:GetFaction(NPC) \< 2 and eq.get\_qglobals(NPC,player)\["galeweaver"\] == "1" → e.message:findi("unique to the rainkeeper") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L32) Tanirun's, However, Jaggedpine, Karana's, Solusek's, Eye, Neiroth, Tyrant, disappeared, duplicated, identical, faithful, retrieve · directions |
| event\_say · 24>25>33 | e.message:findi("prove myself worthy") or e.message:findi("dormant crystal sphere") or e.message:findi("unique to the rainkeeper") or e.message:findi("writ") → player:GetFaction(NPC) \< 2 and eq.get\_qglobals(NPC,player)\["galeweaver"\] == "1" → e.message:findi("writ") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L34) Gale, Weavers, Tanirun, Jaggedpine, Naundruar, None, Qeynos, Karana, constructed, established, ultimately, eternally, incurable · directions, standing |
| event\_say · 24>36 | e.message:findi("prove myself worthy") or e.message:findi("dormant crystal sphere") or e.message:findi("unique to the rainkeeper") or e.message:findi("writ") → player:GetFaction(NPC) \< 6 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L37) dedication, discuss, matters, cause, prove |
| event\_say · 24>38 | e.message:findi("prove myself worthy") or e.message:findi("dormant crystal sphere") or e.message:findi("unique to the rainkeeper") or e.message:findi("writ") → otherwise | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L39) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 47 | player:GetFaction(NPC) \< 2 and Azure Idol of Karana #8956 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L48) \[you wish to prove yourself worthy\] · Marvelously, Gale, Weavers, possessor, continue, suitable, yourself, further · request, directions, standing • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p • set\_global "galeweaver", "1", 1, "F" |
| event\_trade · 55 | player:GetFaction(NPC) \< 2 and The Rainkeeper's Writ #8964 + Dormant Crystal Sphere #8963 + Ancient White Scroll #8962 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L56) Orb, Gale, Plane, Sky, Weavers, Essence, destroying, extinguish, creatures, impressed, lifeblood · hunt, directions • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Dormant Gale Stone #17135 · XP 10000 · coin 0c 0s 0g 0p • delete\_global "galeweaver" |
| event\_trade · 63 | player:GetFaction(NPC) \< 2 and Orb of the Gale #8966 | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Annous_Pineshadow.lua#L64) Gale, Weavers, Bear, Rainkeeper, Weaver, Shrine, Karana, Eye, Karana's, Storm, successful, endeavors, unearthed, foremost · gratitude, greeting • Faction Residents of Jaggedpine #1597 15 • Faction Jaggedpine Treefolk #272 7 • Faction Protectors of Pine #302 7 • Faction Guards of Qeynos #262 1 • QuestReward The Gale Weaver #8967 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01813

**Banker Mardalson** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Banker_Mardalson.lua)

NPC candidates 181099

**Inputs** · hail / mixed reception

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Banker_Mardalson.lua#L3) \[mixed reception\] · Qeynos, Hold, Definitely, transferred, different, promotion, reception, gotten · greeting |
| event\_say · 4 | e.message:findi("mixed reception") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Banker_Mardalson.lua#L5) Throne, Karana's, Fury, Fort, Jaggedpine, Seems, apparently, settlement, embracing, between, change |

## T01814

**Cathleen Goodroot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cathleen_Goodroot.lua)

NPC candidates 181180

**Inputs** · hail / fort \| throne

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cathleen_Goodroot.lua#L3) appreciate, newcomers, yourself, protect, really · gratitude, greeting · variable |
| event\_say · 4 | e.message:findi("fort") or e.message:findi("throne") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cathleen_Goodroot.lua#L5) anything, paladins, whatever, doesn't, protect |

## T01835

**Chef Brargus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua)

NPC candidates 181071

**Inputs** · hail \| patty melt \| grilled cheese sandwich \| dryad pate / hail / dryad pate / patty melt / grilled cheese sandwich

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3>4 | e.message:findi("hail") or e.message:findi("patty melt") or e.message:findi("grilled cheese sandwich") or e.message:findi("dryad pate") → player:GetFaction(NPC) \< 6 → e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua#L5) Whatchoo · question |
| event\_say · 2>3>6 | e.message:findi("hail") or e.message:findi("patty melt") or e.message:findi("grilled cheese sandwich") or e.message:findi("dryad pate") → player:GetFaction(NPC) \< 6 → e.message:findi("dryad pate") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua#L7) \[Patty Melt\] · Nymph, Pate, Patty, Melt, disgusting, delicate, refined, making, recipe · question |
| event\_say · 2>3>8 | e.message:findi("hail") or e.message:findi("patty melt") or e.message:findi("grilled cheese sandwich") or e.message:findi("dryad pate") → player:GetFaction(NPC) \< 6 → e.message:findi("patty melt") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua#L9) \[Grilled Cheese Sandwich\] · Yeah, Grilled, Cheese, Sandwich, Sheesh, vegetarian, between, patty, stuck, whole · question |
| event\_say · 2>3>10 | e.message:findi("hail") or e.message:findi("patty melt") or e.message:findi("grilled cheese sandwich") or e.message:findi("dryad pate") → player:GetFaction(NPC) \< 6 → e.message:findi("grilled cheese sandwich") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua#L11) Brell's, Patty, Melt, Nymph, Pate, together, halfway, aren't, cheese, edible · request |
| event\_say · 2>13 | e.message:findi("hail") or e.message:findi("patty melt") or e.message:findi("grilled cheese sandwich") or e.message:findi("dryad pate") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 22 | player:GetFaction(NPC) \< 6 and Patty Melt #8194 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua#L23) Patty, Melt, Yeah, nearly, though, guess, isn't, wolfs • [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Chef_Brargus.lua#L24) scribbles, recipe, wanted, hands, paper · variable • QuestReward Elegant Pates #18430 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01815

**Cheyloh Greenwood** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua)

NPC candidates 181086

**Inputs** · hail / wares or talents / ancient suit of leather / path of devotion / prove myself worthy / pieces / rawhide leggings / leggings / polished jade acorns / myraephe the pure / sleeves / boots / bracer / gloves / circlet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 750 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L7) \[wares or talents\] · Fort, Jaggedpine, knowledge, hesitate, suitable, traveler, ancient · greeting |
| event\_say · 5>8 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L9) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 5>10 | e.message:findi("hail") → otherwise | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L11) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 13>14 | e.message:findi("wares or talents") → player:GetFactionValue(NPC) \>= 750 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L15) \[ancient suit of leather\] · Jaggedpine, Often, Rainkeeper, protectors, seamstress, dedicated, knowledge, precious · directions |
| event\_say · 13>16 | e.message:findi("wares or talents") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L17) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 13>18 | e.message:findi("wares or talents") → otherwise | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L19) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 21>22 | e.message:findi("ancient suit of leather") → player:GetFactionValue(NPC) \>= 750 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L23) \[path of devotion\] · Jaggedpine, Throne, Karana's, Thunder, Hymara, Cloudweaver, establishment, successfully, discovered, protecting, protection · request |
| event\_say · 21>24 | e.message:findi("ancient suit of leather") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L25) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 21>26 | e.message:findi("ancient suit of leather") → otherwise | [L27 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L27) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 29>30 | e.message:findi("path of devotion") → player:GetFactionValue(NPC) \>= 750 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L31) \[proven themselves worthy\] · fulfillment, components, conviction, themselves, abilities · standing |
| event\_say · 29>32 | e.message:findi("path of devotion") → player:GetFactionValue(NPC) \>= 0 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L33) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 29>34 | e.message:findi("path of devotion") → otherwise | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L35) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 37>38 | e.message:findi("prove myself worthy") → player:GetFactionValue(NPC) \>= 750 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L39) \[pieces\] · dedication, individual, declared, devotion, requires · variable |
| event\_say · 37>40 | e.message:findi("prove myself worthy") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L41) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 37>42 | e.message:findi("prove myself worthy") → otherwise | [L43 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L43) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 45>46 | e.message:findi("pieces") → player:GetFactionValue(NPC) \>= 750 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L47) \[leggings / sleeves / bracer / boots / gloves / circlet / acquire\] · Armor, Pine, Nolan, Greenwood, Tunic, specifically, components, individual, knowledge, necessary |
| event\_say · 45>48 | e.message:findi("pieces") → player:GetFactionValue(NPC) \>= 0 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L49) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 45>50 | e.message:findi("pieces") → otherwise | [L51 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L51) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 53>54 | e.message:findi("rawhide leggings") → player:GetFactionValue(NPC) \>= 750 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L55) Surefall, Glade, Lerian, Wyndrunner, Jaggedpine, Rainkeeper, Approach, Moss, Threaded, Rawhide, Leggings, unsurpassed, important, devotion |
| event\_say · 53>56 | e.message:findi("rawhide leggings") → player:GetFactionValue(NPC) \>= 0 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L57) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 53>58 | e.message:findi("rawhide leggings") → otherwise | [L59 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L59) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 61>62 | e.message:findi("leggings") → player:GetFactionValue(NPC) \>= 750 | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L63) \[Polished Jade Acorns / Moss Threaded Rawhide Leggings\] · Polished, Jade, Acorns, Moss, Threaded, Rawhide, Leggings, However, Through, recognition, components, preserving, protecting, selflessly · request, warning · variable |
| event\_say · 61>64 | e.message:findi("leggings") → player:GetFactionValue(NPC) \>= 0 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L65) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 61>66 | e.message:findi("leggings") → otherwise | [L67 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L67) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 69>70 | e.message:findi("polished jade acorns") → player:GetFactionValue(NPC) \>= 750 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L71) \[Myraephe the Pure\] · Every, Armor, Pine, Unfortunately, Blackburrow, Blackguard, Norrath, However, Myraephe, Pure, introduction, underground, passageway, different |
| event\_say · 69>72 | e.message:findi("polished jade acorns") → player:GetFactionValue(NPC) \>= 0 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L73) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 69>74 | e.message:findi("polished jade acorns") → otherwise | [L75 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L75) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 77>78 | e.message:findi("myraephe the pure") → player:GetFactionValue(NPC) \>= 750 | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L79) Hatchling, River, Potameides, Myraephe, Polished, Stone, Acorns, Seek, Myraede, Unkempt, Wood, Potameid, construction, development · request, directions |
| event\_say · 77>80 | e.message:findi("myraephe the pure") → player:GetFactionValue(NPC) \>= 0 | [L81 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L81) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 77>82 | e.message:findi("myraephe the pure") → otherwise | [L83 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L83) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 85>86 | e.message:findi("sleeves") → player:GetFactionValue(NPC) \>= 750 | [L87 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L87) Potameid, Hatchling, River, Protectors, Potameides, Polished, Jade, Leaves, Shark, Tooth, Sleeves, Seek, Lerian, Wyndrunner · request, directions |
| event\_say · 85>88 | e.message:findi("sleeves") → player:GetFactionValue(NPC) \>= 0 | [L89 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L89) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 85>90 | e.message:findi("sleeves") → otherwise | [L91 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L91) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 93>94 | e.message:findi("boots") → player:GetFactionValue(NPC) \>= 750 | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L95) Lerian, Wyndrunner, Surefall, Glade, Polished, Jade, Plates, Potameid, Guardians, Hatchling, River, Potameides, Mithril, Fern · request, directions, standing |
| event\_say · 93>96 | e.message:findi("boots") → player:GetFactionValue(NPC) \>= 0 | [L97 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L97) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 93>98 | e.message:findi("boots") → otherwise | [L99 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L99) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 101>102 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 750 | [L103 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L103) Nature's, Polished, Jade, Blossoms, Bracer, Braided, Pine, Potameid, Caves, Temptresses, Lerian, Wyndrunner, Surefall, Glade · directions, standing |
| event\_say · 101>104 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 0 | [L105 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L105) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 101>106 | e.message:findi("bracer") → otherwise | [L107 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L107) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 109>110 | e.message:findi("gloves") → player:GetFactionValue(NPC) \>= 750 | [L111 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L111) Polished, Jade, Studs, Forest, Woven, Gloves, Potameid, Caves, Matriarchs, Jaggedpine, Seek, Lerian, Surefall, Glade · directions, warning |
| event\_say · 109>112 | e.message:findi("gloves") → player:GetFactionValue(NPC) \>= 0 | [L113 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L113) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 109>114 | e.message:findi("gloves") → otherwise | [L115 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L115) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_say · 117>118 | e.message:findi("circlet") → player:GetFactionValue(NPC) \>= 750 | [L119 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L119) Nature, Polished, Jade, Tear, Lameriae, Alluring, Potameid, Temptress, Blackguard's, Blackguard, Shadowjade, Circlet, Jhaya, Wyndrunner · directions, conflict |
| event\_say · 117>120 | e.message:findi("circlet") → player:GetFactionValue(NPC) \>= 0 | [L121 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L121) Cheyloh, Greenwood, Nolan, Jaggedpine, Although, Rainkeeper, Glade, Qeynos, dismissing, adventure, countless, curiosity, immediate · request, greeting · variable |
| event\_say · 117>122 | e.message:findi("circlet") → otherwise | [L123 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L123) Rainkeeper, Residents, Jaggedpine, assistance, traveler, furrows, duties, return · request, standing |
| event\_trade · 131 | player:GetFactionValue(NPC) \>= 750 and Moss-Threaded Rawhide Leggings #8790 + Polished Jade Acorns #8769 | [L132 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L132) Excellent, Polished, Jade, Acorns, leggings, natural, friend, served, smiles · variable • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 2 • QuestReward Leggings of the Pine #8442 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 138 | player:GetFactionValue(NPC) \>= 750 and Shark Tooth Sleeves #8796 + Polished Jade Leaves #8795 | [L139 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L139) Marvelously, Polished, Jade, Leaves, recognized, knowledge, complete, embraced, selfless • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 2 • QuestReward Sleeves of the Pine #8445 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 145 | player:GetFactionValue(NPC) \>= 750 and Mithril Fern Boots #8877 + Polished Jade Plate #8876 | [L146 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L146) Aaaah, Lerian's, appropriately, enchantment, compromise, dedication, expertly · gratitude • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 2 • QuestReward Boots of the Pine #8758 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 152 | player:GetFactionValue(NPC) \>= 750 and Bracer of Braided Pine #8865 + Polished Jade Blossoms #8864 | [L153 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L153) Marvelously, Polished, Jade, Blossoms, recognized, knowledge, complete, embraced, nature's • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 2 • QuestReward Bracer of the Pine #8499 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 159 | player:GetFactionValue(NPC) \>= 750 and Forest Woven Gloves #8871 + Polished Jade Studs #8870 | [L160 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L160) Jade, Studs, Forest, Woven, Gloves, Although, Lerian's, underestimated, enchantment, displaying, protection, selflessly · gratitude · variable • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 2 • QuestReward Gloves of the Pine #8757 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 166 | player:GetFactionValue(NPC) \>= 750 and Shadowjade Circlet #8883 + Polished Jade Tear #8882 | [L167 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Cheyloh_Greenwood.lua#L167) Marvelously, Polished, Jade, Tear, recognized, shadowjade, knowledge, embraced, nature's • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 2 • QuestReward Circlet of the Pine #8759 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01816

**Derick Goodroot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Derick_Goodroot.lua)

NPC candidates 181160

**Inputs** · hail / river / potameid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Derick_Goodroot.lua#L3) \[river\] · Can't, There's, Qeynos, Banker, Mardalson, important, traipsing, anything, inequity, arrived · request, question |
| event\_say · 4 | e.message:findi("river") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Derick_Goodroot.lua#L5) \[potameids\] · Yeah, Say, They'll, potameids, yourself, happy, river, visit · directions, greeting |
| event\_say · 6 | e.message:findi("potameid") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Derick_Goodroot.lua#L7) Potameids, Water, Nymphs, Legend, Unkempt, Woods, Queen, intruders, crossing, entering, everyone, already · standing |

## T01817

**Diedra Twothorns** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Diedra_Twothorns.lua)

NPC candidates 181161

**Inputs** · hail / fort / throne

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Diedra_Twothorns.lua#L3) Another, Qeynos, Karana-knows, daughter, heathens, newcomer, sneaking, against · standing |
| event\_say · 4 | e.message:findi("fort") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Diedra_Twothorns.lua#L5) Jeremy, Leafrunner's, Karana, forgetting, punishment, mother's, against, changed |
| event\_say · 6 | e.message:findi("throne") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Diedra_Twothorns.lua#L7) Throne, Karana's, Fury, Surely, forgetting, settlement, insolence, chastise, allowed · directions |

## T01818

**Donna Twothorns** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Donna_Twothorns.lua)

NPC candidates 181163

**Inputs** · hail / fort \| throne

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Donna_Twothorns.lua#L3) exciting, coming, lately, people, it's · greeting |
| event\_say · 4 | e.message:findi("fort") or e.message:findi("throne") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Donna_Twothorns.lua#L5) Karana's, superstitious, everything, punishment, actually, changing · trade |

## T01819

**Farkus Grime** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua)

NPC candidates 181164

**Inputs** · hail / diseased bear liver / truly serious

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L8) Hmm · question |
| event\_say · 9 | e.message:findi("diseased bear liver") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L10) \[truly serious\] · philosophy, dangerous, clenches, mention, serious · conflict, question |
| event\_say · 11 | e.message:findi("truly serious") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L12) follow, little, we'll, chat |
| event\_say · 11>13 | e.message:findi("truly serious") → NPC.X == 1830 and NPC.Y == 1316 | move\_to 1390, 1360, 19, 0, true |
| event\_say · 11>15 | e.message:findi("truly serious") → NPC.X == 1390 and NPC.Y == 1360 and already\_tell == 0 | set\_timer "Secrets", 2000 |
| event\_timer · 23 | e.timer == "Secrets" | set\_timer "Secrets", 7000 |
| event\_timer · 23>26 | e.timer == "Secrets" → tellpause == 1 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L27) Plaguebringer, blessing, across, allied, pegged, spread |
| event\_timer · 23>28 | e.timer == "Secrets" → tellpause == 2 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L29) delighted, so-called, sacred', assist, defile · question |
| event\_timer · 23>30 | e.timer == "Secrets" → tellpause == 3 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L31) However, outstanding, loyalty, course, settle, score |
| event\_timer · 23>32 | e.timer == "Secrets" → tellpause == 4 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L33) Qeynos, Nash, assassinate, defile, bears, guard, thorn · request |
| event\_timer · 23>34 | e.timer == "Secrets" → tellpause == 5 | move\_to 1830, 1316, -12, 220, true • stop\_timer "Secrets" |
| event\_trade · 46 | Head of Guard Nash #8276 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L47) You've, outside, bear, done, i'll, lure • start 41 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 54 | e.wp == 3 | [L55 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L55) holds, bear, food · question • signal a\_docile\_bear · 181102, 1 |
| event\_waypoint\_arrive · 57 | e.wp == 4 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L58) Follow, little, bear |
| event\_waypoint\_arrive · 59 | e.wp == 5 | [L60 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L60) tainted, gives, bear, food |
| event\_waypoint\_arrive · 61 | e.wp == 6 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Farkus_Grime.lua#L62) diseased, maddened, suitable, harvest, illness • signal a\_docile\_bear · 181102, 2 |

## T01820

**Guard Bossamir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Bossamir.lua)

NPC candidates 181195

**Inputs** · hail / concerned / upper echelon / powerful warrior

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Bossamir.lua#L3) \[concerned\] · Fort, Jaggedpine, Sergeant, Caelin, Blackburrow, concerned, confident, against, battles, hearing · greeting · variable |
| event\_say · 4 | e.message:findi("concerned") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Bossamir.lua#L5) \[upper echelon\] · Though, Qeynos, disturbing, experience, leadership, confident, foolishly · directions |
| event\_say · 6 | e.message:findi("upper echelon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Bossamir.lua#L7) \[powerful warrior\] · Blackburrow, Captains, Elite, Guards, Gnolls, Qeynos, Even, disturbing, mastermind, citizens, powerful, arrange |
| event\_say · 8 | e.message:findi("powerful warrior") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Bossamir.lua#L9) According, Kane, Bayle, Ebon, Strongbear, inevitable, underlings, gullible, invasion, possible |

## T01821

**Guard Finewine** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua)

NPC candidates 181173

**Inputs** · hail / bossamir / pate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L5) \[Bossamir\] · Yeah, Lovely, Humid, Bossamir, Why-oh, Qeynos, why-oh-why, assigned, ravaging, animals, finding · question |
| event\_say · 6 | e.message:findi("bossamir") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L7) Hmm, Yeah, According, Bossamir, Woe, Sergeant, Caelin, Kane, Antonica, completely, settlement, colleague, miserable, backward |
| event\_say · 8>9 | e.message:findi("pate") → player:GetFaction(NPC) \< 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L10) Pate, actually, feeling, warning, faint, maybe · request, warning |
| event\_say · 8>11 | e.message:findi("pate") → player:GetFaction(NPC) \< 7 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L12) dedication, discuss, matters, cause, prove |
| event\_say · 8>13 | e.message:findi("pate") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 22 | player:GetFaction(NPC) \< 5 and Official Warning #8283 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L23) Maybe, suggestions, pedestrian, anything, breeding, decrepit · request, standing, question |
| event\_trade · 24 | player:GetFaction(NPC) \< 5 and (Dryad Pate #8199 or Potameid Pate #8198) | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L25) Rather, Brandy, Panther, Liver, Prepare, Pate, interesting, whatever, instead, mayhaps, peasant · request, warning • QuestReward Finewine Family Brandy #8284 + Official Warning #8283 |
| event\_trade · 27 | player:GetFaction(NPC) \< 5 and Panther Pate #8278 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Guard_Finewine.lua#L28) Hard, Sergeant, Caelin, clearing, already, hideous, perfect, reports · question • QuestReward Stack of Shift Reports #8279 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01822

**Jeremy Leafrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Jeremy_Leafrunner.lua)

NPC candidates 181090

**Inputs** · hail / Fort Jaggedpine / planning a trip to Felwithe / willing to deliver a letter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Jeremy_Leafrunner.lua#L5) \[Fort Jaggedpine\] · Nice, Qeynos, Fort, Jaggedpine, appreciate, defense, offered, really, isn't · gratitude, greeting, question · variable |
| event\_say · 6 | e.message:findi("Fort Jaggedpine") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Jeremy_Leafrunner.lua#L7) \[planning a trip to Felwithe\] · That's, Felwithe, grandfather, grandmother, planning, anyway, passed · standing, question |
| event\_say · 8 | e.message:findi("planning a trip to Felwithe") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Jeremy_Leafrunner.lua#L9) \[willing to deliver a letter\] · grandmother, deliver, willing, letter, days · request, question |
| event\_say · 10 | e.message:findi("willing to deliver a letter") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Jeremy_Leafrunner.lua#L11) Elishia, appreciate, really, thanks, bunch · request, gratitude • SummonCursorItem Letter to Elishia #8969 |
| event\_trade · 19 | Letter to Jeremy #8970 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Jeremy_Leafrunner.lua#L20) gratitude • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01844

**jpfwar** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua)

NPC candidates 181070, 181192, 181016, 181028, 181048, 181049

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| BarducksDeath · - | — | signal #setup · 181192, 1 |
| WarSignal · 90 | e.signal == 1 | set\_timer "timertostart", 300000 |
| WarSignal · 92 | e.signal == 2 | stop\_timer "gnollspawn" • set\_timer "WarEnd", 600000 |
| WarSignal · 95>96 | e.signal == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181041) | [L97 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L97) Another, Quickly, someone, down |
| WarSignal · 95>98 | e.signal == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181026) | [L99 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L99) next |
| WarSignal · 95>101 | e.signal == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181028) | [L102 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L102) Regroup, broken, doomed, gnolls, harder, we're |
| WarSignal · 104 | e.signal == 4 | spawn2 ##Sergeant\_Caelin · 181028, 0, 0, 1988, 1084, -11, 196 • set\_timer "gnollspawn", 3000 |
| WarTimer · 113 | e.timer == "timertostart" | [L115 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L115) Brothers, Destroy, Barducks, Darkpaw, settlement, inhuman, revenge, forest, calls · hunt • stop\_timer "timertostart" • set\_timer "gnollspawn", 3000 |
| WarTimer · 117 | e.timer == "WarEnd" | stop\_timer "WarEnd" • depop\_all 181016 • depop\_all 181047 • depop id |
| WarTimer · 126>129 | e.timer == "gnollspawn" → gnollcount == 1 | VillageWarSpawn VillageWarSpawn e • StaticVillageDepop StaticVillageDepop e |
| WarTimer · 126>132 | e.timer == "gnollspawn" → gnollcount == 2 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>134 | e.timer == "gnollspawn" → gnollcount == 3 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>134>136 | e.timer == "gnollspawn" → gnollcount == 3 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll00.ID) | MoveTo 1878, 1086, -10, 0, true |
| WarTimer · 126>139 | e.timer == "gnollspawn" → gnollcount == 4 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>139>141 | e.timer == "gnollspawn" → gnollcount == 4 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll01.ID) | MoveTo 1840, 1078, -10, 0, true |
| WarTimer · 126>144 | e.timer == "gnollspawn" → gnollcount == 5 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>144>146 | e.timer == "gnollspawn" → gnollcount == 5 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll02.ID) | MoveTo 1892, 1053, -10, 0, true |
| WarTimer · 126>149 | e.timer == "gnollspawn" → gnollcount == 6 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>149>151 | e.timer == "gnollspawn" → gnollcount == 6 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll03.ID) | MoveTo 2059, 1055, -11, 0, true |
| WarTimer · 126>154 | e.timer == "gnollspawn" → gnollcount == 7 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>154>156 | e.timer == "gnollspawn" → gnollcount == 7 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll04.ID) | MoveTo 2096, 1072, -11, 0, true |
| WarTimer · 126>159 | e.timer == "gnollspawn" → gnollcount == 8 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>159>161 | e.timer == "gnollspawn" → gnollcount == 8 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll05.ID) | MoveTo 2096, 1079, -11, 0, true |
| WarTimer · 126>164 | e.timer == "gnollspawn" → gnollcount == 9 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>164>166 | e.timer == "gnollspawn" → gnollcount == 9 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll06.ID) | MoveTo 2013, 1090, -11, 0, true |
| WarTimer · 126>169 | e.timer == "gnollspawn" → gnollcount == 10 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>169>171 | e.timer == "gnollspawn" → gnollcount == 10 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll07.ID) | MoveTo 2016, 1108, -11, 0, true |
| WarTimer · 126>174 | e.timer == "gnollspawn" → gnollcount == 11 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>174>176 | e.timer == "gnollspawn" → gnollcount == 11 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll08.ID) | MoveTo 2049, 1123, -11, 0, true |
| WarTimer · 126>179 | e.timer == "gnollspawn" → gnollcount == 12 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>179>181 | e.timer == "gnollspawn" → gnollcount == 12 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll09.ID) | MoveTo 1919, 1259, -11, 0, true |
| WarTimer · 126>184 | e.timer == "gnollspawn" → gnollcount == 13 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>184>186 | e.timer == "gnollspawn" → gnollcount == 13 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll10.ID) | MoveTo 1953, 1329, -11, 0, true |
| WarTimer · 126>189 | e.timer == "gnollspawn" → gnollcount == 14 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>189>191 | e.timer == "gnollspawn" → gnollcount == 14 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll11.ID) | MoveTo 2048, 1211, -12, 0, true |
| WarTimer · 126>194 | e.timer == "gnollspawn" → gnollcount == 15 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>194>196 | e.timer == "gnollspawn" → gnollcount == 15 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll12.ID) | MoveTo 1981, 957, -12, 0, true |
| WarTimer · 126>199 | e.timer == "gnollspawn" → gnollcount == 16 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>199>201 | e.timer == "gnollspawn" → gnollcount == 16 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll13.ID) | MoveTo 1994, 1084, -11, 0, true |
| WarTimer · 126>204>205 | e.timer == "gnollspawn" → gnollcount == 17 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll14.ID) | MoveTo 1994, 1084, -11, 0, true |
| WarTimer · 126>204 | e.timer == "gnollspawn" → gnollcount == 17 | set\_timer "gnollspawn", 245000 |
| WarTimer · 126>209 | e.timer == "gnollspawn" → gnollcount == 18 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>211 | e.timer == "gnollspawn" → gnollcount == 19 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>211>213 | e.timer == "gnollspawn" → gnollcount == 19 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll15.ID) | MoveTo 1878, 1086, -10, 0, true |
| WarTimer · 126>216 | e.timer == "gnollspawn" → gnollcount == 20 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>216>218 | e.timer == "gnollspawn" → gnollcount == 20 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll16.ID) | MoveTo 1840, 1078, -10, 0, true |
| WarTimer · 126>221 | e.timer == "gnollspawn" → gnollcount == 21 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>221>223 | e.timer == "gnollspawn" → gnollcount == 21 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll17.ID) | MoveTo 1892, 1053, -10, 0, true |
| WarTimer · 126>226 | e.timer == "gnollspawn" → gnollcount == 22 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>226>228 | e.timer == "gnollspawn" → gnollcount == 22 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll18.ID) | MoveTo 2059, 1055, -11, 0, true |
| WarTimer · 126>231 | e.timer == "gnollspawn" → gnollcount == 23 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>231>233 | e.timer == "gnollspawn" → gnollcount == 23 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll19.ID) | MoveTo 2096, 1072, -11, 0, true |
| WarTimer · 126>236 | e.timer == "gnollspawn" → gnollcount == 24 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>236>238 | e.timer == "gnollspawn" → gnollcount == 24 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll20.ID) | MoveTo 2096, 1079, -11, 0, true |
| WarTimer · 126>241 | e.timer == "gnollspawn" → gnollcount == 25 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>241>243 | e.timer == "gnollspawn" → gnollcount == 25 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll21.ID) | MoveTo 2013, 1090, -11, 0, true |
| WarTimer · 126>246 | e.timer == "gnollspawn" → gnollcount == 26 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>246>248 | e.timer == "gnollspawn" → gnollcount == 26 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll22.ID) | MoveTo 2016, 1108, -11, 0, true |
| WarTimer · 126>251 | e.timer == "gnollspawn" → gnollcount == 27 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>251>253 | e.timer == "gnollspawn" → gnollcount == 27 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll23.ID) | MoveTo 2049, 1123, -11, 0, true |
| WarTimer · 126>256 | e.timer == "gnollspawn" → gnollcount == 28 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>256>258 | e.timer == "gnollspawn" → gnollcount == 28 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll24.ID) | MoveTo 1919, 1259, -11, 0, true |
| WarTimer · 126>261 | e.timer == "gnollspawn" → gnollcount == 29 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>261>263 | e.timer == "gnollspawn" → gnollcount == 29 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll25.ID) | MoveTo 1953, 1329, -11, 0, true |
| WarTimer · 126>266 | e.timer == "gnollspawn" → gnollcount == 30 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>266>268 | e.timer == "gnollspawn" → gnollcount == 30 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll26.ID) | MoveTo 2048, 1211, -12, 0, true |
| WarTimer · 126>271 | e.timer == "gnollspawn" → gnollcount == 31 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>271>273 | e.timer == "gnollspawn" → gnollcount == 31 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll27.ID) | MoveTo 1981, 957, -12, 0, true |
| WarTimer · 126>276 | e.timer == "gnollspawn" → gnollcount == 32 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>276>278 | e.timer == "gnollspawn" → gnollcount == 32 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll28.ID) | MoveTo 1994, 1084, -11, 0, true |
| WarTimer · 126>281>282 | e.timer == "gnollspawn" → gnollcount == 33 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll29.ID) | MoveTo 1994, 1084, -11, 0, true |
| WarTimer · 126>281 | e.timer == "gnollspawn" → gnollcount == 33 | set\_timer "gnollspawn", 245000 |
| WarTimer · 126>286 | e.timer == "gnollspawn" → gnollcount == 34 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>288 | e.timer == "gnollspawn" → gnollcount == 35 | GnollSpawnLocation GnollSpawnLocation spn • spawn2 a\_gnoll\_assassin · 181047, 0, 0, 2027, 1140, -12, 0 |
| WarTimer · 126>288>291 | e.timer == "gnollspawn" → gnollcount == 35 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll30.ID) | MoveTo 1878, 1086, -10, 0, true |
| WarTimer · 126>294 | e.timer == "gnollspawn" → gnollcount == 36 | GnollSpawnLocation GnollSpawnLocation spn • spawn2 a\_gnoll\_assassin · 181047, 0, 0, 1852, 1269, -12, 0 |
| WarTimer · 126>294>297 | e.timer == "gnollspawn" → gnollcount == 36 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll31.ID) | MoveTo 1840, 1078, -10, 0, true |
| WarTimer · 126>294>300 | e.timer == "gnollspawn" → gnollcount == 36 → eq.get\_entity\_list():IsMobSpawnedByEntityID(assassin1.ID) | MoveTo 2013, 1090, -11, 0, true |
| WarTimer · 126>303 | e.timer == "gnollspawn" → gnollcount == 37 | GnollSpawnLocation GnollSpawnLocation spn • spawn2 a\_gnoll\_assassin · 181047, 0, 0, 1794, 1042, -12, 0 |
| WarTimer · 126>303>306 | e.timer == "gnollspawn" → gnollcount == 37 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll32.ID) | MoveTo 1892, 1053, -10, 0, true |
| WarTimer · 126>303>309 | e.timer == "gnollspawn" → gnollcount == 37 → eq.get\_entity\_list():IsMobSpawnedByEntityID(assassin2.ID) | MoveTo 1953, 1329, -11, 0, true |
| WarTimer · 126>312 | e.timer == "gnollspawn" → gnollcount == 38 | GnollSpawnLocation GnollSpawnLocation spn • spawn2 a\_gnoll\_assassin · 181047, 0, 0, 2031, 1148, -12, 0 |
| WarTimer · 126>312>315 | e.timer == "gnollspawn" → gnollcount == 38 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll33.ID) | MoveTo 2059, 1055, -11, 0, true |
| WarTimer · 126>312>318 | e.timer == "gnollspawn" → gnollcount == 38 → eq.get\_entity\_list():IsMobSpawnedByEntityID(assassin3.ID) | MoveTo 1892, -829, -10, 0, true |
| WarTimer · 126>321 | e.timer == "gnollspawn" → gnollcount == 39 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>321>323 | e.timer == "gnollspawn" → gnollcount == 39 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll34.ID) | MoveTo 2096, 1072, -11, 0, true |
| WarTimer · 126>321>326 | e.timer == "gnollspawn" → gnollcount == 39 → eq.get\_entity\_list():IsMobSpawnedByEntityID(assassin4.ID) | MoveTo 2096, 1072, -11, 0, true |
| WarTimer · 126>329 | e.timer == "gnollspawn" → gnollcount == 40 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>329>331 | e.timer == "gnollspawn" → gnollcount == 40 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll35.ID) | MoveTo 2096, 1079, -11, 0, true |
| WarTimer · 126>334 | e.timer == "gnollspawn" → gnollcount == 41 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>334>336 | e.timer == "gnollspawn" → gnollcount == 41 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll36.ID) | MoveTo 2013, 1090, -11, 0, true |
| WarTimer · 126>339 | e.timer == "gnollspawn" → gnollcount == 42 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>339>341 | e.timer == "gnollspawn" → gnollcount == 42 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll37.ID) | MoveTo 2016, 1108, -11, 0, true |
| WarTimer · 126>344 | e.timer == "gnollspawn" → gnollcount == 43 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>344>346 | e.timer == "gnollspawn" → gnollcount == 43 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll38.ID) | MoveTo 2049, 1123, -11, 0, true |
| WarTimer · 126>349 | e.timer == "gnollspawn" → gnollcount == 44 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>349>351 | e.timer == "gnollspawn" → gnollcount == 44 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll39.ID) | MoveTo 1919, 1259, -11, 0, true |
| WarTimer · 126>354 | e.timer == "gnollspawn" → gnollcount == 45 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>354>356 | e.timer == "gnollspawn" → gnollcount == 45 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll40.ID) | MoveTo 1953, 1329, -11, 0, true |
| WarTimer · 126>359 | e.timer == "gnollspawn" → gnollcount == 46 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>359>361 | e.timer == "gnollspawn" → gnollcount == 46 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll41.ID) | MoveTo 2048, 1211, -12, 0, true |
| WarTimer · 126>364 | e.timer == "gnollspawn" → gnollcount == 47 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>364>366 | e.timer == "gnollspawn" → gnollcount == 47 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll42.ID) | MoveTo 1981, 957, -12, 0, true |
| WarTimer · 126>369 | e.timer == "gnollspawn" → gnollcount == 48 | GnollSpawnLocation GnollSpawnLocation spn |
| WarTimer · 126>369>371 | e.timer == "gnollspawn" → gnollcount == 48 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll43.ID) | MoveTo 1994, 1084, -11, 0, true |
| WarTimer · 126>374>375 | e.timer == "gnollspawn" → gnollcount == 49 → eq.get\_entity\_list():IsMobSpawnedByEntityID(gnoll44.ID) | MoveTo 1994, 1084, -11, 0, true |
| WarTimer · 126>374 | e.timer == "gnollspawn" → gnollcount == 49 | set\_timer "gnollspawn", 245000 |
| WarTimer · 126>379>380 | e.timer == "gnollspawn" → gnollcount == 50 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181028) and villagedeathcount == 0 | [L383 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L383) Darkpaw, Prepare, yourselves, brothers, defeated, distance, inhuman • stop\_timer "gnollspawn" • GnollSpawnLocation GnollSpawnLocation spn • depop 181028 |
| WarTimer · 126>388 | e.timer == "gnollspawn" → gnollcount == 51 | stop\_timer "gnollspawn" • set\_timer "FinalWarEnd", 900000 |
| WarTimer · 126>388>391>392 | e.timer == "gnollspawn" → gnollcount == 51 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181028) → villagedeathcount \>= 5 | [L393 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L393) Karana, compensated, innocents, assisted, dreadful, perished · question |
| WarTimer · 126>388>391>394 | e.timer == "gnollspawn" → gnollcount == 51 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181028) → villagedeathcount \> 0 | [L395 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L395) Alas, Fort, Jaggedpine, defending, residents, perished, rewarded, appears |
| WarTimer · 126>388>391>396 | e.timer == "gnollspawn" → gnollcount == 51 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181028) → villagedeathcount == 0 | [L397 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L397) spectacular, assisted, casualty, everyone, rewarded · gratitude |
| WarTimer · 126>388>391 | e.timer == "gnollspawn" → gnollcount == 51 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181028) | depop\_all 181016 • depop\_all 181047 • unique\_spawn Sergeant\_Caelin · 181048, 0, 0, 1988, 1084, -11, 196 • depop 181028 |
| WarTimer · 405 | e.timer == "FinalWarEnd" | stop\_timer "FinalWarEnd" • depop 181048 • depop id |
| WarTimer · 405>407 | e.timer == "FinalWarEnd" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(181048) | [L408 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L408) everyone, rest · gratitude |
| SergeantDeath · - | — | signal #setup · 181192, 2 |
| SergeantSay · 428 | e.message:findi("hail") | [L429 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L429) compensate, efforts, however, protect, suggest · greeting, standing · variable |
| DeathCount · - | — | signal #setup · 181192, 3 |
| SergeantTrade · 441 | Runed Gnollish Tome #8368 |  |
| SergeantTrade · 441>442 | Runed Gnollish Tome #8368 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Cloth Cord of Mourning #8389 \| Blue Colored Fluid #8392 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 441>445 | Runed Gnollish Tome #8368 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Bracelet of the Defender #8384 \| Cloth Cord of Mourning #8389 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 441>448 | Runed Gnollish Tome #8368 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Bracelet of the Defender #8384 \| Orb of the Defender #8376 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · 452 | Gnoll Warriors Crest #8369 |  |
| SergeantTrade · 452>453 | Gnoll Warriors Crest #8369 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Belt of Mourning #8390 \| Good Berries #8393 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 452>456 | Gnoll Warriors Crest #8369 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Bracer of the Defender #8385 \| Belt of Mourning #8390 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 452>459 | Gnoll Warriors Crest #8369 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Bracer of the Defender #8385 \| Long Sword of the Defender #8377 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · 463 | Book of Gnollish Hymns #8370 |  |
| SergeantTrade · 463>464 | Book of Gnollish Hymns #8370 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Belt of Mourning #9187 \| Feline Elixir #8394 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 463>467 | Book of Gnollish Hymns #8370 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Bracer of the Defender #9174 \| Belt of Mourning #9187 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 463>470 | Book of Gnollish Hymns #8370 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Bracer of the Defender #9174 \| Mace of the Defender #8378 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · 474 | Gnoll Pitfighter Gloves #8371 |  |
| SergeantTrade · 474>475 | Gnoll Pitfighter Gloves #8371 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Sash of Mourning #8391 \| Griffon Wing #8395 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 474>478 | Gnoll Pitfighter Gloves #8371 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Wrist Wraps of the Defender #8386 \| Sash of Mourning #8391 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 474>481 | Gnoll Pitfighter Gloves #8371 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Wrist Wraps of the Defender #8386 \| Sash of Mourning #8391 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · 485 | Gnollish Holy Symbol #8372 |  |
| SergeantTrade · 485>486 | Gnollish Holy Symbol #8372 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Sash of Mourning #9189 \| Elixir of Promise #8396 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 485>489 | Gnollish Holy Symbol #8372 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Wristband of the Defender #8388 \| Sash of Mourning #9189 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 485>492 | Gnollish Holy Symbol #8372 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Wristband of the Defender #8388 \| Helm of the Defender #8380 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · 496 | Stolen Seeds #8373 |  |
| SergeantTrade · 496>497 | Stolen Seeds #8373 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Sash of Mourning #9190 \| Essence of Rose #8397 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 496>500 | Stolen Seeds #8373 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Wrist Guards of the Defender #8387 \| Sash of Mourning #9190 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 496>503 | Stolen Seeds #8373 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Wrist Guards of the Defender #8387 \| Circlet of the Defender #8381 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · 507 | Gnoll Oracle Medicine Bag #8374 |  |
| SergeantTrade · 507>508 | Gnoll Oracle Medicine Bag #8374 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Sash of Mourning #9191 \| Herb of Recovery #8398 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 507>511 | Gnoll Oracle Medicine Bag #8374 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Sash of Mourning #9191 \| Wristband of the Defender #9186 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 507>514 | Gnoll Oracle Medicine Bag #8374 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Wreath of the Defender #8382 \| Wristband of the Defender #9186 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · 518 | Gnoll Dousing Rod #8375 |  |
| SergeantTrade · 518>519 | Gnoll Dousing Rod #8375 → villagedeathcount \>= 5 | ThirdTier ThirdTier e • QuestReward pool Belt of Mourning #9188 \| Fiery Red Fluid #8399 · XP 5000 · coin 0c 0s 0g 0p |
| SergeantTrade · 518>522 | Gnoll Dousing Rod #8375 → villagedeathcount \> 0 | SecondTier SecondTier e • QuestReward pool Bracer of the Defender #9185 \| Belt of Mourning #9188 · XP 10000 · coin 0c 0s 0g 0p |
| SergeantTrade · 518>525 | Gnoll Dousing Rod #8375 → villagedeathcount == 0 | FirstTier FirstTier e • QuestReward pool Bracer of the Defender #9185 \| Coif of the Defender #8383 · XP 15000 · coin 0c 0s 0g 0p |
| SergeantTrade · - | — | return\_items NPC, player, e.trade |
| JardorWaypoint · 538 | e.wp == 2 | signal #setup · 181192, 4 |
| JardorDeath · - | — | signal #setup · 181192, 4 |
| ThirdTier · - | — | [L558 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L558) Alas, assistance, gratitude, protect, valiant, mostly · request · variable |
| ThirdTier · - | — | Faction Residents of Jaggedpine #1597 10 |
| ThirdTier · - | — | Faction Jaggedpine Treefolk #272 5 |
| ThirdTier · - | — | Faction Protectors of Pine #302 5 |
| ThirdTier · - | — | Faction Guards of Qeynos #262 1 |
| SecondTier · - | — | [L566 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L566) Without, Loss, Wear, remembrance, indeed, things, tragic, thing · gratitude |
| SecondTier · - | — | Faction Residents of Jaggedpine #1597 25 |
| SecondTier · - | — | Faction Jaggedpine Treefolk #272 12 |
| SecondTier · - | — | Faction Protectors of Pine #302 12 |
| SecondTier · - | — | Faction Guards of Qeynos #262 2 |
| FirstTier · - | — | [L574 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/encounters/jpfwar.lua#L574) excellent, reward, lives, part, work · request, gratitude |
| FirstTier · - | — | Faction Residents of Jaggedpine #1597 50 |
| FirstTier · - | — | Faction Jaggedpine Treefolk #272 25 |
| FirstTier · - | — | Faction Protectors of Pine #302 25 |
| FirstTier · - | — | Faction Guards of Qeynos #262 5 |
| VillageWarSpawn · - | — | spawn2 ##Shayna\_Thunderhand · 181019, 0, 0, 2083, 1120, -11, 104 |
| VillageWarSpawn · - | — | spawn2 ##Kaithys\_Galestrider · 181020, 0, 0, 1895, 1007, -11, 127 |
| VillageWarSpawn · - | — | spawn2 ##Annous\_Pineshadow · 181021, 0, 0, 2074, 1206, -12, 208 |
| VillageWarSpawn · - | — | spawn2 ##Lady\_Deira · 181023, 0, 0, 1970, 1233, -11, 126 |
| VillageWarSpawn · - | — | spawn2 ##Nolan\_Greenwood · 181024, 0, 0, 1820, 1064, -10, 64 |
| VillageWarSpawn · - | — | spawn2 ##Cheyloh\_Greenwood · 181025, 0, 0, 1967, 1267, -11, 126 |
| VillageWarSpawn · - | — | spawn2 ##Guard\_Finewine · 181026, 0, 0, 1931, 1225, -11, 131 |
| VillageWarSpawn · - | — | spawn2 ##Guard\_Bossamir · 181027, 0, 0, 1856, 1000, -10, 130 |
| VillageWarSpawn · - | — | spawn2 ##Sergeant\_Caelin · 181028, 0, 0, 1988, 1084, -11, 196 |
| VillageWarSpawn · - | — | spawn2 ##Jeremy\_Leafrunner · 181029, 0, 0, 1981, 957, -13, 227 |
| VillageWarSpawn · - | — | spawn2 ##Derick\_Goodroot · 181031, 0, 0, 1953, 1329, -11, 132 |
| VillageWarSpawn · - | — | spawn2 ##Cathleen\_Goodroot · 181033, 0, 0, 1919, 1259, -11, 3 |
| VillageWarSpawn · - | — | spawn2 ##Selia\_Wetstone · 181034, 0, 0, 2049, 1115, -11, 137 |
| VillageWarSpawn · - | — | spawn2 ##Morgan\_Wetstone · 181035, 0, 0, 2020, 1108, -11, 72 |
| VillageWarSpawn · - | — | spawn2 ##Tallien\_Brightflash · 181036, 0, 0, 2020, 1090, -11, 72 |
| VillageWarSpawn · - | — | spawn2 ##Nerdala\_Darkcloud · 181038, 0, 0, 2088, 1079, -11, 197 |
| VillageWarSpawn · - | — | spawn2 ##Pergan\_Darkcloud · 181040, 0, 0, 2088, 1072, -11, 197 |
| VillageWarSpawn · - | — | spawn2 ##Banker\_Mardalson · 181041, 0, 0, 2059, 1055, -11, 6 |
| VillageWarSpawn · - | — | spawn2 ##Ralleford\_Twothorns · 181042, 0, 0, 1892, 1053, -10, 194 |
| VillageWarSpawn · - | — | spawn2 ##Donna\_Twothorns · 181045, 0, 0, 1840, 1078, -10, 10 |
| VillageWarSpawn · - | — | spawn2 ##Diedra\_Twothorns · 181046, 0, 0, 1878, 1086, -10, 137 |
| StaticVillageDepop · - | — | depop\_with\_timer 181175 |
| StaticVillageDepop · - | — | depop\_with\_timer 181205 |
| StaticVillageDepop · - | — | depop\_with\_timer 181166 |
| StaticVillageDepop · - | — | depop\_with\_timer 181103 |
| StaticVillageDepop · - | — | depop\_with\_timer 181085 |
| StaticVillageDepop · - | — | depop\_with\_timer 181086 |
| StaticVillageDepop · - | — | depop\_with\_timer 181173 |
| StaticVillageDepop · - | — | depop\_with\_timer 181195 |
| StaticVillageDepop · - | — | depop\_with\_timer 181206 |
| StaticVillageDepop · - | — | depop\_with\_timer 181090 |
| StaticVillageDepop · - | — | depop\_with\_timer 181160 |
| StaticVillageDepop · - | — | depop\_with\_timer 181180 |
| StaticVillageDepop · - | — | depop\_with\_timer 181182 |
| StaticVillageDepop · - | — | depop\_with\_timer 181203 |
| StaticVillageDepop · - | — | depop\_with\_timer 181210 |
| StaticVillageDepop · - | — | depop\_with\_timer 181165 |
| StaticVillageDepop · - | — | depop\_with\_timer 181179 |
| StaticVillageDepop · - | — | depop\_with\_timer 181099 |
| StaticVillageDepop · - | — | depop\_with\_timer 181183 |
| StaticVillageDepop · - | — | depop\_with\_timer 181163 |
| StaticVillageDepop · - | — | depop\_with\_timer 181161 |
| GnollSpawnLocation · 631 | gnollspawn \< 2 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 732, 1382, -29, 0 |
| GnollSpawnLocation · 633 | gnollspawn \< 4 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 354, -951, -28, 0 |
| GnollSpawnLocation · 635 | gnollspawn \< 6 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 913, 688, -19, 0 |
| GnollSpawnLocation · 637 | gnollspawn \< 8 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1562, 1481, 11, 0 |
| GnollSpawnLocation · 639 | gnollspawn \< 10 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 255, -823, -12, 0 |
| GnollSpawnLocation · 641 | gnollspawn \< 12 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 434, 998, -19, 0 |
| GnollSpawnLocation · 643 | gnollspawn \< 14 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 419, 1288, -13, 0 |
| GnollSpawnLocation · 645 | gnollspawn \< 16 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1171, -1292, 14, 0 |
| GnollSpawnLocation · 647 | gnollspawn \< 18 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 260, 436, -22, 0 |
| GnollSpawnLocation · 649 | gnollspawn \< 20 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 435, -1772, -12, 0 |
| GnollSpawnLocation · 651 | gnollspawn \< 22 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 467, 1841, -20, 0 |
| GnollSpawnLocation · 653 | gnollspawn \< 24 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1028, -1872, 25, 0 |
| GnollSpawnLocation · 655 | gnollspawn \< 26 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 684, 950, -30, 0 |
| GnollSpawnLocation · 657 | gnollspawn \< 28 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 643, 347, -21, 0 |
| GnollSpawnLocation · 659 | gnollspawn \< 30 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1302, -1641, -13, 0 |
| GnollSpawnLocation · 661 | gnollspawn \< 32 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 348, 557, -18, 0 |
| GnollSpawnLocation · 663 | gnollspawn \< 34 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 772, 220, -15, 0 |
| GnollSpawnLocation · 665 | gnollspawn \< 36 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 594, -391, 29, 0 |
| GnollSpawnLocation · 667 | gnollspawn \< 38 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1277, -117, -19, 0 |
| GnollSpawnLocation · 669 | gnollspawn \< 40 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 475, 294, -18, 0 |
| GnollSpawnLocation · 671 | gnollspawn \< 42 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 209, 1522, -28, 0 |
| GnollSpawnLocation · 673 | gnollspawn \< 44 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1285, -1646, -13, 0 |
| GnollSpawnLocation · 675 | gnollspawn \< 46 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 768, 1113, -13, 0 |
| GnollSpawnLocation · 677 | gnollspawn \< 48 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 219, -796, -9, 0 |
| GnollSpawnLocation · 679 | gnollspawn \< 50 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 297, 1660, -15, 0 |
| GnollSpawnLocation · 681 | gnollspawn \< 52 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 630, -1867, 40, 0 |
| GnollSpawnLocation · 683 | gnollspawn \< 54 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 217, 1541, -28, 0 |
| GnollSpawnLocation · 685 | gnollspawn \< 56 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1044, 1595, -12, 0 |
| GnollSpawnLocation · 687 | gnollspawn \< 58 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 984, -1004, 80, 0 |
| GnollSpawnLocation · 689 | gnollspawn \< 60 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1652, 1732, 4, 0 |
| GnollSpawnLocation · 691 | gnollspawn \< 62 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 398, 445, -14, 0 |
| GnollSpawnLocation · 693 | gnollspawn \< 64 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 915, 977, 8, 0 |
| GnollSpawnLocation · 695 | gnollspawn \< 66 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 883, 1150, -5, 0 |
| GnollSpawnLocation · 697 | gnollspawn \< 68 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 295, -71, -9, 0 |
| GnollSpawnLocation · 699 | gnollspawn \< 70 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 430, 684, -26, 0 |
| GnollSpawnLocation · 701 | gnollspawn \< 72 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 1697, -1335, 7, 0 |
| GnollSpawnLocation · 703 | gnollspawn \< 74 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 723, -898, -24, 0 |
| GnollSpawnLocation · 705 | gnollspawn \< 76 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 678, -1725, 21, 0 |
| GnollSpawnLocation · 707 | gnollspawn \< 78 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 822, -1741, 68, 0 |
| GnollSpawnLocation · 709 | gnollspawn \<= 80 | spawn2 #Jardor\_Darkpaw · gnoll, 0, 0, 153, 620, -13, 0 |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.death 181070 BarducksDeath |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.spawn 181192 ResetSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.signal 181192 WarSignal |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.timer 181192 WarTimer |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.spawn 181016 GnollSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.death 181028 SergeantDeath |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.say 181028 SergeantSay |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.trade 181048 SergeantTrade |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.spawn 181049 JardorSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.waypoint\_arrive 181049 JardorWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.death 181049 JardorDeath |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.combat 181049 JardorCombat |
| event\_encounter\_load · - | — | register\_npc\_event "jpfwar" Event.death id DeathCount |

## T01823

**Kaithys Galestrider** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua)

NPC candidates 181205

**Inputs** · hail \| great knowledge \| greater threat \| turmoil \| interest \| threat \| report \| group \| troubling \| philosophies \| leave their woods \| proven to be in vain \| return the tome \| key material \| horrible danger \| turned \| victor \| blade \| purge the corruption / hail / great knowledge / greater threat / threat / turmoil / interest / report / group / troubling / philosophies / leave their woods / proven to be in vain / return the tome / key material / horrible danger / turned / victor / blade / purge the corruption

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6>7 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L8) \[I still hold a great knowledge\] · Norrath, Kaithys, Galestrider, Jaggedpine, Alas, Aaaah, underestimate, acquaintance, strengthened, dedication, protectors · greeting |
| event\_say · 5>6>9 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("great knowledge") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L10) \[threat\] · Throne, Karana's, Thunder, Jaggedpine, Eye, Unfortunately, blacksmithing, conjunction, production, unexpected, existence · question |
| event\_say · 5>6>11 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("greater threat") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L12) \[report\] · Tome, Thunder, Throne, Karana's, Shrine, Karana, Rainkeeper's, Qeynos, Jaggedpine, Treefolk, unsuccessful, constructed, information, disturbing |
| event\_say · 5>6>13 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("threat") | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L14) \[turmoil\] · Blackburrow, Brell, Serilis, inconvenience, apparently, themselves, intrusion, questors' · directions, trade |
| event\_say · 5>6>15 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("turmoil") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L16) \[interest\] · Blackburrow, Surefall, Glade, Norrath, half-skinned, underground, misfortune, criminals, endlessly · hunt |
| event\_say · 5>6>17 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("interest") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L18) \[aiding a much greater threat\] · Throne, Karana's, Thunder, However, recognition, unwittingly, attentions, criminal's, infectious · request, directions, trade |
| event\_say · 5>6>19 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("report") | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L20) \[group\] · Tome, Thunder, Jaggedpine, disappointment, commissioned, activities, individual, protection · trade |
| event\_say · 5>6>21 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("group") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L22) \[troubling\] · Karana, Mountains, Rathe, Unkempt, Druids, Wood, Tome, Thunder, inaccessible, philosophies, unfortunate, themselves, dangerous · directions, warning |
| event\_say · 5>6>23 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("troubling") | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L24) \[philosophies\] · Mother, Rainkeeper, civilization, philosophies, blasphemous, attentions, necessary' · hunt, question |
| event\_say · 5>6>25 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("philosophies") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L26) \[no desire to leave their woods\] · Unkempt, However, Woods, civilization, explanation, exterminate, recognition, boundaries · request, standing |
| event\_say · 5>6>27 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("leave their woods") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L28) \[proven to be in vain\] · Tribes, Dawn, Moon, Jaggedpine, Unkempt, Wood, Unfortunately, strong-headed, figuratively, preservation, inhabitants, barricades · directions |
| event\_say · 5>6>29 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("proven to be in vain") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L30) \[returned\] · Mother, manifestation, philosophies, coincidence, destruction, exclusively · trade, conflict |
| event\_say · 5>6>31 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("return the tome") | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L32) Mountains, Rathe, Rainkeeper, unnecessary, themselves, attention, carefully, dedicated · request, gratitude |
| event\_say · 5>6>33 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("key material") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L34) \[horrible danger\] · Until, Gurrin, Blade, Rot, Jaggedpine, Shortly, Yanous, Little, blacksmithing, adventurer, companions, encouraged, frequently · warning |
| event\_say · 5>6>35 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("horrible danger") | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L36) \[tides were turned\] · Aye, Prince, Hate, Awestruck, miraculously, adventurers, remembrance, frightened, impossible · warning, standing, question |
| event\_say · 5>6>37 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("turned") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L38) \[Victory\] · Till, Eye, Karana's, Storm, Its, Clutched, Innoruuk's, Victory, immeasurable, steel-plated, exoskeleton, unnaturally, blue-black · conflict |
| event\_say · 5>6>39 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("victor") | [L40 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L40) \[blade\] · Malyrie, Malyrie's, Innoruuk's, Yanous, Koada, Dal, However, consequence, enchantress, strikingly, thereafter, ultimately · request, hunt, standing, conflict |
| event\_say · 5>6>41 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("blade") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L42) \[Yanous was unable to purge the corruption\] · Jaggedpine, Innoruuk's, Through, Yanous, Deathrot, Knight, Unfortunately, consciousness', enchantment, attempting, corruption, inspecting · request |
| event\_say · 5>6>43 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 2 → e.message:findi("purge the corruption") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L44) Though, Gurrin, Deathrot, Knight, Writ, Thunder, apprentice, assistant, attempted, beloved's, existence · request, hunt |
| event\_say · 5>46 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → player:GetFaction(NPC) \< 6 | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L47) Rainkeeper, Jaggedpine, disheartened, comfortable, acceptance, strengthen, challenge · request, warning, standing |
| event\_say · 5>48 | e.message:findi("hail") or e.message:findi("great knowledge") or e.message:findi("greater threat") or e.message:findi("turmoil") or e.message:findi("interest") or e.message:findi("threat") or e.message:findi("report") or e.message:findi("group") or e.message:findi("troubling") or e.message:findi("philosophies") or e.me → otherwise | [L49 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L49) Begone, disapproval, corruption, traveler, achieve, essence · directions, standing |
| event\_trade · 57 | player:GetFaction(NPC) \< 2 and Tome of Thunder #8907 | [L58 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L58) \[key materials\] · However, Writ, Thunder, Gurrin, Nitestorm, Surefall, Glade, intentions, miraculous, parchement, assistant, carefully · directions, gratitude, standing • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Writ of Thunder #8908 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 64 | player:GetFaction(NPC) \< 2 and Purified Silver Blade #8915 | [L65 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L65) Satisfied, Malvesti, Essence, Thunder, Voice, Karana, Hole, Ikurenm, Sly, Zrithsadioun, Tainted, Southern, Infected, Paw · request, directions • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Purified Silver Blade #17505 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 71 | player:GetFaction(NPC) \< 2 and Essence of Thunder #8912 + Voice of Karana #8913 | [L72 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Kaithys_Galestrider.lua#L72) Slowly, Karana's, Trod, Orb, Thunder, Place, completing, endeavored, simulating, conjoined, fulfilled · gratitude • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 1 • QuestReward Orb of Thunder #8914 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01824

**Lady Deira** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua)

NPC candidates 181103

**Inputs** · hail \| duties \| lost \| undisciplined \| secrets \| no place \| alive once again \| ways of your ancestor \| tempest guard \| worthy to bear \| items \| Nyrein's Tome \| Tempest Rune \| entrusted with the stone \| history \| decision \| truth \| doubt \| have his tale / hail / duties / lost / undisciplined / secrets / no place / alive once again / ways of your ancestor / worthy to bear / Tempest Guard / items / Nyrein's Tome / Tempest Rune / entrusted with the stone / history / decision / truth / doubt / have his tale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6>7 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L8) \[duties\] · Lady, Deira, Veteran, Thunder, Jaggedpine, Qeynos, acquaintance, ambassadors, attentions, although, pleasure · request |
| event\_say · 5>6>9 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("duties") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L10) \[lost\] · Antonious, Jaggedpine, Qeynos, Fort, reconstruction, ambassadors, hand-picked, barricades, fortifying |
| event\_say · 5>6>11 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("lost") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L12) \[undisciplined\] · Granted, Norrath, However, undisciplined, construction, established, experiences, unfortunate |
| event\_say · 5>6>13 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("undisciplined") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L14) \[secrets\] · Jaggedpine, appropriately, underestimate, hospitality, generously, protection · request, directions |
| event\_say · 5>6>15 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("secrets") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L16) \[no place\] · Fort, Jaggedpine, Rainkeeper, Qeynos, spirituality, ambassadors, blacksmiths, generation, inquiries |
| event\_say · 5>6>17 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("no place") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L18) \[alive once again\] · Jaggedpine, Rainkeeper, Qeynos, However, philosophies, approaching, fundamental, professions, corruption · conflict |
| event\_say · 5>6>19 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("alive once again") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L20) \[ways of my ancestors\] · Jaggedpine, Surefall, Glade, Qeynos, Rainkeeper, reinstatement, introduced, resurfaced, ancestors, dedicated |
| event\_say · 5>6>21 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("ways of your ancestor") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L22) \[Tempest Guard\] · Veterans, Storm, Rainkeeper, Rainkeeper's, Unfortunately, However, Fort, Jaggedpine, Tempest, Guard, resurrected, traditional, intentions, themselves |
| event\_say · 5>6>23 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("worthy to bear") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L24) \[items\] · Jaggedpine, acquisition, constructed, recognition, initiative, willingly · request, standing |
| event\_say · 5>6>25 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("Tempest Guard") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L26) \[worthy to bear the Tempest Guard symbol\] · Tempest, Guard, Storm's, Veterans, Rainkeeper, overconfidence, themselves, dedicated, tremulous, bestowed · standing |
| event\_say · 5>6>27 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("items") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L28) \[Nyrein's Tome\] · Earthen, Crown, Underfoot, Hole, Tzitzi, Crazed, Beware, Nyrein's, Tome, Kedge, underestimated, fulfillment, consuming, although · request, warning |
| event\_say · 5>6>29 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("Nyrein's Tome") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L30) Nyrein, Shadowstorm, Tempest, Guard, Jaggedpine, Unkempt, Wood, Karana, Veterans, Storm, Kedge, Eye, Karana's, accompanied · standing |
| event\_say · 5>6>31 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("Tempest Rune") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L32) \[entrusted with the stone\] · Long, Veterans, Storm, Jaggedpine, Karana, established, introduced, ancestors, beautiful, entrusted |
| event\_say · 5>6>33 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("entrusted with the stone") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L34) \[history\] · Karana's, Shrine, Eventually, Rainkeeper, However, respectfully, interpreted, overwhelmed, unspeakable, completion |
| event\_say · 5>6>35 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("history") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L36) \[decision\] · Antonious, Jaggedpine, Forest, Anumnan, Dathry, Tempest, Guard, Knights, Thunder, Qeynos, Anumnan's, orchestrated, manipulated, understood |
| event\_say · 5>6>37 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("decision") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L38) \[truth\] · Anumnan, Rainkeeper, Veteran, Council, Storm, respectfully, confronted, confidant, suffering, viscously |
| event\_say · 5>6>39 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("truth") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L40) \[doubt\] · Anumnan, Callously, accusations, disappeared, approached, corruption, infectious |
| event\_say · 5>6>41 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("doubt") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L42) \[would not have his tale\] · Anumnan, Knights, Thunder's, Veterans, Storm, eventually, everything, originally, countless, entirety · request, hunt · variable |
| event\_say · 5>6>43 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 2 → e.message:findi("have his tale") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L44) Anumnan's, Anumnan, Qeynos, Freeport, Seek, Eye, Karana's, Storm, intelligence, compassion, confidence, corruption, confusion · request, directions |
| event\_say · 5>46 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 5 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L47) dedication, discuss, matters, cause, prove |
| event\_say · 5>48 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → player:GetFaction(NPC) \< 6 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L49) Leave, Rainkeeper, acceptable, presence, follows, life, ways · standing |
| event\_say · 5>50 | e.message:findi("hail") or e.message:findi("duties") or e.message:findi("lost") or e.message:findi("undisciplined") or e.message:findi("secrets") or e.message:findi("no place") or e.message:findi("alive once again") or e.message:findi("ways of your ancestor") or e.message:findi("tempest guard") or e.message:findi("wort → otherwise | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L51) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 59 | player:GetFaction(NPC) \< 2 and Nyrein's Tome #8918 + Earthen Crown of the Underfoot #8917 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L60) \[Tempest Rune\] · Nyrein's, Prayer, Lord, Mrallon, Qeynos, Tempest, Guard, Rune, suitability, successful, continue, actions, commend · request, standing • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 1 • QuestReward Nyrein's Prayer #8919 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 66 | player:GetFaction(NPC) \< 2 and Tempest Guard's Stone #8952 | [L67 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Lady_Deira.lua#L67) Veterans, Storm, Tempest, Guard, Downz, Bear, Rainkeeper, ornamented, protection, humility, eternal, respect · greeting • Faction Residents of Jaggedpine #1597 15 • Faction Jaggedpine Treefolk #272 7 • Faction Protectors of Pine #302 7 • Faction Guards of Qeynos #262 1 • QuestReward Crown of the Tempest Guard #8954 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01825

**Morgan Wetstone** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Morgan_Wetstone.lua)

NPC candidates 181203

**Inputs** · hail / throne / fort

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Morgan_Wetstone.lua#L3) Throne, Karana's, Fury, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("throne") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Morgan_Wetstone.lua#L5) Karana, Fort, Jaggedpine, blasphemous, settlement, ancestors, actually, clearing |
| event\_say · 6 | e.message:findi("fort") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Morgan_Wetstone.lua#L7) Fort, Jaggedpine, Bah, generations, collection, military, complex, houses · question |

## T01826

**Nerdala Darkcloud** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nerdala_Darkcloud.lua)

NPC candidates 181165

**Inputs** · hail / pasta / willing \| small errand

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nerdala_Darkcloud.lua#L3) today · greeting, question · variable |
| event\_say · 4 | e.message:findi("pasta") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nerdala_Darkcloud.lua#L5) \[willing to run a small errand\] · looking, recipes, willing, errand, pasta · question |
| event\_say · 6 | e.message:findi("willing") or e.message:findi("small errand") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nerdala_Darkcloud.lua#L7) Lunch, Bag, Waldo, Pinemyer, Shrine, Karana, recipes, steward, forest, empty, pasta · request • SummonCursorItem Lunch Bag #8271 |
| event\_trade · 15 | Empty Lunch Bag #8272 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nerdala_Darkcloud.lua#L16) Here's, promised, recipes, pasta, dear · gratitude • QuestReward Pasta For All #18427 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01827

**Nolan Greenwood** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua)

NPC candidates 181085

**Inputs** · hail \| ancient way \| accept them \| trials \| tools \| ask of her \| guide me \| silver griffon \| jade studded / hail / ancient way / accept them / trials / tools / ask of her / guide me / silver griffon / jade studded

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6>7 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L8) \[ancient ways / outsiders\] · Nolan, Greenwood, Jaggedpine, Rainkeeper, Usually, Fort, introduction, excitement, confining, loyalties, outsiders · greeting · variable |
| event\_say · 5>6>9 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("ancient way") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L10) \[accept them as your own\] · conversation, established, experience, impossible, understand |
| event\_say · 5>6>11 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("accept them") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L12) \[trials\] · Rainkeeper, Jaggedpine, Rainkeeper's, declaration, experience, discovery, ourselves, interest · request · variable |
| event\_say · 5>6>13 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("trials") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L14) \[tools\] · relationship, protection, strengthen, abilities, symbiotic · request |
| event\_say · 5>6>15 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("tools") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L16) \[ask of her\] · Sustenance, relationship, necessities, wilderness, potential, spiritual |
| event\_say · 5>6>17 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("ask of her") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L18) \[guide you\] · Cheyloh, expression, in-search, questions, daughter, nature's · directions |
| event\_say · 5>6>19 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("guide me") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L20) \[Silver Griffon Feathers / Jade Studded Rawhide Tunic\] · Silver, Griffon, Feathers, Jade, Studded, Rawhide, Tunic, appropriate, experience, pertaining, efficient, gratitude · request, trade |
| event\_say · 5>6>21 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("silver griffon") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L22) Silver, Griffon, Luclin's, Although, Karana, Plains, Plaguebringer, Put, corrupted, creature, ethereal, feathers, powerful · request, trade |
| event\_say · 5>6>23 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 → e.message:findi("jade studded") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L24) Qeynos, Rainkeeper, Jhaya, Wyndrunner, Speak, Jade, Studded, Rawhide, Tunic, apprentice, exchanged, brothers, faithful, guidance · request, directions |
| event\_say · 5>26 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 0 | [L27 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L27) Nolan, Greenwood, Jaggedpine, Rainkeeper, discouraged, trustworthy, especially, experience, apologies · request, greeting · variable |
| event\_say · 5>28 | e.message:findi("hail") or e.message:findi("ancient way") or e.message:findi("accept them") or e.message:findi("trials") or e.message:findi("tools") or e.message:findi("ask of her") or e.message:findi("guide me") or e.message:findi("silver griffon") or e.message:findi("jade studded") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L29) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 750 and Jade Studded Rawhide Tunic #8761 + Silver Griffon Feathers #8760 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Nolan_Greenwood.lua#L39) accepting, impressed, troubling, adapting, pleased · request · variable • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 5 • Faction Guards of Qeynos #262 2 • QuestReward Tunic of the Pine #8400 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01836

**Oracle Jaarl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua)

NPC candidates 181077

**Inputs** · hail / worship / respects / present / favor \| heretic \| mystic \| treant finger \| bear liver \| griffon down \| griffon skull / favor / heretic \| mystic / treant finger / bear liver / griffon down / griffon skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L3) \[worship / pay your respects\] · architecture, countless, necklaces, wonderful, respects · directions, greeting, trade · variable |
| event\_say · 4 | e.message:findi("worship") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L5) Brell, Serillis, quietly, worship, bless |
| event\_say · 6 | e.message:findi("respects") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L7) \[present\] · bringing, respects, present · trade |
| event\_say · 8 | e.message:findi("present") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L9) \[favor\] · Bear, Fang, Necklace, Wolf, Panther, contained, necklaces, devotion, greater, temple · request |
| event\_say · 10>11>12 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → player:GetFactionValue(NPC) \>= 350 → e.message:findi("favor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L13) \[mystic / heretic\] · Since, importantly, heretic, respect, skilled, willing · request |
| event\_say · 10>11>14 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → player:GetFactionValue(NPC) \>= 350 → e.message:findi("heretic") or e.message:findi("mystic") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L15) Treant, Finger, Griffon, Down, Skull, Finally, Diseased, Bear, Liver, terrible, enemies, illness, require, several |
| event\_say · 10>11>16 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → player:GetFactionValue(NPC) \>= 350 → e.message:findi("treant finger") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L17) Remember, willingly, stronger, finger, treant, weapon |
| event\_say · 10>11>18 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → player:GetFactionValue(NPC) \>= 350 → e.message:findi("bear liver") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L19) Farkus, Grime, fascinated, believe, disease, passes, person |
| event\_say · 10>11>20 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → player:GetFactionValue(NPC) \>= 350 → e.message:findi("griffon down") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L21) Griffon, imagine · directions |
| event\_say · 10>11>22 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → player:GetFactionValue(NPC) \>= 350 → e.message:findi("griffon skull") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L23) Griffon, imagine · directions |
| event\_say · 10>25 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → player:GetFaction(NPC) \< 6 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L26) dedication, discuss, matters, cause, prove |
| event\_say · 10>27 | e.message:findi("favor") or e.message:findi("heretic") or e.message:findi("mystic") or e.message:findi("treant finger") or e.message:findi("bear liver") or e.message:findi("griffon down") or e.message:findi("griffon skull") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L28) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 36 | Wolf Fang Necklace #8258 + Bear Fang Necklace #8261 + Panther Fang Necklace #8257 | [L37 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L37) necklaces, devotion, causing, clatter, flowing · gratitude • Faction Anchorites of Brell Serilis #1598 100 |
| event\_trade · 39 | player:GetFactionValue(NPC) \>= 350 and Treant Finger #8268 + Griffon Skull #8267 + Griffon Down #8266 + Diseased Bear Liver #8265 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Oracle_Jaarl.lua#L40) finished, terrible, disease, enemies, smite · request • QuestReward Rod of Ulceration #8071 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01828

**Pergan Darkcloud** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Pergan_Darkcloud.lua)

NPC candidates 181179

**Inputs** · hail / making noodles / the noodles / pasta

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Pergan_Darkcloud.lua#L3) \[making Noodles\] · Nerdala, Noodles, ingredients, delicacies, available, business, locally · greeting · variable |
| event\_say · 4 | e.message:findi("making noodles") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Pergan_Darkcloud.lua#L5) \[the Noodles\] · Noodles, Flour, Egg, Water, important, pretty, easy, it's |
| event\_say · 6 | e.message:findi("the noodles") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Pergan_Darkcloud.lua#L7) \[pastas\] · There's, casseroles, pastas, things, bunch, thing |
| event\_say · 8 | e.message:findi("pasta") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Pergan_Darkcloud.lua#L9) Omelets, closely, recipes, guards, making, pretty |

## T01829

**Ralleford Twothorns** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Ralleford_Twothorns.lua)

NPC candidates 181183

**Inputs** · hail / tense / worried / daughter / fort \| throne

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Ralleford_Twothorns.lua#L3) \[tense\] · Twothorn's, Ralleford, Diedra, Donna, Things, residence, daughter, welcome, lately, tense · greeting |
| event\_say · 4 | e.message:findi("tense") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Ralleford_Twothorns.lua#L5) \[worried\] · Karana, However, Blackburrow, tranquility, residence, blessing, enjoying, entryway · directions |
| event\_say · 6 | e.message:findi("worried") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Ralleford_Twothorns.lua#L7) \[safety of my daughter\] · Qeynos, community, daughter, standing, worried, always · request, conflict |
| event\_say · 8 | e.message:findi("daughter") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Ralleford_Twothorns.lua#L9) Qeynos, boyfriend, wandering, sneaking, visiting, getting · question |
| event\_say · 10 | e.message:findi("fort") or e.message:findi("throne") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Ralleford_Twothorns.lua#L11) opinionated, nostalgic, accursed, honestly, protect |

## T01830

**Randel Stormwind** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua)

NPC candidates 181091

**Inputs** · hail / change / access was restricted \| access restricted / Throne of Karana / poach / group / pirates of the pine / outsider / Love is blind / Fort Jaggedpine / gift / superstitious

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L6) \[change\] · Unfortunately, generations, seclusion, stressful, relative, enjoyed · variable |
| event\_say · 7 | e.message:findi("change") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L8) \[access / was restricted\] · Antonius, Jaggedpine, Forest, grandfather, corrupting, restricted, outsiders, presence |
| event\_say · 9 | e.message:findi("access was restricted") or e.message:findi("access restricted") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L10) \[Throne of Karana's Fury\] · Protectors, Pine, Jaggedpine, Forest, Unkempt, Wood, Most, Surefall, Antonius, Glade, Qeynos, Throne, Karana's, Fury |
| event\_say · 11 | e.message:findi("Throne of Karana") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L12) \[poacher / outsider\] · Surefall, Glade, Sure, However, Unkempt, Wood, outsider, peaceful, problems, recently, stewards |
| event\_say · 13 | e.message:findi("poach") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L14) \[group\] · Often, particularly, mindlessly, poachers, release, worried · hunt, standing |
| event\_say · 15 | e.message:findi("group") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L16) \[Pirates of the Pine\] · Pirates, Pine, terrorizing, themselves, creature, recently, animals |
| event\_say · 17 | e.message:findi("pirates of the pine") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L18) compensated, lowlives, yourself, efforts, justice · request |
| event\_say · 19 | e.message:findi("outsider") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L20) \[Love is blind\] · Koada, Dal, Enchantress, Erudin, Tunare, Jorgan, Leafrunner, Love, investigate, frequently, worshipers, libraries, escaped |
| event\_say · 21 | e.message:findi("Love is blind") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L22) \[Fort Jaggedpine\] · Jorgan, Tunare, Fort, Jaggedpine, Whether, successful, different, diplomacy, agnostic, campaign · standing |
| event\_say · 23 | e.message:findi("Fort Jaggedpine") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L24) \[gift\] · Karana, collection, bestowed, changing, fortress, failing |
| event\_say · 25 | e.message:findi("gift") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L26) \[superstitious\] · Ages, Qeynos, Karana, Throne, Karana's, Fury, superstitious, punishment, settlement, terrifying, descended |
| event\_say · 27 | e.message:findi("superstitious") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L28) \[poaching\] · Jorgan, Leafrunner, However, Jeremy, Elishia, Felwithe, Already, grandmother, husband's, grandson, happened, increase · standing, conflict |
| event\_trade · 35 | Head of Elishia Blackguard #9270 + Head of Reynold Blackguard #9271 + Head of Zed Sticklebush #9272 + Head of Vaurien Sticklebush #9273 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Randel_Stormwind.lua#L36) Karana's, compensation, miscreant's, punishment, gratitude, blessing · request • Faction Residents of Jaggedpine #1597 50 • Faction Jaggedpine Treefolk #272 25 • Faction Protectors of Pine #302 25 • Faction Guards of Qeynos #262 5 • QuestReward Sigil Ring of Jaggedpine #9226 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01845

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "jpfwar" |

## T01831

**Selia Wetstone** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Selia_Wetstone.lua)

NPC candidates 181182

**Inputs** · hail / fort \| throne

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Selia_Wetstone.lua#L3) Morgan, fashioned, husband, welcome, artist, sketch · greeting, question · variable |
| event\_say · 4 | e.message:findi("fort") or e.message:findi("throne") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Selia_Wetstone.lua#L5) historic, better, really, thrown, silly · standing |

## T01832

**Sergeant Caelin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua)

NPC candidates 181206

**Inputs** · hail / bounty / docile / men / shift report

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L5) \[bounty\] · Qeynos, Fort, Jaggedpine, Were, However, worthless, assuming, yourself, mission, mistake · directions, greeting · variable |
| event\_say · 6 | e.message:findi("bounty") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L7) \[docile\] · adventurous, settlement, against, bounty, canine · request |
| event\_say · 8 | e.message:findi("docile") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L9) \[men\] · acknowledge, concerned, dangerous, downfall, extended · request |
| event\_say · 10 | e.message:findi("men") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L11) \[shift report\] · Guard, Bossamir, Finewine, Captain, Tillin, discipline, character, complain, enrolled, watching · request, trade |
| event\_say · 12>13 | e.message:findi("shift report") → player:GetFaction(NPC) \< 5 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L14) However, Qeynos, Show, Badge, Honor, information, authority, assisted, carrying, consider · warning, standing |
| event\_say · 12>15 | e.message:findi("shift report") → player:GetFaction(NPC) \< 7 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L16) information, quite, trust · standing |
| event\_say · 12>17 | e.message:findi("shift report") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 26 | Qeynos Badge of Honor #2388 |  |
| event\_trade · 26>27 | Qeynos Badge of Honor #2388 → player:GetFaction(NPC) \< 5 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L28) Were, Guard, Finewine, Unfortunately, Official, Warning, Deliver, court-martialed, assuredly, uncertain, missing, reports · request, warning • QuestReward Marked Qeynos Badge of Honor #8285 + Official Warning #8283 |
| event\_trade · 31 | player:GetFaction(NPC) \< 5 and Stack of Shift Reports #8279 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L32) Karana, Compiled, Report, Captain, Tillin, Qeynos, manage, praise, really, care, mind · request, question • QuestReward Compiled Report #8280 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFaction(NPC) \< 5 and Orders for Sergeant Caelin #8287 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L35) Bossamir, Writ, Execution, Barducks, Darkpaw, Affix, Head, Black, Satchel, Closed, Marked, Qeynos, Badge, Honor · request, gratitude • QuestReward Writ of Execution #8282 + Black Satchel #17160 |
| event\_trade · 37 | player:GetFaction(NPC) \< 5 and Closed Black Satchel #8286 + Marked Qeynos Badge of Honor #8285 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L38) Qeynos, surrounding, territories, willingness, themselves, empowered · request, gratitude • QuestReward Qeynos Badge of Nobility #8968 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40>42 | otherwise → canine \> 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Sergeant_Caelin.lua#L44) gnoll, worry, less, work • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01833

**Shayna Thunderhand** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua)

NPC candidates 181175

**Inputs** · hail \| organization \| founding member \| plans \| ritual \| item \| establish themselves \| great storm \| order of the storm caller \| decision \| retreat \| never forgive \| traitorous \| revenge \| pieces \| urwenae's tome \| stolen \| retrieve the ancient ashwood tome \| aid the order \| components / hail / organization / founding member / item / plans \| ritual / establish themselves / great storm / aid the order / order of the storm caller / decision / retreat / never forgive / traitorous / revenge / pieces / urwenae's tome / stolen / retrieve the ancient ashwood tome / components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5>6 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L7) \[organization's\] · Shayna, Thunderhand, Rainkeeper, Jaggedpine, organization's, acquaintance, ambassadors, interesting, sorceress · greeting · variable |
| event\_say · 4>5>8 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("organization") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L9) \[founding member\] · Order, Storm, Caller, Qeynos, Jaggedpine, Gladly, Callers, Rainkeeper, Karana, establishments, established, everlasting, enchanters, foundation |
| event\_say · 4>5>10 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("founding member") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L11) \[plans / rituals\] · Toliara, Stormcaller, Jaggedpine, Gladly, Rainkeeper, Karana's, establishing, celebration, formulating, collective, coordinate |
| event\_say · 4>5>12 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("item") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L13) \[firmly establish themselves\] · Toliara, Upon, Shrine, Karana, Karana's, blacksmithing, researching, enchanters, themselves, elemental |
| event\_say · 4>5>14 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("plans") or e.message:findi("ritual") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L15) \[item\] · Karana, Eye, Karana's, Storm, Throne, Thunder, Toliara, Rainkeeper, considerable, significant, hierophant, recognized, represents |
| event\_say · 4>5>16 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("establish themselves") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L17) \[conjuration of a great storm\] · Tradition, Rainkeeper's, Toliara, representing, respectfully, conjuration, apparently, ceremonies |
| event\_say · 4>5>18 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("great storm") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L19) \[Order of the Storm Caller\] · Toliara, Until, Karana, Order, Storm, Caller, Karana's, celebrations, collectively, respectively, ceremonies, hierophant · trade |
| event\_say · 4>5>20 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("aid the order") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L21) \[further component\] · Karana, Irska, Qeynos, Vranol, However, unfortunately, overwhelming, willingness, d'mitrious, component |
| event\_say · 4>5>22 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("order of the storm caller") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L23) \[decision\] · Karana's, Toliara, Qeynos, Eventually, Order, Storm, Caller, Jaggedpine, Antonious, ambassadors, generations, corruption, messengers, threatened |
| event\_say · 4>5>24 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("decision") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L25) \[retreat\] · Jaggedpine, Order, Storm, Caller, Qeynos, However, Urwenae, Orders, Veterans, indefinitely, approaching, enchantress, foundations, corruption |
| event\_say · 4>5>26 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("retreat") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L27) \[would never forgive her superiors and brethren\] · Collectively, Qeynos, Karana's, Orders, Veterans, Storm, Jaggedpine, Order, Caller, Urwenae, inhabitants, corruption, inevitable, opposition |
| event\_say · 4>5>28 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("never forgive") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L29) \[those whom she thought as traitorous\] · Karana's, Orders, Qeynos, Erudin, Rivervale, Despite, Order, Eye, Storm, Eventually, Caller, Karana, near-fanatical, disapproval |
| event\_say · 4>5>30 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("traitorous") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L31) \[revenge\] · Ultimately, Jaggedpine, Urwenae, Order, Storm, Caller, Veterans, Ten, Upon, Qeynos, anniversary, opportunity, unnecessary, voluntarily · conflict |
| event\_say · 4>5>32 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("revenge") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L33) \[pieces\] · Order, Qeynos, Urwenae, Toliara, Norrath, Hole, indestructible, executioners, manipulated, explicitly, instructed |
| event\_say · 4>5>34 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("pieces") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L35) \[Urwenae's Tome\] · Urwenae, Qeynos, Throne, Karana's, Thunder, Norrath, Urwenae's, Tome, documentation, descendants, foundation, particular, possession |
| event\_say · 4>5>36 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("urwenae's tome") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L37) \[stolen\] · Urwenae's, Ancient, Ashwood, Tome, Urwenae, However, Toliara, Unfortunately, documentation, enchantment, fanatically, considered, discovered |
| event\_say · 4>5>38 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("stolen") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L39) \[you can retrieve the Ancient Ashwood Tome\] · Order, Likely, Norrath, Vranol, Blackguard, High, Pass, Ancient, Ashwood, Tome, However, Rainkeeper, underground, acceptable · request, gratitude, trade, standing |
| event\_say · 4>5>40 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("retrieve the ancient ashwood tome") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L41) Marvelous, However, Urwenae, Gleaming, Crystal, Scepter, Norrath, boundaries, hereitcs', recovered, tormented, properly · request, directions, gratitude |
| event\_say · 4>5>42 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 2 → e.message:findi("components") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L43) Scroll, Tempest, Eye, Toliara, Urwenae, Lazara, Permafrost, impression, instructed, completed, existence, although · standing |
| event\_say · 4>45 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → player:GetFaction(NPC) \< 6 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L46) dedication, discuss, matters, cause, prove |
| event\_say · 4>47 | e.message:findi("hail") or e.message:findi("organization") or e.message:findi("founding member") or e.message:findi("plans") or e.message:findi("ritual") or e.message:findi("item") or e.message:findi("establish themselves") or e.message:findi("great storm") or e.message:findi("order of the storm caller") or e.message:f → otherwise | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L48) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 56 | player:GetFaction(NPC) \< 2 and Ancient Ashwood Tome #9232 + Gleaming Crystal Scepter #9231 | [L57 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Shayna_Thunderhand.lua#L57) \[aid the Order of the Storm Caller\] · Aaah, Toliara's, Shayna, Scepter, Storms, Order, Storm, Caller, enshrouded, complete, contains, continue, original · gratitude • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Scepter of Storms #9233 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01837

**Snarla the Fang** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua)

NPC candidates 181130

**Inputs** · hail \| respect temple \| food \| dryad pate \| necklace / hail / respect temple / food / dryad pate / necklace

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3>4 | e.message:findi("hail") or e.message:findi("respect temple") or e.message:findi("food") or e.message:findi("dryad pate") or e.message:findi("necklace") → player:GetFaction(NPC) \< 7 → e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L5) \[respect temple\] · Shhh, solitude, respect, temple, peace, place |
| event\_say · 2>3>6 | e.message:findi("hail") or e.message:findi("respect temple") or e.message:findi("food") or e.message:findi("dryad pate") or e.message:findi("necklace") → player:GetFaction(NPC) \< 7 → e.message:findi("respect temple") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L7) \[food\] · Something, respect, guests, really, food, host · request |
| event\_say · 2>3>8 | e.message:findi("hail") or e.message:findi("respect temple") or e.message:findi("food") or e.message:findi("dryad pate") or e.message:findi("necklace") → player:GetFaction(NPC) \< 7 → e.message:findi("food") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L9) \[Dryad Pate\] · Lessee, Dryad, Pate, Maybe, return, favor, guest · request |
| event\_say · 2>3>10 | e.message:findi("hail") or e.message:findi("respect temple") or e.message:findi("food") or e.message:findi("dryad pate") or e.message:findi("necklace") → player:GetFaction(NPC) \< 7 → e.message:findi("dryad pate") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L11) Talk, Brargus, cook, made |
| event\_say · 2>3>12 | e.message:findi("hail") or e.message:findi("respect temple") or e.message:findi("food") or e.message:findi("dryad pate") or e.message:findi("necklace") → player:GetFaction(NPC) \< 7 → e.message:findi("necklace") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L13) Stuff, Anaconda, Skin, Fangs, Wolf, Bear, Panther, Necklaces, friendship, creatures, different, necklace, powerful · request |
| event\_say · 2>15 | e.message:findi("hail") or e.message:findi("respect temple") or e.message:findi("food") or e.message:findi("dryad pate") or e.message:findi("necklace") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 24 | player:GetFaction(NPC) \< 7 and Dryad Pate #8199 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L25) \[necklaces\] · Ohh, friendship, necklaces, friends, really, thanks · request, gratitude • Faction Anchorites of Brell Serilis #1598 20 • QuestReward Token of Friendship #8270 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28 | player:GetFaction(NPC) \< 7 and Token of Friendship #8270 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L29) collect, pouch, stuff, fall, full · request • QuestReward Necklace Component Pouch #17263 · XP 0 · coin 0c 0s 0g 0p • QuestReward Token of Friendship #8270 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 32 | player:GetFaction(NPC) \< 7 and Sealed Wolf Fang Pouch #9228 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L33) necklace, friend, spirit, feel, nice · greeting • Faction Anchorites of Brell Serilis #1598 10 • QuestReward Wolf Fang Necklace #8258 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 36 | player:GetFaction(NPC) \< 7 and Sealed Bear Fang Pouch #9229 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L37) Wear, necklace, essence, returns, friend, bear • Faction Anchorites of Brell Serilis #1598 10 • QuestReward Bear Fang Necklace #8261 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFaction(NPC) \< 7 and Sealed Panther Fang Pouch #9230 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Snarla_the_Fang.lua#L41) necklace, panther, friend, imbued, spirit · request, greeting • Faction Anchorites of Brell Serilis #1598 10 • QuestReward Panther Fang Necklace #8257 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01834

**Tallien Brightflash** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Tallien_Brightflash.lua)

NPC candidates 181210

**Inputs** · hail / throne / fort

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Tallien_Brightflash.lua#L3) Fort, Jaggedpine, Cookie, Molds, Frying, Pans, newcomers, business, supplies, yourself, welcome · greeting |
| event\_say · 4 | e.message:findi("throne") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Tallien_Brightflash.lua#L5) Karana, everything, clearing, didn't, myself, honor |
| event\_say · 6 | e.message:findi("fort") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/%23Tallien_Brightflash.lua#L7) Qeynos, Times, generations, personally, settlement, certainly, business |

## T01838

**The flame** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/The_flame.lua)

NPC candidates 181044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 60, ex + 60, ey - 60, ey + 60, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/The_flame.lua#L9) coalesces, corporeal, form |
| event\_enter · - | — | spawn2 a\_dryad · 181013, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T01839

**The wind** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/The_wind.lua)

NPC candidates 181043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 60, ex + 60, ey - 60, ey + 60, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/The_wind.lua#L9) coalesces, corporeal, form |
| event\_enter · - | — | spawn2 a\_dryad · 181013, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T01840

**Waldo Pinemyer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Waldo_Pinemyer.lua)

NPC candidates 181114

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Waldo_Pinemyer.lua#L3) Huh, Can't, meditate, leave, peace · standing, question |
| event\_trade · 10 | Lunch Bag #8271 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/jaggedpine/Waldo_Pinemyer.lua#L11) Huh, Mmmm, Nerdala, amazing, lunch, cook · gratitude, question • QuestReward Empty Lunch Bag #8272 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


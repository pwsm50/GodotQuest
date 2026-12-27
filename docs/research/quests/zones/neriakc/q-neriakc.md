# Neriak - 3rd Gate · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ambassador Rylan](#q02758) · [Belyea K-Jartan](#q02759) · [Draan N-Ryt](#q02760) · [Eolorn J-Axx](#q02761) · [Guard D-bious](#q02762) · [Guard Din-a](#q02763) · [Guard K-Jartan](#q02764) · [Guard L-Crit](#q02765) · [Guard V-Lask](#q02766) · [Hekzin G-Zule](#q02767) · [High Priestess Alexandria](#q02768) · [Ithvol K-Jasn](#q02769) · [Kanthu M-Rekkor](#q02770) · [Krystiana N-Ryt](#q02771) · [Lokar To-Biath](#q02772) · [Loveal S-Nez](#q02773) · [Mare X-Lottl](#q02774) · [Medron Y-Lask](#q02775) · [Mizr N-Mar](#q02776) · [Molon T-Plth](#q02777) · [Nallar Q-Tentu](#q02778) · [Nezzka Tolax](#q02779) · [Noxhil V-Sek](#q02780) · [Pazin Punox](#q02781) · [Perrir Zexus](#q02782) · [Qrixat Du-voy](#q02783) · [Ratraz](#q02784) · [Sazan K-Jartan](#q02785) · [Selzar L-Crit](#q02786) · [Spice](#q02787) · [Talorial D-Estalian](#q02788) · [Tani N-Mar](#q02789) · [Tralon Din-a](#q02790) · [Ulazia W-Selo](#q02791) · [Ulraz S-Lon](#q02792) · [Verina Tomb](#q02793) · [Xantis Ixtax](#q02794) · [Xon Quexill](#q02795)

## Q02758

**Ambassador Rylan** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ambassador_Rylan.lua)

NPC candidates 42003

Source text matches [T02524](../../zones/neriakc/t-neriakc.md#t02524). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02759

**Belyea K-Jartan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Belyea_K-Jartan.lua)

NPC candidates 42101

**Inputs** · hail

Source text matches [T02525](../../zones/neriakc/t-neriakc.md#t02525). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02760

**Draan N-Ryt** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Draan_N-Ryt.lua)

NPC candidates 42086

**Inputs** · hail / adamantite ore / adamantite chainmail / enchanted adamantite

Source text matches [T02526](../../zones/neriakc/t-neriakc.md#t02526). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02761

**Eolorn J-Axx** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Eolorn_J-Axx.lua)

NPC candidates 42072

**Inputs** · hail / foreign take / retrieve the chest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Eolorn_J-Axx.lua#L3) \[foreign take\] · guidance, recruits, retrieve, appoint, foreign · directions, conflict |
| event\_say · 4 | e.message:findi("foreign take") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Eolorn_J-Axx.lua#L5) \[retrieve the chest\] · Freeport, operating, awaiting, delivery, retrieve, monthly |
| event\_say · 6 | e.message:findi("retrieve the chest") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Eolorn_J-Axx.lua#L7) Freeport, Commonlands, Search, Giz, accessible, aqueducts, encounter, passages, careful · request, warning • SummonCursorItem A Sealed Letter #18844 |
| event\_trade · 14 | A tattered note #18752 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Eolorn_J-Axx.lua#L15) Ebon, Mask, Here's, Hekzin, Don't, breathin', impress, pretty, trophy, guild · directions, question • Faction Ebon Mask #244 100 • Faction Guards of Qeynos #262 -5 • Faction Wolves of the North #320 -25 • Faction Guardians of the Vale #263 -10 • Faction Carson McCabe #329 -25 • QuestReward Old Black Tunic\* #13581 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 22 | A Locked Chest #13891 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Eolorn_J-Axx.lua#L23) Hall, performed, supremely, former, thanks, offer · gratitude • Faction Ebon Mask #244 10 • Faction Guards of Qeynos #262 -1 • Faction Wolves of the North #320 -2 • Faction Guardians of the Vale #263 -1 • Faction Carson McCabe #329 -2 • QuestReward Rusty Dagger #7007 · XP 100 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02762

**Guard D-bious** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Guard_D-bious.lua)

NPC candidates 42114

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

Source text matches [T02528](../../zones/neriakc/t-neriakc.md#t02528). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02763

**Guard Din-a** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Guard_Din-a.lua)

NPC candidates 42100

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

Source text matches [T02529](../../zones/neriakc/t-neriakc.md#t02529). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02764

**Guard K-Jartan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Guard_K-Jartan.lua)

NPC candidates 42095

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

Source text matches [T02530](../../zones/neriakc/t-neriakc.md#t02530). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02765

**Guard L-Crit** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Guard_L-Crit.lua)

NPC candidates 42110

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

Source text matches [T02531](../../zones/neriakc/t-neriakc.md#t02531). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02766

**Guard V-Lask** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Guard_V-Lask.lua)

NPC candidates 42094

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

Source text matches [T02532](../../zones/neriakc/t-neriakc.md#t02532). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02767

**Hekzin G-Zule** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Hekzin_G-Zule.lua)

NPC candidates 42045

**Inputs** · Hail / new rogue / what dark shield of ebon / joining this house

Source text matches [T02533](../../zones/neriakc/t-neriakc.md#t02533). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02768

**High Priestess Alexandria** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua)

NPC candidates 42019

**Inputs** · hail / cleric of innoruuk / interested in proving myself / magical relic / important item / armor recipe / armguard / boot / bracer / breastplate / gauntlet / greave / helm / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L3) \[Cleric of Innoruuk\] · Clerics, Innoruuk, Cleric, necessary, business, training, heathen, loyalty · greeting, question |
| event\_say · 4>5 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cleric of innoruuk") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L6) \[interested in proving yourself\] · However, God, Obviously, determination, willingness, interested, anything, elements · variable |
| event\_say · 4>7 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("interested in proving myself") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L8) \[magical relic\] · Lord, Innoruuk, Lets, Initiate, Darkpriest, Armor, eagerness, gathering, impressed, promising, devotion |
| event\_say · 4>9 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("magical relic") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L10) \[Helms / Bracers / Boots / Armguards / Greaves / Gauntlets / Breastplates / important items\] · Someone, Initiate, Darkpriest, Helms, Bracers, Boots, Armguards, Greaves, Gauntlets, Breastplates, However, Breastplate, difficulty, important · request • SummonCursorItem Dark Blessed Box #17245 |
| event\_say · 4>12 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("important item") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L13) \[armor recipes\] · Neriak, Forest, Nektulos, Helms, Priests, Rodcet, Nife, responsibility, adventuring, component, creatures, different · request, directions |
| event\_say · 4>14 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armor recipe") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L15) Dark, Blessed, Box, Simply, Helm, Initiate, Darkpriest, Refined, Holy, Metal, applicable, quantities, necessary, presented · request |
| event\_say · 4>16 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L17) Excellent, Dark, Blessed, Box, Initiate, Darkpriest's, Armguards, 3, Helms, Lifebringer, 1, Garter, Snake, Tongue · request · variable • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 4>19 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L20) Boots, Lavastorm, Combine, 2, Helms, Lifebringer, Fire, Beetle, Legs, Flasks, Water, Refined, Holy, Metal • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 4>22 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L23) Initiate, Darkpriest's, Bracer, 1, Helm, Lifebringer, Orc, Scalp, Snake, Egg, Red, Wine, Combine, Refined · request • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 4>25 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L26) Armor, Branaddar, 5, Helms, Lifebringer, 1, Deathfist, Templar, Scalp, Embalming, Dust, Matted, Halfling, Hide · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 4>28 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L29) Initiate, Darkpriest's, Gauntlets, 3, Helms, Lifebringer, 1, Halfling, Blood, Leatherfoot, Raiders, Skullcap, Combine, Box · request, conflict • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 4>31 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L32) Forge, Refined, Holy, Metal, Initiate, Darkpriest's, Greaves, 4, Helms, Lifebringer, 2, Spiderling, Eyes, Deathfist · request · variable • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 4>34 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L35) Helm, God, Rodcet, Nife, Seek, 1, Lifebringer, Low, Quality, Wolf, Skin, Black, Mamba, Short · request, directions, question · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 4>37 | player.Class == 2 and player.Race == 6 and eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final test") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L38) Ultricle, Provide, initiates, separated, progress, training, collect · request, gratitude |
| event\_say · 40 | otherwise | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L41) Clerics, Innoruuk, loyalty, willing, prove, sorry, deal |
| event\_trade · 48 | eq.is\_the\_shadows\_of\_luclin\_enabled() and A Tattered Journal pg 1 #22617 + A Tattered Journal pg 2 #22618 + A Tattered Journal pg 3 #22619 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/High_Priestess_Alexandria.lua#L49) Alexandriana, High, Priestess, Neriak, Lord, Innoruuk, Pride, certainly, devotion, youngest, yourself, clerics · request, gratitude · variable • QuestReward Mace of the Darkpriest #22698 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02769

**Ithvol K-Jasn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ithvol_K-Jasn.lua)

NPC candidates 42043

**Inputs** · hail / initiate / willing / disciple / deliver the provisions

Source text matches [T02535](../../zones/neriakc/t-neriakc.md#t02535). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02770

**Kanthu M-Rekkor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua)

NPC candidates 42075

**Inputs** · material / silk thread / boot / bracer / coif / glove / legging / sleeve / tunic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("material") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L7) \[gloves / boots / bracer / coif / leggings / sleeves / tunic\] · Rivervale, Nektulos, Forest, creatures, dangerous, halflings, materials, halfling · hunt, directions, question |
| event\_say · 5>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silk thread") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L9) \[sewing kit / loom\] · Silk, Two, spiderling, community, combined, create, sewing |
| event\_say · 5>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L11) \[silk thread\] · Ashen, Bone, Mail, Boots, Assembly, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 5>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L14) \[silk thread\] · Ashen, Bone, Mail, Bracer, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 5>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("coif") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L17) \[silk thread\] · Ashen, Bone, Mail, Coif, Assembly, Kit, Tattered, Cap, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 5>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L20) \[silk thread\] · Ashen, Bone, Mail, Gloves, Assembly, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 5>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legging") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L23) \[silk thread\] · Ashen, Bone, Mail, Leggings, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 5>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L26) \[silk thread\] · Ashen, Bone, Mail, Sleeves, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 5>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L29) \[silk thread\] · Ashen, Bone, Mail, Tunic, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, pristine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_trade · 38 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Note to Kanthuk #2416 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Kanthu_M-Rekkor.lua#L39) \[materials\] · Selzar's, Rogue, House, Ebon, Mask, Ashen, Bone, Mail, Neriak, Nektulos, Forest, construction, assembled, materials · directions, greeting · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02771

**Krystiana N-Ryt** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Krystiana_N-Ryt.lua)

NPC candidates 42087

**Inputs** · hail / nightmare / talk / learning / armor / infused ring / velium sheet / chainmail / platemail

Source text matches [T02537](../../zones/neriakc/t-neriakc.md#t02537). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02772

**Lokar To-Biath** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua)

NPC candidates 42106

**Inputs** · hail / scribe of dal / dead / vow / innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L7) Scribe, Innoruuk, business, begone · standing |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L9) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 11>12 | e.message:findi("scribe of dal") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L13) \[dead\] · Scribes, Dal, least, since, dead, most · question |
| event\_say · 11>14 | e.message:findi("scribe of dal") → otherwise | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L15) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 17>18 | e.message:findi("dead") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L19) Innoruuk, Blind, Fish, remember, bottle, tithe, wine |
| event\_say · 17>20 | e.message:findi("dead") → otherwise | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L21) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 23>24 | e.message:findi("vow") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L25) Break, Were, 70, Innoruuk, tithe, gold · trade, question |
| event\_say · 23>26 | e.message:findi("vow") → otherwise | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L27) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 29>30 | e.message:findi("innoruuk") → player:GetFactionValue(NPC) \>= 0 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L31) nothing, scribe |
| event\_say · 29>32 | e.message:findi("innoruuk") → otherwise | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L33) Dark, Bargainers, reputation, precedes, friend |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 0 and platinum 7 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L44) Scribe, Dal, break, note · request • Faction Dark Bargainers #236 10 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward A Note #18200 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | Red\_Wine \> 0 | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L52) \[vow\] · Innoruuk, Scribe, Dal, Blind, Fish, information, disguised, barkeep, silence, exists • Faction Dark Bargainers #236 10 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward none · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L65 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Lokar_To-Biath.lua#L65) Dark, Bargainer, unnoticed, death, goes · conflict |

## Q02773

**Loveal S-Nez** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua)

NPC candidates 42042

**Inputs** · Hail / delegated duties / perform a test / appointed tasks / Thex Mallet / queen / king / innoruuk / scroll / koada \| fier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L6) \[delegated duties\] · Dead, conversation, delegated, continue, stronger, bravado · question |
| event\_say · 7 | e.message:findi("delegated duties") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L8) \[perform a test\] · Glory, Still, affections, captured, assured, perform, require · directions, conflict, question |
| event\_say · 9>10 | e.message:findi("perform a test") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L11) Lavastorm, Mountain, Range, Sir, Lindeal, Temple, Marr, Use, compromised, everlasting, assistance, sightings, between |
| event\_say · 9>12 | e.message:findi("perform a test") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L13) Dead, things, learn, serve, speak · directions |
| event\_say · 9>14 | e.message:findi("perform a test") → otherwise | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L15) Dead, presence, strike, enter, dare, down · question |
| event\_say · 17>18 | e.message:findi("appointed tasks") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L19) Commonlands, Kizdean, Gix, Utalk, Adarev, Otcin, Remember, appropriate, important, password, journey, require · directions |
| event\_say · 17>20 | e.message:findi("appointed tasks") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L21) Dead, things, learn, serve, speak · directions |
| event\_say · 17>22 | e.message:findi("appointed tasks") → otherwise | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L23) Dead, presence, strike, enter, dare, down · question |
| event\_say · 25>26 | e.message:findi("Thex Mallet") → player:GetFactionValue(NPC) \>= 100 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L27) Thex, Mallet, Queen, successful, retrieval, location, separate, believe |
| event\_say · 25>28 | e.message:findi("Thex Mallet") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L29) Dead, things, learn, serve, speak · directions |
| event\_say · 25>30 | e.message:findi("Thex Mallet") → otherwise | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L31) Dead, presence, strike, enter, dare, down · question |
| event\_say · 33>34 | e.message:findi("queen") → player:GetFactionValue(NPC) \>= 100 | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L35) Queen, Teir, Dal, King, Naythox, Dead, Neriak, position, powerful, rightful, servants, teir'dal |
| event\_say · 33>36 | e.message:findi("queen") → player:GetFactionValue(NPC) \>= 0 | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L37) Dead, things, learn, serve, speak · directions |
| event\_say · 33>38 | e.message:findi("queen") → otherwise | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L39) Dead, presence, strike, enter, dare, down · question |
| event\_say · 41>42 | e.message:findi("king") → player:GetFactionValue(NPC) \>= 100 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L43) Teir, Dal, Neriak, nonetheless, suppressed, competent, powerful, teir'dal |
| event\_say · 41>44 | e.message:findi("king") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L45) Dead, things, learn, serve, speak · directions |
| event\_say · 41>46 | e.message:findi("king") → otherwise | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L47) Dead, presence, strike, enter, dare, down · question |
| event\_say · 49 | e.message:findi("innoruuk") | [L50 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L50) \[scroll of G'han\] · Prince, Hate, Innoruuk, Dead, Teir, Dal, Norrath, destruction, enveloped, glorious, servants, teir'dal |
| event\_say · 51 | e.message:findi("scroll") | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L52) Innoruuk, Unfortunately, Koada, Dal, Felwithe, Indigo, Brotherhood, necromancer, koada'dal, attempts, directly, commune |
| event\_say · 53 | e.message:findi("koada") or e.message:findi("fier") | [L54 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L54) Teir, Dal, Koada, Feir, designated, elvenkind, koada'dal, educated, feir'dal · question |
| event\_trade · 61 | player:GetFactionValue(NPC) \>= 100 and Testimony #18828 | [L62 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L62) \[appointed tasks\] · Dead, interested, appointed, succeeded, valuable, promise · request, question • Faction The Dead #239 25 • Faction Queen Cristanos Thex #303 3 • Faction King Naythox Thex #278 -3 • Faction Keepers of the Art #275 -3 • Faction Eldritch Collective #245 -3 • Faction Primordial Malice #1522 -50 • QuestReward Cloak of the Undead Eye #2317 · XP 33750 · coin 0c 0s 5g 1p |
| event\_trade · 70 | Thex Mallet #13390 | [L71 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Loveal_S-Nez.lua#L71) Queen, Cristanos, Reaper, Dead, abandoned, performed, supremely, trembling, believe · gratitude, question • Faction The Dead #239 100 • Faction Queen Cristanos Thex #303 15 • Faction King Naythox Thex #278 -15 • Faction Keepers of the Art #275 -15 • Faction Eldritch Collective #245 -15 • Faction Primordial Malice #1522 -200 • QuestReward variable item\_awarded · XP 33750 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02774

**Mare X-Lottl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Mare_X-Lottl.lua)

NPC candidates 42051

**Inputs** · hail / tayla

Source text matches [T02540](../../zones/neriakc/t-neriakc.md#t02540). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02775

**Medron Y-Lask** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Medron_Y-Lask.lua)

NPC candidates 42014

**Inputs** · hail

Source text matches [T02541](../../zones/neriakc/t-neriakc.md#t02541). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02776

**Mizr N-Mar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Mizr_N-Mar.lua)

NPC candidates 42011

**Inputs** · hail / coin

Source text matches [T02542](../../zones/neriakc/t-neriakc.md#t02542). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02777

**Molon T-Plth** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Molon_T-Plth.lua)

NPC candidates 42097

**Inputs** · hail / downstair

Source text matches [T02543](../../zones/neriakc/t-neriakc.md#t02543). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02778

**Nallar Q-Tentu** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Nallar_Q-Tentu.lua)

NPC candidates 42058

**Inputs** · Hail / denouncer ixtaz sent me / ritual \| blue flame / flayed / vengeance / summon / yes

Source text matches [T02544](../../zones/neriakc/t-neriakc.md#t02544). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02779

**Nezzka Tolax** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Nezzka_Tolax.lua)

NPC candidates 42066

Source text matches [T02545](../../zones/neriakc/t-neriakc.md#t02545). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02780

**Noxhil V-Sek** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Noxhil_V-Sek.lua)

NPC candidates 42041

**Inputs** · hail / menial tasks / beetle eye / other components / kerra isle beetle / mammoth

Source text matches [T02546](../../zones/neriakc/t-neriakc.md#t02546). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02781

**Pazin Punox** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Pazin_Punox.lua)

NPC candidates 42073

**Inputs** · Hail / dark assassin / vexing you

Source text matches [T02547](../../zones/neriakc/t-neriakc.md#t02547). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02782

**Perrir Zexus** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Perrir_Zexus.lua)

NPC candidates 42081

**Inputs** · hail / hematite symbol of Innoruuk

Source text matches [T02548](../../zones/neriakc/t-neriakc.md#t02548). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02783

**Qrixat Du-voy** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Qrixat_Du-voy.lua)

**Inputs** · hail

Source text matches [T02549](../../zones/neriakc/t-neriakc.md#t02549). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02784

**Ratraz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ratraz.lua)

NPC candidates 42002

**Inputs** · hail / advisor

Source text matches [T02550](../../zones/neriakc/t-neriakc.md#t02550). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02785

**Sazan K-Jartan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Sazan_K-Jartan.lua)

NPC candidates 42076

**Inputs** · hail

Source text matches [T02551](../../zones/neriakc/t-neriakc.md#t02551). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02786

**Selzar L-Crit** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Selzar_L-Crit.lua)

NPC candidates 42085

**Inputs** · hail / armor / other task / bow / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Selzar_L-Crit.lua#L6) \[armor\] · Another, House, Ebon, Mask, You've, King, Queen, First, operations, yourself, hopeful, support, thrones · question · variable |
| event\_say · 4>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armor") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Selzar_L-Crit.lua#L8) \[another task\] · Seek, Kanthu, Rekkor, House, Ebon, Mask, outfitted, parchment, m'rekkor, yourself, another · request, directions • SummonCursorItem Note to Kanthuk #2416 |
| event\_say · 4>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("other task") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Selzar_L-Crit.lua#L11) \[weapon / bow\] · House, Ebon, Mask, Although, Rogue, construction, arrogance, position, training, advance · standing |
| event\_say · 4>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bow") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Selzar_L-Crit.lua#L13) Halfling, Druids, Rivervale, Nektulos, Forest, Leatherfoot, Warriors, Innoruuks, Short, Bow, Black, Mamba, Skin, Lock · hunt |
| event\_say · 4>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("weapon") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Selzar_L-Crit.lua#L15) Beyond, Neriak, Nektulos, Forest, Halflings, Rivervale, Innoruuks, Slay, Large, Snake, Skin, Halfling, Fibula, Clavicle · request, hunt |
| event\_trade · 22 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Halfling Clavicle #19578 + Halfling Fibula #19577 + Large Snake Skin #13060 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Selzar_L-Crit.lua#L23) Carry, enemies, weapon, order, pride, slain • QuestReward Scaled Bone Rapier #19608 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02787

**Spice** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Spice.lua)

NPC candidates 42040

Source text matches [T02553](../../zones/neriakc/t-neriakc.md#t02553). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02788

**Talorial D-Estalian** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua)

NPC candidates 42020

**Inputs** · hail / worthy / task / gather some item / glove / bracer / trouser / slipper / sleeve / skullcap / robe / final test / ready to be test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L4) \[worthy\] · yourself, address, grounds, respect, welcome · greeting, standing, question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("worthy") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L6) \[tasks\] · unfortunately, apprentice, gathering, halflings, complete |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L8) \[gather some items\] · necessary, resources, halfling, specific, fashion · request |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gather some item") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L10) \[Gloves / Robe / Trousers / Sleeves / Skullcap / Bracers / slippers\] · Excellent, Old, Enchanted, Tailors, Kit, Necromancer, Simply, Gloves, Robe, Trousers, Sleeves, Skullcap, Bracers, components · request · variable • SummonCursorItem Old Enchanted Box #17244 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L13) Unholy, Silk, Gloves, 3, Halfling, Hides, 2, Snake, Eggs, Spiderling, Silks, Cask, Old, Enchanted · request • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L16) Unholy, Silk, Bracer, 1, Halfling, Hide, Deathfist, Scouts, Scalp, 2, Snake, Eggs, Old, Enchanted · request • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trouser") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L19) Unholy, Silk, Trousers, 4, Halfling, Hides, 2, Bone, Chips, 3, Spiderling, Silks, 1, Raw · request • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("slipper") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L22) Unholy, Silk, Slipper, 2, Halfling, Hides, Malachites, Old, Enchanted, Infused, interested, collected, approach, prepared · request • SummonCursorItem An Enchanted Slippers Pattern #22630 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L25) Unholy, Silk, Sleeves, 3, Halfling, Hides, 1, Fire, Beetle, Leg, 4, Bone, Chips, 2 · request • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("skullcap") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L28) Unholy, Silk, Skullcap, Gather, 1, Halfling, Hide, 2, Deathfist, Scouts, Scalp, Red, Wine, Infused · request, directions • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L31) \[final test\] · Unholy, Silk, Gown, 4, Halfling, Hides, 1, Black, Wolf, Pelt, 2, Embalming, Dusts, Toe · request • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final test") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L34) Necromancy, determination, knowledgable, complete, content, require · question |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to be test") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Talorial_D-Estalian.lua#L36) Necromancy, Writ, Fallen, 4, Seek, Ultricle, construct, excellent, searched, ancient, believe · request, directions • SummonCursorItem An Ancient Book Binding #17243 |

## Q02789

**Tani N-Mar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Tani_N-Mar.lua)

NPC candidates 42000

**Inputs** · hail / new to the hall / venture to freeport / book of souls / note / stanos

Source text matches [T02555](../../zones/neriakc/t-neriakc.md#t02555). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02790

**Tralon Din-a** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Tralon_Din-a.lua)

NPC candidates 42065

Source text matches [T02556](../../zones/neriakc/t-neriakc.md#t02556). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02791

**Ulazia W-Selo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulazia_W-Selo.lua)

NPC candidates 42080

**Inputs** · hail / disease / poison / heal / curing / i.\* heal / innoruuk / heretic / teir / master

Source text matches [T02557](../../zones/neriakc/t-neriakc.md#t02557). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02792

**Ulraz S-Lon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua)

NPC candidates 42064

**Inputs** · Hail / armor / task / weapon / shield / Ultricle / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L4) \[armor\] · Shadowknight, Lodge, Dead, First, displeasure, protecting, miserable, outfitted, pathetic |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armor") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L6) \[another task\] · Seek, Krivn, Tai, Commoner, Neriak, Lodge, Dead, Simply, outfitted, parchment, requested, instruct, yourself · request, directions • SummonCursorItem Request Parchment #19584 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L9) \[weapon / shield\] · Lodge, Dead, Although, Queens, Shadowknight, construction, arrogance, position, subjects, training · standing |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("weapon") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L11) \[Ultricle\] · Beyond, Neriak, Nektulos, Forest, Ultricle, Leathered, Zombie, Flesh, Petrified, Humerus, Rib, strengthened, abandoned, hardened · request, conflict |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("shield") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L13) \[Ultricle\] · Ultricle, Nektulos, Forest, Petrified, Femurs, strengthened, abandoned, minerals, walking, graves · request |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Ultricle") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L15) Nektulos, Forest, Lavastorm, Mountains, Ultricle, Teir, Dal, Undead, boundaries, displaying, teir'dal, freshly, barren · gratitude, conflict |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("forge") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L17) Blue, Flame, Armory, Neriak, Commons, Ogre, Foreign, Quarter, Sharpening, blacksmithing, purchased, supplies, section, vendors |
| event\_trade · 24 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Leathered Zombie Flesh #19574 + Petrified Humerus #16197 + Petrified Rib #19554 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L25) completely, afterall, sharpen, useless, return · request • QuestReward Rough Sword Blade #19572 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharpened Sword Blade #19573 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L28) surprised, somebody, change, didn't, really · request • Faction The Dead #239 15 • Faction Queen Cristanos Thex #303 2 • Faction King Naythox Thex #278 -2 • Faction Keepers of the Art #275 -2 • Faction Eldritch Collective #245 -2 • Faction Primordial Malice #1522 -30 • QuestReward Bone Hilted Long Sword #19607 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Petrified Femur #19570 + Petrified Femur #19570 + Petrified Femur #19570 + Petrified Femur #19570 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Ulraz_S-Lon.lua#L37) Nektulos, Forest, Lavastorm, Basilisk, Hunt, Hatchling, Skins, Medron, Lask, Furrier, Royale, hatchlings, basilisks, mountains · request, hunt • Faction The Dead #239 15 • Faction Queen Cristanos Thex #303 2 • Faction King Naythox Thex #278 -2 • Faction Keepers of the Art #275 -2 • Faction Eldritch Collective #245 -2 • Faction Primordial Malice #1522 -30 • QuestReward Petrified Femur Shield Frame #19571 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02793

**Verina Tomb** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Verina_Tomb.lua)

NPC candidates 42112

Source text matches [T02559](../../zones/neriakc/t-neriakc.md#t02559). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02794

**Xantis Ixtax** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Xantis_Ixtax.lua)

NPC candidates 42060

**Inputs** · hail / ring of the dead

Source text matches [T02560](../../zones/neriakc/t-neriakc.md#t02560). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02795

**Xon Quexill** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakc/Xon_Quexill.lua)

NPC candidates 42063

**Inputs** · hail / befallen

Source text matches [T02561](../../zones/neriakc/t-neriakc.md#t02561). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


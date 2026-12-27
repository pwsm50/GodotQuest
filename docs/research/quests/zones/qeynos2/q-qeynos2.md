# North Qeynos · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a sewer rat](#q03963) · [Aenia Ghenson](#q03882) · [Astaed Wemor](#q03883) · [Brohan Ironforge](#q03884) · [Camlend Serbold](#q03885) · [Corporal Lancot](#q03886) · [Crow](#q03887) · [Davloran Girionlis](#q03888) · [Dranom Ghenson](#q03889) · [Dren Ironforge](#q03890) · [Enic Ruklin](#q03891) · [Faldor Hendrys](#q03892) · [Felodius Sworddancer](#q03893) · [Filian Weagleross](#q03894) · [Fippy Darkpaw](#q03895) · [Flynn Merrington](#q03896) · [Gerault Takenmaul](#q03897) · [Ghil Starn](#q03898) · [Grarrax Darkpaw](#q03899) · [Guard Aerryn](#q03900) · [Guard Buce](#q03901) · [Guard Deregan](#q03902) · [Guard Drath](#q03903) · [Guard Elron](#q03904) · [Guard Erabb](#q03905) · [Guard Furithane](#q03906) · [Guard Gehnus](#q03907) · [Guard Ginton](#q03908) · [Guard Hezlan](#q03909) · [Guard Imkar](#q03910) · [Guard Liben](#q03911) · [Guard Obyn](#q03912) · [Guard Rashik](#q03913) · [Guard Shorm](#q03914) · [Guard Simkin](#q03915) · [Guard Treitan](#q03916) · [Guard Vaskif](#q03917) · [Guard Wefnin](#q03918) · [Guard Weleth](#q03919) · [Hanns Krieghor](#q03920) · [Hurrieta Ironforge](#q03921) · [Jaylia the Faithful](#q03922) · [Jracol Brestiage](#q03923) · [Kane Bayle](#q03924) · [Knargon Lanenda](#q03925) · [Lashun Novashine](#q03926) · [Leanon Ruksey](#q03927) · [Lieutenant Dagarok](#q03928) · [LuSun](#q03929) · [Moodoro Finharn](#q03930) · [Nax Ghruna](#q03931) · [Nerissa Clothspinner](#q03932) · [Nixx Darkpaw](#q03933) · [Nomsoe Jusagta](#q03934) · [Pelshia Thuxpire](#q03935) · [Phin Esrinap](#q03936) · [Priestess Caulria](#q03937) · [Priestess Jahnda](#q03938) · [Queen Klicnik](#q03939) · [Quinon Hulleaf](#q03940) · [Reldin Harkolis](#q03941) · [Rendallen Ironforge](#q03942) · [Renux Herkanor](#q03943) · [research](#q03964) · [Rineval Talyas](#q03944) · [Rodgar the Tall](#q03945) · [Roesager Thusten](#q03946) · [Sabnie Blagard](#q03947) · [script init](#q03965) · [Seta Bakindo](#q03948) · [Shenro Kazpur](#q03949) · [Sneed Galliway](#q03950) · [Suuspa Clanim](#q03951) · [Svena Ironforge](#q03952) · [Togahn Sorast](#q03953) · [Tomer Instogle](#q03954) · [Tonmerk Plorsin](#q03955) · [Tubal Weaver](#q03956) · [Tyokan Mekase](#q03957) · [Umvera Dekash](#q03958) · [Vegalys Keldrane](#q03959) · [Whysia Flock](#q03960) · [Zannsin Resdinet](#q03961) · [Ziska Ironforge](#q03962)

## Q03963

**a sewer rat** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/a_sewer_rat.lua)

NPC candidates 2175

Source text matches [T03719](../../zones/qeynos2/t-qeynos2.md#t03719). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03882

**Aenia Ghenson** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Aenia_Ghenson.lua)

NPC candidates 2096

**Inputs** · hail / boyfriend / oh glistening crimson rose, you would be such a catch. oh beautiful thornless rose, your essence has no match

Source text matches [T03637](../../zones/qeynos2/t-qeynos2.md#t03637). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03883

**Astaed Wemor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Astaed_Wemor.lua)

NPC candidates 2100

**Inputs** · hail / here to pray / assist the temple / traveling afar / staying close to qeynos / Lempeck Hargrin / bertoxxulous \| plaguebringer / rodcet / heal

Source text matches [T03638](../../zones/qeynos2/t-qeynos2.md#t03638). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03884

**Brohan Ironforge** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua)

NPC candidates 2057

**Inputs** · hail / sorrow / daughter / tayla / hurrieta / favor / too busy / weleana / ton

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L3) \[sorrow\] · thoughts, sorrow, alone, heart, leave · standing |
| event\_say · 4 | e.message:findi("sorrow") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L5) \[daughter / Tayla / do a favor / too busy\] · Tayla, daughter, someone, return, favor, busy · request, directions, question |
| event\_say · 6 | e.message:findi("daughter") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L7) \[Weleana\] · Tayla, Unlike, Weleana, different, physicaly, daughter, marriage, youngest |
| event\_say · 8 | e.message:findi("tayla") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L9) Tayla, Kelethin, Apparently, Qeynos, daughters, citizens, informed, runaway, among |
| event\_say · 10 | e.message:findi("hurrieta") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L11) Hurrieta, Tayla, accepting, children, repulsed, together, believe |
| event\_say · 12 | e.message:findi("favor") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L13) Tayla, Ironforge, Nektulos, blacksmith, daughter, worthy, proof, fine · request, directions, standing |
| event\_say · 14 | e.message:findi("too busy") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L15) Adventurers, themselves, understand, nothing, worry |
| event\_say · 16 | e.message:findi("weleana") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L17) \[Hurrieta\] · Weleana, Tayla, Unfortunately, Jaggedpine, Hurrieta, beautiful, attacked, creature, daughter, enormous · conflict |
| event\_say · 18 | e.message:findi("ton") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L19) Ton, Firepride, blacksmiths, believes, braggart, finest, quite |
| event\_trade · 26 | Sealed Letter #18863 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Brohan_Ironforge.lua#L27) Tayla, deserves, promised, yourself, reward, uphold · gratitude • Faction Merchants of Qeynos #291 50 • Faction Circle of Unseen Hands #223 -10 • Faction Antonius Bayle #219 7 • Faction Coalition of Tradefolk #229 5 • Faction Guards of Qeynos #262 10 • QuestReward pool Combine Long Sword #5303 \| Combine Two Handed Sword #5304 \| Combine Short Sword #5305 \| Combine Scimitar #5313 \| Combine Warhammer #6303 \| Combine Morning Star #6311 \| Combine Great Staff #6312 \| Combine Dagger #7300 \| Combine Spear #7301 \| Combine Rapier #7311 \| Combine Gladius #7499 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03885

**Camlend Serbold** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Camlend_Serbold.lua)

NPC candidates 2092

**Inputs** · hail / rodcet / bloodsaber / bertox / lord grimrot / linarius / defend life

Source text matches [T03640](../../zones/qeynos2/t-qeynos2.md#t03640). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03886

**Corporal Lancot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Corporal_Lancot.lua)

NPC candidates 2097

**Inputs** · hail

Source text matches [T03641](../../zones/qeynos2/t-qeynos2.md#t03641). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03887

**Crow** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua)

NPC candidates 2063

**Inputs** · hail / brew / kane

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -200 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L5) Crow's, selection, thirsty, welcome, brews, ales · greeting |
| event\_say · 3>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L7) Heh, surprised, you've, alive, done |
| event\_say · 9>10 | e.message:findi("brew") → player:GetFactionValue(NPC) \>= 100 and (not quest\_data or not quest\_data.crow\_is\_brewing) | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L11) Serpent's, Spine, Been, Especially, Irontoe, drunkards, expedited, personal, platinum, tomorrow · trade |
| event\_say · 9>12 | e.message:findi("brew") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L13) Serpent's, Spine, Been, Especially, Irontoe, drunkards, personal, keeping, running, trouble |
| event\_say · 9>14 | e.message:findi("brew") → otherwise | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L15) Heh, surprised, you've, alive, done |
| event\_say · 17 | e.message:findi("kane") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L18) \[Crow's special brew\] · Yeah, Kane's, Crow's, someone, special, cases, needs, brew · directions |
| event\_trade · 27 | A Tattered Leather Pouch #17600 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L28) Rat's, Peh, useless, drinks, gets, gold · trade, question • Faction Circle of Unseen Hands #223 2 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • QuestReward Crow's Special Brew #13901 · XP 250 · coin 0c 0s math.random(8)g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 100 and (not quest\_data or not quest\_data.crow\_is\_brewing) and platinum 100 | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L40) Check, tomorrow, batch, brew, i'll • set\_timer "brewing\_complete", 4320000 • set\_global "crow\_is\_brewing", "true", 2, "M80" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 48 | e.timer == "brewing\_complete" | stop\_timer "brewing\_complete" • depop\_with\_timer |
| event\_signal · 56 | e.signal == 1 | [L57 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L57) Sabs · question • signal Sabnie\_Blagard · 2083, 2 |
| event\_signal · 59 | e.signal == 2 | [L60 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L60) Testing, four', three • signal Sabnie\_Blagard · 2083, 5 |
| event\_signal · 62 | e.signal == 3 | [L63 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L63) Excellent, Highpass, protection, merchants, happens, operate, support |
| event\_signal · 70 | e.signal == 4 | [L71 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L71) Anything, love |
| event\_signal · 72 | e.signal == 5 | [L73 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Crow.lua#L73) Bwah, Flynn, love |

## Q03888

**Davloran Girionlis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua)

NPC candidates 2043

**Inputs** · hail / recruit / paladin of rodcet / ready to begin / helm / bracer / armguard / boot / greave / gauntlet / breastplate / job / necessary supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L4) \[recruits\] · Davloran, Girionlis, Holy, Knight, Prime, Healer, Rodcet, Nife, Nowadays, Temple, Life, unimaginable, responsible, fighting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("recruit") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L6) \[Paladin of Rodcet\] · Paladin, Rodcet, developed, exercises, gathering, entering, paladins |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("paladin of rodcet") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L8) \[ready to begin your exercises\] · Fantastic, Lightbringers, Assembly, Kit, Certain, Armor, appropriate, quantities, exercises, materials, combined · request · variable |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to begin") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L10) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Lightbringers, Assembly, Kit, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, specific, provide, recipes · request · variable • SummonCursorItem Lightbringers Assembly Kit #17266 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L13) 2, Bricks, Crude, Iron, 1, Whiskered, Bat, Backbone, Chunk, Meat, Ale, Helm, Lightbringer, assembly • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L16) 1, Bricks, Crude, Iron, Skeleton, Tibia, Gnoll, Pup, Scalp, Ale, Bracer, Lightbringer, assembly, material • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L19) 2, Bricks, Crude, Iron, Fire, Beetle, Carapaces, 1, Gnoll, Jawbone, Raw, Bamboo, Armguards, Lightbringer • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L22) 3, Bricks, Crude, Iron, 1, Wisp, Essence, 2, Rat, Eyes, Boots, Lightbringer, assembly, material • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L25) 4, Bricks, Crude, Iron, 1, Lion, Tail, Ruined, Cat, Pelt, Bottle, Lightstone, Greaves, Lightbringer • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L28) 3, Bricks, Crude, Iron, 1, Black, Wolf, Tooth, Mist, Pelt, 2, Spider, Legs, Gauntlets • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L31) \[job\] · 5, Bricks, Crude, Iron, 1, Rat, Eyes, Fire, Beetle, Eye, Golden, Bandit, Tooth, Medium • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("job") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L34) \[gather the necessary supplies\] · However, blacksmithing, discovered, construct, exercises, necessary · request |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("necessary supplies") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L36) That's, 2, Flawless, Gnoll, Hides, Wisp, Essences, willingness, available, newcomers, together, applaud · request · variable |
| event\_trade · 44 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Wisp Essence #27399 + Wisp Essence #27399 + Flawless Gnoll Hides #27417 + Flawless Gnoll Hides #27417 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Davloran_Girionlis.lua#L45) Its, Smithing, Rodcet, gratitude, materials, remaining, exactly, behold · variable • Faction Knights of Thunder #280 10 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 7 • Faction Guards of Qeynos #262 7 • QuestReward Rodcet Nife Defenders Blade #27490 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03889

**Dranom Ghenson** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Dranom_Ghenson.lua)

NPC candidates 2095

**Inputs** · hail / aenia

Source text matches [T03644](../../zones/qeynos2/t-qeynos2.md#t03644). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03890

**Dren Ironforge** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Dren_Ironforge.lua)

NPC candidates 2070

**Inputs** · hail / Antonian Weapons / Antonian javelins / Antonian long swords / wares / lanhern

Source text matches [T03645](../../zones/qeynos2/t-qeynos2.md#t03645). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03891

**Enic Ruklin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Enic_Ruklin.lua)

NPC candidates 2039

**Inputs** · hail / problem / pool of jahnda / koalindl / frostbite / donation.\* temple.\* thunder \| donate.\* temple.\* thunder

Source text matches [T03646](../../zones/qeynos2/t-qeynos2.md#t03646). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03892

**Faldor Hendrys** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Faldor_Hendrys.lua)

NPC candidates 2140

**Inputs** · hail / tunare \| stormhammer \| eye

Source text matches [T03647](../../zones/qeynos2/t-qeynos2.md#t03647). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03893

**Felodius Sworddancer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Felodius_Sworddancer.lua)

NPC candidates 2060

**Inputs** · hail / story / gnome / forest / excitement / entrance

Source text matches [T03648](../../zones/qeynos2/t-qeynos2.md#t03648). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03894

**Filian Weagleross** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua)

NPC candidates 2042

**Inputs** · hail / important duties / young cleric of rodcet / magical item / helm / bracer / armguard / boot / greave / gauntlet / breastplate / what delivery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L4) \[important duties\] · Pleased, Filian, Weagleross, High, Priest, Rodcet, Nife, important, business, glorious, recently, duties · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("important duties") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L6) \[young cleric of Rodcet\] · Temple, Life, Norrath, Rodcet, adventurer, dedicated, important, perilious, ensuring · directions, standing |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("young cleric of rodcet") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L8) \[magical items\] · Cleric, Rodcet, Nife, development, exercises, important, specific, training |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("magical item") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L10) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Prime, Healers, Mail, Kit, Healer, Initiate, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, materials · request • SummonCursorItem Prime Healers Assembly Kit #17267 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L13) 2, Bricks, Crude, Iron, Ore, 1, Piece, Rat, Fur, Chunk, Meat, Helm, Prime, Healer • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L16) 1, Brick, Crude, Iron, Ore, Brown, Bear, Femur, Giant, Rat, Ear, Bracer, Prime, Healer • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L19) 2, Bricks, Crude, Iron, Ore, King, Snake, Scales, 1, Rat, Whiskers, Large, Myotis, Bat • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L22) 3, Bricks, Crude, Iron, Ore, 1, Severed, Gnoll, Foot, 2, King, Snake, Jawbones, Large • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L25) 4, Bricks, Crude, Iron, Ore, 1, Bear, Meat, Giant, Fire, Beetle, Leg, Young, Plains • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L28) 3, Bricks, Crude, Iron, Ore, 1, Spider, Legs, Lion, Tooth, Wolf, Meat, Bandit, Sash • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L31) \[delivery\] · 5, Bricks, Crude, Iron, Ore, 1, High, Quality, Cat, Pelt, Golden, Bandit, Tooth, Shadow • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what delivery") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Filian_Weagleross.lua#L34) Blackburrow, Gnolls, 1, Perfect, Gnoll, Skin, 2, Severed, Paws, stockpiling, rewarded, scouting, supplies, upcoming · request, conflict • SummonCursorItem Bag of Rations #27498 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03895

**Fippy Darkpaw** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Fippy_Darkpaw.lua)

NPC candidates 2174

Source text matches [T03650](../../zones/qeynos2/t-qeynos2.md#t03650). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03896

**Flynn Merrington** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Flynn_Merrington.lua)

NPC candidates 2091

**Inputs** · hail / mira.\* tax / gnoll loving weakling.\* feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Flynn_Merrington.lua#L4) Fish's, regulars, another, chump, gnoll, likes |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Flynn_Merrington.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8 | e.message:findi("mira.\* tax") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Flynn_Merrington.lua#L9) \[gnoll loving weakling who isn't fit to comb my feet\] · Yeah, merchant's, weakling, little, loving, gnoll · request, question |
| event\_say · 10 | e.message:findi("gnoll loving weakling.\* feet") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Flynn_Merrington.lua#L12) Heh, weakling, loving, gnoll, isn't, bwah · question · variable • Faction Circle of Unseen Hands #223 -1 • SummonCursorItem Sayers Tax Payment #13174 • signal Sabnie\_Blagard · 2083, 6 • signal Crow · 2063, 5 • signal Moodoro\_Finharn · 2040, 1 |
| event\_trade · 23 | Eruds Tonic #13122 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Flynn_Merrington.lua#L24) That's, cutting, middle, thanks, beat, chum · gratitude • Faction Circle of Unseen Hands #223 -20 • Faction Merchants of Qeynos #291 3 • Faction Corrupt Qeynos Guards #230 -3 • Faction Guards of Qeynos #262 3 • Faction Kane Bayle #273 -2 • QuestReward Label of Erud's Tonic #13123 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Flynn_Merrington.lua#L37) Erudites, handle, liquor, feed, fish |
| event\_signal · - | — | signal Moodoro\_Finharn · 2040, 1 |

## Q03897

**Gerault Takenmaul** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Gerault_Takenmaul.lua)

NPC candidates 2065

**Inputs** · hail / treant wood / donate \| donation

Source text matches [T03652](../../zones/qeynos2/t-qeynos2.md#t03652). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03898

**Ghil Starn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Ghil_Starn.lua)

NPC candidates 2084

**Inputs** · hail / den / Hanns / captain rohand / package

Source text matches [T03653](../../zones/qeynos2/t-qeynos2.md#t03653). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03899

**Grarrax Darkpaw** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Grarrax_Darkpaw.lua)

NPC candidates 2103

Source text matches [T03654](../../zones/qeynos2/t-qeynos2.md#t03654). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03900

**Guard Aerryn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua)

NPC candidates 2121

**Inputs** · hail / prime healer / disease of evil that is spreading / bloody saber / blackburrow \| gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 18 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L3) Commander, Bayle, Irontoe, Crow's, trouble-making, anything, sneaking, noticed, strange · question • signal Guard\_Hezlan · 2094, 1 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L10) \[Prime Healer\] · Prime, Healer, patrol, sorry, chat, walk · greeting · variable |
| event\_say · 11 | e.message:findi("prime healer") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L12) \[disease of evil that is spreading\] · Rodcet, Nife, Prime, Healer, Qeynos, North, Norrath, dedicated, spreading, follower, strength, disease · directions |
| event\_say · 13 | e.message:findi("disease of evil that is spreading") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L14) \[bloody saber\] · Priests, Life, Bertoxxulous, Plaguebringer, Qeynos, followers, forehead, bloated, several, working |
| event\_say · 15 | e.message:findi("bloody saber") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L16) Bertoxxulous, Bloodsabers, Plains, Karana, Qeynos, shadowknights, necromancers, somewhere, clerics, rumored |
| event\_say · 17 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L18) Priests, Life, Sabertooths, Blackburrow, Rodcet, campaign, diseases, infected, against, believe |
| event\_say · 19 | e.message:findi("weapon") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L20) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 21 | e.message:findi("order of the three") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L22) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 23 | e.message:findi("monk guild") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L24) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 25 | e.message:findi("bank") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L26) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 27 | e.message:findi("port") or e.message:findi("dock") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L28) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 29 | e.message:findi("kane") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L30) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 31 | e.message:findi("circle.\* unseen hand") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L32) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 33 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L34) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 35 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L36) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 37 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L38) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 39 | e.message:findi("jaggedpine treefolk") | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L40) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 41 | e.message:findi("linarius") | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L42) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 43 | e.message:findi("south qeynos") | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L44) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 45 | e.message:findi("inn") or e.message:findi("rest") | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L46) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 47 | e.message:findi("antonius") | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L48) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 49 | e.message:findi("tillin") | [L50 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Aerryn.lua#L50) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## Q03901

**Guard Buce** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Buce.lua)

NPC candidates 2016

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03656](../../zones/qeynos2/t-qeynos2.md#t03656). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03902

**Guard Deregan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Deregan.lua)

NPC candidates 2117

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03657](../../zones/qeynos2/t-qeynos2.md#t03657). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03903

**Guard Drath** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Drath.lua)

NPC candidates 2013

**Inputs** · hail / queen \| beetle / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03658](../../zones/qeynos2/t-qeynos2.md#t03658). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03904

**Guard Elron** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Elron.lua)

NPC candidates 2080

**Inputs** · hail / lucie / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03659](../../zones/qeynos2/t-qeynos2.md#t03659). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03905

**Guard Erabb** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Erabb.lua)

NPC candidates 2120

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03660](../../zones/qeynos2/t-qeynos2.md#t03660). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03906

**Guard Furithane** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Furithane.lua)

NPC candidates 2116

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03661](../../zones/qeynos2/t-qeynos2.md#t03661). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03907

**Guard Gehnus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Gehnus.lua)

NPC candidates 2093

**Inputs** · hail / saber \| gnoll \| blackburrow / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03662](../../zones/qeynos2/t-qeynos2.md#t03662). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03908

**Guard Ginton** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Ginton.lua)

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03663](../../zones/qeynos2/t-qeynos2.md#t03663). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03909

**Guard Hezlan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Hezlan.lua)

NPC candidates 2094

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03665](../../zones/qeynos2/t-qeynos2.md#t03665). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03910

**Guard Imkar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Imkar.lua)

NPC candidates 2113

**Inputs** · hail / dark force / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03666](../../zones/qeynos2/t-qeynos2.md#t03666). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03911

**Guard Liben** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Liben.lua)

NPC candidates 2122

**Inputs** · hail / wrong crowd / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03667](../../zones/qeynos2/t-qeynos2.md#t03667). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03912

**Guard Obyn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Obyn.lua)

NPC candidates 2106

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03668](../../zones/qeynos2/t-qeynos2.md#t03668). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03913

**Guard Rashik** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Rashik.lua)

NPC candidates 2008

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03669](../../zones/qeynos2/t-qeynos2.md#t03669). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03914

**Guard Shorm** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Shorm.lua)

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03670](../../zones/qeynos2/t-qeynos2.md#t03670). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03915

**Guard Simkin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Simkin.lua)

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03671](../../zones/qeynos2/t-qeynos2.md#t03671). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03916

**Guard Treitan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Treitan.lua)

NPC candidates 2110

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

Source text matches [T03672](../../zones/qeynos2/t-qeynos2.md#t03672). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03917

**Guard Vaskif** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Vaskif.lua)

NPC candidates 2115

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03673](../../zones/qeynos2/t-qeynos2.md#t03673). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03918

**Guard Wefnin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Wefnin.lua)

NPC candidates 2012

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03674](../../zones/qeynos2/t-qeynos2.md#t03674). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03919

**Guard Weleth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Guard_Weleth.lua)

NPC candidates 2079

**Inputs** · hail / nesiff / arrows / crate / Lieutenant Dagarok / do not trust him / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

Source text matches [T03675](../../zones/qeynos2/t-qeynos2.md#t03675). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03920

**Hanns Krieghor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua)

NPC candidates 2074

**Inputs** · hail / knargon / carson has a mole in the highpass / stanos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L3) Prak, Karanas, Rujahn, Tahslek, information, recognize, evening, working, bandit · question • signal Zannsin\_Resdinet · 2085, 2 |
| event\_signal · 5 | e.signal == 2 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L6) Hmmff, Anyway, Prak, Let's, pathetic, bandits, quickly, someone, nosing • signal Zannsin\_Resdinet · 2085, 3 |
| event\_signal · 8 | e.signal == 3 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L9) Lomarc, Mermaid's, Lure, delivery, already, guards, laying, owner · trade • signal Renux\_Herkanor · 2033, 1 |
| event\_signal · 11 | e.signal == 4 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L12) Finally, Send, Finish, Malka, Stanos, Shame, Circle, valuables, whatever, yourself, carcass, escaped · request, hunt, directions • signal Renux\_Herkanor · 2033, 2 |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L19) Hanns, along, fine |
| event\_say · 20 | e.message:findi("knargon") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L21) scurrying, somewhere, suppose, little, weasel |
| event\_say · 22 | e.message:findi("carson has a mole in the highpass") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L23) \[I want him to send some of his men to Prak in Highpass\] · Arrgg, Carson, Sometimes, Zannsin, Prak, Highpass, practically, anything, control, useless, can't |
| event\_say · 24 | e.message:findi("stanos") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L25) Stanos, Herkanor, frustration, hightail, bastard, attack, inform · request, directions, conflict, question · variable • DoAnim 60 |
| event\_trade · 33 | Napkin From Crows #18708 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L34) \[shipment\] · Lucky, Knargon, Remember, breathing, business, followed, shipment, yourself · directions • Faction Circle of Unseen Hands #223 100 • Faction Merchants of Qeynos #291 -15 • Faction Corrupt Qeynos Guards #230 15 • Faction Guards of Qeynos #262 -15 • Faction Kane Bayle #273 10 • QuestReward Second Hand Tunic\* #13501 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Head of Stanos #28058 | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hanns_Krieghor.lua#L42) Circle, yourself, bastard, finally, suffice, friend · request • Faction Circle of Unseen Hands #223 200 • Faction Merchants of Qeynos #291 -30 • Faction Corrupt Qeynos Guards #230 30 • Faction Guards of Qeynos #262 -30 • Faction Kane Bayle #273 20 • QuestReward Fanged Skull Stiletto #7501 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03921

**Hurrieta Ironforge** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Hurrieta_Ironforge.lua)

NPC candidates 2038

**Inputs** · hail / children / tayla / weleana / brohan

Source text matches [T03677](../../zones/qeynos2/t-qeynos2.md#t03677). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03922

**Jaylia the Faithful** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jaylia_the_Faithful.lua)

NPC candidates 2053

**Inputs** · hail / holy knights / freeport / heretics / rodcet nife / realm of heroes / plan / healthy priests / refused / remaining brave soul / end

Source text matches [T03678](../../zones/qeynos2/t-qeynos2.md#t03678). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03923

**Jracol Brestiage** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua)

NPC candidates 2029

**Inputs** · hail / lovely night for a stroll / friend

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L8) Highpass, market, found, lucky, hear |
| event\_say · 17>18 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L19) You'd, better, along, best |
| event\_say · 17>20 | e.message:findi("hail") → otherwise | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L21) Carson, polished, dagger, hates, night, stand · hunt |
| event\_say · 23>24 | e.message:findi("lovely night for a stroll") → player:GetFactionValue(NPC) \>= -100 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L25) \[friend\] · especially, friend, lovely, night, walk · question |
| event\_say · 23>26 | e.message:findi("lovely night for a stroll") → otherwise | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L27) Carson, polished, dagger, hates, night, stand · hunt |
| event\_say · 29>30 | e.message:findi("friend") → player:GetFactionValue(NPC) \>= -100 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L31) friend, memory, fuzzy, prove |
| event\_say · 29>32 | e.message:findi("friend") → otherwise | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L33) Carson, polished, dagger, hates, night, stand · hunt |
| event\_trade · 41 | Bent Playing Card #13903 | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Jracol_Brestiage.lua#L42) Circle, common, guards, nosing, seems, city · request • Faction Carson McCabe #329 5 • Faction Coalition of Tradefolk Underground #336 3 • Faction Ring of Scale #304 -1 • Faction Highpass Guards #332 5 • Faction Merchants of Highpass #331 5 • QuestReward Sealed Note For Knargon #18722 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03924

**Kane Bayle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Kane_Bayle.lua)

NPC candidates 2006

**Inputs** · hail / donation.\* temple.\* thunder \| donate.\* temple.\* thunder / shrine of bertoxxulous / milea / nerissa / bloodsaber / the disease is spreading / going home / going to Highpass

Source text matches [T03680](../../zones/qeynos2/t-qeynos2.md#t03680). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03925

**Knargon Lanenda** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua)

NPC candidates 2072

**Inputs** · hail / freeport \| faydwer \| highpass / jracol / carson / shipment / courier / Hanns / renux \| pelshia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L3) Pelshia, business, how's · question • signal Pelshia\_Thuxpire · 2073, 1 |
| event\_waypoint\_arrive · 5 | e.wp == 7 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L6) Looking, delightful, gorgeous · question |
| event\_waypoint\_arrive · 7 | e.wp == 18 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L8) Pelshia, Renux, Zan, Knargman, telling, giving, ladies, piece, she's • signal Zannsin\_Resdinet · 2085, 1 |
| event\_signal · 14 | e.signal == 1 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L15) tonight, stroll, docks · question • signal Pelshia\_Thuxpire · 2073, 2 |
| event\_say · 21>22 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L23) \[Freeport / Faydwer\] · What's, Knargon, Lanenda, Freeport, Faydwer, importing, business, couple, months, you've · question |
| event\_say · 21>24 | e.message:findi("hail") → otherwise | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L25) Heh, surprised, you've, alive, done |
| event\_say · 27 | e.message:findi("freeport") or e.message:findi("faydwer") or e.message:findi("highpass") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L28) thing, it's |
| event\_say · 29 | e.message:findi("jracol") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L30) \[Carson\] · Carson, certainly, nothing, trouble, likes, he's |
| event\_say · 31 | e.message:findi("carson") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L32) \[Highpass Hold / Hanns\] · Carson, Highpass, Hold, Hanns, business, fortress, control, dealing, called · question |
| event\_say · 33>34 | e.message:findi("shipment") → player:GetFactionValue(NPC) \>= -100 | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L35) \[courier / Lovely night for a stroll\] · Casually, Lovely, followed, shipment, certain, courier, outside · request • SummonCursorItem Bent Playing Card #13903 |
| event\_say · 33>37 | e.message:findi("shipment") → otherwise | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L38) Heh, surprised, you've, alive, done |
| event\_say · 40 | e.message:findi("courier") | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L41) \[McCabe\] · Racol, shipment, courier, j'racol, nothing, usually · standing |
| event\_say · 42>43 | e.message:findi("Hanns") → player:GetFactionValue(NPC) \>= 100 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L44) dangerous, genuinely, otherwise, thinking, won't |
| event\_say · 42>45 | e.message:findi("Hanns") → player:GetFactionValue(NPC) \>= 0 | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L46) Circle, contributions, recognized, little, deeds, prove |
| event\_say · 42>47 | e.message:findi("Hanns") → otherwise | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L48) Heh, surprised, you've, alive, done |
| event\_say · 50>51 | e.message:findi("renux") or e.message:findi("pelshia") → player:GetFactionValue(NPC) \>= 100 | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L52) Ain't, little, vixen, wants · question |
| event\_say · 50>53 | e.message:findi("renux") or e.message:findi("pelshia") → player:GetFactionValue(NPC) \>= 0 | [L54 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L54) Circle, contributions, recognized, little, deeds, prove |
| event\_say · 50>55 | e.message:findi("renux") or e.message:findi("pelshia") → otherwise | [L56 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L56) Heh, surprised, you've, alive, done |
| event\_trade · 64 | player:GetFactionValue(NPC) \>= 0 and Sealed Note For Knargon #18722 | [L65 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L65) \[Carson has a mole in the Highpass\] · Hmm, Carson, Hanns, Highpass, problem', costing, better, guards, little • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • QuestReward none · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 74 | returned | [L75 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Knargon_Lanenda.lua#L75) thanks, guess, quite · gratitude |

## Q03926

**Lashun Novashine** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua)

NPC candidates 2032

**Inputs** · hail / rodcet nife \| prime healer / heal \| cure / bertoxxulous \| bloodsabers / temple \| life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L3) \[Rodcet Nife\] · Lashun, Novashine, Rodcet, Nife, Prime, Healer, Norrath, difficult, preserve, willing, corner, humble · variable |
| event\_say · 4 | e.message:findi("rodcet nife") or e.message:findi("prime healer") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L5) Rodcet, Nife, Prime, Healer, Norrath, Temple, Life, North, Qeynos, dedicated, protects, clerics, disease, health · directions |
| event\_say · 6 | e.message:findi("heal") or e.message:findi("cure") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L7) Rodcet, 2, Norrath, Bertoxxulous, Prime, Healer, diseases, donation, offering, desire, pieces · request, directions, trade |
| event\_say · 8 | e.message:findi("bertoxxulous") or e.message:findi("bloodsabers") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L9) Bertoxxulous, Plane, Disease, Temple, Life's, Bloodsabers, Qeynos, disciples, followers, breeding, greatest, planning |
| event\_say · 10 | e.message:findi("temple") or e.message:findi("life") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L11) Temple, Life, Follow, salvation, lost, wish · directions • move\_to 0, 0, 4, 0, false |
| event\_waypoint\_arrive · 17 | e.wp == 13 or e.wp == 14 or e.wp == 15 | [L18 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L18) Cease, Temple, Life, Rodcet, Nife, salvation, conflict, endless, awaits, glory · directions |
| event\_waypoint\_arrive · 19 | e.wp == 57 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L20) Qeynos, Seek, Prime, Healer, Rodcet, Nife, Temple, Life, adventurer, redemption, salvation, glorious, chaotic · directions, greeting, question |
| event\_trade · 28 | gold 2 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L29) Temple, Life, Rodcet, Nife, donation, cleanse, body, ills · gratitude • CastSpell 213, player.ID • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L41) Prime, Healer, light, scars, young, wash · standing • CastSpell 200, player.ID • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 52 | Bone Chips #13073 + Bone Chips #13073 | [L53 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lashun_Novashine.lua#L53) Prime, Healer, light, scars, young, wash · standing • CastSpell 200, player.ID • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03927

**Leanon Ruksey** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Leanon_Ruksey.lua)

NPC candidates 2123

**Inputs** · hail

Source text matches [T03683](../../zones/qeynos2/t-qeynos2.md#t03683). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03928

**Lieutenant Dagarok** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Lieutenant_Dagarok.lua)

NPC candidates 2020

**Inputs** · hail / weleth / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest

Source text matches [T03684](../../zones/qeynos2/t-qeynos2.md#t03684). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03929

**LuSun** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/LuSun.lua)

NPC candidates 2077

**Inputs** · hail / tomer

Source text matches [T03685](../../zones/qeynos2/t-qeynos2.md#t03685). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03930

**Moodoro Finharn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua)

NPC candidates 2040

**Inputs** · hail / testament of vanear / ran / page 34 / tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L4) Especially, Crow's, Although, traveler, shadier, fellow, places, crowd · greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 8 | e.message:findi("testament of vanear") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L9) Moodoro, Testament, Vanear, knowledge, course, little, pieces, heard · trade |
| event\_say · 10 | e.message:findi("ran") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L11) Ran, Flamespinner, Highpass, Hold, librarian |
| event\_say · 12 | e.message:findi("page 34") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L13) 34, Pretty, Ante, 4, Let's, important, someone, jester, really, smart · request, trade, question |
| event\_say · 14 | e.message:findi("tonic") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L15) Erud's, Erudin, merchant, sells, tonic, water |
| event\_waypoint\_arrive · 20 | e.wp == 6 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L21) feel • signal Flynn\_Merrington · 2091, 1, 1 |
| event\_waypoint\_arrive · 23 | e.wp == 14 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L25) Ooooh, Bllaughhh, Ooh, tonic |
| event\_signal · 31 | e.signal == 1 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L32) pitiful, burp |
| event\_trade · 40 | Eruds Tonic #13118 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L41) returned, little, return, maker · request, gratitude • Faction Crimson Hands #233 20 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -3 • Faction High Guard of Erudin #267 2 • QuestReward none · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 48 | Jester #13994 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L49) Lucky, Even, together, fiction, nothing, hoping, really • QuestReward Page 34 of a Book #13836 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 51 | gold 4 | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L52) question • QuestReward pool Jester #13994 \| Queen #13993 \| King #13992 \| Knight #13995 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 54 | gold 2 | [L55 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L55) \[Ran\] · 30, 34, Ran, bindings, garbage, missing, nothing, ripped • QuestReward Testament of Vanear #17918 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L62 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Moodoro_Finharn.lua#L62) corpse, i'll, says · variable |

## Q03931

**Nax Ghruna** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nax_Ghruna.lua)

NPC candidates 2061

**Inputs** · stanos / highpass

Source text matches [T03687](../../zones/qeynos2/t-qeynos2.md#t03687). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03932

**Nerissa Clothspinner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua)

NPC candidates 2036

**Inputs** · hail / sister / deliver a note / rumors / fear / guardian

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 17 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L3) sister, show · question |
| event\_waypoint\_arrive · 8 | e.wp == 43 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L9) Bartender, water |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L15) \[Rumors / sister\] · Qeynos, Rumors, Believe, corruption, careful, sister, city, true · warning |
| event\_say · 16>17 | e.message:findi("sister") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L18) Karanas, Milea, deliver, warrior, really, sister, note · request, question |
| event\_say · 16>19 | e.message:findi("sister") → otherwise | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L20) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 22>23 | e.message:findi("deliver a note") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L24) Godspeed, adventurer, brave • SummonCursorItem A Tattered Note #18801 |
| event\_say · 22>26 | e.message:findi("deliver a note") → otherwise | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L27) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 29>30 | e.message:findi("rumors") → player:GetFactionValue(NPC) \>= 0 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L31) \[fear for my life\] · Qeynos, Taxes, vulnerable, merchants, outlands, current, leaving · conflict |
| event\_say · 29>32 | e.message:findi("rumors") → otherwise | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L33) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 35>36 | e.message:findi("fear") → player:GetFactionValue(NPC) \>= 0 | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L37) \[guardian\] · During, Qeynos, approached, shoulders, believes, carrying, drinking · directions |
| event\_say · 35>38 | e.message:findi("fear") → otherwise | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L39) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 41>42 | e.message:findi("guardian") → player:GetFactionValue(NPC) \>= 0 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L43) Qeynos, Kane, Bayle, Guards, Every, adventure, commander, guardian, ignores, friend |
| event\_say · 41>44 | e.message:findi("guardian") → otherwise | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L45) Mend, person, heard, trust, talk, ways · standing |
| event\_trade · 53 | Monogrammed Cloth #13302 | [L54 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nerissa_Clothspinner.lua#L54) Astaed, Wemor, Temple, Life, understand, concerned, respected, troubled, easing · gratitude • Faction Merchants of Qeynos #291 15 • Faction Circle of Unseen Hands #223 -3 • Faction Antonius Bayle #219 2 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 3 • QuestReward A tattered note #18862 · XP 1000 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03933

**Nixx Darkpaw** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nixx_Darkpaw.lua)

NPC candidates 2127

Source text matches [T03689](../../zones/qeynos2/t-qeynos2.md#t03689). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03934

**Nomsoe Jusagta** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Nomsoe_Jusagta.lua)

NPC candidates 2088

**Inputs** · hail / disciple of life / deliver a flask / bertoxxulous \| plaguebringer / trintle / prime healer / heal

Source text matches [T03690](../../zones/qeynos2/t-qeynos2.md#t03690). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03935

**Pelshia Thuxpire** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Pelshia_Thuxpire.lua)

NPC candidates 2073

**Inputs** · hail

Source text matches [T03691](../../zones/qeynos2/t-qeynos2.md#t03691). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03936

**Phin Esrinap** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Phin_Esrinap.lua)

NPC candidates 2075

**Inputs** · hail / white headband / yellow headband / orange headband / Headband / Tomer Instogle / Konem / gnoll / black headband / lusun / red \| purple \| blue

Source text matches [T03692](../../zones/qeynos2/t-qeynos2.md#t03692). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03937

**Priestess Caulria** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua)

NPC candidates 2090

**Inputs** · hail / serve the prime healer \| serve rodcet nife / fleshy orb / prime healer \| rodcet nife / bertoxxulous \| plaguebringer / heal / contemplation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L5) \[Prime Healer / serve Rodcet Nife\] · Temple, Life, Prime, Healer, Rodcet, Nife, sustaining, followers, interest, presence, welcome · greeting, question |
| event\_say · 6>7 | e.message:findi("serve the prime healer") or e.message:findi("serve rodcet nife") → player:GetFactionValue(NPC) \>= -100 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L8) Prime, Healer, Qeynos, Temple, Life, surrounding, terrirories, commanded, creatures, encounter · request, hunt |
| event\_say · 6>9 | e.message:findi("serve the prime healer") or e.message:findi("serve rodcet nife") → otherwise | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L10) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 12 | e.message:findi("fleshy orb") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L13) talking |
| event\_say · 14 | e.message:findi("prime healer") or e.message:findi("rodcet nife") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L15) \[serve the Prime Healer / need more time for contemplation\] · Prime, Healer, Rodcet, Nife, Him, contemplation, creature, breathe, living, every · question |
| event\_say · 16 | e.message:findi("bertoxxulous") or e.message:findi("plaguebringer") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L17) \[Bertoxxulous\] · Lord, Disease, Plaguebringer, Dinithn'al, Bertoxxulous, followers, brought, beauty, oppose, allow |
| event\_say · 18 | e.message:findi("heal") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L19) Brother, Tonmerk, Plorsin, request, speak |
| event\_say · 20 | e.message:findi("contemplation") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L21) Sometimes, understand, deities, filled, person, false |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= -100 and Diseased Wolf Pelt #13949 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L29) Bertoxxulous, Prime, Healer, favorably, tainted, bitten, thanks, beast · gratitude, conflict • CastSpell 96, player.ID • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 7250 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= -100 and Putrid Bear Hide #13298 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L39) Treefolk, adventurers, difficult, devotion, personal, disease · hunt, gratitude • CastSpell 96, player.ID • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward Spell: Endure Disease #15226 · XP 35350 · coin 0c 0s math.random(10)g 1p |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= -100 and Fleshy Orb #13950 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Caulria.lua#L49) Qeynos, Freeport, Lorme, Tredore, Show, Outfit, surrounding, increase, yourself, expense, explain · request, trade, standing • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward Fleshy Orb #13951 · XP 9350 · coin 0c 0s math.random(20)g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03938

**Priestess Jahnda** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Priestess_Jahnda.lua)

NPC candidates 2078

**Inputs** · hail / blessed oil / hayle mool / paw / bertoxxulous \| plaguebringer / bloodsaber / rodcet / heal / honored member

Source text matches [T03694](../../zones/qeynos2/t-qeynos2.md#t03694). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03939

**Queen Klicnik** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Queen_Klicnik.lua)

NPC candidates 2108

Source text matches [T03695](../../zones/qeynos2/t-qeynos2.md#t03695). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03940

**Quinon Hulleaf** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Quinon_Hulleaf.lua)

NPC candidates 2027

**Inputs** · hail

Source text matches [T03696](../../zones/qeynos2/t-qeynos2.md#t03696). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03941

**Reldin Harkolis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua)

NPC candidates 2056

**Inputs** · hail / secret / gear / boot / bracer / cap / glove / legging / sleeve / tunic / next job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L4) \[secrets\] · Circle, Unseen, Hands, Neither, organization, undertakings, passageways, catacombs, borders · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("secret") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L6) \[gear\] · Circle, Hans, Qeynos, Guard, Antonius, Bayle, organization, association, significant, discovered, profession · directions |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gear") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L8) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / next job\] · Curing, Kit, Sturdy, Workmans, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, inconspicuous, materials, outfitted · request, question • SummonCursorItem Curing Kit #17125 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L11) \[silk thread\] · Sturdy, Workmans, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L14) \[silk thread\] · Sturdy, Workmans, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L17) \[silk thread\] · Sturdy, Workmans, Cap, Curing, Kit, Tattered, Coif, Pattern, components, necessary, combine, require, myotis • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L20) \[silk thread\] · Sturdy, Workmans, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legging") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L23) \[silk thread\] · Sturdy, Workmans, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, combine, quality, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L26) \[silk thread\] · Sturdy, Workmans, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, quality, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L29) \[silk thread\] · Sturdy, Workmans, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, combine, quality, require • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("next job") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L32) Qeynos, Guardsman, Guard, Gregor, West, Karanas, intercepted, eventually, patrolling, possession, currently · request, directions |
| event\_trade · 40 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Message in Thieves Cant #19942 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L41) Excellent, Rusty, Unseen, Hands, Dagger, accomplished, sharpening, unfamiliar, finishing, fortunate · request • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • QuestReward Rusty Unseen Hands Dagger #19943 · exp 1000 |
| event\_trade · 49 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharpened Unseen Hands Dagger #19944 + Gnoll Fang #13915 + Large King Snake Skin #19945 | [L50 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Reldin_Harkolis.lua#L50) Herei, fashions, polishes, faintly, fastens, glowing • QuestReward Dagger of Unseen Hands #20266 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03942

**Rendallen Ironforge** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Rendallen_Ironforge.lua)

NPC candidates 2071

**Inputs** · hail

Source text matches [T03698](../../zones/qeynos2/t-qeynos2.md#t03698). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03943

**Renux Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Renux_Herkanor.lua)

NPC candidates 2033

**Inputs** · hail / knargon / who.\* carson / about stanos / Lomarc / him.\* mermaid

Source text matches [T03699](../../zones/qeynos2/t-qeynos2.md#t03699). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03964

**research** · dialogue, quest lead, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/encounters/research.lua)

NPC candidates 2052, 2022, 2000, 2019, 2010

**Inputs** · hail / research / interested / problem / test animals / volatile / place them in the container / gnome / test

Source text matches [T03720](../../zones/qeynos2/t-qeynos2.md#t03720). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03944

**Rineval Talyas** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Rineval_Talyas.lua)

NPC candidates 2041

**Inputs** · hail / scribe / told me

Source text matches [T03700](../../zones/qeynos2/t-qeynos2.md#t03700). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03945

**Rodgar the Tall** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Rodgar_the_Tall.lua)

NPC candidates 2064

**Inputs** · hail / treant wood / favor / donate \| donation

Source text matches [T03701](../../zones/qeynos2/t-qeynos2.md#t03701). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03946

**Roesager Thusten** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Roesager_Thusten.lua)

NPC candidates 2059

**Inputs** · hail / prime / disease / Bertoxxulous / proof / temple of life / niclaus

Source text matches [T03702](../../zones/qeynos2/t-qeynos2.md#t03702). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03947

**Sabnie Blagard** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Sabnie_Blagard.lua)

NPC candidates 2083

**Inputs** · hail

Source text matches [T03703](../../zones/qeynos2/t-qeynos2.md#t03703). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03965

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/script_init.lua)

Source text matches [T03721](../../zones/qeynos2/t-qeynos2.md#t03721). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03948

**Seta Bakindo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua)

NPC candidates 2086

**Inputs** · hail / what test / ready \| begin / cap / bracer / sleeve / sandal / trouser / glove / robe / problem / silent fist clan member / who.\* tomer / find him / found tomer \| brought tomer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L4) \[tests\] · Master, Seta, Silent, Fist, Clan, currently, complete, deadlier, mastered, recruits · greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what test") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L6) \[ready to begin the tests\] · Silent, Fist, Assembly, Kit, attribute, training, explain, passing, present |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready") or e.message:findi("begin") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L8) \[Cap / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Qeynos, Armor, Silent, Fist, Cap, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, surroundings, adventuring, different · request, directions · variable • SummonCursorItem Silent Fist Assembly Kit #17270 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L11) 2, Woven, Spider, Silks, 1, Skeleton, Tibia, Field, Rat, Skull, Cloth, Cap, Silent, Fist • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L14) 1, Woven, Spider, Silk, 2, Rat, Whiskers, Gnoll, Jawbone, Cloth, Wristband, Bracer, Silent, Fist • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L17) 2, Woven, Spider, Silks, Rabid, Wolf, Hides, Cloth, Sleeves, Silent, Fist, assembly, material, combine • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sandal") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L20) 3, Woven, Spider, Silks, 1, Severed, Gnoll, Foot, Backbone, Bone, Chip, Cloth, Sandals, Silent • SummonCursorItem An Enchanted Sandals Pattern #22585 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trouser") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L23) 4, Woven, Spider, Silks, 1, Bandit, Sash, Matted, Lion, Pelt, Giant, Egg, Sack, Trousers • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L26) 3, Woven, Spider, Silks, 1, Giant, Fire, Beetle, Eye, Chunk, Meat, Ale, Young, Puma • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L29) \[problem\] · 5, Woven, Spider, Silks, 1, High, Quality, Cat, Pelt, Shadow, Wolf, Paw, Severed, Gnoll • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("problem") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L32) \[Silent Fist clan member\] · Qeynos, Silent, Fist, individuals, themselves, muggings, numerous, corrupt |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silent fist clan member") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L34) Konem, Matse, Qeynos, Hills, Sayers, Lately, Rid, 1, High, Quality, Gnoll, Fur, demanding, providing · request, directions, trade |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("who.\* tomer") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L36) \[find him\] · Tomer, starting, haven't, someone, really, heard · directions, question |
| event\_say · 2>37>38 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("find him") → player:GetFaction(NPC) \<= 5 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L39) Qeynos, Gates, Seta, brothers, reported, haven't, defend, escort · directions |
| event\_say · 2>37>40 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("find him") → otherwise | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L41) previous, actions, disgust, nothing, guild · standing |
| event\_say · 2>43 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("found tomer") or e.message:findi("brought tomer") | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L44) Tomer, thought, young, last, seen, we'd · variable • signal Tomer\_Instogle · 2030, 1 |
| event\_say · 47>48 | otherwise → e.message:findi("hail") | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L49) Master, Seta, Silent, Fist, Clan, currently, deadlier, mastered, recruits, strength · greeting |
| event\_say · 47>50 | otherwise → e.message:findi("problem") | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L51) \[Silent Fist clan member\] · Qeynos, Silent, Fist, individuals, themselves, muggings, numerous, corrupt |
| event\_say · 47>52 | otherwise → e.message:findi("silent fist clan member") | [L53 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L53) Konem, Matse, Qeynos, Hills, Sayers, Lately, Rid, 1, High, Quality, Gnoll, Fur, demanding, providing · request, directions, trade |
| event\_say · 47>54 | otherwise → e.message:findi("who.\* tomer") | [L55 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L55) \[find him\] · Tomer, starting, haven't, someone, really, heard · directions, question |
| event\_say · 47>56>57 | otherwise → e.message:findi("find him") → player:GetFaction(NPC) \<= 5 | [L58 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L58) Qeynos, Gates, Seta, brothers, reported, haven't, defend, escort · directions |
| event\_say · 47>56>59 | otherwise → e.message:findi("find him") → otherwise | [L60 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L60) previous, actions, disgust, nothing, guild · standing |
| event\_say · 47>62 | otherwise → e.message:findi("found tomer") or e.message:findi("brought tomer") | [L63 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L63) Tomer, thought, young, last, seen, we'd · variable • signal Tomer\_Instogle · 2030, 1 |
| event\_trade · 72 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sironan's Head #27425 + Yalroen's Head #27426 + High Quality Gnoll Fur #27427 | [L73 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Seta_Bakindo.lua#L73) Konem, enlightenment, tranquility, beginning, farewell, corrupt · gratitude • Faction Silent Fist Clan #309 10 • Faction Guards of Qeynos #262 1 • Faction Ashen Order #361 1 • QuestReward Silent Fist Clansman Hand Wraps #27494 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03949

**Shenro Kazpur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Shenro_Kazpur.lua)

NPC candidates 2076

**Inputs** · hail / lusun

Source text matches [T03705](../../zones/qeynos2/t-qeynos2.md#t03705). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03950

**Sneed Galliway** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Sneed_Galliway.lua)

NPC candidates 2067

**Inputs** · hail / problem / ronn castekin / tax

Source text matches [T03706](../../zones/qeynos2/t-qeynos2.md#t03706). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03951

**Suuspa Clanim** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Suuspa_Clanim.lua)

NPC candidates 2058

**Inputs** · hail / Bertoxxulous / new disease / Bloodsabers / join the fight / rat-shaped ring \| rat shaped ring / Prime Healer \| Rodcet Nife / trintle.\* attack / heal

Source text matches [T03707](../../zones/qeynos2/t-qeynos2.md#t03707). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03952

**Svena Ironforge** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Svena_Ironforge.lua)

NPC candidates 2068

**Inputs** · hail / tayla / her kind

Source text matches [T03708](../../zones/qeynos2/t-qeynos2.md#t03708). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03953

**Togahn Sorast** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Togahn_Sorast.lua)

NPC candidates 2087

**Inputs** · hail / white \| yellow \| orange / headbands / red headband / brother dareb / splitpaw / Ghanex Drah / purple headband / evil items / skull / Dagger of Marnek / Coronet of Buried Blood / blue headband / black headband / LuSun

Source text matches [T03709](../../zones/qeynos2/t-qeynos2.md#t03709). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03954

**Tomer Instogle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tomer_Instogle.lua)

NPC candidates 2030

**Inputs** · Hail / dogs \| mutts / clan / seta.\* find you / carry.\* backpack / lead.\* seta

Source text matches [T03710](../../zones/qeynos2/t-qeynos2.md#t03710). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03955

**Tonmerk Plorsin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tonmerk_Plorsin.lua)

NPC candidates 2089

**Inputs** · hail / cure disease / cure poison / healing / prime healer \| rodcet nife / academy of arcane science / pickup.\* reagent / Serna Tasknon / shark powder / bertoxxulous \| plaguebringer

Source text matches [T03711](../../zones/qeynos2/t-qeynos2.md#t03711). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03956

**Tubal Weaver** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tubal_Weaver.lua)

NPC candidates 2062

**Inputs** · hail

Source text matches [T03712](../../zones/qeynos2/t-qeynos2.md#t03712). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03957

**Tyokan Mekase** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua)

NPC candidates 2004

**Inputs** · hail / scroll strongbox / whysia / prayer beads

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L3) \[scroll strongboxes\] · Temple, Life, exclusively, strongboxes, members, scroll, unsure |
| event\_say · 4>5 | e.message:findi("scroll strongbox") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L6) \[Whysia\] · Most, 20, Whysia, 30, 40, strongboxes, numbered, personal, handles, members · request |
| event\_say · 4>7 | e.message:findi("scroll strongbox") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L8) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 10 | e.message:findi("whysia") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L11) Whysia, night, quite, shift, works |
| event\_say · 12 | e.message:findi("prayer beads") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L13) Priests, Life, 100, necklaces, donation, recharge, standing, blessed · trade |
| event\_trade · - | — | [L19 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L19) High, Priestess, Jahnda, 100, instructed, donation, beads, coins, gold · trade |
| event\_trade · 21 | player:GetFactionValue(NPC) \>= 100 and T.O.L. 2020 #13306 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L22) defender, turning, life · question • QuestReward pool Spell: Inspire Fear #15126 \| Spell: Greater Healing #15015 \| Spell: Ward Summoned #15248 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 100 and Prayer Beads #13296 + gold 100 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Tyokan_Mekase.lua#L25) Use, charged, health, beads • QuestReward Prayer Beads #13296 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03958

**Umvera Dekash** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Umvera_Dekash.lua)

NPC candidates 2154

**Inputs** · hail / interested / offer / information

Source text matches [T03714](../../zones/qeynos2/t-qeynos2.md#t03714). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03959

**Vegalys Keldrane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Vegalys_Keldrane.lua)

NPC candidates 2051

**Inputs** · hail / responsible / plan / careless / outside help / unravel / complain / Earron Huntlan / alarm / concerned citizens / help / individual that unleashed this plague / still missing / investigator / serious / advance / interrogators / unleashed this plague

Source text matches [T03715](../../zones/qeynos2/t-qeynos2.md#t03715). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03960

**Whysia Flock** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Whysia_Flock.lua)

NPC candidates 2111

**Inputs** · hail / scroll strongbox / tyokan / recharge the Shining Star of Life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Whysia_Flock.lua#L3) \[scroll strongbox\] · Feel, Most, convenience, strongbox, browsing, clerics, evening · variable |
| event\_say · 4>5 | e.message:findi("scroll strongbox") → player:GetFaction(NPC) \> 5 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Whysia_Flock.lua#L6) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 4>7 | e.message:findi("scroll strongbox") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Whysia_Flock.lua#L8) \[Tyokan\] · 30, 40, Tyokan, 20s, Presently, strongboxes, numbered, valuable, clerics, scrolls |
| event\_say · 10 | e.message:findi("tyokan") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Whysia_Flock.lua#L11) Tyokan, Mekase, merchant, arrives, morning, usually, temple |
| event\_say · 12 | e.message:findi("recharge the Shining Star of Life") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Whysia_Flock.lua#L13) Shining, Star, Life, 20, interested, recharging, require, gold · trade, question |
| event\_trade · 21 | Shining Star of Light #6356 + gold 20 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Whysia_Flock.lua#L22) Prime, Healer, healthy, guide, power, keep, life • QuestReward Shining Star of Light #6356 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03961

**Zannsin Resdinet** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua)

NPC candidates 2085

**Inputs** · hail / zan / renux / hanns / prak / knargon / kane / crow / rujahn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 10 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L3) Hanns, Prak, Carson's, gotten, guards, word · question • signal Hanns\_Krieghor · 2074, 1 |
| event\_signal · 9 | e.signal == 1 and NPC.X == 163 and NPC.Y == 144 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L10) \[Renux / Hanns\] · Yeah, Knarg, Renux, She's, Hanns, whatever, wouldn't, tight, mess |
| event\_signal · 11 | e.signal == 2 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L12) \[Rujahn\] · Rujahn, Tahslek, bandits, leader, every, heard, month · question |
| event\_signal · 13 | e.signal == 3 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L14) \[Rujahn\] · Highpass, Rujahn, eliminate, best, i'll, send |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L20) \[Zan\] · Zannsin, Zan, call |
| event\_say · 21 | e.message:findi("zan") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L22) That's, bugging, call, quit, work |
| event\_say · 23 | e.message:findi("renux") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L24) \[Hanns\] · Hanns, Renux, probably, command, person, second, trusts |
| event\_say · 25 | e.message:findi("hanns") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L26) Hanns, Years, Ghil's, Circle, Unseen, Hands, Qeynos, Erudin, Highpass, Freeport, connections, opposition, currently, quickly |
| event\_say · 27 | e.message:findi("prak") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L28) Prak, Highpass, Carson, casino, helps, small, keep, owns |
| event\_say · 29 | e.message:findi("knargon") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L30) together, looking, proving, trouble, better |
| event\_say · 31 | e.message:findi("kane") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L32) \[Crow\] · Crow, Kane, everything, nosey |
| event\_say · 33 | e.message:findi("crow") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L34) \[Hanns\] · Crow, Hanns, upstairs, whatever, friends, really, close · question |
| event\_say · 35>36 | e.message:findi("rujahn") → player:GetFaction(NPC) \< 4 | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L37) Hmm, Maybe, Prak, Golden, Rooster, Highpass, organization, opportunity, valuable, perfect, letter · request, question · variable • SummonCursorItem Letter for Prak #18795 |
| event\_say · 35>39 | e.message:findi("rujahn") → otherwise | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L40) Circle, contributions, recognized, little, deeds, prove |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 100 and Message to Zannsin #18028 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Zannsin_Resdinet.lua#L49) Circle, Unseen, Hands, performance, members, pleased, trusted, reward · request, gratitude · variable • Faction Circle of Unseen Hands #223 125 • Faction Merchants of Qeynos #291 -18 • Faction Corrupt Qeynos Guards #230 18 • Faction Guards of Qeynos #262 -18 • Faction Kane Bayle #273 12 • QuestReward Black Leather Cloak #1048 · XP 0 · coin 0c 6s 3g 2p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03962

**Ziska Ironforge** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Ziska_Ironforge.lua)

NPC candidates 2069

**Inputs** · hail / Tayla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Ziska_Ironforge.lua#L3) Norrath, jewelers, welcome, finest, home · greeting |
| event\_say · 2>4 | e.message:findi("hail") → player:IsSelfFound() \>= 1 or player:IsSoloOnly() == 1 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Ziska_Ironforge.lua#L5) Esdia, Moeba, South, Qeynos, enchantments, enchanter, arrival, essence, awaits · directions, trade |
| event\_say · 7 | e.message:findi("Tayla") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeynos2/Ziska_Ironforge.lua#L8) nothing |


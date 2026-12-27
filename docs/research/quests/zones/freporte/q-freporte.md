# East Freeport · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[10183](#q01259) · [Beur Tenlah](#q01260) · [Biggle Limbokker](#q01261) · [Branis Noolright](#q01262) · [Bronto Thudfoot](#q01263) · [Brunar Rankin](#q01264) · [Brutol Rhaksen](#q01265) · [Efreeti Weapon Polisher](#q01266) · [Elisi Nasin](#q01267) · [Fabian](#q01268) · [Giz Dinree](#q01269) · [Gord Smith](#q01270) · [Gregor Nasin](#q01271) · [Gren Frikniller](#q01272) · [Grendig](#q01273) · [Groflah Steadirt](#q01274) · [Guard Bribbely](#q01275) · [Gunex Eklar](#q01276) · [Harkin Duskfoot](#q01277) · [Heneva Jexsped](#q01278) · [Henna Treghost](#q01279) · [Ikthar Fireheart](#q01280) · [Imxil Tbrow](#q01281) · [Innkeep Hunter](#q01282) · [Innkeep Nasumi](#q01283) · [Innkeep Paggie](#q01284) · [Innkeep Rastle](#q01285) · [Jenna Smith](#q01286) · [Jerra Renlock](#q01287) · [Jheron Felkis](#q01288) · [Jyle Windshot](#q01289) · [Kargek Redblade](#q01290) · [Konious Eranon](#q01291) · [Lenka Stoutheart](#q01292) · [Lozani](#q01293) · [Lunce Nasin](#q01294) · [Lyda Nasin](#q01295) · [Marv Orilis](#q01296) · [Nesin Tapper](#q01297) · [Nestral TGaza](#q01298) · [Netuk Phenzon](#q01299) · [Nexvok Thirod](#q01300) · [Olunea Miltin](#q01301) · [Opal Darkbriar](#q01302) · [Orc Centurion](#q01258) · [Palana Willin](#q01303) · [Palatos Kynarn](#q01304) · [Pietro Zarn](#q01305) · [player](#q01331) · [Plnorrick Spinecracker](#q01306) · [Quan Nektogo](#q01307) · [Raltur Caliskon](#q01308) · [Rigg Nostra](#q01309) · [Rolfic Gohar](#q01310) · [Saxarivza Zexus](#q01311) · [Sir Artanis](#q01312) · [Sir Edwin Motte](#q01313) · [SirensBane](#q01314) · [Soulbinder Grunson](#q01315) · [Stormbreaker](#q01316) · [Talym Shoontar](#q01317) · [Tlin Bowfright](#q01318) · [Tohsan Hallard](#q01319) · [Tovan Tenlah](#q01320) · [Trolon Lightleer](#q01321) · [Tykar Renlin](#q01322) · [Venox Tarkog](#q01323) · [Verona Rankin](#q01324) · [Vesagar Nekio](#q01325) · [water lily](#q01332) · [Wenden Blackhammer](#q01326) · [Winda Lylil](#q01327) · [Xelha Nevagon](#q01328) · [Zenita DRin](#q01329) · [Zhem Xecia](#q01330)

## Q01259

**10183** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/10183.lua)

Source text matches [T01074](../../zones/freporte/t-freporte.md#t01074). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01260

**Beur Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Beur_Tenlah.lua)

NPC candidates 10106

**Inputs** · hail / dwarven ale

Source text matches [T01075](../../zones/freporte/t-freporte.md#t01075). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01261

**Biggle Limbokker** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Biggle_Limbokker.lua)

NPC candidates 10160

**Inputs** · hail

Source text matches [T01076](../../zones/freporte/t-freporte.md#t01076). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01262

**Branis Noolright** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Branis_Noolright.lua)

NPC candidates 10158

**Inputs** · hail

Source text matches [T01077](../../zones/freporte/t-freporte.md#t01077). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01263

**Bronto Thudfoot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Bronto_Thudfoot.lua)

NPC candidates 10135

**Inputs** · hail / blue beast / Lenka / Guk / rogue / silhouette

Source text matches [T01078](../../zones/freporte/t-freporte.md#t01078). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01264

**Brunar Rankin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brunar_Rankin.lua)

NPC candidates 10173

**Inputs** · hail / steal / Gregor / fishing

Source text matches [T01079](../../zones/freporte/t-freporte.md#t01079). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01265

**Brutol Rhaksen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua)

NPC candidates 10118

**Inputs** · hail / serve / next orders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua#L4) \[serve\] · Brutol, Rhaksen, Commmander, Dismal, Rage, warriors, really, serve, down, puny · greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua#L6) \[next orders\] · Dismal, Rage, Rolfic, Gohar, outfitted, properly, amongst, enemies, protect · request • SummonCursorItem Note to Rolfic Gohar #19843 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("next orders") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua#L9) Ready, Beneath, West, Freeport, North, Knights, Truth, Sentries, Passion, Militia, Dismal, Rage, Tarsa, Yovar · request, directions, question · variable |
| event\_say · 11>12 | otherwise → e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua#L13) Brutol, Rhaksen, Commmander, Dismal, Rage, warriors, really, serve, down, puny · greeting |
| event\_trade · 22 | A tattered note #18857 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua#L23) Hahaha, valuable, little, prove, hope • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Faded Crimson Tunic\* #13561 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 28 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Tarsa Yovar's Head #19932 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua#L29) Giant, Rattlesnake, Skin, Dismal, Rage, Battle, Axe, Innoruuk, sharpened, yourself, proven, teach, wield · request • QuestReward Dull Dismal Battleaxe #19921 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 31 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharpened Dismal Battleaxe #19926 + Giant Rattlesnake Skin #19852 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Brutol_Rhaksen.lua#L32) Innoruuk, absolute, question, vanquish, proven, faith · request · variable • QuestReward Dismal Rage Battle Axe #19938 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01266

**Efreeti Weapon Polisher** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua)

NPC candidates 71657

**Inputs** · hail / equipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L3) \[equipment\] · Efreeti, Master, Dojorn, entrusted, equipment, polishing, acquired, polisher |
| event\_say · 4 | e.message:findi("equipment") | [L5 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L5) Sky, Efreeti, War, Horn, Standard, Ring, Spear, adjustments, tradesmith, disciple, polished, reverse · request |
| event\_trade · 13 | Efreeti War Spear #20831 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L14) Excellent, Sharpened, Efreeti, Spear, accept, return · request • QuestReward Sharpened Efreeti Spear #30774 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 16 | Golden Efreeti Ring #20763 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L17) Excellent, Golden, Efreeti, Band, accept, return · request • QuestReward Golden Efreeti Band #30771 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Efreeti War Horn #20830 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L20) Excellent, Polished, Efreeti, Horn, accept, return · request • QuestReward Polished Efreeti Horn #30773 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Efreeti Standard #20817 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L23) Excellent, Sharpened, Efreeti, Standard, accept, return · request • QuestReward Sharpened Efreeti Standard #30772 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26 | Sharpened Efreeti Spear #30774 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L27) Excellent, Efreeti, War, Spear, accept, return · request • QuestReward Efreeti War Spear #20831 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Golden Efreeti Band #30771 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L30) Excellent, Golden, Efreeti, Ring, accept, return · request • QuestReward Golden Efreeti Ring #20763 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Polished Efreeti Horn #30773 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L33) Excellent, Efreeti, War, Horn, accept, return · request • QuestReward Efreeti War Horn #20830 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Sharpened Efreeti Standard #30772 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Efreeti_Weapon_Polisher.lua#L36) Excellent, Efreeti, Standard, accept, return · request • QuestReward Efreeti Standard #20817 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01267

**Elisi Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Elisi_Nasin.lua)

NPC candidates 10108

**Inputs** · hail / operation

Source text matches [T01081](../../zones/freporte/t-freporte.md#t01081). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01268

**Fabian** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Fabian.lua)

NPC candidates 10114

**Inputs** · hail

Source text matches [T01082](../../zones/freporte/t-freporte.md#t01082). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01269

**Giz Dinree** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Giz_Dinree.lua)

NPC candidates 10177

**Inputs** · hail / sent by tani

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Giz_Dinree.lua#L3) Excuse, alone, hopes, came |
| event\_say · 4>5 | e.message:findi("sent by tani") → player:GetFaction(NPC) \<= 4 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Giz_Dinree.lua#L6) You're, Seafarer's, Roost, Lyda's, Tani, Neriak, daughter, hunting, mission, return, alive · request, hunt, question |
| event\_say · 4>7 | e.message:findi("sent by tani") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Giz_Dinree.lua#L8) Ebon, Mask, Master, Hekzin, business, nothing, things, upset, done |
| event\_say · 4>9 | e.message:findi("sent by tani") → otherwise | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Giz_Dinree.lua#L10) Ebon, Mask, approach, member, quite, smart, bold · standing |
| event\_trade · 17 | A Sealed Letter #18844 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Giz_Dinree.lua#L18) attempted, overboard, careful, problem, harbor · warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01270

**Gord Smith** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gord_Smith.lua)

NPC candidates 10048

**Inputs** · hail / buckler / weapon

Source text matches [T01084](../../zones/freporte/t-freporte.md#t01084). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01271

**Gregor Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gregor_Nasin.lua)

NPC candidates 10171

**Inputs** · hail / exotic drinks / barkeep's compendium / exotic ingredients / kiola nut / erud's Tonic / honey jum / koalindl fish / clurg / Brunar

Source text matches [T01085](../../zones/freporte/t-freporte.md#t01085). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01272

**Gren Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gren_Frikniller.lua)

NPC candidates 10122

**Inputs** · hail / sister \| falia / rivervale / elisi

Source text matches [T01086](../../zones/freporte/t-freporte.md#t01086). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01273

**Grendig** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Grendig.lua)

NPC candidates 10127

**Inputs** · hail

Source text matches [T01087](../../zones/freporte/t-freporte.md#t01087). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01274

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Groflah_Steadirt.lua)

NPC candidates 10195

**Inputs** · hail / celebration / ariska / pietro zarn / tumpy tonics

Source text matches [T01088](../../zones/freporte/t-freporte.md#t01088). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01275

**Guard Bribbely** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Guard_Bribbely.lua)

**Inputs** · nadox

Source text matches [T01090](../../zones/freporte/t-freporte.md#t01090). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01276

**Gunex Eklar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gunex_Eklar.lua)

NPC candidates 10099

**Inputs** · hail / follow the path of rage / important task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gunex_Eklar.lua#L4) \[follow the path of rage\] · Begone, Shadowknight, Dismal, Rage, instruction, leaders, follow, teach, busy · directions, standing |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("follow the path of rage") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gunex_Eklar.lua#L6) \[important task\] · Dismal, Rage, Shadowknights, Clerics, Dark, Arts, Necromancers, Warriors, Quan, Nektogo, Freeport, construction, aggressions, colleagues · request • SummonCursorItem Note to Quan Nektogo #19845 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("important task") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gunex_Eklar.lua#L9) Sentries, Passion, Raenna, Griff, Knights, Truth, Freeport, Militia, Mar, Seek, sympathizers, incompetent, individual, attention · hunt, directions |
| event\_say · 11>12 | otherwise → e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gunex_Eklar.lua#L13) Begone, Shadowknight, Dismal, Rage, instruction, leaders, follow, teach, busy · directions, standing |
| event\_trade · 21 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Raenna Griff's Head #19934 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Gunex_Eklar.lua#L22) Militia, Dull, Dismal, Long, Sword, Sharpened, Giant, Rattlesnake, Skin, Quan, Nektogo, accomplished, preparations, sharpening · request • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Dull Dismal Long Sword #19923 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01277

**Harkin Duskfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Harkin_Duskfoot.lua)

NPC candidates 10107

**Inputs** · hail / message

Source text matches [T01111](../../zones/freporte/t-freporte.md#t01111). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01278

**Heneva Jexsped** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Heneva_Jexsped.lua)

NPC candidates 10121

**Inputs** · hail

Source text matches [T01112](../../zones/freporte/t-freporte.md#t01112). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01279

**Henna Treghost** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Henna_Treghost.lua)

NPC candidates 10172

Source text matches [T01113](../../zones/freporte/t-freporte.md#t01113). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01280

**Ikthar Fireheart** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Ikthar_Fireheart.lua)

NPC candidates 10081

**Inputs** · hail / necessary ore / techniques of crafting field plate / folded sheet

Source text matches [T01114](../../zones/freporte/t-freporte.md#t01114). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01281

**Imxil Tbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Imxil_Tbrow.lua)

NPC candidates 10012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Imxil_Tbrow.lua#L5) includes, anyone, desire, speak |
| event\_signal · 23 | e.signal == 1 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Imxil_Tbrow.lua#L28) Teir, Dal, teir'dal, conquer, easier, ahead, fools • signal Plnorrick\_Spinecracker · 10163, 10 |
| event\_signal · 30 | e.signal == 2 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Imxil_Tbrow.lua#L31) housebroken, halfwit, ogres, pets |
| event\_signal · 33 | e.signal == 4 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Imxil_Tbrow.lua#L34) Teir, Dal, reckoned, teir'dal, cower, force, true |
| event\_signal · 36 | e.signal == 5 | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Imxil_Tbrow.lua#L37) Teir, Dal, teir'dal, circles, greater, magic |
| event\_signal · 39 | e.signal == 7 | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Imxil_Tbrow.lua#L40) Sir, Lucan, Lere, Teir, Dal, teir'dal, destiny, d'lere, glory, seek · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01282

**Innkeep Hunter** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Innkeep_Hunter.lua)

NPC candidates 10059

Source text matches [T01116](../../zones/freporte/t-freporte.md#t01116). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01283

**Innkeep Nasumi** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Innkeep_Nasumi.lua)

NPC candidates 10058

Source text matches [T01117](../../zones/freporte/t-freporte.md#t01117). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01284

**Innkeep Paggie** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Innkeep_Paggie.lua)

NPC candidates 10042

**Inputs** · hail

Source text matches [T01118](../../zones/freporte/t-freporte.md#t01118). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01285

**Innkeep Rastle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Innkeep_Rastle.lua)

NPC candidates 10043

**Inputs** · hail

Source text matches [T01119](../../zones/freporte/t-freporte.md#t01119). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01286

**Jenna Smith** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Jenna_Smith.lua)

NPC candidates 10046

**Inputs** · hail / armor / method / infused ring / strange temper

Source text matches [T01120](../../zones/freporte/t-freporte.md#t01120). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01287

**Jerra Renlock** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Jerra_Renlock.lua)

NPC candidates 10126

**Inputs** · hail / dismal priest boots / dismal priest bracer / dismal priest breastplate / dismal priest gauntlets / dismal priest greaves / dismal priest helm / dismal priest vambraces

Source text matches [T01121](../../zones/freporte/t-freporte.md#t01121). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01288

**Jheron Felkis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Jheron_Felkis.lua)

NPC candidates 10130

**Inputs** · hail / shipment of book

Source text matches [T01122](../../zones/freporte/t-freporte.md#t01122). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01289

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Jyle_Windshot.lua)

NPC candidates 10175

**Inputs** · hail / treant wood

Source text matches [T01123](../../zones/freporte/t-freporte.md#t01123). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01290

**Kargek Redblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Kargek_Redblade.lua)

NPC candidates 10117

**Inputs** · hail / wenden / scabbard / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Kargek_Redblade.lua#L3) Kargek, Wenden, extremely, scabbard, strapped, speaks, drawn · greeting, question |
| event\_say · 4 | e.message:findi("wenden") | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Kargek_Redblade.lua#L5) Wenden, probably, question, standing, answers, partner |
| event\_say · 6 | e.message:findi("scabbard") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Kargek_Redblade.lua#L7) \[favor\] · heirloom, behind, family, little, favor |
| event\_say · 8 | e.message:findi("favor") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Kargek_Redblade.lua#L9) Feerrott, Oknoggin, Stonesmacker, appreciate, associate, somewhere, wandering, deliver · request, gratitude • SummonCursorItem Wax Sealed Note #20673 |
| event\_trade · 17 | player.Level \>= 46 and Tenals note to Kargek #20684 + Spiroc Wingblade #20679 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Kargek_Redblade.lua#L18) Kargek, Place, Gartrog, Seems, Antonica, Wayfarer's, Brotherhood, discovered, addresses, discovery, scattered, dungeons · gratitude, standing, question • QuestReward Red Scabbard #17859 · XP 1000000 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Tiny Lute #20674 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Kargek_Redblade.lua#L21) Tenal, delivering, associate, scabbard, brother, history · request, directions, gratitude • QuestReward Redblades Legacy #18083 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01291

**Konious Eranon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Konious_Eranon.lua)

NPC candidates 10120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Konious_Eranon.lua#L3) Konious, Eranon, Master, Enchanter, Innoruuk, Nexvok, all-powerful, assistant, follower, devoted, mighty · greeting |
| event\_trade · 12 | A tattered note #18856 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Konious_Eranon.lua#L13) Nex, volunteer, another, friend, sucker, let's • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Blood Spotted Robe\* #13566 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01292

**Lenka Stoutheart** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Lenka_Stoutheart.lua)

NPC candidates 10136

**Inputs** · hail / toala sent me / beast / kunark run / Firiona Vie / journal strongbox / Bronto

Source text matches [T01126](../../zones/freporte/t-freporte.md#t01126). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01293

**Lozani** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Lozani.lua)

NPC candidates 10156

**Inputs** · hail / orc oracles / oracle scroll / apprentice cantrips

Source text matches [T01127](../../zones/freporte/t-freporte.md#t01127). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01294

**Lunce Nasin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Lunce_Nasin.lua)

NPC candidates 10011

**Inputs** · hail

Source text matches [T01128](../../zones/freporte/t-freporte.md#t01128). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01295

**Lyda Nasin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Lyda_Nasin.lua)

NPC candidates 10193

**Inputs** · hail / ship.\* docking

Source text matches [T01129](../../zones/freporte/t-freporte.md#t01129). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01296

**Marv Orilis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua)

NPC candidates 10124

**Inputs** · hail / recently joined / protective clothing / rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe / staff of dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L4) \[recently joined\] · Dismal, Rage, necromancers, enchanters, magicians, recently, sorcerer · question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("recently joined") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L6) \[protective clothing / Staff of Dismal Rage\] · Dismal, Rage, Under, Opal, Darkbriar, Innoruuk, Prince, Hate, Staff, practitioner, protective, obtaining, outfitted, sorcerers · request, greeting |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("protective clothing") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L8) \[rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe\] · Curing, Kit, pantaloons, depending, materials, wristband, clothing · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rage sorcerer cap") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L11) \[silk thread\] · Rage, Sorcerer, Cap, Curing, Kit, Tattered, Pattern, components, hatchling, necessary, combine, monster • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rage sorcerer wristband") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L14) \[silk thread\] · Rage, Sorcerer, Wristband, Curing, Kit, Tattered, Pattern, rattlesnake, components, hatchling, necessary, combine • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rage sorcerer gloves") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L17) \[silk thread\] · Rage, Sorcerer, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, spiderling, hatchling, necessary, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rage sorcerer boots") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L20) \[silk thread\] · Rage, Sorcerer, Boots, Curing, Kit, Tattered, Boot, Pattern, components, hatchling, necessary, combine, monster • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rage sorcerer sleeves") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L23) \[silk thread\] · Rage, Sorcerer, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, monster, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rage sorcerer pantaloons") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L26) \[silk thread\] · Rage, Sorcerer, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, monster, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rage sorcerer robe") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L29) \[silk thread\] · Rage, Sorcerer, Robe, Curing, Kit, Tattered, Pattern, components, necessary, tarantula, combine, monster • SummonCursorItem Tattered Robe Pattern #11395 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("staff of dismal rage") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L32) Dismal, Rage, Freeport, Lately, Arcane, Scientists, Yovik, Splegle, Opal, Darkbriar, inquisitive, completed, destroyed, questions · request, directions |
| event\_trade · 40 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Yovik Splegle's Head #19935 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Marv_Orilis.lua#L41) Poor, Yovik, Splegle, Haha, Excellent, Quickly, Rough, Hewn, Dismal, Staff, Rage, rattlesnake, construct, scarab · request · variable • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Rough Hewn Dismal Staff #19924 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 46 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Rough Hewn Dismal Staff #19924 + Giant Rattlesnake Skin #19852 + Giant Leaf Scarab Eye #19936 | Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Staff of Dismal Rage #19941 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01297

**Nesin Tapper** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Nesin_Tapper.lua)

NPC candidates 10051

**Inputs** · hail

Source text matches [T01131](../../zones/freporte/t-freporte.md#t01131). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01298

**Nestral TGaza** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Nestral_TGaza.lua)

NPC candidates 10105

**Inputs** · hail / help / janam and rebby / stanos / highpass

Source text matches [T01132](../../zones/freporte/t-freporte.md#t01132). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01299

**Netuk Phenzon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Netuk_Phenzon.lua)

NPC candidates 10101

**Inputs** · hail / mission

Source text matches [T01133](../../zones/freporte/t-freporte.md#t01133). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01300

**Nexvok Thirod** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Nexvok_Thirod.lua)

NPC candidates 10119

**Inputs** · hail

Source text matches [T01134](../../zones/freporte/t-freporte.md#t01134). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01301

**Olunea Miltin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Olunea_Miltin.lua)

NPC candidates 10016

**Inputs** · hail / fish

Source text matches [T01135](../../zones/freporte/t-freporte.md#t01135). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01302

**Opal Darkbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Opal_Darkbriar.lua)

NPC candidates 10094

**Inputs** · hail

Source text matches [T01136](../../zones/freporte/t-freporte.md#t01136). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01258

**Orc Centurion** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/10000.lua)

NPC candidates 10000

Source text matches [T01073](../../zones/freporte/t-freporte.md#t01073). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01303

**Palana Willin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Palana_Willin.lua)

NPC candidates 10165

**Inputs** · hail

Source text matches [T01137](../../zones/freporte/t-freporte.md#t01137). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01304

**Palatos Kynarn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Palatos_Kynarn.lua)

NPC candidates 10112

**Inputs** · hail / captain / danaria sent me / portrait

Source text matches [T01138](../../zones/freporte/t-freporte.md#t01138). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01305

**Pietro Zarn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Pietro_Zarn.lua)

NPC candidates 10102

**Inputs** · hail

Source text matches [T01139](../../zones/freporte/t-freporte.md#t01139). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01331

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/player.lua)

Source text matches [T01165](../../zones/freporte/t-freporte.md#t01165). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01306

**Plnorrick Spinecracker** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Plnorrick_Spinecracker.lua)

NPC candidates 10163

**Inputs** · hail

Source text matches [T01140](../../zones/freporte/t-freporte.md#t01140). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01307

**Quan Nektogo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua)

NPC candidates 10125

**Inputs** · hail / forge / dismal knight boots / dismal knight bracer / dismal knight breastplate / dismal knight gauntlets / dismal knight greaves / dismal knight helm / dismal knight vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L4) Sorry, Freeport, Militia, Coalition, Tradefolk, imposed, nothing, friend, moment, heavy · trade |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("forge") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L6) Freeport, Inside, buildings, weapons, armor, sold · directions |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal knight boots") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L8) \[forge\] · Dismal, Knight, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Cat, Pelts, Large, Leaf • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal knight bracer") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L11) \[forge\] · Dismal, Knight, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Leaf, Scarab, Sternite • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal knight breastplate") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L14) \[forge\] · Dismal, Knight, Breastplate, Water, Flask, Crude, Mold, Iron, Medium, Quality, Cat, Pelt, Giant, Leaf • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal knight gauntlets") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L17) \[forge\] · Dismal, Knight, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Cat, Pelt, Leaf, Scarab • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal knight greaves") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L20) \[forge\] · Dismal, Knight, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Cat, Pelts, Large, Leaf • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal knight helm") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L23) \[forge\] · Dismal, Knight, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Large, Leaf, Scarab • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal knight vambraces") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L26) \[forge\] · Dismal, Knight, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Cat, Pelt, Large • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_trade · 35 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharpened Dismal Long Sword #19928 + Giant Rattlesnake Skin #19852 | [L36 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L36) rattlesnake, substance, fashions, polishes, enemies • QuestReward Dismal Rage Long Sword #19940 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 38 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Note to Quan Nektogo #19845 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Quan_Nektogo.lua#L39) \[dismal knight helm / dismal knight bracer / dismal knight gauntlets / dismal knight boots / dismal knight vambraces / dismal knight greaves / dismal knight breastplate\] · Sorry, Gunex, You'll, Mail, Assembly, Kit, breastplate, associate, construct, gauntlets, materials • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01308

**Raltur Caliskon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Raltur_Caliskon.lua)

NPC candidates 10100

**Inputs** · hail / serve innoruuk / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Raltur_Caliskon.lua#L3) \[serve Innoruuk\] · Innoruuk, Soon, Dismal, Rage, Freeport, numbers, rampant, streets, welcome, within · greeting · variable |
| event\_say · 4 | e.message:findi("serve innoruuk") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Raltur_Caliskon.lua#L5) \[from the Shrine of Innoruuk\] · Wise, Dismal, Rage, Teir, Dal, Ours, Freeport, Militia, Sir, Lucan, Shrine, Innoruuk, Little, incompetence · request, directions, standing |
| event\_say · 6 | e.message:findi("mission") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Raltur_Caliskon.lua#L7) \[Bayle List\] · Antonius, Bayle, Visiting, Lady, Shae, Qeynos, List, information, returning, alliance, certain, clearly · request, directions |
| event\_trade · 14 | A Note #18816 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Raltur_Caliskon.lua#L15) \[mission\] · Antonius, Bayle, Knights, Truth, Dismal, Rage, Sir, Lucan, Lere, Innoruuk, infiltrators, shadowknight, alliance, pathetic • Faction Dismal Rage #271 20 • Faction Knights of Truth #281 -3 • Faction Opal Darkbriar #296 4 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Bayle List III #18810 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Raltur_Caliskon.lua#L21) Bayle, List, Rathmana, Allin, South, First, Venox, Tarkog, remaining, collect, deserts, mission, useless · request, directions • QuestReward Bayle List III #18810 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01309

**Rigg Nostra** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rigg_Nostra.lua)

NPC candidates 10128

**Inputs** · crate of pick head / bundle of hardwood shaft

Source text matches [T01143](../../zones/freporte/t-freporte.md#t01143). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01310

**Rolfic Gohar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua)

NPC candidates 10184

**Inputs** · hail / forge / dismal warrior breastplate / dismal warrior helm / dismal warrior bracer / dismal warrior gauntlet / dismal warrior boot / dismal warrior vambrace / dismal warrior greave

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L4) struggling, merchant, purchase, trinkets, amongst · question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("forge") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L6) freeport, forges · directions |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal warrior breastplate") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L8) \[forge\] · Dismal, Warrior, Breastplate, Water, Flask, Crude, Mold, Iron, Coyote, Pelt, Dune, Tarantula, Thorax, Abdomen • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal warrior helm") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L11) \[forge\] · Dismal, Warrior, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Desert, Tarantula, Eyes • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal warrior bracer") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L14) \[forge\] · Dismal, Warrior, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal warrior gauntlet") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L17) \[forge\] · Dismal, Warrior, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal warrior boot") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L20) \[forge\] · Dismal, Warrior, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Coyote, Pelts, Dune • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal warrior vambrace") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L23) \[forge\] · Dismal, Warrior, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Coyote, Pelt, Desert • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dismal warrior greave") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L26) \[forge\] · Dismal, Warrior, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Coyote, Pelts, Desert, Tarantula • SummonCursorItem Crude Greaves Mold #19636 |
| event\_trade · 35 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Note to Rolfic Gohar #19843 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Rolfic_Gohar.lua#L36) \[dismal warrior helm / dismal warrior bracer / dismal warrior gauntlets / dismal warrior boots / dismal warrior vambraces / dismal warrior greaves / dismal warrior breastplate\] · Mail, Assembly, Kit, construction, breastplate, affordable, construct, endeavors • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01311

**Saxarivza Zexus** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Saxarivza_Zexus.lua)

NPC candidates 10185

**Inputs** · hail / devoted to innoruuk

Source text matches [T01145](../../zones/freporte/t-freporte.md#t01145). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01312

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Sir_Artanis.lua)

**Inputs** · befallen

Source text matches [T01146](../../zones/freporte/t-freporte.md#t01146). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01313

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Sir_Edwin_Motte.lua)

NPC candidates 10199

**Inputs** · hail

Source text matches [T01147](../../zones/freporte/t-freporte.md#t01147). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01314

**SirensBane** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/SirensBane.lua)

NPC candidates 771

Source text matches [T01148](../../zones/freporte/t-freporte.md#t01148). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01315

**Soulbinder Grunson** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Soulbinder_Grunson.lua)

NPC candidates 10191

**Inputs** · Hail / bind my soul

Source text matches [T01149](../../zones/freporte/t-freporte.md#t01149). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01316

**Stormbreaker** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Stormbreaker.lua)

NPC candidates 770

Source text matches [T01150](../../zones/freporte/t-freporte.md#t01150). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01317

**Talym Shoontar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Talym_Shoontar.lua)

NPC candidates 10182

**Inputs** · hail / hager / poach / collect / no

Source text matches [T01151](../../zones/freporte/t-freporte.md#t01151). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01318

**Tlin Bowfright** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tlin_Bowfright.lua)

NPC candidates 10186

**Inputs** · hail

Source text matches [T01152](../../zones/freporte/t-freporte.md#t01152). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01319

**Tohsan Hallard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tohsan_Hallard.lua)

NPC candidates 10053

**Inputs** · hail / special offer

Source text matches [T01153](../../zones/freporte/t-freporte.md#t01153). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01320

**Tovan Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tovan_Tenlah.lua)

NPC candidates 10154

**Inputs** · hail / gear / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tovan_Tenlah.lua#L4) \[gear / line of work\] · Nestrals, employees, necessary, outfitted, suppose, people · question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gear") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tovan_Tenlah.lua#L6) \[next task\] · Verona, Rankin, outfitted, clothing, tailored, traders, inform · request • SummonCursorItem Note to Verona Rankin #19846 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("next task") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tovan_Tenlah.lua#L9) Ready, Outside, Freeports, South, Rigg, Nostra, Coalition, Tradefolk, Freeport, Militia, instructions, intermediary, associates, carefully · request, directions, question • SummonCursorItem Bent Playing Card #19917 |
| event\_trade · 18 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Rough Blue Gem #19918 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tovan_Tenlah.lua#L19) Sharpen, Verona, Rankin, rattlesnake, dagger, skin • Faction Coalition of Tradefolk Underground #336 5 • Faction Coalition of Tradefolk #229 5 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward Faceted Blue Gem #19919 + Dull Coalition Dirk #19920 · exp 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01321

**Trolon Lightleer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Trolon_Lightleer.lua)

NPC candidates 10141

**Inputs** · hail

Source text matches [T01155](../../zones/freporte/t-freporte.md#t01155). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01322

**Tykar Renlin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Tykar_Renlin.lua)

NPC candidates 10157

**Inputs** · hail / lucan / zimel

Source text matches [T01156](../../zones/freporte/t-freporte.md#t01156). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01323

**Venox Tarkog** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Venox_Tarkog.lua)

NPC candidates 10098

**Inputs** · hail / innoruuk / bayle list

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Venox_Tarkog.lua#L4) \[Innoruuk\] · Dismal, Rage, Innoruuk, disposal, priests, release, welcome, shrine · greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("innoruuk") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Venox_Tarkog.lua#L6) Prince, Hate, Innoruuk, Pietro, Zarn, Dismal, Rage, understand, beliefs, someone, better, create |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bayle list") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Venox_Tarkog.lua#L8) \[Pietro Zarn\] · Pietro, Zarn, Bayle, List, Alone, Together, Antonius, Lady, Shae, Captain, Linarius, Grafe, Qeynos, Guards · request, directions |
| event\_say · 10>11 | otherwise → e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Venox_Tarkog.lua#L12) Dismal, Rage, Innoruuk, disposal, priests, release, welcome, shrine · greeting |
| event\_trade · 19 | A tattered note #18744 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Venox_Tarkog.lua#L20) Dismal, Rage, Put, Prince, Hate, Innoruuk, Destroy, introduce, follower, together, belongs, oppose · hunt, directions • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • QuestReward Faded Crimson Tunic\* #13561 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01324

**Verona Rankin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Verona_Rankin.lua)

NPC candidates 10129

**Inputs** · hail / boot / bracer / cap / glove / legging / sleeve / tunic / silk thread

Source text matches [T01158](../../zones/freporte/t-freporte.md#t01158). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01325

**Vesagar Nekio** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Vesagar_Nekio.lua)

NPC candidates 10097

**Inputs** · hail / cure poison / cure disease / require healing / cure poison \| cure disease \| require healing

Source text matches [T01159](../../zones/freporte/t-freporte.md#t01159). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01332

**water lily** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/water_lily.lua)

NPC candidates 10188

Source text matches [T01166](../../zones/freporte/t-freporte.md#t01166). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01326

**Wenden Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Wenden_Blackhammer.lua)

NPC candidates 10116

**Inputs** · hail / severely damaged dragon head / unjeweled dragon head / hilt / repaired / golem / rejesiam

Source text matches [T01160](../../zones/freporte/t-freporte.md#t01160). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01327

**Winda Lylil** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Winda_Lylil.lua)

NPC candidates 10062

Source text matches [T01161](../../zones/freporte/t-freporte.md#t01161). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01328

**Xelha Nevagon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua)

NPC candidates 10093

**Inputs** · hail / assist the great xelha

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L4) \[assist the great Xelha\] · Xelha, Nevagon, necromancer, apprentice, recruit, waiting, assist · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("assist the great xelha") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L10) Fantastic, Stick, Fetch, Xelha, Begone, components, spiderling, following, collect, quickly · request, standing, question |
| event\_say · 8>11 | e.message:findi("assist the great xelha") → player:GetFaction(NPC) == 5 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L12) dedication, discuss, matters, cause, prove |
| event\_say · 8>13 | e.message:findi("assist the great xelha") → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L21 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L21) beetles, reward, flame, pairs, eyes · gratitude, question |
| event\_trade · - | — | [L22 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L22) Aren't, Despite, spiderling, obviously, wonderful, cowardly, managed · hunt, question |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 0 and Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L25) Let's, Xelha, Xelha's, Sparkler, cyclops, neither, serving, really, reward · request, gratitude, standing • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Xelha's Sparkler #12247 · XP 2500 · coin math.random(9)c math.random(7)s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 0 and Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L32) Bah, Innoruuk, knowledge, summoning, complete, current, mixture · gratitude • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward pool Spell: Cavorting Bones #15338 \| Spell: Reclaim Energy #15331 · XP 2500 · coin math.random(9)c math.random(7)s 0g 0p |
| event\_trade · 38 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L39) Excellent, Innoruuk, Continue, favorably, service, caused, helper, little • Faction Dismal Rage #271 5 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 1 • QuestReward none · XP 2500 · coin math.random(9)c 0s 0g 0p |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 500 and Cyclops Eye #13927 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Xelha_Nevagon.lua#L47) Dismal, Rage, Innoruuk, appreciative, surrounds, believed, gettingg, journeys · request • Faction Dismal Rage #271 25 • Faction Knights of Truth #281 -3 • Faction Opal Darkbriar #296 5 • QuestReward pool Spell: Gate #15036 \| Spell: Leering Corpse #15491 · XP 500 · coin 0c 0s math.random(9)g math.random(7)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01329

**Zenita DRin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Zenita_DRin.lua)

NPC candidates 10153

**Inputs** · hail / lens / play a game of chance / fight

Source text matches [T01163](../../zones/freporte/t-freporte.md#t01163). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01330

**Zhem Xecia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Zhem_Xecia.lua)

NPC candidates 10095

**Inputs** · hail / serve the dismal rage / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Zhem_Xecia.lua#L4) \[serve the Dismal Rage\] · Dismal, Rage, meaningless, clerics, looking, suggest, banter · directions, question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve the dismal rage") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Zhem_Xecia.lua#L6) \[further instruction\] · Dismal, Rage, Norrath, Jerra, Renlock, instruction, creatures, obtaining, outfitted, familiar · request • SummonCursorItem Note to Jerra Renlock #19844 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Zhem_Xecia.lua#L9) Dismal, Rage, Sentries, Passion, Ulia, Yovar, Freeport, Seek, attempting, arrogance, insidious, believed, citizens · request, directions, warning, question |
| event\_say · 11>12 | otherwise → e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Zhem_Xecia.lua#L13) maggot · question |
| event\_trade · 21 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Ulia Yovar's Head #19933 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freporte/Zhem_Xecia.lua#L22) Rough, Dismal, Flail, Refined, Giant, Rattlesnake, Skin, Jerra, Renlock, sharpening, unfamiliar, finishing, attempts, mission · request • Faction Dismal Rage #271 10 • Faction Knights of Truth #281 -1 • Faction Opal Darkbriar #296 2 • QuestReward Rough Dismal Flail #19922 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


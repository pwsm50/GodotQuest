# Butcherblock Mountains · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dwarven bandit](#q00454) · [a greedy beggar](#q00455) · [a lesser spirit](#q00456) · [an aqua goblin](#q00457) · [an aqua goblin shaman](#q00458) · [an aqua goblin wizard](#q00459) · [Dapper Blackhammer](#q00428) · [Dru Razbind](#q00429) · [Durkis Battlemore](#q00430) · [Glisse Bluesea](#q00431) · [Glorin Binfurr](#q00432) · [Glubbsink](#q00433) · [Guard Gonin](#q00434) · [Guard Haldin](#q00435) · [Guard Kizzburr](#q00436) · [Guard Kyte](#q00437) · [Kancompan](#q00438) · [Kandin Firepot](#q00439) · [Kanthuk Ogrebane](#q00427) · [Lorisyn Oakwynd](#q00440) · [Margyl Darklin](#q00441) · [orc centurion](#q00460) · [orc pawn](#q00461) · [orc runner](#q00462) · [Peg Leg](#q00442) · [player](#q00463) · [Qued](#q00443) · [Shuttle I](#q00444) · [Shuttle II](#q00445) · [Shuttle III](#q00446) · [Shuttle IV](#q00447) · [Siltria Marwind](#q00448) · [SirensBane](#q00449) · [Stormbreaker](#q00450) · [Translocator Gethia](#q00451) · [Vedico Windwisper](#q00452) · [Walnan](#q00453)

## Q00454

**a dwarven bandit** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/a_dwarven_bandit.lua)

NPC candidates 68011

Source text matches [T00327](../../zones/butcher/t-butcher.md#t00327). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00455

**a greedy beggar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/a_greedy_beggar.lua)

NPC candidates 68006

**Inputs** · hail

Source text matches [T00328](../../zones/butcher/t-butcher.md#t00328). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00456

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/a_lesser_spirit.lua)

NPC candidates 68251, 69149, 50306, 78211

**Inputs** · hail / yes / threatened my life / what are you \| who are you / know more

Source text matches [T00329](../../zones/butcher/t-butcher.md#t00329). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00457

**an aqua goblin** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/an_aqua_goblin.lua)

NPC candidates 68140

Source text matches [T00330](../../zones/butcher/t-butcher.md#t00330). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00458

**an aqua goblin shaman** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/an_aqua_goblin_shaman.lua)

NPC candidates 68338

Source text matches [T00331](../../zones/butcher/t-butcher.md#t00331). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00459

**an aqua goblin wizard** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/an_aqua_goblin_wizard.lua)

NPC candidates 68009

Source text matches [T00332](../../zones/butcher/t-butcher.md#t00332). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00428

**Dapper Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dapper_Blackhammer.lua)

NPC candidates 68089

**Inputs** · hail / i have work for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dapper_Blackhammer.lua#L3) mountains, brings, neck, work · greeting, question · variable |
| event\_say · 5 | e.message:findi("i have work for you") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dapper_Blackhammer.lua#L6) 500, components, necessary, commence, platinum, whistler · directions, trade, standing |
| event\_trade · 12 | Frontier Ore #12880 + Gem of Nimbleness #6552 + platinum 500 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dapper_Blackhammer.lua#L13) Tis, patronage, careful, workin, point, quite · gratitude, warning · variable • QuestReward Rozzuts Whistler #6551 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00429

**Dru Razbind** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua)

NPC candidates 68098

**Inputs** · hail / fishing spot / venture into kaladim / important task / chalice of conquest / strange occurrence / candle of bravery / noble paladin of underfoot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L3) \[fishing spot\] · stealing, fishing, trodden, brings, friend · greeting, question |
| event\_say · 4 | e.message:findi("fishing spot") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L5) \[venture into Kaladim\] · Kaladim, growling, taverns, venture, longer, tummy |
| event\_say · 6 | e.message:findi("venture into kaladim") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L7) \[important task\] · Church, Underfoot, Lord, Datur, Nightseer, Cape, Kaladim, disgraced, important, respected, complete, stripped |
| event\_say · 8 | e.message:findi("important task") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L9) \[Chalice of Conquest / strange occurrence\] · Lord, Nightseer, Chalice, Conquest, Rathe, While, During, occurrence, mountains, overtaken, paladins, ordered |
| event\_say · 10 | e.message:findi("chalice of conquest") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L11) Chalice, Conquest, Church, Underfoot, Brell, creatures, delivered, comatose, creature, assured |
| event\_say · 12 | e.message:findi("strange occurrence") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L13) \[Chalice of Conquest / noble Paladin of Underfoot\] · Brave, Chalice, Conquest, Paladin, Underfoot, green-skinned, distracted, defeated, happened, paladins · standing |
| event\_say · 14 | e.message:findi("candle of bravery") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L15) \[Chalice of Conquest\] · Candle, Bravery, Chalice, Conquest, Paladin, Underfoot, Rathe, Mountains, Priestess, Ghalea, candlestick, ceremonial, purchases, fellow |
| event\_say · 16>17 | e.message:findi("noble paladin of underfoot") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L18) \[Candle of Bravery\] · Chalice, Case, Conquest, Candle, Bravery, Lord, Nightseer, Kaladim, Rathe, mountains, paladin's, intended, redeemed, combine · request, gratitude · variable • SummonCursorItem Chalice Case - empty #17976 |
| event\_say · 16>20 | e.message:findi("noble paladin of underfoot") → player:GetFaction(NPC) == 5 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L21) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 16>22 | e.message:findi("noble paladin of underfoot") → otherwise | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L23) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · 30 | player:GetFaction(NPC) \< 5 and Cape of Underfoot #12281 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Dru_Razbind.lua#L31) Kaladim, Holy, Partisan, Underfoot, Use, Antonica, addition, recharge, believe, charges, paladin · request, gratitude • Faction Paladins of Underfoot #297 10 • Faction Kazon Stormhammer #274 7 • Faction Clerics of Underfoot #227 10 • Faction Veeshan #216 1 • QuestReward Holy Partisan of Underfoot #5376 · XP 7500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00430

**Durkis Battlemore** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Durkis_Battlemore.lua)

NPC candidates 68113

Source text matches [T00305](../../zones/butcher/t-butcher.md#t00305). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00431

**Glisse Bluesea** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Glisse_Bluesea.lua)

NPC candidates 68236

Source text matches [T00306](../../zones/butcher/t-butcher.md#t00306). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00432

**Glorin Binfurr** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Glorin_Binfurr.lua)

NPC candidates 68054

**Inputs** · Hail / mudtoes / love you / marry me / you.\* ugly

Source text matches [T00307](../../zones/butcher/t-butcher.md#t00307). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00433

**Glubbsink** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Glubbsink.lua)

NPC candidates 68137

Source text matches [T00308](../../zones/butcher/t-butcher.md#t00308). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00434

**Guard Gonin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Guard_Gonin.lua)

NPC candidates 68217

**Inputs** · hail / kyte

Source text matches [T00309](../../zones/butcher/t-butcher.md#t00309). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00435

**Guard Haldin** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Guard_Haldin.lua)

NPC candidates 68031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2>3 | e.wp == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(68011) == false | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Guard_Haldin.lua#L4) Bandits, Beware, travelers, sighted, warning, ahead, road · warning • unique\_spawn a\_dwarven\_bandit · 68011, 13, 0, -510, 1094, 8, 0 |
| event\_waypoint\_arrive · 2 | e.wp == 2 | set\_timer "warning", 36000 |
| event\_waypoint\_depart · 12 | e.wp == 2 | stop\_timer "warning" |
| event\_timer · 18 | e.timer == "warning" | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Guard_Haldin.lua#L19) Bandits, Beware, travelers, sighted, warning, ahead, road · warning |
| event\_trade · 25 | A Worn Rune #18905 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Guard_Haldin.lua#L26) Huh, Aye, strapling, hearin', needin', partner, means · request, question • QuestReward pool Bronze Battle Axe #5028 \| Dwarven Axe #5300 · XP 30000 · coin 0c 0s 0g 0p |

## Q00436

**Guard Kizzburr** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Guard_Kizzburr.lua)

NPC candidates 68025

Source text matches [T00311](../../zones/butcher/t-butcher.md#t00311). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00437

**Guard Kyte** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Guard_Kyte.lua)

NPC candidates 68209

**Inputs** · hail / gonin

Source text matches [T00312](../../zones/butcher/t-butcher.md#t00312). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00438

**Kancompan** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kancompan.lua)

NPC candidates 68245

Source text matches [T00313](../../zones/butcher/t-butcher.md#t00313). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00439

**Kandin Firepot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kandin_Firepot.lua)

NPC candidates 68109

**Inputs** · hail / what oil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kandin_Firepot.lua#L3) Don't, Careful, workin', slip, talk · warning, greeting |
| event\_say · 4>5 | e.message:findi("what oil") → player:GetFactionValue(NPC) \>= -60 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kandin_Firepot.lua#L6) instructions, specially, recently, another, careful · request, warning • SummonCursorItem Golem Sprocket #14319 |
| event\_say · 4>8 | e.message:findi("what oil") → otherwise | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kandin_Firepot.lua#L9) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 16 | Note from Arantir #18169 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kandin_Firepot.lua#L17) Brother, Gabstik, possesions, bother's, greatest, powerful, shopping • Faction Truespirit #404 10 |
| event\_trade · 19 | Green Oil #14349 |  |
| event\_trade · 19>20 | Green Oil #14349 → player:GetFactionValue(NPC) \>= -60 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kandin_Firepot.lua#L21) Anyways, asking, didn't, reward, found, golem · request, gratitude, question • Faction Truespirit #404 10 • QuestReward Staff of Gabstik #14339 + Note to Arantir #18168 |
| event\_trade · 19>24 | Green Oil #14349 → otherwise | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Kandin_Firepot.lua#L25) item · variable • QuestReward Green Oil #14349 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00427

**Kanthuk Ogrebane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/%23Kanthuk_Ogrebane.lua)

NPC candidates 68066

**Inputs** · hail / Amstaf Trunolis / battle / courage / Ambreen / snowstorm / next / how / shelter / slumber / strange image

Source text matches [T00302](../../zones/butcher/t-butcher.md#t00302). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00440

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 68340, 0, 0, 1376, 2943, 53.5, 110 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L13) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 14 | e.message:findi("beast") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L15) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 16 | e.message:findi("report") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L17) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 18 | e.message:findi("poison") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L19) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 20 | e.message:findi("escape") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L21) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 22 | e.message:findi("planar disturbance") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L23) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 24 | e.message:findi("bloodsabers") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L25) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 26 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L27) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 29 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L30) While, contribute, consider, research, efforts, someone |
| event\_trade · 37 | ? #2662 | [L38 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Lorisyn_Oakwynd.lua#L38) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00441

**Margyl Darklin** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Margyl_Darklin.lua)

NPC candidates 68202

Source text matches [T00315](../../zones/butcher/t-butcher.md#t00315). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00460

**orc centurion** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/orc_centurion.lua)

NPC candidates 68190

Source text matches [T00333](../../zones/butcher/t-butcher.md#t00333). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00461

**orc pawn** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/orc_pawn.lua)

NPC candidates 68003

Source text matches [T00334](../../zones/butcher/t-butcher.md#t00334). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00462

**orc runner** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/orc_runner.lua)

NPC candidates 68223

Source text matches [T00335](../../zones/butcher/t-butcher.md#t00335). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00442

**Peg Leg** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Peg_Leg.lua)

NPC candidates 68201

Source text matches [T00316](../../zones/butcher/t-butcher.md#t00316). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00463

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/player.lua)

Source text matches [T00336](../../zones/butcher/t-butcher.md#t00336). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00443

**Qued** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Qued.lua)

NPC candidates 68062

Source text matches [T00317](../../zones/butcher/t-butcher.md#t00317). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00444

**Shuttle I** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Shuttle_I.lua)

NPC candidates 846

Source text matches [T00318](../../zones/butcher/t-butcher.md#t00318). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00445

**Shuttle II** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Shuttle_II.lua)

NPC candidates 847

Source text matches [T00319](../../zones/butcher/t-butcher.md#t00319). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00446

**Shuttle III** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Shuttle_III.lua)

NPC candidates 848

Source text matches [T00320](../../zones/butcher/t-butcher.md#t00320). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00447

**Shuttle IV** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Shuttle_IV.lua)

NPC candidates 849

Source text matches [T00321](../../zones/butcher/t-butcher.md#t00321). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00448

**Siltria Marwind** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Siltria_Marwind.lua)

NPC candidates 68075

**Inputs** · Hail / mail \| deliver \| Kelethin / interested / deliver \| Kelethin

Source text matches [T00322](../../zones/butcher/t-butcher.md#t00322). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00449

**SirensBane** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/SirensBane.lua)

NPC candidates 771

Source text matches [T00323](../../zones/butcher/t-butcher.md#t00323). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00450

**Stormbreaker** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Stormbreaker.lua)

NPC candidates 770

Source text matches [T00324](../../zones/butcher/t-butcher.md#t00324). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00451

**Translocator Gethia** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Translocator_Gethia.lua)

NPC candidates 1501018

**Inputs** · Hail / timorous deep

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Translocator_Gethia.lua#L3) \[travel to Timorous Deep\] · Academy, Arcane, Sciences, Timorous, Deep, investigate, companion, transport, meantime, problems · directions, greeting · variable |
| event\_say · 4 | e.message:findi("timorous deep") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Translocator_Gethia.lua#L6) Off • CastSpell 2292, player.ID |

## Q00452

**Vedico Windwisper** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Vedico_Windwisper.lua)

NPC candidates 68115

**Inputs** · Hail / shoddy service / giant cyclops

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Vedico_Windwisper.lua#L3) complain, service, master, shoddy, port · greeting, question · variable |
| event\_say · 5 | e.message:findi("shoddy service") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Vedico_Windwisper.lua#L6) Freeport, Someone, attacked, cyclops, playing, sailing, answer |
| event\_say · 8 | e.message:findi("giant cyclops") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Vedico_Windwisper.lua#L9) disappeared, snatched, cyclops, rushing, pretty |
| event\_trade · 15 | Alluring Horn #20530 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Vedico_Windwisper.lua#L16) cyclops, special, thought, always, debt · directions, question · variable • [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Vedico_Windwisper.lua#L17) Forpar, unfortunatly, instrument, deliver, looking, reaches · request, directions, question • QuestReward Note to Forpar Fizfla #20378 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00453

**Walnan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Walnan.lua)

NPC candidates 68087

**Inputs** · hail / search of the truth / come to learn / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Walnan.lua#L3) Hallo, Walnan, elementalist, sometimes, summoner, wanderer, teacher · question · variable |
| event\_say · 5 | e.message:findi("search of the truth") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Walnan.lua#L6) Power, Elements, Magi'kot, understand, handle, people, reveal, learn · directions, question |
| event\_say · 8 | e.message:findi("come to learn") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Walnan.lua#L9) Magi'kot, Summoning, elementalist, knowledge, infinite, powerful, further · question |
| event\_say · 11 | e.message:findi("no") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Walnan.lua#L12) Magi'kot, Even, Gather, Power, Earth, Fire, Next, Wind, Finally, Water, Sarnak, Elements, elementalists, corrupted · request, directions |
| event\_trade · 20 | Power of Fire #28036 + Power of Wind #28037 + Power of Earth #28038 + Power of Water #28039 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/butcher/Walnan.lua#L21) Summoning, Continue, Ocean, Tears, Akksstaf, Magi'kot, Hurry, elements, fortress, surround, derived, journey · directions · variable • QuestReward Power of the Elements #28031 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


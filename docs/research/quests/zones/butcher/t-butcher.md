# Butcherblock Mountains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dwarven bandit](#t00327) · [a greedy beggar](#t00328) · [a lesser spirit](#t00329) · [an aqua goblin](#t00330) · [an aqua goblin shaman](#t00331) · [an aqua goblin wizard](#t00332) · [Dapper Blackhammer](#t00303) · [Dru Razbind](#t00304) · [Durkis Battlemore](#t00305) · [Glisse Bluesea](#t00306) · [Glorin Binfurr](#t00307) · [Glubbsink](#t00308) · [Guard Gonin](#t00309) · [Guard Haldin](#t00310) · [Guard Kizzburr](#t00311) · [Guard Kyte](#t00312) · [Kancompan](#t00313) · [Kandin Firepot](#t00314) · [Kanthuk Ogrebane](#t00302) · [Margyl Darklin](#t00315) · [orc centurion](#t00333) · [orc pawn](#t00334) · [orc runner](#t00335) · [Peg Leg](#t00316) · [player](#t00336) · [Qued](#t00317) · [Shuttle I](#t00318) · [Shuttle II](#t00319) · [Shuttle III](#t00320) · [Shuttle IV](#t00321) · [Siltria Marwind](#t00322) · [SirensBane](#t00323) · [Stormbreaker](#t00324) · [Vedico Windwisper](#t00325) · [Walnan](#t00326)

## T00327

**a dwarven bandit** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_dwarven_bandit.lua)

NPC candidates 68011

See the source for control flow or shared behavior.

## T00328

**a greedy beggar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_greedy_beggar.lua)

NPC candidates 68006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_greedy_beggar.lua#L11) Anything, halfling, suppose, afford, can't, coins · greeting, standing, question · variable |
| event\_say · 10>12 | e.message:findi("hail") → followtarget == nil | SetAppearance 0 • set\_timer "follow", 3000 |
| event\_timer · 21 | e.timer == "follow" and eq.get\_entity\_list():GetClientByID(followtarget).valid and skip == 0 | follow followtarget |
| event\_timer · 23>24 | otherwise → skip == 0 | SetAppearance 3 |
| event\_timer · 23>28 | otherwise → skip == 1 | stop\_timer "follow" • MoveTo 2407, 1482, 0, 168, true |
| event\_trade · 40 | followtarget == nil or player.ID == followtarget | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_greedy_beggar.lua#L41) anything, halfling, kind, poor · request, gratitude, question • SetAppearance 0 • set\_timer "follow", 3000 |
| event\_trade · 45 | otherwise | return\_items NPC, player, e.trade |

## T00329

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua)

NPC candidates 50306, 68251, 69149, 78211

**Inputs** · hail / yes / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_say · 9>10 | player:GetFaction(NPC) \< 6 → e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua#L11) person's, shaman, life · request, question |
| event\_say · 9>12 | player:GetFaction(NPC) \< 6 → e.message:findi("yes") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua#L13) person's, threaten, dislike, profit, death · conflict, question · variable |
| event\_say · 9>14 | player:GetFaction(NPC) \< 6 → e.message:findi("threatened my life") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua#L15) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 9>16 | player:GetFaction(NPC) \< 6 → e.message:findi("what are you") or e.message:findi("who are you") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua#L17) important, shaman, isn't, wish · question |
| event\_say · 9>18 | player:GetFaction(NPC) \< 6 → e.message:findi("know more") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua#L19) grandfather, wonderful, yourself, spirits, clouds · request, directions · variable • SummonCursorItem Tiny Gem #1665 |
| event\_say · 22 | randomize \> 50 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua#L23) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_say · 24 | otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/a_lesser_spirit.lua#L25) talking, refuse, novel, lump · standing |
| event\_timer · - | — | depop |

## T00330

**an aqua goblin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/an_aqua_goblin.lua)

NPC candidates 68140

See the source for control flow or shared behavior.

## T00331

**an aqua goblin shaman** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/an_aqua_goblin_shaman.lua)

NPC candidates 68338

See the source for control flow or shared behavior.

## T00332

**an aqua goblin wizard** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/an_aqua_goblin_wizard.lua)

NPC candidates 68009

See the source for control flow or shared behavior.

## T00303

**Dapper Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dapper_Blackhammer.lua)

NPC candidates 68089

**Inputs** · hail / i have work for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dapper_Blackhammer.lua#L3) mountains, brings, neck, work · greeting, question · variable |
| event\_say · 5 | e.message:findi("i have work for you") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dapper_Blackhammer.lua#L6) 500, components, necessary, commence, platinum, whistler · directions, trade, standing |
| event\_trade · 12 | Frontier Ore #12880 + Gem of Nimbleness #6552 + platinum 500 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dapper_Blackhammer.lua#L13) Tis, patronage, careful, workin, point, quite · gratitude, warning · variable • QuestReward Rozzut's Whistler #6551 · exp 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00304

**Dru Razbind** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua)

NPC candidates 68098

**Inputs** · hail / fishing spot / venture into kaladim / important task / chalice of conquest / strange occurrence / candle of bravery / noble paladin of underfoot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L3) \[fishing spot\] · stealing, fishing, trodden, brings, friend · greeting, question |
| event\_say · 4 | e.message:findi("fishing spot") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L5) \[venture into Kaladim\] · Kaladim, growling, taverns, venture, longer, tummy |
| event\_say · 6 | e.message:findi("venture into kaladim") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L7) \[important task\] · Church, Underfoot, Lord, Datur, Nightseer, Cape, Kaladim, disgraced, important, respected, complete, stripped |
| event\_say · 8 | e.message:findi("important task") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L9) \[Chalice of Conquest / strange occurrence\] · Lord, Nightseer, Chalice, Conquest, Rathe, While, During, occurrence, mountains, overtaken, paladins, ordered |
| event\_say · 10 | e.message:findi("chalice of conquest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L11) Chalice, Conquest, Church, Underfoot, Brell, creatures, delivered, comatose, creature, assured |
| event\_say · 12 | e.message:findi("strange occurrence") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L13) \[Chalice of Conquest / noble Paladin of Underfoot\] · Brave, Chalice, Conquest, Paladin, Underfoot, green-skinned, distracted, defeated, happened, paladins · standing |
| event\_say · 14 | e.message:findi("candle of bravery") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L15) \[Chalice of Conquest\] · Candle, Bravery, Chalice, Conquest, Paladin, Underfoot, Rathe, Mountains, Priestess, Ghalea, candlestick, ceremonial, purchases, fellow |
| event\_say · 16>17 | e.message:findi("noble paladin of underfoot") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L18) \[Candle of Bravery\] · Chalice, Case, Conquest, Candle, Bravery, Lord, Nightseer, Kaladim, Rathe, mountains, paladin's, intended, redeemed, combine · request, gratitude · variable • SummonCursorItem Chalice Case - empty #17976 |
| event\_say · 16>20 | e.message:findi("noble paladin of underfoot") → player:GetFaction(NPC) == 5 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L21) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 16>22 | e.message:findi("noble paladin of underfoot") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L23) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · 30 | player:GetFaction(NPC) \< 5 and Cape of Underfoot #12281 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Dru_Razbind.lua#L31) Kaladim, Holy, Partisan, Underfoot, Use, Antonica, addition, recharge, believe, charges, paladin · request, gratitude • Faction Paladins of Underfoot #297 10 • Faction Kazon Stormhammer #274 7 • Faction Clerics of Underfoot #227 10 • Faction Veeshan #216 1 • QuestReward Holy Partisan of Underfoot #5376 · exp 7500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00305

**Durkis Battlemore** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Durkis_Battlemore.lua)

NPC candidates 68113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | A Note To Battlemore #8910 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Durkis_Battlemore.lua#L7) Ack, Wear, gauntlets, suppose, thought, health, crazy · request, question · variable • QuestReward Gem Inlaid Gauntlets #8909 · exp 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00306

**Glisse Bluesea** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glisse_Bluesea.lua)

NPC candidates 68236

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "butcher", 3, 1 |
| event\_spawn · - | — | spawn\_condition "butcher", 4, 1 |
| event\_spawn · - | — | spawn\_condition "butcher", 5, 1 |
| event\_spawn · - | — | spawn\_condition "butcher", 6, 1 |
| event\_signal · 10 | e.signal == 1 | [L11 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glisse_Bluesea.lua#L11) Maiden's, Voyage, Firiona, Vie, Kunark, departed, shuttles, journey, outpost, shortly · directions |
| event\_signal · 14 | e.signal == 2 | [L15 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glisse_Bluesea.lua#L15) Maiden's, Voyage, remember, shuttles, boarded, orderly, pushing • signal Shuttle\_I · 846, 1 • signal Shuttle\_II · 847, 1 • signal Shuttle\_III · 848, 1 • signal Shuttle\_IV · 849, 1 |

## T00307

**Glorin Binfurr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glorin_Binfurr.lua)

NPC candidates 68054

**Inputs** · Hail / mudtoes / love you / marry me / you.\* ugly

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glorin_Binfurr.lua#L3) Pleasure, keep, meet, miss, ship |
| event\_say · 4 | e.message:findi("mudtoes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glorin_Binfurr.lua#L5) Mudtoes, Ocean, Tears, passengers, amongst, claimed, pirates, aboard |
| event\_say · 6 | e.message:findi("love you") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glorin_Binfurr.lua#L7) Glorin, couple, fine · variable |
| event\_say · 8 | e.message:findi("marry me") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glorin_Binfurr.lua#L9) couple, marry, fine, i'll · variable |
| event\_say · 10 | e.message:findi("you.\* ugly") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glorin_Binfurr.lua#L11) That's, ignorant, believe, dwarven, bucket, smelly · variable |

## T00308

**Glubbsink** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Glubbsink.lua)

NPC candidates 68137

See the source for control flow or shared behavior.

## T00309

**Guard Gonin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Gonin.lua)

NPC candidates 68217

**Inputs** · hail / kyte

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Gonin.lua#L2) stench, march, land, mean, soon |
| event\_signal · - | — | signal Guard\_Kyte · 68209, 1 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Gonin.lua#L8) Fort, Gonin, Home, Kyte, slow-witted, brother, welcome, friend · greeting |
| event\_say · 9 | e.message:findi("kyte") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Gonin.lua#L10) Kyte, Looks, wouldn't, sister, baby, chap · question |

## T00310

**Guard Haldin** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Haldin.lua)

NPC candidates 68031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2>3 | e.wp == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(68011) == false | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Haldin.lua#L4) Bandits, Beware, travelers, sighted, warning, ahead, road · warning • unique\_spawn a\_dwarven\_bandit · 68011, 13, 0, -510, 1094, 8, 0 |
| event\_waypoint\_arrive · 2 | e.wp == 2 | set\_timer "warning", 36000 |
| event\_waypoint\_depart · 12 | e.wp == 2 | stop\_timer "warning" |
| event\_timer · 18 | e.timer == "warning" | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Haldin.lua#L19) Bandits, Beware, travelers, sighted, warning, ahead, road · warning |
| event\_trade · 25 | A Worn Rune #18905 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Haldin.lua#L26) Huh, Aye, strapling, hearin', needin', partner, means · request, question • QuestReward pool Bronze Battle Axe #5028 \| Dwarven Axe #5300 · exp 30000 |

## T00311

**Guard Kizzburr** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Kizzburr.lua)

NPC candidates 68025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2>3 | e.wp == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(68011) == false | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Kizzburr.lua#L4) Bandits, Beware, travelers, sighted, warning, ahead, road · warning • unique\_spawn a\_dwarven\_bandit · 68011, 13, 0, -510, 1094, 8, 0 |
| event\_waypoint\_arrive · 2 | e.wp == 2 | set\_timer "warning", 36000 |
| event\_waypoint\_depart · 12 | e.wp == 2 | stop\_timer "warning" |
| event\_timer · 18 | e.timer == "warning" | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Kizzburr.lua#L19) Bandits, Beware, travelers, sighted, warning, ahead, road · warning |

## T00312

**Guard Kyte** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Kyte.lua)

NPC candidates 68209

**Inputs** · hail / gonin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Kyte.lua#L3) operations, welcome, little, glory, march · greeting • signal Guard\_Gonin · 68217, 1 |
| event\_say · 5 | e.message:findi("gonin") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Kyte.lua#L6) Gonin, promised, brother, parents, loony, older |
| event\_signal · - | — | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Guard_Kyte.lua#L11) Quiet |

## T00313

**Kancompan** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kancompan.lua)

NPC candidates 68245

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "butcher", 1, 0 |
| event\_spawn · - | — | spawn\_condition "butcher", 2, 0 |

## T00314

**Kandin Firepot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua)

NPC candidates 68109

**Inputs** · hail / what oil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → eq.is\_the\_scars\_of\_velious\_enabled() | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L4) Don't, Careful, workin', slip, talk · warning, greeting |
| event\_say · 6>7>8 | e.message:findi("what oil") → eq.is\_the\_scars\_of\_velious\_enabled() → player:GetFactionValue(NPC) \>= -60 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L9) instructions, specially, recently, another, careful · request, warning • SummonCursorItem Golem Sprocket #14319 |
| event\_say · 6>7>11 | e.message:findi("what oil") → eq.is\_the\_scars\_of\_velious\_enabled() → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 21 | Note from Arantir #18169 |  |
| event\_trade · 21>22 | Note from Arantir #18169 → eq.is\_the\_scars\_of\_velious\_enabled() | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L23) Brother, Gabstik, possesions, bother's, greatest, powerful, shopping • Faction Truespirit #404 10 |
| event\_trade · 21>25 | Note from Arantir #18169 → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L26) Brother, Gabstik, That's, possessions, firework, greatest, powerful, brittle · request • Faction Truespirit #404 10 |
| event\_trade · 29 | Green Oil #14349 |  |
| event\_trade · 29>30 | Green Oil #14349 → player:GetFactionValue(NPC) \>= -60 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L31) Anyways, asking, didn't, reward, found, golem · request, gratitude, question • Faction Truespirit #404 10 • QuestReward Staff of Gabstik #14339 + Note to Arantir #18168 |
| event\_trade · 29>34 | Green Oil #14349 → otherwise | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L35) item · variable • QuestReward Green Oil #14349 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Cazic's Skin #14332 |  |
| event\_trade · 38>39 | Cazic's Skin #14332 → player:GetFactionValue(NPC) \>= -60 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L40) Shoo, Hold, mistletoe, firework, another, exactly, casing · request, directions, question • Faction Truespirit #404 5 • QuestReward Kandin's Bag #14336 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 38>43 | Cazic's Skin #14332 → otherwise | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L44) item · variable • QuestReward Cazic's Skin #14332 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Mistletoe Powder #14333 |  |
| event\_trade · 47>48 | Mistletoe Powder #14333 → player:GetFactionValue(NPC) \>= -55 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L49) brother's, wait, work · request • Faction Truespirit #404 5 • QuestReward Staff of Gabstik #14339 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 47>52 | Mistletoe Powder #14333 → otherwise | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L53) item · variable • QuestReward Mistletoe Powder #14333 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 56 | Kandin's Bag #14336 |  |
| event\_trade · 56>57 | Kandin's Bag #14336 → player:GetFactionValue(NPC) \>= -50 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L58) Arantir, anywhere, lantern, helped, you've, knows · request, question • QuestReward Note to Arantir #18168 · XP 0 · coin 0c 0s 0g 0p • Faction Truespirit #404 5 |
| event\_trade · 56>61 | Kandin's Bag #14336 → otherwise | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Kandin_Firepot.lua#L62) item · variable • QuestReward Kandin's Bag #14336 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00302

**Kanthuk Ogrebane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua)

NPC candidates 68066

**Inputs** · hail / Amstaf Trunolis / battle / courage / Ambreen / snowstorm / next / how / shelter / slumber / strange image

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L7) greeting |
| event\_say · 9>10 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("Amstaf Trunolis") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L11) \[battle\] · Amstaf, Trunolis, followed, friends, battle, others, sword · conflict |
| event\_say · 9>12 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("battle") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L13) \[courage\] · Amstaf, trembling, remember, wouldn't, charged, courage · conflict |
| event\_say · 9>14 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("courage") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L15) \[Ambreen\] · Ambreen, alongside, anything, continue, courage, across |
| event\_say · 9>16 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("Ambreen") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L17) \[snowstorm\] · Ambreen, Amstaf, Everfrost, seperated, snowstorm, crusades, another, control |
| event\_say · 9>18 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("snowstorm") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L19) \[next\] · unbearable, confines, quickly, became, caught |
| event\_say · 9>20 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("next") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L21) \[how\] · Suddenly, inevitable, clutching, accepted, against, dragged · conflict, question |
| event\_say · 9>22 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("how") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L23) \[shelter\] · Ambreen, surroundings, moments, shelter, frozen, ground |
| event\_say · 9>24 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("shelter") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L25) \[slumber\] · However, exhaustion, couldn't, deserted, freezing, location · request |
| event\_say · 9>26 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("slumber") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L27) \[strange image\] · Random, Amstaf, Ambreen's, convulsing, happened, swirling, thoughts, brought |
| event\_say · 9>28 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("strange image") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L29) Amstaf, Ambreen, Llara, surronded, belonged, carrying, mention, pendant · request, directions, standing • SummonCursorItem A Pendant #2414 • delete\_global "Kanthuk" |
| event\_trade · 39 | Note to Kanthuk #2416 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/%23Kanthuk_Ogrebane.lua#L40) \[Amstaf Trunolis\] · Ryshon, Sit, Amstaf, Trunolis, journey, friend, spoken, known, tired · directions • set\_global "Kanthuk", "ghoul", 0, "D30" • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00315

**Margyl Darklin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Margyl_Darklin.lua)

NPC candidates 68202

See the source for control flow or shared behavior.

## T00333

**orc centurion** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/orc_centurion.lua)

NPC candidates 68190

See the source for control flow or shared behavior.

## T00334

**orc pawn** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/orc_pawn.lua)

NPC candidates 68003

See the source for control flow or shared behavior.

## T00335

**orc runner** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/orc_runner.lua)

NPC candidates 68223

See the source for control flow or shared behavior.

## T00316

**Peg Leg** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Peg_Leg.lua)

NPC candidates 68201

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | eq.is\_the\_ruins\_of\_kunark\_enabled() | spawn2 a\_lesser\_spirit · 68251, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T00336

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 2 | NPC.BoatID == 770 or NPC.BoatID == 771 | signal Glorin\_Binfurr · 68054, 1 |
| event\_enter\_zone · 4 | otherwise | signal Glorin\_Binfurr · 68054, 2 |

## T00317

**Qued** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Qued.lua)

NPC candidates 68062

See the source for control flow or shared behavior.

## T00318

**Shuttle I** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Shuttle_I.lua)

NPC candidates 846

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 20 |
| event\_signal · 10 | e.signal == 1 | start 16 |
| event\_waypoint\_arrive · 19 | e.gridid == 20 and e.wp == 12 | move\_to 3157, 879, -12, 65.27, true |
| event\_waypoint\_arrive · 23 | e.gridid == 16 and e.wp == 12 | spawn\_condition "butcher", 3, 0 • spawn\_condition "timorous", 5, 1 |
| callback 28 · 23 | e.gridid == 16 and e.wp == 12 | Signal 1 |
| callback 46 · 23 | e.gridid == 16 and e.wp == 12 | MovePC 96, -7580, 3620, 19, 144 |

## T00319

**Shuttle II** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Shuttle_II.lua)

NPC candidates 847

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 21 |
| event\_signal · 10 | e.signal == 1 | start 17 |
| event\_waypoint\_arrive · 19 | e.gridid == 21 and e.wp == 11 | move\_to 3158, 834, -13, 65.27, true |
| event\_waypoint\_arrive · 23 | e.gridid == 17 and e.wp == 12 | spawn\_condition "butcher", 4, 0 • spawn\_condition "timorous", 6, 1 |
| callback 28 · 23 | e.gridid == 17 and e.wp == 12 | Signal 2 |
| callback 46 · 23 | e.gridid == 17 and e.wp == 12 | MovePC 96, -7580, 3580, 19, 144 |

## T00320

**Shuttle III** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Shuttle_III.lua)

NPC candidates 848

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 22 |
| event\_signal · 10 | e.signal == 1 | start 18 |
| event\_waypoint\_arrive · 19 | e.gridid == 22 and e.wp == 11 | move\_to 3067, 834, -13, 65.27, true |
| event\_waypoint\_arrive · 23 | e.gridid == 18 and e.wp == 12 | spawn\_condition "butcher", 5, 0 • spawn\_condition "timorous", 7, 1 |
| callback 28 · 23 | e.gridid == 18 and e.wp == 12 | Signal 3 |
| callback 46 · 23 | e.gridid == 18 and e.wp == 12 | MovePC 96, -7680, 3580, 19, 144 |

## T00321

**Shuttle IV** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Shuttle_IV.lua)

NPC candidates 849

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 23 |
| event\_signal · 10 | e.signal == 1 | start 19 |
| event\_waypoint\_arrive · 19 | e.gridid == 23 and e.wp == 11 | move\_to 3067, 879, -12, 65.27, true |
| event\_waypoint\_arrive · 23 | e.gridid == 19 and e.wp == 12 | spawn\_condition "butcher", 6, 0 • spawn\_condition "timorous", 8, 1 |
| callback 28 · 23 | e.gridid == 19 and e.wp == 12 | Signal 4 |
| callback 46 · 23 | e.gridid == 19 and e.wp == 12 | MovePC 96, -7680, 3620, 19, 144 |

## T00322

**Siltria Marwind** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Siltria_Marwind.lua)

NPC candidates 68075

**Inputs** · Hail / mail \| deliver \| Kelethin / interested / deliver \| Kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Siltria_Marwind.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Kelethin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Siltria_Marwind.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Siltria_Marwind.lua#L9) \[deliver / Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Kelethin") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Siltria_Marwind.lua#L11) Jakum, Webdancer, Kelethin, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Kelethin) #18160 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00323

**SirensBane** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/SirensBane.lua)

NPC candidates 771

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 12 | e.wp == 7 | spawn\_condition "butcher", 1, 0 • spawn\_condition "butcher", 2, 0 |
| callback 17 · 12 | e.wp == 7 | MovePC 69, 10944, 1236, -20, 0 |

## T00324

**Stormbreaker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Stormbreaker.lua)

NPC candidates 770

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 12 | e.wp == 7 | spawn\_condition "butcher", 1, 0 • spawn\_condition "butcher", 2, 0 |
| callback 17 · 12 | e.wp == 7 | MovePC 69, 10944, 1236, -20, 0 |

## T00325

**Vedico Windwisper** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Vedico_Windwisper.lua)

NPC candidates 68115

**Inputs** · Hail / shoddy service / giant cyclops

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Vedico_Windwisper.lua#L3) complain, service, master, shoddy, port · greeting, question · variable |
| event\_say · 5 | e.message:findi("shoddy service") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Vedico_Windwisper.lua#L6) Freeport, Someone, attacked, cyclops, playing, sailing, answer |
| event\_say · 8 | e.message:findi("giant cyclops") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Vedico_Windwisper.lua#L9) disappeared, snatched, cyclops, rushing, pretty |
| event\_trade · 15 | Alluring Horn #20530 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Vedico_Windwisper.lua#L16) cyclops, special, thought, always, debt · directions, question · variable • [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Vedico_Windwisper.lua#L17) Forpar, unfortunatly, instrument, deliver, looking, reaches · request, directions, question • QuestReward Note to Forpar Fizfla #20378 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00326

**Walnan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Walnan.lua)

NPC candidates 68087

**Inputs** · hail / search of the truth / come to learn / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Walnan.lua#L3) Hallo, Walnan, elementalist, sometimes, summoner, wanderer, teacher · question · variable |
| event\_say · 5 | e.message:findi("search of the truth") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Walnan.lua#L6) Power, Elements, Magi'kot, understand, handle, people, reveal, learn · directions, question |
| event\_say · 8 | e.message:findi("come to learn") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Walnan.lua#L9) Magi'kot, Summoning, elementalist, knowledge, infinite, powerful, further · question |
| event\_say · 11 | e.message:findi("no") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Walnan.lua#L12) Magi'kot, Even, Gather, Power, Earth, Fire, Next, Wind, Finally, Water, Sarnak, Elements, elementalists, corrupted · request, directions |
| event\_trade · 20 | Power of Fire #28036 + Power of Wind #28037 + Power of Earth #28038 + Power of Water #28039 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/butcher/Walnan.lua#L21) Summoning, Continue, Ocean, Tears, Akksstaf, Magi'kot, Hurry, elements, fortress, surround, derived, journey · directions · variable • QuestReward Power of the Elements #28031 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


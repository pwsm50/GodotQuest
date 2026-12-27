# Butcherblock Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a greedy beggar](#i00632) · [a lesser spirit](#i00633) · [a Tunarian scout](#i00631) · [Alun Bilgum](#i00600) · [Atwin Keladryn](#i00601) · [Blyle Bundin](#i00602) · [Dapper Blackhammer](#i00603) · [Dru Razbind](#i00604) · [Durkis Battlemore](#i00605) · [Ebenizer Sprooket](#i00606) · [Feriella Vorana](#i00607) · [Firin McYorth](#i00608) · [Gibi Bilgum](#i00609) · [Glopruk Tigglum](#i00610) · [Glorin Binfurr](#i00611) · [Guard Gonin](#i00612) · [Guard Haldin](#i00613) · [Guard Mandin](#i00614) · [Hagbletha](#i00615) · [Horgram](#i00616) · [Jilsuia Lluarea](#i00617) · [Kandin Firepot](#i00618) · [Kanthuk Ogrebane](#i00596) · [Kroggl](#i00619) · [Margyl Darklin](#i00620) · [orc centurion](#i00634) · [orc pawn](#i00635) · [orc runner](#i00636) · [Peg Leg](#i00621) · [Qued](#i00622) · [Rokaon Sternheart](#i00623) · [Savil Tranquilsong](#i00624) · [Signus Boran](#i00625) · [Siltria Marwind](#i00626) · [Soulbinder Tania](#i00627) · [Translocator Fithop](#i00597) · [Translocator Gethia](#i00598) · [Translocator Stumpeh](#i00599) · [Vedico Windwisper](#i00628) · [Vual Stoutest](#i00629) · [Walnan](#i00630)

## I00632

**a greedy beggar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_greedy_beggar.lua)

NPC candidates 68006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_greedy_beggar.lua#L10) Guards |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_greedy_beggar.lua#L15) Anything, halfling, suppose, afford, can't, coins · greeting, standing, question · variable |
| event\_say · 14>16 | e.message:findi("hail") → followtarget == nil | SetAppearance 0 • set\_timer "follow", 3 \* 1000 |
| event\_trade · 27 | followtarget == nil or player.ID == followtarget | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_greedy_beggar.lua#L28) anything, halfling, kind, poor · request, gratitude, question • SetAppearance 0 • set\_timer "follow", 3 \* 1000 |
| event\_trade · 32 | otherwise | return\_items NPC, player, e.trade |
| event\_timer · 38 | e.timer == "follow" and eq.get\_entity\_list():GetClientByID(followtarget).valid and not skip | follow followtarget |
| event\_timer · 40>41 | otherwise → not skip | SetAppearance 3 |
| event\_timer · 40>45 | otherwise → skip | stop\_timer "follow" • MoveTo 2407, 1482, 0, 168, true |

## I00633

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_lesser_spirit.lua)

NPC candidates 69149, 68251, 78211, 50306

**Inputs** · hail / yes / disliked \| profit / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 5 \* 60 \* 1000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_lesser_spirit.lua#L12) person's, shaman, life · request, question |
| event\_say · 13 | e.message:findi("yes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_lesser_spirit.lua#L14) person's, threaten, dislike, profit, death · conflict, question |
| event\_say · 15 | e.message:findi("disliked") or e.message:findi("profit") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_lesser_spirit.lua#L16) Farewell |
| event\_say · 17 | e.message:findi("threatened my life") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_lesser_spirit.lua#L18) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 19 | e.message:findi("what are you") or e.message:findi("who are you") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_lesser_spirit.lua#L20) important, shaman, isn't, wish · question |
| event\_say · 21 | e.message:findi("know more") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_lesser_spirit.lua#L23) grandfather, wonderful, yourself, spirits, clouds · request, directions • SummonItem Tiny Gem #1665 |
| event\_timer · 29 | e.timer == "depop" | depop |

## I00631

**a Tunarian scout** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_Tunarian_scout.lua)

NPC candidates 68122

**Inputs** · Hail / sad / abominations / fate / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_Tunarian_scout.lua#L3) \[sad\] · question |
| event\_say · 4 | e.message:findi("sad") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_Tunarian_scout.lua#L5) \[abominations\] · Mother, Tunare, Innoruuk, Creatures, abominations, destroying, beautiful, desecrate, enslaving · question |
| event\_say · 6 | e.message:findi("abominations") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_Tunarian_scout.lua#L7) \[fate\] · Luggalds, Broken, Skull, Rock, Unfortunately, investigating, disappear, mortality, discover, happened |
| event\_say · 8 | e.message:findi("fate") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_Tunarian_scout.lua#L9) \[help\] · Fate, Mother, Tunare, Scouts, unprotected, coastline, highlight, mortality, concepts · standing |
| event\_say · 10 | e.message:findi("help") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_Tunarian_scout.lua#L11) Scouts, Tunare, Luggalds, Thin, Broken, Skull, Rock, enlightening, population, surrounded, unfamiliar, carcasses · request, hunt, directions, gratitude, warning |
| event\_trade · 17 | ? #54018 + ? #54018 + ? #54018 + ? #54018 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/a_Tunarian_scout.lua#L18) Tylfon, Kelethin, abominations, gratitude, parchment, believe, contend · request • QuestReward ? #54019 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00600

**Alun Bilgum** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Alun_Bilgum.lua)

Empty file. No dialogue inferred.

## I00601

**Atwin Keladryn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Atwin_Keladryn.lua)

Empty file. No dialogue inferred.

## I00602

**Blyle Bundin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Blyle_Bundin.lua)

NPC candidates 68226

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roam", math.random(5000,30000) |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · - | — | set\_timer "roam", math.random(5000,30000) |

## I00603

**Dapper Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dapper_Blackhammer.lua)

NPC candidates 68089

**Inputs** · hail / i have work for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dapper_Blackhammer.lua#L6) mountains, brings, neck, work · greeting, question · variable |
| event\_say · 7 | e.message:findi("i have work for you") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dapper_Blackhammer.lua#L8) 500, components, necessary, commence, platinum, whistler · directions, trade, standing |
| event\_trade · 16>17 | level \>= 40 → Frontier Ore #12880 + Gem of Nimbleness #6552 + platinum 500 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dapper_Blackhammer.lua#L18) Tis, patronage, careful, workin, point, quite · gratitude, warning · variable • QuestReward Rozzut's Whistler #6551 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 21>22 | otherwise → Frontier Ore #12880 + Gem of Nimbleness #6552 + platinum 500 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dapper_Blackhammer.lua#L23) inexperienced, across, things · question • QuestReward Rozzut's Whistler #6551 · XP 25000 · coin 0c 0s 0g 500p • SummonItem Gem of Nimbleness #6552 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00604

**Dru Razbind** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua)

NPC candidates 68098

**Inputs** · hail / fishing spot / venture into kaladim / important task / chalice of conquest / strange occurrence / candle of bravery / noble paladin of underfoot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L5) \[fishing spot\] · stealing, fishing, trodden, brings, friend · greeting, question |
| event\_say · 6 | e.message:findi("fishing spot") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L7) \[venture into Kaladim\] · Kaladim, growling, taverns, venture, longer, tummy |
| event\_say · 8 | e.message:findi("venture into kaladim") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L9) \[important task\] · Church, Underfoot, Lord, Datur, Nightseer, Cape, Kaladim, disgraced, important, respected, complete, stripped |
| event\_say · 10 | e.message:findi("important task") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L11) \[Chalice of Conquest / strange occurrence\] · Lord, Nightseer, Chalice, Conquest, Rathe, While, During, occurrence, mountains, overtaken, paladins, ordered |
| event\_say · 12 | e.message:findi("chalice of conquest") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L13) Chalice, Conquest, Church, Underfoot, Brell, creatures, delivered, comatose, creature, assured |
| event\_say · 14 | e.message:findi("strange occurrence") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L15) \[Chalice of Conquest / noble Paladin of Underfoot\] · Brave, Chalice, Conquest, Paladin, Underfoot, green-skinned, distracted, defeated, happened, paladins · standing |
| event\_say · 16 | e.message:findi("candle of bravery") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L17) \[Chalice of Conquest\] · Candle, Bravery, Chalice, Conquest, Paladin, Underfoot, Rathe, Mountains, Priestess, Ghalea, candlestick, ceremonial, purchases, fellow |
| event\_say · 18>19 | e.message:findi("noble paladin of underfoot") → fac \> 4 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L20) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_say · 18>21 | e.message:findi("noble paladin of underfoot") → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L22) \[Candle of Bravery\] · Chalice, Case, Conquest, Candle, Bravery, Lord, Nightseer, Kaladim, Rathe, mountains, paladin's, intended, redeemed, combine · request, gratitude · variable • SummonItem Chalice Case - empty #17976 |
| event\_trade · 30 | Cape of Underfoot #12281 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Dru_Razbind.lua#L31) Kaladim, Holy, Partisan, Underfoot, Use, Antonica, addition, recharge, believe, charges, paladin · request, gratitude • Faction Paladins of Underfoot #297 10 • Faction Kazon Stormhammer #274 7 • Faction Clerics of Underfoot #227 10 • Faction Veeshan #216 1 • QuestReward exp 750 • SummonItem Holy Partisan of Underfoot #5376 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00605

**Durkis Battlemore** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Durkis_Battlemore.lua)

NPC candidates 68113

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Durkis_Battlemore.lua#L7) greeting · variable |
| event\_trade · 13 | Note To Battlemore #8910 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Durkis_Battlemore.lua#L14) Ack, Wear, gauntlets, suppose, thought, health, crazy · request, question · variable • SummonItem Gem Inlaid Gauntlets #8909 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00606

**Ebenizer Sprooket** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Ebenizer_Sprooket.lua)

**Inputs** · hail / clockwork dolly / give

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Ebenizer_Sprooket.lua#L5) question |
| event\_say · 6>7 | e.message:findi("clockwork dolly") → player:IsTaskActive(4) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Ebenizer_Sprooket.lua#L8) \[give\] · Bah, clockwork, dolly, kind · request, question |
| event\_say · 10>11 | e.message:findi("give") → player:IsTaskActive(4) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Ebenizer_Sprooket.lua#L12) Bah, Ebenizer, Butcherblock, Mountains, southern, appears, special, moment, silent · request, directions |
| event\_trade · 19>20 | player:IsTaskActivityActive(4,9) → ? #87541 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Ebenizer_Sprooket.lua#L21) You're, thought, anyone, kindly, dolly, seen · question • SummonItem ? #87545 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00607

**Feriella Vorana** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Feriella_Vorana.lua)

Empty file. No dialogue inferred.

## I00608

**Firin McYorth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Firin_McYorth.lua)

**Inputs** · hail / skin / favor / slippery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Firin_McYorth.lua#L5) question |
| event\_say · 6>7 | e.message:findi("skin") → player:IsTaskActive(4) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Firin_McYorth.lua#L8) \[favor\] · jealous, cloak, favor, thing, trade · request, directions |
| event\_say · 10>11 | e.message:findi("favor") → player:IsTaskActive(4) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Firin_McYorth.lua#L12) \[slippery\] · Morky, However, slippery, fishing, goblin, catch, cloak |
| event\_say · 14>15 | e.message:findi("slippery") → player:IsTaskActive(4) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Firin_McYorth.lua#L16) Morky, willing, giving, catch, coins, spear · request • SummonItem ? #87574 |
| event\_trade · 24>25 | player:IsTaskActivityActive(4,6) → ? #87544 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Firin_McYorth.lua#L26) promised, little, catch, cloak, quick · gratitude • SummonItem ? #87543 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00609

**Gibi Bilgum** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Gibi_Bilgum.lua)

Empty file. No dialogue inferred.

## I00610

**Glopruk Tigglum** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Glopruk_Tigglum.lua)

NPC candidates 68127

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Glopruk_Tigglum.lua#L2) Mistmoore's, Catacombs, Scion, Lair, Fury |

## I00611

**Glorin Binfurr** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Glorin_Binfurr.lua)

NPC candidates 68054

**Inputs** · Hail / mudtoe / love you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Glorin_Binfurr.lua#L3) Pleasure, keep, meet, miss, ship |
| event\_say · 4 | e.message:findi("mudtoe") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Glorin_Binfurr.lua#L5) Mudtoes, Ocean, Tears, passengers, amongst, claimed, pirates, aboard |
| event\_say · 6 | e.message:findi("love you") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Glorin_Binfurr.lua#L7) Glorin, couple, fine · variable |

## I00612

**Guard Gonin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Guard_Gonin.lua)

Empty file. No dialogue inferred.

## I00613

**Guard Haldin** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Guard_Haldin.lua)

NPC candidates 68031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7>8 | e.wp == 2 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(68235) | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Guard_Haldin.lua#L9) Bandits, Beware, travelers, sighted, warning, ahead, road · warning • unique\_spawn a\_dwarven\_bandit · 68235, 13, 0, -510, 1094, 8, 0 |
| event\_waypoint\_arrive · 7 | e.wp == 2 | set\_timer "warning", 36 \* 1000 |
| event\_waypoint\_depart · 17 | e.wp == 2 | stop\_timer "warning" |
| event\_timer · 23 | e.timer == "warning" | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Guard_Haldin.lua#L24) Bandits, Beware, travelers, sighted, warning, ahead, road · warning |
| event\_trade · 30 | Worn Rune #18905 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Guard_Haldin.lua#L31) Huh, Aye, strapling, hearin', needin', partner, means · request, question • QuestReward pool Bronze Two Handed Battle Axe #5037 \| Dwarven Axe #13313 · XP 30000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00614

**Guard Mandin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Guard_Mandin.lua)

NPC candidates 68264

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | qglobals\["paladin\_epic"\] ~= nil and qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Guard_Mandin.lua#L5) Lately, Chessboard, Rumor, investigate, occurrences, happening, mountains, goblins · greeting, conflict · variable |

## I00615

**Hagbletha** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Hagbletha.lua)

**Inputs** · hail / hair / bring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Hagbletha.lua#L5) sitting, busy |
| event\_say · 6>7 | e.message:findi("hair") → player:IsTaskActive(4) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Hagbletha.lua#L8) \[bring\] · Silly, Dwarf, Someday, sometimes, though, comes, ruins, tries · request |
| event\_say · 10>11 | e.message:findi("bring") → player:IsTaskActive(4) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Hagbletha.lua#L12) Der, Firin, barbarians, barbarian, return, docks, hair · request, directions |
| event\_trade · 19>20 | player:IsTaskActivityActive(4,7) → ? #87543 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Hagbletha.lua#L21) Hagbletha, barbarian, coming, plucks, wanted, giant · request · variable • SummonItem ? #87542 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00616

**Horgram** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Horgram.lua)

**Inputs** · hail / gem / thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Horgram.lua#L5) stranger · greeting, question |
| event\_say · 6>7 | e.message:findi("gem") → player:IsTaskActive(4) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Horgram.lua#L8) \[thing\] · Alright, collect, geezer, gladly, thing, trade · request, question |
| event\_say · 10>11 | e.message:findi("thing") → player:IsTaskActive(4) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Horgram.lua#L12) Lady, Hagbletha's, connecting, canyons, dwarven, fairest, strands · directions, question |
| event\_trade · 19>20 | player:IsTaskActivityActive(4,8) → ? #87542 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Horgram.lua#L21) Horgram, anything, precious, entire, close, grabs • SummonItem ? #87541 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00617

**Jilsuia Lluarea** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Jilsuia_Lluarea.lua)

NPC candidates 68124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | ? #55270 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Jilsuia_Lluarea.lua#L6) Shelie, explains, covered, filth, note • [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Jilsuia_Lluarea.lua#L7) Bloodguard, Mummy, Wrappings, Mistmoore, Catacombs, protective, agonizing, nightmare, obviously, horrible · conflict • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Jilsuia_Lluarea.lua#L8) Don't, adventurer, surrounded, suppose, didn't, living · trade, question • [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Jilsuia_Lluarea.lua#L9) Dahdd, Jonne, South, Rivervale, Jilsua, continues, stuffing, herself, mumble, unless · request, directions, standing • QuestReward ? #55272 • SummonItem ? #55267 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00618

**Kandin Firepot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kandin_Firepot.lua)

NPC candidates 68109

**Inputs** · hail / what oil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kandin_Firepot.lua#L11) Don't, Careful, workin', slip, talk · warning, greeting |
| event\_say · 12 | e.message:findi("what oil") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kandin_Firepot.lua#L13) instructions, specially, recently, another, careful · request, warning • SummonItem Golem Sprocket #14319 |
| event\_trade · 22 | Note from Arantir #18169 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kandin_Firepot.lua#L23) Brother, Gabstik, possesions, bother's, greatest, powerful, shopping • Faction Truespirit #404 10 • set\_global "wizepicK", "1", 0, "F" |
| event\_trade · 27 | Green Oil #14349 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kandin_Firepot.lua#L28) Anyways, asking, didn't, reward, found, golem · request, gratitude, question • QuestReward Staff of Gabstik #14339 • SummonItem Note to Arantir #18168 • Faction Truespirit #404 30 • delete\_global "wizepicK" |
| event\_trade · 33>34 | qglobals\["wizepicK"\] ~= nil → Cazic's Skin #14332 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kandin_Firepot.lua#L35) Hold, mistletoe, firework, another, casing, forgot · request, question • SummonItem Kandin's Bag #14336 |
| event\_trade · 33>37 | qglobals\["wizepicK"\] ~= nil → Mistletoe Powder #14333 | QuestReward Staff of Gabstik #14339 • Faction Truespirit #404 30 |
| event\_trade · 33>40 | qglobals\["wizepicK"\] ~= nil → Kandin's Bag #14336 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kandin_Firepot.lua#L41) Arantir, anywhere, lantern, helped, you've, knows · request, question • SummonItem Note to Arantir #18168 • delete\_global "wizepicK" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00596

**Kanthuk Ogrebane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua)

NPC candidates 68066

**Inputs** · hail / Amstaf Trunolis / battle / courage / Ambreen / snowstorm / next / how / shelter / slumber / strange image

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L8) greeting |
| event\_say · 11>12 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("Amstaf Trunolis") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L13) \[battle\] · Amstaf, Trunolis, followed, friends, battle, others, sword · conflict |
| event\_say · 11>14 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("battle") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L15) \[courage\] · Amstaf, trembling, remember, wouldn't, charged, courage · conflict |
| event\_say · 11>16 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("courage") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L17) \[Ambreen\] · Ambreen, alongside, anything, continue, courage, across |
| event\_say · 11>18 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("Ambreen") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L19) \[snowstorm\] · Ambreen, Amstaf, Everfrost, seperated, snowstorm, crusades, another, control |
| event\_say · 11>20 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("snowstorm") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L21) \[next\] · unbearable, confines, quickly, became, caught |
| event\_say · 11>22 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("next") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L23) \[how\] · Suddenly, inevitable, clutching, accepted, against, dragged · conflict, question |
| event\_say · 11>24 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("how") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L25) \[shelter\] · Ambreen, surroundings, moments, shelter, frozen, ground |
| event\_say · 11>26 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("shelter") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L27) \[slumber\] · However, exhaustion, couldn't, deserted, freezing, location · request |
| event\_say · 11>28 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("slumber") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L29) \[strange image\] · Random, Amstaf, Ambreen's, convulsing, happened, swirling, thoughts, brought |
| event\_say · 11>30 | qglobals\["Kanthuk"\] ~= nil → e.message:findi("strange image") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L31) Amstaf, Ambreen, Llara, surronded, belonged, carrying, mention, pendant · request, directions, standing • SummonItem Pendant #2414 • delete\_global "Kanthuk" |
| event\_trade · 41 | Note to Kanthuk #2416 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Kanthuk_Ogrebane.lua#L42) \[Amstaf Trunolis\] · Ryshon, Sit, Amstaf, Trunolis, journey, friend, spoken, known, tired · directions • set\_global "Kanthuk", "ghoul", 0, "D30" • QuestReward exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00619

**Kroggl** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kroggl.lua)

NPC candidates 68126

**Inputs** · hail / problem / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kroggl.lua#L2) Mistmoore's, Catacombs, Struggles, Progeny, within |
| event\_say · 10 | e.message:findi("hail") | [L11 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kroggl.lua#L11) \[problem\] · Kroggl, Wayfarers, Vampires, Spooky, adventurers, problem, serious, friend, really · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kroggl.lua#L11) problem |
| event\_say · 12 | e.message:findi("problem") | [L13 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kroggl.lua#L13) \[interested\] · Kroggl, Mistmoore's, Catacombs, Mayong's, Scions, Trueborn, interested, struggles, monsters, powerful, kiddies · hunt, question · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kroggl.lua#L13) interested |
| event\_say · 14 | e.message:findi("interested") | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Kroggl.lua#L15) Kroggl, Smash, vampires, mercy, says · variable |

## I00620

**Margyl Darklin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Margyl_Darklin.lua)

NPC candidates 68202, 68033

See the source for control flow or shared behavior.

## I00634

**orc centurion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/orc_centurion.lua)

NPC candidates 68190

See the source for control flow or shared behavior.

## I00635

**orc pawn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/orc_pawn.lua)

NPC candidates 68263

See the source for control flow or shared behavior.

## I00636

**orc runner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/orc_runner.lua)

NPC candidates 68223

See the source for control flow or shared behavior.

## I00621

**Peg Leg** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Peg_Leg.lua)

NPC candidates 68201, 68032, 68161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lesser\_spirit · 68251, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00622

**Qued** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Qued.lua)

NPC candidates 68062, 68159, 68216

Source text matches [T00317](../../zones/butcher/t-butcher.md#t00317). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00623

**Rokaon Sternheart** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Rokaon_Sternheart.lua)

Empty file. No dialogue inferred.

## I00624

**Savil Tranquilsong** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Savil_Tranquilsong.lua)

Empty file. No dialogue inferred.

## I00625

**Signus Boran** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Signus_Boran.lua)

NPC candidates 68048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "timeofday", 3\*1000 |
| event\_timer · 8>12 | e.timer=="timeofday" → (zone\_time\["zone\_hour"\] \< 6 or zone\_time\["zone\_hour"\] \>= 21) and level \< 70 | SetLevel 70 |
| event\_timer · 8>17 | e.timer=="timeofday" → (zone\_time\["zone\_hour"\] \>= 6 and zone\_time\["zone\_hour"\] \< 21) and level == 70 | SetLevel 35 |
| event\_death · 27 | spawn\_vamp==1 | spawn2 ##Signus\_Boran · 68266, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00626

**Siltria Marwind** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Siltria_Marwind.lua)

NPC candidates 68075

**Inputs** · Hail / interested / mail \| deliver \| interested \| kelethin / deliver \| kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Siltria_Marwind.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("interested") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Siltria_Marwind.lua#L6) \[deliver / to Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 7 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("kelethin") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Siltria_Marwind.lua#L8) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 9 | e.message:findi("deliver") or e.message:findi("kelethin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Siltria_Marwind.lua#L10) Jakum, Webdancer, compensate, trouble, letter, guild, bard · request, directions • SummonItem Bardic Letter (Kelethin) #18160 |

## I00627

**Soulbinder Tania** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Soulbinder_Tania.lua)

NPC candidates 68136

See the source for control flow or shared behavior.

## I00597

**Translocator Fithop** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Translocator_Fithop.lua)

NPC candidates 68135

See the source for control flow or shared behavior.

## I00598

**Translocator Gethia** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Translocator_Gethia.lua)

NPC candidates 68134

See the source for control flow or shared behavior.

## I00599

**Translocator Stumpeh** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/%2523Translocator_Stumpeh.lua)

See the source for control flow or shared behavior.

## I00628

**Vedico Windwisper** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Vedico_Windwisper.lua)

NPC candidates 68115

**Inputs** · Hail / shoddy service / giant cyclops

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Vedico_Windwisper.lua#L4) complain, service, master, shoddy, port · greeting, question · variable |
| event\_say · 6 | e.message:findi("shoddy service") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Vedico_Windwisper.lua#L7) Freeport, Someone, attacked, cyclops, playing, sailing, answer |
| event\_say · 9 | e.message:findi("giant cyclops") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Vedico_Windwisper.lua#L10) disappeared, snatched, cyclops, rushing, pretty |
| event\_trade · 16 | Alluring Horn #20530 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Vedico_Windwisper.lua#L17) cyclops, special, thought, always, debt · directions, question · variable • [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Vedico_Windwisper.lua#L18) Forpar, unfortunatly, instrument, deliver, looking, reaches · request, directions, question • SummonItem Note to Forpar Fizfla #20378 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00629

**Vual Stoutest** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Vual_Stoutest.lua)

Empty file. No dialogue inferred.

## I00630

**Walnan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Walnan.lua)

NPC candidates 68087

**Inputs** · hail / search of the truth / come to learn / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Walnan.lua#L7) Hallo, Walnan, elementalist, sometimes, summoner, wanderer, teacher · question · variable |
| event\_say · 9 | e.message:findi("search of the truth") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Walnan.lua#L10) Power, Elements, Magi'kot, understand, handle, people, reveal, learn · directions, question |
| event\_say · 12 | e.message:findi("come to learn") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Walnan.lua#L13) Magi'kot, Summoning, elementalist, knowledge, infinite, powerful, further · question |
| event\_say · 15 | e.message:findi("no") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Walnan.lua#L16) Magi'kot, Even, Gather, Power, Earth, Fire, Next, Wind, Finally, Water, Sarnak, Elements, elementalists, corrupted · request, directions |
| event\_trade · 23 | Power of Fire #28036 + Power of Wind #28037 + Power of Earth #28038 + Power of Water #28039 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/butcher/Walnan.lua#L24) Summoning, Continue, Ocean, Tears, Akksstaf, Magi'kot, Hurry, elements, fortress, surround, derived, journey · directions · variable • SummonItem Power of the Elements #28031 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


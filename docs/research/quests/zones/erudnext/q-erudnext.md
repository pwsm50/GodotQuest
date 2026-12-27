# Erudin · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a diseased shark](#q00988) · [Beth Breadmaker](#q00939) · [Breya Nostulia](#q00940) · [Camin](#q00941) · [Cipse Tospyr](#q00942) · [Collier](#q00943) · [Depnar Bulrious](#q00944) · [Dleria Mausrel](#q00945) · [Galbasi Weaver](#q00946) · [Gans Paust](#q00947) · [Geoard Bluehawk](#q00948) · [Golden Maiden](#q00949) · [Helia BlueHawk](#q00950) · [Illithi Nollith](#q00951) · [Jras Solsier](#q00952) · [Laoni Reista](#q00953) · [Leraena Shelyrak](#q00954) · [Lumi Stergnon](#q00955) · [Nolusia Finharn](#q00956) · [Phloatin Highbrow](#q00957) · [player](#q00989) · [Raine Beteria](#q00958) · [Rarnan Lapice](#q00959) · [Reklon Gnallen](#q00960) · [Reko Saltamer](#q00961) · [Sabrina](#q00962) · [Sea King](#q00963) · [Sentinel Adrial](#q00964) · [Sentinel Aegeo](#q00965) · [Sentinel Belario](#q00966) · [Sentinel Cymbelin](#q00967) · [Sentinel Demitri](#q00968) · [Sentinel Gressio](#q00969) · [Sentinel Malvol](#q00970) · [Sentinel Mercutil](#q00971) · [Sentinel Phylos](#q00972) · [Sentinel Polix](#q00973) · [Sentinel Silvis](#q00974) · [Sentinel Tybal](#q00975) · [Sentinel Ursulo](#q00976) · [Sentinel Venci](#q00977) · [Sinnkin Highbrow](#q00978) · [Soulbinder Altira Mamar](#q00979) · [Stofo Olan](#q00980) · [Tiam Khonsir](#q00981) · [Ticar Lorestring](#q00982) · [Tol Nicelot](#q00983) · [Tomekeeper Danl](#q00984) · [Vynon Estaliun](#q00985) · [Weligon Steelherder](#q00986) · [Weltria Ostriss](#q00987)

## Q00988

**a diseased shark** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/a_diseased_shark.lua)

NPC candidates 24120

Source text matches [T00835](../../zones/erudnext/t-erudnext.md#t00835). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00939

**Beth Breadmaker** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Beth_Breadmaker.lua)

NPC candidates 24059

**Inputs** · hail

Source text matches [T00786](../../zones/erudnext/t-erudnext.md#t00786). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00940

**Breya Nostulia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Breya_Nostulia.lua)

NPC candidates 24055

**Inputs** · hail / tiam sent me \| instrument \| other item / tiam sent me / instrument / other item

Source text matches [T00787](../../zones/erudnext/t-erudnext.md#t00787). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00941

**Camin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Camin.lua)

NPC candidates 24004

**Inputs** · hail / What are you searching for

Source text matches [T00788](../../zones/erudnext/t-erudnext.md#t00788). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00942

**Cipse Tospyr** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Cipse_Tospyr.lua)

NPC candidates 24046

**Inputs** · hail / bind wounds / cure disease / cure poison

Source text matches [T00789](../../zones/erudnext/t-erudnext.md#t00789). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00943

**Collier** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Collier.lua)

NPC candidates 24102

**Inputs** · hail / proposition / special weapon treatment

Source text matches [T00790](../../zones/erudnext/t-erudnext.md#t00790). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00944

**Depnar Bulrious** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Depnar_Bulrious.lua)

NPC candidates 24064

**Inputs** · hail / joined

Source text matches [T00791](../../zones/erudnext/t-erudnext.md#t00791). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00945

**Dleria Mausrel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua)

NPC candidates 24050

**Inputs** · Hail / new priest \| protect the depth \| convert fishermen in qeynos / new priest / protect the depth / convert fishermen in qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L3) \[new priest\] · Deepwater, Temple, Prexus, presence, smiling, appear, priest, within · greeting |
| event\_say · 4>5>6 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("new priest") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L7) \[convert fishermen in Qeynos / protect the depths\] · Qeynos, requesting, fishermen, suspected, training, convert |
| event\_say · 4>5>8 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("protect the depth") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L9) Erud's, Crossing, Destroy, Ocean, Lord, Fill, Prexus, inhabiting, combine, rotting, zombies, depths · request, hunt, directions • SummonCursorItem Empty Bag #17939 |
| event\_say · 4>5>11 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("convert fishermen in qeynos") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L12) Qeynos, Ask, Prexus, blessing, rewarded, convert, journey, willing · request, directions, question |
| event\_say · 4>14 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L15) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 4>16 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → otherwise | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L17) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 100 and Snapped Pole #13922 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L26) Soon, Ocean, Lord, continue, training, yourself, distant, sitting · gratitude • Faction Deepwater Knights #242 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Raw-hide Sleeves #2144 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Backpack #17005 · XP 4000 · coin 0c math.random(20)s math.random(10)g 0p |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= 100 and Bag of Zombie Flesh #13880 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Dleria_Mausrel.lua#L33) Peeuww, Prexus, Soon, certainly, advance, dangers, greater, lurking · gratitude • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Raw-hide Sleeves #2144 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Backpack #17005 \| Spell: True North #15205 \| Spell: Cure Poison #15203 \| Spell: Divine Aura #15207 \| Spell: Flash of Light #15201 \| Spell: Lull #15208 \| Spell: Spook the Dead #15209 · XP 4000 · coin 0c math.random(20)s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00946

**Galbasi Weaver** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Galbasi_Weaver.lua)

NPC candidates 24075

**Inputs** · hail / woven platinum / method / infused silk / celestial temper / steelweave / special thread

Source text matches [T00793](../../zones/erudnext/t-erudnext.md#t00793). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00947

**Gans Paust** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Gans_Paust.lua)

NPC candidates 24063

**Inputs** · hail / your brother / check on him

Source text matches [T00794](../../zones/erudnext/t-erudnext.md#t00794). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00948

**Geoard Bluehawk** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Geoard_Bluehawk.lua)

NPC candidates 24068

**Inputs** · hail / about a Erud's Tonic / have some Erud's Tonic / Vasty Deep

Source text matches [T00795](../../zones/erudnext/t-erudnext.md#t00795). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00949

**Golden Maiden** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Golden_Maiden.lua)

NPC candidates 773

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 13 | e.wp == 7 | signal Sabrina · 24056, 1 |
| event\_waypoint\_arrive · 15 | e.wp == 8 | signal Sabrina · 24056, 2 • signal Reko\_Saltamer · 24085, 1 |
| event\_waypoint\_arrive · 18 | e.wp == 10 | spawn\_condition "erudnext", 1, 0 • spawn\_condition "erudnext", 2, 0 |
| callback 23 · 18 | e.wp == 10 | Signal 2 |
| callback 35 · 18 | e.wp == 10 | MovePC 98, 2337, 418, -22, -1 |

## Q00950

**Helia BlueHawk** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Helia_BlueHawk.lua)

NPC candidates 24067

**Inputs** · hail

Source text matches [T00797](../../zones/erudnext/t-erudnext.md#t00797). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00951

**Illithi Nollith** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Illithi_Nollith.lua)

NPC candidates 24036

**Inputs** · hail / testament of vanear

Source text matches [T00798](../../zones/erudnext/t-erudnext.md#t00798). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00952

**Jras Solsier** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Jras_Solsier.lua)

NPC candidates 24043

**Inputs** · hail / protect the peace \| catch the poachers / protect the peace / catch the poachers

Source text matches [T00799](../../zones/erudnext/t-erudnext.md#t00799). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00953

**Laoni Reista** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Laoni_Reista.lua)

NPC candidates 24054

**Inputs** · hail / new knight / assist.\* cleansing.\* ocean

Source text matches [T00800](../../zones/erudnext/t-erudnext.md#t00800). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00954

**Leraena Shelyrak** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua)

NPC candidates 24081

**Inputs** · hail / guild coin / kobold shaman \| slay \| powerful \| greater kobold / kobold shaman / slay / powerful / greater kobold / ready to advance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L4) \[kobold shamans\] · Leraena, Shelyrak, Temple, Divine, Light, Inside, Introduce, Together, priestesses, disruptive, influences, overseer, paladins · directions, greeting |
| event\_say · 2>5>6 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 100 | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L7) Remember, currency, course, form • SummonCursorItem Peacekeeper Token #13989 |
| event\_say · 2>5>9 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L10) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 2>5>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("guild coin") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L12) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_say · 2>14>15>16 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("kobold shaman") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L17) \[slay the kobold shaman\] · Since, primitive, compared, superior, ability, granted · hunt |
| event\_say · 2>14>15>18 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("slay") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L19) Toxxulia, Cut, require, shamans, kobold, return, temple · request, directions |
| event\_say · 2>14>15>20 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("powerful") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L21) necklaces, obviously, ability, collect, greater · request • SummonCursorItem Small Embroidered Sack #17090 |
| event\_say · 2>14>15>23 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("greater kobold") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L24) Warrens, Place, Quellious, influence, initiate, blessed, greater, kobolds · request • SummonCursorItem Small Embroidered Sack #17090 |
| event\_say · 2>14>27 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L28) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 2>14>29 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → otherwise | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L30) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_say · 2>32 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("ready to advance") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L33) Kobolds, Warrens, High, Shaman, reasoning, devotion, beloved, shamans, ceases · request |
| event\_say · 35>36 | otherwise → e.message:findi("hail") | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L37) Leraena, Shelyrak, Temple, Divine, Light, Inside, Introduce, priestesses, overseer, paladins, yourself, priests · directions, greeting |
| event\_say · 35>38>39 | otherwise → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 100 | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L40) Remember, currency, course, form • SummonCursorItem Peacekeeper Token #13989 |
| event\_say · 35>38>42 | otherwise → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 0 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L43) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 35>38>44 | otherwise → e.message:findi("guild coin") → otherwise | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L45) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_trade · - | — | [L53 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L53) Rolfron, Zek, Quellious, translations, hieroglyph, disciple, doctrine, require |
| event\_trade · - | — | [L54 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L54) instructed, return, three, paws · request |
| event\_trade · 56 | A tattered note #18723 | [L57 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L57) Temple, Divine, Light, Serve, Quellious, Lumi, Stergnon, welcome, guild, tunic, task · greeting • Faction Peace Keepers #298 100 • Faction High Council of Erudin #266 25 • Faction Heretics #265 -25 • QuestReward Faded Silver Tunic\* #13546 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 63 | player:GetFaction(NPC) \< 5 and Odd Cold Iron Necklace #14585 | [L64 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L64) Erudin, Freeport, Glyssa, Sonshaw, Disciple, Symbol, Quellious, documentation, knowledgeable, hieroglyphic, shamanistic, discovered · request • QuestReward Sealed Parchment #1772 + Odd Cold Iron Necklace #14585 |
| event\_trade · 66 | rolled up strip of cloth #2049 | [L67 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L67) Stonebrunt, Mountains, Erudin, High, Council, immediately, important, alliance, services, indeed · gratitude • Faction Peace Keepers #298 2 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward none · XP 1000 · coin math.random(10)c math.random(5)s 0g 0p |
| event\_trade · 73 | player:GetFaction(NPC) \< 5 and Embroidered Bag of Bone Necklaces #14582 | [L74 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L74) \[greater kobold shaman\] · Initiate, Symbol, Quellious, unfamiliar, hindering, necklaces, markings, greater · request • Faction Peace Keepers #298 25 • Faction High Council of Erudin #266 6 • Faction Heretics #265 -6 • QuestReward Initiate Symbol of Quellious #1564 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 80 | player:GetFaction(NPC) \< 5 and Odd Kobold Paw #13883 + Odd Kobold Paw #13883 + Odd Kobold Paw #13883 | [L81 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L81) \[more powerful kobold shamen\] · Fine, Unfortunatly, Continue, Quellious, underlings, powerful, recently, another, learned · gratitude • Faction Peace Keepers #298 20 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -5 • QuestReward pool Spell: Cure Disease #15213 \| Spell: Holy Armor #15011 \| Spell: Cure Blindness #15212 \| Spell: Gate #15036 \| Spell: Stun #15216 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 87 | player:GetFaction(NPC) \< 5 and Embroidered Bag of Bronze Symbols #14583 + Initiate Symbol of Quellious #1564 | [L89 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L89) \[ready to advance\] · Disciple, Tranquil, commendable, devotions, advance, another, service · request • Faction Peace Keepers #298 30 • Faction High Council of Erudin #266 7 • Faction Heretics #265 -7 • QuestReward Disciple Symbol of Quellious #1565 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 94 | player:GetFaction(NPC) \< 5 and Hieroglyph Translations #1780 + An encrypted document #1781 + Disciple Symbol of Quellious #1565 | [L95 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Leraena_Shelyrak.lua#L95) Regent, Peacekeepers, information, hopefully, disciple, kobolds', religion • Faction Peace Keepers #298 70 • Faction High Council of Erudin #266 17 • Faction Heretics #265 -17 • QuestReward Regent Symbol of Quellious #1566 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00955

**Lumi Stergnon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua)

NPC candidates 24047

**Inputs** · hail / new acolyte of peace \| retrieve the peacekeeper staffs \| battle the undead \| important missions \| track down the staff / new acolyte of peace / retrieve the Peacekeeper staffs / battle the undead / important missions / track down the staff / here to pay homage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L5) \[new acolyte of peace / here to pay homage\] · Peace, tranquility, acolyte, homage, child · trade, question · variable |
| event\_say · 6>7>8 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("new acolyte of peace") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L9) \[Retrieve the Peacekeeper staffs / battle the undead\] · Quellious, Which, Retrieve, Peacekeeper, members, ranking, battle, duties, higher · question |
| event\_say · 6>7>10 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("retrieve the Peacekeeper staffs") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L11) Toxxulia, Forest, Emil, Parsini, woodworker, returned, temple, staff, note · request • SummonCursorItem a sealed letter #18833 |
| event\_say · 6>7>13 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("battle the undead") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L14) Toxxulia, Forest, Quellious, quellious', creatures, sightings, combined, increase · request • SummonCursorItem Box For Bones #17941 |
| event\_say · 6>7>16 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("important missions") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L17) \[track down the staff\] · High, Guard, learned, priests, require, skilled, battle |
| event\_say · 6>7>18 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("track down the staff") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L19) High, Hold, Guard, Highpass, mercenaries, mountain, attempt, believe, missing · request, directions |
| event\_say · 6>21 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L22) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 6>23 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L24) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_say · 26 | e.message:findi("here to pay homage") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L27) prayers, respect, silent, temple, keep |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and A Box of Bones #13882 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L36) Continue, eradication, skeletons', fabulous, creates, origins · request, directions • Faction Peace Keepers #298 10 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 • QuestReward pool Backpack #17005 \| Belt Pouch #17002 \| Hematite #10018 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Rusty Mace #6011 \| Rusty Morning Star #6016 \| Spell: Cure Poison #15203 \| Spell: Divine Aura #15207 \| Spell: Flash of Light #15201 \| Spell: Lull #15208 \| Spell: Spook the Dead #15209 |
| event\_trade · 43 | Peacekeeper Staff #13816 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Lumi_Stergnon.lua#L44) \[important missions\] · Soon, important, missions, neophyte, supplies, harmony • Faction Peace Keepers #298 10 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 • QuestReward pool Backpack #17005 \| Belt Pouch #17002 \| Hematite #10018 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Rusty Mace #6011 \| Rusty Morning Star #6016 \| Worn Great Staff #6012 \| Tattered Wristbands #2109 \| Tattered Skullcap #2101 \| Patchwork Cloak #2106 · XP 2500 · coin math.random(20)c m |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00956

**Nolusia Finharn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua)

NPC candidates 24003

**Inputs** · hail / moodoro / flynn / vasty deep / business / doppelganger / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L4) Somewhere, beautiful, business, another, evening, imagine · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("moodoro") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L10) \[Flynn\] · Moodoro, Finharn, Flynn, Merrington, accursed, halfling, brother, named |
| event\_say · 8>11 | e.message:findi("moodoro") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("flynn") → player:GetFactionValue(NPC) \>= -100 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L16) \[Vasty Deep / business\] · Flynn, Merrington, Vasty, Deep, business, stealing, brother, selling, started · directions |
| event\_say · 14>17 | e.message:findi("flynn") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("vasty deep") → player:GetFactionValue(NPC) \>= -100 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L22) Vasty, Deep, Norrath, magical, course, obtain, trying, waters |
| event\_say · 20>23 | e.message:findi("vasty deep") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("business") → player:GetFactionValue(NPC) \>= -100 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L28) \[doppelganger\] · Flynn, Moodoro, Qeynos, Eventually, doppelganger, delivering, replacing, sentenced, caught · conflict |
| event\_say · 26>29 | e.message:findi("business") → otherwise | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("doppelganger") → player:GetFactionValue(NPC) \>= -100 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L34) \[help\] · Moodoro, Qeynos, Unfortunately, Flynn, High, Council, doppelganger's, guildmaster, esophagus, innards, somehow · directions, question |
| event\_say · 32>35 | e.message:findi("doppelganger") → otherwise | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 38>39 | e.message:findi("help") → player:GetFactionValue(NPC) \>= -100 | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L40) Flynn, carefully, container, brother, poison, carry · directions |
| event\_say · 38>41 | e.message:findi("help") → otherwise | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L42) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 50 | Eruds Tonic #13118 | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L51) Flynn, bottle, label, proof, slide, deed · request • Faction Craftkeepers #231 20 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -3 • Faction High Guard of Erudin #267 3 • QuestReward Eruds Tonic #13122 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 58 | Label of Erud's Tonic #13123 | [L59 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Nolusia_Finharn.lua#L59) Fantastic, Master, Lanken, manipulating, assured, brother, finding, better • Faction Craftkeepers #231 30 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -4 • Faction High Guard of Erudin #267 4 • QuestReward pool Eruds Tonic #13122 \| Rusty Long Sword #5019 \| Splintering Club #6017 \| Rusty Scimitar #5021 \| Rusty Short Sword #5013 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00957

**Phloatin Highbrow** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Phloatin_Highbrow.lua)

NPC candidates 24039

**Inputs** · hail / not a sailor / sinnkin

Source text matches [T00804](../../zones/erudnext/t-erudnext.md#t00804). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00989

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/player.lua)

Source text matches [T00836](../../zones/erudnext/t-erudnext.md#t00836). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00958

**Raine Beteria** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Raine_Beteria.lua)

NPC candidates 24021

**Inputs** · hail

Source text matches [T00805](../../zones/erudnext/t-erudnext.md#t00805). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00959

**Rarnan Lapice** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Rarnan_Lapice.lua)

NPC candidates 24048

**Inputs** · hail / cleric of Quellious

Source text matches [T00806](../../zones/erudnext/t-erudnext.md#t00806). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00960

**Reklon Gnallen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Reklon_Gnallen.lua)

NPC candidates 24044

**Inputs** · hail / seek knowledge / seek atonement / temple of peace / paladins / remain vigilant / outcast / fallen from grace / stories / peasant woman / sacrifice

Source text matches [T00807](../../zones/erudnext/t-erudnext.md#t00807). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00961

**Reko Saltamer** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Reko_Saltamer.lua)

NPC candidates 24085, 24118

Source text matches [T00808](../../zones/erudnext/t-erudnext.md#t00808). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00962

**Sabrina** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sabrina.lua)

NPC candidates 24056

Source text matches [T00809](../../zones/erudnext/t-erudnext.md#t00809). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00963

**Sea King** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sea_King.lua)

NPC candidates 772

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 13 | e.wp == 7 | signal Sabrina · 24056, 1 |
| event\_waypoint\_arrive · 15 | e.wp == 8 | signal Sabrina · 24056, 2 • signal Reko\_Saltamer · 24085, 1 |
| event\_waypoint\_arrive · 18 | e.wp == 10 | spawn\_condition "erudnext", 1, 0 • spawn\_condition "erudnext", 2, 0 |
| callback 23 · 18 | e.wp == 10 | Signal 1 |
| callback 35 · 18 | e.wp == 10 | MovePC 98, 2337, 418, -22, -1 |

## Q00964

**Sentinel Adrial** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Adrial.lua)

NPC candidates 24094

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00811](../../zones/erudnext/t-erudnext.md#t00811). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00965

**Sentinel Aegeo** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Aegeo.lua)

NPC candidates 24091

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00812](../../zones/erudnext/t-erudnext.md#t00812). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00966

**Sentinel Belario** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Belario.lua)

NPC candidates 24093

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00813](../../zones/erudnext/t-erudnext.md#t00813). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00967

**Sentinel Cymbelin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Cymbelin.lua)

NPC candidates 24089

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00814](../../zones/erudnext/t-erudnext.md#t00814). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00968

**Sentinel Demitri** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Demitri.lua)

NPC candidates 24073

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00815](../../zones/erudnext/t-erudnext.md#t00815). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00969

**Sentinel Gressio** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Gressio.lua)

NPC candidates 24086

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00816](../../zones/erudnext/t-erudnext.md#t00816). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00970

**Sentinel Malvol** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Malvol.lua)

NPC candidates 24088

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00817](../../zones/erudnext/t-erudnext.md#t00817). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00971

**Sentinel Mercutil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Mercutil.lua)

NPC candidates 24092

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00818](../../zones/erudnext/t-erudnext.md#t00818). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00972

**Sentinel Phylos** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Phylos.lua)

NPC candidates 24077

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00819](../../zones/erudnext/t-erudnext.md#t00819). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00973

**Sentinel Polix** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Polix.lua)

NPC candidates 24082

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00820](../../zones/erudnext/t-erudnext.md#t00820). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00974

**Sentinel Silvis** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Silvis.lua)

NPC candidates 24083

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00821](../../zones/erudnext/t-erudnext.md#t00821). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00975

**Sentinel Tybal** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Tybal.lua)

NPC candidates 24087

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00822](../../zones/erudnext/t-erudnext.md#t00822). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00976

**Sentinel Ursulo** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Ursulo.lua)

NPC candidates 24090

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00823](../../zones/erudnext/t-erudnext.md#t00823). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00977

**Sentinel Venci** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sentinel_Venci.lua)

NPC candidates 24069

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

Source text matches [T00824](../../zones/erudnext/t-erudnext.md#t00824). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00978

**Sinnkin Highbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sinnkin_Highbrow.lua)

NPC candidates 24038

**Inputs** · hail / erud's tonic / phloatin / kiss

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sinnkin_Highbrow.lua#L3) Don't, currently, bookworm, forever, scholar, working · greeting, question |
| event\_say · 4 | e.message:findi("erud's tonic") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sinnkin_Highbrow.lua#L5) Erud's, Tonic, concern, none |
| event\_say · 6 | e.message:findi("phloatin") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sinnkin_Highbrow.lua#L7) Phloatin, Highbrow, grogging, brother, spends |
| event\_say · 8 | e.message:findi("kiss") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sinnkin_Highbrow.lua#L9) question • attack player.Name |
| event\_trade · 17 | Innoruuk's Kiss of Death #13121 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Sinnkin_Highbrow.lua#L18) Maybe, figured, library, genius, giving, inside · request • Faction Erudite Citizen (Race) #694 5 • QuestReward Eruds Tonic #13118 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00979

**Soulbinder Altira Mamar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Soulbinder_Altira_Mamar.lua)

NPC candidates 24035

**Inputs** · Hail / bind my soul

Source text matches [T00826](../../zones/erudnext/t-erudnext.md#t00826). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00980

**Stofo Olan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Stofo_Olan.lua)

NPC candidates 24013

**Inputs** · hail / discover / material / teacher / ink of the dark / mechanical pen / white paper

Source text matches [T00827](../../zones/erudnext/t-erudnext.md#t00827). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00981

**Tiam Khonsir** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Tiam_Khonsir.lua)

NPC candidates 24053

**Inputs** · hail / yes / come.\* serve our lord / quest of greater importance / harpoon no more

Source text matches [T00828](../../zones/erudnext/t-erudnext.md#t00828). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00982

**Ticar Lorestring** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Ticar_Lorestring.lua)

NPC candidates 24097

**Inputs** · hail / mail \| deliver \| Qeynos / interested / deliver \| Qeynos

Source text matches [T00829](../../zones/erudnext/t-erudnext.md#t00829). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00983

**Tol Nicelot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Tol_Nicelot.lua)

NPC candidates 24037

**Inputs** · hail / moodoro / nolusia

Source text matches [T00830](../../zones/erudnext/t-erudnext.md#t00830). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00984

**Tomekeeper Danl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Tomekeeper_Danl.lua)

NPC candidates 24034

**Inputs** · hail / rare find / lheao

Source text matches [T00831](../../zones/erudnext/t-erudnext.md#t00831). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00985

**Vynon Estaliun** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Vynon_Estaliun.lua)

NPC candidates 24045

**Inputs** · hail / desire to face fear

Source text matches [T00832](../../zones/erudnext/t-erudnext.md#t00832). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00986

**Weligon Steelherder** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Weligon_Steelherder.lua)

NPC candidates 24065

**Inputs** · hail / deepwater task / peacekeeper.\* staff / prove allegiance.\* erudin / ocean protection / hunt.\* diseased shark / collect.\* pearls.\* odus / honored member / harpoon no more / deepwater harpoon

Source text matches [T00833](../../zones/erudnext/t-erudnext.md#t00833). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00987

**Weltria Ostriss** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnext/Weltria_Ostriss.lua)

NPC candidates 24017

**Inputs** · hail / am capable

Source text matches [T00834](../../zones/erudnext/t-erudnext.md#t00834). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


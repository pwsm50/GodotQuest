# Dagnor's Cauldron · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Captain Klunga](#t00443) · [Conium Darkblade](#t00444) · [Elmion Hendrys](#t00445) · [Ghilanbiddle Nylwadil](#t00446) · [Jinalis Andir](#t00447) · [Llara](#t00442) · [Nyrien Lyrdarniel](#t00448) · [Sigan Ilbirkun](#t00449)

## T00443

**Captain Klunga** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Captain_Klunga.lua)

NPC candidates 70072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "playdead", 1000 |
| event\_timer · 6 | e.timer == "playdead" | SetAppearance 3 • stop\_timer "playdead" • set\_timer "depop", 3600000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_trade · 19 | Abandoned Orc Shovel #12278 | stop\_timer "depop" • start 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00444

**Conium Darkblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua)

NPC candidates 70002

**Inputs** · hail / wasp poison / who once owned it / top of the world

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua#L3) \[wasp poison\] · Conium, Darkblade, Often, Fewer, treasure, shadows, leader, poison, guild · directions, question |
| event\_say · 4 | e.message:findi("wasp poison") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua#L5) Giant, 30, Gold, interest, precious, provide, supreme, insect · trade, question |
| event\_say · 6 | e.message:findi("who once owned it") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua#L7) Top, World, separated, nameless, printed, remains, battle · trade |
| event\_say · 8 | e.message:findi("top of the world") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua#L9) High, Top, World, adventuring, specializes, additions, community, imported · directions |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua#L15) 30, coins, cross, giant, three, venom · trade |
| event\_trade · 17 | Giant Wasp Venom Sac #13260 + Giant Wasp Venom Sac #13260 + Giant Wasp Venom Sac #13260 + gold 30 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua#L18) giant, venom, evil, wasp • QuestReward Giant Wasp Venom #14024 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 20 | a sealed note #18955 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Conium_Darkblade.lua#L21) \[one who once owned it\] · Lon, Unfortunately, allegiance, dungeon, skilled, middle, temple · request, conflict • QuestReward never stop chopping #12366 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00445

**Elmion Hendrys** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Elmion_Hendrys.lua)

NPC candidates 70005

**Inputs** · hail / wounded by the beast / faldor hendrys

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | fac \< 7 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Elmion_Hendrys.lua#L6) \[been wounded by the beasts\] · wounded, beasts, region, rest · question |
| event\_say · 4>7 | fac \< 7 → e.message:findi("wounded by the beast") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Elmion_Hendrys.lua#L8) \[need to be healed\] · Nyrien, healed, inform, speak |
| event\_say · 4>9 | fac \< 7 → e.message:findi("faldor hendrys") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Elmion_Hendrys.lua#L10) Faldor, Hendrys, Qeynos, ancestry, thieves', brother, decided, finding · directions, question |
| event\_say · 12 | otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Elmion_Hendrys.lua#L13) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_signal · - | — | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Elmion_Hendrys.lua#L18) Pipe, Ghil, adventurer, quarrel, down |

## T00446

**Ghilanbiddle Nylwadil** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua)

NPC candidates 70007

**Inputs** · hail / chalice of conquest / lost soul / raise klunga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | fac \< 7 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L6) Trying, Expecting, Bah, business, battles, fight, keep, safe · question |
| event\_say · 4>7 | fac \< 7 → e.message:findi("chalice of conquest") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L8) \[lost soul\] · Looking, chalice, weather, ground, can't, taste · question |
| event\_say · 4>9 | fac \< 7 → e.message:findi("lost soul") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L10) \[raise Klunga\] · Captain, Klunga, Unfortunately, Norrath, somewhere, territory, chalice, buried, happen |
| event\_say · 4>11 | fac \< 7 → e.message:findi("raise klunga") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L12) Captain, Klunga, 100, Hehe, important, gnome's, portion, living, blood · trade, conflict, question |
| event\_say · 14 | otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L15) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L21) Klunga's, 100, resurrection, article, along, blood, coins · trade, conflict |
| event\_trade · 23 | Klunga's Bracelet #12280 + Blood Stained Note #18946 + gold 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L24) Biggily, Raise, Bamm, Okay, somewhere, mention, didn't, shovel, stinky · request, directions, question • Faction Eldritch Collective #245 5 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • QuestReward none · XP 18000 · coin 0c 0s 0g 0p • unique\_spawn Captain\_Klunga · 70072, 0, 0, -2133, -726, 156, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Ghilanbiddle_Nylwadil.lua#L38) goblins, chance, stands, within, alive |
| event\_signal · - | — | signal Elmion\_Hendrys · 70005, 5 |

## T00447

**Jinalis Andir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Jinalis_Andir.lua)

NPC candidates 70028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Jinalis_Andir.lua#L3) Jinalis, Elements, Element, Water, Air, Earth, Fire, Prime, Magi'kot, Staff, Elemental, Mastery, Kedge, Tears · request, conflict · variable |
| event\_trade · 10 | Staff of Elemental Mastery: Water #11569 + Tears of Erollisi #28040 + Rain of Karana #28041 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Jinalis_Andir.lua#L11) Element, manipulate, surrounds, control, needed, guard · request • QuestReward Element of Water #28006 · XP 3000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00442

**Llara** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua)

NPC candidates 70043

**Inputs** · kanthuk / amstaf / unusual / learn / see / ruathey

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | qglobals\["Llara"\] ~= nil → e.message:findi("kanthuk") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua#L8) \[Amstaf\] · Amstaf · directions |
| event\_say · 6>9 | qglobals\["Llara"\] ~= nil → e.message:findi("amstaf") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua#L10) \[unusual\] · Amstaf, Ever, together, unusual, always, child, known |
| event\_say · 6>11 | qglobals\["Llara"\] ~= nil → e.message:findi("unusual") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua#L12) \[learned\] · Amstaf, encounter, wandering, dismiss, growing, learned |
| event\_say · 6>13 | qglobals\["Llara"\] ~= nil → e.message:findi("learn") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua#L14) \[seen\] · Amstaf, Its, Amstaf's, snowstorm, remember, younger, dreamt, friend |
| event\_say · 6>15 | qglobals\["Llara"\] ~= nil → e.message:findi("see") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua#L16) \[Ruathey\] · Amstaf, Walnan, Orb, Magi, Ruathey, desperation, understand, situation, anything, rambling · directions |
| event\_say · 6>17 | qglobals\["Llara"\] ~= nil → e.message:findi("ruathey") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua#L18) Ruathey, Though, Amstaf, people's, ability, believe, finding, recover · request, directions • SummonCursorItem Note to Ruathey #2417 • delete\_global "Llara" |
| event\_trade · 28 | A Pendant #2414 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/%23Llara.lua#L29) Amstaf, belongs · question • QuestReward none · XP 500 · coin 0c 0s 0g 0p • set\_global "Llara", "ghoul", 0, "D30" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00448

**Nyrien Lyrdarniel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Nyrien_Lyrdarniel.lua)

NPC candidates 70006

**Inputs** · hail / healed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | fac \< 7 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Nyrien_Lyrdarniel.lua#L6) Tunare, dangers, depart, friend, watch, camp · greeting • signal Ghilanbiddle\_Nylwadil · 70007, 5 |
| event\_say · 4>8 | fac \< 7 → e.message:findi("healed") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Nyrien_Lyrdarniel.lua#L9) \[escort you to the pass\] · Sigan, dangerous, interests, conserve, strength, escort · standing |
| event\_say · 11 | otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Nyrien_Lyrdarniel.lua#L12) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_signal · - | — | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Nyrien_Lyrdarniel.lua#L17) Leave, Ghilanbiddle, amongst, welcome, friend, alone, quite · greeting, standing |

## T00449

**Sigan Ilbirkun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Sigan_Ilbirkun.lua)

NPC candidates 70008

**Inputs** · hail / escort

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | fac \< 7 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Sigan_Ilbirkun.lua#L6) welcome, rest · greeting • signal Ghilanbiddle\_Nylwadil · 70007, 5 |
| event\_say · 4>8 | fac \< 7 → e.message:findi("escort") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Sigan_Ilbirkun.lua#L9) Follow, closely • move\_to -143, 1203, 142, 0, false |
| event\_say · 12 | otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cauldron/Sigan_Ilbirkun.lua#L13) Stormguard, shifty, ally, eyes |


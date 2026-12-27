# Toxxulia Forest · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a skeleton](#t05355) · [a skeleton](#t05358) · [abandoned heretic pet](#t05359) · [abandoned heretic pet](#t05372) · [Aglthin Dasmore](#t05360) · [Elial Brook](#t05361) · [Emil Parsini](#t05362) · [Ilanics skeleton](#t05363) · [Jalen Goldsinger](#t05364) · [Knarthenne Skurl](#t05365) · [kobold caster](#t05373) · [Lanivon Baxer](#t05366) · [Phaeril Nightshire](#t05356) · [Rungupp](#t05367) · [Sentinel Creot](#t05368) · [Sentinel Drom](#t05369) · [Sentinel Flavius](#t05370) · [Shintar Vinlail](#t05371) · [Veisha Fathomwalker](#t05357)

## T05355

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23%23a_skeleton.lua)

NPC candidates 38010

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "rant", math.random(180000,450000) |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23%23a_skeleton.lua#L7) Can't, we're, busy · question |
| event\_trade · 13 | Useless Cloth Cap #13894 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23%23a_skeleton.lua#L14) Aye, middleman, anything, meself, reward, crack · gratitude, question • QuestReward pool Bone Shield #9304 \| Fractured Femur #12195 \| Bone Chips #13073 \| Zombie Skin #13074 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 21 | e.timer == "rant" | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23%23a_skeleton.lua#L22) See source • set\_timer "rant", math.random(180000,450000) |

## T05358

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23a_skeleton.lua)

NPC candidates 38009

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "rant", math.random(180000,450000) |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23a_skeleton.lua#L7) Grab, hand, pick · request |
| event\_trade · 13 | Useless Cloth Cap #13894 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23a_skeleton.lua#L14) Talrigar, operation, tunneling, instead, running, fellow · gratitude • QuestReward pool Malachite #10015 \| Lapis Lazuli #10016 \| Turquoise #10017 \| Hematite #10018 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 21 | e.timer == "rant" | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23a_skeleton.lua#L22) skeleton's, done • set\_timer "rant", math.random(180000,450000) |

## T05359

**abandoned heretic pet** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23abandoned_heretic_pet.lua)

NPC candidates 38012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2>3 | e.wp == 5 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38009) or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38010) | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23abandoned_heretic_pet.lua#L4) Speed, digging, pets |
| event\_waypoint\_arrive · 2>3>5 | e.wp == 5 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38009) or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38010) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38009) | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23abandoned_heretic_pet.lua#L6) pets |
| event\_waypoint\_arrive · 2>3>8 | e.wp == 5 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38009) or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38010) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(38010) | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23abandoned_heretic_pet.lua#L9) falling, killed, mining, return, place · request |
| event\_waypoint\_arrive · 12 | e.wp == 7 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23abandoned_heretic_pet.lua#L13) Blast, resurrected, skeletons |
| event\_trade · 20 | Useless Cloth Cap #13894 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23abandoned_heretic_pet.lua#L21) Talrigar, operation, tunneling, instead, running, fellow · gratitude • QuestReward pool Malachite #10015 \| Lapis Lazuli #10016 \| Turquoise #10017 \| Hematite #10018 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05372

**abandoned heretic pet** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/abandoned_heretic_pet.lua)

NPC candidates 38139

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Useless Cloth Cap #13894 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/abandoned_heretic_pet.lua#L4) Talrigar, operation, tunneling, instead, running, fellow · gratitude • QuestReward pool Malachite #10015 \| Lapis Lazuli #10016 \| Turquoise #10017 \| Hematite #10018 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05360

**Aglthin Dasmore** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Aglthin_Dasmore.lua)

NPC candidates 38038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Aglthin_Dasmore.lua#L3) Leave, Can't, seconds, alone, tired, fish, wish · standing, question |

## T05361

**Elial Brook** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua)

NPC candidates 38061

**Inputs** · hail / beast / dragon / heretic / prisoner / magician / tunic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua#L3) \[beasts of these woods\] · Watch, adventuring, dangerous, beasts, forest, woods · warning |
| event\_say · 4 | e.message:findi("beast") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua#L5) \[plague dragon\] · Watch, creatures, poisonous, abundant, believe, dreaded |
| event\_say · 6 | e.message:findi("dragon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua#L7) Pfaw, another, seconds, breath, dragon, senile · question |
| event\_say · 8 | e.message:findi("heretic") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua#L9) Heretics, Quellious, High, Guard, Sentinels, evildoers, keep, safe · gratitude |
| event\_say · 10 | e.message:findi("prisoner") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua#L11) \[magician in the forest\] · Quellious, suspicious, magician, prisoner, supposed, escaped · gratitude |
| event\_say · 12 | e.message:findi("magician") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua#L13) \[return  the tunic\] · magician, dropped, running, waiting, fishes · request, question |
| event\_say · 14 | e.message:findi("tunic") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Elial_Brook.lua#L15) careful, escapee, heretic · warning • SummonCursorItem A Leaflet #18830 |

## T05362

**Emil Parsini** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Emil_Parsini.lua)

NPC candidates 38074

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Emil_Parsini.lua#L3) Parsini, woodworker, family, master, offer, meet · variable |
| event\_trade · 10 | a sealed letter #18833 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Emil_Parsini.lua#L11) Odus, Maybe, Qeynos, woodworker, retrieve, another, cobbler, combine · directions • Faction Merchants of Erudin #289 5 • Faction High Council of Erudin #266 3 • Faction High Guard of Erudin #267 3 • QuestReward Peacekeeper Staff #17917 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Wooden Shards #13824 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Emil_Parsini.lua#L18) Wonderful, treants, flasks, having, nicely, shards · hunt, gratitude • Faction Merchants of Erudin #289 5 • Faction High Council of Erudin #266 3 • Faction High Guard of Erudin #267 3 • QuestReward Treant Resin #13822 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05363

**Ilanics skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Ilanics_skeleton.lua)

NPC candidates 38150

**Inputs** · hail / scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Ilanics_skeleton.lua#L8) See source |
| event\_say · 9 | e.message:findi("scroll") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Ilanics_skeleton.lua#L10) Kobold • unique\_spawn kobold\_caster · 38172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_timer · - | — | depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05364

**Jalen Goldsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Jalen_Goldsinger.lua)

NPC candidates 38066

**Inputs** · hail / crystal / potion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Jalen_Goldsinger.lua#L3) Quite, fortunes, filled, murky, quiet, fine · question |
| event\_say · 4 | e.message:findi("crystal") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Jalen_Goldsinger.lua#L5) Hrm, Aye, Provided, 1000, components, capturing, crystal, however, require · request, trade, question |
| event\_say · 6 | e.message:findi("potion") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Jalen_Goldsinger.lua#L7) Gorth, Bearsoul, Loud, Halas, interesting, concoction, alchemist, barbarian, unusual |
| event\_trade · 14 | Potion of Sorrow #7113 + platinum 100 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Jalen_Goldsinger.lua#L15) Excuse, Finished, business, items · gratitude • Faction Gate Callers #254 3 • Faction High Guard of Erudin #267 1 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward Empty Crystal Sphere #7112 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05365

**Knarthenne Skurl** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Knarthenne_Skurl.lua)

NPC candidates 38058

**Inputs** · Hail / heart of an innocent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Knarthenne_Skurl.lua#L5) innocent, possess, heart, gone |
| event\_say · 6 | e.message:findi("heart of an innocent") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Knarthenne_Skurl.lua#L7) What's, Heart, Innocent, Ages, Few, commanded, combine, hollow, indeed, mortal · request, directions, question • SummonCursorItem Soulcase #17051 |

## T05373

**kobold caster** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/kobold_caster.lua)

NPC candidates 38172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05366

**Lanivon Baxer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Lanivon_Baxer.lua)

NPC candidates 38064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Lanivon_Baxer.lua#L6) Safe, travels · greeting · variable |
| event\_trade · 12 | Packaged Research Notes #6069 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Lanivon_Baxer.lua#L13) Excellent, High, Council, Ring, Messenger, delivering, insignia, possible, service, city · request, gratitude • QuestReward Ring of the Messenger #1573 · XP 85000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05356

**Phaeril Nightshire** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Phaeril_Nightshire.lua)

NPC candidates 38081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Phaeril_Nightshire.lua#L3) patrolling, currently, disturbed, patrol, comes · greeting · variable |

## T05367

**Rungupp** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Rungupp.lua)

NPC candidates 38134

See the source for control flow or shared behavior.

## T05368

**Sentinel Creot** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Sentinel_Creot.lua)

NPC candidates 38053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | (e.wp == 1) or (e.wp == 3) | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Sentinel_Creot.lua#L3) Sentinel, Creot, High, Guard, citizens, watch · greeting |

## T05369

**Sentinel Drom** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Sentinel_Drom.lua)

NPC candidates 38076

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Sentinel_Drom.lua#L3) Toxxulia, Forest, creatures, venomous, careful, things, threat · warning, greeting · variable |

## T05370

**Sentinel Flavius** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Sentinel_Flavius.lua)

NPC candidates 38075

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Sentinel_Flavius.lua#L3) High, Guard, Feel, recuperate, sentinel, citizen, free, near · greeting |

## T05371

**Shintar Vinlail** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua)

NPC candidates 38067

**Inputs** · hail / mission / moohank / binnlin / heretic / prisoner / wait

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "where", 3100000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L6) forever, can't, wait · question |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L11) questions, answer, death, finds, leave · standing, conflict |
| event\_say · 12 | e.message:findi("mission") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L13) Moohank, Binnlin, Being, downstream, backtrack, prisoner, already, escaped · request, standing, question |
| event\_say · 14 | e.message:findi("moohank") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L15) Moohank, Erudite, Binnlin, constantly, fishing, mission, started, insane |
| event\_say · 16 | e.message:findi("binnlin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L17) Binnlin, frequently, strangers, causes, muscle, temper |
| event\_say · 18 | e.message:findi("heretic") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L19) questions, answer, madmen |
| event\_say · 20 | e.message:findi("prisoner") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L21) Don't, prisoner, already, escaped, looking, listen |
| event\_say · 22 | e.message:findi("wait") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L23) temperamental, friends, waiting, headed, stream |
| event\_trade · 30 | A Leaflet #18830 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/Shintar_Vinlail.lua#L31) belong, beast, send • attack player.Name |

## T05357

**Veisha Fathomwalker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Veisha_Fathomwalker.lua)

NPC candidates 38021

**Inputs** · hail / phaeril / position

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Veisha_Fathomwalker.lua#L5) contact, working, later, shift, speak · greeting · variable |
| event\_say · 6 | e.message:findi("phaeril") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Veisha_Fathomwalker.lua#L7) \[position\] · Phaeril, Nightshire, Davorre, belonged, hardship, position, comfort, during |
| event\_say · 8 | e.message:findi("position") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Veisha_Fathomwalker.lua#L9) Davorre, Captain, Erudin's, disappeared, relieved, knowing, shortly, tonight · gratitude |
| event\_trade · 15 | Rolled up Note #12998 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Veisha_Fathomwalker.lua#L16) \[Phaeril\] · Davorre, Phaeril, actions, promise, regrets, sincere, thought · request • QuestReward Veisha's Engagement Ring #12997 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 18 | A Locked Chest #12995 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/tox/%23Veisha_Fathomwalker.lua#L19) Vile, Child, creature, avenged, heresy, love's, death · request, conflict • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |


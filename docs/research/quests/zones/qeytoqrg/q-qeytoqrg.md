# Qeynos Hills · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a brown bear](#q04006) · [a decaying skeleton](#q04007) · [a dread corpse](#q04008) · [a fire beetle](#q04009) · [a giant rat](#q04010) · [a gray wolf](#q04011) · [a grizzly bear](#q04012) · [a large field rat](#q04013) · [a large rat](#q04014) · [a mangy rat](#q04015) · [a putrid skeleton](#q04016) · [a restless skeleton](#q04017) · [a skeleton](#q04018) · [a strange skeleton](#q04019) · [Apprentice of Saxuus](#q03966) · [Axe Broadsmith](#q03967) · [Baobob Miller](#q03968) · [Barn Bloodstone](#q03969) · [Buzzlin Bornahm](#q03970) · [Chanda Miller](#q03971) · [Crumpy Irontoe](#q03972) · [Gnasher Furgutt](#q03973) · [Gornolin](#q03974) · [Guard Bixby](#q03975) · [Guard Cheslin](#q03976) · [Guard Leopold](#q03977) · [Guard Monroe](#q03978) · [Guard Nash](#q03979) · [Guard Philbin](#q03980) · [Guard Westyn](#q03981) · [Hadden](#q03982) · [Hefax Tinmar](#q03983) · [Holly Windstalker](#q03984) · [Isabella Cellus](#q03985) · [Konem Matse](#q03986) · [Lars McMannus](#q03987) · [Lorisyn Oakwynd](#q03988) · [Marton Sayer](#q03989) · [Mira Sayer](#q03990) · [Misty Storyswapper](#q03991) · [Mogan Delfin](#q03992) · [Neclo Rheslar](#q03993) · [Niclaus Ressinn](#q03994) · [Pyzjn](#q03995) · [Rephas](#q03996) · [Rilca Leafrunner](#q03997) · [RingOfFire](#q04020) · [script init](#q04021) · [Scruffy](#q03998) · [Sir Edwin Motte](#q03999) · [Soulbinder Torvald](#q04000) · [Talym Shoontar](#q04001) · [Tol Nicelot](#q04002) · [Tovax Vmar](#q04003) · [Varsoon](#q04004) · [Wyle Bimlin](#q04005)

## Q04006

**a brown bear** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_brown_bear.lua)

NPC candidates 4005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04007

**a decaying skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_decaying_skeleton.lua)

NPC candidates 4010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 7 and ZoneTime \< 20 | depop\_with\_timer |

## Q04008

**a dread corpse** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_dread_corpse.lua)

NPC candidates 4045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 7 and ZoneTime \< 20 | depop\_with\_timer |

## Q04009

**a fire beetle** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_fire_beetle.lua)

NPC candidates 4026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04010

**a giant rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_giant_rat.lua)

NPC candidates 4036, 4580, 4009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04011

**a gray wolf** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_gray_wolf.lua)

NPC candidates 4034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04012

**a grizzly bear** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_grizzly_bear.lua)

NPC candidates 4030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04013

**a large field rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_large_field_rat.lua)

NPC candidates 4007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04014

**a large rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_large_rat.lua)

NPC candidates 4008, 4507

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04015

**a mangy rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_mangy_rat.lua)

NPC candidates 4078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 19 and ZoneTime \< 8 | depop\_with\_timer |

## Q04016

**a putrid skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_putrid_skeleton.lua)

NPC candidates 4148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 7 and ZoneTime \< 20 | depop\_with\_timer |

## Q04017

**a restless skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_restless_skeleton.lua)

NPC candidates 4150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 7 and ZoneTime \< 20 | depop\_with\_timer |

## Q04018

**a skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_skeleton.lua)

NPC candidates 4188, 4022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 7 and ZoneTime \< 20 | depop\_with\_timer |

## Q04019

**a strange skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/a_strange_skeleton.lua)

NPC candidates 4192

Source text matches [T03773](../../zones/qeytoqrg/t-qeytoqrg.md#t03773). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03966

**Apprentice of Saxuus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/%23Apprentice_of_Saxuus.lua)

NPC candidates 4170

**Inputs** · hail / errands / goes well / news / jaggedpine / Unkempt / access

Source text matches [T03722](../../zones/qeytoqrg/t-qeytoqrg.md#t03722). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03967

**Axe Broadsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Axe_Broadsmith.lua)

NPC candidates 4038

**Inputs** · hail / lake rathe

Source text matches [T03723](../../zones/qeytoqrg/t-qeytoqrg.md#t03723). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03968

**Baobob Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua)

NPC candidates 4055

**Inputs** · hail / sister / garment / boot / cloak / belt / talym / mammoth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 3 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L3) befallen, sister, wanted, harm · greeting • signal Chanda\_Miller · 4052, 5 |
| event\_signal · - | — | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L14) Fare, Chanda, always, little, sister, soon |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L19) \[sister / garment\] · Baobob, Miller, Norath, Wolves, accessory, specialty, ensemble, garment, perfect · greeting |
| event\_say · 20 | e.message:findi("sister") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L21) \[Baobob sent you\] · Chanda, Seriously, Baobob, acquire, artisan, doesn't, skilled, cloaks · directions |
| event\_say · 22 | e.message:findi("garment") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L23) \[boots / cloaks / belts\] · Antonica, cloaks, finest, belts, boots, skin |
| event\_say · 24 | e.message:findi("boot") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L25) 15, Qeynos, quality, medium, pieces, boots, hmmmm · request, trade |
| event\_say · 26>27 | e.message:findi("cloak") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L28) Ahem, Let's, 21, highest, provide, quality, cloaks, pieces · trade |
| event\_say · 26>29 | e.message:findi("cloak") → otherwise | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L30) Hmm, Plains, Karana, comfortable, yourself, friends, helping, aiding |
| event\_say · 32 | e.message:findi("belt") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L33) Belts, 5, forgiving, wolf-hide, quality, cloaks, lesser · trade |
| event\_say · 34 | e.message:findi("talym") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L35) Talym, Shoontar, Last, Plains, Karana, hunting, faster, hunter, alive, heard |
| event\_say · 36 | e.message:findi("mammoth") | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L37) Mammoth, Ten, Surefall, Glade, Millers, platinum, yourself, muscles, living, oldest · hunt, directions, trade, conflict |
| event\_trade · - | — | [L43 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L43) require, rest, work · question |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 0 and High Quality Wolf Skin #13755 + gold 21 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L47) Although, probably, already, friends, impress, cloak • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Wolf-hide Cape #2905 · exp 50 |
| event\_trade · 53 | Medium Quality Wolf Skin #13754 + gold 15 | [L54 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L54) Hope, exquisite, myself • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Wolf-hide Boots #2906 · exp 50 |
| event\_trade · 60 | Low Quality Wolf Skin #13753 + gold 5 | [L61 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Baobob_Miller.lua#L61) Anyhow, quality, working, hides, makes, sheen • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Wolf-hide Belt #2907 · exp 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03969

**Barn Bloodstone** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Barn_Bloodstone.lua)

NPC candidates 4203

**Inputs** · hail / blackburrow stout / golden rooster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Barn_Bloodstone.lua#L11) \[Golden Rooster\] · Golden, Rooster, village, little, alive, place, came |
| event\_say · 12 | e.message:findi("blackburrow stout") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Barn_Bloodstone.lua#L13) Blackburrow, Stout, Rooster, available, another, special, finest, gnolls |
| event\_say · 14 | e.message:findi("golden rooster") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Barn_Bloodstone.lua#L15) \[Blackburrow Stout\] · Golden, Rooster, Highpass, Blackburrow, Stout, gambling, happens, finest, serves, house |

## Q03970

**Buzzlin Bornahm** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Buzzlin_Bornahm.lua)

NPC candidates 4204

**Inputs** · hail

Source text matches [T03726](../../zones/qeytoqrg/t-qeytoqrg.md#t03726). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03971

**Chanda Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua)

NPC candidates 4052

**Inputs** · hail / baobob sent / brother / clothes / cloak / belt / boot / talym / mammoth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L14) brother, worry, fine, girl |
| event\_signal · - | — | signal Baobob\_Miller · 4055, 5 |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L20) leave · standing |
| event\_say · 21 | e.message:findi("baobob sent") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L22) \[brother / clothes\] · Chanda, That's, brother, clothes, bear, nice, sent · greeting, question · variable |
| event\_say · 23 | e.message:findi("brother") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L24) Baobob, brother, finest, tanner, love, mean |
| event\_say · 25 | e.message:findi("clothes") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L26) \[cloaks / boots / belts / brother\] · charging, brother, cloaks, really, though · trade |
| event\_say · 27>28 | e.message:findi("cloak") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L29) \[Baobob\] · 21, Baobob, anymore, brother, quality, pieces, unless · request, trade, standing |
| event\_say · 27>30 | e.message:findi("cloak") → otherwise | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L31) Plains, Karana, reconsider, brother, friends, family, stuff |
| event\_say · 33 | e.message:findi("belt") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L34) 5, brother's, doesn't, making, pieces, ruined · request, trade |
| event\_say · 35 | e.message:findi("boot") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L36) 15, Baobob, quality, harder, medium, pieces, really · request, trade |
| event\_say · 37 | e.message:findi("talym") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L38) Talym, Protectors, Pine, source, wanted, hides |
| event\_say · 39 | e.message:findi("mammoth") | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L40) Ooh, Umm, Mammoth, Bigger, Surefall, Glade, living, others, worth, bear, hide · request |
| event\_trade · - | — | [L46 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L46) anything, sorry, thing |
| event\_trade · 49 | player:GetFactionValue(NPC) \>= 0 and High Quality Bear Skin #13752 + gold 21 | [L50 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L50) Nice, cloak, bear • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Bear-hide Cape #2902 · exp 50 |
| event\_trade · 56 | Medium Quality Bear Skin #13751 + gold 15 | [L57 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L57) Ohh, friends, always, things, bear, best • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Bear-hide Boots #2903 · exp 50 |
| event\_trade · 63 | Low Quality Bear Skin #13750 + gold 5 | [L64 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Chanda_Miller.lua#L64) making, belts, bear, hope, love • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Bear-hide Belt #2904 · exp 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03972

**Crumpy Irontoe** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Crumpy_Irontoe.lua)

NPC candidates 4206

**Inputs** · hail

Source text matches [T03728](../../zones/qeytoqrg/t-qeytoqrg.md#t03728). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03973

**Gnasher Furgutt** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Gnasher_Furgutt.lua)

NPC candidates 4181

**Inputs** · hail / yes / no

Source text matches [T03729](../../zones/qeytoqrg/t-qeytoqrg.md#t03729). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03974

**Gornolin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Gornolin.lua)

NPC candidates 4003

**Inputs** · hail

Source text matches [T03730](../../zones/qeytoqrg/t-qeytoqrg.md#t03730). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03975

**Guard Bixby** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Guard_Bixby.lua)

NPC candidates 4063

**Inputs** · blackburrow \| gnoll

Source text matches [T03731](../../zones/qeytoqrg/t-qeytoqrg.md#t03731). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03976

**Guard Cheslin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Guard_Cheslin.lua)

NPC candidates 4081

**Inputs** · hail / father sent me / donation.\* temple.\* thunder \| donate.\* temple.\* thunder / drop / illusion

Source text matches [T03732](../../zones/qeytoqrg/t-qeytoqrg.md#t03732). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03977

**Guard Leopold** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Guard_Leopold.lua)

NPC candidates 4061

**Inputs** · hail / donation.\* temple.\* thunder \| donate.\* temple.\* thunder / blackburrow \| gnoll

Source text matches [T03733](../../zones/qeytoqrg/t-qeytoqrg.md#t03733). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03978

**Guard Monroe** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Guard_Monroe.lua)

NPC candidates 4068

**Inputs** · blackburrow \| gnoll

Source text matches [T03734](../../zones/qeytoqrg/t-qeytoqrg.md#t03734). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03979

**Guard Nash** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Guard_Nash.lua)

NPC candidates 4066

**Inputs** · blackburrow \| gnoll

Source text matches [T03735](../../zones/qeytoqrg/t-qeytoqrg.md#t03735). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03980

**Guard Philbin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Guard_Philbin.lua)

NPC candidates 4062

**Inputs** · blackburrow \| gnoll

Source text matches [T03736](../../zones/qeytoqrg/t-qeytoqrg.md#t03736). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03981

**Guard Westyn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Guard_Westyn.lua)

NPC candidates 4033

**Inputs** · blackburrow \| gnoll

Source text matches [T03737](../../zones/qeytoqrg/t-qeytoqrg.md#t03737). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03982

**Hadden** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Hadden.lua)

NPC candidates 4189

**Inputs** · hail

Source text matches [T03738](../../zones/qeytoqrg/t-qeytoqrg.md#t03738). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03983

**Hefax Tinmar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Hefax_Tinmar.lua)

NPC candidates 4142

**Inputs** · hail / patrol / antonius / kane / captain / jaggedpine / guild.\* house / blackburrow \| gnoll

Source text matches [T03739](../../zones/qeytoqrg/t-qeytoqrg.md#t03739). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03984

**Holly Windstalker** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Holly_Windstalker.lua)

NPC candidates 4057

**Inputs** · hail / Protector.\* Pine / jaggedpine \| treefolk / baobob \| chanda \| miller / tunare

Source text matches [T03740](../../zones/qeytoqrg/t-qeytoqrg.md#t03740). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03985

**Isabella Cellus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Isabella_Cellus.lua)

NPC candidates 4096

**Inputs** · hail

Source text matches [T03741](../../zones/qeytoqrg/t-qeytoqrg.md#t03741). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03986

**Konem Matse** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Konem_Matse.lua)

NPC candidates 4072

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Konem_Matse.lua#L3) Perfect, myself, stroll, hills, young, fine · greeting, question · variable |
| event\_trade · 18 | Message to Konem #18921 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Konem_Matse.lua#L19) Phin's, Phin, always, friend, hasn't, fault, order · request, question • Faction Silent Fist Clan #309 5 • Faction Guards of Qeynos #262 1 • Faction Ashen Order #361 1 • QuestReward Grathins Invoice #18922 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03987

**Lars McMannus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lars_McMannus.lua)

NPC candidates 4000

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / brenzl / junth / wolves of the north

Source text matches [T03743](../../zones/qeytoqrg/t-qeytoqrg.md#t03743). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03988

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 4209, 0, 0, 1081, 2806, -33.3, 28 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L12) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 13 | e.message:findi("beast") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L14) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 15 | e.message:findi("report") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L16) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 17 | e.message:findi("poison") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L18) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 19 | e.message:findi("escape") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L20) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 21 | e.message:findi("planar disturbance") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L22) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 23 | e.message:findi("bloodsabers") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L24) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 25 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L26) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 28 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L29) While, contribute, consider, research, efforts, someone |
| event\_trade · 36 | ? #2662 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Lorisyn_Oakwynd.lua#L37) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03989

**Marton Sayer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua)

NPC candidates 4065

**Inputs** · hail / powerful dog / gnoll slayer / potential / joseph \| son

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L4) \[powerful dog\] · especially, provisions, encounter, knowledge, powerful · greeting |
| event\_say · 2>5 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("powerful dog") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L6) \[Gnoll Slayer\] · Lord, Elgnub, Joseph, Gnoll, Slayer, encountered, against, chance, common, infant |
| event\_say · 2>7 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("gnoll slayer") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L8) Gnoll, Slayer, Sayers, Joseph, Sayer, generations, longsword, ferocity, precious, battle |
| event\_say · 2>9 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("potential") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L10) Gnoll, Slayer, Alas, Alone, enchantment, explained, potential, searching, imbedded · request, directions |
| event\_say · 2>11 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("joseph") or e.message:findi("son") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L12) Joseph, Sayer, Mira, believe, infant, least, speak, safe |
| event\_say · 14>15 | otherwise → e.message:findi("hail") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L16) \[powerful dog\] · especially, provisions, encounter, knowledge, powerful · greeting |
| event\_say · 14>17 | otherwise → e.message:findi("powerful dog") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L18) \[Gnoll Slayer\] · Lord, Elgnub, Joseph, Gnoll, Slayer, encountered, against, chance, common, infant |
| event\_say · 14>19 | otherwise → e.message:findi("gnoll slayer") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L20) Gnoll, Slayer, Sayers, Joseph, Sayer, generations, longsword, ferocity, precious, battle |
| event\_say · 14>21 | otherwise → e.message:findi("joseph") or e.message:findi("son") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L22) Joseph, Sayer, Mira, believe, infant, least, speak, safe |
| event\_trade · 30>31 | Baby Joseph Sayer #12204 → eq.is\_the\_scars\_of\_velious\_enabled() | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L32) \[true potential\] · Baby, Joseph, Momma, Lord, Elgnub, Gnoll, Slayer, adventurer, potential, snatched, rescued, slayer' |
| event\_trade · 30>33 | Baby Joseph Sayer #12204 → otherwise | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L34) Baby, Joseph, Momma, Lord, Elgnub, Gnoll, Slayer, adventurer, snatched, rescued, slayer', noses |
| event\_trade · 30 | Baby Joseph Sayer #12204 | Faction Merchants of Qeynos #291 20 • Faction Circle of Unseen Hands #223 -4 • Faction Antonius Bayle #219 3 • Faction Coalition of Tradefolk #229 2 • Faction Guards of Qeynos #262 4 • QuestReward Gnoll Slayer #5416 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 42 | eq.is\_the\_scars\_of\_velious\_enabled() and Gnolls Eye #8357 + Journal of Greater Enchantment #8356 + Gnoll Slayer #5416 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Marton_Sayer.lua#L43) Gnoll, Slayer, Qeynos, forgotten, returned, strength, journal, service • Faction Merchants of Qeynos #291 200 • Faction Circle of Unseen Hands #223 -40 • Faction Antonius Bayle #219 30 • Faction Coalition of Tradefolk #229 20 • Faction Guards of Qeynos #262 40 • QuestReward Gnoll Slayer #5417 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03990

**Mira Sayer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Mira_Sayer.lua)

NPC candidates 4064

**Inputs** · hail / tax / crying

Source text matches [T03745](../../zones/qeytoqrg/t-qeytoqrg.md#t03745). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03991

**Misty Storyswapper** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Misty_Storyswapper.lua)

NPC candidates 4023

**Inputs** · hail / Guard McCluskey

Source text matches [T03746](../../zones/qeytoqrg/t-qeytoqrg.md#t03746). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03992

**Mogan Delfin** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Mogan_Delfin.lua)

NPC candidates 4001

Source text matches [T03747](../../zones/qeytoqrg/t-qeytoqrg.md#t03747). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03993

**Neclo Rheslar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Neclo_Rheslar.lua)

NPC candidates 4032

**Inputs** · hail

Source text matches [T03748](../../zones/qeytoqrg/t-qeytoqrg.md#t03748). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03994

**Niclaus Ressinn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua)

NPC candidates 4060

**Inputs** · hail / undead / parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L3) Niclaus, Ressinn, Paladin, Life, Qeynos, Hills, High, Priestess, Jahnda, prowling, received, scouting, reports, orders · greeting · variable |
| event\_say · 4 | e.message:findi("undead") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L5) Bertoxxulous, bertoxxulous', adventurers, misfortune, clutching, obviously |
| event\_say · 6>7 | e.message:findi("parchment") → player:GetFaction(NPC) \< 5 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L8) Qeynos, knowledge, anything, decipher, discover, evidence · request, question • SummonCursorItem Torn Parchment #13718 |
| event\_trade · 17 | Note to Niclaus #18970 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L18) Norrath, Rodcet, Jahnda, Bertoxxulous, assistance, skeletons, becoming, evidence, gathered · request • set\_global "niclaus", "1", 1, "H12" |
| event\_trade · 20 | eq.get\_qglobals(NPC,player)\["niclaus"\] == "1" and Putrid Rib Bone #13722 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L21) Excellent, Rodcet, Jahnda, Temple, Life, Bertoxxlous, Norrath, Plaguebringer, appreciation, influence, evidence, efforts, minions · request, gratitude • delete\_global "niclaus" • Faction Priests of Life #341 50 • Faction Knights of Thunder #280 15 • Faction Guards of Qeynos #262 25 • Faction Bloodsabers #221 -12 • Faction Antonius Bayle #219 7 • QuestReward copper math.random(0,10) · Pouch of Evidence #13724 · exp 4000 |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 32 | returned | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L33) thanks, guess, quite · gratitude |
| event\_waypoint\_arrive · 38 | e.wp == 4 or e.wp == 8 | DoAnim 62 |
| event\_waypoint\_arrive · 42 | e.wp == 6 | DoAnim 29 |
| event\_waypoint\_arrive · 44 | e.wp == 7 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L45) Guard, Geupal, gather, undead, quick, ruins, near · request |
| event\_waypoint\_arrive · 47 | e.wp == 9 | DoAnim 7 |
| event\_waypoint\_arrive · 49 | e.wp == 10 | [L50 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Niclaus_Ressinn.lua#L50) Shh, congregate, eventually, amongst, protect, fiends |

## Q03995

**Pyzjn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Pyzjn.lua)

NPC candidates 4015

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 7 and ZoneTime \< 20 | depop\_with\_timer |
| event\_say · 28>29 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Pyzjn.lua#L30) Pyzjn, Master, Varsoon, Bruax, Plaguebringer, painful, working, oozing, worthy, death · greeting, standing, conflict · variable |
| event\_say · 28>31 | e.message:findi("hail") → otherwise | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Pyzjn.lua#L32) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## Q03996

**Rephas** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua)

NPC candidates 4037

**Inputs** · hail / karana

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L4) \[Karana's\] · Aagggh, Far, Karana's, wrath, call · standing |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("karana") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L10) Heh, Ignorant, Begone, stupidity · standing |
| event\_say · 8>11 | e.message:findi("karana") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L19 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L19) beauties, cooking, recipe, secret, meaty · request |
| event\_trade · 21 | player:GetFactionValue(NPC) \>= -100 and Rat Ears #13072 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L22) Karana, course, eating, fields, little, enjoy • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward Grilled Rat Ears #13719 · exp 10 |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= -100 and Grilled Rat Ears #13719 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L30) Wha, Rephas, acquired, ain't, guess, hands, least · request, directions, question • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward pool Tattered Cloth Sandal #1038 \| Fish Scales #13076 \| Spell: Weaken #15041 \| Spell: Lull #15208 \| Spell: True North #15205 · exp 5 |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= -100 and Giant Rat Ear #13050 + Giant Rat Ear #13050 + Giant Rat Ear #13050 | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L38) Wow, Bigger'n, You've, Karana, grizzly, running, varmint, earned, friend · gratitude, question • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward Rat Ear Pie #18103 · exp 10 |
| event\_trade · 45 | Assorted Research pg1 #27428 + Assorted Research pg2 #27429 + Assorted Research pg3 #27430 | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rephas.lua#L46) Juegile, compiling, finished, research, missing, exact · request, gratitude • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward An Enchanted Book #27431 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03997

**Rilca Leafrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Rilca_Leafrunner.lua)

NPC candidates 4054

**Inputs** · hail / for you / invasion

Source text matches [T03752](../../zones/qeytoqrg/t-qeytoqrg.md#t03752). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04020

**RingOfFire** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/encounters/RingOfFire.lua)

NPC candidates 154091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TriggerNPCSpawnEvent · - | — | set\_proximity 988, 1037, 3335, 3419, 0, 10 |
| TriggerNPCEnterEvent · 39 | not ringActive | [L44 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/encounters/RingOfFire.lua#L44) blackburrow, barking, louder, tunnel, gnoll • spawn2 a\_gnoll\_scout\_leader · WARDER\_TYPE, 0, 0, 995, 3366, 5.60, 3.0 • spawn2 a\_mysterious\_tunnel · UNTARGETABLE\_GRIMLING\_TYPE, 0, 0, 1037, 3384, 4.50, 184 • spawn2 a\_mysterious\_tunnel · UNTARGETABLE\_GRIMLING\_TYPE, 0, 0, 1032, 3341, 5.70, 210 • spawn2 a\_mysterious\_tunnel · UNTARGETABLE\_GRIMLING\_TYPE, 0, 0, 1003, 3419, 3.70, 121 • spawn2 a\_mysterious\_tunnel · UNTARGETABLE\_GRIMLING\_TYPE, 0, 0, 972, 3384, 5.20, 62 • spawn2 a\_mysterious\_tunnel · UNTARGETABLE\_GRIMLING\_TYPE, 0, 0, 988, 3335, 6.30, 13 • set\_timer "wave", 70000 + math.random(10000) • set\_timer "proximity", RING\_CLIENT\_CHECK\_TIMER • set\_timer "spam", 1200000 + math.random(600000) |
| EndRingEvent · - | — | depop\_all id |
| EndRingEvent · - | — | Depop |
| EndRingEvent · - | — | [L72 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/encounters/RingOfFire.lua#L72) Grr, cleansed, landing, clear, spot |
| EndRingEvent · - | — | Depop |
| TriggerNPCTimerEvent · 102 | not ringActive | stop\_timer "wave" • stop\_timer "spam" • stop\_timer "proximity" |
| TriggerNPCTimerEvent · 109>113 | e.timer == "wave" → waveToggle | set\_timer "wave", 90000 + math.random(10000) |
| TriggerNPCTimerEvent · 109>116 | e.timer == "wave" → otherwise | set\_timer "wave", 70000 + math.random(10000) |
| TriggerNPCTimerEvent · 109 | e.timer == "wave" | SpawnWave SpawnWave |
| TriggerNPCTimerEvent · 123>125 | e.timer == "proximity" → CountClientsInRing() == 0 | EndRingEvent EndRingEvent |
| TriggerNPCTimerEvent · 129 | e.timer == "spam" and warder | [L131 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/encounters/RingOfFire.lua#L131) Intruders, bbbbbbbbbbbbbbbbbbbbaaaaaaaaaaaaaaaaaaaaaarrrrrrrrrrrrrrrrrrrrrrrrkkkkkkkkkkkkkkkkk, spotted • set\_timer "spam", 1200000 + math.random(600000) |
| SpawnWave · 141 | wave \> 29 and wave % 15 == 0 | spawn2 BOSS\_TYPES\[boss\], 12, 0, 995, 3366, 5.60, 250 |
| SpawnWave · 154>155 | otherwise → roll \<= 7 | spawn2 MINIBOSS\_TYPES\[2\], 0, 0, 995, 3366, 5.60, math.random(255) |
| SpawnWave · 154>158 | otherwise → roll \<= 15 | spawn2 MINIBOSS\_TYPES\[1\], 0, 0, 995, 3366, 5.60, math.random(255) |
| SpawnWave · 154>161 | otherwise → otherwise | spawn2 TRASH\_TYPES\[math.random(3)\], 0, 0, math.random(987, 1037), math.random(3200,3400), 7, math.random(255) |
| SpawnWave · 154 | otherwise | spawn2 TRASH\_TYPES\[1\], 0, 0, math.random(987, 1037), math.random(3200,3400), 7, math.random(255) • spawn2 TRASH\_TYPES\[math.random(3)\], 0, 0, math.random(987, 1037), math.random(3200,3400), 7, math.random(255) |
| TrashEventSpawn · - | — | set\_timer "depop", 60000 |
| TrashEventTimer · 185 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.spawn TRIGGER\_NPC\_TYPE TriggerNPCSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.enter TRIGGER\_NPC\_TYPE TriggerNPCEnterEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.timer TRIGGER\_NPC\_TYPE TriggerNPCTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.combat id TrashEventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.timer id TrashEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.spawn id TrashEventSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.combat id TrashEventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.timer id TrashEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.spawn id TrashEventSpawn |
| event\_encounter\_load · 210 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TRIGGER\_NPC\_TYPE) | depop\_with\_timer TRIGGER\_NPC\_TYPE |

## Q04021

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "RingOfFire" |

## Q03998

**Scruffy** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Scruffy.lua)

NPC candidates 4155

Source text matches [T03753](../../zones/qeytoqrg/t-qeytoqrg.md#t03753). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03999

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Sir_Edwin_Motte.lua)

NPC candidates 4077

**Inputs** · hail

Source text matches [T03754](../../zones/qeytoqrg/t-qeytoqrg.md#t03754). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04000

**Soulbinder Torvald** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Soulbinder_Torvald.lua)

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Soulbinder_Torvald.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Soulbinder_Torvald.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04001

**Talym Shoontar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Talym_Shoontar.lua)

NPC candidates 4157

**Inputs** · hail / hager / poach / collect / no / surefall

Source text matches [T03755](../../zones/qeytoqrg/t-qeytoqrg.md#t03755). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04002

**Tol Nicelot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Tol_Nicelot.lua)

NPC candidates 4205

**Inputs** · hail / moodoro / nolusia

Source text matches [T03756](../../zones/qeytoqrg/t-qeytoqrg.md#t03756). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04003

**Tovax Vmar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Tovax_Vmar.lua)

NPC candidates 4020

**Inputs** · hail

Source text matches [T03757](../../zones/qeytoqrg/t-qeytoqrg.md#t03757). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04004

**Varsoon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Varsoon.lua)

NPC candidates 4171

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 7 and ZoneTime \< 20 | depop\_with\_timer |
| event\_say · 28 | e.message:findi("hail") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Varsoon.lua#L29) ignorance, address, dare, doom, thus · request, question • attack player.Name |
| event\_death\_complete · - | — | spawn2 Varsoon\_the\_Undying · 4190, 26, 0, xloc, yloc, zloc, hloc |

## Q04005

**Wyle Bimlin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qeytoqrg/Wyle_Bimlin.lua)

NPC candidates 4073

**Inputs** · hail

Source text matches [T03759](../../zones/qeytoqrg/t-qeytoqrg.md#t03759). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


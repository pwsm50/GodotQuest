# Qeynos Hills · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a brown bear](#t03760) · [a decaying skeleton](#t03761) · [a dread corpse](#t03762) · [a fire beetle](#t03763) · [a giant rat](#t03764) · [a gray wolf](#t03765) · [a grizzly bear](#t03766) · [a large field rat](#t03767) · [a large rat](#t03768) · [a mangy rat](#t03769) · [a putrid skeleton](#t03770) · [a restless skeleton](#t03771) · [a skeleton](#t03772) · [a strange skeleton](#t03773) · [Apprentice of Saxuus](#t03722) · [Axe Broadsmith](#t03723) · [Baobob Miller](#t03724) · [Barn Bloodstone](#t03725) · [Buzzlin Bornahm](#t03726) · [Chanda Miller](#t03727) · [Crumpy Irontoe](#t03728) · [Gnasher Furgutt](#t03729) · [Gornolin](#t03730) · [Guard Bixby](#t03731) · [Guard Cheslin](#t03732) · [Guard Leopold](#t03733) · [Guard Monroe](#t03734) · [Guard Nash](#t03735) · [Guard Philbin](#t03736) · [Guard Westyn](#t03737) · [Hadden](#t03738) · [Hefax Tinmar](#t03739) · [Holly Windstalker](#t03740) · [Isabella Cellus](#t03741) · [Konem Matse](#t03742) · [Lars McMannus](#t03743) · [Marton Sayer](#t03744) · [Mira Sayer](#t03745) · [Misty Storyswapper](#t03746) · [Mogan Delfin](#t03747) · [Neclo Rheslar](#t03748) · [Niclaus Ressinn](#t03749) · [Pyzjn](#t03750) · [Rephas](#t03751) · [Rilca Leafrunner](#t03752) · [Scruffy](#t03753) · [Sir Edwin Motte](#t03754) · [Talym Shoontar](#t03755) · [Tol Nicelot](#t03756) · [Tovax Vmar](#t03757) · [Varsoon](#t03758) · [Wyle Bimlin](#t03759)

## T03760

**a brown bear** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_brown_bear.lua)

NPC candidates 4005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03761

**a decaying skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_decaying_skeleton.lua)

NPC candidates 4010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 4 and ZoneTime \< 19 | depop\_with\_timer |

## T03762

**a dread corpse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_dread_corpse.lua)

NPC candidates 4045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 4 and ZoneTime \< 19 | depop\_with\_timer |

## T03763

**a fire beetle** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_fire_beetle.lua)

NPC candidates 4026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03764

**a giant rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_giant_rat.lua)

NPC candidates 4009, 4036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03765

**a gray wolf** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_gray_wolf.lua)

NPC candidates 4034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03766

**a grizzly bear** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_grizzly_bear.lua)

NPC candidates 4030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03767

**a large field rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_large_field_rat.lua)

NPC candidates 4007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03768

**a large rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_large_rat.lua)

NPC candidates 4008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03769

**a mangy rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_mangy_rat.lua)

NPC candidates 4078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 18 and ZoneTime \< 3 | depop\_with\_timer |

## T03770

**a putrid skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_putrid_skeleton.lua)

NPC candidates 4148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 4 and ZoneTime \< 19 | depop\_with\_timer |

## T03771

**a restless skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_restless_skeleton.lua)

NPC candidates 4150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 4 and ZoneTime \< 19 | depop\_with\_timer |

## T03772

**a skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_skeleton.lua)

NPC candidates 4022, 4188

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 4 and ZoneTime \< 19 | depop\_with\_timer |

## T03773

**a strange skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/a_strange_skeleton.lua)

NPC candidates 4192

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03722

**Apprentice of Saxuus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua)

NPC candidates 4170

**Inputs** · hail / errands / goes well / news / jaggedpine / Unkempt / access

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L7) \[errands\] · errands, came, meet, nice · greeting · variable |
| event\_say · 8 | e.message:findi("errands") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L9) \[goes well\] · Mostly, Bayle, Surefall, preparations, delegates, meeting, goes |
| event\_say · 10 | e.message:findi("goes well") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L11) \[news\] · imagined, informed, haven't, people, heard · question |
| event\_say · 12 | e.message:findi("news") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L13) \[Jaggedpine\] · Jaggedpine, essential, allowing, involved, dangers, opening |
| event\_say · 14 | e.message:findi("jaggedpine") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L15) \[Unkempt\] · Jaggedpine, Unkempt, Forest, Surefall, Antonius, aggressive, residents, between, outside, protect |
| event\_say · 16 | e.message:findi("Unkempt") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L17) \[access\] · Unkempt, Honestly, Even, Jaggedpine, convictions, protective, dangerous, allowing, remained · standing |
| event\_say · 18 | e.message:findi("access") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L19) Jaggedpine, Recently, Blackburrow, Lord, Antonious, protecting, penetrate, denizens, original, managed |
| event\_waypoint\_arrive · 24 | e.wp == 0 or e.wp == 1 or e.wp == 2 or e.wp == 3 or e.wp == 4 or e.wp == 5 or e.wp == 6 or e.wp == 7 or e.wp ==8 or e.wp == 9 or e.wp == 10 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/%23Apprentice_of_Saxuus.lua#L25) Nice, wouldn't, walk · question |

## T03723

**Axe Broadsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Axe_Broadsmith.lua)

NPC candidates 4038

**Inputs** · hail / lake rathe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Axe_Broadsmith.lua#L3) \[Lake Rathe\] · Lake, Rathe, fishing, better, sparse, fare · greeting |
| event\_say · 4 | e.message:findi("lake rathe") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Axe_Broadsmith.lua#L5) Beyond, Plains, Karana, Lake, Rathe, underwater, stories, cities, beast, found |
| event\_trade · 12 | A Sealed Letter #18893 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Axe_Broadsmith.lua#L13) Across, Engage, Steel, Warrior, dissipate, skeleton, awaits, combat, return · request, question • unique\_spawn a\_strange\_skeleton · 4192, 0, 0, 1055, 3858, -19 • Faction Steel Warriors #311 2 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Skull #13397 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Axe_Broadsmith.lua#L23) Victory, Steel, Warrior, Brin, Stolunger, Qeynos, recommendation, returned, letter, passed, arena · request • Faction Steel Warriors #311 5 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward Letter of Recommendation #18895 · XP 750 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03724

**Baobob Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua)

NPC candidates 4055

**Inputs** · hail / sister / garment / boot / cloak / belt / talym / mammoth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 3 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L3) befallen, sister, wanted, harm · greeting • signal Chanda\_Miller · 4052, 5 |
| event\_signal · - | — | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L14) Fare, Chanda, always, little, sister, soon |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L19) \[sister / garment\] · Baobob, Miller, Norath, Wolves, accessory, specialty, ensemble, garment, perfect · greeting |
| event\_say · 20 | e.message:findi("sister") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L21) \[Baobob sent you\] · Chanda, Seriously, Baobob, acquire, artisan, doesn't, skilled, cloaks · directions |
| event\_say · 22 | e.message:findi("garment") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L23) \[boots / cloaks / belts\] · Antonica, cloaks, finest, belts, boots, skin |
| event\_say · 24 | e.message:findi("boot") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L25) 15, Qeynos, quality, medium, pieces, boots, hmmmm · request, trade |
| event\_say · 26>27 | e.message:findi("cloak") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L28) Ahem, Let's, 21, highest, provide, quality, cloaks, pieces · trade |
| event\_say · 26>29 | e.message:findi("cloak") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L30) Hmm, Plains, Karana, comfortable, yourself, friends, helping, aiding |
| event\_say · 32 | e.message:findi("belt") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L33) Belts, 5, forgiving, wolf-hide, quality, cloaks, lesser · trade |
| event\_say · 34 | e.message:findi("talym") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L35) Talym, Shoontar, Last, Plains, Karana, hunting, faster, hunter, alive, heard |
| event\_say · 36 | e.message:findi("mammoth") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L37) Mammoth, Ten, Surefall, Glade, Millers, platinum, yourself, muscles, living, oldest · hunt, directions, trade, conflict |
| event\_trade · - | — | [L43 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L43) require, rest, work · question |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 0 and High Quality Wolf Skin #13755 + gold 21 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L47) Although, probably, already, friends, impress, cloak • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Wolf-hide Cape #2905 · exp 50 |
| event\_trade · 53 | Medium Quality Wolf Skin #13754 + gold 15 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L54) Hope, exquisite, myself • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Wolf-hide Boots #2906 · exp 50 |
| event\_trade · 60 | Low Quality Wolf Skin #13753 + gold 5 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Baobob_Miller.lua#L61) Anyhow, quality, working, hides, makes, sheen • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Wolf-hide Belt #2907 · exp 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03725

**Barn Bloodstone** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Barn_Bloodstone.lua)

NPC candidates 4203

**Inputs** · hail / blackburrow stout / golden rooster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10>11 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Barn_Bloodstone.lua#L12) \[Golden Rooster\] · Golden, Rooster, village, little, alive, place, came |
| event\_say · 10>13 | e.message:findi("hail") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Barn_Bloodstone.lua#L14) Word, pincushion, grapevine, consider, speaking, yourself |
| event\_say · 16 | e.message:findi("blackburrow stout") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Barn_Bloodstone.lua#L17) Blackburrow, Stout, Rooster, available, another, special, finest, gnolls |
| event\_say · 18 | e.message:findi("golden rooster") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Barn_Bloodstone.lua#L19) \[Blackburrow Stout\] · Golden, Rooster, Highpass, Blackburrow, Stout, gambling, happens, finest, serves, house |

## T03726

**Buzzlin Bornahm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Buzzlin_Bornahm.lua)

NPC candidates 4204

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \< 6 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Buzzlin_Bornahm.lua#L4) Ahoy, beautiful, swabby, ain't, world, side · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Buzzlin_Bornahm.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T03727

**Chanda Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua)

NPC candidates 4052

**Inputs** · hail / baobob sent / brother / clothes / cloak / belt / boot / talym / mammoth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L14) brother, worry, fine, girl |
| event\_signal · - | — | signal Baobob\_Miller · 4055, 5 |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L20) leave · standing |
| event\_say · 21 | e.message:findi("baobob sent") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L22) \[brother / clothes\] · Chanda, That's, brother, clothes, bear, nice, sent · greeting, question · variable |
| event\_say · 23 | e.message:findi("brother") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L24) Baobob, brother, finest, tanner, love, mean |
| event\_say · 25 | e.message:findi("clothes") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L26) \[cloaks / boots / belts / brother\] · charging, brother, cloaks, really, though · trade |
| event\_say · 27>28 | e.message:findi("cloak") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L29) \[Baobob\] · 21, Baobob, anymore, brother, quality, pieces, unless · request, trade, standing |
| event\_say · 27>30 | e.message:findi("cloak") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L31) Plains, Karana, reconsider, brother, friends, family, stuff |
| event\_say · 33 | e.message:findi("belt") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L34) 5, brother's, doesn't, making, pieces, ruined · request, trade |
| event\_say · 35 | e.message:findi("boot") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L36) 15, Baobob, quality, harder, medium, pieces, really · request, trade |
| event\_say · 37 | e.message:findi("talym") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L38) Talym, Protectors, Pine, source, wanted, hides |
| event\_say · 39 | e.message:findi("mammoth") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L40) Ooh, Umm, Mammoth, Bigger, Surefall, Glade, living, others, worth, bear, hide · request |
| event\_trade · - | — | [L46 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L46) anything, sorry, thing |
| event\_trade · 49 | player:GetFactionValue(NPC) \>= 0 and High Quality Bear Skin #13752 + gold 21 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L50) Nice, cloak, bear • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Bear-hide Cape #2902 · exp 50 |
| event\_trade · 56 | Medium Quality Bear Skin #13751 + gold 15 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L57) Ohh, friends, always, things, bear, best • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Bear-hide Boots #2903 · exp 50 |
| event\_trade · 63 | Low Quality Bear Skin #13750 + gold 5 | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Chanda_Miller.lua#L64) making, belts, bear, hope, love • Faction Karana Residents #345 2 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Bear-hide Belt #2904 · exp 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03728

**Crumpy Irontoe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Crumpy_Irontoe.lua)

NPC candidates 4206

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Crumpy_Irontoe.lua#L11) Bug, Unless, Irontoe, caress, boot, head · question |

## T03729

**Gnasher Furgutt** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gnasher_Furgutt.lua)

NPC candidates 4181

**Inputs** · hail / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gnasher_Furgutt.lua#L3) Gnasher, yourself, friends, mcneal, places, alone · standing, question |
| event\_say · 4>5 | e.message:findi("yes") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gnasher_Furgutt.lua#L6) believe, leave · standing |
| event\_say · 4>7 | e.message:findi("yes") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gnasher_Furgutt.lua#L8) Gnasher, Gnasher's, watchers, friends, friend, gnolls, calls · standing |
| event\_say · 10 | e.message:findi("no") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gnasher_Furgutt.lua#L11) Wrong, answer • attack player.Name |
| event\_trade · 19 | A tattered note #18800 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gnasher_Furgutt.lua#L20) weapons, mcneal, stout, next · request • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • QuestReward Case of Blackburrow Stout #13131 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03730

**Gornolin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gornolin.lua)

NPC candidates 4003

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "nosell", 1000 |
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 7 | e.timer == "nosell" | stop\_timer "nosell" |
| event\_timer · 10 | e.timer == "pick\_up" | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gornolin.lua#L12) Another, rubbish, trailer, ground, found, lucky |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Gornolin.lua#L19) Gornolin, Zot, traveling, merchant, traveler, fellow, offer · greeting |

## T03731

**Guard Bixby** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Bixby.lua)

NPC candidates 4063

**Inputs** · blackburrow \| gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Bixby.lua#L3) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |

## T03732

**Guard Cheslin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua)

NPC candidates 4081

**Inputs** · hail / father sent me / donation.\* temple.\* thunder \| donate.\* temple.\* thunder / drop / illusion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L3) Guard, Cheslin, Sydwend, Feel, Qeynos, adventurer, protect, guards, mighty, serve · greeting |
| event\_say · 4 | e.message:findi("father sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L5) Qeynos, formidable, antonius, opponent, training, beware · warning, greeting |
| event\_say · 6 | e.message:findi("donation.\* temple.\* thunder") or e.message:findi("donate.\* temple.\* thunder") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L7) Leopold, creature, esteemed, injured, course, donate • SummonCursorItem A Donation #13295 |
| event\_say · 9 | e.message:findi("drop") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L10) \[Illusion\] · Illusion, dropped, cards, seem |
| event\_say · 11 | e.message:findi("illusion") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L12) Illusion, Darn, somewhere, probably, dropped, during, minute · directions, standing, question |
| event\_trade · 19 | Ebon Lotus #13904 + Library of Erudin #13905 + Chrono Cyclone #13906 + Diamond Vale #13907 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L20) Qeynos, Cheslin, Master, Chesgard, Knights, Thunder, assisting, swordsman, trouble, father, follow • Faction Guards of Qeynos #262 20 • Faction Antonius Bayle #219 3 • Faction Corrupt Qeynos Guards #230 -3 • Faction Circle of Unseen Hands #223 -5 • Faction Merchants of Qeynos #291 2 • QuestReward A Sealed Letter #18839 · XP 1500 · coin math.random(9)c math.random(9)s math.random(2)g 0p |
| event\_trade · 27 | Ebon Lotus #13904 or Library of Erudin #13905 or Chrono Cyclone #13906 or Diamond Vale #13907 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L28) \[illusion\] · Wow, Ebon, Lotus, Library, Erudin, Chrono, Cyclone, Diamond, Vale, Man, illusion, together, thought, cards |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 38 | e.wp == 1 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L39) travelers, protect, fellow, guards, return · request, greeting • signal Hefax\_Tinmar · 4142, 1 • signal Mogan\_Delfin · 4001, 1 |
| event\_waypoint\_arrive · 42 | e.wp == 3 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L43) Fear, Cheslin, masterful, travelers, protect, simple • [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L45) drop · question |
| event\_waypoint\_arrive · 46 | e.wp == 4 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L47) Fear, Cheslin, masterful, travelers, protect, simple • [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L49) drop · question |
| event\_waypoint\_arrive · 50 | e.wp == 7 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L51) Fear, Cheslin, masterful, travelers, protect, simple • [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L53) drop · question |
| event\_waypoint\_arrive · 54 | e.wp == 9 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L55) Fear, Cheslin, masterful, travelers, protect, simple • [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L57) drop · question |
| event\_waypoint\_arrive · 58 | e.wp == 11 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Cheslin.lua#L59) \[illusion\] · Darn, illusion, playing, anyone, return, cards · request |

## T03733

**Guard Leopold** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Leopold.lua)

NPC candidates 4061

**Inputs** · hail / donation.\* temple.\* thunder \| donate.\* temple.\* thunder / blackburrow \| gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Leopold.lua#L3) Qeynos, Hills, creatures, surprised, vicious, moving, stands · greeting · variable |
| event\_say · 4 | e.message:findi("donation.\* temple.\* thunder") or e.message:findi("donate.\* temple.\* thunder") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Leopold.lua#L5) Temple, Thunder, Guard, Cheslin, members, donate, father, member, along • SummonCursorItem A Donation #13294 |
| event\_say · 7 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Leopold.lua#L8) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_waypoint\_arrive · 13 | e.wp == 2 | DoAnim 29 |

## T03734

**Guard Monroe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Monroe.lua)

NPC candidates 4068

**Inputs** · blackburrow \| gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Monroe.lua#L3) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_spawn · - | — | set\_timer "wave", 75000 |
| event\_timer · - | — | DoAnim 29 |

## T03735

**Guard Nash** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Nash.lua)

NPC candidates 4066

**Inputs** · blackburrow \| gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Nash.lua#L3) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_waypoint\_arrive · 8 | e.wp == 1 | DoAnim 29 |

## T03736

**Guard Philbin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Philbin.lua)

NPC candidates 4062

**Inputs** · blackburrow \| gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Philbin.lua#L3) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |

## T03737

**Guard Westyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Westyn.lua)

NPC candidates 4033

**Inputs** · blackburrow \| gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Guard_Westyn.lua#L3) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |

## T03738

**Hadden** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hadden.lua)

NPC candidates 4189

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hadden.lua#L3) Qeynos, merchant, planning, traveler, fishing, friends · greeting, trade |

## T03739

**Hefax Tinmar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua)

NPC candidates 4142

**Inputs** · hail / patrol / antonius / kane / captain / jaggedpine / guild.\* house / blackburrow \| gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L2) already, feel, safe |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L8) \[patrols\] · apologize, scarcity, traveler, patrols, protect · greeting |
| event\_say · 9 | e.message:findi("patrol") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L10) \[Antonius Bayle's\] · Antonius, Bayle's, Qeynos, concentrate, protecting, citizens, beliefs, nations |
| event\_say · 11 | e.message:findi("antonius") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L12) Antonius, Bayle, Qeynos, Soon, illustrious, governor, peasants, citizen, regular · greeting |
| event\_say · 13 | e.message:findi("kane") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L14) \[captains / Jaggedpine / guild house\] · Kane, Bayle, Qeynos, Antonius, Jaggedpine, Stealing, complements, commander, captains, marshall, command |
| event\_say · 15 | e.message:findi("captain") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L16) Captain, Linarius, Grafe, Tillin, Brightheart, Field, Marshall, Ralem, Christoff, commanded, brigades, dragoons, brigade, divided |
| event\_say · 17 | e.message:findi("jaggedpine") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L18) Jaggedpine, Qeynos, Kane, Antonius, treehuggers, bearskins, community, territory, business · hunt |
| event\_say · 19 | e.message:findi("guild.\* house") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L20) Qeynos, Temple, Thunder, Hall, Sorcery, Life, Silent, Fist, Clan, Steel, Warriors, Wind, Spirit's, Song |
| event\_say · 21 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Hefax_Tinmar.lua#L22) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |

## T03740

**Holly Windstalker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Holly_Windstalker.lua)

NPC candidates 4057

**Inputs** · hail / Protector.\* Pine / jaggedpine \| treefolk / baobob \| chanda \| miller / tunare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Holly_Windstalker.lua#L3) Holly, Windstalker, Protector, Pine, Qeynos, Hills, adventurer, friends, harming, hunting, brings · question · variable |
| event\_say · 4 | e.message:findi("Protector.\* Pine") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Holly_Windstalker.lua#L5) \[Jaggedpine Treefolk\] · Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, surroundings, protect, rangers, wolves, along |
| event\_say · 6 | e.message:findi("jaggedpine") or e.message:findi("treefolk") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Holly_Windstalker.lua#L7) \[Tunare\] · Jaggedpine, Treefolk, Surefall, Glade, Tunare, Mother, Cros, partner, service, allies, druid, loyal |
| event\_say · 8 | e.message:findi("baobob") or e.message:findi("chanda") or e.message:findi("miller") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Holly_Windstalker.lua#L9) Baobob, Miller, Chanda, Plains, Karana, Tunare, Surefall, Glade, encourage, mention, nothing, trouble, people · hunt |
| event\_say · 10 | e.message:findi("tunare") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Holly_Windstalker.lua#L11) Tunare, Mother, Norrath, cultivated, humanity, ancient, seed, soil |

## T03741

**Isabella Cellus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Isabella_Cellus.lua)

NPC candidates 4096

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Isabella_Cellus.lua#L11) meet, nice · greeting · variable |

## T03742

**Konem Matse** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Konem_Matse.lua)

NPC candidates 4072

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Konem_Matse.lua#L3) Perfect, myself, stroll, hills, young, fine · greeting, question · variable |
| event\_trade · 18 | Message to Konem #18921 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Konem_Matse.lua#L19) Phin's, Phin, always, friend, hasn't, fault, order · request, question • Faction Silent Fist Clan #309 5 • Faction Guards of Qeynos #262 1 • Faction Ashen Order #361 1 • QuestReward Grathin's Invoice #18922 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03743

**Lars McMannus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua)

NPC candidates 4000

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / brenzl / junth / wolves of the north

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L3) Lars, Clan, mcmannus · greeting |
| event\_say · 4 | e.message:findi("halas") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L5) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 6 | e.message:findi("frostbite") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L7) Frostbite, trusty, found, wolf |
| event\_say · 8 | e.message:findi("ulrich") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L9) siblings, brother, oldest |
| event\_say · 10 | e.message:findi("misla") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L11) sister |
| event\_say · 12 | e.message:findi("einhorst") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L13) Halas, father · greeting |
| event\_say · 14 | e.message:findi("sera") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L15) youngest, sister, clan |
| event\_say · 16 | e.message:findi("brenzl") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L17) brother, bowyer, maker, fine |
| event\_say · 18 | e.message:findi("junth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L19) brother |
| event\_say · 20 | e.message:findi("wolves of the north") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Lars_McMannus.lua#L21) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |

## T03744

**Marton Sayer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua)

NPC candidates 4065

**Inputs** · hail / powerful dog / gnoll slayer / potential / joseph \| son

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L4) \[powerful dog\] · especially, provisions, encounter, knowledge, powerful · greeting |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("powerful dog") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L6) \[Gnoll Slayer\] · Lord, Elgnub, Joseph, Gnoll, Slayer, encountered, against, chance, common, infant |
| event\_say · 2>7 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("gnoll slayer") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L8) Gnoll, Slayer, Sayers, Joseph, Sayer, generations, longsword, ferocity, precious, battle |
| event\_say · 2>9 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("potential") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L10) Gnoll, Slayer, Alas, Alone, enchantment, explained, potential, searching, imbedded · request, directions |
| event\_say · 2>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("joseph") or e.message:findi("son") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L12) Joseph, Sayer, Mira, believe, infant, least, speak, safe |
| event\_say · 14>15 | otherwise → e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L16) especially, provisions, welcome, gnolls, headed · greeting |
| event\_trade · 24 | Baby Joseph Sayer #12204 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L25) \[true potential\] · Baby, Joseph, Momma, Lord, Elgnub, Gnoll, Slayer, adventurer, potential, snatched, rescued, slayer' • Faction Merchants of Qeynos #291 20 • Faction Circle of Unseen Hands #223 -4 • Faction Antonius Bayle #219 3 • Faction Coalition of Tradefolk #229 2 • Faction Guards of Qeynos #262 4 • QuestReward Gnoll Slayer #5416 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Gnoll's Eye #8357 + Journal of Greater Enchantment #8356 + Gnoll Slayer #5416 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Marton_Sayer.lua#L33) Gnoll, Slayer, Qeynos, forgotten, returned, strength, journal, service • Faction Merchants of Qeynos #291 200 • Faction Circle of Unseen Hands #223 -40 • Faction Antonius Bayle #219 30 • Faction Coalition of Tradefolk #229 20 • Faction Guards of Qeynos #262 40 • QuestReward Gnoll Slayer #5417 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03745

**Mira Sayer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Mira_Sayer.lua)

NPC candidates 4064

**Inputs** · hail / tax / crying

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Mira_Sayer.lua#L4) problems, bandits, careful, welcome, brings · warning, greeting, question · variable |
| event\_say · 5 | e.message:findi("tax") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Mira_Sayer.lua#L6) uncontrollably, tear-filled, looks, eyes, sobs • Faction Merchants of Qeynos #291 -1 |
| event\_say · 8 | e.message:findi("crying") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Mira_Sayer.lua#L9) Flynn, Antonius, highwayman, dreadful, halfling, retrieve, payment · directions |

## T03746

**Misty Storyswapper** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Misty_Storyswapper.lua)

NPC candidates 4023

**Inputs** · hail / Guard McCluskey

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Misty_Storyswapper.lua#L3) Nice, Guard, mccluskey, fellow, inform, profit, bard · variable |
| event\_say · 4 | e.message:findi("Guard McCluskey") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Misty_Storyswapper.lua#L5) Guard, honorable, mccluskey, buried, boxed, stay · standing |

## T03747

**Mogan Delfin** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Mogan_Delfin.lua)

NPC candidates 4001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Mogan_Delfin.lua#L2) already, feel, safe |

## T03748

**Neclo Rheslar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Neclo_Rheslar.lua)

NPC candidates 4032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Neclo_Rheslar.lua#L3) Watch, citizen, vicious, beasts, today, step · greeting |
| event\_trade · 10 | Note to Neclo #18823 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Neclo_Rheslar.lua#L11) Daenor, Here's, Practice, protect, friend, useful, harsh, world · greeting • Faction Order of Three #342 5 • Faction Bloodsabers #221 -1 • Faction Guards of Qeynos #262 1 • Faction Opal Darkbriar #296 -1 • QuestReward Spell: Minor Shielding #15288 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03749

**Niclaus Ressinn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua)

NPC candidates 4060

**Inputs** · hail / undead / parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L3) Niclaus, Ressinn, Paladin, Life, Qeynos, Hills, High, Priestess, Jahnda, prowling, received, scouting, reports, orders · greeting · variable |
| event\_say · 4 | e.message:findi("undead") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L5) Bertoxxulous, bertoxxulous', adventurers, misfortune, clutching, obviously |
| event\_say · 6>7 | e.message:findi("parchment") → player:GetFaction(NPC) \< 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L8) Qeynos, knowledge, anything, decipher, discover, evidence · request, question • SummonCursorItem Torn Parchment #13718 |
| event\_trade · 17 | Note to Niclaus #18970 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L18) Norrath, Rodcet, Jahnda, Bertoxxulous, assistance, skeletons, becoming, evidence, gathered · request • set\_global "niclaus", "1", 1, "H12" |
| event\_trade · 20 | eq.get\_qglobals(NPC,player)\["niclaus"\] == "1" and Putrid Rib Bone #13722 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L21) Excellent, Rodcet, Jahnda, Temple, Life, Bertoxxlous, Norrath, Plaguebringer, appreciation, influence, evidence, efforts, minions · request, gratitude • delete\_global "niclaus" • Faction Priests of Life #341 50 • Faction Knights of Thunder #280 15 • Faction Guards of Qeynos #262 25 • Faction Bloodsabers #221 -12 • Faction Antonius Bayle #219 7 • QuestReward copper math.random(0,10) · Pouch of Evidence #13724 · exp 4000 |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 32 | returned | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L33) thanks, guess, quite · gratitude |
| event\_waypoint\_arrive · 38 | e.wp == 4 or e.wp == 8 | DoAnim 62 |
| event\_waypoint\_arrive · 42 | e.wp == 6 | DoAnim 29 |
| event\_waypoint\_arrive · 44 | e.wp == 7 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L45) Guard, Geupal, gather, undead, quick, ruins, near · request |
| event\_waypoint\_arrive · 47 | e.wp == 9 | DoAnim 7 |
| event\_waypoint\_arrive · 49 | e.wp == 10 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Niclaus_Ressinn.lua#L50) Shh, congregate, eventually, amongst, protect, fiends |

## T03750

**Pyzjn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Pyzjn.lua)

NPC candidates 4015

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 4 and ZoneTime \< 19 | depop\_with\_timer |
| event\_say · 28>29 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Pyzjn.lua#L30) Pyzjn, Master, Varsoon, Bruax, Plaguebringer, painful, working, oozing, worthy, death · greeting, standing, conflict · variable |
| event\_say · 28>31 | e.message:findi("hail") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Pyzjn.lua#L32) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T03751

**Rephas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua)

NPC candidates 4037

**Inputs** · hail / karana

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L4) \[Karana's\] · Aagggh, Far, Karana's, wrath, call · standing |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("karana") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L10) Heh, Ignorant, Begone, stupidity · standing |
| event\_say · 8>11 | e.message:findi("karana") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L19) beauties, cooking, recipe, secret, meaty · request |
| event\_trade · 21 | player:GetFactionValue(NPC) \>= -100 and Rat Ears #13072 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L22) Karana, course, eating, fields, little, enjoy • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward Grilled Rat Ears #13719 · exp 100 |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= -100 and Grilled Rat Ears #13719 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L30) Wha, Rephas, acquired, ain't, guess, hands, least · request, directions, question • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward pool Tattered Cloth Sandal #1038 \| Fish Scales #13076 \| Spell: Weaken #15041 \| Spell: Lull #15208 \| Spell: True North #15205 · exp 100 |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= -100 and Giant Rat Ear #13050 + Giant Rat Ear #13050 + Giant Rat Ear #13050 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L38) Wow, Bigger'n, You've, Karana, grizzly, running, varmint, earned, friend · gratitude, question • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward Rat Ear Pie #18103 · exp 140 |
| event\_trade · 45 | Assorted Research pg1 #27428 + Assorted Research pg2 #27429 + Assorted Research pg3 #27430 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rephas.lua#L46) Juegile, compiling, finished, research, missing, exact · request, gratitude • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward An Enchanted Book #27431 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03752

**Rilca Leafrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rilca_Leafrunner.lua)

NPC candidates 4054

**Inputs** · hail / for you / invasion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(1200000,3600000) |
| event\_timer · 6 | e.timer == "depop" | depop\_with\_timer |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rilca_Leafrunner.lua#L13) \[for me\] · importance, seems, speak, wish · directions, question |
| event\_say · 14 | e.message:findi("for you") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rilca_Leafrunner.lua#L15) \[invasion\] · Surefall, Blackburrow, information, encryption, couriers, invasion, marching · request |
| event\_say · 16 | e.message:findi("invasion") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rilca_Leafrunner.lua#L17) Apparently, Jaggedpine, Surefall, While, information, assistance, entrance, invasion, believe |
| event\_trade · 24 | Marching Orders #15931 + Invasion Plans #15932 + Area Maps of Qeynos Hills #15933 + Encryption Key #15934 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Rilca_Leafrunner.lua#L25) Surefall, documents, actually, prepared, defense, exactly · conflict • QuestReward Club of Gnoll Bashing #15935 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03753

**Scruffy** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Scruffy.lua)

NPC candidates 4155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 9>11 | NPC.Grid == 13 and e.wp == 3 → zoneTime \> 18 or math.random(100) \< 20 | depop\_with\_timer |

## T03754

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Sir_Edwin_Motte.lua)

NPC candidates 4077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Sir_Edwin_Motte.lua#L3) Sir, Edwin, Motte, Freeport, championship, eradicator, creatures, encounter, greatness · greeting · variable |

## T03755

**Talym Shoontar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Talym_Shoontar.lua)

NPC candidates 4157

**Inputs** · hail / hager / poach / collect / no / surefall

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Talym_Shoontar.lua#L11) Antonica, Surefall, Glade, Hager, Sureshot, friend, happen, alive, visit · directions, greeting, question |
| event\_say · 12 | e.message:findi("hager") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Talym_Shoontar.lua#L13) Hager, Sureshot, Protectors, Pine, Surefall, Glade, protect, charge, ranger, thinks, wrong |
| event\_say · 14 | e.message:findi("poach") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Talym_Shoontar.lua#L15) \[collect the bounty / no\] · Excuse, collect, answer, better, bounty, hunter · request, question |
| event\_say · 16 | e.message:findi("collect") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Talym_Shoontar.lua#L17) practice, friends, nearby, gypsy, whelp |
| event\_say · 18 | e.message:findi("no") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Talym_Shoontar.lua#L19) market, heard, skins, kind |
| event\_say · 20 | e.message:findi("surefall") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Talym_Shoontar.lua#L21) Surefall, Glade, Jaggedpine, Forest, Home, bearskins, clinking, already, rangers, druids |

## T03756

**Tol Nicelot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tol_Nicelot.lua)

NPC candidates 4205

**Inputs** · hail / moodoro / nolusia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tol_Nicelot.lua#L3) strangers, waste |
| event\_say · 4 | e.message:findi("moodoro") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tol_Nicelot.lua#L5) Moodoro, Finharn, Qeynos, Nolusia, execution, indulging, babbling, executed, visiting |
| event\_say · 6 | e.message:findi("nolusia") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tol_Nicelot.lua#L7) Nolusia, Craftkeepers, Erudin, Palace, guildmaster, member, lives |

## T03757

**Tovax Vmar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tovax_Vmar.lua)

NPC candidates 4020

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tovax_Vmar.lua#L4) alone, leave, heck, mind · standing, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tovax_Vmar.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_waypoint\_arrive · 17>20>26 | NPC.Grid == 13 → e.wp == 3 → ZoneTime \> 6 or math.random(100) \< 20 | depop\_with\_timer |
| event\_waypoint\_arrive · 38>39 | NPC.Grid \> 20 and NPC.Grid \< 26 → e.wp == 2 or e.wp == 3 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Tovax_Vmar.lua#L40) letter, losing, s'ragg, head |

## T03758

**Varsoon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Varsoon.lua)

NPC candidates 4171

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | NPC.SpawnPointID == 365105 or NPC.SpawnPointID == 365106 | set\_timer "depop", 8640000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" |
| event\_waypoint\_arrive · 19>20 | NPC.Grid == 26 and despawntime == 1 → e.wp == 0 and ZoneTime \> 4 and ZoneTime \< 19 | depop\_with\_timer |
| event\_say · 28 | e.message:findi("hail") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Varsoon.lua#L29) ignorance, address, dare, doom, thus · request, question • attack player.Name |
| event\_death\_complete · - | — | spawn2 Varsoon\_the\_Undying · 4190, 26, 0, xloc, yloc, zloc, hloc |

## T03759

**Wyle Bimlin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Wyle_Bimlin.lua)

NPC candidates 4073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 14 | e.timer == "pick\_up" | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Wyle_Bimlin.lua#L16) Another, rubbish, trailer, ground, found, lucky |
| event\_say · 22 | e.message:findi("hail") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeytoqrg/Wyle_Bimlin.lua#L23) Feeling, Zap, Doodle, Tonic, Matter, upside-down, footsteps, whichever, minutes, energy · request, greeting, question |


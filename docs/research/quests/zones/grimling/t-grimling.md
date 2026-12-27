# Grimling Forest · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[an imprisoned grimling](#t01478) · [Bookkeeper Leaha](#t01463) · [Captain Darznel](#t01464) · [Captain Necin](#t01465) · [Danarin](#t01479) · [Derrin](#t01480) · [General Staginar](#t01466) · [GrimlingWar](#t01481) · [Husman](#t01482) · [Merchant Hamarr](#t01467) · [miners](#t01485) · [Necin](#t01483) · [Royal Khala Dun](#t01468) · [Scout Danarin](#t01469) · [Scout Derrin](#t01470) · [Scout Husman](#t01471) · [script init](#t01486) · [Sergeant Cursah](#t01472) · [Sergeant Tidwah](#t01473) · [Spiritist Darah](#t01474) · [Spiritist Roleko](#t01475) · [Vadrel](#t01484) · [Veteran Darznel](#t01476) · [Veteran Vadrel](#t01477)

## T01478

**an imprisoned grimling** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/an_imprisoned_grimling.lua)

NPC candidates 167192

**Inputs** · hail / things / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/an_imprisoned_grimling.lua#L3) Things, looks, eyes, kill, wild · hunt |
| event\_say · 4 | e.message:findi("things") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/an_imprisoned_grimling.lua#L5) Big, catman, jail, kill · request, hunt |
| event\_say · 6 | e.message:findi("key") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/an_imprisoned_grimling.lua#L7) Hurry, change, locks, trust, kill, soon · hunt, standing • SummonCursorItem Forked Prison Key #5976 |

## T01463

**Bookkeeper Leaha** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Bookkeeper_Leaha.lua)

NPC candidates 167198

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Bookkeeper_Leaha.lua#L3) assistance, friend · question |
| event\_trade · 10 | Daily Status Report #6219 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Bookkeeper_Leaha.lua#L11) What's, Kuash, Run, Hollowshade, Guard, Kliknaw, Khala, Dun, aggravation, particular, slacking, whomever, citizen · request, question • [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Bookkeeper_Leaha.lua#L12) sighs • Faction Vah Shir Crusaders #1552 1 • QuestReward Daily Status Report #6220 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01464

**Captain Darznel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua)

NPC candidates 167499

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua#L3) assistance, friend · question |
| FieldPackTurnIn · - | — | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua#L8) Judging, documentation, formulate, linguists, shouldn't, decipher |
| FieldPackTurnIn · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua#L9) You're, Garrison, Officer, engagements, authorized, leadership, promotion, successes · request, greeting · variable |
| FieldPackTurnIn · - | — | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua#L10) Right, Speak, Captain, Necin, Soldier's, Medallion, Hero, Shar, Vahl, Officer's, Satchel, Locked, Sergeant, Cursah · directions, gratitude |
| FieldPackTurnIn · - | — | QuestReward Security Satchel #17132 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Garrison Enlistment Forms #8471 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua#L18) Let's, everything, correct, signed, brave, count • [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua#L19) Polished, Acrylia, Sphere, Scout, Husman, Adventurers, against, leading, parties, raiding, results · request • [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Darznel.lua#L20) Scouts, Danarin, Derrin, Place, Garrison, Complete, intelligence, documents, promotion, grimling, reports · request • QuestReward Garrison Field Pack #17130 + Polished Acrylia Sphere #3681 |
| event\_trade · 23 | Sealed Field Pack #8480 | FieldPackTurnIn FieldPackTurnIn e • QuestReward Jharin Officer's Cloak #8414 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Sealed Field Pack #8483 | FieldPackTurnIn FieldPackTurnIn e • QuestReward Khati Sha Officer's Cloak #8415 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Sealed Field Pack #8481 | FieldPackTurnIn FieldPackTurnIn e • QuestReward Khala Dun Officer's Cloak #8416 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Sealed Field Pack #8472 | FieldPackTurnIn FieldPackTurnIn e • QuestReward Dar Khura Officer's Cloak #8417 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Sealed Field Pack #8482 | FieldPackTurnIn FieldPackTurnIn e • QuestReward Taruun Officer's Cloak #8418 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01465

**Captain Necin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Necin.lua)

NPC candidates 167200

**Inputs** · hail / soldier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Necin.lua#L3) accomplished, dangerous, looking, mission, soldier · greeting · variable |
| event\_say · 4 | e.message:findi("soldier") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Necin.lua#L5) Husman, Danarin, Derin, resulting, soldier's, acquire, details, mission · request |
| event\_trade · 12 | Soldier's Chest #4397 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Necin.lua#L13) objectives, carefully, offensive, preparing, friendly · request • QuestReward Map of Grimling Forest #4398 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 16 | Map of Grimling Forest #4398 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Captain_Necin.lua#L17) Form, briefing, meeting, officer, outpost, outside • QuestReward none · XP 50000 · coin 0c 0s 0g 0p • unique\_spawn #Captain\_Necin · 167689, 31, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #Sergeant\_Jherum · 167691, 0, 0, -489, -1075, 3.5, 224 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01479

**Danarin** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Danarin.lua)

NPC candidates 167604, 167035, 167681

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SignalEvent · 47 | e.signal == 1 | spawn2 ##Scout\_Danarin · ROOTED\_CAT\_TYPE, 0, 0, cat.X, cat.Y, cat.Z, cat.Heading • depop\_all WALKING\_CAT\_TYPE • set\_timer "start", 30000 • FlipFlags FlipFlags true • spawn\_condition "grimling", 2, 0 |
| SignalEvent · 56 | e.signal == 2 | stop\_timer "wave" • FlipFlags FlipFlags false • spawn\_condition "grimling", 2, 1 |
| SignalEvent · 56>60>61 | e.signal == 2 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TOWN\_CAT\_TYPE) → victory | SetTimer 1 |
| SignalEvent · 67 | e.signal == 3 | DepopCamps DepopCamps • set\_timer "repop", 1000 |
| TimerEvent · 74>75 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave |
| TimerEvent · 74>77 | e.timer == "wave" → otherwise | stop\_timer "wave" |
| TimerEvent · 80 | e.timer == "start" | stop\_timer "start" |
| TimerEvent · 80>82 | e.timer == "start" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave • set\_timer "wave", 100000 + math.random(1, 10) \* 1000 |
| TimerEvent · 86 | e.timer == "repop" | stop\_timer "repop" • RepopCamps RepopCamps |
| SpawnWave · - | — | GetRandomsMaxTwo GetRandomsMaxTwo #SPAWNS, math.random(2, 5) |
| SpawnWave · - | — | spawn2 spawnType, spawn.grid, 0, spawn.x, spawn.y, spawn.z, 0 |
| SpawnWave · - | — | SetTimer 1800000 |
| DanarinDeath · - | — | [L137 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Danarin.lua#L137) ancestors, overcome, journey, spirit, realm · directions |
| DanarinDeath · - | — | signal GovernorTwo · GOVERNOR\_TYPE, 2 |
| DanarinWaypointArrive · 142 | e.wp == 3 | [L143 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Danarin.lua#L143) advantages, important, approach, surprise, element |
| DanarinWaypointArrive · 144 | e.wp == 6 | [L145 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Danarin.lua#L145) Fight, preparations, grimlings, important, command, friends · directions |
| DanarinWaypointArrive · 146 | e.wp == 9 | signal GovernorTwo · GOVERNOR\_TYPE, 1 |
| DanarinWaypointDepart · 152 | e.wp == 6 | [L153 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Danarin.lua#L153) Vah, Shir, Attack, honor · conflict • signal GovernorTwo · GOVERNOR\_TYPE, 3 |
| DanarinTimer · 160 | e.timer == "depop" | stop\_timer "depop" • depop |
| DanarinTimer · 164 | e.timer == "pause" | stop\_timer "pause" • set\_timer "depop", 8000 • MoveTo 261, -985, 7.2, 227, true |
| DanarinTrade · 175 | Grimling Officer's Tooth #4374 | [L176 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Danarin.lua#L176) Congratulations, Continue, Leave, successfully, conducting, encampment, completed, signifies · standing · variable • QuestReward Silver Lined Copper Medal of War #4375 · XP 5000 · coin 0c 0s 0g 0p • signal GovernorTwo · GOVERNOR\_TYPE, 2 • spawn2 #Scout\_Danarin · WALKING\_CAT\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • set\_timer "pause", 3000, mob • depop |
| DanarinTrade · - | — | return\_items NPC, player, e.trade |
| DepopCamps · 214>223 | npcList → npc.valid and campHashMap\[npc.SpawnPointID\] | Depop true |
| RepopCamps · - | — | SetTimer 1 |
| GrimlingSpawn · - | — | set\_timer "depop", 600000 |
| GrimlingTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.timer GOVERNOR\_TYPE TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.signal GOVERNOR\_TYPE SignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.waypoint\_arrive WALKING\_CAT\_TYPE DanarinWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.waypoint\_depart WALKING\_CAT\_TYPE DanarinWaypointDepart |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.timer WALKING\_CAT\_TYPE DanarinTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.death WALKING\_CAT\_TYPE DanarinDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.death ROOTED\_CAT\_TYPE DanarinDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.trade ROOTED\_CAT\_TYPE DanarinTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.spawn typeId GrimlingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.timer typeId GrimlingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Danarin" Event.combat typeId GrimlingCombat |
| event\_encounter\_load · - | — | spawn\_condition "grimling", 2, 1 |

## T01480

**Derrin** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua)

NPC candidates 167587, 167036, 167682

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SignalEvent · 73 | e.signal == 1 | spawn2 ##Scout\_Derrin · ROOTED\_CAT\_TYPE, 0, 0, cat.X, cat.Y, cat.Z, cat.Heading • depop\_all WALKING\_CAT\_TYPE • set\_timer "start", 30000 • FlipFlags FlipFlags true • spawn\_condition "grimling", 3, 0 |
| SignalEvent · 82 | e.signal == 2 | stop\_timer "wave" • FlipFlags FlipFlags false • spawn\_condition "grimling", 3, 1 |
| SignalEvent · 82>86>87 | e.signal == 2 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TOWN\_CAT\_TYPE) → victory | SetTimer 1 |
| SignalEvent · 94 | e.signal == 3 | DepopCamps DepopCamps • set\_timer "repop", 1000 |
| TimerEvent · 101>102>104 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) → cycle == 3 | set\_timer "wave", 60000 + math.random(1, 10) \* 1000 |
| TimerEvent · 101>102>106 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) → cycle == 4 | set\_timer "wave", 35000 + math.random(1, 10) \* 1000 |
| TimerEvent · 101>102>108 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) → cycle == 5 | set\_timer "wave", 100000 + math.random(1, 10) \* 1000 |
| TimerEvent · 101>102 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave |
| TimerEvent · 101>117 | e.timer == "wave" → otherwise | stop\_timer "wave" |
| TimerEvent · 120 | e.timer == "start" | stop\_timer "start" |
| TimerEvent · 120>122 | e.timer == "start" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave • set\_timer "wave", 78000 |
| TimerEvent · 127 | e.timer == "repop" | stop\_timer "repop" • RepopCamps RepopCamps |
| SpawnWave · 156 | extras \> 0 | GetRandoms GetRandoms 3, extras |
| SpawnWave · 181 | spawnPoint \> 0 | spawn2 spawnType, spawn.grid, 0, spawn.x, spawn.y, spawn.z, 0 |
| SpawnWave · - | — | SetTimer 1800000 |
| DerrinDeath · - | — | [L200 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L200) overcome, efforts, spirits, accept, worthy · directions, standing |
| DerrinDeath · - | — | signal GovernorThree · GOVERNOR\_TYPE, 2 |
| DerrinWaypointArrive · 205 | e.wp == 4 | [L206 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L206) Follow, closely, afford, anyone, lost |
| DerrinWaypointArrive · 207 | e.wp == 6 | [L208 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L208) Stay, successful, invasion, certain, officer, survive · request |
| DerrinWaypointArrive · 209 | e.wp == 7 | [L210 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L210) Half, preparations, command, charge, follow, listen · directions |
| DerrinWaypointArrive · 211 | e.wp == 8 | [L212 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L212) Ready, yourselves, grimling, friends, spirits, attack · conflict |
| DerrinWaypointArrive · 213 | e.wp == 11 | [L214 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L214) possession, grimling, assault, officer, remind · request • signal GovernorThree · GOVERNOR\_TYPE, 1 |
| DerrinWaypointDepart · 220 | e.wp == 8 | [L221 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L221) King, Raja, Attack, grimling, cleanse, scourge, land · conflict • signal GovernorThree · GOVERNOR\_TYPE, 3 |
| DerrinTimer · 228 | e.timer == "depop" | stop\_timer "depop" • depop |
| DerrinTimer · 232 | e.timer == "pause" | stop\_timer "pause" • set\_timer "depop", 8000 • MoveTo 865, -1152, 36, 174, true |
| DerrinTrade · 243 | Grimling Officer's Eye #4377 | [L244 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Derrin.lua#L244) Excellent, Completing, accomplished, encampment, dispell, advise, indeed · standing • QuestReward Gold Lined Copper Medal of War #4378 · XP 5000 · coin 0c 0s 0g 0p • signal GovernorThree · GOVERNOR\_TYPE, 2 • spawn2 #Scout\_Derrin · WALKING\_CAT\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • set\_timer "pause", 3000, mob • depop |
| DerrinTrade · - | — | return\_items NPC, player, e.trade |
| DepopCamps · 281>290 | npcList → npc.valid and campHashMap\[npc.SpawnPointID\] | Depop true |
| RepopCamps · - | — | SetTimer 1 |
| GrimlingSpawn · - | — | set\_timer "depop", 600000 |
| GrimlingTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.timer GOVERNOR\_TYPE TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.signal GOVERNOR\_TYPE SignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.waypoint\_arrive WALKING\_CAT\_TYPE DerrinWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.waypoint\_depart WALKING\_CAT\_TYPE DerrinWaypointDepart |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.timer WALKING\_CAT\_TYPE DerrinTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.death WALKING\_CAT\_TYPE DerrinDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.death ROOTED\_CAT\_TYPE DerrinDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.trade ROOTED\_CAT\_TYPE DerrinTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.spawn typeId GrimlingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.timer typeId GrimlingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Derrin" Event.combat typeId GrimlingCombat |
| event\_encounter\_load · - | — | spawn\_condition "grimling", 3, 1 |

## T01466

**General Staginar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua)

NPC candidates 167193

**Inputs** · hail / i am here to serve in the war / what requirements / what key / what high commander / what test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L3) grimling, against, horde, serve · greeting, question · variable |
| event\_say · 4 | e.message:findi("i am here to serve in the war") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L5) Barring, Shar, Vahl, implementation, requirements, challenging, casualties, generation |
| event\_say · 6 | e.message:findi("what requirements") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L7) None, intelligence, information, spiritists, obtained, powerful |
| event\_say · 8 | e.message:findi("what key") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L9) construction, stronghold, commander, knowledge, transport · request |
| event\_say · 10 | e.message:findi("what high commander") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L11) Serve, Golden, Medal, Shar, Vahl, demonstrated, successfully, encampments, competence, completing · request, directions |
| event\_say · 12 | e.message:findi("what test") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L13) Combine, Gooplart's, Gizgargank's, Grikplag's, Gnildaria's, Gnerpokkel's, Gilgaplank's, Vah, Shir, Box, Hero, Shar, Vahl, experienced · request • SummonCursorItem Box of the General's challenge #17867 |
| event\_trade · 21 | Box of the Hero of Shar Vahl #6190 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L22) Soldier, Veteran, Cullin, Show, destruction, opportunity, possession, commander, inflicted · request, hunt, directions, gratitude · variable • QuestReward Staginar's Battle Orders #6191 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Golden Medal of the Shar Vahl #5989 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L28) Soldier, Veteran, Cullin, Show, destruction, opportunity, possession, commander, inflicted · request, hunt, directions, gratitude · variable • QuestReward Staginar's Battle Orders #6191 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Acrylia Obelisk Half #6192 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L32) Vah, Shir, Upon, stronghold, collected, enchanted, shoulders, grimling · request, gratitude · variable • QuestReward Hollow Acrylia Obelisk #5972 + Enchanted Acrylia Smelting Pot #17868 • set\_timer "talk2", 20000 |
| event\_trade · 36 | otherwise | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "talk2" |
| event\_timer · - | — | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/General_Staginar.lua#L44) stronghold, ancestors, overcome, returned, ventured |

## T01481

**GrimlingWar** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua)

NPC candidates 167621, 167196, 167670, 167673, 167674, 167672, 167671, 167676, 167677, 167675

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckAllArrived · 57 | DEBUG\_MODE | [L57 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L57) Cat, Arrived, message, zone |
| CheckAllArrived · 59>60 | cullinArrived and shiktanArrived and fhelikArrived and kufurArrived and phase == 1 → DEBUG\_MODE | [L60 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L60) Arrived, message, zone |
| CheckAllArrived · 59>62 | cullinArrived and shiktanArrived and fhelikArrived and kufurArrived and phase == 1 → not cullin:IsEngaged() and not shiktan:IsEngaged() and not fhelik:IsEngaged() and not kufur:IsEngaged() | signal GovernorTen · EVENT\_GOVERNOR\_TYPE, 1 |
| callback 70 · - | — | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L71) Men, General, Staginar, demonstrated, competence, appointed, invasion, attempt · standing |
| callback 70 · - | — | set\_timer "talk1", 45 \* ONE\_THOUSAND, shiktan |
| callback 78 · - | — | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L79) commander's, difficult, grimlings, intensely, objective · request, conflict |
| callback 85 · - | — | set\_timer "talk7", 10 \* ONE\_THOUSAND |
| callback 94 · - | — | CheckAllArrived CheckAllArrived |
| callback 102 · - | — | [L103 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L103) Cullin, revered, victory, anyone, leader, people · request |
| callback 107 · - | — | CheckAllArrived CheckAllArrived |
| callback 116 · - | — | [L117 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L117) Cullin, revered, victory, anyone, leader, people · request |
| callback 122 · - | — | CheckAllArrived CheckAllArrived |
| callback 133 · - | — | [L134 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L134) Cullin, revered, victory, anyone, leader, people · request |
| callback 143 · - | — | CheckAllArrived CheckAllArrived |
| Move · 189 | MOVES\[typeID\]\[moveN\] | MoveTo coords.x, coords.y, coords.z, coords.h, true |
| DepopCamps · 197 | DEBUG\_MODE | [L197 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L197) Depoping, Camps, message, zone |
| DepopCamps · 201>210 | npcList → npc.valid and campHashMap\[npc.SpawnPointID\] | Depop true |
| RepopCamps · 219 | DEBUG\_MODE | [L219 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L219) Repoping, Camps, message, zone |
| RepopCamps · - | — | SetTimer 1 |
| SpawnWave · 268 | DEBUG\_MODE | [L268 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L268) Wave, Spawn, message, zone |
| SpawnWave · 275 | campIdx == 1 | GetRandoms GetRandoms #camp, waveSize + 1 |
| SpawnWave · 277 | otherwise | GetRandoms GetRandoms #camp, waveSize |
| SpawnWave · 286>288 | coords.hc and math.random(100) \<= 3 → DEBUG\_MODE | [L288 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L288) High, Commander, Spawn, message, zone |
| SpawnWave · - | — | spawn2 typeID, coords.g, 0, coords.x, coords.y, coords.z, coords.h |
| WarSignalEvent · 321>322 | e.signal == 1 → DEBUG\_MODE | [L322 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L322) Phase, 2, Start, message, zone |
| WarSignalEvent · 321 | e.signal == 1 | spawn2 Veteran\_Cullin · CULLIN2\_TYPE, 0, 0, loc.x, loc.y, loc.z, loc.h • spawn2 Veteran\_Fhelik · FHELIK2\_TYPE, 0, 0, loc.x, loc.y, loc.z, loc.h • spawn2 Veteran\_Kufur · KUFUR2\_TYPE, 0, 0, loc.x, loc.y, loc.z, loc.h • spawn2 Veteran\_Shiktan · SHIKTAN2\_TYPE, 0, 0, loc.x, loc.y, loc.z, loc.h • depop\_all CULLIN1\_TYPE • depop\_all FHELIK1\_TYPE • depop\_all KUFUR1\_TYPE • depop\_all SHIKTAN1\_TYPE • FlipFlags FlipFlags true • set\_timer "spawn", 60000 • spawn\_condition "grimling", 6, 0 |
| WarSignalEvent · 321>339 | e.signal == 1 → DEBUG\_MODE | AddItem ? #2661 · 1, true • AddItem ? #2661 · 1, true • AddItem ? #2661 · 1, true • AddItem ? #2661 · 1, true |
| WarSignalEvent · 351>352 | e.signal == 2 → DEBUG\_MODE | [L352 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L352) Phase, 3, Start, message, zone |
| WarSignalEvent · 351 | e.signal == 2 | stop\_timer "spawn" |
| WarSignalEvent · 351>355 | e.signal == 2 → victory | set\_timer "cleanup", 300000 • DisableCat DisableCat cullin • DisableCat DisableCat shiktan • DisableCat DisableCat kufur • DisableCat DisableCat fhelik |
| WarSignalEvent · 351>361 | e.signal == 2 → otherwise | set\_timer "cleanup", 10000 |
| WarSignalEvent · 351>364 | e.signal == 2 → phase == 2 | set\_timer "repop", 305000 |
| WarTimerEvent · 372 | e.timer == "spawn" | SpawnWave SpawnWave • set\_timer "spawn", t |
| WarTimerEvent · 377 | e.timer == "cleanup" | stop\_timer "cleanup" • stop\_timer "spawn" • spawn\_condition "grimling", 6, 1 • depop CULLIN1\_TYPE • depop CULLIN2\_TYPE • depop FHELIK1\_TYPE • depop FHELIK2\_TYPE • depop KUFUR1\_TYPE • depop KUFUR2\_TYPE • depop SHIKTAN1\_TYPE • depop SHIKTAN2\_TYPE |
| WarTimerEvent · 377>385 | e.timer == "cleanup" → victory | FlipFlags FlipFlags false |
| WarTimerEvent · 377>414 | e.timer == "cleanup" → DEBUG\_MODE | [L414 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L414) Grimling, War, Reset, message, zone |
| WarTimerEvent · 416 | e.timer == "repop" | stop\_timer "repop" • RepopCamps RepopCamps |
| WarFailed · 423 | DEBUG\_MODE | [L423 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L423) War, Failure, message, zone |
| WarFailed · 425 | phase == 2 | [L426 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L426) Nooo, invasion, survived, grunts, hopes, lost |
| WarFailed · 425>428 | phase == 2 → fhelik.valid and fhelik.HP \> 0 | [L429 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L429) Leave, grimlings, comrades, invasion, perished, overrun · standing |
| WarFailed · 425>431 | phase == 2 → kufur.valid and kufur.HP \> 0 | [L432 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L432) Leave, grimlings, comrades, invasion, perished, overrun · standing |
| WarFailed · 425>434 | phase == 2 → shiktan.valid and shiktan.HP \> 0 | [L435 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L435) Leave, grimlings, comrades, invasion, perished, overrun · standing |
| WarFailed · 425>437 | phase == 2 → cullin.valid and cullin.HP \> 0 | [L438 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L438) Leave, grimlings, comrades, invasion, perished, overrun · standing |
| WarFailed · 440>442 | phase == 1 → cullin.valid and cullin.HP \> 0 | [L443 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L443) perished, failed, troops, least |
| WarFailed · 440>445 | phase == 1 → fhelik.valid and fhelik.HP \> 0 | [L446 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L446) comrades, failed, fallen, enemy, least |
| WarFailed · 440>448 | phase == 1 → kufur.valid and kufur.HP \> 0 | [L449 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L449) comrades, failed, fallen, enemy, least |
| WarFailed · 440>451 | phase == 1 → shiktan.valid and shiktan.HP \> 0 | [L452 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L452) comrades, failed, fallen, enemy, least |
| WarFailed · - | — | FlipFlags FlipFlags false |
| WarFailed · - | — | signal GovernorTen · EVENT\_GOVERNOR\_TYPE, 2 |
| WarFailed · 459 | DEBUG\_MODE | depop |
| WarSuccess · 465 | DEBUG\_MODE | [L465 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L465) War, Victory, message, zone |
| WarSuccess · 468 | fhelik.valid | [L469 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L469) Hoorah, Leave, vanquished, commander, grimlings, returning, grimling · standing |
| WarSuccess · 471 | kufur.valid | [L472 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L472) Hoorah, Leave, vanquished, commander, grimlings, returning, grimling · standing |
| WarSuccess · 474 | shiktan.valid | [L475 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L475) Hoorah, Leave, vanquished, commander, grimlings, returning, grimling · standing |
| WarSuccess · - | — | signal GovernorTen · EVENT\_GOVERNOR\_TYPE, 2 |
| Cullin0Hail · 482 | e.message:findi("hail") | [L483 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L483) Veteran, Cullin, acknowledgement, established, grimlings, sanctuary, against · greeting, trade · variable |
| Cullin1Hail · 488 | e.message:findi("hail") | [L489 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L489) Pay, attention, complete, orders, focus · trade · variable |
| Cullin0Trade · 496 | Staginar's Battle Orders #6191 | [L497 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L497) Finally, instructed, together, courage, general, numbers · request • QuestReward none · XP 25 \* ONE\_THOUSAND · coin 0c 0s 0g 0p • set\_timer "beginwar", 20 \* ONE\_THOUSAND |
| Cullin0Trade · 501 | otherwise | return\_items NPC, player, e.trade |
| Cullin2Trade · 509 | Arm of the Grimling High Commander #6270 | [L510 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L510) Vah, Shir, Jharin, optimistic, stronghold, conquered, gratitude, medallion · variable • QuestReward Medallion of the Hero of Shar Vahl #6271 · XP 0 · coin 0c 0s 0g 0p • QuestReward Acrylia Obelisk Half #6192 · XP 0 · coin 0c 0s 0g 0p • WarSuccess WarSuccess |
| Cullin2Trade · 516 | otherwise | return\_items NPC, player, e.trade |
| ReturnItemsTrade · - | — | return\_items NPC, player, e.trade |
| Cullin0Timer · 527 | e.timer == "beginwar" | stop\_timer "beginwar" • spawn2 Veteran\_Cullin · CULLIN1\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Veteran\_Fhelik · FHELIK1\_TYPE, 0, 0, -1033, -959, 24, 192 • spawn2 Veteran\_Kufur · KUFUR1\_TYPE, 0, 0, -1044, -974, 28, 242 • spawn2 Veteran\_Shiktan · SHIKTAN1\_TYPE, 0, 0, -1060, -968, 31, 38 • Move Move cullin, 1 • set\_timer "endevent", 10800000, cullin • depop |
| Cullin0Timer · 527>530 | e.timer == "beginwar" → DEBUG\_MODE | [L530 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L530) Phase, 1, Start, message, zone |
| Cullin0Timer · 527>538 | e.timer == "beginwar" → DEBUG\_MODE | AddItem ? #2661 · 1, true • AddItem ? #2661 · 1, true • AddItem ? #2661 · 1, true • AddItem ? #2661 · 1, true |
| Cullin1Timer · 558 | e.timer == "movenext" | stop\_timer "movenext" • Move Move NPC, "next" |
| Cullin1Timer · 562 | e.timer == "talk2" | [L564 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L564) Orders, Shiktan, Kufur, findings, let's, work · question • stop\_timer "talk2" • set\_timer "talk1", 47 \* ONE\_THOUSAND, kufur |
| Cullin1Timer · 567 | e.timer == "talk3" | [L569 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L569) Fhelik, Kufur, Shiktan, stronghold, expected, invasion, position, assault · directions, conflict • stop\_timer "talk3" • set\_timer "talk1", 47 \* ONE\_THOUSAND, fhelik |
| Cullin1Timer · 572 | e.timer == "talk4" | [L574 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L574) Kufur, stronghold, position, soldiers, pressed, attack · conflict • stop\_timer "talk4" • set\_timer "talk2", 47 \* ONE\_THOUSAND, kufur |
| Cullin1Timer · 577 | e.timer == "talk5" | [L579 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L579) Half, Shiktan, Shik, forward, outcome, protect, follow, matter • stop\_timer "talk5" • set\_timer "talk2", 47 \* ONE\_THOUSAND, shiktan |
| Cullin1Timer · 582 | e.timer == "talk6" | [L584 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L584) Follow, desperately, closely, courage, friends, success · request, directions • stop\_timer "talk6" • set\_timer "move2", 10 \* ONE\_THOUSAND |
| Cullin1Timer · 587 | e.timer == "talk7" | [L589 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L589) preparations, position, battle, bloody, indeed • [L590 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L590) commence, attack, ready, soon · conflict • [L591 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L591) commence, attack, ready, soon · conflict • [L592 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L592) commence, attack, ready, soon · conflict • stop\_timer "talk7" • set\_timer "talk8", 47 \* ONE\_THOUSAND |
| Cullin1Timer · 595 | e.timer == "talk8" | [L597 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L597) grimling, scourge, fallen, raises, shouts • stop\_timer "talk8" • set\_timer "talk9", 140 \* ONE\_THOUSAND • set\_timer "campdepop", 139 \* ONE\_THOUSAND |
| Cullin1Timer · 601 | e.timer == "campdepop" | stop\_timer "campdepop" • set\_timer "camprepop", 1000 • DepopCamps DepopCamps |
| Cullin1Timer · 606 | e.timer == "camprepop" | stop\_timer "camprepop" • RepopCamps RepopCamps |
| Cullin1Timer · 610 | e.timer == "talk9" | [L612 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L612) cleansing, begin • [L613 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L613) Cut, heard, down • [L614 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L614) Cleave • [L615 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L615) stronghold, battlecry, grimling, dashes, deadly • stop\_timer "talk9" • Move Move cullin, "next" • Move Move shiktan, "next" • Move Move fhelik, "next" • Move Move kufur, "next" |
| Cullin1Timer · 625 | e.timer == "move2" | stop\_timer "move2" • Move Move cullin, "next" |
| Cullin1Timer · 629 | e.timer == "endevent" | signal GovernorTen · EVENT\_GOVERNOR\_TYPE, 2 |
| Fhelik1Timer · 636 | e.timer == "movenext" | stop\_timer "movenext" • Move Move NPC, "next" |
| Fhelik1Timer · 640 | e.timer == "talk1" | [L642 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L642) cleared, handful, reclaim, telling, breath · request • stop\_timer "talk1" • set\_timer "talk4", 47 \* ONE\_THOUSAND, cullin • set\_timer "move1", 10 \* ONE\_THOUSAND |
| Fhelik1Timer · 646 | e.timer == "move1" | stop\_timer "move1" • Move Move NPC, 1 |
| Kufur1Timer · 653 | e.timer == "movenext" | stop\_timer "movenext" • Move Move NPC, "next" |
| Kufur1Timer · 657 | e.timer == "talk1" | [L659 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L659) stronghold, couldn't, scouted, grunts, itself · directions • stop\_timer "talk1" • set\_timer "talk3", 47 \* ONE\_THOUSAND, cullin |
| Kufur1Timer · 662 | e.timer == "talk2" | [L664 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L664) There's, fifteen, follow, glory, least • stop\_timer "talk2" • set\_timer "talk5", 47 \* ONE\_THOUSAND, cullin • set\_timer "move1", 10 \* ONE\_THOUSAND |
| Kufur1Timer · 668 | e.timer == "move1" | stop\_timer "move1" • Move Move NPC, 1 |
| Shiktan1Timer · 675 | e.timer == "movenext" | stop\_timer "movenext" • Move Move NPC, "next" |
| Shiktan1Timer · 679 | e.timer == "talk1" | [L681 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L681) Cullin, excuse, grunts, stick, fine • stop\_timer "talk1" • set\_timer "talk2", 47 \* ONE\_THOUSAND, cullin |
| Shiktan1Timer · 684 | e.timer == "talk2" | [L686 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/GrimlingWar.lua#L686) grimlings, waiting, sharp, steel, taste • stop\_timer "talk2" • set\_timer "talk6", 47 \* ONE\_THOUSAND, cullin • set\_timer "move1", 10 \* ONE\_THOUSAND |
| Shiktan1Timer · 690 | e.timer == "move1" | stop\_timer "move1" • Move Move NPC, 1 |
| WaypointArrived · 699>707>708 | MOVES\[t\] and currentMove\[t\] and MOVES\[t\]\[currentMove\[t\]\] and currentMove\[t\] \> 0 → otherwise → MOVES\[t\]\[currentMove\[t\] + 1\] | set\_timer "movenext", 50 |
| CombatEvent · 716 | not e.joined | Move Move NPC |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.timer EVENT\_GOVERNOR\_TYPE WarTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.signal EVENT\_GOVERNOR\_TYPE WarSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.say CULLIN0\_TYPE Cullin0Hail |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade CULLIN0\_TYPE Cullin0Trade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.timer CULLIN0\_TYPE Cullin0Timer |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.timer CULLIN1\_TYPE Cullin1Timer |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.timer FHELIK1\_TYPE Fhelik1Timer |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.timer KUFUR1\_TYPE Kufur1Timer |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.timer SHIKTAN1\_TYPE Shiktan1Timer |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.say CULLIN1\_TYPE Cullin1Hail |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade CULLIN2\_TYPE Cullin2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.combat CULLIN1\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.combat SHIKTAN1\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.combat FHELIK1\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.combat KUFUR1\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade CULLIN1\_TYPE ReturnItemsTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade FHELIK1\_TYPE ReturnItemsTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade KUFUR1\_TYPE ReturnItemsTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade SHIKTAN1\_TYPE ReturnItemsTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade FHELIK2\_TYPE ReturnItemsTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade KUFUR2\_TYPE ReturnItemsTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.trade SHIKTAN2\_TYPE ReturnItemsTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.waypoint\_arrive CULLIN1\_TYPE WaypointArrived |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.waypoint\_arrive FHELIK1\_TYPE WaypointArrived |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.waypoint\_arrive KUFUR1\_TYPE WaypointArrived |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.waypoint\_arrive SHIKTAN1\_TYPE WaypointArrived |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death CULLIN1\_TYPE WarFailed |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death FHELIK1\_TYPE WarFailed |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death KUFUR1\_TYPE WarFailed |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death SHIKTAN1\_TYPE WarFailed |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death CULLIN2\_TYPE WarFailed |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death FHELIK2\_TYPE WarFailed |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death KUFUR2\_TYPE WarFailed |
| event\_encounter\_load · - | — | register\_npc\_event "GrimlingWar" Event.death SHIKTAN2\_TYPE WarFailed |
| event\_encounter\_load · - | — | spawn\_condition "grimling", 6, 1 |

## T01482

**Husman** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Husman.lua)

NPC candidates 167608, 167034, 167679

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SignalEvent · 72 | e.signal == 1 | spawn2 ##Scout\_Husman · ROOTED\_CAT\_TYPE, 0, 0, cat.X, cat.Y, cat.Z, cat.Heading • depop\_all WALKING\_CAT\_TYPE • set\_timer "start", 30000 • FlipFlags FlipFlags true • spawn\_condition "grimling", 1, 0 |
| SignalEvent · 81 | e.signal == 2 | stop\_timer "wave" • FlipFlags FlipFlags false • spawn\_condition "grimling", 1, 1 |
| SignalEvent · 81>85>86 | e.signal == 2 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TOWN\_CAT\_TYPE) → victory | SetTimer 10000 |
| SignalEvent · 92 | e.signal == 3 | DepopCamps DepopCamps • set\_timer "repop", 1000 |
| TimerEvent · 99>100 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave |
| TimerEvent · 99>102 | e.timer == "wave" → otherwise | stop\_timer "wave" |
| TimerEvent · 105 | e.timer == "start" | stop\_timer "start" |
| TimerEvent · 105>107 | e.timer == "start" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave • set\_timer "wave", 100000 + math.random(1, 10) \* 1000 |
| TimerEvent · 111 | e.timer == "repop" | stop\_timer "repop" • RepopCamps RepopCamps |
| SpawnWave · - | — | GetRandoms GetRandoms #SPAWNS, math.random(2, 5) |
| SpawnWave · - | — | spawn2 spawnType, spawn.grid, 0, spawn.x, spawn.y, spawn.z, 0 |
| SpawnWave · - | — | SetTimer 1800000 |
| HusmanDeath · - | — | [L163 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Husman.lua#L163) mission, failed, life |
| HusmanDeath · - | — | signal GovernorOne · GOVERNOR\_TYPE, 2 |
| HusmanWaypointArrive · 168 | e.wp == 4 | [L169 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Husman.lua#L169) spirits, behind, effort, silent, ahead · request |
| HusmanWaypointArrive · 170 | e.wp == 5 | [L171 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Husman.lua#L171) yourselves, grimling, failure, friends, hearing · hunt |
| HusmanWaypointArrive · 172 | e.wp == 7 | [L173 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Husman.lua#L173) Stay, successfully, grimlings, prepared, officer, reclaim · request • signal GovernorOne · GOVERNOR\_TYPE, 1 |
| HusmanWaypointDepart · 179 | e.wp == 5 | [L180 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Husman.lua#L180) Death, defiance, grimling, menace, claim, king · conflict • signal GovernorOne · GOVERNOR\_TYPE, 3 |
| HusmanTimer · 187 | e.timer == "depop" | stop\_timer "depop" • depop |
| HusmanTimer · 191 | e.timer == "pause" | stop\_timer "pause" • set\_timer "depop", 8000 • MoveTo -325, -1083, 21.2, 219, true |
| HusmanTrade · 202 | Grimling Officer's Scalp #4327 | [L203 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Husman.lua#L203) Successful, Leave, Farewell, momentarily, experience, insignia, service, people · request, gratitude, standing · variable • QuestReward Copper Medal of War #4393 · XP 5000 · coin 0c 0s 0g 0p • signal GovernorOne · GOVERNOR\_TYPE, 2 • spawn2 #Scout\_Husman · WALKING\_CAT\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • set\_timer "pause", 3000, mob • depop |
| HusmanTrade · - | — | return\_items NPC, player, e.trade |
| DepopCamps · 240>249 | npcList → npc.valid and campHashMap\[npc.SpawnPointID\] | Depop true |
| RepopCamps · - | — | SetTimer 1 |
| GrimlingSpawn · - | — | set\_timer "depop", 600000 |
| GrimlingTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.timer GOVERNOR\_TYPE TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.signal GOVERNOR\_TYPE SignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.waypoint\_arrive WALKING\_CAT\_TYPE HusmanWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.waypoint\_depart WALKING\_CAT\_TYPE HusmanWaypointDepart |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.timer WALKING\_CAT\_TYPE HusmanTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.death WALKING\_CAT\_TYPE HusmanDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.death ROOTED\_CAT\_TYPE HusmanDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.trade ROOTED\_CAT\_TYPE HusmanTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.spawn typeId GrimlingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.timer typeId GrimlingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Husman" Event.combat typeId GrimlingCombat |
| event\_encounter\_load · - | — | spawn\_condition "grimling", 1, 1 |

## T01467

**Merchant Hamarr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Merchant_Hamarr.lua)

NPC candidates 167195

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Merchant_Hamarr.lua#L3) assistance, friend · question |

## T01485

**miners** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/miners.lua)

NPC candidates 167042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MinerSpawn · 28 | NPC.SpawnPointID == SPAWN\_ID | CountMiners CountMiners • spawn2 a\_grimling\_miner · MINER\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_encounter\_load · - | — | register\_npc\_event "miners" Event.spawn MINER\_TYPE MinerSpawn |

## T01483

**Necin** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua)

NPC candidates 167561, 167690, 167689, 167691, 167692

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GovernorSignalEvent · 197 | e.signal == 1 | spawn2 ##Captain\_Necin · NECIN\_ROOTED\_CAT\_TYPE, 0, 0, cat.X, cat.Y, cat.Z, cat.Heading • depop\_all NECIN\_WALKING\_CAT\_TYPE • set\_timer "start", 65000 • FlipFlags FlipFlags true • spawn\_condition "grimling", 4, 0 |
| GovernorSignalEvent · 206 | e.signal == 2 | DepopCamps DepopCamps • set\_timer "repop", 1000 |
| GovernorSignalEvent · 210 | e.signal == 3 | stop\_timer "wave" • set\_timer "reset", 90000 |
| GovernorTimerEvent · 218>219 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(NECIN\_ROOTED\_CAT\_TYPE) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(JHERUM\_ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave • set\_timer "wave", t |
| GovernorTimerEvent · 242 | e.timer == "start" | stop\_timer "start" • set\_timer "wave", 40000 |
| GovernorTimerEvent · 242>245 | e.timer == "start" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(NECIN\_ROOTED\_CAT\_TYPE) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(JHERUM\_ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave true |
| GovernorTimerEvent · 250 | e.timer == "repop" | stop\_timer "repop" • RepopCamps RepopCamps |
| GovernorTimerEvent · 254 | e.timer == "reset" | stop\_timer "reset" • FlipFlags FlipFlags false • spawn\_condition "grimling", 4, 1 • depop\_all NECIN\_ROOTED\_CAT\_TYPE • depop\_all JHERUM\_ROOTED\_CAT\_TYPE • depop\_all NECIN\_WALKING\_CAT\_TYPE • depop\_all JHERUM\_WALKING\_CAT\_TYPE • RepopCamps RepopCamps |
| GovernorTimerEvent · 254>264>265 | e.timer == "reset" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TOWN\_CAT\_TYPE) → victory | SetTimer 1 |
| SpawnWave · - | — | spawn2 npc, SPAWNS\[spawn\].grid, 0, SPAWNS\[spawn\].x, SPAWNS\[spawn\].y, SPAWNS\[spawn\].z, 0 |
| SpawnWave · - | — | SetTimer 1800000 |
| NecinDeath · - | — | [L300 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L300) Curses, grimling, mission, failed, horde |
| NecinDeath · - | — | signal GovernorFour · GOVERNOR\_TYPE, 3 |
| NecinDeath · - | — | signal ##Sergeant\_Jherum · JHERUM\_ROOTED\_CAT\_TYPE, 5 |
| NecinWaypointArrive · 306 | e.wp == 6 | signal #Sergeant\_Jherum · JHERUM\_WALKING\_CAT\_TYPE, 1 • set\_timer "talk1", 30000 |
| NecinWaypointArrive · 309 | e.wp == 7 | [L310 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L310) Remember, Fight, bloodshed, destiny, freedom, friends, history · standing |
| NecinWaypointArrive · 311 | e.wp == 8 | [L312 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L312) overtaking, grimling, mission, officer, succeed |
| NecinWaypointArrive · 313 | e.wp == 9 | [L314 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L314) preparations, platform, command, enemies, second |
| NecinWaypointArrive · 315 | e.wp == 10 | [L316 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L316) yourselves, ferocious, battle, ready • signal #Sergeant\_Jherum · JHERUM\_WALKING\_CAT\_TYPE, 3 |
| NecinWaypointArrive · 318 | e.wp == 14 | [L319 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L319) counterattack, certain, deadly, launch, moment • signal GovernorFour · GOVERNOR\_TYPE, 1 |
| NecinWaypointDepart · 325 | e.wp == 6 | [L327 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L327) Whatever, Jherum, Move, returning, probably, soldiers, certain, happens • signal #Sergeant\_Jherum · JHERUM\_WALKING\_CAT\_TYPE, 2 |
| NecinWaypointDepart · 328 | e.wp == 10 | [L329 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L329) Attack, grimlings, forest, blood, river · conflict • signal GovernorFour · GOVERNOR\_TYPE, 2 • signal #Sergeant\_Jherum · JHERUM\_WALKING\_CAT\_TYPE, 4 |
| NecinTimer · 337 | e.timer == "depop" | stop\_timer "depop" • depop |
| NecinTimer · 341 | e.timer == "talk1" | [L343 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L343) Half, Jherum, Decide, simultaneously, battlecry, stronger, attack, depart · conflict • stop\_timer "talk1" |
| NecinTrade · 350 | Grimling Officer Toes #4399 | [L351 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L351) Against, Vah, Shir, Hurry, Farewell, extraordinary, completed, mission, people, leave · standing · variable • QuestReward Silver Medal of War #4396 · XP 5000 · coin 0c 0s 0g 0p • DisableCat DisableCat NPC • signal GovernorFour · GOVERNOR\_TYPE, 3 • signal ##Sergeant\_Jherum · JHERUM\_ROOTED\_CAT\_TYPE, 6 |
| NecinTrade · - | — | return\_items NPC, player, e.trade |
| NecinSignalEvent · 363 | e.signal == 1 | [L364 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L364) Something, Jherum, happened, mission, success, chance, failed |
| NecinSignalEvent · 365 | e.signal == 2 | [L366 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L366) Grab, another, friends, fallen, fight, live |
| NecinSignalEvent · - | — | set\_timer "depop", 5000 |
| NecinHail · 372 | e.message:findi("hail") | [L373 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L373) Pay, attention · trade · variable |
| JherumSignalEvent · 379 | e.signal == 1 | [L381 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L381) They've, southeast, alarming, continue, returned, another · conflict • DoAnim 67 |
| JherumSignalEvent · 382 | e.signal == 2 | set\_timer "moveout", 12000 |
| JherumSignalEvent · 384 | e.signal == 3 | [L385 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L385) Fight, bravely, captain, moment, spirit, ready · request |
| JherumSignalEvent · 389 | e.signal == 5 | [L391 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L391) Grab, another, friends, fallen, fight, live • DisableCat DisableCat NPC |
| JherumSignalEvent · 393 | e.signal == 6 | DisableCat DisableCat NPC |
| JherumDeath · - | — | signal GovernorFour · GOVERNOR\_TYPE, 3 |
| JherumDeath · 402 | NPC.NPCTypeID == JHERUM\_WALKING\_CAT\_TYPE | signal ##Captain\_Necin · NECIN\_ROOTED\_CAT\_TYPE, 1 • signal #Captain\_Necin · NECIN\_WALKING\_CAT\_TYPE, 1 |
| JherumDeath · 405 | otherwise | [L406 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L406) Captain, Curses, grimling, mission, failed, fallen, horde • signal ##Captain\_Necin · NECIN\_ROOTED\_CAT\_TYPE, 2 • signal #Captain\_Necin · NECIN\_WALKING\_CAT\_TYPE, 2 |
| JherumWaypointArrive · 413 | e.wp == 2 | [L414 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L414) Stay, deserter, dishonor, labelled, greater, close |
| JherumWaypointArrive · 415 | e.wp == 3 | [L416 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L416) preparations, shortly, attack, begin, final · conflict |
| JherumWaypointArrive · 417 | e.wp == 5 | [L418 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Necin.lua#L418) Stay, yourselves, breathing, replenish, lookouts, mission • spawn2 ##Sergeant\_Jherum · JHERUM\_ROOTED\_CAT\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_all JHERUM\_WALKING\_CAT\_TYPE |
| JherumTimer · 425 | e.timer == "moveout" | stop\_timer "moveout" |
| DepopCamps · 471>480 | npcList → npc.valid and campHashMap\[npc.SpawnPointID\] | Depop true |
| RepopCamps · - | — | SetTimer 1 |
| GrimlingSpawn · - | — | set\_timer "depop", 600000 |
| GrimlingTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.timer GOVERNOR\_TYPE GovernorTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.signal GOVERNOR\_TYPE GovernorSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.say NECIN\_ROOTED\_CAT\_TYPE NecinHail |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.waypoint\_arrive NECIN\_WALKING\_CAT\_TYPE NecinWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.waypoint\_depart NECIN\_WALKING\_CAT\_TYPE NecinWaypointDepart |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.timer NECIN\_WALKING\_CAT\_TYPE NecinTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.timer NECIN\_ROOTED\_CAT\_TYPE NecinTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.death NECIN\_WALKING\_CAT\_TYPE NecinDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.death NECIN\_ROOTED\_CAT\_TYPE NecinDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.trade NECIN\_ROOTED\_CAT\_TYPE NecinTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.signal NECIN\_WALKING\_CAT\_TYPE NecinSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.signal NECIN\_ROOTED\_CAT\_TYPE NecinSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.signal JHERUM\_WALKING\_CAT\_TYPE JherumSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.signal JHERUM\_ROOTED\_CAT\_TYPE JherumSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.waypoint\_arrive JHERUM\_WALKING\_CAT\_TYPE JherumWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.timer JHERUM\_WALKING\_CAT\_TYPE JherumTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.death JHERUM\_WALKING\_CAT\_TYPE JherumDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.death JHERUM\_ROOTED\_CAT\_TYPE JherumDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.spawn typeId GrimlingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.timer typeId GrimlingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Necin" Event.combat typeId GrimlingCombat |
| event\_encounter\_load · - | — | spawn\_condition "grimling", 4, 1 |

## T01468

**Royal Khala Dun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Royal_Khala_Dun.lua)

NPC candidates 167020, 167021, 167022, 167191

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Royal_Khala_Dun.lua#L3) assistance, friend · question |

## T01469

**Scout Danarin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Danarin.lua)

NPC candidates 167202

**Inputs** · hail / see some action

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Danarin.lua#L3) Vah, Shir, grimlings, violence, against, bastard, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("see some action") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Danarin.lua#L5) They'll, You'll, desperately, possession, territory, powerful, soldiers · request |
| event\_trade · 16 | Marbled Acrylia Sphere #4349 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Danarin.lua#L18) courage, friends, possess, spirits, summon · variable • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • unique\_spawn #Scout\_Danarin · 167035, 14, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01470

**Scout Derrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Derrin.lua)

NPC candidates 167201

**Inputs** · hail / looking to raid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Derrin.lua#L3) Looking, battlegrounds, grimling, brings, camp, raid · greeting, question · variable |
| event\_say · 4 | e.message:findi("looking to raid") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Derrin.lua#L5) substantial, encampment, fortified, potential, grimling · request |
| event\_trade · 16 | Glowing Acrylia Sphere #4376 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Derrin.lua#L18) Draw, Prepare, enhancements, yourselves, memorize, weapons, battle • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • unique\_spawn #Scout\_Derrin · 167036, 15, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01471

**Scout Husman** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Husman.lua)

NPC candidates 167203

**Inputs** · hail / agree / raid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Husman.lua#L3) wouldn't, agree, it's, raid · greeting, question · variable |
| event\_say · 4 | e.message:findi("agree") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Husman.lua#L5) grimling, polished, strength, treasure, acrylia · request |
| event\_say · 6 | e.message:findi("raid") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Husman.lua#L7) Fetch, counterattack, grimling, polished, strength, treasure · request |
| event\_trade · 18 | Polished Acrylia Sphere #3681 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Scout_Husman.lua#L20) Nothing, Follow, grimlings, certain, closely, failure, killing • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • unique\_spawn #Scout\_Husman · 167034, 13, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01486

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Husman" |
| file · - | — | load\_encounter "Danarin" |
| file · - | — | load\_encounter "Derrin" |
| file · - | — | load\_encounter "Necin" |
| file · - | — | load\_encounter "Vadrel" |
| file · - | — | load\_encounter "GrimlingWar" |
| file · - | — | load\_encounter "miners" |

## T01472

**Sergeant Cursah** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Sergeant_Cursah.lua)

NPC candidates 167515

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Sergeant_Cursah.lua#L3) assistance, friend · question |
| event\_trade · 12 | Locked Satchel #8473 | QuestReward Cloak of the Jharin Hero #8419 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Locked Satchel #8476 | QuestReward Cloak of the Khati Sha Hero #8420 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18 | Locked Satchel #8477 | QuestReward Cloak of the Khala Dun Hero #8421 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Locked Satchel #8478 | QuestReward Cloak of the Dar Khura Hero #8422 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Locked Satchel #8479 | QuestReward Cloak of the Taruun Hero #8423 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01473

**Sergeant Tidwah** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Sergeant_Tidwah.lua)

NPC candidates 167605

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Sergeant_Tidwah.lua#L3) assistance, friend · question |

## T01474

**Spiritist Darah** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Darah.lua)

NPC candidates 167199

**Inputs** · hail / answer / question

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Darah.lua#L3) Recently, dangerous, probably, mention, present, spirits · greeting · variable |
| event\_say · 4 | e.message:findi("answer") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Darah.lua#L5) generation, discovers, recurring, overcome, question |
| event\_say · 6 | e.message:findi("question") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Darah.lua#L7) displacement, unanswered, interpret, questions, speculate |

## T01475

**Spiritist Roleko** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua)

NPC candidates 167190

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L5) Traveler, noticeable, territory, physical, sentries, commune · directions, warning, greeting |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L11) Roshawna, tortured, require, report, skulls, crate |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L12) reanimated, grimlings, possessed, grimling, require |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L13) Amulet, Golden, Rays, Black, Flame, Charcoal, Thought, Leech, Brain, Materialization, Ritual, perform, require, order |
| event\_trade · 15 | Resealed Warded Iron Bound Chest #31840 + Roshawna's Report of Occurrences #31841 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L16) Roshawna, Shar, Vahl, Defend, immediately, bringing, followed, grimling, heading · request, question • Faction Dar Khura #1533 5 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • AddToHateList player, 1 • unique\_spawn a\_possessed\_grimling · 167037, 0, 0, -956, -884, 3, 0 • AddToHateList player, 1 • spawn2 a\_reanimated\_grimling · 167038, 0, 0, -956, -893, 5, 0 • AddToHateList player, 1 • spawn2 a\_reanimated\_grimling · 167038, 0, 0, -956, -900, 7, 0 • AddToHateList player, 1 • spawn2 a\_reanimated\_grimling · 167038, 0, 0, -956, -907, 10, 0 |
| event\_trade · 23 | Possessed Grimling's Head #31847 + Reanmiated Grimling Skull #31848 + Reanmiated Grimling Skull #31848 + Reanmiated Grimling Skull #31848 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L24) Scribe, Cholsa, Shar, Vahl, occurrences, assistance, complete, grateful, spirits · request, warning • Faction Dar Khura #1533 4 • QuestReward Rolekos Report of Occurrences #31849 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Amulet of Golden Rays #10777 + Black Flame Charcoal #10778 + Thought Leech Brain #10779 + Rakshasa Materialization Ritual #10915 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L28) Rakshasa, concentration, materialized, escaping, maintain, material · request, hunt • Faction Dar Khura #1533 5 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • AddToHateList player, 1 • unique\_spawn Rakshasa\_Karwoaro · 167039, 0, 0, -967, -867, 0, 0 |
| event\_trade · 32 | Head of the Rakshasa #10916 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Spiritist_Roleko.lua#L33) Rakshasa, Dar, Khura, Rakshasas, indifferent, assistance, eliminated, gratitude, allying · conflict • Faction Dar Khura #1533 20 • QuestReward Shield of Bane Warding #31837 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01484

**Vadrel** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua)

NPC candidates 167622, 167702, 167701, 167703, 167704, 167711

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GovernorSignalEvent · 210 | e.signal == 1 | spawn2 ##Veteran\_Vadrel · VADREL\_ROOTED\_CAT\_TYPE, 0, 0, cat.X, cat.Y, cat.Z, cat.Heading • depop\_all VADREL\_WALKING\_CAT\_TYPE • set\_timer "start", 65000 • FlipFlags FlipFlags true • spawn\_condition "grimling", 5, 0 |
| GovernorSignalEvent · 219 | e.signal == 2 | DepopCamps DepopCamps • set\_timer "repop", 1000 |
| GovernorSignalEvent · 223 | e.signal == 3 | stop\_timer "wave" • set\_timer "reset", 90000 |
| GovernorTimerEvent · 231>232 | e.timer == "wave" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(VADREL\_ROOTED\_CAT\_TYPE) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(GERGIL\_ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave • set\_timer "wave", t |
| GovernorTimerEvent · 256 | e.timer == "start" | stop\_timer "start" • set\_timer "wave", 40000 |
| GovernorTimerEvent · 256>259 | e.timer == "start" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(VADREL\_ROOTED\_CAT\_TYPE) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(GERGIL\_ROOTED\_CAT\_TYPE) | SpawnWave SpawnWave true |
| GovernorTimerEvent · 264 | e.timer == "repop" | stop\_timer "repop" • RepopCamps RepopCamps |
| GovernorTimerEvent · 268 | e.timer == "reset" | stop\_timer "reset" • FlipFlags FlipFlags false • spawn\_condition "grimling", 5, 1 • depop\_all VADREL\_ROOTED\_CAT\_TYPE • depop\_all GERGIL\_ROOTED\_CAT\_TYPE • depop\_all VADREL\_WALKING\_CAT\_TYPE • depop\_all GERGIL\_WALKING\_CAT\_TYPE • RepopCamps RepopCamps |
| GovernorTimerEvent · 268>278>279 | e.timer == "reset" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TOWN\_CAT\_TYPE) → victory | SetTimer 1 |
| SpawnWave · - | — | spawn2 npc, SPAWNS\[spawn\].grid, 0, SPAWNS\[spawn\].x, SPAWNS\[spawn\].y, SPAWNS\[spawn\].z, 0 |
| SpawnWave · - | — | SetTimer 1800000 |
| VadrelDeath · - | — | [L314 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L314) fathers', invasion, efforts, spirits, failed · directions, standing |
| VadrelDeath · - | — | signal GovernorFive · GOVERNOR\_TYPE, 3 |
| VadrelDeath · - | — | signal ##Scout\_Gergil · GERGIL\_ROOTED\_CAT\_TYPE, 3 |
| VadrelWaypointArrive · 320 | e.wp == 5 | [L321 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L321) Stay, especially, dangerous, forest, lately, alert |
| VadrelWaypointArrive · 322 | e.wp == 6 | [L323 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L323) Something's, Scout, anything, unusual, ambush, sniffs, ahead • set\_timer "ambush", 13000 |
| VadrelWaypointArrive · 325 | e.wp == 8 | signal #Scout\_Gergil · GERGIL\_WALKING\_CAT\_TYPE, 1 • set\_timer "gergil", 20000 |
| VadrelWaypointArrive · 328 | e.wp == 11 | [L329 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L329) commander, grimling, spirits, attack, blades · request, hunt, conflict |
| VadrelWaypointArrive · 330 | e.wp == 13 | [L331 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L331) Gather, glorious, friends, battle, ready, round · request • signal GovernorFive · GOVERNOR\_TYPE, 1 |
| VadrelWaypointDepart · 337 | e.wp == 6 | unique\_spawn #Scout\_Gergil · GERGIL\_WALKING\_CAT\_TYPE, 0, 0, 248, 402, 51.3, 176 |
| VadrelWaypointDepart · 339 | e.wp == 11 | [L340 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L340) Attack, king, love · conflict • signal GovernorFive · GOVERNOR\_TYPE, 2 • signal #Scout\_Gergil · GERGIL\_WALKING\_CAT\_TYPE, 2 |
| VadrelTimer · 348 | e.timer == "depop" | stop\_timer "depop" • depop |
| VadrelTimer · 352 | e.timer == "ambush" | [L354 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L354) Guard, invasion, slain, fail • stop\_timer "ambush" • spawn2 a\_grimling\_manacrafter · MANACRAFTER\_TYPE, 38, 0, -79, -245, -15.3, 0 • spawn2 a\_grimling\_battlelord · BATTLELORD\_TYPE, 38, 0, 28, -62, 1.8, 0 • spawn2 a\_grimling\_priest · PRIEST\_TYPE, 38, 0, -144, -156, 10.7, 0 • spawn2 a\_grimling\_skullcracker · SKULLCRACKER\_TYPE, 38, 0, -89, -90, 16.4, 0 • spawn2 a\_grimling\_priest · PRIEST\_TYPE, 38, 0, 111, -155, 23.3, 0 |
| VadrelTimer · 368>369 | e.timer == "wounded" → not NPC:IsEngaged() | [L371 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L371) Quickly, moments, wounded, march, tend • stop\_timer "wounded" • set\_timer "continue", 45000 |
| VadrelTimer · 375 | e.timer == "continue" | [L377 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L377) determination, invasion, surprise, courage, obvious • stop\_timer "continue" |
| VadrelTimer · 380 | e.timer == "gergil" | [L382 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L382) Half, Gergil, shortly, attack, follow, alive, costs · conflict • stop\_timer "gergil" |
| VadrelTrade · 389 | Grimling Commander's Head #5988 | [L390 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L390) Speak, Farewell, successful, continued, invasion, overcome, efforts · request, directions, standing · variable • QuestReward Golden Medal of the Shar Vahl #5989 · XP 5000 · coin 0c 0s 0g 0p • DisableCat DisableCat NPC • signal GovernorFive · GOVERNOR\_TYPE, 3 • signal ##Scout\_Gergil · GERGIL\_ROOTED\_CAT\_TYPE, 4 |
| VadrelTrade · - | — | return\_items NPC, player, e.trade |
| VadrelSignalEvent · 402 | e.signal == 1 | [L404 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L404) Grab, invasion, another, failed, fallen, fight • set\_timer "depop", 5000 |
| VadrelHail · 410 | e.message:findi("hail") | [L411 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L411) Pay, attention · trade · variable |
| GergilSignalEvent · 417 | e.signal == 1 | [L419 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L419) encampment, soldiers, against, dozen, ready • DoAnim 67 |
| GergilSignalEvent · 424 | e.signal == 3 | [L426 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L426) Grab, another, friends, fallen, fight, live • DisableCat DisableCat NPC |
| GergilSignalEvent · 428 | e.signal == 4 | [L429 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L429) Gather, Farewell, protection, invasion, reclaims, success, forces · request, gratitude, standing • DisableCat DisableCat NPC |
| GergilWaypointArrive · 435 | e.wp == 2 | [L436 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L436) coming, grunts, alive, keep • spawn2 ##Scout\_Gergil · GERGIL\_ROOTED\_CAT\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_all GERGIL\_WALKING\_CAT\_TYPE |
| GergilDeath · - | — | signal GovernorFive · GOVERNOR\_TYPE, 3 |
| GergilDeath · - | — | [L446 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/encounters/Vadrel.lua#L446) Curses, grimling, mission, failed, fallen, horde |
| GergilDeath · - | — | signal ##Veteran\_Vadrel · VADREL\_ROOTED\_CAT\_TYPE, 1 |
| GergilDeath · - | — | signal #Veteran\_Vadrel · VADREL\_WALKING\_CAT\_TYPE, 1 |
| BattlelordDeath · 452 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(VADREL\_WALKING\_CAT\_TYPE) | set\_timer "wounded", 10000, eq.get\_entity\_list():GetMobByNpcTypeID(VADREL\_WALKING\_CAT\_TYPE) |
| DepopCamps · 497>506 | npcList → npc.valid and campHashMap\[npc.SpawnPointID\] | Depop true |
| RepopCamps · - | — | SetTimer 1 |
| GrimlingSpawn · - | — | set\_timer "depop", 600000 |
| GrimlingTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.timer GOVERNOR\_TYPE GovernorTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.signal GOVERNOR\_TYPE GovernorSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.say VADREL\_ROOTED\_CAT\_TYPE VadrelHail |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.waypoint\_arrive VADREL\_WALKING\_CAT\_TYPE VadrelWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.waypoint\_depart VADREL\_WALKING\_CAT\_TYPE VadrelWaypointDepart |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.timer VADREL\_WALKING\_CAT\_TYPE VadrelTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.timer VADREL\_ROOTED\_CAT\_TYPE VadrelTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.death VADREL\_WALKING\_CAT\_TYPE VadrelDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.death VADREL\_ROOTED\_CAT\_TYPE VadrelDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.trade VADREL\_ROOTED\_CAT\_TYPE VadrelTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.signal VADREL\_WALKING\_CAT\_TYPE VadrelSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.signal VADREL\_ROOTED\_CAT\_TYPE VadrelSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.signal GERGIL\_WALKING\_CAT\_TYPE GergilSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.signal GERGIL\_ROOTED\_CAT\_TYPE GergilSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.waypoint\_arrive GERGIL\_WALKING\_CAT\_TYPE GergilWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.death GERGIL\_WALKING\_CAT\_TYPE GergilDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.death GERGIL\_ROOTED\_CAT\_TYPE GergilDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.death BATTLELORD\_TYPE BattlelordDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.spawn typeId GrimlingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.timer typeId GrimlingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Vadrel" Event.combat typeId GrimlingCombat |
| event\_encounter\_load · - | — | spawn\_condition "grimling", 5, 1 |

## T01476

**Veteran Darznel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Veteran_Darznel.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Veteran_Darznel.lua#L3) assistance, friend · question |

## T01477

**Veteran Vadrel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Veteran_Vadrel.lua)

NPC candidates 167194

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Veteran_Vadrel.lua#L3) interested, speaking, outpost, serving, effort · request · variable |
| event\_trade · 10 | Silver Medal of War #4396 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Veteran_Vadrel.lua#L11) confidential, constructed, information, territory, unchecked · request, conflict · variable • QuestReward Vadrel's Plans #5987 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 14 | Vadrel's Plans #5987 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/grimling/Veteran_Vadrel.lua#L15) Order, Follow, people, drill, ready · variable • QuestReward none · XP 50000 · coin 0c 0s 0g 0p • unique\_spawn #Veteran\_Vadrel · 167701, 36, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |


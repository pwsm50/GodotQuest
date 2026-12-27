# Halls of Honor · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Rabid Wrulon](#t01720) · [An Imperon Servicemen](#t01721) · [An Undead Inhabitant](#t01722) · [Atlaar Mignar](#t01723) · [Crazed](#t01732) · [Eldon Starkorp](#t01724) · [First Sergeant Bryson Tredd](#t01725) · [Guard Change Shouter](#t01726) · [Hero Shrine Guardian](#t01727) · [IversonOrders](#t01733) · [Mildar Gormrok](#t01728) · [player](#t01736) · [Ranndall Darknon](#t01729) · [RyddaDar](#t01734) · [script init](#t01737) · [Sergeant Bransid](#t01730) · [Sergeant Hurrid](#t01731) · [Villagers](#t01735)

## T01720

**A Rabid Wrulon** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/A_Rabid_Wrulon.lua)

NPC candidates 211044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Rabid\_Wrulon\_Pup · 211080, 0, 0, x, y, z, h |
| event\_death\_complete · - | — | spawn2 A\_Rabid\_Wrulon\_Pup · 211080, 0, 0, x, y, z, h |

## T01721

**An Imperon Servicemen** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/An_Imperon_Servicemen.lua)

NPC candidates 211029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2>3 | e.signal == 1 → NPC.X == NPC.SpawnPointX and NPC.Y == NPC.SpawnPointY | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/An_Imperon_Servicemen.lua#L4) Sir |

## T01722

**An Undead Inhabitant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/An_Undead_Inhabitant.lua)

NPC candidates 211043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Undead\_Miniature · 211081, 0, 0, x, y, z, h |
| event\_death\_complete · - | — | spawn2 A\_Undead\_Miniature · 211081, 0, 0, x, y, z, h |

## T01723

**Atlaar Mignar** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Atlaar_Mignar.lua)

NPC candidates 211041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Atlaar_Mignar.lua#L6) Sergeant, Bryson • stop\_timer "animate" • MoveTo -1337, 190, 7.5, 65, true |
| event\_signal · 9 | e.signal == 2 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Atlaar_Mignar.lua#L10) Sergeant, Bryson • set\_timer "move", 5000 |
| event\_signal · 13 | e.signal == 3 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Atlaar_Mignar.lua#L14) Sir |
| event\_signal · 16 | e.signal == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Atlaar_Mignar.lua#L17) spar • set\_timer "animate", 1 |
| event\_timer · 24 | e.timer == "animate" | set\_timer e.timer, 120000 • set\_timer "doanim", 3800 |
| event\_timer · 29>37 | e.timer == "doanim" → n == 4 | stop\_timer e.timer |
| event\_timer · 29 | e.timer == "doanim" | DoAnim anim |
| event\_timer · 43 | e.timer == "move" | stop\_timer e.timer • MoveTo -1349, 148, 7.5, 9, true |

## T01732

**Crazed** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Crazed.lua)

NPC candidates 211060, 211108, 211078

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Alekson1Say · 84 | e.message:findi("hail") | [L85 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Crazed.lua#L85) \[ready\] · Trials, begin, ready, young, eyes · greeting · variable |
| Alekson1Say · 87 | e.message:findi("ready") | [L88 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Crazed.lua#L88) You'll, friend, luck • spawn2 A\_Custodian\_of\_Marr · CUSTODIAN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 10000, mob • depop\_with\_timer |
| Alekson2Spawn · - | — | set\_timer "depop", 600000 |
| Alekson2Timer · - | — | depop |
| Alekson2Say · 108>116 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → not hasFlag | [L121 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Crazed.lua#L121) Alekson, Garn, surrounds, descends, ethereal, emanate, begins • set\_global "hohtrials", newGlobal, 5, "F" |
| Alekson2Say · 108>122 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → otherwise | [L123 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Crazed.lua#L123) completing, received, already, credit, trial |
| CustodianDeathComplete · - | — | StartEvent StartEvent NPC.X, NPC.Y |
| CustodianCombat · 157 | e.joined | set\_timer "bounds", 6000 |
| CustodianCombat · 160 | otherwise | stop\_timer "bounds" |
| CustodianTimer · 172>174 | e.timer == "bounds" → NPC.X \> -2200 or NPC.X \< -2800 | CastSpell 3230, NPC.ID |
| CustodianTimer · 180 | e.timer == "depop" | depop |
| AttackerDeath · 194>196 | v == id → #trashIDs\[room\] == 0 | unique\_spawn boss\[1\], 0, 0, boss\[2\], boss\[3\], -112.625, 0 |
| AttackerDeath · 194>196>199 | v == id → #trashIDs\[room\] == 0 → boss\[4\] ~= 0 | MoveTo boss\[4\], boss\[5\], -112.625, -1, true |
| BossDeath · 213 | bossKills == 3 | EventSuccess EventSuccess |
| AttackerSpawn · - | — | set\_timer "depop", 50000 |
| AttackerTimer · 224 | e.timer == "depop" | FailEvent FailEvent • depop |
| StartEvent · - | — | spawn2 Miranda\_Climmes · MIRANDA\_TYPE, 0, 0, -3160, -1719, -112.625, 141 |
| StartEvent · - | — | spawn2 Ydira\_Merok · YDIRA\_TYPE, 0, 0, -3158, -1138, -112.625, 77 |
| StartEvent · - | — | spawn2 t2\[1\], 0, 0, mobx, moby, -112.625, 0 |
| StartEvent · - | — | MoveTo t2\[4\], t2\[5\], -112.625, -1, true |
| EnableSpawns · - | — | depop\_all MIRANDA\_TYPE |
| EnableSpawns · - | — | depop\_all YDIRA\_TYPE |
| FailEvent · - | — | EnableSpawns EnableSpawns |
| FailEvent · 298 | mob and mob.valid and mob.HP \> 0 | Depop |
| FailEvent · 307 | mob and mob.valid and mob.HP \> 0 | Depop |
| FailEvent · - | — | [L322 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Crazed.lua#L322) norrathians, forcibly, anguish, screams, crazed · standing |
| EventSuccess · - | — | EnableSpawns EnableSpawns |
| EventSuccess · - | — | spawn2 #Alekson\_Garn · ALEKSON2\_TYPE, 0, 0, -2330, -1724, -110.4, 192 |
| EventSuccess · - | — | [L330 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Crazed.lua#L330) Congratulations, You've, friends, passed, trial, laid |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.say ALEKSON1\_TYPE Alekson1Say |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.say ALEKSON2\_TYPE Alekson2Say |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.spawn ALEKSON2\_TYPE Alekson2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.timer ALEKSON2\_TYPE Alekson2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.death\_complete CUSTODIAN\_TYPE CustodianDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.timer CUSTODIAN\_TYPE CustodianTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.combat CUSTODIAN\_TYPE CustodianCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.timer typeid AttackerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.spawn typeid AttackerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Crazed" Event.combat typeid AttackerCombat |
| event\_encounter\_load · 354 | i \< 6 | register\_npc\_event "Crazed" Event.death typeid AttackerDeath |
| event\_encounter\_load · 356 | otherwise | register\_npc\_event "Crazed" Event.death\_complete typeid BossDeath |

## T01724

**Eldon Starkorp** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Eldon_Starkorp.lua)

NPC candidates 211038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Eldon_Starkorp.lua#L6) Sergeant, Bryson • stop\_timer "animate" • MoveTo -1337, 130, 7.5, 65, true |
| event\_signal · 9 | e.signal == 3 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Eldon_Starkorp.lua#L10) Sir |
| event\_signal · 12 | e.signal == 4 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Eldon_Starkorp.lua#L13) Sergeant, Bryson • set\_timer "move", 5000 |
| event\_signal · 16 | e.signal == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Eldon_Starkorp.lua#L17) spar • set\_timer "animate", 2900 |
| event\_timer · 24 | e.timer == "animate" | set\_timer e.timer, 42000 • set\_timer "doanim", 3800 |
| event\_timer · 29>37 | e.timer == "doanim" → n == 4 | stop\_timer e.timer |
| event\_timer · 29 | e.timer == "doanim" | DoAnim anim |
| event\_timer · 43 | e.timer == "move" | stop\_timer e.timer • MoveTo -1291, 223, 7.5, 167, true |

## T01725

**First Sergeant Bryson Tredd** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua)

NPC candidates 211042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L2) Allright, break, fall |
| file · - | — | [L3 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L3) battalion, important, remaining, sections, soldiers |
| file · - | — | [L4 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L4) Captains, Halls, protecting, battalion, addition, advanced, engaging |
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L5) Failure, battlefield, traditional, operations, undergoing, preparing |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L6) defeated, instinct, position, weapons, baring |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L7) soldiers, clear · question |
| file · - | — | [L8 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L8) training, begin, ready · question |
| file · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L9) Excellent, positions |
| file · - | — | [L10 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L10) suggestions, positions, fighting, sparring, styles |
| SendSignals · - | — | signal Atlaar\_Mignar · 211041, n |
| SendSignals · - | — | signal Mildar\_Gormrok · 211039, n |
| SendSignals · - | — | signal Ranndall\_Darknon · 211040, n |
| SendSignals · - | — | signal Eldon\_Starkorp · 211038, n |
| event\_spawn · - | — | set\_timer "say", 10000 |
| event\_timer · 36 | n == 1 | set\_timer e.timer, 15000 |
| event\_timer · 38 | n == 9 | set\_timer e.timer, 25000 |
| event\_timer · 40 | n == 10 | set\_timer e.timer, 25\*60000 |
| event\_timer · - | — | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/First_Sergeant_Bryson_Tredd.lua#L44) variable |
| event\_timer · 46 | n == 1 | SendSignals SendSignals 1 |
| event\_timer · 49 | n == 6 or n == 7 | SendSignals SendSignals 3 |
| event\_timer · 52 | n == 8 | SendSignals SendSignals 2 |
| event\_timer · 55 | n == 9 | SendSignals SendSignals 4 |
| event\_timer · 58 | n == 10 | SendSignals SendSignals 5 |

## T01726

**Guard Change Shouter** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Guard_Change_Shouter.lua)

NPC candidates 211073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "timecheck", 10000 |
| event\_timer · 61>66 | e.timer == "timecheck" → zoneTime == 7 or zoneTime == 19 | [L68 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Guard_Change_Shouter.lua#L68) changing, distance, booms, chime, guard • spawn2 Hero\_Shrine\_Guardian · HERO\_TYPE, 0, 0, t.spawn\[1\], t.spawn\[2\], t.spawn\[3\], 192 • set\_timer "failsafe", 72\*60\*1000, npc • set\_timer "wait", 900000 • stop\_timer e.timer |
| event\_timer · 93 | e.timer == "wait" | set\_timer "timecheck", 10000 • stop\_timer e.timer |
| event\_signal · 102>107>110>111>114>115 | newnpc and newnpc.valid → id == newnpc.ID and oldIDs\[i\] → oldnpc and oldnpc.valid → newnpc:CalculateDistance(oldnpc.X, oldnpc.Y, oldnpc.Z) \< 200 → i == 1 or i == 3 → zoneTime \> 18 | [L116 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Guard_Change_Shouter.lua#L116) evening, leave, sleep · standing |
| event\_signal · 102>107>110>111>114>117 | newnpc and newnpc.valid → id == newnpc.ID and oldIDs\[i\] → oldnpc and oldnpc.valid → newnpc:CalculateDistance(oldnpc.X, oldnpc.Y, oldnpc.Z) \< 200 → i == 1 or i == 3 → otherwise | [L118 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Guard_Change_Shouter.lua#L118) counterpart, instructs, salutes, leave, post · standing |
| event\_signal · 102>107>110>111>120>121 | newnpc and newnpc.valid → id == newnpc.ID and oldIDs\[i\] → oldnpc and oldnpc.valid → newnpc:CalculateDistance(oldnpc.X, oldnpc.Y, oldnpc.Z) \< 200 → otherwise → zoneTime \> 18 | [L122 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Guard_Change_Shouter.lua#L122) evening, ended, shift, today, work |
| event\_signal · 102>107>110>111>120>123 | newnpc and newnpc.valid → id == newnpc.ID and oldIDs\[i\] → oldnpc and oldnpc.valid → newnpc:CalculateDistance(oldnpc.X, oldnpc.Y, oldnpc.Z) \< 200 → otherwise → otherwise | [L124 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Guard_Change_Shouter.lua#L124) relieved, solider, report, shift, duty · greeting |
| event\_signal · 102>107>110 | newnpc and newnpc.valid → id == newnpc.ID and oldIDs\[i\] → oldnpc and oldnpc.valid | signal Hero\_Shrine\_Guardian · 211002, oldnpc.ID |

## T01727

**Hero Shrine Guardian** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Hero_Shrine_Guardian.lua)

NPC candidates 211002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 3 | e.wp == (NPC.WaypointMax - 2) | signal Guard\_Change\_Shouter · 211073, NPC.ID |
| event\_signal · 13 | e.signal == NPC.ID | set\_timer "move", 60000 |
| event\_timer · 19>20 | e.timer == "check" → NPC.X \> 0 | depop |
| event\_timer · 24 | e.timer == "move" | stop\_timer e.timer • set\_timer "check", 5000 • MoveTo 80, 0, 7.5, -1, true |
| event\_timer · 30 | e.timer == "failsafe" | set\_timer "check", 5000 • MoveTo 80, 0, 7.5, -1, true |

## T01733

**IversonOrders** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua)

NPC candidates 211046, 211035, 211036, 211037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| IversonOrders · - | — | [L5 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L5) Soldiers, Fall |
| IversonOrders · - | — | SoldierSay SoldierSay |
| IversonOrders · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L9) operations, soldiers, training, receive, special · request |
| IversonOrders · - | — | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L12) While, Halls, possibilities, battlefield, assistance, dispatched, battalion · request, standing |
| IversonOrders · - | — | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L15) soldiers, ready, task · question |
| IversonOrders · - | — | GoStand GoStand |
| IversonOrders · - | — | SoldierSay1 SoldierSay1 |
| IversonOrders · - | — | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L20) Allright, Dismissed, reconvene, training, start, hour |
| IversonOrders · - | — | SoldierSay2 SoldierSay2 |
| SoldierSay · - | — | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L25) Sergeant, Iverson |
| SoldierSay · - | — | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L26) Sergeant, Iverson |
| SoldierSay · - | — | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L27) Sergeant, Iverson |
| SoldierSay · - | — | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L28) Sergeant, Iverson |
| SoldierSay · - | — | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L29) Sergeant, Iverson |
| SoldierSay · - | — | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L30) Sergeant, Iverson |
| SoldierSay1 · - | — | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L34) Sir |
| SoldierSay1 · - | — | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L35) Sir |
| SoldierSay1 · - | — | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L36) Sir |
| SoldierSay2 · - | — | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L40) gratitude |
| SoldierSay2 · - | — | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L41) gratitude |
| SoldierSay2 · - | — | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/IversonOrders.lua#L42) gratitude |
| GoStand · 47 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211035) | MoveTo -1345, -197, 7.5, 0, true |
| GoStand · 50 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211036) | MoveTo -1309, -197, 7.5, 0, true |
| GoStand · 53 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211037) | MoveTo -1264, -197, 7.5, 0, true |
| GoSit · 60 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211035) | MoveTo -1234, -260, 7.5, 41, true • signal Emrol\_Sentaru · 211035, 1 |
| GoSit · 64 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211036) | MoveTo -1199, -247, 7.5, 225, true • signal Kalrok\_Mantorns · 211036, 1 |
| GoSit · 68 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211037) | MoveTo -1403, -221, 7.5, 38, true • signal Minok\_Targsk · 211037, 1 |
| EmrolSignal · 75 | e.signal == 1 | set\_timer "sit", 1000 |
| EmrolSignal · 77 | e.signal == 2 | stop\_timer "sit" |
| KalrokSignal · 83 | e.signal == 1 | set\_timer "sit", 1000 |
| KalrokSignal · 85 | e.signal == 2 | stop\_timer "sit" |
| MinokSignal · 91 | e.signal == 1 | set\_timer "sit", 1000 |
| MinokSignal · 93 | e.signal == 2 | stop\_timer "sit" |
| EmrolTimer · 99>100 | e.timer == "sit" and NPC.X == -1234 and NPC.Y == -260 → NPC.Appearance == 0 | SetAppearance 1 |
| KalrokTimer · 107>108 | e.timer == "sit" and NPC.X == -1199 and NPC.Y == -247 → NPC.Appearance == 0 | SetAppearance 1 |
| MinokTimer · 115>116 | e.timer == "sit" and NPC.X == -1403 and NPC.Y == -221 → NPC.Appearance == 0 | SetAppearance 1 |
| IversonHeartbeat · 124 | e.timer == "start" | set\_timer "Iversion\_hb", 13000 |
| IversonHeartbeat · 127 | e.timer == "Iversion\_hb" | stop\_timer "start" |
| IversonHeartbeat · 131 | e.timer == "gosit" | stop\_timer "gosit" • set\_timer "canceltimer", 30000 • GoSit GoSit |
| IversonHeartbeat · 135 | e.timer == "canceltimer" | signal Emrol\_Sentaru · 211035, 2 • signal Kalrok\_Mantorns · 211036, 2 • signal Minok\_Targsk · 211037, 2 • stop\_timer "canceltimer" |
| IversonArrive · 144 | e.wp == 1 | set\_timer "start", 35000 |
| IversonArrive · 146 | e.wp == 2 | stop\_timer "Iversion\_hb" |
| IversonDepart · 152>153 | e.wp == 1 → math.random(100) \< 50 | set\_timer "gosit", 75000 |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.timer 211046 IversonHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.waypoint\_arrive 211046 IversonArrive |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.waypoint\_depart 211046 IversonDepart |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.combat 211046 IversonCombat |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.signal 211035 EmrolSignal |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.signal 211036 KalrokSignal |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.signal 211037 MinokSignal |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.timer 211035 EmrolTimer |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.timer 211036 KalrokTimer |
| event\_encounter\_load · - | — | register\_npc\_event "IversonOrders" Event.timer 211037 MinokTimer |

## T01728

**Mildar Gormrok** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Mildar_Gormrok.lua)

NPC candidates 211039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Mildar_Gormrok.lua#L6) Sergeant, Bryson • stop\_timer "animate" • MoveTo -1337, 150, 7.5, 65, true |
| event\_signal · 9 | e.signal == 3 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Mildar_Gormrok.lua#L10) Sir |
| event\_signal · 12 | e.signal == 4 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Mildar_Gormrok.lua#L13) Sergeant, Bryson • set\_timer "move", 5000 |
| event\_signal · 16 | e.signal == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Mildar_Gormrok.lua#L17) spar • set\_timer "animate", 1000 |
| event\_timer · 24 | e.timer == "animate" | set\_timer e.timer, 60000 • set\_timer "doanim", 3800 |
| event\_timer · 29>37 | e.timer == "doanim" → n == 4 | stop\_timer e.timer |
| event\_timer · 29 | e.timer == "doanim" | DoAnim anim |
| event\_timer · 43 | e.timer == "move" | stop\_timer e.timer • MoveTo -1310, 209, 7.5, 42.83286, true |

## T01736

**player** · dialogue, quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 5>9>11 | door\_id == 19 or door\_id == 20 → qglobals.hohtrials and qglobals.hohtrials == "111" → NPC:HasZoneFlag(220) == false | SetZoneFlag 220 |
| event\_click\_door · 5>14 | door\_id == 19 or door\_id == 20 → otherwise | [L15 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/player.lua#L15) portal, safely, lack, pass |

## T01729

**Ranndall Darknon** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Ranndall_Darknon.lua)

NPC candidates 211040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Ranndall_Darknon.lua#L6) Sergeant, Bryson • stop\_timer "animate" • MoveTo -1337, 170, 7.5, 65, true |
| event\_signal · 9 | e.signal == 2 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Ranndall_Darknon.lua#L10) Sergeant, Bryson • set\_timer "move", 5000 |
| event\_signal · 13 | e.signal == 3 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Ranndall_Darknon.lua#L14) Sir |
| event\_signal · 16 | e.signal == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Ranndall_Darknon.lua#L17) spar • set\_timer "animate", 1900 |
| event\_timer · 24 | e.timer == "animate" | set\_timer e.timer, 22000 • set\_timer "doanim", 3800 |
| event\_timer · 29>37 | e.timer == "doanim" → n == 4 | stop\_timer e.timer |
| event\_timer · 29 | e.timer == "doanim" | DoAnim anim |
| event\_timer · 43 | e.timer == "move" | stop\_timer e.timer • MoveTo -1345, 169, 7.5, 134, true |

## T01734

**RyddaDar** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/RyddaDar.lua)

NPC candidates 211051, 211117, 211078, 211107

**Inputs** · hail / trials / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trydan1Say · 34 | e.message:findi("hail") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/RyddaDar.lua#L35) \[Trials\] · You've, Trials, Temple, Marr, journeyed, friend, passed, enter, face · greeting |
| Trydan1Say · 37 | e.message:findi("trials") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/RyddaDar.lua#L38) \[ready\] · Trials, Trial, yourself, undergo, worthy, begin, prove · standing |
| Trydan1Say · 40 | e.message:findi("ready") | spawn2 A\_Custodian\_of\_Marr · CUSTODIAN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 10000, mob • depop\_with\_timer |
| Trydan2Spawn · - | — | set\_timer "depop", 600000 |
| Trydan2Spawn · - | — | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/RyddaDar.lua#L51) Congratulations, You've, Temple, Marr, complete, friends, victory, others, passed |
| Trydan2Timer · - | — | depop |
| Trydan2Say · 59>67 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → not hasFlag | [L72 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/RyddaDar.lua#L72) Trydan, Faye, surrounds, descends, ethereal, emanate, begins • set\_global "hohtrials", newGlobal, 5, "F" |
| Trydan2Say · 59>73 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → otherwise | [L74 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/RyddaDar.lua#L74) completing, received, already, credit, trial |
| CustodianDeath · - | — | spawn2 Rydda\`Dar · RYDDA\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| CustodianTimer · 101>103 | e.timer == "bounds" → NPC.Y \> 2300 or NPC.Y \< 1750 | CastSpell 3230, NPC.ID |
| CustodianTimer · 109 | e.timer == "depop" | depop |
| RyddaDeathComplete · - | — | EnableSpawns EnableSpawns |
| RyddaDeathComplete · - | — | spawn2 #Trydan\_Faye · TRYDAN2\_TYPE, 0, 0, -1725, 2040, -111.4, 0 |
| AttackerSpawn · - | — | set\_timer "depop", 10000 |
| RyddaSpawn · - | — | set\_timer "depop", 56000 |
| RyddaTimer · 161>162 | e.timer == "bounds" → NPC.Y \> 2300 or NPC.Y \< 1750 | CastSpell 3230, NPC.ID |
| RyddaTimer · 168 | e.timer == "depop" | EnableSpawns EnableSpawns • depop |
| AttackerCombat · 177 | e.joined | set\_timer "bounds", 6000 |
| AttackerCombat · 180 | otherwise | stop\_timer "bounds" |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.say TRYDAN1\_TYPE Trydan1Say |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.say TRYDAN2\_TYPE Trydan2Say |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.spawn TRYDAN2\_TYPE Trydan2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.timer TRYDAN2\_TYPE Trydan2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.death CUSTODIAN\_TYPE CustodianDeath |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.timer CUSTODIAN\_TYPE CustodianTimer |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.combat CUSTODIAN\_TYPE AttackerCombat |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.death\_complete RYDDA\_TYPE RyddaDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.spawn RYDDA\_TYPE RyddaSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.timer RYDDA\_TYPE RyddaTimer |
| event\_encounter\_load · - | — | register\_npc\_event "RyddaDar" Event.combat RYDDA\_TYPE AttackerCombat |

## T01737

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "IversonOrders" |
| file · - | — | load\_encounter "Villagers" |
| file · - | — | load\_encounter "Crazed" |
| file · - | — | load\_encounter "RyddaDar" |

## T01730

**Sergeant Bransid** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua)

NPC candidates 211026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L4) Ducee, Inston, members, welcome · greeting |
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L5) Che, Virtuson, Decuson, preparations, safeguarding, diminished, dispatched, already |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L6) War, Che, Virtuson, Decuson, Alto, Bellumon, Roburon, Alphite, Siegrun, destination, received, already, engaged, members |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L7) Che, Decuson, specialized, members, tactics, warfare, behind |
| file · - | — | [L8 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L8) Ducee, Inston, Guardians, Honor, Halls, safeguard, involved, training, focused, intense |
| file · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L9) However, Che, Decuson, Virtuson, Trials, Marr, mausoleums, continue, everyone, function, returned |
| file · - | — | [L10 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L10) questions, brethren, meditate, training, intense |
| SetAnimations · 23 | npc and npc.valid and npc.X == npc.SpawnPointX and npc.Y == npc.SpawnPointY | SetAppearance anim |
| event\_spawn · - | — | set\_timer "say1", 10000 |
| event\_timer · - | — | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Bransid.lua#L47) variable |
| event\_timer · 49 | n == 1 | set\_timer e.timer, 24000 • SetAnimations SetAnimations 0 |
| event\_timer · 53 | n == #SAY\_TEXT | set\_timer e.timer, 60000 • SetAnimations SetAnimations 1, NPC |

## T01731

**Sergeant Hurrid** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Hurrid.lua)

NPC candidates 211031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "formation", 55000 |
| event\_timer · 6>7 | e.timer == "formation" → NPC.X == NPC.SpawnPointX and NPC.Y == NPC.SpawnPointY | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/Sergeant_Hurrid.lua#L8) Stay, formation • signal An\_Imperon\_Servicemen · 211029, 1 |

## T01735

**Villagers** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Villagers.lua)

NPC candidates 211050, 211106, 211078

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Rhaliq1Say · 62 | e.message:findi("hail") | [L63 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Villagers.lua#L63) \[ready\] · direction, tested, trials, begin, begun |
| Rhaliq1Say · 65 | e.message:findi("ready") | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Villagers.lua#L66) friend, luck • spawn2 A\_Custodian\_of\_Marr · CUSTODIAN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 10000, mob • depop\_with\_timer |
| Rhaliq2Spawn · - | — | set\_timer "depop", 600000 |
| Rhaliq2Timer · - | — | depop |
| Rhaliq2Say · 86>94 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → not hasFlag | [L99 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Villagers.lua#L99) Rhaliq, Trell, surrounds, descends, ethereal, emanate, begins • set\_global "hohtrials", newGlobal, 5, "F" |
| Rhaliq2Say · 86>100 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → otherwise | [L101 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonora/encounters/Villagers.lua#L101) completing, received, already, credit, trial |
| CustodianDeathComplete · - | — | StartEvent StartEvent |
| CustodianTimer · 140>142 | e.timer == "bounds" → NPC.X \> 900 or NPC.X \< 350 | CastSpell 3230, NPC.ID |
| CustodianTimer · 148 | e.timer == "depop" | depop |
| AttackerDeath · 157 | attackersKilled \>= 12 | EventSuccess EventSuccess |
| AttackerSpawn · - | — | set\_timer "depop", 72000 |
| AttackerTimer · 169 | e.timer == "move" | MoveTo math.random(625, 665), math.random(1350, 1400), -113, -1, true |
| AttackerTimer · 173 | e.timer == "depop" | FailEvent FailEvent • depop |
| AttackerTimer · - | — | stop\_timer e.timer |
| CustodianCombat · 181 | e.joined | set\_timer "bounds", 6000 |
| CustodianCombat · 184 | otherwise | stop\_timer "bounds" |
| StartEvent · - | — | spawn2 t\[1\], 0, 0, t\[2\], t\[3\], -106, 64 |
| StartEvent · - | — | spawn2 t\[1\], 0, 0, t\[2\], t\[3\], z, t\[4\] |
| StartEvent · - | — | set\_timer "move", t\[5\] \* 1000, mob |
| EnableSpawns · - | — | depop\_all t\[1\] |
| FailEvent · - | — | EnableSpawns EnableSpawns |
| FailEvent · 250 | mob and mob.valid and mob.HP \> 0 | Depop |
| EventSuccess · - | — | EnableSpawns EnableSpawns |
| EventSuccess · - | — | spawn2 #Rhaliq\_Trell · RHALIQ2\_TYPE, 0, 0, 456, 1374, -110.4, 65 |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.say RHALIQ1\_TYPE Rhaliq1Say |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.say RHALIQ2\_TYPE Rhaliq2Say |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.spawn RHALIQ2\_TYPE Rhaliq2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.timer RHALIQ2\_TYPE Rhaliq2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.death\_complete CUSTODIAN\_TYPE CustodianDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.timer CUSTODIAN\_TYPE CustodianTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.combat CUSTODIAN\_TYPE CustodianCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.death\_complete t\[1\] AttackerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.timer t\[1\] AttackerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.spawn t\[1\] AttackerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Villagers" Event.combat t\[1\] AttackerCombat |


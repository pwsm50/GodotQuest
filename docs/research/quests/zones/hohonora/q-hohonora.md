# Halls of Honor · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Rabid Wrulon](#q01870) · [An Imperon Servicemen](#q01871) · [An Undead Inhabitant](#q01872) · [Atlaar Mignar](#q01873) · [Crazed](#q01882) · [Eldon Starkorp](#q01874) · [First Sergeant Bryson Tredd](#q01875) · [Guard Change Shouter](#q01876) · [Hero Shrine Guardian](#q01877) · [IversonOrders](#q01883) · [Mildar Gormrok](#q01878) · [player](#q01886) · [Ranndall Darknon](#q01879) · [RyddaDar](#q01884) · [script init](#q01887) · [Sergeant Bransid](#q01880) · [Sergeant Hurrid](#q01881) · [Villagers](#q01885)

## Q01870

**A Rabid Wrulon** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/A_Rabid_Wrulon.lua)

NPC candidates 211044

Source text matches [T01720](../../zones/hohonora/t-hohonora.md#t01720). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01871

**An Imperon Servicemen** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/An_Imperon_Servicemen.lua)

NPC candidates 211029

Source text matches [T01721](../../zones/hohonora/t-hohonora.md#t01721). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01872

**An Undead Inhabitant** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/An_Undead_Inhabitant.lua)

NPC candidates 211043

Source text matches [T01722](../../zones/hohonora/t-hohonora.md#t01722). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01873

**Atlaar Mignar** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Atlaar_Mignar.lua)

NPC candidates 211041

Source text matches [T01723](../../zones/hohonora/t-hohonora.md#t01723). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01882

**Crazed** · dialogue, quest lead, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Crazed.lua)

NPC candidates 211060, 211108, 211078

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Alekson1Say · 85 | e.message:findi("hail") | [L86 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Crazed.lua#L86) \[ready\] · Trials, begin, ready, young, eyes · greeting · variable |
| Alekson1Say · 88 | e.message:findi("ready") | [L89 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Crazed.lua#L89) You'll, friend, luck • spawn2 A\_Custodian\_of\_Marr · CUSTODIAN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 10000, mob • depop\_with\_timer |
| Alekson2Spawn · - | — | set\_timer "depop", 600000 |
| Alekson2Timer · - | — | depop |
| Alekson2Say · 109>117 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → not hasFlag | [L122 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Crazed.lua#L122) Alekson, Garn, surrounds, descends, ethereal, emanate, begins • set\_global "hohtrials", newGlobal, 5, "F" |
| Alekson2Say · 109>123 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → otherwise | [L124 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Crazed.lua#L124) completing, received, already, credit, trial |
| CustodianDeathComplete · - | — | StartEvent StartEvent NPC.X, NPC.Y |
| CustodianCombat · 158 | e.joined | set\_timer "bounds", 6000 |
| CustodianCombat · 161 | otherwise | stop\_timer "bounds" |
| CustodianTimer · 173>175 | e.timer == "bounds" → NPC.X \> -2200 or NPC.X \< -2800 | CastSpell 3230, NPC.ID |
| CustodianTimer · 181 | e.timer == "depop" | depop |
| AttackerDeath · 195>197 | v == id → #trashIDs\[room\] == 0 | unique\_spawn boss\[1\], 0, 0, boss\[2\], boss\[3\], -112.625, 0 |
| AttackerDeath · 195>197>200 | v == id → #trashIDs\[room\] == 0 → boss\[4\] ~= 0 | MoveTo boss\[4\], boss\[5\], -112.625, -1, true |
| BossDeath · 214 | bossKills == 3 | EventSuccess EventSuccess |
| AttackerSpawn · - | — | set\_timer "depop", 50000 |
| AttackerTimer · 225 | e.timer == "depop" | FailEvent FailEvent • depop |
| StartEvent · - | — | spawn2 Miranda\_Climmes · MIRANDA\_TYPE, 0, 0, -3160, -1719, -112.625, 141 |
| StartEvent · - | — | spawn2 Ydira\_Merok · YDIRA\_TYPE, 0, 0, -3158, -1138, -112.625, 77 |
| StartEvent · - | — | spawn2 t2\[1\], 0, 0, mobx, moby, -112.625, 0 |
| StartEvent · - | — | MoveTo t2\[4\], t2\[5\], -112.625, -1, true |
| EnableSpawns · - | — | depop\_all MIRANDA\_TYPE |
| EnableSpawns · - | — | depop\_all YDIRA\_TYPE |
| FailEvent · - | — | EnableSpawns EnableSpawns |
| FailEvent · 301 | mob and mob.valid and mob.HP \> 0 | Depop |
| FailEvent · 310 | mob and mob.valid and mob.HP \> 0 | Depop |
| FailEvent · - | — | [L325 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Crazed.lua#L325) norrathians, forcibly, anguish, screams, crazed · standing |
| EventSuccess · - | — | EnableSpawns EnableSpawns SUCCESS\_RESPAWN\_TIME |
| EventSuccess · - | — | spawn2 #Alekson\_Garn · ALEKSON2\_TYPE, 0, 0, -2330, -1724, -110.4, 192 |
| EventSuccess · - | — | [L333 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Crazed.lua#L333) Congratulations, You've, friends, passed, trial, laid |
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
| event\_encounter\_load · 357 | i \< 6 | register\_npc\_event "Crazed" Event.death typeid AttackerDeath |
| event\_encounter\_load · 359 | otherwise | register\_npc\_event "Crazed" Event.death\_complete typeid BossDeath |

## Q01874

**Eldon Starkorp** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Eldon_Starkorp.lua)

NPC candidates 211038

Source text matches [T01724](../../zones/hohonora/t-hohonora.md#t01724). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01875

**First Sergeant Bryson Tredd** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/First_Sergeant_Bryson_Tredd.lua)

NPC candidates 211042

Source text matches [T01725](../../zones/hohonora/t-hohonora.md#t01725). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01876

**Guard Change Shouter** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Guard_Change_Shouter.lua)

NPC candidates 211073

Source text matches [T01726](../../zones/hohonora/t-hohonora.md#t01726). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01877

**Hero Shrine Guardian** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Hero_Shrine_Guardian.lua)

NPC candidates 211002

Source text matches [T01727](../../zones/hohonora/t-hohonora.md#t01727). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01883

**IversonOrders** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/IversonOrders.lua)

NPC candidates 211046, 211035, 211036, 211037

Source text matches [T01733](../../zones/hohonora/t-hohonora.md#t01733). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01878

**Mildar Gormrok** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Mildar_Gormrok.lua)

NPC candidates 211039

Source text matches [T01728](../../zones/hohonora/t-hohonora.md#t01728). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01886

**player** · dialogue, quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 7>11>13 | door\_id == 19 or door\_id == 20 → qglobals.hohtrials and qglobals.hohtrials == "111" → NPC:HasZoneFlag(220) == false | SetZoneFlag 220 |
| event\_click\_door · 7>16 | door\_id == 19 or door\_id == 20 → not RaidWilling.CanEnter(NPC, 220) | [L17 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/player.lua#L17) portal, safely, lack, pass |

## Q01879

**Ranndall Darknon** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Ranndall_Darknon.lua)

NPC candidates 211040

Source text matches [T01729](../../zones/hohonora/t-hohonora.md#t01729). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01884

**RyddaDar** · dialogue, quest lead, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/RyddaDar.lua)

NPC candidates 211051, 211117, 211078, 211107

**Inputs** · hail / trials / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trydan1Say · 35 | e.message:findi("hail") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/RyddaDar.lua#L36) \[Trials\] · You've, Trials, Temple, Marr, journeyed, friend, passed, enter, face · greeting |
| Trydan1Say · 38 | e.message:findi("trials") | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/RyddaDar.lua#L39) \[ready\] · Trials, Trial, yourself, undergo, worthy, begin, prove · standing |
| Trydan1Say · 41 | e.message:findi("ready") | spawn2 A\_Custodian\_of\_Marr · CUSTODIAN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 10000, mob • depop\_with\_timer |
| Trydan2Spawn · - | — | set\_timer "depop", 600000 |
| Trydan2Spawn · - | — | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/RyddaDar.lua#L52) Congratulations, You've, Temple, Marr, complete, friends, victory, others, passed |
| Trydan2Timer · - | — | depop |
| Trydan2Say · 60>68 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → not hasFlag | [L73 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/RyddaDar.lua#L73) Trydan, Faye, surrounds, descends, ethereal, emanate, begins • set\_global "hohtrials", newGlobal, 5, "F" |
| Trydan2Say · 60>74 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → otherwise | [L75 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/RyddaDar.lua#L75) completing, received, already, credit, trial |
| CustodianDeath · - | — | spawn2 Rydda\`Dar · RYDDA\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| CustodianTimer · 102>104 | e.timer == "bounds" → NPC.Y \> 2300 or NPC.Y \< 1750 | CastSpell 3230, NPC.ID |
| CustodianTimer · 110 | e.timer == "depop" | depop |
| RyddaDeathComplete · - | — | EnableSpawns EnableSpawns SUCCESS\_RESPAWN\_TIME |
| RyddaDeathComplete · - | — | spawn2 #Trydan\_Faye · TRYDAN2\_TYPE, 0, 0, -1725, 2040, -111.4, 0 |
| AttackerSpawn · - | — | set\_timer "depop", 10000 |
| RyddaSpawn · - | — | set\_timer "depop", 56000 |
| RyddaTimer · 163>164 | e.timer == "bounds" → NPC.Y \> 2300 or NPC.Y \< 1750 | CastSpell 3230, NPC.ID |
| RyddaTimer · 170 | e.timer == "depop" | EnableSpawns EnableSpawns • depop |
| AttackerCombat · 179 | e.joined | set\_timer "bounds", 6000 |
| AttackerCombat · 182 | otherwise | stop\_timer "bounds" |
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

## Q01887

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/script_init.lua)

Source text matches [T01737](../../zones/hohonora/t-hohonora.md#t01737). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01880

**Sergeant Bransid** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Sergeant_Bransid.lua)

NPC candidates 211026

Source text matches [T01730](../../zones/hohonora/t-hohonora.md#t01730). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01881

**Sergeant Hurrid** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/Sergeant_Hurrid.lua)

NPC candidates 211031

Source text matches [T01731](../../zones/hohonora/t-hohonora.md#t01731). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01885

**Villagers** · dialogue, quest lead, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Villagers.lua)

NPC candidates 211050, 211106, 211078

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Rhaliq1Say · 63 | e.message:findi("hail") | [L64 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Villagers.lua#L64) \[ready\] · direction, tested, trials, begin, begun |
| Rhaliq1Say · 66 | e.message:findi("ready") | [L67 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Villagers.lua#L67) friend, luck • spawn2 A\_Custodian\_of\_Marr · CUSTODIAN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 10000, mob • depop\_with\_timer |
| Rhaliq2Spawn · - | — | set\_timer "depop", 600000 |
| Rhaliq2Timer · - | — | depop |
| Rhaliq2Say · 87>95 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → not hasFlag | [L100 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Villagers.lua#L100) Rhaliq, Trell, surrounds, descends, ethereal, emanate, begins • set\_global "hohtrials", newGlobal, 5, "F" |
| Rhaliq2Say · 87>101 | e.message:findi("hail") and ClientCanFlag(player) and flags \< FLAG\_LIMIT → otherwise | [L102 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonora/encounters/Villagers.lua#L102) completing, received, already, credit, trial |
| CustodianDeathComplete · - | — | StartEvent StartEvent |
| CustodianTimer · 141>143 | e.timer == "bounds" → NPC.X \> 900 or NPC.X \< 350 | CastSpell 3230, NPC.ID |
| CustodianTimer · 149 | e.timer == "depop" | depop |
| AttackerDeath · 158 | attackersKilled \>= 12 | EventSuccess EventSuccess |
| AttackerSpawn · - | — | set\_timer "depop", 72000 |
| AttackerTimer · 170 | e.timer == "move" | MoveTo math.random(625, 665), math.random(1350, 1400), -113, -1, true |
| AttackerTimer · 174 | e.timer == "depop" | FailEvent FailEvent • depop |
| AttackerTimer · - | — | stop\_timer e.timer |
| CustodianCombat · 182 | e.joined | set\_timer "bounds", 6000 |
| CustodianCombat · 185 | otherwise | stop\_timer "bounds" |
| StartEvent · - | — | spawn2 t\[1\], 0, 0, t\[2\], t\[3\], -106, 64 |
| StartEvent · - | — | spawn2 t\[1\], 0, 0, t\[2\], t\[3\], z, t\[4\] |
| StartEvent · - | — | set\_timer "move", t\[5\] \* 1000, mob |
| EnableSpawns · - | — | depop\_all t\[1\] |
| FailEvent · - | — | EnableSpawns EnableSpawns |
| FailEvent · 252 | mob and mob.valid and mob.HP \> 0 | Depop |
| EventSuccess · - | — | EnableSpawns EnableSpawns SUCCESS\_RESPAWN\_TIME |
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


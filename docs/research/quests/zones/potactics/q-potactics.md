# Drunder, the Fortress of Zek · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Fledgling War Boar](#q03491) · [a Gladiator](#q03492) · [A Planar Projection](#q03474) · [A Planar Projection](#q03475) · [A Planar Projection](#q03476) · [A tortured soul](#q03477) · [An Arrow](#q03478) · [Animated Decorin Blade](#q03479) · [Anival the Blade](#q03467) · [Eriak](#q03480) · [Frana Shimi](#q03481) · [Gindan Blademaster](#q03482) · [Gindan Darkblade](#q03483) · [Gindan Flayer](#q03484) · [Giwin Mirakon](#q03485) · [Glykus Helmir](#q03486) · [Huge spikes](#q03487) · [player](#q03494) · [Rallos](#q03493) · [Rallos Zek](#q03468) · [script init](#q03495) · [Stampede Controller](#q03488) · [Tagrin Maldric](#q03489) · [Tallon Zek](#q03469) · [Vallon Zek](#q03470) · [Vallon Zek](#q03471) · [Vallon Zek](#q03472) · [Vallon Zek](#q03473) · [War Forge Assistant](#q03490)

## Q03491

**a Fledgling War Boar** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/a_Fledgling_War_Boar.lua)

NPC candidates 214040

Source text matches [T03251](../../zones/potactics/t-potactics.md#t03251). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03492

**a Gladiator** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/a_Gladiator.lua)

NPC candidates 214090, 214015, 214017, 214021

Source text matches [T03252](../../zones/potactics/t-potactics.md#t03252). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03474

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214322.lua)

NPC candidates 214322

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 19 | e.timer == "depop" | depop |
| event\_say · 28>30>35 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 6 | [L36 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214322.lua#L36) Maelin, Starpyre's, Rallos, Cipher, Druzzil, parchment, translate, thoughts, singed, enter · request • [L38 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214322.lua#L38) character, received, flag • set\_global "zeks", "7", 5, "F" |
| event\_say · 28>30>35>41 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 6 → qglobals.cl\_rallos | delete\_global "cl\_rallos" |
| event\_say · 28>30>44 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks \< 6 and not qglobals.cl\_rallos | [L45 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214322.lua#L45) Planar, Projection, Rallos, Zek, existence, impressed, flicker, defeat, seems · hunt • [L47 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214322.lua#L47) checklist, received, flag • set\_global "cl\_rallos", "1", 5, "F" |

## Q03475

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214323.lua)

NPC candidates 214323

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 19 | e.timer == "depop" | depop |
| event\_say · 28>30>35 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 | [L36 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214323.lua#L36) Maelin, Starpyre's, Tallon, projection, thoughts, closely, possess, realize · request • [L42 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214323.lua#L42) character, received, flag |
| event\_say · 28>30>35>37 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 → zeks == 2 | set\_global "zeks", "4", 5, "F" |
| event\_say · 28>30>35>39 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 → zeks == 3 | set\_global "zeks", "5", 5, "F" |
| event\_say · 28>30>35>45 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 → qglobals.cl\_tallon | delete\_global "cl\_tallon" |
| event\_say · 28>30>48 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks \< 2 and not qglobals.cl\_tallon | [L49 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214323.lua#L49) Planar, Projection, Tallon, Zek, existence, impressed, flicker, defeat, seems · hunt • [L51 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214323.lua#L51) checklist, received, flag • set\_global "cl\_tallon", "1", 5, "F" |

## Q03476

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214324.lua)

NPC candidates 214324

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 19 | e.timer == "depop" | depop |
| event\_say · 28>30>35 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 | [L36 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214324.lua#L36) Maelin, Starpyre's, Vallon, projection, thoughts, closely, possess, realize · request • [L42 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214324.lua#L42) character, received, flag |
| event\_say · 28>30>35>37 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 → zeks == 2 | set\_global "zeks", "3", 5, "F" |
| event\_say · 28>30>35>39 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 → zeks == 4 | set\_global "zeks", "5", 5, "F" |
| event\_say · 28>30>35>45 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 → qglobals.cl\_vallon | delete\_global "cl\_vallon" |
| event\_say · 28>30>48 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks \< 2 and not qglobals.cl\_vallon | [L49 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214324.lua#L49) Planar, Projection, Vallon, Zek, existence, impressed, flicker, defeat, seems · hunt • [L51 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214324.lua#L51) checklist, received, flag • set\_global "cl\_vallon", "1", 5, "F" |

## Q03477

**A tortured soul** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/A_tortured_soul.lua)

NPC candidates 214078

Source text matches [T03237](../../zones/potactics/t-potactics.md#t03237). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03478

**An Arrow** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/An_Arrow.lua)

NPC candidates 214100

Source text matches [T03238](../../zones/potactics/t-potactics.md#t03238). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03479

**Animated Decorin Blade** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Animated_Decorin_Blade.lua)

NPC candidates 214310, 214326

Source text matches [T03239](../../zones/potactics/t-potactics.md#t03239). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03467

**Anival the Blade** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/%23Anival_the_Blade.lua)

NPC candidates 214033

Source text matches [T03227](../../zones/potactics/t-potactics.md#t03227). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03480

**Eriak** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Eriak.lua)

NPC candidates 214073

**Inputs** · hail / weapons / blood / dark courage / order

Source text matches [T03240](../../zones/potactics/t-potactics.md#t03240). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03481

**Frana Shimi** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Frana_Shimi.lua)

NPC candidates 214063

**Inputs** · hail / need them

Source text matches [T03241](../../zones/potactics/t-potactics.md#t03241). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03482

**Gindan Blademaster** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Gindan_Blademaster.lua)

NPC candidates 214031

Source text matches [T03242](../../zones/potactics/t-potactics.md#t03242). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03483

**Gindan Darkblade** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Gindan_Darkblade.lua)

NPC candidates 214032

Source text matches [T03243](../../zones/potactics/t-potactics.md#t03243). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03484

**Gindan Flayer** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Gindan_Flayer.lua)

NPC candidates 214084

Source text matches [T03244](../../zones/potactics/t-potactics.md#t03244). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03485

**Giwin Mirakon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Giwin_Mirakon.lua)

NPC candidates 214014

**Inputs** · hail

Source text matches [T03245](../../zones/potactics/t-potactics.md#t03245). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03486

**Glykus Helmir** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Glykus_Helmir.lua)

NPC candidates 214053

Source text matches [T03246](../../zones/potactics/t-potactics.md#t03246). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03487

**Huge spikes** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Huge_spikes.lua)

NPC candidates 214107

Source text matches [T03247](../../zones/potactics/t-potactics.md#t03247). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03494

**player** · dialogue, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 16>18 | id == 2 or id == 3 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214316) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214317) | MovePC 214, 279, 182, 5, 128\*2 |
| event\_click\_door · 16>26 | id == 2 or id == 3 → otherwise | [L27 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/player.lua#L27) magical, forces, doors, held, shut |
| event\_click\_door · 30>32 | id == 4 or id == 5 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214026) | MovePC 214, 279, 182, 5, 128\*2 |
| event\_click\_door · 30>38 | id == 4 or id == 5 → otherwise | [L39 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/player.lua#L39) magical, forces, doors, held, shut |
| event\_click\_door · 42>45 | id == 24 → rz and rz.valid and rz:IsEngaged() | MovePC 214, rz.X, rz.Y, rz.Z, rz.Heading |
| event\_click\_door · 42 | id == 24 | MovePC 203, -4, -191, -628, 149 |
| event\_click\_door · 52 | id == 25 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214053) | MovePC 203, -4, -191, -628, 149 |
| event\_click\_door · 55 | id == 26 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214054) | MovePC 203, -4, -191, -628, 149 |

## Q03493

**Rallos** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/encounters/Rallos.lua)

NPC candidates 214104, 214052, 214056, 214057, 214313, 214320, 214311, 214289, 214312, 214288, 214287, 214084, 214086, 214319

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RestoreSupervision · - | — | set\_timer "watchdog", WATCHDOG\_MS, encounter |
| RestoreSupervision · 62 | not initialized | set\_timer "initialize", 1000, encounter |
| Log · 74 | client.valid and client.GM | [L74 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/encounters/Rallos.lua#L74) variable |
| RP · - | — | [L78 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/encounters/Rallos.lua#L78) variable |
| Notice · 81 | not notices\[key\] or Now() - notices\[key\] \>= 30 | Now Now • Log Log kind, message |
| SaveState · - | — | set\_data stateKey, table.concat({phase, attempt, deaths\[TALLON\_TYPE\] and 1 or 0, deaths\[VALLON\_TYPE\] and 1 or 0, arrived\[TALLON\_TYPE\] and 1 or 0, arrived\[VALLON\_TYPE\] and 1 or 0, cooldownUntil, arenaUntil, guardDeaths\[BERIK\_TYPE\] and 1 or 0, guardDeaths\[GRUNHORK\_TYPE\] and 1 or 0, table.concat(arena, ","), table.concat(timers, " |
| LoadState · 102 | #fields ~= 13 | Log Log "ERROR", "Invalid saved encounter state; inspecting NPCs instead." |
| Schedule · - | — | set\_timer name, delay, encounter |
| Cancel · - | — | stop\_timer name, encounter |
| CancelActions · - | — | Cancel Cancel name |
| Track · 129>132 | mob and mob.valid → mob.NPCTypeID==VALLON\_SPAWN\_TYPE | SetEntityVariable "rallos\_copy", "1" |
| CleanupRoomAdds · 139 | mob and mob.valid and not mob:IsCorpse() and mob.NPCTypeID==t | Depop |
| CleanupElites · 145 | npc.valid and npc.SpawnPointID==0 and npc.NPCTypeID==ELITE\_TYPE | Depop |
| CleanupPitAdds · 150 | npc.valid and npc.SpawnPointID==0 and (npc.NPCTypeID==BOAR\_TYPE or npc.NPCTypeID==WRAITH\_TYPE) | Depop |
| ApplyGuardCooldown · - | — | Now Now |
| ApplyGuardCooldown · 159 | not spawn or not spawn.valid | Notice Notice "guard-"..id, "ERROR", "Guard spawnpoint "..id.." is missing; recovery will retry." |
| ApplyGuardCooldown · 161 | otherwise | SetTimer remaining |
| ApplyGuardCooldown · 168>169 | allOK → phase==4 | RP RP "The War Room falls silent. The Decorins will return when the Warlord is ready to issue his challenge again." |
| ApplyGuardCooldown · 168 | allOK | Log Log "RESET", string.format("Both guard spawnpoints enabled; cooldown remaining %.1f minutes.",remaining/60000) |
| EnsureUntargetable · 177 | not mob or not mob.valid | Notice Notice "placeholder", "ERROR", "Could not restore untargetable Rallos; recovery will retry." |
| HideUntargetable · - | — | Alive Alive UNTARGETABLE\_TYPE |
| HideUntargetable · 184 | mob | Depop |
| Leash · 194 | not applied | Log Log "WARN", npc.Name.." rejected Balance of the Nameless; explicit effect cleanup will still run." |
| Leash · - | — | [L198 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/encounters/Rallos.lua#L198) Funeral, Pyre, Kelador |
| Leash · 199 | npc:FindBuff(spell\[1\]) | Log Log "WARN", npc.Name.." still has "..spell\[2\].." after explicit effect cleanup; reset needs investigation." |
| Leash · 201 | npc.NPCTypeID==RALLOS\_ZEK\_TYPE | RP RP "Rallos Zek laughs, shaking the very walls of Drunder! The War Room is the battlefield, not the halls of Drunder!" |
| Leash · 203 | otherwise | RP RP string.format('The voice of %s booms in your mind, threatening to split your skull apart. "Cowardly dog! Weak, cowardly Norrathian! You will face me here, or face me not at all!"',npc.CleanName) |
| Leash · - | — | Log Log "LEASH", string.format("%s returned home from %.1f, %.1f, %.1f; aggro wiped, all buffs/debuffs cleared, HP restored; Balance of the Nameless applied: %s.",npc.Name,x,y,z,tostring(applied)) |
| ResetBrother · - | — | SetEntityVariable "rallos\_brother\_resetting", "1" |
| ResetBrother · - | — | Leash Leash npc, BROTHER\_HOMES\[npc.NPCTypeID\] |
| ResetBrother · - | — | SetEntityVariable "rallos\_brother\_resetting", "0" |
| ResetWarlord · - | — | SetEntityVariable "rallos\_resetting", "1" |
| ResetWarlord · - | — | Leash Leash npc, {705,0,-290,0} |
| ResetWarlord · - | — | SetEntityVariable "rallos\_resetting", "0" |
| Remaining · - | — | Now Now |
| StartIdle · - | — | Remaining Remaining previous |
| StartIdle · 237 | not npc:IsEngaged() | Now Now |
| StartIdle · - | — | set\_timer "bounds", (t==TALLON\_TYPE or t==VALLON\_TYPE) and 5000 or 6000, npc |
| StartIdle · 241 | not npc:IsEngaged() | set\_timer "depop", math.max(1,remaining), npc |
| StartIdle · - | — | SaveState SaveState |
| PauseIdle · 246 | v and v.started | Remaining Remaining v |
| PauseIdle · - | — | stop\_timer "depop" • SaveState SaveState |
| ResumeIdle · 251 | v and not v.started | Now Now • set\_timer "depop", math.max(1,v.remaining) • SaveState SaveState |
| IdleExpired · 257 | not v or not v.started | stop\_timer "depop" |
| IdleExpired · - | — | Remaining Remaining v |
| IdleExpired · 259 | remaining\>0 | set\_timer "depop", remaining |
| FailEncounter · - | — | Log Log "FAIL", reason |
| FailEncounter · - | — | Now Now |
| FailEncounter · - | — | RP RP "The fury of the Warlord subsides. His challenge is withdrawn, and the fallen Decorins prepare to rally once more." |
| FailEncounter · - | — | CancelActions CancelActions • SaveState SaveState |
| FailEncounter · - | — | Alive Alive t |
| FailEncounter · 269 | mob | Depop |
| FailEncounter · - | — | CleanupRoomAdds CleanupRoomAdds • CleanupPitAdds CleanupPitAdds |
| FailEncounter · - | — | CleanupElites CleanupElites |
| FailEncounter · - | — | RespawnArena RespawnArena |
| FailEncounter · - | — | EnsureUntargetable EnsureUntargetable • ApplyGuardCooldown ApplyGuardCooldown • SaveState SaveState |
| StartAttempt · - | — | RestoreSupervision RestoreSupervision |
| StartAttempt · - | — | SaveState SaveState |
| StartAttempt · 281 | not EnsureUntargetable() | FailEncounter FailEncounter "Missing untargetable Rallos at encounter start." |
| StartAttempt · 284 | not spawn or not spawn.valid | FailEncounter FailEncounter "Missing door-guard spawnpoint "..id |
| StartAttempt · - | — | unique\_spawn Tallon\_Zek · TALLON\_TYPE, 31, 0, 621, -560, 158, 192 |
| StartAttempt · - | — | unique\_spawn Vallon\_Zek · VALLON\_TYPE, 30, 0, 594, 581, 158, 192 |
| StartAttempt · 291 | not tallon or not tallon.valid or not vallon or not vallon.valid | FailEncounter FailEncounter "Could not spawn both event brothers." |
| StartAttempt · - | — | CheckFloorSpawns CheckFloorSpawns |
| StartAttempt · - | — | RP RP "The air of Drunder grows strangely cold as a rumble shakes through the fortress' walls. The Warlord stirs." |
| StartAttempt · - | — | RP RP "Rallos Zek is unbothered by the death of his War Room guards -- he summoned Tallon and Vallon Zek to the War Room to deal with you!" |
| StartAttempt · - | — | Log Log "PHASE", "Both door guards killed; Tallon and Vallon are traveling to the council room." |
| AdvanceBrothers · - | — | Alive Alive UNTARGETABLE\_TYPE |
| AdvanceBrothers · 304 | not mob | FailEncounter FailEncounter "Untargetable Rallos disappeared before the upstairs transition." |
| AdvanceBrothers · - | — | SaveState SaveState • Cancel Cancel "brothers\_killed" |
| AdvanceBrothers · - | — | unique\_spawn Rallos\_Zek · RALLOS\_ZEK\_TYPE, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading |
| AdvanceBrothers · 308 | not rz or not rz.valid | FailEncounter FailEncounter "Upstairs Rallos failed to spawn." |
| AdvanceBrothers · - | — | HideUntargetable HideUntargetable |
| AdvanceBrothers · - | — | RP RP "A tremor rumbles through the halls of Drunder. Terror wells up inside you as you struggle to keep your footing." |
| AdvanceBrothers · - | — | RP RP \[\[Rallos Zek takes notice at the death of his sons. The Warlord is impressed. "Come then, mortals! Raise your blades against the might of the Warlord!"\]\] |
| AdvanceBrothers · - | — | CheckFloorSpawns CheckFloorSpawns • Log Log "PHASE", "Both event brothers confirmed killed; upstairs Rallos spawned." |
| ControllerTimerEvent · - | — | Notice Notice "legacy-timer-"..e.timer, "WARN", "Ignored obsolete controller timer "..e.timer.."; encounter timers own recovery." |
| ControllerTimerEvent · - | — | stop\_timer e.timer |
| ControllerSignalEvent · - | — | Notice Notice "legacy-signal-"..e.signal, "WARN", "Ignored obsolete controller signal "..e.signal.."; encounter callbacks own transitions." |
| UntargetableSpawnEvent · 342 | phase==2 or phase==3 | Depop • Notice Notice "placeholder-active", "WARN", "Removed untargetable Rallos during an active Rallos fight; encounter state retained." |
| UntargetableSpawnEvent · 345 | phase==1 | Notice Notice "placeholder-brothers", "WARN", "Untargetable Rallos spawned during the brother phase; encounter state retained." |
| AdmitGuildOneGuard · - | — | CancelActions CancelActions |
| AdmitGuildOneGuard · - | — | Alive Alive typ |
| AdmitGuildOneGuard · 362 | mob | Depop |
| AdmitGuildOneGuard · - | — | CleanupRoomAdds CleanupRoomAdds • CleanupPitAdds CleanupPitAdds • CleanupElites CleanupElites • RespawnArena RespawnArena |
| AdmitGuildOneGuard · 365 | arenaEmpty | Now Now |
| AdmitGuildOneGuard · - | — | EnsureUntargetable EnsureUntargetable |
| AdmitGuildOneGuard · - | — | SaveState SaveState |
| AdmitGuildOneGuard · - | — | Log Log "QUAKE", "Native Guild 1 guard admitted a fresh round; old progress and cooldown cleared without forcing respawn timers." |
| DoorGuardDeathEvent · - | — | RestoreSupervision RestoreSupervision |
| DoorGuardDeathEvent · 378 | not initialized | Initialize Initialize |
| DoorGuardDeathEvent · 379 | phase~=0 | Log Log "WARN", "Guard death ignored while encounter is not ready." |
| DoorGuardDeathEvent · - | — | RP RP (t==BERIK\_TYPE and "Decorin Berik" or "Decorin Grunhork").." falls at the gates of the War Room. The Warlord watches in silence." |
| DoorGuardDeathEvent · - | — | Log Log "KILL", NPC.Name.." killed; waiting for both door guards." |
| DoorGuardDeathEvent · - | — | SaveState SaveState • Schedule Schedule "doors", 3000 |
| DoorGuardSpawnEvent · - | — | RestoreSupervision RestoreSupervision |
| DoorGuardSpawnEvent · 389 | not initialized | Initialize Initialize |
| DoorGuardSpawnEvent · - | — | AdmitGuildOneGuard AdmitGuildOneGuard NPC |
| DoorGuardSpawnEvent · 392 | phase==0 and guardDeaths\[t\] | SaveState SaveState • Log Log "RESET", NPC.CleanName.." returned to its post; its previous kill no longer counts toward starting the encounter." |
| DoorGuardSpawnEvent · - | — | stop\_timer "bounds" |
| BrotherDeathEvent · - | — | RP RP (t==TALLON\_TYPE and "Tallon Zek" or "Vallon Zek").." has fallen. The halls of Drunder tremble at the death of a son of War." |
| BrotherDeathEvent · - | — | SaveState SaveState • Log Log "KILL", NPC.Name.." confirmed killed." |
| BrotherDeathEvent · - | — | Schedule Schedule "brothers\_killed", 3000 |
| SpawnRoomAdd · - | — | spawn2 t, 0, 0, x, y, 178, h |
| SpawnRoomAdd · 411 | not mob or not mob.valid | FailEncounter FailEncounter "Failed to spawn room add type "..t |
| SpawnRoomAdd · - | — | Track Track mob |
| RoomAddSpawnEvent · 416 | phase\>=1 and phase\<=3 and NPC.SpawnPointID==0 and NPC.X\>0 and NPC.Z\>150 | Track Track NPC |
| RoomAddSpawnEvent · 416>418 | phase\>=1 and phase\<=3 and NPC.SpawnPointID==0 and NPC.X\>0 and NPC.Z\>150 → NPC.NPCTypeID==VALLON\_SPAWN\_TYPE | SetEntityVariable "rallos\_copy", "1" |
| VallonWaypointArrive · 423 | e.wp == 3 and phase == 1 and not arrived\[NPC.NPCTypeID\] | SaveState SaveState • RP RP "Vallon Zek enters the War Room and prepares to defend the honor of his father." • Log Log "ARRIVE", NPC.Name.." reached the council room; travel protection removed." • SpawnRoomAdd SpawnRoomAdd t, x\[i\], y, h |
| VallonWaypointArrive · 423>436 | e.wp == 3 and phase == 1 and not arrived\[NPC.NPCTypeID\] → mob and mob.valid | signal Gindan\_Flayer · 214084, mob.ID |
| TallonWaypointArrive · 442 | e.wp == 3 and phase == 1 and not arrived\[NPC.NPCTypeID\] | SaveState SaveState • RP RP "Tallon Zek enters the War Room and prepares to defend the honor of his father." • Log Log "ARRIVE", NPC.Name.." reached the council room; travel protection removed." • SpawnRoomAdd SpawnRoomAdd t, x\[i\], y, h |
| BrotherSpawnEvent · 459 | phase~=1 | Notice Notice "unexpected-brother", "ERROR", "Event brother spawned outside the brother phase; removing it." • Depop |
| BrotherSpawnEvent · - | — | StartIdle StartIdle NPC, FailureTimeout(1200000) • FailureTimeout FailureTimeout 1200000 |
| BrotherSpawnEvent · - | — | set\_next\_hp\_event 50 |
| BrotherSpawnEvent · - | — | Log Log "SPAWN", string.format("%s spawned; idle allowance %.1f minutes.",NPC.Name,idle\[NPC.NPCTypeID\].remaining/60000) |
| BrotherTimerEvent · 472 | e.timer=="bounds" and NPC.X\>820 | ResetBrother ResetBrother NPC • ResumeIdle ResumeIdle NPC |
| BrotherTimerEvent · 472>474>476 | e.timer=="bounds" and NPC.X\>820 → not arrived\[t\] → t==TALLON\_TYPE | TallonWaypointArrive TallonWaypointArrive {self=NPC,wp=3} |
| BrotherTimerEvent · 472>474>477 | e.timer=="bounds" and NPC.X\>820 → not arrived\[t\] → otherwise | VallonWaypointArrive VallonWaypointArrive {self=NPC,wp=3} |
| BrotherTimerEvent · 480 | e.timer=="depop" and IdleExpired(NPC) | FailEncounter FailEncounter NPC.Name.." exhausted its idle allowance; this is a failure, not a kill." |
| VallonHPEvent · 487 | e.hp\_event == 50 and not copiesSpawned | SaveState SaveState • spawn2 Vallon\_Zek · VALLON\_SPAWN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • Track Track mob • spawn2 Vallon\_Zek · VALLON\_SPAWN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • Track Track mob • CheckFloorSpawns CheckFloorSpawns |
| VallonHPEvent · 487>491 | e.hp\_event == 50 and not copiesSpawned → not mob or not mob.valid | FailEncounter FailEncounter "Vallon copy failed to spawn." |
| VallonHPEvent · 487>499 | e.hp\_event == 50 and not copiesSpawned → not mob or not mob.valid | FailEncounter FailEncounter "Vallon copy failed to spawn." |
| RallosSpawnEvent · 508 | phase~=2 | Notice Notice "unexpected-rallos", "ERROR", "Upstairs Rallos spawned outside phase 2; removing it." • Depop |
| RallosSpawnEvent · - | — | StartIdle StartIdle NPC, FailureTimeout(1170000) • FailureTimeout FailureTimeout 1170000 • set\_next\_hp\_event 98 |
| RallosSpawnEvent · - | — | Log Log "SPAWN", "Upstairs Rallos spawned; idle allowance starts when not engaged." |
| RallosCombatEvent · 516 | e.joined | PauseIdle PauseIdle NPC • set\_timer "elites", 20000 • RP RP "Rallos Zek raises his axe as flames explode from it! The Warlord has accepted your challenge!" • Log Log "ENGAGE", "Upstairs Rallos engaged; idle timer stopped." |
| RallosCombatEvent · 516>518 | e.joined → NPC.HPRatio\>98 | set\_next\_hp\_event 98 |
| RallosCombatEvent · 521 | otherwise | stop\_timer "elites" • ResumeIdle ResumeIdle NPC • RP RP "Rallos Zek lowers his blade and waits. The War Room remains his battlefield." • Log Log "DISENGAGE", "Upstairs Rallos disengaged; remaining idle timer resumed." |
| RallosTimerEvent · 530 | e.timer=="bounds" and NPC.Z\<115 | Leash Leash NPC, {500,20,194.125,64} • ResumeIdle ResumeIdle NPC |
| RallosTimerEvent · 532 | e.timer=="elites" | set\_timer "elites", 50000 |
| RallosTimerEvent · 532>534 | e.timer=="elites" → NPC:IsEngaged() | spawn2 A\_Decorin\_Elite · ELITE\_TYPE, 0, 0, 1060, 581, 124, 192 • spawn2 A\_Decorin\_Elite · ELITE\_TYPE, 0, 0, 1060, -560, 124, 192 |
| RallosTimerEvent · 532>534>537 | e.timer=="elites" → NPC:IsEngaged() → not a or not a.valid or not b or not b.valid | FailEncounter FailEncounter "Elite wave failed to spawn." |
| RallosTimerEvent · 539 | e.timer=="depop" and IdleExpired(NPC) | FailEncounter FailEncounter "Upstairs Rallos exhausted its idle allowance." |
| RallosDeathEvent · 543 | phase==2 | FailEncounter FailEncounter "Upstairs Rallos died before completing the Warlord transition." |
| RallosHPEvent · 548 | e.hp\_event==98 | set\_next\_hp\_event 75 • CheckFloorSpawns CheckFloorSpawns |
| RallosHPEvent · 550 | e.hp\_event==75 | set\_next\_hp\_event 50 • DespawnArena DespawnArena • CheckFloorSpawns CheckFloorSpawns • Log Log "PHASE", "Rallos reached 75%; arena spawnpoints disabled for the pit fight." |
| RallosHPEvent · 553 | e.hp\_event==50 | SaveState SaveState • unique\_spawn Rallos\_Zek\_the\_Warlord · WARLORD\_TYPE, 0, 0, 705, 0, -290, 0 • CleanupRoomAdds CleanupRoomAdds • RP RP "Rallos Zek leaps from the War Room into the cleared pit below! The force of his landing shakes the very foundations of Drunder, sending dust and stone crashing from the halls above." • RP RP 'Rallos Zek shouts, "Come then! Come! Raise your blades against the Might and Fury of War! Warriors of Drunder! Watch as The Warlord shows you true might and battle!"' • Log Log "PHASE", "Rallos reached 50%; Warlord spawned in the pit and council-room adds removed." • depop |
| RallosHPEvent · 553>557 | e.hp\_event==50 → not warlord or not warlord.valid | FailEncounter FailEncounter "Warlord failed to spawn at the 50% transition." |
| DespawnArena · - | — | RP RP \[\[The warriors of Drunder hear the clash of blades and the thunder of spells from the War Room. Rallos Zek's voice rises above the din: "Stand aside! I will deal with these mortals myself!" They rush into the higher halls, eager to claim a better vantage point and witness their Warlord's fury.\]\] |
| DespawnArena · 574 | otherwise | Notice Notice "arena-"..id, "ERROR", "Missing arena spawnpoint "..id |
| DespawnArena · - | — | SaveState SaveState |
| RespawnArena · 583 | otherwise | Notice Notice "arena-"..id, "ERROR", "Arena restoration pending for missing spawnpoint "..id |
| RespawnArena · - | — | SaveState SaveState |
| RespawnWraithCorpses · 591 | not spawn or not spawn.valid | FailEncounter FailEncounter "Missing wraith-corpse spawnpoint "..id |
| RespawnWraithCorpses · - | — | SetTimer 1 |
| RespawnWraithCorpses · - | — | Log Log "SPAWN", "Five wraith-corpse spawnpoints enabled; spawn timers triggered." |
| WarlordSpawnEvent · 598 | phase~=3 | Notice Notice "unexpected-warlord", "ERROR", "Warlord spawned outside pit phase; removing it." • Depop |
| WarlordSpawnEvent · - | — | StartIdle StartIdle NPC, FailureTimeout(1200000) • FailureTimeout FailureTimeout 1200000 |
| WarlordSpawnEvent · - | — | Log Log "SPAWN", "Warlord ready in the pit." |
| WarlordCombatEvent · 607 | e.joined | PauseIdle PauseIdle NPC • set\_timer "twitch", 55000 • stop\_timer "checkhp" • RP RP "The Warlord meets your challenge in the pit of Drunder. The might and fury of War are upon you!" • Log Log "ENGAGE", "Warlord engaged; idle timer stopped." |
| WarlordCombatEvent · 611 | otherwise | stop\_timer "twitch" • Cancel Cancel "wraiths" • ResumeIdle ResumeIdle NPC • CleanupPitAdds CleanupPitAdds • ResetWarlord ResetWarlord NPC • RP RP "The Warlord calls back his fallen champions and waits for challengers worthy of War." • Log Log "DISENGAGE", "Warlord disengaged; pending pit wave canceled, pit adds removed, full reset applied to the living boss, idle timer resumed." |
| WarlordTimerEvent · 623>624>626>628 | e.timer == "bounds" → NPC.X \> 940 or NPC.X \< 439 or NPC.Y \< -400 or NPC.Y \> 410 or NPC.Z \> -250 → NPC:IsEngaged() → target and target.valid | RP RP "Rallos begins to laugh, causing the earth to rumble around you. 'Enough of this foolishness! The warlord has better things to do then chase petty mortals all day!'" • CastSpell 982, target.ID |
| WarlordTimerEvent · 623>624 | e.timer == "bounds" → NPC.X \> 940 or NPC.X \< 439 or NPC.Y \< -400 or NPC.Y \> 410 or NPC.Z \> -250 | ResetWarlord ResetWarlord NPC • ResumeIdle ResumeIdle NPC |
| WarlordTimerEvent · 638>639 | e.timer == "checkhp" → NPC.HP == NPC.MaxHP | stop\_timer e.timer • depop\_all BOAR\_TYPE • depop\_all WRAITH\_TYPE |
| WarlordTimerEvent · 645 | e.timer == "twitch" | RP RP "The corpses of the unworthy begin to twitch and spasm as fallen champions rise again to try and prove their worth to the might and glory of Rallos Zek!" • Schedule Schedule "wraiths", 10000 |
| WarlordTimerEvent · 649 | e.timer == "depop" and IdleExpired(NPC) | FailEncounter FailEncounter "Warlord exhausted its idle allowance." |
| WarlordDeathEvent · - | — | CancelActions CancelActions • Now Now |
| WarlordDeathEvent · - | — | Now Now • SaveState SaveState |
| WarlordDeathEvent · - | — | CleanupRoomAdds CleanupRoomAdds • CleanupPitAdds CleanupPitAdds • CleanupElites CleanupElites |
| WarlordDeathEvent · - | — | ApplyGuardCooldown ApplyGuardCooldown |
| WarlordDeathEvent · - | — | RP RP "Rallos Zek, the Warlord, has fallen! The halls of Drunder echo with cries of rage as the very foundations of the Plane of Tactics tremble and quake as his colossal form crashes to the ground before the might of the Norrathians!" |
| WarlordDeathEvent · - | — | Log Log "SUCCESS", "Warlord confirmed killed; guards on 66-hour cooldown, arena restoration in 30 minutes." |
| EliteSpawnEvent · 666 | phase~=2 and phase~=3 | Depop |
| EliteSpawnEvent · - | — | set\_timer "depop", 1200000 |
| EliteSpawnEvent · - | — | set\_timer "aggro", 10000 |
| EliteSpawnEvent · - | — | set\_timer "check", 10000 |
| EliteTimerEvent · 673>680 | e.timer == "aggro" → rz and rz.valid | MoveTo rz.X, rz.Y, rz.Z, -1, true |
| EliteTimerEvent · 673>680>686 | e.timer == "aggro" → rz and rz.valid → t and t.valid | AddToHateList t, 20 • stop\_timer e.timer |
| EliteTimerEvent · 702 | e.timer == "depop" | depop |
| SpawnPitWave · - | — | spawn2 A\_Chaos\_Boar · BOAR\_TYPE, 0, 0, 705, 0, -290, 0 |
| SpawnPitWave · 723 | not mob or not mob.valid | FailEncounter FailEncounter "Pit boar failed to spawn." |
| SpawnPitWave · 731>733 | npc.valid → typesMap\[npc.NPCTypeID\] | spawn2 A\_Chaos\_Wraith · WRAITH\_TYPE, 0, 0, npc.X, npc.Y, npc.Z+5, math.random(1, 255) • Depop true |
| SpawnPitWave · 731>733>735 | npc.valid → typesMap\[npc.NPCTypeID\] → not mob or not mob.valid | FailEncounter FailEncounter "Pit wraith failed to spawn." |
| PitAddSpawnEvent · - | — | set\_timer "depop", 600000 |
| PitAddSpawnEvent · - | — | set\_timer "move", 10 |
| PitAddSpawnEvent · - | — | set\_timer "bounds", 6000 |
| PitAddTimerEvent · 753 | e.timer == "move" | set\_timer e.timer, 6000 • Alive Alive WARLORD\_TYPE |
| PitAddTimerEvent · 753>757 | e.timer == "move" → rz and not NPC:IsEngaged() | MoveTo rz.X, rz.Y, rz.Z, -1, true |
| PitAddTimerEvent · 761>763 | e.timer == "bounds" → NPC.X \> 940 or NPC.X \< 439 or NPC.Y \< -400 or NPC.Y \> 410 or NPC.Z \> -250 | set\_timer "move", 10 |
| PitAddTimerEvent · 771 | e.timer == "depop" | depop |
| DepopCombatEvent · 778>780 | t==TALLON\_TYPE or t==VALLON\_TYPE → e.joined | PauseIdle PauseIdle NPC |
| DepopCombatEvent · 778>782>784 | t==TALLON\_TYPE or t==VALLON\_TYPE → otherwise → arrived\[t\] | ResetBrother ResetBrother NPC |
| DepopCombatEvent · 778>782 | t==TALLON\_TYPE or t==VALLON\_TYPE → otherwise | ResumeIdle ResumeIdle NPC |
| DepopCombatEvent · 778 | t==TALLON\_TYPE or t==VALLON\_TYPE | RP RP name..(e.joined and " meets your challenge. Steel and sorcery clash in the War Room!" or " withdraws from battle and waits for you in the War Room.") • Log Log e.joined and "ENGAGE" or "DISENGAGE", NPC.Name..(e.joined and " engaged; idle timer stopped." or " disengaged; remaining idle timer resumed.") |
| Reattach · - | — | StartIdle StartIdle npc, timeout |
| Reattach · 797 | t==RALLOS\_ZEK\_TYPE | signal t, 9001 |
| Reattach · 797>799 | t==RALLOS\_ZEK\_TYPE → npc:IsEngaged() | set\_timer "elites", 20000, npc |
| Reattach · 800 | t==WARLORD\_TYPE and npc:IsEngaged() | set\_timer "twitch", 55000, npc |
| Reattach · 801>804 | t==TALLON\_TYPE or t==VALLON\_TYPE → t==VALLON\_TYPE | signal t, 9001 |
| BossRecoverySignalEvent · 811>813 | t==RALLOS\_ZEK\_TYPE and phase==2 → hp\<=50 | RallosHPEvent RallosHPEvent {self=NPC,hp\_event=50} |
| BossRecoverySignalEvent · 811>814 | t==RALLOS\_ZEK\_TYPE and phase==2 → otherwise | set\_next\_hp\_event hp\>98 and 98 or (hp\>75 and 75 or 50) |
| BossRecoverySignalEvent · 815 | t==VALLON\_TYPE and phase==1 and not copiesSpawned and NPC.HPRatio\>50 | set\_next\_hp\_event 50 |
| callback 817 · - | — | LoadState LoadState |
| callback 817 · 820>824 | not saved → phase\>0 | Log Log "WARN", "Adopting an existing encounter without saved kill history; missing brothers will cause recovery." |
| callback 817 · 827 | npc.valid and npc.SpawnPointID==0 and ((npc.NPCTypeID==VALLON\_SPAWN\_TYPE and npc:GetEntityVariable("rallos\_copy")=="1") or (npc.X\>0 and npc.Z\>150 and (npc.NPCTypeID==FLAYER\_TYPE or npc.NPCTypeID==SHADOW\_TYPE or npc.NPCTypeID==VALLON\_SPAWN\_TYPE))) | Track Track npc |
| callback 817 · 827>832 | npc.valid and npc.SpawnPointID==0 and ((npc.NPCTypeID==VALLON\_SPAWN\_TYPE and npc:GetEntityVariable("rallos\_copy")=="1") or (npc.X\>0 and npc.Z\>150 and (npc.NPCTypeID==FLAYER\_TYPE or npc.NPCTypeID==SHADOW\_TYPE or npc.NPCTypeID==VALLON\_SPAWN\_TYPE))) → npc.NPCTypeID==VALLON\_SPAWN\_TYPE | SetEntityVariable "rallos\_copy", "1" |
| callback 817 · - | — | AdmitGuildOneGuard AdmitGuildOneGuard Alive(BERIK\_TYPE) • Alive Alive BERIK\_TYPE • AdmitGuildOneGuard AdmitGuildOneGuard Alive(GRUNHORK\_TYPE) • Alive Alive GRUNHORK\_TYPE |
| callback 817 · 837>838 | phase\>=1 and phase\<=3 → phase==2 or phase==3 | HideUntargetable HideUntargetable |
| callback 817 · 837 | phase\>=1 and phase\<=3 | Alive Alive t |
| callback 817 · 837>842 | phase\>=1 and phase\<=3 → npc | Reattach Reattach npc, FailureTimeout(t==RALLOS\_ZEK\_TYPE and 1170000 or 1200000) • FailureTimeout FailureTimeout t==RALLOS\_ZEK\_TYPE and 1170000 or 1200000 |
| callback 817 · 837>843 | phase\>=1 and phase\<=3 → not deaths\[t\] | FailEncounter FailEncounter "Reload recovery found a missing phase NPC: "..t |
| callback 817 · 837>845 | phase\>=1 and phase\<=3 → phase==1 and deaths\[TALLON\_TYPE\] and deaths\[VALLON\_TYPE\] | Schedule Schedule "brothers\_killed", 3000 |
| callback 817 · 846 | phase==4 or phase==5 | EnsureUntargetable EnsureUntargetable • ApplyGuardCooldown ApplyGuardCooldown |
| callback 817 · 848 | otherwise | Alive Alive t |
| callback 817 · 848>850 | otherwise → npc | stop\_timer "bounds", npc |
| callback 817 · 848>854 | otherwise → a and a.valid and b and b.valid and (not a:Enabled() or not b:Enabled()) | FailEncounter FailEncounter "No active boss, but door-guard spawnpoints were disabled on initialization." |
| callback 817 · 848>856 | otherwise → guardDeaths\[BERIK\_TYPE\] and guardDeaths\[GRUNHORK\_TYPE\] | StartAttempt StartAttempt |
| callback 817 · - | — | SaveState SaveState • Log Log "LOAD", "Recovery script loaded; encounter-owned supervision active every five seconds." |
| Watchdog · - | — | AdmitGuildOneGuard AdmitGuildOneGuard Alive(BERIK\_TYPE) • Alive Alive BERIK\_TYPE • AdmitGuildOneGuard AdmitGuildOneGuard Alive(GRUNHORK\_TYPE) • Alive Alive GRUNHORK\_TYPE |
| Watchdog · 863 | arenaUntil\>0 and Now()\>=arenaUntil | RespawnArena RespawnArena |
| Watchdog · 863>865 | arenaUntil\>0 and Now()\>=arenaUntil → not arenaEmpty | SaveState SaveState • RP RP "The creatures of Drunder return to the pit. The arena stirs once more." • Log Log "RESTORE", "Arena spawnpoints restored after victory." |
| Watchdog · 870 | phase==4 and arenaEmpty | RespawnArena RespawnArena |
| Watchdog · 871>872 | phase\>=1 and phase\<=3 → phase==2 or phase==3 | HideUntargetable HideUntargetable |
| Watchdog · 871 | phase\>=1 and phase\<=3 | Alive Alive t |
| Watchdog · 871>877 | phase\>=1 and phase\<=3 → not mob or (expected\[t\] and mob.ID~=expected\[t\]) | Now Now |
| Watchdog · 871>877>879 | phase\>=1 and phase\<=3 → not mob or (expected\[t\] and mob.ID~=expected\[t\]) → Now()-missingSince\[t\]\>=MISSING\_GRACE | FailEncounter FailEncounter "Supervisor detected missing/replaced phase NPC "..t.." without a recorded kill." |
| Watchdog · 871>880>882 | phase\>=1 and phase\<=3 → otherwise → phase==1 and not arrived\[t\] and idle\[t\] and idle\[t\].started and Now()-idle\[t\].started\>180 | Notice Notice "travel-"..t, "WARN", mob.Name.." has not reached council-room waypoint 3; check its path/grid. The normal idle deadline remains in effect." |
| Watchdog · 871>887 | phase\>=1 and phase\<=3 → phase==1 and deaths\[TALLON\_TYPE\] and deaths\[VALLON\_TYPE\] | AdvanceBrothers AdvanceBrothers |
| Watchdog · 888 | phase==4 or phase==5 | EnsureUntargetable EnsureUntargetable |
| Watchdog · 888>892 | phase==4 or phase==5 → not spawn or not spawn.valid | Notice Notice "guard-"..id, "ERROR", "Missing guard spawnpoint "..id |
| Watchdog · 888>893 | phase==4 or phase==5 → not spawn:Enabled() | ApplyGuardCooldown ApplyGuardCooldown |
| Watchdog · 888>895 | phase==4 or phase==5 → npc and npc.valid and Now()\<cooldownUntil | Depop • SetTimer math.max(1,(cooldownUntil-Now())\*1000) • Now Now • Notice Notice "early-guard-"..id, "WARN", "Guard appeared before cooldown expired; cooldown restored." |
| Watchdog · 888>900>901>905 | phase==4 or phase==5 → Now()\>=cooldownUntil → not cooldownReleased → spawn and spawn.valid and not spawn:NPCPointerValid() | SetTimer 1 |
| Watchdog · 888>900>908 | phase==4 or phase==5 → Now()\>=cooldownUntil → Alive(BERIK\_TYPE) and Alive(GRUNHORK\_TYPE) | RP RP "The Decorins return to their posts. The War Room stands ready for those who would challenge the Warlord again." • SaveState SaveState • Log Log "READY", "Both door guards spawned; next encounter can begin." |
| Watchdog · 888>900>912 | phase==4 or phase==5 → Now()\>=cooldownUntil → otherwise | Notice Notice "guards-pending", "WARN", "Cooldown expired; waiting for both guard NPCs to spawn. Spawn conditions/server policy may still block them." |
| event\_timer · 917 | e.timer=="initialize" | stop\_timer e.timer • Initialize Initialize |
| event\_timer · 918 | e.timer=="watchdog" | Watchdog Watchdog |
| event\_timer · - | — | Cancel Cancel e.timer |
| event\_timer · 921 | e.timer=="doors" | StartAttempt StartAttempt |
| event\_timer · 922 | e.timer=="brothers\_killed" | AdvanceBrothers AdvanceBrothers |
| event\_timer · 923 | e.timer=="wraiths" | SpawnPitWave SpawnPitWave |
| callback 926 · 928 | not ok | Log Log "ERROR", "Lua callback failed: "..tostring(err) |
| callback 926 · 928>931 | not ok → not recovered | Log Log "ERROR", "Recovery also failed: "..tostring(recoveryError) |
| callback 926 · 928>932 | not ok → not initialized and e.timer=="initialize" | set\_timer "initialize", 5000, encounter |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer CONTROLLER\_TYPE SafeHandler(ControllerTimerEvent) • SafeHandler SafeHandler ControllerTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.signal CONTROLLER\_TYPE SafeHandler(ControllerSignalEvent) • SafeHandler SafeHandler ControllerSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn UNTARGETABLE\_TYPE SafeHandler(UntargetableSpawnEvent) • SafeHandler SafeHandler UntargetableSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete BERIK\_TYPE SafeHandler(DoorGuardDeathEvent) • SafeHandler SafeHandler DoorGuardDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete GRUNHORK\_TYPE SafeHandler(DoorGuardDeathEvent) • SafeHandler SafeHandler DoorGuardDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete TALLON\_TYPE SafeHandler(BrotherDeathEvent) • SafeHandler SafeHandler BrotherDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete VALLON\_TYPE SafeHandler(BrotherDeathEvent) • SafeHandler SafeHandler BrotherDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn TALLON\_TYPE SafeHandler(BrotherSpawnEvent) • SafeHandler SafeHandler BrotherSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer TALLON\_TYPE SafeHandler(BrotherTimerEvent) • SafeHandler SafeHandler BrotherTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat TALLON\_TYPE SafeHandler(DepopCombatEvent) • SafeHandler SafeHandler DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn VALLON\_TYPE SafeHandler(BrotherSpawnEvent) • SafeHandler SafeHandler BrotherSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer VALLON\_TYPE SafeHandler(BrotherTimerEvent) • SafeHandler SafeHandler BrotherTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat VALLON\_TYPE SafeHandler(DepopCombatEvent) • SafeHandler SafeHandler DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.hp VALLON\_TYPE SafeHandler(VallonHPEvent) • SafeHandler SafeHandler VallonHPEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.waypoint\_arrive TALLON\_TYPE SafeHandler(TallonWaypointArrive) • SafeHandler SafeHandler TallonWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.waypoint\_arrive VALLON\_TYPE SafeHandler(VallonWaypointArrive) • SafeHandler SafeHandler VallonWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn RALLOS\_ZEK\_TYPE SafeHandler(RallosSpawnEvent) • SafeHandler SafeHandler RallosSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer RALLOS\_ZEK\_TYPE SafeHandler(RallosTimerEvent) • SafeHandler SafeHandler RallosTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat RALLOS\_ZEK\_TYPE SafeHandler(RallosCombatEvent) • SafeHandler SafeHandler RallosCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.hp RALLOS\_ZEK\_TYPE SafeHandler(RallosHPEvent) • SafeHandler SafeHandler RallosHPEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn ELITE\_TYPE SafeHandler(EliteSpawnEvent) • SafeHandler SafeHandler EliteSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer ELITE\_TYPE SafeHandler(EliteTimerEvent) • SafeHandler SafeHandler EliteTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat ELITE\_TYPE SafeHandler(DepopCombatEvent) • SafeHandler SafeHandler DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn WARLORD\_TYPE SafeHandler(WarlordSpawnEvent) • SafeHandler SafeHandler WarlordSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer WARLORD\_TYPE SafeHandler(WarlordTimerEvent) • SafeHandler SafeHandler WarlordTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat WARLORD\_TYPE SafeHandler(WarlordCombatEvent) • SafeHandler SafeHandler WarlordCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete WARLORD\_TYPE SafeHandler(WarlordDeathEvent) • SafeHandler SafeHandler WarlordDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn WRAITH\_TYPE SafeHandler(PitAddSpawnEvent) • SafeHandler SafeHandler PitAddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer WRAITH\_TYPE SafeHandler(PitAddTimerEvent) • SafeHandler SafeHandler PitAddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat WRAITH\_TYPE SafeHandler(DepopCombatEvent) • SafeHandler SafeHandler DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn BOAR\_TYPE SafeHandler(PitAddSpawnEvent) • SafeHandler SafeHandler PitAddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer BOAR\_TYPE SafeHandler(PitAddTimerEvent) • SafeHandler SafeHandler PitAddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat BOAR\_TYPE SafeHandler(DepopCombatEvent) • SafeHandler SafeHandler DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn BERIK\_TYPE SafeHandler(DoorGuardSpawnEvent) • SafeHandler SafeHandler DoorGuardSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn GRUNHORK\_TYPE SafeHandler(DoorGuardSpawnEvent) • SafeHandler SafeHandler DoorGuardSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete RALLOS\_ZEK\_TYPE SafeHandler(RallosDeathEvent) • SafeHandler SafeHandler RallosDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.signal RALLOS\_ZEK\_TYPE SafeHandler(BossRecoverySignalEvent) • SafeHandler SafeHandler BossRecoverySignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.signal VALLON\_TYPE SafeHandler(BossRecoverySignalEvent) • SafeHandler SafeHandler BossRecoverySignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn FLAYER\_TYPE SafeHandler(RoomAddSpawnEvent) • SafeHandler SafeHandler RoomAddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn SHADOW\_TYPE SafeHandler(RoomAddSpawnEvent) • SafeHandler SafeHandler RoomAddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn VALLON\_SPAWN\_TYPE SafeHandler(RoomAddSpawnEvent) • SafeHandler SafeHandler RoomAddSpawnEvent |
| event\_encounter\_load · - | — | set\_timer "initialize", 1000, encounter |
| event\_encounter\_load · - | — | set\_timer "watchdog", WATCHDOG\_MS, encounter |
| file · - | — | SafeHandler SafeHandler encounterTimer |

## Q03468

**Rallos Zek** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/%23Rallos_Zek_.lua)

NPC candidates 214052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| DepopCorpses · 22>24 | npc.valid → CORPSE\_TYPES\[npc.NPCTypeID\] | Depop true |
| event\_spawn · - | — | set\_timer "corpses", 60000 |
| event\_timer · 53>58 | e.timer == "corpses" → roll \< 60 | GetCorpse GetCorpse |
| event\_timer · 53>58>60 | e.timer == "corpses" → roll \< 60 → corpse and corpse.valid | [L61 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/%23Rallos_Zek_.lua#L61) Rallos, eternal, renewed, battle, corpse, power • spawn2 eq.ChooseRandom(214015, 214017, 214021, 214090), 29, 0, corpse.X, corpse.Y, corpse.Z, 0 • set\_timer "depop", 300000, spawn • Depop true |
| event\_timer · 53>68 | e.timer == "corpses" → roll \< 85 | GetCorpse GetCorpse |
| event\_timer · 53>68>70 | e.timer == "corpses" → roll \< 85 → corpse and corpse.valid | [L71 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/%23Rallos_Zek_.lua#L71) Zek, lacking, corpse, found, power, rent • spawn2 A\_tortured\_soul · 214078, 29, 0, corpse.X, corpse.Y, corpse.Z, 0 • set\_timer "depop", 300000, spawn • Depop true |
| event\_timer · 53>77 | e.timer == "corpses" → otherwise | GetWraith GetWraith • DepopCorpses DepopCorpses |
| event\_timer · 53>77>79 | e.timer == "corpses" → otherwise → corpse and corpse.valid | [L80 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/%23Rallos_Zek_.lua#L80) War, Wraith, Zek, judgement, consumes, asunder, begins, bodies |
| event\_timer · 53 | e.timer == "corpses" | set\_timer e.timer, math.random(15, 180) \* 1000 |

## Q03495

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/script_init.lua)

Source text matches [T03255](../../zones/potactics/t-potactics.md#t03255). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03488

**Stampede Controller** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Stampede_Controller.lua)

NPC candidates 214327

Source text matches [T03248](../../zones/potactics/t-potactics.md#t03248). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03489

**Tagrin Maldric** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/Tagrin_Maldric.lua)

NPC candidates 214054

Source text matches [T03249](../../zones/potactics/t-potactics.md#t03249). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03469

**Tallon Zek** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214026.lua)

NPC candidates 214026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 16 | e.joined | set\_timer "shadowstep", 20000 |
| event\_timer · 23>25 | e.timer == "shadowstep" → not NPC:IsEngaged() | stop\_timer e.timer |

## Q03470

**Vallon Zek** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214316.lua)

NPC candidates 214316

Source text matches [T03230](../../zones/potactics/t-potactics.md#t03230). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03471

**Vallon Zek** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214317.lua)

NPC candidates 214317

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_hp · 20>32 | e.hp\_event == 50 → i == rng | spawn2 Vallon\_Zek · 214317, 0, 0, x, y, 204.5, 64 |
| event\_hp · 20>34 | e.hp\_event == 50 → otherwise | spawn2 eq.ChooseRandom(214318, 214319), 0, 0, x, y, 204.5, 64 |
| event\_hp · 20 | e.hp\_event == 50 | [L40 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214317.lua#L40) figures, shadows, fades, shape, five • signal Vallon\_Zek · 214317, wave + 1 • depop |
| event\_combat · 46 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 49 | otherwise | stop\_timer "bounds" |
| event\_timer · 57 | e.timer == "depop" | depop |

## Q03472

**Vallon Zek** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214318.lua)

NPC candidates 214318

Source text matches [T03232](../../zones/potactics/t-potactics.md#t03232). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03473

**Vallon Zek** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/214319.lua)

NPC candidates 214319

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | SetEntityVariable "rallos\_copy", (NPC.X\>0 and NPC.Z\>150) and "1" or "0" |
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_combat · 9 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 12 | otherwise | stop\_timer "bounds" |
| event\_timer · 20 | e.timer == "depop" | depop |

## Q03490

**War Forge Assistant** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potactics/War_Forge_Assistant.lua)

NPC candidates 214058

Source text matches [T03250](../../zones/potactics/t-potactics.md#t03250). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


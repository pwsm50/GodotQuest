# Plane of Fire · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Essence of Fire](#q03129) · [Fennin](#q03130) · [script init](#q03132) · [SnareImmunity](#q03131)

## Q03129

**Essence of Fire** · say, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/Essence_of_Fire.lua)

NPC candidates 217454

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 26 | e.timer == "depop" | depop |
| event\_say · 34 | flags \>= FLAG\_LIMIT | depop |
| event\_say · 36>38 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → not player:HasItem(29147) and not player:HasItem(29165) | SummonCursorItem Globe of Dancing Flame #29147 |
| event\_say · 36>43 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## Q03130

**Fennin** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua)

**Inputs** · ^%d+$

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L130 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L130) Guardian, Doomfire, Frenzied, Army, Flames, Fennin, Norrathians, arrogance, scorched, trembles, brought, crashes · trade |
| file · - | — | [L131 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L131) Four, Doomfire, Fennin, Azobian, Javonn, Hebabbilys, Reaxnous, Chaos, commanders, invaders, soldiers, trembles, driving |
| file · - | — | [L132 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L132) Columns, Council, Fire, Doomfire, Fennin, Burn, Norrathian, commanders, onslaught, restraint, advances, ambition |
| file · - | — | [L133 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L133) Council, Fire, Burning, Lands, Fennin, Tyrant, Doomfire, Flame, Chaos, Face, Norrathians, deafening, ambition, spilling · request |
| file · - | — | [L135 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L135) Doomfire, Fennin, Norrathians, Carry, battlefield, withdraws, scorched, trembles, failure · request |
| file · - | — | [L136 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L136) Fennin, Tyrant, Fire, Burning, Lands, Frenzied, Doomfire, Norrathians, shockwaves, victorious, creatures, colossal, scorched |
| file · - | — | [L137 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L137) Doomfire, Across, Burning, Lands, Guardian, Tyrant's, assembling, returns, defend, fires, realm |
| file · - | — | [L138 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L138) Doomfire, Fennin, trembles, booms, voice |
| file · - | — | [L140 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L140) Norrathians, Doomfire, trespass, carried, answer, flames, hunger |
| file · - | — | [L141 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L141) Feel, Doomfire, understanding, arrogance, command, presume, beyond · trade |
| file · - | — | [L142 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L142) Every, vengeance, balance, deepens, servant, strike |
| file · - | — | [L143 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L143) Hear, Doomfire, Flame, Chaos, ambition, remains, answer, meets, fury |
| file · - | — | [L144 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L144) Norrathian, restraint, slaughter, brought, courage, servant · conflict |
| file · - | — | [L145 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L145) Norrathians, Face, Tyrant, Fire, Soon, Doomfire, dwindles, consume, courage, flames, holds |
| RP · - | — | [L172 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L172) variable |
| Log · - | — | CountKills CountKills |
| Log · 183 | client.valid and client.GM | [L183 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/Fennin.lua#L183) variable |
| Notice · 187 | not notices\[key\] or Now()-notices\[key\]\>=30 | Now Now • Log Log kind, text |
| Save · - | — | set\_data stateKey, table.concat({phase,attempt,remaining,clockAt,0, nextWarning,cooldownUntil,totalKills,table.concat(list,";")},"\|") |
| Save · - | — | Now Now |
| Load · 209>212 | f\[9\]~="" → not slot or slot~=#loaded+1 or id==0 | bad bad "Interrupted or invalid phase creation" |
| Load · 215>216 | p\>=1 and p\<=4 → #loaded~=#PLANS\[p\] | bad bad "Saved phase size differs from its spawn plan" |
| Load · 215>219 | p\>=1 and p\<=4 → row.typ~=PLANS\[p\]\[slot\].typ | bad bad "Saved phase NPC differs from its spawn plan" |
| Load · 215>222 | p\>=1 and p\<=4 → expected~=k | bad bad "Saved confirmed-kill count differs from phase progress" |
| Load · 223 | #loaded~=0 | bad bad "Inactive encounter retained phase actors" |
| Tag · - | — | SetEntityVariable "fennin\_attempt", tostring(attempt) |
| Tag · - | — | SetEntityVariable "fennin\_phase", tostring(phase) • SetEntityVariable "fennin\_slot", tostring(slot) |
| Tag · - | — | SetEntityVariable "fennin\_entity", tostring(row.entity) • SetEntityVariable "fennin\_counted", "0" |
| Guardian · - | — | Live Live npc |
| SetElites · 268 | not spawn or not spawn.valid | Notice Notice "elite-"..id, "ERROR", "Missing elite spawnpoint "..id |
| SetElites · 269>270 | enabled → not spawn:Enabled() | SetTimer 1 |
| Cleanup · - | — | SetElites SetElites false |
| Cleanup · - | — | NPCIDs NPCIDs |
| Cleanup · 280 | Live(npc) and (EVENT\_TYPES\[npc.NPCTypeID\] or (npc.NPCTypeID==ELITE\_TYPE and ELITE\_POINTS\[npc.SpawnPointID\])) | Depop |
| ApplyCooldown · - | — | Guardian Guardian |
| ApplyCooldown · 289 | not spawn | Notice Notice "guardian-point", "ERROR", "Guardian spawnpoint missing; recovery will retry." |
| ApplyCooldown · 290 | npc and Now()\<cooldownUntil | Depop |
| ApplyCooldown · - | — | Now Now |
| ApplyCooldown · - | — | SetTimer delay |
| ApplyCooldown · - | — | Now Now |
| ApplyCooldown · - | — | Notice Notice "cooldown", "RESET", string.format("Guardian spawnpoint enabled; %.1f hours of cooldown remain.",delay/3600000) |
| Ready · - | — | Cleanup Cleanup |
| Ready · - | — | Save Save true |
| Ready · 300 | announce | RP RP READY\_TEXT • Log Log "READY", "Guardian returned; a fresh encounter can begin." |
| GuildOneRepop · 303 | eq.get\_zone\_guild\_id()==1 and Live(npc) and npc.SpawnPointID==GUARDIAN\_SPAWN\_ID and phase~=0 | Ready Ready false • Log Log "QUAKE", "Native Guild 1 Guardian repop superseded old encounter state." |
| callback 309 · - | — | Now Now |
| callback 309 · - | — | Cleanup Cleanup • Save Save true • RP RP FAILURE\_TEXT • Log Log "FAIL", reason • ApplyCooldown ApplyCooldown |
| UpdateClock · - | — | Now Now |
| UpdateClock · - | — | Save Save false |
| UpdateClock · 318 | remaining==0 | Fail Fail "The original shared event clock expired." |
| Warnings · - | — | RP RP WARNING\_PREFIX..'"'..WARNING\_TEXT\[nextWarning\]..'"' |
| Warnings · - | — | Log Log "WARNING", string.format("%d-minute warning; %.1f minutes remain.",nextWarning\*45,remaining/60) |
| Warnings · - | — | Save Save true |
| EnsureInitialized · 332 | not initialized | Initialize Initialize |
| ArmSupervisor · - | — | set\_timer "watchdog", WATCHDOG\_MS, encounter |
| callback 334 · - | — | Save Save true • RP RP PHASE\_TEXT\[p\] |
| callback 334 · - | — | spawn2 data.typ, 0, 0, loc\[2\], loc\[1\], loc\[3\], loc\[4\]\*0.7 |
| callback 334 · 343 | not Live(npc) | Fail Fail "Failed to spawn phase "..p.." slot "..slot.." type "..data.typ |
| callback 334 · 344 | records\[slot\].entity==0 | Tag Tag npc, slot, records\[slot\] |
| callback 334 · 345 | not Tagged(npc,slot,records\[slot\]) | Fail Fail "Phase spawn returned an unverified/replaced NPC in slot "..slot |
| callback 334 · - | — | Save Save true |
| callback 334 · 349 | p==4 and not SetElites(true) | Fail Fail "Fennin's elite spawnpoints could not be armed." |
| callback 334 · - | — | Save Save true • Log Log "PHASE", "Stage created with "..#records.." individually tracked NPCs; shared clock was not extended." |
| callback 352 · 355 | phase\<4 | Log Log "COMPLETE", "Every phase NPC has a confirmed death; advancing." • StartStage StartStage phase+1 |
| PhaseSpawn · 358>360 | creatingSlot → Active() and row and row.typ==NPC.NPCTypeID and row.entity==0 | Tag Tag NPC, creatingSlot, row |
| PhaseSpawn · - | — | EnsureInitialized EnsureInitialized |
| PhaseSpawn · 364 | not Active() or not row or row.dead or not Tagged(NPC,slot,row) | Depop • Notice Notice "foreign-spawn-"..NPC.NPCTypeID, "WARN", "Removed an untracked, duplicate or replaced phase NPC." |
| ConfirmDeath · 370 | not Active() or not row or row.dead or not TaggedDeath(npc,slot,row) or npc:GetEntityVariable("fennin\_counted")=="1" | Notice Notice "foreign-death-"..npc.NPCTypeID, "WARN", "Ignored a stale, duplicate or untracked death." |
| ConfirmDeath · - | — | SetEntityVariable "fennin\_counted", "1" |
| ConfirmDeath · 375 | row.typ==FENNIN\_TYPE | Now Now |
| ConfirmDeath · - | — | Save Save true • Log Log "KILL", Name(npc).." confirmed killed; slot "..slot..", entity "..row.entity.."." • Name Name npc |
| PhaseDeath · - | — | EnsureInitialized EnsureInitialized |
| PhaseDeath · 382 | ConfirmDeath(NPC) | Advance Advance |
| FenninDeath · - | — | EnsureInitialized EnsureInitialized |
| FenninDeath · - | — | Cleanup Cleanup • Save Save true • ApplyCooldown ApplyCooldown • RP RP VICTORY\_TEXT • Log Log "SUCCESS", "Fennin confirmed killed; Guardian reuse remains 138 hours." |
| PhaseCombat · - | — | EnsureInitialized EnsureInitialized |
| PhaseCombat · 391 | row.typ==FENNIN\_TYPE | RP RP e.joined and "The inferno erupts as Fennin Ro meets your challenge. \\"Norrathians! You sought the power of a god. Now face the frenzy of Doomfire and the vengeance of its Tyrant!\\"" or "Fennin Ro stands amid the raging flames, his laughter rolling across the scorched battlefield. \\"Gather your courage, Norrathians! • Log Log e.joined and "ENGAGE" or "DISENGAGE", string.format("Fennin combat %s; the shared clock continues with %.1f minutes remaining.",e.joined and "began" or "ended",remaining/60) • Warnings Warnings |
| PhaseCombat · 397 | e.joined | Log Log "ENGAGE", Name(NPC).." engaged; army combat does not pause the event clock." • Name Name NPC |
| GuardianSpawn · - | — | EnsureInitialized EnsureInitialized |
| GuardianSpawn · 402>403 | phase==5 or phase==6 → Now()\<cooldownUntil | Depop • ApplyCooldown ApplyCooldown • Notice Notice "early-guardian", "WARN", "Guardian appeared before cooldown ended; original cooldown restored." |
| GuardianSpawn · 402>404 | phase==5 or phase==6 → otherwise | Ready Ready true |
| GuardianSpawn · 405 | Active() | Fail Fail "Guardian unexpectedly repopped during an active encounter." |
| GuardianCombat · - | — | EnsureInitialized EnsureInitialized |
| GuardianCombat · 409 | phase==0 and e.joined and NPC.SpawnPointID==GUARDIAN\_SPAWN\_ID | RP RP "The Guardian of Doomfire unleashes an echoing howl. Across the scorched battlefield, weapons clash and frenzied voices rise as the army of the Tyrant answers your challenge." • Log Log "ENGAGE", "Guardian engaged." |
| GuardianDeath · - | — | EnsureInitialized EnsureInitialized |
| GuardianDeath · 415 | NPC.SpawnPointID~=GUARDIAN\_SPAWN\_ID | Notice Notice "foreign-guardian", "WARN", "Ignored Guardian death outside the real event spawnpoint." |
| GuardianDeath · 416 | (phase==5 or phase==6) and Now()\>=cooldownUntil | Ready Ready false |
| GuardianDeath · 417 | phase~=0 | Notice Notice "guardian-death", "WARN", "Ignored Guardian death while an attempt/cooldown is already active." |
| GuardianDeath · 417>419 | phase~=0 → phase==5 or phase==6 | ApplyCooldown ApplyCooldown |
| GuardianDeath · - | — | Guardian Guardian |
| GuardianDeath · 422 | not spawn | Fail Fail "Guardian spawnpoint missing at attempt start.", true |
| GuardianDeath · - | — | Cleanup Cleanup • Now Now |
| GuardianDeath · - | — | StartStage StartStage 1 • ArmSupervisor ArmSupervisor |
| EliteSpawn · - | — | EnsureInitialized EnsureInitialized |
| EliteSpawn · 430 | Live(NPC) | SetEntityVariable "fennin\_elite\_attempt", tostring(attempt) |
| callback 432 · - | — | Load Load • Guardian Guardian |
| callback 432 · 435 | eq.get\_zone\_guild\_id()==1 and native | Ready Ready false • Log Log "QUAKE", "Native Guild 1 Guardian admitted a fresh encounter; old actors/state cleared." |
| callback 432 · 439>440 | saved and Active() → native | Fail Fail "Reload found a new Guardian during an unfinished attempt." |
| callback 432 · 439>441>443>443 | saved and Active() → otherwise → otherwise → not SetElites(true) | Fail Fail "Reload could not arm elite spawnpoints." |
| callback 432 · 439>441>443 | saved and Active() → otherwise → otherwise | SetElites SetElites false |
| callback 432 · 439>441 | saved and Active() → otherwise | UpdateClock UpdateClock |
| callback 432 · 446 | saved and (phase==5 or phase==6) | Cleanup Cleanup • ApplyCooldown ApplyCooldown |
| callback 432 · 447>448 | not saved → recovery and (recovery.phase==5 or recovery.phase==6) | Cleanup Cleanup • Save Save true • ApplyCooldown ApplyCooldown • Log Log "ERROR", why.."; restored the recorded terminal cooldown without granting another attempt." |
| callback 432 · 447>454 | not saved → recovery and recovery.phase\>=1 and recovery.phase\<=4 | Fail Fail why.."; interrupted active phase cannot be verified.", true |
| callback 432 · 447>457 | not saved → otherwise | NPCIDs NPCIDs |
| callback 432 · 447>457>462 | not saved → otherwise → orphan | Fail Fail "Untracked pre-recovery encounter found; clearing it before another attempt.", true |
| callback 432 · 447>457>463 | not saved → otherwise → otherwise | Cleanup Cleanup |
| callback 432 · 447>457>463>466 | not saved → otherwise → otherwise → why | Log Log "ERROR", why.."; preserving the native Guardian countdown." |
| callback 432 · 469 | otherwise | Cleanup Cleanup |
| callback 432 · - | — | Save Save true • Log Log "LOAD", "Encounter-owned supervision active every second; phase progress, shared clock and cooldowns persist." |
| Watchdog · - | — | EnsureInitialized EnsureInitialized • Guardian Guardian |
| Watchdog · 474 | Active() | Warnings Warnings • NPCIDs NPCIDs • Advance Advance |
| Watchdog · 474>477 | Active() → not spawn | Fail Fail "Guardian spawnpoint disappeared during the attempt." |
| Watchdog · 474>478 | Active() → native | Fail Fail "Guardian unexpectedly appeared during the attempt." |
| Watchdog · 474>480>480 | Active() → otherwise → not SetElites(true) | Fail Fail "An elite spawnpoint disappeared during Fennin's stage." |
| Watchdog · 474>480 | Active() → otherwise | SetElites SetElites false |
| Watchdog · 474>482>484 | Active() → not row.dead → not Live(npc) or not Tagged(npc,slot,row) | Now Now |
| Watchdog · 474>482>484>486 | Active() → not row.dead → not Live(npc) or not Tagged(npc,slot,row) → Now()-missingSince\[slot\]\>=MISSING\_GRACE | Fail Fail "Phase NPC slot "..slot.." type "..row.typ.." disappeared/replaced without a confirmed kill." |
| Watchdog · 474>491>493 | Active() → Live(npc) and EVENT\_TYPES\[npc.NPCTypeID\] → not row or row.dead or not Tagged(npc,slot,row) | Depop • Notice Notice "duplicate", "WARN", "Removed an untracked duplicate phase NPC." |
| Watchdog · 474>497 | Active() → not Live(controller) | Notice Notice "controller", "WARN", "Legacy invisible controller is absent; encounter-owned supervision continues." |
| Watchdog · 498 | phase==5 or phase==6 | Cleanup Cleanup |
| Watchdog · 498>500 | phase==5 or phase==6 → not spawn | Notice Notice "guardian-point", "ERROR", "Guardian spawnpoint missing; recovery will retry." |
| Watchdog · 498>501>502 | phase==5 or phase==6 → Now()\<cooldownUntil → native | Depop • ApplyCooldown ApplyCooldown • Notice Notice "early-guardian", "WARN", "Early Guardian suppressed without extending its cooldown." |
| Watchdog · 498>501>503 | phase==5 or phase==6 → Now()\<cooldownUntil → not spawn:Enabled() | ApplyCooldown ApplyCooldown |
| Watchdog · 498>504 | phase==5 or phase==6 → native | Ready Ready true |
| Watchdog · 498>505 | phase==5 or phase==6 → not cooldownReleased | ApplyCooldown ApplyCooldown |
| Watchdog · 498>506 | phase==5 or phase==6 → otherwise | Notice Notice "guardian-wait", "WARN", "Cooldown expired; waiting for native Guardian spawn/quake policy." |
| Watchdog · 507 | native and not ownState | Save Save true |
| LegacySignal · - | — | Notice Notice "legacy-signal-"..e.signal, "WARN", "Ignored obsolete controller signal; confirmed kills and encounter supervision own progress." |
| LegacyTimer · - | — | stop\_timer e.timer • Notice Notice "legacy-timer-"..e.timer, "WARN", "Stopped obsolete controller timer; encounter-owned deadline remains in control." |
| callback 512 · 514 | not ok | Log Log "ERROR", "Lua callback failed: "..tostring(err) • ArmSupervisor ArmSupervisor |
| callback 516 · 514>517 | not ok → Active() | Fail Fail "Lua callback error; recovering the Guardian spawnpoint." |
| callback 516 · 514>518 | not ok → phase==5 or phase==6 | Cleanup Cleanup • Save Save true • ApplyCooldown ApplyCooldown |
| callback 512 · 514>520 | not ok → not recovered | Log Log "ERROR", "Recovery also failed: "..tostring(why) |
| event\_timer · 526 | e.timer=="initialize" | stop\_timer e.timer • Initialize Initialize |
| event\_timer · 527 | e.timer=="watchdog" | Watchdog Watchdog |
| reg · - | — | register\_npc\_event "Fennin" event typ Safe(callback) • Safe Safe callback |
| event\_encounter\_load · - | — | reg reg Event.spawn, GUARDIAN\_TYPE, GuardianSpawn • reg reg Event.combat, GUARDIAN\_TYPE, GuardianCombat • reg reg Event.death\_complete, GUARDIAN\_TYPE, GuardianDeath |
| event\_encounter\_load · - | — | reg reg Event.spawn, t, PhaseSpawn • reg reg Event.combat, t, PhaseCombat |
| event\_encounter\_load · - | — | reg reg Event.death\_complete, t, t==FENNIN\_TYPE and FenninDeath or PhaseDeath |
| event\_encounter\_load · - | — | reg reg Event.spawn, ELITE\_TYPE, EliteSpawn |
| event\_encounter\_load · - | — | reg reg Event.signal, CONTROLLER\_TYPE, LegacySignal • reg reg Event.timer, CONTROLLER\_TYPE, LegacyTimer |
| event\_encounter\_load · - | — | set\_timer "initialize", 1000, encounter • ArmSupervisor ArmSupervisor |
| file · - | — | Safe Safe encounterTimer |

## Q03132

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/script_init.lua)

Source text matches [T02894](../../zones/pofire/t-pofire.md#t02894). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03131

**SnareImmunity** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/pofire/encounters/SnareImmunity.lua)

Source text matches [T02893](../../zones/pofire/t-pofire.md#t02893). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


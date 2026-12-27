# The Crypt of Decay · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A fly swarm](#q00647) · [A maddening howl](#q00648) · [A musty smell](#q00649) · [A Planar Projection](#q00646) · [A sense of fear](#q00650) · [a swarming fly](#q00658) · [Abroan Drian](#q00636) · [An overwhelming](#q00651) · [Avhi Escron](#q00637) · [Bertox](#q00659) · [Bishop Toluwon](#q00638) · [Breddan Rutyl](#q00639) · [Carprin Deatharn](#q00640) · [Carprin Deatharn](#q00645) · [Chanting echoes](#q00652) · [Evil emanates](#q00653) · [Fran Prisoal](#q00641) · [High Priest Ultor Szanvon](#q00642) · [Paffa](#q00660) · [player](#q00661) · [Raex Pwodill](#q00643) · [Reanimated Reaver](#q00654) · [script init](#q00662) · [Tarkil Adan](#q00655) · [The remains](#q00656) · [Vindor Mawnil](#q00644) · [You hear](#q00657)

## Q00647

**A fly swarm** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_fly_swarm.lua)

NPC candidates 200134

Source text matches [T00516](../../zones/codecay/t-codecay.md#t00516). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00648

**A maddening howl** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_maddening_howl.lua)

NPC candidates 200029

Source text matches [T00517](../../zones/codecay/t-codecay.md#t00517). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00649

**A musty smell** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_musty_smell.lua)

NPC candidates 200216

Source text matches [T00518](../../zones/codecay/t-codecay.md#t00518). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00646

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_say · 27>29>34 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → fuirstel == 3 | [L35 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_Planar_Projection.lua#L35) Milyk, Fuirstel's, Bertoxxulous, Plane, Tranquility, opportunity, thoughts, brother, forever, enter · directions, gratitude • [L37 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_Planar_Projection.lua#L37) character, received, flag • set\_global "fuirstel", "4", 5, "F" |
| event\_say · 27>29>34>40 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → fuirstel == 3 → qglobals.cl\_bertox | delete\_global "cl\_bertox" |
| event\_say · 27>29>44 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → not qglobals.cl\_bertox and fuirstel \< 3 | [L45 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_Planar_Projection.lua#L45) Planar, Projection, Bertoxxulous, existence, flicker, joyous, seems, slain • [L46 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_Planar_Projection.lua#L46) checklist, received, flag • set\_global "cl\_bertox", "1", 5, "F" |

## Q00650

**A sense of fear** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/A_sense_of_fear.lua)

NPC candidates 200219

Source text matches [T00519](../../zones/codecay/t-codecay.md#t00519). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00658

**a swarming fly** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/a_swarming_fly.lua)

NPC candidates 200254

Source text matches [T00527](../../zones/codecay/t-codecay.md#t00527). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00636

**Abroan Drian** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Abroan_Drian.lua)

NPC candidates 200222

Source text matches [T00505](../../zones/codecay/t-codecay.md#t00505). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00651

**An overwhelming** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/An_overwhelming.lua)

NPC candidates 200078

Source text matches [T00520](../../zones/codecay/t-codecay.md#t00520). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00637

**Avhi Escron** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Avhi_Escron.lua)

NPC candidates 200225

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnReavers · - | — | spawn2 Reanimated\_Reaver · 200259, 0, 0, coords\[1\], coords\[2\], -60, 128 |
| SpawnReavers · 12 | not noEmote | [L13 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Avhi_Escron.lua#L13) Maniacal, reanimated, laughter, ancient, freshly, reavers |
| event\_hate\_list · 18 | not e.joined and NPC.HP \> 0 | SpawnReavers SpawnReavers NPC |
| event\_spawn · - | — | set\_timer "depop", 11700000 |
| event\_spawn · - | — | SpawnReavers SpawnReavers NPC, true |
| event\_timer · - | — | depop |
| event\_combat · 35 | otherwise | depop\_all 200259 |
| event\_death\_complete · - | — | [L42 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Avhi_Escron.lua#L42) Betrayer, desecrator, menacing, saying, storms, fools |
| event\_death\_complete · - | — | unique\_spawn #Bishop\_Toluwon · 200228, 0, 0, 258, 84, -70, 0 |

## Q00659

**Bertox** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua)

**Inputs** · ^%d+$ / \[^01\] \| \[^01\]

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L29 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L29) thunders, bestial, squeak |
| file · - | — | [L30 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L30) thunders, bestial, squeak |
| file · - | — | [L31 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L31) flashes, vision, dark |
| file · - | — | [L32 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L32) buzzing, faint, heard |
| file · - | — | [L33 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L33) wailing, echoes |
| file · - | — | [L34 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L34) Chittering, heard |
| file · - | — | [L35 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L35) Chittering, heard |
| file · - | — | [L36 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L36) whispering, maddened, heard |
| file · - | — | [L70 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L70) Crazed, Violators, Lxanvom, Deeper, chanting, creature, laughter, standing, begins · trade |
| file · - | — | [L71 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L71) Suddenly, throughout, thunderous, footsteps, shuffling, carrying · conflict |
| file · - | — | [L72 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L72) Dark, Time, whisper, coming, little, saying, voices |
| file · - | — | [L73 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L73) Harsh, Bertoxxulous, continues, laughter, powerful, summoned, minions |
| file · - | — | [L74 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L74) Kings, Lxanvom, Meedo, Adan, Qezzin, Pzo, Bhaly, Four, Bertoxxulous, incantation, throughout, unsettling, corrupted, summoners |
| file · - | — | [L75 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L75) Defilers, creature, decaying, faceless, handsome, sinister · conflict |
| file · - | — | [L76 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L76) Bringer, Plagues, Lord, Disease, Decay, Bertoxxulous, Suddenly, Torch, Lxanvom, Freedom, magnificent, shattering, defeated, whisper · gratitude |
| RP · - | — | [L110 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L110) variable |
| Log · - | — | KingKills KingKills |
| Log · 116 | client.valid and client.GM | [L116 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Bertox.lua#L116) variable |
| Notice · 120 | not notices\[key\] or Now()-notices\[key\]\>=30 | Now Now • Log Log kind, message |
| Save · - | — | set\_data stateKey, table.concat({phase,attempt,trashKills,preparationUntil,expiresUntil,cooldownUntil, warned and 1 or 0,Bits(spawned),Bits(killed)},"\|") |
| Save · - | — | Bits Bits spawned • Bits Bits killed |
| Load · 132 | #fields~=9 | Log Log "ERROR", "Invalid saved state; refusing to adopt unverified progress." |
| Tag · - | — | SetEntityVariable "bertox\_attempt", tostring(attempt) |
| Tag · - | — | SetEntityVariable "bertox\_entity", tostring(npc.ID) |
| Tag · - | — | SetEntityVariable "bertox\_counted", "0" |
| FindType · - | — | Live Live npc |
| StopTrash · 164 | otherwise | Notice Notice "trash-"..id, "ERROR", "Missing event trash spawnpoint "..id |
| Cleanup · - | — | StopTrash StopTrash |
| Cleanup · 171 | Live(npc) and (KING\_TYPES\[npc.NPCTypeID\] or npc.NPCTypeID==SUMMONER\_TYPE or npc.NPCTypeID==BERTOX\_TYPE) | Depop |
| ApplyCooldown · 179 | not spawn or not spawn.valid | Notice Notice "spectre", "ERROR", "Spectre spawnpoint missing; recovery will retry." |
| ApplyCooldown · 180 | Live(npc) and Now()\<cooldownUntil | Depop |
| ApplyCooldown · - | — | Now Now |
| ApplyCooldown · - | — | SetTimer remaining |
| ApplyCooldown · - | — | Log Log "RESET", string.format("Spectre spawnpoint enabled; remaining cooldown %.1f minutes.",remaining/60000) |
| CancelActions · - | — | stop\_timer name, encounter |
| ArmDeadlines · 191 | phase==1 | set\_timer "prepare", math.max(1,(preparationUntil-Now())\*1000), encounter • Now Now |
| ArmDeadlines · - | — | set\_timer "expire", math.max(1,(expiresUntil-Now())\*1000), encounter • Now Now |
| ArmDeadlines · 193 | not warned | set\_timer "warning", math.max(1,(expiresUntil-WARNING\_SECONDS-Now())\*1000), encounter • Now Now |
| RestoreSupervision · - | — | set\_timer "watchdog", WATCHDOG\_MS, encounter |
| RestoreSupervision · 197 | otherwise | set\_timer "initialize", 1000, encounter • ArmDeadlines ArmDeadlines |
| callback 199 · - | — | Now Now |
| callback 199 · - | — | CancelActions CancelActions • Save Save |
| callback 199 · - | — | Log Log "FAIL", reason • RP RP RP\_TEXT.failure |
| callback 199 · - | — | Cleanup Cleanup • ApplyCooldown ApplyCooldown • Save Save |
| Expired · 207 | Active() and Now()\>=expiresUntil | Fail Fail "The overall event deadline expired." |
| WarnExpiry · 211 | Active() and not warned and Now()\>=expiresUntil-WARNING\_SECONDS | Save Save • RP RP RP\_TEXT.warning • Log Log "WARN", string.format("%.1f minutes remain before the overall event deadline.",WARNING\_SECONDS/60) |
| SetReady · - | — | CancelActions CancelActions • Save Save |
| SetReady · - | — | RP RP "The dark ritual falls silent. The depths of Lxanvom await those who would challenge the Lord of Plagues once more." |
| SetReady · - | — | Log Log "READY", "Spectre recovery completed; a new attempt can begin." |
| GuildOneRepop · - | — | Log Log "RESET", "Native Guild 1 Spectre repop supersedes the previous attempt/cooldown." |
| GuildOneRepop · - | — | Cleanup Cleanup |
| GuildOneRepop · - | — | SetReady SetReady |
| ConfigureTrash · 233 | not spawn or not spawn.valid | Fail Fail "Missing event trash spawnpoint "..id |
| ConfigureTrash · 237>238 | Live(npc) → not Tagged(npc) | Tag Tag npc |
| ConfigureTrash · 239 | firstWave or not spawn:Enabled() | SetTimer 1 |
| SpawnKing · 247 | FindType(t) | Fail Fail "Untracked or duplicate Adan already present: "..t |
| SpawnKing · - | — | Save Save |
| SpawnKing · - | — | spawn2 t, 0, 0, data\[2\], data\[3\], data\[4\], data\[5\] |
| SpawnKing · 252 | not Live(npc) | Fail Fail "Failed to spawn Adan type "..t |
| SpawnKing · - | — | Tag Tag npc |
| SpawnKing · - | — | Log Log "SPAWN", Name(npc).." summoned; type "..t..", entity "..npc.ID.."." • Name Name npc |
| callback 260 · 262 | phase==2 and AllKilled(FIRST\_KEYS) | Save Save • RP RP RP\_TEXT.final • Log Log "PHASE", "All eight distinct Adans confirmed killed; summoning the final four." |
| callback 260 · 265 | phase==3 and AllKilled(FIRST\_KEYS) and AllKilled(FINAL\_KEYS) | Save Save • RP RP RP\_TEXT.bertox • spawn2 #Bertoxxulous · BERTOX\_TYPE, 58, 0, 0, 280, -243, 0 • Tag Tag npc • Log Log "PHASE", "All twelve distinct kings killed; Bertoxxulous summoned." |
| callback 260 · 265>271 | phase==3 and AllKilled(FIRST\_KEYS) and AllKilled(FINAL\_KEYS) → not Live(npc) | Fail Fail "Bertoxxulous failed to spawn." |
| callback 275 · 277 | Now()\<preparationUntil | ArmDeadlines ArmDeadlines |
| callback 275 · - | — | Save Save • stop\_timer "prepare", encounter |
| callback 275 · - | — | RP RP RP\_TEXT.waves • Log Log "PHASE", string.format("Event trash enabled at 32 spawnpoints; recurring respawns every %d seconds.",TRASH\_RESPAWN\_SECONDS) |
| SpectreDeathComplete · 283 | NPC.SpawnPointID~=SPECTRE\_SPAWNID | Notice Notice "foreign-spectre", "WARN", "Ignored Spectre death outside the event trigger spawnpoint." |
| SpectreDeathComplete · - | — | RestoreSupervision RestoreSupervision |
| SpectreDeathComplete · 284 | not initialized | Initialize Initialize |
| SpectreDeathComplete · 285 | (phase==5 or phase==6) and Now()\>=cooldownUntil | SetReady SetReady |
| SpectreDeathComplete · 286 | phase~=0 | Notice Notice "spectre-death", "WARN", "Ignored Spectre death while this attempt/cooldown is still active." |
| SpectreDeathComplete · 286>286 | phase~=0 → phase==5 or phase==6 | ApplyCooldown ApplyCooldown |
| SpectreDeathComplete · - | — | SetEntityVariable "bertox\_start\_credited", "1" |
| SpectreDeathComplete · - | — | Now Now • Now Now |
| SpectreDeathComplete · - | — | CancelActions CancelActions • Save Save • Cleanup Cleanup |
| SpectreDeathComplete · 293 | not trigger or not trigger.valid | Fail Fail "Spectre spawnpoint missing at attempt start." |
| SpectreDeathComplete · - | — | RP RP RP\_TEXT.prepare • Log Log "START", string.format("Spectre killed by %s; preparation %d seconds, overall deadline %.1f minutes.",Name(e.killer),PREPARATION\_SECONDS,EVENT\_SECONDS/60) • Name Name e.killer |
| SpectreDeathComplete · - | — | spawn2 Summoner\_of\_Bertoxxulous · SUMMONER\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| SpectreDeathComplete · 298 | not Live(npc) | Fail Fail "A summoner failed to spawn." |
| SpectreDeathComplete · - | — | Tag Tag npc |
| SpectreDeathComplete · - | — | ArmDeadlines ArmDeadlines • Save Save |
| SpectreSpawnEvent · - | — | RestoreSupervision RestoreSupervision |
| SpectreSpawnEvent · 305 | NPC.SpawnPointID~=SPECTRE\_SPAWNID | Depop • Notice Notice "foreign-spectre", "WARN", "Removed a Spectre outside the event trigger spawnpoint." |
| SpectreSpawnEvent · 307 | Active() | Depop |
| SpectreSpawnEvent · 308>309 | phase==5 or phase==6 → otherwise | Depop • ApplyCooldown ApplyCooldown • SetReady SetReady |
| SummonerSpawnEvent · - | — | RestoreSupervision RestoreSupervision |
| SummonerSpawnEvent · 314 | not Active() or Summoners()\>=#SUMMONER\_LOCS | Depop • Notice Notice "extra-summoner", "WARN", "Removed an unexpected or duplicate summoner." |
| SummonerSpawnEvent · - | — | Tag Tag NPC |
| BossSpawnEvent · - | — | RestoreSupervision RestoreSupervision |
| BossSpawnEvent · 319 | not Active() or not spawned\[t\] or killed\[t\] or (not creating\[t\] and not Tagged(NPC)) or (expected\[t\] and expected\[t\]~=NPC.ID) | Depop • Notice Notice "unexpected-"..t, "WARN", "Removed an unexpected/duplicate phase NPC "..t |
| BossSpawnEvent · - | — | Tag Tag NPC |
| TrashSpawnEvent · - | — | RestoreSupervision RestoreSupervision |
| TrashSpawnEvent · 328 | phase\>=2 and phase\<=4 | Tag Tag NPC |
| TrashSpawnEvent · 330>331 | otherwise → otherwise | Depop |
| TrashDeathComplete · 336 | not MANAGED\_SPAWNS\[NPC.SpawnPointID\] or not Tagged(NPC) | Notice Notice "foreign-trash", "WARN", "Ignored trash not owned by the current attempt/spawnpoints." |
| TrashDeathComplete · - | — | SetEntityVariable "bertox\_counted", "1" • Save Save |
| TrashDeathComplete · - | — | Log Log "KILL", Name(NPC).." credited as trash kill "..trashKills.."." • Name Name NPC |
| TrashDeathComplete · 340 | phase==2 and trashKills\<=96 and BOSS\_TABLE\[trashKills\] | SpawnKing SpawnKing trashKills |
| TrashDeathComplete · 340>342 | phase==2 and trashKills\<=96 and BOSS\_TABLE\[trashKills\] → npc and Live(npc) | RP RP string.format("An unsettling feeling of fear passes through you as the summoners cry, 'We call to you, corrupted King of Lxanvom, %s! Your master has need of you!' %s through the crypt as a foul fiend of Bertoxxulous is summoned forth.",Name(npc),data\[6\]) • Name Name npc |
| ConfirmBossDeath · 347 | not spawned\[t\] or killed\[t\] or not Tagged(npc) or npc:GetEntityVariable("bertox\_entity")~=tostring(expected\[t\]) | Notice Notice "foreign-death-"..t, "WARN", "Ignored duplicate, stale, or untracked boss death "..t |
| ConfirmBossDeath · - | — | Save Save |
| TriggerBossDeathComplete · - | — | RP RP string.format("The corrupted king, %s, falls. His dying cry echoes through the depths of Lxanvom.",Name(NPC)) • Name Name NPC |
| TriggerBossDeathComplete · - | — | Log Log "KILL", Name(NPC).." confirmed killed once for this attempt." • Name Name NPC • Advance Advance |
| BertoxDeathComplete · - | — | Now Now |
| BertoxDeathComplete · - | — | CancelActions CancelActions • Save Save • Cleanup Cleanup • ApplyCooldown ApplyCooldown • Save Save |
| BertoxDeathComplete · - | — | RP RP RP\_TEXT.victory • Log Log "SUCCESS", string.format("Bertoxxulous confirmed killed; Spectre cooldown %.1f hours.",SUCCESS\_RESPAWN\_TIME/3600000) |
| BossCombat · 366 | e.joined | RP RP Name(NPC).." rises to meet your challenge! The depths of Lxanvom ring with the clash of battle." • Name Name NPC • Log Log "ENGAGE", Name(NPC).." engaged." • Name Name NPC |
| BossCombat · 367 | otherwise | RP RP Name(NPC).." stands amid the decay, awaiting those who would challenge the Lord of Plagues." • Name Name NPC • Log Log "DISENGAGE", Name(NPC).." lost all aggro; the overall deadline continues." • Name Name NPC |
| ControllerSignal · - | — | Notice Notice "legacy-signal-"..e.signal, "WARN", "Ignored obsolete controller signal "..e.signal.."; encounter state owns progression." |
| ControllerTimer · - | — | stop\_timer e.timer • Notice Notice "legacy-timer-"..e.timer, "WARN", "Ignored obsolete controller timer "..e.timer.."; encounter timers own deadlines." |
| ControllerSpawnEvent · - | — | RestoreSupervision RestoreSupervision |
| TrashCombat · 375 | e.joined | stop\_timer "end\_loiter" |
| TrashCombat · 378 | math.random(1, 5) == 1 | set\_timer "end\_loiter", math.random(1, 300)\*1000 |
| TrashTimer · 385 | e.timer == "end\_loiter" | stop\_timer e.timer |
| callback 400 · - | — | Load Load |
| callback 400 · - | — | FindType FindType SPECTRE\_TYPE |
| callback 400 · 406>415 | not saved → oldActive and not nativeGuildOne | Fail Fail "Untracked old active encounter found; clearing it before a fresh attempt.", true |
| callback 400 · 406>416>417 | not saved → otherwise → orphan | Log Log "WARN", "Removed old Adans; preserving the unknown pre-existing Spectre cooldown rather than replacing it with a short retry." |
| callback 400 · 406>416 | not saved → otherwise | Cleanup Cleanup |
| callback 400 · 420>421>422 | Active() → not Expired() → Summoners()~=#SUMMONER\_LOCS | Fail Fail "Reload found missing or untracked summoners; the old attempt cannot be verified." |
| callback 400 · 420>421>423>425 | Active() → not Expired() → otherwise → spawned\[t\] and not killed\[t\] | FindType FindType t |
| callback 400 · 420>421>423>425>427 | Active() → not Expired() → otherwise → spawned\[t\] and not killed\[t\] → not npc or not Tagged(npc) | Fail Fail "Reload found a missing/untracked phase NPC "..t |
| callback 400 · 420>421>423>431 | Active() → not Expired() → otherwise → otherwise | ConfigureTrash ConfigureTrash false • StopTrash StopTrash |
| callback 400 · 420>421>423>432 | Active() → not Expired() → otherwise → Active() | Advance Advance • ArmDeadlines ArmDeadlines |
| callback 400 · 435 | otherwise | Cleanup Cleanup • ApplyCooldown ApplyCooldown • Cleanup Cleanup |
| callback 400 · - | — | Save Save • Log Log "LOAD", "Persistent progress restored; encounter supervision every five seconds; red RP and GM-only diagnostics active." |
| Watchdog · 440 | Active() | WarnExpiry WarnExpiry • Advance Advance |
| Watchdog · 440>443 | Active() → phase==1 | StopTrash StopTrash |
| Watchdog · 440>443>444 | Active() → phase==1 → Now()\>=preparationUntil | BeginWaves BeginWaves |
| Watchdog · 440>450 | Active() → Summoners()~=#SUMMONER\_LOCS | Now Now |
| Watchdog · 440>450>452 | Active() → Summoners()~=#SUMMONER\_LOCS → Now()-missingSince.summoners\>=MISSING\_GRACE | Fail Fail "Summoners disappeared without completing the attempt." |
| Watchdog · 440>455 | Active() → spawned\[t\] and not killed\[t\] | FindType FindType t |
| Watchdog · 440>455>457 | Active() → spawned\[t\] and not killed\[t\] → not npc or not Tagged(npc) or npc.ID~=expected\[t\] | Now Now |
| Watchdog · 440>455>457>459 | Active() → spawned\[t\] and not killed\[t\] → not npc or not Tagged(npc) or npc.ID~=expected\[t\] → Now()-missingSince\[t\]\>=MISSING\_GRACE | Fail Fail "Phase NPC "..t.." disappeared/replaced without a confirmed kill." |
| Watchdog · 464 | phase==5 or phase==6 | Cleanup Cleanup |
| Watchdog · 464>467 | phase==5 or phase==6 → not spawn or not spawn.valid | Notice Notice "spectre", "ERROR", "Missing Spectre spawnpoint; recovery remains pending." |
| Watchdog · 464>468 | phase==5 or phase==6 → not spawn:Enabled() | ApplyCooldown ApplyCooldown |
| Watchdog · 464>470>471 | phase==5 or phase==6 → Now()\<cooldownUntil → Live(npc) | Depop • SetTimer math.max(1,(cooldownUntil-Now())\*1000) • Now Now • Notice Notice "early-spectre", "WARN", "Spectre appeared early; original cooldown restored." |
| Watchdog · 464>472>473>473 | phase==5 or phase==6 → otherwise → not cooldownReleased → not spawn:NPCPointerValid() | SetTimer 1 |
| Watchdog · 464>472>474 | phase==5 or phase==6 → otherwise → otherwise | SetReady SetReady • Notice Notice "spectre-pending", "WARN", "Cooldown elapsed; waiting for the Spectre to spawn. Server policy/spawn conditions may still block it." |
| Watchdog · 476 | otherwise | Cleanup Cleanup |
| event\_timer · 479 | e.timer=="initialize" | stop\_timer e.timer • Initialize Initialize |
| event\_timer · 480 | e.timer=="watchdog" | Watchdog Watchdog |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 483 | e.timer=="expire" | BeginWaves BeginWaves • WarnExpiry WarnExpiry • Expired Expired |
| callback 486 · 488 | not ok | Log Log "ERROR", "Lua callback failed: "..tostring(err) |
| callback 486 · 488>491 | not ok → not recovered | Log Log "ERROR", "Recovery also failed: "..tostring(why) |
| callback 486 · 488>492 | not ok → not initialized | set\_timer "initialize", 5000, encounter |
| reg · - | — | register\_npc\_event "Bertox" event t SafeHandler(callback) • SafeHandler SafeHandler callback |
| event\_encounter\_load · - | — | reg reg Event.death\_complete, SPECTRE\_TYPE, SpectreDeathComplete • reg reg Event.spawn, SPECTRE\_TYPE, SpectreSpawnEvent |
| event\_encounter\_load · - | — | reg reg Event.timer, CONTROLLER\_TYPE, ControllerTimer • reg reg Event.signal, CONTROLLER\_TYPE, ControllerSignal • reg reg Event.spawn, CONTROLLER\_TYPE, ControllerSpawnEvent |
| event\_encounter\_load · - | — | reg reg Event.spawn, SUMMONER\_TYPE, SummonerSpawnEvent |
| event\_encounter\_load · - | — | reg reg Event.spawn, t, TrashSpawnEvent • reg reg Event.death\_complete, t, TrashDeathComplete |
| event\_encounter\_load · - | — | reg reg Event.combat, t, TrashCombat • reg reg Event.timer, t, TrashTimer • reg reg Event.waypoint\_arrive, t, TrashWaypointArrive |
| event\_encounter\_load · - | — | reg reg Event.spawn, t, BossSpawnEvent • reg reg Event.death\_complete, t, TriggerBossDeathComplete • reg reg Event.combat, t, BossCombat |
| event\_encounter\_load · - | — | reg reg Event.spawn, BERTOX\_TYPE, BossSpawnEvent • reg reg Event.death\_complete, BERTOX\_TYPE, BertoxDeathComplete • reg reg Event.combat, BERTOX\_TYPE, BossCombat |
| event\_encounter\_load · - | — | set\_timer "initialize", 1000, encounter • set\_timer "watchdog", WATCHDOG\_MS, encounter |
| file · - | — | SafeHandler SafeHandler encounterTimer |

## Q00638

**Bishop Toluwon** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Bishop_Toluwon.lua)

NPC candidates 200228

Source text matches [T00507](../../zones/codecay/t-codecay.md#t00507). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00639

**Breddan Rutyl** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Breddan_Rutyl.lua)

NPC candidates 200229

Source text matches [T00508](../../zones/codecay/t-codecay.md#t00508). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00640

**Carprin Deatharn** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Carprin_Deatharn.lua)

NPC candidates 200007

Source text matches [T00509](../../zones/codecay/t-codecay.md#t00509). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00645

**Carprin Deatharn** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23_Carprin_Deatharn.lua)

NPC candidates 200007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | unique\_spawn #Breddan\_Rutyl · 200229, 0, 0, 382, -127, -62, 192 • unique\_spawn #Fran\_Prisoal · 200230, 0, 0, 364, -108, -62, 192 • unique\_spawn #Abroan\_Drian · 200222, 0, 0, 384, -94, -62, 192 • set\_timer "drophate", 1000 |
| event\_combat · 2>7 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 | [L8 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23_Carprin_Deatharn.lua#L8) Doremai, Peyunai, Rezgra, Yru, Zainweedi, Suddenly, Bertoxxulous, surrounding, shimmering, surrounds, channels, eternity |
| event\_combat · 2>7>9 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 → mob1.valid | AddToHateList player, 1 |
| event\_combat · 2>7>10 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 → mob2.valid | AddToHateList player, 1 |
| event\_combat · 2>7>11 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 → mob3.valid | AddToHateList player, 1 |
| event\_combat · 13 | otherwise | stop\_timer "drophate" |
| event\_combat · 13>21 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## Q00652

**Chanting echoes** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/Chanting_echoes.lua)

NPC candidates 200220

Source text matches [T00521](../../zones/codecay/t-codecay.md#t00521). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00653

**Evil emanates** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/Evil_emanates.lua)

NPC candidates 200054

Source text matches [T00522](../../zones/codecay/t-codecay.md#t00522). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00641

**Fran Prisoal** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Fran_Prisoal.lua)

NPC candidates 200230

Source text matches [T00510](../../zones/codecay/t-codecay.md#t00510). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00642

**High Priest Ultor Szanvon** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23High_Priest_Ultor_Szanvon.lua)

NPC candidates 200245

Source text matches [T00511](../../zones/codecay/t-codecay.md#t00511). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00660

**Paffa** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/encounters/Paffa.lua)

NPC candidates 200218, 200020, 200252

Source text matches [T00529](../../zones/codecay/t-codecay.md#t00529). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00661

**player** · dialogue, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 6>9 | id == 7 → qglobals.bertox\_key or InternalAccess.CanRaidWill(NPC, "crypt") | MovePC 200, 0, -16, -290, 128\*2 |
| event\_click\_door · 6>21 | id == 7 → otherwise | [L22 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/player.lua#L22) Seek, Tarkil, Adan, Carprin, Deatharn, defeating, required, crypt, enter, lower · directions |

## Q00643

**Raex Pwodill** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Raex_Pwodill.lua)

NPC candidates 200258

Source text matches [T00512](../../zones/codecay/t-codecay.md#t00512). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00654

**Reanimated Reaver** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/Reanimated_Reaver.lua)

NPC candidates 200259

Source text matches [T00523](../../zones/codecay/t-codecay.md#t00523). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00662

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/script_init.lua)

Source text matches [T00531](../../zones/codecay/t-codecay.md#t00531). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00655

**Tarkil Adan** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/Tarkil_Adan.lua)

NPC candidates 200267

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_say · 65>67>69 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.bertox\_key and keys \< MAX\_KEYS | [L71 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/Tarkil_Adan.lua#L71) Tarkil, Adan, Lxanvom, whimpering, creature, entrance, fragment, tortured · directions • [L73 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/Tarkil_Adan.lua#L73) character, received, flag • set\_global "bertox\_key", "1", 5, "F" |

## Q00656

**The remains** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/The_remains.lua)

NPC candidates 200027

Source text matches [T00525](../../zones/codecay/t-codecay.md#t00525). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00644

**Vindor Mawnil** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/%23Vindor_Mawnil.lua)

NPC candidates 200261

Source text matches [T00513](../../zones/codecay/t-codecay.md#t00513). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00657

**You hear** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/codecay/You_hear.lua)

NPC candidates 200217

Source text matches [T00526](../../zones/codecay/t-codecay.md#t00526). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


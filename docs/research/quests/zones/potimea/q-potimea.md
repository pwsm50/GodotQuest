# Plane of Time · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#q03496) · [player](#q03497)

## Q03496

**** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua)

NPC candidates 219053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 58 | e.signal == 1 | Unpacket Unpacket e.data, true |
| event\_signal · 58>62>63 | e.signal == 1 → raidID and instanceID → activeInstanceID == instanceID and activePhase \> 0 | SignalTimeB SignalTimeB 2 |
| event\_signal · 58>62 | e.signal == 1 → raidID and instanceID | stop\_timer "start\_retry" • SignalTimeB SignalTimeB 2 • stop\_timer "unblock" • event\_signal event\_signal e |
| event\_signal · 89 | e.signal == 2 | set\_timer "cooldown", 120000 • SignalTimeB SignalTimeB 2 |
| event\_signal · 96 | e.signal == 3 | Unpacket Unpacket e.data, true |
| event\_signal · 96>114 | e.signal == 3 → activePhase == -1 | [L115 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L115) recharging, brighter, somewhat, appears, portal |
| event\_signal · 96>119 | e.signal == 3 → helper and (activePhase \< 1 or (activePhase == 6 and quarmState == 5)) | [L120 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L120) timeline, someone, active, allows, assist |
| event\_signal · 96>124 | e.signal == 3 → activeRaidID == 0 and activeInstanceID == 0 and activePhase == 0 | SignalTimeB SignalTimeB 1, pendingStartData • set\_timer "start\_retry", 5000 • set\_timer "unblock", 60000 |
| event\_signal · 96>133>140 | e.signal == 3 → instanceID \> 0 and activeInstanceID ~= instanceID → instanceGuildID == currentGuildID | event\_signal event\_signal e |
| event\_signal · 96>133>149 | e.signal == 3 → instanceID \> 0 and activeInstanceID ~= instanceID → instanceTimers | Unpacket Unpacket instanceTimers, true, true |
| event\_signal · 96>133>166 | e.signal == 3 → instanceID \> 0 and activeInstanceID ~= instanceID → not instanceExpired | [L168 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L168) already, another, recoils, portal, thread |
| event\_signal · 96>133>169 | e.signal == 3 → instanceID \> 0 and activeInstanceID ~= instanceID → otherwise | event\_signal event\_signal e |
| event\_signal · 96>176 | e.signal == 3 → activeRaidID ~= raidID | SignalTimeB SignalTimeB 9, "3;"..raidID • event\_signal event\_signal e |
| event\_signal · 96>186>205 | e.signal == 3 → (instanceID == activeInstanceID or instanceID == 0) and raidID == activeRaidID → numRaiders \>= 90 or (activePhase == 1 and trialRaiders\[dialNum\] \>= 18) or p2reject | [L206 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L206) drained, energy, portal, wait |
| event\_signal · 96>186>207 | e.signal == 3 → (instanceID == activeInstanceID or instanceID == 0) and raidID == activeRaidID → otherwise | [L208 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L208) portal, glows, mists, swirl • RefreshAdmissionCounts RefreshAdmissionCounts • SignalTimeB SignalTimeB 3, client:CharacterID()..";"..dialNum..";"..(helper and 1 or 0) |
| event\_signal · 96>186>207>222 | e.signal == 3 → (instanceID == activeInstanceID or instanceID == 0) and raidID == activeRaidID → otherwise → helper | [L224 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L224) alongside, timeline, remains, effect, fight |
| event\_signal · 239 | e.signal == 4 | Unpacket Unpacket e.data, true • RefreshAdmissionCounts RefreshAdmissionCounts • stop\_timer "start\_retry" • SignalTimeB SignalTimeB 2 |
| event\_signal · 260 | e.signal == 5 | Unpacket Unpacket countData, true, true • RefreshAdmissionCounts RefreshAdmissionCounts |
| event\_signal · 302>305>307 | e.signal == 8 → charID → client and client.valid | [L308 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L308) another, guild's, recoils, portal, thread |
| event\_signal · 302 | e.signal == 8 | stop\_timer "start\_retry" • SignalTimeB SignalTimeB 2 |
| event\_signal · 316>319>321 | e.signal == 9 → charID → client and client.valid | [L322 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/219053.lua#L322) Plane, Time, timeline, fallen, former, sands, last |
| event\_signal · 316 | e.signal == 9 | stop\_timer "start\_retry" • SignalTimeB SignalTimeB 2 |
| event\_signal · 330 | e.signal == 7 | ResetZone ResetZone |
| event\_timer · 340 | e.timer == "cooldown" | ResetZone ResetZone |
| event\_timer · 342>343 | e.timer == "start\_retry" → pendingStartData and startSignalTries \> 0 | SignalTimeB SignalTimeB 1, pendingStartData |
| event\_timer · - | — | stop\_timer e.timer |

## Q03497

**player** · dialogue, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua)

**Inputs** · ^%d\[%;%d\]\*%d$ \| true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 48>57 | door\_id \>= 8 and door\_id \<= 12 → eq.get\_zone\_guild\_id() == 1 and not eq.guild\_one\_raid\_window\_open() | [L58 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua#L58) portal, stable, flow, open |
| event\_click\_door · 48>64 | door\_id \>= 8 and door\_id \<= 12 → not NPC.GM and NPC.Level \< 65 | [L65 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua#L65) portal, safely, lack, pass |
| event\_click\_door · 48>68 | door\_id \>= 8 and door\_id \<= 12 → not NPC.GM and (not raid.valid or raid:RaidCount() \< 7) | [L69 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua#L69) Plane, Time, Gather, sufficient, increase, strength, affect, forces · request |
| event\_click\_door · 48>81>84 | door\_id \>= 8 and door\_id \<= 12 → instanceID \> 0 → (generation ~= nil and not ValidTimeGeneration(generation, instanceID)) or (savedGeneration ~= nil and savedGeneration ~= "0" and not ValidTimeGeneration(savedGeneration, instanceID)) or (generation == nil and savedGeneration ~= nil and savedGeneration ~= "0" and (timelineGlobals\["time\_kills\_"..instanceID\] or timelineG | [L88 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua#L88) contact, support, safely, thread, saved |
| event\_click\_door · 48>97>99 | door\_id \>= 8 and door\_id \<= 12 → instanceID \> 0 → not valid | [L100 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua#L100) contact, support, safely, thread, saved |
| event\_click\_door · 48>107 | door\_id \>= 8 and door\_id \<= 12 → instanceID \> 0 and savedGuildID ~= nil and savedGuildID ~= currentGuildID | ForeignTimeLockouts ForeignTimeLockouts timerData, killData, now |
| event\_click\_door · 48>107>113 | door\_id \>= 8 and door\_id \<= 12 → instanceID \> 0 and savedGuildID ~= nil and savedGuildID ~= currentGuildID → not valid | [L114 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua#L114) contact, support, safely, thread, saved |
| event\_click\_door · 48>107>117>118 | door\_id \>= 8 and door\_id \<= 12 → instanceID \> 0 and savedGuildID ~= nil and savedGuildID ~= currentGuildID → active → currentGuildID \<= 1 or currentGuildID == 4294967295 | [L119 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potimea/player.lua#L119) another, guild's, recoils, portal, thread |
| event\_click\_door · 48 | door\_id \>= 8 and door\_id \<= 12 | signal \_ · POTIMEA\_CONTROLLER\_TYPE, 3, 0, charID..";"..DIALS\[door\_id\]..";"..raid.ID..";"..instanceID..";"..helper |


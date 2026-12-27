# Vex Thal · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Aten Ha Ra](#q05765) · [deathspawn](#q05775) · [Diabo Xi Va Temariel](#q05766) · [Diabo Xi Xin](#q05767) · [Kaas Thox Xi Aten Ha Ra](#q05768) · [script init](#q05778) · [Stop Cheating](#q05769) · [Thall Va Kelun](#q05770) · [Thall Va Xakra](#q05771) · [Thall Xundraux Diabo](#q05772) · [traps](#q05776) · [TVXadds](#q05774) · [Va Xi Aten Ha Ra](#q05773) · [warders](#q05777)

## Q05765

**Aten Ha Ra** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Aten_Ha_Ra.lua)

NPC candidates 158436

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 25 | NPC.Z \< Z\_LEVEL or NPC.Z \> 260 | Warp Warp NPC |
| event\_timer · 30>32 | NPC:IsEngaged() → IsWarderUp() and NPC.Target.valid and NPC.Target:IsClient() and not NPC.Target:CastToClient().GM | CastSpell 2859, NPC.Target.ID |
| event\_timer · 30>39>42 | NPC:IsEngaged() → NPC.Target:IsWarriorClass() and NPC:CombatRange(NPC.Target) and not NPC:CheckLoS(NPC.Target) → checks \> 3 | Warp Warp NPC |
| event\_spawn · - | — | set\_timer "sploitcheck", 5000 |

## Q05775

**deathspawn** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/encounters/deathspawn.lua)

Source text matches [T05471](../../zones/vexthal/t-vexthal.md#t05471). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05766

**Diabo Xi Va Temariel** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Diabo_Xi_Va_Temariel.lua)

NPC candidates 158441

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 13 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 15 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 22>24 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 30>34 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## Q05767

**Diabo Xi Xin** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Diabo_Xi_Xin.lua)

NPC candidates 158446

Source text matches [T05463](../../zones/vexthal/t-vexthal.md#t05463). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05768

**Kaas Thox Xi Aten Ha Ra** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Kaas_Thox_Xi_Aten_Ha_Ra.lua)

NPC candidates 158437, 158464

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 13 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 15 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 22>24 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 30>34 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## Q05778

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/script_init.lua)

Source text matches [T05474](../../zones/vexthal/t-vexthal.md#t05474). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05769

**Stop Cheating** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Stop_Cheating.lua)

NPC candidates 158480

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 10000 |
| event\_signal · 41 | not cheatersToSlay | set\_timer "kill\_list", 500 |
| event\_timer · 53>56>58 | e.timer == "kill\_list" → i \> 0 → client and client.valid | CastSpell 982, client.ID, 0, 100 |
| event\_timer · 69>72>75>78 | e.timer == "check" → clientList → not client.GM → client.X \> coords\[1\] and client.X \< coords\[2\] and client.Y \> coords\[3\] and client.Y \< coords\[4\] and client.Z \> coords\[5\] and client.Z \< coords\[6\] | CastSpell 982, client.ID, 0, 100 |
| event\_timer · 69>90 | e.timer == "check" → cheatersToSlay and #cheaters == 0 | stop\_timer "kill\_list" |

## Q05770

**Thall Va Kelun** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Thall_Va_Kelun.lua)

NPC candidates 158439

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 13 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 15 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 22>24 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 30>34 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## Q05771

**Thall Va Xakra** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Thall_Va_Xakra.lua)

NPC candidates 158136, 158465

Source text matches [T05467](../../zones/vexthal/t-vexthal.md#t05467). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05772

**Thall Xundraux Diabo** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Thall_Xundraux_Diabo.lua)

NPC candidates 158442

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 13 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 15 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 22>24 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 30>34 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## Q05776

**traps** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/encounters/traps.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrapCombatEvent · 153>155 | e.joined → TYPES\[myType\] | spawn2 TYPES\[myType\]\[math.random(1, #TYPES\[myType\])\], 0, 1, NPC.X, NPC.Y, NPC.Z, 0 |
| TrapCombatEvent · 153 | e.joined | depop\_with\_timer |
| SpawnEvent · - | — | set\_timer "depop", 2220000 |
| TimerEvent · 167 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat trapType TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat npcType CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.timer npcType TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.spawn npcType SpawnEvent |

## Q05774

**TVXadds** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/encounters/TVXadds.lua)

NPC candidates 158136, 158465, 158006

Source text matches [T05470](../../zones/vexthal/t-vexthal.md#t05470). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05773

**Va Xi Aten Ha Ra** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/Va_Xi_Aten_Ha_Ra.lua)

NPC candidates 158440

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 13 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 15 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 22>24 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 30>34 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## Q05777

**warders** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/vexthal/encounters/warders.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| BossDeathEvent · 16>18 | npcList → npc.valid and npc.NPCTypeID == WARDER\_TYPES\[NPC.NPCTypeID\] | Depop true |
| DisabledTypeSpawn · - | — | Depop false |
| event\_encounter\_load · - | — | register\_npc\_event "warders" Event.death bossType BossDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "warders" Event.spawn npcType DisabledTypeSpawn |


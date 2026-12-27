# Vex Thal · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Aten Ha Ra](#t05461) · [deathspawn](#t05471) · [Diabo Xi Va Temariel](#t05462) · [Diabo Xi Xin](#t05463) · [Kaas Thox Xi Aten Ha Ra](#t05464) · [script init](#t05474) · [Stop Cheating](#t05465) · [Thall Va Kelun](#t05466) · [Thall Va Xakra](#t05467) · [Thall Xundraux Diabo](#t05468) · [traps](#t05472) · [TVXadds](#t05470) · [Va Xi Aten Ha Ra](#t05469) · [warders](#t05473)

## T05461

**Aten Ha Ra** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Aten_Ha_Ra.lua)

NPC candidates 158436

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 23 | NPC.Z \< 229 or NPC.Z \> 260 | Warp Warp NPC |
| event\_timer · 28>30 | NPC:IsEngaged() → IsWarderUp() and NPC.Target.valid and NPC.Target:IsClient() and not NPC.Target:CastToClient().GM | CastSpell 2859, NPC.Target.ID |
| event\_timer · 28>37>40 | NPC:IsEngaged() → NPC.Target:IsWarriorClass() and NPC:CombatRange(NPC.Target) and not NPC:CheckLoS(NPC.Target) → checks \> 3 | Warp Warp NPC |
| event\_spawn · - | — | set\_timer "sploitcheck", 5000 |

## T05471

**deathspawn** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/encounters/deathspawn.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| DeathEvent · - | — | spawn2 spawnType, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| DeathEvent · 165>171 | (NPC.SpawnPointZ \> 100 and NPC.Z \< 100) or (NPC.SpawnPointZ \< 100 and NPC.Z \> 100) → not client.GM and math.abs(client.X - x) \< 300 and math.abs(client.Y - y) \< 300 | signal Stop\_Cheating · 158480, client.ID |
| SpawnEvent · - | — | set\_timer "depop", 2220000 |
| TimerEvent · 190 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_encounter\_load · - | — | register\_npc\_event "deathspawn" Event.death\_complete akhevaType DeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "deathspawn" Event.spawn akhevaType SpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "deathspawn" Event.timer akhevaType TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "deathspawn" Event.combat akhevaType CombatEvent |

## T05462

**Diabo Xi Va Temariel** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Diabo_Xi_Va_Temariel.lua)

NPC candidates 158441

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "cheat\_check", 12000 |
| event\_combat · 8 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 15>17 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 23>27 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## T05463

**Diabo Xi Xin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Diabo_Xi_Xin.lua)

NPC candidates 158446

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 8 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 15>17 | e.timer == "cheat\_check" → NPC.Z \> Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 23>27 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## T05464

**Kaas Thox Xi Aten Ha Ra** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Kaas_Thox_Xi_Aten_Ha_Ra.lua)

NPC candidates 158437, 158464

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 8 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 15>17 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 23>27 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## T05474

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "traps" |
| file · - | — | load\_encounter "deathspawn" |
| file · - | — | load\_encounter "warders" |
| file · - | — | load\_encounter "TVXadds" |

## T05465

**Stop Cheating** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Stop_Cheating.lua)

NPC candidates 158480

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 10000 |
| event\_signal · 33 | not cheatersToSlay | set\_timer "kill\_list", 500 |
| event\_timer · 41>44>46 | e.timer == "kill\_list" → i \> 0 → client and client.valid | CastSpell 982, client.ID, 0, 100 |
| event\_timer · 57>60>63>66 | e.timer == "check" → clientList → not client.GM → client.X \> coords\[1\] and client.X \< coords\[2\] and client.Y \> coords\[3\] and client.Y \< coords\[4\] and client.Z \> coords\[5\] and client.Z \< coords\[6\] | CastSpell 982, client.ID, 0, 100 |
| event\_timer · 57>78 | e.timer == "check" → cheatersToSlay and #cheaters == 0 | stop\_timer "kill\_list" |

## T05466

**Thall Va Kelun** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Thall_Va_Kelun.lua)

NPC candidates 158439

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 8 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 15>17 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 23>27 | e.timer == "kill\_player" → ent.ent:IsClient() | CastSpell 982, ent.ent.ID, 0, 1 |

## T05467

**Thall Va Xakra** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Thall_Va_Xakra.lua)

NPC candidates 158136, 158465

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| BadAreaCheck · 54>57 | not client.GM → client.X \> coords\[1\] and client.X \< coords\[2\] and client.Y \> coords\[3\] and client.Y \< coords\[4\] and client.Z \> coords\[5\] and client.Z \< coords\[6\] | signal Stop\_Cheating · 158480, client.ID |
| event\_combat · 100 | e.joined | set\_timer "aggrocheck", 1000 |
| event\_combat · 100>104 | e.joined → NPC.X \> -260 | set\_timer "cheat\_check", 1000 • BadAreaCheck BadAreaCheck NPC |
| event\_combat · 108 | otherwise | stop\_timer "aggrocheck" • stop\_timer "cheat\_check" |
| event\_timer · 118>122 | e.timer == "aggrocheck" → selfId == NORTH\_TVX\_TYPE | AggroLink AggroLink NPC, NORTH\_VA\_XAKRA1\_SPAWNID • AggroLink AggroLink NPC, NORTH\_VA\_XAKRA2\_SPAWNID |
| event\_timer · 118>125 | e.timer == "aggrocheck" → selfId == SOUTH\_TVX\_TYPE | AggroLink AggroLink NPC, SOUTH\_VA\_XAKRA1\_SPAWNID • AggroLink AggroLink NPC, SOUTH\_VA\_XAKRA2\_SPAWNID |
| event\_timer · 130>131 | e.timer == "cheat\_check" → NPC.X \> -260 and NPC.HPRatio \> 95 | BadAreaCheck BadAreaCheck NPC |
| event\_timer · 130>133 | e.timer == "cheat\_check" → otherwise | stop\_timer e.timer |

## T05468

**Thall Xundraux Diabo** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Thall_Xundraux_Diabo.lua)

NPC candidates 158442

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "cheat\_check", 12000 |
| event\_combat · 8 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 15>17 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 23>27 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## T05472

**traps** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/encounters/traps.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrapCombatEvent · 153>155 | e.joined → TYPES\[myType\] | spawn2 TYPES\[myType\]\[math.random(1, #TYPES\[myType\])\], 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| TrapCombatEvent · 153 | e.joined | depop\_with\_timer |
| SpawnEvent · - | — | set\_timer "depop", 2220000 |
| TimerEvent · 167 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat trapType TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat npcType CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.timer npcType TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.spawn npcType SpawnEvent |

## T05470

**TVXadds** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/encounters/TVXadds.lua)

NPC candidates 158136, 158465, 158006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CombatEvent · 49 | not e.joined | stop\_timer "addtimer" |
| CombatEvent · 51 | otherwise | set\_timer "addtimer", 5000 • MoveAdds MoveAdds e |
| MoveAdds · 90>99 | npcList → npc.valid and addsHashMap\[npc.SpawnPointID\] and not npc:IsEngaged() | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| TimerEvent · 107 | e.timer == "addtimer" | MoveAdds MoveAdds e |
| event\_encounter\_load · - | — | register\_npc\_event "TVXadds" Event.combat NORTH\_TVX\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "TVXadds" Event.combat SOUTH\_TVX\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "TVXadds" Event.combat VA\_XAKRA\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "TVXadds" Event.timer NORTH\_TVX\_TYPE TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "TVXadds" Event.timer SOUTH\_TVX\_TYPE TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "TVXadds" Event.timer VA\_XAKRA\_TYPE TimerEvent |

## T05469

**Va Xi Aten Ha Ra** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/Va_Xi_Aten_Ha_Ra.lua)

NPC candidates 158440

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "cheat\_check", 120000 |
| event\_combat · 8 | otherwise | stop\_timer "cheat\_check" • stop\_timer "kill\_player" |
| event\_timer · 15>17 | e.timer == "cheat\_check" → NPC.Z \< Z\_LEVEL | stop\_timer e.timer • set\_timer "kill\_player", 500 • CastSpell 1948, NPC.ID, 0, 1 |
| event\_timer · 23>27 | e.timer == "kill\_player" → ent.ent:IsClient() | signal Stop\_Cheating · 158480, ent.ent.ID |

## T05473

**warders** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/vexthal/encounters/warders.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| BossDeathEvent · 14>18 | npcList → npc.valid and npc.NPCTypeID == WARDER\_TYPES\[NPC.NPCTypeID\] | Depop true |
| event\_encounter\_load · - | — | register\_npc\_event "warders" Event.death bossType BossDeathEvent |


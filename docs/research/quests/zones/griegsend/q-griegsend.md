# Grieg's End · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Grieg Veneficus](#q01587) · [IanitorGovernor](#q01588) · [Prast Ianitor](#q01589) · [script init](#q01591) · [traps](#q01590)

## Q01587

**Grieg Veneficus** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/griegsend/%23Grieg_Veneficus.lua)

NPC candidates 163156

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Grieg\_Veneficus · 163389, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## Q01588

**IanitorGovernor** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/griegsend/IanitorGovernor.lua)

NPC candidates 163350

Source text matches [T01459](../../zones/griegsend/t-griegsend.md#t01459). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01589

**Prast Ianitor** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/griegsend/Prast_Ianitor.lua)

NPC candidates 163086

Source text matches [T01460](../../zones/griegsend/t-griegsend.md#t01460). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01591

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/griegsend/script_init.lua)

Source text matches [T01462](../../zones/griegsend/t-griegsend.md#t01462). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01590

**traps** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/griegsend/encounters/traps.lua)

NPC candidates 163002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrapCombatEvent · 95>99 | e.joined → EMOTE\_TRAP\_TYPES\[typeId\] | depop\_with\_timer |
| TrapCombatEvent · 95>103 | e.joined → typeId == FAKE\_SENDING | [L104 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/griegsend/encounters/traps.lua#L104) tries, form • depop\_with\_timer |
| TrapCombatEvent · 95>103>105 | e.joined → typeId == FAKE\_SENDING → math.random(100) \> 25 | [L106 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/griegsend/encounters/traps.lua#L106) reality, pierce, unable, veil |
| TrapCombatEvent · 95>112 | e.joined → TYPES\[typeId\] and TYPES\[typeId\]\[1\] and SPAWN\_CHANCE\[typeId\] and SPAWN\_CHANCE\[typeId\]\[1\] | spawn2 spawnType, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "depop", 900000, npc |
| TrapCombatEvent · 95 | e.joined | depop\_with\_timer |
| TimerEvent · 148 | e.timer == "depop" | depop\_with\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat FAKE\_SENDING TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat typeId TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat typeId TrapCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.timer typeId TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "traps" Event.combat typeId MobCombatEvent |


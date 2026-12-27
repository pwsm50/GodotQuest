# Plane of Time · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t03256) · [player](#t03257)

## T03256

**** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/219053.lua)

NPC candidates 219053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 41 | e.signal == 1 | Unpacket Unpacket e.data, true |
| event\_signal · 41>45 | e.signal == 1 → raidID and instanceID | signal \_ · POTIMEB\_CONTROLLER\_TYPE, 2 • stop\_timer "unblock" • event\_signal event\_signal e |
| event\_signal · 64 | e.signal == 2 | set\_timer "cooldown", 120000 • signal \_ · POTIMEB\_CONTROLLER\_TYPE, 2 |
| event\_signal · 71 | e.signal == 3 | Unpacket Unpacket e.data, true |
| event\_signal · 71>83 | e.signal == 3 → activePhase == -1 | [L84 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/219053.lua#L84) recharging, brighter, somewhat, appears, portal |
| event\_signal · 71>88 | e.signal == 3 → activeRaidID == 0 and activeInstanceID == 0 and activePhase == 0 | signal \_ · POTIMEB\_CONTROLLER\_TYPE, 1, 0, e.data..";"..charName • set\_timer "unblock", 60000 |
| event\_signal · 71>94 | e.signal == 3 → activeRaidID ~= raidID | [L97 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/219053.lua#L97) momentarily, unfamiliar, warriors, against, battle |
| event\_signal · 71>100>106 | e.signal == 3 → instanceID \> 0 and activeInstanceID ~= instanceID → instanceTimers | Unpacket Unpacket instanceTimers, true, true |
| event\_signal · 71>100>123 | e.signal == 3 → instanceID \> 0 and activeInstanceID ~= instanceID → not instanceExpired | [L126 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/219053.lua#L126) momentarily, activated, attuned, whoever, fading |
| event\_signal · 71>100>127 | e.signal == 3 → instanceID \> 0 and activeInstanceID ~= instanceID → otherwise | event\_signal event\_signal e |
| event\_signal · 71>134>153 | e.signal == 3 → (instanceID == activeInstanceID or instanceID == 0) and raidID == activeRaidID → numRaiders \>= 60 or (activePhase == 1 and trialRaiders\[dialNum\] \>= 18) or p2reject | [L154 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/219053.lua#L154) drained, energy, portal, wait |
| event\_signal · 71>134>155 | e.signal == 3 → (instanceID == activeInstanceID or instanceID == 0) and raidID == activeRaidID → otherwise | [L156 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/219053.lua#L156) portal, glows, mists, swirl • signal \_ · POTIMEB\_CONTROLLER\_TYPE, 3, 0, client:CharacterID()..";"..dialNum • MovePC TIMEB\_ZONEID, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| event\_signal · 189 | e.signal == 4 | Unpacket Unpacket e.data, true • signal \_ · POTIMEB\_CONTROLLER\_TYPE, 2 |
| event\_signal · 201 | e.signal == 5 | Unpacket Unpacket e.data, true, true |
| event\_signal · 246 | e.signal == 7 | ResetZone ResetZone |
| event\_timer · 256 | e.timer == "cooldown" | ResetZone ResetZone |
| event\_timer · - | — | stop\_timer e.timer |

## T03257

**player** · dialogue, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 10>21 | door\_id \>= 8 and door\_id \<= 12 → not NPC.GM and NPC.Level \< 65 | [L22 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/player.lua#L22) portal, safely, lack, pass |
| event\_click\_door · 10>25 | door\_id \>= 8 and door\_id \<= 12 → not NPC.GM and (not raid.valid or raid:RaidCount() \< 7) | [L26 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimea/player.lua#L26) Plane, Time, Gather, sufficient, increase, strength, affect, forces · request |
| event\_click\_door · 10 | door\_id \>= 8 and door\_id \<= 12 | signal \_ · POTIMEA\_CONTROLLER\_TYPE, 3, 0, charID..";"..DIALS\[door\_id\]..";"..raid.ID..";"..instanceID |


# Plane of Earth · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Myrmidon of Stone](#t02884) · [A Rathe Councilman](#t02885) · [A Rock Studded Champion](#t02886) · [A Stonefist Clansman](#t02887) · [Avatar of Earth](#t02879) · [Essence of Earth](#t02888) · [player](#t02890) · [The](#t02889) · [War Chieftan Awisano](#t02880) · [War Chieftan Birak](#t02881) · [War Chieftan Galronar](#t02882) · [Warlord Gintolaken](#t02883)

## T02884

**A Myrmidon of Stone** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/A_Myrmidon_of_Stone.lua)

NPC candidates 222008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | depop\_with\_timer AWISANO\_TYPE |

## T02885

**A Rathe Councilman** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/A_Rathe_Councilman.lua)

NPC candidates 222003, 222039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TeleportClient · - | — | MovePC 222, rollX, rollY, -255, math.random(0, 510) |
| event\_combat · 51 | e.joined | set\_timer "teleport", 60000 |
| event\_combat · 51>53 | e.joined → NPC.NPCTypeID == MEZABLE\_TYPE | set\_timer "check\_mez", 1000 |
| event\_combat · 51>55 | e.joined → otherwise | set\_timer "checkhp", 3000 |
| event\_combat · 58 | otherwise | stop\_timer "teleport" • stop\_timer "check\_mez" • stop\_timer "check\_unmez" • stop\_timer "ten\_min" |
| event\_timer · 68>74>76 | e.timer == "checkhp" → not NPC:IsEngaged() → myState \> 1 and ratio \> THRESHOLDS\[1\] | stop\_timer e.timer |
| event\_timer · 68>74>86 | e.timer == "checkhp" → not NPC:IsEngaged() → myState == 1 and ratio \> THRESHOLDS\[1\] | stop\_timer e.timer |
| event\_timer · 68>93 | e.timer == "checkhp" → ratio \< THRESHOLDS\[myState\] | [L122 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/A_Rathe_Councilman.lua#L122) Rathe, shudders, beneath, flecks, ground, stone · standing |
| event\_timer · 126>145 | e.timer == "teleport" → c and c.valid | TeleportClient TeleportClient c |
| event\_timer · 149>155 | e.timer == "ten\_min" → otherwise | stop\_timer e.timer |
| event\_timer · 159>161 | e.timer == "check\_mez" → NPC:IsMezzed() | stop\_timer e.timer • set\_timer "ten\_min", 600000 • set\_timer "check\_unmez", 1000 |
| event\_timer · 167>169 | e.timer == "check\_unmez" → not NPC:IsMezzed() | stop\_timer e.timer • stop\_timer "ten\_min" • set\_timer "check\_mez", 1000 |
| event\_death\_complete · 189 | myType == UNMEZABLE\_TYPE | signal A\_Rathe\_Councilman · MEZABLE\_TYPE, mySpawnID |
| event\_death\_complete · 191 | otherwise | signal A\_Rathe\_Councilman · UNMEZABLE\_TYPE, mySpawnID |
| event\_death\_complete · 202 | not elist:IsMobSpawnedByNpcTypeID(MEZABLE\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(UNMEZABLE\_TYPE) | [L204 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/A_Rathe_Councilman.lua#L204) Suddenly, Time, Avatar, Earth, Ragrax, collective, stronghold, chanting, mystical, summoned • unique\_spawn #Avatar\_of\_Earth · 222040, 0, 0, 2050, 410, -210, 0 |

## T02886

**A Rock Studded Champion** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/A_Rock_Studded_Champion.lua)

NPC candidates 222010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | depop\_with\_timer GALRONAR\_TYPE |

## T02887

**A Stonefist Clansman** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/A_Stonefist_Clansman.lua)

NPC candidates 222009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | depop\_with\_timer BIRAK\_TYPE |

## T02879

**Avatar of Earth** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/%23Avatar_of_Earth.lua)

NPC candidates 222040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Essence\_of\_Earth · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal Essence\_of\_Earth · PLANAR\_PROJECTION\_TYPE, e.killer.ID |
| event\_spawn · - | — | set\_timer "depop", 2100000 |
| event\_timer · 21 | e.timer == "depop" | depop |

## T02888

**Essence of Earth** · say, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/Essence_of_Earth.lua)

NPC candidates 222041

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 58 | e.timer == "depop" | depop |
| event\_say · 65>67 | ClientCanFlag(player) and e.message:findi("hail") → not player:HasItem(29146) and not player:HasItem(29165) | SummonCursorItem Mound of Living Stone #29146 |
| event\_say · 65>72 | ClientCanFlag(player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## T02890

**player** · dialogue, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 12>17>18 | door\_id == 2 or door\_id == 3 → elist:GetSpawnByID(id).NPC.valid → not NPC.GM | [L19 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/player.lua#L19) powerful, attempt, clear, force, place |
| event\_click\_door · 27>45 | door\_id == 4 or door\_id == 5 → shut | [L46 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/player.lua#L46) impenetrable, obviously, magical, massive, force |

## T02889

**The** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/The.lua)

NPC candidates 222034

See the source for control flow or shared behavior.

## T02880

**War Chieftan Awisano** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/%23War_Chieftan_Awisano.lua)

NPC candidates 222037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 10 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222008) | depop\_with\_timer |
| event\_death\_complete · - | — | Depop true |
| event\_death\_complete · - | — | signal The · 222034, 1 |

## T02881

**War Chieftan Birak** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/%23War_Chieftan_Birak.lua)

NPC candidates 222035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 10 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222009) | depop\_with\_timer |
| event\_death\_complete · - | — | Depop true |
| event\_death\_complete · - | — | signal The · 222034, 1 |

## T02882

**War Chieftan Galronar** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/%23War_Chieftan_Galronar.lua)

NPC candidates 222036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 10 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222010) | depop\_with\_timer |
| event\_death\_complete · - | — | Depop true |
| event\_death\_complete · - | — | signal The · 222034, 1 |

## T02883

**Warlord Gintolaken** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poearthb/%23Warlord_Gintolaken.lua)

NPC candidates 222038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 1000 |
| event\_combat · 8 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 10 | otherwise | stop\_timer "drophate" |
| event\_combat · 10>18 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 26>28 | e.timer == "drophate" → NPC.X \< -137 | CastSpell 3230, NPC.ID |
| event\_timer · 43 | e.timer == "check" | stop\_timer e.timer |
| event\_timer · 43>49 | e.timer == "check" → elist:IsMobSpawnedByNpcTypeID(id) | depop\_with\_timer |
| event\_death\_complete · - | — | Depop true |
| event\_death\_complete · - | — | SetTimer 302400000 |


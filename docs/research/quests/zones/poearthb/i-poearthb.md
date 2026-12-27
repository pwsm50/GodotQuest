# Plane of Earth · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Myrmidon of Stone](#i04603) · [A Rathe Councilman](#i04601) · [A Rathe Councilman](#i04602) · [A Rathe Councilman](#i04604) · [A Rock Studded Champion](#i04605) · [A Stonefist Clansman](#i04606) · [Avatar of Earth](#i04590) · [Awisano Spawner](#i04591) · [Birak Spawner](#i04592) · [Essence of Earth](#i04593) · [Galronar Spawner](#i04594) · [player](#i04607) · [rathe controller](#i04600) · [War Chieftan Awisano](#i04595) · [War Chieftan Birak](#i04596) · [War Chieftan Galronar](#i04597) · [Warlord Gintolaken](#i04598) · [Warlord Spawner](#i04599)

## I04603

**A Myrmidon of Stone** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/A_Myrmidon_of_Stone.lua)

NPC candidates 222002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222002) | spawn2 #War\_Chieftan\_Awisano · 222016, 0, 0, 259, 278, -20, 125 • depop\_with\_timer 222022 |

## I04601

**A Rathe Councilman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222008.lua)

NPC candidates 222008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 70 |
| event\_hp · 17 | e.hp\_event == 70 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222008.lua#L21) Rathe, shudders, beneath, flecks, ground, stone · standing • set\_next\_hp\_event 40 |
| event\_hp · 23 | e.hp\_event == 40 | [L27 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222008.lua#L27) Rathe, shudders, beneath, flecks, ground, stone · standing • set\_next\_hp\_event 20 |
| event\_hp · 29 | e.hp\_event == 20 | [L33 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222008.lua#L33) Rathe, shudders, beneath, flecks, ground, stone · standing • set\_next\_hp\_event 15 |
| event\_hp · 35 | e.hp\_event == 15 | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222008.lua#L39) Rathe, shudders, beneath, flecks, ground, stone · standing • set\_next\_hp\_event 8 |
| event\_hp · 41 | e.hp\_event == 8 | [L45 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222008.lua#L45) Rathe, shudders, beneath, flecks, ground, stone · standing |
| event\_combat · 50 | e.joined | set\_timer "banish", 60000 • stop\_timer "reset" |
| event\_combat · 53 | otherwise | stop\_timer "banish" • set\_timer "reset", 45000 |
| event\_timer · 60>63>65 | e.timer=="banish" → rand\_hate.valid and rand\_hate:IsClient() and not NPC:IsMezzed() and not rand\_hate:IsPet() and NPC.HPRatio \>= 11 → rand\_hate\_v.valid | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222008.lua#L67) begone · standing · variable • MovePC 222, 1864.94, 941.05, -254.0, 0 |
| event\_timer · 72 | e.timer=="reset" | stop\_timer "reset" • SetHP NPC.MaxHP • set\_next\_hp\_event 70 |

## I04602

**A Rathe Councilman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222025.lua)

NPC candidates 222025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "banish", 60000 |
| event\_combat · 4 | otherwise | stop\_timer "banish" |
| event\_timer · 12>14 | rand\_hate.valid and rand\_hate:IsClient() and not NPC:IsMezzed() and not rand\_hate:IsPet() and NPC.HPRatio \>= 11 → rand\_hate\_v.valid | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/222025.lua#L16) begone · standing · variable • MovePC 222, 1864.94, 941.05, -254.0, 0 |

## I04604

**A Rathe Councilman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/A_Rathe_Councilman.lua)

NPC candidates 222013, 222008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "banish", 60000 |
| event\_combat · 4 | otherwise | stop\_timer "banish" |
| event\_timer · 12>14 | rand\_hate.valid and rand\_hate:IsClient() and not NPC:IsMezzed() and not rand\_hate:IsPet() and NPC.HPRatio \>= 11 → rand\_hate\_v.valid | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/A_Rathe_Councilman.lua#L16) begone · standing · variable • MovePC 222, 1864.94, 941.05, -254.0, 0 |

## I04605

**A Rock Studded Champion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/A_Rock_Studded_Champion.lua)

NPC candidates 222000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222000) | spawn2 #War\_Chieftan\_Galronar · 222018, 0, 0, 60, 40, -20, 0 • depop\_with\_timer 222020 |

## I04606

**A Stonefist Clansman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/A_Stonefist_Clansman.lua)

NPC candidates 222001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222001) | spawn2 #War\_Chieftan\_Birak · 222017, 0, 0, 21, 322, -20, 127 • depop\_with\_timer 222021 |

## I04590

**Avatar of Earth** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Avatar_of_Earth.lua)

Empty file. No dialogue inferred.

## I04591

**Awisano Spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Awisano_Spawner.lua)

NPC candidates 222022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spawn", 6000 |
| event\_timer · 6 | e.timer == "spawn" | stop\_timer "spawn" • spawn2 A\_Myrmidon\_of\_Stone · 222002, 0, 0, 292, 248, -14.5, 449 • spawn2 A\_Myrmidon\_of\_Stone · 222002, 0, 0, 290, 312, -14.5, 320 • spawn2 A\_Myrmidon\_of\_Stone · 222002, 0, 0, 225.5, 245.3, -14.5, 67.75 • spawn2 A\_Myrmidon\_of\_Stone · 222002, 0, 0, 221, 319, -14.5, 192 |

## I04592

**Birak Spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Birak_Spawner.lua)

NPC candidates 222021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spawn", 6000 |
| event\_timer · 6 | e.timer == "spawn" | stop\_timer "spawn" • spawn2 A\_Stonefist\_Clansman · 222001, 0, 0, -12, 352, -14.5, 193 • spawn2 A\_Stonefist\_Clansman · 222001, 0, 0, 52, 285, -14.5, 450 • spawn2 A\_Stonefist\_Clansman · 222001, 0, 0, 58, 356, -14.5, 320 • spawn2 A\_Stonefist\_Clansman · 222001, 0, 0, -13, 286, -14.5, 65 |

## I04593

**Essence of Earth** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Essence_of_Earth.lua)

Empty file. No dialogue inferred.

## I04594

**Galronar Spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Galronar_Spawner.lua)

NPC candidates 222020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spawn", 6000 |
| event\_timer · 6 | e.timer == "spawn" | stop\_timer "spawn" • spawn2 A\_Rock\_Studded\_Champion · 222000, 0, 0, 22, 78, -14.5, 193 • spawn2 A\_Rock\_Studded\_Champion · 222000, 0, 0, 99, 1, -14.5, 450 • spawn2 A\_Rock\_Studded\_Champion · 222000, 0, 0, 98, 78, -14.5, 320 • spawn2 A\_Rock\_Studded\_Champion · 222000, 0, 0, 20, 1, -14.5, 65 |

## I04607

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 21>43 | door\_id == 2 or door\_id == 3 → otherwise | [L45 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/player.lua#L45) powerful, attempt, clear, force, place |
| event\_click\_door · 49>72 | door\_id == 4 or door\_id == 5 → otherwise | [L74 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/player.lua#L74) impenetrable, obviously, magical, massive, force |

## I04600

**rathe controller** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523rathe_controller.lua)

Empty file. No dialogue inferred.

## I04595

**War Chieftan Awisano** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523War_Chieftan_Awisano.lua)

NPC candidates 222016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222020) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222022) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222023) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222016) and not eq.get\_entity\_l | signal #Warlord\_Spawner · 222023, 0 |

## I04596

**War Chieftan Birak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523War_Chieftan_Birak.lua)

NPC candidates 222017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222020) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222022) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222023) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222016) and not eq.get\_entity\_l | signal #Warlord\_Spawner · 222023, 0 |

## I04597

**War Chieftan Galronar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523War_Chieftan_Galronar.lua)

NPC candidates 222018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222020) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222022) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222023) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222016) and not eq.get\_entity\_l | signal #Warlord\_Spawner · 222023, 0 |

## I04598

**Warlord Gintolaken** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Warlord_Gintolaken.lua)

NPC candidates 222019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| event\_combat · 5 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| event\_timer · 13 | e.timer == 'Hardblur' | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Warlord_Gintolaken.lua#L15) against, battle, ground, focus, loses |

## I04599

**Warlord Spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poearthb/%2523Warlord_Spawner.lua)

NPC candidates 222023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222020) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222022) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(222021) | unique\_spawn #Warlord\_Gintolaken · 222019, 0, 0, 415, 161, -55, 383 • depop\_with\_timer |


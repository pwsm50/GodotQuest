# Temple of Marr · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Planar Projection](#i02998) · [Edium, Guardian of Marr](#i02999) · [Halon of Marr](#i03000) · [LMM trigger](#i03001) · [Lord Mithaniel Marr](#i02997) · [Ralthazor, Champion of Marr](#i03002)

## I02998

**A Planar Projection** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonorb/A_Planar_Projection.lua)

Empty file. No dialogue inferred.

## I02999

**Edium, Guardian of Marr** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonorb/Edium%252C_Guardian_of_Marr.lua)

NPC candidates 220014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220014) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220016) | unique\_spawn #Lord\_Mithaniel\_Marr · 220006, 0, 0, 2727, 0, 471, 387 • depop\_all 220015 |

## I03000

**Halon of Marr** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonorb/Halon_of_Marr.lua)

NPC candidates 220013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220014) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220016) | unique\_spawn #Lord\_Mithaniel\_Marr · 220006, 0, 0, 2727, 0, 471, 387 • depop\_all 220015 |

## I03001

**LMM trigger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonorb/LMM_trigger.lua)

NPC candidates 220016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'popscript', 1 \* 1000 |
| event\_timer · 6 | e.timer == 'popscript' | stop\_timer 'popscript' • unique\_spawn Edium,\_Guardian\_of\_Marr · 220014, 0, 0, 2366, -151, 444, 387 • unique\_spawn Halon\_of\_Marr · 220013, 0, 0, 2366, 154, 444, 387 • unique\_spawn Ralthazor,\_Champion\_of\_Marr · 220012, 0, 0, 2495, 0, 444, 387 • unique\_spawn Lord\_Mithaniel\_Marr · 220015, 0, 0, 2727, 0, 471, 387 |

## I02997

**Lord Mithaniel Marr** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonorb/%2523Lord_Mithaniel_Marr.lua)

NPC candidates 220006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · 202368, 0, 0, 2380, -2, 444, 387 |
| event\_death\_complete · - | — | depop\_with\_timer 220016 |

## I03002

**Ralthazor, Champion of Marr** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonorb/Ralthazor%252C_Champion_of_Marr.lua)

NPC candidates 220012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220014) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(220016) | unique\_spawn #Lord\_Mithaniel\_Marr · 220006, 0, 0, 2727, 0, 471, 387 • depop\_all 220015 |


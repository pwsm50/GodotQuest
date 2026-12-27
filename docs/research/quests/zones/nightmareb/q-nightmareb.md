# The Lair of Terris Thule · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a grotesque statue](#q02836) · [A Planar Projection](#q02834) · [Terris Thule](#q02835)

## Q02836

**a grotesque statue** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/a_grotesque_statue.lua)

NPC candidates 221043

Source text matches [T02602](../../zones/nightmareb/t-nightmareb.md#t02602). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02834

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_say · 27>29>32>33 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → qglobals.thelin == "1" or qglobals.thelin == "2" → flags \< FLAG\_LIMIT | [L34 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/A_Planar_Projection.lua#L34) Thelin, Poxbourne's, Terris, Plane, Tranquility, gratitude, recognize, express, friends, torment · request, gratitude • [L36 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/A_Planar_Projection.lua#L36) character, received, flag • set\_global "thelin", "3", 5, "F" |
| event\_say · 27>29>32>33>39 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → qglobals.thelin == "1" or qglobals.thelin == "2" → flags \< FLAG\_LIMIT → qglobals.cl\_terris | delete\_global "cl\_terris" |
| event\_say · 27>29>43>44 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → not qglobals.thelin → not qglobals.cl\_terris and flags \< FLAG\_LIMIT | [L47 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/A_Planar_Projection.lua#L47) checklist, received, flag • set\_global "cl\_terris", "1", 5, "F" |

## Q02835

**Terris Thule** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/Terris_Thule.lua)

NPC candidates 221041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ResetTerrisAdds · - | — | depop\_all DEFILER\_SMALL\_TYPE |
| ResetTerrisAdds · - | — | depop\_all DEFILER\_LARGE\_TYPE |
| ResetTerrisAdds · - | — | depop\_all GARG\_TYPE |
| ResetTerrisAdds · 20 | not spawn.NPC.valid | SetTimer 1 |
| event\_death\_complete · - | — | ResetTerrisAdds ResetTerrisAdds |
| event\_spawn · - | — | set\_next\_hp\_event 95 |
| SpawnDefilers · - | — | spawn2 t, 0, 0, -1661, -168, 140, 0 |
| event\_hp · 60 | e.hp\_event == 95 | [L61 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/Terris_Thule.lua#L61) nightmare, terrified, becoming, thousand, yourself • set\_next\_hp\_event 79 |
| event\_hp · 64 | e.hp\_event == 79 | set\_next\_hp\_event 69 • SpawnDefilers SpawnDefilers NPC |
| event\_hp · 68 | e.hp\_event == 69 | set\_next\_hp\_event 50 • SpawnDefilers SpawnDefilers NPC |
| event\_hp · 72 | e.hp\_event == 50 | [L74 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/Terris_Thule.lua#L74) Even, dreamlike, movements, nightmare, deeper, waking • set\_next\_hp\_event 40 • CastSpell 3150, NPC.ID |
| event\_hp · 77 | e.hp\_event == 40 | [L78 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/Terris_Thule.lua#L78) easily, escape, realm • [L79 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/Terris_Thule.lua#L79) attention, monoliths, rumbling, ancient, burning |
| event\_hp · 77>83>87>90 | e.hp\_event == 40 → npcList → npc.valid and npc.SpawnPointID → id == npc.SpawnPointID | spawn2 a\_grotesque\_statue · GARG\_TYPE, 0, 0, npc.X, npc.Y, npc.Z, npc.Heading • Depop true |
| event\_combat · 104 | e.joined | stop\_timer "checkhp" • set\_timer "boundscheck", 1000 |
| event\_combat · 107 | otherwise | ResetTerrisAdds ResetTerrisAdds • set\_timer "checkhp", 3000 • stop\_timer "boundscheck" |
| event\_timer · 116>118 | e.timer == "checkhp" → NPC.HPRatio == 100 | stop\_timer "checkhp" • set\_next\_hp\_event 95 • ResetTerrisAdds ResetTerrisAdds |
| event\_timer · 124>126 | e.timer == "boundscheck" → NPC.X \> -1580 or NPC.X \< -2090 or NPC.Y \> 250 or NPC.Y \< -280 | [L128 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nightmareb/Terris_Thule.lua#L128) Terris, Thule, disappears, cleansed, chamber, reforms, center • ResetTerrisAdds ResetTerrisAdds • CastSpell 3230, NPC.ID • SetHP NPC.MaxHP • set\_next\_hp\_event 95 |


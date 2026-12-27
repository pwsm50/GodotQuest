# The Lair of Terris Thule · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a grotesque statue](#t02602) · [A Planar Projection](#t02600) · [Terris Thule](#t02601)

## T02602

**a grotesque statue** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/a_grotesque_statue.lua)

NPC candidates 221043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 60000 |
| event\_spawn · - | — | set\_timer "lay", 150 |
| event\_spawn · - | — | set\_timer "attack", 6000 |
| event\_timer · 20>22 | e.timer == "depop" → id and id == -1954 | SetTimer 1 |
| event\_timer · 20>24 | e.timer == "depop" → id and id == -1748 | SetTimer 1 |
| event\_timer · 20>26 | e.timer == "depop" → id and id == -1736 | SetTimer 1 |
| event\_timer · 20>28 | e.timer == "depop" → id and id == -1958 | SetTimer 1 |
| event\_timer · 20 | e.timer == "depop" | depop |
| event\_timer · 34 | e.timer == "lay" | stop\_timer "lay" • SetAppearance 3 |
| event\_timer · 38 | e.timer == "attack" | stop\_timer "attack" |

## T02600

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 58>60>62>63 | ClientCanFlag(player) → e.message:findi("hail") → qglobals.thelin → qglobals.thelin == "2" and flags \< FLAG\_LIMIT | [L64 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/A_Planar_Projection.lua#L64) Thelin, Poxbourne's, Terris, Plane, Tranquility, gratitude, recognize, express, friends, torment · request, gratitude • [L66 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/A_Planar_Projection.lua#L66) character, received, flag • set\_global "thelin", "3", 5, "F" |
| event\_say · 58>60>62>63>69 | ClientCanFlag(player) → e.message:findi("hail") → qglobals.thelin → qglobals.thelin == "2" and flags \< FLAG\_LIMIT → qglobals.cl\_terris | delete\_global "cl\_terris" |
| event\_say · 58>60>73>74 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.thelin or qglobals.thelin == "1" → not qglobals.cl\_terris and flags \<= FLAG\_LIMIT | [L77 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/A_Planar_Projection.lua#L77) checklist, received, flag • set\_global "cl\_terris", "1", 5, "F" |

## T02601

**Terris Thule** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/Terris_Thule.lua)

NPC candidates 221041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |
| event\_spawn · - | — | set\_next\_hp\_event 95 |
| SpawnDefilers · - | — | spawn2 t, 0, 0, -1661, -168, 140, 0 |
| event\_hp · 45 | e.hp\_event == 95 | [L46 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/Terris_Thule.lua#L46) nightmare, terrified, becoming, thousand, yourself • set\_next\_hp\_event 79 |
| event\_hp · 49 | e.hp\_event == 79 | set\_next\_hp\_event 69 • SpawnDefilers SpawnDefilers NPC |
| event\_hp · 53 | e.hp\_event == 69 | set\_next\_hp\_event 50 • SpawnDefilers SpawnDefilers NPC |
| event\_hp · 57 | e.hp\_event == 50 | [L59 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/Terris_Thule.lua#L59) Even, dreamlike, movements, nightmare, deeper, waking • set\_next\_hp\_event 40 • CastSpell 3150, NPC.ID |
| event\_hp · 62 | e.hp\_event == 40 | [L63 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/Terris_Thule.lua#L63) easily, escape, realm • [L64 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/Terris_Thule.lua#L64) attention, monoliths, rumbling, ancient, burning |
| event\_hp · 62>68>72>75 | e.hp\_event == 40 → npcList → npc.valid and npc.SpawnPointID → id == npc.SpawnPointID | spawn2 a\_grotesque\_statue · GARG\_TYPE, 0, 0, npc.X, npc.Y, npc.Z, npc.Heading • Depop true |
| event\_combat · 89 | e.joined | set\_timer "boundscheck", 1000 |
| event\_combat · 91 | otherwise | set\_timer "checkhp", 3000 • stop\_timer "boundscheck" |
| event\_timer · 99>101 | e.timer == "checkhp" → NPC.HPRatio == 100 | stop\_timer "checkhp" • set\_next\_hp\_event 95 |
| event\_timer · 116>118 | e.timer == "boundscheck" → NPC.X \> -1580 or NPC.X \< -2090 or NPC.Y \> 250 or NPC.Y \< -280 | [L119 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nightmareb/Terris_Thule.lua#L119) Terris, Thule, disappears, cleansed, chamber, reforms, center • CastSpell 3230, NPC.ID |


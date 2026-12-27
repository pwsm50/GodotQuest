# Temple of Marr · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Planar Projection](#t01738) · [Edium, Guardian of Marr](#t01739) · [Halon of Marr](#t01740) · [Lord Mithaniel Marr](#t01741) · [Ralthazor, Champion of Marr](#t01742)

## T01738

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 58>60>62 | e.message:findi("hail") and ClientCanFlag(player) and flags \<= FLAG\_LIMIT → not qglobals.mmarr and not qglobals.cipher → qglobals.hohtrials and qglobals.hohtrials == "111" | [L63 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/A_Planar_Projection.lua#L63) Planar, Projection's, Mithaniel, Marr, Suddenly, Maelin, unintelligible, possessions, knowledge, recognize, sensation · directions • [L65 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/A_Planar_Projection.lua#L65) character, received, flag • set\_global "mmarr", "1", 5, "F" |
| event\_say · 58>60>62>68 | e.message:findi("hail") and ClientCanFlag(player) and flags \<= FLAG\_LIMIT → not qglobals.mmarr and not qglobals.cipher → qglobals.hohtrials and qglobals.hohtrials == "111" → qglobals.cl\_mmarr | delete\_global "cl\_mmarr" |
| event\_say · 58>60>71 | e.message:findi("hail") and ClientCanFlag(player) and flags \<= FLAG\_LIMIT → not qglobals.mmarr and not qglobals.cipher → otherwise | [L72 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/A_Planar_Projection.lua#L72) Planar, Projection's, Knowledge, Mithaniel, Marr, understand, defeating, revealed, thoughts, however • [L74 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/A_Planar_Projection.lua#L74) checklist, received, flag • set\_global "cl\_mmarr", "1", 5, "F" |
| event\_say · 58>79>81 | e.message:findi("hail") and ClientCanFlag(player) and flags \<= FLAG\_LIMIT → not qglobals.zebuxoruk and not qglobals.mmarr\_book → qglobals.hohtrials and qglobals.hohtrials == "111" | set\_global "mmarr\_book", "1", 5, "F" |
| event\_say · 58>79>81>85 | e.message:findi("hail") and ClientCanFlag(player) and flags \<= FLAG\_LIMIT → not qglobals.zebuxoruk and not qglobals.mmarr\_book → qglobals.hohtrials and qglobals.hohtrials == "111" → qglobals.cl\_mmarr\_book | delete\_global "cl\_mmarr\_book" |
| event\_say · 58>79>88 | e.message:findi("hail") and ClientCanFlag(player) and flags \<= FLAG\_LIMIT → not qglobals.zebuxoruk and not qglobals.mmarr\_book → otherwise | set\_global "cl\_mmarr\_book", "1", 5, "F" |

## T01739

**Edium, Guardian of Marr** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/Edium%2C_Guardian_of_Marr.lua)

NPC candidates 220021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal Lord\_Mithaniel\_Marr · 220020, 2 |
| event\_death\_complete · - | — | signal Lord\_Mithaniel\_Marr · 220020, 1 |

## T01740

**Halon of Marr** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/Halon_of_Marr.lua)

NPC candidates 220022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal Lord\_Mithaniel\_Marr · 220020, 2 |
| event\_death\_complete · - | — | signal Lord\_Mithaniel\_Marr · 220020, 1 |

## T01741

**Lord Mithaniel Marr** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/Lord_Mithaniel_Marr.lua)

NPC candidates 220020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |
| event\_spawn · - | — | SetTimer 1 |
| event\_signal · 20 | e.signal == 1 | set\_timer "check", 3000 |
| event\_combat · 31 | e.joined | set\_timer "bounds", 5000 |
| event\_combat · 33 | otherwise | stop\_timer "bounds" |
| event\_timer · 40>41 | e.timer == "bounds" → NPC.X \< 2200 | CastSpell 3230, NPC.ID |
| event\_timer · 47 | e.timer == "check" | stop\_timer e.timer |

## T01742

**Ralthazor, Champion of Marr** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hohonorb/Ralthazor%2C_Champion_of_Marr.lua)

NPC candidates 220012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal Lord\_Mithaniel\_Marr · 220020, 2 |
| event\_death\_complete · - | — | signal Lord\_Mithaniel\_Marr · 220020, 1 |


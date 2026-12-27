# Nexus · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Mystic Voice](#t02580) · [Antonica Scion](#t02581) · [Defender Galson](#t02582) · [Defender Howell](#t02583) · [Defender Jena](#t02584) · [Defender Karrik](#t02585) · [Defender Narthem](#t02586) · [Defender Rhazor](#t02587) · [Defender Rinkes](#t02588) · [Eslof Runsalark](#t02589) · [Fani Dertrimas](#t02590) · [Faydwer Scion](#t02591) · [Jayson Bri-Tian](#t02592) · [Kardador Tarsinian](#t02593) · [Kunark Scion](#t02594) · [Larren](#t02595) · [Odus Scion](#t02596) · [Persy Clutches](#t02597) · [Serisn Galaskof](#t02598) · [Velious Scion](#t02599)

## T02580

**A Mystic Voice** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua)

NPC candidates 152019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 20 | [L3 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L3) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, Velious, approximately, transport, fifteen, minutes, portals |
| event\_signal · 5 | e.signal == 21 | [L6 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L6) Mystic, Voice, Velious, gathering, minutes, active, become, portal |
| event\_signal · 8 | e.signal == 22 | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L9) Mystic, Voice, Velious, teleportation, prepared, teleport, minute, onto |
| event\_signal · 11 | e.signal == 23 | [L12 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L12) Mystic, Voice, Velious, teleported, shortly, active, portal, stand |
| event\_signal · 14 | e.signal == 24 | [L15 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L15) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, reminder, minutes, portals, active, become |
| event\_signal · 17 | e.signal == 25 | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L18) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, teleportation, prepared, teleport, minute, onto |
| event\_signal · 20 | e.signal == 26 | [L21 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L21) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, teleported, portals, shortly, active, stand |
| event\_signal · 23 | e.signal == 27 | [L24 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/A_Mystic_Voice_.lua#L24) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, gathering, minutes, portals, active, become |

## T02581

**Antonica Scion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Antonica_Scion.lua)

NPC candidates 152005

**Inputs** · hail / teleport system

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Antonica_Scion.lua#L3) \[teleport system\] · Horender, Tevalian, Luclin, Midst, Collective, Karanas, Norrath, approximately, completely, automated, teleports, although · directions, greeting · variable |
| event\_say · 4 | e.message:findi("teleport system") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Antonica_Scion.lua#L5) Simply, Shortly, destination, perspective, teleporters, transported, elevated |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02582

**Defender Galson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Galson.lua)

NPC candidates 152010

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Galson.lua#L3) Down, Bazaar, Don't, Shadowhaven, entrance, looking, passage, trinket, forget · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02583

**Defender Howell** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Howell.lua)

NPC candidates 152017

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Howell.lua#L3) Through, Shadowhaven, Haven, Fordel, themselves, tolerates, wonderful, expected, register · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02584

**Defender Jena** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Jena.lua)

NPC candidates 152016

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Jena.lua#L3) Through, Shadowhaven, Norrath, transportation, information, attendant, miniature, teleports · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02585

**Defender Karrik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Karrik.lua)

NPC candidates 152006

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Karrik.lua#L3) Behind, Odus, Nexus, teleporters, thoroughly, platform, certain, exposed · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02586

**Defender Narthem** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Narthem.lua)

NPC candidates 152007

**Inputs** · Hail / accident

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Narthem.lua#L3) Behind, Paludal, Caverns, passageway, accident, subject, doomed, really · greeting · variable |
| event\_say · 4 | e.message:findi("accident") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Narthem.lua#L5) Serisn, really, talk |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02587

**Defender Rhazor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Rhazor.lua)

NPC candidates 152009

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Rhazor.lua#L3) Another, Rinkes, traveler, wherever, travels, lands, best · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02588

**Defender Rinkes** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Rinkes.lua)

NPC candidates 152008

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Defender_Rinkes.lua#L3) Nexus, magicians, powerful, working, finest, cause · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02589

**Eslof Runsalark** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Eslof_Runsalark.lua)

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Eslof_Runsalark.lua#L3) Lareso, brother, coming, gotta, talk |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02590

**Fani Dertrimas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Fani_Dertrimas.lua)

NPC candidates 152013

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Fani_Dertrimas.lua#L3) Nexus, Down, Through, Shadow, Haven, Bazaar, Luclin, Norrath, Farewell, information, questions, everyone, gathered, passages · request, directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02591

**Faydwer Scion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Faydwer_Scion.lua)

NPC candidates 152002

**Inputs** · hail / teleport system

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Faydwer_Scion.lua#L3) \[teleport system\] · Jucian, Featherhigh, Faydark, Norrath, approximately, completely, automated, although, guardian · greeting · variable |
| event\_say · 4 | e.message:findi("teleport system") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Faydwer_Scion.lua#L5) Simply, Shortly, destination, perspective, teleporters, transported, elevated |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02592

**Jayson Bri-Tian** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Jayson_Bri-Tian.lua)

NPC candidates 152015

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Jayson_Bri-Tian.lua#L3) Luclin, Whether, Norrath, Nexus, Safe, intervention, colleagues, functional, understand, succeeded · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02593

**Kardador Tarsinian** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Kardador_Tarsinian.lua)

NPC candidates 152014

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Kardador_Tarsinian.lua#L3) Luclin, Shadow, Haven, Bazaar, Sanctus, Seru, Shar, Vahl, directions, direction, entrances, extending, passages · directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02594

**Kunark Scion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Kunark_Scion.lua)

NPC candidates 152004

**Inputs** · hail / teleport system

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Kunark_Scion.lua#L3) \[teleport system\] · Kunark, Norrath, approximately, translocation, completely, automated, although · greeting · variable |
| event\_say · 4 | e.message:findi("teleport system") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Kunark_Scion.lua#L5) Simply, Shortly, destination, perspective, teleporters, transported, elevated |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02595

**Larren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Larren.lua)

NPC candidates 152011

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Larren.lua#L3) Beyond, Norrath, yourself, perfect, welcome, really, trader · directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02596

**Odus Scion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Odus_Scion.lua)

NPC candidates 152003

**Inputs** · hail / teleport system

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Odus_Scion.lua#L3) \[teleport system\] · Kendal, Groetan, Odus, Due, Velious, Norrath, approximately, completely, automated, continent, although · request, greeting · variable |
| event\_say · 4 | e.message:findi("teleport system") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Odus_Scion.lua#L5) Simply, Shortly, destination, perspective, teleporters, transported, elevated |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02597

**Persy Clutches** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Persy_Clutches.lua)

NPC candidates 152012

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Persy_Clutches.lua#L3) Luclin, Don't, emanates, magical, surface, venture, welcome · directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02598

**Serisn Galaskof** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Serisn_Galaskof.lua)

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Serisn_Galaskof.lua#L3) Eslof, Paludal, Sorry, contingent, entrance, brother, caverns, sealing · standing · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02599

**Velious Scion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Velious_Scion.lua)

NPC candidates 152018

**Inputs** · hail / teleport system

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Velious_Scion.lua#L3) \[teleport system\] · Velious, Due, Odus, Norrath, approximately, completely, automated, continent, although · request, greeting · variable |
| event\_say · 4 | e.message:findi("teleport system") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nexus/Velious_Scion.lua#L5) Simply, Shortly, destination, perspective, teleporters, transported, elevated |
| event\_trade · - | — | return\_items NPC, player, e.trade |


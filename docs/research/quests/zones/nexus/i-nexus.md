# Nexus · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Mystic Voice](#i04173) · [Antonica Scion](#i04174) · [Defender Galson](#i04175) · [Defender Howell](#i04176) · [Defender Jena](#i04177) · [Defender Karrik](#i04178) · [Defender Narthem](#i04179) · [Defender Rhazor](#i04180) · [Defender Rinkes](#i04181) · [Eslof Runsalark](#i04182) · [Fani Dertrimas](#i04183) · [Faydwer Scion](#i04184) · [Jayson Bri-Tian](#i04185) · [Kardador Tarsinian](#i04186) · [Kunark Scion](#i04187) · [Larren](#i04188) · [Odus Scion](#i04189) · [Persy Clutches](#i04190) · [Serisn Galaskof](#i04191) · [Velious Scion](#i04192)

## I04173

**A Mystic Voice** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/A_Mystic_Voice.lua)

NPC candidates 152019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "heartbeat", 100 |
| old\_world\_cycle · - | — | [L22 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/A_Mystic_Voice.lua#L22) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, gathering, minutes, portals, active, become |
| old\_world\_cycle · - | — | [L24 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/A_Mystic_Voice.lua#L24) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, reminder, minutes, portals, active, become |
| old\_world\_cycle · - | — | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/A_Mystic_Voice.lua#L26) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, teleportation, teleported, shortly, minute, stand |
| old\_world\_cycle · - | — | old\_world\_port old\_world\_port eq.get\_entity\_list().ClientList |
| velious\_cycle · - | — | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/A_Mystic_Voice.lua#L34) Mystic, Voice, Odus, Antonica, Faydwer, Kunark, Velious, approximately, transport, minutes, portals, active |
| velious\_cycle · - | — | [L36 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/A_Mystic_Voice.lua#L36) Mystic, Voice, Velious, gathering, minutes, active, become, portal |
| velious\_cycle · - | — | [L38 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/A_Mystic_Voice.lua#L38) Mystic, Voice, Velious, teleportation, teleported, shortly, minute, stand |
| velious\_cycle · - | — | velious\_port velious\_port eq.get\_entity\_list().ClientList |

## I04174

**Antonica Scion** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Antonica_Scion.lua)

NPC candidates 152005

**Inputs** · hail / teleport system

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Antonica_Scion.lua#L3) \[teleport system\] · Horender, Tevalian, Luclin, Midst, Collective, Karanas, Norrath, approximately, completely, automated, teleports, although · directions, greeting · variable |
| event\_say · 4 | e.message:findi("teleport system") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Antonica_Scion.lua#L5) Simply, Shortly, destination, perspective, teleporters, transported, elevated |

## I04175

**Defender Galson** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Defender_Galson.lua)

Empty file. No dialogue inferred.

## I04176

**Defender Howell** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Defender_Howell.lua)

Empty file. No dialogue inferred.

## I04177

**Defender Jena** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Defender_Jena.lua)

Empty file. No dialogue inferred.

## I04178

**Defender Karrik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Defender_Karrik.lua)

Empty file. No dialogue inferred.

## I04179

**Defender Narthem** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Defender_Narthem.lua)

Empty file. No dialogue inferred.

## I04180

**Defender Rhazor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Defender_Rhazor.lua)

Empty file. No dialogue inferred.

## I04181

**Defender Rinkes** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Defender_Rinkes.lua)

Empty file. No dialogue inferred.

## I04182

**Eslof Runsalark** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Eslof_Runsalark.lua)

Empty file. No dialogue inferred.

## I04183

**Fani Dertrimas** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Fani_Dertrimas.lua)

Empty file. No dialogue inferred.

## I04184

**Faydwer Scion** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Faydwer_Scion.lua)

NPC candidates 152002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Faydwer_Scion.lua#L3) Jucian, Featherhigh, Faydark, teleported, intervals, activate, directed, guardian · greeting · variable |

## I04185

**Jayson Bri-Tian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Jayson_Bri-Tian.lua)

Empty file. No dialogue inferred.

## I04186

**Kardador Tarsinian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Kardador_Tarsinian.lua)

Empty file. No dialogue inferred.

## I04187

**Kunark Scion** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Kunark_Scion.lua)

NPC candidates 152004

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Kunark_Scion.lua#L3) Kunark, translocation, destination, activated, teleport, welcome · greeting |

## I04188

**Larren** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Larren.lua)

Empty file. No dialogue inferred.

## I04189

**Odus Scion** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Odus_Scion.lua)

NPC candidates 152003

**Inputs** · hail / teleports

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Odus_Scion.lua#L3) \[teleports\] · Kendal, Groetan, Odus, teleportation, throughout, continent, informing, teleports · request, greeting · variable |
| event\_say · 4 | e.message:findi("teleports") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Odus_Scion.lua#L5) Most, approximately, teleported, teleports, midcycle, reducing |

## I04190

**Persy Clutches** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Persy_Clutches.lua)

Empty file. No dialogue inferred.

## I04191

**Serisn Galaskof** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Serisn_Galaskof.lua)

Empty file. No dialogue inferred.

## I04192

**Velious Scion** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Velious_Scion.lua)

NPC candidates 152018

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nexus/Velious_Scion.lua#L3) Velious, Due, Odus, Safe, confusing, continent, limited, travels, assist · request, greeting · variable |


# Bastion of Thunder · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A celestial portal](#t00265) · [A Chaotic Vortex](#t00264) · [A comet](#t00266) · [A firestorm](#t00267) · [A firestorm elemental](#t00268) · [A firestorm portal](#t00269) · [A hurricane](#t00270) · [a storm cloud](#t00263) · [A storm cloud](#t00271) · [A storm portal](#t00272) · [A storm watcher](#t00273) · [Agnarr the Storm Lord](#t00274) · [AirTrapSpawner](#t00275) · [An animated meteor](#t00276) · [Askr the Lost](#t00260) · [Askr the Lost](#t00261) · [Askr the Lost](#t00277) · [Auliffe Chaoswind](#t00278) · [Brynju Thunderclap](#t00279) · [EarthTrapSpawner](#t00280) · [Eindride Icestorm](#t00262) · [Emmerik Skyfury](#t00281) · [Evynd Firestorm](#t00282) · [FireTrapSpawner](#t00283) · [Hrani](#t00284) · [Hundreds of](#t00285) · [Iri](#t00286) · [Karana](#t00287) · [Kuanbyr Hailstorm](#t00288) · [Leistr](#t00289) · [player](#t00294) · [Small](#t00290) · [The hairs](#t00291) · [WaterTrapSpawner](#t00292) · [Your face](#t00293)

## T00265

**A celestial portal** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_celestial_portal.lua)

NPC candidates 209102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_celestial_portal.lua#L3) celestial, ethereal, figures, radiate, several • spawn2 An\_animated\_meteor · 209138, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T00264

**A Chaotic Vortex** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_Chaotic_Vortex.lua)

NPC candidates 209158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3300000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00266

**A comet** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_comet.lua)

NPC candidates 209123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00267

**A firestorm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_firestorm.lua)

NPC candidates 209124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00268

**A firestorm elemental** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_firestorm_elemental.lua)

NPC candidates 209005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00269

**A firestorm portal** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_firestorm_portal.lua)

NPC candidates 209122

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_firestorm_portal.lua#L3) figures, several, begins, inside, fiery • spawn2 A\_firestorm\_elemental · 209005, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T00270

**A hurricane** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_hurricane.lua)

NPC candidates 209125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00263

**a storm cloud** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/209160.lua)

NPC candidates 209160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 5000 |
| event\_timer · - | — | depop |
| event\_signal · - | — | CastSpell e.signal, NPC.ID |

## T00271

**A storm cloud** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_storm_cloud.lua)

NPC candidates 209130, 209160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00272

**A storm portal** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_storm_portal.lua)

NPC candidates 209034, 209159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_storm_portal.lua#L3) silhouettes, several, inside, begin, glows • spawn2 eq.ChooseRandom(209124, 209123, 209125, 209130), 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T00273

**A storm watcher** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/A_storm_watcher.lua)

NPC candidates 209113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4>5 | client and client.valid → NPC:CalculateDistance(client.X, client.Y, client.Z) \< 150 | AddToHateList client, 1 |

## T00274

**Agnarr the Storm Lord** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Agnarr_the_Storm_Lord.lua)

NPC candidates 209026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnGiant · - | — | unique\_spawn id, 0, 0, -1070, -1739, 2257, 64 |
| event\_combat · 23 | e.joined | [L24 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Agnarr_the_Storm_Lord.lua#L24) Agnarr, Storm, Lord, Fool, Giants, defeat, realm, hope, says · hunt, conflict, question • set\_timer "portals", 120000 • set\_timer "link", 45000 |
| event\_combat · 23>27 | e.joined → NPC.HPRatio \> 96 | set\_next\_hp\_event 75 • set\_timer "spawn", 3000 |
| event\_combat · 31 | otherwise | stop\_timer "portals" • stop\_timer "link" |
| event\_timer · 39>49 | e.timer == "link" → npc.valid and ADD\_TYPES\[npc.NPCTypeID\] and NPC.Target and NPC.Target.valid | AddToHateList NPC.Target, 100 |
| event\_timer · 58 | e.timer == "portals" | [L59 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Agnarr_the_Storm_Lord.lua#L59) Agnarr, causing, ripples, strikes, across, energy • signal A\_storm\_portal · 209034, 1 |
| event\_timer · 58>62 | e.timer == "portals" → NPC.HPRatio \< 25 | set\_timer "portals", 60000 |
| event\_timer · 58>65 | e.timer == "portals" → NPC.HPRatio \< 50 | set\_timer "portals", 90000 |
| event\_timer · 69 | e.timer == "spawn" | stop\_timer e.timer • SpawnGiant SpawnGiant JOLUR\_TYPE |
| event\_hp · 77 | e.hp\_event == 75 | set\_next\_hp\_event 50 • SpawnGiant SpawnGiant EKIL\_TYPE |
| event\_hp · 81 | e.hp\_event == 50 | set\_next\_hp\_event 25 • SpawnGiant SpawnGiant OLJIN\_TYPE |
| event\_hp · 85 | e.hp\_event == 25 | SpawnGiant SpawnGiant HIBDIN\_TYPE |
| event\_death\_complete · - | — | spawn2 Karana · KARANA\_TYPE, 0, 0, -477, -1758, 2355, 192 |
| event\_death\_complete · - | — | signal Karana · KARANA\_TYPE, e.killer.ID |

## T00275

**AirTrapSpawner** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/AirTrapSpawner.lua)

NPC candidates 209085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/AirTrapSpawner.lua#L4) Storm, clouds, gather, begin, head · request • set\_timer "cast", 5500 |
| event\_timer · 11>18 | e.timer == "cast" → math.random(100) \> chance | [L19 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/AirTrapSpawner.lua#L19) harmlessly, clouds, storm, pass |
| event\_timer · 11>20 | e.timer == "cast" → otherwise | spawn2 a\_storm\_cloud · 209160, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • signal a\_storm\_cloud · 209160, 1049 |
| event\_timer · 11 | e.timer == "cast" | depop\_with\_timer |

## T00276

**An animated meteor** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/An_animated_meteor.lua)

NPC candidates 209138

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00260

**Askr the Lost** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/%23%23Askr_the_Lost.lua)

NPC candidates 209052

**Inputs** · hail / what storm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/%23%23Askr_the_Lost.lua#L3) \[Storm\] · Bastion, Torden, Rainkeeper, Storm, coalesced, dangerous, tormented, controls, restless · directions, gratitude · variable |
| event\_say · 5 | e.message:findi("what storm") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/%23%23Askr_the_Lost.lua#L6) Karana, Chaos, Rainkeeper, Karana's, assistance, embodiment, conscious, blessing, tortured • unique\_spawn A\_Chaotic\_Vortex · 209158, 0, 0, -1110, -1735, 1740, 0 |
| event\_spawn · - | — | set\_timer "depop", 3300000 |
| event\_timer · 16 | e.timer == "depop" | depop |

## T00261

**Askr the Lost** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/%23Askr_the_Lost.lua)

NPC candidates 209052

**Inputs** · hail / transport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/%23Askr_the_Lost.lua#L3) \[transport / next level of Torden\] · Evynd, Agnarr's, Torden, lieutenants, progressed, difficult, transport, greatest · gratitude |
| event\_say · 5 | e.message:findi("transport") | MovePC 209, -880, -1787, 1729, 192\*2 |
| event\_spawn · - | — | set\_timer "depop", 3300000 |
| event\_timer · 19 | e.timer == "depop" | depop |

## T00277

**Askr the Lost** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Askr_the_Lost.lua)

NPC candidates 209052

**Inputs** · hail / slumber / gain entrance / courtyard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Askr_the_Lost.lua#L4) \[slumber\] · Karana, Rainkeeper, corpses, quietly, slumber, begins, failed · directions |
| event\_say · 6 | e.message:findi("slumber") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Askr_the_Lost.lua#L7) \[gain entrance\] · Rainkeeper, Torden, clairvoyance, dreamscapes, meditations, meditation, besieged · variable |
| event\_say · 9 | e.message:findi("gain entrance") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Askr_the_Lost.lua#L10) \[courtyard\] · Torden, Bastion, collective, sandstorms, blizzards, courtyard, lightning · request, directions |
| event\_say · 12 | e.message:findi("courtyard") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Askr_the_Lost.lua#L13) Torden, Rainkeeper, stronghold, courtyard, strongest, unbridled, control · variable |

## T00278

**Auliffe Chaoswind** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Auliffe_Chaoswind.lua)

NPC candidates 209059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "leash", 30000 |
| event\_combat · 4 | otherwise | stop\_timer "leash" |

## T00279

**Brynju Thunderclap** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Brynju_Thunderclap.lua)

NPC candidates 209016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "leash", 30000 |
| event\_combat · 4 | otherwise | stop\_timer "leash" |

## T00280

**EarthTrapSpawner** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/EarthTrapSpawner.lua)

NPC candidates 209094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/EarthTrapSpawner.lua#L4) Storm, clouds, gather, begin, head · request • set\_timer "cast", 5500 |
| event\_timer · 11>18 | e.timer == "cast" → math.random(100) \> chance | [L19 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/EarthTrapSpawner.lua#L19) harmlessly, clouds, storm, pass |
| event\_timer · 11>20 | e.timer == "cast" → otherwise | spawn2 a\_storm\_cloud · 209160, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • signal a\_storm\_cloud · 209160, 1031 |
| event\_timer · 11 | e.timer == "cast" | depop\_with\_timer |

## T00262

**Eindride Icestorm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/209060.lua)

NPC candidates 209060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "leash", 30000 |
| event\_combat · 4 | otherwise | stop\_timer "leash" |

## T00281

**Emmerik Skyfury** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Emmerik_Skyfury.lua)

NPC candidates 209053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Emmerik_Skyfury.lua#L3) Emmerik, gestures, calling, meteors, toward • set\_timer "portals", 120000 |
| event\_combat · 5 | otherwise | stop\_timer "portals" |
| event\_death\_complete · - | — | spawn2 ##Askr\_the\_Lost · 209157, 0, 0, -1065, -1733, 1727, 192 |
| event\_death\_complete · - | — | depop\_all 209156 |
| event\_timer · 16 | e.timer == "portals" | [L17 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Emmerik_Skyfury.lua#L17) Emmerik, portals, energy, raises, strike, above • signal A\_celestial\_portal · 209102, 1 |
| event\_timer · 16>20 | e.timer == "portals" → NPC.HPRatio \< 25 | set\_timer "portals", 60000 |
| event\_timer · 16>23 | e.timer == "portals" → NPC.HPRatio \< 50 | set\_timer "portals", 90000 |

## T00282

**Evynd Firestorm** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Evynd_Firestorm.lua)

NPC candidates 209054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Evynd_Firestorm.lua#L3) Evynd, Firestorm, consume, flames, says • set\_timer "portals", 120000 |
| event\_combat · 5 | otherwise | stop\_timer "portals" |
| event\_death\_complete · - | — | spawn2 #Askr\_the\_Lost · 209156, 0, 0, -1123, -1732, 1269, 64 |
| event\_timer · 15 | e.timer == "portals" | [L16 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Evynd_Firestorm.lua#L16) Evynd, firestorm, blazing, calling, portals, hands • signal A\_firestorm\_portal · 209122, 1 |

## T00283

**FireTrapSpawner** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/FireTrapSpawner.lua)

NPC candidates 209092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/FireTrapSpawner.lua#L4) Storm, clouds, gather, begin, head · request • set\_timer "cast", 5500 |
| event\_timer · 11>18 | e.timer == "cast" → math.random(100) \> chance | [L19 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/FireTrapSpawner.lua#L19) harmlessly, clouds, storm, pass |
| event\_timer · 11>20 | e.timer == "cast" → otherwise | spawn2 a\_storm\_cloud · 209160, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • signal a\_storm\_cloud · 209160, eq.ChooseRandom(1024, 1025, 1026) |
| event\_timer · 11 | e.timer == "cast" | depop\_with\_timer |

## T00284

**Hrani** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Hrani.lua)

NPC candidates 209058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "tick", 6000 |
| event\_combat · 4 | otherwise | stop\_timer "tick" |
| event\_timer · 10>12 | e.timer == "tick" → npc and npc.valid and NPC.Target and NPC.Target.valid | AddToHateList NPC.Target, 1 |

## T00285

**Hundreds of** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Hundreds_of.lua)

NPC candidates 209089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Hundreds_of.lua#L3) funnel, storms, dance, feet, legs • depop\_with\_timer |

## T00286

**Iri** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Iri.lua)

NPC candidates 209057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "tick", 6000 |
| event\_combat · 4 | otherwise | stop\_timer "tick" |
| event\_timer · 10>12 | e.timer == "tick" → npc and npc.valid and NPC.Target and NPC.Target.valid | AddToHateList NPC.Target, 1 |

## T00287

**Karana** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Karana.lua)

NPC candidates 209136

**Inputs** · hail / follow the path of the Fallen / send me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3300000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 59>61 | ClientCanFlag(player) → e.message:findi("hail") | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Karana.lua#L62) Karana, Rainkeeper, Don't, Askr, Fallen, Defy, Pantheon, insignificant, champions, dangerous, unharmed, balance · directions, conflict, question · variable |
| event\_say · 59>64>68 | ClientCanFlag(player) → e.message:findi("follow the path of the Fallen") and flags \< FLAG\_LIMIT → karana == 3 | [L69 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Karana.lua#L69) Karana, Instead, Speak, language, unharmed, appears, arching, brewing · variable • [L71 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Karana.lua#L71) character, received, flag • set\_global "karana", "4", 5, "F" |
| event\_say · 59>64>68>74 | ClientCanFlag(player) → e.message:findi("follow the path of the Fallen") and flags \< FLAG\_LIMIT → karana == 3 → qglobals.cl\_karana | delete\_global "cl\_karana" |
| event\_say · 59>64>78 | ClientCanFlag(player) → e.message:findi("follow the path of the Fallen") and flags \< FLAG\_LIMIT → karana \< 3 and not qglobals.zebuxoruk | [L79 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Karana.lua#L79) Karana, Speak, brewing, mortals, quietly, begins, choice • [L81 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Karana.lua#L81) checklist, received, flag • set\_global "cl\_karana", "1", 5, "F" |
| event\_say · 59>85 | ClientCanFlag(player) → e.message:findi("send me") | [L86 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Karana.lua#L86) Askr, Rainkeeper's, incredible, unfamiliar, envelopes, remember, pelting |

## T00288

**Kuanbyr Hailstorm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Kuanbyr_Hailstorm.lua)

NPC candidates 209061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "tick", 6000 |
| event\_combat · 6 | otherwise | stop\_timer "tick" |
| event\_timer · 13>21 | e.timer == "tick" → npc and npc.valid and NPC.Target and NPC.Target.valid | AddToHateList NPC.Target, 1 |

## T00289

**Leistr** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Leistr.lua)

NPC candidates 209056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "tick", 6000 |
| event\_combat · 4 | otherwise | stop\_timer "tick" |
| event\_timer · 10>12 | e.timer == "tick" → npc and npc.valid and NPC.Target and NPC.Target.valid | AddToHateList NPC.Target, 1 |

## T00294

**player** · dialogue, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| AddRaid · - | — | FindRaid FindRaid e |
| AggroGargoyles · 74>78 | door\_id and door\_id == 51 → gargs == 1 | [L79 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/player.lua#L79) Magical, energies, shoot, body |
| AggroGargoyles · 74>81 | door\_id and door\_id == 51 → gargs == 2 | [L82 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/player.lua#L82) cracking, stones, hear |
| AggroGargoyles · - | — | signal A\_storm\_watcher · 209113, player.ID |
| MoveGroup · 97>101>102 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 116>122>124 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 137 | otherwise | MovePC zone, x, y, z, h\*2 |
| event\_click\_door · 155>157 | door\_id == 51 → NPC:GetItemIDAt(0) == 9433 | AddRaid AddRaid e |
| event\_click\_door · 155>161 | door\_id == 51 → FindRaid(e) or NPC:GetItemIDAt(0) == 9433 or NPC.GM | MovePC 209, -765, -1735, 1270, 192\*2 |
| event\_click\_door · 155>173 | door\_id == 51 → otherwise | AggroGargoyles AggroGargoyles NPC, door\_id |
| event\_click\_door · 177>179 | door\_id == 61 → NPC:GetItemIDAt(0) == 9425 or NPC.GM | MoveGroup MoveGroup 209, NPC, 100, 85, 145, 635, 64 |
| event\_click\_door · 183>185 | door\_id == 63 → NPC:GetItemIDAt(0) == 9425 or NPC.GM | MoveGroup MoveGroup 209, NPC, 100, -830, -865, 1375, 64 |
| event\_click\_door · 189>191 | door\_id == 65 → NPC:GetItemIDAt(0) == 9425 or NPC.GM | MoveGroup MoveGroup 209, NPC, 100, -350, -2200, 1955, 128 |
| event\_click\_door · 195>197 | door\_id == 67 → NPC:GetItemIDAt(0) == 9425 or NPC.GM | MoveGroup MoveGroup 209, NPC, 100, 150, -1220, 1120, 64 |
| event\_click\_merchant · 205 | e.merchant\_type\_id == 209158 | MovePC 209, -665, -1735, 2251, 192\*2 |

## T00290

**Small** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Small.lua)

NPC candidates 209088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Small.lua#L3) chamber, earth, enter, rocks, bits • depop\_with\_timer |

## T00291

**The hairs** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/The_hairs.lua)

NPC candidates 209100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/The_hairs.lua#L3) electricity, static, stand, body • depop\_with\_timer |

## T00292

**WaterTrapSpawner** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/WaterTrapSpawner.lua)

NPC candidates 209099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/WaterTrapSpawner.lua#L4) Storm, clouds, gather, begin, head · request • set\_timer "cast", 5500 |
| event\_timer · 11>18 | e.timer == "cast" → math.random(100) \> chance | [L19 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/WaterTrapSpawner.lua#L19) harmlessly, clouds, storm, pass |
| event\_timer · 11>20 | e.timer == "cast" → otherwise | spawn2 a\_storm\_cloud · 209160, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • signal a\_storm\_cloud · 209160, eq.ChooseRandom(1050, 1048, 1032) |
| event\_timer · 11 | e.timer == "cast" | depop\_with\_timer |

## T00293

**Your face** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Your_face.lua)

NPC candidates 209093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bothunder/Your_face.lua#L3) freezing, pelted, sleet, rain • depop\_with\_timer |


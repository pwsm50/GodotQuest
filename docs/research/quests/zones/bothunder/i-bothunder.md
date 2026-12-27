# Bastion of Thunder · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A celestial portal](#i00556) · [a comet](#i00554) · [a firestorm](#i00552) · [A firestorm portal](#i00557) · [a hurricane](#i00553) · [A Planar Projection](#i00555) · [a storm cloud](#i00548) · [a storm cloud](#i00549) · [a storm cloud](#i00550) · [a storm cloud](#i00551) · [A storm guardian](#i00544) · [A storm portal](#i00547) · [A storm portal](#i00558) · [A storm portal](#i00559) · [Agnarr the Storm Lord](#i00560) · [AirTrapSpawner](#i00561) · [Askr the Lost](#i00545) · [Askr the Lost](#i00546) · [Askr the Lost](#i00562) · [EarthTrapSpawner](#i00563) · [Ekil Thundercall](#i00564) · [Emmerik Skyfury](#i00565) · [Evynd Firestorm](#i00566) · [FireTrapSpawner](#i00567) · [Hibdin Cyclone](#i00568) · [Hundreds of](#i00569) · [Jolur Sandstorm](#i00570) · [Karana](#i00571) · [Kuanbyr Hailstorm](#i00572) · [Oljin Stormtide](#i00573) · [player](#i00578) · [Small](#i00574) · [The hairs](#i00575) · [WaterTrapSpawner](#i00576) · [Your face](#i00577)

## I00556

**A celestial portal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/A_celestial_portal.lua)

Empty file. No dialogue inferred.

## I00554

**a comet** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209126.lua)

NPC candidates 209126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 1200 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00552

**a firestorm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209124.lua)

NPC candidates 209124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 1200 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00557

**A firestorm portal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/A_firestorm_portal.lua)

Empty file. No dialogue inferred.

## I00553

**a hurricane** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209125.lua)

NPC candidates 209125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 1200 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00555

**A Planar Projection** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/A_Planar_Projection.lua)

Empty file. No dialogue inferred.

## I00548

**a storm cloud** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209086.lua)

NPC candidates 209086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roll", 4\*1000 |
| event\_timer · 6>8 | e.timer == "roll" → rand \<= 33 | [L9 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209086.lua#L9) harmlessly, clouds, storm, pass • depop |
| event\_timer · 6>11 | e.timer == "roll" → rand \> 33 and rand \<= 66 | CastSpell 1032, NPC.Target.ID |
| event\_timer · 6>13 | e.timer == "roll" → rand \> 66 and rand \<= 100 | depop |
| event\_cast · - | — | depop |

## I00549

**a storm cloud** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209107.lua)

NPC candidates 209107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 1200 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00550

**a storm cloud** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209122.lua)

NPC candidates 209122

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roll", 4\*1000 |
| event\_timer · 6>8 | e.timer == "roll" → rand \<= 50 | [L9 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209122.lua#L9) harmlessly, clouds, storm, pass |
| event\_timer · 6 | e.timer == "roll" | depop |

## I00551

**a storm cloud** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209123.lua)

NPC candidates 209123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roll", 4\*1000 |
| event\_timer · 6>8 | e.timer == "roll" → rand \<= 33 | [L9 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209123.lua#L9) harmlessly, clouds, storm, pass • depop |
| event\_timer · 6>11 | e.timer == "roll" → rand \> 33 and rand \<= 66 | CastSpell 1024, NPC.ID |
| event\_timer · 6>13 | e.timer == "roll" → rand \> 66 and rand \<= 100 | depop |
| event\_cast · - | — | depop |

## I00544

**A storm guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/%2523A_storm_guardian.lua)

Empty file. No dialogue inferred.

## I00547

**A storm portal** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209033.lua)

NPC candidates 209033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal==1 | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/209033.lua#L6) silhouettes, several, inside, begin, glows • spawn2 eq.ChooseRandom(209107,209124,209125,209126), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer 'agnarradds', 1 \* 1000 |
| event\_timer · 12 | e.timer == 'agnarradds' | signal Agnarr\_the\_Storm\_Lord · 209026, 1 • stop\_timer 'agnarradds' |

## I00558

**A storm portal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/A_storm_portal.lua)

Empty file. No dialogue inferred.

## I00559

**A storm portal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/A_storm_portal_.lua)

Empty file. No dialogue inferred.

## I00560

**Agnarr the Storm Lord** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Agnarr_the_Storm_Lord.lua)

NPC candidates 209026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 98 |
| event\_combat · 6 | e.joined | stop\_timer 'reset' • set\_timer 'agnarradds', 120 \* 1000 |
| event\_combat · 9 | otherwise | set\_timer 'reset', 300 \* 1000 • stop\_timer 'agnarradds' |
| event\_timer · 16 | e.timer == 'reset' | SetHP NPC.MaxHP • set\_next\_hp\_event 98 • stop\_timer 'reset' |
| event\_timer · 20 | e.timer == 'agnarrhelp' | help\_agnarr help\_agnarr e • stop\_timer 'agnarrhelp' |
| event\_timer · 23 | e.timer == 'agnarradds' | [L24 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Agnarr_the_Storm_Lord.lua#L24) Agnarr, causing, ripples, strikes, across, energy • signal A\_storm\_portal · 209033, 1 |
| event\_hp · 30 | e.hp\_event == 98 | unique\_spawn Jolur\_Sandstorm · 209115, 0, 0, -1082, -1740, 2251, 127 • set\_timer 'agnarrhelp', 1 \* 1000 • set\_next\_hp\_event 75 |
| event\_hp · 34 | e.hp\_event == 75 | unique\_spawn Hibdin\_Cyclone · 209104, 0, 0, -1082, -1740, 2251, 127 • set\_timer 'agnarrhelp', 1 \* 1000 • set\_next\_hp\_event 50 |
| event\_hp · 38 | e.hp\_event == 50 | unique\_spawn Ekil\_Thundercall · 209105, 0, 0, -1082, -1740, 2251, 127 • set\_timer 'agnarrhelp', 1 \* 1000 • set\_next\_hp\_event 25 |
| event\_hp · 42 | e.hp\_event == 25 | unique\_spawn Oljin\_Stormtide · 209106, 0, 0, -1082, -1740, 2251, 127 • set\_timer 'agnarrhelp', 1 \* 1000 |
| event\_death\_complete · - | — | unique\_spawn A\_Planar\_Projection · 209114, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | unique\_spawn Karana · 209108, 0, 0, -469, -1754, 2351.2, 395.2 |
| help\_agnarr · 56 | npc.valid and (npc.NPCTypeID == 209107 or npc.NPCTypeID == 209124 or npc.NPCTypeID == 209125 or npc.NPCTypeID == 209126 or npc.NPCTypeID == 209105 or npc.NPCTypeID == 209104 or npc.NPCTypeID == 209106 or npc.NPCTypeID == 209115) | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| event\_signal · 65 | e.signal==1 | set\_timer 'agnarrhelp', 1 \* 1000 |

## I00561

**AirTrapSpawner** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/AirTrapSpawner.lua)

NPC candidates 209085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/AirTrapSpawner.lua#L3) Storm, clouds, gather, begin, head · request • spawn2 a\_storm\_cloud · 209122, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I00545

**Askr the Lost** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/%2523Askr_the_Lost.lua)

Empty file. No dialogue inferred.

## I00546

**Askr the Lost** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/%2523Askr_the_Lost_.lua)

Empty file. No dialogue inferred.

## I00562

**Askr the Lost** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Askr_the_Lost.lua)

Empty file. No dialogue inferred.

## I00563

**EarthTrapSpawner** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/EarthTrapSpawner.lua)

NPC candidates 209094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/EarthTrapSpawner.lua#L3) Storm, clouds, gather, begin, head · request • spawn2 a\_storm\_cloud · 209122, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I00564

**Ekil Thundercall** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Ekil_Thundercall.lua)

NPC candidates 209105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 5400 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00565

**Emmerik Skyfury** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Emmerik_Skyfury.lua)

NPC candidates 209053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "Emmy\_Adds", 120 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "Emmy\_Adds" |
| event\_timer · 10 | e.timer == "Emmy\_Adds" | [L12 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Emmerik_Skyfury.lua#L12) Emmerik, portals, energy, raises, strike, above • signal A\_celestial\_portal · 209036, 1, 1 |
| event\_death\_complete · - | — | spawn2 #Askr\_the\_Lost\_ · 209102, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00566

**Evynd Firestorm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Evynd_Firestorm.lua)

NPC candidates 209054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "Evynd\_Adds", 120 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "Evynd\_Adds" |
| event\_timer · 10 | e.timer == "Evynd\_Adds" | [L12 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Evynd_Firestorm.lua#L12) Evynd, firestorm, blazing, calling, portals, hands • signal A\_firestorm\_portal · 209038, 1, 1 |
| event\_death\_complete · - | — | spawn2 #Askr\_the\_Lost · 209101, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00567

**FireTrapSpawner** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/FireTrapSpawner.lua)

NPC candidates 209092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/FireTrapSpawner.lua#L3) Storm, clouds, gather, begin, head · request • spawn2 a\_storm\_cloud · 209123, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I00568

**Hibdin Cyclone** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Hibdin_Cyclone.lua)

NPC candidates 209104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 5400 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00569

**Hundreds of** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Hundreds_of.lua)

NPC candidates 209089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Hundreds_of.lua#L3) funnel, storms, dance, feet, legs • depop\_with\_timer |

## I00570

**Jolur Sandstorm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Jolur_Sandstorm.lua)

NPC candidates 209115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 5400 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00571

**Karana** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Karana.lua)

Empty file. No dialogue inferred.

## I00572

**Kuanbyr Hailstorm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Kuanbyr_Hailstorm.lua)

NPC candidates 209061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | AddToHateList player, 1 • AddToHateList player, 1 • AddToHateList player, 1 |

## I00573

**Oljin Stormtide** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Oljin_Stormtide.lua)

NPC candidates 209106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 5400 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00578

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 36>40 | door\_id == 51 → NPC:Admin() \>= 80 and NPC.GM | PortIntoTower PortIntoTower NPC.X, NPC.Y, NPC.Z, 100, -765, -1735, 1270, 0, false |
| event\_click\_door · 36>42 | door\_id == 51 → NPC:HasItem(9433) | PortIntoTower PortIntoTower NPC.X, NPC.Y, NPC.Z, 100, -765, -1735, 1270, 0, false |
| event\_click\_door · 36>44 | door\_id == 51 → otherwise | SendGargoyles SendGargoyles 209024 |
| event\_click\_door · 48>54 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → NPC:HasItem(9425) | KeyRingAdd 9425 |
| event\_click\_door · 48>63>65 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 61 → key\_found | PortIntoTower PortIntoTower NPC.X, NPC.Y, NPC.Z, 50, 85, 145, 635, 128, true |
| event\_click\_door · 48>63>67 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 61 → otherwise | SendGargoyles SendGargoyles 209110 |
| event\_click\_door · 48>71>73 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 63 → key\_found | PortIntoTower PortIntoTower NPC.X, NPC.Y, NPC.Z, 50, -830, -865, 1375, 128, true |
| event\_click\_door · 48>71>75 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 63 → otherwise | SendGargoyles SendGargoyles 209111 |
| event\_click\_door · 48>79>81 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 65 → key\_found | PortIntoTower PortIntoTower NPC.X, NPC.Y, NPC.Z, 50, -350, -2200, 1955, 255, true |
| event\_click\_door · 48>79>83 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 65 → otherwise | SendGargoyles SendGargoyles 209112 |
| event\_click\_door · 48>87>89 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 67 → key\_found | PortIntoTower PortIntoTower NPC.X, NPC.Y, NPC.Z, 50, 150, -1220, 1120, 128, true |
| event\_click\_door · 48>87>91 | door\_id == 61 or door\_id == 63 or door\_id == 65 or door\_id == 67 → door\_id == 67 → otherwise | SendGargoyles SendGargoyles 209113 |
| SendGargoyles · 101>103 | npc\_list ~= nil → npc.NPCTypeID == npcid\_to\_aggro | AddToHateList client\_e.self, 1 |
| PortIntoTower · 114>118>122>125>127 | player\_list ~= nil → mob\_v.valid and mob\_v:IsClient() → client\_v.valid → raid\_group == nil or (not group\_only or (raid\_group ~= -1 and player\_list:GetGroupNumber(i) == raid\_group) or client\_v.ID == client\_e.self.ID) → client\_v:CalculateDistance(cur\_x, cur\_y, cur\_z) \<= distance | MovePC 209, dest\_x, dest\_y, dest\_z, dest\_h |
| PortIntoTower · 135 | otherwise | MovePC 209, dest\_x, dest\_y, dest\_z, dest\_h |

## I00574

**Small** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Small.lua)

NPC candidates 209088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Small.lua#L3) chamber, earth, enter, rocks, bits • depop\_with\_timer |

## I00575

**The hairs** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/The_hairs.lua)

NPC candidates 209100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/The_hairs.lua#L3) electricity, static, stand, body • depop\_with\_timer |

## I00576

**WaterTrapSpawner** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/WaterTrapSpawner.lua)

NPC candidates 209099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/WaterTrapSpawner.lua#L3) Storm, clouds, gather, begin, head · request • spawn2 a\_storm\_cloud · 209086, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I00577

**Your face** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Your_face.lua)

NPC candidates 209093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bothunder/Your_face.lua#L3) freezing, pelted, sleet, rain • depop\_with\_timer |


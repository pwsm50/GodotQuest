# The Crypt of Decay · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A fly swarm](#t00516) · [A maddening howl](#t00517) · [A musty smell](#t00518) · [A Planar Projection](#t00515) · [A sense of fear](#t00519) · [a swarming fly](#t00527) · [Abroan Drian](#t00505) · [An overwhelming](#t00520) · [Avhi Escron](#t00506) · [Bertox](#t00528) · [Bishop Toluwon](#t00507) · [Breddan Rutyl](#t00508) · [Carprin Deatharn](#t00509) · [Carprin Deatharn](#t00514) · [Chanting echoes](#t00521) · [Evil emanates](#t00522) · [Fran Prisoal](#t00510) · [High Priest Ultor Szanvon](#t00511) · [Paffa](#t00529) · [player](#t00530) · [Raex Pwodill](#t00512) · [Reanimated Reaver](#t00523) · [script init](#t00531) · [Tarkil Adan](#t00524) · [The remains](#t00525) · [Vindor Mawnil](#t00513) · [You hear](#t00526)

## T00516

**A fly swarm** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_fly_swarm.lua)

NPC candidates 200134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_fly_swarm.lua#L3) bloody, erupts, flesh, pile • spawn2 a\_swarming\_fly · 200254, 0, 0, x+math.random(-5, 5), y+math.random(-5, 5), z + 3, 0 • depop\_with\_timer |

## T00517

**A maddening howl** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_maddening_howl.lua)

NPC candidates 200029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_maddening_howl.lua#L3) surrounding, passages, echoes, down • depop\_with\_timer |

## T00518

**A musty smell** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_musty_smell.lua)

NPC candidates 200216

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_musty_smell.lua#L3) surrounds, darkened, depths, crypt, enter • depop\_with\_timer |

## T00515

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 58>60>68 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → fuirstel == 3 | [L69 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_Planar_Projection.lua#L69) Milyk, Fuirstel's, Bertoxxulous, Plane, Tranquility, opportunity, thoughts, brother, forever, enter · directions, gratitude • [L71 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_Planar_Projection.lua#L71) character, received, flag • set\_global "fuirstel", "4", 5, "F" |
| event\_say · 58>60>68>74 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → fuirstel == 3 → qglobals.cl\_bertox | delete\_global "cl\_bertox" |
| event\_say · 58>60>78 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → not qglobals.cl\_bertox and fuirstel \< 3 | [L79 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_Planar_Projection.lua#L79) Planar, Projection, Bertoxxulous, existence, flicker, joyous, seems, slain • [L80 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_Planar_Projection.lua#L80) checklist, received, flag • set\_global "cl\_bertox", "1", 5, "F" |

## T00519

**A sense of fear** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_sense_of_fear.lua)

NPC candidates 200219

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/A_sense_of_fear.lua#L3) deeper, travel, comes, crypt · directions • depop\_with\_timer |

## T00527

**a swarming fly** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/a_swarming_fly.lua)

NPC candidates 200254

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## T00505

**Abroan Drian** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Abroan_Drian.lua)

NPC candidates 200222

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 13 | s1 and s3 | [L15 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Abroan_Drian.lua#L15) Carprin, Deatharn, surrounding, vestiges, engulfs, scream, shield · standing • depop\_with\_timer 200007 • unique\_spawn #Carprin\_Deatharn · 200232, 0, 0, NPC.X, NPC.Y, NPC.Z + 3, NPC.Heading |
| event\_death\_complete · 17 | otherwise | signal #Breddan\_Rutyl · 200229, 2 • signal #Fran\_Prisoal · 200230, 2 |
| event\_spawn · - | — | set\_timer "depop", 800000 |
| event\_timer · - | — | depop |

## T00520

**An overwhelming** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/An_overwhelming.lua)

NPC candidates 200078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/An_overwhelming.lua#L3) assaults, closer, senses, stench, doom • depop\_with\_timer |

## T00506

**Avhi Escron** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Avhi_Escron.lua)

NPC candidates 200225

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnReavers · - | — | spawn2 Reanimated\_Reaver · 200259, 0, 0, coords\[1\], coords\[2\], -60, 128 |
| SpawnReavers · 12 | not noEmote | [L13 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Avhi_Escron.lua#L13) Maniacal, reanimated, laughter, ancient, freshly, reavers |
| event\_hate\_list · 18 | not e.joined and NPC.HP \> 0 | SpawnReavers SpawnReavers NPC |
| event\_spawn · - | — | set\_timer "depop", 11700000 |
| event\_spawn · - | — | SpawnReavers SpawnReavers NPC, true |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | [L41 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Avhi_Escron.lua#L41) Betrayer, desecrator, menacing, saying, storms, fools |
| event\_death\_complete · - | — | unique\_spawn #Bishop\_Toluwon · 200228, 0, 0, 258, 84, -70, 0 |

## T00528

**Bertox** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua)

NPC candidates 200016, 200195, 200226

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L26) thunders, bestial, squeak |
| file · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L27) thunders, bestial, squeak |
| file · - | — | [L28 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L28) flashes, vision, dark |
| file · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L29) buzzing, faint, heard |
| file · - | — | [L30 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L30) wailing, echoes |
| file · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L31) Chittering, heard |
| file · - | — | [L32 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L32) Chittering, heard |
| file · - | — | [L33 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L33) whispering, maddened, heard |
| ControllerTimer · 69 | e.timer == "start" | [L70 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L70) Suddenly, throughout, thunderous, footsteps, shuffling, carrying · conflict • StartSpawns StartSpawns |
| ControllerTimer · 75 | e.timer == "expire\_warning" | [L76 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L76) Dark, Time, whisper, coming, little, saying, voices |
| ControllerTimer · 78 | e.timer == "expire" | [L79 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L79) Harsh, Bertoxxulous, continues, laughter, powerful, summoned, minions • StopSpawns StopSpawns |
| ControllerTimer · - | — | stop\_timer e.timer |
| ControllerSignal · 88 | e.signal == 1 | set\_timer "expire", 7380000 • set\_timer "expire\_warning", 7080000 • set\_timer "start", 350000 |
| ControllerSignal · 94 | e.signal == 2 | stop\_timer "expire" • stop\_timer "expire\_warning" • StopSpawns StopSpawns |
| SpectreDeathComplete · - | — | signal PusEventController · CONTROLLER\_TYPE, 1 |
| SpectreDeathComplete · - | — | [L103 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L103) Crazed, Violaters, Lxanvom, Deeper, chanting, creature, laughter, standing, begins · trade |
| SpectreDeathComplete · - | — | spawn2 Summoner\_of\_Bertoxxulous · SUMMONER\_TYPE, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| StopSpawns · - | — | depop\_all SUMMONER\_TYPE |
| StopSpawns · - | — | depop\_all BERTOX\_TYPE |
| TrashDeathComplete · 132 | boss | [L134 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L134) King, Lxanvom, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned · variable • spawn2 boss\[1\], 0, 0, boss\[2\], boss\[3\], boss\[4\], boss\[5\] |
| TrashCombat · 140 | e.joined | stop\_timer "end\_loiter" |
| TrashCombat · 143 | math.random(1, 5) == 1 | set\_timer "end\_loiter", math.random(1, 300)\*1000 |
| TrashTimer · 150 | e.timer == "end\_loiter" | stop\_timer e.timer |
| TriggerBossDeathComplete · 167 | bossKills == 8 | [L169 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L169) Kings, Lxanvom, Meedo, Adan, Qezzin, Pzo, Bhaly, Four, Bertoxxulous, incantation, throughout, unsettling, corrupted, summoners • spawn2 boss\[1\], 0, 0, boss\[2\], boss\[3\], boss\[4\], boss\[5\] |
| TriggerBossDeathComplete · 176 | bossKills == 12 | [L177 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L177) Defilers, creature, decaying, faceless, handsome, sinister · conflict • spawn2 #Bertoxxulous · BERTOX\_TYPE, 58, 0, 0, 280, -243, 0 |
| BertoxDeathComplete · - | — | signal PusEventController · CONTROLLER\_TYPE, 2 |
| BertoxDeathComplete · - | — | [L184 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Bertox.lua#L184) Bertoxxulous, Suddenly, Torch, Lxanvom, Freedom, magnificent, shattering, defeated, throughs, bringer · gratitude |
| BertoxDeathComplete · - | — | spawn2 A\_Planar\_Projection · PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| BertoxDeathComplete · - | — | signal A\_Planar\_Projection · PROJECTION\_TYPE, e.killer.ID |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.death\_complete SPECTRE\_TYPE SpectreDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.death\_complete id TrashDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.combat id TrashCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.timer id TrashTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.waypoint\_arrive id TrashWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.death\_complete boss\[1\] TriggerBossDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Bertox" Event.death\_complete BERTOX\_TYPE BertoxDeathComplete |

## T00507

**Bishop Toluwon** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Bishop_Toluwon.lua)

NPC candidates 200228

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 11700000 |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | [L23 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Bishop_Toluwon.lua#L23) High, Priest, Raex, Vindor, Slay, Plaguebringer, generals, infidels, begins, demise, heard · hunt, directions |
| event\_death\_complete · - | — | unique\_spawn #High\_Priest\_Ultor\_Szanvon · 200245, 0, 0, 306, 318, -64, 128 |
| event\_death\_complete · - | — | unique\_spawn #Vindor\_Mawnil · 200261, 24, 0, 200, 294, -59, 0 |
| event\_death\_complete · - | — | unique\_spawn #Raex\_Pwodill · 200258, 25, 0, 496, 241, -74, 0 |

## T00508

**Breddan Rutyl** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Breddan_Rutyl.lua)

NPC candidates 200229

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 13 | s1 and s2 | [L15 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Breddan_Rutyl.lua#L15) Carprin, Deatharn, surrounding, vestiges, engulfs, scream, shield · standing • depop\_with\_timer 200007 • unique\_spawn #Carprin\_Deatharn · 200232, 0, 0, NPC.X, NPC.Y, NPC.Z + 3, NPC.Heading |
| event\_death\_complete · 17 | otherwise | signal #Abroan\_Drian · 200222, 3 • signal #Fran\_Prisoal · 200230, 3 |
| event\_spawn · - | — | set\_timer "depop", 800000 |
| event\_timer · - | — | depop |

## T00509

**Carprin Deatharn** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Carprin_Deatharn.lua)

NPC candidates 200007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 12300000 |
| event\_combat · 7 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 10 | otherwise | stop\_timer "drophate" |
| event\_death\_complete · - | — | [L17 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Carprin_Deatharn.lua#L17) Dark, corrupter, violating, laughter, menacing, entropy |
| event\_death\_complete · - | — | unique\_spawn #Avhi\_Escron · 200225, 0, 0, 405, 135, -54, 128 |
| event\_timer · 33 | e.timer == "depop" | depop |

## T00514

**Carprin Deatharn** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23_Carprin_Deatharn.lua)

NPC candidates 200007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | unique\_spawn #Breddan\_Rutyl · 200229, 0, 0, 382, -127, -62, 192 • unique\_spawn #Fran\_Prisoal · 200230, 0, 0, 364, -108, -62, 192 • unique\_spawn #Abroan\_Drian · 200222, 0, 0, 384, -94, -62, 192 • set\_timer "drophate", 1000 |
| event\_combat · 2>7 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 | [L8 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23_Carprin_Deatharn.lua#L8) Doremai, Peyunai, Rezgra, Yru, Zainweedi, Suddenly, Bertoxxulous, surrounding, shimmering, surrounds, channels, eternity |
| event\_combat · 2>7>9 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 → mob1.valid | AddToHateList player, 1 |
| event\_combat · 2>7>10 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 → mob2.valid | AddToHateList player, 1 |
| event\_combat · 2>7>11 | e.joined → math.abs(NPC.X - NPC.SpawnPointX) \< 1 and math.abs(NPC.Y - NPC.SpawnPointY) \< 1 → mob3.valid | AddToHateList player, 1 |
| event\_combat · 13 | otherwise | stop\_timer "drophate" |
| event\_combat · 13>21 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T00521

**Chanting echoes** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Chanting_echoes.lua)

NPC candidates 200220

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Chanting_echoes.lua#L3) carried, beyond, ritual, dark, room • depop\_with\_timer |

## T00522

**Evil emanates** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Evil_emanates.lua)

NPC candidates 200054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Evil_emanates.lua#L3) chapel, ahead • depop\_with\_timer |

## T00510

**Fran Prisoal** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Fran_Prisoal.lua)

NPC candidates 200230

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 13 | s2 and s3 | [L15 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Fran_Prisoal.lua#L15) Carprin, Deatharn, surrounding, vestiges, engulfs, scream, shield · standing • depop\_with\_timer 200007 • unique\_spawn #Carprin\_Deatharn · 200232, 0, 0, NPC.X, NPC.Y, NPC.Z + 3, NPC.Heading |
| event\_death\_complete · 17 | otherwise | signal #Abroan\_Drian · 200222, 1 • signal #Breddan\_Rutyl · 200229, 1 |
| event\_spawn · - | — | set\_timer "depop", 800000 |
| event\_timer · - | — | depop |

## T00511

**High Priest Ultor Szanvon** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23High_Priest_Ultor_Szanvon.lua)

NPC candidates 200245

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 11700000 |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | [L18 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23High_Priest_Ultor_Szanvon.lua#L18) Dead, High, Priests, Moments, Free, throughout, victorious, whispering, creatures, gibberish |
| event\_death\_complete · - | — | unique\_spawn Tarkil\_Adan · 200267, 0, 0, 309, 330, -72.122, 128 |
| event\_death\_complete · - | — | signal Tarkil\_Adan · 200267, e.killer.ID |

## T00529

**Paffa** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Paffa.lua)

NPC candidates 200218, 200020, 200252

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerTimer · 34 | e.timer == "wave" | GetBossMob GetBossMob • SpawnWave SpawnWave |
| ControllerTimer · 34>40 | e.timer == "wave" → not mob | stop\_timer e.timer |
| ControllerTimer · 34>47 | e.timer == "wave" → wave == 3 | [L49 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Paffa.lua#L49) Banord, maddened, prepares, attack, scream, heard · conflict • set\_timer "depop", 2400000 • unique\_spawn #Overlord\_Banord\_Paffa · OVERLORD\_TYPE, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading • depop\_with\_timer BANORD\_TYPE |
| ControllerTimer · 34>53 | e.timer == "wave" → otherwise | [L54 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Paffa.lua#L54) Banord, minions, attack, crazed, echoes, calls · conflict |
| ControllerTimer · 58 | e.timer == "depop" | [L65 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Paffa.lua#L65) Banord, strength, mocking, settles, begins, laugh • stop\_timer e.timer • GetBossMob GetBossMob • depop\_all OVERLORD\_TYPE • StopEvent StopEvent |
| ControllerSignal · - | — | GetBossMob GetBossMob |
| ControllerSignal · - | — | set\_timer "wave", 234000 |
| ControllerSignal · - | — | [L81 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/encounters/Paffa.lua#L81) Banord, Puslings, Wretched, throughout, bellows, twisted, master, saying |
| BanordSpawn · - | — | set\_proximity 75, 180, -475, -390, -100, 0 |
| BanordEnter · - | — | signal PusEventStarter · CONTROLLER\_TYPE, 1 |
| SpawnWave · - | — | spawn2 t, 0, 0, l\[1\], l\[2\], l\[3\], l\[4\] |
| StopEvent · - | — | depop\_all CORRUPTED\_TYPE |
| StopEvent · - | — | depop\_all FOUL\_TYPE |
| StopEvent · - | — | stop\_timer "wave", eq.get\_entity\_list():GetMobByNpcTypeID(CONTROLLER\_TYPE) |
| event\_encounter\_load · - | — | register\_npc\_event "Paffa" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Paffa" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Paffa" Event.spawn BANORD\_TYPE BanordSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Paffa" Event.enter BANORD\_TYPE BanordEnter |
| event\_encounter\_load · - | — | register\_npc\_event "Paffa" Event.death\_complete OVERLORD\_TYPE StopEvent |

## T00530

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 4>7 | id == 7 → qglobals.bertox\_key | MovePC 200, 0, -16, -290, 128\*2 |

## T00512

**Raex Pwodill** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Raex_Pwodill.lua)

NPC candidates 200258

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 9900000 |
| event\_timer · - | — | depop |
| event\_death\_complete · 19>23 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(200261) → hp and hp.valid | set\_timer "depop", 11700000, hp |

## T00523

**Reanimated Reaver** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Reanimated_Reaver.lua)

NPC candidates 200259

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1500000 |
| event\_timer · - | — | depop |

## T00531

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Bertox" |
| file · - | — | load\_encounter "Paffa" |

## T00524

**Tarkil Adan** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Tarkil_Adan.lua)

NPC candidates 200267

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_say · 65>67>69 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.bertox\_key and keys \< MAX\_KEYS | [L71 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Tarkil_Adan.lua#L71) Tarkil, Adan, Lxanvom, whimpering, creature, entrance, fragment, tortured · directions • [L73 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/Tarkil_Adan.lua#L73) character, received, flag • set\_global "bertox\_key", "1", 5, "F" |

## T00525

**The remains** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/The_remains.lua)

NPC candidates 200027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/The_remains.lua#L3) sacrifice, littered, across, altar, fresh • depop\_with\_timer |

## T00513

**Vindor Mawnil** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/%23Vindor_Mawnil.lua)

NPC candidates 200261

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 9900000 |
| event\_timer · - | — | depop |
| event\_death\_complete · 19>23 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(200258) → hp and hp.valid | set\_timer "depop", 11700000, hp |

## T00526

**You hear** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/You_hear.lua)

NPC candidates 200217

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/codecay/You_hear.lua#L3) chittering, maddened, rapid, near, rats • depop\_with\_timer |


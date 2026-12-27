# Dragon Necropolis · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t02439) · [a dragon construct](#t02434) · [a ghostly presence](#t02435) · [a nest](#t02448) · [a Paebala rebel](#t02446) · [a Paebala Spirit Talker](#t02445) · [a Paebala warrior](#t02447) · [a phase spider](#t02436) · [a pile of bones](#t02449) · [a swarming beetle](#t02450) · [an amorphous mass](#t02437) · [an amorphous mass](#t02438) · [an amorphous mass](#t02440) · [an escaped worker](#t02451) · [an out of phase spider](#t02452) · [Garzicor-s Corpse](#t02430) · [Garzicor-s Wraith](#t02431) · [Jaled Dar-s shade](#t02441) · [Neb](#t02442) · [Pierre](#t02443) · [Spirit of Garzicor](#t02432) · [Spirit of Garzicor](#t02433) · [Zlandicar](#t02444)

## T02439

**** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua)

NPC candidates 123229

**Inputs** · hail / Remember, Garzicor / you are one but two

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "proxsay", 2000 |
| event\_proximity\_say · 14 | e.message:findi("hail") and player.GM | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L15) variable |
| event\_proximity\_say · 17 | e.message:findi("Remember, Garzicor") | set\_timer "pause", 60000 |
| event\_proximity\_say · 20 | e.message:findi("you are one but two") | unique\_spawn #a\_ghostly\_presence · 123000, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_timer · 27 | e.timer == "pause" | stop\_timer "pause" • set\_timer "help", 6000 |
| event\_timer · 31 | e.timer == "proxsay" | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25 • stop\_timer "proxsay" |
| event\_timer · 38>40 | e.timer == "help" → musthelp == 1 | [L41 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L41) See source |
| event\_timer · 38>42 | e.timer == "help" → musthelp == 2 | [L43 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L43) home |
| event\_timer · 38>44 | e.timer == "help" → musthelp == 3 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L45) vengeance |
| event\_timer · 38>46 | e.timer == "help" → musthelp == 4 | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L47) Veeshan, awaits |
| event\_timer · 38>48 | e.timer == "help" → musthelp == 5 | [L49 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L49) Kromzek, made · trade |
| event\_timer · 38>50 | e.timer == "help" → musthelp == 6 | [L51 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L51) tired |
| event\_timer · 38>52 | e.timer == "help" → musthelp == 7 | [L53 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L53) Time |
| event\_timer · 38>54 | e.timer == "help" → musthelp == 8 | [L55 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L55) Blood, shed · conflict |
| event\_timer · 38>56 | e.timer == "help" → musthelp == 9 | [L57 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L57) Home |
| event\_timer · 38>58 | e.timer == "help" → musthelp == 10 | [L59 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L59) Vengeance |
| event\_timer · 38>60 | e.timer == "help" → musthelp == 11 | [L61 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L61) Home |
| event\_timer · 38>62 | e.timer == "help" → musthelp == 12 | [L63 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L63) Vengeance |
| event\_timer · 38>64 | e.timer == "help" → musthelp == 13 | [L65 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L65) See source |
| event\_timer · 38>66 | e.timer == "help" → musthelp == 14 | [L68 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123229.lua#L68) sorry • stop\_timer "help" • depop\_with\_timer |

## T02434

**a dragon construct** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23a_dragon_construct.lua)

NPC candidates 123023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · - | — | depop |

## T02435

**a ghostly presence** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23a_ghostly_presence.lua)

NPC candidates 123000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_trade · 8 | Vial of Kromzek blood #2063 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23a_ghostly_presence.lua#L9) Graaahhhh, immediately, animation, discarded, spattered, suspended · conflict • AddToHateList player, 1 • spawn2 #Garzicor\`s\_Corpse · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T02448

**a nest** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_nest.lua)

NPC candidates 123163

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_nest.lua#L5) loosing, erupts, swarm • depop\_with\_timer |
| event\_combat · 4>7 | e.joined → bug == 3 | AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X-2, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X+2, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X, NPC.Y-2, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X, NPC.Y+2, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |
| event\_combat · 4>14 | e.joined → bug == 2 | AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X-2, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X+2, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X, NPC.Y-2, NPC.Z, NPC.Heading |
| event\_combat · 4>19 | e.joined → otherwise | AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X-2, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_swarming\_beetle · 123024, 0, 0, NPC.X+2, NPC.Y, NPC.Z, NPC.Heading |

## T02446

**a Paebala rebel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_Paebala_rebel.lua)

NPC candidates 123106

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_Paebala_rebel.lua#L3) Chita, Neb |

## T02445

**a Paebala Spirit Talker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_Paebala_Spirit_Talker.lua)

NPC candidates 123025, 123068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_Paebala_Spirit_Talker.lua#L3) Chita, Neb |

## T02447

**a Paebala warrior** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_Paebala_warrior.lua)

NPC candidates 123052, 123235

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_Paebala_warrior.lua#L3) Chita, Neb |

## T02436

**a phase spider** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23a_phase_spider.lua)

NPC candidates 123014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 5400000 |
| event\_timer · - | — | depop |

## T02449

**a pile of bones** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_pile_of_bones.lua)

NPC candidates 123220

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | AddToHateList player, 1 • spawn2 #a\_dragon\_construct · 123023, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T02450

**a swarming beetle** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/a_swarming_beetle.lua)

NPC candidates 123024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · - | — | depop |

## T02437

**an amorphous mass** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123026.lua)

NPC candidates 123026

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123026.lua#L3) presence, aware • attack player.Name |
| event\_death\_complete · - | — | spawn2 an\_amorphous\_mass · 123231, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 an\_amorphous\_mass · 123231, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |

## T02438

**an amorphous mass** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123033.lua)

NPC candidates 123033

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123033.lua#L3) presence, aware • attack player.Name |
| event\_death\_complete · 9 | math.random(2) == 2 | spawn2 an\_amorphous\_mass · 123026, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_amorphous\_mass · 123026, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 12 | otherwise | spawn2 an\_amorphous\_mass · 123026, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02440

**an amorphous mass** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/123231.lua)

NPC candidates 123231

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 an\_amorphous\_mass · 123027, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02451

**an escaped worker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/an_escaped_worker.lua)

NPC candidates 123107

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/an_escaped_worker.lua#L3) Chita, Neb |

## T02452

**an out of phase spider** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/an_out_of_phase_spider.lua)

NPC candidates 123119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 55, xloc + 55, yloc - 55, yloc + 55 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/an_out_of_phase_spider.lua#L9) phases |
| event\_enter · - | — | spawn2 #a\_phase\_spider · 123022, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T02430

**Garzicor-s Corpse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23Garzicor-s_Corpse.lua)

NPC candidates 123001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 #Garzicor\`s\_Wraith · 123002, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02431

**Garzicor-s Wraith** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23Garzicor-s_Wraith.lua)

NPC candidates 123002, 999214

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Spirit\_of\_Garzicor · 123003, 0, 0, 983, 1518, -124, 0 |
| event\_death\_complete · - | — | spawn2 #Spirit\_of\_Garzicor\_ · 123004, 0, 0, 1045, 1433, -106, 0 |

## T02441

**Jaled Dar-s shade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua)

NPC candidates 123011

**Inputs** · hail / aid you / sleeper / task / talisman / treasure / barrier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L2) Trakanon, betrayed, friend |
| file · - | — | [L3 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L3) Harla, Phara, cold, dark |
| file · - | — | [L4 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L4) Somebody, awakened, listen, wrong |
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L5) Zlandicar, always, ignore, listen, talk |
| event\_spawn · - | — | set\_timer "zoneshout", 2400000 |
| event\_spawn · - | — | set\_timer "depop", 48 \* 60 \* 60 \* 1000 |
| event\_timer · 17>18 | e.timer == "zoneshout" → not NPC:IsEngaged() and SHOUTS\[nextShout\] | [L19 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L19) variable |
| event\_timer · 26 | e.timer == "depop" | depop\_with\_timer |
| event\_say · 32 | e.message:findi("hail") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L33) Mortal, revenge, rest |
| event\_say · 34 | e.message:findi("aid you") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L35) Sleeper, Norrath, salvation, jealousy, terrible, clearly, mistake |
| event\_say · 36 | e.message:findi("sleeper") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L37) Kerafyrm, accomplish, imprisoned, timeless, release, slumber |
| event\_say · 38 | e.message:findi("task") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L39) First, Brood, Priceless, Sleeper, participated, talismans, treasures, ceremony, invested |
| event\_say · 40 | e.message:findi("talisman") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L41) Sontalak, Lendiniara, Klandicar, Yelinak, Zlandicar, talismans, involved, talisman, sealing, unlock · request |
| event\_say · 42 | e.message:findi("treasure") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L43) Weapons, Sleeper, treasure, barrier, slumber, inside, remove |
| event\_say · 44 | e.message:findi("barrier") | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L45) Four, Sleeper, Skyshrine, brightest, treasures, energies, maintain, position · hunt, directions |
| event\_trade · 52 | Shard of Hsagra's Talisman #9296 or Klandicar's Talisman #27255 or Sontalak's Talisman #27256 or Zlandicar's Talisman #27258 or Lendiniara's Talisman #27259 or item\_lib.check\_turn\_i | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Jaled_Dar-s_shade.lua#L58) Seek, Eastern, Wastes, Veeshan's, Peak, Haha, different, entered, domain, dragon, statue · directions, gratitude, question • QuestReward Sleeper's Key #27265 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02442

**Neb** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua)

NPC candidates 123045

**Inputs** · hail / chetari / zlandicar / help / vaniki / paebala / goo

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L3) Chika, Paebala, Neb'ri, Neb, Aknila, Start, Nish, Chetari, Avoid, trouble, valkuta, kill, skas, vena · hunt |
| event\_say · 4 | e.message:findi("chetari") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L5) Rika, Chetari, Zlandicar, Asila, Paebala, Canti, Mishi, Villi, Wilta, powerful, revolted, sharpest, bidding, enslave · conflict |
| event\_say · 6 | e.message:findi("zlandicar") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L7) Ika, Zlandicar, Maka, Veeshan, Ifa, drikinava, drikinavi, children, dragons, outcast |
| event\_say · 8 | e.message:findi("help") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L9) Aakaka, Vala, Vaniki, Zlandicar, Moaka, Neb'ri, Paebala, Neb, rejoice, mitika, reward, strong, vanava · hunt, gratitude |
| event\_say · 10 | e.message:findi("vaniki") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L11) Vaniki, Bantaka, Zlandicar, Paebala, Vasu, Chetari, approach, boredom, morka, witch, born · conflict |
| event\_say · 12 | e.message:findi("paebala") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L13) Ika, Paebala, Toku, Whana, Chetari, chelaki, nealopa, breeds, ratmen, valato |
| event\_say · 14 | e.message:findi("goo") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L15) Unana, Paebala, Chetari, Moaka, Slani, Ogoo, Isak, Makari, Yiyiyiyieh, Neb'ta, Hahaha, Neb, everything, volunteer · gratitude, question |
| event\_trade · 22 | Vaniki's Heart #26033 + Zlandicar's Heart #26009 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Neb.lua#L23) Ika, Paebala, Neb, Misu, Vaniki, Zlandicar, Chetari, Mika, Neb's, fighting, conquer, joyful, skasha, skashi · request, conflict • Faction Paebala #463 100 • Faction Chetari #462 -10 • Faction Zlandicar #464 -10 • QuestReward Jaled Dar's Tomb Key #28060 + Neb's Warbone #26040 · exp 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02443

**Pierre** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Pierre.lua)

NPC candidates 123028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Pierre.lua#L3) Chita, Neb |

## T02432

**Spirit of Garzicor** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23Spirit_of_Garzicor.lua)

NPC candidates 123003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_trade · 8 | Flawless Diamond #25814 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23Spirit_of_Garzicor.lua#L9) Slowly, Soon, desperately, fanaticism, whirlpool, flawless, remnants • QuestReward Blackened Diamond #2090 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T02433

**Spirit of Garzicor** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23Spirit_of_Garzicor_.lua)

NPC candidates 123004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_trade · 8 | Flawless Diamond #25814 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/%23Spirit_of_Garzicor_.lua#L9) clutches, vanishes, ghostly, nothing, quickly · standing • QuestReward Gold Tinted Diamond #2091 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T02444

**Zlandicar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua)

NPC candidates 123115

**Inputs** · hail / Jaled / key / task \| neb / harla / claws of veeshan / vaniki

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L4) Hmm, defenses, watching, further, thought, future · directions, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("Jaled") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L10) Jaled, Dar, incessant, disturbs, yourself, arrange, dragons · standing |
| event\_say · 8>11 | e.message:findi("Jaled") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("key") → player:GetFactionValue(NPC) \>= -100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L16) Nothing, Jaled, Dar, willing, barred, become, realm, talk · question |
| event\_say · 14>17 | e.message:findi("key") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("task") or e.message:findi("neb") → player:GetFactionValue(NPC) \>= -100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L22) Chetari, Paebala, Neb, Necropolis, Neb's, Jaled, Dar's, assaulting, difficulty, preventing, affecting, followers · request |
| event\_say · 20>23 | e.message:findi("task") or e.message:findi("neb") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("harla") → player:GetFactionValue(NPC) \>= -100 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L28) Jaled, Dar, Chetari, Harla, digesting, captured, mentions, recently, called |
| event\_say · 26>29 | e.message:findi("harla") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("claws of veeshan") → player:GetFactionValue(NPC) \>= -100 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L34) Claws, Veeshan, Necropolis, Fools, delicious, tradition, complain, dragons, course · conflict, question |
| event\_say · 32>35 | e.message:findi("claws of veeshan") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 38>39 | e.message:findi("vaniki") → player:GetFactionValue(NPC) \>= -100 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L40) Vaniki, Chetari, Paebala, creations, bringing, stronger, uplifted, cousins |
| event\_say · 38>41 | e.message:findi("vaniki") → otherwise | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L42) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 50 | player:GetFactionValue(NPC) \>= -100 and Neb's head #26010 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/necropolis/Zlandicar.lua#L51) Excellent, Jaled, Dar, prattling, bother, leave, fool, work · standing, conflict • Faction Zlandicar #464 500 • Faction Claws of Veeshan #430 -50 • Faction Chetari #462 50 • Faction Ring of Scale #304 -50 • QuestReward Jaled Dar's Tomb Key #28060 · XP 250000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


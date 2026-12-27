# Plane of Nightmares · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a blighted treant](#t03195) · [a corrupt treant](#t03196) · [a foreboding tree](#t03197) · [a rapacious hatchling](#t03198) · [a voracious hatchling](#t03199) · [Aid Eino](#t03187) · [an abhorrent hatchling](#t03200) · [Deyid the Twisted](#t03181) · [EinoInvisDay](#t03188) · [EinoInvisNight](#t03189) · [Hatchling](#t03190) · [Hobgoblin Anguish Lord](#t03182) · [Maze](#t03201) · [Mujaki](#t03202) · [player](#t03203) · [script init](#t03204) · [Seilaen](#t03191) · [Terror Matriarch](#t03183) · [The Bullyrag Bat](#t03184) · [The Dreamkeeper](#t03192) · [The Fearsome Hobgoblin](#t03185) · [The Painwrack Hobgoblin](#t03186) · [Untel-Dak](#t03193) · [Vhaksiz the Shade](#t03194)

## T03195

**a blighted treant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/a_blighted_treant.lua)

NPC candidates 204459

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 100000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T03196

**a corrupt treant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/a_corrupt_treant.lua)

NPC candidates 204460

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 100000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T03197

**a foreboding tree** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/a_foreboding_tree.lua)

NPC candidates 204484

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | e.signal == 1 | SetAppearance 3 • set\_timer "depop", 3600000 |
| event\_timer · 12 | e.timer == "depop" | depop |

## T03198

**a rapacious hatchling** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/a_rapacious_hatchling.lua)

NPC candidates 204469

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T03199

**a voracious hatchling** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/a_voracious_hatchling.lua)

NPC candidates 204474

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T03187

**Aid Eino** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua)

NPC candidates 204467

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L14) Kerasha, Sometimes, carefully, dangerous, research, desires, shadows · directions, warning |
| event\_spawn · - | — | set\_timer "setrespawn", 1000 |
| event\_timer · 20 | e.timer == "setrespawn" | stop\_timer "setrespawn" • SetTimer 2160000 |
| event\_timer · 23 | e.timer == "depop" | depop |
| event\_waypoint\_arrive · 30 | e.wp == 2 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L31) Vile, Beasts, detected, presence, dreams, evil, sway • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 992, -1083, 213, 106 • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 1053, -1147, 216, 216 • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 971, -1124, 212, 60 • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 1071, -1101, 215, 179 |
| event\_waypoint\_arrive · 37 | e.wp == 3 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L38) Even, werewolves, always, fiends, hated, fear • spawn2 a\_nightstalker · NIGHTSTALKER\_TYPE, 0, 0, 586, -1625, 209.664, 172 • spawn2 a\_nightstalker · NIGHTSTALKER\_TYPE, 0, 0, 532, -1583, 208, 123 |
| event\_waypoint\_arrive · 42 | e.wp == 4 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L43) Break, nightmares, yourself, blocks, chased, defend · question • spawn2 a\_hobgoblin · HOBGOBLIN\_TYPE, 0, 0, 524, -611, 213, 98 • spawn2 a\_hobgoblin · HOBGOBLIN\_TYPE, 0, 0, 505, -674, 213, 53 • spawn2 a\_hobgoblin · HOBGOBLIN\_TYPE, 0, 0, 552, -722, 211, 8 • spawn2 a\_hobgoblin · HOBGOBLIN\_TYPE, 0, 0, 624, -694, 212, 214 • spawn2 a\_hobgoblin · HOBGOBLIN\_TYPE, 0, 0, 589, -631, 217, 157 |
| event\_waypoint\_arrive · 50 | e.wp == 6 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L51) Something, Cast, Fear, Keeper, trepidations, defeat, aside, knows, evil · hunt • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 492, 659, 212, 56 • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 576, 597, 212, 7 • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 677, 652, 215, 202 • spawn2 a\_tortured\_banshee · BANSHEE\_TYPE, 0, 0, 604, 767, 211, 134 • spawn2 eq.ChooseRandom(TREMULOUS\_BAT\_TYPE, TREMULOUS\_BAT\_TYPE, TERROR\_BAT\_TYPE, TORMENT\_BAT\_TYPE), 0, 0, 527, 610, 213, 31 • spawn2 eq.ChooseRandom(TREMULOUS\_BAT\_TYPE, TREMULOUS\_BAT\_TYPE, TERROR\_BAT\_TYPE, TORMENT\_BAT\_TYPE), 0, 0, 627, 602, 214, 236 • spawn2 eq.ChooseRandom(TREMULOUS\_BAT\_TYPE, TREMULOUS\_BAT\_TYPE, TERROR\_BAT\_TYPE, TORMENT\_BAT\_TYPE), 0, 0, 650, 732, 210, 161 • spawn2 eq.ChooseRandom(TREMULOUS\_BAT\_TYPE, TREMULOUS\_BAT\_TYPE, TERROR\_BAT\_TYPE, TORMENT\_BAT\_TYPE), 0, 0, 538, 719, 209, 91 |
| event\_waypoint\_arrive · 61 | e.wp == 7 | SetAppearance 1 |
| event\_waypoint\_arrive · 64 | e.wp == 8 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L65) Spew, Dispatch, dreams, itself, longer, fiend, shows • unique\_spawn The\_Dreamkeeper · DREAMKEEPER\_TYPE, 0, 0, 578, 717, 205, 129 |
| event\_waypoint\_arrive · 68 | e.wp == 10 | [L69 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L69) Hand, Quellious, Kerasha, strand, beast, knows, thing, wants · request • set\_timer "depop", 1800000 |
| event\_waypoint\_depart · 76 | e.wp == 2 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L77) Rest, discovered, presence, delay |
| event\_waypoint\_depart · 78 | e.wp == 3 or e.wp == 4 | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L79) Quellious, follow, rested, guard, steps |
| event\_waypoint\_depart · 80 | e.wp == 6 | [L81 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L81) Excellent, Quellious, meditate, strength, teaching, moments, rally |
| event\_waypoint\_depart · 82 | e.wp == 8 | [L83 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L83) Quickly, tranquility, bleeding, strength, healers, vicious · request, directions |
| event\_waypoint\_depart · 84 | e.wp == 9 | [L85 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L85) Follow, strength, forward, gathers, portal, limps |
| event\_trade · 92 | escortDone and Strand of Nightmare #16261 | [L93 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Aid_Eino.lua#L93) Excellent, Council, Quellious, companions, favorably, served, symbol, smile · standing • QuestReward Tiny Gold Fist #16260 · XP 100000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03200

**an abhorrent hatchling** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/an_abhorrent_hatchling.lua)

NPC candidates 204475

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T03181

**Deyid the Twisted** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23Deyid_the_Twisted.lua)

NPC candidates 204461

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_spawn · - | — | set\_timer "checkbounds", 5000 |
| event\_spawn · - | — | set\_next\_hp\_event 85 |
| event\_hp · 30 | e.hp\_event == 85 | [L38 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23Deyid_the_Twisted.lua#L38) manifesting, surrounding, groaning, indicate, rustling • set\_next\_hp\_event 60 • spawn2 a\_foreboding\_tree · FOREBODING\_TYPE, 0, 0, coords.x, coords.y, coords.z, coords.h or 0 |
| event\_hp · 40>47 | e.hp\_event == 60 → coords.x2 | MoveTo coords.x2, coords.y2, coords.z2, -1, true |
| event\_hp · 40 | e.hp\_event == 60 | [L51 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23Deyid_the_Twisted.lua#L51) Deyid, Twisted, surrounding, agitation, branches, close, trees • set\_next\_hp\_event 45 |
| event\_hp · 53>58 | e.hp\_event == 45 → FOREBODING\_LOCS\[i\].t | spawn2 FOREBODING\_LOCS\[i\].t, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading • MoveTo NPC.X, NPC.Y, NPC.Z, -1, false • Depop |
| event\_hp · 53 | e.hp\_event == 45 | [L64 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23Deyid_the_Twisted.lua#L64) Several, Deyid, foreboding, ground, roots, trees, move |
| event\_death\_complete · - | — | signal Seilaen · SEILAEN\_TYPE, 1 |
| event\_death\_complete · - | — | signal a\_foreboding\_tree · FOREBODING\_TYPE, 1 |
| event\_timer · 74>75 | e.timer == "checkbounds" → NPC.Z \< 270 | CastSpell 3230, NPC.ID • set\_next\_hp\_event 85 • depop\_all FOREBODING\_TYPE • depop\_all BLIGHTED\_TYPE • depop\_all CORRUPT\_TYPE |
| event\_timer · 88 | e.timer == "depop" | signal Seilaen · SEILAEN\_TYPE, 2 • depop\_all FOREBODING\_TYPE • depop\_all BLIGHTED\_TYPE • depop\_all CORRUPT\_TYPE • depop |

## T03188

**EinoInvisDay** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/EinoInvisDay.lua)

NPC candidates 204457

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "timecheck", 10000 |
| event\_spawn · 22>24>25>26 | npcList → npc.valid → MOB\_TYPES\[npc.NPCTypeID\] → npc.X \> 480 and not npc:IsEngaged() | Depop |
| event\_timer · 36>38 | e.timer == "timecheck" → zoneTime \> 19 or zoneTime \< 7 | depop\_with\_timer |

## T03189

**EinoInvisNight** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/EinoInvisNight.lua)

NPC candidates 204485

**Inputs** · Quellious be my guide

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_spawn · - | — | set\_timer "timecheck", 10000 |
| event\_timer · 15>17 | e.timer == "timecheck" → zoneTime \> 6 and zoneTime \< 20 | depop\_with\_timer |
| event\_proximity\_say · 26 | e.message:findi("Quellious be my guide") | unique\_spawn Aid\_Eino · EINO\_TYPE, 8, 0, 1686, -527, 217.194, 37 • depop\_with\_timer |

## T03190

**Hatchling** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Hatchling.lua)

NPC candidates 204001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | spawn2 MOB\_TYPES\[math.random(1,3)\], 0, 0, NPC.X + math.random(-10, 10), NPC.Y + math.random(-10, 10), NPC.Z + 3, 0 • depop\_with\_timer |

## T03182

**Hobgoblin Anguish Lord** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23Hobgoblin_Anguish_Lord.lua)

NPC candidates 204479

See the source for control flow or shared behavior.

## T03201

**Maze** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua)

NPC candidates 204458, 204486, 204070, 204487

**Inputs** · hail / dagger / help / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckRemoveFromTrial · 78>80>85>87 | clientList → client.valid and client.Y \< BOUNDARIES\[trialNum\].t and client.Y \> BOUNDARIES\[trialNum\].b and client.X \< BOUNDARIES\[trialNum\].l and client.X \> BOUNDARIES\[trialNum\].r → not client.GM → n \> limit | MovePC zone, x, y, z, h\*2 |
| RemoveNearbyFromTrial · 106>108 | clientList → client.valid and not client.GM and client.Y \< (oy+dist) and client.Y \> (oy-dist) and client.X \< (ox+dist) and client.X \> (ox-dist) | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 126>130>131 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 145>151>153 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 166 | otherwise | MovePC zone, x, y, z, h\*2 |
| GovernorTimerEvent · 182>186>187>192 | e.timer == "check" → instance\[i\].state == 5 or instance\[i\].state == 1 → not ClientInTrial(i) → instance\[i\].terris | Depop |
| GovernorTimerEvent · 182>203 | e.timer == "check" → instance\[i\].state \> 0 | CheckRemoveFromTrial CheckRemoveFromTrial i, 18, 204, 1668, 282, 215, 0 |
| GovernorTimerEvent · 182>215 | e.timer == "check" → stopTimer | stop\_timer e.timer |
| ThelinWaypointEvent · - | — | GetInstanceFromSpawnID GetInstanceFromSpawnID NPC.SpawnPointID |
| ThelinWaypointEvent · 227 | e.wp == 26 | [L228 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L228) dagger, kneels, picks, down, hilt • spawn2 a\_sinister\_nightstalker · SINISTER\_TYPE, 0, 0, -4725, 6249+offset, 5, 0 • spawn2 a\_sinister\_nightstalker · SINISTER\_TYPE, 0, 0, -4726, 6244+offset, 5, 0 • spawn2 nightmarish\_construct · NIGHTMARISH\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ThelinWaypointEvent · 233 | e.wp == 46 | [L234 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L234) dagger, slowly, blade, picks, shard • spawn2 an\_abhorrent\_nightstalker · ABHORRENT\_TYPE, 0, 0, -4757, 6092+offset, 5, 0 • spawn2 a\_bloodthirsty\_raven · BLOODTHIRSTY\_TYPE, 0, 0, -4755, 6091+offset, 5, 0 • spawn2 a\_bloodthirsty\_raven · BLOODTHIRSTY\_TYPE, 0, 0, -4756, 6094+offset, 5, 0 • spawn2 nightmarish\_construct · NIGHTMARISH\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ThelinWaypointEvent · 240 | e.wp == 57 | [L241 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L241) dagger, blade, picks, half • spawn2 an\_aggressor\_arachnid · AGGRESSOR\_TYPE, 0, 0, -4923, 5735+offset, 5, 0 • spawn2 an\_abhorrent\_nightstalker · ABHORRENT\_TYPE, 0, 0, -4921, 5735+offset, 5, 0 • spawn2 a\_sinister\_nightstalker · SINISTER\_TYPE, 0, 0, -4924, 5735+offset, 5, 0 • spawn2 a\_thulian\_nightstalker · THULIAN\_TYPE, 0, 0, -4922, 5733+offset, 5, 0 • spawn2 nightmarish\_construct · NIGHTMARISH\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ThelinWaypointEvent · 248 | e.wp == 71 | [L249 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L249) dagger, handle, picks, small, hole • spawn2 an\_aggressor\_arachnid · AGGRESSOR\_TYPE, 0, 0, -4144, 5620+offset, 5, 0 • spawn2 an\_abhorrent\_nightstalker · ABHORRENT\_TYPE, 0, 0, -4142, 5620+offset, 5, 0 • spawn2 a\_thulian\_nightstalker · THULIAN\_TYPE, 0, 0, -4143, 5625+offset, 5, 0 • spawn2 a\_thulian\_nightstalker · THULIAN\_TYPE, 0, 0, -4140, 5625+offset, 5, 0 • spawn2 a\_bloodthirsty\_raven · BLOODTHIRSTY\_TYPE, 0, 0, -4141, 5623+offset, 5, 0 • spawn2 nightmarish\_construct · NIGHTMARISH\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ThelinWaypointEvent · 257 | e.wp == 88 | [L258 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L258) handle, inside, picks, place, small • spawn2 an\_aggressor\_arachnid · AGGRESSOR\_TYPE, 0, 0, -4268, 5892+offset, 5, 0 • spawn2 an\_aggressor\_arachnid · AGGRESSOR\_TYPE, 0, 0, -4263, 5895+offset, 5, 0 • spawn2 an\_abhorrent\_nightstalker · ABHORRENT\_TYPE, 0, 0, -4265, 5890+offset, 5, 0 • spawn2 a\_sinister\_nightstalker · SINISTER\_TYPE, 0, 0, -4267, 5890+offset, 5, 0 • spawn2 a\_thulian\_nightstalker · THULIAN\_TYPE, 0, 0, -4264, 5896+offset, 5, 0 • spawn2 a\_bloodthirsty\_raven · BLOODTHIRSTY\_TYPE, 0, 0, -4266, 5894+offset, 5, 0 • spawn2 nightmarish\_construct · NIGHTMARISH\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ThelinWaypointEvent · 267 | e.wp == 99 | [L268 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L268) dagger, kneels, blade, picks, down • spawn2 an\_aggressor\_arachnid · AGGRESSOR\_TYPE, 0, 0, -4430, 6368+offset, 5, 0 • spawn2 an\_aggressor\_arachnid · AGGRESSOR\_TYPE, 0, 0, -4435, 6368+offset, 5, 0 • spawn2 an\_abhorrent\_nightstalker · ABHORRENT\_TYPE, 0, 0, -4433, 6365+offset, 6.75, 0 • spawn2 a\_sinister\_nightstalker · SINISTER\_TYPE, 0, 0, -4431, 6367+offset, 6.75, 0 • spawn2 a\_thulian\_nightstalker · THULIAN\_TYPE, 0, 0, -4434, 6369+offset, 6.75, 0 • spawn2 a\_bloodthirsty\_raven · BLOODTHIRSTY\_TYPE, 0, 0, -4432, 6366+offset, 6.25, 0 • spawn2 nightmarish\_construct · NIGHTMARISH\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ThelinWaypointEvent · 277 | e.wp == 106 | spawn2 a\_construct\_of\_nightmares · CONSTRUCT\_TYPE, 0, 0, -4550, 6118+offset, 5, 0 • set\_timer "depop", 7200000 |
| ThelinWaypointEvent · 282 | e.wp == 108 | set\_timer "talk1", 5000 |
| ThelinTradeEvent · - | — | GetInstanceFromSpawnID GetInstanceFromSpawnID NPC.SpawnPointID |
| ThelinTradeEvent · 295 | instance\[i\].state == 3 and Dagger Blade Shard #9258 | [L296 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L296) Thelin, complete, together, dagger, ground, itself • QuestReward Thelin's Dagger #9259 · XP 0 · coin 0c 0s 0g 0p • spawn2 Terris\_Thule · TERRIS\_TYPE, 0, 0, -4532, 5950+offset, 8, 0 • set\_timer "depop", 1500000 |
| ThelinTradeEvent · - | — | return\_items NPC, player, e.trade |
| ThelinOutsideSayEvent · 317>318 | not qglobals.thelin → e.message:findi("hail") | [L319 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L319) Thelin, Poxbourne, screams, asleep, loudly, falls |
| ThelinOutsideSayEvent · 324 | e.message:findi("hail") | [L325 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L325) \[dagger\] · Thelin, Poxbourne, Terris, Thule, nightmares, delights, retrieve, further, holding · question |
| ThelinOutsideSayEvent · 327 | e.message:findi("dagger") | [L328 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L328) \[help\] · Thelin, Poxbourne, labyrinth, nightmare, retrieve, brought, pieces |
| ThelinOutsideSayEvent · 330 | e.message:findi("help") | [L331 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L331) Thelin, Poxbourne, adventurers, eighteen, prepared, stumbled, thankful · request |
| ThelinOutsideSayEvent · 333>394 | e.message:findi("ready") → trial \> 0 | [L396 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L396) immediately, peaceful, screams, asleep, closes • MoveGroup MoveGroup 204, player, 150, PORT\_COORDS\[trial\].x, PORT\_COORDS\[trial\].y, PORT\_COORDS\[trial\].z, 64 |
| ThelinOutsideSayEvent · 333>394>398 | e.message:findi("ready") → trial \> 0 → instance\[trial\].state == 0 | set\_timer "check", 10000, gov |
| ThelinOutsideSayEvent · 333>410 | e.message:findi("ready") → otherwise | [L411 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L411) Terris, suddenly, groans, rested, agony, grasp |
| ThelinInsideSayEvent · - | — | GetInstanceFromSpawnID GetInstanceFromSpawnID NPC.SpawnPointID |
| ThelinInsideSayEvent · 419>421 | instance\[i\].state == 1 → e.message:findi("hail") | [L422 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L422) everyone, careful, collect, visions, dagger · request, warning, question |
| ThelinInsideSayEvent · 419>424 | instance\[i\].state == 1 → e.message:findi("ready") | [L425 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L425) Terris, unleash, horror, close, stay |
| ThelinInsideSayEvent · 434>436>440 | instance\[i\].state == 4 → e.message:findi("hail") → not qglobals.thelin | [L441 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L441) Thelin, Poxbourne, Terris, Begone, recognize, thoughts, dreams, vision, tells · standing, question • [L443 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L443) checklist, received, flag • set\_global "cl\_maze", "1", 5, "F" |
| ThelinInsideSayEvent · 434>436>445 | instance\[i\].state == 4 → e.message:findi("hail") → otherwise | [L446 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L446) Thelin, Poxbourne, nightmare, destroy, hideous, thought, visions · hunt, standing |
| ThelinInsideSayEvent · 434>436>445>448 | instance\[i\].state == 4 → e.message:findi("hail") → otherwise → qglobals.thelin == "1" | [L450 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L450) character, received, flag • set\_global "thelin", "2", 5, "F" |
| ThelinInsideSayEvent · 434>436>445>448>452 | instance\[i\].state == 4 → e.message:findi("hail") → otherwise → qglobals.thelin == "1" → qglobals.cl\_maze | delete\_global "cl\_maze" |
| ThelinInsideSayEvent · 434>436 | instance\[i\].state == 4 → e.message:findi("hail") | CastSpell 1195, player.ID |
| ThelinTimerEvent · - | — | GetInstanceFromSpawnID GetInstanceFromSpawnID NPC.SpawnPointID |
| ThelinTimerEvent · 466 | e.timer == "talk1" | [L467 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L467) Terris, bargain, beloved, called, dagger, whole • [L468 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L468) contract, eternal, invalid, prepare, torment · standing, conflict • set\_timer "talk2", 8000 |
| ThelinTimerEvent · 471 | e.timer == "talk2" | [L472 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L472) Vile, injustice, dearly, wench, knew · trade • [L473 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L473) incorporeal, heartily, vanishes, laughs, swirl • CastSpell 36, NPC.ID • set\_timer "talk3", 8000 • set\_timer "terrisdepop", 2000 |
| ThelinTimerEvent · 478 | e.timer == "terrisdepop" | Depop |
| ThelinTimerEvent · 482 | e.timer == "talk3" | [L483 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Maze.lua#L483) Plunge, soulless, dagger, escape, nearly, heart • set\_timer "depop", 600000 |
| ThelinTimerEvent · 488 | e.timer == "depop" | depop\_with\_timer |
| ThelinTimerEvent · - | — | stop\_timer e.timer |
| ThelinDeathEvent · - | — | GetInstanceFromSpawnID GetInstanceFromSpawnID NPC.SpawnPointID |
| ThelinDeathEvent · 501 | mob and mob.valid | CastSpell 3073, id |
| ThelinDeathEvent · - | — | RemoveNearbyFromTrial RemoveNearbyFromTrial i, 204, 100, NPC.X, NPC.Y, 1668, 282, 213, 255 |
| MobSpawnEvent · - | — | set\_timer "depop", 1200000 |
| MobTimerEvent · 516 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.timer GOVERNOR\_TYPE GovernorTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.timer THELIN\_INSIDE\_TYPE ThelinTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.waypoint\_arrive THELIN\_INSIDE\_TYPE ThelinWaypointEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.trade THELIN\_INSIDE\_TYPE ThelinTradeEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.death\_complete THELIN\_INSIDE\_TYPE ThelinDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.say THELIN\_OUTSIDE\_TYPE ThelinOutsideSayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.say THELIN\_INSIDE\_TYPE ThelinInsideSayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.spawn NIGHTMARISH\_TYPE MobSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.timer NIGHTMARISH\_TYPE MobTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.spawn id MobSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.timer id MobTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Maze" Event.combat id CombatEvent |

## T03202

**Mujaki** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Mujaki.lua)

NPC candidates 204455, 204470, 204466, 204471, 204039, 204036

**Inputs** · hail / brother / perhaps / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckRemoveFromTrial · 91>93>98>100 | clientList → client.valid and client.Y \< BOUNDARIES\[trialNum\].t and client.Y \> BOUNDARIES\[trialNum\].b and client.X \< BOUNDARIES\[trialNum\].l and client.X \> BOUNDARIES\[trialNum\].r → not client.GM → n \> limit | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 116>120>121 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 135>141>143 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 156 | otherwise | MovePC zone, x, y, z, h\*2 |
| GovernorTimerEvent · 172>176>177 | e.timer == "check" → instance\[i\].state == 4 → not ClientInTrial(i) | SetTimer 1 |
| GovernorTimerEvent · 172>191 | e.timer == "check" → instance\[i\].state \> 0 | CheckRemoveFromTrial CheckRemoveFromTrial i, 24, 204, 1668, 282, 215, 0 |
| GovernorTimerEvent · 172>203 | e.timer == "check" → stopTimer | stop\_timer "check" |
| GovernorTimerEvent · 217>219 | e.timer == "wave1" or e.timer == "wave2" or e.timer == "wave3" → instance\[i\].wave == 0 | stop\_timer e.timer • set\_timer e.timer, 120000 |
| GovernorTimerEvent · 217>224 | e.timer == "wave1" or e.timer == "wave2" or e.timer == "wave3" → instance\[i\].wave == 8 | stop\_timer e.timer • ActivateBoss ActivateBoss i |
| GovernorTimerEvent · 217 | e.timer == "wave1" or e.timer == "wave2" or e.timer == "wave3" | SpawnWave SpawnWave i |
| GovernorTimerEvent · 217>234 | e.timer == "wave1" or e.timer == "wave2" or e.timer == "wave3" → instance\[i\].wave \> 3 and instance\[i\].wave \< 8 | set\_timer "double"..i, 3000 |
| GovernorTimerEvent · 238 | e.timer == "double1" or e.timer == "double2" or e.timer == "double3" | stop\_timer e.timer • SpawnWave SpawnWave i |
| ActivateBoss · - | — | set\_timer "depop", 1500000, mujaki |
| ActivateBoss · 260>262 | spawnLoc == 4 → npc.valid | set\_timer "depop", 1500000, npc |
| SpawnWave · - | — | spawn2 t, 0, 0, loc.x, loc.y, loc.z, 0 |
| SpawnWave · - | — | MoveTo mujaki.X, mujaki.Y - 115, mujaki.Z, -1, true |
| EtumerSayEvent · 297 | e.message:findi("hail") | [L298 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Mujaki.lua#L298) brother, sending, easily, looks, eyes · question |
| EtumerSayEvent · 300 | e.message:findi("brother") | [L301 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Mujaki.lua#L301) Mujaki, Haha, Terris, Thule, Hmm, transgressions, imprisoned, punishment, resentful, captured |
| EtumerSayEvent · 303 | e.message:findi("perhaps") | [L304 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Mujaki.lua#L304) Mujaki, enchantment, overwhelm, transport, brother, leaders · directions, question |
| EtumerSayEvent · 306>371>373 | e.message:findi("ready") → trial \> 0 → instance\[trial\].state == 0 | set\_timer "wave"..trial, 120000, gov • set\_timer "check", 10000, gov |
| EtumerSayEvent · 306>371 | e.message:findi("ready") → trial \> 0 | MoveGroup MoveGroup 204, player, 150, PORT\_COORDS\[trial\].x, PORT\_COORDS\[trial\].y, PORT\_COORDS\[trial\].z, 64 |
| EtumerSayEvent · 306>387 | e.message:findi("ready") → otherwise | [L388 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/encounters/Mujaki.lua#L388) Allow, teleportation, muster, return, force, later · request |
| ServantSpawnEvent · - | — | set\_timer "platform", 1000 |
| ServantTimerEvent · 398>414 | e.timer == "platform" and not NPC:IsEngaged() → s and mujaki and mujaki.valid and mujaki:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< 150 | spawn2 a\_servant\_of\_Mujaki · RIDER\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • MoveTo x, y, mz - 5, -1, true • depop |
| MujakiTimerEvent · 460 | e.timer == "depop" | depop\_with\_timer |
| RiderTimerEvent · 477 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.timer GOVERNOR\_TYPE GovernorTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.spawn SERVANT\_TYPE ServantSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.timer SERVANT\_TYPE ServantTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.spawn HELOT\_TYPE ServantSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.timer HELOT\_TYPE ServantTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.combat RIDER\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.combat MUJAKI\_TYPE CombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.timer RIDER\_TYPE RiderTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.timer MUJAKI\_TYPE MujakiTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.death MUJAKI\_TYPE MujakiDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Mujaki" Event.say ETUMER\_TYPE EtumerSayEvent |

## T03203

**player** · dialogue, quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 5>6>7 | door\_id == 59 → qglobals.thelin and (tonumber(qglobals.thelin) or 0) \> 1 → NPC:HasZoneFlag(221) == false | SetZoneFlag 221 |
| event\_click\_door · 5>10 | door\_id == 59 → otherwise | [L11 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/player.lua#L11) portal, safely, lack, pass |

## T03204

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Maze" |
| file · - | — | load\_encounter "Mujaki" |

## T03191

**Seilaen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua)

NPC candidates 204047

**Inputs** · hail / help / following / locket / want / where / deyid / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MoveGroup · 11>15>16 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC 204, x, y, z, h\*2 |
| MoveGroup · 26>32>34 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC 204, x, y, z, h\*2 |
| MoveGroup · 44 | otherwise | MovePC 204, x, y, z, h\*2 |
| event\_say · 74 | e.message:findi("hail") | [L75 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L75) Seilaen, looks, eyes, fear, wide · question |
| event\_say · 77 | e.message:findi("help") | [L78 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L78) following, looking, forest, leave, feel · standing |
| event\_say · 80 | e.message:findi("following") | [L81 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L81) Locket, Escape, mother's, doesn't, walking, wearing, forest |
| event\_say · 83 | e.message:findi("locket") | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L84) suddenly, carried, always, mother, idea · question |
| event\_say · 86>88 | e.message:findi("want") → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DEYID\_TYPE) | [L89 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L89) worked, left · question • spawn2 #Deyid\_the\_Twisted · DEYID\_TYPE, 0, 0, 1011, 1081, 283.462, 59 • MovePC 204, 1213, 1103, 282, 187\*2 |
| event\_say · 86>92 | e.message:findi("want") → otherwise | [L93 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L93) Hmm, Deyid, doesn't, seem, work · question |
| event\_say · 96 | e.message:findi("where") | [L97 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L97) question |
| event\_say · 99 | e.message:findi("deyid") and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DEYID\_TYPE) | [L100 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L100) Ohh, Maybe, Deyid, Twisted, Mother's, Locket, readiness, gathered, prepared, together, causing · question |
| event\_say · 102>104 | e.message:findi("ready") and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DEYID\_TYPE) → ports \< 2 | MoveGroup MoveGroup player, 150, 1213, 1103, 282, 187 |
| event\_say · 102>108 | e.message:findi("ready") and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(DEYID\_TYPE) → otherwise | [L109 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L109) sufficient, overcome, plateau, can't, sorry |
| event\_signal · 115 | e.signal == 1 | [L116 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Seilaen.lua#L116) Mother's, Locket, watching, anymore, trees, feel, work · gratitude • depop\_with\_timer |
| event\_signal · 119>123 | e.signal == 2 → otherwise | set\_timer "checkplateau", 600000 |
| event\_timer · 134>135 | e.timer == "checkplateau" → not ClientOnPlateau() | stop\_timer "checkplateau" |

## T03183

**Terror Matriarch** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23Terror_Matriarch.lua)

NPC candidates 204034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "hatchling", 30000 |
| event\_combat · 4 | otherwise | stop\_timer "hatchling" |
| event\_timer · 10 | e.timer == "hatchling" | spawn2 eq.ChooseRandom(204475, 204469, 204474), 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T03184

**The Bullyrag Bat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23The_Bullyrag_Bat.lua)

NPC candidates 204010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | unique\_spawn #The\_Painwrack\_Hobgoblin · 204482, 0, 0, 727, 4567, -97.75, 127 |

## T03192

**The Dreamkeeper** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/The_Dreamkeeper.lua)

NPC candidates 204480

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 14 | e.timer == "depop" | depop |

## T03185

**The Fearsome Hobgoblin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23The_Fearsome_Hobgoblin.lua)

NPC candidates 204481

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | unique\_spawn #Hobgoblin\_Anguish\_Lord · 204479, 0, 0, 1484, 2650, -69.5, 183 |
| event\_death · - | — | unique\_spawn #a\_malevolent\_mephit · 204468, 0, 0, 1465, 2625, -80.875, 183 |
| event\_death · - | — | unique\_spawn #a\_fearsome\_bat · 204465, 0, 0, 1459, 2660, -79, 183 |

## T03186

**The Painwrack Hobgoblin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/%23The_Painwrack_Hobgoblin.lua)

NPC candidates 204482

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | unique\_spawn #The\_Fearsome\_Hobgoblin · 204481, 0, 0, 1686, 4079, 36.875, 166 |

## T03193

**Untel-Dak** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Untel-Dak.lua)

NPC candidates 204035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "boundscheck", 3000 |
| event\_combat · 4 | otherwise | stop\_timer "boundscheck" |

## T03194

**Vhaksiz the Shade** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ponightmare/Vhaksiz_the_Shade.lua)

NPC candidates 204028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 10 | e.joined | set\_timer "leashcheck", 3000 |
| event\_combat · 12 | otherwise | stop\_timer "leashcheck" |
| event\_timer · 18>19 | e.timer == "leashcheck" → NPC:CalculateDistance(x, y, z) \> 155 | CastSpell 2830, NPC.ID |


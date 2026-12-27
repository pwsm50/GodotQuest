# Tower of Frozen Shadow · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a distant voice](#t01346) · [a ghostly scholar](#t01328) · [a ghostly student](#t01329) · [a haunting voice](#t01347) · [a shadow beast](#t01330) · [a shadow beast cook](#t01331) · [a shadow beast guard](#t01332) · [a shadow beast servant](#t01333) · [a shadowbone](#t01334) · [a shadowbone](#t01348) · [a shrouded bat](#t01335) · [a shrouded bat](#t01349) · [a skeleton sleeper](#t01336) · [a zombie butler](#t01337) · [a zombie maid](#t01338) · [Amontehepna](#t01315) · [an ice shade](#t01339) · [an undead bridesmaid](#t01340) · [an undead dancer](#t01341) · [an undead musician](#t01342) · [an undead usher](#t01343) · [Daman](#t01316) · [Eugie](#t01317) · [Incoherent spirit](#t01344) · [Isopca](#t01318) · [Lerty](#t01319) · [lucid spirit of Abrams](#t01350) · [Nosja](#t01320) · [Otdd](#t01321) · [Pelpa](#t01322) · [player](#t01351) · [Priest Majes Medory](#t01323) · [Tihgren](#t01324) · [Uenlarc](#t01325) · [Varjie](#t01326) · [Vyakna](#t01327) · [You](#t01345)

## T01346

**a distant voice** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/a_distant_voice.lua)

NPC candidates 111164

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/a_distant_voice.lua#L9) Soon, domination, knowledge, heretics, struggle, brought · question |
| event\_enter · - | — | depop\_with\_timer |

## T01328

**a ghostly scholar** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_ghostly_scholar.lua)

NPC candidates 111017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_angry\_librarian · 111015, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01329

**a ghostly student** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_ghostly_student.lua)

NPC candidates 111131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_angry\_librarian · 111015, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01347

**a haunting voice** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/a_haunting_voice.lua)

NPC candidates 111146

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/a_haunting_voice.lua#L9) recognize, longer, turn |
| event\_enter · - | — | depop\_with\_timer |

## T01330

**a shadow beast** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_shadow_beast.lua)

NPC candidates 111208

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_large\_undead\_gnoll · 111012, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01331

**a shadow beast cook** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_shadow_beast_cook.lua)

NPC candidates 111002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_shadow\_beast · 111018, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01332

**a shadow beast guard** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_shadow_beast_guard.lua)

NPC candidates 111076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn #VhalSera · 111058, 0, 0, -399, 400, 25.4, 125 |

## T01333

**a shadow beast servant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_shadow_beast_servant.lua)

NPC candidates 111022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_shadow\_beast · 111018, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01334

**a shadowbone** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_shadowbone.lua)

NPC candidates 111011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_large\_undead\_gnoll · 111012, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01348

**a shadowbone** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/a_shadowbone_.lua)

NPC candidates 111011, 111116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · - | — | depop |

## T01335

**a shrouded bat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_shrouded_bat.lua)

NPC candidates 111057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn #Tserrina\_Syl\`Tor · 111005, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01349

**a shrouded bat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/a_shrouded_bat.lua)

NPC candidates 111023, 111117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_vampire · 111024, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01336

**a skeleton sleeper** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_skeleton_sleeper.lua)

NPC candidates 111122

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_shadow\_beast · 111018, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01337

**a zombie butler** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_zombie_butler.lua)

NPC candidates 111019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_shadow\_beast · 111018, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01338

**a zombie maid** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23a_zombie_maid.lua)

NPC candidates 111162

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_shadow\_beast · 111018, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01315

**Amontehepna** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Amontehepna.lua)

NPC candidates 111006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(111163) == false | unique\_spawn #Cara\_Omica · 111163, 0, 0, 199, 987, 187, 128 |

## T01339

**an ice shade** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23an_ice_shade.lua)

NPC candidates 111007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn #VhalSera · 111058, 0, 0, -399, 400, 25.4, 125 |

## T01340

**an undead bridesmaid** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23an_undead_bridesmaid.lua)

NPC candidates 111035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01341

**an undead dancer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23an_undead_dancer.lua)

NPC candidates 111037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01342

**an undead musician** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23an_undead_musician.lua)

NPC candidates 111053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01343

**an undead usher** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23an_undead_usher.lua)

NPC candidates 111008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01316

**Daman** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Daman.lua)

NPC candidates 111051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01317

**Eugie** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Eugie.lua)

NPC candidates 111038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01344

**Incoherent spirit** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/Incoherent_spirit.lua)

NPC candidates 111059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 lucid\_spirit\_of\_Abrams · 111056, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01318

**Isopca** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Isopca.lua)

NPC candidates 111034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01319

**Lerty** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Lerty.lua)

NPC candidates 111050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01350

**lucid spirit of Abrams** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/lucid_spirit_of_Abrams.lua)

NPC candidates 111056

**Inputs** · hail / soul / arcanum of rosh

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 390000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/lucid_spirit_of_Abrams.lua#L7) nightmare, withering, longer, simple, freed · question |
| event\_say · 8 | e.message:findi("soul") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/lucid_spirit_of_Abrams.lua#L9) unfortunately, destroyed, existence, corridor, gelaming · standing, question |
| event\_say · 10 | e.message:findi("arcanum of rosh") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/lucid_spirit_of_Abrams.lua#L11) Arcanum, represents, happiness, sacrifice, sentiment, somethin' · request |
| event\_trade · 18 | Lock of Dwarven Hair #1711 | QuestReward Arcanum of Rosh #1712 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/lucid_spirit_of_Abrams.lua#L25) tormented, suddenly, screams, begins, clasps · standing |
| event\_timer · - | — | depop |

## T01320

**Nosja** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Nosja.lua)

NPC candidates 111048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01321

**Otdd** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Otdd.lua)

NPC candidates 111047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01322

**Pelpa** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Pelpa.lua)

NPC candidates 111046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01351

**player** · quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 4>5 | door\_id == 2 or door\_id == 166 → not NPC:KeyRingCheck(20033) and NPC:HasItem(20033) | KeyRingAdd 20033 |
| event\_click\_door · 4>8 | door\_id == 2 or door\_id == 166 → NPC:KeyRingCheck(20033) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, 660, 100, 40, 0 |
| event\_click\_door · 11>12 | door\_id == 4 or door\_id == 167 → not NPC:KeyRingCheck(20034) and NPC:HasItem(20034) | KeyRingAdd 20034 |
| event\_click\_door · 11>15 | door\_id == 4 or door\_id == 167 → NPC:KeyRingCheck(20034) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, 670, 750, 75, 0 |
| event\_click\_door · 18>19 | door\_id == 16 or door\_id == 165 → not NPC:KeyRingCheck(20035) and NPC:HasItem(20035) | KeyRingAdd 20035 |
| event\_click\_door · 18>22 | door\_id == 16 or door\_id == 165 → NPC:KeyRingCheck(20035) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, 170, 755, 175, 0 |
| event\_click\_door · 25>26 | door\_id == 27 or door\_id == 169 → not NPC:KeyRingCheck(20036) and NPC:HasItem(20036) | KeyRingAdd 20036 |
| event\_click\_door · 25>29 | door\_id == 27 or door\_id == 169 → NPC:KeyRingCheck(20036) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, -150, 160, 217, 0 |
| event\_click\_door · 32>33 | door\_id == 34 or door\_id == 168 → not NPC:KeyRingCheck(20037) and NPC:HasItem(20037) | KeyRingAdd 20037 |
| event\_click\_door · 32>36 | door\_id == 34 or door\_id == 168 → NPC:KeyRingCheck(20037) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, -320, 725, 12, 0 |
| event\_click\_door · 39>40 | door\_id == 154 → not NPC:KeyRingCheck(20038) and NPC:HasItem(20038) | KeyRingAdd 20038 |
| event\_click\_door · 39>43 | door\_id == 154 → NPC:KeyRingCheck(20038) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, 10, 65, 310, 0 |
| event\_click\_door · 46>47 | door\_id == 1 → not NPC:KeyRingCheck(20039) and NPC:HasItem(20039) | KeyRingAdd 20039 |
| event\_click\_door · 46>50 | door\_id == 1 → NPC:KeyRingCheck(20039) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 75, 20, 250, 355, 0 |
| MoveGroup · 57>63>65 | frozen\_group.valid → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 111, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| MoveGroup · 71 | otherwise | MovePC 111, tgt\_x, tgt\_y, tgt\_z, tgt\_h |

## T01323

**Priest Majes Medory** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Priest_Majes_Medory.lua)

NPC candidates 111045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01324

**Tihgren** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Tihgren.lua)

NPC candidates 111030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01325

**Uenlarc** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Uenlarc.lua)

NPC candidates 111044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01326

**Varjie** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Varjie.lua)

NPC candidates 111042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01327

**Vyakna** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/%23Vyakna.lua)

NPC candidates 111041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #an\_enraged\_relative · 111025, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T01345

**You** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/You_.lua)

NPC candidates 111148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/frozenshadow/You_.lua#L9) themselves, skeletons, shadows, gather, form · request |
| event\_enter · - | — | spawn2 a\_shadowbone · 111116, 0, 0, 358, 326, -2.2, 0 |
| event\_enter · - | — | spawn2 a\_shadowbone · 111116, 0, 0, 351, 345, -2.2, 0 |
| event\_enter · - | — | spawn2 a\_shadowbone · 111116, 0, 0, 365, 344, -2.2, 0 |
| event\_enter · - | — | depop\_with\_timer |


# Western Wastes · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Kromzek Captain](#t05534) · [a Kromzek warrior](#t05548) · [A sentinel-s voice](#t05535) · [Breezeboot Swordrattler](#t05536) · [Derasinal](#t05537) · [Draazak](#t05538) · [Entariz](#t05539) · [Esorpa of the Ring](#t05540) · [Harla Dar](#t05541) · [Ionat](#t05542) · [Klandicar](#t05543) · [Makil Rargon](#t05544) · [Scout Charisa](#t05533) · [Scout Charisa](#t05545) · [Sontalak](#t05546) · [The Dragon Sage](#t05547)

## T05534

**a Kromzek Captain** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/%23a_Kromzek_Captain.lua)

NPC candidates 120115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | depop |

## T05548

**a Kromzek warrior** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/a_Kromzek_warrior.lua)

NPC candidates 120121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | depop |

## T05535

**A sentinel-s voice** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/A_sentinel-s_voice.lua)

NPC candidates 120116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/A_sentinel-s_voice.lua#L9) Beware, Veeshan, None, Dragonkin, Ignore, sentinel's, thoughts, forfeit, invades, message · warning, greeting |

## T05536

**Breezeboot Swordrattler** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Breezeboot_Swordrattler.lua)

NPC candidates 120069

**Inputs** · hail / story / stuck / what.\* supplies / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Breezeboot_Swordrattler.lua#L3) Arr, Swab, Arrgh, Breezeboot, shipwrecked, mizzenmast, escaping, fo'c'sle, playing · request |
| event\_say · 4 | e.message:findi("story") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Breezeboot_Swordrattler.lua#L5) Velious, Figured, Unlike, Iceclad, circumnavigate, understand, continent, starboard, business · directions |
| event\_say · 6 | e.message:findi("stuck") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Breezeboot_Swordrattler.lua#L7) Iceclad, beasties, crawling, overland, supplies, dragons |
| event\_say · 8 | e.message:findi("what.\* supplies") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Breezeboot_Swordrattler.lua#L9) Maybe, supplies, piece, made · directions |
| event\_say · 10 | e.message:findi("help") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Breezeboot_Swordrattler.lua#L11) Cobalt, Scar, Finally, Gather, together, hundred, payment, plunder, likely · request, directions |
| event\_trade · 18 | Seaworthy Planking #27262 + 100' of Waterproofed Rope #27263 + Huge Drake Wing #27264 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Breezeboot_Swordrattler.lua#L19) Anon, Here's, miserable, ak'anon, anymore, careful, anyhow · directions, gratitude, warning • Faction Pirates of Iceclad #447 25 • QuestReward Breezeboot's Frigid Gnasher #27310 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05537

**Derasinal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua)

NPC candidates 120014

**Inputs** · hail / rune / jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L4) Jualicn, dangerous, strangers, against, believe, battle |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L6) Claws, nothing, decent, snack, done, food |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L12) Although, Jualicn, Relinar, protective, release, speaks, surely, quite |
| event\_say · 10>13 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L14) Claws, nothing, decent, snack, done, food |
| event\_say · 10>15 | e.message:findi("rune") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L20) Jualicn, understand, trust, deal, dear · standing |
| event\_say · 18>21 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L22) Claws, nothing, decent, snack, done, food |
| event\_say · 18>23 | e.message:findi("jualicn") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L24) oversight, correct, enemies, living |
| event\_trade · 33 | player:HasItem(1895) == false and Jualicn's Token #1908 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Derasinal.lua#L34) Rune, Bleve, Kromzek, Veeshan, research, against, assist, sacred, given • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Jualicn's Token #1908 + Rune of Bleve #1895 · exp 1000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05538

**Draazak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua)

NPC candidates 120019

**Inputs** · hail / rune / jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L4) yourself, ancient, present, brings, reason · greeting, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L6) however, inquiry, earned, trust · gratitude, standing |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L12) Jualicn, Relinar, knowledge, practice, treasure, release, afraid · request |
| event\_say · 10>13 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L14) however, inquiry, earned, trust · gratitude, standing |
| event\_say · 10>15 | e.message:findi("rune") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L20) Jualicn, present, surely, given, truly, sent |
| event\_say · 18>21 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L22) however, inquiry, earned, trust · gratitude, standing |
| event\_say · 18>23 | e.message:findi("jualicn") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L24) oversight, correct, enemies, living |
| event\_trade · 32 | player:HasItem(1896) == false and Jualicn's Token #1908 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Draazak.lua#L33) Relinar, Rune, Concentration, transgressions, extracting, necessary, against, amongst · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Rune of Concentration #1896 + Jualicn's Token #1908 · exp 1000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05539

**Entariz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua)

NPC candidates 120018

**Inputs** · hail / rune / jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L4) amongst, ancient, studies, cause, heard · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L6) Claws, nothing, decent, snack, done, food |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L12) Jualicn, powerful, release, anyone, sends, rune · question |
| event\_say · 10>13 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L14) Claws, nothing, decent, snack, done, food |
| event\_say · 10>15 | e.message:findi("rune") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L20) Jualicn, excellent, important, informed, however, present |
| event\_say · 18>21 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L22) Claws, nothing, decent, snack, done, food |
| event\_say · 18>23 | e.message:findi("jualicn") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L24) oversight, correct, enemies, living |
| event\_trade · 32 | player:HasItem(1893) == false and Jualicn's Token #1908 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Entariz.lua#L33) Rune, Eradication, Remember, Relinar, Lawyla, instructions, teachings, counting, farewell, requires · request, standing · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Jualicn's Token #1908 + Rune of Eradication #1893 · exp 1000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05540

**Esorpa of the Ring** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Esorpa_of_the_Ring.lua)

NPC candidates 120086

**Inputs** · hail / claws of veeshan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Esorpa_of_the_Ring.lua#L4) Veeshan, Claws, Mother, children, thinking, approve, blight, others · directions |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Esorpa_of_the_Ring.lua#L6) expected, nothing, smell, foul · variable |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Esorpa_of_the_Ring.lua#L8) Ring, Scale, destroy, forth, start · hunt |
| event\_say · 10>11 | e.message:findi("claws of veeshan") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Esorpa_of_the_Ring.lua#L12) Claws, Veeshan, Sent, Temple, collection, forgotten, dreamers, allowed, message · question |
| event\_say · 10>13 | e.message:findi("claws of veeshan") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Esorpa_of_the_Ring.lua#L14) expected, nothing, smell, foul · variable |
| event\_say · 10>15 | e.message:findi("claws of veeshan") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Esorpa_of_the_Ring.lua#L16) Ring, Scale, destroy, forth, start · hunt |

## T05541

**Harla Dar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua)

NPC candidates 120057

**Inputs** · hail / Seen who / klandicar / spirit / yelinak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua#L6) harmed, gone, race, seen, slay · hunt, directions, question |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("Seen who") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua#L8) Frakadar, Klandicar, Necropolis, forbidden, entrance, wandered, calling, sunning |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("klandicar") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua#L10) Klandicar, Necropolis, Ring, Scale, madness, staying, awaits, dragon, enters |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("spirit") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua#L12) Jaled, Dar, Ring, Scale, Phara, Dar's, Due, Trakanon's, Iksar, Necropolis, Given, Trakanon, Powerful, leadership · conflict |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("yelinak") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua#L14) Yelinak, Skyshrine, Servants, Bitter, Kromzek, Knowing, Skyfire, destruction, dangerous, destroyed, consider, obsessed |
| event\_say · 16 | otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua#L17) lost · variable |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 0 and Frakadar's Talisman #27260 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Harla_Dar.lua#L25) Zlandicar, Leave, beginning, promised, comfort, destroy, knowing · hunt, gratitude, standing • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 2 • Faction Kromzek #448 -5 • QuestReward Shroud of the Dar Brood #27261 · XP 150000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05542

**Ionat** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua)

NPC candidates 120017

**Inputs** · hail / jualicn / rune

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L4) presence, research, traveled, against, believe · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L6) Claws, nothing, decent, snack, done, food |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L12) Jualicn, Surely, dediciation, symbolize, speaks, cause · question |
| event\_say · 10>13 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L14) Claws, nothing, decent, snack, done, food |
| event\_say · 10>15 | e.message:findi("jualicn") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L20) Jualicn, practice, whatever, however, release, magics · directions |
| event\_say · 18>21 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L22) Claws, nothing, decent, snack, done, food |
| event\_say · 18>23 | e.message:findi("rune") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L24) oversight, correct, enemies, living |
| event\_trade · 32 | player:HasItem(1894) == false and Jualicn's Token #1908 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Ionat.lua#L33) Rune, Revenge, Hsagra, contributions, remembrance, retribution, amongst, extract · request, gratitude · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Jualicn's Token #1908 + Rune of Revenge #1894 · exp 1000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05543

**Klandicar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua)

NPC candidates 120084

**Inputs** · hail / flood / be around / fly \| free / long past / shackles / kromzek / coldain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L3) Damnation, Sleeper, Avoid, Dragons, Kerafyrm, awakened, revenge, places, surely, dwell · directions, conflict |
| event\_say · 8>9 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L10) Knew, Sooner, mistaken, stopping, happen, rather, flood · question · variable |
| event\_say · 8>11 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L12) dedication, discuss, matters, cause, prove |
| event\_say · 8>13 | e.message:findi("hail") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 16>17 | e.message:findi("flood") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L18) Velious, Starts, Sweeps, Blessing, landscape, leaving, trickle, beings, floods · standing |
| event\_say · 16>19 | e.message:findi("flood") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L20) dedication, discuss, matters, cause, prove |
| event\_say · 16>21 | e.message:findi("flood") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L22) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 24>25 | e.message:findi("be around") → player:GetFactionValue(NPC) \>= 100 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L26) Seeing, Necropolis, different, existence, continue, exciting, happened |
| event\_say · 24>27 | e.message:findi("be around") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L28) dedication, discuss, matters, cause, prove |
| event\_say · 24>29 | e.message:findi("be around") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("fly") or e.message:findi("free") → player:GetFactionValue(NPC) \>= 100 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L34) Dragons, Claws, Ring, Sleeps, Masters, Age, Scale, conspire, enslaved, presence, screams, beyond |
| event\_say · 32>35 | e.message:findi("fly") or e.message:findi("free") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L36) dedication, discuss, matters, cause, prove |
| event\_say · 32>37 | e.message:findi("fly") or e.message:findi("free") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L38) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 40>41 | e.message:findi("long past") → player:GetFactionValue(NPC) \>= 100 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L42) Dragonkind, Dragons, themselves, ourselves, converse, shackles, compete · standing |
| event\_say · 40>43 | e.message:findi("long past") → player:GetFactionValue(NPC) \>= 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L44) dedication, discuss, matters, cause, prove |
| event\_say · 40>45 | e.message:findi("long past") → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L46) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 48>49 | e.message:findi("shackles") → player:GetFactionValue(NPC) \>= 100 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L50) Something, Iksar, Empire, Kromzek, inflexible, revelation, happening, ourselves, anything |
| event\_say · 48>51 | e.message:findi("shackles") → player:GetFactionValue(NPC) \>= 0 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L52) dedication, discuss, matters, cause, prove |
| event\_say · 48>53 | e.message:findi("shackles") → otherwise | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L54) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 56>57 | e.message:findi("kromzek") → player:GetFactionValue(NPC) \>= 100 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L58) Kromzek, Coldain, generations, clinging, trickles, changed, changes · hunt |
| event\_say · 56>59 | e.message:findi("kromzek") → player:GetFactionValue(NPC) \>= 0 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L60) dedication, discuss, matters, cause, prove |
| event\_say · 56>61 | e.message:findi("kromzek") → otherwise | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L62) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 64>65 | e.message:findi("coldain") → player:GetFactionValue(NPC) \>= 100 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L66) Coldain, Kromzek, Dragons, standstill, challenge, doorstep, flexible, knocking |
| event\_say · 64>67 | e.message:findi("coldain") → player:GetFactionValue(NPC) \>= 0 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L68) dedication, discuss, matters, cause, prove |
| event\_say · 64>69 | e.message:findi("coldain") → otherwise | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Klandicar.lua#L70) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T05544

**Makil Rargon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua)

NPC candidates 120079

**Inputs** · hail / al'kabor / research / fusible ore / experiment / fusibility test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua#L5) \[Al'Kabor\] · Makil, Rargon, Kabor, assistant, al'kabor, esteemed, wizard · greeting, question |
| event\_say · 6 | e.message:findi("al'kabor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua#L7) \[research\] · Kabor, Norrath, Combine, Empire, Being, information, fusibility, assistant, currently, al'kabor · question |
| event\_say · 8 | e.message:findi("research") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua#L9) \[fusible ores\] · Kabor, Over, fusibility, conducted, al'kabor, explains, minerals · request • SummonCursorItem Fusibility Study: Part 1 #18290 |
| event\_say · 11 | e.message:findi("fusible ore") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua#L12) \[experiments\] · experiments, considered, conducted, explains, fusible • SummonCursorItem Fusibility Study: Part 2 #18293 |
| event\_say · 14 | e.message:findi("experiment") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua#L15) \[fusibility test\] · While, artifactual, accomplish, fusibility, permission, successful · standing • SummonCursorItem Fusibility Study: Part 3 #18294 |
| event\_say · 17 | e.message:findi("fusibility test") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua#L18) Fill, Empty, Fusible, Ore, Crate, Full, Master, Kabor, developed, different, al'kabor, compound, magical · request • SummonCursorItem Empty Fusible Ore Crate #17408 |
| event\_trade · 26 | Full Crate of Fusible Ore #24069 | [L27 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Makil_Rargon.lua#L27) Excellent, Master, Kabor's, al'kabor's, experiment, creations, fusiblity, contents • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -5 • QuestReward Strength of the Elements #24070 · XP 5000000 · coin math.random(50)c math.random(50)s math.random(50)g math.random(30)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05533

**Scout Charisa** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/%23Scout_Charisa.lua)

NPC candidates 120000

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/%23Scout_Charisa.lua#L3) motions, silent |
| event\_trade · 10 | Scout Tools #29683 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/%23Scout_Charisa.lua#L11) Southern, Storm, Giants, assignment, excitement, following, wandering, wondering · request • Faction Claws of Veeshan #430 8 • Faction Yelinak #436 2 • Faction Kromzek #448 -4 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p • unique\_spawn #a\_Kromzek\_Captain · 120115, 0, 0, -3501, -4868, -108 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3507, -4897, -106, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3496, -4874, -109, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3474, -4863, -114, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3463, -4852, -117, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3452, -4841, -119, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3441, -4830, -122, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3430, -4819, -124, 0 • unique\_spawn Scout\_Charisa · 120001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05545

**Scout Charisa** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Scout_Charisa.lua)

NPC candidates 120000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_trade · 8 | player:GetFactionValue(NPC) \>= 100 and Broken disk #29684 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Scout_Charisa.lua#L9) Ahhh, Commander, Leuz, artifact, arrival, judging, problem, skilled · request, gratitude • Faction Claws of Veeshan #430 25 • Faction Yelinak #436 6 • Faction Kromzek #448 -12 • QuestReward Scout Report #29688 + Robe of Benevolence #29685 · exp 10000 |
| event\_trade · 14 | player:GetFactionValue(NPC) \>= 100 and Robe of Benevolence #29685 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Scout_Charisa.lua#L15) Didn't, packed, though, looks, scout, nice · question • QuestReward Bracer of Benevolence #29686 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | player:GetFactionValue(NPC) \>= 100 and Bracer of Benevolence #29686 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Scout_Charisa.lua#L18) Hmm, martial, better, needs, suit, type • QuestReward Talisman of Benevolence #29687 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 20 | player:GetFactionValue(NPC) \>= 100 and Talisman of Benevolence #29687 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Scout_Charisa.lua#L21) Right, While, interesting, dress-up, started, duties, resume • QuestReward Robe of Benevolence #29685 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T05546

**Sontalak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Sontalak.lua)

NPC candidates 120005

**Inputs** · hail / prove worth / king is dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Sontalak.lua#L3) Dragonkind, Far, accomplish, betters, nothing, slaying, giants · conflict, question · variable |
| event\_say · 4 | e.message:findi("prove worth") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Sontalak.lua#L5) Slaying, Kromzek, creatures, asking, start, weak |
| event\_say · 6 | e.message:findi("king is dead") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/Sontalak.lua#L7) accomplished, understand, having, lunch, proof · question · variable |

## T05547

**The Dragon Sage** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua)

NPC candidates 120066

**Inputs** · hail / who are you / danger / age of scale / other gods / elder age / observations / plant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L3) inquiring, presence, appears, benefit, ghostly · question |
| event\_say · 4 | e.message:findi("who are you") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L5) Dragon, Sage, Takish, Hiz, Norrath, concentrating, distance, appears, dragons, studied · warning |
| event\_say · 6 | e.message:findi("danger") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L7) \[Age of Scale\] · Thousands, Veeshan, Norrath, Age, Scale, created, dragons, beings, called, laying |
| event\_say · 8 | e.message:findi("age of scale") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L9) \[other gods\] · Age, Scale, 3000, controlled, dragons, supreme, notice, lands |
| event\_say · 10 | e.message:findi("other gods") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L11) \[Elder Age\] · Tunare, Mother, Prexus, Oceanlord, Brell, Serilis, Duke, Below, Veeshans, Norrath, Rallos, Zek, Warlord, Elder |
| event\_say · 12 | e.message:findi("elder age") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L13) \[observations\] · Elder, Age, Norath, Velious, observations, skirmishes, continent, prospered, struggled |
| event\_say · 14 | e.message:findi("observations") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L15) \[plant\] · Yelinaks, Kromzek, Porlos, Hsagra, Thus, specifically, determined, particular, advantage, attention · request |
| event\_say · 16 | e.message:findi("plant") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L17) Tomekeepers, Tomekeeper, Maybe, findings, remember, thoughts, dragons, trinket · request, directions • SummonCursorItem Giant Loyalist Token #1782 |
| event\_trade · 25 | Giant Scalebound Tome #1783 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L26) According, Lord, Yelinak's, accomplished, immediately, dragonbane, bloodline, creatures · request, directions, conflict • QuestReward Ornate Reagent Box #17059 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Sealed Reagent Box #1786 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/westwastes/The_Dragon_Sage.lua#L29) Ahhh, Giant, Scalebound, Tome, Porlos, Fury, Lord, Yelinak's, Dragon, Sage, Two, successful, bloodline, contained · request • QuestReward Spell: Porlos' Fury #19469 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


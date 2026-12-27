# Western Wastes · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Kromzek Captain](#q05842) · [a Kromzek warrior](#q05859) · [A sentinel-s voice](#q05843) · [Agent of Druzzil](#q05844) · [Breezeboot Swordrattler](#q05845) · [Derasinal](#q05846) · [Draazak](#q05847) · [Entariz](#q05848) · [Esorpa of the Ring](#q05849) · [Harla Dar](#q05850) · [Ionat](#q05851) · [Julius Oresko](#q05852) · [Klandicar](#q05853) · [Makil Rargon](#q05854) · [Melalafen](#q05855) · [Scout Charisa](#q05841) · [Scout Charisa](#q05856) · [Sontalak](#q05857) · [The Dragon Sage](#q05858)

## Q05842

**a Kromzek Captain** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/%23a_Kromzek_Captain.lua)

NPC candidates 120115

Source text matches [T05534](../../zones/westwastes/t-westwastes.md#t05534). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05859

**a Kromzek warrior** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/a_Kromzek_warrior.lua)

NPC candidates 120121

Source text matches [T05548](../../zones/westwastes/t-westwastes.md#t05548). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05843

**A sentinel-s voice** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/A_sentinel-s_voice.lua)

NPC candidates 120116

Source text matches [T05535](../../zones/westwastes/t-westwastes.md#t05535). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05844

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Agent_of_Druzzil.lua)

NPC candidates 1200021

**Inputs** · Hail / bod

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Agent_of_Druzzil.lua#L5) \[bodies\] · Temple, Veeshan, Zlandicar, Siren's, Grotto, distribution, preventing, encounter, specific, temporal · greeting · variable |
| event\_say · 6 | e.message:findi("bod") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Agent_of_Druzzil.lua#L7) Allow, can't, body · directions, question • CastSpell 982, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05845

**Breezeboot Swordrattler** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Breezeboot_Swordrattler.lua)

NPC candidates 120069

**Inputs** · hail / story / stuck / what.\* supplies / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Breezeboot_Swordrattler.lua#L4) Arr, Swab, Arrgh, Breezeboot, shipwrecked, mizzenmast, escaping, fo'c'sle, playing · request |
| event\_say · 5 | e.message:findi("story") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Breezeboot_Swordrattler.lua#L6) Velious, Figured, Unlike, Iceclad, circumnavigate, understand, continent, starboard, business · directions |
| event\_say · 7 | e.message:findi("stuck") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Breezeboot_Swordrattler.lua#L8) Iceclad, beasties, crawling, overland, supplies, dragons |
| event\_say · 9 | e.message:findi("what.\* supplies") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Breezeboot_Swordrattler.lua#L10) Maybe, supplies, piece, made · directions |
| event\_say · 11 | e.message:findi("help") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Breezeboot_Swordrattler.lua#L12) Cobalt, Scar, Finally, Gather, together, hundred, payment, plunder, likely · request, directions |
| event\_trade · 19 | Huge Drake Wing #27264 + 100 of Waterproofed Rope #27263 + Seaworthy Planking #27262 | [L20 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Breezeboot_Swordrattler.lua#L20) Arrr, Har, assembles, retrieved, looking, perfect, strange · gratitude · variable • QuestReward Breezeboots Frigid Gnasher #27310 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05846

**Derasinal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua)

NPC candidates 120014

**Inputs** · hail / rune / jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L4) Jualicn, dangerous, strangers, against, believe, battle |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L6) Claws, nothing, decent, snack, done, food |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L12) Although, Jualicn, Relinar, protective, release, speaks, surely, quite |
| event\_say · 10>13 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L14) Claws, nothing, decent, snack, done, food |
| event\_say · 10>15 | e.message:findi("rune") → otherwise | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L20) Jualicn, understand, trust, deal, dear · standing |
| event\_say · 18>21 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L22) Claws, nothing, decent, snack, done, food |
| event\_say · 18>23 | e.message:findi("jualicn") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L24) oversight, correct, enemies, living |
| event\_trade · 33 | player:HasItem(1895) == false and Jualicns Token #1908 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Derasinal.lua#L34) Rune, Bleve, Kromzek, Veeshan, research, against, assist, sacred, given • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Jualicns Token #1908 + Rune of Bleve #1895 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05847

**Draazak** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua)

NPC candidates 120019

**Inputs** · hail / rune / jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L4) yourself, ancient, present, brings, reason · greeting, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L6) however, inquiry, earned, trust · gratitude, standing |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L12) Jualicn, Relinar, knowledge, practice, treasure, release, afraid · request |
| event\_say · 10>13 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L14) however, inquiry, earned, trust · gratitude, standing |
| event\_say · 10>15 | e.message:findi("rune") → otherwise | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L20) Jualicn, present, surely, given, truly, sent |
| event\_say · 18>21 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L22) however, inquiry, earned, trust · gratitude, standing |
| event\_say · 18>23 | e.message:findi("jualicn") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L24) oversight, correct, enemies, living |
| event\_trade · 32 | player:HasItem(1896) == false and Jualicns Token #1908 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Draazak.lua#L33) Relinar, Rune, Concentration, transgressions, extracting, necessary, against, amongst · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Rune of Concentration #1896 + Jualicns Token #1908 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05848

**Entariz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua)

NPC candidates 120018

**Inputs** · hail / rune / jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L4) amongst, ancient, studies, cause, heard · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L6) Claws, nothing, decent, snack, done, food |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L12) Jualicn, powerful, release, anyone, sends, rune · question |
| event\_say · 10>13 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L14) Claws, nothing, decent, snack, done, food |
| event\_say · 10>15 | e.message:findi("rune") → otherwise | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L20) Jualicn, excellent, important, informed, however, present |
| event\_say · 18>21 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L22) Claws, nothing, decent, snack, done, food |
| event\_say · 18>23 | e.message:findi("jualicn") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L24) oversight, correct, enemies, living |
| event\_trade · 32 | player:HasItem(1893) == false and Jualicns Token #1908 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Entariz.lua#L33) Rune, Eradication, Remember, Relinar, Lawyla, instructions, teachings, counting, farewell, requires · request, standing · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Jualicns Token #1908 + Rune of Eradication #1893 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05849

**Esorpa of the Ring** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Esorpa_of_the_Ring.lua)

NPC candidates 120086

**Inputs** · hail / claws of veeshan

Source text matches [T05540](../../zones/westwastes/t-westwastes.md#t05540). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05850

**Harla Dar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Harla_Dar.lua)

NPC candidates 120057

**Inputs** · hail / Seen who / klandicar / spirit / yelinak

Source text matches [T05541](../../zones/westwastes/t-westwastes.md#t05541). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05851

**Ionat** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua)

NPC candidates 120017

**Inputs** · hail / jualicn / rune

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 500 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L4) presence, research, traveled, against, believe · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L6) Claws, nothing, decent, snack, done, food |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L8) oversight, correct, enemies, living |
| event\_say · 10>11 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L12) Jualicn, Surely, dediciation, symbolize, speaks, cause · question |
| event\_say · 10>13 | e.message:findi("jualicn") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L14) Claws, nothing, decent, snack, done, food |
| event\_say · 10>15 | e.message:findi("jualicn") → otherwise | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L16) oversight, correct, enemies, living |
| event\_say · 18>19 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 500 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L20) Jualicn, practice, whatever, however, release, magics · directions |
| event\_say · 18>21 | e.message:findi("rune") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L22) Claws, nothing, decent, snack, done, food |
| event\_say · 18>23 | e.message:findi("rune") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L24) oversight, correct, enemies, living |
| event\_trade · 32 | player:HasItem(1894) == false and Jualicns Token #1908 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Ionat.lua#L33) Rune, Revenge, Hsagra, contributions, remembrance, retribution, amongst, extract · request, gratitude · variable • Faction Claws of Veeshan #430 5 • Faction Yelinak #436 1 • Faction Kromzek #448 -2 • QuestReward Jualicns Token #1908 + Rune of Revenge #1894 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05852

**Julius Oresko** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Julius_Oresko.lua)

NPC candidates 120031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Julius_Oresko.lua#L3) survival, dragons, blades, chance, slain · variable |

## Q05853

**Klandicar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Klandicar.lua)

NPC candidates 120084

**Inputs** · hail / flood / be around / fly \| free / long past / shackles / kromzek / coldain

Source text matches [T05543](../../zones/westwastes/t-westwastes.md#t05543). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05854

**Makil Rargon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Makil_Rargon.lua)

NPC candidates 120079

**Inputs** · hail / al'kabor / research / fusible ore / experiment / fusibility test

Source text matches [T05544](../../zones/westwastes/t-westwastes.md#t05544). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05855

**Melalafen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua)

NPC candidates 120126

**Inputs** · hail / aware / master / where / prismatic dragon scale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua#L3) \[aware\] · fleshling, presence, aware |
| event\_say · 4 | e.message:findi("aware") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua#L5) \[Master\] · Master, waiting, hiding, return, await · request |
| event\_say · 6 | e.message:findi("master") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua#L7) \[where he has gone\] · Master, Surely, Jaled, Dar, Mother, Wyrmkind, challenge, jaled'dar, treachery, departed, sleeping · request, hunt, question |
| event\_say · 8 | e.message:findi("where") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua#L9) Veeshan, Mother, desperation, challenge, mightiest, departed, devising · request, directions |
| event\_say · 10 | e.message:findi("prismatic dragon scale") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua#L11) Kerafyrm, Jaled, Dar's, Plan, Dar, jaled'dar's, responsible, compromise, jaled'dar, carrying · request, gratitude, question |
| event\_trade · 18 | Prismatic Dragon Scale #27329 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua#L19) Masters, appropriate, returning, essence, unhappy, imbued · request, gratitude, conflict • QuestReward Essence Lens #2698 · XP 0 · coin 0c 0s 0g 0p • Faction Old Disciples of Kerafyrm #1526 10 • Faction Claws of Veeshan #430 10 • Faction Ring of Scale #304 10 • Faction Kromzek #448 -30 |
| event\_trade · 25 | Essence Lens #2698 | QuestReward Essence Mace #2699 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Essence Mace #2699 | QuestReward Essence Blade #2700 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Essence Blade #2700 | QuestReward Essence Pearl #2748 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Essence Pearl #2748 | QuestReward Essence Ring #2842 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Essence Ring #2842 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Melalafen.lua#L34) meddlesome, creature, mind • QuestReward Essence Lens #2698 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05841

**Scout Charisa** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/%23Scout_Charisa.lua)

NPC candidates 120000

**Inputs** · hail

Source text matches [T05533](../../zones/westwastes/t-westwastes.md#t05533). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05856

**Scout Charisa** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Scout_Charisa.lua)

NPC candidates 120000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_trade · 8 | Broken disk #29684 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Scout_Charisa.lua#L9) Ahhh, Commander, Leuz, artifact, arrival, judging, problem, skilled · request, gratitude • Faction Claws of Veeshan #430 25 • Faction Yelinak #436 6 • Faction Kromzek #448 -12 • QuestReward Scout Report #29688 + Robe of Benevolence #29685 · exp 10000 |
| event\_trade · 14 | Robe of Benevolence #29685 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Scout_Charisa.lua#L15) Didn't, packed, though, looks, scout, nice · question • QuestReward Bracer of Benevolence #29686 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Bracer of Benevolence #29686 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Scout_Charisa.lua#L18) Hmm, martial, better, needs, suit, type • QuestReward Talisman of Benevolence #29687 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Talisman of Benevolence #29687 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Scout_Charisa.lua#L21) Right, While, interesting, dress-up, started, duties, resume • QuestReward Robe of Benevolence #29685 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## Q05857

**Sontalak** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/Sontalak.lua)

NPC candidates 120005

**Inputs** · hail / prove worth / king is dead

Source text matches [T05546](../../zones/westwastes/t-westwastes.md#t05546). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05858

**The Dragon Sage** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/westwastes/The_Dragon_Sage.lua)

NPC candidates 120066

**Inputs** · hail / who are you / danger / age of scale / other gods / elder age / observations / plant

Source text matches [T05547](../../zones/westwastes/t-westwastes.md#t05547). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


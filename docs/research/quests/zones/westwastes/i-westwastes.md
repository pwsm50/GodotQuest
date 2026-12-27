# Western Wastes · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Kromzek Captain](#i07973) · [a Kromzek warrior](#i07990) · [a Lost Tomekeeper](#i07991) · [A sentinel-s voice](#i07974) · [Breezeboot Swordrattler](#i07975) · [Derasinal](#i07976) · [Diddugu](#i07970) · [Disciple of Moon](#i07977) · [disciple of moon trap](#i07992) · [Draazak](#i07978) · [Entariz](#i07979) · [Harla Dar](#i07980) · [Ionat](#i07981) · [Julius Oresko](#i07982) · [Klandicar](#i07983) · [Makil Rargon](#i07984) · [Melalafen](#i07985) · [player](#i07993) · [Scout Charisa](#i07971) · [Scout Pirri](#i07986) · [Sir Elmonious Falmont](#i07987) · [Sontalak](#i07988) · [The Dragon Sage](#i07989) · [Vohnkare](#i07972)

## I07973

**a Kromzek Captain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523a_Kromzek_Captain.lua)

NPC candidates 120115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 900 \* 1000 |
| event\_combat · 8 | e.joined | stop\_timer 'Depop' |
| event\_combat · 10 | otherwise | set\_timer 'Depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'Depop' | depop |

## I07990

**a Kromzek warrior** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/a_Kromzek_warrior.lua)

NPC candidates 120121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 900 \* 1000 |
| event\_combat · 8 | e.joined | stop\_timer 'Depop' |
| event\_combat · 10 | otherwise | set\_timer 'Depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'Depop' | depop |

## I07991

**a Lost Tomekeeper** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/a_Lost_Tomekeeper.lua)

NPC candidates 120131

**Inputs** · Violet Roses \| mage\_epic \| 2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Violet Roses") and qglobals\["mage\_epic"\] == "2" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/a_Lost_Tomekeeper.lua#L7) Stay, clockwise, diligent, anyone, tunips, enemy · question • SummonItem Tome of Primal Fires #15769 |

## I07974

**A sentinel-s voice** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/A_sentinel-s_voice.lua)

NPC candidates 120116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 30, x + 30, y - 30, y + 30, z - 30, z + 30 |
| event\_enter · - | — | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/A_sentinel-s_voice.lua#L15) Beware, Veeshan, None, Dragonkin, Ignore, thoughts, forteit, invades, message, proceed · warning, greeting |
| event\_enter · - | — | depop\_with\_timer |

## I07975

**Breezeboot Swordrattler** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Breezeboot_Swordrattler.lua)

NPC candidates 120069

**Inputs** · hail / long story / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Breezeboot_Swordrattler.lua#L10) Arr, Swab, Arrgh, Breezeboot, shipwrecked, mizzenmast, escaping, fo'c'sle, playing · request |
| event\_say · 11 | e.message:findi("long story") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Breezeboot_Swordrattler.lua#L12) Velious, Figured, Iceclad, circumnavigate, understand, continent, floodiing, starboard · directions |
| event\_say · 13 | e.message:findi("help") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Breezeboot_Swordrattler.lua#L14) Cobalt, Scar, Finally, Gather, together, hundred, payment, plunder, likely · request, directions |
| event\_trade · 19 | Huge Drake Wing #27264 + 100' of Waterproofed Rope #27263 + Seaworthy Planking #27262 | SummonItem Breezeboot's Frigid Gnasher #27310 • AddEXP 60000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07976

**Derasinal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Derasinal.lua)

NPC candidates 120014

**Inputs** · hail / need your rune / aid jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Derasinal.lua#L11) Jualicn, dangerous, strangers, against, believe, battle |
| event\_say · 12 | e.message:findi("need your rune") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Derasinal.lua#L13) Although, Jualicn, Relinar, protective, release, speaks, surely, quite |
| event\_say · 14 | e.message:findi("aid jualicn") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Derasinal.lua#L15) Jualicn, understand, trust, deal, dear · standing |
| event\_trade · 20 | Jualicn's Token #1908 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Derasinal.lua#L21) Rune, Bleve, Kromzek, Veeshan, research, against, assist, sacred, given • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 10 • Faction Kromzek #448 -30 • AddEXP 1000 • SummonItem Rune of Bleve #1895 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07970

**Diddugu** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Diddugu.lua)

Empty file. No dialogue inferred.

## I07977

**Disciple of Moon** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Disciple_of_Moon.lua)

NPC candidates 120138

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Disciple_of_Moon.lua#L6) Prepare, cleansed, soul • set\_timer "depop", 1800 \* 1000 |
| event\_timer · 11 | e.timer=="depop" | depop |

## I07992

**disciple of moon trap** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/disciple_of_moon_trap.lua)

NPC candidates 120137

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 40, NPC.X + 40, NPC.Y - 40, NPC.Y + 40 |
| event\_enter · 11 | qglobals\["monk\_epic"\] == "5" and not el:IsMobSpawnedByNpcTypeID(120138) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/disciple_of_moon_trap.lua#L13) \[prove yourself\] · Moon, Sun, Order, reasoning, darkness, yourself, bright, guides · directions · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/disciple_of_moon_trap.lua#L13) yourself, prove • spawn2 Disciple\_of\_Moon · 120138, 0, 0, NPC.X, NPC.Y, NPC.Z, 205 • depop\_with\_timer |

## I07978

**Draazak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Draazak.lua)

NPC candidates 120019

**Inputs** · hail / ancient rune / jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Draazak.lua#L11) yourself, ancient, present, brings, reason · greeting, question · variable |
| event\_say · 12 | e.message:findi("ancient rune") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Draazak.lua#L13) Jualicn, Relinar, knowledge, practice, treasure, release, afraid · request |
| event\_say · 14 | e.message:findi("jualicn") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Draazak.lua#L15) Jualicn, present, surely, given, truly, sent |
| event\_trade · 20 | Jualicn's Token #1908 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Draazak.lua#L21) Relinar, Rune, Concentration, transgressions, extracting, necessary, against, amongst · variable • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 10 • Faction Kromzek #448 -30 • AddEXP 1000 • SummonItem Rune of Concentration #1896 • SummonItem Jualicn's Token #1908 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07979

**Entariz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Entariz.lua)

NPC candidates 120018

**Inputs** · hail / ancient rune / jualicn sends

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Entariz.lua#L11) amongst, ancient, studies, cause, heard · greeting · variable |
| event\_say · 12 | e.message:findi("ancient rune") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Entariz.lua#L13) Jualicn, powerful, release, anyone, sends, rune · question |
| event\_say · 14 | e.message:findi("jualicn sends") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Entariz.lua#L15) Jualicn, excellent, important, informed, however, present |
| event\_trade · 20 | Jualicn's Token #1908 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Entariz.lua#L21) Rune, Eradication, Remember, Relinar, Lawyla, instructions, teachings, counting, farewell, requires · request, standing · variable • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 10 • Faction Kromzek #448 -30 • AddEXP 1000 • SummonItem Rune of Eradication #1893 • SummonItem Jualicn's Token #1908 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07980

**Harla Dar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Harla_Dar.lua)

NPC candidates 120057

**Inputs** · hail / son

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Harla_Dar.lua#L10) lost · variable |
| event\_say · 11 | e.message:findi("son") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Harla_Dar.lua#L12) harmed, gone, race, seen, slay · hunt, directions, question |
| event\_trade · 17 | Frakadar's Talisman #27260 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Harla_Dar.lua#L18) Zlandicar, Leave, beginning, promised, comfort, destroy, knowing · hunt, gratitude, standing • SummonItem Shroud of the Dar Brood #27261 • AddEXP 150000 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07981

**Ionat** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Ionat.lua)

NPC candidates 120017

**Inputs** · hail / need your rune / aid jualicn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Ionat.lua#L11) presence, research, traveled, against, believe · greeting · variable |
| event\_say · 12 | e.message:findi("need your rune") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Ionat.lua#L13) Jualicn, practice, whatever, however, release, magics · directions |
| event\_say · 14 | e.message:findi("aid jualicn") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Ionat.lua#L15) Jualicn, Surely, dediciation, symbolize, speaks, cause · question |
| event\_trade · 20 | Jualicn's Token #1908 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Ionat.lua#L21) Rune, Revenge, Hsagra, contributions, remembrance, retribution, amongst, extract · request, gratitude · variable • Faction Claws of Veeshan #430 10 • Faction Yelinak #436 10 • Faction Kromzek #448 -30 • AddEXP 1000 • SummonItem Rune of Revenge #1894 • SummonItem Jualicn's Token #1908 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07982

**Julius Oresko** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Julius_Oresko.lua)

NPC candidates 120031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Julius_Oresko.lua#L6) survival, dragons, blades, chance, slain · variable |

## I07983

**Klandicar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua)

NPC candidates 120084

**Inputs** · hail / flood / around / free / long past / shackles / kromzek / coldain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L4) Knew, Sooner, mistaken, stopping, happen, rather, flood · question · variable |
| event\_say · 2>5 | player:GetFaction(NPC) \<= 5 → e.message:findi("flood") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L6) Velious, Starts, Sweeps, Blessing, landscape, leaving, trickle, beings, floods · standing |
| event\_say · 2>7 | player:GetFaction(NPC) \<= 5 → e.message:findi("around") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L8) Seeing, Necropolis, different, existence, continue, exciting, happened |
| event\_say · 2>9 | player:GetFaction(NPC) \<= 5 → e.message:findi("free") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L10) Dragons, Claws, Ring, Sleeps, Masters, Age, Scale, conspire, enslaved, presence, screams, beyond |
| event\_say · 2>11 | player:GetFaction(NPC) \<= 5 → e.message:findi("long past") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L12) Dragonkind, Dragons, themselves, ourselves, converse, shackles, compete · standing |
| event\_say · 2>13 | player:GetFaction(NPC) \<= 5 → e.message:findi("shackles") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L14) Something, Iksar, Empire, Kromzek, inflexible, revelation, happening, ourselves, anything |
| event\_say · 2>15 | player:GetFaction(NPC) \<= 5 → e.message:findi("kromzek") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L16) Kromzek, Coldain, generations, clinging, trickles, changed, changes · hunt |
| event\_say · 2>17 | player:GetFaction(NPC) \<= 5 → e.message:findi("coldain") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Klandicar.lua#L18) Coldain, Kromzek, Dragons, standstill, challenge, doorstep, flexible, knocking |

## I07984

**Makil Rargon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua)

NPC candidates 120079

**Inputs** · hail / al'kabor / research / fusible ore / experiment / fusibility test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua#L7) \[Al'Kabor\] · Makil, Rargon, Kabor, assistant, al'kabor, esteemed, wizard · greeting, question |
| event\_say · 8 | e.message:findi("al'kabor") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua#L9) \[research\] · Kabor, Norrath, Combine, Empire, Being, information, fusibility, assistant, currently, al'kabor · question |
| event\_say · 10 | e.message:findi("research") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua#L11) \[fusible ores\] · Kabor, Over, fusibility, conducted, al'kabor, explains, minerals · request • SummonItem Fusibility Study: Part 1 #18290 |
| event\_say · 13 | e.message:findi("fusible ore") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua#L14) \[experiments\] · experiments, considered, conducted, explains, fusible • SummonItem Fusibility Study: Part 2 #18293 |
| event\_say · 16 | e.message:findi("experiment") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua#L17) \[fusibility test\] · While, artifactual, accomplish, fusibility, permission, successful · standing • SummonItem Fusibility Study: Part 3 #18294 |
| event\_say · 19 | e.message:findi("fusibility test") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua#L20) Fill, Empty, Fusible, Ore, Crate, Full, Master, Kabor, developed, different, al'kabor, compound, magical · request • SummonItem Empty Fusible Ore Crate #17408 |
| event\_trade · 28 | Full Crate of Fusible Ore #24069 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Makil_Rargon.lua#L29) Excellent, Master, Kabor's, al'kabor's, experiment, creations, fusiblity, contents • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -5 • QuestReward Strength of the Elements #24070 · XP 500000 · coin 0c 0s 0g 28p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07985

**Melalafen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua)

NPC candidates 120126

**Inputs** · hail / who / master / where / prismatic dragon scale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | eq.get\_spawn\_condition("sleeper", 0, 4) ~= 2 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L10) Kerafyrm, awakened, master, return, sleeps · request |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L14) fleshling, presence, aware |
| event\_say · 15 | e.message:findi("who") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L16) Master, waiting, hiding, return, await · request |
| event\_say · 17 | e.message:findi("master") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L18) Master, Surely, Jaled, Dar, Mother, Wyrmkind, challenge, jaled'dar, treachery, departed, sleeping · request, hunt, question |
| event\_say · 19 | e.message:findi("where") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L20) Veeshan, Mother, desperation, challenge, mightiest, departed, devising · request, directions |
| event\_say · 21 | e.message:findi("prismatic dragon scale") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L22) Kerafyrm, Jaled, Dar's, Plan, Dar, jaled'dar's, responsible, compromise, jaled'dar, carrying · request, gratitude, question |
| event\_trade · 27 | eq.get\_spawn\_condition("sleeper", 0, 4) ~= 2 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L28) Kerafyrm, awakened, master, return, sleeps · request • return\_items NPC, player, e.trade |
| event\_trade · 32 | Prismatic Dragon Scale #27329 + Sleeper's Key #27265 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Melalafen.lua#L33) Masters, appropriate, returning, essence, unhappy, imbued · request, gratitude, conflict • AddEXP 5000000 • Faction Disciples of Kerafyrm #1623 10 • Faction Claws of Veeshan #430 10 • Faction Ring of Scale #304 10 • Faction Kromzek #448 -30 • SummonItem Essence Lens #2698 |
| event\_trade · 40 | Essence Lens #2698 | SummonItem Essence Mace #2699 |
| event\_trade · 42 | Essence Mace #2699 | SummonItem Essence Blade #2700 |
| event\_trade · 44 | Essence Blade #2700 | SummonItem Essence Pearl #2748 |
| event\_trade · 46 | Essence Pearl #2748 | SummonItem Essence Ring #2842 |
| event\_trade · 48 | Essence Ring #2842 | SummonItem Essence Lens #2698 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07993

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 5 | qglobals\["ranger\_epic"\] == "1" and qglobals\["ranger\_epic\_wyv"\] == nil and not el:IsMobSpawnedByNpcTypeID(120136) | unique\_spawn a\_neuralgic\_huntress · 120136, 21, 0, -2671, 1038, -23, 188 • set\_global "ranger\_epic\_wyv", "1", 3, "H2" |
| event\_loot · 12>14>15 | NPC:Class() == "Shadow Knight" and e.item.ID == 55901 → qglobals\["shadowknight\_epic"\] == "8" → qglobals\["sk\_westwastes"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "sk\_westwastes", "1", 5, "F" |

## I07971

**Scout Charisa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Scout_Charisa.lua)

NPC candidates 120000

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Scout_Charisa.lua#L11) motions, silent |
| event\_spawn · 16 | NPC.NPCTypeID == 120613 | set\_timer "despawn", 900000 |
| event\_timer · 22 | e.timer == "despawn" | stop\_timer "despawn" • depop |
| event\_trade · 29 | NPC.NPCTypeID == 120000 and Scout Tools #29683 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Scout_Charisa.lua#L30) Southern, Storm, Giants, They've, assignment, excitement, following, wandering, wondering · request • Faction Claws of Veeshan #430 8 • Faction Yelinak #436 2 • Faction Kromzek #448 -4 • AddEXP 100000 • unique\_spawn #a\_Kromzek\_Captain · 120115, 0, 0, -3501, -4868, -108, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3507, -4897, -106, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3496, -4874, -109, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3474, -4863, -114, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3463, -4852, -117, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3452, -4841, -119, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3441, -4830, -122, 0 • spawn2 a\_Kromzek\_warrior · 120121, 0, 0, -3430, -4819, -124, 0 • spawn2 #Scout\_Charisa · 120613, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 45 | Broken disk #29684 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Scout_Charisa.lua#L52) Ahhh, Commander, Leuz, artifact, arrival, judging, problem, skilled · request, gratitude • Faction Claws of Veeshan #430 25 • Faction Yelinak #436 6 • Faction Kromzek #448 -12 • SummonItem Scout Report #29688 • SummonItem Robe of Benevolence #29685 • AddEXP 100000 |
| event\_trade · 53 | Robe of Benevolence #29685 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Scout_Charisa.lua#L55) Didn't, packed, though, looks, scout, nice · question • SummonItem Bracer of Benevolence #29686 |
| event\_trade · 56 | Bracer of Benevolence #29686 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Scout_Charisa.lua#L58) Hmm, martial, better, needs, suit, type • SummonItem Talisman of Benevolence #29687 |
| event\_trade · 59 | Talisman of Benevolence #29687 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Scout_Charisa.lua#L61) Right, While, interesting, dress-up, started, duties, resume • SummonItem Robe of Benevolence #29685 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07986

**Scout Pirri** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Scout_Pirri.lua)

NPC candidates 120132

**Inputs** · hail \| cleric\_epic \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "5" and e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Scout_Pirri.lua#L6) clasped, fingers, anyone, prying, glory · question • depop\_with\_timer • spawn2 #Scout\_Pirri · 120112, 0, 0, 2307, 889, -21.875, 306 |

## I07987

**Sir Elmonious Falmont** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Sir_Elmonious_Falmont.lua)

NPC candidates 120133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → qglobals\["shadowknight\_epic"\] == "8" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Sir_Elmonious_Falmont.lua#L7) learn, evil, knew, soon · trade • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07988

**Sontalak** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Sontalak.lua)

NPC candidates 120005

**Inputs** · hail / prove my worth / king is dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \>= 5 → e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Sontalak.lua#L4) Dragonkind, Far, accomplish, betters, nothing, slaying, giants · conflict · variable |
| event\_say · 2>5 | player:GetFaction(NPC) \>= 5 → e.message:findi("prove my worth") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Sontalak.lua#L6) Slaying, Kromzek, creatures, asking, start, weak |
| event\_say · 2>7 | player:GetFaction(NPC) \>= 5 → e.message:findi("king is dead") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/Sontalak.lua#L8) accomplished, understand, having, morsel, lunch · question |

## I07989

**The Dragon Sage** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua)

NPC candidates 120066

**Inputs** · hail / who are you / danger / age of scale / other gods / elder age / observations / plant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L10) presence, appears, ghostly, figure, though • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L11) question • [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L12) inquiring, benefit, asks |
| event\_say · 13 | e.message:findi("who are you") | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L14) concentrating, distance, appears, begins, figure • [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L15) begins, smile • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L16) Dragon, Sage, Takish, Hiz, Norrath, dragons, studied, elven, lived, city • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L17) \[danger\] · Norrath, danger, living, among, world · warning |
| event\_say · 18 | e.message:findi("danger") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L19) \[Age of Scale\] · Thousands, Veeshan, Norrath, Age, Scale, created, dragons, beings, called, laying |
| event\_say · 20 | e.message:findi("age of scale") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L21) \[other gods\] · Age, Scale, 3000, controlled, dragons, supreme, notice, lands |
| event\_say · 22 | e.message:findi("other gods") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L23) \[Elder Age\] · Tunare, Mother, Prexus, Oceanlord, Brell, Serilis, Duke, Below, Veeshans, Norrath, Rallos, Zek, Warlord, Elder |
| event\_say · 24 | e.message:findi("elder age") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L25) \[observations\] · Elder, Age, Norath, Velious, observations, skirmishes, continent, prospered, struggled |
| event\_say · 26 | e.message:findi("observations") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L27) \[plant\] · Yelinaks, Kromzek, Porlos, Hsagra, Thus, specifically, determined, particular, advantage, attention · request |
| event\_say · 28 | e.message:findi("plant") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L29) Tomekeepers, Tomekeeper, Maybe, findings, remember, thoughts, dragons, trinket · request, directions • SummonItem Giant Loyalist Token #1782 |
| event\_trade · 35 | Giant Scalebound Tome #1783 | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L36) immediately, begins, guide, takes, says • [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L37) According, Lord, Yelinaks, accomplished, dragonbane, bloodline, creatures, properly · request, directions, conflict • SummonItem Ornate Reagent Box #17059 |
| event\_trade · 39 | Sealed Reagent Box #1786 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L40) Ahhh, Giant, Scalebound, Tome, Porlos, Fury, Lord, Yelinaks, successful, bloodline, contained, knowledge, powerful · request • [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L41) scroll, hands, says • [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/The_Dragon_Sage.lua#L42) Two, energies, peridots, required, channel, enhance • SummonItem Spell: Porlos' Fury #19469 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07972

**Vohnkare** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Vohnkare.lua)

NPC candidates 120130

**Inputs** · hail \| Enchanter / crystal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") and player:Class()=="Enchanter" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Vohnkare.lua#L7) mortal, seek · directions, question |
| event\_say · 8 | e.message:findi("crystal") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Vohnkare.lua#L9) Tenebrous, Mountains, rambling, servants, together, volatile, crystal · request, conflict |
| event\_trade · 15 | ? #52965 and player:HasItem(52952) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(119184) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westwastes/%2523Vohnkare.lua#L16) concoctions, properties, protective, crystal, vampyre · conflict, question • AddEXP 10000 • SummonItem ? #52956 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


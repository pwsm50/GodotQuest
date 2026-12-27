# Najena · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a visiting priestess](#t02429) · [Akksstaff](#t02426) · [Linara Parlone](#t02427) · [Rathyl](#t02428)

## T02429

**a visiting priestess** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua)

NPC candidates 44107

**Inputs** · hail / willing / no / yes i have / what.\* ankexfen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L5) Najena, champion, sent · greeting, question · variable |
| event\_say · 6 | e.message:findi("willing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L7) Aerthane, Zitherak, Priestess, Innoruk, Ankexfen, d'zitherak, ancient, fabled, seeker, heard · question · variable |
| event\_say · 8 | e.message:findi("no") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L9) Xxorb, Away, intoxicated, weak-minded, controlled, surprised, creature · standing, question |
| event\_say · 10 | e.message:findi("yes i have") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L11) Ankexfen, creature, yourself, amused, feeble, heard · question |
| event\_say · 12 | e.message:findi("what.\* ankexfen") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L13) Thousands, Norrath, Ankexfen's, However, Upon, Ankexfen, Priests, Innoruuk, understanding, environments, exterminated, environment, retribution · request, gratitude |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L19) disassembles, evilly, wooden, forth, grins |
| event\_trade · 21 | Ice Crystal Staff #6323 + Fire Crystal Staff #6324 + Slime Crystal Staff #6335 + Water Crystal Staff #6336 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L22) incantation, disappears, assembles, muttered, cackles • Faction Priests of Innoruuk #340 100 • Faction King Naythox Thex #278 15 • Faction Priests of Marr #362 -34 • Faction Clerics of Tunare #226 -25 • Faction Priests of Life #341 -15 • Faction Primordial Malice #1522 -400 • QuestReward Scroll of Flayed Goblin Skin #18401 · XP 132775 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 33 | returned | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/a_visiting_priestess.lua#L34) Staff, Ankexfen, bargain, pieces, part · request |

## T02426

**Akksstaff** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Akksstaff.lua)

NPC candidates 44063

**Inputs** · hail / tell me about magi'kot / wish to hear more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Akksstaff.lua#L3) Foolish, business, beggars, waiting, loose, state · question · variable |
| event\_say · 4 | e.message:findi("tell me about magi'kot") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Akksstaff.lua#L5) Magi'kot, Orb, Mastery, elementalist, surrounded, departure, elements, learning · question |
| event\_say · 6 | e.message:findi("wish to hear more") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Akksstaff.lua#L7) Mastery, Najena's, trespassers, carefully, followers, punishing, treasures · request |
| event\_trade · 14 | Torn Page of Mastery Fire #28027 + Torn Page of Mastery Wind #28028 + Torn Page of Mastery Earth #28029 + Torn Page of Mastery Water #28030 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Akksstaff.lua#L15) Rykas, shriveled, complete, exercise, cordial, sickens · standing · variable • QuestReward Words of Mastery #28004 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02427

**Linara Parlone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Linara_Parlone.lua)

NPC candidates 44057

**Inputs** · hail / help / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Linara_Parlone.lua#L5) \[help\] · terribly, worried, family, horrid, place |
| event\_say · 6 | e.message:findi("help") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Linara_Parlone.lua#L7) \[key\] · restraints, escape · directions |
| event\_say · 8 | e.message:findi("key") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Linara_Parlone.lua#L9) Last, Najena's, traveling, estate, priest, though, heard · standing |
| event\_trade · 16 | A Tarnished Bronze Key #12269 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Linara_Parlone.lua#L17) father, reward, safety, note · request, gratitude • Faction Keepers of the Art #275 10 • Faction King Tearis Thex #279 2 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -2 • QuestReward A Folded Note #5573 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02428

**Rathyl** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/najena/Rathyl.lua)

NPC candidates 44055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Rathyl\_reincarnate · 44104, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |


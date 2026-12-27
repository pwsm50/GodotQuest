# Najena · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a visiting priestess](#i03968) · [Akksstaff](#i03966) · [Akksstaff\`s Minion](#i03965) · [Linara Parlone](#i03967) · [Rathyl](#i03964)

## I03968

**a visiting priestess** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/a_visiting_priestess.lua)

NPC candidates 44107

**Inputs** · hail / champion / not heard of the staff \| not heard of this relic / have heard of this relic / happened to the Ankexfen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/a_visiting_priestess.lua#L7) Najena, champion, sent · greeting, question · variable |
| event\_say · 8 | e.message:findi("champion") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/a_visiting_priestess.lua#L9) Staff, Ankexfen, champion, heard · question |
| event\_say · 10 | e.message:findi("not heard of the staff") or e.message:findi("not heard of this relic") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/a_visiting_priestess.lua#L11) Xxorb, Away, intoxicated, weak-minded, controlled, surprised, creature · standing, question |
| event\_say · 12 | e.message:findi("have heard of this relic") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/a_visiting_priestess.lua#L13) Long, Ankexfen, Hazeg, Rallos, Zek, Elder, Age, Plane, Earth, Alas, Planes, Power, counterparts, intelligent |
| event\_say · 14 | e.message:findi("happened to the Ankexfen") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/a_visiting_priestess.lua#L15) Thousands, Norrath, Ankexfen's, However, Upon, Ankexfen, Priests, Innoruuk, understanding, environments, exterminated, environment, retribution · request, gratitude |
| event\_trade · 21 | Ice Crystal Staff #6323 + Fire Crystal Staff #6324 + Slime Crystal Staff #6335 + Water Crystal Staff #6336 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/a_visiting_priestess.lua#L22) incantation, disappears, assembles, muttered, cackles • Faction Priests of Innoruuk #340 20 • Faction King Naythox Thex #278 20 • Faction Priests of Marr #362 -60 • Faction Clerics of Tunare #226 -60 • Faction Priests of Life #341 -60 • Faction Primordial Malice #1522 -60 • AddEXP 132775 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03966

**Akksstaff** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Akksstaff.lua)

NPC candidates 44063

**Inputs** · hail / tell me about magi'kot / wish to hear more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Akksstaff.lua#L7) Foolish, business, beggars, waiting, loose, state · question · variable |
| event\_say · 8 | e.message:findi("tell me about magi'kot") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Akksstaff.lua#L9) Magi'kot, Orb, Mastery, elementalist, surrounded, departure, elements, learning · question |
| event\_say · 10 | e.message:findi("wish to hear more") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Akksstaff.lua#L11) Mastery, Najena's, trespassers, carefully, followers, punishing, treasures · request |
| event\_trade · 17 | eq.handin({\[28027\] = 1, \[28028\] = 1, \[28029\] = 1, \[28030\] = 1}) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Akksstaff.lua#L18) Rykas, shriveled, complete, exercise, cordial, sickens · standing · variable • SummonItem Words of Mastery #28004 • depop\_with\_timer |

## I03965

**Akksstaff\`s Minion** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/44108.lua)

NPC candidates 44108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "adds", 5\*1000 |
| event\_combat · 6 | otherwise | set\_timer "depop", 1000 |
| event\_timer · 12 | e.timer=="adds" and numadds \<10 | spawn2 Host\_of\_Akksstaff · 44109, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 15 | e.timer=="depop" | depop |
| event\_death\_complete · - | — | set\_global "ask\_minion\_dead", "1", 3, "M5" |

## I03967

**Linara Parlone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Linara_Parlone.lua)

NPC candidates 44057

**Inputs** · hail / help / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Linara_Parlone.lua#L7) \[help\] · terribly, worried, family, horrid, place |
| event\_say · 8 | e.message:findi("help") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Linara_Parlone.lua#L9) \[key\] · restraints, escape · directions |
| event\_say · 10 | e.message:findi("key") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Linara_Parlone.lua#L11) Last, Najena's, traveling, estate, priest, though, heard · standing |
| event\_trade · 17 | Tarnished Bronze Key #12269 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/Linara_Parlone.lua#L18) Felwithe, handsomely, service, escape, father, reward · request, gratitude · variable • SummonItem Folded Note #5573 • Faction Keepers of the Art #275 10 • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 2 • Faction The Dead #239 -2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03964

**Rathyl** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/najena/%2523Rathyl.lua)

NPC candidates 44024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Rathyl\_reincarnate · 44104, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |


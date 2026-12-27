# Eastern Plains of Karana · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Althele](#t00647) · [Broon](#t00648) · [Dark Elf Corruptor](#t00649) · [Dark Elf Reaver](#t00645) · [Dark Elf Reaver](#t00646) · [Droon](#t00650) · [Felodius Sworddancer](#t00651) · [Ganelorn Oast](#t00652) · [Guard Elias](#t00644) · [Milea Clothspinner](#t00653) · [Nuien](#t00654) · [Proon](#t00655) · [Sionae](#t00656) · [Sir Morgan](#t00657) · [Squire Wimbley](#t00658) · [Teloa](#t00659) · [Tenal Redblade](#t00660) · [Theoris Bladespur](#t00661) · [Tholris](#t00662) · [Vance Bearstalker](#t00663)

## T00647

**Althele** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Althele.lua)

NPC candidates 15044

**Inputs** · hail / balance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Althele.lua#L5) \[out of balance\] · Beautiful, normally, balance, friend, lately, sense · greeting, question |
| event\_say · 6 | e.message:findi("balance") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Althele.lua#L7) foreboding, daughters, nothing, problem, nature |
| event\_trade · 13 | Worn Dark Metal Coin #20448 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Althele.lua#L14) Telin, Sionae, clothing, gravely, present, tidings, amulet · request, directions, trade • QuestReward Braided Grass Amulet #20450 • unique\_spawn Sionae · 15178, 0, 0, -1595, -2595, 4, 127 |
| event\_trade · 17 | Fleshbound Tome #20452 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Althele.lua#L18) Tholris, Dire, Innoruuk, Tunare, Karana, instructions, impossible, difficult, whispers, allowed · request · variable • QuestReward Earth Stained Note #18959 · XP 100000 · coin 0c 0s 0g 0p • depop 15178 • depop 15167 • depop 15170 • depop\_with\_timer 15043 • depop\_with\_timer 15042 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 31 | e.signal == 1 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Althele.lua#L32) Tunare, Karana, Innoruuk, Heed, sacrifice, protect, schemes, duties, failed · request |

## T00648

**Broon** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Broon.lua)

NPC candidates 15051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Proon · brofath, 7, 0, 807, 2105, 135, 0 |

## T00649

**Dark Elf Corruptor** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Dark_Elf_Corruptor.lua)

NPC candidates 15153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 600000 |
| event\_timer · - | — | stop\_timer "despawn" |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | stop\_timer "despawn" |
| event\_waypoint\_arrive · 16>17 | e.wp == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(15044) | [L18 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Dark_Elf_Corruptor.lua#L18) Innoruuk, claims, souls, land |
| event\_waypoint\_arrive · 16 | e.wp == 2 | depop 15150 • depop 15000 • depop 15178 • depop 15167 • depop 15170 • depop\_with\_timer 15043 • depop\_with\_timer 15042 • depop\_with\_timer 15044 • depop |

## T00645

**Dark Elf Reaver** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/15000.lua)

NPC candidates 15000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7>8 | e.wp == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(15044) | [L9 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/15000.lua#L9) Innoruuk, claims, souls, land |
| event\_waypoint\_arrive · 7 | e.wp == 2 | depop 15178 • depop 15167 • depop 15170 • depop\_with\_timer 15043 • depop\_with\_timer 15042 • depop\_with\_timer 15044 • depop 15153 • depop 15150 • depop |

## T00646

**Dark Elf Reaver** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/15150.lua)

NPC candidates 15150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7>8 | e.wp == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(15044) | [L9 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/15150.lua#L9) Innoruuk, claims, souls, land |
| event\_waypoint\_arrive · 7 | e.wp == 2 | depop 15178 • depop 15167 • depop 15170 • depop\_with\_timer 15043 • depop\_with\_timer 15042 • depop\_with\_timer 15044 • depop 15153 • depop 15000 • depop |

## T00650

**Droon** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Droon.lua)

NPC candidates 15138

See the source for control flow or shared behavior.

## T00651

**Felodius Sworddancer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua)

NPC candidates 15059

**Inputs** · hail / story / gnome / forest / ogre legend / excitement / gods / well / shimmered / battle / encampment / winds / thought / blades / tested / scabbard / entrance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L3) \[story\] · Felodious, Sworddancer, storyteller, travelling, historian, story, care · greeting, question · variable |
| event\_say · 4 | e.message:findi("story") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L5) \[ogre / gnome\] · kobold, legend, cried, gnome, story · question |
| event\_say · 6 | e.message:findi("gnome") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L7) \[forest\] · Anon, Faydark, clockworks, ak'anon, decided, kobolds, outside |
| event\_say · 8 | e.message:findi("forest") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L9) \[excitement\] · Kobolds, Anon, excitement, direction, dragging, laughing, sprinted · hunt |
| event\_say · 10 | e.message:findi("ogre legend") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L11) \[gods\] · Suteng, Rallos, Zek, champion, children, creation, against, laughed |
| event\_say · 12 | e.message:findi("excitement") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L13) \[entrance\] · Angered, Anon, attacking, entrance, stations, ak'anon, another |
| event\_say · 14 | e.message:findi("gods") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L15) \[well\] · Suteng, Rallos, Zek, displeased, combatant, confident, respected, warrior's |
| event\_say · 16 | e.message:findi("well") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L17) \[shimmered\] · Sparkling, sapphires, shimmered, diamonds, ornately, covered |
| event\_say · 18 | e.message:findi("shimmered") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L19) \[battle\] · Suteng, Lord, Rallos, Zek, reverence, gathered, powerful, warriors, control · hunt, directions, warning, standing |
| event\_say · 20 | e.message:findi("battle") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L21) \[encampment\] · Finally, Suteng, encampment, hillside, suitable, traveled, charged |
| event\_say · 22 | e.message:findi("encampment") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L23) \[winds\] · Suteng, Ignoring, bloodlust, scattered, powerful, spurring, ancient · hunt, conflict |
| event\_say · 24 | e.message:findi("winds") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L25) \[thought\] · Suteng, blood-soaked, companions, contempt, downfall, powerful · conflict |
| event\_say · 26 | e.message:findi("thought") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L27) \[blades\] · Without, Suteng, slaughtering, companions, enchanted, valiantly, whirlwind · conflict |
| event\_say · 28 | e.message:findi("blades") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L29) \[tested\] · Rallos, Zek, Suteng, battlefield, explaining, remaining, appeared, laughter |
| event\_say · 30 | e.message:findi("tested") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L31) \[scabbard\] · Norrath, scabbard, suitable, warrior, weapons, across · directions |
| event\_say · 32 | e.message:findi("scabbard") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L33) scabbard, smallest, warrior, charge, family |
| event\_say · 34 | e.message:findi("entrance") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Felodius_Sworddancer.lua#L35) Kobolds, clockwork, following, screamed, vicious, fixing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00652

**Ganelorn Oast** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Ganelorn_Oast.lua)

NPC candidates 15056

**Inputs** · hail / call of flame

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Ganelorn_Oast.lua#L3) notorious, tracking, poacher, quiet |
| event\_say · 4 | e.message:findi("call of flame") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Ganelorn_Oast.lua#L5) dedicated, consider, forester, teaching, suppose · question |
| event\_trade · 12 | A love letter (Sealed) #20876 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Ganelorn_Oast.lua#L13) Hmm, Scented, Lily, Kithicor, rattlesnakes, fragrance, delicacy, familiar, griffins · request, question • Faction Faydarks Champions #246 5 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • QuestReward Albino Rattlesnake Eggs #20877 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Symbol of Achievement #20878 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Ganelorn_Oast.lua#L21) Kithicor, Lily's, Devin, Aanina, Rockfinder, Lily, adamantine, smoldering, equipment, following, purchased · request • QuestReward A note of credit #20879 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 23 | A burnt sash #20881 + A Gift #20880 + Adamantite Band #10151 + Electrum-Bladed Wakizashi #5408 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Ganelorn_Oast.lua#L24) distance, destroy, hunting, final, sense · hunt • unique\_spawn Vance\_Bearstalker · 15183, 0, 0, -800, -2712, 15.6, 138 • Faction Faydarks Champions #246 100 • Faction King Tearis Thex #279 25 • Faction Clerics of Tunare #226 25 • Faction Soldiers of Tunare #310 25 • Faction Crushbone Orcs #234 -25 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | A Poacher's Head #20882 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Ganelorn_Oast.lua#L33) Norrath, forester, present, brings, finest, flames · standing · variable • Faction Faydarks Champions #246 100 • Faction King Tearis Thex #279 25 • Faction Clerics of Tunare #226 25 • Faction Soldiers of Tunare #310 25 • Faction Crushbone Orcs #234 -25 • QuestReward Spell: Call of Flame #15691 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00644

**Guard Elias** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/%23Guard_Elias.lua)

NPC candidates 15193

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/%23Guard_Elias.lua#L3) Milea, Soon, Nerissa, unfortunate, afterlife, friends, words, join · greeting, question • signal Milea\_Clothspinner · 15118, 1, 4000 |
| event\_signal · 9 | e.signal == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/%23Guard_Elias.lua#L10) thought |

## T00653

**Milea Clothspinner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua)

NPC candidates 15118

**Inputs** · hail / qeynos / hall of steel / somewhere else / kane / antonius / nerissa

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L4) \[from Qeynos / somewhere else\] · Qeynos, adventurer, somewhere, fellow · greeting, question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("qeynos") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L6) \[Hall of Steel\] · Hall, Steel, Qeynos, trained, warrior, become, sister, calls |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hall of steel") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L8) Hall, Steel, Antonica, Ebon, Strongbear, Norrath, Maybe, adventurer, greatest, training, warriors, trained · directions |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("somewhere else") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L10) \[Hall of Steel\] · Safe, Hall, Steel, peaceful, trained, found, quite, city · greeting |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("kane") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L12) Kane, Bayle, Hall, Steel, Qeynos, Ebon, Strongbear, Antonius, swordsman, students, together, brother, quite |
| event\_say · 2>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("antonius") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L14) Antonius, Bayle, Qeynos, Kane, Guards, Two, protection, brothers, backing, captain, kingdom |
| event\_say · 2>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("nerissa") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L16) Nerissa, Clothspinner, Qeynos, Kane, Bayle, adventure, promise, yearned, family, friend · standing |
| event\_say · 18 | otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L19) Steel, Warriors, bloody, member, abide, blade, force · standing |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 0 and A Tattered Note #18801 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L27) Nerissa, Kane, handkerchief, suspicions, contacted, thankful, danger · gratitude, warning • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 2 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 2 • QuestReward Monogrammed Cloth #13302 · XP 2000 · coin 0c 0s 0g 0p • unique\_spawn #Guard\_Elias · 15193, 11, 0, -5521, -1870, 3, 226 |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 100 and Sealed Note #18934 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L37) Plagus, Steel, Warriors, Plague, Freeport, journey, thought, called, ground, little · directions • Faction Steel Warriors #311 5 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward pool Blackened Iron Coif #3040 \| Fur Lined Shoes #1037 \| Backpack #17005 \| Small Lantern #13003 \| Gold Ring #10008 \| Cloth Shawl #1005 \| Ruined Rawhide Leggings #8791 \| Damask Cap #1331 \| Grizzly Hide Cloak #2910 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 50 | e.signal == 1 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Milea_Clothspinner.lua#L51) Okay, traitorous, dealt, guard, let's • signal #Guard\_Elias · 15193, 1, 5000 |

## T00654

**Nuien** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Nuien.lua)

NPC candidates 15167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 3600000 |
| event\_timer · - | — | stop\_timer "despawn" |
| event\_timer · - | — | depop |
| event\_trade · 13 | Frayed Braided Grass Amulet #20451 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Nuien.lua#L14) Teloa, done, last, next · directions • QuestReward Frayed Braided Grass Amulet #20451 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Teloa · 15170, 0, 0, -2854, -3840, 126.5, 61.8 • move\_to -1581, -3682, -18, 236, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 23 | e.signal == 1 | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Nuien.lua#L24) growls, earth, power, seeps • CastSpell 790, NPC.ID |

## T00655

**Proon** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Proon.lua)

NPC candidates 15160

See the source for control flow or shared behavior.

## T00656

**Sionae** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sionae.lua)

NPC candidates 15178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 3600000 |
| event\_timer · - | — | stop\_timer "despawn" |
| event\_timer · - | — | depop |
| event\_trade · 13 | Braided Grass Amulet #20450 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sionae.lua#L14) Nuien, gathering, amulet, third, meet · request • QuestReward Frayed Braided Grass Amulet #20451 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Nuien · 15167, 0, 0, 300, -3657, 3, 183 • move\_to -1595, -3670, -18, 0, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 23 | e.signal == 1 | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sionae.lua#L24) gathering, shivers, above, flows, power • CastSpell 790, NPC.ID |

## T00657

**Sir Morgan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua)

NPC candidates 15045

**Inputs** · hail / escort / travel alone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 9 | e.wp == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L10) Wimbley, chap · greeting |
| event\_waypoint\_arrive · 11 | e.wp == 8 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L12) Almost |
| event\_waypoint\_arrive · 13 | e.wp == 9 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L14) remember, ahead, jaunt, short, high |
| event\_say · 22>23 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L24) \[wish an escort / travel alone\] · Highpass, experienced, traveler, warrior, assure, beasts · directions, greeting, question |
| event\_say · 22>25 | e.message:findi("hail") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L26) Karana, person, finds, leave, skull, speak · standing |
| event\_say · 28>29 | e.message:findi("escort") → player:GetFactionValue(NPC) \>= -100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L30) Highpass, grateful, honored, rusting, donate, escort · trade |
| event\_say · 28>31 | e.message:findi("escort") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L32) Karana, person, finds, leave, skull, speak · standing |
| event\_say · 34>35 | e.message:findi("travel alone") → player:GetFactionValue(NPC) \>= -100 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L36) afterlife, protect, faith, grand, guide |
| event\_say · 34>37 | e.message:findi("travel alone") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L38) Karana, person, finds, leave, skull, speak · standing |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= -100 and gold 5 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Sir_Morgan.lua#L47) Highpass, Hold, donation, lifeless, highway, warrior, corpse • QuestReward pool Mountain Lion Cape #2041 \| Bear-hide Belt #2904 \| Ratskin Gloves #2312 \| Snakeskin Mask #2307 \| Halfling Knife #8306 \| Silver Earring #10006 \| Highkeep Flask #13944 \| Large Lantern #13004 \| Patchwork Cloak #2106 \| Patchwork Boots #2112 \| Rusty Dagger #7007 \| Rusty Halberd #5024 \| Rusty Flail #6015 \| Rusty Scimitar |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00658

**Squire Wimbley** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Squire_Wimbley.lua)

NPC candidates 15103

**Inputs** · hail / morgan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Squire_Wimbley.lua#L5) \[Sir Morgan\] · Sir, Morgan, creatures, master, ahead, nasty, sorts · greeting |
| event\_say · 3>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Squire_Wimbley.lua#L7) Karana, Leave, Sir, Morgan, fashion, people, treats, speak, call · standing |
| event\_say · 9>10 | e.message:findi("morgan") → player:GetFactionValue(NPC) \>= -100 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Squire_Wimbley.lua#L11) Sir, Morgan, bravest, warrior, plains |
| event\_say · 9>12 | e.message:findi("morgan") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Squire_Wimbley.lua#L13) Karana, Leave, Sir, Morgan, fashion, people, treats, speak, call · standing |

## T00659

**Teloa** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Teloa.lua)

NPC candidates 15170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Frayed Braided Grass Amulet #20451 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Teloa.lua#L5) Follow, gathering, walking, begins, friend, toward • start 12 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 12 | e.wp == 2 | signal Althele · 15044, 1 • signal Nuien · 15167, 1, 2000 • signal Sionae · 15178, 1, 2000 • signal Tholris · 15043, 1, 2000 |
| event\_waypoint\_arrive · 17 | e.wp == 3 | spawn2 Dark\_Elf\_Corruptor · 15153, 14, 0, -996, -1529, 354, 130 • spawn2 Dark\_Elf\_Reaver · 15150, 13, 0, -1090, -1529, 355.4, 130 • spawn2 Dark\_Elf\_Reaver · 15000, 15, 0, -1063, -1490, 367.5, 130 |
| event\_waypoint\_arrive · 21 | e.wp == 4 | depop 15178 • depop 15167 • depop |

## T00660

**Tenal Redblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tenal_Redblade.lua)

NPC candidates 15077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tenal_Redblade.lua#L4) Rallos, Zek, knowledge, brings, home, seek, wars · directions, question · variable |
| event\_trade · 11 | Redblade's Legacy #18083 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tenal_Redblade.lua#L12) Kargek, Rallos, Zek, Yet, Travel, Rathe, forgotten, children, fortress, scabbard, believe · request, directions • QuestReward Totem of the Freezing War #20680 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 14 | Totem of the Freezing War #20680 + Heart of Frost #10549 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tenal_Redblade.lua#L15) Rallos, Zek, Tenal's, Veeshan, Tenal, children, movement, silenced, suddenly, ancient · request • QuestReward Totem of Fiery War #20681 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Totem of Fiery War #20681 + Red Dragon Scales #11622 + Green Dragon Scales #11582 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tenal_Redblade.lua#L18) Travel, Plane, Hatred, Tenal, rewarded, ancient, warlord, ground, mortal · request, hunt, directions, standing, question • QuestReward Mark of the Sword #20683 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Mark of the Sword #20683 + Hand of the Maestro #20676 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tenal_Redblade.lua#L21) Maestro, Rancor, Tenal, Kargek, completed, horrified, wingblade, receives, scabbard · request, directions • QuestReward Tenal's note to Kargek #20684 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00661

**Theoris Bladespur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Theoris_Bladespur.lua)

NPC candidates 15034

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Theoris_Bladespur.lua#L3) arrogant, clothing, stubble, casual, dagger |

## T00662

**Tholris** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tholris.lua)

NPC candidates 15043

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tholris.lua#L3) contemplation, landscape, stares |
| event\_signal · 8 | e.signal == 1 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Tholris.lua#L9) breathes, channels, quickly, spirit, sweats • CastSpell 791, NPC.ID |

## T00663

**Vance Bearstalker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/eastkarana/Vance_Bearstalker.lua)

NPC candidates 15183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | depop |


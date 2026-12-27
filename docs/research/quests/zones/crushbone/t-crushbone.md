# Crushbone · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dwarven slave](#t00552) · [a dwarven smith](#t00553) · [an elven priest](#t00554) · [an elven slave](#t00555) · [Kelynn](#t00546) · [Lord Darish](#t00547) · [orc centurion](#t00556) · [orc emissary](#t00557) · [Orc Scoutsman](#t00548) · [orc slaver](#t00558) · [orc taskmaster](#t00559) · [orc trainer](#t00560) · [Orc Warden](#t00549) · [orc warlord](#t00561) · [Retlon Brenclog](#t00550) · [royal guard](#t00562) · [The Prophet](#t00551)

## T00552

**a dwarven slave** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua)

NPC candidates 58050, 58056

**Inputs** · hail / taskmaster / bronze earring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L3) \[taskmaster\] · Slavedrivers, taskmaster, lackeys, charge, real |
| event\_say · 4 | e.message:findi("taskmaster") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L5) \[bronze earring\] · taskmaster, earring, bronze, large, runs · question |
| event\_say · 6 | e.message:findi("bronze earring") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L7) Yeah, crowned, earring, bronze, chance, escape |
| event\_trade · 15>16 | NPC.Race == 8 and NPC.Gender == 0 → copper 1 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L17) 16, number |
| event\_trade · 15>18 | NPC.Race == 8 and NPC.Gender == 0 → Shackle Key 16 #20016 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L19) Farewell, friend, work • Faction Clerics of Underfoot #227 2 • Faction Kazon Stormhammer #274 2 • Faction Miners Guild 249 #293 1 • QuestReward none · XP 800 · coin math.random(0,5)c math.random(0,5)s math.random(0,2)g 0p • depop\_with\_timer |
| event\_trade · 15>25 | NPC.Race == 8 and NPC.Gender == 0 → Brass Earring #10351 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L26) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • QuestReward A Worn Rune #18905 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 30>31 | NPC.Race == 8 and NPC.Gender == 1 → copper 1 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L32) 17, number · question |
| event\_trade · 30>33 | NPC.Race == 8 and NPC.Gender == 1 → Shackle Key 17 #20017 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L34) Farewell, friend, work • Faction Storm Guard #312 2 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward none · XP 800 · coin math.random(0,5)c math.random(0,5)s math.random(0,2)g 0p • depop\_with\_timer |
| event\_trade · 30>42 | NPC.Race == 8 and NPC.Gender == 1 → Brass Earring #10351 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_slave.lua#L43) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • QuestReward A Small Wood Carving #18906 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00553

**a dwarven smith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_smith.lua)

NPC candidates 58018

**Inputs** · ringmail / interest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("ringmail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_smith.lua#L3) ringmail, sounded, wearing, forged, myself · request, gratitude |
| event\_say · 4 | e.message:findi("interest") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_smith.lua#L5) Okay, Last, instructor, practice, trainees, blasted, lackeys · request |
| event\_trade · 12 | Brass Earring #10351 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_smith.lua#L13) Outstanding, Faydarks, Interested, recovering, taskmaster, helping, caught, useful · hunt, question • QuestReward Unfinished Blade Mold #13850 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 16 | Shiny Brass Shield #9307 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_smith.lua#L17) \[ringmail\] · Excellent, Next, ringmail, finally, laddie, shield, leave · standing • QuestReward Unfinished Sledge Mold #13851 · XP 6000 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Dwarven Ringmail Tunic #3301 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/a_dwarven_smith.lua#L21) Farewell, resourceful, exquisite, promised, ringmail, further · gratitude • QuestReward Dwarven Mace #6315 · XP 10000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00554

**an elven priest** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_priest.lua)

NPC candidates 58019

**Inputs** · king is dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("king is dead") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_priest.lua#L3) Dead, goodness, enchant, payment, provide, require · hunt, conflict, question |
| event\_trade · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_priest.lua#L9) require, item · question |
| event\_trade · 11 | Bracers of Battle #2301 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_priest.lua#L12) Erollisi, appreciation, enchanted, bargain, praised, uphold · request • QuestReward Prayer Cloth of Tunare #1900 · XP 6000 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Dwarven Mace #6315 + Prayer Cloth of Tunare #1900 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_priest.lua#L16) Fare, promised, combat, hidden, nature, reveal • QuestReward Screaming Mace #6305 · XP 6000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00555

**an elven slave** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua)

NPC candidates 58049, 58052, 58053, 58054

**Inputs** · hail / taskmaster / bronze earring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L3) \[taskmaster\] · Slavedrivers, taskmaster, lackeys, charge, real |
| event\_say · 4 | e.message:findi("taskmaster") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L5) \[bronze earring\] · taskmaster, earring, bronze, large, runs · question |
| event\_say · 6 | e.message:findi("bronze earring") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L7) Yeah, crowned, earring, bronze, chance, escape |
| event\_trade · 15>16 | NPC.Race == 5 and NPC.Gender == 0 → copper 1 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L17) 20, number |
| event\_trade · 15>18 | NPC.Race == 5 and NPC.Gender == 0 → Shackle Key 20 #20020 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L19) Farewell, friend, work • Faction Keepers of the Art #275 2 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • QuestReward none · XP 800 · coin math.random(0,5)c math.random(0,5)s math.random(0,2)g 0p • depop\_with\_timer |
| event\_trade · 15>26 | NPC.Race == 5 and NPC.Gender == 0 → Brass Earring #10351 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L27) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • QuestReward A Ragged Cloth Note #18901 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 31>32 | NPC.Race == 5 and NPC.Gender == 1 → copper 1 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L33) 21, number |
| event\_trade · 31>34 | NPC.Race == 5 and NPC.Gender == 1 → Shackle Key 21 #20021 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L35) Farewell, friend, work • Faction Keepers of the Art #275 2 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • QuestReward none · XP 800 · coin math.random(0,5)c math.random(0,5)s math.random(0,2)g 0p • depop\_with\_timer |
| event\_trade · 31>42 | NPC.Race == 5 and NPC.Gender == 1 → Brass Earring #10351 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L43) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • QuestReward A Torn Drawing #18902 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 47>48 | NPC.Race == 4 and NPC.Gender == 0 → copper 1 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L49) 18, number |
| event\_trade · 47>50 | NPC.Race == 4 and NPC.Gender == 0 → Shackle Key 18 #20018 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L51) Farewell, friend, work • Faction Emerald Warriors #326 2 • Faction Indigo Brotherhood #270 -1 • Faction Merchants of Felwithe #325 1 • Faction Kelethin Merchants #276 1 • QuestReward none · XP 800 · coin math.random(0,5)c math.random(0,5)s math.random(0,2)g 0p • GiveCash 0, 7, 3, 0 • depop\_with\_timer |
| event\_trade · 47>59 | NPC.Race == 4 and NPC.Gender == 0 → Brass Earring #10351 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L60) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • QuestReward A Tattered Cloth Note #18903 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 64>65 | NPC.Race == 4 and NPC.Gender == 1 → copper 1 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L66) 19, number |
| event\_trade · 64>67 | NPC.Race == 4 and NPC.Gender == 1 → Shackle Key 19 #20019 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L68) Farewell, friend, work • Faction Emerald Warriors #326 2 • Faction Indigo Brotherhood #270 -1 • Faction Merchants of Felwithe #325 1 • Faction Kelethin Merchants #276 1 • QuestReward none · XP 800 · coin math.random(0,5)c math.random(0,5)s math.random(0,2)g 0p • depop\_with\_timer |
| event\_trade · 64>75 | NPC.Race == 4 and NPC.Gender == 1 → Brass Earring #10351 | [L76 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/an_elven_slave.lua#L76) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • QuestReward A Faded Wedding Cloth #18904 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00546

**Kelynn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Kelynn.lua)

NPC candidates 58060

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Kelynn.lua#L3) wretched, yourself, beasts, mining · directions, question |
| event\_trade · 10 | Useless Token #12184 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Kelynn.lua#L11) \[Scout Blade\] · Geeda, Maybe, Scout, Blade, Laren, Quickly, Leave, information, earn, next, sent · standing • Faction Scouts of Tunare #316 10 • QuestReward Crushbone Information #12183 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00547

**Lord Darish** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Lord_Darish.lua)

NPC candidates 58028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Lord_Darish.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Lord_Darish.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Lord_Darish.lua#L9) Fall, Clan, Crushbone |

## T00556

**orc centurion** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_centurion.lua)

NPC candidates 58009, 58061, 58062, 58064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_centurion.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_centurion.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_centurion.lua#L9) Fall, Clan, Crushbone |

## T00557

**orc emissary** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_emissary.lua)

NPC candidates 58041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_emissary.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_emissary.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_emissary.lua#L9) Fall, Clan, Crushbone |

## T00548

**Orc Scoutsman** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Scoutsman.lua)

NPC candidates 58042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Scoutsman.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Scoutsman.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Scoutsman.lua#L9) Fall, Clan, Crushbone |

## T00558

**orc slaver** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_slaver.lua)

NPC candidates 58029, 58065

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_slaver.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_slaver.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_slaver.lua#L9) Fall, Clan, Crushbone |

## T00559

**orc taskmaster** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_taskmaster.lua)

NPC candidates 58040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_taskmaster.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_taskmaster.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_taskmaster.lua#L9) Fall, Clan, Crushbone |

## T00560

**orc trainer** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_trainer.lua)

NPC candidates 58035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_trainer.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_trainer.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_trainer.lua#L9) Fall, Clan, Crushbone |

## T00549

**Orc Warden** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Warden.lua)

NPC candidates 58047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Warden.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Warden.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Orc_Warden.lua#L9) Fall, Clan, Crushbone |

## T00561

**orc warlord** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_warlord.lua)

NPC candidates 58002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_warlord.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_warlord.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/orc_warlord.lua#L9) Fall, Clan, Crushbone |

## T00550

**Retlon Brenclog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Retlon_Brenclog.lua)

NPC candidates 58017

**Inputs** · hail / get.\* out / spellbook

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Retlon_Brenclog.lua#L3) Hurry, rescuer, chains, keys, word · directions |
| event\_say · 4 | e.message:findi("get.\* out") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Retlon_Brenclog.lua#L5) \[spellbook\] · Anon, Eldritch, Collective, spellbook, ak'anon, return · request |
| event\_say · 6 | e.message:findi("spellbook") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Retlon_Brenclog.lua#L7) Forget, spellbook, shackles, worried, hurry, stuck · question |
| event\_trade · 14 | copper 1 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Retlon_Brenclog.lua#L15) 15, number |
| event\_trade · 16 | Shackle Key 15 #20015 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Retlon_Brenclog.lua#L17) Farewell, friend, work • Faction Eldritch Collective #245 2 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • QuestReward none · XP 1000 · coin 0c math.random(10)s math.random(5)g 0p • depop\_with\_timer |
| event\_trade · 25 | A Sealed Letter #18887 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/Retlon_Brenclog.lua#L26) Mmm, Tergon's, 15, spellbook, brother, prophet, chains, letter • Faction Eldritch Collective #245 2 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • QuestReward none · XP 500 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00562

**royal guard** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/royal_guard.lua)

NPC candidates 58030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/royal_guard.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/royal_guard.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/royal_guard.lua#L9) Fall, Clan, Crushbone |

## T00551

**The Prophet** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/The_Prophet.lua)

NPC candidates 58031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → random\_say \<= 30 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/The_Prophet.lua#L5) Death, Crushbone, oppose, orcs · conflict |
| event\_combat · 2>6 | e.joined → random\_say \<= 65 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/The_Prophet.lua#L7) Emperor, Crush · greeting |
| event\_combat · 2>8 | e.joined → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crushbone/The_Prophet.lua#L9) Fall, Clan, Crushbone |


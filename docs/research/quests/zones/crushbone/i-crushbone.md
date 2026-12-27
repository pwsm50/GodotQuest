# Crushbone · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dwarven slave](#i01070) · [a dwarven smith](#i01071) · [an elven priest](#i01072) · [an elven slave](#i01073) · [Kelynn](#i01064) · [Lord Darish](#i01065) · [orc centurion](#i01074) · [orc emissary](#i01075) · [Orc Messenger](#i01063) · [Orc Scoutsman](#i01066) · [orc slaver](#i01076) · [orc taskmaster](#i01077) · [orc trainer](#i01078) · [Orc Warden](#i01067) · [orc warlord](#i01079) · [player](#i01080) · [Retlon Brenclog](#i01068) · [royal guard](#i01081) · [The Prophet](#i01069)

## I01070

**a dwarven slave** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua)

NPC candidates 58048, 58051, 58021, 58020, 58050

**Inputs** · hail / taskmaster / bronze earring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L12) \[taskmaster\] · Slavedrivers, taskmaster, lackeys, charge, real |
| event\_say · 13 | e.message:findi("taskmaster") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L14) \[bronze earring\] · taskmaster, earring, bronze, large, runs · question |
| event\_say · 15 | e.message:findi("bronze earring") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L16) Yeah, crowned, earring, bronze, chance, escape |
| event\_trade · 23>24 | NPC.Race == 8 and NPC.Gender == 0 → copper 1 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L25) 16, number |
| event\_trade · 23>26 | NPC.Race == 8 and NPC.Gender == 0 → Shackle Key 16 #20016 |  |
| event\_trade · 23>26>27 | NPC.Race == 8 and NPC.Gender == 0 → Shackle Key 16 #20016 → not faction\_ok(e) | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L28) talking, both, orcs, slay · hunt, standing • SummonItem Shackle Key 16 #20016 |
| event\_trade · 23>26>30 | NPC.Race == 8 and NPC.Gender == 0 → Shackle Key 16 #20016 → otherwise | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L31) Farewell, friend, work • Faction Clerics of Underfoot #227 2 • Faction Kazon Stormhammer #274 2 • Faction Miners Guild 249 #293 1 • Faction Craknek Warriors #232 -1 • AddEXP 800 • GiveCash 0, 0, 5, 0 • depop\_with\_timer |
| event\_trade · 23>41 | NPC.Race == 8 and NPC.Gender == 0 → Brass Earring #10351 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L42) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • SummonItem Worn Rune #18905 • AddEXP 5000 • depop\_with\_timer |
| event\_trade · 48>49 | NPC.Race == 8 and NPC.Gender == 1 → copper 1 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L50) 17, number · question |
| event\_trade · 48>51 | NPC.Race == 8 and NPC.Gender == 1 → Shackle Key 17 #20017 |  |
| event\_trade · 48>51>52 | NPC.Race == 8 and NPC.Gender == 1 → Shackle Key 17 #20017 → not faction\_ok(e) | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L53) talking, both, orcs, slay · hunt, standing • SummonItem Shackle Key 17 #20017 |
| event\_trade · 48>51>55 | NPC.Race == 8 and NPC.Gender == 1 → Shackle Key 17 #20017 → otherwise | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L56) Farewell, friend, work • Faction Storm Guard #312 2 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • AddEXP 800 • GiveCash 0, 11, 0, 0 • depop\_with\_timer |
| event\_trade · 48>67 | NPC.Race == 8 and NPC.Gender == 1 → Brass Earring #10351 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_slave.lua#L68) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • SummonItem Small Wood Carving #18906 • AddEXP 5000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01071

**a dwarven smith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_smith.lua)

NPC candidates 58018, 58052

**Inputs** · ringmail / interest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("ringmail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_smith.lua#L4) ringmail, sounded, wearing, forged, myself · request, gratitude |
| event\_say · 5 | e.message:findi("interest") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_smith.lua#L6) Okay, Last, instructor, practice, trainees, blasted, lackeys · request |
| event\_trade · 13 | Brass Earring #10351 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_smith.lua#L14) Outstanding, Faydarks, Interested, recovering, taskmaster, helping, caught, useful · hunt, question • SummonItem Unfinished Blade Mold #13850 • AddEXP 5000 |
| event\_trade · 18 | Shiny Brass Shield #9307 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_smith.lua#L19) \[ringmail\] · Excellent, Next, ringmail, finally, laddie, shield, leave · standing • SummonItem Unfinished Sledge Mold #13851 • AddEXP 6000 |
| event\_trade · 23 | Dwarven Ringmail Tunic #3301 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/a_dwarven_smith.lua#L24) Farewell, resourceful, exquisite, promised, ringmail, further · gratitude • SummonItem Dwarven Mace #6315 • AddEXP 10000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01072

**an elven priest** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_priest.lua)

NPC candidates 58019

**Inputs** · king is dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("king is dead") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_priest.lua#L4) Dead, goodness, enchant, payment, provide, require · hunt, conflict, question |
| event\_trade · 11 | Bracers of Battle #2301 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_priest.lua#L12) Erollisi, appreciation, enchanted, bargain, praised, uphold · request • SummonItem Prayer Cloth of Tunare #1900 • AddEXP 6000 |
| event\_trade · 16 | Dwarven Mace #6315 + Prayer Cloth of Tunare #1900 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_priest.lua#L17) Fare, promised, combat, hidden, nature, reveal • SummonItem Screaming Mace #6305 • AddEXP 6000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01073

**an elven slave** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua)

NPC candidates 58007, 58049, 58023, 58014, 58022, 58044

**Inputs** · hail / taskmaster / bronze earring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L12) \[taskmaster\] · Slavedrivers, taskmaster, lackeys, charge, real |
| event\_say · 13 | e.message:findi("taskmaster") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L14) \[bronze earring\] · taskmaster, earring, bronze, large, runs · question |
| event\_say · 15 | e.message:findi("bronze earring") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L16) Yeah, crowned, earring, bronze, chance, escape |
| event\_trade · 23>24 | NPC.Race == 5 and NPC.Gender == 0 → copper 1 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L25) 20, number |
| event\_trade · 23>26 | NPC.Race == 5 and NPC.Gender == 0 → Shackle Key 20 #20020 |  |
| event\_trade · 23>26>27 | NPC.Race == 5 and NPC.Gender == 0 → Shackle Key 20 #20020 → not faction\_ok(e) | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L28) talking, both, orcs, slay · hunt, standing • SummonItem Shackle Key 20 #20020 |
| event\_trade · 23>26>30 | NPC.Race == 5 and NPC.Gender == 0 → Shackle Key 20 #20020 → otherwise | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L31) Farewell, friend, work • Faction Keepers of the Art #275 2 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • AddEXP 800 • GiveCash 0, 0, 3, 0 • depop\_with\_timer |
| event\_trade · 23>41 | NPC.Race == 5 and NPC.Gender == 0 → Brass Earring #10351 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L42) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • SummonItem Ragged Cloth Note #18901 • AddEXP 5000 • depop\_with\_timer |
| event\_trade · 48>49 | NPC.Race == 5 and NPC.Gender == 1 → copper 1 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L50) 21, number |
| event\_trade · 48>51 | NPC.Race == 5 and NPC.Gender == 1 → Shackle Key 21 #20021 |  |
| event\_trade · 48>51>52 | NPC.Race == 5 and NPC.Gender == 1 → Shackle Key 21 #20021 → not faction\_ok(e) | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L53) talking, both, orcs, slay · hunt, standing • SummonItem Shackle Key 21 #20021 |
| event\_trade · 48>51>55 | NPC.Race == 5 and NPC.Gender == 1 → Shackle Key 21 #20021 → otherwise | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L56) Farewell, friend, work • Faction Keepers of the Art #275 2 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • AddEXP 800 • GiveCash 0, 2, 2, 2 • depop\_with\_timer |
| event\_trade · 48>66 | NPC.Race == 5 and NPC.Gender == 1 → Brass Earring #10351 | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L67) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • SummonItem Torn Drawing #18902 • AddEXP 5000 • depop\_with\_timer |
| event\_trade · 73>74 | NPC.Race == 4 and NPC.Gender == 0 → copper 1 | [L75 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L75) 18, number |
| event\_trade · 73>76 | NPC.Race == 4 and NPC.Gender == 0 → Shackle Key 18 #20018 |  |
| event\_trade · 73>76>77 | NPC.Race == 4 and NPC.Gender == 0 → Shackle Key 18 #20018 → not faction\_ok(e) | [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L78) talking, both, orcs, slay · hunt, standing • SummonItem Shackle Key 18 #20018 |
| event\_trade · 73>76>80 | NPC.Race == 4 and NPC.Gender == 0 → Shackle Key 18 #20018 → otherwise | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L81) Farewell, friend, work • Faction Emerald Warriors #326 2 • Faction Indigo Brotherhood #270 1 • Faction Merchants of Felwithe #325 1 • Faction Kelethin Merchants #276 1 • Faction Craknek Warriors #232 -1 • AddEXP 800 • GiveCash 0, 4, 0, 0 • depop\_with\_timer |
| event\_trade · 73>92 | NPC.Race == 4 and NPC.Gender == 0 → Brass Earring #10351 | [L93 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L93) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • SummonItem Tattered Cloth Note #18903 • AddEXP 5000 • depop\_with\_timer |
| event\_trade · 99>100 | NPC.Race == 4 and NPC.Gender == 1 → copper 1 | [L101 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L101) 19, number |
| event\_trade · 99>102 | NPC.Race == 4 and NPC.Gender == 1 → Shackle Key 19 #20019 |  |
| event\_trade · 99>102>103 | NPC.Race == 4 and NPC.Gender == 1 → Shackle Key 19 #20019 → not faction\_ok(e) | [L104 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L104) talking, both, orcs, slay · hunt, standing • SummonItem Shackle Key 19 #20019 |
| event\_trade · 99>102>106 | NPC.Race == 4 and NPC.Gender == 1 → Shackle Key 19 #20019 → otherwise | [L107 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L107) Farewell, friend, work • Faction Emerald Warriors #326 2 • Faction Indigo Brotherhood #270 -1 • Faction Merchants of Felwithe #325 1 • Faction Kelethin Merchants #276 1 • AddEXP 800 • GiveCash 0, 6, 0, 0 • depop\_with\_timer |
| event\_trade · 99>117 | NPC.Race == 4 and NPC.Gender == 1 → Brass Earring #10351 | [L118 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/an_elven_slave.lua#L118) Absolutely, taskmaster, themselves, commotion, disappear, fighting · request, gratitude, question • SummonItem Faded Wedding Cloth #18904 • AddEXP 5000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01064

**Kelynn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Kelynn.lua)

NPC candidates 58056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Kelynn.lua#L4) wretched, yourself, beasts, mining · directions, question |
| event\_trade · 11 | Useless Token #12184 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Kelynn.lua#L12) \[Scout Blade\] · Geeda, Maybe, Scout, Blade, Laren, Quickly, Leave, information, earn, next, sent · standing • SummonItem Crushbone Information #12183 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01065

**Lord Darish** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Lord_Darish.lua)

NPC candidates 58028

Source text matches [T00547](../../zones/crushbone/t-crushbone.md#t00547). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01074

**orc centurion** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/orc_centurion.lua)

NPC candidates 58004, 58006, 58009, 58015, 58000, 58003, 58005

Source text matches [T00556](../../zones/crushbone/t-crushbone.md#t00556). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01075

**orc emissary** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/orc_emissary.lua)

NPC candidates 58041, 58027, 58055, 58025

Source text matches [T00557](../../zones/crushbone/t-crushbone.md#t00557). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01063

**Orc Messenger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/%2523Orc_Messenger.lua)

NPC candidates 58060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 15\*60\*1000 |
| event\_timer · 8 | e.timer=="depop" | depop |

## I01066

**Orc Scoutsman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Orc_Scoutsman.lua)

NPC candidates 58042

Source text matches [T00548](../../zones/crushbone/t-crushbone.md#t00548). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01076

**orc slaver** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/orc_slaver.lua)

NPC candidates 58011, 58016, 58012, 58029, 58039, 58053, 58034, 58033

Source text matches [T00558](../../zones/crushbone/t-crushbone.md#t00558). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01077

**orc taskmaster** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/orc_taskmaster.lua)

NPC candidates 58040

Source text matches [T00559](../../zones/crushbone/t-crushbone.md#t00559). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01078

**orc trainer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/orc_trainer.lua)

NPC candidates 58035, 58013

Source text matches [T00560](../../zones/crushbone/t-crushbone.md#t00560). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01067

**Orc Warden** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Orc_Warden.lua)

NPC candidates 58047

Source text matches [T00549](../../zones/crushbone/t-crushbone.md#t00549). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01079

**orc warlord** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/orc_warlord.lua)

NPC candidates 58002

Source text matches [T00561](../../zones/crushbone/t-crushbone.md#t00561). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01080

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 7 | qglobals\["paladin\_epic"\] == "9" and qglobals\["paladin\_epic\_crushbone"\] == nil and not el:IsMobSpawnedByNpcTypeID(58060) | unique\_spawn #Orc\_Messenger · 58060, 21, 0, 166.4, 153.3, 18.2, 384 • set\_global "paladin\_epic\_crushbone", "1", 3, "H2" |

## I01068

**Retlon Brenclog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua)

NPC candidates 58017

**Inputs** · hail / get me out / spellbook

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua#L12) Hurry, rescuer, chains, keys, word · directions |
| event\_say · 13 | e.message:findi("get me out") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua#L14) \[spellbook\] · Anon, Eldritch, Collective, spellbook, ak'anon, return · request |
| event\_say · 15 | e.message:findi("spellbook") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua#L16) Forget, spellbook, shackles, worried, hurry, stuck · question |
| event\_trade · 23 | copper 1 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua#L24) 15, number |
| event\_trade · 25 | Shackle Key 15 #20015 |  |
| event\_trade · 25>26 | Shackle Key 15 #20015 → not faction\_ok(e) | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua#L27) talking, both, orcs, slay · hunt • SummonItem Shackle Key 15 #20015 |
| event\_trade · 25>29 | Shackle Key 15 #20015 → otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua#L30) Farewell, friend, work • Faction Eldritch Collective #245 1 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -2 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • AddEXP 1000 • GiveCash 0, 3, 2, 0 • depop\_with\_timer |
| event\_trade · 41 | Sealed Letter #18887 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/Retlon_Brenclog.lua#L42) Mmm, Tergon's, 15, spellbook, brother, prophet, chains, letter • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Dark Reflection #238 -1 • Faction Gem Choppers #255 1 • Faction The Dead #239 -2 • AddEXP 500 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01081

**royal guard** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/royal_guard.lua)

NPC candidates 58030

Source text matches [T00562](../../zones/crushbone/t-crushbone.md#t00562). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01069

**The Prophet** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crushbone/The_Prophet.lua)

NPC candidates 58031

Source text matches [T00551](../../zones/crushbone/t-crushbone.md#t00551). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


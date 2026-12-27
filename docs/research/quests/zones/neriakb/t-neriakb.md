# Neriak - Commons · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a leatherfoot spy](#t02484) · [Andara C-Luzz](#t02485) · [Camia V-Retta](#t02486) · [Dragoon V-Retta](#t02487) · [Draxiz N-Ryt](#t02488) · [Dunred M-Trik](#t02489) · [Felok N-Tan](#t02490) · [Gath N-Mare](#t02491) · [Guard D-Bious](#t02492) · [Guard F-Lok](#t02493) · [Guard G-Noir](#t02494) · [Guard N-Mar](#t02495) · [Guard Q-Tentu](#t02496) · [Guard Quexill](#t02497) · [Guard S-Lon](#t02498) · [Guard S-Tai](#t02499) · [Guard T-Kix](#t02500) · [Guard Tolax](#t02501) · [Guard V-Lask](#t02502) · [Guard Zexus](#t02503) · [Issva H-Rugla](#t02504) · [Jarrex N-Ryt](#t02505) · [Jayna D-Bious](#t02506) · [Krivn S-Tai](#t02507) · [Lynsalai T-Nyal](#t02508) · [Marenkor To-Biath](#t02509) · [Morgalanth Tal-Raeloen](#t02510) · [Narex T-Vem](#t02511) · [NerDay](#t02512) · [NerNight](#t02513) · [player](#t02522) · [Rysva To-Biath](#t02514) · [Seloxia Punox](#t02515) · [Sivy G-Noir](#t02516) · [Trizam N-Tan](#t02517) · [vengeful spirit](#t02523) · [Volkoon D-Dbth](#t02518) · [Vorshar the Despised](#t02519) · [Yegek B-Larin](#t02520) · [Zanotix Ixtaz](#t02521)

## T02484

**a leatherfoot spy** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/%23a_leatherfoot_spy.lua)

NPC candidates 41104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 9 | e.timer == "depop" | stop\_timer "depop" • depop |

## T02485

**Andara C-Luzz** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Andara_C-Luzz.lua)

NPC candidates 41095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Leatherfoot Short Bow #19582 + Lock of Zombie Hair #19583 + Black Mamba Skin #16166 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Andara_C-Luzz.lua#L5) Use, pride, done · gratitude · variable • QuestReward Ebon Short Bow #19611 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02486

**Camia V-Retta** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Camia_V-Retta.lua)

NPC candidates 41052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18753 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Camia_V-Retta.lua#L5) Tower, Spurned, Camia, Retta, Ulvex, Jerna, enchantress, d'jerna, studies, v'retta, welcome · directions, greeting • Faction The Spurned #363 100 • Faction The Dead #239 -15 • QuestReward Ruined Red Robe\* #13582 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02487

**Dragoon V-Retta** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Dragoon_V-Retta.lua)

NPC candidates 41079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | move\_to -639, -85, -24, 16, true |
| event\_signal · 5 | e.signal == 2 | start 35 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Dragoon_V-Retta.lua#L12) Join, Dragoon, celebrating, promotion, respect, rank, scum • DoAnim 67 |

## T02488

**Draxiz N-Ryt** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Draxiz_N-Ryt.lua)

NPC candidates 41083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Halfling Druid Master's Head #12807 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Draxiz_N-Ryt.lua#L8) Nektulos, Leatherfoot, commonlands, information, attempting, boundaries, cautiously · request, directions · variable • Faction The Spurned #363 10 • Faction The Dead #239 -1 • QuestReward Skinned Halfling Face Mask #2284 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 12 | Leatherfoot Raider Orders #18957 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Draxiz_N-Ryt.lua#L13) Whoopal, Leatherfoot, Neriak, Innoruuk, Ithvol, Spires, information, disturbing, providing, somewhere, initiate · request, directions, standing · variable • unique\_spawn #a\_leatherfoot\_spy · 41104, 0, 0, -560, -180, -55 • Faction The Spurned #363 10 • Faction The Dead #239 -1 • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02489

**Dunred M-Trik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Dunred_M-Trik.lua)

NPC candidates 41041

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Dunred_M-Trik.lua#L3) pleased, stocked, report, fully, goods · greeting |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Dunred_M-Trik.lua#L11) Neriak, conducting, business, suitable, talented, forward • Faction Dark Bargainers #236 2 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Dunred_M-Trik.lua#L17) immediately, promised, returned, reward, bread · gratitude • Faction Dark Bargainers #236 4 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02490

**Felok N-Tan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Felok_N-Tan.lua)

NPC candidates 41047

**Inputs** · hail / what adamantite plate / what dragoon shields / shadow temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Felok_N-Tan.lua#L3) \[adamantite plate / dragoon shields\] · Felok, Tan, Indigo, Brotherhood, adamantite, creator, dragoon, favored, members · greeting · variable |
| event\_say · 4 | e.message:findi("what adamantite plate") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Felok_N-Tan.lua#L5) Adamantite, Teir, Dal, Visors, Helms, Breastplates, appropriate, specialized, techniques, gauntlets, pauldrons |
| event\_say · 6 | e.message:findi("what dragoon shields") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Felok_N-Tan.lua#L7) Dragoon, Teir, Dal, Neriak, Lord, Hate, adamantite, creation, follower, sapphire, teir'dal |
| event\_say · 8 | e.message:findi("shadow temper") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Felok_N-Tan.lua#L9) Shadow, Blind, Fish, Tavern, adamantite, essential, crafting, valuable, brewers |

## T02491

**Gath N-Mare** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Gath_N-Mare.lua)

NPC candidates 41053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18755 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Gath_N-Mare.lua#L5) Gath, Mare, Tower, Spurned, Let's, Shanez, Teria, foundation, beginning, represent, learning, started · request, greeting, question • Faction The Spurned #363 100 • Faction The Dead #239 -15 • QuestReward Stained Red Robe\* #13584 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02492

**Guard D-Bious** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua)

NPC candidates 41103

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_D-Bious.lua#L31) Speak, Neriak, paladins, within, vile |

## T02493

**Guard F-Lok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua)

NPC candidates 41080

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_F-Lok.lua#L31) Speak, Neriak, paladins, within, vile |
| event\_signal · 36 | e.signal == 1 | move\_to -630, -71, -24, 162, true |
| event\_signal · 39 | e.signal == 2 | start 36 |

## T02494

**Guard G-Noir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua)

NPC candidates 41101

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_G-Noir.lua#L31) Speak, Neriak, paladins, within, vile |

## T02495

**Guard N-Mar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua)

NPC candidates 41074, 41116

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_N-Mar.lua#L31) Speak, Neriak, paladins, within, vile |

## T02496

**Guard Q-Tentu** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua)

NPC candidates 41033

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Q-Tentu.lua#L31) Speak, Neriak, paladins, within, vile |

## T02497

**Guard Quexill** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua)

NPC candidates 41077

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Quexill.lua#L31) Speak, Neriak, paladins, within, vile |

## T02498

**Guard S-Lon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua)

NPC candidates 41075

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Lon.lua#L31) Speak, Neriak, paladins, within, vile |

## T02499

**Guard S-Tai** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua)

NPC candidates 41073

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_S-Tai.lua#L31) Speak, Neriak, paladins, within, vile |

## T02500

**Guard T-Kix** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua)

NPC candidates 41111

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_T-Kix.lua#L31) Speak, Neriak, paladins, within, vile |

## T02501

**Guard Tolax** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua)

NPC candidates 41076

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Tolax.lua#L31) Speak, Neriak, paladins, within, vile |

## T02502

**Guard V-Lask** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua)

NPC candidates 41110

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_V-Lask.lua#L31) Speak, Neriak, paladins, within, vile |

## T02503

**Guard Zexus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua)

NPC candidates 41078

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L5) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L7) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L9) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L13) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L17) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L29) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 30 | e.message:findi("paladin guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Guard_Zexus.lua#L31) Speak, Neriak, paladins, within, vile |

## T02504

**Issva H-Rugla** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua)

NPC candidates 41064

**Inputs** · Hail / materials / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L7) supplies, company, looking, bugger, chat · trade |
| event\_say · 5>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("materials") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L9) \[gauntlets / boots / bracer / helm / greaves / vambraces / breastplate\] · Deathfist, Orcs, Nektulos, Forest, breastplate, creatures, dangerous, gauntlets, materials · hunt, directions, question |
| event\_say · 5>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L11) \[silk thread\] · Orc, Slayer, Gauntlets, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, necessary, carapace, combine, cracked • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 5>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L14) \[silk thread\] · Orc, Slayer, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, carapaces, necessary, combine, cracked • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 5>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L17) \[silk thread\] · Orc, Slayer, Bracer, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, carapace, combine, cracked • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 5>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L20) \[silk thread\] · Orc, Slayer, Helm, Mail, Assembly, Kit, Tattered, Cap, Pattern, components, necessary, carapace, combine, cracked • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 5>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L23) \[silk thread\] · Orc, Slayer, Greaves, Mail, Assembly, Kit, Tattered, Leggings, Pattern, components, necessary, carapace, combine, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 5>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambrace") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L26) \[silk thread\] · Ord, Slayer, Vambraces, Mail, Assembly, Kit, Tattered, Sleeves, Pattern, components, necessary, carapace, combine, humerus • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 5>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L29) \[silk thread\] · Orc, Slayer, Breastplate, Mail, Assembly, Kit, Tattered, Tunic, Pattern, components, necessary, carapace, pristine, combine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 32>33 | otherwise → e.message:findi("Hail") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L34) supplies, company, looking, bugger, chat · trade |
| event\_trade · 42 | Request Form #31753 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Issva_H-Rugla.lua#L43) \[materials\] · Jarrex's, Warrior, Indigo, Brotherhood, Orc, Slayer, Mail, Neriak, Nektulos, Forest, construction, assembled, materials, crafting · directions • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02505

**Jarrex N-Ryt** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua)

NPC candidates 41082

**Inputs** · hail / destroy the enemies / further instruction / weapon / shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L7) \[destroy the enemies of Neriak\] · Indigo, Brotherhood, Neriak, Maidens, Fancy, self-value, weakling, destroy, enemies, service · hunt, question |
| event\_say · 8 | e.message:findi("destroy the enemies") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L9) \[further instruction\] · Indigo, Brotherhood, Issva, Rugla, instruction, protection, assembly, procured, weakling · request, conflict • SummonCursorItem Request Form #31753 |
| event\_say · 11 | e.message:findi("further instruction") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L12) \[weapon / shield\] · Indigo, Brotherhood, Although, Kings, Warrior, construction, arrogance, position, subjects, training · standing |
| event\_say · 13 | e.message:findi("weapon") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L14) Beyond, Neriak, Nektulos, Forest, Deathfist, Clan, Orcs, Slay, Orc, Templar, Scalp, Fibula, Clavicle, invaders · request, hunt |
| event\_say · 15 | e.message:findi("shield") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L16) Young, Kodiak, Bears, Nektulos, Forest, Commonlands, Kodiaks, Femurs, Indigo, Brotherhood, construction, searching, bringing, strength · standing |
| event\_trade · - | — | [L22 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L22) Orc, Clavicle, Fibula, Deathfist, Templar, Scalp, require |
| event\_trade · 24 | Deathfist Templar Scalp #16173 + Orc Clavicle #19565 + Orc Fibula #19564 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L25) \[forge / sharpening stone\] · Opal, Rugla, Blue, Flame, sharpening, unfamiliar, sharpened, attempts, clavicle · request • QuestReward Jagged Orc Slayer Sword #19606 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Young Kodiak Femur #19562 + Young Kodiak Femur #19562 + Young Kodiak Femur #19562 + Young Kodiak Femur #19562 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jarrex_N-Ryt.lua#L28) Hmm, strength, shield, seem · variable • QuestReward Black Femur Shield #19609 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02506

**Jayna D-Bious** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jayna_D-Bious.lua)

NPC candidates 41054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18754 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Jayna_D-Bious.lua#L5) Jayna, Bious, Belux, Study, instructing, magician, recruits, d'bious, started · directions, greeting • Faction The Spurned #363 100 • Faction The Dead #239 -15 • QuestReward Torn Red Robe\* #13583 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02507

**Krivn S-Tai** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua)

NPC candidates 41046

**Inputs** · materials / boot / bracer / coif / glove / legging / sleeve / tunic / silk thread / sewing kit \| loom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("materials") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L4) \[gloves / boots / bracer / coif / leggings / sleeves / tunic\] · Nektulos, Forest, creatures, dangerous, materials, leggings, inhabit · hunt, directions, question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L6) \[silk thread\] · Bone, Mail, Boots, Kit, Tattered, Boot, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L9) \[silk thread\] · Bone, Mail, Bracer, Kit, Tattered, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("coif") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L12) \[silk thread\] · Bone, Mail, Coif, Kit, Tattered, Cap, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L15) \[silk thread\] · Bone, Mail, Gloves, Kit, Tattered, Glove, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legging") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L18) \[silk thread\] · Bone, Mail, Leggings, Kit, Tattered, Pattern, components, calcified, necessary, combine, quality • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L21) \[silk thread\] · Bone, Mail, Sleeves, Kit, Tattered, Pattern, components, calcified, necessary, combine, humerus • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L24) \[silk thread\] · Bone, Mail, Tunic, Kit, Tattered, Pattern, components, calcified, necessary, combine, quality • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silk thread") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L27) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → (e.message:findi("sewing kit")) or (e.message:findi("loom")) | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L29) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |
| event\_say · 31>32 | otherwise → e.message:findi("silk thread") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L33) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 31>34 | otherwise → (e.message:findi("sewing kit")) or (e.message:findi("loom")) | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L35) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |
| event\_trade · 42 | Request Parchment #19584 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Krivn_S-Tai.lua#L43) \[materials\] · Ulraz's, Shadowknight, Lodge, Dead, Bone, Mail, Neriak, Nektulos, Forest, construction, assembled, materials, crafting, recruits · directions • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02508

**Lynsalai T-Nyal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Lynsalai_T-Nyal.lua)

NPC candidates 41021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Lynsalai_T-Nyal.lua#L3) Neriak, Teir, Dal, important, newspaper, frankly, reports, events · greeting · variable |

## T02509

**Marenkor To-Biath** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Marenkor_To-Biath.lua)

NPC candidates 41043

**Inputs** · hail / shadow temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Marenkor_To-Biath.lua#L3) Enjoy, Blind, Fish, Tavern, Neriak, alcohol, finest, sights, serve |
| event\_say · 4 | e.message:findi("shadow temper") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Marenkor_To-Biath.lua#L5) You'll, Neriak, Teir, Dal, non-teir'dal, adamantite, benefit, deepest, shadows · request, conflict, question • DoAnim 52 |

## T02510

**Morgalanth Tal-Raeloen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua)

NPC candidates 41004

**Inputs** · Hail / prove myself / mystical sewing kit / key ingredients / understand / skullcaps / bracers / sandals / sleeves / trousers / gloves / robes / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L3) \[prove yourself\] · House, Spurned, headstone, important, reviewing, generous, research · standing · variable |
| event\_say · 4 | e.message:findi("prove myself") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L5) \[mystical sewing kit\] · First, Wizard, Enchanter, Magician, House, Spurned, mystical, clothes, however, present, someone · request |
| event\_say · 6 | e.message:findi("mystical sewing kit") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L7) \[key ingredients\] · Mystical, Sewing, Initates, House, Spurned, Cloaks, Lightwalkers, Forest, Arcane, ingredients, gathering, vegenence, crafting, generate · directions |
| event\_say · 8 | e.message:findi("key ingredients") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L9) \[understand\] · Mystical, Sewing, Kit, Bloodstained, Cloth, Spurned, Armor, Breastplate, instructions, combination, difficulty, understand, different · request, question |
| event\_say · 10>11 | e.message:findi("understand") → (player.Class == 12 or player.Class == 13 or player.Class == 14) and player.Race == 6 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L12) \[Skullcaps / Bracers / Sandals / Sleeves / Trousers / Robes\] · Mystical, Spurned, Initiate, Skullcaps, Bracers, Sandals, Sleeves, Trousers, Glovesend, Robes, Forest, Arcane, Lightwalkers, opportunity · request, directions · variable • SummonCursorItem Mystical Sewing Kit #17246 |
| event\_say · 10>14 | e.message:findi("understand") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L15) House, Spurned, Begone, member · standing |
| event\_say · 17 | e.message:findi("skullcaps") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L18) 1, Blood, Drenched, Cloak, Ash, Drakeling, Scale, 2, Bone, Chips, Red, Wine, Combine, Mystical · request, conflict • SummonCursorItem An Enchanted Cap Pattern #22628 |
| event\_say · 20 | e.message:findi("bracers") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L21) 1, Blood, Drenched, Cloak, Black, Mamba, Skin, Fire, Eye, Short, Beer, Combine, Mystical, Sewing · request, conflict · variable • SummonCursorItem An Enchanted Bracer Pattern #22629 |
| event\_say · 23 | e.message:findi("sandals") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L24) 2, Blood, Drenched, Cloaks, Snake, Scales, Bear, Pelt, Combine, Mystical, Sewing, Kit, Bloodstained, Cloth · request, conflict · variable • SummonCursorItem An Enchanted Slippers Pattern #22630 |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L27) 3, Blood, Drenched, Cloaks, 1, Fire, Beetle, Leg, Black, Wolf, Pelt, Water, Flask, Combine · request, greeting, conflict · variable • SummonCursorItem An Enchanted Sleeves Pattern #22631 |
| event\_say · 29 | e.message:findi("trousers") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L30) 4, Blood, Drenched, Cloaks, 1, Deathfist, Legionnaire, Scalp, 2, Bone, Chips, Ruined, Wolf, Pelt · request, greeting, conflict · variable • SummonCursorItem An Enchanted Trousers Pattern #22632 |
| event\_say · 32 | e.message:findi("gloves") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L33) Excellent, 3, Blood, Drenched, Cloaks, 2, Garter, Snake, Tongues, Spiderling, Silks, Combine, Mystical, Sewing · request, conflict · variable • SummonCursorItem An Enchanted Gloves Pattern #22633 |
| event\_say · 35 | e.message:findi("robes") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L36) \[final test\] · House, Spurned, Ceremonial, Gown, 5, Blood, Drenched, Cloaks, 2, Basilisk, Eye, Stalks, 1, Embalming · request, conflict · variable • SummonCursorItem An Enchanted Robe Pattern #22634 |
| event\_say · 38 | e.message:findi("final test") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L39) Orc, Chieftans, Nektulos, Prayer, battlefield, proficient, initiates, separated, bringing · request |
| event\_trade · 46 | Chief Deroslans Prayer Beads #22642 + Chief Ferilsars Prayer Beads #22643 + Chief Wasolors Prayer Beads #22644 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Morgalanth_Tal-Raeloen.lua#L47) battlefield, certainly, classroom, dedicated, initiates · request • QuestReward Ceremonial Dagger of the Spurned #22647 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02511

**Narex T-Vem** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua)

NPC candidates 41030

**Inputs** · Hail / duties / accept the mission / leatherfoot / collect the bounty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L6) \[duties / Leatherfoot\] · Cauldron, Hate, Leatherfoot, performed, skullcap, service, veteran, warrior · request, greeting, question |
| event\_say · 7>8 | e.message:findi("duties") → player:GetFactionValue(NPC) \>= 100 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L9) \[accept the mission\] · Erudite, Lavastorm, importance, powerful, mission, accept, assist · hunt |
| event\_say · 7>10 | e.message:findi("duties") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L11) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 7>12 | e.message:findi("duties") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L13) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_say · 15>16 | e.message:findi("accept the mission") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L17) Lavastorm, Mountain, Range, Apparently, Erudite, dangerous, direction, employing, strength, entered · request, hunt, directions, standing |
| event\_say · 15>18 | e.message:findi("accept the mission") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L19) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 15>20 | e.message:findi("accept the mission") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L21) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_say · 23>24 | e.message:findi("leatherfoot") → player:GetFactionValue(NPC) \>= 100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L25) \[collect the bounty\] · Rivervale, Leatherfoot, Raiders, Neriak, exterminated, infiltrating, halflings, glorious, warriors · request, question |
| event\_say · 23>26 | e.message:findi("leatherfoot") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L27) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 23>28 | e.message:findi("leatherfoot") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L29) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_say · 31>32 | e.message:findi("collect the bounty") → player:GetFactionValue(NPC) \>= 100 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L33) Leatherfoot, Raiders, Nektulos, Raider, skullcaps, collect, bounty, reward, fewer · request, hunt, gratitude, trade, question |
| event\_say · 31>34 | e.message:findi("collect the bounty") → player:GetFactionValue(NPC) \>= 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L35) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 31>36 | e.message:findi("collect the bounty") → otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L37) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_trade · - | — | [L44 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L44) Fool, skullcaps, reward, hands, four · gratitude, conflict |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 100 and Goblin Supply Pouch #13886 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L47) Fine, Lavastorm, featherweight, denizens, reward, unkind, fleet · request, gratitude, standing • Faction Indigo Brotherhood #270 25 • Faction Emerald Warriors #326 -3 • Faction Steel Warriors #311 -1 • Faction Primordial Malice #1522 -50 • QuestReward Featherweight Pouch #17972 · XP 17150 · coin 0c 0s 0g 0p |
| event\_trade · 53 | Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Narex_T-Vem.lua#L54) footman's, continue, warriors, talents, warrior · gratitude, greeting • Faction Indigo Brotherhood #270 50 • Faction Emerald Warriors #326 -7 • Faction Steel Warriors #311 -2 • Faction Primordial Malice #1522 -100 • QuestReward Footman's Voulge #12257 · XP 25000 · coin 0c 0s 7g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02512

**NerDay** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/NerDay.lua)

NPC candidates 41117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "go", 5000 |
| event\_timer · - | — | signal Dragoon\_V\`Retta · 41079, 2 |
| event\_timer · - | — | signal Guard\_F\`Lok · 41080, 2 |
| event\_timer · - | — | stop\_timer "go" |

## T02513

**NerNight** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/NerNight.lua)

NPC candidates 41118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "go", 5000 |
| event\_timer · - | — | signal Dragoon\_V\`Retta · 41079, 1 |
| event\_timer · - | — | signal Guard\_F\`Lok · 41080, 1 |
| event\_timer · - | — | stop\_timer "go" |

## T02522

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/player.lua)

See the source for control flow or shared behavior.

## T02514

**Rysva To-Biath** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua)

NPC candidates 41042

**Inputs** · hail / supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L6) drink · greeting |
| event\_say · 7 | e.message:findi("supplies") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L8) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 9 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L10) Commons, Quarter, Tower, Spurned, Teir, Dal, enchanting, teir'dal, wizardry, choose, magic |
| event\_say · 11 | e.message:findi("weapons") or e.message:findi("forge") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L12) Blue, Flame, Adamant, Armor, Cauldron, Hate, recommend, forge, near |
| event\_say · 13 | e.message:findi("bank") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L14) Burnished, Coin, Neriak, Down, Under, correct, quarter, within · directions, trade |
| event\_say · 15 | e.message:findi("inn") or e.message:findi("rest") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L16) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 17 | e.message:findi("warrior guild") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L18) Within, Cauldron, Hate, Teir, Dal, teir'dal, warriors, area, home · directions |
| event\_say · 19 | e.message:findi("indigo brotherhood") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L20) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 21 | e.message:findi("king") or e.message:findi("leader") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L22) Teir, Dal, King, Naythox, Thex, teir'dal, empire, mighty, ruled · greeting |
| event\_say · 23 | e.message:findi("queen") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L24) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 25 | e.message:findi("rogue guild") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L26) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 27 | e.message:findi("cleric guild") or e.message:findi("healer") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L28) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 29 | e.message:findi("the dead") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L30) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 31 | e.message:findi("tavern") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L32) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 33 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L34) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 35 | e.message:findi("paladin guild") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L36) Speak, Neriak, paladins, within, vile |
| event\_trade · - | — | [L42 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L42) Phagh, sight |
| event\_trade · 44 | A Note #18200 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L45) gone, note · request • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 1 • Faction Dark Bargainers #236 1 • QuestReward A Note #18201 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 51 | Dark Elf Decapitated Head #13846 + A Note #18201 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L52) book, gone · request • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 1 • Faction Dark Bargainers #236 1 • QuestReward Book of Turmoil #18202 · XP 72900 · coin 0c 0s 0g 0p |
| event\_trade · 58 | Torn, burnt book #19071 + Torn, Frost covered book #19070 + platinum 1000 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Rysva_To-Biath.lua#L59) begone, longer, asked, place, stink · standing • QuestReward Book of Scale #18302 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02515

**Seloxia Punox** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua)

NPC candidates 41066

**Inputs** · hail / mistress / little test / venture to oggok

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L3) Indigo, Brotherhood, Mistress, beautiful, features, warriors, address, fashion · question |
| event\_say · 4 | e.message:findi("mistress") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L5) \[little test\] · Cauldron, Hate, Indigo, Brotherhood, Neriak's, Neriak, Dark, Father, King, Naythox, Thex, Seloxia, Punox, Nektulos · standing, question · variable |
| event\_say · 6>7 | e.message:findi("little test") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L8) \[venture to Oggok\] · Ambassador, Rynn, Ogre, Oggok, Combat, Overcoming, Fast, fighting, warriors, nothing, venture, desire · question |
| event\_say · 6>9 | e.message:findi("little test") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L10) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 6>11 | e.message:findi("little test") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L12) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_say · 14>15 | e.message:findi("venture to oggok") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L16) Deliver, Ambassador, Rynn, inferior, practice, warriors, k'rynn, return · request, directions, conflict • SummonCursorItem A Sealed Letter #18842 |
| event\_say · 14>18 | e.message:findi("venture to oggok") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L19) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 14>20 | e.message:findi("venture to oggok") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L21) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_trade · 29 | A tattered note #18751 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L30) Indigo, Brotherhood, Yegek, Larin, progression, carefully, welcoming, obtained, official • Faction Indigo Brotherhood #270 100 • Faction Emerald Warriors #326 -15 • Faction Steel Warriors #311 -5 • Faction Primordial Malice #1522 -200 • QuestReward Old Training Tunic\* #13580 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 100 and a sealed letter #18843 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Seloxia_Punox.lua#L37) Teir, Dal, Indigo, Brotherhood, King, Naythox, Thex, teir'dal, courier, further, service, warrior · gratitude • Faction Indigo Brotherhood #270 10 • Faction Emerald Warriors #326 -1 • Faction Steel Warriors #311 -1 • Faction Primordial Malice #1522 -20 • QuestReward pool Bronze Short Sword #5026 \| Cloth Cap #1001 \| Cloth Veil #1002 \| Cloth Choker #1003 \| Cloth Shirt #1004 \| Cloth Shawl #1005 \| Rusty Axe #5014 \| Rusty Scythe #5015 \| Rusty Scimitar #5021 \| Bronze Long Sword #5027 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02516

**Sivy G-Noir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Sivy_G-Noir.lua)

NPC candidates 41085

**Inputs** · hail / wares

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Sivy_G-Noir.lua#L3) simply, wares, gawk, view, wish · question |
| event\_say · 4 | e.message:findi("wares") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Sivy_G-Noir.lua#L5) Simply, Weapons, necessary, pole-arms, smithing, pommels, require |

## T02517

**Trizam N-Tan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua)

NPC candidates 41065

**Inputs** · hail / deathfist / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L3) \[deathfist\] · Cauldron, Hate, Trizam, deathfist, agendas, warrior, reason, return · request, question |
| event\_say · 4>5 | e.message:findi("deathfist") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L6) \[collect\] · Malden's, Fancy, Deathfist, Orcs, Commonlands, Freeport, King, Nathox, appointed, spending, warriors, collect, mission · request, hunt, question |
| event\_say · 4>7 | e.message:findi("deathfist") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L8) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 4>9 | e.message:findi("deathfist") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L10) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_say · 12>13 | e.message:findi("collect") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L14) King, Naythox, Thex, Commonlands, Leave, Hooks, Innoruuk, yourself, command, hanging, venture, reason · request, hunt, directions, gratitude, standing |
| event\_say · 12>15 | e.message:findi("collect") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L16) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 12>17 | e.message:findi("collect") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L18) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L25) instructed, return, fewer, picks, four · request |
| event\_trade · 27 | player:GetFactionValue(NPC) \>= 100 and Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Trizam_N-Tan.lua#L28) King, Neriak, instructed, provisions, pantries, choose, reward · gratitude • Faction Indigo Brotherhood #270 10 • Faction Emerald Warriors #326 -1 • Faction Steel Warriors #311 -1 • Faction Primordial Malice #1522 -20 • QuestReward pool Rotgrub Rye #13022 \| Neriak Nectar #13021 · XP 1000 · coin 0c 5s 2g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02523

**vengeful spirit** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/vengeful_spirit.lua)

NPC candidates 41106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 6000000 |
| event\_timer · - | — | stop\_timer "despawn" |
| event\_timer · - | — | depop |
| event\_trade · 16 | Scroll of Flayed Goblin Skin #18401 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/vengeful_spirit.lua#L18) brightly, catches, quickly, cackle, flames · standing • stop\_timer "despawn" • QuestReward Blued Two-Handed Hammer #6403 · XP 132775 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02518

**Volkoon D-Dbth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Volkoon_D-Dbth.lua)

NPC candidates 41059

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Volkoon_D-Dbth.lua#L3) pleased, stocked, report, fully, goods · greeting |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Volkoon_D-Dbth.lua#L11) Neriak, conducting, business, suitable, talented, forward • Faction Dark Bargainers #236 2 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Volkoon_D-Dbth.lua#L17) immediately, promised, returned, reward, bread · gratitude • Faction Dark Bargainers #236 4 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02519

**Vorshar the Despised** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Vorshar_the_Despised.lua)

NPC candidates 41081

**Inputs** · hail / selected / legend / combine / return / worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Vorshar_the_Despised.lua#L3) \[selected by Innoruuk\] · Findim, Vorshar, Despised, Innoruuk, Realm, Heroes, sacrificed, delighted, important, business, selected · greeting, standing, question |
| event\_say · 4 | e.message:findi("selected") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Vorshar_the_Despised.lua#L5) \[nor of my legend\] · Hateful, Father, However, intelligence, explain, lacking, thought, easily · question |
| event\_say · 6 | e.message:findi("legend") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Vorshar_the_Despised.lua#L7) \[Combine Empire.\] · Dark, Elf, Innoruuk's, Combine, Empire, Teir, Dal, creatures, decision, uprising, discuss, opposed |
| event\_say · 8 | e.message:findi("combine") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Vorshar_the_Despised.lua#L9) \[allowed a return\] · Combine, Empire, Innoruuk, Hall, Heroes, Norrath, short-lived, punishment, amusement, appealing, ascension · request |
| event\_say · 10 | e.message:findi("return") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Vorshar_the_Despised.lua#L11) \[consider themselves worthy\] · Dark, Father's, Father, Realm, Heroes, Innoruuk's, recognition, themselves, followers, judgement, consider · standing |
| event\_say · 12 | e.message:findi("worthy") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Vorshar_the_Despised.lua#L13) Dark, Father, Without, emotionless, impatience, furthered, imbeciles, judgement · request, trade, conflict |

## T02520

**Yegek B-Larin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua)

NPC candidates 41029

**Inputs** · hail / seloxia / second test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L3) \[sent\] · Indigo, Cauldron, Hate, Yegek, corridors, brother, welcome, likely, speak · greeting, question |
| event\_say · 4>5 | e.message:findi("seloxia") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L6) First, Combine, brotherhood, continue, entering, increase, dangers · request, gratitude, conflict • SummonCursorItem Empty Bag #17942 |
| event\_say · 4>8 | e.message:findi("seloxia") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L9) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 4>10 | e.message:findi("seloxia") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L11) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_say · 13>14 | e.message:findi("second test") → player:GetFactionValue(NPC) \>= 100 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L15) Indigo, Brotherhood, Show, undesirables, themselves, strength, happens, battle · request |
| event\_say · 13>16 | e.message:findi("second test") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L17) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 13>18 | e.message:findi("second test") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L19) Indigo, Brotherhood, trophy, halls, fine, head |
| event\_trade · 27 | player:GetFactionValue(NPC) \>= 100 and Bag of Eyes n Bones #13887 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L28) \[ready for the second test\] · provisions, second, ready, nice, test · question • Faction Indigo Brotherhood #270 5 • Faction Emerald Warriors #326 -1 • Faction Steel Warriors #311 -1 • Faction Primordial Malice #1522 -10 • QuestReward pool Iron Ration #13005 \| Ration #13007 · XP 3000 · coin 5c 0s 0g 0p |
| event\_trade · 34 | Short Sword\* #9998 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L35) Show, sometimes, required, warriors, battle, center · request, hunt • spawn2 TeirDal\_coward · 41119, 0, 0, -1218, -25, -25, 128 |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= 100 and Teir\`Dal Head #13888 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Yegek_B-Larin.lua#L38) Innoruuk, performed, addition, deserves, brother, greatly • Faction Indigo Brotherhood #270 15 • Faction Emerald Warriors #326 -2 • Faction Steel Warriors #311 -1 • Faction Primordial Malice #1522 -30 • QuestReward Sullied Two Handed Sword #10830 · XP 500 · coin 5c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02521

**Zanotix Ixtaz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Zanotix_Ixtaz.lua)

NPC candidates 41044

**Inputs** · what indigo sabres / blue flame / ritual

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("what indigo sabres") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Zanotix_Ixtaz.lua#L3) Indigo, Teir, Dal, Neriak, Lord, Hate, successfully, constructed, adamantite, interested, swordsmen |
| event\_say · 4 | e.message:findi("blue flame") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Zanotix_Ixtaz.lua#L5) \[ritually\] · Blue, Flame, Vengence, Zanotix, adamantite, sacrificed, ancestral, unmatched, absently |
| event\_say · 6 | e.message:findi("ritual") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Zanotix_Ixtaz.lua#L7) Ritual, 75, instance, platinum, remember, lately, pieces · trade, question |
| event\_trade · 14 | platinum 75 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Zanotix_Ixtaz.lua#L15) Librarian, Nallar, Denouncer, Ixtaz, 3, pockets, quickly, return, coins, least · request · variable • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Vial of Noble's Blood #1890 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakb/Zanotix_Ixtaz.lua#L18) Neriak, Citizen, Almost, immediately, sacrifice, violently, brightly, presence · conflict · variable • spawn2 vengeful\_spirit · 41106, 0, 0, -867, 70, -35, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


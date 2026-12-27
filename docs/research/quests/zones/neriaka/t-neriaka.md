# Neriak - Foreign Quarter · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Andara C-Luzz](#t02463) · [Bull Crusher](#t02464) · [Dran -slug- Rembor](#t02465) · [Guard F-Lok](#t02466) · [Guard Lumpin](#t02467) · [Guard N-Mar](#t02468) · [Guard Q-Tentu](#t02469) · [Guard Quexill](#t02470) · [Guard Swang](#t02471) · [Guard To-Biath](#t02472) · [Guard Tolax](#t02473) · [Pungla](#t02474) · [Rolynn B-Div](#t02475) · [Sal Drana](#t02476) · [Smaka](#t02477) · [Soulbinder Nola Z-Ret](#t02478) · [The Gobbler](#t02479) · [Uglan](#t02480) · [X-Ta Tempi](#t02481) · [X-Ta Timpi](#t02482) · [X-Ta Tompi](#t02483)

## T02463

**Andara C-Luzz** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Andara_C-Luzz.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Black Mamba Skin #16166 + Leatherfoot Short Bow #19582 + Lock of Zombie Hair #19583 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Andara_C-Luzz.lua#L9) Here's, Use, rogue, young • QuestReward Ebon Short Bow #19611 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02464

**Bull Crusher** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Bull_Crusher.lua)

NPC candidates 40049

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Bull_Crusher.lua#L3) Huh, Youse, sumthin · trade, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Bull_Crusher.lua#L11) Deez, Here's, Tanks, muffins, stocked, mmmmm, money, meez • Faction Dark Bargainers #236 2 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Bull_Crusher.lua#L17) Weeze, getting, loaves, bread, check, happy • Faction Dark Bargainers #236 4 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02465

**Dran -slug- Rembor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Dran_-slug-_Rembor.lua)

NPC candidates 40061

**Inputs** · ithvol

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("ithvol") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Dran_-slug-_Rembor.lua#L7) Let's, Anyhow, Both, successful, important, bonings, boning, errand · request, question |
| event\_trade · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Dran_-slug-_Rembor.lua#L14) Gee, straight, thanks, can't, we're, whole · gratitude |
| event\_trade · 16 | Steel Boning #12073 + Steel Boning #12073 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Dran_-slug-_Rembor.lua#L17) Here's, Dragoon, Szorn, Lesser, Faydark, immediately, provisions, crate · request • QuestReward Crate of Teir\`Dal Provisions #19030 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02466

**Guard F-Lok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua)

NPC candidates 40081

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L11) Smuggler's, Inn, nearby |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L13) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L17) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L29) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 30 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L31) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 32 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L33) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 34 | e.message:findi("paladin guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_F-Lok.lua#L35) Speak, Neriak, paladins, within, vile |

## T02467

**Guard Lumpin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua)

NPC candidates 40067

**Inputs** · Hail / supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L3) Hullo, citizen, wepuns, guard, puts · standing |
| event\_say · 4 | e.message:findi("supplies") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L5) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 6 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L7) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 8 | e.message:findi("weapons") or e.message:findi("forge") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L9) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L11) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 12 | e.message:findi("inn") or e.message:findi("rest") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L13) Smuggler's, Inn, nearby |
| event\_say · 14 | e.message:findi("warrior guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L15) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 16 | e.message:findi("indigo brotherhood") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L17) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L19) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 20 | e.message:findi("queen") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L21) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 22 | e.message:findi("rogue guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L23) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 24 | e.message:findi("cleric guild") or e.message:findi("healer") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L25) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 26 | e.message:findi("the dead") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L27) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 28 | e.message:findi("tavern") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L29) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 30 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L31) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 32 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L33) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 34 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L35) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 36 | e.message:findi("paladin guild") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Lumpin.lua#L37) Speak, Neriak, paladins, within, vile |

## T02468

**Guard N-Mar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua)

NPC candidates 40085

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L11) Smuggler's, Inn, nearby |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L13) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L17) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L29) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 30 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L31) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 32 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L33) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 34 | e.message:findi("paladin guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_N-Mar.lua#L35) Speak, Neriak, paladins, within, vile |

## T02469

**Guard Q-Tentu** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua)

NPC candidates 40051

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L11) Smuggler's, Inn, nearby |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L13) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L17) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L29) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 30 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L31) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 32 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L33) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 34 | e.message:findi("paladin guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Q-Tentu.lua#L35) Speak, Neriak, paladins, within, vile |

## T02470

**Guard Quexill** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua)

NPC candidates 40047

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L11) Smuggler's, Inn, nearby |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L13) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L17) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L29) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 30 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L31) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 32 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L33) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 34 | e.message:findi("paladin guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Quexill.lua#L35) Speak, Neriak, paladins, within, vile |

## T02471

**Guard Swang** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua)

NPC candidates 40046

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L11) Smuggler's, Inn, nearby |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L13) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L17) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L29) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 30 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L31) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 32 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L33) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 34 | e.message:findi("paladin guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Swang.lua#L35) Speak, Neriak, paladins, within, vile |

## T02472

**Guard To-Biath** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua)

NPC candidates 40116

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L11) Smuggler's, Inn, nearby |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L13) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L17) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L29) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 30 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L31) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 32 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L33) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 34 | e.message:findi("paladin guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_To-Biath.lua#L35) Speak, Neriak, paladins, within, vile |

## T02473

**Guard Tolax** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua)

NPC candidates 40063

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / necromancer guild \| shadowknight guild / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") or e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L11) Smuggler's, Inn, nearby |
| event\_say · 12 | e.message:findi("warrior guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L13) Within, Commons, Quarter, Indigo, Brotherhood, Teir, Dal, Cauldron, Hate, teir'dal, warriors, found, train |
| event\_say · 14 | e.message:findi("indigo brotherhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L15) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 16 | e.message:findi("king") or e.message:findi("leader") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L17) Neriak, King, Naythox, Thex, kingdom, mighty, ruled, dark, fist |
| event\_say · 18 | e.message:findi("queen") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L19) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 20 | e.message:findi("rogue guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L21) Ebon, Mask, Neriak, Hall, Third, Gate, rogues, within, lies |
| event\_say · 22 | e.message:findi("cleric guild") or e.message:findi("healer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L23) Third, Gate, Spires, Innoruuk, Priests, temple, enter |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L25) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 26 | e.message:findi("tavern") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L27) Commons, Quarter, Toadstool's, Blind, Fish, recommend, taverns, either, quite |
| event\_say · 28 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L29) Dead, Lodge, Third, Gate, shadowknights, necromancers, called, reside, within |
| event\_say · 30 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L31) Within, Market, View, pottery, quarter, barrel, public, found |
| event\_say · 32 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L33) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 34 | e.message:findi("paladin guild") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Guard_Tolax.lua#L35) Speak, Neriak, paladins, within, vile |

## T02474

**Pungla** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Pungla.lua)

NPC candidates 40088

**Inputs** · hail / flaming pungla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Pungla.lua#L3) \[Flaming Pungla\] · Drink, Flaming, Pungla, suggest, welcome, drinks, finest, lands · greeting |
| event\_say · 4 | e.message:findi("flaming pungla") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Pungla.lua#L5) Greatest, Plunga's, Buy, Dey, creation, charge, drink, golds, t'ree · trade |
| event\_trade · 12 | gold 3 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Pungla.lua#L13) Bottoms • QuestReward Flaming Pungla #13382 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 23 | e.joined | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Pungla.lua#L24) Guards |

## T02475

**Rolynn B-Div** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Rolynn_B-Div.lua)

NPC candidates 40003

**Inputs** · Hail / raider \| leather \| narex

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Rolynn_B-Div.lua#L3) talk, wish · greeting |
| event\_say · 4 | e.message:findi("raider") or e.message:findi("leather") or e.message:findi("narex") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Rolynn_B-Div.lua#L5) Talk, Head, Master, Narex, Indigo, Brotherhood |
| event\_waypoint\_arrive · 10 | (e.wp == 3) or (e.wp == 8) or (e.wp == 18) | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Rolynn_B-Div.lua#L11) Hear, Master, Narex, Indigo, Brotherhood, Leatherfoot, Raider, offering, skullcap, every, piece, gold · trade |

## T02476

**Sal Drana** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Sal_Drana.lua)

NPC candidates 40066

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Sal_Drana.lua#L3) pleased, stocked, report, fully, goods · greeting |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Sal_Drana.lua#L11) Neriak, conducting, business, suitable, talented, forward • Faction Dark Bargainers #236 2 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Sal_Drana.lua#L17) immediately, promised, returned, reward, bread · gratitude • Faction Dark Bargainers #236 4 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02477

**Smaka** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Smaka.lua)

NPC candidates 40034

**Inputs** · hail / cough elixir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Smaka.lua#L5) looks, mebby, stuff, cure · question |
| event\_say · 6 | e.message:findi("cough elixir") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Smaka.lua#L7) 1000, platinum, bedder, secret, feels, money · trade, question |
| event\_trade · 14 | platinum 1000 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Smaka.lua#L15) Okay, drink, enjoy • Faction Dark Bargainers #236 3 • Faction Dreadguard Outer #334 1 • Faction Dreadguard Inner #370 1 • QuestReward Cough Elixir #14365 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02478

**Soulbinder Nola Z-Ret** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Soulbinder_Nola_Z-Ret.lua)

NPC candidates 40007

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Soulbinder_Nola_Z-Ret.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Soulbinder_Nola_Z-Ret.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02479

**The Gobbler** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua)

NPC candidates 40040

**Inputs** · hail / hehe meat / froggy legs / chef dooga / pick up froglok legs / nerbilik / deliver grub locker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L3) \[HEHE meat / froggy legs\] · Meat, High, froggy, dwarf, human, gots, hehe |
| event\_say · 4 | e.message:findi("hehe meat") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L5) Erudite, Mmmm, together, mashed, human, tasty, hehe · question |
| event\_say · 6 | e.message:findi("froggy legs") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L7) \[Chef Dooga / Nerbilik\] · Froggy, Chef, Dooga, Trolls, Eat, Nerbilik, Neriak, friend, leave, tasty, glad, legs · standing |
| event\_say · 8 | e.message:findi("chef dooga") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L9) \[froglok legs / pick up froglok legs\] · Friend, Oggok, Chef, Dooga, Used, Neriak, Gobbler, Fat, beautiful, froglok, supply, trolls, legs |
| event\_say · 10 | e.message:findi("pick up froglok legs") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L11) Oggok, Chef, Dooga, froglok, maybe, speak, coin, legs · request, directions, trade, standing |
| event\_say · 12 | e.message:findi("nerbilik") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L13) \[deliver grub locker\] · Big, Nerbilik, Gobbler, promised, deliver, locker, person, tearsy · request, standing |
| event\_say · 14 | e.message:findi("deliver grub locker") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L15) Hmm, Locks, Nerbilik, wrapping, opening, pickles, special, locker · trade • SummonCursorItem Grub Locker #12203 |
| event\_trade · 24 | Preserved Leg #13384 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/The_Gobbler.lua#L25) Uggh, Froglok, smelly, trolls, hate, legs • Faction Neriak Ogre #353 5 • QuestReward none · XP 5000 · coin 0c 0s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02480

**Uglan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Uglan.lua)

NPC candidates 40030

**Inputs** · hail / like / mean

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Uglan.lua#L3) \[like dark elves / mean\] · Uglan, Mighty, Member, Crakneks, crush, elves, dark, mean, ogre · question |
| event\_say · 4 | e.message:findi("like") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Uglan.lua#L5) friends, elves, dark, love |
| event\_say · 6 | e.message:findi("mean") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Uglan.lua#L7) Neriak, friendly, anymore, person, elves, ogres |
| event\_trade · 14 | A Cracked Stein #13357 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/Uglan.lua#L15) Oggok, Nektulos, Forest, Lork, Ogres, deliver, message, runners, waiting, elves · request, hunt, directions • Faction The Dead #239 5 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -10 • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02481

**X-Ta Tempi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua)

NPC candidates 40044

**Inputs** · hail / sisters dark / lore of death / the dead / necromancy / hid / components / tasks \| reward / words of possession / words of haunting / words of collection / words of detachment \| words of allure \| words of rupturing \| words of dark paths \| words of suffering \| words of obligation \| words of requisition \| words of acquisition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L5) \[Sisters Dark / Necromancy\] · Sisters, Dark, Necromancy, Art, Bonded, faithful, heart, serve, three, beat |
| event\_say · 3>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L7) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>10 | e.message:findi("sisters dark") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L11) \[Lore of Death / the Dead\] · Sisters, Dark, Keepers, Dread, Lore, Death, Join, Dead, research, shadowed, serve, three · conflict |
| event\_say · 9>12 | e.message:findi("sisters dark") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L13) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 15>16 | e.message:findi("lore of death") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L17) \[words / hid\] · Lore, Death, Its, Through, Old, parchment, research, marked, shadow, bound · conflict |
| event\_say · 15>18 | e.message:findi("lore of death") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 21>22 | e.message:findi("the dead") → player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L23) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 21>24 | e.message:findi("the dead") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L25) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 27>28 | e.message:findi("necromancy") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L29) \[Lore of Death\] · Necromancy, Art, Dead, Binding, Lore, Death, Ancient, research, spells, bones, power, serve · conflict |
| event\_say · 27>30 | e.message:findi("necromancy") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L31) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 33>34 | e.message:findi("hid") → player:GetFactionValue(NPC) \>= 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L35) \[Components\] · Words, Though, Components, yielded, search, tomes, worth, both · directions, trade |
| event\_say · 33>36 | e.message:findi("hid") → otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L37) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 39>40 | e.message:findi("components") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L41) \[tasks / reward\] · Words, components, research, perform, return, reward · request, directions, gratitude |
| event\_say · 39>42 | e.message:findi("components") → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L43) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 45>46 | e.message:findi("tasks") or e.message:findi("reward") → player:GetFactionValue(NPC) \>= 0 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L47) \[Word / Possession / Detachment / Allure / Haunting / Rupturing / Dark Paths / Suffering / Collection / Obligation / Requisition / Acquisition\] · Word, Possession, Detachment, Allure, Haunting, Rupturing, Dark, Paths, Suffering, Collection, Obligation, Requisition, Acquisition, components · request |
| event\_say · 45>48 | e.message:findi("tasks") or e.message:findi("reward") → otherwise | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L49) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 51>52 | e.message:findi("words of possession") → player:GetFactionValue(NPC) \>= 0 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L53) Estate, Unrest, Castle, Mistmoore, Words, Possession, merchant, charred, barbed, dagger, reward · request, gratitude, conflict |
| event\_say · 51>54 | e.message:findi("words of possession") → otherwise | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L55) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 57>58 | e.message:findi("words of haunting") → player:GetFactionValue(NPC) \>= 0 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L59) Estate, Unrest, Castle, Mistmoore, Words, Haunting, merchant, dagger, jasper, chips, given · request |
| event\_say · 57>60 | e.message:findi("words of haunting") → otherwise | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L61) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 63>64 | e.message:findi("words of collection") → player:GetFactionValue(NPC) \>= 0 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L65) Two, Words, Collection, Beza, Eye, Kor, Caza, Guk, darkness, possess, obtain, amber, globe · request |
| event\_say · 63>66 | e.message:findi("words of collection") → otherwise | [L67 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L67) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 69>70 | e.message:findi("words of detachment") or e.message:findi("words of allure") or e.message:findi("words of rupturing") or e.message:findi("words of dark paths") or e.message:findi("words of suffering") or e.message:findi("words of obligation") or e.message:findi("words of requisition") or e.message:findi("words of acqui → player:GetFactionValue(NPC) \>= 0 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L71) Ask, question, another, answer, sister, held |
| event\_say · 69>72 | e.message:findi("words of detachment") or e.message:findi("words of allure") or e.message:findi("words of rupturing") or e.message:findi("words of dark paths") or e.message:findi("words of suffering") or e.message:findi("words of obligation") or e.message:findi("words of requisition") or e.message:findi("words of acqui → otherwise | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L73) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 83 | player:GetFactionValue(NPC) \>= 0 and Charred Dagger #7036 + Bloodstone #10019 + Barbed Bone Chips #10516 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L84) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Possession #11815 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 94 | player:GetFactionValue(NPC) \>= 0 and Ebon Dagger #7037 + Jasper #10020 + Dark Bone Chips #10518 | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L95) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Haunting #11836 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 105 | player:GetFactionValue(NPC) \>= 0 and Sphere of Unrest #10520 + Eye of Kor #10524 + Amber #10022 | [L106 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L106) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Collection (Beza) #11858 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 116 | player:GetFactionValue(NPC) \>= 0 and Globe of Fear #10521 + Eye of Guk #10526 + Jade #10023 | [L117 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tempi.lua#L117) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Collection (Caza) #11864 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02482

**X-Ta Timpi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua)

NPC candidates 40001

**Inputs** · hail / sisters dark / lore of death / the dead / necromancy / hid / components / tasks \| reward / words of detachment / words of rupturing / words of requisition / words of suffering / words of possession \| words of allure \| words of dark paths \| words of haunting \| words of obligation \| words of collection \| words of acquisition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L5) \[Sisters Dark / Necromancy\] · Sisters, Dark, Necromancy, Art, Bonded, faithful, heart, serve, three, beat |
| event\_say · 3>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L7) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>10 | e.message:findi("sisters dark") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L11) \[Lore of Death / the Dead\] · Sisters, Dark, Keepers, Dread, Lore, Death, Join, Dead, research, shadowed, serve, three · conflict |
| event\_say · 9>12 | e.message:findi("sisters dark") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L13) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 15>16 | e.message:findi("lore of death") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L17) \[words / hid\] · Lore, Death, Its, Through, Old, parchment, research, marked, shadow, bound · conflict |
| event\_say · 15>18 | e.message:findi("lore of death") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 21>22 | e.message:findi("the dead") → player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L23) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 21>24 | e.message:findi("the dead") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L25) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 27>28 | e.message:findi("necromancy") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L29) \[Lore of Death\] · Necromancy, Art, Dead, Binding, Lore, Death, Ancient, research, spells, bones, power, serve · conflict |
| event\_say · 27>30 | e.message:findi("necromancy") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L31) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 33>34 | e.message:findi("hid") → player:GetFactionValue(NPC) \>= 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L35) \[Components\] · Words, Though, Components, yielded, search, tomes, worth, both · directions, trade |
| event\_say · 33>36 | e.message:findi("hid") → otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L37) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 39>40 | e.message:findi("components") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L41) \[tasks / reward\] · Words, components, research, perform, return, reward · request, directions, gratitude |
| event\_say · 39>42 | e.message:findi("components") → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L43) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 45>46 | e.message:findi("tasks") or e.message:findi("reward") → player:GetFactionValue(NPC) \>= 0 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L47) \[Word / Possession / Detachment / Allure / Haunting / Rupturing / Dark Paths / Suffering / Collection / Obligation / Requisition / Acquisition\] · Word, Possession, Detachment, Allure, Haunting, Rupturing, Dark, Paths, Suffering, Collection, Obligation, Requisition, Acquisition, components · request |
| event\_say · 45>48 | e.message:findi("tasks") or e.message:findi("reward") → otherwise | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L49) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 51>52 | e.message:findi("words of detachment") → player:GetFactionValue(NPC) \>= 0 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L53) Estate, Unrest, Castle, Mistmoore, Words, Detachment, merchant, charred, dagger, reward, blood · request, gratitude, conflict |
| event\_say · 51>54 | e.message:findi("words of detachment") → otherwise | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L55) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 57>58 | e.message:findi("words of rupturing") → player:GetFactionValue(NPC) \>= 0 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L59) Estate, Unrest, Castle, Mistmoore, Words, Rupturing, festering, merchant, jasper, cloak, given · request |
| event\_say · 57>60 | e.message:findi("words of rupturing") → otherwise | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L61) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 63>64 | e.message:findi("words of requisition") → player:GetFactionValue(NPC) \>= 0 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L65) Plane, Fear, Eye, Fright, Stone, Wraith, Words, Requisition, merchant, given, pearl · request |
| event\_say · 63>66 | e.message:findi("words of requisition") → otherwise | [L67 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L67) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 69>70 | e.message:findi("words of suffering") → player:GetFactionValue(NPC) \>= 0 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L71) Befallen, Iced, Bone, Chips, Globe, Fear, Star, Rose, Quartz, Words, Suffering, merchant, spectres, given · request |
| event\_say · 69>72 | e.message:findi("words of suffering") → otherwise | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L73) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 75>76 | e.message:findi("words of possession")or e.message:findi("words of allure") or e.message:findi("words of dark paths") or e.message:findi("words of haunting") or e.message:findi("words of obligation") or e.message:findi("words of collection") or e.message:findi("words of acquisition") → player:GetFactionValue(NPC) \>= 0 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L77) Ask, question, another, answer, sister, held |
| event\_say · 75>78 | e.message:findi("words of possession")or e.message:findi("words of allure") or e.message:findi("words of dark paths") or e.message:findi("words of haunting") or e.message:findi("words of obligation") or e.message:findi("words of collection") or e.message:findi("words of acquisition") → otherwise | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L79) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 89 | player:GetFactionValue(NPC) \>= 0 and Charred Dagger #7036 + Bloodstone #10019 + Dull Bone Chips #10517 | [L90 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L90) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Detachment #11835 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 100 | player:GetFactionValue(NPC) \>= 0 and Festering Cloak #1343 + Jasper #10020 + Ebon Wand #10515 + Ebon Wand #10515 | [L101 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L101) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Rupturing #11837 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 111 | player:GetFactionValue(NPC) \>= 0 and Eye of Fright #13151 + Wraithstone #10298 + Pearl #10024 | [L112 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L112) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Requisition #11865 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 122 | player:GetFactionValue(NPC) \>= 0 and Globe of Fear #10521 + Star Rose Quartz #10021 + Iced Bone Chips #10519 | [L123 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Timpi.lua#L123) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of the Suffering #11851 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02483

**X-Ta Tompi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua)

NPC candidates 40002

**Inputs** · hail / sisters dark / lore of death / the dead / necromancy / hid / components / tasks \| reward / words of allure / words of dark paths / words of acquisition / words of obligation / words of possession \| words of detachment \| words of rupturing \| words of haunting \| words of suffering \| words of collection \| words of requisition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L5) \[Sisters Dark / Necromancy\] · Sisters, Dark, Necromancy, Art, Bonded, faithful, heart, serve, three, beat |
| event\_say · 3>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L7) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>10 | e.message:findi("sisters dark") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L11) \[Lore of Death / the Dead\] · Sisters, Dark, Keepers, Dread, Lore, Death, Join, Dead, research, shadowed, serve, three · conflict |
| event\_say · 9>12 | e.message:findi("sisters dark") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L13) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 15>16 | e.message:findi("lore of death") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L17) \[words / hid\] · Lore, Death, Its, Through, Old, parchment, research, marked, shadow, bound · conflict |
| event\_say · 15>18 | e.message:findi("lore of death") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 21>22 | e.message:findi("the dead") → player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L23) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 21>24 | e.message:findi("the dead") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L25) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 27>28 | e.message:findi("necromancy") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L29) \[Lore of Death\] · Necromancy, Art, Dead, Binding, Lore, Death, Ancient, research, spells, bones, power, serve · conflict |
| event\_say · 27>30 | e.message:findi("necromancy") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L31) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 33>34 | e.message:findi("hid") → player:GetFactionValue(NPC) \>= 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L35) \[Components\] · Words, Though, Components, yielded, search, tomes, worth, both · directions, trade |
| event\_say · 33>36 | e.message:findi("hid") → otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L37) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 39>40 | e.message:findi("components") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L41) \[tasks / reward\] · Words, components, research, perform, return, reward · request, directions, gratitude |
| event\_say · 39>42 | e.message:findi("components") → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L43) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 45>46 | e.message:findi("tasks") or e.message:findi("reward") → player:GetFactionValue(NPC) \>= 0 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L47) \[Word / Possession / Detachment / Allure / Haunting / Rupturing / Dark Paths / Suffering / Collection / Obligation / Requisition / Acquisition\] · Word, Possession, Detachment, Allure, Haunting, Rupturing, Dark, Paths, Suffering, Collection, Obligation, Requisition, Acquisition, components · request |
| event\_say · 45>48 | e.message:findi("tasks") or e.message:findi("reward") → otherwise | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L49) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 51>52 | e.message:findi("words of allure") → player:GetFactionValue(NPC) \>= 0 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L53) Estate, Unrest, Charred, Pearl, Castle, Mistmoore, Words, Allure, merchant, reward, blood, stone, ruby · request, gratitude, conflict |
| event\_say · 51>54 | e.message:findi("words of allure") → otherwise | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L55) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 57>58 | e.message:findi("words of dark paths") → player:GetFactionValue(NPC) \>= 0 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L59) Estate, Unrest, Guk, Eye, Urd, Star, Rose, Quartz, Words, Dark, Paths, darkness, merchant, given · request |
| event\_say · 57>60 | e.message:findi("words of dark paths") → otherwise | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L61) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 63>64 | e.message:findi("words of acquisition") → player:GetFactionValue(NPC) \>= 0 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L65) Plane, Fear, Fetid, Skin, Scare, Straw, Turmoil, Wart, Words, Acquisition, merchant, given, pearl · request |
| event\_say · 63>66 | e.message:findi("words of acquisition") → otherwise | [L67 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L67) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 69>70 | e.message:findi("words of obligation") → player:GetFactionValue(NPC) \>= 0 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L71) Guk, Eye, Jin, Globe, Fear, Words, Obligation, merchant, spectres, given, stone, jade · request |
| event\_say · 69>72 | e.message:findi("words of obligation") → otherwise | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L73) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 75>76 | e.message:findi("words of possession") or e.message:findi("words of detachment") or e.message:findi("words of rupturing") or e.message:findi("words of haunting") or e.message:findi("words of suffering") or e.message:findi("words of collection") or e.message:findi("words of requisition") → player:GetFactionValue(NPC) \>= 0 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L77) Ask, question, another, answer, sister, held |
| event\_say · 75>78 | e.message:findi("words of possession") or e.message:findi("words of detachment") or e.message:findi("words of rupturing") or e.message:findi("words of haunting") or e.message:findi("words of suffering") or e.message:findi("words of collection") or e.message:findi("words of requisition") → otherwise | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L79) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 89 | player:GetFactionValue(NPC) \>= 0 and Charred Pearl #10083 + Ruby #10035 + Wand #14160 + Bloodstone #10019 | [L90 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L90) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Allure #11829 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 100 | player:GetFactionValue(NPC) \>= 0 and Sphere of Unrest #10520 + Eye of Urd #10523 + Star Rose Quartz #10021 | [L101 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L101) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Dark Paths #11850 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 111 | player:GetFactionValue(NPC) \>= 0 and Fetid Skin #13150 + Scare Straw #13152 + Turmoil Warts #8331 + Pearl #10024 | [L112 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L112) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Acquisition (Beza) #11866 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · 122 | player:GetFactionValue(NPC) \>= 0 and Globe of Fear #10521 + Eye of Jin #10525 + Jade #10023 | [L123 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriaka/X-Ta_Tompi.lua#L123) Accept, quested, reward, thanks, spell, sword · gratitude • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 • QuestReward Words of Obligation #11863 · XP 62000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


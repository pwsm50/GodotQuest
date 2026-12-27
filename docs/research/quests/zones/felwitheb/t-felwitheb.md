# Southern Felwithe · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Elishia Leafrunner](#t00976) · [Farios Elianos](#t00977) · [Guard Golyn](#t00978) · [Guard Mystan](#t00979) · [Guard Plage](#t00980) · [Guard Psape](#t00981) · [Guard Spioko](#t00982) · [Guard Tistan](#t00983) · [Guard Tynthal](#t00984) · [Joren Nobleheart](#t00985) · [Kinool Goldsinger](#t00986) · [Niola Impholder](#t00987) · [Tarker Blazetoss](#t00988) · [Yuin Starchaser](#t00989)

## T00976

**Elishia Leafrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Elishia_Leafrunner.lua)

NPC candidates 62017

**Inputs** · letter back to him

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("letter back to him") | SummonCursorItem Letter to Jeremy #8970 |
| event\_trade · 10 | Letter to Elishia #8969 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Elishia_Leafrunner.lua#L11) \[letter back to him\] · grandson, recently, haven't, letter, taking · gratitude, question • Faction Keepers of the Art #275 10 • Faction King Tearis Thex #279 2 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00977

**Farios Elianos** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Farios_Elianos.lua)

NPC candidates 62018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6>7 | player:GetFaction(NPC) \< 5 → Crushed Pot #20457 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Farios_Elianos.lua#L8) Apparently, Nora, She'll, deficient, groceries, mentally, shopping, cracked · request, question • QuestReward Grocery List #20458 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 6>11 | player:GetFaction(NPC) \< 5 → Bag of Provisions #20459 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Farios_Elianos.lua#L12) Here's, citizens, rendered, services, receipt, across · trade • QuestReward Receipt #20474 · XP 0 · coin 3c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00978

**Guard Golyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua)

NPC candidates 62035

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Golyn.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00979

**Guard Mystan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua)

NPC candidates 62023

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Mystan.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00980

**Guard Plage** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua)

NPC candidates 62032

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Plage.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00981

**Guard Psape** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua)

NPC candidates 62025

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Psape.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00982

**Guard Spioko** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua)

NPC candidates 62034

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Spioko.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00983

**Guard Tistan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua)

NPC candidates 62033

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tistan.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00984

**Guard Tynthal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua)

NPC candidates 62024

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Guard_Tynthal.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00985

**Joren Nobleheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Joren_Nobleheart.lua)

NPC candidates 62000

**Inputs** · hail / sent by the king / accept

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Joren_Nobleheart.lua#L5) King, matter, urgent, hand, hope, sent |
| event\_say · 6 | e.message:findi("sent by the king") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Joren_Nobleheart.lua#L7) Chardokian, Firiona, Vie, King, Tearis, Thex, Chardok, Mountain, disappearance, individuals, familiar, learned, ordered · question |
| event\_say · 8 | e.message:findi("accept") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Joren_Nobleheart.lua#L9) Gather, Chardok, Overking, Bathezid, involvement, kidnapping, forces, living, strike · request, trade |
| event\_trade · 16 | Head of a Prince #10627 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Joren_Nobleheart.lua#L17) Vengeance, However, King, Firiona, King's, Chalice, appreciation, fufilled, returned, efforts, honored • QuestReward Chalice of Kings #10608 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00986

**Kinool Goldsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua)

NPC candidates 62020

**Inputs** · hail / favor / enchanted bow / rain caller / fairie folk / gold dust / remaining component

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L3) \[favor\] · welcome, favor · greeting, question |
| event\_say · 4 | e.message:findi("favor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L5) thought, anyway, myself, really, second · gratitude |
| event\_say · 6 | e.message:findi("enchanted bow") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L7) \[Rain Caller\] · Alas, Another, Rain, Caller, ranger, search |
| event\_say · 8 | e.message:findi("rain caller") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L9) \[deal with the fairie folk / remaining components\] · Rain, Caller, Trueshot, Unfortunately, Someone, components, available, enchanted, remaining, ranger's · request |
| event\_say · 10 | e.message:findi("fairie folk") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L11) \[fairie gold dust\] · Joleena, Keepers, Faydwer, princess, deliver, refuses, stopped, fairie · request, trade |
| event\_say · 12 | e.message:findi("gold dust") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L13) Fairie, enchanted, princess, create, powder, dust · trade |
| event\_say · 14 | e.message:findi("remaining component") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L15) \[fairie gold dust\] · Trueshot, 3000, Rain, Caller, components, enchanted, remaining, donation, longbow · trade |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L21) \[remaining components\] · Rain, Caller, components, remaining, fairie, dust, gold · trade |
| event\_trade · 23 | An Enrollment Letter #18778 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L24) Kinool, Master, Enchanter, Keepers, Art, welcome, aboard, guild, proud, pupil · greeting • Faction Keepers of the Art #275 100 • Faction King Tearis Thex #279 25 • Faction Faydarks Champions #246 15 • Faction The Dead #239 -25 • QuestReward Torn Training Robe\* #13593 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Pouch of Gold Dust #12333 + a wooden heart #12334 + Trueshot Longbow #8401 + gold 3000 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Kinool_Goldsinger.lua#L31) Fine, Rain, Caller, reward, work · gratitude • Faction Keepers of the Art #275 25 • Faction King Tearis Thex #279 6 • Faction Faydarks Champions #246 3 • Faction The Dead #239 -6 • QuestReward Rain Caller #8402 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00987

**Niola Impholder** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua)

NPC candidates 62021

**Inputs** · hail / fetch

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua#L4) \[fetch\] · Keepers, Art, components, welcome, willing, fetch, spell · request, greeting, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("fetch") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua#L10) researching, willing, reward, scroll, spell · request, gratitude |
| event\_say · 8>11 | e.message:findi("fetch") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 20 | player:GetFactionValue(NPC) \>= 0 and item\_lib.count\_handed\_item(NPC, e.trade, {13068}, 4) \> 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua#L21) exactly · gratitude • Faction Keepers of the Art #275 2 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • QuestReward pool Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Flare #15310 \| Spell: Shield of Fire #15332 · exp 20 |
| event\_trade · 28 | An Enrollment Letter #18777 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua#L29) Niola, Impholder, Master, Magician, Keepers, Art, started, welcome, guild, learn, let's · greeting • Faction Keepers of the Art #275 100 • Faction King Tearis Thex #279 25 • Faction Faydarks Champions #246 15 • Faction The Dead #239 -25 • QuestReward Faded Training Robe\* #13592 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 35 | A Torn Drawing #18902 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Niola_Impholder.lua#L36) adventurer, supposed, valiant, assume, reward · gratitude, question • QuestReward Gossamer Robe #1307 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00988

**Tarker Blazetoss** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Tarker_Blazetoss.lua)

NPC candidates 62019

**Inputs** · hail / perform a task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Tarker_Blazetoss.lua#L4) \[perform a task\] · perform, study, task · greeting, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Tarker_Blazetoss.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("perform a task") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Tarker_Blazetoss.lua#L10) Faydark, component, wandering, brethren, efforts, reward · request, gratitude |
| event\_say · 8>11 | e.message:findi("perform a task") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Tarker_Blazetoss.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 20 | An Enrollment Letter #18779 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Tarker_Blazetoss.lua#L21) Keepers, Art, Tarker, You've, Wear, training, wizards', started, welcome, friend · request, greeting • Faction Keepers of the Art #275 100 • Faction King Tearis Thex #279 25 • Faction Faydarks Champions #246 15 • Faction The Dead #239 -25 • QuestReward Singed Training Robe\* #13594 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 27 | player:GetFactionValue(NPC) \>= 0 and Black Wolf Skin #13758 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Tarker_Blazetoss.lua#L28) hardly, needed, thanks, useful, mark · directions, gratitude • Faction Keepers of the Art #275 1 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • QuestReward pool Rusty Dagger #7007 \| Bandages #13009 \| Worn Great Staff #6012 \| Spell: Numbing Cold #15374 \| Copper Band #10004 \| Cracked Staff #6018 \| Gold Ring #10008 · XP 350 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00989

**Yuin Starchaser** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua)

NPC candidates 62036

**Inputs** · hail / robe and clothing / boots / cap / gloves / pantaloons / robe / sleeves / wristband / task / crushbone citadel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L5) \[robe and clothing\] · Keepers, Art, Yuin, Starchaser, Enchantment, Wizardry, Magery, Although, Felwithe, Koada, Dal, experiences, substitute, koada'dal · greeting · variable |
| event\_say · 6 | e.message:findi("robe and clothing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L7) \[task / cap / wristband / gloves / boots / sleeves / pantaloons / robe\] · Curing, Kit, Art, Keepers, assistance, pantaloons, depending, materials, outfitted · request, question • SummonCursorItem Curing Kit #17125 |
| event\_say · 9 | e.message:findi("boots") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L10) \[silk thread\] · Art, Keepers, Boots, Curing, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 12 | e.message:findi("cap") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L13) \[silk thread\] · Art, Keepers, Cap, Curing, Kit, Tattered, Pattern, components, necessary, combine, require, pollen • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 15 | e.message:findi("gloves") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L16) \[silk thread\] · Art, Keepers, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, combine, require • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 18 | e.message:findi("pantaloons") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L19) \[silk thread\] · Art, Keepers, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, drakeling, necessary, combine, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 21 | e.message:findi("robe") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L22) \[silk thread\] · Art, Keepers, Robe, Curing, Kit, Tattered, Pattern, components, drakeling, necessary, pristine, combine • SummonCursorItem Tattered Robe Pattern #11395 |
| event\_say · 24 | e.message:findi("sleeves") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L25) \[silk thread\] · Art, Keepers, Sleeves, Curing, Kit, Tattered, Pattern, components, drakeling, necessary, combine, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 27 | e.message:findi("wristband") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L28) \[silk thread\] · Art, Keepers, Wristband, Curing, Kit, Tattered, Pattern, components, necessary, combine, require, pollen • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 30 | e.message:findi("task") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L31) \[Crushbone Citadel\] · Keepers, Art, Felwithe, Felwithes, Koada, Vie, Clan, Crushbone, Faydarks, Citadel, responsibilities, understanding, discovered, protective · directions |
| event\_say · 32 | e.message:findi("crushbone citadel") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L33) Citadel, Greater, Faydark, Orc, Thaumaturgist, Thaumaturgists, Spell, Book, Keepers, Art, possession, contents, entrance, northern · request, directions |
| event\_trade · 40 | Orc Thaumaturgists Spell Book #20293 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L41) Art, Keeper, Rough, Keepers, Initiate, Staff, Pristine, Forest, Drakeling, Scales, Arborean, Amber, acquired, touches · request, gratitude • Faction Keepers of the Art #275 5 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • QuestReward Rough Art Keepers Initiate Staff #20296 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 48 | Rough Art Keepers Initiate Staff #20296 + Pristine Forest Drakeling Scales #20271 + Arborean Amber #20274 | [L49 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwitheb/Yuin_Starchaser.lua#L49) Art, Keeper, drakeling, arborean, attaches, fashions, pristine • Faction Keepers of the Art #275 5 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • Faction The Dead #239 -1 • QuestReward Art Keepers Initiate Staff #20332 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


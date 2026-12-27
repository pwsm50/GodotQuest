# Neriak - 3rd Gate · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ambassador Rylan](#t02524) · [Belyea K-Jartan](#t02525) · [Draan N-Ryt](#t02526) · [Eolorn J-Axx](#t02527) · [Guard D-bious](#t02528) · [Guard Din-a](#t02529) · [Guard K-Jartan](#t02530) · [Guard L-Crit](#t02531) · [Guard V-Lask](#t02532) · [Hekzin G-Zule](#t02533) · [High Priestess Alexandria](#t02534) · [Ithvol K-Jasn](#t02535) · [Kanthu M-Rekkor](#t02536) · [Krystiana N-Ryt](#t02537) · [Lokar To-Biath](#t02538) · [Loveal S-Nez](#t02539) · [Mare X-Lottl](#t02540) · [Medron Y-Lask](#t02541) · [Mizr N-Mar](#t02542) · [Molon T-Plth](#t02543) · [Nallar Q-Tentu](#t02544) · [Nezzka Tolax](#t02545) · [Noxhil V-Sek](#t02546) · [Pazin Punox](#t02547) · [Perrir Zexus](#t02548) · [Qrixat Du-voy](#t02549) · [Ratraz](#t02550) · [Sazan K-Jartan](#t02551) · [Selzar L-Crit](#t02552) · [Spice](#t02553) · [Talorial D-Estalian](#t02554) · [Tani N-Mar](#t02555) · [Tralon Din-a](#t02556) · [Ulazia W-Selo](#t02557) · [Ulraz S-Lon](#t02558) · [Verina Tomb](#t02559) · [Xantis Ixtax](#t02560) · [Xon Quexill](#t02561)

## T02524

**Ambassador Rylan** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ambassador_Rylan.lua)

NPC candidates 42003

See the source for control flow or shared behavior.

## T02525

**Belyea K-Jartan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Belyea_K-Jartan.lua)

NPC candidates 42101

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Belyea_K-Jartan.lua#L3) Maiden's, Fancy, Ratraz, careful, welcome, handle, ladies, remove · warning, greeting • DoAnim 48 |

## T02526

**Draan N-Ryt** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Draan_N-Ryt.lua)

NPC candidates 42086

**Inputs** · hail / adamantite ore / adamantite chainmail / enchanted adamantite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Draan_N-Ryt.lua#L3) \[adamantite ore / adamantite chainmail\] · Draan, Ryt, adamantite, chainmail, provider, master, purest |
| event\_say · 4 | e.message:findi("adamantite ore") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Draan_N-Ryt.lua#L5) Adamantite, Teir, Dal, Neriak, Nectar, Folded, Ogres, Ogre, Swill, specialized, enchanters, techniques, developed, crafting |
| event\_say · 6 | e.message:findi("adamantite chainmail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Draan_N-Ryt.lua#L7) \[enchanted adamantite\] · Adamantite, Teir, Dal, Veils, Coifs, Tunics, appropriate, specialized, neckguards, techniques, bracelets |
| event\_say · 8 | e.message:findi("enchanted adamantite") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Draan_N-Ryt.lua#L9) Enchanted, Teir, Dal, Forge, adamanatite, appropriate, adamantite, chainmail, requires |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02527

**Eolorn J-Axx** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Eolorn_J-Axx.lua)

NPC candidates 42072

**Inputs** · hail / foreign take / retrieve the chest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Eolorn_J-Axx.lua#L3) \[foreign take\] · guidance, recruits, retrieve, appoint, foreign · directions, conflict |
| event\_say · 4 | e.message:findi("foreign take") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Eolorn_J-Axx.lua#L5) \[retrieve the chest\] · Freeport, operating, awaiting, delivery, retrieve, monthly |
| event\_say · 6 | e.message:findi("retrieve the chest") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Eolorn_J-Axx.lua#L7) Freeport, Commonlands, Search, Giz, accessible, aqueducts, encounter, passages, careful · request, warning • SummonCursorItem A Sealed Letter #18844 |
| event\_trade · 14 | A tattered note #18752 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Eolorn_J-Axx.lua#L15) Ebon, Mask, Here's, Hekzin, Don't, breathin', impress, pretty, trophy, guild · directions, question • Faction Ebon Mask #244 100 • Faction Guards of Qeynos #262 -5 • Faction Wolves of the North #320 -25 • Faction Guardians of the Vale #263 -10 • Faction Carson McCabe #329 -25 • QuestReward Old Black Tunic\* #13581 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 22 | A Locked Chest #13891 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Eolorn_J-Axx.lua#L23) Hall, performed, supremely, former, thanks, offer · gratitude • Faction Ebon Mask #244 10 • Faction Guards of Qeynos #262 -1 • Faction Wolves of the North #320 -2 • Faction Guardians of the Vale #263 -1 • Faction Carson McCabe #329 -2 • QuestReward pool Rusty Dagger #7007 \| Rusty Rapier #7008 \| Rat Fur Cap #1050 \| Rat Pelt Cape #1051 \| Small Lantern #13003 · XP 1000 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02528

**Guard D-bious** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua)

NPC candidates 42114

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("forge") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L13) Commons, Quarter, public, forge |
| event\_say · 14 | e.message:findi("warrior guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L15) Cauldron, Hate, Commons, Quarter, Teir, Dal, Indigo, Brotherhood, teir'dal, warriors, masters, houses |
| event\_say · 16 | e.message:findi("indigo brotherhood") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L17) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L19) Teir, Dal, King, Naythox, Thex, Queen, Cristanos, controlled, teir'dal, fitting, empire, ruler |
| event\_say · 20 | e.message:findi("queen") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L21) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 22 | e.message:findi("rogue guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L23) Within, Hall, Ebon, Mask, Neriak's, quarter, rogues |
| event\_say · 24 | e.message:findi("healer") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L25) Neriak's, Third, Gate, Priests, Innoruuk, Theirs, entering, allowed, temple · question |
| event\_say · 26 | e.message:findi("the dead") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L27) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 28 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L29) Foreign, Quarter, pottery, barrel, public, within, wheel · directions |
| event\_say · 30 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L31) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 32 | e.message:findi("paladin guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L33) Hold, shadowknights, grounds, talking, things, tongue |
| event\_say · 34 | e.message:findi("loom") or e.message:findi("sewing") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_D-bious.lua#L35) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |

## T02529

**Guard Din-a** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua)

NPC candidates 42100

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("forge") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L13) Commons, Quarter, public, forge |
| event\_say · 14 | e.message:findi("warrior guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L15) Cauldron, Hate, Commons, Quarter, Teir, Dal, Indigo, Brotherhood, teir'dal, warriors, masters, houses |
| event\_say · 16 | e.message:findi("indigo brotherhood") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L17) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L19) Teir, Dal, King, Naythox, Thex, Queen, Cristanos, controlled, teir'dal, fitting, empire, ruler |
| event\_say · 20 | e.message:findi("queen") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L21) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 22 | e.message:findi("rogue guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L23) Within, Hall, Ebon, Mask, Neriak's, quarter, rogues |
| event\_say · 24 | e.message:findi("healer") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L25) Neriak's, Third, Gate, Priests, Innoruuk, Theirs, entering, allowed, temple · question |
| event\_say · 26 | e.message:findi("the dead") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L27) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 28 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L29) Foreign, Quarter, pottery, barrel, public, within, wheel · directions |
| event\_say · 30 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L31) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 32 | e.message:findi("paladin guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L33) Hold, shadowknights, grounds, talking, things, tongue |
| event\_say · 34 | e.message:findi("loom") or e.message:findi("sewing") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_Din-a.lua#L35) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |

## T02530

**Guard K-Jartan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua)

NPC candidates 42095

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("forge") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L13) Commons, Quarter, public, forge |
| event\_say · 14 | e.message:findi("warrior guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L15) Cauldron, Hate, Commons, Quarter, Teir, Dal, Indigo, Brotherhood, teir'dal, warriors, masters, houses |
| event\_say · 16 | e.message:findi("indigo brotherhood") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L17) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L19) Teir, Dal, King, Naythox, Thex, Queen, Cristanos, controlled, teir'dal, fitting, empire, ruler |
| event\_say · 20 | e.message:findi("queen") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L21) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 22 | e.message:findi("rogue guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L23) Within, Hall, Ebon, Mask, Neriak's, quarter, rogues |
| event\_say · 24 | e.message:findi("healer") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L25) Neriak's, Third, Gate, Priests, Innoruuk, Theirs, entering, allowed, temple · question |
| event\_say · 26 | e.message:findi("the dead") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L27) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 28 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L29) Foreign, Quarter, pottery, barrel, public, within, wheel · directions |
| event\_say · 30 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L31) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 32 | e.message:findi("paladin guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L33) Hold, shadowknights, grounds, talking, things, tongue |
| event\_say · 34 | e.message:findi("loom") or e.message:findi("sewing") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_K-Jartan.lua#L35) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |

## T02531

**Guard L-Crit** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua)

NPC candidates 42110

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("forge") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L13) Commons, Quarter, public, forge |
| event\_say · 14 | e.message:findi("warrior guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L15) Cauldron, Hate, Commons, Quarter, Teir, Dal, Indigo, Brotherhood, teir'dal, warriors, masters, houses |
| event\_say · 16 | e.message:findi("indigo brotherhood") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L17) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L19) Teir, Dal, King, Naythox, Thex, Queen, Cristanos, controlled, teir'dal, fitting, empire, ruler |
| event\_say · 20 | e.message:findi("queen") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L21) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 22 | e.message:findi("rogue guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L23) Within, Hall, Ebon, Mask, Neriak's, quarter, rogues |
| event\_say · 24 | e.message:findi("healer") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L25) Neriak's, Third, Gate, Priests, Innoruuk, Theirs, entering, allowed, temple · question |
| event\_say · 26 | e.message:findi("the dead") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L27) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 28 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L29) Foreign, Quarter, pottery, barrel, public, within, wheel · directions |
| event\_say · 30 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L31) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 32 | e.message:findi("paladin guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L33) Hold, shadowknights, grounds, talking, things, tongue |
| event\_say · 34 | e.message:findi("loom") or e.message:findi("sewing") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_L-Crit.lua#L35) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |

## T02532

**Guard V-Lask** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua)

NPC candidates 42094

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons / bank / inn \| rest / forge / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / healer / the dead / kiln \| barrel \| oven \| pottery / bard guild \| monk guild / paladin guild / loom \| sewing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L3) Commons, Quarter, filled, houses, guild, items, local · directions, trade |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L5) Commons, Quarter, Spurned, Tower, enchantment, wizardry, circles, science, studied |
| event\_say · 6 | e.message:findi("weapons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L7) Commons, Quarter, Cauldron, Hate, venture, weapons, forges, quite, sold |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L9) Commons, Quarter, Neriak, Down, Under, Within, Burnished, Coin, called, tunnel, place · directions, trade |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L11) Smuggler's, Inn, Foreign, Quarter, outsiders, located, place |
| event\_say · 12 | e.message:findi("forge") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L13) Commons, Quarter, public, forge |
| event\_say · 14 | e.message:findi("warrior guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L15) Cauldron, Hate, Commons, Quarter, Teir, Dal, Indigo, Brotherhood, teir'dal, warriors, masters, houses |
| event\_say · 16 | e.message:findi("indigo brotherhood") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L17) Commons, Quarter, Indigo, Brotherhood, Teir, Dal, King, Naythox, Thex, Dreadguard, Cauldron, Hate, Third, Gate |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L19) Teir, Dal, King, Naythox, Thex, Queen, Cristanos, controlled, teir'dal, fitting, empire, ruler |
| event\_say · 20 | e.message:findi("queen") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L21) Queen, Cristanos, Neriak, Dead, shadowknights, necromancers, called, course, formed |
| event\_say · 22 | e.message:findi("rogue guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L23) Within, Hall, Ebon, Mask, Neriak's, quarter, rogues |
| event\_say · 24 | e.message:findi("healer") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L25) Neriak's, Third, Gate, Priests, Innoruuk, Theirs, entering, allowed, temple · question |
| event\_say · 26 | e.message:findi("the dead") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L27) Dead, Neriak, Queen, Cristanos, Even, Teir, Dal, Lodge, Third, Gate, shadowknights, necromancers, themselves, teir'dal |
| event\_say · 28 | e.message:findi("kiln") or e.message:findi("barrel") or e.message:findi("oven") or e.message:findi("pottery") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L29) Foreign, Quarter, pottery, barrel, public, within, wheel · directions |
| event\_say · 30 | e.message:findi("bard guild") or e.message:findi("monk guild") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L31) Teir, Dal, mythical, teir'dal, nothing, empire, people |
| event\_say · 32 | e.message:findi("paladin guild") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L33) Hold, shadowknights, grounds, talking, things, tongue |
| event\_say · 34 | e.message:findi("loom") or e.message:findi("sewing") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Guard_V-Lask.lua#L35) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |

## T02533

**Hekzin G-Zule** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua)

NPC candidates 42045

**Inputs** · Hail / new rogue / what dark shield of ebon / joining this house

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua#L3) \[new rogue / joining this house of rogues\] · How's, Correct, interest, speaking, joining, appear, rogues · question |
| event\_say · 4>5 | e.message:findi("new rogue") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua#L6) \[Dark Shield of Ebon\] · Ebon, Mask, Nektulos, Dark, Shield, attempting, combine, respect, skilled, create · request • [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua#L8) Ebon, Mask, Master, Hekzin, business, nothing, things, upset, done • SummonCursorItem Empty Bag #17943 |
| event\_say · 4>9 | e.message:findi("new rogue") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua#L10) Ebon, Mask, approach, member, quite, smart, bold · standing |
| event\_say · 12 | e.message:findi("what dark shield of ebon") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua#L13) Dark, Shield, Ebon, Neriak, Besides, advantage, craftsmen, carried, lighter, shields |
| event\_say · 14 | e.message:findi("joining this house") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua#L15) \[Dark Shield of Ebon\] · Ebon, Mask, Nektulos, Dark, Shield, attempting, combine, respect, skilled, create · request • SummonCursorItem Empty Bag #17943 |
| event\_trade · 23 | Bag of Snake Parts #13889 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Hekzin_G-Zule.lua#L24) \[Dark Shield of Ebon\] · Fine, Maybe, Dark, Shield, Ebon, snakescale, already, moment, armor, scrub • Faction Wolves of the North #320 -2 • Faction Guards of Qeynos #262 -1 • Faction Ebon Mask #244 10 • Faction Guardians of the Vale #263 -1 • Faction Carson McCabe #329 -2 • QuestReward Dark Shield of Ebon #12258 · XP 2500 · coin 0c math.random(9)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02534

**High Priestess Alexandria** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua)

NPC candidates 42019

**Inputs** · hail / cleric of innoruuk / interested in proving myself / magical relic / important item / armor recipe / armguard / boot / bracer / breastplate / gauntlet / greave / helm / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L3) \[Cleric of Innoruuk\] · Clerics, Innoruuk, Cleric, necessary, business, training, heathen, loyalty · greeting, question |
| event\_say · 4>5 | player.Class == 2 and player.Race == 6 → e.message:findi("cleric of innoruuk") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L6) \[interested in proving yourself\] · However, God, Obviously, determination, willingness, interested, anything, elements · variable |
| event\_say · 4>7 | player.Class == 2 and player.Race == 6 → e.message:findi("interested in proving myself") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L8) \[magical relic\] · Lord, Innoruuk, Lets, Initiate, Darkpriest, Armor, eagerness, gathering, impressed, promising, devotion |
| event\_say · 4>9 | player.Class == 2 and player.Race == 6 → e.message:findi("magical relic") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L10) \[Helms / Bracers / Boots / Armguards / Greaves / Gauntlets / Breastplates / important items\] · Someone, Initiate, Darkpriest, Helms, Bracers, Boots, Armguards, Greaves, Gauntlets, Breastplates, However, Breastplate, difficulty, important · request • SummonCursorItem Dark Blessed Box #17245 |
| event\_say · 4>12 | player.Class == 2 and player.Race == 6 → e.message:findi("important item") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L13) \[armor recipes\] · Neriak, Forest, Nektulos, Helms, Priests, Rodcet, Nife, responsibility, adventuring, component, creatures, different · request, directions |
| event\_say · 4>14 | player.Class == 2 and player.Race == 6 → e.message:findi("armor recipe") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L15) Dark, Blessed, Box, Simply, Helm, Initiate, Darkpriest, Refined, Holy, Metal, applicable, quantities, necessary, presented · request |
| event\_say · 4>16 | player.Class == 2 and player.Race == 6 → e.message:findi("armguard") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L17) Excellent, Dark, Blessed, Box, Initiate, Darkpriest's, Armguards, 3, Helms, Lifebringer, 1, Garter, Snake, Tongue · request · variable • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 4>19 | player.Class == 2 and player.Race == 6 → e.message:findi("boot") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L20) Boots, Lavastorm, Combine, 2, Helms, Lifebringer, Fire, Beetle, Legs, Flasks, Water, Refined, Holy, Metal • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 4>22 | player.Class == 2 and player.Race == 6 → e.message:findi("bracer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L23) Initiate, Darkpriest's, Bracer, 1, Helm, Lifebringer, Orc, Scalp, Snake, Egg, Red, Wine, Combine, Refined · request • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 4>25 | player.Class == 2 and player.Race == 6 → e.message:findi("breastplate") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L26) Armor, Branaddar, 5, Helms, Lifebringer, 1, Deathfist, Templar, Scalp, Embalming, Dust, Matted, Halfling, Hide · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 4>28 | player.Class == 2 and player.Race == 6 → e.message:findi("gauntlet") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L29) Initiate, Darkpriest's, Gauntlets, 3, Helms, Lifebringer, 1, Halfling, Blood, Leatherfoot, Raiders, Skullcap, Combine, Box · request, conflict • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 4>31 | player.Class == 2 and player.Race == 6 → e.message:findi("greave") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L32) Forge, Refined, Holy, Metal, Initiate, Darkpriest's, Greaves, 4, Helms, Lifebringer, 2, Spiderling, Eyes, Deathfist · request · variable • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 4>34 | player.Class == 2 and player.Race == 6 → e.message:findi("helm") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L35) Helm, God, Rodcet, Nife, Seek, 1, Lifebringer, Low, Quality, Wolf, Skin, Black, Mamba, Short · request, directions, question · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 4>37 | player.Class == 2 and player.Race == 6 → e.message:findi("final test") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L38) Ultricle, Provide, initiates, separated, progress, training, collect · request, gratitude |
| event\_say · 40 | otherwise | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L41) Clerics, Innoruuk, loyalty, willing, prove, sorry, deal |
| event\_trade · 48 | A Tattered Journal pg 1 #22617 + A Tattered Journal pg 2 #22618 + A Tattered Journal pg 3 #22619 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/High_Priestess_Alexandria.lua#L49) Alexandriana, High, Priestess, Neriak, Lord, Innoruuk, Pride, certainly, devotion, youngest, yourself, clerics · request, gratitude · variable • QuestReward Mace of the Darkpriest #22698 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02535

**Ithvol K-Jasn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua)

NPC candidates 42043

**Inputs** · hail / initiate / willing / disciple / deliver the provisions

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6>7 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L8) Spires, hatred, status, within, sense, aura · greeting, question · variable |
| event\_say · 5>6>9 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L10) Although, building, service, trusted, temple, within |
| event\_say · 5>6>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L12) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 5>14>15 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("initiate") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L16) Initiate, station, willing, accept, desire, temple · question · variable |
| event\_say · 5>14>17 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("initiate") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L18) Although, building, service, trusted, temple, within |
| event\_say · 5>14>19 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("initiate") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L20) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 5>22>23 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("willing") → player:GetFactionValue(NPC) \>= 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L24) Spires, Nektulos, Master, Whoopal, Draxiz, Ryt, desecrating, anticipate, halflings, hopeless, initiate · hunt |
| event\_say · 5>22>25 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("willing") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L26) Although, building, service, trusted, temple, within |
| event\_say · 5>22>27 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("willing") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L28) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 5>30>31 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("disciple") → player:GetFactionValue(NPC) \>= 100 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L32) Hate, King, Naythox, Thex, Teir, Dal, Empire, Faydwer, Lesser, Faydark, Mayong, Mistmoore, Fier, Koada · question |
| event\_say · 5>30>33 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("disciple") → player:GetFactionValue(NPC) \>= 0 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L34) Although, building, service, trusted, temple, within |
| event\_say · 5>30>35 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("disciple") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L36) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 5>38>39 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("deliver the provisions") → player:GetFactionValue(NPC) \>= 100 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L40) Dran, Slug, Rembor, Foreign, Quarter, Ithvol, Hate, Empire, Faydark, Camp, establishment, provisions, disciple, prepared · directions |
| event\_say · 5>38>41 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("deliver the provisions") → player:GetFactionValue(NPC) \>= 0 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L42) Although, building, service, trusted, temple, within |
| event\_say · 5>38>43 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("deliver the provisions") → otherwise | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L44) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 47>48>49 | otherwise → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L50) hatred, sense, aura, gift · greeting · variable |
| event\_say · 47>48>51 | otherwise → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L52) Although, building, service, trusted, temple, within |
| event\_say · 47>48>53 | otherwise → e.message:findi("hail") → otherwise | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L54) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_trade · 62 | Head of a Halfling Spy #12497 + Initiate Symbol of Innoruuk #1369 | [L63 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L63) Hate, Kingdom, King, Naythox, Thex, Innoruuk, Wear, calculating, discovered, deceptive, defending, disciple · variable • Faction Priests of Innoruuk #340 50 • Faction King Naythox Thex #278 7 • Faction Clerics of Tunare #226 -17 • Faction Priests of Life #341 -12 • Faction Priests of Marr #362 -7 • Faction Primordial Malice #1522 -200 • QuestReward Disciple Symbol of Innoruuk #1370 · XP 4000 · coin 0c 0s 0g 0p |
| event\_trade · 71 | Voucher of Service to Naythox #12499 + Swiftmoon's Head #12498 + Receipt for Provisions Crate #19029 + Disciple Symbol of Innoruuk #1370 | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ithvol_K-Jasn.lua#L72) King, Naythox, Thex, Regent, Symbol, Innoruuk, Congratulations, usefulness, devotion, service, hatred, ideals · variable • Faction Priests of Innoruuk #340 50 • Faction King Naythox Thex #278 7 • Faction Clerics of Tunare #226 -17 • Faction Priests of Life #341 -12 • Faction Priests of Marr #362 -7 • Faction Primordial Malice #1522 -200 • QuestReward Regent Symbol of Innoruuk #1371 · XP 8000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02536

**Kanthu M-Rekkor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua)

NPC candidates 42075

**Inputs** · material / silk thread / boot / bracer / coif / glove / legging / sleeve / tunic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("material") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L6) \[gloves / boots / bracer / coif / leggings / sleeves / tunic\] · Rivervale, Nektulos, Forest, creatures, dangerous, halflings, materials, halfling · hunt, directions, question |
| event\_say · 7 | e.message:findi("silk thread") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L8) \[sewing kit / loom\] · Silk, Two, spiderling, community, combined, create, sewing |
| event\_say · 9 | e.message:findi("boot") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L10) \[silk thread\] · Ashen, Bone, Mail, Boots, Assembly, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 12 | e.message:findi("bracer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L13) \[silk thread\] · Ashen, Bone, Mail, Bracer, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 15 | e.message:findi("coif") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L16) \[silk thread\] · Ashen, Bone, Mail, Coif, Assembly, Kit, Tattered, Cap, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 18 | e.message:findi("glove") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L19) \[silk thread\] · Ashen, Bone, Mail, Gloves, Assembly, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 21 | e.message:findi("legging") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L22) \[silk thread\] · Ashen, Bone, Mail, Leggings, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 24 | e.message:findi("sleeve") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L25) \[silk thread\] · Ashen, Bone, Mail, Sleeves, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, combine • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 27 | e.message:findi("tunic") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L28) \[silk thread\] · Ashen, Bone, Mail, Tunic, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, halfling, pristine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_trade · 36 | Note to Kanthuk #2416 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Kanthu_M-Rekkor.lua#L37) \[materials\] · Selzar's, Rogue, House, Ebon, Mask, Ashen, Bone, Mail, Neriak, Nektulos, Forest, construction, assembled, materials · directions, greeting · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02537

**Krystiana N-Ryt** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua)

NPC candidates 42087

**Inputs** · hail / nightmare / talk / learning / armor / infused ring / velium sheet / chainmail / platemail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L3) \[nightmares\] · Krystiana, Draan, nightmares, concerned, suffering, recently, terrible · greeting · variable |
| event\_say · 4 | e.message:findi("nightmare") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L5) \[talk\] · sometimes, coherent, forehead, freezing, recently |
| event\_say · 6 | e.message:findi("talk") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L7) \[learning\] · Though, Dark, Stranger, Krystiana, unbelievingly, excitement, feelings, learning, remember · question |
| event\_say · 8 | e.message:findi("learning") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L9) \[armor\] · Neriak's, sometimes, barely, length, master, speaks |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L11) \[infused rings / velium sheets / chainmail / platemail\] · Later, Teir'dal, Forge, eventually, understand, chainmail, platemail, commited · question |
| event\_say · 12 | e.message:findi("infused ring") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L13) Poor, Draan, Celestial, Temper, adamantite, enchanted, infusing, teir'dal, bricks |
| event\_say · 14 | e.message:findi("velium sheet") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L15) Celestial, Temper, adamantite, enchanted, hammering, infusing, muttered |
| event\_say · 16 | e.message:findi("chainmail") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L17) \[infused rings\] · Using, Krystiana, Dark, Lord, chainmail, mentioned, gleaming, teir'dal, imbuing |
| event\_say · 18 | e.message:findi("platemail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Krystiana_N-Ryt.lua#L19) \[velium sheets\] · King, Thex's, Imbuing, adamantite, enchanted, platemail, jointing, muttered · question |

## T02538

**Lokar To-Biath** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua)

NPC candidates 42106

**Inputs** · hail / scribe of dal / dead / vow / innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L7) Scribe, Innoruuk, business, begone · standing |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L9) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 11>12 | e.message:findi("scribe of dal") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L13) \[dead\] · Scribes, Dal, least, since, dead, most · question |
| event\_say · 11>14 | e.message:findi("scribe of dal") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L15) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 17>18 | e.message:findi("dead") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L19) Innoruuk, Blind, Fish, remember, bottle, tithe, wine |
| event\_say · 17>20 | e.message:findi("dead") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L21) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 23>24 | e.message:findi("vow") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L25) Break, Were, 70, Innoruuk, tithe, gold · trade, question |
| event\_say · 23>26 | e.message:findi("vow") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L27) Dark, Bargainers, reputation, precedes, friend |
| event\_say · 29>30 | e.message:findi("innoruuk") → player:GetFactionValue(NPC) \>= 0 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L31) nothing, scribe |
| event\_say · 29>32 | e.message:findi("innoruuk") → otherwise | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L33) Dark, Bargainers, reputation, precedes, friend |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 0 and platinum 7 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L44) Scribe, Dal, break, note · request • Faction Dark Bargainers #236 10 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward A Note #18200 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | Red\_Wine \> 0 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L52) \[vow\] · Innoruuk, Scribe, Dal, Blind, Fish, information, disguised, barkeep, silence, exists • Faction Dark Bargainers #236 10 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Lokar_To-Biath.lua#L65) Dark, Bargainer, unnoticed, death, goes · conflict |

## T02539

**Loveal S-Nez** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua)

NPC candidates 42042

**Inputs** · Hail / delegated duties / perform a test / appointed tasks / Thex Mallet / queen / king / innoruuk / scroll / koada \| fier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L6) \[delegated duties\] · Dead, conversation, delegated, continue, stronger, bravado · question |
| event\_say · 7 | e.message:findi("delegated duties") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L8) \[perform a test\] · Glory, Still, affections, captured, assured, perform, require · directions, conflict, question |
| event\_say · 9>10 | e.message:findi("perform a test") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L11) Lavastorm, Mountain, Range, Sir, Lindeal, Temple, Marr, Use, compromised, everlasting, assistance, sightings, between |
| event\_say · 9>12 | e.message:findi("perform a test") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L13) Dead, things, learn, serve, speak · directions |
| event\_say · 9>14 | e.message:findi("perform a test") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L15) Dead, presence, strike, enter, dare, down · question |
| event\_say · 17>18 | e.message:findi("appointed tasks") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L19) Commonlands, Kizdean, Gix, Utalk, Adarev, Otcin, Remember, appropriate, important, password, journey, require · directions |
| event\_say · 17>20 | e.message:findi("appointed tasks") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L21) Dead, things, learn, serve, speak · directions |
| event\_say · 17>22 | e.message:findi("appointed tasks") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L23) Dead, presence, strike, enter, dare, down · question |
| event\_say · 25>26 | e.message:findi("Thex Mallet") → player:GetFactionValue(NPC) \>= 100 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L27) Thex, Mallet, Queen, successful, retrieval, location, separate, believe |
| event\_say · 25>28 | e.message:findi("Thex Mallet") → player:GetFactionValue(NPC) \>= 0 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L29) Dead, things, learn, serve, speak · directions |
| event\_say · 25>30 | e.message:findi("Thex Mallet") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L31) Dead, presence, strike, enter, dare, down · question |
| event\_say · 33>34 | e.message:findi("queen") → player:GetFactionValue(NPC) \>= 100 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L35) Queen, Teir, Dal, King, Naythox, Dead, Neriak, position, powerful, rightful, servants, teir'dal |
| event\_say · 33>36 | e.message:findi("queen") → player:GetFactionValue(NPC) \>= 0 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L37) Dead, things, learn, serve, speak · directions |
| event\_say · 33>38 | e.message:findi("queen") → otherwise | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L39) Dead, presence, strike, enter, dare, down · question |
| event\_say · 41>42 | e.message:findi("king") → player:GetFactionValue(NPC) \>= 100 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L43) Teir, Dal, Neriak, nonetheless, suppressed, competent, powerful, teir'dal |
| event\_say · 41>44 | e.message:findi("king") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L45) Dead, things, learn, serve, speak · directions |
| event\_say · 41>46 | e.message:findi("king") → otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L47) Dead, presence, strike, enter, dare, down · question |
| event\_say · 49 | e.message:findi("innoruuk") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L50) \[scroll of G'han\] · Prince, Hate, Innoruuk, Dead, Teir, Dal, Norrath, destruction, enveloped, glorious, servants, teir'dal |
| event\_say · 51 | e.message:findi("scroll") | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L52) Innoruuk, Unfortunately, Koada, Dal, Felwithe, Indigo, Brotherhood, necromancer, koada'dal, attempts, directly, commune |
| event\_say · 53 | e.message:findi("koada") or e.message:findi("fier") | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L54) Teir, Dal, Koada, Feir, designated, elvenkind, koada'dal, educated, feir'dal · question |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 100 and Testimony #18828 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L61) \[appointed tasks\] · Dead, interested, appointed, succeeded, valuable, promise · request, question • Faction The Dead #239 25 • Faction Queen Cristanos Thex #303 3 • Faction King Naythox Thex #278 -3 • Faction Keepers of the Art #275 -3 • Faction Eldritch Collective #245 -3 • Faction Primordial Malice #1522 -50 • QuestReward Cloak of the Undead Eye #2317 · XP 33750 · coin 0c 0s 5g 1p |
| event\_trade · 69 | player:GetFactionValue(NPC) \>= 100 and Thex Mallet #13390 | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Loveal_S-Nez.lua#L70) Queen, Cristanos, Reaper, Dead, abandoned, performed, supremely, trembling, believe · gratitude, question • Faction The Dead #239 100 • Faction Queen Cristanos Thex #303 15 • Faction King Naythox Thex #278 -15 • Faction Keepers of the Art #275 -15 • Faction Eldritch Collective #245 -15 • Faction Primordial Malice #1522 -200 • QuestReward Reaper of the Dead #5374 · XP 33750 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02540

**Mare X-Lottl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mare_X-Lottl.lua)

NPC candidates 42051

**Inputs** · hail / tayla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "yoohoo", 4200000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mare_X-Lottl.lua#L6) Yoohoo |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mare_X-Lottl.lua#L11) Two, letting, sweetie, little, dance, gold · greeting, trade, question |
| event\_say · 12 | e.message:findi("tayla") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mare_X-Lottl.lua#L13) Mare, Jasper, belongs, little, really, heart, scamp · directions, question |
| event\_trade · 20 | Jasper #10020 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mare_X-Lottl.lua#L21) Jasper, Tayla, King's, Court, Belyea, Baron, beautiful, important, compared, creature, half-elf · request • QuestReward Klok's Seal #1096 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 23 | gold 2 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mare_X-Lottl.lua#L24) Oooh, overabundance, patron, gold, love · trade • DoAnim 58 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02541

**Medron Y-Lask** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Medron_Y-Lask.lua)

NPC candidates 42014

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Medron_Y-Lask.lua#L3) Furrier, Royale, Norraths, creatures, variety, welcome, finest, lesser · directions, greeting |
| event\_trade · 9 | Basilisk Hatchling Hide #16170 + Basilisk Hatchling Hide #16170 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Medron_Y-Lask.lua#L10) Shadowknight, Lodge, Dead, Innoruuk, Majesty, Queen, Cristanos, strengthen, stretches, assembly, attaches, basilisk • Faction Dark Bargainers #236 5 • Faction Dreadguard Inner #370 1 • Faction Dreadguard Outer #334 1 • QuestReward Scaled Femur Shield #19610 · XP 1000 · coin 0c 0s 0g 0p |

## T02542

**Mizr N-Mar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mizr_N-Mar.lua)

NPC candidates 42011

**Inputs** · hail / coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mizr_N-Mar.lua#L5) scroll · trade, question |
| event\_say · 6 | e.message:findi("coin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mizr_N-Mar.lua#L7) coin · trade, question |
| event\_trade · 14 | gold 50 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mizr_N-Mar.lua#L15) Ahhh, desire, gold, rune · trade • QuestReward Rune of Fortune #10531 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Glowing Coin of Tash #10791 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Mizr_N-Mar.lua#L18) Coin, Tash, Tarn, Raine, Beteria, Library, Erudin, enchantment, enchanted, already, further, final · trade, question • QuestReward Gleaming Coin of Tash #10792 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02543

**Molon T-Plth** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Molon_T-Plth.lua)

NPC candidates 42097

**Inputs** · hail / downstair

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Molon_T-Plth.lua#L3) What's, Maiden's, Fancy, downstairs, real · question |
| event\_say · 4 | e.message:findi("downstair") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Molon_T-Plth.lua#L5) Downstairs, entertainment, gentleman's, paradise, finest, coins · directions |

## T02544

**Nallar Q-Tentu** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua)

NPC candidates 42058

**Inputs** · Hail / denouncer ixtaz sent me / ritual \| blue flame / flayed / vengeance / summon / yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L3) Lower, Say, Heed, secrets, warning, curses, loudly, repeat · warning · variable |
| event\_say · 4 | e.message:findi("denouncer ixtaz sent me") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L5) inaudible, librarian, speaking, stiffens, already · request, question |
| event\_say · 6 | e.message:findi("ritual") or e.message:findi("blue flame") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L7) \[flayed\] · Ritual, Blue, Flame, Father, adamantium, expression, confusion, influence, librarian · conflict, question |
| event\_say · 8 | e.message:findi("flayed") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L9) \[vengeance\] · Denouncer, Flaying, perpetrator, ancestors, vengeance, allowing, instance |
| event\_say · 10 | e.message:findi("vengeance") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L11) \[summon\] · Vengeance, Since, Ironically, Blue, Flame, House, possible, recorded, doorway, usually, wrought · warning |
| event\_say · 12 | e.message:findi("summon") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L13) Denouncer, House, questions, negative, vengeful, victim's, emerge · conflict, question |
| event\_say · 14 | e.message:findi("yes") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L15) Fortunately, House, Hand, translation, questions, vengeance, wouldn't, ability · request, directions, gratitude |
| event\_trade · 22 | Scroll of Flayed Goblin Skin #18401 + Star Ruby #10032 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nallar_Q-Tentu.lua#L23) Hmmm, Unlucky, House, Houses, Everliving, Mayong, Teir, Dal, Try, interjections, examination, magnifying, successful, attacking · directions • QuestReward Scroll of Flayed Goblin Skin #18401 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02545

**Nezzka Tolax** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nezzka_Tolax.lua)

NPC candidates 42066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18757 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Nezzka_Tolax.lua#L5) Hmmm, Ulraz, There's, tougher, turning, better, he'll, shape · directions, question • Faction The Dead #239 100 • Faction Queen Cristanos Thex #303 15 • Faction King Naythox Thex #278 -15 • Faction Keepers of the Art #275 -15 • Faction Eldritch Collective #245 -15 • Faction Primordial Malice #1522 -200 • QuestReward Black Training Tunic\* #13586 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02546

**Noxhil V-Sek** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua)

NPC candidates 42041

**Inputs** · hail / menial tasks / beetle eye / other components / kerra isle beetle / mammoth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L3) \[menial tasks\] · Dead, Still, performed, inducted, echelon, lineage, member · greeting · variable |
| event\_say · 4 | e.message:findi("menial tasks") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L5) \[collecting beetle eyes\] · collecting, beetle, duties, avoid, lower |
| event\_say · 6>7 | e.message:findi("beetle eye") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L8) experiments, designed, further, require, beetle · request • SummonCursorItem Empty Box #17930 |
| event\_say · 6>10 | e.message:findi("beetle eye") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L11) Dead, things, learn, serve, speak · directions |
| event\_say · 6>12 | e.message:findi("beetle eye") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L13) Dead, presence, strike, enter, dare, down · question |
| event\_say · 15>16 | e.message:findi("other components") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L17) \[Kerra Isle beetle / wooly mammoth\] · Kerra, Isle, filling, mammoth, special, beetle, filled · request, gratitude • SummonCursorItem Empty Chest #17932 |
| event\_say · 15>19 | e.message:findi("other components") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L20) Dead, things, learn, serve, speak · directions |
| event\_say · 15>21 | e.message:findi("other components") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L22) Dead, presence, strike, enter, dare, down · question |
| event\_say · 24 | e.message:findi("kerra isle beetle") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L25) Qeynos, Erudin, Kerra, Isle, indigenous, protective, catpeople, friendly, includes |
| event\_say · 26 | e.message:findi("mammoth") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L27) Everfrost, mammoths, beasts, fierce, annoy, found |
| event\_trade · - | — | [L34 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L34) expecting, combined, mammoth, beetle, tusk |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 100 and Box of Beetle Eyes #13389 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L37) \[other components\] · Fantastic, experiments, components, obtaining, believe, further · request • Faction The Dead #239 10 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -20 |
| event\_trade · 36>44 | player:GetFactionValue(NPC) \>= 100 and Box of Beetle Eyes #13389 → randomloot == 1 | QuestReward silver 16 · exp 17150 · Neriak Nectar #13021 + Rotgrub Rye #13022 |
| event\_trade · 36>46 | player:GetFactionValue(NPC) \>= 100 and Box of Beetle Eyes #13389 → randomloot == 2 | QuestReward silver 16 · exp 17150 · Neriak Nectar #13021 + Neriak Nectar #13021 + Rotgrub Rye #13022 + Rotgrub Rye #13022 |
| event\_trade · 36>48 | player:GetFactionValue(NPC) \>= 100 and Box of Beetle Eyes #13389 → randomloot == 3 | QuestReward silver 16 · exp 17150 |
| event\_trade · 51 | player:GetFactionValue(NPC) \>= 100 and Beetle Eye Chest #13395 + Mammoth Tusks #10124 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Noxhil_V-Sek.lua#L52) Excellent, Dead, necromancer, assistance, believe, faction, journey · directions • Faction The Dead #239 20 • Faction Queen Cristanos Thex #303 3 • Faction King Naythox Thex #278 -3 • Faction Keepers of the Art #275 -3 • Faction Eldritch Collective #245 -3 • Faction Primordial Malice #1522 -40 • QuestReward pool Spell: Bind Affinity #15035 \| Spell: Convoke Shadow #15362 \| Spell: Lifedraw #15445 \| Spell: Engulfing Darkness #15355 \| Spell: Heat Blood #15360 \| Spell: Wave of Enfeeblement #15363 · XP 17150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02547

**Pazin Punox** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Pazin_Punox.lua)

NPC candidates 42073

**Inputs** · Hail / dark assassin / vexing you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Pazin_Punox.lua#L6) Hall, Ebon, Mask, outsiders, business, nothing, welcome, rogue · greeting |
| event\_say · 7 | e.message:findi("dark assassin") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Pazin_Punox.lua#L8) Aye, safekeeping, assassin, problem, visited, gladly · request |
| event\_say · 9 | e.message:findi("vexing you") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Pazin_Punox.lua#L10) Lon, House, Innoruuk, Neriak, Pazin, Redeemed, unforgivable, disgraced, betrayal, complete, punished · request |
| event\_trade · 17 | Burning Rapier #7041 + Lon's Head #9438 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Pazin_Punox.lua#L18) laughs · request • QuestReward Vein Rot Sketch #24095 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02548

**Perrir Zexus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua)

NPC candidates 42081

**Inputs** · hail / hematite symbol of Innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3>4 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L5) \[hematite symbol of Innoruuk\] · Salutations, Lord, Innoruuk, Spires, initiates, devotion, hematite, required, actions · variable |
| event\_say · 2>3>6 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L7) Although, building, service, trusted, temple, within |
| event\_say · 2>3>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L9) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 2>11>12 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hematite symbol of Innoruuk") → player:GetFactionValue(NPC) \>= 150 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L13) Lord, Innoruuk, Karana, insignificant, hospitable, restoring, halfling, initiate · request |
| event\_say · 2>11>14 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hematite symbol of Innoruuk") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L15) Although, building, service, trusted, temple, within |
| event\_say · 2>11>16 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hematite symbol of Innoruuk") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L17) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_say · 20>21>22 | otherwise → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L23) Salutations, Lord, Innoruuk, devotion, actions, evident, soul · variable |
| event\_say · 20>21>24 | otherwise → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L25) Although, building, service, trusted, temple, within |
| event\_say · 20>21>26 | otherwise → e.message:findi("hail") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L27) Begone, worthless, decorate, pathetic, innards, service · standing |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 150 and Woven Grass Amulet #14550 + Woven Grass Amulet #14550 + Woven Grass Amulet #14550 + Woven Grass Amulet #14550 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L36) Innoruuk, Wear, representation, importance, medallion, halfling, initiate • Faction Priests of Innoruuk #340 50 • Faction King Naythox Thex #278 7 • Faction Priests of Marr #362 -17 • Faction Clerics of Tunare #226 -12 • Faction Priests of Life #341 -7 • Faction Primordial Malice #1522 -200 • QuestReward Initiate Symbol of Innoruuk #1369 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | A tattered note #18756 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L45) Hate, Perrir, Zexus, High, Priest, Innoruuk, Represent, created, welcome, source, child, guild · greeting • Faction Priests of Innoruuk #340 100 • Faction King Naythox Thex #278 15 • Faction Priests of Marr #362 -35 • Faction Clerics of Tunare #226 -25 • Faction Priests of Life #341 -15 • Faction Primordial Malice #1522 -400 • QuestReward Crimson Training Tunic\* #13585 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 53 | note of recommendation #18148 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L54) Prove, Lord, Innoruuk, Leatherfoot, Raider, perception, abundance, different, requested, bringing · question · variable • Faction Priests of Innoruuk #340 200 • Faction King Naythox Thex #278 30 • Faction Priests of Marr #362 -70 • Faction Clerics of Tunare #226 -50 • Faction Priests of Life #341 -30 • Faction Primordial Malice #1522 -800 • QuestReward none · XP 750 · coin 0c 0s 0g 0p |
| event\_trade · 62 | Leatherfoot Raider Skullcap #13113 | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Perrir_Zexus.lua#L63) Fine, Spires, Innoruuk, reaping, rewards, work · variable • Faction Priests of Innoruuk #340 10 • Faction King Naythox Thex #278 1 • Faction Priests of Marr #362 -3 • Faction Clerics of Tunare #226 -2 • Faction Priests of Life #341 -1 • Faction Primordial Malice #1522 -40 • QuestReward none · XP 250 · coin 8c 5s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02549

**Qrixat Du-voy** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Qrixat_Du-voy.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Qrixat_Du-voy.lua#L3) question |

## T02550

**Ratraz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ratraz.lua)

NPC candidates 42002

**Inputs** · hail / advisor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ratraz.lua#L3) Spend, social, ain't, money, pansy, club |
| event\_say · 4 | e.message:findi("advisor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ratraz.lua#L5) Better, advisor, spender, royal, club, lost |

## T02551

**Sazan K-Jartan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Sazan_K-Jartan.lua)

NPC candidates 42076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Sazan_K-Jartan.lua#L3) You'd, glances, swiftly, better, blades, corner · variable |

## T02552

**Selzar L-Crit** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua)

NPC candidates 42085

**Inputs** · hail / armor / other task / bow / weapon / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua#L5) \[armor\] · Another, House, Ebon, Mask, You've, King, Queen, First, operations, yourself, hopeful, support, thrones · question · variable |
| event\_say · 6 | e.message:findi("armor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua#L7) \[another task\] · Seek, Kanthu, Rekkor, House, Ebon, Mask, outfitted, parchment, m'rekkor, yourself, another · request, directions • SummonCursorItem Note to Kanthuk #2416 |
| event\_say · 9 | e.message:findi("other task") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua#L10) \[weapon / bow\] · House, Ebon, Mask, Although, Rogue, construction, arrogance, position, training, advance · standing |
| event\_say · 11 | e.message:findi("bow") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua#L12) Halfling, Druids, Rivervale, Nektulos, Forest, Leatherfoot, Warriors, Innoruuks, Short, Bow, Black, Mamba, Skin, Lock · hunt |
| event\_say · 13 | e.message:findi("weapon") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua#L14) Beyond, Neriak, Nektulos, Forest, Halflings, Rivervale, Innoruuks, Slay, Large, Snake, Skin, Halfling, Fibula, Clavicle · request, hunt |
| event\_say · 15 | e.message:findi("forge") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua#L16) Blue, Flame, Armory, Neriak, Commons, Ogre, Foreign, Quarter, Sharpening, blacksmithing, purchased, supplies, section, vendors |
| event\_trade · 23 | Halfling Clavicle #19578 + Halfling Fibula #19577 + Large Snake Skin #13060 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Selzar_L-Crit.lua#L24) Carry, enemies, weapon, order, pride, slain • QuestReward Scaled Bone Rapier #19608 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02553

**Spice** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Spice.lua)

NPC candidates 42040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_depart · 3 | e.wp == 1 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Spice.lua#L4) Yoohoo |

## T02554

**Talorial D-Estalian** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua)

NPC candidates 42020

**Inputs** · hail / worthy / task / gather some item / glove / bracer / trouser / slipper / sleeve / skullcap / robe / final test / ready to be test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L3) \[worthy\] · yourself, address, grounds, respect, welcome · greeting, standing, question |
| event\_say · 4 | e.message:findi("worthy") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L5) \[tasks\] · unfortunately, apprentice, gathering, halflings, complete |
| event\_say · 6 | e.message:findi("task") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L7) \[gather some items\] · necessary, resources, halfling, specific, fashion · request |
| event\_say · 8 | e.message:findi("gather some item") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L9) \[Gloves / Robe / Trousers / Sleeves / Skullcap / Bracers / slippers\] · Excellent, Old, Enchanted, Tailors, Kit, Necromancer, Simply, Gloves, Robe, Trousers, Sleeves, Skullcap, Bracers, components · request · variable • SummonCursorItem Old Enchanted Box #17244 |
| event\_say · 11 | e.message:findi("glove") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L12) Unholy, Silk, Gloves, 3, Halfling, Hides, 2, Snake, Eggs, Spiderling, Silks, Cask, Old, Enchanted · request • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 14 | e.message:findi("bracer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L15) Unholy, Silk, Bracer, 1, Halfling, Hide, Deathfist, Scouts, Scalp, 2, Snake, Eggs, Old, Enchanted · request • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 17 | e.message:findi("trouser") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L18) Unholy, Silk, Trousers, 4, Halfling, Hides, 2, Bone, Chips, 3, Spiderling, Silks, 1, Raw · request • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 20 | e.message:findi("slipper") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L21) Unholy, Silk, Slipper, 2, Halfling, Hides, Malachites, Old, Enchanted, Infused, interested, collected, approach, prepared · request • SummonCursorItem An Enchanted Slippers Pattern #22630 |
| event\_say · 23 | e.message:findi("sleeve") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L24) Unholy, Silk, Sleeves, 3, Halfling, Hides, 1, Fire, Beetle, Leg, 4, Bone, Chips, 2 · request • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 26 | e.message:findi("skullcap") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L27) Unholy, Silk, Skullcap, Gather, 1, Halfling, Hide, 2, Deathfist, Scouts, Scalp, Red, Wine, Infused · request, directions • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 29 | e.message:findi("robe") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L30) \[final test\] · Unholy, Silk, Gown, 4, Halfling, Hides, 1, Black, Wolf, Pelt, 2, Embalming, Dusts, Toe · request • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 32 | e.message:findi("final test") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L33) Necromancy, determination, knowledgable, complete, content, require · question |
| event\_say · 34 | e.message:findi("ready to be test") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Talorial_D-Estalian.lua#L35) Necromancy, Writ, Fallen, 4, Seek, Ultricle, construct, excellent, searched, ancient, believe · request, directions • SummonCursorItem An Ancient Book Binding #17243 |

## T02555

**Tani N-Mar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua)

NPC candidates 42000

**Inputs** · hail / new to the hall / venture to freeport / book of souls / note / stanos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L10) ground, picks |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L17) \[new to the Hall\] · Hall, Ebon, Mask, intended, stranger, another, member, warned · greeting |
| event\_say · 18>19 | e.message:findi("new to the hall") → player:GetFactionValue(NPC) \>= 100 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L20) \[ready to venture to Freeport\] · Freeport, acquaintance, prepared, cunning, venture, ready · question |
| event\_say · 18>21 | e.message:findi("new to the hall") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L22) Ebon, Mask, Master, Hekzin, business, nothing, things, upset, done |
| event\_say · 18>23 | e.message:findi("new to the hall") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L24) Ebon, Mask, approach, member, quite, smart, bold · standing |
| event\_say · 26>27 | e.message:findi("venture to freeport") → player:GetFactionValue(NPC) \>= 100 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L28) \[sent by Tani\] · Freeport, Seek, Giz, Dinree, Tani, practicing, contact, mission, usually, shores · directions |
| event\_say · 26>29 | e.message:findi("venture to freeport") → player:GetFactionValue(NPC) \>= 0 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L30) Ebon, Mask, Master, Hekzin, business, nothing, things, upset, done |
| event\_say · 26>31 | e.message:findi("venture to freeport") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L32) Ebon, Mask, approach, member, quite, smart, bold · standing |
| event\_say · 34 | e.message:findi("book of souls") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L35) Book, Souls, Innoruuk, Maestro, Rancor, non-detection, practitioner, experienced, translation, chronicles · request, question · variable |
| event\_say · 36 | e.message:findi("note") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L37) Stanos, You're, Hanns, practice, getting, scamper, scratch, decide · question · variable |
| event\_say · 38 | e.message:findi("stanos") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L39) Stanos, Hahahaha, Tani, crossed, trouble, sends, times, fool · conflict, question |
| event\_trade · 46 | Human Head #13892 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tani_N-Mar.lua#L47) Most, Remember, Neriak, countless, robberies, faithful, training, yourself · request, gratitude • Faction Ebon Mask #244 20 • Faction Guards of Qeynos #262 -1 • Faction Wolves of the North #320 -5 • Faction Guardians of the Vale #263 -2 • Faction Carson McCabe #329 -5 • QuestReward Cinctured Whip #5066 · XP 5000 · coin 0c 9s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02556

**Tralon Din-a** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Tralon_Din-a.lua)

NPC candidates 42065

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02557

**Ulazia W-Selo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua)

NPC candidates 42080

**Inputs** · hail / disease / poison / heal / curing / i.\* heal / innoruuk / heretic / teir / master

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L3) \[Healing / Curing of disease / Curing of poison\] · Spires, Innoruuk, Words, Healing, Curing, Master, Zexus, commands, destiny, disease, welcome, divine · directions, greeting, question |
| event\_say · 4>5 | e.message:findi("disease") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L6) Whatever, First, 6, Innoruuk, acquired, donate, easily, follow, malady · trade |
| event\_say · 4>7 | e.message:findi("disease") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L8) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 10>11 | e.message:findi("poison") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L12) 8, substance, donation, required, coins, heart · trade, question |
| event\_say · 10>13 | e.message:findi("poison") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L14) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 16>17 | e.message:findi("heal") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L18) Spires, Innoruuk, 10, corridors, sacrifice, donation, drifting, binding · trade |
| event\_say · 16>19 | e.message:findi("heal") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L20) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 22>23 | e.message:findi("curing") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L24) Seek, Mistress, Ulazia, curing, w'selo · directions |
| event\_say · 22>25 | e.message:findi("curing") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L26) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 28>29 | e.message:findi("i.\* heal") → player:GetFactionValue(NPC) \>= 0 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L30) Spires, Innoruuk, 10, corridors, sacrifice, donation, drifting, binding · trade |
| event\_say · 28>31 | e.message:findi("i.\* heal") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L32) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 34>35 | e.message:findi("innoruuk") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L36) \[heretics\] · Prince, Hate, Teir, Dal, Him, heretics, teir'dal, higher, homage, surely · trade, conflict |
| event\_say · 34>37 | e.message:findi("innoruuk") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L38) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 40>41 | e.message:findi("heretic") → player:GetFactionValue(NPC) \>= 0 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L42) Speak, Teir, Dal, Innoruuk, Master, Kerton, Spires, heretics, teir'dal, follow, seeing, r'dev |
| event\_say · 40>43 | e.message:findi("heretic") → otherwise | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L44) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 46>47 | e.message:findi("teir") → player:GetFactionValue(NPC) \>= 0 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L48) Teir, Dal, Koada, Feir, koada'dal, neglected, feir'dal, language, superior |
| event\_say · 46>49 | e.message:findi("teir") → otherwise | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L50) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_say · 52>53 | e.message:findi("master") → player:GetFactionValue(NPC) \>= 100 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L54) Priests, Innoruuk, Perrir, Zexus, direction, members, unholy |
| event\_say · 52>55 | e.message:findi("master") → player:GetFactionValue(NPC) \>= 0 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L56) Priests, Innoruuk, devotion, desired, extent, proven |
| event\_say · 52>57 | e.message:findi("master") → otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L58) Priests, Innoruuk, Begone, presence, tolerate, member, words, sane · standing |
| event\_trade · 66 | player:GetFactionValue(NPC) \>= 0 and gold 6 | [L67 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L67) Unnngh, Praise, Innoruuk, failing, breath, body, cast, foes • CastSpell 96, player.ID |
| event\_trade · 69 | player:GetFactionValue(NPC) \>= 0 and gold 8 | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L70) Unnngh, Praise, Innoruuk, failing, breath, body, cast, foes • CastSpell 95, player.ID |
| event\_trade · 72 | player:GetFactionValue(NPC) \>= 0 and gold 10 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulazia_W-Selo.lua#L73) Unnngh, Praise, Innoruuk, failing, breath, body, cast, foes • CastSpell 12, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02558

**Ulraz S-Lon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua)

NPC candidates 42064

**Inputs** · Hail / armor / task / weapon / shield / Ultricle / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L3) \[armor\] · Shadowknight, Lodge, Dead, First, displeasure, protecting, miserable, outfitted, pathetic |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L5) \[another task\] · Seek, Krivn, Tai, Commoner, Neriak, Lodge, Dead, Simply, outfitted, parchment, requested, instruct, yourself · request, directions • SummonCursorItem Request Parchment #19584 |
| event\_say · 7 | e.message:findi("task") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L8) \[weapon / shield\] · Lodge, Dead, Although, Queens, Shadowknight, construction, arrogance, position, subjects, training · standing |
| event\_say · 9 | e.message:findi("weapon") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L10) \[Ultricle\] · Beyond, Neriak, Nektulos, Forest, Ultricle, Leathered, Zombie, Flesh, Petrified, Humerus, Rib, strengthened, abandoned, hardened · request, conflict |
| event\_say · 11 | e.message:findi("shield") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L12) \[Ultricle\] · Ultricle, Nektulos, Forest, Petrified, Femurs, strengthened, abandoned, minerals, walking, graves · request |
| event\_say · 13 | e.message:findi("Ultricle") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L14) Nektulos, Forest, Lavastorm, Mountains, Ultricle, Teir, Dal, Undead, boundaries, displaying, teir'dal, freshly, barren · gratitude, conflict |
| event\_say · 15 | e.message:findi("forge") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L16) Blue, Flame, Armory, Neriak, Commons, Ogre, Foreign, Quarter, Sharpening, blacksmithing, purchased, supplies, section, vendors |
| event\_trade · 22 | Leathered Zombie Flesh #19574 + Petrified Humerus #16197 + Petrified Rib #19554 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L23) completely, afterall, sharpen, useless, return · request • QuestReward Rough Sword Blade #19572 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Sharpened Sword Blade #19573 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L26) surprised, somebody, change, didn't, really · request • Faction The Dead #239 15 • Faction Queen Cristanos Thex #303 2 • Faction King Naythox Thex #278 -2 • Faction Keepers of the Art #275 -2 • Faction Eldritch Collective #245 -2 • Faction Primordial Malice #1522 -30 • QuestReward Bone Hilted Long Sword #19607 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Petrified Femur #19570 + Petrified Femur #19570 + Petrified Femur #19570 + Petrified Femur #19570 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Ulraz_S-Lon.lua#L35) Nektulos, Forest, Lavastorm, Basilisk, Hunt, Hatchling, Skins, Medron, Lask, Furrier, Royale, hatchlings, basilisks, mountains · request, hunt • Faction The Dead #239 15 • Faction Queen Cristanos Thex #303 2 • Faction King Naythox Thex #278 -2 • Faction Keepers of the Art #275 -2 • Faction Eldritch Collective #245 -2 • Faction Primordial Malice #1522 -30 • QuestReward Petrified Femur Shield Frame #19571 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02559

**Verina Tomb** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Verina_Tomb.lua)

NPC candidates 42112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Verina_Tomb.lua#L6) Hatred, Universal, Truth |

## T02560

**Xantis Ixtax** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xantis_Ixtax.lua)

NPC candidates 42060

**Inputs** · hail / ring of the dead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xantis_Ixtax.lua#L3) \[ring of the Dead\] · Feel, Dead, necromancers, disciple, enchant, inspect, serve · greeting · variable |
| event\_say · 4>5 | e.message:findi("ring of the dead") → player:GetFactionValue(NPC) \>= 500 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xantis_Ixtax.lua#L6) Dead, enchantment, believe, drained, enchant, members · trade |
| event\_say · 4>7 | e.message:findi("ring of the dead") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xantis_Ixtax.lua#L8) Dead, things, learn, serve, speak · directions |
| event\_say · 4>9 | e.message:findi("ring of the dead") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xantis_Ixtax.lua#L10) speak, dare · directions, question |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xantis_Ixtax.lua#L17) Dead, 10, require, pieces, gold, ring · trade |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 500 and Ring of the Dead #13394 + gold 10 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xantis_Ixtax.lua#L20) enchanted, disciple, ring • QuestReward Ring of the Dead #13394 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02561

**Xon Quexill** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xon_Quexill.lua)

NPC candidates 42063

**Inputs** · hail / befallen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xon_Quexill.lua#L3) Lodge, Dead, Queen, bleeding, welcome, others, serve · greeting |
| event\_say · 4 | e.message:findi("befallen") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xon_Quexill.lua#L5) Marnek, Solusek, Therefore, Burning, Dead, difficulties, instructions, information, especially, regarding · request, standing |
| event\_trade · 11 | Scroll of the Burning Dead #18474 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xon_Quexill.lua#L12) Queen, interruption, interesting, business, servant, stayed · directions, question • Faction The Dead #239 1 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -3 • Faction Keepers of the Art #275 -3 • Faction Eldritch Collective #245 -3 • Faction Primordial Malice #1522 -3 • QuestReward none · XP 6400 · coin 0c 8s 0g 0p |
| event\_trade · 20 | Ghostly Bridle #31492 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xon_Quexill.lua#L21) Bah, command, paladin, spirits, demand, noble · directions • Faction The Dead #239 1 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -3 • Faction Keepers of the Art #275 -3 • Faction Eldritch Collective #245 -3 • Faction Primordial Malice #1522 -3 • QuestReward Bridle of Sir Ariam #31496 · XP 6400 · coin 0c 0s 0g 0p |
| event\_trade · 29 | A tattered note #18758 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/neriakc/Xon_Quexill.lua#L30) Noxhil, You'd, yourself, another, fortune, better, bother • Faction The Dead #239 100 • Faction Queen Cristanos Thex #303 15 • Faction King Naythox Thex #278 -15 • Faction Keepers of the Art #275 -15 • Faction Eldritch Collective #245 -15 • Faction Primordial Malice #1522 -200 • QuestReward Dark Stained Training Robe\* #13587 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


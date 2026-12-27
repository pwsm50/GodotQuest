# Firiona Vie · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a drachnid spy](#t01071) · [Ailerina the Gentle](#t01008) · [Alex McDarnin](#t01009) · [Allaria Sneakyfeet](#t01010) · [Barnal Flamehand](#t01011) · [Brisha Fyrestone](#t01012) · [Bronto Thudfoot](#t01013) · [Captain Keatar](#t01014) · [Captain Nealith](#t01015) · [Despondo](#t01016) · [Dionin Needlespin](#t01017) · [Dom Pathfinder](#t01018) · [Drake Mountainstorm](#t01019) · [Dune](#t01020) · [Foloal Stormforest](#t01021) · [Frist Furtun](#t01022) · [Frode](#t01023) · [Frothy](#t01024) · [Gearin Gaxx](#t01025) · [Gillia Brissok](#t01026) · [Glinya Sweetpie](#t01027) · [Gracie F-Liler](#t01028) · [Guard Andile](#t01029) · [Guard Eldarn](#t01030) · [Guard Figwynn](#t01031) · [Guard Frandan](#t01032) · [Guard Grizma](#t01033) · [Guard Ivak](#t01034) · [Guard Legolin](#t01035) · [Guard Lithomin](#t01036) · [Guard Meyana](#t01037) · [Guard Opano](#t01038) · [Guard Tobiah](#t01039) · [Guard Vitar](#t01040) · [Guard Winis](#t01041) · [Hero Goxnok](#t01004) · [Hero Goxnok](#t01042) · [Hiptal Frizzleboth](#t01043) · [Kaydin Gaxx](#t01044) · [Kwinn the Outlander](#t01005) · [Lenka Stoutheart](#t01045) · [Lieutenant Darakor](#t01046) · [Luminare Pasinia](#t01047) · [Maidens Voyage](#t01048) · [Marlyn McMerin](#t01049) · [Mister Fizzle](#t01050) · [Nadia Starfeast](#t01051) · [Noilgin Mindtune](#t01052) · [player](#t01072) · [Quegmor O-Cranic](#t01053) · [Quizan Gaxx](#t01054) · [Realla Segoan](#t01006) · [Samitha Lightheart](#t01055) · [Samson](#t01056) · [Scout Bladethorn](#t01057) · [Scout Bowfist](#t01058) · [Scout Tallstump](#t01059) · [Scout Treekill](#t01060) · [Sergeant Daelione](#t01061) · [Shrub Marwood](#t01062) · [Sir Hobble](#t01007) · [Soulbinder Tardon](#t01063) · [Squire Fuzzmin](#t01064) · [Tiblner Milnik](#t01065) · [Tracker Azeal](#t01066) · [Tracker Azeal](#t01067) · [Vekis](#t01068) · [Wella Fargin](#t01069) · [Wellford Fargin](#t01070)

## T01071

**a drachnid spy** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/a_drachnid_spy.lua)

NPC candidates 84311

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/a_drachnid_spy.lua#L4) Hairs, creature, spider's, chatter, horrid, thorax · greeting • [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/a_drachnid_spy.lua#L6) blood-drained, corpse, snack, tome · conflict • attack player.Name |
| event\_death\_complete · - | — | signal Hero\_Goxnok · 84319, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01008

**Ailerina the Gentle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Ailerina_the_Gentle.lua)

NPC candidates 84205

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Ailerina_the_Gentle.lua#L3) entrancing, emerging, soothing, allowed, forgive · request, directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01009

**Alex McDarnin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Alex_McDarnin.lua)

NPC candidates 84173

**Inputs** · Hail / new writings / I want to help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Alex_McDarnin.lua#L3) \[new writings\] · North, Tomorrow, Tribunal, writings, travels, chance, search, best · request, directions, greeting, question |
| event\_say · 4 | e.message:findi("new writings") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Alex_McDarnin.lua#L5) \[you want to help\] · Tribunal, teachings, valuable, writings, ancient, outpost · request |
| event\_say · 6 | e.message:findi("I want to help") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Alex_McDarnin.lua#L7) Talisman, Jasinth, Spirit, Scale, Cripple, Cannibalize, traveling, together, writings, looking, travels · request |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Alex_McDarnin.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Talisman of Shadoo #19267 \| Spell: Shroud of the Spirits #19271 \| Spell: Torrent of Poison #19274 \| Spell: Insidious Decay #19266 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01010

**Allaria Sneakyfeet** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Allaria_Sneakyfeet.lua)

NPC candidates 84209

**Inputs** · hail / plans for the whistler / i am worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Allaria_Sneakyfeet.lua#L3) Whistler, brings, search, sneaky, plans, folk · greeting, question · variable |
| event\_say · 4 | e.message:findi("plans for the whistler") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Allaria_Sneakyfeet.lua#L5) Three, Rivervale's, Rozzut's, Neezee, Goblins, Allaria, Rozzut, Chief, Zambooz's, effectively, bloodshed, knowledge, assassin, positive · request, standing, question |
| event\_say · 6 | e.message:findi("i am worthy") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Allaria_Sneakyfeet.lua#L7) Legend, Allaria, voluntarily, whistling, blowing, effort, friend • SummonCursorItem Rozzuts plans #18347 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01011

**Barnal Flamehand** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Barnal_Flamehand.lua)

NPC candidates 84172

**Inputs** · Hail / aid you in your duty / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Barnal_Flamehand.lua#L3) \[aid me in my duty\] · Fortune, Adventure, High, Council, Erudin, adventurer, services, yourself, acquire, scrolls · directions, question · variable |
| event\_say · 4 | e.message:findi("aid you in your duty") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Barnal_Flamehand.lua#L5) \[reward\] · Venture, Within, Atol's, Spectral, Shackles, Tears, Druzzil, Inferno, Kabor, Pillar, Frost, High, Council, Fear · request, gratitude |
| event\_say · 6 | e.message:findi("reward") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Barnal_Flamehand.lua#L7) Fare, empty-handed, already, located, scrolls, return · request |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Barnal_Flamehand.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Tears of Solusek #19329 \| Spell: Abscond #19320 \| Spell: Thunderbold #19324 \| Spell: Tishan\`s Discord #19317 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01012

**Brisha Fyrestone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Brisha_Fyrestone.lua)

NPC candidates 84165

**Inputs** · special fire emerald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("special fire emerald") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Brisha_Fyrestone.lua#L3) Even, Simply, Drake, difference, between, emerald, request, special · request, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01013

**Bronto Thudfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Bronto_Thudfoot.lua)

NPC candidates 84129

**Inputs** · Hail / lizardtown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Bronto_Thudfoot.lua#L3) What's, Shouldn't, dangerous, having, bread, cakes, place · question • DoAnim 69 |
| event\_signal · 9 | e.signal == 1 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Bronto_Thudfoot.lua#L10) Heh, Going, General, Kunark, measuring, grow, head, lets, play • DoAnim 64 • signal Lenka\_Stoutheart · 84130, 1 |
| event\_signal · 13 | e.signal == 2 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Bronto_Thudfoot.lua#L14) \[Cabby Pale Ale\] · Lenka, Samson, Cabby, Pale, Ale, bashed-up, dangerous, carrying, couldn't, explorer · question • DoAnim 59 |
| event\_signal · 16 | e.signal == 3 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Bronto_Thudfoot.lua#L17) Cabby, Pale, Ale, Cabilis, lizardtown, drunken, bottle, bought, really • signal Lenka\_Stoutheart · 84130, 2 |
| event\_signal · 19 | e.message:findi("lizardtown") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Bronto_Thudfoot.lua#L20) Iksar, Combine, Empire, lizardmen, extinct, raptors, thought, called |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01014

**Captain Keatar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua)

NPC candidates 84156

**Inputs** · hail / goblin raider / goblin battlemaster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua#L3) \[goblin raiders\] · Beware, Firiona, Vie, continue, assault, outpost, outside, raiders · warning, greeting |
| event\_say · 4 | e.message:findi("goblin raider") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua#L5) nuisance, presence, trackers, implore, outpost · request |
| event\_say · 6>7 | e.message:findi("goblin battlemaster") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua#L8) Faydark, battlemasters, formidable, defeated, fighters, ringmail · request, gratitude |
| event\_say · 6>9 | e.message:findi("goblin battlemaster") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua#L10) Union, Vie, performed, deeds, fully, trust · standing |
| event\_say · 6>11 | e.message:findi("goblin battlemaster") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua#L12) Union, Vie, Leave, incarcerate, sight, ally · standing |
| event\_trade · 20 | Red Headband #12922 + Red Headband #12922 + Red Headband #12922 + Red Headband #12922 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua#L21) \[goblin battlemasters\] · battlemasters, resources, outpost, goblin, plains · hunt, gratitude • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward none · XP 1000 · coin 0c 8s 0g 0p |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 100 and Goblin Bracer #12923 + Goblin Bracer #12923 + Goblin Bracer #12923 + Goblin Bracer #12923 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Keatar.lua#L29) Felwithe, crafted, outpost, rangers, swiftly, accept • Faction Inhabitants of Firiona Vie #248 10 • Faction Emerald Warriors #326 6 • Faction Storm Guard #312 6 • Faction Legion of Cabilis #441 -2 • Faction Pirates of Gunthak #313 -2 • QuestReward pool Faydark Ringmail Coif #12924 \| Faydark Ringmail Collar #12925 \| Faydark Ringmail Coat #12926 \| Faydark Ringmail Mantle #12927 \| Faydark Ringmail Skirt #12928 \| Faydark Ringmail Sleeves #12929 \| Faydark Ringmail Bracer #12930 \| Faydark Ringmail Gloves #12931 \| Faydark Ringmail Pants #12932 \| Faydark Ringmail Boots |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01015

**Captain Nealith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Nealith.lua)

NPC candidates 84157

**Inputs** · Hail / join the defense / sibling

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Nealith.lua#L3) \[join the defense of the outpost\] · Stand, Norrath, Thex, Already, Kunark, adventurers, mercenaries, adventurer, warriors, defense · greeting • DoAnim 60 |
| event\_say · 5 | e.message:findi("join the defense") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Nealith.lua#L6) Join, Reports, Abandon, Already, population, sibling's, drolvarg, indicate, greater · request, hunt, trade • DoAnim 67 |
| event\_say · 8 | e.message:findi("sibling") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Nealith.lua#L9) Marltek, Drolvarg, saddened, appears, believe, brother, mention • DoAnim 28 |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Nealith.lua#L16) canine, holds, wages, earn, palm · hunt |
| event\_trade · 18 | A Canine #12977 + A Canine #12977 + A Canine #12977 + A Canine #12977 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Nealith.lua#L19) Fine, Use, Continue, General, tenacity, yourself, patrols, pleased, similar · variable • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward copper math.random(5) · silver math.random(15) · gold math.random(10) · Elven Trail Mix #13155 · exp 10000 |
| event\_trade · 27 | blood soaked note #18076 | [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Captain_Nealith.lua#L28) Dear, Marltek, Madness, Drolvarg, description, direction, brothers, reading, accept · request, hunt, gratitude · variable • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Glaive of Marltek #12978 · XP 25580 · coin 0c 0s 0g 14p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01016

**Despondo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua)

NPC candidates 84187

**Inputs** · Hail / wrong / rescue their souls / three bottles of entrapment / brain bite / where are their souls / ryla \| hampton \| mardon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L3) Despondo, Kunark, adventurer, although, troubled, tutorage, student · greeting • DoAnim 28 |
| event\_say · 5 | e.message:findi("wrong") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L6) \[rescue their souls\] · General, Veredeth, friends, fellow, needed, rescue, wizard · directions |
| event\_say · 7 | e.message:findi("rescue their souls") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L8) \[three bottles of entrapment / Brain Bite\] · Kunark, Brain, Bite, entrapment, bottles, remains, bottle, return · request, directions |
| event\_say · 9 | e.message:findi("three bottles of entrapment") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L10) Freeport, Vault, currency, bottles, peridot, prepare, afraid · request |
| event\_say · 11 | e.message:findi("brain bite") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L12) \[rescue their souls\] · Brain, Bite, Kunark, concussion, created, enraged, friends, former |
| event\_say · 13 | e.message:findi("where are their souls") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L14) Hampton, Ryla, Mardon, sourroundings, fortress, armored, oranges, visions |
| event\_say · 15 | e.message:findi("ryla") or e.message:findi("hampton") or e.message:findi("mardon") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L16) \[rescue their souls\] · Alas, Ryla, Hampton, Mardon, Kunark, friends, rescue, wizard, souls, lost |
| event\_trade · 23 | Onyx #10027 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L25) Hampton, bottle, called • QuestReward an Ornate Bottle #12962 · XP 0 · coin 7c 12s 3g 0p |
| event\_trade · 28 | Star Rose Quartz #10021 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L30) Identify, Ryla's, prison, comes • QuestReward an Ornate Bottle #12964 · XP 0 · coin 7c 12s 3g 0p |
| event\_trade · 33 | Peridot #10028 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L34) Mardon, identify, bottle • QuestReward an Ornate Bottle #12963 · XP 0 · coin 7c 12s 3g 0p |
| event\_trade · 38 | bottle of swirling smoke #12967 + bottle of swirling smoke #12966 + bottle of swirling smoke #12965 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Despondo.lua#L39) Rejoice, concussion, embraces, bottles, deserve, friends · gratitude · variable • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Scroll of Brain Bite #12968 · XP 100000 · coin 7c 12s 3g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01017

**Dionin Needlespin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Dionin_Needlespin.lua)

NPC candidates 84190

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Dionin_Needlespin.lua#L3) \[mend very large items\] · tailoring, supplies, limited, outpost, reserve · greeting • DoAnim 29 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01018

**Dom Pathfinder** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Dom_Pathfinder.lua)

NPC candidates 84198

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Dom_Pathfinder.lua#L3) Whoa, Hold, Gaze, Fier, Dal, Last, Buy, adventurer, containers, available, bargains, fier'dal · trade, question • DoAnim 49 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01019

**Drake Mountainstorm** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Drake_Mountainstorm.lua)

NPC candidates 84301

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Drake_Mountainstorm.lua#L4) Buy, Kunark, Bah, merchandise, flawless, floating, minerals, precious · greeting, trade, standing • DoAnim 48 |
| event\_trade · 11 | Fire Emerald #10033 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Drake_Mountainstorm.lua#L12) examines, remember, another, believe, doesn't • QuestReward A Special Fire Emerald #10013 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01020

**Dune** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Dune.lua)

NPC candidates 84270

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 1000 |
| event\_timer · 6 | e.timer == "follow" | follow follow\_target • stop\_timer "follow" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01021

**Foloal Stormforest** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Foloal_Stormforest.lua)

NPC candidates 84207

**Inputs** · are you one such as myself / answers / venril sathir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("are you one such as myself") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Foloal_Stormforest.lua#L4) befallen, whispers, answers, seeking, circle |
| event\_say · 5 | e.message:findi("answers") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Foloal_Stormforest.lua#L6) Iksar, Venril, Sathir, movements, whispers, blooded, tongues, lizard |
| event\_say · 7 | e.message:findi("venril sathir") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Foloal_Stormforest.lua#L8) There's, Venril, Innoruuk's, connections, whatever, whispers, between, conduit · request, directions |
| event\_trade · 14 | Softly Glowing Stone #20462 + Pulsing Green Stone #20461 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Foloal_Stormforest.lua#L15) Its, Blade, cautiously, eventually, scratching, carefully, lightning • QuestReward Warmly Glowing Stone #20468 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01022

**Frist Furtun** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frist_Furtun.lua)

NPC candidates 84177

**Inputs** · hail / new magiks / duplicate scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frist_Furtun.lua#L3) \[new magiks?\] · Clerics, Tunare, Outlands, Lately, adventurers, adventurer, searched, ventured, certain · greeting, conflict, question |
| event\_say · 4 | e.message:findi("new magiks") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frist_Furtun.lua#L5) \[have / duplicate scrolls\] · Outlands, interested, creatures, duplicate, knowledge, locations · request, directions |
| event\_say · 6 | e.message:findi("duplicate scroll") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frist_Furtun.lua#L7) Death, Pact, Upheaval, Yaulp, Reckoning, interested, possession, scrolls, reach, four · request, conflict |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frist_Furtun.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Unswerving Hammer #19210 \| Spell: Heroic Bond #19224 \| Spell: Sunskin #19420 \| Spell: Word of Vigor #19206 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01023

**Frode** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frode.lua)

NPC candidates 84029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2100000 |
| event\_timer · - | — | depop |

## T01024

**Frothy** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frothy.lua)

NPC candidates 84163

**Inputs** · what jungle city

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("what jungle city") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Frothy.lua#L3) adventurers, treasures, discover, claimed, friends |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01025

**Gearin Gaxx** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua)

NPC candidates 84191

**Inputs** · Hail / rare armor? / guard of ik / hate tail guard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua#L3) \[rare armor\] · Gaxx, Every, metalwork, purchase, general, provide, welcome · directions, greeting • DoAnim 29 |
| event\_say · 5 | e.message:findi("rare armor?") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua#L6) \[Guard of Ik / Hate Tail Guard\] · Kunark, Guard, Hate, Tail, experimenting, currently, materials, designs, shields |
| event\_say · 7 | e.message:findi("guard of ik") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua#L8) Guards, Another, unfortunate, overnight, stabilize, spectral, essence · request |
| event\_say · 9 | e.message:findi("hate tail guard") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua#L10) Hate, Tail, Guard, 100, carapaces, scorpions, flawless, scorpion, accept · trade |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua#L16) formula, shields, deal · question |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua#L17) 100, carapaces, anything, flawless, pieces, supply · trade |
| event\_trade · 20 | Trooper Shield #12883 + Trooper Shield #12883 + scribbled note #12971 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gearin_Gaxx.lua#L21) Guard, appears, formula, similar, copies, places · gratitude • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Guard of Ik #12972 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01026

**Gillia Brissok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gillia_Brissok.lua)

**Inputs** · hail / justice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gillia_Brissok.lua#L3) \[justice\] · creatures, clutches, justice, willing, friend · request, greeting, question |
| event\_say · 4 | e.message:findi("justice") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gillia_Brissok.lua#L5) Seek, Temple, Droga, Sashes, Cave, Lords, Earring, King, Dronan, powerful, rewarded, brought, goblins, justice · request, directions |
| event\_trade · 10 | ? #62093 + ? #62092 + ? #62092 + ? #62092 | QuestReward ? #62202 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01027

**Glinya Sweetpie** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Glinya_Sweetpie.lua)

NPC candidates 84199

**Inputs** · hail / treekill / burynai bundt cake

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Glinya_Sweetpie.lua#L3) Pleased, Ooops, Teehee, Treekill, Faydwer, braggart, soldiers, covered, forgive, reaches • DoAnim 54 |
| event\_say · 5 | e.message:findi("treekill") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Glinya_Sweetpie.lua#L6) Burynai, Bundt, Cake, treekill, finally, impress, always, trying • DoAnim 30 |
| event\_say · 8 | e.message:findi("burynai bundt cake") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Glinya_Sweetpie.lua#L9) Burynai, bundt, thing, cake · question • DoAnim 54 |

## T01028

**Gracie F-Liler** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gracie_F-Liler.lua)

NPC candidates 84175

**Inputs** · hail / new spell scrolls / fyrefly

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gracie_F-Liler.lua#L3) \[new spell scrolls\] · Keepers, Art, Maybe, adventurers, volunteered, successful, travelers, hardiest · directions |
| event\_say · 4 | e.message:findi("new spell scrolls") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gracie_F-Liler.lua#L5) Theft, Thought, Color, Slant, Cripple, Dementia, interested, occupation, possession, promising, strengths · request, directions, question |
| event\_say · 6 | e.message:findi("fyrefly") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gracie_F-Liler.lua#L7) injured, outpost, outside, though, blame · question |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Gracie_F-Liler.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Boon of the Clear Mind #19386 \| Spell: Clarity II #19379 \| Spell: Recant Magic #19381 \| Spell: Wake of Tranquility #19215 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01029

**Guard Andile** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Andile.lua)

NPC candidates 84152

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Andile.lua#L3) suppressing, mercenary, clearing, officers, goblins · greeting, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01030

**Guard Eldarn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Eldarn.lua)

NPC candidates 84136

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Eldarn.lua#L3) borderland, soldiers, prefer, tunnel, risk · greeting • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01031

**Guard Figwynn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Figwynn.lua)

NPC candidates 84135

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Figwynn.lua#L3) Halt, operational, pressures, longer, tunnel, given • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01032

**Guard Frandan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Frandan.lua)

NPC candidates 84141

**Inputs** · hail / odd item

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Frandan.lua#L3) \[odd items\] · Glad, Kunark, sometimes, against, outpost, giants, market · request, trade |
| event\_say · 4 | e.message:findi("odd item") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Frandan.lua#L5) Looked, recovered, toothpick, mountain, decayed, smelled · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01033

**Guard Grizma** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Grizma.lua)

NPC candidates 84150

**Inputs** · hail / tunnels beneath / madmen / trophy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Grizma.lua#L3) \[tunnels beneath\] · Bah, confined, powerful, beneath, tunnels, battle · request |
| event\_say · 4 | e.message:findi("tunnels beneath") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Grizma.lua#L5) \[madmen\] · Aye, Slime, Antonica, Hah, inhabits, location, remember, beneath, escapes · question |
| event\_say · 6 | e.message:findi("madmen") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Grizma.lua#L7) \[trophy\] · Madmen, carried, numbers, weapons, battle, fought |
| event\_say · 8 | e.message:findi("trophy") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Grizma.lua#L9) Hah, instructions, understand, dismissed, wielding, quickly |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01034

**Guard Ivak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Ivak.lua)

NPC candidates 84153

**Inputs** · Hail / great treasure?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Ivak.lua#L3) \[great treasure\] · Blast, Hundreds, treasure, goblins, stuck, post, slay · hunt |
| event\_say · 4 | e.message:findi("great treasure?") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Ivak.lua#L5) Kunark, broadsword, expedition, fighting, returned, ancient |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01035

**Guard Legolin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Legolin.lua)

NPC candidates 84151

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Legolin.lua#L3) Beware, Oftentimes, undermanned, attempt, goblins, pirates, lessen · warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01036

**Guard Lithomin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Lithomin.lua)

NPC candidates 84147

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Lithomin.lua#L3) Halt, General, Veredeth's, construction, adventurers, currently, important, business • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01037

**Guard Meyana** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Meyana.lua)

NPC candidates 84146

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Meyana.lua#L3) Halt, Enter, General, business, aides • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01038

**Guard Opano** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Opano.lua)

NPC candidates 84144

**Inputs** · hail / tomb / great deceit

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Opano.lua#L3) \[tomb\] · Another, Kunark, adventurer, mistaken, becomes, fortune, missing · directions, conflict, question |
| event\_say · 4 | e.message:findi("tomb") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Opano.lua#L5) \[great evil / great deceit\] · Kunark, Fier, Dal, contemplate, fier'dal, relative, trackers, raiding · directions |
| event\_say · 6 | e.message:findi("great deceit") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Opano.lua#L7) Within, Every, ourselves, fearing, passage, pitfall, trapped · directions, conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01039

**Guard Tobiah** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Tobiah.lua)

NPC candidates 84154

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Tobiah.lua#L3) outpost, venture, cries, hear, urge · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01040

**Guard Vitar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Vitar.lua)

NPC candidates 84155

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Vitar.lua#L3) Can't, conversation, waves, duty · standing, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01041

**Guard Winis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Winis.lua)

NPC candidates 84145

**Inputs** · hail / strange weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Winis.lua#L3) \[strange weapons\] · Head, adventurers, adventurer, decreasing, mosquitoes, population · directions, greeting |
| event\_say · 4 | e.message:findi("strange weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Guard_Winis.lua#L5) Alas, expeditions, personally, warhammer, crawling, ancient · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01004

**Hero Goxnok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Hero_Goxnok.lua)

NPC candidates 84401

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Hero_Goxnok.lua#L4) obligations, confusion, destinies, outweighs, patriotic · request, standing, conflict, question · variable |
| event\_combat · 9 | e.joined == true | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Hero_Goxnok.lua#L10) Die, Greenmist, power · conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01042

**Hero Goxnok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hero_Goxnok.lua)

NPC candidates 84319

**Inputs** · charasis tome

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("charasis tome") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hero_Goxnok.lua#L4) Charasis, Tome, Lord, Qyzar, obviously, crusader, another, awarded, deliver · request • [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hero_Goxnok.lua#L7) separated, humanoid, meeting, traitor, beyond · directions • move\_to -1856, 589, 146, 36, true • SetAppearance 1 • set\_timer "Talk1", 180000 |
| event\_signal · 13 | e.signal == 1 | spawn2 #Hero\_Goxnok · 84401, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_timer · 20 | e.timer == "Talk1" | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hero_Goxnok.lua#L21) Near, abruptly, shudders, ancient, meeting, thought • stop\_timer "Talk1" • set\_timer "Talk2", 30000 |
| event\_timer · 25 | e.timer == "Talk2" | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hero_Goxnok.lua#L26) continuing, continue, follow, looks, sizes • stop\_timer "Talk2" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01043

**Hiptal Frizzleboth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hiptal_Frizzleboth.lua)

NPC candidates 84174

**Inputs** · Hail / interesting scrolls / help locate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hiptal_Frizzleboth.lua#L3) \[interesting scrolls\] · Bah, Reports, Outlands, adventurers, interesting, collecting, messenger, searching |
| event\_say · 4 | e.message:findi("interesting scrolls") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hiptal_Frizzleboth.lua#L5) \[help locate\] · Possibly, Collective, Library, Mechanimagica, Bah, definitely, dangerous, messenger, finding, missing · question |
| event\_say · 6 | e.message:findi("help locate") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hiptal_Frizzleboth.lua#L7) Gift, Xev, Bristlebane's, Bundle, Quiver, Marr, Scars, Sigil, surrounding, important, looking, precise, realize · request, directions, question |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hiptal_Frizzleboth.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Boon of Immolation #19368 \| Spell: Scintillation #19346 \| Spell: Vocarate: Fire #19355 \| Spell: Vocarate: Air #19357 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01044

**Kaydin Gaxx** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Kaydin_Gaxx.lua)

NPC candidates 84197

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Kaydin_Gaxx.lua#L3) Wise, Kunark, civilization, territories, protection, dangerous, looking · greeting, question • DoAnim 48 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01005

**Kwinn the Outlander** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Kwinn_the_Outlander.lua)

NPC candidates 84003

**Inputs** · hail / odd trinkets / iron tail / trade for the mechanical thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Kwinn_the_Outlander.lua#L3) \[odd trinkets\] · Kwinn's, Hunting, Seen, Heck, adventurer, continent, trinkets, actions, critter · greeting |
| event\_say · 4 | e.message:findi("odd trinkets") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Kwinn_the_Outlander.lua#L5) \[iron tail\] · Blast, Most, thingamajigs, tinkerer, strange, vendors, crazy · trade |
| event\_say · 6 | e.message:findi("iron tail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Kwinn_the_Outlander.lua#L7) \[trade for the mechanical thing\] · Found, Timorous, Deep, Looks, Probably, mechanical, barnacles, lizardman, covered, looking · question |
| event\_say · 8 | e.message:findi("trade for the mechanical thing") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Kwinn_the_Outlander.lua#L9) Thought, Inside, interested, sabertooth, following, choppers, combine · request • SummonCursorItem Empty Pack from Kwinn #17038 |
| event\_trade · 16 | Full Kwinn Pack #12828 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Kwinn_the_Outlander.lua#L17) Kackling, Quellious, fortune, market, black, deal, tail · request • QuestReward A Mechanical Iksar Tail #12822 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01045

**Lenka Stoutheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lenka_Stoutheart.lua)

NPC candidates 84130

**Inputs** · hail / interesting / cabby pale ale / lizardtown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lenka_Stoutheart.lua#L3) Bronto, hero, sips • DoAnim 39 • signal Bronto\_Thudfoot · 84129, 1 |
| event\_say · 6 | e.message:findi("interesting") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lenka_Stoutheart.lua#L7) Lenka, scimitar, slaying, weapons, dragon, jagged • signal Bronto\_Thudfoot · 84129, 2 • DoAnim 57 |
| event\_say · 10 | e.message:findi("cabby pale ale") | signal Bronto\_Thudfoot · 84129, 3 • set\_timer "hobble", math.random(900000,1800000) |
| event\_say · 13 | e.message:findi("lizardtown") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lenka_Stoutheart.lua#L14) Firiona, Vie, Iksar, Kunark, neighborhood, somewhere, trackers, reports, force |
| event\_timer · 19 | e.timer == "hobble" | unique\_spawn #Sir\_Hobble · 84005, 22, 0, -3148, -1305, 256, 0 • stop\_timer "hobble" |
| event\_signal · 26 | e.signal == 1 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lenka_Stoutheart.lua#L27) \[want to see something interesting\] · Heh, Although, interesting, kidding, heroes, making, kinda · question |
| event\_signal · 28 | e.signal == 2 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lenka_Stoutheart.lua#L29) Lizardtown, Neriak, Hmmm, places, stuff, hear, sell · trade, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01046

**Lieutenant Darakor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lieutenant_Darakor.lua)

NPC candidates 84158

**Inputs** · hail / drolvarg / general veredeth / bloody kithicor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lieutenant_Darakor.lua#L3) \[drolvargs\] · Firiona, Vie, adventuring, information, adventurer, everything, drolvargs · directions, warning, greeting |
| event\_say · 4 | e.message:findi("drolvarg") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lieutenant_Darakor.lua#L5) \[General Veredeth\] · Drolvarg, General, Veredeth, bloodthirsty, werewolves, reputedly, cautious, powerful · hunt, standing |
| event\_say · 6 | e.message:findi("general veredeth") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lieutenant_Darakor.lua#L7) \[Bloody Kithicor\] · General, Galeth, Veredeth, Bloody, Kithicor, colonization, assessing, currently, hostility, legendary |
| event\_say · 8 | e.message:findi("bloody kithicor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lieutenant_Darakor.lua#L9) Surely, Bloody, Kithicor, Highkeep, Antonica, Legend, Innoruuk, Lanys, Vyl, Firiona, Vie, Forest, Tunare, battlefield |

## T01047

**Luminare Pasinia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Luminare_Pasinia.lua)

NPC candidates 84188

**Inputs** · hail / assist / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Luminare_Pasinia.lua#L3) \[assist the great Luminare\] · Luminare, Firiona, King, Thex, artifacts, enchanter, highness, research, welcome · greeting • DoAnim 43 |
| event\_say · 5 | e.message:findi("assist") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Luminare_Pasinia.lua#L6) \[collect\] · Alas, components, everywhere, collect, gladly, indeed · request, gratitude • DoAnim 42 |
| event\_say · 8 | e.message:findi("collect") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Luminare_Pasinia.lua#L9) Nok, Shaman, Powder, Heart, Ice, Ton, Warrior, Totem, Sabertooth, Tiger, Mane, enchanter, knowledge, recently · request • DoAnim 64 |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Luminare_Pasinia.lua#L16) Nok, Ton, Incomplete, sabertooth, enchanter, remember, warrior, powder · request, gratitude, question |
| event\_trade · 19 | Nok Shaman Powder #12948 + Heart of Ice #12834 + Ton Warrior Totem #12743 + Sabertooth Tiger Mane #12824 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Luminare_Pasinia.lua#L20) Luminare, Firiona, Vie, intelligence, discovered, translated, removes, places • Faction Inhabitants of Firiona Vie #248 3 • Faction Emerald Warriors #326 2 • Faction Storm Guard #312 2 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Vision of Sebilite #12949 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01048

**Maidens Voyage** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Maidens_Voyage.lua)

NPC candidates 838

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 19 · 16 | e.wp == 18 | MovePC 96, -2098, -2260, 57, 17 |

## T01049

**Marlyn McMerin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Marlyn_McMerin.lua)

NPC candidates 84192

**Inputs** · hail / rare alchemy components \| four rare components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Marlyn_McMerin.lua#L3) \[rare alchemy components\] · Searching, Kunark, adventurer, components, necessary, alchemy, dangers · greeting, question • DoAnim 69 |
| event\_say · 5 | e.message:findi("rare alchemy components") or e.message:findi("four rare components") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Marlyn_McMerin.lua#L6) Ghiosk, Yun, Most, Bath, Obulus, components, diamonds, crushed, touched, powder • DoAnim 27 |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Marlyn_McMerin.lua#L13) Bath, Obulus, Ghiosk, Yun, requested, diamonds, crushed, touched, powder |
| event\_trade · 15 | Strange Ochre Clay #12942 + Crushed Diamonds #12945 + Yun Shaman Powder #12944 + Greyish Bone Chips #12943 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Marlyn_McMerin.lua#L16) What's, You've, certainly, collected, properly, amazing, earned · gratitude, question • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Spell: Cannibalize II #12941 · XP 45000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01050

**Mister Fizzle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Mister_Fizzle.lua)

NPC candidates 84032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Mister_Fizzle.lua#L3) Yeah · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01051

**Nadia Starfeast** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua)

NPC candidates 84116

**Inputs** · hail / sack / gems / diamond / sapphire / ruby / emerald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L4) acquaintance, charmed, pleased, quite, dear · greeting |
| event\_say · 5 | e.message:findi("sack") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L6) Jeb, provide, spoken, item, show |
| event\_say · 7 | e.message:findi("gems") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L8) creatures, prepared, sapphire, diamond, emerald |
| event\_say · 9 | e.message:findi("diamond") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L10) Its, particular, prepared, another, attempt, diamond • SummonCursorItem Dull Diamond #10631 |
| event\_say · 12 | e.message:findi("sapphire") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L13) Golden, Faerie, prepared, referred, sapphire · request • SummonCursorItem Dull Sapphire #10632 |
| event\_say · 15 | e.message:findi("ruby") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L16) Blood, Tis, Jaxion, suffocate, travel, given, night, city · directions, conflict • SummonCursorItem Dull Ruby #10633 |
| event\_say · 18 | e.message:findi("emerald") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L19) Eeekk, creepers, critters, scorpion, emerald, thought · request • SummonCursorItem Dull Emerald #10634 |
| event\_trade · 26 | Jeb's Seal #10604 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L27) Alone, Combined, creatures, encrusted, powerful, together, contain • QuestReward An Enchanters Sack #17861 + Jeb's Seal #10604 |
| event\_trade · 29 | A Sack For Nadia #10637 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Nadia_Starfeast.lua#L30) Lovely, charmer, indeed, master, draws, quite · directions • Faction Truespirit #404 100 • QuestReward 3rd Piece of Staff #10612 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01052

**Noilgin Mindtune** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Noilgin_Mindtune.lua)

NPC candidates 84162

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Noilgin_Mindtune.lua#L4) enjoying, outpost, visit, hope · directions, greeting · variable |
| event\_trade · 10 | Bound Research Notes #6067 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Noilgin_Mindtune.lua#L11) Can't, You'll, Lanivon, Baxer, Toxxulia, Forest, delivering, moment's, packaged, vacation, yourself · request, directions, question • QuestReward Packaged Research Notes #6069 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01072

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/player.lua)

See the source for control flow or shared behavior.

## T01053

**Quegmor O-Cranic** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Quegmor_O-Cranic.lua)

NPC candidates 84202

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Quegmor_O-Cranic.lua#L3) behavioral, antonican, different, expanded, mastered · greeting • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01054

**Quizan Gaxx** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Quizan_Gaxx.lua)

NPC candidates 84196

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Quizan_Gaxx.lua#L3) You'll, Kunark, Maybe, Bah, adventurers, attempting, brandishes, everything, dungeons · directions • DoAnim 30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01006

**Realla Segoan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua)

NPC candidates 84161

**Inputs** · hail / official tasks / al'kabor / reports / troublemaking gnome / missing research notes / help collect the research notes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua#L3) \[official tasks\] · Realla, Segoan, Erudin, chatting, official, perform, spend, tasks · greeting · variable |
| event\_say · 4 | e.message:findi("official tasks") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua#L5) \[Al'Kabor\] · High, Council, Erudin, Kabor, disappearance, information, continent, al'kabor, sent · directions |
| event\_say · 6 | e.message:findi("al'kabor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua#L7) \[reports / troublemaking gnome\] · Kabor, Norrath, Erudin's, High, Council, disappearance, troublemaking, information, interested, collected |
| event\_say · 8 | e.message:findi("reports") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua#L9) \[missing research notes\] · Adventurers, Kabor's, disappearance, al'kabor's, continent, regarding, sightings |
| event\_say · 10 | e.message:findi("troublemaking gnome") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua#L11) Ognit, Eznertob, Kabor, Erudin, Erudites, Hole, Underfoot, disappearance, disappeared, responsible, attempted, releasing |
| event\_say · 12 | e.message:findi("missing research notes") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua#L13) \[help collect the research notes\] · High, Council, Kabor's, However, disappearance, al'kabor's, determine, misplaced, research · request, directions |
| event\_say · 14 | e.message:findi("help collect the research notes") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Realla_Segoan.lua#L15) Excellent, Research, Binder, Noilgin, Mindtune, Erudin, Most, forewarned, possession, dangerous, deliver, outpost · request, directions • SummonCursorItem Research Binder #17088 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01055

**Samitha Lightheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samitha_Lightheart.lua)

NPC candidates 84176

**Inputs** · Hail / wonderful powers / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samitha_Lightheart.lua#L3) \[wonderful powers\] · Jaggedpine, Treefolk, There's, adventuring, inhabitants, preserving, wonderful, traveled · warning |
| event\_say · 4 | e.message:findi("wonderful powers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samitha_Lightheart.lua#L5) \[help\] · collection, residents, complete, gathered, outlying |
| event\_say · 6 | e.message:findi("help") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samitha_Lightheart.lua#L7) Circle, Winter, Summer, Spirit, Scale, Form, Howler, possession, looking, scrolls, locate, four · request |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samitha_Lightheart.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Call of Karana #19235 \| Spell: Upheaval #19233 \| Spell: Egress #19236 \| Spell: Glamour of Tunare #19240 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01056

**Samson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samson.lua)

NPC candidates 84200

**Inputs** · hail / jungle city

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samson.lua#L3) \[jungle city\] · Old, Gertie, Timorous, Deep, Afraid, yourself, allowed, looking, special, barrel · question • DoAnim 59 |
| event\_say · 5 | e.message:findi("jungle city") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Samson.lua#L6) adventurers, treasures, discover, claimed, friends • DoAnim 48 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01057

**Scout Bladethorn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Bladethorn.lua)

NPC candidates 84133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Bladethorn.lua#L3) invaders, manages, outpost, goblin, patrol · greeting • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01058

**Scout Bowfist** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Bowfist.lua)

NPC candidates 84131

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Bowfist.lua#L12) Halt, Union, Vie, Citizens, adventurers, primarily, entrance, forces, tunnel |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01059

**Scout Tallstump** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Tallstump.lua)

NPC candidates 84132

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Tallstump.lua#L3) Firiona, Vie, expedition, exploring, equipped, heading, joining · directions, greeting • DoAnim 67 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01060

**Scout Treekill** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Treekill.lua)

NPC candidates 84134

**Inputs** · hail / helm / chewing / burynai bundt cake

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Treekill.lua#L3) Sorry, Hehe, chewing, shells, chest, spits, belt • DoAnim 12 |
| event\_say · 5 | e.message:findi("helm") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Treekill.lua#L6) Bet, Teir, Dal, Said, Sebilis, That's, Hehehe, teir'dal, juggles, playing, bard's, busted • DoAnim 51 |
| event\_say · 8 | e.message:findi("chewing") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Treekill.lua#L9) Can't, Heh, They're, Trackers, Field, Bone, flarefire, lizard, chest, seeds, thing · directions, question • DoAnim 54 |
| event\_say · 11 | e.message:findi("burynai bundt cake") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Scout_Treekill.lua#L12) Burynai, Bunt, Cake, Glinya, excited, finally, located, bard's, goblin · request, directions, question • DoAnim 13 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01061

**Sergeant Daelione** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Sergeant_Daelione.lua)

NPC candidates 84008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 16 | [L3 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Sergeant_Daelione.lua#L3) Onward, march |
| event\_death\_complete · - | — | unique\_spawn Vekis · 84017, 0, 0, 2490, -518, -24, 135 |

## T01062

**Shrub Marwood** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua)

NPC candidates 84193

**Inputs** · hail / druid looking for work / fertile crop

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua#L4) \[druid looking for work\] · Aachoo, Unless, brushes, looking, pollen, druid, tunic · greeting • DoAnim 55 |
| event\_say · 6 | e.message:findi("druid looking for work") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua#L7) Kromdul, Kromdek, adventurer, shillelagh, mantrap, forest, stumps · request, directions • DoAnim 48 |
| event\_say · 9 | e.message:findi("fertile crop") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua#L10) Looking, Lucky, Sarnak, Tsu, strathebone, nightdust, farsight, crystal, doesn't · request, trade, question • DoAnim 60 |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua#L17) Trying, Kromdek, Kromdul, mantrap, stumps, wanted, fast, pull · question |
| event\_trade · - | — | [L18 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua#L18) \[Fertile Crop\] · Fertile, Crop, complete, insist, druid, small, spell |
| event\_trade · 20 | Mantrap Root #12960 + A Tump Stump #12955 + A Tump Stump #12958 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua#L21) \[Fertile Crop\] · Fertile, Crop, Hope, shillelagh, enchanted, charges, cleaned, mantrap • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Dark Oak Shillelagh #12953 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | A Farsight Crystal #11579 + Pouch of Dust #12753 + Strathbone Silk #12957 + Shaman Powder #12959 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Shrub_Marwood.lua#L30) Maybe, Torsis, Careful, permanently, copied, drying, spell, trade · directions, warning, trade • Faction Inhabitants of Firiona Vie #248 5 • Faction Emerald Warriors #326 3 • Faction Storm Guard #312 3 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Fertile Crop #12954 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01007

**Sir Hobble** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Sir_Hobble.lua)

NPC candidates 84005

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Sir_Hobble.lua#L3) Squire, Fuzzmin, Kunark, cracked, monocle, squinty, talking, wonders · directions • unique\_spawn Squire\_Fuzzmin · 84007, 23, 0, 2884, -3028, -77, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | depop 84007 |

## T01063

**Soulbinder Tardon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Soulbinder_Tardon.lua)

NPC candidates 84206

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Soulbinder_Tardon.lua#L4) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 5 | e.message:findi("bind my soul") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Soulbinder_Tardon.lua#L6) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01064

**Squire Fuzzmin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua)

NPC candidates 84007

**Inputs** · hail / quest / three special dragon / find the dragon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 9 | follow follow\_hobble |
| event\_say · 16 | e.message:findi("hail") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua#L17) awakens, shuteye, quick • [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua#L18) \[quest\] · Yawn, Don't, Sir, Hobble, equipment, carry, leave, quest, rusty · greeting, trade, standing |
| event\_say · 19 | e.message:findi("quest") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua#L20) \[three special dragons\] · Sir, Hobble, searching, dragons, special, squire, thinks |
| event\_say · 21 | e.message:findi("three special dragon") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua#L22) \[find the dragons\] · Apparently, Azdalin, Gylton, Xyfl, supposedly, dragons, scales, holds, named · directions |
| event\_say · 23 | e.message:findi("find the dragon") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua#L24) Sir, Hobble, difference, accursed, knight's, victims, warrior · request |
| event\_trade · - | — | [L30 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua#L30) Azdalin, Gylton, Xyfyl, dragon, scales, three |
| event\_trade · 32 | Dragon Scales #12950 + Dragon Scales #12951 + Dragon Scales #12952 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Squire_Fuzzmin.lua#L34) Woohoo, Freeport, Wurmslayer, already, polearm, tumbles, weapons, friend • DoAnim 20 • Faction Inhabitants of Firiona Vie #248 10 • Faction Emerald Warriors #326 7 • Faction Storm Guard #312 7 • Faction Legion of Cabilis #441 -1 • Faction Pirates of Gunthak #313 -1 • QuestReward Wurmslayer #5057 · XP 700000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01065

**Tiblner Milnik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tiblner_Milnik.lua)

NPC candidates 84160

**Inputs** · hail / element of earth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tiblner_Milnik.lua#L3) Huh, Earth, Master, Though, Norrath, Element, Water, Air, Fire, Magi'kot, conversation, interested, contained, obtaining · request, question |
| event\_say · 5 | e.message:findi("element of earth") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tiblner_Milnik.lua#L6) Combining, Element, Earth, Obtain, Staff, Elemental, Mastery, Prince, Hate, Dirt, Underfoot, Slix, Broom, Trilon · request |
| event\_trade · 12 | Staff of Elemental Mastery: Earth #11567 + Dirt of Underfoot #28042 + Broom of Trilon #6360 + Shovel of Ponz #6361 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tiblner_Milnik.lua#L13) Element, frantic, journey, nervous, leave, makes · request, directions, standing • QuestReward Element of Earth #28032 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01066

**Tracker Azeal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tracker_Azeal.lua)

NPC candidates 84001

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tracker_Azeal.lua#L6) awkward, quickly, bathed, finger, hasn't · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01067

**Tracker Azeal** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tracker_Azeal_.lua)

NPC candidates 84028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7>8 | NPC.X == -1548 and NPC.Y == -2559 → A Coin #12691 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tracker_Azeal_.lua#L9) \[news of the Charasis tome\] · Aha, Charasis, disguise, smelled, thought, begins, face • spawn2 Hero\_Goxnok · 84319, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_drachnid\_spy · 84311, 0, 0, -1822, 617, 142.5, 103 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 20 | e.wp == 7 | DoAnim 36 |

## T01068

**Vekis** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Vekis.lua)

NPC candidates 84017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_trade · 8 | Daelione's Implant #14815 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Vekis.lua#L9) Streaven, Frode, Grik, 3, reference, believe, waiting, bridge, return · request • unique\_spawn Commander\_Streaven · 84026, 26, 0, 2945, -3812, -49, 0 • unique\_spawn Frode · 84029, 0, 0, 2140, -2589, -78, 108 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T01069

**Wella Fargin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wella_Fargin.lua)

NPC candidates 84127

**Inputs** · hail / marry / overheard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wella_Fargin.lua#L3) Next, Humm, Felwithe, transaction, alongside, beautiful, servitude, marriage · request, question |
| event\_say · 4 | e.message:findi("marry") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wella_Fargin.lua#L5) \[overheard\] · adventurer, frequently, overheard, absence, blushes · gratitude, warning, standing |
| event\_say · 6 | e.message:findi("overheard") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wella_Fargin.lua#L7) powerful, released, spectral, treasure, emperor |

## T01070

**Wellford Fargin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wellford_Fargin.lua)

NPC candidates 84128

**Inputs** · hail / hobby / collect rare coins

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wellford_Fargin.lua#L3) \[hobby\] · Most, adventurers, greeted, someone, begins, polite · greeting |
| event\_say · 4 | e.message:findi("hobby") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wellford_Fargin.lua#L5) \[collect rare coins\] · Firiona, Vie, collect, always, coins, bank, came · request |
| event\_say · 6 | e.message:findi("collect rare coins") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wellford_Fargin.lua#L7) Star, Odus, replacing, composer, collect, stepped, prized · request, gratitude, standing |
| event\_trade · 15 | Star of Odus #10059 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wellford_Fargin.lua#L16) Odus, collect, replace, coins, gone, rare · request, gratitude • QuestReward Tin Box #17045 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 20 | A Tin Box #12829 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Wellford_Fargin.lua#L21) Wow, thought, entire, life · request, gratitude • QuestReward Nostrolo Tambourine #12940 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


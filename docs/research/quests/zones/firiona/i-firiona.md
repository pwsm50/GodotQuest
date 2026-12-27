# Firiona Vie · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[#](#i01857) · [a drachnid spy](#i01904) · [a drolvarg scavenger](#i01856) · [Alex McDarnin](#i01858) · [Allaria Sneakyfeet](#i01859) · [Assistant Buford](#i01860) · [Barnal Flamehand](#i01861) · [Brisha Fyrestone](#i01862) · [Bronto Thudfoot](#i01863) · [Captain Keatar](#i01864) · [Captain Nealith](#i01865) · [Despondo](#i01866) · [Dom Pathfinder](#i01867) · [Drake Mountainstorm](#i01868) · [Dune](#i01869) · [Foloal Stormforest](#i01870) · [Frist Furtun](#i01871) · [Frothy](#i01872) · [Gearin Gaxx](#i01873) · [Gillia Brissok](#i01874) · [Gracie F-Liler](#i01875) · [Guard Frandan](#i01876) · [Guard Ivak](#i01877) · [Guard Tobiah](#i01878) · [Hero Goxnok](#i01852) · [Hero Goxnok](#i01879) · [Hiptal Frizzleboth](#i01880) · [Kwinn the Outlander](#i01853) · [Lenka Stoutheart](#i01881) · [Luminare Pasinia](#i01882) · [Marlyn McMerin](#i01883) · [Nadia Starfeast](#i01884) · [Noilgin Mindtune](#i01885) · [Quegmor O-Cranic](#i01886) · [Realla Segoan](#i01854) · [Rinnala Sweetsong](#i01887) · [Samitha Lightheart](#i01888) · [Samson](#i01889) · [Scout Bladethorn](#i01890) · [Scout Bowfist](#i01891) · [Sergeant Daelione](#i01892) · [Shrub Marwood](#i01893) · [Sir Hobble](#i01894) · [Soulbinder Tardon](#i01895) · [Squire Fuzzmin](#i01896) · [Tiblner Milnik](#i01897) · [Tracker Azeal](#i01898) · [Tracker Azeal](#i01899) · [Translocator Drabilt](#i01855) · [Vekis](#i01900) · [Vorla Diensk](#i01901) · [Wekland Greenfoot](#i01902) · [Wellford Fargin](#i01903)

## I01857

**#** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/84400.lua)

NPC candidates 84400

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 25, x + 25, y - 25, y + 25 |

## I01904

**a drachnid spy** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/a_drachnid_spy.lua)

NPC candidates 84311

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/a_drachnid_spy.lua#L6) Hairs, creature, spider's, chatter, horrid, thorax · greeting • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/a_drachnid_spy.lua#L8) blood-drained, corpse, snack, tome · conflict • attack player.Name |
| event\_death\_complete · - | — | signal Hero\_Goxnok · 84319, 0 |

## I01856

**a drolvarg scavenger** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523a_drolvarg_scavenger.lua)

NPC candidates 84017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523a_drolvarg_scavenger.lua#L5) tattered, appears, ground, tucked, armor |

## I01858

**Alex McDarnin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Alex_McDarnin.lua)

NPC candidates 84173

**Inputs** · hail / new writings / i want to help \| you want to help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Alex_McDarnin.lua#L7) \[new writings\] · North, Tomorrow, Tribunal, writings, travels, chance, search, best · request, directions, greeting, question |
| event\_say · 8 | e.message:findi("new writings") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Alex_McDarnin.lua#L9) \[you want to help\] · Tribunal, teachings, valuable, writings, ancient, outpost · request |
| event\_say · 10 | e.message:findi("i want to help") or e.message:findi("you want to help") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Alex_McDarnin.lua#L11) Talisman, Jasinth, Spirit, Scale, Cripple, Cannibalize, traveling, together, writings, looking, travels · request |
| event\_trade · 17 | Spell: Cripple #19269 or Spell: Spirit of Scale #19238 or Spell: Talisman of Jasinth #19264 or Spell: Cannibalize III #19272 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Alex_McDarnin.lua#L18) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Talisman of Shadoo #19267 \| Spell: Shroud of the Spirits #19271 \| Spell: Torrent of Poison #19274 \| Spell: Insidious Decay #19266 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01859

**Allaria Sneakyfeet** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Allaria_Sneakyfeet.lua)

NPC candidates 84209

**Inputs** · hail / plans for the whistler / i am worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Allaria_Sneakyfeet.lua#L10) Whistler, brings, search, sneaky, plans, folk · greeting, question · variable |
| event\_say · 11 | e.message:findi("plans for the whistler") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Allaria_Sneakyfeet.lua#L12) Three, Rivervale's, Rozzut's, Neezee, Goblins, Allaria, Rozzut, Chief, Zambooz's, effectively, bloodshed, knowledge, assassin, positive · request, standing, question |
| event\_say · 13 | e.message:findi("i am worthy") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Allaria_Sneakyfeet.lua#L14) Legend, Allaria, voluntarily, whistling, blowing, effort, friend • SummonItem Rozzuts plans #18347 |

## I01860

**Assistant Buford** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Assistant_Buford.lua)

NPC candidates 84201

**Inputs** · hail / hobby / collect rare coins

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Assistant_Buford.lua#L7) \[hobby\] · Fargins, Fargin, doesn't, helping, lately, hobby, since · greeting |
| event\_say · 8 | e.message:findi("hobby") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Assistant_Buford.lua#L9) \[collect rare coins\] · Fargin, Firiona, Vie, collect, working, always, coins, since · request |
| event\_say · 10 | e.message:findi("collect rare coins") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Assistant_Buford.lua#L11) Fargin's, Star, Odus, replacing, approval, composer, collect, stepped · request, gratitude, standing |
| event\_trade · 17 | Star of Odus #10059 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Assistant_Buford.lua#L18) Odus, collect, replace, coins, gone, rare · request, gratitude • SummonItem Tin Box #17045 |
| event\_trade · 20 | Tin Box #12829 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Assistant_Buford.lua#L21) accidently, collection, complete, composer, almost • SummonItem Nostrolo Tambourine #12940 • Faction Firiona Vie #1022 10 • Faction Emerald Warriors #326 10 • Faction Storm Guard #312 10 • Faction Legion of Cabilis #441 -10 • Faction Pirates of Gunthak #313 -10 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01861

**Barnal Flamehand** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Barnal_Flamehand.lua)

NPC candidates 84172

**Inputs** · hail / aid you in your duty \| aid me in my duty / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Barnal_Flamehand.lua#L7) \[aid me in my duty\] · Fortune, Adventure, High, Council, Erudin, adventurer, services, yourself, acquire, scrolls · directions, question · variable |
| event\_say · 8 | e.message:findi("aid you in your duty") or e.message:findi("aid me in my duty") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Barnal_Flamehand.lua#L9) \[reward\] · Venture, Within, Atol's, Spectral, Shackles, Tears, Druzzil, Inferno, Kabor, Pillar, Frost, High, Council, Fear · request, gratitude |
| event\_say · 10 | e.message:findi("reward") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Barnal_Flamehand.lua#L11) Fare, empty-handed, already, located, scrolls, return · request |
| event\_trade · 17 | Spell: Atol\`s Spectral Shackles #19315 or Spell: Inferno of Al\`Kabor #19322 or Spell: Pillar of Frost #19318 or Spell: Tears of Druzzil #19319 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Barnal_Flamehand.lua#L18) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Tears of Solusek #19329 \| Spell: Abscond #19320 \| Spell: Thunderbolt #19324 \| Spell: Tishan\`s Discord #19317 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01862

**Brisha Fyrestone** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Brisha_Fyrestone.lua)

NPC candidates 84165

**Inputs** · special fire emerald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("special fire emerald") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Brisha_Fyrestone.lua#L6) Even, Simply, Drake, difference, between, emerald, request, special · request, question |

## I01863

**Bronto Thudfoot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Bronto_Thudfoot.lua)

NPC candidates 84129

**Inputs** · Hail / pale ale / lizardtown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Bronto_Thudfoot.lua#L6) What's, Shouldn't, dangerous, having, bread, cakes, place · question |
| event\_say · 7 | e.message:findi("pale ale") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Bronto_Thudfoot.lua#L8) bottle, holds • [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Bronto_Thudfoot.lua#L9) \[lizardtown\] · Cabby, Pale, Ale, Cabilis, Said, lizardtown, bought, dwarf, call, dark |
| event\_say · 10 | e.message:findi("lizardtown") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Bronto_Thudfoot.lua#L11) Iksar, thought, whole, gone, last, town |

## I01864

**Captain Keatar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Keatar.lua)

NPC candidates 84156

**Inputs** · hail / goblin raiders / goblin battlemasters

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| firiona\_vie\_factions · - | — | Faction Inhabitants of Firiona Vie #248 1 |
| firiona\_vie\_factions · - | — | Faction Emerald Warriors #326 1 |
| firiona\_vie\_factions · - | — | Faction Storm Guard #312 1 |
| firiona\_vie\_factions · - | — | Faction Legion of Cabilis #441 -1 |
| firiona\_vie\_factions · - | — | Faction Pirates of Gunthak #313 -1 |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Keatar.lua#L16) \[goblin raiders\] · Beware, Firiona, Vie, continue, assault, outpost, outside, raiders · warning, greeting |
| event\_say · 17 | e.message:findi("goblin raiders") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Keatar.lua#L18) nuisance, presence, trackers, implore, outpost · request |
| event\_say · 19 | e.message:findi("goblin battlemasters") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Keatar.lua#L20) Felwithe, battlemasters, against, attacks, bracers, crafted · request, gratitude |
| event\_trade · 26 | Red Headband #12922 + Red Headband #12922 + Red Headband #12922 + Red Headband #12922 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Keatar.lua#L27) Goblin, Battlemasters, resources, outpost, plains, reward, serve · hunt, gratitude • SummonItem Wooden Shield #9006 • GiveCash 0, 0, 8, 0 • firiona\_vie\_factions firiona\_vie\_factions e • AddEXP 100 |
| event\_trade · 33 | Goblin Bracer #12923 + Goblin Bracer #12923 + Goblin Bracer #12923 + Goblin Bracer #12923 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Keatar.lua#L34) Felwithe, crafted, outpost, rangers, swiftly, accept • SummonItem variable faydark\_ringmail\_rewards\[math.random(#faydark\_ringmail\_rewards)\] • firiona\_vie\_factions firiona\_vie\_factions e • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01865

**Captain Nealith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua)

NPC candidates 84157

**Inputs** · hail / join the defense / sibling

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L7) \[join the defense of the outpost\] · Stand, Norrath, Thex, Already, Kunark, adventurers, mercenaries, adventurer, warriors, defense · greeting |
| event\_say · 8 | e.message:findi("join the defense") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L9) Join, Reports, Abandon, Already, population, sibling's, drolvarg, indicate, greater · request, hunt, trade |
| event\_say · 10 | e.message:findi("sibling") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L11) Marltek, Drolvarg, saddened, appears, believe, brother, mention |
| event\_trade · 17 | Canine #12977 + Canine #12977 + Canine #12977 + Canine #12977 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L18) similar, tosses, large, teeth, cask • [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L19) Fine, Use, Continue, General, tenacity, yourself, patrols, pleased, better · variable • SummonItem Elven Trail Mix #13155 · 7 • AddEXP 10000 • GiveCash 13, eq.ChooseRandom(6, 7, 8, 9), eq.ChooseRandom(2, 3, 4, 5, 6, 7, 8, 9), 0 • Faction Inhabitants of Firiona Vie #248 1 • Faction Emerald Warriors #326 1 • Faction Storm Guard #312 1 • Faction Legion of Cabilis #441 -3 • Faction Pirates of Gunthak #313 -3 |
| event\_trade · 28 | Bloodsoaked Note #18076 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L29) Dear, Marltek, Madness, Drolvarg, description, direction, brothers, reading, accept · request, hunt, gratitude · variable • AddEXP 25580 • GiveCash 0, 0, 0, 14 • SummonItem Glaive of Marltek #12978 • Faction Inhabitants of Firiona Vie #248 50 • Faction Emerald Warriors #326 50 • Faction Storm Guard #312 50 • Faction Pirates of Gunthak #313 -50 • Faction Legion of Cabilis #441 -50 |
| event\_trade · 38 | otherwise | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L39) canine, holds, palm • [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Captain_Nealith.lua#L40) wages, earn, slay, work · hunt |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01866

**Despondo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua)

NPC candidates 84187

**Inputs** · hail / wrong / rescue their souls / three bottles of entrapment / brain bite / where are their souls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L7) Despondo, Kunark, adventurer, although, troubled, tutorage, student · greeting |
| event\_say · 8 | e.message:findi("wrong") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L9) \[rescue their souls\] · General, Veredeth, friends, fellow, needed, rescue, wizard · directions |
| event\_say · 10 | e.message:findi("rescue their souls") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L11) \[three bottles of entrapment / Brain Bite\] · Kunark, Brain, Bite, entrapment, bottles, remains, bottle, return · request, directions |
| event\_say · 12 | e.message:findi("three bottles of entrapment") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L13) Freeport, Vault, currency, bottles, peridot, prepare, afraid · request |
| event\_say · 14 | e.message:findi("brain bite") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L15) \[rescue their souls\] · Brain, Bite, Kunark, concussion, created, enraged, friends, former |
| event\_say · 16 | e.message:findi("where are their souls") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L17) Hampton, Ryla, Mardon, sourroundings, fortress, armored, oranges, visions |
| event\_trade · 23 | Onyx #10027 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L25) Hampton, bottle, called • SummonItem Ornate Bottle #12962 |
| event\_trade · 26 | Star Rose Quartz #10021 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L28) Identify, Ryla's, prison, comes • SummonItem Ornate Bottle #12964 |
| event\_trade · 29 | Peridot #10028 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L31) Mardon, identify, bottle • SummonItem Ornate Bottle #12963 |
| event\_trade · 32 | Bottle of Swirling Smoke #12967 + Bottle of Swirling Smoke #12966 + Bottle of Swirling Smoke #12965 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Despondo.lua#L33) Rejoice, concussion, embraces, bottles, deserve, friends · gratitude · variable • SummonItem Scroll of Brain Bite #12968 • AddEXP 100000 • Faction Firiona Vie #1022 20 • Faction Emerald Warriors #326 20 • Faction Storm Guard #312 20 • Faction Legion of Cabilis #441 -60 • Faction Pirates of Gunthak #313 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01867

**Dom Pathfinder** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Dom_Pathfinder.lua)

NPC candidates 84198

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Dom_Pathfinder.lua#L6) Whoa, Hold, Gaze, Fier, Dal, Last, Buy, adventurer, containers, available, bargains, fier'dal · trade, question |

## I01868

**Drake Mountainstorm** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Drake_Mountainstorm.lua)

NPC candidates 84301

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Fire Emerald #10033 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Drake_Mountainstorm.lua#L8) examines, remember, another, believe, doesn't • SummonItem Special Fire Emerald #10013 |
| event\_trade · 10 | otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Drake_Mountainstorm.lua#L11) variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01869

**Dune** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Dune.lua)

NPC candidates 84270

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 5000 |
| event\_timer · 9>11 | e.timer == "follow" → leader.valid | follow leader, 10 • stop\_timer "follow" |

## I01870

**Foloal Stormforest** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Foloal_Stormforest.lua)

NPC candidates 84207

**Inputs** · are you one such as myself / answers / venril sathir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("are you one such as myself") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Foloal_Stormforest.lua#L8) befallen, whispers, answers, seeking, circle |
| event\_say · 9 | e.message:findi("answers") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Foloal_Stormforest.lua#L10) Iksar, Venril, Sathir, movements, whispers, blooded, tongues, lizard |
| event\_say · 11 | e.message:findi("venril sathir") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Foloal_Stormforest.lua#L12) There's, Venril, Innoruuk's, connections, whatever, whispers, between, conduit · request, directions |
| event\_trade · 18 | Softly Glowing Stone #20462 + Pulsing Green Stone #20461 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Foloal_Stormforest.lua#L19) Its, Blade, cautiously, eventually, scratching, carefully, lightning • SummonItem Warmly Glowing Stone #20468 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01871

**Frist Furtun** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Frist_Furtun.lua)

NPC candidates 84177

**Inputs** · hail / new magiks / duplicate scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Frist_Furtun.lua#L6) \[new magiks?\] · Clerics, Tunare, Outlands, Lately, adventurers, adventurer, searched, ventured, certain · greeting, conflict, question |
| event\_say · 7 | e.message:findi("new magiks") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Frist_Furtun.lua#L8) \[have / duplicate scrolls\] · Outlands, interested, creatures, duplicate, knowledge, locations · request, directions |
| event\_say · 9 | e.message:findi("duplicate scroll") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Frist_Furtun.lua#L10) Death, Pact, Upheaval, Yaulp, Reckoning, interested, possession, scrolls, reach, four · request, conflict |
| event\_trade · 17 | Spell: Death Pact #19203 or Spell: Upheaval #19205 or Spell: Yaulp IV #19209 or Spell: Reckoning #19212 or Spell: Upheaval #19233 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Frist_Furtun.lua#L18) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Unswerving Hammer #19210 \| Spell: Heroic Bond #19224 \| Spell: Sunskin #19420 \| Spell: Word of Vigor #19206 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01872

**Frothy** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Frothy.lua)

NPC candidates 84163

**Inputs** · what jungle city

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("what jungle city") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Frothy.lua#L6) adventurers, treasures, discover, claimed, friends |

## I01873

**Gearin Gaxx** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gearin_Gaxx.lua)

NPC candidates 84191

**Inputs** · Hail / rare armor / Guard of Ik

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| firiona\_vie\_factions · - | — | Faction Inhabitants of Firiona Vie #248 1 |
| firiona\_vie\_factions · - | — | Faction Emerald Warriors #326 1 |
| firiona\_vie\_factions · - | — | Faction Storm Guard #312 1 |
| firiona\_vie\_factions · - | — | Faction Legion of Cabilis #441 -1 |
| firiona\_vie\_factions · - | — | Faction Pirates of Gunthak #313 -1 |
| event\_say · 15 | e.message:findi("Hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gearin_Gaxx.lua#L16) \[rare armor\] · Gaxx, Every, metalwork, purchase, general, provide, welcome · directions, greeting |
| event\_say · 17 | e.message:findi("rare armor") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gearin_Gaxx.lua#L18) \[Guard of Ik / Hate Tail Guard\] · Kunark, Guard, Hate, Tail, experimenting, currently, materials, designs, shields |
| event\_say · 19 | e.message:findi("Guard of Ik") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gearin_Gaxx.lua#L20) Guards, Another, unfortunate, overnight, stabilize, spectral, essence · request |
| event\_trade · 26 | Trooper Shield #12883 + Trooper Shield #12883 + Scribbled Note #12971 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gearin_Gaxx.lua#L27) Gearin, Gaxx, Guard, appears, formula, similar, copies, places · gratitude • SummonItem Guard of Ik #12972 • firiona\_vie\_factions firiona\_vie\_factions e • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01874

**Gillia Brissok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gillia_Brissok.lua)

Empty file. No dialogue inferred.

## I01875

**Gracie F-Liler** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gracie_F-Liler.lua)

NPC candidates 84175

**Inputs** · hail / new spell scrolls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gracie_F-Liler.lua#L7) \[new spell scrolls\] · Keepers, Art, Maybe, adventurers, volunteered, successful, travelers, hardiest · directions |
| event\_say · 8 | e.message:findi("new spell scrolls") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gracie_F-Liler.lua#L9) Theft, Thought, Color, Slant, Cripple, Dementia, interested, occupation, possession, promising, strengths · request, directions, question |
| event\_trade · 15 | Spell: Color Slant #19378 or Spell: Cripple #19269 or Spell: Dementia #19384 or Spell: Theft of Thought #19374 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Gracie_F-Liler.lua#L16) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Boon of the Clear Mind #19386 \| Spell: Clarity II #19379 \| Spell: Recant Magic #19381 \| Spell: Wake of Tranquility #19215 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01876

**Guard Frandan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Frandan.lua)

NPC candidates 84141

**Inputs** · hail / odd items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Frandan.lua#L5) \[odd items\] · Glad, Kunark, sometimes, against, outpost, giants, market · request, trade |
| event\_say · 6 | e.message:findi("odd items") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Frandan.lua#L7) Looked, recovered, toothpick, mountain, decayed, smelled · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01877

**Guard Ivak** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Ivak.lua)

NPC candidates 84153

**Inputs** · Hail / what great treasure?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Ivak.lua#L6) \[great treasure\] · Blast, Hundreds, treasure, goblins, stuck, post, slay · hunt |
| event\_say · 7 | e.message:findi("what great treasure?") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Ivak.lua#L8) Kunark, broadsword, expedition, fighting, returned, ancient |

## I01878

**Guard Tobiah** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Tobiah.lua)

NPC candidates 84154

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Guard_Tobiah.lua#L6) outpost, venture, cries, hear, urge · greeting |

## I01852

**Hero Goxnok** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Hero_Goxnok.lua)

NPC candidates 84401

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Hero_Goxnok.lua#L6) obligations, confusion, destinies, outweighs, patriotic · request, standing, conflict, question · variable |
| event\_aggro · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Hero_Goxnok.lua#L11) Die, Greenmist, power · conflict |
| event\_death\_complete · - | — | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Hero_Goxnok.lua#L15) Union, Vie, punish, wanted |

## I01879

**Hero Goxnok** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hero_Goxnok.lua)

NPC candidates 84319

**Inputs** · hail / news of the charasis tome

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hero_Goxnok.lua#L8) \[news of the Charasis tome\] · Charasis, news, tome |
| event\_say · 9 | e.message:findi("news of the charasis tome") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hero_Goxnok.lua#L10) Charasis, Tome, Lord, Qyzar, obviously, crusader, another, awarded, deliver · request • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hero_Goxnok.lua#L13) separated, humanoid, meeting, traitor, beyond · directions • start 215 • SetAppearance 1 • set\_timer "Talk1", 180000 |
| event\_signal · 19 | e.signal == 0 | spawn2 #Hero\_Goxnok · 84401, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_timer · 26 | e.timer == "Talk1" | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hero_Goxnok.lua#L27) Near, abruptly, shudders, ancient, meeting, thought • stop\_timer "Talk1" • set\_timer "Talk2", 30000 |
| event\_timer · 30 | e.timer == "Talk2" | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hero_Goxnok.lua#L31) continuing, continue, follow, looks, sizes • stop\_timer "Talk2" |

## I01880

**Hiptal Frizzleboth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hiptal_Frizzleboth.lua)

NPC candidates 84174

**Inputs** · hail / interesting scrolls / help locate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hiptal_Frizzleboth.lua#L7) \[interesting scrolls\] · Bah, Reports, Outlands, adventurers, interesting, collecting, messenger, searching |
| event\_say · 8 | e.message:findi("interesting scrolls") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hiptal_Frizzleboth.lua#L9) \[help locate\] · Possibly, Collective, Library, Mechanimagica, Bah, definitely, dangerous, messenger, finding, missing · question |
| event\_say · 10 | e.message:findi("help locate") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hiptal_Frizzleboth.lua#L11) Gift, Xev, Bristlebane's, Bundle, Quiver, Marr, Scars, Sigil, surrounding, important, looking, precise, realize · request, directions, question |
| event\_trade · 17 | Spell: Bristlebane\`s Bundle #19351 or Spell: Gift of Xev #19347 or Spell: Quiver of Marr #19354 or Spell: Scars of Sigil #19358 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Hiptal_Frizzleboth.lua#L18) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Boon of Immolation #19368 \| Spell: Scintillation #19346 \| Spell: Vocarate: Fire #19355 \| Spell: Vocarate: Air #19357 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01853

**Kwinn the Outlander** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Kwinn_the_Outlander.lua)

NPC candidates 84061

**Inputs** · hail / odd trinkets / iron tail / trade for the mechanical thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Kwinn_the_Outlander.lua#L7) \[odd trinkets\] · Kwinn's, Hunting, Seen, Heck, adventurer, continent, trinkets, actions, critter · greeting |
| event\_say · 8 | e.message:findi("odd trinkets") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Kwinn_the_Outlander.lua#L9) \[iron tail\] · Blast, Most, thingamajigs, tinkerer, strange, vendors, crazy · trade |
| event\_say · 10 | e.message:findi("iron tail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Kwinn_the_Outlander.lua#L11) \[trade for the mechanical thing\] · Found, Timorous, Deep, Looks, Probably, mechanical, barnacles, lizardman, covered, looking · question |
| event\_say · 12 | e.message:findi("trade for the mechanical thing") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Kwinn_the_Outlander.lua#L13) Thought, Inside, interested, sabertooth, following, choppers, combine · request • SummonItem Empty Pack from Kwinn #17038 |
| event\_trade · 20 | Full Kwinn Pack #12828 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Kwinn_the_Outlander.lua#L21) Kackling, Quellious, fortune, market, black, deal, tail · request • AddEXP 25000 • SummonItem Mechanical Iksar Tail #12822 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01881

**Lenka Stoutheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Lenka_Stoutheart.lua)

NPC candidates 84130

**Inputs** · hail / see something interesting / pale ale / lizardtown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Lenka_Stoutheart.lua#L6) \[want to see something interesting\] · Heh, Although, interesting, kidding, heroes, making, kinda · question |
| event\_say · 7 | e.message:findi("see something interesting") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Lenka_Stoutheart.lua#L8) scimitar, unwraps, beyond, jagged, moment • [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Lenka_Stoutheart.lua#L9) \[Cabby Pale Ale\] · Bronto, Cabby, Pale, Ale, another, slaying, dragon, sooner, stay |
| event\_say · 10 | e.message:findi("pale ale") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Lenka_Stoutheart.lua#L11) \[lizardtown\] · Neriak, Ask, Bronto, lizardtown, heard, came, i've, sold |
| event\_say · 12 | e.message:findi("lizardtown") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Lenka_Stoutheart.lua#L13) Iksar, Kunark, trackers, heart, city |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01882

**Luminare Pasinia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Luminare_Pasinia.lua)

NPC candidates 84188

**Inputs** · hail / assist / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Luminare_Pasinia.lua#L7) hand's, wave's, spell, cast • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Luminare_Pasinia.lua#L8) \[assist\] · Greeting's, Luminare, Firiona, King, Thex, artifact's, enchanter, highness, research, offer's · greeting |
| event\_say · 9 | e.message:findi("assist") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Luminare_Pasinia.lua#L10) \[collect\] · Alas, components, everywhere, collect, gladly, indeed · request, gratitude |
| event\_say · 11 | e.message:findi("collect") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Luminare_Pasinia.lua#L12) Nok, Shaman, Powder, Heart, Ice, Ton, Warrior, Totem, Sabertooth, Tiger, Mane, enchanter, knowledge, recently · request |
| event\_trade · 18 | Nok Shaman Powder #12948 + Heart of Ice #12834 + Ton Warrior Totem #12743 + Sabertooth Tiger Mane #12824 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Luminare_Pasinia.lua#L19) place's, removes, scroll, items, robe • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Luminare_Pasinia.lua#L20) Luminare, Firiona, Vie, intelligence, discovered, translated, spell, feet • Faction Inhabitants of Firiona Vie #248 10 • Faction Emerald Warriors #326 10 • Faction Storm Guard #312 10 • Faction Legion of Cabilis #441 -10 • Faction Pirates of Gunthak #313 -10 • AddEXP 250 • SummonItem Vision of Sebilite #12949 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01883

**Marlyn McMerin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Marlyn_McMerin.lua)

NPC candidates 84192

**Inputs** · hail / rare alchemy components / mcmerin / four rare components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Marlyn_McMerin.lua#L7) \[rare alchemy components\] · Searching, Kunark, adventurer, components, necessary, alchemy, dangers · greeting, question |
| event\_say · 8 | e.message:findi("rare alchemy components") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Marlyn_McMerin.lua#L9) \[four rare components / McMerin's Feast\] · Grand, Collect, Feast, components, mcmerin's, scroll, heard, share · request |
| event\_say · 10 | e.message:findi("mcmerin") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Marlyn_McMerin.lua#L11) Clan, North, Feast, understandable, mcmerin's, mcmerin, shamans, always · directions |
| event\_say · 12 | e.message:findi("four rare components") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Marlyn_McMerin.lua#L13) \[McMerin's Feast\] · Kunark, Ghiosk, Yun, Bath, Obulus, Feast, component, mcmerin's, crushed, diamond, require · request, directions |
| event\_trade · 19 | Strange Ochre Clay #12942 + Crushed Diamonds #12945 + Yun Shaman Powder #12944 + Greyish Bone Chips #12943 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Marlyn_McMerin.lua#L20) Incredible, consider, secrets, family, reward, offer · gratitude • AddEXP 45000 • Faction Firiona Vie #1022 10 • Faction Emerald Warriors #326 10 • Faction Storm Guard #312 10 • Faction Legion of Cabilis #441 -10 • Faction Pirates of Gunthak #313 -10 • SummonItem Spell: Cannibalize II #12941 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01884

**Nadia Starfeast** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua)

NPC candidates 84116

**Inputs** · hail / i need a sack / gems / diamond / sapphire / ruby / emerald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L10) acquaintance, charmed, pleased, quite, dear · greeting |
| event\_say · 11 | e.message:findi("i need a sack") and player:HasItem(10604) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L12) requested, combine, return, items, sack · request • SummonItem Enchanters Sack #17861 |
| event\_say · 14 | e.message:findi("gems") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L15) creatures, prepared, sapphire, diamond, emerald |
| event\_say · 16 | e.message:findi("diamond") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L17) Its, particular, prepared, another, attempt, diamond • SummonItem Dull Diamond #10631 |
| event\_say · 19 | e.message:findi("sapphire") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L20) Golden, Faerie, prepared, referred, sapphire · request • SummonItem Dull Sapphire #10632 |
| event\_say · 22 | e.message:findi("ruby") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L23) Blood, Tis, Jaxion, suffocate, travel, given, night, city · directions, conflict • SummonItem Dull Ruby #10633 |
| event\_say · 25 | e.message:findi("emerald") | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L26) jumps • [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L27) Eeekk, creepers, critters, scorpion, emerald, thought · request • SummonItem Dull Emerald #10634 |
| event\_trade · 34 | Jeb's Seal #10604 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L35) Alone, Combined, creatures, encrusted, powerful, together, contain • SummonItem Jeb's Seal #10604 |
| event\_trade · 37 | Sack For Nadia #10637 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Nadia_Starfeast.lua#L38) Lovely, charmer, indeed, master, draws, quite · directions • Faction Truespirit #404 30 • AddEXP 10000 • SummonItem 3rd Piece of Staff #10612 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01885

**Noilgin Mindtune** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Noilgin_Mindtune.lua)

NPC candidates 84162

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Noilgin_Mindtune.lua#L7) enjoying, outpost, visit, hope · directions, greeting · variable |
| event\_trade · 13 | Bound Research Notes #6067 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Noilgin_Mindtune.lua#L14) Can't, You'll, Lanivon, Baxer, Toxxulia, Forest, delivering, moment's, packaged, vacation, yourself · request, directions, question • SummonItem Packaged Research Notes #6069 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01886

**Quegmor O-Cranic** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Quegmor_O-Cranic.lua)

NPC candidates 84202

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Quegmor_O-Cranic.lua#L6) behavioral, antonican, different, expanded, mastered · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01854

**Realla Segoan** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua)

NPC candidates 84161

**Inputs** · hail / official tasks / al'kabor / reports / troublemaking gnome / missing research notes / help collect the research notes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua#L7) \[official tasks\] · Realla, Segoan, Erudin, chatting, official, perform, spend, tasks · greeting · variable |
| event\_say · 8 | e.message:findi("official tasks") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua#L9) \[Al'Kabor\] · High, Council, Erudin, Kabor, disappearance, information, continent, al'kabor, sent · directions |
| event\_say · 10 | e.message:findi("al'kabor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua#L11) \[reports / troublemaking gnome\] · Kabor, Norrath, Erudin's, High, Council, disappearance, troublemaking, information, interested, collected |
| event\_say · 12 | e.message:findi("reports") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua#L13) \[missing research notes\] · Adventurers, Kabor's, disappearance, al'kabor's, continent, regarding, sightings |
| event\_say · 14 | e.message:findi("troublemaking gnome") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua#L15) Ognit, Eznertob, Kabor, Erudin, Erudites, Hole, Underfoot, disappearance, disappeared, responsible, attempted, releasing |
| event\_say · 16 | e.message:findi("missing research notes") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua#L17) \[help collect the research notes\] · High, Council, Kabor's, However, disappearance, al'kabor's, determine, misplaced, research · request, directions |
| event\_say · 18 | e.message:findi("help collect the research notes") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Realla_Segoan.lua#L19) Excellent, Research, Binder, Noilgin, Mindtune, Erudin, Most, forewarned, possession, dangerous, deliver, outpost · request, directions • SummonItem Research Binder #17088 |

## I01887

**Rinnala Sweetsong** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Rinnala_Sweetsong.lua)

Empty file. No dialogue inferred.

## I01888

**Samitha Lightheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Samitha_Lightheart.lua)

NPC candidates 84176

**Inputs** · hail / wonderful powers / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Samitha_Lightheart.lua#L7) \[wonderful powers\] · Jaggedpine, Treefolk, There's, adventuring, inhabitants, preserving, wonderful, traveled · warning |
| event\_say · 8 | e.message:findi("wonderful powers") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Samitha_Lightheart.lua#L9) \[help\] · collection, residents, complete, gathered, outlying |
| event\_say · 10 | e.message:findi("help") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Samitha_Lightheart.lua#L11) Circle, Winter, Summer, Spirit, Scale, Form, Howler, possession, looking, scrolls, locate, four · request |
| event\_trade · 17 | Spell: Spirit of Scale #19238 or Spell: Form of the Howler #19244 or Spell: Circle of Winter #19232 or Spell: Circle of Summer #19234 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Samitha_Lightheart.lua#L18) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Call of Karana #19235 \| Spell: Upheaval #19233 \| Spell: Egress #19236 \| Spell: Glamour of Tunare #19240 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01889

**Samson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Samson.lua)

NPC candidates 84200

**Inputs** · jungle city

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("jungle city") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Samson.lua#L6) adventurers, treasures, discover, claimed, friends |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01890

**Scout Bladethorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Scout_Bladethorn.lua)

NPC candidates 84133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Scout_Bladethorn.lua#L6) invaders, manages, outpost, goblin, patrol · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01891

**Scout Bowfist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Scout_Bowfist.lua)

NPC candidates 84131

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Scout_Bowfist.lua#L14) Halt, Union, Vie, Citizens, adventurers, primarily, entrance, forces, tunnel |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01892

**Sergeant Daelione** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Sergeant_Daelione.lua)

NPC candidates 84228

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Vekis · 84239, 0, 0, 2490, -518, -24, 270 |

## I01893

**Shrub Marwood** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Shrub_Marwood.lua)

NPC candidates 84193

**Inputs** · hail / druid looking for work / fertile crop

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Shrub_Marwood.lua#L7) \[druid looking for work\] · Aachoo, Unless, brushes, looking, pollen, druid, tunic · greeting |
| event\_say · 8 | e.message:findi("druid looking for work") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Shrub_Marwood.lua#L9) Kromdul, Kromdek, adventurer, shillelagh, mantrap, forest, stumps · request, directions |
| event\_say · 10 | e.message:findi("fertile crop") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Shrub_Marwood.lua#L11) Looking, Lucky, Sarnak, Tsu, strathebone, nightdust, farsight, crystal, doesn't · request, trade, question |
| event\_trade · 17 | Mantrap Root #12960 + Tump Stump #12955 + Tump Stump #12958 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Shrub_Marwood.lua#L18) \[Fertile Crop\] · Fertile, Crop, Hope, shillelagh, enchanted, charges, cleaned, mantrap • SummonItem Dark Oak Shillelagh #12953 • AddEXP 25000 • Faction Inhabitants of Firiona Vie #248 10 • Faction Emerald Warriors #326 10 • Faction Storm Guard #312 10 • Faction Legion of Cabilis #441 -30 • Faction Pirates of Gunthak #313 -30 |
| event\_trade · 26 | Farsight Crystal #11579 + Pouch of Dust #12753 + Strathbone Silk #12957 + Tsu Shaman Powder #12959 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Shrub_Marwood.lua#L27) Maybe, Torsis, Careful, permanently, copied, drying, spell, trade · directions, warning, trade • SummonItem Fertile Crop #12954 • AddEXP 25000 • Faction Inhabitants of Firiona Vie #248 10 • Faction Emerald Warriors #326 10 • Faction Storm Guard #312 10 • Faction Legion of Cabilis #441 -30 • Faction Pirates of Gunthak #313 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01894

**Sir Hobble** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Sir_Hobble.lua)

NPC candidates 84297

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Sir_Hobble.lua#L6) Squire, Fuzzmin, Kunark, cracked, monocle, squinty, talking, wonders · directions • set\_global "hobble", tostring(NPC.ID), 3, "F" • unique\_spawn Squire\_Fuzzmin · 84312, 0, 0, 1985, -2243, -75, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01895

**Soulbinder Tardon** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Soulbinder_Tardon.lua)

NPC candidates 84206

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01896

**Squire Fuzzmin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Squire_Fuzzmin.lua)

NPC candidates 84312

**Inputs** · hail / quest / three special dragons / find the dragons

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Squire_Fuzzmin.lua#L7) awakens, shuteye, quick • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Squire_Fuzzmin.lua#L8) \[quest\] · Yawn, Don't, Sir, Hobble, equipment, carry, leave, quest, rusty · greeting, trade, standing |
| event\_say · 9 | e.message:findi("quest") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Squire_Fuzzmin.lua#L10) \[three special dragons\] · Sir, Hobble, searching, dragons, special, squire, thinks |
| event\_say · 11 | e.message:findi("three special dragons") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Squire_Fuzzmin.lua#L12) \[find the dragons\] · Apparently, Azdalin, Gylton, Xyfl, supposedly, dragons, scales, holds, named · directions |
| event\_say · 13 | e.message:findi("find the dragons") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Squire_Fuzzmin.lua#L14) Sir, Hobble, difference, accursed, knight's, victims, warrior · request |
| event\_trade · 20 | Dragon Scales #12950 + Dragon Scales #12951 + Dragon Scales #12952 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Squire_Fuzzmin.lua#L22) Woohoo, Freeport, Wurmslayer, already, polearm, tumbles, weapons, friend • DoAnim 20 • Faction Firiona Vie #1022 15 • Faction Emerald Warriors #326 15 • Faction Storm Guard #312 15 • Faction Legion of Cabilis #441 -15 • Faction Pirates of Gunthak #313 -15 • AddEXP 700000 • SummonItem Wurmslayer #5057 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01897

**Tiblner Milnik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tiblner_Milnik.lua)

NPC candidates 84160

**Inputs** · hail / element of earth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tiblner_Milnik.lua#L8) Master, Earth, Element, interested, obtaining · question |
| event\_say · 9 | e.message:findi("element of earth") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tiblner_Milnik.lua#L10) Staff, Elemental, Mastery, Earth, Dirt, Underfoot, Broom, Trilon, Shovel, Ponz · request |
| event\_trade · 16 | Staff of Elemental Mastery: Earth #11567 + Dirt of Underfoot #28042 + Broom of Trilon #6360 + Shovel of Ponz #6361 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tiblner_Milnik.lua#L17) Element, keep · request • SummonItem Element of Earth #28032 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01898

**Tracker Azeal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tracker_Azeal.lua)

NPC candidates 84277

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ZoneTime", 30000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tracker_Azeal.lua#L10) awkward, quickly, bathed, finger, hasn't · standing |
| event\_timer · 16 | e.timer == "ZoneTime" and zone\_time.zone\_hour == 21 | unique\_spawn Tracker\_Azeal\_ · 84028, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "ZoneTime" • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01899

**Tracker Azeal** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tracker_Azeal_.lua)

NPC candidates 84277

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tracker_Azeal_.lua#L6) morning, patrol, report, start, i'll |
| event\_spawn · - | — | set\_timer "Patrol", 10000 |
| event\_trade · 12 | Coin #12691 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Tracker_Azeal_.lua#L13) \[news of the Charasis tome\] · Aha, Charasis, disguise, smelled, thought, begins, face • unique\_spawn Hero\_Goxnok · 84319, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn a\_drachnid\_spy · 84311, 0, 0, -1822, 617, 142.5, 206 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 23 | e.timer == "Patrol" | start 11 • stop\_timer "Patrol" • set\_timer "ZoneTime", 60000 |
| event\_timer · 28 | e.timer == "ZoneTime" and eq.get\_zone\_time().zone\_hour == 6 | unique\_spawn Tracker\_Azeal · 84277, 0, 0, 2268, -2828, -74.8, 475 • stop\_timer "ZoneTime" • depop |

## I01855

**Translocator Drabilt** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/%2523Translocator_Drabilt.lua)

Empty file. No dialogue inferred.

## I01900

**Vekis** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Vekis.lua)

NPC candidates 84239

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "leave", 600000 |
| event\_trade · 9 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(84026) | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Vekis.lua#L10) Streaven, Grik, already, rubies, three, head · request |
| event\_trade · 11 | Daelione's Implant #14815 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Vekis.lua#L12) Streaven, Grik, implant, bridge, rubies, drawn, three · request • unique\_spawn Commander\_Streaven · 84026, 0, 0, 2945, -3812, -49, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 19 | e.timer == "leave" | stop\_timer "leave" • depop |

## I01901

**Vorla Diensk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Vorla_Diensk.lua)

Empty file. No dialogue inferred.

## I01902

**Wekland Greenfoot** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Wekland_Greenfoot.lua)

Empty file. No dialogue inferred.

## I01903

**Wellford Fargin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Wellford_Fargin.lua)

NPC candidates 84128

**Inputs** · hobby / collect rare coins

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hobby") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Wellford_Fargin.lua#L6) \[collect rare coins\] · Firiona, Vie, collect, working, always, coins, came · request |
| event\_say · 7 | e.message:findi("collect rare coins") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/firiona/Wellford_Fargin.lua#L8) Star, Odus, replacing, composer, collect, stepped, prized · request, gratitude, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |


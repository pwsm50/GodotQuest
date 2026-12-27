# Western Plains of Karana · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a bandit](#i05468) · [A Snarling Werewolf](#i05419) · [A Snarling Werewolf](#i05420) · [a wandering spirit](#i05469) · [Basil](#i05421) · [Brother Estle](#i05422) · [Caninel](#i05423) · [Chrislin Baker](#i05424) · [Draze Slashyn](#i05425) · [Einhorst McMannus](#i05426) · [Frostbite](#i05427) · [Furball Miller](#i05428) · [Gindlin Toxfodder](#i05429) · [Gomo Limerin](#i05430) · [Grebin Sneztop](#i05431) · [Guard Ason](#i05432) · [Guard Gregor](#i05433) · [Guard Justyn](#i05434) · [Guard Kilson](#i05435) · [Guard Pryde](#i05436) · [Habastash Gikin](#i05437) · [Henina Miller](#i05438) · [Innkeep Rislarn](#i05439) · [Kobot Dellin](#i05440) · [Konia Swiftfoot](#i05441) · [Kyle Rinlin](#i05442) · [Lander Billkin](#i05443) · [Lempeck Hargrin](#i05444) · [Linaya Sowlin](#i05445) · [Maligar](#i05446) · [Maligars Enraged Doppleganger](#i05447) · [Melaara Tenwinds](#i05448) · [Minda](#i05449) · [Misla McMannus](#i05450) · [Mistrana Two Notes](#i05451) · [Misty Storyswapper](#i05452) · [Mystik](#i05453) · [Paglan](#i05454) · [Parcil Vinder](#i05455) · [player](#i05470) · [Quegin Hadder](#i05456) · [Renux Herkanor](#i05457) · [Rongol](#i05458) · [Ronly Jogmill](#i05459) · [Ryshon Hunsti](#i05460) · [Scary Miller](#i05461) · [Shady Bandit](#i05417) · [Tarnic McWillows](#i05462) · [Tolony Marle](#i05463) · [Tukk](#i05464) · [Ulrich McMannus](#i05465) · [Vilnius the Small](#i05466) · [Yiz Pon](#i05467) · [Yuanda](#i05418)

## I05468

**a bandit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_bandit.lua)

NPC candidates 12016, 12042, 12052, 12048, 12059, 12034, 12039, 12049, 12075, 12040, 12050, 12055, 12056, 12062, 12146, 12046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_bandit.lua#L3) Time · conflict · variable |

## I05419

**A Snarling Werewolf** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/12183.lua)

NPC candidates 12183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Werewolf1Depop", 1800000 |
| event\_death\_complete · 16 | werewolf == 4 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/12183.lua#L17) attack, bandit, stolen, hours, staff · conflict • spawn2 #Shady\_Bandit · 12185, 186, 0, -11080, -2920, 38, 0 |
| event\_timer · - | — | stop\_timer "Werewolf1Depop" |
| event\_timer · - | — | depop |
| event\_combat · 28 | e.joined | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/12183.lua#L29) attack, moves · conflict |
| event\_combat · 30 | otherwise | MoveTo NPC.X, NPC.Y, NPC.Z, NPC.Heading, true |

## I05420

**A Snarling Werewolf** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/12184.lua)

NPC candidates 12184

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Werewolf2Depop", 1800000 |
| event\_spawn · - | — | set\_next\_hp\_event 75 |
| event\_death\_complete · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/12184.lua#L13) attack, bandit, stolen, hours, staff · conflict |
| event\_death\_complete · - | — | spawn2 #Shady\_Bandit · 12185, 186, 0, -11080, -2920, 38, 0 |
| event\_timer · - | — | stop\_timer "Werewolf2Depop" |
| event\_timer · - | — | depop |
| event\_combat · 23 | e.joined | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/12184.lua#L24) attack, moves · conflict |
| event\_combat · 25 | otherwise | MoveTo NPC.X, NPC.Y, NPC.Z, NPC.Heading, true |
| event\_hp · 31 | e.hp\_event == 75 | set\_next\_hp\_event 50 |
| event\_hp · 34 | e.hp\_event == 50 | set\_next\_hp\_event 25 |

## I05469

**a wandering spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua)

NPC candidates 12083

**Inputs** · hail / shield of falsehood / last path

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L6) regarding, brightly, interest, flashes, moment |
| event\_say · 8>9 | fac\<=3 → e.message:findi("shield of falsehood") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L10) Marr's, Promise, Woe, Envy, Shield, Falsehood, Wield, accomplish, possession, fashioned, hoarding, together · variable • SummonItem Shield of Falsehood #1679 |
| event\_say · 8>12 | fac\<=3 → e.message:findi("last path") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L13) However, determine, interest, ability, learned, patient • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L14) Emerald, Jungle, Show, troubles, serious, spirits, wasichu, follow · directions • SummonItem Sparkling Gem #1668 |
| event\_trade · 23 | Small Gem #1667 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L24) Mountains, Rathe, instruct, quickly, shaman, hurry, call · directions • Faction Truespirit #404 250 • AddEXP 1000 |
| event\_trade · 28 | Marr's Promise #1675 + Woe #1676 + Envy #1677 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L29) Both, Mithaniel, Marr, Bertoxulous, righteousness, unfortunate, belongings, protection, important • [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L30) \[Shield of Falsehood / last path\] · Shield, Falsehood, accordingly, possession, treasures, reward, walked · gratitude • Faction Truespirit #404 200 • AddEXP 1000 |
| event\_trade · 34 | Obsidian Pebble #1669 + Marble Pebble #1670 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L35) closest, spirits, strayed, failed, though • depop\_with\_timer |
| event\_trade · 37 | Obsidian Pebble #1669 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L38) closest, spirits, strayed, failed, though • depop\_with\_timer |
| event\_trade · 40 | Marble Pebble #1670 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/a_wandering_spirit.lua#L41) closest, spirits, strayed, failed, though |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05421

**Basil** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Basil.lua)

NPC candidates 12190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 1, 1200000 |
| event\_timer · - | — | depop |
| event\_combat · 11 | e.joined | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Basil.lua#L12) death · conflict • signal Frostbite · 12082, 1 • signal Frostbite · 12154, 1 |

## I05422

**Brother Estle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua)

NPC candidates 12043

**Inputs** · hail / prime healer / mass / blessed oil / temple of life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 8 | e.wp == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L9) \[blessed oil\] · believe, blessed, wait |
| event\_waypoint\_arrive · 10 | e.wp == 2 or e.wp == 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L11) \[Prime Healer\] · Cleanse, Prime, Healer, Repent, sinners, found, souls, join, life |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L17) \[Prime Healer / mass\] · Prime, Healer, cleanse, child, free, hope, life · greeting |
| event\_say · 18 | e.message:findi("prime healer") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L19) Rodcet, Nife, Prime, Healer, eternal, healing, healed, others, comes |
| event\_say · 20 | e.message:findi("mass") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L21) \[blessed oil\] · Mass, Temple, Life, services, blessed, waiting, attend, held |
| event\_say · 22 | e.message:findi("blessed oil") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L23) \[Temple of Life\] · High, Priestess, Jahnda, Temple, Life, Estle, direction, necessary, services, blessed, brother |
| event\_say · 24 | e.message:findi("temple of life") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L25) Temple, Life, Rodcet, Nife, North, Qeynos, followers, greatest, services, created, located · directions |
| event\_trade · 32 | Blessed Oil Flask #13910 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Brother_Estle.lua#L33) Brother, Hayle, Free, High, Priestess, Jahnda, converts, cleanse, gnoll's, belong, bodies · gratitude • SummonItem PrayerBeads #13911 • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 10 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -10 • Faction Antonius Bayle #219 10 • AddEXP 500 • GiveCash 0, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05423

**Caninel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Caninel.lua)

NPC candidates 12187

**Inputs** · hail / paw of opolla / jewels

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Caninel.lua#L4) Leave, alone · standing |
| event\_say · 5 | e.message:findi("paw of opolla") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Caninel.lua#L6) \[jewels\] · Paw, Opolla, Hmm, information, valuable, jewels, seeker, heard · request, question |
| event\_say · 7 | e.message:findi("jewels") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Caninel.lua#L8) Bloodstone, Moonstone, Star, Rose, Quartz, Paw, Opolla, powerful, require, jewels, three, rare |
| event\_trade · 15 | Bloodstone #10019 + Moonstone #10070 + Star Rose Quartz #10021 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Caninel.lua#L16) \[descendent of Gynok\] · Let's, Paw, Opolla, Gnolls, Blackburrow, Everfrost, Peaks, Gynok, Moltor, descendent, enchanted, offered, pouring, warrior · directions, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05424

**Chrislin Baker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Chrislin_Baker.lua)

NPC candidates 12074

**Inputs** · hail / writing materials / paper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Chrislin_Baker.lua#L6) materials, supplies, brought, writing, slowly · question |
| event\_say · 7 | e.message:findi("writing materials") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Chrislin_Baker.lua#L8) Qeynos, illusionist, enchanted, materials, capture, inspire · request |
| event\_say · 9 | e.message:findi("paper") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Chrislin_Baker.lua#L10) selling, someone, days |
| event\_trade · 17 | Piece of Parchment #13063 + Quill #13051 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Chrislin_Baker.lua#L18) materials, cleaning, barrel, behind, person · gratitude • SummonItem Bandit Sash #12100 • spawn2 Thrackin\_Griften · 12172, 0, 0, -11570, 878, 14, 270 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05425

**Draze Slashyn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Draze_Slashyn.lua)

NPC candidates 12181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | move\_to -7756, -3726, 1 |

## I05426

**Einhorst McMannus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Einhorst_McMannus.lua)

NPC candidates 12091

**Inputs** · hail / searching for the fugitive / pick up the lion meat shipment for Halas \| lion meat shipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Einhorst_McMannus.lua#L8) Clan, delivery, mcmannus, fishing, village, welcome · greeting, trade · variable |
| event\_say · 9 | e.message:findi("searching for the fugitive") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Einhorst_McMannus.lua#L10) barbarian, scoundrel, haven't, someone, western · hunt, directions |
| event\_say · 11 | e.message:findi("pick up the lion meat shipment for Halas") or e.message:findi("lion meat shipment") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Einhorst_McMannus.lua#L12) Aye, Apologize, somewhere, shipment, moment, delay, it's • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Einhorst_McMannus.lua#L13) Misla, Halas, instruct, splendid, deliver, friend, lion · request, directions, gratitude |
| event\_trade · 20 | Tattered Note #18831 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Einhorst_McMannus.lua#L21) shipment, ordered · question • SummonItem Karana Clover Shipment #13962 • Faction Wolves of the North #320 2 • Faction Shamen of Justice #327 2 • Faction Merchants of Halas #328 2 • Faction Steel Warriors #311 2 • Faction Rogues of the White Rose #305 -3 • AddEXP 1600 • GiveCash math.random(99), math.random(99), eq.ChooseRandom(3, 4, 5), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05427

**Frostbite** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Frostbite.lua)

NPC candidates 12154, 12082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Regurgitonic #12139 | SummonItem Koalindl Fish #13383 |
| event\_trade · 10 | Sweaty Shirt #12226 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Frostbite.lua#L11) sweaty, barks, shirt, takes, whiff • set\_timer "go", 15000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 24 | e.timer == "go" | stop\_timer "go" • set\_timer "depop", 1200000 • unique\_spawn bad\_thief, 188, 0, random\_x, random\_y, 10, 0 • follow follow\_mob |
| event\_timer · 32 | e.timer == "depop" | depop\_with\_timer |
| event\_signal · - | — | move\_to -2236, -3532, 34, 110 |
| event\_signal · - | — | stop\_timer "depop" |

## I05428

**Furball Miller** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Furball_Miller.lua)

NPC candidates 12041

**Inputs** · hail / blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Furball_Miller.lua#L3) \[father / Blackburrow\] · Hiya, Bark, Furball, Miller, Blackburrow, Qeynos, senseless, father's, fighting, course, father |
| event\_say · 4 | e.message:findi("blackburrow") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Furball_Miller.lua#L5) Blackburrow, Sabertooths, Qeynos, different, fighting, remember, realize, always |

## I05429

**Gindlin Toxfodder** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Gindlin_Toxfodder.lua)

NPC candidates 12011

**Inputs** · hail / death juice \| poison

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Gindlin_Toxfodder.lua#L7) \[death juice\] · formalities, precious, couple, search, death · conflict |
| event\_say · 8 | e.message:findi("death juice") or e.message:findi("poison") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Gindlin_Toxfodder.lua#L9) Spider, 20, Qeynos, Crow's, Crow, North, purchased, banished, favorite, yourself, special · directions, trade |
| event\_trade · 16 | Spider Venom Sac #14018 + Spider Venom Sac #14018 + Crow's Special Brew #13799 + gold 20 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Gindlin_Toxfodder.lua#L17) Crow's, 20, special, bottle, didn't, pieces, spider · trade, question • SummonItem Spider Venom #14015 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05430

**Gomo Limerin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Gomo_Limerin.lua)

NPC candidates 12155

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Gomo_Limerin.lua#L7) Temple, Life, paladins, race, talk |

## I05431

**Grebin Sneztop** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Grebin_Sneztop.lua)

NPC candidates 12130

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Grebin_Sneztop.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## I05432

**Guard Ason** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Ason.lua)

NPC candidates 12112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Ason.lua#L3) Time · conflict · variable |

## I05433

**Guard Gregor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Gregor.lua)

NPC candidates 12116

**Inputs** · hail / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Gregor.lua#L5) Time · conflict · variable |
| event\_say · 10>11 | player.Level \>= 20 and player.Level \<= 30 → e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Gregor.lua#L12) \[task\] · assist, task · greeting, question · variable |
| event\_say · 10>13 | player.Level \>= 20 and player.Level \<= 30 → e.message:findi("task") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Gregor.lua#L14) Excellent, hoping |
| event\_say · 17 | otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Gregor.lua#L18) Sorry, quite, busy · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05434

**Guard Justyn** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Justyn.lua)

NPC candidates 12113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Justyn.lua#L3) Time · conflict · variable |

## I05435

**Guard Kilson** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Kilson.lua)

NPC candidates 12111

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Kilson.lua#L3) Time · conflict · variable |

## I05436

**Guard Pryde** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Pryde.lua)

NPC candidates 12110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Guard_Pryde.lua#L3) Time · conflict · variable |

## I05437

**Habastash Gikin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Habastash_Gikin.lua)

NPC candidates 12124

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Habastash_Gikin.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## I05438

**Henina Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Henina_Miller.lua)

NPC candidates 12026

**Inputs** · hail / cleet / scarecrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Henina_Miller.lua#L7) \[Cleet / scarecrows\] · Miller, Farmstead, Cleet, Karana, Norrath, Admire, scarecrows, welcome, finest, grains, plains · greeting · variable |
| event\_say · 8 | e.message:findi("cleet") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Henina_Miller.lua#L9) Cleet, provides, husband, worker, hard, kids |
| event\_say · 10 | e.message:findi("scarecrow") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Henina_Miller.lua#L11) Yep, Cleet, Hutchison's, lightstones, scarecrows, described, different, scarecrow |
| event\_trade · 18 | Bale of Hay #13990 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Henina_Miller.lua#L19) Tiny, quite, tired, gets · gratitude • Faction Karana Residents #345 10 • Faction Guards of Qeynos #262 10 • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 10 • AddEXP 100 • GiveCash 4, 5, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05439

**Innkeep Rislarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Innkeep_Rislarn.lua)

NPC candidates 12103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Innkeep_Rislarn.lua#L3) You'll, stocked, welcome, normal, plague, things · greeting · variable |
| event\_trade · 11 | Full Muffin Crate #1839 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Innkeep_Rislarn.lua#L12) Karana, gratitude, together, deepest, muffins, payment • GiveCash 0, 0, 8, 0 • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05440

**Kobot Dellin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Kobot_Dellin.lua)

NPC candidates 12165

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Kobot_Dellin.lua#L7) Temple, Life, paladins, race, talk |

## I05441

**Konia Swiftfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Konia_Swiftfoot.lua)

NPC candidates 12117

**Inputs** · hail / like to participate / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Konia_Swiftfoot.lua#L13) participate, contest, hosting, running, relay · greeting, question · variable |
| event\_say · 14 | e.message:findi("like to participate") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Konia_Swiftfoot.lua#L15) music, prize, ready, sheet, silly |
| event\_say · 16 | e.message:findi("ready") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Konia_Swiftfoot.lua#L17) Run, Misty, Thicket, Fajio, Knejo, Hurry, torch, fast, hand • SummonItem Torch of Misty #20532 |
| event\_trade · 25 | Proof of Speed #20379 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Konia_Swiftfoot.lua#L26) Excellent, Mahlin, instrument, signature, wonderful, probably, valuable • SummonItem Maestro's Symphony Page 24 Top #20376 • AddEXP 1000 |
| event\_trade · 30 | Mahlin's Mystical Bongos #20366 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Konia_Swiftfoot.lua#L31) Mahlin's, signature, anyway, bongos, really, can't • SummonItem Maestro's Symphony Page 24 Bottom #20383 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05442

**Kyle Rinlin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Kyle_Rinlin.lua)

NPC candidates 12159

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Kyle_Rinlin.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## I05443

**Lander Billkin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lander_Billkin.lua)

NPC candidates 12166

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lander_Billkin.lua#L7) Temple, Life, paladins, race, talk |

## I05444

**Lempeck Hargrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lempeck_Hargrin.lua)

NPC candidates 12080

**Inputs** · hail / come down / potion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lempeck_Hargrin.lua#L4) \[come down\] · Gree, Don't, close, tings, down, i've · question |
| event\_say · 5 | e.message:findi("come down") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lempeck_Hargrin.lua#L6) \[potion\] · Ever, Qeynos, strength, feeling, potion, since, gone |
| event\_say · 7 | e.message:findi("potion") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lempeck_Hargrin.lua#L8) \[potion is my last chance\] · Temple, Life, Astaed, Wemor, informed, potions, chance, potion, last |
| event\_trade · 16 | Prime Healer Potion #13954 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lempeck_Hargrin.lua#L17) Astaed, Wemor, Rodcet, Nife, madness, nearing, sending, better, donate · request, gratitude • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward Rusty Scythe #13970 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Prime Healer Potion #13955 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Lempeck_Hargrin.lua#L26) Aaaarrrgh, nnnnghhh, fear, kill, late · hunt • attack player.Name • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward none · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05445

**Linaya Sowlin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Linaya_Sowlin.lua)

NPC candidates 12088

**Inputs** · hail / note / unkempt druids / move from the jaggedpine

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Linaya_Sowlin.lua#L13) \[move from the Jaggedpine\] · Plains, Karana, Jaggedpine, especially, patrolled, sparsely, traveler, another · warning, greeting |
| event\_say · 14 | e.message:findi("note") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Linaya_Sowlin.lua#L15) \[Unkempt Druids\] · Unkempt, Druids, Gerael, Woodone, Surefall, Glade, glimpse, chance, spoke, note, read |
| event\_say · 16 | e.message:findi("unkempt druids") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Linaya_Sowlin.lua#L17) Unkempt, Druids, Jaggedpine, whereabouts, learned, rangers, anyone, crazed · hunt |
| event\_say · 18 | e.message:findi("move from the jaggedpine") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Linaya_Sowlin.lua#L19) Jaggedpine, beautiful, farmhouse, inherited, believe, farmer |
| event\_trade · 26 | Flask of Nitrates #13945 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Linaya_Sowlin.lua#L27) \[note / Unkempt Druids\] · Tunare, Unkempt, Druids, merchant, dropped, reading, fellow, nearby · hunt, gratitude • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Surefall Protected Animals #343 10 • Faction Unkempt Druids #324 -30 • Faction Guards of Qeynos #262 10 • AddEXP 500 • GiveCash math.random(10), math.random(10), math.random(10), math.random(10) • spawn2 Draze\_Slashyn · 12181, 0, 0, -8000, -3400, 23, 205.8 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05446

**Maligar** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Maligar.lua)

NPC candidates 12076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Note to Maligar #20368 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Maligar.lua#L10) Hmmm, What's, Baenar, Maligar, Let's, She's, Ooops, Silly, already, wasn't, aware, guess, humor · hunt, conflict, question • spawn2 Maligars\_Enraged\_Doppleganger · 12173, 0, 0, -10909, 1260, 209, 272 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05447

**Maligars Enraged Doppleganger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Maligars_Enraged_Doppleganger.lua)

NPC candidates 12173

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I05448

**Melaara Tenwinds** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua)

NPC candidates 12119

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Melaara_Tenwinds.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05449

**Minda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Minda.lua)

NPC candidates 12084, 12151

**Inputs** · hail / follower of karana / require karana

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Minda.lua#L7) Nice, acquaintance, creatures, careful, plains, towers · warning, greeting |
| event\_say · 8 | e.message:findi("follower of karana") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Minda.lua#L9) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 10 | e.message:findi("require karana") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Minda.lua#L11) Karana, blessings, drinking, chalice, nothing, attain |
| event\_trade · 18 | Full Chalice #12103 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Minda.lua#L19) \[Karana bandits\] · Rainkeeper, Karana, Qeynos, operations, superior, bandits, chalice, getting · gratitude • SummonItem Empty Chalice #12104 • Faction Karana Residents #345 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05450

**Misla McMannus** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Misla_McMannus.lua)

NPC candidates 12094

**Inputs** · hail / pick up the lion meat shipment for Halas \| deliver the lion meat to Halas \| lion meat shipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Misla_McMannus.lua#L8) fishcakes, purchase, scrawny, muscle, frame · greeting |
| event\_say · 9 | e.message:findi("pick up the lion meat shipment for Halas") or e.message:findi("deliver the lion meat to Halas") or e.message:findi("lion meat shipment") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Misla_McMannus.lua#L10) Teria, Danos, Halas, deliver, o'danos, people, meet · request • SummonItem Lion Meat Shipment #13961 |

## I05451

**Mistrana Two Notes** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mistrana_Two_Notes.lua)

NPC candidates 12118

**Inputs** · hail / mail \| deliver \| interested \| qeynos / interested / deliver \| qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mistrana_Two_Notes.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("qeynos") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mistrana_Two_Notes.lua#L6) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 7 | e.message:findi("interested") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mistrana_Two_Notes.lua#L8) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 9 | e.message:findi("deliver") or e.message:findi("qeynos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mistrana_Two_Notes.lua#L10) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Qeynos) #18150 |

## I05452

**Misty Storyswapper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Misty_Storyswapper.lua)

NPC candidates 12100

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Misty_Storyswapper.lua#L3) Nice, Guard, mccluskey, fellow, inform, profit, bard · variable |

## I05453

**Mystik** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mystik.lua)

NPC candidates 12192

**Inputs** · hail / test / ready to start

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | mnk\_pre == 1 → e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mystik.lua#L10) \[test\] · Sign, Acceptance, accomplish, believe, during, strong, asked · directions, question · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mystik.lua#L10) test |
| event\_say · 8>11 | mnk\_pre == 1 → e.message:findi("test") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mystik.lua#L12) \[ready to start\] · accompany, brought, succeed, allies, strong · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mystik.lua#L12) ready, start |
| event\_say · 8>13 | mnk\_pre == 1 → e.message:findi("ready to start") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mystik.lua#L14) common, temper, didnt, sewer, slime • attack player.Name |
| event\_death\_complete · - | — | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Mystik.lua#L25) successful, continue, journey, proven · directions |

## I05454

**Paglan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Paglan.lua)

NPC candidates 12191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 1, 1200000 |
| event\_timer · - | — | depop |
| event\_combat · 11 | e.joined | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Paglan.lua#L12) Raise, guard, talk • signal Frostbite · 12082, 1 • signal Frostbite · 12154, 1 |

## I05455

**Parcil Vinder** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Parcil_Vinder.lua)

NPC candidates 12171

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Parcil_Vinder.lua#L7) Temple, Life, paladins, race, talk |

## I05470

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 9 | level \>= 15 and qglobals.Wayfarer == nil and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/player.lua#L10) Melaara, Tenwinds, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |
| event\_loot · 15 | e.item.ID == 26896 and NPC:HasItem(11430) and NPC:HasItem(14344) and NPC:HasItem(22892) | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/player.lua#L16) Natimbi, destroy, paladin, breath, staff, fled · hunt |

## I05456

**Quegin Hadder** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Quegin_Hadder.lua)

NPC candidates 12164

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Quegin_Hadder.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## I05457

**Renux Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Renux_Herkanor.lua)

NPC candidates 12032

**Inputs** · hail / ruined

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11>12 | not eligible(e) → e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Renux_Herkanor.lua#L13) 55, poisonmaker, practiced, higher, level, rogue |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Renux_Herkanor.lua#L18) \[ruined\] · Master, Hanns's, collection, replace, poison, ruined, stolen · question |
| event\_say · 19 | e.message:findi("ruined") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Renux_Herkanor.lua#L20) Combine, Eyerazzia, Plane, Fear, Grandmaster, Assassin's, Vial, Spirit, Sloth, Crippling, Peptide, Cranial, Cryofrost, Zek · request |
| event\_say · 19>21 | e.message:findi("ruined") → not player:HasItem(17148) and not player:HasItem(24072) and not player:HasItem(24073) | SummonItem Unfilled Box #17148 |
| event\_trade · 28 | eligible(e) and not player:HasItem(24073) and Grandmaster's Box #24072 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Renux_Herkanor.lua#L29) collection, restoring, order, seal · request • SummonItem Grandmaster Assassin's Seal #24073 • AddEXP 200000 • Faction Circle of Unseen Hands #223 20 • Faction Merchants of Qeynos #291 -20 • Faction Corrupt Qeynos Guards #230 20 • Faction Guards of Qeynos #262 -20 • Faction Kane Bayle #273 20 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05458

**Rongol** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Rongol.lua)

NPC candidates 12107

**Inputs** · hail / follower of Karana / blanket / karana bandits

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Rongol.lua#L4) stopping, visitors, acres, fifty, waste |
| event\_say · 5 | e.message:findi("follower of Karana") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Rongol.lua#L6) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 7 | e.message:findi("blanket") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Rongol.lua#L8) Karana, blankets, frequent, blanket, deliver, during · request, directions, gratitude · variable |
| event\_say · 9 | e.message:findi("karana bandits") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Rongol.lua#L10) Karana, Within, Temple, Thunder, Qeynos, Cleric, Gehna, Paladin, Chesgard, spectacles, bounties, bandits, operate, bandit |
| event\_trade · 17 | Temple Blankets #12102 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Rongol.lua#L18) \[Karana bandits\] · Karana, Allow, Qeynos, provisions, protector, bandits, journey, operate · directions, gratitude • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • AddEXP 0 • GiveCash 12, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05459

**Ronly Jogmill** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ronly_Jogmill.lua)

NPC candidates 12170

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ronly_Jogmill.lua#L7) Temple, Life, paladins, race, talk |

## I05460

**Ryshon Hunsti** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ryshon_Hunsti.lua)

NPC candidates 12081

**Inputs** · hail / enlightenment / looking for a sword \| ^what sword%??$ \| sword / power / sword of nobility

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ryshon_Hunsti.lua#L6) \[enlightenment\] · Karanas, enlightenment, brings, seek · directions, greeting, question · variable |
| event\_say · 7 | e.message:findi("enlightenment") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ryshon_Hunsti.lua#L8) \[sword\] · enlightenment, crafted, looking, noble, sword |
| event\_say · 9 | e.message:findi("looking for a sword") or e.message:lower() == "sword" or e.message:lower():match("^what sword%??$") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ryshon_Hunsti.lua#L10) \[power\] · anything, carries, special, friend, unlike |
| event\_say · 11 | e.message:findi("power") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ryshon_Hunsti.lua#L12) \[sword of nobility\] · instrument, themselves, fashioned, nobility, together · directions, question |
| event\_say · 13 | e.message:findi("sword of nobility") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ryshon_Hunsti.lua#L14) Kanthuk, Ogrebane, dwarven, fishing, found, city, i've · request • SummonItem Note to Kanthuk #2416 |

## I05461

**Scary Miller** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Scary_Miller.lua)

NPC candidates 12174

**Inputs** · trick or treat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "shout", 600000 |
| event\_say · 7 | e.message:findi("trick or treat") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Scary_Miller.lua#L8) Here's, unusual, crops • SummonItem pool ? #84091 \| ? #84092 \| ? #84093 \| ? #84090 \| ? #84090 \| ? #84090 \| ? #84090 \| ? #84090 \| ? #84090 \| ? #84090 • update\_task\_activity 500220, 8, 1 |
| event\_timer · 15 | e.timer == "shout" | [L16 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Scary_Miller.lua#L16) Trick, Smell, treat, feet · request |

## I05417

**Shady Bandit** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/%2523Shady_Bandit.lua)

NPC candidates 12185

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ShadyDepop", 1800000 |
| event\_say · 9 | e.message:findi("hail") | attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 20 | e.timer == "ShadyDepop" | depop |

## I05462

**Tarnic McWillows** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tarnic_McWillows.lua)

NPC candidates 12087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Elven Medicine Bag #21987 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tarnic_McWillows.lua#L9) antidote, remember, however, require, someone • SummonItem Antidote of the wind #21988 • AddEXP 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05463

**Tolony Marle** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tolony_Marle.lua)

NPC candidates 12162

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tolony_Marle.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## I05464

**Tukk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tukk.lua)

NPC candidates 12085

**Inputs** · hail / follower of Karana / blanket / karana bandits

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tukk.lua#L4) stopping, visitors, acres, fifty, waste |
| event\_say · 5 | e.message:findi("follower of Karana") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tukk.lua#L6) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 7 | e.message:findi("blanket") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tukk.lua#L8) Karana, blankets, frequent, blanket, deliver, during · request, directions, gratitude · variable |
| event\_say · 9 | e.message:findi("karana bandits") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tukk.lua#L10) Karana, Within, Temple, Thunder, Qeynos, Cleric, Gehna, Paladin, Chesgard, spectacles, bounties, bandits, operate, bandit |
| event\_trade · 17 | Temple Blankets #12102 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Tukk.lua#L18) \[Karana bandits\] · Karana, Allow, Qeynos, provisions, protector, bandits, journey, operate · directions, gratitude • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • AddEXP 0 • GiveCash 12, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05465

**Ulrich McMannus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ulrich_McMannus.lua)

NPC candidates 12092

**Inputs** · hail / searching for the fugitive / tracking prey

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ulrich_McMannus.lua#L3) Feel, mcmannus, yourself, village, welcome, goods · greeting, trade |
| event\_say · 4 | e.message:findi("searching for the fugitive") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ulrich_McMannus.lua#L5) \[tracking prey\] · Searching, Frostbite, tracking, someone, likely, plains, search · directions, question |
| event\_say · 6 | e.message:findi("tracking prey") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Ulrich_McMannus.lua#L7) Frostbite, clothing, recently, anyone, obtain, sweaty · directions |

## I05466

**Vilnius the Small** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua)

NPC candidates 12019

**Inputs** · hail / rump / you / malka \| delayed / delayed / job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L6) bouncing, bounce, search, can't, hills · question · variable |
| event\_say · 7 | e.message:findi("rump") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L8) Shall, pleasure, oblige, start, left, side · question • attack player.Name |
| event\_say · 10 | e.message:findi("you") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L11) Vilnius, Facilitator, Though, facilitate, blessing, somebody, arrange, delayed |
| event\_say · 13 | e.message:findi("malka") and not e.message:findi("delayed") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L14) Malka, Rale, Qeynos, overdue, thieves, trouble, afraid, blade |
| event\_say · 15 | e.message:findi("delayed") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L16) beginning, completed, happened, delayed, missing |
| event\_say · 17 | e.message:findi("job") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L18) Frogloks, Karg, Painbringer, Fleshripper, collector, valuable, distant, kobolds, matched · request, trade, question |
| event\_trade · 25 | Stanos' Pouch #28014 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L26) Malka, acquisition, meantime, expert, indeed, hard · directions, question • AddEXP 1500 |
| event\_trade · 28 | Fleshripper #5411 + Painbringer #5410 + Mithril Two-Handed Sword #5401 + Gigantic Zweihander #5308 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L29) Malka, Right, Robe, Ishva, Shining, Metallic, Oracle, Kedge, Rokyl, collection, extracted, oversized, business, inserted · request, trade • SummonItem Jagged Diamond Dagger #7506 • AddEXP 3000 • GiveCash 0, 0, 100, 20 |
| event\_trade · 34 | Robe of the Ishva #1357 + Robe of the Kedge #1253 + Robe of the Oracle #1354 + Shining Metallic Robes #1360 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L35) Malka, Eyerazzia, Martune, Rapier, Burning, collector, balanced, another, decided, rapiers · variable • SummonItem Cazic Quill #7505 • AddEXP 3000 • GiveCash 0, 0, 200, 15 |
| event\_trade · 40 | Burning Rapier #7041 + Martune Rapier #7509 + Eyerazzia #7508 + Well-Balanced Rapier #7020 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Vilnius_the_Small.lua#L41) Stanos, Herkanor, Anson, Highpass, professional, guarantee, secretive, pleasure, supposed · request, trade, question · variable • SummonItem Stanos' Pouch #28014 • AddEXP 3000 • GiveCash 0, 0, 300, 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05467

**Yiz Pon** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Yiz_Pon.lua)

NPC candidates 12167

**Inputs** · hail / skull / beasts / hyrill \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Yiz_Pon.lua#L7) \[beasts / skull\] · Argh, beasts, pursue, skull, gave, soon · directions |
| event\_say · 8 | e.message:findi("skull") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Yiz_Pon.lua#L9) \[beasts\] · Wun, Toque, location, learned, beasts, found, skull |
| event\_say · 10 | e.message:findi("beasts") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Yiz_Pon.lua#L11) \[Hyrill / Freeport\] · Hyrill, Freeport, Ugh, brother, staying, moving, keep, left · request • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Yiz_Pon.lua#L14) meeeeeee, found • SummonItem Torn Parchment #18010 • AddToHateList NPC, 1 • spawn2 a\_Splitpaw\_assassin · 12182, 0, 0, -15188.57, 1270.43, 68.72, 218 |
| event\_say · 15 | e.message:findi("hyrill") or e.message:findi("freeport") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/Yiz_Pon.lua#L16) moving, keep |

## I05418

**Yuanda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/%2523Yuanda.lua)

NPC candidates 12188

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/%2523Yuanda.lua#L7) Shhh, werewolves, stories, heard, area, loud |
| event\_trade · 17 | Note to Yuanda #15809 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qey2hh1/%2523Yuanda.lua#L18) Geboron, werewolves, attacked, guarding, paladins, getting · directions, question • spawn2 #A\_Snarling\_Werewolf · 12183, 0, 0, xloc -18, yloc -35, zloc, 256 • spawn2 #A\_Snarling\_Werewolf · 12183, 0, 0, xloc +18, yloc -35, zloc, 256 • spawn2 #A\_Snarling\_Werewolf · 12183, 0, 0, xloc -35, yloc +10, zloc+5, 256 • spawn2 #A\_Snarling\_Werewolf · 12183, 0, 0, xloc +35, yloc +10, zloc, 256 • spawn2 #A\_Snarling\_Werewolf · 12184, 0, 0, xloc, yloc +35, zloc, 256 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |


# Steamfont Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a decomposing body](#i06930) · [a female rat](#i06931) · [a minotaur slaver](#i06932) · [Biddliss Sperandu](#i06898) · [Brona Frugrin](#i06903) · [Brynn Tinkerton](#i06904) · [Bugglegupp](#i06905) · [Cargo Clockwork](#i06906) · [Charlotte](#i06907) · [Crusader Swiftmoon](#i06908) · [diseased female rat](#i06933) · [Ennixy Frennor](#i06909) · [Findleznax Grimblewimbus](#i06899) · [Fodin Frugrin](#i06910) · [Forpar Fizfla](#i06911) · [Genda Minyte](#i06912) · [Godbin Strumharp](#i06913) · [Greeble Blacktoe](#i06914) · [Hector the highway bandit](#i06915) · [Inactive Clockwork](#i06916) · [Jerald the highway bandit](#i06917) · [Jogl Doobraugh](#i06918) · [Meldraths Paige](#i06900) · [Metallurgist Mirakzin](#i06919) · [Minotaur Hero](#i06920) · [Minotaur Lord](#i06921) · [minotaur slaver](#i06934) · [Nilit Druzlit](#i06922) · [Phiz Frugrin](#i06923) · [player](#i06935) · [Renaldo the highway bandit](#i06924) · [Renux Herkanor](#i06901) · [Renux Herkanor](#i06925) · [Smith Numden](#i06902) · [Tindo Frugrin](#i06926) · [Watchman Grep](#i06927) · [Yama Twerik](#i06928) · [Yendar Starpyre](#i06929)

## I06930

**a decomposing body** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/a_decomposing_body.lua)

NPC candidates 448203

**Inputs** · hail / yes \| highpass hold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/a_decomposing_body.lua#L5) accordian, continue, possibly, shudders, causing · directions, question |
| event\_say · 6 | e.message:findi("yes") or e.message:findi("highpass hold") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/a_decomposing_body.lua#L7) Hur, excellent, remaining, rejoices, another, dancing · warning, question • spawn2 #Renux\_Herkanor · 448200, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |

## I06931

**a female rat** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/a_female_rat.lua)

NPC candidates 56082, 56103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Vial of Infectious Disease #10262 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/a_female_rat.lua#L8) substance, virulent, becomes, ingests • SummonItem Empty Infectious Vial #10263 • AddEXP 100 • spawn2 diseased\_female\_rat · 56148, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06932

**a minotaur slaver** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/a_minotaur_slaver.lua)

NPC candidates 56023, 56025, 56024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 6 | math.random(0, 99) \>= 94 | unique\_spawn Minotaur\_Hero · 56152, 177, 0, -1294, 1360, -103, 0 |
| event\_death\_complete · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/a_minotaur_slaver.lua#L9) Meldrath, soon · conflict |

## I06898

**Biddliss Sperandu** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Biddliss_Sperandu.lua)

NPC candidates 56181

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Biddliss_Sperandu.lua#L9) clockworks · standing |
| event\_trade · 15 | Note to Biddliss #9831 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Biddliss_Sperandu.lua#L16) Kazen, gleaming, research, zraxthil, combine, however · request, question • SummonItem Gleaming Ore Satchel #9579 |
| event\_trade · 18 | Sealed Ore Satchel #27982 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Biddliss_Sperandu.lua#L19) Maybe, Kazen, Master, destroyed, regards, totally, useless, warmest · request • SummonItem Biddliss's Research Tools #21799 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06903

**Brona Frugrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Brona_Frugrin.lua)

NPC candidates 56114

**Inputs** · hail / duties / evil eyes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Brona_Frugrin.lua#L7) \[duties\] · Steamfont, Mountains, adventuring, interested, becoming, observer, travels · question · variable |
| event\_say · 8 | e.message:findi("duties") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Brona_Frugrin.lua#L9) \[evil eyes\] · Norrath, Say, accomplished, encountered, dimensions, enchanter, crafting · question |
| event\_say · 10 | e.message:findi("evil eyes") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Brona_Frugrin.lua#L11) Evil, Eldritch, Collective, themselves, creatures, dangerous, tinkering, believe · request, gratitude |
| event\_trade · 17 | Evil Eye Lens #10170 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Brona_Frugrin.lua#L18) services, perfect, return, staff, lens · request · variable • SummonItem Staff of the Observers #10171 • AddEXP 100 • Faction King Ak\`Anon #333 15 • Faction Eldritch Collective #245 15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06904

**Brynn Tinkerton** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Brynn_Tinkerton.lua)

Empty file. No dialogue inferred.

## I06905

**Bugglegupp** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Bugglegupp.lua)

NPC candidates 56157

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Bugglegupp.lua#L4) Crakneks, bleed |

## I06906

**Cargo Clockwork** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Cargo_Clockwork.lua)

NPC candidates 56105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "CargoTimer", 5000 |
| event\_signal · - | — | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Cargo_Clockwork.lua#L17) Chuga, Chug |
| event\_signal · - | — | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Cargo_Clockwork.lua#L18) maintenance, requires, unit |
| event\_timer · 23 | eq.get\_data("CargoClockwork") == "" and zone\_time.zone\_hour == 8 | set\_data "CargoClockwork", "1", "H2" • start 177 |
| event\_waypoint\_arrive · 34 | e.wp == 8 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Cargo_Clockwork.lua#L35) kachunk • signal Watchman\_Grep · 56066, 1 |
| event\_waypoint\_arrive · 38 | e.wp == 10 and delivery == 0 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Cargo_Clockwork.lua#L40) Chuga, Chug • [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Cargo_Clockwork.lua#L41) Cargo, Clockwork, chugging, comes, halt • [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Cargo_Clockwork.lua#L45) highway, robbery • spawn2 Hector\_the\_highway\_bandit · bandit1id, 0, 0, 30, -700, -109, 124 • spawn2 Renaldo\_the\_highway\_bandit · bandit2id, 0, 0, 95, -732, -108, 480 • spawn2 Jerald\_the\_highway\_bandit · bandit3id, 0, 0, 53, -615, -107, 226 |
| event\_death\_complete · - | — | stop\_timer "CargoTimer" |
| event\_death\_complete · - | — | signal Hector\_the\_highway\_bandit · bandit1id, 0 |
| event\_death\_complete · - | — | signal Renaldo\_the\_highway\_bandit · bandit2id, 0 |
| event\_death\_complete · - | — | signal Jerald\_the\_highway\_bandit · bandit3id, 0 |

## I06907

**Charlotte** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Charlotte.lua)

NPC candidates 56108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 9 | e.signal == 1 and (NPC.X == -495 or NPC.X == -734) and (NPC.Y == -154 or NPC.Y == 114) | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Charlotte.lua#L10) Beep |
| event\_signal · 11 | e.signal == 2 | start 178 |
| event\_signal · 13 | e.signal == 3 | start 179 |

## I06908

**Crusader Swiftmoon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Crusader_Swiftmoon.lua)

NPC candidates 56150, 448201

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 9 | e.timer == "depop" | stop\_timer "depop" • depop |

## I06933

**diseased female rat** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/diseased_female_rat.lua)

NPC candidates 56148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |

## I06909

**Ennixy Frennor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Ennixy_Frennor.lua)

NPC candidates 56131

**Inputs** · hail / hate be my guide / wormwood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Ennixy_Frennor.lua#L7) Unless, interested, possibly, yourself, gone |
| event\_say · 8 | e.message:findi("hate be my guide") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Ennixy_Frennor.lua#L9) Szorn, Koada, Dal, Kill, possession, koada'dal, mountains, allowing, arrived · hunt, standing, question • unique\_spawn Crusader\_Swiftmoon · 56150, 0, 0, -836, 1385, -110, 256 |
| event\_say · 11 | e.message:findi("wormwood") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Ennixy_Frennor.lua#L12) Wormwood, You're, nevermind, valuable, wasting, alone, leave · standing, question • SummonItem Sprig of Wormwood #10265 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06899

**Findleznax Grimblewimbus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua)

NPC candidates 448045

**Inputs** · hail / line of work / help / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L4) \[line of work  /  help\] · Phew, Say, Findleznax, Something's, Whaddya, swizzle-swaggled, unsuccessfully, authorities, understand, wonderful · directions, warning, question · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L4) line, work • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L4) See source |
| event\_say · 5 | e.message:findi("line of work") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L6) Self-employed, Wayfarer, Mistmoore, connotations, gravedigger', particularly, appreciated, associated · standing, question |
| event\_say · 8 | e.message:findi("help") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L9) digging, thrusts, begins, shovel, earth |
| event\_say · 8>10 | e.message:findi("help") → qglobals\["Fatestealer\_forge"\] == "1" | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L11) Bertoxxulous, Defend, decomposing, shudders, yourself, surface, breaks • spawn2 a\_decomposing\_body · 448203, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_say · 8>13 | e.message:findi("help") → otherwise | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L14) Hmph, There's, Sorry, troubled, digging, nothing, stops, down |
| event\_say · 16 | e.message:findi("favor") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Findleznax_Grimblewimbus.lua#L17) Let's, Stanos, repaying, straight, suggest, change, matter |

## I06910

**Fodin Frugrin** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Fodin_Frugrin.lua)

NPC candidates 56117

**Inputs** · hail / Larkon sent me / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Fodin_Frugrin.lua#L7) Somewhere, concentrate, technology, adventure, sparkling, darkness · greeting, question · variable |
| event\_say · 8>9 | e.message:findi("Larkon sent me") → player:GetFaction(NPC) \<= 4 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Fodin_Frugrin.lua#L10) Abbey, Deep, Musing, Larkon, infected, healers, bitten, filled, livers · request |
| event\_say · 8>11 | e.message:findi("Larkon sent me") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Fodin_Frugrin.lua#L12) Library, Mechanimagica, Professor, Theardor, Larkon, You'll, membership, returning, fetching, infected, minotaur · request, question |
| event\_say · 8 | e.message:findi("Larkon sent me") | SummonItem Air Tight Box #17923 |
| event\_say · 15 | e.message:findi("lens") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Fodin_Frugrin.lua#L16) Spare, Telescope, Lens, Careful, friend, spares, sorry, rare, wait · warning, question • SummonItem Telescope Lens #13277 |

## I06911

**Forpar Fizfla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua)

NPC candidates 56130

**Inputs** · hail / mystical instrument / components / next pieces / one more to go \| one more piece to go

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L10) germs, pesky · variable |
| event\_say · 11 | e.message:findi("mystical instrument") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L12) instruments, components, instrument, building, mystical · request, directions |
| event\_say · 13 | e.message:findi("components") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L14) lycanthrope, instrument, petrified, amalgyms, backbone · request • SummonItem Forpar's Note to Himself #20380 |
| event\_say · 16 | e.message:findi("next pieces") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L17) unbreakable, instrument, possible, together, special · request |
| event\_say · 18 | e.message:findi("one more to go") or e.message:findi("one more piece to go") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L19) Kunark, missing, somehow, strings, dragon, finish · request |
| event\_trade · 25 | Note to Forpar Fizfla #20378 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L26) Vedico, instrument, mystical, another, hope · question • SummonItem Forpar's Note to Himself #20380 |
| event\_trade · 28 | Forpar's Note to Himself #20380 + Kedge Backbone #20524 + Petrified Werewolf Skull #20525 + Amygdalan Tendril #5520 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L29) Wow, someone, didn't, gather, things · request • SummonItem Mystical Lute Head #20535 |
| event\_trade · 31 | White Dragon Scales #11602 + Red Dragon Scales #11622 + Metal Bits #16905 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L32) Wooooooo, wonderful, piece, body, done • SummonItem Mystical Lute Body #20536 |
| event\_trade · 34 | Mystical Lute Head #20535 + Mystical Lute Body #20536 + Undead Dragongut Strings #20526 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Forpar_Fizfla.lua#L35) Goodness, creation, greatest, contain, hardly, myself • SummonItem Mystical Lute #20538 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06912

**Genda Minyte** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Genda_Minyte.lua)

NPC candidates 56134

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Genda_Minyte.lua#L6) Isn't, beautiful, gaze, love · greeting, question |

## I06913

**Godbin Strumharp** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Godbin_Strumharp.lua)

NPC candidates 56119

**Inputs** · mera / sound capture jars

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>5>6 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("mera") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Godbin_Strumharp.lua#L7) \[sound capture jars\] · Mera, Sure, Bright, She's, properly, capture, excited, howling, design · directions, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Godbin_Strumharp.lua#L7) capture, sound, jars |
| event\_say · 3>5>8 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("sound capture jars") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Godbin_Strumharp.lua#L9) Seeing, Mera, inventory, platinum, properly, capture, details · trade |
| event\_trade · 19 | qglobals\["ranger\_epic15\_pre"\] == "9" and platinum 30 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Godbin_Strumharp.lua#L21) Mera, finding, luck • SummonItem ? #62637 |

## I06914

**Greeble Blacktoe** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Greeble_Blacktoe.lua)

NPC candidates 448123

**Inputs** · hail / fancy axe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("hail") | [L5 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Greeble_Blacktoe.lua#L5) Gnome, Greeble, What's, berserker, anything, approach, presence, sumthing · question |
| event\_say · 3>6 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("fancy axe") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Greeble_Blacktoe.lua#L7) Lightning, Core, Seek, discordant, scratching, fergetful, looking, energy · request, directions, question |

## I06915

**Hector the highway bandit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Hector_the_highway_bandit.lua)

NPC candidates 56178, 448197

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Hector_the_highway_bandit.lua#L5) Victory |
| event\_signal · - | — | depop |

## I06916

**Inactive Clockwork** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Inactive_Clockwork.lua)

Empty file. No dialogue inferred.

## I06917

**Jerald the highway bandit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Jerald_the_highway_bandit.lua)

NPC candidates 448199, 56180

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Jerald_the_highway_bandit.lua#L5) tonight |
| event\_signal · - | — | depop |

## I06918

**Jogl Doobraugh** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Jogl_Doobraugh.lua)

NPC candidates 56109

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Jogl_Doobraugh.lua#L7) Hellooo, Jogl, Eldrithch, Collective, Charlotte, Pay, engineer, attack, master, unless, won't · trade, conflict • signal Charlotte · 56108, 1 |
| event\_waypoint\_arrive · 13 | e.wp == 12 | signal Charlotte · 56108, 2 |
| event\_waypoint\_arrive · 15 | e.wp == 18 | signal Charlotte · 56108, 3 |
| event\_trade · 22 | Blackbox XXVIIC #13209 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Jogl_Doobraugh.lua#L23) Hmmm, Drekon, Vebnebber, Gemchoppers, Hall, in-house, merchant, duty, file, logs · request, standing • SummonItem pool Daily Log #18837 \| Daily Log #18838 • Faction Eldritch Collective #245 1 • Faction King Ak\`Anon #333 1 • Faction Gem Choppers #255 1 • Faction Meldrath #287 -1 • Faction The Dead #239 -1 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06900

**Meldraths Paige** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Meldraths_Paige.lua)

Empty file. No dialogue inferred.

## I06919

**Metallurgist Mirakzin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Metallurgist_Mirakzin.lua)

Empty file. No dialogue inferred.

## I06920

**Minotaur Hero** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Minotaur_Hero.lua)

NPC candidates 448196, 56152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Minotaur_Hero.lua#L7) Snort, Meldrath |
| event\_death\_complete · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Minotaur_Hero.lua#L12) Meldrath, soon · conflict |

## I06921

**Minotaur Lord** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Minotaur_Lord.lua)

NPC candidates 448202, 56161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Minotaur_Lord.lua#L4) Qeynos, gladiator, survived, pens · question |
| event\_death\_complete · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Minotaur_Lord.lua#L8) Meldrath, soon · conflict |

## I06934

**minotaur slaver** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/minotaur_slaver.lua)

NPC candidates 56151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 7 | random\_result \>= 94 | unique\_spawn Minotaur\_Hero · 56152, 177, 0, -1294, 1360, -103, 0 |
| event\_death\_complete · 9 | random\_result \>= 88 | unique\_spawn Minotaur\_Lord · 56161, 0, 0, -2179, 1319, -101.2, 0 |
| event\_death\_complete · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/minotaur_slaver.lua#L12) Meldrath, soon · conflict |

## I06922

**Nilit Druzlit** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Nilit_Druzlit.lua)

NPC candidates 56132

**Inputs** · Hail / what creation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Nilit_Druzlit.lua#L6) \[creation\] · Talk, Destroy, creation, whatever, running, parts, keep · hunt, question |
| event\_say · 7 | e.message:findi("what creation") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Nilit_Druzlit.lua#L8) Bah, Nilit's, Anon, attacking, clockwork, ak'anon, destroy, started · hunt, question |

## I06923

**Phiz Frugrin** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Phiz_Frugrin.lua)

NPC candidates 56115

**Inputs** · hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Phiz_Frugrin.lua#L7) friend, meet · greeting |
| event\_say · 8 | e.message:findi("lens") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Phiz_Frugrin.lua#L9) Lenses, dropped, quickly, little, stolen, rogue · directions • SummonItem Filthy Towel #18867 |

## I06935

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4 | NPC:Class() == "Rogue" and e.item.ID == 20909 → qglobals\["Fatestealer\_forge"\] == "1" and qglobals\["rogue\_steam\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "rogue\_steam\_chest", "1", 5, "F" |

## I06924

**Renaldo the highway bandit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Renaldo_the_highway_bandit.lua)

NPC candidates 448198, 56179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Renaldo_the_highway_bandit.lua#L5) belong, servos |
| event\_signal · - | — | depop |

## I06901

**Renux Herkanor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Renux_Herkanor.lua)

NPC candidates 448200

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 5727, NPC.ID |

## I06925

**Renux Herkanor** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Renux_Herkanor.lua)

NPC candidates 56172

**Inputs** · hail / highpass hold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Renux_Herkanor.lua#L6) Father, Hanns, Stanos, important, parchment, trouble, didn't, expect · directions, question |
| event\_say · 7 | e.message:findi("highpass hold") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Renux_Herkanor.lua#L8) Excellent, Stanos, Can't, another, however, warning, live, meet · warning, question • attack player.Name |
| event\_death\_complete · - | — | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Renux_Herkanor.lua#L14) Hanns, Father, always, tried, hell, love, save |

## I06902

**Smith Numden** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/%2523Smith_Numden.lua)

Empty file. No dialogue inferred.

## I06926

**Tindo Frugrin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Tindo_Frugrin.lua)

NPC candidates 56116

**Inputs** · Hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Tindo_Frugrin.lua#L6) Tindo, Frugrin, Eldritch, Collective, observer, face · greeting |
| event\_say · 7 | e.message:findi("lens") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Tindo_Frugrin.lua#L8) Bidl, Frugrin, Kelethin, observation, brother, holding, problem, forest |

## I06927

**Watchman Grep** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Watchman_Grep.lua)

NPC candidates 56066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Watchman_Grep.lua#L9) clockwork, glorious, machine, cargo |
| event\_signal · - | — | signal Cargo\_Clockwork · 56105, 1 |

## I06928

**Yama Twerik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yama_Twerik.lua)

Empty file. No dialogue inferred.

## I06929

**Yendar Starpyre** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua)

NPC candidates 56012

**Inputs** · hail / eldreth sent me / translate / key / book of souls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua#L9) isolation, traveler, instead, seeking, chance · greeting |
| event\_say · 10 | e.message:findi("eldreth sent me") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua#L11) Eldreth, Erudite, rather, shabby, dealt, past · question |
| event\_say · 12 | e.message:findi("translate") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua#L13) Eder, Teir, Dal, translate, teir'dal, written, likely, happy |
| event\_say · 14 | e.message:findi("key") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua#L15) Plane, Hate, Innoruuk, Book, Souls, minions, called, dwell, tome |
| event\_say · 16 | e.message:findi("book of souls") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua#L17) Book, Souls, Innoruuk, Maestro, Rancor, non-detection, practitioner, experienced, translation, chronicles · request, question |
| event\_trade · 23 | Scribbled Parchment #28053 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua#L24) High, Priesthood, Innoruuk, challenge, language, written, indeed, unlock · request • AddEXP 500 • SummonItem Tattered Parchment #28055 |
| event\_trade · 28 | Tattered Parchment #28055 + Book of Souls #28016 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfont/Yendar_Starpyre.lua#L33) Aha, Translated, Best, understand, described, fiendish, involved, recorded · request, standing • spawn2 Renux\_Herkanor · 56172, 0, 0, x - 10, y + 10, z, h • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |


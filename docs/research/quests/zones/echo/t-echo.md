# Echo Caverns · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Haven Defender](#t00764) · [a scound](#t00765) · [a wormspore](#t00766) · [Amscray the Historian](#t00696) · [an archer](#t00767) · [an assassin protector](#t00768) · [an outcast mutant](#t00769) · [Blademaster Kelsitch](#t00697) · [Bowmaster Staniel](#t00698) · [Court Jester](#t00699) · [Court Sage](#t00700) · [Crates the Philosopher](#t00701) · [Crazy Pete](#t00702) · [Crew Chief Doyle](#t00703) · [Crew Chief Grinn](#t00704) · [Crew Chief Tarin](#t00705) · [Crewman Pete](#t00706) · [Defender Antorin](#t00707) · [Defender Birk](#t00708) · [Defender Oram](#t00709) · [Defender Pauls](#t00710) · [Defender Siltan](#t00711) · [Defender Siman](#t00712) · [Defender Stavros](#t00713) · [Defender Urik](#t00714) · [Drible Telakeri](#t00715) · [Duke Norfin](#t00716) · [Engineer Palin](#t00717) · [Falos Ginranes](#t00718) · [General Jared Blaystich](#t00719) · [Guard Alfast](#t00720) · [Guard Cyren](#t00721) · [Guard Mirick](#t00722) · [Guard Tork](#t00723) · [Harold the Herald](#t00724) · [Horoal Deathdealer](#t00725) · [Jake the Shoveler](#t00726) · [Kacheoa Dariwlan](#t00727) · [King Grery of Above](#t00728) · [Lieutenant Arathur](#t00729) · [Lineol Teropalig](#t00730) · [Marshall Galeron](#t00731) · [Master Assassin Prasor](#t00732) · [Master Celerik](#t00733) · [Master Nochtar](#t00734) · [Master Wirgus](#t00735) · [Master Yurian](#t00736) · [Miner Buritch](#t00737) · [Miner Corin](#t00738) · [Miner Dirkins](#t00739) · [Miner Neville](#t00740) · [Miner Perrin](#t00741) · [Miner Skorn](#t00742) · [Miner Tager](#t00743) · [Miner Zelitz](#t00744) · [Murph Cobblestone](#t00695) · [Nightmaster Kelador](#t00745) · [Olowakn Telrok](#t00746) · [Pelinor the Arms Merchant](#t00747) · [Priestess Tarafol](#t00748) · [Pugidlar Vermot](#t00749) · [Rasl Lerosac](#t00750) · [Ronald the Shoveler](#t00751) · [Royal Guardian of Above](#t00752) · [Royal Guardian of Below](#t00753) · [Saerlsam Monrols](#t00754) · [Scound Dralin](#t00755) · [Scound Trevor](#t00756) · [script init](#t00771) · [Solsain Paslinor](#t00757) · [thoughthorror](#t00770) · [Trace the Tinker](#t00758) · [Trademaster Korvesh](#t00759) · [Trainee Barkis](#t00760) · [Trainee Durvich](#t00761) · [Trainee Kelwyn](#t00762) · [Trainee Robert](#t00763)

## T00764

**a Haven Defender** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/a_Haven_Defender.lua)

NPC candidates 153035

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/a_Haven_Defender.lua#L3) underbulks, careful, aren't, broke, mines · warning · variable |

## T00765

**a scound** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/a_scound.lua)

NPC candidates 153076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/a_scound.lua#L4) Better, close, watch, step |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/a_scound.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00766

**a wormspore** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/a_wormspore.lua)

NPC candidates 153191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 35, ez + 35 |
| event\_enter · - | — | CastSpell 2985, player.ID |

## T00696

**Amscray the Historian** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua)

NPC candidates 153046

**Inputs** · hail / learn / kingdom of above / kingdom of below / humble beginnings / worked it all out / promised land / gate to luclin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L3) \[learn\] · wonderful, kingdoms, history, student, learn · question |
| event\_say · 4 | e.message:findi("learn") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L5) \[Kingdom of Above / Kingdom of Below. / humble beginnings.\] · Kingdoms, Above, Below, Kingdom, beginnings, humble, learn, hear |
| event\_say · 6 | e.message:findi("kingdom of above") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L7) Kingdom, Above, Luclin, King, Grery, Norath, enlightened, immediately, discovered, importance, prophecies · directions |
| event\_say · 6>8 | e.message:findi("kingdom of above") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(153073) | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L9) King, Gromklin, Kingdom, Below, convincing, arguments, counter, course • [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L10) \[worked it all out\] · True, disagreement, everything, ourselves, wonderful, fighting |
| event\_say · 12 | e.message:findi("kingdom of below") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L13) Kingdom, Below, King, Grery, Gromklin, Above, Luclin, Norath, Therefore, everything, rightfully, correctly, discovery, prophecy · question |
| event\_say · 12>14 | e.message:findi("kingdom of below") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(153073) | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L15) King, Grery, Kingdom, Above, specifically, prophecies, recognized, promised, universe · question • [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L16) \[worked it all out\] · True, disagreement, everything, ourselves, wonderful, fighting |
| event\_say · 18 | e.message:findi("humble beginnings") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L19) \[promised lands.\] · Long, Akanon, Gnomes, frustrated, bickering, greatness, ourselves, religious · directions, standing |
| event\_say · 20 | e.message:findi("worked it all out") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L21) Kingdom, Above, Below, Crates, Kingdoms, Long, King, Grery, Gromklin, philosophies, constantly, convincing, peacefully, prophecies |
| event\_say · 22 | e.message:findi("promised land") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L23) \[gate to Luclin\] · Combine, Empire, Luclin, assistance, controlled, possession, beginning, greatness · directions |
| event\_say · 24 | e.message:findi("gate to luclin") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Amscray_the_Historian.lua#L25) Luclin, Ever, controlling, discovered, carefully, continue, promised · directions |

## T00767

**an archer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_archer.lua)

NPC candidates 153047

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_archer.lua#L4) Bug, watch |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_archer.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00768

**an assassin protector** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_assassin_protector.lua)

NPC candidates 153094

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_assassin_protector.lua#L4) Stand, snarls, hands, keep |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_assassin_protector.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00769

**an outcast mutant** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_outcast_mutant.lua)

NPC candidates 153032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/an_outcast_mutant.lua#L3) least, peace, won't, i've, kind · conflict, question |

## T00697

**Blademaster Kelsitch** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Blademaster_Kelsitch.lua)

NPC candidates 153103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Blademaster_Kelsitch.lua#L4) Duke, Norfin, Stand, motivate, properly, control, dummies, better · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Blademaster_Kelsitch.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00698

**Bowmaster Staniel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Bowmaster_Staniel.lua)

NPC candidates 153107

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Bowmaster_Staniel.lua#L4) trainee, others, stand · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Bowmaster_Staniel.lua#L6) slightest, scounds, reason, call, head · request |

## T00699

**Court Jester** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Court_Jester.lua)

NPC candidates 153031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Court_Jester.lua#L3) Above, Below, either, matter, truly, rule · question |

## T00700

**Court Sage** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Court_Sage.lua)

NPC candidates 153055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Court_Sage.lua#L3) little, later, busy, chat · variable |

## T00701

**Crates the Philosopher** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crates_the_Philosopher.lua)

NPC candidates 153073

**Inputs** · hail / kingdom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crates_the_Philosopher.lua#L3) Kingdoms, Above, Below, discuss, merits · question · variable |
| event\_say · 4 | e.message:findi("kingdom") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crates_the_Philosopher.lua#L5) Amscray, philosophies, glorious, universe, caverns, discuss · question |

## T00702

**Crazy Pete** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crazy_Pete.lua)

NPC candidates 153043

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crazy_Pete.lua#L3) mushrooms, nurture, protect, save |

## T00703

**Crew Chief Doyle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crew_Chief_Doyle.lua)

NPC candidates 153061

**Inputs** · hail / happen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crew_Chief_Doyle.lua#L3) Arggh, schedule, starting, believe, happens, ahead · question |
| event\_say · 4 | e.message:findi("happen") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crew_Chief_Doyle.lua#L5) Durin, Nasty, burrowers, delivery, evacuate, fissure, routine · trade |

## T00704

**Crew Chief Grinn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crew_Chief_Grinn.lua)

NPC candidates 153070

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crew_Chief_Grinn.lua#L3) Can't, yammerin', we're, busy, don' · question |

## T00705

**Crew Chief Tarin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crew_Chief_Tarin.lua)

NPC candidates 153071

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crew_Chief_Tarin.lua#L3) chitchattin', why'n't, yerself, nstead, grab · question |

## T00706

**Crewman Pete** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crewman_Pete.lua)

NPC candidates 153134

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Crewman_Pete.lua#L3) Sorry, underbulks, breakin', chitchat, schedule, behind |

## T00707

**Defender Antorin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Antorin.lua)

NPC candidates 153112

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Antorin.lua#L3) Excellent, brought, tonight, winning, plenty, streak · conflict |

## T00708

**Defender Birk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Birk.lua)

NPC candidates 153060

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Birk.lua#L3) Halt, underbulk, wouldn't, further, proceed, broken · variable |

## T00709

**Defender Oram** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Oram.lua)

NPC candidates 153077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Oram.lua#L3) Unless, afflictions, degenerate, outsiders, careful, beyond · request, warning, greeting · variable |

## T00710

**Defender Pauls** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Pauls.lua)

NPC candidates 153111

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Pauls.lua#L3) Argh, Even, anymore, blasted, caverns, getting, boring |

## T00711

**Defender Siltan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Siltan.lua)

NPC candidates 153110

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Siltan.lua#L3) little, money, game, join, lose · question · variable |

## T00712

**Defender Siman** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Siman.lua)

NPC candidates 153058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Siman.lua#L3) Underbulks, swarming, digging, dwarves, walls, came · question |

## T00713

**Defender Stavros** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Stavros.lua)

NPC candidates 153054

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Stavros.lua#L3) Shadow, Haven, Everything, commission, smuggle, better, trying, catch |

## T00714

**Defender Urik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Urik.lua)

NPC candidates 153053

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Defender_Urik.lua#L3) Shadow, Haven, undesirables, residence, wandering, yourself, caverns · greeting · variable |

## T00715

**Drible Telakeri** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Drible_Telakeri.lua)

NPC candidates 153080

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Drible_Telakeri.lua#L4) Try, tasties, finest, i've |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Drible_Telakeri.lua#L6) slightest, scounds, reason, call, head · request |

## T00716

**Duke Norfin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Duke_Norfin.lua)

NPC candidates 153101

**Inputs** · hail / situation / work / destination

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Duke_Norfin.lua#L6) sympathetic, trustworthy, additional, determine, situation · directions, greeting · variable |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("situation") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Duke_Norfin.lua#L8) Houses, Shadow, Haven, Trade, Commission, understand, continue, blasted, consent, trading |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("work") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Duke_Norfin.lua#L10) Excellent, Keeps, Defenders, destination, deliveries, changing, guessing, reaching |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= -100 → e.message:findi("destination") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Duke_Norfin.lua#L12) Katta, Castellum, Jarin, Lorean, Report, Better, important, business, official, shipment, courier · request • SummonCursorItem Note to Jarin #19841 |
| event\_say · 15 | otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Duke_Norfin.lua#L16) Try, carefully, wandering, anything, watching, nerve |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= -100 and Smuggled Goods #19840 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Duke_Norfin.lua#L24) Excellent, delivered, shipment, another, anxious, collect · request • Faction Haven Smugglers #1542 25 • Faction Lake Recondite Bandits #1559 2 • Faction House of Fordel #1510 -12 • Faction House of Midst #1511 -12 • Faction House of Stout #1512 -12 • QuestReward none · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00717

**Engineer Palin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Engineer_Palin.lua)

NPC candidates 153050

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Engineer_Palin.lua#L3) Ever, direction, fallin', behind, damned, minin' · directions, question |

## T00718

**Falos Ginranes** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Falos_Ginranes.lua)

NPC candidates 153087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Falos_Ginranes.lua#L4) darkness, contain, focused, knights, scrolls · standing |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Falos_Ginranes.lua#L6) slightest, scounds, reason, call, head · request |

## T00719

**General Jared Blaystich** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/General_Jared_Blaystich.lua)

NPC candidates 153095

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/General_Jared_Blaystich.lua#L4) Leave, distracted, work · standing |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/General_Jared_Blaystich.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00720

**Guard Alfast** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Alfast.lua)

NPC candidates 153027

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Alfast.lua#L3) King, Grery, audience, politely, kingdom, watches, gnome |

## T00721

**Guard Cyren** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Cyren.lua)

NPC candidates 153023

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Cyren.lua#L3) Kingdom, Above, welcome · greeting · variable |

## T00722

**Guard Mirick** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Mirick.lua)

NPC candidates 153028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Mirick.lua#L3) Proceed, King, Gromklin's, manners, lesson, throne, teach, i'll |

## T00723

**Guard Tork** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Tork.lua)

NPC candidates 153024

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Guard_Tork.lua#L3) Kingdom, Below, welcome · greeting · variable |

## T00724

**Harold the Herald** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Harold_the_Herald.lua)

NPC candidates 153034

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Harold_the_Herald.lua#L3) audience, glorious, wishes, kings · greeting · variable |

## T00725

**Horoal Deathdealer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Horoal_Deathdealer.lua)

NPC candidates 153088

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Horoal_Deathdealer.lua#L4) necromancy, spells, carry, glean, arts · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Horoal_Deathdealer.lua#L6) slightest, scounds, reason, call, head · request |

## T00726

**Jake the Shoveler** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Jake_the_Shoveler.lua)

NPC candidates 153062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Jake_the_Shoveler.lua#L3) There's, satisfyin', loadin', nothin', days, haul |

## T00727

**Kacheoa Dariwlan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Kacheoa_Dariwlan.lua)

NPC candidates 153081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Kacheoa_Dariwlan.lua#L4) Quills, Parchment, research, needs, taken, care · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Kacheoa_Dariwlan.lua#L6) slightest, scounds, reason, call, head · request |

## T00728

**King Grery of Above** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/King_Grery_of_Above.lua)

NPC candidates 153021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/King_Grery_of_Above.lua#L3) Court, Sage, attention, immediate, important, signaling, subjects · variable |

## T00729

**Lieutenant Arathur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Lieutenant_Arathur.lua)

NPC candidates 153120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Lieutenant_Arathur.lua#L3) Haven, Defenders, protection, caverns, trouble, deeper, won't · variable |

## T00730

**Lineol Teropalig** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Lineol_Teropalig.lua)

NPC candidates 153079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Lineol_Teropalig.lua#L4) inclined, willing, happen, priest, death · conflict, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Lineol_Teropalig.lua#L6) slightest, scounds, reason, call, head · request |

## T00731

**Marshall Galeron** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Marshall_Galeron.lua)

NPC candidates 153102

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Marshall_Galeron.lua#L4) instructors, training, best · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Marshall_Galeron.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00732

**Master Assassin Prasor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Assassin_Prasor.lua)

NPC candidates 153100

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Assassin_Prasor.lua#L4) sharpening, slightly, smirking, skills, blade · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Assassin_Prasor.lua#L6) slightest, scounds, reason, call, head · request |

## T00733

**Master Celerik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Celerik.lua)

NPC candidates 153098

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Celerik.lua#L4) Wizardly, wasting, follow, teach, arts, stop |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Celerik.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00734

**Master Nochtar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Nochtar.lua)

NPC candidates 153099

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Nochtar.lua#L4) Leave, practitioner, presence, arts, dark · standing |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Nochtar.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00735

**Master Wirgus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Wirgus.lua)

NPC candidates 153096

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Wirgus.lua#L4) Enchanters, horizons, bounds, expand, mind, open |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Wirgus.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00736

**Master Yurian** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Yurian.lua)

NPC candidates 153097

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Yurian.lua#L4) Magician, stature, belies, worthy, power, small · standing |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Master_Yurian.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00737

**Miner Buritch** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Buritch.lua)

NPC candidates 153067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Buritch.lua#L3) Where's, gonna, pick · question |

## T00738

**Miner Corin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Corin.lua)

NPC candidates 153064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Corin.lua#L3) slackin', already, catches, behind, quota |

## T00739

**Miner Dirkins** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Dirkins.lua)

NPC candidates 153059

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Dirkins.lua#L3) Ach, Daven, underbulks, beating, pouring, barely, groans |

## T00740

**Miner Neville** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Neville.lua)

NPC candidates 153069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Neville.lua#L3) Whew, catchin', diggin', breath, boss, i'll |

## T00741

**Miner Perrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Perrin.lua)

NPC candidates 153063

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Perrin.lua#L3) harder, can't, goals, meet, we'd |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(153070) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Perrin.lua#L5) What's, Perrin, work · question |

## T00742

**Miner Skorn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Skorn.lua)

NPC candidates 153065

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Skorn.lua#L3) digging, quitin', looks · question |

## T00743

**Miner Tager** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Tager.lua)

NPC candidates 153068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Tager.lua#L3) incoherent, continues, grumbles |

## T00744

**Miner Zelitz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Zelitz.lua)

NPC candidates 153066

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Miner_Zelitz.lua#L3) wastin', needed, break · request, question |

## T00695

**Murph Cobblestone** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/%23Murph_Cobblestone.lua)

NPC candidates 153130

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/%23Murph_Cobblestone.lua#L3) guess, won't, i'll, send, wait · directions, question |

## T00745

**Nightmaster Kelador** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Nightmaster_Kelador.lua)

NPC candidates 153091

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Nightmaster_Kelador.lua#L4) foolish, unknown, venture, assist, former · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Nightmaster_Kelador.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00746

**Olowakn Telrok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Olowakn_Telrok.lua)

NPC candidates 153085

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Olowakn_Telrok.lua#L4) concoctions, inopportune, special', wouldn't, finest |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Olowakn_Telrok.lua#L6) slightest, scounds, reason, call, head · request |

## T00747

**Pelinor the Arms Merchant** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Pelinor_the_Arms_Merchant.lua)

NPC candidates 153106

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Pelinor_the_Arms_Merchant.lua#L4) Fordel, craftsmanship, collection, acquired, weapons, whole · directions, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Pelinor_the_Arms_Merchant.lua#L6) slightest, scounds, reason, call, head · request |

## T00748

**Priestess Tarafol** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua)

NPC candidates 153039

**Inputs** · hail / cure / help / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L5) afflictions, suffering, anything, forsaken, whatever · directions |
| event\_say · 6>7 | e.message:findi("cure") → player:GetFactionValue(NPC) \>= -100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L8) horrible, immunity, inflicts, stricken, believe · conflict |
| event\_say · 6>9 | e.message:findi("cure") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L10) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("help") → player:GetFactionValue(NPC) \>= -100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L14) Luclin, appreciative, compounds, curative, possible, collect · request, question |
| event\_say · 12>15 | e.message:findi("help") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18>19 | e.message:findi("collect") → player:GetFactionValue(NPC) \>= -100 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L20) Underbulk, Bile, Razorfungus, Spores, Saprophyte, ingredients, assisting, acquired, systems, cavern · request, directions, gratitude |
| event\_say · 18>21 | e.message:findi("collect") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L22) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= -100 and Underbulk Bile #32403 + Razor Fungus Spores #32510 + Saprophyte Spores #19836 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Priestess_Tarafol.lua#L31) gratitude, people, trying, token, cure · request, directions, gratitude • QuestReward Tarafol's Pendant #19842 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00749

**Pugidlar Vermot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Pugidlar_Vermot.lua)

NPC candidates 153084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Pugidlar_Vermot.lua#L4) Looking, Check, baubles, pretty, wares · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Pugidlar_Vermot.lua#L6) slightest, scounds, reason, call, head · request |

## T00750

**Rasl Lerosac** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Rasl_Lerosac.lua)

NPC candidates 153082

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Rasl_Lerosac.lua#L4) Everyone, eventually, surviving, supplies, caverns, always |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Rasl_Lerosac.lua#L6) slightest, scounds, reason, call, head · request |

## T00751

**Ronald the Shoveler** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Ronald_the_Shoveler.lua)

NPC candidates 153048

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Ronald_the_Shoveler.lua#L3) produce, bosses, death, happy, swear · conflict |

## T00752

**Royal Guardian of Above** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Royal_Guardian_of_Above.lua)

NPC candidates 153051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Royal_Guardian_of_Above.lua#L3) King, Above, life |

## T00753

**Royal Guardian of Below** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Royal_Guardian_of_Below.lua)

NPC candidates 153056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Royal_Guardian_of_Below.lua#L3) King, Below, life |

## T00754

**Saerlsam Monrols** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Saerlsam_Monrols.lua)

NPC candidates 153086

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Saerlsam_Monrols.lua#L4) parched, throat, cure · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Saerlsam_Monrols.lua#L6) slightest, scounds, reason, call, head · request |

## T00755

**Scound Dralin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Scound_Dralin.lua)

NPC candidates 153074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Scound_Dralin.lua#L4) slightly, glares, shakes, head |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Scound_Dralin.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00756

**Scound Trevor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Scound_Trevor.lua)

NPC candidates 153075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Scound_Trevor.lua#L4) Duke, disturbed, upstairs, doesn't, trivial, things |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Scound_Trevor.lua#L6) Try, carefully, wandering, anything, watching, nerve |

## T00771

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "thoughthorror" |

## T00757

**Solsain Paslinor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Solsain_Paslinor.lua)

NPC candidates 153083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Solsain_Paslinor.lua#L4) Check, Luclin, beauties, finest, gems · directions |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Solsain_Paslinor.lua#L6) slightest, scounds, reason, call, head · request |

## T00770

**thoughthorror** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/encounters/thoughthorror.lua)

NPC candidates 153181, 153004, 153002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| HorrorSpawn · - | — | set\_timer "Horror", math.random(9000000,12600000) |
| HorrorSpawnTimer · 8 | e.timer == "Horror" | spawn2 #a\_thought\_horror · 153004, 0, 0, 1107, -450, 130, 64 • set\_timer "Horror", math.random(9000000,12600000) |
| ThoughtHorrorSpawn · - | — | set\_timer "move", 10000 |
| ThoughtHorrorSpawnTimer · 19 | e.timer == "move" | stop\_timer "move" • set\_timer "lecture", 16000 • move\_to 1196, -485, 134, 157, true |
| ThoughtHorrorSpawnTimer · 23>25 | e.timer == "lecture" → lecture == 1 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/encounters/thoughthorror.lua#L26) Fools, playthings, destroyed, pathetic, tingling, booming · question |
| ThoughtHorrorSpawnTimer · 23>27 | e.timer == "lecture" → lecture == 2 | [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/encounters/thoughthorror.lua#L28) taskmaster's, sensation, followed, precious, tendrils · directions |
| ThoughtHorrorSpawnTimer · 23>29 | e.timer == "lecture" → lecture == 3 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/encounters/thoughthorror.lua#L30) Iksar, forgiveness, sculptures, serpent's, covering, flickers |
| ThoughtHorrorSpawnTimer · 23>31 | e.timer == "lecture" → lecture == 4 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/encounters/thoughthorror.lua#L32) Reanimating, Yesss, Beautiful, decomposing, convincing, mindlessly, themselves, understand · question |
| ThoughtHorrorSpawnTimer · 23>33 | e.timer == "lecture" → lecture == 5 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/encounters/thoughthorror.lua#L34) Interesting, Whether, Xilniov, replacements, strengthens, fleshlings, playthings, resistance • stop\_timer "lecture" • spawn2 #Xilniov · 153002, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| XilniovSpawn · - | — | set\_timer "depop", 720000 |
| XilniovTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "thoughthorror" Event.spawn 153181 HorrorSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "thoughthorror" Event.timer 153181 HorrorSpawnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "thoughthorror" Event.spawn 153004 ThoughtHorrorSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "thoughthorror" Event.timer 153004 ThoughtHorrorSpawnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "thoughthorror" Event.spawn 153002 XilniovSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "thoughthorror" Event.timer 153002 XilniovTimer |
| event\_encounter\_load · - | — | register\_npc\_event "thoughthorror" Event.combat 153002 XilniovCombat |

## T00758

**Trace the Tinker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trace_the_Tinker.lua)

NPC candidates 153114

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trace_the_Tinker.lua#L3) tinkering, interest, supplies, amazing, things · question · variable |

## T00759

**Trademaster Korvesh** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trademaster_Korvesh.lua)

NPC candidates 153093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trademaster_Korvesh.lua#L4) Heehee, Duke, Norfin, eventually, controls, course, humor, known |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trademaster_Korvesh.lua#L6) slightest, scounds, reason, call, head · request |

## T00760

**Trainee Barkis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Barkis.lua)

NPC candidates 153104

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Barkis.lua#L4) Argh, Kelsitch, Nothing, Marshall, Galeron, accurate, watching, pleases, driver, wasn't |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Barkis.lua#L6) slightest, scounds, reason, call, head · request |

## T00761

**Trainee Durvich** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Durvich.lua)

NPC candidates 153105

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Durvich.lua#L4) skilled, handle, knives, little, blade · request |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Durvich.lua#L6) slightest, scounds, reason, call, head · request |

## T00762

**Trainee Kelwyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Kelwyn.lua)

NPC candidates 153109

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Kelwyn.lua#L4) Shh, Bowmaster, Staniel, listen, trying |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Kelwyn.lua#L6) slightest, scounds, reason, call, head · request |

## T00763

**Trainee Robert** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Robert.lua)

NPC candidates 153108

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Robert.lua#L4) Pay, Bowmaster, Staniel, attention, archer, close, best, he's · trade |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/echo/Trainee_Robert.lua#L6) slightest, scounds, reason, call, head · request |


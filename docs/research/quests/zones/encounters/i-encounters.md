# encounters · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a goblins escort](#i01465) · [a halflings greed](#i01466) · [acm](#i01467) · [amv](#i01468) · [an end to the storms](#i01469) · [animated statue plans](#i01470) · [area emotes](#i01471) · [augs](#i01472) · [battlemaster](#i01473) · [behind closed doors](#i01474) · [berserkerepic 1 5](#i01475) · [Bert](#i01460) · [best laid plans](#i01476) · [bloodfeaster](#i01477) · [Carp](#i01461) · [champ](#i01478) · [circle of drakes](#i01479) · [cloaked](#i01480) · [clues](#i01481) · [cragbeasts](#i01482) · [death comes swiftly](#i01483) · [diving for lavarocks](#i01484) · [dragons egg](#i01485) · [drake eggs](#i01486) · [druid 1 5](#i01487) · [emoush](#i01488) · [execution](#i01489) · [fanning the flames](#i01490) · [forbins elixir](#i01491) · [gaz](#i01492) · [ghosts](#i01493) · [goblin dojo](#i01494) · [goblins](#i01495) · [grounding the drakes](#i01496) · [guardian of the sands](#i01497) · [guke](#i01498) · [gukg](#i01499) · [hanvar](#i01500) · [have note will travel](#i01501) · [highpriest](#i01502) · [history of the isle](#i01503) · [holy hour](#i01504) · [house of the autumn rose](#i01505) · [iip](#i01506) · [in the shadows](#i01507) · [infested](#i01508) · [inny](#i01509) · [jelvan](#i01510) · [keeper](#i01511) · [keldovan](#i01512) · [kelekdrix](#i01513) · [kessdonas perch](#i01514) · [king](#i01515) · [lair unguarded](#i01516) · [lavaspinner hunting](#i01517) · [lavaspinners locals](#i01518) · [lost comrades](#i01519) · [maestro](#i01520) · [mageepic 1 5](#i01521) · [maidens](#i01522) · [Mask of the Hidden](#i01462) · [Misty](#i01463) · [mmcc](#i01523) · [motg](#i01524) · [mpg adaptation](#i01525) · [mpg corruption](#i01526) · [mpg destruction](#i01527) · [mpg efficiency](#i01528) · [mpg endurance](#i01529) · [mpg fear](#i01530) · [mpg foresight](#i01531) · [mpg hate](#i01532) · [mpg ingenuity](#i01533) · [mpg specialization](#i01534) · [mpg subversion](#i01535) · [mpg weaponry](#i01536) · [mujaki](#i01537) · [noqufiel](#i01538) · [omm](#i01539) · [paladin epic](#i01540) · [perseverance](#i01541) · [pkk](#i01542) · [plunder the hoard](#i01543) · [prt](#i01544) · [pxk](#i01545) · [queen](#i01546) · [raiders](#i01547) · [ranger 1 5](#i01548) · [ranger 2 0](#i01549) · [redwing](#i01550) · [ring war](#i01551) · [Rings](#i01464) · [rival party](#i01552) · [rivals](#i01553) · [rogue 1 5](#i01554) · [rujd](#i01555) · [rujg](#i01556) · [rztw event](#i01557) · [scales of justice](#i01558) · [scions of thundercrest](#i01559) · [scrap metal](#i01560) · [sharalla](#i01561) · [sickness of the spirit](#i01562) · [simple task](#i01563) · [skeletons](#i01564) · [sludge](#i01565) · [spiders eye](#i01566) · [splitting the storm](#i01567) · [stonemites](#i01568) · [storm dragon scales](#i01569) · [storming the goblin palace](#i01570) · [sudden tremors](#i01571) · [summoners](#i01572) · [takc](#i01573) · [tallon event](#i01574) · [tea for thy master](#i01575) · [the creator](#i01576) · [the curse of jurek](#i01577) · [the drake menace](#i01578) · [the gilded scroll](#i01579) · [throes of contagion](#i01580) · [tiorpat](#i01581) · [tmcv](#i01582) · [tools](#i01583) · [totd](#i01584) · [tracking the kirin](#i01585) · [trumpy](#i01586) · [ture](#i01587) · [vallon event](#i01588) · [vesthon](#i01589) · [volkaras bite](#i01590) · [vxed](#i01591) · [war](#i01592) · [web of lies](#i01593) · [zmkp](#i01594) · [zmmd](#i01595) · [zmsb](#i01596) · [zmyv](#i01597)

## I01465

**a goblins escort** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua)

NPC candidates 342133

**Inputs** · hail / ready / move / plunge / time

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| aggro\_near · 12>15 | not goblin:IsEngaged() and goblin:GetEntityVariable("active") → npc.NPCFactionID ~= goblin.NPCFactionID and goblin:CalculateDistance(npc.X, npc.Y, npc.Z) \< npc.AggroRange | AddToHateList npc |
| respond\_wrong\_state · 31 | state ~= required\_state or npc:GetEntityVariable("active") | [L32 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L32) talking, trusts, says · variable |
| higglin\_say · 39 | e.message:findi("hail") | [L40 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L40) \[ready\] · Higglin, Diggerchop, Hours, That's, whatever, someone, traitor, waiting, listen · question |
| higglin\_say · 41 | e.message:findi("ready") | [L42 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L42) Higglin, Diggerchop, Okay, close, gonna, hurt, it's, says |
| higglin\_say · 41>43 | e.message:findi("ready") → not NPC:GetEntityVariable("active") | unique\_spawn npc\_id.apprentice, 0, 0, -290.0, 616.0, 4.0, 130.0 • SetEntityVariable "active", tostring(speak.higglin) • MoveTo -268.25, 620.25, 2.5, 388.0, true |
| higglin\_tick · - | — | aggro\_near aggro\_near NPC |
| higglin\_tick · 54 | has\_arrived\_dest(NPC, speak.higglin) | [L55 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L55) Higglin, Diggerchop, Foreman, digging, leaving, dragon, lands, waits · hunt |
| apprentice\_say · 61 | e.message:findi("hail") and not respond\_wrong\_state(NPC, speak.apprentice) | [L62 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L62) \[move\] · Apprentice, Foreman, Dirtdiggers, understand, dragged, pretend, talking, though · question |
| apprentice\_say · 63 | e.message:findi("move") and not respond\_wrong\_state(NPC, speak.apprentice) | [L64 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L64) Apprentice, Foreman, Let's, says • unique\_spawn npc\_id.delve, 0, 0, -601.0, 838.0, 4.0, 250.0 • SetEntityVariable "active", tostring(speak.apprentice) • MoveTo -600.625, 825.125, 2.5, 3.25, true |
| apprentice\_tick · - | — | aggro\_near aggro\_near NPC |
| apprentice\_tick · 74 | has\_arrived\_dest(NPC, speak.apprentice) | [L75 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L75) Apprentice, Foreman, Here's, Higglin, meddlers, lands, outer, boss, okay · greeting |
| delve\_say · 81 | e.message:findi("hail") and not respond\_wrong\_state(NPC, speak.delve) | [L82 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L82) \[plunge\] · Delve, Foreman, Tirranun's, Whew, breath, danger, goblin, heated, plunge · directions, warning |
| delve\_say · 83 | e.message:findi("plunge") and not respond\_wrong\_state(NPC, speak.delve) | [L84 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L84) Delve, Foreman, we're, says • unique\_spawn npc\_id.elder, 0, 0, -580.0, 1194.0, 4.0, 134.0 • SetEntityVariable "active", tostring(speak.delve) • MoveTo -554.625, 1172.625, 2.5, 48.75, true |
| delve\_tick · - | — | aggro\_near aggro\_near NPC |
| delve\_tick · 94 | has\_arrived\_dest(NPC, speak.delve) | [L95 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L95) Delve, Foreman, Rather, Dolts, unpleasant, sometimes, suppose, volcano, burned · question |
| elder\_say · 102 | e.message:findi("hail") and not respond\_wrong\_state(NPC, speak.elder) | [L103 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L103) \[time\] · Elder, Foreman, incapable, wasting, bigger, brains, bright · conflict |
| elder\_say · 104 | e.message:findi("time") and not respond\_wrong\_state(NPC, speak.elder) | [L105 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L105) Elder, Foreman, we're, boss, hurt, loss, says • unique\_spawn npc\_id.elite, 0, 0, -385.0, 1556.0, 4.0, 14.0 • SetEntityVariable "active", tostring(speak.elder) • MoveTo -380.25, 1578.375, -2.375, 382.25, true |
| elder\_tick · - | — | aggro\_near aggro\_near NPC |
| elder\_tick · 115 | has\_arrived\_dest(NPC, speak.elder) | [L116 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L116) Elder, Foreman, Higglin, understand, alright, breathe, brought, dunces · standing |
| elite\_say · 122 | e.message:findi("hail") and not respond\_wrong\_state(NPC, speak.boss) | [L123 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L123) Elite, Foreman, Watch, annoying, flippin', language, visitors, answers · request, question • unique\_spawn npc\_id.boss, 0, 0, -142.0, 2004.0, -4.0, 255.0 |
| boss\_say · 131 | e.message:findi("hail") | [L132 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_goblins_escort.lua#L132) Dirtdigger, Boss, betrayers, efforts, nothing, figure, hidden · request • AddToHateList player |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 342133 higglin\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.tick 342133 higglin\_tick |
| event\_encounter\_load · - | — | register\_npc\_event Event.say npc\_id.apprentice apprentice\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.tick npc\_id.apprentice apprentice\_tick |
| event\_encounter\_load · - | — | register\_npc\_event Event.say npc\_id.delve delve\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.tick npc\_id.delve delve\_tick |
| event\_encounter\_load · - | — | register\_npc\_event Event.say npc\_id.elder elder\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.tick npc\_id.elder elder\_tick |
| event\_encounter\_load · - | — | register\_npc\_event Event.say npc\_id.elite elite\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say npc\_id.boss boss\_say |

## I01466

**a halflings greed** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua)

NPC candidates 341104, 341107, 341103, 341102, 341101, 341100

**Inputs** · hail / happened

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L7 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua#L7) Afore, platinum, silver, both, gold · trade |
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua#L8) 256, 16, 4, inscription, chest, reads |
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua#L9) second, last, none |
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua#L10) Two, farther, forward, brings, ahead, steps |
| cursed\_spawn · - | — | unique\_spawn chest\_id, 0, 0, loc.x, loc.y, loc.z, loc.h |
| cursed\_spawn · 69 | loc.animated | set\_timer "animated", 100, chest |
| cursed\_spawn · - | — | spawn2 guard.npcs\[math.random(#guard.npcs)\], 0, 0, guard.x, guard.y, guard.z, guard.h |
| tarpo\_say · 91 | e.message:findi("hail") | [L92 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua#L92) \[happened\] · Tarpo, Fiddengrab, That's, breathing, inspected, protected, answered, happened |
| tarpo\_say · 93 | e.message:findi("happened") | [L94 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua#L94) Tarpo, Fiddengrab, treasures, findings, horrible, stronger, believe · directions, standing, question |
| chest\_inspect · 116 | msg | [L117 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/a_halflings_greed.lua#L117) variable |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 341104 cursed\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 341107 tarpo\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete gold chest\_open |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete cracked chest\_open |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete gilded chest\_open |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete silver chest\_open |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer gold chest\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer cracked chest\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer gilded chest\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer silver chest\_timer |
| event\_encounter\_load · - | — | register\_player\_event Event.inspect chest\_inspect |

## I01467

**acm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/acm.lua)

NPC candidates 297056, 297173, 297055, 297190, 297051, 297054, 297050, 297208, 297142, 297053, 297052, 297141, 297191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ACMSpawn · 32 | entity\_list:IsMobSpawnedByNpcTypeID(297173) | AbsorptionEnable AbsorptionEnable NPC |
| ACMSpawn · 35 | entity\_list:IsMobSpawnedByNpcTypeID(297055) | AngerEnable AngerEnable NPC |
| ACMSpawn · 38 | entity\_list:IsMobSpawnedByNpcTypeID(297190) | HasteEnable HasteEnable NPC |
| ACMSpawn · 41 | entity\_list:IsMobSpawnedByNpcTypeID(297051) | IntensificationEnable IntensificationEnable NPC |
| ACMSpawn · 44 | entity\_list:IsMobSpawnedByNpcTypeID(297054) | MendingEnable MendingEnable NPC |
| ACMSpawn · 47 | entity\_list:IsMobSpawnedByNpcTypeID(297050) | NascencyEnable NascencyEnable NPC |
| ACMSpawn · 50 | entity\_list:IsMobSpawnedByNpcTypeID(297208) | ProjectionEnable ProjectionEnable NPC |
| ACMSpawn · 53 | entity\_list:IsMobSpawnedByNpcTypeID(297142) | QuickeningEnable QuickeningEnable NPC |
| ACMSpawn · 56 | entity\_list:IsMobSpawnedByNpcTypeID(297053) | RageEnable RageEnable NPC |
| ACMSpawn · 59 | entity\_list:IsMobSpawnedByNpcTypeID(297052) | ReflectionEnable ReflectionEnable NPC |
| ACMSpawn · 62 | entity\_list:IsMobSpawnedByNpcTypeID(297141) | ResistanceEnable ResistanceEnable NPC |
| ACMSpawn · 65 | entity\_list:IsMobSpawnedByNpcTypeID(297191) | ShieldingEnable ShieldingEnable NPC |
| ACMSpawn · - | — | spawn\_condition "txevu", 0, 3, 1 |
| ACMDeath · - | — | spawn\_condition "txevu", 0, 3, 0 |
| ACMTimer · 79 | e.timer == "hatchling" | [L84 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/acm.lua#L84) Ancient, Cragbeast, Matriarch, hatchlings, beneath, scurry, search, food • spawn2 a\_cragbeast\_hatchling · 297210, 0, 0, x, y + 5, z, h • spawn2 a\_cragbeast\_hatchling · 297210, 0, 0, x + 5, y, z, h • spawn2 a\_cragbeast\_hatchling · 297210, 0, 0, x - 5, y, z, h |
| ACMTimer · 88 | e.timer == "ae" | stop\_timer e.timer • set\_timer e.timer, time |
| ACMTimer · 88>91 | e.timer == "ae" → target.valid | CastSpell 1239, target.ID |
| ACMCombat · 100>102 | e.joined → adds | set\_timer "hatchling", 35000 |
| ACMCombat · 100>105 | e.joined → ae | set\_timer "ae", math.random(5, 60) \* 1000 |
| ACMCombat · 108 | otherwise | stop\_timer "hatchling" • stop\_timer "ae" |
| ACMSignal · 118 | e.signal == 297173 | AbsorptionEnable AbsorptionEnable NPC |
| ACMSignal · 120 | e.signal == -297173 | AbsorptionDisable AbsorptionDisable NPC |
| ACMSignal · 122 | e.signal == 297055 | AngerEnable AngerEnable NPC |
| ACMSignal · 124 | e.signal == -297055 | AngerDisable AngerDisable NPC |
| ACMSignal · 126 | e.signal == 297190 | HasteEnable HasteEnable NPC |
| ACMSignal · 128 | e.signal == -297190 | HasteDisable HasteDisable NPC |
| ACMSignal · 130 | e.signal == 297051 | IntensificationEnable IntensificationEnable NPC |
| ACMSignal · 132 | e.signal == -297051 | IntensificationDisable IntensificationDisable NPC |
| ACMSignal · 134 | e.signal == 297054 | MendingEnable MendingEnable NPC |
| ACMSignal · 136 | e.signal == -297054 | MendingDisable MendingDisable NPC |
| ACMSignal · 138 | e.signal == 297050 | NascencyEnable NascencyEnable NPC |
| ACMSignal · 140 | e.signal == -297050 | NascencyDisable NascencyDisable NPC |
| ACMSignal · 142 | e.signal == 297208 | ProjectionEnable ProjectionEnable NPC |
| ACMSignal · 144 | e.signal == -297208 | ProjectionDisable ProjectionDisable NPC |
| ACMSignal · 146 | e.signal == 297142 | QuickeningEnable QuickeningEnable NPC |
| ACMSignal · 148 | e.signal == -297142 | QuickeningDisable QuickeningDisable NPC |
| ACMSignal · 150 | e.signal == 297053 | RageEnable RageEnable NPC |
| ACMSignal · 152 | e.signal == -297053 | RageDisable RageDisable NPC |
| ACMSignal · 154 | e.signal == 297052 | ReflectionEnable ReflectionEnable NPC |
| ACMSignal · 156 | e.signal == -297052 | ReflectionDisable ReflectionDisable NPC |
| ACMSignal · 158 | e.signal == 297141 | ResistanceEnable ResistanceEnable NPC |
| ACMSignal · 160 | e.signal == -297141 | ResistanceDisable ResistanceDisable NPC |
| ACMSignal · 162 | e.signal == 297191 | ShieldingEnable ShieldingEnable NPC |
| ACMSignal · 164 | e.signal == -297191 | ShieldingDisable ShieldingDisable NPC |
| NascencyEnable · 247 | combat | set\_timer "hatchling", 35000, acm |
| NascencyDisable · - | — | stop\_timer "hatchling", acm |
| ProjectionEnable · 259 | combat | set\_timer "ae", time, acm |
| ProjectionDisable · - | — | stop\_timer "ae", acm |
| AbsorptionSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297173 |
| AbsorptionDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297173 |
| AngerSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297055 |
| AngerDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297055 |
| HasteSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297190 |
| HasteDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297190 |
| IntensificationSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297051 |
| IntensificationDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297051 |
| MendingSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297054 |
| MendingDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297054 |
| NascencySpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297050 |
| NascencyDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297050 |
| ProjectionSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297208 |
| ProjectionDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297208 |
| QuickeningSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297142 |
| QuickeningDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297142 |
| RageSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297053 |
| RageDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297053 |
| ReflectionSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297052 |
| ReflectionDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297052 |
| ResistanceSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297141 |
| ResistanceDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297141 |
| ShieldingSpawn · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, 297191 |
| ShieldingDeath · - | — | signal #Ancient\_Cragbeast\_Matriarch · 297056, -297191 |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297056 ACMSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297056 ACMDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.timer 297056 ACMTimer |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.combat 297056 ACMCombat |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.signal 297056 ACMSignal |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297173 AbsorptionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297173 AbsorptionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297055 AngerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297055 AngerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297190 HasteSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297190 HasteDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297051 IntensificationSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297051 IntensificationDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297054 MendingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297054 MendingDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297050 NascencySpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297050 NascencyDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297208 ProjectionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297208 ProjectionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297142 QuickeningSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297142 QuickeningDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297053 RageSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297053 RageDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297052 ReflectionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297052 ReflectionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297141 ResistanceSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297141 ResistanceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.spawn 297191 ShieldingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "acm" Event.death\_complete 297191 ShieldingDeath |

## I01468

**amv** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua)

NPC candidates 317107, 317108, 317110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| AMV\_Spawn · - | — | unique\_spawn Vangl\`s\_Focus · 317108, 0, 0, 617, 5080, 278, 496 |
| AMV\_Spawn · - | — | set\_next\_hp\_event 75 |
| AMV\_Spawn · - | — | set\_timer "close\_doors", 30\*1000 |
| AMV\_HP · 22 | e.hp\_event == 75 | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua#L23) Vangl, Destroy, mightiest, worthless, guardian, presence, insects · hunt, question • set\_next\_hp\_event 50 |
| AMV\_HP · 26 | e.hp\_event == 50 | [L27 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua#L27) comprehend, deafening, forgotten, creation, enslave · hunt, conflict, question • set\_next\_hp\_event 10 |
| AMV\_HP · 30 | e.hp\_event == 10 | [L31 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua#L31) Vangl, Death, infiltrators, obligation, eternity, wretched, destroy · hunt, directions, conflict • CastSpell 5681, NPC.Target.ID |
| AMV\_Combat · 38>39 | e.joined → math.random(2) == 1 | AddToHateList NPC.HateRandom, 1 • spawn2 a\_languished\_convert · 317110, 0, 0, 331, 4961, 278, 128 |
| AMV\_Combat · 38>41 | e.joined → otherwise | AddToHateList NPC.HateRandom, 1 • spawn2 a\_languished\_convert · 317110, 0, 0, 505, 4792, 278, 384 |
| AMV\_Combat · 38 | e.joined | set\_timer "adds", math.random(55,140) \* 1000 • set\_timer "touch", math.random(10,35) \* 1000 • set\_timer "gaze", math.random(35,70) \* 1000 • set\_timer "mark", math.random(55,75) \* 1000 • set\_timer "focus30", math.random(15,30) \* 1000 • stop\_timer "reset" |
| AMV\_Combat · 51 | otherwise | set\_timer "reset", 60 \* 1000 • stop\_timer "adds" • stop\_timer "touch" • stop\_timer "gaze" • stop\_timer "mark" • stop\_timer "focus40" • stop\_timer "focus30" |
| AMV\_Timer · 64 | e.timer == "touch" | CastSpell 5679, NPC.Target.ID • set\_timer "touch", 70 \* 1000 |
| AMV\_Timer · 67 | e.timer == "gaze" | CastSpell 5680, NPC.Target.ID • set\_timer "gaze", 70 \* 1000 |
| AMV\_Timer · 70>73 | e.timer == "mark" → client.valid and NPC:CalculateDistance(client.X, client.Y, client.Z) \<= 1000 | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua#L76) looming, death, cold, feel, grip · conflict |
| AMV\_Timer · 70 | e.timer == "mark" | set\_timer "check\_mark", 30 \* 1000 • set\_timer "mark", (seconds + 30) \* 1000 |
| AMV\_Timer · 86 | e.timer == "check\_mark" | stop\_timer "check\_mark" |
| AMV\_Timer · 96>97 | e.timer == "adds" → math.random(2) == 1 | AddToHateList NPC.HateRandom, 1 • spawn2 a\_languished\_convert · 317110, 0, 0, 331, 4961, 278, 128 |
| AMV\_Timer · 96>99 | e.timer == "adds" → otherwise | AddToHateList NPC.HateRandom, 1 • spawn2 a\_languished\_convert · 317110, 0, 0, 505, 4792, 278, 384 |
| AMV\_Timer · 96 | e.timer == "adds" | stop\_timer "adds" • set\_timer "adds", math.random(55,140) \* 1000 |
| AMV\_Timer · 104 | e.timer == "focus30" | [L107 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua#L107) Arch, Magus, energizes, focus, power • stop\_timer "focus30" • set\_timer "focus40", 40 \* 1000 |
| AMV\_Timer · 108 | e.timer == "focus40" | [L111 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua#L111) Arch, Magus, energizes, focus, power • stop\_timer "focus40" • set\_timer "focus30", 30 \* 1000 |
| AMV\_Timer · 112 | e.timer == "reset" | stop\_timer "reset" • set\_next\_hp\_event 75 • depop\_all 317110 • SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| AMV\_Timer · 122 | e.timer == "close\_doors" | stop\_timer "close\_doors" |
| AMV\_Death · - | — | [L137 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/amv.lua#L137) Arch, Magus, collapse, gutteral, filling, growing, magical |
| AMV\_Death · - | — | depop\_all 317108 |
| AMV\_Death · - | — | signal zone\_status · 317116, 317107 |
| Convert\_Spawn · - | — | set\_timer "grow\_stronger", 10\*1000 |
| Focus\_Spawn · - | — | set\_timer "crushing", 15\*1000 |
| Focus\_Combat · 175 | e.joined | set\_timer "dt", 1\*1000 |
| Focus\_Combat · 177 | otherwise | stop\_timer "dt" |
| Focus\_Timer · 184 | e.timer == "dt" and not cazic\_cooldown | CastSpell 982, NPC.Target.ID • set\_timer "reset\_cd", 15 \* 1000 |
| Focus\_Timer · 188 | e.timer == "reset\_cd" | stop\_timer "reset\_cd" |
| Focus\_Timer · 190 | e.timer == "crushing" | CastSpell 5683, NPC.Target.ID |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.spawn 317107 AMV\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.combat 317107 AMV\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.timer 317107 AMV\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.hp 317107 AMV\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.death\_complete 317107 AMV\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.spawn 317108 Focus\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.combat 317108 Focus\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.timer 317108 Focus\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.spawn 317110 Convert\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'amv' Event.timer 317110 Convert\_Timer |

## I01469

**an end to the storms** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua)

NPC candidates 340028, 340030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L7 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua#L7) Yar, Living, Storm |
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua#L8) Yar, Mistress, Winds |
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua#L9) Yar, Matriarch |
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua#L10) Yar, Hurricane, Eye |
| yar\_combat · 20 | e.joined | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua#L23) Yar, Lir, Living, Storm, entertainment, visitors, receive, seldom, says • set\_timer "Shapeshift", 90 \* 1000 • set\_next\_hp\_event 96 • set\_timer "spell\_icicle\_blizzard", math.random(3,7) \* 1000 |
| yar\_combat · 26 | otherwise | SetHP NPC.MaxHP • set\_next\_hp\_event 96 |
| yar\_hp · 38 | e.hp\_event == 96 | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua#L41) Yar, Lir's, chambers, pressure, change, sudden, picks • set\_next\_hp\_event 90 |
| yar\_hp · 43>44 | e.hp\_event == hp\_event → hp\_event \>= 30 | set\_next\_hp\_event hp\_event |
| yar\_hp · 43>44>51 | e.hp\_event == hp\_event → hp\_event \>= 30 → NPC:GetRemainingTimeMS("Shapeshift") \> (hp\_event \* 1020) | stop\_timer "Shapeshift" • set\_timer "Shapeshift", hp\_event \* 1000 |
| yar\_hp · 43>44>54 | e.hp\_event == hp\_event → hp\_event \>= 30 → otherwise | stop\_timer "Shapeshift" • set\_timer "Shapeshift", 500 |
| yar\_timer · 63 | e.timer == "Shapeshift" | stop\_timer "Unstable" • stop\_timer "Seekers" • stop\_timer "spell\_cone\_of\_storms" • stop\_timer "spell\_icicle\_blizzard" • stop\_timer "spell\_wing\_buffet" • stop\_timer e.timer • set\_timer "Shapeshift", hp\_event \* 1000 |
| yar\_timer · 63>73 | e.timer == "Shapeshift" → type == 1 | set\_timer "spell\_icicle\_blizzard", math.random(5,15) \* 1000 |
| yar\_timer · 63>76 | e.timer == "Shapeshift" → type == 2 | set\_timer "spell\_wing\_buffet", math.random(5,15) \* 1000 • set\_timer "spell\_icicle\_blizzard", math.random(5,15) \* 1000 |
| yar\_timer · 63>79 | e.timer == "Shapeshift" → type == 3 | set\_timer "spell\_icicle\_blizzard", math.random(5,15) \* 1000 • set\_timer unpack(forms\[type\].addextra) |
| yar\_timer · 63>82 | e.timer == "Shapeshift" → type == 4 | set\_timer "spell\_icicle\_blizzard", math.random(5,15) \* 1000 • set\_timer unpack(forms\[type\].addextra) |
| yar\_timer · 89 | e.timer == "Seekers" | stop\_timer e.timer • spawn2 #a\_blizzard\_seeker · 340029, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "Seekers", math.random(5,20) \* 1000 |
| yar\_timer · 93 | e.timer == "Unstable" | stop\_timer e.timer • spawn2 #an\_unstable\_storm · 340030, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "Unstable", math.random(5,20) \* 1000 |
| yar\_timer · 98 | e.timer == "spell\_cone\_of\_storms" | stop\_timer e.timer • CastedSpellFinished 6603, NPC.Target • set\_timer e.timer, 15 \* 1000 |
| yar\_timer · 103 | e.timer == "spell\_icicle\_blizzard" | stop\_timer e.timer • CastedSpellFinished 6606, NPC.Target • set\_timer e.timer, 25 \* 1000 |
| yar\_timer · 108 | e.timer == "spell\_wing\_buffet" | stop\_timer e.timer • CastedSpellFinished 6605, NPC.Target • set\_timer e.timer, 20 \* 1000 |
| yar\_death\_complete · - | — | spawn2 a\_chest · 340031, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| yar\_death\_complete · - | — | depop\_all 340029 |
| yar\_death\_complete · - | — | depop\_all 340030 |
| storm\_spawn · - | — | [L145 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/an_end_to_the_storms.lua#L145) Yar, thundercloud, discharge, unstable, ventures, looking |
| storm\_spawn · - | — | MoveTo unpack(storm\_destinations\[math.random(#storm\_destinations)\]) |
| storm\_waypoint · - | — | CastSpell 6604, NPC.ID |
| storm\_waypoint · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 340028 yar\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 340028 yar\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 340028 yar\_hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.death 340028 yar\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 340028 yar\_death\_complete |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340030 storm\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.waypoint\_arrive 340030 storm\_waypoint |

## I01470

**animated statue plans** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/animated_statue_plans.lua)

NPC candidates 338229, 338418, 338216, 338231

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_npc\_death · 5>8 | kill\_count \< 25 and not e.killed:IsPet() → kill\_count == 25 | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/animated_statue_plans.lua#L9) commotion, gardens, coming, hear, sand • unique\_spawn a\_goblin\_warlord · 338418, 0, 0, -467, 1290, 4, 258 |
| worker\_spawn · - | — | SetEntityVariable "worker", tostring(worker) |
| worker\_spawn · - | — | set\_timer "speech", 49 \* 1000 |
| worker\_timer · 23 | which == 1 | [L24 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/animated_statue_plans.lua#L24) goblin, statue, worker, sand, says |
| worker\_timer · 25 | which == 2 | [L26 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/animated_statue_plans.lua#L26) Ignore, adventurers, complete, goblin, statue, worker |
| worker\_timer · 27 | which == 3 | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/animated_statue_plans.lua#L28) Oops, damage, didn't, goblin, statue, worker |
| warlord\_combat · 35 | e.joined | [L36 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/animated_statue_plans.lua#L36) Guard, Retrieve, reinforcements, presence, warlord, defile, goblin · trade • signal a\_goblin\_guard · 338216, 1 |
| guard\_signal · - | — | MoveTo -428.875, 697, 5, 128, true |
| guard\_arrive · - | — | [L48 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/animated_statue_plans.lua#L48) Quick, intruders, goblin, statue, guard, midst |
| guard\_arrive · - | — | depop |
| guard\_arrive · - | — | depop\_all 338229 |
| guard\_arrive · - | — | signal a\_stone\_statue · 338231, 1 |
| statue\_signal · - | — | MoveTo -462.875, 1240.875, 8.75, 505, true |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 338229 worker\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 338229 worker\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 338418 warlord\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 338216 guard\_signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.waypoint\_arrive 338216 guard\_arrive |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 338231 statue\_signal |

## I01471

**area emotes** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua)

NPC candidates 287034, 287092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua#L9) hallway, lofting, stench, awful, comes |
| file · - | — | [L14 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua#L14) amphibian, distance, deadly, barbs, shell |
| file · - | — | [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua#L19) Putrid, skittering, orchestra, overflows, against, causing |
| file · - | — | [L24 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua#L24) darkness, hundreds, presence, staring, insect |
| file · - | — | [L29 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua#L29) scraping, against, ahead, claws, floor |
| file · - | — | [L34 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua#L34) congeals, disgust, masses, begin, sewer |
| trigger\_spawn · 43 | dist \< 10 | SetEntityVariable "emote\_index", tostring(i) • set\_timer "area\_emote", EMOTE\_TIMER\_RATE |
| trigger\_timer · 52>54 | e.timer == "area\_emote" → index \> 0 and eq.PlayerCheck(NPC.X, NPC.Y, NPC.Z, TRIGGER\_RADIUS) | [L56 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/area_emotes.lua#L56) variable • Depop area\_emotes\[index\].repeatable |
| event\_encounter\_load · - | — | register\_npc\_event "area\_emotes" Event.spawn 287034 trigger\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "area\_emotes" Event.timer 287034 trigger\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "area\_emotes" Event.spawn 287092 trigger\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "area\_emotes" Event.timer 287092 trigger\_timer |

## I01472

**augs** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/augs.lua)

NPC candidates 317019, 317020, 317021, 317022, 317023, 317024, 317025, 317026, 317027, 317028, 317029, 317030, 317031, 317032, 317033, 317034, 317035, 317036, 317037, 317038, 317039, 317040, 317041, 317042, 317043, 317044, 317045, 317046, 317047, 317048, 317049, 317050, 317051, 317052, 317053, 317054, 317055, 317056, 317057, 317058, 317059, 317060, 317061, 317062, 317063, 317064, 317065, 317066, 317067, 317068, 317069, 317070, 317071, 317072, 317073, 317074, 317075, 317079, 317080, 317081, 317082, 317083, 317084, 317085, 317086, 317089, 317090, 317091, 317092, 317093, 317095, 317096, 317097, 317098, 317104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trash\_Death · 11 | trash\_dead == trash\_goal | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/augs.lua#L13) Mata, Muram's, interference, lieutenants, notified, presence, tremble • signal zone\_status · 317116, 3 |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317019 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317020 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317021 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317022 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317023 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317024 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317025 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317026 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317027 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317028 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317029 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317030 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317031 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317032 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317033 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317034 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317035 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317036 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317037 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317038 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317039 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317040 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317041 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317042 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317043 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317044 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317045 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317046 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317047 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317048 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317049 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317050 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317051 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317052 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317053 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317054 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317055 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317056 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317057 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317058 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317059 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317060 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317061 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317062 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317063 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317064 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317065 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317066 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317067 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317068 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317069 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317070 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317071 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317072 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317073 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317074 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317075 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317079 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317080 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317081 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317082 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317083 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317084 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317085 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317086 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317089 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317090 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317091 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317092 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317093 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317095 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317096 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317097 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317098 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'augs' Event.death\_complete 317104 Trash\_Death |

## I01473

**battlemaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/battlemaster.lua)

NPC candidates 336127, 336120, 336119, 336118, 336117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Controller\_Spawn · - | — | set\_timer "spawnevent", 6\*1000 |
| Controller\_Signal · 11>13 | e.signal == 1 → reset == 0 | depop\_all 336119 • depop\_all 336118 • depop\_all 336117 • depop\_all 336120 • set\_timer "reset", 5400\*1000 |
| Controller\_Timer · 29 | e.timer == "reset" | stop\_timer "reset" • spawn2 #Ixt\_Imnes\_the\_Ironhoof · 336119, 0, 0, 1882.69, 2280.94, -24.97, 1 • spawn2 #Ikaav\_Salisa\_Mexmielk · 336118, 0, 0, 1462.19, 2280.65, -24.97, 1 • spawn2 Frenetic\_Groundpounder · 336117, 0, 0, 1589, 2822, -24.97, 253 • spawn2 Frenetic\_Groundpounder · 336117, 0, 0, 1677, 2822, -24.97, 253 • spawn2 Frenetic\_Groundpounder · 336117, 0, 0, 1765, 2822, -24.97, 253 • unique\_spawn #Battlemaster\_Rhorious · 336120, 0, 0, 1678, 2778, -25, 261 |
| Controller\_Timer · 38 | e.timer == "spawnevent" | stop\_timer "spawnevent" • spawn2 #Ixt\_Imnes\_the\_Ironhoof · 336119, 0, 0, 1882.69, 2280.94, -24.97, 1 • spawn2 #Ikaav\_Salisa\_Mexmielk · 336118, 0, 0, 1462.19, 2280.65, -24.97, 1 • spawn2 Frenetic\_Groundpounder · 336117, 0, 0, 1589, 2822, -24.97, 253 • spawn2 Frenetic\_Groundpounder · 336117, 0, 0, 1677, 2822, -24.97, 253 • spawn2 Frenetic\_Groundpounder · 336117, 0, 0, 1765, 2822, -24.97, 253 • unique\_spawn #Battlemaster\_Rhorious · 336120, 0, 0, 1678, 2778, -25, 261 |
| Battlemaster\_Spawn · - | — | set\_next\_hp\_event 75 |
| Battlemaster\_HP · 61 | e.hp\_event == 75 | signal #Ixt\_Imnes\_the\_Ironhoof · 336119, 1 • signal #Ikaav\_Salisa\_Mexmielk · 336118, 1 • set\_next\_hp\_event 50 |
| Battlemaster\_HP · 70 | e.hp\_event == 50 | signal Frenetic\_Groundpounder · 336117, 1 |
| Battlemaster\_Timer · 91 | e.timer == "wipecheck" | stop\_timer "wipecheck" • signal battlemaster\_controller · 336127, 1 |
| GoatIxt\_Signal · 98 | e.signal == 1 | set\_timer "path", 5 \* 1000 • set\_timer "wipecheck", 1200\*1000 |
| GoatIxt\_Timer · 109>111 | e.timer == "path" → battlemaster.valid | MoveTo battlemaster.X, battlemaster.Y, battlemaster.Z, -1, true |
| GoatIxt\_Timer · 114 | e.timer == "wipecheck" | stop\_timer "wipecheck" • signal battlemaster\_controller · 336127, 1 |
| All\_Death · 140 | add\_alive==0 | spawn2 #an\_ironbound\_chest · 336134, 0, 0, 1678, 2778, -24.97, 261 • depop\_with\_timer 336127 |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.spawn 336127 Controller\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.signal 336127 Controller\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.timer 336127 Controller\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.spawn 336120 Battlemaster\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.combat 336120 Battlemaster\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.timer 336120 Battlemaster\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.hp 336120 Battlemaster\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.signal 336119 GoatIxt\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.signal 336118 GoatIxt\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.signal 336117 GoatIxt\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.timer 336119 GoatIxt\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.timer 336118 GoatIxt\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.timer 336117 GoatIxt\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.combat 336119 GoatIxt\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.combat 336118 GoatIxt\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.combat 336117 GoatIxt\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.death\_complete 336120 All\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.death\_complete 336119 All\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.death\_complete 336118 All\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'battlemaster' Event.death\_complete 336117 All\_Death |

## I01474

**behind closed doors** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/behind_closed_doors.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| player\_click\_door · 17 | side == west and west.locked | [L18 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/behind_closed_doors.lua#L18) keeping, closed, unable, unseen, force |
| player\_click\_door · 20 | side == east and east.locked | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/behind_closed_doors.lua#L21) missing, needed, door, open, push |
| player\_click\_door · 23 | side == west and not west.opened | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/behind_closed_doors.lua#L24) creature, powerful, behind, reveal, slowly |
| player\_click\_door · 26 | side == east and not east.opened | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/behind_closed_doors.lua#L27) horrific, slides, slowly, power, door |
| player\_loot · 33 | west.locked and e.corpse:IsNPCCorpse() and e.item.ID == 60275 | make\_attackable make\_attackable west.npcs |
| player\_loot · 36 | east.locked and e.corpse:IsNPCCorpse() and e.item.ID == 60276 | make\_attackable make\_attackable east.npcs |
| event\_encounter\_load · - | — | register\_player\_event Event.click\_door player\_click\_door |
| event\_encounter\_load · - | — | register\_player\_event Event.loot player\_loot |

## I01475

**berserkerepic 1 5** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/berserkerepic_1_5.lua)

NPC candidates 89193, 89194, 89195

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Juggernaut\_Death · 4>6>8>10 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(89193) → clist ~= nil → currclient.Class == Class.BERSERKER → qglobals\["berserk\_epic"\] == "3" and qglobals\["berserker\_seb"\] == nil | spawn2 An\_Ancient\_Sebilite\_Protector · 89194, 0, 0, -225.93, -1556.52, -173.84, 320 • spawn2 A\_Sebilite\_Guardian · 89195, 0, 0, -214, -1572, -173.84, 110 • spawn2 A\_Sebilite\_Guardian · 89195, 0, 0, -214, -1538, -173.84, 152 • set\_global "berserker\_seb", "1", 3, "H2" |
| Protector\_Spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| Protector\_Spawn · - | — | set\_next\_hp\_event 75 |
| Guardian\_Spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| Protector\_Timer · 33 | e.timer=="depop" | stop\_timer "depop" • depop\_all 89194 • depop\_all 89195 |
| Protector\_Timer · 37 | e.timer=="nuke" | CastSpell 2047, NPC.Target.ID |
| callback 41 · 39>42>43>45>46 | e.timer=="checkaxe" → ent:IsClient() → ent:CastToMob().Class == Class.BERSERKER and damage \> 0 → math.random(3)==1 → currclient:GetItemIDAt(Slot.Primary)==16779 | [L48 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/berserkerepic_1_5.lua#L48) Time, shatters, several, pieces, swings, heavy • DeleteItemInInventory variable Slot.Primary · 1, true • SummonItem Broken Trial Taelosian Blood Axe #17833 |
| callback 41 · 39>42>43>45>51 | e.timer=="checkaxe" → ent:IsClient() → ent:CastToMob().Class == Class.BERSERKER and damage \> 0 → math.random(3)==1 → currclient:GetItemIDAt(Slot.Primary)== 17759 | [L53 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/berserkerepic_1_5.lua#L53) developing, completed, fractures, hairline, raining • DeleteItemInInventory variable Slot.Primary · 1, true • SummonItem Damaged Trial Taelosian Blood Axe #17898 |
| callback 41 · 39>42>43>45>56 | e.timer=="checkaxe" → ent:IsClient() → ent:CastToMob().Class == Class.BERSERKER and damage \> 0 → math.random(3)==1 → currclient:GetItemIDAt(Slot.Primary)==17700 | [L58 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/berserkerepic_1_5.lua#L58) completed, failing, testing, moment, swings • DeleteItemInInventory variable Slot.Primary · 1, true • SummonItem Damaged Trial Taelosian Blood Axe #17399 |
| callback 41 · 39>42>43>45>61 | e.timer=="checkaxe" → ent:IsClient() → ent:CastToMob().Class == Class.BERSERKER and damage \> 0 → math.random(3)==1 → currclient:GetItemIDAt(Slot.Primary)== 17370 | [L63 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/berserkerepic_1_5.lua#L63) Keras, particular, pleased, battle, effect, result • DeleteItemInInventory variable Slot.Primary · 1, true • SummonItem Taelosian Alloy Blood Axe #18976 |
| Protector\_HP · 76 | e.hp\_event == 75 | CastSpell 2047, NPC.Target.ID • set\_timer "nuke", 36\*1000 • signal A\_Sebilite\_Guardian · 89195, 75 |
| Guardian\_Signal · 84>88 | e.signal==75 → npc.valid | AddToHateList npc:CastToMob().HateTop, 1 |
| Guardian\_Signal · 84 | e.signal==75 | CastSpell 4123, NPC.HateRandom.ID • set\_timer "blurringfocus", 48\*1000 • CastSpell 6100, NPC.HateRandom.ID • set\_timer "curseofprot", 45\*1000 • set\_timer "ch", math.random(2)\*1000+10\*1000 |
| Guardian\_Timer · 103 | e.timer=="blurringfocus" | CastSpell 4123, NPC.HateRandom.ID |
| Guardian\_Timer · 105 | e.timer=="curseofprot" | CastSpell 6100, NPC.HateRandom.ID |
| Guardian\_Timer · 107>109 | e.timer=="ch" → npc.valid | CastSpell 13, npc.ID, 1, 10000 |
| Protector\_Combat · 116 | e.joined | set\_timer "checkaxe", 6000 |
| callback 123 · 124>125>127 | ent:IsClient() → ent:CastToMob().Class == Class.BERSERKER and damage \> 0 → currclient:HasItem(17833) and currclient:HasItem(17898) and currclient:HasItem(17399) and currclient:HasItem(18976) | [L128 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/berserkerepic_1_5.lua#L128) Stepping, Two, completely, punishment, seemingly, withstand, anywhere |
| callback 123 · 124>125>127>131 | ent:IsClient() → ent:CastToMob().Class == Class.BERSERKER and damage \> 0 → currclient:HasItem(17833) and currclient:HasItem(17898) and currclient:HasItem(17399) and currclient:HasItem(18976) → qglobals\["berserk\_epic\_sebchest"\] == nil or qglobals\["berserk\_epic\_sebchest"\] =="0" | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Protector\_Death · - | — | signal A\_Sebilite\_Guardian · 89195, 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.death\_complete 89193 Juggernaut\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.timer 89194 Protector\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.spawn 89194 Protector\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.spawn 89195 Guardian\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.combat 89194 Protector\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.hp 89194 Protector\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.death 89194 Protector\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.timer 89195 Guardian\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.signal 89195 Guardian\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'berserkerepic\_1\_5' Event.timer 89195 Guardian\_Timer |

## I01460

**Bert** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua)

NPC candidates 200016, 200042, 200043, 200062, 200063, 200064, 200065, 200055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Spectre\_Death · 22 | not el:IsMobSpawnedByNpcTypeID(200016) | [L24 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L24) Crazed, Violaters, Lxanvom, Deeper, chanting, creature, laughter, standing, begins · trade • signal Summoner\_of\_Bertoxxulous · 200056, 1 |
| Trash\_Death · 34 | trash\_dead == 42 and not darwol\_spawned | [L35 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L35) King, Lxanvom, Darwol, Adan, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned • spawn2 #Darwol\_Adan · 200046, 0, 0, -3.09, 280.74, -245.20, 255.5 |
| Trash\_Death · 39 | trash\_dead == 46 and not feig\_spawned | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L41) King, Lxanvom, Feig, Adan, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned • spawn2 #Feig\_Adan · 200045, 0, 0, -203.46, 0.68, -275.82, 128.8 |
| Trash\_Death · 44 | trash\_dead == 50 and not xhut\_spawned | [L46 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L46) King, Lxanvom, Xhut, Adan, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned • spawn2 #Xhut\_Adan · 200044, 0, 0, -1.24, -280.37, -245.82, 511.2 |
| Trash\_Death · 48 | trash\_dead == 54 and not kavillis\_spawned | [L50 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L50) King, Lxanvom, Kavilis, Adan, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned • spawn2 #Kavilis\_Adan · 200047, 0, 0, 203.03, 1.63, -275.82, 381.8 |
| Trash\_Death · 53 | not el:IsMobSpawnedByNpcTypeID(200046) and not el:IsMobSpawnedByNpcTypeID(200045) and not el:IsMobSpawnedByNpcTypeID(200044) and not el:IsMobSpawnedByNpcTypeID(200047) and trash\_dead \>=108 and not raddi\_spawned | [L55 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L55) King, Lxanvom, Raddi, Adan, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned • spawn2 #Raddi\_Adan · 200049, 0, 0, -2.79, 278.72, -245.82, 259.5 |
| Trash\_Death · 58 | not el:IsMobSpawnedByNpcTypeID(200046) and not el:IsMobSpawnedByNpcTypeID(200045) and not el:IsMobSpawnedByNpcTypeID(200044) and not el:IsMobSpawnedByNpcTypeID(200047) and trash\_dead \>=112 and not wavadozzik\_spawned | [L60 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L60) King, Lxanvom, Wavadozzik, Adan, Chittering, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned • spawn2 #Wavadozzik\_Adan · 200048, 0, 0, -203.46, 0.68, -275.82, 128.8 |
| Trash\_Death · 63 | not el:IsMobSpawnedByNpcTypeID(200046) and not el:IsMobSpawnedByNpcTypeID(200045) and not el:IsMobSpawnedByNpcTypeID(200044) and not el:IsMobSpawnedByNpcTypeID(200047) and trash\_dead \>=116 and not zandal\_spawned | [L65 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L65) King, Lxanvom, Zandal, Adan, Chittering, Bertoxxulous, incantation, unsettling, corrupted, summoners, summoned • spawn2 #Zandal\_Adan · 200050, 0, 0, -1.24, -280.37, -245.82, 511.2 |
| Trash\_Death · 68 | not el:IsMobSpawnedByNpcTypeID(200046) and not el:IsMobSpawnedByNpcTypeID(200045) and not el:IsMobSpawnedByNpcTypeID(200044) and not el:IsMobSpawnedByNpcTypeID(200047) and trash\_dead \>=120 and not akkapan\_spanwed | [L70 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L70) King, Lxanvom, Akkapan, Adan, Bertoxxulous, incantation, unsettling, whispering, corrupted, summoners • spawn2 #Akkapain\_Adan · 200051, 0, 0, 203.03, 1.63, -275.82, 381.8 |
| Trash\_Death · 73 | not el:IsMobSpawnedByNpcTypeID(200049) and not el:IsMobSpawnedByNpcTypeID(200048) and not el:IsMobSpawnedByNpcTypeID(200050) and not el:IsMobSpawnedByNpcTypeID(200051) and not el:IsMobSpawnedByNpcTypeID(200044) and not el:IsMobSpawnedByNpcTypeID(200045) and not el:IsMobSpawnedByNpcTypeID(200046) and not el:IsMobSpawned | [L78 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L78) Kings, Lxanvom, Meedo, Adan, Qezzin, Pzo, Bhaly, Four, Bertoxxulous, incantation, throughout, unsettling, corrupted, summoners • spawn2 #Bhaly\_Adan · 200054, 0, 0, 203.03, 1.63, -275.82, 381.8 • spawn2 #Meedo\_Adan · 200053, 0, 0, -2.79, 278.72, -245.82, 259.5 • spawn2 #Qezzin\_Adan · 200052, 0, 0, -203.46, 0.68, -275.82, 128.8 • spawn2 #Pzo\_Adan · 200022, 0, 0, -1.24, -280.37, -245.82, 511.2 |
| Trash\_Death · 84 | not el:IsMobSpawnedByNpcTypeID(200054) and not el:IsMobSpawnedByNpcTypeID(200053) and not el:IsMobSpawnedByNpcTypeID(200052) and not el:IsMobSpawnedByNpcTypeID(200022) and trash\_dead \>=125 and bhaly\_spawned and pzo\_spawned and qezzin\_spawned and meedo\_spawned and not bert\_spawned | [L86 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L86) Defilers, creature, decaying, faceless, handsome, sinister · conflict • spawn2 #Bertoxxulous · 200055, 0, 0, -61.75, -.22, -288.5, 384.8 |
| Bert\_Death · 94 | not el:IsMobSpawnedByNpcTypeID(200055) | [L95 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Bert.lua#L95) Bertoxxulous, Suddenly, Torch, Lxanvom, Freedom, magnificent, shattering, defeated, throughs, bringer · gratitude • depop\_all 200043 • depop\_all 200042 • depop\_all 200062 • depop\_all 200063 • depop\_all 200064 • depop\_all 200065 • depop\_all 200046 • depop\_all 200045 • depop\_all 200044 • depop\_all 200047 • depop\_all 200049 • depop\_all 200048 • depop\_all 200050 • depop\_all 200051 • depop\_all 200054 • depop\_all 200053 • depop\_all 200052 • depop\_all 200022 • depop\_all 200055 • depop\_all 200056 • depop\_all 200024 • spawn\_condition "codecay", 0, 1, 0 • spawn2 A\_Planar\_Projection · 218068, 0, 0, -61.75, -.22, -288.5, 384.8 |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200016 Spectre\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200042 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200043 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200062 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200063 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200064 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200065 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Bert' Event.death\_complete 200055 Bert\_Death |

## I01476

**best laid plans** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/best_laid_plans.lua)

NPC candidates 338422, 338420

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| player\_loot · 6>7 | e.corpse:IsNPCCorpse() and e.item.ID == 36214 → is\_dark\_reign | unique\_spawn Dark\_Reign\_Contact · 338422, 0, 0, -307.0, 955.0, 43.0, 134.0 |
| player\_loot · 6>9 | e.corpse:IsNPCCorpse() and e.item.ID == 36214 → otherwise | unique\_spawn Norrath\`s\_Keeper\_contact · 338420, 0, 0, -250.0, 435.0, -8.0, 88.0 |
| contact\_trade · 17 | not delivered\_plans and Temple Plans #36214 |  |
| contact\_trade · 17>19 | not delivered\_plans and Temple Plans #36214 → is\_dark\_reign | unique\_spawn Norrath\`s\_Keeper\_contact · 338420, 0, 0, -250.0, 435.0, -8.0, 88.0 • spawn2 a\_Stillmoon\_follower · 338427, 0, 0, -222.0, 434.0, -1.0, 105.0 • spawn2 a\_Stillmoon\_follower · 338427, 0, 0, -240.0, 476.0, -7.0, 138.0 |
| contact\_trade · 17>23 | not delivered\_plans and Temple Plans #36214 → otherwise | unique\_spawn Dark\_Reign\_Contact · 338422, 0, 0, -307, 955, 43, 134 • spawn2 Dark\_Reign\_assistant · 338421, 0, 0, -247, 989, 43, 330 • spawn2 Dark\_Reign\_assistant · 338421, 0, 0, -248, 918, 43, 437 |
| contact\_trade · - | — | return\_items NPC, player, e.trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 338422 contact\_trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 338420 contact\_trade |
| event\_encounter\_load · - | — | register\_player\_event Event.loot player\_loot |

## I01477

**bloodfeaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/bloodfeaster.lua)

NPC candidates 297082, 297200, 297207, 297073, 297042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Bloodfeaster\_Spawn · - | — | spawn\_condition "txevu", 0, 2, 1 |
| Bloodfeaster\_Signal · 27>28 | e.signal == 1 → event\_started == 0 | signal an\_ukun\_mauler · 297200, 1 • signal a\_decaying\_corpse · 297073, 1 • signal #Ukun\_Bloodfeaster · 297082, 2 • set\_timer "reset", 45 \* 60 \* 1000 • set\_timer "adds", 30 \* 1000 • start 78 |
| Corpse\_Signal · 53 | e.signal == 2 | spawn2 #a\_stonemite\_corpseburrower · 297207, 78, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 #a\_stonemite\_corpseburrower · 297207, 78, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Mauler\_Combat · 63 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| Mauler\_Combat · 65 | otherwise | stop\_timer "OOBcheck" |
| Mauler\_Timer · 71 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Mauler\_Timer · 71>73 | e.timer=="OOBcheck" → NPC.Y \< 242 or NPC.X \< 110 or NPC.X \> 340 | CastSpell 3791, NPC.ID |
| Mauler\_Timer · 71>77 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| Mauler\_Signal · 84 | e.signal == 1 | start 78 |
| Stonemite\_Combat · 105 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| Stonemite\_Combat · 107 | otherwise | stop\_timer "OOBcheck" |
| Stonemite\_Timer · 113 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Stonemite\_Timer · 113>115 | e.timer=="OOBcheck" → NPC.Y \< 242 or NPC.X \< 110 or NPC.X \> 340 | CastSpell 3791, NPC.ID |
| Stonemite\_Timer · 113>119 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| Stonemite\_Spawn · - | — | signal #Ukun\_Bloodfeaster · 297082, 3 |
| Stonemite\_Death · - | — | signal #Ukun\_Bloodfeaster · 297082, 4 |
| Bloodfeaster\_Combat · 134 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| Bloodfeaster\_Combat · 139 | otherwise | stop\_timer "OOBcheck" |
| Bloodfeaster\_Death · - | — | spawn2 feaster · 297042, 0, 0, 209, 456, -420, 0 |
| Controller\_Spawn · - | — | set\_timer "condition", 60 \* 45 \* 1000 |
| Controller\_Timer · - | — | spawn\_condition "txevu", 0, 2, 0 |
| Controller\_Timer · - | — | depop\_all 297207 |
| Controller\_Timer · - | — | stop\_timer "condition" |
| Bloodfeaster\_Timer · 160 | e.timer == "reset" | signal an\_ukun\_mauler · 297200, 3 • signal a\_decaying\_corpse · 297073, 3 • depop\_all 297207 • stop\_timer "reset" • stop\_timer "adds" |
| Bloodfeaster\_Timer · 173>174 | e.timer == "adds" → adds \< 36 | signal a\_decaying\_corpse · 297073, 2 |
| Bloodfeaster\_Timer · 177 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Bloodfeaster\_Timer · 177>179 | e.timer=="OOBcheck" → NPC.Y \< 242 or NPC.X \< 110 or NPC.X \> 340 | CastSpell 3791, NPC.ID |
| Bloodfeaster\_Timer · 177>183 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.spawn 297082 Bloodfeaster\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.timer 297082 Bloodfeaster\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.signal 297082 Bloodfeaster\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.combat 297082 Bloodfeaster\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.death\_complete 297082 Bloodfeaster\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.timer 297200 Mauler\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.signal 297200 Mauler\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.combat 297200 Mauler\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.timer 297207 Stonemite\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.combat 297207 Stonemite\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.spawn 297207 Stonemite\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.death\_complete 297207 Stonemite\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.signal 297073 Corpse\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.spawn 297042 Controller\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'bloodfeaster' Event.timer 297042 Controller\_Timer |

## I01461

**Carp** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Carp.lua)

NPC candidates 200007, 200032, 200035, 200039, 200034, 200033, 200066, 200037, 200036, 200038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Carp\_Combat · 27 | e.joined and not carp\_fake | AddToHateList NPC.HateRandom, 1 • spawn2 Breddan\_Rutyl · 200037, 0, 0, 385.41, -127.15, -60.25, 384.3 • AddToHateList NPC.HateRandom, 1 • spawn2 Fran\_Prisoal · 200036, 0, 0, 393.25, -107.67, -60.25, 391.3 • AddToHateList NPC.HateRandom, 1 • spawn2 Abroan\_Drian · 200038, 0, 0, 385.17, -98.43, -60.25, 384.8 • set\_next\_hp\_event 90 |
| Add\_Death · 47 | carp\_add == 3 and carp\_fake and el:IsMobSpawnedByNpcTypeID(200007) | depop\_all 200007 • AddToHateList NPC.HateRandom, 1 • spawn2 #\_Carprin\_Deatharn · 200007, 0, 0, 384.00, -113.00, -53.78, 386.0 |
| Add\_Death · 51 | carp\_add == 5 | depop\_all 200067 • spawn2 High\_Priest\_Ultor\_Szanvon · 200032, 0, 0, 306.97, 314.78, -70.25, 259.0 |
| Carp\_Death · - | — | spawn2 Avhi\_Escron · 200035, 0, 0, 402.43, 141.60, -60.25, 259.8 |
| Carp\_Death · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 401.79, 125.19, -60.25, 259.8 |
| Carp\_Death · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 413.41, 142.57, -60.25, 259.0 |
| Carp\_Death · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 403.46, 157.51, -60.25, 260.5 |
| Carp\_Death · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 392.19, 142.16, -60.25, 260.5 |
| Avhi\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 401.79, 125.19, -60.25, 259.8 |
| Avhi\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 413.41, 142.57, -60.25, 259.0 |
| Avhi\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 403.46, 157.51, -60.25, 260.5 |
| Avhi\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 392.19, 142.16, -60.25, 260.5 |
| Add\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 401.79, 125.19, -60.25, 259.8 |
| Add\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 413.41, 142.57, -60.25, 259.0 |
| Add\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 403.46, 157.51, -60.25, 260.5 |
| Add\_Slay · - | — | AddToHateList NPC.HateRandom, 1 • spawn2 Reanimated\_Reaver · 200066, 0, 0, 392.19, 142.16, -60.25, 260.5 |
| Avhi\_Spawn · - | — | set\_timer "Avhi", 3600000 |
| Bishop\_Spawn · - | — | set\_timer "Bishop", 3600000 |
| Bishop\_Timer · 89 | e.timer == "Bishop" | stop\_timer 'Bishop' • depop\_all 200039 |
| Vindor\_Spawn · - | — | set\_timer "Vindor", 3600000 |
| Vindor\_Timer · 100 | e.timer == "Vindor" | stop\_timer 'Vindor' • depop\_all 200034 |
| Raex\_Spawn · - | — | set\_timer "Raex", 3600000 |
| Raex\_Timer · 111 | e.timer == "Raex" | stop\_timer 'Raex' • depop\_all 200033 |
| HP\_Spawn · - | — | set\_timer "HP", 3600000 |
| HP\_Timer · 122 | e.timer == "HP" | stop\_timer 'HP' • depop\_all 200032 |
| Avhi\_Timer · 129 | e.timer == "Avhi" | stop\_timer 'Avhi' • depop\_all 200035 • depop\_all 200066 |
| Avhi\_Death · - | — | spawn2 Bishop\_Toluwon · 200039, 0, 0, 261.54, 82.12, -70.25, 4.5 |
| Avhi\_Death · - | — | depop\_all 200066 |
| Bishop\_Death · - | — | spawn2 High\_Priest\_Ultor\_Szanvon · 200067, 0, 0, 306.97, 314.78, -70.25, 259.0 |
| Bishop\_Death · - | — | spawn2 Vindor\_Mawnil · 200034, 33, 0, 325, 325, -71.5, 277.2 |
| Bishop\_Death · - | — | spawn2 Raex\_Pwodill · 200033, 34, 0, 290, 325, -71.5, 277.2 |
| HP\_Death · - | — | spawn2 Tarkil\_Adan · 200040, 0, 0, 309.17, 332.99, -70.25, 265.5 |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.combat 200007 Carp\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.hp 200007 Carp\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200007 Carp\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200032 HP\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.spawn 200032 HP\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.spawn 200035 Avhi\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.timer 200035 Avhi\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200035 Avhi\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.spawn 200039 Bishop\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.timer 200039 Bishop\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200039 Bishop\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.spawn 200034 Vindor\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.timer 200034 Vindor\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.spawn 200033 Raex\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.timer 200033 Raex\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.slay 200035 Avhi\_Slay |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.slay 200066 Add\_Slay |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200037 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200036 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200038 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200034 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Carp' Event.death\_complete 200033 Add\_Death |

## I01478

**champ** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua)

NPC candidates 297001, 297034, 297211, 297209, 297038, 297033, 297036, 297035, 297037, 297040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ChampEvent\_Spawn · - | — | set\_timer "spawnevent", 3 \* 1000 |
| ChampEvent\_Spawn · - | — | spawn\_condition "txevu", 0, 6, 0 |
| ChampEvent\_Timer · 15 | e.timer == "spawnevent" | stop\_timer "spawnevent" • set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 1, ez + 20 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -37, 10, -437, 258 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -69, -97, -433, 112 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -57, -95, -434, 392 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 22, -51, -434, 14 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 22, -39, -434, 258 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 21, 49, -434, 374 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 10, 48, -435, 120 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 54, -98, -434, 30 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 58, -90, -434, 266 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 4, -112, -434, 330 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -3, -120, -434, 76 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 52, 137, -434, 162 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, 62, 133, -434, 404 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -20, 111, -434, 444 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -28, 119, -434, 190 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -84, 145, -434, 297 • spawn2 eq.ChooseRandom(297038,297033,297036), 0, 0, -92, 133, -434, 76 • unique\_spawn #Mastruq\_Champion · 297034, 0, 0, -39, -8, -434, 64 |
| ChampEvent\_Enter · 45 | event\_triggered == 0 | signal #Mastruq\_Champion · 297034, 1 |
| ChampEvent\_Signal · 53 | e.signal == 1 | set\_timer "spawnevent", 1800 \* 1000 |
| ChampEvent\_Signal · 55 | e.signal == 2 | set\_timer "spawnevent", 60 \* 1000 |
| MastruqChampion\_Signal · 61 | e.signal == 1 | MoveTo 0, 0, -430, 130, true • set\_timer "emote1", 3 \* 1000 |
| MastruqChampion\_Signal · 68 | e.signal == 3 | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L72) Boys, cheaters, starting, kindly, broke, fools · hunt |
| MastruqChampion\_Timer · 77 | e.timer == "emote1" | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L79) softies, found, boys · question • stop\_timer "emote1" • set\_timer "emote2", 3 \* 1000 |
| MastruqChampion\_Timer · 81 | e.timer == "emote2" | stop\_timer "emote2" • set\_timer "emote3", 3 \* 1000 |
| MastruqChampion\_Timer · 85 | e.timer == "emote3" | [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L87) Yeah, thinkin, combat, i've, kill · hunt • stop\_timer "emote3" • set\_timer "emote4", 3 \* 1000 |
| MastruqChampion\_Timer · 89 | e.timer == "emote4" | [L91 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L91) Them, themselves, softies, always, travel, packs · directions • stop\_timer "emote4" • set\_timer "emote5", 3 \* 1000 |
| MastruqChampion\_Timer · 93 | e.timer == "emote5" | stop\_timer "emote5" • set\_timer "emote6", 3 \* 1000 |
| MastruqChampion\_Timer · 97 | e.timer == "emote6" | [L99 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L99) toe-to-toe, probably, crumble, warrior, doll • stop\_timer "emote6" • set\_timer "emote7", 3 \* 1000 |
| MastruqChampion\_Timer · 101 | e.timer == "emote7" | [L103 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L103) can't, runt • stop\_timer "emote7" • set\_timer "emote8", 3 \* 1000 |
| MastruqChampion\_Timer · 105 | e.timer == "emote8" | stop\_timer "emote8" • unique\_spawn #The\_Runt · 297209, 0, 0, -50, 0, -438, 132 • set\_timer "emote9", 3 \* 1000 |
| MastruqChampion\_Timer · 110 | e.timer == "emote9" | [L112 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L112) cheaters, shoulder, friends, healing, kindly · standing • stop\_timer "emote9" |
| MastruqChampion\_Timer · 113 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| MastruqChampion\_Timer · 113>115 | e.timer=="OOBcheck" → NPC.X \> 96 or NPC.X \< -120 or NPC.Y \< -190 or NPC.Y \> 190 | CastSpell 3791, NPC.ID |
| MastruqChampion\_Timer · 113>119 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| IxtHsek\_Combat · 126 | e.joined | set\_next\_hp\_event 90 • set\_timer "OOBcheck", 6 \* 1000 |
| IxtHsek\_Combat · 132 | otherwise | stop\_timer "OOBcheck" |
| IxtHsek\_HP · 141 | npc.valid and (npc.NPCTypeID == 297035 or npc.NPCTypeID == 297037 or npc.NPCTypeID == 297040) | [L143 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L143) Don't, fools, stand, kill · hunt • AddToHateList NPC.HateRandom, 1 |
| MastruqChampion\_Combat · 149 | e.joined | set\_next\_hp\_event 20 • set\_timer "OOBcheck", 6 \* 1000 |
| MastruqChampion\_Combat · 152 | otherwise | stop\_timer "OOBcheck" |
| MastruqChampion\_HP · 160 | npc.valid and (npc.NPCTypeID == 297211) | [L162 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/champ.lua#L162) Ugh, Hsek, stronger, fools • AddToHateList NPC.HateTop, 1 |
| TheRunt\_Spawn · - | — | MoveTo 25, 0, -437, 130, true |
| TheRunt\_Spawn · - | — | set\_timer "depop", 600 \* 1000 |
| TheRunt\_Combat · 193 | e.joined | set\_timer "checklist", 1 \* 1000 • set\_timer "OOBcheck", 6 \* 1000 |
| TheRunt\_Combat · 196 | otherwise | stop\_timer "checklist" • stop\_timer "OOBcheck" |
| TheRunt\_Timer · 203>205 | e.timer == "checklist" → hate\_list ~= nil and tonumber(hate\_list) \> 1 | stop\_timer "checklist" • signal a\_mastruq\_gladiator · 297038, 1 • signal a\_noc\_brawler · 297033, 1 • signal a\_ra\`tuk\_bruiser · 297036, 1 • signal #Mastruq\_Champion · 297034, 3 |
| TheRunt\_Timer · 203>205>216 | e.timer == "checklist" → hate\_list ~= nil and tonumber(hate\_list) \> 1 → npc.valid and (npc.NPCTypeID == 297038 or npc.NPCTypeID == 297033 or npc.NPCTypeID == 297036 or npc.NPCTypeID == 297034) | AddToHateList NPC.HateRandom, 1 |
| TheRunt\_Timer · 221 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| TheRunt\_Timer · 221>223 | e.timer=="OOBcheck" → NPC.X \> 96 or NPC.X \< -120 or NPC.Y \< -190 or NPC.Y \> 190 | CastSpell 3791, NPC.ID |
| TheRunt\_Timer · 221>227 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| TheRunt\_Timer · 230 | e.timer=="depop" | depop 297211 • depop 297034 • depop\_all 297038 • depop\_all 297036 • depop\_all 297033 • depop\_all 297035 • depop\_all 297037 • depop\_all 297040 • signal Champ\_Event · 297001, 2 • depop\_all 297209 |
| TheRunt\_Death · - | — | signal a\_mastruq\_gladiator · 297038, 2 |
| TheRunt\_Death · - | — | signal a\_noc\_brawler · 297033, 2 |
| TheRunt\_Death · - | — | signal a\_ra\`tuk\_bruiser · 297036, 2 |
| TheRunt\_Death · - | — | unique\_spawn #Ixt\_Hsek\_Syat · 297211, 0, 0, -93, 121, -435, 194 |
| TheRunt\_Death · - | — | signal #Mastruq\_Champion · 297034, 2 |
| TheRunt\_Death · - | — | spawn2 eq.ChooseRandom(297040,297035,297037), 0, 0, -37, 10, -437, 258 |
| TheRunt\_Death · - | — | spawn2 eq.ChooseRandom(297040,297035,297037), 0, 0, -69, -97, -433, 112 |
| TheRunt\_Death · - | — | spawn2 eq.ChooseRandom(297040,297035,297037), 0, 0, -57, -95, -434, 392 |
| ArenaMobs\_Signal · 257 | e.signal == 1 | stop\_timer "animation" |
| ArenaMobs\_Signal · 262 | e.signal == 2 | start 77 |
| ArenaMobs\_Spawn · - | — | set\_timer "animation", 10 \* 1000 |
| ArenaMobs\_Timer · 272 | e.timer == "animation" | DoAnim eq.ChooseRandom(1,2,5,6,8,84,85) |
| ArenaMobs\_Timer · 274 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| ArenaMobs\_Timer · 274>276 | e.timer=="OOBcheck" → NPC.X \> 96 or NPC.X \< -120 or NPC.Y \< -190 or NPC.Y \> 190 | CastSpell 3791, NPC.ID |
| ArenaMobs\_Timer · 274>280 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| KillableArena\_Combat · 287 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| KillableArena\_Combat · 289 | otherwise | stop\_timer "OOBcheck" |
| KillableArena\_Timer · 296 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| KillableArena\_Timer · 296>298 | e.timer=="OOBcheck" → NPC.X \> 96 or NPC.X \< -120 or NPC.Y \< -190 or NPC.Y \> 190 | CastSpell 3791, NPC.ID |
| KillableArena\_Timer · 296>302 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| IxtHsek\_Timer · 309 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| IxtHsek\_Timer · 309>311 | e.timer=="OOBcheck" → NPC.X \> 96 or NPC.X \< -120 or NPC.Y \< -190 or NPC.Y \> 190 | CastSpell 3791, NPC.ID |
| IxtHsek\_Timer · 309>315 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| IxtHsek\_Timer · 318 | e.timer=="depop" | depop 297211 • depop 297034 • depop\_all 297038 • depop\_all 297036 • depop\_all 297033 • depop\_all 297035 • depop\_all 297037 • depop\_all 297040 • signal Champ\_Event · 297001, 1 |
| IxtHsek\_Spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| IxtHsek\_Spawn · - | — | MoveTo 25, 0, -437, 195, true |
| IxtHsek\_Death · - | — | depop\_with\_timer 297001 |
| IxtHsek\_Death · - | — | unique\_spawn arena · 297041, 0, 0, -108, -30, -439, 385 |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.spawn 297001 ChampEvent\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.enter 297001 ChampEvent\_Enter |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297001 ChampEvent\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.signal 297001 ChampEvent\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297034 MastruqChampion\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297034 MastruqChampion\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.signal 297034 MastruqChampion\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.hp 297034 MastruqChampion\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.spawn 297034 MastruqChampion\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.hp 297211 IxtHsek\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297211 IxtHsek\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297211 IxtHsek\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.spawn 297211 IxtHsek\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.death\_complete 297211 IxtHsek\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297209 TheRunt\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.spawn 297209 TheRunt\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297209 TheRunt\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.death\_complete 297209 TheRunt\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.spawn 297038 ArenaMobs\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297038 ArenaMobs\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.signal 297038 ArenaMobs\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.spawn 297033 ArenaMobs\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297033 ArenaMobs\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.signal 297033 ArenaMobs\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.spawn 297036 ArenaMobs\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297036 ArenaMobs\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.signal 297036 ArenaMobs\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297038 KillableArena\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297033 KillableArena\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297036 KillableArena\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297035 KillableArena\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297035 KillableArena\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297037 KillableArena\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297037 KillableArena\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.combat 297040 KillableArena\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'champ' Event.timer 297040 KillableArena\_Timer |

## I01479

**circle of drakes** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua)

NPC candidates 343392

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| update\_task · 67 | element\_id \> 0 | get\_clients get\_clients |
| add\_circle\_drake · 81 | circle\_count == 1 | [L82 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L82) circle, drake, place, takes |
| add\_circle\_drake · 83 | circle\_count == 2 | [L84 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L84) circle, second, drake, place, takes |
| add\_circle\_drake · 85 | circle\_count == 3 | [L86 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L86) increasing, circle, drake, magic, place |
| add\_circle\_drake · 87 | circle\_count == 4 | [L88 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L88) nearing, circle, fourth, drake, place |
| add\_circle\_drake · 89 | circle\_count == 5 | [L90 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L90) trembles, beneath, circle, energy, ground |
| add\_circle\_drake · - | — | Depop |
| add\_circle\_drake · 97 | circle | spawn2 drake\_magus · 343726, 0, 0, circle.x, circle.y, circle.z, circle.h |
| spawn\_wave · - | — | spawn2 wave.npc\_id, 0, 0, spawn.x, spawn.y, spawn.z, spawn.h |
| spawn\_wave · - | — | MoveTo spawn.wp.x, spawn.wp.y, spawn.wp.z, spawn.wp.h, true |
| spawn\_wave · - | — | SetEntityVariable "wp", "1" |
| spawn\_wave · - | — | set\_timer "check\_wp", 500, drake |
| controller\_spawn · - | — | set\_timer "tick", 5 \* 1000 |
| controller\_timer · 116 | not started | get\_clients get\_clients true |
| controller\_timer · 116>118 | not started → #clients \>= 3 or has\_gm | [L119 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L119) distance, flapping, wings, hear |
| controller\_timer · 122>124 | started and wave\_count \<= #waves → now \>= next\_wave\_time | [L125 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L125) distance, flapping, builds, picks, wind • spawn\_wave spawn\_wave wave • update\_task update\_task wave.update |
| drake\_combat · 137 | e.joined | set\_timer "deaggro", 30 \* 1000 |
| drake\_combat · 139 | otherwise | MoveTo NPC.WaypointX, NPC.WaypointY, NPC.WaypointZ, NPC.WaypointH, true |
| drake\_timer · 145 | e.timer == "deaggro" | [L147 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L147) Drake, attention, reaching, focuses, circle, magus • stop\_timer "deaggro" • set\_timer "reenable\_aggro", 8 \* 1000 |
| drake\_timer · 151 | e.timer == "reenable\_aggro" | stop\_timer "reenable\_aggro" |
| drake\_timer · 154>156>158 | e.timer == "check\_wp" and not NPC:IsEngaged() and not NPC:IsMoving() → NPC:CalculateDistance(NPC.WaypointX, NPC.WaypointY, NPC.WaypointZ) \< 5 → wp == 1 | SetEntityVariable "wp", "2" • MoveTo waypoints.last.x, waypoints.last.y, waypoints.last.z, waypoints.last.h, true |
| drake\_timer · 154>156>161 | e.timer == "check\_wp" and not NPC:IsEngaged() and not NPC:IsMoving() → NPC:CalculateDistance(NPC.WaypointX, NPC.WaypointY, NPC.WaypointZ) \< 5 → wp == 2 | stop\_timer "check\_wp" • add\_circle\_drake add\_circle\_drake NPC |
| drake\_death · 172 | drake\_count == 16 | [L173 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/circle_of_drakes.lua#L173) appear, center, circle, drakes, object • unique\_spawn Draconic\_Focus · 343173, 0, 0, 230.0, -57.0, -22.0, 0.0 • update\_task update\_task kill\_last\_wave |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 343392 controller\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 343392 controller\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat drake\_npc\_id drake\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer drake\_npc\_id drake\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete drake\_npc\_id drake\_death |

## I01480

**cloaked** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/cloaked.lua)

NPC candidates 20290, 20291, 20292

**Inputs** · hail \| bard15 \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CloakedSay · 23 | qglobals\["bard15"\] == "5" and e.message:findi("hail") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/cloaked.lua#L24) impression, distinct, towards, sizing, cloak • set\_timer "startevent", 10000 |
| CloakedTimer · - | — | [L32 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/cloaked.lua#L32) movement, shadows, begins, corner, figure |
| CloakedTimer · 34 | bard\_client.valid and bard\_client.Class == Class.BARD | spawn2 a\_malignant\_shadow · 20291, 0, 0, bard\_client.X + 100, bard\_client.Y, bard\_client:FindGroundZ(bard\_client.X + 100, bard\_client.Y, bard\_client.Z) + 5, bard\_client.Heading • spawn2 a\_malignant\_shadow · 20291, 0, 0, bard\_client.X - 100, bard\_client.Y, bard\_client:FindGroundZ(bard\_client.X - 100, bard\_client.Y, bard\_client.Z) + 5, bard\_client.Heading • spawn2 a\_malignant\_shadow · 20291, 0, 0, bard\_client.X, bard\_client.Y + 100, bard\_client:FindGroundZ(bard\_client.X, bard\_client.Y, bard\_client.Z + 100) + 5, bard\_client.Heading • spawn2 a\_malignant\_shadow · 20291, 0, 0, bard\_client.X, bard\_client.Y - 100, bard\_client:FindGroundZ(bard\_client.X, bard\_client.Y, bard\_client.Z - 100) + 5, bard\_client.Heading |
| CloakedTimer · - | — | depop |
| MalignantSpawn · 48 | bard\_client.valid and bard\_client.Class == Class.BARD | AddToHateList bard\_client, 500 |
| MalignantDeath · 55 | death\_count == 10 | spawn2 #a\_shadow\_thief · 20292, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| MalignantDeath · - | — | spawn2 a\_malignant\_shadow · 20291, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH |
| ThiefSpawn · - | — | set\_next\_hp\_event 25 |
| ThiefHp · - | — | CastSpell 3070, NPC.ID |
| ThiefDeath · - | — | depop\_all 20291 |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.spawn 20290 CloakedSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.say 20290 CloakedSay |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.timer 20290 CloakedTimer |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.spawn 20291 MalignantSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.death\_complete 20291 MalignantDeath |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.spawn 20292 ThiefSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.hp 20292 ThiefHp |
| event\_encounter\_load · - | — | register\_npc\_event "cloaked" Event.death\_complete 20292 ThiefDeath |

## I01481

**clues** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/clues.lua)

NPC candidates 343433

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_death · 20 | kill\_count \> 50 and not dropped and math.random(3) == 1 | AddItem variable clue · 1 |
| bentwing\_spawn · - | — | set\_timer "emote", 40 \* 1000 |
| bentwing\_timer · - | — | [L47 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/clues.lua#L47) Bentwing, Bloodthirsty, screeches, searches, food |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 343433 bentwing\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 343433 bentwing\_timer |
| event\_encounter\_load · - | — | register\_player\_event Event.loot player\_loot |

## I01482

**cragbeasts** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/cragbeasts.lua)

NPC candidates 289045, 289034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_hatchlings · - | — | spawn2 a\_cragbeast\_hatchling · 289034, 0, 0, -2008.0, 133.0, 250.0, 505.0 |
| spawn\_hatchlings · - | — | spawn2 a\_cragbeast\_hatchling · 289034, 0, 0, -1923.0, 138.0, 251.0, 53.0 |
| spawn\_hatchlings · - | — | spawn2 a\_cragbeast\_hatchling · 289034, 0, 0, -2075.0, 168.0, 251.0, 507.0 |
| spawn\_hatchlings · - | — | spawn2 a\_cragbeast\_hatchling · 289034, 0, 0, -1944.0, 222.0, 251.0, 384.0 |
| spawn\_hatchlings · - | — | spawn2 a\_cragbeast\_hatchling · 289034, 0, 0, -2075.0, 235.0, 250.0, 212.0 |
| spawn\_hatchlings · - | — | spawn2 a\_cragbeast\_hatchling · 289034, 0, 0, -1978.0, 271.0, 251.0, 510.0 |
| trigger\_spawn · - | — | set\_timer "check\_proximity", 2000 |
| trigger\_timer · 21>22 | e.timer == "check\_proximity" → #NPC:GetClientsInProximity(150) \>= trigger\_player\_count | [L23 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/cragbeasts.lua#L23) disturbed, nest • spawn\_hatchlings spawn\_hatchlings • depop |
| hatchling\_death · 31 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(289034) | spawn2 #an\_enraged\_maternal\_cragbeast · 289036, 0, 0, -1964.0, 193.0, 250.0, 279.00 |
| event\_encounter\_load · - | — | register\_npc\_event "cragbeasts" Event.spawn 289045 trigger\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "cragbeasts" Event.timer 289045 trigger\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "cragbeasts" Event.death\_complete 289034 hatchling\_death |

## I01483

**death comes swiftly** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/death_comes_swiftly.lua)

**Inputs** · crawling\_warder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_death · 5>8 | warders \< 5 and not e.killed:IsPet() and e.killed.Name:match("crawling\_warder") → warders == 5 | unique\_spawn Lair\_Mistress · 339296, 0, 0, 432, 2277, 202, 143 |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |

## I01484

**diving for lavarocks** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/diving_for_lavarocks.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| try\_emote · 13>15 | emote\_count \< emote\_number and kill\_count \>= req.min → math.random() \< chance | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/diving_for_lavarocks.lua#L16) slightly, echoing, tunnels, ground, shakes |
| zone\_death · 24 | not e.killed:IsPet() | try\_emote try\_emote |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |

## I01485

**dragons egg** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/dragons_egg.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_spawn · 3 | not player:IsPet() and player.Y \>= 600 and math.random() \<= 0.50 | AddItem ? #81909 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn\_zone 10 zone\_spawn |

## I01486

**drake eggs** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/drake_eggs.lua)

NPC candidates 339184

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| drake\_spawn · 3 | NPC.Sp2 == 277936 | AddItem Stillmoon Drake Egg #49022 · 1 |
| drake\_death · 10 | NPC.Sp2 == 277936 | spawn2 a\_Goblin\_Guard · 339114, 0, 0, 169, 1101, 43, 9 • spawn2 a\_guardian\_statue · 339297, 0, 0, 191, 1135, 45, 494 • spawn2 a\_guardian\_statue · 339297, 0, 0, 138, 1130, 44, 38 • SetAppearance 3 • spawn2 a\_dead\_contact · 339298, 0, 0, 175, 1165, 45, 98 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 339184 drake\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 339184 drake\_death |

## I01487

**druid 1 5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/druid_1_5.lua)

NPC candidates 280090, 280091, 280069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1511, 974, 518, 380 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1468, 897, 518, 492 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1376, 948, 518, 432 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1381, 988, 518, 180 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1378, 1006, 517, 180 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1397, 1012, 518, 180 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1274, 1165, 468, 304 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1257, 1030, 468, 432 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1308, 1115, 468, 432 |
| RC\_Spawn · - | — | spawn2 Reborn · 280069, 0, 0, 1202, 1055, 468, 50 |
| RC\_Spawn · - | — | set\_timer "depop", 15\*60\*1000 |
| RC\_Timer · 21 | e.timer=="depop" | stop\_timer "depop" • depop • depop\_all 280069 • depop\_all 280091 |
| Jugg\_Spawn · - | — | set\_timer "depop", 15\*60\*1000 |
| Jugg\_Combat · 34 | e.joined | set\_timer "conduit", 7\*1000 • set\_timer "checkleash", 1\*1000 |
| Jugg\_Combat · 37 | otherwise | stop\_timer "conduit" • stop\_timer "checkleash" |
| Jugg\_Timer · 44 | e.timer=="depop" | stop\_timer "depop" • depop • depop\_all 280069 • depop\_all 280090 |
| Jugg\_Timer · 49 | e.timer=="conduit" | stop\_timer "conduit" • CastSpell 5800, NPC.HateTop.ID • set\_timer "conduit", 20\*1000 |
| Jugg\_Timer · 53>54 | e.timer == "checkleash" → NPC:CalculateDistance(1451,957,517) \> 95 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| Reborn\_Death · 64 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(280069) | spawn2 #Noc\_Juggernaut · 280091, 0, 0, 1451.65, 957.84, 517.86, 432 • depop\_all 280090 |
| event\_encounter\_load · - | — | register\_npc\_event 'druid\_1\_5' Event.timer 280090 RC\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'druid\_1\_5' Event.spawn 280090 RC\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'druid\_1\_5' Event.combat 280091 Jugg\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'druid\_1\_5' Event.timer 280091 Jugg\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'druid\_1\_5' Event.spawn 280091 Jugg\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'druid\_1\_5' Event.death\_complete 280069 Reborn\_Death |

## I01488

**emoush** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/emoush.lua)

NPC candidates 342052, 342053, 342054, 342055, 342060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Emoush\_Spawn · - | — | set\_timer "spawn", 1 \* 1000 |
| Emoush\_Combat · 12 | e.joined | set\_timer "aoe", 60 \* 1000 |
| Emoush\_Signal · 18 | e.signal == 1 | make\_attackable make\_attackable NPC, true • PowerUp PowerUp e |
| Emoush\_Signal · 22 | e.signal == 2 | [L25 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/emoush.lua#L25) mystics, awaken, fallen • make\_attackable make\_attackable NPC, false |
| Emoush\_Timer · 30 | e.timer == "spawn" | unique\_spawn #Mystic\_Shiflor · 342054, 0, 0, -165, 1946, -3, 45 • unique\_spawn #Mystic\_Braggle · 342053, 0, 0, -68, 1965, 0, 427 • unique\_spawn #Mystic\_Griknok · 342055, 0, 0, -141, 2040, -8.15, 244 • stop\_timer e.timer |
| Emoush\_Timer · 35 | e.timer == "aoe" | CastSpell 5715, NPC.ID |
| Emoush\_Death · - | — | depop\_all 342060 |
| PowerUp · - | — | SetHP NPC.HP + 100000 |
| PowerUp · - | — | [L52 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/emoush.lua#L52) Emoush, increases, trembles, power |
| Add\_Death · - | — | SetAppearance 3 • spawn2 unconscious\_mystic · 342060, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Add\_Death · - | — | [L65 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/emoush.lua#L65) unconscious, goblin, ground, mystic, falls |
| Add\_Death · 66 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(342053) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(342054) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(342055) | signal Emoush\_the\_Destroyer · 342052, 1 |
| Unconscious\_spawn · - | — | set\_timer "repop", 3 \* 60 \* 1000 |
| Unconscious\_timer · - | — | stop\_timer e.timer |
| Unconscious\_timer · 77>78 | e.timer == "repop" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(342054) | unique\_spawn #Mystic\_Shiflor · 342054, 0, 0, -165, 1946, -3, 45 |
| Unconscious\_timer · 77>81 | e.timer == "repop" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(342053) | unique\_spawn #Mystic\_Braggle · 342053, 0, 0, -68, 1965, 0, 427 |
| Unconscious\_timer · 77>84 | e.timer == "repop" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(342055) | unique\_spawn #Mystic\_Griknok · 342055, 0, 0, -141, 2040, -8.15, 244 |
| Unconscious\_timer · 77 | e.timer == "repop" | depop\_all 342060 • signal Emoush\_the\_Destroyer · 342052, 2 |
| Unconscious\_timer · 90 | e.timer == "liedown" | SetAppearance 3 |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 342052 Emoush\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 342052 Emoush\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 342052 Emoush\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 342052 Emoush\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 342052 Emoush\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 342053 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 342054 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 342055 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 342060 Unconscious\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 342060 Unconscious\_timer |

## I01489

**execution** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua)

NPC candidates 281138, 281139, 281142, 281140, 281143, 281141, 281144, 281123, 281119, 281124

**Inputs** · i wish to enter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trigger\_Spawn · - | — | set\_timer "delay", 2000 |
| Trigger\_Signal · 26 | e.signal == 1 | stop\_timer "failtimer" • set\_timer "ejectemote", 425 \* 1000 |
| Trigger\_Timer · 34 | e.timer == "delay" | stop\_timer "delay" • set\_proximity NPC.X-35, NPC.X+35, NPC.Y-35, NPC.Y+35, -999999, 999999, true |
| Trigger\_Timer · 38 | e.timer == "ejecttimer" | stop\_timer "ejecttimer" • depop\_all 281139 • depop\_all 281140 • depop\_all 281141 • depop\_all 281142 • depop\_all 281143 • depop\_all 281144 • depop\_all 281119 • depop\_all 281117 • depop\_all 281123 • depop\_all 281124 |
| Trigger\_Timer · 38>55 | e.timer == "ejecttimer" → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, trial\_x, trial\_y, trial\_z, 250, -1515, -289, -14, 60, "A mysterious force translocates you." |
| Trigger\_Timer · 38>57>59>60 | e.timer == "ejecttimer" → otherwise → client\_e ~= nil and client\_e.valid → client\_e:CalculateDistance(trial\_x, trial\_y, trial\_z) \<= 180 | [L62 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L62) translocates, mysterious, force • MovePC 281, -1515, -289, -14, 60 |
| Trigger\_Timer · 70 | e.timer == "startevent" | stop\_timer "startevent" • unique\_spawn Pixtt\_Tixxrt\_Kvrok · 281123, 0, 0, -490, -1944, 90, 1 • unique\_spawn #Executioner\_Hexxt\_Xocik · 281119, 0, 0, -538, -1964, 78, 1 • unique\_spawn #Kreshin\_Silentcog · 281124, 0, 0, -421, -1916, 90, 385 • spawn2 a\_mastruq\_spiritbrute · 281142, 0, 0, -408, -1859, 78, 381 • spawn2 a\_mastruq\_spiritbrute · 281142, 0, 0, -572, -1859, 78, 129 • unique\_spawn a\_kyv\_bloodhunter · 281139, 0, 0, -465, -1965, 86, 1 • spawn2 a\_mastruq\_spiritbrute · 281143, 0, 0, -462, -1897, 78, 252 • spawn2 a\_mastruq\_spiritbrute · 281143, 0, 0, -516, -1897, 78, 252 • unique\_spawn a\_kyv\_bloodhunter · 281140, 0, 0, -516, -1965, 86, 1 • unique\_spawn a\_mastruq\_spiritbrute · 281144, 0, 0, -403, -1918, 86, 387 • spawn2 a\_kyv\_bloodhunter · 281141, 0, 0, -574, -1969, 78, 68 • spawn2 a\_kyv\_bloodhunter · 281141, 0, 0, -406, -1969, 78, 450 • set\_timer "wave1", 10 \* 1000 |
| Trigger\_Timer · 87 | e.timer == "wave1" | stop\_timer "wave1" • signal a\_kyv\_bloodhunter · 281139, 1 • signal a\_mastruq\_spiritbrute · 281142, 1 • set\_timer "wave2", 120 \* 1000 |
| Trigger\_Timer · 92 | e.timer == "wave2" | stop\_timer "wave2" • signal a\_kyv\_bloodhunter · 281140, 1 • signal a\_mastruq\_spiritbrute · 281143, 1 • set\_timer "wave3", 120 \* 1000 |
| Trigger\_Timer · 97 | e.timer == "wave3" | stop\_timer "wave3" • signal a\_kyv\_bloodhunter · 281141, 1 • signal a\_mastruq\_spiritbrute · 281144, 1 • set\_timer "wave4", 120 \* 1000 |
| Trigger\_Timer · 102 | e.timer == "wave4" | stop\_timer "wave4" • signal Pixtt\_Tixxrt\_Kvrok · 281123, 1 • signal #Executioner\_Hexxt\_Xocik · 281119, 1 • spawn2 Trixxrt\`s\_Guardsman · 281117, 0, 0, -510, -1968, 86, 1 • spawn2 Trixxrt\`s\_Guardsman · 281117, 0, 0, -468, -1968, 86, 1 • set\_timer "failtimer", 180 \* 1000 |
| Trigger\_Timer · 109 | e.timer == "ejectemote" | stop\_timer "ejectemote" • signal #Kreshin\_Silentcog · 281124, 2 • set\_timer "ejecttimer", 25 \* 1000 |
| Trigger\_Timer · 113 | e.timer == "failtimer" | stop\_timer "failtimer" • signal #Executioner\_Hexxt\_Xocik · 281119, 2 • signal #Kreshin\_Silentcog · 281124, 3 • set\_timer "ejecttimer", 20 \* 1000 |
| Trigger\_proximity\_say · 123>125>127>131 | e.message:findi("i wish to enter") → client:GetItemIDAt(Slot.Cursor) == 67415 → event\_flag == 0 → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, NPC.X, NPC.Y, NPC.Z, 75, -480, -1789, 78, 256 |
| Trigger\_proximity\_say · 123>125>127>134 | e.message:findi("i wish to enter") → client:GetItemIDAt(Slot.Cursor) == 67415 → event\_flag == 0 → otherwise | MovePC 281, -480, -1789, 78, 256 |
| Trigger\_proximity\_say · 123>125>127 | e.message:findi("i wish to enter") → client:GetItemIDAt(Slot.Cursor) == 67415 → event\_flag == 0 | set\_timer "startevent", 500 |
| Trigger\_proximity\_say · 123>125>143 | e.message:findi("i wish to enter") → client:GetItemIDAt(Slot.Cursor) == 67415 → otherwise | [L144 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L144) Maybe, appears, device, reset |
| Trigger\_proximity\_say · 123>146 | e.message:findi("i wish to enter") → otherwise | [L147 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L147) Nothing, required, happens, missing |
| MoveGroup · 153>159>162>164 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 281, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| Wavefour\_Signal · - | — | [L194 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L194) Seems, Kreshin, Prepare, Xocik, underestimated, yourselves, intruders, friends, happens · hunt, conflict, question |
| Executioner\_Signal · 198 | e.signal==1 | [L199 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L199) Tixxrt, matter, cost, slay, wish · hunt • start 47 |
| Executioner\_Signal · 201 | e.signal==2 | [L203 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L203) Muramites, innocent, platform, friends, stopped, laughs · request, conflict |
| Kreshin\_Signal · 211 | e.signal==1 | [L212 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L212) entrance, rescuing, allowed, courts, holds · gratitude |
| Kreshin\_Signal · 214 | e.signal==2 | [L215 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L215) hurry, leave, shown, soon · standing |
| Kreshin\_Signal · 216 | e.signal==3 | SetAppearance 3 |
| Kreshin\_Trade · 223>224 | event\_success == 1 → ? #67415 | [L225 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L225) Taminoa, investigate, decipher, vital, done, safe · request, gratitude • SummonItem ? #67415 • SummonItem ? #67401 |
| Kreshin\_Trade · 229 | otherwise | [L230 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/execution.lua#L230) You've, pleading, looks, eyes |
| Kreshin\_Trade · - | — | return\_items NPC, player, e.trade |
| Executioner\_Death · - | — | signal Trigger\_Qinimi\_1 · 281138, 1 |
| Executioner\_Death · - | — | signal #Kreshin\_Silentcog · 281124, 1 |
| Pixtt\_Death · - | — | signal #Executioner\_Hexxt\_Xocik · 281119, 3 |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.spawn 281138 Trigger\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.timer 281138 Trigger\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.proximity\_say 281138 Trigger\_proximity\_say |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281138 Trigger\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281139 Waveone\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281142 Waveone\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281140 Wavetwo\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281143 Wavetwo\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281141 Wavethree\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281144 Wavethree\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281123 Wavefour\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281119 Executioner\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.death\_complete 281119 Executioner\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.death\_complete 281123 Pixtt\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.signal 281124 Kreshin\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'execution' Event.trade 281124 Kreshin\_Trade |

## I01490

**fanning the flames** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/fanning_the_flames.lua)

NPC candidates 342115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| bridge\_spawn · - | — | set\_timer "tick", 5 \* 1000 |
| bridge\_timer · 50 | not last\_shake\_time or (now - last\_shake\_time) \>= 20 | get\_clients\_in\_proximity get\_clients\_in\_proximity NPC |
| bridge\_timer · 50>52 | not last\_shake\_time or (now - last\_shake\_time) \>= 20 → #clients \> 0 | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/fanning_the_flames.lua#L54) violently, platform, shudders, causing, footing |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 342115 bridge\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 342115 bridge\_timer |

## I01491

**forbins elixir** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/forbins_elixir.lua)

**Inputs** · lavaspinner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| try\_emote · 19>21 | emote\_count \< emote\_number and kill\_count \>= req.min → math.random() \< chance | [L22 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/forbins_elixir.lua#L22) slightly, echoing, tunnels, ground, shakes |
| try\_add\_poison\_sacs · - | — | AddItem Poison Sac #48143 · 1 |
| zone\_death · 55 | emote\_count \< 4 and not e.killed:IsPet() and e.killed.Name:find("lavaspinner") | try\_emote try\_emote |
| player\_enter\_zone · - | — | try\_add\_poison\_sacs try\_add\_poison\_sacs |
| event\_encounter\_load · - | — | try\_add\_poison\_sacs try\_add\_poison\_sacs |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |
| event\_encounter\_load · - | — | register\_player\_event Event.enter\_zone player\_enter\_zone |

## I01492

**gaz** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gaz.lua)

NPC candidates 301031, 301062, 301084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Controller\_Spawn · - | — | set\_timer "spawnevent", 3 \* 1000 |
| Controller\_Timer · 7 | e.timer == "spawnevent" | stop\_timer "spawnevent" • SetAppearance 3 • unique\_spawn a\_slumbering\_beast · 301034, 0, 0, 677, -419, -816.125, 0 • spawn2 Ikaav\_Dreamweaver · 301031, 0, 0, 632, -328, -821.125, 128 • spawn2 Ikaav\_Dreamweaver · 301031, 0, 0, 748, -352, -819.5, 256 • spawn2 Ikaav\_Dreamweaver · 301031, 0, 0, 681, -476, -827.75, 462 |
| Controller\_Timer · 22 | e.timer == "respawn" | stop\_timer "respawn" • SetAppearance 3 • unique\_spawn a\_slumbering\_beast · 301034, 0, 0, 677, -419, -816.125, 0 • spawn2 Ikaav\_Dreamweaver · 301031, 0, 0, 632, -328, -821.125, 128 • spawn2 Ikaav\_Dreamweaver · 301031, 0, 0, 748, -352, -819.5, 256 • spawn2 Ikaav\_Dreamweaver · 301031, 0, 0, 681, -476, -827.75, 462 |
| Controller\_Signal · 41>43 | e.signal == 1 → reset == 0 | depop\_all 301031 • depop\_all 301034 • depop\_all 301062 • set\_timer "respawn", 1800 \* 1000 |
| Dream\_Combat · 58 | e.joined | set\_timer "aggrolink", 3 \* 1000 |
| Dream\_Combat · 60 | otherwise | stop\_timer "aggrolink" |
| Dream\_Timer · 66>69 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 301031) | AddToHateList NPC.HateRandom, 1 |
| Dream\_Death · 78 | not el:IsMobSpawnedByNpcTypeID(301031) and el:IsMobSpawnedByNpcTypeID(301034) | [L84 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gaz.lua#L84) gargantuan, awakens, beneath, shakes, beast • depop\_all 301034 • spawn2 #Gazz\_the\_Gargantuan · 301062, 0, 0, 677, -419, -816, 0 |
| Gaz\_Death · - | — | depop\_with\_timer 301084 |
| Gaz\_Combat · 93 | e.joined | stop\_timer 'reset' • set\_timer 'aeramp', 30 \* 1000 |
| Gaz\_Combat · 96 | otherwise | set\_timer 'reset', 1200 \* 1000 • stop\_timer 'aeramp' • stop\_timer 'reflect' • stop\_timer 'detonate' |
| Gaz\_Timer · 105 | e.timer == 'reset' | signal gaz\_controller · 301084, 1 |
| Gaz\_Timer · 107 | e.timer=='aeramp' | [L112 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gaz.lua#L112) Gazz, Gargantuan, directions, flailing, muscular, begins, slows • stop\_timer 'aeramp' • set\_timer 'detonate', 5 \* 1000 • set\_timer 'reflect', 30 \* 1000 |
| Gaz\_Timer · 119 | e.timer=='reflect' | [L128 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gaz.lua#L128) Gazz, Gargantuan, shattering, unleashes, earth, picks, speed • stop\_timer 'reflect' • stop\_timer 'detonate' • set\_timer 'aeramp', 30 \* 1000 • CastSpell 5822, 0 |
| Gaz\_Timer · 134 | e.timer=='detonate' | CastSpell 2490, 0 |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.death\_complete 301031 Dream\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.combat 301031 Dream\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.timer 301031 Dream\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.death\_complete 301062 Gaz\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.combat 301062 Gaz\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.timer 301062 Gaz\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.timer 301084 Controller\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.spawn 301084 Controller\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'gaz' Event.signal 301084 Controller\_Signal |

## I01493

**ghosts** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ghosts.lua)

NPC candidates 289046, 289035, 289040, 290050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1391.0, 832.0, 396.0, 60.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1358.0, 940.0, 394.0, 135.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1310.0, 778.0, 396.0, 165.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1290.0, 768.0, 396.0, 452.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1310.0, 999.0, 396.0, 158.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1254.0, 931.0, 394.0, 353.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1215.0, 861.0, 396.0, 408.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · - | — | spawn2 get\_random\_ghost(), 0, 0, -1292.0, 998.0, 396.0, 383.0 • get\_random\_ghost get\_random\_ghost |
| spawn\_ghosts · 29 | spawns\[i\].valid | SetEntityVariable "spawn\_on\_death", "1" |
| trigger\_spawn · - | — | set\_timer "check\_proximity", 2000 |
| trigger\_timer · 45>46 | e.timer == "check\_proximity" → #NPC:GetClientsInProximity(150) \>= trigger\_player\_count | [L47 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ghosts.lua#L47) Mournful, While, despairing, menacing, suddenly, carry, level • spawn\_ghosts spawn\_ghosts • depop |
| ghost\_death · 55 | NPC:EntityVariableExists("spawn\_on\_death") | spawn2 get\_random\_ghost(), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • get\_random\_ghost get\_random\_ghost |
| ghost\_death · 57 | otherwise | spawn2 #Garjah\_Zotaki · 289033, 0, 0, -1284.00, 904.00, 395.92, 170.00 • signal zone\_status · 289044, 1 |
| event\_encounter\_load · - | — | register\_npc\_event "ghosts" Event.spawn 289046 trigger\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "ghosts" Event.timer 289046 trigger\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "ghosts" Event.death\_complete 289035 ghost\_death |
| event\_encounter\_load · - | — | register\_npc\_event "ghosts" Event.death\_complete 289040 ghost\_death |
| event\_encounter\_load · - | — | register\_npc\_event "ghosts" Event.death\_complete 290050 ghost\_death |

## I01494

**goblin dojo** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua)

NPC candidates 340616, 340624, 340619, 340618

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| move\_npcs · 98 | npc.valid and wave\_npc.dst | MoveTo wave\_npc.dst.x, wave\_npc.dst.y, wave\_npc.dst.z, wave\_npc.dst.h, true |
| make\_wave\_aggro · 117 | npc.valid | make\_aggro make\_aggro npc • set\_timer "tick", 5 \* 1000, npc |
| say\_emote · - | — | [L125 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L125) variable |
| say\_emote · 126 | animate | DoAnim 111, 7 |
| signal\_emote · 133 | npc.valid | say\_emote say\_emote npc, animate, msg |
| do\_dojo\_leash\_check · 140 | x \< dojo\_area.min\_x or x \> dojo\_area.max\_x or y \< dojo\_area.min\_y or y \> dojo\_area.max\_y | CastSpell 3230, npc.ID |
| reset\_wave · 155 | depop | depop\_all wave\_npc.id |
| sensei\_spawn · - | — | set\_timer "tick", 5 \* 1000 |
| sensei\_timer · 198 | state == states.none and #get\_clients(start\_area) \> 0 | say\_emote say\_emote NPC, true, "Storm Reach Sensei says, 'Welcome to the Storm Reach Dojo. I am pleased that you have taken up our humble challenge. As soon as you are ready, bring at least six of your fellows into the dojo and we shall begin. Be aware that this is a contest to the death. Do not enter the dojo unless you are pre |
| sensei\_timer · 201 | state == states.start.move | MoveTo sensai\_loc.x, sensai\_loc.y, sensai\_loc.z, sensai\_loc.h, true |
| sensei\_timer · 204 | state == states.start.wait | get\_clients get\_clients dojo\_area, true |
| sensei\_timer · 204>206 | state == states.start.wait → #clients \>= 6 or has\_gm | say\_emote say\_emote NPC, true, "The Storm Reach Sensei says, 'Good, you have decided to meet the challenge. I will not bore you with unworthy tales of our training methods or our meager accomplishments, certainly your own deeds far outshine our own. We are but meager servants to the Strom Mistress, Yar\`Lir, and are of little con |
| sensei\_timer · 210 | state == states.start.begin | say\_emote say\_emote NPC, true, "The Storm Reach Sensei says, 'A winner will be declared if they are the only combatants alive in this room. Your first challenge will be to defeat the Disciples of The Five Elements. Certainly they will be easily defeated by such mighty beings, but it is within their hearts to try. Your battle wil • SetAppearance Appearance.Sitting |
| sensei\_timer · 214 | state == states.elements.move | move\_npcs move\_npcs waves.elements |
| sensei\_timer · 218 | state == states.elements.chat and wait\_finished | signal\_emote signal\_emote waves.elements.metal, true, "In a clear, ringing voice, The Disciple of Metal says, 'Please forgive my poor humor, but I am very eager to test your mettle.'" • signal\_emote signal\_emote waves.elements.earth, true, "The Disciple of Earth rumbles, 'When we have defeated you, I shall see that your corpses rot in the soil as is proper.'" • signal\_emote signal\_emote waves.elements.fire, true, "The Disciple of Fire shouts, 'I make no apologies. I shall burn your hearts out!'" |
| sensei\_timer · 223 | state == states.elements.reply | signal\_emote signal\_emote waves.elements.water, true, "The Disciple of Water says, 'Ah, yes. You must forgive Fire, for he cares little for pleasantries. It is part of his charm. You most certainly will be worthy opponents. I am honored to face you.'" • signal\_emote signal\_emote waves.elements.wood, true, "The Disciple of Wood says, 'May our efforts here earn favor with those that watch over us all.'" |
| sensei\_timer · 228 | state == states.elements.aggro and wait\_finished | make\_wave\_aggro make\_wave\_aggro waves.elements |
| sensei\_timer · 231 | state == states.elements.fight | get\_clients get\_clients dojo\_area • is\_wave\_dead is\_wave\_dead waves.elements |
| sensei\_timer · 231>234 | state == states.elements.fight → wave\_dead and #clients \> 0 | say\_emote say\_emote NPC, true, "The Storm Reach Sensei says, 'Congratulations! You have defeated the Disciples of the Five Elements. You have proven yourself worthy to face the Four Emotions. They have mastered their emotions and from them they gain strength. Each has become a conduit for the emotions of our kind, a paradigm, if • SetAppearance Appearance.Sitting |
| sensei\_timer · 231>238 | state == states.elements.fight → not wave\_dead and #clients == 0 | say\_emote say\_emote NPC, true, "The Storm Reach Sensei says, 'I share your concern over your loss. Your failure shames me, for we have obviously taken advantage of you in some fashion. The glory from our victory is lessened by this shame. If we are lucky our mistress will smile upon the Storm Reach Dojo and the Elementals. Perha • reset\_wave reset\_wave waves.elements, true • do\_fail do\_fail true |
| sensei\_timer · 243 | state == states.emotions.move | move\_npcs move\_npcs waves.emotions |
| sensei\_timer · 247 | state == states.emotions.rage and wait\_finished | signal\_emote signal\_emote waves.emotions.rage, true, "The Master of Rage shouts, 'I hate you! I will rend you into bite-sized chunks of flesh and feed them to the puma!' Rage's face darkens with blood and flecks of spittle fly from his mouth as he pants and stares at his enemies." |
| sensei\_timer · 250 | state == states.emotions.deceit | signal\_emote signal\_emote waves.emotions.deceit, true, "The Master of Deceit smiles broadly. 'You certainly will find Rage difficult to stop. I see it boiling up inside many of you. Allow it to take over, and Rage will ruin you.'" |
| sensei\_timer · 253 | state == states.emotions.doubt | signal\_emote signal\_emote waves.emotions.doubt, true, "The Master of Doubt mutters, 'I... You...' he sighs, 'I do not know what will happen next. I see the same misgiving in some of you. Could it be that you are like me? No, that seems unlikely.'" |
| sensei\_timer · 256 | state == states.emotions.content | signal\_emote signal\_emote waves.emotions.content, true, "The Master of Contentment drawls, 'Ah! I am pleased to meet you all. This is a fine challenge for us, is it not? I find this sort of exercise invigorating, though rarely do I find invigoration to be a good thing.'" |
| sensei\_timer · 260 | state == states.emotions.aggro and wait\_finished | make\_wave\_aggro make\_wave\_aggro waves.emotions |
| sensei\_timer · 263 | state == states.emotions.fight | get\_clients get\_clients dojo\_area • is\_wave\_dead is\_wave\_dead waves.emotions |
| sensei\_timer · 263>266 | state == states.emotions.fight → wave\_dead and #clients \> 0 | [L267 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L267) Storm, Reach, Sensei, Done, Emotions, Animals, grandmasters, opponents, opponent, suffered, against · hunt, gratitude |
| sensei\_timer · 263>269 | state == states.emotions.fight → not wave\_dead and #clients == 0 | [L270 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L270) Storm, Reach, Sensei, Dojo, Emotions, Defeating, Elements, accomplishment, unfortunate, considers, opponents, withstand · standing • reset\_wave reset\_wave waves.emotions, true • do\_fail do\_fail true |
| sensei\_timer · 274 | state == states.animals.move | move\_npcs move\_npcs waves.animals |
| sensei\_timer · 278 | state == states.animals.aggro and wait\_finished | make\_wave\_aggro make\_wave\_aggro waves.animals |
| sensei\_timer · 281 | state == states.animals.fight | get\_clients get\_clients dojo\_area • is\_wave\_dead is\_wave\_dead waves.animals |
| sensei\_timer · 281>284 | state == states.animals.fight → wave\_dead and #clients \> 0 | [L285 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L285) Storm, Reach, Sensei, Amazing, Prepare, Silk, Steel, grandmasters, opponents, defeated, yourself, minutes |
| sensei\_timer · 281>287 | state == states.animals.fight → not wave\_dead and #clients == 0 | [L288 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L288) Storm, Reach, Sensei, Animals, defeating, ferocious, obviously, ability, cunning • reset\_wave reset\_wave waves.animals, true • do\_fail do\_fail false |
| sensei\_timer · 292 | state == states.steelsilk.move | move\_npcs move\_npcs waves.steelsilk |
| sensei\_timer · 296 | state == states.steelsilk.steel and wait\_finished | signal\_emote signal\_emote waves.steelsilk.steel, false, "Steel looks at each of you in turn, his cold eyes taking in every detail. 'Individually, you are flawed. I see rust. I see cracks. Weakness is abundant in you. I shall exploit that weakness and shatter you one at a time.'" |
| sensei\_timer · 299 | state == states.steelsilk.silk | signal\_emote signal\_emote waves.steelsilk.silk, false, "In a voice more fluent and soft than any you've heard a goblin use, Silk says, 'Forgive my brother. He has a keen mind but a blunt mouth. We look forward to this test of our skills. Thank you for honoring us by accepting the challenge.'" |
| sensei\_timer · 303 | state == states.steelsilk.aggro and wait\_finished | make\_wave\_aggro make\_wave\_aggro waves.steelsilk |
| sensei\_timer · 306 | state == states.steelsilk.fight | get\_clients get\_clients dojo\_area • is\_wave\_dead is\_wave\_dead waves.steelsilk |
| sensei\_timer · 306>309 | state == states.steelsilk.fight → wave\_dead and #clients \> 0 | [L310 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L310) Storm, Reach, Sensei, Wonderful, Dojo, Celebrate, Remember, defeated, students, victory, says • SetAppearance Appearance.Standing |
| sensei\_timer · 306>314 | state == states.steelsilk.fight → not wave\_dead and #clients == 0 | [L315 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L315) Storm, Reach, Sensei, Silk, Steel, Allow, defeated, attempt, comfort, valiant, except · request • reset\_wave reset\_wave waves.steelsilk, false • do\_fail do\_fail false |
| sensei\_timer · 319 | state == states.sensai.beat and wait\_finished | [L320 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L320) Storm, Reach, Sensei, Experience, Today, overconfidence, advantages, advantage, disaster, humbling |
| sensei\_timer · 323 | state == states.sensai.success and wait\_finished | [L324 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L324) Storm, Reach, Sensei, congratulations, mistress, students, explain, success · request, hunt |
| sensei\_timer · 327 | state == states.sensai.move and wait\_finished | [L328 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L328) Storm, Reach, Sensei, However, Dojo, insignificant, challenge, complete, defeated, school's · hunt • MoveTo -92.875, -324.0, 250.75, 0.0, true |
| sensei\_timer · 331>332 | state == states.sensai.aggro → #get\_clients(dojo\_area) == 0 | do\_fail do\_fail false |
| sensei\_timer · 331>334 | state == states.sensai.aggro → otherwise | [L335 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L335) Storm, Reach, Sensei, strength, summons, begins, larger, inner • make\_aggro make\_aggro NPC |
| sensei\_timer · 340 | state == states.sensai.fight | do\_dojo\_leash\_check do\_dojo\_leash\_check NPC, sensai\_loc |
| sensei\_timer · 340>342 | state == states.sensai.fight → (attempt == 0 or not enable\_live\_bug) and #get\_clients(dojo\_area) == 0 | do\_fail do\_fail false |
| sensei\_timer · 345 | state == states.retry | say\_emote say\_emote NPC, true, "The Storm Reach Sensei says, 'How unfortunate. It appears that you were not prepared. You most certainly may return and begin again. It is the least a good host can do. I am, however, not that good of a host, you will be permitted only this last attempt to defeat the members of the humble Storm Re |
| sensei\_timer · 348 | state == states.failed | say\_emote say\_emote NPC, true, "The Storm Reach Sensei says, 'Do not be discouraged. You have failed to defeat these humble slaves, this is true. You outnumbered your opponents and used mighty magical weapons while they used nothing but their bodies and minds. Please be consoled by the fact that we are the slaves of the great Ya • do\_dojo\_leash\_check do\_dojo\_leash\_check NPC, sensai\_loc |
| enemy\_timer · - | — | do\_dojo\_leash\_check do\_dojo\_leash\_check NPC |
| enemy\_timer · 360>361>364 | mobid == 340624 and e.timer == "buttlove" → math.random(1,100) \>= 75 → random\_hate.valid and random\_hate:IsClient() and not random\_hate.GM | [L365 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L365) reappears, vanishes, quickly, behind, prey · variable |
| enemy\_timer · 370>371 | mobid == 340619 and e.timer == "monk\_fd" → NPC.HPRatio \<= 35 and feign\_available | [L376 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L376) invulnerable, attacks, hunches, become, tight • make\_attackable make\_attackable NPC, false • SetAppearance 3 • set\_timer "stand\_up", 20 \* 1000 • set\_timer "reset\_fd", 90 \* 1000 |
| enemy\_timer · 370 | mobid == 340619 and e.timer == "monk\_fd" | set\_timer "monk\_fd", 5 \* 1000 |
| enemy\_timer · 382 | mobid == 340619 and e.timer == "reset\_fd" | stop\_timer e.timer |
| enemy\_timer · 385 | mobid == 340619 and e.timer == "stand\_up" | [L388 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblin_dojo.lua#L388) attacks, uncurls • stop\_timer e.timer • make\_attackable make\_attackable NPC, true |
| deceit\_spawn · - | — | set\_timer "buttlove", 6 \* 1000 |
| beetle\_spawn · - | — | set\_timer "monk\_fd", 5 \* 1000 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340616 sensei\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 340616 sensei\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340624 deceit\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340619 beetle\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340618 steel\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer npc.id enemy\_timer |

## I01495

**goblins** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblins.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| goblin\_combat · 54 | e.joined | set\_timer "check\_flee", 5 \* 1000 • SetEntityVariable "combat", "1" |
| goblin\_combat · 57 | otherwise | SetEntityVariable "combat", "0" |
| goblin\_timer · 63>65 | e.timer == "check\_flee" → not in\_combat | stop\_timer "check\_flee" • make\_aggroable make\_aggroable NPC, true |
| goblin\_timer · 63>69 | e.timer == "check\_flee" → otherwise | get\_nearest\_goblin get\_nearest\_goblin NPC, 75 |
| goblin\_timer · 63>69>72 | e.timer == "check\_flee" → otherwise → goblins.aggro\_proximity\_count \< 2 and goblins.nearest | [L74 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/goblins.lua#L74) Fast, maniacally, cackles, cohorts, looking, catch · standing · variable • make\_aggroable make\_aggroable NPC, false • MoveTo goblins.nearest.x, goblins.nearest.y, goblins.nearest.z, 0, false |
| event\_encounter\_load · - | — | register\_npc\_event "goblins" Event.combat npc\_type\_id goblin\_combat |
| event\_encounter\_load · - | — | register\_npc\_event "goblins" Event.timer npc\_type\_id goblin\_timer |

## I01496

**grounding the drakes** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/grounding_the_drakes.lua)

**Inputs** · \_Delve\_

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_spawn · 9>19 | not player:IsPet() and player.Name:find("\_Delve\_") → add\_count \> 0 | AddItem Drake Fang #48144 · add\_count |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn\_zone 10 zone\_spawn |

## I01497

**guardian of the sands** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guardian_of_the_sands.lua)

NPC candidates 338171, 338175

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Check\_Sand · 71 | state.clients \> 0 and state.spawned \< spawn.limit | spawn2 a\_Stillmoon\_servant · goblin\_npc, 0, 0, spawn.loc.x, spawn.loc.y, spawn.loc.z, spawn.loc.h • SetEntityVariable "room", tostring(room) |
| Check\_Sand · 71>75 | state.clients \> 0 and state.spawned \< spawn.limit → spawn.dst | MoveTo spawn.dst.x, spawn.dst.y, spawn.dst.z, spawn.dst.h, true |
| Servant\_Combat · 103 | e.joined | [L104 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guardian_of_the_sands.lua#L104) Stillmoon, servant, hungry, rake, sand, says |
| Servant\_Death · - | — | [L113 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guardian_of_the_sands.lua#L113) Stillmoon, clutching, forward, servant, wounds, falls |
| Guardian\_Spawn · - | — | set\_timer "tick", 5 \* 1000 |
| Guardian\_Spawn · 131 | debugging | signal #Shogurei,\_Guardian\_of\_the\_Sands · 338171, 1 |
| Guardian\_Timer · 137 | e.timer == "tick" | Check\_Sand Check\_Sand |
| Guardian\_Timer · 137>142>143>145 | e.timer == "tick" → NPC:IsEngaged() and NPC.Y \< 1020 → deny\_flight → target.valid | [L146 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guardian_of_the_sands.lua#L146) Shogurei, Guardian, Sands, Stand, defile, death, face, fool, says · standing, conflict, question • CastSpell 6550, target.ID |
| Guardian\_Combat · 159 | e.joined | [L160 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guardian_of_the_sands.lua#L160) Shogurei, Guardian, Sands, murderous, presence, defiled, bleeds, breath |
| Guardian\_Death · - | — | [L166 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guardian_of_the_sands.lua#L166) Shogurei, Guardian, Sands's, brought, defiled, corpse, defeat, garden · hunt |
| player\_task\_update · 177 | not active and e.task\_id == dz\_task\_id and e.activity\_id == 1 | signal #Shogurei,\_Guardian\_of\_the\_Sands · 338171, 1 |
| event\_encounter\_load · - | — | Setup\_Traps Setup\_Traps e |
| event\_encounter\_load · - | — | register\_player\_event Event.enter\_area Sand\_Trap |
| event\_encounter\_load · - | — | register\_player\_event Event.leave\_area Sand\_Leave |
| event\_encounter\_load · - | — | register\_player\_event Event.task\_update player\_task\_update |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 338171 Guardian\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 338171 Guardian\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 338171 Guardian\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 338171 Guardian\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 338171 Guardian\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat goblin\_npc Servant\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete goblin\_npc Servant\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.waypoint\_arrive goblin\_npc Servant\_Arrive |

## I01498

**guke** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua)

NPC candidates 249000, 249001, 249078, 249152, 249154, 249157, 249161, 249164, 249169, 249178, 249183, 249128, 249077, 249079, 249082, 249083

**Inputs** · hail / ready / wait

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Mainil\_Spawn · - | — | set\_timer "pause\_wander", 1000 |
| Mainil\_Spawn · - | — | set\_timer "auto\_start", 1000 |
| Granos\_Spawn · - | — | set\_timer "pause\_wander", 1000 |
| Mainil\_Say · 33>34 | e.message:findi("hail") → not event\_started | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L35) \[ready ready\] · First, Witness, Gukta, instructions, assaulting, attempting, situation, complete · gratitude, greeting · variable • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L35) ready |
| Mainil\_Say · 33>36 | e.message:findi("hail") → otherwise | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L37) \[wait wait\] · wait · variable • [L37 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L37) wait |
| Mainil\_Say · 39 | e.message:findi("ready") and not event\_started | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L41) Granos, accompany, ahead, scout, half • stop\_timer "pause\_wander" |
| Mainil\_Say · 43 | e.message:findi("wait") and event\_started | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L45) moment, wait |
| Granos\_Say · 50>51 | e.message:findi("hail") → not event\_started | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L52) First, Witness, Hate, Half, companion, diversion, complete, attempt, suspect · greeting |
| Granos\_Say · 50>53 | e.message:findi("hail") → otherwise | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L54) fighting, done, talk |
| Granos\_Signal · 66 | e.signal==1 | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L67) Prepare, yourselves, starting, appears, assault, though |
| Granos\_Signal · 68 | e.signal==2 | stop\_timer "pause\_wander" |
| Mainil\_Timer · 74 | e.timer=="adds\_on\_granos" | AddToHateList eq.get\_entity\_list():GetNPCByNPCTypeID(249001), 1 • spawn2 a\_blade\_of\_the\_First · 249053, 0, 0, 620.24, -1027.12, 75.66, 128 • AddToHateList eq.get\_entity\_list():GetNPCByNPCTypeID(249001), 1 • spawn2 a\_blade\_of\_the\_First · 249090, 0, 0, 620.54, -1039.19, 74.15, 112 |
| Mainil\_Timer · 79 | e.timer=="finish\_note" | [L80 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L80) Grannos, companions, direction, scrawling, finishes, assault • stop\_timer "finish\_note" • signal Scout\_Granos · 249001, 2 |
| Mainil\_Timer · 83>86 | e.timer=="auto\_start" → client.valid and NPC:CalculateDistance(client.X, client.Y, client.Z) \>150 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L89) Granos, accompany, ahead, scout, half • stop\_timer "pause\_wander" • stop\_timer "auto\_start" |
| Mainil\_Waypoint\_Arrive · 100>101 | e.wp == 10 → not mwp10 | [L103 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L103) Granos, companions, excellent, entrance, appears, assault • set\_timer "adds\_on\_granos", 60\*1000 • signal Scout\_Granos · 249001, 1 |
| Mainil\_Waypoint\_Arrive · 107>108 | e.wp == 20 → not mwp20 | [L111 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L111) Hmm, North, instructions, investigate, assisting, scratches, appears · directions • [L112 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L112) protection, appears, longer, scout • set\_timer "finish\_note", 25\*1000 • stop\_timer "adds\_on\_granos" |
| Mainil\_Waypoint\_Arrive · 119>120 | e.wp == 27 → not mwp27 | [L122 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L122) effortlessly, illuminates, forbidding, torchlight, casually |
| Mainil\_Waypoint\_Arrive · 124>125 | e.wp == 33 → not mwp33 | [L127 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L127) South, Scout, Mainlil, Something, uncomfortable, unnatural, expected, carried, moment · directions, conflict |
| Mainil\_Waypoint\_Arrive · 129>130 | e.wp == 36 → not mwp36 | [L133 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L133) Executioner, Cauldron, First, Witness, Hate, Souls, assisting, protected, appears, feeding, friends • spawn2 Executioner\_Gimdk · 249078, 0, 0, 512.5, 521.6, -107.87, 256 • MoveTo 508.73, 433.41, -107.87, 0, true |
| Granos\_Waypoint\_Arrive · 145>146 | e.wp==21 → not gwp21 | [L149 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L149) Mainil, East, North, First, Witness, instructions, direction, scratched, believes, stronger · directions |
| Granos\_Waypoint\_Arrive · 151>152 | e.wp==30 → not gwp33 | spawn2 The\_First\_Witness · 249083, 0, 0, 154.03, 681.46, -17.09, 256 • spawn2 Energy\_Focus · 249077, 0, 0, 153.7, 663.2, -38.87, 256 • spawn2 Matter\_Focus · 249079, 0, 0, 192.32, 729, -23.87, 128 • spawn2 Spirit\_Focus · 249082, 0, 0, 117.15, 729, -23.87, 384 |
| Granos\_Waypoint\_Arrive · 160>161 | e.wp == 35 → not gwp35 | [L164 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L164) completes, destroyed, increase, tenfold, power • MoveTo NPC.X, NPC.Y, NPC.Z, NPC.Heading, true |
| Executioner\_Spawn · - | — | MoveTo 468.64, 533.62, -107.87, 192, true |
| Executioner\_Spawn · - | — | set\_timer "spawn\_adds", 20\*1000 |
| Executioner\_Timer · 188>189 | e.timer=="move\_adds" → exec\_position==1 | MoveTo 547.11, 480.10, -107.87, 64, true |
| Executioner\_Timer · 188>192 | e.timer=="move\_adds" → exec\_position==2 | MoveTo 469.13, 424.62, -107.87, 192, true |
| Executioner\_Timer · 188>195 | e.timer=="move\_adds" → exec\_position==3 | MoveTo 545.11, 424.86, -107.87, 64, true |
| Executioner\_Timer · 188>198 | e.timer=="move\_adds" → exec\_position==4 | MoveTo 468.64, 480.02, -107.87, 192, true |
| Executioner\_Timer · 188>201 | e.timer=="move\_adds" → exec\_position==5 | MoveTo 547.01, 534.10, -107.87, 64, true |
| Executioner\_Timer · 188>204 | e.timer=="move\_adds" → exec\_position==6 | MoveTo 468.64, 533.62, -107.87, 192, true |
| Executioner\_Timer · 188 | e.timer=="move\_adds" | stop\_timer "move\_adds" • set\_timer "spawn\_adds", 20\*1000 |
| Executioner\_Timer · 210>212 | e.timer=="spawn\_adds" → NPC.Heading==64 | spawn2 eq.ChooseRandom(249152,249154,249157,249161,249164,249169,249178,249183), 0, 0, NPC.X+20, NPC.Y, NPC.Z, 192 |
| Executioner\_Timer · 210>214 | e.timer=="spawn\_adds" → otherwise | spawn2 eq.ChooseRandom(249152,249154,249157,249161,249164,249169,249178,249183), 0, 0, NPC.X-20, NPC.Y, NPC.Z, 64 |
| Executioner\_Timer · 210 | e.timer=="spawn\_adds" | [L218 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L218) Risen, Cauldron, attention, essence, focuses, feast • DoAnim 42 • stop\_timer "spawn\_adds" • set\_timer "move\_adds", 10\*1000 |
| Executioner\_Signal · 226 | e.signal==1 | AddToHateList eq.get\_entity\_list():GetNPCByNPCTypeID(249000), 1 • stop\_timer "spawn\_adds" • stop\_timer "move\_adds" |
| First\_Signal · 240 | e.signal==1 | [L247 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L247) Focus, First, Witness, Infidels, lifelessly, protection, trembles, screams, blinks · conflict |
| Executioner\_Combat · 252 | e.joined | [L253 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L253) First, Witness, execution, empower |
| Executioner\_Death · 259 | el:IsMobSpawnedByNpcTypeID(249000) and el:IsMobSpawnedByNpcTypeID(249001) | [L261 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L261) dungeon's, cloaking, treasure, weakened, victory |
| Risen\_Spawn · - | — | set\_timer "depop", 30\*1000 |
| Risen\_Spawn · - | — | set\_timer "aggro\_scout", 5\*1000 |
| Risen\_Timer · 270 | e.timer=="depop" | [L272 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L272) Risen, Executioner, explodes, dancing, leaving, energy, small • spawn2 a\_malicious\_force · 249128, 58, 0, 508.73, 433.41, -107.87, 0 • depop |
| Risen\_Timer · 274 | e.timer=="aggro\_scout" | AddToHateList eq.get\_entity\_list():GetNPCByNPCTypeID(249000), 1 • stop\_timer "aggro\_scout" |
| Wisp\_Waypoint\_Arrive · 282 | e.wp == 35 | [L283 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L283) Cauldron, consumes, flames, angry, heat, roar • spawn2 eq.ChooseRandom(249011,249061,249053,249056,249070,249142), 0, 0, 153.2, 673.4, -38.87, 256 • depop |
| FocusE\_Combat · 290 | e.joined | set\_timer "focus", math.random(3,15)\*1000 • set\_timer "vortex", math.random(3,15)\*1000 |
| FocusE\_Combat · 293 | otherwise | stop\_timer "focus" • stop\_timer "vortex" |
| FocusE\_Timer · 300 | e.timer=="focus" | CastSpell 4123, NPC.HateRandom.ID • set\_timer "focus", 48\*1000 |
| FocusE\_Timer · 303 | e.timer=="vortex" | CastSpell 4122, NPC.HateRandom.ID • set\_timer "vortex", 48\*1000 |
| FocusM\_Combat · 310 | e.joined | set\_timer "ess", math.random(1,3)\*1000 • set\_timer "swirl", math.random(3,15)\*1000 |
| FocusM\_Combat · 313 | otherwise | stop\_timer "ess" • stop\_timer "swirl" |
| FocusM\_Timer · 320 | e.timer=="ess" | CastSpell 4124, NPC.HateRandom.ID • set\_timer "ess", 10\*1000 |
| FocusM\_Timer · 323 | e.timer=="swirl" | CastSpell 4121, NPC.HateRandom.ID • set\_timer "swirl", 48\*1000 |
| FocusS\_Combat · 330 | e.joined | set\_timer "mass", math.random(1,3)\*1000 |
| FocusS\_Combat · 332 | otherwise | stop\_timer "mass" |
| FocusS\_Timer · 338 | e.timer=="mass" | CastSpell 4125, NPC.HateRandom.ID • set\_timer "mass", 48\*1000 |
| Focus\_Death · 346 | not el:IsMobSpawnedByNpcTypeID(249077) and not el:IsMobSpawnedByNpcTypeID(249079) and not el:IsMobSpawnedByNpcTypeID(249082) | [L347 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L347) dungeon's, cloaking, treasure, weakened, victory • signal The\_First\_Witness · 249083, 1 • signal Executioner\_Gimdk · 249078, 1 |
| First\_Death · 354 | el:IsMobSpawnedByNpcTypeID(249000) and el:IsMobSpawnedByNpcTypeID(249001) | [L355 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L355) First, Witness, silently, whispers, screams, always, fails • [L356 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/guke.lua#L356) dungeon's, cloaking, treasure, weakened, victory • spawn2 #Chest\_of\_the\_Foci · 249075, 0, 0, 138.56, 681.64, -16.87, 128 • spawn2 #The\_Slimy\_Chest\_of\_the\_Witness · 249076, 0, 0, 153.5, 660.5, -38.87, 256 |
| First\_Death · 354>357 | el:IsMobSpawnedByNpcTypeID(249000) and el:IsMobSpawnedByNpcTypeID(249001) → exec\_chest | spawn2 #Gimdk\`s\_chest · 249234, 0, 0, 169.36, 681.64, -16.87, 384 |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.say 249000 Mainil\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.say 249001 Granos\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249000 Mainil\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249001 Granos\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249000 Mainil\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249001 Granos\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.signal 249001 Granos\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.waypoint\_arrive 249000 Mainil\_Waypoint\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.waypoint\_arrive 249001 Granos\_Waypoint\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249078 Executioner\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249078 Executioner\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.signal 249078 Executioner\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.combat 249078 Executioner\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.death\_complete 249078 Executioner\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249152 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249152 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249154 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249154 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249157 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249157 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249161 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249161 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249164 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249164 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249169 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249169 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249178 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249178 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.spawn 249183 Risen\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249183 Risen\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.waypoint\_arrive 249128 Wisp\_Waypoint\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249077 FocusE\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.combat 249077 FocusE\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.death\_complete 249077 Focus\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249079 FocusM\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.combat 249079 FocusM\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.death\_complete 249079 Focus\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.timer 249082 FocusS\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.combat 249082 FocusS\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.death\_complete 249082 Focus\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.signal 249083 First\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'guke' Event.death\_complete 249083 First\_Death |

## I01499

**gukg** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua)

NPC candidates 259159, 259154, 259129, 259039, 259040, 259149, 259134, 259150, 259124, 259128, 259135, 259054, 259126, 259127, 259130, 259131, 259132, 259133, 259151, 259047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Zone\_Spawn · 23 | lockout\_bit == nil | set\_global instance\_id .. "\_gukg\_bit", tostring(lockout\_bit), 7, "H6" |
| Zone\_Spawn · 28 | bit.band(lockout\_bit, 1) == 0 | Spawn\_Leklos Spawn\_Leklos |
| Zone\_Spawn · 30 | bit.band(lockout\_bit, 2) == 0 | Spawn\_Creeper Spawn\_Creeper |
| Zone\_Spawn · 32 | bit.band(lockout\_bit, 4) == 0 | Spawn\_Spore Spawn\_Spore |
| Zone\_Spawn · 34 | bit.band(lockout\_bit, 8) == 0 | Spawn\_Gragna Spawn\_Gragna |
| Zone\_Spawn · 36 | bit.band(lockout\_bit, 16) == 0 | Spawn\_Keeper Spawn\_Keeper |
| Zone\_Signal · 42 | lockouts\[e.signal\] ~= nil | Update\_Lockout Update\_Lockout lockouts\[ e.signal \] |
| Update\_Lockout · - | — | set\_global instance\_id.."\_gukg\_bit", new\_bit, 7, "H6" |
| Spawn\_Leklos · - | — | spawn2 #Leklos\_the\_Bonekeeper · 259047, 0, 0, 583, -70, 2.13, 368 |
| Pop\_Leklos · - | — | set\_next\_hp\_event 25 |
| Leklos\_Hp · 66 | e.hp\_event == 25 | set\_next\_inc\_hp\_event 27 |
| Leklos\_Hp · 70 | e.inc\_hp\_event == 27 | set\_next\_hp\_event 25 |
| Leklos\_Combat · 77 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| Leklos\_Combat · 80 | otherwise | stop\_timer "OOBcheck" |
| Mini\_Timer · 87 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Mini\_Timer · 87>89 | e.timer=="OOBcheck" → NPC.X \< 530 | CastSpell 3230, NPC.ID |
| Mini\_Timer · 87>93 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Warrior\_Spawn · - | — | set\_timer "emotes", 5 \* 1000 |
| Warrior\_Spawn · - | — | set\_timer "animation", math.random(2,3) \* 1000 |
| Minion\_Spawn · - | — | set\_timer "animation", math.random(2,3) \* 1000 |
| Warrior\_Timer · 109 | e.timer == "emotes" | stop\_timer "emotes" • set\_timer "emotes", math.random(30,45) \* 1000 |
| Warrior\_Timer · 109>112 | e.timer == "emotes" → rand \<= 33 | [L113 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L113) Warrior, Gukta, easily, shouts, demon, spawn, fall |
| Warrior\_Timer · 109>114 | e.timer == "emotes" → rand \<= 66 and rand \> 33 | [L115 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L115) Warrior, Gukta, Guktan, better, shouts, flesh, wound, stop |
| Warrior\_Timer · 109>116 | e.timer == "emotes" → rand \> 66 | [L117 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L117) Warrior, Gukta, Back, warriors, prevail, always, shouts, spawn |
| Warrior\_Timer · 120 | e.timer == "animation" | DoAnim 8 |
| Warrior\_Signal · 126 | e.signal == 1 | start 1 • stop\_timer "emotes" • stop\_timer "animation" |
| Evoker\_Signal · 135 | e.signal == 1 | start 2 |
| Prophet\_Signal · 142 | e.signal == 1 | start 4 |
| Flavor\_Combat · 149 | e.joined | [L150 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L150) Master, Evoker, Gukta, apprentices, complete, creature, distract, managing • depop\_with\_timer |
| Text1\_Combat · 156 | e.joined | [L157 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L157) invisible, chanting, dungeon, pulling, coming · directions • depop\_with\_timer |
| Text2\_Combat · 163 | e.joined | [L164 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L164) chanting, coming, below, north, hear · directions • depop\_with\_timer |
| Text3\_Combat · 170 | e.joined | [L171 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L171) Whispers, straight, several, voices, ahead, heard • depop\_with\_timer |
| Text4\_Combat · 177 | e.joined | [L178 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L178) chanting, echoes, sound, left • depop\_with\_timer |
| Text5\_Combat · 184 | e.joined | [L185 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L185) calls, aura, evil, left • depop\_with\_timer |
| Text6\_Combat · 191 | e.joined | [L192 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L192) calls, aura, evil • depop\_with\_timer |
| Spawn\_Creeper · - | — | spawn2 #The\_Cavern\_Creeper · 259129, 0, 0, -97, 328, -23, 260 |
| Pop\_Creeper · - | — | set\_next\_hp\_event 85 |
| Creeper\_Hp · 206 | e.hp\_event == 85 | [L207 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L207) Evokers, Cavern, Creeper, Master, Evoker, Gukta, properties, strengthen, surrounds, empowers, mystical • set\_next\_hp\_event 75 |
| Creeper\_Hp · 209 | e.hp\_event == 75 | [L210 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L210) Evokers, Cavern, Creeper, Master, Evoker, Gukta, properties, strengthen, surrounds, empowers, mystical • set\_next\_hp\_event 60 |
| Creeper\_Hp · 212 | e.hp\_event == 60 | [L213 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L213) Evokers, Cavern, Creeper, Master, Evoker, Gukta, Excellent, Kill, completely, properties, surrounds, complete, mystical · hunt |
| Leklos\_Death · - | — | signal zone\_status · 259159, 259047 |
| Leklos\_Death · - | — | Spawn\_Creeper Spawn\_Creeper |
| Leklos\_Death · - | — | [L220 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L220) lifeless, ground, bones, falls, pile |
| Leklos\_Death · - | — | [L221 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L221) Warrior, Gukta, Evokers, adventurers, ambushed, chanting, creature, resident · directions, gratitude |
| Leklos\_Death · - | — | signal Warrior\_of\_Gukta · 259040, 1 |
| Leklos\_Death · - | — | signal a\_reanimated\_minion · 259039, 1 |
| Leklos\_Death · - | — | spawn2 Text1 · 259126, 0, 0, 364, -70, -3, 272 |
| Leklos\_Death · - | — | spawn2 Text2 · 259127, 0, 0, -50, 28, 4, 272 |
| Spawn\_Spore · - | — | spawn2 #The\_Cursed\_Spore · 259135, 0, 0, -160, 1034, -97, 272 |
| Pop\_Cursed · - | — | set\_next\_hp\_event 90 |
| Cursed\_Hp · 237 | e.hp\_event == 90 | [L239 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L239) Prophets, Mithaniel, Cursed, Spore's, Prophet, Gukta, Try, immunities, resistance, inherent, reducing, changes · conflict • set\_next\_hp\_event 75 • set\_next\_inc\_hp\_event 92 |
| Cursed\_Hp · 242 | e.hp\_event == 75 | [L244 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L244) Prophets, Mithaniel, Cursed, Spore's, Prophet, Gukta, effectiveness, effectively, resistances, everyone, increase • set\_next\_hp\_event 50 • set\_next\_inc\_hp\_event 77 |
| Cursed\_Hp · 251 | e.hp\_event == 50 | [L253 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L253) Prophets, Mithaniel, Cursed, Spore's, Prophet, Gukta, Excellent, significantly, distracting, resistances, resistance, abilities • set\_next\_hp\_event 25 • set\_next\_inc\_hp\_event 52 |
| Cursed\_Hp · 260 | e.hp\_event == 25 | [L261 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L261) Prophets, Mithaniel, Cursed, Spore's, Prophet, Gukta, non-existent, resistances, completely, successful, complete • set\_next\_inc\_hp\_event 27 |
| Cursed\_Hp · 268 | e.inc\_hp\_event == 27 | set\_next\_inc\_hp\_event 52 |
| Cursed\_Hp · 275 | e.inc\_hp\_event == 52 | set\_next\_inc\_hp\_event 77 |
| Cursed\_Hp · 282 | e.inc\_hp\_event == 77 | set\_next\_inc\_hp\_event 92 |
| Creeper\_Death · - | — | signal zone\_status · 259159, 259129 |
| Creeper\_Death · - | — | signal Evoker\_of\_Gukta · 259128, 1 |
| Creeper\_Death · - | — | [L298 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L298) Evoker's, Shamans, Keeper's, Gukta, Master, Evoker, assistance, progress, another, contain, friends · directions, gratitude |
| Creeper\_Death · - | — | [L299 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L299) dungeon's, cloaking, treasure, weakened, victory |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X+5, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X+10, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X+15, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X+20, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X, NPC.Y + 5, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X-5, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X-10, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X-15, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 a\_cavern\_crawler · 259136, 0, 0, NPC.X-20, NPC.Y, NPC.Z, 0 |
| Creeper\_Death · - | — | spawn2 Text3 · 259130, 0, 0, -153, 754, -60, 272 |
| Creeper\_Death · - | — | Spawn\_Spore Spawn\_Spore |
| Spawn\_Gragna · - | — | spawn2 #Gragna\_the\_Cursed · 259151, 0, 0, -339, 497, -2, 0 |
| Gragna\_Combat · 319 | e.joined | set\_timer "OOBcheck", 6 \* 1000 • set\_timer "heal", 65 \* 1000 |
| Gragna\_Combat · 323 | otherwise | stop\_timer "OOBcheck" • stop\_timer "heal" |
| Gragna\_Timer · 331 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Gragna\_Timer · 331>333 | e.timer=="OOBcheck" → NPC.X \< -380 | CastSpell 3230, NPC.ID |
| Gragna\_Timer · 331>337 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Gragna\_Timer · 340 | e.timer == "heal" | [L341 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L341) Paladin, Knight, Gukta, Mithaniel, increasing, fighters, healers, healing, begin • CastedSpellFinished 4458, NPC.HateTop |
| Spore\_Death · - | — | signal zone\_status · 259159, 259135 |
| Spore\_Death · - | — | [L348 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L348) Prophet, Gukta, Cursed, Keeper, Four, Gragna, assistance, kidnapper, continue, progress, clerics · request, directions |
| Spore\_Death · - | — | [L349 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L349) Knight, Gukta, adventurers, running, shouts, hurry, noble · directions |
| Spore\_Death · - | — | signal Prophet\_of\_Gukta · 259134, 1 |
| Spore\_Death · - | — | spawn2 a\_blighted\_Jin\_master · 259075, 0, 0, -193, 699, -61, 17 |
| Spore\_Death · - | — | spawn2 a\_cackling\_Dar\_assassin · 259104, 0, 0, -179, 699, -61, 17 |
| Spore\_Death · - | — | spawn2 a\_cursed\_recluse · 259107, 0, 0, -169, 699, -61, 17 |
| Spore\_Death · - | — | spawn2 a\_doomed\_Yunta\_witchdoctor · 259119, 0, 0, -147, 699, -61, 17 |
| Spore\_Death · - | — | spawn2 a\_doomed\_Yunta\_witchdoctor · 259119, 0, 0, -132, 699, -61, 17 |
| Spore\_Death · - | — | spawn2 Text4 · 259131, 0, 0, -134, 442, -21, 272 |
| Spore\_Death · - | — | spawn2 Text4 · 259131, 0, 0, -456, 450, -39, 272 |
| Spore\_Death · - | — | Spawn\_Gragna Spawn\_Gragna |
| Spawn\_Keeper · - | — | spawn2 #The\_Cursed\_Keeper · 259154, 0, 0, -723, 766, -27, 114 |
| Pop\_Keeper · - | — | set\_next\_hp\_event 50 |
| Keeper\_Hp · 371 | e.hp\_event == 50 | set\_next\_hp\_event 20 |
| Keeper\_Hp · 375 | e.hp\_event == 20 | set\_next\_inc\_hp\_event 22 |
| Keeper\_Hp · 378 | e.inc\_hp\_event == 22 | set\_next\_inc\_hp\_event 52 |
| Keeper\_Hp · 381 | e.inc\_hp\_event == 52 | set\_next\_hp\_event 50 |
| Gragna\_Death · - | — | signal zone\_status · 259159, 259151 |
| Gragna\_Death · - | — | signal Knight\_of\_Gukta · 259149, 1 |
| Gragna\_Death · - | — | signal Healer\_of\_Gukta · 259150, 1 |
| Gragna\_Death · - | — | [L392 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L392) dungeon's, cloaking, treasure, weakened, victory |
| Gragna\_Death · - | — | [L393 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L393) Cursed, Keeper, everlasting, retribution, meddlesome, ruined, struck |
| Gragna\_Death · - | — | [L394 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L394) accomplishing, brethren, destroy, dungeon, efforts · hunt |
| Gragna\_Death · - | — | spawn2 Text5 · 259132, 0, 0, -454, 578, -23, 272 |
| Gragna\_Death · - | — | spawn2 Text6 · 259133, 0, 0, -462, 738, -26, 272 |
| Gragna\_Death · - | — | Spawn\_Keeper Spawn\_Keeper |
| Knight\_Signal · 401 | e.signal == 1 | start 3 |
| Bidip\_Signal · - | — | SetAppearance 0 |
| Keeper\_Combat · 412 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| Keeper\_Combat · 415 | otherwise | stop\_timer "OOBcheck" |
| Keeper\_Timer · 422 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Keeper\_Timer · 422>424 | e.timer=="OOBcheck" → NPC.X \> -640 | CastSpell 3230, NPC.ID |
| Keeper\_Timer · 422>428 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Keeper\_Death · - | — | signal zone\_status · 259159, 259154 |
| Keeper\_Death · - | — | signal #Bidip\_Moktu · 259124, 1 |
| Keeper\_Death · - | — | [L438 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L438) surrounding, dungeon's, shattered, treasure, victory |
| Keeper\_Death · - | — | [L439 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/gukg.lua#L439) Bidip, Moktu, Realizing, gratitude, salutes, cheers, effort, regain · request, gratitude |
| Keeper\_Death · - | — | spawn2 #Bidip\`s\_Ornate\_Chest · 259158, 0, 0, -725, 786, -27, 114 |
| Keeper\_Death · - | — | spawn2 #Cursed\_Keepers\`\_Slimy\_Chest · 259155, 0, 0, -722, 756, -27, 114 |
| Keeper\_Death · - | — | spawn2 #Gragna\`s\_Worn\_Chest · 259156, 0, 0, -689, 734, -27, 473 |
| Keeper\_Death · - | — | spawn2 #Leklos\`\_Bonepile · 259157, 0, 0, -674, 814, -27, 328 |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.spawn 259159 Zone\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259159 Zone\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.hp 259154 Keeper\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.spawn 259154 Pop\_Keeper |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.hp 259129 Creeper\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.spawn 259129 Pop\_Creeper |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.spawn 259039 Minion\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.spawn 259040 Warrior\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.timer 259040 Warrior\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.timer 259039 Warrior\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259149 Knight\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259134 Prophet\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259150 Knight\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259124 Bidip\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259128 Evoker\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259039 Warrior\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.signal 259040 Warrior\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.hp 259135 Cursed\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.spawn 259135 Pop\_Cursed |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259054 Flavor\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259126 Text1\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259127 Text2\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259130 Text3\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259131 Text4\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259132 Text5\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259133 Text6\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259151 Gragna\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.timer 259151 Gragna\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259154 Keeper\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.timer 259154 Keeper\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.combat 259047 Leklos\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.timer 259047 Mini\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.spawn 259047 Pop\_Leklos |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.hp 259047 Leklos\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.death\_complete 259047 Leklos\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.death\_complete 259129 Creeper\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.death\_complete 259135 Spore\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.death\_complete 259151 Gragna\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'gukg' Event.death\_complete 259154 Keeper\_Death |

## I01500

**hanvar** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/hanvar.lua)

NPC candidates 317002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Hanvar\_Spawn · - | — | depop\_all v |
| Hanvar\_Spawn · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[1\]) |
| Hanvar\_Spawn · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[2\]) |
| Hanvar\_Spawn · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[3\]) |
| Hanvar\_Spawn · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[4\]) |
| Hanvar\_Spawn · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[5\]) |
| Hanvar\_Combat · 42 | e.joined | Aggro\_Adds Aggro\_Adds e • set\_timer "adds", 5 \* 1000 • set\_timer "chains", math.random(10,45) \* 1000 • set\_timer "wail", math.random(15,90) \* 1000 • set\_timer "check\_hp", 1000 • set\_timer "leash", 3000 • stop\_timer "reset" |
| Hanvar\_Combat · 50 | otherwise | set\_timer "reset", 60 \* 1000 |
| Aggro\_Adds · 59 | npc.valid and (npc.NPCTypeID == 317015 or npc.NPCTypeID == 317016 or npc.NPCTypeID == 317017 or npc.NPCTypeID == 317018) | AddToHateList NPC.HateRandom, 1 |
| Guard\_Death · 68 | adds\_killed == 20 | signal Warden\_Hanvar · 317002, 99 |
| Guard\_Death · 70 | otherwise | signal Warden\_Hanvar · 317002, 1 |
| Guard\_Combat · 76>77 | e.joined → add\_spawn\_count \<=4 | set\_timer "depop\_warn", 110 \* 1000 |
| Guard\_Combat · 76>80 | e.joined → otherwise | set\_timer "depop\_warn", 45 \* 1000 |
| Guard\_Combat · 83 | otherwise | stop\_timer "depop\_warn" |
| Guard\_Timer · 89 | e.timer == "depop\_warn" | [L92 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/hanvar.lua#L92) Hanvar, sacrifice, prepares, life • set\_timer "depop", 10 \* 1000 • stop\_timer "depop\_warn" |
| Guard\_Timer · 93 | e.timer == "depop" | [L95 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/hanvar.lua#L95) sacrifices, explosive, energy, warden, blast · request • CastSpell 5681, NPC.Target.ID • depop\_with\_timer |
| Hanvar\_Timer · 101>102 | e.timer == "check\_hp" → NPC.HPRatio \< min\_hp | SetHP new\_hp |
| Hanvar\_Timer · 106 | e.timer == "chains" | CastSpell 5682, NPC.Target.ID • set\_timer "chains", 45 \* 1000 |
| Hanvar\_Timer · 109 | e.timer == "wail" | CastSpell 5678, NPC.Target.ID • set\_timer "wail", 90 \* 1000 |
| Hanvar\_Timer · 112>113 | e.timer == "adds" → min\_hp ~= 0 | Aggro\_Adds Aggro\_Adds e |
| Hanvar\_Timer · 112>115 | e.timer == "adds" → otherwise | stop\_timer "adds" |
| Hanvar\_Timer · 118>119 | e.timer == "leash" → NPC:CalculateDistance(424, 4389, 221.94) \>280 | reset reset e |
| Hanvar\_Timer · 122 | e.timer == "reset" | reset reset e |
| Hanvar\_Timer · 124 | e.timer == "add1" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[1\]) |
| Hanvar\_Timer · 127 | e.timer == "add2" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[2\]) |
| Hanvar\_Timer · 130 | e.timer == "add3" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[3\]) |
| Hanvar\_Timer · 133 | e.timer == "add4" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[4\]) |
| Hanvar\_Timer · 136 | e.timer == "add5" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[5\]) |
| reset · - | — | SetHP NPC.MaxHP |
| reset · - | — | CastSpell 3791, NPC.ID |
| reset · - | — | depop\_all mobs\[v\] |
| reset · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[1\]) |
| reset · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[2\]) |
| reset · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[3\]) |
| reset · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[4\]) |
| reset · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[5\]) |
| Hanvar\_Death · - | — | signal zone\_status · 317116, 317002 |
| Hanvar\_Signal · 165>166 | e.signal == 1 → not eq.has\_timer("add1") | set\_timer "add1", add\_timer |
| Hanvar\_Signal · 165>168 | e.signal == 1 → not eq.has\_timer("add2") | set\_timer "add2", add\_timer |
| Hanvar\_Signal · 165>170 | e.signal == 1 → not eq.has\_timer("add3") | set\_timer "add3", add\_timer |
| Hanvar\_Signal · 165>172 | e.signal == 1 → not eq.has\_timer("add4") | set\_timer "add4", add\_timer |
| Hanvar\_Signal · 165>174 | e.signal == 1 → not eq.has\_timer("add5") | set\_timer "add5", add\_timer |
| Hanvar\_Signal · 177 | e.signal == 99 | stop\_timer "add1" • stop\_timer "add2" • stop\_timer "add3" • stop\_timer "add4" • stop\_timer "add5" • depop\_all mobs\[v\] |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.spawn 317002 Hanvar\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.combat 317002 Hanvar\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.timer 317002 Hanvar\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.death\_complete 317002 Hanvar\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.signal 317002 Hanvar\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.death\_complete mobs\[v\] Guard\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.combat mobs\[v\] Guard\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'hanvar' Event.timer mobs\[v\] Guard\_Timer |

## I01501

**have note will travel** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/have_note_will_travel.lua)

NPC candidates 342046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_death · 5>8 | kill\_count \< 30 and not e.killed:IsPet() → kill\_count == 10 or kill\_count == 20 | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/have_note_will_travel.lua#L9) goblin, alarm, falls, sound |
| zone\_death · 5>10 | kill\_count \< 30 and not e.killed:IsPet() → kill\_count == 30 | [L11 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/have_note_will_travel.lua#L11) Delvian, Quickly, Goblin, Task, Master, information, presence, ground, falls, known · directions • unique\_spawn #Goblin\_Task\_Master · 342046, 0, 0, -156, 1620, 4, 1 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -155, 1464, 3, 509 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -131, 1470, 3, 459 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -179, 1468, 3, 49 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -154, 1051, 3, 508 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -144, 1019, 3, 510 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -167, 1018, 3, 507 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -153, 471, 3, 507 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -140, 453, 3, 507 |
| task\_master\_death · - | — | spawn2 guards\[math.random(#guards)\], 0, 0, -164, 452, 3, 507 |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 342046 task\_master\_death |

## I01502

**highpriest** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua)

NPC candidates 297218, 297217, 297216, 297215, 297214, 297213, 297212, 297199, 297061, 297197, 297059, 297057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trigger\_Spawn · - | — | spawn\_condition "txevu", 0, 1, 1 |
| Trigger\_Spawn · - | — | unique\_spawn restless\_wraith · 297072, 0, 0, -720, 346, -475.8, 266 |
| Trigger\_Signal · 12>14 | e.signal == 1 → counter == 5 | depop 297072 • unique\_spawn #High\_Priest\_Nkosi\_Bakari · 297218, 0, 0, -720, 346, -475.8, 266 • spawn\_condition "txevu", 0, 1, 0 • signal Shade\_of\_a\_Vrex\_Invoker · 297213, 2 • signal Shade\_of\_a\_Vrex\_Invoker\_ · 297214, 2 • signal Shade\_of\_a\_Vrex\_Invoker\_\_ · 297215, 2 • signal Shade\_of\_a\_Vrex\_Invoker\_\_\_ · 297216, 2 • signal Shade\_of\_a\_Vrex\_Invoker\_\_\_\_ · 297217, 2 |
| Akello\_Spawn · - | — | depop\_all 297062 |
| Akello\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297062, 0, 0, -538, -56, -476, 222 |
| Akello\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297062, 0, 0, -548, -64, -477, 172 |
| Akello\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297062, 0, 0, -552, -80, -480, 128 |
| Akello\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297062, 0, 0, -550, -94, -480, 76 |
| Akello\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297062, 0, 0, -537, -104, -478, 32 |
| Akello\_Death · - | — | spawn2 Shade\_of\_a\_Vrex\_Invoker · 297213, 73, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Jahzara\_Spawn · - | — | depop\_all 297063 |
| Jahzara\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297063, 0, 0, -1048, -966, -508, 414 |
| Jahzara\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297063, 0, 0, -1046, -954, -509, 350 |
| Jahzara\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297063, 0, 0, -1056, -954, -509, 350 |
| Jahzara\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297063, 0, 0, -1073, -943, -509, 210 |
| Jahzara\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297063, 0, 0, -1084, -958, -508, 134 |
| Jahzara\_Death · - | — | spawn2 Shade\_of\_a\_Vrex\_Invoker\_ · 297214, 72, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Kashka\_Spawn · - | — | depop\_all 297064 |
| Kashka\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297064, 0, 0, -570, -930, -506, 496 |
| Kashka\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297064, 0, 0, -553, -919, -506, 414 |
| Kashka\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297064, 0, 0, -553, -905, -506, 368 |
| Kashka\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297064, 0, 0, -562, -890, -506, 300 |
| Kashka\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297064, 0, 0, -574, -886, -503, 252 |
| Kashka\_Death · - | — | spawn2 Shade\_of\_a\_Vrex\_Invoker\_\_ · 297215, 74, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Malik\_Spawn · - | — | depop\_all 297065 |
| Malik\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297065, 0, 0, -801, -497, -511, 104 |
| Malik\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297065, 0, 0, -790, -511, -515, 34 |
| Malik\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297065, 0, 0, -772, -513, -516, 490 |
| Malik\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297065, 0, 0, -755, -501, -507, 416 |
| Malik\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297065, 0, 0, -754, -484, -511, 360 |
| Malik\_Death · - | — | spawn2 Shade\_of\_a\_Vrex\_Invoker\_\_\_ · 297216, 75, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Raziya\_Spawn · - | — | depop\_all 297066 |
| Raziya\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297066, 0, 0, -266, -906, -508, 394 |
| Raziya\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297066, 0, 0, -267, -893, -513, 334 |
| Raziya\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297066, 0, 0, -277, -885, -515, 274 |
| Raziya\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297066, 0, 0, -293, -887, -511, 208 |
| Raziya\_Spawn · - | — | spawn2 Tiv\_Prayer\_Chanter · 297066, 0, 0, -302, -896, -513, 162 |
| Raziya\_Death · - | — | spawn2 Shade\_of\_a\_Vrex\_Invoker\_\_\_\_ · 297217, 76, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Shadeone\_Signal · 108 | e.signal == 1 | [L109 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L109) High, Priest, everlasting, strength, cleanse, provide, temple • [L110 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L110) High, Priest, Nkosi, Bakari, dissolves, replenish, strength, tendrils, ghostly • depop |
| Shadeone\_Arrive · 120 | e.wp == 5 | [L122 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L122) chanting, voice, adds • signal #priest\_trigger · 297212, 1 |
| Shadeone\_Combat · 127 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "charm", 15 \* 1000 |
| Shadeone\_Combat · 130 | otherwise | stop\_timer "OOBcheck" • stop\_timer "charm" |
| Shadeone\_Timer · 137 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Shadeone\_Timer · 137>139 | e.timer=="OOBcheck" → NPC.Y \< 150 | CastSpell 3791, NPC.ID |
| Shadeone\_Timer · 137>143 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Shadeone\_Timer · 146 | e.timer=="charm" | stop\_timer "charm" • CastedSpellFinished 891, NPC.HateTop • set\_timer "checkcharm", 5 \* 1000 |
| Shadeone\_Timer · 151 | e.timer=="checkcharm" | stop\_timer "checkcharm" |
| Shadeone\_Timer · 151>153 | e.timer=="checkcharm" → NPC:HasPet() | set\_timer "checkcharm", 5 \* 1000 |
| Shadeone\_Timer · 151>155 | e.timer=="checkcharm" → otherwise | spawn2 Shade\_of\_a\_Vrex\_Invoker · 297213, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| Shadetwo\_Signal · 173 | e.signal == 1 | [L174 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L174) High, Priest, everlasting, strength, cleanse, provide, temple • [L175 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L175) High, Priest, Nkosi, Bakari, dissolves, replenish, strength, tendrils, ghostly • depop |
| Shadetwo\_Arrive · 185 | e.wp == 17 | [L187 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L187) chanting, voice, adds • signal #priest\_trigger · 297212, 1 |
| Shadetwo\_Combat · 192 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "charm", 15 \* 1000 |
| Shadetwo\_Combat · 195 | otherwise | stop\_timer "OOBcheck" • stop\_timer "charm" |
| Shadetwo\_Timer · 202 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Shadetwo\_Timer · 202>204 | e.timer=="OOBcheck" → NPC.Y \< 150 | CastSpell 3791, NPC.ID |
| Shadetwo\_Timer · 202>208 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Shadetwo\_Timer · 211 | e.timer=="charm" | stop\_timer "charm" • CastedSpellFinished 891, NPC.HateTop • set\_timer "checkcharm", 5 \* 1000 |
| Shadetwo\_Timer · 216 | e.timer=="checkcharm" | stop\_timer "checkcharm" |
| Shadetwo\_Timer · 216>218 | e.timer=="checkcharm" → NPC:HasPet() | set\_timer "checkcharm", 5 \* 1000 |
| Shadetwo\_Timer · 216>220 | e.timer=="checkcharm" → otherwise | spawn2 Shade\_of\_a\_Vrex\_Invoker\_ · 297214, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| Shadethree\_Signal · 238 | e.signal == 1 | [L239 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L239) High, Priest, everlasting, strength, cleanse, provide, temple • [L240 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L240) High, Priest, Nkosi, Bakari, dissolves, replenish, strength, tendrils, ghostly • depop |
| Shadethree\_Arrive · 250 | e.wp == 12 | [L252 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L252) chanting, voice, adds • signal #priest\_trigger · 297212, 1 |
| Shadethree\_Combat · 257 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "charm", 15 \* 1000 |
| Shadethree\_Combat · 260 | otherwise | stop\_timer "OOBcheck" • stop\_timer "charm" |
| Shadethree\_Timer · 267 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Shadethree\_Timer · 267>269 | e.timer=="OOBcheck" → NPC.Y \< 150 | CastSpell 3791, NPC.ID |
| Shadethree\_Timer · 267>273 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Shadethree\_Timer · 276 | e.timer=="charm" | stop\_timer "charm" • CastedSpellFinished 891, NPC.HateTop • set\_timer "checkcharm", 5 \* 1000 |
| Shadethree\_Timer · 281 | e.timer=="checkcharm" | stop\_timer "checkcharm" |
| Shadethree\_Timer · 281>283 | e.timer=="checkcharm" → NPC:HasPet() | set\_timer "checkcharm", 5 \* 1000 |
| Shadethree\_Timer · 281>285 | e.timer=="checkcharm" → otherwise | spawn2 Shade\_of\_a\_Vrex\_Invoker\_\_ · 297215, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| Shadefour\_Signal · 303 | e.signal == 1 | [L304 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L304) High, Priest, everlasting, strength, cleanse, provide, temple • [L305 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L305) High, Priest, Nkosi, Bakari, dissolves, replenish, strength, tendrils, ghostly • depop |
| Shadefour\_Arrive · 315 | e.wp == 10 | [L317 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L317) chanting, voice, adds • signal #priest\_trigger · 297212, 1 |
| Shadefour\_Combat · 322 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "charm", 15 \* 1000 |
| Shadefour\_Combat · 325 | otherwise | stop\_timer "OOBcheck" • stop\_timer "charm" |
| Shadefour\_Timer · 332 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Shadefour\_Timer · 332>334 | e.timer=="OOBcheck" → NPC.Y \< 150 | CastSpell 3791, NPC.ID |
| Shadefour\_Timer · 332>338 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Shadefour\_Timer · 341 | e.timer=="charm" | stop\_timer "charm" • CastedSpellFinished 891, NPC.HateTop • set\_timer "checkcharm", 5 \* 1000 |
| Shadefour\_Timer · 346 | e.timer=="checkcharm" | stop\_timer "checkcharm" |
| Shadefour\_Timer · 346>348 | e.timer=="checkcharm" → NPC:HasPet() | set\_timer "checkcharm", 5 \* 1000 |
| Shadefour\_Timer · 346>350 | e.timer=="checkcharm" → otherwise | spawn2 Shade\_of\_a\_Vrex\_Invoker\_\_\_ · 297216, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| Shadefive\_Signal · 367 | e.signal == 1 | [L368 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L368) High, Priest, everlasting, strength, cleanse, provide, temple • [L369 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L369) High, Priest, Nkosi, Bakari, dissolves, replenish, strength, tendrils, ghostly • depop |
| Shadefive\_Arrive · 379 | e.wp == 11 | [L381 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L381) chanting, voice, adds • signal #priest\_trigger · 297212, 1 |
| Shadefive\_Combat · 386 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "charm", 15 \* 1000 |
| Shadefive\_Combat · 389 | otherwise | stop\_timer "OOBcheck" • stop\_timer "charm" |
| Shadefive\_Timer · 396 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Shadefive\_Timer · 396>398 | e.timer=="OOBcheck" → NPC.Y \< 150 | CastSpell 3791, NPC.ID |
| Shadefive\_Timer · 396>402 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Shadefive\_Timer · 405 | e.timer=="charm" | stop\_timer "charm" • CastedSpellFinished 891, NPC.HateTop • set\_timer "checkcharm", 5 \* 1000 |
| Shadefive\_Timer · 410 | e.timer=="checkcharm" | stop\_timer "checkcharm" |
| Shadefive\_Timer · 410>412 | e.timer=="checkcharm" → NPC:HasPet() | set\_timer "checkcharm", 5 \* 1000 |
| Shadefive\_Timer · 410>414 | e.timer=="checkcharm" → otherwise | spawn2 Shade\_of\_a\_Vrex\_Invoker\_\_\_\_ · 297217, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| HP\_Combat · 423 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| HP\_Combat · 425 | otherwise | stop\_timer "OOBcheck" |
| HP\_Timer · 431 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| HP\_Timer · 431>433 | e.timer=="OOBcheck" → NPC.Y \< 150 | CastSpell 3791, NPC.ID |
| HP\_Timer · 431>437 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| HP\_Spawn · - | — | [L444 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/highpriest.lua#L444) Trushar, brothers, children, cleanse, invited, restore |
| HP\_Spawn · - | — | set\_next\_hp\_event 50 |
| HP\_Health · 449>450 | e.hp\_event == 50 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297213) | signal Shade\_of\_a\_Vrex\_Invoker · 297213, 1, 10 • SetHP NPC.MaxHP • set\_next\_hp\_event 50 |
| HP\_Health · 449>456>457 | e.hp\_event == 50 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297213) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297214) | signal Shade\_of\_a\_Vrex\_Invoker\_ · 297214, 1, 10 • SetHP NPC.MaxHP • set\_next\_hp\_event 50 |
| HP\_Health · 449>464>466 | e.hp\_event == 50 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297213) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297214) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297215) | signal Shade\_of\_a\_Vrex\_Invoker\_\_ · 297215, 1, 10 • SetHP NPC.MaxHP • set\_next\_hp\_event 50 |
| HP\_Health · 449>474>475 | e.hp\_event == 50 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297213) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297214) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297215) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297216) | signal Shade\_of\_a\_Vrex\_Invoker\_\_\_ · 297216, 1, 10 • SetHP NPC.MaxHP • set\_next\_hp\_event 50 |
| HP\_Health · 449>483>485 | e.hp\_event == 50 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297213) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297214) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297215) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297216) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297217) | signal Shade\_of\_a\_Vrex\_Invoker\_\_\_\_ · 297217, 1, 10 • SetHP NPC.MaxHP • set\_next\_hp\_event 50 |
| HP\_Death · - | — | depop\_with\_timer 297212 |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297218 HP\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.death\_complete 297218 HP\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.timer 297218 HP\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.combat 297218 HP\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.signal 297218 HP\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.hp 297218 HP\_Health |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.combat 297217 Shadefive\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.signal 297217 Shadefive\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297217 Shadefive\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.timer 297217 Shadefive\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.waypoint\_arrive 297217 Shadefive\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.combat 297216 Shadefour\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.signal 297216 Shadefour\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297216 Shadefour\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.timer 297216 Shadefour\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.waypoint\_arrive 297216 Shadefour\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.combat 297215 Shadethree\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.signal 297215 Shadethree\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297215 Shadethree\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.timer 297215 Shadethree\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.waypoint\_arrive 297215 Shadethree\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.combat 297214 Shadetwo\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.signal 297214 Shadetwo\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297214 Shadetwo\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.timer 297214 Shadetwo\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.waypoint\_arrive 297214 Shadetwo\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.combat 297213 Shadeone\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.signal 297213 Shadeone\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297213 Shadeone\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.timer 297213 Shadeone\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.waypoint\_arrive 297213 Shadeone\_Arrive |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.signal 297212 Trigger\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297212 Trigger\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297199 Raziya\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.death\_complete 297199 Raziya\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297061 Akello\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.death\_complete 297061 Akello\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297197 Jahzara\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.death\_complete 297197 Jahzara\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297059 Kashka\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.death\_complete 297059 Kashka\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.spawn 297057 Malik\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "highpriest" Event.death\_complete 297057 Malik\_Death |

## I01503

**history of the isle** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/history_of_the_isle.lua)

NPC candidates 340752, 340753, 340754

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| guard\_death · 19>23 | artifact\_spawn → artifact.valid | AddItem variable artifacts\[artifact\_count\] · 1 |
| guard\_death · 19>23>28 | artifact\_spawn → artifact.valid → not dropped\_bag and math.random() \< artifact\_count / 3 | AddItem ? #60265 · 1, false |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 340752 guard\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 340753 guard\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 340754 guard\_death |

## I01504

**holy hour** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/holy_hour.lua)

NPC candidates 340433

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| move\_npcs · - | — | get\_npcs get\_npcs |
| move\_npcs · 45>48 | otherwise → npc.Y \> 1100 and npc.X \> 700 | SetEntityVariable "wp", "2" • MoveTo bridge.x, bridge.y, bridge.z, bridge.h, true |
| move\_npcs · 45>51 | otherwise → otherwise | SetEntityVariable "wp", "1" • MoveTo corner.x, corner.y, corner.z, corner.h, true |
| scan\_waypoint · - | — | get\_npcs get\_npcs callback |
| callback 64 · 65 | not npc:IsEngaged() and not npc:IsMoving() and npc:GetEntityVariable("wp") == "1" and npc:CalculateDistance(corner.x, corner.y, corner.z) \< dist | SetEntityVariable "wp", "2" • MoveTo bridge.x, bridge.y, bridge.z, bridge.h, true |
| scan\_bridge · - | — | get\_npcs get\_npcs callback |
| callback 77 · 78 | not npc:IsEngaged() and npc:CalculateDistance(bridge.x, bridge.y, bridge.z) \< dist | [L79 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/holy_hour.lua#L79) barrier, crosses, bridge, passes · variable • Depop |
| check\_failed · - | — | get\_npcs get\_npcs |
| check\_failed · 96 | #remaining\_npcs + killed\_count \< 50 | [L98 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/holy_hour.lua#L98) worshipers, crossed, bridge, island, longer |
| holy\_hour\_spawn · - | — | set\_timer "move\_npcs", 250 \* 1000 |
| holy\_hour\_spawn · - | — | set\_timer "scan\_bridge", 5 \* 1000 |
| holy\_hour\_spawn · - | — | set\_timer "check\_failed", 5 \* 1000 |
| holy\_hour\_spawn · - | — | set\_timer "scan\_waypoint", 500 |
| holy\_hour\_timer · 120 | e.timer == "move\_npcs" | [L121 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/holy_hour.lua#L121) increases, chanting, rebounds, distant, gonging • move\_npcs move\_npcs |
| holy\_hour\_timer · 123 | e.timer == "scan\_bridge" | scan\_bridge scan\_bridge • check\_failed check\_failed |
| holy\_hour\_timer · 126 | e.timer == "scan\_waypoint" | scan\_waypoint scan\_waypoint |
| holy\_hour\_timer · 128 | e.timer == "check\_failed" | check\_failed check\_failed |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone zone\_controller\_id zone\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn holy\_hour\_invis\_id holy\_hour\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer holy\_hour\_invis\_id holy\_hour\_timer |

## I01505

**house of the autumn rose** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/house_of_the_autumn_rose.lua)

NPC candidates 340501, 340506

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ambush\_combat · 2 | e.joined | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/house_of_the_autumn_rose.lua#L3) Hidden, assassins, ceiling, panels, above, drop • depop |
| ambush\_combat · 2>7 | e.joined → NPC.Sp2 == 280371 | spawn2 an\_Autumn\_Rose\_assassin · 340502, 0, 0, 0.0, 657.0, 156.0, 244.0 • spawn2 an\_Autumn\_Rose\_assassin · 340502, 0, 0, 13.0, 419.0, 211.0, 510.0 |
| ambush\_combat · 2>10 | e.joined → NPC.Sp2 == 280392 | spawn2 an\_Autumn\_Rose\_assassin · 340502, 0, 0, 307.0, 108.0, 261.0, 8.0 • spawn2 an\_Autumn\_Rose\_assassin · 340502, 0, 0, 310.0, 162.0, 267.0, 294.0 |
| ambush\_combat · 2>13 | e.joined → NPC.Sp2 == 280440 | spawn2 an\_Autumn\_Rose\_assassin · 340502, 0, 0, -215.0, -486.0, 334.0, 126.0 • spawn2 an\_Autumn\_Rose\_assassin · 340502, 0, 0, -54.0, -483.0, 336.0, 373.0 |
| poison\_brewer\_death · - | — | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/house_of_the_autumn_rose.lua#L21) Sensei, Gnarlshadow, Let's, students, waiting, bridge, finish, shouts |
| poison\_brewer\_death · - | — | spawn2 Sensei\_Gnarlshadow · 340016, 0, 0, -1666.0, -486.0, 332.0, 126.0 |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 340501 ambush\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 340506 poison\_brewer\_death |

## I01506

**iip** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/iip.lua)

NPC candidates 283153, 283048, 283047, 283049, 283046, 283050

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box |
| Ixvet\_Spawn · - | — | set\_timer "popevent", 6 \* 1000 |
| Ixvet\_Timer · 19 | e.timer=="popevent" | stop\_timer "popevent" • depop\_all 283046 • depop\_all 283153 • depop\_all 283049 • depop\_all 283047 • spawn2 Construct\_of\_War · 283046, 0, 0, -457, 672, -97, 312 • spawn2 Construct\_of\_War · 283046, 0, 0, -471, 602, -97, 449 • spawn2 Construct\_of\_War · 283046, 0, 0, -533, 631, -97, 256 • spawn2 Construct\_of\_War · 283046, 0, 0, -523, 500, -97, 0 • spawn2 Construct\_of\_War · 283046, 0, 0, -490, 500, -97, 0 • spawn2 Construct\_of\_War · 283046, 0, 0, -469, 563, -97, 384 • spawn2 Talwin\`s\_remains · 283153, 0, 0, -574, 568, -97, 336 • spawn2 #Colossus\_of\_War · 283049, 0, 0, -584, 586, -89, 130 • spawn2 Aneuk\_Controller · 283047, 0, 0, -530, 533, -97, 254 • spawn2 Aneuk\_Controller · 283047, 0, 0, -488, 633, -97, 436 |
| Ixvet\_Timer · 39 | e.timer=="flavor1" | stop\_timer "flavor1" • set\_timer "flavor2", 6 \* 1000 |
| Ixvet\_Timer · 44 | e.timer=="flavor2" | stop\_timer "flavor2" • signal #Abena\_Taifa · 283081, 1 |
| Ixvet\_Combat · 55 | e.joined | stop\_timer "popevent" |
| Ixvet\_Combat · 57 | otherwise | set\_timer "popevent", 3 \* 1000 |
| Ixvet\_Death · - | — | depop 283153 |
| Ixvet\_Death · - | — | spawn2 #Talwin\`s\_remains · 283048, 0, 0, -574, 568, -98, 336 |
| Ixvet\_Death · - | — | [L65 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/iip.lua#L65) Ikaav, Ixvet, Pox, Muramites, Seizing, Barindu, opportunity, freedom, slaves, thrown, chaos |
| Ixvet\_Signal · 70 | e.signal==1 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/iip.lua#L71) interest, fruits, today, gone, i've • set\_timer "flavor1", 6 \* 1000 |
| Construct\_Combat · 88 | e.joined | set\_timer "oobcheck", 3 \* 1000 |
| Construct\_Combat · 90 | otherwise | stop\_timer "oobcheck" |
| Construct\_Timer · 96 | not room\_box:contains(NPC.X, NPC.Y) | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| Controller\_Combat · 112 | e.joined | set\_timer "aggrolink", 6 \* 1000 • AddToHateList player, 1 • AddToHateList player, 1 |
| Controller\_Combat · 112>116 | e.joined → poison == 0 | signal Construct\_of\_War · 283046, 1 |
| Controller\_Combat · 119 | otherwise | stop\_timer "aggrolink" |
| Controller\_Death · - | — | signal #Colossus\_of\_War · 283049, 1 |
| Controller\_Timer · 130>131>134 | poison == 0 → e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 283046 or npc.NPCTypeID == 283049) | AddToHateList NPC.HateRandom, 1 |
| Controller\_Timer · 139 | otherwise | signal Construct\_of\_War · 283046, 2 |
| Controller\_Timer · 139>141 | otherwise → poison == 1 and aneuk\_emote == 0 | [L142 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/iip.lua#L142) Constructs, intruders, protect, scepter, raises, calls • [L143 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/iip.lua#L143) concentration, doubles, losing, poison, burns |
| Talwin\_Spawn · - | — | set\_timer "liedown", 500 |
| Talwin\_Timer · 155 | e.timer == "liedown" | SetAppearance 3 • stop\_timer "liedown" |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.spawn 283153 Talwin\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.timer 283153 Talwin\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.spawn 283048 Talwin\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.timer 283048 Talwin\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.combat 283047 Controller\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.timer 283047 Controller\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.signal 283047 Controller\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.death\_complete 283047 Controller\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.signal 283049 Colossus\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.signal 283046 Construct\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.combat 283046 Construct\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.timer 283046 Construct\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.signal 283050 Ixvet\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.spawn 283050 Ixvet\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.combat 283050 Ixvet\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.timer 283050 Ixvet\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'iip' Event.death\_complete 283050 Ixvet\_Death |

## I01507

**in the shadows** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/in_the_shadows.lua)

NPC candidates 343094, 343095, 343159, 343160, 343162, 343163

**Inputs** · shoulder my burden

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| setup\_event · - | — | SetAppearance 3 • unique\_spawn corrupted\_drake · 343093, 0, 0, -4667, 814, 132, 497.8 |
| setup\_event · - | — | SetAppearance 3 • unique\_spawn corrupted\_drake · 343165, 0, 0, -4279, 576, 132, 322.5 |
| setup\_event · - | — | SetAppearance 3 • unique\_spawn corrupted\_drake · 343166, 0, 0, -4362, 165, 131, 335.0 |
| setup\_event · - | — | SetAppearance 3 • unique\_spawn corrupted\_drake · 343167, 0, 0, -4662, 67, 131, 335.0 |
| reset\_event · - | — | depop\_all total\_npc\_list\[i\] |
| reset\_event · - | — | unique\_spawn Vishimtar\_the\_Fallen · 343094, 65, 0, -4550.12, 583.67, 129.62, 245 |
| reset\_event · - | — | setup\_event setup\_event |
| Player\_Death · - | — | spawn2 #a\_spirit\_wraith · 343096, 0, 0, NPC.X, NPC.Y, NPC.Z + 20, NPC.Heading |
| Player\_Disconnect · - | — | spawn2 #a\_spirit\_wraith · 343096, 0, 0, NPC.X, NPC.Y, NPC.Z + 20, NPC.Heading |
| make\_attackable · - | — | SetAppearance 0 |
| make\_attackable · 60 | random\_client.valid and not random\_client.Feigned | AddToHateList random\_client, 1 |
| Vish\_Combat · 68 | e.joined | set\_next\_hp\_event 99 • stop\_timer "reset" |
| Vish\_Combat · 73 | otherwise | set\_timer "reset", 2 \* 60 \* 1000 |
| Vish\_Timer · - | — | stop\_timer e.timer |
| Vish\_Timer · 81 | e.timer == "reset" | reset\_event reset\_event |
| Vish\_Timer · 83>84 | e.timer == "withering\_corruption" → not NPC.HateTop:CastToClient():FindBuff(6641) | CastedSpellFinished 6641, NPC.HateTop |
| Vish\_Timer · 83 | e.timer == "withering\_corruption" | set\_timer "withering\_corruption", 45 \* 1000 |
| Vish\_Timer · 88 | e.timer == "eggs" | [L89 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/in_the_shadows.lua#L89) Vishimtar, children, presence, awaken, caused, hungry • set\_timer "hatch", 60 \* 1000 • set\_timer "eggs", math.random(75,120) \* 1000 • spawn2 a\_tainted\_egg · 343095, 0, 0, unpack(egg\_locations\[egg\_position\]) |
| Vish\_Timer · 94>95 | e.timer == "hatch" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(343095) | depop\_all 343095 • AddToHateList NPC.HateRandom, 1 • spawn2 #a\_corrupted\_drakeling · 343161, 0, 0, unpack(egg\_locations\[egg\_position\]) |
| Vish\_Timer · 102 | e.timer == "incorporeal" | set\_timer "incorporeal", 60 \* 1000 |
| Vish\_Timer · 102>104 | e.timer == "incorporeal" → incorporeal\_count \< 4 | spawn2 #incorporeal\_shadow · 343159, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Vish\_Timer · 108>112 | e.timer == "doom" → client.valid | CastedSpellFinished 6646, client |
| Vish\_Timer · 108 | e.timer == "doom" | set\_timer "doom", 45 \* 1000 |
| Vish\_Timer · 122 | e.timer == "mournful\_repop" | depop\_all 343163 • spawn2 #mournful\_spirit · 343163, 67, 0, -4588.09, 799.42, 133.03, 245.0 • spawn2 #mournful\_spirit · 343163, 68, 0, -4446.01, 720.14, 133.24, 236.0 • spawn2 #mournful\_spirit · 343163, 69, 0, -4578.29, 161.82, 133.23, 35.3 • spawn2 #mournful\_spirit · 343163, 70, 0, -4457.00, 139.62, 133.22, 461.8 • set\_timer "mournful\_repop", 30 \* 1000 |
| Vish\_Timer · 130>131 | e.timer == "hp\_lock" → NPC.HPRatio \< hp\_locked\_value | SetHP new\_hp |
| Vish\_Timer · 130 | e.timer == "hp\_lock" | set\_timer "hp\_lock", 1000 |
| Vish\_HP · 141 | e.hp\_event == 99 | set\_timer "eggs", math.random(180,360) \* 1000 • set\_timer "withering\_corruption", 45 \* 1000 • set\_next\_hp\_event 76 |
| Vish\_HP · 145 | e.hp\_event == 76 | spawn2 #cloud\_of\_concentrated\_chaos · 343162, 66, 0, -4573.35, 137.25, 132.04, 36.3 • set\_timer "incorporeal", 1 \* 1000 • set\_next\_hp\_event 51 |
| Vish\_HP · 149 | e.hp\_event == 51 | spawn2 #cloud\_of\_concentrated\_chaos · 343162, 66, 0, -4573.35, 137.25, 132.04, 36.3 • signal corrupted\_drake · 343093, 1 • signal corrupted\_drake · 343165, 1 • signal corrupted\_drake · 343166, 1 • signal corrupted\_drake · 343167, 1 • set\_next\_hp\_event 26 |
| Vish\_HP · 156 | e.hp\_event == 26 | set\_timer "doom", 1 \* 1000 • spawn2 #cloud\_of\_concentrated\_chaos · 343162, 66, 0, -4573.35, 137.25, 132.04, 36.3 • spawn2 #mournful\_spirit · 343163, 67, 0, -4588.09, 799.42, 133.03, 245.0 • spawn2 #mournful\_spirit · 343163, 68, 0, -4446.01, 720.14, 133.24, 236.0 • spawn2 #mournful\_spirit · 343163, 69, 0, -4578.29, 161.82, 133.23, 35.3 • spawn2 #mournful\_spirit · 343163, 70, 0, -4457.00, 139.62, 133.22, 461.8 • set\_timer "mournful\_repop", 30 \* 1000 • set\_timer "hp\_lock", 1000 |
| Vish\_Death · - | — | spawn2 a\_chest · 343164, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Vish\_Death · - | — | depop\_all total\_npc\_list\[i\] |
| Corrupted\_Spawn · 180 | event\_started | make\_attackable make\_attackable NPC, true |
| Corrupted\_Signal · - | — | make\_attackable make\_attackable NPC, true |
| Corrupted\_Death · 191 | corrupted\_id == 343093 | spawn2 corrupted\_drake · 343093, 0, 0, -4667, 814, 132, 497.8 |
| Corrupted\_Death · 193 | corrupted\_id == 343165 | spawn2 corrupted\_drake · 343165, 0, 0, -4279, 576, 132, 322.5 |
| Corrupted\_Death · 195 | corrupted\_id == 343166 | spawn2 corrupted\_drake · 343166, 0, 0, -4362, 165, 131, 335.0 |
| Corrupted\_Death · 197 | corrupted\_id == 343167 | spawn2 corrupted\_drake · 343167, 0, 0, -4662, 67, 131, 335.0 |
| Incorporeal\_Death · - | — | spawn2 #lifedrain shadow · 343160, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Mourning\_Say · 250>251 | e.message:findi("shoulder my burden") → player:FindBuff(6646) | [L253 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/in_the_shadows.lua#L253) corruption, destroying, mournful, absorbs, process • depop |
| Mourning\_Say · 250>251>258 | e.message:findi("shoulder my burden") → player:FindBuff(6646) → hp\_locked\_value \<= 0 | stop\_timer "doom" • stop\_timer "hp\_lock" • stop\_timer "mournful\_spirit" |
| Mourning\_Say · 250>266 | e.message:findi("shoulder my burden") → otherwise | depop |
| event\_encounter\_load · 273 | player\_disconnect\_adds | register\_player\_event Event.disconnect Player\_Disconnect |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 343094 Vish\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 343094 Vish\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 343094 Vish\_HP |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 343094 Vish\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn corrupted\_drakes\[npc\_id\] Corrupted\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal corrupted\_drakes\[npc\_id\] Corrupted\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete corrupted\_drakes\[npc\_id\] Corrupted\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 343095 Egg\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 343159 Incorporeal\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 343160 Lifedrain\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.death 343162 Cloud\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 343163 Mourning\_Say |
| event\_encounter\_load · - | — | register\_player\_event Event.death Player\_Death |
| event\_encounter\_load · - | — | setup\_event setup\_event |

## I01508

**infested** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/infested.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| try\_emote · 13>15 | emote\_count \< emote\_number and kill\_count \>= req.min → math.random() \< chance | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/infested.lua#L16) slightly, echoing, tunnels, ground, shakes |
| zone\_death · 24 | not e.killed:IsPet() | try\_emote try\_emote |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |

## I01509

**inny** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/inny.lua)

NPC candidates 186201, 186107, 186198, 186158, 186195, 186199, 186200

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Control\_Spawn · - | — | set\_timer "popinny", 60 \* 1000 |
| Control\_Signal · - | — | set\_timer "popinny", math.random(14400,21600) \* 1000 |
| Control\_Timer · 26 | e.timer=="popinny" | stop\_timer "popinny" • unique\_spawn Innoruuk · 186158, 0, 0, -460, -1597, 83, 0 |
| Real\_Death · - | — | depop\_with\_timer 186201 |
| Real\_Combat · 37 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • stop\_timer "resetevent" |
| Real\_Combat · 40 | otherwise | stop\_timer "OOBcheck" • set\_timer "resetevent", 300 \* 1000 |
| Real\_Timer · 48 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Real\_Timer · 48>50 | e.timer=="OOBcheck" → NPC.Y \> -1215 | CastSpell 3230, NPC.ID |
| Real\_Timer · 48>54 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| Real\_Timer · 57 | e.timer=="resetevent" | stop\_timer "resetevent" • signal Event\_Control\_Inny · 186201, 1 • depop\_all 186195 • depop\_all 186198 • depop\_all 186199 • depop\_all 186200 • depop |
| Real\_Timer · 65 | e.timer=="hate" | stop\_timer "hate" |
| Real\_Timer · 65>69 | e.timer=="hate" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 186198) | AddToHateList NPC.HateRandom, 1 |
| Real\_Spawn · - | — | set\_timer "resetevent", 300 \* 1000 |
| Real\_Spawn · - | — | set\_next\_hp\_event 30 |
| Real\_Hp · 82 | e.hp\_event == 30 | signal #Evangelist\_of\_Hate · 186198, 1 • set\_next\_hp\_event 5 • set\_timer "hate", 1 \* 1000 |
| Evangelist\_Death · - | — | signal #Innoruuk · 186107, 1 |
| Evangelist\_Spawn · - | — | [L113 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/inny.lua#L113) Fools |
| Evangelist\_Spawn · - | — | set\_timer "text", 3 \* 1000 |
| Evangelist\_Timer · 120 | e.timer=="text" | [L122 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/inny.lua#L122) Lord, Master, unstoppable, extinguish, existence, children, honestly · question • stop\_timer "text" • set\_timer "text2", 30 \* 1000 |
| Evangelist\_Timer · 124 | e.timer=="text2" | stop\_timer "text2" • set\_timer "spawninny", 4 \* 1000 |
| Evangelist\_Timer · 128 | e.timer=="spawninny" | stop\_timer "spawninny" • unique\_spawn #Innoruuk · 186107, 0, 0, -420, -1292, 25, 255 • set\_timer "checkadds", 2 \* 1000 |
| Evangelist\_Timer · 133 | e.timer=="checkadds" | stop\_timer "checkadds" • set\_timer "checkadds", 5 \* 1000 |
| Evangelist\_Timer · 133>136 | e.timer=="checkadds" → imps \< 9 | [L137 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/inny.lua#L137) Join, brethren, hateful • spawn2 an\_evil\_little\_imp · 186195, 0, 0, -420, -1292, 25, 255 |
| Evangelist\_Timer · 133>151 | e.timer=="checkadds" → addset \< 4 | [L152 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/inny.lua#L152) Join, brethren, hateful • spawn2 eq.ChooseRandom(ADDS\_TYPES\[1\], ADDS\_TYPES\[2\]), 0, 0, -420, -1292, 25, 255 |
| Imp\_Death · - | — | signal #Evangelist\_of\_Hate · 186198, 2 |
| Addset\_Death · - | — | signal #Evangelist\_of\_Hate · 186198, 3 |
| Fake\_Death · - | — | unique\_spawn #Evangelist\_of\_Hate · 186198, 25, 0, -460, -1455, 65, 255 |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.spawn 186201 Control\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.signal 186201 Control\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.timer 186201 Control\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.spawn 186107 Real\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.signal 186107 Real\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.timer 186107 Real\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.combat 186107 Real\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.death\_complete 186107 Real\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.hp 186107 Real\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.spawn 186198 Evangelist\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.signal 186198 Evangelist\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.timer 186198 Evangelist\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.death\_complete 186198 Evangelist\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.death\_complete 186158 Fake\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.death\_complete 186195 Imp\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.death\_complete 186199 Addset\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'inny' Event.death\_complete 186200 Addset\_Death |

## I01510

**jelvan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua)

NPC candidates 317004, 317099, 317100, 317101

**Inputs** · hail / hear / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Jelvan\_Spawn · - | — | clear\_event clear\_event e |
| Jelvan\_Say · 34>35 | not event\_started → e.message:findi("hail") | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L36) \[hear\] · Shhh, thoughts, voices, break, grabs, head · question · variable • [L36 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L36) hear |
| Jelvan\_Say · 34>37 | not event\_started → e.message:findi("hear") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L38) \[help\] · tormentors, destroy, trying, break, power · hunt |
| Jelvan\_Say · 34>39 | not event\_started → e.message:findi("help") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L40) already, seeping, coming, killed, bones · question • clear\_event clear\_event e • unique\_spawn Tanthi\_the\_Tormentor · 317099, 0, 0, -174, 2152, -149, 334 • unique\_spawn Tantho\_the\_Tormentor · 317100, 0, 0, -341, 2152, -149, 154 • unique\_spawn Tanthu\_the\_Tormentor · 317101, 0, 0, -252, 2008, -149, 0 • set\_timer "check\_event\_status", 1 \* 1000 • set\_timer "balance\_check", 1 \* 1000 • set\_timer "blessing\_check", 60 \* 1000 • set\_timer "check\_leash", 3 \* 1000 • set\_timer "depop\_event", 15 \* 1000 |
| Jelvan\_Timer · 57>78 | e.timer == "check\_event\_status" → tormentors\_alive == 0 | [L83 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L83) Jelvan's, gratitude, shadows, shouts, hear, runs • signal zone\_status · 317116, 317004 • unique\_spawn Jelvan\`s\_Keepsake · 317111, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| Jelvan\_Timer · 57>86 | e.timer == "check\_event\_status" → tormentors\_alive == 1 | stop\_timer "balance\_check" |
| Jelvan\_Timer · 57>88 | e.timer == "check\_event\_status" → not tanthi\_aggro and not tantho\_aggro and not tanthu\_aggro and not depopping | set\_timer "depop\_event", 15 \* 1000 |
| Jelvan\_Timer · 57>91 | e.timer == "check\_event\_status" → depopping and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) | stop\_timer "depop\_event" |
| Jelvan\_Timer · 95>96 | e.timer == "depop\_event" → not tanthi\_aggro and not tantho\_aggro and not tanthu\_aggro and depopping | clear\_event clear\_event e • depop\_all 317099 • depop\_all 317100 • depop\_all 317101 |
| Jelvan\_Timer · 102 | e.timer == "check\_leash" | Leash\_Tormentors Leash\_Tormentors e |
| Jelvan\_Timer · 104>157>158 | e.timer == "balance\_check" and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) → hp\_difference \>= 20 → not suppression\_spell | set\_timer "suppression\_spell", 60 \* 1000 |
| Jelvan\_Timer · 104>162 | e.timer == "balance\_check" and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) → otherwise | stop\_timer "suppression\_spell" |
| Jelvan\_Timer · 104>167>168 | e.timer == "balance\_check" and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) → hp\_difference \>= 15 → not torment\_spell | set\_timer "torment\_spell", 60 \* 1000 |
| Jelvan\_Timer · 104>172 | e.timer == "balance\_check" and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) → otherwise | stop\_timer "torment\_spell" |
| Jelvan\_Timer · 104>177>178 | e.timer == "balance\_check" and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) → hp\_difference \>= 11 → not relinquish\_spell | set\_timer "relinquish\_spell", 60 \* 1000 |
| Jelvan\_Timer · 104>182 | e.timer == "balance\_check" and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) → otherwise | stop\_timer "relinquish\_spell" |
| Jelvan\_Timer · 104>187>188 | e.timer == "balance\_check" and (tanthi\_aggro or tantho\_aggro or tanthu\_aggro) → hp\_difference \>= 6 → blessing\_spell | [L190 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L190) theirs, fight, power, sorry |
| Jelvan\_Timer · 195>196 | e.timer == "blessing\_check" → blessing\_spell | [L200 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L200) See source • CastSpell 5674, eq.get\_entity\_list():GetNPCByNPCTypeID(317099).Target.ID, 0, 1 • CastSpell 5674, eq.get\_entity\_list():GetNPCByNPCTypeID(317100).Target.ID, 0, 1 • CastSpell 5674, eq.get\_entity\_list():GetNPCByNPCTypeID(317101).Target.ID, 0, 1 |
| Jelvan\_Timer · 195>201>203 | e.timer == "blessing\_check" → otherwise → npc.valid | [L204 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/jelvan.lua#L204) Jelvan's, assistance, balance, calls, tips |
| Jelvan\_Timer · 207 | e.timer == "suppression\_spell" | signal Tanthu\_the\_Tormentor · lowest\_npc, 10 |
| Jelvan\_Timer · 209 | e.timer == "torment\_spell" | signal Tanthu\_the\_Tormentor · lowest\_npc, 11 |
| Jelvan\_Timer · 211 | e.timer == "relinquish\_spell" | signal Tanthu\_the\_Tormentor · lowest\_npc, 12 |
| Tormentor\_Combat · 218 | e.joined | set\_timer "cast", math.random(10,45) \* 1000 • Aggro\_Tormentor Aggro\_Tormentor e |
| Aggro\_Tormentor · - | — | AddToHateList NPC.HateTop, 1 |
| Aggro\_Tormentor · - | — | AddToHateList NPC.HateTop, 1 |
| Aggro\_Tormentor · - | — | AddToHateList NPC.HateTop, 1 |
| Tormentor\_Timer · 251 | myid == 317099 and e.timer == "cast" | CastSpell 5678, NPC.Target.ID • set\_timer "cast", 45 \* 1000 |
| Tormentor\_Timer · 254 | myid == 317100 and e.timer == "cast" | CastSpell 5679, NPC.Target.ID • set\_timer "cast", 45 \* 1000 |
| Tormentor\_Timer · 257 | myid == 317101 and e.timer == "cast" | CastSpell 5680, NPC.Target.ID • set\_timer "cast", 45 \* 1000 |
| Tormentor\_Timer · 260>261 | e.timer == "check\_leash" → NPC:CalculateDistance( -256, 2100, -120.9) \> 140 or NPC.Z \> -130 or NPC.Z \< -160 | Leash\_Tormentors Leash\_Tormentors e |
| Tormentor\_Timer · 264 | e.timer == "unleash" | stop\_timer "leasing" |
| Tormentor\_Signal · 270 | e.signal == 1 | CastSpell 16234, 0, 0, 1 • CastSpell 16234, 0, 0, 1 • CastSpell 16234, 0, 0, 1 |
| callback 276 · 270>277 | e.signal == 1 → ent:IsClient() | MovePCInstance 317, instance\_id, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, 0 |
| Tormentor\_Signal · 283 | e.signal == 10 | CastSpell 5677, NPC.Target.ID |
| Tormentor\_Signal · 285 | e.signal == 11 | CastSpell 5676, NPC.Target.ID |
| Tormentor\_Signal · 287 | e.signal == 12 | CastSpell 5675, NPC.Target.ID |
| Leash\_Tormentors · 297>298 | tanthi\_l.valid → tanthi\_l:CalculateDistance( -256, 2100, -120.9) \> 140 or tanthi\_l.Z \> -130 or tanthi\_l.Z \< -160 | signal Tanthi\_the\_Tormentor · 317099, 1 |
| Leash\_Tormentors · 301>302 | tantho\_o.valid → tantho\_o:CalculateDistance( -256, 2100, -120.9) \> 140 or tantho\_o.Z \> -130 or tantho\_o.Z \< -160 | signal Tantho\_the\_Tormentor · 317100, 1 |
| Leash\_Tormentors · 305>306 | tanthu\_u.valid → tanthu\_u:CalculateDistance( -256, 2100, -120.9) \> 140 or tanthu\_u.Z \> -130 or tanthu\_u.Z \< -160 | signal Tanthu\_the\_Tormentor · 317101, 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.spawn 317004 Jelvan\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.say 317004 Jelvan\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.timer 317004 Jelvan\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.combat 317099 Tormentor\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.timer 317099 Tormentor\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.combat 317100 Tormentor\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.timer 317100 Tormentor\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.combat 317101 Tormentor\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.timer 317101 Tormentor\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.signal 317099 Tormentor\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.signal 317100 Tormentor\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'jelvan' Event.signal 317101 Tormentor\_Signal |

## I01511

**keeper** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua)

NPC candidates 294622, 294620

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| KeeperSpawn · - | — | set\_next\_hp\_event 50 |
| KeeperHp · 19 | e.hp\_event == 50 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L21) Keeper, Altar, infuriated • set\_timer "aerampoff", 5 \* 1000 • set\_next\_inc\_hp\_event 52 • set\_next\_hp\_event 10 |
| KeeperHp · 25 | e.hp\_event == 10 | [L27 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L27) Keeper, Altar, infuriated • set\_timer "aerampoff", 5 \* 1000 |
| KeeperHp · 29 | e.inc\_hp\_event == 52 | set\_next\_hp\_event 50 |
| KeeperTimer · 35 | e.timer=="assail" | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L36) Adhere, assailants, violently, battle, ground, quakes • set\_timer "assail", 60\*1000 • spawn2 Altar\_Assailant · 294622, 0, 0, 680, 59, -73, 156 • spawn2 Altar\_Assailant · 294622, 0, 0, 816, 125, -73, 248 • spawn2 Altar\_Assailant · 294622, 0, 0, 744, 46, -73, 202 • spawn2 Altar\_Assailant · 294622, 0, 0, 746, 125, -73, 120 • spawn2 Altar\_Assailant · 294622, 0, 0, 908, 111, -73, 300 • spawn2 Altar\_Assailant · 294622, 0, 0, 852, 73, -73, 292 • spawn2 Altar\_Assailant · 294622, 0, 0, 852, 73, -73, 292 • spawn2 Altar\_Assailant · 294622, 0, 0, 803, 84, -73, 0 • spawn2 Altar\_Assailant · 294622, 0, 0, 888, 123, -73, 410 |
| KeeperTimer · 47 | e.timer=="adhere" | [L48 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L48) adherent, battle, ground, calls, forth • set\_timer "adhere", 100\*1000 |
| KeeperTimer · 47>50 | e.timer=="adhere" → num\_adhere==0 | spawn2 #Altar\_Adherent · 294615, 0, 0, 803, 84, -73, 0 |
| KeeperTimer · 47>52 | e.timer=="adhere" → num\_adhere==1 | spawn2 #Altar\_Adherent\_ · 294637, 0, 0, 803, 84, -73, 0 |
| KeeperTimer · 47>54 | e.timer=="adhere" → num\_adhere==2 | spawn2 #Altar\_Adherent\_\_ · 294638, 0, 0, 803, 84, -73, 0 |
| KeeperTimer · 47>56 | e.timer=="adhere" → num\_adhere==3 | spawn2 #Altar\_Adherent\_\_\_ · 294639, 0, 0, 803, 84, -73, 0 |
| KeeperTimer · 47>58 | e.timer=="adhere" → num\_adhere==4 | spawn2 #Altar\_Adherent\_\_\_\_ · 294640, 0, 0, 803, 84, -73, 0 |
| KeeperTimer · 47>63 | e.timer=="adhere" → num\_adhere \>=5 | stop\_timer "adhere" |
| KeeperTimer · 66 | e.timer=="bury" | [L67 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L67) attempt, crushes, ground, enemy, bury • set\_timer "bury", math.random(10,40) \* 1000 • CastedSpellFinished 5001, NPC.HateRandom |
| KeeperTimer · 70 | e.timer=="shrap" | set\_timer "shrap", 30\*1000 • CastedSpellFinished 4188, NPC.HateRandom |
| callback 76 · 73>77 | e.timer=="throw" → ent:IsClient() and NPC:CalculateDistance(ent.X, ent.Y, ent.Z) \>= 100 | MovePCInstance 294, instance\_id, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, 0 |
| KeeperTimer · 73 | e.timer=="throw" | [L85 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L85) aggressively, enemies, several, tosses, casts · standing • set\_timer "throw", 40\*1000 |
| KeeperTimer · 73>87 | e.timer=="throw" → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 4185, NPC.HateTop |
| KeeperTimer · 73>89 | e.timer=="throw" → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom |
| KeeperTimer · 73>93 | e.timer=="throw" → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| KeeperTimer · 98 | e.timer=="reset" | depop\_all 294615 • depop\_all 294622 • depop\_all 294637 • depop\_all 294638 • depop\_all 294639 • depop\_all 294640 • SetHP NPC.MaxHP • CastSpell 3791, NPC.ID • stop\_timer "reset" |
| KeeperTimer · 109 | e.timer=="aerampoff" | [L112 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L112) Keeper, Altar, infuriated, longer • stop\_timer "aerampoff" |
| KeeperCombat · 117 | e.joined | set\_timer "assail", math.random(10,15) \* 1000 • set\_timer "adhere", math.random(45,60) \* 1000 • set\_timer "shrap", math.random(5,10) \* 1000 • set\_timer "throw", math.random(14,20) \* 1000 • set\_timer "bury", math.random(5,20) \* 1000 • stop\_timer "reset" |
| KeeperCombat · 124 | otherwise | stop\_timer "assail" • stop\_timer "shrap" • stop\_timer "bury" • stop\_timer "adhere" • stop\_timer "throw" • set\_timer "reset", 180\*1000 |
| KeeperDeath · - | — | spawn2 a\_pile\_of\_bones · 294621, 0, 0, 680, 59, -73, 156 |
| KeeperDeath · - | — | spawn2 a\_pile\_of\_bones · 294621, 0, 0, 937, 14, -72, 400 |
| KeeperDeath · - | — | spawn2 a\_pile\_of\_bones · 294621, 0, 0, 908, 111, -73, 300 |
| KeeperDeath · - | — | spawn2 a\_pile\_of\_bones · 294621, 0, 0, 685, 1, -73, 114 |
| KeeperDeath · - | — | signal lockout\_ikkinz · 294631, 8 |
| KeeperDeath · - | — | [L140 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keeper.lua#L140-L141) Keeper, Altar, Txevu, Congratulations, uncovering, defeated, priests, secrets, trouble · variable |
| KeeperDeath · - | — | depop\_all 294622 |
| KeeperDeath · - | — | depop\_all 294615 |
| KeeperDeath · - | — | depop\_all 294637 |
| KeeperDeath · - | — | depop\_all 294638 |
| KeeperDeath · - | — | depop\_all 294639 |
| KeeperDeath · - | — | depop\_all 294640 |
| KeeperDeath · - | — | stop\_timer "adhere" |
| AssailSpawn · - | — | set\_timer "deactivate", 15 \* 1000 |
| AssailTimer · 160 | e.timer == "deactivate" | stop\_timer "deactivate" • SetAppearance 3 • set\_timer "depop", 5 \* 1000 |
| AssailTimer · 168 | e.timer == "depop" | depop |
| AssailTimer · 170 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| AssailTimer · 170>172 | e.timer=="OOBcheck" → NPC.Y \< -70 | CastSpell 3791, NPC.ID |
| AssailTimer · 170>176 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| AssailCombat · 183 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| AssailCombat · 186 | otherwise | stop\_timer "OOBcheck" |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.combat 294622 AssailCombat |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.spawn 294622 AssailSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.timer 294622 AssailTimer |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.timer 294620 KeeperTimer |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.combat 294620 KeeperCombat |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.spawn 294620 KeeperSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.hp 294620 KeeperHp |
| event\_encounter\_load · - | — | register\_npc\_event "keeper" Event.death\_complete 294620 KeeperDeath |

## I01512

**keldovan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua)

NPC candidates 317005, 317102, 317103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Keldovan\_Death · - | — | signal zone\_status · 317116, 317005 |
| Keldovan\_Combat · 43 | e.joined | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L44) earned, feet · gratitude, conflict • set\_timer "packmaster", math.random(5,30) \* 1000 • set\_timer "torment", math.random(5,30) \* 1000 • set\_timer "touch", math.random(5,30) \* 1000 • set\_timer "say", 300 \* 1000 • set\_timer "aggro\_link", 1000 • stop\_timer "depop\_dogs" |
| Keldovan\_Combat · 43>52 | e.joined → not CheckDogAlive(755) | spawn2 eq.ChooseRandom(317102,317103), 0, 0, -48, 755, -239.9, 420 |
| Keldovan\_Combat · 43>56 | e.joined → not CheckDogAlive(746) | spawn2 eq.ChooseRandom(317102,317103), 0, 0, 44, 746, -239.9, 60 |
| Keldovan\_Combat · 43>60 | e.joined → not CheckDogAlive(643) | spawn2 eq.ChooseRandom(317102,317103), 0, 0, 51, 643, -239.9, 180 |
| Keldovan\_Combat · 43>64 | e.joined → not CheckDogAlive(642) | spawn2 eq.ChooseRandom(317102,317103), 0, 0, -37, 642, -239.9, 330 |
| Keldovan\_Combat · 67 | otherwise | stop\_timer "packmaster" • stop\_timer "torment" • stop\_timer "touch" • stop\_timer "say" • set\_timer "depop\_dogs", 6 \* 1000 • stop\_timer "aggro\_link" |
| Keldovan\_Signal · 78 | e.signal == 1 | set\_timer "Dog\_NE", 3000 |
| Keldovan\_Signal · 80 | e.signal == 2 | set\_timer "Dog\_NW", 3000 |
| Keldovan\_Signal · 82 | e.signal == 3 | set\_timer "Dog\_SW", 3000 |
| Keldovan\_Signal · 84 | e.signal == 4 | set\_timer "Dog\_SE", 3000 |
| Keldovan\_Signal · - | — | set\_timer "decrease\_dog", 45\*1000 |
| Keldovan\_Signal · - | — | check\_dogs check\_dogs e, 1 |
| Keldovan\_Timer · 92 | e.timer == "say" | [L93 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L93) earned, feet · gratitude, conflict |
| Keldovan\_Timer · 94 | e.timer == "packmaster" | CastSpell 4720, NPC.Target.ID • set\_timer "packmaster", 30\*1000 |
| Keldovan\_Timer · 97>98 | e.timer == "torment" → torment\_enabled | CastSpell 5676, NPC.Target.ID |
| Keldovan\_Timer · 97 | e.timer == "torment" | set\_timer "torment", 60\*1000 |
| Keldovan\_Timer · 102>103 | e.timer == "touch" → touch\_enabled | CastSpell 5679, NPC.Target.ID |
| Keldovan\_Timer · 102 | e.timer == "touch" | set\_timer "touch", 45\*1000 |
| Keldovan\_Timer · 107 | e.timer == "Dog\_NE" | stop\_timer "Dog\_NE" • spawn2 eq.ChooseRandom(317102,317103), 0, 0, -48, 755, -239.9, 420 |
| Keldovan\_Timer · 110 | e.timer == "Dog\_NW" | stop\_timer "Dog\_NW" • spawn2 eq.ChooseRandom(317102,317103), 0, 0, 44, 746, -239.9, 60 |
| Keldovan\_Timer · 113 | e.timer == "Dog\_SW" | stop\_timer "Dog\_SW" • spawn2 eq.ChooseRandom(317102,317103), 0, 0, 51, 643, -239.9, 180 |
| Keldovan\_Timer · 116 | e.timer == "Dog\_SE" | stop\_timer "Dog\_SE" • spawn2 eq.ChooseRandom(317102,317103), 0, 0, -37, 642, -239.9, 330 |
| Keldovan\_Timer · 119 | e.timer == "depop\_dogs" | stop\_timer "depop\_dogs" • depop\_all 317102 • depop\_all 317103 |
| Keldovan\_Timer · 124 | e.timer == "decrease\_dog" | check\_dogs check\_dogs e, -1 |
| Keldovan\_Timer · 137 | e.timer == "aggro\_link" | set\_timer "aggro\_link", 6 \* 1000 |
| Keldovan\_Timer · 137>141>145 | e.timer == "aggro\_link" → mob.valid and mob:IsNPC() and not mob:IsEngaged() → NPC.HateTop.valid | AddToHateList NPC.HateTop, 10 |
| check\_dogs · 154>164 | dead\_dogs \<= 1 → inc\_or\_dec \< 0 | [L165 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L165) defense, magical, regains, aura |
| check\_dogs · 167>168 | dead\_dogs == 2 → inc\_or\_dec \> 0 | [L169 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L169) protection, wavers, magic, reels, pain |
| check\_dogs · 167>170 | dead\_dogs == 2 → otherwise | [L171 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L171) attacks, quicken, begins |
| check\_dogs · 179>180 | dead\_dogs == 3 → inc\_or\_dec \> 0 | [L181 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L181) protection, dwindles, howls, slow |
| check\_dogs · 179>182 | dead\_dogs == 3 → otherwise | [L183 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L183) awareness, regain, seems |
| check\_dogs · 188>189 | dead\_dogs == 4 → inc\_or\_dec \> 0 | [L190 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L190) appears, sense, less |
| check\_dogs · 188>191 | dead\_dogs == 4 → otherwise | [L192 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L192) regains, combat, stance |
| check\_dogs · 197>198 | dead\_dogs == 5 → inc\_or\_dec \> 0 | [L199 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/keldovan.lua#L199) ability, attacks, shakes, focus, loses |
| Dog\_Death · 211 | NPC.SpawnPointY == 755 | signal Keldovan\_the\_Harrier · 317005, 1 |
| Dog\_Death · 213 | NPC.SpawnPointY == 746 | signal Keldovan\_the\_Harrier · 317005, 2 |
| Dog\_Death · 215 | NPC.SpawnPointY == 643 | signal Keldovan\_the\_Harrier · 317005, 3 |
| Dog\_Death · 217 | NPC.SpawnPointY == 642 | signal Keldovan\_the\_Harrier · 317005, 4 |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.combat 317005 Keldovan\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.signal 317005 Keldovan\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.timer 317005 Keldovan\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.death\_complete 317005 Keldovan\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.death\_complete 317102 Dog\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.death\_complete 317103 Dog\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.spawn 317102 Dog\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'keldovan' Event.spawn 317103 Dog\_Spawn |

## I01513

**kelekdrix** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kelekdrix.lua)

NPC candidates 296024, 296025, 296026, 296084, 296083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| KeleSpawn · - | — | MoveTo 510.0, -495.0, 6.0, -1.0, true |
| KeleCombat · 31 | e.joined and not event\_started | signal #Kelekdrix,\_Herald\_of\_Trushar · 296024, 1, 2 \* 1000 |
| KeleSignal · 41 | e.signal == 1 | [L42 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kelekdrix.lua#L42) Kelekdrix, Herald, Trushar, Bury, Offer, demonstration, protection, geomantic, minions, wrapped • signal #Kelekdrix,\_Herald\_of\_Trushar · 296024, 2, 10 \* 1000 |
| KeleSignal · 46 | e.signal == 2 | set\_timer "adds", (90 + math.random(130)) \* 1000 • AddToHateList eq.get\_entity\_list():GetRandomClient(NPC.X,NPC.Y,NPC.Z,500\*500) • spawn2 #Watcher\_of\_Kelekdrix · 296025, 0, 0, 280, -445, -1, 0 • AddToHateList eq.get\_entity\_list():GetRandomClient(NPC.X,NPC.Y,NPC.Z,500\*500) • spawn2 #Usher\_of\_Kelekdrix · 296026, 0, 0, 280, -545, -1, 0 • AddToHateList eq.get\_entity\_list():GetRandomClient(NPC.X,NPC.Y,NPC.Z,500\*500) • spawn2 #Watcher\_of\_Kelekdrix · 296084, 0, 0, 355, -545, -1, 0 • AddToHateList eq.get\_entity\_list():GetRandomClient(NPC.X,NPC.Y,NPC.Z,500\*500) • spawn2 #Usher\_of\_Kelekdrix · 296083, 0, 0, 355, -445, -1, 0 |
| KeleSignal · 54 | e.signal == 111 | AddToHateList eq.get\_entity\_list():GetRandomClient(kele.X,kele.Y,kele.Z,500\*500) • spawn2 eq.ChooseRandom(296025,296026,296084,296083), 0, 0, unpack(add\_locs\[math.random(1,4)\]) |
| KeleSignal · 59 | e.signal == 200 | set\_timer "banish", 30 \* 1000 |
| KeleSignal · 61 | e.signal == 201 | stop\_timer "banish" |
| add\_death · - | — | check\_active check\_active e |
| check\_active · 78 | not mob\_list:IsMobSpawnedByNpcTypeID(296025) and not mob\_list:IsMobSpawnedByNpcTypeID(296026) and not mob\_list:IsMobSpawnedByNpcTypeID(296084) and not mob\_list:IsMobSpawnedByNpcTypeID(296083) | signal #Kelekdrix,\_Herald\_of\_Trushar · 296024, 200 |
| KeleTimer · 85>87>89 | e.timer == "banish" → random\_hate.valid and random\_hate:IsClient() → random\_client.valid | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kelekdrix.lua#L90) afterlife, games, tire • MovePCInstance 296, eq.get\_zone\_instance\_id(), 210, -500, -26, 490 |
| KeleTimer · 95 | e.timer == "adds" | stop\_timer e.timer • set\_timer "adds", (90 + math.random(130)) \* 1000 |
| KeleTimer · 95>97 | e.timer == "adds" → count \< 4 | [L98 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kelekdrix.lua#L98) Kelekdrix, Herald, Trushar, Bury, Offer, demonstration, protection, geomantic, minions, wrapped • signal #Kelekdrix,\_Herald\_of\_Trushar · 296024, 201 • signal #Kelekdrix,\_Herald\_of\_Trushar · 296024, 111, 10 \* 1000 |
| KeleDeath · - | — | [L109 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kelekdrix.lua#L109) Kelekdrix, Herald, Trushar's, everything, contempt, denizens, unsealed, booming · hunt, conflict |
| KeleDeath · - | — | spawn2 #Mimezpo\_the\_Oracle · 296027, 0, 0, 90, -515, -27, 128 |
| KeleDeath · - | — | spawn2 #a\_pile\_of\_bones\_\_ · 296077, 0, 0, 526, -495, 7, 386 |
| KeleDeath · - | — | set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "2", tostring(eq.seconds("6h")) |
| KeleDeath · - | — | depop\_all 296025 |
| KeleDeath · - | — | depop\_all 296026 |
| KeleDeath · - | — | depop\_all 296084 |
| KeleDeath · - | — | depop\_all 296083 |
| KeleDeath · - | — | signal zone\_status · 296070, 296024 |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.timer 296024 KeleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.combat 296024 KeleCombat |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.spawn 296024 KeleSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.death\_complete 296024 KeleDeath |
| event\_encounter\_load · - | — | register\_npc\_event 'kelekdrix' Event.signal 296024 KeleSignal |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.death\_complete 296025 add\_death |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.death\_complete 296026 add\_death |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.death\_complete 296084 add\_death |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.death\_complete 296083 add\_death |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.timer 296025 KeleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.timer 296026 KeleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.timer 296084 KeleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "kelekdrix" Event.timer 296083 KeleTimer |

## I01514

**kessdonas perch** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kessdonas_perch.lua)

NPC candidates 339110, 339109, 339116, 339111, 339115

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box |
| Kess\_Combat · 33 | e.joined | [L38 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kessdonas_perch.lua#L38) Kessdona, Enlightened, understanding, reflection, venture, place, says · question • stop\_timer "fail" • stop\_timer "respawn" • set\_timer "oobcheck", 3 \* 1000 • set\_timer "charm", 90 \* 1000 |
| Kess\_Combat · 39 | otherwise | set\_timer "fail", 30 \* 1000 • set\_timer "respawn", 40 \* 1000 |
| Kess\_Spawn · - | — | reset\_event reset\_event e |
| reset\_event · - | — | spawn2 active\_manashard\_guardian · 339109, 0, 0, 1257.17, 6330.92, 747.16, 462.3 |
| reset\_event · - | — | spawn2 inactive\_manashard\_guardian · 339108, 0, 0, 1158.62, 6328.01, 745.01, 28.5 |
| reset\_event · - | — | spawn2 inactive\_manashard\_guardian · 339118, 0, 0, 1128.33, 6414.53, 744.35, 129.5 |
| reset\_event · - | — | spawn2 inactive\_manashard\_guardian · 339119, 0, 0, 1156.67, 6486.17, 745.00, 196.3 |
| reset\_event · - | — | spawn2 inactive\_manashard\_guardian · 339120, 0, 0, 1229.06, 6507.49, 754.67, 235.3 |
| reset\_event · - | — | spawn2 inactive\_manashard\_guardian · 339121, 0, 0, 1305.75, 6458.83, 752.10, 329.0 |
| reset\_event · - | — | set\_next\_hp\_event 90 |
| spawn\_protectors · - | — | spawn2 protector\_table\[protector\_order\]\[1\], unpack(protector\_locs\[1\]) |
| spawn\_protectors · - | — | spawn2 protector\_table\[protector\_order\]\[2\], unpack(protector\_locs\[2\]) |
| spawn\_protectors · - | — | spawn2 protector\_table\[protector\_order\]\[3\], unpack(protector\_locs\[3\]) |
| spawn\_protectors · - | — | spawn2 protector\_table\[protector\_order\]\[4\], unpack(protector\_locs\[4\]) |
| spawn\_protectors · - | — | [L74 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kessdonas_perch.lua#L74) Kessdona, Enlightened, regenerates, protectors, strength, attuned, isolate · question |
| Kess\_HP · 78 | e.hp\_event == 90 and not all\_manashards\_dead | SetHP NPC.MaxHP \* 0.96 • signal active\_manashard\_guardian · 339109, 1 • set\_next\_hp\_event 90 |
| Kess\_HP · 84 | e.hp\_event == 80 and number\_of\_correct\_protector\_kills == 0 | set\_timer "Lock", 1000 • spawn\_protectors spawn\_protectors e |
| Kess\_HP · 87 | e.hp\_event == 60 and number\_of\_correct\_protector\_kills == 1 | set\_timer "Lock", 1000 • spawn\_protectors spawn\_protectors e |
| Kess\_HP · 90 | e.hp\_event == 40 and number\_of\_correct\_protector\_kills == 2 | set\_timer "Lock", 1000 • spawn\_protectors spawn\_protectors e |
| Kess\_HP · 93 | e.hp\_event == 20 and number\_of\_correct\_protector\_kills == 3 | set\_timer "Lock", 1000 • spawn\_protectors spawn\_protectors e |
| Fake\_Death · - | — | signal #Kessdona\_the\_Enlightened · 339110, 2 |
| Fake\_Death · - | — | depop\_all 339111 |
| Fake\_Death · - | — | depop\_all 339115 |
| Correct\_Death · - | — | depop\_all 339111 |
| Correct\_Death · - | — | depop\_all 339115 |
| Correct\_Death · - | — | signal #Kessdona\_the\_Enlightened · 339110, 3 |
| Kess\_Signal · 116 | e.signal == 1 | set\_next\_hp\_event 80 |
| Kess\_Signal · 120>121 | e.signal == 2 → number\_of\_correct\_protector\_kills == 0 | SetHP NPC.MaxHP • stop\_timer 'Lock' • set\_next\_hp\_event 80 |
| Kess\_Signal · 120>125 | e.signal == 2 → number\_of\_correct\_protector\_kills == 1 | SetHP NPC.MaxHP • stop\_timer 'Lock' • set\_next\_hp\_event 60 |
| Kess\_Signal · 120>129 | e.signal == 2 → number\_of\_correct\_protector\_kills == 2 | SetHP NPC.MaxHP • stop\_timer 'Lock' • set\_next\_hp\_event 40 |
| Kess\_Signal · 120>133 | e.signal == 2 → number\_of\_correct\_protector\_kills == 3 | SetHP NPC.MaxHP • stop\_timer 'Lock' • set\_next\_hp\_event 20 |
| Kess\_Signal · 138>139 | e.signal == 3 → number\_of\_correct\_protector\_kills == 1 | stop\_timer 'Lock' • set\_next\_hp\_event 60 |
| Kess\_Signal · 138>142 | e.signal == 3 → number\_of\_correct\_protector\_kills == 2 | stop\_timer 'Lock' • set\_next\_hp\_event 40 |
| Kess\_Signal · 138>145 | e.signal == 3 → number\_of\_correct\_protector\_kills == 3 | stop\_timer 'Lock' • set\_next\_hp\_event 20 |
| Kess\_Signal · 138>148 | e.signal == 3 → number\_of\_correct\_protector\_kills == 4 | stop\_timer 'Lock' |
| Kess\_Timer · 160>161 | e.timer == "Lock" → number\_of\_correct\_protector\_kills == 0 | SetHP NPC.MaxHP \* 0.80 |
| Kess\_Timer · 160>163>164 | e.timer == "Lock" → number\_of\_correct\_protector\_kills \>= 1 → kess\_hp\_lock\_percent \>= 20 | SetHP NPC.MaxHP \* (kess\_hp\_lock\_percent / 100.0) |
| Kess\_Timer · 168 | e.timer == "fail" | stop\_timer 'fail' • depop 339109 • depop 339108 • depop 339118 • depop 339119 • depop 339120 • depop 339121 • depop 339111 • depop 339115 • depop 339116 |
| Kess\_Timer · 179 | e.timer == "respawn" | depop 339110 • spawn2 #Kessdona\_the\_Enlightened · 339110, 0, 0, 1227, 6338.75, 744.19, 73.0 • stop\_timer 'respawn' |
| Kess\_Timer · 183>187 | e.timer == "charm" → client.valid | CastedSpellFinished 6544, client |
| Active\_Manashard\_Signal · 200>201 | e.signal == 1 → active\_manashard\_hp == 0 | SetHP NPC.MaxHP \* (5 / 100.0) • make\_attackable make\_attackable NPC, true • depop 339108 • depop 339118 • depop 339119 • depop 339120 • depop 339121 • AddToHateList eq.get\_entity\_list().RandomClient, 1 • spawn2 depleted\_manashard\_guardian · 339116, 0, 0, 1257.17, 6330.92, 747.16, 462.3 • AddToHateList eq.get\_entity\_list().RandomClient, 1 • spawn2 depleted\_manashard\_guardian · 339116, 0, 0, 1158.62, 6328.01, 745.01, 28.5 • AddToHateList eq.get\_entity\_list().RandomClient, 1 • spawn2 depleted\_manashard\_guardian · 339116, 0, 0, 1128.33, 6414.53, 744.35, 129.5 • AddToHateList eq.get\_entity\_list().RandomClient, 1 • spawn2 depleted\_manashard\_guardian · 339116, 0, 0, 1156.67, 6486.17, 745.00, 196.3 • AddToHateList eq.get\_entity\_list().RandomClient, 1 • spawn2 depleted\_manashard\_guardian · 339116, 0, 0, 1229.06, 6507.49, 754.67, 235.3 |
| Active\_Manashard\_Signal · 200>216 | e.signal == 1 → otherwise | SetHP NPC.MaxHP \* (active\_manashard\_hp / 100.0) |
| Depleted\_Manashard\_Spawn · - | — | SetHP NPC.MaxHP \* 0.05 |
| Depleted\_Manashard\_Spawn · - | — | [L224 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kessdonas_perch.lua#L224) animated, depleted, guardian, reserves, charges · conflict |
| Depleted\_Manashard\_Death · 228 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(339116) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(339109) | signal #Kessdona\_the\_Enlightened · 339110, 1 |
| Kess\_Death · - | — | spawn2 a\_chest · 339117, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Kess\_Death · - | — | update\_task\_activity dz\_task\_id, 2, 1 |
| Kess\_BeginCast · 240 | e.spell:ID() == 6543 | [L241 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/kessdonas_perch.lua#L241) Kessdona, disintegrating, preparing, exhale, fills, flame |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 339110 Kess\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.cast\_begin 339110 Kess\_BeginCast |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 339110 Kess\_HP |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 339110 Kess\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 339110 Kess\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 339110 Kess\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 339109 Active\_Manashard\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 339116 Depleted\_Manashard\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 339116 Depleted\_Manashard\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 339110 Kess\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 339111 Fake\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 339115 Correct\_Death |

## I01515

**king** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/king.lua)

NPC candidates 334041, 334040, 334039, 334038, 334037, 334036, 334035, 334094, 334095, 334110

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box -130, -680, -460, 360 |
| CheckLeash · 49 | not leash\_box:contains(NPC.X, NPC.Y) | SetHP NPC.MaxHP |
| PortalAdds · 58 | id \> 0 | spawn2 id, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading |
| ExploadOrb · - | — | spawn2 a\_gelidin\_crystal · 334110, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading |
| ExploadOrb · - | — | spawn2 a\_gelidin\_crystal · 334110, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading |
| ExploadOrb · - | — | spawn2 a\_gelidin\_crystal · 334110, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading |
| ExploadOrb · - | — | spawn2 a\_gelidin\_crystal · 334110, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading |
| ExploadOrb · - | — | depop |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334034, 0, 0, -254.000000, -348.000000, -775.640015, 198.800004 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334113, 0, 0, -227.350693, -330.371887, -775.744202, 200.75 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334112, 0, 0, -201.000000, -315.000000, -771.000000, 208 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334115, 0, 0, 100.360001, -310.549988, -775.650024, 293.200012 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334114, 0, 0, 128.330002, -325.309998, -775.650024, 301.200012 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334111, 0, 0, 153.787323, -343.277649, -775.744202, 311 |
| KingSpawn · - | — | unique\_spawn #Prince\_Ilsin · 334040, 0, 0, -215.000000, -580.000000, -768.375000, 0.000000 |
| KingSpawn · - | — | unique\_spawn #Prince\_Cynin · 334039, 0, 0, -181.529999, -579.500000, -775.599976, 1.6 |
| KingSpawn · - | — | unique\_spawn #Prince\_Scyllus · 334038, 0, 0, -148.000000, -580.000000, -768.375000, 0 |
| KingSpawn · - | — | unique\_spawn #Prince\_Britalic · 334037, 0, 0, 59.000000, -580.000000, -768.375000, 0 |
| KingSpawn · - | — | unique\_spawn #Prince\_Allin · 334036, 0, 0, 92.400002, -579.369995, -775.599976, 0 |
| KingSpawn · - | — | unique\_spawn #Prince\_Kiranus · 334035, 0, 0, 127.000000, -580.000000, -768.375000, 0 |
| KingSpawn · - | — | set\_timer "tether", 6 \* 1000 |
| KingSpawn · - | — | CheckPortals CheckPortals |
| KingTimer · 101 | e.timer == "tether" | CheckLeash CheckLeash e |
| KingTimer · 103>104 | e.timer == "portals" → NPC:IsEngaged() | set\_timer "portals", math.random(40,60) \* 1000 • spawn2 an\_icy\_orb · 334095, 0, 0, portal.X, portal.Y, portal.Z, portal.Heading |
| KingTimer · 103>108 | e.timer == "portals" → otherwise | stop\_timer "portals" |
| KingTimer · 112>115 | e.timer == "aggro" → get\_client.valid and not get\_client.Feigned | AddToHateList get\_client, 1 |
| KingCombat · 122>123 | e.joined → not timerstate\[NPC.ID\] | set\_timer "portals", 5000 |
| KingCombat · 122 | e.joined | stop\_timer "aggro" |
| KingCombat · 128 | otherwise | set\_timer "aggro", 5 \* 1000 |
| KingSignal · - | — | set\_timer "aggro", 5 \* 1000 |
| PrinceSpawn · - | — | set\_timer "tether", 6 \* 1000 |
| PrinceTimer · 149 | e.timer == "tether" | CheckLeash CheckLeash e |
| PrinceTimer · 151>152 | e.timer == "portals" → NPC:IsEngaged() | set\_timer "portals", math.random(40,60) \* 1000 • PortalAdds PortalAdds portals\[NPC.NPCTypeID\] |
| PrinceTimer · 151>155 | e.timer == "portals" → otherwise | stop\_timer "portals" |
| PrinceTimer · 159>162 | e.timer == "aggro" → get\_client.valid and not get\_client.Feigned | AddToHateList get\_client, 1 |
| PrinceTimer · 165>166>170 | e.timer == "hatelink" → NPC.NPCTypeID == 334036 or NPC.NPCTypeID == 334037 or NPC.NPCTypeID == 334035 → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 334036 or npc.NPCTypeID == 334037 or npc.NPCTypeID == 334035 or npc.NPCTypeID == 334094) | AddToHateList NPC.HateRandom, 1 |
| PrinceTimer · 165>174>178 | e.timer == "hatelink" → NPC.NPCTypeID == 334038 or NPC.NPCTypeID == 334040 or NPC.NPCTypeID == 334039 → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 334038 or npc.NPCTypeID == 334040 or npc.NPCTypeID == 334039 or npc.NPCTypeID == 334094) | AddToHateList NPC.HateRandom, 1 |
| PrinceCombat · 187>188 | e.joined → not timerstate\[NPC.ID\] | set\_timer "portals", 5000 |
| PrinceCombat · 187 | e.joined | stop\_timer "aggro" • set\_timer "hatelink", 4 \* 1000 |
| PrinceCombat · 195>196 | otherwise → add\_sequence == 1 | set\_timer "aggro", 5 \* 1000 |
| PrinceCombat · 195 | otherwise | stop\_timer "hatelink" |
| PrinceSignal · - | — | set\_timer "aggro", 5 \* 1000 |
| PrinceDeath · 210 | princecount == 0 | signal #King\_Gelaqua · 334041, 1 |
| PrinceDeath · 218 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334036) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334037) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334035) | signal #Prince\_Cynin · 334039, 1 • signal #Prince\_Scyllus · 334038, 1 • signal #Prince\_Ilsin · 334040, 1 |
| PrinceDeath · 233 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334038) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334040) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334039) | signal #Prince\_Britalic · 334037, 1 • signal #Prince\_Allin · 334036, 1 • signal #Princess\_Quellon · 334045, 1 |
| FeranSpawn · - | — | set\_timer "depop", 270000 |
| FeranTimer · 267 | e.timer == "depop" | depop |
| OrbSpawn · 273 | king ~= nil | MoveTo king.X, king.Y, king.Z, 0, true |
| OrbSpawn · - | — | set\_timer "check\_dist", 2000 |
| CrystalSpawn · - | — | set\_timer "depop", 420000 |
| CrystalSpawn · - | — | CastSpell 5760, 0 |
| CrystalSpawn · - | — | set\_timer "ae", 4000 |
| AddTimer · 290 | e.timer == "depop" | depop |
| AddTimer · 292 | e.timer == "ae" | CastSpell 5760, 0 |
| AddTimer · 294>296 | e.timer == "check\_dist" → orbstate\[NPC.ID\] == 0 and king ~= nil | MoveTo king.X, king.Y, king.Z, 0, true |
| AddTimer · 294>296>299>301 | e.timer == "check\_dist" → orbstate\[NPC.ID\] == 0 and king ~= nil → DistanceToWaypoint(NPC) \<= 10 → client.valid | MoveTo client.X, client.Y, client.Z, 0, true |
| AddTimer · 294>296>299>305 | e.timer == "check\_dist" → orbstate\[NPC.ID\] == 0 and king ~= nil → DistanceToWaypoint(NPC) \<= 10 → otherwise | ExploadOrb ExploadOrb NPC |
| AddTimer · 294>309>311 | e.timer == "check\_dist" → otherwise → target.valid | MoveTo target.X, target.Y, target.Z, 0, true |
| AddTimer · 294>309>311>313 | e.timer == "check\_dist" → otherwise → target.valid → DistanceToWaypoint(NPC) \<= 3 | ExploadOrb ExploadOrb NPC |
| AddTimer · 294>309>316 | e.timer == "check\_dist" → otherwise → otherwise | ExploadOrb ExploadOrb NPC |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334041 KingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334041 KingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334041 KingCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.signal 334041 KingSignal |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.death\_complete 334041 KingDeath |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334040 PrinceSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334039 PrinceSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334038 PrinceSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334037 PrinceSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334036 PrinceSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334035 PrinceSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334040 PrinceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334039 PrinceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334038 PrinceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334037 PrinceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334036 PrinceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334035 PrinceTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334040 PrinceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334039 PrinceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334038 PrinceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334037 PrinceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334036 PrinceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334035 PrinceCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.signal 334040 PrinceSignal |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.signal 334039 PrinceSignal |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.signal 334038 PrinceSignal |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.signal 334037 PrinceSignal |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.signal 334036 PrinceSignal |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.signal 334035 PrinceSignal |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.death\_complete 334040 PrinceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.death\_complete 334039 PrinceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.death\_complete 334038 PrinceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.death\_complete 334037 PrinceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.death\_complete 334036 PrinceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.death\_complete 334035 PrinceDeath |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334094 FeranSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.combat 334094 FeranCombat |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334094 FeranTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334095 OrbSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334095 AddTimer |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.spawn 334110 CrystalSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "king" Event.timer 334110 AddTimer |
| event\_encounter\_load · - | — | CheckPortals CheckPortals |

## I01516

**lair unguarded** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lair_unguarded.lua)

NPC candidates 340513, 340510

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 30 | has\_all\_statues(client) | [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lair_unguarded.lua#L31) statues, moment, surges, power, sense • stop\_timer "check\_statues" |
| guardian\_spawn · - | — | spawn2 npc\_id, 0, 0, loc.x, loc.y, loc.z, loc.h |
| breath\_spawn · - | — | set\_timer "process", 5 \* 1000 |
| breath\_timer · 57>59 | target\_knockback\_id \> 0 → target.valid and not target:IsCrouching() | CastSpell 904, target.ID |
| breath\_timer · 63>66 | check\_knockback and math.random(2) == 1 → target.valid and not target:IsCorpse() and target:IsClient() | [L67 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lair_unguarded.lua#L67) whirlwind, focusing, incoming, against, profile |
| event\_encounter\_load · - | — | set\_timer "check\_statues", 60 \* 1000, e.encounter |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340513 guardian\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340510 breath\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 340510 breath\_timer |
| event\_encounter\_load · - | — | register\_player\_event Event.click\_door player\_click\_door |

## I01517

**lavaspinner hunting** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lavaspinner_hunting.lua)

**Inputs** · lavaspinner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_egg · - | — | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lavaspinner_hunting.lua#L26) slightly, echoing, tunnels, ground, shakes |
| spawn\_egg · 27 | egg\_count \< 3 | spawn2 unhatched\_lavaspinner\_eggs · 341068, 0, 0, loc.x, loc.y, loc.z, loc.h |
| spawn\_egg · 32 | otherwise | spawn2 unhatched\_lavaspinner\_eggs · 341069, 0, 0, -1481.0, -1520, -103, 0 |
| try\_spawn\_eggs · 40>44 | egg\_count \< egg\_number and kill\_count \>= req.min → roll \< chance | spawn\_egg spawn\_egg |
| zone\_death · 52 | egg\_count \< 4 and not e.killed:IsPet() and e.killed.Name:find("lavaspinner") | try\_spawn\_eggs try\_spawn\_eggs |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |

## I01518

**lavaspinners locals** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lavaspinners_locals.lua)

**Inputs** · dervish / \_Delve\_ / lavaspinner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_spawn · 4>6 | not player:IsPet() → roll \<= 0.75 and player.Name:find("dervish") | AddItem Ionized Ore #48140 · 1 |
| zone\_spawn · 4>8 | not player:IsPet() → roll \<= 0.50 and player.Name:find("\_Delve\_") | AddItem Drake Scales #48141 · 1 |
| zone\_spawn · 4>10 | not player:IsPet() → roll \<= 0.75 and player.Name:find("lavaspinner") | AddItem Magma Carapace #48142 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn\_zone 10 zone\_spawn |

## I01519

**lost comrades** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lost_comrades.lua)

NPC candidates 343493, 343478, 343485, 343488

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_death · 4>7 | killed \< 20 and not e.killed:IsPet() → killed == 20 | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lost_comrades.lua#L8) Shargone, Ice, Drake, hibernation, deafening, awakens, shakes, frost • spawn2 Shargone,\_the\_Ice\_Drake · 343000, 0, 0, 3739.0, -1011.0, -358.0, 349.0 |
| dorsa\_say · 16 | e.message:findi("hail") | [L17 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lost_comrades.lua#L17) Beware, frozen-scale, adventurer, scrawled, appears, message · warning, conflict |
| corpse\_say · 22 | e.message:findi("hail") | [L23 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lost_comrades.lua#L23) Judging, somewhere, location, dragged, corpse, deeper · conflict |
| kallendro\_say · 28 | e.message:findi("hail") | [L30 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/lost_comrades.lua#L30) Shargone, That's, Orb, Midwinter, separated--shargone, hibernating, adventurer, t-t-t-hank, but-t-t-t · hunt, warning · variable • CastSpell 5466, player.ID |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 343493 dorsa\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 343478 corpse\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 343485 corpse\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 343488 kallendro\_say |

## I01520

**maestro** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/maestro.lua)

NPC candidates 186196, 186111, 186191, 186192, 186193, 186194

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Control\_Spawn · - | — | set\_timer "popmaestro", 60 \* 1000 |
| Control\_Signal · - | — | set\_timer "popmaestro", 60 \* 1000 |
| Control\_Timer · 19 | e.timer=="popmaestro" | stop\_timer "popmaestro" • unique\_spawn #Maestro\_of\_Rancor · 186111, 0, 0, -130, -480, 31, 128 |
| Maestro\_Combat · 26 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • stop\_timer "resetevent" |
| Maestro\_Combat · 29 | otherwise | stop\_timer "OOBcheck" • set\_timer "resetevent", 60 \* 1000 |
| Maestro\_Timer · 37 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Maestro\_Timer · 37>39 | e.timer=="OOBcheck" → NPC.Y \< -560 or NPC.Y \> -358 or NPC.X \> -94 or NPC.X \< -351 | CastSpell 3230, NPC.ID |
| Maestro\_Timer · 37>43 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| Maestro\_Timer · 46 | e.timer=="resetevent" | stop\_timer "resetevent" • signal Event\_Control\_Maestro · 186196, 1 • depop\_all 186191 • depop\_all 186193 • depop\_all 186192 • depop\_all 186194 • depop\_all 186197 • depop |
| Maestro\_Spawn · - | — | set\_next\_hp\_event 95 |
| Maestro\_Hp · 63 | e.hp\_event == 95 | spawn2 #a\_silent\_banshee · 186197, 0, 0, -293, -409, 23, 254 • spawn2 #a\_silent\_banshee · 186197, 0, 0, -283, -557, 23, 3 • spawn2 #a\_silent\_banshee · 186197, 0, 0, -349, -480, 23, 127 • set\_next\_hp\_event 75 |
| Maestro\_Hp · 68 | e.hp\_event == 75 | [L73 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/maestro.lua#L73) Someone, haunting, playing, floats, begun, music • [L74 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/maestro.lua#L74) Maestro, Rancor, chortles, mortals, senses, dance, sweet • spawn2 #an\_accompanist · 186191, 0, 0, -117.37, -477, 35.88, 129.2 • spawn2 #an\_accompanist · 186191, 0, 0, -117.37, -483, 35.88, 129.2 • set\_next\_hp\_event 40 |
| Maestro\_Hp · 75 | e.hp\_event == 40 | depop\_all 186197 • spawn2 #a\_screeching\_banshee · 186192, 0, 0, -291, -421, 23.23, 256 • spawn2 #a\_moaning\_banshee · 186193, 0, 0, -333, -480, 23.23, 129.2 • spawn2 #a\_wailing\_banshee · 186194, 0, 0, -293, -541, 23.23, 2 |
| Maestro\_Signal · 86 | e.signal == 2 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/maestro.lua#L89) Maestro, magnificent, uncrumple, banshees, clenched, singing · request, question • spawn2 eq.ChooseRandom(186193,186192,186194), 0, 0, -291, -421, 23.23, 256 • spawn2 eq.ChooseRandom(186193,186192,186194), 0, 0, -333, -480, 23.23, 129.2 |
| Maestro\_Death · - | — | depop\_with\_timer 186196 |
| Accompanist\_Death · 98 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(186191) | signal #Maestro\_of\_Rancor · 186111, 1 |
| Banshee\_Death · 105 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(186192) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(186193) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(186194) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(186111) | signal #Maestro\_of\_Rancor · 186111, 2 |
| Moaning\_Combat · 112 | e.joined | set\_timer "nuke", math.random(2,5) \* 1000 |
| Moaning\_Combat · 114 | otherwise | stop\_timer "nuke" |
| Moaning\_Timer · 120>123 | e.timer=="nuke" → rand ==1 | CastedSpellFinished 943, NPC.HateTop |
| Moaning\_Timer · 120>125 | e.timer=="nuke" → rand == 2 | CastedSpellFinished 2817, NPC.HateTop |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.spawn 186196 Control\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.signal 186196 Control\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.timer 186196 Control\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.combat 186111 Maestro\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.timer 186111 Maestro\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.signal 186111 Maestro\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.hp 186111 Maestro\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.spawn 186111 Maestro\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.death\_complete 186111 Maestro\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.death\_complete 186191 Accompanist\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.death\_complete 186192 Banshee\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.death\_complete 186193 Banshee\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.death\_complete 186194 Banshee\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.combat 186193 Moaning\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'maestro' Event.timer 186193 Moaning\_Timer |

## I01521

**mageepic 1 5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mageepic_1_5.lua)

NPC candidates 303100, 303101, 303102, 303103, 303104, 303105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Air\_Spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| Air\_Spawn · - | — | set\_next\_hp\_event 80 |
| Air\_Timer · 7 | e.timer=="depop" | stop\_timer "depop" • depop\_all 303105 • depop\_all 303104 • depop\_all 303103 • depop\_all 303102 • depop\_all 303101 • depop\_all 303100 |
| Air\_HP · 19 | e.hp\_event == 80 | set\_next\_hp\_event 60 • spawn2 Elemental\_Essence\_Zephyr · 303101, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Zephyr · 303101, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading |
| Air\_HP · 32 | e.hp\_event == 60 | set\_next\_hp\_event 40 • spawn2 Elemental\_Essence\_Gust · 303102, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Gust · 303102, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Gust · 303102, 0, 0, NPC.X, NPC.Y-10, NPC.Z, NPC.Heading |
| Air\_HP · 46 | e.hp\_event == 40 | set\_next\_hp\_event 20 • spawn2 Elemental\_Essence\_Breeze · 303103, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Breeze · 303103, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Breeze · 303103, 0, 0, NPC.X, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Breeze · 303103, 0, 0, NPC.X, NPC.Y+10, NPC.Z, NPC.Heading |
| Air\_HP · 61 | e.hp\_event == 20 | set\_next\_hp\_event 10 • spawn2 Elemental\_Essence\_Wind · 303104, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Wind · 303104, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Wind · 303104, 0, 0, NPC.X, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Wind · 303104, 0, 0, NPC.X, NPC.Y+10, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Wind · 303104, 0, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading |
| Air\_HP · 77 | e.hp\_event == 10 | spawn2 Elemental\_Essence\_Current · 303105, 0, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Current · 303105, 0, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Current · 303105, 0, 0, NPC.X, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Current · 303105, 0, 0, NPC.X, NPC.Y+10, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Current · 303105, 0, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 Elemental\_Essence\_Current · 303105, 0, 0, NPC.X+10, NPC.Y+10, NPC.Z, NPC.Heading |
| Zeph\_Death · - | — | signal Elemental\_Essence\_of\_Air · 303100, 303101 |
| Gust\_Death · - | — | signal Elemental\_Essence\_of\_Air · 303100, 303102 |
| Breeze\_Death · - | — | signal Elemental\_Essence\_of\_Air · 303100, 303103 |
| Wind\_Death · - | — | signal Elemental\_Essence\_of\_Air · 303100, 303104 |
| Current\_Death · - | — | signal Elemental\_Essence\_of\_Air · 303100, 303105 |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.timer 303100 Air\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.spawn 303100 Air\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.hp 303100 Air\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.signal 303100 Air\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.death\_complete 303101 Zeph\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.death\_complete 303102 Gust\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.death\_complete 303103 Breeze\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.death\_complete 303104 Wind\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mageepic\_1\_5' Event.death\_complete 303105 Current\_Death |

## I01522

**maidens** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/maidens.lua)

NPC candidates 211060, 211076, 211084, 211085, 211086, 211080, 211082, 211083, 211077, 211078, 211079

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CustodianDeath · - | — | spawn2 #a\_norrathian\_maiden · 211077, 0, 0, -2468, -1725, -113, 130 |
| CustodianDeath · - | — | spawn2 #a\_norrathian\_maiden · 211077, 0, 0, -2485, -1719, -113, 0 |
| CustodianDeath · - | — | spawn2 #a\_norrathian\_maiden · 211077, 0, 0, -2485, -1739, -113, 256 |
| CustodianDeath · - | — | spawn2 #a\_norrathian\_maiden\_ · 211078, 0, 0, -3190, -1725, -113, 130 |
| CustodianDeath · - | — | spawn2 #a\_norrathian\_maiden\_ · 211078, 0, 0, -3172, -1740, -113, 256 |
| CustodianDeath · - | — | spawn2 #a\_norrathian\_maiden\_ · 211078, 0, 0, -3172, -1705, -113, 0 |
| CustodianDeath · - | — | spawn2 #\_a\_norrathian\_maiden · 211079, 0, 0, -3172, -1097, -113, 0 |
| CustodianDeath · - | — | spawn2 #\_a\_norrathian\_maiden · 211079, 0, 0, -3201, -1130, -113, 384 |
| CustodianDeath · - | — | spawn2 #\_a\_norrathian\_maiden · 211079, 0, 0, -3151, -1129, -113, 130 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian · 211080, 0, 0, -2400, -1600, -113, 320 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian · 211080, 0, 0, -2400, -1870, -113, 462 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian · 211080, 0, 0, -2582, -1872, -113, 41.2 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian · 211080, 0, 0, -2588, -1727, -113, 462 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian · 211080, 0, 0, -2588, -1600, -113, 41.2 |
| CustodianDeath · - | — | spawn2 #\_a\_crazed\_norrathian · 211082, 0, 0, -3318, -1841, -113, 26 |
| CustodianDeath · - | — | spawn2 #\_a\_crazed\_norrathian · 211082, 0, 0, -3319, -1725, -113, 130 |
| CustodianDeath · - | — | spawn2 #\_a\_crazed\_norrathian · 211082, 0, 0, -3299, -1621, -113, 41.2 |
| CustodianDeath · - | — | spawn2 #\_a\_crazed\_norrathian · 211082, 0, 0, -3034, -1636, -113, 346 |
| CustodianDeath · - | — | spawn2 #\_a\_crazed\_norrathian · 211082, 0, 0, -3034, -1816, -113, 316 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian\_ · 211083, 0, 0, -3293, -1027, -113, 172 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian\_ · 211083, 0, 0, -3027, -1035, -113, 130 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian\_ · 211083, 0, 0, -3035, -1229, -113, 434 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian\_ · 211083, 0, 0, -3303, -1229, -113, 346 |
| CustodianDeath · - | — | spawn2 a\_crazed\_norrathian\_ · 211083, 0, 0, -3168, -1028, -113, 316 |
| RoomOneTrashDeath · 85 | roomonetrash == 5 and roomonemaid \< 3 | spawn2 #Advocent\_Joran · 211085, 0, 0, -2349, -1894, -113, 466 |
| RoomTwoTrashDeath · 92 | roomtwotrash == 5 and roomtwomaid \< 3 | spawn2 #Halgoz\_Rellinic · 211084, 0, 0, -3337, -1617, -113, 152.4 |
| RoomThreeTrashDeath · 99 | roomthrtrash == 5 and roomthrmaid \< 3 | spawn2 #Freegan\_Haun · 211086, 0, 0, -2996, -991, -113, 306 |
| RoomOneMaidenDeath · 107 | roomonemaid == 3 | FailEvent FailEvent |
| RoomTwoMaidenDeath · 115 | roomtwomaid == 3 | FailEvent FailEvent |
| RoomThreeMaidenDeath · 123 | roomthrmaid == 3 | FailEvent FailEvent |
| BossDeath · 130 | boss == 3 | spawn2 A\_Planar\_Projection · 202368, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • DespawnEventMobs DespawnEventMobs |
| FailEvent · - | — | DespawnEventMobs DespawnEventMobs |
| TimerSpawn · - | — | set\_timer 'maidens', 7200000 |
| MaidensTimer · 147 | e.timer == 'maidens' | FailEvent FailEvent |
| DespawnEventMobs · - | — | depop\_all 211060 |
| DespawnEventMobs · - | — | depop\_all 211077 |
| DespawnEventMobs · - | — | depop\_all 211078 |
| DespawnEventMobs · - | — | depop\_all 211079 |
| DespawnEventMobs · - | — | depop\_all 211080 |
| DespawnEventMobs · - | — | depop\_all 211082 |
| DespawnEventMobs · - | — | depop\_all 211083 |
| DespawnEventMobs · - | — | depop\_all 211084 |
| DespawnEventMobs · - | — | depop\_all 211085 |
| DespawnEventMobs · - | — | depop\_all 211086 |
| AleksonSay · 166 | e.message:findi("hail") | [L167 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/maidens.lua#L167) \[ready\] · Weakling, Access, Lord, Marrs, honorable, approach, reserved, temple, ready |
| AleksonSay · 168 | e.message:findi("ready") | [L169 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/maidens.lua#L169) Lord, Marr's, servants, believe, warned, ready, fail · hunt · variable • spawn2 A\_Custodian\_of\_Marr\_ · 211076, 0, 0, NPC.X - 50, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.say 211060 AleksonSay |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211076 CustodianDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.spawn 211076 TimerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.timer 211076 MaidensTimer |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.spawn 211084 TimerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.timer 211084 MaidensTimer |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.spawn 211085 TimerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.timer 211085 MaidensTimer |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.spawn 211086 TimerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.timer 211086 MaidensTimer |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211080 RoomOneTrashDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211082 RoomTwoTrashDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211083 RoomThreeTrashDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211077 RoomOneMaidenDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211078 RoomTwoMaidenDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211079 RoomThreeMaidenDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211084 BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211085 BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "maidens" Event.death\_complete 211086 BossDeath |
| event\_encounter\_unload · - | — | DespawnEventMobs DespawnEventMobs |

## I01462

**Mask of the Hidden** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Mask_of_the_Hidden.lua)

NPC candidates 259159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zs\_spawn · - | — | set\_timer "heartbeat", 60 \* 1000 |
| heartbeat · 62>63 | e.timer == "heartbeat" → event\_locked\_out == 0 and chest\_spawned | depop chest\_id |
| heartbeat · 62>65 | e.timer == "heartbeat" → event\_locked\_out == 0 and not chest\_spawned | check\_players check\_players e |
| check\_players · 74>76>77 | player\_list ~= nil → pc.valid and pc.Y \> 5000 and not pc.GM → pc:GetItemIDAt(Slot.Face) == mask\_id | [L82 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Mask_of_the_Hidden.lua#L82) glittering, somewhere, guiding, moment, vision • set\_data "moth\_lockout", "1", "H1" • AddItem variable loot\_table\[pc:CastToClient().Class\] · 1 • unique\_spawn #a\_mysterious\_chest · chest\_id, 0, 0, chest\_loc.x, chest\_loc.y, chest\_loc.z, chest\_loc.h |
| player\_loot · 94>95 | e.corpse.NPCTypeID == chest\_id → player\_allowed\_to\_loot == 1 and NPC:HasItem(mask\_id) | [L96 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Mask_of_the_Hidden.lua#L96) dissolve, oblivion, solely, comes, hands · directions • NukeItem ? #69988 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn zone\_status\_id zs\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer zone\_status\_id heartbeat |
| event\_encounter\_load · - | — | register\_player\_event Event.loot player\_loot |
| event\_encounter\_load · - | — | unique\_spawn zone\_status · zone\_status\_id, 0, 0, 0, 0, 0, 0 |

## I01463

**Misty** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua)

NPC candidates 33161, 33162, 33163, 33165

**Inputs** · e.self:GetY() / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box |
| Deputy\_Signal · 56 | e.signal == 1 | MoveTo -2358.64, 736.61, 3.90, 429.3, true • set\_timer "Talk", 18000 |
| Deputy\_Signal · 62 | e.signal == 2 and not deputydeath | set\_timer "Rez1", 15000 |
| Deputy\_Signal · 64 | e.signal == 2 and deputydeath | stop\_timer "Rez1" |
| Deputy\_Signal · 66 | e.signal == 3 and not deputydeath | set\_timer "Rez2", 15000 |
| Deputy\_Signal · 68 | e.signal == 3 and deputydeath | stop\_timer "Rez2" |
| Deputy\_Signal · 70 | e.signal == 4 | [L72 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L72) General, Huffin, cackles • set\_timer "Adds", 90000 • set\_timer "Bags", 15000 |
| Deputy\_Signal · 75 | e.signal == 5 and stunned == 1 | set\_timer "Stun", 1000 |
| Deputy\_Signal · 95 | (e.signal == 5) and stunned == 2 | set\_timer "Stun", 1000 |
| Deputy\_Signal · 115 | (e.signal == 5) and stunned == 3 | set\_timer "Stun", 1000 |
| Deputy\_Signal · 135 | (e.signal == 5) and stunned == 4 | set\_timer "Stun", 1000 |
| Deputy\_Signal · 155 | (e.signal == 5) and stunned == 5 | set\_timer "Stun", 1000 • stop\_timer "Bags" • set\_timer "Stun", 1000 |
| Deputy\_Spawn · 190 | spawned == 1 | AddToHateList NPC.Target, 1 • set\_timer "Check", 1000 |
| Deputy\_Spawn · 200 | not phase1 | AddToHateList NPC.Target, 1 • set\_timer "Laugh", 20000 • set\_next\_hp\_event 75 • set\_timer "Mob", 3000 |
| Deputy\_Combat · 234 | e.joined | set\_timer "Fear", 150000 • stop\_timer "Fail" |
| Deputy\_Combat · 238 | otherwise | set\_timer "Fail", 10000 |
| Deputy\_Timer · 248 | e.timer == "Talk" | [L250 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L250) Crysta, actually, believe, anyone, people, goods · question • set\_timer "Convo\_", 8000 • stop\_timer "Talk" |
| Deputy\_Timer · 253 | e.timer == "Guards" | [L255 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L255) peacefully · question • set\_timer "Convo\_2", 8000 • stop\_timer "Guards" |
| Deputy\_Timer · 258 | e.timer == "Agro" | [L261 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L261) Boys · question • signal Deputy?? · 33162, 2 • signal Deputy??? · 33163, 2 • spawn2 Deputy? · 33161, 0, 0, -2358.64, 736.61, 3.90, 429.3 • depop • stop\_timer "Agro" |
| Deputy\_Timer · 267 | e.timer == "Fear" | CastSpell 3070, NPC.Target.ID |
| Deputy\_Timer · 269 | e.timer == "Convo\_" | [L271 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L271) Funny, Crysta, precious, goods · request • [L272 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L272) guards • spawn2 Deputy?? · 33162, 0, 0, -2253.81, 737.77, -453, 411.3 • spawn2 Deputy??? · 33163, 0, 0, -2411.18, 645.80, -328, 3.8 • signal Deputy?? · 33162, 1 • signal Deputy??? · 33163, 1 • set\_timer "Guards", 8000 • stop\_timer "Convo\_" |
| Deputy\_Timer · 279 | e.timer == "Convo\_2" | [L281 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L281) Prepare, yourselves, belong, idea · question • set\_timer "Agro", 10000 • stop\_timer "Convo\_2" |
| Deputy\_Timer · 284 | e.timer == "Check" and deputydeath | [L287 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L287) General, Huffin, Prepare, yourselves, weaklings, hands, yells, it's · request • stop\_timer "Check" • signal Crysta\_Tagglefoot · 33165, 1 |
| Deputy\_Timer · 290 | e.timer == "Rez1" | [L293 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L293) General, Huffin, comrades, brought, laughs, life • spawn2 Deputy?? · 33162, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "Rez1" • signal Deputy?? · 33162, 3 |
| Deputy\_Timer · 296 | e.timer == "Rez2" | [L299 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L299) General, Huffin, comrades, brought, laughs, life • spawn2 Deputy??? · 33163, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • signal Deputy??? · 33163, 3 • stop\_timer "Rez2" |
| Deputy\_Timer · 302 | e.timer == "Laugh" | [L303 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L303) pathetic, damage, can't • set\_timer "Laugh2", 15000 • stop\_timer "Laugh" |
| Deputy\_Timer · 306 | e.timer == "Laugh2" | signal Crysta\_Tagglefoot · 33165, 2 • stop\_timer "Laugh2" |
| Deputy\_Timer · 310 | e.timer == "Bags" | [L312 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L312) General, Huffin's, scattered, goodies, pockets, ground, bags • set\_timer "Sugar\_Rush2", 3000 • set\_timer "Bags", 60000 |
| Deputy\_Timer · 310>316 | e.timer == "Bags" → which == 1 | signal Crysta\_Tagglefoot · 33165, 3 |
| Deputy\_Timer · 310>323 | e.timer == "Bags" → which == 2 | signal Crysta\_Tagglefoot · 33165, 3 |
| Deputy\_Timer · 310>330 | e.timer == "Bags" → which == 3 | signal Crysta\_Tagglefoot · 33165, 3 |
| Deputy\_Timer · 338 | e.timer == "Sugar\_Rush2" | [L340 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L340) General, Huffin, remaining, frenzy, ground, candy, picks • stop\_timer "Sugar\_Rush2" • set\_timer "Sugar\_Rush2End", 15000 |
| Deputy\_Timer · 346 | e.timer == "Sugar\_Rush2End" | [L348 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L348) General, Huffin, calms, down • stop\_timer "Sugar\_Rush2End" |
| Deputy\_Timer · 353 | e.timer == "Stun" | [L355 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L355) General, Huffin, banned, yells • stop\_timer "Stun" • signal Crysta\_Tagglefoot · 33165, 5 |
| Deputy\_Timer · 361 | e.timer == "Blind" | [L362 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L362) General, Huffin, quickly, begins, raises, shines, weapon · standing |
| Deputy\_Timer · 363 | e.timer == "BlindCast" | [L365 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L365) General, Huffin, games, says • set\_timer "BlindCast", 70000 |
| Deputy\_Timer · 363>368 | e.timer == "BlindCast" → client.valid and not NPC:BehindMob(client, NPC.X, NPC.Y) | CastedSpellFinished 6556, client |
| Deputy\_Timer · 372 | e.timer == "check\_mark" | stop\_timer "check\_mark" |
| Deputy\_Timer · 382 | e.timer == "Spawn" | [L383 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L383) General, Huffin, corpses, infests, larvae, nearby, spider • set\_timer "Hatch", 20000 |
| Deputy\_Timer · 385 | e.timer == "Hatch" | depop\_with\_timer 33166 • depop\_with\_timer 33171 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2403.71, 816.01, -3.91, 128.5 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2403.71, 816.01, -3.91, 128.5 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2403.71, 816.01, -3.91, 128.5 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2403.71, 816.01, -3.91, 128.5 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2403.71, 816.01, -3.91, 128.5 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2402.93, 754.38, -3.91, 140.3 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2402.93, 754.38, -3.91, 140.3 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2402.93, 754.38, -3.91, 140.3 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2402.93, 754.38, -3.91, 140.3 • spawn2 #a\_vicious\_spider · 33167, 0, 0, -2402.93, 754.38, -3.91, 140.3 • stop\_timer "Hatch" |
| Deputy\_Timer · 400 | e.timer == "Adds" | [L404 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L404) Minions, forth • spawn2 #A\_Scarecrow · 33168, 0, 0, NPC.X+20, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 #A\_Scarecrow · 33168, 0, 0, NPC.X-20, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 #A\_Scarecrow · 33168, 0, 0, NPC.X+30, NPC.Y-10, NPC.Z, NPC.Heading |
| Deputy\_Timer · 405 | e.timer == "Fog" | CastSpell 7316, NPC.Target.ID |
| Deputy\_Timer · 407 | e.timer == "Curse" | CastSpell 7313, NPC.Target.ID |
| Deputy\_Timer · 409 | e.timer == "Cloud" | CastSpell 7757, NPC.Target.ID |
| Deputy\_Timer · 411 | e.timer == "Root" | stop\_timer "Root" |
| Deputy\_Timer · 414 | e.timer == "Fail" | signal Crysta\_Tagglefoot · 33165, 6 • depop\_all 33168 • depop\_all 33167 • depop\_all 33169 • depop\_all 33170 • depop |
| Deputy\_HP · 427 | e.hp\_event == 75 | [L429 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L429) General, Huffin, playing, games, tired, yells • [L430 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L430) General, Huffin, seething, shimmers, enters, front, eyes • AddToHateList NPC.Target, 1 • MoveTo -2375.15, 794.00, -2.90, 165.8, true • set\_timer "Root", 5000 • set\_timer "Fog", 45000 • spawn2 #A\_Ghoulish\_Guardian · 33169, 0, 0, NPC.X+20, NPC.Y+10, NPC.Z, NPC.Heading • spawn2 #A\_Ghoulish\_Guardian · 33169, 0, 0, NPC.X-20, NPC.Y-10, NPC.Z, NPC.Heading • set\_timer "Blind", 60000 • set\_timer "BlindCast", 70000 • set\_next\_hp\_event 50 |
| Deputy\_HP · 447 | e.hp\_event == 50 | [L449 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L449) General, Huffin, listen, yells • [L450 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L450) General, Huffin's, incredible, accuracy, shimmers, weapon, front • spawn2 #A\_Ravenous\_Werewolf · 33170, 0, 0, NPC.X+20, NPC.Y+10, NPC.Z, NPC.Heading • spawn2 #A\_Ravenous\_Werewolf · 33170, 0, 0, NPC.X-20, NPC.Y-10, NPC.Z, NPC.Heading • set\_timer "check\_mark", 20000 • stop\_timer "Fear" • set\_next\_hp\_event 25 |
| Deputy\_HP · 447>461 | e.hp\_event == 50 → client.valid and NPC:CalculateDistance(client.X, client.Y, client.Z) \<=1000 | [L464 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L464) looming, death, cold, feel, grip · conflict |
| Deputy\_HP · 471 | e.hp\_event == 25 | [L477 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L477) General, Huffin, Time, yells, show • [L478 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L478) General, Huffin, shimmers, becomes, enraged, front • stop\_timer "Adds" • set\_timer "Curse", 15000 • set\_timer "Cloud", 60000 • SetHP NPC.MaxHP\*0.50 • set\_timer "Spawn", 25000 |
| Deputy\_Death · - | — | [L492 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L492) reign, isnt |
| Deputy\_Death · - | — | depop\_all 33167 |
| Deputy\_Death · - | — | signal Crysta\_Tagglefoot · 33165, 4 |
| Deputy1\_Combat · 499 | e.joined | set\_next\_hp\_event 80 |
| Deputy1\_Combat · 501 | otherwise | depop |
| Deputy2\_Combat · 507 | e.joined | set\_next\_hp\_event 80 |
| Deputy2\_Combat · 509 | otherwise | depop |
| Deputy1\_Timer · 515 | e.timer == "Sugar\_Rush" | [L521 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L521) Deputy, Kilz, sugar, goes, rush • stop\_timer "Sugar\_Rush" • set\_timer "End", 20000 |
| Deputy1\_Timer · 524 | e.timer == "End" | [L530 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L530) Deputy, Kilz, stomach, feels, slows, down, sick • stop\_timer "End" |
| Deputy2\_Timer · 536 | e.timer == "Sugar\_Rush" | [L542 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L542) Deputy, Mackal, sugar, goes, rush • stop\_timer "Sugar\_Rush" • set\_timer "End2", 20000 |
| Deputy2\_Timer · 545 | e.timer == "End2" | [L551 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L551) Deputy, Mackal, stomach, feels, slows, down, sick • stop\_timer "End2" |
| Deputy1\_HP · 558 | e.hp\_event == 80 | [L559 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L559) General, Huffin, comrades, towards, sugary, throws, candy • set\_timer "Sugar\_Rush", 1000 • set\_next\_hp\_event 50 |
| Deputy1\_HP · 562 | e.hp\_event == 50 | [L563 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L563) General, Huffin, comrades, towards, sugary, throws, candy • set\_timer "Sugar\_Rush", 1000 • set\_next\_hp\_event 30 |
| Deputy1\_HP · 568 | e.hp\_event == 30 | [L569 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L569) General, Huffin, comrades, towards, sugary, throws, candy • set\_timer "Sugar\_Rush", 1000 |
| Deputy2\_HP · 577 | e.hp\_event == 80 | [L578 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L578) General, Huffin, comrades, towards, sugary, throws, candy • set\_timer "Sugar\_Rush", 1000 • set\_next\_hp\_event 50 |
| Deputy2\_HP · 583 | e.hp\_event == 50 | [L584 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L584) General, Huffin, comrades, towards, sugary, throws, candy • set\_timer "Sugar\_Rush", 1000 • set\_next\_hp\_event 30 |
| Deputy2\_HP · 589 | e.hp\_event == 30 | [L590 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L590) General, Huffin, comrades, towards, sugary, throws, candy • set\_timer "Sugar\_Rush", 1000 |
| Deputy1\_Death · 599 | el:IsMobSpawnedByNpcTypeID(33163) | signal Deputy? · 33161, 2 |
| Deputy2\_Death · 608 | el:IsMobSpawnedByNpcTypeID(33162) | signal Deputy? · 33161, 3 |
| Deputy1\_Signal · 616 | e.signal == 1 | MoveTo -2370.46, 780.32, -4.53, 404, true |
| Deputy1\_Signal · 619 | e.signal == 2 | [L620 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L620) themselves, deputies, attack, reveal · conflict • AddToHateList NPC.Target, 1 |
| Deputy1\_Signal · 628 | e.signal == 3 | AddToHateList NPC.Target, 1 |
| Deputy2\_Signal · 640 | e.signal == 1 | MoveTo -2400.91, 730.19, -4.53, 2.5, true |
| Deputy2\_Signal · 643 | e.signal == 2 | AddToHateList NPC.Target, 1 |
| Deputy2\_Signal · 651 | e.signal == 3 | AddToHateList NPC.Target, 1 |
| Crysta\_Spawn · - | — | signal Deputy? · 33161, 1 |
| Crysta\_Spawn · - | — | set\_timer "Talk", 21000 |
| Crysta\_Signal · 688 | e.signal == 1 | [L690 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L690) Comrades, channel, closely, gather, moment, wisely · request • set\_timer "Heal", 10000 • depop 33161 • spawn2 Deputy? · 33161, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Crysta\_Signal · 694 | e.signal == 2 | [L695 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L695) Crysta, pathetic, damage, says • signal Deputy? · 33161, 4 |
| Crysta\_Signal · 698 | e.signal == 3 | [L699 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L699) Quickly, weakening, comrades, return, theres, useful · request |
| Crysta\_Signal · 701 | e.signal == 4 | [L702 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L702) today • depop 33165 |
| Crysta\_Signal · 705 | e.signal == 5 | [L706 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L706) reduction, weakening, damage, keep |
| Crysta\_Signal · 708 | e.signal == 6 | spawn2 Crysta\_Tagglefoot · 33164, 0, 0, -2401.77, 786.17, -4.53, 252.00 • depop |
| Crysta\_Say · 719 | e.message:findi("hail") and not healed and not phase1 | CastSpell 6495, player.ID |
| Crysta\_Trade · 728 | ? #84090 | [L729 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L729) Yum, saying, search, thanks, candy, wait · gratitude |
| Crysta\_Trade · 730 | Bejeweled Ornate Dagger #26648 | [L732 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L732) outta, trick • [L733 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L733) General, stunning, dagger, pokes, pulls • signal Deputy? · 33161, 5 |
| Crysta\_Timer · 742 | e.timer == "Talk" | [L743 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L743) onlookers, standing, believe, anyone, behind · request • set\_timer "Next", 17000 • stop\_timer "Talk" |
| Crysta\_Timer · 746 | e.timer == "Next" | [L747 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L747) You're, people's, stealing, anyways, belong, rotten • set\_timer "Next1", 15000 • stop\_timer "Next" |
| Crysta\_Timer · 750 | e.timer == "Next1" | [L751 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L751) See source • stop\_timer "Next1" |
| Crysta\_Timer · 753 | e.timer == "Heal" | [L754 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Misty.lua#L754) control, battle, person, gain, heal · greeting • stop\_timer "Heal" |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.signal 33161 Deputy\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.timer 33161 Deputy\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.hp 33161 Deputy\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.combat 33161 Deputy\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.death\_complete 33161 Deputy\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.signal 33162 Deputy1\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.signal 33163 Deputy2\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.combat 33162 Deputy1\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.combat 33163 Deputy2\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.timer 33162 Deputy1\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.timer 33163 Deputy2\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.death\_complete 33162 Deputy1\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.death\_complete 33163 Deputy2\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.hp 33162 Deputy1\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.hp 33163 Deputy2\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.spawn 33161 Deputy\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.spawn 33162 Deputy1\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.spawn 33163 Deputy1\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.spawn 33165 Crysta\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.signal 33165 Crysta\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.trade 33165 Crysta\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.timer 33165 Crysta\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Misty' Event.say 33165 Crysta\_Say |

## I01523

**mmcc** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua)

NPC candidates 243622, 243682, 243683, 243678, 243000, 243642, 243648, 243650, 243657, 243674, 243636, 243677, 243672

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Guardian\_Death · - | — | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L15) soul-bound, transforms, violently, guardian, lifeless |
| Guardian\_Death · - | — | SetHP valdoon\_hp |
| Guardian\_Death · 21 | guardians == 3 | [L22 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L22) dungeon's, cloaking, treasure, weakened, victory |
| Fake\_Combat · 32 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| Fake\_Combat · 34 | otherwise | stop\_timer "OOBcheck" |
| Fake\_Death · - | — | [L48 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L48) Valdoon, Kel, Novar's, You'll, Trueborn, kel'novar's, careless, crossing, gargoyle, believe · question |
| Fake\_Death · - | — | spawn2 Guardian\_of\_Kel\`Novar · 243636, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Real\_Death · - | — | stop\_timer 'valdoon' |
| Real\_Death · - | — | [L60 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L60) surrounding, dungeon's, shattered, treasure, victory |
| Real\_Death · - | — | spawn2 Guardian\`s\_Stone\_Chest · 243680, 0, 0, 1129, 560, 10.13, 372 |
| Real\_Death · - | — | spawn2 Guardian\`s\_Granite\_Chest · 243681, 0, 0, 1129, 477, 10.13, 372 |
| Real\_Death · 63 | extra\_loot | spawn2 Valdoon\`s\_gilded\_coffin · 243679, 0, 0, 1241, 510, -3.90, 380 |
| Lookout\_Combat · 75 | e.joined | stop\_timer "depop" |
| Lookout\_Combat · 77 | otherwise | set\_timer "depop", 120 \* 1000 |
| Lookout\_Spawn · - | — | set\_timer "depop", 120 \* 1000 |
| Lookout\_Timer · - | — | depop |
| Real\_Combat · 91 | e.joined | set\_timer "mez", math.random(90,120) \* 1000 • set\_timer "OOBcheck", 6 \* 1000 • set\_timer "choose", 5 \* 1000 |
| Real\_Combat · 95 | otherwise | stop\_timer "mez" • stop\_timer "OOBcheck" • stop\_timer "choose" |
| Real\_Timer · 107 | e.timer == "mez" | [L108 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L108) alluvium, soldiers, essence, summons, battle • CastedSpellFinished 4134, NPC.HateTop |
| Real\_Timer · 110>112 | e.timer == "choose" → rand \> 90 | [L114 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L114) terrifying, throughout, unleashes, maniacal, strength • stop\_timer "powerdown" • set\_timer "powerdown", 30 \* 1000 |
| Real\_Timer · 110>118 | e.timer == "choose" → (rand \> 80) and (rand \<= 90) | [L119 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L119) creation, soldiers, rumbles, battle, ground |
| Real\_Timer · 110>118>122 | e.timer == "choose" → (rand \> 80) and (rand \<= 90) → rand == 3 | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 |
| Real\_Timer · 110>118>126 | e.timer == "choose" → (rand \> 80) and (rand \<= 90) → rand == 4 | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 |
| Real\_Timer · 110>118>131 | e.timer == "choose" → (rand \> 80) and (rand \<= 90) → rand == 5 | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 eq.ChooseRandom(243678,243000), 0, 0, 810, 396, 10, 10 |
| Real\_Timer · 110>138 | e.timer == "choose" → (rand \<= 80) and (rand \>= 60) | [L139 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L139) replenishes, comrades, siphons, energy, life • CastedSpellFinished 4199, NPC.HateTop |
| Real\_Timer · 110>141 | e.timer == "choose" → (rand \< 60) and (rand \>= 40) | [L142 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L142) forfeit, blood · conflict • CastedSpellFinished 4133, NPC.HateTop |
| Real\_Timer · 145 | e.timer == "powerdown" | stop\_timer "powerdown" |
| Agent\_Hp · 153 | e.hp\_event == 25 | [L154 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L154) Trueborn, violently, begins, second, agent, grows • set\_timer "split", 6 \* 1000 |
| Agent\_Combat · 160 | e.joined | set\_next\_hp\_event 25 |
| Agent\_Timer · 166 | e.timer == "split" | [L167 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L167) Trueborn, screams, agent, night, torn • stop\_timer "split" • spawn2 a\_Trueborn\_night\_agent · 243622, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Trueborn\_night\_agent · 243622, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| Text1\_Combat · 176 | e.joined | [L177 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L177) information, footsteps, activity, intruder, alarmed · conflict • depop\_with\_timer |
| Text2\_Combat · 183 | e.joined | [L184 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mmcc.lua#L184) Something, Whatever, anticipation, slaughter, menacing, lingers, scrapes • depop\_with\_timer |
| Victim\_Death · 191 | rand == 1 | CastSpell 4173, NPC.ID |
| Victim\_Death · 194 | rand == 2 | spawn2 a\_scavenger · 243684, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_scavenger · 243684, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_scavenger · 243684, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Victim\_Death · 199 | rand == 3 | CastSpell 4174, NPC.ID |
| Victim\_Death · 202 | rand == 4 | CastSpell 4175, NPC.ID |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.timer 243622 Agent\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.combat 243622 Agent\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.hp 243622 Agent\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.combat 243682 Text1\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.combat 243683 Text2\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.combat 243678 Lookout\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.spawn 243678 Lookout\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.timer 243678 Lookout\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.combat 243000 Lookout\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.spawn 243000 Lookout\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.timer 243000 Lookout\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death 243642 Victim\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death 243648 Victim\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death 243650 Victim\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death 243657 Victim\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death 243674 Victim\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death\_complete 243636 Guardian\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death\_complete 243677 Fake\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.spawn 243677 Fake\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.timer 243677 Fake\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.combat 243677 Fake\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.death\_complete 243672 Real\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.spawn 243672 Real\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.timer 243672 Real\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mmcc' Event.combat 243672 Real\_Combat |

## I01524

**motg** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/motg.lua)

NPC candidates 128145, 128000, 128001, 128002, 128003, 128004, 128005, 128006, 128007, 128063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MOTG\_Combat · 7 | e.joined | set\_timer "adds", 3 \* 1000 |
| MOTG\_Combat · 9 | otherwise | stop\_timer "adds" • stop\_timer "adds2" • stop\_timer "adds3" • stop\_timer "adds4" |
| MOTG\_Timer · 18 | e.timer=="adds" | stop\_timer "adds" • signal #a\_foreboding\_sentry1 · 128005, 1 • signal #a\_foreboding\_sentry2 · 128007, 1 • set\_timer "adds2", 50 \* 1000 |
| MOTG\_Timer · 23 | e.timer=="adds2" | stop\_timer "adds2" • signal #a\_foreboding\_sentry3 · 128006, 1 • signal #a\_foreboding\_sentry4 · 128003, 1 • set\_timer "adds3", 50 \* 1000 |
| MOTG\_Timer · 28 | e.timer=="adds3" | stop\_timer "adds3" • signal #a\_foreboding\_sentry5 · 128001, 1 • signal #a\_foreboding\_sentry6 · 128004, 1 • set\_timer "adds4", 50 \* 1000 |
| MOTG\_Timer · 33 | e.timer=="adds4" | stop\_timer "adds4" • signal #a\_foreboding\_sentry7 · 128000, 1 • signal #a\_foreboding\_sentry8 · 128002, 1 |
| Sentry\_Signal · - | — | spawn2 #a\_foreboding\_sentry · 128063, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Sentry\_Signal · - | — | spawn2 #a\_foreboding\_sentry · 128063, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Sentry\_Signal · - | — | depop\_with\_timer |
| Sentry\_Combat · 47 | e.joined | stop\_timer "aggro" |
| Sentry\_Combat · 49 | otherwise | set\_timer "aggro", 5 \* 1000 |
| Sentry\_Spawn · - | — | set\_timer "aggro", 5 \* 1000 |
| Sentry\_Timer · 59>64 | e.timer=="aggro" → get\_client.valid and not get\_client.Feigned | AddToHateList get\_client, 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.combat 128145 MOTG\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.timer 128145 MOTG\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128000 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128001 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128002 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128003 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128004 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128005 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128006 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.signal 128007 Sentry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.spawn 128063 Sentry\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.combat 128063 Sentry\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'motg' Event.timer 128063 Sentry\_Timer |

## I01525

**mpg adaptation** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua)

NPC candidates 308010, 308003, 308002

**Inputs** · hail / begin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| setup · - | — | [L89 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L89) Construct, Brutality |
| setup · - | — | [L114 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L114) Construct, Fire |
| setup · - | — | [L138 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L138) Construct, Ice |
| setup · - | — | [L162 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L162) Construct, Pain |
| setup · - | — | [L188 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L188) Construct, Power |
| ShapeShift · 223>225 | last\_mob ~= nil → last\_mob\[6\] ~= nil | depop\_all tonumber(v) |
| ShapeShift · 244 | mob\[1\] == last\_mob\[1\] | ShapeShift ShapeShift e |
| ShapeShift · - | — | CastSpell 3230, NPC.ID |
| ShapeShift · 258 | mob\[6\] ~= nil | spawn2 v, 0, 0, NPC.X + (x\*5), NPC.Y + (x\*5) + 10, NPC.Z, NPC.Heading |
| ShapeShift · 309 | mob\[11\] ~= nil | CastSpells CastSpells |
| ShapeShift · 315 | mob\[12\] ~= nil | CastBuffs CastBuffs |
| CastBuffs · 323 | cast\_buffs ~= nil | CastedSpellFinished v, self |
| CastSpells · 332 | cast\_spells ~= nil | CastedSpellFinished v, self.Target |
| Boss\_Spawn · - | — | setup setup |
| Lick\_Spawn · - | — | CastSpell 5705, NPC.ID |
| Mote\_Spawn · - | — | CastSpell 5704, NPC.ID |
| Boss\_Say · 355 | e.message:findi("hail") and not event\_started | [L356 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L356) \[begin\] · Mastery, Adaptation, unpredictable, demonstrate, opponent, ability, adapt · question |
| Boss\_Say · 357 | e.message:findi("begin") and not event\_started | [L373 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L373) commence, battle • spawn2 #death\_touch · 308012, 0, 0, 0, 0, 0, 0 • set\_timer 'shapeshift', math.random(90, 120) \* 1000 • set\_timer 'castspells', 35 \* 1000 • ShapeShift ShapeShift e |
| Boss\_Timer · 378 | e.timer == "shapeshift" | [L379 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_adaptation.lua#L379) monstrosity, twisting, shifts, form • stop\_timer 'shapeshift' • ShapeShift ShapeShift e |
| Boss\_Timer · 378>382 | e.timer == "shapeshift" → NPC.HPRatio \>= 80 | set\_timer 'shapeshift', math.random(90, 120) \* 1000 |
| Boss\_Timer · 378>384 | e.timer == "shapeshift" → NPC.HPRatio \>= 50 and NPC.HPRatio \< 80 | set\_timer 'shapeshift', math.random(60, 90) \* 1000 |
| Boss\_Timer · 378>386 | e.timer == "shapeshift" → NPC.HPRatio \>= 30 and NPC.HPRatio \< 50 | set\_timer 'shapeshift', math.random(30, 60) \* 1000 |
| Boss\_Timer · 378>388 | e.timer == "shapeshift" → NPC.HPRatio \< 30 | set\_timer 'shapeshift', math.random(15, 30) \* 1000 |
| Boss\_Timer · 391 | e.timer == "castspells" | CastSpells CastSpells |
| Boss\_Death · - | — | depop\_all 308012 |
| Boss\_Death · - | — | spawn2 Shell\_of\_the\_Master\_ · 308015, 0, 0, -212, 270, 66, NPC.Heading |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_adaptation' Event.say 308010 Boss\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_adaptation' Event.spawn 308010 Boss\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_adaptation' Event.spawn 308003 Lick\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_adaptation' Event.spawn 308002 Mote\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_adaptation' Event.timer 308010 Boss\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_adaptation' Event.death\_complete 308010 Boss\_Death |

## I01526

**mpg corruption** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_corruption.lua)

NPC candidates 309006

**Inputs** · hail / expecting a fight / move\_to\_y

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box 394, 153.5, -323.84, -67.52 |
| Huhn\_Say · 115 | e.message:findi("hail") and not event\_started | [L116 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_corruption.lua#L116) \[expecting a fight\] · Moments, Huhn, Abram, Corrupted, resurrecting, huhn-abram, regrouping, currently, expecting · greeting, standing, question · variable |
| Huhn\_Say · 117 | e.message:findi("expecting a fight") and not event\_started | [L124 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_corruption.lua#L124) corruption, wouldn't, known, trial, easy · request • Spawn\_Wave Spawn\_Wave this\_wave • spawn\_condition this\_zone, instance\_id, 2, 1 |
| Spawn\_Mob · - | — | spawn2 my\_mob, path, 0, x, y, z, h |
| Spawn\_Wave · 151 | wave\_number == 1 | Spawn\_Mob Spawn\_Mob list\_warrior, grid, x1, y1, z, h • Spawn\_Mob Spawn\_Mob list\_cleric, grid, x1+5, y1, z, h • Spawn\_Mob Spawn\_Mob list\_rogue, grid, x1-5, y1, z, h • Spawn\_Mob Spawn\_Mob list\_monk, grid, x1+10, y1, z, h • Spawn\_Mob Spawn\_Mob list\_enchanter, grid, x1-10, y1, z, h • Spawn\_Mob Spawn\_Mob list\_wizard, grid, x1+15, y1, z, h |
| Spawn\_Wave · 164 | wave\_number == 2 | Spawn\_Mob Spawn\_Mob list\_warrior, grid, x1, y1, z, h • Spawn\_Mob Spawn\_Mob list\_warrior, grid, x1, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_cleric, grid, x1+5, y1, z, h • Spawn\_Mob Spawn\_Mob list\_cleric, grid, x1+5, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_rogue, grid, x1-5, y1, z, h • Spawn\_Mob Spawn\_Mob list\_rogue, grid, x1-5, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_monk, grid, x1+10, y1, z, h • Spawn\_Mob Spawn\_Mob list\_monk2, grid, x1+10, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_enchanter, grid, x1-10, y1, z, h • Spawn\_Mob Spawn\_Mob list\_wizard, grid, x1+15, y1, z, h • Spawn\_Mob Spawn\_Mob list\_magician, grid, x1-10, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_necromancer, grid, x1+15, y1-10, z, h |
| Spawn\_Wave · 185 | wave\_number == 3 | Spawn\_Mob Spawn\_Mob list\_warrior, grid, x1, y1, z, h • Spawn\_Mob Spawn\_Mob list\_warrior, grid, x1, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_warrior, grid, x1, y1-15, z, h • Spawn\_Mob Spawn\_Mob list\_cleric, grid, x1+5, y1, z, h • Spawn\_Mob Spawn\_Mob list\_cleric, grid, x1+5, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_cleric, grid, x1+5, y1-15, z, h • Spawn\_Mob Spawn\_Mob list\_rogue, grid, x1-5, y1, z, h • Spawn\_Mob Spawn\_Mob list\_rogue, grid, x1-5, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_monk, grid, x1-5, y1-15, z, h • Spawn\_Mob Spawn\_Mob list\_monk2, grid, x1+10, y1, z, h • Spawn\_Mob Spawn\_Mob list\_enchanter, grid, x1+10, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_enchanter, grid, x1+10, y1-15, z, h • Spawn\_Mob Spawn\_Mob list\_wizard, grid, x1-10, y1, z, h • Spawn\_Mob Spawn\_Mob list\_wizard, grid, x1-10, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_magician, grid, x1-10, y1-15, z, h • Spawn\_Mob Spawn\_Mob list\_magician, grid, x1+15, y1, z, h • Spawn\_Mob Spawn\_Mob list\_necromancer, grid, x1+15, y1-10, z, h • Spawn\_Mob Spawn\_Mob list\_necromancer, grid, x1+15, y1-15, z, h |
| Huhn\_Signal · 218 | this\_wave == 1 and mobs\_slain == 6 | Spawn\_Wave Spawn\_Wave this\_wave |
| Huhn\_Signal · 222 | this\_wave == 2 and mobs\_slain == 12 | Spawn\_Wave Spawn\_Wave this\_wave |
| Huhn\_Signal · 226 | this\_wave == 3 and mobs\_slain == 18 | spawn\_condition this\_zone, instance\_id, 2, 0 • spawn2 Shell\_of\_the\_Corrupted · 309034, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| Mob\_Deathcomplete · - | — | signal Huhn-Abram\`s\_corpse · 309006, 1 |
| Mob\_Spawn · 256 | NPC.Class == Class.WARRIOR | set\_next\_hp\_event 85 |
| Mob\_Spawn · 258 | NPC.Class == Class.MONK | set\_timer "monk\_bullshit", 6 \* 1000 |
| Mob\_Spawn · 264 | NPC.Class == Class.ROGUE | set\_timer "backstab", 6 \* 1000 |
| Mob\_Spawn · 266 | NPC.Class == Class.WIZARD | set\_timer "fear", 6 \* 1000 |
| Mob\_Hp · 272 | NPC.Class == Class.WARRIOR and e.hp\_event == 85 | set\_timer "defensive", 8 \* 60 \* 1000 |
| Mob\_Timer · - | — | stop\_timer e.timer |
| Mob\_Timer · 280>281 | NPC.Class == Class.WARRIOR and e.timer == "defensive" → NPC.HPRatio \<= 85 | set\_timer "defensive", 8 \* 60 \* 1000 |
| Mob\_Timer · 280>284 | NPC.Class == Class.WARRIOR and e.timer == "defensive" → otherwise | set\_next\_hp\_event 85 |
| Mob\_Timer · 287>290>291 | NPC.Class == Class.MONK and e.timer == "monk\_bullshit" → NPC.HPRatio \<= 60 → monk\_mend\[npc\_id\]\[1\] | [L294 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_corruption.lua#L294) wounds, mends • SetHP NPC.HP + 39000 • set\_timer "reset\_mend", 60 \* 1000 |
| Mob\_Timer · 287>299>300 | NPC.Class == Class.MONK and e.timer == "monk\_bullshit" → NPC.HPRatio \<= 35 → monk\_fd\[npc\_id\]\[1\] | [L305 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_corruption.lua#L305) fallen, ground • make\_attackable make\_attackable NPC, false • SetAppearance 3 • set\_timer "lets\_boogie", 20 \* 1000 • set\_timer "reset\_fd", 90 \* 1000 |
| Mob\_Timer · 287 | NPC.Class == Class.MONK and e.timer == "monk\_bullshit" | set\_timer "monk\_bullshit", 5 \* 1000 |
| Mob\_Timer · 316 | NPC.Class == Class.MONK and e.timer == "lets\_boogie" | make\_attackable make\_attackable NPC, true • set\_timer "hip\_hop\_flop", 70 \* 1000 |
| Mob\_Timer · 321>322>325 | NPC.Class == Class.ROGUE and e.timer == "backstab" → math.random(1,100) \>= 75 → random\_hate.valid and random\_hate:IsClient() and not random\_hate.GM | [L326 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_corruption.lua#L326) reappears, vanishes, quickly, behind, prey · variable |
| Mob\_Timer · 321 | NPC.Class == Class.ROGUE and e.timer == "backstab" | set\_timer "backstab", 6 \* 1000 |
| Mob\_Timer · 332>336 | NPC.Class == Class.WIZARD and e.timer == "fear" → fear\_ticks\_left \> 0 | SetEntityVariable "FearTicks", tostring(fear\_ticks\_left - 1) • set\_timer "fear", 6 \* 1000 |
| Mob\_Timer · 332>339>340 | NPC.Class == Class.WIZARD and e.timer == "fear" → otherwise → not wiz\_attackable | make\_attackable make\_attackable NPC, true |
| Mob\_Timer · 332>339 | NPC.Class == Class.WIZARD and e.timer == "fear" → otherwise | check\_social\_interaction check\_social\_interaction e |
| Mob\_Timer · 332>348 | NPC.Class == Class.WIZARD and e.timer == "fear" → fear\_check | fear fear e, 2, true |
| Mob\_Timer · 332 | NPC.Class == Class.WIZARD and e.timer == "fear" | set\_timer "fear", 6 \* 1000 |
| event\_encounter\_load · - | — | spawn\_condition this\_zone, instance\_id, 2, 0 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.say 309006 Huhn\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.signal 309006 Huhn\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.hp v\[1\] Mob\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.timer v\[1\] Mob\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.timer v\[1\] Mob\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.timer v\[1\] Mob\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.timer v\[1\] Mob\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.timer v\[1\] Mob\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.timer v\[1\] Mob\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.spawn v\[1\] Mob\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death v\[1\] Mob\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_corruption' Event.death\_complete v\[1\] Mob\_Deathcomplete |
| fear · 473>475 | not eq.has\_timer("fear") → duration \> 0 | SetEntityVariable "FearTicks", tostring(duration) |
| fear · 473 | not eq.has\_timer("fear") | set\_timer "fear", 6 \* 1000 |
| fear · 510>512 | NPC:CheckLoSToLoc(move\_to\_x, move\_to\_y, move\_to\_z) → immune | make\_attackable make\_attackable NPC, false |
| fear · 510 | NPC:CheckLoSToLoc(move\_to\_x, move\_to\_y, move\_to\_z) | MoveTo move\_to\_x, move\_to\_y, move\_to\_z |
| fear · 516 | otherwise | fear fear e, duration, immune |

## I01527

**mpg destruction** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_destruction.lua)

NPC candidates 309061, 309067, 309064, 309062, 309066, 309063, 309065, 309068

**Inputs** · hail / begin / test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Destruction\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Destruction\_Say · 59 | e.message:findi("hail") and not event\_active | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_destruction.lua#L60) \[begin\] · Mastery, Destruction, demonstrate, annihilate, destroying, opponents, possible · question |
| Destruction\_Say · 61 | e.message:findi("begin") and not event\_active | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_destruction.lua#L68) commence, battle • [L70 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_destruction.lua#L70) remaining, complete, minutes, task · variable • spawn\_condition this\_zone, instance\_id, 1, 0 • spawn\_condition this\_zone, instance\_id, 1, 1 • set\_timer "minutes", 1 \* 60 \* 1000 |
| Destruction\_Say · 72 | e.message:findi("test") and player:Admin() \> 80 | signal Master\_of\_Destruction · 309061, 1 |
| Destruction\_Timer · 78>83 | e.timer == "minutes" → minutes\_remaining == 0 | [L87 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_destruction.lua#L87) unworthy, found · standing • spawn\_condition this\_zone, instance\_id, 1, 0 • depop |
| Destruction\_Timer · 78>95 | e.timer == "minutes" → otherwise | [L96 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_destruction.lua#L96) remaining, complete, minutes, task · variable |
| Destruction\_Death · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Destruction\_Death · - | — | spawn2 Shell\_of\_the\_Master · 309068, 0, 0, -212, 273, 71, 40 |
| Destruction\_Signal · 119 | e.signal == 1 | spawn\_condition this\_zone, instance\_id, 1, 0 • set\_timer 'destruction', 6 \* 1000 |
| Mini\_Death · 130 | mobs\_killed \>= mobs\_to\_kill | signal Master\_of\_Destruction · 309061, 1 |
| Chest\_Spawn · 138 | v:GetGlobal("cleric20\_mpg\_drop") == "1" | AddItem ? #56016 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.spawn 309061 Destruction\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.say 309061 Destruction\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.death\_complete 309061 Destruction\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.timer 309061 Destruction\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.signal 309061 Destruction\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.death\_complete 309067 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.death\_complete 309064 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.death\_complete 309062 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.death\_complete 309066 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.death\_complete 309063 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.death\_complete 309065 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_destruction' Event.spawn 309068 Chest\_Spawn |

## I01528

**mpg efficiency** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_efficiency.lua)

NPC candidates 307000, 307004, 307005

**Inputs** · hail / begin / end / test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Efficiency\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Efficiency\_Say · 66 | e.message:findi("hail") and not event\_active | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_efficiency.lua#L67) \[begin\] · Mastery, Efficiency, demonstrate, conditions, resources, battling, function · question |
| Efficiency\_Say · 68 | e.message:findi("begin") and not event\_active | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_efficiency.lua#L76) commence, battle • [L81 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_efficiency.lua#L81) remaining, complete, minutes, task · variable • set\_timer "minutes", 1 \* 60 \* 1000 • set\_timer "test\_of\_efficiency", 1500 • check\_debuff check\_debuff NPC • set\_timer "waves", 1000 |
| Efficiency\_Say · 83 | e.message:findi('end') and player:Admin() \> 80 | [L86 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_efficiency.lua#L86) Resetting, conditions, spawn • spawn\_condition this\_zone, instance\_id, 1, 0 • spawn\_condition this\_zone, instance\_id, 2, 0 |
| Efficiency\_Say · 87 | e.message:findi("test") and player:Admin() \> 80 | signal Master\_of\_Efficiency · 307000, 1 |
| Efficiency\_Timer · 93 | e.timer == "test\_of\_efficiency" | check\_debuff check\_debuff NPC |
| Efficiency\_Timer · 95 | e.timer == "waves" | stop\_timer 'waves' • set\_timer 'waves', minutes\_per\_wave \* 60 \* 1000 |
| Efficiency\_Timer · 95>103 | e.timer == "waves" → not el:IsMobSpawnedByNpcTypeID(307001) and not el:IsMobSpawnedByNpcTypeID(307002) and not el:IsMobSpawnedByNpcTypeID(307003) | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Efficiency\_Timer · 95>103>106 | e.timer == "waves" → not el:IsMobSpawnedByNpcTypeID(307001) and not el:IsMobSpawnedByNpcTypeID(307002) and not el:IsMobSpawnedByNpcTypeID(307003) → this\_wave \< 4 | spawn\_condition this\_zone, instance\_id, 1, 1 |
| Efficiency\_Timer · 95>103>108 | e.timer == "waves" → not el:IsMobSpawnedByNpcTypeID(307001) and not el:IsMobSpawnedByNpcTypeID(307002) and not el:IsMobSpawnedByNpcTypeID(307003) → otherwise | spawn\_condition this\_zone, instance\_id, 2, 1 • stop\_timer 'waves' |
| Efficiency\_Timer · 115>120 | e.timer == "minutes" → minutes\_remaining == 0 | [L123 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_efficiency.lua#L123) unworthy, found · standing • spawn\_condition this\_zone, instance\_id, 1, 0 • depop |
| Efficiency\_Timer · 115>131 | e.timer == "minutes" → otherwise | [L132 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_efficiency.lua#L132) remaining, complete, minutes, task · variable |
| Efficiency\_Signal · 138 | e.signal == 1 | spawn\_condition this\_zone, instance\_id, 1, 0 • spawn\_condition this\_zone, instance\_id, 2, 0 • spawn2 Shell\_of\_the\_Master · 307005, 0, 0, -212, 273, 71, 40 • depop |
| Enforcer\_Death · - | — | signal Master\_of\_Efficiency · 307000, 1 |
| Chest\_Spawn · 162 | v:GetGlobal("cleric20\_mpg\_drop") == "1" | AddItem ? #56016 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_efficiency' Event.spawn 307000 Efficiency\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_efficiency' Event.say 307000 Efficiency\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_efficiency' Event.timer 307000 Efficiency\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_efficiency' Event.signal 307000 Efficiency\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_efficiency' Event.death\_complete 307004 Enforcer\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_efficiency' Event.spawn 307005 Chest\_Spawn |

## I01529

**mpg endurance** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_endurance.lua)

NPC candidates 305007, 305008

**Inputs** · hail / begin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| start\_timers · - | — | set\_timer "win", 20 \* 60 \* 1000 |
| start\_timers · - | — | set\_timer "hp", 12 \* 1000 |
| start\_timers · - | — | set\_timer "minute", 60 \* 1000 |
| Start\_Event · - | — | spawn\_condition this\_zone, instance\_id, 2, 1 |
| Start\_Event · - | — | spawn2 #death\_touch · 305006, 0, 0, 0, 0, 0, 0 |
| Start\_Event · - | — | start\_timers start\_timers |
| Boss\_Say · 87 | e.message:findi("hail") and not event\_started | [L88 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_endurance.lua#L88) \[begin\] · Mastery, Endurance, necessary, onslaught, endless, enemies, survive · question |
| Boss\_Say · 89 | e.message:findi("begin") and not event\_started | [L95 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_endurance.lua#L95) commence, battle • Start\_Event Start\_Event e • Spawn\_Adds Spawn\_Adds |
| Boss\_Signal · 104>105 | e.signal == 10 → not eq.has\_timer("add1") | set\_timer "add1", math.random(2,30) \* 1000 |
| Boss\_Signal · 104>107 | e.signal == 10 → not eq.has\_timer("add2") | set\_timer "add2", math.random(2,30) \* 1000 |
| Boss\_Signal · 104>109 | e.signal == 10 → not eq.has\_timer("add3") | set\_timer "add3", math.random(2,30) \* 1000 |
| Boss\_Signal · 104>111 | e.signal == 10 → not eq.has\_timer("add4") | set\_timer "add4", math.random(2,30) \* 1000 |
| Boss\_Signal · 104>113 | e.signal == 10 → not eq.has\_timer("add5") | set\_timer "add5", math.random(2,30) \* 1000 |
| Boss\_Signal · 104>115 | e.signal == 10 → not eq.has\_timer("add6") | set\_timer "add6", math.random(2,30) \* 1000 |
| Boss\_Signal · 104>117 | e.signal == 10 → not eq.has\_timer("add7") | set\_timer "add7", math.random(2,30) \* 1000 |
| Spawn\_Adds · 153 | wave == 1 | spawn2 mobs\[math.random(1,#mobs)\], 0, 0, -161, 386, 58, 292 • spawn2 mobs\[math.random(1,#mobs)\], 0, 0, -157, 158, 58, 478 • spawn2 mobs\[math.random(1,#mobs)\], 0, 0, -317, 319, 58, 164 |
| Spawn\_Adds · 157 | wave == 2 | spawn2 mobs\[math.random(1,#mobs)\], 0, 0, -318, 226, 58, 100 • spawn2 mobs\[math.random(1,#mobs)\], 0, 0, -251, 161, 58, 32 |
| Spawn\_Adds · 160 | wave == 3 | spawn2 mobs\[math.random(1,#mobs)\], 0, 0, -254, 389, 58, 230 |
| Spawn\_Adds · 162 | wave == 4 | spawn2 mobs\[math.random(1,#mobs)\], 0, 0, -204, 274, 66, 144 |
| Boss\_Timer · 168 | e.timer == "win" | Event\_Win Event\_Win e |
| Boss\_Timer · 174 | e.timer == "hp" and NPC.NPCTypeID == 305007 | SetHP new\_hp • SetHP new\_hp |
| Boss\_Timer · 174>183 | e.timer == "hp" and NPC.NPCTypeID == 305007 → tonumber(boss\_hp) == 65 | Spawn\_Adds Spawn\_Adds |
| Boss\_Timer · 174>185 | e.timer == "hp" and NPC.NPCTypeID == 305007 → tonumber(boss\_hp) == 40 | Spawn\_Adds Spawn\_Adds |
| Boss\_Timer · 174>187 | e.timer == "hp" and NPC.NPCTypeID == 305007 → tonumber(boss\_hp) == 30 | Spawn\_Adds Spawn\_Adds |
| Boss\_Timer · 174>189 | e.timer == "hp" and NPC.NPCTypeID == 305007 → tonumber(boss\_hp) \< 1 | Event\_Win Event\_Win e |
| Boss\_Timer · 193 | e.timer == "add1" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Boss\_Timer · 196 | e.timer == "add2" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Boss\_Timer · 199 | e.timer == "add3" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Boss\_Timer · 202 | e.timer == "add4" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Boss\_Timer · 205 | e.timer == "add5" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Boss\_Timer · 208 | e.timer == "add6" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Boss\_Timer · 211 | e.timer == "add7" | stop\_timer e.timer • spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Boss\_Combat · 225 | event\_started and e.joined | start\_timers start\_timers • set\_timer "OOBcheck", 6 \* 1000 |
| Add\_Spawn · - | — | set\_timer "repop", 3 \* 60 \* 1000 |
| Add\_Timer · - | — | spawn2 mobs\[math.random(1,#mobs)\], unpack(spawn\_loc\[math.random(1,#spawn\_loc)\]) |
| Add\_Timer · - | — | depop |
| Add\_Death · 242 | el:IsMobSpawnedByNpcTypeID(305007) or el:IsMobSpawnedByNpcTypeID(305008) | signal Ansdaicher\_the\_Ancient · 305007, 10 |
| Event\_Win · - | — | depop\_all 305007 |
| Event\_Win · - | — | depop\_all 305008 |
| Event\_Win · - | — | depop\_all 305009 |
| Event\_Win · - | — | depop\_all 305010 |
| Event\_Win · - | — | depop\_all 305011 |
| Event\_Win · - | — | depop\_all 305012 |
| Event\_Win · - | — | depop\_all 305013 |
| Event\_Win · - | — | spawn\_condition this\_zone, instance\_id, 2, 0 |
| Event\_Win · - | — | depop\_all 305006 |
| Event\_Win · - | — | unique\_spawn Shell\_of\_the\_Ancients · 305014, 0, 0, -204, 274, 66, 144 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.say 305007 Boss\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.say 305008 Boss\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.spawn 305007 Boss\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.spawn 305008 Boss\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.timer 305007 Boss\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.timer 305008 Boss\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.signal 305007 Boss\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.signal 305008 Boss\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.combat 305007 Boss\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.combat 305008 Boss\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.spawn mobs\[i\] Add\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.death\_complete mobs\[i\] Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_endurance' Event.timer mobs\[i\] Add\_Timer |

## I01530

**mpg fear** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_fear.lua)

NPC candidates 304006, 304007, 304008, 304009, 304005, 304010, 304011, 304012, 304004, 304013

**Inputs** · hail / begin / test\_flag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Fear\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 1, 1 |
| Fear\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 2, 0 |
| Fear\_Say · 56 | e.message:findi("hail") and not event\_active | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_fear.lua#L57) \[begin\] · Mastery, Fear, demonstrate, yourself, ability, enemies, inflict · question |
| Fear\_Say · 58 | e.message:findi("begin") and not event\_active | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_fear.lua#L65) commence, battle • [L67 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_fear.lua#L67) remaining, complete, minutes, task · variable • spawn\_condition this\_zone, instance\_id, 2, 1 • set\_timer "minutes", 1 \* 60 \* 1000 |
| Fear\_Timer · 80>82 | e.timer == 'minutes' → minutes\_remaining == 0 | stop\_timer 'minutes' • spawn\_condition this\_zone, instance\_id, 1, 0 • spawn\_condition this\_zone, instance\_id, 2, 0 |
| Fear\_Timer · 80>82>87 | e.timer == 'minutes' → minutes\_remaining == 0 → mobs\_dead \>= mobs\_must\_die | spawn2 Shell\_of\_the\_Master · 304013, 0, 0, -212, 273, 71, 40 • depop |
| Fear\_Timer · 80>82>98 | e.timer == 'minutes' → minutes\_remaining == 0 → otherwise | [L99 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_fear.lua#L99) frightful, perhapse, unworthy, thought, found · standing • depop |
| Fear\_Timer · 80>107 | e.timer == 'minutes' → otherwise | [L108 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_fear.lua#L108) remaining, complete, minutes, task · variable |
| Fearless\_Died · - | — | signal Master\_of\_Fear · 304004, 1 |
| Fearable\_Tick · 119>120 | NPC:IsFeared() → (NPC.HP - hp) \> 0 | SetHP NPC.HP - hp |
| Fearable\_Tick · 119>122 | NPC:IsFeared() → otherwise | depop\_with\_timer |
| Chest\_Spawn · 131 | v:GetGlobal("cleric20\_mpg\_drop") == "1" | AddItem ? #56016 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.tick 304006 Fearable\_Tick |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.tick 304007 Fearable\_Tick |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.tick 304008 Fearable\_Tick |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.tick 304009 Fearable\_Tick |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.death\_complete 304005 Fearless\_Died |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.death\_complete 304010 Fearless\_Died |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.death\_complete 304011 Fearless\_Died |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.death\_complete 304012 Fearless\_Died |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.spawn 304004 Fear\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.say 304004 Fear\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.signal 304004 Fear\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.timer 304004 Fear\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_fear' Event.spawn 304013 Chest\_Spawn |

## I01531

**mpg foresight** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua)

NPC candidates 306019, 306011, 306012, 306021, 306022, 306023, 306013, 306014, 306015, 306016, 306017, 306018

**Inputs** · hail / begin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| setup · - | — | [L44 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L44) dramatically, begins, looks, north, heat · directions |
| setup · - | — | [L45 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L45) dramatically, begins, looks, south, heat · directions |
| setup · - | — | [L46 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L46) dramatically, begins, looks, east, heat · directions |
| setup · - | — | [L47 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L47) dramatically, begins, looks, heat, room · directions |
| setup · - | — | [L51 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L51) dramatically, begins, center, looks, heat |
| setup · - | — | [L52 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L52) Dragorn, Doing, devastating, interrupt, preparing, process, damage |
| setup · - | — | [L56 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L56) Kyv, position, corner, notice, taking, move • [L56 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L56) struck, arrow, stray |
| setup · - | — | [L57 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L57) Kyv, anticipating, movement, position, appears, leading • [L57 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L57) struck, arrow, stray |
| setup · - | — | [L58 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L58) Kyv, corner, notice, taking, duck, head • [L58 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L58) deadly, struck, arrow, head |
| setup · - | — | [L62 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L62) constrict, fingers, remove, rings, bite |
| setup · - | — | [L63 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L63) Weapon, dramatically, begins, remove, hand, heat |
| setup · - | — | [L67 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L67) Dragorn, close-range, devastating, preparing, notice, spell |
| setup · - | — | [L68 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L68) Dragorn, anti-magic, developing, aura |
| setup · - | — | [L69 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L69) Dragorn, sprouting, spikes, sharp |
| setup · - | — | [L70 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L70) Dragorn, Doing, preparations, devastating, interrupt, process, damage |
| Start\_Event · - | — | spawn2 #death\_touch · 306020, 0, 0, 0, 0, 0, 0 |
| Start\_Event · - | — | spawn2 Dragorn\_Acolyte · 306013, 0, 0, -161, 385, 60, 284 |
| Start\_Event · - | — | spawn2 Dragorn\_Adept · 306014, 0, 0, -256, 384, 60, 220 |
| Start\_Event · - | — | spawn2 Dragorn\_Annihilator · 306015, 0, 0, -315, 317, 60, 160 |
| Start\_Event · - | — | spawn2 Dragorn\_Flamecaster · 306016, 0, 0, -316, 223, 60, 96 |
| Start\_Event · - | — | spawn2 Dragorn\_Incinerator · 306017, 0, 0, -249, 164, 60, 30 |
| Start\_Event · - | — | spawn2 Dragorn\_Spellscribe · 306018, 0, 0, -158, 160, 60, 482 |
| Start\_Event · - | — | spawn2 a\_kyv\_sureshot · 306012, 0, 0, -194, 286, 66, 96 |
| Start\_Event · - | — | spawn2 a\_kyv\_sureshot · 306021, 0, 0, -227, 290, 66, 428 |
| Start\_Event · - | — | spawn2 a\_kyv\_sureshot · 306022, 0, 0, -223, 260, 66, 276 |
| Start\_Event · - | — | spawn2 a\_kyv\_sureshot · 306023, 0, 0, -188, 257, 66, 166 |
| Start\_Event · - | — | spawn2 a\_hazard · 306011, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| Start\_Event · - | — | set\_timer "emotes", 5 \* 1000 |
| Start\_Event · - | — | set\_timer "equipment", equipment\_timer \* 1000 |
| Boss\_Say · 106>107>108 | not event\_started → ValidatePlayersAreInZone(player) → e.message:findi("hail") | [L109 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L109) \[begin\] · Mastery, Foresight, Trial, unforgiving, hazards, quickly, deadly, begin · question |
| Boss\_Say · 106>107>110 | not event\_started → ValidatePlayersAreInZone(player) → e.message:findi("begin") | [L117 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L117) commence, battle • Start\_Event Start\_Event e |
| Boss\_Say · 106>120 | not event\_started → otherwise | [L121 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L121) adventure, appears, members, present, begin |
| ValidatePlayersAreInZone · 130 | not member.valid | [L131 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L131) members, group, raid · variable |
| Do\_Hazard · 140 | last\_hazard == num | Do\_Hazard Do\_Hazard |
| Do\_Hazard · 142 | otherwise | [L144 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L144) variable |
| Boss\_Timer · - | — | stop\_timer e.timer |
| Boss\_Timer · 153>155 | e.timer == "equipment" → client.valid | [L158 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L158) variable • set\_timer "equipment\_action", 3 \* 1000 |
| Boss\_Timer · 161>163 | e.timer == "equipment\_action" → client.valid | set\_timer "equipment", equipment\_timer \* 1000 |
| Boss\_Signal · 172>175 | e.signal == 1 → not el:IsMobSpawnedByNpcTypeID(306013) and not el:IsMobSpawnedByNpcTypeID(306014) and not el:IsMobSpawnedByNpcTypeID(306015) and not el:IsMobSpawnedByNpcTypeID(306016) and not el:IsMobSpawnedByNpcTypeID(306017) and not el:IsMobSpawnedByNpcTypeID(306018) | Event\_Win Event\_Win e |
| Boss\_Signal · 178>188 | e.signal == 9 → count \< 6 | Event\_Loss Event\_Loss e |
| Kyv\_Spawn · - | — | set\_timer 'kyv', kyv\_timer \* 1000 |
| Kyv\_Timer · 204 | e.timer == 'kyv' | stop\_timer e.timer |
| Kyv\_Timer · 204>208 | e.timer == 'kyv' → client.valid | [L211 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L211) variable • set\_timer 'kyv\_action', 3000 |
| Kyv\_Timer · 214 | e.timer == 'kyv\_action' | stop\_timer e.timer • set\_timer 'kyv', kyv\_timer \* 1000 + 4500 |
| Kyv\_Timer · 214>218>220 | e.timer == 'kyv\_action' → client.valid → not kyvs\[kyv\_targets\[i\]\[2\]\]\[2\](e, client, loc) | [L221 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L221) variable • CastSpell kyvs\[kyv\_targets\[i\]\[2\]\]\[3\], client.ID, 0, 4500 |
| Kyv\_Timer · 214>218>223 | e.timer == 'kyv\_action' → client.valid → otherwise | [L224 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L224) narrowly, misses, arrow |
| Kyv\_Timer · 214>218 | e.timer == 'kyv\_action' → client.valid | [L226 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L226) variable |
| Hazard\_Spawn · - | — | set\_timer 'hazard', hazard\_timer \* 1000 |
| Hazard\_Timer · - | — | stop\_timer e.timer |
| Hazard\_Timer · 271 | e.timer == "north" | ae\_check ae\_check e, -327, -89, 270, 398 |
| Hazard\_Timer · 273 | e.timer == "south" | ae\_check ae\_check e, -327, -89, 150, 270 |
| Hazard\_Timer · 275 | e.timer == "east" | ae\_check ae\_check e, -327, -206, 150, 398 |
| Hazard\_Timer · 277 | e.timer == "west" | ae\_check ae\_check e, -206, -89, 150, 398 |
| Hazard\_Timer · 279 | e.timer == "hazard" | Do\_Hazard Do\_Hazard |
| check\_rings · 285>286 | client.valid → client:GetItemIDAt(Slot.Finger1) ~= -1 | [L287 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L287) dexterity, disabling, breaking, fingers, manual • CastSpell 5695, client.ID |
| check\_rings · 285>289 | client.valid → otherwise | [L290 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L290) fingers, regain |
| check\_rings · 285>293 | client.valid → client:GetItemIDAt(Slot.Finger2) ~= -1 | [L294 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L294) dexterity, disabling, breaking, fingers, manual • CastSpell 5695, client.ID |
| check\_rings · 285>296 | client.valid → otherwise | [L297 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L297) fingers, regain |
| check\_weapon · 303>304 | client.valid → client:GetItemIDAt(Slot.Secondary) ~= -1 | [L305 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L305) incredibly, weaponry, becomes, searing, hands • CastSpell 2315, client.ID |
| check\_weapon · 303>307 | client.valid → otherwise | [L308 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L308) weaponry, cools, down |
| ae\_check · 317>320 | v.valid → x \< xmin or x \> xmax or y \< ymin or y \> ymax | [L321 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L321) explodes, chaotic, energy, room |
| ae\_check · 317>324 | v.valid → otherwise | [L325 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L325) explodes, chaotic, energy, room • [L326 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L326) unscathed, escape, blast |
| ae\_check · - | — | set\_timer 'hazard', hazard\_timer \* 1000 |
| north\_safe · - | — | set\_timer 'north', emote\_grace \* 1000 |
| center\_safe · - | — | [L338 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L338) Center, Safe |
| south\_safe · - | — | set\_timer "south", emote\_grace \* 1000 |
| east\_safe · - | — | set\_timer "east", emote\_grace \* 1000 |
| west\_safe · - | — | set\_timer "west", emote\_grace \* 1000 |
| Dragorn\_Spawn · - | — | set\_timer 'dragorn', dragorn\_timer \* 1000 |
| Dragorn\_Death · - | — | signal Master\_of\_Foresight · 306019, 1 |
| Dragorn\_Timer · 363>371>373 | e.timer == 'dragorn' → v.valid → NPC:CalculateDistance( x, y, z ) \< dist | [L374 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_foresight.lua#L374) variable |
| cast\_5693 · 393>395 | v.valid → mob:CalculateDistance( x, y, z ) \< dist | CastSpell spell, v.ID, 0, 8000 |
| self\_cast · - | — | CastSpell spell, mob.ID, 0, 8000 |
| Event\_Loss · - | — | depop\_with\_timer |
| Event\_Win · - | — | depop\_all 306011 |
| Event\_Win · - | — | depop\_all 306012 |
| Event\_Win · - | — | depop\_all 306021 |
| Event\_Win · - | — | depop\_all 306022 |
| Event\_Win · - | — | depop\_all 306023 |
| Event\_Win · - | — | depop\_all 306020 |
| Event\_Win · - | — | spawn2 Shell\_of\_the\_Master\_ · 306024, 0, 0, -204, 274, 66, 144 |
| Event\_Win · - | — | depop\_with\_timer |
| event\_encounter\_load · - | — | setup setup |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306019 Boss\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.say 306019 Boss\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.death\_complete 306019 Boss\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306019 Boss\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.signal 306019 Boss\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306011 Hazard\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306011 Hazard\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306012 Kyv\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306012 Kyv\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306021 Kyv\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306021 Kyv\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306022 Kyv\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306022 Kyv\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306023 Kyv\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306023 Kyv\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306013 Dragorn\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306014 Dragorn\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306015 Dragorn\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306016 Dragorn\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306017 Dragorn\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.spawn 306018 Dragorn\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306013 Dragorn\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306014 Dragorn\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306015 Dragorn\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306016 Dragorn\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306017 Dragorn\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.timer 306018 Dragorn\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.death\_complete 306013 Dragorn\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.death\_complete 306014 Dragorn\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.death\_complete 306015 Dragorn\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.death\_complete 306016 Dragorn\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.death\_complete 306017 Dragorn\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_foresight' Event.death\_complete 306018 Dragorn\_Death |

## I01532

**mpg hate** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_hate.lua)

NPC candidates 304017, 304019, 304023, 304024, 304025, 304026, 304027

**Inputs** · hail / begin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Hate\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 3, 0 |
| Hate\_Say · 41 | e.message:findi("hail") and not event\_active | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_hate.lua#L42) \[begin\] · Mastery, Hate, defensive, enemies, equpped, exhaust, members · question |
| Hate\_Say · 43 | e.message:findi("begin") and not event\_active | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_hate.lua#L49) commence, battle • spawn\_condition this\_zone, instance\_id, 3, 1 • signal Voracious\_Feran · 304019, 1 • signal Voracious\_Feran · 304023, 1 • signal Voracious\_Feran · 304024, 1 • signal Voracious\_Feran · 304025, 1 • signal Voracious\_Feran · 304026, 1 • signal Voracious\_Feran · 304027, 1 • set\_timer 'direpups', pup\_spawn\_seconds \* 1000 |
| Hate\_Timer · 66 | e.timer == 'direpups' | Spawn\_Direpup Spawn\_Direpup |
| Hate\_Death · - | — | spawn\_condition this\_zone, instance\_id, 3, 0 |
| Hate\_Death · - | — | spawn2 Shell\_of\_the\_Master\_ · 304020, 0, 0, -212, 270, 66, NPC.Heading |
| Hate\_Signal · 107>109 | e.signal == 1 → not el:IsMobSpawnedByNpcTypeID(304019) and not el:IsMobSpawnedByNpcTypeID(304023) and not el:IsMobSpawnedByNpcTypeID(304024) and not el:IsMobSpawnedByNpcTypeID(304025) and not el:IsMobSpawnedByNpcTypeID(304026) and not el:IsMobSpawnedByNpcTypeID(304027) | stop\_timer 'direpups' |
| Hate\_Combat · 124 | e.joined | set\_timer "Check\_Tank", hate\_check\_timer \* 1000 • set\_timer 'hatefight', hate\_scale\_seconds \* 1000 • spawn\_condition this\_zone, instance\_id, 3, 1 |
| Hate\_Combat · 134 | otherwise | stop\_timer 'hatefight' • spawn\_condition this\_zone, instance\_id, 3, 0 |
| Spawn\_Direpup · 167 | npc.HPRatio \>= 25 | SetHP npc.HP - 48000 |
| Spawn\_Direpup · - | — | spawn2 pup\_id, 0, 0, npc.X + 10, npc.Y + 10, npc.Z, npc.Heading |
| Feran\_Death · - | — | signal Master\_of\_Hate · 304017, 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.spawn 304017 Hate\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.say 304017 Hate\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.timer 304017 Hate\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.death\_complete 304017 Hate\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.signal 304017 Hate\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.combat 304017 Hate\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.death\_complete 304019 Feran\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.death\_complete 304023 Feran\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.death\_complete 304024 Feran\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.death\_complete 304025 Feran\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.death\_complete 304026 Feran\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.death\_complete 304027 Feran\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.spawn 304019 Feran\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.spawn 304023 Feran\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.spawn 304024 Feran\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.spawn 304025 Feran\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.spawn 304026 Feran\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.spawn 304027 Feran\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.signal 304019 Feran\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.signal 304023 Feran\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.signal 304024 Feran\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.signal 304025 Feran\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.signal 304026 Feran\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_hate' Event.signal 304027 Feran\_Signal |

## I01533

**mpg ingenuity** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua)

NPC candidates 308007, 308004

**Inputs** · hail / begin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Ingenuity\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Ingenuity\_Say · 52 | e.message:findi("hail") and not event\_active | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua#L53) \[begin\] · Mastery, Ingenuity, demonstrate, unbeatable, opponent, ability, defeat · hunt, question |
| Ingenuity\_Say · 54 | e.message:findi("begin") and not event\_active | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua#L63) commence, battle • [L68 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua#L68) remaining, complete, minutes, task · variable • spawn\_condition this\_zone, instance\_id, 1, 1 • set\_timer "minutes", 1 \* 60 \* 1000 • set\_timer "reflective", 45 \* 1000 • set\_timer "ds\_clear", 5 \* 1000 • set\_timer "pet\_clear", 3 \* 60 \* 1000 |
| Ingenuity\_Timer · 75>80 | e.timer == "minutes" → minutes\_remaining == 0 | [L84 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua#L84) unworthy, found · standing • spawn\_condition this\_zone, instance\_id, 1, 0 • depop |
| Ingenuity\_Timer · 75>92 | e.timer == "minutes" → otherwise | [L93 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua#L93) remaining, complete, minutes, task · variable |
| Ingenuity\_Timer · 95 | e.timer == "reflective" | [L97 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua#L97) Reflective, Sheen, begins, spell, cast • CastSpell 5822, NPC.ID |
| callback 112 · 110>113 | e.timer == "pet\_clear" → ent:IsPet() | [L115 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_ingenuity.lua#L115) mindless, servants, bested, i'll |
| Ingenuity\_Death · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Ingenuity\_Death · - | — | spawn2 Shell\_of\_the\_Master · 308004, 0, 0, -212, 273, 71, 40 |
| Chest\_Spawn · 139 | v:GetGlobal("cleric20\_mpg\_drop") == "1" | AddItem ? #56016 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_ingenuity' Event.spawn 308007 Ingenuity\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_ingenuity' Event.say 308007 Ingenuity\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_ingenuity' Event.death\_complete 308007 Ingenuity\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_ingenuity' Event.timer 308007 Ingenuity\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_ingenuity' Event.spawn 308004 Chest\_Spawn |

## I01534

**mpg specialization** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_specialization.lua)

NPC candidates 307007

**Inputs** · hail / begin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CastSpells · - | — | CastSpell spell\_list\[spell\_idx\], NPC.HateTop.ID |
| Boss\_Spawn · - | — | setup setup |
| Boss\_Say · 67 | e.message:findi("hail") and not event\_started | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_specialization.lua#L68) \[begin begin\] · Mastery, Specialization, demonstrate, necessary, secondary, skillset, ability · question · variable • [L68 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_specialization.lua#L68) begin |
| Boss\_Say · 69 | e.message:findi("begin") and not event\_started | [L75 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_specialization.lua#L75) commence, battle • spawn\_condition this\_zone, instance\_id, 5, 1 • spawn2 #death\_touch · 307006, 0, 0, 0, 0, 0, 0 • CastSpells CastSpells e • set\_timer "spell\_timer", spell\_timer \* 1000 • AddToHateList player, 1 |
| Boss\_Timer · 90 | e.timer == "spell\_timer" | CastSpells CastSpells e |
| Boss\_Death · - | — | spawn\_condition this\_zone, instance\_id, 5, 0 |
| Boss\_Death · - | — | depop\_all 307006 |
| Boss\_Death · - | — | spawn2 Shell\_of\_the\_Master\_ · 307008, 0, 0, -212, 270, 66, NPC.Heading |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_specialization' Event.say 307007 Boss\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_specialization' Event.spawn 307007 Boss\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_specialization' Event.timer 307007 Boss\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_specialization' Event.death\_complete 307007 Boss\_Death |

## I01535

**mpg subversion** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua)

NPC candidates 306001, 306000

**Inputs** · hail / begin / test\_flag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Subversion\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Subversion\_Say · 81 | e.message:findi("hail") and not event\_active | [L82 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L82) \[begin\] · Mastery, Subversion, demonstrate, unbeatable, opponent, ability, defeat · hunt, question |
| Subversion\_Say · 83 | e.message:findi("begin") and not event\_active | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L92) commence, battle • [L94 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L94) remaining, complete, minutes, task · variable • spawn\_condition this\_zone, instance\_id, 1, 1 • set\_timer "minutes", 1 \* 60 \* 1000 |
| Subversion\_Timer · 103>107 | e.timer == "minutes" → minutes\_remaining == 0 | [L110 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L110) unworthy, found · standing • spawn\_condition this\_zone, instance\_id, 1, 0 • depop\_all 306000 • depop |
| Subversion\_Timer · 103>119 | e.timer == "minutes" → otherwise | [L120 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L120) remaining, complete, minutes, task · variable |
| Subversion\_Death · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Subversion\_Death · - | — | spawn2 Shell\_of\_the\_Master · 306009, 0, 0, -212, 273, 71, 40 |
| Subversion\_Signal · 148>149 | e.signal \>=1 and e.signal \< 4 → e.signal == 1 | [L152 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L152) 10, 300, recovered, reaching, closer, copper, little · trade |
| Subversion\_Signal · 148>153 | e.signal \>=1 and e.signal \< 4 → e.signal == 2 | [L156 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L156) 20, 300, recovered, reaching, closer, little, silver · trade |
| Subversion\_Signal · 148>157 | e.signal \>=1 and e.signal \< 4 → e.signal == 3 | [L160 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L160) 30, 300, recovered, reaching, closer, little, worth · trade |
| Subversion\_Signal · 148 | e.signal \>=1 and e.signal \< 4 | [L162 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_subversion.lua#L162) acquired, seals, total, value · variable |
| Subversion\_Signal · 165 | points \>= 300 | spawn\_condition this\_zone, instance\_id, 1, 1 • signal a\_dragorn\_guardian · 306000, 1 |
| Chest\_Spawn · 180 | v:GetGlobal("cleric20\_mpg\_drop") == "1" | AddItem ? #56016 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_subversion' Event.spawn 306001 Subversion\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_subversion' Event.say 306001 Subversion\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_subversion' Event.death\_complete 306001 Subversion\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_subversion' Event.timer 306001 Subversion\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_subversion' Event.signal 306001 Subversion\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_subversion' Event.signal 306000 Guardian\_Signal |

## I01536

**mpg weaponry** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_weaponry.lua)

NPC candidates 305004, 305000, 305001, 305002, 305003, 305005

**Inputs** · hail / begin / test\_flag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Weaponry\_Spawn · - | — | spawn\_condition this\_zone, instance\_id, 1, 0 |
| Weaponry\_Say · 83 | e.message:findi("hail") and not event\_active | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_weaponry.lua#L84) \[begin\] · Mastery, Weaponry, demonstrate, unbeatable, opponent, ability, defeat · hunt, question |
| Weaponry\_Say · 85 | e.message:findi("begin") and not event\_active | [L91 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_weaponry.lua#L91) commence, battle • [L94 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_weaponry.lua#L94) remaining, complete, minutes, task · variable • spawn\_condition this\_zone, instance\_id, 1, 1 • set\_timer "minutes", 1 \* 60 \* 1000 • signal Master\_of\_Weaponry · 305004, 2, 1000 |
| Weaponry\_Timer · 103>108 | e.timer == "minutes" → minutes\_remaining == 0 | [L111 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_weaponry.lua#L111) unworthy, found · standing • spawn\_condition this\_zone, instance\_id, 1, 0 • depop |
| Weaponry\_Timer · 103>119 | e.timer == "minutes" → otherwise | [L120 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mpg_weaponry.lua#L120) remaining, complete, minutes, task · variable |
| Weaponry\_Signal · 126 | e.signal == 1 | spawn\_condition this\_zone, instance\_id, 1, 0 • spawn2 Shell\_of\_the\_Master · 305005, 0, 0, -212, 273, 71, 40 • depop |
| Weaponry\_Signal · 137>138 | e.signal == 2 → minis\_dead == 0 | signal active\_order\_list\[active\_order\]\[1\], 1 |
| Weaponry\_Signal · 137>140 | e.signal == 2 → minis\_dead == 1 | signal active\_order\_list\[active\_order\]\[2\], 1 |
| Weaponry\_Signal · 137>142 | e.signal == 2 → minis\_dead == 2 | signal active\_order\_list\[active\_order\]\[3\], 1 |
| Weaponry\_Signal · 137>144 | e.signal == 2 → minis\_dead == 3 | signal active\_order\_list\[active\_order\]\[4\], 1 |
| Weaponry\_Signal · 137>146 | e.signal == 2 → minis\_dead == 4 | signal Master\_of\_Weaponry · 305004, 1 |
| Mini\_Signal · 153 | e.signal == 1 | make\_attackable make\_attackable NPC, true |
| Bazu\_Spawn · - | — | make\_attackable make\_attackable NPC, false |
| Ascendant\_Spawn · - | — | make\_attackable make\_attackable NPC, false |
| Stoneguardian\_Spawn · - | — | make\_attackable make\_attackable NPC, false |
| Steelshock\_Spawn · - | — | make\_attackable make\_attackable NPC, false |
| Mini\_Death · - | — | signal Master\_of\_Weaponry · 305004, 2 |
| Chest\_Spawn · 222 | v:GetGlobal("cleric20\_mpg\_drop") == "1" | AddItem ? #56016 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.spawn 305004 Weaponry\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.say 305004 Weaponry\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.timer 305004 Weaponry\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.signal 305004 Weaponry\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.spawn 305000 Steelshock\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.spawn 305001 Ascendant\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.spawn 305002 Stoneguardian\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.spawn 305003 Bazu\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.signal 305000 Mini\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.signal 305001 Mini\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.signal 305002 Mini\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.signal 305003 Mini\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.death\_complete 305001 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.death\_complete 305002 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.death\_complete 305003 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.death\_complete 305000 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mpg\_weaponry' Event.spawn 305005 Chest\_Spawn |

## I01537

**mujaki** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/mujaki.lua)

NPC candidates 204039, 204080, 204081, 204079, 204077, 204078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Add\_Spawn · 40 | NPC.X \< -1851 and NPC.X \> -1852 | MoveTo -1596.72, -2608.13, 173.13, 0, true |
| Add\_Spawn · 42 | NPC.X==-1462.5 | MoveTo -1463.40, -2682.61, 173.13, 0, true |
| Add\_Spawn · 44 | NPC.X \< -1096 and NPC.X \> -1097 | MoveTo -1388.35, -2636.48, 173.13, 0, true |
| Add\_Spawn · - | — | set\_timer 'wparrive', 1 \* 1000 |
| Add\_Timer · 52>53 | e.timer=='wparrive' → DistanceToWaypoint(NPC) \<= 10 | spawn2 #a\_servant\_of\_Mujaki · 204079, 0, 0, -1475+40-math.random(1,80), -2555-20-math.random(1,40), 179.38, 256 • depop • stop\_timer 'wparrive' |
| Shade\_Spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| Shade\_Timer · 72 | e.timer=='depop' | depop • signal Mujaki\_the\_Devourer · 204039, 2 |
| Mujaki2\_Spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| Mujaki2\_Timer · 87 | e.timer=='depop' | depop\_all 204079 • depop • signal Mujaki\_the\_Devourer · 204039, 2 |
| Mujaki\_Death · 107>110>112 | clist ~= nil → currclient.Class == Class.PALADIN → currclient:HasItem(69928) | spawn2 #Shade\_of\_Mujaki\_the\_Devourer · 204081, 0, 0, -1475, -2555, 179.38, 256 |
| Mujaki\_Signal · 124 | e.signal == 1 and gotsignal==0 | set\_timer 'spawnwave', 120 \* 1000 |
| Mujaki\_Signal · 131 | e.signal ==2 | depop\_with\_timer |
| Mujaki\_Timer · 147>149 | e.timer=='spawnwave' → wave \<= 3 or wave==8 | spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1851.48, -2663.94, 172.75, 100 • spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1462.50, -2977.26, 172.69, 0 • spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1096.82, -2660.80, 175.06, 404 |
| Mujaki\_Timer · 147>153 | e.timer=='spawnwave' → wave \>=4 and wave \<= 7 | spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1851.48, -2663.94, 172.75, 100 • spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1462.50, -2977.26, 172.69, 0 • spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1096.82, -2660.80, 175.06, 404 • spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1851.48, -2663.94, 172.75, 100 • spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1462.50, -2977.26, 172.69, 0 • spawn2 eq.ChooseRandom( 204077, 204077, 204077, 204078 ), 0, 0, -1096.82, -2660.80, 175.06, 404 |
| Mujaki\_Timer · 147>160 | e.timer=='spawnwave' → wave==9 | spawn2 #Mujaki\_the\_Devourer · 204080, 0, 0, -1475, -2555, 179.38, 256 • signal #a\_servant\_of\_Mujaki · 204079, 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.timer 204039 Mujaki\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.signal 204039 Mujaki\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.death\_complete 204080 Mujaki\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.combat 204080 Mujaki2\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.timer 204080 Mujaki2\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.spawn 204081 Shade\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.timer 204081 Shade\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.signal 204079 Serv\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.spawn 204077 Add\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.spawn 204078 Add\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.death\_complete 204077 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.death\_complete 204078 Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.timer 204077 Add\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'mujaki' Event.timer 204078 Add\_Timer |

## I01538

**noqufiel** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/noqufiel.lua)

NPC candidates 296065, 296074, 296066, 296052, 296075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TriggerSpawn · 73 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(296065) | Spawn\_Noqu Spawn\_Noqu |
| TrueSpawn · - | — | SetHP NPC.MaxHP \* (hp\_ratio / 100) |
| TrueSpawn · - | — | set\_next\_hp\_event hp\_event\_table\[spawn\_phase\]\[1\] |
| TrueSpawn · - | — | set\_next\_inc\_hp\_event hp\_event\_table\[spawn\_phase\]\[2\] |
| MirrorSpawn · - | — | SetHP NPC.MaxHP \* (hp\_ratio / 100) |
| MirrorSpawn · - | — | set\_next\_hp\_event hp\_event\_table\[spawn\_phase\]\[1\] |
| TrueHP · 101 | e.hp\_event == 95 or e.hp\_event == 85 or e.hp\_event == 75 or e.hp\_event == 65 or e.hp\_event == 55 or e.hp\_event == 45 or e.hp\_event == 35 or e.hp\_event == 25 or e.hp\_event == 15 or e.hp\_event == 5 | set\_next\_hp\_event hp\_event\_table\[spawn\_phase\]\[1\] • set\_next\_inc\_hp\_event hp\_event\_table\[spawn\_phase\]\[2\] • reveal reveal e, true |
| TrueHP · 108 | e.hp\_event == 90 or e.hp\_event == 80 or e.hp\_event == 70 or e.hp\_event == 60 or e.hp\_event == 50 or e.hp\_event == 40 or e.hp\_event == 30 or e.hp\_event == 20 or e.hp\_event == 10 | Spawn\_Noqu Spawn\_Noqu |
| TrueHP · 116 | e.inc\_hp\_event == 90 or e.inc\_hp\_event == 80 or e.inc\_hp\_event == 70 or e.inc\_hp\_event == 60 or e.inc\_hp\_event == 50 or e.inc\_hp\_event == 40 or e.inc\_hp\_event == 30 or e.inc\_hp\_event == 20 or e.inc\_hp\_event == 10 | Spawn\_Noqu Spawn\_Noqu |
| MirrorHP · 125 | e.hp\_event == 95 or e.hp\_event == 85 or e.hp\_event == 75 or e.hp\_event == 65 or e.hp\_event == 55 or e.hp\_event == 45 or e.hp\_event == 35 or e.hp\_event == 25 or e.hp\_event == 15 or e.hp\_event == 5 | reveal reveal e, false |
| MirrorHP · 127 | e.hp\_event == 90 or e.hp\_event == 80 or e.hp\_event == 70 or e.hp\_event == 60 or e.hp\_event == 50 or e.hp\_event == 40 or e.hp\_event == 30 or e.hp\_event == 20 or e.hp\_event == 10 | Spawn\_Noqu Spawn\_Noqu |
| reveal · 133 | realnoq | stop\_timer "banish" |
| reveal · 138 | otherwise | stop\_timer "banish" • set\_timer "set\_hp", 2 \* 1000 |
| TrueCombat · 152 | e.joined | set\_timer "leash", 1\*1000 • set\_timer "banish", (15 + math.random(15)) \* 1000 • set\_timer "cursecallers", (15 + math.random(15)) \* 1000 |
| TrueCombat · 159 | otherwise | stop\_timer "banish" • stop\_timer "leash" • stop\_timer "cursecallers" |
| MirrorCombat · 167 | e.joined | set\_timer "leash", 1\*1000 • set\_timer "banish", (15 + math.random(15)) \* 1000 • set\_timer "cursecallers", (15 + math.random(15)) \* 1000 |
| MirrorCombat · 171 | otherwise | stop\_timer "banish" • stop\_timer "leash" • stop\_timer "cursecallers" |
| TrueTimer · 184 | e.timer == "banish" | stop\_timer e.timer • set\_timer "banish", (15 + math.random(15)) \* 1000 |
| TrueTimer · 184>187>189 | e.timer == "banish" → top\_hate.valid and top\_hate:IsClient() → top\_hate\_v.valid | [L190 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/noqufiel.lua#L190) later, deal • MovePCInstance 296, eq.get\_zone\_instance\_id(), -117, -912, -127, 128 |
| TrueTimer · 196 | e.timer == "cursecallers" | stop\_timer e.timer • set\_timer "cursecallers", (15 + math.random(15)) \* 1000 |
| TrueTimer · 196>198 | e.timer == "cursecallers" → math.random(100) \> 75 | AddToHateList eq.get\_entity\_list():GetRandomClient(NPC.X,NPC.Y,NPC.Z,500\*500) • spawn2 eq.ChooseRandom(296059,296060,296061,296062,296063,296064), 0, 0, -238, -657, -126, 242 |
| MirrorTimer · 211 | e.timer == "banish" | stop\_timer e.timer • set\_timer "banish", (15 + math.random(15)) \* 1000 |
| MirrorTimer · 211>214>216 | e.timer == "banish" → top\_hate.valid and top\_hate:IsClient() → top\_hate\_v.valid | [L217 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/noqufiel.lua#L217) later, deal • MovePCInstance 296, eq.get\_zone\_instance\_id(), -117, -912, -127, 128 |
| MirrorTimer · 223 | e.timer == "set\_hp" | stop\_timer e.timer • set\_timer "check\_hp", 500 |
| MirrorTimer · 227>228 | e.timer == "check\_hp" → NPC.HP \< mirror\_shake\_hp - 100 | [L231 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/noqufiel.lua#L231) explodes, shudders • stop\_timer e.timer • CastSpell 2490, NPC.HateRandom.ID • depop |
| TriggerSignal · 246>248 | e.signal == 5 → dz.valid | [L250 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/noqufiel.lua#L250) additional, expedition, nearing, people, close · request |
| Spawn\_Noqu · - | — | depop\_all 296065 |
| Spawn\_Noqu · - | — | depop\_all 296066 |
| Spawn\_Noqu · 264 | eq.ChooseRandom(1,2) == 1 | spawn2 #Noqufiel · 296066, 0, 0, 20, -706, -126, 384 • spawn2 #Noqufiel · 296065, 0, 0, 20, -633, -126, 384 |
| Spawn\_Noqu · 267 | otherwise | spawn2 #Noqufiel · 296065, 0, 0, 20, -706, -126, 384 • spawn2 #Noqufiel · 296066, 0, 0, 20, -633, -126, 384 |
| TrueDeath · - | — | [L274 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/noqufiel.lua#L274) temporary, setback, return · request |
| TrueDeath · - | — | signal zone\_status · 296070, 296065 |
| TrueDeath · - | — | depop\_all 296059 |
| TrueDeath · - | — | depop\_all 296060 |
| TrueDeath · - | — | depop\_all 296061 |
| TrueDeath · - | — | depop\_all 296062 |
| TrueDeath · - | — | depop\_all 296063 |
| TrueDeath · - | — | depop\_all 296064 |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.spawn 296075 TriggerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.signal 296075 TriggerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.timer 296075 TriggerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.signal 296065 TrueSignal |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.combat 296065 TrueCombat |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.timer 296065 TrueTimer |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.spawn 296065 TrueSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.death\_complete 296065 TrueDeath |
| event\_encounter\_load · - | — | register\_npc\_event 'noqufiel' Event.hp 296065 TrueHP |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.combat 296066 MirrorCombat |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.timer 296066 MirrorTimer |
| event\_encounter\_load · - | — | register\_npc\_event "noqufiel" Event.spawn 296066 MirrorSpawn |
| event\_encounter\_load · - | — | register\_npc\_event 'noqufiel' Event.hp 296066 MirrorHP |

## I01539

**omm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua)

NPC candidates 317109, 317114, 317123, 317122, 317118, 317119

**Inputs** · hail / worlds / client:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box |
| OMM\_Spawn · 44 | banished\_raid | set\_timer "reset", 60 \* 60 \* 1000 • set\_timer "banish\_phase2", 1000 • SetAppearance 1 • SetHP banished\_hp |
| OMM\_Spawn · 58 | otherwise | SetAppearance 1 |
| OMM\_Say · 74>75 | not event\_started → e.message:findi("hail") | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L76) \[worlds\] · destroyed, surprised, animals, killers, managed · question |
| OMM\_Say · 74>77>78 | not event\_started → e.message:findi("worlds") → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317107) | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L79) Prepare, nightmares, additions, greatest, yourself, willful • set\_next\_hp\_event 80 • AddToHateList player, 1 |
| OMM\_Say · 98 | event\_started and banished\_raid | [L99 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L99) \[worlds\] · destroyed, surprised, animals, killers, managed · question |
| OMM\_HP · 110 | e.hp\_event == 80 | [L111 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L111) Roaring, miserable, laughter, ancient, display, warrior · hunt, question • set\_next\_hp\_event 70 |
| OMM\_HP · 114 | e.hp\_event == 70 | [L115 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L115) Mata, Muram, approaches, shouts, death, taste, fear · conflict • set\_next\_hp\_event 50 • set\_timer "check\_mark", 15\*1000 |
| OMM\_HP · 114>121 | e.hp\_event == 70 → client.valid | [L124 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L124) looming, death, cold, feel, grip · conflict |
| OMM\_HP · 130 | e.hp\_event == 50 | [L131 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L131) Mata, Muram, Gates, Anguish, corpses, shouts, adorn, dead • set\_next\_hp\_event 30 • AddToHateList NPC.HateRandom, 1 • spawn2 a\_languished\_convert · 317122, 0, 0, 331, 4961, 278, 128 • AddToHateList NPC.HateRandom, 1 • spawn2 a\_languished\_convert · 317122, 0, 0, 505, 4792, 278, 384 |
| OMM\_HP · 135 | e.hp\_event == 30 | SetAppearance 1 • spawn2 #Vyishe · 317118, 0, 0, 504, 4840, 280, 0 • spawn2 #Anishy · 317119, 0, 0, 619, 4968, 280, 384 • spawn2 #Piraand · 317120, 0, 0, 393, 4968, 280, 128 • spawn2 #Garishi · 317121, 0, 0, 504, 5081, 280, 256 • signal #Vyishe · 317118, 1 • signal #Anishy · 317119, 2 • depop\_all 317114 • depop\_all 317123 • depop\_all 317117 • stop\_timer "respawn\_coerced" • stop\_timer "torment" • stop\_timer "pick6" • stop\_timer "buzz" • stop\_timer "buzz\_spawn" • stop\_timer "mmgaze" • set\_timer "banish", 60\*1000 • set\_timer "banish\_hp\_watch", 1000 |
| OMM\_Combat · 166 | e.joined | SetAppearance 0 • stop\_timer "reset" • set\_timer "buzz", math.random(25,55) \* 1000 • set\_timer "mmgaze", math.random(45,75) \* 1000 • set\_timer "torment", math.random(10,20) \* 1000 • set\_timer "pick6", 50 \* 1000 • set\_timer "charm\_mem\_wipe", 10 \* 1000 |
| OMM\_Combat · 166>176 | e.joined → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317114) | spawn2 Coerced\_Lieutenant · 317114, 0, 0, 378, 4969, 279, 128 |
| OMM\_Combat · 166>180 | e.joined → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317123) | spawn2 Coerced\_Lieutenant · 317123, 0, 0, 618, 4969, 279, 384 |
| OMM\_Combat · 166>184 | e.joined → reenable\_summon | set\_timer "enable\_summon", 10 \* 1000 |
| OMM\_Combat · 187 | otherwise | set\_timer "reset", 65 \* 1000 • stop\_timer "buzz" • stop\_timer "torment" • stop\_timer "pick6" • stop\_timer "mmgaze" • stop\_timer "charm\_mem\_wipe" |
| OMM\_Timer · 198 | e.timer == "torment" | CastSpell 5676, NPC.HateRandom.ID • set\_timer "torment", math.random(60,66)\* 1000 |
| OMM\_Timer · 201 | e.timer == "pick6" | CastSpell eq.ChooseRandom(5680,5679,5678,5677,5676,5675), NPC.Target.ID |
| OMM\_Timer · 204 | e.timer == "check\_mark" | stop\_timer "check\_mark" |
| OMM\_Timer · 214 | e.timer == "mmgaze" | set\_timer "mmgaze", 70\*1000 |
| OMM\_Timer · 214>217 | e.timer == "mmgaze" → gaze\_client.valid and gaze\_client:Admin() \< 80 | [L218 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L218) Mata, Muram, companions, fixes, gaze • [L219 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L219) focusing, deadly, power, feel, gaze • set\_timer "mmgaze\_cast", 10\*1000 |
| OMM\_Timer · 224 | e.timer == "mmgaze\_cast" | stop\_timer "mmgaze\_cast" |
| OMM\_Timer · 224>226 | e.timer == "mmgaze\_cast" → gaze\_client.valid and gaze\_client:Admin() \< 80 | [L227 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L227) Mata, Muram, fixes, gaze · variable |
| OMM\_Timer · 224>226>228 | e.timer == "mmgaze\_cast" → gaze\_client.valid and gaze\_client:Admin() \< 80 → gaze\_client:FindBuff(6494) | [L229 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L229) Mata, Muram, afflicted, grows, magic, weak • make\_attackable make\_attackable NPC, false • set\_timer "reengage", 18 \* 1000 |
| OMM\_Timer · 224>226>233 | e.timer == "mmgaze\_cast" → gaze\_client.valid and gaze\_client:Admin() \< 80 → otherwise | CastSpell 5685, gaze\_client.ID |
| OMM\_Timer · 239 | e.timer == "reengage" | [L240 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L240) Mata, Muram, against, anger, magic, roars, dare • make\_attackable make\_attackable NPC, true • set\_timer "debuff\_off", 10 \* 1000 |
| OMM\_Timer · 243 | e.timer == "debuff\_off" | [L244 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L244) Mata, Muram, affliction, effects, shakes |
| OMM\_Timer · 245 | e.timer == "buzz" | [L249 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L249) distance, buzzing, hear • [L250 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L250) creeping, buzzing, strange, though, toward • set\_timer "buzz", 55\*1000 • set\_timer "buzz\_spawn", 6\*1000 |
| OMM\_Timer · 251 | e.timer == "buzz\_spawn" | stop\_timer "buzz\_spawn" |
| OMM\_Timer · 251>253 | e.timer == "buzz\_spawn" → buzz\_client.valid and buzz\_client:Admin() \< 80 | AddToHateList buzz\_client, 1 • spawn2 Frenzied\_Lasher · 317117, 0, 0, clientx, clienty, clientz, clienth • AddToHateList buzz\_client, 1 • spawn2 Frenzied\_Lasher · 317117, 0, 0, clientx, clienty, clientz, clienth • AddToHateList buzz\_client, 1 • spawn2 Frenzied\_Lasher · 317117, 0, 0, clientx, clienty, clientz, clienth • AddToHateList buzz\_client, 1 • spawn2 Frenzied\_Lasher · 317117, 0, 0, clientx, clienty, clientz, clienth • AddToHateList buzz\_client, 1 • spawn2 Frenzied\_Lasher · 317117, 0, 0, clientx, clienty, clientz, clienth |
| OMM\_Timer · 266 | e.timer == "banish" | [L284 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L284) Mata, Muram, Riftseekers, killing, betray, breaks, bonds, magic • [L285 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L285) riftseeker's, consumed, shifts, magic, world • stop\_timer "banish" • depop\_all 317114 • depop\_all 317117 • depop\_all 317118 • depop\_all 317119 • depop\_all 317120 • depop\_all 317121 • depop\_all 317122 • depop\_all 317123 • stop\_timer "respawn\_coerced" • stop\_timer "buzz" • stop\_timer "torment" • stop\_timer "pick6" • stop\_timer "mmgaze" • spawn2 Overlord\_Mata\_Muram · 317109, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH • depop |
| OMM\_Timer · 266>289>291 | e.timer == "banish" → npc\_list ~= nil → npc:IsPet() | depop |
| OMM\_Timer · 266>298 | e.timer == "banish" → client.valid and client:Admin() \< 80 | MovePCInstance 317, instance\_id, 641, 3285, -10, 0 • SetEntityVariable "clicked\_up", "0" |
| OMM\_Timer · 309>311 | e.timer == "banish\_hp\_watch" → NPC.HPRatio \< 20 | set\_timer "banish", 3000 • stop\_timer "banish\_hp\_watch" |
| OMM\_Timer · 315 | e.timer == "reset" | stop\_timer "banish\_phase2" • stop\_timer "enable\_summon" • depop\_all 317122 • depop\_all 317114 • depop\_all 317123 • depop\_all 317117 • spawn2 Overlord\_Mata\_Muram · 317109, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH • depop |
| OMM\_Timer · 332 | e.timer == "enable\_summon" | stop\_timer "enable\_summon" |
| OMM\_Timer · 337>344>346 | e.timer == "banish\_phase2" → client.valid and client:Admin() \< 80 → (var == nil or var == "0") and room\_box:contains(client.X, client.Y) | MovePCInstance 317, instance\_id, 641, 3285, -10, 0 |
| OMM\_Timer · 352>353 | e.timer == "respawn\_coerced" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317114) | spawn2 Coerced\_Lieutenant · 317114, 0, 0, 378, 4969, 279, 128 |
| OMM\_Timer · 352>357 | e.timer == "respawn\_coerced" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317123) | spawn2 Coerced\_Lieutenant · 317123, 0, 0, 618, 4969, 279, 384 |
| OMM\_Timer · 352 | e.timer == "respawn\_coerced" | stop\_timer "respawn\_coerced" |
| OMM\_Death · - | — | signal zone\_status · 317116, 317109 |
| OMM\_Death · - | — | [L375 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L375) Anguish, Mata, Muram's, escapes, shaking, tremble, across, breath |
| OMM\_Death · - | — | [L376 world\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L376) Discord, Mata, Muram's, distance, shouting, trembles, dragorn, freedom |
| OMM\_Death · - | — | signal zone\_status · 317116, 999999 |
| OMM\_Death · 386 | eq.get\_data("Omens\_OMM\_First") == "" | [L387 world\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L387) Congratulations, Overlord, Mata, Muram, Omens, War, Expansion, completing, guild, kill · hunt · variable • set\_data "Omens\_OMM\_First", "1" |
| OMM\_Death · 389>408>417 | otherwise → eq.get\_data(data\_bucket) ~= "" → record\_kill\_seconds \> total\_time\_seconds | set\_data data\_bucket, guild\_id..","..total\_time\_seconds |
| OMM\_Death · 389>421 | otherwise → otherwise | set\_data data\_bucket, guild\_id..","..total\_time\_seconds |
| OMM\_Death · 389 | otherwise | [L425 world\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L425) Congratulations, Overlord, Mata, Muram, Kuua, Total, Time, Zone, Start, denizens, invaders, discord, killing, saving · variable |
| OMM\_Death · 389>427 | otherwise → record\_kill\_exists | [L428 world\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L428) Citadel, Anguish, Current, Zone, Speed, Record, Guild, Time, Complete · variable |
| OMM\_Death · 389>431 | otherwise → record\_kill | [L432 world\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L432) Congratulations, record |
| OMM\_Signal · 440>441 | e.signal == 1 → not reset\_countdown and banished\_raid | set\_timer "reset", 60 \* 1000 • stop\_timer "banish\_phase2" |
| OMM\_Signal · 446 | e.signal == 2 | set\_timer "respawn\_coerced", 2 \* 1000 |
| Riftseeker\_Signal · 452 | e.signal == 1 | [L453 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L453) Rifts, Mata, Muram's, Chamber, open • [L454 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L454) weakened, chance, strike |
| Riftseeker\_Signal · 455 | e.signal == 2 | set\_timer "shout", 5000 |
| Riftseeker\_Timer · 461 | e.timer == "shout" | [L462 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L462) Tendrils, Riftseekers, Mata, Muram's, fingertips, turning, energy, inward, magic • [L463 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/omm.lua#L463) Strike, fools, hold, seal • stop\_timer "shout" |
| Coerced\_Death · - | — | signal Overlord\_Mata\_Muram · 317109, 2 |
| Convert\_Spawn · - | — | set\_timer "grow\_stronger", 10\*1000 |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.say 317109 OMM\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.spawn 317109 OMM\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.combat 317109 OMM\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.timer 317109 OMM\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.hp 317109 OMM\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.death\_complete 317109 OMM\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.signal 317109 OMM\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.death\_complete 317114 Coerced\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.death\_complete 317123 Coerced\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.spawn 317122 Convert\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.timer 317122 Convert\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.signal 317118 Riftseeker\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.signal 317119 Riftseeker\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'omm' Event.timer 317119 Riftseeker\_Timer |

## I01540

**paladin epic** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/paladin_epic.lua)

NPC candidates 37152, 37161

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Keelee\_Say · 14>15 | player:HasItem(69953) → e.message:findi("hail") and not event\_started and not event\_won | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/paladin_epic.lua#L16) Watch, Aiiiieeeeeeeeee, aggressive, careful, orcs · warning · variable • spawn2 ##Remal\_the\_Black · 37162, 0, 0, 1304.8, 1478.7, 4.6, 452 • set\_timer "spawn\_wave", 1000 • set\_timer "banish", 3000 |
| Keelee\_Say · 14>25 | player:HasItem(69953) → e.message:findi("hail") and event\_started and event\_won and player.ID==event\_starter.ID | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/paladin_epic.lua#L27) Brooch, collecting, friendship, depart, saving, savior · gratitude · variable • SummonItem ? #69982 • depop\_with\_timer |
| Keelee\_Say · 14>25>29 | player:HasItem(69953) → e.message:findi("hail") and event\_started and event\_won and player.ID==event\_starter.ID → qglobals\["pal\_chest\_keel"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "pal\_chest\_keel", "1", 5, "F" |
| Keelee\_Timer · 39>40 | e.timer=="spawn\_wave" → num\_wave \< 4 | spawn2 #an\_orc · 37160, 0, 0, 1342.6, 1507.6, 4.6, 298 • spawn2 #an\_orc · 37160, 0, 0, 1347.6, 1429.77, 4.6, 448 • spawn2 #an\_orc · 37160, 0, 0, 1283.6, 1416, 4.6, 64 • spawn2 #an\_orc · 37160, 0, 0, 1287, 1498.4, 11, 190 • set\_timer "spawn\_wave", 120\*1000 |
| Keelee\_Timer · 39>47>49 | e.timer=="spawn\_wave" → otherwise → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(37160) | [L51 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/paladin_epic.lua#L51) Keelee, Remal, dissappear, mystical, formed, portal • [L52 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/paladin_epic.lua#L52) camp • depop 37162 • spawn2 #Remal\_the\_Black · 37161, 0, 0, -704.5, -1835, 6, 52 • set\_timer "depop", 60\*60\*1000 • stop\_timer "banish" • stop\_timer "spawn\_wave" |
| Keelee\_Timer · 39>47>58 | e.timer=="spawn\_wave" → otherwise → otherwise | set\_timer "depop", 1000 |
| Keelee\_Timer · 63>66 | e.timer=="banish" → client.valid and NPC:CalculateDistance(client.X, client.Y, client.Z) \<=300 and client.ID~=event\_starter.ID | [L68 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/paladin_epic.lua#L68) Foolish, adventurer, interfere, ritual • MovePC 37, -956, 725, 50, 120 |
| Keelee\_Timer · 71 | e.timer=="depop" | depop\_all 37160 • depop\_all 37161 • depop\_all 37162 • depop\_with\_timer |
| event\_encounter\_load · - | — | register\_npc\_event 'paladin\_epic' Event.say 37152 Keelee\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'paladin\_epic' Event.timer 37152 Keelee\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'paladin\_epic' Event.spawn 37152 Keelee\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'paladin\_epic' Event.death 37161 Remal\_Death |

## I01541

**perseverance** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/perseverance.lua)

NPC candidates 338412, 338415, 338416, 338417, 338403

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Hail\_Osashi · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/perseverance.lua#L14) \[ready\] · Perseverance, regardless, committed, important, knowledge, goblins' · directions, question |
| Hail\_Osashi · 15>16 | e.message:findi("ready") → event\_started == 0 | unique\_spawn a\_Stillmoon\_goblin · 338412, 0, 0, -23, 50, -30, 128 • unique\_spawn a\_Stillmoon\_goblin · 338415, 0, 0, -9, 32, -30, 2 • unique\_spawn a\_Stillmoon\_goblin · 338416, 0, 0, 8, 50, -30, 385 • unique\_spawn a\_Stillmoon\_goblin · 338417, 0, 0, -8, 67, -30, 257 • depop |
| Goblin\_Spawn · - | — | set\_timer "ringbellone", 20000 |
| Goblin\_Timer · 32 | e.timer == "ringbellone" | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/perseverance.lua#L33) ready, bell, gets, ring • stop\_timer "ringbellone" • set\_timer "ringbelltwo", 20000 |
| Goblin\_Timer · 36 | e.timer == "ringbelltwo" | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/perseverance.lua#L38) rings, bell • stop\_timer "ringbelltwo" • unique\_spawn An\_Ancient\_Stillmoon\_Guardian · 338414, 0, 0, -9, 83, -30, 257 |
| Goblin\_Combat · 45 | e.joined | stop\_timer "ringbellone" • stop\_timer "ringbelltwo" |
| Goblin\_Combat · 48 | otherwise | set\_timer "ringbellone", 20000 |
| Goblin\_Death1 · 55 | addsdead == 8 and failure == 0 | unique\_spawn a\_Stillmoon\_warlord · 338413, 0, 0, -9, 83, -30, 257 |
| Goblin\_Death1 · 58 | addsdead \< 8 and failure == 0 | spawn2 a\_Stillmoon\_goblin · 338412, 0, 0, -23, 50, -30, 128 |
| Goblin\_Death2 · 65 | addsdead == 8 and failure == 0 | unique\_spawn a\_Stillmoon\_warlord · 338413, 0, 0, -9, 83, -30, 257 |
| Goblin\_Death2 · 68 | addsdead \< 8 and failure == 0 | spawn2 a\_Stillmoon\_goblin · 338415, 0, 0, -9, 32, -30, 2 |
| Goblin\_Death3 · 75 | addsdead == 8 and failure == 0 | unique\_spawn a\_Stillmoon\_warlord · 338413, 0, 0, -9, 83, -30, 257 |
| Goblin\_Death3 · 78 | addsdead \< 8 and failure == 0 | spawn2 a\_Stillmoon\_goblin · 338416, 0, 0, 8, 50, -30, 385 |
| Goblin\_Death4 · 85 | addsdead == 8 and failure == 0 | unique\_spawn a\_Stillmoon\_warlord · 338413, 0, 0, -9, 83, -30, 257 |
| Goblin\_Death4 · 88 | addsdead \< 8 and failure == 0 | spawn2 a\_Stillmoon\_goblin · 338417, 0, 0, -8, 67, -30, 257 |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.death\_complete 338412 Goblin\_Death1 |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.combat 338412 Goblin\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.timer 338412 Goblin\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.spawn 338412 Goblin\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.death\_complete 338415 Goblin\_Death2 |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.combat 338415 Goblin\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.timer 338415 Goblin\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.spawn 338415 Goblin\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.death\_complete 338416 Goblin\_Death3 |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.combat 338416 Goblin\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.timer 338416 Goblin\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.spawn 338416 Goblin\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.death\_complete 338417 Goblin\_Death4 |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.combat 338417 Goblin\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.timer 338417 Goblin\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.spawn 338417 Goblin\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'perseverance' Event.say 338403 Hail\_Osashi |

## I01542

**pkk** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua)

NPC candidates 298201, 298048, 298047, 298204, 298203, 298046, 298146

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| PKK\_Spawn · 9 | PKK\_hitpoints == 100 | set\_next\_hp\_event 90 • signal zone\_status · 298223, 2 |
| PKK\_Spawn · 14 | otherwise | depop\_all 298047 • SetHP NPC.MaxHP \* (PKK\_hitpoints / 100.0) |
| PKK\_Spawn · 14>17 | otherwise → PKK\_hitpoints == 90 | set\_next\_hp\_event 70 |
| PKK\_Spawn · 14>19 | otherwise → PKK\_hitpoints == 70 | set\_next\_hp\_event 50 |
| PKK\_Spawn · 14>21 | otherwise → PKK\_hitpoints == 50 | set\_next\_hp\_event 30 |
| PKK\_Spawn · 14>23 | otherwise → PKK\_hitpoints == 30 | set\_next\_hp\_event 10 |
| PKK\_Death · - | — | signal zone\_status · 298223, 298201 |
| PKK\_Death · - | — | signal zone\_status · 298223, 2, 1000 |
| PKK\_Combat · 35 | e.joined | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L36) trespassing, chambers, starting, smother, flames • [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L37) powerful, paltry, really, skills, best · question |
| PKK\_Combat · 35>38 | e.joined → NPC.HPRatio \< 92 | set\_timer "check", 1 \* 1000 |
| PKK\_Combat · 41 | not e.joined | set\_timer "wipecheck", 5000 • stop\_timer "check" |
| PKK\_Husk\_Spawn · - | — | set\_timer "wipecheck", 1500 |
| PKK\_Timer · 52>55 | e.timer == "wipecheck" → not client:IsClient() | depop\_all 298203 • depop\_all 298204 • depop\_all 298046 • depop\_all 298146 • depop\_all 298048 • depop • spawn2 Pixtt\_Kretv\_Krakxt · 298201, 0, 0, 161.0, 242.0, -4.125, 378 • signal zone\_status · 298223, 2 |
| PKK\_Timer · 66 | e.timer == "tenae" | CastSpell eq.ChooseRandom(889, 887, 751, 888), NPC.Target.ID |
| callback 71 · 68>72 | e.timer == "check" → ent:IsClient() and ent.X \< 99 or ent.X \> 245 or ent.Y \< 192 or ent.Y \> 297 | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L76) Pixtt, Kretv, Krakxt, punishment, chambers, severe, enter, leave · standing, question • MovePCInstance 298, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| Spawn\_Hatchlings · - | — | spawn2 an\_ikaav\_hatchling · 298048, 0, 0, x+15, y+15, z, h |
| Spawn\_Hatchlings · - | — | spawn2 an\_ikaav\_hatchling · 298048, 0, 0, x+15, y-15, z, h |
| Spawn\_Hatchlings · - | — | spawn2 an\_ikaav\_hatchling · 298048, 0, 0, x-15, y-15, z, h |
| Spawn\_Hatchlings · 91 | number \>= 4 | spawn2 an\_ikaav\_hatchling · 298048, 0, 0, x-15, y+15, z, h |
| Spawn\_Hatchlings · 94 | number \>= 5 | spawn2 an\_ikaav\_hatchling · 298048, 0, 0, x+7, y+15, z, h |
| Spawn\_Hatchlings · 97 | number \>= 6 | spawn2 an\_ikaav\_hatchling · 298048, 0, 0, x+7, y+7, z, h |
| Spawn\_Hatchlings · 100 | number \>= 7 | spawn2 an\_ikaav\_hatchling · 298048, 0, 0, x, y, z, h |
| PKK\_Hp · 107 | e.hp\_event == 90 | [L108 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L108) Kretv's, hatchlings, offspring, overpower, children, lifeless • set\_timer "check", 1 \* 1000 • signal zone\_status · 298223, 1 • depop • spawn2 Reflection\_of\_Kretv\_Krakxt · 298204, 93, 0, 120.0, 279.0, -7.0, 332 • SetAppearance 3 • spawn2 husk\_of\_Pixtt\_Kretv\_Krakxt · 298047, 0, 0, 161.0, 242.0, -7.0, 378 • Spawn\_Hatchlings Spawn\_Hatchlings 4, NPC.X, NPC.Y, NPC.Z, 189.1 |
| PKK\_Hp · 115 | e.hp\_event == 70 | [L116 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L116) existence, consumes, efforts, reality, remains • depop • Spawn\_Hatchlings Spawn\_Hatchlings 5, NPC.X, NPC.Y, NPC.Z, 189.1 • SetAppearance 3 • spawn2 husk\_of\_Pixtt\_Kretv\_Krakxt · 298047, 0, 0, 161.0, 242.0, -7.0, 378 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298204, 93, 0, 120.0, 279.0, -7.0, 332 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298203, 94, 0, 228.0, 221.0, -7.0, 427.0 |
| PKK\_Hp · 122 | e.hp\_event == 50 | [L123 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L123) conviction, surprising, destroyed, strength, further • depop • Spawn\_Hatchlings Spawn\_Hatchlings 6, NPC.X, NPC.Y, NPC.Z, 189.1 • SetAppearance 3 • spawn2 husk\_of\_Pixtt\_Kretv\_Krakxt · 298047, 0, 0, 161.0, 242.0, -7.0, 378 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298204, 93, 0, 120.0, 279.0, -7.0, 332 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298046, 95, 0, 116.0, 206.0, -7.0, 162 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298203, 94, 0, 228.0, 221.0, -7.0, 427.0 |
| PKK\_Hp · 130 | e.hp\_event == 30 | [L131 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L131) commander, weaklings, indulge, resolve, breath • depop • Spawn\_Hatchlings Spawn\_Hatchlings 7, NPC.X, NPC.Y, NPC.Z, 189.1 • SetAppearance 3 • spawn2 husk\_of\_Pixtt\_Kretv\_Krakxt · 298047, 0, 0, 161.0, 242.0, -7.0, 378 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298204, 93, 0, 120.0, 279.0, -7.0, 332 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298046, 95, 0, 116.0, 206.0, -7.0, 162 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298203, 94, 0, 228.0, 221.0, -7.0, 427.0 • spawn2 Reflection\_of\_Kretv\_Krakxt · 298146, 96, 0, 227.0, 284.0, -6.0, 315.0 |
| PKK\_Hp · 139 | e.hp\_event == 10 | [L140 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L140) inevitable, afterlife, defeated, join • Spawn\_Hatchlings Spawn\_Hatchlings 3, NPC.X, NPC.Y, NPC.Z, 189.1 • CastSpell eq.ChooseRandom(889, 887, 751, 888), NPC.Target.ID • set\_timer "tenae", 12 \* 1000 |
| PKK\_Hatchling\_Death · 153 | hatchlings\_killed \>= hatchlings\_spawned and PKK\_hitpoints ~= 10 | spawn2 Pixtt\_Kretv\_Krakxt · 298201, 0, 0, 161.0, 242.0, -4.125, 378 • signal Reflection\_of\_Kretv\_Krakxt · 298203, 1 • signal Reflection\_of\_Kretv\_Krakxt · 298204, 1 • signal Reflection\_of\_Kretv\_Krakxt · 298203, 1 • signal Reflection\_of\_Kretv\_Krakxt · 298046, 1 • signal Reflection\_of\_Kretv\_Krakxt · 298146, 1 |
| PKK\_Hatchling\_Death · - | — | [L161 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pkk.lua#L161) spills, black, blood, floor · conflict |
| PKK\_Roaming\_Caster\_One\_Spawn · - | — | start 93 |
| PKK\_Roaming\_Caster\_One\_Spawn · - | — | CastOnRandom CastOnRandom NPC, 889 |
| PKK\_Roaming\_Caster\_One\_Spawn · - | — | set\_timer 'snake1', 30000 |
| PKK\_Roaming\_Caster\_Two\_Spawn · - | — | start 94 |
| PKK\_Roaming\_Caster\_Two\_Spawn · - | — | CastOnRandom CastOnRandom NPC, 887 |
| PKK\_Roaming\_Caster\_Two\_Spawn · - | — | set\_timer 'snake1', 30000 |
| PKK\_Roaming\_Caster\_Three\_Spawn · - | — | start 95 |
| PKK\_Roaming\_Caster\_Three\_Spawn · - | — | CastOnRandom CastOnRandom NPC, 751 |
| PKK\_Roaming\_Caster\_Three\_Spawn · - | — | set\_timer 'snake1', 30000 |
| PKK\_Roaming\_Caster\_Four\_Spawn · - | — | start 96 |
| PKK\_Roaming\_Caster\_Four\_Spawn · - | — | CastOnRandom CastOnRandom NPC, 888 |
| PKK\_Roaming\_Caster\_Four\_Spawn · - | — | set\_timer 'snake1', 30000 |
| CastOnRandom · - | — | DoAnim 44 |
| CastOnRandom · - | — | CastSpell spell, client.ID |
| PKK\_Roaming\_Caster\_One\_Timer · - | — | CastOnRandom CastOnRandom NPC, 889 |
| PKK\_Roaming\_Caster\_Two\_Timer · - | — | CastOnRandom CastOnRandom NPC, 887 |
| PKK\_Roaming\_Caster\_Three\_Timer · - | — | CastOnRandom CastOnRandom NPC, 751 |
| PKK\_Roaming\_Caster\_Four\_Timer · - | — | CastOnRandom CastOnRandom NPC, 888 |
| PKK\_Roaming\_Caster\_Signal · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.spawn 298201 PKK\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.combat 298201 PKK\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.hp 298201 PKK\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.timer 298201 PKK\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.death\_complete 298201 PKK\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.death\_complete 298048 PKK\_Hatchling\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.spawn 298048 PKK\_Hatchling\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.spawn 298047 PKK\_Husk\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.timer 298047 PKK\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.spawn 298204 PKK\_Roaming\_Caster\_One\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.timer 298204 PKK\_Roaming\_Caster\_One\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.signal 298204 PKK\_Roaming\_Caster\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.spawn 298203 PKK\_Roaming\_Caster\_Two\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.timer 298203 PKK\_Roaming\_Caster\_Two\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.signal 298203 PKK\_Roaming\_Caster\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.spawn 298046 PKK\_Roaming\_Caster\_Three\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.timer 298046 PKK\_Roaming\_Caster\_Three\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.signal 298046 PKK\_Roaming\_Caster\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.spawn 298146 PKK\_Roaming\_Caster\_Four\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.timer 298146 PKK\_Roaming\_Caster\_Four\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'pkk' Event.signal 298146 PKK\_Roaming\_Caster\_Signal |

## I01543

**plunder the hoard** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/plunder_the_hoard.lua)

NPC candidates 340704, 340755, 340703

**Inputs** · hail / an\_ornate\_chest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| aggro\_client · 10 | client.valid | AddToHateList client |
| zone\_spawn · 16>17 | not player:IsPet() → math.random(3) == 1 | AddItem ? #52504 · 1 |
| zone\_spawn · 16>21 | not player:IsPet() → math.random(3) == 1 | AddItem ? #52505 · 1 |
| guardian\_spawn · - | — | set\_next\_hp\_event 50 |
| guardian\_combat · 33 | not e.joined | SetHP NPC.MaxHP \* 0.5 |
| guardian\_hp · 39 | state == states.none | MoveTo -2515.875, 2869.875, 301.875, 0.0, true • set\_timer "process", 5 \* 1000 |
| guardian\_timer · 55 | state == states.equip | [L56 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/plunder_the_hoard.lua#L56) menacingly, unsheathes, searches, between, display · conflict • AddItem ? #52507 · 1 • SetHP NPC.MaxHP \* 0.5 • aggro\_client aggro\_client NPC |
| guardian\_timer · 64 | state == states.fight and not NPC:IsEngaged() | aggro\_client aggro\_client NPC |
| cherie\_say · 71 | e.message:findi("hail") | [L72 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/plunder_the_hoard.lua#L72) Cherie, Tepper, Yar, Lir, mercilessly, artifacts, treasures, incurred, precious · request, hunt · variable |
| yarlir\_timer · - | — | [L78 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/plunder_the_hoard.lua#L78) Yar, Lir, Whelps, Insolent, troublemakers, belongings, little, return, shouts · request |
| player\_click · 84 | not assigned\_gem and (door\_id == 69 or door\_id == 70) | [L85 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/plunder_the_hoard.lua#L85) beautifully, captivated, intrusion, swallowed, glimmers |
| player\_click · 84>88 | not assigned\_gem and (door\_id == 69 or door\_id == 70) → puma.valid | AddItem ? #52506 · 1 |
| player\_loot · 96 | e.corpse.Name:find("an\_ornate\_chest") and e.item.ID == 52508 | [L98 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/plunder_the_hoard.lua#L98) Yar, Lir, Trespassers, belongings, meddle, shouts, dares · question • unique\_spawn Cherie\_X\`Tepper · 340755, 0, 0, -2716.0, 3090.0, 290.0, 466.0 |
| player\_loot · 96>101 | e.corpse.Name:find("an\_ornate\_chest") and e.item.ID == 52508 → yarlir.valid | set\_timer "emote", 25 \* 1000, yarlir |
| player\_task\_update · 109 | not spawned\_chest and e.task\_id == dz\_task\_id and e.activity\_id == search\_chambers | unique\_spawn an\_ornate\_chest · 340756, 0, 0, -3615.0, 3102.0, 293.0, 110.0 • AddItem ? #52508 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn\_zone 10 zone\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340704 guardian\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 340704 guardian\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 340704 guardian\_hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 340704 guardian\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 340755 cherie\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 340703 yarlir\_timer |
| event\_encounter\_load · - | — | register\_player\_event Event.click\_door player\_click |
| event\_encounter\_load · - | — | register\_player\_event Event.loot player\_loot |
| event\_encounter\_load · - | — | register\_player\_event Event.task\_update player\_task\_update |

## I01544

**prt** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua)

NPC candidates 298032, 298002, 298026, 298045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| PRT\_Spawn · - | — | SetAppearance 3 • unique\_spawn a\_corrupted\_construct · 298002, 0, 0, 229.0, -572.0, -3.25, 384 |
| PRT\_Spawn · - | — | SetAppearance 3 • unique\_spawn a\_corrupted\_construct · 298026, 0, 0, 225.0, -600.0, -3.25, 410 |
| PRT\_Spawn · - | — | set\_next\_hp\_event 90 |
| PRT\_Combat · 18 | e.joined | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L19) Rise, Destroy, Leave, trespassing, creatures, chambers, learned, minions · hunt, standing • stop\_timer 'wipecheck' • signal a\_corrupted\_construct · 298002, 1 • signal a\_corrupted\_construct · 298026, 1 |
| PRT\_Combat · 18>25 | e.joined → golems\_spawn | set\_timer "SpawnGolem", 6 \* 1000 |
| PRT\_Combat · 28 | otherwise | signal a\_corrupted\_construct · 298002, 2 • signal a\_corrupted\_construct · 298026, 2 • set\_timer 'wipecheck', 30 \* 1000 • stop\_timer "SpawnGolem" • stop\_timer 'VenomAE' • stop\_timer 'Delusional' |
| PRT\_HP · 42 | e.hp\_event == 90 | [L47 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L47) Riel, behind, itself, laughs, raises, hands • signal zone\_status · 298223, 1 • set\_next\_hp\_event 50 • set\_timer "check", 1 \* 1000 |
| PRT\_HP · 48 | e.hp\_event == 50 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L53) Prepare, Riel's, increasingly, defeated, attacks, reality, vicious · conflict • set\_timer "Delusional", 30 \* 1000 • set\_next\_hp\_event 30 |
| PRT\_HP · 55 | e.hp\_event == 30 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L58) Choose, experiments, starting, surprise, friends, waiting • set\_timer "SpawnGolem", 6 \* 1000 • set\_next\_hp\_event 25 |
| PRT\_HP · 63 | e.hp\_event == 25 | set\_timer "VenomAE", 30000 • CastSpell 751, NPC.ID • set\_next\_hp\_event 10 |
| PRT\_HP · 68 | e.hp\_event == 10 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L71) That's, bothersome, encounter, point, weary, grow |
| PRT\_Timer · 79 | e.timer == "VenomAE" | CastSpell 751, NPC.ID |
| PRT\_Timer · 82>90>91 | e.timer=="SpawnGolem" → NPC.HPRatio \>= 20 → construct \< 12 | spawn2 an\_unstable\_construct · 298045, 0, 0, unpack(construct\_locs\[ran\]) |
| PRT\_Timer · 82>105>106 | e.timer=="SpawnGolem" → NPC.HPRatio \> 10 and NPC.HPRatio \< 20 → construct \< 12 | spawn2 an\_unstable\_construct · 298045, 0, 0, unpack(construct\_locs\[ran\]) |
| PRT\_Timer · 82>105 | e.timer=="SpawnGolem" → NPC.HPRatio \> 10 and NPC.HPRatio \< 20 | set\_timer "SpawnGolem", 4 \* 1000 |
| PRT\_Timer · 82>121>122 | e.timer=="SpawnGolem" → NPC.HPRatio \< 10 → construct \< 12 | spawn2 an\_unstable\_construct · 298045, 0, 0, unpack(construct\_locs\[ran\]) |
| PRT\_Timer · 82>121 | e.timer=="SpawnGolem" → NPC.HPRatio \< 10 | set\_timer "SpawnGolem", 2 \* 1000 |
| PRT\_Timer · 138 | e.timer == 'wipecheck' | stop\_timer 'wipecheck' • SetHP NPC.MaxHP • SetAppearance 3 • unique\_spawn a\_corrupted\_construct · 298002, 0, 0, 229.0, -572.0, -3.25, 384 • SetAppearance 3 • unique\_spawn a\_corrupted\_construct · 298026, 0, 0, 225.0, -600.0, -3.25, 410 • depop\_all 298045 • set\_next\_hp\_event 90 • signal zone\_status · 298223, 2 |
| callback 155 · 152>156 | e.timer == "check" → ent:IsClient() and ent.X \< 100 or ent.X \> 244 or ent.Y \> -535 or ent.Y \< -636 | [L160 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L160) Pixtt, Riel, Tavas, punishment, chambers, severe, enter, leave · standing, question • MovePCInstance 298, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| PRT\_Death · - | — | [L168 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L168) connecting, blackened, commander, weilding', destroy · hunt, conflict |
| PRT\_Death · - | — | [L169 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L169) beast, clear, death, doors, seals · standing, conflict |
| PRT\_Death · - | — | signal zone\_status · 298223, 298032 |
| PRT\_Death · - | — | signal zone\_status · 298223, 2, 1000 |
| Corrupt\_Spawn · - | — | SetAppearance 3 |
| Corrupt\_Death · - | — | [L194 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L194) construct, trembles, massive, ground, falls |
| Unstable\_Death · - | — | signal Pixtt\_Riel\_Tavas · 298032, 1 |
| Unstable\_Death · - | — | CastSpell 4661, NPC.ID |
| Unstable\_Spawn · - | — | set\_timer "mez\_check", 1 \* 1000 |
| Unstable\_Timer · 221>222 | e.timer == "mez\_check" → NPC:IsMezzed() | stop\_timer "mez\_check" • set\_timer "depop", 30 \* 1000 |
| Unstable\_Timer · 226 | e.timer == "depop" | stop\_timer "depop" |
| Unstable\_Timer · 226>228 | e.timer == "depop" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(298032) | [L230 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/prt.lua#L230) struggles, brought, ceases, energy, fades · standing • signal Pixtt\_Riel\_Tavas · 298032, 1 • depop |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.spawn 298032 PRT\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.combat 298032 PRT\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.hp 298032 PRT\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.timer 298032 PRT\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.death\_complete 298032 PRT\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.signal 298032 PRT\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.spawn 298002 Corrupt\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.death\_complete 298002 Corrupt\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.spawn 298026 Corrupt\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.death\_complete 298026 Corrupt\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.signal 298002 Corrupt\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.signal 298026 Corrupt\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.death 298045 Unstable\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.spawn 298045 Unstable\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'prt' Event.timer 298045 Unstable\_Timer |

## I01545

**pxk** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua)

NPC candidates 298039, 298044, 298043, 298042, 298041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| PXK\_Spawn · - | — | set\_next\_hp\_event 90 |
| PXK\_Spawn · - | — | signal zone\_status · 298223, 2 |
| PXK\_Death · - | — | signal zone\_status · 298223, 298039 |
| PXK\_Death · - | — | signal zone\_status · 298223, 2, 1000 |
| PXK\_Combat · 19 | e.joined | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L20) commander, intruder, domain, strong, beat · conflict |
| PXK\_Combat · 21 | otherwise | stop\_timer "cleaver" • stop\_timer "rage" • stop\_timer "check" • depop\_all 298044 • depop\_all 298043 • depop\_all 298042 • depop\_all 298041 • spawn2 Pixtt\_Xxeric\_Kex · 298039, 0, 0, 151, -162, -6, 385 • depop • signal zone\_status · 298223, 2 |
| PXK\_Hp · 46 | e.hp\_event == 90 | [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L49) Xxeric, becomes, begins, behind, sealed, force • signal zone\_status · 298223, 1 • CastedSpellFinished 4729, NPC.HateRandom • set\_timer "cleaver", 120 \* 1000 • set\_timer "check", 1 \* 1000 • set\_next\_hp\_event 70 |
| PXK\_Hp · 62 | e.hp\_event == 70 | [L63 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L63) sacrificing, thickened, channels, thickens, growing · conflict • set\_timer "cleaver", 90 \* 1000 • set\_next\_hp\_event 50 |
| PXK\_Hp · 72 | e.hp\_event == 50 | [L73 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L73) Raising, Xxeric, Prepare, Mata, Muram, afterlife, yourself, reality, battle, hounds • CastedSpellFinished 4728, NPC.HateRandom • set\_timer "cleaver", 60 \* 1000 • set\_timer "rage", 60 \* 1000 • spawn2 an\_ukun\_juxtapincer · 298044, 0, 0, 151, -113, -6.87, 314 • spawn2 an\_ukun\_lifebleeder · 298043, 0, 0, 151, -218, -6.87, 450 • spawn2 an\_ukun\_manasipper · 298042, 0, 0, 81, -113, -6.87, 194 • spawn2 an\_ukun\_ragehound · 298041, 0, 0, 81, -218, -6.87, 40 • set\_next\_hp\_event 30 |
| PXK\_Hp · 85 | e.hp\_event == 30 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L89) However, Witness, Ixt, Berserker, fighting, infidels, tenacity, commend, playing • set\_timer "cleaver", 30 \* 1000 • set\_next\_hp\_event 10 |
| PXK\_Hp · 93 | e.hp\_event == 10 | [L100 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L100) Xxeric's, Focusing, uncontrollable, strength, recover, begins, defeat · request, hunt, conflict • CastSpell 3230, NPC.ID • SetHP NPC.MaxHP\*0.40 |
| PXK\_Timer · 105 | e.timer == "cleaver" | CastedSpellFinished 4729, NPC.HateRandom |
| PXK\_Timer · 107 | e.timer == "rage" | CastedSpellFinished 4728, NPC.HateRandom |
| callback 114 · 109>115 | e.timer == "check" → ent:IsClient() and ent.X \< 49 or ent.Y \< -243 or ent.Y \> -86 or ent.X \> 195 | [L119 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L119) Pixtt, Xxeric, Kex, consequence, enter, halls, says · question • MovePCInstance 298, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| PXK\_Juxtapincer\_Death · 127 | juxtapincer \< 3 | [L130 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L130) reformed, bones, flesh, magic, dark • spawn2 an\_ukun\_juxtapincer · 298044, 0, 0, 151, -113, -6.87, 314 |
| PXK\_Lifebleeder\_Death · 135 | lifebleeder \< 3 | [L138 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L138) reformed, bones, flesh, magic, dark • spawn2 an\_ukun\_lifebleeder · 298043, 0, 0, 151, -218, -6.87, 450 |
| PXK\_Manasipper\_Death · 143 | manasipper \< 3 | [L146 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L146) reformed, bones, flesh, magic, dark • spawn2 an\_ukun\_manasipper · 298042, 0, 0, 81, -113, -6.87, 194 |
| PXK\_Ragehound\_Death · 151 | ragehound \< 3 | [L154 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/pxk.lua#L154) reformed, bones, flesh, magic, dark • spawn2 an\_ukun\_ragehound · 298041, 0, 0, 81, -218, -6.87, 40 |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.spawn 298039 PXK\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.combat 298039 PXK\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.hp 298039 PXK\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.timer 298039 PXK\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.death\_complete 298044 PXK\_Juxtapincer\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.death\_complete 298043 PXK\_Lifebleeder\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.death\_complete 298042 PXK\_Manasipper\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.death\_complete 298041 PXK\_Ragehound\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'pxk' Event.death\_complete 298039 PXK\_Death |
| event\_encounter\_unload · - | — | depop\_all 298044 |
| event\_encounter\_unload · - | — | depop\_all 298043 |
| event\_encounter\_unload · - | — | depop\_all 298042 |
| event\_encounter\_unload · - | — | depop\_all 298041 |
| event\_encounter\_unload · - | — | depop\_all 298039 |

## I01546

**queen** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/queen.lua)

NPC candidates 334049, 334048, 334047, 334045, 334043, 334044, 334046, 334085, 334086

**Inputs** · e.self:GetY() / client:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box -250, -793, -160, 580 |
| file · - | — | ellipse ellipse 206, -533, 210, 108 |
| CheckLeash · 49 | not leash\_box:contains(NPC.X, NPC.Y) | SetHP NPC.MaxHP |
| PortalAdds · 58 | id \> 0 | spawn2 id, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334042, 0, 0, -10.410000, -460.600006, 301.529999, 204.399994 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334116, 0, 0, 20.139999, -448.910004, 301.519989, 211.199996 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334117, 0, 0, 360.079987, -437.690002, 301.519989, 293.200012 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334118, 0, 0, 433, -467, 301.437286, 305.5 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334119, 0, 0, 401.299988, -446.410004, 301.529999, 302.399994 |
| CheckPortals · - | — | unique\_spawn a\_crystalline\_portal · 334120, 0, 0, 46, -439, 305, 208 |
| QueenSpawn · - | — | unique\_spawn #Princess\_Zulaqua · 334048, 0, 0, 25, -725, 308.750000, 0 |
| QueenSpawn · - | — | unique\_spawn #Princess\_Yelnia · 334047, 0, 0, 64.239998, -725.890015, 301.559998, 511.200012 |
| QueenSpawn · - | — | unique\_spawn #Princess\_Quellon · 334045, 0, 0, 310.910004, -726.130005, 301.464203, 0 |
| QueenSpawn · - | — | unique\_spawn #Princess\_Puja · 334043, 0, 0, 387.399994, -727.260010, 301.464233, 0 |
| QueenSpawn · - | — | unique\_spawn #Princess\_Lana · 334044, 0, 0, 348.929993, -726.700012, 301.464233, 0 |
| QueenSpawn · - | — | unique\_spawn #Princess\_Kira · 334046, 0, 0, 101.529999, -725.630005, 301.464203, 1.5 |
| QueenSpawn · - | — | set\_timer "tether", 6 \* 1000 |
| QueenSpawn · - | — | CheckPortals CheckPortals |
| QueenTimer · 93 | e.timer == "tether" | CheckLeash CheckLeash e |
| QueenTimer · 95>96 | e.timer == "portals" → NPC:IsEngaged() | set\_timer "portals", math.random(40,60) \* 1000 • spawn2 a\_fire\_construct · 334086, 0, 0, portal.X, portal.Y, portal.Z, portal.Heading |
| QueenTimer · 95>100 | e.timer == "portals" → otherwise | stop\_timer "portals" |
| QueenCombat · 108>109 | e.joined → not timerstate\[NPC.ID\] | set\_timer "portals", 5 \* 1000 |
| PrincessSpawn · - | — | set\_timer "tether", 6 \* 1000 |
| PrincessTimer · 128 | e.timer == "tether" | CheckLeash CheckLeash e |
| PrincessTimer · 130>131 | e.timer == "portals" → NPC:IsEngaged() | set\_timer "portals", math.random(40,60) \* 1000 • PortalAdds PortalAdds portals\[NPC.NPCTypeID\] |
| PrincessTimer · 130>134 | e.timer == "portals" → otherwise | stop\_timer "portals" |
| PrincessTimer · 138>141 | e.timer == "aggro" → client.valid and boundary:contains(client.X, client.Y) | AddToHateList client, 1 |
| PrincessTimer · 148>149>153 | e.timer == "hatelink" → NPC.NPCTypeID == 334043 or NPC.NPCTypeID == 334044 or NPC.NPCTypeID == 334045 → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 334043 or npc.NPCTypeID == 334044 or npc.NPCTypeID == 334045 or npc.NPCTypeID == 334085) | AddToHateList NPC.HateRandom, 1 |
| PrincessTimer · 148>157>161 | e.timer == "hatelink" → NPC.NPCTypeID == 334048 or NPC.NPCTypeID == 334047 or NPC.NPCTypeID == 334046 → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 334048 or npc.NPCTypeID == 334047 or npc.NPCTypeID == 334046 or npc.NPCTypeID == 334085) | AddToHateList NPC.HateRandom, 1 |
| PrincessCombat · 170>171 | e.joined → not timerstate\[NPC.ID\] | set\_timer "portals", 5 \* 1000 |
| PrincessCombat · 170 | e.joined | stop\_timer "aggro" • set\_timer "hatelink", 4 \* 1000 |
| PrincessCombat · 178>179 | otherwise → add\_sequence == 1 | set\_timer "aggro", 5 \* 1000 |
| PrincessCombat · 178 | otherwise | stop\_timer "hatelink" |
| PrincessSignal · - | — | set\_timer "aggro", 5 \* 1000 |
| PrincessDeath · 200 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334048) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334047) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334046) | signal #Princess\_Puja · 334043, 1 • signal #Princess\_Lana · 334044, 1 • signal #Princess\_Quellon · 334045, 1 |
| PrincessDeath · 214 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334043) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334044) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334045) | signal #Princess\_Zulaqua · 334048, 1 • signal #Princess\_Yelnia · 334047, 1 • signal #Princess\_Kira · 334046, 1 |
| ChimeraSpawn · - | — | set\_timer "depop", 270000 |
| ChimeraCombat · 237 | e.joined | stop\_timer "depop" |
| ChimeraCombat · 239 | otherwise | set\_timer "depop", 270 \* 1000 |
| ChimeraTimer · 246 | e.timer == "depop" | depop |
| BombSpawn · 252 | queen ~= nil | MoveTo queen.X, queen.Y, queen.Z, 0, true |
| BombSpawn · - | — | set\_timer "check\_dist", 2 \* 1000 |
| AddTimer · 261 | e.timer == "depop" | depop |
| AddTimer · 263>265 | e.timer == "check\_dist" → bombstate\[NPC.ID\] == 0 and queen ~= nil | MoveTo queen.X, queen.Y, queen.Z, 0, true |
| AddTimer · 263>265>268>270 | e.timer == "check\_dist" → bombstate\[NPC.ID\] == 0 and queen ~= nil → DistanceToWaypoint(NPC) \<= 10 → client.valid | MoveTo client.X, client.Y, client.Z, 0, true |
| AddTimer · 263>265>268>274 | e.timer == "check\_dist" → bombstate\[NPC.ID\] == 0 and queen ~= nil → DistanceToWaypoint(NPC) \<= 10 → otherwise | CastSpell 5745, 0 • depop |
| AddTimer · 263>279>281 | e.timer == "check\_dist" → otherwise → target.valid | MoveTo target.X, target.Y, target.Z, 0, true |
| AddTimer · 263>279>281>283 | e.timer == "check\_dist" → otherwise → target.valid → DistanceToWaypoint(NPC) \<= 3 | CastSpell 5745, 0 • depop |
| AddTimer · 263>279>287 | e.timer == "check\_dist" → otherwise → otherwise | CastSpell 5745, 0 • depop |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334049 QueenSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334049 QueenTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334049 QueenCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.death\_complete 334049 QueenDeath |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334048 PrincessSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334047 PrincessSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334045 PrincessSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334043 PrincessSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334044 PrincessSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334046 PrincessSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334048 PrincessTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334047 PrincessTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334045 PrincessTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334043 PrincessTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334044 PrincessTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334046 PrincessTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334048 PrincessCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334047 PrincessCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334045 PrincessCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334043 PrincessCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334044 PrincessCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334046 PrincessCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.signal 334048 PrincessSignal |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.signal 334047 PrincessSignal |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.signal 334045 PrincessSignal |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.signal 334043 PrincessSignal |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.signal 334044 PrincessSignal |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.signal 334046 PrincessSignal |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.death\_complete 334048 PrincessDeath |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.death\_complete 334047 PrincessDeath |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.death\_complete 334045 PrincessDeath |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.death\_complete 334043 PrincessDeath |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.death\_complete 334044 PrincessDeath |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.death\_complete 334046 PrincessDeath |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334085 ChimeraSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.combat 334085 ChimeraCombat |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334085 ChimeraTimer |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.spawn 334086 BombSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "queen" Event.timer 334086 AddTimer |
| event\_encounter\_load · - | — | CheckPortals CheckPortals |

## I01547

**raiders** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/raiders.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| goblin\_combat · 40 | e.joined | set\_timer "check\_flee", 5000 |
| goblin\_combat · 43 | otherwise | stop\_timer "check\_flee" |
| goblin\_timer · 49 | e.timer == "check\_flee" | get\_nearest\_goblin get\_nearest\_goblin NPC, 75 |
| goblin\_timer · 49>52 | e.timer == "check\_flee" → goblins.aggro\_proximity\_count \< 2 and goblins.nearest | [L54 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/raiders.lua#L54) Fast, maniacally, cackles, cohorts, looking, catch · standing · variable • MoveTo goblins.nearest.x, goblins.nearest.y, goblins.nearest.z, 0, false |
| event\_encounter\_load · - | — | register\_npc\_event "raiders" Event.combat npc\_type\_id goblin\_combat |
| event\_encounter\_load · - | — | register\_npc\_event "raiders" Event.timer npc\_type\_id goblin\_timer |

## I01548

**ranger 1 5** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_1_5.lua)

NPC candidates 280084, 280089

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trenz\_Combat · 9 | e.joined | set\_timer "wave", 14\*1000 • set\_timer "adds", 10\*1000 • set\_timer "senvial", math.random(75,120)\*1000 |
| Trenz\_Timer · 18 | e.timer=="wave" | stop\_timer "wave" • set\_timer "wave", 20\*1000 • CastSpell 5812, NPC.HateTop.ID |
| Trenz\_Timer · 22 | e.timer=="senvial" | spawn2 Senvial\_of\_the\_Mist · 280089, 0, 0, NPC.X+15, NPC.Y+15, NPC.Z, NPC.Heading • stop\_timer "senvial" |
| Trenz\_Timer · 25 | e.timer=="adds" | spawn2 eq.ChooseRandom(280085,280086,280087,280088), 0, 0, NPC.X-15, NPC.Y-15, NPC.Z, NPC.Heading |
| Trenz\_Timer · 25>30 | e.timer=="adds" → npc.valid and (npc.NPCTypeID == 280085 or npc.NPCTypeID == 280086 or npc.NPCTypeID == 280087 or npc.NPCTypeID == 280088) | AddToHateList NPC.HateRandom, 1 |
| Senvial\_Say · 39>40 | qglobals\["ranger\_epic"\] ~= nil and qglobals\["ranger\_epic"\] == "2" and player:HasItem(62844) → e.message:findi("hail") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_1_5.lua#L41) Mine, far-seeing, carefully, commanded, foresight, blessing · request, gratitude · variable • SummonItem ? #62621 • set\_timer "depop", 8\*1000 |
| Senvial\_Say · 39>40>43 | qglobals\["ranger\_epic"\] ~= nil and qglobals\["ranger\_epic"\] == "2" and player:HasItem(62844) → e.message:findi("hail") → qglobals\["ranger\_natimbi\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "ranger\_natimbi\_chest", "1", 5, "F" |
| Senvial\_Spawn · - | — | set\_next\_hp\_event 10 |
| Senvial\_Timer · 57 | e.timer=="depop" | depop |
| Senvial\_Timer · 59>60 | e.timer=="checkstatus" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(280084) | [L61 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_1_5.lua#L61) elemental, struggles, maintain, position, becomes • stop\_timer "checkstatus" |
| Senvial\_HP · 73 | e.hp\_event == 10 | set\_timer "checkstatus", 7\*1000 |
| event\_encounter\_load · - | — | register\_npc\_event 'ranger\_1\_5' Event.timer 280084 Trenz\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'ranger\_1\_5' Event.combat 280084 Trenz\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'ranger\_1\_5' Event.say 280089 Senvial\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'ranger\_1\_5' Event.spawn 280089 Senvial\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'ranger\_1\_5' Event.hp 280089 Senvial\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'ranger\_1\_5' Event.timer 280089 Senvial\_Timer |

## I01549

**ranger 2 0** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua)

NPC candidates 334089, 334090, 334091, 334097, 334098, 334099, 334100, 334101, 334087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Craftmaster\_Spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| Craftmaster\_Combat · 6 | e.joined | set\_next\_hp\_event 70 • stop\_timer "depop" |
| Craftmaster\_Combat · 9 | otherwise | set\_timer "depop", 5\*60\*1000 |
| Craftmaster\_HP · 15 | e.hp\_event == 70 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua#L16) elemental, produces, shatters, attacks, crystal • [L17 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua#L17) Meet, Flamegore, Destroyer, Eliminate, servant • set\_next\_hp\_event 45 • AddToHateList NPC.HateRandom, 1 • spawn2 #Flamegore · 334089, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Craftmaster\_HP · 20 | e.hp\_event == 45 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua#L21) elemental, produces, shatters, attacks, crystal • [L22 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua#L22) Flamegore, Sizzle, extravagant, control, destroy, unleash, barely · hunt • set\_next\_hp\_event 20 • AddToHateList NPC.HateRandom, 1 • spawn2 #Sizzle · 334090, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Craftmaster\_HP · 25 | e.hp\_event == 20 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua#L26) elemental, produces, shatters, attacks, crystal • [L27 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua#L27) Hotspot, choice, forth, leave · standing • set\_next\_hp\_event 10 • AddToHateList NPC.HateRandom, 1 • spawn2 #Hotspot · 334091, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Craftmaster\_HP · 30>33 | e.hp\_event == 10 → npc.valid and (npc.NPCTypeID == 334097 or npc.NPCTypeID == 334098 or npc.NPCTypeID == 334099 or npc.NPCTypeID == 334100 or npc.NPCTypeID == 334101) | SetHP new\_hp • set\_next\_hp\_event 10 |
| Craftmaster\_Timer · 46 | e.timer=="depop" | depop\_all 334089 • depop\_all 334091 • depop\_all 334097 • depop\_all 334098 • depop\_all 334099 • depop\_all 334100 • depop\_all 334101 • depop |
| ElementalCombat · 59 | e.joined | set\_timer "blameless", math.random(1, 15)\*1000 • set\_timer "heatwave", math.random(3, 7)\*1000 |
| ElementalCombat · 62 | otherwise | stop\_timer "blameless" • stop\_timer "heatwave" |
| ElementalTimer · 69 | e.timer=="blameless" | CastSpell 3230, NPC.Target.ID • set\_timer "blameless", 10\*1000 |
| ElementalTimer · 72 | e.timer=="heatwave" | CastSpell 5816, NPC.Target.ID • set\_timer "heatwave", 20\*1000 |
| HotspotDeath · - | — | [L79 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ranger_2_0.lua#L79) completely, elementals, flares, small, dies |
| HotspotDeath · - | — | spawn2 #Flareup · 334097, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading |
| HotspotDeath · - | — | spawn2 #Flametop · 334098, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading |
| HotspotDeath · - | — | spawn2 #Cinder · 334099, 0, 0, NPC.X, NPC.Y+5, NPC.Z, NPC.Heading |
| HotspotDeath · - | — | spawn2 #Coal · 334100, 0, 0, NPC.X, NPC.Y-5, NPC.Z, NPC.Heading |
| HotspotDeath · - | — | spawn2 #Burnscar · 334101, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334089 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334090 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334091 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334097 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334098 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334099 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334100 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334101 ElementalTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334089 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334090 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334091 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334097 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334098 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334099 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334100 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334101 ElementalCombat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.death\_complete 334091 HotspotDeath |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.spawn 334087 Craftmaster\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.combat 334087 Craftmaster\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.hp 334087 Craftmaster\_HP |
| event\_encounter\_load · - | — | register\_npc\_event "ranger\_2\_0" Event.timer 334087 Craftmaster\_Timer |

## I01550

**redwing** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/redwing.lua)

NPC candidates 300043, 300101, 300103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnShadows · - | — | spawn2 Pyrique\`s\_Shadow · id, 0, 0, locs\[i\]\[1\], locs\[i\]\[2\], locs\[i\]\[3\], locs\[i\]\[4\] |
| Redwing\_Spawn · - | — | set\_next\_hp\_event 80 |
| Redwing\_Hp · - | — | [L51 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/redwing.lua#L51) identical, shimmers, shadows, laughs, splits |
| Redwing\_Hp · - | — | depop\_with\_timer |
| Redwing\_Hp · - | — | SpawnShadows SpawnShadows |
| RealS\_Spawn · - | — | set\_timer "check\_hp", 40000 |
| RealS\_Spawn · - | — | set\_timer "depop", 300000 |
| RealS\_Timer · 62 | e.timer == "check\_hp" | depop\_all 300102 • stop\_timer e.timer |
| RealS\_Timer · 62>64 | e.timer == "check\_hp" → NPC.HPRatio \<= 90 | [L66 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/redwing.lua#L66) duplicates, backward, staggers, shadowy, fade · standing |
| RealS\_Timer · 62>64>67 | e.timer == "check\_hp" → NPC.HPRatio \<= 90 → shadow\_counters == 0 | depop • spawn2 #Pyrique\_Redwing · 300103, 0, 0, 729, 11, 130, 424 |
| RealS\_Timer · 62>64>70 | e.timer == "check\_hp" → NPC.HPRatio \<= 90 → otherwise | depop • SpawnShadows SpawnShadows |
| RealS\_Timer · 62>74 | e.timer == "check\_hp" → otherwise | [L75 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/redwing.lua#L75) feminine, shadows, shimmer, laughs, reform • depop • SpawnShadows SpawnShadows |
| RealS\_Timer · 80>81 | e.timer == "depop" → not NPC:IsEngaged() | depop\_all 300102 • stop\_timer e.timer • depop |
| RealS\_Death · - | — | spawn2 #Pyrique\_Redwing · 300103, 0, 0, 729, 11, 130, 424 |
| RealR\_Spawn · - | — | set\_timer "depop", 300000 |
| RealR\_Timer · 100>101 | e.timer == "depop" → not NPC:IsEngaged() | stop\_timer e.timer • depop |
| event\_encounter\_load · - | — | register\_npc\_event 'redwing' Event.spawn 300043 Redwing\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'redwing' Event.hp 300043 Redwing\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'redwing' Event.spawn 300101 RealS\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'redwing' Event.timer 300101 RealS\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'redwing' Event.death\_complete 300101 RealS\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'redwing' Event.spawn 300103 RealR\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'redwing' Event.timer 300103 RealR\_Timer |

## I01551

**ring war** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua)

NPC candidates 118173, 118167, 118166, 118130, 118120, 118158, 118145, 118169, 118172, 118171, 118170, 118168

**Inputs** · end / start

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 1, 1 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 2, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 3, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 4, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 5, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 6, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 7, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 8, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 9, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 10, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 11, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 12, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 13, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 14, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 15, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 16, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 17, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 18, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 19, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 20, 0 |
| Stop\_Event · - | — | spawn\_condition "greatdivide", 0, 21, 0 |
| Master\_Spawn · - | — | Stop\_Event Stop\_Event |
| Start\_Event · - | — | spawn\_condition "greatdivide", 0, 1, 0 |
| Start\_Event · - | — | spawn\_condition "greatdivide", 0, 2, 1 |
| Start\_Event · - | — | signal ringtenmaster · 118173, 1 |
| Start\_Event · - | — | spawn2 Churn\_the\_Axeman · 118169, 0, 0, -44, -792, 51, 230 |
| Start\_Event · - | — | spawn2 Kargin\_the\_Archer · 118172, 0, 0, -37, -788, 51, 230 |
| Start\_Event · - | — | spawn2 Corbin\_Blackwell · 118171, 0, 0, -27, -788, 51, 230 |
| Start\_Event · - | — | spawn2 Dobbin\_Crossaxe · 118170, 0, 0, -17, -788, 51, 230 |
| Start\_Event · - | — | spawn2 Garadain\_Glacierbane · 118168, 0, 0, -7, -788, 51, 230 |
| Zrelik\_Say · 81>82 | player:Admin() \>= 80 and player.GM → e.message:findi('end') | Stop\_Event Stop\_Event • depop\_all 118169 • depop\_all 118171 • depop\_all 118172 • depop\_all 118170 • depop\_all 118168 |
| Zrelik\_Say · 81>91 | player:Admin() \>= 80 and player.GM → e.message:findi('start') | Start\_Event Start\_Event |
| Master\_Signal · 100 | e.signal == 1 | spawn\_condition "greatdivide", 0, 3, 1 |
| Master\_Signal · 103 | e.signal == 2 | stop\_timer 'wave\_cooldown' • set\_timer 'wave\_cooldown', wave\_cooldown\_time |
| Master\_Timer · 113 | e.timer == 'wave\_cooldown' | stop\_timer e.timer • spawn\_condition "greatdivide", 0, current\_spawn\_condition, 1 |
| Seneschal\_Spawn · - | — | [L123 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L123) Thurgadin, Kromrif, offensive, citizens, marching, towards, danger · request, warning |
| Seneschal\_Spawn · - | — | [L125 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L125) Dain, Frostreaver, Fourth, Coldain, Children, immediately, travellers, unseasoned, authority, disabled · conflict |
| Seneschal\_Spawn · - | — | [L127 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L127) Hero, Dain, alongside, outlander, endeavor, newcomer, soldiers · request, gratitude |
| Seneschal\_Spawn · - | — | [L129 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L129) Brell, Nor, Colin, Dain, Through, slaughtered, forefather, centuries, sacrifice, heathens |
| Seneschal\_Spawn · - | — | [L131 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L131) Kromrif, Coldain, Brell, shackled, together, promise, beasts, better · standing, conflict, question |
| Seneschal\_Spawn · - | — | [L133 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L133) positions, troops |
| Seneschal\_Death · - | — | Stop\_Event Stop\_Event |
| Seneschal\_Death · - | — | [L142 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L142) Grand, Citadel, Thurgadin, Kromrif, defending, overrun, failed, forces, oldest |
| Seneschal\_Death · - | — | depop\_all 118169 |
| Seneschal\_Death · - | — | depop\_all 118171 |
| Seneschal\_Death · - | — | depop\_all 118172 |
| Seneschal\_Death · - | — | depop\_all 118170 |
| Seneschal\_Death · - | — | depop\_all 118168 |
| WaveMaster\_Death · - | — | signal ringtenmaster · 118173, 2 |
| Narandi\_Spawn · - | — | [L159 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L159) defeated, soldiers, dwarven, filthy, rabble |
| Narandi\_Death · - | — | [L163 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L163) Age, Dwarf, Glorious, Kromrif, continues, surprise, victory |
| Narandi\_Death · - | — | Stop\_Event Stop\_Event |
| Churn\_Trade · 173 | Shorn Head of Narandi #1741 | [L177 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L177) Narandi, Thurgadin, Honor, praises, battle, crown, grace, halls • SummonItem Shorn Head of Narandi #1741 • SummonItem Crown of Narandi #1746 • Depop |
| Churn\_Trade · - | — | return\_items NPC, player, e.trade |
| Kargin\_Trade · 190 | Shorn Head of Narandi #1741 | [L194 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L194) Bastard, Hope, dismembered, knocking, brother, killed, socket • SummonItem Shorn Head of Narandi #1741 • SummonItem Eye of Narandi #1745 • Depop |
| Kargin\_Trade · - | — | return\_items NPC, player, e.trade |
| Corbin\_Trade · 207 | Shorn Head of Narandi #1741 | [L211 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L211) Narandi's, Hmm, earring, glowing, special, unhooks, earned · gratitude · variable • SummonItem Shorn Head of Narandi #1741 • SummonItem Earring of the Frozen Skull #1744 • Depop |
| Corbin\_Trade · - | — | return\_items NPC, player, e.trade |
| Dobbin\_Trade · 224 | Shorn Head of Narandi #1741 | [L228 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L228) Selia, Rather, New, Tanaan, collectively, enchantments, comprising, confidence, crusaders · greeting · variable • SummonItem Shorn Head of Narandi #1741 • SummonItem Faceguard of Bentos the Hero #1743 • Depop |
| Dobbin\_Trade · - | — | return\_items NPC, player, e.trade |
| Garadain\_Trade · 241 | Shorn Head of Narandi #1741 | [L245 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ring_war.lua#L245) Congratulations, Brell, Farewell, couldn't, friends, protect, removes, returns · variable • SummonItem Shorn Head of Narandi #1741 • SummonItem Choker of the Wretched #1742 • Depop |
| Garadain\_Trade · - | — | return\_items NPC, player, e.trade |
| Zrelik\_Trade · 255 | Orders of engagement #18511 | Start\_Event Start\_Event |
| Zrelik\_Trade · - | — | return\_items NPC, player, e.trade |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.spawn 118173 Master\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.signal 118173 Master\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.timer 118173 Master\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.say 118167 Zrelik\_Say |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.trade 118167 Zrelik\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.spawn 118166 Seneschal\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.death\_complete 118166 Seneschal\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.death\_complete 118130 WaveMaster\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.death\_complete 118120 WaveMaster\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.death\_complete 118158 WaveMaster\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.death\_complete 118145 Narandi\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.spawn 118145 Narandi\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.trade 118169 Churn\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.trade 118172 Kargin\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.trade 118171 Corbin\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.trade 118170 Dobbin\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event 'ring\_war' Event.trade 118168 Garadain\_Trade |
| event\_encounter\_unload · - | — | Stop\_Event Stop\_Event |

## I01464

**Rings** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Rings.lua)

NPC candidates 218032, 218030, 218031, 218033, 218121, 218089, 218079, 218072, 218129, 218049, 218029, 218076, 218118, 218119, 218120, 218013, 218084, 218125, 218070, 218124, 218042, 218130, 218050, 218123, 218022, 218064, 218045, 218096, 218122, 218127, 218019, 218040, 218058, 218128, 218053

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box |
| Rock\_Death · 112 | rock\_dead == 2 | spawn2 A\_Stone\_Fortification · 218072, 0, 0, -597.67, -238.85, 85.75, 0.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -610.87, -239.87, 85.75, 1.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -622.58, -239.63, 85.75, 1.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -633.35, -239.09, 85.75, 5.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -627.90, -229.66, 85.75, 1.8 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -617.99, -228.00, 85.75, 1.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -607.09, -227.60, 85.75, 6.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -610.82, -218.26, 85.75, 1.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -621.35, -220.99, 85.75, 511.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -614.37, -213.40, 85.75, 1.0 |
| Boulder\_Death · 130 | boulder\_dead == 2 | spawn2 A\_Stone\_Fortification · 218072, 0, 0, -632.96, -286.16, 85.75, 258.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -624.01, -286.51, 85.75, 256.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -611.21, -285.47, 85.75, 257.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -598.59, -285.46, 85.75, 258.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -604.75, -293.35, 85.75, 258.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -619.32, -295.48, 85.75, 256.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -629.24, -295.47, 85.75, 258.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -623.82, -303.16, 85.75, 260.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -615.76, -303.35, 85.75, 257.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -622.79, -307.56, 85.75, 255.3 |
| Crumbling\_Death · 148 | crumbling\_dead == 2 | spawn2 A\_Stone\_Fortification · 218072, 0, 0, -640.19, -244.11, 85.75, 386.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -640.40, -253.81, 85.75, 386.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -639.98, -264.83, 85.75, 388.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -639.67, -279.41, 85.75, 388.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -649.83, -279.38, 85.75, 386.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -649.83, -264.92, 85.75, 389.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -649.63, -255.97, 85.75, 384.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -649.62, -245.00, 85.75, 385.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -656.50, -245.00, 85.75, 384.5 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -656.48, -254.18, 85.75, 385.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -655.70, -263.76, 85.75, 384.8 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -655.76, -279.63, 85.75, 385.0 |
| Thrower\_Death · 168 | thrower\_dead == 2 | spawn2 A\_Stone\_Fortification · 218072, 0, 0, -592.13, -278.78, 85.75, 128.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -591.91, -266.20, 85.75, 127.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -591.75, -253.29, 85.75, 129.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -591.81, -244.42, 85.75, 130.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -584.14, -244.52, 85.75, 129.8 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -583.40, -255.27, 85.75, 127.8 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -583.40, -264.16, 85.75, 128.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -583.10, -279.72, 85.75, 129.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -574.32, -280.04, 85.75, 130.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -575.21, -271.35, 85.75, 132.0 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -575.24, -260.60, 85.75, 130.3 • spawn2 A\_Stone\_Fortification · 218072, 0, 0, -574.49, -245.75, 85.75, 128.8 |
| Stone\_Death · 191 | stone\_dead == 44 | depop\_with\_timer 218029 • spawn2 A\_Mound\_of\_Rubble · 218076, 0, 0, -588.14, -236.93, 85.75, 3.3 • spawn2 A\_Mound\_of\_Rubble · 218118, 0, 0, -642.33, -236.64, 85.75, 387.8 • spawn2 A\_Mound\_of\_Rubble · 218119, 0, 0, -640.72, -287.26, 85.75, 256.5 • spawn2 A\_Mound\_of\_Rubble · 218120, 0, 0, -589.11, -287.21, 85.75, 129.5 |
| Rubble\_Combat · 205 | e.joined | set\_next\_hp\_event 20 |
| Rubbletwo\_Combat · 211 | e.joined | set\_next\_hp\_event 20 |
| Rubblethree\_Combat · 217 | e.joined | set\_next\_hp\_event 20 |
| Rubblefour\_Combat · 223 | e.joined | set\_next\_hp\_event 20 |
| Rubble\_HP · 229 | e.hp\_event == 20 | SetHP NPC.MaxHP • MoveTo -588.14, -236.93, 85.75, 3.3, true |
| Rubble\_HP · 241 | rubble\_done == 4 | [L242 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Rings.lua#L242) Rock, Monstrosity, mounds, reform, rubble • depop\_all 218076 • depop\_all 218118 • depop\_all 218119 • depop\_all 218120 • AddToHateList NPC.Target, 1 • spawn2 #A\_Rock\_Monstrosity · 218089, 0, 0, -614.11, -263.43, 89.75, 45.8 |
| Rubbletwo\_HP · 252 | e.hp\_event == 20 | SetHP NPC.MaxHP • MoveTo -642.33, -236.64, 85.75, 387.8, true |
| Rubbletwo\_HP · 264 | rubble\_done == 4 | [L265 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Rings.lua#L265) Rock, Monstrosity, mounds, reform, rubble • depop\_all 218076 • depop\_all 218118 • depop\_all 218119 • depop\_all 218120 • AddToHateList NPC.Target, 1 • spawn2 #A\_Rock\_Monstrosity · 218089, 0, 0, -614.11, -263.43, 89.75, 45.8 |
| Rubblethree\_HP · 275 | e.hp\_event == 20 | SetHP NPC.MaxHP • MoveTo -640.72, -287.26, 85.75, 256.5, true |
| Rubblethree\_HP · 287 | rubble\_done == 4 | [L288 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Rings.lua#L288) Rock, Monstrosity, mounds, reform, rubble • depop\_all 218076 • depop\_all 218118 • depop\_all 218119 • depop\_all 218120 • AddToHateList NPC.Target, 1 • spawn2 #A\_Rock\_Monstrosity · 218089, 0, 0, -614.11, -263.43, 89.75, 45.8 |
| Rubblefour\_HP · 298 | e.hp\_event == 20 | SetHP NPC.MaxHP • MoveTo -589.11, -287.21, 85.75, 129.5, true |
| Rubblefour\_HP · 310 | rubble\_done == 4 | [L311 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/Rings.lua#L311) Rock, Monstrosity, mounds, reform, rubble • depop\_all 218076 • depop\_all 218118 • depop\_all 218119 • depop\_all 218120 • AddToHateList NPC.Target, 1 • spawn2 #A\_Rock\_Monstrosity · 218089, 0, 0, -614.11, -263.43, 89.75, 45.8 |
| Rubble\_Death · - | — | depop 218076 |
| Rubble\_Death · - | — | depop 218118 |
| Rubble\_Death · - | — | depop 218119 |
| Rubble\_Death · - | — | depop 218120 |
| Monstrosity\_Death · - | — | spawn2 Peregrin\_Rockskull · 218049, 0, 0, -631.84, -277.58, 89.75, 64.3 |
| Monstrosity\_Death · - | — | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -545.32, -331.85, 85.75, 448.3 |
| Monstrosity\_Death · - | — | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -544.83, -189.64, 85.75, 327.5 |
| Monstrosity\_Death · - | — | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.25, -188.92, 85.75, 196.0 |
| Monstrosity\_Death · - | — | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.83, -336.55, 85.75, 67.5 |
| Pereginspawnone\_Spawn · - | — | set\_timer "FD", 3000 |
| Pereginspawnone\_Timer · 353 | e.timer == "FD" | stop\_timer 'FD' • SetAppearance 3 |
| Placeholder\_Spawn · - | — | depop 218049 |
| Placeholder\_Spawn · - | — | depop 218121 |
| Placeholder\_Spawn · - | — | depop\_all 218079 |
| Placeholder\_Spawn · - | — | depop 218076 |
| Placeholder\_Spawn · - | — | depop 218118 |
| Placeholder\_Spawn · - | — | depop 218119 |
| Placeholder\_Spawn · - | — | depop 218120 |
| Placeholder\_Spawn · - | — | depop\_all 218072 |
| Placeholder\_Spawn · - | — | depop 218129 |
| Heap\_Death · 386 | heap\_dead == 4 | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -545.32, -331.85, 85.75, 448.3 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -544.83, -189.64, 85.75, 327.5 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.25, -188.92, 85.75, 196.0 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.83, -336.55, 85.75, 67.5 |
| Heap\_Death · 392 | heap\_dead == 8 | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -545.32, -331.85, 85.75, 448.3 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -544.83, -189.64, 85.75, 327.5 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.25, -188.92, 85.75, 196.0 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.83, -336.55, 85.75, 67.5 |
| Heap\_Death · 398 | heap\_dead == 12 | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -545.32, -331.85, 85.75, 448.3 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -544.83, -189.64, 85.75, 327.5 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.25, -188.92, 85.75, 196.0 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.83, -336.55, 85.75, 67.5 |
| Heap\_Death · 404 | heap\_dead == 16 | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -545.32, -331.85, 85.75, 448.3 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -544.83, -189.64, 85.75, 327.5 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.25, -188.92, 85.75, 196.0 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.83, -336.55, 85.75, 67.5 |
| Heap\_Death · 410 | heap\_dead == 20 | AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -545.32, -331.85, 85.75, 448.3 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -544.83, -189.64, 85.75, 327.5 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.25, -188.92, 85.75, 196.0 • AddToHateList NPC.Target, 1 • spawn2 A\_Stone\_Heap · 218079, 0, 0, -689.83, -336.55, 85.75, 67.5 |
| Heap\_Death · 416 | heap\_dead == 24 and el:IsMobSpawnedByNpcTypeID(218092) | depop\_all 218049 • depop\_with\_timer 218092 • spawn2 Peregrin\_Rockskull · 218121, 0, 0, -631.84, -277.58, 89.75, 64.3 |
| Heap\_Death · 422 | heap\_dead == 24 and not el:IsMobSpawnedByNpcTypeID(218092) | depop\_all 218049 • spawn2 An\_Encrusted\_Dirt\_Cloud · 218129, 0, 0, -631.84, -277.58, 89.75, 64.3 |
| Peregin\_Combat · 430 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Peregin\_Combat · 433 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Peregin\_Death · 456 | stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| Encrusted\_Combat · 475 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Encrusted\_Combat · 478 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Encrusted\_Death · 499 | stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| UntargSludge\_Spawn · - | — | depop\_all 218130 |
| UntargSludge\_Spawn · - | — | depop\_all 218042 |
| UntargSludge\_Spawn · - | — | depop 218070 |
| UntargSludge\_Spawn · - | — | depop 218124 |
| UntargSludge\_Spawn · - | — | depop\_all 218037 |
| UntargSludge\_Spawn · - | — | depop\_all 218084 |
| UntargSludge\_Spawn · - | — | depop 218050 |
| UntargSludge\_Spawn · - | — | depop 218123 |
| Mudwalker\_Death · 534 | not el:IsMobSpawnedByNpcTypeID(218013) and el:IsMobSpawnedByNpcTypeID(218090) | depop\_with\_timer 218125 • spawn2 A\_Sludge\_Lurker · 218070, 0, 0, 339.58, 84.85, 71.75, 511.0 |
| Mudwalker\_Death · 537 | not el:IsMobSpawnedByNpcTypeID(218013) and not el:IsMobSpawnedByNpcTypeID(218090) | depop\_with\_timer 218125 • spawn2 A\_Sludge\_Lurker · 218124, 0, 0, 339.58, 84.85, 71.75, 511.0 |
| Sludgetwo\_Death · - | — | spawn2 A\_Filth\_Gorger · 218130, 0, 0, 303.93, 128.79, 71.75, 134.3 |
| Sludgetwo\_Death · - | — | spawn2 A\_Filth\_Gorger · 218130, 0, 0, 380.18, 130.47, 71.75, 266.5 |
| Sludgetwo\_Death · - | — | spawn2 A\_Filth\_Gorger · 218130, 0, 0, 381.84, 49.43, 71.75, 413.5 |
| Sludgetwo\_Death · - | — | spawn2 A\_Filth\_Gorger · 218130, 0, 0, 303.67, 49.65, 71.75, 61.5 |
| Gorgertwo\_Death · 552 | gorgertwo == 4 | spawn2 A\_Merciless\_Mudslinger · 218123, 0, 0, 339.24, 89.08, 71.75, 384.5 |
| Mudslinger\_Combat · 560 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Mudslinger\_Combat · 563 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Mudslinger\_HP · 570 | e.hp\_event == 50 | spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.07, 49.26, 71.75, 72.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 296.45, 54.74, 71.75, 63.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.72, 61.04, 71.75, 64.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 308.82, 57.42, 71.75, 59.5 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 313.58, 66.62, 71.75, 52.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 379.98, 143.95, 71.75, 319.8 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 371.99, 147.69, 71.75, 319.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 386.55, 136.56, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 377.39, 129.38, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 364.15, 131.53, 71.75, 315.5 • set\_next\_hp\_event 40 |
| Mudslinger\_HP · 582 | e.hp\_event == 40 | spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.07, 49.26, 71.75, 72.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 296.45, 54.74, 71.75, 63.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.72, 61.04, 71.75, 64.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 308.82, 57.42, 71.75, 59.5 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 313.58, 66.62, 71.75, 52.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 379.98, 143.95, 71.75, 319.8 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 371.99, 147.69, 71.75, 319.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 386.55, 136.56, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 377.39, 129.38, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 364.15, 131.53, 71.75, 315.5 • set\_next\_hp\_event 10 |
| Mudslinger\_HP · 594 | e.hp\_event == 10 | spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.07, 49.26, 71.75, 72.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 296.45, 54.74, 71.75, 63.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.72, 61.04, 71.75, 64.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 308.82, 57.42, 71.75, 59.5 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 313.58, 66.62, 71.75, 52.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 379.98, 143.95, 71.75, 319.8 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 371.99, 147.69, 71.75, 319.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 386.55, 136.56, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 377.39, 129.38, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 364.15, 131.53, 71.75, 315.5 |
| Mudslinger\_Death · - | — | stop\_timer 'mud\_box' |
| Mudslinger\_Death · 613 | stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| Sludge\_Spawn · - | — | set\_timer "mud\_box", 6000 |
| Sludge\_Spawn · - | — | SetHP NPC.MaxHP \* (Sludge\_hitpoints / 100.0) |
| Sludge\_Spawn · 634 | Sludge\_hitpoints == 100 | set\_next\_hp\_event 75 |
| Sludge\_Spawn · 636 | Sludge\_hitpoints == 75 | set\_next\_hp\_event 50 |
| Sludge\_Spawn · 638 | Sludge\_hitpoints == 50 | set\_next\_hp\_event 25 |
| Sludge\_Spawn · 640 | Sludge\_hitpoints == 25 | set\_next\_hp\_event 10 |
| Monstrous\_Spawn · - | — | set\_timer "mud\_box", 6000 |
| Monstrous\_Spawn · - | — | set\_next\_hp\_event 50 |
| Mudslinger\_Spawn · - | — | set\_timer "mud\_box", 6000 |
| Mudslinger\_Spawn · - | — | set\_next\_hp\_event 50 |
| Sludge\_HP · - | — | depop 218070 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 381.52, 127.78, 71.75, 258.8 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 355.95, 130.11, 71.75, 284.3 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 329.38, 129.46, 71.75, 257.0 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 304.61, 130.28, 71.75, 231.0 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 303.52, 104.01, 71.75, 207.5 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 304.38, 76.83, 71.75, 135.0 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 329.42, 74.09, 71.75, 56.0 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 355.95, 73.77, 71.75, 9.8 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 380.65, 75.42, 71.75, 498.5 |
| Sludge\_HP · - | — | spawn2 A\_Muck\_Mudlet · 218084, 0, 0, 382.95, 98.83, 71.75, 413.8 |
| Mudlet\_Death · 706 | mudlet\_death == 10 | spawn2 A\_Sludge\_Lurker · 218070, 0, 0, 339.58, 84.85, 71.75, 511.0 |
| Sludge\_Death · - | — | spawn2 A\_Filth\_Gorger · 218042, 0, 0, 303.93, 128.79, 71.75, 134.3 |
| Sludge\_Death · - | — | spawn2 A\_Filth\_Gorger · 218042, 0, 0, 380.18, 130.47, 71.75, 266.5 |
| Sludge\_Death · - | — | spawn2 A\_Filth\_Gorger · 218042, 0, 0, 381.84, 49.43, 71.75, 413.5 |
| Sludge\_Death · - | — | spawn2 A\_Filth\_Gorger · 218042, 0, 0, 303.67, 49.65, 71.75, 61.5 |
| Sludge\_Death · - | — | stop\_timer 'mud\_box' |
| Gorger\_Death · 723 | gorger\_dead == 4 | spawn2 A\_Monsterous\_Mudwalker · 218050, 0, 0, 339.20, 76.11, 71.75, 20.3 |
| Monstrous\_Combat · 729 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Monstrous\_Combat · 732 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Monstrous\_HP · 740 | e.hp\_event == 50 | spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.07, 49.26, 71.75, 72.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 296.45, 54.74, 71.75, 63.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.72, 61.04, 71.75, 64.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 308.82, 57.42, 71.75, 59.5 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 313.58, 66.62, 71.75, 52.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 379.98, 143.95, 71.75, 319.8 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 371.99, 147.69, 71.75, 319.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 386.55, 136.56, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 377.39, 129.38, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 364.15, 131.53, 71.75, 315.5 • set\_next\_hp\_event 40 |
| Monstrous\_HP · 752 | e.hp\_event == 40 | spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.07, 49.26, 71.75, 72.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 296.45, 54.74, 71.75, 63.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.72, 61.04, 71.75, 64.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 308.82, 57.42, 71.75, 59.5 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 313.58, 66.62, 71.75, 52.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 379.98, 143.95, 71.75, 319.8 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 371.99, 147.69, 71.75, 319.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 386.55, 136.56, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 377.39, 129.38, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 364.15, 131.53, 71.75, 315.5 • set\_next\_hp\_event 10 |
| Monstrous\_HP · 764 | e.hp\_event == 10 | spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.07, 49.26, 71.75, 72.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 296.45, 54.74, 71.75, 63.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 302.72, 61.04, 71.75, 64.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 308.82, 57.42, 71.75, 59.5 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 313.58, 66.62, 71.75, 52.0 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 379.98, 143.95, 71.75, 319.8 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 371.99, 147.69, 71.75, 319.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 386.55, 136.56, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 377.39, 129.38, 71.75, 316.3 • spawn2 A\_Muddite\_Mudling · 218037, 0, 0, 364.15, 131.53, 71.75, 315.5 |
| Monstrous\_Death · - | — | depop\_with\_timer 218090 |
| Monstrous\_Death · - | — | stop\_timer 'mud\_box' |
| Monstrous\_Death · 784 | stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| Dusty\_Spawn · - | — | depop\_all 218064 |
| Dusty\_Spawn · - | — | depop\_all 218122 |
| Dusty\_Spawn · - | — | depop\_all 218045 |
| Dusty\_Spawn · - | — | depop\_all 218061 |
| Dusty\_Spawn · - | — | depop 218096 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -250, 04.-1373.41, -34.25, 511 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -200.04, -1297.00, -40.55, 472.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -217.44, -1238.85, -42.13, 289.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -296.53, -1238.57, -41.95, 205.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -312.43, -1292.49, -39.75, 89.3 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -29.89, -714.25, 12.33, 263.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 43.08, -714.61, 11.75, 264.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 42.37, -685.50, 31.75, 260.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -32.22, -683.71, 31.75, 260.3 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -116.48, -598.69, 31.75, 390.3 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -117.19, -521.14, 31.75, 389.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -148.32, -523.52, 11.75, 388.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -148.06, -597.64, 12.23, 387.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -28.08, -407.61, 13.28, 0.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 41.71, -406.70, 12.42, 4.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -31.09, -437.54, 31.75, 3.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 43.23, -435.46, 31.75, 1.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 126.44, -522.99, 31.75, 130.3 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 127.82, -599.10, 31.75, 128.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 161.22, -596.43, 12.47, 134.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 159.26, -523.12, 11.75, 132.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 105.94, -599.41, 31.75, 384.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 107.98, -631.19, 31.75, 387.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 90.23, -663.51, 31.75, 509.3 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 46.31, -665.34, 31.75, 2.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -33.62, -663.61, 31.75, 1.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -78.24, -667.44, 31.75, 1.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -96.73, -630.52, 31.75, 134.3 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -98.16, -599.28, 31.75, 125.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -94.86, -522.43, 31.75, 125.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -97.43, -490.13, 31.75, 129.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -78.36, -456.75, 31.75, 255.3 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, -37.29, -456.79, 31.75, 256.0 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 46.84, -457.67, 31.75, 257.8 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 89.89, -455.10, 31.75, 257.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 110.92, -490.27, 31.75, 380.5 |
| Dusty\_Death · - | — | spawn2 A\_Dust\_Devotee · 218064, 0, 0, 108.52, -522.32, 31.75, 387.3 |
| Dusty\_Death · - | — | spawn2 Triumvirate\_of\_Soil · 218131, 0, 0, -32.37, -560.45, 31.75, 127.8 |
| Dusty\_Death · - | — | spawn2 Triumvirate\_of\_Soil · 218131, 0, 0, 24.07, -581.69, 31.75, 456.0 |
| Dusty\_Death · - | — | spawn2 Triumvirate\_of\_Soil · 218131, 0, 0, 25.65, -527.70, 31.75, 332.5 |
| Devotee\_Death · 860 | devotee\_death == 37 | depop\_all 218131 • spawn2 Triumvirate\_of\_Soil · 218045, 0, 0, -32.37, -560.45, 31.75, 127.8 • spawn2 Triumvirate\_of\_Soil · 218045, 0, 0, 24.07, -581.69, 31.75, 456.0 • spawn2 Triumvirate\_of\_Soil · 218045, 0, 0, 25.65, -527.70, 31.75, 332.5 |
| Soil\_Death · 873 | soil\_dead == 3 and el:IsMobSpawnedByNpcTypeID(218093) | spawn2 A\_Perfected\_Warder\_of\_Earth · 218096, 0, 0, 5.88, -583.60, 31.75, 1.0 • depop\_with\_timer 218093 |
| Soil\_Death · 877 | soil\_dead == 3 and not el:IsMobSpawnedByNpcTypeID(218093) | AddToHateList NPC.Target, 1 • spawn2 A\_Dust\_Follower · 218122, 0, 0, -32.37, -560.45, 31.75, 127.8 • AddToHateList NPC.Target, 1 • spawn2 A\_Dust\_Follower · 218122, 0, 0, 24.07, -581.69, 31.75, 456.0 • AddToHateList NPC.Target, 1 • spawn2 A\_Dust\_Follower · 218122, 0, 0, 25.65, -527.70, 31.75, 332.5 |
| Soil\_Combat · 886 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Soil\_Combat · 889 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Follower\_Death · 909>913 | follower\_dead == 3 → stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| Follower\_Spawn · - | — | set\_next\_hp\_event 80 |
| Follower\_Combat · 936 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Follower\_Combat · 939 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Follower\_HP · 957 | e.hp\_event == 80 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • set\_next\_hp\_event 60 |
| Follower\_HP · 963 | e.hp\_event == 60 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 50 |
| Follower\_HP · 970 | e.hp\_event == 50 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • set\_next\_hp\_event 40 |
| Follower\_HP · 976 | e.hp\_event == 40 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 5, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 35, NPC.Y + 10, NPC.Z, NPC.Heading |
| Warder\_Spawn · - | — | set\_next\_hp\_event 80 |
| Warder\_Combat · 993 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Warder\_Combat · 996 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Warder\_HP · 1013 | e.hp\_event == 80 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • set\_next\_hp\_event 60 |
| Warder\_HP · 1019 | e.hp\_event == 60 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 50 |
| Warder\_HP · 1026 | e.hp\_event == 50 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • set\_next\_hp\_event 40 |
| Warder\_HP · 1032 | e.hp\_event == 40 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 5, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 35, NPC.Y + 10, NPC.Z, NPC.Heading • set\_next\_hp\_event 30 |
| Warder\_HP · 1041 | e.hp\_event == 30 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 5, NPC.Z, NPC.Heading • set\_next\_hp\_event 5 |
| Warder\_HP · 1049 | e.hp\_event == 5 | spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 10, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 25, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y + 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 30, NPC.Y - 40, NPC.Z, NPC.Heading • spawn2 A\_Triumvirate\_Protector · 218061, 0, 0, NPC.X - 25, NPC.Y - 5, NPC.Z, NPC.Heading |
| Warder\_Death · 1062 | stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| Deruph\_Spawn · - | — | depop\_all 218040 |
| Deruph\_Spawn · - | — | depop 218128 |
| Deruph\_Spawn · - | — | depop 218058 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 447.24, -868.75, 37.75, 68.8 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 484.89, -872.28, 37.75, 510.8 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 521.35, -870.67, 37.75, 455.8 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 521.84, -831.45, 37.75, 387.0 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 523.63, -795.69, 37.75, 336.8 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 483.41, -793.68, 37.75, 258.8 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 446.91, -793.18, 37.75, 197.3 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 443.52, -834.30, 37.75, 130.8 |
| Deruph\_Spawn · - | — | spawn2 A\_Bloodthirsty\_Vegerog · 218126, 0, 0, 461.58, -855.27, 33.75, 67.0 |
| Deruph\_Spawn · - | — | spawn2 2181265, 0, 0, 509.08, -806.73, 33.75, 313.0 |
| Tainted\_Death · 1104 | tainted\_dead == 30 and el:IsMobSpawnedByNpcTypeID(218127) | depop\_with\_timer 218127 • depop\_all 218126 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 447.24, -868.75, 37.75, 68.8 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 484.89, -872.28, 37.75, 510.8 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 521.35, -870.67, 37.75, 455.8 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 521.84, -831.45, 37.75, 387.0 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 523.63, -795.69, 37.75, 336.8 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 483.41, -793.68, 37.75, 258.8 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 446.91, -793.18, 37.75, 197.3 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 443.52, -834.30, 37.75, 130.8 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 461.58, -855.27, 33.75, 67.0 • spawn2 A\_Bloodthirsty\_Vegerog · 218040, 0, 0, 509.08, -806.73, 33.75, 313.0 |
| Bloodthirsty\_Death · 1126 | bloodthirsty\_dead == 10 and el:IsMobSpawnedByNpcTypeID(218091) | spawn2 Derugoak\_Bloodwalker · 218058, 0, 0, 484.89, -835.89, 34.05, 9.3 • depop\_with\_timer 218091 |
| Bloodthirsty\_Death · 1131 | bloodthirsty\_dead == 10 and not el:IsMobSpawnedByNpcTypeID(218091) | spawn2 A\_Bloodsoaked\_Vegerog · 218128, 0, 0, 484.89, -835.89, 34.05, 9.3 |
| Deru\_Death · 1142 | stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| Deru\_Combat · 1160 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Deru\_Combat · 1163 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Bloodsoaked\_Combat · 1180 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Bloodsoaked\_Combat · 1183 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Bloodsoaked\_Death · 1203 | stone\_counter == 1 and vine\_counter == 1 and mud\_counter == 1 and dust\_counter == 1 and el:IsMobSpawnedByNpcTypeID(218094) | spawn2 A\_Mystical\_Arbitor\_of\_Earth · 218053, 0, 0, 1520.9, -2745.2, 6.1, 376.4 • depop\_with\_timer 218094 |
| Mystical\_Arbitorspawn · - | — | set\_timer "Mystical", 3600000 |
| Mystical\_Combat · 1225 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| Mystical\_Combat · 1228 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |
| Mystical\_Timer · 1236 | e.timer == "Mystical" | stop\_timer 'Mystical' • depop |
| Mystical\_Death · - | — | spawn2 A\_Planar\_Projection · 218068, 0, 0, 1562.11, -2741.93, 6.97, 386.5 |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218032 Rock\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218030 Boulder\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218031 Crumbling\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218033 Thrower\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218121 Peregin\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218121 Peregin\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218121 Peregin\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218089 Monstrosity\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218079 Heap\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218072 Stone\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218129 Encrusted\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218129 Encrusted\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218129 Encrusted\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218049 Pereginspawnone\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218029 Placeholder\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218049 Pereginspawnone\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218076 Rubble\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218076 Rubble\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218118 Rubble\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218119 Rubble\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218120 Rubble\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218118 Rubbletwo\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218119 Rubblethree\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218120 Rubblefour\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218076 Rubble\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218118 Rubbletwo\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218119 Rubblethree\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218120 Rubblefour\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218013 Mudwalker\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218084 Mudlet\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218125 UntargSludge\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218070 Sludge\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218070 Sludge\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218070 Sludge\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218070 Sludge\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218124 Sludgetwo\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218042 Gorger\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218130 Gorgertwo\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218050 Monstrous\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218050 Monstrous\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218050 Monstrous\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218050 Monstrous\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218050 Monstrous\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218123 Mudslinger\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218123 Mudslinger\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218123 Mudslinger\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218123 Mudslinger\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218123 Mudslinger\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218022 Dusty\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218022 Dusty\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218064 Devotee\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218045 Soil\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218045 Soil\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218045 Soil\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218096 Warder\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218096 Warder\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218096 Warder\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218096 Warder\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218096 Warder\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218122 Follower\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218122 Follower\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.hp 218122 Follower\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218122 Follower\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218122 Follower\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218127 Deruph\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218019 Tainted\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218040 Bloodthirsty\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218058 Deru\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218058 Deru\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218058 Deru\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218128 Bloodsoaked\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218128 Bloodsoaked\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218128 Bloodsoaked\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.spawn 218053 Mystical\_Arbitorspawn |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.timer 218053 Mystical\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.death\_complete 218053 Mystical\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'Rings' Event.combat 218053 Mystical\_Combat |

## I01552

**rival party** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rival_party.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_spawn · 3 | not player:IsPet() and player.X \>= 2000 and math.random() \<= 0.15 | AddItem ? #86005 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn\_zone 10 zone\_spawn |

## I01553

**rivals** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua)

NPC candidates 343565

**Inputs** · client:GetY() / hail / has been taken / promise / back / return the Tooth / artifact / continue / next

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| attack\_nearest\_client · 96 | nearest | AddToHateList nearest, 100 |
| attack\_clients · 119 | npc.valid | attack\_nearest\_client attack\_nearest\_client npc |
| start\_fight · - | — | make\_kos make\_kos main\_rival |
| start\_fight · - | — | attack\_nearest\_client attack\_nearest\_client main\_rival |
| start\_fight · 137 | npc.NPCTypeID == npc\_id | make\_kos make\_kos npc |
| start\_fight · 137>147>149 | npc.NPCTypeID == npc\_id → target\_spawn\_id → target.valid | AddToHateList target, 100 • AddToHateList npc, 50 |
| start\_fight · - | — | AddToHateList enemy |
| start\_fight · - | — | AddToHateList rival |
| do\_emote · - | — | [L171 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L171) variable |
| do\_goblin\_emote · 179 | goblin.valid | do\_emote do\_emote mt, message |
| rival\_spawn · - | — | set\_timer "process", 5 \* 1000 |
| rival\_timer · 196 | state \< states.attack | get\_clients get\_clients callback |
| callback 197 · 196 | state \< states.attack | contains contains area, x, y |
| rival\_timer · 207>208 | state == states.none and #clients \> 0 → is\_dark\_reign | do\_emote do\_emote MT.SayEcho, "Melina Fairwinter shouts, 'Look, others have arrived. Please help us to defeat these monsters. This standoff can't go on much longer.'" |
| rival\_timer · 207>210 | state == states.none and #clients \> 0 → otherwise | do\_emote do\_emote MT.SayEcho, "Fahsheer Delure shouts, 'Ah, I see we have company. Perhaps you can break this standoff? Aid us against these beasts and I shall see that you are rewarded.'" |
| rival\_timer · 214 | state == states.start and #clients \> 0 and emote\_count == 1 and elapsed \>= 5 | do\_emote do\_emote MT.SayEcho, "a goblin shouts, 'You no help thief and invader! Run away now. Save self. Master come soon, destroy intruders!'" |
| rival\_timer · 216>217 | state == states.start and #clients \> 0 and emote\_count == 2 and elapsed \>= 10 → is\_dark\_reign | do\_emote do\_emote MT.SayEcho, "Melina shouts, 'Please, we need your help. You can't trust these monsters. We don't know what they might do.'" |
| rival\_timer · 216>219 | state == states.start and #clients \> 0 and emote\_count == 2 and elapsed \>= 10 → otherwise | do\_emote do\_emote MT.SayEcho, "Fahsheer shouts, 'That decision is up to you, but how you could trust these monsters is unclear to me.'" |
| rival\_timer · 222>223 | state == states.start and #clients \> 0 and emote\_count == 3 and elapsed \>= 20 → is\_dark\_reign | do\_emote do\_emote MT.SayEcho, "Filimar shouts at an encroaching spider, 'Get back! Keep your disgusting hairy feet back!'" |
| rival\_timer · 222>225 | state == states.start and #clients \> 0 and emote\_count == 3 and elapsed \>= 20 → otherwise | do\_emote do\_emote MT.SayEcho, "Gimblemort shouts at an approaching spider, 'Get back! I'll burn you to ash if you take one more creepy step towards me!'" |
| rival\_timer · 228>229 | state == states.start and #clients \> 0 and emote\_count == 4 and elapsed \>= 10 → is\_dark\_reign | do\_emote do\_emote MT.SayEcho, "Melina yells, 'Calm down everyone. We've kept them back so far. Surely an opportunity will arise.'" |
| rival\_timer · 228>231 | state == states.start and #clients \> 0 and emote\_count == 4 and elapsed \>= 10 → otherwise | do\_emote do\_emote MT.SayEcho, "Fahsheer yells, 'Calm down everyone. We've kept them back so far. Be ready to execute plan B on my word.'" |
| rival\_timer · 234>235 | state == states.start and #clients \> 0 and emote\_count == 5 and elapsed \>= 10 → is\_dark\_reign | do\_goblin\_emote do\_goblin\_emote MT.SayEcho, "A goblin yells, 'You opp... Oppo... You not nothing! You stay 'til master arrives.'" |
| rival\_timer · 234>237 | state == states.start and #clients \> 0 and emote\_count == 5 and elapsed \>= 10 → otherwise | do\_goblin\_emote do\_goblin\_emote MT.SayEcho, "A goblin yells, 'You no B plan! You stay 'til master arrives.'" |
| rival\_timer · 241 | state == states.wait and #clients \> 0 and emote\_count == 6 and elapsed \>= 5 | do\_goblin\_emote do\_goblin\_emote MT.SayEcho, "A goblin shouts, 'Stay away! You no come near! All you stay away!'" |
| rival\_timer · 243 | state == states.wait and #clients \> 0 and emote\_count == 7 and elapsed \>= 20 | do\_goblin\_emote do\_goblin\_emote MT.SayEcho, "A goblin panics, 'You die now! You die now!'" |
| rival\_timer · 246>247 | state == states.attack → is\_dark\_reign | do\_emote do\_emote MT.SayEcho, "Melina yells, 'Go now while they're distracted! I'll keep the others busy.'" • do\_emote do\_emote MT.SayEcho, "'Excellent!', Filimar shouts, 'I shall rid myself of these creatures!'" |
| rival\_timer · 246>250 | state == states.attack → otherwise | do\_emote do\_emote MT.SayEcho, "Fahsheer yells, 'Go now while they're distracted! I'll deal with the new folks.'" • do\_emote do\_emote MT.SayEcho, "Gimblemort shouts with glee, 'Yes! Burn you fuzzy-legged freaks!'" |
| rival\_timer · 246 | state == states.attack | attack\_clients attack\_clients |
| rival\_timer · 256 | state == states.fight | stop\_timer "process" • start\_fight start\_fight NPC |
| silverclaw\_spawn · - | — | SetHP NPC.MaxHP \* 0.5 |
| silverclaw\_combat · 270 | not e.joined | SetHP NPC.MaxHP \* 0.5 |
| silverclaw\_say · 276 | e.message:findi("hail") | [L277 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L277) \[what has been taken\] · Silverclaw, attacking, certain, recover, wounded, breath · request |
| silverclaw\_say · 278 | e.message:findi("has been taken") | [L279 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L279) \[promise\] · Silverclaw, Hah, Unless, Kill, information, convincing, two-legged, anything, further · request, hunt, directions, warning, standing, question |
| silverclaw\_say · 280 | e.message:findi("promise") | [L281 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L281) \[back\] · Silverclaw, Another, Tooth, Luckily, miscreants, attempted, direction, draconic, guardian · gratitude, standing |
| silverclaw\_say · 284 | e.message:findi("back") | [L285 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L285) \[return the Tooth\] · Silverclaw, Unless, Tooth, thoughtful, condition, difficult, endeavor, attempt · request, hunt, directions, warning, question |
| silverclaw\_say · 286 | e.message:findi("return the Tooth") | [L287 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L287) Silverclaw, difficult, little, return, reward, taken · request, directions, gratitude · variable |
| silverclaw\_say · 288 | e.message:findi("artifact") and gave\_tooth | [L289 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L289) \[continue\] · Silverclaw, Archanalia, Shall, magnificence, frightening, interacting, willingness, legendary · standing, question |
| silverclaw\_say · 290 | e.message:findi("continue") and gave\_tooth | [L291 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L291) \[next\] · Silverclaw, Archanalia, important, isolation, surrender, concerns, disliked |
| silverclaw\_say · 292 | e.message:findi("next") and gave\_tooth | [L293 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L293) Silverclaw, Archanalia, Rikkukin, submission, festering, suffering, untouched, unwilling · hunt, gratitude, standing |
| silverclaw\_trade · 299 | ? #81903 | [L303 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L303) assigned, failed, task • [L304 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rivals.lua#L304) \[artifact\] · Silverclaw, Wonderful, unhindered, creatures, artifact, promised, returned · gratitude, standing • unique\_spawn a\_chest · 343001, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • QuestReward none · XP 0 · coin |
| silverclaw\_trade · - | — | return\_items NPC, player, e.trade |
| event\_encounter\_load · 322 | is\_dark\_reign | spawn\_condition "thenest", eq.get\_zone\_instance\_id(), spawn\_condition.good, 0 • spawn\_condition "thenest", eq.get\_zone\_instance\_id(), spawn\_condition.evil, 1 |
| event\_encounter\_load · 327 | otherwise | spawn\_condition "thenest", eq.get\_zone\_instance\_id(), spawn\_condition.good, 1 • spawn\_condition "thenest", eq.get\_zone\_instance\_id(), spawn\_condition.evil, 0 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn npc\_ids.melina rival\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer npc\_ids.melina rival\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn npc\_ids.fahsheer rival\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer npc\_ids.fahsheer rival\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 343565 silverclaw\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 343565 silverclaw\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 343565 silverclaw\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 343565 silverclaw\_trade |
| event\_encounter\_load · - | — | register\_player\_event Event.task\_complete player\_task\_complete |

## I01554

**rogue 1 5** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua)

NPC candidates 186114, 186100, 186112, 186116, 186098, 186115, 186190

**Inputs** · hail / Tunare / Firiona / Kithicor / Laarthik / Stanos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trash\_Death · 6 | deadtrash ==20 | spawn2 a\_Teir\`Dal\_guardian · 186190, 0, 0, -460, -1597, 70.2, 0 |
| Lanys\_Say · 13>14 | qglobals\["Fatestealer"\] == "1" → e.message:findi("hail") | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L16) Teir, However, indifference, suppressing, pretending, attacking, unbridled · standing |
| Lanys\_Say · 13>17 | qglobals\["Fatestealer"\] == "1" → e.message:findi("Tunare") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L19) pleasure, removing, angrily, glares, tongue |
| Lanys\_Say · 13>20 | qglobals\["Fatestealer"\] == "1" → e.message:findi("Firiona") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L22) presence, dare, tart · request, question |
| Lanys\_Say · 13>23 | qglobals\["Fatestealer"\] == "1" → e.message:findi("Kithicor") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L25) speak, words |
| Lanys\_Say · 13>26 | qglobals\["Fatestealer"\] == "1" → e.message:findi("Laarthik") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L29) Innoruuk, arrogance, forgive, fool's, longer, refuse · standing, conflict • [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L30) Teir, thinking, existed, finest, sully, male • SetLevel 73 • AddToHateList player, 1 • set\_timer "pain", 6\*1000 • set\_timer "power", 14\*1000 • set\_timer "mit", 20\*1000 |
| Lanys\_Say · 13>39 | qglobals\["Fatestealer"\] == "1" → e.message:findi("Stanos") | depop |
| Lanys\_Timer · 46 | e.timer=="pain" | stop\_timer "pain" • set\_timer "pain", 35\*1000 • CastSpell 6489, NPC.HateTop.ID |
| Lanys\_Timer · 50 | e.timer=="power" | stop\_timer "power" • set\_timer "power", 35\*1000 • CastSpell 808, NPC.HateRandom.ID |
| Lanys\_Timer · 54>55 | e.timer=="mit" → mitflag==1 | [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L56) momentarily, blinding, falters, offense, breath |
| Lanys\_Timer · 54>68 | e.timer=="mit" → otherwise | [L69 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rogue_1_5.lua#L69) counterattack, devastating, difficult, unleashes, strength |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.death\_complete 186114 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.death\_complete 186100 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.death\_complete 186112 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.death\_complete 186116 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.death\_complete 186098 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.death\_complete 186115 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.timer 186190 Lanys\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'rogue\_1\_5' Event.say 186190 Lanys\_Say |

## I01555

**rujd** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua)

NPC candidates 245206, 245193, 245227, 245230, 245236, 245231, 245199, 245220, 245200, 245296, 245284, 245290, 245217, 245228, 245225, 245271, 245278, 245280, 245261, 245272, 245276, 245264, 245275, 259159

**Inputs** · hail / npc:GetSpawnPointY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box room1.top, room1.bottom, room1.right, room1.left |
| file · - | — | box box room2.top, room2.bottom, room2.right, room2.left |
| file · - | — | box box room3.top, room3.bottom, room3.right, room3.left |
| file · - | — | box box room4.top, room4.bottom, room4.right, room4.left |
| file · - | — | box box room5.top, room5.bottom, room5.right, room5.left |
| zs\_spawn · - | — | set\_timer "raid\_room\_check", 3 \* 1000 |
| TM\_Combat · 39 | e.joined | set\_timer "orcbreath", 7 \* 1000 |
| TM\_Combat · 41 | otherwise | stop\_timer "orcbreath" |
| TM\_Timer · 47 | e.timer == "orcbreath" | stop\_timer "orcbreath" • CastSpell 4192, NPC.HateTop.ID • set\_timer "orcbreath", 45 \* 1000 |
| TM\_Devrak\_Combat · 55 | e.joined | set\_timer "ojunroar", 7 \* 1000 |
| TM\_Devrak\_Combat · 57 | otherwise | stop\_timer "ojunroar" |
| TM\_Devrak\_Timer · 63 | e.timer == "ojunroar" | stop\_timer "ojunroar" • CastSpell 4140, NPC.HateTop.ID • set\_timer "ojunroar", 45 \* 1000 |
| TM\_Devrak\_Death · - | — | [L71 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L71) anything, crumples, lifeless, treasure, however · directions |
| TM\_Devrak\_Death · - | — | spawn2 an\_orcish\_chest · 245241, 0, 0, -487, 1002, -34.75, 288 |
| TM\_Devrak\_Death · 74 | not el:IsMobSpawnedByNpcTypeID(245199) and not el:IsMobSpawnedByNpcTypeID(245220) and not el:IsMobSpawnedByNpcTypeID(245200) | treasure\_shroud treasure\_shroud |
| TM\_Dokorel\_Death · - | — | [L80 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L80) anything, crumples, lifeless, treasure, however · directions |
| TM\_Dokorel\_Death · - | — | spawn2 an\_orcish\_chest · 245241, 0, 0, 295, 459, -22, 0 |
| TM\_Dokorel\_Death · 83 | not el:IsMobSpawnedByNpcTypeID(245199) and not el:IsMobSpawnedByNpcTypeID(245220) and not el:IsMobSpawnedByNpcTypeID(245200) | treasure\_shroud treasure\_shroud |
| TM\_Velrek\_Death · - | — | [L89 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L89) anything, crumples, lifeless, treasure, however · directions |
| TM\_Velrek\_Death · - | — | spawn2 an\_orcish\_chest · 245241, 0, 0, 115, 1082, -24.25, 384 |
| TM\_Velrek\_Death · 92 | not el:IsMobSpawnedByNpcTypeID(245199) and not el:IsMobSpawnedByNpcTypeID(245220) and not el:IsMobSpawnedByNpcTypeID(245200) | treasure\_shroud treasure\_shroud |
| Piyea\_Spawn · 98 | rpg\_piyea | [L99 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L99) crumples, lifeless, prisoner, silently, behind • set\_timer "doanim", 3000 • set\_timer "245271", 3500 • set\_timer "245261", 6000 • set\_timer "depop", 20000 |
| Eneau\_Spawn · 108 | rpg\_eneau | [L109 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L109) crumples, lifeless, prisoner, silently, behind • set\_timer "doanim", 3000 • set\_timer "245280", 3500 • set\_timer "245272", 6000 • set\_timer "depop", 20000 |
| Maziyae\_Spawn · 119 | rpg\_maziyae | [L120 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L120) crumples, lifeless, prisoner, silently, behind • set\_timer "doanim", 3000 • set\_timer "245278", 3500 • set\_timer "245276", 6000 • set\_timer "depop", 20000 • set\_timer "depop", 15\*1000 |
| RPG\_Pris\_Signal · 130 | e.signal == 1 | [L132 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L132) appreciation, struggles, shadows, smiles, stands • DoAnim 27 • set\_timer "depop", 10 \* 1000 |
| RPG\_Pris\_Timer · 138 | e.timer == "depop" | stop\_timer "depop" • depop |
| RPG\_Signal · 145 | e.signal == 1 | SetAppearance 3 |
| Prison\_Guard\_Room\_Clear · 151 | e.signal == 1 | spawn2 #Piyea\_Frost · 245228, 0, 0, 908.3, -844, -31.4, 126 |
| Prison\_Guard\_Room\_Clear · 154 | e.signal == 2 | spawn2 #Maziyae\_Xanl\`Utin · 245217, 0, 0, 1340, -1152.3, -31.4, 368 |
| Prison\_Guard\_Room\_Clear · 157 | e.signal == 3 | spawn2 #Eneau\_Welani · 245225, 0, 0, 1101, -999, -40, 186 |
| treasure\_shroud · - | — | [L164 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L164) dungeon's, cloaking, treasure, weakened, victory |
| PG\_Talkor\_Spawn · - | — | set\_timer "path1", 5 \* 1000 |
| PG\_Talkor\_Spawn · - | — | set\_timer "path2", 15 \* 1000 |
| PG\_Talkor\_Spawn · - | — | set\_timer "depop", 30 \* 1000 |
| PG\_Talkor\_Combat · 175 | e.joined | stop\_timer "depop" • set\_timer "gaze", 7 \* 1000 |
| PG\_Talkor\_Combat · 178 | otherwise | set\_timer "depop", 30 \* 1000 • stop\_timer "gaze" |
| PG\_Talkor\_Timer · 185 | e.timer == "path1" | [L188 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L188) taskmasters, softskins, sniffs, smell • stop\_timer "path1" • MoveTo -491, 304, -26, 385, true |
| PG\_Talkor\_Timer · 189 | e.timer == "path2" | [L192 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L192) caverns, roaring, suspect, begins, echoes • stop\_timer "path2" • MoveTo -666, 316, -23, 192, true |
| PG\_Talkor\_Timer · 193 | e.timer == "depop" | stop\_timer "depop" • unique\_spawn zone\_status · 259159, 0, 0, 0, 0, 0, 0 • depop |
| PG\_Talkor\_Timer · 197 | e.timer == "gaze" | stop\_timer "gaze" • CastSpell 4416, NPC.HateTop.ID • set\_timer "gaze", 30 \* 1000 |
| PG\_Talkor\_Death · - | — | treasure\_shroud treasure\_shroud |
| PG\_Talkor\_Death · - | — | unique\_spawn zone\_status · 259159, 0, 0, 0, 0, 0, 0 |
| Prisoner\_Say · 211 | e.message:findi("hail") | [L212 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L212) Clearly, You'll, Three, brotherhood, taskmasters, prisoners, struggles, approach · question |
| Prisoner\_Trade · 218 | ? #59571 | SetAppearance 0 • set\_timer "depop", 15 \* 1000 • AddEXP 397650 |
| Prisoner\_Trade · 218>223 | ? #59571 → prisoners\_freed \>= 3 | [L224 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L224) Five, You'll, Hurry, approaching, coordinate, certainly, gladiator, brothers · hunt, gratitude, standing • spawn2 #Prison\_Guard\_Talkor · 245290, 0, 0, -290, 304, -23, 384 |
| Prisoner\_Trade · 218>226 | ? #59571 → otherwise | [L227 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L227) Hurry, brotherhood, shackles, returns, someone, clicks · gratitude |
| Prisoner\_Trade · - | — | return\_items NPC, player, e.trade |
| Prisoner\_Timer · 236 | e.timer == "depop" | stop\_timer "depop" • depop |
| Prisoner\_Timer · 239 | e.timer == "doanim" | stop\_timer "doanim" • DoAnim 87 |
| Prisoner\_Timer · 242 | e.timer == "245280" | stop\_timer "245280" • signal a\_Rujarkian\_prison\_guard · 245280, 1 |
| Prisoner\_Timer · 245 | e.timer == "245271" | stop\_timer "245271" • signal a\_Rujarkian\_prison\_guard · 245271, 1 |
| Prisoner\_Timer · 248 | e.timer == "245278" | stop\_timer "245272" • signal a\_Rujarkian\_prison\_guard · 245278, 1 |
| Prisoner\_Timer · 251 | e.timer == "245272" | stop\_timer "245272" • signal #Bacluu\_Iggn · 245272, 1 |
| Prisoner\_Timer · 254 | e.timer == "245276" | stop\_timer "245276" • signal #Yipzma\_Tixxlea · 245276, 1 |
| Prisoner\_Timer · 257 | e.timer == "245261" | stop\_timer "245261" • signal #Jealac\_Yzinaql · 245261, 1 |
| Warden\_Combat · 264 | e.joined | set\_timer "roar", 6.5 \* 1000 • set\_timer "aggrolink", 3 \* 1000 • set\_next\_hp\_event 20 |
| Warden\_Combat · 268 | otherwise | stop\_timer "roar" • stop\_timer "aggrolink" |
| Warden\_Timer · 275 | e.timer == "roar" | CastSpell 4417, NPC.HateTop.ID |
| Warden\_Timer · 277>280 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and npc.NPCTypeID == 245284 | AddToHateList NPC.HateRandom, 1 |
| zs\_timer · 288>312 | e.timer == "raid\_room\_check" → not room1\_clear and room1\_count == 1 | signal zone\_status · 259159, 1 |
| zs\_timer · 288>317 | e.timer == "raid\_room\_check" → not room2\_clear and room2\_count == 1 | signal zone\_status · 259159, 2 |
| zs\_timer · 288>322 | e.timer == "raid\_room\_check" → not room3\_clear and room3\_count == 1 | signal zone\_status · 259159, 3 |
| zs\_timer · 288>327 | e.timer == "raid\_room\_check" → not room4\_clear and room4\_count == 0 | signal #Leannra\_Nuadr · 245275, 1 |
| zs\_timer · 288>332 | e.timer == "raid\_room\_check" → not room5\_clear and room5\_count == 0 | signal #Gaddian\_Opaleye · 245264, 1 |
| zs\_timer · 288>337 | e.timer == "raid\_room\_check" → room1\_clear and room2\_clear and room3\_clear and room4\_clear and room5\_clear | [L338 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L338) Small, You'll, carcasses, miserable, softskins, warden's, feeding · standing • spawn2 #Warden\_Neyremal · 245296, 0, 0, 898, -1075, -18, 382 • spawn2 #High\_Shaman\_Yenner · 245284, 0, 0, 917, -1094, -20, 315 • depop |
| Shaman\_Combat · 347 | e.joined | set\_timer "orcbreath", 7 \* 1000 • set\_timer "aggrolink", 3 \* 1000 • set\_next\_hp\_event 20 |
| Shaman\_Combat · 351 | otherwise | stop\_timer "orcbreath" • stop\_timer "aggrolink" |
| Shaman\_Timer · 358 | e.timer == "orcbreath" | stop\_timer "orcbreath" • CastSpell 4192, NPC.HateTop.ID • set\_timer "orcbreath", 45 \* 1000 |
| Shaman\_Timer · 362>365 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and npc.NPCTypeID == 245296 | AddToHateList NPC.HateRandom, 1 |
| Named\_Hp · 373 | e.hp\_event == 20 | [L374 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L374) berserker, frenzy, goes |
| Warden\_Death · - | — | check\_chests check\_chests |
| Shaman\_Death · - | — | check\_chests check\_chests |
| check\_chests · 391 | not el:IsMobSpawnedByNpcTypeID(245296) and not el:IsMobSpawnedByNpcTypeID(245284) | [L392 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L392) surrounding, dungeon's, shattered, treasure, victory • [L393 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L393) prisoners, escaped, warden, dead, done • spawn2 #Yenner\`s\_Decorative\_Chest · 245297, 0, 0, 867.00, -1043.00, 0, 192 |
| check\_chests · 391>395 | not el:IsMobSpawnedByNpcTypeID(245296) and not el:IsMobSpawnedByNpcTypeID(245284) → not el:IsMobSpawnedByNpcTypeID(245199) and not el:IsMobSpawnedByNpcTypeID(245220) and not el:IsMobSpawnedByNpcTypeID(245200) | spawn2 #Taskmaster\`s\_Stone\_Chest · 245295, 0, 0, 919.00, -1058.00, -21.50, 320 |
| check\_chests · 391>399 | not el:IsMobSpawnedByNpcTypeID(245296) and not el:IsMobSpawnedByNpcTypeID(245284) → pg\_chest | spawn2 #Talkor\`s\_Bloody\_Chest · 245287, 0, 0, 877, -1093, 21.50, 70 |
| Trash\_Hp · 411 | e.hp\_event == 40 | set\_timer "frenzy", math.random(1,5) \* 1000 |
| Trash\_Combat · 417 | e.joined | set\_next\_hp\_event 40 |
| Trash\_Timer · 423 | e.timer == "frenzy" | [L424 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L424) berserker, frenzy, goes • stop\_timer "frenzy" • set\_timer "down", 30 \* 1000 |
| Trash\_Timer · 437 | e.timer == "down" | [L438 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujd.lua#L438) frenzy, slows, ends • stop\_timer "down" • set\_next\_hp\_event 40 |
| Trash\_Timer · 444 | e.timer == "check" | stop\_timer "check" |
| Charmable\_Trash\_Spawn · - | — | set\_timer "check", 3 \* 1000 |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245206 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245206 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245206 Trash\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245193 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245193 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245193 Trash\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245227 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245227 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245227 Trash\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245230 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245230 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245230 Trash\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245236 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245236 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245236 Trash\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245231 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245231 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245231 Trash\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 245231 Charmable\_Trash\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 245227 Charmable\_Trash\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 245230 Charmable\_Trash\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 245199 TM\_Devrak\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245199 TM\_Devrak\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245199 TM\_Devrak\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 245220 TM\_Dokorel\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245220 TM\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245220 TM\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 245200 TM\_Velrek\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245200 TM\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245200 TM\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245296 Warden\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245284 Shaman\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245296 Warden\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245284 Shaman\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 245296 Warden\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 245284 Shaman\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245296 Named\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 245284 Named\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 245290 PG\_Talkor\_Death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 245290 PG\_Talkor\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245290 PG\_Talkor\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 245290 PG\_Talkor\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 245217 Prisoner\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 245228 Prisoner\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 245225 Prisoner\_Trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 245217 Prisoner\_Say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 245228 Prisoner\_Say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 245225 Prisoner\_Say |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245217 Prisoner\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245228 Prisoner\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245225 Prisoner\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 245217 Maziyae\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 245228 Piyea\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 245225 Eneau\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245271 RPG\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245278 RPG\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245280 RPG\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245261 RPG\_Pris\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245272 RPG\_Pris\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245276 RPG\_Pris\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245264 RPG\_Pris\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 245275 RPG\_Pris\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245261 RPG\_Pris\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245272 RPG\_Pris\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245276 RPG\_Pris\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245264 RPG\_Pris\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 245275 RPG\_Pris\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 259159 Prison\_Guard\_Room\_Clear |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 259159 zs\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 259159 zs\_timer |

## I01556

**rujg** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua)

NPC candidates 260062, 260091, 260092, 260019, 260090, 260089, 260088, 260073, 260074, 260075, 260076, 260077, 260078, 260079, 260080, 260081, 260082, 260083, 260084, 260085, 260086, 260087, 260061, 260070, 260038, 260044, 260060, 260021, 260069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Researcher\_Death · 9 | not el:IsMobSpawnedByNpcTypeID(260061) | [L10 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L10) dungeon's, cloaking, treasure, weakened, victory • [L11 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L11) Wayfarers, master, warned • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1382, -128, 140, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1406, -119, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1419, -117, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1398, -104, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1354, -17, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1359, -26, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1367, -31, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1363, -27, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1372, -10, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1377, -18, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1375, -31, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1383, -24, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1393, -12, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1403, -7, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1381, -18, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1375, -2, 145, 0 • spawn2 Flawless\_Experimental\_Battlelord · 260069, 0, 0, 1538, -61, 146, 376 • spawn2 Steelslave\_Researcher\_ · 260070, 0, 0, 1541, -80, 144, 504 • spawn2 Steelslave\_Researcher\_ · 260070, 0, 0, 1534, -44, 143, 242 • spawn2 eq.ChooseRandom(260063,260072), 0, 0, 1344, -71, 143, 368 • spawn2 eq.ChooseRandom(260063,260072), 0, 0, 1422, -35, 143, 340 • spawn2 eq.ChooseRandom(260063,260072), 0, 0, 1427, -84, 143, 392 • spawn2 a\_barrel · 260015, 0, 0, 1453.42, -41.34, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1444.42, -1.33, 145.11, 242 • spawn2 a\_barrel · 260015, 0, 0, 1451.88, -11.19, 144.53, 242 • spawn2 a\_barrel · 260015, 0, 0, 1451.35, -25.59, 143.57, 242 • spawn2 a\_barrel · 260015, 0, 0, 1450.98, -35.55, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1440.05, -17.74, 144.07, 242 • spawn2 a\_barrel · 260015, 0, 0, 1439.32, -10.40, 145.11, 242 • spawn2 a\_barrel · 260015, 0, 0, 1422.83, 4.03, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1353.75, -3.58, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1344.28, -19.37, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1360.22, -9.19, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1370.50, -133.16, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1365.93, -122.87, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1422.14, -186.57, 147.88, 242 • spawn2 a\_barrel · 260015, 0, 0, 1491.39, -192.75, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1502.46, -193.21, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1510.66, -186.56, 143.77, 242 • spawn2 a\_barrel · 260015, 0, 0, 1506.50, -179.12, 143.38, 242 • spawn2 a\_barrel · 260015, 0, 0, 1540.89, -169.25, 143.38, 242 |
| Subject\_Death · 68 | NPC.NPCTypeID == 260060 | signal Steelslave\_Research\_Assistant · 260019, 4 |
| Subject\_Death · 72 | NPC.NPCTypeID == 260044 | signal Steelslave\_Research\_Assistant · 260019, 3 |
| Subject\_Death · 76 | NPC.NPCTypeID == 260021 | signal Steelslave\_Research\_Assistant · 260019, 2 |
| Subject\_Death · 80 | NPC.NPCTypeID == 260038 | signal Steelslave\_Research\_Assistant · 260019, 1 |
| Subject\_Death · - | — | [L84 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L84) creatures, crumbling, pleasure, possible, sadistic · warning |
| Subject\_Death · 87 | not el:IsMobSpawnedByNpcTypeID(260021) and not el:IsMobSpawnedByNpcTypeID(260038) and not el:IsMobSpawnedByNpcTypeID(260044) and not el:IsMobSpawnedByNpcTypeID(260060) | spawn2 Steelslave\_Researcher · 260061, 0, 0, 14, 334, 138, 370 • spawn2 Steelslave\_Researcher · 260061, 0, 0, -41, 326, 140, 124 • spawn2 Steelslave\_Researcher · 260061, 0, 0, -20, 340, 141, 163 |
| Researcher\_Combat · 97 | e.joined | set\_timer "aggrolink", 3 \* 1000 |
| Researcher\_Combat · 99 | otherwise | stop\_timer "aggrolink" |
| Researcher\_Timer · 105>108 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 260069) | AddToHateList NPC.HateRandom, 1 |
| Researchers\_Death · 118 | researchers == 2 and el:IsMobSpawnedByNpcTypeID(260069) | [L119 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L119) dungeon's, cloaking, treasure, weakened, victory |
| Battlelord\_Combat · 126 | e.joined | set\_timer "swarm", 120 \* 1000 • set\_timer "throw", 60 \* 1000 • set\_timer "aggrolink", 3 \* 1000 • stop\_timer "resetadds" |
| Battlelord\_Combat · 131 | otherwise | stop\_timer "swarm" • stop\_timer "throw" • stop\_timer "aggrolink" • set\_timer "resetadds", 30 \* 1000 |
| Battlelord\_Timer · 140 | e.timer == "swarm" | [L141 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L141) proportions, gargantuan, muscles, bulge, roars • set\_timer "weaken", 6 \* 1000 • set\_timer "linkmutation", 1 \* 1000 |
| Battlelord\_Timer · 140>145 | e.timer == "swarm" → swarm\_number == 0 | signal Flawed\_Mutation · 260062, 1 |
| Battlelord\_Timer · 140>149 | e.timer == "swarm" → swarm\_number == 1 | signal Flawed\_Mutation · 260091, 1 |
| Battlelord\_Timer · 140>153 | e.timer == "swarm" → swarm\_number == 2 | signal Flawed\_Mutation · 260092, 1 |
| Battlelord\_Timer · 160 | e.timer == "weaken" | [L161 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L161) slightly, calms, down • stop\_timer "weaken" • set\_timer "weakentwo", 6 \* 1000 |
| Battlelord\_Timer · 167 | e.timer == "weakentwo" | [L168 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L168) slightly, calms, down • stop\_timer "weakentwo" • set\_timer "weakenthree", 6 \* 1000 |
| Battlelord\_Timer · 174 | e.timer == "weakenthree" | [L175 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L175) slightly, calms, down • stop\_timer "weakenthree" |
| Battlelord\_Timer · 180>182 | e.timer == "throw" → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 4185, NPC.HateTop |
| Battlelord\_Timer · 180>184 | e.timer == "throw" → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom |
| Battlelord\_Timer · 180>191 | e.timer == "throw" → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| Battlelord\_Timer · 180>199 | e.timer == "throw" → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| Battlelord\_Timer · 180>208 | e.timer == "throw" → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| Battlelord\_Timer · 180>218 | e.timer == "throw" → hate\_list ~= nil and tonumber(hate\_list) \>= 6 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| Battlelord\_Timer · 230>233 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 260070) | AddToHateList NPC.HateRandom, 1 |
| Battlelord\_Timer · 237 | e.timer == "resetadds" | stop\_timer "resetadds" • depop\_all 260091 • depop\_all 260092 • depop\_all 260062 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1382, -128, 140, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1406, -119, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1419, -117, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1398, -104, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260062, 0, 0, 1354, -17, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1359, -26, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1367, -31, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1363, -27, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1372, -10, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260091, 0, 0, 1377, -18, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1375, -31, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1383, -24, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1393, -12, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1403, -7, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1381, -18, 145, 0 • SetAppearance 3 • spawn2 Flawed\_Mutation · 260092, 0, 0, 1375, -2, 145, 0 |
| Battlelord\_Timer · 262 | e.timer == "linkmutation" | stop\_timer "linkmutation" |
| Battlelord\_Timer · 262>266 | e.timer == "linkmutation" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 260062 or npc.NPCTypeID == 260091 or npc.NPCTypeID == 260092) | AddToHateList NPC.HateRandom, 1 |
| Battlelord\_Death · - | — | depop\_all 260062 |
| Battlelord\_Death · - | — | depop\_all 260092 |
| Battlelord\_Death · - | — | depop\_all 260091 |
| Battlelord\_Death · - | — | [L284 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L284) Norrath, Wayfarer's, Brotherhood, responsible, superiority, gargantuan, eliminate, continue · warning |
| Battlelord\_Death · - | — | [L285 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L285) dungeon's, shattered, cloaking, treasure, victory |
| Battlelord\_Death · - | — | spawn2 #Researcher\`s\_Box\_of\_Supplies · 260066, 0, 0, 1499, -168, 140, 0 |
| Battlelord\_Death · - | — | spawn2 #The\_Bloody\_Barrel · 260064, 0, 0, 1497, -185, 145, 0 |
| Battlelord\_Death · 292 | extra\_loot | spawn2 #The\_Splintering\_Barrel · 260065, 0, 0, 1496, -179, 145, 0 |
| Text1\_Combat · 299 | e.joined | [L300 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L300) Wayfarers, Brotherhood, Crispen, Nevlen, creatures, activity, clanging, treasure, against • depop\_with\_timer |
| Text2\_Combat · 306 | e.joined | [L307 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L307) provisions, catches, distant, murmurs, readied • depop\_with\_timer |
| Text3\_Combat · 313 | e.joined | [L314 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L314) disturbing, creatures, direction, trembling, servants · directions • depop\_with\_timer |
| Text4\_Combat · 320 | e.joined | [L321 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L321) befallen, whatever, cavern, creeps, rescue · question • depop\_with\_timer |
| Text5\_Combat · 327 | e.joined | [L328 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L328) Somewhere, Chances, completed, continues, shattered, creature, frenzied · hunt • depop\_with\_timer |
| Text6\_Combat · 334 | e.joined | [L335 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L335) creatures, crumbling, pleasure, possible, sadistic · warning • depop\_with\_timer |
| Text7\_Combat · 341 | e.joined | [L342 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L342) Over, prophetically, seemingly, tortured, begging, doesn't · conflict • depop\_with\_timer |
| Text8\_Combat · 348 | e.joined | [L349 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L349) methodically, odd-looking, completed, trembling, bleeding · hunt • depop\_with\_timer |
| Text9\_Combat · 355 | e.joined | [L356 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L356) discontented, experiments, perceptible, noticeably, activity · directions • depop\_with\_timer |
| Text10\_Combat · 362 | e.joined | [L363 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L363) Back, Rujark, Today, unsuspecting, collection, stopping, twisting, prevent • depop\_with\_timer |
| Text11\_Combat · 369 | e.joined | [L370 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L370) Near, Ending, compassionate, creatures, deafening, creating, requires · conflict • depop\_with\_timer |
| Text12\_Combat · 376 | e.joined | [L377 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L377) Strange, Whatever, deceptive, stillness, begging, empathy, intense · directions • depop\_with\_timer |
| Text13\_Combat · 383 | e.joined | [L384 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L384) Something, aberration, dangerous, destroyed, opposite, product • depop\_with\_timer |
| Text14\_Combat · 390 | e.joined | [L391 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L391) You'll, experiments, researchers, especially, scientists, confront · directions • depop\_with\_timer |
| Text15\_Combat · 397 | e.joined | [L398 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L398) Light, Crispen, Nevlen, nefarious, research, treasure, setting, mayhem · conflict • depop\_with\_timer |
| Trap\_Combat · 404 | e.joined | CastSpell 3927, player.ID, 0, 0 • depop\_with\_timer |
| Trap2\_Combat · 412 | e.joined | CastSpell 3943, player.ID, 0, 0 • depop\_with\_timer |
| Trap3\_Combat · 420 | e.joined | CastSpell 3933, player.ID, 0, 0 • depop\_with\_timer |
| Assistant\_Signal · 428>429 | e.signal == 1 → NPC.Sp2 == 103707 | [L432 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L432) Blast, Fools, researchers, possession, already, pleased, gotten • start 67 |
| Assistant\_Signal · 434>435 | e.signal == 2 → NPC.Sp2 == 103593 | [L438 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L438) Blast, Fools, researchers, possession, already, pleased, gotten • start 67 |
| Assistant\_Signal · 440>441 | e.signal == 3 → NPC.Sp2 == 103791 | [L444 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L444) Blast, Fools, researchers, possession, already, pleased, gotten • start 67 |
| Assistant\_Signal · 446>447 | e.signal == 4 → NPC.Sp2 == 103930 | [L450 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rujg.lua#L450) Blast, Fools, researchers, possession, already, pleased, gotten • start 67 |
| Mutation\_Signal · - | — | SetAppearance 0 |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.signal 260062 Mutation\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.signal 260091 Mutation\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.signal 260092 Mutation\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.signal 260019 Assistant\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260090 Trap3\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260089 Trap2\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260088 Trap\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260073 Text1\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260074 Text2\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260075 Text3\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260076 Text4\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260077 Text5\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260078 Text6\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260079 Text7\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260080 Text8\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260081 Text9\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260082 Text10\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260083 Text11\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260084 Text12\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260085 Text13\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260086 Text14\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260087 Text15\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.death\_complete 260061 Researcher\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260070 Researcher\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.timer 260070 Researcher\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.death\_complete 260070 Researchers\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.death\_complete 260038 Subject\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.death\_complete 260044 Subject\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.death\_complete 260060 Subject\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.death\_complete 260021 Subject\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.death\_complete 260069 Battlelord\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.combat 260069 Battlelord\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'rujg' Event.timer 260069 Battlelord\_Timer |

## I01557

**rztw event** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua)

NPC candidates 214123, 214056, 214057, 214110, 214108, 214052, 214130, 214113, 214114, 214136, 214105

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trigger\_Death · 31 | not berik and not grunhork | Phase1Start Phase1Start |
| Controller\_Timers · - | — | stop\_timer e.timer |
| Controller\_Timers · 38 | e.timer == "fail" | DepopEvent DepopEvent |
| Controller\_Timers · 40 | e.timer == "pit\_repop" | RepopPit RepopPit |
| Controller\_Signal · 46 | e.signal == 1 | set\_timer "fail", 20 \* 60 \* 1000 |
| Controller\_Signal · 48 | e.signal == 2 | stop\_timer "fail" • set\_timer "fail", 15 \* 60 \* 1000 |
| Controller\_Signal · 51 | e.signal == 3 | stop\_timer "fail" • set\_timer "fail", 20 \* 60 \* 1000 |
| Controller\_Signal · 54 | e.signal == 11 | DepopPit DepopPit • set\_timer "pit\_repop", 40 \* 60 \* 1000 |
| Controller\_Signal · 57 | e.signal == 50 | stop\_timer "fail" |
| Phase1Start · - | — | [L64 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L64) Drunder, Warlord, fortress', strangely, rumble, shakes, grows |
| Phase1Start · - | — | unique\_spawn #Vallon\_Zek · rz\_vallon\_id, 188, 0, 555, 580, 170, 384 |
| Phase1Start · - | — | unique\_spawn #Tallon\_Zek · rz\_tallon\_id, 187, 0, 555, -560, 170, 384 |
| Phase1Start · - | — | signal #rallos\_trigger · controller\_id, 1 |
| VallonSpawn · - | — | set\_next\_hp\_event 50 |
| VallonSplit · 75 | e.hp\_event == 50 | spawn2 ##Vallon\_Zek\_ · fake\_vallon\_id, 0, 0, NPC.X + math.random(-10,10), NPC.Y + math.random(-10,10), NPC.Z, NPC.Heading • spawn2 ##Vallon\_Zek\_ · fake\_vallon\_id, 0, 0, NPC.X + math.random(-10,10), NPC.Y + math.random(-10,10), NPC.Z, NPC.Heading • set\_next\_inc\_hp\_event 98 |
| VallonSplit · 81>82 | e.inc\_hp\_event == 98 → fake1\_vz\_entity.valid | Depop |
| VallonSplit · 81>83 | e.inc\_hp\_event == 98 → fake2\_vz\_entity.valid | Depop |
| VallonSplit · 81 | e.inc\_hp\_event == 98 | set\_next\_hp\_event 50 |
| Phase2Check · 91 | not vallon and not tallon | [L93 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L93) Drunder, Terror, struggle, footing, rumbles, inside, tremor • signal #Rallos\_Zek\_ · fake\_rz\_id, 1 • signal #rallos\_trigger · controller\_id, 2 |
| Fake\_RZ\_Activate · - | — | set\_next\_hp\_event 75 |
| Fake\_RZ\_hp · 107 | e.hp\_event == 75 | [L108 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L108) Drunder, creatures, impending, across, echoes, arena · conflict • signal #rallos\_trigger · controller\_id, 11, 1 \* 1000 • SpawnElites SpawnElites • set\_next\_hp\_event 65 • set\_next\_inc\_hp\_event 98 |
| Fake\_RZ\_hp · 113 | e.hp\_event == 65 | SpawnElites SpawnElites • set\_next\_hp\_event 55 |
| Fake\_RZ\_hp · 116 | e.hp\_event == 55 | [L117 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L117) Flee, Warlord, ominous, laughs, whelps, death, tone · conflict • unique\_spawn #Rallos\_Zek\_the\_Warlord · warlord\_id, 0, 0, 689, 0, -292, 130 • signal #rallos\_trigger · controller\_id, 3 • depop\_with\_timer |
| Fake\_RZ\_hp · 123 | e.inc\_hp\_event == 98 | set\_next\_hp\_event 75 • depop\_all elite\_id |
| SpawnElites · - | — | spawn2 A\_Decorin\_Elite · elite\_id, 0, 0, unpack(elite\_spawn\_locs\[n\]) |
| EliteAggro · - | — | MoveTo 261 + math.random(-10,10), -4 + math.random(-10,10), 175, 510, true |
| EliteAggro · - | — | AddToHateList fake\_rallos\_entity.HateRandom, 1 |
| RZTW\_Combat · 160 | e.joined | set\_timer "twitch", 55 \* 1000 • set\_timer "scan", 1 \* 1000 |
| RZTW\_Combat · 163 | otherwise | stop\_timer "adds" • stop\_timer "scan" • set\_timer "reset", 5 \* 60 \* 1000 |
| RZTW\_Timers · 171 | e.timer == "twitch" and NPC:IsEngaged() | [L173 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L173) Warlord, corpses, grounds, across, brings, twitch • stop\_timer e.timer • set\_timer "adds", 10 \* 1000 |
| RZTW\_Timers · 175 | e.timer == "adds" and NPC:IsEngaged() | stop\_timer e.timer • set\_timer "adds", 55 \* 1000 • Spawn\_Pit\_Adds Spawn\_Pit\_Adds |
| RZTW\_Timers · 179>180 | e.timer == "reset" → not NPC:IsEngaged() and NPC.HPRatio == 100 | stop\_timer e.timer • depop\_all pit\_add\_1 • depop\_all pit\_add\_2 |
| RZTW\_Timers · 185>189>191>193 | e.timer == "scan" → hate\_list ~= nil → mob.ent:IsClient() → player\_count \> aggro\_limit | [L194 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L194) Rallos, Zek, banished, against, attempt, foolish, warlord • MovePC 202, -280, -150, -152, 384 |
| Spawn\_Pit\_Adds · - | — | [L205 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L205) Warlord, corpses, grounds, across, brings, twitch |
| Spawn\_Pit\_Adds · - | — | spawn2 eq.ChooseRandom(pit\_add\_1,pit\_add\_2), 0, 0, pit\_add\_spawn\_locs\[n\]\[1\] + math.random(-15,15), pit\_add\_spawn\_locs\[n\]\[2\] + math.random(-15,15), pit\_add\_spawn\_locs\[n\]\[3\] + 5, pit\_add\_spawn\_locs\[n\]\[4\] |
| Pit\_Add\_Spawn · - | — | MoveTo rztw\_entity.X, rztw\_entity.Y, rztw\_entity.Z - 25, rztw\_entity.Heading, true |
| Pit\_Add\_Spawn · - | — | set\_timer "depop", 15 \* 60 \* 1000 |
| Pit\_Add\_Signal · 218 | e.timer == "depop" | depop |
| Pit\_Add\_Combat · 224 | e.joined | stop\_timer "depop" |
| Pit\_Add\_Combat · 226 | otherwise | set\_timer "depop", 15 \* 60 \* 1000 |
| DepopEvent · - | — | depop\_all mob |
| EventWin · - | — | spawn2 A\_Planar\_Projection · pp\_id, 0, 0, 689, 0, -292, 130 |
| PP\_Spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| PP\_Timer · 251 | e.timer == "depop" | depop |
| PP\_Say · 258>259 | e.message:findi("hail") and qglobals.pop\_tactics\_ralloz == nil and pp\_counter \< 72 → tonumber(qglobals.pop\_poi\_behometh\_flag) == 1 and tonumber(qglobals.pop\_tactics\_vallon) == 1 and tonumber(qglobals.pop\_tactics\_tallon) == 1 | [L260 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L260) Maelin, Starpyre's, Rallos, Cipher, Druzzil, parchment, translate, thoughts, singed, enter · request • [L261 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L261) You've, character, received, flag |
| PP\_Say · 258>262 | e.message:findi("hail") and qglobals.pop\_tactics\_ralloz == nil and pp\_counter \< 72 → otherwise | [L263 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L263) Planar, Projection, Rallos, Zek, existence, impressed, flicker, defeat, seems · hunt • [L264 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/rztw_event.lua#L264) You've, character, received, flag |
| PP\_Say · 258 | e.message:findi("hail") and qglobals.pop\_tactics\_ralloz == nil and pp\_counter \< 72 | set\_global "pop\_tactics\_ralloz", "1", 5, "F" |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.timer controller\_id Controller\_Timers |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.signal controller\_id Controller\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.death\_complete berik\_id Trigger\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.death\_complete grunhork\_id Trigger\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.spawn rz\_vallon\_id VallonSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.hp rz\_vallon\_id VallonSplit |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.death\_complete rz\_vallon\_id Phase2Check |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.death\_complete rz\_tallon\_id Phase2Check |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.signal fake\_rz\_id Fake\_RZ\_Activate |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.hp fake\_rz\_id Fake\_RZ\_hp |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.spawn elite\_id EliteAggro |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.combat warlord\_id RZTW\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.timer warlord\_id RZTW\_Timers |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.death\_complete warlord\_id EventWin |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.spawn pit\_add\_1 Pit\_Add\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.signal pit\_add\_1 Pit\_Add\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.combat pit\_add\_1 Pit\_Add\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.spawn pit\_add\_2 Pit\_Add\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.signal pit\_add\_2 Pit\_Add\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.combat pit\_add\_2 Pit\_Add\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.spawn pp\_id PP\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.timer pp\_id PP\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "rztw\_event" Event.say pp\_id PP\_Say |

## I01558

**scales of justice** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scales_of_justice.lua)

NPC candidates 338351, 338423

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| master\_death · - | — | [L10 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scales_of_justice.lua#L10) Goblin, Mission, accomplish, failed, goals, we'll · conflict |
| master\_trade · 16 | not delivered\_small\_sack and Small sack of Koi Food #36215 | [L18 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scales_of_justice.lua#L18) Stillmoon, Quickly, Wounded, precious, escape, gotten, master, temple · directions, standing • AddToHateList NPC • spawn2 a\_drake\_usurper · 338423, 0, 0, 930, 375, 16, 94 • AddToHateList NPC • spawn2 a\_drake\_conspirator · 338424, 0, 0, 924, 413, 16, 106 • AddToHateList NPC • spawn2 a\_drake\_conspirator · 338424, 0, 0, 950, 375, 16, 85 |
| master\_trade · 23 | Torn bag of Koi Food #36216 | [L24 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scales_of_justice.lua#L24) Stillmoon, beautiful, outsiders, returning, worthless, aren't · gratitude |
| master\_trade · - | — | return\_items NPC, player, e.trade |
| master\_signal · - | — | [L30 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scales_of_justice.lua#L30) Stillmoon, Quickly, Wounded, precious, escape, gotten, master, temple · directions, standing |
| usurper\_spawn · - | — | set\_next\_hp\_event 75 |
| usurper\_hp · - | — | signal a\_Stillmoon\_koi\_master · 338351, 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 338351 master\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 338351 master\_trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 338351 master\_signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 338423 usurper\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 338423 usurper\_hp |

## I01559

**scions of thundercrest** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scions_of_thundercrest.lua)

NPC candidates 340564, 340010, 340011, 340012

**Inputs** · Kor Lal Lir Toval / Vek Lal Lir Qualal / Nil Lal Lir Keval

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| invis\_man\_spawn · - | — | spawn2 npc\_id, 0, 0, loc.x, loc.y, loc.z, loc.h |
| attack · - | — | AddToHateList client |
| scion\_wind\_say · 38>39 | e.message:findi("Kor Lal Lir Toval") → player:IsTaskActivityActive(dz\_task\_id, loot\_tome\_of\_wind) | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scions_of_thundercrest.lua#L40) talking, refuse, novel, lump · standing |
| scion\_wind\_say · 38>41 | e.message:findi("Kor Lal Lir Toval") → otherwise | [L42 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scions_of_thundercrest.lua#L42) Scion, Wind, perish, words, claw, says • attack NPC, player |
| scion\_storm\_say · 50>51 | e.message:findi("Vek Lal Lir Qualal") → player:IsTaskActivityActive(dz\_task\_id, loot\_tome\_of\_storm) | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scions_of_thundercrest.lua#L52) breath · standing, conflict, question |
| scion\_storm\_say · 50>53 | e.message:findi("Vek Lal Lir Qualal") → otherwise | [L54 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scions_of_thundercrest.lua#L54) Scion, Storm, perish, words, claw, says • attack NPC, player |
| scion\_sky\_say · 62>63 | e.message:findi("Nil Lal Lir Keval") → player:IsTaskActivityActive(dz\_task\_id, loot\_tome\_of\_sky) | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scions_of_thundercrest.lua#L64) Slime, common, didn't, temper, sewer, speak |
| scion\_sky\_say · 62>65 | e.message:findi("Nil Lal Lir Keval") → otherwise | [L66 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scions_of_thundercrest.lua#L66) Scion, Sky, perish, words, claw, says • attack NPC, player |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340564 invis\_man\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 340010 scion\_wind\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 340011 scion\_storm\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 340012 scion\_sky\_say |

## I01560

**scrap metal** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/scrap_metal.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_spawn · 3>4 | not player:IsPet() and player.X \>= 2000 → math.random() \<= 0.20 | AddItem ? #81906 · 1 |
| zone\_spawn · 3>8 | not player:IsPet() and player.X \>= 2000 → math.random() \<= 0.20 | AddItem ? #81907 · 1 |
| zone\_spawn · 3>12 | not player:IsPet() and player.X \>= 2000 → math.random() \<= 0.25 | AddItem ? #81908 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn\_zone 10 zone\_spawn |

## I01561

**sharalla** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sharalla.lua)

NPC candidates 237772, 237773

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| depop\_event · - | — | depop 237773 |
| depop\_event · - | — | depop 237772 |
| depop\_event · - | — | depop animal\_id |
| warder\_say · 38 | e.message:findi("hail") and not event\_started | [L39 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sharalla.lua#L39) Sharalla's, distracted, defending, master's, presence, animals • spawn2 #a\_starving\_polar\_bear · 237793, 0, 0, -137, -868, 54, 216 • spawn2 #a\_ravenous\_snow\_cougar · 237794, 0, 0, -6, -879, 52, 383 • spawn2 #a\_ravenous\_snow\_cougar · 237795, 0, 0, 7, -872, 51, 350 • spawn2 #a\_famished\_leopard · 237796, 0, 0, -59, -792, 49, 281 • signal Sharalla\`s\_corpse · 237773, 1 |
| corpse\_signal · - | — | set\_timer "check\_proximity", 5000 |
| corpse\_timer · 58>60 | npc.valid and animals\[npc.NPCTypeID\] → dist \<= 20 | [L61 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sharalla.lua#L61) Sharalla, animals, clothes, pitiful, remains, tearing |
| corpse\_timer · 68 | total\_bites \>= 10 | [L69 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sharalla.lua#L69) Sharalla's, irreversibly, animals, defiled, protect, remains • signal Durgin\_Skell · 237743, 5 • depop\_event depop\_event |
| animal\_spawn · - | — | MoveTo loc\[1\], loc\[2\], loc\[3\], loc\[4\], true |
| animal\_spawn · - | — | set\_timer "process", 5000 |
| animal\_combat · 88 | e.joined | SetEntityVariable "combat", "1" • stop\_timer "combat\_animation" |
| animal\_combat · 91 | otherwise | SetEntityVariable "combat", "0" |
| animal\_timer · 99>101 | e.timer == "process" → in\_combat and math.random(3) == 1 | MoveTo loc\[1\], loc\[2\], loc\[3\], loc\[4\], true • SetEntityVariable "immune", "1" • make\_attackable make\_attackable NPC, false |
| animal\_timer · 99>108>111 | e.timer == "process" → not in\_combat → is\_immune | SetEntityVariable "immune", "0" • make\_attackable make\_attackable NPC, true |
| animal\_timer · 99>108>117 | e.timer == "process" → not in\_combat → not NPC:IsMoving() | set\_timer "combat\_animation", 1000 |
| animal\_timer · 121 | e.timer == "combat\_animation" | DoAnim animations\[math.random(#animations)\] |
| animal\_death · 129 | animals\_dead == 4 | signal Durgin\_Skell · 237743, 4 • depop\_event depop\_event |
| event\_encounter\_load · - | — | register\_npc\_event "sharalla" Event.say 237772 warder\_say |
| event\_encounter\_load · - | — | register\_npc\_event "sharalla" Event.signal 237773 corpse\_signal |
| event\_encounter\_load · - | — | register\_npc\_event "sharalla" Event.timer 237773 corpse\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "sharalla" Event.spawn animal\_type\_id animal\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "sharalla" Event.combat animal\_type\_id animal\_combat |
| event\_encounter\_load · - | — | register\_npc\_event "sharalla" Event.timer animal\_type\_id animal\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "sharalla" Event.death\_complete animal\_type\_id animal\_death |

## I01562

**sickness of the spirit** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sickness_of_the_spirit.lua)

NPC candidates 338212, 338406, 338411, 338428

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| keeper\_trade · 13 | not elements.deliver\_blossom and Perfect Cherry Blossom #36211 | [L14 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sickness_of_the_spirit.lua#L14) Stillmoon, Forest, Keeper, adventurers, gardener, searched, believe, blossom · request, directions, gratitude • unique\_spawn #Wong\_Li · 338406, 0, 0, 954.0, 512.0, 17.0, 264.0 • MoveTo 1005.25, 410.875, 17.0, 169.25, true |
| keeper\_trade · - | — | return\_items NPC, player, e.trade |
| wong\_li\_say · 23 | e.message:findi("hail") and not elements.speak\_grandmaster | [L24 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sickness_of_the_spirit.lua#L24) Wong, Congratulations, Cherry, Blossom, Lately, Nethran, Alas, adventurer, treasures, brethren, endeavor, infected · request, directions, standing • unique\_spawn a\_wave · 338428, 0, 0, 683.0, 630.0, 16.0, 0.0 |
| wong\_li\_trade · 31 | not elements.deliver\_ancient\_note and Ancient Note #36212 | [L32 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sickness_of_the_spirit.lua#L32) Wong, Nethran, inhabitants, descended, expecting, librarian, translate · question • unique\_spawn a\_Stillmoon\_librarian · 338411, 0, 0, -230.0, 997.0, 43.0, 252.0 |
| wong\_li\_trade · 35 | not elements.deliver\_fabled\_wings and Fables of Winged Harmony #36213 | [L36 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sickness_of_the_spirit.lua#L36) Wong, brilliantly, adventurer, upsetting, outsider, forced · hunt |
| wong\_li\_trade · - | — | return\_items NPC, player, e.trade |
| wave\_spawn · - | — | set\_proximity x - 10, x + 10, y - 10, y + 10, z - 10, z + 10 |
| wave\_proximity · - | — | spawn2 #Nethran · 338404, 0, 0, 652.0, 453.0, 17.0, 22.0 |
| wave\_proximity · - | — | spawn2 goblin\_laborer · 338405, 0, 0, 785.0, 642.0, 17.0, 3.0 |
| wave\_proximity · - | — | spawn2 goblin\_laborer · 338405, 0, 0, 655.0, 766.0, 17.0, 147.0 |
| wave\_proximity · - | — | MoveTo 681.75, 596.75, 15.5, 5.0, true |
| wave\_proximity · - | — | MoveTo 696.75, 644.375, 19.5, 336.25, true |
| wave\_proximity · - | — | MoveTo 670.125, 645.375, 19.5, 254.75, true |
| librarian\_say · 61 | e.message:findi("hail") and not elements.speak\_librarian | [L62 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sickness_of_the_spirit.lua#L62) Stillmoon, librarian, foretold, outsider, arrival, arrived · directions • spawn2 scroll\_thief · 338407, 0, 0, -735, 1101, 5, 128 • spawn2 scroll\_thief\_underling · 338410, 0, 0, -719, 1063, 4, 17 • spawn2 scroll\_thief\_underling · 338408, 0, 0, -719, 1138, 4, 261 • spawn2 scroll\_thief\_underling · 338409, 0, 0, -741, 1109, 5, 140 |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 338212 keeper\_trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 338406 wong\_li\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.trade 338406 wong\_li\_trade |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 338411 librarian\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 338428 wave\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.enter 338428 wave\_proximity |

## I01563

**simple task** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/simple_task.lua)

NPC candidates 340570, 340005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| simple\_task\_spawn · - | — | set\_timer "process", 5 \* 1000 |
| simple\_task\_timer · 33>37>39 | inv:HasItem(dark\_lady.item\_id, 1, where) ~= -1 → not decayed and dark\_lady\_time \> dark\_lady.decay\_time → i ~= #decay\_table | [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/simple_task.lua#L40) Dark, Lady, properly, withers, matter, hurry, plant · directions |
| simple\_task\_timer · 33>37 | inv:HasItem(dark\_lady.item\_id, 1, where) ~= -1 → not decayed and dark\_lady\_time \> dark\_lady.decay\_time | RemoveItem variable dark\_lady.item\_id • SummonItem variable dark\_lady.next\_id |
| zone\_death · 60>63 | kill\_count \< req\_kills and e.killed.X \> min\_x and not e.killed:IsPet() → kill\_count == req\_kills | [L64 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/simple_task.lua#L64) Someone, Lady, Tempest, actions, hissing, answer, shouts, voice · question • unique\_spawn #Master\_Courier · 340005, 19, 0, 2438.0, -174.0, 175.0, 256.0 |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340570 simple\_task\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 340570 simple\_task\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.waypoint\_arrive 340005 master\_courier\_arrive |

## I01564

**skeletons** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/skeletons.lua)

NPC candidates 237756, 237791, 237757, 237789

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| skeleton\_death · 5 | NPC.NPCTypeID == 237756 | spawn2 a\_chromatic\_bonewalker · 237791, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| skeleton\_death · 7 | NPC.NPCTypeID == 237791 | spawn2 a\_chromatic\_bonewalker · 237757, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| skeleton\_death · 9 | NPC.NPCTypeID == 237757 | spawn2 an\_icy\_bonewalker · 237789, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| skeleton\_death · 9>14 | NPC.NPCTypeID == 237757 → icy\_count == 4 | depop\_all 237789 • signal Durgin\_Skell · 237743, 2 |
| skeleton\_death · 18 | NPC.NPCTypeID == 237789 | spawn2 a\_chromatic\_bonewalker · 237756, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_encounter\_load · - | — | register\_npc\_event "skeletons" Event.death\_complete 237756 skeleton\_death |
| event\_encounter\_load · - | — | register\_npc\_event "skeletons" Event.death\_complete 237791 skeleton\_death |
| event\_encounter\_load · - | — | register\_npc\_event "skeletons" Event.death\_complete 237757 skeleton\_death |
| event\_encounter\_load · - | — | register\_npc\_event "skeletons" Event.death\_complete 237789 skeleton\_death |

## I01565

**sludge** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sludge.lua)

NPC candidates 237748, 237788, 237787

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box leash.top, leash.bottom, leash.right, leash.left |
| sundering\_combat · 13 | e.joined | set\_timer "leash\_check", 5000 |
| sundering\_combat · 15 | otherwise | stop\_timer "leash\_check" |
| sundering\_death · - | — | spawn2 #a\_severing\_sludge · 237788, 0, 0, x, y, z, 511 |
| sundering\_death · - | — | spawn2 #a\_severing\_sludge · 237788, 0, 0, x, y, z, 511 |
| sundering\_death · - | — | spawn2 #a\_severing\_sludge · 237788, 0, 0, x, y, z, 511 |
| sundering\_death · - | — | spawn2 #a\_severing\_sludge · 237788, 0, 0, x, y, z, 511 |
| severing\_death · - | — | spawn2 #a\_slippery\_sludge · 237787, 0, 0, x, y, z, 511 |
| severing\_death · - | — | spawn2 #a\_slippery\_sludge · 237787, 0, 0, x, y, z, 511 |
| severing\_death · - | — | spawn2 #a\_slippery\_sludge · 237787, 0, 0, x, y, z, 511 |
| severing\_death · - | — | spawn2 #a\_slippery\_sludge · 237787, 0, 0, x, y, z, 511 |
| slippery\_death · 56 | slippery\_dead\_count == 16 | signal Durgin\_Skell · 237743, 1 |
| event\_encounter\_load · - | — | register\_npc\_event "sludge" Event.spawn 237748 sundering\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "sludge" Event.combat 237748 sundering\_combat |
| event\_encounter\_load · - | — | register\_npc\_event "sludge" Event.timer 237748 sundering\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "sludge" Event.death\_complete 237748 sundering\_death |
| event\_encounter\_load · - | — | register\_npc\_event "sludge" Event.death\_complete 237788 severing\_death |
| event\_encounter\_load · - | — | register\_npc\_event "sludge" Event.death\_complete 237787 slippery\_death |

## I01566

**spiders eye** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/spiders_eye.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_death · 19>20 | kill\_count \> 50 → not dropped\_large and math.random(3) == 1 | AddItem ? #81911 · 1 |
| zone\_death · 19>28 | kill\_count \> 50 → dropped\_large and not dropped\_small and math.random(3) == 1 | AddItem ? #81912 · 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |

## I01567

**splitting the storm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua)

NPC candidates 340597

**Inputs** · hail / follow / stop

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| get\_owner\_client · - | — | Client Client |
| follow\_client · - | — | follow owner\_id, 15 |
| lila\_say · 27 | e.message:findi("hail") | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L28) Lila, Trulan, Let's, rescuing, follow, longer, hold, it's · gratitude |
| lila\_say · 29 | e.message:findi("follow") | get\_owner\_client get\_owner\_client |
| lila\_say · 29>34 | e.message:findi("follow") → follow\_id == player.ID | [L35 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L35) Lila, Trulan, following, already, says |
| lila\_say · 29>36 | e.message:findi("follow") → follow\_id ~= 0 and follow\_id ~= player.ID and owner\_client.valid | [L38 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L38) Lila, Trulan, following, offering, already, thanks, says · gratitude · variable |
| lila\_say · 29>39 | e.message:findi("follow") → follow\_id == 0 and not is\_following and owner\_id ~= player.ID and owner\_client.valid | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L41) Lila, Trulan, following, forgotten, already, someone, follow · question |
| lila\_say · 29>42 | e.message:findi("follow") → follow\_id == 0 and not is\_following and (owner\_id == player.ID or not owner\_client.valid) | [L44 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L44) Lila, Trulan, Let's, rescuing, thanks, says · gratitude • follow\_client follow\_client player |
| lila\_say · 29>46 | e.message:findi("follow") → follow\_id == 0 and is\_following and not owner\_client.valid | [L48 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L48) Lila, Trulan, Hmm, following, person, let's, says, went · variable • follow\_client follow\_client player |
| lila\_say · 51>52 | e.message:findi("stop") → follow\_id == 0 and not is\_following | [L53 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L53) Lila, Trulan, Can't, already, stopped, moving, says · question |
| lila\_say · 51>54 | e.message:findi("stop") → otherwise | [L55 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L55) Lila, Trulan, Let's, stopping, worried, moment, says, wait · directions |
| lila\_tick · 63>65>67 | not rescued\_lila → x \> area.min\_x and x \< area.max\_x and y \> area.min\_y and y \< area.max\_y and z \> area.min\_z and z \< area.max\_z → client.valid | [L68 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/splitting_the_storm.lua#L68) Additional, intercepted, captors, hostage • spawn2 Goblin\_Captor · 340598, 0, 0, -21.0, -1501.0, 112.0, 228.0 • spawn2 Goblin\_Captor · 340598, 0, 0, 10.0, -1493.0, 112.0, 242.0 |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 340597 lila\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.tick 340597 lila\_tick |

## I01568

**stonemites** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua)

NPC candidates 287077, 287136, 287021, 287145

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -71, -1613, -83.5, 322 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -71, -1590, -83.5, 378 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -71, -1562, -83.5, 448 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -42, -1613, -83.5, 258 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -42, -1590, -83.5, 169 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -42, -1562, -83.5, 0 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -18, -1613, -83.5, 169 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -18, -1590, -83.5, 125 |
| spawn\_stonemites · - | — | spawn2 an\_aged\_stonemite · 287021, 0, 0, -18, -1562, -83.5, 65 |
| update\_flag · 21 | sewers\_flag == 0 | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L23) Andaru, Ancient, Kayserops, High, Priest, Barindu, Taelosians, character, temporary, friends, gained, helped · hunt, directions • set\_data snplant\_key, "T" |
| update\_flag · 24 | otherwise | [L26 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L26) Ancient, Kayserops, High, Priest, Diru, destruction, character, gained, trust, earn · standing • set\_data snplant\_key, "1" |
| aged\_death · 32 | stonemites\_killed \< 9 | [L33 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L33) screeches, stonemite, rumbling, strikes, making |
| aged\_death · 34 | stonemites\_killed == 9 and event == state.Spawned | [L35 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L35) stonecrawler, stonemites, vengeance, massive, squeals • spawn2 #Ancient\_Kayserops · 287145, 0, 0, -45, -1616, -87, 380 |
| ancient\_death · 51 | client.valid | update\_flag update\_flag client |
| ansharu\_say · 69>70 | e.message:findi("hail") → sewers\_flag == 0 | [L71 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L71) Ansharu, entomology, stonemites, attention, invaders, against · standing |
| ansharu\_say · 69>72 | e.message:findi("hail") → sewers\_flag == 1 and not snplant\_complete | [L73 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L73) Ansharu, Diru, Kayserops, Without, Defeating, communicate, effectively, determined, protecting, stonemites · directions, question |
| ansharu\_say · 69>72>74 | e.message:findi("hail") → sewers\_flag == 1 and not snplant\_complete → event == state.None | spawn\_stonemites spawn\_stonemites |
| ansharu\_say · 69>78 | e.message:findi("hail") → sewers\_flag == 1 | [L79 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L79) Ansharu, Kayserops, Excellent, Diru, happened, another, massive, leader, squeal |
| ansharu\_say · 69>80 | e.message:findi("hail") → otherwise | [L81 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/stonemites.lua#L81) Ansharu, Diru, Long, anything, invaders, problems, journey, plagued · directions, gratitude |
| ansharu\_trade · - | — | return\_items NPC, player, e.trade |
| player\_enter\_zone · 93 | event == state.Killed | update\_flag update\_flag NPC |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.spawn 287077 ansharu\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.say 287077 ansharu\_say |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.trade 287077 ansharu\_trade |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.spawn 287136 ansharu\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.say 287136 ansharu\_say |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.trade 287136 ansharu\_trade |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.death\_complete 287021 aged\_death |
| event\_encounter\_load · - | — | register\_npc\_event "stonemites" Event.death\_complete 287145 ancient\_death |
| event\_encounter\_load · - | — | register\_player\_event "stonemites" Event.enter\_zone player\_enter\_zone |

## I01569

**storm dragon scales** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/storm_dragon_scales.lua)

NPC candidates 339299

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_death · 4>7 | not e.killed:IsPet() and killed \< 30 → killed == 30 | unique\_spawn a\_gust\_of\_wind · 339299, 0, 0, 1391, 6519, 743, 60 |
| wind\_spawn · - | — | set\_proximity x - 105, x + 105, y - 105, y + 105, z - 105, z + 105 |
| wind\_proximity · - | — | [L20 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/storm_dragon_scales.lua#L20) Storm, Caller, high-altitude, summoning, approach, swirling, raises |
| wind\_proximity · - | — | depop |
| wind\_proximity · - | — | spawn2 an\_Ascent\_storm · 339294, 0, 0, 1403.0, 6481.0, 753.0, 16.0 |
| wind\_proximity · - | — | spawn2 an\_Ascent\_storm · 339294, 0, 0, 1355.0, 6526.0, 758.0, 83.0 |
| wind\_proximity · - | — | spawn2 The\_Storm\_Caller · 339295, 0, 0, 1067.0, 6338.0, 794.0, 83.0 |
| wind\_proximity · - | — | spawn2 an\_Ascent\_storm · 339294, 0, 0, 1100.0, 6293.0, 787.0, 89.0 |
| wind\_proximity · - | — | spawn2 an\_Ascent\_storm · 339294, 0, 0, 1050.0, 6360.0, 800.0, 96.0 |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 339299 wind\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.enter 339299 wind\_proximity |

## I01570

**storming the goblin palace** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/storming_the_goblin_palace.lua)

NPC candidates 342068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| amaro\_say · 2 | e.message:findi("hail") | [L3 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/storming_the_goblin_palace.lua#L3) Amaro, beginning, chances, getting, goblins, thought · request, directions, gratitude |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 342068 amaro\_say |

## I01571

**sudden tremors** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sudden_tremors.lua)

NPC candidates 339252, 339244

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| golem\_spawn · - | — | set\_timer "emote", 60 \* 1000 |
| golem\_timer · 13 | opened\_chest | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/sudden_tremors.lua#L14) violently, enormous, pounding, ground, shakes |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 339252 chest\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 339244 golem\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 339244 golem\_timer |

## I01572

**summoners** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/summoners.lua)

NPC candidates 293218, 293213, 293212, 293214, 293215, 293216, 293217, 293219

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Trigger\_Spawn · - | — | set\_timer "popevent", 3000 |
| Trigger\_Timer · 23 | e.timer == "popevent" | stop\_timer "popevent" • unique\_spawn #Pixtt\_Grand\_Summoner · 293212, 0, 0, 591, 746, -460, 150 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 613, 789, -450, 188 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 692, 810, -456, 344 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 725, 770, -460, 324 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 717, 690, -449, 480 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 596, 703, -456, 88 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 651, 815, -460, 226 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 740, 723, -456, 440 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 677, 669, -451, 488 • spawn2 #Pixtt\_Priest\_Summoner · 293213, 0, 0, 623, 672, -460, 28 • unique\_spawn #leash · 293001, 0, 0, 663, 739, -460, 0 |
| Priest\_Death · 41 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293213) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293212) | signal #Pixtt\_Grand\_Summoner · 293212, 1 • signal #Pixtt\_Grand\_Summoner · 293212, 6 |
| Priest\_Spawn · - | — | signal #Pixtt\_Grand\_Summoner · 293212, 5 |
| Priest\_Combat · 55 | e.joined | signal #Pixtt\_Grand\_Summoner · 293212, 8 |
| Priest\_Combat · 57 | otherwise | signal #Pixtt\_Grand\_Summoner · 293212, 6 |
| Grand\_Signal · 65 | e.signal == 1 | spawn2 #Deranged\_Lesser\_Stoneservant · 293215, 0, 0, 611, 683, -460, 64 • spawn2 #Deranged\_Lesser\_Stoneservant · 293215, 0, 0, 589, 771, -459, 176 • spawn2 #Deranged\_Lesser\_Stoneservant · 293215, 0, 0, 673, 821, -460, 266 • spawn2 #Deranged\_Greater\_Stoneservant · 293216, 0, 0, 581, 723, -460, 118 • spawn2 #Deranged\_Greater\_Stoneservant · 293216, 0, 0, 617, 806, -449, 206 • spawn2 #Deranged\_Greater\_Stoneservant · 293216, 0, 0, 720, 803, -460, 300 |
| Grand\_Signal · 74>76 | e.signal == 2 → NPC.HPRatio \> 10 | SetHP NPC.HP - hp1 • spawn2 eq.ChooseRandom(293215,293216), 0, 0, 657 + math.random(-20,20), 737 + math.random(-20,20), -455, 276 |
| Grand\_Signal · 83>85 | e.signal == 3 → NPC.HPRatio \> 10 | SetHP NPC.HP - hp2 • spawn2 eq.ChooseRandom(293215,293216), 0, 0, 657 + math.random(-20,20), 737 + math.random(-20,20), -455, 276 |
| Grand\_Signal · 98>99 | e.signal == 6 → init\_aggro == 1 and not priest:IsEngaged() | stop\_timer "spawnadd" |
| Grand\_Signal · 106>107 | e.signal == 8 → init\_aggro == 0 | set\_timer "spawnadd", 30000 |
| Grand\_Death · - | — | unique\_spawn #Hexxt\_Chaos\_Provoker · 293214, 0, 0, 684, 719, -460, 450 |
| Grand\_Death · - | — | depop\_with\_timer 293218 |
| Grand\_Spawn · - | — | set\_timer "energysiphon", 60 \* 1000 |
| Grand\_Timer · 127 | e.timer=="energysiphon" | CastSpell 5071, NPC.ID |
| Grand\_Timer · 129>130 | e.timer=="spawnadd" → init\_aggro == 1 and priest:IsEngaged() | [L132 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/summoners.lua#L132) Minions, masters, shadows, plight, forth |
| Grand\_Timer · 129>130>133 | e.timer=="spawnadd" → init\_aggro == 1 and priest:IsEngaged() → spawnadds \> 0 | spawn2 #Rav\_Priest\_Guardian · 293219, 0, 0, 611, 683, -460, 64 |
| Grand\_Timer · 129>137 | e.timer=="spawnadd" → otherwise | stop\_timer "spawnadd" |
| Provoker\_Death · - | — | spawn2 #Deranged\_Supreme\_Stoneservant · 293217, 0, 0, 611, 683, -460, 64 |
| Provoker\_Death · - | — | spawn2 #Deranged\_Supreme\_Stoneservant · 293217, 0, 0, 589, 771, -459, 176 |
| Provoker\_Death · - | — | spawn2 #Deranged\_Supreme\_Stoneservant · 293217, 0, 0, 673, 821, -460, 266 |
| Provoker\_Death · - | — | spawn2 #Deranged\_Supreme\_Stoneservant · 293217, 0, 0, 750, 754, -460, 360 |
| Provoker\_Death · - | — | spawn2 #Deranged\_Supreme\_Stoneservant · 293217, 0, 0, 705, 668, -453, 468 |
| Provoker\_Death · - | — | spawn2 #Deranged\_Supreme\_Stoneservant · 293217, 0, 0, 705, 668, -453, 468 |
| Provoker\_Combat · 156 | e.joined | set\_timer "oobcheck", 5 \* 1000 |
| Provoker\_Combat · 158 | otherwise | stop\_timer "oobcheck" |
| Provoker\_Timer · 164>167 | e.timer == "oobcheck" → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \> 150 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| Lesser\_Combat · 176 | e.joined | set\_timer "oobcheck", 5 \* 1000 |
| Lesser\_Combat · 178 | otherwise | stop\_timer "oobcheck" |
| Lesser\_Timer · 184>187 | e.timer == "oobcheck" → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \> 150 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| Greater\_Combat · 197 | e.joined | set\_timer "oobcheck", 5 \* 1000 |
| Greater\_Combat · 199 | otherwise | stop\_timer "oobcheck" |
| Greater\_Timer · 205>208 | e.timer == "oobcheck" → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \> 150 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| Deranged\_Combat · 217 | e.joined | set\_timer "oobcheck", 5 \* 1000 |
| Deranged\_Combat · 219 | otherwise | stop\_timer "oobcheck" |
| Deranged\_Timer · 225>228 | e.timer == "oobcheck" → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \> 150 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| Lesser\_Death · 239 | respawn == 0 | signal #Pixtt\_Grand\_Summoner · 293212, 3 |
| Lesser\_Death · 242 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293215) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293216) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293122) | signal #Pixtt\_Grand\_Summoner · 293212, 4 |
| Greater\_Death · 249 | respawn == 0 | signal #Pixtt\_Grand\_Summoner · 293212, 2 |
| Greater\_Death · 252 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293215) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293216) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293122) | signal #Pixtt\_Grand\_Summoner · 293212, 4 |
| Rav\_Combat · 259 | e.joined | set\_timer "oobcheck", 5 \* 1000 |
| Rav\_Combat · 264 | otherwise | stop\_timer "oobcheck" |
| Rav\_Timer · 271>274 | e.timer == "oobcheck" → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \> 150 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| Rav\_Timer · 279 | e.timer == "depop" | depop |
| Rav\_Spawn · - | — | set\_timer "depop", 180 \* 1000 |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.spawn 293218 Trigger\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.timer 293218 Trigger\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.death\_complete 293213 Priest\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.spawn 293213 Priest\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.combat 293213 Priest\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.signal 293212 Grand\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.spawn 293212 Grand\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.timer 293212 Grand\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.death\_complete 293212 Grand\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.death\_complete 293214 Provoker\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.combat 293214 Provoker\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.timer 293214 Provoker\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.death\_complete 293215 Lesser\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.combat 293215 Lesser\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.timer 293215 Lesser\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.spawn 293215 Golem\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.spawn 293216 Golem\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.spawn 293217 Golem\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.death\_complete 293216 Greater\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.combat 293216 Greater\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.timer 293216 Greater\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.combat 293217 Deranged\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.timer 293217 Deranged\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.combat 293219 Rav\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.timer 293219 Rav\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'summoners' Event.spawn 293219 Rav\_Spawn |

## I01573

**takc** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua)

NPC candidates 241058, 241013, 241001, 241003, 241036, 241035, 241015, 241007, 241008, 241012, 241004, 241000, 241006, 241019, 241053, 241046, 241051, 241052, 241018, 241069, 241071, 241079, 241080, 241084, 241082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| QOS\_Spawn · - | — | set\_next\_hp\_event 20 |
| QOS\_HP · 15>19 | e.hp\_event == 20 → entity\_list:IsMobSpawnedByNpcTypeID(241058) | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua#L23) Sand, Quintessence, Ritana, protecting, cascades, channels, trembles, ceiling • signal Ritana\_the\_Convoker · 241058, 1 |
| Mini\_Death · 46 | not entity\_list:IsMobSpawnedByNpcTypeID(241058) and not entity\_list:IsMobSpawnedByNpcTypeID(241053) and not entity\_list:IsMobSpawnedByNpcTypeID(241046) and not entity\_list:IsMobSpawnedByNpcTypeID(241051) | signal #Quintessence\_of\_Sand · 241052, 1 |
| Mini\_Death · - | — | spawn2 an\_elemental\_spirit · 241078, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH |
| Mini\_Death · - | — | spawn2 an\_elemental\_spirit · 241078, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH |
| Mini\_Death · - | — | [L54 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua#L54) geomancer's, splitting, expense, energy, itself |
| Mini\_Death · 56 | entity\_list:IsMobSpawnedByNpcTypeID(241058) and not entity\_list:IsMobSpawnedByNpcTypeID(241053) and not entity\_list:IsMobSpawnedByNpcTypeID(241046) and not entity\_list:IsMobSpawnedByNpcTypeID(241051) | signal #Quintessence\_of\_Sand · 241052, 2 |
| QOS\_Death · 72 | extra\_loot | spawn2 #Ritanas\_Ornate\_Chest · 241075, 0, 0, 379, -797, 8.23, 1 |
| QOS\_Death · - | — | [L77 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua#L77) dungeon's, shattered, cloaking, treasure, victory |
| QOS\_Death · - | — | spawn2 #The\_Earthen\_Chest · 241076, 0, 0, 448, -727, 8.23, 385 |
| QOS\_Death · - | — | spawn2 #The\_Gem\_Encrusted\_Chest · 241077, 0, 0, 309, -727, 8.23, 130 |
| QOS\_Death · - | — | UpdateLockout UpdateLockout |
| Qos\_Combat · 87 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| Qos\_Combat · 90 | otherwise | stop\_timer "OOBcheck" |
| Mini\_Combat · 96 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| Mini\_Combat · 96>100 | e.joined → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 241046 or npc.NPCTypeID == 241053 or npc.NPCTypeID == 241058 or npc.NPCTypeID == 241051) | AddToHateList NPC.HateRandom, 1 |
| Mini\_Combat · 104 | otherwise | stop\_timer "OOBcheck" |
| Mini\_Timer · 111 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| Mini\_Timer · 111>113 | e.timer=="OOBcheck" → NPC.Y \> -560 | CastSpell 3230, NPC.ID |
| Mini\_Timer · 111>117 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| Kamoj\_Combat · 124>128>130>132 | e.joined → npc.valid and (npc.NPCTypeID == 241052) → top\_hate.valid and top\_hate:IsClient() → top\_client.valid | MovePCInstance 241, instance\_id, 380, -726, 27, 1 |
| Split\_Combat · 145 | e.joined | [L146 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua#L146) Ahead, fast-moving, passageways, originates, blending, chanting · directions • depop\_with\_timer |
| Golem\_Combat · 152 | e.joined | [L153 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua#L153) Along, deafening, chanting, feverish, stamping, against • depop\_with\_timer |
| Priest\_Combat · 159 | e.joined | [L160 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua#L160) enraptured, beautiful, existence, climbing, ethereal • depop\_with\_timer |
| Tree\_Death · 167 | rand == 1 | CastSpell 4173, NPC.ID |
| Tree\_Death · 170 | rand == 2 | spawn2 an\_angry\_sappling · 241081, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_angry\_sappling · 241081, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_angry\_sappling · 241081, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Tree\_Death · 175 | rand == 3 | CastSpell 4174, NPC.ID |
| Trash\_Timer · 182 | NPC:CalculateDistance(NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ) \>200 | [L183 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/takc.lua#L183) gathers, across, ground, moves, power · variable • stop\_timer "distcheck" |
| Trash\_Timer · 192 | e.timer == "check" | stop\_timer "check" |
| Trash\_Combat · 202 | e.joined | set\_timer "distcheck", 6000 |
| Trash\_Combat · 204 | otherwise | stop\_timer "distcheck" |
| Trap1\_Combat · 210 | e.joined | CastSpell 4163, player.ID, 0, 0 • depop\_with\_timer |
| Charmable\_Trash\_Spawn · - | — | set\_timer "check", 10 \* 1000 |
| Ritana\_Signal · - | — | SetHP NPC.MaxHP |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.signal 241058 Ritana\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.spawn 241013 Charmable\_Trash\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241001 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241001 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241003 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241003 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241036 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241036 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241013 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241013 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241035 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241035 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241015 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241015 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241007 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241007 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241008 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241008 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241012 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241012 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241004 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241004 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241000 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241000 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241006 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241006 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241019 Trash\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241019 Trash\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.death\_complete 241058 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.death\_complete 241053 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.death\_complete 241046 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.death\_complete 241051 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.death\_complete 241052 QOS\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241052 Qos\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.signal 241052 Qos\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.death 241018 Tree\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241046 Mini\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241053 Mini\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241058 Mini\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241051 Mini\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241069 Kamoj\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241071 Kamoj\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241046 Mini\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241052 Mini\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241053 Mini\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241058 Mini\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.timer 241051 Mini\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241079 Split\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241080 Golem\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241084 Priest\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.combat 241082 Trap1\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.hp 241052 QOS\_HP |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.spawn 241052 QOS\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'takc' Event.signal 241052 QOS\_Signal |

## I01574

**tallon event** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tallon_event.lua)

NPC candidates 214026, 218068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Tallon\_Combat · 8 | e.joined | set\_timer "melee\_check", 5 \* 1000 • set\_timer "shadowstep", math.random(6,18) \* 1000 • set\_timer "aggro\_check", 6 \* 1000 • set\_timer "face", 1 \* 1000 |
| Tallon\_Timer · 19 | e.timer == "shadowstep" | stop\_timer e.timer • set\_timer "shadowstep", math.random(6,18) \* 1000 • get\_safe\_loc get\_safe\_loc NPC.X, -723, -505 • get\_safe\_loc get\_safe\_loc NPC.Y, -2100, -1800 • AggroBounce AggroBounce e |
| Tallon\_Timer · 25 | e.timer == "melee\_check" and eq.PlayerCheck(NPC.X, NPC.Y, NPC.Z, 75) | stop\_timer e.timer • set\_timer "melee\_check", 20 \* 1000 |
| Tallon\_Timer · 29>31 | e.timer == "aggro\_check" → rand \<= 60 | AggroBounce AggroBounce e |
| Tallon\_Death · - | — | spawn2 A\_Planar\_Projection · pp\_id, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| PP\_Spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| PP\_Timer · 88 | e.timer == "depop" | depop |
| PP\_Say · 95>96 | e.message:findi("hail") and qglobals.pop\_tactics\_tallon == nil and pp\_counter \< 72 → tonumber(qglobals.pop\_poi\_behometh\_flag) == 1 | [L97 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tallon_event.lua#L97) Maelin, Starpyre's, Tallon, projection, thoughts, closely, possess, realize · request • [L98 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tallon_event.lua#L98) character, receive, flag |
| PP\_Say · 95>99 | e.message:findi("hail") and qglobals.pop\_tactics\_tallon == nil and pp\_counter \< 72 → otherwise | [L100 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tallon_event.lua#L100) Planar, Projection, Tallon, Zek, existence, impressed, flicker, defeat, seems · hunt • [L101 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tallon_event.lua#L101) character, receive, flag |
| PP\_Say · 95 | e.message:findi("hail") and qglobals.pop\_tactics\_tallon == nil and pp\_counter \< 72 | set\_global "pop\_tactics\_tallon", "1", 5, "F" |
| event\_encounter\_load · - | — | register\_npc\_event "tallon\_event" Event.combat tallon\_id Tallon\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "tallon\_event" Event.timer tallon\_id Tallon\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "tallon\_event" Event.death\_complete tallon\_id Tallon\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "tallon\_event" Event.spawn pp\_id PP\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "tallon\_event" Event.timer pp\_id PP\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "tallon\_event" Event.say pp\_id PP\_Say |

## I01575

**tea for thy master** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tea_for_thy_master.lua)

NPC candidates 338385, 338425, 338426

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| tea\_master\_death · - | — | [L4 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tea_for_thy_master.lua#L4) Goblin, Mission, accomplish, failed, goals, we'll · conflict |
| tea\_master\_say · 9 | e.message:findi("hail") and not spoke\_with\_tea\_master | spawn2 a\_goblin\_poison\_master · 338425, 0, 0, 170.0, 1026.0, 43.0, 255.0 • spawn2 a\_goblin\_pet · 338426, 0, 0, 171.0, 839.0, 43.0, 257.0 • spawn2 a\_poison\_assistant · 338384, 0, 0, 125.0, 789.0, 44.0, 382.0 • spawn2 a\_poison\_assistant · 338384, 0, 0, 125.0, 810.0, 44.0, 382.0 |
| poison\_master\_spawn · - | — | set\_timer "spawn\_first\_pet", 25 \* 1000 |
| poison\_master\_timer · 23 | e.timer == "spawn\_first\_pet" | stop\_timer "spawn\_first\_pet" • set\_timer "spawn\_pet", eq.seconds("1m37s") \* 1000 |
| poison\_master\_timer · - | — | spawn2 a\_goblin\_pet · 338426, 0, 0, 171.0, 839.0, 43.0, 257.0 |
| goblin\_pet\_spawn · 33 | tea\_master.valid | AddToHateList tea\_master |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_complete 338385 tea\_master\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.say 338385 tea\_master\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 338425 poison\_master\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 338425 poison\_master\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 338426 goblin\_pet\_spawn |

## I01576

**the creator** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_creator.lua)

NPC candidates 340006

**Inputs** · a\_defunct\_sentry

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| zone\_death · 16 | defunct\_count \< 3 and e.killed.Name:find("a\_defunct\_sentry") | update\_task\_activity dz\_task\_id, elements.kill\_defunct\_sentries, 1 |
| zone\_death · 16>19 | defunct\_count \< 3 and e.killed.Name:find("a\_defunct\_sentry") → defunct\_count == 3 | unique\_spawn Furious\_Sentry · 340006, 0, 0, loc.x, loc.y, loc.z, loc.h |
| player\_cast\_on · 33>35 | not spawned\_creator and e.spell:ID() == 305 → inv:HasItem(60257, 1, InventoryWhere.Cursor) ~= -1 | [L36 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_creator.lua#L36) Foolish, adventurers, brilliantly, destroying, distance, sentries · conflict • spawn2 #Creator\_Kro\`val · 340007, 0, 0, 1348.0, -474.0, 114.0, 124.0 • spawn2 a\_crag\_sentinel · 340003, 0, 0, 1612.0, -446.0, 113.0, 128.0 • spawn2 a\_stone\_sentinel · 340521, 0, 0, 1612.0, -504.0, 113.0, 128.0 • spawn2 a\_stone\_sentinel · 340521, 0, 0, 1466.0, -446.0, 113.0, 128.0 • spawn2 a\_stone\_sentinel · 340521, 0, 0, 1466.0, -504.0, 113.0, 128.0 • update\_task\_activity dz\_task\_id, elements.cast\_identify, 1 |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 340006 furious\_sentry\_spawn |
| event\_encounter\_load · - | — | register\_player\_event Event.cast\_on player\_cast\_on |

## I01577

**the curse of jurek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_curse_of_jurek.lua)

NPC candidates 343447, 343027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Jurek\_Combat · 4 | e.joined | stop\_timer "reset\_event" |
| Jurek\_Combat · 6 | otherwise | set\_timer "reset\_event", 2 \* 60 \* 1000 |
| Jurek\_HP · 12 | e.hp\_event == 95 or e.hp\_event == 80 or e.hp\_event == 60 or e.hp\_event == 40 or e.hp\_event == 20 | set\_next\_hp\_event hp\_event • spawn2 a\_harsh\_wind · 343027, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_harsh\_wind · 343027, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_harsh\_wind · 343027, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Jurek\_Timer · 28 | e.timer == "reset\_event" | depop\_all 343027 • set\_next\_hp\_event 95 • SetHP NPC.MaxHP • stop\_timer e.timer |
| Jurek\_Spawn · - | — | set\_next\_hp\_event 95 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 343447 Jurek\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 343447 Jurek\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 343447 Jurek\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 343447 Jurek\_HP |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 343027 Add\_Combat |

## I01578

**the drake menace** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_drake_menace.lua)

**Inputs** · \_Delve\_ / a\_drake\_egg

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| try\_emote · 14>16 | emote\_count \< emote\_number and kill\_count \>= req.min → math.random() \< chance | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_drake_menace.lua#L17) slightly, echoing, tunnels, ground, shakes |
| zone\_spawn · 29>39 | not player:IsPet() and player.Name:find("\_Delve\_") → add\_count \> 0 | AddItem Drake Fang #48144 · add\_count |
| zone\_death · - | — | try\_emote try\_emote |
| zone\_death · 53>56 | e.killed.Name:find("a\_drake\_egg") → egg\_count == 15 | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_drake_menace.lua#L57) Drake, Matriarch, assaults, shatters, final, feel, gust • unique\_spawn #Drake\_Matriarch · 341149, 0, 0, e.killed.X, e.killed.Y, e.killed.Z, e.killed.Heading |
| zone\_death · 63 | egg\_count \> 0 and egg\_count \< 15 and egg\_count % 4 == 0 | [L64 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_drake_menace.lua#L64) screeches, flapping, destroy, behind, nearby · hunt |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn\_zone 10 zone\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone 10 zone\_death |

## I01579

**the gilded scroll** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_gilded_scroll.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L29 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_gilded_scroll.lua#L29) closer, corpse, scroll, pause |
| file · - | — | [L30 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_gilded_scroll.lua#L30) parchment, magical, appear, corpse, scroll |
| add\_item · - | — | AddItem variable item\_id · 1 |
| add\_random\_scroll · 68 | math.random() \> 0.5 | add\_item add\_item corpse, labor\_scroll\_id |
| add\_random\_scroll · 72 | otherwise | add\_item add\_item corpse, scroll\_id |
| zone\_npc\_death · - | — | get\_npc\_count get\_npc\_count |
| zone\_npc\_death · 100>104 | remaining\_scrolls \> 0 → roll \< chance | add\_random\_scroll add\_random\_scroll e.corpse |
| zone\_npc\_death · 110>114 | not dropped\_gilded and kills \>= gilded.min\_kills and scroll\_drops.count \>= gilded.min\_scrolls → roll \< chance | add\_item add\_item e.corpse, gilded\_scroll\_id |
| player\_loot · 124 | scroll and e.corpse:IsNPCCorpse() | [L125 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/the_gilded_scroll.lua#L125) variable • set\_timer "replace\_scroll", 1000 |
| player\_loot · 124>127 | scroll and e.corpse:IsNPCCorpse() → scroll.npc\_id and scroll.spell\_id | spawn2 scroll.npc\_id, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • CastSpell scroll.spell\_id, NPC.ID • Depop |
| player\_loot · 124>131 | scroll and e.corpse:IsNPCCorpse() → e.item.ID == gilded\_scroll\_id | unique\_spawn #Noble\_Kirin\_Scholar · scholar\_npc\_id, 0, 0, 1296, 1708, 19, 63.75 • MoveTo 1429.25, 1859.625, -1.125, 42.25, true |
| player\_timer · - | — | stop\_timer e.timer |
| player\_timer · 144 | inv:HasItem(scroll\_id, 1, bit.bor(InventoryWhere.Personal, InventoryWhere.Cursor)) ~= -1 | RemoveItem variable scroll\_id • SummonItem variable scroll.replace\_id |
| event\_encounter\_load · - | — | register\_npc\_event Event.death\_zone zone\_controller\_id zone\_npc\_death |
| event\_encounter\_load · - | — | register\_player\_event Event.loot player\_loot |
| event\_encounter\_load · - | — | register\_player\_event Event.timer player\_timer |

## I01580

**throes of contagion** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/throes_of_contagion.lua)

NPC candidates 340702

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/throes_of_contagion.lua#L3) Chromotoxin |
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/throes_of_contagion.lua#L4) Chlorotoxin |
| file · - | — | [L5 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/throes_of_contagion.lua#L5) Precipitoxin |
| randomize\_corpse · - | — | SetAppearance 3 |
| player\_task\_before\_update · 20>23 | e.task\_id == dz\_task\_id and toxin → inv:HasItem(toxin.item\_id, 1, bit.bor(InventoryWhere.Cursor, InventoryWhere.Personal)) ~= -1 | RemoveItem variable toxin.item\_id |
| player\_task\_before\_update · 20>23>26 | e.task\_id == dz\_task\_id and toxin → inv:HasItem(toxin.item\_id, 1, bit.bor(InventoryWhere.Cursor, InventoryWhere.Personal)) ~= -1 → not toxin.done and toxin.item\_id == 60271 | spawn2 a\_corpse · 340000, 0, 0, 811.0, -505.0, 142.0, 127.0 • randomize\_corpse randomize\_corpse corpse |
| player\_task\_before\_update · 20>23>30 | e.task\_id == dz\_task\_id and toxin → inv:HasItem(toxin.item\_id, 1, bit.bor(InventoryWhere.Cursor, InventoryWhere.Personal)) ~= -1 → not toxin.done and toxin.item\_id == 60270 | spawn2 a\_corpse · 340004, 0, 0, -628.0, -519.0, 328.0, 352.0 • randomize\_corpse randomize\_corpse corpse |
| player\_task\_before\_update · 20>23>34 | e.task\_id == dz\_task\_id and toxin → inv:HasItem(toxin.item\_id, 1, bit.bor(InventoryWhere.Cursor, InventoryWhere.Personal)) ~= -1 → not toxin.done and toxin.item\_id == 60272 | signal \_ · 340702, 1 |
| player\_task\_before\_update · 20>38 | e.task\_id == dz\_task\_id and toxin → otherwise | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/throes_of_contagion.lua#L39) variable |
| zone\_signal · - | — | [L46 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/throes_of_contagion.lua#L46) 20, Thundercrest, minutes, deadly, toxins, three, fill |
| zone\_signal · - | — | set\_timer "fail\_timer", eq.seconds("20m") \* 1000 |
| zone\_timer · - | — | [L51 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/throes_of_contagion.lua#L51) Thundercrest, Immediately, evacuate |
| zone\_timer · 61 | e.timer == "fail\_timer" | set\_timer "repeat", 60 \* 1000 |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal 340702 zone\_signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 340702 zone\_timer |
| event\_encounter\_load · - | — | register\_player\_event Event.task\_before\_update player\_task\_before\_update |

## I01581

**tiorpat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua)

NPC candidates 336061, 336058, 336057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Tiorpat\_Spawn · - | — | set\_timer 'spawnscript', 6 \* 1000 |
| Tiorpat\_Spawn · - | — | set\_timer 'flavor', 300 \* 1000 |
| Tiorpat\_Timer · 16 | e.timer == 'flavor' | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L17) Tiorpat, Tornwing, invaders, ruined, shouts, lands, lying · request • [L18 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L18) Dragorn, against, already, haven't, realist, chance · question • set\_timer 'flavor2', 300 \* 1000 • stop\_timer 'flavor' |
| Tiorpat\_Timer · 21 | e.timer == 'flavor2' | [L22 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L22) Tiorpat, Tornwing, subjugation, heartless, monsters, remember, people · question • [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L23) Dragorn, sympathetic, relive, shouts, times • set\_timer 'flavor3', 300 \* 1000 • stop\_timer 'flavor2' |
| Tiorpat\_Timer · 26 | e.timer == 'flavor3' | [L27 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L27) Tiorpat, Tornwing, invaders, rather, shouts, slave, thumb • [L28 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L28) Dragorn, needlessly, sacrifices, follows, realist, shouts · conflict • set\_timer 'flavor4', 300 \* 1000 • stop\_timer 'flavor3' |
| Tiorpat\_Timer · 31 | e.timer == 'flavor4' | [L32 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L32) Tiorpat, Tornwing, Drive, shouts, stand, it's, last, late • [L33 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L33) Dragorn, Death, sympathetic, invaders, shouts · conflict • set\_timer 'flavor', 600 \* 1000 • stop\_timer 'flavor4' |
| Tiorpat\_Timer · 36 | e.timer == 'depop' | stop\_timer 'depop' • depop\_all 336058 • depop\_all 336057 • depop\_all 336059 • depop\_all 336060 • depop\_with\_timer 336061 |
| Tiorpat\_Timer · 44>48 | e.timer == 'link' → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 336058 or npc.NPCTypeID == 336057) | AddToHateList NPC.HateRandom, 1 |
| Tiorpat\_Timer · 52 | e.timer == 'adds' | [L53 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L53) Tiorpat, Tornwing, brother, shouts • signal a\_Dragorn\_realist · 336058, 1 • signal a\_Dragorn\_heckler · 336057, 1 |
| Tiorpat\_Timer · 59 | e.timer == 'spawnscript' | spawn2 eq.ChooseRandom(336059,336060), 0, 0, -467, 530, -217.75, 320 • spawn2 eq.ChooseRandom(336059,336060), 0, 0, -372, 471, -217.75, 360 • spawn2 eq.ChooseRandom(336059,336060), 0, 0, -274, 470, -217.75, 184 • spawn2 eq.ChooseRandom(336059,336060), 0, 0, -420, 701, -209.75, 144 • spawn2 eq.ChooseRandom(336059,336060), 0, 0, -263, 673, -217.75, 16 • spawn2 eq.ChooseRandom(336059,336060), 0, 0, -230, 579, -217.75, 368 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -389, 612, -217.75, 248 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -146, 450, -217.75, 376 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -437, 312, -142.75, 288 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -374, 397, -215.625, 176 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -311, 723, -217.75, 50 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -193, 582, -216.25, 376 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -289, 324, -217.75, 104 • spawn2 eq.ChooseRandom(336058,336057), 0, 0, -469, 422, -208.375, 488 • stop\_timer 'spawnscript' |
| Tiorpat\_Signal · 80 | e.signal==1 | [L83 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L83) Tiorpat, Tornwing, Dragorn, threatened, afraid, shouts, you've, wrong • stop\_timer 'flavor' • stop\_timer 'flavor2' • stop\_timer 'flavor3' • stop\_timer 'flavor4' • set\_timer 'depop', 1200 \* 1000 |
| Tiorpat\_Combat · 93 | e.joined | set\_timer 'link', 5 \* 1000 • set\_timer 'adds', 20 \* 1000 |
| Tiorpat\_Combat · 99 | otherwise | stop\_timer 'link' • stop\_timer 'adds' |
| Add\_Signal · 107>109 | add\_sequence == 0 → NPC:CastToNPC().X == -389 | [L113 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L113) Tornwing, shouts, fight, honor, side · variable |
| Add\_Signal · 118>119 | add\_sequence == 1 → NPC.X == -146 | [L123 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L123) Tornwing, shouts, fight, honor, side · variable |
| Add\_Signal · 127>128 | add\_sequence == 2 → NPC.X == -437 | [L132 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L132) Tornwing, shouts, fight, honor, side · variable |
| Add\_Signal · 135>136 | add\_sequence == 3 → NPC.X == -374 | [L140 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L140) Tornwing, shouts, fight, honor, side · variable |
| Add\_Signal · 143>144 | add\_sequence == 4 → NPC.X == -311 | [L148 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L148) Tornwing, shouts, fight, honor, side · variable |
| Add\_Signal · 151>152 | add\_sequence == 5 → NPC.X == -193 | [L156 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L156) Tornwing, shouts, fight, honor, side · variable |
| Add\_Signal · 159>160 | add\_sequence == 6 → NPC.X == -289 | [L164 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L164) Tornwing, shouts, fight, honor, side · variable |
| Add\_Signal · 167>168 | add\_sequence == 7 → NPC.X == -469 | [L172 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tiorpat.lua#L172) Tornwing, shouts, fight, honor, side · variable |
| Tiorpat\_Death · - | — | depop\_all 336058 |
| Tiorpat\_Death · - | — | depop\_all 336057 |
| Tiorpat\_Death · - | — | depop\_all 336059 |
| Tiorpat\_Death · - | — | depop\_all 336060 |
| event\_encounter\_load · - | — | register\_npc\_event 'tiorpat' Event.spawn 336061 Tiorpat\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'tiorpat' Event.combat 336061 Tiorpat\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'tiorpat' Event.timer 336061 Tiorpat\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'tiorpat' Event.signal 336061 Tiorpat\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'tiorpat' Event.death\_complete 336061 Tiorpat\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'tiorpat' Event.signal 336058 Add\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'tiorpat' Event.signal 336057 Add\_Signal |

## I01582

**tmcv** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua)

NPC candidates 298014, 298055, 298113, 298209

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Tunat\_Second\_Spawn · - | — | set\_next\_hp\_event 90 |
| Tunat\_Second\_Death · - | — | signal zone\_status · 298223, 298055 |
| Tunat\_Second\_Death · - | — | signal zone\_status · 298223, 2 |
| Tunat\_Second\_HP · 23 | e.hp\_event == 90 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L32) shimmers, changes, eyes • signal zone\_status · 298223, 1 • stop\_timer "Spell\_Tunat\_Haste" • spawn2 an\_ukun\_juxtapincer · 298044, 0, 0, 334, -117, 21, 280 • spawn2 an\_ukun\_lifebleeder · 298043, 0, 0, 356, -154, 21, 356 • spawn2 an\_ukun\_manasipper · 298042, 0, 0, 353, -201, 21, 434 • spawn2 an\_ukun\_ragehound · 298041, 0, 0, 322, -215, 21, 496 • set\_timer "Spell\_PXK\_SC", 2 \* 1000 • set\_timer "Spell\_PXK\_WOR", 60 \* 1000 • set\_next\_hp\_event 80 |
| Tunat\_Second\_HP · 52 | e.hp\_event == 80 | [L60 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L60) shimmers, changes, eyes • stop\_timer "Spell\_PXK\_SC" • stop\_timer "Spell\_PXK\_WOR" • set\_timer "pkk\_adds", 30 \* 1000 • set\_timer "Spell\_PKK\_DV", 2 \* 1000 • set\_timer "Spell\_PKK\_SC", 5 \* 1000 • set\_timer "Spell\_PKK\_WOTI", 10 \* 1000 • set\_next\_hp\_event 70 |
| Tunat\_Second\_HP · 80 | e.hp\_event == 70 | [L89 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L89) shimmers, changes, eyes • stop\_timer "Spell\_PKK\_DV" • stop\_timer "Spell\_PKK\_SC" • stop\_timer "Spell\_PKK\_WOTI" • stop\_timer "pkk\_adds" • set\_timer "prt\_adds", 30 \* 1000 • set\_timer "Spell\_PRT\_DV", 2 \* 1000 • set\_timer "Spell\_PRT\_WOTI", math.random(10,20) \* 1000 • set\_next\_hp\_event 60 |
| Tunat\_Second\_HP · 107 | e.hp\_event == 60 | [L115 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L115) shimmers, changes, eyes • stop\_timer "Spell\_PRT\_DV" • stop\_timer "Spell\_PRT\_WOTI" • stop\_timer "prt\_adds" • set\_timer "zmkp\_powerup\_first", 35 \* 1000 • set\_next\_hp\_event 50 |
| Tunat\_Second\_HP · 133 | e.hp\_event == 50 | [L140 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L140) shimmers, changes, eyes • stop\_timer "zmkp\_powerup\_repeat" • set\_timer "Spell\_ZMYV\_AOH", 60 \* 1000 • set\_next\_hp\_event 40 |
| Tunat\_Second\_HP · 157 | e.hp\_event == 40 | [L164 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L164) shimmers, changes, eyes • stop\_timer "Spell\_ZMYV\_AOH" • set\_timer "ZMMD\_Adds", 20 \* 1000 • set\_next\_hp\_event 30 |
| Tunat\_Second\_HP · 179 | e.hp\_event == 30 | [L183 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L183) shimmers, changes, eyes • set\_timer "zmsb\_rage", 30 \* 1000 • set\_next\_hp\_event 20 |
| Tunat\_Second\_HP · 196 | e.hp\_event == 20 | [L204 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L204) shimmers, changes, eyes • [L205 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L205) While, anticipated, underlings, exhausted, fleeting, stronger • stop\_timer "zmsb\_rage" • stop\_timer "zmsb\_rage\_over" • set\_timer "tunat\_rage", 30 \* 1000 • set\_timer "Spell\_Tunat\_Haste", 2 \* 1000 • CastSpell 4740, NPC.ID • set\_timer "Spells\_Tunat\_Final1", 20 \* 1000 • set\_timer "Spells\_Tunat\_Final2", 35 \* 1000 • set\_next\_hp\_event 15 |
| Tunat\_First\_Death · - | — | [L228 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L228) Tunat, Muram, Cuu, Vauax, tunat'muram, disappears, explosion, against, ancient |
| Tunat\_First\_Death · - | — | [L229 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L229) Kneel, doppelganger, continent, numbered, strength, struggle · hunt, conflict |
| Tunat\_First\_Death · - | — | spawn2 #Tunat\`Muram\_Cuu\_Vauax · 298055, 0, 0, 309, -170.8, 21.3, 118.8 |
| Tunat\_First\_Death · - | — | depop\_all 298113 |
| Tunat\_First\_Death · - | — | depop\_all 298209 |
| Tunat\_First\_Spawn · - | — | signal zone\_status · 298223, 2 |
| Tunat\_First\_Spawn · - | — | set\_next\_hp\_event 90 |
| Tunat\_First\_Spawn · - | — | spawn2 an\_ukun\_biledrinker · 298209, 0, 0, 445, -203, 25, 34 |
| Tunat\_First\_Spawn · - | — | spawn2 an\_ukun\_biledrinker · 298209, 0, 0, 447, -139, 25, 198 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 500.00, -152.00, 23.75, 112 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 507.00, -172.00, 23.75, 112 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 498.00, -193.00, 23.75, 112 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 476.00, -242.00, 23.75, 246 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 428.00, -242.00, 23.75, 246 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 454.00, -242.00, 23.75, 246 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 478.00, -100.00, 23.75, 28 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 454.00, -100.00, 23.75, 28 |
| Tunat\_First\_Spawn · - | — | spawn2 Living\_Phylactery · 298113, 0, 0, 431.00, -100.00, 23.75, 28 |
| Tunat\_First\_HP · 257 | e.hp\_event == 90 | signal zone\_status · 298223, 1 • set\_next\_hp\_event 40 |
| Tunat\_First\_HP · 260 | e.hp\_event == 40 | signal an\_ukun\_biledrinker · 298209, 1 |
| Tunat\_Second\_Timer · 267 | e.timer == "pkk\_adds" | spawn2 an\_ikaav\_hatchling · 298013, 0, 0, 334, -117, 21, 280 • spawn2 an\_ikaav\_hatchling · 298013, 0, 0, 356, -154, 21, 356 • spawn2 an\_ikaav\_hatchling · 298013, 0, 0, 353, -201, 21, 434 • spawn2 an\_ikaav\_hatchling · 298013, 0, 0, 322, -215, 21, 496 |
| Tunat\_Second\_Timer · 273 | e.timer == "prt\_adds" | spawn2 an\_unstable\_construct · 298045, 0, 0, 334, -117, 21, 280 • spawn2 an\_unstable\_construct · 298045, 0, 0, 356, -154, 21, 356 • spawn2 an\_unstable\_construct · 298045, 0, 0, 353, -201, 21, 434 • spawn2 an\_unstable\_construct · 298045, 0, 0, 322, -215, 21, 496 • spawn2 an\_unstable\_construct · 298045, 0, 0, 322, -225, 21, 496 |
| Tunat\_Second\_Timer · 279 | e.timer == "zmkp\_powerup\_first" | stop\_timer "zmkp\_powerup\_first" • set\_timer "zmkp\_powerup\_repeat", 35 \* 1000 |
| Tunat\_Second\_Timer · 295 | e.timer == "zmkp\_powerup\_repeat" | [L297 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L297) Zun, Muram, Kvxe, Pirik, stronger, focuses, grows |
| Tunat\_Second\_Timer · 302 | e.timer == "ZMMD\_Adds" | stop\_timer "ZMMD\_Adds" • spawn2 Zun\`Muram\_Mordl\_Delt · 298050, 0, 0, 334, -117, 21, 280 • spawn2 Zun\`Muram\_Mordl\_Delt · 298050, 0, 0, 356, -154, 21, 356 |
| Tunat\_Second\_Timer · 306 | e.timer == "zmsb\_rage" | [L307 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L307) Zun, Muram, Shaldn, Boc, enters, starts, blind, mouth, foam • stop\_timer "zmsb\_rage" • set\_timer "zmsb\_rage\_over", 25 \* 1000 |
| Tunat\_Second\_Timer · 313 | e.timer == "zmsb\_rage\_over" | [L314 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L314) Zun, Muram, Shaldn, Boc, weakened, looks, ends, rage • stop\_timer "zmsb\_rage\_over" • set\_timer "zmsb\_rage", 30 \* 1000 |
| Tunat\_Second\_Timer · 320 | e.timer == "tunat\_rage" | [L321 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L321) Tunat, Muram, Cuu, Vuaux, enters, starts, blind, mouth, foam • stop\_timer "tunat\_rage" • set\_timer "tunat\_rage\_over", 25 \* 1000 |
| Tunat\_Second\_Timer · 327 | e.timer == "tunat\_rage\_over" | [L328 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L328) Tunat, Muram, Cuu, Vuaux, weakened, looks, ends, rage • stop\_timer "tunat\_rage\_over" • set\_timer "tunat\_rage", 30 \* 1000 |
| Tunat\_Second\_Timer · 334 | e.timer == "wipe\_check2" | signal zone\_status · 298223, 2 • depop\_all 298044 • depop\_all 298043 • depop\_all 298042 • depop\_all 298041 • depop\_all 298048 • depop\_all 298045 • depop\_all 298209 • depop\_all 298050 • depop\_all 298013 • spawn2 #Tunat\`Muram\_Cuu\_Vauax · 298055, 0, 0, 309, -170.8, 21.3, 118.8 • depop |
| Tunat\_Second\_Timer · 354 | e.timer == "Spell\_Tunat\_Haste" | stop\_timer "Spell\_Tunat\_Haste" • set\_timer "Spell\_Tunat\_Haste", 30 \* 1000 |
| Tunat\_Second\_Timer · 354>356 | e.timer == "Spell\_Tunat\_Haste" → NPC.HPRatio \> 90 or NPC.HPRatio \< 20 | CastSpell 4740, NPC.ID |
| Tunat\_Second\_Timer · 362 | e.timer == "Spell\_PXK\_SC" | stop\_timer "Spell\_PXK\_SC" • CastedSpellFinished 4729, NPC.HateTop • set\_timer "Spell\_PXK\_SC", math.random(45,60) \* 1000 |
| Tunat\_Second\_Timer · 367 | e.timer == "Spell\_PXK\_WOR" | CastedSpellFinished 4728, NPC.HateTop |
| Tunat\_Second\_Timer · 371 | e.timer == "Spell\_PKK\_DV" | stop\_timer "Spell\_PKK\_DV" • CastedSpellFinished 889, NPC.HateTop • set\_timer "Spell\_PKK\_DV", 30 \* 1000 |
| Tunat\_Second\_Timer · 376 | e.timer == "Spell\_PKK\_SC" | stop\_timer "Spell\_PKK\_SC" • CastedSpellFinished 852, NPC.HateTop • set\_timer "Spell\_PKK\_SC", math.random(35,45) \* 1000 |
| Tunat\_Second\_Timer · 381 | e.timer == "Spell\_PKK\_WOTI" | stop\_timer "Spell\_PKK\_WOTI" • CastedSpellFinished 888, NPC.HateTop • set\_timer "Spell\_PKK\_WOTI", math.random(30,60) \* 1000 |
| Tunat\_Second\_Timer · 387 | e.timer == "Spell\_PRT\_DV" | stop\_timer "Spell\_PRT\_DV" • CastedSpellFinished 889, NPC.HateTop • set\_timer "Spell\_PRT\_DV", math.random(30,60) \* 1000 |
| Tunat\_Second\_Timer · 392 | e.timer == "Spell\_PRT\_WOTI" | stop\_timer "Spell\_PRT\_WOTI" • CastedSpellFinished 888, NPC.HateTop • set\_timer "Spell\_PRT\_WOTI", math.random(60,180) \* 1000 |
| Tunat\_Second\_Timer · 398 | e.timer == "Spell\_ZMYV\_AOH" | stop\_timer "Spell\_ZMYV\_AOH" • set\_timer "Spell\_ZMYV\_AOH", 60 \* 1000 |
| Tunat\_Second\_Timer · 416 | e.timer == "Spells\_Tunat\_Final1" | CastedSpellFinished eq.ChooseRandom(4727, 4729, 852), NPC.HateRandom |
| Tunat\_Second\_Timer · 422 | e.timer == "Spells\_Tunat\_Final2" | CastedSpellFinished eq.ChooseRandom(751, 4739, 4728), NPC.HateRandom |
| Tunat\_Second\_Combat · 431 | e.joined | stop\_timer "wipe\_check2" • set\_timer "Spell\_Tunat\_Haste", 2 \* 1000 |
| Tunat\_Second\_Combat · 434 | otherwise | set\_timer "wipe\_check2", 300 \* 1000 |
| Tunat\_First\_Combat · 440 | e.joined | [L441 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L441) destroyed, chambers, officers, defiled, marrow • set\_timer "lp\_store", eq.ChooseRandom(40, 49, 50, 65, 111) \* 1000 • stop\_timer "wipe\_check1" |
| Tunat\_First\_Combat · 444 | otherwise | set\_timer "wipe\_check1", 300 \* 1000 |
| Tunat\_First\_Timer · 450 | e.timer == "lp\_store" | [L452 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L452) phylacteries, transferred, portion, moment, pauses • stop\_timer "lp\_store" • CastSpell 4448, lp\_mob.ID, 1, 2 • set\_timer "lp\_heal", 30 \* 1000 |
| Tunat\_First\_Timer · 461 | e.timer == "lp\_heal" | [L471 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tmcv.lua#L471) phylactery, staggers, portion, spirit, stored • stop\_timer "lp\_heal" • set\_timer "lp\_store", eq.ChooseRandom(40, 49, 50, 65, 111) \* 1000 • CastSpell 4448, NPC.ID, 1, 3 • SetHP tunat\_hp + tunat\_heal |
| Tunat\_First\_Timer · 473 | e.timer == "wipe\_check1" | signal zone\_status · 298223, 2 • depop • depop\_all 298113 • depop\_all 298209 • spawn2 #Tunat\`Muram\_Cuu\_Vauax · 298014, 0, 0, 462, -171, 32, 16 |
| LP\_Combat · 485 | e.joined | set\_timer "lp\_ae", 30 \* 1000 |
| LP\_Timer · 495 | e.timer == "lp\_ae" | CastSpell 5546, NPC.Target.ID |
| Ukun\_Spawn · - | — | signal an\_ukun\_biledrinker · 298209, 2, 2 \* 1000 |
| Ukun\_Signal · 510 | e.signal == 2 | SetAppearance 3 |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.spawn 298014 Tunat\_First\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.death\_complete 298014 Tunat\_First\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.hp 298014 Tunat\_First\_HP |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.timer 298014 Tunat\_First\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.combat 298014 Tunat\_First\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.spawn 298055 Tunat\_Second\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.combat 298055 Tunat\_Second\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.death\_complete 298055 Tunat\_Second\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.hp 298055 Tunat\_Second\_HP |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.timer 298055 Tunat\_Second\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.combat 298113 LP\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.death 298113 LP\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.timer 298113 LP\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.spawn 298209 Ukun\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "tmcv" Event.signal 298209 Ukun\_Signal |

## I01583

**tools** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tools.lua)

NPC candidates 286104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_sludgeworker(), 0, 0, -170.0, 804.0, -16.0, 132.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, 577.0, 2408.0, -16.0, 511.0 • get\_insect get\_insect |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, 534.0, 2428.0, -16.0, 68.0 • get\_insect get\_insect |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_sludgeworker(), 0, 0, 517.0, 2442.0, -16.0, 107.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 745.0, 2446.0, -3.0, 394.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 700.0, 2415.0, -3.0, 4.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 773.0, 2501.0, -16.0, 386.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, 759.0, 2574.0, -16.0, 396.0 • get\_insect get\_insect |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_sludgeworker(), 0, 0, 733.0, 2648.0, -16.0, 324.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 634.0, 2664.0, -16.0, 251.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 590.0, 2606.0, -3.0, 261.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 592.0, 2559.0, -2.0, 264.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 524.0, 2541.0, -3.0, 134.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 529.0, 2586.0, -2.0, 257.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 644.0, 2783.0, 27.0, 77.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 646.0, 2894.0, 39.0, 129.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 768.0, 2901.0, 43.0, 394.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_spirit(), 0, 0, 779.0, 2799.0, 43.0, 254.0 • get\_spirit get\_spirit |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, 107.0, 470.25, -11.125, 0.0 • get\_insect get\_insect |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, -478.375, 763.625, -54.875, 0.0 • get\_insect get\_insect |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, -598.125, 328.25, -55.125, 0.0 • get\_insect get\_insect |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_watermob(), 0, 0, 117.5, 1354.25, -79.25, 0.0 • get\_watermob get\_watermob |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_watermob(), 0, 0, -47.875, 1293.625, -89.0, 0.0 • get\_watermob get\_watermob |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, 574.375, 1354.375, 1.75, 0.0 • get\_insect get\_insect |
| spawn\_non\_tool\_rooms · - | — | spawn2 get\_insect(), 0, 0, 845.875, 1779.5, -13.875, 0.0 • get\_insect get\_insect |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, 61.0, 98.0, -16.0, 255.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, 154.0, 167.0, -16.0, 258.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, 254.0, 85.0, -16.0, 389.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, -94.0, 55.0, -16.0, 509.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, -99.0, 153.0, -16.0, 139.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, -91.0, -59.0, -16.0, 129.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, 7.0, -71.0, -16.0, 4.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | spawn2 get\_sludgeworker(), 0, 0, 114.0, -75.0, -16.0, 2.0 • get\_sludgeworker get\_sludgeworker |
| spawn\_sludgeworker\_room · - | — | SetEntityVariable "has\_tools", "1" |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -624.0, 157.0, -58.0, 387.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -681.0, 111.0, -60.75, 125.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -767.0, 109.0, -58.0, 191.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -751.0, 29.0, -58.0, 142.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -750.0, -86.0, -58.0, 138.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -751.0, -154.0, -58.0, 73.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -694.0, -162.0, -58.0, 6.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -595.0, -141.0, -58.0, 15.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -508.0, -145.0, -58.0, 459.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -502.0, -68.0, -57.0, 390.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -508.0, 11.0, -51.0, 380.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -592.0, 13.0, -51.0, 503.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -585.0, 127.0, -45.0, 387.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -501.0, 114.0, -51.0, 329.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -602.0, -90.0, -74.0, 477.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -559.0, -11.0, -74.0, 341.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -716.0, -89.0, -72.0, 122.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | spawn2 get\_insect(), 0, 0, -674.0, 14.0, -74.0, 128.0 • get\_insect get\_insect |
| spawn\_cocoon\_room · - | — | SetEntityVariable "has\_tools", "1" |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 1083.0, 887.0, -1.0, 374.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 962.0, 897.0, -1.0, 126.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 891.0, 899.0, -1.0, 207.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 916.0, 701.0, -1.0, 85.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 977.0, 677.0, -1.0, 511.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 1074.0, 677.0, -1.0, 509.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 1110.0, 775.0, -1.0, 380.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 1019.0, 854.0, -17.0, 510.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | spawn2 get\_spirit(), 0, 0, 1026.0, 703.0, -15.0, 268.0 • get\_spirit get\_spirit |
| spawn\_waterwheel\_room · - | — | SetEntityVariable "has\_tools", "1" |
| trigger\_spawn · 149 | npc.valid and npc\_id ~= NPC.NPCTypeID and npc\_id ~= 286098 | Depop false |
| trigger\_spawn · - | — | spawn\_sludgeworker\_room spawn\_sludgeworker\_room |
| trigger\_spawn · - | — | spawn\_cocoon\_room spawn\_cocoon\_room |
| trigger\_spawn · - | — | spawn\_waterwheel\_room spawn\_waterwheel\_room |
| trigger\_spawn · - | — | spawn\_non\_tool\_rooms spawn\_non\_tool\_rooms |
| spirit\_death · 163 | tool\_event\_started and NPC:EntityVariableExists("has\_tools") | [L165 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tools.lua#L165) \[Alej's Stone Breaking Powder Bag\] · Alej's, Stone, Breaking, Powder, Bag, acquired, glimpse, corner, spirit, catch · variable • [L165 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tools.lua#L165) Alej's, Stone, Breaking, Powder, Bag • signal Alej\_Leraji · 286098, 1 |
| sludgeworker\_death · 170 | tool\_event\_started and NPC:EntityVariableExists("has\_tools") | [L172 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tools.lua#L172) \[Alej's Stone Melding Orb\] · Alej's, Stone, Melding, Orb, acquired, appears, crashes, settles, sparkle · variable • [L172 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tools.lua#L172) Alej's, Stone, Melding, Orb • signal Alej\_Leraji · 286098, 1 |
| insect\_death · 177 | tool\_event\_started and NPC:EntityVariableExists("has\_tools") | [L179 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tools.lua#L179) \[Alej's Stone Shaping Sceptre\] · Alej's, Stone, Shaping, Sceptre, revealing, acquired, ground, seemed, wasn't · variable • [L179 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tools.lua#L179) Alej's, Stone, Shaping, Sceptre • signal Alej\_Leraji · 286098, 1 |
| event\_encounter\_load · - | — | register\_npc\_event "tools" Event.spawn 286104 trigger\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "tools" Event.death\_complete spirits\[i\] spirit\_death |
| event\_encounter\_load · - | — | register\_npc\_event "tools" Event.death\_complete sludgeworkers\[i\] sludgeworker\_death |
| event\_encounter\_load · - | — | register\_npc\_event "tools" Event.death\_complete insects\[i\] insect\_death |

## I01584

**totd** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/totd.lua)

NPC candidates 293220, 293153, 293210, 293177, 293179, 293186, 293187

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Bones\_Death · 17 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293112) | unique\_spawn ##Pixtt\_Priest\_Summoner · 293220, 0, 0, -1414, 656, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293177, 0, 0, -1423, 705, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293179, 0, 0, -1409, 683, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293186, 0, 0, -1423, 611, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293187, 0, 0, -1409, 619, -453, 385 |
| Bones\_Death · 25 | otherwise | unique\_spawn ##Pixtt\_Dire\_Summoner · 293153, 0, 0, -1414, 656, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293177, 0, 0, -1423, 705, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293179, 0, 0, -1409, 683, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293186, 0, 0, -1423, 611, -453, 385 • unique\_spawn Pixtt\_Priest\_Guardian · 293187, 0, 0, -1409, 619, -453, 385 |
| Priest\_Spawn · - | — | set\_timer "depop", 15 \* 60 \* 1000 |
| Priest\_Timer · 41 | e.timer == "depop" | stop\_timer "depop" • depop\_all 293220 • depop\_all 293153 • depop\_all 293177 • depop\_all 293179 • depop\_all 293186 • depop\_all 293187 |
| Priest\_Death · - | — | depop\_with\_timer 293112 |
| Trash\_Death · 73 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293177) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293179) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293186) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(293187) | signal ##Pixtt\_Priest\_Summoner · 293220, 1 • signal ##Pixtt\_Dire\_Summoner · 293153, 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.spawn 293220 Priest\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.timer 293220 Priest\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.combat 293220 Priest\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.signal 293220 Priest\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.death\_complete 293220 Priest\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.spawn 293153 Priest\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.timer 293153 Priest\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.combat 293153 Priest\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.signal 293153 Priest\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.death\_complete 293210 Bones\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.death\_complete 293177 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.death\_complete 293179 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.death\_complete 293186 Trash\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'totd' Event.death\_complete 293187 Trash\_Death |

## I01585

**tracking the kirin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tracking_the_kirin.lua)

NPC candidates 338402

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| footprint\_combat · 37 | e.joined | depop |
| footprint\_combat · 37>43 | e.joined → current\_footprint \< #footprints + 1 | [L44 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tracking_the_kirin.lua#L44) Unusual, footprints, searching, ground, keep, seen · directions • spawn2 Unusual\_footprints · 338402, 0, 0, footprint.x, footprint.y, footprint.z, footprint.h |
| footprint\_combat · 37>47 | e.joined → otherwise | [L48 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/tracking_the_kirin.lua#L48) found • unique\_spawn Elusive\_Kirin · 338419, 0, 0, -6.0, 935.0, 40.0, 259.0 |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 338402 footprint\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 338402 footprint\_combat |

## I01586

**trumpy** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua)

NPC candidates 1042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SunsaConversation · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L6) \[dragon\] · Time, Bwah, dragon, drain, mean |
| SunsaConversation · 10 | sunsa.valid | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L11) Trumpy, little, sick |
| BrunoConversation · - | — | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L22) Outta, lummox |
| BrunoConversation · - | — | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L30) Yeah, little, creep, fall, hope |
| GuardBerenConversationOne · 36 | beren.valid and beren.X == -145 and beren.Y == -247 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L37) Heh, Enjoy, boys, burp • [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L41) \[Trumpy\] · Curse, Trumpy |
| GuardBerenConversationOne · 36>45 | beren.valid and beren.X == -145 and beren.Y == -247 → corshin.valid | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L46) Shhhhh, Kane, yesterday, dropping, talking, little, washed · directions, question |
| FarenConversation · - | — | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L60) Fishboy, Bwah, dropped |
| FarenConversation · - | — | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L68) \[tacklebox / dwarf\] · Huh, tacklebox, rotten, can't, dwarf, swim · question |
| FarenConversation · - | — | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L76) \[Skippy\] · Better, Skippy, learning, start |
| FarenConversation · - | — | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L84) Skippy |
| GuardBerenConversationTwo · - | — | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L89) Heh, loser |
| GuardBerenConversationTwo · 92 | beren.valid and beren.X == -145 and beren.Y == -247 | [L93 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L93) \[brother\] · brother, dungeon, throw, butt, care • [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/trumpy.lua#L96) Peh, brother's, beating, deserve, eating, richly · request, gratitude, question |
| TrumpyWaypoint · 108 | e.wp == 11 | DoAnim 1 |
| TrumpySpawn · - | — | set\_timer "trumpy\_hb", 100 |
| event\_encounter\_load · - | — | register\_npc\_event "trumpy" Event.waypoint\_arrive 1042 TrumpyWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "trumpy" Event.timer 1042 TrumpyHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "trumpy" Event.spawn 1042 TrumpySpawn |

## I01587

**ture** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ture.lua)

NPC candidates 317003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Ture\_Combat · 50 | e.joined | set\_timer "wanton", math.random(30,60) \* 1000 • set\_timer "breath", math.random(10,30) \* 1000 • set\_timer "aeramp\_warn", math.random(30,60) \* 1000 |
| Ture\_Combat · 54 | otherwise | stop\_timer "wanton" • stop\_timer "breath" • stop\_timer "aeramp\_warn" |
| Ture\_Timer · 63 | e.timer == "wanton" | CastSpell 1250, NPC.Target.ID • set\_timer "wanton", 75 \* 1000 |
| Ture\_Timer · 66 | e.timer == "breath" | CastSpell eq.ChooseRandom(5804,5806,5807), NPC.Target.ID • set\_timer "breath", 30 \* 1000 |
| Ture\_Timer · 69 | e.timer == "aeramp\_warn" | [L70 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ture.lua#L70) Ture, attackers, surveys, roars, fury • set\_timer "aeramp\_warn", 60 \* 1000 • set\_timer "aeramp\_on", 6 \* 1000 |
| Ture\_Timer · 73 | e.timer == "aeramp\_on" | [L75 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ture.lua#L75) Ture's, frenzy, eyes, goes, head, roll • stop\_timer "aeramp\_on" • set\_timer "aeramp\_off", 10\*1000 |
| Ture\_Timer · 82 | e.timer == "aeramp\_off" | [L84 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/ture.lua#L84) Ture, regains, calms, focus • stop\_timer "aeramp\_off" |
| Ture\_Death · - | — | signal zone\_status · 317116, 317003 |
| event\_encounter\_load · - | — | register\_npc\_event 'ture' Event.combat 317003 Ture\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'ture' Event.timer 317003 Ture\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'ture' Event.death\_complete 317003 Ture\_Death |

## I01588

**vallon event** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vallon_event.lua)

NPC candidates 214083, 214112, 202368

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Vallon\_Spawn · - | — | signal #vallon\_controller · vz\_controller\_id, 1, 1 \* 1000 |
| Vallon\_Spawn · 15 | NPC.SpawnPointID == 369024 | SetLevel 75 |
| Vallon\_Combat · 21 | e.joined | set\_next\_hp\_event 61 |
| Vallon\_HP · 27 | e.hp\_event == 61 and not final\_round | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vallon_event.lua#L29) figures, shadows, fades, shape, five • signal #vallon\_controller · vz\_controller\_id, 10 • depop\_with\_timer |
| Vallon\_Signal · - | — | set\_timer "reset", 20 \* 60 \* 1000 |
| Vallon\_Timer · 44>45 | e.timer == "reset" → not NPC:IsEngaged() | signal #vallon\_controller · vz\_controller\_id, 99 • depop\_all fake\_vallon\_id • depop |
| Vallon\_Timer · 44>50 | e.timer == "reset" → otherwise | stop\_timer e.timer • set\_timer "reset", 30 \* 1000 |
| Vallon\_Death · - | — | spawn2 A\_Planar\_Projection · pp\_id, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| Vallon\_Death · - | — | signal #vallon\_controller · vz\_controller\_id, 99 |
| vz\_controller\_Signal · 68>69 | e.signal == 1 → vz\_counter \< 5 and started | signal Vallon\_Zek · vallon\_id, 1 |
| vz\_controller\_Signal · 68>71 | e.signal == 1 → vz\_counter == 5 and started | signal Vallon\_Zek · vallon\_id, 2 |
| vz\_controller\_Signal · 75 | e.signal == 10 | spawn\_wave spawn\_wave e |
| spawn\_wave · 91 | i == rng | spawn2 Vallon\_Zek · vallon\_id, 0, 0, -640 + math.random(-50,50), 1980 + math.random(-50,50), 230, 128 |
| spawn\_wave · 93 | otherwise | spawn2 #Vallon\_Zek · fake\_vallon\_id, 0, 0, -640 + math.random(-50,50), 1980 + math.random(-50,50), 230, 128 |
| PP\_Spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| PP\_Timer · 105 | e.timer == "depop" | depop |
| PP\_Say · 112>113 | e.message:findi("hail") and qglobals.pop\_tactics\_vallon == nil and pp\_counter \< 72 → tonumber(qglobals.pop\_poi\_behometh\_flag) == 1 | [L114 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vallon_event.lua#L114) Maelin, Starpyre's, Vallon, projection, thoughts, closely, possess, realize · request • [L115 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vallon_event.lua#L115) character, receive, flag |
| PP\_Say · 112>116 | e.message:findi("hail") and qglobals.pop\_tactics\_vallon == nil and pp\_counter \< 72 → otherwise | [L117 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vallon_event.lua#L117) Planar, Projection, Vallon, Zek, existence, impressed, grateful, flicker, death · conflict • [L118 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vallon_event.lua#L118) character, receive, flag |
| PP\_Say · 112 | e.message:findi("hail") and qglobals.pop\_tactics\_vallon == nil and pp\_counter \< 72 | set\_global "pop\_tactics\_vallon", "1", 5, "F" |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.spawn vallon\_id Vallon\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.combat vallon\_id Vallon\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.hp vallon\_id Vallon\_HP |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.timer vallon\_id Vallon\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.signal vallon\_id Vallon\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.death\_complete vallon\_id Vallon\_Death |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.spawn vz\_controller\_id vz\_controller\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.signal vz\_controller\_id vz\_controller\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.spawn pp\_id PP\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.timer pp\_id PP\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event "vallon\_event" Event.say pp\_id PP\_Say |

## I01589

**vesthon** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vesthon.lua)

NPC candidates 123173, 123174, 123175, 123176, 123177, 123178, 123179, 123180, 123181, 123182, 123183, 123184, 123185, 123186, 123187, 123188, 123189

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box 1408, 1108, -1248, -848 |
| VesthSpawn · - | — | SetAppearance 3 • spawn2 #Hsagra\`s\_Relics · 123174, 0, 0, -1048, 1285, 2, 510 |
| VesthSpawn · - | — | spawn2 #Xeegarn\`s\_lich · 123175, 0, 0, -1005, 1314, 2, 346 |
| VesthSpawn · - | — | spawn2 #Malikor\_Vikthule · 123176, 0, 0, -1009, 1288, 2, 382 |
| VesthSpawn · - | — | spawn2 #Puella\_Opalis\`\_lich · 123177, 0, 0, -1013, 1254, 2, 442 |
| VesthSpawn · - | — | spawn2 #Jalor\_Silin · 123178, 0, 0, -1044, 1214, 2, 506 |
| VesthSpawn · - | — | spawn2 #Locis\_V\`Sek\`s\_lich · 123179, 0, 0, -1084, 1230, 2, 116 |
| VesthSpawn · - | — | spawn2 #Ilishu\_Julque · 123180, 0, 0, -1107, 1269, 2, 224 |
| VesthSpawn · - | — | spawn2 #Amilia\_Verisue\`s\_lich · 123181, 0, 0, -1096, 1317, 2, 332 |
| VesthSpawn · - | — | spawn2 Xeegarn\`s\_minion · 123182, 0, 0, -992, 1325, 2, 341 |
| VesthSpawn · - | — | spawn2 Xeegarn\`s\_minion · 123182, 0, 0, -987, 1316, 2, 350 |
| VesthSpawn · - | — | spawn2 Malikor\`s\_minion · 123183, 0, 0, -989, 1296, 2, 376 |
| VesthSpawn · - | — | spawn2 Malikor\`s\_minion · 123183, 0, 0, -989, 1282, 2, 386 |
| VesthSpawn · - | — | spawn2 Puella\`s\_minion · 123184, 0, 0, -991, 1256, 2, 396 |
| VesthSpawn · - | — | spawn2 Puella\`s\_minion · 123184, 0, 0, -996, 1230, 2, 423 |
| VesthSpawn · - | — | spawn2 Jalor\`s\_minion · 123185, 0, 0, -1034, 1195, 2, 505 |
| VesthSpawn · - | — | spawn2 Jalor\`s\_minion · 123185, 0, 0, -1047, 1192, 2, 503 |
| VesthSpawn · - | — | spawn2 Locis\`\_minion · 123186, 0, 0, -1102, 1194, 2, 78 |
| VesthSpawn · - | — | spawn2 Locis\`\_minion · 123186, 0, 0, -1101, 1204, 2, 112 |
| VesthSpawn · - | — | spawn2 Ilishu\`s\_minion · 123187, 0, 0, -1125, 1257, 2, 222 |
| VesthSpawn · - | — | spawn2 Ilishu\`s\_minion · 123187, 0, 0, -1128, 1268, 2, 226 |
| VesthSpawn · - | — | spawn2 Amilia\`s\_minion · 123188, 0, 0, -1127, 1310, 2, 288 |
| VesthSpawn · - | — | spawn2 Amilia\`s\_minion · 123188, 0, 0, -1120, 1333, 2, 318 |
| VesthSpawn · - | — | set\_timer "despawn", 7200000 |
| VesthDeath · 94 | event\_active | depop\_all 123174 • spawn2 #The\_Dracoliche\_of\_Hsagra · 123189, 0, 0, -1048, 1285, 2, 510 |
| VesthTimer · - | — | depop\_all 123175 |
| VesthTimer · - | — | depop\_all 123176 |
| VesthTimer · - | — | depop\_all 123177 |
| VesthTimer · - | — | depop\_all 123178 |
| VesthTimer · - | — | depop\_all 123179 |
| VesthTimer · - | — | depop\_all 123180 |
| VesthTimer · - | — | depop\_all 123181 |
| VesthTimer · - | — | depop\_all 123182 |
| VesthTimer · - | — | depop\_all 123183 |
| VesthTimer · - | — | depop\_all 123184 |
| VesthTimer · - | — | depop\_all 123185 |
| VesthTimer · - | — | depop\_all 123186 |
| VesthTimer · - | — | depop\_all 123187 |
| VesthTimer · - | — | depop\_all 123188 |
| VesthTimer · - | — | depop |
| RelicsSpawn · - | — | set\_timer "despawn", 600000 |
| RelicsTimer · - | — | depop |
| LichSpawn · - | — | set\_next\_hp\_event 80 |
| LichDeath · - | — | depop\_all minions\[NPC.NPCTypeID\] |
| MinionSpawn · - | — | set\_timer "leash", 6000 |
| MinionDeath · - | — | spawn2 NPC.NPCTypeID, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH |
| MinionTimer · 160 | not leash\_box:contains(NPC.X, NPC.Y) | [L161 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vesthon.lua#L161) recalled, loudly, master, moans • signal Xeegarn\`s\_minion · 123182, 1 • signal Malikor\`s\_minion · 123183, 1 • signal Puella\`s\_minion · 123184, 1 • signal Jalor\`s\_minion · 123185, 1 • signal Locis\`\_minion · 123186, 1 • signal Ilishu\`s\_minion · 123187, 1 • signal Amilia\`s\_minion · 123188, 1 |
| DracDeath · - | — | set\_global "drac\_cooldown", "1", 0, "m20" |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123173 VesthSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123173 VesthDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123173 VesthTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123174 RelicsSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123174 RelicsTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123175 LichSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123176 LichSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123177 LichSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123178 LichSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123179 LichSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123180 LichSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123181 LichSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123175 LichDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123176 LichDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123177 LichDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123178 LichDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123179 LichDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123180 LichDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123181 LichDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.hp 123175 LichHp |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.hp 123176 LichHp |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.hp 123177 LichHp |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.hp 123178 LichHp |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.hp 123179 LichHp |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.hp 123180 LichHp |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.hp 123181 LichHp |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123182 MinionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123183 MinionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123184 MinionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123185 MinionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123186 MinionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123187 MinionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.spawn 123188 MinionSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123182 MinionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123183 MinionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123184 MinionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123185 MinionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123186 MinionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123187 MinionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123188 MinionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123182 MinionTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123183 MinionTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123184 MinionTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123185 MinionTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123186 MinionTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123187 MinionTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.timer 123188 MinionTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.signal 123182 MinionSignal |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.signal 123183 MinionSignal |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.signal 123184 MinionSignal |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.signal 123185 MinionSignal |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.signal 123186 MinionSignal |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.signal 123187 MinionSignal |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.signal 123188 MinionSignal |
| event\_encounter\_load · - | — | register\_npc\_event "vesthon" Event.death\_complete 123189 DracDeath |

## I01590

**volkaras bite** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/volkaras_bite.lua)

NPC candidates 341063, 341064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Volkara\_Combat · 11 | e.joined | set\_next\_hp\_event 80 |
| Volkara\_Combat · 13 | otherwise | stop\_timer "egg\_spawn" • set\_timer "Combat", 15 \* 1000 • set\_timer "Respawn", 20 \* 1000 |
| Volkara\_HP · 22 | e.hp\_event == 80 or e.hp\_event == 60 or e.hp\_event == 40 or e.hp\_event == 20 or e.hp\_event == 10 | [L32 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/volkaras_bite.lua#L32) Volkara, causing, ceiling, stamps, eggs, fall • set\_next\_hp\_event hp\_event • set\_timer "egg\_spawn", 1 |
| Volkara\_Timer · 38>40 | e.timer == "egg\_spawn" → egg\_client.valid | spawn2 Egg\_Sack · 341064, 0, 0, egg\_clientx, egg\_clienty, egg\_clientz, egg\_clienth |
| Volkara\_Timer · 38>40>44 | e.timer == "egg\_spawn" → egg\_client.valid → egg\_count == 5 | stop\_timer 'egg\_spawn' |
| Volkara\_Timer · 49 | e.timer == "Combat" | depop\_all 341065 • depop\_all 341064 • stop\_timer "Combat" |
| Volkara\_Timer · 53 | e.timer == "Respawn" | depop 341063 • spawn2 Volkara · 341063, 0, 0, -1952.39, -1877.55, -156.35, 93.0 |
| Egg\_Spawn · - | — | set\_timer "Hatch", 30 \* 1000 |
| Egg\_Timer · 65 | e.timer == "Hatch" | [L66 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/volkaras_bite.lua#L66) Egg, Sac, releasing, spiders, bursts, open • spawn2 Magma\_Spiderling · 341065, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Magma\_Spiderling · 341065, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 341063 Volkara\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.hp 341063 Volkara\_HP |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat 341063 Volkara\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 341063 Volkara\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn 341064 Egg\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer 341064 Egg\_Timer |

## I01591

**vxed** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/vxed.lua)

NPC candidates 290057, 290058, 290060, 290061, 290064, 290063, 290015, 290028, 290056, 290021, 290026, 290036, 290049, 290052, 290033, 290001, 290013, 290032, 290037, 290039, 290053, 290014, 290016, 290011, 290030, 290029, 290038, 290046, 290012, 290022, 290008, 290047, 290048, 290051, 290009, 290005, 290043, 290045, 290025, 290035, 290003, 290055, 290017, 290018, 290034, 290010, 290027, 290041, 290006, 290004, 290066, 290023, 290024, 290031, 290002, 290007, 290000, 290019, 290020, 290054, 290067, 290040, 290042, 290044, 290050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| npc\_death · 4>7 | kill\_count \< 50 → kill\_count \>= 50 | spawn2 #Stonespiritist\_Ekikoa · 290062, 0, 0, -1137.00, 246.00, 469.97, 405.00 |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290057 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290058 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290060 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290061 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290064 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290063 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290015 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290028 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290056 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290021 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290026 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290036 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290049 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290052 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290033 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290001 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290013 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290032 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290037 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290039 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290053 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290014 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290016 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290011 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290030 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290029 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290038 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290046 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290012 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290022 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290008 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290047 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290048 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290051 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290009 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290005 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290043 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290045 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290025 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290035 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290003 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290055 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290017 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290018 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290034 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290010 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290027 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290041 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290006 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290004 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290066 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290023 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290024 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290031 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290002 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290007 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290000 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290019 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290020 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290054 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290067 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290040 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290042 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290044 npc\_death |
| event\_encounter\_load · - | — | register\_npc\_event "vxed" Event.death\_complete 290050 npc\_death |

## I01592

**war** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/war.lua)

NPC candidates 301017, 301043, 301042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Mini\_Death · 6 | el:IsMobSpawnedByNpcTypeID(301042) and not el:IsMobSpawnedByNpcTypeID(301017) and not el:IsMobSpawnedByNpcTypeID(301043) | spawn2 Guardian\_of\_Kaavi · 301017, 0, 0, 625, -735, -747, 288 • spawn2 Guardian\_of\_Kaavi · 301017, 0, 0, 676, -631, -748, 280 • spawn2 Guardian\_of\_Kaavi · 301017, 0, 0, 442, -607, -758, 456 • spawn2 Guardian\_of\_Kaavi · 301017, 0, 0, 422, -696, -753, 384 |
| War\_Timer · 23 | e.timer == 'reset' | Depop • spawn2 War\_Caller\_Kaavi · 301042, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| War\_Timer · 26 | e.timer == 'spawnevent' | stop\_timer 'spawnevent' • spawn2 Sentry\_of\_Kaavi · 301043, 0, 0, 625, -735, -747, 288 • spawn2 Sentry\_of\_Kaavi · 301043, 0, 0, 676, -631, -748, 280 • spawn2 Sentry\_of\_Kaavi · 301043, 0, 0, 442, -607, -758, 456 • spawn2 Sentry\_of\_Kaavi · 301043, 0, 0, 422, -696, -753, 384 • spawn2 Sentry\_of\_Kaavi · 301043, 0, 0, 714, -708, -753, 368 • spawn2 Sentry\_of\_Kaavi · 301043, 0, 0, 343, -626, -758, 232 |
| War\_Spawn · - | — | set\_timer 'spawnevent', 3 \* 1000 |
| event\_encounter\_load · - | — | register\_npc\_event 'war' Event.death\_complete 301017 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'war' Event.death\_complete 301043 Mini\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'war' Event.spawn 301042 War\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'war' Event.timer 301042 War\_Timer |

## I01593

**web of lies** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua)

**Inputs** · future / treasure / kill / other(.\*)reason / surrender / choose(.\*) not

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| move\_guards · 58>59 | guard.valid and guard.NPCTypeID == npc\_ids.flameguard → not messaged | [L60 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L60) Flameguard, Yours, concerned, strength, wisdom, elder, looks |
| move\_guards · 58>65 | guard.valid and guard.NPCTypeID == npc\_ids.flameguard → spawngroup == 280015 or spawngroup == 280018 | MoveTo 636.75, -3445.0, -357.0, 261.75, true |
| move\_guards · 58>67 | guard.valid and guard.NPCTypeID == npc\_ids.flameguard → spawngroup == 280014 or spawngroup == 280017 | MoveTo 631.125, -3510.375, -355.0, 265.5, true |
| move\_guards · 58>69 | guard.valid and guard.NPCTypeID == npc\_ids.flameguard → spawngroup == 280020 or spawngroup == 280021 | MoveTo 615.875, -3558.75, -353.625, 282.5, true |
| shala\_spawn · 78 | dark\_reign\_task\_ids\[eq.get\_dz\_task\_id()\] | depop • unique\_spawn npc\_ids.nera, 0, 0, 557.0, -2926.0, -356.75, 260.0 |
| shala\_signal · 87 | e.signal == signal.respond\_fools | [L88 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L88) Shala, Belen, Bloody, chance, fools, peace, ruin, says |
| shala\_signal · 89 | e.signal == signal.respond\_future | [L90 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L90) Shala, Belen, Don't, listen, says • signal\_npc signal\_npc npc\_ids.keentooth, signal.respond\_silence |
| nera\_signal · 98 | e.signal == signal.respond\_fools | [L99 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L99) Nera, Goodlocks, Bloody, chance, fools, peace, ruin, says |
| nera\_signal · 100 | e.signal == signal.respond\_future | [L101 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L101) Nera, Goodlocks, done, says, stop • signal\_npc signal\_npc npc\_ids.keentooth, signal.respond\_silence |
| keentooth\_signal · 109 | e.signal == signal.respond\_silence | [L110 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L110) \[treasure / kill / other reason\] · Keentooth, Tribal, Elder, Silence, creatures, entertain, bringers, continue, speaking · hunt, directions, conflict, question |
| signal\_npc · 123 | npc.valid and target\_id == npc\_ids.shala | shala\_signal shala\_signal { self = npc, signal = cmd } |
| signal\_npc · 125 | npc.valid and target\_id == npc\_ids.nera | nera\_signal nera\_signal { self = npc, signal = cmd } |
| signal\_npc · 127 | npc.valid and target\_id == npc\_ids.keentooth | keentooth\_signal keentooth\_signal { self = npc, signal = cmd } |
| keentooth\_spawn · - | — | set\_timer "process", 5 \* 1000 |
| keentooth\_timer · - | — | get\_clients get\_clients |
| keentooth\_timer · 147 | cur\_state == state.none and in\_start\_area | [L148 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L148) Nera, understand, ancient, forward, goblin, speaks |
| keentooth\_timer · 150 | cur\_state == state.start | [L151 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L151) Keentooth, Halt, Prove, Put, misunderstanding, conflict, possible, believe, between · standing |
| keentooth\_timer · 153>156 | cur\_state \>= state.wait and cur\_state ~= state.kill and in\_check\_area → check\_weapons(clients) | [L158 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L158) Keentooth, Tribal, Elder, Kill, invaders, trusted, knew, says · hunt • signal\_npc signal\_npc enemy\_id, signal.respond\_fools • signal\_npc signal\_npc enemy\_id, signal.kos • signal npc\_ids.flameguard, signal.kos |
| keentooth\_timer · 153>163 | cur\_state \>= state.wait and cur\_state ~= state.kill and in\_check\_area → cur\_state == state.wait | [L165 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L165) \[future\] · Keentooth, destruction, motivation, certainly, approval, creature · conflict |
| keentooth\_timer · 168 | cur\_state == state.wait and warn\_state == warn.none and warn\_elapsed | [L169 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L169) Keentooth, Join, decision, masters, decide, shouts, along |
| keentooth\_timer · 172 | cur\_state == state.wait and warn\_state == warn.decide and warn\_elapsed | [L173 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L173) Keentooth, Indecision, weaknesses, destroyed, greatest, invaders, patience |
| keentooth\_timer · 176 | cur\_state == state.wait and warn\_state == warn.impatient and warn\_elapsed | [L177 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L177) Keentooth, cooperation, open-handed, considered, enemies, shouts |
| keentooth\_timer · 180 | cur\_state == state.wait and warn\_state == warn.cooperate and warn\_elapsed | [L181 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L181) Keentooth, Leave, frustration, immediately, decision, shouts · standing |
| keentooth\_timer · 184 | (cur\_state == state.wait and warn\_state == warn.leave and warn\_elapsed) or cur\_state == state.kill | [L185 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L185) Keentooth, Kill, Halfling, consider, creature, happened, invaders, shouts · hunt • signal\_npc signal\_npc enemy\_id, signal.kos • signal npc\_ids.flameguard, signal.kos |
| keentooth\_say · 200>201 | e.message:findi("future") → is\_dark\_reign | [L202 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L202) Keentooth, Tribal, Elder, misunderstanding, responsible, regardless, halfling, happened · directions |
| keentooth\_say · 200>203 | e.message:findi("future") → otherwise | [L204 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L204) Keentooth, Tribal, Elder, responsible, regardless, conflict, happened, actions · directions |
| keentooth\_say · 200 | e.message:findi("future") | signal\_npc signal\_npc enemy\_id, signal.respond\_future |
| keentooth\_say · 207 | e.message:findi("treasure") | [L208 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L208) Keentooth, Tribal, Elder, Leave, immediately, surprise, masters, desire, live · standing |
| keentooth\_say · 210 | e.message:findi("kill") | [L211 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L211) Keentooth, Tribal, Elder, arrogance, myself, kill, says · hunt |
| keentooth\_say · 213 | e.message:findi("other(.\*)reason") | move\_guards move\_guards |
| keentooth\_say · 213>215 | e.message:findi("other(.\*)reason") → is\_dark\_reign | [L216 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L216) \[surrender / choose not\] · Keentooth, Tribal, Elder, Halfling, compatriots, emaciated, surrender, invaders, invading · request, standing, question |
| keentooth\_say · 213>217 | e.message:findi("other(.\*)reason") → otherwise | [L218 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L218) \[surrender / choose not\] · Keentooth, Tribal, Elder, Elf, compatriots, emaciated, surrender, invaders, invading · request, standing, question |
| keentooth\_say · 220 | e.message:findi("surrender") | [L221 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L221) Keentooth, Tribal, Elder, Leave, convinced, elaborate, potential, surrender, unclaimed · request, standing |
| keentooth\_say · 222 | e.message:findi("choose(.\*) not") | [L223 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/web_of_lies.lua#L223) Keentooth, Tribal, Elder, suspected, already, proven, home, says |
| enemy\_combat · 229>238 | e.joined → npc.valid | AddToHateList NPC.HateRandom |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn npc\_ids.shala shala\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat npc\_ids.shala enemy\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat npc\_ids.nera enemy\_combat |
| event\_encounter\_load · - | — | register\_npc\_event Event.signal npc\_ids.flameguard flameguard\_signal |
| event\_encounter\_load · - | — | register\_npc\_event Event.spawn npc\_ids.keentooth keentooth\_spawn |
| event\_encounter\_load · - | — | register\_npc\_event Event.timer npc\_ids.keentooth keentooth\_timer |
| event\_encounter\_load · - | — | register\_npc\_event Event.say npc\_ids.keentooth keentooth\_say |
| event\_encounter\_load · - | — | register\_npc\_event Event.combat npc\_ids.keentooth enemy\_combat |

## I01594

**zmkp** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua)

NPC candidates 298029, 298125, 298126, 298127, 298128

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ZMKP\_Spawn · - | — | spawn2 #Balance\_of\_Speed · 298125, 0, 0, 412.0, -714.0, -4.125, 454 |
| ZMKP\_Spawn · - | — | spawn2 #Balance\_of\_Defense · 298126, 0, 0, 339.0, -714.0, -4.125, 88 |
| ZMKP\_Spawn · - | — | spawn2 #Balance\_of\_Fury · 298127, 0, 0, 412.0, -646.0, -4.125, 318 |
| ZMKP\_Spawn · - | — | spawn2 #Balance\_of\_Rage · 298128, 0, 0, 339.0, -646.0, -4.125, 190 |
| ZMKP\_Spawn · - | — | set\_next\_hp\_event 90 |
| ZMKP\_Combat · 44 | e.joined | [L45 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L45) Show, strongest, warrior, victim, fools |
| ZMKP\_Combat · 46 | otherwise | set\_timer "wipecheck", 1 \* 1000 |
| ZMKP\_Timer · 52 | e.timer == 'balance' | stop\_timer e.timer • stop\_timer "wipecheck" • signal #Balance\_of\_Speed · 298125, 1 • signal #Balance\_of\_Defense · 298126, 1 • signal #Balance\_of\_Fury · 298127, 1 • signal #Balance\_of\_Rage · 298128, 1 |
| ZMKP\_Timer · 52>86 | e.timer == 'balance' → failed | [L87 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L87) Kvxe's, impressive, already, balance, failure, scales |
| ZMKP\_Timer · 52>88 | e.timer == 'balance' → otherwise | [L89 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L89) Kvxe's, balanced, trembles, gather, scales, fails · request |
| ZMKP\_Timer · 52>94 | e.timer == 'balance' → math.floor(NPC.HPRatio) \<= (target\_hp - 10) | [L97 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L97) Kvxe, meditation, battle, enters, state • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Timer · 52>105 | e.timer == 'balance' → otherwise | set\_next\_hp\_event target\_hp |
| ZMKP\_Timer · 110>113 | e.timer == "wipecheck" → not client:IsClient() | depop\_all 298125 • depop\_all 298126 • depop\_all 298127 • depop\_all 298128 • spawn2 Zun\`Muram\_Kvxe\_Pirik · 298029, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop • signal zone\_status · 298223, 2 |
| ZMKP\_Hp · 129 | e.hp\_event == 90 | [L133 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L133) Kvxe, meditation, battle, enters, state • signal zone\_status · 298223, 1 • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Hp · 142 | e.hp\_event == 80 | [L143 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L143) Kvxe, meditation, battle, enters, state • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Hp · 153 | e.hp\_event == 70 | [L154 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L154) Kvxe, meditation, battle, enters, state • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Hp · 164 | e.hp\_event == 60 | [L165 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L165) Kvxe, meditation, battle, enters, state • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Hp · 175 | e.hp\_event == 50 | [L176 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L176) Kvxe, meditation, battle, enters, state • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Hp · 186 | e.hp\_event == 40 | [L187 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L187) Kvxe, meditation, battle, enters, state • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Hp · 197 | e.hp\_event == 30 | [L198 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L198) Kvxe, meditation, battle, enters, state • set\_timer "balance", ZMKP\_Balance\_Timer • signal #Balance\_of\_Speed · 298125, 2 • signal #Balance\_of\_Defense · 298126, 2 • signal #Balance\_of\_Fury · 298127, 2 • signal #Balance\_of\_Rage · 298128, 2 |
| ZMKP\_Hp · 208 | e.hp\_event == 20 | [L209 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L209) Kvxe, accelerates, seething, combat, enters, speed |
| ZMKP\_Death · - | — | signal zone\_status · 298223, 298029 |
| ZMKP\_Death · - | — | depop\_all 298125 |
| ZMKP\_Death · - | — | depop\_all 298126 |
| ZMKP\_Death · - | — | depop\_all 298127 |
| ZMKP\_Death · - | — | depop\_all 298128 |
| ZMKP\_Death · - | — | signal zone\_status · 298223, 2, 1000 |
| ZMKP\_Signal\_Balance · 245 | e.signal == 1 | SetHP NPC.MaxHP |
| ZMKP\_Signal\_Balance · 245>251 | e.signal == 1 → NPC.HPRatio \<= (target\_hp - 3) | [L262 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L262) balance, falling · variable |
| ZMKP\_Signal\_Balance · 264 | e.signal == 2 | set\_next\_hp\_event target\_hp + 3 • SetHP NPC.MaxHP |
| ZMKP\_Hp\_Balance · 278 | e.hp\_event == (target\_hp + 3) | [L289 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L289) tipping, favor, seems · variable • set\_next\_hp\_event target\_hp - 3 |
| ZMKP\_Hp\_Balance · 291 | e.hp\_event == (target\_hp - 3) | [L302 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmkp.lua#L302) balance, falling · variable |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.spawn 298029 ZMKP\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.combat 298029 ZMKP\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.timer 298029 ZMKP\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.hp 298029 ZMKP\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.signal 298029 ZMKP\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.death\_complete 298029 ZMKP\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.spawn 298125 ZMKP\_Spawn\_Speed |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.spawn 298126 ZMKP\_Spawn\_Defense |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.spawn 298127 ZMKP\_Spawn\_Fury |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.spawn 298128 ZMKP\_Spawn\_Rage |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.signal 298125 ZMKP\_Signal\_Balance |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.signal 298126 ZMKP\_Signal\_Balance |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.signal 298127 ZMKP\_Signal\_Balance |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.signal 298128 ZMKP\_Signal\_Balance |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.hp 298125 ZMKP\_Hp\_Balance |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.hp 298126 ZMKP\_Hp\_Balance |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.hp 298127 ZMKP\_Hp\_Balance |
| event\_encounter\_load · - | — | register\_npc\_event 'zmkp' Event.hp 298128 ZMKP\_Hp\_Balance |

## I01595

**zmmd** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua)

NPC candidates 298020, 298050, 298051, 298052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ZMMD\_Spawn · - | — | set\_next\_hp\_event 90 |
| ZMMD\_Combat · 18 | e.joined | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua#L19) Show, strongest, warrior, victim, fools |
| ZMMD\_Combat · 20 | otherwise | set\_timer "wipecheck", 1 \* 1000 |
| ZMMD\_Activate · 27 | adds\_killed \> 0 and hp\_event \> 0 | SetHP NPC.MaxHP \* tonumber(hp\_array\[hp\_event\]\[adds\_killed\]) |
| ZMMD\_Activate · - | — | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua#L31) Mordl's, infused, injured, quickly, appear, begins |
| ZMMD\_Activate · - | — | SetAppearance 0 |
| ZMMD\_Activate · - | — | stop\_timer "wipecheck" |
| ZMMD\_Inactivate · - | — | SetAppearance 3 |
| ZMMD\_Timer · 45 | e.timer == "zmmd\_kite" | stop\_timer e.timer • depop\_all 298050 • depop\_all 298051 • depop\_all 298052 • ZMMD\_Activate ZMMD\_Activate e |
| ZMMD\_Timer · 51>54 | e.timer == "wipecheck" → not client:IsClient() | signal zone\_status · 298223, 2 • depop\_all 298050 • depop\_all 298051 • depop\_all 298052 • depop\_all 298053 • spawn2 Zun\`Muram\_Mordl\_Delt · 298020, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| ZMMD\_Hp · 69 | e.hp\_event == 90 | [L72 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua#L72) Zun, Muram, Mordl, Delt's, releasing, creature, massive, smaller, appear • signal zone\_status · 298223, 1 • set\_next\_hp\_event 70 • ZMMD\_Inactivate ZMMD\_Inactivate e • spawn2 Zun\`Muram\_Mordl\_Delt · 298050, 0, 0, 367, 130, -6.7, 370 • spawn2 Zun\`Muram\_Mordl\_Delt · 298050, 0, 0, 367, 151, -6.7, 394 • set\_timer "zmmd\_kite", kite\_time \* 1000 |
| ZMMD\_Hp · 82 | e.hp\_event == 70 | [L85 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua#L85) Zun, Muram, Mordl, Delt's, Three, releasing, creature, previous, another, massive · standing • set\_next\_hp\_event 50 • ZMMD\_Inactivate ZMMD\_Inactivate e • spawn2 Zun\`Muram\_Mordl\_Delt · 298051, 0, 0, 367, 130, -6.7, 370 • spawn2 Zun\`Muram\_Mordl\_Delt · 298051, 0, 0, 367, 151, -6.7, 394 • spawn2 Zun\`Muram\_Mordl\_Delt · 298051, 0, 0, 367, 171, -6.7, 394 • set\_timer "zmmd\_kite", kite\_time \* 1000 |
| ZMMD\_Hp · 94 | e.hp\_event == 50 | [L97 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua#L97) Zun, Muram, Mordl, Delt's, Four, releasing, creature, previous, another, massive · standing • set\_next\_hp\_event 30 • ZMMD\_Inactivate ZMMD\_Inactivate e • spawn2 Zun\`Muram\_Mordl\_Delt · 298052, 0, 0, 367, 130, -6.7, 370 • spawn2 Zun\`Muram\_Mordl\_Delt · 298052, 0, 0, 367, 151, -6.7, 394 • spawn2 Zun\`Muram\_Mordl\_Delt · 298052, 0, 0, 367, 170, -6.7, 394 • spawn2 Zun\`Muram\_Mordl\_Delt · 298052, 0, 0, 367, 110, -6.7, 394 • set\_timer "zmmd\_kite", kite\_time \* 1000 |
| ZMMD\_Hp · 107 | e.hp\_event == 30 | [L108 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua#L108) Zun, Muram, Mordl, Delt's, Mordl's, infused, injured, quickly, appear, begins • [L109 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmmd.lua#L109) Mordl, desperation, drained, smaller, visibly, effort • spawn2 Zun\`Muram\_Mordl\_Delt · 298053, 0, 0, 367, 151, -6.7, 394 • spawn2 Zun\`Muram\_Mordl\_Delt · 298053, 0, 0, 367, 171, -6.7, 394 |
| ZMMD\_Signal · 120 | e.signal == 1 | ZMMD\_Activate ZMMD\_Activate e |
| ZMMD\_Death · - | — | signal zone\_status · 298223, 298020 |
| ZMMD\_Death · - | — | signal zone\_status · 298223, 2, 1000 |
| ZMMD\_Add\_Death · 132 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(298050) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(298051) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(298052) | signal Zun\`Muram\_Mordl\_Delt · 298020, 1 |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.spawn 298020 ZMMD\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.combat 298020 ZMMD\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.timer 298020 ZMMD\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.hp 298020 ZMMD\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.signal 298020 ZMMD\_Signal |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.death\_complete 298020 ZMMD\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.death\_complete 298050 ZMMD\_Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.death\_complete 298051 ZMMD\_Add\_Death |
| event\_encounter\_load · - | — | register\_npc\_event 'zmmd' Event.death\_complete 298052 ZMMD\_Add\_Death |

## I01596

**zmsb** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmsb.lua)

NPC candidates 298018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ZMSB\_Spawn · - | — | set\_next\_hp\_event 90 |
| ZMSB\_Combat · 6 | e.joined | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmsb.lua#L7) Show, strongest, warrior, victim, fools • set\_timer "rage", 35 \* 1000 • stop\_timer "reset" |
| ZMSB\_Combat · 6>10 | e.joined → NPC.HPRatio \< 90 | set\_timer "check", 1 \* 1000 |
| ZMSB\_Combat · 13 | otherwise | stop\_timer "check" • stop\_timer "rage" • stop\_timer "rage\_stop" • set\_timer "reset", 30 \* 1000 |
| ZMSB\_Timer · 23 | e.timer == "rage\_stop" | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmsb.lua#L26) Zun, Muram, Shaldn, Boc, weakened, looks, ends, rage • stop\_timer "rage\_stop" • set\_timer "rage", 35 \* 1000 |
| ZMSB\_Timer · 31 | e.timer == "rage" | [L33 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmsb.lua#L33) Zun, Muram, Shaldn, Boc, enters, starts, blind, mouth, foam • stop\_timer "rage" |
| ZMSB\_Timer · 31>34 | e.timer == "rage" → NPC.HPRatio \>= 90 | set\_timer "rage\_stop", 20 \* 1000 |
| ZMSB\_Timer · 31>39 | e.timer == "rage" → NPC.HPRatio \< 90 and NPC.HPRatio \>= 80 | set\_timer "rage\_stop", 20 \* 1000 |
| ZMSB\_Timer · 31>44 | e.timer == "rage" → NPC.HPRatio \< 80 and NPC.HPRatio \>= 70 | set\_timer "rage\_stop", 35 \* 1000 |
| ZMSB\_Timer · 31>49 | e.timer == "rage" → NPC.HPRatio \< 70 and NPC.HPRatio \>= 60 | set\_timer "rage\_stop", 35 \* 1000 |
| ZMSB\_Timer · 31>54 | e.timer == "rage" → NPC.HPRatio \< 60 and NPC.HPRatio \>= 50 | set\_timer "rage\_stop", 35 \* 1000 |
| ZMSB\_Timer · 31>59 | e.timer == "rage" → NPC.HPRatio \< 50 and NPC.HPRatio \>= 40 | set\_timer "rage\_stop", 50 \* 1000 |
| ZMSB\_Timer · 31>64 | e.timer == "rage" → NPC.HPRatio \< 40 and NPC.HPRatio \>= 30 | set\_timer "rage\_stop", 50 \* 1000 |
| ZMSB\_Timer · 31>69 | e.timer == "rage" → NPC.HPRatio \< 30 and NPC.HPRatio \>= 20 | set\_timer "rage\_stop", 65 \* 1000 |
| ZMSB\_Timer · 31>74 | e.timer == "rage" → NPC.HPRatio \< 20 and NPC.HPRatio \>= 10 | set\_timer "rage\_stop", 65 \* 1000 |
| ZMSB\_Timer · 31>79 | e.timer == "rage" → NPC.HPRatio \< 10 | set\_timer "rage\_stop", 65 \* 1000 |
| callback 88 · 85>89 | e.timer == "check" → ent:IsClient() and ent.X \< 293 or ent.X \> 448 or ent.Y \< 270 | [L93 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmsb.lua#L93) Zun, Muram, Shaldn, Boc, accept, fate, says • MovePCInstance 298, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| ZMSB\_Timer · 97 | e.timer == "reset" | stop\_timer "reset" • SetHP NPC.MaxHP • set\_next\_hp\_event 90 • signal zone\_status · 298223, 2 |
| ZMSB\_Hp · 109 | e.hp\_event == 90 | signal zone\_status · 298223, 1 • set\_timer "check", 1 \* 1000 |
| ZMSB\_Death · - | — | signal zone\_status · 298223, 298018 |
| ZMSB\_Death · - | — | signal zone\_status · 298223, 2, 1000 |
| ZMSB\_Death · - | — | [L120 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmsb.lua#L120) Step, suffering, familiar, grinding, arrival, chamber · hunt |
| event\_encounter\_load · - | — | register\_npc\_event 'zmsb' Event.spawn 298018 ZMSB\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'zmsb' Event.combat 298018 ZMSB\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'zmsb' Event.timer 298018 ZMSB\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'zmsb' Event.hp 298018 ZMSB\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'zmsb' Event.death\_complete 298018 ZMSB\_Death |

## I01597

**zmyv** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmyv.lua)

NPC candidates 298023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ZMYV\_Spawn · - | — | signal zone\_status · 298223, 2 |
| ZMYV\_Spawn · - | — | set\_next\_hp\_event 90 |
| ZMYV\_Combat · 9 | e.joined | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmyv.lua#L10) willed, cause, serve, idle, weak • set\_timer "allure", 90 \* 1000 |
| ZMYV\_Combat · 12 | otherwise | set\_timer "wipecheck", 1 \* 1000 • stop\_timer "check" • stop\_timer "allure" |
| ZMYV\_Timer · 20>22 | e.timer == "wipecheck" → not client:IsClient() | signal zone\_status · 298223, 2 • spawn2 Zun\`Muram\_Yihst\_Vor · 298023, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "memblur" • depop |
| callback 44 · 41>45 | e.timer == "check" → ent:IsClient() and ent.X \< 295 or ent.X \> 447 or ent.Y \< -560 or ent.Y \> -418 | [L49 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmyv.lua#L49) Zun, Muram, Yihst, Vor, punishment, chambers, severe, enter, leave · standing, question • MovePCInstance 298, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| ZMYV\_Hp · 57 | e.hp\_event == 90 | [L61 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmyv.lua#L61) Zun, Muram, Yihst, Vor, strength, best, says, show, true · question • signal zone\_status · 298223, 1 • set\_timer "check", 1 \* 1000 • set\_next\_hp\_event 75 |
| ZMYV\_Hp · 64 | e.hp\_event == 75 | [L66 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmyv.lua#L66) Zun, Muram, Yihst, Vor, actually, worried, worthy, foes, says · standing • set\_next\_hp\_event 50 |
| ZMYV\_Hp · 69 | e.hp\_event == 50 | [L71 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmyv.lua#L71) Zun, Muram, Yihst, Vor, intoxicating, pleasure, feeling, return, favor · request, gratitude • set\_next\_hp\_event 20 |
| ZMYV\_Hp · 74 | e.hp\_event == 20 | [L75 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/encounters/zmyv.lua#L75) Zun, Muram, Yihst, Vor's, strength, bulges, enters, blind, body |
| ZMYV\_Death · - | — | signal zone\_status · 298223, 298023 |
| ZMYV\_Death · - | — | signal zone\_status · 298223, 2, 1000 |
| event\_encounter\_load · - | — | register\_npc\_event 'zmyv' Event.spawn 298023 ZMYV\_Spawn |
| event\_encounter\_load · - | — | register\_npc\_event 'zmyv' Event.combat 298023 ZMYV\_Combat |
| event\_encounter\_load · - | — | register\_npc\_event 'zmyv' Event.timer 298023 ZMYV\_Timer |
| event\_encounter\_load · - | — | register\_npc\_event 'zmyv' Event.hp 298023 ZMYV\_Hp |
| event\_encounter\_load · - | — | register\_npc\_event 'zmyv' Event.death\_complete 298023 ZMYV\_Death |


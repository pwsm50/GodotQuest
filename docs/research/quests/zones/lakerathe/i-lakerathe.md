# Lake Rathetear · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a bandit](#i03789) · [a bone golem](#i03790) · [a failed apprentice](#i03791) · [a fallen student](#i03792) · [a royal fish](#i03793) · [a tortured soul](#i03794) · [Ancient Megalodon](#i03755) · [Cyanelle](#i03768) · [Deep](#i03769) · [Derg](#i03770) · [Egonis](#i03756) · [Eldreth](#i03771) · [Emkel Kabae](#i03772) · [Gnoll Scavenger](#i03757) · [Grud](#i03773) · [Guja Master Therik](#i03758) · [Kanthurn](#i03774) · [Kazen Fecae](#i03775) · [Kimm McShannel](#i03759) · [Kimm McShannel](#i03776) · [Kyralynn](#i03777) · [Man-eating Freshwater Shark](#i03760) · [Misty Tekcihta](#i03778) · [Natasha Whitewater](#i03761) · [Natasha Whitewater](#i03767) · [player](#i03795) · [Princess Lenya Thex](#i03779) · [Punga](#i03780) · [Ronaiar Skullmoore](#i03762) · [Rondel](#i03781) · [Rykas](#i03782) · [Shmendrik Lavawalker](#i03783) · [Taia Lyfol](#i03784) · [tainted aquagoblin](#i03766) · [tainted aquagoblin](#i03796) · [Triathalon Bike](#i03763) · [Triathalon Swim Goggles](#i03764) · [Trug](#i03785) · [Turgan](#i03786) · [Vortix](#i03787) · [Vrynn](#i03788) · [Worboli](#i03765)

## I03789

**a bandit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_bandit.lua)

NPC candidates 51077, 51083, 51078, 51079, 51106, 51082, 51075, 51114, 51107, 51134, 51081, 51133, 51105, 51076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_bandit.lua#L6) Time · conflict · variable |
| event\_death\_complete · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_bandit.lua#L11) comrades, avenge, death · hunt, conflict |

## I03790

**a bone golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_bone_golem.lua)

NPC candidates 51153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_failed\_apprentice · 51152, 0, 0, -1518.9, 347.6, 53, 197.8 |

## I03791

**a failed apprentice** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_failed_apprentice.lua)

NPC candidates 51152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |
| event\_death\_complete · - | — | spawn2 a\_tortured\_soul · 51144, 0, 0, -921, 210, 72.3, 62 |

## I03792

**a fallen student** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua)

NPC candidates 51154

**Inputs** · hail / cursed dreams / task / the way \| 2 / vision \| 1 / time \| 2 / diary / Vortix \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | qglobal qglobal e, "monk\_epic" |
| event\_say · - | — | qglobal qglobal e, "MnkPre" |
| event\_say · 16>17 | e.message:findi("hail") → monk\_epic == nil | [L18 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L18) individual, bothering, greatly • [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L19) \[cursed dreams\] · anymore, nothing, cursed, dreams, except · question |
| event\_say · 16>17>20 | e.message:findi("hail") → monk\_epic == nil → player:HasItem(10652) or mnk\_pre == "3" | set\_global "monk\_epic", "1", 5, "F" |
| event\_say · 16>17>22 | e.message:findi("hail") → monk\_epic == nil → mnk\_pre == nil | set\_global "MnkPre", "1", 5, "F" |
| event\_say · 16>25 | e.message:findi("hail") → monk\_epic == "1" | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L26) scorched, terrible, fiction, greatly, haunted · directions, conflict · variable |
| event\_say · 30>31 | e.message:findi("cursed dreams") → monk\_epic == "1" | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L32) \[vision\] · scorched, terrible, changed, forever, dreams · conflict |
| event\_say · 30>33 | e.message:findi("cursed dreams") → mnk\_pre == "1" | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L34) \[task\] · information, important, complete, believe, certain · request, standing |
| event\_say · 38 | e.message:findi("task") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L39) capabilities, enlightened, yourself, masters, gained · request, directions |
| event\_say · 42 | e.message:findi("the way") and mnk\_pre == "2" | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L43) Locate, enlightenment, darkness, remember, yourself, mirrors · request, standing |
| event\_say · 46 | monk\_epic == "1" and e.message:findi("vision") | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L47) Immortals, History, foresight, defeated, disorder, strength, stronger |
| event\_say · 50 | monk\_epic == "2" and e.message:findi("time") | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L51) \[power of the Immortals\] · Time, Immortals, threatens, someone, defeat, menace, return · request, hunt, directions, question |
| event\_say · 54 | e.message:findi("diary") | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L55) Kaiarens, Diary, Celestial, Fists, Path, Silent, Plane, Tranquility, treasures, powerful, students, fighter, further · request, directions, question · variable |
| event\_say · 58 | monk\_epic == "3" and e.message:findi("Vortix") | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L59) Danl, nothing, matter, though, truly • unique\_spawn Vortix · 203433, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 67 | Muramite Sand #48122 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L68) \[time\] · happening, defeated, couldnt, afraid, little · directions, question • set\_global "monk\_epic", "2", 5, "F" |
| event\_trade · 70 | Seal of Cedrick #48100 + Seal of Mystik #48101 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L71) \[the way\] · continue, capable, hardest, moment, needed · directions • set\_global "MnkPre", "2", 5, "F" |
| event\_trade · 73 | Medal of Identity #48102 | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_fallen_student.lua#L74) \[cursed dreams\] · Enlightened, ability, cursed, dreams, follow, truely • set\_global "MnkPre", "3", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03793

**a royal fish** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_royal_fish.lua)

NPC candidates 51011

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_royal_fish.lua#L7) understanding, flutters, thoughts, reading, staring |
| event\_trade · 13 | Fish Food #12271 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_royal_fish.lua#L14) transforms, mixture, gladly, gulps • unique\_spawn Princess\_Lenya\_Thex · 51176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • Faction Anti-mage #5001 10 • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03794

**a tortured soul** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/a_tortured_soul.lua)

NPC candidates 51144

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I03755

**Ancient Megalodon** · partial · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Ancient_Megalodon.lua)

NPC candidates 51160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | stop\_timer "depop" |

## I03768

**Cyanelle** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Cyanelle.lua)

NPC candidates 51093

**Inputs** · hail / eldreth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Cyanelle.lua#L4) greeting · variable |
| event\_say · 5>8 | e.message:findi("eldreth") → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(51025) | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Cyanelle.lua#L9) Eldreth, Sometimes, Jebeker, oxymoron, working', chuckle, company, digress · directions, greeting |

## I03769

**Deep** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Deep.lua)

NPC candidates 51044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Deep.lua#L9) ignores |
| event\_trade · 14 | player:Class() == "Monk" and Trunt's Head #1686 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Deep.lua#L15) closes, lowers, slowly, stares, looks • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Deep.lua#L16) Overthere, audience, projects, brother, discuss, granted · directions, conflict • SummonItem Trunt's Head #1686 • set\_global "Trunt", "1", 5, "F" • depop\_with\_timer |
| event\_trade · 20 | otherwise | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Deep.lua#L21) variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03770

**Derg** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Derg.lua)

NPC candidates 51046

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Derg.lua#L6) Yesterday, Jumping, Down, platform, always, bottom, breath, jumped · directions, question |

## I03756

**Egonis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Egonis.lua)

NPC candidates 51175

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13>14 | e.message:findi("hail") → necro\_pre\_active(e) and not player:HasItem(20612) | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Egonis.lua#L15) Ronaiar, Kazen, Geboron, necromancer, somewhere, decrepit, brigand, destroy · request, hunt, directions, conflict, question • unique\_spawn #Ronaiar\_Skullmoore · 51155, 0, 0, 1010, 2690, -23, 0 |
| event\_say · 13>17 | e.message:findi("hail") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Egonis.lua#L18) Unless, bothering, another, secret', secrets, suggest · standing |
| event\_trade · 25 | player:Class() == "Necromancer" and Contract of Sale #15523 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Egonis.lua#L26) Ronaiar, Kazen, Geboron, necromancer, somewhere, decrepit, brigand, destroy · request, hunt, directions, conflict, question • set\_global "NecroPre", "1", 5, "F" • unique\_spawn #Ronaiar\_Skullmoore · 51155, 0, 0, 1010, 2690, -23, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03771

**Eldreth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Eldreth.lua)

NPC candidates 51025

**Inputs** · hail / that was scary / stanos sent me / translate / pay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Eldreth.lua#L9) Leave, scoundrels, powerful, wizards, alone, annoy · standing, question |
| event\_say · 10 | e.message:findi("that was scary") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Eldreth.lua#L11) Everyone, Fish, trembling, powerful, always, detest, nobody · question |
| event\_say · 12 | e.message:findi("stanos sent me") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Eldreth.lua#L13) Stanos, Herkanor, thought, killed, nearly, case, dead · conflict, question |
| event\_say · 14 | e.message:findi("translate") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Eldreth.lua#L15) Circle, Hanns, Fox, translated, specialty, nothing, codes, wants · trade |
| event\_say · 16 | e.message:findi("pay") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Eldreth.lua#L17) Aye, 100, translate, anything, bearable, platinum, bottles · request, trade |
| event\_trade · 23 | Bottle of Milk #13087 + Bottle of Milk #13087 + Combined Parchment #28012 + platinum 100 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Eldreth.lua#L24) Hmm, Teir, Dal, Yendar, encountered, interesting, translate, document, language · request, directions • AddEXP 500 • SummonItem Scribbled Parchment #28053 • Faction Order of Three #342 20 • Faction Bloodsabers #221 -10 • Faction Guards of Qeynos #262 10 • Faction Opal Darkbriar #296 -10 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03772

**Emkel Kabae** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Emkel_Kabae.lua)

NPC candidates 51047

**Inputs** · hail / symbol of the serpent / symbol of testing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Emkel_Kabae.lua#L9) Emkel, Kabae, Kazen, apprentice, symbol |
| event\_say · 10 | e.message:findi("symbol of the serpent") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Emkel_Kabae.lua#L11) Travel, Kunark, Ssessthrass, Iksar, Master, Kazen, ascension, herbalist, consider, endeavor, gathered · directions, warning |
| event\_say · 12 | e.message:findi("symbol of testing") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Emkel_Kabae.lua#L13) interpret, conduct, testing, breach, master |
| event\_trade · 19 | Twisted Symbol of the Apprentice #20643 + Rolling Stone Moss #20649 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Emkel_Kabae.lua#L20) reaches, symbol, pulls, robes, small • AddEXP 500 • SummonItem Symbol of the Serpent #20644 |
| event\_trade · 24 | Refined Manisi Herb #20650 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Emkel_Kabae.lua#L25) Bear, studying, testing, master, symbol, worthy · standing • AddEXP 1000 • SummonItem Symbol of Testing #20647 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03757

**Gnoll Scavenger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Gnoll_Scavenger.lua)

NPC candidates 51157

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Worboli · 51156, 0 |

## I03773

**Grud** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Grud.lua)

NPC candidates 51073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Grud.lua#L7) Gimme, duffynitey, crushem, rocks, guud |
| event\_trade · 13 | Dufrenite #10073 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Grud.lua#L14) dufrenite, crushes, hands, takes, bare • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Grud.lua#L15) See source • SummonItem Crushed Dufrenite #19050 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03758

**Guja Master Therik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Guja_Master_Therik.lua)

Empty file. No dialogue inferred.

## I03774

**Kanthurn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kanthurn.lua)

NPC candidates 51096

**Inputs** · hail / rineval

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kanthurn.lua#L9) \[Rineval\] · Rineval, Talyas, heard · greeting, question · variable |
| event\_say · 10 | e.message:findi("rineval") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kanthurn.lua#L11) Rineval, Norrath, Say, however, mention, special, strange, usually |

## I03775

**Kazen Fecae** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua)

NPC candidates 51048

**Inputs** · hail / dark arts / prove / advance / symbol of apprentice \| symbol of the apprentice / reagents / symbol of testing / symbol of insanity

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L10) Leave, mortal, reason, turns, eyes, glow · standing |
| event\_say · 11>12 | e.message:findi("dark arts") → player.Class == 11 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L13) yourself, glowing, twisted, follow, light · question |
| event\_say · 11>14 | e.message:findi("dark arts") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L15) Necromancer, tortured, yourself, souls, call · question |
| event\_say · 17 | e.message:findi("prove") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L18) Sir, Edwin, Motte, Separate, pretending, plaything, wandering, recently, servants · request, conflict |
| event\_say · 19 | e.message:findi("advance") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L20) instruct, powerful, question, servants, secrets · request |
| event\_say · 21 | e.message:findi("symbol of apprentice") or e.message:findi("symbol of the apprentice") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L22) Visit, Venenzi, Oberendi, Nektulos, Forest, Retrieve, Emkel, Kabae, experiments, collecting, assistant, reagents, secrets · request, directions, conflict |
| event\_say · 23 | e.message:findi("reagents") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L24) Miragul, reagents, sorcerer, become, cheat, death · conflict |
| event\_say · 25 | e.message:findi("symbol of testing") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L26) Show, Gather, mercenaries, manipulate, creations, obstacles, promising · request, hunt |
| event\_say · 27 | e.message:findi("symbol of insanity") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L28) Drendico, Metalbones, Show, knowledge, rantings, partner, assure, fright |
| event\_trade · 34 | Head of Sir Edwin Motte #20641 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L35) \[symbol of the apprentice / advance\] · Excellent, apprentice, advance, symbol, within, ranks · request • AddEXP 5000 • SummonItem Symbol of the Apprentice #20642 |
| event\_trade · 38 | Symbol of Testing #20647 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L39) student, luck • spawn2 a\_bone\_golem · 51153, 0, 0, -1498.9, 283.8, 58.4, 115.2 |
| event\_trade · 41 | Prepared Reagent Box #20653 | [L42 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L42) horizon, stares, hands, tome • AddEXP 10000 • SummonItem Tome of Instruction #18087 |
| event\_trade · 45 | Gkzzallk in a Box #20652 | [L46 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kazen_Fecae.lua#L46) promised, scythe, wildly, flare, flies • AddEXP 10000 • SummonItem Scythe of the Shadowed Soul #20544 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | spawn2 a\_bone\_golem · 51153, 0, 0, -1498.9, 283.8, 58.4, 115.2 |

## I03759

**Kimm McShannel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua)

NPC candidates 51159

**Inputs** · elder spirit sent me \| shaman\_epic \| 1 / up to it \| shaman\_epic \| 1 / break down \| shaman\_epic \| 5 / skin \| shaman\_epic \| 5 / powder \| shaman\_epic \| 5 / tooth \| shaman\_epic \| 5 / goo \| shaman\_epic \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("elder spirit sent me") and qglobals\["shaman\_epic"\] == "1" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L7) \[up to it\] · Aye, Watch, Thar, Been, Maybe, Somethin, megalodon, prattling, somethin', creature, spirit's · question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L7) See source |
| event\_say · 8 | e.message:findi("up to it") and qglobals\["shaman\_epic"\] == "1" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L9) seaweed, search • unique\_spawn #Ancient\_Megalodon · 51160, 0, 0, 2812, -771, -199, 292 |
| event\_say · 11 | e.message:findi("break down") and qglobals\["shaman\_epic"\] == "5" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L12) \[skin  /  powder  /  tooth  /  goo\] · ingredients, difficult, medicine, retrieve, specific · request · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L12) skin • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L12) powder • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L12) tooth • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L12) See source • SummonItem ? #52922 |
| event\_say · 14 | e.message:findi("skin") and qglobals\["shaman\_epic"\] == "5" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L15) First, Kuua, Three, specimen, perfect, nicely, potion, fangs · directions |
| event\_say · 16 | e.message:findi("powder") and qglobals\["shaman\_epic"\] == "5" | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L17) Spirit, challenging, creatures, difficult, attract, coveted |
| event\_say · 18 | e.message:findi("tooth") and qglobals\["shaman\_epic"\] == "5" | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L19) suffocating, unpleasant, cooperate, revenants, marrow · directions |
| event\_say · 20 | e.message:findi("goo") and qglobals\["shaman\_epic"\] == "5" | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L21) creating, creature, produces, separate, provide · directions |
| event\_trade · 28 | ? #52926 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L29) Aye, Guess, creature, seaweed, wrapped, better, chance · request, gratitude, question • SummonItem ? #57600 |
| event\_trade · 32 | ? #57088 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L33) \[break down\] · Aye, First, Wisdom, Patience, Spirit, strengthened, carefully, returned, separate, blessed · variable • [L33 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L33) break, down • set\_global "shaman\_epic", "5", 5, "F" |
| event\_trade · 36 | ? #57560 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L37) platinum, reaches, bangle, gemmed, ground · trade • [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Kimm_McShannel.lua#L38) Perfect, Spirit, Enlightenment, expectations, beginning, platinum, surpass, return · request, trade · variable • SummonItem ? #57614 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03776

**Kimm McShannel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kimm_McShannel.lua)

Empty file. No dialogue inferred.

## I03777

**Kyralynn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua)

NPC candidates 51058

**Inputs** · hail / bracer / helm / cloak / mail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L7) \[bracer / mail / helm / cloak\] · Kyralynn, Vrynn, reagents, husband, banded, bracer, ritual · greeting · variable |
| event\_say · 8 | e.message:findi("bracer") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L9) 1, Dagnor's, Cauldron, dufrenite, elephant, requires, banded, bracer |
| event\_say · 10 | e.message:findi("helm") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L11) 1, dufrenite, ogreskin, requires, chamois, glacier |
| event\_say · 12 | e.message:findi("cloak") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L13) 1, chieftain, driftwood, dufrenite, powdered, requires |
| event\_say · 14 | e.message:findi("mail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L15) 1, Grizzleknot, dufrenite, swordfish, requires, crushed, banded |
| event\_trade · 21 | Banded Bracer #3061 + Dufrenite #10073 + Cauldron Shell #19031 + Bull Elephant Tooth #19033 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L24) crafted, bracer • AddEXP 200 • SummonItem Totemic Bracers #4945 |
| event\_trade · 25 | Banded Helm #3053 + Ground Dufrenite #19051 + Glacier Bear Pelt #19042 + Ogreskin Chamois #19040 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L28) crafted, helm • AddEXP 200 • SummonItem Totemic Helm #4947 |
| event\_trade · 29 | Banded Cloak #3058 + Powdered Dufrenite #19052 + Basalt Drake Scales #19032 + Driftwood Pipe #19035 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L32) crafted, cloak • AddEXP 200 • SummonItem Totemic Cloak #4948 |
| event\_trade · 33 | Banded Mail #3056 + Crushed Dufrenite #19050 + Lancer Swordfish Fin #19036 + Grizzleknot Bark #19044 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Kyralynn.lua#L36) breastplate, crafted • AddEXP 200 • SummonItem Totemic Breastplate #4946 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03760

**Man-eating Freshwater Shark** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Man-eating_Freshwater_Shark.lua)

NPC candidates 51158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "SharkDepop", 1800000 |
| event\_spawn · - | — | set\_next\_hp\_event 75 |
| event\_death\_complete · - | — | stop\_timer "SharkDepop" |
| event\_timer · - | — | stop\_timer "SharkDepop" |
| event\_timer · - | — | depop |
| event\_hp · 21 | e.hp\_event == 75 | set\_next\_hp\_event 50 |
| event\_hp · 24 | e.hp\_event == 50 | set\_next\_hp\_event 25 |

## I03778

**Misty Tekcihta** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Misty_Tekcihta.lua)

NPC candidates 51052

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Misty_Tekcihta.lua#L8) smiles, foot, taps |
| event\_trade · 14 | Torch of Rathe #20534 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Misty_Tekcihta.lua#L15) hands, small, ring • SummonItem Proof of Speed #20379 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03761

**Natasha Whitewater** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Natasha_Whitewater.lua)

NPC candidates 51138

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L7 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Natasha_Whitewater.lua#L7) Triumvirate, Water, Shmendrik, Lavawalker, decreed, deliver, fate · request |
| event\_spawn · - | — | signal Shmendrik\_Lavawalker · 51012, 99, 2000 |
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 13 | e.timer == "depop" | depop |
| event\_say · 32 | e.message:findi("hail") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Natasha_Whitewater.lua#L33) Riptide, returned, goblins, reaches, crown, kind · request |
| event\_trade · 39 | Damaged Goblin Crown #28046 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Natasha_Whitewater.lua#L40) Riptide, Goblins, Erudite, Omat, Vastsea, Norrath, immediately, awareness, returned, shimmer, across · request • SummonItem Ornate Sea Shell #28047 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 48 | e.signal == 199 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Natasha_Whitewater.lua#L49) existence • signal Shmendrik\_Lavawalker · 51012, 299, 2000 |
| event\_signal · 51 | e.signal == 399 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Natasha_Whitewater.lua#L52) Triumvirate, conflict, destined, waters • signal Shmendrik\_Lavawalker · 51012, 499, 2000 |

## I03767

**Natasha Whitewater** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/51138.lua)

NPC candidates 51138

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L6 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/51138.lua#L6) Triumvirate, Water, Shmendrik, Lavawalker, decreed, deliver, fate · request |
| event\_spawn · - | — | signal Shmendrik\_Lavawalker · 51012, 99, 2000 |
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 12 | e.timer == "depop" | depop |
| event\_say · 30 | e.message:findi("hail") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/51138.lua#L31) Riptide, Hopefully, returned, capable, goblins, reaches, damage · request |
| event\_trade · 37 | Damaged Goblin Crown #28046 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/51138.lua#L38) Riptide, Goblins, Erudite, Omat, Vastsea, Norrath, immediately, awareness, returned, shimmer, across · request • SummonItem Ornate Sea Shell #28047 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 46 | e.signal == 199 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/51138.lua#L47) existence • signal Shmendrik\_Lavawalker · 51012, 299, 2000 |
| event\_signal · 49 | e.signal == 399 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/51138.lua#L50) Triumvirate, conflict, destined, waters • signal Shmendrik\_Lavawalker · 51012, 499, 2000 |

## I03795

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 3>5 | NPC:Class() == "Shaman" and e.item.ID == 52926 → qglobals\["shaman\_epic"\] \>= "1" and qglobals\["shaman\_epic\_lakerathechest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "shaman\_epic\_lakerathechest", "1", 5, "F" |

## I03779

**Princess Lenya Thex** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua)

NPC candidates 51176

**Inputs** · hail / proof of allegiance / dark shackles / silent watch

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "yay", 600000 |
| event\_spawn · - | — | [L7 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L7) beautiful, princess, changes, royal, fish |
| event\_spawn · - | — | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L8) free |
| event\_spawn · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L9) motions, follow, shore, glug |
| event\_timer · 13 | e.timer == "yay" | depop |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L20) \[proof of allegiance / dark shackles\] · Teir, Dal, Show, allegiance, grateful, shackles, teir'dal, rescued · gratitude |
| event\_say · 21 | e.message:findi("proof of allegiance") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L22) \[Silent Watch\] · Silent, Watch, allegiance, proof, speak, sent |
| event\_say · 23 | e.message:findi("dark shackles") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L24) Teir, Dal, Lake, Rathetear, Highkeep, transport, shackles, teir'dal, captors, magical |
| event\_say · 25 | e.message:findi("silent watch") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L26) Silent, Watch, Royal, Family's, guardians, lesson, he'll, maybe, teach |
| event\_trade · 32 | Brass Key #20008 + Tearon's Bracer #13108 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L33) Tearon, Highkeep, Farewell, transport, swimming, amulet, powers, reward · gratitude · variable • SummonItem Royal Amulet of Thex #13109 • Faction Anti-mage #5001 10 • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • AddEXP 500 • depop |
| event\_trade · 41 | otherwise | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Princess_Lenya_Thex.lua#L42) \[dark shackles / proof of allegiance\] · allegiance, shackles, require, shackle, proof |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03780

**Punga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Punga.lua)

NPC candidates 51072

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Punga.lua#L7) Gimme, duffynitey, grindem, rocks, guud |
| event\_trade · 13 | Dufrenite #10073 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Punga.lua#L14) dufrenite, grinds, hands, takes, bare • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Punga.lua#L15) See source • SummonItem Ground Dufrenite #19051 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03762

**Ronaiar Skullmoore** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Ronaiar_Skullmoore.lua)

Empty file. No dialogue inferred.

## I03781

**Rondel** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rondel.lua)

NPC candidates 51109, 51061

**Inputs** · Hail / i am an adventurer / what other day

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rondel.lua#L6) adventurer, stranger · greeting, question |
| event\_say · 7 | e.message:findi("i am an adventurer") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rondel.lua#L8) Nothing, fisherman, explore, happens, except, though |
| event\_say · 9 | e.message:findi("what other day") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rondel.lua#L10) construction, spearfishing, happened, spearing, amazing · directions |

## I03782

**Rykas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rykas.lua)

NPC candidates 51045

**Inputs** · hail / knowledge / Magi

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rykas.lua#L9) Rykas, chronicler, knowledge, search · greeting, question · variable |
| event\_say · 10 | e.message:findi("knowledge") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rykas.lua#L11) Magi'kot, needed, learn, small, tale, task · question |
| event\_say · 12 | e.message:findi("Magi") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rykas.lua#L13) Trilith, Magi'kot, Commonlands, Search, Jahsohn, Aksot, Mastery, Words, Power, Elements, knowledge, bestowed, further, journey · request, directions • SummonItem Token of Mastery #28035 |
| event\_trade · 20 | Words of Magi\`kot #28003 + Words of Mastery #28004 + Power of the Elements #28031 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Rykas.lua#L21) Study, dedication, completed, journey, realize, speaks · directions • SummonItem Power of the Orb #18958 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03783

**Shmendrik Lavawalker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Shmendrik_Lavawalker.lua)

NPC candidates 51012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Shmendrik_Lavawalker.lua#L8) Lake, Rathe, Riptide, Lord, Bergurgle, commanding, subjects, greatly, minions, seeking · request, gratitude, greeting, conflict · variable |
| event\_trade · 14 | Lord Bergurgle's Crown #28044 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Shmendrik_Lavawalker.lua#L15) uncontrollably, features, cackles, leather, madness • SummonItem Oil of Fennin Ro #28045 • spawn2 #Natasha\_Whitewater · 51138, 0, 0, 111, 3627.3, 51, 384.8 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 23 | e.signal == 99 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Shmendrik_Lavawalker.lua#L24) Triumvirate, Tyrant, missionaries, slaughtered, follower, decide, fellow · hunt • signal #Natasha\_Whitewater · 51138, 199, 2000 |
| event\_signal · 26 | e.signal == 299 | signal #Natasha\_Whitewater · 51138, 399, 2000 |
| event\_signal · 28>30 | e.signal == 499 → natasha.valid | AddToHateList NPC, 1 |
| event\_death\_complete · - | — | spawn2 a\_spirit\_of\_flame · 51145, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 41 | natasha.valid | AddToHateList natasha, 1 |

## I03784

**Taia Lyfol** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Taia_Lyfol.lua)

NPC candidates 51095

**Inputs** · hail / seek enlightenment / happened

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Taia_Lyfol.lua#L8) \[enlightenment\] · Rathtear, enlightenment, brings, watery, lands, seek · directions, greeting, question · variable |
| event\_say · 9 | e.message:findi("seek enlightenment") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Taia_Lyfol.lua#L10) \[happened\] · Norrath, During, throughout, inaudible, crusades, happened, powerful |
| event\_say · 11 | e.message:findi("happened") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Taia_Lyfol.lua#L12) Death, against, brushes, forward, lightly, cheek · conflict |

## I03766

**tainted aquagoblin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523tainted_aquagoblin.lua)

NPC candidates 51151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn corrupted\_aquagoblin · 51149, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03796

**tainted aquagoblin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/tainted_aquagoblin.lua)

NPC candidates 51137

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn corrupted\_aquagoblin · 51149, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03763

**Triathalon Bike** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Triathalon_Bike.lua)

NPC candidates 51174

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Triathalon_Bike.lua#L10) visited, friend, island · request, greeting · variable |
| event\_trade · 16 | Rebreather #16889 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Triathalon_Bike.lua#L17) Excellent, South, Karana, Don't, North, congratulations, completing, crossing, bridge, forget · request, directions • SummonItem Tan Rope Bridle #21800 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03764

**Triathalon Swim Goggles** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Triathalon_Swim_Goggles.lua)

NPC candidates 51173

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Triathalon_Swim_Goggles.lua#L10) Don't, Bike, complete, goggles, welcome, forget, friend · greeting · variable • SummonItem Rebreather #16889 |

## I03785

**Trug** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Trug.lua)

NPC candidates 51071

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Trug.lua#L7) Gimme, duffynitey, powdrem, rocks, guud |
| event\_trade · 13 | Dufrenite #10073 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Trug.lua#L14) dufrenite, smashes, hands, takes, bare • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Trug.lua#L15) See source • SummonItem Powdered Dufrenite #19052 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03786

**Turgan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Turgan.lua)

NPC candidates 51092

**Inputs** · hail / icon of the reliant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Turgan.lua#L7) brings · greeting, question |
| event\_say · 8 | e.message:findi("icon of the reliant") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Turgan.lua#L9) Begone, Back, Kithicor, talking, hear · standing |
| event\_trade · 15 | Turgan's Note #18145 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Turgan.lua#L16) Turgan, steward, become, better, longer, worthy · request, standing • SummonItem Icon of the Reliant #19002 |
| event\_trade · 18 | otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Turgan.lua#L19) variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03787

**Vortix** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vortix.lua)

NPC candidates 208156

**Inputs** · diary

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("diary") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vortix.lua#L8) Kaiaren's, Diary, Celestial, Fists, Path, Silent, Plane, Tranquility, treasures, powerful, students, fighter, further · request, directions, question · variable • set\_global "monk\_epic", "4", 5, "F" • depop |

## I03788

**Vrynn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua)

NPC candidates 51059

**Inputs** · hail / boots / gauntlets / sleeves / leggings

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L7) \[boots / gauntlets / sleeves / leggings\] · Vrynn, Kyralynn, spiritwalker, gauntlets, leggings, reagents, sleeves · greeting |
| event\_say · 8 | e.message:findi("boots") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L9) 1, Lesser, Faydark, Najena, dufrenite, tentacle, chief's, require, banded |
| event\_say · 10 | e.message:findi("gauntlets") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L11) 1, downfeather, dufrenite, gauntlets, griffenne, crushed |
| event\_say · 12 | e.message:findi("sleeves") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L13) 1, Estate, Unrest, dufrenite, carrion, charger, require, sleeves |
| event\_say · 14 | e.message:findi("leggings") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L15) 1, Permafrost, Estate, Unrest, dufrenite, leggings, powdered, snowball, require |
| event\_trade · 21 | Banded Boots #3064 + Dufrenite #10073 + Chief's Tongue #19039 + Terror Spines #19041 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L24) crafted, boots • AddEXP 200 • SummonItem Totemic Boots #4941 |
| event\_trade · 25 | Banded Gauntlets #3062 + Crushed Dufrenite #19050 + Mammoth Rib Bone #19043 + Griffenne Downfeather #19046 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L28) gauntlets, crafted • AddEXP 200 • SummonItem Totemic Gauntlets #4942 |
| event\_trade · 29 | Banded Sleeves #3060 + Ground Dufrenite #19051 + Ghoul Carrion #19038 + Charger Hoof Chips #19045 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L32) crafted, sleeves • AddEXP 200 • SummonItem Totemic Vambraces #4943 |
| event\_trade · 33 | Banded Leggings #3063 + Powdered Dufrenite #19052 + Permafrost Snowball #19034 + Bone Barbs #19037 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/Vrynn.lua#L36) leggings, crafted • AddEXP 200 • SummonItem Totemic Greaves #4944 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03765

**Worboli** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lakerathe/%2523Worboli.lua)

Empty file. No dialogue inferred.


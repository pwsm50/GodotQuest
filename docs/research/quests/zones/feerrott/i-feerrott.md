# The Feerrott · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Annaelia Wylassi](#i01747) · [Aqaar Aluram](#i01748) · [Bouncer Flerb](#i01749) · [corrupted spirit](#i01758) · [Drizda Tunesinger](#i01750) · [druid epic trap](#i01746) · [Eleann Morkul](#i01751) · [Emissary Shinsere](#i01744) · [Grinak](#i01752) · [Innkeep Gub](#i01753) · [Klob Pulp](#i01754) · [Oknoggin Stonesmacker](#i01755) · [Roror](#i01745) · [Scout Ahlikal](#i01756) · [Spanner Scrapsnatcher](#i01757)

## I01747

**Annaelia Wylassi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Annaelia_Wylassi.lua)

NPC candidates 47154

**Inputs** · hail / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Annaelia_Wylassi.lua#L10) \[interested\] · Funny, Quite, concentration, interested, unearthed, probably, resonate · greeting |
| event\_say · 11 | e.message:findi("interested") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Annaelia_Wylassi.lua#L12) necromancer, interested, collapsed, reanimate, structure · request, conflict, question |
| event\_trade · 19 | wf.started(e) and not player:HasItem(7984) and not player:HasItem(8226) and (Human Blood #22514 + Jade Inlaid Coffin #17355 + Vial of Clear Mana #10252 + Essence Emerald #9963 or Human Blood #22514 + Jade Inlaid Coffin #17355 + Vial of Clear Mana #10252 + Emerald #10029) | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Annaelia_Wylassi.lua#L22) Streams, Annaelia, Worthless, Grah, reanimation, surround, annoyed, happens, nothing · question • SummonItem Resonant Bone Chips #7984 • AddEXP 60000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01748

**Aqaar Aluram** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua)

NPC candidates 47132

**Inputs** · hail / passing through / temple / expedition / night / visions / ooze / happened / phobonomicon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L7) traveler, passing, assist · greeting, question |
| event\_say · 8 | e.message:findi("passing through") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L9) Several, researchers, expedition, mercenary, happened, holding · request, directions |
| event\_say · 10 | e.message:findi("temple") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L11) Cazic-thule, lizardmen, across, temple, river, east · directions |
| event\_say · 12 | e.message:findi("expedition") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L13) Several, Morkul, Academy, researching, interested, naturally, accursed, received · standing |
| event\_say · 14 | e.message:findi("night") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L15) Unfortunately, Several, disposition, incessant, sentinels, unnatural, securing |
| event\_say · 16 | e.message:findi("visions") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L17) shimmering, displayed, equipment, grotesque, sentinels · directions |
| event\_say · 18 | e.message:findi("ooze") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L19) absorbed, affected, memories, volition, noticed |
| event\_say · 20 | e.message:findi("happened") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L21) Phobonomicon, Abysmal, Sea, unspeakable, possession, reportedly, ambitious, creatures · request |
| event\_say · 22 | e.message:findi("phobonomicon") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L23) Phobonomicon, Watch, unthinkable, disturbing, creatable, complete, describe |
| event\_trade · 30 | Phobonomicon of Thul Tae Ew #8720 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Aqaar_Aluram.lua#L31) interesting, immediatly, study, most · gratitude • SummonItem Medallion of the Arcane Scientists #8732 • AddEXP 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01749

**Bouncer Flerb** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Bouncer_Flerb.lua)

NPC candidates 47076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | Client Client |
| event\_say · 4>5 | player.Race==42 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Bouncer_Flerb.lua#L6) Sorry, Funny, Greenbloods, Grass, monstrosity, frightful, grotesque, mountains, giggling · directions, question • set\_timer "hail", 2000 |
| event\_say · 10 | otherwise | AddToHateList player, 1 |
| event\_timer · 16 | e.timer=="hail" | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Bouncer_Flerb.lua#L18) Flerb, crunchy, smelly, wolfy, most, rest • stop\_timer "hail" • SummonItem ? #62814 • set\_timer "attack", 3000 |
| event\_timer · 21 | e.timer=="attack" | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Bouncer_Flerb.lua#L23) unstoppable, bouncers, becomes, charges, massive • stop\_timer "attack" • AddToHateList currclient, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01758

**corrupted spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua)

NPC candidates 47209

**Inputs** · Who are you? \| druid\_epic \| 3 / What about the disease? / What plague? \| druid\_epic \| 3 / show it \| druid\_epic \| 3 / Who are Azibelle and the Afflicted? \| druid\_epic \| 3 / Who is Glenfire? \| druid\_epic \| 3 / Who is Finnelzi Springworthy? \| druid\_epic \| 3 / Who is Rendolf Deathbringer? \| druid\_epic \| 3 / Who is Tehana Elsent? \| druid\_epic \| 3 / Who is Bohab? \| druid\_epic \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Who are you?") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L5) There's, Gah, Fine, Sanmuel, Gingerfly, Qeynos, continues, struggles, question, struggle, however · question |
| event\_say · 6 | e.message:findi("What about the disease?") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L7) disease, create, expert, helped, plague · conflict, question |
| event\_say · 8 | qglobals\["druid\_epic"\] == "3" and e.message:findi("What plague?") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L9) \[show it\] · Azibelle, Afflicted, hesitation, designed, powerful, remember, speaking · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L9) show |
| event\_say · 10 | qglobals\["druid\_epic"\] == "3" and e.message:findi("show it") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L11) Place, Hurry, ephemeral, remaining, horrible, acolyte, appears • SummonItem ? #62837 |
| event\_say · 13 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Who are Azibelle and the Afflicted?") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L14) Afflicted, Azibelle, Mordavin, Bloodsabers, Glenfire, Finnelzi, Springworthy, Rendolf, Deathbringer, Tehana, Elsent, Bohab, brother, brought |
| event\_say · 15 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Who is Glenfire?") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L16) She's, Nobody, shadowknight, powerful, hardest, elven, fight · standing |
| event\_say · 17 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Who is Finnelzi Springworthy?") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L18) Fin, Besides, reservations, necromancer, suspected, powerful, someone · question |
| event\_say · 19 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Who is Rendolf Deathbringer?") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L20) Heh, Rendolf, Shelton, Glenfire, shadowknight, changed, fighter, called, nobody · hunt |
| event\_say · 21 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Who is Tehana Elsent?") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L22) Tehana, Mordavin's, Azibelle's, She's, Azibelle, Glenfire, necromancer, everything, repurposed, diseases, everyone |
| event\_say · 23 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Who is Bohab?") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/corrupted_spirit.lua#L24) Qeynos, protected, anything, streets, child, won't |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 34 | e.timer=="depop" | depop |
| event\_spawn · - | — | set\_timer "depop", 300\*1000 |

## I01750

**Drizda Tunesinger** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Drizda_Tunesinger.lua)

NPC candidates 47152

**Inputs** · hail / interested / mail \| deliver \| interested \| freeport / deliver \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Drizda_Tunesinger.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("interested") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Drizda_Tunesinger.lua#L6) \[deliver / to Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 7 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("freeport") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Drizda_Tunesinger.lua#L8) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 9 | e.message:findi("deliver") or e.message:findi("freeport") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Drizda_Tunesinger.lua#L10) Felisity, Starbright, compensate, trouble, letter, guild, bard · request, directions • SummonItem Bardic Letter (Freeport) #18157 |

## I01746

**druid epic trap** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523druid_epic_trap.lua)

Empty file. No dialogue inferred.

## I01751

**Eleann Morkul** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Eleann_Morkul.lua)

NPC candidates 47131

**Inputs** · hail / adventurer / to the temple / rumors / magic / connoisseur / what temple

Source text matches [T00933](../../zones/feerrott/t-feerrott.md#t00933). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01744

**Emissary Shinsere** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Emissary_Shinsere.lua)

Empty file. No dialogue inferred.

## I01752

**Grinak** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Grinak.lua)

Empty file. No dialogue inferred.

## I01753

**Innkeep Gub** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Innkeep_Gub.lua)

NPC candidates 47144

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Innkeep_Gub.lua#L3) Huh, Youse, sumthin · trade, question · variable |
| event\_trade · 11 | Full Muffin Crate #1839 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Innkeep_Gub.lua#L12) Deez, Here's, Tanks, muffins, stocked, mmmmm, money, meez • GiveCash 0, 0, 8, 0 • Faction Merchants of Oggok #338 2 • Faction Clurg #228 1 • Faction Oggok Guards #337 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01754

**Klob Pulp** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Klob_Pulp.lua)

**Inputs** · hail

Source text matches [T00936](../../zones/feerrott/t-feerrott.md#t00936). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01755

**Oknoggin Stonesmacker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Oknoggin_Stonesmacker.lua)

NPC candidates 47126

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Oknoggin_Stonesmacker.lua#L4) Yoo, leave, lone · standing |
| event\_trade · 11 | Wax Sealed Note #20673 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Oknoggin_Stonesmacker.lua#L12) Kargek, snatches, hands, large, hand, note • SummonItem Tiny Lute #20674 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01745

**Roror** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua)

NPC candidates 47179

**Inputs** · hail / know fear / know no fear / bless my hay / curse my hay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>4 | e.joined → math.random(2) == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua#L5) better, alive, dead, left · variable |
| event\_combat · 3>6 | e.joined → otherwise | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua#L7) Cazic, Thule, cazic-thule, ssssshall, horror |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua#L14) \[know fear\] · fear · question |
| event\_say · 15 | e.message:findi("know fear") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua#L16) That's |
| event\_say · 17 | e.message:findi("know no fear") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua#L18) Roror, High, Prissst, Cazic, Thule, cazic-thule, sssssshall, sssshall, teach • attack player.Name |
| event\_say · 20 | e.message:findi("bless my hay") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua#L21) 66, require, bless, order, coin, gold · trade |
| event\_say · 22 | e.message:findi("curse my hay") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/%2523Roror.lua#L23) 66, require, curse, order, coin, gold · trade |
| event\_trade · 30 | Bale of Hay #13990 + gold 66 | Faction Beta Neutral #344 10 • QuestReward Sack of Cursed Hay #14320 · exp 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01756

**Scout Ahlikal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Scout_Ahlikal.lua)

NPC candidates 47197

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Scout_Ahlikal.lua#L6) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 13 | Official Seal of the Khati Sha #9031 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Scout_Ahlikal.lua#L14) Move, Release, oppressive, container, dispatch, current, hundred · request • [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Scout_Ahlikal.lua#L17) proximity, canopy, drifts, jungle, senses • spawn2 The\_Spirit\_of\_Decay · 47205, 0, 0, -2750, 1065, -2, 0 |
| event\_trade · 18 | Totem of the Spider #9032 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Scout_Ahlikal.lua#L19) Amazing, Elder, Dumul, Shar, Vahl, affecting, container, harmful, prevent, spirits · request, directions · variable • SummonItem Wrapped Spider Totem #9033 • SummonItem Official Seal of the Khati Sha #9031 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01757

**Spanner Scrapsnatcher** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott/Spanner_Scrapsnatcher.lua)

NPC candidates 47130

**Inputs** · hail / fame and fortune / stories / black monster mucous

Source text matches [T00940](../../zones/feerrott/t-feerrott.md#t00940). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


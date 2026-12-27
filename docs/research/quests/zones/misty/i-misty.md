# Misty Thicket · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a halfling bodyguard](#i03883) · [a tired farmer](#i03859) · [Bidils the Quickhand](#i03860) · [Blixkin Entopop](#i03861) · [Bronin Higginsbot](#i03862) · [Crysta Tagglefoot](#i03863) · [Deputy Asler](#i03864) · [Deputy Budo](#i03865) · [Deputy Drebo](#i03866) · [Deputy Eigon](#i03867) · [Deputy Felp](#i03868) · [Deputy Keld](#i03869) · [Deputy Looh](#i03870) · [Deputy Poolt](#i03871) · [Deputy Tagil](#i03872) · [Deputy Vastin](#i03873) · [Ella Foodcrafter](#i03874) · [Ember](#i03875) · [epicurean halfling](#i03884) · [Fajio Knejo](#i03876) · [Gunrich](#i03877) · [Joogl Honeybugger](#i03878) · [Lil Honeybugger](#i03879) · [Roha Jumthief](#i03880) · [script init](#i03885) · [Sonsa Fromp](#i03881) · [Swish Appletop](#i03882)

## I03883

**a halfling bodyguard** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/a_halfling_bodyguard.lua)

NPC candidates 990756

See the source for control flow or shared behavior.

## I03859

**a tired farmer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/%2523a_tired_farmer.lua)

Empty file. No dialogue inferred.

## I03860

**Bidils the Quickhand** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua)

NPC candidates 33076

**Inputs** · hail / my tale / The beginning / merchant / Bristlebane / takes his possessions / lovely treasure / stopped me / realm of heroes / humble servant / deeds and make recognition / other Heroes / kind and gentle / vile and nasty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L7) \[my tale\] · Jumjum, Bidils, Quickhand, adventures, rogue's, rounded, brings, listen · greeting, trade, question · variable |
| event\_say · 9 | e.message:findi("my tale") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L10) \[The beginning\] · Ahhh, Jumjum, Bidils, Quickhand, Indeed, adventures, beginning, triumphs, endless, course · question |
| event\_say · 12 | e.message:findi("The beginning") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L13) \[merchant\] · Jumjum, Quite, merchandise, beginning, anywhere, merchant, course · question · variable |
| event\_say · 15 | e.message:findi("merchant") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L16) \[Bristlebane\] · Bidils, Quickhand, Bristlebane, appreciate, contrary, course, indeed, lovely · gratitude |
| event\_say · 18 | e.message:findi("Bristlebane") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L19) \[takes his possessions\] · Fizzlethorp, Bristlebane, Bidils, Quickhand, King, Thieves, possessions, individual, dignified, merchants, trickster · question |
| event\_say · 21 | e.message:findi("takes his possessions") | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L22) anticipation, eager, eyes, grow, wide • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L23) \[lovely treasure\] · Upon, Norrath, Bidils, Quickhand, adventures, surpassed, belonged, glorious, treasure |
| event\_say · 25 | e.message:findi("lovely treasure") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L26) \[stopped me\] · Jumjum, Karana's, Indeed, King, Thieves, beautiful, merchants, belonged, catching, delicate |
| event\_say · 28 | e.message:findi("stopped me") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L29) \[realm of heroes\] · Right, Bristlebane, Indeed, glorious, merchant, beneath, noticed, stopped |
| event\_say · 31 | e.message:findi("realm of heroes") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L32) \[humble servant\] · Ahhh, Bidils, Quickhand, merchant, rewarder, servant, ascend, heroes · standing · variable |
| event\_say · 34 | e.message:findi("humble servant") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L35) \[deeds and make recognition\] · Indeed, Quite, recognition, occupation, themselves, complain, answers · request |
| event\_say · 37 | e.message:findi("deeds and make recognition") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L38) \[coin / other Heroes\] · Deeds, Heroes, intelligent, fortunate, recently, accept, tricky · request, trade |
| event\_say · 40 | e.message:findi("other Heroes") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L41) \[kind and gentle / vile and nasty\] · Norrath, Heroes, Although, returned, beings, colors, gentle, indeed |
| event\_say · 43 | e.message:findi("kind and gentle") | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L44) heavily, twinkle, cheeks, heavy, sighs • [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L45) Ailerina, Gentle, Tender, Indeed, Tunare's, Earth, Mother's, enchanting, rightfully, creature, morning, caught |
| event\_say · 47 | e.message:findi("vile and nasty") | [L48 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L48) beside, glares, ground, spits • [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bidils_the_Quickhand.lua#L49) However, Kizrak, Tyrant, Warlord, halflings, creature, kindness, villains, warning · request, warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03861

**Blixkin Entopop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua)

NPC candidates 33066

**Inputs** · hail / spiders / ember / swarms / beetles / don't have a bug collection box \| dont have a bug collection box / collection / list

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 2 or e.wp == 9 or e.wp == 14 or e.wp == 21 or e.wp == 24 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L7) Ember, girl · question • signal Ember · 33065, 1 |
| event\_signal · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L13) Stay, close, girl |
| event\_combat · - | — | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L17) question |
| event\_say · 21 | e.message:findi("hail") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L22) \[spiders / beetles / bug collection / swarm\] · Blixkin, Entopop, assortment, collection, extensive, halflings, wonderful · warning, greeting, question · variable |
| event\_say · 23 | e.message:findi("spiders") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L24) \[Ember\] · Ember, adventurers, beetles, hunting, popular, species · request, hunt |
| event\_say · 25 | e.message:findi("ember") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L26) Ember, faithful, thicket, beetle, plenty, raised · standing |
| event\_say · 27 | e.message:findi("swarms") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L28) \[Ember\] · Bugs, Ember, squishing, attacked, species, better, defend |
| event\_say · 29 | e.message:findi("beetles") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L30) \[Ember\] · Ember, adventurers, beetles, hunting, popular, species · request, hunt |
| event\_say · 31 | e.message:findi("don't have a bug collection box") or e.message:findi("dont have a bug collection box") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L32) \[list\] · instructions, collection, collect, prepare, follow · request • SummonItem Bug Collection Box #17922 |
| event\_say · 34 | e.message:findi("collection") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L35) \[don't have a bug collection box\] · Ember, collection, exception, collect, admire, colors · request, gratitude • SummonItem Want List #18011 |
| event\_say · 37 | e.message:findi("list") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L38) Hold, another, done, list, lose, onto · question • SummonItem Want List #18011 |
| event\_trade · 45 | Complete Bug Collection #13268 + Want List #18011 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Blixkin_Entopop.lua#L46) Excellent, collection, promised, better, reward, gets · gratitude • SummonItem pool Potion of Poison Warding #14010 \| Silver Bracelet #13281 \| Bracelet of Beetlekind #13280 \| Spider Venom #14015 \| Stalking Probe #16875 • Faction Merchants of Rivervale #292 12 • Faction Deeppockets #241 12 • Faction Guardians of the Vale #263 12 • Faction Mayor Gubbin #286 12 • Faction Coalition of TradeFolk III #5015 -15 • AddEXP 65 • GiveCash 0, 8, 3, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03862

**Bronin Higginsbot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bronin_Higginsbot.lua)

NPC candidates 33079

**Inputs** · hail / shard / small favor / second piece of the gem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bronin_Higginsbot.lua#L7) Rivervale, Travel, dangerous, friend, safely, times, woods · directions, greeting |
| event\_say · 8 | e.message:findi("shard") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bronin_Higginsbot.lua#L9) \[small favor\] · Searching, blasted, emerald, nothing, gladly, favor · request, question |
| event\_say · 10 | e.message:findi("small favor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bronin_Higginsbot.lua#L11) Slaythe, Wall, presence, emerald, passing, reports, tracked · request, directions • unique\_spawn Slaythe · 33146, 0, 0, 893.00, 664.00, -34.73, 0 |
| event\_say · 13 | e.message:findi("second piece of the gem") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bronin_Higginsbot.lua#L14) Kelethin, Gem, Tunare, emerald, forest, guilds, hidden, second |
| event\_trade · 20 | Bloody Shank #13110 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bronin_Higginsbot.lua#L21) Highkeep, Guards, Bronin, Higginsbot, alive, sent • Faction Deeppockets #241 -25 • Faction Circle of Unseen Hands #223 -25 • Faction Merchants of Rivervale #292 25 • Faction Coalition of Tradefolk Underground #336 -25 • Faction Carson McCabe #329 -25 • attack player.Name |
| event\_trade · 29 | Froglok Leg #12192 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Bronin_Higginsbot.lua#L30) \[second piece of the gem\] · Slaythe, Highkeep, Highpass, Bank, Clerk, Jaylin, Kelethin, strongboxes, complete, defeated, emerald, better · request • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Rivervale #292 -10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Carson McCabe #329 10 • AddEXP 500 • SummonItem H.K. 106 #12193 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03863

**Crysta Tagglefoot** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua)

NPC candidates 33164

**Inputs** · hail \| Halloween2018 \| 4 / extreme \| Halloween2018 \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 20 | e.message:findi("hail") and qglobals\["Halloween2018"\] == "4" | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L21) corner, minute, parade, happy, theft · directions • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L23) hours, quick • [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L24) \[Extreme\] · Extreme, Recommended, 36, players, ready · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L24) Extreme • set\_global "Halloween2018", "5", 5, "h3" |
| event\_say · 25 | e.message:findi("extreme") and event\_started == 0 and qglobals\["Halloween2018"\] == "5" | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L26) Lets, Show, stealing, yourself, whoever, summon, goods • [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L27) seconds • set\_timer "Summonone", 15000 |
| event\_timer · 36 | e.timer == "Summonone" | spawn2 Sendaii,\_the\_Hive\_Queen · 357010, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "Summonone" • set\_timer "Uhoh", 8000 |
| event\_timer · 40 | e.timer == "Uhoh" | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L41) expansion, wrong • stop\_timer "Uhoh" • depop 357010 • set\_timer "Retry", 10000 |
| event\_timer · 47 | e.timer == "Retry" | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L48) Yuck, Rivervale, entrance, someone, spiders, coming, city · question • [L52 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L52) Don't, can't, thief • [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Crysta_Tagglefoot.lua#L53) ready, hope • stop\_timer "Retry" • spawn2 Crysta\_Tagglefoot · 33165, 0, 0, -2395.99, 757.44, -2.00, 253.3 • spawn2 Deputy? · 33161, 0, 0, -2395.84, 496.42, -453, 123.3 • depop\_with\_timer 33164 |

## I03864

**Deputy Asler** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Asler.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Asler.lua#L8) Time · conflict · variable |

## I03865

**Deputy Budo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Budo.lua)

NPC candidates 33068

**Inputs** · hail / clan Runnyeye / I am reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>5 | e.joined → cur\_target | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Budo.lua#L6) Time · conflict · variable |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Budo.lua#L13) \[Clan Runnyeye\] · Deputy, Budo, Bullnose, Wall, Patrol, Clan, Runnyeye, dangerous, careful, beasts, beyond, filled · warning, greeting · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Budo.lua#L13) Clan, Runnyeye |
| event\_say · 14 | e.message:findi("clan Runnyeye") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Budo.lua#L15) Beyond, Runnyeye, Clan, Rivervale, Sheriff, Roglio, nuisance, goblins, fight, quite, join · directions |
| event\_say · 16 | e.message:findi("I am reporting for duty") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Budo.lua#L17) Stand, Deputy, Rivervale, Check, Sheriff, Roglio, Bruth, Marshal, Ghobber, Truppack, Underfoot, immediately, community, creatures · request, hunt, directions, gratitude · variable |
| event\_trade · 23 | Deathfist Slashed Belt #13916 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Budo.lua#L24) Grand, Deputy, Marshal, Ghobber, Wall, full-fledged, against, battles, bravery, goblins · gratitude, question · variable • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward Tagglefoot Tingle Drink #13024 · XP 1000 · coin 0c 0s 9g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03866

**Deputy Drebo** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Drebo.lua)

NPC candidates 33069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Drebo.lua#L8) Time · conflict · variable |

## I03867

**Deputy Eigon** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Eigon.lua)

NPC candidates 33070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Eigon.lua#L6) Time · conflict |
| event\_trade · 11 | Sack of Turnips #16165 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Eigon.lua#L12) Daleen, married, thanks, wasn't, sweet, ehem · gratitude, question • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 5 • Faction Storm Reapers #355 5 • Faction Merchants of Rivervale #292 5 • Faction Dreadguard Outer #334 -10 • GiveCash 0, 0, 1, 0 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03868

**Deputy Felp** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Felp.lua)

NPC candidates 33072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Felp.lua#L8) Time · conflict · variable |

## I03869

**Deputy Keld** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Keld.lua)

NPC candidates 33073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Keld.lua#L8) Time · conflict · variable |

## I03870

**Deputy Looh** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Looh.lua)

NPC candidates 33067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Looh.lua#L8) Time · conflict · variable |

## I03871

**Deputy Poolt** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Poolt.lua)

NPC candidates 33151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Poolt.lua#L8) Time · conflict · variable |

## I03872

**Deputy Tagil** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Tagil.lua)

NPC candidates 33090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Tagil.lua#L6) Time · conflict |
| event\_trade · 11 | Note #18013 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Tagil.lua#L12) What's, Uner, apologies, sorry, dear · request, question • SummonItem Deputy Tagil's Payment #13240 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03873

**Deputy Vastin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Vastin.lua)

NPC candidates 33091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Deputy_Vastin.lua#L8) Time · conflict · variable |

## I03874

**Ella Foodcrafter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ella_Foodcrafter.lua)

NPC candidates 33077

**Inputs** · hail / two tasks / second task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ella_Foodcrafter.lua#L8) i've |
| event\_say · 9 | e.message:findi("two tasks") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ella_Foodcrafter.lua#L10) That's, First, Plain, Cleanses, energies, sounding, walker's, earth's, focuses · directions • SummonItem Shiny Tin Bowl #17860 |
| event\_say · 12 | e.message:findi("second task") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ella_Foodcrafter.lua#L13) Second, Seek, strengthened, knowledge, ancient, finding, special · directions |
| event\_trade · 19 | Earth Stained Note #18959 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ella_Foodcrafter.lua#L20) someone, waiting, tasks, i've · request |
| event\_trade · 21 | Hardened Mixture #20473 + Runecrested Bowl #20460 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ella_Foodcrafter.lua#L22) Nature's, Gem, extraordinary, completeness, hopefully, restored, yourself · request • SummonItem Softly Glowing Stone #20462 |
| event\_trade · 24 | Warmly Glowing Stone #20468 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ella_Foodcrafter.lua#L25) Innoruuk, Faydwer, Antonica, Kunark, Xanuusus, responsibility, conjunction, continents, corruption, corrupted · gratitude, standing · variable • SummonItem Elaborate Scimitar #20440 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03875

**Ember** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ember.lua)

NPC candidates 33065

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 5000 |
| event\_timer · 8>10 | e.timer == "follow" → leader.valid | follow leader, 10 • stop\_timer "follow" |
| event\_signal · - | — | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Ember.lua#L18) Blixkin, happily, clicks |
| event\_signal · - | — | signal Blixkin\_Entopop · 33066, 1 |

## I03884

**epicurean halfling** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/epicurean_halfling.lua)

Empty file. No dialogue inferred.

## I03876

**Fajio Knejo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Fajio_Knejo.lua)

NPC candidates 33092

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Fajio_Knejo.lua#L8) having, fine, hope · greeting · variable |
| event\_trade · 14 | Torch of Misty #20532 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Fajio_Knejo.lua#L15) Run, Desert, Andad, Filla, friend, onward, torch · request • SummonItem Torch of Ro #20533 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03877

**Gunrich** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Gunrich.lua)

NPC candidates 33135

**Inputs** · hail / dark rivers flow east

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Gunrich.lua#L7) greeting, question · variable |
| event\_say · 8 | e.message:findi("dark rivers flow east") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Gunrich.lua#L9) Heh, Rueppy, Gunrich, perties, hellos • SummonItem Case of Blackburrow Stout #13131 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03878

**Joogl Honeybugger** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Joogl_Honeybugger.lua)

NPC candidates 33084, 33127, 33134

**Inputs** · hail / hurt / I need the honeycomb / buggers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_bandage · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Joogl_Honeybugger.lua#L6) intercepting, collecting, honeycombs, sometimes, drones · request, gratitude · variable |
| reward\_bandage · - | — | Faction Deeppockets #241 1 |
| reward\_bandage · - | — | Faction Guardians of the Vale #263 1 |
| reward\_bandage · - | — | Faction Mayor Gubbin #286 1 |
| reward\_bandage · - | — | Faction Merchants of Rivervale #292 1 |
| reward\_bandage · - | — | Faction Coalition of Tradefolk Underground #336 -1 |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Joogl_Honeybugger.lua#L16) \[hurt\] · Ooooh, Owwy, shake, hand, hurt · greeting |
| event\_say · 17 | e.message:findi("hurt") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Joogl_Honeybugger.lua#L18) attacked, bandage, swarmed, bixies, living |
| event\_say · 19 | e.message:findi("I need the honeycomb") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Joogl_Honeybugger.lua#L20) \[buggers\] · honeycombs, attacked, bandage, buggers, looking |
| event\_say · 21 | e.message:findi("buggers") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Joogl_Honeybugger.lua#L22) attacked, bandage, swarmed, bixies, living |
| event\_trade · 28 | Bandages #13009 + Bandages #13009 + Bandages #13009 + Bandages #13009 | reward\_bandage reward\_bandage e |
| event\_trade · 32 | Bandages #13009 + Bandages #13009 + Bandages #13009 | reward\_bandage reward\_bandage e |
| event\_trade · 36 | Bandages #13009 + Bandages #13009 | reward\_bandage reward\_bandage e |
| event\_trade · 40 | Bandages #13009 | reward\_bandage reward\_bandage e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03879

**Lil Honeybugger** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Lil_Honeybugger.lua)

NPC candidates 33081, 33129

**Inputs** · Hail / who is kizzie mintopp / what honey jum recipe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Lil_Honeybugger.lua#L6) \[Kizzie Mintopp\] · Joogl, Kizzie, Mintopp, brother, bixies, hunter, bixie, smash · greeting |
| event\_say · 7 | e.message:findi("who is kizzie mintopp") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Lil_Honeybugger.lua#L8) \[honey jum recipe\] · Kizzie, Herb, Shop, Rivervale, keeper, recipe, honey, owns |
| event\_say · 9 | e.message:findi("what honey jum recipe") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Lil_Honeybugger.lua#L10) Kizzie, honeycombs, crunchies, collects, brother, bixies |

## I03880

**Roha Jumthief** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Roha_Jumthief.lua)

Empty file. No dialogue inferred.

## I03885

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'Misty' |

## I03881

**Sonsa Fromp** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Sonsa_Fromp.lua)

NPC candidates 33088

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Sonsa_Fromp.lua#L5) Sonsa, Fromp, Feel, Buy, merchandise, surpreme, traveler, inspect, leather · greeting, trade |

## I03882

**Swish Appletop** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Swish_Appletop.lua)

NPC candidates 33145

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/misty/Swish_Appletop.lua#L5) important, someone, waiting, afraid, arrive · variable |


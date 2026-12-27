# Misty Thicket · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a diseased rat](#t02406) · [a halfling skeleton](#t02407) · [Bidils the Quickhand](#t02408) · [Blixkin Entopop](#t02409) · [Bronin Higginsbot](#t02410) · [Deputy Budo](#t02411) · [Deputy Eigon](#t02412) · [Deputy Tagil](#t02413) · [Ella Foodcrafter](#t02414) · [Ember](#t02415) · [Fajio Knejo](#t02416) · [Gunrich](#t02417) · [Joogl Honeybugger](#t02418) · [Lil Honeybugger](#t02419) · [Slaythe](#t02420) · [Sonsa Fromp](#t02421)

## T02406

**a diseased rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/%23a_diseased_rat.lua)

NPC candidates 33004

See the source for control flow or shared behavior.

## T02407

**a halfling skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/%23a_halfling_skeleton.lua)

NPC candidates 33006

See the source for control flow or shared behavior.

## T02408

**Bidils the Quickhand** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua)

NPC candidates 33076

**Inputs** · hail / my tale / The beginning / merchant / Bristlebane / takes his possessions / lovely treasure / stopped me / realm of heroes / humble servant / deeds and make recognition / other Heroes / kind and gentle / vile and nasty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L7) \[my tale\] · Jumjum, Bidils, Quickhand, adventures, rogue's, rounded, brings, listen · greeting, trade, question · variable |
| event\_say · 8 | e.message:findi("my tale") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L9) \[The beginning\] · Ahhh, Jumjum, Bidils, Quickhand, Indeed, adventures, beginning, triumphs, endless, course · question |
| event\_say · 10 | e.message:findi("The beginning") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L11) \[merchant\] · Jumjum, Quite, merchandise, beginning, anywhere, merchant, course · question · variable |
| event\_say · 12 | e.message:findi("merchant") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L13) \[Bristlebane\] · Bidils, Quickhand, Bristlebane, appreciate, contrary, course, indeed, lovely · gratitude |
| event\_say · 14 | e.message:findi("Bristlebane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L15) \[takes his possessions\] · Fizzlethorp, Bristlebane, Bidils, Quickhand, King, Thieves, possessions, individual, dignified, merchants, trickster · question |
| event\_say · 16 | e.message:findi("takes his possessions") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L17) anticipation, eager, eyes, grow, wide • [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L18) \[lovely treasure\] · Upon, Norrath, Bidils, Quickhand, adventures, surpassed, belonged, glorious, treasure |
| event\_say · 19 | e.message:findi("lovely treasure") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L20) \[stopped me\] · Jumjum, Karana's, Indeed, King, Thieves, beautiful, merchants, belonged, catching, delicate |
| event\_say · 21 | e.message:findi("stopped me") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L22) \[realm of heroes\] · Right, Bristlebane, Indeed, glorious, merchant, beneath, noticed, stopped |
| event\_say · 23 | e.message:findi("realm of heroes") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L24) \[humble servant\] · Ahhh, Bidils, Quickhand, merchant, rewarder, servant, ascend, heroes · standing · variable |
| event\_say · 25 | e.message:findi("humble servant") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L26) \[deeds and make recognition\] · Indeed, Quite, recognition, occupation, themselves, complain, answers · request |
| event\_say · 27 | e.message:findi("deeds and make recognition") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L28) \[coin / other Heroes\] · Deeds, Heroes, intelligent, fortunate, recently, accept, tricky · request, trade |
| event\_say · 29 | e.message:findi("other Heroes") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L30) \[kind and gentle / vile and nasty\] · Norrath, Heroes, Although, returned, beings, colors, gentle, indeed |
| event\_say · 31 | e.message:findi("kind and gentle") | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L32) heavily, twinkle, cheeks, heavy, sighs • [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L33) Ailerina, Gentle, Tender, Indeed, Tunare's, Earth, Mother's, enchanting, rightfully, creature, morning, caught |
| event\_say · 34 | e.message:findi("vile and nasty") | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L35) beside, glares, ground, spits • [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bidils_the_Quickhand.lua#L36) However, Kizrak, Tyrant, Warlord, halflings, creature, kindness, villains, warning · request, warning |

## T02409

**Blixkin Entopop** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua)

NPC candidates 33066

**Inputs** · hail / spiders / ember / swarms / beetles / collection / list

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 10 | (e.wp == 2) or (e.wp == 9) or (e.wp == 14) or (e.wp == 21) or (e.wp == 24) | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L11) Ember, girl · question • signal Ember · 33065 |
| event\_signal · - | — | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L17) Stay, close, girl |
| event\_combat · - | — | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L21) question |
| event\_say · 25 | e.message:findi("hail") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L26) \[spiders / beetles / bug collection / swarm\] · Blixkin, Entopop, assortment, collection, extensive, halflings, wonderful · warning, greeting, question · variable |
| event\_say · 27 | e.message:findi("spiders") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L28) \[Ember\] · Ember, adventurers, beetles, hunting, popular, species · request, hunt |
| event\_say · 29 | e.message:findi("ember") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L30) Ember, faithful, thicket, beetle, plenty, raised · standing |
| event\_say · 31 | e.message:findi("swarms") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L32) \[Ember\] · Bugs, Ember, squishing, attacked, species, better, defend |
| event\_say · 33 | e.message:findi("beetles") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L34) \[Ember\] · Ember, adventurers, beetles, hunting, popular, species · request, hunt |
| event\_say · 35>36 | e.message:findi("collection") → player:GetFactionValue(NPC) \>= -100 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L37) \[list\] · instructions, collection, collect, prepare, follow · request • SummonCursorItem Bug Collection Box #17922 |
| event\_say · 35>39 | e.message:findi("collection") → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L40) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 42>43 | e.message:findi("list") → player:GetFactionValue(NPC) \>= -100 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L44) Hold, another, done, list, lose, onto · question • SummonCursorItem Want List #18011 |
| event\_say · 42>46 | e.message:findi("list") → otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L47) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L54 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L54) collection, complete, remember, return, done · request, gratitude, trade, question |
| event\_trade · 56 | player:GetFactionValue(NPC) \>= -100 and Complete Bug Collection #13268 + Want List #18011 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Blixkin_Entopop.lua#L57) Excellent, collection, promised, better, reward, gets · gratitude • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 • QuestReward pool Potion of Poison Warding #14010 \| Silver Bracelet #13281 \| Bracelet of Beetlekind #13280 \| Spider Venom #14015 \| Stalking Probe #16875 · XP 65 · coin 0c math.random(10)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02410

**Bronin Higginsbot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua)

NPC candidates 33079

**Inputs** · hail / shard / small favor / second piece of.\* gem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L3) Rivervale, Travel, dangerous, friend, safely, times, woods · directions, greeting |
| event\_say · 4 | e.message:findi("shard") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L5) \[small favor\] · Searching, blasted, emerald, nothing, gladly, favor · request, question |
| event\_say · 6>7 | e.message:findi("small favor") → player:GetFactionValue(NPC) \>= 15 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L8) Slaythe, Wall, presence, emerald, passing, reports, tracked · request, directions |
| event\_say · 6>7>9 | e.message:findi("small favor") → player:GetFactionValue(NPC) \>= 15 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(33146) == false | spawn2 Slaythe · 33146, 0, 0, 893.00, 664.00, -34.73, 0 |
| event\_say · 6>12 | e.message:findi("small favor") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L13) Runnyeye, covered, goblins, matters, worthy, blade · directions, standing, conflict |
| event\_say · 6>14 | e.message:findi("small favor") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L15) Rivervale, Deeppockets, Leave, ally · standing |
| event\_say · 17 | e.message:findi("second piece of.\* gem") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L18) Kelethin, Gem, Tunare, emerald, forest, guilds, hidden, second |
| event\_trade · 24 | Bloody Shank #13110 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L25) Highkeep, Guards, Bronin, Higginsbot, alive, sent • Faction Deeppockets #241 -50 • Faction Circle of Unseen Hands #223 -2 • Faction Merchants of Rivervale #292 2 • Faction Coalition of Tradefolk Underground #336 -2 • Faction Carson McCabe #329 -2 • AddItem Halfling Head #13111 · 0 • attack player.Name |
| event\_trade · 33 | (player:GetFaction(NPC) \< 5) and (A Froglok Leg #12192) | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Bronin_Higginsbot.lua#L34) \[second piece of the gem\] · Slaythe, Highkeep, Highpass, Bank, Clerk, Kelethin, strongboxes, complete, defeated, emerald, better · request • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward H.K. 106 #12193 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02411

**Deputy Budo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Budo.lua)

NPC candidates 33068

**Inputs** · hail / clan Runnyeye / I am reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Budo.lua#L3) \[Clan Runnyeye\] · Deputy, Budo, Bullnose, Wall, Patrol, Clan, Runnyeye, dangerous, careful, beasts, beyond, filled · warning, greeting · variable |
| event\_say · 4 | e.message:findi("clan Runnyeye") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Budo.lua#L5) Beyond, Runnyeye, Clan, Rivervale, Sheriff, Roglio, nuisance, goblins, fight, quite, join · directions |
| event\_say · 6>7 | e.message:findi("I am reporting for duty") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Budo.lua#L8) Stand, Deputy, Rivervale, Check, Sheriff, Roglio, Bruth, Marshal, Ghobber, Truppack, Underfoot, immediately, community, creatures · request, hunt, directions, gratitude · variable |
| event\_say · 6>9 | e.message:findi("I am reporting for duty") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Budo.lua#L10) dedication, discuss, matters, cause, prove |
| event\_say · 6>11 | e.message:findi("I am reporting for duty") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Budo.lua#L12) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 21 | count \> 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Budo.lua#L23) Grand, Deputy, Marshal, Ghobber, Wall, full-fledged, against, battles, bravery, goblins · gratitude, question · variable • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward Tagglefoot Tingle Drink #13024 · XP 100 · coin 0c 0s 9g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02412

**Deputy Eigon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Eigon.lua)

NPC candidates 33070

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Eigon.lua#L3) Excuse, patrol · greeting · variable |
| event\_trade · 8 | Sack of Turnips #16165 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Eigon.lua#L9) Daleen, married, thanks, wasn't, sweet, ehem · gratitude, question • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward none · XP 50 · coin math.random(20)c 0s 0g 0p |

## T02413

**Deputy Tagil** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Tagil.lua)

NPC candidates 33090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | A Note #18013 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Deputy_Tagil.lua#L4) What's, Uner, apologies, sorry, dear · request, question • QuestReward Deputy Tagil's Payment #13240 · XP 100 · coin 0c 0s 0g 0p |

## T02414

**Ella Foodcrafter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua)

NPC candidates 33077

**Inputs** · hail / two tasks / second task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5>7 | (e.wp == 13) or (e.wp == 19) → randtext == 0 | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L8) deputies, supplies, little, drops, hums |
| event\_waypoint\_arrive · 5>9 | (e.wp == 13) or (e.wp == 19) → randtext == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L10) Hope, things |
| event\_waypoint\_arrive · 5>11 | (e.wp == 13) or (e.wp == 19) → randtext == 2 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L12) Air's, always, nice |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L19) Karana, goblins, filthy, mouths, smack, watch |
| event\_say · 20 | e.message:findi("two tasks") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L21) That's, First, Plain, Cleanses, energies, sounding, walker's, earth's, focuses · directions |
| event\_say · 22 | e.message:findi("second task") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L23) Second, Seek, strengthened, knowledge, ancient, finding, special · directions |
| event\_trade · 29 | Earth Stained Note #18959 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L30) Hmmm, Maybe, Aye, blessings, blesses, cleanse, someone, waiting · request • QuestReward Shiny Tin Bowl #17860 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Hardened Mixture #20473 + Runecrested Bowl #20460 | [L34 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L34) Nature's, Gem, extraordinary, completeness, hopefully, restored, yourself · request • QuestReward Softly Glowing Stone #20462 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Warmly Glowing Stone #20468 | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ella_Foodcrafter.lua#L38) Innoruuk, Faydwer, Antonica, Kunark, Xanuusus, responsibility, conjunction, continents, corruption, corrupted · gratitude, standing · variable • QuestReward Elaborate Scimitar #20440 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02415

**Ember** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ember.lua)

NPC candidates 33065

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 1000 |
| event\_timer · 7>11 | e.timer == "follow" → mobtypeID | follow follow\_mob, 10 • stop\_timer "follow" |
| event\_signal · - | — | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Ember.lua#L20) Blixkin, happily, clicks |
| event\_signal · - | — | signal Blixkin\_Entopop · 33066 |

## T02416

**Fajio Knejo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Fajio_Knejo.lua)

NPC candidates 33092

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Fajio_Knejo.lua#L3) having, fine, hope · greeting · variable |
| event\_trade · 9 | Torch of Misty #20532 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Fajio_Knejo.lua#L10) Run, Desert, Andad, Filla, friend, onward, torch · request • QuestReward Torch of Ro #20533 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02417

**Gunrich** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Gunrich.lua)

NPC candidates 33135

**Inputs** · hail / deeppockets / dark rivers flow east

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Gunrich.lua#L4) \[Deeppocketsss\] · Mlech, Deeppocketsss, Gunrich, aways, hafta, kill, talk · hunt |
| event\_say · 5 | e.message:findi("deeppockets") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Gunrich.lua#L6) tolded, mlach, talks • AddToHateList player, 1 |
| event\_say · 8>9 | e.message:findi("dark rivers flow east") → player:GetFactionValue(NPC) \>= 300 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Gunrich.lua#L10) Heh, Rueppy, Gunrich, perties, hellos • SummonCursorItem Case of Blackburrow Stout #13131 |
| event\_say · 8>12 | e.message:findi("dark rivers flow east") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Gunrich.lua#L13) dedication, discuss, matters, cause, prove |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02418

**Joogl Honeybugger** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Joogl_Honeybugger.lua)

NPC candidates 33134

**Inputs** · hail / hurt / I need the honeycomb / what buggers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Joogl_Honeybugger.lua#L3) \[hurt\] · Ooooh, Owwy, shake, hand, hurt · greeting |
| event\_say · 4 | e.message:findi("hurt") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Joogl_Honeybugger.lua#L6) attacked, bandage, swarmed, bixies, living |
| event\_say · 7 | e.message:findi("I need the honeycomb") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Joogl_Honeybugger.lua#L8) \[buggers\] · honeycombs, attacked, bandage, buggers, looking |
| event\_say · 9 | e.message:findi("what buggers") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Joogl_Honeybugger.lua#L10) attacked, bandage, swarmed, bixies, living |
| event\_trade · 18 | bandage \> 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Joogl_Honeybugger.lua#L21) intercepting, honeycomb's, collecting, sometime's, drone's · request, gratitude · variable • Faction Merchants of Rivervale #292 1 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02419

**Lil Honeybugger** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Lil_Honeybugger.lua)

NPC candidates 33129

**Inputs** · Hail / kizzie mintopp / what honey jum recipe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Lil_Honeybugger.lua#L3) \[Kizzie Mintopp\] · Joogl, Kizzie, Mintopp, brother, bixies, hunter, bixie, smash · greeting |
| event\_say · 4 | e.message:findi("kizzie mintopp") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Lil_Honeybugger.lua#L5) \[honey jum recipe\] · Kizzie, Herb, Shop, Rivervale, keeper, recipe, honey, owns |
| event\_say · 6 | e.message:findi("what honey jum recipe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Lil_Honeybugger.lua#L7) Kizzie, honeycombs, crunchies, collects, brother, bixies |

## T02420

**Slaythe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Slaythe.lua)

NPC candidates 33146

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Slaythe.lua#L4) You've, Slaythe, blown, cover, fool, kill · hunt, conflict • attack player.Name |
| event\_say · 2>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Slaythe.lua#L7) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T02421

**Sonsa Fromp** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Sonsa_Fromp.lua)

NPC candidates 33088

**Inputs** · hail / kevlin / lashinda

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Sonsa_Fromp.lua#L10) ground, picks |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Sonsa_Fromp.lua#L17) Sonsa, Fromp, Feel, Buy, merchandise, surpreme, traveler, inspect, leather · greeting, trade |
| event\_say · 18 | e.message:findi("kevlin") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Sonsa_Fromp.lua#L19) Oooh, Lashinda, Hoggletop, husband, trollop, burrow, speak, left |
| event\_say · 20 | e.message:findi("lashinda") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/misty/Sonsa_Fromp.lua#L21) mention, burrow |


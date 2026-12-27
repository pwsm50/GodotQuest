# Misty Thicket · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a diseased rat](#q02637) · [a halfling skeleton](#q02638) · [Bidils the Quickhand](#q02639) · [Blixkin Entopop](#q02640) · [Bronin Higginsbot](#q02641) · [Deputy Budo](#q02642) · [Deputy Eigon](#q02643) · [Deputy Tagil](#q02644) · [Ella Foodcrafter](#q02645) · [Ember](#q02646) · [Fajio Knejo](#q02647) · [Gunrich](#q02648) · [Joogl Honeybugger](#q02649) · [Lil Honeybugger](#q02650) · [Lorisyn Oakwynd](#q02651) · [Sonsa Fromp](#q02652)

## Q02637

**a diseased rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/%23a_diseased_rat.lua)

NPC candidates 33004

Source text matches [T02406](../../zones/misty/t-misty.md#t02406). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02638

**a halfling skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/%23a_halfling_skeleton.lua)

NPC candidates 33006

Source text matches [T02407](../../zones/misty/t-misty.md#t02407). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02639

**Bidils the Quickhand** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bidils_the_Quickhand.lua)

NPC candidates 33076

**Inputs** · hail / my tale / The beginning / merchant / Bristlebane / takes his possessions / lovely treasure / stopped me / realm of heroes / humble servant / deeds and make recognition / other Heroes / kind and gentle / vile and nasty

Source text matches [T02408](../../zones/misty/t-misty.md#t02408). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02640

**Blixkin Entopop** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Blixkin_Entopop.lua)

NPC candidates 33066

**Inputs** · hail / spiders / ember / swarms / beetles / collection / list

Source text matches [T02409](../../zones/misty/t-misty.md#t02409). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02641

**Bronin Higginsbot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua)

NPC candidates 33079

**Inputs** · hail / shard / small favor / second piece of the gem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L3) Rivervale, Travel, dangerous, friend, safely, times, woods · directions, greeting |
| event\_say · 4 | e.message:findi("shard") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L5) \[small favor\] · Searching, blasted, emerald, nothing, gladly, favor · request, question |
| event\_say · 6>7 | e.message:findi("small favor") → player:GetFaction(NPC) \< 5 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L8) Slaythe, Wall, presence, emerald, passing, reports, tracked · request, directions |
| event\_say · 6>7>9 | e.message:findi("small favor") → player:GetFaction(NPC) \< 5 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(33146) == false | spawn2 Slaythe · 33146, 0, 0, 893.00, 664.00, -34.73, 0 |
| event\_say · 6>12 | e.message:findi("small favor") → player:GetFaction(NPC) \< 6 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L13) Runnyeye, covered, goblins, matters, worthy, blade · directions, standing, conflict |
| event\_say · 6>14 | e.message:findi("small favor") → otherwise | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L15) Rivervale, Deeppockets, Leave, ally · standing |
| event\_say · 17>18 | e.message:findi("second piece of the gem") → player:GetFaction(NPC) \< 5 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L19) Kelethin, Gem, Tunare, emerald, forest, guilds, hidden, second |
| event\_say · 17>20 | e.message:findi("second piece of the gem") → player:GetFaction(NPC) \< 6 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L21) Runnyeye, covered, goblins, matters, worthy, blade · directions, standing, conflict |
| event\_say · 17>22 | e.message:findi("second piece of the gem") → otherwise | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L23) Rivervale, Deeppockets, Leave, ally · standing |
| event\_trade · 30 | Bloody Shank #13110 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L31) Highkeep, Guards, Bronin, Higginsbot, alive, sent • Faction Deeppockets #241 -50 • Faction Circle of Unseen Hands #223 -2 • Faction Merchants of Rivervale #292 2 • Faction Coalition of Tradefolk Underground #336 -2 • Faction Carson McCabe #329 -2 • AddItem Halfling Head #13111 · 0 • attack player.Name |
| event\_trade · 39 | (player:GetFaction(NPC) \< 5) and (A Froglok Leg #12192) | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Bronin_Higginsbot.lua#L40) \[second piece of the gem\] · Slaythe, Highkeep, Highpass, Bank, Clerk, Kelethin, strongboxes, complete, defeated, emerald, better · request • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward H.K. 106 #12193 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02642

**Deputy Budo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Budo.lua)

NPC candidates 33068

**Inputs** · hail / clan Runnyeye / I am reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Budo.lua#L3) \[Clan Runnyeye\] · Deputy, Budo, Bullnose, Wall, Patrol, Clan, Runnyeye, dangerous, careful, beasts, beyond, filled · warning, greeting · variable |
| event\_say · 4 | e.message:findi("clan Runnyeye") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Budo.lua#L5) Beyond, Runnyeye, Clan, Rivervale, Sheriff, Roglio, nuisance, goblins, fight, quite, join · directions |
| event\_say · 6>7 | e.message:findi("I am reporting for duty") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Budo.lua#L8) Stand, Deputy, Rivervale, Check, Sheriff, Roglio, Bruth, Marshal, Ghobber, Truppack, Underfoot, immediately, community, creatures · request, hunt, directions, gratitude · variable |
| event\_say · 6>9 | e.message:findi("I am reporting for duty") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Budo.lua#L10) dedication, discuss, matters, cause, prove |
| event\_say · 6>11 | e.message:findi("I am reporting for duty") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Budo.lua#L12) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 21 | count \> 0 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Budo.lua#L23) Grand, Deputy, Marshal, Ghobber, Wall, full-fledged, against, battles, bravery, goblins · gratitude, question · variable • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward Tagglefoot Tingle Drink #13024 · XP 1000 · coin 0c 0s 9g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02643

**Deputy Eigon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Eigon.lua)

NPC candidates 33070

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Eigon.lua#L3) Excuse, patrol · greeting · variable |
| event\_trade · 8 | Sack of Turnips #16165 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Eigon.lua#L9) Daleen, married, thanks, wasn't, sweet, ehem · gratitude, question • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward none · XP 10 · coin math.random(20)c 0s 0g 0p |

## Q02644

**Deputy Tagil** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Tagil.lua)

NPC candidates 33090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | A Note #18013 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Deputy_Tagil.lua#L4) What's, Uner, apologies, sorry, dear · request, question • QuestReward Deputy Tagils Payment #13240 · XP 10 · coin 0c 0s 0g 0p |

## Q02645

**Ella Foodcrafter** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Ella_Foodcrafter.lua)

NPC candidates 33077

**Inputs** · hail / two tasks / second task

Source text matches [T02414](../../zones/misty/t-misty.md#t02414). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02646

**Ember** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Ember.lua)

NPC candidates 33065

Source text matches [T02415](../../zones/misty/t-misty.md#t02415). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02647

**Fajio Knejo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Fajio_Knejo.lua)

NPC candidates 33092

**Inputs** · Hail

Source text matches [T02416](../../zones/misty/t-misty.md#t02416). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02648

**Gunrich** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Gunrich.lua)

NPC candidates 33135

**Inputs** · hail / deeppockets / dark rivers flow east

Source text matches [T02417](../../zones/misty/t-misty.md#t02417). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02649

**Joogl Honeybugger** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Joogl_Honeybugger.lua)

NPC candidates 33134

**Inputs** · hail / hurt / I need the honeycomb / what buggers

Source text matches [T02418](../../zones/misty/t-misty.md#t02418). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02650

**Lil Honeybugger** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lil_Honeybugger.lua)

NPC candidates 33129

**Inputs** · Hail / kizzie mintopp / what honey jum recipe

Source text matches [T02419](../../zones/misty/t-misty.md#t02419). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02651

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 33246, 0, 0, -806, 1045, 18.4, 123 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L12) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 13 | e.message:findi("beast") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L14) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 15 | e.message:findi("report") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L16) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 17 | e.message:findi("poison") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L18) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 19 | e.message:findi("escape") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L20) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 21 | e.message:findi("planar disturbance") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L22) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 23 | e.message:findi("bloodsabers") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L24) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 25 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L26) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 28 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L29) While, contribute, consider, research, efforts, someone |
| event\_trade · 36 | ? #2662 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Lorisyn_Oakwynd.lua#L37) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02652

**Sonsa Fromp** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/misty/Sonsa_Fromp.lua)

NPC candidates 33088

**Inputs** · hail / kevlin / lashinda

Source text matches [T02421](../../zones/misty/t-misty.md#t02421). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

